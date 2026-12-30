// The world under the water on the walking page: that its shaders and rules are the game's as they stand, what ten and thirty metres take of each colour, that every program of the page can wear the water and none does where a place has none, swimming down and a breath as long as the game's, a pocket of air, a way that is shut, and that the fish part round whoever comes.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { Body, Solid } from './page/body.js';
import { Diver } from './page/diver.js';
import { grown } from './page/reefgrown.js';
import * as shaders from './page/shaders.js';
import { beneath } from './page/under.js';
import { FishKind$, SailorSums$, Schooling$, Vector3$ } from './page/underrules.js';
import { clear } from './page/undershaders.js';
import { files, rulesWritten, shadersWritten } from './under.mjs';

const here = dirname(fileURLToPath(import.meta.url)), read = (f) => readFileSync(join(here, 'page', f), 'utf8');

test('the shaders of the water are the game\'s as they stand', () => assert.equal(readFileSync(files.shaders, 'utf8'), shadersWritten(), 'run node tools/walk-page/under.mjs'));

test('the rules under the water are the game\'s as they stand', { skip: hasNet() ? false : 'no .NET here' }, () => assert.equal(readFileSync(files.rules, 'utf8'), rulesWritten(), 'run node tools/walk-page/under.mjs'));

test('red is all but gone ten metres down, and at thirty blue leads', () => {
  const [r, g, b] = clear.match(/ClearFalls = vec3\(([^)]*)\)/)[1].split(',').map(Number), left = (deep) => [r, g, b].map((k) => Math.exp(-k * deep)), ten = left(10), thirty = left(30);
  assert.ok(ten[0] < 0.1 && ten[1] > 0.5, `${ten}`);
  assert.ok(thirty[0] < 0.001 && thirty[2] > 1.8 * thirty[1], `${thirty}`);
});

