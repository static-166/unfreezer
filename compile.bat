@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo [ERROR] csc.exe not found.
    exit /b 1
)

set "HHC="
if exist "%USERPROFILE%\Downloads\htmlhelp\hhc.exe" set "HHC=%USERPROFILE%\Downloads\htmlhelp\hhc.exe"
if not defined HHC if exist "%~dp0tools\hhc.exe" set "HHC=%~dp0tools\hhc.exe"
if not defined HHC if exist "%ProgramFiles(x86)%\HTML Help Workshop\hhc.exe" set "HHC=%ProgramFiles(x86)%\HTML Help Workshop\hhc.exe"
if not defined HHC if exist "%ProgramFiles%\HTML Help Workshop\hhc.exe" set "HHC=%ProgramFiles%\HTML Help Workshop\hhc.exe"
if not defined HHC if exist "%LOCALAPPDATA%\Programs\HTML Help Workshop\hhc.exe" set "HHC=%LOCALAPPDATA%\Programs\HTML Help Workshop\hhc.exe"
if not defined HHC (
    for %%H in (hhc.exe) do set "HHC=%%~$PATH:H"
)

echo Cleaning build directory...
if exist "build" rmdir /s /q "build"
mkdir "build"

set "SYSREF=/r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll"
set "COMMON=/nologo /optimize+ /platform:anycpu %SYSREF%"

echo [1/13] Compiling Core.cs...
"%CSC%" %COMMON% /target:library /out:build\Unfreezer.Core.dll Core.cs
if %errorlevel% neq 0 exit /b 1

echo [2/13] Compiling Config.cs...
"%CSC%" %COMMON% /target:library /out:build\Unfreezer.Config.dll Config.cs
if %errorlevel% neq 0 exit /b 1

echo [3/13] Compiling Helper.cs...
"%CSC%" %COMMON% /target:library /r:build\Unfreezer.Core.dll /out:build\Unfreezer.Helper.dll Helper.cs
if %errorlevel% neq 0 exit /b 1

echo [4/13] Compiling UI.cs...
"%CSC%" %COMMON% /target:library /r:build\Unfreezer.Core.dll /r:build\Unfreezer.Helper.dll /out:build\Unfreezer.UI.dll UI.cs
if %errorlevel% neq 0 exit /b 1

echo [5/13] Compiling Password.cs...
"%CSC%" %COMMON% /target:library /r:build\Unfreezer.Core.dll /r:build\Unfreezer.Helper.dll /r:build\Unfreezer.UI.dll /out:build\Unfreezer.Password.dll Password.cs
if %errorlevel% neq 0 exit /b 1

set "STEPREF=/r:build\Unfreezer.Core.dll /r:build\Unfreezer.Config.dll /r:build\Unfreezer.Helper.dll /r:build\Unfreezer.UI.dll"

echo [6/13] Compiling WizardStep1.cs...
"%CSC%" %COMMON% /target:library %STEPREF% /out:build\Unfreezer.Wizard.Step1.dll WizardStep1.cs
if %errorlevel% neq 0 exit /b 1

echo [7/13] Compiling WizardStep2.cs...
"%CSC%" %COMMON% /target:library %STEPREF% /out:build\Unfreezer.Wizard.Step2.dll WizardStep2.cs
if %errorlevel% neq 0 exit /b 1

echo [8/13] Compiling WizardStep3.cs...
"%CSC%" %COMMON% /target:library %STEPREF% /out:build\Unfreezer.Wizard.Step3.dll WizardStep3.cs
if %errorlevel% neq 0 exit /b 1

set "WIZREF=%STEPREF% /r:build\Unfreezer.Wizard.Step1.dll /r:build\Unfreezer.Wizard.Step2.dll /r:build\Unfreezer.Wizard.Step3.dll"

echo [9/13] Compiling Wizard.cs...
"%CSC%" %COMMON% /target:library %WIZREF% /out:build\Unfreezer.Wizard.dll Wizard.cs
if %errorlevel% neq 0 exit /b 1

echo [10/13] Compiling Shell.cs...
"%CSC%" %COMMON% /target:library %STEPREF% /out:build\Unfreezer.Shell.dll Shell.cs
if %errorlevel% neq 0 exit /b 1

set "ENGREF=%STEPREF% /r:build\Unfreezer.Password.dll"

echo [11/13] Compiling Freeze.cs...
"%CSC%" %COMMON% /target:library %ENGREF% /out:build\Unfreezer.Freeze.dll Freeze.cs
if %errorlevel% neq 0 exit /b 1

echo [12/13] Compiling Unfreeze.cs...
"%CSC%" %COMMON% /target:library %ENGREF% /out:build\Unfreezer.Unfreeze.dll Unfreeze.cs
if %errorlevel% neq 0 exit /b 1

echo [13/13] Compiling Settings.cs...
"%CSC%" %COMMON% /target:library %STEPREF% /r:build\Unfreezer.Shell.dll /out:build\Unfreezer.Settings.dll Settings.cs
if %errorlevel% neq 0 exit /b 1

