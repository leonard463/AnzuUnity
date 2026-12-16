$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot/.."
$raw='Local/raw'
New-Item -ItemType Directory -Force -Path $raw | Out-Null
function Get-ScanFile($file, $path){
    if (Test-Path -LiteralPath $path) { if ((Get-FileHash $path -Algorithm MD5).Hash -eq $file.md5){return} }
    if ($file.url -notlike 'https://dl.polyhaven.org/file/ph-assets/*'){throw "Unexpected download location for $path"}
    curl.exe -fsSL --max-time 120 --retry 2 -A 'AnzuYamate/0.1 (personal Unity game development)' -o $path $file.url
    if ((Get-FileHash $path -Algorithm MD5).Hash -ne $file.md5){throw "Checksum mismatch for $path"}
    Write-Output $path
}
foreach ($id in 'white_plaster_02','leafy_grass','tree_bark_03','red_brick','wood_table_001','shrub_04','jacaranda_tree') {
    if (!(Test-Path "Local/$id.json")) {
        curl.exe -fsSL --retry 2 -A 'AnzuYamate/0.1 (personal Unity game development)' --max-time 20 -o "Local/$id.json" "https://api.polyhaven.com/files/$id"
    }
    $d=Get-Content "Local/$id.json" -Raw|ConvertFrom-Json
    if ($id -in 'jacaranda_tree','shrub_04'){
        $model=$d.gltf.'1k'.gltf
        Get-ScanFile $model "$raw/$id.gltf"
        foreach ($item in $model.include.PSObject.Properties){
            $leaf=Split-Path $item.Name -Leaf
            if ($leaf -match 'bin$|diff|alpha'){Get-ScanFile $item.Value "$raw/$leaf"}
        }
        if($id -eq 'jacaranda_tree'){Get-ScanFile $d.leaves_alpha.'1k'.png "$raw/$id-alpha.png"}
        if($d.Alpha.'1k'.png.url){Get-ScanFile $d.Alpha.'1k'.png "$raw/$id-alpha.png"}
    } else {
        Get-ScanFile $d.Diffuse.'2k'.jpg "$raw/$id.jpg"
        Get-ScanFile $d.nor_gl.'2k'.jpg "$raw/$id-normal.jpg"
    }
}
