// The loop prototype's rules on a small made-up sea: the same seed plays the same game, sailing takes real minutes at the boat's speed, a storm is signed before it is overhead and never comes near home, the board offers asks, a carried parcel pays when delivered, and the computer crew earns the canoe.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as R from './rules.js';
import { play, report } from './crew.js';

function sea() {
  const coast = Array(48).fill(300);
  const isl = (id, x, z, extra = {}) => ({
    id, key: id === 0 ? -1 : id === 1 ? -2 : id === 2 ? -3 : 1000 + id, x, z, reach: 400, peak: 60, col: '#3f7a2c', beach: '#dbcc9e', high: '#56703f',
    biome: 'palms', name: ['Home', 'The wreck cay', 'The forest island'][id] ?? 'Palm isle', scale: 'Medium', sea: 'Scattered', grant: 'None', strange: 0,
    oddity: '', goods: ['coconut'], fish: ['parrotfish'], hunts: [], wrecks: [], signs: [], landings: 2, canopy: 10, draw: null,
    sites: [{ n: 'a village', t: 'Major', kind: 'Settlement', gives: '' }], views: [], ship: { row: 100, quay: false, close: false }, gorge: false, coast, far: [], ...extra,
  });
  return {
    seed: 1, around: 240000, northSouth: 120000, west: -123000, south: -63000, worldRadius: 2000000, home: 0, cities: [4],
    islands: [
      isl(0, 0, 0),
      isl(1, 800, 600, { sites: [] }),
      isl(2, 0, 6000, { goods: ['timber', 'resin'], sites: [] }),
      isl(3, 6000, 0),
      isl(4, 12000, 4000, { grant: 'City' }),
      isl(5, 40000, 40000),
    ],
  };
}

test('the same seed plays the same game', () => {
  const w = R.world(sea());
  const a = report(play(w, 3, 4)), b = report(play(w, 3, 4));
  assert.deepEqual(a, b);
});

test('sailing takes real minutes at the boat speed', () => {
  const w = R.world(sea());
  const s = R.newGame(w, 1);
  const leg = R.legOf(s, 3);
  const wind = [0.4, 0.6, 1, 1.15, 0.9, 0.6][R.weather(s, R.dayOf(s.t)).wind];
  assert.ok(Math.abs(leg.minutes - leg.gap / (R.Boats.raft.speed * wind) / 60) < 0.01);
  assert.ok(leg.minutes > 40, `a 5 km raft crossing is most of an hour, not ${leg.minutes}`);
});

test('a storm is signed before it is overhead, and never comes near home', () => {
  const w = R.world(sea());
  const s = R.newGame(w, 1);
  let checked = 0;
  for (let t = 0; t < 600; t += 0.5) {
    assert.equal(R.stormAt(s, 0, 0, t), null);
    const st = R.stormAt(s, 30000, 30000, t);
    if (st && st.overhead && !R.stormAt(s, 30000, 30000, t - 0.5)?.overhead) {
      assert.ok(R.stormAt(s, 30000, 30000, st.start - R.Rules.stormSigns + 0.1), 'signs come before it');
      checked++;
    }
  }
  assert.ok(checked >= 10, `storms over a place far from home every half hour or so (saw ${checked} in 10 h)`);
});

test('a parcel carried to its island pays the ask', () => {
  const w = R.world(sea());
  const s = R.newGame(w, 1);
  s.sighted.add(3);
  let ask = null;
  for (let day = 0; day < 40 && !ask; day++) {
    s.t = day * R.Rules.dayMinutes;
    ask = R.board(s).find(a => a.kind === 'carry');
  }
  assert.ok(ask, 'the board offers a carry within forty days');
  assert.equal(R.takeAsk(s, ask), null);
  assert.equal(R.have(s, 'parcel'), 1);
  const to = ask.steps[1].where;
  s.sighted.add(to);
  const coins = s.coins;
  s.at = to;
  R.advance(s);
  assert.equal(s.coins, coins + ask.coins);
});

test('the computer crew earns the canoe', () => {
  const w = R.world(sea());
  const s = play(w, 1, 20);
  assert.ok(s.stats.canoe !== null, 'canoe within 20 hours of play');
});
