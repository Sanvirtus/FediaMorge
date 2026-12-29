# Fedia Morge — https://github.com/Sanvirtus/FediaMorge
# Copyright (C) 2026 Sanvirtus
# SPDX-License-Identifier: MIT

<#
.SYNOPSIS
    Builds the distributable Fedia Morge: one self-contained FediaMorge.exe per processor architecture.

.DESCRIPTION
    Runs the self-tests, then publishes the app as a single trimmed, compressed, ahead-of-time compiled executable.
    The .NET runtime, the Windows App SDK, the translations and the assets are all inside it, so the output folder
    holds nothing else:

        publish\FediaMorge.exe          (x64)
        publish\arm64\FediaMorge.exe    (ARM64)

    The bin\ folders that "dotnet build" or an IDE leaves behind hold hundreds of loose runtime files; they are only
    for debugging and are not what you ship.

.PARAMETER Architecture
    x64 (default), arm64 or all.

.PARAMETER SkipTests
    Publish without running the self-tests first.

.EXAMPLE
    .\build.ps1
.EXAMPLE
    .\build.ps1 -Architecture all -SkipTests
#>
[CmdletBinding()]
param(
    [ValidateSet('x64', 'arm64', 'all')]
    [string]$Architecture = 'x64',
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$project = Join-Path $root 'src\FediaMorge.App'
$selfTests = Join-Path $root 'tests\FediaMorge.SelfTest'

function Invoke-Step([string]$title, [scriptblock]$command) {
    Write-Host ''
    Write-Host "==> $title" -ForegroundColor Cyan
    & $command
    if ($LASTEXITCODE -ne 0) { throw "$title failed (exit code $LASTEXITCODE)." }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET 11 SDK is required: https://dotnet.microsoft.com/download'
}

if (-not $SkipTests) {
    Invoke-Step 'Self-tests' { dotnet run -c Release --project $selfTests }
}

$targets = if ($Architecture -eq 'all') { @('x64', 'arm64') } else { @($Architecture) }
foreach ($target in $targets) {
    $output = if ($target -eq 'x64') { Join-Path $root 'publish' } else { Join-Path $root "publish\$target" }
    Invoke-Step "Publish win-$target" {
        dotnet publish $project -c Release -r "win-$target" -p:Platform=$target -o $output
    }
}

Write-Host ''
Write-Host 'Done:' -ForegroundColor Green
foreach ($target in $targets) {
    $output = if ($target -eq 'x64') { Join-Path $root 'publish' } else { Join-Path $root "publish\$target" }
    $exe = Get-Item (Join-Path $output 'FediaMorge.exe')
    Write-Host ('  {0}  ({1:N1} MB)' -f $exe.FullName, ($exe.Length / 1MB))
}
