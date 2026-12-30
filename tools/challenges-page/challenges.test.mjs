// The page of the challenges for two: the turned rules play every challenge to its end, and real keys move the one or the two in a browser with nothing gone wrong. Usage: node --test tools/challenges-page/challenges.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { after, before, test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { noBrowser } from '../lib/playwright-here.mjs';
import { hasNet } from '../rule-page/dotnet.mjs';

const noRules = hasNet() ? false : 'no .NET 8 here', skip = noRules || noBrowser(), folder = mkdtempSync(join(tmpdir(), 'two-page-')), file = join(folder, 'index.html');
let rules, browser;

before(async () => {
  if (noRules) return;
  const make = await import('./make.mjs'), turned = make.rules();
  writeFileSync(join(folder, 'rules.mjs'), turned);
  writeFileSync(file, make.whole(turned));
  rules = await import(pathToFileURL(join(folder, 'rules.mjs')));
  if (skip) return;
  const { chromium } = createRequire(import.meta.url)('playwright');
  browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
});
after(async () => {
  await browser?.close();
  rmSync(folder, { recursive: true });
});

async function opened(hash, size = { width: 640, height: 480 }, more = {}) {
  const page = await (await browser.newContext({ viewport: size, ...more })).newPage(), wrong = [];
  page.on('pageerror', (e) => wrong.push(e.message));
  await page.goto(pathToFileURL(file).href + hash);
  await page.waitForFunction(() => window.two?.ready);
  await page.evaluate(() => (window.two.held = true));
  return { page, wrong, steps: (n) => page.evaluate((k) => { for (let i = 0; i < k; i++) window.two.step(); }, n) };
}

test('the turned rules play all fifteen to the end', { skip: noRules }, () => {
  for (let which = 0; which < 15; which++) {
    const done = [1, 2, 3].filter((seed) => {
      const c = rules.AllFifteen$.Begins(which, seed);
      while (!c.done && c.clock < 240) {
        c.Steps(c.Wants(0), c.Wants(1));
        c.sounds.length = 0;
      }
      return c.done;
    });
    assert.ok(done.length >= 2, `challenge ${which}: done ${done.length} of 3`);
  }
});

test('two at one keyboard: each side answers its own keys', { skip }, async () => {
  const { page, wrong, steps } = await opened('#12'), at = () => page.evaluate(() => window.two.game.two.map((b) => [b.at.x, b.at.z, b.yaw, b.left, b.right, b.at.y]));
  await page.click('#many');
  const a = await at();
  await page.keyboard.down('KeyW');
  await page.keyboard.down('Period');
  await steps(20);
  const b = await at();
  await page.keyboard.up('KeyW');
  await page.keyboard.up('Period');
  assert.ok(Math.hypot(b[0][0] - a[0][0], b[0][1] - a[0][1]) > 0.4 && Math.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) < 0.05);
  assert.deepEqual([b[0][4], b[1][4]], [false, true]);
  await page.keyboard.down('ArrowRight');
  await page.keyboard.press('Slash');
  await steps(15);
  const c = await at();
  await page.keyboard.up('ArrowRight');
  assert.ok(Math.abs(c[1][2] - b[1][2]) > 0.2 && c[0][2] === b[0][2] && c[1][5] > b[1][5] + 0.4);
  await page.evaluate(() => window.two.draws());
  assert.deepEqual(wrong, []);
  await page.context().close();
});

test('one with the made friend: guiding by hands alone gets the raft through the reef', { skip }, async () => {
  const { page, wrong, steps } = await opened('#11');
  let down = '';
  for (let i = 0; i < 900 && !(await page.evaluate(() => window.two.game.done)); i++) {
    const want = await page.evaluate(() => {
      const { game: g } = window.two, off = g.pole.x - 8.05;
      return g.sails || g.two[0].swims ? '' : off > 0.45 ? 'KeyQ' : off < -0.45 ? 'KeyE' : Math.floor(g.clock) % 2 ? 'KeyQ KeyE' : '';
    });
    if (want !== down) {
      for (const k of down.split(' ')) if (k) await page.keyboard.up(k);
      for (const k of want.split(' ')) if (k) await page.keyboard.down(k);
      down = want;
    }
    await steps(12);
  }
  assert.equal(await page.evaluate(() => window.two.game.done), true);
  assert.deepEqual(wrong, []);
  await page.context().close();
});

test('on a phone the canvas keeps room and a finger walks', { skip }, async () => {
  const { page, wrong, steps } = await opened('#12', { width: 390, height: 844 }, { hasTouch: true, isMobile: true });
  const room = await page.evaluate(() => ({ high: document.getElementById('sea').clientHeight, wide: document.documentElement.scrollWidth, touch: !document.getElementById('touch').hidden }));
  assert.ok(room.high > 380 && room.wide <= 390 && room.touch, JSON.stringify(room));
  const was = await page.evaluate(() => window.two.game.two[0].at.z);
  await page.evaluate(() => {
    const c = document.getElementById('sea'), f = (t, y) => c.dispatchEvent(new PointerEvent(t, { pointerId: 1, pointerType: 'touch', clientX: 80, clientY: y, bubbles: true }));
    c.setPointerCapture = () => {};
    f('pointerdown', 300);
    f('pointermove', 240);
  });
  await steps(30);
  assert.ok((await page.evaluate(() => window.two.game.two[0].at.z)) > was + 0.5);
  assert.deepEqual(wrong, []);
  await page.context().close();
});
