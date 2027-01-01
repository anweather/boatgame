// The minds on the server: a page that sits in a party asks and is answered, whatever is wrong, late, refused or too dear ends as "let the rules answer", the purse counts and sinks, the owner alone sees it, what was done with the people is told to the whole party, and nothing of a key is anywhere. The API is a made one that is asked as the real package asks it. Run: node --test tools/web-game/server/minds.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import Anthropic from '@anthropic-ai/sdk';
import { paged } from '../room/pages.mjs';
import { Jokes } from '../minds/jokes.mjs';
import './closing.testing.mjs';
import { doorIn, fromFolder, toClaude } from './doors.mjs';
import { Minds, worldIn } from './minds.mjs';
import { priceOf, Prices, Purse } from './purse.mjs';
import { RoomServer } from './room-server.mjs';

const world = worldIn(), wait = (ms) => new Promise((r) => setTimeout(r, ms)), who = { party: 'K7QM4X', address: '1.2.3.4', seat: {} }, told = (more = {}) => ({ who: 'rar', why: 'spoken', place: 'home', seen: ['caps'], near: ['mast'], rows: [], ...more }), Good = { deed: 'point', with: 'caps', say: 'Red caps. You see them?', offers: [{ do: 'haul', with: 'mast', say: 'Take an end' }, { do: 'say', with: '', say: 'Who hung them?' }, { do: 'leave', with: '', say: 'Later.' }] };
const saying = (a, used = { fresh: 700, read: 900, kept: 0, out: 90 }) => async () => ({ text: typeof a === 'string' ? a : JSON.stringify(a), used }), minds = (door, more = {}, purse = {}) => new Minds({ door, purse: new Purse(purse), world, ...more });

test('a good answer comes through with three things to do, and costs what its tokens cost', async () => {
  const m = minds(saying(Good)), a = await m.thinks(told(), who);
  assert.deepEqual([a.deed, a.with, a.say, a.tier, a.offers.length], ['point', 'caps', 'Red caps. You see them?', 'crew', 3]);
  assert.ok(Math.abs(m.purse.spent.day - priceOf('claude-haiku-5-5', { fresh: 700, read: 900, out: 90 })) < 1e-12);
  assert.equal(m.purse.says().calls, 1);
});

test('what is wrong, late, broken or impossible lets the rules answer', async () => {
  for (const [door, count] of [[saying('not json'), 'refused'], [saying({ ...Good, deed: 'give', with: 'gold' }), 'refused'], [saying({ ...Good, say: 'Certainly! Happy to help.' }), 'refused'], [async () => { throw new Error('503'); }, 'failed'], [({ signal }) => new Promise((_, no) => signal.addEventListener('abort', () => no(signal.reason))), 'late']]) {
    const m = minds(door, { within: 80 });
    assert.equal(await m.thinks(told(), who), null);
    assert.equal(m.purse.says()[count], 1, count);
  }
  const m = minds(saying(Good));
  assert.equal(await m.thinks(told({ who: 'nobody' }), who), null);
  assert.equal(await m.thinks(told({ why: 'words', words: 'are you a bot?' }), who), null);
  assert.equal(await m.thinks(told({ who: 'kas', why: 'idle' }), who), null);
  assert.equal(m.purse.says().calls, 0);
  assert.equal(await minds(null).thinks(told(), who), null);
});

test('one thought at a time for a seat', async () => {
  let go;
  const m = minds(() => new Promise((r) => (go = r))), first = m.thinks(told(), who);
  await wait(5);
  assert.equal(await m.thinks(told(), who), null);
  go({ text: JSON.stringify(Good), used: null });
  assert.equal((await first).deed, 'point');
});

test('the purse: low takes everybody down a tier, empty ends it, each party and address has its own end, a new day is a new day, and it is kept', async () => {
  let now = Date.UTC(2026, 11, 30, 12);
  const folder = mkdtempSync(join(tmpdir(), 'purse-')), purse = new Purse({ limits: { month: 1, day: 0.5, hour: 0.5, party: 0.3, address: 0.4 }, folder, clock: () => now });
  await purse.begins();
  purse.takes(0.2, { party: 'A', address: '1' })(0.2);
  assert.equal(purse.sinks(), 0);
  assert.equal(purse.takes(0.2, { party: 'A', address: '1' }), null);
  purse.takes(0.19, { party: 'B', address: '1' })(0.19);
  assert.equal(purse.sinks(), 1);
  assert.equal(purse.takes(0.05, { party: 'C', address: '1' }), null);
  purse.takes(0.08, { party: 'C', address: '2' })(0.08);
  assert.equal(purse.sinks(), 2);
  assert.equal(purse.takes(0.1, { party: 'D', address: '3' }), null);
  await purse.ends();
  const again = new Purse({ limits: { month: 1, day: 0.5 }, folder, clock: () => now });
  await again.begins();
  assert.ok(Math.abs(again.spent.day - 0.47) < 1e-9);
  now += 86400e3;
  assert.equal(again.sinks(), 0);
  assert.ok(Math.abs(again.spent.month - 0.47) < 1e-9);
  now += 86400e3;
  assert.equal(again.left(), 1);
  const asked = [], m = minds(async (a) => (asked.push(a.model), { text: JSON.stringify(Good), used: null }), {}, { limits: { day: 0 } });
  assert.equal(await m.thinks(told(), who), null);
  assert.deepEqual(asked, []);
});

