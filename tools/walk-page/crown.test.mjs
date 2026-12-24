// The crown of the peak walked by the page's own body on what is drawn: over every bridge, up both stairs, along every street, in at every door and up every tower's stair, over in the ferry chair and down in a fall that ends well. Left out where that page is not made (make.mjs --list places-peak-crown.json).
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { Body, Solid } from './page/body.js';
import { chairAt, Crown } from './page/crown.js';
import { opened, unzipped } from './page/town.js';

const here = dirname(fileURLToPath(import.meta.url)), folder = join(here, 'out/peak-crown'), told = join(here, 'build/peak-crown/folk.json'), skip = !existsSync(folder) || !existsSync(told);
const texts = (test_) => readdirSync(folder).filter((f) => test_.test(f)).sort((a, b) => parseInt(a.match(/\d+/)) - parseInt(b.match(/\d+/))).map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8')));
const town = skip ? null : await opened(texts(/^\d+\.json$/));
if (town) town.more(await unzipped(texts(/^later-\d+\.json$/)));
const solid = town && new Solid(town), body = town && new Body(solid, town.facts.water), ways = skip ? [] : JSON.parse(readFileSync(told, 'utf8')).heights;
const lays = () => {
  for (const c of solid.near(body.at[0], body.at[2], 2.5)) if (!c.solid) solid.put(c, town.trodden(c));
};

function goes(line, near = 0.35) {
  Object.assign(body, { at: [line[0][0], line[0][1] + 0.12, line[0][2]], up: 0, stands: true, swims: false });
  lays();
  for (const to of line.slice(1)) {
    let stuck = 0;
    for (let k = 0; k < 6000; k++) {
      const dx = to[0] - body.at[0], dz = to[2] - body.at[2], far = Math.hypot(dx, dz);
      if (far < near && Math.abs(to[1] - body.at[1]) < 0.9) break;
      const was = [...body.at], step = Math.min(0.07, Math.max(far, 0.02));
      lays();
      body.step(0.05, (dx / (far || 1)) * step, (dz / (far || 1)) * step, false);
      stuck = Math.hypot(body.at[0] - was[0], body.at[2] - was[2]) < 0.012 ? stuck + 1 : 0;
      if (stuck > 14 || body.at[1] < Math.min(was[1], to[1]) - 2.5) return `stops at ${body.at.map((v) => v.toFixed(1))} on the way to ${to.map((v) => v.toFixed(1))}`;
    }
    if (Math.abs(to[1] - body.at[1]) > 0.9) return `is ${(body.at[1] - to[1]).toFixed(1)} m off its height at ${body.at.map((v) => v.toFixed(1))}`;
  }
  return null;
}

test('every street, bridge and stair is walked, there and back', { skip }, () => {
  const wrong = ways.flatMap(({ name, line }) => [[name, line], [`${name}, back`, [...line].reverse()]]).map(([n, l]) => [n, goes(l)]).filter(([, w]) => w).map((w) => w.join(' '));
  assert.deepEqual(wrong, []);
});

test('every tower has a stair one can climb to its upper room', { skip }, () => {
  const wrong = JSON.parse(readFileSync(told, 'utf8')).climbs.map(({ name, line }) => [name, goes(line, 0.25)]).filter(([, w]) => w).map((w) => w.join(' '));
  assert.deepEqual(wrong, []);
});

test('the ferry chair goes over and comes back, waits at both ends and never jumps', { skip }, () => {
  const m = town.facts.stirs.find((s) => s.kind === 'chair'), chair = { ...m };
  let was = chairAt(chair, 0), ends = new Set(), most = 0;
  for (let s = 0; s < 400; s += 0.1) {
    const c = chairAt(chair, s);
    if (c.end >= 0) ends.add(c.end);
    most = Math.max(most, Math.hypot(...c.at.map((v, i) => v - was.at[i])));
    was = c;
  }
  assert.deepEqual([...ends].sort(), [0, 1]);
  assert.ok(most < 0.4, `a jump of ${most} m`);
});

test('one steps into the chair, is carried, and steps out on the other side; a fall ends where one began', { skip }, () => {
  const m = town.facts.stirs.find((s) => s.kind === 'chair'), crown = Object.assign(Object.create(Crown.prototype), { chair: m, hung: [], feet: [0, 0, 0], ride: null }), { way } = chairAt(m, 1);
  body.at = [m.from[0] - way[0] * 0.6, m.from[1] + 0.3, m.from[2] - way[1] * 0.6];
  lays();
  body.set(...body.at);
  for (let s = 1; s < 120; s += 0.05) {
    lays();
    if (!crown.rides(0.05, way[0] * 1.4, way[1] * 1.4, body, s, () => {})) body.step(0.05, way[0] * 0.07, way[1] * 0.07, false);
    if (Math.hypot(body.at[0] - m.to[0], body.at[2] - m.to[2]) < 0.6 && !crown.ride) break;
  }
  assert.ok(Math.hypot(body.at[0] - m.to[0], body.at[2] - m.to[2]) < 1.2, `ends at ${body.at}`);
  body.home = [250, 4, 178];
  Object.assign(body, { at: [280, -40, 181], kept: [280, 4, 181], stands: false });
  const told_ = [];
  for (let s = 0; s < 3; s += 0.05) crown.rides(0.05, 0, 0, body, 5, (b) => told_.push(b));
  assert.deepEqual([told_, body.at], [[true, false], body.home]);
});
