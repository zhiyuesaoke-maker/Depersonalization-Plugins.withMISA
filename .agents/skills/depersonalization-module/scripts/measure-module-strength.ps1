[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$Path,

    [ValidateSet('Markdown', 'Json')]
    [string]$Format = 'Markdown',

    [string]$OutputPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$parseWarnings = [System.Collections.Generic.List[string]]::new()

function Resolve-ConfigRoot {
    param([string]$CandidatePath)

    $resolved = (Resolve-Path -LiteralPath $CandidatePath).Path
    $directCandidates = @(
        $resolved,
        (Join-Path $resolved 'Assets\Resources\Config'),
        (Join-Path $resolved 'Project_Depersonal\Assets\Resources\Config')
    )

    foreach ($candidate in $directCandidates) {
        if ((Test-Path -LiteralPath (Join-Path $candidate 'Game')) -or
            (Test-Path -LiteralPath (Join-Path $candidate 'GameModules'))) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }

    $matches = @(Get-ChildItem -LiteralPath $resolved -Directory -Filter 'Config' -Recurse -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -match '[\\/]Assets[\\/]Resources[\\/]Config$' })

    if ($matches.Count -eq 1) {
        return $matches[0].FullName
    }
    if ($matches.Count -gt 1) {
        $paths = ($matches.FullName -join "`n- ")
        throw "找到多个 Config 根目录，请直接指定其中一个：`n- $paths"
    }

    throw "未在 '$resolved' 中找到 Assets/Resources/Config。"
}

function Read-ModJson {
    param([string]$FilePath)

    try {
        $raw = Get-Content -LiteralPath $FilePath -Raw -Encoding UTF8
        # Some community files contain a backslash before Unicode curly quotes,
        # which is not a valid JSON escape. Remove only that backslash in memory.
        $sanitized = $raw -replace '\\(?=[\u2018\u2019\u201C\u201D])', ''
        return ($sanitized | ConvertFrom-Json -Depth 100)
    }
    catch {
        $parseWarnings.Add("$FilePath :: $($_.Exception.Message)")
        return $null
    }
}

function Get-ConfigValue {
    param($Json)

    if ($null -eq $Json) { return $null }
    foreach ($property in $Json.PSObject.Properties) {
        $container = $property.Value
        if ($null -ne $container -and $container.PSObject.Properties.Name -contains 'value') {
            return $container.value
        }
    }
    return $null
}

function Get-LocalizedText {
    param($Value)

    if ($null -eq $Value) { return '' }
    if ($Value -is [string]) { return $Value }
    if ($Value.PSObject.Properties.Name -contains 'InputText' -and $null -ne $Value.InputText) {
        return [string]$Value.InputText
    }
    return ''
}

function Get-Number {
    param($Value, [double]$Default = 0)

    if ($null -eq $Value) { return $Default }
    $number = 0.0
    if ([double]::TryParse([string]$Value, [ref]$number)) { return $number }
    return $Default
}

function Get-Percentile {
    param([double[]]$Values, [double]$Percentile)

    if ($null -eq $Values -or $Values.Count -eq 0) { return $null }
    $sorted = @($Values | Sort-Object)
    if ($sorted.Count -eq 1) { return [double]$sorted[0] }

    $position = ($sorted.Count - 1) * $Percentile
    $lower = [Math]::Floor($position)
    $upper = [Math]::Ceiling($position)
    if ($lower -eq $upper) { return [double]$sorted[$lower] }

    $weight = $position - $lower
    return ([double]$sorted[$lower] * (1 - $weight)) + ([double]$sorted[$upper] * $weight)
}

function Round-Nullable {
    param($Value)
    if ($null -eq $Value) { return $null }
    return [Math]::Round([double]$Value, 2)
}

function Get-RoleTypeName {
    param([int]$RoleType)
    switch ($RoleType) {
        0 { 'Human'; break }
        1 { 'Monster'; break }
        2 { 'MythicalCreature'; break }
        3 { 'GreatOldOnes'; break }
        4 { 'Investigator'; break }
        5 { 'Partner'; break }
        default { "Unknown($RoleType)" }
    }
}