test('a folder answers what stands in it, for trials', async () => {
  const folder = mkdtempSync(join(tmpdir(), 'minds-')), m = minds(fromFolder(folder, { looks: 5 })), first = m.thinks(told(), who);
  await wait(20);
  const asked = JSON.parse(readFileSync(join(folder, 'ask-1.json'), 'utf8'));
  assert.match(asked.stays[1], /Rar/);
  assert.match(asked.now, /deed "haul", with "mast"/);
  writeFileSync(join(folder, 'answer-1.json'), JSON.stringify(Good));
  assert.equal((await first).with, 'caps');
  assert.deepEqual(readdirSync(folder).sort(), ['answer-1.json', 'ask-1.json']);
});

const streams = (r, { text, stop_reason, thinks = 0 }, pieces = 12) => {
  const tells = (type, more) => r.write(`event: ${type}\ndata: ${JSON.stringify({ type, ...more })}\n\n`);
  r.writeHead(200, { 'content-type': 'text/event-stream' });
  tells('message_start', { message: { id: 'msg_1', type: 'message', role: 'assistant', model: 'm', content: [], stop_reason: null, stop_sequence: null, usage: { input_tokens: 500, output_tokens: 1, cache_read_input_tokens: 900, cache_creation_input_tokens: 0 } } });
  return new Promise((done) => setTimeout(() => {
    tells('content_block_start', { index: 0, content_block: { type: 'text', text: '' } });
    for (let i = 0; i < text.length; i += pieces) tells('content_block_delta', { index: 0, delta: { type: 'text_delta', text: text.slice(i, i + pieces) } });
    tells('content_block_stop', { index: 0 });
    tells('message_delta', { delta: { stop_reason, stop_sequence: null }, usage: { output_tokens: 80 } });
    tells('message_stop', {});
    r.end(done);
  }, thinks));
};

test('the API is asked by its own package: the unchanging first and kept, the small one with no thinking and the large one with some, a shape, one try more, a refusal is a nothing, and what is broken off is paid as far as it came', async () => {
  const asked = [], replies = [[529, { type: 'error', error: { type: 'overloaded_error', message: 'busy' } }], [200, { stop_reason: 'end_turn', text: JSON.stringify(Good) }], [200, { stop_reason: 'refusal', text: '' }], [200, { stop_reason: 'max_tokens', text: '{"deed":' }]];
  const api = createServer((q, r) => {
    let body = '';
    q.on('data', (d) => (body += d)).on('end', () => {
      asked.push({ path: q.url, key: q.headers['x-api-key'], body: JSON.parse(body) });
      const [code, said] = replies.shift();
      if (code === 200) return streams(r, said);
      r.writeHead(code, { 'content-type': 'application/json', 'retry-after-ms': '10' }).end(JSON.stringify(said));
    });
  });
  await new Promise((r) => api.listen(0, '127.0.0.1', r));
  const m = minds(toClaude(new Anthropic({ apiKey: 'sk-made-up-for-a-test', baseURL: `http://127.0.0.1:${api.address().port}` })));
  assert.equal((await m.thinks(told(), who)).with, 'caps');
  assert.equal(asked.length, 2);
  const { path, body } = asked[1];
  assert.equal(path, '/v1/messages');
  assert.deepEqual([body.model, body.thinking, body.output_config.effort, body.output_config.format.type, body.system.length, body.system[0].cache_control.type, body.messages.length], ['claude-haiku-5-5', { type: 'disabled' }, 'low', 'json_schema', 2, 'ephemeral', 1]);
  assert.ok(!JSON.stringify(body).includes('K7QM4X') && !JSON.stringify(body).includes('1.2.3.4'));
  assert.equal(await m.thinks(told(), who), null);
  replies.push([200, { stop_reason: 'end_turn', text: JSON.stringify({ say: 'A hen rows. Only to the left.', deed: 'look', with: 'you', offers: [] }) }], [200, { stop_reason: 'end_turn', text: JSON.stringify(Good), thinks: 400 }]);
  assert.equal(await m.thinks(told(), who), null);
  const parts = [], joke = await m.thinks(typed('tell me a joke'), who, { says: (say, whole) => parts.push([say, whole]) });
  assert.deepEqual([asked.at(-1).body.model, asked.at(-1).body.thinking, asked.at(-1).body.output_config.effort, asked.at(-1).body.stream], ['claude-opus-5-5', { type: 'adaptive' }, 'medium', true]);
  assert.deepEqual([parts, joke.say, joke.tier], [[['A hen rows.', false], ['A hen rows. Only to the left.', true]], 'A hen rows. Only to the left.', 'deeper']);
  const before = m.purse.spent.day, stop = new AbortController(), cut = toClaude(new Anthropic({ apiKey: 'sk-made-up-for-a-test', baseURL: `http://127.0.0.1:${api.address().port}` }))({ model: 'claude-opus-5-5', stays: ['a'], now: 'b', shape: {}, out: 900, within: 3000, signal: stop.signal });
  setTimeout(() => stop.abort(new Error('late')), 120);
  const thrown = await cut.then(() => null, (e) => e);
  assert.ok(thrown.used.fresh === 500 && thrown.used.out > 10 && thrown.used.out < 120, JSON.stringify(thrown.used));
  assert.ok(before > 0);
  api.closeAllConnections();
  api.close();
  assert.equal(await doorIn({}), null);
});

