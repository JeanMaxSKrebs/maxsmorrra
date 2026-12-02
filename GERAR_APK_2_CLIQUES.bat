@echo off
setlocal EnableExtensions
title MAXSMORRA - APK Meta Quest
cd /d "%~dp0"

echo.
echo ==========================================
echo       MAXSMORRA - GERAR APK QUEST
echo ==========================================
echo.

REM Read the exact Unity editor version required by this project.
for /f "usebackq delims=" %%V in (`powershell -NoProfile -ExecutionPolicy Bypass -Command "$line=Get-Content 'ProjectSettings/ProjectVersion.txt' | Where-Object { $_ -like 'm_EditorVersion:*' } | Select-Object -First 1; if($line){$line.Split(':',2)[1].Trim()}"`) do set "UNITY_VERSION=%%V"

if not defined UNITY_VERSION (
    echo ERRO: nao consegui ler ProjectSettings\ProjectVersion.txt
    pause
    exit /b 1
)

REM Search common Unity Hub installation folders for this exact editor version.
for /f "usebackq delims=" %%I in (`powershell -NoProfile -ExecutionPolicy Bypass -Command "$v='%UNITY_VERSION%'; $roots=@((Join-Path $env:ProgramFiles 'Unity/Hub/Editor'),(Join-Path $env:ProgramFiles 'Unity'),(Join-Path ${env:ProgramFiles(x86)} 'Unity/Hub/Editor'),'C:/Unity/Hub/Editor','D:/Unity/Hub/Editor','D:/Program Files/Unity/Hub/Editor'); foreach($r in $roots){if(Test-Path $r){$p=Join-Path (Join-Path $r $v) 'Editor/Unity.exe'; if(Test-Path $p){$p; exit}}}"`) do set "UNITY_EXE=%%I"

if not defined UNITY_EXE (
    echo ERRO: Unity %UNITY_VERSION% nao foi encontrado nos caminhos padrao.
    echo Abra o Unity Hub e confirme que essa versao esta instalada.
    echo Versao exigida pelo projeto: %UNITY_VERSION%
    pause
    exit /b 1
)

if not exist "Builds\Android" mkdir "Builds\Android"

echo Unity: %UNITY_EXE%
echo Projeto: %CD%
echo.
echo O build vai iniciar automaticamente.
echo Aguarde. A primeira compilacao pode demorar bastante.
echo.

"%UNITY_EXE%" -batchmode -quit -projectPath "%CD%" -buildTarget Android -executeMethod MAXSMORRASetupAndBuild.BuildAndroidBatch -logFile "%CD%\Builds\Android\MAXSMORRA_Build.log"
set "BUILD_EXIT=%ERRORLEVEL%"

echo.
if "%BUILD_EXIT%"=="0" (
    if exist "Builds\Android\MAXSMORRA.apk" (
        echo ==========================================
        echo BUILD CONCLUIDO!
        echo APK: %CD%\Builds\Android\MAXSMORRA.apk
        echo ==========================================
    ) else (
        echo ERRO: Unity terminou sem gerar o APK.
        echo Consulte Builds\Android\MAXSMORRA_Build.log
        set "BUILD_EXIT=1"
    )
) else (
    echo BUILD FALHOU. Consulte:
    echo %CD%\Builds\Android\MAXSMORRA_Build.log
)
echo.
pause
exit /b %BUILD_EXIT%
