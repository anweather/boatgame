// The film's frame numbers, the views files and the benchmark's table (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { columns, filmSummary, median } from './frames.mjs';
import { views, forced } from './views.mjs';

test('a median of an even count is the mean of the middle two', () => {
  assert.equal(median([3, 1, 2]), 2);
  assert.equal(median([4, 1, 3, 2]), 2.5);
});

test('a flicker is a big change that comes straight back', () => {
  const rows = ['dt_ms,near,far,sky,origin_x,origin_z'];
  const near = [10, 10.1, 10.2, 20, 10.3, 10.4, 10.5, 10.6];
  near.forEach((n, i) => rows.push(`${i === 5 ? 40 : 16.6},${n},5,${i},${i < 4 ? 0 : 4},0`));
  const lines = filmSummary(rows.join('\n') + '\n');
  assert.equal(lines[0], '8 frames; longest 40.0 ms; the sea mesh stepped 1 times');
  assert.equal(lines[1], "near: usual change 0.10; 2 big changes, 1 of them straight back again (a flicker); at the mesh's steps 9.70");
  assert.equal(lines[2], "far: usual change 0.00; 0 big changes, 0 of them straight back again (a flicker); at the mesh's steps 0.00");
});

test('the table is laid out in columns two spaces apart', () => {
  assert.deepEqual(columns('view,fps\nfair-sea,251\nisland,1000\n'), ['view      fps', 'fair-sea  251', 'island    1000']);
});

test('a views line: comments and blank lines skipped, the last field takes the rest', () => {
  const v = views('# name clock\n\nveil-halo    300  13.0  0 4 0  226  58  80  high=0.8,humidity=0.2\ntower 300 15.5 0 4 0 329 10\n', ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'fov', 'weather']);
  assert.equal(v.length, 2);
  assert.equal(v[0].fov, '80');
  assert.equal(v[0].weather, 'high=0.8,humidity=0.2');
  assert.equal(v[1].fov, '');
  assert.equal(v[1].weather, '');
});

test('a forced weather is written as the fields of WeatherCells.Local', () => {
  assert.equal(forced('high=0.8,humidity=0.2'), 'new WeatherCells.Local { high=0.8f, humidity=0.2f }');
  assert.equal(forced(''), 'null');
});

test('a real five-second film from the Mac gives the lines the old Python gave', () => {
  const csv = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'fixtures', 'film', 'frames.csv'), 'utf8');
  assert.deepEqual(filmSummary(csv), [
    '135 frames; longest 62.32 ms; the sea mesh stepped 15 times',
    "near: usual change 0.23; 5 big changes, 0 of them straight back again (a flicker); at the mesh's steps 0.21",
    "far: usual change 0.32; 6 big changes, 0 of them straight back again (a flicker); at the mesh's steps 0.29",
    "sky: usual change 0.37; 5 big changes, 0 of them straight back again (a flicker); at the mesh's steps 0.25",
  ]);
});
