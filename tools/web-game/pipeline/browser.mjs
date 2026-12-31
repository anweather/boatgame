// Has a hidden browser for the played scenes on a machine that has none: the one version of Playwright named here and its Chromium without a window, with what it needs of the system. Where Playwright is found already nothing is done. Usage: node tools/web-game/pipeline/browser.mjs [--version (says which, and no more)]
import { appendFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { asks, runs } from './lib.mjs';

const Version = '1.63.0';
if (process.argv.includes('--version')) console.log(Version);
else {
  try {
    createRequire(import.meta.url).resolve('playwright');
    console.log('there is one already');
  } catch {
    runs('npm', ['install', '--global', '--no-audit', '--no-fund', `playwright@${Version}`]);
    const modules = asks('npm', ['root', '--global']);
    runs('node', [`${modules}/playwright/cli.js`, 'install', '--with-deps', '--only-shell', 'chromium']);
    if (process.env.GITHUB_ENV) appendFileSync(process.env.GITHUB_ENV, `NODE_PATH=${modules}\n`);
    else console.log(`now: export NODE_PATH=${modules}`);
  }
}
