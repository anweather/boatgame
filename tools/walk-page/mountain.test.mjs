// The one mountain's seams walked by the page's own body on what is drawn: the ladder way from the hanging side up to the crown's sill and back down, a floor on both sides of each seam at the same height, the hoist up and down with whoever is in it, and the page small enough to be served. Left out where those places are not made (make.mjs).
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { Body, Solid } from './page/body.js';
import { bankAt, Hoist, Lifts, seaBy, Ways, Zero } from './page/mountain.js';
import { opened, unzipped } from './page/town.js';

const here = dirname(fileURLToPath(import.meta.url)), Keys = ['the-way-up', 'peak-hanging', 'peak-crown'], skip = !Keys.every((k) => existsSync(join(here, 'out', k, '0.json')));

async function piece(key) {
  const folder = join(here, 'out', key), texts = (which) => readdirSync(folder).filter((f) => which.test(f)).sort((a, b) => parseInt(a.match(/\d+/)) - parseInt(b.match(/\d+/))).map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8'))), town = await opened(texts(/^\d+\.json$/));
  town.more(await unzipped(texts(/^later-\d+\.json$/)));
  const solid = new Solid(town);
  return { key, town, solid, body: new Body(solid, town.facts.water) };
}
const [way, hanging, crown] = skip ? [] : await Promise.all(Keys.map(piece));
const lays = ({ town, solid }, [x, , z]) => {
  for (const c of solid.near(x, z, 2.5)) if (!c.solid) solid.put(c, town.trodden(c));
};

function goes(p, line, near = 0.35) {
  const { body } = p;
  Object.assign(body, { at: [line[0][0], line[0][1] + 0.12, line[0][2]], up: 0, stands: true, swims: false });
  for (const to of line.slice(1)) {
    let stuck = 0;
    for (let k = 0; k < 9000; k++) {
      const dx = to[0] - body.at[0], dz = to[2] - body.at[2], far = Math.hypot(dx, dz);
      if (far < near && Math.abs(to[1] - body.at[1]) < 0.9) break;
      const was = [...body.at], step = Math.min(0.07, Math.max(far, 0.02));
      lays(p, body.at);
      body.step(0.05, (dx / (far || 1)) * step, (dz / (far || 1)) * step, false);
      stuck = Math.hypot(body.at[0] - was[0], body.at[2] - was[2]) < 0.012 ? stuck + 1 : 0;
      if (stuck > 14 || body.at[1] < Math.min(was[1], to[1]) - 2.5) return `stops at ${body.at.map((v) => v.toFixed(1))} on the way to ${to.map((v) => v.toFixed(1))}`;
    }
    if (Math.abs(to[1] - body.at[1]) > 0.9) return `is ${(body.at[1] - to[1]).toFixed(1)} m off its height at ${body.at.map((v) => v.toFixed(1))}`;
  }
  return null;
}
const ladder = () => hanging.town.facts.peak.ways.filter((w) => w.name === 'the ladder way').flatMap((w) => w.line);

test('the ladder way is walked up to the sill and down again', { skip }, () => {
  assert.equal(goes(hanging, ladder()), null);
  assert.equal(goes(hanging, ladder().reverse()), null);
});

test('where the crown takes over there is a floor on both sides at one height', { skip }, () => {
  const off = Zero['peak-crown'].map((v, i) => v - Zero['peak-hanging'][i]), top = ladder().at(-1);
  for (const z of [122.2, 123, 123.8]) {
    const a = [top[0], top[1], z], b = a.map((v, i) => v - off[i]);
    lays(hanging, a);
    lays(crown, b);
    const [low, high] = [hanging.body.floor(a[0], a[2], a[1] + 0.6), crown.body.floor(b[0], b[2], b[1] + 0.6) + off[1]];
    assert.ok(Math.abs(low - high) < 0.45, `at ${z} the floors stand at ${low.toFixed(2)} and ${high.toFixed(2)}`);
  }
  assert.equal(goes(crown, [[250, 4, 176.4], [250, 4, 190]]), null);
});

