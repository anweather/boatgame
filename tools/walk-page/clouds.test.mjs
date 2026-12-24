// The clouds on a page are the game's: page/clouds/ was turned from the sky's shaders as they stand now, word for word where the sky bench's tools are here to turn them again; every number a shader asks for is told; the hours run round the day; and the page keeps within what a page may weigh.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { gunzipSync } from 'node:zlib';
import { Hours, Moons, Programs, Weathers, kept, shaders, shortened, sources } from './clouds.mjs';
import { Clouds, Ladder } from './page/clouds.js';

const read = (f) => JSON.parse(readFileSync(join(kept, f), 'utf8')), told = read('shaders.json'), light = read('light.json');

test('the page\'s cloud shaders were turned from the game\'s as they are now', () => {
  assert.equal(told.from, sources(), 'a sky shader has changed: node tools/walk-page/clouds.mjs');
});

test('turned again they come out the same', { skip: !existsSync('/opt/vksdk') && 'no shader compiler here' }, async () => {
  const again = mkdtempSync(join(tmpdir(), 'clouds-again-'));
  try {
    await shaders(again);
    for (const [name] of Programs) assert.equal(readFileSync(join(again, `${name}.glsl`), 'utf8'), readFileSync(join(kept, `${name}.glsl`), 'utf8'), name);
  } finally {
    rmSync(again, { recursive: true });
  }
});

test('shortening keeps every number and name apart', () => {
  assert.equal(shortened('highp float _12 = 0.00999999977648258209228515625;\nhighp float _13 = _12 - -1.0;').replace(/\s/g, ''), 'highpfloatv0=0.00999999978;highpfloatv1=v0--1.0;');
});

const opened = (weather, moon) => {
  const file = { ...light.weathers[weather].moons[moon] };
  file.wide = file.moves.reduce((n, [, k]) => n + k, 0);
  const raw = gunzipSync(readFileSync(join(kept, file.file)));
  file.rows = new Float32Array(raw.buffer.slice(raw.byteOffset, raw.byteOffset + raw.length));
  return Object.assign(Object.create(Clouds.prototype), { light, file });
};

test('every hour of every weather has its light, and midnight joins on', () => {
  for (const weather of Object.keys(Weathers)) for (const moon of Object.keys(Moons)) {
    const c = opened(weather, moon);
    assert.equal(c.file.rows.length, Hours.length * c.file.wide);
    for (let h = 0; h < 24; h += 0.13) for (const [name, v] of Object.entries(c.at(h))) assert.ok(v.every(Number.isFinite), `${weather} ${moon} ${h} ${name}`);
    const [late, early] = [c.at(23.999)._SunDirection, c.at(0)._SunDirection];
    assert.ok(late.every((v, i) => Math.abs(v - early[i]) < 0.02), `${weather} ${moon}`);
  }
});

test('the ladder only ever gets lighter', () => {
  Ladder.slice(1).forEach((l, i) => assert.ok(l.shown * l.kept < Ladder[i].shown * Ladder[i].kept && l.most < Ladder[i].most));
});

test('no file is over what a page may hold', () => {
  for (const f of readdirSync(kept)) assert.ok(statSync(join(kept, f)).size < 940000, f);
});
