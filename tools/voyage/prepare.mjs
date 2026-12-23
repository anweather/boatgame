// Makes a checkout's kit bench ready for the voyage (its bench.mjs hands the scene to record.mjs instead of drawing it, its water runs and its smoke rises by a clock): run once on a worktree that is not to be committed. Usage: node tools/voyage/prepare.mjs <worktree> ...
import { copyFileSync, existsSync, readFileSync, writeFileSync } from 'node:fs';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));

export function laid(text, changes, name) {
  if (/VOYAGE|globalThis\.voyage|storm\.hlsl|moving\.hlsl|"burst"/.test(text)) return text;
  for (const [from, to, must = true] of changes) {
    if (!text.includes(from)) {
      if (must) throw new Error(`${name}: not found: ${from}`);
      continue;
    }
    text = text.replaceAll(from, to);
  }
  return text;
}

const skyFile = 'include/Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl';
const bench = [['  seq.run(t);\n', '  if (globalThis.voyage) globalThis.voyage({ seq, kit, o, steady, scene, skins, firstAt, fov, width, height, folder });\n  seq.run(t);\n'], ['f < o.film[0]', 'f < (globalThis.voyage ? 1 : o.film[0])', false]];
const water = [
  ['TEXTURE2D(_BenchMirror);', '#include "moving.hlsl"\nTEXTURE2D(_BenchMirror);'],
  ['    float away = length(to), deep = input.uv.x;\n', '    float away = length(to), deep = input.uv.x;\n    if (_BenchClock.y > 0.0)\n    {\n        float2 runs = VoyageWaves(input.positionWS.xz, away);\n        normal = normalize(float3(normal.x * _BenchClock.z - runs.x, normal.y, normal.z * _BenchClock.z - runs.y));\n    }\n'],
  ['float2(sin(input.positionWS.x * 2.1 + input.positionWS.z * 0.9), sin(input.positionWS.z * 2.7 - input.positionWS.x * 0.8))', 'float2(sin(input.positionWS.x * 2.1 + input.positionWS.z * 0.9 + _BenchClock.x * 1.3), sin(input.positionWS.z * 2.7 - input.positionWS.x * 0.8 - _BenchClock.x * 1.7)) * 1.6', false],
  ['float3(0.0, -h * 2.0, base.x * 0.37)', 'float3(-_BenchClock.x * 0.1, -h * 2.0 - _BenchClock.x * 0.24, base.x * 0.37)', false],
  ['sin(up * 0.9 + k * 2.1), cos(up * 0.7 + k)', 'sin(up * 0.9 + k * 2.1 - _BenchClock.x * 1.1), cos(up * 0.7 + k - _BenchClock.x * 0.9)', false],
  ['/ (0.35 + round * 0.55);\n', '/ (0.35 + round * 0.55) - float3(_BenchWind.x, 1.0, _BenchWind.y) * _BenchClock.x * 0.7;\n', false],
];

const raft = [['    const steady = {\n', "    const steady = {\n      _BenchClock: [view.clock ?? 0, 1, 0, 0], _VoyageWall: [...(view.wall ?? [0, 0, 0]), view.clock ?? 0], _VoyageFlash: view.flash ?? [0, 0, 0, 0], /* VOYAGE */\n"]];
const raftSea = [
  ['float4 _BenchSea;', 'float4 _BenchSea;\n#include "moving.hlsl"'],
  ['BenchNoise(p + e.xy) - here', 'BenchNoise(p + e.xy) - here', false],
  ['float2 p = at * size + k * 13.7, e', 'float2 p = at * size + k * 13.7 + _BenchClock.x * 0.9 * sqrt(size) * float2(cos(k * 2.3), sin(k * 2.3)), e'],
  ['float age = BenchHash(cell + 0.7);', 'float age = frac(BenchHash(cell + 0.7) + _BenchClock.x * 1.6);'],
];
const raftSky = [
  ['half3 BenchSkyStarred(', '#include "storm.hlsl"\n\nhalf3 BenchSkyStarred('],
  ['        sky = lerp(sky, cloud, cover * 0.9);\n    }\n    return sky;', '        sky = lerp(sky, cloud, cover * 0.9);\n    }\n    return VoyageStorm(sky, way);'],
];
const raftScene = [
  ['0.003f + 0.014f * Mathf.Pow(U(i, 31), 4f)', '0.0022f + 0.0055f * Mathf.Pow(U(i, 31), 3f)'],
  ['for (int k = 0; k < 4; k++)\n            {\n                var a', 'for (int k = 0; k < ((p - eye).magnitude < 0.8f ? 0 : 4); k++)\n            {\n                var a'],
  ['(8.9f, 40f, 0.2f)', '(0f, 40f, 0.2f)'],
  ['(U(i, 22) - 0.45f) * far * 1.6f', '(Mathf.Repeat(U(i, 22) - F("clock", 0f) * 8.5f / (far * 1.6f), 1f) - 0.45f) * far * 1.6f'],
  ['(U(i, 32) - 0.5f) * 2.9f, t * 1.15f, -(0.1f + 1.6f * t) * U(i, 33)', '(U(i, 32) - 0.5f) * 2.9f * (0.7f + 0.4f * F("burst", 1f)), t * 1.15f * F("burst", 1f) - F("fallen", 0f) * (0.4f + 0.8f * U(i, 35)), -(0.1f + 1.6f * t) * F("burst", 1f) * U(i, 33)'],
];

