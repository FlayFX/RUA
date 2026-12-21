param(
    [ValidateRange(1,4)][int[]]$Players=@(1,2,3,4),
    [ValidateRange(1,6)][int]$Days=1,
    [switch]$Accelerate,
    [ValidateSet("Windows","Preview","Atelier")][string]$Player="Windows",
    [ValidateSet("Auto","D3D11","D3D12")][string]$Graphics="D3D11"
)
# Ne travaille que sur les mondes temporaires de Verify. Une passe par effectif.
$ErrorActionPreference="Stop"
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$logs=Join-Path $root "Logs"
if(!$Players -or @($Players|Sort-Object -Unique).Count -ne $Players.Count) {throw "Choisir des effectifs distincts."}
if(!(Test-Path -LiteralPath (Join-Path $root "Builds/$Player/RUA.exe"))){throw "Lecteur $Player absent."}
if(Get-CimInstance Win32_Process -Filter "Name='RUA.exe'"|Where-Object { $_.CommandLine -match '\s-ruaCycle\b' }) {
    throw "Une endurance utilise deja le port ou les journaux de cycle."
}
$run=Join-Path $logs ("Endurance-"+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $run -ErrorAction Stop|Out-Null
$results=@()
Write-Output $run
foreach($n in $Players) {
    $begin=Get-Date
    try {
        & (Join-Path $PSScriptRoot 'Verify.ps1') -Mode Cycle -Player $Player -Days $Days -Players $n -Accelerate:$Accelerate -Graphics $Graphics
    } finally {
        foreach($i in 1..$n) {
            $file=Join-Path $logs "cycle-$n-p$i.log"
            if((Test-Path -LiteralPath $file) -and (Get-Item -LiteralPath $file).LastWriteTime -ge $begin){
                Copy-Item -LiteralPath $file -Destination $run
            }
        }
    }
    $returns=0
    foreach($i in 1..$n) {
        $file=Join-Path $run "cycle-$n-p$i.log"
        $rows=Get-Content -LiteralPath $file -Encoding UTF8
        $marker="RUA_CYCLE_OK players=$n days=$Days quick=$($Accelerate.IsPresent) "
        if(!($rows -like "$marker*")){throw "Bilan absent dans $file"}
        $hours=@($rows -like "RUA_HOUR *")
        for($h=0;$h -lt 24*$Days;$h++) {
            if($hours[$h] -notlike "RUA_HOUR h=$h *"){throw "Mesure h+$h absente dans $file"}
        }
        if($i -eq 2){
            $returns=@($rows -like 'RUA_PASS Retour quotidien de P2*').Count
            if($returns -ne $Days){throw "Retour incomplet de P2 dans $file"}
        }
        if($i -ne 1){continue}
        $reads=@($rows -like 'RUA_PASS Lecture h+*').Count
        $exports=@($rows -like 'RUA_PASS Export h+*').Count
        $moves=@($rows -like 'RUA_PASS Rangement h+*').Count
        if($reads -ne 24*$Days -or $exports -ne 4*$Days -or $moves -ne 6*$Days){
            throw "Lectures, exports ou rangements incomplets dans $file"
        }
        # En mode accelere, une seule image peut franchir plusieurs minutes.
        if(!$Accelerate -and (@($rows -like "RUA_BOUNDARY * 22:00 open=False").Count -ne $Days -or
            @($rows -like "RUA_BOUNDARY * 07:00 open=True").Count -ne $Days)){
            throw "Heure de fermeture ou ouverture inattendue dans $file"
        }
    }
    $results += [pscustomobject]@{ player=$Player;graphics=$Graphics;players=$n;days=$Days;accelerated=$Accelerate.IsPresent
        seconds=[math]::Round(((Get-Date)-$begin).TotalSeconds,1);reads=$reads;exports=$exports;rackMoves=$moves;reconnections=$returns }
    ConvertTo-Json -InputObject $results | Set-Content -LiteralPath (Join-Path $run 'resultats.json') -Encoding UTF8
    "RUA_GROUP_OK $n"
}
"RUA_ENDURANCE_OK $run"
