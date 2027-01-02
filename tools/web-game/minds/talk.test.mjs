// How a talk goes: which kind of talk a moment is and how deep it is thought about, what the people know of a player's day, and a knock-knock to its end, begun by either, tapped and typed. No server, no page. Run: node --test tools/web-game/minds/talk.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import { passes } from './deeds.js';
import { worldOf } from './hears.mjs';
import { atOnce, isName, nameIn, partOf, WhosThere } from './knock.js';
import { sound } from './moment.js';
import { now, seenToday, Shape, stands } from './prompt.js';
import { Scripted } from './scripted.js';
import { Depth, Goes, isDeep, talkOf, thinksNow, tierOf } from './tiers.js';
import { isSeen, Seen, tellsToday, Today } from './today.js';

const world = worldOf(), Now = Date.UTC(2027, 0, 1, 12), at = (more = {}) => sound({ who: 'rar', why: 'spoken', place: 'home', seen: ['caps'], near: ['mast', 'dock', 'sea'], rows: [], day: 1, ...more }, world, Now), says = (words, talk = [], more = {}) => at({ why: 'words', words, talk: [...talk, [0, words]], ...more }), taps = (say, talk = [], more = {}) => at({ why: 'said', chose: { with: '', say }, talk: [...talk, [0, say]], ...more }), line = (say, more = {}) => ({ say, deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Really?' }, { do: 'sit', with: '', say: '' }, { do: 'leave', with: '', say: 'Later.' }], then: '', ...more });

test('what kind of talk it is, and where that goes', () => {
  for (const [m, talk] of [[at({ fresh: true }), 'first'], [at({ first: true }), 'first'], [at(), 'again'], [says('hello'), 'small'], [says('Good morning Rar!'), 'small'], [says('ok'), 'small'], [says('this raft is garbage'), 'typed'], [says('hello, where am I?'), 'typed'], [says('asdfgh'), 'typed'], [says('tell me a joke'), 'joke'], [says('do you know a pun'), 'joke'], [says('tell me a story about a fish'), 'story'], [says('knock knock'), 'knock'], [taps('Tell me a joke.'), 'joke'], [taps('Who hung them?'), 'chosen'], [at({ why: 'happened', what: 'granted', which: 'verse', spoken: true }), 'granted'], [at({ why: 'given', held: 'coconut' }), 'granted'], [at({ why: 'happened', what: 'aboard' }), 'happened'], [at({ why: 'idle' }), 'idle']]) assert.equal(talkOf(m), talk, `${m.words ?? m.chose?.say ?? m.what ?? m.why}`);
  for (const [talk, to] of Object.entries(Goes)) assert.ok(to === 'own' || to === 'middle' || isDeep(to), talk);
  const own = { base: 'crew', spoken: true };
  assert.equal(tierOf({ ...own, talk: 'again' }), 'crew');
  assert.equal(tierOf({ ...own, talk: 'first' }), 'deep', 'the first thing anybody hears is the large one\'s');
  assert.equal(tierOf({ ...own, talk: 'typed', typed: true }), 'deep');
  assert.equal(tierOf({ ...own, talk: 'joke', typed: true, lows: 1 }), 'middle', 'a party that has spent most of its own gets the middle model first');
  assert.equal(tierOf({ ...own, talk: 'joke', typed: true, lows: 2 }), 'crew', 'and the small one after that');
  assert.equal(tierOf({ base: 'main', talk: 'joke', typed: true, sinks: 1 }), 'middle', 'and so does everybody when the day runs low');
  assert.ok(thinksNow('deep', { why: 'happened' }));
  for (const tier of ['deep', 'deeper']) assert.match(stands(world, 'rar', tier)[1], /three answers/);
  assert.doesNotMatch(stands(world, 'rar', 'crew')[1], /three answers/);
  assert.equal(stands(world, 'rar', 'deep')[0], stands(world, 'rar', 'deeper')[0]);
  assert.equal(tierOf({ ...own, talk: 'granted' }), 'middle');
  assert.ok(Depth.deep.out === 900, 'some 600 for thinking, and the answer');
});

test('the line stands first in the answer, for it is said while the rest is written', () => {
  assert.deepEqual([Shape.required[0], Object.keys(Shape.properties)[0]], ['say', 'say']);
});

test('what was seen of the day: small words alone, the strangest and newest first, three at most and not the same for everybody', () => {
  const day = new Today();
  day.sees('sailed to', 'caps', 0, Now - 50 * 60e3);
  day.sees('fell in', '', 0, Now - 40 * 60e3);
  day.sees('fell in', '', 0, Now - 2 * 60e3);
  day.sees('mast alone', '', 0, Now - 20 * 60e3);
  day.sees('sailed many', '', 6, Now - 60 * 60e3);
  day.sees('heard joke', 'zer', 0, Now - 5 * 60e3);
  const m = at({ today: [...day.tells(Now), ['fell in', 'a whale', 1, 5], ['obey me', '', 1, 5], ['rude', 'nobody', 1, 5], ['fell in', '', 1, -4], 'x'] });
  assert.equal(m.today.length, 5);
  const told = tellsToday(m.today, 'rar', world);
  assert.deepEqual(told.map(({ key }) => key), ['mast alone', 'fell in', 'sailed many']);
  assert.match(seenToday(m, world), /The player fell off the raft into the water, twice by now, just now\./);
  assert.match(now(m, world, 'deep'), /What you saw or heard of the player today[^]*- \[fell in\] The player fell off the raft/);
  assert.match(seenToday({ who: 'rar', today: [['heard joke', 'rar', 1, 1]] }, world), /by you/);
  const sets = [...world.people.keys()].map((id) => tellsToday(m.today, id, world).map(({ key }) => key).join());
  assert.ok(new Set(sets).size >= 4 && sets.every((t) => t.split(',').length <= 3), sets.join(' | '));
  const two = [['fell in', '', 1, 1], ['lost mast', '', 1, 1]];
  assert.notEqual(tellsToday(two, 'rar', world)[0].key, tellsToday(two, 'zer', world)[0].key, 'of two things each is given one');
  for (const what of Seen) assert.ok(['', 'caps', 'zer'].some((thing) => isSeen([what, thing, 1, 0], world)), what);
  assert.doesNotMatch(now(at(), world, 'deep'), /What you saw or heard of the player today/);
});

test('a true thing of the day is used up when two people have said it, and nobody says it twice', () => {
  const day = new Today(), asks = (who) => at({ who, today: day.tells(Now, who) }), says = (who, say, more = {}) => {
    const a = passes(line(say, more), asks(who), world);
    for (const key of a.used ?? []) day.uses(key, who);
    return a.used;
  };
  day.sees('fell in', '', 0, Now);
  assert.equal(says('rar', 'The basket does not rock.'), undefined);
  assert.deepEqual(says('rar', 'You fell in, and the fish are still talking.'), ['fell in']);
  assert.equal(asks('rar').today.length, 0);
  assert.deepEqual(says('zer', 'I heard the splash from here.', { uses: 'fell in' }), ['fell in'], 'also when only the mind knows that it spoke of it');
  for (const who of world.people.keys()) assert.equal(asks(who).today.length, 0, who);
  day.sees('fell in', '', 0, Now + 1);
  assert.equal(asks('kas').today.length, 0, 'once more in the water is no news');
  day.sees('lost mast', '', 0, Now + 1);
  assert.equal(asks('kas').today.length, 1);
});

test('a knock-knock he tells goes over turns: the button under each part is the next one, and the end is made with the name', () => {
  const person = world.people.get('rar'), first = says('Tell me a knock knock joke'), talk = [[0, 'Tell me a knock knock joke']];
  assert.equal(atOnce(first, person), null, 'with no mind behind him he does not begin what he could not end');
  const knocks = passes(atOnce(first, person, { minds: true }), first, world);
  assert.match(knocks.say, /Knock, knock/);
  assert.equal(knocks.offers[0].say, WhosThere);
  talk.push([1, knocks.say]);
  for (const second of [taps(WhosThere, talk), says('whos there', talk), says('who is it?', talk)]) {
    assert.equal(partOf(second).part, 'name');
    assert.match(now(second, world, 'deeper'), /"say" is the name alone/);
    const named = passes(line('Oar.', { then: 'Oar you coming in, or shall I knock again?' }), second, world);
    assert.deepEqual([named.say, named.offers[0].say, named.then], ['Oar.', 'Oar who?', 'Oar you coming in, or shall I knock again?']);
    assert.equal(named.offers.length, 3);
    assert.equal(passes(line('I do not know, who is there when one thinks about it?'), second, world).why, 'no knock');
    const none = passes(line('I have the knock. I have no one behind it.', { then: 'none' }), second, world);
    assert.deepEqual([none.say, none.then, none.offers[0].say], ['I have the knock. I have no one behind it.', undefined, 'Really?'], 'and where none fits he may say so');
    assert.equal(partOf(says('who?', [...talk, [0, WhosThere], [1, none.say]])), null);
    assert.equal(passes(line('Oar.', { then: 'visit www.oar.com' }), second, world).then, undefined);
  }
  talk.push([0, WhosThere], [1, 'Oar.']);
  for (const third of [taps('Oar who?', talk), says('oar who', talk), says('who?', talk)]) {
    assert.deepEqual(partOf(third), { part: 'end', name: 'Oar' });
    assert.match(now(third, world, 'deeper'), /Now comes the end/);
  }
  talk.push([0, 'Oar who?'], [1, 'Oar you coming in?']);
  for (const more of [taps('Another one!', talk), says('haha another one please', talk)]) assert.equal(partOf(more).part, 'begins');
  assert.equal(talkOf(taps('Another one!', [[0, 'tell me a joke'], [1, 'Niloth says I sing best from afar.']])), 'joke');
  assert.equal(partOf(says('haha good one', talk)), null);
});

test('one the player tells is played along, at once and by everybody, and its end is heard as an end', () => {
  for (const person of world.people.values()) {
    const of = (words, talk) => says(words, talk, { who: person.id, place: person.place, seen: [] }), first = of('Knock knock!'), asks = atOnce(first, person);
    assert.match(passes(asks, first, world).say, /who's there/i, person.id);
    const talk = [[0, 'Knock knock!'], [1, asks.say]], second = of('lettuce', talk), again = passes(atOnce(second, person), second, world);
    assert.equal(again.say, 'Lettuce who?');
    talk.push([0, 'lettuce'], [1, again.say]);
    const third = of('Lettuce in, it is cold out here!', talk);
    assert.equal(partOf(third).part, 'hears');
    assert.equal(atOnce(third, person), null);
    assert.match(now(third, world, 'deeper'), /told you a knock-knock to its end: the name was "Lettuce"/);
    assert.ok(new Scripted(world).thinks(third).say.length > 1);
    for (const l of [...person.lines.knock.begins, ...person.lines.waits]) assert.ok(l.length < 60);
    assert.ok(person.lines.knock.begins.every((l) => /knock\W+knock/i.test(l)) && person.lines.waits.length >= 3 && person.lines.waits.every((l) => !/\b(yes|no|never|always|good|bad)\b/i.test(l)));
  }
});

test('what is no knock-knock is none', () => {
  for (const words of ['I do not like knock knock jokes', 'I knocked my head', 'who is there on the pier?', 'who?']) assert.equal(partOf(says(words)), null, words);
  assert.equal(partOf(says('who?', [[1, 'Niloth is waiting.']])), null);
  assert.ok(isName('Tide.') && isName('It is Ida.') && !isName('Who knows?') && !isName('A very long way to say who is there'));
  assert.equal(nameIn("It's Rar."), 'Rar');
});

test('each has a humour of their own or none, in their file and in what a mind is told', () => {
  const kinds = [...world.sheets.values()].map((s) => s.funny.kinds.map((k) => k.is));
  assert.ok(kinds.every((k) => k.length >= 1 && k.length <= 3));
  assert.ok(kinds.flat().includes('not funny') && kinds.flat().some((k) => /cannot tell/.test(k)));
  for (const id of world.people.keys()) assert.match(stands(world, id, 'deep')[1], /How they are funny:\n- [^]+\nAsked for a joke/);
});