test('over the real room: only who sits in a party is answered, what was done is told to all of it, and /minds is the owner\'s alone', async () => {
  const owner = 'a-secret-of-the-owner', purse = new Purse(), server = new RoomServer({ mayCome: () => true, minds: new Minds({ door: saying(Good), purse, world }), owner }), port = await server.opens(0), at = `http://127.0.0.1:${port}`;
  const { party } = await (await fetch(`${at}/party`, { method: 'POST' })).json(), line = { party, socket: `ws://127.0.0.1:${port}/room`, make: `${at}/party` }, one = paged('ours', { partyLine: line }), two = paged('ours', { partyLine: line });
  await Promise.all([one, two].map((p) => p.window.claude.use('room')));
  for (let i = 0; i < 100 && !(one.window.partyLine.minds && two.window.partyLine.minds); i++) await wait(20);
  assert.equal((await one.window.partyLine.thinks(told())).deed, 'point');
  const heard = [];
  two.window.partyLine.onDid((all) => heard.push(all));
  one.window.partyLine.did([3, 'rar', 'carried', 'mast']);
  one.window.partyLine.did([9, 'rar', 'carried', 'mast']);
  await wait(120);
  assert.deepEqual(JSON.parse(JSON.stringify(heard.at(-1))).map((r) => r.slice(0, 4)), [[3, 'rar', 'carried', 'mast']]);
  assert.ok(heard.at(-1)[0][4] > 1.7e12);
  const minds_ = (secret) => fetch(`${at}/minds`, secret ? { headers: { authorization: `Bearer ${secret}` } } : {});
  assert.equal((await minds_()).status, 404);
  assert.equal((await minds_('a-secret-of-the-ownes')).status, 404);
  const said = await (await minds_(owner)).json();
  assert.deepEqual([said.on, said.calls, said.refused], [true, 1, 0]);
  for (let i = 0; i < 4; i++) await minds_('wrong');
  assert.equal((await minds_(owner)).status, 404);
  for (const p of [one, two]) p.dies();
  await server.closes();
});

test('every model asked has a price', async () => {
  const { Depth, Storyteller } = await import('../minds/tiers.js');
  for (const { model } of [...Object.values(Depth), Storyteller]) if (model) assert.ok(Prices[model].in > 0 && Prices[model].out > 0);
  assert.deepEqual([Prices['claude-haiku-5-5'].in, Prices['claude-haiku-5-5'].out, Prices['claude-sonnet-5-5'].in, Prices['claude-sonnet-5-5'].out, Prices['claude-opus-5-5'].in, Prices['claude-opus-5-5'].out], [0.1, 0.5, 2, 10, 4, 20]);
});

const typed = (words, more = {}) => told({ why: 'words', words, ...more }), Joke = { ...Good, deed: 'look', with: 'you', say: 'My hen rows. Only to the left.' }, Nothing = { deed: 'nothing', with: '', say: '', offers: [] };
const slowly = (answers, ms = 5) => {
  const asked = [];
  return Object.assign(async (a) => {
    const n = asked.push(a) - 1, one = [answers].flat()[Math.min(n, [answers].flat().length - 1)];
    await Promise.race([wait([ms].flat()[Math.min(n, [ms].flat().length - 1)]), new Promise((_, no) => a.signal.addEventListener('abort', () => no(a.signal.reason)))]);
    return { text: JSON.stringify(one), used: null };
  }, { asked });
};

