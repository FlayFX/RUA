param(
    [ValidateSet("Visual","Coop","Bench","Cycle","Drum")][string]$Mode="Visual",
    [ValidateRange(1,4)][int]$Players=2,
    [ValidateSet("Windows","Preview","Atelier")][string]$Player="Windows",
    [ValidatePattern('^\d{3,4} \d{3,4}$')][string]$Size="1440 810",
    [ValidateRange(1,6)][int]$Days=1,
    [switch]$Accelerate,
    [ValidateSet("Auto","D3D11","D3D12")][string]$Graphics="D3D11"
)
$ErrorActionPreference="Stop"
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$exe=Join-Path $project "Builds/$Player/RUA.exe"
$dir=Join-Path $project "Logs"
if (!(Test-Path -LiteralPath $exe)) { throw "Compiler la version Windows avant les essais." }
[System.IO.Directory]::CreateDirectory($dir) | Out-Null
$invalid="Exception:|RUA_FAIL|Shader error|Unable to load font|Can.t Generate Mesh|MissingReference|RUA_SAVE_ERROR"
if ($Mode -eq "Visual" -or $Mode -eq "Bench") {
    $role=if($Mode -eq "Visual"){"ruaCheck"}else{"ruaBench"}
    $log=Join-Path $dir "$role.log"
    $start=Get-Date
    & (Join-Path $PSScriptRoot "Surface.ps1") -Player $Player -Role $role -Size $Size -Timeout 240 -Graphics $Graphics
    if ((Select-String -Path $log -Pattern $invalid -Quiet)) {throw "Erreur dans $log"}
    if ($Mode -eq "Visual") {
        foreach ($marker in @("RUA_CAPTURE_OK","RUA_ROUTE_OK","RUA_DISK_OK","RUA_ARCHIVE_OK","RUA_RACK_OK","RUA_DECOR_OK","RUA_STATION_OK")){
            if(!(Select-String -Path $log -Pattern $marker -Quiet)){throw "$marker absent dans $log"}
        }
        foreach ($image in @("00-accueil","02-marche","06-appart","11-hud","12-inventaire","13-catalogue","14-creation","15-affaires","43-facade","45-mondes","47-archives","48-interaction","49-etagere","50-deplacement","51-renovation","53-jardin","54-decorative","55-objets","62-crepuscule","72-gare","77-studio")){
            $f=Get-Item -LiteralPath (Join-Path $dir "Captures/$image.png")
            if($f.Length -lt 30000 -or $f.LastWriteTime -lt $start){throw "Image vide ou perimee $image"}
        }
    } else {
        if(!(Select-String -Path $log -Pattern "RUA_BENCH_OK" -Quiet)){throw "Essai de performance incomplet"}
        Get-Content $log|Select-String '^RUA_BENCH'
    }
    return
}
if ($Mode -eq "Coop" -and $Players -lt 2) {throw "Deux profils au minimum"}
$cycle=$Mode -eq "Cycle"
$drum=$Mode -eq "Drum"
if($drum -and ($Players -ne 2 -or $Player -ne "Atelier")){throw "Le test du fût exige deux joueurs sous Atelier."}
$group=if($Players -eq 4){"-four"}elseif($Players -eq 3){"-three"}elseif($Players -eq 1){"-solo"}else{""}
$prefix=if($drum){"drum-2"}elseif($cycle){"cycle-$Players"}else{"coop-$Players"}
$extra=if($cycle){"-ruaCycle -days $Days"}else{""}
$api=if($Graphics -eq "Auto"){""}else{"-force-"+$Graphics.ToLowerInvariant()}
function Start-RuaTest([int]$id) {
    $role=if($id -eq 1){"ruaHost"}else{"ruaClient"}
    $log=Join-Path $dir "$prefix-p$id.log"
    $cmd="-$role -p$id $group $extra -screen-width 800 -screen-height 450 -screen-fullscreen 0 $api -logFile ""$log"""
    $app=Start-Process -FilePath $exe -ArgumentList $cmd -WorkingDirectory (Split-Path $exe) -WindowStyle Hidden -PassThru
    [pscustomobject]@{Process=$app; Log=$log; Role=$role;Id=$id}
}
if($Accelerate){$extra+=" -accelerate"}
if($drum){$extra="-ruaVrac"}elseif(!$cycle){$extra+=" -transfer "+[Guid]::NewGuid().ToString("N")}
$jobs=@()
$failed=$false
try {
    $start=Get-Date
    $jobs+=Start-RuaTest 1
    $limit=(Get-Date).AddSeconds(50)
    while((Get-Date) -lt $limit -and !$jobs[0].Process.HasExited){
        if((Test-Path $jobs[0].Log) -and (Get-Item $jobs[0].Log).LastWriteTime -ge $start -and (Select-String -Path $jobs[0].Log -Pattern 'RUA_NET_READY' -Quiet)){break}
        Start-Sleep -Milliseconds 250
    }
    if(!(Select-String -Path $jobs[0].Log -Pattern 'RUA_NET_READY' -Quiet)){throw "Hote de test indisponible"}
    for($i=2;$i -le $Players;$i++) { $jobs+=Start-RuaTest $i }
    $limit=(Get-Date).AddSeconds(100)
    if($cycle){$limit=(Get-Date).AddSeconds(1500*$Days+110)}
    $ok=if($drum){"RUA_DRUM_PAIR_OK"}elseif($cycle){"RUA_CYCLE_OK"}else{"RUA_NET_OK"}
    foreach ($job in $jobs){
        $app=$job.Process
        $ms=[int][Math]::Max(1000,($limit-(Get-Date)).TotalMilliseconds)
        if (!$app.WaitForExit($ms)){
            throw "Delai depasse pour $($job.Log)"
        }
        Write-Host "Profil $($job.Id)"
        Get-Content $job.Log | Select-String 'RUA_|Exception|Error|FAILED' | Select-Object -Last 6
        if(!$cycle -and !$drum -and $Player -eq "Atelier" -and $job.Id -eq 1 -and !(Select-String -Path $job.Log -SimpleMatch "RUA_HAND_COOP_OK" -Quiet)){ $failed=$true }
        if(!$cycle -and !$drum -and !(Select-String -Path $job.Log -SimpleMatch "RUA_ASCENT_OK players=$Players profil=$($job.Id)" -Quiet)){ $failed=$true }
        if($cycle -and $Players -gt 1 -and $job.Id -le 2 -and !(Select-String -Path $job.Log -Pattern "RUA_SHARED_RACK_OK" -Quiet)){ $failed=$true }
        if($app.ExitCode -ne 0 -or !(Select-String -Path $job.Log -Pattern $ok -Quiet) -or
           (Select-String -Path $job.Log -Pattern $invalid -Quiet)){ $failed=$true }
    }
} finally {
    foreach($job in $jobs){ if(!$job.Process.HasExited){ $job.Process.Kill() } }
}
if($failed){ throw "Verification $Mode en echec. Consulter les journaux dans $dir." }
