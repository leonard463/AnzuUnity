param([ValidateSet('Open','Import','Preview','Build','Check')][string]$Task='Open')
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
$paths=Get-Content -LiteralPath Local/paths.json -Raw -Encoding UTF8 | ConvertFrom-Json
$project=(Get-Location).Path
$unity=if($env:UNITY_EXE){$env:UNITY_EXE}else{$paths.unity}
New-Item -ItemType Directory -Path Logs -Force | Out-Null
if ($Task -eq 'Open'){
    Start-Process -FilePath $unity -ArgumentList '-projectPath',"`"$project`"" -WindowStyle Normal
    return
}
if ($Task -eq 'Import'){
    & "$PSScriptRoot/Surfaces.ps1"
    if (!(Test-Path 'Tools/node_modules/@napi-rs/canvas-win32-x64-msvc') -or !(Test-Path 'Tools/node_modules/meshoptimizer')){npm install --prefix Tools --no-audit --no-fund}
    & "$PSScriptRoot/Parking.ps1"
    node Tools/clover.cjs
    if($LASTEXITCODE){throw 'Clover UI import failed'}
    node Tools/extract.cjs content motion
    if($LASTEXITCODE){throw 'Scene extraction failed'}
    node Tools/prepare.cjs
    if($LASTEXITCODE){throw 'Surface conversion failed'}
    node Tools/surfaces.cjs
    if($LASTEXITCODE){throw 'HDRP mask preparation failed'}
    $blender=if($env:BLENDER_EXE){$env:BLENDER_EXE}else{$paths.blender}
    $model=Start-Process -FilePath $blender -WindowStyle Hidden -Wait -PassThru -WorkingDirectory $project -ArgumentList '--background','--factory-startup','-noaudio','--python-exit-code','1','-P','Tools/yamate_kit.py'
    if($model.ExitCode){throw 'Street kit export failed'}
    node Tools/rocks.cjs
    if($LASTEXITCODE){throw 'Shore scan conversion failed'}
    node Tools/plants.cjs
    if($LASTEXITCODE){throw 'Plant import failed'}
}
$log="$project\Logs\$Task.log"
$flags=@('-batchmode','-noaudio','-force-d3d11','-logFile',"`"$log`"")
if ($Task -eq 'Check'){
    $unity=& "$PSScriptRoot/Package.ps1"
    $flags+='-anzu-check'
} else {
    $method=@{Import='YamateImport.Generate';Preview='WalkPreview.Run';Build='YamateImport.Build'}[$Task]
    $flags+=@('-projectPath',"`"$project`"","-executeMethod",$method)
    if ($Task -ne 'Preview'){$flags+='-quit'}
}
$job=Start-Process -FilePath $unity -ArgumentList $flags -WindowStyle Hidden -PassThru -Wait
Select-String -Path $log -Pattern '^Anzu:|error CS|Shader error|BuildFailed' | ForEach-Object { $_.Line }
if($job.ExitCode){throw "Unity returned $($job.ExitCode). See $log"}
if($Task -eq 'Build'){
    if(!(Select-String -LiteralPath $log -SimpleMatch 'Anzu: Succeeded')){throw 'Check build report'}
    & "$PSScriptRoot/Package.ps1" -Install
}

