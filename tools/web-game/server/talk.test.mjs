// A talk on the server: the large model thinks about what counts and its line is told sentence by sentence, nothing said is taken back, the small one stands in when it is late, refused or too dear, one answer is thought ahead and never holds up a real one, a knock-knock's end is there when it is asked for, and the owner sees how long each kind of talk took. The door is a made one. Run: node --test tools/web-game/server/talk.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import './closing.testing.mjs';
import { Minds, worldIn } from './minds.mjs';
import { mostOf, Purse } from './purse.mjs';
import { stands } from '../minds/prompt.js';

const world = worldIn(), wait = (ms) => new Promise((r) => setTimeout(r, ms)), who = { party: 'K7QM4X', address: '1.2.3.4', seat: {} }, told = (more = {}) => ({ who: 'rar', why: 'spoken', place: 'home', seen: ['caps'], near: ['mast'], rows: [], ...more }), typed = (words, more = {}) => told({ why: 'words', words, talk: [[0, words]], ...more }), taps = (say, more = {}) => told({ why: 'said', chose: { with: '', say }, talk: [[0, say]], ...more });
const line = (say, more = {}) => JSON.stringify({ say, deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Go on.' }, { do: 'sit', with: '', say: '' }, { do: 'leave', with: '', say: 'Later.' }], then: '', ...more }), Large = 'claude-opus-5-5', Small = 'claude-haiku-5-5', Middle = 'claude-sonnet-5-5';

function door(of) {
  const asked = [];
  return Object.assign(async (a) => {
    asked.push(a);
    const { thinks = 0, text = line('Small and quick.'), each = 0, pieces = 8 } = of(a, asked.length) ?? {}, ends = new Promise((_, no) => a.signal.addEventListener('abort', () => no(a.signal.reason)));
    ends.catch(() => {});
    await Promise.race([wait(thinks), ends]);
    for (let i = pieces; i < text.length + pieces; i += pieces) {
      if (each) await Promise.race([wait(each), ends]);
      a.hears?.(text.slice(0, i));
    }
    return { text, used: { fresh: 900, read: 3000, kept: 0, out: 300 } };
  }, { asked });
}
const minds = (d, more = {}, limits = {}) => new Minds({ door: d, purse: new Purse({ limits }), world, ...more }), hears = async (m, p, more = {}) => {
  const parts = [], a = await m.thinks(p, who, { says: (say, whole) => parts.push([say, whole]), ...more });
  return { a, parts };
};

test('what counts is thought about by the large one, and told sentence by sentence', async () => {
  const d = door(({ model }) => model === Large && { text: line('She lost her mast and kept you. I have known better boats do it the other way round.'), each: 1 }), m = minds(d), { a, parts } = await hears(m, typed('this raft is garbage'));
  assert.deepEqual(d.asked.map((x) => [x.model, x.effort]), [[Large, 'low']]);
  assert.deepEqual(parts, [['She lost her mast and kept you.', false], [a.say, true]]);
  assert.equal(a.offers[0].say, 'Go on.');
  assert.equal((await m.thinks(typed('hello'), who)).tier, 'crew');
  assert.equal(d.asked.at(-1).model, Small);
});

test('a first sentence waits for the rest when it only opens, and is not said when nobody here would say it', async () => {
  for (const [say, parts] of [['Why did the net go home? It had had enough of holes.', [[true]]], ['As an AI I cannot row. But look.', []], ['He said "stay. Then he went.', [[true]]]]) {
    const { parts: heard } = await hears(minds(door(({ model }) => model === Large && { text: line(say) })), typed('this raft is garbage'));
    assert.deepEqual(heard.filter(([t]) => say.startsWith(t)).map(([, whole]) => [whole]), parts, say);
  }
});

test('what has been said aloud is never taken back: a rest that will not do is left out', async () => {
  for (const rest of ['Visit www.raft.com now.', `${'and on '.repeat(50)}.`]) {
    const { a, parts } = await hears(minds(door(({ model }) => model === Large && { text: line(`She floats, mostly. ${rest}`) })), typed('this raft is garbage'));
    assert.deepEqual([parts, a.say], [[['She floats, mostly.', false]], 'She floats, mostly.']);
    assert.equal(a.offers.length, 3);
  }
  const broke = minds(door(({ model }) => model === Large && { text: line('She floats, mostly. Then nothing more comes of it at all.'), each: 30 })), parts = [];
  const a = broke.thinks(typed('this raft is garbage'), who, { says: (say) => (parts.push(say), [...broke.asking.values()][0].stop.abort(new Error('late'))) });
  assert.equal((await a).say, 'She floats, mostly.');
  assert.equal((await minds(door(({ model }) => model === Large && { text: line('Visit www.raft.com now.') })).thinks(typed('this raft is garbage'), who)).say, 'Small and quick.', 'and what is refused before a word is said is answered by another');
});

test('the middle one stands in when the large one is late, the small one for that; with none the rules speak', async () => {
  const late = door(({ model }) => (model === Large ? { thinks: 5000 } : { thinks: 20 })), m = minds(late, { slower: 0.02, spare: 40 }), { a, parts } = await hears(m, typed('this raft is garbage'));
  assert.deepEqual([a.say, a.tier, parts], ['Small and quick.', 'middle', [['Small and quick.', true]]]);
  assert.deepEqual(late.asked.map((x) => x.model), [Large, Middle]);
  const mute = door(({ model }) => (model === Large ? { thinks: 5000 } : model === Middle ? { text: line('') } : null)), q = minds(mute, { slower: 0.02, spare: 20 });
  assert.equal((await q.thinks(typed('this raft is garbage'), who)).tier, 'crew');
  assert.deepEqual(mute.asked.map((x) => x.model), [Large, Middle, Small]);
  assert.equal(m.purse.says().late, 1);
  const soon = door(({ model }) => model === Large && { thinks: 30, text: line('Large, and in time.') }), n = minds(soon, { spare: 5 });
  assert.equal((await n.thinks(typed('this raft is garbage'), who)).say, 'Large, and in time.', 'the one that was asked to be safe is not heard');
  assert.equal(await minds(door(() => ({ thinks: 5000 })), { slower: 0.01, spare: 10, patience: 30 }).thinks(typed('this raft is garbage'), who), null);
});

test('as a party or a day runs low the large one is asked first no more, and too dear for what is left it is not asked', async () => {
  const d = door(() => null), m = minds(d, {}, { party: 0.2 });
  m.purse.takes(0.155, { party: who.party, address: 'x' })(0.155);
  const first = await m.thinks(typed('this raft is garbage'), who);
  assert.equal(first.tier, 'middle');
  m.purse.takes(0.028, { party: who.party, address: 'x' })(0.028);
  assert.equal((await m.thinks(typed('this raft is garbage'), who)).tier, 'crew');
  assert.deepEqual(d.asked.map((a) => a.model), [Middle, Small]);
  assert.equal(await m.thinks(taps('Why?'), who, { ahead: true }), null);
  const e = door(() => null), most = mostOf(Large, { stays: stands(world, 'rar', 'deep'), now: '', out: 1600 }), n = minds(e, {}, { party: most * 0.9 });
  assert.equal((await n.thinks(typed('this raft is garbage'), who)).tier, 'middle');
  assert.deepEqual(e.asked.map((a) => a.model), [Middle]);
  const f = door(() => null), poor = minds(f, {}, { party: mostOf(Middle, { stays: stands(world, 'rar', 'middle'), now: '', out: 700 }) * 0.9 });
  assert.equal((await poor.thinks(typed('this raft is garbage'), who)).tier, 'crew', 'and with less than the middle one costs the small one is asked');
});

test('one answer is thought ahead: beside a real one, dropped for what is really said, and never for what was typed', async () => {
  const d = door((a) => ({ thinks: /Just now: The player says: "Why\?"/.test(a.now) ? 60 : 5 })), m = minds(d), ahead = m.thinks(taps('Why?'), who, { ahead: true });
  assert.equal((await ahead).say, 'Small and quick.');
  const dropped = m.thinks(taps('Why?'), who, { ahead: true });
  await wait(10);
  assert.equal((await m.thinks(typed('hello'), who)).say, 'Small and quick.');
  assert.equal(await dropped, null);
  assert.equal(await m.thinks(typed('hello'), who, { ahead: true }), null);
  assert.equal((await m.thinks(told({ fresh: true }), who, { ahead: true })).tier, 'deep', 'a greeting is thought out while one still walks up');
  m.hadReady(1);
  assert.deepEqual(m.purse.says()['thought ahead'], { asked: 4, 'not, broken off': 1, 'not, nothing to say': 1, taken: 1 });
  assert.ok(!('chosen' in m.purse.says() && m.purse.says().chosen.asked), 'nobody has said it yet');
});

test('a knock-knock: the knock is there at once, the name is thought out with its end, and the end is there when it is asked for', async () => {
  const d = door(({ now }) => ({ text: /Now comes the end/.test(now) ? line('Mast be the wind again.') : line('Mast.', { then: 'Mast you always come home without one?' }) })), m = minds(d), talk = [[0, 'tell me a knock knock joke']], says = (p) => hears(m, p), knocks = await says(typed('tell me a knock knock joke'));
  assert.match(knocks.a.say, /Knock, knock/);
  assert.equal(d.asked.length, 0);
  talk.push([1, knocks.a.say], [0, "Who's there?"]);
  const name = await says(taps("Who's there?", { talk: [...talk] }));
  assert.deepEqual([name.a.say, name.a.offers[0].say, name.parts, d.asked[0].model], ['Mast.', 'Mast who?', [['Mast.', true]], Large]);
  talk.push([1, 'Mast.'], [0, 'mast who']);
  const end = await says(typed('mast who', { talk: [...talk] }));
  assert.equal(end.a.say, 'Mast you always come home without one?');
  assert.equal(d.asked.length, 1, 'nobody had to be asked for it');
  const other = { ...who, seat: {} };
  assert.equal((await m.thinks(typed('mast who', { talk: [...talk] }), other)).say, 'Mast be the wind again.');
  assert.equal(d.asked.length, 2, 'whoever was not there when it was made up gets one made anew');
});

test('the owner sees how long each kind of talk took, the last ten, middle and worst, and no word of it', async () => {
  const d = door(({ model }, n) => (model === Large ? { thinks: 10 * n, text: line('She floats, mostly. And so do you.'), each: 2 } : null)), m = minds(d);
  for (let i = 0; i < 3; i++) await m.thinks(typed('this raft is garbage'), who);
  await m.thinks(typed('tell me a joke'), who);
  const how = m.purse.says()['how long, the last ten of each kind'];
  assert.deepEqual([Object.keys(how), how.typed.of], [['typed', 'joke'], 3]);
  assert.ok(how.typed['ms to the first word'].middle >= 18 && how.typed['ms to the first word'].middle < how.typed['ms to the whole line'].middle && how.typed['ms to the whole line'].worst >= how.typed['ms to the whole line'].middle, JSON.stringify(how));
  for (let i = 0; i < 12; i++) m.purse.timed('joke', 1, 2);
  assert.equal(m.purse.says()['how long, the last ten of each kind'].joke.of, 10);
  assert.ok(!/garbage|floats/.test(JSON.stringify(m.purse.says())));
});
