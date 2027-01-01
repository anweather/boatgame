// Whoever sails along: where the places on her are, whose eye the sail lets through and when, the reefs that lie across the ways with one gap each, what a page believes of being asked to row, and that the gusts lie alike for everybody and lead nobody into a harbour, that two at the sail or at the oars are plainly faster than one while one alone is as she was.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { here } from './make.mjs';
import { blowsAt, puffsNear, Round, Shore } from './page/puffs.js';
import { over, reefsOf } from './page/reefs.js';

const made = existsSync(join(here, 'out/sails.js')), skip = made ? false : 'the page is not made: node tools/walk-sail/make.mjs', { Aboard$ } = made ? await import('./out/sails.js') : {}, { Along, Bow, Mast, placesOf, seen, Shows } = made ? await import('./out/along.js') : {}, { Cries, saysOf } = made ? await import('./out/looks.js') : {}, { atTheOars, secondAtTheOars } = made ? await import('./out/mates.js') : {}, { clearOfFaces } = made ? await import('./out/screen.js') : {}, { Deck$ } = made ? await import('./out/crew.js') : {};
const crossing = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')), home = crossing.home.dockHead, cay = crossing.told.slice(10, 12), ends = { 'the-cay': cay, 'cap-landing': [777.7, 159.4], 'cone-landing': [325.1, -292.9], 'salt-quarter': [760.8, 544.1] }, reefs = reefsOf(ends, home);

test('each place is on her deck, clear of her mast, on the side it is asked for first', { skip }, () => {
  for (const what of [Bow, Mast]) for (const side of [-1, 1]) for (const [i, at] of placesOf(what, side).entries()) {
    const kept = Deck$.Kept(at);
    assert.equal(Math.sign(at.x), i % 2 ? -side : side);
    assert.ok(Math.hypot(kept.x - at.x, kept.y - at.y) < 1e-6);
    assert.ok(Math.hypot(at.x, at.y - 1.4) > 0.3);
  }
  assert.ok(placesOf(Bow, 1)[0].y > 1.6, 'before the sail');
});

test('with one at the oar and one at the rope there is a place for each of the other four, and no two touch', { skip }, () => {
  const all = [Bow, Mast].flatMap((what) => placesOf(what, 1)).concat([Deck$.SeatOf(true), Deck$.SeatOf(false)]);
  assert.ok(all.length >= 6);
  all.forEach((a, i) => all.slice(i + 1).forEach((b) => assert.ok(Math.hypot(a.x - b.x, a.y - b.y) >= Deck$.Elbow, `${JSON.stringify([a, b])} are too near`)));
});

function crew(many) {
  Object.assign(globalThis, { innerWidth: 390, innerHeight: 844 });
  const all = Array.from({ length: many }, (_, i) => {
    const v = { me: i + 1, on: 'raft', touched: true, crew: { oar: 1, sheet: 2 }, clock: 0, works: i < 2, how: i < 2 ? 1 : 0, local: [i < 2 ? 0.6 : 0, 0.02, i < 2 ? -1.42 : 0.3], row: new Float32Array(32), pose: { yaw: 0, axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]], out: (p) => p }, mine: { oar: i === 0, sheet: i === 1 }, frame: { way: (x, z) => [x, z] }, page: { state: { yaw: 0, pitch: 0, stick: null } }, thumbs: {}, keys: new Set(), present: () => [], tells_: () => {}, shownAt: () => [200, 400], offTheFaces: (at) => at, letsGo: () => {} };
    return Object.assign(v, { along: new Along(v), mates: () => all.filter((o) => o !== v).map((o) => ({ said: { me: o.me, how: o.how, at: o.local } })) });
  });
  return all;
}

function arrives(v) {
  const { goesTo } = v;
  v.goesTo = null;
  goesTo?.then();
}

test('of six, the four who neither steer nor hold the sail each find a place, and a thing to do there', { skip }, () => {
  const all = crew(6), idle = all.slice(2);
  for (const v of idle) {
    assert.ok(v.along.settles());
    arrives(v);
  }
  assert.deepEqual(idle.map((v) => v.along.place), [Bow, Bow, Mast, Mast]);
  for (const v of idle) for (const o of all) if (o !== v) assert.ok(Math.hypot(v.local[0] - o.local[0], v.local[2] - o.local[2]) >= Deck$.Elbow);
  for (const v of idle) {
    v.morning = { ring: { offers: () => {} } };
    v.along.offers();
    assert.equal(v.along.offered, v.along.place === Bow ? Mast : Shows);
  }
});

