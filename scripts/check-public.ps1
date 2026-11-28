$ErrorActionPreference = 'Stop'
$project = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$files = @(& (Join-Path $PSScriptRoot 'public-files.ps1'))
$rules = [ordered]@{
    'personal Windows path' = '(?i)[A-Z]:[\\/]Users[\\/][^\\/\s"'']+'
    'non-example email address' = '(?i)[A-Za-z0-9._%+-]+@(?!example\.(?:com|net|org)\b)[A-Za-z0-9.-]+\.[A-Za-z]{2,}'
    'private key' = '-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----'
    'access token' = '(?:gh[pousr]_[A-Za-z0-9]{30,}|github_pat_[A-Za-z0-9_]{30,}|sk-proj-[A-Za-z0-9_-]{20,}|ya29\.[A-Za-z0-9_-]{20,})'
    'literal user identifier' = '(?i)\b[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\b'
}
$issues = @()
foreach ($relative in $files) {
    $path = [IO.Path]::GetFullPath((Join-Path $project $relative))
    if (-not $path.StartsWith($project + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Public file list escapes project directory.' }
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing public file: $relative" }
    if ([IO.Path]::GetExtension($path) -eq '.ico') { continue }
    $content = [IO.File]::ReadAllText($path)
    foreach ($rule in $rules.GetEnumerator()) {
        if ([regex]::IsMatch($content, $rule.Value)) { $issues += "$relative : $($rule.Key)" }
    }
}
$binary = Join-Path $project 'build\ClipDesk.exe'
if (Test-Path -LiteralPath $binary) {
    $bytes = [IO.File]::ReadAllBytes($binary)
    foreach ($encoding in @([Text.Encoding]::UTF8, [Text.Encoding]::Unicode)) {
        $text = $encoding.GetString($bytes)
        foreach ($rule in $rules.GetEnumerator()) {
            if ([regex]::IsMatch($text, $rule.Value)) { $issues += "build/ClipDesk.exe : $($rule.Key)" }
        }
    }
}
if ($issues.Count -gt 0) { $issues | Select-Object -Unique | Write-Output; throw 'Public package check failed; review the named files before publishing.' }
Write-Output ("Public allowlist verified: {0} files. No matching personal paths, emails, user IDs or token patterns." -f $files.Count)
