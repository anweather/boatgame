// How long until one can move on the cay, over a line of 10 Mbit a second with 40 ms each way, in a phone's size: the page as made here against the page as it is online (pages/walk), three times each in turn. Usage: node tools/walk-sail/loads.mjs
import { execFileSync } from 'node:child_process';
import { createRequire } from 'node:module';
import { mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { build, out } from './make.mjs';
import { root } from '../walk-code/make.mjs';
import { served } from './see.mjs';

const was = join(build, 'online'), { chromium } = createRequire(import.meta.url)('playwright'), found = { online: [], here: [] };
rmSync(was, { recursive: true, force: true });
mkdirSync(was, { recursive: true });
execFileSync('tar', ['x'], { input: execFileSync('git', ['archive', 'origin/pages/walk'], { cwd: root, maxBuffer: 1e9 }), cwd: was });
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
for (let turn = 0; turn < 3; turn++) for (const [name, folder] of [['online', was], ['here', out]]) {
  const site = await served(folder), context = await browser.newContext({ viewport: { width: 390, height: 844 }, hasTouch: true, isMobile: true }), page = await context.newPage(), cdp = await context.newCDPSession(page);
  let bytes = 0;
  await cdp.send('Network.enable');
  cdp.on('Network.loadingFinished', (e) => (bytes += e.encodedDataLength));
  await cdp.send('Network.emulateNetworkConditions', { offline: false, latency: 40, downloadThroughput: 1.25e6, uploadThroughput: 1.25e6 });
  const from = Date.now();
  await page.goto(`${site.at}#the-cay`);
  await page.waitForFunction(() => window.walk?.state.walking, null, { timeout: 60000, polling: 50 });
  found[name].push([(Date.now() - from) / 1000, Math.round(bytes / 1000)]);
  await context.close();
  site.close();
}
await browser.close();
for (const [name, all] of Object.entries(found)) console.log(`${name}: ${all.map(([s]) => s.toFixed(1)).join(', ')} s; ${all[0][1]} kB, sent whole, not zipped`);
