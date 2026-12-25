// Makes the page of the ice cave (#1761): `node core/Experiments/E1761/make.mjs <told folder> <out folder>`. What `e1761 tell` wrote, packed; the page's own files; the game's own sea sums and its own ice (IceWall.hlsl, IceFace.hlsl, IceDrift.shader) turned into the page's language by the walk page's turner, never changed; and the walk page's sky, air and shadows, from the branch that has them (WALK, by default origin/feature/walk-page-third).
import { execFileSync } from 'node:child_process';
import { cpSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { gzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), walk = process.env.WALK ?? 'origin/feature/walk-page-third';
const [told, out] = process.argv.slice(2);
const kept = (path) => execFileSync('git', ['-C', root, 'show', `${walk}:tools/walk-page/${path}`], { maxBuffer: 1e9 }).toString();
const turner = join(mkdtempSync(join(tmpdir(), 'turner-')), 'hlsl.mjs');
writeFileSync(turner, kept('hlsl.mjs'));
const { glsl } = await import(pathToFileURL(turner));
const read = (name) => readFileSync(join(root, 'unity/Assets/Boat/Scripts', name), 'utf8');

function block(text, at) {
  let k = text.indexOf('{', at), deep = 0;
  do {
    if (text[k] === '{') deep++;
    if (text[k] === '}') deep--;
    k++;
  } while (deep);
  return text.slice(at, text[k] === ';' ? k + 1 : k);
}
const taken = (text, names) => names.map((n) => {
  const at = text.search(new RegExp(`^[ \\t]*(?:struct\\s+${n}\\b|(?:float[234]?|half[234]?|bool|void|Ice\\w+)\\s+${n}\\()`, 'm'));
  if (at < 0) throw new Error(`no ${n} in the shader any more`);
  return block(text, at);
}).join('\n');
const constants = (text) => [...text.matchAll(/^static (?:const )?(?:half|float)[234]? [^;]*;/gm)].map((m) => m[0].replace(/^static (?!const)/, '')).join('\n');

const blue = read('Sea/Shaders/SeaBlue.hlsl'), shallows = read('Sea/Shaders/SeaShallows.hlsl'), waves = read('Sea/Shaders/SeaWaves.hlsl');
const sea = glsl([
  constants(blue),
  taken(blue, ['BlueShutUnder', 'BlueSunUp', 'BlueInto', 'BlueSeen', 'BlueDim', 'BlueWater', 'BlueMirror', 'BlueMirrored', 'BlueUnderDark', 'BlueSunward', 'BlueSky', 'BlueCrest', 'BlueFacets', 'BlueMoonPath', 'BlueGlint']),
  taken(waves, ['WashHash', 'WashNoise']),
  constants(shallows),
  taken(shallows, ['ShallowSeen', 'LaceHoles', 'LaceThick']),
].join('\n')).replace(/\blevel\.xxx/g, 'vec3(level)');
const without = (text, names) => names.reduce((t, n) => t.replace(taken(t, [n]), ''), text), bare = (text) => text.replace(/^#(ifndef BOAT|define BOAT|include|endif\s*$)[^\n]*$/gm, '');
const wall = without(bare(read('Ice/Shaders/IceWall.hlsl')), ['IceBitten', 'ClipBehindTheSea', 'IceNoiseMoving', 'IceBob']).replace(/^float4? _IceBite[^\n]*$/gm, '');
const mirror = /#ifdef ICE_MIRROR[\s\S]*?#endif/g, face = without(bare(read('Ice/Shaders/IceFace.hlsl').replace(mirror, '')), ['IceWarp', 'IceLump', 'IceLumps']).replace('#endif', '').replace('IceBlock blocks = (IceBlock)0;', 'IceBlock blocks = IceBlock(0.0, float2(0.0, 0.0), 0.0, 0.0, 0.0, 0.0);').replace(/float2 (\w+) = 0\.0;/g, 'float2 $1 = float2(0.0, 0.0);').replace(/float2x2/g, 'mat2').replace(/for \(int i = 0; i < 6; i\+\+\)\s*\{/, 'for (int turn_ = 0; turn_ < 6; turn_++)\n{\nfloat i = float(turn_);');
const ice = glsl(`${wall}\n${face}`), adrift = glsl(taken(read('Ice/Shaders/IceDrift.shader'), ['Snowed', 'DriftColour', 'Frag']));

mkdirSync(join(out, 'walk'), { recursive: true });
for (const f of ['gl.js', 'shaders.js', 'floorshaders.js']) writeFileSync(join(out, 'walk', f), kept(`page/${f}`));
writeFileSync(join(out, 'walk/seashaders.js'), `// The game's own shaders of its sea and its ice, turned by core/Experiments/E1761/make.mjs and never changed here.\n${Object.entries({ sea, ice, adrift }).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`);
cpSync(join(here, 'page'), out, { recursive: true });
let bytes = 0;
for (const f of readdirSync(told)) {
  const packed = gzipSync(readFileSync(join(told, f)), { level: process.env.QUICK ? 1 : 9 });
  bytes += packed.length;
  writeFileSync(join(out, `${f}.gz`), packed);
}
console.log(`${out}: ${(bytes / 1e6).toFixed(1)} MB of ice and water`);
