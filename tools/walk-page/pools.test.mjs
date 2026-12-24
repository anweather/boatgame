// The island of pools as it was sent, walked by the page's own body with no browser: from the beach up the way the game's walker finds, by the pools and not by the wood, wading and climbing over their rims, to the highest pool. Needs the made page; without it the walk is left out.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { bodyIn, townOf } from './route.mjs';

const told = join(dirname(fileURLToPath(import.meta.url)), 'build/pools-told/pools-way.json'), town = existsSync(told) ? await townOf('the-pools') : null, Part = 1 / 30;

test('a body goes from the beach to the highest pool by the pools', { skip: town ? false : 'the page is not made' }, () => {
  const { way } = JSON.parse(readFileSync(told, 'utf8')), body = bodyIn(town), solid = body.ready;
  let waded = 0, seconds = 0;
  body.set(way[0][0], way[0][1] + 0.4, way[0][2]);
  for (const [x, y, z] of way.filter((_, i) => i % 2 === 0)) {
    let left = 12 * 30;
    for (let far; (far = Math.hypot(x - body.at[0], z - body.at[2])) > 0.9; left--) {
      assert.ok(left > 0, `held up at ${body.at.map((v) => v.toFixed(1))} on the way to ${x}, ${z}, after ${(seconds / 60).toFixed(1)} minutes`);
      solid();
      body.water = town.gorge.water(body.at[0], body.at[2]) ?? 0;
      if (body.at[1] < body.water - 0.2) waded += Part;
      body.step(Part, ((x - body.at[0]) / far) * 1.4 * Part, ((z - body.at[2]) / far) * 1.4 * Part, left < 9 * 30 && left % 40 === 0);
      seconds += Part;
    }
    assert.ok(body.at[1] > y - 2, `under the stone at ${body.at.map((v) => v.toFixed(1))}, where the way is ${y} m up`);
  }
  console.log(`pools: up to ${body.at[1].toFixed(0)} m in ${(seconds / 60).toFixed(1)} minutes, ${waded.toFixed(0)} s of them in water`);
  assert.ok(waded > 30);
});
