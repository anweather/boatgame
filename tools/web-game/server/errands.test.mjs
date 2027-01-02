// Errands on the real room server: one for a world, told to everybody there and its tale to whoever sent him alone; the page may close and the server begin again while he is out, and he is where the clock says; he is called back by whoever sent him; two who both want him; what was typed is kept nowhere. Where a mind stands behind it the door is a made one. Run: node --test tools/web-game/server/errands.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import './closing.testing.mjs';
import { remembers } from './minds.mjs';
import { RoomServer } from './room-server.mjs';
import { Worlds } from './worlds.mjs';

const key = (n) => String(n).padStart(32, '0'), wait = (ms) => new Promise((r) => setTimeout(r, ms)), until = async (f, ms = 4000) => {
  for (const end = Date.now() + ms; Date.now() < end; await wait(10)) {
    const v = f();
    if (v) return v;
  }
  throw new Error(`waited for ${f}`);
};
const Seat = [1320.9, 871.6], See = { does: 'see', thing: 'far' };

export async function begun({ folder = mkdtempSync(join(tmpdir(), 'errands-')), minds = null, ahead = 0 } = {}) {
  const clock = { ahead }, time = () => Date.now() + clock.ahead, { WebSocket } = await import('ws'), worlds = await new Worlds(folder, { time, room: { writes: 30, looks: 10 } }).begins(), server = new RoomServer({ worlds, remembers, minds, time, limits: { born: 0, look: 20 } }), port = await server.opens(0), at = `http://127.0.0.1:${port}`;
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

test('what makes no sense sends nobody', async () => {
  const b = await begun(), party = await b.makes(), ann = await b.comes(party, 1);
  for (const o of [{}, { goal: { does: 'burn', thing: 'raft' } }, { goal: See, at: 'here' }, { goal: { does: 'see', thing: 'the moon' } }]) assert.equal(await ann.sends(o), null);
  for (const w of [{ do: 'back' }, { do: 'told', k: 'x' }, { do: 'fly' }, {}]) ann.tells({ t: 'errand', ...w });
  assert.equal(ann.last().errand, null);
  assert.ok((await ann.sends({ goal: See })).n);
  await b.ends();
});
