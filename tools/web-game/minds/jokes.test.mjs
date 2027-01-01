// The jokes that are written by hand: how they are made, who gets which when, and what a mind is told of them afterwards.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { fits, isTimely, Long, threeOf, untrue, wordsIn } from './deeds.js';
import { worldOf } from './hears.mjs';
import { About, adds, asksForJoke, jokeIn, nextOf, offersUnder, subjectOf, tellsJoke, wantsAnother } from './jokes.js';
import { sound } from './moment.js';
import { now } from './prompt.js';
import { Scripted } from './scripted.js';

const world = worldOf(), all = [...world.people.values()], rar = world.people.get('rar'), at = (more) => sound({ who: 'rar', place: 'home', why: 'words', rows: [], near: ['sea'], ...more }, world, 1.8e12);

test('twenty-four of Rar, eight of each of the others, each one short, sayable as it stands and with its one sentence', () => {
  assert.deepEqual(all.map((p) => p.jokes.length), all.map((p) => (p.id === 'rar' ? 24 : 8)));
  for (const p of all) {
    assert.equal(new Set(p.jokes.map((j) => j.id)).size, p.jokes.length);
    for (const j of p.jokes) {
      for (const say of [j.say, ...p.jokeleads.map((l) => `${l} ${j.say}`)]) assert.ok(fits(say, Long.letters, Long.words) && !untrue(say, { place: p.place }), say);
      assert.ok(wordsIn(j.say) <= Long.told && /[.?!]$/.test(j.say), j.say);
      assert.ok(j.turn.length > 20 && j.about.length && j.about.every((a) => About.includes(a)), `${j.id}: ${j.about}`);
      assert.ok(offersUnder(j, 'day').every((o) => fits(o.say, 34, 8)), j.reply);
      assert.equal(jokeIn(p, `${p.jokeleads[0]} ${j.say}`), j);
    }
  }
});

test('who asks for a joke is known, and who only speaks of one is not', () => {
  for (const words of ['Tell me a joke', 'joke', 'a joke please', 'another joke', 'Another joke, please.', 'got any jokes', 'Do you know any good jokes?', 'know a joke?', 'make me laugh', 'say something funny', 'Hi Rar! Tell me a joke about hens.', 'can you tell me a joke?', "don't you know any jokes?", 'I want to hear a joke', "I'd like a joke", 'Not funny. Tell me another joke', 'hen joke', 'one more joke', 'tell me your best joke', 'give us a joke then', 'ok, another joke', 'Do you have a joke for me?', 'jokes']) assert.ok(asksForJoke(words), words);
  for (const words of ["I don't get the joke", 'that was a good joke', 'no more jokes', "don't tell me a joke", 'I have a joke for you', 'I know a joke', 'do you want to hear a joke?', 'Can I tell you a joke?', 'explain the joke', 'is this a joke', 'your jokes are bad', 'do you like jokes?', 'you are funny', 'tell me a story', 'tell me that joke again', 'I hate jokes', 'the joke was funny', 'hello', 'Tell me another']) assert.ok(!asksForJoke(words), words);
  for (const words of ['tell me another', 'another one', 'Another one, please', 'one more', 'another one, about a fish', 'haha, another one!', 'That was funny. Tell me another one']) assert.ok(wantsAnother(words), words);
  for (const words of ['tell me more about the caps', 'is there another island?', 'I saw it again', "I don't get it"]) assert.ok(!wantsAnother(words), words);
});

