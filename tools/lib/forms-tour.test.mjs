// The PC's tour of the shaders' forms (tools/lib/forms-tour.mjs): its starts name files, words and switches the game has, a start file is read, and what each place added is counted.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from './machine.mjs';
import { addedByName, argsOf, counted, filled, kept, starts, switchesOf, told, trimmed } from './forms-tour.mjs';
import { crossed, never, rare, where } from './forms-where.mjs';

const read = (f) => readFileSync(path.join(root, f), 'utf8'), known = read('unity/Assets/Boat/Scripts/World/CommandLine.cs');
const folder = path.join(root, 'docs/work/reviews/seventh-build/folder'), fileOf = (n) => readFileSync(path.join(folder, readdirSync(folder).find((f) => f.startsWith(`${n} `))), 'utf8');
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
  assert.deepEqual([1, 2, 3, 4, 5, 6, 7, 10, 12, 13].filter((n) => !starts.some((s) => s.file === n)), []);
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
  { start: 'castle-town', name: '01-castle', text: list(['Land', 38], ['Sea', 2]) },
  { start: 'castle-town', name: '02-hall', text: list(['Sea', 2]) },
  { start: 'cave', name: '01-cave', text: list(['Land', 41], ['Water', 900]) },
];

test('a form is counted where it is first drawn, and a place that adds none is left out unless a game can begin there', () => {
  const rows = counted(places);
  assert.deepEqual(rows.map((r) => [r.name, r.drawn, r.added, r.ms, r.dear]), [['home', 2, 2, 42, 1], ['night', 1, 1, 1, 0], ['castle', 2, 0, 0, 0], ['hall', 1, 0, 0, 0], ['cave', 2, 1, 900, 1]]);
  assert.deepEqual(kept(rows).map((k) => k.file), ['01-home.forms.txt', '02-night.forms.txt', '03-castle.forms.txt', '04-cave.forms.txt']);
  const said = told(rows).join('\n');
  assert.match(said, /\| hall \| castle-town \| 0 \(adds nothing: left out\)/);
  assert.match(said, /4 forms, 943 ms of the driver's in all; 2 of them over 5 ms, 940 ms/);
  assert.match(said, /a start at home: 942 ms behind the dark/);
  assert.match(said, /a start at castle: 940 ms behind the dark/, 'its own two and the cave\'s dear one');
  assert.doesNotMatch(said, /a start at hall/);
});

test('each shader of the game has its place on the tour, is put on the lists by name, or is in no build', () => {
  const shaders = readdirSync(path.join(root, 'unity/Assets/Boat'), { recursive: true }).filter((f) => f.endsWith('.shader') && !/[\\/](Tests|Editor)[\\/]/.test(f)).map((f) => /^\s*Shader\s+"([^"]+)"/m.exec(read(`unity/Assets/Boat/${f}`))[1]);
  const told = [...Object.keys(where), ...Object.keys(rare), ...Object.keys(never)];
  assert.deepEqual(shaders.filter((s) => !told.includes(s)), [], 'where is it drawn? tools/lib/forms-where.mjs');
  assert.deepEqual(told.filter((s) => !shaders.includes(s)), []);
  assert.equal(new Set(told).size, told.length);
  for (const [s, at] of Object.entries(where)) assert.ok(starts.some((r) => r.name === at), `${s}: ${at}`);
});

const form = (shader, pass, on, ms = 7) => ({ shader, pass, on, key: `${shader} | ${pass} | ${on.join(' ') || '-'}`, ms });

