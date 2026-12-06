param(
    [Parameter(Mandatory = $true)]
    [string]$Path,

    [ValidateSet('auto', 'seed', 'kernel', 'investigation', 'pressure', 'node', 'keeper', 'adaptation')]
    [string]$Stage = 'auto',

    [switch]$Template
)

$stageSpecs = [ordered]@{
    seed = @{
        File = 'scenario-seed.md'
        Headings = @('体验承诺', '人类创伤', '神话侵入', '表面谜案', '当前危机', '核心问题', '种子门', '待决议事项')
    }
    kernel = @{
        File = 'scenario-kernel.md'
        Headings = @('体验承诺', '六项内核', '真相分层', '过去因果链', '调查员接口', '四状态初始值', '介入余地', '内核门', '待决议事项')
    }
    investigation = @{
        File = 'revelation-ledger.md'
        Headings = @('假说表', '启示表', '证据表', '入口与节点表', '网络检查')
    }
    pressure = @{
        File = 'threat-board.md'
        Headings = @('行动主体', '状态时钟', '节点变化', '反应矩阵', '运转门')
    }
    node = @{
        File = 'keeper-node.md'
        Headings = @('节点身份', '玩家首先接触的内容', '调查信息', '在场人物', '动态版本', '偏航响应')
    }
    keeper = @{
        File = 'keeper-packet.md'
        Headings = @('一页仪表盘', '开场', '活跃假说', '核心启示状态', '节点索引', 'NPC 与势力索引', '时钟与世界状态', '承诺与代价状态', '高潮状态', '偏航速查', '本次收束')
    }
    adaptation = @{
        File = 'adaptation-brief.md'
        Headings = @('设计保真底线', '状态映射', '启示与证据映射', '威胁映射', '机制功能', '结局维度', 'narrative 知识库映射', '待验证与权限边界')
    }
}

function Get-StageForFile {
    param([string]$FileName)

    foreach ($entry in $stageSpecs.GetEnumerator()) {
        if ($entry.Value.File -eq $FileName) {
            return $entry.Key
        }
    }

    return $null
}

function Test-Artifact {
    param(
        [string]$ArtifactPath,
        [string]$ArtifactStage
    )

    $content = Get-Content -LiteralPath $ArtifactPath -Raw -Encoding UTF8
    $errors = [System.Collections.Generic.List[string]]::new()
    $warnings = [System.Collections.Generic.List[string]]::new()

    foreach ($heading in $stageSpecs[$ArtifactStage].Headings) {
        if ($content -notmatch "(?m)^#{1,6}\s+.*$([regex]::Escape($heading)).*$") {
            $errors.Add("缺少章节：$heading")
        }
    }

    if (-not $Template) {
        if ($content -match '\[(已确定|推导|待决议)\]') {
            $warnings.Add('仍含设计状态标记；确认交付时是否需要保留。')
        }

        if ($content -match '(TODO|TBD|待填写|\[由系统生成\])') {
            $warnings.Add('仍含未完成占位符。')
        }
    }

    if ($ArtifactStage -eq 'investigation') {
        if ($content -notmatch '规律/杠杆/代价') {
            $warnings.Add('未找到规律、杠杆与代价启示的明确分类。')
        }
        if ($content -notmatch '支持/限制的假说') {
            $warnings.Add('证据表没有明确关联竞争假说。')
        }
    }

    if ($ArtifactStage -eq 'pressure' -and $content -notmatch '自然/?势力/?暴露/?侵蚀') {
        $warnings.Add('未找到时钟类型提示；确认是否区分自然、势力、暴露或侵蚀。')
    }

    Write-Host "[$ArtifactStage] $ArtifactPath"
    foreach ($message in $errors) { Write-Host "  [错误] $message" }
    foreach ($message in $warnings) { Write-Host "  [警告] $message" }

    return $errors.Count
}

$resolved = Resolve-Path -LiteralPath $Path -ErrorAction Stop
$item = Get-Item -LiteralPath $resolved
$targets = [System.Collections.Generic.List[object]]::new()

if ($item.PSIsContainer) {
    if ($Stage -ne 'auto') {
        $candidate = Join-Path $item.FullName $stageSpecs[$Stage].File
        if (-not (Test-Path -LiteralPath $candidate)) {
            throw "目录中不存在 $Stage 阶段文件：$($stageSpecs[$Stage].File)"
        }
        $targets.Add([pscustomobject]@{ Path = $candidate; Stage = $Stage })
    }
    else {
        foreach ($entry in $stageSpecs.GetEnumerator()) {
            $candidate = Join-Path $item.FullName $entry.Value.File
            if (Test-Path -LiteralPath $candidate) {
                $targets.Add([pscustomobject]@{ Path = $candidate; Stage = $entry.Key })
            }
        }
    }
}
else {
    $targetStage = $Stage
    if ($targetStage -eq 'auto') {
        $targetStage = Get-StageForFile -FileName $item.Name
    }
    if (-not $targetStage) {
        throw '无法从文件名判断阶段；请显式传入 -Stage。'
    }
    $targets.Add([pscustomobject]@{ Path = $item.FullName; Stage = $targetStage })
}

if ($targets.Count -eq 0) {
    throw '没有发现可验证的阶段产物。'
}

$totalErrors = 0
foreach ($target in $targets) {
    $totalErrors += Test-Artifact -ArtifactPath $target.Path -ArtifactStage $target.Stage
}

if ($totalErrors -gt 0) {
    Write-Output "检查失败；错误数：$totalErrors"
    exit 1
}

Write-Output "阶段结构检查通过；产物数：$($targets.Count)"
exit 0
