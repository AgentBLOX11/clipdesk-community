# Security and privacy

ClipDesk stores its data locally. It does not request passwords, tokens, Google account permissions or social platform login credentials. Opening a user-supplied HTTPS link launches the system's default browser; the browser and destination site apply their own security and privacy policies.

The importer validates references, IDs, statuses, explicit-offset timestamps and HTTPS URLs. It rejects credentials embedded in URLs. Imported content is treated as data and is not executed as a command or script.

Do not attach personal calendars, exports, private links or credentials to public issues. Report security-sensitive details privately to the repository maintainer; use GitHub private vulnerability reporting if enabled on the repository.

The application is currently unsigned. SHA-256 sums accompany packaged releases. No automatic updater downloads or executes remote code.
