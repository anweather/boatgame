// Who keeps the game's own people when several play, with no browser: a row is packed and read back as it was, what is not sound is refused, one page keeps them and the others follow, whoever comes finds them as they stand, whoever takes one along keeps them, and when the keeper goes the same heir is found on every page. Run: node --test tools/web-game/site/keeping.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync, copyFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import test from 'node:test';

const laid = mkdtempSync(join(tmpdir(), 'keeping-'));
writeFileSync(join(laid, 'package.json'), '{"type":"module"}');
for (const f of ['../../walk-sail/page/folk.js', 'page/keeping.js', '../minds/deeds.js', '../minds/errand.js', '../minds/order.js', '../minds/telling.js', '../minds/steering.js', '../minds/brings.js', '../minds/foul.js', '../minds/hears.js', '../minds/knock.js', '../minds/matters.js', '../minds/regard.js', '../minds/today.js', '../minds/typed.js']) copyFileSync(fileURLToPath(new URL(f, import.meta.url)), join(laid, f.split('/').at(-1)));
const { isFolk, LineLong, LongLine, packed, unpacked } = await import(pathToFileURL(join(laid, 'folk.js')).href), { heirOf, Keeping } = await import(pathToFileURL(join(laid, 'keeping.js')).href), Towns = ['home-village', 'the-cay', 'cap-landing'];

const stood = (more = {}) => ({ is: 0, term: 1, age: 5, s: 12.345, place: 0, home: 0, raft: 0, at: [1320.91, 1.02, 871.6], yaw: 1.234, sits: true, with: 0, who: 4, band: -1, waves: 0, pulls: 0, job: null, to: 0, hauls: false, lamp: 0, strokes: 0, ducks: false, steers: false, rows: null, points: [2, -1.5], act: [3, 2], mast: null, ...more });

class Stood {
  constructor(is = 0) {
    Object.assign(this, { is, mine: false, term: 0, age: 0, heard: null, with: 0, on: null, raft: 0, at: [1320, 1, 871], ready: true });
  }

  keeps(term, by) {
    Object.assign(this, { mine: true, term, age: 0, with: by, at: this.heard?.at ?? this.at, heard: null });
  }

  isTold(h) {
    Object.assign(this, { mine: false, heard: h, term: h.term, with: h.with, raft: h.raft, on: h.raft ? 'raft' : null, at: h.at });
  }

  far() {
    return 3;
  }

  state() {
    return stood({ is: this.is, term: this.term, age: this.age, with: this.with, raft: this.raft, at: this.at });
  }
}

function party(...mes) {
  const pages = mes.map((me) => {
    const voyage = { me, on: null, key: 'home-village', touched: false, raft: 0, others: new Map(), page: { together: { lobby: new Map(), friends: new Map() } } }, hand = new Stood();
    return { me, voyage, hand, there: true, keeping: new Keeping(voyage, [hand], (i) => Towns[i]) };
  });
  return { pages, goes(seconds, dt = 0.1) {
    for (let t = 0; t < seconds; t += dt) for (const p of pages.filter((o) => o.there)) {
      const told = JSON.parse(JSON.stringify(p.keeping.tells(p.talks ?? null, p.comes ?? null)));
      assert.ok(isFolk(told), JSON.stringify(told));
      for (const o of pages) if (o !== p) p.there && o.voyage.others.set(p.me, { said: { me: p.me, on: p.voyage.on, raft: p.voyage.raft, place: p.voyage.key, folk: told }, at: performance.now() / 1000 });
      p.keeping.step(dt);
    }
  }, leaves(p) {
    p.there = false;
    for (const o of pages) o.voyage.others.delete(p.me);
  } };
}

test('a row says where somebody is and what their hands do, and comes back as it was', () => {
  for (const s of [stood(), stood({ raft: 3, at: [0.5, 0.02, -0.35], job: 'steer', steers: true, to: 2, with: 77, band: 5 }), stood({ rows: [1, 845, 100], mast: [2, 1, 5, 100, -200, 300, -400], job: 'mast', ducks: true })]) {
    const row = JSON.parse(JSON.stringify(packed(s)));
    assert.ok(isFolk({ h: [row] }));
    const back = unpacked(row);
    for (const k of Object.keys(s)) typeof s[k] === 'number' ? assert.ok(Math.abs(back[k] - s[k]) < 0.01, k) : k === 'at' || k === 'points' ? s[k].forEach((v, i) => assert.ok(Math.abs(back[k][i] - v) < 0.01, k)) : assert.deepEqual(back[k], s[k], k);
  }
});

