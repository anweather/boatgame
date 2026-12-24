// Writes how the people of the reef are painted (tools/reef-people/page: skin.js, a family's pattern and what a feeling runs over it, and reef.js, their eyes, fins, cloths and mantles) in the game's shading words, as City/Game/Shaders/DeepSkin.hlsl: the page's text is the only one, this turns it. Run it after changing one; its test says when they are not the same. Usage: node tools/deep-page/skin.mjs, after make.mjs (whose out/ holds what the page's text includes).
import { writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), File = join(here, '../../unity/Assets/Boat/Scripts/City/Game/Shaders/DeepSkin.hlsl');
const Words = [[/\bvec([234])\b/g, 'float$1'], [/#ifdef BEATS/g, '#ifdef _DEEP_BEATS'], [/\bmix\(/g, 'lerp('], [/\bfract\(/g, 'frac('], [/\batan\(/g, 'atan2('], [/\binversesqrt\(/g, 'rsqrt('], [/\bline\(/g, 'lineOf('], [/\bskinned\(/g, 'DeepSkinned('], [/\bnoise3\(/g, 'DeepSkinNoise('], [/\bhash3\(/g, 'DeepSkinHash('], [/\bcells\(/g, 'DeepSkinCells(']];

const turned = (text) => Words.reduce((t, [from, to]) => t.replace(from, to), text).replace(/\bfloat[234]\((-?[\d.]+)\)/g, '$1');
const own = (text) => text.replace(/^uniform /gm, 'static ').replace(/^const /gm, 'static const ');

function wrapped(line) {
  if (line.length <= 180) return line;
  const at = line.lastIndexOf(', ', 176), deep = line.match(/^ */)[0];
  return at < 60 ? line : `${line.slice(0, at + 1)}\n${wrapped(`${deep}    ${line.slice(at + 2)}`)}`;
}

function opened(text) {
  let deep = 0;
  return text.split('\n').map((l) => l.trim()).filter(Boolean).map((l) => {
    const shuts = l.startsWith('}') ? 1 : 0, said = '    '.repeat(Math.max(0, deep - shuts)) + l;
    deep += (l.match(/{/g) ?? []).length - (l.match(/}/g) ?? []).length;
    return wrapped(said);
  }).join('\n');
}

export function told({ noise, skinned }, Frag) {
  const frag = Frag(''), main = frag.slice(frag.indexOf('void main() {') + 13, frag.lastIndexOf('colour = seenAs'));
  const skin = own(turned(skinned)).replace('float f = max(fwidth(v), 0.045);', 'float f = max(skinWide, 0.045);').replace('if (kind == 0) {', '[branch] if (kind == 0) {').replace(/else if \(kind/g, 'else [branch] if (kind');
  const paint = turned(main).replace(/^\s*vec3 n = .*$/m, '').replace('dot(n, eyeAt - at)', 'dot(n, _WorldSpaceCameraPos - at)').replace(/eyeAt - at/g, '_WorldSpaceCameraPos - at').replace('float3 n = held(normal), c = 0.5', 'float3 n = held(normal), c = 0.5').replace('if (part == 0) {', '[branch] if (part == 0) {');
  return `// How the people of the city under the sea are painted, written by tools/deep-page/skin.mjs from the page's own words (tools/reef-people/page/skin.js and reef.js); change them there.
#ifndef BOAT_DEEP_SKIN
#define BOAT_DEEP_SKIN

static float skinWide;
static float3 hues[8];
static float3 eyeRest, irisHue;
static float2 gaze;
static float lid, dusk;

${opened(turned(noise))}

${opened(skin)}

float3 held(float3 v)
{
    return v * rsqrt(max(dot(v, v), 1e-20));
}

float3 DeepPainted(int part, int hue, float3 at, float3 normal, float3 rest, float3 restNormal, float3 ray, float3 painted, float2 uv, out float3 n, out float shine, out float sheen)
{
${opened(paint.replace(/float3 n = held\(normal\), c = 0\.5;/, 'float3 c = 0.5;\nn = held(normal);').replace('float shine = 0.0, sheen = 0.0;', 'shine = 0.0;\nsheen = 0.0;')).replace(/^/gm, '    ')}
    return c;
}

#endif
`;
}

export async function fresh() {
  const from = (f) => import(pathToFileURL(join(here, 'out', f)).href);
  return told(await from('skin.js'), (await from('reef.js')).Frag);
}

export { File };
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) writeFileSync(File, await fresh());
