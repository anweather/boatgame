// The common world: whoever asks is led into the same one, one is told who is there, a full one has the next beside it, it stays for good, each has a first morning of their own in it, what was left lying comes back after a while, several must want somebody out before they are, the purse holds for all of them together, and the owner begins afresh. Run: node --test tools/web-game/server/commons.test.mjs
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { setTimeout as rest } from 'node:timers/promises';
import { WebSocket } from 'ws';
import './closing.testing.mjs';
import { Commons } from './commons.mjs';
import { remembers } from './minds.mjs';
import { Purse } from './purse.mjs';
import { RoomServer } from './room-server.mjs';
import { crewOf, fresh, lies, lightened, mate, worldOf } from './world.mjs';
import { Worlds } from './worlds.mjs';

const Day = 86400e3, key = (n) => n.toString(16).padStart(32, '0'), folder = () => mkdtempSync(join(tmpdir(), 'commons-')), o = { timeout: 20000 }, Her = [5000, 760800, 300, 544100, 0, 7000, 0, 0, 0, 0, 0, 0, 0, 0, 0, 300, 0, 0, 0, 3, 0, -1, 760000, 540000, 1800, 20];
const own = (more = {}) => ({ place: 'home-village', on: 0, spot: [1320.5, 1.2, 871.25, 0.4], raft: 1, ...more }), row = (is, at = 0) => ({ h: [is, ...Array(41).fill(at)], home: 'home', place: 'caps', to: 'home' });

async function until(f, ms = 6000) {
  for (const end = Date.now() + ms; Date.now() < end; await rest(10)) if (await f()) return;
  assert.fail(`never: ${f}`);
}

async function begun(at, { limits = {}, time = Date.now, owner = '', minds = null } = {}) {
  const worlds = await new Worlds(at, { time, room: { writes: 60, looks: 20 } }).begins(), ofAll = limits.ofAll ?? 4, commons = await new Commons(worlds, { seats: ofAll }).begins(), server = new RoomServer({ limits: { born: 0, looks: 20, stays: 50, ...limits, ofAll }, worlds, commons, remembers, time, owner, minds, secret: Buffer.alloc(32, 7) }), port = await server.opens(0), host = `127.0.0.1:${port}`, headers = { origin: `http://${host}` };
  const posts = (body) => fetch(`http://${host}/party`, { method: 'POST', headers, ...(body ? { body: JSON.stringify(body) } : {}) }), asks = async (all = [], more = {}) => (await (await posts({ t: 'worlds', all, common: true, ...more })).json()).common;
  const comes = async (party, n, name = '') => {
    const s = new WebSocket(`ws://${host}/room`, { headers }), words = [], one = { s, words, says: (w) => s.send(JSON.stringify(w)), of: (t) => words.filter((w) => w.t === t) };
    one.closed = new Promise((r) => s.on('close', r));
    s.on('error', () => {});
    s.on('message', (d) => words.push(...[JSON.parse(d)].flat()));
    await new Promise((r) => s.on('open', r));
    one.says({ t: 'hello', party, key: key(n), rooms: [], crew: key(100 + n) });
    one.ended = await Promise.race([one.closed, until(() => one.of('hi').length).then(() => null)]);
    one.hi = one.of('hi')[0] ?? null;
    if (name && one.hi) one.says({ t: 'keep', name, own: own() });
    return one;
  };
  return { worlds, commons, server, host, posts, asks, comes, ends: async () => (await server.closes(), await worlds.ends(), await commons.last) };
}

const laid = (at, party) => existsSync(join(at, `${party}.json`)) && JSON.parse(readFileSync(join(at, `${party}.json`), 'utf8'));

test('everybody lands in the same world, and is told who is there before going in; it is the same after a new start', o, async () => {
  const at = folder(), one = await begun(at), first = await one.asks();
  assert.deepEqual([first.n, first.mine, first.many, first.there], [1, false, 0, []]);
  assert.equal((await one.asks()).code, first.code);
  const mia = await one.comes(first.code, 1, 'Mia'), joe = await one.comes(first.code, 2, 'Joe');
  assert.deepEqual([mia.hi.makes, mia.hi.world.common, mia.hi.world.most], [false, 1, 4]);
  await until(async () => (await one.asks()).there.every((t) => t.name));
  assert.deepEqual((await one.asks()).there.map((t) => t.name).sort(), ['Joe', 'Mia']);
  await until(() => laid(at, first.code)?.crew?.length === 2);
  await one.ends();
  const two = await begun(at), again = await two.asks([[first.code, key(101)]]);
  assert.deepEqual([again.code, again.mine, again.there], [first.code, true, []]);
  assert.equal((await two.comes(first.code, 9)).hi.world.common, 1);
  await two.ends();
  assert.equal(joe.ended, null);
});

