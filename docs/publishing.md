# Publicarea pe GitHub

Publică **doar acest proiect**, nu folderul care conține proiectele, clipurile sau datele tale personale.

## Prima publicare, prin browser

1. Creează pe GitHub un repository public numit, de exemplu, `clipdesk`.
2. Extrage arhiva `clipdesk-community-v1.0.0-source.zip` și deschide folderul `ClipDesk-Source`.
3. În repository, alege **Add file → Upload files**. Încarcă fișierele din acel folder, inclusiv directoarele `src`, `scripts`, `docs`, `examples` și `.github`. Verifică să existe `README.md` direct în rădăcina repository-ului.
4. Fă commit. Workflow-ul Windows va compila, testa și construi pachetele. `.github/workflows/windows.yml` trebuie să fie inclus pentru a activa acest pas.
5. Creează o versiune în **Releases**, cu tag `v1.0.0`. Atașează arhiva Windows și `SHA256SUMS.txt` din `dist`, ca utilizatorii să poată descărca aplicația fără compilare.

Nu încărca `user-data`, `data`, `.private`, `build`, `test-results`, calendare personale, loguri sau credențiale. Pachetul sursă folosește o listă explicită de fișiere publice și nu include aceste directoare.

## Publicare cu Git

Execută comenzile doar din rădăcina acestui proiect. Înlocuiește `YOUR-USERNAME` cu utilizatorul tău GitHub.

```powershell
git init
git add README.md LICENSE CHANGELOG.md CONTRIBUTING.md SECURITY.md .gitignore .gitattributes src scripts docs examples .github
git commit -m "Release ClipDesk Community 1.0.0"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/clipdesk.git
git push -u origin main
```

La primul commit, Git poate cere configurarea numelui și adresei tale de autor. Dacă vrei confidențialitate, folosește adresa no-reply oferită de GitHub în setările contului.

## Versiuni următoare

Actualizează versiunea din `src/Program.cs`, `CHANGELOG.md` și parametrul `Version` al pachetării, apoi rulează build, teste, verificarea fișierelor publice și pachetarea. Inspectează arhivele rezultate înainte de publicare. Publicarea unui release este o acțiune manuală; workflow-ul doar produce artefacte.
