// The eye flown through the sky for some hundred frames on the sky bench: no dot of the clouds may be a number that is no number or far too great, with the guard on the kept picture (CloudTraced.hlsl Sound) taken out, and one planted in the trace may not live in the kept picture with the guard in. Skipped where the bench has no compiler or driver (README.md); about two minutes where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), scripts = resolve(here, '../../unity/Assets/Boat/Scripts');
const brightestOfACloud = 20;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const stormBehind = ['--hour', '15.5', '--yaw', '90', '--pitch', '0', '--eye', '3000', '--weather', 'storm=12@270:0.9', '--flies', '600,0,0', '--tips', '0.6', '--turns', '1.5'];
const intoALowSun = ['--hour', '16.8', '--yaw', 'sun', '--pitch', '0', '--eye', '3000', '--flies', '0,0,500'];
const awayFromIt = ['--hour', '16.8', '--yaw', 'sun+180', '--pitch', '-5', '--eye', '3000', '--flies', '0,0,-600'];
const upThroughTheBase = ['--hour', '12', '--yaw', '0', '--pitch', '2', '--eye', '300', '--weather', 'storm=8@180:0.9', '--flies', '0,400,300'];

function changed(change) {
  const folder = mkdtempSync(join(tmpdir(), 'sky-flight-'));
  for (const module of ['Sky', 'Air', 'World']) cpSync(join(scripts, module), join(folder, module), { recursive: true });
  const traced = join(folder, 'Sky/Shaders/CloudTraced.hlsl'), was = readFileSync(traced, 'utf8'), now = change(was);
  assert.notEqual(now, was, 'the shader no longer reads as this test changes it');
  writeFileSync(traced, now);
  return folder;
}

function watched(folder, flight, more = [], frames = '240') {
  const out = join(folder, 'flight.png');
  const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--out', out, '--size', '2560x1440', '--x', '3000', '--z', '3000', '--as-kept', '--watch', '--frames', frames, ...flight, ...more],
    { encoding: 'utf8', env: { ...process.env, SKY_BENCH_SHADERS: join(folder, 'Sky/Shaders') } });
  assert.equal(said.status, 0, said.stderr);
  const seen = JSON.parse(readFileSync(out.replace(/\.png$/, '.json'), 'utf8')).watched;
  return { tracedBad: Math.max(...seen.map((f) => f[0])), keptBad: Math.max(...seen.map((f) => f[2])), greatest: Math.max(...seen.map((f) => Math.max(f[1], f[3]))) };
}

test('no dot of the clouds is no number, or far too bright, however one flies', { skip: without }, () => {
  const folder = changed((text) => text.replace('return Sound(clouds);', 'return clouds;'));
  try {
    for (const flight of [stormBehind, intoALowSun, awayFromIt, upThroughTheBase])
      for (const clouds of [['--light'], []]) {
        const seen = watched(folder, flight, clouds);
        assert.equal(seen.tracedBad, 0, `${flight.join(' ')} ${clouds}: a dot traced as no number`);
        assert.ok(seen.greatest < brightestOfACloud, `${flight.join(' ')} ${clouds}: a dot as bright as ${seen.greatest}`);
      }
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test('a dot traced as no number is not kept', { skip: without }, () => {
  const folder = changed((text) => text.replace('return Sound(clouds);', 'return all(block == float2(100.0, 60.0)) ? asfloat(0x7fc00000u) : clouds;'));
  try {
    for (const clouds of [['--light'], []]) {
      const seen = watched(folder, stormBehind, clouds, '24');
      assert.ok(seen.tracedBad > 0, 'the bad number was never planted');
      assert.equal(seen.keptBad, 0);
    }
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
