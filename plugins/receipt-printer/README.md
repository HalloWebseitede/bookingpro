# BookingPro Receipt Printer Plugin

Official out-of-the-box pull-with-lease plugin for printing BookingPro reservation tickets to local ESC/POS thermal printers (e.g., Epson TM-T88V over TCP port `9100`).

Built on BookingPro's generic `/api/plugins/v1/*` protocol — no database file access, no inbound firewall ports at the restaurant, works identically with SQLite and PostgreSQL.

## Quick start

1. In BookingPro **Admin → Settings → API & Plugins**, find **Receipt Printer** in the built-in catalog and click **Install**.
2. Choose the restaurant location, printer alias (e.g. `bar`), and receipt language (`en`, `nl`, `de`, `fr`, `es`).
3. Copy the one-time API key (`or_live_...`) into a root-only file (`mode 0600`) on the LAN machine connected to your thermal printer.
4. Copy [`config.example.json`](./config.example.json) to `config.json`, set your BookingPro HTTPS origin and printer IP/port, and start `bookingpro-print-agent`:

```sh
go build -trimpath -o bookingpro-print-agent .
./bookingpro-print-agent /etc/bookingpro-print-agent/config.json
```

5. Back in BookingPro **Settings → API & Plugins**, confirm the status badge turns **Online**, click **Test** to print a test receipt, and toggle the plugin **Enabled** once you've verified physical paper output.

## Design & safety guarantees

- **Outbound HTTPS only**: authenticates via `X-API-Key` against `GET /api/plugins/v1/self`, `POST /api/plugins/v1/claim`, and `POST /api/plugins/v1/result`.
- **Server never sees printer IPs**: BookingPro stores only a local alias (`printerAlias`); the agent maps aliases to local TCP `host:port` endpoints in `config.json`.
- **Crash-safe local journal**: records `"sending"` (fsynced) _before_ writing ESC/POS bytes and `"sent"`/`"uncertain"` after. If the process crashes mid-write, retries report `uncertain` instead of silently double-printing. Operators explicitly approve reprints via **Deliveries → Replay** in BookingPro, which issues a fresh `deliveryRef` with a visible `REPRINT` heading.
- **No PII on disk**: journal records contain only `deliveryRef`, `status`, and short machine reason codes.
- **Single-instance lock**: locks `stateDir` so two agents cannot share the same credential and journal directory.

## Offline receipt preview

Generate an approximate 58 mm or 80 mm HTML preview without credentials, network, or printer:

```sh
./bookingpro-print-agent --preview 80 > receipt-80.html
./bookingpro-print-agent --preview 58 > receipt-58.html
```

## Linux systemd deployment

1. Install the binary to `/usr/local/bin/bookingpro-print-agent`.
2. Create `/etc/bookingpro-print-agent/config.json` (world-readable, no secrets) and `/etc/bookingpro-print-agent/token` (`chmod 600`, owned by `root`).
3. Copy [`systemd/bookingpro-print-agent.service`](./systemd/bookingpro-print-agent.service) to `/etc/systemd/system/` and run `systemctl enable --now bookingpro-print-agent`.

## Manifest

[`bookingpro-plugin.json`](./bookingpro-plugin.json) is the canonical manifest shipped in BookingPro's built-in catalog and can also be used as a reference template for building and importing custom third-party plugins.
