$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskDocx = Join-Path $taskRoot 'Entrega\Avance de Videojuego Final Day.docx'
$taskRenderDir = Join-Path $taskRoot '.validation\ReporteRender'
New-Item -ItemType Directory -Path $taskRenderDir -Force | Out-Null
$taskPdf = Join-Path $taskRenderDir 'Avance de Videojuego Final Day.pdf'
$taskWord = $null
$taskDocument = $null
try {
    $taskWord = New-Object -ComObject Word.Application
    $taskWord.Visible = $false
    $taskWord.DisplayAlerts = 0
    $taskDocument = $taskWord.Documents.Open($taskDocx,$false,$true,$false)
    $taskDocument.Repaginate()
    $taskDocument.ExportAsFixedFormat($taskPdf,17)
    Write-Output "Exported PDF: $taskPdf"
    Write-Output "Pages: $($taskDocument.ComputeStatistics(2))"
} finally {
    if ($null -ne $taskDocument) { $taskDocument.Close(0); [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($taskDocument) }
    if ($null -ne $taskWord) { $taskWord.Quit(0); [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($taskWord) }
}
$taskPoppler = 'C:\Users\angel\.cache\codex-runtimes\codex-primary-runtime\dependencies\native\poppler\Library\bin\pdftoppm.exe'
& $taskPoppler -r 125 -png $taskPdf (Join-Path $taskRenderDir 'page')
if ($LASTEXITCODE -ne 0) { throw 'PDF rasterization failed.' }
