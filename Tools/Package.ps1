param([switch]$Install, [scriptblock]$WithArchive)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath "$PSScriptRoot/..").Path
$settings=Get-Content -LiteralPath "$root/ProjectSettings/ProjectSettings.asset" -Raw
$version=[regex]::Match($settings,'(?m)^  bundleVersion: (\d+\.\d+\.\d+)\s*$').Groups[1].Value
if(!$version){throw 'Missing game version'}
$name="Clover Day's Anzu Edition"
$title="$name v$version"
$builds=Join-Path $root 'Builds'
$player=Join-Path $builds $title
$exe=Join-Path $player "$name.exe"

if($Install){
    $stage=(Resolve-Path -LiteralPath "$root/Build/Win64").Path
    $paths=Get-Content -LiteralPath "$root/Local/paths.json" -Raw -Encoding UTF8 | ConvertFrom-Json
    $editor=if($env:UNITY_EXE){$env:UNITY_EXE}else{$paths.unity}
    $hdrp=Join-Path (Split-Path $editor) 'Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.high-definition'
    Copy-Item -LiteralPath "$hdrp/LICENSE.md" -Destination "$stage/HDRP-LICENSE.md" -Force
    Copy-Item -LiteralPath (Join-Path $root $paths.license) -Destination "$stage/THREE-LICENSE.txt" -Force
    if(Test-Path -LiteralPath "$root/PLAY.txt"){
        $play=Get-Content -LiteralPath "$root/PLAY.txt" -Encoding UTF8
        $play[0]=$title
        [IO.File]::WriteAllText("$stage/PLAY.txt",($play -join "`r`n")+"`r`n",[Text.UTF8Encoding]::new($false))
    }

    # Keep the CodeView identifier and the symbol filename without the build machine's directory.
    $dll=Join-Path $stage "${name}_Data/Managed/Assembly-CSharp.dll"
    $bytes=[IO.File]::ReadAllBytes($dll)
    $view=[Text.Encoding]::GetEncoding(28591).GetString($bytes)
    $marker=$view.IndexOf('RSDS',[StringComparison]::Ordinal)
    if($marker -ge 0){
        $start=$marker+24
        $length=$view.IndexOf([char]0,$start)-$start
        $symbol='Assembly-CSharp.pdb'
        if(!$view.Substring($start,$length).EndsWith($symbol)){throw 'Check symbol record'}
        [Array]::Clear($bytes,$start,$length)
        [Text.Encoding]::ASCII.GetBytes($symbol).CopyTo($bytes,$start)
        [IO.File]::WriteAllBytes($dll,$bytes)
    }

    # Only replace complete game directories created by this project.
    New-Item -ItemType Directory -Force -Path $builds | Out-Null
    if(!(Test-Path -LiteralPath "$stage/$name.exe") -or (Get-Item $builds).LinkType -or
       (Get-Item $stage).LinkType -or (Get-Item "$root/Build").LinkType){throw 'Check build output'}
    $previous=Get-ChildItem -LiteralPath $builds -Directory | Where-Object {
        $_.Name -match ("^"+[regex]::Escape($name)+' v\d+\.\d+\.\d+$') -and
        (Test-Path -LiteralPath (Join-Path $_.FullName "$name.exe"))
    }
    $debug=Get-Item -LiteralPath "$stage/${name}_BurstDebugInformation_DoNotShip" -ErrorAction SilentlyContinue
    $retired=@($previous)+@($debug) | Where-Object {$_}
    foreach($item in $retired){
        $abs=(Resolve-Path -LiteralPath $item.FullName).Path
        if($abs -ne $item.FullName -or $item.Parent.FullName -notin @($builds,$stage) -or $item.LinkType -or
           (Get-ChildItem -LiteralPath $abs -Recurse -Attributes ReparsePoint)){throw 'Unexpected output path'}
        if(Get-Process -Name $name -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq "$abs\$name.exe"}){throw 'Close the running game before installing'}
    }
    foreach($item in $retired){Remove-Item -LiteralPath $item.FullName -Recurse -Force}
    Move-Item -LiteralPath $stage -Destination $player
}

if(!(Test-Path -LiteralPath $exe)){throw 'Build the game first'}
if(!$WithArchive){return $exe}
$temp=Join-Path $root ('Local/'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp | Out-Null
$zip=Join-Path $temp "v$version.zip"
try{
    tar.exe -a -cf $zip -C $builds $title
    if($LASTEXITCODE){throw 'ZIP failed'}
    & $WithArchive $zip
}finally{
    if(Test-Path -LiteralPath $zip){Remove-Item -LiteralPath $zip -Force}
    Remove-Item -LiteralPath $temp
}