test('the hoist takes whoever stands in it up and down, and sets them down on a floor', { skip }, () => {
  const said = hanging.town.facts.peak, hoist = new Hoist(said), body = { at: [said.basketAt[0], said.basketAt[1] - Lifts, said.basketAt[2]] };
  for (const [up, push] of [[true, 1], [false, -1]]) {
    assert.ok(hoist.takes(body.at));
    let off = null, seconds = 0;
    for (; !off && seconds < 90; seconds += 0.05) off = hoist.step(0.05, body, [0, seconds > 6 ? push * 1.4 : 0]);
    assert.equal(off?.high, up);
    assert.ok(seconds > 30 && seconds < 60, `${seconds} s`);
    const p = up ? hanging : way, from = up ? [0, 0, 0] : Zero['peak-hanging'], at = [said.basketAt[0] + from[0], said.basketAt[1] + from[1] - (up ? 0 : Lifts), said.basketAt[2] + from[2] + (up ? 1.9 : -1.9)];
    lays(p, at);
    assert.ok(Math.abs(p.body.floor(at[0], at[2], at[1] + 1) - at[1]) < 0.6, `a floor ${up ? 'above' : 'below'}: ${p.body.floor(at[0], at[2], at[1] + 1)} for ${at[1]}`);
  }
});

test('from where the way up ends one walks to the hoist', { skip }, () => {
  const all = way.town.facts.peak.way, end = [all.at(-3), all.at(-2), all.at(-1)], [x, y, z] = way ? hanging.town.facts.peak.basketAt.map((v, i) => v + Zero['peak-hanging'][i]) : [];
  assert.equal(goes(way, [end, [x, y - Lifts, z - 2]]), null);
});

test('the sea closes over the eyes at the harbour alone, never in the basket under the town', () => {
  assert.equal(seaBy({ peak: { said: { way: [0, 0, 0] } } }), true);
  assert.equal(seaBy({ peak: { said: {} } }), false);
  assert.equal(seaBy({ peak: null, crown: {} }), false);
  assert.equal(seaBy({ peak: null, crown: null }), true);
});

test('whoever steps into the crack where the bridge to the bench begins is hauled out', { skip }, () => {
  const { body } = hanging, ways = new Ways(hanging.town.facts.peak.ways);
  Object.assign(body, { at: [63.1, 27.1, 73.8], up: 0, stands: true, swims: false });
  lays(hanging, body.at);
  body.step(0.05, 0, 0, false);
  ways.stranded(0.05, body);
  Object.assign(body, { at: [62.37, 25.76, 73.47], stands: true });
  let hauled = null;
  for (let s = 0; s < 2 && !hauled; s += 0.05) hauled = ways.stranded(0.05, body);
  assert.ok(hauled && hauled[1] > 26.5, `${hauled}`);
});

test('the hoist goes up through grey and comes out under the town; who stands off it is in clear air', () => {
  const grey = (up, off = 0) => bankAt(up, off).grey;
  assert.deepEqual([grey(0), grey(120), grey(40, 6)], [0, 0, 0]);
  assert.ok(grey(20) === 1 && grey(60) === 1);
  for (let up = 0; up < 120; up += 0.2) assert.ok(Math.abs(grey(up + 0.2) - grey(up)) < 0.04, `a step at ${up}`);
  assert.ok(bankAt(80, 0).gold > bankAt(55, 0).gold);
});

test('nobody who walks a bridge that hangs in the middle is hauled back', { skip }, () => {
  const { body } = hanging, { ways } = hanging.town.facts.peak, hauled = [];
  for (const { name, line } of ways.filter((w) => /bridge/.test(w.name))) for (const way of [line, [...line].reverse()]) {
    const own = new Ways(ways);
    Object.assign(body, { at: [way[0][0], way[0][1] + 0.12, way[0][2]], up: 0, stands: true, swims: false });
    for (const to of way.slice(1)) for (let k = 0; k < 900; k++) {
      const dx = to[0] - body.at[0], dz = to[2] - body.at[2], far = Math.hypot(dx, dz);
      if (far < 0.35) break;
      lays(hanging, body.at);
      body.step(0.05, (dx / far) * 0.07, (dz / far) * 0.07, false);
      if (own.stranded(0.05, body)) {
        hauled.push(`${name} at ${body.at.map((v) => v.toFixed(1))}`);
        break;
      }
    }
  }
  assert.deepEqual(hauled, []);
});
