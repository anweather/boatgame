// The loop's people: the same seed gives the same people, each person is in one place at every hour and all are at the fire in the evening, and a move to a new island takes the ship more trips the more people there are.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import * as R from './rules.js';
import * as P from './people.js';

const isl = { key: 1234, city: false, sites: [{ n: 'a small village', t: 'Major', kind: 'Settlement' }] };

test('the same island has the same people, each somewhere at every hour', () => {
  assert.deepEqual(P.peopleOf(isl), P.peopleOf(isl));
  const people = P.peopleOf(isl);
  assert.ok(people.length >= P.Sizes['a small village'][0] && people.length <= P.Sizes['a small village'][1]);
  for (const p of people) for (let h = 0; h < 24; h++) assert.equal(typeof P.whereAt(p, h), 'string');
  assert.ok(people.every(p => P.whereAt(p, 19) === 'the fire'));
});

test('more people take more ship trips', () => {
  const at = (x, extra = {}) => ({ id: x, key: x, x: x * 1000, z: 0, shore: 100, reach: 400, peak: 30, coast: [100], sites: [], goods: [], fish: [], hunts: [], wrecks: [], views: [], far: [], landings: 2, water: true, canopy: 5, grant: 'None', ...extra });
  const w = R.world({ seed: 1, around: 1e9, home: 0, cities: [], worldRadius: 2e6, islands: [at(0, { sites: [{ n: 'the village', t: 'Major', kind: 'Settlement' }] }), at(1, { x: 20000 })] });
  const s = R.newGame(w, 1);
  const before = P.moveVillage(s, w.islands[1]);
  P.Move.perTrip = 5;
  try { assert.ok(P.moveVillage(s, w.islands[1]).trips > before.trips); } finally { P.Move.perTrip = 20; }
});
