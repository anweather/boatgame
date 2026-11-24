// The combat prototype's rules: the same seed plays the same; a slow touch harms nothing and a full swing knocks down; the knocked down are helped up in 2 s or come to in 30; players' swings never harm players unless the host allows; a ram holes by its speed; a fight's holes never outrun a whole crew bailing; reading the signs never ends worse than hunting; the bow gun turns a serpent away; damp wood slows a fire and soaked wood stops it; cannons make the ship slower, load faster with two hands than one, and neither the light nor the gunned fitting always wins.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { ashore, atBoat, raiders, ram, bilge, deck, sailor, hit, rise, up, looks, blow, fitted, Boats, Bail, Cannon, Marks } from './fight.js';

const seeds = Array.from({ length: 60 }, (_, i) => i + 1);

test('the same seed plays the same', () => {
  assert.deepEqual(ashore({ hunter: 'cat', kit: 'torch', n: 2, mode: 'heedless', seed: 7 }), ashore({ hunter: 'cat', kit: 'torch', n: 2, mode: 'heedless', seed: 7 }));
  assert.deepEqual(raiders({ raider: 'ship', boat: 'canoe', n: 3, seed: 9 }), raiders({ raider: 'ship', boat: 'canoe', n: 3, seed: 9 }));
  assert.deepEqual(atBoat({ creature: 'serpent', boat: 'canoe', n: 2, mode: 'fights', seed: 3 }), atBoat({ creature: 'serpent', boat: 'canoe', n: 2, mode: 'fights', seed: 3 }));
  assert.deepEqual(deck({ boat: 'ship', wet: 1, buckets: 2 }), deck({ boat: 'ship', wet: 1, buckets: 2 }));
});

test('a slow touch harms nothing; a full swing of an oar knocks a sailor down', () => {
  const s = sailor(0, 'oar', 1);
  assert.equal(hit(s, blow(3.5, 3), 0), 'nothing');
  assert.equal(looks(s), 'well');
  assert.equal(hit(s, blow(3.5, 12), 0), 'knocked down');
  assert.equal(up(s), false);
});

test('bruises add up: limping, then a hand hangs and lets go, then down', () => {
  const s = sailor(0, 'spear+torch', 1);
  hit(s, 100, 0);
  assert.equal(looks(s), 'well');
  hit(s, 100, 1);
  assert.equal(looks(s), 'limping');
  hit(s, 100, 2);
  assert.equal(looks(s), 'a hand hangs');
  assert.deepEqual(s.hands, ['torch']);
  hit(s, 100, 3);
  assert.equal(looks(s), 'knocked down');
});

test('a crewmate helps a sailor up in 2 s; alone they come to in 30 s', () => {
  const a = sailor(0, 'oar', 1), b = sailor(1, 'oar', 1);
  hit(a, Marks.down, 0);
  for (let t = 0; t <= 2; t++) rise([a, b], t);
  assert.equal(up(a), true);
  const c = sailor(0, 'oar', 1);
  hit(c, Marks.down, 0);
  for (let t = 0; t < 30; t++) rise([c], t);
  assert.equal(up(c), false);
  rise([c], 30);
  assert.equal(up(c), true);
});

test('alone a sailor met by a bear is beaten; two with oars are not', () => {
  const one = seeds.map(seed => ashore({ hunter: 'bear', kit: 'oar', n: 1, mode: 'hunts', seed }));
  const two = seeds.map(seed => ashore({ hunter: 'bear', kit: 'oar', n: 2, mode: 'hunts', seed }));
  assert.ok(one.filter(r => r.beaten).length > 50);
  assert.equal(two.filter(r => r.beaten).length, 0);
});

test('players never harm players unless the host turns it on', () => {
  const off = seeds.map(seed => ashore({ hunter: 'bear', kit: 'oar', n: 4, mode: 'hunts', seed }));
  const on = seeds.map(seed => ashore({ hunter: 'bear', kit: 'oar', n: 4, mode: 'hunts', seed, host: { pvp: true } }));
  assert.ok(off.reduce((a, r) => a + r.friendly, 0) > 0);
  assert.equal(off.reduce((a, r) => a + r.friendlyDowns, 0), 0);
  assert.ok(on.reduce((a, r) => a + r.friendlyDowns, 0) > 0);
});

test('reading the signs never ends with more harm than hunting the hunter', () => {
  const harm = r => (r.beaten ? 4 : 0) + r.downs + r.lost * 2;
  for (const hunter of ['bear', 'cat', 'griffin']) for (const kit of ['nothing', 'torch', 'oar']) for (const n of [1, 2, 4]) for (const seed of seeds.slice(0, 20)) {
    assert.ok(harm(ashore({ hunter, kit, n, mode: 'reads', seed })) <= harm(ashore({ hunter, kit, n, mode: 'hunts', seed })), `${hunter} ${kit} ${n} ${seed}`);
  }
});

