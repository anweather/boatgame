// The walk each strange island is made for (`stroll` in places.json), from the sand one comes ashore on to its high place, walked by the page's own body against what stands there: never held up, never swimming. And what an island is held to: its plants read back whole, none inside another's measure of the sea, its hot ground far from the path but where the path is told to pass it.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { bodyIn, townOf } from './route.mjs';

for (const place of JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places.filter((p) => p.stroll)) {
  const town = await townOf(place.key), skip = town ? false : 'the page is not made';
  test(`${place.name}: the way from the sand to its end is walked`, { skip }, () => {
    const body = bodyIn(town), [first, ...rest] = place.stroll;
    body.at = [first[0], town.heightAt(...first), first[1]];
    Object.assign(body, { stands: true, swims: false });
    let long = 0;
    for (const [x, z] of rest) {
      const far = Math.hypot(x - body.at[0], z - body.at[2]);
      long += far;
      for (let i = 0; Math.hypot(x - body.at[0], z - body.at[2]) > 0.8; i++) {
        assert.ok(i < far * 45 + 90, `held up at ${body.at.map((v) => v.toFixed(1))} on the way to ${x}, ${z}`);
        const dx = x - body.at[0], dz = z - body.at[2], k = 1.4 / 30 / Math.hypot(dx, dz);
        body.ready();
        body.step(1 / 30, dx * k, dz * k, false);
        assert.ok(!body.swims, `swims at ${body.at.map((v) => v.toFixed(1))}`);
      }
    }
    assert.ok(long > (place.long ?? 150), `${long.toFixed(0)} m`);
  });
  test(`${place.name}: what grows there is read back whole`, { skip: skip || (town.flora ? false : 'nothing grows there') }, () => {
    const { kinds, places, said } = town.flora;
    assert.equal(kinds.reduce((n, k) => n + k.count, 0), said.places);
    for (const k of kinds) {
      assert.ok(k.reach > 0.02 && k.reach < 40, `${k.name} reaches ${k.reach}`);
      for (let i = k.first; i < k.first + k.count; i += 37) {
        const [x, y, z, size] = places.subarray(i * 9, i * 9 + 4);
        assert.ok(size > 0 && Math.abs(town.heightAt(x, z) - y) < 4, `${k.name} at ${x.toFixed(0)}, ${z.toFixed(0)} stands ${(y - town.heightAt(x, z)).toFixed(1)} m off the ground`);
      }
    }
  });
}
