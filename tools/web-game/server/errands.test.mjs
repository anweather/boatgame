// Errands on the real room server: one for a world, told to everybody there and its tale to whoever sent him alone; the page may close and the server begin again while he is out, and he is where the clock says; he is called back by whoever sent him; two who both want him; what was typed is kept nowhere. Where a mind stands behind it the door is a made one. Run: node --test tools/web-game/server/errands.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import './closing.testing.mjs';
import { Minds, remembers, worldIn } from './minds.mjs';
import { Purse } from './purse.mjs';
import { RoomServer } from './room-server.mjs';
import { Worlds } from './worlds.mjs';
import { piecesOf } from '../minds/lies.js';

const key = (n) => String(n).padStart(32, '0'), wait = (ms) => new Promise((r) => setTimeout(r, ms)), until = async (f, ms = 4000) => {
  for (const end = Date.now() + ms; Date.now() < end; await wait(10)) {
    const v = f();
    if (v) return v;
  }
  throw new Error(`waited for ${f}`);
};
const Seat = [1320.9, 871.6], See = { does: 'see', thing: 'far' };

export async function begun({ folder = mkdtempSync(join(tmpdir(), 'errands-')), minds = null, ahead = 0, limits = {} } = {}) {
  const clock = { ahead }, time = () => Date.now() + clock.ahead, { WebSocket } = await import('ws'), worlds = await new Worlds(folder, { time, room: { writes: 30, looks: 10 } }).begins(), server = new RoomServer({ worlds, remembers, minds, time, limits: { born: 0, look: 20, ...limits } }), port = await server.opens(0), at = `http://127.0.0.1:${port}`;
  const comes = async (party, seat) => {
    const heard = [], socket = new WebSocket(`ws://127.0.0.1:${port}/room`, { origin: at });
    await new Promise((r, no) => socket.on('open', r).on('error', no));
    socket.on('message', (m) => [JSON.parse(m)].flat().forEach((w) => heard.push(w)));
    const line = { heard, tells: (w) => socket.send(JSON.stringify(w)), leaves: () => new Promise((r) => socket.on('close', r).close(1000)), last: () => heard.filter((w) => w.t === 'errand').at(-1) };
    line.tells({ t: 'hello', party, key: key(seat), crew: key(seat), rooms: [] });
    await until(() => heard.find((w) => w.t === 'hi'));
    line.tells({ t: 'in', r: 'the-crossing', s: { place: 'home-village', at: [1322, 1, 870] } });
    line.tells({ t: 'keep', name: 'Mia', own: { place: 'home-village', on: 0, spot: [1, 2, 3, 0], raft: 0 } });
    await until(line.last);
    let n = 0;
    line.sends = async (o, p) => {
      line.tells({ t: 'errand', do: 'go', n: ++n, o: { at: Seat, ...o }, ...(p ? { p } : {}) });
      return (await until(() => heard.find((w) => w.t === 'sent' && w.n === n), 9000)).a;
    };
    return line;
  };
  const makes = async () => (await (await fetch(`${at}/party`, { method: 'POST', headers: { origin: at } })).json()).party;
  return { server, clock, folder, comes, makes, worldOf: (party) => server.parties.all.get(party)?.world, ends: async () => (await server.closes(), await worlds.ends()) };
}

test('sent, seen by everybody, and the tale is for whoever sent him', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1), ben = await b.comes(party, 2);
  assert.ok((await ann.sends({ goal: See })).n > 0);
  const is = await until(() => ben.last().errand && ben.last());
  assert.equal(is.errand.mine, false);
  assert.equal(ann.last().errand.mine, true);
  assert.equal(is.errand.goal.thing, 'far');
  assert.deepEqual(await ben.sends({ goal: { does: 'fetch', thing: 'driftwood' } }), { no: 'out' });
  await until(() => ben.last().errand.steps.length || ((b.clock.ahead += 500), false));
  b.clock.ahead += 20 * 60e3;
  const { tale } = await until(() => ann.last().tale && ann.last());
  assert.ok(tale.found.some(([what, , , spot]) => what === 'saw' && spot === 'far'));
  assert.equal(ben.last().errand, null);
  assert.equal(ben.last().tale, null);
  ann.tells({ t: 'errand', do: 'told', k: tale.n, gave: false });
  await until(() => !ann.last().tale);
  await b.ends();
});

