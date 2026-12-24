// The dearest parts told from a bench's costs file: each in the view where it cost most, the most in one frame from whichever view that was.
import test from 'node:test';
import assert from 'node:assert/strict';
import { partsOf, table } from './dearest.mjs';

const text = `== fair-sea
600 frames, ours 3.10 ms a frame (and the most in one frame)
  1.20  Sky.Update  (2.50 in one frame)
  0.40  Boat.FixedUpdate  (6.00 in one frame)
== island
580 frames, ours 5.00 ms a frame (and the most in one frame), 12.0 KB of garbage a frame
garbage a frame, the most first: Sky.Update 3.0 KB
  2.00  Boat.FixedUpdate  (3.00 in one frame)  1.5 KB
  0.90  Sky.Update
`;

test('each part stands once, in the view where it was dearest', () => {
  const parts = partsOf(text);
  assert.deepEqual(parts.map((p) => [p.name, p.ms, p.view, p.most, p.mostIn]), [['Boat.FixedUpdate', 2, 'island', 6, 'fair-sea'], ['Sky.Update', 1.2, 'fair-sea', 2.5, 'fair-sea']]);
  assert.equal(table(parts, 1).length, 2);
  assert.match(table(parts, 1)[1], /2\.00 +6\.00 +Boat\.FixedUpdate \(island; most in fair-sea\)/);
});
