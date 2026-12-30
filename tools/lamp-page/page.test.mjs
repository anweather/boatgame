// The lamp's page, two tabs of it in the stand-in room with a line that holds each message up by as much as a tenth of a second: every wink arrives, each as long as it was made to a tenth of a second, and the round begins with a point of light and no errors. Run: node --test tools/lamp-page/page.test.mjs
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { noBrowser } from '../lib/playwright-here.mjs';
import { opened } from '../walk-page/look.mjs';
import { made } from './make.mjs';

test('a friend sees every wink as long as it was', { skip: noBrowser(), timeout: 60000 }, async () => {
  const { pages, said, close } = await opened(made(), '', { size: [320, 180], tabs: 2, standin: { rate: 30, lost: 0.1, late: 0.1 } }), long = [0.3, 0.4, 0.3, 0.4, 1.2, 0.5, 0.15, 0.3, 0.7];
  try {
    for (const p of pages) {
      await p.waitForSelector('#friends:not(.off)');
      await p.evaluate(() => ((window.held = true), document.querySelector('[data-mode=friends]').click()));
      await p.waitForTimeout(150);
    }
    const runs = (p, turns) => p.evaluate((turns) => new Promise((done) => {
      const { game, frame } = window.lamp, from = performance.now(), ends = turns.reduce((a, b) => a + b, 0) + 3;
      let was = from;
      const tick = setInterval(() => {
        const now = performance.now(), t = (now - from) / 1000 - 1.5;
        let left = t, k = 0;
        while (k < turns.length && left >= turns[k]) left -= turns[k++];
        game.hand = t >= 0 && k < turns.length && k % 2 === 0;
        frame((now - was) / 1000, false);
        was = now;
        if (t > ends - 1.5) (clearInterval(tick), done({ turns: game.turns, saw: game.saw, side: window.lamp.friends.side }));
      }, 16);
    }), turns);
    const [mine, theirs] = await Promise.all([runs(pages[0], long), pages[1].evaluate((s) => new Promise((done) => {
      const { game, frame } = window.lamp, from = performance.now();
      let was = from;
      const tick = setInterval(() => {
        const now = performance.now();
        frame((now - was) / 1000, false);
        was = now;
        if (now - from > s * 1000) (clearInterval(tick), done({ saw: game.saw }));
      }, 16);
    }), long.reduce((a, b) => a + b, 0) + 3.2)]);
    const made = mine.turns.map(([t], i, a) => (i ? t - a[i - 1][0] : 0)).slice(1), saw = theirs.saw.filter(([t]) => t > 1), seen = saw.map(([t], i, a) => (i ? t - a[i - 1][0] : 0)).slice(1);
    assert.equal(seen.length, made.length, `${seen.length} of ${made.length} seen`);
    const worst = Math.max(...made.map((m, i) => Math.abs(m - seen[i])));
    console.log(`out by at most ${(worst * 1000).toFixed(0)} ms`);
    assert.ok(worst < 0.1, `out by ${worst}`);
    assert.deepEqual(said, []);
  } finally {
    await close();
  }
});
