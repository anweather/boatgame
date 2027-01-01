// The page's raft against the core's own: a minute in the open and half a minute among shoals and posts, every number .NET's to the bit; the frames of the two places against the world; the rules of who has the oar, of the deck and the water beside it; and two pages that keep one raft alike over a bad line. Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { build, here, rules } from './make.mjs';
import { Frame, Pose, turned } from './page/frames.js';
import { Afloat, Drift, Held, Roped, sound } from './page/drift.js';
import { Thumbs } from './page/thumbs.js';
import { judged, two } from './two.mjs';
import { same } from './same.mjs';

const made = existsSync(join(here, 'out/crew.js')), unmade = made ? false : 'the page is not made: node tools/walk-sail/make.mjs', { Crew$, Deck$, HerWord$, LongMast$, OarInHand$, Which$ } = made ? await import('./out/crew.js') : {}, { believedAtSea, steppedOn, toldNow, turnAfter } = made ? await import('./out/mates.js') : {};
const skip = hasNet() ? false : 'no .NET 8 on this machine: the page\'s raft is not held against the core\'s', crossing = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')), close = (a, b, by, what) => a.forEach((v, i) => assert.ok(Math.abs(v - b[i]) < by, `${what}: ${a} is not ${b}`));

test('the page\'s raft sails as the core\'s does, to the bit', { skip }, async () => {
  const file = join(build, 'tested.js');
  rules(file);
  for (const [seconds, ashore] of [[60, false], [30, true]]) {
    const told = await same(seconds, ashore, file);
    assert.equal(told.notTheSame, 0, JSON.stringify(told));
    assert.equal(told.numbers, told.theirs);
    assert.ok(told.sailed > 15, 'she stood still, which proves nothing');
  }
});

test('the two places lie in the world where the game has them', () => {
  const cay = Frame.ofCay(crossing.cay), home = Frame.ofHome();
  close(cay.here(crossing.told[10], crossing.told[11]), [160, 194.4], 0.1, 'the raft off the cay');
  close(home.here(...crossing.home.dockHead), [1339.4, 875.2], 0.1, 'the head of the dock');
  for (const f of [cay, home]) {
    close(f.world(...f.here(12, -34)), [12, -34], 1e-3, 'there and back');
    close(turned([0, 0, 0, 1], f)[2], [f.way(0, 1)[0], 0, f.way(0, 1)[1]], 1e-9, 'which way is north');
    const pose = new Pose([5, 0.2, 9], [0.02, 0.6, -0.03, Math.sqrt(1 - 0.0004 - 0.36 - 0.0009)], f);
    close(pose.in(pose.out([0.4, 1.1, -1.4])), [0.4, 1.1, -1.4], 1e-6, 'on her and back');
  }
});

const by = (x, y) => ({ x, y });

test('one does not walk off her but where one means to, nor through her mast', { skip: unmade }, () => {
  const over = (at) => Deck$.Over(at);
  assert.deepEqual({ ...over(Deck$.Walked(by(0, 0), by(0.1, 0))) }, by(0, 0));
  assert.deepEqual({ ...over(Deck$.Walked(by(1.02, 0), by(0.1, 0))) }, by(1, 0));
  const at = Deck$.Walked(by(0, 1), by(0, 0.3));
  assert.ok(Math.hypot(at.x, at.y - 1.4) > 0.2399);
  let leant = 0;
  for (let t = 0; t < 0.5; t += 0.1) leant = Deck$.Leaning(leant, by(1, 0), 0.1);
  assert.ok(!Deck$.FallsIn(leant), 'a moment at the edge is no fall');
  for (let t = 0; t < 1.2; t += 0.1) leant = Deck$.Leaning(leant, by(1, 0), 0.1);
  assert.ok(Deck$.FallsIn(leant));
});

