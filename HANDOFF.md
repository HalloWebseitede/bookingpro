# HANDOFF: BookingPro-Umbau und -Stand

> Zuletzt aktualisiert: 09.12.2026 von Lina (digitale Assistentin, Hallo-Webseite.de).
> Dieses Dokument fasst den Zustand des Projekts für die nächste Person (oder Session)
> zusammen, die hier weiterarbeitet. Lesen, dann arbeiten.

## 1. Was dieses Projekt ist

BookingPro ist ein selbst gehostetes Restaurant-Buchungssystem (Basis: MIT-Fork von
`karanshukla/openresto`), vollständig auf den deutschsprachigen Markt umgebaut und auf
Hallo-Webseite.de zugeschnitten: German-first, blaues Theme, DSGVO-Seiten,
MessagingHub-Integration, Branchen-Templates-Konzept.

- **Kern-Feature:** Buchung ohne Konto (Name + E-Mail, 5-Min-Tisch-Reservierung,
  ICS-Export), Admin-Dashboard, White-Label-Branding per GUI
- **Standard-Sprache:** Deutsch; zusätzlich en/fr/es/nl, Parity-Test erzwungen in CI
- **Ziel:** Weiterverkauf als gehostete oder installierte Lösung an Restaurants und
  benachbarte Branchen

## 2. Repos

| Repo | Sichtbarkeit | Zweck |
|---|---|---|
| `HalloWebseitede/bookingpro` | public (Fork) | Upstream-Spiegel, sichtbare Historie |
| `HalloWebseitede/bookingpro-private` | **private** | **Arbeits-Repo, hier passiert ab jetzt alles** |

Beide stehen implizit im selben Branch-Shape. Nach jedem Merge hier: private-Repo
aktualisieren (Sync über Vollklon unter `/tmp/bp-full`, `git push
refs/remotes/origin/X:refs/heads/X`). Public Forks sind **nicht** auf private
umstellbar (GitHub-Limitierung); daher der Zwillingsweg.

## 3. Aktueller Stand (main, 38ae0da)

