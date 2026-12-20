param(
    [Parameter(Mandatory=$true)][string]$Controle,
    [string]$Sources=(Join-Path $env:USERPROFILE "Documents/Coffre Obsidian/Projet Unity Steam/Sources/Interface")
)
# Assemble uniquement les originaux et les captures d'une passe terminee.
$ErrorActionPreference="Stop"
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..")).Path
$run=(Resolve-Path -LiteralPath $Controle).Path
$report=Get-Content -LiteralPath (Join-Path $run "resultats.json") -Raw -Encoding UTF8|ConvertFrom-Json
if($report.completed -notcontains "Visuel-1280x720"){throw "Relancer Qualify.ps1 avec -ScreenMatrix."}
$out=Join-Path $root "Builds"
[IO.Directory]::CreateDirectory($out)|Out-Null
$id=(Split-Path $run -Leaf) -replace '^Controle-',''
if ($id -notmatch '^\d{8}-\d{6}$'){ throw "Choisir un dossier Controle de Qualify.ps1." }
$dest=Join-Path $out ("Apercu-"+$id+".html")
if(Test-Path -LiteralPath $dest){throw "Apercu deja present dans $dest"}
function Read-RuaData([string]$path,[string]$format){
    $bytes=[IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $path).Path)
    if($bytes.Length -lt 4096){throw "Image incomplete : $path"}
    return "data:image/"+$format+";base64,"+[Convert]::ToBase64String($bytes)
}
$images=@{}
$captures=Join-Path $run "1280x720"
if(Test-Path -LiteralPath (Join-Path $captures "90-caisse.png")){
    # Les mires sont identiques d'une passe à l'autre. Ne pas substituer une maquette au jeu.
    $baseline=Join-Path $root "Logs/Avant-Patine"
    foreach($name in @(
        '77-studio','84-literie','79-table','86-bureau','85-cuisine','78-charpente','87-nuit-studio','80-travaux','82-tenue',
        '70-parc','71-ruelle','72-gare','73-hangar','74-quai','75-porte','76-escalier','90-caisse','88-armoire','89-etageres',
        '00-accueil','12-inventaire','13-catalogue','55-objets','15-affaires','21-embleme','30-orga','36-quetes','66-parametres','65-touches'
    )){
        $images[$name]=Read-RuaData (Join-Path $captures "$name.png") "png"
    }
    foreach($name in @('77-studio','79-table','78-charpente','73-hangar','74-quai','13-catalogue','55-objets')){
        $old=Join-Path $baseline "$name.png"
        if(Test-Path -LiteralPath $old){$images["avant-$name"]=Read-RuaData $old "png"}
    }
}else{
    foreach($num in 1..10){
        $id=$num.ToString("00")
        $images[$id]=Read-RuaData (Join-Path $Sources "UI-$id.jpg") "jpeg"
    }
    foreach($name in @("48-interaction","34-placement","21-embleme","15-affaires","30-orga","40-guidage","36-quetes","28-tenue","20-commandes","42-reprise","13-catalogue","43-facade")){
        $images[$name]=Read-RuaData (Join-Path $captures "$name.png") "png"
    }
    # Les passes antérieures au jardin restent consultables avec les seules maquettes.
    if(Test-Path -LiteralPath (Join-Path $captures '62-crepuscule.png')){
        foreach($name in @('53-jardin','62-crepuscule','59-fontaine','60-kiosque','57-blocs','58-demeures','61-residentiel','56-fete','54-decorative','55-objets','06-appart','51-renovation','52-apercu')){
            $images[$name]=Read-RuaData (Join-Path $captures "$name.png") "png"
        }
    }
    $images["logo"]=Read-RuaData (Join-Path $root "Assets/Resources/FMarket.jpg") "jpeg"
}
$template=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Apercu.html'))
$html=$template.Replace('/* IMAGES */{}',($images|ConvertTo-Json -Compress))
[IO.File]::WriteAllText($dest,$html,[Text.UTF8Encoding]::new($false))
Write-Output $dest
