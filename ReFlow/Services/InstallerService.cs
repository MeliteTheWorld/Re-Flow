using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ReFlow.Models;

namespace ReFlow.Services
{
    public class InstallerService
    {
        public event Action<string, string, int, int>? OnProgress;
        public event Action<List<string>, List<string>>? OnComplete;
        public event Action<string>? OnLog;

        public bool IsRunning { get; private set; }
        private CancellationTokenSource? _cts;

        public void Cancel() => _cts?.Cancel();

        public async Task InstallAsync(List<ProgramInfo> programs)
        {
            if (IsRunning) return;
            IsRunning = true;
            _cts = new CancellationTokenSource();

            await Task.Run(async () =>
            {
                // Check which methods are needed and update sources
                bool hasWinget = programs.Exists(p => p.Method == "winget");
                bool hasChoco = programs.Exists(p => p.Method == "choco");

                if (hasWinget)
                {
                    OnLog?.Invoke("Updating winget sources...");
                    await RunCmdAsync("winget source update --disable-interactivity");
                }

                if (hasChoco)
                {
                    if (!IsAdministrator())
                        OnLog?.Invoke("⚠ Chocolatey packages usually require administrator rights. Run Re-Flow as administrator if choco installs fail.");

                    // Check if choco is available
                    var chocoVer = RunCmdSync("choco --version");
                    if (string.IsNullOrWhiteSpace(chocoVer))
                    {
                        OnLog?.Invoke("\u26a0 Chocolatey not found. Installing...");
                        await RunCmdAsync("powershell -NoProfile -Command \"Set-ExecutionPolicy Bypass -Scope Process -Force; [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))\"");
                        chocoVer = RunCmdSync("choco --version");
                        if (!string.IsNullOrWhiteSpace(chocoVer))
                            OnLog?.Invoke($"\u2705 Chocolatey {chocoVer.Trim()} installed");
                        else
                            OnLog?.Invoke("\u274c Failed to install Chocolatey. Choco packages will be skipped.");
                    }
                }

                var ok = new List<string>();
                var fail = new List<string>();
                int i = 0, total = programs.Count;

                foreach (var prog in programs)
                {
                    if (_cts.Token.IsCancellationRequested) break;
                    i++;

                    OnProgress?.Invoke(prog.Name, "installing", i, total);
                    OnLog?.Invoke($"[{prog.Method}] Installing {prog.Name} ({prog.Id})...");

                    var (success, output) = prog.Method switch
                    {
                        "choco" => await RunChocoAsync(prog.Id, _cts.Token),
                        _ => await RunWingetAsync(prog.Id, prog.InstallPath, _cts.Token)
                    };

                    // If winget failed with path, retry without
                    if (!success && prog.Method == "winget" && !string.IsNullOrWhiteSpace(prog.InstallPath))
                    {
                        OnLog?.Invoke($"Retrying {prog.Name} without custom path...");
                        (success, output) = await RunWingetAsync(prog.Id, null, _cts.Token);
                    }

                    if (success)
                    {
                        ok.Add(prog.Name);
                        OnProgress?.Invoke(prog.Name, "success", i, total);
                        OnLog?.Invoke($"\u2705 {prog.Name} installed successfully");
                    }
                    else if (IsAlreadyInstalled(output))
                    {
                        ok.Add(prog.Name);
                        OnProgress?.Invoke(prog.Name, "success", i, total);
                        OnLog?.Invoke($"\u2705 {prog.Name} is already installed (up to date)");
                    }
                    else
                    {
                        fail.Add(prog.Name);
                        OnProgress?.Invoke(prog.Name, "failed", i, total);
                        OnLog?.Invoke($"\u274c {prog.Name} failed: {ExtractError(output)}");
                        foreach (var detail in ExtractUsefulDetails(output))
                            OnLog?.Invoke($"   {detail}");
                    }
                }

                IsRunning = false;
                OnComplete?.Invoke(ok, fail);
            });
        }

        // ── WINGET ──
        private static async Task<(bool Success, string Output)> RunWingetAsync(
            string id, string? installPath, CancellationToken ct)
        {
            try
            {
                var args = $"install --id {id} --silent --accept-source-agreements --accept-package-agreements --source winget";
                if (!string.IsNullOrWhiteSpace(installPath))
                    args += $" --location \"{installPath}\" --force";

                return await RunProcessWithOutputAsync($"winget {args}", ct);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        // ── CHOCOLATEY ──
        private static async Task<(bool Success, string Output)> RunChocoAsync(
            string id, CancellationToken ct)
        {
            try
            {
                var args = $"choco install {id} -y --no-progress";
                return await RunProcessWithOutputAsync(args, ct);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        // ── Shared process runner ──
        private static async Task<(bool Success, string Output)> RunProcessWithOutputAsync(
            string command, CancellationToken ct)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c {command}",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using var proc = Process.Start(psi);
            if (proc == null) return (false, "Failed to start process");

            var stdoutTask = proc.StandardOutput.ReadToEndAsync();
            var stderrTask = proc.StandardError.ReadToEndAsync();

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromMinutes(10));

            await proc.WaitForExitAsync(timeoutCts.Token);
            var stdout = await stdoutTask;
            var stderr = await stderrTask;
            var output = $"{stdout}\n{stderr}".Trim();

            if (proc.ExitCode != 0)
                output = $"Exit code: {proc.ExitCode}\n{output}".Trim();

            return (proc.ExitCode == 0, output);
        }

        private static async Task RunCmdAsync(string command)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {command}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };
                using var proc = Process.Start(psi);
                if (proc == null) return;
                await proc.StandardOutput.ReadToEndAsync();
                await proc.StandardError.ReadToEndAsync();
                await proc.WaitForExitAsync();
            }
            catch { }
        }

        private static string RunCmdSync(string command)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {command}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                using var proc = Process.Start(psi);
                if (proc == null) return "";
                var output = proc.StandardOutput.ReadToEnd();
                proc.StandardError.ReadToEnd();
                proc.WaitForExit(10000);
                return output.Trim();
            }
            catch { return ""; }
        }

        private static string ExtractError(string output)
        {
            if (string.IsNullOrWhiteSpace(output)) return "Unknown error";

            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var t = line.Trim();
                if (t.Contains("error", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("failed", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("no package", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("not found", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("недоступн", StringComparison.OrdinalIgnoreCase))
                    return t.Length > 150 ? t[..150] + "..." : t;
            }

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                var t = lines[i].Trim();
                if (t.Length > 3) return t.Length > 150 ? t[..150] + "..." : t;
            }
            return "Unknown error";
        }

        private static IEnumerable<string> ExtractUsefulDetails(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
                yield break;

            var emitted = 0;
            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var t = line.Trim();
                if (t.Length < 4)
                    continue;

                var useful =
                    t.StartsWith("Exit code:", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("requires elevation", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("administrator", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("access is denied", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("failed", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("error", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("not found", StringComparison.OrdinalIgnoreCase) ||
                    t.Contains("No package", StringComparison.OrdinalIgnoreCase);

                if (!useful)
                    continue;

                yield return t.Length > 180 ? t[..180] + "..." : t;
                emitted++;
                if (emitted >= 4)
                    yield break;
            }
        }

        private static bool IsAdministrator()
        {
            try
            {
                using var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsAlreadyInstalled(string output)
        {
            string[] patterns = {
                "already installed", "no applicable update", "no newer package",
                "no available upgrade", "версии пакетов недоступны", "уже установлен",
                "нет доступных обновлений", "более новые версии", "No applicable installer",
                "Nothing to install" // choco pattern
            };
            foreach (var p in patterns)
                if (output.Contains(p, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }
}
