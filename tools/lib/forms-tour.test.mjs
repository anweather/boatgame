// The PC's tour of the shaders' forms (tools/lib/forms-tour.mjs): its starts name files, words and switches the game has, a start file is read, and what each place added is counted.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from './machine.mjs';
import { argsOf, counted, kept, starts, switchesOf, told } from './forms-tour.mjs';

const read = (f) => readFileSync(path.join(root, f), 'utf8'), known = read('unity/Assets/Boat/Scripts/World/CommandLine.cs');
const folder = path.join(root, 'docs/work/reviews/next-play-build/folder'), fileOf = (n) => readFileSync(path.join(folder, readdirSync(folder).find((f) => f.startsWith(`${n} `))), 'utf8');
const list = (...forms) => `# WindowsPlayer-Direct3D11, x: y\n# card a\n${forms.map(([f, ms]) => `Boat/${f} | LIT | - | kept | ${ms}`).join('\n')}\n`;

test('every start has its start file, its script and switches the game knows', () => {
  for (const s of starts) {
    const words = argsOf(s, switchesOf(fileOf(s.file)), { folder: '/x', tried: '/x/t.txt' });
    for (const w of words.filter((w) => w.startsWith('-') && w !== s.needs)) assert.ok(known.includes(`new("${w}"`), `${s.name}: ${w}`);
    if (s.tried) assert.ok(existsSync(path.join(root, 'tools', s.tried)), s.tried);
    if (s.lines) assert.ok(s.lines(read).length > 20, s.name);
    assert.equal(words.filter((w) => w === '-record-forms').length, 1);
  }
  assert.equal(new Set(starts.map((s) => s.first)).size, starts.length);
  assert.deepEqual([1, 2, 3, 4, 5, 6, 7].filter((n) => !starts.some((s) => s.file === n)), []);
});

test('the scripts ask only for words a scripted player takes', () => {
  const words = ['ScriptedPlayer', 'IsleTried', 'HomeTried', 'PlaySaid', 'FormsTour', 'CitiesTried', 'RaftLed'].map((c) => read(`unity/Assets/Boat/Scripts/Measure/${c}.cs`)).join('\n');
  for (const s of starts.filter((s) => s.tried)) for (const l of read(`tools/${s.tried}`).split('\n').map((l) => l.split('#')[0].trim()).filter(Boolean)) assert.ok(words.includes(`"${l.split(' ')[0]}"`), `${s.tried}: ${l}`);
});

test('the bench is asked for chapters there are', () => {
  const chapters = read('unity/Assets/Boat/Scripts/Measure/FormChapters.cs');
  for (const c of starts.find((s) => s.bench).bench.split(',')) assert.ok(new RegExp(`new FormChapter\\(("${c}"|${c === 'weather' ? 'Weather' : '~'})`).test(chapters), c);
});

test('a start file gives its switches without its save and its log', () => {
  assert.deepEqual(switchesOf('start "" "%~dp0Boat.exe" -new-game -start-hour 8.5 -castle-town -save-folder "%~dp0save it" -logFile "%~dp0save it\\walk.log"\r\n'), ['-start-hour', '8.5', '-castle-town']);
  assert.throws(() => switchesOf('echo'));
});

const places = [
  { start: 'home', name: '01-home', text: list(['Land', 40], ['Sea', 2]) },
  { start: 'home', name: '02-night', text: list(['Glow', 1]) },
  { start: 'castle', name: '01-castle', text: list(['Land', 38], ['Sea', 2]) },
  { start: 'castle', name: '02-hall', text: list(['Sea', 2]) },
  { start: 'cave', name: '01-cave', text: list(['Land', 41], ['Water', 900]) },
];

test('a form is counted where it is first drawn, and a place that adds none is left out unless a game can begin there', () => {
  const rows = counted(places);
  assert.deepEqual(rows.map((r) => [r.name, r.drawn, r.added, r.ms, r.dear]), [['home', 2, 2, 42, 1], ['night', 1, 1, 1, 0], ['castle', 2, 0, 0, 0], ['hall', 1, 0, 0, 0], ['cave', 2, 1, 900, 1]]);
  assert.deepEqual(kept(rows).map((k) => k.file), ['01-home.forms.txt', '02-night.forms.txt', '03-castle.forms.txt', '04-cave.forms.txt']);
  const said = told(rows).join('\n');
  assert.match(said, /\| hall \| castle \| 0 \(adds nothing: left out\)/);
  assert.match(said, /4 forms, 943 ms of the driver's in all; 2 of them over 5 ms, 940 ms/);
  assert.match(said, /a start at home: 942 ms behind the dark/);
});
