// The pictures' places (#1696): the eyes stand behind the stem by their place aboard, and every picture over the reef has its pair with no reef.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { all, placed } from './pictures.mjs';

const ways = { eyes: { wheel: { up: 6.7, back: 25.65, right: 0 } }, ways: { reef: { lip: [100, 200], yaw: 90 } } };

test('an eye is as far behind the stem as its place aboard', () => {
  const at = placed(ways, 'reef', 'wheel', 60);
  assert.ok(Math.abs(at.stem[0] - 40) < 1e-9 && Math.abs(at.stem[1] - 200) < 1e-9);
  assert.ok(Math.abs(at.eye[0] - 14.35) < 1e-9 && Math.abs(at.eye[1] - 200) < 1e-9);
});

test('every picture has its pair', () => {
  const asked = new Set(all());
  assert.equal(asked.size, 240);
  for (const a of asked) assert.ok(asked.has(a.endsWith('home') ? a.replace(/home$/, 'bare') : a.replace(/bare$/, 'home')));
});
