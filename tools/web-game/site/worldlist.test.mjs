// The browser's own list of worlds and the way back into one, with no browser: twelve at the most, a key of its own for each, names and signs that tell worlds apart, what is said of one that is played, old, near its end or gone, where one goes in again, and that what is remembered here and on the server becomes one. Run: node --test tools/web-game/site/worldlist.test.mjs
import assert from 'node:assert/strict';
import { copyFileSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import test from 'node:test';

const kept = new Map(), laid = mkdtempSync(join(tmpdir(), 'worldlist-')), at = (f) => fileURLToPath(new URL(f, import.meta.url));
globalThis.localStorage = { getItem: (k) => kept.get(k) ?? null, setItem: (k, v) => kept.set(k, v), removeItem: (k) => kept.delete(k) };
writeFileSync(join(laid, 'package.json'), '{"type":"module"}');
for (const f of ['page/worldlist.js', 'page/comeback.js', 'page/stood.js', '../../walk-page/page/says.js', '../../walk-sail/page/folk.js']) copyFileSync(at(f), join(laid, f.split('/').at(-1)));
writeFileSync(join(laid, 'ports.js'), "export const portOf = (key) => ({ 'cap-landing': { head: [777.7, 159.4] }, 'salt-quarter': { head: [760.8, 544.1] } })[key] ?? null;\n");
const list = await import(pathToFileURL(join(laid, 'worldlist.js')).href), { folkBack, isWhole, wayBack } = await import(pathToFileURL(join(laid, 'comeback.js')).href), { packed } = await import(pathToFileURL(join(laid, 'folk.js')).href);
const Day = 86400e3, Now = new Date(2026, 11, 31, 15).getTime(), told = (more = {}) => ({ sea: 1, name: '', played: Now - Day, seen: Now - Day, days: 89, hour: 500, gone: 100, mine: { place: 'home-village', on: 0 }, crew: [], more: 0, ...more }), Signs = '34679CDFHJKMNPQRTVWXY', code = (n) => Array.from({ length: 6 }, (_, i) => Signs[Math.floor(n / 21 ** i) % 21]).join('');

test('twelve at the most, each with a key of its own, the last played first, and one that is known keeps its key', () => {
  kept.clear();
  const all = Array.from({ length: 12 }, (_, i) => list.takes(code(i), null, i));
  assert.equal(new Set(all.map((w) => w.key)).size, 12);
  assert.equal(list.takes(code(12)), null);
  assert.equal(list.takes(code(3), null, 99).key, all[3].key);
  assert.equal(list.listed()[0].code, code(3));
  list.forgets(code(3));
  assert.ok(list.takes(code(12)));
  kept.set('worlds', '{"no":1}');
  assert.deepEqual(list.listed(), []);
  kept.set('worlds', JSON.stringify([{ code: '../..x', key: 'x' }, { code: code(1), key: '0'.repeat(32) }]));
  assert.equal(list.listed().length, 1);
});

test('a world that never lasted is not mourned, one that did is', async () => {
  kept.clear();
  for (const i of [1, 2, 3]) list.takes(code(i));
  list.lasts(code(2));
  globalThis.fetch = async () => ({ ok: true, status: 200, json: async () => ({ all: list.listed().map((w) => (w.code === code(3) ? told() : null)) }) });
  assert.equal(await list.asks('/'), true);
  assert.deepEqual(list.listed().map((w) => [w.code, !!w.gone]), [[code(3), false], [code(2), true]]);
  globalThis.fetch = async () => {
    throw new Error('no line');
  };
  assert.equal(await list.asks('/'), false);
  assert.equal(list.listed().length, 2);
});

test('a memory that keeps nothing gives no list and no error', () => {
  const real = globalThis.localStorage, no = () => {
    throw new Error('no');
  };
  globalThis.localStorage = { getItem: no, setItem: no, removeItem: no };
  assert.deepEqual([list.listed(), list.takes(code(1))], [[], null]);
  globalThis.localStorage = real;
});

test('worlds of one list hardly ever look or sound alike', () => {
  const some = Array.from({ length: 2000 }, (_, i) => code(i * 7919));
  assert.ok(new Set(some.map(list.ownName)).size > 500);
  assert.ok(new Set(some.map((c) => /<path d="M34 7[^>]*>.*?<path d="M33 5/.exec(list.signOf({ code: c }))[0])).size > 120);
  assert.equal(list.nameOf({ code: code(1), told: { name: 'Two Gulls' } }), 'Two Gulls');
  assert.equal(list.nameOf({ code: code(1), told: { name: 'foul' } }, () => true), list.ownName(code(1)));
});

test('what is said of a world: who is there now, who else, when, and its end when it is near', () => {
  const say = (more, w = {}) => list.linesOf({ code: code(1), told: told(more), ...w }, { now: Now });
  assert.deepEqual([say().who, say().when, say().mine], ['No one else has joined yet', 'Last played yesterday', 'You were in the home village']);
  assert.equal(say({ crew: [{ name: 'Ann', who: 1, here: { place: 'cap-landing', on: 0 } }, { name: 'Bo', who: 2 }] }).here, 'Ann is playing now, in the mushroom town');
  assert.equal(say({ crew: [{ name: 'Ann', here: {} }, { name: 'Bo', here: { place: 'the-cay', on: 1 } }] }).here, 'Ann and Bo are playing now');
  assert.equal(say({ crew: ['Ann', 'Bo', 'Cy', 'Di'].map((name) => ({ name })), more: 2 }).who, 'With Ann, Bo, Cy and 3 more');
  assert.match(say({ played: Now - 80 * Day, days: 10 }).when, /Deleted in 10 days if no one plays$/);
  assert.match(say({ days: 1 }).when, /1 day if/);
  assert.equal(say({ mine: { place: 'home-village', on: 1, with: 'rar' } }).mine, 'You were on the raft with Rar');
  assert.equal(say({}, { gone: true }).who, 'This world no longer exists.');
  for (const [ago, is] of [[60e3, 'less than an hour ago'], [5 * 3600e3, 'earlier today'], [Day, 'yesterday'], [6 * Day, '6 days ago'], [21 * Day, '3 weeks ago'], [75 * Day, '3 months ago']]) assert.equal(list.whenOf(Now - ago, Now), is);
});

test('friends who are not here now are named, and nobody twice', () => {
  const w = { told: told({ crew: ['Ann', 'Bo', 'Bo', '', 'Cy'].map((name) => ({ name })) }) };
  assert.equal(list.awayOf(w, ['Cy']), 'Ann and Bo are offline.');
  assert.equal(list.awayOf(w, ['Ann', 'Bo', 'Cy']), '');
  assert.equal(list.awayOf(null), '');
});

test('the word for another phone is read however it is typed, and nothing else is one', () => {
  for (const w of ['#N64T9XWX', '#n64t9xwx', '#N64T-9XWX', 'n64t 9xwx']) assert.equal(list.wordIn(w), 'N64T9XWX');
  for (const w of ['', '#speed', '#home-village', '#N64T9XW', '#N64T9XWO']) assert.equal(list.wordIn(w), null);
});

const her = (x, z, is = 1) => Object.assign(Array(26).fill(0), { 1: x * 1000, 3: z * 1000, 19: is });

test('one goes in again where one stood, or aboard where she lies, and by the town if she is tied there', () => {
  const back = (mine, rafts = [{ id: 1, her: her(400, 260) }]) => {
    const w = wayBack({ mine: { spot: [1, 2, 3, 4], raft: 1, on: 0, ...mine }, rafts });
    return w && [w.key, w.on, w.spot];
  };
  assert.deepEqual(back({ place: 'cap-landing' }), ['cap-landing', false, [1, 2, 3, 4]]);
  assert.deepEqual(back({ place: 'home-village', on: 1 }), ['the-cay', true, null]);
  assert.deepEqual(back({ place: 'home-village', on: 1 }, [{ id: 1, her: her(165, 331, 3) }]), ['home-village', true, null]);
  assert.deepEqual(back({ place: 'home-village', on: 1 }, [{ id: 1, her: her(775, 150) }]), ['cap-landing', true, null]);
  assert.deepEqual(back({ place: 'home-village', on: 1 }, []), ['the-cay', false, null]);
  assert.deepEqual([back({ place: 'nowhere' }), wayBack(null), wayBack({ mine: null, rafts: [] })], [null, null, null]);
  assert.deepEqual([isWhole(null), isWhole({ morning: [3, 0, 0, 0, 0] }), isWhole({ morning: [127, 1, 0, 0, 0] })], [true, false, true]);
});

test('whoever leaves from the water comes back to the last dry place, and from the raft to the raft where she lies, or else to the last dry place', async () => {
  const { isDry, Stood } = await import(pathToFileURL(join(laid, 'stood.js')).href), { ownOf } = await import(new URL('../server/world.mjs', import.meta.url).href), s = new Stood(), rafts = [{ id: 7, her: her(400, 260) }];
  const back = (all = rafts) => {
    const w = wayBack({ mine: ownOf(s.is), rafts: all });
    return w && [w.key, w.on, w.spot];
  };
  assert.equal(s.is, null);
  s.sees({ place: 'home-village', spot: [10, 1, 20, 0.5] });
  s.sees({ place: 'home-village' });
  assert.deepEqual(back(), ['home-village', false, [10, 1, 20, 0.5]], 'swum out from the village');
  s.sees({ place: 'home-village', raft: 7 });
  assert.deepEqual(back(), ['home-village', false, [10, 1, 20, 0.5]], 'swum out, with a raft of one\u2019s own somewhere');
  s.sees({ place: 'the-cay', on: 'raft', raft: 7, her: [400, 0, 260], local: [0.4, 0, -0.9] });
  assert.deepEqual([back(), s.is.local], [['the-cay', true, null], [0.4, -0.9]], 'aboard');
  s.sees({ place: 'the-cay', on: 'sea', raft: 7, her: [402, 0, 262] });
  assert.deepEqual([back(), s.is.local], [['the-cay', true, null], [0, -0.6]], 'fallen from the raft');
  assert.deepEqual(back([]), ['home-village', false, [10, 1, 20, 0.5]], 'fallen from the raft, and she is gone');
  s.sees({ place: 'the-cay', on: 'sea' });
  assert.deepEqual(back(), ['the-cay', true, null], 'fallen, and others have sailed her on');
  s.sees({ place: 'the-cay', on: 'raft', raft: 9, her: [500, 0, 260], local: [0, 0, 0] });
  assert.deepEqual(back(), ['home-village', false, [10, 1, 20, 0.5]], 'aboard of one that is not kept');
  s.sees({ place: 'cap-landing', raft: 9, spot: [300, 1, 134, 2] });
  s.sees({ place: 'cap-landing', on: 'sea', raft: 9 });
  assert.deepEqual(back(), ['cap-landing', false, [300, 1, 134, 2]], 'ashore again, then into the water');
  const next = new Stood();
  next.begins(ownOf({ place: 'the-cay', on: 1, raft: 7, spot: [1, 1, 1, 0], dry: ['home-village', [10, 1, 20, 0.5]] }));
  next.sees({ place: 'the-cay', on: 'raft', raft: 7, her: [400, 0, 260], local: [0, 0, 0] });
  assert.deepEqual(next.is.dry, ['home-village', [10, 1, 20, 0.5]], 'the dry place of the day before is still the last');
  assert.deepEqual([[1, true, false], [-0.8, true, false], [1, false, false], [-0.05, true, true]].map(([y, stands, swims]) => isDry({ at: [0, y, 0], water: 0, stands, swims })), [true, false, false, false]);
  assert.equal(ownOf({ place: 'the-cay', on: 1, raft: 7, spot: [1, 1, 1, 0], dry: ['../x', [1, 2, 3, 4]] }).dry, undefined);
});

test('the game\u2019s own people are found by the names of places, whatever number a later version gives them', () => {
  const h = packed({ is: 0, term: 3, age: 1, s: 1, place: 2, home: 2, raft: 0, at: [300, 1, 134], yaw: 1, sits: true, with: 1, who: 4, band: -1, waves: 0, pulls: 0, job: null, to: 0, strokes: 0, lamp: 0, points: [0, 0], act: [0, 0], mast: null, saw: null }), later = ['new', 'home', 'cay', 'caps'];
  const f = folkBack([{ h, home: 'caps', place: 'caps', to: 'home' }], (k) => later.indexOf(k), 0);
  assert.deepEqual([f.home, f.state.place, f.state.home, f.state.to, f.state.at], ['caps', 3, 3, 1, [300, 1, 134]]);
  assert.equal(folkBack([], () => 0, 0), null);
});

test('what is remembered here and on the server becomes one, and nothing counts twice', () => {
  const text = readFileSync(at('page/minds.js'), 'utf8'), together = new Function(`const keyed = (r) => r.slice(1, 4).join(); ${/export (function together[\s\S]*?\n})/.exec(text)[1]}; return together;`)(), a = [1, 'rar', 'met', '', 5], c = [1, 'rar', 'carried', 'mast', 7], d = [1, 'zer', 'sat', '', 6];
  assert.deepEqual(together([a, c], [[1, 'rar', 'met', '', 4], c, c, d]), [a, d, c, c]);
  assert.deepEqual(together([], [a]), [a]);
});
