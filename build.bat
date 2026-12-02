@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

call "%~dp0compile.bat"
if %errorlevel% neq 0 (
    echo [ERROR] compile.bat failed.
    pause
    exit /b 1
)

set "ISCC="
if exist "%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe" set "ISCC=%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe"
if not defined ISCC if exist "%ProgramFiles%\Inno Setup 7\ISCC.exe" set "ISCC=%ProgramFiles%\Inno Setup 7\ISCC.exe"
if not defined ISCC if exist "%LOCALAPPDATA%\Programs\Inno Setup 7\ISCC.exe" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 7\ISCC.exe"
if not defined ISCC (
    for %%I in (ISCC.exe) do set "ISCC=%%~$PATH:I"
)
if not defined ISCC (
    echo [ERROR] Inno Setup 7 ISCC.exe not found.
    pause
    exit /b 1
)

set "SIGNTOOL="
for /f "delims=" %%S in ('dir /b /s "%ProgramFiles(x86)%\Windows Kits\10\bin\*\x64\signtool.exe" 2^>nul ^| sort /r') do (
    if not defined SIGNTOOL set "SIGNTOOL=%%S"
)
if not defined SIGNTOOL (
    for %%S in (signtool.exe) do set "SIGNTOOL=%%~$PATH:S"
)

if exist "dist" rmdir /s /q "dist"
mkdir "dist"

echo Preparing and trusting self-signed certificate in CurrentUser...
set "THUMBPRINT="
for /f "delims=" %%T in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "$c = Get-ChildItem Cert:\CurrentUser\My | Where-Object { $_.Subject -eq 'CN=Unfreezer Developer' -and $_.NotAfter -gt (Get-Date) } | Select-Object -First 1; if (-not $c) { $c = New-SelfSignedCertificate -Type CodeSigningCert -Subject 'CN=Unfreezer Developer' -CertStoreLocation 'Cert:\CurrentUser\My' -NotAfter (Get-Date).AddYears(5) }; $inRoot = Get-ChildItem Cert:\CurrentUser\Root | Where-Object { $_.Thumbprint -eq $c.Thumbprint }; if (-not $inRoot) { $store = New-Object System.Security.Cryptography.X509Certificates.X509Store('Root','CurrentUser'); $store.Open('ReadWrite'); $store.Add($c); $store.Close() }; Write-Output $c.Thumbprint"') do (
    set "THUMBPRINT=%%T"
)
if not defined THUMBPRINT (
    echo [ERROR] Failed to create or trust self-signed certificate.
    pause
    exit /b 1
)
echo Using trusted certificate thumbprint: %THUMBPRINT%

echo Signing compiled binaries...
for %%F in ("build\*.dll" "build\Unfreezer.exe") do (
    call :SIGN_FILE "%%~fF"
)

if not exist "setup.iss" (
    echo [ERROR] setup.iss not found.
    pause
    exit /b 1
)

for %%A in (x64 arm64) do (
    echo Building Inno Setup installer for %%A...
    "%ISCC%" /DTargetArch=%%A /Odist setup.iss
    if !errorlevel! neq 0 (
        echo [ERROR] Inno Setup build failed for %%A.
        pause
        exit /b 1
    )
)

echo Signing installer executables...
for %%I in ("dist\*.exe") do (
    call :SIGN_FILE "%%~fI"
)

echo.
echo ========================================
echo Build and signing completed successfully!
echo ========================================
pause
exit /b 0

:SIGN_FILE
set "TARGET_FILE=%~1"
echo Signing %TARGET_FILE%...
if defined SIGNTOOL (
    "%SIGNTOOL%" sign /sha1 %THUMBPRINT% /fd SHA256 /tr http://digicert.com /td SHA256 "%TARGET_FILE%" >nul 2>&1
    if !errorlevel! equ 0 goto :EOF
)
powershell -NoProfile -ExecutionPolicy Bypass -Command "$c = Get-Item 'Cert:\CurrentUser\My\%THUMBPRINT%'; $res = Set-AuthenticodeSignature -FilePath '%TARGET_FILE%' -Certificate $c -HashAlgorithm SHA256 -TimestampServer 'http://digicert.com'; if ($res.Status -ne 'Valid') { Set-AuthenticodeSignature -FilePath '%TARGET_FILE%' -Certificate $c -HashAlgorithm SHA256 | Out-Null }"
goto :EOF
