// The beach bench's plain half: its views read, the eye stood by the beach's own frame, and a compiled shader's texture reads counted.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { beaches, standing } from './beach.mjs';
import { argsOf, lights, viewsOf } from './beach-views.mjs';
import { counted } from './reads.mjs';

test('every view names a beach the bench knows and is drawn alike but for the look', () => {
  const views = viewsOf(readFileSync(new URL('./beach-views.txt', import.meta.url), 'utf8'));
  assert.ok(views.length >= 8);
  for (const v of views) {
    assert.ok(beaches.includes(v.beach), v.name);
    for (const n of ['along', 'inland', 'up', 'face', 'pitch', 'fov', 'world']) assert.ok(Number.isFinite(Number(v[n])), `${v.name} ${n}`);
    for (const light of Object.keys(lights)) {
      const before = argsOf(v, light, 'before', 'x.png'), after = argsOf(v, light, 'after', 'x.png');
      assert.deepEqual(after.filter((a) => a !== '--set' && a !== '_BeachLook=1'), before);
    }
  }
});

test('the eye stands over the ground ashore and over the sea off it, facing by the beach', () => {
  const beach = { shore: [100, 200], inland: [0, 1], profile: Array.from({ length: 71 }, (_, k) => (k - 30) * 0.1) };
  const ashore = standing(beach, { along: 2, inland: 10, up: 1.6, face: 180 }), afloat = standing(beach, { along: 0, inland: -20, up: 2, face: 0 });
  assert.deepEqual([ashore.x, ashore.z, ashore.yaw], [102, 210, 180]);
  assert.ok(Math.abs(ashore.eye - 2.6) < 1e-9);
  assert.equal(afloat.eye, 2);
});

test('reads and sums are counted from the words of a shader', () => {
  const op = (code, words) => [(words << 16) | code, ...Array(words - 1).fill(0)];
  assert.deepEqual(counted(new Uint32Array([0, 0, 0, 0, 0, ...op(87, 5), ...op(88, 7), ...op(129, 5), ...op(61, 4), ...op(12, 6)])), { reads: 2, sums: 2 });
});
