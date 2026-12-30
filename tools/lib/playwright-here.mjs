// Whether a browser can be driven on this machine: the tests that open a page are skipped with these words where it cannot.
import { existsSync } from 'node:fs';
import { createRequire } from 'node:module';

export function noBrowser(asked = () => createRequire(import.meta.url)('playwright').chromium.executablePath()) {
  try {
    return existsSync(asked()) ? false : 'no browser on this machine (npx playwright install chromium)';
  } catch {
    return 'no playwright on this machine (npm install playwright)';
  }
}
