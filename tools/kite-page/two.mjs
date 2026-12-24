// Two at the kite maker's rock on two pages of one browser, joined by the walking page's stand-in for the room, a seventh of the words lost: what one hangs the other sees, and whoever's time is behind is brought to the other's. Usage: node tools/kite-page/two.mjs <made folder>
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), { chromium } = createRequire(import.meta.url)('playwright'), site = await served(resolve(process.argv[2])), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: 200, height: 120 } }), wrong = [];
await context.addInitScript(`window.standin=${JSON.stringify({ rate: 30, lost: 0.15, late: 0.02 })};\n${readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8')}`);
const tabs = [];
for (let i = 0; i < 2; i++) {
  const page = await context.newPage();
  page.on('pageerror', (e) => wrong.push(`${i}: ${e.message}`));
  await page.goto(`${site.at}#peak-hanging`);
  await page.waitForFunction(() => window.kites && window.walk.state.walking && window.walk.folk, null, { timeout: 90000 });
  await page.evaluate(() => {
    window.walk.drawn.frame = () => null;
    window.requestAnimationFrame = (f) => setTimeout(() => f(performance.now()), 16);
  });
  tabs.push(page);
}
const wait = (s) => new Promise((r) => setTimeout(r, s * 1000)), does = (i, f, arg) => tabs[i].evaluate(f, arg);
await wait(1);
await does(0, () => window.kites.mine.push(window.kites.hung(1, 0, window.kites.world, 'mine')));
await does(1, () => (window.kites.world += 700));
await wait(2.5);
const [a, b] = await Promise.all([0, 1].map((i) => does(i, () => ({ world: window.kites.world, sheets: window.kites.all.map((s) => [s.whose, s.bar, s.slot]), free: window.kites.slotAt(1, [104, 19, 64]) }))));
const fails = [];
if (Math.abs(a.world - b.world) > 3) fails.push(`their times are ${Math.abs(a.world - b.world).toFixed(1)} s apart`);
if (!b.sheets.some(([w, bar, slot]) => w === 'friend' && bar === 1 && slot === 0)) fails.push('the other does not see the sheet');
if (b.free !== 1) fails.push('the other could hang one on top of it');
await does(0, () => (window.kites.mine = []));
await wait(1.5);
if ((await does(1, () => window.kites.all.some((s) => s.whose === 'friend')))) fails.push('a sheet taken in still hangs for the other');
console.log(JSON.stringify({ a, b }));
console.log([...fails, ...wrong].join('\n') || 'two: well');
await browser.close();
site.close();
process.exitCode = fails.length || wrong.length ? 1 : 0;