test('two who sat down in one place at the same moment part again, and only one of them moves', { skip }, () => {
  const all = crew(4), [, , a, b] = all;
  a.along.settles();
  b.along.settles();
  arrives(a);
  arrives(b);
  assert.deepEqual(a.local, b.local);
  a.along.parts();
  b.along.parts();
  arrives(a);
  arrives(b);
  assert.ok(Math.hypot(a.local[0] - b.local[0], a.local[2] - b.local[2]) >= Deck$.Elbow);
  assert.deepEqual([a.along.place, b.along.place], [Bow, Bow]);
});

test('a sign goes above whoever\u2019s face it would cover, or below where there is no room above', { skip }, () => {
  const face = { x: 200, y: 400, r: 30 }, covers = ([x, y], f) => Math.abs(f.x - x) < f.r + 30 && y + 62 > f.y - f.r && y - 30 < f.y + f.r;
  for (const faces of [[face], [face, { x: 220, y: 300, r: 24 }], [{ x: 200, y: 130, r: 30 }]]) for (let y = 90; y < 700; y += 10) assert.ok(faces.every((f) => !covers(clearOfFaces([210, y], faces), f)), `${y}`);
  assert.deepEqual(clearOfFaces([300, 400], [face]), [300, 400]);
});

test('a rower who rests still has the oars, and who steers or stands has not', { skip }, () => {
  const all = [{ me: 9, how: 1, works: false, rows: null }, { me: 4, how: 1, works: false, rows: [1, 0, 80] }, { me: 2, how: 1, works: true, rows: null }, { me: 1, how: 0, works: false, rows: null }];
  assert.deepEqual(atTheOars(all).map((s) => s.me), [4, 9]);
});

test('two at the oars pull together also when the one whose page sails her is neither of them', { skip }, () => {
  const rows = [1, 0, 80], crew = [{ rows: null }, { rows }, { rows: [1, 0, 0] }, { rows }];
  assert.equal(secondAtTheOars(crew, true), 2);
  assert.equal(secondAtTheOars(crew, false), 4);
  assert.equal(secondAtTheOars(crew.slice(0, 3), false), -1);
});

test('the sail lets an eye through close behind it, half at the rope, and never at the oar', { skip }, () => {
  assert.ok(seen(0.5, 0) > 0.95);
  assert.equal(seen(0.5, 0, { oar: true }), 0);
  assert.equal(seen(-1.42, 0, { oar: true, sheet: true }), 0);
  assert.ok(seen(-1.42, 0, { sheet: true }) > 0.4);
  assert.equal(seen(1.66, 0), 0, 'at the bow it is behind one');
  assert.equal(seen(0.5, 2.6), 0, 'nor when one looks away');
  assert.equal(seen(0.5, 0, { up: 0.1 }), 0, 'nor when it is down');
});

test('every way out has one reef, straight across it, with a gap a raft goes through', () => {
  assert.equal(reefs.length, 4);
  for (const r of reefs) {
    const end = ends[r.key], far = Math.hypot(end[0] - home[0], end[1] - home[1]), along = [0, 1].map((k) => (end[k] - home[k]) / far);
    assert.ok(over(r, r.at), 'sailed straight she goes over it');
    for (let k = -30; k <= 30; k++) for (const aside of [-3, 0, 3]) assert.ok(!over(r, [r.gap[0] + along[0] * k + along[1] * aside, r.gap[1] + along[1] * k - along[0] * aside]), `${r.key}: the gap is shut`);
    assert.ok(r.all.length <= 12, 'more than the page can draw');
    for (const o of reefs) if (o !== r) assert.ok(Math.hypot(o.at[0] - r.at[0], o.at[1] - r.at[1]) > 150);
    assert.ok(Math.hypot(r.at[0] - home[0], r.at[1] - home[1]) > 250 && Math.hypot(r.at[0] - end[0], r.at[1] - end[1]) > 200, 'far from every harbour');
  }
});

test('an ask to row is read as one, an older page\u2019s mark as a look', { skip }, () => {
  assert.equal(saysOf({ cry: [4, Cries.Row], there: [4, 0, 0, 0] }), 'you row!');
  assert.equal(saysOf({ cry: [3, Cries.Row], there: [4, 0, 0, 0] }), 'look!');
  assert.equal(saysOf({ cry: null, there: [4, 0, 0, 0] }), 'look!');
});

