// The long path inside the Evening Door, from the camp's side up the ring and out over the arch (`climb` in places.json), walked by the page's own body against what is drawn: every stretch in reach at a walk, never swimming, and high over the sea at its end, with the arch still open under it.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { bodyIn, townOf } from './route.mjs';

const place = JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places.find((p) => p.climb), town = place && (await townOf(place.key)), skip = town ? false : 'the page is not made';

test('the long path is walked from its foot to the high place over the arch', { skip }, () => {
  const body = bodyIn(town), [first, ...rest] = place.climb;
  body.at = [first[0], town.heightAt(...first), first[1]];
  Object.assign(body, { stands: true, swims: false });
  let long = 0;
  for (const [x, z] of rest) {
    const far = Math.hypot(x - body.at[0], z - body.at[2]);
    long += far;
    for (let i = 0; Math.hypot(x - body.at[0], z - body.at[2]) > 1; i++) {
      assert.ok(i < far * 40 + 60, `held up at ${body.at.map((v) => v.toFixed(1))} on the way to ${x}, ${z}`);
      const dx = x - body.at[0], dz = z - body.at[2], k = 1.4 / 30 / Math.hypot(dx, dz);
      body.ready();
      body.step(1 / 30, dx * k, dz * k, false);
      assert.ok(!body.swims);
    }
  }
  assert.ok(long > 900 && body.at[1] > 150, `${long.toFixed(0)} m, ${body.at[1].toFixed(0)} m up`);
});

test('nothing stands in the arch: from the beach one sees through it to the sea', { skip }, () => {
  for (let x = 250; x <= 400; x += 5) for (const z of [610, 630, 650]) assert.ok(town.heightAt(x, z) < town.facts.water - 1, `ground in the arch at ${x}, ${z}`);
});
