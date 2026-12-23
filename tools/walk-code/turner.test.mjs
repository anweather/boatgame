// The page's own turner: the thousand steps and the corners of C# give .NET's numbers to the bit once turned, and what it does not know it refuses by file and line, writing nothing. Left out where it is not built (README.md); the shader's cuts are tried anywhere.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { test } from 'node:test';
import { Types, here } from './make.mjs';
import { plainName, without } from './sea.mjs';

const turner = join(here, 'build/turner/turner.dll'), net = join(here, 'build/net.bin'), tree = resolve(process.env.CODE_TREE ?? join(here, '../..'));
const skip = existsSync(turner) && existsSync(net) && existsSync(join(tree, 'unity/Assets/Boat/Scripts/World/SolidFolk.cs')) ? false : 'the turner, .NET\'s numbers or the C# is not here';
const turns = (out, types, ...more) => JSON.parse(spawnSync('dotnet', [turner, tree, out, ...types, ...more], { encoding: 'utf8' }).stdout);

test('the thousand steps are .NET\'s to the bit', { skip }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'turned-')), out = join(folder, 'same.mjs');
  const told = turns(out, [...Types, 'Thousand'], '--with', join(here, 'Same/Thousand.cs'), '--with', join(here, 'Same/Corners.cs'));
  assert.deepEqual(told.refused, []);
  const same = spawnSync(process.execPath, [join(here, 'same.mjs'), net, out], { encoding: 'utf8' });
  assert.equal(same.status, 0, same.stdout);
  rmSync(folder, { recursive: true });
});

test('what it does not know it refuses, by its line, and writes nothing', { skip }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'turned-')), odd = join(folder, 'Odd.cs'), out = join(folder, 'odd.js');
  writeFileSync(odd, 'public static class Odd\n{\n    public static long Far(long a) => a * 3L;\n    public static string Kind(object o) => o is string s ? s : typeof(Odd).Name;\n}\n');
  const told = turns(out, ['Odd'], '--with', odd);
  assert.equal(told.fine, false);
  assert.ok(told.refused.some((r) => r.startsWith('Odd.cs:3 ')) && told.refused.some((r) => r.startsWith('Odd.cs:4 ')), told.refused.join('\n'));
  assert.equal(existsSync(out), false);
  rmSync(folder, { recursive: true });
});

test('a texture nothing filled is taken out of a shader, whatever stands in its brackets', () => {
  const text = 'uniform highp sampler2D Wake;\nuniform highp sampler2D Lace;\nx = texture(Wake, (a + vec2(b(1.0), 2.0))) + textureLod(Lace, a, 0.0) + textureLod(Wake, a, f(g(0.0))).x;';
  assert.equal(without(text, 'Wake'), 'uniform highp sampler2D Lace;\nx = vec4(0.0) + textureLod(Lace, a, 0.0) + vec4(0.0).x;');
  assert.equal(plainName('SPIRV_Cross_Combined_SeaLacesampler_SeaDetail'), '_SeaLace');
});
