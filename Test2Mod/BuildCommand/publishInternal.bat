@echo off

cd /d "%~dp0.."

echo Building and publishing Test2Mod...

dotnet publish Test2Mod.csproj --no-build

echo.
echo Publish finished with exit code: %ERRORLEVEL%

pause