test('the ship ramming a canoe beam-on holes it at 3 m/s and not at 0.5', () => {
  const ship = { kg: Boats.ship.kg + 320 }, canoe = { kg: Boats.canoe.kg + 160 };
  assert.ok(ram(ship, canoe, 3, true).holed > 1);
  assert.equal(ram(ship, canoe, 0.5, true).holed, 0);
  assert.ok(ram(ship, canoe, 3, true, 2).holed < ram(ship, canoe, 3, true).holed);
});

test('a fight never sinks a boat its whole crew is bailing', () => {
  for (const boat of ['canoe', 'ship']) for (const n of [1, 2, 4]) {
    const r = bilge({ boat, holes: [12, 12, 3], bailers: n, cap: true, seconds: 1800 });
    assert.equal(r.full, false, `${boat} ${n}`);
  }
  assert.equal(bilge({ boat: 'canoe', holes: [12], bailers: 1, cap: false }).full, true);
  assert.ok(Bail.capShare < 1);
});

test('a raider ship boards a ship that heaves to; the ship outruns it at the horn', () => {
  for (const seed of seeds.slice(0, 20)) {
    assert.equal(raiders({ raider: 'ship', boat: 'ship', n: 4, seed }).boarded, true);
    assert.match(raiders({ raider: 'ship', boat: 'ship', n: 4, mode: 'turn', seed }).result, /got away/);
  }
});

test('the bow harpoon gun turns a serpent away before it seizes the ship', () => {
  const g = atBoat({ creature: 'serpent', boat: 'ship', n: 2, mode: 'fights', gun: true });
  const h = atBoat({ creature: 'serpent', boat: 'ship', n: 2, mode: 'fights', gun: false });
  assert.equal(g.shipped, 0);
  assert.ok(h.shipped > 0);
  assert.ok(g.towed > 0);
});

test('damp wood slows a fire and soaked wood does not catch', () => {
  const dry = deck({ boat: 'canoe', wet: 0, buckets: 0 }), damp = deck({ boat: 'canoe', wet: 1, buckets: 0 }), soaked = deck({ boat: 'canoe', wet: 3, buckets: 0 });
  assert.ok(damp.outAt > dry.outAt);
  assert.equal(soaked.charred, 1);
  assert.ok(deck({ boat: 'ship', wet: 1, buckets: 2 }).charred < deck({ boat: 'ship', wet: 1, buckets: 1 }).charred);
});

test('cannons make the ship heavier and slower; four at 400 kg cost about a third of a metre a second', () => {
  const f = fitted(4);
  assert.equal(f.kg, Boats.ship.kg + 4 * Cannon.kg);
  assert.ok(f.lost > 0.3 && f.lost < 0.4, `${f.lost}`);
  assert.equal(fitted(0).lost, 0);
});

test('neither fitting always wins: light is safer for two alone, cannons win the fight for four with two hired hands', () => {
  const beaten = rs => rs.filter(r => /beaten/.test(r.result)).length;
  const lightRun = seeds.map(seed => raiders({ raider: 'ship', n: 2, guns: 0, mode: 'turn', seed }));
  const gunsRun = seeds.map(seed => raiders({ raider: 'ship', n: 2, guns: 4, mode: 'turn', seed }));
  assert.ok(beaten(lightRun) < beaten(gunsRun), `${beaten(lightRun)} ${beaten(gunsRun)}`);
  const lightFight = seeds.map(seed => raiders({ raider: 'ship', n: 4, hired: 2, guns: 0, mode: 'fight', seed }));
  const gunsFight = seeds.map(seed => raiders({ raider: 'ship', n: 4, hired: 2, guns: 4, mode: 'fight', seed }));
  assert.ok(beaten(gunsFight) < beaten(lightFight) / 2, `${beaten(gunsFight)} ${beaten(lightFight)}`);
});

test('one sailor loads a cannon alone, slower than two, and fires it: a solo crew mans a gun', () => {
  assert.ok(Cannon.reloadAlone > Cannon.reload);
  assert.equal(raiders({ raider: 'ship', n: 1, guns: 4, mode: 'fight', seed: 1 }).manned, 1);
  assert.equal(raiders({ raider: 'ship', n: 4, guns: 4, mode: 'fight', seed: 1 }).manned, 2);
  const solo = seeds.map(seed => raiders({ raider: 'ship', n: 1, guns: 4, mode: 'fight', seed }));
  assert.ok(solo.some(r => /drove/.test(r.result)) && solo.some(r => /beaten/.test(r.result)));
  assert.ok(solo.every(r => r.shots >= 2));
});
