[CmdletBinding(SupportsShouldProcess)]
param()
$ErrorActionPreference = 'Stop'
$installDirectory = [IO.Path]::GetFullPath((Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Programs\ClipDeskCommunity'))
$target = Join-Path $installDirectory 'ClipDesk.exe'
if (-not $PSCmdlet.ShouldProcess($installDirectory, 'Remove ClipDesk Community installed files and shortcuts; preserve all user data')) { return }
foreach ($process in @(Get-Process -Name 'ClipDesk' -ErrorAction SilentlyContinue)) {
    if ($process.Path -and [IO.Path]::GetFullPath($process.Path) -eq $target) { Stop-Process -Id $process.Id -Force; $process.WaitForExit(5000) | Out-Null }
}
$shell = New-Object -ComObject WScript.Shell
foreach ($linkPath in @((Join-Path ([Environment]::GetFolderPath('Startup')) 'ClipDesk Community.lnk'), (Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'ClipDesk Community.lnk'))) {
    if (Test-Path -LiteralPath $linkPath) {
        $link = $shell.CreateShortcut($linkPath)
        if ($link.TargetPath -and [IO.Path]::GetFullPath($link.TargetPath) -eq $target) { Remove-Item -LiteralPath $linkPath }
    }
}
# Only remove the known installed application files, never recursively delete an install folder.
foreach ($name in @('ClipDesk.exe', 'README.md', 'LICENSE')) {
    $path = [IO.Path]::GetFullPath((Join-Path $installDirectory $name))
    if ([IO.Path]::GetDirectoryName($path) -ne $installDirectory) { throw 'Invalid uninstall target.' }
    if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path }
}
if ((Test-Path -LiteralPath $installDirectory) -and @(Get-ChildItem -LiteralPath $installDirectory -Force).Count -eq 0) { Remove-Item -LiteralPath $installDirectory }
Write-Output 'Uninstalled ClipDesk Community. User data was preserved in LocalAppData\ClipDeskCommunity\Data.'
