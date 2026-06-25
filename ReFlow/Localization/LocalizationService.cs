using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Markup;

namespace ReFlow.Localization
{
    public sealed class LocalizationService : INotifyPropertyChanged
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Translations =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["en"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["Nav.Dashboard"] = "Dashboard",
                    ["Nav.Install"] = "Install",
                    ["Nav.Tweaks"] = "Tweaks",
                    ["Nav.Profiles"] = "Profiles",
                    ["Nav.System"] = "System",
                    ["Nav.Settings"] = "Settings",

                    ["Common.Refresh"] = "Refresh",
                    ["Common.RefreshAll"] = "Refresh All",
                    ["Common.Cancel"] = "Cancel",
                    ["Common.Apply"] = "Apply",
                    ["Common.SelectAll"] = "Select All",
                    ["Common.Deselect"] = "Deselect",
                    ["Common.Application"] = "Application",
                    ["Common.Method"] = "Method",
                    ["Common.Size"] = "Size",
                    ["Common.InstallPath"] = "Install Path",
                    ["Common.Status"] = "Status",
                    ["Common.Name"] = "Name",
                    ["Common.Description"] = "Description",
                    ["Common.Category"] = "Category",
                    ["Common.Language"] = "Language",
                    ["Common.Theme"] = "Appearance",
                    ["Common.Live"] = "Live",
                    ["Common.NotAvailable"] = "N/A",
                    ["Common.NotFound"] = "Not found",
                    ["Common.Unavailable"] = "Unavailable",
                    ["Common.FreeDiskSpaceFormat"] = "C: — {0:F0} GB free of {1:F0} GB",

                    ["Dashboard.Title"] = "Dashboard",
                    ["Dashboard.Subtitle"] = "A calmer way to prepare a fresh Windows install.",
                    ["Dashboard.SystemInfo"] = "System Info",
                    ["Dashboard.QuickStatus"] = "Quick Status",
                    ["Dashboard.ProgramsAvailable"] = "Programs available:",
                    ["Dashboard.SelectedToInstall"] = "Selected to install:",
                    ["Dashboard.Profiles"] = "Profiles:",
                    ["Dashboard.Winget"] = "winget:",
                    ["Dashboard.HardwareInfo"] = "Hardware Info",
                    ["Dashboard.BrowserSetup"] = "Browser Setup",
                    ["Dashboard.BrowserDefault"] = "Set default browser (Chrome)",
                    ["Dashboard.BrowserAdblock"] = "Install uBlock Origin ad blocker",
                    ["Dashboard.BrowserBookmarks"] = "Import bookmarks from file",
                    ["Dashboard.BrowserTelemetry"] = "Disable browser telemetry",
                    ["Dashboard.BrowserDns"] = "Enable DNS-over-HTTPS",
                    ["Dashboard.ApplyBrowserSettings"] = "Apply Browser Settings",
                    ["Dashboard.QuickTweaks"] = "Quick Tweaks",
                    ["Dashboard.ActivityLog"] = "Activity Log",
                    ["Dashboard.HeroTitle"] = "Set up this PC with confidence",
                    ["Dashboard.HeroBody"] = "Install essentials, review Windows changes, and keep the process understandable before anything is applied.",
                    ["Dashboard.GoApps"] = "Choose Apps",
                    ["Dashboard.GoTweaks"] = "Review Tweaks",
                    ["Dashboard.GoHardware"] = "Inspect Hardware",
                    ["Dashboard.Presets"] = "Recommended Profiles",
                    ["Dashboard.PresetsBody"] = "Use presets as calm starting points, then fine-tune what matters.",
                    ["Dashboard.SystemSnapshot"] = "System Snapshot",
                    ["Dashboard.Ready"] = "Ready for setup",
                    ["Dashboard.Portable"] = "Portable mode active",
                    ["Dashboard.LogsBody"] = "Recent actions, installation status, and diagnostics appear here.",

                    ["Install.Title"] = "Install",
                    ["Install.TabPrograms"] = "Programs",
                    ["Install.TabSystem"] = "System",
                    ["Install.TabConfigs"] = "Configs",
                    ["Install.SearchApps"] = "Search apps...",
                    ["Install.SelectedSummary"] = "{0} selected",
                    ["Install.ButtonInstallSelected"] = "Install {0} Selected",
                    ["Install.Ready"] = "Ready to Install",
                    ["Install.InstallingProgress"] = "Installing... {0}%",
                    ["Install.Complete"] = "Installation Complete",
                    ["Install.Failed"] = "Install failed",

                    ["Tweaks.Title"] = "Tweaks",
                    ["Tweaks.Subtitle"] = "Fine-tune individual Windows settings.",
                    ["Tweaks.Info"] = "The app reads the real Windows state on startup and after every change. Some settings may require an Explorer restart to take effect.",
                    ["Tweaks.SearchPlaceholder"] = "Search any Windows setting...",
                    ["Tweaks.State.Enabled"] = "Enabled in Windows",
                    ["Tweaks.State.Disabled"] = "Disabled in Windows",
                    ["Tweaks.Action.Enable"] = "Enable",
                    ["Tweaks.Action.Disable"] = "Disable",
                    ["Tweaks.Meta.RestartExplorer"] = "Explorer restart is required after changing this setting.",
                    ["Tweaks.Meta.LiveState"] = "State is read directly from Windows.",
                    ["Tweaks.Category.All"] = "All",
                    ["Tweaks.Category.Explorer"] = "Explorer",
                    ["Tweaks.Category.Visual"] = "Visual",
                    ["Tweaks.Category.Taskbar"] = "Taskbar",
                    ["Tweaks.Category.Gaming"] = "Gaming",
                    ["Tweaks.Category.Privacy"] = "Privacy",
                    ["Tweaks.Category.Performance"] = "Performance",
                    ["Tweaks.Category.System"] = "System",
                    ["Tweaks.Category.General"] = "General",

                    ["Profiles.Title"] = "Profiles",
                    ["Profiles.Subtitle"] = "Apply preset system configurations with a single click.",
                    ["Profiles.Apply"] = "Apply Profile",

                    ["Config.Title"] = "Settings",
                    ["Config.TabPrograms"] = "Programs",
                    ["Config.TabProfiles"] = "Profiles",
                    ["Config.AddNewProgram"] = "Add New Program",
                    ["Config.AddNewProfile"] = "Add New Profile",
                    ["Config.SettingsIntro"] = "Personalize Re-Flow for a calmer, more guided setup experience.",
                    ["Config.ProgramId"] = "Winget / Choco ID",
                    ["Config.ProfileName"] = "Profile name",
                    ["Config.OneCommandPerLine"] = "One command per line (reg add, taskkill, etc.)",
                    ["Config.Add"] = "+ Add",
                    ["Config.AddProfile"] = "+ Add Profile",

                    ["System.Title"] = "System Information",
                    ["System.OperatingSystem"] = "Operating System",
                    ["System.Windows"] = "Windows",
                    ["System.Architecture"] = "Architecture",
                    ["System.Build"] = "Build",
                    ["System.Installed"] = "Installed",
                    ["System.Computer"] = "Computer",
                    ["System.User"] = "User",
                    ["System.SystemLoad"] = "System Load",
                    ["System.Uptime"] = "Uptime",
                    ["System.CpuUsage"] = "CPU Usage",
                    ["System.RamUsage"] = "RAM Usage",
                    ["System.Processes"] = "Processes",
                    ["System.Threads"] = "Threads",
                    ["System.BootMode"] = "Boot mode",
                    ["System.Hardware"] = "Hardware",
                    ["System.Cpu"] = "CPU",
                    ["System.CpuCores"] = "CPU Cores",
                    ["System.Ram"] = "RAM",
                    ["System.Gpu"] = "GPU",
                    ["System.Motherboard"] = "Motherboard",
                    ["System.Bios"] = "BIOS",
                    ["System.Storage"] = "Storage",
                    ["System.Network"] = "Network",
                    ["System.Adapter"] = "Adapter",
                    ["System.LocalIp"] = "Local IP",
                    ["System.PublicIp"] = "Public IP",
                    ["System.Gateway"] = "Gateway",
                    ["System.Dns"] = "DNS",
                    ["System.LinkSpeed"] = "Link Speed",
                    ["System.Download"] = "Download",
                    ["System.Upload"] = "Upload",
                    ["System.Dependencies"] = "Dependencies",
                    ["System.Windows10"] = "Windows 10",
                    ["System.Windows11"] = "Windows 11",
                    ["System.ArchX64"] = "64-bit (x64)",
                    ["System.ArchX86"] = "32-bit (x86)",
                    ["System.InstalledShort"] = "Installed: {0}",

                    ["Overlay.Title"] = "Apply System Profile?",
                    ["Overlay.Applying"] = "Applying ",
                    ["Overlay.WillModify"] = " will modify",
                    ["Overlay.SystemLevelSettings"] = "system-level settings.",
                    ["Overlay.PlannedChanges"] = "PLANNED CHANGES",

                    ["Loading.Initializing"] = "Initializing...",
                    ["Loading.Config"] = "Loading configuration...",
                    ["Loading.CheckWinget"] = "Checking winget...",
                    ["Loading.SystemInfo"] = "Loading system info...",
                    ["Loading.HardwareDetails"] = "Loading hardware details...",
                    ["Loading.AlmostReady"] = "Almost ready...",
                    ["Loading.Ready"] = "Ready",
                    ["Loading.Subtitle"] = "Windows Setup Tool",
                    ["Loading.Checking"] = "Checking...",
                    ["Loading.InProgress"] = "Loading...",

                    ["Logs.InitComplete"] = "Re-Flow initialized successfully.",
                    ["Logs.InstallSummary"] = "Done: {0} installed, {1} failed",
                    ["Logs.WingetFound"] = "winget {0} found.",
                    ["Logs.NetworkPassed"] = "Network check passed. Repositories reachable.",
                    ["Logs.WingetMissing"] = "⚠ winget NOT FOUND on this system!",
                    ["Logs.WingetAutoInstall"] = "Attempting to install winget automatically...",
                    ["Logs.WingetInstallSuccess"] = "✅ winget {0} installed successfully!",
                    ["Logs.WingetInstallFailed"] = "❌ Failed to install winget automatically.",
                    ["Logs.WingetStoreHint"] = "Install 'App Installer' from Microsoft Store: https://aka.ms/getwinget",
                    ["Logs.SystemLoaded"] = "System: {0}",
                    ["Logs.StartInstall"] = "Starting installation of {0} programs...",
                    ["Logs.ApplyProfile"] = "Applying profile: {0}...",
                    ["Logs.ProfileApplied"] = "✅ Profile '{0}' applied successfully!",
                    ["Logs.ProfileApplyErrors"] = "⚠ Profile applied with {0} error(s)",
                    ["Logs.Enabling"] = "Enabling: {0}...",
                    ["Logs.Disabling"] = "Disabling: {0}...",
                    ["Logs.TweakEnabled"] = "✅ {0} enabled",
                    ["Logs.TweakDisabled"] = "✅ {0} disabled",
                    ["Logs.TweakErrors"] = "⚠ {0}: {1}",
                    ["Logs.ProgramAdded"] = "Added program: {0}",
                    ["Logs.ProgramRemoved"] = "Removed program: {0}",
                    ["Logs.ProfileAdded"] = "Added profile: {0}",
                    ["Logs.ProfileRemoved"] = "Removed profile: {0}",

                    ["Dialog.SelectDefaultInstallPath"] = "Select default install location",
                    ["Dialog.SelectInstallPathFor"] = "Select install path for {0}",

                    ["Overlay.Change.AppTheme"] = "Switch app theme",
                    ["Overlay.Change.SystemTheme"] = "Switch system theme",
                    ["Overlay.Change.GameMode"] = "Configure Game Mode",
                    ["Overlay.Change.MenuDelay"] = "Set menu delay",
                    ["Overlay.Change.Animations"] = "Configure animations",
                    ["Overlay.Change.Widgets"] = "Toggle widgets",
                    ["Overlay.Change.Chat"] = "Toggle Chat icon",
                    ["Overlay.Change.SearchBar"] = "Configure search bar",
                    ["Overlay.Change.TaskView"] = "Toggle Task View",
                    ["Overlay.Change.FileExtensions"] = "Show file extensions",
                    ["Overlay.Change.RestartExplorer"] = "Restart Explorer",
                    ["Overlay.Change.Registry"] = "Modify registry"
                },
                ["ru"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["Nav.Dashboard"] = "Главная",
                    ["Nav.Install"] = "Установка",
                    ["Nav.Tweaks"] = "Твики",
                    ["Nav.Profiles"] = "Профили",
                    ["Nav.System"] = "Система",
                    ["Nav.Settings"] = "Настройки",

                    ["Common.Refresh"] = "Обновить",
                    ["Common.RefreshAll"] = "Обновить всё",
                    ["Common.Cancel"] = "Отмена",
                    ["Common.Apply"] = "Применить",
                    ["Common.SelectAll"] = "Выбрать всё",
                    ["Common.Deselect"] = "Снять выбор",
                    ["Common.Application"] = "Приложение",
                    ["Common.Method"] = "Метод",
                    ["Common.Size"] = "Размер",
                    ["Common.InstallPath"] = "Путь установки",
                    ["Common.Status"] = "Статус",
                    ["Common.Name"] = "Имя",
                    ["Common.Description"] = "Описание",
                    ["Common.Category"] = "Категория",
                    ["Common.Language"] = "Язык",
                    ["Common.Theme"] = "Оформление",
                    ["Common.Live"] = "Онлайн",
                    ["Common.NotAvailable"] = "Н/Д",
                    ["Common.NotFound"] = "Не найдено",
                    ["Common.Unavailable"] = "Недоступно",
                    ["Common.FreeDiskSpaceFormat"] = "C: — свободно {0:F0} ГБ из {1:F0} ГБ",

                    ["Dashboard.Title"] = "Главная",
                    ["Dashboard.Subtitle"] = "Спокойный и понятный способ подготовить свежую Windows.",
                    ["Dashboard.SystemInfo"] = "Системная информация",
                    ["Dashboard.QuickStatus"] = "Быстрый статус",
                    ["Dashboard.ProgramsAvailable"] = "Доступно программ:",
                    ["Dashboard.SelectedToInstall"] = "Выбрано к установке:",
                    ["Dashboard.Profiles"] = "Профили:",
                    ["Dashboard.Winget"] = "winget:",
                    ["Dashboard.HardwareInfo"] = "Информация о железе",
                    ["Dashboard.BrowserSetup"] = "Настройка браузера",
                    ["Dashboard.BrowserDefault"] = "Сделать браузер по умолчанию (Chrome)",
                    ["Dashboard.BrowserAdblock"] = "Установить блокировщик uBlock Origin",
                    ["Dashboard.BrowserBookmarks"] = "Импортировать закладки из файла",
                    ["Dashboard.BrowserTelemetry"] = "Отключить телеметрию браузера",
                    ["Dashboard.BrowserDns"] = "Включить DNS-over-HTTPS",
                    ["Dashboard.ApplyBrowserSettings"] = "Применить настройки браузера",
                    ["Dashboard.QuickTweaks"] = "Быстрые твики",
                    ["Dashboard.ActivityLog"] = "Журнал активности",
                    ["Dashboard.HeroTitle"] = "Подготовьте этот ПК уверенно",
                    ["Dashboard.HeroBody"] = "Устанавливайте нужные приложения, просматривайте изменения Windows и заранее понимайте, что именно будет применено.",
                    ["Dashboard.GoApps"] = "Выбрать приложения",
                    ["Dashboard.GoTweaks"] = "Просмотреть твики",
                    ["Dashboard.GoHardware"] = "Проверить железо",
                    ["Dashboard.Presets"] = "Рекомендуемые профили",
                    ["Dashboard.PresetsBody"] = "Используйте профили как аккуратную стартовую точку и затем донастройте детали.",
                    ["Dashboard.SystemSnapshot"] = "Снимок системы",
                    ["Dashboard.Ready"] = "Система готова к настройке",
                    ["Dashboard.Portable"] = "Portable-режим активен",
                    ["Dashboard.LogsBody"] = "Здесь отображаются последние действия, статусы установки и диагностика.",

                    ["Install.Title"] = "Установка",
                    ["Install.TabPrograms"] = "Программы",
                    ["Install.TabSystem"] = "Система",
                    ["Install.TabConfigs"] = "Конфиги",
                    ["Install.SearchApps"] = "Поиск приложений...",
                    ["Install.SelectedSummary"] = "Выбрано: {0}",
                    ["Install.ButtonInstallSelected"] = "Установить ({0})",
                    ["Install.Ready"] = "Готово к установке",
                    ["Install.InstallingProgress"] = "Установка... {0}%",
                    ["Install.Complete"] = "Установка завершена",
                    ["Install.Failed"] = "Сбой установки",

                    ["Tweaks.Title"] = "Твики",
                    ["Tweaks.Subtitle"] = "Тонкая настройка отдельных параметров Windows.",
                    ["Tweaks.Info"] = "Программа читает реальное состояние Windows при запуске и после каждого изменения. Некоторым настройкам может потребоваться перезапуск Explorer.",
                    ["Tweaks.SearchPlaceholder"] = "Поиск по любому параметру Windows...",
                    ["Tweaks.State.Enabled"] = "Включено в Windows",
                    ["Tweaks.State.Disabled"] = "Выключено в Windows",
                    ["Tweaks.Action.Enable"] = "Включить",
                    ["Tweaks.Action.Disable"] = "Выключить",
                    ["Tweaks.Meta.RestartExplorer"] = "После изменения этого параметра нужен перезапуск Explorer.",
                    ["Tweaks.Meta.LiveState"] = "Состояние читается напрямую из Windows.",
                    ["Tweaks.Category.All"] = "Все",
                    ["Tweaks.Category.Explorer"] = "Проводник",
                    ["Tweaks.Category.Visual"] = "Визуал",
                    ["Tweaks.Category.Taskbar"] = "Панель задач",
                    ["Tweaks.Category.Gaming"] = "Игры",
                    ["Tweaks.Category.Privacy"] = "Приватность",
                    ["Tweaks.Category.Performance"] = "Производительность",
                    ["Tweaks.Category.System"] = "Система",
                    ["Tweaks.Category.General"] = "Общее",

                    ["Profiles.Title"] = "Профили",
                    ["Profiles.Subtitle"] = "Применяйте готовые системные профили одним кликом.",
                    ["Profiles.Apply"] = "Применить профиль",

                    ["Config.Title"] = "Настройки",
                    ["Config.TabPrograms"] = "Программы",
                    ["Config.TabProfiles"] = "Профили",
                    ["Config.AddNewProgram"] = "Добавить программу",
                    ["Config.AddNewProfile"] = "Добавить профиль",
                    ["Config.SettingsIntro"] = "Настройте Re-Flow под более спокойный и понятный сценарий подготовки системы.",
                    ["Config.ProgramId"] = "Winget / Choco ID",
                    ["Config.ProfileName"] = "Название профиля",
                    ["Config.OneCommandPerLine"] = "Одна команда на строку (reg add, taskkill и т.д.)",
                    ["Config.Add"] = "+ Добавить",
                    ["Config.AddProfile"] = "+ Добавить профиль",

                    ["System.Title"] = "Системная информация",
                    ["System.OperatingSystem"] = "Операционная система",
                    ["System.Windows"] = "Windows",
                    ["System.Architecture"] = "Архитектура",
                    ["System.Build"] = "Сборка",
                    ["System.Installed"] = "Установлена",
                    ["System.Computer"] = "Компьютер",
                    ["System.User"] = "Пользователь",
                    ["System.SystemLoad"] = "Нагрузка системы",
                    ["System.Uptime"] = "Время работы",
                    ["System.CpuUsage"] = "Загрузка CPU",
                    ["System.RamUsage"] = "Использование RAM",
                    ["System.Processes"] = "Процессы",
                    ["System.Threads"] = "Потоки",
                    ["System.BootMode"] = "Режим загрузки",
                    ["System.Hardware"] = "Железо",
                    ["System.Cpu"] = "CPU",
                    ["System.CpuCores"] = "Ядра CPU",
                    ["System.Ram"] = "RAM",
                    ["System.Gpu"] = "GPU",
                    ["System.Motherboard"] = "Материнская плата",
                    ["System.Bios"] = "BIOS",
                    ["System.Storage"] = "Накопители",
                    ["System.Network"] = "Сеть",
                    ["System.Adapter"] = "Адаптер",
                    ["System.LocalIp"] = "Локальный IP",
                    ["System.PublicIp"] = "Публичный IP",
                    ["System.Gateway"] = "Шлюз",
                    ["System.Dns"] = "DNS",
                    ["System.LinkSpeed"] = "Скорость линка",
                    ["System.Download"] = "Скачивание",
                    ["System.Upload"] = "Отдача",
                    ["System.Dependencies"] = "Зависимости",
                    ["System.Windows10"] = "Windows 10",
                    ["System.Windows11"] = "Windows 11",
                    ["System.ArchX64"] = "64-битная (x64)",
                    ["System.ArchX86"] = "32-битная (x86)",
                    ["System.InstalledShort"] = "Установлена: {0}",

                    ["Overlay.Title"] = "Применить системный профиль?",
                    ["Overlay.Applying"] = "Применение ",
                    ["Overlay.WillModify"] = " изменит",
                    ["Overlay.SystemLevelSettings"] = "системные параметры.",
                    ["Overlay.PlannedChanges"] = "ПЛАНИРУЕМЫЕ ИЗМЕНЕНИЯ",

                    ["Loading.Initializing"] = "Инициализация...",
                    ["Loading.Config"] = "Загрузка конфигурации...",
                    ["Loading.CheckWinget"] = "Проверка winget...",
                    ["Loading.SystemInfo"] = "Загрузка системной информации...",
                    ["Loading.HardwareDetails"] = "Загрузка сведений о железе...",
                    ["Loading.AlmostReady"] = "Почти готово...",
                    ["Loading.Ready"] = "Готово",
                    ["Loading.Subtitle"] = "Инструмент настройки Windows",
                    ["Loading.Checking"] = "Проверка...",
                    ["Loading.InProgress"] = "Загрузка...",

                    ["Logs.InitComplete"] = "Re-Flow успешно инициализирован.",
                    ["Logs.InstallSummary"] = "Готово: установлено {0}, ошибок {1}",
                    ["Logs.WingetFound"] = "winget {0} найден.",
                    ["Logs.NetworkPassed"] = "Проверка сети пройдена. Репозитории доступны.",
                    ["Logs.WingetMissing"] = "⚠ winget НЕ НАЙДЕН в системе!",
                    ["Logs.WingetAutoInstall"] = "Пробую установить winget автоматически...",
                    ["Logs.WingetInstallSuccess"] = "✅ winget {0} успешно установлен!",
                    ["Logs.WingetInstallFailed"] = "❌ Не удалось установить winget автоматически.",
                    ["Logs.WingetStoreHint"] = "Установите 'App Installer' из Microsoft Store: https://aka.ms/getwinget",
                    ["Logs.SystemLoaded"] = "Система: {0}",
                    ["Logs.StartInstall"] = "Запуск установки {0} программ...",
                    ["Logs.ApplyProfile"] = "Применение профиля: {0}...",
                    ["Logs.ProfileApplied"] = "✅ Профиль '{0}' успешно применён!",
                    ["Logs.ProfileApplyErrors"] = "⚠ Профиль применён с {0} ошибк(ами)",
                    ["Logs.Enabling"] = "Включение: {0}...",
                    ["Logs.Disabling"] = "Отключение: {0}...",
                    ["Logs.TweakEnabled"] = "✅ {0} включён",
                    ["Logs.TweakDisabled"] = "✅ {0} отключён",
                    ["Logs.TweakErrors"] = "⚠ {0}: {1}",
                    ["Logs.ProgramAdded"] = "Программа добавлена: {0}",
                    ["Logs.ProgramRemoved"] = "Программа удалена: {0}",
                    ["Logs.ProfileAdded"] = "Профиль добавлен: {0}",
                    ["Logs.ProfileRemoved"] = "Профиль удалён: {0}",

                    ["Dialog.SelectDefaultInstallPath"] = "Выберите путь установки по умолчанию",
                    ["Dialog.SelectInstallPathFor"] = "Выберите путь установки для {0}",

                    ["Overlay.Change.AppTheme"] = "Сменить тему приложений",
                    ["Overlay.Change.SystemTheme"] = "Сменить системную тему",
                    ["Overlay.Change.GameMode"] = "Настроить игровой режим",
                    ["Overlay.Change.MenuDelay"] = "Настроить задержку меню",
                    ["Overlay.Change.Animations"] = "Настроить анимации",
                    ["Overlay.Change.Widgets"] = "Переключить виджеты",
                    ["Overlay.Change.Chat"] = "Переключить иконку Chat",
                    ["Overlay.Change.SearchBar"] = "Настроить поисковую строку",
                    ["Overlay.Change.TaskView"] = "Переключить Task View",
                    ["Overlay.Change.FileExtensions"] = "Показать расширения файлов",
                    ["Overlay.Change.RestartExplorer"] = "Перезапустить Explorer",
                    ["Overlay.Change.Registry"] = "Изменить реестр"
                }
            };

        public static LocalizationService Instance { get; } = new();

        private string _currentLanguage = "en";

        public event PropertyChangedEventHandler? PropertyChanged;

        public string CurrentLanguage
        {
            get => _currentLanguage;
            private set
            {
                if (_currentLanguage == value)
                    return;

                _currentLanguage = value;
                OnPropertyChanged();
                OnPropertyChanged("Item[]");
            }
        }

        public string this[string key] => Translate(key);

        public void SetLanguage(string? languageCode)
        {
            var code = string.IsNullOrWhiteSpace(languageCode) ? "en" : languageCode.Trim().ToLowerInvariant();
            CurrentLanguage = Translations.ContainsKey(code) ? code : "en";
        }

        public string Translate(string key)
        {
            if (Translations.TryGetValue(CurrentLanguage, out var current) && current.TryGetValue(key, out var value))
                return value;

            if (Translations.TryGetValue("en", out var fallback) && fallback.TryGetValue(key, out value))
                return value;

            return key;
        }

        public string Format(string key, params object[] args)
            => string.Format(CultureInfo.CurrentCulture, Translate(key), args);

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    [MarkupExtensionReturnType(typeof(object))]
    public class TrExtension : MarkupExtension
    {
        public TrExtension()
        {
        }

        public TrExtension(string key)
        {
            Key = key;
        }

        [ConstructorArgument("key")]
        public string Key { get; set; } = string.Empty;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var binding = new Binding($"[{Key}]")
            {
                Source = LocalizationService.Instance,
                Mode = BindingMode.OneWay,
                FallbackValue = Key
            };

            return binding.ProvideValue(serviceProvider);
        }
    }
}