test('a full one has the next beside it, which says so; who was in the first goes back there when there is room', o, async () => {
  const at = folder(), one = await begun(at, { limits: { ofAll: 2 } }), { code } = await one.asks(), all = [await one.comes(code, 1, 'Mia'), await one.comes(code, 2, 'Joe')];
  assert.equal((await one.comes(code, 3)).ended, 4003);
  const next = await one.asks([[code, key(101)]]);
  assert.deepEqual([next.code === code, next.n, next.full, next.many], [false, 2, 1, 0]);
  const ann = await one.comes(next.code, 3, 'Ann');
  assert.equal(ann.hi.world.common, 2);
  await until(() => laid(at, next.code)?.crew?.length);
  all[0].says({ t: 'bye' });
  await until(() => one.server.manyIn(code) === 1);
  assert.equal((await one.asks([[code, key(101)]])).code, code);
  assert.equal((await one.asks([[next.code, key(103)]])).code, next.code);
  ann.says({ t: 'bye' });
  await until(() => one.server.manyIn(next.code) === 0);
  assert.equal((await one.asks([[code, key(102)], [next.code, key(103)]])).code, code);
  assert.equal((await one.asks([], { not: code })).code, next.code);
  await one.ends();
});

test('one address alone cannot fill it', o, async () => {
  const one = await begun(folder(), { limits: { ofAll: 6, fromOne: 3 } }), { code } = await one.asks();
  for (let n = 1; n <= 3; n++) assert.equal((await one.comes(code, n)).ended, null);
  assert.equal((await one.comes(code, 4)).ended, 4003);
  await one.ends();
});

test('it is never cleared away, a list that is damaged is found again, and nobody can name, shut or own it', o, async () => {
  const at = folder();
  let now = Date.now();
  const one = await begun(at, { time: () => now }), { code } = await one.asks(), mia = await one.comes(code, 1, 'Mia');
  await until(() => laid(at, code));
  mia.says({ t: 'door', shut: true });
  assert.equal((await one.posts({ t: 'names', at: [code, key(101)], name: 'Mine' })).status, 404);
  await one.ends();
  now += 400 * Day;
  writeFileSync(join(at, 'common.json'), '{"all":');
  const two = await begun(at, { time: () => now });
  await two.worlds.sweeps();
  await two.worlds.sweeps();
  assert.deepEqual([two.worlds.has(code), two.commons.all, laid(at, code).shut, laid(at, code).name], [true, [code], false, '']);
  await two.posts({ t: 'off', at: [code, key(101)] });
  assert.equal((await two.asks()).code, code);
  assert.equal((await two.comes(code, 5)).hi.world.common, 1);
  await two.ends();
});

test('each has a first morning of their own there, and nobody the hour', o, async () => {
  const at = folder(), one = await begun(at), { code } = await one.asks(), mia = await one.comes(code, 1), joe = await one.comes(code, 2);
  mia.says({ t: 'keep', name: 'Mia', own: own({ dawn: [640, 127, 1, 1, 1, 1] }), all: { hour: [1900, 7], gone: 640, morning: [127, 1, 1, 1, 1] } });
  joe.says({ t: 'keep', name: 'Joe', own: own({ dawn: [40, 3, 0, 0, 0, 0] }) });
  await until(() => laid(at, code)?.crew?.filter((c) => c.mine).length === 2);
  await one.ends();
  const two = await begun(at), a = (await two.comes(code, 1)).hi.world, b = (await two.comes(code, 2)).hi.world, c = (await two.comes(code, 3)).hi.world;
  assert.deepEqual([a.gone, a.morning, b.gone, b.morning, c.gone, c.morning], [640, [127, 1, 1, 1, 1], 40, [3, 0, 0, 0, 0], 0, null]);
  assert.deepEqual([a.hour, laid(at, code).hour], [null, null]);
  assert.ok(Math.abs(a.now - Date.now()) < 5000);
  await two.ends();
});

