// The way in to the island of pools and up it (page/barefoot.js) with no browser and no drawing: the raft comes in by herself and grounds before the sand, stone holds her off, one steps off on to ground that holds, water slows the feet, and the hour goes with one's height. Needs the made page; without it nothing is asked.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Barefoot, Raft } from './page/barefoot.js';
import { bodyIn, townOf } from './route.mjs';

const town = await townOf('the-pools'), way = town?.facts.gorge.trip, skip = way ? false : 'the page is not made', body = town && bodyIn(town), solid = body?.solid;
const near = (trip) => {
  const [x, z] = trip.fwd(5), was = body.at;
  body.at = [x, 0, z];
  body.ready();
  body.at = was;
};
const sails = (trip, seconds, side = 0, ahead = 0, hurries = false) => {
  for (let t = 0; t < seconds; t += 0.05) {
    near(trip);
    const met = trip.sails(0.05, side, ahead, hurries, solid);
    if (met) return { met, t };
  }
  return { met: null, t: seconds };
};

test('left alone she comes in, and one steps on to ground that holds', { skip }, () => {
  const trip = new Barefoot(town, way), { met, t } = sails(trip, 240);
  assert.equal(met, 'ashore');
  assert.ok(t > 60 && t < 160, `${t} s`);
  const at = trip.steps();
  body.set(...at);
  body.ready();
  for (let i = 0; i < 60; i++) body.step(1 / 30, 0, 0, false);
  console.log(`barefoot: ashore after ${t.toFixed(0)} s at ${body.at.map((v) => v.toFixed(1))}`);
  assert.ok(body.stands && Math.abs(body.at[1] - at[1]) < 0.6);
});

test('she hurries, and is held off by the white walls and can back away', { skip }, () => {
  const fast = new Barefoot(town, way);
  assert.ok(sails(fast, 240, 0, 0, true).t < 60);
  const trip = new Barefoot(town, way), [sx, sz] = way.sea, wall = [way.source[0], way.source[2]];
  trip.at = [way.landing[0] + sz * -150 + sx * 60, way.landing[2] + sx * 150 + sz * 60];
  trip.yaw = Math.atan2(wall[0] - trip.at[0], wall[1] - trip.at[1]);
  const { met } = sails(trip, 200, 0, 0, true);
  assert.equal(met, 'stone');
  const at = [...trip.at];
  sails(trip, 6, 0, -1);
  assert.ok(Math.hypot(trip.at[0] - at[0], trip.at[1] - at[1]) > 1.5);
});

test('water slows the feet and it is evening only once one has been at the top', { skip }, () => {
  const trip = new Barefoot(town, way);
  assert.equal(trip.wades({ water: 0, at: [0, 1, 0] }), 1);
  assert.equal(trip.wades({ water: 5, at: [0, 4.2, 0] }), Raft.wades);
  assert.equal(trip.climbs(1, way.landing), false);
  const low = trip.hour(0);
  trip.climbs(1, [way.landing[0], way.top[1] - 5, way.landing[2]]);
  assert.ok(trip.hour(low) > low && trip.hour(low) < 0.6);
  assert.equal(trip.climbs(1, way.top), true);
  for (let i = 0; i < 60; i++) assert.equal(trip.climbs(1, way.top), false);
  assert.ok(Math.abs(trip.hour(low) - 0.86) < 1e-6);
});
