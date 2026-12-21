# Lecteur de développement local. Préserve les builds de référence et les mondes de Tiago.
param([switch]$CheckOnly)
$ErrorActionPreference='Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $target='Builds/Atelier/RUA_Data/Managed/Porto.Runtime.dll'
    if(!$CheckOnly -and (Get-Process -Name RUA -ErrorAction SilentlyContinue)){throw 'RUA en cours. Ne pas remplacer le lecteur.'}
    if(!(Test-Path -LiteralPath $target -PathType Leaf)){throw 'Copie de développement Atelier absente.'}
    $version=(((Get-Content ProjectSettings/ProjectVersion.txt -First 1) -split ': ')[1]).Trim()
    $sdk=Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Data/DotNetSdk"
    $roslyn=Get-ChildItem -Path "$sdk/sdk/*/Roslyn/bincore/csc.dll"|Sort-Object FullName -Descending|Select-Object -First 1
    if(!$roslyn){throw 'Roslyn du projet absent.'}
    # Options et références du lecteur déjà construit sur cette machine.
    $argsfile=@(Get-Content Logs/Check.rsp -Encoding utf8|Where-Object {$_ -notmatch '\.cs"$|^-out:'})
    $argsfile+=@(Get-ChildItem -Path 'Assets/Porto' -Recurse -Filter *.cs | Where-Object {$_.FullName -notmatch '\\Editor\\'}| ForEach-Object {'"'+$_.FullName+'"'})
    $argsfile+='-out:"Logs/Ville.Runtime/Porto.Runtime.dll"'
    [void](New-Item -ItemType Directory -Path 'Logs/Ville.Runtime' -Force)
    Set-Content -LiteralPath 'Logs/Ville.rsp' -Encoding utf8 -Value $argsfile
    & "$sdk/dotnet.exe" $roslyn.FullName '@Logs/Ville.rsp'
    if($LASTEXITCODE -ne 0){throw 'Erreur de compilation'}
    if($CheckOnly){Write-Output 'Compilation de contrôle dans Logs/Ville.Runtime';return}
    if(Get-Process -Name RUA -ErrorAction SilentlyContinue){throw 'RUA en cours. Compilation laissée dans Logs.'}
    Copy-Item 'Logs/Ville.Runtime/Porto.Runtime.dll' -Destination $target
    Copy-Item -LiteralPath 'Assets/StreamingAssets/Lampadaire.ruamesh' -Destination 'Builds/Atelier/RUA_Data/StreamingAssets/Lampadaire.ruamesh'
    Get-FileHash -LiteralPath $target
}finally{Pop-Location}
