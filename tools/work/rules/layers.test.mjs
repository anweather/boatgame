import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readRows, layerOf, sorted, checksFor } from './layers.mjs';

const kept = readRows(readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), '..', 'layers.txt'), 'utf8'));

test('a file takes its own row over its folder, and two layers where it names two', () => {
  assert.deepEqual(layerOf('unity/Assets/Boat/Scripts/Boats/BoatLevels.cs', kept), ['middle']);
  assert.deepEqual(layerOf('unity/Assets/Boat/Scripts/Look/PalmShape.cs', kept), ['middle']);
  assert.deepEqual(layerOf('unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', kept), ['near', 'far']);
  assert.deepEqual(layerOf('unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader.meta', kept), ['sky']);
  assert.equal(layerOf('tools/work/lint.mjs', kept), null);
});

test('a new file in a mixed folder is in no row until given one, and the checks follow the layers', () => {
  const s = sorted(['unity/Assets/Boat/Scripts/Sea/NewThing.cs', 'unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl', 'unity/Assets/Boat/Scripts/Sea.meta', 'unity/Assets/Boat/Scripts/Sea/CLAUDE.md.meta', 'docs/x.md'], kept);
  assert.deepEqual(s.unlisted, ['unity/Assets/Boat/Scripts/Sea/NewThing.cs']);
  assert.deepEqual(s.touched, ['far']);
  assert.deepEqual(s.outside, ['docs/x.md']);
  assert.ok(checksFor(['far']).some((c) => /horizon-views/.test(c)));
  assert.ok(checksFor(['near']).some((c) => /body hands/.test(c)));
  assert.throws(() => readRows('Scripts/X/ middling'));
});
