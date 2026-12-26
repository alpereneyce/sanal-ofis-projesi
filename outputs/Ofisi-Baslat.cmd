@echo off
setlocal
set "KIYI_SCRIPT=%~dp0Patron.ps1"
powershell.exe -NoProfile -Command "$cli=Get-Command pwsh.exe -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1; if($cli){$ps=$cli.Source}else{$pkg=Get-AppxPackage -Name 'OpenAI.CodexPrimaryRuntime*' | Sort-Object Version -Descending | Select-Object -First 1; if($pkg){$ps=Join-Path $pkg.InstallLocation 'dependencies\native\powershell\pwsh.exe'}}; if(!$ps -or !(Test-Path -LiteralPath $ps)){$ps=Join-Path $PSHOME 'powershell.exe'}; & $ps -NoProfile -File $env:KIYI_SCRIPT -OpenOffice; exit $LASTEXITCODE"
if errorlevel 1 pause
