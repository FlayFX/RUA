param(
    [ValidateSet("EditMode","PlayMode")][string]$Mode="EditMode",
    [string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
)
$ErrorActionPreference="Stop"
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$dir=Join-Path $project "Logs"
[System.IO.Directory]::CreateDirectory($dir) | Out-Null
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$log=Join-Path $dir "Tests-$Mode-$stamp.log"
$report=Join-Path $dir "Tests-$Mode-$stamp.xml"
$graphics=if($Mode -eq "EditMode"){"-nographics"}else{"-force-d3d11"}
$command="-batchmode $graphics -projectPath ""$project"" -logFile ""$log"" -runTests -testPlatform $Mode -testResults ""$report"""
if(!(Test-Path -LiteralPath $Editor)){throw "Editeur introuvable"}
$started=Start-Process -FilePath $Editor -ArgumentList $command -WorkingDirectory $project -WindowStyle Hidden -PassThru
Write-Output "$Mode   $report"
$started.WaitForExit()
if(!(Test-Path -LiteralPath $report)){
    Select-String -Path $log -Pattern "error CS|[Ee]xception:|[Ss]hader error|Aborting|[Ee]rror parsing" | Select-Object -Last 12 | ForEach-Object Line
    throw "Pas de rapport NUnit. Voir $log"
}
[xml]$results=Get-Content -LiteralPath $report -Raw -Encoding UTF8
$run=$results.'test-run'
Write-Output "$Mode   total=$($run.total)  succes=$($run.passed)  erreurs=$($run.failed)  ignores=$($run.skipped)"
$results.SelectNodes('//test-case[@result!="Passed"]') | ForEach-Object {Write-Output "$($_.fullname) $($_.failure.message.InnerText)"}
if($started.ExitCode -ne 0 -or $run.result -ne "Passed" -or [int]$run.passed -lt 1 -or [int]$run.skipped -ne 0){
    throw "Echec $Mode. Voir $log"
}
