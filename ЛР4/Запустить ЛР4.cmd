@echo off
setlocal DisableDelayedExpansion
set "APP=%~dp0RaceLog\bin\Release\net10.0-windows\RaceLog.exe"
if not exist "%APP%" goto missing

start "" /wait "%APP%"
set "RACELOG_EXIT=%ERRORLEVEL%"
if "%RACELOG_EXIT%"=="0" exit /b 0
echo RaceLog exit code: %RACELOG_EXIT%
echo This build uses .NET Desktop Runtime 10 for Windows x64.
pause
exit /b %RACELOG_EXIT%

:missing
echo RaceLog.exe not found. Extract the entire ZIP into one folder.
echo To build from source, open RaceLog.sln in Visual Studio 2026.
pause
exit /b 1
