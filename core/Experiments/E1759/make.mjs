// Makes the page of the one good rock (#1759): `node core/Experiments/E1759/make.mjs <told folder> <out folder>`. The island, the rocks and their places as `e1759 tell` wrote them, packed; the page's own files; the game's own shaders of today's rocks and ground (Land.shader, GroundLayers.hlsl) and of broken rock (BrokenCliff.shader, BrokenRock.hlsl) turned into the page's language by the walk page's own turner; and the walk page's sky, air and shadows. Those come from the branch that has them (WALK, by default origin/feature/walk-page-third).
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
  const at = text.search(new RegExp(`^[ \\t]*(?:struct\\s+${n}\\b|(?:float[234]?|half[234]?|bool|void|\\w*Layer|Broken\\w+)\\s+${n}\\()`, 'm'));
  if (at < 0) throw new Error(`no ${n} in the shader any more`);
  return block(text, at);
}).join('\n');

const land = read('Land/Shaders/Land.shader'), layers = read('Look/Shaders/GroundLayers.hlsl'), cliff = read('Land/Shaders/BrokenCliff.shader'), rock = read('Land/Shaders/BrokenRock.hlsl');
const colours = Object.fromEntries([...land.matchAll(/_(Sand|Grass|Lush|Dry|Earth|Rock|Lichen|LichenPale|LichenBright|Worn) \("[^"]*", Color\) = \(([^)]*)\)/g)].map(([, n, v]) => [n, v.split(',').slice(0, 3).map((c) => +c).map((c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4).toFixed(4))]));
const said = `${Object.entries(colours).map(([n, v]) => `const vec4 _${n} = vec4(${v.join(', ')}, 1.0);`).join('\n')}\n`;
const ground = glsl(taken(layers, ['GroundHash', 'GroundNoise', 'GroundRough', 'GroundGreen', 'GroundBare', 'GroundLayer', 'GroundTurf']).replace('struct GroundLayer\n', 'struct GroundLayer\n'));
const layersAt = glsl(taken(layers, ['GroundLayersAt']).replace('GroundLayerMap(local, mapRect)', 'float4(0.0, 0.0, 0.5, 0.0)').replace('float4 mapRect, ', ''));
const today = glsl(taken(land, ['Hash', 'Noise', 'SandGrain', 'CliffGrain', 'Rosettes', 'StoneNoise', 'StoneWorn', 'StoneFoot', 'Lichened'])).replace('Hash(floor(around * 19.0))', 'Hash(vec2(floor(around * 19.0)))');
const broken = glsl(rock.replace(/^#(ifndef BOAT|define BOAT|endif\s*$)[^\n]*$/gm, (l) => (l.startsWith('#endif') ? '' : '')).replace(/#ifdef _ROCK_\w+\s*\n#include[^\n]*\n/g, '').replace(/BrokenRock BrokenRockAt\([\s\S]*$/, ''));
const shared = cliff.split('HLSLINCLUDE')[1].split('ENDHLSL')[0], pass = cliff.split('HLSLPROGRAM')[1].split('ENDHLSL')[0], seen = pass.slice(pass.indexOf('half4 Frag('));
const skin = glsl(`${shared.match(/static const float InsideDark[^;]*;/)[0]}\n${taken(shared, ['StoneHere'])}\nstruct Varyings { float4 positionCS; float3 positionWS, normalWS, local, kind; float open; };\n${seen}`);

mkdirSync(join(out, 'walk'), { recursive: true });
for (const f of ['gl.js', 'shaders.js', 'floorshaders.js']) writeFileSync(join(out, 'walk', f), kept(`page/${f}`));
writeFileSync(join(out, 'walk/rockshaders.js'), `// The game's own shaders of its ground, today's rocks and broken rock, turned by core/Experiments/E1759/make.mjs and never changed here.\n${Object.entries({ colours: said, ground, layersAt, today, broken, skin }).map(([k, v]) => `export const ${k} = ${JSON.stringify(v)};\n`).join('')}`);
cpSync(join(here, 'page'), out, { recursive: true });
let bytes = 0;
for (const f of readdirSync(told)) {
  const packed = gzipSync(readFileSync(join(told, f)), { level: 9 });
  bytes += packed.length;
  writeFileSync(join(out, `${f}.gz`), packed);
}
console.log(`${out}: ${(bytes / 1e6).toFixed(1)} MB of island and rocks`);