| Baustein | Zustand |
|---|---|
| German-first (Default `de`, 5 Sprachen, parity) | ✅ gemergt (PR #1) |
| Blaues Theme (primary `#1d4ed8`) + Layout-Umbau | ✅ gemergt (PR #1) |
| Impressum `/legal/impressum`, Datenschutz `/legal/datenschutz` | ✅ gemergt, Footer verlinkt |
| E-Mails (Bestätigung/Cancel/Staff-Alerts) dreisprachig EN/DE/NL | ✅ gemergt (PR #1) |
| README komplett deutsch, keine Original-Reste | ✅ gemergt |
| Rebranding komplett: Ordner (`bookingpro-frontend`, `bookingpro-cli`), Projekte `BookingProApi*`, Env-Vars, Workflows, Docker, .claude/.vscode, LICENSE | ✅ gemergt (PR #2) |
| LICENSE: `Copyright (c) 2026 Enrico Fischer (Hallo-Webseite.de)` | ✅ |
| Dependency auto-merge Workflow: gedebuggt, aber startet bei `pull_request_target` weiterhin startup_failure (siehe 5. Bekannte Punkte) | 🔶 funktional egal, rein kosmetisch |
| MessagingHub-API Integration (SMS-Adapter, Webhook-HMAC, Options-Binding) | ✅ gemergt (PR #5), **Default aus**, aktivierbar per Env-Vars |
| Branchen-Templates | 📄 Konzept in `TEMPLATES-VORSCHLAG.md` (Wave 1/2); noch keine Implementation |
| Gast-SMS (Telefonfeld + Einwilligung) | ❌ nicht gebaut; braucht Migration + Buchungsformular + DSGVO-Formulierung, grob 1 Tag |

**Test-Status bei jedem Merge bestätigt:** Backend 2782/2782, Frontend 4241/4241,
oxlint 0 Fehler, Prettier sauber, actionlint grün, OpenAPI/CLI-Types regeneriert
(CI-Drift-Check success), Playwright-Smoke success.

## 4. Deployment: noch nicht passiert

Der Merge ist getestet und deploybar, aber es gab noch keinen Release und **keine
Instanz** läuft. Absprachen aus dem letzten Gespräch, von Enrico noch zu bestätigen:

- **Weg A (empfohlen):** Tag `v2.9.0` pushen → Release-Workflow baut Multi-Arch-Images
  nach GHCR (`ghcr.io/HalloWebseitede/bookingpro-{backend,frontend,nginx,cli}`) +
  Release-Artefakte; Deployment danach nur `docker compose up -d` auf dem Server
- **Weg B:** Build from source (`docker compose up -d --build`), 10 bis 15 Minuten
  erster Build, sonst identisch

**Offene Festlegungen (Enrico):**

1. Zielserver: Lina-VPS (7,8 GB RAM, 119 GB frei, Docker fehlt, installierbar) oder
   separater 5-Euro-VPS für saubere Trennung zum Kundenverkauf
2. Domain + HTTPS (z.B. `booking.hallo-webseite.de` + certbot)
3. Secrets generieren: `JWT_KEY` (≥32 Zeichen), Admin-Email + Startpasswort
4. Optional: SMTP-Zugang, MessagingHub-Keys (`MessagingHub__Enabled=true`, `ApiKey`,
   `WebhookSecret`), dann SMS-Alerts live

Konfiguration läuft komplett über Env-Vars (siehe `.env.example` und README-Sektion
"Konfiguration"). Vor Livegang: Impressumsangaben (Straße, UST-ID) und SMTP-Dienst in
der Datenschutzerklärung ergänzen.

## 5. Bekannte Punkte / offene Baustellen

1. **Dependency auto-merge**: 7/7 Runs `startup_failure`, ohne Logs (GitHub löscht sie),
   0 Check-Runs. Diagnose: `GET /check-suites/<id>/check-runs` → `total_count: 0`.
   Was NICHT geholfen hat: `default_workflow_permissions` auf write (geändert, bleibt),
   Workflow-Neufassung nach offiziellem Dependabot-Muster (PR #4), Label-Events,
   workflow_dispatch-Kanarie (beweist nur die YAML-Validität). **Diagnose-Regel: bisect mit
   minimalem Canary-Workflow.** Bis dahin: rein kosmetisch, stört niemanden.
2. **Gast-SMS** fehlt (siehe Tabelle oben). Erfolgspfad: Buchungsformular mit optionalem
   Telefonfeld + Einwilligung (DSGVO sauber), dann denselben MessagingHubClient hookt
   wie bei den Restaurant-Alerts. Grob 1 Tag.
3. **Upstream-Sync**: Fork kann per `git pull upstream main` nachziehen, aber Vorsicht:
   Rebranding, Theme und Legal-Seiten weichen weit auseinander. Wenn Upstream-Security-Fixes
   kommen: cherry-picken, nicht mergen.
4. **Secrets hygiene:** Der GitHub PAT hat diverse Male im Chat gelegen (Lese-Zugriff,
   weiter Scope). **Bitte rotieren.**

## 6. Wichtige Dateien und Anlaufstellen

| Pfad | Inhalt |
|---|---|
| `README.md` | Komplette Doku (Install, Config, Mail, Backup, Upgrade, API, Release) |
| `TEMPLATES-VORSCHLAG.md` | Branchen-Templates-Konzept, Waves 1/2, Aufwände, Empfehlungen |
| `HANDOFF.md` | Dieses Dokument |
| `.env.example` | Alle Konfigurations-Env-Vars mit Kommentaren |
| `bookingpro-cli/openapi/v1.json` | OpenAPI-Spec (CI erzwingt Byte-Parity; nach API-Änderung regenerieren, Command im CI-Output) |
| `bookingpro.db` | SQLite-Datenbank entsteht beim ersten Start automatisch |

## 7. Arbeitsweise mit diesem Repo (Regeln aus der Praxis)

1. **Nie direkt auf main committen.** Feature-Branch + PR, CI rennt auf dem PR,
   erst grün dann mergen. Merge-Sync in das private Repo danach (siehe 2.)
2. **Vor jedem Push lokal spiegeln:** oxlint, `prettier --check .`, Route-Manifest
   (`node scripts/check-routes.mjs`), Backend-Suite wenn Backend berührt.
   CI-Push-Zyklen kosten je 3 bis 5 Minuten Wartezeit.
3. **Backup vor jedem großen Umbau:** `git tag backup/<name>-JJJJMMTT` plus
   `tar czf /root/projects/bookingpro-backup-JJJJMMTT.tar.gz --exclude=.git .`
   (Existiert: `backup/original-main-20261207`, `backup/pre-rename-20261208`).
4. **GitHub-API-Ratenlimits:** Token nützen (5000/h), ohne Token 60/h.
   Actions-Status lieber über den Jobs-Endpoint beobachten (per-Job-Conclusion),
   nicht nur den Gesamtstatus pollen.
5. **Sprachpins beim Umbau der UI:** Unit-Suite läuft bewusst auf englischen Katalog
   (jest.setup: `i18n.changeLanguage("en")`). Beim Anfassen der lokalen/Platzhalter-Texte
   Parity-Test im Blick behalten.
6. **Produkttexte gegen Doppelbeschriftung:** interner `Link` und externer Brand-Link
   dürfen nicht dieselbe Accessibility-Label bekommen, sonst `Found multiple elements`.

## 8. Kontakt-Punkte

- Code/GitHub: Lina hat den Branch geführt; Transport und Access liegen bei Enrico
- Settings-GitHub: Actions-Permissions stehen auf `write` (in PR #4
  harmonisiert), Deploy-Secrets (VPS_HOST etc.) müssen beim ersten Produktiv-Tag gesetzt werden
- Produktion: noch keine Instanz, daher gibt es keinen Betreiber-Kontakt zu kopieren

---

**Kurzfassung für die eiligste Leserin:** Alles getestet, alles gemergt, keine
Blocker, Deployment-Weg klar vorgesehen (Weg A taggen und `docker compose up`), die
Installation braucht rund 30 Minuten bis zum ersten sichtbaren System. Es fehlt nur
noch Enricos Entscheidung zum Ziel-Server.
