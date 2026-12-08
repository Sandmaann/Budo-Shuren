# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Website for the Budo Shuren Dojo Augsburg: Blazor (.NET 10, Interactive Server render mode) + TailwindCSS, SQL Server via EF Core, ASP.NET Identity. UI text, domain names and code comments are German — keep it that way.

`BudoShuren.sln` contains `BudoShurenWebsite/` (the app) and `BudoShurenWebsite.Tests/` (tests, see below). Stopping the app and applying migrations manually is done from the admin page (`/Account/Member/Admin`) via `AdminMaintenanceService`.

## Git workflow

GitHub Flow, see "Branches & Releases" in `README.md`: `main` is the only long-lived branch. Work happens on `feature/…`, `fix/…` or `chore/…` branches off `main`, merged via PR (squash only; branches auto-delete). Releases are GitHub releases with a tag `vX.Y.Z.W` matching `AssemblyVersion` in the `.csproj` (the deploy workflow checks this) — no `develop`/`release` branches. Publishing a release runs `.github/workflows/deploy.yml`: tests, `dotnet publish` on a GitHub runner, approval in the `production` environment, then `DeployScript.ps1` on a self-hosted runner (label `astrum`) that has access to the web server's share. The repository is public: never use the self-hosted runner from a workflow that runs for pull requests, and keep the target path in the `DEPLOY_TARGET` secret, not in code (public logs). Commit messages and PR texts are German.

Publishing goes through the maintainer's local tools: push with `git safepush` (same arguments as `git push`; plain `git push` is blocked), and run GitHub commands that create or change something (`gh pr create`, `gh pr merge`, `gh release create`, …) as `git later gh …`. Both may collect the action and run it later in a batch. A message that it was queued is success: do not retry or work around it, do not wait for CI, tell the user and stop there. If the next task builds on an unmerged branch, branch off that branch and rebase onto `origin/main` after the squash merge.

## Commands

Run from `BudoShurenWebsite/BudoShurenWebsite/`:

```sh
dotnet build ../BudoShuren.sln
dotnet run                                # applies pending EF migrations on startup
dotnet ef migrations add <Name>           # dotnet-ef is a local tool (.config/dotnet-tools.json)
```

`dotnet ef` runs `Program.Main` at design time. Prefix it with `ASPNETCORE_ENVIRONMENT=Test` so NLog loads the test config and nothing is sent to BetterStack. Keep `dotnet-ef` and the explicit `Microsoft.EntityFrameworkCore.Design` reference on the same version as EF Core.

