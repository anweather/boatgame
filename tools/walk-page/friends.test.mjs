// Friends in the page's towns (page/friends.js): nothing that arrives is believed unless it is whole, finite and inside the town; a friend seldom heard and often lost still walks without a jerk and with feet that hold the ground; and two tabs with the stand-in room see each other, wave, share the hour, and part. The last needs the made page and a browser; the made page itself must hold no stand-in.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { believed, Friend, Motion } from './page/friends.js';
import { Folk } from './page/people.js';

const here = dirname(fileURLToPath(import.meta.url)), made = join(here, 'out'), within = { lo: [0, -5, 0], hi: [200, 100, 200] };
const good = { at: [10, 2, 10], yaw: 1, pitch: 0, s: 4, doing: 'walk', who: 3, waves: 2, high: 0.42, hour: [0.5, 3] };
const folk = await Folk.opened(readdirSync(join(here, 'people')).filter((f) => f.endsWith('.json')).sort().map((f) => JSON.parse(readFileSync(join(here, 'people', f), 'utf8'))));

test('what is whole is believed, and nothing else of it is kept', () => {
  const b = believed({ ...good, name: '<b>me</b>', more: { deep: 1 } }, within);
  assert.deepEqual(Object.keys(b).sort(), ['at', 'doing', 'evening', 'found', 'high', 'hour', 'pitch', 's', 'sits', 'waves', 'who', 'yaw']);
});

for (const [what, wrong] of Object.entries({
  nothing: null, 'a word': 'walk', 'a place with a word in it': { ...good, at: [1, '2', 3] }, 'a place that is no number': { ...good, at: [1, NaN, 3] }, 'a place out of the town': { ...good, at: [1, 2, 9000] }, 'a place of two': { ...good, at: [1, 2] },
  'an endless turn': { ...good, yaw: Infinity }, 'a doing nobody knows': { ...good, doing: 'constructor' }, 'somebody who is not one of the sixteen': { ...good, who: 16 }, 'half of somebody': { ...good, who: 2.5 }, 'no clock': { ...good, s: undefined },
}))
  test(`${what} is not believed`, () => assert.equal(believed(wrong, within), null));

test('an hour or a wave that is not one is left out and the rest believed', () => {
  assert.equal(believed({ ...good, hour: [7, 1] }, within).hour, null);
  assert.equal(believed({ ...good, waves: -1 }, within).waves, 0);
  assert.equal(believed({ ...good, evening: [1e9, 1] }, within).evening, null);
  assert.deepEqual(believed({ ...good, sits: [8, 4, 1e9] }, within).sits, [0, 1, 0]);
  assert.deepEqual(believed({ ...good, sits: [8, 4, 120] }, within).sits, [8, 4, 120]);
  assert.deepEqual(believed({ ...good, evening: [300.5, 1] }, within).evening, [300.5, 1]);
});

function walks(rate, lost, seconds = 14) {
  const f = new Friend(folk, 0), dt = 1 / 60;
  let seed = 5, next = 0, x = 20, z = 20, v = null, jerk = 0, slid = 0, gone = 0, was = null, far = 0;
  const chance = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
  for (let now = 0; now < seconds; now += dt) {
    const pace = now < 2 || (now > 8 && now < 9.5) ? 0 : now > 11 ? 4 : 1.4, turn = 0.6 * Math.sin(now * 0.7);
    x += Math.sin(turn) * pace * dt;
    z += Math.cos(turn) * pace * dt;
    if (now >= next) {
      next = now + 1 / rate;
      if (chance() >= lost) f.heard({ ...good, at: [x, 2, z], yaw: turn, s: now }, now + chance() * 0.04);
    }
    if (!f.step(now, dt)) continue;
    f.figure.lay(new Float32Array(276), 0);
    const [l, r] = f.figure.feet, low = l[1] < r[1] ? 0 : 1, foot = f.figure.feet[low], holds = foot[1] - 2 < 0.092, speed = was ? Math.hypot(f.at[0] - was.at[0], f.at[2] - was.at[2]) / dt : 0;
    if (now > 1) {
      if (v !== null) jerk = Math.max(jerk, Math.abs(speed - v) / dt);
      if (was && was.low === low && was.holds && holds && speed > 0.3) slid += Math.hypot(foot[0] - was.foot[0], foot[2] - was.foot[2]);
      gone += speed * dt;
      far = Math.max(far, Math.hypot(f.at[0] - x, f.at[2] - z));
    }
    v = speed;
    was = { at: [...f.at], low, foot, holds };
  }
  return { jerk, slid: slid / gone, far, gone };
}

