// The ashore bench's plain parts: its options, the sky's light and the shadows' box.
import test from 'node:test';
import assert from 'node:assert/strict';
import { harmonicsOf, options, shadowBox } from './lib.mjs';

test('the options are read, and a wrong one is refused', () => {
  const o = options(['1', '42', 'out', '--eyes', 'landing,in40', '--plants', '--size', '640x360', '--set', '_Wet=1']);
  assert.deepEqual([o.seed, o.key, o.eyes, o.plants, o.size, o.sets], [1, 42, ['landing', 'in40'], true, [640, 360], { _Wet: [1] }]);
  assert.equal(o.leaf, 1);
  assert.match(o.looks, /^cloud-fluff,.*,shade-kept,evening-light$/, 'the looks are the game\'s own, so a picture with no word has them');
  assert.equal(options(['1', '42', 'out', '--looks', 'none']).looks, '');
  assert.throws(() => options(['1', '42']), /a seed/);
  assert.throws(() => options(['1', '42', 'out', '--trees']), /no option --trees/);
  assert.throws(() => options(['1', '42', 'out', '--size', 'wide']), /--size/);
});

test('an even sky lights a face turned up most, and a bright west lights a face turned west', () => {
  const at = (h, [x, y, z]) => h[0][0] + h[1][0] * y + h[2][0] * z + h[3][0] * x + h[4][0] * x * y + h[5][0] * y * z + h[6][0] * (3 * z * z - 1) + h[7][0] * x * z + h[8][0] * (x * x - y * y);
  const even = harmonicsOf(() => [1, 1, 1]);
  assert.ok(at(even, [0, 1, 0]) > at(even, [1, 0, 0]) && at(even, [1, 0, 0]) > at(even, [0, -1, 0]));
  assert.ok(Math.abs(at(harmonicsOf(() => [1, 1, 1], { kept: 0 }), [0, 1, 0]) - 1) < 0.08);
  const west = harmonicsOf(([x]) => (x < 0 ? [1, 1, 1] : [0, 0, 0]));
  assert.ok(at(west, [-1, 0, 0]) > 3 * Math.max(at(west, [1, 0, 0]), 0.01));
});

test("the shadows' box holds the eye and what is before it to their end", () => {
  const [lo, hi] = shadowBox([0, 2, 0], [0, 0, 1], 50);
  for (const p of [[0, 2, 0], [0, 2, 50], [0, 0, 20]]) p.forEach((v, i) => assert.ok(v >= lo[i] && v <= hi[i]));
});