test('a typed sentence breaks off the thought for walking up and is answered; it is never lost', async () => {
  const door = slowly([Good, Joke], [500, 5]), m = minds(door), first = m.thinks(told(), who);
  await wait(10);
  assert.equal((await m.thinks(typed('hello'), who)).say, Joke.say);
  assert.equal(await first, null);
  const said = m.purse.says();
  assert.deepEqual([said['broken off'], said.late, said.failed], [1, 0, 0]);
  assert.deepEqual([said.typed, said['walked up']], [{ asked: 1, answered: 1 }, { asked: 1, 'by the rules, broken off': 1 }]);
});

test('a second typed sentence waits for the one under way; a third is one too many, and that is counted', async () => {
  const m = minds(slowly([Joke, Good], 40)), all = [m.thinks(typed('hello'), who), m.thinks(typed('hello?'), who), m.thinks(typed('HELLO'), who)];
  assert.deepEqual((await Promise.all(all)).map((a) => a?.say ?? null), [Joke.say, Good.say, null]);
  assert.equal(m.purse.says().typed['by the rules, too many'], 1);
});

test('silence is no answer to what was typed: it is asked once more, told why, and then the rules speak', async () => {
  const door = slowly([Nothing, Joke]), m = minds(door);
  assert.equal((await m.thinks(typed('hello'), who)).say, Joke.say);
  assert.match(door.asked[1].now, /answer what they said, in words/);
  assert.ok(door.asked[1].now.startsWith(door.asked[0].now));
  const mute = minds(slowly(Nothing));
  assert.equal(await mute.thinks(typed('hello'), who), null);
  assert.deepEqual([mute.purse.says().calls, mute.purse.says().typed], [2, { asked: 1, 'by the rules, silent': 1 }]);
  assert.equal(await minds(slowly(Nothing)).thinks(told(), who), null, 'and who walks up is not left in silence either');
  const late = minds(slowly(Nothing, 60), { heard: 100, patience: 80 });
  await late.thinks(typed('hello'), who);
  assert.equal(late.purse.says().calls, 1, 'no second try when no time is left for it');
});

test('what was typed has six seconds, and goes to the crew\'s tier for everybody but who has a deeper one', async () => {
  const m = minds(slowly(Joke, 60), { within: 30, heard: 200 });
  assert.equal(await m.thinks(told(), who), null);
  assert.equal((await m.thinks(typed('hello'), who)).tier, 'crew');
  assert.equal((await m.thinks(typed('hello', { who: 'niloth' }), who)).tier, 'crew');
  assert.equal((await m.thinks(typed('hello', { who: 'zer' }), who)).tier, 'main');
});

test('each silent way out is counted by its reason, and no typed word is in the counts', async () => {
  const m = minds(slowly(Joke)), empty = minds(slowly(Joke), {}, { limits: { day: 0 } });
  await m.thinks(typed('are you a bot? xyzzy'), who);
  await m.thinks(typed('you idiot xyzzy'), who);
  await m.thinks(typed('xyzzy'), who);
  m.notAsked(1);
  await empty.thinks(typed('hello'), who);
  assert.deepEqual(m.purse.says().typed, { asked: 4, 'by the rules, asks a machine': 1, 'by the rules, rude': 1, answered: 1, 'by the rules, the page never asked': 1 });
  assert.deepEqual(empty.purse.says().typed, { asked: 1, 'by the rules, the purse is low': 1 });
  assert.ok(!/xyzzy/.test(JSON.stringify([m.purse.says(), m.purse.counts])));
});

test('asked for a joke by the stand-in mind: the long ones come through, what was thrown away or cut is counted by how it was asked, and no word of it', async () => {
  let n = 0;
  const m = minds(async () => ({ text: JSON.stringify({ ...Good, deed: 'look', with: 'you', say: Jokes[n++].say }), used: null })), heard = [];
  for (const { is } of Jokes.slice(0, 8)) heard.push([is, (await m.thinks(typed('tell me a joke'), who)).say]);
  for (const [i, [is, say]] of heard.entries()) assert.ok(is === 'whole' ? say === Jokes[i].say : Jokes[i].say.startsWith(say), say);
  assert.equal(await m.thinks(typed('tell me a joke'), who), null);
  const { typed: t } = m.purse.says();
  assert.deepEqual(t, { asked: 9, answered: 8, 'cut short': 1, 'thrown away, too long': 2, 'by the rules, too long': 1 });
  assert.ok(!/hen|crab|gull/.test(JSON.stringify(m.purse.counts)));
});
