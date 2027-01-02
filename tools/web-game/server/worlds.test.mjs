// The kept worlds: what is believed of a page and what is not, a world after the server began again, after two weeks and after ninety days, two in one and one who comes later, a cut in the middle of a write, a damaged file, a full disk, a newer version tried beside an older one and gone back from, the kept file of each format (kept/), and what strangers try. Run: node --test tools/web-game/server/worlds.test.mjs
import assert from 'node:assert/strict';
import { chmodSync, existsSync, mkdtempSync, readdirSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { setTimeout as rest } from 'node:timers/promises';
import { WebSocket } from 'ws';
import './closing.testing.mjs';
import { Limits } from './limits.mjs';
import { remembers } from './minds.mjs';
import { RoomServer } from './room-server.mjs';
import { commonOf, crewOf, fresh, lightened, mate, ownOf, Version, worldOf } from './world.mjs';
import { Worlds } from './worlds.mjs';

const Day = 86400e3, key = (n) => n.toString(16).padStart(32, '0'), folder = () => mkdtempSync(join(tmpdir(), 'worlds-')), Her = [5000, 760800, 300, 544100, 0, 7000, 0, 0, 0, 0, 0, 0, 0, 0, 0, 300, 0, 0, 0, 3, 0, -1, 760000, 540000, 1800, 20], o = { timeout: 30000 };
const own = (more = {}) => ({ place: 'home-village', on: 0, spot: [1320.5, 1.2, 871.25, 0.4], raft: 1, ...more }), all = (more = {}) => ({ raft: { id: 1, her: Her }, hour: [500, 0], gone: 640, morning: [127, 1, 1, 1, 1], ...more });

async function until(f, ms = 6000) {
  for (const end = Date.now() + ms; Date.now() < end; await rest(10)) if (await f()) return;
  assert.fail(`never: ${f}`);
}

async function begun(at, { limits = {}, time = Date.now, room = {}, secret = Buffer.alloc(32, 7), format } = {}) {
  const worlds = await new Worlds(at, { time, room: { writes: 60, looks: 20, ...room }, ...(format ? { format } : {}) }).begins(), server = new RoomServer({ limits: { born: 0, looks: 20, stays: 50, ...limits }, worlds, remembers, time, secret }), port = await server.opens(0), host = `127.0.0.1:${port}`, headers = { origin: `http://${host}` }, open = [];
  const posts = (body) => fetch(`http://${host}/party`, { method: 'POST', headers, ...(body ? { body: JSON.stringify(body) } : {}) });
  const comes = async (party, n, crew = null, more = {}) => {
    const s = new WebSocket(`ws://${host}/room`, { headers }), words = [], one = { s, words, says: (w) => s.send(JSON.stringify(w)), of: (t) => words.filter((w) => w.t === t) };
    one.closed = new Promise((r) => s.on('close', r));
    s.on('error', () => {});
    s.on('message', (d) => words.push(...[JSON.parse(d)].flat()));
    await new Promise((r) => s.on('open', r));
    open.push(s);
    one.says({ t: 'hello', party, key: key(n), rooms: [], ...(crew === null ? {} : { crew: key(crew) }), ...more });
    const code = await Promise.race([one.closed, until(() => one.of('hi').length).then(() => null)]);
    return Object.assign(one, { hi: one.of('hi')[0] ?? null, ended: code });
  };
  return { worlds, server, host, posts, comes, makes: async () => (await posts()).json(), lists: async (...at) => (await (await posts({ t: 'worlds', all: at })).json()).all, ends: async () => (await server.closes(), await worlds.ends()), kills: async () => (open.forEach((s) => s.terminate()), clearInterval(worlds.timer), await server.closes()) };
}

const laid = (at, party) => existsSync(join(at, `${party}.json`)) && JSON.parse(readFileSync(join(at, `${party}.json`), 'utf8'));

test('a world after the server began again: the raft, the hour, what was hung, what is remembered, where one stood', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  assert.deepEqual([ann.hi.keeps, ann.hi.world.crew, ann.hi.world.mine], [true, true, null]);
  ann.says({ t: 'leave', v: [3, 5] });
  ann.says({ t: 'did', v: [3, 'rar', 'carried', 'mast'] });
  ann.says({ t: 'keep', name: 'Ann', own: own({ holds: 2, who: 6 }), all: all() });
  await until(() => laid(at, party)?.crew?.[0]?.mine);
  await one.ends();
  const two = await begun(at), back = await two.comes(party, 9, 101), { world } = back.hi;
  assert.deepEqual([world.mine.spot, world.mine.holds, world.hour, world.gone, world.rafts[0].her, world.mine.who, laid(at, party).crew[0].who], [[1320.5, 1.2, 871.25, 0.4], 2, [500, 0], 640, Her, 6, 6]);
  assert.deepEqual([back.hi.kept, back.hi.many, world.rows[0].slice(0, 4), back.hi.did[0].slice(0, 4)], [[[3, 5]], 1, [3, 'rar', 'carried', 'mast'], [3, 'rar', 'carried', 'mast']]);
  await two.ends();
});

