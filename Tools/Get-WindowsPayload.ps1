# Identify the actual executable, engine and game data. Documentation, launchers,
# logs and diagnostic results are deliberately outside this runtime fingerprint.
function Get-FinalDayWindowsPayloadFingerprint {
    param([Parameter(Mandatory)][string]$BuildDirectory)
    $taskPayloadRoot=(Resolve-Path -LiteralPath $BuildDirectory).Path.TrimEnd([char[]]'\/')
    foreach($taskRequired in @('Final Day.exe','UnityPlayer.dll','Final Day_Data')) {
        if(-not(Test-Path -LiteralPath (Join-Path $taskPayloadRoot $taskRequired))){throw 'Not a complete Final Day Windows distribution.'}
    }
    [string[]]$taskPayloadEntries=@(Get-ChildItem -LiteralPath $taskPayloadRoot -Recurse -File | ForEach-Object {
        $taskRelative=$_.FullName.Substring($taskPayloadRoot.Length+1).Replace('\','/')
        $taskTop=$taskRelative.Split('/')[0]
        $taskIsRootBinary=($taskRelative -notlike '*/*') -and ($_.Extension -in @('.exe','.dll'))
        if($taskIsRootBinary -or $taskTop -in @('Final Day_Data','MonoBleedingEdge','D3D12')) {
            $taskHash=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
            $taskRelative+'|'+$_.Length.ToString([cultureinfo]::InvariantCulture)+'|'+$taskHash
        }
    })
    if($taskPayloadEntries.Count -lt 3){throw 'Runtime fingerprint is incomplete.'}
    [Array]::Sort($taskPayloadEntries,[StringComparer]::Ordinal)
    $taskHasher=[Security.Cryptography.SHA256]::Create()
    try {
        $taskBytes=[Text.Encoding]::UTF8.GetBytes(($taskPayloadEntries -join "`n"))
        return ([BitConverter]::ToString($taskHasher.ComputeHash($taskBytes))).Replace('-','').ToLowerInvariant()
    } finally { $taskHasher.Dispose() }
}
