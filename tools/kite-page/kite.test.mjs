// The page of tomorrow's kite: the weather it carries is .NET's to the bit (left out, and said so, where there is no .NET); the lines swapped in the walking page's files are each there once; between two moments the wind goes from the one to the other; a wet sheet only stirs, a dry one streams where the wind blows and falls when its pegs are gone.
import assert from 'node:assert/strict';
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { hasNet, root, turned } from '../walk-code/make.mjs';
import { Weather, named, peaks, swapped } from './make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), skip = hasNet() ? false : 'no .NET 8 on this machine: the page\'s weather is not held against the game\'s', folder = mkdtempSync(join(tmpdir(), 'kite-test-'));
writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
for (const f of ['airs.js', 'sheet.js', 'row.js', 'told.js']) copyFileSync(join(here, 'page', f), join(folder, f));
const own = (f) => import(pathToFileURL(join(folder, f)));
test.after(() => rmSync(folder, { recursive: true }));

test('the weather and the storms on the page are the game\'s to the bit', { skip }, async () => {
  const tool = ['run', '--project', join(root, 'core/Experiments/TomorrowsKite'), '-c', 'Release', '--'], net = spawnSync('dotnet', [...tool, 'bits', '1', '30'], { encoding: 'utf8' }).stdout.split('\n').filter((l) => /^([\da-f]{8} ){13}[\da-f]{8}$/.test(l.trim()));
  execFileSync('dotnet', [...tool, 'told', join(folder, 'worlds.json'), '1'], { stdio: 'ignore' });
  writeFileSync(join(folder, 'weather.js'), turned(Weather, join(folder, 'raw.js'), named(Weather)));
  const { row } = (await own('row.js')).rowsOf(await own('weather.js'), JSON.parse(readFileSync(join(folder, 'worlds.json'), 'utf8'))), f = new Float32Array(1), u = new Uint32Array(f.buffer), hex = (v) => ((f[0] = v), u[0].toString(16).padStart(8, '0'));
  assert.equal(net.length, 30);
  net.forEach((line, k) => {
    const r = row(1, 1300 + k * 517), theirs = line.split(' ');
    assert.deepEqual([...r.toward, r.speed, r.gusts, r.storm, r.rain].map(hex), theirs.slice(0, 6), `moment ${k}`);
    assert.deepEqual([r.storms.length, r.storms[0]?.wide ?? 0, r.storms[0]?.whole ?? 0].map(hex), [theirs[7], theirs[10], theirs[11]], `storms of moment ${k}`);
  });
});

const there = spawnSync('git', ['cat-file', '-e', 'origin/pages/peak:main.js'], { cwd: root }).status === 0;
test('each line swapped is there once', { skip: there ? false : 'the branch pages/peak is not fetched here' }, () => {
  const swaps = JSON.parse(readFileSync(join(here, 'swaps.json'), 'utf8'));
  for (const [f, list] of Object.entries(swaps)) swapped(f, peaks(f), list);
});

test('between two moments the wind goes from the one to the other, and tomorrow is the row a day later', async () => {
  const { Airs, between } = await own('airs.js'), row = (toward, speed, hour) => ({ toward, speed, gusts: 0, storm: 0, rain: 0, hour, sun: [0, 1, 0], storms: [{ at: [9000 + speed, 0], wide: 3000, whole: 1, life: [1, 1, 1] }] }), a = row([1, 0], 4, 23.9), b = row([0, 1], 8, 0.1), half = between(a, b, 0.5);
  assert.ok(Math.abs(half.toward[0] - Math.SQRT1_2) < 1e-9 && half.speed === 6);
  assert.ok(half.hour < 0.01 || half.hour > 23.99);
  assert.deepEqual([half.storms.length, half.storms[0].whole, half.storms[0].at[0]], [1, 1, 9006]);
  const airs = new Airs({ rows: Array.from({ length: 9 }, (_, k) => row([1, 0], k, k)), from: 100, each: 10, day: 40, begins: 100 });
  assert.equal(airs.at(115).speed + 4, airs.at(155).speed);
  assert.equal(airs.reaches(170), true);
  assert.equal(airs.reaches(185), false);
});

test('a sheet hangs while it is wet, streams when it is dry, and goes when it is let go', async () => {
  const { Sheet } = await own('sheet.js'), after = (dry, wind, lets) => {
    const s = new Sheet((u) => [0, 19, u - 0.5], [1, 1, 1]);
    for (let k = 0; k < 240; k++) {
      if (lets && k === 120) s.lets(1.01);
      s.step(1 / 60, wind, dry, 0.15, () => -100, k / 60);
    }
    assert.ok(s.points.flat().every(Number.isFinite));
    return s.middle;
  };
  assert.ok(Math.abs(after(0, [-12, 0, 0])[0]) < 0.6 * Math.abs(after(1, [-12, 0, 0])[0]), 'a wet one only stirs');
  assert.ok(after(1, [-12, 0, 0])[0] < -0.35);
  assert.ok(after(1, [17, 0, 0])[0] > 0.35);
  assert.ok(after(1, [-12, 0, 0], true)[0] < -3);
});
