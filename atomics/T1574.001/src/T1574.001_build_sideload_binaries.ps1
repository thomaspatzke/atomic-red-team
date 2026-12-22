<#
    Atomic Red Team - T1574.001 DLL side-loading test helper.

    Builds the two harmless binaries used by the "...(Atomic dummy module)" side-loading tests:
      * AtomicLoader_x64.exe - minimal loader that loads the module named on its command line
      * AtomicDummy_x64.dll  - inert placeholder module (does nothing when loaded)

    Both are compiled from the C# sources in this folder with csc.exe, which ships with the
    .NET Framework on every 64-bit Windows host (no Visual Studio or C compiler required).
    Both are built for x64, so that the native loader maps the module as an image. Nothing is
    written outside the chosen output folder and no system file is touched.

    Usage:
      powershell -ExecutionPolicy Bypass -File T1574.001_build_sideload_binaries.ps1 -OutDir <folder>
#>
param(
    [string]$OutDir = (Join-Path $env:TEMP 'T1574.001'),
    [string]$SrcDir = $PSScriptRoot
)

$ErrorActionPreference = 'Stop'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe (64-bit .NET Framework C# compiler) not found. Install the .NET Framework 4.x or build the sources with any C# compiler for x64." }

if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

$loaderSrc = Join-Path $SrcDir 'T1574.001_sideload_loader.cs'
$dummySrc  = Join-Path $SrcDir 'T1574.001_sideload_dummy.cs'
$loaderExe = Join-Path $OutDir 'AtomicLoader_x64.exe'
$dummyDll  = Join-Path $OutDir 'AtomicDummy_x64.dll'

& $csc /nologo /platform:x64 /target:exe     /out:"$loaderExe" "$loaderSrc"
if ($LASTEXITCODE -ne 0) { throw "csc.exe could not build the loader." }
& $csc /nologo /platform:x64 /target:library /out:"$dummyDll"  "$dummySrc"
if ($LASTEXITCODE -ne 0) { throw "csc.exe could not build the dummy module." }

if ((Test-Path $loaderExe) -and (Test-Path $dummyDll)) {
    Write-Host "[+] Built:`n    $loaderExe`n    $dummyDll"
} else {
    throw "Build failed: expected binaries were not produced."
}
