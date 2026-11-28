param([string]$Executable = (Join-Path $PSScriptRoot '..\build\ClipDesk.exe'))
$ErrorActionPreference = 'Stop'
$executablePath = [IO.Path]::GetFullPath($Executable)
$testDirectory = Join-Path ([IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))) 'test-results'
New-Item -ItemType Directory -Force -Path $testDirectory | Out-Null
$process = Start-Process -FilePath $executablePath -ArgumentList @('--self-test', '--data-dir', ('"{0}"' -f $testDirectory)) -WindowStyle Hidden -PassThru -Wait
$results = Get-Content -LiteralPath (Join-Path $testDirectory 'self-test.txt')
$results | Write-Output
if ($process.ExitCode -ne 0 -or @($results | Where-Object { $_ -like 'FAIL:*' }).Count -gt 0) { throw 'Self-tests failed.' }
Write-Output ("{0} checks passed." -f @($results | Where-Object { $_ -like 'PASS:*' }).Count)
