// The near and far check's own parts (far-near.mjs): the eyes it asks for and when it says two pictures have drifted apart.
import assert from 'node:assert/strict';
import test from 'node:test';
import { eyesOf, limits, tooFar } from './far-near.mjs';

test('each side is drawn as itself, as its far shape and with neither', () => {
  assert.deepEqual(eyesOf([0, 180]), ['mid2200@0~near', 'mid2200@0~far', 'mid2200@0~none', 'mid2200@180~near', 'mid2200@180~far', 'mid2200@180~none']);
});

test('what is within its limits is not said to be apart, and each thing past its own is', () => {
  const said = (mean, worst, outline, most) => ({ apart: { mean, worst }, outline: { mean: outline, 'most of 95 in 100': most } });
  assert.equal(tooFar(said(limits.mean, limits.worst, limits.outline, limits.outlineMost)).length, 0);
  assert.equal(tooFar(said(limits.mean + 1, 0, 0, 0)).length, 1);
  assert.equal(tooFar(said(limits.mean + 1, limits.worst + 1, limits.outline + 1, limits.outlineMost + 1)).length, 4);
});
