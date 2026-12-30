@echo off
chcp 65001 >nul
setlocal

set "APP_NAME=FnLockHelper"
set "SRC_DIR=%~dp0"
set "INSTALL_DIR=%LOCALAPPDATA%\FnLockHelper"
set "APP_VER=1.0.0"

if exist "%SRC_DIR%VERSION.txt" (
    set /p APP_VER=<"%SRC_DIR%VERSION.txt"
)

echo ==================================================
echo   Cai dat / Cap nhat %APP_NAME% v%APP_VER%
echo ==================================================
echo.

if not exist "%SRC_DIR%FnLockHelper.cs" (
    echo [LOI] Khong tim thay file FnLockHelper.cs!
    echo Hay giai nen toan bo file ZIP truoc khi chay CaiDat.bat.
    pause
    exit /b 1
)

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo [LOI] Khong tim thay .NET Framework 4.x tren may tinh nay.
    pause
    exit /b 1
)

echo [1/4] Dang dung phien ban cu (neu dang chay)...
taskkill /F /IM FnLockHelper.exe >nul 2>&1
timeout /t 1 /nobreak >nul

echo [2/4] Dang sao chep ma nguon vao:
echo       %INSTALL_DIR%
if not exist "%INSTALL_DIR%" mkdir "%INSTALL_DIR%"
copy /Y "%SRC_DIR%FnLockHelper.cs" "%INSTALL_DIR%\FnLockHelper.cs" >nul
if exist "%SRC_DIR%VERSION.txt" copy /Y "%SRC_DIR%VERSION.txt" "%INSTALL_DIR%\VERSION.txt" >nul
if exist "%SRC_DIR%HuongDan.txt" copy /Y "%SRC_DIR%HuongDan.txt" "%INSTALL_DIR%\HuongDan.txt" >nul

echo [3/4] Dang bien dich FnLockHelper.exe v%APP_VER%...
"%CSC%" /target:winexe /optimize+ /codepage:65001 /out:"%INSTALL_DIR%\FnLockHelper.exe" /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Management.dll "%INSTALL_DIR%\FnLockHelper.cs"
if errorlevel 1 (
    echo.
    echo [LOI] Bien dich that bai. Vui long chup anh loi nay gui lai.
    pause
    exit /b 1
)

echo [4/4] Dang khoi chay FnLockHelper v%APP_VER%...
start "" /D "%INSTALL_DIR%" "%INSTALL_DIR%\FnLockHelper.exe"

echo.
echo [THANH CONG] Da cai dat / cap nhat %APP_NAME% v%APP_VER%!
echo - Bieu tuong "FN" da xuat hien o goc phai thanh taskbar.
echo - Bat/tat nhanh Fn Lock: Ctrl + Alt + Esc
echo - Cau hinh cu (config.ini) duoc giu nguyen khi cap nhat.
echo.
pause