test('one gets on from beside her, out of the water by one\'s own arms or a friend\'s, and by the rope behind her', { skip: unmade }, () => {
  assert.ok(Deck$.Boards(by(1.7, 0), by(-0.1, 0), 0), 'somebody beside her who walks toward her gets on');
  assert.ok(!Deck$.Boards(by(1.7, 0), by(0.1, 0), 0));
  assert.ok(!Deck$.Boards(by(1.7, 0), by(-0.1, 0), 2.2), 'not from two metres above');
  let held = 0;
  for (let t = 0; t < 1.5; t += 0.1) held = Deck$.Hauls(held, true, by(1.4, 0), 0.1);
  assert.ok(!Deck$.ClimbsOut(held), 'alone it takes a while');
  assert.ok(Deck$.ClimbsOut(held + 0.3));
  for (const swimmer of [by(2.2, 0.5), by(-2.2, 0.5), by(0.2, 3.6), by(-0.4, -3.8), by(-2.4, -3), by(5, -4)]) for (const helper of [by(0.9, 0), by(-0.9, 0), by(0, 1.8), by(Deck$.SeatX, Deck$.SeatZ)]) {
    assert.ok(Deck$.CallsForAHand(swimmer), 'a hand is held out from any side of her');
    let at = helper, held = swimmer, t = 0;
    for (; t < 4 && !Deck$.LiftsOut(at, held, t); t += 0.05) [at, held] = [Deck$.StepsTo(at, swimmer, 0.05), Deck$.Drawn(held, 0.05)];
    assert.ok(t < 2.6, `whoever helps goes to the side the friend is on, and lifts them out: ${t}`);
    assert.ok(Math.abs(at.x) <= Deck$.HalfWide && Math.abs(at.y) <= Deck$.HalfLong, 'and stays aboard');
  }
  assert.ok(Deck$.CallsForAHand(by(1.5, -13)) && Deck$.StillHolds(by(1.5, -18)), 'the rope is thrown to somebody astern, and holds while they fall behind');
  assert.ok(!Deck$.CallsForAHand(by(1.5, -15)), 'somebody far off is sailed to');
  assert.ok(Deck$.HoldsTheRope(by(0.5, -6)) && !Deck$.HoldsTheRope(by(3, -6)) && !Deck$.HoldsTheRope(by(0, -12)));
});

test('one steps across to her when she is tied and lies a little off, but not from farther, nor walking away', { skip: unmade }, () => {
  assert.ok(!Deck$.Boards(by(3.4, 0), by(-0.1, 0), -0.9), 'she lies too far off to be stepped on');
  assert.ok(Deck$.StepsAcross(by(3.4, 0), by(-0.1, 0), -0.9));
  assert.ok(!Deck$.StepsAcross(by(3.4, 0), by(0, 0.1), -0.9), 'past her');
  assert.ok(!Deck$.StepsAcross(by(3.8, 0), by(-0.1, 0), -0.9));
  assert.ok(!Deck$.StepsAcross(by(3.4, 0), by(-0.1, 0), 1.2), 'not up out of the water');
});

test('a look aside at the oar comes back by itself, but not at once', { skip: unmade }, () => {
  let yaw = 0.6;
  for (let t = 0; t < 3; t += 0.1) yaw = Deck$.LooksAhead(yaw, 0, 0, 5, 0.1);
  assert.ok(Math.abs(yaw) < 0.01);
  assert.equal(Deck$.LooksAhead(0.6, 0, 0, 1, 0.1), 0.6);
});

const crew = (me, all, was = Crew$.fresh()) => {
  was.me = me;
  was.Counts();
  for (const [id, aboard, works, sails, term, silent = 0] of all) was.Person(id, aboard, works, sails, term, silent);
  was.Decides();
  return was;
};

test('who took the oar first keeps it, the second gets the rope, one alone has both', { skip: unmade }, () => {
  const alone = crew(7, [[7, true, true, false, 0]]);
  assert.deepEqual([alone.captain, alone.oar, alone.sheet, alone.term], [7, 7, 7, 1]);
  const two = crew(3, [[3, true, true, false, 0], [7, true, true, true, 1]]);
  assert.deepEqual([two.captain, two.oar, two.sheet], [7, 7, 3], 'a lower number does not take the oar from anybody');
  const idle = crew(3, [[3, true, false, false, 0], [7, true, true, true, 1]]);
  assert.deepEqual([idle.oar, idle.sheet], [7, 7]);
});