test('what was left lying or led away is at home again after ten minutes, each of the people by themselves', () => {
  const world = fresh('K7QM4X', 1, 1);
  Object.assign(world, { mast: [0, 0, 3, 1, 1, 1, 1], mastAt: 1000, folk: [row(0), row(1)], folkAt: [1000, 500e3] });
  assert.deepEqual([lies(world, 2000).mast[2], lies(world, 2000).folk.length], [3, 2]);
  assert.deepEqual([lies(world, 700e3).mast, lies(world, 700e3).folk.map((f) => f.h[0])], [null, [1]]);
  assert.deepEqual(lies({ ...fresh('K7QM4X', 1), mast: [1] }, 1e12).mast, [1]);
});

test('its crew may be many: the longest away makes room, and an older server that opens it loses nobody', () => {
  const world = fresh('K7QM4X', 1, 1);
  for (let i = 0; i < 205; i++) mate(world, crewOf('K7QM4X', key(i)), i);
  assert.deepEqual([world.crew.length, world.crew[0].seen], [200, 5]);
  const raw = JSON.parse(lightened(world, 1e6));
  assert.deepEqual([raw.crew.length, raw.more.length, worldOf(raw, 'K7QM4X').crew.length], [32, 168, 200]);
  assert.ok(Buffer.byteLength(lightened(world, 20e3)) <= 20e3);
});

test('putting out: one alone cannot, two who have been there a while can, and the one put out stays out for a day', o, async () => {
  const at = folder();
  let more = 0;
  const one = await begun(at, { time: () => Date.now() + more, limits: { wants: { least: 2, been: 300, out: Day }, silent: 60000 } }), { code } = await one.asks(), [mia, joe, bad] = [await one.comes(code, 1, 'Mia'), await one.comes(code, 2, 'Joe'), await one.comes(code, 3, 'Bad')];
  mia.says({ t: 'away', p: bad.hi.peer });
  await rest(400);
  assert.equal(mia.of('wanted').length, 0);
  mia.says({ t: 'away', p: bad.hi.peer });
  mia.says({ t: 'away', p: bad.hi.peer });
  await until(() => joe.of('wanted').length && mia.of('wanted').length);
  assert.deepEqual([joe.of('wanted').at(-1).all, mia.of('wanted').at(-1).all, bad.of('wanted').flatMap((w) => w.all)], [[[bad.hi.peer, 1, 2, 0]], [[bad.hi.peer, 1, 2, 1]], []]);
  joe.says({ t: 'away', p: bad.hi.peer });
  assert.equal(await bad.closed, 4006);
  assert.equal((await one.comes(code, 3)).ended, 4006);
  assert.equal((await one.comes(code, 4)).ended, null);
  await until(() => laid(at, code)?.out?.length === 1);
  await one.ends();
  const two = await begun(at, { time: () => Date.now() + more });
  assert.equal((await two.comes(code, 3)).ended, 4006);
  more = Day + 1000;
  assert.equal((await two.comes(code, 3)).ended, null);
  await two.ends();
});

test('the money: five people have an evening, one cannot spend the others\u2019 part, and all common worlds together leave the day some over', () => {
  const purse = new Purse(), costs = 0.01, asks = (n, i) => purse.takes(costs, { party: `P${i % 3}`, address: `a${n}`, common: true, person: `p${n}` });
  purse.limits.hour = 4;
  let one = 0;
  while (asks(0, one)) one++;
  assert.equal(one, 65);
  let more = 0;
  for (let i = 0; i < 100; i++) for (const n of [1, 2, 3, 4]) if (asks(n, i)) more++;
  assert.equal(one + more, 320);
  assert.ok(purse.takes(costs, { party: 'OWN', address: 'b' }));
});

test('the owner begins afresh: the next who come are in a new world, and who has a key of the old one still has it', o, async () => {
  const at = folder(), owner = 'x'.repeat(24), minds = { on: false, purse: { says: () => ({}) }, knows: () => true, clock: Date.now }, one = await begun(at, { owner, minds }), { code } = await one.asks();
  await one.comes(code, 1, 'Mia');
  await until(() => laid(at, code));
  const says = (secret, body) => fetch(`http://${one.host}/minds`, { method: 'POST', headers: { authorization: `Bearer ${secret}` }, body: JSON.stringify(body) });
  assert.equal((await says('y'.repeat(24), { common: 'fresh' })).status, 404);
  assert.equal((await says(owner, { common: 'all' })).status, 400);
  assert.equal((await says(owner, { common: 'fresh' })).status, 200);
  const next = await one.asks([[code, key(101)]]);
  assert.deepEqual([next.code === code, next.n, next.mine], [false, 1, false]);
  assert.equal((await one.comes(code, 1)).ended, null);
  await one.ends();
});
