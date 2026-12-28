// The peak bench still finds in the game's shaders what it turns over, counts and mixes, and its sums say what they should (brief 346).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import test from 'node:test';
import { passProgram } from '../sky-bench/lib.mjs';
import { blendOf, countedBefore, passCs, shader, turnedOver } from './before.mjs';
import { sightOf } from './climb.mjs';
import { told } from './count.mjs';
import { jobsOf, mixes } from './off.mjs';
import { apart } from './steady.mjs';

const shaders = join(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Sky/Shaders');

test('the depth is read in one place, and turned over there', () => {
  const text = readFileSync(join(shaders, 'CloudsBefore.hlsl'), 'utf8');
  assert.equal(text.split('SAMPLE_TEXTURE2D_LOD(_CameraDepthTexture').length, 2);
  assert.match(turnedOver(text), /1\.0 - uv\.y/);
});

test('the counters find the trace, and the blend is the pass\'s own', () => {
  assert.match(countedBefore(passProgram(readFileSync(shader, 'utf8'), 0).text), /BenchSteps, BenchLooks, BenchReads/);
  const blend = blendOf(readFileSync(passCs, 'utf8'));
  assert.ok(blend > 0 && blend < 1);
});

test('the mixes with no mountain leave its keyword out and keep the looks a build has', () => {
  const pass = '#pragma multi_compile_fragment _ SKY_FLUFF SKY_ALL SKY_MIXED\n#pragma multi_compile_fragment _ SKY_FLASH\n#pragma multi_compile_fragment _ SKY_MOUNTAIN\n';
  assert.deepEqual(mixes(pass), [[], ['SKY_FLASH'], ['SKY_ALL'], ['SKY_ALL', 'SKY_FLASH'], ['SKY_MIXED'], ['SKY_MIXED', 'SKY_FLASH']]);
  assert.equal(jobsOf('a', `HLSLPROGRAM\n${pass}ENDHLSL`).length, 6);
});

test('how far one sees is where a fiftieth is left', () => {
  const through = Math.exp(-3.912 / 2), all = new Array(8).fill([0, 0, 0, through]).flat(), met = new Array(8).fill([0.005, 0, 0.005, 0.003]).flat();
  assert.ok(Math.abs(sightOf(all, met) - 10) < 0.1);
  assert.equal(sightOf(new Array(8).fill([0, 0, 0, 1]).flat(), met), null);
});

test('the counts and the edges are told as they are', () => {
  assert.match(told([-1, -1, -1, -1, 0, 0, 40, 1, 10, 5, 200, 1, 10, 5, 200, 1]), /75% .* 50% march.*reads 200/);
  const same = new Array(64).fill([0.2, 0.2, 0.2, 0.5]).flat();
  assert.equal(apart(same, same, 8).all.mean, 0);
});
