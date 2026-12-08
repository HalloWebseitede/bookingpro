# BookingPro

Selbst gehostetes Restaurant-Buchungssystem von Hallo-Webseite.de. Gäste wählen Ort, Datum, Uhrzeit und Personenzahl, tragen nur Name und E-Mail ein und bekommen sofort eine Bestätigung mit Kalender-Export. Kein Kundenkonto, keine App-Installation, keine Trackings. Betreiber verwalten Reservierungen, Tische, Bereiche, Öffnungszeiten, Buchungspausen und Branding über ein Web-Dashboard.

Umbau für den deutschsprachigen Markt: Deutsch als Standardsprache, deutschsprachige Buchungs-E-Mails, Impressum und Datenschutzerklärung integriert, komplett self-hosted ohne externe Dienste.

## Features

### Buchungsfluss
- **Tisch-Reservierung in Echtzeit**: Gewählter Zeitraum belegt den konkreten Tisch für 5 Minuten, die Buchung bestätigt mit einem Hold-Token (schutz gegen Doppelbuchung)
- **Zeitzonen-bewusst**: Alle Zeiten in UTC gespeichert, Verfügbarkeit in der IANA-Zeitzone des Restaurants gerechnet, funktioniert also auch über Grenzen hinweg korrekt
- **Beliebte Zeiten**: Slots werden je nach Nachfrage als Mittag, Abend oder Nebenzeit kategorisiert
- **Kalender-Export und Routenlink** direkt in der Bestätigung

### Gastraum und Verwaltung
- **Mehrere Standorte** pro Instanz, jede mit eigenem Stundenplan, Zeitzone und Branding
- **Flächenbereiche** (z.B. Terrasse, Bar, Hauptraum) gruppieren Tische
- **Dashboard mit Tagesansicht, Timetable, Service-Ansicht und Warteliste**
- **Buchungspause** bis zu einem Termin setzbar (z.B. Betriebsfeier), ohne die Instanz offline zu nehmen
- **Änderungsverfolgung (Activity Trail)**: Jede zustandsändernde Admin-Aktion und jeder Login-Versuch landet mit Actor, Zeitstempel, IP und Vorher/Nachher im unveränderlichen Protokoll (Retentionstandard 365 Tage)
- **API-Keys und CLI**: Langfristige, einzeln widerrufbare Keys mit Feingranularität (Buchungen, Orte, Tische, Marke, Nutzer, Audit, Gäste); dazu ein CLI-Tool für Cronjobs und Skripte. Keys ohne Gast-Scope lesen Buchungen anonymisiert (Kundenkontakt bleibt außen vor)

### Marke und Oberfläche
- **White-Label komplett**: App-Name, Primärfarbe (Standard: Blau), Favicon, Footer-Text und PWA-Icons im Dashboard pflegbar, 15 Icons zur Auswahl, Live-Vorschau, keine Redeploy nötig
- **Statische SVG-/PNG-Generierung** für PWA-Icons, plattformunabhängig (kein ImageMagick nötig)
- **Skeleton Loader und Splashscreen** mit eigenem Farbschema
- **Mehrsprachig**: Deutsch (Standard), Englisch, Französisch, Spanisch, Niederländisch, umschaltbar über einen Language Switcher; ein CI-Test zählt fehlende Übersetzungen als Buildfehler

### Sicherheit und DSGVO
- **OWASP-ZAP-API-Scan** bei jedem Push, Baselining über eine eigene Regel-Datei
- **Rate-Limiting** auf sensible Endpunkte
- **Verschlüsselte HttpOnly-Cookies** (ASP.NET Data Protection) für Sitzung und kürzliche Buchungsreferenzen
- **Hard-Delete**: Admins können Buchungsdatensätze unwiderruflich löschen, DSGVO-Featured bei der Buchungsform sichtbar
- **Impressum und Datenschutzerklärung fest eingebaut** (`/legal/impressum`, `/legal/datenschutz`)
- **Kein Konto nötig**: Gäste finden ihre Reservierung über den kurzen Buchungsreferenzcode plus E-Mail
- **Komplett self-hosted**: Kein Drittanbieter-Cloud-Dienst, kein externes CDN, keine Analytics; arbeitet ausschließlich auf dem eigenen Server

### Technologie
| Ebene | Technologie |
|---|---|
| Backend | ASP.NET Core 10, C#, Entity Framework Core, SQLite |
| Frontend | React Native (Expo Router), Web und Mobil aus einem Codebestand |
| Auth | JWT Bearer Tokens (HS256), verschlüsselte HttpOnly-Cookies |
| Bilder | Magick.NET-Q8-AnyCPU (plattformunabhängig, keine nativen Abhängigkeiten) |
| E-Mail | MailKit (SMTP) |
| Infra | Docker Compose, Nginx Reverse Proxy |
| CI | OWASP-ZAP-Scan, Migrations-Safety, Parity-Test für Übersetzungen |
| Mapping | Mapperly (Source-Generator, keine Reflection) |

## Schnellstart (eigener Server)

### Fertige Images (Empfehlung für Produktion)

`docker-compose.yml` aus dem Release laden, `.env` anlegen (Vorlage: `.env.example`) und starten:

```bash
docker compose up -d
```

Fertige `linux/amd64`- und `linux/arm64`-Images, kein Build nötig, läuft auf VPS, Raspberry Pi oder NAS. Migrationen wendet das Backend vor dem Traffic-Start selbst an.

### Selbst bauen (lokale Entwicklung)

```bash
docker compose up
```

| Oberfläche | Adresse |
|---|---|
| App | http://localhost:5062 |
| API | http://localhost:8080 |
| Frontend (Dev) | http://localhost:8081 |