test('two in one world, and one of them comes a week later: each finds their own place, and neither the other\u2019s', o, async () => {
  const at = folder();
  let now = Date.now();
  const one = await begun(at, { time: () => now }), { party } = await one.makes(), ann = await one.comes(party, 1, 101), bo = await one.comes(party, 2, 102);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  bo.says({ t: 'keep', name: 'Bo', own: own({ place: 'cap-landing', spot: [300, 1, 134, 0] }) });
  await until(() => laid(at, party)?.crew?.filter((c) => c.mine).length === 2);
  await one.ends();
  now += 7 * Day;
  const two = await begun(at, { time: () => now }), back = await two.comes(party, 3, 102);
  assert.equal(back.hi.world.mine.place, 'cap-landing');
  const [seen] = await two.lists([party, key(101)]);
  assert.deepEqual([seen.crew.map((c) => [c.name, !!c.here]), seen.mine.place], [[['Bo', true]], 'home-village']);
  await two.ends();
});

test('two weeks on it is there and says how long still; after ninety days without anybody it goes, not before and not at the first look', o, async () => {
  const at = folder(), Began = Date.now();
  let now = Began;
  const one = await begun(at, { time: () => now }), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(at, party));
  await one.ends();
  now = Began + 14 * Day;
  const two = await begun(at, { time: () => now });
  assert.ok(Math.abs((await two.lists([party, key(101)]))[0].days - 76) <= 1);
  now = Began + 89 * Day;
  await two.worlds.sweeps();
  await two.worlds.sweeps();
  assert.ok(two.worlds.has(party));
  now = Began + 91 * Day;
  await two.worlds.sweeps();
  assert.ok(two.worlds.has(party));
  await two.worlds.sweeps();
  assert.deepEqual([two.worlds.has(party), readdirSync(at), await two.lists([party, key(101)])], [false, [], [null]]);
  await two.ends();
});

test('a kill at any moment of a write leaves a whole world, and what lies half written is cleared away', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(at, party));
  await one.kills();
  writeFileSync(join(at, `${party}.new`), '{"v":1,"least":1,"code":"');
  writeFileSync(join(at, `${party}.copy`), '{"v"');
  const two = await begun(at), back = await two.comes(party, 1, 101);
  assert.equal(back.hi.world.mine.place, 'home-village');
  assert.ok(!readdirSync(at).some((f) => /new|copy/.test(f)));
  await two.ends();
});

