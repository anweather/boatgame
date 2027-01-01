import test from 'node:test';
import assert from 'node:assert/strict';
import { minutesIn, stopsIn, table } from './first-minutes.mjs';

const log = `MINUTE 1: 71 pictures a second, half within 12.3 ms, 99 in 100 within 31.0, the longest 702; 14 over 33 ms, 3 over 100; brought in 1.52 ms a picture, 3.4 at most; 812 MB asked for, swept 9 times; 6.1 cores at work; ours in all of it, ms [Islands.Update:4100.0]
STOP 180 ms, 40 s after the start, at (1, 2, 3) at hour 8.5 {before:180}; not looked at what was new
STOP 702 ms, 61 s after the start, at (1, 2, 3) at hour 8.5 {before:702}; not looked at what was new
MINUTE 2: 120 pictures a second, half within 8.0 ms, 99 in 100 within 11.0, the longest 20; 0 over 33 ms, 0 over 100; brought in 0.40 ms a picture, 2.0 at most; 90 MB asked for, swept 1 times; 3.0 cores at work; ours in all of it, ms 
`;

test('each minute is read whole', () => {
  const read = minutesIn(log);
  assert.equal(read.length, 2);
  assert.deepEqual([read[0].rate, read[0].longest, read[0].stops, read[0].asked, read[0].cores], [71, 702, 3, 812, 6.1]);
  assert.equal(read[0].dearest, 'ours in all of it, ms [Islands.Update:4100.0]');
});

test('the longest stop comes first', () => assert.deepEqual(stopsIn(log).map((s) => s.ms), [702, 180]));

test('a build that tells no minutes is said to', () => {
  const said = table([{ place: 'home', build: 'A', minutes: minutesIn(log) }, { place: 'home', build: 'B', minutes: [] }]).split('\n');
  assert.equal(said.length, 4);
  assert.match(said[1], /home\s+A\s+1\s+71/);
  assert.match(said[3], /none told/);
});
