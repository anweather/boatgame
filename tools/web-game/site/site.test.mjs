// The web game's site: no made file says a word of any other place or of the story, unpacked too; every file is named by what it holds and asks only for files that are there; the raft sails by the same numbers with the list of the game's parts cut out of her rules; and what a party believes of names, codes and places.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { test } from 'node:test';
import { code, foreign, rules, talk, textOf } from './cut.mjs';
import { Folk } from '../../walk-page/page/people.js';
import { Does, plainOf } from './plainfolk.mjs';
import { Edition, ofAnotherPage, besideWhom, cleaned, codeIn, freeWho, lineOf, linkTo, membersOf, NameLong, wordFor } from './page/party.js';
import { isFoul } from '../minds/deeds.js';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), made = existsSync(join(out, 'index.html')), skip = made ? false : 'make the site first: node tools/web-game/site/make.mjs', sails = join(here, '../../walk-sail/out/sails.js');
const files = made ? readdirSync(out, { recursive: true, encoding: 'utf8' }).filter((f) => statSync(join(out, f)).isFile()) : [], plain = files.filter((f) => !/\.(br|gz)$/.test(f));

test('the words that may not be said are found, and ours may be', () => {
  for (const w of ['Inside the Evening Door', 'evening-door', 'the Giant\'s Back', 'giant-landing', 'greylag', 'Go in with the evening, and be home.', 'the sun come up inside a stone.', 'cap-wood', 'The City of Bone', 'They say there is a song with a place in it. My mother sang it. It goes...']) assert.ok(foreign(w), w);
  for (const w of ['The Home Village', 'near-village', 'home-hill', 'A boat game, still being made', 'Somebody is on the beach']) assert.equal(foreign(w), null, w);
});

