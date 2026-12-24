// The cities of the game as the ears get them (Resources/TownSound, spots.mjs): each list is the one its plan lays, every clip is there, none is half silent, loops close, nothing rings; at each of the five spots what must be heard is heard and what must not is not, the loudest second and the peak keep their room, a sound is on its side and grows with nearness, never more than twelve play, and no spot holds more than its share of memory; in a cloud nothing far is heard and what is near still is.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { TownHearing$ } from '../../walk-page/page/rules.js';
import { Rate, db, hears, nowOf, read, rms, samplesOf, shapeOf, townOf } from './ears.mjs';
import { spots } from './spots.mjs';

const sounds = join(resolve(dirname(fileURLToPath(import.meta.url)), '../../..'), 'unity/Assets/Resources/TownSound');
const MostHeld = 26, Frame = Math.round(Rate * 0.02);

function silentShare(part) {
  let most = 0;
  const levels = [];
  for (let i = 0; i + Frame <= part.length; i += Frame) levels.push(rms(part, i, i + Frame));
  for (const v of levels) most = Math.max(most, v);
  const sounds = (v) => db(v) > db(most) - 48, first = levels.findIndex(sounds), last = levels.findLastIndex(sounds);
  return 1 - (last - first + 1) / levels.length;
}

function rings(part) {
  const n = Math.min(4096, part.length), from = Math.max(0, Math.min(part.length - n, Math.floor(part.length * 0.45)));
  let whole = 0, best = 0, at = 0;
  for (let i = 0; i < n; i++) whole += part[from + i] ** 2;
  for (let hz = 1000; hz < 9000; hz += Rate / n) {
    const c = 2 * Math.cos((2 * Math.PI * hz) / Rate);
    let a = 0, b = 0;
    for (let i = 0; i < n; i++) [a, b] = [part[from + i] * (0.5 - 0.5 * Math.cos((2 * Math.PI * i) / n)) + c * a - b, a];
    const power = a * a + b * b - c * a * b;
    if (power > best) (best = power), (at = hz);
  }
  return { share: whole > 0 ? best / (whole * n * 0.19) : 0, at };
}

for (const [place, all] of Object.entries(spots)) {
  const list = read(place), heard = new Map(Object.entries(all).map(([name, s]) => [name, hears(list, s, s.seconds ?? 30)]));

  test(`${place}: every clip is there, with its settings, whole and never half silent`, () => {
    for (const [name, c] of Object.entries(list.clips)) {
      assert.ok(existsSync(join(sounds, c.file)) && existsSync(join(sounds, `${c.file}.meta`)), c.file);
      const s = samplesOf(c.file);
      for (const [from, long] of c.takes ?? [c.loop]) {
        assert.ok((from + long) * Rate <= s.length + Rate * 0.06, `${name}: ${from} + ${long} s of ${(s.length / Rate).toFixed(2)}`);
        const share = silentShare(s.subarray(Math.round(from * Rate), Math.round((from + long) * Rate)));
        assert.ok(share < 0.5, `${name} at ${from} s: ${(share * 100).toFixed(0)}% silent`);
      }
      if (!c.loop) continue;
      const [from, long] = c.loop, a = Math.round(from * Rate), b = Math.round((from + long) * Rate), usual = rms(s, a, b);
      assert.ok(Math.abs(s[b] - s[a]) < usual * 4, `${name}: the loop does not close`);
    }
  });

  test(`${place}: nothing rings`, () => {
    for (const [name, c] of Object.entries(list.clips)) {
      if (!c.takes) continue;
      const s = samplesOf(c.file);
      for (const [from, long] of c.takes) {
        const { share, at } = rings(s.subarray(Math.round((from + long * 0.5) * Rate), Math.round((from + long) * Rate)));
        assert.ok(share < 0.5 || rms(s, Math.round((from + long * 0.5) * Rate), Math.round((from + long) * Rate)) < 0.004, `${name} at ${from} s: ${(share * 100).toFixed(0)}% of it at ${at.toFixed(0)} Hz`);
      }
    }
  });

  for (const [name, s] of Object.entries(all)) {
    const h = heard.get(name);
    test(`${place}, ${name}: what must be heard is, its loudest second keeps its room`, () => {
      for (const must of s.hears) assert.ok((h.names.get(must) ?? 0) > 0.02, `${must} is not heard: ${[...h.names.keys()].join(', ')}`);
      for (const not of s.never ?? []) assert.ok((h.names.get(not) ?? 0) < 0.05, `${not} is heard at ${h.names.get(not)}`);
      const [low, high] = s.between ?? [-36, -20];
      assert.ok(h.whole > low && h.whole < high, `${h.whole.toFixed(1)} dB`);
      assert.ok(h.loudest < -13, `its loudest second ${h.loudest.toFixed(1)} dB`);
      assert.ok(h.peak < -1, `its peak ${h.peak.toFixed(1)} dB`);
      assert.ok(h.most <= TownHearing$.Most);
      assert.ok(h.held < MostHeld, `${h.held.toFixed(1)} MB held`);
    });
  }

  test(`${place}: turned about, the ears change over`, () => {
    const [name, s] = Object.entries(all).find(([, s]) => typeof s.ear !== 'function' && Math.abs(hears(list, s, 8).ears[0] - hears(list, s, 8).ears[1]) > 0.5) ?? [];
    assert.ok(name, 'no spot has a side');
    const one = hears(list, s, 8).ears, other = hears(list, { ...s, faces: (s.faces ?? 0) + 180 }, 8).ears;
    assert.ok(Math.abs(one[0] - other[1]) < 0.6 && Math.abs(one[1] - other[0]) < 0.6, `${one} ${other}`);
  });

  test(`${place}: each placed sound grows as one comes nearer`, () => {
    for (const s of list.sounds.filter((s) => s.at && s.far)) {
      let was = 0;
      for (const d of [s.far * 1.01, s.far * 0.7, s.far * 0.3, s.near]) {
        const now = TownHearing$.Fall(s.near, s.far, d, s.steep ?? 1);
        assert.ok(now >= was, `${s.name} at ${d}`);
        was = now;
      }
      assert.equal(TownHearing$.Fall(s.near, s.far, s.far * 1.01, s.steep ?? 1), 0, s.name);
    }
  });
}

test('in the cloud nothing far is heard and what is near still is', () => {
  const list = read('peak-hanging'), town = townOf(list), at = { ...spots['peak-hanging'].market, grey: 1 };
  let near = 0;
  for (let t = 0; t < 60; t += 0.5) for (const v of TownHearing$.Heard(town, shapeOf(), at.ear, nowOf(list, at, 40000 + t, t))) {
    const far = Math.hypot(v.at[0] - at.ear[0], v.at[1] - at.ear[1], v.at[2] - at.ear[2]);
    assert.ok(far < TownHearing$.GreyTo, `${list.sounds[v.sound].name} from ${far.toFixed(0)} m`);
    near = Math.max(near, v.loud);
  }
  assert.ok(near > 0.3);
});
