// The terns on the cay: all sit until somebody comes near; then those near go up and those about them with them; while somebody stands there they stay up and wheel; when nobody is near each comes down to its own nest.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Rises, Settles, stepped, whereOf } from './page/terns.js';
import { townOf } from './route.mjs';

const town = await townOf('the-cay'), skip = town?.facts.terns ? false : 'the page is not made', birds = () => town.facts.terns.birds.map((b) => ({ ...b, at: [...b.at], up: 0, roused: false }));

test('they sit, go up, wheel and settle again', { skip }, () => {
  const all = birds(), one = all[0], far = [one.at[0] + 60, 2, one.at[2] + 60], run = (at, seconds) => {
    for (let t = 0; t < seconds; t += 0.05) stepped(all, [at], 0.05);
  };
  run(far, 5);
  assert.ok(all.every((b) => b.up === 0), 'nobody is near and all sit');
  run([one.at[0] + Rises - 1, 1.6, one.at[2]], 12);
  assert.equal(one.up, 1);
  assert.ok(all.filter((b) => b.up === 1).length > 5, 'those about it go up with it');
  const round = Array.from({ length: 40 }, (_, i) => whereOf(one, 1000 + i * 0.2).at);
  assert.ok(round.every((p) => p[1] > one.at[1] + 2.5) && Math.max(...round.map((p) => p[0])) - Math.min(...round.map((p) => p[0])) > one.wide * 1.5, 'it wheels over its nest');
  for (let i = 1; i < 200; i++) {
    const [a, b] = [whereOf(one, 1000 + i * 0.05), whereOf(one, 1000.05 + i * 0.05)];
    assert.ok(Math.hypot(...a.at.map((v, k) => v - b.at[k])) < 0.6, 'it never jumps');
  }
  run([one.at[0] + 60 + Settles, 1.6, one.at[2]], 8);
  assert.ok(all.every((b) => b.up === 0 && whereOf(b, 5).at === b.at), 'each is on its own nest');
});

test('each sits on the sand', { skip }, () => {
  for (const b of town.facts.terns.birds) assert.ok(Math.abs(b.at[1] - town.heightAt(b.at[0], b.at[2])) < 0.12, `${b.at} is ${(b.at[1] - town.heightAt(b.at[0], b.at[2])).toFixed(2)} m over it`);
});