test('the page closed and the server begun again while he is out: he went on by the clock', async () => {
  const one = await begun(), party = await one.makes(), ann = await one.comes(party, 1);
  await ann.sends({ goal: See });
  one.clock.ahead += 30e3;
  await until(() => ann.last().errand.steps[0]?.with === 'far');
  const { begun: at, steps } = ann.last().errand;
  await ann.leaves();
  await one.ends();
  const two = await begun({ folder: one.folder, ahead: one.clock.ahead + 5e3 }), again = await two.comes(party, 1), is = again.last();
  assert.equal(is.errand.begun, at);
  assert.deepEqual(is.errand.steps, steps);
  assert.equal(is.errand.mine, true);
  await again.leaves();
  await two.ends();
  const three = await begun({ folder: one.folder, ahead: two.clock.ahead + 3600e3 }), late = await three.comes(party, 1);
  assert.equal(late.last().errand, null);
  assert.ok(late.last().tale.ended < at + 8 * 60e3, 'home long since, at the time it was');
  await three.ends();
});

test('an errand in a world that is too young to be kept does not leave it unkept', async () => {
  const b = await begun({ limits: { born: 400 } }), party = await b.makes(), ann = await b.comes(party, 1);
  await ann.sends({ goal: See });
  await wait(500);
  ann.tells({ t: 'errand', do: 'back' });
  await until(() => ann.last().tale?.why === 'called');
  assert.ok(!b.server.parties.all.get(party).unkept && !ann.heard.some((w) => w.t === 'keeps'));
  await b.ends();
});

test('called back by whoever sent him, by nobody else', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1), ben = await b.comes(party, 2);
  await ann.sends({ goal: See });
  b.clock.ahead += 20e3;
  await until(() => ann.last().errand.steps.length);
  ben.tells({ t: 'errand', do: 'back' });
  await wait(60);
  assert.equal(ann.last().errand.why, '');
  ann.tells({ t: 'errand', do: 'back' });
  await until(() => ann.last().errand.why === 'called' && ann.last().errand.steps[0].tool === 'back');
  await b.ends();
});

const step = (tool, thing = '') => ({ tool, with: thing }), plan = (more) => ({ say: 'I am off, and singing.', will: 'yes', does: 'fetch', thing: 'driftwood', to: '', steps: [step('go', 'nets'), step('fetch', 'driftwood'), step('back'), step('tell')], gives: 'time', ...more }), minded = (of, slow = 0) => {
  const asked = [], minds = new Minds({ world: worldIn(), purse: new Purse(), door: async (a) => {
    asked.push(a);
    await wait(slow);
    return { text: JSON.stringify(of(a, asked.length)), used: { fresh: 900, read: 3000, out: 100 } };
  } });
  return { asked, minds };
}, words = (text, more = {}) => ({ who: 'rar', why: 'words', words: text, place: 'home', seen: ['caps'], near: ['sea'], rows: [], talk: [[0, text]], ...more }), empties = (w, now) => void (w.fetched = piecesOf({ code: w.code }, now, worldIn().errands).filter((p) => p.thing === 'driftwood').map(({ id, thing }) => ({ id, thing, by: '', is: 'given', spot: 'you', at: null, since: now })));

test('a mind makes the plan out of typed words, the game holds it to the tools, and the words are kept nowhere', async () => {
  const { asked, minds } = minded(() => plan()), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1), said = 'my sister Berta is cold, could you look for something that burns';
  const a = await ann.sends({ goal: null }, words(said));
  assert.equal(a.say, 'I am off, and singing.');
  assert.deepEqual([a.goal.does, a.goal.thing], ['fetch', 'driftwood']);
  assert.equal(asked.length, 1);
  assert.ok(asked[0].now.includes(said) && asked[0].model === 'claude-sonnet-5-5');
  assert.ok(b.worldOf(party).errand.minded);
  b.clock.ahead += 20 * 60e3;
  await until(() => ann.last().tale);
  assert.doesNotMatch(JSON.stringify(b.worldOf(party)), /Berta|sister|burns/);
  await b.ends();
});

