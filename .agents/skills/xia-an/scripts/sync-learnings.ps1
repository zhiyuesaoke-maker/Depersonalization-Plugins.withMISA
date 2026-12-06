[CmdletBinding()]
param(
    [string]$WorkspaceRoot
)

$ErrorActionPreference = 'Stop'
$skillRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
    $WorkspaceRoot = [IO.Path]::GetFullPath((Join-Path $skillRoot '..\..\..'))
}
$workspace = (Resolve-Path -LiteralPath $WorkspaceRoot).Path.TrimEnd('\')
$sourceRoot = Join-Path $workspace '.learnings'
$refresh = Join-Path $sourceRoot 'refresh-catalog.ps1'
if (-not (Test-Path -LiteralPath $refresh -PathType Leaf)) { throw "Missing workspace catalog builder: $refresh" }
& $refresh -WorkspaceRoot $workspace
if ($LASTEXITCODE -and $LASTEXITCODE -ne 0) { throw 'Workspace catalog refresh failed.' }

$sourceCatalog = Join-Path $sourceRoot 'CATALOG.tsv'
$rows = @(Import-Csv -LiteralPath $sourceCatalog -Delimiter "`t")
$targetRoot = Join-Path $skillRoot 'references\learnings'
$recordsRoot = Join-Path $targetRoot 'records'
New-Item -ItemType Directory -Path $recordsRoot -Force | Out-Null
$cache = @{}
$export = [System.Collections.Generic.List[object]]::new()
$sourceGroups = @($rows | Group-Object Scope | Sort-Object Name)

foreach ($group in $sourceGroups) {
    $scope = $group.Name
    $scopeBytes = [Text.Encoding]::UTF8.GetBytes($scope)
    $digest = [Security.Cryptography.SHA256]::Create().ComputeHash($scopeBytes)
    $shortHash = [BitConverter]::ToString($digest).Replace('-', '').Substring(0, 8).ToLowerInvariant()
    $label = if ($scope -eq '<workspace>') { 'workspace' } else { ($scope -split '/')[-1] }
    $safeLabel = ($label -replace '[<>:"/\|?*]', '_')
    $archiveName = "$safeLabel-$shortHash.md"
    $archiveRelative = "references/learnings/records/$archiveName"
    $archivePath = Join-Path $recordsRoot $archiveName
    $out = [System.Collections.Generic.List[string]]::new()
    $out.Add("# $scope 的 Learning 归档")
    $out.Add('')
    $out.Add('此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。')
    $out.Add('')

    foreach ($row in @($group.Group | Sort-Object Kind, ID, Path, { [int]$_.Line })) {
        $sourcePath = Join-Path $workspace ($row.Path.Replace('/', '\'))
        if (-not $cache.ContainsKey($sourcePath)) { $cache[$sourcePath] = @(Get-Content -LiteralPath $sourcePath) }
        $sourceLines = $cache[$sourcePath]
        $start = [int]$row.Line - 1
        if ($start -lt 0 -or $start -ge $sourceLines.Count -or $sourceLines[$start] -notmatch '^## \[') {
            throw "Catalog points to a missing heading: $($row.Path):$($row.Line)"
        }
        $end = $start + 1
        while ($end -lt $sourceLines.Count -and $sourceLines[$end] -notmatch '^## \[') { $end++ }
        $body = @($sourceLines[$start..($end - 1)])
        while ($body.Count -gt 0 -and [string]::IsNullOrWhiteSpace($body[-1])) { $body = @($body | Select-Object -SkipLast 1) }
        $archiveLine = $out.Count + 1
        foreach ($line in $body) { $out.Add($line) }
        $out.Add('')
        $out.Add("> 来源：``$($row.Path):$($row.Line)``；目录键：``$($row.Key)``")
        $out.Add('')
        $out.Add('---')
        $out.Add('')
        $export.Add([pscustomobject]@{
            Key = $row.Key
            Scope = $row.Scope
            ID = $row.ID
            Kind = $row.Kind
            Logged = $row.Logged
            Priority = $row.Priority
            Status = $row.Status
            Summary = $row.Summary
            ArchivePath = $archiveRelative
            ArchiveLine = $archiveLine
            SourcePath = $row.Path
            SourceLine = $row.Line
        })
    }
    [IO.File]::WriteAllLines($archivePath, $out, [Text.UTF8Encoding]::new($false))
}

$catalogPath = Join-Path $targetRoot 'CATALOG.tsv'
$catalogLines = @($export | Sort-Object Scope, Kind, ID, ArchivePath, ArchiveLine |
    ConvertTo-Csv -Delimiter "`t" -NoTypeInformation)
[IO.File]::WriteAllLines($catalogPath, $catalogLines, [Text.UTF8Encoding]::new($false))

$index = [System.Collections.Generic.List[string]]::new()
$index.Add('# 夏安的工作区经验索引')
$index.Add('')
$index.Add("共 $($rows.Count) 条去重记录，分布在 $($sourceGroups.Count) 个范围。记录是历史经验，可能随项目版本变化；当前代码、游戏 DLL 和实际运行结果优先。")
$index.Add('')
$index.Add('## 使用')
$index.Add('')
$index.Add('1. 激活技能时只读本索引，了解检索方式。')
$index.Add('2. 任务涉及过往经验时，对 [CATALOG.tsv](CATALOG.tsv) 用 `rg -n` 搜索项目名、问题词或 ID；先看摘要、状态和来源。')
$index.Add('3. 按 `ArchivePath` 和 `ArchiveLine` 读取命中记录附近的行段；需要新证据时再查当前项目。不要整载目录表或全部归档。')
$index.Add('')
$index.Add('```powershell')
$index.Add("rg -n '关键词' '<技能目录>/references/learnings/CATALOG.tsv'")
$index.Add('```')
$index.Add('')
$index.Add('## 范围')
$index.Add('')
$index.Add('| 项目范围 | 记录数 |')
$index.Add('|---|---:|')
foreach ($group in $sourceGroups) { $index.Add("| ``$($group.Name)`` | $($group.Count) |") }
$index.Add('')
$index.Add('归档由 [sync-learnings.ps1](../../scripts/sync-learnings.ps1) 从工作区 `.learnings` 生成；原始日志仍在各项目。')
[IO.File]::WriteAllLines((Join-Path $targetRoot 'INDEX.md'), $index, [Text.UTF8Encoding]::new($false))

Write-Host "Packed $($export.Count) learnings into $($sourceGroups.Count) archive files under $targetRoot."
