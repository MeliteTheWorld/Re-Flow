# Re-Flow

Portable-приложение для быстрой подготовки Windows после установки или переустановки системы.

Re-Flow помогает собрать компьютер в рабочее состояние без ручного прохода по десяткам сайтов и настроек: выбрать нужные приложения, установить их пачкой, применить системные профили, включить отдельные твики Windows и посмотреть базовую информацию о железе.

Публичное имя приложения — `Re-Flow`. В C#-коде используется namespace `ReFlow`, потому что дефис нельзя использовать в имени пространства имён.

## Что умеет

- Пакетная установка программ через `winget` и `Chocolatey`.
- Поиск, категории и фильтр по способу установки.
- Индивидуальный путь установки для выбранных приложений, если пакетный менеджер его поддерживает.
- Готовые профили Windows: минимальный интерфейс, игровой режим, рабочая конфигурация.
- Отдельные твики Windows с чтением реального состояния из реестра.
- Быстрые твики на главной странице: расширения файлов, тёмная тема, виджеты, игровой режим.
- Страница системной информации: Windows, CPU, RAM, GPU, диски, сеть и зависимости.
- Редактор конфигов внутри приложения для программ и профилей.
- Локализация `RU` / `ENG`.
- Светлая и тёмная темы: `Pearl` и `Bloom`.
- Portable-сборка: можно перенести папку `dist` на флешку и запускать без установки.

## Быстрый старт

В Git хранится только исходный код. Portable-сборка создаётся локально командой:

```bat
build.bat
```

После сборки появится папка:

```text
dist/
├── Re-Flow.exe
└── config/
```

Запустите `dist/Re-Flow.exe`. Папка `config` должна лежать рядом с exe, потому что приложение читает списки программ, профилей, твиков и настройки именно оттуда.

Для установки большинства приложений нужен интернет и доступный `winget`. Если `winget` не найден, Re-Flow попробует подсказать или выполнить автоматическую установку App Installer. Для Chocolatey-пакетов и части системных изменений лучше запускать приложение от имени администратора.

## Основные экраны

**Главная** показывает статус системы, доступность `winget`, краткую информацию о железе, быстрые твики и журнал действий.

**Установка** позволяет выбрать приложения, отфильтровать их по категории или методу (`winget` / `choco`), задать путь установки и запустить пакетную установку.

**Твики** содержит отдельные переключатели Windows. Состояние читается из реестра, поэтому приложение показывает не только желаемое, но и фактическое состояние параметра.

**Профили** применяет наборы команд одним действием. Перед применением показывается окно подтверждения с кратким списком планируемых изменений.

**Система** собирает сведения об ОС, железе, сети, дисках и установленных инструментах: `.NET SDK`, `winget`, PowerShell, Chocolatey, Git, Node.js и Python.

**Настройки** позволяют менять язык, тему, список программ и список профилей.

## Конфигурация

Все пользовательские данные лежат в JSON-файлах:

```text
config/
├── programs.json   # программы для установки
├── styles.json     # системные профили
├── tweaks.json     # отдельные твики Windows
└── settings.json   # язык и тема интерфейса
```

В текущей конфигурации уже есть 37 программ, 22 твика и 3 профиля.

### Программа

```json
{
  "Visual Studio Code": {
    "id": "Microsoft.VisualStudioCode",
    "description": "Lightweight but powerful code editor.",
    "size": "105 MB",
    "category": "Development",
    "method": "winget"
  }
}
```

`method` поддерживает значения `winget` и `choco`.

### Профиль

```json
{
  "Work Mode": {
    "description": "Optimized for productivity, multi-tasking, and focus.",
    "commands": [
      "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\" /v HideFileExt /t REG_DWORD /d 0 /f",
      "taskkill /f /im explorer.exe & start explorer.exe"
    ]
  }
}
```

Профили выполняют команды через `cmd.exe`. Используйте их аккуратно: многие команды меняют реестр и поведение Windows.

### Твик

```json
{
  "toggles": {
    "explorer_show_extensions": {
      "name": "Show file extensions",
      "category": "Explorer",
      "description": "Always show file extensions in File Explorer.",
      "enable": "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\" /v HideFileExt /t REG_DWORD /d 0 /f",
      "disable": "reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\" /v HideFileExt /t REG_DWORD /d 1 /f",
      "restart_explorer": true,
      "state_checks": [
        {
          "type": "registry",
          "hive": "HKCU",
          "path": "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced",
          "name": "HideFileExt",
          "enabled_value": 0,
          "disabled_value": 1
        }
      ]
    }
  }
}
```

`state_checks` нужны, чтобы Re-Flow мог показать реальное состояние переключателя после запуска и после изменения.

## Сборка

Нужен [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

Самый простой вариант:

```bat
build.bat
```

Ручная сборка:

```bat
dotnet publish ReFlow\ReFlow.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist
```

После сборки скопируйте в `dist` папку `config`, если собираете вручную. `build.bat` делает это автоматически.

## Структура проекта

```text
Re-Flow/
├── README.md
├── PROJECT.md
├── build.bat
├── ReFlow.sln
└── ReFlow/
    ├── ReFlow.csproj
    ├── App.xaml
    ├── MainWindow.xaml
    ├── MainWindow.xaml.cs
    ├── Models/
    ├── Services/
    ├── ViewModels/
    ├── Localization/
    ├── Themes/
    ├── Resources/
    └── config/
```

Ключевые части:

- `MainWindow.xaml` — основной интерфейс со всеми страницами.
- `MainViewModel.cs` — состояние приложения, навигация, фильтры, команды и загрузка системной информации.
- `InstallerService.cs` — установка через `winget` и `choco`.
- `TweakService.cs` — выполнение команд и проверка состояния твиков через реестр.
- `ConfigService.cs` — чтение и запись JSON-конфигов рядом с exe.
- `LocalizationService.cs` — RU/ENG-локализация.
- `ThemeService.cs` — переключение светлой и тёмной темы.

Более подробное техническое описание проекта лежит в `PROJECT.md`.

## Требования

- Windows 10/11 x64.
- Интернет для установки приложений.
- `winget` для основного сценария установки.
- Chocolatey опционален, используется только для пакетов с `method: "choco"`.
- .NET Runtime для запуска не нужен: release-сборка self-contained.
- .NET 8 SDK нужен только для сборки из исходников.

## Важно

Re-Flow выполняет системные команды и может менять параметры Windows через реестр. Перед применением профилей и новых твиков проверяйте команды в `config/styles.json` и `config/tweaks.json`, особенно если добавляете собственные настройки.
