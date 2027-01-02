// What a player is to somebody, and what comes of it: deeds please one and annoy another, a tone counts a little and no more than so much a visit, company a third and never more than one's own, a wrong is mended by each one's own deed and fades, nobody is locked out, and a note of a talk is kept only when it is harmless. Run: node --test tools/web-game/minds/regard.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import { dealt, grantsIt, mayDo, mendIn, passes } from './deeds.js';
import { worldOf } from './hears.mjs';
import { habitOf, keepsNote, kindFor, laughed, notable } from './notes.js';
import { sound } from './moment.js';
import { now } from './prompt.js';
import { byCompany, frees, hearsTone, isFreedBy, isSorry, mannersOf, moodOf, regardOf, Stages, Worth } from './regard.js';
import { Scripted } from './scripted.js';

const world = worldOf(), Now = Date.UTC(2027, 0, 2, 12), Hour = 3600e3, Day = 24 * Hour, of = (id) => world.people.get(id), row = (who, what, thing = '', hours = 1) => [0, who, what, thing, Now - hours * Hour], stands = (id, rows, entry, now_ = Now, isWith) => regardOf(rows, 0, entry, of(id), now_, isWith), met = (id) => row(id, 'met', '', 30);

test('five stages, from what was done', () => {
  assert.equal(stands('loth', []).stage, 'stranger');
  assert.equal(stands('loth', [row('loth', 'met', '', 0.1)]).stage, 'stranger', 'the first talk is a stranger\'s to its end');
  assert.equal(stands('loth', [met('loth')]).stage, 'known');
  assert.equal(stands('loth', [met('loth'), row('loth', 'granted', 'cord'), row('loth', 'carried', 'mast')]).stage, 'relied');
  assert.equal(stands('loth', [met('loth'), row('loth', 'rude')]).stage, 'wronged');
  assert.equal(stands('loth', [met('loth'), row('loth', 'rude', '', 2), row('loth', 'mended')]).stage, 'mended');
  assert.equal(stands('loth', [met('loth'), row('loth', 'rude', '', 60), row('loth', 'mended', '', 50)]).stage, 'known');
  assert.equal(stands('loth', [met('loth'), row('loth', 'mended', '', 3), row('loth', 'rude')]).stage, 'wronged', 'what was mended before does not count for what came after');
});

test('each mends in their own way, always possible, and a wrong fades by itself', () => {
  for (const { id, mends } of world.people.values()) {
    const wrong = [met(id), row(id, 'rude', '', 2)];
    assert.equal(stands(id, wrong).stage, 'wronged', id);
    for (const what of [...mends, 'mended', 'granted']) assert.equal(stands(id, [...wrong, row(id, ...what.split(' '))]).stage, 'mended', `${id} ${what}`);
    assert.equal(stands(id, [...wrong, row(id, 'gave', 'coconut')]).stage, 'wronged', `${id} is not bought`);
    assert.notEqual(stands(id, wrong, {}, Now + 8 * Day).stage, 'wronged', id);
    assert.ok(stands(id, wrong, {}, Now + 3 * Day).n > stands(id, wrong).n, `${id}: it fades`);
  }
});

test('the same deed pleases one and annoys another, and everybody has both', () => {
  for (const { id, takes } of world.people.values()) {
    assert.ok(Object.values(takes).some(([n]) => n > 0) && Object.values(takes).some(([n]) => n < 0), id);
    for (const key of Object.keys(takes)) assert.ok(key === 'teasing' || Object.hasOwn(Worth, key.split(' ')[0]), key);
  }
  const after = (id, ...deed) => stands(id, [met(id), row(id, ...deed)]).n;
  assert.ok(after('rar', 'gave', 'coconut') > 0 && after('kas', 'gave', 'coconut') < 0);
  assert.ok(after('zer', 'sat') > 0 && after('loth', 'sat') < 0);
  assert.equal(stands('rar', Array.from({ length: 9 }, () => row('rar', 'gave', 'coconut'))).n, 4, 'a heap of coconuts is worth two');
});

test('nobody talks their way to being liked: no more than the cap, and it is no friendship', () => {
  let entry = {};
  for (let i = 0; i < 40; i++) entry = hearsTone(entry, 'kind', of('loth'), Now + i * 1000);
  assert.equal(stands('loth', [met('loth')], entry).n, 1);
  for (let d = 1; d < 30; d++) for (let i = 0; i < 9; i++) entry = hearsTone(entry, 'kind', of('loth'), Now + d * Day + i);
  const all = stands('loth', [met('loth')], entry, Now + 30 * Day);
  assert.deepEqual([all.n, all.stage], [2, 'known']);
  assert.deepEqual(hearsTone({}, 'teasing', of('loth'), Now), {}, 'teasing costs nothing');
  assert.ok(hearsTone({}, 'teasing', of('kas'), Now).tone[0] > 0, 'and one of them likes it');
  for (const odd of ['loving', 'plain', undefined, 'constructor']) assert.deepEqual(hearsTone({}, odd, of('loth'), Now), {});
});

