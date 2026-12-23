// Proves the page's sums with no ears, in a real browser: node --test ears.test.mjs. What each ear gets is rendered into a buffer (OfflineAudioContext) for bearings all round and its lag, loudness and high notes held to the lecture's numbers (docs/research/videos/notes/sound-2026-12-23-mit-how-ears-place-a-sound.md); the goes and the words of the end in plain node. EARS_NUMBERS=<file> writes the numbers.
import assert from 'node:assert/strict';
import { writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import path from 'node:path';
import { after, before, test } from 'node:test';
import { fileURLToPath, pathToFileURL } from 'node:url';
import './page/night.js';

const { chromium } = createRequire(import.meta.url)('playwright');
const { plan, said, sums, told, Goes } = globalThis.Night;
const here = path.dirname(fileURLToPath(import.meta.url));
const numbers = {};
let browser, page;
const asked = [];

before(async () => {
  browser = await chromium.launch();
  page = await browser.newPage();
  page.on('request', (r) => asked.push(r.url()));
  await page.goto(pathToFileURL(path.join(here, 'page', 'index.html')).href + '#night=7');
  await page.evaluate(() => {
    const Rate = 48000;
    const noise = (ctx, seconds, channels = 1) => {
      const b = ctx.createBuffer(channels, seconds * Rate, Rate);
      let s = 12345;
      for (let c = 0; c < channels; c++) { const d = b.getChannelData(c); for (let i = 0; i < d.length; i++) { s = (Math.imul(s, 1103515245) + 12345) >>> 0; d[i] = (s / 2147483648 - 1) * 0.3; } }
      if (channels === 2) b.getChannelData(1).set(b.getChannelData(0));
      return b;
    };
    const tone = (ctx, seconds, hz) => { const b = ctx.createBuffer(1, seconds * Rate, Rate), d = b.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = 0.3 * Math.sin((2 * Math.PI * hz * i) / Rate); return b; };
    const decode = async (ctx, text) => { const raw = atob(text); return ctx.decodeAudioData(Uint8Array.from(raw, (c) => c.charCodeAt(0)).buffer); };
    window.render = async (way, deg, { seconds = 0.5, hz = 0, sound = '', apart = 0, louder = 'toward', turn = 0, from = 0, snap = false } = {}) => {
      const ctx = new OfflineAudioContext(2, seconds * Rate, Rate);
      const voice = way === 'wind' ? Ears.windy(ctx, apart, louder) : Ears.heard(ctx, way, sound === 'surf' ? 'surf' : 'bell');
      const buffer = sound === 'twice' ? Ears.twice(ctx, await decode(ctx, Sounds.wind), Sounds.gusts, Sounds.gustsPerSecond) : sound ? await decode(ctx, Sounds[sound]) : hz ? tone(ctx, seconds, hz) : noise(ctx, seconds, way === 'wind' ? 2 : 1);
      const p = Ears.played(ctx, voice, buffer, deg, from, ctx.destination);
      if (turn) for (let t = 0.1; t < seconds - 0.05; t += 1 / 60) ctx.suspend(t).then(() => { (snap ? voice : p).face(deg + turn * (t - 0.1), snap); ctx.resume(); });
      const b = await ctx.startRendering();
      return [b.getChannelData(0), b.getChannelData(1)];
    };
    const part = (x) => x.slice(Rate * 0.2);
    window.loud = (x) => 10 * Math.log10(part(x).reduce((s, v) => s + v * v, 0) / part(x).length + 1e-20);
    window.at = (x, hz) => { let c = 0, s = 0, y = part(x); y = y.slice(0, Math.floor(y.length / 480) * 480); y.forEach((v, i) => { c += v * Math.cos((2 * Math.PI * hz * i) / Rate); s += v * Math.sin((2 * Math.PI * hz * i) / Rate); }); return { db: 20 * Math.log10(Math.hypot(c, s) / y.length + 1e-12), turn: Math.atan2(-s, c) }; };
    window.over = (x, hz) => { const a = 1 - Math.exp((-2 * Math.PI * hz) / Rate), all = loud(x); let y = Float32Array.from(x); for (let k = 0; k < 8; k++) { let low = 0; y = y.map((v) => v - (low += (v - low) * a)); } return loud(y) - all; };
    window.high = (x, over = 4000) => { const a = 1 - Math.exp((-2 * Math.PI * over) / Rate); let y = 0, z = 0, h = 0, all = 0; for (const v of part(x)) { y += (v - y) * a; const u = v - y; z += (u - z) * a; h += (u - z) ** 2; all += v * v; } return h / all; };
  });
});
after(async () => {
  await browser?.close();
  if (process.env.EARS_NUMBERS) writeFileSync(process.env.EARS_NUMBERS, JSON.stringify(numbers, null, 1) + '\n');
});

const Round = Array.from({ length: 24 }, (_, i) => i * 15 - 180);
const lagAndShade = (way, deg, hz) => page.evaluate(async ([way, deg, hz]) => {
  const [l, r] = await render(way, deg, { hz }), a = at(l, hz), b = at(r, hz);
  let turn = b.turn - a.turn;
  turn = ((turn + 3 * Math.PI) % (2 * Math.PI)) - Math.PI;
  return { lag: (turn / (2 * Math.PI * hz)) * 1000, shade: b.db - a.db };
}, [way, deg, hz]);

test('made ears: the far ear is late by the lecture\'s lag, none ahead or astern, the same way all round', async () => {
  const lags = {};
  for (const deg of Round) lags[deg] = (await lagAndShade('made', deg, 500)).lag;
  numbers.madeLagMs = lags;
  assert.ok(Math.abs(lags[0]) < 0.002 && Math.abs(lags[-180]) < 0.002);
  assert.ok(lags[90] > 0.6 && lags[90] < 0.7, `at the side ${lags[90]} ms`);
  for (const deg of Round) {
    const s = Math.abs(Math.sin((deg * Math.PI) / 180)), ball = Math.sign(Math.sin((deg * Math.PI) / 180)) * (0.0875 / 343) * 1000 * (Math.asin(s) + s);
    assert.ok(Math.abs(lags[deg] - ball) < 0.04, `${deg}: ${lags[deg]} against the ball's ${ball}`);
  }
});

test('made ears: the shade at the side is nothing at 200 Hz, 6 to 8 dB at 1,000 and 20 at 6,000', async () => {
  const shade = {};
  for (const hz of [200, 1000, 6000]) for (const deg of [90, -90]) shade[`${hz} Hz at ${deg}`] = (await lagAndShade('made', deg, hz)).shade;
  numbers.madeShadeDb = shade;
  for (const side of [1, -1]) {
    assert.ok(Math.abs(shade[`200 Hz at ${90 * side}`]) < 0.5);
    assert.ok(side * shade[`1000 Hz at ${90 * side}`] > 6 && side * shade[`1000 Hz at ${90 * side}`] < 8);
    assert.ok(Math.abs(side * shade[`6000 Hz at ${90 * side}`] - 20) < 1);
  }
});

test('as the game is now: ahead and astern are the very same sound, and 7 degrees is the first decibel', async () => {
  const most = {};
  for (const sound of ['surf', 'bell', 'brightBell']) for (const deg of [0, 20, 45, 80, -35]) {
    most[`${sound} at ${deg}`] = await page.evaluate(async ([sound, deg]) => {
      const a = await render('now', deg, { sound }), b = await render('now', 180 - deg, { sound });
      return Math.max(...[0, 1].map((e) => a[e].reduce((m, v, i) => Math.max(m, Math.abs(v - b[e][i])), 0)));
    }, [sound, deg]);
  }
  numbers.nowAheadAgainstAstern = most;
  for (const [k, v] of Object.entries(most)) assert.ok(v < 1e-5, `${k}: ${v}`);
  const seven = (await lagAndShade('now', 7, 500)).shade;
  numbers.nowDbAtSevenDegrees = seven;
  assert.ok(seven > 0.9 && seven < 1.3);
});

test('made and measured ears: ahead and astern differ, astern the duller with made ears', async () => {
  const highs = {};
  for (const way of ['made', 'measured']) for (const sound of ['surf', 'bell', 'brightBell'])
    highs[`${way} ${sound}`] = await page.evaluate(async ([way, sound]) => {
      const [a, b] = [await render(way, 0, { sound, from: sound === 'surf' ? 2 : 0, seconds: 1.5 }), await render(way, 180, { sound, from: sound === 'surf' ? 2 : 0, seconds: 1.5 })];
      return { aheadHighShare: high(a[0]), asternHighShare: high(b[0]), asternDb: loud(b[0]) - loud(a[0]) };
    }, [way, sound]);
  numbers.highNotes = highs;
  for (const s of ['surf', 'brightBell']) assert.ok(highs[`made ${s}`].asternHighShare < 0.4 * highs[`made ${s}`].aheadHighShare, JSON.stringify(highs));
  assert.ok(highs['measured surf'].asternHighShare < highs['measured surf'].aheadHighShare);
});

test('the three ways are as loud as each other within a decibel and a half', async () => {
  const louds = await page.evaluate(async () => {
    const all = {};
    for (const sound of ['surf', 'bell']) for (const way of Night.Ways) {
      let sum = 0;
      for (let deg = 0; deg < 360; deg += 45) { const [l, r] = await render(way, deg, { sound, from: sound === 'surf' ? 2 : 0, seconds: 1 }); sum += 10 ** (loud(l) / 10) + 10 ** (loud(r) / 10); }
      all[`${sound} ${way}`] = 10 * Math.log10(sum / 8);
    }
    return all;
  });
  numbers.loudDb = louds;
  for (const sound of ['surf', 'bell']) for (const way of ['made', 'measured']) assert.ok(Math.abs(louds[`${sound} ${way}`] - louds[`${sound} now`]) < 1.5, JSON.stringify(louds));
});

test('the wind: alike in both ears faced or astern, furthest apart on the beam, either way round, softer and duller astern', async () => {
  const winds = {};
  for (const apart of [3, 6, 9]) for (const louder of ['toward', 'away']) {
    const by = await page.evaluate(async ([apart, louder]) => {
      const all = {};
      for (const deg of [0, 45, 90, 180, -90]) { const [l, r] = await render('wind', deg, { apart, louder, sound: 'twice', seconds: 1.5 }); all[deg] = { right: loud(r) - loud(l), high: high(l, 1500), loud: loud(l) }; }
      return all;
    }, [apart, louder]);
    winds[`${apart} dB ${louder}`] = Object.fromEntries(Object.entries(by).map(([k, v]) => [k, v.right]));
    const way = louder === 'toward' ? 1 : -1;
    assert.ok(Math.abs(by[0].right - by[180].right) < 0.1 && Math.abs(by[0].right) < 0.6);
    for (const deg of [45, 90, -90]) by[deg].right -= by[0].right;
    assert.ok(Math.abs(by[90].right - way * apart) < 0.1 && Math.abs(by[-90].right + way * apart) < 0.1);
    assert.ok(Math.abs(by[45].right - way * apart * Math.SQRT1_2) < 0.1);
    assert.ok(by[180].high < 0.8 * by[0].high && by[180].loud < by[0].loud - 2);
  }
  numbers.windRightOverLeftDb = winds;
});

test('the two ears\' winds are different noise, and one gust', async () => {
  const w = await page.evaluate(async () => {
    const [l, r] = await render('wind', 0, { apart: 3, sound: 'twice', seconds: 41 });
    let lr = 0, ll = 0, rr = 0;
    for (let i = 0; i < l.length; i++) { lr += l[i] * r[i]; ll += l[i] ** 2; rr += r[i] ** 2; }
    const second = (x, k) => 10 * Math.log10(x.slice(k * 48000, (k + 1) * 48000).reduce((s, v) => s + v * v, 0) / 48000);
    const by = Array.from({ length: 39 }, (_, k) => [second(l, k + 1), second(r, k + 1)]);
    return { alike: lr / Math.sqrt(ll * rr), apart: Math.sqrt(by.reduce((s, [a, b]) => s + (a - b) ** 2, 0) / by.length), swing: Math.max(...by.map((b) => b[0])) - Math.min(...by.map((b) => b[0])) };
  });
  numbers.windTwice = w;
  assert.ok(Math.abs(w.alike) < 0.1, `alike ${w.alike}`);
  assert.ok(w.apart < 1, `a second's loudness ${w.apart} dB apart`);
  assert.ok(w.swing > 4, `gusts ${w.swing} dB`);
});

test('turning at 400 degrees a second puts no zip in the sound, and the measure hears one where there is one', async () => {
  const zip = (way, turn, snap) => page.evaluate(async ([way, turn, snap]) => {
    const [l, r] = await render(way, -170, { hz: 440, turn, snap, seconds: 0.9 });
    return Math.max(over(l, 3000), over(r, 3000));
  }, [way, turn, snap]);
  const zips = {};
  for (const way of globalThis.Night.Ways) zips[way] = { still: await zip(way, 0, false), turning: await zip(way, 400, false), inJumps: await zip(way, 400, true) };
  numbers.over3000HzDb = zips;
  for (const way of ['now', 'made']) assert.ok(zips[way].turning < -60 && zips[way].inJumps > zips[way].turning + 6, JSON.stringify(zips));
  assert.ok(zips.measured.turning < -45, JSON.stringify(zips));
});

test('the same night is the same thirty goes, each kind heard as often as ten allows, five reefs of ten astern', () => {
  const seen = new Set();
  for (let n = 1; n <= 200; n++) {
    const p = plan(n);
    assert.deepEqual(plan(n), p);
    seen.add(JSON.stringify(p.rounds));
    assert.deepEqual(p.rounds.map((r) => r.length), [Goes, Goes, Goes]);
    for (const [r, key] of [[0, 'apart'], [1, 'way'], [2, 'way']]) {
      const count = {};
      for (const g of p.rounds[r]) count[g[key]] = (count[g[key]] || 0) + 1;
      assert.deepEqual(Object.values(count).sort(), [3, 3, 4]);
    }
    assert.equal(p.rounds[1].filter((g) => g.astern).length, 5);
    for (const g of p.rounds[1]) assert.equal(Math.abs(g.from) > 90, g.astern);
    for (const g of [...p.rounds[0], ...p.rounds[2]]) assert.ok(Math.abs(g.from) >= 30 && Math.abs(g.from) <= 180);
  }
  assert.equal(seen.size, 200);
});

test('the end says what the ears did', () => {
  const p = plan(7);
  const answers = p.rounds.flat().map((g, i) => (g.kind === 'reef' ? { ...g, right: g.way !== 'now', seconds: 2 } : { ...g, off: g.kind === 'wind' ? i + 5 : g.way === 'now' ? 170 : 4, seconds: 3 }));
  assert.equal(sums(answers).windNine, 13);
  const lines = said(answers, { ...p, outside: 'made' });
  assert.equal(lines[0], 'You found the wind within 13 degrees, nine times in ten.');
  assert.equal(lines[1], '3 decibels between your ears was enough to steer by.');
  assert.match(lines[2], /the reef fooled you [34] in [34] as the game is now, 0 in [34] with ears made from numbers/);
  assert.match(told(answers, p, 'keys'), /^by-ear 1 night 7 keys \| wind louder away dB 3:/);
});

test('nothing is fetched but the page\'s own files', () => {
  assert.ok(asked.length >= 5);
  for (const url of asked) assert.ok(url.startsWith('file:') || url.startsWith('data:') || url.startsWith('blob:'), url);
});