test('the gusts are the same for two pages at the same moment, drift with the wind and keep off the harbours', () => {
  const heads = [home, cay], wind = [-0.57, -0.82], at = cay.map((v, k) => (v + home[k]) / 2), one = puffsNear(at, 5000, wind, heads);
  assert.deepEqual(puffsNear(at, 5000, wind, heads), one);
  assert.ok(one.length >= 2 && one.length <= 4);
  const [x, z, , much] = one.find((p) => p[3] === 1) ?? one[0], later = puffsNear(at, 5003, wind, heads).sort((p, q) => Math.hypot(p[0] - x, p[1] - z) - Math.hypot(q[0] - x, q[1] - z))[0];
  assert.ok(Math.abs(Math.hypot(later[0] - x, later[1] - z) - 6) < 0.01 && (later[0] - x) * wind[0] + (later[1] - z) * wind[1] > 0);
  assert.equal(blowsAt([[x, z, 20, much]], [x, z]), much);
  assert.equal(blowsAt([[x, z, 20, much]], [x + 20, z]), 0);
  for (let t = 0; t < 400; t += 7) for (const [a, b] of puffsNear(home, t * 31, wind, heads)) assert.ok(Math.hypot(a - home[0], b - home[1]) >= Shore && Shore > Round);
});

test('looked for they are never far, left to luck they are seldom met', () => {
  const heads = [home, cay], wind = [-0.57, -0.82];
  let near = 0, met = 0, all = 0;
  for (let way = 0; way < 40; way++) for (let u = 0.2; u < 0.8; u += 0.01) {
    const at = cay.map((v, k) => v + (home[k] - v) * u), puffs = puffsNear(at, way * 977 + u * 200, wind, heads);
    all++;
    if (blowsAt(puffs, at)) met++;
    if (puffs.some(([x, z, , much]) => much > 0.5 && Math.hypot(x - at[0], z - at[1]) < 110)) near++;
  }
  assert.ok(near / all > 0.6 && met / all < 0.12, `${near / all} near, ${met / all} met`);
});

function pace({ tended = false, rows = 0, trims = true, reef = null, blown = 0, hour = 0 }) {
  const a = Aboard$.make(Float32Array.from(crossing.told)), { she } = a, step = 1 / 30;
  she.Lies(...cay, ...home);
  she.boat.time = 31 + hour * 3541;
  she.boat.LayOnSea();
  if (reef) for (const r of reef) she.Reef(...r);
  if (rows) she.boat.step.BreakMast();
  Object.assign(a, { ashore: false, tended, rowsToo: rows > 1 ? 1 : -1 });
  she.blown = blown;
  a.Stands(0, true, 0.6, -1.42, !rows);
  a.Stands(1, true, -0.62, -1.42, false);
  a.Holds(true);
  let from = null, scraped = 0;
  for (let t = 0; t < 75; t += step) {
    a.Say(step);
    const s = a.said, yaw = (Math.atan2(2 * (s[3] * s[5] + s[4] * s[6]), 1 - 2 * (s[3] * s[3] + s[4] * s[4])) * 180) / Math.PI, to = (Math.atan2(home[0] - s[0], home[1] - s[2]) * 180) / Math.PI, off = ((to - yaw + 540) % 360 + 360) % 360 - 180;
    if (t > 40) from ??= [s[0], s[2], t];
    a.steer = Math.max(-1, Math.min(1, (Math.max(-30, Math.min(30, off * 0.9 - s[28] * 45)) - s[16]) / 6));
    a.haul = Math.max(-1, Math.min(1, ((trims ? s[29] : 8) - s[17]) / 4));
    if (rows) a.RowsTo(to, 1);
    a.Pass(step, t);
    scraped += she.scrapes ? step : 0;
  }
  return { by: Math.hypot(a.said[0] - from[0], a.said[2] - from[1]) / (75 - from[2]), scraped };
}

test('two at the sail are plainly faster than one over the hours of a day, but only with it well set', { skip }, () => {
  const over_ = (how) => [0, 3, 6, 9, 12, 15, 18, 21].reduce((sum, hour) => sum + pace({ ...how, hour }).by / 8, 0), alone = over_({}), two = over_({ tended: true });
  assert.ok(alone > 2.6, `alone she makes ${alone}`);
  assert.ok(two > alone * 1.13 && two < alone * 1.4, `${alone} and ${two}`);
  assert.ok(Math.abs(pace({ tended: true, trims: false }).by - pace({ trims: false }).by) < 0.05, 'badly set, a second hand is no help');
});

test('in a gust she runs, with one aboard as with two', { skip }, () => {
  const [still, blown] = [0, 1].map((much) => pace({ blown: much }).by);
  assert.ok(blown > still * 1.15 && blown < still * 1.4, `${still} and ${blown}`);
});

test('two at the oars are plainly faster than one', { skip }, () => {
  const [one, two] = [1, 2].map((rows) => pace({ rows }).by);
  assert.ok(two > one * 1.15, `${one} and ${two}`);
});

test('over a reef she is slow and always comes off', { skip }, () => {
  const at = cay.map((v, k) => v + (home[k] - v) * 0.12), { by, scraped } = pace({ reef: [[...at, 8]] });
  assert.ok(scraped > 4 && scraped < 25, `she scraped ${scraped} s`);
  assert.ok(by > 1.5);
});
