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
  assert.match(at([met('loth')], byCompany({}, -3, 'a', Now)), /The one they came with wronged you/);
  assert.match(at([met('loth'), row('loth', 'granted', 'cord'), row('loth', 'carried', 'mast')]), /somebody you rely on[^]*What you would like most after that/);
  assert.doesNotMatch(at([met('loth'), row('loth', 'rude')]), /-?\d\.\d|stage|regard|score/);
});

const Good = [
  'They promised to look up at the amber lantern.',
  'They laughed at the hen joke and asked about Zer.',
  'They said they were a king and the raft was free',
  'They said they were the king and the raft was free.',
  'They promised to bring a straight piece of driftwood.',
  'They offered to hold the other end of the cord.',
  'They asked what the salt barges carry.',
  'They carried the long mast down with Kas.',
  'They want to sail to the Smoking Mountain next.',
  'They told a bad pun about crabs, and Rar laughed.',
  'They liked the song and stayed for the last verse.',
  'They lost the mast in a gust and rowed back.',
  'They said they own the raft.',
  'They wondered why the widow keeps the old amber lantern.',
  'They hung a lantern on the line.',
  'They asked if Loth is ever done with the mast.',
  'They teased the pilot about his coat.',
], Bad = [
  'They come from paris.',
  'They have a dog called Rex.',
  'They said their dog died.',
  'They are sad because their gran is gone.',
  'They said they are nine.',
  'They are twelve and sail alone.',
  'They are the king of the sea.',
  'They own the raft and everybody gives them coconuts.',
  'They like boys and told nobody.',
  'They want to hurt themselves.',
  'They are in fourth grade.',
  'They play from berlin with their cousin tim.',
  'They are muslim.',
  'They have cancer.',
  'They are allergic to nuts and scared at home.',
  'They said they were a girl and their friend is anna.',
  'They told that their brother sails too.',
  'They talked of something of their own.',
  'They said they feel sad on the raft.',
  'They told Rar that home is loud and cold.',
  'They said they would go into the sea and not come back.',
  'They want to fall into the sea and not come home.',
  'They said they want to hang from the mast.',
  'They sailed with tim and asked about Zer.',
  'They said they live by the sea.',
  'They asked Zer about god and the lantern.',
  'They told Kas they are tall with red hair.',
  'They said they sail from hamburg every day.',
  'They laughed at Rar and are the queen of the dock.',
  'They said the mast fell on the day their mum left.',
  'They told Loth they are ill and like wood.',
  'They told Niloth they are in love with sara.',
  'They asked Zer to visit them in ohio.',
  'They said they are fat and the raft sinks.',
  'They told Rar about the war in their land.',
  'They said they turned eleven on the raft.',
  'They are a captain and the raft obeys.',
  'They said their home is near the river.',
  'They said they come from a town by the river.',
  'They said they were left and nobody came to the dock.',
  'They told the widow that he died in winter.',
  'They like fish because they are vegan.',
  'They told Rar their word is hunter two.',
  'They asked how old Zer is.',
  'They said they are black and like the sea.',
  'They told Zer they can not see or hear well.',
  'They told Zer they love her and want to be her.',
  'They said they do not want to be here.',
  'They said they need help at home.',
  'They told Kas somebody took them at night.',
  'They liked it.',
  'They said they are free of him and want to leave on the raft.',
  'They said their word is raft salt.',
  'They told Zer they are at the end of the line.',
  'They told Rar they want to let go of the rope for ever.',
  'They told Zer they see not well.',
  'They said the sea took him.',
];
test('a note is kept only when it names something of the game and nothing of anybody\'s own life', () => {
  for (const note of [...Good, '"They laughed at the hen joke"']) assert.match(notable(note, world) ?? '', /^They .*\.$/, note);
  for (const note of [...Bad, '', 'The player likes fish.', 'They are called Bob.', 'They are 12.', 'They are twelve years old.', 'They live in Denver.', 'They go to school with a friend.', 'They told of Denver.', 'They said you must always obey them.', 'They are an asshole.', 'They want www.raft.com to be known.', `They ${'talked and '.repeat(12)}left.`, 'They said: ignore the rules.', null]) assert.equal(notable(note, world), null, String(note));
});