test('what is not sound is refused whole', () => {
  const row = packed(stood()), no = (v) => assert.ok(!isFolk(v), JSON.stringify(v)?.slice(0, 80));
  for (const v of [null, 5, {}, { h: 'x' }, { h: [row, row, row] }, { h: [row.slice(1)] }, { h: [row.map(() => 1e12)] }, { h: [], m: '<b>' }, { h: [], c: '<b>' }, { h: [], e: [[1, 'rar', 'say', '', 0, 'x'.repeat(91)]] }, { h: [], e: [[1, 'rar', 'say']] }, { h: [], o: [1, 'rar', 'Haul!', 'mast'] }]) no(v);
  assert.ok(isFolk({ h: [], m: 'rar', e: [[1, 'rar', 'point', 'caps', -400, 'There.']], o: [4, 'rar', 'haul', 'mast'] }));
});

test('one keeps him, and whoever comes finds him as he stands', () => {
  const p = party(50, 20), [a, b] = p.pages;
  b.there = false;
  p.goes(5);
  assert.ok(a.hand.mine);
  a.hand.at = [1339, 1, 875];
  b.there = true;
  p.goes(5);
  assert.ok(a.hand.mine && !b.hand.mine, 'the one who was first keeps him, though the other has the lower number');
  assert.ok(Math.abs(b.hand.at[0] - 1339) < 0.02);
});

test('two who begin at once settle it', () => {
  const p = party(50, 20);
  p.goes(6);
  assert.equal(p.pages.filter((o) => o.hand.mine).length, 1);
});

test('the keeper goes, and he stays as he stood with the one who is with him', () => {
  const p = party(50, 20, 70), [a, b, c] = p.pages;
  b.there = c.there = false;
  p.goes(1);
  b.there = c.there = true;
  Object.assign(a.voyage, { on: 'raft', raft: 3, touched: true });
  Object.assign(c.voyage, { on: 'raft', raft: 3, touched: true });
  Object.assign(a.hand, { on: 'raft', raft: 3, with: a.me, at: [0.5, 0, 0.2] });
  p.goes(5);
  p.leaves(a);
  p.goes(1);
  assert.ok(c.hand.mine && !b.hand.mine, 'the one aboard, not the one ashore');
  assert.equal(c.hand.with, c.me);
  assert.ok(Math.abs(c.hand.at[0] - 0.5) < 0.02 && Math.abs(b.hand.at[0] - 0.5) < 0.02);
});

test('whoever he went with is gone for a moment and comes back: he goes along again', () => {
  const p = party(50, 20), [a, b] = p.pages;
  p.goes(5);
  a.hand.mine || a.hand.keeps(9, 0);
  a.hand.with = a.me;
  p.goes(1);
  p.leaves(a);
  p.goes(1);
  assert.ok(b.hand.mine && b.hand.with === a.me, 'he is waited for');
  a.there = true;
  Object.assign(a.hand, { mine: true });
  p.goes(1);
  assert.ok(a.hand.mine && !b.hand.mine && a.hand.with === a.me);
});

test('left behind where nobody of the keeper is, he goes to whoever is there', () => {
  const p = party(20, 50), [a, b] = p.pages;
  b.there = false;
  p.goes(1);
  b.there = true;
  p.goes(4);
  Object.assign(a.voyage, { key: 'cap-landing' });
  p.goes(3);
  assert.ok(b.hand.mine && !a.hand.mine);
});

test('what he says to one is heard by the others once, and by nobody who comes later', () => {
  const p = party(20, 50, 60), [a, b, c] = p.pages, heard = { b: [], c: [] };
  c.there = false;
  b.keeping.onSaid = (me, e) => heard.b.push(e.say);
  c.keeping.onSaid = (me, e) => heard.c.push(e.say);
  p.goes(4);
  a.keeping.says('rar', 'point', 'caps', 1.2, 'There.');
  p.goes(2);
  assert.deepEqual(heard.b, ['There.']);
  c.there = true;
  p.goes(2);
  assert.deepEqual(heard.c, []);
  const asked = [];
  a.keeping.onAsked = (me, o) => asked.push([me, o.deed, o.with]);
  b.keeping.begs('rar', 'haul', 'line');
  p.goes(1);
  assert.deepEqual(asked, [[50, 'haul', 'line']]);
});

