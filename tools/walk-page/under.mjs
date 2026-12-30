// Writes the two files the page's water from below is made of, from the game as it stands: page/undershaders.js (Sea/Shaders: UnderClear, UnderSurface, UnderLine's drops and SmallWaves' sums, turned by hlsl.mjs) and page/underrules.js (swimming and breath, the waterline, the surge, the reef's shapes and the schools of fish, turned from C# by tools/walk-code). Run it after a change to one of those files; under.test.mjs says when they are not the same. Usage: node tools/walk-page/under.mjs [--shaders]
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, turner } from '../walk-code/make.mjs';
import { glsl } from './hlsl.mjs';

const here = dirname(fileURLToPath(import.meta.url)), sea = join(root, 'unity/Assets/Boat/Scripts/Sea/Shaders'), read = (n) => readFileSync(join(sea, n), 'utf8').replace(/\r/g, '');
export const files = { shaders: join(here, 'page/undershaders.js'), rules: join(here, 'page/underrules.js') };
export const Asked = ['ReefShape', 'Schooling', 'Shoal:Middle,Round,Lurk,Striking,PackMiddle', 'FishKind', 'SailorSums:SwimDown,UnderAtMost,Breathed,Stroked,Floated', 'SailorDeeds:DivedBack,SwimmingY,RoofPush', 'UnderwaterClear:Round,Seen,Bed,Larger,SunThrough,Lens,Edge,BendWider,FarFrom', 'UnderSurge:Pick,Carries,Kept', 'WaterlinePlan', 'WhaleRound', 'UnityEngine.Vector2:x,new2', 'UnityEngine.Vector3:x,new3', 'UnityEngine.Vector4:x,new4', 'UnityEngine.Color:r,new4'];

const Swaps = [
  [/^(vec4|float) (_Under\w+);$/gm, 'uniform $1 $2;'],
  [/\bvec([234]) (\w+) = 0\.0;/g, 'vec$1 $2 = vec$1(0.0);'],
  [/-mul\(\(vec3x3\)UNITY_MATRIX_V, (\w+)\)\.z|-mul\(\(float3x3\)UNITY_MATRIX_V, (\w+)\)\.z/g, (_, a, b) => `dot(${a ?? b}, _Ahead)`],
  [/7919u \* \(uint\)_Seed/g, '7919u * uint(_Seed)'],
  [/\(Hash\(h\) \+ 1\.0\)/g, '(float(Hash(h)) + 1.0)'],
  [/Hash\(h \^ 0x9e3779b9u\) \/ /g, 'float(Hash(h ^ 0x9e3779b9u)) / '],
  [/int2 n = id\.xy;/g, 'ivec2 n = ivec2(id.xy);'],
  [/int2 s = n - \(n >= N \/ 2 \? N : 0\);/g, 'ivec2 s = n - ivec2(greaterThanEqual(n, ivec2(128))) * 256;'],
  [/TWO_PI \* s \//g, 'TWO_PI * vec2(s) /'],
  [/_Out\[id\] = 0\.0;/g, 'out_ = vec4(0.0);'],
  [/_Out\[id\] =|_Final\[id\.xy\] =/g, 'out_ ='],
  [/_Vertical \?/g, '_Vertical != 0 ?'],
  [/if \(_First\)/g, 'if (_First != 0)'],
  [/TWO_PI \* \(top \? j : j - span\) \/ block/g, 'TWO_PI * (top ? float(j) : float(j) - float(span)) / float(block)'],
  [/_In\[_Vertical != 0 \? uint3\(id\.x, (\w+), id\.z\) : uint3\(\w+, id\.y, id\.z\)\]/g, 'texelFetch(_In, _Vertical != 0 ? ivec2(id.x, $1) : ivec2($1, id.y), 0)'],
  [/_In\[uint3\(id\.xy, _Cascade\)\]/g, 'texelFetch(_In, ivec2(id.xy), 0)'],
  [/\buint2\b/g, 'uvec2'], [/\buint3\b/g, 'uvec3'],
];
const spread = (t) => Swaps.reduce((s, [from, to]) => s.replace(from, to), t);

const Shared = /^(?:float|vec[234]) (?:lerp|step_|dot_)\([^{]*\) \{ return [^{}]*; \}$/;
const beside = (own, had) => { const there = new Set(had.split('\n')); return own.split('\n').filter((l) => !Shared.test(l) || !there.has(l)).join('\n'); };

const bare = (text) => text.replace(/#ifndef \w+\n#define \w+\n/, '').replace(/#endif\s*$/, '');

function functions(text, names) {
  return names.map((n) => {
    const at = text.search(new RegExp(`^(?:float\\d?|uint|half\\d) ${n}\\(`, 'm'));
    if (at < 0) throw new Error(`no ${n}`);
    let k = text.indexOf('{', at), deep = 0;
    do deep += text[k] === '{' ? 1 : text[k] === '}' ? -1 : 0; while (k++ < text.length && deep);
    return text.slice(at, k);
  }).join('\n');
}

export function shaders() {
  const small = read('SmallWaves.compute'), line = read('UnderLine.hlsl');
  const inside = (name) => {
    const from = small.indexOf(`void ${name}(`), open = small.indexOf('{', from);
    let k = open, deep = 0;
    do deep += small[k] === '{' ? 1 : small[k] === '}' ? -1 : 0; while (k++ < small.length && deep);
    return small.slice(open + 1, k - 1);
  };
  const clear = spread(glsl(bare(read('UnderClear.hlsl'))));
  return {
    clear,
    surface: beside(spread(glsl(bare(read('UnderSurface.hlsl')))), clear),
    drops: beside(spread(glsl(functions(line, ['UnderDropHash', 'UnderDrop']))), clear),
    spectrum: spread(glsl(`${functions(small, ['Hash', 'Gauss', 'Height'])}`)),
    spectrumOf: spread(glsl(inside('Spectrum'))),
    stepOf: spread(glsl(inside('Step'))),
    assembleOf: spread(glsl(inside('Assemble'))),
  };
}

export const shadersWritten = () => `// The game's sums for the water from below as they stand in its shaders, turned by tools/walk-page/under.mjs and never changed here.\n${Object.entries(shaders()).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`;

export function rulesWritten() {
  const folder = mkdtempSync(join(tmpdir(), 'under-')), to = join(folder, 'rules.js'), said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = readFileSync(to, 'utf8').split('\n').map((l) => l.trim()).filter(Boolean).join('\n');
  rmSync(folder, { recursive: true });
  return `// The rules of the game for whoever is under the water, made from the game's C# by tools/walk-page/under.mjs and never changed here.\n${text}\n`;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  writeFileSync(files.shaders, shadersWritten());
  if (!process.argv.includes('--shaders')) writeFileSync(files.rules, rulesWritten());
  console.log(Object.values(files).map((f) => `${f.slice(root.length + 1)}: ${readFileSync(f).length} bytes`).join('\n'));
}