### Lokale Entwicklung ohne Docker

Voraussetzungen: .NET 10 SDK, Node.js 20+.

```bash
# aus dem Repo-Root
npm run dev
```

Die SQLite-Datenbank entsteht beim ersten Lauf automatisch. Achtung: außerhalb von Docker werden hochgeladene Bilder nicht durch den Proxy ausgeliefert, Hot-Reload funktioniert trotzdem.

## Konfiguration

Backend über Umgebungsvariablen oder `appsettings.json`:

| Variable | Bedeutung | Standard |
|---|---|---|
| `JWT_KEY` | JWT-Signaturschlüssel, mindestens 32 Zeichen | Dev-Key in appsettings |
| `CONNECTION_STRING` | SQLite-Verbindung | `Data Source=./bookingpro.db` |
| `CORS_ORIGINS` | Erlaubte Origins, kommasepariert | localhost-Ports |
| `Admin:Email` | E-Mail des ersten Admins | siehe appsettings |
| `Admin:Password` | Passwort des ersten Admins | siehe appsettings |

Optionale Integrations aktivieren sich, sobald konfiguriert: Apple- und Google-Wallet-Pässe (`Wallet__Apple__*`, `Wallet__Google__*`) und Buchungserinnerungen (`Vapid__*` bzw. EAS-Projekt nativ) blenden ihre Buttons aus, solange ungesetzt. Lokale Entwicklungs­settings gehören in `BookingProApi/appsettings.Local.json` (wird automatisch geladen, per `.gitignore` ignoriert).

Für Forks mit eigener Doku, eigenem CLI oder eigenem Repo: die drei Links im Adminbereich lassen sich per `BOOKINGPRO_CLI_PACKAGE_URL`, `BOOKINGPRO_API_DOCS_URL` und `BOOKINGPRO_REPOSITORY_URL` (bzw. `Links:CliPackage`, `Links:ApiDocs`, `Links:Repository`) überschreiben.

Frontend:

| Variable | Bedeutung | Standard |
|---|---|---|
| `EXPO_PUBLIC_API_URL` | Basis-URL des Backend | `http://localhost:5062` |

### E-Mail

SMTP-Zugang im Dashboard hinterlegen. Bestätigungs-, Änderungs- und Storno-Mails werden in der Sprache des Gastes versendet (Deutsch, Englisch, Französisch, Spanisch, Niederländisch), inklusive Logodesign und Farben der Instanz. Fehlgeschlagene Sendungen landen im Dashboard und können erneut versendet werden.

## Tests

```bash
# Backend
dotnet test

# Frontend (Jest, Coverage-Ziel 100 %)
cd bookingpro-frontend && npm test

# Mit Coverage-Report
cd bookingpro-frontend && npm test -- --coverage
```

E2E-Tests mit Playwright laufen gegen den Docker-Stack. Der Übersetzungs-Parity-Test erzwingt, dass alle fünf Sprachen identische Key-Mengen haben.

## Backup, Restore und Upgrade

1. Stack stoppen (`docker compose stop`)
2. SQLite-Datenbank (`bookingpro.db`) und Bilderverzeichnis kopieren
3. Backup immer an einem Ort ablegen, der nicht im gleichen Ordner wie die Produktivdaten liegt

Upgrade: Backup ziehen, dann `docker compose pull && docker compose up -d`. Migrationen laufen automatisch. Nach jedem Upgrade einmal komplett durchklicken und Fehlerlog prüfen.

## Europäischer Betrieb (DSGVO-Checkliste vor Live-Gang)

1. Impressum (`/legal/impressum`) mit vollständigen Betreiberangaben füllen
2. Datenschutzerklärung (`/legal/datenschutz`) prüfen und eingesetzten SMTP-Dienst ergänzen
3. `JWT_KEY` setzten, Standard-Admin-Passwort ändern
4. HTTPS aktivieren, `CORS_ORIGINS` auf die Produktiv-Domain setzen
5. Löschfristen für Reservierungsdaten definieren (Admin kann Buchungen hart löschen)
6. Subprozessoren-Liste führen (eigener Server, SMTP, optional Wallet-Issuer)

## Struktur

| Ordner | Inhalt |
|---|---|
| `BookingProApi` | ASP.NET-Core-API (Controller, Konfiguration,http) |
| `BookingProApi.Core` / `BookingProApi.Domain` | Geschäftslogik und Domänenmodell |
| `BookingProApi.Infrastructure` | Persistenz, E-Mail-Versand, Seeder |
| `BookingProApi.Tests` | Backend-Tests |
| `bookingpro-frontend` | Expo-App (Gäste + Admin), i18n, Theme, Tests |
| `bookingpro-cli` | Kommandozeilenwerkzeug für die Admin-API |
| `nginx` / `nginx-vps` | Reverse-Proxy-Konfigurationen |
| `plugins` | Plugin-Beispiele |
| `docs-site` | Dokumentationsseiten |

## Release schneiden

1. Neuen Abschnitt `## [x.y.z] - JJJJ-MM-TT` oben in `CHANGELOG.md` ergänzen
2. Alle CI-Checks grün, dann mergen
3. Taggen und pushen:

   ```bash
   git tag v1.0.0
   git push origin v1.0.0
   ```

4. Das Release-Workflow baut automatisch Multi-Arch-Images, erzeugt einen GitHub-Release aus dem Changelog-Abschnitt und hängt ein gepinntes `docker-compose.yml` mit exakter Image-Version an.

## Lizenz

MIT. Details in [LICENSE](LICENSE).

---

BookingPro ist ein Produkt von Hallo-Webseite.de (Enrico Fischer, Kassel). Fragen zu Setup, Betrieb oder Anpassungen: lina@hallo-webseite.de
