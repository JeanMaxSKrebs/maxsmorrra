@echo off
setlocal
title MAXSMORRA - Gerar APK Meta Quest
cd /d "%~dp0"

set "UNITY_VERSION=6000.6.9f1"
set "UNITY_EXE=%ProgramFiles%\Unity\Hub\Editor\%UNITY_VERSION%\Editor\Unity.exe"

if not exist "%UNITY_EXE%" (
    echo Unity nao encontrado no caminho padrao.
    set /p UNITY_EXE=Cole o caminho completo do Unity.exe e pressione ENTER:
)
if not exist "%UNITY_EXE%" (
    echo ERRO: Unity.exe nao encontrado.
    pause
    exit /b 1
)

if not exist "Builds\Android" mkdir "Builds\Android"

echo.
echo MAXSMORRA - BUILD APK PARA META QUEST
echo Feche o Unity Editor antes de continuar.
echo O arquivo sera salvo em Builds\Android\MAXSMORRA.apk
echo.
pause

"%UNITY_EXE%" -batchmode -quit -projectPath "%CD%" -buildTarget Android -executeMethod MAXSMORRASetupAndBuild.BuildAndroidBatch -logFile "%CD%\Builds\Android\MAXSMORRA_Build.log"
set "BUILD_EXIT=%ERRORLEVEL%"

echo.
if "%BUILD_EXIT%"=="0" (
    if exist "Builds\Android\MAXSMORRA.apk" (
        echo BUILD CONCLUIDO!
        echo %CD%\Builds\Android\MAXSMORRA.apk
    ) else (
        echo Unity terminou sem gerar o APK esperado.
        echo Consulte Builds\Android\MAXSMORRA_Build.log
    )
) else (
    echo BUILD FALHOU. Consulte Builds\Android\MAXSMORRA_Build.log
)
echo.
pause
exit /b %BUILD_EXIT%