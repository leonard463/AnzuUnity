param([string]$Version='0.1.4',[string]$Destination='Builds',[string]$Edition='')
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
$paths=Get-Content -LiteralPath Local/paths.json -Raw -Encoding UTF8 | ConvertFrom-Json
$dir="$Destination/Clover-Days-Anzu-Edition-Win64-v$Version$Edition"
$zip="$dir.zip"
New-Item -ItemType Directory -Path $dir -Force | Out-Null
foreach ($name in "Clover Day's Anzu Edition.exe","Clover Day's Anzu Edition_Data",'MonoBleedingEdge','D3D12','UnityPlayer.dll','UnityCrashHandler64.exe'){
    Copy-Item -LiteralPath "Build/Win64/$name" -Destination $dir -Recurse -Force
}
if(Test-Path -LiteralPath PLAY.txt){ Copy-Item -LiteralPath PLAY.txt -Destination $dir }
Copy-Item -LiteralPath (Join-Path (Split-Path $paths.unity) "Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.high-definition/LICENSE.md") -Destination "$dir/HDRP-LICENSE.md"
Copy-Item -LiteralPath $paths.license -Destination "$dir/THREE-LICENSE.txt"
tar.exe -a -c -f $zip -C $Destination "Clover-Days-Anzu-Edition-Win64-v$Version$Edition"
if($LASTEXITCODE){throw 'ZIP failed'}
$hash=(Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
"$hash  $(Split-Path -Leaf $zip)" | Set-Content -Encoding ascii "$zip.sha256"
Get-Item $zip | Select-Object FullName,Length
Write-Output $hash

