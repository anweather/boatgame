// The page's own turner: the thousand steps, the corners of C# and the rules the page runs on give .NET's numbers to the bit once turned; what it does not know it refuses by file and line, writing nothing; and the rules the page carries (walk-page/page/rules.js) are what it makes of the C# today. It builds what it needs, a minute the first time; left out, and said so, where there is no .NET. The shader's cuts are tried anywhere.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { Asked, hasNet, here, kept, root, turned, turner } from './make.mjs';
import { plainName, without } from './sea.mjs';

const skip = hasNet() ? false : 'no .NET 8 on this machine: the page\'s numbers are not held against the game\'s', folder = mkdtempSync(join(tmpdir(), 'turned-'));
const turns = (out, types, ...more) => JSON.parse(spawnSync('dotnet', [turner(), root, out, ...types, ...more], { encoding: 'utf8' }).stdout);
test.after(() => rmSync(folder, { recursive: true }));

const x64 = process.arch === 'arm64' ? 'an ARM processor casts a number too large to the nearest whole one, and an x64, the players\' own, to the least: held on the PC and in the cloud' : skip;

test('a thousand steps, the corners of C# and the page\'s rules are .NET\'s to the bit', { skip: x64 }, () => {
  const out = join(folder, 'same.mjs'), net = join(folder, 'net.bin'), with_ = ['Thousand', 'Corners', 'Learnt', 'Rules', 'OwnBodyRun', 'SittingRun'];
  const made = spawnSync('dotnet', ['build', join(here, 'Same'), '-c', 'Release', '-o', join(here, 'build/same'), '-v', 'q', '--nologo'], { encoding: 'utf8' });
  assert.equal(made.status, 0, made.stdout);
  assert.equal(spawnSync('dotnet', [join(here, 'build/same/same.dll'), net]).status, 0);
  const ways = [[], ['--apart']].map((more, i) => {
    const file = join(folder, `same-${i}.mjs`), told = turns(file, ['SolidFolk', 'WordsLaid', 'TownStride', 'Thousand'], ...with_.flatMap((n) => ['--with', join(here, `Same/${n}.cs`)]), ...more);
    assert.deepEqual(told.refused, []);
    return file;
  });
  for (const file of ways) {
    const same = spawnSync(process.execPath, [join(here, 'same.mjs'), net, file], { encoding: 'utf8' });
    assert.equal(same.status, 0, same.stdout);
    assert.ok(JSON.parse(same.stdout).numbers > 50000, same.stdout);
  }
});

test('what it does not know it refuses, by its line, and writes nothing', { skip }, () => {
  const odd = join(folder, 'Odd.cs'), out = join(folder, 'odd.js');
  writeFileSync(odd, 'public static class Odd\n{\n    public static decimal Far(decimal a) => a * 3m;\n    public static string Kind(object o) => o is string s ? s : typeof(Odd).Name;\n    public static int Many(int[,] a) => a[0, 1];\n    public static T Empty<T>() => default;\n    public static float Both() => Empty<float>() + (Empty<string>() == null ? 1f : 0f);\n    public static int Threads() => LowWork.Threads.Count;\n}\n');
  const told = turns(out, ['Odd'], '--with', odd);
  assert.equal(told.fine, false);
  for (const line of [3, 4, 5, 6, 8]) assert.ok(told.refused.some((r) => r.startsWith(`Odd.cs:${line} `)), told.refused.join('\n'));
  assert.equal(existsSync(out), false);
});

test('the rules the page carries are the game\'s files as they stand', { skip }, () => {
  assert.equal(turned(Asked, join(folder, 'rules.js')), readFileSync(kept, 'utf8'), 'node tools/walk-code/make.mjs writes them again');
});

test('a texture nothing filled is taken out of a shader, whatever stands in its brackets', () => {
  const text = 'uniform highp sampler2D Wake;\nuniform highp sampler2D Lace;\nx = texture(Wake, (a + vec2(b(1.0), 2.0))) + textureLod(Lace, a, 0.0) + textureLod(Wake, a, f(g(0.0))).x;';
  assert.equal(without(text, 'Wake'), 'uniform highp sampler2D Lace;\nx = vec4(0.0) + textureLod(Lace, a, 0.0) + vec4(0.0).x;');
  assert.equal(plainName('SPIRV_Cross_Combined_SeaLacesampler_SeaDetail'), '_SeaLace');
});
