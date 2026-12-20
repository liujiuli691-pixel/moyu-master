[CmdletBinding()]
param([switch]$Check,[string]$TestName,[string]$OutputDirectory)
$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if(!(Test-Path -LiteralPath $compiler)){throw '需要 Windows x64 与 .NET Framework 4.8'}
    if(!$OutputDirectory){$OutputDirectory=Join-Path $PSScriptRoot 'build'}
    $out=[IO.Directory]::CreateDirectory($OutputDirectory).FullName
    $exe=Join-Path $out '摸鱼大师.exe'
    $resources=@('pet.png','icons.png','cats.png','fish.png','land.png','friends.png') | ForEach-Object {"/resource:art\$_,$_"}
    $resources+=@(0..5 | ForEach-Object {"/resource:art\audio\kitten$_.wav,kitten$_.wav"})
    $resources+='/resource:content\waters.txt,waters.txt'
    $options=@('/target:winexe')
    if($TestName){
        $tests=@{Network60='OnlineCheck';Ui60='Run51';Migration='Migration';SeasonsGardens='SeasonRunner';UpdateProbe='UpdateProbe';PageWalk='PageWalk';FourSeats='FourSeats'}
        if(!$tests.ContainsKey($TestName)){throw 'Unknown test'}
        $options=@('/target:exe',"/main:Tide.$($tests[$TestName])","tests\$TestName.txt")
        $exe=Join-Path $out ($TestName+'.exe')
    }
    & $compiler /nologo /utf8output /optimize+ /win32icon:art\Tide.ico /platform:x64 "/out:$exe" @options @resources src\*.cs
    if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
    if(!$TestName){
        foreach($item in 'site','LICENSE','NOTICE.md','试玩说明.txt'){
            Copy-Item -LiteralPath (Join-Path $PSScriptRoot $item) -Destination $out -Recurse -Force
        }
        if($Check){
            $process=Start-Process -FilePath $exe -WorkingDirectory $out -ArgumentList '--check' -WindowStyle Hidden -PassThru -Wait
            if($process.ExitCode -ne 0){throw "Self-test failed $($process.ExitCode). See $out\error.log"}
        }
    }
    Write-Output $exe
} finally { Pop-Location }