test('every program that has the page\'s haze can wear the water, and is as it was without it', () => {
  let worn = 0;
  for (const [name, s] of Object.entries(shaders)) {
    if (!s?.frag) continue;
    const was = s.frag, twin = beneath(s);
    assert.equal(s.frag, was);
    if (!twin) continue;
    worn++;
    assert.equal(twin.frag.match(/vec3 hazed\(vec3 c, vec3 at\) \{/g).length, 1, name);
    assert.ok(twin.frag.includes('UnderSeen('), name);
    assert.ok(!was.includes('Under'), name);
  }
  assert.ok(worn > 15, `${worn}`);
});

test('a place without water asks for none of it', () => {
  for (const f of ['main.js', 'draw.js', 'gl.js']) assert.ok(!/^import .*(under|reef|div(er|ed))/m.test(read(f)), f);
  assert.match(read('main.js'), /town\.facts\.under \? await Promise\.all\(\[import\('\.\/dived\.js'\)/);
});

function sea({ bed = -12, said = {}, walls = [] } = {}) {
  const town = { facts: { water: 0, cell: 48, names: [], parts: [] }, cells: [], heightAt: () => bed, landAt: () => bed }, solid = new Solid(town), under = { said: { breath: 30, ...said }, level: 0, town, dark: 0, bedAt: () => -bed, heightAt: () => 0 }, body = new Body(solid, 0);
  if (walls.length) {
    const all = new Float32Array(walls.flat()), cell = { lo: [-50, -50, -50], hi: [50, 50, 50] };
    solid.wide.push(cell);
    solid.binned(cell, all);
  }
  body.at = [0, -1.25, 0];
  Object.assign(body, { swims: true, stands: false, home: [0, -1.25, 0] });
  const diver = new Diver(under, body, solid), goes = (seconds, given) => {
    for (let i = 0; i < seconds * 30; i++) diver.step(1 / 30, { ahead: 0, aside: 0, hastes: false, yaw: 0, pitch: 0, up: false, ...given });
  };
  return { diver, goes, under, body };
}
const down = { ahead: 1, pitch: -1.2 };

test('one swims along till one looks down, then goes down as the game says and rises when one lets go', () => {
  const { diver, goes } = sea();
  goes(2, { ahead: 1 });
  assert.equal(diver.dives, false);
  goes(6, down);
  const wanted = SailorSums$.SwimDown((1.2 * 180) / Math.PI, 1, 1.2, 1, 1, false, 0.3, 0.3) * 6;
  assert.ok(Math.abs(diver.deep - wanted) < 0.4, `${diver.deep} for ${wanted}`);
  const was = diver.deep;
  goes(3, {});
  assert.ok(diver.deep < was - 0.6);
});

test('a breath lasts thirty seconds, the dark closes in before its end, and then one is taken up', () => {
  const { diver, goes, under } = sea({ bed: -24 });
  goes(15, down);
  assert.ok(diver.breath > 0.45 && diver.breath < 0.56, `${diver.breath}`);
  assert.equal(under.dark, 0);
  goes(11, down);
  assert.ok(under.dark > 0.2, `${under.dark}`);
  goes(5, down);
  const deepest = diver.deep;
  goes(4, down);
  assert.ok(diver.deep < deepest - 3, 'she is taken up though she swims down');
  goes(12, {});
  assert.ok(diver.breath > 0.9 && under.dark === 0);
});

test('at the page\'s wish a breath has no end', () => {
  const { diver, goes, under } = sea({ bed: -24 });
  diver.endless = true;
  goes(50, down);
  assert.ok(diver.deep > 20 && diver.breath === 1 && under.dark === 0);
});

test('nobody swims into the bed', () => {
  const { diver, goes, body } = sea({ bed: -4 });
  goes(20, down);
  assert.ok(diver.eyeAt[1] > -3.6 && diver.eyeAt[1] < -3.2, `${diver.eyeAt[1]}`);
  assert.ok(Number.isFinite(body.at[1]));
});

const roof = (y, r = 8) => [[-r, y, -r, r, y, -r, r, y, r], [-r, y, -r, r, y, r, -r, y, r]];

test('under a roof one is held, and with no way up comes to again at the last air', () => {
  const { diver, goes } = sea({ walls: roof(-3) });
  Object.assign(diver, { dives: true, deep: 6, eyeAt: [0, -6, 0], last: [30, 0.16, 0] });
  goes(6, { up: true });
  assert.ok(diver.eyeAt[1] < -3.2, `${diver.eyeAt[1]}`);
  goes(36, { up: true });
  assert.ok(Math.abs(diver.eyeAt[0] - 30) < 0.5, `${diver.eyeAt}`);
});

test('in a pocket of air one breathes', () => {
  const { diver, goes } = sea({ said: { airs: [{ at: [0, 0], wide: 2, level: -5, top: -3 }] }, bed: -10 });
  Object.assign(diver, { dives: true, deep: 7, eyeAt: [0, -7, 0], breath: 0.4 });
  goes(8, { up: true });
  assert.ok(Math.abs(diver.eyeAt[1] + 5 - 0.16) < 0.05, `${diver.eyeAt[1]}`);
  assert.ok(diver.breath > 0.95, `${diver.breath}`);
});

test('a school parts round whoever swims into it, and closes again', () => {
  const vec = (x, y, z) => Vector3$.make_Single_Single_Single(x, y, z), kind = FishKind$.Reef, school = Schooling$.make(kind), at = Array.from({ length: 36 }, () => vec(0, 0, 0)), going = at.map(() => vec(0, 0, 0)), middle = vec(0, -3, 0), nearest = (p) => Math.min(...at.map((f) => Math.hypot(f.x - p.x, f.y - p.y, f.z - p.z)));
  school.Place(at, going, middle, vec(1, 0, 0), 0, -8);
  for (let i = 0; i < 200; i++) school.Swim(at, going, middle, 0, -8, [], false, middle, 0.04);
  const before = nearest(middle);
  for (let i = 0; i < 60; i++) school.Swim(at, going, middle, 0, -8, [], true, middle, 0.04);
  const parted = nearest(middle);
  for (let i = 0; i < 500; i++) school.Swim(at, going, middle, 0, -8, [], false, middle, 0.04);
  assert.ok(parted > 1 && parted > before, `${before} then ${parted}`);
  assert.ok(nearest(middle) < parted);
});

test('a thing of the reef is grown by the game\'s own shape, whole, at three finenesses', () => {
  const told = (what) => ({ what, lumps: 0.25, at: [1, -3, 2], size: 0.8, colour: [0.3, 0.2, 0.1], scatter: 12345 });
  for (let what = 0; what < 6; what++) {
    const levels = grown(() => told(what), 0, 1), many = levels.map((l) => l.tris.length / 3);
    assert.ok(many[0] >= 6 && many[1] <= many[0] && many[2] <= many[1], `${what}: ${many}`);
    const p = new Int16Array(levels[0].bytes);
    for (let v = 0; v < p.length; v += 8) assert.ok(Math.abs(p[v] * 0.002 - 1) < 2 && Math.abs(p[v + 2] * 0.002 - 2) < 2, `${what}`);
  }
});