Tailwind v3.4.3 (standalone CLI, not npm; `tailwindcss-windows-x64.exe` from the GitHub release, saved as `Tailwind/tailwindcss.exe` in the gitignored folder next to the solution — don't use v4, the config is v3 style):

```sh
./../Tailwind/tailwindcss.exe -i ./Styles/budo-shuren.css -o ./wwwroot/budo-shuren.css --watch
```

`wwwroot/budo-shuren.css` is generated — edit `Styles/budo-shuren.css` or `tailwind.config.js` (custom colors `primary`/`error`, fonts `yuji`/`ptsans`, extra screens like `xs`, `3xl`–`5xl`), then rebuild CSS. New Tailwind classes in `.razor` files only appear after the CLI regenerates the output.

The connection string in `appsettings.json` points to a local named SQL Server instance; startup throws if `DefaultConnection` is missing. On a machine without that instance, use a local SQL Server (e.g. SQL Express or LocalDB) and override the connection string via user secrets (never edit `appsettings.json` for this):

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=BudoShurenDev;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
dotnet user-secrets set "AdminStart:Email" "<email>"        # first admin on a new DB, see Architecture/Startup
dotnet user-secrets set "AdminStart:Passwort" "<password>"
dotnet user-secrets set "Syncfusion:LicenseKey" "<key>"     # without it the app runs, Syncfusion shows a license banner
dotnet user-secrets set "BetterStack:SourceToken" "<token>" # optional, together with BetterStack:Endpoint
dotnet user-secrets set "BetterStack:Endpoint" "<url>"
```

The repository is going to be public: never commit secrets, real connection strings or private e-mail addresses. Secrets live in user secrets locally and in the server's `appsettings.json` (empty keys in the repo's `appsettings.json` make `DeployScript.ps1` create them there).

## Tests

`BudoShurenWebsite.Tests/` uses xUnit v3 on Microsoft.Testing.Platform (opted in via `global.json`), Shouldly for assertions, `WebApplicationFactory` for HTTP tests, Testcontainers/Respawn for the database. Run from the repository root:

```sh
dotnet test --solution BudoShuren.sln                                            # all tests
dotnet test --solution BudoShuren.sln --filter-not-trait "Category=Integration"  # fast, no database needed
```

- Categories via `[Trait("Category", …)]`: `Unit` (no DB), `Integration` (real SQL Server, incl. HTTP tests; `Infrastruktur/TestAnmeldung` logs in via the `X-Test-Benutzer` header), `Komponente` (bUnit, services faked with NSubstitute).
- Database tests derive from `Infrastruktur/DatenbankTest` and use `[DatenbankFact]`. The DB comes from env var `BUDO_TEST_SQL`, e.g. `Server=localhost\SQLEXPRESS;Database=BudoShurenTests;Trusted_Connection=True;TrustServerCertificate=True` (the database name must contain "Test" because Respawn wipes it; never point it at `master` or a real DB) or else from a SQL Server container if Docker is available. Without either, these tests are skipped, not failed.
- No SQLite/InMemory: locking (`sp_getapplock`), `rowversion`, filtered indexes and collation must behave like production.
- With `ASPNETCORE_ENVIRONMENT=Test`, `Program.cs` configures NLog in code (warnings to the console) instead of loading `nlog.config`, so tests and `dotnet ef` never log to BetterStack. Don't switch this to a config file: if the file is missing, NLog silently falls back to `nlog.config`.
- GitHub Actions (`.github/workflows/tests.yml`) runs all tests including integration tests on every PR and push to `main`.
- `ModellTests` fails if the EF model changed without a migration.
- The test fixture creates the `DataProtectionKeys` table itself (without a migration history entry).

## Architecture

- **Startup (`Program.cs`)**: registers all services, then on every start runs `Database.Migrate()`, creates the `DataProtectionKeys` table via the `DataProtectionKeyContext` migration only if it is missing (older DBs have it without history entry), and seeds the roles from `Global/Roles.cs` (Admin, Abteilungsleiter, Editor, Mitglied, Gast). If no user has the Admin role, `Services/AdminBenutzerAnlage` creates one from the config section `AdminStart` (`Email`, `Passwort`; set via user secrets, never in `appsettings.json`) or promotes an existing user with that email; without that section it only logs a warning. Culture is forced to `de-DE`. Logging is NLog (`nlog.config`: file and console), not the default providers. The BetterStack target is added in code by `Global/BetterStackProtokoll` when `BetterStack:SourceToken` and `BetterStack:Endpoint` are configured, never in the `Test` environment.
- **Authorization**: Identity with `RequireConfirmedAccount`. Policies: `Aktiviert` (custom `VerifiedUserHandler` — checks `ApplicationUser.Verified`, i.e. admin-approved), `NotGuest`, `AdminOnly`. Member/admin management pages live under `Components/Account/Pages/Member/` (route prefix `/Account/Member/...`); `Ausgemustert/` holds retired Identity pages.
- **Data access**: `ApplicationDbContext` is registered both as a factory and scoped. Syncfusion components (`SfGrid`, `SfSchedule`) get their data through custom `DataAdaptor` subclasses in `Data/*Adaptor.cs`, which do search/sort/paging in memory via `DataOperations`. Separate `DataProtectionKeyContext` persists data-protection keys in the DB.
- **Mail** (`Services/Mail/`): all SMTP traffic goes through `IMailTransport` (`MailKitTransport`, credentials from the `EmailSettings` row with `IsMain`; sender is always that system address). Two ways to send:
  - `EmailSender` sends directly (Identity mails, contact form).
  - `IEmailWarteschlange` is an outbox for new features. `Hinzufuegen` adds an `EmailAusgang` row to the caller's DbContext, so the mail is only sent if the caller's `SaveChanges` succeeds. Call `VersandAnstossen()` after saving.
  - `EmailVersandHostedService` (thin shell around `EmailVersandJob`) sends due mails in batches over one connection, retries with backoff, and deletes old rows.
  - Options are in the appsettings section `EmailVersand` (all optional, validated on start). `Aktiviert=false` in tests. Use `TimeProvider` for time, never `DateTime.Now`, in new services.
- **Kontaktformular** (`Components/Shared/InteresseFormular.razor`, `Services/Kontakt/`): used on static SSR pages (form POST) and on interactive pages (sent over the circuit, no HTTP request), so its protection lives in services, not in the pipeline.
  - `KontaktSchutz` checks in this order: honeypot, time since the form was rendered (`FormularSchutz`, at least 3 seconds, at most 24 hours), content (`NachrichtenPruefung`: more than one link, links as HTML/BBCode), number of messages (`KontaktLimit`, in memory: 3 per hour per IP and per e-mail address, 20 per hour in total). No captcha.
  - `KontaktProtokoll` writes one `KontaktAnfrage` per submitted message, rejected ones included (status, reason, number of mails to the Abteilung, page, interactive or form POST). The admin page shows it in `Pages/Admin/KontaktStatistik.razor`.
  - `KontaktAufraeumHostedService` runs `KontaktAufraeumJob` hourly: it clears sender and text after 90 days (`AufbewahrenFuer`), the row stays for the numbers. The period is promised in the privacy text in `Pages/Impressum.razor`; change both together. Switch: `Kontaktformular:AufraeumenAktiviert` (`false` in tests). The sender's address must not be stored anywhere else (e.g. not as visitor id in `Visit`).
  - Form input goes into the mails HTML-encoded (`EmailSender.InteresseMail`).
- **Veranstaltungen** (events with sign-up since 2.1, see `Models/Veranstaltungen/`, `Services/Veranstaltungen/`; Phase 2/3 open, see `README.md`):
  - Feature switch `Veranstaltungen:Aktiviert` in appsettings (default `false`; `true` in Development). It hides the menu entry and pages.
  - Rules without DB access live in static classes (`KapazitaetsRechner`, `AnmeldungStatusUebergaenge`, `VeranstaltungAenderungsRegeln`, `VeroeffentlichungsPruefung`, `VeranstaltungRechte`, `KalenderEintragFabrik`). Services use them and check rights themselves: Admins manage everything, Abteilungsleiter their own Abteilung and events of the whole club (no Abteilung). `ApplicationUser.Abteilung` may hold the Abteilung's Id or Name.
  - Published public events write one `AppointmentData` per day, linked via `VeranstaltungsTagId`. These entries are read-only in the calendar, and `AppointmentAdaptorComponent` rejects edits to them. Whether a day belongs in the calendar is decided only by `KalenderEintragFabrik.GehoertInDenKalender` (organizer switch `Veranstaltung.ImKalender`, status, visibility); every action that changes one of these must run `KalenderAbgleich`. Cancelling turns `ImKalender` off unless the organizer keeps the entries (then marked via `AbgesagtUtc`).
  - Times: domain dates and deadlines are local time (Europe/Berlin, see `Global/Ortszeit`); technical timestamps end in `Utc`.
  - Public pages (`Components/Pages/Veranstaltungen/`) are static SSR, so don't add `@rendermode` to them:
    - Forms post via `[SupplyParameterFromForm]` and antiforgery.
    - `[EnableRateLimiting(VeranstaltungRateLimit.Formulare)]` limits POSTs per IP. A rejected request keeps status 429 and gets the page `Pages/ZuVieleAnfragen.razor` (re-executed as GET by `UseZuVieleAnfragenSeite`, which must stay before `UseRateLimiter`).
    - `FormularSchutz` provides a honeypot plus a minimum fill time.
  - Links in mails carry a token. Only its SHA-256 hash is stored (`AnmeldeToken`).
    - Opening a link (GET) must never change anything, because mail scanners open them. Actions run only on a POST from a button on the page.
    - Token pages call `VeranstaltungLinks.SicherheitsHeaderSetzen`. Logged paths go through `VeranstaltungLinks.OhneToken`.
  - Render user-facing Markdown with `MarkdownText.SicherZuHtml` (raw HTML disabled), and HTML-encode values in mail templates.
  - Background jobs: `VeranstaltungJobsHostedService` runs `BenachrichtigungJob` every minute and `VeranstaltungWartungJob` hourly. It only runs when `Veranstaltungen:Aktiviert` and `Veranstaltungen:HintergrundJobsAktiviert` (default `true`, `false` in tests) are both on.
    - Organizer notifications: `BenachrichtigungsAuswertung` (no DB) decides per recipient. The job sends events after `BenachrichtigtBisUtc`, either 5 minutes after the last change or as a daily digest.
    - Notification mails go to external addresses too, so they contain no phone, remark or note (`EreignisText.FuerBenachrichtigung`).
    - Links in mails created without a request use `Veranstaltungen:WebsiteUrl` (default production URL; Development: localhost).
- **Health checks** (`Services/Systemzustand/`): `GET /health` runs the checks tagged `betrieb` (database, background services, mail queue); `GET /health/alle` and the admin page also run the `daten` checks (unused images, Veranstaltungen data). Data checks report at most "Degraded". Never anonymous: only admins, or callers sending `Systemzustand:Token` in the `X-Health-Token` header.
  - Every hosted service reports start, each run (ok/error) or "switched off" to `DienstHerzschlag`; a new hosted service must do the same and be added to `DienstHerzschlag.Erwartet`.
  - Checks that look for leftover job work reuse the job's own query (e.g. `BildAufraeumJob.Abgelaufene`) plus `Pruefergebnis.JobToleranz`, so the rule exists only once.
- **Images** are stored in the database (`DbImage`, `ImageService` with ImageSharp), not as files in `wwwroot`, and served by `FilesaveController.GetImage` (ETag; public images cacheable for 7 days, internal ones revalidated on every request). Image data for an Id never changes — a new upload gets a new Id. ImageSharp 3.2+ needs the Community license file `BudoShurenWebsite/sixlabors.lic` for Release builds (committed on purpose; it expires, see README "ImageSharp-Lizenz"; the deploy workflow warns 90 days ahead). Don't move or edit it.
  - `GetImage/{id}?variante=…` serves a smaller WebP: `neuigkeit` is cropped to a fixed format (`BildZuschnitt`: landscape 4:3, portrait 3:4), `galeriekachel` (gallery tiles, `ImageCard`) is only scaled down. `BildVariantenService` creates it on first request and stores it in `BildVarianten` (deleted with the image); it also fills `DbImage.Breite/Hoehe` lazily. A new use needs a new `BildVariantenArt` plus its sizes in `BildZuschnitt`; the CSS display size must match (see `.neuigkeit-bild` in `Home/Neuigkeiten.razor`).
  - Gallery images and internal images are sent with `X-Robots-Tag: noindex` (kept out of image search on purpose); images of Neuigkeiten, Themen and Veranstaltungen stay indexable.
  - Uploads on edit pages go through `Shared/Controls/BildAuswahl.razor` (Blazor `InputFile` + `IBildUpload`), not through an HTTP endpoint and not through `SfUploader`: an upload request that finishes while the circuit is reconnecting would leave an image the page never hears about. Uploads are provisional (`VorlaeufigSeitUtc`) until the content is saved (`BildVerwendung.AlsGespeichertMarkierenAsync`); discarding calls `IBildUpload.VerwerfenAsync`.
  - Images in lists load without a server round trip: no `@onload`/`@onerror` per image, the fallback image is set by an inline `onerror`.
- **Block-based content systems** — two parallel ones with the same shape (Beitrag → ordered Blocks, typed by an enum, rendered by a `*BlockRenderer.razor`, edited with per-type editors in `Shared/*/BlockEditor/`, slug URLs via `SlugService`):
  - **Wissen / "Themen"**: models `WissenKategorie/WissenBeitrag/WissenBlock`, `WissenService`, public routes `/themen`, `/themen/{Slug}`, editor `ThemenVerwalten`/`ThemenBeitragEditor`. `WissenBlockTyp` values 0–5 are legacy (kept for DB compatibility, not selectable in the editor); new layout types start at 10.
  - **Aktuelles** (blog/news): models `AktuellesBeitrag/AktuellesBlock/AktuellesBild`, `IAktuellesService`, routes `/aktuelles`, `/aktuelles/{Slug}`, editor `AktuellesVerwalten`/`AktuellesBearbeiten`. Block types: Markdown (Markdig) and image gallery.
  - Project rule (from Copilot instructions): when fixing bugs in Aktuelles components, use the working equivalent in the Themen/Wissen area as the reference.
- **Drafts of edit pages** (`Services/Entwuerfe/`): Blazor Server keeps unsaved input only in the circuit, which is lost when a phone suspends the tab or the app restarts. Edit pages therefore save their form state every 2 seconds as a `BearbeitungsEntwurf` (one per user and key such as `aktuelles:12` / `aktuelles:neu`) via `EntwurfSicherung<T>` and restore it on load; `EntwurfHinweis` shows the notice with "Änderungen verwerfen". Wired up: `VeranstaltungBearbeiten`, `AktuellesBearbeiten`, `ThemenBeitragEditor`, `NeuigkeitenVerwalten` (own form instead of the grid dialog; the grid only lists and deletes) and `EditGalerie` (the sidebar of `GalerieVerwalten` reopens with its draft).
  - Pages that edit EF entities directly use a draft model (`AktuellesEntwurf`, `WissenEntwurf`) with `Aus`/`AnwendenAuf`; a new editor field must be added there (`BeitragEntwurfTests` fails otherwise).
  - After a successful save call `LoeschenAsync` and then `AusgangMerken`; never start saving during prerendering (`RendererInfo.IsInteractive`).
  - Drafts live as long as provisional images (`BildAufraeumJob.AufbewahrenFuer`); every draft save renews the images it references.
  - `wwwroot/js/script.js` sends the value of the focused field to the server when the tab is hidden (pages with `data-entwurf-sicherung`).
  - `DisconnectedCircuitRetentionPeriod` is 30 minutes (`Program.cs`), so a short tab switch needs no reload at all.
- **Maintenance mode**: `MaintenanceMiddleware` (first in the pipeline) returns a 503 page whenever `<ContentRootPath>/maintenance.flag` exists. `DeployScript.ps1` (parameters `-SourcePath`, `-TargetPath`, optional `-PruefUrl`; non-interactive, exit code ≠ 0 on failure) creates/removes this flag and `app_offline.htm` (so IIS stops the app and releases the DLLs; it waits up to 60 s for the main DLL to be free, otherwise aborts without changes), backs up the IIS target, merges `appsettings.json` (only fills missing/empty keys, never overwrites server values), copies the main DLL last and touches `web.config` to recycle IIS. Keep the flag path in sync between the two. Both show `Wartungsseite.html` (project root, copied into the publish output; the script puts it in place as `app_offline.htm`). While it is shown the app is down, so the page must not load anything from the site itself: inline CSS, images as `data:` URIs (`WartungsseiteTests` checks this).
- **Fonts** (PT Sans, Yuji Syuku, Material Symbols) are self-hosted: no requests to Google. `SchriftenLaden.ps1` (project folder) downloads them once into `wwwroot/fonts/` with the generated `schriften.css`, and embeds a subset as `data:` URIs in `Wartungsseite.html`. Re-run it after adding a Material icon (list `$Symbole`; Material Symbols only contains the listed icons) or changing the maintenance page's text.
- The Syncfusion license key is read from `Syncfusion:LicenseKey` in `Program.cs` (only a warning if missing); Syncfusion UI strings are localized via `Resources/SfResources.resx` + `SyncfusionLocalizer`.
- **Success/error messages** go where the page is after the action: if it reloads or navigates (static SSR form POST, `NavigateTo`), it shows the top, so the message goes at the top; in interactive components the page does not scroll, so the message goes right next to the button that triggered it (several buttons → several places, see `VeranstaltungUebersichtSeite`). `InteresseFormular` decides via `RendererInfo.IsInteractive`.
- **Links** in new code are relative to `<base href>` (appsettings `BaseHref`): no leading `/` and no bare `#anker`, see `VeranstaltungLinks` and the test helper `ModulLinks`.
