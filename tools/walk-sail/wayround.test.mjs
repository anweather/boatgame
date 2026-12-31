// Walks that a sign leads through the home village as it is laid for the page: from behind the huts, where straight on ends in a nook, each comes to where the sign points, with a body that turns as the page's does.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = existsSync(join(out, 'home-village/0.json')) ? false : 'make the page first: node tools/walk-sail/make.mjs';
const Mast = [1322.4, 854.4], Crutch = [1317, 879.4], Dock = [1322.4, 872.6], Seconds = 40, Dt = 1 / 40, Pace = 2.6, Turns = 7;
const Nooks = [[[1270, 847], Mast], [[1285, 853], Dock], [[1291, 877], Crutch], [[1273, 865], Crutch], [[1276, 850], Mast], [[1306, 835], Dock], [[1318, 835], Crutch], [[1290, 847], Dock]];
const flat = (a, b) => Math.hypot(a[0] - b[0], a.at(-1) - b.at(-1)), around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

async function village() {
  const [{ Body, Solid }, { opened }] = await Promise.all(['body', 'town'].map((f) => import(`./out/${f}.js`))), { parts } = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.find((p) => p.key === 'home-village');
  const town = await opened(Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(out, 'home-village', `${i}.json`), 'utf8')))), solid = new Solid(town), firm = (x, z) => {
    for (const c of solid.near(x, z, 2)) if (!c.solid) solid.put(c, town.trodden(c));
  };
  return { firm, bodyAt: ([x, z]) => {
    const body = new Body(solid, town.facts.water);
    firm(x, z);
    body.set(x, undefined, z);
    return body;
  } };
}

function walks({ firm, bodyAt }, from, to, leads) {
  const body = bodyAt(from);
  let yaw = Math.atan2(to[0] - from[0], to[1] - from[1]);
  for (let t = 0; t < Seconds && flat(body.at, to) > 1.6; t += Dt) {
    const by = leads(body, to);
    firm(body.at[0], body.at[2]);
    if (by) yaw += around(Math.atan2(by[0] - body.at[0], by[1] - body.at[2]) - yaw) * (1 - Math.exp(-Dt * Turns));
    const far = by ? Pace * Dt : 0;
    body.step(Dt, Math.sin(yaw) * far, Math.cos(yaw) * far, false);
  }
  return flat(body.at, to);
}

test('from behind the huts a led walk finds the way about them, where straight on does not', { skip }, async () => {
  const { WayRound } = await import('./out/wayround.js'), town = await village();
  let held = 0;
  for (const [from, to] of Nooks) {
    const round = new WayRound(), left = walks(town, from, to, (body, goal) => round.next(body, town.firm, goal, Dt));
    assert.ok(left < 1.7, `from ${from} to ${to}: ${left.toFixed(1)} m short`);
    if (walks(town, from, to, (_, goal) => goal) > 1.7) held++;
  }
  assert.ok(held >= 5, `straight on is held at ${held} of ${Nooks.length}`);
});

test('where nothing stands in the way it is straight on, and nothing is looked for', { skip }, async () => {
  const { WayRound } = await import('./out/wayround.js'), town = await village(), round = new WayRound();
  let looked = false;
  assert.ok(walks(town, [1316, 868], Dock, (body, goal) => {
    const by = round.next(body, town.firm, goal, Dt);
    looked ||= !!round.search || !!round.path;
    return by;
  }) < 1.7);
  assert.equal(looked, false);
});
