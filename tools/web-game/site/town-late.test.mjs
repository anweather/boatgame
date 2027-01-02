// A town whose finer part comes in while a shape of it is being cut (walk-page/page/town.js): the work already begun ends well, and what it made of the coarser shape is not kept for the finer one.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Town } from '../../walk-page/page/town.js';

test('a shape that comes in finer while it is being cut is cut to its end, and the old cut is not kept', () => {
  const corner = { look: 0, kind: 0, at: new Int32Array([0, 0, 0, 9, 0, 0, 0, 9, 0]), tri: new Uint32Array([0, 1, 2]), place: null }, shape = { step: 1, levels: [[corner]] };
  const town = Object.assign(Object.create(Town.prototype), { lays: new Map(), shapes: [shape], facts: { sections: {} }, lately: [] }), steps = town.cutting(shape, 0);
  assert.equal(steps.next().done, false, 'it stops on the way');
  Object.assign(shape, { late: false, far: false, cuts: undefined });
  let last;
  do last = steps.next();
  while (!last.done);
  assert.equal(last.value.tri.length, 3);
  assert.equal(shape.cuts?.[0], undefined);
});
