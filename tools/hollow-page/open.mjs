// Opens the hollow's made page as a visitor does, on a computer and on a phone: steps out on the ledge, walks, jumps, goes to three of its places and to the Light, and says every error and how long it took. Usage: node tools/hollow-page/open.mjs [folder for two pictures].
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), folder = process.argv[2], { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
let wrong = 0;
for (const [name, more] of [['computer', { viewport: { width: 640, height: 360 } }], ['phone', { viewport: { width: 240, height: 480 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 }]]) {
  const context = await browser.newContext(more), page = await context.newPage(), said = [], from = Date.now();
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(site.at);
  await page.waitForSelector('.ready', { timeout: 60000 });
  const opened = Date.now() - from;
  await page.click('#go');
  const was = await page.evaluate(() => [...window.hollow.body.at]);
  await page.evaluate(() => {
    window.hollow.state.keys.add('w');
    window.hollow.state.yaw = -0.9;
  });
  await page.waitForTimeout(6000);
  const now = await page.evaluate(() => [...window.hollow.body.at]), went = Math.hypot(now[0] - was[0], now[2] - was[2]);
  if (!(await page.evaluate(() => window.hollow.state.ears?.rooms.length === 7))) said.push('nothing is heard');
  if (folder) await page.screenshot({ path: join(folder, `open-${name}.png`), timeout: 60000 });
  await page.evaluate(() => {
    const w = window.hollow;
    w.state.keys.clear();
    [2, 5, 8].forEach((i) => document.querySelectorAll('#places button')[i].click());
    document.querySelector('#light').click();
  });
  await page.waitForTimeout(3000);
  if (went < 0.5) said.push(`the walker stood still (${went.toFixed(2)} m)`);
  console.log(`${name}: open after ${opened} ms, walked ${went.toFixed(1)} m, ${JSON.stringify(await page.evaluate(() => window.hollow.hall.counted))}${said.length ? `\n${said.join('\n')}` : ', no error'}`);
  wrong += said.length;
  await context.close();
}
await browser.close();
site.close();
process.exitCode = wrong ? 1 : 0;