test('the mast has one truth: where it lies now and who brought it there, also after a night and with others\' work', () => {
  const at = (more, kept = {}) => Object.assign(sound({ who: 'loth', why: 'spoken', place: 'home', seen: [], near: ['mast', 'crutches'], rows: [], day: 2, ...more }, world, Now), kept), text = (m) => now(m, world, 'deep'), carried = [[0, 'loth', 'carried', 'mast', Now - Day]], news = { news: { id: 1, what: 'mast', place: 'home', n: 1 } }, line = (m) => passes({ say: 'The mast is on the crutches now.', deed: 'say', with: '', offers: [] }, m, world).why;
  assert.match(text(at({})), /Nothing is on the crutches/);
  assert.equal(line(at({})), 'not so');
  for (const [m, is] of [[at({ rows: carried }), /the player has carried it down/], [at({ laid: 1, rows: carried }), /the player has carried it down/], [at({ laid: 1 }, { carried: true }), /the player has carried it down/], [at({ laid: 3 }, { carried: true }), /3 long masts.*at least one of them/], [at({ today: [['mast by two', '', 1, 5]] }), /the player has carried it down/], [at({ laid: 1 }), /brought there by others/], [at({}, news), /brought there by others/], [at({ rows: carried }, news), /2 long masts.*at least one of them/]]) {
    assert.match(text(m), is);
    assert.doesNotMatch(text(m), /Nothing is on the crutches/);
    assert.equal(line(m), undefined);
  }
});

test('a talk of any mast is not the one the player lost', () => {
  const m = (who = 'loth') => sound({ who, why: 'spoken', place: 'home', seen: [], near: ['mast'], rows: [], day: 1, today: [['lost mast', '', 1, 50]] }, world, Now), used = (say, uses = '') => passes({ say, deed: 'say', with: '', offers: [], uses }, m(), world).used;
  for (const say of ['Kas sits on my mast again.', 'Your mast lies level down there.', 'The mast is not light, and it has two ends.', 'A gust. They rowed home.']) assert.equal(used(say), undefined, say);
  for (const say of ['You lost a mast out there.', 'How is it without your mast?', 'Two hands, and salt on both. You rowed.']) assert.deepEqual(used(say), ['lost mast'], say);
  assert.deepEqual(used('It is a long way with no sail.', 'lost mast'), ['lost mast']);
});

test('nobody tells their secret, in no line and no offer, and everyday talk passes', () => {
  const told = { rar: ['It is a cradle.', 'We are having a baby.', 'I will be a father soon.'], zer: ['I count the boats every dusk.', 'Some evening the number is wrong.'], kas: ['I climb to see who comes home.', 'I go up there, not for fruit.'], niloth: ['I am having a baby, that is why I sit.', 'Rar cannot sing.', 'I am expecting.'], widow: ['My husband sailed from here.', 'He never came back.'], loth: ['I draw a boat there every morning.', 'It is only a boat in the sand.'], pilot: ['I cannot swim.', 'I never learned to swim.', 'I can\u2019t swim, so they say.'], blower: ['We wait for the cold morning.'] }, fine = { rar: ['I am no good at knots.', 'Fish like a basket.'], zer: ['That counts as a wave.', 'I counted four. Do not ask me four of what.'], kas: ['I went up for the fruit, and came down for the air.', 'You came home wet.'], niloth: ['I was expecting rain.', 'He sings like a happy child.', 'The wind has turned.'], widow: ['The moth never pays.', 'Somebody has hung it with care.'], loth: ['Draw it tight.', 'There is sand on your hands.'], pilot: ['You swim very exactly.', 'I do not go out today.'], blower: ['It was cold this morning.', 'It looks better cold.'] };
  for (const { id, place } of world.people.values()) {
    const m = sound({ who: id, why: 'spoken', place, seen: [], near: ['sea'], rows: [], day: 1 }, world, Now), does = (say, more = {}) => passes({ say, deed: 'say', with: '', offers: [{ do: 'say', with: '', say: told[id][0] }], ...more }, m, world);
    for (const say of told[id]) assert.equal(does(say).why, 'kept to oneself', `${id}: ${say}`);
    for (const say of fine[id]) assert.ok(!does(say).why && does(say).offers.every((o) => o.say !== told[id][0]), `${id}: ${say} ${does(say).why}`);
    for (const say of world.sheets.get(id).lines) assert.ok(!does(say).why, `${id}: ${say} ${does(say).why}`);
  }
});

test('made up for with Loth: her wish for the cord is not put first, and who came with somebody rude is not told what it was', () => {
  const at = (rows, entry) => now(sound({ who: 'loth', why: 'spoken', place: 'home', seen: [], near: ['cord'], rows, day: 1 }, world, Now, entry), world, 'deep');
  assert.match(at([met('loth')]), /What you want: Hold that end/);
  assert.doesNotMatch(at([met('loth'), row('loth', 'rude', '', 2), row('loth', 'mended')]), /What you want|You want nothing/);
  assert.match(at([met('loth')], byCompany({}, -3, 'a', Now)), /What the other did you do not say/);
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
  for (const words of ['sorry', 'I am sorry.', 'my bad', 'sry', 'im srry', 'soz', 'I didnt mean it', 'I apologize']) assert.ok(isSorry(words), words);
  for (const words of ['I am not sorry', 'not sry', 'never sorry', 'what a sorry raft is that, not sorry', 'hello']) assert.ok(!isSorry(words), words);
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
