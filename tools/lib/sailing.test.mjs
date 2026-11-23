// Reading sailing's quick run without Unity and setting it beside the Unity run's (node --test tools): the first crossing's line read alike from either, the core's other lines, and how far apart.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { trip, core, off, rows, shape, table } from './sailing.mjs';

const unityLine = "9 the first crossing: arrived in 6 min 04 s | raft went 640 m (1.76 m/s), 640 m the way meant | aground 2 s | tipped to 24 deg | carried -0.7 to 1.4 m | aboard 100% | slowest frame 44 ms | the warning sign 120.0 m from the dock's head, the gust 103.2 m, the mast broke 101.3 m, 5 min 04 s into the trip; within 10 m of the dock's head 60 s after it broke";
const coreText = `9 the first crossing: arrived in 6 min 10 s | raft went 650 m (1.75 m/s), 650 m the way meant | tipped to 16 deg | carried -0.7 to 1.4 m | the warning sign 120.0 m from the dock's head, the gust 103.8 m, the mast broke 102.6 m, 5 min 06 s into the trip; within 10 m of the dock's head 59 s after it broke
B87 the raft under full sail set going at 2 m/s in a dead calm, made good each 10 s: 1.23, 0.63, 0.45, 0.34, 0.30, 0.22 m/s | the wind on the sail 0.000 m/s
H02 the swell 1.29 m crest to trough, 101 m long (8.0 s), from 91 degrees
H02 swell ahead: roll 1.10 deg rms (2.9 at most), pitch 1.81 deg rms (3.5 at most)
H02 swell abeam: roll 1.51 deg rms (3.0 at most), pitch 0.80 deg rms (2.4 at most)
H02 swell astern: roll 1.12 deg rms (2.9 at most), pitch 1.88 deg rms (3.9 at most)
B112 the swell abeam: 1.10 m/s down the wind, -0.31 across it, heading -18 degrees off the wind at the end`;

test('the first crossing read from the Unity run', () => {
  const t = trip(unityLine);
  assert.equal(t.time, 364);
  assert.equal(t.speed, 1.76);
  assert.equal(t.gust, 103.2);
  assert.equal(t.broke, 101.3);
  assert.equal(t.brokeInto, 304);
  assert.equal(t.rowed, 60);
  assert.equal(t.low, -0.7);
});

test("the core's lines read", () => {
  const c = core(coreText);
  assert.equal(c.trip.time, 370);
  assert.deepEqual(c.calm, [1.23, 0.63, 0.45, 0.34, 0.3, 0.22]);
  assert.deepEqual(c.feel.abeam, [1.51, 3.0, 0.8, 2.4]);
  assert.equal(c.way['the swell abeam'], 1.1);
});

test('how far apart, and which are judged', () => {
  assert.equal(off(100, 110).toFixed(2), '0.10');
  assert.ok(Number.isNaN(off(NaN, 1)));
  const list = rows(trip(unityLine), core(coreText));
  const arrived = list.find((r) => r.what === 'arrived in');
  assert.equal(arrived.unity, 364);
  assert.equal(arrived.core, 370);
  assert.ok(arrived.judged);
  assert.ok(!list.find((r) => r.what === 'tipped to (deg)').judged);
  const shown = table(list);
  assert.match(shown, /arrived in .*6 min 04 s .*6 min 10 s .*\+2% {2}ok/);
  assert.match(shown, /made good 20 to 30 s .*over 15%, named \(T20\)/);
});

test("the swell's shape", () => {
  const s = shape(core(coreText).feel);
  assert.equal(s.rollAbeamOverAhead.toFixed(2), '1.37');
  assert.equal(s.pitchAheadOverAbeam.toFixed(2), '2.26');
});

test('without a first crossing, no row for it', () => {
  assert.equal(rows(null, core('B87 x made good each 10 s: 1.0 m/s')).filter((r) => r.scene.startsWith('9')).length, 0);
});
