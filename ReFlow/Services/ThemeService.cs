using System;
using System.Linq;
using System.Windows;

namespace ReFlow.Services
{
    public static class ThemeService
    {
        private const string DarkThemePath = "Themes/Theme.Dark.xaml";
        private const string LightThemePath = "Themes/Theme.Light.xaml";
        private static bool _isReloadingWindow;

        public static void ApplyTheme(string? themeCode)
        {
            if (Application.Current == null)
                return;

            var normalized = string.Equals(themeCode, "light", StringComparison.OrdinalIgnoreCase)
                ? "light"
                : "dark";

            var appResources = Application.Current.Resources.MergedDictionaries;
            var existingTheme = appResources.FirstOrDefault(dictionary =>
                dictionary.Source != null &&
                (dictionary.Source.OriginalString.EndsWith("Theme.Dark.xaml", StringComparison.OrdinalIgnoreCase) ||
                 dictionary.Source.OriginalString.EndsWith("Theme.Light.xaml", StringComparison.OrdinalIgnoreCase)));

            var incomingTheme = new ResourceDictionary
            {
                Source = new Uri(normalized == "light" ? LightThemePath : DarkThemePath, UriKind.Relative)
            };

            if (existingTheme != null)
                appResources.Remove(existingTheme);

            appResources.Add(incomingTheme);

            ReloadMainWindowIfNeeded();
        }

        private static void ReloadMainWindowIfNeeded()
        {
            if (_isReloadingWindow || Application.Current?.MainWindow is not MainWindow currentWindow || !currentWindow.IsLoaded)
                return;

            _isReloadingWindow = true;

            try
            {
                var state = currentWindow.WindowState;
                var replacement = new MainWindow
                {
                    Width = currentWindow.Width,
                    Height = currentWindow.Height,
                    Left = currentWindow.Left,
                    Top = currentWindow.Top,
                    WindowStartupLocation = WindowStartupLocation.Manual,
                    WindowState = WindowState.Normal
                };

                Application.Current.MainWindow = replacement;
                replacement.Show();
                replacement.WindowState = state;
                currentWindow.Close();
            }
            finally
            {
                _isReloadingWindow = false;
            }
        }
    }
}
