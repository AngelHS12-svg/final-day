param(
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9.-]*$')][string]$Version = '1.0.0',
    [string]$BuildDirectory = 'Builds/FinalDayRelease',
    [string]$TestResults = 'Docs/QA/Resultados-pruebas.xml'
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Get-WindowsPayload.ps1')
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskBuild = Join-Path $taskRoot $BuildDirectory
$taskDelivery = Join-Path $taskRoot ('Entrega/v'+$Version)
$taskPdf = Join-Path $taskDelivery ('FinalDay-Portafolio-'+$Version+'.pdf')
$taskReportPath = Join-Path $taskRoot 'Logs/FinalDay-DemoBuild.txt'
if (-not (Test-Path -LiteralPath (Join-Path $taskBuild 'Final Day.exe'))) { throw 'Build Windows before packaging.' }
if (-not (Test-Path -LiteralPath $taskPdf)) { throw 'Generate and review the portfolio PDF before packaging.' }
if (-not (Test-Path -LiteralPath $taskReportPath) -or (Get-Content -LiteralPath $taskReportPath -Raw) -notmatch '^Succeeded; 0 errors;') { throw 'A successful Unity build report without errors is required.' }
[xml]$taskTests=Get-Content -LiteralPath (Join-Path $taskRoot $TestResults)
if ($taskTests.'test-run'.result -ne 'Passed' -or [int]$taskTests.'test-run'.failed -ne 0 -or [int]$taskTests.'test-run'.passed -lt 1) { throw 'Passing test evidence is required.' }
$taskJourney=Get-Content -LiteralPath (Join-Path $taskRoot 'Docs/QA/Recorrido-Player/resultado.json') -Raw -Encoding utf8 | ConvertFrom-Json
$taskJourneyGuard=Get-Content -LiteralPath (Join-Path $taskRoot 'Docs/QA/Recorrido-Player/resumen.json') -Raw -Encoding utf8 | ConvertFrom-Json
if($taskJourney.version -ne $Version -or $taskJourney.result -ne 'Passed' -or -not $taskJourneyGuard.original_profile_unchanged -or $taskJourneyGuard.player_exit_code -ne 0 -or $taskJourneyGuard.player_errors -ne 0){throw 'Matching compiled-player journey and profile protection evidence are required.'}
$taskPayload=Get-FinalDayWindowsPayloadFingerprint $taskBuild
if(-not $taskJourneyGuard.payload_unchanged -or $taskPayload -ne $taskJourneyGuard.payload_sha256){throw 'The Windows runtime payload differs from the tested build; packaging stopped.'}
New-Item -ItemType Directory -Path $taskDelivery -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs/MANUAL-WINDOWS.md') -Destination (Join-Path $taskBuild 'LEEME.md') -Force
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs/LICENCIAS-Y-CREDITOS.md') -Destination (Join-Path $taskBuild 'CREDITOS-Y-LICENCIAS.md') -Force
$taskGameFiles=@(Get-ChildItem -LiteralPath $taskBuild | Where-Object { $_.Name -notlike '*_DoNotShip' -and $_.Name -ne 'Capturas' } | Select-Object -ExpandProperty FullName)
$taskGameZip=Join-Path $taskDelivery ('FinalDay-'+$Version+'-Windows-x64.zip')
Compress-Archive -LiteralPath $taskGameFiles -DestinationPath $taskGameZip -Force
$taskSource=@('Assets','Packages','ProjectSettings','SourceArt','Docs','Tools','README.md','.gitignore','.gitattributes') | ForEach-Object { Join-Path $taskRoot $_ }
Compress-Archive -LiteralPath $taskSource -DestinationPath (Join-Path $taskDelivery ('FinalDay-'+$Version+'-Proyecto-Unity.zip')) -Force
$taskEvidence=Join-Path $taskDelivery 'Evidencias-QA'
New-Item -ItemType Directory -Path $taskEvidence -Force | Out-Null
Get-ChildItem -LiteralPath (Join-Path $taskRoot 'Docs/QA') -File | Copy-Item -Destination $taskEvidence -Force
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs/QA/Recorrido-Player') -Destination $taskEvidence -Recurse -Force
Copy-Item -LiteralPath (Join-Path $taskRoot 'Docs/QA/Instalacion-local') -Destination $taskEvidence -Recurse -Force
Copy-Item -LiteralPath $taskReportPath -Destination (Join-Path $taskEvidence 'Informe-compilacion.txt') -Force
$taskCommit=git -C $taskRoot rev-parse HEAD
@"
FINAL DAY $Version - ENTREGA WINDOWS

Para jugar: extrae FinalDay-$Version-Windows-x64.zip completo y abre Final Day.exe.
Para editar: extrae el proyecto o clona https://github.com/AngelHS12-svg/final-day.git.
Usa Unity 6000.0.37f1. Si el repositorio sigue privado requiere acceso autorizado.
El portafolio unico esta en FinalDay-Portafolio-$Version.pdf.

Commit del proyecto: $taskCommit
Pruebas: $($taskTests.'test-run'.passed) aprobadas; $($taskTests.'test-run'.failed) fallidas.
Build: $(Get-Content -LiteralPath $taskReportPath -Raw)

Estado: Release/Master Windows con QA local, instalacion limpia y prueba prolongada.
No se realizo beta humana externa ni prueba en otro hardware. Android esta fuera del alcance.
Los resultados de rendimiento se limitan al equipo y condiciones documentados.
"@ | Set-Content -LiteralPath (Join-Path $taskDelivery 'LEEME-ENTREGA.txt') -Encoding utf8
$taskHashPaths=@(Get-ChildItem -LiteralPath $taskDelivery -File | Where-Object { $_.Extension -in @('.zip','.pdf') })
$taskHashPaths | ForEach-Object { $taskHash=Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256; $taskHash.Hash.ToLowerInvariant()+'  '+$_.Name } | Set-Content -LiteralPath (Join-Path $taskDelivery 'SHA256SUMS.txt') -Encoding ascii
Get-ChildItem -LiteralPath $taskDelivery | Select-Object Name,Length
