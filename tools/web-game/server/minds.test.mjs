// The minds on the server: a page that sits in a party asks and is answered, whatever is wrong, late, refused or too dear ends as "let the rules answer", the purse counts and sinks, the owner alone sees it, what was done with the people is told to the whole party, and nothing of a key is anywhere. The API is a made one that is asked as the real package asks it. Run: node --test tools/web-game/server/minds.test.mjs
import assert from 'node:assert/strict';
import { mkdtempSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import Anthropic from '@anthropic-ai/sdk';
import { paged } from '../room/pages.mjs';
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
  const folder = mkdtempSync(join(tmpdir(), 'purse-')), purse = new Purse({ limits: { month: 1, day: 0.5, party: 0.3, address: 0.4 }, folder, clock: () => now });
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
  assert.doesNotMatch(readFileSync(join(folder, 'purse.json'), 'utf8'), /party|address/);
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

test('the API is asked by its own package: the unchanging first and kept, no thinking, a shape, one try more, and a refusal is a nothing', async () => {
  const asked = [], replies = [[529, { type: 'error', error: { type: 'overloaded_error', message: 'busy' } }], [200, { stop_reason: 'end_turn', text: JSON.stringify(Good) }], [200, { stop_reason: 'refusal', text: '' }], [200, { stop_reason: 'max_tokens', text: '{"deed":' }]];
  const api = createServer((q, r) => {
    let body = '';
    q.on('data', (d) => (body += d)).on('end', () => {
      asked.push({ path: q.url, key: q.headers['x-api-key'], body: JSON.parse(body) });
      const [code, said] = replies.shift(), message = code === 200 ? { id: 'msg_1', type: 'message', role: 'assistant', model: 'm', content: said.text ? [{ type: 'text', text: said.text }] : [], stop_reason: said.stop_reason, stop_sequence: null, usage: { input_tokens: 500, output_tokens: 80, cache_read_input_tokens: 900, cache_creation_input_tokens: 0 } } : said;
      r.writeHead(code, { 'content-type': 'application/json', 'retry-after-ms': '10' }).end(JSON.stringify(message));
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
  assert.equal((await m.thinks(told(), who)).deed, 'nothing');
  assert.equal(await m.thinks(told(), who), null);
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
