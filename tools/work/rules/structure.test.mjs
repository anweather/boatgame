// The structure rules (#1542) on made-up files: a copied reader, an experiment's class with no plain test, an include too big or grown, a long shader line, one look's names in another's branch.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readSettings, readerCopies, switchTests, includeSizes, shaderLines, lookCrossings, structureFindings, stripComments, testsFolderOf, placedTests } from './structure.mjs';

const settings = readSettings(`# a comment
code game/
reader-home game/World/CommandLine.cs
reader-copy TryParse\\(\\s*\\w+\\s*\\[\\s*\\w+\\s*\\+\\s*1\\s*\\]
switch-tests core/Tests.{Module}/
include-most 10
include-grows 0.10
include-grows-from 5
shader-line-most 40
look fluff _CloudFluff Fluff*
look gold _CloudGold Gold* gold
`);

test("the game's own settings file reads", () => {
  const here = dirname(fileURLToPath(import.meta.url));
  const s = readSettings(readFileSync(join(here, '..', 'structure.txt'), 'utf8'));
  assert.ok(s.readerCopy.test('float.TryParse(args[at + 1], x, out s)'));
  assert.ok(s.looks.length >= 5);
  assert.ok(s.includeMost > 0 && s.shaderLineMost > 0);
  assert.throws(() => readSettings('nonsense 1'), /unknown key nonsense/);
});

test("a switch's value read by a copy of the reader is found, not in the shared reader's file", () => {
  const files = [
    ['game/Sky/Fluff.cs', 'class Fluff {\n  static float S(string[] args) { int at = 0; float.TryParse(args[at + 1], out float s); return s; }\n}\n'],
    ['game/World/CommandLine.cs', 'static class CommandLine { static float N(string[] a, int i) { float.TryParse(a[i + 1], out float s); return s; } }\n'],
  ];
  const found = readerCopies(files, settings);
  assert.equal(found.length, 1);
  assert.equal(found[0].key, 'reader-copy game/Sky/Fluff.cs');
  assert.equal(found[0].line, 2);
});

test('a class named by an experiment switch is plain and named by a test in its module', () => {
  const switches = [{ name: '-cloud-fluff', owner: 'sky', issue: '#1518' }, { name: '-cloud-gold', owner: 'sky', issue: '#1526' }, { name: '-rim', owner: 'sky', issue: '#1492' }, { name: '-bench', owner: 'measure', issue: '' }];
  const files = [
    ['game/Sky/CloudFluff.cs', 'class CloudFluff { const string Flag = "-cloud-fluff"; }'],
    ['game/Sky/CloudGold.cs', 'class CloudGold { const string Flag = "-cloud-gold"; }'],
    ['game/Sky/CloudRim.cs', 'class CloudRim { const string Flag = "-rim"; }'],
    ['game/Sky/Tests/RimTests.cs', 'class X { string s = "-rim"; }'],
    ['game/World/CommandLine.cs', 'new("-cloud-fluff"), new("-rim")'],
    ['game/Measure/Bench.cs', 'class Bench { const string Flag = "-bench"; }'],
  ];
  const plain = new Set(['game/Sky/CloudGold.cs', 'game/Sky/CloudRim.cs']);
  const testFiles = [['core/Tests.Sky/CloudGoldTests.cs', 'class T { void A() { CloudGold.Share(0f); } }'], ['core/Tests.World/RimTests.cs', 'CloudRim']];
  const found = switchTests({ switches, files, plain, testFiles, settings });
  assert.deepEqual(found.map((x) => x.key), ['switch-test game/Sky/CloudFluff.cs', 'switch-test game/Sky/CloudRim.cs']);
  assert.match(found[0].said, /is not plain/);
  assert.match(found[1].said, /no test in core\/Tests\.Sky\//);
  assert.equal(testsFolderOf('core/Tests.{Module}/', 'islandmaker'), 'core/Tests.Islandmaker/');
});

test("a test kept beside the game's code counts for the project that lists it, and for no other", () => {
  const files = [['game/Sky/Bolt.cs', 'class Bolt { const string Flag = "-bolt"; }'], ['game/Sky/Tests/BoltTests.cs', 'class T { void A() { Bolt.Of(1); } }']];
  const switches = [{ name: '-bolt', owner: 'sky', issue: '#1533' }];
  const plain = new Set(['game/Sky/Bolt.cs']);
  const found = (project) => switchTests({ switches, files, plain, testFiles: placedTests(files, [{ file: 'game/Sky/Tests/BoltTests.cs', project }, { file: 'game/Gone.cs', project: 'sky' }], settings.testsFolder), settings });
  assert.deepEqual(found('sky'), []);
  assert.deepEqual(found('sea').map((x) => x.key), ['switch-test game/Sky/Bolt.cs']);
  assert.deepEqual(placedTests(files, [], settings.testsFolder), []);
});

test('a shader include over its size, or grown past its share on the branch', () => {
  const big = Array.from({ length: 12 }, (_, i) => `float a${i};`).join('\n');
  const files = [['game/Sky/Big.hlsl', big], ['game/Sky/Small.hlsl', 'a\nb\nc'], ['game/Sky/Grown.hlsl', 'a\nb\nc\nd\ne\nf\ng'], ['game/Sky/Sky.shader', big]];
  const found = includeSizes(files, settings, new Map([['game/Sky/Grown.hlsl', 6], ['game/Sky/Small.hlsl', 1]]));
  assert.deepEqual(found.map((x) => x.key), ['include-size game/Sky/Big.hlsl', 'include-growth game/Sky/Grown.hlsl']);
  assert.match(found[1].said, /grew from 6 to 7 lines/);
});

test('a line of shader code over its length', () => {
  const found = shaderLines([['game/Sky/A.hlsl', 'short\n' + 'x'.repeat(41) + '\n' + 'y'.repeat(40) + '   '], ['game/Sky/A.cs', 'z'.repeat(99)]], settings);
  assert.deepEqual(found.map((x) => [x.key, x.line]), [['shader-line game/Sky/A.hlsl', 2]]);
});

test("one look's names inside another look's branch, comments not read", () => {
  const hlsl = [
    'float Light(float od) {',
    '  float gold = _CloudGold.x;',
    '  [branch] if (gold > 0.0)',
    '  {',
    '    sun = Golden(sun, gold);',
    '    sunlit = lerp(0.65, FluffFloor, saturate(_CloudFluff));',
    '    // FluffFloor in a comment',
    '  }',
    '  if (_CloudFluff > 0.0) v -= Fluff(q);',
    '  if (_CloudFluff > 0.0 && gold > 0.0) v = 0;',
    '  if (_CloudFluff > 0.0) v -= GoldHeld(q);',
    '}',
  ].join('\n');
  const found = lookCrossings([['game/Sky/SkyCommon.hlsl', hlsl]], settings);
  assert.deepEqual(found.map((x) => x.line), [6, 11]);
  assert.match(found[0].said, /fluff's names inside gold's branch/);
  assert.match(found[1].said, /gold's names inside fluff's branch/);
  assert.equal(stripComments('a // b\nc /* d\ne */ f "g//h"'), 'a     \nc     \n     f "    "');
});

test('the rules together read only the code folder', () => {
  const found = structureFindings({ files: [['other/A.hlsl', 'x'.repeat(99)], ['game/A.hlsl', 'x'.repeat(99)]], settings });
  assert.deepEqual(found.map((x) => x.path), ['game/A.hlsl']);
});
