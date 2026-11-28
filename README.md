# ClipDesk Community

**Calendar și notificări Windows pentru creatorii de clipuri.** Organizează mai multe canale, urmărește publicările și amintește-ți să trimiți clipurile în campanii.

ClipDesk funcționează local, fără cont ClipDesk, abonament, parole sociale sau server. Interfața este în limba română.

## Ce poți face

- Adaugi propriile canale YouTube, TikTok, Instagram sau altă platformă.
- Asociezi fiecărui canal o campanie și un termen opțional de depunere.
- Adaugi și editezi clipuri, ore, linkuri și stări: schiță, planificat, publicat, depus.
- Filtrezi calendarul după canal, stare sau titlu.
- Primești notificări înainte de ora aleasă, la acea oră și după 10 sau 25 minute.
- Activezi notificările separat pe canale sau clipuri.
- Adaugi mementouri personale, cu dată, oră și link opțional.
- Alegi fusul orar și pornirea automată odată cu Windows.
- Imporți și exporți calendarul în JSON.

**Calendarul este local.** Adăugarea unui clip nu îl încarcă și nu îl programează pe YouTube, TikTok sau Instagram. ClipDesk nu verifică automat dacă postarea este publică și nu trimite automat clipuri în campanii. Stările și orele sunt introduse de utilizator; verifică publicarea și regulile campaniei înainte de depunere.

## Instalare pentru utilizatori

Necesită Windows 10/11 cu .NET Framework 4.8. Executabilul nu este semnat digital.

1. Din secțiunea **Releases** a repository-ului, descarcă arhiva `clipdesk-community-v1.0.0-windows.zip` publicată de maintainer.
2. Extrage arhiva într-un folder.
3. Deschide `ClipDesk.exe`. Datele se salvează în `%LOCALAPPDATA%\ClipDeskCommunity\Data`.

Pentru mod portabil, deschide `Run-Portable.cmd`: datele vor fi în `user-data`, lângă executabil. Păstrează aplicația într-un folder în care ai drept de scriere.

Opțional, `Install.ps1` instalează aplicația pentru utilizatorul curent și creează o scurtătură **ClipDesk Community** pe Desktop, fără drepturi de administrator. Pentru pornire automată, bifează opțiunea din aplicație sau folosește `Install.ps1 -StartWithWindows`. `Uninstall.ps1` elimină instalarea și scurtăturile, păstrând datele personale.

## Prima utilizare

1. Apasă **+ Canal** și introdu numele, platforma și campania. Folosește termenul cerut de campanie; `0` dezactivează avertizarea de expirare.
2. Apasă **+ Clip**, introdu titlul și ora și, dacă există, linkurile postării și paginii de editare.
3. În **Setări**, alege fusul orar și notificările. La prima pornire este folosit fusul Windows.
4. Pentru alte sarcini, folosește **+ Memento**.
5. După publicare și depunere, marchează clipul ca **Depus**.

X ascunde aplicația lângă ceas. Click pe pictogramă o redeschide; **Ieșire** din meniul pictogramei o oprește. Notificările funcționează numai cât timp aplicația rulează. Calculatorul oprit sau în repaus nu este trezit de ClipDesk. La repornire, mementourile relevante din ultimele 24 de ore sunt recuperate. Windows poate filtra notificările prin setările sale, inclusiv Nu deranjați.

## Date, backup și confidențialitate

- `calendar.json`: canale, clipuri, mementouri și preferințe.
- `alert-state.json`: etapele deja notificate, pentru a evita repetarea lor.
- `*.backup`: versiunea anterioară a fiecărui fișier salvat.
- `notifications.log` / `errors.log`: diagnostic local; aplicația nu trimite telemetrie.

Înainte de a restaura un backup, închide aplicația din meniul pictogramei, păstrează o copie a fișierului curent și copiază backupul la numele fișierului original. Un calendar invalid nu este înlocuit automat cu unul gol.

Exporturile JSON pot conține numele canalelor, titluri și linkuri personale. Nu le include în repository, issue-uri sau release-uri. Arhivele oficiale sunt construite dintr-o listă explicită de fișiere publice și nu includ directoarele de date.

## Import JSON

Din **Setări → Importă JSON**, selectează un calendar în formatul din [`examples/calendar.example.json`](examples/calendar.example.json). Exemplul folosește numai date fictive și linkuri `example.com`; ajustează datele înainte de utilizare.

Importul îmbină canalele, clipurile și mementourile după ID. Reimportarea aceluiași fișier actualizează elementele fără a le duplica. Preferințele locale nu sunt înlocuite prin import. Datele trebuie să includă offsetul de fus orar, de exemplu `2030-07-10T21:00:00+03:00`. Formatul este descris în [`docs/calendar-format.md`](docs/calendar-format.md).

## Compilare și verificare

Pe Windows, din PowerShell, în rădăcina proiectului:

```powershell
.\scripts\build.ps1
.\scripts\test.ps1
.\scripts\check-public.ps1
.\scripts\package.ps1
```

Compilarea folosește compilatorul .NET Framework din Windows, fără NuGet sau dependențe externe. Executabilul apare în `build/ClipDesk.exe`. Cele 41 de verificări acoperă notificările, deduplicarea, fusurile orare, persistența, importul și validarea datelor. Rezultatele sunt în `test-results/self-test.txt`.

Pachetarea produce două arhive în `dist/`: sursele pentru GitHub și aplicația pentru Windows, plus sume SHA-256. GitHub Actions compilează, testează și construiește aceleași pachete pe Windows.

Instrucțiuni pentru prima publicare: [`docs/publishing.md`](docs/publishing.md). Contribuții: [`CONTRIBUTING.md`](CONTRIBUTING.md). Licență: [MIT](LICENSE).

## English

ClipDesk Community is a local Windows calendar and reminder app for short-form video creators. Add your own channels, campaigns, clips and personal reminders. The current UI is Romanian. No social account credentials, backend, subscription or telemetry are required. It does **not** upload, schedule or submit videos to external platforms; it reminds you about the times and deadlines you enter.

Requires Windows 10/11 and .NET Framework 4.8. Build with `scripts/build.ps1`, run the self-tests with `scripts/test.ps1`, and create source/Windows ZIP packages with `scripts/package.ps1`. See the MIT license and contribution guide.
