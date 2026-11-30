$ErrorActionPreference='Stop'
$taskRoot=Split-Path -Parent $PSScriptRoot
$taskBuild=Join-Path $taskRoot 'Builds/FinalDayRelease'
$taskZip=Join-Path $taskRoot '.validation/Master-instalacion-limpia.zip'
$taskInstall=Join-Path $taskRoot ('.validation/Instalacion limpia Master-'+[Guid]::NewGuid().ToString('N'))
$taskFiles=Get-ChildItem -LiteralPath $taskBuild | Where-Object {$_.Name -notlike '*_DoNotShip' -and $_.Name -ne 'Capturas'}
Compress-Archive -LiteralPath @($taskFiles.FullName) -DestinationPath $taskZip -Force
Expand-Archive -LiteralPath $taskZip -DestinationPath $taskInstall
$taskEvidence=Join-Path $taskRoot 'Docs/QA/Instalacion-local'
New-Item -ItemType Directory -Path $taskEvidence -Force | Out-Null
foreach($taskResolution in @(@(1024,768),@(1920,1080),@(2560,1080))){
    $taskLabel=$taskResolution[0].ToString()+'x'+$taskResolution[1]
    & (Join-Path $PSScriptRoot 'Test-WindowsJourney.ps1') -BuildDirectory $taskInstall -OutputDirectory (Join-Path $taskEvidence $taskLabel) -ScreenWidth $taskResolution[0] -ScreenHeight $taskResolution[1] -Screenshots -Visible
}
& (Join-Path $PSScriptRoot 'Test-WindowsJourney.ps1') -BuildDirectory $taskInstall -OutputDirectory (Join-Path $taskEvidence 'Resistencia-720p') -ScreenWidth 1280 -ScreenHeight 720 -Endurance -Screenshots -Visible -TimeoutSeconds 1100
@{scope='Fresh extraction on the same physical computer; not another device or human beta.';installation=$taskInstall;version='1.0.0';resolutions=@('1024x768','1920x1080','2560x1080');endurance='At least 300 sampled gameplay seconds at 720p with 60 FPS diagnostic cap.'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $taskEvidence 'instalacion.json') -Encoding utf8
