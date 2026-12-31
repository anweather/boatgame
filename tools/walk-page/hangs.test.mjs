// What a coarse town leaves hanging in the air is named and not laid (page/hangs.js).
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { hanging, piecesOf } from './page/hangs.js';
import { without } from './page/town.js';

const box = (x, y, z, w = 0.4) => ({ lo: [x, y, z], hi: [x + w, y + w, z + w] });

test('a small piece with nothing under it hangs; one that leans on what stands does not', () => {
  const post = { lo: [0, 0, 0], hi: [0.1, 2, 0.1] }, gourd = box(0.1, 1.5, 0), alone = box(9, 1.5, 9), low = box(20, 0.2, 0), roof = { lo: [30, 2, 0], hi: [35, 4, 5] };
  assert.deepEqual(hanging([gourd, post, alone, low, roof], () => 0), [alone]);
});

test('a chain of pieces holds as long as its last one stands', () => {
  const chain = [3, 2.6, 2.2, 1.8, 1.4, 1, 0.6, 0.2].map((y) => box(0, y, 0));
  assert.equal(hanging(chain, () => 0).length, 0);
  assert.equal(hanging(chain.slice(0, -2), () => 0).length, 6);
});

test('the faces of a hanging piece are left out, with what belongs to them', () => {
  const cut = { corners: 6, at: [0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 5, 0, 1, 5, 0, 0, 6, 0], tri: Uint32Array.from([0, 1, 2, 3, 4, 5]), soft: Uint8Array.from([0, 1]), kinds: Uint8Array.from([0, 2]) }, pieces = piecesOf(cut, (...p) => p);
  assert.equal(pieces.length, 2);
  const [high] = hanging(pieces, () => 0), left = without(cut, new Set(high.faces));
  assert.deepEqual([[...left.tri], [...left.soft], [...left.kinds]], [[0, 1, 2], [0], [0]]);
});