test('a damaged file: the one before it is taken, the damaged one stays aside, and with none before it the link still leads into a world', o, async () => {
  const at = folder(), one = await begun(at, { room: { before: 0 } }), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all({ gone: 100 }) });
  await until(() => laid(at, party)?.gone === 100);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all({ gone: 200 }) });
  await until(() => laid(at, party)?.gone === 200 && existsSync(join(at, `${party}.before`)));
  await one.kills();
  for (const rubbish of ['', '{"v":1,"least":1,"code":"', '[]', 'null', '{"v":1,"least":1,"code":"AAAAAA"}', '\u0000'.repeat(400)]) {
    writeFileSync(join(at, `${party}.json`), rubbish);
    const two = await begun(at), back = await two.comes(party, 1, 101);
    assert.ok([100, 200].includes(back.hi.world.gone), `${rubbish} gave ${back.hi.world.gone}`);
    assert.ok(existsSync(join(at, `${party}.sick`)));
    await two.ends();
  }
  for (const f of ['json', 'before', 'sick']) writeFileSync(join(at, `${party}.${f}`), 'x');
  const last = await begun(at, { limits: { empty: 0 } }), back = await last.comes(party, 1, 101);
  assert.deepEqual([back.hi.world.gone, back.hi.world.mine], [0, null]);
  await last.ends();
});

const Next = { version: Version + 1, least: 1 }, Other = { version: Version + 1, least: Version + 1 };

test('a newer version that adds something: gone back from, nothing is lost, and what it added is still there when it comes again', o, async () => {
  const at = folder(), code = 'K7QM4X', world = { ...fresh(code, 5), crew: [{ id: crewOf(code, key(1)), name: 'Ann', kite: 3 }], kites: [1, 2], v: Version + 1, gone: 30 };
  writeFileSync(join(at, `${code}.json`), JSON.stringify(world));
  const back = await begun(at), ann = await back.comes(code, 1, 1);
  ann.says({ t: 'keep', own: own(), all: all({ gone: 900 }) });
  await until(() => laid(at, code).gone === 900);
  await back.ends();
  const now = laid(at, code);
  assert.deepEqual([now.kites, now.crew[0].kite, now.v, now.least, now.crew[0].mine.place], [[1, 2], 3, Version + 1, 1, 'home-village']);
  const again = await new Worlds(at, { format: Next }).begins();
  assert.equal((await again.opens(code)).gone, 900);
  await again.ends();
});

test('a newer version whose worlds an older one may not open leaves it a copy; gone back from, that copy is played, and nothing is thrown away', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all({ gone: 50 }) });
  await until(() => laid(at, party)?.gone === 50);
  await one.ends();
  const newer = await begun(at, { format: Other }), late = await newer.comes(party, 1, 101);
  late.says({ t: 'keep', own: own(), all: all({ gone: 700 }) });
  await until(() => laid(at, party).gone === 700);
  await newer.ends();
  assert.deepEqual([laid(at, party).least, JSON.parse(readFileSync(join(at, `${party}.least1`), 'utf8')).gone], [Version + 1, 50]);
  const back = await begun(at), old = await back.comes(party, 1, 101);
  assert.equal(old.hi.world.gone, 50);
  old.says({ t: 'keep', own: own(), all: all({ gone: 60 }) });
  await until(() => laid(at, party).gone === 60);
  await back.ends();
  assert.equal(JSON.parse(readFileSync(join(at, `${party}.least${Version + 1}`), 'utf8')).gone, 700);
});

test('the kept file of each format opens as it did', o, async () => {
  for (let v = 1; v <= Version; v++) {
    const raw = JSON.parse(readFileSync(new URL(`kept/world-${v}.json`, import.meta.url), 'utf8')), at = folder();
    writeFileSync(join(at, `${raw.code}.json`), JSON.stringify(raw));
    const b = await begun(at), ann = await b.comes(raw.code, 1, 1), bo = await b.comes(raw.code, 2, 2);
    assert.deepEqual([ann.hi.world.mine.place, ann.hi.world.rows.length, ann.hi.world.rafts[0].glass, bo.hi.world.mine.on, bo.hi.kept.length, bo.hi.hungs, bo.hi.world.name], ['cap-landing', 3, [[2, 5]], 1, 2, 1, 'Two Gulls'], `format ${v}`);
    assert.deepEqual([ann.hi.world.day, ann.hi.world.regard, bo.hi.world.regard], v < 3 ? [null, {}, {}] : [raw.crew[0].day, { ...raw.crew[0].regard, loth: { tone: raw.crew[0].regard.loth.tone } }, {}], `format ${v}: what the people have learnt of each, and bad company is left behind by who comes alone`);
    await b.ends();
  }
});

