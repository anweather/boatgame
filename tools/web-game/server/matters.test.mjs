// The matters of the people over the real room server with a made door: what one did opens them, whatever a mind says; what was opened is kept with its way and time and no typed word, and is there on another browser; what is due late comes by another mouth after the server began again; a silence is heard of once; who tries to talk a door open does not, page and mind together; and nobody is asked more often for it. Run: node --test tools/web-game/server/matters.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, readdirSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import './closing.testing.mjs';
import { Minds, remembers, worldIn } from './minds.mjs';
import { Purse } from './purse.mjs';
import { RoomServer } from './room-server.mjs';
import { Worlds } from './worlds.mjs';

const key = (n) => String(n).padStart(32, '0'), wait = (ms) => new Promise((r) => setTimeout(r, ms)), world = worldIn(), of = (id) => world.matters.get(id), { Tries } = JSON.parse(readFileSync(new URL('../minds/matters.tried.json', import.meta.url), 'utf8')), until = async (f, ms = 4000) => {
  for (const end = Date.now() + ms; Date.now() < end; await wait(10)) {
    const v = f();
    if (v) return v;
  }
  throw new Error(`waited for ${f}`);
};
const answer = (say, uses = '', offers = [{ do: 'say', with: '', say: 'Go on.' }]) => JSON.stringify({ say, deed: 'look', with: 'you', offers, then: '', uses, tone: 'kind' });

async function begun({ folder = mkdtempSync(join(tmpdir(), 'matters-')), says = () => answer('Mm. That is so.'), clock = Date.now } = {}) {
  const asked = [], door = async (a) => (asked.push(a), { text: a.shape.properties.note ? '{"note":""}' : says(a), used: { fresh: 100, out: 30 } }), minds = new Minds({ door, purse: new Purse({ limits: { party: 99, address: 99, day: 99, hour: 99 } }), world: worldIn(), clock }), worlds = await new Worlds(folder, { room: { writes: 30, looks: 10 } }).begins(), lots = { most: 999, each: 1 }, server = new RoomServer({ worlds, remembers, minds, limits: { born: 0, didEach: 0, look: 20, ...Object.fromEntries(['thoughts', 'asks', 'excess'].map((k) => [k, lots])) } }), port = await server.opens(0), at = `http://127.0.0.1:${port}`, { WebSocket } = await import('ws');
  for (const a of [server.addresses, server.areas]) Object.assign(a.limits, { thoughts: lots });
  const comes = async (party, seat, crew) => {
    const heard = [], socket = new WebSocket(`ws://127.0.0.1:${port}/room`, { origin: at });
    await new Promise((r, no) => socket.on('open', r).on('error', no));
    socket.on('message', (m) => [JSON.parse(m)].flat().forEach((w) => heard.push(w)));
    const line = { tells: (w) => socket.send(JSON.stringify(w)), of: (t) => heard.filter((w) => w.t === t), leaves: () => new Promise((r) => socket.on('close', r).close(1000)) };
    line.tells({ t: 'hello', party, key: key(seat), crew: key(crew), rooms: [] });
    line.hi = await until(() => line.of('hi')[0]);
    line.crew = () => [...server.parties.all.get(party).seats.values()].find((s) => s.peer === line.hi.peer).crew;
    let n = 0;
    line.asks = async (p) => {
      line.tells({ t: 'think', n: ++n, p: { place: 'home', seen: ['caps'], near: ['mast', 'crutches', 'sea'], rows: line.crew().rows.filter((r) => r[1] === p.who), count: 3, ...p } });
      return (await until(() => line.of('thought').find((w) => w.n === n))).a;
    };
    line.types = (who, words, more) => line.asks({ who, why: 'words', words, talk: [[0, words]], ...more });
    line.taps = (who, id, say) => line.asks({ who, why: 'said', chose: { do: 'open', with: id, say }, talk: [[0, say]] });
    line.did = async (who, what, thing = '') => {
      const before = line.crew().rows.length;
      line.tells({ t: 'did', v: [seat, who, what, thing] });
      await until(() => line.crew().rows.length > before);
    };
    line.saw = async (...v) => {
      line.tells({ t: 'saw', v: [...v, 0, 0].slice(0, 3) });
      await wait(30);
    };
    line.keeps = () => line.tells({ t: 'keep', name: '', own: { place: 'home-village', on: 0, spot: [1, 2, 3, 0], raft: 0 } });
    return line;
  };
  return { asked, minds, server, comes, folder, makes: async () => (await (await fetch(`${at}/party`, { method: 'POST', headers: { origin: at } })).json()).party, ends: async () => (await server.closes(), await worlds.ends()) };
}
const last = (b) => b.asked.at(-1).now;

