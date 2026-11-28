[CmdletBinding(SupportsShouldProcess)]
param([switch]$StartWithWindows)
$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot 'ClipDesk.exe'
if (-not (Test-Path -LiteralPath $source)) { $source = Join-Path $PSScriptRoot '..\build\ClipDesk.exe' }
if (-not (Test-Path -LiteralPath $source)) { throw 'ClipDesk.exe not found. Extract the Windows package or build the source project first.' }
$installDirectory = [IO.Path]::GetFullPath((Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Programs\ClipDeskCommunity'))
$target = Join-Path $installDirectory 'ClipDesk.exe'
if (-not $PSCmdlet.ShouldProcess($installDirectory, 'Install ClipDesk Community and create a Desktop shortcut')) { return }
foreach ($process in @(Get-Process -Name 'ClipDesk' -ErrorAction SilentlyContinue)) {
    if ($process.Path -and [IO.Path]::GetFullPath($process.Path) -eq $target) { Stop-Process -Id $process.Id -Force; $process.WaitForExit(5000) | Out-Null }
}
New-Item -ItemType Directory -Force -Path $installDirectory | Out-Null
if ([IO.Path]::GetFullPath($source) -ne $target) { Copy-Item -LiteralPath $source -Destination $target -Force }
$documentRoot = $PSScriptRoot
if (-not (Test-Path -LiteralPath (Join-Path $documentRoot 'LICENSE'))) { $documentRoot = Join-Path $PSScriptRoot '..' }
foreach ($name in @('LICENSE', 'README.md')) { $path = Join-Path $documentRoot $name; if (Test-Path -LiteralPath $path) { Copy-Item -LiteralPath $path -Destination (Join-Path $installDirectory $name) -Force } }
$shortcutPath = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'ClipDesk Community.lnk'
$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $target
$shortcut.WorkingDirectory = $installDirectory
$shortcut.IconLocation = "$target,0"
$shortcut.Description = 'ClipDesk Community — calendar and desktop reminders'
$shortcut.Save()
if ($StartWithWindows) {
    $startup = Start-Process -FilePath $target -ArgumentList '--install-startup' -WindowStyle Hidden -PassThru -Wait
    if ($startup.ExitCode -ne 0) { throw 'Installation succeeded, but enabling startup failed. Enable it from Settings in the app.' }
}
Write-Output "Installed ClipDesk Community. Open the Desktop shortcut: $shortcutPath"
