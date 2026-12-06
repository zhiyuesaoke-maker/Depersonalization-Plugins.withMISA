[CmdletBinding()]
param(
    [string]$CanonicalRoot
)

$ErrorActionPreference = 'Stop'

$pluginRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($CanonicalRoot)) {
    $CanonicalRoot = Split-Path -Parent $pluginRoot
}
$canonicalRootPath = (Resolve-Path -LiteralPath $CanonicalRoot).Path

$skills = @(
    [PSCustomObject]@{ Name = 'xia-an'; Implicit = 'false'; Required = @('SKILL.md', 'persona.md', 'agents\openai.yaml', 'references\learnings\INDEX.md', 'references\learnings\CATALOG.tsv') },
    [PSCustomObject]@{ Name = 'depersonalization-editor'; Implicit = 'true'; Required = @('SKILL.md', 'agents\openai.yaml', 'references\runtime-safety.md', 'references\arkstory.md', 'references\tutorial-library\INDEX.md', 'references\tutorial-library\HEADINGS.tsv', 'references\tutorial-library\source\readme.txt') },
    [PSCustomObject]@{ Name = 'depersonalization-plugin'; Implicit = 'true'; Required = @('SKILL.md', 'agents\openai.yaml', '人格解体源代码框架.md', 'references\source-map.md', 'references\type-families.md') }
)

$failures = [System.Collections.Generic.List[string]]::new()

foreach ($skill in $skills) {
    $skillRoot = Join-Path $canonicalRootPath $skill.Name
    if (-not (Test-Path -LiteralPath $skillRoot -PathType Container)) {
        $failures.Add("Missing skill directory: $skillRoot")
        continue
    }

    foreach ($relative in $skill.Required) {
        if (-not (Test-Path -LiteralPath (Join-Path $skillRoot $relative) -PathType Leaf)) {
            $failures.Add("$($skill.Name): missing required file $relative")
        }
    }

    $skillFile = Join-Path $skillRoot 'SKILL.md'
    if (Test-Path -LiteralPath $skillFile -PathType Leaf) {
        $skillText = [System.IO.File]::ReadAllText($skillFile)
        $lineCount = [System.IO.File]::ReadAllLines($skillFile).Count
        if ($lineCount -gt 100) {
            $failures.Add("$($skill.Name): SKILL.md has $lineCount lines; expected at most 100")
        }
        if ($skillText -notmatch '(?ms)\A---\s*\r?\nname:\s*([^\r\n]+).*?\r?\n---') {
            $failures.Add("$($skill.Name): invalid or missing YAML frontmatter")
        }
        elseif ($Matches[1].Trim(' ', '"', "'") -ne $skill.Name) {
            $failures.Add("$($skill.Name): frontmatter name does not match directory")
        }
    }

    $yamlPath = Join-Path $skillRoot 'agents\openai.yaml'
    if (Test-Path -LiteralPath $yamlPath -PathType Leaf) {
        $yamlText = [System.IO.File]::ReadAllText($yamlPath)
        if ($yamlText -notmatch "allow_implicit_invocation:\s*$($skill.Implicit)\b") {
            $failures.Add("$($skill.Name): allow_implicit_invocation should be $($skill.Implicit)")
        }
    }

    $markdownFiles = Get-ChildItem -LiteralPath $skillRoot -Recurse -File -Filter '*.md'
    foreach ($markdownFile in $markdownFiles) {
        $markdown = [System.IO.File]::ReadAllText($markdownFile.FullName)
        $links = [regex]::Matches($markdown, '\[[^\]]+\]\(([^)]+)\)')
        foreach ($link in $links) {
            $target = $link.Groups[1].Value.Trim().Trim('<', '>')
            if ($target.StartsWith('#') -or $target -match '^[a-zA-Z][a-zA-Z0-9+.-]*:') { continue }
            $pathPart = $target.Split('#')[0]
            if ([string]::IsNullOrWhiteSpace($pathPart)) { continue }
            $resolvedTarget = [System.IO.Path]::GetFullPath((Join-Path $markdownFile.DirectoryName $pathPart))
            if (-not (Test-Path -LiteralPath $resolvedTarget)) {
                $relativeMarkdown = $markdownFile.FullName.Substring($skillRoot.Length).TrimStart('\')
                $failures.Add("$($skill.Name): broken link in ${relativeMarkdown}: $target")
            }
        }
    }
}

$activeDocs = @(
    (Join-Path $canonicalRootPath 'xia-an\SKILL.md'),
    (Join-Path $canonicalRootPath 'depersonalization-editor\SKILL.md'),
    (Join-Path $canonicalRootPath 'depersonalization-editor\references\editor-workflows.md'),
    (Join-Path $canonicalRootPath 'depersonalization-plugin\SKILL.md')
)
foreach ($activeDoc in $activeDocs) {
    if ((Test-Path -LiteralPath $activeDoc) -and ([System.IO.File]::ReadAllText($activeDoc) -match '(26|38)\s*个工具')) {
        $failures.Add("Fixed MCP tool count remains in active document: $activeDoc")
    }
}

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Error $_ }
    throw "Skill validation failed with $($failures.Count) issue(s)."
}

Write-Host "PASS: validated $($skills.Count) canonical skills, frontmatter, policies, required files, links, and line limits."