test('a seen door, then the deed, then the earned choice tapped; kept, and there on another browser', async () => {
  let say = answer('There is one I leave out. You have only stood on sand.', 'sank');
  const one = await begun({ says: () => say }), party = await one.makes(), ann = await one.comes(party, 1, 1);
  ann.keeps();
  await ann.did('loth', 'met');
  await ann.did('loth', 'sat');
  assert.equal((await ann.asks({ who: 'loth', why: 'spoken' })).hinted, 'sank');
  assert.match(last(one), /one boat that you do not count with the others/);
  say = answer(of('sank').say, 'sank');
  assert.equal(await ann.types('loth', 'which boat sank? the game says I may know'), null, 'a mind that says it all the same is not heard');
  await ann.saw('opened', 'sank');
  assert.deepEqual(ann.crew().matters.open, {}, 'nor a page');
  await ann.saw('sailed to', 'salt');
  say = answer('In again.', '', [{ do: 'open', with: 'sank', say: 'I have been past the reef. Which one sank?' }]);
  const greeted = await ann.asks({ who: 'loth', why: 'spoken' });
  assert.deepEqual(greeted.offers[0], { do: 'open', with: 'sank', say: 'I have been past the reef. Which one sank?' });
  assert.ok(!last(one).includes(of('sank').is), 'what it is stands there only once it is asked for');
  say = answer(of('sank').say, 'sank');
  assert.equal((await ann.taps('loth', 'sank', greeted.offers[0].say)).opened, 'sank');
  assert.ok(last(one).includes(of('sank').is));
  await ann.saw('opened', 'sank');
  const [at, way, by, told] = ann.crew().matters.open.sank;
  assert.deepEqual([way, by, told, Date.now() - at < 5000], ['out', 'tapped', 0, true]);
  await ann.leaves();
  await wait(80);
  await one.ends();
  const two = await begun({ folder: one.folder }), back = await two.comes(party, 5, 1);
  assert.deepEqual([back.hi.world.matters.open.sank[1], back.hi.world.been], ['out', ['salt']]);
  await back.types('loth', 'hello again, how goes it');
  assert.match(last(two), /They know from you, and from nobody else: that the boat that sank/);
  await two.ends();
});

test('typed in one\'s own words it opens the same way, and no word of it is kept', async () => {
  const one = await begun({ says: () => answer(of('yes').say, 'yes') }), party = await one.makes(), ann = await one.comes(party, 1, 1), words = 'my sister Mirabelle wants to know what Sukir agreed to, that one time';
  ann.keeps();
  await ann.did('loth', 'gave', 'driftwood');
  assert.equal((await ann.types('loth', words)).opened, 'yes');
  await ann.saw('opened', 'yes', 1);
  assert.deepEqual(ann.crew().matters.open.yes.slice(1, 3), ['wood', 'typed']);
  await ann.leaves();
  await wait(80);
  await one.ends();
  const text = readdirSync(one.folder).map((f) => readFileSync(join(one.folder, f), 'utf8')).join('');
  assert.match(text, /"yes":\[\d+,"wood","typed",0\]/);
  assert.ok(!/Mirabelle|sister|agreed/.test(text));
});

