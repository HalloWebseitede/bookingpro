import { chromium, type BrowserContext } from "@playwright/test";
import fs from "fs";
import path from "path";
import { ADMIN_EMAIL, ADMIN_PASSWORD } from "./helpers";

export const ADMIN_STATE_FILE = path.join(__dirname, ".auth/admin.json");
export const GUEST_STATE_FILE = path.join(__dirname, ".auth/guest.json");

/**
 * The product's default locale is German, but the E2E specs assert against the English
 * catalog (the same choice the unit suite makes in jest.setup). Pinning the locale via
 * localStorage in the storage state resolves it deterministically on every page load,
 * admin and guest projects alike, without touching any spec.
 */
const LOCALE_ORIGIN = "http://localhost:5062";
const LOCALE_ENTRY = [{ name: "bookingpro.locale", value: "en" }];

export async function writeStates(ctx: BrowserContext) {
  const state = await ctx.storageState();
  const cookies = state.cookies.map((c) => ({ ...c, secure: false }));
  const origins = [{ origin: LOCALE_ORIGIN, localStorage: LOCALE_ENTRY }];
  fs.mkdirSync(path.dirname(ADMIN_STATE_FILE), { recursive: true });
  fs.writeFileSync(ADMIN_STATE_FILE, JSON.stringify({ ...state, cookies, origins }, null, 2));
  fs.writeFileSync(GUEST_STATE_FILE, JSON.stringify({ cookies: [], origins }, null, 2));
}

/**
 * Login once before all tests run and save the auth cookie to disk.
 * Admin tests load this state instead of navigating through the login form,
 * which would otherwise exhaust the 5-per-minute auth rate limit.
 */
export default async function globalSetup() {
  const browser = await chromium.launch();
  const ctx = await browser.newContext({ baseURL: "http://localhost:5062" });
  const page = await ctx.newPage();

  // Hit the login API once — sets the bookingpro_auth cookie in the context
  const res = await page.request.post("/api/admin/auth/login", {
    data: { email: ADMIN_EMAIL, password: ADMIN_PASSWORD },
  });
  if (!res.ok()) {
    throw new Error(`Admin login failed during global setup (HTTP ${res.status()})`);
  }

  // Persist cookies so every admin test can load this state
  await writeStates(ctx);
  await browser.close();
}
