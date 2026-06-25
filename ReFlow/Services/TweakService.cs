using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using ReFlow.Models;

namespace ReFlow.Services
{
    public class TweakService
    {
        public async Task<(bool Success, List<string> Errors)> ApplyCommandsAsync(List<string> commands)
        {
            var errors = new List<string>();

            foreach (var cmd in commands)
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c {cmd}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        StandardOutputEncoding = Encoding.GetEncoding(866),
                        StandardErrorEncoding = Encoding.GetEncoding(866)
                    };

                    using var proc = Process.Start(psi);
                    if (proc == null)
                    {
                        errors.Add($"Failed to start: {cmd}");
                        continue;
                    }

                    var stdoutTask = proc.StandardOutput.ReadToEndAsync();
                    var stderrTask = proc.StandardError.ReadToEndAsync();
                    await proc.WaitForExitAsync();
                    await Task.WhenAll(stdoutTask, stderrTask);

                    if (proc.ExitCode != 0 && !string.IsNullOrWhiteSpace(stderrTask.Result))
                        errors.Add(stderrTask.Result.Trim());
                }
                catch (Exception ex)
                {
                    errors.Add(ex.Message);
                }
            }

            return (errors.Count == 0, errors);
        }

        public async Task<bool> GetStateAsync(TweakToggle tweak)
        {
            return await Task.Run(() =>
            {
                if (tweak.StateChecks.Count == 0)
                    return tweak.IsActive;

                foreach (var check in tweak.StateChecks)
                {
                    if (!IsCheckEnabled(check))
                        return false;
                }

                return true;
            });
        }

        public async Task<(bool Success, List<string> Errors)> SetStateAsync(TweakToggle tweak, bool enable)
        {
            var commands = new List<string>();

            if (enable)
                commands.AddRange(tweak.Enable != null ? new[] { tweak.Enable } : tweak.EnableCmds ?? new());
            else
                commands.AddRange(tweak.Disable != null ? new[] { tweak.Disable } : tweak.DisableCmds ?? new());

            if (tweak.RestartExplorer)
                commands.Add("taskkill /f /im explorer.exe & start explorer.exe");

            return await ApplyCommandsAsync(commands);
        }

        private static bool IsCheckEnabled(TweakStateCheck check)
        {
            if (!string.Equals(check.Type, "registry", StringComparison.OrdinalIgnoreCase))
                return false;

            var baseKey = GetBaseKey(check.Hive);
            if (baseKey == null)
                return false;

            using var key = baseKey.OpenSubKey(check.Path, false);
            if (key == null)
                return check.EnabledWhenMissing;

            var value = key.GetValue(check.Name, null);
            if (value == null)
                return check.EnabledWhenMissing;

            if (value is int intValue)
                return intValue == check.EnabledValue;

            if (int.TryParse(value.ToString(), out var parsed))
                return parsed == check.EnabledValue;

            return false;
        }

        private static RegistryKey? GetBaseKey(string hive)
        {
            return hive.ToUpperInvariant() switch
            {
                "HKCU" or "HKEY_CURRENT_USER" => Registry.CurrentUser,
                "HKLM" or "HKEY_LOCAL_MACHINE" => Registry.LocalMachine,
                "HKCR" or "HKEY_CLASSES_ROOT" => Registry.ClassesRoot,
                "HKU" or "HKEY_USERS" => Registry.Users,
                "HKCC" or "HKEY_CURRENT_CONFIG" => Registry.CurrentConfig,
                _ => null
            };
        }
    }
}