function Get-DiceAverage {
    param([string]$Expression)

    if ([string]::IsNullOrWhiteSpace($Expression)) { return $null }
    $normalized = ($Expression -replace '\s+', '')
    $matches = [regex]::Matches($normalized, '[+-]?(?:\d*[dD]\d+|\d+(?:\.\d+)?)')
    if ($matches.Count -eq 0) { return $null }
    if (($matches.Value -join '') -ne $normalized) { return $null }

    $total = 0.0
    foreach ($match in $matches) {
        $token = $match.Value
        $sign = 1.0
        if ($token.StartsWith('-')) { $sign = -1.0 }
        $term = $token.TrimStart('+', '-')
        if ($term -match '^(?<count>\d*)[dD](?<sides>\d+)$') {
            $count = if ([string]::IsNullOrEmpty($Matches.count)) { 1 } else { [int]$Matches.count }
            $total += $sign * $count * (([int]$Matches.sides + 1) / 2.0)
        }
        else {
            $total += $sign * [double]$term
        }
    }
    return [Math]::Round($total, 2)
}

function Get-EffectOptionCount {
    param($EffectList)
    if ($null -eq $EffectList) { return 0 }
    $count = 0
    foreach ($effect in @($EffectList)) {
        if ($null -ne $effect -and $effect.PSObject.Properties.Name -contains 'EffectOption') {
            $count += @($effect.EffectOption).Count
        }
    }
    return $count
}

function Get-PropertyCount {
    param($Value)
    if ($null -eq $Value) { return 0 }
    return @($Value).Count
}

function Get-ConfigFiles {
    param([string]$ConfigRoot, [string]$RelativeDirectory)
    $directory = Join-Path $ConfigRoot $RelativeDirectory
    if (-not (Test-Path -LiteralPath $directory)) { return @() }
    return @(Get-ChildItem -LiteralPath $directory -File -Filter '*.txt' | Sort-Object Name)
}

$configRoot = Resolve-ConfigRoot -CandidatePath $Path
$gameRoot = Join-Path $configRoot 'Game'
$moduleRoot = Join-Path $configRoot 'GameModules'

$inventoryFolders = @(
    'BattleSkill', 'Buff', 'Career', 'Charator', 'ExploreInitiativeSkill',
    'Item', 'ItemProcess', 'Magic', 'MonsterBattleSkill', 'MythicalItem',
    'PartnerData', 'Trait'
)
$inventory = [ordered]@{}
foreach ($folder in $inventoryFolders) {
    $inventory[$folder] = @(Get-ConfigFiles -ConfigRoot $configRoot -RelativeDirectory "Game\$folder").Count
}
$inventory['Rooms'] = if (Test-Path -LiteralPath $moduleRoot) {
    @(Get-ChildItem -LiteralPath $moduleRoot -Recurse -File -Filter '*.txt' |
        Where-Object { $_.Directory.Name -eq 'Room' }).Count
} else { 0 }

$modules = [System.Collections.Generic.List[object]]::new()
if (Test-Path -LiteralPath $moduleRoot) {
    foreach ($file in @(Get-ChildItem -LiteralPath $moduleRoot -Recurse -File -Filter 'ModuleForm.txt' | Sort-Object FullName)) {
        $value = Get-ConfigValue (Read-ModJson $file.FullName)
        if ($null -eq $value) { continue }
        $moduleDirectory = Split-Path -Parent $file.FullName
        $roomDirectory = Join-Path $moduleDirectory 'Room'
        $modules.Add([pscustomobject][ordered]@{
            Key       = [string]$value.ModuleKey
            Name      = Get-LocalizedText $value.IntroduceConfig.Localization_Name
            TeamLimit = [int](Get-Number $value.TeamLimit)
            Type      = [int](Get-Number $value.Type)
            Rooms     = if (Test-Path -LiteralPath $roomDirectory) { @(Get-ChildItem -LiteralPath $roomDirectory -File -Filter '*.txt').Count } else { 0 }
            File      = $file.FullName
        })
    }
}