test('what the weather turns is turned over each form its pass can have it in, and the giant bird comes over what stands', () => {
  const declared = { Land: new Set(['SAND_RUNS', 'LOW_HAZE']), Kit: new Set(['KIT_WET', 'KIT_CUT', '_LIGHT_COOKIES']), Trace: new Set(['SKY_FLASH', 'SKY_RAYS']) };
  const more = crossed([form('Land', 'LIT', ['LOW_HAZE']), form('Kit', 'LIT', ['KIT_CUT']), form('Trace', 'T', []), form('Strange', 'LIT', ['SAND_RUNS'])], (s) => declared[s] ?? null);
  assert.deepEqual(more.map((f) => f.key).sort(), ['Kit | LIT | KIT_CUT _LIGHT_COOKIES', 'Kit | LIT | KIT_WET', 'Kit | LIT | KIT_WET _LIGHT_COOKIES', 'Kit | LIT | _LIGHT_COOKIES', 'Kit | LIT | -', 'Land | LIT | LOW_HAZE SAND_RUNS', 'Trace | T | SKY_FLASH', 'Trace | T | SKY_FLASH SKY_RAYS', 'Trace | T | SKY_RAYS'].sort());
  assert.ok(more.every((f) => f.ms === 7), 'as dear as the form it was made of');
});

test('the lists by name are lists as the game reads them', () => {
  const rows = counted(places), v = (pass, on) => ({ pass, on, declared: ['LOW_HAZE'], profile: 'ps_6_0' });
  const [turned, seldom] = addedByName(rows, { declaredBy: (s) => (s === 'Boat/Land' ? new Set(['SAND_RUNS']) : null), variantsOf: () => [v('pass 1', ['LOW_HAZE']), v('pass 1', []), v('Meta', ['LOW_HAZE'])] }, ['Boat/Whale']);
  assert.match(turned.text, /^# WindowsPlayer-Direct3D11, the-weathers-turns: .*\n# card a\nBoat\/Land \| LIT \| SAND_RUNS \| kept \| 40\.00\n$/);
  assert.match(seldom.text, /\nBoat\/Whale \| <UNNAMED PASS 0> \| LOW_HAZE \| kept \| 0\.00\n$/);
  assert.deepEqual(counted([...places, turned, seldom]).slice(-2).map((r) => r.added), [1, 1]);
});

test('a word its pass does not know makes no form of its own', () => {
  const text = '# WindowsPlayer-Direct3D11, x: y\nLand | LIT | A SHADOW | kept | 3.00\nLand | LIT | A | kept | 2.00\nUrp | LIT | SHADOW | kept | 1.00\n';
  assert.equal(trimmed(text, (s) => (s === 'Land' ? new Set(['A']) : null)), '# WindowsPlayer-Direct3D11, x: y\nLand | LIT | A | kept | 5.00\nUrp | LIT | SHADOW | kept | 1.00\n');
});

test('a list the game heard nothing for is filled from what Unity wrote in its log until that place ended', () => {
  const up = (shader, pass, stage, words, ms) => `Uploaded shader variant to the GPU driver: ${shader} (instance 0x1), pass: ${pass}, stage: ${stage}, keywords ${words}, time: ${ms} ms`;
  const log = [
    up('Boat/Land', 'ForwardLit', 'vertex', 'LOW_HAZE', 0.5), up('Boat/Land', 'ForwardLit', 'pixel', 'SAND_RUNS LOW_HAZE', 7), up('Hidden/BlitCopy', '<Unnamed Pass 0>', 'pixel', '<no keywords>', 0.1),
    'FORMS 01-home: 0 forms not drawn before, 0 ms of the driver\'s, 0 not to be asked for by name',
    up('Boat/Sea', 'Sea', 'pixel', '<no keywords>', 2),
    'FORMS 02-village: 0 forms not drawn before, 0 ms of the driver\'s, 0 not to be asked for by name',
  ].join('\r\n'), empty = '# WindowsPlayer-Direct3D11, 01-home: heads\n';
  assert.equal(filled(empty, '01-home', log), `${empty}Boat/Land | FORWARDLIT | LOW_HAZE SAND_RUNS | kept | 7.50\nHidden/BlitCopy | <UNNAMED PASS 0> | - | kept | 0.10\n`);
  assert.equal(filled(empty, '02-village', log), `${empty}Boat/Sea | SEA | - | kept | 2.00\n`);
  assert.equal(filled(`${empty}Boat/Sky | SKY | - | kept | 1.00\n`, '01-home', log), `${empty}Boat/Sky | SKY | - | kept | 1.00\n`);
});