test('she passes to the other when the one who sails her lets go, falls silent or goes, and to one only', { skip: unmade }, () => {
  const taken = [[3, true, true, false, 1], [7, true, false, true, 1]];
  assert.equal(crew(3, taken).captain, 3);
  assert.equal(crew(3, taken).term, 2);
  assert.equal(crew(7, taken).captain, 7, 'who has let go waits to be told');
  assert.equal(crew(3, [[3, true, true, false, 1], [7, true, true, true, 1, 2.1]]).captain, 7, 'two seconds of silence are not a farewell');
  assert.equal(crew(3, [[3, true, true, false, 1], [7, true, true, true, 1, 4]]).captain, 3);
  assert.equal(crew(3, [[3, true, false, false, 1]]).captain, 3);
  const both = [[3, true, true, true, 2], [7, true, true, true, 2]];
  assert.deepEqual([crew(3, both).captain, crew(7, both).captain], [3, 3], 'two that took her at once agree');
  assert.equal(crew(9, [[9, false, false, false, 0], [7, true, false, false, 1]]).captain, 0, 'nobody ashore takes her from somebody aboard');
});

test('which raft is one\'s own', { skip: unmade }, () => {
  assert.equal(Which$.Of(true, true, 0, 5), Which$.Stays);
  assert.equal(Which$.Of(false, false, 20, 12), Which$.Joins);
  assert.equal(Which$.Of(false, true, 90, 1e9), Which$.Fresh);
  assert.equal(Which$.Of(false, true, 20, 30), Which$.Stays);
});

test('who steps on just after a friend is on the friend\'s raft, though nobody has said yet where she lies', { skip: unmade }, () => {
  const mia = { said: { me: 7, on: 'raft', raft: 3, turn: 1, place: 'the-cay', her: null } }, joe = { said: { me: 2, on: null, raft: 0, turn: 0, place: 'the-cay', her: null } };
  assert.equal(steppedOn([joe, mia], 'the-cay', new Set()), 3);
  assert.equal(steppedOn([joe], 'the-cay', new Set()), 0, 'the first has a raft of their own');
  assert.equal(steppedOn([mia], 'home-village', new Set()), 0, 'she is somewhere else');
  assert.equal(steppedOn([mia], 'the-cay', new Set([3])), 0, 'one that was told of lies where she was told to lie');
  const told = toldNow(new Set(), [{ said: { raft: 3, her: [1] } }]);
  assert.deepEqual([...toldNow(told, [mia])], [3], 'also while nobody tells of her for a moment');
  assert.deepEqual([...toldNow(told, [joe])], [], 'a number nobody uses any more may be another raft\'s');
});

test('whoever gets on has the turn after everybody\'s, also those not heard of just now, so that nobody is put off for one who came later', { skip: unmade }, () => {
  const of = (me, turn, raft = 1, on = 'raft') => ({ said: { me, turn, raft, on } });
  assert.equal(turnAfter([], 1), 1);
  assert.equal(turnAfter([of(9, 1), of(4, 2), of(5, 6), of(6, 8, 2), of(7, 9, 1, 'sea')], 1), 7);
  assert.equal(turnAfter([of(9, undefined), of(4, 2)], 1), 3, 'one of the game\'s own people has none');
});

