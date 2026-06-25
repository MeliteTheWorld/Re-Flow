using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ReFlow.Localization;
using ReFlow.Models;
using ReFlow.Services;

namespace ReFlow.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly LocalizationService _loc = LocalizationService.Instance;

        public ConfigService Config { get; } = new();
        public InstallerService Installer { get; } = new();
        public TweakService Tweaks { get; } = new();

        // Data
        public ObservableCollection<ProgramInfo> Programs { get; } = new();
        public ObservableCollection<ProgramInfo> FilteredPrograms { get; } = new();
        public ObservableCollection<ProfileInfo> Profiles { get; } = new();
        public ObservableCollection<TweakToggle> TweakToggles { get; } = new();
        public ObservableCollection<TweakToggle> FilteredTweakToggles { get; } = new();
        public ObservableCollection<TweakToggle> QuickTweakToggles { get; } = new();
        public ObservableCollection<string> ConsoleLog { get; } = new();
        public ObservableCollection<string> Categories { get; } = new();
        public ObservableCollection<TweakCategoryOption> TweakCategories { get; } = new();

        // Navigation
        private string _currentPage = "Dashboard";
        public string CurrentPage { get => _currentPage; set => Set(ref _currentPage, value); }

        private bool _isSidebarCollapsed;
        public bool IsSidebarCollapsed { get => _isSidebarCollapsed; set => Set(ref _isSidebarCollapsed, value); }

        // Loading screen
        private bool _isLoading = true;
        public bool IsLoading { get => _isLoading; set => Set(ref _isLoading, value); }

        private string _loadingStatus = LocalizationService.Instance.Translate("Loading.Initializing");
        public string LoadingStatus { get => _loadingStatus; set => Set(ref _loadingStatus, value); }

        private double _loadingProgress;
        public double LoadingProgress { get => _loadingProgress; set => Set(ref _loadingProgress, value); }

        // Overlay
        private bool _showOverlay;
        public bool ShowOverlay { get => _showOverlay; set => Set(ref _showOverlay, value); }

        private ProfileInfo? _pendingProfile;
        public ProfileInfo? PendingProfile
        {
            get => _pendingProfile;
            set { Set(ref _pendingProfile, value); OnPropertyChanged(nameof(PendingChanges)); }
        }
        public List<string> PendingChanges => DescribeCommands(_pendingProfile?.Commands ?? new());

        // Install
        private string _installPath = "";
        public string InstallPath { get => _installPath; set => Set(ref _installPath, value); }

        private double _installProgress;
        public double InstallProgress { get => _installProgress; set => Set(ref _installProgress, value); }

        private string _installStatus = LocalizationService.Instance.Translate("Install.Ready");
        public string InstallStatus { get => _installStatus; set => Set(ref _installStatus, value); }

        public int SelectedCount => Programs.Count(p => p.IsSelected);
        public IEnumerable<ProgramInfo> SelectedPrograms => Programs.Where(p => p.IsSelected);
        public string SelectedSummaryText => _loc.Format("Install.SelectedSummary", SelectedCount);
        public string InstallButtonText => _loc.Format("Install.ButtonInstallSelected", SelectedCount);

        private string _tweakSearchText = "";
        public string TweakSearchText
        {
            get => _tweakSearchText;
            set { Set(ref _tweakSearchText, value); ApplyTweakFilter(); }
        }

        private string _selectedTweakCategory = "All";
        public string SelectedTweakCategory
        {
            get => _selectedTweakCategory;
            set { Set(ref _selectedTweakCategory, value); ApplyTweakFilter(); }
        }

        // Search & Filter
        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { Set(ref _searchText, value); ApplyFilter(); }
        }

        private string _selectedCategory = "All";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set { Set(ref _selectedCategory, value); ApplyFilter(); }
        }

        private string _selectedMethod = "All";
        public string SelectedMethod
        {
            get => _selectedMethod;
            set { Set(ref _selectedMethod, value); ApplyFilter(); }
        }

        private string _installTab = "Programs";
        public string InstallTab
        {
            get => _installTab;
            set
            {
                Set(ref _installTab, value);
                SelectedCategory = "All";
                RebuildCategories();
                ApplyFilter();
            }
        }

        private string _settingsTab = "Programs";
        public string SettingsTab { get => _settingsTab; set => Set(ref _settingsTab, value); }

        public ObservableCollection<string> Methods { get; } = new() { "All", "winget", "choco" };
        public ObservableCollection<LanguageOption> LanguageOptions { get; } = new()
        {
            new LanguageOption { Code = "en", Name = "ENG" },
            new LanguageOption { Code = "ru", Name = "RU" }
        };
        public ObservableCollection<ThemeOption> ThemeOptions { get; } = new()
        {
            new ThemeOption { Code = "light", Name = "Pearl" },
            new ThemeOption { Code = "dark", Name = "Bloom" }
        };

        // Hardware Info
        private string _hwCpu = LocalizationService.Instance.Translate("Loading.InProgress");
        public string HwCpu { get => _hwCpu; set => Set(ref _hwCpu, value); }

        private string _hwRam = LocalizationService.Instance.Translate("Loading.InProgress");
        public string HwRam { get => _hwRam; set => Set(ref _hwRam, value); }

        private string _hwGpu = LocalizationService.Instance.Translate("Loading.InProgress");
        public string HwGpu { get => _hwGpu; set => Set(ref _hwGpu, value); }

        private string _hwDisk = LocalizationService.Instance.Translate("Loading.InProgress");
        public string HwDisk { get => _hwDisk; set => Set(ref _hwDisk, value); }

        private string _hwDisk2 = "";
        public string HwDisk2 { get => _hwDisk2; set => Set(ref _hwDisk2, value); }

        private string _osName = "Windows";
        public string OsName { get => _osName; set => Set(ref _osName, value); }

        private string _osInstallDate = "";
        public string OsInstallDate { get => _osInstallDate; set => Set(ref _osInstallDate, value); }

        private string _wingetStatus = LocalizationService.Instance.Translate("Loading.Checking");
        public string WingetStatus { get => _wingetStatus; set => Set(ref _wingetStatus, value); }

        private System.Windows.Media.Brush _wingetStatusColor = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(160, 160, 160));
        public System.Windows.Media.Brush WingetStatusColor { get => _wingetStatusColor; set => Set(ref _wingetStatusColor, value); }

        // System page properties
        private string _sysOsVersion = LocalizationService.Instance.Translate("Loading.InProgress"), _sysArch = "", _sysBuild = "", _sysInstallDate = "";
        private string _sysComputerName = "", _sysUserName = "";
        private string _sysUptime = "", _sysCpuUsage = "", _sysRamUsage = "";
        private string _sysProcessCount = "", _sysThreadCount = "", _sysBootMode = "";
        private string _sysCpu = "", _sysCpuCores = "", _sysRamTotal = "";
        private string _sysGpu = "", _sysMotherboard = "", _sysBios = "";
        private string _sysNetAdapter = "", _sysLocalIp = "", _sysPublicIp = LocalizationService.Instance.Translate("Loading.InProgress");
        private string _sysGateway = "", _sysDns = "";
        private string _sysLinkSpeed = "", _sysNetDown = "", _sysNetUp = "";

        public string SysOsVersion { get => _sysOsVersion; set => Set(ref _sysOsVersion, value); }
        public string SysArch { get => _sysArch; set => Set(ref _sysArch, value); }
        public string SysBuild { get => _sysBuild; set => Set(ref _sysBuild, value); }
        public string SysInstallDate { get => _sysInstallDate; set => Set(ref _sysInstallDate, value); }
        public string SysComputerName { get => _sysComputerName; set => Set(ref _sysComputerName, value); }
        public string SysUserName { get => _sysUserName; set => Set(ref _sysUserName, value); }
        public string SysUptime { get => _sysUptime; set => Set(ref _sysUptime, value); }
        public string SysCpuUsage { get => _sysCpuUsage; set => Set(ref _sysCpuUsage, value); }
        public string SysRamUsage { get => _sysRamUsage; set => Set(ref _sysRamUsage, value); }
        public string SysProcessCount { get => _sysProcessCount; set => Set(ref _sysProcessCount, value); }
        public string SysThreadCount { get => _sysThreadCount; set => Set(ref _sysThreadCount, value); }
        public string SysBootMode { get => _sysBootMode; set => Set(ref _sysBootMode, value); }
        public string SysCpu { get => _sysCpu; set => Set(ref _sysCpu, value); }
        public string SysCpuCores { get => _sysCpuCores; set => Set(ref _sysCpuCores, value); }
        public string SysRamTotal { get => _sysRamTotal; set => Set(ref _sysRamTotal, value); }
        public string SysGpu { get => _sysGpu; set => Set(ref _sysGpu, value); }
        public string SysMotherboard { get => _sysMotherboard; set => Set(ref _sysMotherboard, value); }
        public string SysBios { get => _sysBios; set => Set(ref _sysBios, value); }
        public string SysNetAdapter { get => _sysNetAdapter; set => Set(ref _sysNetAdapter, value); }
        public string SysLocalIp { get => _sysLocalIp; set => Set(ref _sysLocalIp, value); }
        public string SysPublicIp { get => _sysPublicIp; set => Set(ref _sysPublicIp, value); }
        public string SysGateway { get => _sysGateway; set => Set(ref _sysGateway, value); }
        public string SysDns { get => _sysDns; set => Set(ref _sysDns, value); }
        public string SysLinkSpeed { get => _sysLinkSpeed; set => Set(ref _sysLinkSpeed, value); }
        public string SysNetDown { get => _sysNetDown; set => Set(ref _sysNetDown, value); }
        public string SysNetUp { get => _sysNetUp; set => Set(ref _sysNetUp, value); }
        public ObservableCollection<string> SysDisks { get; } = new();
        public ObservableCollection<string> SysDeps { get; } = new();

        // Commands
        public ICommand ToggleSidebarCmd { get; }
        public ICommand NavigateCmd { get; }
        public ICommand InstallCmd { get; }
        public ICommand SelectAllCmd { get; }
        public ICommand DeselectAllCmd { get; }
        public ICommand ApplyProfileCmd { get; }
        public ICommand ConfirmProfileCmd { get; }
        public ICommand CancelOverlayCmd { get; }
        public ICommand ToggleTweakCmd { get; }
        public ICommand RefreshTweaksCmd { get; }
        public ICommand FilterTweakCategoryCmd { get; }
        public ICommand BrowsePathCmd { get; }
        public ICommand BrowseProgramPathCmd { get; }
        public ICommand BrowseAppPathCmd { get; }
        public ICommand RefreshHwCmd { get; }
        public ICommand RefreshSystemCmd { get; }
        public ICommand FilterCategoryCmd { get; }
        public ICommand FilterMethodCmd { get; }
        public ICommand SwitchTabCmd { get; }
        public ICommand SwitchSettingsTabCmd { get; }
        public ICommand ClearLogCmd { get; }

        // Config editor commands
        public ICommand AddProgramCmd { get; }
        public ICommand RemoveProgramCmd { get; }
        public ICommand AddProfileCmd { get; }
        public ICommand RemoveProfileCmd { get; }

        // Config editor fields
        private string _newProgName = "", _newProgId = "", _newProgDesc = "", _newProgCat = "", _newProgSize = "";
        public string NewProgName { get => _newProgName; set => Set(ref _newProgName, value); }
        public string NewProgId { get => _newProgId; set => Set(ref _newProgId, value); }
        public string NewProgDesc { get => _newProgDesc; set => Set(ref _newProgDesc, value); }
        public string NewProgCat { get => _newProgCat; set => Set(ref _newProgCat, value); }
        public string NewProgSize { get => _newProgSize; set => Set(ref _newProgSize, value); }

        private string _newProfName = "", _newProfDesc = "", _newProfCmds = "";
        public string NewProfName { get => _newProfName; set => Set(ref _newProfName, value); }
        public string NewProfDesc { get => _newProfDesc; set => Set(ref _newProfDesc, value); }
        public string NewProfCmds { get => _newProfCmds; set => Set(ref _newProfCmds, value); }

        private string _selectedLanguage = "en";
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (!Set(ref _selectedLanguage, value))
                    return;

                _loc.SetLanguage(value);
                SaveSettings();
                RefreshLocalizedState();
            }
        }

        private string _selectedTheme = "light";
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (!Set(ref _selectedTheme, value))
                    return;

                SaveSettings();
                ThemeService.ApplyTheme(value);
            }
        }

        public string DiskInfo
        {
            get
            {
                try
                {
                    var drive = new System.IO.DriveInfo("C");
                    var freeGb = drive.AvailableFreeSpace / (1024.0 * 1024 * 1024);
                    var totalGb = drive.TotalSize / (1024.0 * 1024 * 1024);
                    return _loc.Format("Common.FreeDiskSpaceFormat", freeGb, totalGb);
                }
                catch { return _loc["Common.NotAvailable"]; }
            }
        }

        public string PortableLocation => AppDomain.CurrentDomain.BaseDirectory;

        public MainViewModel()
        {
            var settings = Config.LoadSettings();
            _loc.SetLanguage(settings.Language);
            _selectedLanguage = _loc.CurrentLanguage;
            _selectedTheme = string.IsNullOrWhiteSpace(settings.Theme) ? "light" : settings.Theme;

            ToggleSidebarCmd = new RelayCommand(() => IsSidebarCollapsed = !IsSidebarCollapsed);
            NavigateCmd = new RelayCommand(o => CurrentPage = o?.ToString() ?? "Dashboard");
            InstallCmd = new RelayCommand(_ => _ = DoInstallAsync());
            SelectAllCmd = new RelayCommand(() => { foreach (var p in FilteredPrograms) p.IsSelected = true; NotifySelectionStateChanged(); });
            DeselectAllCmd = new RelayCommand(() => { foreach (var p in Programs) p.IsSelected = false; NotifySelectionStateChanged(); });
            ApplyProfileCmd = new RelayCommand(o => ShowProfileOverlay(o as ProfileInfo));
            ConfirmProfileCmd = new RelayCommand(_ => _ = DoApplyProfileAsync());
            CancelOverlayCmd = new RelayCommand(() => ShowOverlay = false);
            ToggleTweakCmd = new RelayCommand(o => _ = ToggleTweakAsync(o as TweakToggle));
            RefreshTweaksCmd = new RelayCommand(_ => _ = RefreshAllTweakStatesAsync());
            FilterTweakCategoryCmd = new RelayCommand(o => SelectedTweakCategory = o?.ToString() ?? "All");
            BrowsePathCmd = new RelayCommand(DoBrowsePath);
            BrowseProgramPathCmd = new RelayCommand(o => DoBrowseAppPath(o as ProgramInfo));
            BrowseAppPathCmd = new RelayCommand(o => DoBrowseAppPath(o as ProgramInfo));
            RefreshHwCmd = new RelayCommand(_ => _ = LoadSystemInfoAsync());
            RefreshSystemCmd = new RelayCommand(_ => _ = LoadSystemPageAsync());
            FilterCategoryCmd = new RelayCommand(o => SelectedCategory = o?.ToString() ?? "All");
            var filterMethodCmd = new RelayCommand(o => SelectedMethod = o?.ToString() ?? "All");
            FilterMethodCmd = filterMethodCmd;
            SwitchTabCmd = new RelayCommand(o => InstallTab = o?.ToString() ?? "Programs");
            SwitchSettingsTabCmd = new RelayCommand(o => SettingsTab = o?.ToString() ?? "Programs");
            ClearLogCmd = new RelayCommand(() => ConsoleLog.Clear());
            AddProgramCmd = new RelayCommand(DoAddProgram);
            RemoveProgramCmd = new RelayCommand(o => DoRemoveProgram(o as ProgramInfo));
            AddProfileCmd = new RelayCommand(DoAddProfile);
            RemoveProfileCmd = new RelayCommand(o => DoRemoveProfile(o as ProfileInfo));

            // Wire installer events — use BeginInvoke (async) to avoid deadlocks
            Installer.OnProgress += (name, status, cur, tot) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    InstallProgress = (double)cur / tot;
                    InstallStatus = status == "installing"
                        ? _loc.Format("Install.InstallingProgress", (int)(InstallProgress * 100))
                        : $"{name}: {status}";
                    var prog = Programs.FirstOrDefault(p => p.Name == name);
                    if (prog != null)
                        prog.Status = status == "success" ? "\u2705" : status == "failed" ? "\u274c" : "\u23f3";
                });
            };
            Installer.OnComplete += (ok, fail) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    InstallStatus = _loc["Install.Complete"];
                    InstallProgress = 1.0;
                    Log(_loc.Format("Logs.InstallSummary", ok.Count, fail.Count));
                });
            };
            Installer.OnLog += (msg) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() => Log(msg));
            };

            // Subscribe to selection changes
            LoadData();
            _ = InitAsync();
        }

        private void SaveSettings()
        {
            Config.SaveSettings(new AppSettings
            {
                Language = SelectedLanguage,
                Theme = SelectedTheme
            });
        }

        private async Task InitAsync()
        {
            void Status(string msg, double pct)
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    LoadingStatus = msg;
                    LoadingProgress = pct;
                });
            }

            Status(_loc["Loading.Config"], 0.05);
            await Task.Delay(100); // Let UI render

            Status(_loc["Loading.CheckWinget"], 0.15);
            await CheckWingetAsync();

            Status(_loc["Loading.SystemInfo"], 0.40);
            await LoadSystemInfoAsync();

            Status(_loc["Loading.HardwareDetails"], 0.65);
            await LoadSystemPageAsync();

            Status(_loc["Loading.AlmostReady"], 0.95);
            await Task.Delay(300);

            _ = Application.Current.Dispatcher.BeginInvoke(() =>
            {
                LoadingProgress = 1.0;
                LoadingStatus = _loc["Loading.Ready"];
                IsLoading = false;
            });
        }

        private void LoadData()
        {
            Programs.Clear();
            foreach (var p in Config.LoadPrograms())
            {
                p.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == "IsSelected") NotifySelectionStateChanged();
                };
                Programs.Add(p);
            }

            // Build categories
            RebuildCategories();
            ApplyFilter();

            Profiles.Clear();
            foreach (var p in Config.LoadStyles()) Profiles.Add(p);

            TweakToggles.Clear();
            foreach (var t in Config.LoadTweaks())
            {
                TweakToggles.Add(t);
            }

            QuickTweakToggles.Clear();
            foreach (var tweak in TweakToggles.Where(t =>
                         t.Id is "explorer_show_extensions" or "visual_dark_mode" or "taskbar_disable_widgets" or "gaming_game_mode"))
            {
                QuickTweakToggles.Add(tweak);
            }

            RebuildTweakCategories();
            ApplyTweakFilter();
            _ = RefreshAllTweakStatesAsync();

            Log(_loc["Logs.InitComplete"]);
        }

        private void NotifySelectionStateChanged()
        {
            OnPropertyChanged(nameof(SelectedCount));
            OnPropertyChanged(nameof(SelectedPrograms));
            OnPropertyChanged(nameof(SelectedSummaryText));
            OnPropertyChanged(nameof(InstallButtonText));
        }

        private void RefreshLocalizedState()
        {
            OnPropertyChanged(nameof(DiskInfo));
            OnPropertyChanged(nameof(PendingChanges));
            OnPropertyChanged(nameof(SelectedPrograms));
            OnPropertyChanged(nameof(SelectedSummaryText));
            OnPropertyChanged(nameof(InstallButtonText));
            RebuildCategories();
            RebuildTweakCategories();
            foreach (var tweak in TweakToggles)
                RefreshTweakPresentation(tweak);
            ApplyFilter();
            ApplyTweakFilter();
            _ = LoadSystemInfoAsync();
            _ = LoadSystemPageAsync();
        }

        private static readonly HashSet<string> SystemCategories = new() { "Drivers", "Runtimes" };
        private static readonly HashSet<string> ConfigCategories = new() { "Configs" };

        private void RebuildCategories()
        {
            Categories.Clear();
            Categories.Add("All");
            var filtered = Programs
                .Where(p =>
                {
                    if (InstallTab == "System") return SystemCategories.Contains(p.Category);
                    if (InstallTab == "Configs") return ConfigCategories.Contains(p.Category);
                    return !SystemCategories.Contains(p.Category) && !ConfigCategories.Contains(p.Category);
                })
                .Select(p => p.Category)
                .Distinct().OrderBy(c => c);
            foreach (var cat in filtered)
                Categories.Add(cat);
        }

        private void ApplyFilter()
        {
            FilteredPrograms.Clear();
            foreach (var p in Programs)
            {
                bool matchTab;
                if (InstallTab == "System") matchTab = SystemCategories.Contains(p.Category);
                else if (InstallTab == "Configs") matchTab = ConfigCategories.Contains(p.Category);
                else matchTab = !SystemCategories.Contains(p.Category) && !ConfigCategories.Contains(p.Category);

                bool matchCat = SelectedCategory == "All" || p.Category == SelectedCategory;
                bool matchMethod = SelectedMethod == "All" || p.Method == SelectedMethod;
                bool matchSearch = string.IsNullOrWhiteSpace(SearchText) ||
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

                if (matchTab && matchCat && matchMethod && matchSearch)
                    FilteredPrograms.Add(p);
            }
        }

        private void RebuildTweakCategories()
        {
            TweakCategories.Clear();
            TweakCategories.Add(new TweakCategoryOption { Key = "All", Label = _loc["Tweaks.Category.All"] });

            var preferredOrder = new[]
            {
                "Explorer",
                "Visual",
                "Taskbar",
                "Gaming",
                "Privacy",
                "Performance",
                "System",
                "General"
            };

            var existing = TweakToggles
                .Select(t => string.IsNullOrWhiteSpace(t.Category) ? "General" : t.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(category =>
                {
                    var index = Array.FindIndex(preferredOrder, item => item.Equals(category, StringComparison.OrdinalIgnoreCase));
                    return index >= 0 ? index : int.MaxValue;
                })
                .ThenBy(category => category);

            foreach (var category in existing)
            {
                TweakCategories.Add(new TweakCategoryOption
                {
                    Key = category,
                    Label = GetLocalizedTweakCategoryLabel(category)
                });
            }
        }

        private void ApplyTweakFilter()
        {
            FilteredTweakToggles.Clear();

            foreach (var tweak in TweakToggles)
            {
                var matchesCategory = SelectedTweakCategory == "All" ||
                                      tweak.Category.Equals(SelectedTweakCategory, StringComparison.OrdinalIgnoreCase);

                var matchesSearch = string.IsNullOrWhiteSpace(TweakSearchText) ||
                                    tweak.Name.Contains(TweakSearchText, StringComparison.OrdinalIgnoreCase) ||
                                    tweak.Description.Contains(TweakSearchText, StringComparison.OrdinalIgnoreCase) ||
                                    tweak.Category.Contains(TweakSearchText, StringComparison.OrdinalIgnoreCase) ||
                                    tweak.Keywords.Any(keyword => keyword.Contains(TweakSearchText, StringComparison.OrdinalIgnoreCase));

                if (matchesCategory && matchesSearch)
                    FilteredTweakToggles.Add(tweak);
            }
        }

        private string GetLocalizedTweakCategoryLabel(string category)
        {
            var key = $"Tweaks.Category.{category}";
            var translated = _loc[key];
            return translated == key ? category : translated;
        }

        private void RefreshTweakPresentation(TweakToggle tweak)
        {
            tweak.CategoryText = GetLocalizedTweakCategoryLabel(tweak.Category);
            tweak.StateText = tweak.IsActive ? _loc["Tweaks.State.Enabled"] : _loc["Tweaks.State.Disabled"];
            tweak.ActionText = tweak.IsActive ? _loc["Tweaks.Action.Disable"] : _loc["Tweaks.Action.Enable"];
            tweak.MetaText = tweak.RestartExplorer ? _loc["Tweaks.Meta.RestartExplorer"] : _loc["Tweaks.Meta.LiveState"];
        }

        private async Task RefreshAllTweakStatesAsync()
        {
            foreach (var tweak in TweakToggles)
            {
                tweak.IsBusy = true;
                tweak.IsActive = await Tweaks.GetStateAsync(tweak);
                tweak.IsBusy = false;
                RefreshTweakPresentation(tweak);
            }

            ApplyTweakFilter();
        }

        private async Task ToggleTweakAsync(TweakToggle? tweak)
        {
            if (tweak == null || tweak.IsBusy)
                return;

            tweak.IsBusy = true;
            var targetState = !tweak.IsActive;

            Log(targetState
                ? _loc.Format("Logs.Enabling", tweak.Name)
                : _loc.Format("Logs.Disabling", tweak.Name));

            var (success, errors) = await Tweaks.SetStateAsync(tweak, targetState);
            tweak.IsActive = await Tweaks.GetStateAsync(tweak);
            tweak.IsBusy = false;
            RefreshTweakPresentation(tweak);

            if (success)
            {
                Log(tweak.IsActive
                    ? _loc.Format("Logs.TweakEnabled", tweak.Name)
                    : _loc.Format("Logs.TweakDisabled", tweak.Name));
            }
            else
            {
                Log(_loc.Format("Logs.TweakErrors", tweak.Name, string.Join("; ", errors)));
            }
        }

        private async Task CheckWingetAsync()
        {
            await Task.Run(() =>
            {
                var version = RunCmd("winget --version");

                if (!string.IsNullOrWhiteSpace(version) && version.StartsWith("v"))
                {
                    Application.Current.Dispatcher.BeginInvoke(() =>
                    {
                        WingetStatus = version.Trim();
                        WingetStatusColor = (System.Windows.Media.Brush)Application.Current.FindResource("SuccessBrush");
                        Log(_loc.Format("Logs.WingetFound", version.Trim()));
                        Log(_loc["Logs.NetworkPassed"]);
                    });
                    return;
                }

                // winget not found — try to install
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    WingetStatus = _loc["Common.NotFound"];
                    WingetStatusColor = (System.Windows.Media.Brush)Application.Current.FindResource("ErrorBrush");
                    Log(_loc["Logs.WingetMissing"]);
                    Log(_loc["Logs.WingetAutoInstall"]);
                });

                // Download and install via PowerShell
                RunCmd(
                    "powershell -NoProfile -Command \"" +
                    "$ProgressPreference='SilentlyContinue'; " +
                    "Invoke-WebRequest -Uri 'https://aka.ms/getwinget' -OutFile $env:TEMP\\winget.msixbundle; " +
                    "Add-AppxPackage -Path $env:TEMP\\winget.msixbundle" +
                    "\""
                );

                // Re-check
                var versionAfter = RunCmd("winget --version");
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    if (!string.IsNullOrWhiteSpace(versionAfter) && versionAfter.StartsWith("v"))
                    {
                        WingetStatus = versionAfter.Trim();
                        WingetStatusColor = (System.Windows.Media.Brush)Application.Current.FindResource("SuccessBrush");
                        Log(_loc.Format("Logs.WingetInstallSuccess", versionAfter.Trim()));
                    }
                    else
                    {
                        WingetStatus = _loc["Install.Failed"];
                        WingetStatusColor = (System.Windows.Media.Brush)Application.Current.FindResource("ErrorBrush");
                        Log(_loc["Logs.WingetInstallFailed"]);
                        Log(_loc["Logs.WingetStoreHint"]);
                    }
                });
            });
        }

        private async Task LoadSystemPageAsync()
        {
            await Task.Run(() =>
            {
                // ONE PowerShell call for all data — optimized: reuse variables, no duplicate queries
                var script =
                    "$ErrorActionPreference='SilentlyContinue'; $d = '|||'; " +
                    "$r = Get-ItemProperty 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion'; " +
                    "$os = Get-CimInstance Win32_OperatingSystem; " +
                    "$cs = Get-CimInstance Win32_ComputerSystem; " +
                    "$cpu = Get-CimInstance Win32_Processor; " +
                    "$gpuObj = Get-CimInstance Win32_VideoController | Select-Object -First 1; " +
                    "$mb = Get-CimInstance Win32_BaseBoard; " +
                    "$bios = Get-CimInstance Win32_BIOS; " +
                    "$mem = Get-CimInstance Win32_PhysicalMemory | Select-Object -First 1; " +
                    "$net = Get-NetAdapter | Where-Object Status -eq Up | Select-Object -First 1; " +
                    "$ip = Get-NetIPConfiguration | Where-Object { $_.IPv4DefaultGateway } | Select-Object -First 1; " +
                    "$disks = Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=3' | ForEach-Object { " +
                    "  $f=[math]::Round($_.FreeSpace/1GB); $t=[math]::Round($_.Size/1GB); " +
                    "  $_.DeviceID + ' ' + $f + ' GB free / ' + $t + ' GB total' " +
                    "} | Out-String; " +

                    // Uptime + load (reuse $cpu, no second query)
                    "$up = (Get-Date) - $os.LastBootUpTime; " +
                    "$upStr = [string]::Format('{0}d {1}h {2}m', $up.Days, $up.Hours, $up.Minutes); " +
                    "$cpuLoad = $cpu.LoadPercentage; " +
                    "$totalRam = [math]::Round($cs.TotalPhysicalMemory/1GB); " +
                    "$freeRam = [math]::Round($os.FreePhysicalMemory/1MB,1); " +
                    "$usedRam = [math]::Round($totalRam - $freeRam, 1); " +
                    "$procs = (Get-Process).Count; " +
                    "$threads = (Get-Process | ForEach-Object { $_.Threads.Count } | Measure-Object -Sum).Sum; " +
                    "$boot = if ($env:firmware_type -eq 'UEFI') {'UEFI'} else {'Legacy BIOS'}; " +

                    // RAM type + speed
                    "$memType = switch($mem.SMBIOSMemoryType){ 26{'DDR4'} 34{'DDR5'} 24{'DDR3'} 20{'DDR'} 21{'DDR2'} default{'DDR'} }; " +
                    "$memSpeed = $mem.Speed; " +

                    // GPU VRAM in GB
                    "$vram = [math]::Round($gpuObj.AdapterRAM/1GB); " +

                    // Network speed
                    "$linkSpeed = if($net.LinkSpeed){$net.LinkSpeed}else{'N/A'}; " +
                    "$stat1 = Get-NetAdapterStatistics -Name $net.Name; " +
                    "Start-Sleep -Milliseconds 500; " +
                    "$stat2 = Get-NetAdapterStatistics -Name $net.Name; " +
                    "$dlSpeed = [math]::Round(($stat2.ReceivedBytes - $stat1.ReceivedBytes) * 2 / 1MB, 2); " +
                    "$ulSpeed = [math]::Round(($stat2.SentBytes - $stat1.SentBytes) * 2 / 1MB, 2); " +

                    // Dependencies
                    "$dotnet = cmd /c 'dotnet --version' 2>$null; if(!$dotnet){$dotnet='Not found'}; " +
                    "$wingetVer = cmd /c 'winget --version' 2>$null; if(!$wingetVer){$wingetVer='Not found'}; " +
                    "$psVer = $PSVersionTable.PSVersion.ToString(); " +
                    "$chocoVer = cmd /c 'choco --version' 2>$null; if(!$chocoVer){$chocoVer='Not found'}; " +
                    "$gitVer = cmd /c 'git --version' 2>$null; if(!$gitVer){$gitVer='Not found'}; " +
                    "$nodeVer = cmd /c 'node --version' 2>$null; if(!$nodeVer){$nodeVer='Not found'}; " +
                    "$pythonVer = cmd /c 'python --version' 2>$null; if(!$pythonVer){$pythonVer='Not found'}; " +

                    "$dnsServers = ($ip.DNSServer.ServerAddresses | Select-Object -First 2) -join ', '; " +

                    "($r.DisplayVersion + ' ' + $r.CurrentBuildNumber + $d + " +  // 0
                    "[System.Environment]::Is64BitOperatingSystem + $d + " +       // 1
                    "$r.CurrentBuildNumber + '.' + $r.UBR + $d + " +               // 2
                    "$os.InstallDate.ToString('dd.MM.yyyy HH:mm') + $d + " +       // 3
                    "$env:COMPUTERNAME + $d + " +                                   // 4
                    "$env:USERNAME + $d + " +                                       // 5
                    "$upStr + $d + " +                                              // 6
                    "$cpuLoad + '%' + $d + " +                                      // 7
                    "$usedRam + ' / ' + $totalRam + ' GB' + $d + " +               // 8
                    "$procs + $d + " +                                              // 9
                    "$threads + $d + " +                                            // 10
                    "$boot + $d + " +                                               // 11
                    "$cpu.Name + $d + " +                                           // 12
                    "$cpu.NumberOfCores + 'C / ' + $cpu.NumberOfLogicalProcessors + 'T' + $d + " + // 13
                    "$totalRam + ' GB ' + $memType + '-' + $memSpeed + $d + " +     // 14: ram + ddr + freq
                    "$gpuObj.Name + ' (' + $vram + ' GB)' + $d + " +               // 15: gpu + vram
                    "$mb.Manufacturer + ' ' + $mb.Product + $d + " +                // 16
                    "$bios.Manufacturer + ' ' + $bios.SMBIOSBIOSVersion + $d + " +  // 17
                    "$net.Name + $d + " +                                           // 18
                    "$ip.IPv4Address.IPAddress + $d + " +                           // 19
                    "$ip.IPv4DefaultGateway.NextHop + $d + " +                      // 20
                    "$dnsServers + $d + " +                                         // 21
                    "$disks.Trim() + $d + " +                                       // 22
                    "$dotnet + '###' + $wingetVer + '###' + $psVer + '###' + " +
                    "$chocoVer + '###' + $gitVer + '###' + $nodeVer + '###' + $pythonVer + $d + " + // 23
                    "$linkSpeed + $d + " +                                          // 24: link speed
                    "$dlSpeed + ' MB/s' + $d + " +                                  // 25: download
                    "$ulSpeed + ' MB/s')";                                          // 26: upload

                var raw = RunPowerShell(script);
                var p = raw.Split("|||");

                var pubIp = RunCmd("powershell -NoProfile -Command \"$ErrorActionPreference='SilentlyContinue'; (Invoke-WebRequest -Uri 'https://api.ipify.org' -TimeoutSec 5 -UseBasicParsing).Content\"");

                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    string G(int i) => p.Length > i && !string.IsNullOrWhiteSpace(p[i]) ? p[i].Trim() : _loc["Common.NotAvailable"];

                    var ver = Environment.OSVersion.Version;
                    var winName = ver.Build >= 22000 ? _loc["System.Windows11"] : _loc["System.Windows10"];

                    SysOsVersion = $"{winName} {G(0)}";
                    SysArch = G(1) == "True" ? _loc["System.ArchX64"] : _loc["System.ArchX86"];
                    SysBuild = G(2);
                    SysInstallDate = G(3);
                    SysComputerName = G(4);
                    SysUserName = G(5);
                    SysUptime = G(6);
                    SysCpuUsage = G(7);
                    SysRamUsage = G(8);
                    SysProcessCount = G(9);
                    SysThreadCount = G(10);
                    SysBootMode = G(11);
                    SysCpu = G(12);
                    SysCpuCores = G(13);
                    SysRamTotal = G(14);
                    SysGpu = G(15);
                    SysMotherboard = G(16);
                    SysBios = G(17);
                    SysNetAdapter = G(18);
                    SysLocalIp = G(19);
                    SysGateway = G(20);
                    SysDns = G(21);
                    SysPublicIp = !string.IsNullOrWhiteSpace(pubIp) ? pubIp.Trim() : _loc["Common.Unavailable"];
                    SysLinkSpeed = G(24);
                    SysNetDown = G(25);
                    SysNetUp = G(26);

                    SysDisks.Clear();
                    var disksStr = G(22);
                    if (disksStr != _loc["Common.NotAvailable"])
                        foreach (var line in disksStr.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                            SysDisks.Add(line.Trim());

                    SysDeps.Clear();
                    var depsStr = p.Length > 23 ? p[23] : "";
                    var depNames = new[] { ".NET SDK", "winget", "PowerShell", "Chocolatey", "Git", "Node.js", "Python" };
                    var depVals = depsStr.Split("###");
                    for (int i = 0; i < depNames.Length && i < depVals.Length; i++)
                    {
                        var val = depVals[i].Trim();
                        bool found = !val.Contains("Not found");
                        if (!found)
                            val = _loc["Common.NotFound"];
                        SysDeps.Add((found ? "\u2705 " : "\u274c ") + $"{depNames[i]}: {val}");
                    }
                });
            });
        }

        private static string RunCmd(string command)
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
                proc.WaitForExit(30000);
                return output.Trim();
            }
            catch { return ""; }
        }

        private async Task LoadSystemInfoAsync()
        {
            await Task.Run(() =>
            {
                // ONE PowerShell call for everything — separated by |||
                var script =
                    "$ErrorActionPreference='SilentlyContinue'; " +
                    "$r = Get-ItemProperty 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion'; " +
                    "$os = Get-CimInstance Win32_OperatingSystem; " +
                    "$cpu = (Get-CimInstance Win32_Processor).Name; " +
                    "$ram = [math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory/1GB); " +
                    "$gpu = (Get-CimInstance Win32_VideoController).Name; " +
                    "$disks = (Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=3' | ForEach-Object { " +
                    "$f=[math]::Round($_.FreeSpace/1GB); $t=[math]::Round($_.Size/1GB); " +
                    "$_.DeviceID + ' ' + $f + ' GB free of ' + $t + ' GB' }) -join '###'; " +
                    "($r.DisplayVersion + '|||' + $r.CurrentBuildNumber + '|||' + " +
                    "$os.InstallDate.ToString('dd.MM.yyyy') + '|||' + " +
                    "$cpu + '|||' + $ram + '|||' + $gpu + '|||' + $disks)";

                var raw = RunPowerShell(script);
                var parts = raw.Split("|||");

                var ver = Environment.OSVersion.Version;
                var winVer = ver.Build >= 22000 ? _loc["System.Windows11"] : _loc["System.Windows10"];

                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    // OS info
                    var displayVer = parts.Length > 0 ? parts[0].Trim() : "";
                    var buildNum = parts.Length > 1 ? parts[1].Trim() : ver.Build.ToString();
                    var installDate = parts.Length > 2 ? parts[2].Trim() : "";

                    OsName = $"{winVer} {displayVer} (Build {buildNum})";
                    OsInstallDate = !string.IsNullOrWhiteSpace(installDate)
                        ? _loc.Format("System.InstalledShort", installDate) : "";

                    // Hardware
                    HwCpu = parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]) ? parts[3].Trim() : _loc["Common.NotAvailable"];
                    HwRam = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4]) ? $"{parts[4].Trim()} GB" : _loc["Common.NotAvailable"];
                    HwGpu = parts.Length > 5 && !string.IsNullOrWhiteSpace(parts[5]) ? parts[5].Trim() : _loc["Common.NotAvailable"];

                    // Disks
                    var disksStr = parts.Length > 6 ? parts[6].Trim() : "";
                    if (!string.IsNullOrWhiteSpace(disksStr))
                    {
                        var diskLines = disksStr.Split("###", StringSplitOptions.RemoveEmptyEntries);
                        HwDisk = diskLines.Length > 0 ? diskLines[0].Trim() : _loc["Common.NotAvailable"];
                        HwDisk2 = diskLines.Length > 1 ? diskLines[1].Trim() : "";
                    }
                    else
                    {
                        HwDisk = _loc["Common.NotAvailable"];
                        HwDisk2 = "";
                    }

                    Log(_loc.Format("Logs.SystemLoaded", OsName));
                });
            });
        }

        private static string RunPowerShell(string command)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c powershell -NoProfile -Command \"{command}\" 2>nul",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                using var proc = Process.Start(psi);
                if (proc == null) return "";
                var output = proc.StandardOutput.ReadToEnd();
                proc.StandardError.ReadToEnd(); // drain to prevent deadlock
                proc.WaitForExit(15000);
                return output.Trim();
            }
            catch { return ""; }
        }

        public void Log(string msg)
        {
            ConsoleLog.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
        }

        private async Task DoInstallAsync()
        {
            var selected = Programs.Where(p => p.IsSelected).ToList();
            if (selected.Count == 0) return;

            Log(_loc.Format("Logs.StartInstall", selected.Count));
            await Installer.InstallAsync(selected);
        }

        private void ShowProfileOverlay(ProfileInfo? profile)
        {
            if (profile == null) return;
            PendingProfile = profile;
            ShowOverlay = true;
        }

        private async Task DoApplyProfileAsync()
        {
            ShowOverlay = false;
            if (PendingProfile == null) return;

            Log(_loc.Format("Logs.ApplyProfile", PendingProfile.Name));
            var (success, errors) = await Tweaks.ApplyCommandsAsync(PendingProfile.Commands);

            if (success)
                Log(_loc.Format("Logs.ProfileApplied", PendingProfile.Name));
            else
                Log(_loc.Format("Logs.ProfileApplyErrors", errors.Count));
        }

        private void DoBrowsePath(object? _)
        {
            var fbdlg = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = _loc["Dialog.SelectDefaultInstallPath"]
            };
            if (fbdlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                InstallPath = fbdlg.SelectedPath;
        }

        private void DoBrowseAppPath(ProgramInfo? prog)
        {
            if (prog == null) return;
            var fbdlg = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = _loc.Format("Dialog.SelectInstallPathFor", prog.Name)
            };
            if (fbdlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                prog.InstallPath = fbdlg.SelectedPath;
        }

        private void DoAddProgram(object? _)
        {
            if (string.IsNullOrWhiteSpace(NewProgName) || string.IsNullOrWhiteSpace(NewProgId)) return;
            var info = new ProgramInfo
            {
                Name = NewProgName, Id = NewProgId, Description = NewProgDesc,
                Size = NewProgSize, Category = string.IsNullOrWhiteSpace(NewProgCat) ? "Other" : NewProgCat
            };
            info.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "IsSelected") NotifySelectionStateChanged();
            };
            Programs.Add(info);
            Config.SavePrograms(Programs.ToList());
            NewProgName = NewProgId = NewProgDesc = NewProgCat = NewProgSize = "";
            Log(_loc.Format("Logs.ProgramAdded", info.Name));
        }

        private void DoRemoveProgram(ProgramInfo? p)
        {
            if (p == null) return;
            Programs.Remove(p);
            Config.SavePrograms(Programs.ToList());
            Log(_loc.Format("Logs.ProgramRemoved", p.Name));
        }

        private void DoAddProfile(object? _)
        {
            if (string.IsNullOrWhiteSpace(NewProfName)) return;
            var cmds = NewProfCmds.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var prof = new ProfileInfo { Name = NewProfName, Description = NewProfDesc, Commands = cmds.ToList() };
            Profiles.Add(prof);
            Config.SaveStyles(Profiles.ToList());
            NewProfName = NewProfDesc = NewProfCmds = "";
            Log(_loc.Format("Logs.ProfileAdded", prof.Name));
        }

        private void DoRemoveProfile(ProfileInfo? p)
        {
            if (p == null) return;
            Profiles.Remove(p);
            Config.SaveStyles(Profiles.ToList());
            Log(_loc.Format("Logs.ProfileRemoved", p.Name));
        }

        private List<string> DescribeCommands(List<string> commands)
        {
            var changes = new List<string>();
            foreach (var cmd in commands)
            {
                if (cmd.Contains("AppsUseLightTheme")) changes.Add(_loc["Overlay.Change.AppTheme"]);
                else if (cmd.Contains("SystemUsesLightTheme")) changes.Add(_loc["Overlay.Change.SystemTheme"]);
                else if (cmd.Contains("GameBar")) changes.Add(_loc["Overlay.Change.GameMode"]);
                else if (cmd.Contains("MenuShowDelay")) changes.Add(_loc["Overlay.Change.MenuDelay"]);
                else if (cmd.Contains("MinAnimate")) changes.Add(_loc["Overlay.Change.Animations"]);
                else if (cmd.Contains("TaskbarDa")) changes.Add(_loc["Overlay.Change.Widgets"]);
                else if (cmd.Contains("TaskbarMn")) changes.Add(_loc["Overlay.Change.Chat"]);
                else if (cmd.Contains("SearchboxTaskbarMode")) changes.Add(_loc["Overlay.Change.SearchBar"]);
                else if (cmd.Contains("ShowTaskViewButton")) changes.Add(_loc["Overlay.Change.TaskView"]);
                else if (cmd.Contains("HideFileExt")) changes.Add(_loc["Overlay.Change.FileExtensions"]);
                else if (cmd.Contains("explorer.exe")) changes.Add(_loc["Overlay.Change.RestartExplorer"]);
                else changes.Add(_loc["Overlay.Change.Registry"]);
            }
            return changes.Distinct().ToList();
        }
    }
}
