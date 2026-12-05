# STOPA – zapíše každý prompt z Claude Code do Docs/ai-prompty/RRRR-MM-DD-claude-code.md
# Spúšťa ho hook UserPromptSubmit v .claude/settings.json. Nič nevypisuje, aby neovplyvnil prompt.
$ErrorActionPreference = 'SilentlyContinue'
[Console]::InputEncoding = [System.Text.Encoding]::UTF8
$raw = [Console]::In.ReadToEnd()
$d = $raw | ConvertFrom-Json
if (-not $d -or -not $d.prompt) { exit 0 }

$root = $env:CLAUDE_PROJECT_DIR
if (-not $root) { $root = $d.cwd }
$dir = Join-Path $root 'Docs/ai-prompty'
New-Item -ItemType Directory -Force -Path $dir | Out-Null

$day  = Get-Date -Format 'yyyy-MM-dd'
$time = Get-Date -Format 'HH:mm'
$file = Join-Path $dir "$day-claude-code.md"
$user = (git -C $root config user.name) 2>$null
if (-not $user) { $user = $env:USERNAME }
$sid = "$($d.session_id)"
if ($sid.Length -gt 8) { $sid = $sid.Substring(0, 8) }

$utf8 = New-Object System.Text.UTF8Encoding($false)
if (-not (Test-Path $file)) {
    [System.IO.File]::WriteAllText($file, "# Prompty – Claude Code – $day`n`nAutomatický záznam promptov (hook UserPromptSubmit). Odpovede: export relácie cez /export.`n", $utf8)
}
$entry = "`n## $time · $user · relácia $sid`n`n$($d.prompt)`n"
[System.IO.File]::AppendAllText($file, $entry, $utf8)
exit 0
