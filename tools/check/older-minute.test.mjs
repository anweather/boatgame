// No shader of the sky or the sea takes Unity's older compiler over a minute (#1647: the light clouds took it ten, and a build stood still for them). Where that compiler is not to be had, on a Mac and on Linux with no Wine, the test is skipped and says how to get it. A shader unchanged since the last time is not compiled again; the first time takes some minutes.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { test } from 'node:test';
import { howToGetIt, wineAndBuilder } from './unity-compile/older.mjs';
import { slowest } from './unity-compile/shaders.mjs';

const root = path.resolve(import.meta.dirname, '..', '..'), here = process.platform === 'win32' || (process.platform === 'linux' && wineAndBuilder());

test("no shader of the sky or the sea takes Unity's older compiler over a minute", { skip: here ? false : `no older compiler here${process.platform === 'linux' ? `: ${howToGetIt}` : ''}` }, () => {
  const run = spawnSync(process.execPath, ['--no-warnings', 'tools/check/unity-compile.mjs', '--shaders', '/Sky/,/Sea/'], { cwd: root, encoding: 'utf8' });
  assert.match(run.stdout, /by the older compiler too/, run.stdout + run.stderr);
  assert.deepEqual(run.stdout.split('\n').filter((l) => l.includes(`takes over ${slowest} s to compile`)), []);
});
