// The loop prototype's rules on a small made-up sea: the same seed plays the same game, sailing takes real minutes at the boat's speed, a storm is signed before it is overhead and never comes near home, the board offers asks, a carried parcel pays when delivered, the computer crew earns the canoe, a hunter mauls a crew without fire but not one with a torch or one that waits, and a crossing without food or water leaves the crew weak; with the pulls outward, far asks and songs are the ship's and a song's every peak is seen from the last, prices fall where a good is sold and rise far from where it grows, and coins wait in the village chest; in the closed economy every coin is counted.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as R from './rules.js';
import { play, report } from './crew.js';
import * as E from './economy.js';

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

test('a hunter about mauls a crew without fire, a torch drives it off, and its sleeping hours are safe', () => {
  const data = sea();
  data.islands[3].hunters = [{ n: 'brown bear', active: 'Day', tell: 'claw-scored trees and overturned stones', body: 'Huge', myth: false }];
  const w = R.world(data);
  R.useExtras(true);
  try {
    const s = R.newGame(w, 1);
    s.at = 3;
    s.t = 0;
    assert.ok(R.hour(s.t) >= 6 && R.hour(s.t) < 18);
    put(s, 'coconut', 3);
    R.act(s, { id: 'gather', good: 'coconut' });
    assert.equal(s.stats.mauled, 1);
    assert.equal(R.have(s, 'coconut'), 0, 'what was carried is lost');
    const t = R.newGame(w, 1);
    t.at = 3;
    R.put(t, 'torch', 1);
    R.act(t, { id: 'gather', good: 'coconut' });
    assert.equal(t.stats.drove, 1);
    assert.ok(R.have(t, 'coconut') > 0);
    const u = R.newGame(w, 1);
    u.at = 3;
    const wait = R.options(u).find(o => o.id === 'rest' && o.label.includes('sleeps'));
    assert.ok(wait, 'the crew can wait for it to sleep');
    R.act(u, wait);
    assert.equal(R.threat(u).length, 0);
    R.act(u, { id: 'gather', good: 'coconut' });
    assert.equal(u.stats.mauled ?? 0, 0);
  } finally { R.useExtras(false); }
});

test('a crossing eats and drinks by the crew; short of either the crew is weak until ashore', () => {
  const w = R.world(sea());
  R.useExtras(true);
  try {
    const s = R.newGame(w, 1);
    const need = R.needsFor(s, R.legOf(s, 3).sailed);
    assert.ok(need.water >= 1);
    s.coins = 10;
    R.sail(s, 3);
    assert.equal(s.weak, false, 'fed and watered at the village on landing');
    const t = R.newGame(w, 1);
    t.coins = 0;
    R.sail(t, 2);
    assert.equal(t.weak, true, 'no water or food aboard and nothing to buy');
  } finally { R.useExtras(false); }
});

function put(s, g, n) { return R.put(s, g, n); }

test('far asks and songs are the ship\'s, and every verse of a song names a peak seen from the last one\'s top', () => {
  const w = R.world(sea());
  w.islands[5].peak = 300;
  w.islands[4].peak = 200;
  R.useOutward(true);
  try {
    const s = R.newGame(w, 1);
    assert.equal(R.board(s).filter(a => a.kind === 'far' || a.kind === 'song').length, 0, 'not offered to the raft');
    for (const chain of R.songs(w, 2)) for (let k = 1; k < chain.length; k++) {
      const a = w.islands[chain[k - 1]], b = w.islands[chain[k]];
      assert.ok(R.seesFrom({ w }, a.x, a.z, a.peak + 1.6, b), `${b.id} seen from ${a.id}'s top`);
    }
  } finally { R.useOutward(false); }
});

test('selling the same good in one place lowers its price there, which comes back over days; a good far from where it grows sells dearer', () => {
  const w = R.world(sea());
  R.useOutward(true);
  try {
    const s = R.newGame(w, 1);
    s.at = 3;
    const first = R.price(s, 'timber');
    R.put(s, 'timber', 8);
    R.sellAll(s, 'timber');
    assert.ok(R.price(s, 'timber') < first);
    s.t += 10 * R.Rules.dayMinutes;
    assert.ok(R.price(s, 'timber') >= first - 1);
    R.useOutward(false);
    const plain = R.price(s, 'timber');
    R.useOutward(true);
    assert.ok(first > plain, 'timber grows only on the forest island, 6 km off');
  } finally { R.useOutward(false); }
});

test('sailing from home leaves all but a purse\'s float in the village chest, and coming home takes it out again', () => {
  const w = R.world(sea());
  R.useOutward(true);
  try {
    const s = R.newGame(w, 1);
    s.coins = 400;
    R.sail(s, 3);
    assert.equal(s.coins <= R.Trade.float + 100, true);
    assert.equal(s.chest, 400 - R.Trade.float);
    R.sail(s, 0);
    assert.equal(s.chest, 0);
    assert.ok(s.coins >= 400 - R.Trade.float);
  } finally { R.useOutward(false); }
});

test('in the closed economy no coin is made or lost but those strewn at sea, and the same seed plays the same', () => {
  const w = R.world(sea());
  R.useExtras(true); R.useOutward(true); R.useClosed(true);
  try {
    let first = null;
    const s = play(w, 2, 6, st => { const t = E.total(st); first ??= t; assert.equal(t + 0, first, `coins in the world at ${R.played(st.t)}`); });
    assert.ok(first > 0);
    assert.deepEqual(report(play(w, 2, 6)), report(s));
  } finally { R.useExtras(false); R.useOutward(false); R.useClosed(false); }
});
