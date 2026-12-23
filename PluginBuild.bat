@echo off
setlocal
if not defined UE_ROOT set "UE_ROOT=B:\UnrealEngine\UE_5.9"
set "UAT=%UE_ROOT%\Engine\Build\BatchFiles\RunUAT.bat"
set "PLUGIN=%~dp0Plugins\CCGen\CCGen.uplugin"
set "PACKAGE=%~dp0Builds\CCGen"

if not exist "%UAT%" (
    echo Set UE_ROOT to your Unreal Engine 5.9 installation directory.
    exit /b 1
)
if not exist "%PLUGIN%" exit /b 1
call "%UAT%" BuildPlugin -Plugin="%PLUGIN%" -Package="%PACKAGE%" -Rocket -TargetPlatforms=Win64
if errorlevel 1 exit /b 1
rem Keep the original FabURL and desktop platform list when UAT rewrites the descriptor.
copy /y "%PLUGIN%" "%PACKAGE%\CCGen.uplugin" >nul
exit /b %errorlevel%