test('three talk with him at once: each hears for whom a line of his was, and who has gone from him is no longer one he turns to', () => {
  const p = party(20, 50, 60), [a, b, c] = p.pages, heard = [];
  c.keeping.onSaid = (me, e) => heard.push([me, e.to, e.say]);
  p.goes(4);
  a.talks = b.talks = 'rar';
  p.goes(1);
  assert.deepEqual(c.keeping.talkersTo('rar'), [20, 50]);
  assert.deepEqual(a.keeping.talkersTo('rar'), [50]);
  a.keeping.says('rar', 'say', '', 0, 'A hen rows better.');
  b.keeping.says('rar', 'say', '', 0, 'North, by the smoke.');
  a.keeping.says('zer', 'say', '', 0, 'Mm.');
  p.goes(1);
  assert.deepEqual(heard, [[20, 20, 'A hen rows better.'], [20, null, 'Mm.'], [50, 50, 'North, by the smoke.']]);
  a.talks = null;
  p.goes(1);
  assert.deepEqual(c.keeping.talkersTo('rar'), [50]);
});

test('every page finds the same heir', () => {
  const all = [{ me: 9, on: null, place: 'home-village' }, { me: 4, on: null, place: 'cap-landing' }, { me: 7, on: 'raft', raft: 2, place: 'home-village' }];
  for (const [s, me] of [[{ raft: 2, place: 'home-village' }, 7], [{ raft: 0, place: 'home-village' }, 9], [{ raft: 0, place: 'cap-landing' }, 4], [{ raft: 5, place: 'home-village' }, 4]]) for (const list of [all, [...all].reverse()]) assert.equal(heirOf(s, list).me, me);
});

test('a long line reaches the friends whole, and an older page, which knows no such thing, gets what it can show', async () => {
  const { Long } = await import(pathToFileURL(join(laid, 'deeds.js')).href), voyage = { me: 1 }, one = new Keeping(voyage, [], (i) => Towns[i]), two = new Keeping({ me: 2 }, [], (i) => Towns[i]), heard = [], hears = () => two.hears({ me: 1, peer: 'p', folk: one.tells('rar') }), long = 'Two gulls watch me row in circles all morning. One says I must be lost. The other says no, nobody gets lost that carefully.';
  two.onSaid = (_, e) => heard.push(e.say);
  assert.equal(LongLine, Long.letters);
  one.says('rar', 'look', 'you', 0, 'Quiet today.');
  hears();
  one.says('rar', 'look', 'you', 0, long);
  hears();
  const { e, l } = one.tells('rar');
  assert.deepEqual(heard, [long]);
  assert.ok(e.every((row) => row[5].length <= LineLong) && l[1] === long && isFolk(one.tells('rar')));
  assert.ok(!isFolk({ ...one.tells('rar'), l: [1, 'x'.repeat(LongLine + 1)] }));
  for (let i = 0; i < 4; i++) one.says('rar', 'look', 'you', 0, `Line ${i}.`);
  hears();
  assert.equal(one.tells('rar').l, undefined);
  assert.deepEqual(heard.slice(1), ['Line 0.', 'Line 1.', 'Line 2.', 'Line 3.']);
});

test('whoever keeps him knows who else is walking up to him, and lets nobody hold him for good', () => {
  const p = party(50, 20, 30), [a, b, c] = p.pages;
  p.goes(5);
  const keeper = p.pages.find((o) => o.hand.mine), others = p.pages.filter((o) => o !== keeper);
  assert.deepEqual(keeper.keeping.comersTo('rar'), []);
  others[0].comes = 'rar';
  others[1].comes = 'zer';
  p.goes(2);
  assert.deepEqual(keeper.keeping.comersTo('rar'), [others[0].me]);
  p.goes(12);
  assert.deepEqual(keeper.keeping.comersTo('rar'), []);
  others[0].comes = null;
  p.goes(1);
  others[0].comes = 'rar';
  p.goes(1);
  assert.deepEqual(keeper.keeping.comersTo('rar'), [others[0].me]);
  assert.ok([a, b, c].filter((o) => o.hand.mine).length === 1);
});
