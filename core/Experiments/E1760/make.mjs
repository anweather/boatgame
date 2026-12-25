// Makes the page of the bank and the spires (#1760): `node core/Experiments/E1760/make.mjs <told folder> <out folder>`. What `e1760 tell` wrote, packed; the page's own files; the game's own sea sums (SeaBlue.hlsl, SeaShallows.hlsl, the hash and noise of SeaWaves.hlsl) and broken rock (BrokenCliff.shader, BrokenRock.hlsl) turned into the page's language by the walk page's own turner, never changed; and the walk page's sky, air and shadows. Those come from the branch that has them (WALK, by default origin/feature/walk-page-third).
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
  const at = text.search(new RegExp(`^[ \\t]*(?:struct\\s+${n}\\b|(?:float[234]?|half[234]?|bool|void|Broken\\w+)\\s+${n}\\()`, 'm'));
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
const cliff = read('Land/Shaders/BrokenCliff.shader'), rock = read('Land/Shaders/BrokenRock.hlsl');
const broken = glsl(rock.replace(/^#(ifndef BOAT|define BOAT|endif\s*$)[^\n]*$/gm, '').replace(/#ifdef _ROCK_\w+\s*\n#include[^\n]*\n/g, '').replace(/BrokenRock BrokenRockAt\([\s\S]*$/, ''));
const shared = cliff.split('HLSLINCLUDE')[1].split('ENDHLSL')[0], pass = cliff.split('HLSLPROGRAM')[1].split('ENDHLSL')[0], seen = pass.slice(pass.indexOf('half4 Frag('));
const skin = glsl(`${shared.match(/static const float InsideDark[^;]*;/)[0]}\n${taken(shared, ['StoneHere'])}\nstruct Varyings { float4 positionCS; float3 positionWS, normalWS, local, kind; float open; };\n${seen}`);

mkdirSync(join(out, 'walk'), { recursive: true });
for (const f of ['gl.js', 'shaders.js', 'floorshaders.js']) writeFileSync(join(out, 'walk', f), kept(`page/${f}`));
writeFileSync(join(out, 'walk/seashaders.js'), `// The game's own shaders of its sea and of broken rock, turned by core/Experiments/E1760/make.mjs and never changed here.\n${Object.entries({ sea, broken, skin }).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`);
cpSync(join(here, 'page'), out, { recursive: true });
let bytes = 0;
for (const f of readdirSync(told)) {
  const packed = gzipSync(readFileSync(join(told, f)), { level: process.env.QUICK ? 1 : 9 });
  bytes += packed.length;
  writeFileSync(join(out, `${f}.gz`), packed);
}
console.log(`${out}: ${(bytes / 1e6).toFixed(1)} MB of sea bed and spires`);
