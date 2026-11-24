// The navigation prototype on a small made-up sea: the same leg sails the same, reckoning drifts more on a longer leg and less with a compass than with nothing, a novice with two swells goes further wrong than a learned crew, peaks are seen further on a bigger world, the sun is east at six and south at noon, two bearings cross where the crew is, and in fog the surf and the bell carry where the fire does not.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as N from './nav.js';

function sea(radius = 2000000) {
  const islands = [];
  for (let i = 0; i < 40; i++) {
    const x = (i % 8) * 9000 - 30000 + (i % 3) * 700, z = Math.floor(i / 8) * 9000 - 18000;
    islands.push({ id: i, name: `isle ${i}`, x, z, peak: 20 + (i * 37) % 120, canopy: i % 2, sea: 'Scattered', coast: new Array(48).fill(300 + (i % 5) * 100), far: [] });
  }
  return N.world({ around: 240000, west: -120000, south: -60000, northSouth: 120000, worldRadius: radius, home: 0, islands }, radius);
}

test('the same leg sails the same', () => {
  const w = sea();
  assert.deepEqual(N.legs(w, 15, 'swell', { count: 5 }), N.legs(w, 15, 'swell', { count: 5 }));
});

test('reckoning drifts more on a longer leg, and less with a compass than with nothing', () => {
  const w = sea();
  const drift = (km, aid) => N.summary(N.legs(w, km, aid, { count: 20, sights: false })).reckoningMedianKm;
  assert.ok(drift(36, 'swell') > drift(9, 'swell'));
  assert.ok(drift(27, 'compass') < drift(27, 'none'));
});

test('a novice with two swells goes further wrong than a learned crew', () => {
  const w = sea();
  const p90 = aid => N.summary(N.legs(w, 27, aid, { count: 30, sights: false })).reckoningP90Km;
  assert.ok(p90('twoNovice') > p90('twoLearned'));
});

test('a peak is seen further on the bigger world, and a crew on it sees more islands', () => {
  assert.ok(N.seenRange(2000000, 2.5, 40) > N.seenRange(600000, 2.5, 40));
  const count = w => N.censusSummary(N.census(w, 2.5, N.Air.clear, 200)).all.median;
  assert.ok(count(sea(2000000)) >= count(sea(600000)));
});

test('the sun is in the east at six and in the south at noon', () => {
  assert.ok(Math.abs(N.sun(6, 0).az - 90) < 1);
  assert.ok(Math.abs(N.sun(12, 0).az - 180) < 1);
  assert.ok(Math.abs(N.sun(12, 0).alt - 75) < 1);
});

test('two bearings cross where the crew is', () => {
  const seenFrom = [{ x: 0, z: 0, b: 45, d: 1 }, { x: 2000, z: 0, b: -45, d: 1 }];
  const crossed = N.plot(seenFrom);
  assert.ok(Math.abs(crossed.x - 1000) < 1 && Math.abs(crossed.z - 1000) < 1, JSON.stringify(crossed));
});

test('in fog the surf and the bell carry where the fire does not, and the horn is as loud as the game has it', () => {
  assert.ok(N.soundRange('surfSwell', 'fogAir', N.Sound.steer) > N.soundRange('surfCalm', 'fogAir', N.Sound.steer));
  assert.ok(N.soundRange('bell', 'fogAir', N.Sound.steer) > 300);
  assert.ok(N.soundLevel('fire', 300) < N.Sound.noise.fogAir.level - 20);
  assert.ok(Math.abs(N.soundLevel('horn', 100) - N.Sound.noise.fogAir.level - N.Sound.game.hornOver) < 3);
});

test('a raft steering by the bell finds the dock from 300 m inside a fog', () => {
  const found = Array.from({ length: 10 }, (_, s) => N.homeBySound('bell', 300, 'fogAir', { seed: s + 1 }).found);
  assert.ok(found.every(Boolean));
});

test('a voyage draws a chart whose errors are smaller with a compass than with nothing', () => {
  const w = sea();
  const err = aid => N.median([1, 2, 3].flatMap(s => N.voyage(w, aid, { seed: s, legs: 6 }).errors.map(e => e.km)));
  assert.ok(err('compass') < err('none'));
});