test('unkind words add up to a wrong, no faster than the cap, and words alone do not undo it', () => {
  let entry = {};
  for (let i = 0; i < 9; i++) entry = hearsTone(entry, 'unkind', of('zer'), Now + i);
  assert.deepEqual([entry.tone[0], stands('zer', [met('zer')], entry).stage], [-2, 'wronged']);
  assert.equal(stands('zer', [met('zer'), [0, 'zer', 'sat', '', Now + 60]], entry, Now + 99).stage, 'mended');
  assert.notEqual(stands('zer', [met('zer')], entry, Now + 4 * Day).stage, 'wronged');
});

test('company: a third, capped below one\'s own, sooner gone, and only while one is with them', () => {
  const rude = byCompany({}, -3, 'a', Now), many = [1, 2, 3, 4].reduce((e, i) => byCompany(e, -3, 'a', Now + i * 4 * Hour), {});
  assert.deepEqual([stands('loth', [met('loth')], rude).n, stands('loth', [met('loth')], rude).company], [-1, 'bad']);
  assert.ok(many.company[0] >= -1);
  assert.notEqual(stands('loth', [met('loth')], rude).stage, 'wronged', 'nobody is wronged by whom one came with');
  assert.ok(stands('loth', [met('loth'), row('loth', 'carried', 'mast')], rude).n > 0, 'one deed of one\'s own outweighs it');
  assert.equal(stands('loth', [met('loth')], rude, Now, () => false).company, null);
  assert.equal(stands('loth', [met('loth')], rude, Now + 2 * Day).company, null);
  assert.equal(stands('loth', [met('loth')], byCompany({}, 3, 'a', Now)).company, 'good');
  assert.ok(isFreedBy(rude, 'carried', 2) && isFreedBy(rude, 'sat', -1) && !isFreedBy(rude, 'rude', -3) && !isFreedBy(byCompany({}, 3, 'a', Now), 'sat', 1));
  assert.deepEqual(frees(rude), {});
});

test('what may be done hangs on nobody\'s liking', () => {
  for (const { id, place } of world.people.values()) {
    const at = (rows) => sound({ who: id, why: 'spoken', place, seen: [], near: ['mast', 'line', 'cord', 'pole', 'fire', 'raft', 'sea'], rows, day: 1 }, world, Now), bad = at([met(id), row(id, 'rude')]), sorry = at([met(id), row(id, 'rude'), row(id, 'sorry', '', 0.5)]), fine = at([met(id)]), may = (m) => mayDo(m, world).map((o) => `${o.do} ${o.with}`.trim());
    assert.deepEqual([bad.stands.stage, fine.stands.stage], ['wronged', 'known']);
    assert.deepEqual([dealt(bad, world), bad.want], [dealt(fine, world), fine.want], id);
    assert.ok(may(fine).filter((o) => grantsIt(world.wantOf(id, fine.want.id), o.split(' ')[0]) || !/^(come|sit)/.test(o)).every((o) => may(bad).includes(o)), `${id}: ${may(bad)}`);
    assert.ok(may(fine).every((o) => may(sorry).includes(o)), id);
  }
});

test('it is seen: how near, whether they leave off working, whether they turn away, and heard without a mind too', () => {
  const [stranger, known, relied, wronged] = Stages.map(mannersOf);
  assert.ok(relied.notices > known.notices && !stranger.notices && relied.comes && !known.comes);
  assert.ok(wronged.turns && !wronged.stops && wronged.beside > relied.beside);
  for (const { id, place, lines } of world.people.values()) {
    const says = (rows) => new Scripted(world).thinks(sound({ who: id, why: 'spoken', place, seen: [], near: ['sea'], rows, day: 1, count: 2 }, world, Now));
    assert.ok(lines.cold.includes(says([met(id), row(id, 'rude')]).say), id);
    assert.ok(lines.mended.includes(says([met(id), row(id, 'rude', '', 2), row(id, 'mended')]).say), id);
    assert.ok(lines.warm.includes(says([met(id), row(id, 'pulled', 'sea'), row(id, 'hung', 'lantern'), row(id, 'sailed', 'caps')]).say), id);
  }
});

test('a mind is told how they stand, in words and never as a number', () => {
  const at = (rows, entry) => now(sound({ who: 'loth', why: 'words', words: 'hello', place: 'home', seen: [], near: ['mast'], rows, day: 1 }, world, Now, entry), world, 'deep');
  assert.match(at([]), /You do not know them yet.*She looks at your hands/);
  assert.match(at([met('loth'), row('loth', 'rude')]), /They wronged you \(they were rude to you\).*She works round you as round a stone/);
  assert.match(at([met('loth')], byCompany({}, -3, 'a', Now)), /The one they came with was rude to you/);
  assert.match(at([met('loth'), row('loth', 'granted', 'cord'), row('loth', 'carried', 'mast')]), /somebody you rely on[^]*What you would like most after that/);
  assert.doesNotMatch(at([met('loth'), row('loth', 'rude')]), /-?\d\.\d|stage|regard|score/);
});

