// The diving bell's made page held to three things: it opens and plays alone in both places without an error; two friends in the stand-in room see one bell and hear each other's cord; when the friend who keeps the round leaves, the other's goes on. Left out where the page is not made. Usage: node --test tools/bell-page/page.test.mjs
import assert from 'node:assert';
import { existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = existsSync(join(out, 'index.html')) ? false : 'the page is not made: node tools/bell-page/make.mjs';
const begins = (page, mode) => page.evaluate((m) => ((window.held = true), document.querySelector(`[data-mode=${m}]`).click()), mode);
const runs = (page, seconds) => page.evaluate((s) => {
  for (let t = 0; t < s; t += 1 / 30) window.bell.frame(1 / 30, false);
  window.bell.frame(1 / 30, true);
}, seconds);
const wait = (ms) => new Promise((d) => setTimeout(d, ms));

test('it plays alone in both places', { skip }, async () => {
  const { page, said, close } = await opened(out, '', { size: [480, 300] });
  for (const mode of ['above', 'below']) {
    await begins(page, mode);
    await runs(page, 90);
    if (mode === 'above') await page.evaluate(() => document.getElementById('again').click());
  }
  const now = await page.evaluate(() => window.bell.game.r.now);
  await close();
  assert.deepEqual(said, []);
  assert.ok(now > 89);
});

test('two friends share one bell, and the round outlives who kept it', { skip }, async () => {
  const { pages, said, close } = await opened(out, '', { size: [480, 300], tabs: 2, standin: { rate: 60 } });
  for (const p of pages) {
    await p.waitForSelector('#friends:not(.off)');
    await begins(p, 'friends');
    await runs(p, 0.2);
    await wait(150);
  }
  const both = async (seconds) => {
    for (let t = 0; t < seconds; t += 0.1) {
      await Promise.all(pages.map((p) => p.evaluate(() => window.bell.frame(0.1, false))));
      await wait(20);
    }
  };
  await both(1);
  const keeps = await Promise.all(pages.map((p) => p.evaluate(() => window.bell.game.keeps)));
  assert.deepEqual([...keeps].sort(), [false, true]);
  await pages[1].evaluate(() => {
    const g = window.bell.game;
    g.enters();
  });
  await both(0.5);
  await pages[0].evaluate(() => (window.bell.game.hands[0] = { down: true, hold: 2, thing: -1 }));
  await both(3);
  await pages[1].evaluate(() => window.bell.game.act('pull'));
  await both(1);
  const states = await Promise.all(pages.map((p) => p.evaluate(() => ({ rim: window.bell.game.r.rim, pulls: window.bell.game.r.cord.pulls }))));
  assert.ok(states[0].rim > 0.5, 'the bell went down');
  assert.ok(Math.abs(states[0].rim - states[1].rim) < 0.6, `one bell: ${states.map((s) => s.rim)}`);
  assert.deepEqual(states.map((s) => s.pulls), [1, 1]);
  const keeper = keeps.indexOf(true), other = pages[1 - keeper], was = await other.evaluate(() => window.bell.game.r.now);
  await pages[keeper].close();
  await wait(300);
  await runs(other, 2);
  const left = await other.evaluate(() => ({ keeps: window.bell.game.keeps, now: window.bell.game.r.now, rim: window.bell.game.r.rim }));
  await close();
  assert.ok(left.keeps && left.now > was + 1.5 && left.rim > 0.3, JSON.stringify(left));
  assert.deepEqual(said, []);
});