set "ALLREF=%WIZREF% /r:build\Unfreezer.Wizard.dll /r:build\Unfreezer.Shell.dll /r:build\Unfreezer.Password.dll /r:build\Unfreezer.Freeze.dll /r:build\Unfreezer.Unfreeze.dll /r:build\Unfreezer.Settings.dll"
set "ICONOPT="
if exist "app.ico" set "ICONOPT=/win32icon:app.ico"

echo [EXE] Compiling Program.cs...
"%CSC%" %COMMON% /target:winexe %ICONOPT% %ALLREF% /out:build\Unfreezer.exe Program.cs
if %errorlevel% neq 0 exit /b 1

echo [HELP] Generating help files...
if not exist "help" mkdir "help"
if not exist "help\Unfreezer.hhp" (
    > "help\Unfreezer.hhp" (
        echo [OPTIONS]
        echo Compatibility=1.1 or later
        echo Compiled file=..\build\Unfreezer.chm
        echo Contents file=Unfreezer.hhc
        echo Default topic=index.html
        echo Display compile progress=No
        echo Index file=Unfreezer.hhk
        echo Language=0x411 日本語 ^(日本^)
        echo Title=Unfreezer ヘルプ
        echo.
        echo [FILES]
        echo index.html
        echo usage.html
        echo formats.html
    )
    > "help\Unfreezer.hhc" (
        echo ^<HTML^>^<BODY^>^<UL^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="Unfreezer 概要"^>^<param name="Local" value="index.html"^>^</OBJECT^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="基本的な使い方"^>^<param name="Local" value="usage.html"^>^</OBJECT^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="対応形式一覧"^>^<param name="Local" value="formats.html"^>^</OBJECT^>
        echo ^</UL^>^</BODY^>^</HTML^>
    )
    > "help\Unfreezer.hhk" (
        echo ^<HTML^>^<BODY^>^<UL^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="圧縮"^>^<param name="Local" value="usage.html"^>^</OBJECT^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="解凍"^>^<param name="Local" value="usage.html"^>^</OBJECT^>
        echo ^<LI^>^<OBJECT type="text/sitemap"^>^<param name="Name" value="対応形式"^>^<param name="Local" value="formats.html"^>^</OBJECT^>
        echo ^</UL^>^</BODY^>^</HTML^>
    )
    > "help\index.html" (
        echo ^<html^>^<head^>^<meta http-equiv="Content-Type" content="text/html; charset=shift_jis"^>^<title^>Unfreezer 概要^</title^>^</head^>
        echo ^<body^>^<h1^>Unfreezer ヘルプ^</h1^>
        echo ^<p^>Windows向けの軽量・高速な圧縮・解凍ソフトウェアです。管理者権限不要で動作し、45種類以上のアーカイブ形式に対応しています。^</p^>
        echo ^<p^>^<a href="usage.html"^>基本的な使い方^</a^> ^| ^<a href="formats.html"^>対応形式一覧^</a^>^</p^>
        echo ^</body^>^</html^>
    )
    > "help\usage.html" (
        echo ^<html^>^<head^>^<meta http-equiv="Content-Type" content="text/html; charset=shift_jis"^>^<title^>基本的な使い方^</title^>^</head^>
        echo ^<body^>^<h1^>基本的な使い方^</h1^>
        echo ^<h2^>解凍^</h2^>^<p^>アーカイブファイルをダブルクリックするか、Unfreezer.exe にドラッグ＆ドロップすると自動的に展開されます。二重フォルダを防止するスマート解凍に対応しています。^</p^>
        echo ^<h2^>圧縮^</h2^>^<p^>複数のファイルやフォルダをドラッグ＆ドロップするか、右クリックの「送る」または「新規作成」から圧縮ウィザードを起動できます。^</p^>
        echo ^<p^>^<a href="index.html"^>トップへ戻る^</a^>^</p^>
        echo ^</body^>^</html^>
    )
    > "help\formats.html" (
        echo ^<html^>^<head^>^<meta http-equiv="Content-Type" content="text/html; charset=shift_jis"^>^<title^>対応形式一覧^</title^>^</head^>
        echo ^<body^>^<h1^>対応形式一覧^</h1^>
        echo ^<p^>ZIP, 7Z, RAR, TAR, GZ, BZ2, XZ, ZST, WIM, ISO, CAB, LZH, ARJ など45種類以上の形式の展開および主要形式の作成に対応しています。^</p^>
        echo ^<p^>^<a href="index.html"^>トップへ戻る^</a^>^</p^>
        echo ^</body^>^</html^>
    )
)

if defined HHC (
    echo [CHM] Compiling Unfreezer.chm using %HHC%...
    "%HHC%" "help\Unfreezer.hhp"
    if not exist "build\Unfreezer.chm" (
        echo [ERROR] Failed to compile HTML Help Unfreezer.chm.
        exit /b 1
    )
) else (
    echo [WARN] hhc.exe not found. Copying HTML help files to build\help instead...
    if not exist "build\help" mkdir "build\help"
    copy /y "help\*.html" "build\help\" >nul
)

echo Compile completed successfully.
exit /b 0
