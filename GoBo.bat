@echo off
chcp 65001 >nul
setlocal

set "INSTALL_DIR=%LOCALAPPDATA%\FnLockHelper"

echo ==================================================
echo   Go bo FnLockHelper
echo ==================================================
echo.

echo [1/3] Dang dung FnLockHelper...
taskkill /F /IM FnLockHelper.exe >nul 2>&1
timeout /t 1 /nobreak >nul

echo [2/3] Dang xoa khoi dong cung Windows...
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v "FnLockHelper" /f >nul 2>&1

echo [3/3] Dang xoa thu muc cai dat:
echo       %INSTALL_DIR%
if /I "%~dp0"=="%INSTALL_DIR%\" (
    echo [LUU Y] Hay chay GoBo.bat tu thu muc giai nen ben ngoai, hoac tu xoa thu muc nay sau.
) else (
    if exist "%INSTALL_DIR%" rmdir /S /Q "%INSTALL_DIR%"
)

echo.
echo [HOAN TAT] Da go bo FnLockHelper khoi may tinh.
echo.
pause