test('a version tried beside the old one with a folder of its own writes there and nowhere else', o, async () => {
  const real = folder(), trial = folder(), one = await begun(real), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(real, party));
  const was = readdirSync(real).map((f) => [f, statSync(join(real, f)).mtimeMs]), beside = await begun(trial), { party: theirs } = await beside.makes(), it = await beside.comes(theirs, 1, 5);
  it.says({ t: 'keep', own: own(), all: all() });
  await until(() => laid(trial, theirs));
  await beside.ends();
  assert.deepEqual(readdirSync(real).map((f) => [f, statSync(join(real, f)).mtimeMs]), was);
  await one.ends();
});

test('a full disk: whoever comes new plays and is told that it is not kept, the worlds that are there go on', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(at, party));
  await one.ends();
  const two = await begun(at, { room: { most: 1 } }), { party: next } = await two.makes(), bo = await two.comes(next, 1, 7), back = await two.comes(party, 1, 101);
  bo.says({ t: 'keep', own: own(), all: all() });
  back.says({ t: 'keep', own: own(), all: all({ gone: 999 }) });
  await until(() => bo.of('keeps').length && laid(at, party).gone === 999);
  assert.deepEqual([bo.of('keeps')[0].on, existsSync(join(at, `${next}.json`))], [false, false]);
  await two.ends();
});

test('a folder that cannot be written: the room goes on and says that it keeps nothing', { ...o, skip: process.getuid?.() === 0 ? 'root may write anywhere' : false }, async () => {
  const at = folder();
  chmodSync(at, 0o500);
  const b = await begun(at), { party } = await b.makes();
  assert.equal((await b.comes(party, 1, 101)).hi.keeps, undefined);
  await b.ends();
});

test('a file where the folder should be: the same', o, async () => {
  const at = join(folder(), 'worlds');
  writeFileSync(at, 'x');
  const b = await begun(at), { party } = await b.makes();
  assert.equal((await b.comes(party, 1, 101)).hi.keeps, undefined);
  await b.ends();
});

test('no more than so many bytes a world: who was away longest keeps what matters most, the rest is worn', () => {
  const world = fresh('K7QM4X', 1), row = (what) => [1, 'rar', what, 'mast', 5];
  for (let i = 0; i < 32; i++) Object.assign(mate(world, crewOf('K7QM4X', key(i)), i), { seen: i, rows: [...Array(120)].map((_, k) => row(k % 10 ? 'carried' : 'granted')) });
  const text = lightened(world, 60e3), back = worldOf(JSON.parse(text), 'K7QM4X');
  assert.ok(text.length <= 60e3 && back.crew.length === 32);
  assert.ok(back.crew[0].rows.length === 12 && back.crew[31].rows.length === 120);
});

test('what is not sound is left out, and typed words nowhere but in names', () => {
  assert.deepEqual(ownOf({ place: 'the-cay', on: 1, spot: [1, 2, 3, 4], raft: 1, says: 'my address', has: ['cone-landing', 2, -1], holds: 99, birds: { 'the-cay': 3, '<b>': 1 } }), { place: 'the-cay', on: 1, spot: [1, 2, 3, 4], raft: 1, has: ['cone-landing', 2, -1], birds: { 'the-cay': 3 } });
  for (const no of [null, [], 'x', {}, { place: '../x', spot: [1, 2, 3, 4] }, { place: 'the-cay', spot: [1, 2, 3, NaN] }, { place: 'the-cay', spot: [1, 2, 3, 1e9] }]) assert.equal(ownOf(no), null);
  assert.deepEqual(commonOf({ raft: { id: 1, her: [1] }, hour: ['x', 1], gone: -4, morning: 'hello', mast: [1], folk: [{ h: 'x' }], words: 'secret' }), { folk: [] });
  const far = worldOf({ ...fresh('K7QM4X', 1), name: '<img src=x>'.repeat(9), crew: [{ id: 'x' }, { id: crewOf('K7QM4X', key(1)), name: 'A\u202eb\n' }, 7] }, 'K7QM4X');
  assert.deepEqual([far.crew.length, far.crew[0].name, /[<>]/.test(far.name), [...far.name].length <= 24], [1, 'Ab', false, true]);
});

