// Turns the worn gorge's shaders as the game has them (Land/Shaders: BrokenCliff with GorgeRock, GorgeWater, GorgeFalls, FallsMist, GorgeThings; the islands of pools' PoolRock and PoolWater) into the page's own language and writes page/gorgeshaders.js: the fragment's sums word for word, with the page's sun, sky, shadow and air handed in where Unity's stood; the corners' half is page/gorge.js's own. Run it after a change to one of those files; hlsl.test.mjs says when the two are not the same. Usage: node tools/walk-page/hlsl.mjs
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), folder = join(here, '../../unity/Assets/Boat/Scripts/Land/Shaders'), kept = join(here, 'page/gorgeshaders.js');
const read = (name) => readFileSync(join(folder, name), 'utf8');
const Words = [['float2', 'vec2'], ['float3', 'vec3'], ['float4', 'vec4'], ['half2', 'vec2'], ['half3', 'vec3'], ['half4', 'vec4'], ['half', 'float'], ['lerp', 'mix'], ['frac', 'fract'], ['ddx', 'dFdx'], ['ddy', 'dFdy'], ['static const', 'const'], ['nointerpolation ', '']];

function without(text, from) {
  const at = text.search(from);
  if (at < 0) return text;
  let k = text.indexOf('{', at), deep = 0;
  do {
    if (text[k] === '{') deep++;
    if (text[k] === '}') deep--;
    k++;
  } while (deep);
  if (text[k] === ';') k++;
  return text.slice(0, at) + text.slice(k);
}

export function glsl(hlsl) {
  let t = hlsl.replace(/\/\/[^\n]*/g, '').replace(/^\s*#(include|pragma)[^\n]*$/gm, '').replace(/\[(branch|unroll|loop|flatten)\]/g, '');
  t = t.replace(/\((int)\)\s*\(/g, 'int(').replace(/ : (SV_\w+|[A-Z]+\d*)(?=[;,)\s{])/g, '');
  for (const [a, b] of Words) t = t.replace(new RegExp(`(?<![\\w.])${a}${/\w$/.test(a) ? '(?!\\w)' : ''}`, 'g'), b);
  t = t.replace(/\bdot\((\w+), (\d*\.\d+)\)/g, 'dot($1, vec3($2))');
  t = t.replace(/\b(patch|input|output|sample|filter|active|common|partition|flat|smooth)\b/g, '$1_').replace(/vec3 (\w+) = (dot\([^;]*\));/g, 'vec3 $1 = vec3($2);');
  return t.split('\n').map((l) => l.trim()).filter(Boolean).join('\n');
}

const passOf = (file, n = 0) => read(file).split('HLSLPROGRAM')[n + 1].split('ENDHLSL')[0];

export function made() {
  let cliff = passOf('BrokenCliff.shader');
  cliff = without(without(cliff, /struct Attributes/), /Varyings Vert\(/);
  const shared = read('BrokenCliff.shader').split('HLSLINCLUDE')[1].split('ENDHLSL')[0], Consts = shared.match(/static const float [^;]*;/g).join('\n'), stone = shared.slice(shared.indexOf('BrokenStone StoneHere()'));
  const rock = `${read('BrokenRock.hlsl').replace(/#include "GorgeRock.hlsl"/, read('GorgeRock.hlsl').replace(/\$/g, '$$$$'))}\n${Consts}\n${stone}\n${cliff}`;
  const pooled = `${['BrokenRock', 'BrokenStone'].map((n) => read('BrokenRock.hlsl').match(new RegExp(`struct ${n}\\s*{[^}]*};`))[0]).join('\n')}\n${read('PoolRock.hlsl')}`, pools = `${pooled}\n${Consts}\n${stone}\n${cliff}`;
  const plain = (file, n) => without(without(passOf(file, n), /struct Attributes/), /Varyings Vert\(/);
  return { rock: glsl(rock), water: glsl(plain('GorgeWater.shader')), falls: glsl(plain('GorgeFalls.shader')), mist: glsl(plain('FallsMist.shader')), things: glsl(plain('GorgeThings.shader')), pools: glsl(pools), poolwater: glsl(`${pooled}\n${read('PoolWater.hlsl')}\n${plain('PoolWater.shader')}`) };
}

export const written = () => `// The worn gorge's shaders as the game has them, turned by tools/walk-page/hlsl.mjs and never changed here.\n${Object.entries(made()).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = written();
  writeFileSync(kept, text);
  console.log(`tools/walk-page/page/gorgeshaders.js: ${text.length} bytes`);
}
