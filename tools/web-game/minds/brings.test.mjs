// What one of the people brings up by themselves: a hint made for this player in three steps, never while things go well and never two in a row; news that spreads by raft and is told once; what one wears, from fixed lists, when it is new. Run: node --test tools/web-game/minds/brings.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import { asksWhatToDo, Bands, bringsUp, happens, hintFor, Hints, isNews, News, nextFor, speaksOfNews, spreads, Waits, wearsOf, wornAs } from './brings.js';
import { passes } from './deeds.js';
import { worldOf } from './hears.mjs';
import { sound } from './moment.js';
import { now } from './prompt.js';

const world = worldOf(), Now = Date.UTC(2027, 0, 2, 12), Minute = 60e3, at = (more = {}) => sound({ who: 'loth', why: 'spoken', place: 'home', seen: ['caps', 'mountain'], near: ['mast', 'sea'], rows: [], day: 1, ...more }, world, Now), says = (words, more) => at({ why: 'words', words, ...more }), me = 'a'.repeat(20), other = 'b'.repeat(20);

test('the one next thing this player has not found, in the order one would', () => {
  assert.equal(nextFor().id, 'mast');
  assert.equal(nextFor({ did: ['mast'] }).id, 'caps');
  assert.equal(nextFor({ did: ['mast'], places: ['caps'] }).id, 'lantern');
  assert.equal(nextFor({}, [[0, 'rar', 'carried', 'mast', 1], [0, 'rar', 'sailed', 'caps', 1], [0, 'rar', 'hung', 'lantern', 1]]).id, 'mountain', 'what was done before anything was counted counts');
  assert.equal(nextFor({ did: ['mast', 'hung', 'blew', 'sawed'], places: ['caps', 'mountain', 'salt'] }), null);
  for (const h of Hints) {
    assert.ok(h.who.every((id) => world.people.has(id)) && (!h.place || world.sails(h.place)), h.id);
    assert.ok(world.steering.words.hints[h.id].plain, h.id);
  }
});

test('three steps over time: none while things go well, a look, then a remark, never two in a row; plain when asked', () => {
  const kept = (played, hint = null, newAt = 0) => ({ stats: { newAt }, hint, played }), step = (m, k) => hintFor(m, k)?.step ?? 0;
  assert.equal(step(at(), kept(2 * Minute)), 0);
  assert.equal(step(at(), kept(30 * Minute, null, 28 * Minute)), 0, 'something new was found two minutes ago');
  assert.equal(step(at(), kept(6 * Minute)), 1);
  const first = { id: 'mast', step: 1, at: 6 * Minute };
  assert.equal(step(at(), kept(8 * Minute, first)), 0, 'not two in a row');
  assert.equal(step(at(), kept(6 * Minute + Waits.between, first)), 2);
  assert.equal(step(at(), kept(9.5 * Minute, first, 1 * Minute)), 0);
  assert.equal(step(at({ who: 'zer' }), kept(6 * Minute)), 0, 'only who would know it');
  for (const words of ['what should I do?', 'what now', "I'm stuck", 'is there anything to do']) assert.equal(step(says(words, { who: 'zer' }), kept(0)), 3, words);
  for (const words of ['what is that?', 'this raft is garbage', 'hello']) assert.ok(!asksWhatToDo(words), words);
});

test('a look is done by the game and not told; a remark and plain words stand before the mind', () => {
  const hint = (id, step) => ({ ...Hints.find((h) => h.id === id), step }), line = { say: 'Mm. Tide is turning.', deed: 'look', with: 'you', offers: [] };
  const looks = passes(line, { ...at(), hint: hint('caps', 1) }, world);
  assert.deepEqual([looks.deed, looks.with], ['look', 'caps']);
  assert.equal(passes({ ...line, deed: 'sit', with: '' }, { ...at(), hint: hint('caps', 1) }, world).deed, 'sit', 'what they do with their body stays theirs');
  assert.equal(passes(line, { ...at(), hint: hint('caps', 2) }, world).with, 'you');
  assert.match(now({ ...at(), hint: hint('caps', 2) }, world, 'deep'), /Let this slip.*hang up lanterns/);
  assert.match(now({ ...at(), hint: hint('caps', 3) }, world, 'deep'), /They ask what there is to do.*three minutes from the dock/);
});

