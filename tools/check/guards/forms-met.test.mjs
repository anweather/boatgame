// The guard over shader forms met in no list (forms-met.mjs): a count against its limit, and void, never none, when the walk was not walked or the build said nothing.
import test from 'node:test';
import assert from 'node:assert/strict';
import { judged, mostUnlisted } from './forms-met.mjs';

const walked = '61.0 s, 1 2 3: done\n61.0 s, 1 2 3: ends: 5 places reached, stuck 0 times\n';
const log = (n) => `START one can move\nTEXTS UNLISTED ${n} of 180 met, 90 ms\n`;

test('the count is held to its limit', () => {
  assert.equal(judged(log(mostUnlisted), walked).pass, true);
  const over = judged(log(mostUnlisted + 1), walked);
  assert.deepEqual([over.pass, over.value], [false, mostUnlisted + 1]);
});

test('a walk not walked, a build that says nothing and one that met nothing are void', () => {
  for (const [l, s] of [[log(0), ''], ['START one can move\n', walked], ['TEXTS UNLISTED 0 of 0 met, 0 ms\n', walked]]) {
    const v = judged(l, s);
    assert.equal(v.pass, false);
    assert.match(v.lines[0], /^VOID/);
  }
});
