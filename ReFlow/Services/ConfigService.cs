using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using ReFlow.Models;

namespace ReFlow.Services
{
    public class ConfigService
    {
        private readonly string _configDir;
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public ConfigService()
        {
            // Config dir is next to the exe
            var exeDir = AppDomain.CurrentDomain.BaseDirectory;
            _configDir = Path.Combine(exeDir, "config");
            Directory.CreateDirectory(_configDir);
        }

        public List<ProgramInfo> LoadPrograms()
        {
            var path = Path.Combine(_configDir, "programs.json");
            if (!File.Exists(path)) return new();

            var json = File.ReadAllText(path);
            var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, JsonOpts);
            if (dict == null) return new();

            var list = new List<ProgramInfo>();
            foreach (var (name, val) in dict)
            {
                var info = new ProgramInfo { Name = name };
                if (val.ValueKind == JsonValueKind.Object)
                {
                    if (val.TryGetProperty("id", out var id)) info.Id = id.GetString() ?? "";
                    if (val.TryGetProperty("description", out var desc)) info.Description = desc.GetString() ?? "";
                    if (val.TryGetProperty("size", out var size)) info.Size = size.GetString() ?? "";
                    if (val.TryGetProperty("category", out var cat)) info.Category = cat.GetString() ?? "Other";
                    if (val.TryGetProperty("method", out var method)) info.Method = method.GetString() ?? "winget";
                }
                else if (val.ValueKind == JsonValueKind.String)
                {
                    info.Id = val.GetString() ?? "";
                }
                list.Add(info);
            }
            return list;
        }

        public List<ProfileInfo> LoadStyles()
        {
            var path = Path.Combine(_configDir, "styles.json");
            if (!File.Exists(path)) return new();

            var json = File.ReadAllText(path);
            var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, JsonOpts);
            if (dict == null) return new();

            var list = new List<ProfileInfo>();
            foreach (var (name, val) in dict)
            {
                var profile = new ProfileInfo { Name = name };
                if (val.TryGetProperty("description", out var desc))
                    profile.Description = desc.GetString() ?? "";
                if (val.TryGetProperty("commands", out var cmds) && cmds.ValueKind == JsonValueKind.Array)
                {
                    foreach (var cmd in cmds.EnumerateArray())
                        profile.Commands.Add(cmd.GetString() ?? "");
                }
                list.Add(profile);
            }
            return list;
        }

        public List<TweakToggle> LoadTweaks()
        {
            var path = Path.Combine(_configDir, "tweaks.json");
            if (!File.Exists(path)) return new();

            var json = File.ReadAllText(path);
            var root = JsonSerializer.Deserialize<JsonElement>(json, JsonOpts);

            var list = new List<TweakToggle>();
            if (root.TryGetProperty("toggles", out var toggles) && toggles.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in toggles.EnumerateObject())
                {
                    var tweak = new TweakToggle { Id = prop.Name, Name = prop.Name };
                    var v = prop.Value;
                    if (v.TryGetProperty("name", out var name))
                        tweak.Name = name.GetString() ?? prop.Name;
                    if (v.TryGetProperty("description", out var desc))
                        tweak.Description = desc.GetString() ?? "";
                    if (v.TryGetProperty("category", out var category))
                        tweak.Category = category.GetString() ?? "General";
                    if (v.TryGetProperty("keywords", out var keywords) && keywords.ValueKind == JsonValueKind.Array)
                    {
                        tweak.Keywords = new();
                        foreach (var keyword in keywords.EnumerateArray())
                            tweak.Keywords.Add(keyword.GetString() ?? "");
                    }
                    if (v.TryGetProperty("enable", out var en))
                        tweak.Enable = en.GetString();
                    if (v.TryGetProperty("disable", out var dis))
                        tweak.Disable = dis.GetString();
                    if (v.TryGetProperty("enable_cmds", out var enCmds))
                    {
                        tweak.EnableCmds = new();
                        foreach (var c in enCmds.EnumerateArray())
                            tweak.EnableCmds.Add(c.GetString() ?? "");
                    }
                    if (v.TryGetProperty("disable_cmds", out var disCmds))
                    {
                        tweak.DisableCmds = new();
                        foreach (var c in disCmds.EnumerateArray())
                            tweak.DisableCmds.Add(c.GetString() ?? "");
                    }
                    if (v.TryGetProperty("restart_explorer", out var re))
                        tweak.RestartExplorer = re.GetBoolean();
                    if (v.TryGetProperty("state_checks", out var stateChecks) && stateChecks.ValueKind == JsonValueKind.Array)
                    {
                        tweak.StateChecks = new();
                        foreach (var stateCheck in stateChecks.EnumerateArray())
                        {
                            if (stateCheck.ValueKind != JsonValueKind.Object)
                                continue;

                            var check = new TweakStateCheck();
                            if (stateCheck.TryGetProperty("type", out var type))
                                check.Type = type.GetString() ?? "registry";
                            if (stateCheck.TryGetProperty("hive", out var hive))
                                check.Hive = hive.GetString() ?? "HKCU";
                            if (stateCheck.TryGetProperty("path", out var registryPath))
                                check.Path = registryPath.GetString() ?? "";
                            if (stateCheck.TryGetProperty("name", out var valueName))
                                check.Name = valueName.GetString() ?? "";
                            if (stateCheck.TryGetProperty("enabled_value", out var enabledValue) && enabledValue.TryGetInt32(out var enabledInt))
                                check.EnabledValue = enabledInt;
                            if (stateCheck.TryGetProperty("disabled_value", out var disabledValue) && disabledValue.TryGetInt32(out var disabledInt))
                                check.DisabledValue = disabledInt;
                            if (stateCheck.TryGetProperty("enabled_when_missing", out var enabledWhenMissing))
                                check.EnabledWhenMissing = enabledWhenMissing.GetBoolean();
                            tweak.StateChecks.Add(check);
                        }
                    }
                    list.Add(tweak);
                }
            }
            return list;
        }

        public void SavePrograms(List<ProgramInfo> programs)
        {
            var dict = new Dictionary<string, object>();
            foreach (var p in programs)
            {
                dict[p.Name] = new
                {
                    id = p.Id,
                    description = p.Description,
                    size = p.Size,
                    category = p.Category,
                    method = p.Method
                };
            }
            var json = JsonSerializer.Serialize(dict, JsonOpts);
            File.WriteAllText(Path.Combine(_configDir, "programs.json"), json);
        }

        public void SaveStyles(List<ProfileInfo> profiles)
        {
            var dict = new Dictionary<string, object>();
            foreach (var p in profiles)
            {
                dict[p.Name] = new
                {
                    description = p.Description,
                    commands = p.Commands
                };
            }
            var json = JsonSerializer.Serialize(dict, JsonOpts);
            File.WriteAllText(Path.Combine(_configDir, "styles.json"), json);
        }

        public AppSettings LoadSettings()
        {
            var path = Path.Combine(_configDir, "settings.json");
            if (!File.Exists(path))
                return new AppSettings();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<AppSettings>(json, JsonOpts) ?? new AppSettings();
            }
            catch
            {
                return new AppSettings();
            }
        }

        public void SaveSettings(AppSettings settings)
        {
            var json = JsonSerializer.Serialize(settings, JsonOpts);
            File.WriteAllText(Path.Combine(_configDir, "settings.json"), json);
        }
    }
}
