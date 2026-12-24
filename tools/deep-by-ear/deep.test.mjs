// Holds the deep by ear: the page hears by the game's own sums, it grows quiet on the way down, nothing under water is louder than the sea above, the bell opens at once, one hum comes before anybody is seen, every sound asked for is there, and every recording has a licence that lets it be used. What needs .NET or the deep's made page is left out, and said so, where there is none.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Deep } from '../deep-page/page/deep.js';
import { hasNet } from '../walk-code/make.mjs';
import { FirstDeep, Hummers, placed } from './page/heard.js';
import { DeepHearing$ as H } from './page/hearing.js';
import { Sink } from './page/sink.js';
import { kept, turned } from './rules.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../..'), read = (f) => JSON.parse(readFileSync(f, 'utf8')), { clips, parts } = read(join(here, 'page/clips.json')), score = read(join(here, 'score.json')), numbers = read(join(root, 'docs/research/sound/deep-by-ear.json'));
const town = join(here, '../deep-page/out'), made = existsSync(join(town, 'deep.json')) ? {} : { skip: 'the deep is not made (tools/deep-page/make.mjs)' }, leg = (name) => numbers.find((l) => l.leg === name), longs = (c) => clips[c].takes[0][1];
let place;
const deep = () => (place ??= new Deep(new Uint8Array(gunzipSync(Buffer.from(Array.from({ length: read(join(town, 'deep.json')).parts }, (_, i) => read(join(town, `deep/${i}.json`))).join(''), 'base64')))));

test("the page's hearing is the game's", hasNet() ? {} : { skip: 'no .NET' }, () => assert.equal(readFileSync(kept, 'utf8'), turned()));

test('every sound the score and the town ask for is there, and small enough to send', () => {
  const asked = [...score.legs.flatMap((l) => [...(l.hums ?? []), ...(l.strokes ?? [])]), ...Hummers].map((s) => s.clip);
  for (const c of [...asked, 'body', 'swell', 'laps', 'rush', 'runs', 'rain', 'crackle', 'pool', 'grotto', 'bell-upper', 'bell-lower', 'heart', 'bubbles', 'crunch', 'drop', 'plop', 'opens', 'shuts', 'gasp']) assert.ok(clips[c], c);
  for (let i = 0; i < parts; i++) assert.ok(statSync(join(here, `page/clips-${i}.json`)).size < 940000);
});

test('every recording is free for any use, and comes from archive.org', () => {
  const { recordings, clips: cut } = read(join(root, 'docs/research/sound/deep.json'));
  for (const [n, r] of Object.entries(recordings)) assert.ok(['CC0 1.0', 'Public Domain Mark 1.0'].includes(r.licence) && r.item && r.by, n);
  for (const c of Object.values(cut)) for (const [n] of c.from) assert.ok(recordings[n], n);
});

test('as made and measured: it grows quiet on the way down and is never louder than the sea above', () => {
  const sea = Math.min(leg('on the boat').heard, leg('the air').heard), order = ['over the reef', 'over the edge', 'the wall'].map((n) => leg(n).heard);
  assert.ok(order[0] > order[1] + 3 && order[1] > order[2] + 6, order.join(' '));
  for (const l of numbers) if (!['on the boat', 'the air'].includes(l.leg)) assert.ok(l.heard < sea - 2, `${l.leg}: ${l.heard}, the sea ${sea}`);
  for (const l of numbers) assert.ok(l.peak < -0.3, `${l.leg} peaks at ${l.peak}`);
  assert.ok(leg('the bell of air').alike < leg('the wall').alike - 0.15 && leg('the wall').alike > 0.95, 'wide in air, narrow under water');
  assert.ok(leg('the lamps are fed').loudest > leg('the deep street').quietest + 12);
});

test('the legs glide and a hum that began earlier goes on where it is', () => {
  const s = new Sink(score);
  s.longs = Object.fromEntries(Object.keys(clips).filter((c) => clips[c].takes).map((c) => [c, longs(c)]));
  for (let t = 0.1; t < s.long; t += 0.1) if (!s.place(t).dry && !s.place(t - 0.1).dry) assert.ok(Math.abs(s.place(t).depth - s.place(t - 0.1).depth) < 0.25, `a jump at ${t}`);
  const l = s.legs.find((o) => o.name === 'the lamps are fed'), a = s.place(l.begins + 10).hums[0];
  assert.ok(Math.abs(a.gone - (10 - l.hums[0].at)) < 1e-6);
});

test('in the town: one hum before anybody is seen, then the rest', made, () => {
  const kept = {}, wall = [30, -FirstDeep - 2, deep().facts.edge[134] + 9], at = (time, o = {}) => placed(deep(), longs, kept, { eye: wall, time, ...o });
  assert.equal(placed(deep(), longs, {}, { eye: [30, -6, -10], time: 500 }).hums.length, 0, 'nobody hums while one is on the top');
  at(10);
  assert.deepEqual(at(13).hums.map((h) => h.clip), ['hum-alone']);
  assert.ok(at(13).hums[0].metres > 10);
  let heard = 0;
  for (let t = 30; t < 330; t++) heard += at(t).hums.filter((h) => H.Hum(h.metres, h.reach) > 0.12).length > 0;
  assert.ok(heard > 45 && heard < 285, `${heard} of 300 s have a hum in them`);
  assert.deepEqual(at(400, { hour: 18.6 }).hums.map((h) => h.clip), ['hum-town']);
});

test('in the town: every hummer has a house, the bells, the grotto and the current are where they are', made, () => {
  const f = deep().facts, p = (eye, o) => placed(deep(), longs, {}, { eye, time: 0, ...o });
  for (const h of Hummers) assert.ok(f.homes.some((o) => o.who === h.who), h.who);
  assert.equal(p([44, -16, -4.6], { dry: f.bells[0] }).dry, 'upper');
  assert.equal(p([-28, -42.7, 2.3], { dry: f.bells[1] }).dry, 'lower');
  assert.ok(p([8, -30, -37]).grotto > 0.9 && p([8, -44, 12]).grotto === 0);
  const l = deep().solid.lines[1], i = 60 * 3;
  assert.ok(p([...l.at.slice(i, i + 3)]).run > 0.7);
  assert.ok(p([50, -8, -40]).pens.metres < 4);
});
