@echo off
title Re-Flow - Build

echo ==========================================
echo   Re-Flow - Building portable EXE
echo ==========================================
echo.

REM Check .NET SDK
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [ERROR] .NET SDK not found!
    echo Install from: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo [1/2] Building Release...
dotnet publish ReFlow\ReFlow.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist

if %errorlevel% neq 0 (
    echo [ERROR] Build failed!
    pause
    exit /b 1
)

echo [2/2] Copying configs...
if not exist "dist\config" mkdir "dist\config"
copy /Y "ReFlow\config\*.json" "dist\config\" >nul

echo.
echo ==========================================
echo   DONE! Portable app ready:
echo.
echo   dist\Re-Flow.exe
echo   dist\config\
echo.
echo   Copy "dist" folder to your USB drive
echo ==========================================
pause
