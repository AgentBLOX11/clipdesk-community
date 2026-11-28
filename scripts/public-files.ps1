# Explicit source-package allowlist. Runtime data and media can never be swept in recursively.
@(
    '.gitignore', '.gitattributes',
    'README.md', 'LICENSE', 'CHANGELOG.md', 'CONTRIBUTING.md', 'SECURITY.md',
    'src/Models.cs', 'src/Program.cs', 'src/Theme.cs', 'src/App.cs', 'src/SelfTests.cs', 'src/ClipDesk.ico',
    'scripts/build.ps1', 'scripts/test.ps1', 'scripts/check-public.ps1', 'scripts/package.ps1',
    'scripts/public-files.ps1', 'scripts/install.ps1', 'scripts/uninstall.ps1', 'scripts/Run-Portable.cmd',
    'docs/calendar-format.md', 'docs/publishing.md',
    'examples/calendar.example.json', '.github/workflows/windows.yml'
)
