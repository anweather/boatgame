// The stops of a scripted walk, read from the game's log and from what the walker said.
import test from 'node:test';
import assert from 'node:assert/strict';
import { doing, stopsRead, stopsSaid } from './stops.mjs';

const said = ['1.0 s, 0.00 0.00 0.00: begins', '50.0 s, 122.00 5.00 -100.00: walks valley', '290.5 s, 1.00 2.00 3.00: rests', '330.0 s, 192.00 33.00 6.00 in the air: walks castle', '600.0 s, 1.00 2.00 3.00: rests'].join('\r\n');
const slow = (seconds, words, real, gc = 0) => `FRAME SLOW ${seconds} {before:${seconds * 1000}_steps:2_update:20.0_late:3.0${words}} world=4000.10 gc=${gc} making=0 real=${real}`;

test('each long picture is told with its place, its moment and what it was doing', () => {
  const found = stopsRead([slow(0.21, '[Fog.Plan:180.2 Sky.Update:190.0]', 60.5), slow(0.031, '', 340, 1), slow(0.9, '[Islands.Update:800.0]', 300)].join('\n'), said);
  assert.equal(found.valley.stops.length, 1);
  assert.equal(found.valley.stops[0].after, 10.5);
  assert.match(found.valley.stops[0].doing, /^Fog\.Plan 180\.2, /);
  assert.match(found.castle.stops[0].doing, /the engine's update 20/);
  const text = stopsSaid(found);
  assert.match(text, /STOPS valley: 1 in 241 s, the longest 210 ms/);
  assert.match(text, /31 ms .*1 sweep/);
  assert.doesNotMatch(text, /Islands\.Update/, 'what comes on the way between the two walks is no stop of either');
});

test('a place not walked is said, never left out', () => {
  assert.match(stopsSaid(stopsRead('', said.split('\r\n').slice(0, 3).join('\n'))), /castle: NOT walked/);
  assert.equal(doing('{before:30.0}'), 'nothing by name');
});
