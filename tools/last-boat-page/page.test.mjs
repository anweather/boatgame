// The page to try the last boat's rule on (docs/work/reviews/the-last-boat/play.html), opened as a visitor does: it runs on the rule as the game has it now, no fault, one lamp keeps him waiting on every shore, a lamp carried up behind hers by hand brings him in, and a line onto the reef does not.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { after, before, test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { kept, rules } from './make.mjs';

let browser, page;
const wrong = [];
let skip = false;
try { createRequire(import.meta.url).resolve('playwright'); } catch { skip = 'no Playwright here'; }
before(async () => {
  if (skip) return;
  browser = await createRequire(import.meta.url)('playwright').chromium.launch();
  page = await browser.newPage({ viewport: { width: 1000, height: 600 } });
  page.on('pageerror', (e) => wrong.push(e.message));
  await page.goto(pathToFileURL(kept).href);
});
after(async () => { await browser?.close(); });

const goes = (seconds) => page.evaluate((s) => lastBoat.passes(s), seconds);

test('the page runs on the rule as it is now', { skip: hasNet() ? false : 'no .NET here' }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'last-boat-'));
  try {
    const now = rules(join(folder, 'rules.js')).replace(/^export (?=const|class|function|let)/gm, '');
    assert.ok(readFileSync(kept, 'utf8').includes(now), 'run node tools/last-boat-page/make.mjs');
  } finally { rmSync(folder, { recursive: true }); }
});

for (const shore of [0, 1, 2]) test(`shore ${shore + 1}: one lamp keeps him waiting, two in line bring him in, onto the reef they do not`, { skip }, async () => {
  await page.evaluate((s) => { lastBoat.begins(s); lastBoat.lamps[1].y = -2; }, shore);
  assert.equal(await goes(60), 'One');
  await page.evaluate(() => Object.assign(lastBoat.lamps[1], { x: 17, y: -26 }));
  assert.notEqual(await goes(120), 'Ashore');
  assert.equal(await page.evaluate(() => lastBoat.rule.said.helped), false);
  await page.evaluate(() => Object.assign(lastBoat.lamps[1], { x: 0, y: -26 }));
  assert.equal(await goes(300), 'Ashore');
  assert.deepEqual(wrong, []);
});

test('a lamp is taken up, carried and stood down by hand', { skip }, async () => {
  await page.evaluate(() => { lastBoat.begins(0); Object.assign(lastBoat.lamps[1], { x: 3, y: -8 }); });
  await page.keyboard.press('KeyE');
  await page.evaluate(() => Object.assign(lastBoat.me, { x: 0, y: -24, turn: 0 }));
  await page.keyboard.press('KeyE');
  const at = await page.evaluate(() => ({ x: lastBoat.lamps[1].x, y: lastBoat.lamps[1].y }));
  assert.ok(Math.hypot(at.x, at.y + 23.5) < 0.6, JSON.stringify(at));
  assert.equal(await goes(300), 'Ashore');
  assert.deepEqual(wrong, []);
});
