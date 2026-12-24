// Turns the game's own shaders into the page's language: the worn gorge's (Land/Shaders: BrokenCliff with GorgeRock, GorgeWater, GorgeFalls, FallsMist, GorgeThings) into page/gorgeshaders.js, home's waterfall (the same water under _HOME_FALL, FallRock) into page/homefallshaders.js, the leaves with a drawn edge (Look/Shaders/CutLeaf, Sway, World/Shaders/LeafLight) into page/leafshaders.js and what lies on the ground near the eye (Look/Shaders/Underfoot) into page/floorshaders.js: the fragment's sums word for word, with the page's sun, sky, shadow and air handed in where Unity's stood; the corners' half is page/gorge.js's own. Run it after a change to one of those files; hlsl.test.mjs says when the two are not the same. Usage: node tools/walk-page/hlsl.mjs
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), scripts = join(here, '../../unity/Assets/Boat/Scripts');
const read = (name) => readFileSync(join(scripts, name.includes('/') ? name : `Land/Shaders/${name}`), 'utf8');
const Words = [['float2', 'vec2'], ['float3', 'vec3'], ['float4', 'vec4'], ['half2', 'vec2'], ['half3', 'vec3'], ['half4', 'vec4'], ['half', 'float'], ['lerp', 'mix'], ['frac', 'fract'], ['ddx', 'dFdx'], ['ddy', 'dFdy'], ['static const', 'const'], ['rsqrt', 'inversesqrt'], ['atan2', 'atan'], ['nointerpolation ', '']];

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
  t = t.replace(/\b(patch|input|output|sample|filter|active|common|partition|flat|smooth)\b/g, '$1_').replace(/vec3 (\w+) = (dot\([^;]*\));/g, 'vec3 $1 = vec3($2);').replace(/(dot\(\w+, vec3\([^()]*\)\))\.xxx/g, 'vec3($1)').replace(/dot\((\w+), 0\.333\)/g, 'dot($1, vec3(0.333))');
  return t.split('\n').map((l) => l.trim()).filter(Boolean).join('\n');
}

const passOf = (file, n = 0) => read(file).split('HLSLPROGRAM')[n + 1].split('ENDHLSL')[0];

export function made() {
  let cliff = passOf('BrokenCliff.shader');
  cliff = without(without(cliff, /struct Attributes/), /Varyings Vert\(/);
  const shared = read('BrokenCliff.shader').split('HLSLINCLUDE')[1].split('ENDHLSL')[0], Consts = shared.match(/static const float InsideDark[^;]*;/)[0], stone = shared.slice(shared.indexOf('BrokenStone StoneHere()'));
  const rock = `${read('BrokenRock.hlsl').replace(/#include "RockMiddle.hlsl"/, read('RockMiddle.hlsl').replace('lerp(-1.0, 1.0, step(high, low))', 'step(high, low) * 2.0 - 1.0').replace(/\$/g, '$$$$')).replace(/\(RockMiddle\)0/g, 'RockMiddle(float3(0.0, 0.0, 0.0), 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)').replace('float3 frays = 0.0;', 'float3 frays = float3(0.0, 0.0, 0.0);').replace(/#include "GorgeRock.hlsl"/, read('GorgeRock.hlsl').replace(/\$/g, '$$$$'))}\n${Consts}\n${stone}\n${cliff}`;
  const plain = (file, n) => without(without(passOf(file, n), /struct Attributes/), /Varyings Vert\(/);
  return { rock: glsl(rock), water: glsl(plain('GorgeWater.shader')), falls: glsl(plain('GorgeFalls.shader')), mist: glsl(plain('FallsMist.shader')), things: glsl(plain('GorgeThings.shader')) };
}

const functions = (text, names) => names.map((n) => {
  const at = text.search(new RegExp(`^[ \\t]*(?:float4|float|half|bool|void|float2|half3|float3)\\s+${n}\\(`, 'm'));
  if (at < 0) throw new Error(`no ${n} in the shader any more`);
  return text.slice(at, text.length - without(text.slice(at), /^/).length);
}).join('\n');

export function madeAtHome() {
  const plain = (file) => without(without(passOf(file), /struct Attributes/), /Varyings Vert\(/), rock = read('FallRock.shader');
  return { water: glsl(plain('GorgeWater.shader')), falls: glsl(plain('GorgeFalls.shader')), mist: glsl(plain('FallsMist.shader')), rock: `${glsl(rock.match(/struct Varyings[^\n]*/)[0])}\n${glsl(passOf('FallRock.shader'))}` };
}

export function madeOfLeaves() {
  const cut = read('Look/Shaders/CutLeaf.shader'), shared = cut.split('HLSLINCLUDE')[1].split('ENDHLSL')[0], first = passOf('Look/Shaders/CutLeaf.shader'), shadow = passOf('Look/Shaders/CutLeaf.shader', 1), bare = (name) => read(name).replace(/^#(ifndef|define BOAT|endif)[^\n]*$/gm, '');
  const seen = without(without(without(first, /struct Varyings/), /Varyings Vert\(/), /half3 CutLamps\(/), steps = shared.match(/static const float CutSteps[^;]*;/)[0];
  return { sway: glsl(bare('Look/Shaders/Sway.hlsl')), light: glsl(bare('World/Shaders/LeafLight.hlsl')), edges: glsl(`${steps}\n${functions(shared, ['CutShivered', 'CutAlone', 'CutEdge', 'CutCover'])}`), tone: glsl(functions(shared, ['CutTone'])), seen: glsl(seen), gap: glsl(`${shadow.match(/static const float CutGaps[^;]*;/)[0]}\n${functions(shadow, ['CutGap'])}`) };
}

export function madeOfFloor() {
  const under = without(read('Look/Shaders/Underfoot.hlsl').replace(/^#(ifndef|define BOAT|endif)[^\n]*$/gm, ''), /float FloorCrown\(/);
  return { floor: glsl(`${functions(read('Paths/Shaders/TroddenGround.hlsl'), ['TroddenHash', 'TroddenNoise', 'TroddenTurned', 'TroddenSeen', 'TroddenPebbles'])}\n${under}`).replace('vec3 grain = 0.8 + 0.4 * s.grit.x;', 'vec3 grain = vec3(0.8 + 0.4 * s.grit.x);').replace(/for \(int k = 0; k < (\d); k\+\+\)\n\{/g, 'for (int turn_ = 0; turn_ < $1; turn_++)\n{\nfloat k = float(turn_);') };
}

const saidOf = { gorge: "The worn gorge's shaders", homefall: "The shaders of home's waterfall", leaf: 'The shaders of the leaves with a drawn edge', floor: 'What lies on the ground near the eye' }, makers = { gorge: made, homefall: madeAtHome, leaf: madeOfLeaves, floor: madeOfFloor };
export const written = (which = 'gorge') => `// ${saidOf[which]} as the game has them, turned by tools/walk-page/hlsl.mjs and never changed here.\n${Object.entries(makers[which]()).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  for (const which of Object.keys(makers)) {
    const text = written(which);
    writeFileSync(join(here, `page/${which}shaders.js`), text);
    console.log(`tools/walk-page/page/${which}shaders.js: ${text.length} bytes`);
  }
