#Requires -Version 7.0
<#
.SYNOPSIS
    Native AOT smoke gate for MavUI.

.DESCRIPTION
    Publishes the gallery as a Native AOT executable, renders the reference frame
    with the published binary and compares it byte for byte with the same frame
    produced by the JIT build. Both frames come from the same machine and the same
    Skia build, so identical output is a valid determinism check.

.PARAMETER Runtime
    .NET runtime identifier. Defaults to the host platform (linux-x64 / win-x64 / osx-arm64).

.PARAMETER Configuration
    Build configuration, Release by default.

.PARAMETER SkipCompare
    Render the AOT frame but do not compare it with the JIT frame.
#>
[CmdletBinding()]
param(
    [string] $Runtime = '',
    [string] $Configuration = 'Release',
    [switch] $SkipCompare
)

if ([string]::IsNullOrWhiteSpace($Runtime)) {
    $Runtime = if ($IsWindows) { 'win-x64' } elseif ($IsMacOS) { 'osx-arm64' } else { 'linux-x64' }
}

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$screenshots = Join-Path $root 'artifacts/screenshots'
$aotDir = Join-Path $root "artifacts/aot-$Runtime"
$jitPng = Join-Path $screenshots 'aot-gate-jit.png'
$aotPng = Join-Path $screenshots 'aot-gate-aot.png'

New-Item -ItemType Directory -Force -Path $screenshots | Out-Null

Write-Host '==> publish (native AOT)' -ForegroundColor Cyan
dotnet publish (Join-Path $root 'samples/MavUI.Gallery/MavUI.Gallery.csproj') `
    -c $Configuration -r $Runtime -p:MavAot=true -o $aotDir --nologo
if ($LASTEXITCODE -ne 0) { throw 'AOT publish failed.' }

Write-Host '==> render (JIT)' -ForegroundColor Cyan
dotnet run --project (Join-Path $root 'samples/MavUI.Gallery') -c $Configuration `
    -- --screenshot $jitPng
if ($LASTEXITCODE -ne 0) { throw 'JIT render failed.' }

Write-Host '==> render (native AOT)' -ForegroundColor Cyan
$exe = Join-Path $aotDir 'MavUI.Gallery.exe'
if (-not (Test-Path $exe)) { $exe = Join-Path $aotDir 'MavUI.Gallery' }

# The gallery is a WinExe: PowerShell does not wait for it, so use Start-Process.
$process = Start-Process -FilePath $exe -ArgumentList '--screenshot', $aotPng -Wait -PassThru
if ($process.ExitCode -ne 0) { throw "AOT render failed with exit code $($process.ExitCode)." }

if ($SkipCompare) {
    Write-Host '==> comparison skipped' -ForegroundColor Yellow
    return
}

$jitHash = (Get-FileHash $jitPng -Algorithm SHA256).Hash
$aotHash = (Get-FileHash $aotPng -Algorithm SHA256).Hash

if ($jitHash -ne $aotHash) {
    throw "AOT frame differs from JIT frame.`n  jit: $jitPng ($jitHash)`n  aot: $aotPng ($aotHash)"
}

Write-Host "==> AOT gate passed ($jitHash)" -ForegroundColor Green
