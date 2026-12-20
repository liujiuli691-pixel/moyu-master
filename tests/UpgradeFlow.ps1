[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Sandbox)
$ErrorActionPreference='Stop'
$work=Join-Path $Sandbox ([guid]::NewGuid().ToString("N"))
[void][IO.Directory]::CreateDirectory($work)
$project=Split-Path -Parent $PSScriptRoot
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$csp=[Security.Cryptography.CspParameters]::new(24)
$csp.Flags=[Security.Cryptography.CspProviderFlags]::CreateEphemeralKey
$key=[Security.Cryptography.RSACryptoServiceProvider]::new(2048,$csp)
$key.PersistKeyInCsp=$false
try {
    $trust=Join-Path $work 'FixtureKey.cs'
    [IO.File]::WriteAllText($trust,('namespace Tide { static class ReleaseTrust {public const string PublicKey="'+$key.ToXmlString($false)+'";} }'))
    foreach($mode in 'old','new'){
        $flag=if($mode -eq 'new'){'/define:FIXTURE,NEXT'}else{'/define:FIXTURE'}
        & $compiler /nologo /platform:x64 $flag "/out:$work\$mode.exe" "$project\src\Installer.cs" "$project\src\Release.cs" $trust "$PSScriptRoot\UpdateProbe.txt"
        if($LASTEXITCODE){throw "Build failure"}
    }
    $hash=(Get-FileHash "$work\new.exe").Hash
    $length=(Get-Item "$work\new.exe").Length
    $payload=[Text.Encoding]::UTF8.GetBytes((@('MoyuDesktop.win-x64.1','0.6.2.0',"$length",$hash,'test') -join [char]10))
    $sig=$key.SignData($payload,'SHA256')
    $index=[Convert]::ToBase64String($payload)+'.'+[Convert]::ToBase64String($sig)
} finally {$key.Dispose()}
foreach($mode in 'success','rollback','badfile','badindex'){
    $app=Join-Path $work $mode
    $artifacts=Join-Path $app 'site\updates'
    [void][IO.Directory]::CreateDirectory($artifacts)
    [void][IO.Directory]::CreateDirectory("$app\Save")
    [IO.File]::WriteAllText("$app\Save\tide.xml","keep-me")
    [IO.File]::WriteAllText("$app\更新源.txt","")
    $live="$app\摸鱼大师.exe"
    Copy-Item "$work\old.exe" $live
    Copy-Item "$work\new.exe" "$artifacts\$hash.bin"
    [IO.File]::WriteAllText("$artifacts\stable.txt",$index)
    if($mode -eq 'rollback'){[IO.File]::WriteAllText("$app\fail-test",'1')}
    if($mode -eq 'badfile'){[IO.File]::WriteAllText("$artifacts\$hash.bin",'corrupt')}
    if($mode -eq 'badindex'){[IO.File]::WriteAllText("$artifacts\stable.txt",('A'+$index.Substring(1)))}
    $r=Start-Process $live -WorkingDirectory $app -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$app\result.txt"
    $old=(Get-FileHash "$work\old.exe").Hash
    $after=(Get-FileHash $live).Hash
    if($mode -eq 'success'){
        if($r.ExitCode -or $after -ne $hash -or !(Test-Path "$app\ready") -or (Get-FileHash "$app\.moyu-update\previous.bak").Hash -ne $old){throw 'Install failed'}
    }elseif($mode -eq 'rollback'){
        if($after -ne $old -or !(Test-Path "$app\back")){throw 'Rollback failed'}
    }elseif($after -ne $old -or $r.ExitCode -ne 1 -or (Test-Path "$app\.moyu-update\apply.exe")){throw 'Corrupt package accepted'}
    if([IO.File]::ReadAllText("$app\Save\tide.xml") -ne 'keep-me'){throw 'Save changed'}
    "PASS $mode and unchanged Save"
}