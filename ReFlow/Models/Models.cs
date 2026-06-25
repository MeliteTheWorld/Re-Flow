using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReFlow.Models
{
    public class ProgramInfo : INotifyPropertyChanged
    {
        public string Name { get; set; } = "";
        public string Id { get; set; } = "";
        public string Description { get; set; } = "";
        public string Size { get; set; } = "";
        public string Category { get; set; } = "Other";
        public string Method { get; set; } = "winget"; // winget, choco, direct

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        private string _status = "";
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        private string _installPath = "";
        public string InstallPath
        {
            get => _installPath;
            set { _installPath = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class ProfileInfo
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> Commands { get; set; } = new();
    }

    public class TweakToggle : INotifyPropertyChanged
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "General";
        public List<string> Keywords { get; set; } = new();
        public string? Enable { get; set; }
        public string? Disable { get; set; }
        public List<string>? EnableCmds { get; set; }
        public List<string>? DisableCmds { get; set; }
        public List<TweakStateCheck> StateChecks { get; set; } = new();
        public bool RestartExplorer { get; set; }

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        private string _stateText = "";
        public string StateText
        {
            get => _stateText;
            set { _stateText = value; OnPropertyChanged(); }
        }

        private string _actionText = "";
        public string ActionText
        {
            get => _actionText;
            set { _actionText = value; OnPropertyChanged(); }
        }

        private string _categoryText = "";
        public string CategoryText
        {
            get => _categoryText;
            set { _categoryText = value; OnPropertyChanged(); }
        }

        private string _metaText = "";
        public string MetaText
        {
            get => _metaText;
            set { _metaText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class TweakStateCheck
    {
        public string Type { get; set; } = "registry";
        public string Hive { get; set; } = "HKCU";
        public string Path { get; set; } = "";
        public string Name { get; set; } = "";
        public int EnabledValue { get; set; }
        public int DisabledValue { get; set; }
        public bool EnabledWhenMissing { get; set; }
    }

    public class TweakCategoryOption
    {
        public string Key { get; set; } = "";
        public string Label { get; set; } = "";
    }

    public class AppSettings
    {
        public string Language { get; set; } = "en";
        public string Theme { get; set; } = "light";
    }

    public class LanguageOption
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
    }

    public class ThemeOption
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
    }
}