$characters = [System.Collections.Generic.List[object]]::new()
foreach ($file in (Get-ConfigFiles -ConfigRoot $configRoot -RelativeDirectory 'Game\Charator')) {
    $value = Get-ConfigValue (Read-ModJson $file.FullName)
    if ($null -eq $value) { continue }

    $name = Get-LocalizedText $value.CharacterName
    $roleType = [int](Get-Number $value.CharacterType)
    $constitution = Get-Number $value.Constitution
    $intelligence = Get-Number $value.Intelligence
    $dexterity = Get-Number $value.Dexterity
    $hp = [Math]::Max(1, (Get-Number $value.HP_Extra) + [Math]::Ceiling($constitution * 0.2))
    $mp = [Math]::Max(0, (Get-Number $value.MP_Extra) + [Math]::Ceiling($intelligence * 0.2))
    $dodge = [Math]::Floor($dexterity / 2) + (Get-Number $value.Dodge_Extra)
    $speed = $dexterity + (Get-Number $value.Speed_Extra)
    $reasons = [System.Collections.Generic.List[string]]::new()
    if ($name -match '(?i)作者|测试|debug|test|占位') { $reasons.Add('名称疑似开发/测试配置') }
    if ($hp -le 1 -and $constitution -le 0) { $reasons.Add('零或占位生命配置') }

    $characters.Add([pscustomobject][ordered]@{
        Id                 = [int](Get-Number $value.CharacterId)
        Name               = $name
        RoleType           = $roleType
        RoleTypeName       = Get-RoleTypeName $roleType
        CanControlInBattle = [bool]$value.CanControlInBattle
        HP                 = [int]$hp
        MP                 = [int]$mp
        Armor              = [int](Get-Number $value.Armor)
        Dodge              = [int]$dodge
        Speed              = [int]$speed
        AutoRecoverHp      = [int](Get-Number $value.AutoRecoverHp)
        AutoRecoverMp      = [int](Get-Number $value.AutoRecoverMp)
        MonsterSkillCount  = Get-PropertyCount $value.MonsterSkillList.Ids
        CharacterSkillCount = Get-PropertyCount $value.CharacterSkillList.Ids
        ExclusionReason    = ($reasons -join '；')
        StatisticalOutlier = $false
        File               = $file.FullName
    })
}

foreach ($group in @($characters | Group-Object RoleTypeName)) {
    $eligible = @($group.Group | Where-Object { [string]::IsNullOrEmpty($_.ExclusionReason) })
    if ($eligible.Count -lt 4) { continue }
    $values = [double[]]@($eligible | ForEach-Object { $_.HP })
    $q1 = Get-Percentile $values 0.25
    $q3 = Get-Percentile $values 0.75
    $upperFence = $q3 + 3 * ($q3 - $q1)
    foreach ($character in $eligible) {
        if ($character.HP -gt $upperFence) { $character.StatisticalOutlier = $true }
    }
}

$characterSummary = [System.Collections.Generic.List[object]]::new()
foreach ($group in @($characters | Where-Object {
    [string]::IsNullOrEmpty($_.ExclusionReason) -and -not $_.StatisticalOutlier
} | Group-Object RoleTypeName | Sort-Object Name)) {
    $hpValues = [double[]]@($group.Group | ForEach-Object { $_.HP })
    $armorValues = [double[]]@($group.Group | ForEach-Object { $_.Armor })
    $dodgeValues = [double[]]@($group.Group | ForEach-Object { $_.Dodge })
    $characterSummary.Add([pscustomobject][ordered]@{
        RoleType    = $group.Name
        Count       = $group.Count
        HPMin       = Round-Nullable (Get-Percentile $hpValues 0)
        HPP25       = Round-Nullable (Get-Percentile $hpValues 0.25)
        HPMedian    = Round-Nullable (Get-Percentile $hpValues 0.5)
        HPP75       = Round-Nullable (Get-Percentile $hpValues 0.75)
        HPMax       = Round-Nullable (Get-Percentile $hpValues 1)
        ArmorMedian = Round-Nullable (Get-Percentile $armorValues 0.5)
        ArmorMax    = Round-Nullable (Get-Percentile $armorValues 1)
        DodgeMedian = Round-Nullable (Get-Percentile $dodgeValues 0.5)
    })
}

