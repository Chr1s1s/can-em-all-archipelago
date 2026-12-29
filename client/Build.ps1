param([string]$Loader, [string]$Target)
$compiler = Join-Path (Split-Path (Get-Command dotnet).Source) ("sdk\"+(dotnet --version)+"\Roslyn\bincore\csc.dll")
$refs = Get-ChildItem "$Loader/dotnet/*.dll" | Where-Object { $_.Name -match '^(System\.|netstandard|mscorlib|Microsoft.CSharp)' -and $_.Name -notmatch 'Native' } | ForEach-Object { "-r:$($_.FullName)" }
$refs += 'BepInEx.Core','BepInEx.Unity.IL2CPP','0Harmony','Il2CppInterop.Runtime' | ForEach-Object {"-r:$Loader/BepInEx/core/$_.dll"}
$refs += "UnityEngine.CoreModule","Il2Cppmscorlib","UnityEngine.UI","UnityEngine.UIModule" | ForEach-Object {"-r:game=$Loader/BepInEx/interop/$_.dll"}
 $refs += "-r:game=$Loader/BepInEx/interop/Assembly-CSharp.dll"
dotnet $compiler /nologo /nostdlib /langversion:latest /optimize+ "/out:$Target" @refs "$PSScriptRoot/Client.cs" /target:library "$PSScriptRoot/Plugin.cs"
if($LASTEXITCODE){throw 'Compilation failed'}
