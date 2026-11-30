param(
    [string]$BuildDirectory = '',
    [string]$OutputDirectory = '',
    [ValidateRange(60,600)][int]$TimeoutSeconds = 330
)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Get-WindowsPayload.ps1')
$taskRoot=Split-Path -Parent $PSScriptRoot
if([string]::IsNullOrWhiteSpace($BuildDirectory)){
    $BuildDirectory=if(Test-Path -LiteralPath (Join-Path $PSScriptRoot 'Final Day.exe')){$PSScriptRoot}else{'Builds/FinalDayRelease'}
}
if([string]::IsNullOrWhiteSpace($OutputDirectory)){
    $OutputDirectory=if(Test-Path -LiteralPath (Join-Path $PSScriptRoot 'Final Day.exe')){Join-Path $PSScriptRoot 'Resultados-QA'}else{'.validation/WindowsJourney'}
}
$taskBuild=if([IO.Path]::IsPathRooted($BuildDirectory)){$BuildDirectory}else{Join-Path $taskRoot $BuildDirectory}
$taskOutput=if([IO.Path]::IsPathRooted($OutputDirectory)){$OutputDirectory}else{Join-Path $taskRoot $OutputDirectory}
$taskExe=Join-Path $taskBuild 'Final Day.exe'
if(-not(Test-Path -LiteralPath $taskExe)){throw 'Compile or extract a build that includes StandaloneJourney first.'}
New-Item -ItemType Directory -Path $taskOutput -Force | Out-Null
$taskLog=Join-Path $taskOutput 'Player.log'
$taskLocalParent=Split-Path -Parent ([Environment]::GetFolderPath('LocalApplicationData'))
$taskUserSave=Join-Path $taskLocalParent 'LocalLow/DefaultCompany/Final Day/Refuge/profile-v1.json'
function Get-TaskFingerprint([string]$Path){if(Test-Path -LiteralPath $Path){return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash}; return 'ABSENT'}
$taskBefore=Get-TaskFingerprint $taskUserSave
$taskBackupBefore=Get-TaskFingerprint ($taskUserSave+'.bak')
$taskPayloadBefore=Get-FinalDayWindowsPayloadFingerprint $taskBuild
$taskArguments='--qa-journey -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile "'+$taskLog+'"'
$taskProcess=Start-Process -FilePath $taskExe -ArgumentList $taskArguments -WorkingDirectory $taskBuild -WindowStyle Hidden -PassThru
$taskClock=[Diagnostics.Stopwatch]::StartNew()
while(-not $taskProcess.WaitForExit(1000)){
    if($taskClock.Elapsed.TotalSeconds -gt $TimeoutSeconds){
        Stop-Process -Id $taskProcess.Id
        throw 'The diagnostic exceeded its deadline. Its owned process was stopped; inspect Player.log.'
    }
}
$taskLine=Get-Content -LiteralPath $taskLog -Encoding utf8 | Where-Object {$_ -match '^FINAL_DAY_STANDALONE_QA: '} | Select-Object -Last 1
if($taskLine -notmatch '^FINAL_DAY_STANDALONE_QA: (Passed|Failed); (.+)$'){throw 'The Player did not produce a diagnostic result. Use a build with --qa-journey support.'}
$taskResultPath=$Matches[2]
$taskResult=Get-Content -LiteralPath $taskResultPath -Raw -Encoding utf8 | ConvertFrom-Json
Copy-Item -LiteralPath $taskResultPath -Destination (Join-Path $taskOutput 'resultado.json') -Force
$taskUnchanged=($taskBefore -eq (Get-TaskFingerprint $taskUserSave)) -and ($taskBackupBefore -eq (Get-TaskFingerprint ($taskUserSave+'.bak')))
$taskPayloadAfter=Get-FinalDayWindowsPayloadFingerprint $taskBuild
$taskSummary=[ordered]@{
    version=$taskResult.version
    result=$taskResult.result
    checks=$taskResult.checks.Count
    failed_checks=@($taskResult.checks | Where-Object {-not $_.passed}).Count
    player_errors=$taskResult.errors.Count
    player_exit_code=$taskProcess.ExitCode
    original_profile_unchanged=$taskUnchanged
    payload_sha256=$taskPayloadAfter
    payload_unchanged=($taskPayloadBefore -eq $taskPayloadAfter)
    evidence_directory=$taskOutput
    scope='Automated compiled-player journey. Not an external beta or another-computer validation.'
}
$taskSummary | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $taskOutput 'resumen.json') -Encoding utf8
$taskSummary | ConvertTo-Json -Compress
if($taskResult.result -ne 'Passed' -or $taskProcess.ExitCode -ne 0 -or -not $taskUnchanged -or $taskPayloadBefore -ne $taskPayloadAfter){throw 'Journey verification failed; inspect the diagnostic evidence.'}
