// Feet at the landing of the Smoking Mountain, on the town as it is laid for the page: the mole and the quay hold whoever walks to their edge, a jump still goes over it, and the lamps hang in the rooms they light.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = existsSync(join(out, 'cone-landing/0.json')) ? false : 'make the page first: node tools/walk-sail/make.mjs';

async function landing() {
  const [{ Body, Solid }, { opened }, { Mountain, Ports }] = await Promise.all(['body', 'town', 'ports'].map((f) => import(`./out/${f}.js`))), { parts } = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.find((p) => p.key === Mountain), town = await opened(Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(out, Mountain, `${i}.json`), 'utf8')))), solid = new Solid(town), body = new Body(solid, town.facts.water);
  body.minds = Ports[Mountain].minds;
  const walks = (x, z, dx, dz, jumps = false) => {
    for (let a = -8; a <= 8; a += 4) for (let b = -8; b <= 8; b += 4) for (const c of solid.near(x + a, z + b, 3)) if (!c.solid) solid.put(c, town.trodden(c));
    body.set(x, undefined, z);
    body.stands = true;
    for (let i = 0; i < 150; i++) body.step(1 / 30, (dx * 1.6) / 30, (dz * 1.6) / 30, jumps && i === 10);
    return body.at;
  };
  return { town, walks, Port: Ports[Mountain] };
}

test('nobody walks off the mole or the quay, and a jump still goes over the edge', { skip }, async () => {
  const { walks } = await landing();
  for (const z of [263, 270, 285, 290, 296]) for (const way of [-1, 1]) assert.ok(walks(450, z, way, 0)[1] > 1.4, `the mole at ${z}, ${way}: ${walks(450, z, way, 0)}`);
  assert.ok(walks(450, 262, 0, -1)[1] > 1.4, 'its head');
  for (const x of [428, 436, 470]) assert.ok(walks(x, 304, 0, -1)[1] > 1.9, `the quay at ${x}: ${walks(x, 304, 0, -1)}`);
  assert.ok(walks(452, 285, 1, 0, true)[1] < 0.5, 'a jump');
});

test('each glass shop has its five lamps, told once', { skip }, async () => {
  const { town, Port } = await landing(), lit = () => town.facts.rooms.filter((r) => r.small.length >= 5).length, was = lit();
  Port.lights(town);
  Port.lights(town);
  assert.equal(lit(), was + 2);
  for (const r of town.facts.rooms.filter((r) => r.lit)) {
    assert.equal(r.small.length, 5);
    for (const { at } of r.small) assert.ok(Math.hypot(at[0] - r.at[0], at[2] - r.at[2]) < 5 && at[1] < r.at[1] + r.size[1], `${at}`);
  }
});