test('no made file says a word of another place or of the story', { skip }, () => {
  const wrong = [], packs = new Map();
  for (const f of plain) {
    const name = foreign(f);
    if (name) wrong.push(`${f} is named ${name}`);
    if (/\.(jpg|webp)$/.test(f)) continue;
    const piece = /^(.*?)(\d+)\.[0-9a-f]{10}\.json$/.exec(f);
    if (piece && !f.startsWith('sound-')) packs.set(piece[1], [...(packs.get(piece[1]) ?? []), [Number(piece[2]), f]]);
    else if (foreign(textOf([join(out, f)]))) wrong.push(`${f}: ${foreign(textOf([join(out, f)]))}`);
  }
  assert.ok(packs.size >= 9, 'the places and the people are among them');
  for (const [stem, all] of packs) {
    const text = textOf(all.sort((a, b) => a[0] - b[0]).map(([, f]) => join(out, f)));
    assert.match(text, /[{"]/);
    if (foreign(text)) wrong.push(`${stem}: ${foreign(text)}`);
  }
  assert.deepEqual(wrong, []);
});

test('what lies packed beside a file is that file', { skip }, () => {
  for (const f of plain.filter((p) => /\.(js|css|html|json)$/.test(p) && statSync(join(out, p)).size < 400000)) for (const how of ['br', 'gz']) assert.equal(textOf([join(out, `${f}.${how}`)]), readFileSync(join(out, f), 'latin1'), `${f}.${how}`);
});

test('every file but the first carries its print, and none asks for one that is not there', { skip }, () => {
  for (const f of plain) assert.ok(['index.html', 'version'].includes(f) || /\.[0-9a-f]{10}\.\w+$/.test(f), f);
  const all = new Set(plain);
  for (const f of plain.filter((p) => /\.(js|css|html)$/.test(p))) for (const [asked] of readFileSync(join(out, f), 'utf8').matchAll(/[\w/-]+\.[0-9a-f]{10}\.(?:json|js|css|jpg|webp)/g)) assert.ok(all.has(asked.replace(/^\//, '')), `${f} asks for ${asked}`);
});

test('nobody reads a comment in the code that is sent', { skip }, () => {
  for (const f of plain.filter((p) => p.endsWith('.js') && !p.startsWith('room.'))) assert.doesNotMatch(readFileSync(join(out, f), 'utf8'), /^\s*\/\//m, f);
});

test('the raft goes the same way with the list of the game\'s parts cut out', { skip: existsSync(sails) ? false : skip }, async () => {
  const folder = mkdtempSync(join(tmpdir(), 'site-')), text = readFileSync(sails, 'utf8'), told = JSON.parse(readFileSync(join(here, '../../walk-sail/kept/crossing.json'), 'utf8')), runs = [];
  for (const [name, said] of [['was', text], ['is', rules(text)]]) {
    writeFileSync(join(folder, `${name}.mjs`), said);
    const { Aboard$ } = await import(pathToFileURL(join(folder, `${name}.mjs`))), a = Aboard$.make(Float32Array.from(told.told)), rows = [];
    a.she.Lies(...told.told.slice(10, 12).map(Math.fround), ...told.home.dockHead.map(Math.fround));
    a.she.boat.LayOnSea();
    a.Squalls(...told.home.dockHead.map(Math.fround));
    a.Stands(0, true, 0.6, -1.4, true);
    a.Holds(true);
    for (let i = 0; i < 600; i++) {
      Object.assign(a, { steer: Math.sin(i / 40) * 0.4, haul: i < 60 ? -1 : 0 });
      a.Pass(1 / 30, i / 30);
      a.Say(1 / 30);
      if (i % 50 === 0) rows.push([...a.said.slice(0, 32)]);
    }
    runs.push(rows);
  }
  assert.deepEqual(runs[1], runs[0]);
  assert.ok(Math.hypot(runs[0].at(-1)[0] - runs[0][0][0], runs[0].at(-1)[2] - runs[0][0][2]) > 1, 'she sailed');
});

test('the page\'s tables lose the other places and keep ours', () => {
  const cut = code("// what it is\nconst A = { 'home-village': 1, 'giant-landing': { a: [1, 2], b: 'x, y' }, 'hulks-elder': { ...rope, stand: ['a', 'b'] }, last: 2 };\nif (p === 'bone-landing') a();");
  assert.equal(cut, "const A = { 'home-village': 1, last: 2 };\nif (p === 'elsewhere') a();");
});

test('a line that hints at the story is said otherwise, and as many are left', () => {
  const was = { lines: ['Hello.', 'They say there is a song with a place in it. My mother sang it. It goes...'] }, is = JSON.parse(talk(JSON.stringify(was)));
  assert.equal(is.lines.length, 2);
  assert.equal(is.lines[0], 'Hello.');
  assert.equal(foreign(is.lines[1]), null);
});

test('a name is at most twelve letters, with nothing hidden in it', () => {
  assert.equal(cleaned('  Mia\u0000\u202E  Jo '), 'Mia Jo');
  assert.equal(Array.from(cleaned('Bartholomew the Third')).length <= NameLong, true);
  assert.equal(cleaned('<b>x</b>'), 'bx/b');
  assert.equal(cleaned('Zoë 🐚🐚'), 'Zoë 🐚🐚');
  assert.equal(cleaned(undefined), '');
  assert.equal(cleaned({}).length <= NameLong, true);
});

test('who gives no name gets a word nobody else has', () => {
  for (let k = 0; k < 16; k++) assert.notEqual(wordFor(['Tern', 'Heron'], k / 16), 'Tern');
  assert.ok(wordFor([], 0.999));
});

test('a code is found in an address and put in one', () => {
  assert.equal(codeIn('/p/K7QM4X'), 'K7QM4X');
  assert.equal(codeIn('/boat/p/k7qm4x/'), 'K7QM4X');
  for (const p of ['/', '/p/', '/p/K7QM4', '/p/K7QM4X9', '/p/K7QM4X/more']) assert.equal(codeIn(p), null, p);
  assert.equal(codeIn(new URL(linkTo('https://a.example', '/boat/', 'K7QM4X')).pathname), 'K7QM4X');
});

const peer = (id, presence) => ({ peer: id, sameTab: false, presence });

test('only whole people are believed, and never oneself', () => {
  const all = membersOf([{ peer: 'me', sameTab: true, presence: { at: 'sea' } }, peer('a', { at: 'sea', name: 'Mia', who: 3, spot: [1, 2, 3, 0] }), peer('b', { at: 'moon' }), peer('c', {}), peer('d', { at: 'beach', name: 7, who: 99, spot: [1, 2, NaN, 0] }), peer('e', { at: 'constructor' })]);
  assert.deepEqual(all, [{ peer: 'a', edition: 0, name: 'Mia', who: 3, at: 'sea', spot: [1, 2, 3, 0] }, { peer: 'd', edition: 0, name: '7', who: 0, at: 'beach', spot: null }]);
});

test('the first screen says who is where, and one comes to the raft before anything else', () => {
  const m = (name, at) => ({ peer: name, name, who: 0, at, spot: null });
  assert.equal(lineOf([m('Mia', 'beach')]), 'Mia is on the beach');
  assert.equal(lineOf([m('Mia', 'sea'), m('Jo', 'sea')]), 'Jo and Mia are at sea'.replace('Jo and Mia', 'Mia and Jo'));
  assert.equal(lineOf([m('A', 'sea'), m('B', 'sea'), m('C', 'sea'), m('D', 'sea')]), 'A, B, C and 1 more are at sea');
  assert.equal(besideWhom([m('A', 'village'), m('B', 'village'), m('C', 'sea')]).name, 'C');
  assert.equal(besideWhom([m('A', 'beach'), m('B', 'village'), m('C', 'village')]).at, 'village');
  assert.equal(besideWhom([]), null);
});

test('nobody comes looking like somebody who is there', () => {
  assert.equal(freeWho([{ who: 2 }, { who: 3 }], 2), 0);
  const all = [];
  for (let i = 0; i < 16; i++) all.push({ who: freeWho(all, 2) });
  assert.equal(new Set(all.map((m) => m.who)).size, 16);
  assert.deepEqual(all.slice(12).map((m) => m.who), [4, 5, 6, 7]);
  assert.equal(freeWho([], 5), 5);
});

test('sixteen people are told apart by their colours', () => {
  const lab = (hex) => {
    const [r, g, b] = [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16) / 255).map((c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4)), f = (t) => (t > 0.008856 ? Math.cbrt(t) : 7.787 * t + 16 / 116), [x, y, z] = [(0.4124 * r + 0.3576 * g + 0.1805 * b) / 0.9505, 0.2126 * r + 0.7152 * g + 0.0722 * b, (0.0193 * r + 0.1192 * g + 0.9505 * b) / 1.089].map(f);
    return [116 * y - 16, 500 * (x - y), 200 * (y - z)];
  }, marks = [...readFileSync(join(here, '../../walk-page/page/friends.js'), 'utf8').matchAll(/mark: '(#\w{6})'/g)].map(([, m]) => m), all = marks.map(lab);
  assert.equal(marks.length, 16);
  for (const [i, a] of all.entries()) for (const [k, b] of all.entries()) if (k > i) assert.ok(Math.hypot(...a.map((v, j) => v - b[j])) > 14, `${marks[i]} ${marks[k]}`);
});

test('the plain figure is one of the people and moves as they do', async () => {
  const texts = [0, 1].map((i) => readFileSync(join(here, `../../walk-page/people/${i}.json`), 'utf8')), sent = plainOf(texts), all = await Folk.opened(texts.map((t) => JSON.parse(t))), plain = await Folk.opened([JSON.parse(sent)]), a = all.builds[0], b = plain.builds[0];
  assert.ok(sent.length < 60000, `${sent.length} bytes`);
  assert.deepEqual(plain.acts.map((x) => x.name).sort(), [...Does].sort());
  for (const { name, row, rows } of plain.acts) assert.deepEqual(b.laid.subarray(row * plain.wide, (row + rows) * plain.wide), a.laid.subarray(all.act[name].row * all.wide, (all.act[name].row + rows) * all.wide), name);
  assert.equal(b.levels.length, 3);
  for (const l of b.levels) assert.deepEqual([l.at, l.tri], [a.levels[1].at, a.levels[1].tri]);
});

test('a foul name is nobody\'s: the others read Somebody', () => {
  const named = (name) => membersOf([{ sameTab: false, peer: 'a', presence: { at: 'sea', name } }], isFoul)[0].name;
  for (const bad of ['Fuck', 'F u c k', 'sh1thead', 'N\u0456gger']) assert.equal(named(bad), 'Somebody', bad);
  for (const good of ['Mia', 'J\u00fcrgen', '\u674e', 'Cassandra', 'Tern', 'Hancock']) assert.equal(named(good), good);
});

test('a friend with an older page is said plainly, and how to come together; a page that is itself the older one offers the newer', () => {
  const m = (name, edition) => ({ name, edition }), of = (v) => membersOf([{ peer: 'a', presence: { at: 'sea', name: 'Mia', v } }])[0].edition;
  assert.deepEqual([of(undefined), of(4), of('5'), of(-1), of(1e9)], [0, 4, 0, 0, 0]);
  assert.equal(ofAnotherPage([]), null);
  assert.equal(ofAnotherPage([m('Mia', Edition)]), null);
  const old = ofAnotherPage([m('Mia', 0), m('Tom', Edition)]);
  assert.ok(!old.renews && /^Mia still has an older page/.test(old.line) && /Mia closes it and opens your link again/.test(old.line), old.line);
  assert.match(ofAnotherPage([m('Mia', 0), m('Tom', 3)]).line, /^Mia and Tom still have .* They close it and open/);
  const newer = ofAnotherPage([m('Mia', 0), m('Tom', Edition + 1)]);
  assert.ok(newer.renews && /^Tom has a newer page/.test(newer.line));
});

test('in the common world an older page is said only of whoever is on one\'s own raft, and nobody is told to open a link they never had', () => {
  const all = [{ peer: 'a', name: 'Mia', edition: 0 }, { peer: 'b', name: 'Tom', edition: 0 }], said = (sails) => ofAnotherPage(all, { common: true, sails });
  assert.equal(said(() => false), null);
  const { line, renews } = said((peer) => peer === 'b');
  assert.ok(!renews && /^Tom still has an older page/.test(line) && !/Mia|link/.test(line), line);
  assert.ok(ofAnotherPage([{ peer: 'c', name: 'Ann', edition: Edition + 1 }], { common: true, sails: () => false }).renews);
});