test('off the list: gone from one, still there for the other, and from the disk when nobody has it', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101), bo = await one.comes(party, 2, 102);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  bo.says({ t: 'keep', name: 'Bo', own: own() });
  await until(() => laid(at, party)?.crew?.length === 2);
  ann.says({ t: 'bye' });
  bo.says({ t: 'bye' });
  await until(() => !one.server.parties.all.has(party));
  assert.equal((await one.posts({ t: 'off', at: [party, key(999)] })).status, 204);
  assert.equal((await one.lists([party, key(101)]))[0].crew.length, 1);
  await one.posts({ t: 'off', at: [party, key(101)] });
  assert.deepEqual((await one.lists([party, key(101)], [party, key(102)])).map((w) => !!w), [false, true]);
  await one.posts({ t: 'off', at: [party, key(102)] });
  await until(() => !readdirSync(at).length);
  await one.ends();
});

test('a world is called what its crew calls it, and by nobody else', o, async () => {
  const at = folder(), b = await begun(at), { party } = await b.makes(), ann = await b.comes(party, 1);
  assert.equal(ann.hi.world.crew, undefined);
  ann.says({ t: 'crew', key: key(101) });
  await until(() => ann.of('world').length);
  assert.equal(ann.of('world')[0].world.crew, true);
  assert.equal((await b.posts({ t: 'names', at: [party, key(5)], name: 'Mine' })).status, 404);
  assert.equal((await b.posts({ t: 'names', at: [party, key(101)], name: '  Two <b>Gulls  ' })).status, 204);
  assert.equal((await b.lists([party, key(101)]))[0].name, 'Two bGulls');
  await b.ends();
});

test('to another phone: a word is good once, for ten minutes, for one world', o, async () => {
  const at = folder(), b = await begun(at, { limits: { lent: 300 } }), { party } = await b.makes(), ann = await b.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  assert.equal((await b.posts({ t: 'lends', at: [party, key(5)] })).status, 404);
  const { word } = await (await b.posts({ t: 'lends', at: [party, key(101)] })).json();
  assert.match(word, /^[34679CDFHJKMNPQRTVWXY]{8}$/);
  assert.deepEqual(await (await b.posts({ t: 'brings', word })).json(), { party, key: key(101) });
  assert.equal((await b.posts({ t: 'brings', word })).status, 404);
  const late = (await (await b.posts({ t: 'lends', at: [party, key(101)] })).json()).word;
  await rest(350);
  assert.equal((await b.posts({ t: 'brings', word: late })).status, 404);
  await b.ends();
});

test('who was put out stays out after the server began again, who belongs comes in though the link is shut, and who made it still may', o, async () => {
  const at = folder(), one = await begun(at), { party, keeper } = await one.makes(), ann = await one.comes(party, 1, 101, { keeper }), bo = await one.comes(party, 2, 102), cy = await one.comes(party, 3, 103);
  for (const [w, name] of [[ann, 'Ann'], [bo, 'Bo'], [cy, 'Cy']]) w.says({ t: 'keep', name, own: own() });
  await until(() => laid(at, party)?.crew?.length === 3);
  ann.says({ t: 'away', p: bo.hi.peer });
  assert.equal(await bo.closed, 4006);
  await until(() => laid(at, party).shut && laid(at, party).crew.length === 2);
  await one.ends();
  const two = await begun(at);
  assert.equal((await two.comes(party, 22, 102)).ended, 4006);
  assert.equal((await two.comes(party, 44, 104)).ended, 4005);
  assert.equal((await two.comes(party, 45)).ended, 4005);
  assert.ok((await two.comes(party, 33, 103)).hi);
  assert.equal((await two.comes(party, 11, 101)).hi.makes, true);
  assert.deepEqual(await two.lists([party, key(102)]), [null]);
  await two.ends();
});

