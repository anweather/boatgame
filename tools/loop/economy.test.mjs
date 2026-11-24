// The closed economy's money: buying a village out drives the price up as its stock runs down; barter trades goods with no coin in the world; with a coin for each city's people every coin stays its own city's, and a coin forged more each day falls against the others; weavers make sailcloth from flax; a village far from any city keeps no coins and pays in goods.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as R from './rules.js';
import * as E from './economy.js';

function sea() {
  const isl = (id, x, extra = {}) => ({ id, key: 2000 + id, x, z: 0, reach: 400, peak: 30, coast: Array(48).fill(300), biome: 'palms', name: 'Palm isle', scale: 'Medium', sea: 'Scattered', grant: 'None', strange: 0, oddity: '', goods: ['coconut', 'timber'], fish: ['parrotfish'], hunts: [], wrecks: [], signs: [], landings: 2, canopy: 5, draw: null, sites: [{ n: 'a small village', t: 'Major', kind: 'Settlement' }], views: [], ship: null, gorge: false, far: [], water: true, ...extra });
  return { seed: 1, around: 1e9, northSouth: 1e9, west: -1e9, south: -1e9, worldRadius: 2e6, home: 0, cities: [1, 2], islands: [isl(0, 0), isl(1, 5000, { grant: 'City', goods: ['coconut', 'resin', 'salt'] }), isl(2, 20000, { grant: 'City', goods: ['flax', 'timber'], fish: ['tuna'] })] };
}

function withEcon(o, f) {
  const keep = { ...E.Econ };
  Object.assign(E.Econ, o);
  R.useClosed(true);
  try { return f(); } finally { Object.assign(E.Econ, keep); R.useClosed(false); }
}

test('buying a village out drives the price up as its stock runs down', () => withEcon({}, () => {
  const s = R.newGame(R.world(sea()), 1);
  const e = E.setUp(s);
  const p = e.places.get(0);
  const first = E.price(s, 0, 'coconut');
  p.stock.coconut = 1;
  assert.ok(E.price(s, 0, 'coconut') > first);
}));

test('barter trades goods with no coin in the world', () => withEcon({ money: 'barter' }, () => {
  const s = R.newGame(R.world(sea()), 1);
  const e = E.setUp(s);
  for (let d = 0; d < 20; d++) { e.day++; E.day(s, e); }
  assert.equal(E.total(s), 0);
  assert.ok(e.log.trades > 0);
}));

test('a coin for each city: each city\'s coins stay its own, and a forged coin falls against the same world unforged', () => withEcon({ factions: true, liquid: 0.5 }, () => {
  const year = forged => {
    const s = R.newGame(R.world(sea()), 1);
    const e = E.setUp(s);
    const start = [0, 1].map(f => E.moneyOf(e, f));
    for (let d = 0; d < 180; d++) {
      if (forged) for (const p of e.places.values()) if (p.faction === 1) p.chest += Math.round(p.chest * forged);
      e.day++; E.day(s, e);
    }
    return { e, start };
  };
  const plain = year(0);
  assert.deepEqual([0, 1].map(f => E.moneyOf(plain.e, f)), plain.start);
  const fake = year(0.005);
  assert.ok(fake.e.rates[1] / fake.e.rates[0] < plain.e.rates[1] / plain.e.rates[0], `${(fake.e.rates[1] / fake.e.rates[0]).toFixed(2)} against ${(plain.e.rates[1] / plain.e.rates[0]).toFixed(2)}`);
}));

test('weavers make sailcloth from flax', () => withEcon({ sailcloth: true }, () => {
  const s = R.newGame(R.world(sea()), 1);
  const e = E.setUp(s);
  const p = e.places.get(0);
  p.jobs.weaver = 3;
  p.stock.flax = 40;
  e.day++; E.day(s, e);
  assert.ok(e.log.woven >= 3 && (p.stock.sail ?? 0) >= 1, `woven ${e.log.woven}, in stock ${p.stock.sail}`);
}));

test('a village far from any city keeps no coins and pays its asks in goods', () => withEcon({ barterKm: 10 }, () => {
  const data = sea();
  data.islands.push({ ...data.islands[0], id: 3, key: 2003, x: 60000, grant: 'None' });
  const s = R.newGame(R.world(data), 1);
  const e = E.setUp(s);
  const p = e.places.get(3);
  assert.equal(p.barter, true);
  assert.equal(p.chest, 0);
  const coins = s.coins;
  assert.equal(E.pay(s, 3, 200), 0);
  assert.equal(s.coins, coins);
  assert.ok(s.hold.length > 0, 'paid in goods');
}));
