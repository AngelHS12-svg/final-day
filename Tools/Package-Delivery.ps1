param(
    [ValidatePattern('^[A-Za-z0-9-]*$')][string]$Version = '',
    [string]$TestResults = 'Logs\FinalDay-EditMode.xml',
    [string]$AdvanceReport = 'Docs\AVANCE-UNIVERSIDAD.md'
)
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskBuild = Join-Path $taskRoot 'Builds\FinalDayDemo'
if (-not (Test-Path -LiteralPath (Join-Path $taskBuild 'Final Day.exe'))) {
    throw 'Build the Windows demo in Unity before packaging.'
}
$taskReportPath = Join-Path $taskRoot 'Logs\FinalDay-DemoBuild.txt'
if (-not (Test-Path -LiteralPath $taskReportPath) -or (Get-Content -LiteralPath $taskReportPath -Raw) -notmatch '^Succeeded') {
    throw 'A successful Unity build report is required before packaging.'
}
$taskDelivery = Join-Path $taskRoot 'Entrega'
if ($Version) { $taskDelivery = Join-Path $taskDelivery $Version }
New-Item -ItemType Directory -Path $taskDelivery -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs\ENTREGA-HOY.md') -Destination (Join-Path $taskBuild 'LEEME.md') -Force
$taskGameFiles = @(Get-ChildItem -LiteralPath $taskBuild | Where-Object { $_.Name -notlike '*_DoNotShip' -and $_.Name -ne 'Capturas' } | Select-Object -ExpandProperty FullName)
Compress-Archive -LiteralPath $taskGameFiles -DestinationPath (Join-Path $taskDelivery 'FinalDay-Demo-Windows.zip') -Force
$taskSource = @('Assets','Packages','ProjectSettings','SourceArt','Docs','Tools','README.md','.gitignore') | ForEach-Object { Join-Path $taskRoot $_ }
Compress-Archive -LiteralPath $taskSource -DestinationPath (Join-Path $taskDelivery 'FinalDay-Proyecto-Unity.zip') -Force
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs\ENTREGA-HOY.md') -Destination (Join-Path $taskDelivery 'Guia-de-la-demo.md') -Force
Copy-Item -LiteralPath (Join-Path $taskRoot $AdvanceReport) -Destination (Join-Path $taskDelivery 'Informe-de-avance.md') -Force
Copy-Item -LiteralPath $taskReportPath -Destination (Join-Path $taskDelivery 'Resultado-compilacion.txt') -Force
if (Test-Path -LiteralPath (Join-Path $taskRoot $TestResults)) {
    Copy-Item -LiteralPath (Join-Path $taskRoot $TestResults) -Destination (Join-Path $taskDelivery 'Resultados-pruebas.xml') -Force
}
Get-ChildItem -LiteralPath $taskDelivery | Select-Object Name,Length
