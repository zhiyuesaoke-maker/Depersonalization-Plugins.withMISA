[CmdletBinding()]
param(
    [switch]$Apply,
    [string]$CanonicalRoot,
    [string]$InstalledRoot
)

$ErrorActionPreference = 'Stop'

function Get-ChildRelativePath {
    param([string]$Parent, [string]$Child)
    $parentPrefix = $Parent.TrimEnd('\') + '\'
    if (-not $Child.StartsWith($parentPrefix, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Path is not a child of expected root: $Child"
    }
    return $Child.Substring($parentPrefix.Length)
}

$pluginRoot = Split-Path -Parent $PSScriptRoot
$workspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $pluginRoot '..\..\..'))
if ([string]::IsNullOrWhiteSpace($CanonicalRoot)) { $CanonicalRoot = Split-Path -Parent $pluginRoot }
if ([string]::IsNullOrWhiteSpace($InstalledRoot)) { $InstalledRoot = Join-Path $workspaceRoot '.agents\skills' }

$canonicalRootPath = (Resolve-Path -LiteralPath $CanonicalRoot).Path
$installedRootPath = [System.IO.Path]::GetFullPath($InstalledRoot)
if (-not $canonicalRootPath.StartsWith($workspaceRoot, [System.StringComparison]::OrdinalIgnoreCase)) { throw 'Canonical root escaped workspace.' }
if (-not $installedRootPath.StartsWith($workspaceRoot, [System.StringComparison]::OrdinalIgnoreCase)) { throw 'Installed root escaped workspace.' }
if ($Apply -and -not (Test-Path -LiteralPath $installedRootPath)) { New-Item -ItemType Directory -Path $installedRootPath -Force | Out-Null }

$skillNames = @('xia-an', 'depersonalization-editor', 'depersonalization-plugin')
$changes = [System.Collections.Generic.List[object]]::new()

foreach ($skillName in $skillNames) {
    $sourceRoot = (Resolve-Path -LiteralPath (Join-Path $canonicalRootPath $skillName)).Path
    $destinationRoot = [System.IO.Path]::GetFullPath((Join-Path $installedRootPath $skillName))
    $expectedDestination = $installedRootPath.TrimEnd('\') + '\' + $skillName
    if (-not $destinationRoot.Equals($expectedDestination, [System.StringComparison]::OrdinalIgnoreCase)) { throw "Unsafe destination: $destinationRoot" }

    if ($Apply -and -not (Test-Path -LiteralPath $destinationRoot)) { New-Item -ItemType Directory -Path $destinationRoot -Force | Out-Null }

    $sourceFiles = Get-ChildItem -LiteralPath $sourceRoot -Recurse -File
    $sourceByRelative = @{}
    foreach ($sourceFile in $sourceFiles) {
        $relative = Get-ChildRelativePath -Parent $sourceRoot -Child $sourceFile.FullName
        $sourceByRelative[$relative] = $sourceFile
        $destinationFile = Join-Path $destinationRoot $relative
        $action = 'Add'
        if (Test-Path -LiteralPath $destinationFile -PathType Leaf) {
            $sourceHash = (Get-FileHash -LiteralPath $sourceFile.FullName -Algorithm SHA256).Hash
            $destinationHash = (Get-FileHash -LiteralPath $destinationFile -Algorithm SHA256).Hash
            if ($sourceHash -eq $destinationHash) { continue }
            $action = 'Update'
        }
        $changes.Add([PSCustomObject]@{ Skill = $skillName; Action = $action; Path = $relative })
        if ($Apply) {
            $destinationDirectory = Split-Path -Parent $destinationFile
            if (-not (Test-Path -LiteralPath $destinationDirectory)) { New-Item -ItemType Directory -Path $destinationDirectory -Force | Out-Null }
            Copy-Item -LiteralPath $sourceFile.FullName -Destination $destinationFile -Force
        }
    }

    if (Test-Path -LiteralPath $destinationRoot -PathType Container) {
        $destinationFiles = Get-ChildItem -LiteralPath $destinationRoot -Recurse -File
        foreach ($destinationFile in $destinationFiles) {
            $relative = Get-ChildRelativePath -Parent $destinationRoot -Child $destinationFile.FullName
            if (-not $sourceByRelative.ContainsKey($relative)) {
                $changes.Add([PSCustomObject]@{ Skill = $skillName; Action = 'Delete'; Path = $relative })
                if ($Apply) {
                    $resolvedFile = (Resolve-Path -LiteralPath $destinationFile.FullName).Path
                    Get-ChildRelativePath -Parent $destinationRoot -Child $resolvedFile | Out-Null
                    Remove-Item -LiteralPath $resolvedFile -Force
                }
            }
        }
    }
}

if ($changes.Count -eq 0) {
    Write-Host 'PASS: installed skills already match the canonical source.'
    return
}

$changes | Sort-Object Skill, Path, Action | Format-Table -AutoSize
if (-not $Apply) {
    Write-Host "DRY RUN: $($changes.Count) change(s). Re-run with -Apply to synchronize."
    return
}

Write-Host "APPLIED: $($changes.Count) change(s)."
& $PSCommandPath -CanonicalRoot $canonicalRootPath -InstalledRoot $installedRootPath
