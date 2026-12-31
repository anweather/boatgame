// The lines a city that comes to stand writes, read as they are met (stands.mjs).
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { lines, metIn, table } from './stands.mjs';

const raised = 'CITY the city of chalk on seed 1: its island at (1, 2) raised in the sailing world\n';

test('each mark is the second it was first seen', () => {
  const met = metIn('START one can move\n', 3);
  assert.deepEqual(met, {});
  metIn(raised, 10, met);
  metIn(`${raised}CITY seen whole 4.0 s after its island was raised: 900 of 3384 pieces laid\n`, 14.5, met);
  metIn(`${raised}CITY seen whole 4.0 s\nCITY laid in the sailing world: Rik of chalk 9.1 s\n`, 19, met);
  assert.deepEqual(met, { raised: 10, 'seen whole': 14.5, 'all of it stands': 19 });
});

test('the table counts from the island raised, and an older build that says nothing of being seen whole says never', () => {
  const said = table([{ name: 'A chalk:1 first', met: { raised: 40, 'all of it stands': 90 } }, { name: 'B chalk:1 first', met: { raised: 38, 'seen whole': 42, 'all of it stands': 47.5 } }]);
  assert.match(said, /A chalk:1 first\s+40\.0 s\s+never\s+50\.0 s/);
  assert.match(said, /B chalk:1 first\s+38\.0 s\s+4\.0 s\s+9\.5 s/);
});

test("only the city's own lines are told", () => {
  assert.deepEqual(lines('PEOPLE 3\nCITY what each kind took: 3 signs in 1 ms\nCITY posts to make fast to: 4\n'), ['CITY what each kind took: 3 signs in 1 ms']);
});