const door = [
  ['float4 _LandFire;', 'float4 _LandFire;\nfloat _LandClock; // VOYAGE'],
  ['0.35 * Noise3(local * 5.0)', '0.35 * Noise3(local * 5.0 - float3(0.0, _LandClock * 9.0, 0.0))'],
  ['Noise3(local / float3(4.0, 7.0, 4.0)) + 0.35 * Noise3(local / 1.7)', 'Noise3((local - float3(0.0, _LandClock * 1.6, 0.0)) / float3(4.0, 7.0, 4.0)) + 0.35 * Noise3((local - float3(0.0, _LandClock * 2.2, 0.0)) / 1.7)'],
];

const doorBench = [['n < sea.foam.steps; n++', 'n < Number(process.env.VOYAGE_FOAM ?? sea.foam.steps); n++']];
const gaze = [
  ['const int across = 150, up = 34;', 'const int across = 600, up = 136;'],
  ['return Mathf.Abs(x) < 0.75f && Mathf.Abs(y) < 0.46f ?', 'return Mathf.Abs(x) < 0.85f * Mathf.Sqrt(Mathf.Max(0f, 1f - y * y / 0.2f)) ?'],
  ['float x = p.x - looks * wide * 0.5f, y', 'float x = CapLanding.At(lid, CapLanding.LengthOf(lid) * (i / (float)across), out _).x - mid.x + 0.12f * wide /* VOYAGE: the gaze held */, y'],
  ['y * 6.6f * EyeTall(open)).magnitude', 'y * 6.6f * EyeTall(0.85f)).magnitude'],
];

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
for (const tree of process.argv.slice(2)) {
  const kit = join(resolve(tree), 'tools/kit-bench'), island = join(resolve(tree), 'tools/sea-bench/land.hlsl');
  if (existsSync(island)) {
    writeFileSync(island, laid(readFileSync(island, 'utf8'), door, island));
    const sea = join(resolve(tree), 'tools/sea-bench/bench.mjs');
    writeFileSync(sea, laid(readFileSync(sea, 'utf8'), doorBench, sea));
    console.log(`voyage: ${island} is ready`);
    continue;
  }
  const eye = join(resolve(tree), 'unity/Assets/Boat/Scripts/IslandMaker/City/GiantLandingWorks.cs');
  if (basename(resolve(tree)) === 'giant') writeFileSync(eye, laid(readFileSync(eye, 'utf8'), gaze, eye));
  for (const [file, changes] of [['bench.mjs', bench], ['water.hlsl', water], ['raft.mjs', raft], ['sea.hlsl', raftSea], [skyFile, raftSky], ['Meshes/RaftScene.cs', raftScene]]) {
    const path = join(kit, file);
    if (!existsSync(path) || (!['bench.mjs', 'water.hlsl'].includes(file) && existsSync(join(kit, 'scenes.mjs')))) continue;
    writeFileSync(path, laid(readFileSync(path, 'utf8'), changes, path));
  }
  copyFileSync(join(here, 'moving.hlsl'), join(kit, 'moving.hlsl'));
  copyFileSync(join(here, 'storm.hlsl'), join(kit, dirname(skyFile), 'storm.hlsl'));
  console.log(`voyage: ${kit} is ready`);
}