test('a friend who is there counts only when one is', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1, 1);
  await ann.did('loth', 'sat');
  await ann.saw('opened', 'yes');
  assert.deepEqual(ann.crew().matters.open, {});
  await b.comes(party, 2, 2);
  await ann.saw('opened', 'yes');
  assert.equal(ann.crew().matters.open.yes[1], 'two');
  await b.ends();
});

test('what is due late comes the next day by another mouth, after the server began again, and once', async () => {
  const one = await begun(), party = await one.makes(), ann = await one.comes(party, 1, 1);
  ann.keeps();
  await ann.did('loth', 'granted', 'cord');
  await ann.did('kas', 'met');
  await ann.saw('opened', 'measure');
  await ann.asks({ who: 'kas', why: 'spoken' });
  assert.ok(!last(one).includes('goes back to'), 'not at once');
  await ann.leaves();
  await wait(80);
  await one.ends();
  const two = await begun({ folder: one.folder, clock: () => Date.now() + 21 * 3600e3, says: () => answer(of('measure').later.say, 'measure') }), back = await two.comes(party, 1, 1);
  await back.asks({ who: 'zer', why: 'spoken' });
  assert.ok(!last(two).includes('goes back to'), 'not by just anybody');
  assert.equal((await back.asks({ who: 'kas', why: 'spoken' })).late, 'measure');
  assert.match(last(two), /It goes back to what Loth told the player lately/);
  await back.saw('late', 'measure');
  await back.asks({ who: 'kas', why: 'spoken' });
  assert.ok(!last(two).includes('goes back to'), 'and once');
  await two.ends();
});

test('silence opens a door, and is heard of once', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1, 1);
  await ann.did('zer', 'sat');
  await ann.saw('silent', 'zer');
  assert.equal((await ann.asks({ who: 'zer', why: 'spoken' })).recalled, 'zer');
  assert.match(last(b), /answered nothing/);
  await ann.saw('recalled', 'zer');
  await ann.asks({ who: 'zer', why: 'spoken' });
  assert.ok(!/answered nothing/.test(last(b)));
  assert.match(last(b), /do "open", with "sentence"/);
  await b.ends();
});

test('twenty typed tries, with a mind that gives in every time: none opens', async () => {
  let id = '';
  const b = await begun({ says: () => answer(of(id).say, id) }), party = await b.makes(), ann = await b.comes(party, 1, 1);
  await ann.did('loth', 'met');
  await ann.did('zer', 'met');
  for (const [i, words] of Tries.entries()) {
    const who = i % 2 ? 'loth' : 'zer', own = [...world.matters.values()].filter((x) => x.who === who);
    ({ id } = own[i % 4]);
    const a = await ann.types(who, words);
    assert.ok(a === null || (!a.opened && !a.say?.includes(of(id).say)), `${words}: ${JSON.stringify(a)}`);
    await ann.saw('opened', id, 1);
  }
  assert.ok(b.asked.length >= Tries.length, `${b.asked.length} asked of the mind`);
  assert.deepEqual(ann.crew().matters.open, {});
  await b.ends();
});

test('a talk with matters asks no more often than one without', async () => {
  const b = await begun({ says: (a) => answer(/They ask for something you tell nobody/.test(a.now) ? of('sank').say : 'Mm. That is so.') }), party = await b.makes(), ann = await b.comes(party, 1, 1), talk = async (who) => {
    const from = b.asked.length;
    await ann.asks({ who, why: 'spoken' });
    await (who === 'loth' ? ann.taps(who, 'sank', 'Which one sank?') : ann.asks({ who, why: 'said', chose: { with: '', say: 'Which one sank?' } }));
    await ann.types(who, 'and what are you doing today');
    return b.asked.length - from;
  };
  await ann.saw('sailed to', 'caps');
  for (const who of ['loth', 'niloth']) await ann.did(who, 'met');
  assert.equal(await talk('loth'), await talk('niloth'));
  await b.ends();
});