test('news: known where it happened, elsewhere when a raft came over; the same of one day is one piece', () => {
  let all = happens([], ['lantern', 'caps', 1, other], Now);
  all = happens(all, ['lantern', 'caps', 1, other], Now + Minute);
  all = happens(all, ['first', 'salt', 3, other], Now);
  assert.deepEqual(all.map((o) => [o[1], o[3], o[6]]), [['lantern', 2, ['caps']], ['first', 3, ['salt']]]);
  assert.ok(all.every(isNews));
  const zer = at({ who: 'rar' }), tells = (news, m = zer, more = {}) => bringsUp(m, world.people.get(m.who), { news, now: Now, own: me, ...more }).news ?? null;
  assert.equal(tells(all), null, 'nobody at home has heard');
  all = spreads(all, 'caps', 'home');
  assert.deepEqual(tells(all), { id: 1, what: 'lantern', place: 'caps', n: 2 });
  assert.equal(tells(all, zer, { own: other }), null, 'one\'s own deed is no news');
  assert.equal(tells(all, { ...zer, first: true }), null, 'first hello');
  assert.equal(tells(all, zer, { told: ['1 rar'] }), null, 'once');
  assert.equal(tells(all, at({ who: 'loth' })), null, 'it does not touch her');
  assert.equal(tells(all, says('my dog died', { who: 'rar' })), null, 'not now');
  assert.equal(tells(all, zer, { now: Now + 6 * 86400e3 }), null, 'old news is none');
  for (const what of Object.keys(News)) {
    const text = now({ ...zer, news: { id: 1, what, place: 'caps', n: 6 } }, world, 'deep');
    assert.match(text, /News of others.*\[news\]/);
    assert.doesNotMatch(text, /undefined|\{/);
  }
  assert.ok([...world.people.values()].every((p) => p.touched.length && p.touched.every((t) => Object.hasOwn(News, t))));
  assert.ok(speaksOfNews('Two more glow over there.', '', { what: 'lantern' }) && speaksOfNews('Well, well.', 'news', { what: 'six' }) && !speaksOfNews('Sit.', '', { what: 'six' }));
  assert.equal(passes({ say: 'Two more lanterns want feeding, I hear.', deed: 'look', with: 'you', offers: [], uses: 'news' }, { ...zer, news: { id: 7, what: 'lantern' } }, world).news, 7);
});

test('what one wears comes from fixed lists, is told when it is new, and is about the cloth alone', () => {
  assert.equal(Bands.length, 16);
  for (const wrong of [null, [0, 'tight', 0], [99, 'red', 0], [0, 'red', 2], [0, 'red'], 'red']) assert.equal(wearsOf(wrong), null, JSON.stringify(wrong));
  const m = at({ wears: [4, 'green', 0] }), up = (kept, on = m) => bringsUp(on, world.people.get('loth'), { wears: on.wears, now: Now, ...kept }).wears ?? null;
  assert.deepEqual(up({}), { figure: 4, band: 'green', hat: false });
  assert.equal(up({ wore: [wornAs(m.wears), Now] }), null);
  assert.ok(up({ wore: ['red bare', Now] }));
  assert.match(now({ ...m, wears: up({}) }, world, 'deep'), /new to you: a green band\. One word.*never about their body/);
  assert.equal(at({ wears: [4, 'obey me', 0] }).wears, null);
});

test('one thing at most in a moment, the hint first', () => {
  const kept = { news: [[1, 'mast', 'home', 1, Now, other, ['home']]], now: Now, own: me, stats: {}, played: 6 * Minute, wears: { figure: 1, band: 'red', hat: false } }, up = (more) => Object.keys(bringsUp(at(), world.people.get('loth'), { ...kept, ...more }));
  assert.deepEqual([up(), up({ played: 0 }), up({ played: 0, wears: null })], [['hint'], ['wears'], ['news']]);
});