for (const rate of [5, 30])
  test(`heard ${rate} times a second with a quarter lost, a friend neither jerks nor slides`, () => {
    const w = walks(rate, 0.25);
    assert.ok(w.jerk < 45, `the pace changes by ${w.jerk.toFixed(1)} m/s in a second at the worst`);
    assert.ok(w.slid < 0.15, `the feet slide ${(w.slid * 100).toFixed(0)} cm a metre`);
    assert.ok(w.far < 4.2, `it is ${w.far.toFixed(1)} m behind at the worst`);
  });

test('a friend not heard from comes to a stand, and one who is put back is put there at once', () => {
  const m = new Motion();
  for (let i = 0; i < 30; i++) m.push({ ...good, at: [10 + i * 0.05, 2, 10], s: i / 30 }, i / 30);
  let now = 1, at = null;
  for (; now < 4; now += 1 / 60) at = m.step(now, 1 / 60).at;
  assert.ok(Math.abs(at[0] - 11.45) < 0.6, `it stands at ${at[0]}`);
  for (let i = 0; i < 6; i++) m.push({ ...good, at: [60, 2, 60], s: now + i / 30 }, now + i / 30);
  for (let k = 0; k < 90; k++) at = m.step((now += 1 / 60), 1 / 60).at;
  assert.ok(Math.hypot(at[0] - 60, at[2] - 60) < 0.05, `it is at ${at}`);
});

const page = existsSync(join(made, 'home-village')) ? false : 'the page is not made';
test('the made page holds no stand-in', { skip: page }, () => {
  for (const f of readdirSync(made)) if (/\.(js|html)$/.test(f)) assert.ok(!/standin\b|BroadcastChannel/.test(readFileSync(join(made, f), 'utf8')), f);
});

test('two tabs see each other, wave, share the hour and part', { skip: page, timeout: 120000 }, async () => {
  const { opened } = await import('./look.mjs'), { pages, said, close } = await opened(made, 'home-village', { size: [240, 160], standin: { rate: 30 }, tabs: 2 });
  try {
    const [a, b] = pages, others = (p) => p.evaluate(() => [...window.walk.together.friends.values()].map((f) => ({ at: f.at, who: f.who, waves: f.waves, over: f.figure.over, doing: f.said.doing })));
    const until = async (p, f) => {
      await a.bringToFront();
      for (let i = 0; i < 60; i++) {
        const o = await others(p);
        if (f(o)) return o;
        await new Promise((r) => setTimeout(r, 250));
        await (i % 2 || b.isClosed() ? a : b).bringToFront();
      }
      assert.fail(JSON.stringify(await others(p)));
    };
    const [there] = await until(a, (o) => o.length === 1 && o[0].at);
    const self = await b.evaluate(() => ({ at: window.walk.body.at, who: window.walk.state.who }));
    assert.equal(there.who, self.who);
    assert.ok(Math.hypot(there.at[0] - self.at[0], there.at[2] - self.at[2]) < 0.2);
    await b.keyboard.press('KeyF');
    await until(a, (o) => o[0]?.waves === 1);
    await b.evaluate(() => {
      const h = document.getElementById('hour');
      h.value = 0.9;
      h.dispatchEvent(new Event('input'));
    });
    for (let i = 0; i < 40 && (await a.evaluate(() => window.walk.state.want)) !== 0.9; i++) await new Promise((r) => setTimeout(r, 250));
    assert.equal(await a.evaluate(() => window.walk.state.want), 0.9);
    await b.close();
    await until(a, (o) => o.length === 0);
    assert.deepEqual(said, []);
  } finally {
    await close();
  }
});
