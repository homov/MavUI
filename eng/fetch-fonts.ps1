#Requires -Version 7.0
<#
.SYNOPSIS
    Downloads and prepares the fonts MavUI ships.

.DESCRIPTION
    Roboto (Apache-2.0) is taken as static instances from googlefonts/roboto-2.
    Material Symbols Outlined (Apache-2.0) is a variable font; it is instantiated at
    FILL=0 and FILL=1, then subset to the codepoints listed in tokens/icons.codepoints.
    The subset fonts are committed, the ~11 MB sources are not.

    Requires Python with fonttools (`pip install fonttools`).
#>
[CmdletBinding()]
param(
    [string] $OutDir,
    [switch] $KeepSources
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$ProgressPreference = 'SilentlyContinue'

$root = Split-Path -Parent $PSScriptRoot
if (-not $OutDir) { $OutDir = Join-Path $root 'src/MavUI/Assets/Fonts' }
$sources = Join-Path $root 'artifacts/fonts-src'
$codepointsFile = Join-Path $root 'tokens/icons.codepoints'

New-Item -ItemType Directory -Force -Path $OutDir, $sources | Out-Null

$robotoBase = 'https://raw.githubusercontent.com/googlefonts/roboto-2/main/src/hinted'
foreach ($weight in 'Regular', 'Medium') {
    $target = Join-Path $OutDir "Roboto-$weight.ttf"
    Write-Host "==> Roboto-$weight" -ForegroundColor Cyan
    Invoke-WebRequest -Uri "$robotoBase/Roboto-$weight.ttf" -OutFile $target
}

$symbolsUrl = 'https://raw.githubusercontent.com/google/material-design-icons/master/variablefont/MaterialSymbolsOutlined%5BFILL%2CGRAD%2Copsz%2Cwght%5D.ttf'
$symbolsSource = Join-Path $sources 'MaterialSymbolsOutlined.ttf'
if (-not (Test-Path $symbolsSource)) {
    Write-Host '==> Material Symbols (variable source)' -ForegroundColor Cyan
    Invoke-WebRequest -Uri $symbolsUrl -OutFile $symbolsSource
}

$unicodes = (Get-Content $codepointsFile |
    Where-Object { $_ -match '^\S+\s+([0-9a-fA-F]+)$' } |
    ForEach-Object { 'U+' + $Matches[1] }) -join ','

foreach ($fill in 0, 1) {
    $instance = Join-Path $sources "MaterialSymbolsFilled$fill.ttf"
    $target = Join-Path $OutDir "MaterialSymbols-$fill.ttf"

    Write-Host "==> Material Symbols FILL=$fill" -ForegroundColor Cyan
    python -m fontTools.varLib.instancer $symbolsSource `
        "FILL=$fill" 'wght=400' 'opsz=24' 'GRAD=0' -o $instance
    if ($LASTEXITCODE -ne 0) { throw 'fonttools instancer failed.' }

    python -m fontTools.subset $instance `
        "--unicodes=$unicodes" `
        '--layout-features=*' `
        '--drop-tables+=DSIG' `
        '--name-IDs=*' `
        "--output-file=$target"
    if ($LASTEXITCODE -ne 0) { throw 'fonttools subset failed.' }

    # Both instances must advertise distinct families, otherwise the second one wins.
    $family = if ($fill -eq 0) { 'Material Symbols Outlined' } else { 'Material Symbols Outlined Filled' }
    python (Join-Path $PSScriptRoot 'tools/rename_family.py') $target $family 'Regular'
    if ($LASTEXITCODE -ne 0) { throw 'font family rename failed.' }

    $size = (Get-Item $target).Length
    Write-Host ("    {0} -> {1:N0} bytes" -f (Split-Path -Leaf $target), $size) -ForegroundColor DarkGray
}

if (-not $KeepSources) {
    Remove-Item $sources -Recurse -Force
}

Write-Host '==> fonts ready' -ForegroundColor Green