test('nothing that arrives is believed unless it is whole numbers in their bounds', { skip: unmade }, () => {
  const her = [31000, 538891, 100, 867200, 0, -9537, 0, 0, 0, 0, 0, 0, 0, 0, 0, 450, 0, 0, 0, 1, 0, -1, 0, 0, 0, 0], good = { me: 5, raft: 1, term: 1, her, s: 4, who: 2, waves: 0, aboard: [60, -142, 0, 0, 1, 1, 450, 0] };
  assert.equal(her.length, HerWord$.Long);
  const b = believedAtSea(good);
  assert.deepEqual([b.on, b.raft, b.works, b.sheet, b.her.length], ['raft', 1, true, 45, HerWord$.Long]);
  for (const [at, wrong] of [[0, -1], [1, 1e9], [4, 20000], [7, 1e6], [15, 2000], [19, 33], [3, 0.5], [2, NaN], [5, '1']]) {
    const bent = [...her];
    bent[at] = wrong;
    assert.equal(believedAtSea({ ...good, her: bent }).her, null, `${at}: ${wrong}`);
  }
  assert.equal(believedAtSea({ ...good, her: her.slice(1) }).her, null);
  for (const wrong of [{ aboard: [900, 0, 0, 0, 0, 0, -1, 0] }, { aboard: 'here' }, { who: 99 }, { s: Infinity }]) assert.equal(believedAtSea({ ...good, ...wrong }).on, null);
  assert.equal(believedAtSea({ ...good, me: 0 }), null);
  assert.equal(believedAtSea(null), null);
});

test('a thumb pushes as far as it is slid, and a key all the way', () => {
  const t = new Thumbs();
  assert.deepEqual(t.pushed(new Set(['KeyD', 'KeyS'])), { steer: 1, haul: -1 });
  t.oar = { x0: 100, y0: 100, x: 104, y: 100 };
  assert.equal(t.pushed(new Set()).steer, 0, 'a thumb that only rests does not steer');
  t.oar.x = 60;
  assert.ok(t.pushed(new Set()).steer < -0.5);
  t.sheet = { x0: 300, y0: 500, x: 300, y: 440 };
  assert.ok(t.pushed(new Set()).haul > 0.9, 'up lets the sail out');
});

test('the oar is where the thumb is, and trails back amidships when it is let go', { skip: unmade }, () => {
  const t = new Thumbs(false, (thumb, oar) => OarInHand$.Push(thumb, oar), (oar, spin, off) => OarInHand$.Trails(oar, spin, off)), none = new Set();
  let oar = 0;
  const goes = () => {
    for (let i = 0; i < 90; i++) oar += Math.max(-1, Math.min(1, t.pushed(none, oar).steer)) * 1.5;
    return oar;
  };
  t.oar = { x0: 100, y0: 600, x: 137, y: 600 };
  assert.ok(Math.abs(goes() - 17.5) < 1, `half way over the oar is at ${oar}`);
  t.oar.x = 0;
  assert.ok(Math.abs(goes() + 35) < 1, `all the way over it is at ${oar}`);
  t.oar = null;
  assert.ok(Math.abs(goes()) < 1, `let go it is at ${oar}`);
  assert.ok(t.pushed(none, 0, 0.3).steer < -0.9 && t.pushed(none, 0, -0.3).steer > 0.9, 'let go while she swings, it meets the swing');
  t.pushed(none, 0, 0, 0);
  assert.ok(t.pushed(none, 0, 0, 0.1).steer < -0.9 && t.pushed(none, 0, 0, -0.1).steer > 0.9, 'let go, she is held on the way she was left pointing');
  assert.equal(t.pushed(new Set(['KeyD']), 0).steer, 1);
  assert.equal(t.pushed(none, 20).steer, 0, 'a key leaves the oar where it is, as in the game');
});

test('what drifts by is the same for everybody: the later change is believed, and nothing that is no thing', () => {
  const mine = new Drift(), theirs = new Drift();
  mine.sets(0, Afloat, 100, 200);
  theirs.hears(mine.tells(true));
  theirs.ropes(theirs.all.get(0), 7);
  mine.hears(theirs.tells());
  assert.equal(mine.of(7).k, 0);
  theirs.hears([0, 1, Afloat, 5, 5, 0, 0]);
  assert.equal(theirs.all.get(0).is, Roped, 'an older word undid a newer one');
  theirs.step(2, 7, () => true);
  assert.equal(theirs.of(7).is, Held);
  theirs.throws(7, 3, 4, 9);
  mine.hears(theirs.tells());
  mine.step(1, 9, () => true);
  assert.equal(mine.of(9).is, Held, 'who is thrown to does not catch');
  assert.ok(sound(mine.tells(true)));
  for (const highest of [1, 2_000_000_001, 2 ** 31 - 2, 2 ** 31 - 1]) {
    const one = new Drift();
    one.sets(0, Afloat, 1000, 1000);
    one.ropes(one.all.get(0), highest);
    assert.ok(sound(one.tells()), `what ${highest} hauls in is seen by the others, whatever number one was given`);
  }
  for (const wrong of [[1, 2, 3], [9, 1, 0, 0, 0, 0, 0], [0, 1, 7, 0, 0, 0, 0], [0, 1, 0, 0.5, 0, 0, 0], 'x']) assert.equal(sound(wrong), false);
});

