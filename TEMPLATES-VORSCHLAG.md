# Branchen-Templates für BookingPro: Vorschlag

Ziel: Aus dem Restaurant-Buchungskern ein systemwechselndes Produkt machen, das jede
"Buchung annehmende" Branche bedient, ohne Code-Forks pro Branche. Die Grundidee:
**Vertical Packs** als datengetriebene Overlays auf dem bestehenden Modell (Standorte,
Bereiche, Tische, Zeiten), nicht parallele Apps.

## Zentrale Abbildung

Das Domänenmodell ist abstrakt genug, um fast jede Branchenlogik ohne Schemaänderung
abzudecken:

| Branchen-Begriff | BookingPro-Entität |
|---|---|
| Zimmer, Wohnung, Court, Raum, Platz | Tisch (Table) |
| Sauna, Etagе, Stockwerk, Außenbereich | Bereich (Section) |
| Öffnungs-/Buchungsfenster | Opening Hours / Time Exceptions |
| Dienstleistung, Behandlungsart | (Phase 2) neues Service-Entity mit Dauer |
| Mitarbeiter, Therapeut, Trainer | (Phase 2) Resource/Zuweisung |
| Kapazität pro Slot | Seats/Belegungslimits (vorhanden) |

## Wave 1: Glossar- und Templating-Packs (1 bis 2 Tage Umsetzung)

Reines Daten-Plus-Text-Overlay, null Migration, null Frontend-Logik:

| Template | Terminologie (Slot=…) | Feature-Fokus | Zielgruppe |
|---|---|---|---|
| **Restaurant** (Standard) | Tisch | wie heute | Restaurants, Cafés |
| **Pizzeria / Abholung** | Abholfenster | Abholzeit statt Tischdauer, Warenpaket-Hinweis | Pizzerien, Imbisse |
| **Café / Bäckerei** | Platz am Fenster | Kurzslots (30 min), Stoßzeit-Steuerung | Cafés, Bakerien |
| **Salon / Friseur** | Termin, Care-Station | Behandlungsdauer, Wiederkehrende Gäste | Salons, Kosmetik, Tattoo |
| **Disco / Club** | Tisch am Strip | Nachtabschnitte, Mindestverzehr-Hinweis, Gästelisten-Vibe | Clubs, Bars, Lounges |
| **Coworking / Meetingräume** | Raum | Stunden-Slots, Ausstattungs-Icons | Coworking, Büros |
| **Tennis / Padel / Squash** | Court | Courtbelegung, repetitive Trainingstermine | Vereine, Hallen |
| **Kino / Bühne / Kultur** | Platzkontingent | Vorstellungs-Events mit fester Kapazität | Kinos, Kleinkunst, Theater |

Lieferumfang je Pack: Overlays in allen 5 Locale-Dateien (Subdictionary `vertical`),
Default-Zeiten, Icon-Set, Sende­texte der Bestätigungsmails (de/en/fr/es/nl schon
massgeschneidert, weil die Mails templated sind), Preset-Seed-JSON, das beim Anlegen
eines Standorts eingespielt wird. Umschaltbar im Admin (Dropdown beim Standort-Setup).

**Mechanik:** `t()` Wrapper oder Schema-Ordner `locales/<loc>/verticals/<pack>.json`,
aufgelöst über `Brand.verticalPack`. Der existierts Key-Parity-Test zählt künftig
Pack-Keys gegen die Baseline mit.

## Wave 2: Felddifferenzen (2 bis 3 Wochen)

Diese Branchen brauchen echte Zusatzfelder; Vorschlag pro Template:

1. **Hotel**: An-/Abreise (Mehrtagesraster statt Slots), Zimmerkategorien mit
   Belegungsregeln, Reinigungspuffer, Deposits. Nutzbar auch für Pensionen, Hostels.
2. **Ferienwohnung**: Inventory-Sicht (ein Objekt = ein belegbares Ganz), Wochenbuchung,
   Anreisefenster 15 bis 18 Uhr, Kaution/Endreinigung, Belegungsplan für Gäste sichtbar.
   Profitabelste Nische: tiny "property calendars" der Ketten sind unbequem, self-hosted
   mit Kalender-ICS-Export (vorhanden!) und MessagingHub-Erinnerungen ist ein echtes Angebot.
3. **Praxis / Physio / Coaching**: Dauer pro Leistung, Wiederholungstermine, Anamnese-Hinweis,
   Erinnerungen via MessagingHub (Artikel-6-b-Basis konsequent formulieren).
4. **Fahrschule / Prüfungszentren**: Termin pro Fahrlehrer/Fahrzeug (Resources), Prüfungs-
   slots mit fester Kapazität.
5. **Bad / Sauna / Wellness**: Zeitfenster-Tickets mit Kontingenten, Wetter-abhängige Auslastung,
   Familien-/Ermäßigungspreis für die Kass.

## Empfehlung zur Reihenfolge

1. Wave 1 als Rahmenmaschine bauen (Pack-Lader + Admin-Umschalter + 3 Packs: Restaurant,
   Pizzeria, Salon). Live-Demo pro Pack.
2. Mit dem Pack-Rahmen die restlichen Wave-1-Templates (billig, je 1 bis 2 Stunden).
3. Wave 2 mit dem template entscheiden, das zuerst Umsatz verspricht. Aus Sicht unserer
   Gesprächspartner: Ferienwohnung (Investitionsfreudige Eigentümer) und Praxis (DSGVO-
   Argument) sind die heißesten Kandidaten.
4. Pricing-Potential (Freigabe durch Enrico nötig): Template-Bundle als Add-on-Verkauf,
   Zeitrahmen in der verfügbaren Core-Gratis-Stufe lassen, um Angriffsfläche zu zeigen.

## Verwandtschaft zur MessagingHub-Integration

Beidewellen profitieren vom gleichen Kanal: Buchungsbestätigungen und Erinnerungen per
SMS/WhatsApp über die MessagingHub-API (Adapter liegt mit dieser Branche bereit: siehe
`feature/messaginghub-integration`). Je Template lassen sich Reminder-Policies definieren
("Friseur: 24 h vorher per SMS", "Ferienwohnung: 2 Tage vor Anreise per WhatsApp mit
Übergabe-Zeit").
