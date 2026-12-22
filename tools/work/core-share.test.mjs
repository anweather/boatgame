// The core's share of each module (R47, tools/work/core-share.mjs): measured by module, kept, and a fall fails.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { counted, coreFiles, lineCount, shares, readKept, keptText, shareFindings, measure, KeptFile } from './core-share.mjs';
import { readMap } from './rules/modules.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
const S = 'unity/Assets/Boat/Scripts/';

test('only the game\'s C# outside tests and Editor folders is counted', () => {
  assert.ok(counted(S + 'Land/Village.cs'));
  assert.ok(!counted(S + 'Land/Tests/HaulTests.cs'));
  assert.ok(!counted(S + 'Land/Editor/LandPart.cs'));
  assert.ok(!counted(S + 'Land/Shaders/Land.shader'));
  assert.ok(!counted('unity/Assets/Boat/Editor/SailingTestBuilder.cs'));
});

test('the core is what the project compiles, a file or a folder\'s files, less what it removes', () => {
  const project = '<Compile Include="$(Game)Sea/Breakers.cs" Link="x" />\n<Compile Include="$(Game)Kit/*.cs" Link="y" />\n<Compile Remove="$(Game)Kit/Gone.cs" />';
  const paths = [S + 'Sea/Breakers.cs', S + 'Sea/Sea.cs', S + 'Kit/KitPart.cs', S + 'Kit/Gone.cs', S + 'Kit/Drawn/KitDrawn.cs'];
  assert.deepEqual([...coreFiles(project, paths)].sort(), [S + 'Kit/KitPart.cs', S + 'Sea/Breakers.cs']);
});

test('a module\'s share is its core lines over its lines, rounded down to a tenth', () => {
  const map = readMap('Scripts/Sea/ sea\nScripts/Land/ land\nmodule sea uses\nmodule land uses\n');
  const files = new Map([[S + 'Sea/Breakers.cs', 'a\nb\n'], [S + 'Sea/Sea.cs', 'a\nb\nc\nd\n'], [S + 'Land/Village.cs', 'a\n']]);
  const rows = shares(files, map, new Set([S + 'Sea/Breakers.cs']));
  assert.deepEqual(rows.map((r) => [r.module, r.lines, r.core, r.share]), [['land', 1, 0, 0], ['sea', 6, 2, 33.3]]);
  assert.equal(lineCount('a\nb'), 2);
  assert.equal(lineCount('a\nb\n'), 2);
});

test('a share that falls below its kept number fails; one that rises is a note', () => {
  const kept = readKept(keptText([{ module: 'sea', lines: 6, core: 2, share: 33.3 }, { module: 'land', lines: 10, core: 5, share: 50 }]));
  assert.deepEqual([...kept], [['sea', 33.3], ['land', 50]]);
  const { errors, notes } = shareFindings([{ module: 'sea', lines: 6, core: 1, share: 16.6 }, { module: 'land', lines: 10, core: 6, share: 60 }], kept);
  assert.equal(errors.length, 1);
  assert.match(errors[0], /the sea module's share .* fell to 16\.6% from the 33\.3%/);
  assert.equal(notes.length, 1);
  assert.match(notes[0], /land module's share rose to 60\.0%/);
});

test('no module\'s share in the repository is below its kept number', () => {
  const kept = readKept(readFileSync(join(root, KeptFile), 'utf8'));
  assert.ok(kept.size > 20);
  assert.deepEqual(shareFindings(measure(root), kept).errors, []);
});
