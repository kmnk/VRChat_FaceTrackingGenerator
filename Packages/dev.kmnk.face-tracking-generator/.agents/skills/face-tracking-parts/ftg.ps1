# Runs the skill's tool on Windows: compiles tool/*.cs with the generator files in tool/sources.txt, using the mono and
# csc that come with the project's Unity, and runs it on the project this package is in.
#
# Usage: powershell -ExecutionPolicy Bypass -File ftg.ps1 [-Unity <Editor\Data folder>] <command> [args...]
#   Commands: settings [--create <name>] | avatars | shapes <prefab> | parts <avatar table> | thresholds <avatar table>
#             | write <avatar table> <input.json>
#   -Unity  where Unity's Editor\Data folder is, when it is not in Unity Hub's default place for the project's version
param(
    [string]$Unity = "",
    [Parameter(ValueFromRemainingArguments = $true)][string[]]$Rest
)
$ErrorActionPreference = "Stop"
$here = $PSScriptRoot
$package = (Resolve-Path (Join-Path $here "..\..\..")).Path
$project = (Resolve-Path (Join-Path $package "..\..")).Path

if (-not $Rest -or $Rest.Count -lt 1) {
    Get-Content $PSCommandPath | Select-Object -Skip 3 -First 5 | ForEach-Object { [Console]::Error.WriteLine($_ -replace '^# ?', '') }
    exit 2
}

$versionLine = Get-Content (Join-Path $project "ProjectSettings\ProjectVersion.txt") -ErrorAction SilentlyContinue | Where-Object { $_ -match '^m_EditorVersion:' } | Select-Object -First 1
$version = if ($versionLine) { ($versionLine -split '\s+')[1] } else { "" }
if (-not $Unity) {
    $Unity = Join-Path ([Environment]::GetFolderPath("ProgramFiles")) "Unity\Hub\Editor\$version\Editor\Data"
}
$mono = Join-Path $Unity "MonoBleedingEdge\bin\mono.exe"
$csc = Join-Path $Unity "MonoBleedingEdge\lib\mono\4.5\csc.exe"
if (-not (Test-Path $mono) -or -not (Test-Path $csc)) {
    $where = ($Unity -replace '\\', '/')
    Write-Output "{`"error`": `"Unity $version not found at $where (pass its Editor\\Data folder with -Unity)`"}"
    exit 2
}

$newtonsoft = Get-ChildItem -Path (Join-Path $project "Library\PackageCache") -Filter "com.unity.nuget.newtonsoft-json@*" -Directory -ErrorAction SilentlyContinue |
    ForEach-Object { Join-Path $_.FullName "Runtime\Newtonsoft.Json.dll" } | Where-Object { Test-Path $_ } | Select-Object -First 1
$sdk = Join-Path $project "Packages\com.vrchat.avatars\Runtime\VRCSDK\Plugins\VRCSDK3A.dll"
$sdkbase = Join-Path $project "Packages\com.vrchat.base\Runtime\VRCSDK\Plugins\VRCSDKBase.dll"
if (-not $newtonsoft -or -not (Test-Path $sdk) -or -not (Test-Path $sdkbase)) {
    Write-Output '{"error": "the project''s packages are not ready (open the project in Unity once): Newtonsoft.Json or the VRChat SDK was not found"}'
    exit 2
}
$refs = @($newtonsoft, $sdk, $sdkbase, (Join-Path $Unity "Managed\UnityEngine\UnityEngine.CoreModule.dll"), (Join-Path $Unity "Managed\UnityEngine\UnityEditor.CoreModule.dll"))

$sources = @(Get-ChildItem -Path (Join-Path $here "tool") -Filter "*.cs" | Sort-Object Name | ForEach-Object { $_.FullName })
foreach ($line in Get-Content (Join-Path $here "tool\sources.txt")) {
    $f = $line.Trim()
    if ($f -eq "" -or $f.StartsWith("#")) { continue }
    $sources += (Join-Path $package "Editor\$f.cs")
}

# Compile again only when a source or the Unity version changed.
$sha = [System.Security.Cryptography.SHA256]::Create()
$stampText = $Unity + "`n" + (($sources + $refs) | ForEach-Object { (Get-FileHash -Algorithm SHA256 $_).Hash }) -join "`n"
$stamp = ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($stampText))) -replace '-', '').Substring(0, 16)
$out = Join-Path ([IO.Path]::GetTempPath()) "face-tracking-parts-$stamp"
$exe = Join-Path $out "tool.exe"
if (-not (Test-Path $exe)) {
    New-Item -ItemType Directory -Force -Path $out | Out-Null
    $r = @()
    foreach ($f in $refs) {
        Copy-Item $f $out -Force
        $r += "-r:" + (Join-Path $out (Split-Path $f -Leaf))
    }
    $facades = Join-Path $Unity "MonoBleedingEdge\lib\mono\4.5\Facades\netstandard.dll"
    & $mono $csc -nologo -langversion:9.0 -nowarn:1701,1702 "-out:$exe" "-r:$facades" @r @sources | ForEach-Object { [Console]::Error.WriteLine($_) }
    if ($LASTEXITCODE -ne 0) { exit 2 }
}
& $mono $exe $project @Rest
exit $LASTEXITCODE
