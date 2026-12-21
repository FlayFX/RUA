param(
    [switch]$ReusePlayer,
    [ValidateRange(0,6)][int]$Days=0,
    [ValidateRange(1,4)][int]$Players=4,
    [switch]$ScreenMatrix,
    [ValidateSet("Auto","D3D11","D3D12")][string]$Graphics="D3D11",
    [ValidateSet("Windows","Preview","Atelier")][string]$Player="Windows"
)
$ErrorActionPreference="Stop"
if($Player -eq "Atelier" -and !$ReusePlayer){throw "Utiliser -ReusePlayer pour le lecteur Atelier"}
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$logs=Join-Path $root "Logs"
$run=Join-Path $logs ("Controle-"+(Get-Date -Format 'yyyyMMdd-HHmmss'))
[System.IO.Directory]::CreateDirectory($run)|Out-Null
$passed=New-Object System.Collections.Generic.List[string]
function Register-RuaResult([string]$name,[string]$log){
    Copy-Item -LiteralPath $log -Destination (Join-Path $run "$name.log")
    $passed.Add($name)
    Write-Output ("OK "+$name)
}
function Invoke-RuaVisual([string]$size){
    $key=$size.Replace(" ","x")
    $started=Get-Date
    & (Join-Path $PSScriptRoot Verify.ps1) -Player $Player -Mode Visual -Size $size -Graphics $Graphics
    $previews=Join-Path $run $key
    [System.IO.Directory]::CreateDirectory($previews)|Out-Null
    foreach($png in @(
        "00-accueil","06-appart","07-lit","11-hud","12-inventaire","13-catalogue","15-affaires","16-options",
        "18-telephone","20-commandes","21-embleme","28-tenue","30-orga","34-placement","36-quetes","40-guidage",
        "42-reprise","43-facade","45-mondes","47-archives","48-interaction","49-etagere","50-deplacement",
        "51-renovation","52-apercu","53-jardin","54-decorative","55-objets","56-fete","57-blocs","58-demeures",
        "59-fontaine","60-kiosque","61-residentiel","62-crepuscule","63-jeu","64-son","65-touches",
        "66-parametres","67-affichage","68-pause","69-sac-charge",
        "70-parc","71-ruelle","72-gare","73-hangar","74-quai","75-porte","76-escalier","77-studio","78-charpente","79-table","80-travaux","81-choix-1","81-choix-2","81-choix-3","81-choix-4","82-tenue","83-amenager",
        "84-literie","85-cuisine","86-bureau","87-nuit-studio","88-armoire","89-etageres","90-caisse"
    )){
        # Les lecteurs et les resolutions partagent Logs/Captures.
        $image=Get-Item -LiteralPath (Join-Path $logs "Captures/$png.png")
        if($image.LastWriteTime -lt $started -or $image.Length -lt 30000){throw "Image vide ou perimee ($Player $key) : $png"}
        Copy-Item -LiteralPath $image.FullName -Destination $previews
    }
    Register-RuaResult "Visuel-$key" (Join-Path $logs "ruaCheck.log")
    if($Player -eq "Atelier"){
        $startCity=Get-Date
        & (Join-Path $PSScriptRoot Surface.ps1) -Player Atelier -Role ruaVille -Size $size -Graphics $Graphics
        $shots=@(Get-ChildItem -LiteralPath (Join-Path $logs 'Captures') -Filter 'ville-*.png'|Where-Object {$_.LastWriteTime -ge $startCity -and $_.Length -gt 30000})
        foreach($name in @('menu','hud','pause','options','sac')){
            foreach($i in 0..4){
                if($shots.Name -notcontains "ville-$name-$i.png"){throw "Image de la ville manquante : $key $name $i"}
            }
        }
        $shots | Copy-Item -Destination $previews
        Register-RuaResult "Ville-$key" (Join-Path $logs "ruaVille.log")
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
        & (Join-Path $PSScriptRoot Build.ps1) -Mode $Player
        $build=Get-ChildItem -LiteralPath $logs -Filter "Unity-$Player-*.log"|Sort-Object LastWriteTime -Descending|Select-Object -First 1
        Register-RuaResult $Player $build.FullName
    }
    if($ScreenMatrix){
        foreach($size in @("1280 720","1280 960","2560 1080")){ Invoke-RuaVisual $size }
    }
    Invoke-RuaVisual "1920 1080"
    foreach($n in @(2,3,4)){
        & (Join-Path $PSScriptRoot Verify.ps1) -Player $Player -Mode Coop -Players $n -Graphics $Graphics
        foreach($j in 1..$n) {
            $path=Join-Path $logs "coop-$n-p$j.log"
            if($j -le 2 -and !(Select-String -Path $path -Pattern "RUA_TRANSFER_OK" -Quiet)){throw "Transfert du profil $j non confirme"}
            Register-RuaResult "Coop-$n-P$j" $path
        }
    }
    & (Join-Path $PSScriptRoot Verify.ps1) -Player $Player -Mode Bench -Size "1920 1080" -Graphics $Graphics
    Register-RuaResult "Performance" (Join-Path $logs "ruaBench.log")
    if($Days -gt 0) {
        & (Join-Path $PSScriptRoot Verify.ps1) -Player $Player -Mode Cycle -Days $Days -Players $Players -Graphics $Graphics
        foreach($j in 1..$Players){
            Register-RuaResult "Endurance-$Players-P$j" (Join-Path $logs "cycle-$Players-p$j.log")
        }
    }
    Write-Output "RUA_SUITE_OK"
}finally{
    [pscustomobject]@{ start=$begin.ToString('o');end=(Get-Date).ToString('o');player=$Player;reusePlayer=$ReusePlayer.IsPresent;graphics=$Graphics;completed=$passed }|ConvertTo-Json -Depth 3|Set-Content -LiteralPath (Join-Path $run "resultats.json") -Encoding UTF8
    Write-Output $run
}