test('an unsound plan is asked once more, then the rules plan; late, rude or without money the same', async () => {
  const bad = plan({ steps: [step('go', 'caps'), step('back'), step('tell')] });
  for (const [of, many, isMinded] of [[(a, n) => (n > 1 ? plan() : bad), 2, true], [() => bad, 2, false], [() => 'x', 2, false], [() => plan({ does: 'burn' }), 2, false]]) {
    const { asked, minds } = minded(of), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1), a = await ann.sends({ goal: null }, words('fetch me driftwood'));
    assert.ok(a.n, JSON.stringify(a));
    assert.equal(asked.length, many);
    assert.equal(b.worldOf(party).errand.minded, isMinded);
    assert.equal(b.worldOf(party).errand.goal.thing, 'driftwood');
    if (many === 2) assert.match(asked[1].now, /That plan cannot be done/);
    await b.ends();
  }
});

test('two orders in one: the mind hears which is first, and the page that there was a second; quietly goes along', async () => {
  const { asked, minds } = minded(() => plan()), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1), a = await ann.sends({ goal: null }, words('quietly fetch me driftwood and then ask Kas what he wants'));
  assert.equal(a.more, true);
  assert.match(asked[0].now, /quiet/);
  assert.match(asked[0].now, /one thing|first/);
  assert.equal(b.worldOf(party).errand.soft, true);
  await b.ends();
});

test('a mind may say no, and harm is not even put to it', async () => {
  const { asked, minds } = minded(() => plan({ will: 'no', say: 'No. My feet are on holiday.' })), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1);
  assert.deepEqual(await ann.sends({ goal: null }, words('go and see the far end')), { say: 'No. My feet are on holiday.' });
  assert.deepEqual(await ann.sends({ goal: null }, words("burn Loth's boat")), { no: 'harm' });
  assert.equal(asked.length, 1);
  assert.equal(b.worldOf(party).errand ?? null, null);
  await b.ends();
});

test('one who was rude gets a no, and by halves once they have said sorry', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1), row = (what, ago) => [0, 'rar', what, '', Date.now() - ago];
  assert.deepEqual(await ann.sends({ goal: See }, words('go', { rows: [row('rude', 9000)] })), { no: 'wronged' });
  assert.equal((await ann.sends({ goal: See }, words('go', { rows: [row('rude', 9000), row('sorry', 3000)] }))).halves, true);
  await b.ends();
});

test('two ask in the same moment: the first has him', async () => {
  const { asked, minds } = minded(() => plan(), 120), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1), ben = await b.comes(party, 2), [a, c] = await Promise.all([ann.sends({ goal: null }, words('fetch me driftwood')), wait(30).then(() => ben.sends({ goal: null }, words('go and see the far end')))]);
  assert.ok(a.n);
  assert.deepEqual(c, { no: 'out' });
  assert.equal(asked.length, 1);
  await b.ends();
});

test('when a step fails a mind is asked once for another way, and never while he walks', async () => {
  const { asked, minds } = minded((a) => (/So far:/.test(a.now) ? plan({ steps: [step('go', 'palms'), step('fetch', 'coconut'), step('back'), step('tell')] }) : plan())), b = await begun({ minds }), party = await b.makes(), ann = await b.comes(party, 1);
  await ann.sends({ goal: null }, words('fetch me driftwood'));
  empties(b.worldOf(party), Date.now() + b.clock.ahead);
  for (let i = 0; i < 400 && b.worldOf(party).errand; i++) {
    if (b.worldOf(party).errand.steps.at(-1)?.tool === 'wonders' && asked.length < 2) await until(() => asked.length > 1);
    b.clock.ahead += 1000;
    await wait(25);
  }
  await until(() => ann.last().tale);
  assert.deepEqual(ann.last().tale.has, ['coconut', 1]);
  assert.equal(ann.last().tale.found.some(([what, thing]) => what === 'went' && thing === 'kas'), false, 'the mind went straight to the palms, the rules would have asked Kas');
  assert.equal(asked.length, 2);
  await b.ends();
});

test('what makes no sense sends nobody', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1);
  for (const o of [{}, { goal: { does: 'burn', thing: 'raft' } }, { goal: See, at: 'here' }, { goal: { does: 'see', thing: 'the moon' } }]) assert.equal(await ann.sends(o), null);
  for (const w of [{ do: 'back' }, { do: 'told', k: 'x' }, { do: 'fly' }, {}]) ann.tells({ t: 'errand', ...w });
  assert.equal(ann.last().errand, null);
  assert.ok((await ann.sends({ goal: See })).n);
  await b.ends();
});
