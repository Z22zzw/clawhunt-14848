param([string]$Data='D:\Unity\Editors\2022.3.62f3\Editor\Data')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$out="$root\Evidence"
$env:DOTNET_CLI_HOME=$out
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:TEMP=$env:TMP=$out
$c=Join-Path (Split-Path (Get-Command dotnet).Source) ("sdk\"+(dotnet --version)+"\Roslyn\bincore\csc.dll")
$lib="$Data\Managed\UnityEngine"
$mono="$Data\MonoBleedingEdge\lib\mono\4.5"
$base=@("/r:$mono\mscorlib.dll","/r:$mono\System.dll","/r:$mono\System.Core.dll","/r:$mono\Facades\netstandard.dll")
$game=$base+@(Get-ChildItem "$lib\UnityEngine*.dll"|ForEach-Object {"/r:"+$_.FullName})
$ed=$game+@(Get-ChildItem "$lib\UnityEditor*.dll"|ForEach-Object {"/r:"+$_.FullName})
foreach($p in 'Starter','Reference'){
  $src="$root\$p\ControlRoom\Assets"
  & dotnet $c /nostdlib /nologo /target:library /out:"$out\$p.dll" $game $([string[]](Get-ChildItem -Path "$src\*.cs").FullName)
  if($LASTEXITCODE){throw "runtime failed"}
  & dotnet $c /nostdlib /nologo /target:library /out:"$out\Editor$p.dll" $ed "$src\Editor\RelayBuild.cs"
  if($LASTEXITCODE){throw "editor failed"}
  Write-Output "PASS $p Unity references"
}
& dotnet $c /nostdlib /nologo /target:exe /out:"$out\Play.exe" $base /r:"$mono\System.Drawing.dll" /r:"$mono\System.Windows.Forms.dll" "$src\Desert.cs" "$PSScriptRoot\Check.cs"
if($LASTEXITCODE){throw "test compile failed"}
Push-Location $out
try {
  & .\Play.exe --proof | Tee-Object checks.txt
  if($LASTEXITCODE){throw "tests failed"}
} finally {Pop-Location}
