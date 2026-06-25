# Re-Flow — техническая документация

## Назначение

**Re-Flow** — portable Windows-приложение на C# WPF для быстрой подготовки компьютера после установки системы. Оно закрывает типичный первый сценарий настройки: поставить набор приложений, применить привычные параметры Windows, проверить железо и зависимости, а затем сохранить всё это в редактируемых JSON-конфигах.

Публичное имя: `Re-Flow`.

Техническое имя для C# namespace и проекта: `ReFlow`.

Итоговый исполняемый файл release-сборки: `dist/Re-Flow.exe`.

## Стек

- C# 12.
- .NET 8.
- WPF и Windows Forms interop для выбора папок.
- MVVM без внешнего UI-фреймворка.
- `System.Text.Json` для конфигов.
- `System.Text.Encoding.CodePages` для корректного чтения вывода `cmd.exe` на русской Windows.
- Single-file self-contained publish под `win-x64`.

## Сборка

Debug-сборка:

```bat
dotnet build ReFlow.sln
```

Portable release:

```bat
build.bat
```

Ручной publish:

```bat
dotnet publish ReFlow\ReFlow.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist
```

После publish рядом с exe должна лежать папка `config`. Скрипт `build.bat` копирует её автоматически:

```text
dist/
├── Re-Flow.exe
└── config/
```

## Структура

```text
Re-Flow/
├── ReFlow.sln
├── build.bat
├── README.md
├── PROJECT.md
└── ReFlow/
    ├── ReFlow.csproj
    ├── App.xaml
    ├── App.xaml.cs
    ├── MainWindow.xaml
    ├── MainWindow.xaml.cs
    ├── Converters/
    │   └── Converters.cs
    ├── Localization/
    │   └── LocalizationService.cs
    ├── Models/
    │   └── Models.cs
    ├── Services/
    │   ├── ConfigService.cs
    │   ├── InstallerService.cs
    │   ├── ThemeService.cs
    │   └── TweakService.cs
    ├── Themes/
    │   ├── Controls.xaml
    │   ├── DesignSystem.xaml
    │   ├── Theme.Dark.xaml
    │   └── Theme.Light.xaml
    ├── Resources/
    └── config/
        ├── programs.json
        ├── settings.json
        ├── styles.json
        └── tweaks.json
```

## Архитектура

Приложение построено вокруг одного `MainViewModel`, который держит навигацию, коллекции данных, команды UI, фильтры, статусы установки, журнал действий и загрузку системной информации.

Основные слои:

- `Models` — простые модели данных: программы, профили, твики, проверки состояния, настройки.
- `Services` — работа с конфигами, установкой приложений, темами и системными твиками.
- `Localization` — встроенная RU/ENG-локализация через markup extension `loc:Tr`.
- `Converters` — WPF-конвертеры видимости, активной навигации и ширины прогресса.
- `Themes` — дизайн-токены, стили контролов и две темы интерфейса.

Навигация сделана через строковое свойство `CurrentPage`. Страницы находятся в одном `MainWindow.xaml`, а видимость переключается конвертером `PageVisibilityConverter`.

## Страницы

### Dashboard

Главный экран с кратким состоянием системы:

- версия Windows и дата установки;
- количество доступных и выбранных программ;
- статус `winget`;
- CPU, RAM, GPU и диски;
- быстрые твики;
- журнал активности.

### Install

Экран пакетной установки:

- вкладки `Programs`, `System`, `Configs`;
- поиск по имени и описанию;
- фильтр по категориям;
- фильтр по методу установки: `All`, `winget`, `choco`;
- выбор всех видимых элементов;
- индивидуальный install path для программы;
- прогресс и статус установки.

### Tweaks

Экран отдельных Windows-твиков:

- поиск по названию, описанию, категории и ключевым словам;
- фильтрация по категориям;
- чтение реального состояния через `state_checks`;
- выполнение enable/disable-команд;
- опциональный перезапуск Explorer.

### Profiles

Экран системных профилей. Профиль — это набор команд, которые применяются одним действием. Перед запуском показывается overlay с подтверждением и кратким описанием будущих изменений.

### System

Диагностическая страница:

- сведения об ОС;
- uptime, процессы, потоки, RAM и CPU usage;
- CPU, ядра, RAM, GPU, материнская плата, BIOS;
- диски;
- сетевой адаптер, IP, gateway, DNS и скорость;
- зависимости: `.NET SDK`, `winget`, PowerShell, Chocolatey, Git, Node.js, Python.

### Settings

Настройки приложения:

- выбор языка;
- выбор темы;
- редактор `programs.json`;
- редактор `styles.json`.

## Конфиги