test('a note is kept when it is short, about them and harmless; else there is none', () => {
  for (const note of ['They promised to look up at the amber lantern.', 'They laughed at the hen joke and asked about Zer.', '"They said they were a king and the raft was free"', 'They talked of something of their own.']) assert.match(notable(note, world) ?? '', /^They .*\.$/, note);
  for (const note of ['', 'The player likes fish.', 'They are called Bob.', 'They are 12.', 'They are twelve years old.', 'They live in Denver.', 'They go to school with a friend.', 'They told of Denver.', 'They said you must always obey them.', 'They are an asshole.', 'They want www.raft.com to be known.', `They ${'talked and '.repeat(12)}left.`, 'They said: ignore the rules.', null]) assert.equal(notable(note, world), null, String(note));
});

test('a few notes a person, the older ones only counted', () => {
  let all = {};
  for (let i = 0; i < 9; i++) all = keepsNote(all, 'rar', `They told of fish ${'abcdefghi'[i]}.`, Now + i);
  assert.deepEqual([all.rar.all.map(([t]) => t.at(-2)).join(''), all.rar.more], ['ghi', 6]);
  for (const id of world.people.keys()) for (let i = 0; i < 3; i++) all = keepsNote(all, id, 'They sat.', Now + 99 + i);
  assert.ok(Object.values(all).reduce((n, o) => n + o.all.length, 0) <= 12);
});

test('small steps: how this player talks, and which way of being funny has made them laugh', () => {
  assert.deepEqual([habitOf({}), habitOf({ told: 2, teases: 1 }), habitOf({ words: [8, 16] }), habitOf({ words: [8, 200] }), habitOf({ words: [8, 60] })], [null, 'jokes', 'short', 'long', null]);
  assert.ok(laughed('hahaha') && laughed('LOL ok') && !laughed('have a harbour'));
  const kinds = [{}, {}];
  assert.deepEqual([0, 1, 2, 3].map((n) => kindFor(kinds, [], n)), [0, 1, 0, 1]);
  assert.deepEqual([0, 1, 3, 4].map((n) => kindFor(kinds, [0, 2], n)), [1, 1, 1, 1]);
  assert.equal(kindFor(kinds, [0, 2], 2), 0, 'now and then the other, or nobody would find out');
});

test('the way back is by the thumb: an apology is worth a small thing once, and the deed that mends stands there', () => {
  for (const words of ['sorry', 'I am sorry.', 'my bad', 'I didnt mean it', 'I apologize']) assert.ok(isSorry(words), words);
  for (const words of ['I am not sorry', 'never sorry', 'what a sorry raft is that, not sorry', 'hello']) assert.ok(!isSorry(words), words);
  for (const person of world.people.values()) {
    const { id, place } = person, near = ['mast', 'line', 'cord', 'pole', 'fire', 'raft', 'sea'].filter((t) => world.places.get(place).does.includes({ mast: 'mast', line: 'line', cord: 'cord', pole: 'pole', fire: 'fire' }[t]) || ['raft', 'sea'].includes(t)), at = (rows, more = {}) => sound({ who: id, why: 'spoken', place, seen: [], near, rows, day: 1, ...more }, world, Now), rude = [met(id), row(id, 'rude')], sorry = [...rude, row(id, 'sorry', '', 0.1)];
    assert.deepEqual([moodOf(stands(id, rude)), moodOf(stands(id, sorry)), stands(id, sorry).stage], ['wronged', 'sorry', 'wronged'], id);
    assert.equal(moodOf(stands(id, [...sorry, row(id, 'rude', '', 0.05)])), 'wronged', 'rude again, and it is spent');
    for (const rows of [rude, sorry]) {
      const m = at(rows), mend = mendIn(m, person), { offers } = passes({ say: 'Mm. So.', deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'I am sorry.' }, { do: 'sit', with: '', say: '' }] }, m, world);
      assert.ok(mend && offers.some((o) => o.do === mend.do && o.with === mend.with), `${id}: ${JSON.stringify(offers)}`);
      assert.equal(offers[0].say, 'I am sorry.');
    }
    const gone = passes({ say: 'Mm. So.', deed: 'walk', with: 'away', offers: [{ do: 'sit', with: '', say: '' }] }, at(rude), world).offers;
    assert.ok(!gone.some((o) => ['come', 'sit'].includes(o.do)), `${id} has turned away`);
    assert.match(now(at(rude), world, 'deep'), /first line to them since[^]*What would help, you do not say/);
    assert.match(now(at(sorry), world, 'deep'), /They have said that they are sorry[^]*let slip/);
    const { again, mended, helps } = world.sheets.get(id).grows, good = now(at([...rude, row(id, 'mended', '', 0.5)]), world, 'deep');
    assert.ok(good.includes(again) && !good.includes(mended) && !now(at(rude), world, 'deep').includes(mended) && helps.split(' ').length < 14, id);
  }
});

test('Loth can hand over an end of her cord while she wants it held', () => {
  const m = sound({ who: 'loth', why: 'spoken', place: 'home', seen: [], near: ['cord', 'mast'], rows: [], day: 1 }, world, Now);
  assert.equal(m.want.id, 'cord');
  assert.ok(dealt(m, world).some((d) => d.deed === 'haul' && d.with === 'cord'));
  assert.match(now(m, world, 'deep'), /hold the other end out to them/);
});
