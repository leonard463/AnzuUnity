param(
    [ValidateSet('before','after','home','motion','ride','entry','profile')][string]$Pass='home',
    [string]$Player,
    [string]$Destination='Logs'
)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
if(!$Player){$Player=& "$PSScriptRoot/Package.ps1"}
New-Item -ItemType Directory -Force -Path $Destination | Out-Null
$log=Join-Path (Resolve-Path -LiteralPath $Destination).Path "cape$Pass.log"
$exe=(Resolve-Path -LiteralPath $Player).Path
$flags=@('-batchmode','-noaudio','-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720',"-anzu-view=$Pass",'-logFile',"`"$log`"")
$job=Start-Process -FilePath $exe -WorkingDirectory (Split-Path -LiteralPath $exe) -WindowStyle Hidden -ArgumentList $flags -Wait -PassThru
Select-String -LiteralPath $log -Pattern '^Anzu: (walk|interrupted|ride|motion|survey|sample)|Shader error|Exception:' | ForEach-Object { $_.Line }
if($job.ExitCode -or !(Select-String -LiteralPath $log -SimpleMatch "Anzu: survey complete $Pass") -or
   (Select-String -LiteralPath $log -Pattern 'Anzu: .*FAIL|Exception:|Shader error')){
    throw "Inspect $log"
}
