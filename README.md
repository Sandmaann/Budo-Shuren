# Budo Shuren Dojo Augsburg – Webseite

[![Tests](https://github.com/Sandmaann/Budo-Shuren/actions/workflows/tests.yml/badge.svg)](https://github.com/Sandmaann/Budo-Shuren/actions/workflows/tests.yml)

🇬🇧 [English version](README.en.md)

Quelltext der Webseite des Budo Shuren Dojo Augsburg: [www.budo-shuren-dojo.de](https://www.budo-shuren-dojo.de)

Die Seite stellt den Verein und seine Abteilungen (Aikido, Genbukan, Bujinkan) vor und bietet daneben einen internen Bereich für Mitglieder und Abteilungsleiter.

> **Hinweis:** Der Quelltext ist nur zur Ansicht veröffentlicht, es gibt keine Open-Source-Lizenz. Siehe [Lizenz](#lizenz).

## Über das Projekt

Das Projekt habe ich im April 2024 als Lernprojekt für Blazor Server begonnen – daher Blazor, auch wenn das für eine Vereinsseite eigentlich überdimensioniert ist. Die Grundlage ist ohne KI entstanden; KI-Werkzeuge (GitHub Copilot, Claude Code) kamen erst später während des Live-Betriebs dazu.

## Funktionen

**Öffentlich**

- Vorstellung von Verein, Abteilungen, Trainern und Dojo; Trainingskalender
- **Aktuelles** (Blog) und **Themen** (Wissensbeiträge), beide mit Block-Editor
- **Veranstaltungen** mit Anmeldung ohne Benutzerkonto (Bestätigung per E-Mail, Selbstverwaltung über persönlichen Link)
- Kontaktformular mit Spam-Schutz ohne Captcha
- Galerien, Dokumente (Satzung, Anmeldeformular, Prüfungsprogramm)

**Intern**

- Mitgliederverwaltung mit Rollen (Admin, Abteilungsleiter, Editor, Mitglied, Gast) und Freigabe durch Admins
- Pflege von Inhalten, Bildern, Kalender und Veranstaltungen; Entwürfe werden automatisch gesichert
- Admin-Seite mit Systemzustand, Kontaktstatistik, Wartungsmodus und Migrationen

## Technik

| Bereich | Eingesetzt |
| --- | --- |
| Frontend / Backend | Blazor (.NET 10, Interactive Server), statisches SSR für öffentliche Formulare |
| Styling | TailwindCSS 3.4 (Standalone-CLI) |
| UI-Komponenten | [Syncfusion Blazor](https://www.syncfusion.com/) (Grid, Scheduler) |
| Datenbank | SQL Server über EF Core, ASP.NET Identity |
| E-Mail | MailKit mit Outbox-Warteschlange |
| Logging | NLog, optional BetterStack |
| Tests | xUnit v3, Shouldly, bUnit, NSubstitute, Testcontainers |
| Hosting | IIS, Deployment per PowerShell-Skript |

## Projektstruktur

```
BudoShuren.sln
├── BudoShurenWebsite/          Die Webanwendung
│   ├── Components/             Razor-Seiten und -Komponenten
│   ├── Services/               Fachlogik (Mail, Kontakt, Veranstaltungen, Bilder, Systemzustand …)
│   ├── Models/  Data/          EF-Modelle, DbContext, Syncfusion-Adaptoren
│   ├── Migrations/             EF-Core-Migrationen
│   ├── Styles/                 Tailwind-Quelle (budo-shuren.css)
│   ├── wwwroot/                Statische Dateien, generiertes CSS
│   └── DeployScript.ps1        Deployment auf den Server
└── BudoShurenWebsite.Tests/    Unit-, Komponenten- und Integrationstests
```

## Lokale Einrichtung

### Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (z. B. SQL Express oder LocalDB)
- Tailwind-Standalone-CLI **v3.4.3** (nicht v4, die Konfiguration ist im v3-Stil)
- Optional: Docker, damit die Integrationstests eine eigene Datenbank starten können

### 1. Geheimnisse und Verbindung setzen

Geheimnisse stehen nie im Repository. Lokal kommen sie in die User Secrets, auf dem Server in die dortige `appsettings.json`. Aus dem Ordner `BudoShurenWebsite/`:

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<verbindung>"   # nur, wenn der Standard aus appsettings.json nicht passt
dotnet user-secrets set "AdminStart:Email" "<email>"                           # erster Admin in einer neuen Datenbank
dotnet user-secrets set "AdminStart:Passwort" "<passwort>"
dotnet user-secrets set "Syncfusion:LicenseKey" "<schlüssel>"
dotnet user-secrets set "BetterStack:SourceToken" "<token>"                    # optional
dotnet user-secrets set "BetterStack:Endpoint" "<https://…betterstackdata.com>"
```

- Standard-Verbindung ist `localhost\SQLEXPRESS`, Datenbank `BudoShurenDB`.
- Ohne `Syncfusion:LicenseKey` läuft die App, die Syncfusion-Komponenten zeigen aber einen Lizenzhinweis.
- Ohne `BetterStack:SourceToken` und `BetterStack:Endpoint` wird nur auf Konsole und in `logs/` geloggt.
- Tests und CI brauchen keinen dieser Werte.

### 2. Starten

```sh
cd BudoShurenWebsite
dotnet run
```

Beim Start werden ausstehende Migrationen angewendet, die Rollen angelegt und – falls es noch keinen Admin gibt – der Admin aus `AdminStart` erzeugt.

### 3. CSS bauen

Die CLI liegt als `Tailwind/tailwindcss.exe` im (gitignorierten) Ordner neben der Solution. Aus `BudoShurenWebsite/`:

```sh
./../Tailwind/tailwindcss.exe -i ./Styles/budo-shuren.css -o ./wwwroot/budo-shuren.css --watch
```

`wwwroot/budo-shuren.css` wird erzeugt und nicht von Hand bearbeitet. Neue Tailwind-Klassen in `.razor`-Dateien erscheinen erst, nachdem die CLI neu gebaut hat.

### Schriften

Die Schriften (PT Sans, Yuji Syuku, Material Symbols) liegen in `wwwroot/fonts/` und werden vom eigenen Server ausgeliefert, nicht von Google Fonts. Sie werden mit einem Skript einmalig von Google heruntergeladen. Aus `BudoShurenWebsite/`:

```powershell
./SchriftenLaden.ps1
```

Neu ausführen, wenn

- ein neues Material-Icon gebraucht wird: vorher im Skript in `$Symbole` eintragen (die Schriftdatei enthält nur die aufgeführten Icons, sonst erscheint statt des Icons sein Name),
- sich der Text von `Wartungsseite.html` ändert (dort sind nur die Zeichen der Seite eingebettet),
- eine Schrift oder ein Schnitt dazukommt.

`wwwroot/fonts/` und der Schriftblock in `Wartungsseite.html` werden erzeugt und nicht von Hand bearbeitet.

### Migrationen

```sh
ASPNETCORE_ENVIRONMENT=Test dotnet ef migrations add <Name>
```

`dotnet-ef` ist ein lokales Tool (`dotnet tool restore`). `ASPNETCORE_ENVIRONMENT=Test` sorgt dafür, dass dabei nichts an BetterStack geloggt wird.

## Tests

Aus dem Repository-Wurzelverzeichnis:

```sh
dotnet test --solution BudoShuren.sln                                            # alle Tests
dotnet test --solution BudoShuren.sln --filter-not-trait "Category=Integration"  # schnell, ohne Datenbank
```

Integrationstests brauchen einen SQL Server: entweder über die Umgebungsvariable `BUDO_TEST_SQL` (der Datenbankname muss „Test“ enthalten, die Datenbank wird bei jedem Lauf geleert) oder automatisch per Docker-Container. Ist beides nicht vorhanden, werden sie übersprungen.

GitHub Actions führt bei jedem Pull Request und Push auf `main` alle Tests aus, auch die Integrationstests.

## Konfiguration im Betrieb

Einige Funktionen werden in der `appsettings.json` auf dem Server geschaltet:

| Schlüssel | Standard | Wirkung |
| --- | --- | --- |
| `Veranstaltungen:Aktiviert` | `false` | Modul „Veranstaltungen“ ein/aus (Menü, Seiten, Hintergrundjobs) |
| `Kontaktformular:AufraeumenAktiviert` | `true` | Löscht Absender und Text von Kontaktanfragen nach 90 Tagen |
| `Systemzustand:Token` | – | Erlaubt `GET /health` ohne Admin-Login per Header `X-Health-Token` |

**Wartungsmodus:** Solange `maintenance.flag` im Anwendungsordner liegt, liefert die Seite eine 503-Wartungsseite. `DeployScript.ps1` setzt und entfernt die Datei beim Deployment automatisch.

## Branches & Releases

Einfacher GitHub Flow:

- **`main`** ist immer deploybar. Änderungen kommen nur per Pull Request hinein, nie per direktem Push.
- **Arbeits-Branches** werden immer von `main` abgezweigt und sind kurzlebig:
  - `feature/<thema>` – neue Funktionen (z. B. `feature/event-anmeldung`)
  - `fix/<thema>` – Fehlerbehebungen, auch Hotfixes (z. B. `fix/login-cookie`)
  - `chore/<thema>` – Aufräumen, Abhängigkeiten, Doku, Build (z. B. `chore/nuget-updates`)
- **Merge** per *Squash and merge* (ein PR = ein Commit auf `main`, PR-Titel = Commit-Titel). Der Branch wird danach automatisch gelöscht.
- **Releases** sind Tags auf `main`, keine Branches:
  1. Version in `BudoShurenWebsite/BudoShurenWebsite.csproj` (`AssemblyVersion`/`FileVersion`) im PR hochzählen und den Eintrag in [CHANGELOG.md](CHANGELOG.md) ergänzen.
  2. Nach dem Merge auf GitHub ein Release anlegen: *Releases → Draft a new release*, neuer Tag `v2.0.0.2` auf `main`, *Publish release*.
  3. Das Veröffentlichen startet den Deploy (siehe [Deploy](#deploy)).
- **Hotfix** für die Live-Version: `fix/…` von `main`, PR, Merge, neues Release.

Lokal nach dem Merge aufräumen: `git switch main`, `git pull` und `git fetch --prune`.

## Deploy

Der Workflow `.github/workflows/deploy.yml` startet bei jedem veröffentlichten Release. Von Hand geht es über *Actions → Deploy → Run workflow* (nur `main`). Er

1. führt alle Tests aus (`tests.yml`),
2. baut die Website auf einem GitHub-Rechner (`dotnet publish`) und prüft, dass der Tag zur `AssemblyVersion` passt. Bei einem Release hängt er die Zip an das Release, so lässt sich eine ältere Version von Hand wieder einspielen.
3. Danach wartet er auf die Freigabe im Environment `production` und
4. ruft auf dem Astrum-Rechner (Self-hosted Runner) `DeployScript.ps1` auf: Wartungsmodus, `app_offline.htm` (IIS fährt die App herunter, sie muss nicht von Hand gestoppt werden), Backup, `appsettings.json` mergen, Dateien kopieren, IIS-Recycle. Anschließend prüft er, ob die Website mit 200 antwortet.

Schlägt etwas fehl, ist der Job rot. Das Log von `DeployScript.ps1` steht im Workflow und als `deploy-log.txt` im Website-Ordner. Bricht das Skript mittendrin ab, bleibt die Website zur Sicherheit offline: `app_offline.htm` und `maintenance.flag` im Website-Ordner löschen, wenn alles in Ordnung ist. Ist die App nach 60 Sekunden noch nicht heruntergefahren, bricht das Skript ab, bevor es etwas ändert, und die alte Version läuft weiter.

Die Logs öffentlicher Repositories kann jeder lesen. Deshalb steht der Zielpfad als Secret im Environment, nicht im Workflow. GitHub schwärzt ihn in den Logs.

### Einmalige Einrichtung

**Auf GitHub** (Repository → Settings):

1. *Actions → General → Fork pull request workflows*: **Require approval for all external contributors**. Wichtig, weil das Repository öffentlich ist: Sonst könnte ein fremder Pull Request seinen Code auf dem Astrum-Rechner ausführen. Auch nach der Freigabe laufen die Workflow-Dateien *aus dem Pull Request*: vor dem Freigeben die Änderungen unter `.github/` ansehen (kein `astrum`, kein `self-hosted`).
2. *Environments → New environment* `production`:
   - *Required reviewers*: sich selbst eintragen. Jeder Deploy wartet dann auf *Review deployments → Approve*.
   - *Deployment branches and tags*: *Selected branches and tags*, dazu Branch `main` und Tag `v*`.
   - *Environment secrets → Add secret* `DEPLOY_TARGET`: UNC-Pfad des Website-Ordners auf dem Webserver (`\\server\freigabe\ordner`).

**Collaborators:** Wer Schreibrechte am Repository hat, kann einen Branch mit eigenem Workflow pushen, der auf dem Runner läuft, ohne Freigabe und unter dem Konto des Astrum-Benutzers (Zugriff auf das Netzlaufwerk des Webservers). Deshalb keine Collaborators mit Schreibrechten; Mitarbeit per Fork und Pull Request. Werden doch welche gebraucht: Repository in eine Organisation verschieben und den Runner dort über eine Runner-Gruppe einschränken.

**Auf dem Astrum-Rechner** (keine Adminrechte nötig):

1. Auf GitHub *Settings → Actions → Runners → New self-hosted runner*, Windows, x64. Die angezeigten Befehle in PowerShell ausführen, aber im eigenen Benutzerordner, z. B. `$HOME\runner\actions-runner-budoshuren`. Der Download-Befehl und der Token stehen auf der GitHub-Seite. Der Token gilt eine Stunde.
2. Bei `config.cmd` (oder gleich mit Parametern: `.\config.cmd --url https://github.com/Sandmaann/Budo-Shuren --token <token> --name astrum-budoshuren --labels astrum --unattended`):
   - Label: **`astrum`** (der Workflow sucht `self-hosted` + `astrum`)
   - *Run as service?* **N** (geht ohne Adminrechte nicht)
3. Starten: `run.cmd`. Das Fenster muss offen bleiben. Ein getrenntes RDP-Fenster ist kein Problem, eine Abmeldung beendet den Runner.
4. Damit er nach der Anmeldung von selbst startet: Verknüpfung zu `run.cmd` in den Autostart-Ordner legen (`Win+R` → `shell:startup`).

Fremde Actions sind auf Commit-Hashes festgelegt und brauchen Runner-Version 2.327.1 oder neuer (der Runner aktualisiert sich selbst); Dependabot (`.github/dependabot.yml`) schlägt monatlich neue Versionen vor. Der Runner läuft unter dem eigenen Konto und erreicht das Netzlaufwerk genauso wie beim Kopieren von Hand. Ist er beim Deploy nicht online, wartet der Job bis zu 24 Stunden. Für ein weiteres Projekt auf demselben Rechner: eigener Ordner, eigener Runner, z. B. `$HOME\runner\actions-runner-projektX`.

Ohne GitHub geht es weiterhin von Hand: `dotnet publish -c Release -o <ordner>`, dann `powershell -ExecutionPolicy Bypass -File DeployScript.ps1 -SourcePath <ordner> -TargetPath <website-ordner>`.

## ImageSharp-Lizenz

Die Bildverarbeitung (SixLabors.ImageSharp) braucht ab Version 3.2 zum **Bauen** (Release) einen Lizenzschlüssel: `BudoShurenWebsite/sixlabors.lic`. Es ist eine kostenlose Community-Lizenz für den Verein, an die Assembly `BudoShurenWebsite` gebunden; so eine Lizenz darf laut Six Labors ins öffentliche Repository.

- **Gültig bis 06.03.2028.** Erneuern lässt sie sich in den letzten 90 Tagen davor, also ab dem 07.12.2027.
- **Läuft sie ab,** läuft die Website weiter (die Bibliothek prüft zur Laufzeit nichts). Es schlagen aber Release-Build, Tests und Deploy auf GitHub fehl, ein Deploy also, bevor er den Server anfasst. Debug-Builds zeigen nur eine Warnung.
- **Vorwarnung:** Der Deploy-Workflow zeigt ab 90 Tagen vor Ablauf eine gelbe Warnung am Run.

Erneuern: auf https://licensing.sixlabors.com/ mit derselben E-Mail-Adresse neu beantragen (Kind *NonProfit*, Assembly name `BudoShurenWebsite`). Die neue Datei unverändert über `BudoShurenWebsite/sixlabors.lic` legen, das Datum oben anpassen, per Pull Request nach `main`.

## Geplant

**Als Nächstes**

- Veranstaltungen Phase 2: Warteliste, Rundmail-Filter, Kalenderdatei (ICS) und Erinnerungen, Druckliste, Bezahlstatus, Duplizieren, Anonymisierung
- E-Mail-Benachrichtigungen: „Newsletter abonnieren“ o. Ä. (Rundmails und Benachrichtigungen zu Veranstaltungen gibt es seit 2.1)
- Bereich für (interne) Termine wie Seminare
- Abhängigkeiten aktualisieren

**Allgemein**

- Animationen (Buttons, Weiterleitungen, Scrollen, Wischen)
- Performance-Optimierungen ermitteln
- Weitere „Themen“-Beiträge schreiben (auch für SEO)

Was sich bisher geändert hat, steht in [CHANGELOG.md](CHANGELOG.md).

## Lizenz

Alle Rechte vorbehalten, siehe [LICENSE](LICENSE). Der Quelltext ist nur zur Ansicht veröffentlicht. Code, Design und Inhalte (Texte, Bilder, Logos) dürfen nur nach vorheriger Rückfrage und schriftlicher Zustimmung verwendet werden.

Die Oberfläche nutzt Komponenten von [Syncfusion](https://www.syncfusion.com/). Sie sind kommerziell lizenziert. Wer das Projekt baut oder betreibt, braucht einen eigenen Lizenzschlüssel (z. B. über die Community License).