$skills = [System.Collections.Generic.List[object]]::new()
foreach ($entry in @(
    @{ Directory = 'Game\BattleSkill'; Kind = 'BattleSkill' },
    @{ Directory = 'Game\MonsterBattleSkill'; Kind = 'MonsterBattleSkill' }
)) {
    foreach ($file in (Get-ConfigFiles -ConfigRoot $configRoot -RelativeDirectory $entry.Directory)) {
        $value = Get-ConfigValue (Read-ModJson $file.FullName)
        if ($null -eq $value) { continue }

        $expression = ''
        if ($null -ne $value.CustomDamage -and $value.CustomDamage.PSObject.Properties.Name -contains 'Value') {
            $expression = [string]$value.CustomDamage.Value
        }
        elseif ([bool]$value.UseWeaponDamage) {
            $expression = 'WEAPON'
        }
        $ratio = Get-Number $value.DamageRatio 1
        $average = Get-DiceAverage $expression
        $nominal = if ($null -eq $average) { $null } else { [Math]::Round($average * $ratio, 2) }
        $effectCount = Get-EffectOptionCount $value.EffectList
        $serialized = $value | ConvertTo-Json -Depth 100 -Compress

        $skills.Add([pscustomobject][ordered]@{
            Id                    = [int](Get-Number $value.Id)
            Name                  = Get-LocalizedText $value.Name
            Kind                  = $entry.Kind
            SkillValue            = [int](Get-Number $value.SkillValue)
            NeedDice              = [bool]$value.NeedDice
            NeedDamage            = [bool]$value.NeedDamage
            DamageExpression      = $expression
            DamageRatio           = [Math]::Round($ratio, 2)
            NominalDamageAverage  = $nominal
            EffectOptionCount     = $effectCount
            HasAreaEffect         = ($serialized -match '"IsAOEAttack":true')
            HasDirectDeath        = ($serialized -match '"IsDirectDeath":true')
            File                  = $file.FullName
        })
    }
}

$skillSummary = [System.Collections.Generic.List[object]]::new()
foreach ($group in @($skills | Group-Object Kind | Sort-Object Name)) {
    $known = @($group.Group | Where-Object { $null -ne $_.NominalDamageAverage })
    $values = [double[]]@($known | ForEach-Object { $_.NominalDamageAverage })
    $skillSummary.Add([pscustomobject][ordered]@{
        Kind                = $group.Name
        Count               = $group.Count
        KnownDamageCount    = $known.Count
        DamageMedian        = Round-Nullable (Get-Percentile $values 0.5)
        DamageP75           = Round-Nullable (Get-Percentile $values 0.75)
        DamageMax           = Round-Nullable (Get-Percentile $values 1)
        AreaEffectCount     = @($group.Group | Where-Object HasAreaEffect).Count
        DirectDeathCount    = @($group.Group | Where-Object HasDirectDeath).Count
    })
}

$result = [ordered]@{
    SchemaVersion = 1
    ConfigRoot = $configRoot
    Inventory = $inventory
    Modules = @($modules)
    CharacterSummary = @($characterSummary)
    FlaggedCharacters = @($characters | Where-Object {
        -not [string]::IsNullOrEmpty($_.ExclusionReason) -or $_.StatisticalOutlier
    } | Sort-Object RoleType, HP -Descending)
    Characters = @($characters)
    SkillSummary = @($skillSummary)
    HighestKnownSkillDamage = @($skills | Where-Object { $null -ne $_.NominalDamageAverage } |
        Sort-Object NominalDamageAverage -Descending | Select-Object -First 12)
    Skills = @($skills)
    ParseWarnings = @($parseWarnings)
    Limitations = @(
        '静态配置不能证明角色、道具、技能或战斗在流程中实际可达。',
        '标称伤害平均值仅解析基础数字骰表达式并应用 DamageRatio，不等于命中率修正后的 DPR。',
        'WEAPON、DB、Buff、条件效果、连击、范围目标、召唤与额外行动需要人工复核。',
        '统计离群值只用于提醒，不代表配置错误或应被删除。'
    )
}

