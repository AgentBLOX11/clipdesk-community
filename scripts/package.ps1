param([ValidatePattern('^\d+\.\d+\.\d+(?:-[A-Za-z0-9.-]+)?$')][string]$Version = '1.0.0')
$ErrorActionPreference = 'Stop'
$project = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$exe = Join-Path $project 'build\ClipDesk.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw 'Run scripts/build.ps1 first.' }
& (Join-Path $PSScriptRoot 'check-public.ps1')
$dist = Join-Path $project 'dist'
$staging = Join-Path $project ('build\package-staging\' + [Guid]::NewGuid().ToString('N'))
$source = Join-Path $staging 'ClipDesk-Source'
$windows = Join-Path $staging 'ClipDesk-Windows'
New-Item -ItemType Directory -Force -Path $source, $windows, $dist | Out-Null
foreach ($relative in @(& (Join-Path $PSScriptRoot 'public-files.ps1'))) {
    $destination = Join-Path $source $relative
    New-Item -ItemType Directory -Force -Path ([IO.Path]::GetDirectoryName($destination)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $project $relative) -Destination $destination
}
Copy-Item -LiteralPath $exe -Destination (Join-Path $windows 'ClipDesk.exe')
foreach ($name in @('README.md', 'LICENSE', 'CHANGELOG.md')) { Copy-Item -LiteralPath (Join-Path $project $name) -Destination (Join-Path $windows $name) }
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'install.ps1') -Destination (Join-Path $windows 'Install.ps1')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'uninstall.ps1') -Destination (Join-Path $windows 'Uninstall.ps1')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Run-Portable.cmd') -Destination (Join-Path $windows 'Run-Portable.cmd')
Copy-Item -LiteralPath (Join-Path $project 'examples\calendar.example.json') -Destination (Join-Path $windows 'calendar.example.json')
$sourceZip = Join-Path $dist "clipdesk-community-v$Version-source.zip"
$windowsZip = Join-Path $dist "clipdesk-community-v$Version-windows.zip"
# Use .NET ZipFile: PowerShell Compress-Archive can skip dotfiles such as .github.
Add-Type -AssemblyName System.IO.Compression.FileSystem
foreach ($item in @(@{Folder=$source;Zip=$sourceZip}, @{Folder=$windows;Zip=$windowsZip})) {
    if (Test-Path -LiteralPath $item.Zip) { Remove-Item -LiteralPath $item.Zip }
    [IO.Compression.ZipFile]::CreateFromDirectory($item.Folder, $item.Zip, [IO.Compression.CompressionLevel]::Optimal, $true)
}
$hashes = foreach ($path in @($sourceZip,$windowsZip)) { (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + [IO.Path]::GetFileName($path) }
$hashes | Set-Content -LiteralPath (Join-Path $dist 'SHA256SUMS.txt') -Encoding ascii
Write-Output "Created source and Windows ZIP packages in $dist"
