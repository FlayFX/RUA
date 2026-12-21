param(
    [ValidateSet("Windows","Preview","Atelier")][string]$Player="Preview",
    [switch]$ReuseCaptures
)
$ErrorActionPreference="Stop"
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$log=Join-Path $project 'Logs/ruaArt.log'
$path=Join-Path $project 'Logs/Captures/Styles'
if(!$ReuseCaptures){
    & (Join-Path $PSScriptRoot 'Surface.ps1') -Player $Player -Role ruaArt -Size '1600 900' -Graphics Auto -Timeout 180
}
if(!(Select-String -Path $log -SimpleMatch 'RUA_ART_OK' -Quiet) -or
   (Select-String -Path $log -Pattern 'Exception:|RUA_FAIL|Shader error|MissingReference' -Quiet)){
    throw "Essai graphique incomplet. Voir $log"
}
$images=@{}
foreach($style in 0..5){
    foreach($scene in 'jardin','place','gare','salon','sorties','soir','hud'){
        $id="$style-$scene"
        $file=Get-Item -LiteralPath (Join-Path $path "$id.png")
        if($file.Length -lt 30000){throw "Capture incomplete pour $id"}
        $bytes=[IO.File]::ReadAllBytes($file.FullName)
        if($bytes[16] -ne 0 -or $bytes[17] -ne 0 -or $bytes[18] -ne 6 -or $bytes[19] -ne 64 -or
           $bytes[20] -ne 0 -or $bytes[21] -ne 0 -or $bytes[22] -ne 3 -or $bytes[23] -ne 132){
            throw "Format attendu 1600 x 900 pour $id"
        }
        $images[$id]='data:image/png;base64,'+[Convert]::ToBase64String($bytes)
    }
}
$template=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Styles.html'))
$html=$template.Replace('/* IMAGES */{}',($images|ConvertTo-Json -Compress))
$out=Join-Path $project 'Builds/RUA-Styles.html'
[IO.File]::WriteAllText($out,$html,[Text.UTF8Encoding]::new($false))
Write-Output $out
