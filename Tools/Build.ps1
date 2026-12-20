param(
    [ValidateSet("Windows", "Preview", "Checks")][string]$Mode = "Windows",
    [string]$Editor = "C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
)
$ErrorActionPreference = "Stop"
$project = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
if (-not (Test-Path -LiteralPath $Editor)) { throw "Editeur Unity absent : $Editor" }
if ($Mode -ne "Checks") {
    $player = [IO.Path]::GetFullPath((Join-Path $project "Builds/$Mode/RUA.exe"))
    if (Get-Process -Name RUA -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $player }) {
        throw "Le jeu est ouvert dans Builds/$Mode. Fermer ce lecteur avant sa recompilation."
    }
}
$dir = Join-Path $project "Logs"
[System.IO.Directory]::CreateDirectory($dir) | Out-Null
$log = Join-Path $dir ("Unity-" + $Mode + "-" + (Get-Date -Format 'yyyyMMdd-HHmmss') + ".log")
$target = if ($Mode -eq "Checks") { "Porto.Checks.Run" } else { "Porto.Delivery.Build" }
$arguments = "-batchmode -nographics -quit -projectPath ""$project"" -logFile ""$log"" -executeMethod $target"
if ($Mode -eq "Preview") { $arguments += " -ruaPreview" }
Write-Output "Unity • $Mode • $log"
$p = Start-Process -FilePath $Editor -ArgumentList $arguments -WorkingDirectory $project -WindowStyle Hidden -PassThru
$p.WaitForExit()
$marker = if ($Mode -eq "Checks") { "RUA_CHECKS_OK" } else { "RUA_BUILD_OK" }
if ($p.ExitCode -ne 0 -or !(Select-String -Path $log -Pattern $marker -Quiet)) {
    Select-String -Path $log -Pattern "error CS|error [A-Z]|RUA FAIL|Exception:|Shader error|Aborting|Failed" | Select-Object -Last 16
    throw "Echec Unity ($($p.ExitCode)). Consulter $log"
}
Select-String -Path $log -Pattern "RUA_CHECKS_OK|RUA_BUILD_OK" | ForEach-Object Line
