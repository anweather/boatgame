// The litter's one line, read from what a scripted player wrote.
import test from 'node:test';
import assert from 'node:assert/strict';
import { litterLine, litterRead, notCounted, places } from './litter.mjs';

const said = (kb) => ['1.0 s, 0.00 0.00 0.00: begins', ...places.map((p) => `9.0 s, 1.00 2.00 3.00 in the air: LITTER ${p}: ${kb}.4 KB a second, 6.0 sweeps a minute, the longest frame 31.2 ms, 80 frames a second`)].join('\r\n');

test('every place is read, and two builds stand side by side on one line', () => {
  const before = litterRead(said(300)), after = litterRead(said(40));
  assert.deepEqual(after.castle, { litter: 40.4, sweeps: 6, longest: 31.2 });
  const one = litterLine(after, before);
  assert.equal(one.split('\n').length, 1);
  assert.match(one, /^home 300 > 40 KB\/s, 6\.0 > 6\.0 sweeps\/min, 31 > 31 ms \| city /);
});

test('a place a build did not reach is said, never left out', () => {
  const run = litterRead(said(40).split('\r\n').filter((l) => !l.includes('LITTER castle')).join('\n'));
  assert.deepEqual(notCounted(run), ['castle']);
  assert.match(litterLine(run), /castle \? KB\/s/);
});
