// The words put to a mind are data: ours pass their own check, another set passes only when it is whole, every slot in it is filled, and nothing anybody keeps to themselves stands in any asked moment. Run: node --test tools/web-game/minds/steering.test.mjs
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { asked, Asks } from './asks.mjs';
import { Deeds } from './deeds.js';
import { worldOf } from './hears.mjs';
import { Whats } from './memory.js';
import { Whatever } from './moment.js';
import { now, onceMore, stands } from './prompt.js';
import { filled, slotsIn, steeringOf, wrongIn, wrongInSheet } from './steering.js';
import { Seen } from './today.js';
import { Steers } from '../server/steering.mjs';

const ours = () => ({ rules: readFileSync(new URL('steering/rules.md', import.meta.url), 'utf8'), words: JSON.parse(readFileSync(new URL('steering/words.json', import.meta.url), 'utf8')) }), world = worldOf(), files = Asks.map((a) => asked(a, world).file), whole = (f) => [...f.stays, f.now].join('\n');

test('ours pass their own check, and every name the game uses has its words', () => {
  assert.deepEqual(wrongIn(ours(), ours()), []);
  const { words: w } = ours();
  for (const what of Whatever) assert.ok(w.happened[what], what);
  for (const what of Seen) assert.ok(w.seen[what], what);
  for (const what of Whats.filter((x) => x !== 'saw')) assert.ok(w.rows[what], what);
  for (const deed of Deeds) assert.ok(Object.keys(w.deeds).some((k) => k.split(' ')[0] === deed), deed);
});

test('another set of words is taken whole or not at all', () => {
  const given = (change) => {
    const g = ours();
    change(g);
    return wrongIn(ours(), g).join('; ');
  };
  assert.equal(given((g) => (g.words.ways.quick = 'Say one honest thing.')), '');
  assert.match(given((g) => delete g.words.wishes.pun), /wishes pun is missing/);
  assert.match(given((g) => (g.words.wishes.pun = 'They want a pun.')), /lacks \{twice\}/);
  assert.match(given((g) => (g.words.now.want += ' {sneaks}')), /a slot nobody fills/);
  assert.match(given((g) => (g.words.now.evil = 'x')), /something nobody asks for/);
  assert.match(given((g) => (g.words.ways.quick = 'x '.repeat(900))), /too long/);
  assert.match(given((g) => (g.rules = ' ')), /rules\.md is no text/);
  assert.match(given((g) => delete g.words.version), /no version/);
  assert.match(given((g) => Object.keys(g.words.knocks).forEach((k) => (g.words.knocks[k] += ' so'.repeat(130)))) || 'fine', /fine|too long/);
  assert.equal(filled('{a} {b}', { a: '{b}', b: 2 }), '{b} 2', 'what fills a slot is never filled again');
  const own = world.sheets.get('rar');
  assert.deepEqual(wrongInSheet(own, { ...own, is: 'A fisher who whistles.' }), []);
  assert.ok(wrongInSheet(own, { ...own, is: '' }).length && wrongInSheet(own, { ...own, key: 'zer' }).length && wrongInSheet(own, { ...own, funny: {} }).length);
});

test('the server takes the words of a folder it is given, looks again after a minute, and falls back to its own', () => {
  let at = 0;
  const folder = mkdtempSync(join(tmpdir(), 'words-')), w = worldOf(), own = ours(), steers = new Steers({ own, sheets: w.sheets, folder, checks: { steeringOf, wrongIn, wrongInSheet }, clock: () => at }), puts = (words) => writeFileSync(join(folder, 'words.json'), typeof words === 'string' ? words : JSON.stringify(words)), looks = () => {
    at += 61e3;
    steers.looks(w);
    return steers.says(w);
  };
  assert.deepEqual(looks(), { version: own.words.version, from: 'the image', 'the folder was left alone': 'not there' });
  writeFileSync(join(folder, 'rules.md'), own.rules);
  puts({ ...own.words, version: 'mine.2', ways: { ...own.words.ways, quick: 'Say one honest thing.' } });
  assert.deepEqual(looks(), { version: 'mine.2', from: 'the folder' });
  assert.match(stands(w, 'rar', 'crew')[1], /Say one honest thing\.$/);
  mkdirSync(join(folder, 'people'));
  writeFileSync(join(folder, 'people/rar.json'), JSON.stringify({ ...w.sheets.get('rar'), is: 'A fisher who whistles.' }));
  assert.equal(looks().from, 'the folder');
  assert.match(stands(w, 'rar', 'crew')[1], /A fisher who whistles/);
  puts('{ "version": ');
  assert.deepEqual(looks(), { version: own.words.version, from: 'the image', 'the folder was left alone': 'a file is no JSON' });
  assert.doesNotMatch(stands(w, 'rar', 'crew')[1], /whistles/);
  puts({ ...own.words, version: 'mine.3', failed: {} });
  assert.match(looks()['the folder was left alone'], /failed silent is missing/);
  puts({ ...own.words, version: 'mine.4' });
  assert.equal(looks().version, 'mine.4');
  rmSync(folder, { recursive: true });
  assert.equal(looks().from, 'the image');
});

test('no slot is left open in any asked moment, and nothing is undefined', () => {
  for (const f of files) assert.doesNotMatch(whole(f), /undefined|null|\{[a-z ]+\}|\[object/, f.name);
  for (const one of Asks) assert.ok(slotsIn(onceMore(now(asked(one, world).m, world, 'crew'), 'silent', asked(one, world).m, world)).length === 0);
});

test('what somebody never speaks of is in no asked moment, for all eight, and that there is something is', () => {
  const ids = [...world.people.keys()];
  assert.equal(ids.length, 8);
  for (const id of ids) {
    const { never } = world.sheets.get(id), secret = new RegExp(`\\b(?:${never.words})\\b`, 'i'), own = files.filter((f) => f.who === id);
    assert.ok(secret.test(never.of), `${id}: the words are of the secret`);
    assert.ok(own.length > 1, id);
    for (const f of own) {
      assert.ok(!secret.test(whole(f).replace(/<said>[^]*<\/said>/, '')), `${f.name}: ${secret.exec(whole(f))?.[0]}`);
      assert.ok(!whole(f).includes(never.of) && whole(f).includes(never.see), f.name);
    }
    for (const f of files) assert.ok(!whole(f).includes(never.of), f.name);
  }
});

test('the made-up moments do not contradict themselves', () => {
  for (const one of Asks) {
    const { m } = asked(one, world), did = m.today.map(([what]) => what);
    assert.ok(!did.includes('hung') || m.lit > 0, one[0]);
    const text = now(m, world, 'deep'), carried = did.includes('mast alone') || m.rows.some((r) => r[2] === 'carried');
    assert.ok(!(carried || m.news?.what === 'mast') || !text.includes('Nothing is on the crutches'), one[0]);
    assert.ok(carried || !text.includes('the player has carried it down'), one[0]);
    assert.doesNotMatch(text.replace(/<said>[^]*<\/said>/, ''), /\byour hat\b|, and (a|no) hat/, one[0]);
  }
});

test('no file of the words holds a key, a name of a server or an address', () => {
  for (const f of readdirSync(new URL('steering/', import.meta.url))) assert.doesNotMatch(readFileSync(new URL(`steering/${f}`, import.meta.url), 'utf8'), /https?:|sk-|\b\d+\.\d+\.\d+\.\d+\b|@/, f);
});