test('strangers: nobody lists, guesses or opens a world that is not theirs, and every wrong way gets the same answer', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(at, party));
  const text = JSON.stringify(laid(at, party));
  assert.ok(!text.includes(key(101)) && !text.includes(key(1)));
  assert.deepEqual(await one.lists([party, key(5)], ['CCCCCC', key(101)], [party, crewOf(party, key(101)).padEnd(32, '0')]), [null, null, null]);
  for (const no of [{ t: 'worlds' }, { t: 'worlds', all: [['../../x', key(1)]] }, { t: 'worlds', all: Array(21).fill([party, key(101)]) }, { t: 'worlds', all: [[party]] }, { t: 'off', at: party }, { t: 'brings', word: '........' }, { t: 'all' }, []]) assert.equal((await one.posts(no)).status, 400, JSON.stringify(no));
  assert.equal((await fetch(`http://${one.host}/party`, { method: 'POST', headers: { origin: 'https://elsewhere.example' }, body: '{"t":"worlds","all":[]}' })).status, 403);
  assert.equal((await one.comes('CCCCCC', 1, 101)).hi !== null, true);
  one.server.parties.began = -1e9;
  assert.equal((await one.comes('DDDDDD', 1, 101)).ended, 4004);
  const guest = await one.comes(party, 8);
  assert.deepEqual([guest.hi.world.crew, guest.hi.world.mine, guest.hi.world.rows], [undefined, undefined, undefined]);
  await one.ends();
});

test('strangers: a guesser of words is stopped after five, a flood of new worlds after its share, and those who play are not', o, async () => {
  const at = folder(), one = await begun(at, { limits: { perAddress: { ...Limits.perAddress, births: { most: 2, each: 0 } } } }), codes = [];
  for (let i = 0; i < 4; i++) {
    const { party } = await one.makes(), p = await one.comes(party, i, 200 + i);
    p.says({ t: 'keep', own: own(), all: all() });
    await rest(20);
    codes.push([party, p]);
  }
  await until(() => codes.filter(([, p]) => p.of('keeps').length).length >= 2);
  await until(() => readdirSync(at).filter((f) => f.endsWith('.json')).length === 2);
  assert.equal(codes.filter(([, p]) => p.s.readyState === 1).length, 4);
  const said = [];
  for (let i = 0; i < 9; i++) said.push((await one.posts({ t: 'brings', word: 'CCCCCCCC' })).status);
  assert.deepEqual([said.slice(0, 5).every((c) => c === 404), said.at(-1)], [true, 429]);
  await one.ends();
});

test('the same person in two windows is one of the crew once, and the window that comes after a dead one takes its place', o, async () => {
  const at = folder(), one = await begun(at), { party } = await one.makes(), first = await one.comes(party, 1, 101);
  first.says({ t: 'keep', name: 'Ann', own: own(), all: all() });
  await until(() => laid(at, party));
  const twin = await one.comes(party, 2, 101);
  assert.equal(twin.hi.world.crew, undefined);
  first.s.terminate();
  await until(() => [...one.server.parties.all.get(party).seats.values()].some((s) => !s.line));
  twin.says({ t: 'bye' });
  const third = await one.comes(party, 3, 101);
  assert.deepEqual([third.hi.world.mine.place, one.server.parties.all.get(party).seats.size], ['home-village', 1]);
  await one.ends();
});

test('nothing stays in memory that nobody plays, and it is written before it goes', o, async () => {
  const at = folder(), one = await begun(at, { room: { writes: 1e9 } }), { party } = await one.makes(), ann = await one.comes(party, 1, 101);
  ann.says({ t: 'keep', own: own(), all: all({ gone: 1 }) });
  await until(() => laid(at, party));
  ann.says({ t: 'keep', own: own(), all: all({ gone: 77 }) });
  ann.says({ t: 'bye' });
  await until(() => !one.server.parties.all.size && laid(at, party).gone === 77);
  assert.equal((await one.comes(party, 2, 101)).hi.world.gone, 77);
  await one.ends();
});
