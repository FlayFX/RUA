param(
    [switch]$ReusePlayer,
    [ValidateRange(0,6)][int]$Days=0,
    [ValidateRange(1,4)][int]$Players=4,
    [switch]$ScreenMatrix,
    [ValidateSet("Auto","D3D11","D3D12")][string]$Graphics="D3D11"
)
$ErrorActionPreference="Stop"
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$logs=Join-Path $root "Logs"
$run=Join-Path $logs ("Controle-"+(Get-Date -Format 'yyyyMMdd-HHmmss'))
[System.IO.Directory]::CreateDirectory($run)|Out-Null
$passed=New-Object System.Collections.Generic.List[string]
function Register-RuaResult([string]$name,[string]$log){
    $passed.Add($name)
    Copy-Item -LiteralPath $log -Destination (Join-Path $run "$name.log")
    Write-Output ("OK "+$name)
}
function Invoke-RuaVisual([string]$size){
    $key=$size.Replace(" ","x")
    & (Join-Path $PSScriptRoot Verify.ps1) -Mode Visual -Size $size -Graphics $Graphics
    Register-RuaResult "Visuel-$key" (Join-Path $logs "ruaCheck.log")
    $previews=Join-Path $run $key
    [System.IO.Directory]::CreateDirectory($previews)|Out-Null
    foreach($png in @("00-accueil","11-hud","12-inventaire","13-catalogue","16-options","18-telephone","21-embleme","28-tenue","34-placement","43-facade","45-mondes","47-archives","15-affaires","20-commandes","30-orga","36-quetes","40-guidage","42-reprise","48-interaction","49-etagere","50-deplacement","06-appart","07-lit","51-renovation","52-apercu","53-jardin","54-decorative","55-objets","56-fete","57-blocs","58-demeures","59-fontaine","60-kiosque","61-residentiel","62-crepuscule")){
        Copy-Item -LiteralPath (Join-Path $logs "Captures/$png.png") -Destination $previews
    }
}
$begin=Get-Date
try{
    if(!$ReusePlayer) {
        foreach($mode in @("EditMode","PlayMode")){
            & (Join-Path $PSScriptRoot Tests.ps1) -Mode $mode
            $xml=Get-ChildItem -LiteralPath $logs -Filter "Tests-$mode-*.xml" |Sort-Object LastWriteTime -Descending|Select-Object -First 1
            Copy-Item -LiteralPath $xml.FullName -Destination $run
            Register-RuaResult $mode ([System.IO.Path]::ChangeExtension($xml.FullName,".log"))
        }
        & (Join-Path $PSScriptRoot Build.ps1) -Mode Windows
        $build=Get-ChildItem -LiteralPath $logs -Filter "Unity-Windows-*.log"|Sort-Object LastWriteTime -Descending|Select-Object -First 1
        Register-RuaResult "Windows" $build.FullName
    }
    if($ScreenMatrix){
        foreach($size in @("1280 720","1280 960","2560 1080")){ Invoke-RuaVisual $size }
    }
    Invoke-RuaVisual "1920 1080"
    foreach($n in @(2,3,4)){
        & (Join-Path $PSScriptRoot Verify.ps1) -Mode Coop -Players $n -Graphics $Graphics
        foreach($j in 1..$n) {
            $path=Join-Path $logs "coop-$n-p$j.log"
            if($j -le 2 -and !(Select-String -Path $path -Pattern "RUA_TRANSFER_OK" -Quiet)){throw "Transfert du profil $j non confirme"}
            Register-RuaResult "Coop-$n-P$j" $path
        }
    }
    & (Join-Path $PSScriptRoot Verify.ps1) -Mode Bench -Size "1920 1080" -Graphics $Graphics
    Register-RuaResult "Performance" (Join-Path $logs "ruaBench.log")
    if($Days -gt 0) {
        & (Join-Path $PSScriptRoot Verify.ps1) -Mode Cycle -Days $Days -Players $Players -Graphics $Graphics
        foreach($j in 1..$Players){
            Register-RuaResult "Endurance-$Players-P$j" (Join-Path $logs "cycle-$Players-p$j.log")
        }
    }
    Write-Output "RUA_SUITE_OK"
}finally{
    [pscustomobject]@{ start=$begin.ToString('o');end=(Get-Date).ToString('o');graphics=$Graphics;completed=$passed }|ConvertTo-Json -Depth 3|Set-Content -LiteralPath (Join-Path $run "resultats.json") -Encoding UTF8
    Write-Output $run
}
