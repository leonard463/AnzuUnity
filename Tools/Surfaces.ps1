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
New-Item -ItemType Directory -Force -Path 'Assets/Resources/Local' | Out-Null
foreach ($id in 'asphalt_02','coast_sand_01','brown_mud_leaves_01','concrete_wall_005','rusty_metal','forest_floor','coastal_cliff_01','coastal_cliff_02','coast_rocks_05','seaside_rock','gravel_concrete_03','japanese_cedar_planks','white_plaster_02','leafy_grass','tree_bark_03','red_brick','wood_table_001','shrub_04','jacaranda_tree') {
    if (!(Test-Path "Local/$id.json")) {
        curl.exe -fsSL --retry 2 -A 'AnzuYamate/0.1 (personal Unity game development)' --max-time 20 -o "Local/$id.json" "https://api.polyhaven.com/files/$id"
    }
    $d=Get-Content "Local/$id.json" -Raw|ConvertFrom-Json
    if ($id -in 'coastal_cliff_01','coastal_cliff_02','coast_rocks_05'){
        $model=$d.gltf.'2k'.gltf
        Get-ScanFile $model "$raw/$id.gltf"
        foreach ($item in $model.include.PSObject.Properties){
            if ($item.Name -like '*.bin'){Get-ScanFile $item.Value "$raw/$id.bin"}
            if ($item.Name -like '*_diff_*'){Get-ScanFile $item.Value "Assets/Resources/Local/$id.jpg"}
            if ($item.Name -like '*_nor_gl_*'){Get-ScanFile $item.Value "Assets/Resources/Local/$id-normal.jpg"}
        }
    } elseif ($id -in 'jacaranda_tree','shrub_04'){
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
        if($d.arm.'2k'.jpg.url -and $d.Displacement.'2k'.jpg.url){
            Get-ScanFile $d.arm.'2k'.jpg "$raw/$id-arm.jpg"
            Get-ScanFile $d.Displacement.'2k'.jpg "$raw/$id-height.jpg"
        }
    }
}
$stars="$raw/starmap_2020_8k_gal.exr"
$sha='D70924422D3E0159764B16A19658784BEFCF73B97E06E5C16614860C1514BB58'
if (!(Test-Path $stars) -or (Get-FileHash $stars).Hash -ne $sha) {
    curl.exe -fsSL --retry 2 --max-time 360 -o $stars 'https://svs.gsfc.nasa.gov/vis/a000000/a004800/a004851/starmap_2020_8k_gal.exr'
    if ((Get-FileHash $stars).Hash -ne $sha){throw 'Star map checksum mismatch'}
}