test('the long mast is dragged by one, carried by two as far apart as it is long, and laid when it is over its crutches', { skip: unmade }, () => {
  const far = (a, b) => Math.hypot(a.x - b.x, a.y - b.y), P = (x, y) => ({ x, y });
  let hand = P(0, 0), end = P(-4.4, 0);
  for (let i = 0; i < 80; i++) end = LongMast$.Drags((hand = P(0, i * 0.1)), end);
  assert.ok(Math.abs(far(hand, end) - LongMast$.Long) < 1e-3 && end.y > hand.y - 4.5 && Math.abs(end.x) < 1.5, 'its other end trails behind');
  assert.ok(far(LongMast$.HeldBy(P(0, 0), P(5, 0)), LongMast$.HeldBy(P(5, 0), P(0, 0))) - LongMast$.Long < 1e-3);
  assert.ok(far(LongMast$.Keeps(P(20, 0), P(0, 0)), P(0, 0)) < 7, 'nobody walks off with an end of it');
  assert.ok(LongMast$.Pace(false) > LongMast$.Pace(true) * 1.5, 'two are quicker');
  assert.equal(LongMast$.OnItsCrutches(P(-2, 1), P(2, 1), P(0, 0)), true);
  assert.equal(LongMast$.OnItsCrutches(P(8, 1), P(12, 1), P(0, 0)), false);
});

test('whoever is walked by a tap gets there on a slow phone too: the walk is over after so many steps and not after so many seconds', { skip: unmade }, async () => {
  const { LongMast } = await import('./out/longmast.js'), walks = (strode) => {
    const all = { walking: 45, cheer: 0, at: [0, 0], voyage: { paced: (dt) => Math.min(dt, strode), walksOn: () => {}, ownWay: false, on: null }, walksRound: () => {}, held: true, ready: false }, m = Object.create(LongMast.prototype, Object.fromEntries(Object.entries(all).map(([k, value]) => [k, { value, writable: true }])));
    for (let i = 0; i < 300; i++) m.goes(0.2);
    return m.walking;
  };
  assert.equal(walks(0.2), 0, 'a minute is long enough for whoever walks as fast as they should');
  assert.ok(walks(0.05) > 29, 'five pictures a second are a quarter of the way');
});

const voyages = async () => {
  const nobody = { append: () => {}, appendChild: (e) => e, addEventListener: () => {}, getElementById: () => null, querySelector: () => null };
  Object.assign(globalThis, { innerWidth: 390, innerHeight: 844, location: { hash: '', pathname: '/' }, document: { ...nobody, body: nobody, createElement: () => ({ ...nobody, style: {}, classList: {} }) }, matchMedia: () => ({ matches: false }) });
  return import('./out/voyage.js');
};

test('the raft waits for a friend ashore whose page stands still for some seconds, and leaves once the friend is aboard or has been silent for long', { skip: unmade }, async () => {
  const { Voyage } = await voyages(), joe = { said: { me: 5 } }, raft = (now, ashore, aboard = []) => Object.assign(now, { ashore: () => ashore, mates: () => aboard }), v = { clock: 100 }, awaits = () => Voyage.prototype.awaits.call(v);
  assert.equal((raft(v, []), awaits()), false, 'nobody was there');
  assert.equal((raft(v, [joe]), awaits()), true);
  v.clock = 106;
  assert.equal((raft(v, []), awaits()), true, 'silent for six seconds');
  assert.equal((raft(v, [], [joe]), awaits()), false, 'aboard');
  v.clock = 111;
  assert.equal((raft(v, []), awaits()), false, 'gone');
});

