// Drives the made page as a person does, in a headless browser: it opens with nothing asked for from elsewhere and no error, the keys walk and are stopped by people, the switch changes the way at once with the same talk going on, and a held key raises one's hand and is answered. Left out where the page is not made.
import assert from 'node:assert/strict';
import { existsSync, readdirSync, statSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = !existsSync(join(out, 'index.html')) && 'the page is not made';

test('the page is under 15 MB', { skip }, () => {
  const bytes = readdirSync(out, { recursive: true }).map((f) => statSync(join(out, f))).filter((s) => s.isFile()).reduce((n, s) => n + s.size, 0);
  assert.ok(bytes < 15e6, `${bytes}`);
});

test('somebody plays with it', { skip, timeout: 110000 }, async () => {
  const { page, said, close } = await opened(out, [640, 360]), now = () => page.evaluate(() => {
    const { state, made } = window.ways, r = made.round;
    return { way: state.way, at: [...made.body.at], now: r.now, talk: r.circles.map((c) => c.talk * 10 + c.at), mine: r.mine?.who.name ?? null, me: r.lines.filter((l) => l.to === 'me').map((l) => l.text), hand: made.own.hand, near: Math.min(...r.people.map((p) => Math.hypot(p.head[0] - state.me.eye[0], p.head[2] - state.me.eye[2]))) };
  });
  await page.evaluate(() => {
    const { made, state } = window.ways, p = made.round.by.Sano;
    made.body.set(1286.6, null, 870.6);
    Object.assign(state, { stops: false, high: made.body.at[1], share: 0.3, yaw: Math.atan2(p.stands[0] - 1286.6, p.stands[2] - 870.6), pitch: -0.2 });
  });
  await page.waitForTimeout(1500);
  const first = await now();
  for (const [key, way] of [['2', 1], ['3', 2], ['4', 3], ['1', 0], ['4', 3]]) {
    await page.keyboard.press(key);
    assert.equal((await now()).way, way);
    assert.equal(await page.getAttribute(`[data-way="${way}"]`, 'aria-checked'), 'true');
  }
  await page.click('[data-way="1"]');
  assert.equal((await now()).way, 1);
  const after = await now();
  assert.ok(after.now >= first.now && after.talk.every((t, i) => t >= first.talk[i]), 'the talk goes on');
  await page.keyboard.down('f');
  await page.waitForFunction(() => window.ways.made.round.lines.some((l) => l.to === 'me'), null, { timeout: 40000 });
  const raised = await now();
  await page.keyboard.up('f');
  assert.equal(raised.mine, 'Sano');
  assert.ok(raised.hand > 0.8);
  await page.keyboard.down('w');
  await page.waitForTimeout(6000);
  await page.keyboard.up('w');
  const walked = await now();
  assert.ok(Math.hypot(walked.at[0] - raised.at[0], walked.at[2] - raised.at[2]) > 0.3, 'one walks');
  assert.ok(walked.near > 0.3, `nobody is walked through: ${walked.near}`);
  await page.click('#night');
  await page.waitForFunction(() => window.ways.state.night > 0.99, null, { timeout: 40000 });
  assert.deepEqual(said, []);
  await close();
});
