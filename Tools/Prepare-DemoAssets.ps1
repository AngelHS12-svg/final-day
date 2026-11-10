$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskPaletteDirectory = Join-Path $taskRoot 'Assets\FinalDay\Art\SurvivalPalette'
New-Item -ItemType Directory -Path $taskPaletteDirectory -Force | Out-Null
$taskTemplate = Get-Content -LiteralPath (Join-Path $taskRoot 'Assets\FinalDay\Art\PrototypeMaterials\Plaster.mat') -Raw
$taskColors = [ordered]@{
    grass='0.30,0.39,0.25'; grassLight='0.40,0.48,0.29'; dirt='0.43,0.36,0.25'; road='0.29,0.31,0.29'
    plaster='0.72,0.68,0.51'; trim='0.33,0.42,0.39'; wood='0.39,0.26,0.16'; roof='0.25,0.31,0.32'
    metal='0.33,0.40,0.43'; dark='0.11,0.15,0.16'; cream='0.92,0.88,0.72'; medical='0.75,0.19,0.16'
    orange='0.95,0.56,0.20'; leaf='0.20,0.34,0.26'; leafLight='0.36,0.48,0.28'; bark='0.28,0.22,0.15'
    skin='0.68,0.48,0.33'; jacket='0.23,0.43,0.45'; pants='0.20,0.25,0.29'; zombie='0.49,0.59,0.36'
    mutant='0.62,0.69,0.29'; blood='0.42,0.14,0.12'; glass='0.34,0.60,0.60'; tracer='1,0.80,0.34'; safe='0.58,0.76,0.38'
}
$taskReferences = @()
foreach ($taskEntry in $taskColors.GetEnumerator()) {
    $taskMaterialPath = Join-Path $taskPaletteDirectory ($taskEntry.Key + '.mat')
    if (-not (Test-Path -LiteralPath $taskMaterialPath)) {
        $taskChannels = $taskEntry.Value.Split(',')
        $taskColor = "{r: $($taskChannels[0]), g: $($taskChannels[1]), b: $($taskChannels[2]), a: 1}"
        $taskMaterial = $taskTemplate -replace 'm_Name: Plaster', ('m_Name: FD_' + $taskEntry.Key)
        $taskMaterial = $taskMaterial -replace '(?m)(- _BaseColor: )\{[^}]+\}', ('$1' + $taskColor)
        $taskMaterial = $taskMaterial -replace '(?m)(- _Color: )\{[^}]+\}', ('$1' + $taskColor)
        $taskMaterial = $taskMaterial -replace 'm_EnableInstancingVariants: 0','m_EnableInstancingVariants: 1'
        Set-Content -LiteralPath $taskMaterialPath -Value $taskMaterial -Encoding UTF8
    }
    $taskMetaPath = $taskMaterialPath + '.meta'
    if (-not (Test-Path -LiteralPath $taskMetaPath)) {
        $taskGuid = [guid]::NewGuid().ToString('N')
        Set-Content -LiteralPath $taskMetaPath -Encoding UTF8 -Value @"
fileFormatVersion: 2
guid: $taskGuid
NativeFormatImporter:
  externalObjects: {}
  mainObjectFileID: 2100000
  userData:
  assetBundleName:
  assetBundleVariant:
"@
    }
    $taskGuid = [regex]::Match((Get-Content -LiteralPath $taskMetaPath -Raw),'guid: ([a-f0-9]+)').Groups[1].Value
    $taskReferences += "  - {fileID: 2100000, guid: $taskGuid, type: 2}"
}
$taskScriptMeta = Join-Path $taskRoot 'Assets\FinalDay\Scripts\SurvivalDemoBootstrap.cs.meta'
if (-not (Test-Path -LiteralPath $taskScriptMeta)) {
    Set-Content -LiteralPath $taskScriptMeta -Encoding UTF8 -Value ("fileFormatVersion: 2`nguid: " + [guid]::NewGuid().ToString('N'))
}
$taskScriptGuid = [regex]::Match((Get-Content -LiteralPath $taskScriptMeta -Raw),'guid: ([a-f0-9]+)').Groups[1].Value
$taskScenePath = Join-Path $taskRoot 'Assets\FinalDay\Scenes\SurvivalDemo.unity'
if (-not (Test-Path -LiteralPath $taskScenePath)) {
    $taskPaletteYaml = $taskReferences -join "`n"
    Set-Content -LiteralPath $taskScenePath -Encoding UTF8 -Value @"
%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!1 &1000
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 1001}
  - component: {fileID: 1002}
  m_Layer: 0
  m_Name: Final Day - Demo jugable
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &1001
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1000}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &1002
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1000}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: $taskScriptGuid, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  palette:
$taskPaletteYaml
--- !u!1660057539 &9223372036854775807
SceneRoots:
  m_ObjectHideFlags: 0
  m_Roots:
  - {fileID: 1001}
"@
}
$taskSceneMeta = $taskScenePath + '.meta'
if (-not (Test-Path -LiteralPath $taskSceneMeta)) {
    Set-Content -LiteralPath $taskSceneMeta -Encoding UTF8 -Value ("fileFormatVersion: 2`nguid: " + [guid]::NewGuid().ToString('N'))
}
$taskSceneGuid = [regex]::Match((Get-Content -LiteralPath $taskSceneMeta -Raw),'guid: ([a-f0-9]+)').Groups[1].Value
$taskBuildSettingsPath = Join-Path $taskRoot 'ProjectSettings\EditorBuildSettings.asset'
$taskBuildSettings = Get-Content -LiteralPath $taskBuildSettingsPath -Raw
if ($taskBuildSettings -notmatch 'Assets/FinalDay/Scenes/SurvivalDemo.unity') {
    $taskNewScene = "  m_Scenes:`n  - enabled: 1`n    path: Assets/FinalDay/Scenes/SurvivalDemo.unity`n    guid: $taskSceneGuid`n"
    $taskBuildSettings = $taskBuildSettings -replace '  m_Scenes:\r?\n',$taskNewScene
    Set-Content -LiteralPath $taskBuildSettingsPath -Encoding UTF8 -Value $taskBuildSettings
}
Write-Output 'Survival demo scene and 25 original materials are prepared.'