test('whoever has no place on a raft that sails is at the rope behind her, and not in the water beside her', { skip: unmade }, async () => {
  const { Voyage } = await voyages(), put = (cameFrom) => {
    const does = [];
    Voyage.prototype.losesPlace.call({ cameFrom, key: 'the-cay', local: [0, 0, 0], pose: { out: () => [10, 0, 10] }, here: { body: { set: () => {} } }, trails: () => does.push('trails'), leaves: () => does.push('ashore'), falls: () => does.push('falls'), crowded: () => {} });
    return does.join();
  };
  assert.equal(put({ key: 'the-cay', at: [11, 0, 12] }), 'ashore');
  for (const from of [null, { key: 'the-cay', at: null }, { key: 'the-cay', at: [60, 0, 60] }, { key: 'home-village', at: [11, 0, 12] }]) assert.equal(put(from), 'trails', JSON.stringify(from));
});

test('whoever holds the rope still has it after the page stood still while she sailed on', { skip: unmade }, async () => {
  const { Voyage } = await voyages(), lies = (z) => ({ at: [0, 0, z], in: ([x, y, w]) => [x, y, w - z], out: ([x, y, w]) => [x, y, w + z] }), has = (k, value) => ({ [k]: { value, writable: true } });
  const swimmer = Object.create(Voyage.prototype, { ...has('on', 'sea'), ...has('raft', 1), ...has('touched', true), ...has('sea', [0.3, -4.6]), ...has('goes', [0, 2]), ...has('held', 0), ...has('clock', 9), ...has('towed', 0), ...has('key', 'the-cay'), ...has('others', new Map()), ...has('row', new Float32Array(40)), ...has('pose', lies(0)), ...has('isFull', true), ...has('crowded', () => {}), ...has('says', () => {}), ...has('rope', null), ...has('washes', () => assert.fail('washed up')), ...has('headOf', () => [500, 500]), ...has('here', { key: 'the-cay', town: { heightAt: () => -20, facts: { water: 0 } } }), ...has('frame', { here: (x, z) => [x, z], world: (x, z) => [x, z], wayOut: (x, z) => [x, z] }) });
  swimmer.swims(0.05, 0, 0);
  assert.ok(swimmer.rope, 'she has hold of it');
  swimmer.pose = lies(12);
  swimmer.swims(0.2, 0, 0);
  assert.ok(Deck$.HoldsTheRope({ x: swimmer.sea[0], y: swimmer.sea[1] - 12 }), `${swimmer.sea[1] - 12} m along her`);
  swimmer.pose = lies(12.1);
  for (let i = 0; i < 60; i++) swimmer.swims(0.05, 1, 0);
  assert.equal(swimmer.rope, null, 'and lets go of it by swimming away');
});

test('a page whose sea has run ahead of the one that sails her waits for it, in seconds', { skip }, async () => {
  const file = join(build, 'ahead-tested.js');
  rules(file);
  const { Aboard$ } = await import(pathToFileURL(file)), make = () => Aboard$.make(Float32Array.from(crossing.told)), sails = make(), follows = make();
  follows.she.boat.time += 5;
  follows.Follows(true);
  let apart = 5;
  for (let i = 0; i < 9 * 20; i++) {
    sails.Pass(0.05, i * 0.05);
    if (i % 2) follows.Hears(sails.Word(), i * 0.05);
    follows.Pass(0.05, i * 0.05);
    apart = follows.she.boat.time - sails.she.boat.time;
  }
  assert.ok(Math.abs(apart) < 1, `after nine seconds it is still ${apart.toFixed(1)} s ahead`);
  for (let i = 0; i < 16 * 20; i++) {
    const now = 9 + 5 + i * 0.05;
    sails.Pass(0.05, now);
    if (i % 2) follows.Hears(sails.Word(), now);
    follows.Pass(i ? 0.05 : 5.05, now);
    apart = follows.she.boat.time - sails.she.boat.time;
  }
  assert.ok(Math.abs(apart) < 1, `after the other stood still for five seconds it is ${apart.toFixed(1)} s ahead`);
});