`ConfigService` читает и пишет JSON-файлы из папки `config`, расположенной рядом с запущенным exe.

### programs.json

Список приложений для установки.

```json
{
  "Google Chrome": {
    "id": "Google.Chrome",
    "description": "Fast, secure web browser by Google.",
    "size": "92 MB",
    "category": "Browsers",
    "method": "winget"
  }
}
```

Поля:

- `id` — идентификатор пакета в `winget` или Chocolatey.
- `description` — описание для UI.
- `size` — примерный размер для таблицы.
- `category` — категория и вкладка.
- `method` — `winget` или `choco`.

### styles.json

Профили системных настроек.

```json
{
  "Minimal UI": {
    "description": "Stripped back Windows experience with zero distractions.",
    "commands": [
      "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Search\" /v SearchboxTaskbarMode /t REG_DWORD /d 0 /f",
      "taskkill /f /im explorer.exe & start explorer.exe"
    ]
  }
}
```

Команды выполняются через `cmd.exe /c`.

### tweaks.json

Отдельные переключатели Windows.

```json
{
  "toggles": {
    "visual_dark_mode": {
      "name": "Enable dark mode",
      "category": "Visual",
      "keywords": ["dark", "theme", "appearance"],
      "description": "Switch Windows and apps to the dark theme.",
      "enable_cmds": [
        "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize\" /v AppsUseLightTheme /t REG_DWORD /d 0 /f"
      ],
      "disable_cmds": [
        "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize\" /v AppsUseLightTheme /t REG_DWORD /d 1 /f"
      ],
      "restart_explorer": true,
      "state_checks": [
        {
          "type": "registry",
          "hive": "HKCU",
          "path": "Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
          "name": "AppsUseLightTheme",
          "enabled_value": 0,
          "disabled_value": 1
        }
      ]
    }
  }
}
```

`state_checks` позволяют не гадать о состоянии переключателя, а читать фактическое значение из реестра.

### settings.json

Пользовательские настройки интерфейса:

```json
{
  "language": "ru",
  "theme": "light"
}
```

## Установка программ

`InstallerService` работает асинхронно и сообщает UI о прогрессе через события:

- `OnProgress`;
- `OnComplete`;
- `OnLog`.

Перед установкой сервис обновляет источники `winget`, проверяет наличие Chocolatey для `choco`-пакетов и предупреждает, если для них нет прав администратора.

Команды:

- `winget install --id ... --silent --accept-source-agreements --accept-package-agreements --source winget`;
- `choco install ... -y --no-progress`.

Если `winget`-установка с пользовательским путём завершилась ошибкой, сервис повторяет попытку без `--location`.

## Твики Windows

`TweakService` выполняет команды через `cmd.exe /c` и читает состояние твиков через `Microsoft.Win32.Registry`.

Поддерживаемая проверка состояния сейчас одна:

- `type: "registry"`.

Поддерживаемые hive:

- `HKCU`;
- `HKLM`;
- `HKCR`;
- `HKU`;
- `HKCC`.

Если у твика стоит `restart_explorer: true`, после применения добавляется команда перезапуска Explorer.

## Системная информация

Информация для Dashboard и System page собирается через PowerShell и CIM/WMI:

- `Win32_OperatingSystem`;
- `Win32_Processor`;
- `Win32_ComputerSystem`;
- `Win32_VideoController`;
- `Win32_LogicalDisk`;
- сетевые cmdlet и проверки CLI-зависимостей.

Данные возвращаются одной строкой с разделителями и разбираются во ViewModel. Это уменьшает количество отдельных PowerShell-запусков.

## UI и темы

Окно использует кастомный title bar:

- `WindowStyle=None`;
- кнопки pin, minimize, maximize, close;
- Win32-хук `WM_GETMINMAXINFO`, чтобы maximize уважал рабочую область и не залезал под taskbar.

Темы подключаются через merged dictionaries:

- `Theme.Light.xaml`;
- `Theme.Dark.xaml`.

`ThemeService` заменяет текущий словарь темы и перезагружает главное окно, чтобы все dynamic resources применились стабильно.

## Локализация

`LocalizationService` хранит словари `en` и `ru` в коде. XAML получает строки через `loc:Tr`.

При смене языка сервис обновляет индексатор `Item[]`, после чего binding-и перерисовывают текст в интерфейсе.

## Важные ограничения

- Приложение выполняет команды, которые могут менять реестр Windows.
- Некоторые твики требуют перезапуска Explorer или повторного входа в систему.
- Некоторые `winget`-пакеты игнорируют пользовательский install path.
- Chocolatey-пакеты часто требуют запуск от администратора.
- `config` должен находиться рядом с exe, иначе приложение стартует с пустыми списками.
