// The page's body walks the town in the caps as it was sent, with no browser: from the quay's end up the inn's outside stair to the beds, and over the bridges to the lookout; it never leaves the world, comes out of the water, and is stopped by a wall. Of every other place, the street from where one begins to its middle. Needs the made page (tools/walk-page/make.mjs); without it these are left out.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { bodyIn, townOf, walked, way } from './route.mjs';

const town = await townOf('cap-landing'), skip = town ? false : 'the page is not made (node tools/walk-page/make.mjs)';
const goes = (body, ...places) => {
  let from = [...body.home], far = 0;
  const path = [from];
  for (const to of places) {
    const found = way(body, from, to, { within: 0.9, greed: 1.8, most: 150000 });
    assert.ok(found.path, `no way to ${to}: came to ${found.near}`);
    path.push(...found.path.slice(1));
    far += found.far;
    from = found.path.at(-1);
  }
  const to = places.at(-1), { at, seconds } = walked(body, path);
  assert.ok(Math.hypot(at[0] - to[0], at[2] - to[2]) < 1.2 && Math.abs(at[1] - to[1]) < 1, `walked to ${at}, not ${to}`);
  return { path, far, seconds };
};

test('from the quay up the inn\'s outside stair to the beds', { skip }, () => {
  const body = bodyIn(town), beds = town.facts.rooms.find((r) => Math.hypot(r.at[0] - 284.4, r.at[2] - 141.7) < 1 && r.at[1] > 5);
  const { path } = goes(body, [beds.at[0], beds.at[1] + 0.02, beds.at[2]]);
  const indoors = town.facts.rooms.find((r) => Math.hypot(r.at[0] - 284.4, r.at[2] - 141.7) < 1 && r.at[1] < 5);
  assert.ok(!path.some((p) => Math.hypot(p[0] - indoors.at[0], p[2] - indoors.at[2]) < 1.5 && p[1] < 4), 'the way is the stair outside, not through the room below');
});

test('from the quay up the market cap\'s stair and over the bridges to the lookout', { skip }, () => {
  const { path } = goes(bodyIn(town), [295.2, 5.8, 169.3], [268, 7.3, 197], [261.8, 17.4, 196.5], [283.5, 14.5, 159.7], [323.5, 13.4, 148.3]);
  const bridge = path.filter((p) => p[1] > town.heightAt(p[0], p[2]) + 6);
  assert.ok(bridge.length > 40, `${bridge.length} steps high over the ground`);
});

test('a body falls in the water, swims, and climbs out by the shore', { skip }, () => {
  const body = bodyIn(town);
  for (let i = 0; i < 400 && !body.swims; i++) body.step(1 / 60, 0.03, 0, false);
  assert.ok(body.swims, 'it swims');
  for (let i = 0; i < 3000 && !body.stands; i++) {
    body.ready();
    body.step(1 / 60, 0, 0.0233, false);
  }
  assert.ok(body.stands && body.at[1] > -1.3, 'it stands on the shore');
});

test('wherever it is pushed for five minutes it stays in the world', { skip }, () => {
  const body = bodyIn(town);
  let a = 1, seed = 7;
  for (let i = 0; i < 18000; i++) {
    if (i % 90 === 0) {
      seed = (seed * 16807) % 2147483647;
      a = (seed / 2147483647) * Math.PI * 2;
    }
    body.ready();
    body.step(1 / 60, Math.sin(a) * 0.066, Math.cos(a) * 0.066, i % 200 === 0);
    assert.ok(body.at.every(Number.isFinite) && body.at[1] > -3 && body.at[1] > town.heightAt(body.at[0], body.at[2]) - (body.swims ? 0.45 : 0.05), `it is at ${body.at} at step ${i}`);
  }
});

for (const place of JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places.filter((p) => p.walks)) {
  const other = await townOf(place.key);
  test(`${place.name}: from where one begins along its street`, { skip: other ? false : 'the page is not made' }, () => {
    const body = bodyIn(other);
    let from = [...body.home];
    assert.ok(from[1] > other.facts.water, 'one begins on something');
    for (const [x, z] of place.walks) {
      const found = way(body, from, [x, Math.max(other.heightAt(x, z), other.facts.water) + 0.5, z], { within: 1.5, up: 2.4, greed: 1.7, most: 60000 });
      assert.ok(found.path, `no way to ${x},${z}: came to ${found.near}`);
      from = found.path.at(-1);
    }
  });
}

for (const place of JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places) {
  const other = await townOf(place.key);
  test(`${place.name}: five carved birds, each on something and apart from the rest`, { skip: other ? false : 'the page is not made' }, () => {
    const birds = other.facts.birds, body = bodyIn(other);
    assert.equal(birds.length, 5);
    birds.forEach((b, i) => {
      body.at = [b[0], b[1], b[2]];
      body.ready();
      const under = body.floor(b[0], b[2], b[1] + 0.05);
      assert.ok(b[1] - under < 0.08, `bird ${i} hangs ${(b[1] - under).toFixed(2)} m over what is under it`);
      assert.ok(birds.every((o, k) => k === i || Math.hypot(...[0, 1, 2].map((c) => o[c] - b[c])) > 12), `bird ${i} is beside another`);
    });
  });
}