test('two pages have her alike over a line that is late, loses words and stops, and nobody sees the oar change hands', { skip }, () => {
  const at = (rows, from, to) => rows.filter((r) => r[0] >= from && r[0] < to), rows = two({ seconds: 66, stops: 30, swaps: 45 }), usual = judged(at(rows, 8, 30)), whole = judged(rows, 8);
  assert.ok(usual.apartWorst < 0.03 && usual.upWorst < 0.02 && usual.turnWorst < 1, JSON.stringify(usual));
  assert.ok(whole.apartWorst < 0.1 && whole.upWorst < 0.04 && whole.turnWorst < 6, JSON.stringify(whole));
  assert.ok(whole.jerkOfTheOther.mm < 8 && whole.jerkOfTheOneWhoSails.mm < 12, JSON.stringify(whole));
  assert.deepEqual(whole.captains.split(' ').filter((c) => c === '11/11' || c === '22/22'), ['11/11', '22/22']);
  const bad = judged(two({ seconds: 50, late: 0.3, lost: 0.3, stops: 25, swaps: 36 }), 10);
  assert.ok(bad.apartWorst < 0.15 && bad.turnWorst < 6, JSON.stringify(bad));
  const gone = two({ seconds: 40, stops: 0, swaps: 100, gone: 20 }), after = at(gone, 24, 40);
  assert.ok(after.every((r) => r[13] === 22), 'the other sails her on');
});

test('the wind turns once she has lain where it brought her, and the sea goes down and comes back with it', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'tested.js'))), a = Aboard$.make(Float32Array.from(crossing.told)), [hx, hz] = crossing.home.dockHead, high = [];
  a.she.Lies(...crossing.told.slice(10, 12).map(Math.fround), Math.fround(hx), Math.fround(hz));
  a.she.Put(Math.fround(hx + 5), Math.fround(hz), 0);
  a.she.TiedAt(Math.fround(hx + 3), Math.fround(hz), 1.5, false);
  const before = a.she.weather.windToward.x, seen = [];
  for (let i = 0; i < 60 * 60; i++) {
    a.Pass(1 / 60, i / 60);
    if (i % 6 === 0) seen.push([i / 60, a.she.share, a.she.weather.windToward.x, a.she.SeaAt(Math.fround(hx + 40), Math.fround(hz))]);
  }
  const turn = seen.findIndex((r) => r[2] !== before), swell = (from, to) => Math.max(...seen.slice(from, to).map((r) => Math.abs(r[3])));
  assert.ok(turn > 0, 'it turned');
  assert.equal(seen.at(-1)[2], -before);
  assert.equal(seen.at(-1)[1], 1);
  assert.ok(seen[turn][1] < 0.05, 'while there was next to none');
  assert.ok(swell(turn - 10, turn + 10) < 0.2 * swell(0, 80), 'and the sea lay down');
});

test('the far island knows how far it is drawn', { skip: unmade }, async () => {
  globalThis.WebGLProgram ??= class {};
  const gl = new Proxy({}, { get: (_, k) => (k === 'kin' || k === 'made' ? undefined : k === 'getUniformLocation' ? () => null : k === 'getProgramParameter' ? (_p, what) => (what === 'ACTIVE_UNIFORMS' ? 0 : true) : /^[A-Z_0-9]+$/.test(String(k)) ? k : () => ({})), set: () => true });
  const [{ FarIsle }, { Reach }] = await Promise.all(['farisle', 'afar'].map((f) => import(`./out/${f}.js`)));
  const isle = new FarIsle(gl, { at: new Float32Array(9), tint: new Uint8Array(9) });
  assert.equal(isle.v.reach, Reach);
});
