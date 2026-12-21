# RUA Windows x64. L'archive et le lecteur restent en dehors des sources Unity.
[CmdletBinding()]
param([switch]$Essai, [switch]$Verifier, [string]$Archive)
$ErrorActionPreference = 'Stop'
$repo = 'FlayFX/RUA'
$tag = 'atelier-2026.12.21-serres'
$name = 'RUA-Atelier-Windows-x64.zip'
$sha = '49e901b5475f3940fe44572a81136824e58b4fd92b00a73a0f166d8e7f227c93'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$base = Join-Path $root "Builds/Partage/$tag"
if (-not $Archive) {
    $Archive = Join-Path $base $name
    if (-not (Test-Path -LiteralPath $Archive -PathType Leaf)) {
        if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
            throw "GitHub CLI absent. Telecharger $name depuis https://github.com/$repo/releases/tag/$tag et utiliser -Archive avec le chemin du ZIP."
        }
        [void][IO.Directory]::CreateDirectory($base)
        & gh release download $tag --repo $repo --pattern $name --dir $base
        if ($LASTEXITCODE -ne 0) { throw "Verifier l'invitation GitHub et gh auth status." }
    }
}
$zip = (Resolve-Path -LiteralPath $Archive).Path
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $zip).Hash -ne $sha) {
    throw 'Archive differente de la version attendue. Aucun lancement.'
}
if (-not $Verifier -and (Get-Process -Name RUA -ErrorAction SilentlyContinue)) {
    throw 'RUA est deja ouvert. Fermer la partie avant de relancer.'
}
# Extraire une seule fois, hors des dossiers de travail et des sauvegardes.
$folder = Join-Path $base 'Jeu'
if (-not (Test-Path -LiteralPath $folder)) {
    Expand-Archive -LiteralPath $zip -DestinationPath $folder
}
# Refuser une installation partielle ou des binaires modifies.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$bundle = [System.IO.Compression.ZipFile]::OpenRead($zip)
try {
    foreach ($entry in $bundle.Entries) {
        $path = Join-Path $folder $entry.FullName
        $stream = $entry.Open()
        try { $digest = (Get-FileHash -Algorithm SHA256 -InputStream $stream).Hash }
        finally { $stream.Dispose() }
        if (-not (Test-Path -LiteralPath $path -PathType Leaf) -or
              (Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash -ne $digest) {
            throw "Version incomplete ou modifiee dans $folder. Conserver ce dossier sous un autre nom avant de reessayer."
        }
    }
} finally { $bundle.Dispose() }
foreach ($expected in 'RUA.exe','UnityPlayer.dll','RUA_Data/Managed/Porto.Runtime.dll','RUA_Data/StreamingAssets/Lampadaire.ruamesh') {
    if (-not (Test-Path -LiteralPath (Join-Path $folder $expected) -PathType Leaf)) { throw "Fichier absent $expected" }
}
$exe = Join-Path $folder 'RUA.exe'
Write-Output "RUA $tag OK  $exe"
if ($Verifier) { return }
$options = @{FilePath=$exe; WorkingDirectory=$folder}
if ($Essai) { $options.ArgumentList = '-ruaVrac' }
Start-Process @options