if ($Format -eq 'Json') {
    $text = $result | ConvertTo-Json -Depth 20
}
else {
    $lines = [System.Collections.Generic.List[string]]::new()
    $lines.Add('# 模组强度静态画像')
    $lines.Add('')
    $lines.Add(("- Config：``{0}``" -f $configRoot))
    $lines.Add('- 说明：这是静态配置画像，不是自动难度评级。')
    $lines.Add('')
    $lines.Add('## 配置规模')
    $lines.Add('')
    $lines.Add('| 类型 | 数量 |')
    $lines.Add('|---|---:|')
    foreach ($key in $inventory.Keys) { $lines.Add("| $key | $($inventory[$key]) |") }

    if ($modules.Count -gt 0) {
        $lines.Add('')
        $lines.Add('## 模组入口')
        $lines.Add('')
        $lines.Add('| Key | 名称 | 队伍上限 | 类型 | 房间 |')
        $lines.Add('|---|---|---:|---:|---:|')
        foreach ($module in $modules) {
            $safeName = ([string]$module.Name).Replace('|', '\|').Replace("`r", ' ').Replace("`n", ' ')
            $lines.Add("| $($module.Key) | $safeName | $($module.TeamLimit) | $($module.Type) | $($module.Rooms) |")
        }
    }

    $lines.Add('')
    $lines.Add('## 角色分布（已排除命名异常与统计离群值）')
    $lines.Add('')
    $lines.Add('| 类型 | 数量 | HP 最小 | P25 | 中位 | P75 | 最大 | 护甲中位/最大 | 闪避中位 |')
    $lines.Add('|---|---:|---:|---:|---:|---:|---:|---:|---:|')
    foreach ($summary in $characterSummary) {
        $lines.Add("| $($summary.RoleType) | $($summary.Count) | $($summary.HPMin) | $($summary.HPP25) | $($summary.HPMedian) | $($summary.HPP75) | $($summary.HPMax) | $($summary.ArmorMedian)/$($summary.ArmorMax) | $($summary.DodgeMedian) |")
    }

    $flagged = @($result.FlaggedCharacters)
    if ($flagged.Count -gt 0) {
        $lines.Add('')
        $lines.Add('## 需人工确认的角色')
        $lines.Add('')
        $lines.Add('| ID | 名称 | 类型 | HP | 护甲 | 原因 |')
        $lines.Add('|---:|---|---|---:|---:|---|')
        foreach ($character in $flagged) {
            $reason = if ($character.StatisticalOutlier) {
                if ([string]::IsNullOrEmpty($character.ExclusionReason)) { '同类型 HP 统计离群' } else { "$($character.ExclusionReason)；同类型 HP 统计离群" }
            } else { $character.ExclusionReason }
            $safeCharacterName = ([string]$character.Name).Replace('|', '\|').Replace("`r", ' ').Replace("`n", ' ')
            $lines.Add("| $($character.Id) | $safeCharacterName | $($character.RoleTypeName) | $($character.HP) | $($character.Armor) | $reason |")
        }
    }

    $lines.Add('')
    $lines.Add('## 技能静态摘要')
    $lines.Add('')
    $lines.Add('| 类型 | 数量 | 可解析主伤害 | 伤害中位/P75/最大 | 范围效果 | 直接死亡 |')
    $lines.Add('|---|---:|---:|---:|---:|---:|')
    foreach ($summary in $skillSummary) {
        $lines.Add("| $($summary.Kind) | $($summary.Count) | $($summary.KnownDamageCount) | $($summary.DamageMedian)/$($summary.DamageP75)/$($summary.DamageMax) | $($summary.AreaEffectCount) | $($summary.DirectDeathCount) |")
    }

    $topSkills = @($result.HighestKnownSkillDamage)
    if ($topSkills.Count -gt 0) {
        $lines.Add('')
        $lines.Add('### 已知标称主伤害较高的技能')
        $lines.Add('')
        $lines.Add('| 名称 | 类型 | 技能值 | 表达式 | 倍率 | 标称平均 | 效果项 |')
        $lines.Add('|---|---|---:|---|---:|---:|---:|')
        foreach ($skill in $topSkills) {
            $safeSkillName = ([string]$skill.Name).Replace('|', '\|').Replace("`r", ' ').Replace("`n", ' ')
            $lines.Add("| $safeSkillName | $($skill.Kind) | $($skill.SkillValue) | $($skill.DamageExpression) | $($skill.DamageRatio) | $($skill.NominalDamageAverage) | $($skill.EffectOptionCount) |")
        }
    }

    if ($parseWarnings.Count -gt 0) {
        $lines.Add('')
        $lines.Add('## 解析警告')
        $lines.Add('')
        foreach ($warning in $parseWarnings) { $lines.Add("- $warning") }
    }

    $lines.Add('')
    $lines.Add('## 使用限制')
    $lines.Add('')
    foreach ($limitation in $result.Limitations) { $lines.Add("- $limitation") }
    $text = $lines -join "`n"
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $text
}
else {
    $absoluteOutput = [System.IO.Path]::GetFullPath((Join-Path (Get-Location) $OutputPath))
    $parent = Split-Path -Parent $absoluteOutput
    if (-not (Test-Path -LiteralPath $parent)) {
        New-Item -ItemType Directory -Path $parent -Force | Out-Null
    }
    [System.IO.File]::WriteAllText($absoluteOutput, $text, [System.Text.UTF8Encoding]::new($false))
    Write-Output $absoluteOutput
}
