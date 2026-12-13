@echo off
cd /d "%~dp0"
set ASPNETCORE_ENVIRONMENT=Development
set DOTNET_STARTUP_HOOKS=
set ASPNETCORE_HOSTINGSTARTUPASSEMBLIES=
set DOTNET_MODIFIABLE_ASSEMBLIES=
where dotnet >nul 2>&1 || goto missing
dotnet --list-sdks
dotnet restore || goto fail
dotnet build --no-restore || goto fail
start "" powershell -NoProfile -Command "$u='http://localhost:5050'; for($i=0;$i -lt 60;$i++){try{Invoke-WebRequest -Uri $u -UseBasicParsing -TimeoutSec 2 | Out-Null; Start-Process $u; break}catch{Start-Sleep -Seconds 1}}"
dotnet run --no-build --no-launch-profile --urls http://localhost:5050
 goto fail
:missing
echo Install .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0
:fail
echo See the error above. Press any key to close.
pause
