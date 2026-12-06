[CmdletBinding()]
param(
    [string]$SourceRoot
)

$ErrorActionPreference = 'Stop'

$pluginRoot = Split-Path -Parent $PSScriptRoot
$workspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $pluginRoot '..\..\..'))
if ([string]::IsNullOrWhiteSpace($SourceRoot)) {
    $SourceRoot = Join-Path $workspaceRoot '喵法源代码\反编译源码_仅主程序集'
}

$resolvedSourceRoot = (Resolve-Path -LiteralPath $SourceRoot).Path
$assemblyRoot = Join-Path $resolvedSourceRoot 'Assembly-CSharp'
if (-not (Test-Path -LiteralPath $assemblyRoot -PathType Container)) {
    throw "Assembly-CSharp not found under: $resolvedSourceRoot"
}

$checks = @(
    [PSCustomObject]@{ File = 'MOD\BaseBuffOption.cs'; Required = @('public class BaseBuffOption : MOD_ES3Data', 'public virtual Task OnEnable(BuffData buff, BattleRole target, object[] paramArgs = null)', 'public virtual Task OnDisable(BuffData buff, BattleRole target)', 'public virtual Task OnAction(BuffData buff, BattleRole target, object[] paramArgs = null)', 'public virtual Task OnRemove(BuffData buff, BattleRole target)'); Forbidden = @('public abstract class BaseBuffOption') },
    [PSCustomObject]@{ File = 'MOD\BaseBuffCheck.cs'; Required = @('public class BaseBuffCheck : MOD_ES3Data', 'public virtual bool IsReach(BuffData data, params object[] args)'); Forbidden = @('public abstract class BaseBuffCheck') },
    [PSCustomObject]@{ File = 'MOD\ItemBaseOption.cs'; Required = @('public virtual Task Run(MOD_Dynamic_Item item, BattleRole source, BattleRole target, MOD_Dynamic_Item sourceItem = null)'); Forbidden = @() },
    [PSCustomObject]@{ File = 'GamePlayEvent\BaseOption.cs'; Required = @('public virtual Task Run(MOD_Entity_BaseUnit element)'); Forbidden = @() },
    [PSCustomObject]@{ File = 'BaseBranchCheck.cs'; Required = @('public virtual bool IsReach(MOD_Entity_BaseUnit element)'); Forbidden = @() },
    [PSCustomObject]@{ File = 'BattleSkillEvent\BattleSkillBaseOption.cs'; Required = @('public virtual Task Run(BattleActiveBehaviorData data, ParamTransmitionData param)', 'public virtual Task OnClear(BattleActiveBehaviorData data)'); Forbidden = @() },
    [PSCustomObject]@{ File = 'InterludeEvent\InterludeBaseOption.cs'; Required = @('public virtual Task Run(InterludeControl interludeCtrl, HeroRoleData roleData = null)'); Forbidden = @() },
    [PSCustomObject]@{ File = 'MOD\CareerBaseOption.cs'; Required = @('public virtual Task Run(BattleRole target, params object[] args)'); Forbidden = @() }
)

$failures = [System.Collections.Generic.List[string]]::new()
$assertionCount = 0

foreach ($check in $checks) {
    $path = Join-Path $assemblyRoot $check.File
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        $failures.Add("Missing file: $path")
        continue
    }

    $text = [System.IO.File]::ReadAllText($path)
    foreach ($required in $check.Required) {
        $assertionCount++
        if (-not $text.Contains($required)) {
            $failures.Add("Missing signature in $($check.File): $required")
        }
    }
    foreach ($forbidden in $check.Forbidden) {
        $assertionCount++
        if ($text.Contains($forbidden)) {
            $failures.Add("Obsolete declaration found in $($check.File): $forbidden")
        }
    }
}

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Error $_ }
    throw "Type signature verification failed with $($failures.Count) issue(s)."
}

Write-Host "PASS: $assertionCount signature assertions across $($checks.Count) source files."