test('none is told twice before all are told, whatever is asked about, and then not the last one again', () => {
  for (const p of all) for (const asks of [['a joke'], ['a joke about hens', 'a joke', 'tell me a joke about boats', 'a joke about the president']]) {
    let told = [];
    const heard = [];
    for (let i = 0; i < p.jokes.length * 2; i++) {
      const { joke } = nextOf(p, told, asks[i % asks.length]);
      told = adds(JSON.parse(JSON.stringify(told)), joke);
      heard.push(joke.id);
    }
    assert.equal(new Set(heard.slice(0, p.jokes.length)).size, p.jokes.length, p.id);
    for (let i = p.jokes.length; i < heard.length; i++) assert.ok(!heard.slice(i - p.jokes.length / 2 + 1, i).includes(heard[i]), `${p.id}: ${heard[i]} again so soon`);
  }
  assert.equal(nextOf(rar, ['a joke that has gone', 'hen-saves']).joke, rar.jokes[1]);
});

test('asked for one about something a fitting one comes; where there is none that is said, and another told', () => {
  for (const [words, about] of [['a joke about hens', 'hens'], ['tell me a joke about your boat', 'boats'], ['a joke about singing', 'singing'], ['a fish joke', 'fish'], ['tell me a joke about your wife', 'wife']]) {
    const { joke, say } = nextOf(rar, [], words);
    assert.ok(joke.about.includes(about) && say === joke.say, words);
  }
  for (const words of ['a joke about elephants', 'a joke about the moon']) assert.ok(nextOf(rar, [], words).say.startsWith(rar.jokeleads[0]), words);
  for (const words of ['a good joke', 'a joke about you', 'a joke about anything', 'a joke', 'a dad joke']) assert.ok(!subjectOf(words).named, words);
  const hens = rar.jokes.filter((j) => j.about.includes('hens')).map((j) => j.id);
  assert.ok(nextOf(rar, hens, 'a joke about hens').say.startsWith(rar.jokeleads[1]));
});

test('it is told word for word, and what stands under it fits it and the hour', () => {
  const a = tellsJoke(at({ words: 'Tell me a joke', hour: 'day' }), world, []);
  assert.deepEqual([a.say, a.by, a.offers.length], [rar.jokes[0].say, 'jokes', 3]);
  assert.equal(a.offers[0].say, rar.jokes[0].reply);
  for (const hour of ['morning', 'day', 'evening', 'night']) assert.ok(isTimely(tellsJoke(at({ words: 'Tell me a joke', hour }), world).offers[2].say, hour));
  assert.ok(tellsJoke(at({ why: 'said', chose: { with: '', say: a.offers[1].say } }), world, [rar.jokes[0].id]).say === rar.jokes[1].say, 'the offer brings the next');
  assert.equal(tellsJoke(at({ words: 'hello' }), world), null);
});

test('no good night by day, from whomever it comes', () => {
  const offers = [{ do: 'say', with: '', say: 'Sleep well!' }, { do: 'sit', with: '' }, { do: 'leave', with: '', say: 'Goodnight, Rar.' }], may = [{ do: 'sit', with: '', label: 'Sit down' }, { do: 'leave', with: '', label: '' }], says = (hour) => threeOf(offers, may, hour).map((o) => o.say);
  assert.ok(!/night|sleep/i.test(says('day').join()) && !/night|sleep/i.test(says('morning').join()));
  assert.equal(says('night').at(-1), 'Goodnight, Rar.');
});

test('a mind is told which joke it was and why it is one, and is handed the next word for word when another is wished for', () => {
  const talk = (words) => [[0, 'Tell me a joke'], [1, rar.jokes[0].say], [0, words]], said = (words) => now(at({ words, talk: talk(words), joke: rar.jokes[1].id }), world, 'crew');
  for (const words of ["I don't get it", 'that was funny']) assert.ok(said(words).includes(rar.jokes[0].turn) && !said(words).includes(rar.jokes[1].say), words);
  assert.ok(said('tell me another').includes(rar.jokes[1].say));
  assert.ok(!now(at({ words: 'hello', talk: [[0, 'hello']], joke: rar.jokes[1].id }), world, 'crew').includes(rar.jokes[1].say));
  assert.equal(new Scripted(world).thinks(at({ words: 'tell me another', talk: talk('tell me another'), joke: rar.jokes[1].id })).say, rar.jokes[1].say, 'and so the rules');
});
