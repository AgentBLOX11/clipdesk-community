# Contributing

Open an issue describing the problem or improvement before making a large change. For bug reports, include the Windows version, ClipDesk version, reproduction steps and expected behavior. Remove private channel names, URLs and calendar contents from screenshots and logs.

Build and verify on Windows:

```powershell
.\scripts\build.ps1
.\scripts\test.ps1
.\scripts\check-public.ps1
```

Keep the project compatible with .NET Framework 4.8 and the bundled Windows C# compiler. The app should remain usable without social credentials, an external service, an API key or a paid account.

Add behavior tests for changes to reminder timing, timezone conversion, persistence or import validation. Inspect UI changes at normal and enlarged Windows display scales. Do not add personal calendars, downloaded campaign media, runtime logs or compiled binaries to Git.

Contributions are made under the project's MIT license.
