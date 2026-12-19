// The far field's rules (D20, F02, F05, F06): no far or sky shader (tools/work/layers.txt) reads the screen's colour or depth, and the sea's screen reads are listed by function; the world's drop at a distance (the bend) worked out once, Air.hlsl's WorldDrop, every shader asking it (WorldBent, EarthBent) and no other shader touching WorldBend(), and in C# the drop written only in the world's shapes; the scene's fog colour, unity_FogColor (the far haze's mean, FarHaze.Mean), is read only in Air.hlsl, every other shader asking Air.hlsl (FarHaze for a bearing, Aired and AiredBy for its mean); a shader still reading it waits for the task named here and is a warning until then.
const blank = (text) => text.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');

export const fogColour = /\bunity_FogColor\b/;
const declared = /^\s*(?:float|half)4\s+unity_FogColor\s*;/;

export const waiting = new Map();

export function farFindings(files, wait = waiting) {
  const errors = [], warnings = [];
  let reads = 0;
  for (const [path, text] of files) {
    if (!/\.(shader|hlsl|compute)$/.test(path) || path.endsWith('/Air.hlsl')) continue;
    blank(text).split('\n').forEach((l, i) => {
      if (!fogColour.test(l) || declared.test(l)) return;
      reads++;
      const said = `${path}:${i + 1}: the fog colour read outside Air.hlsl: ${l.trim().slice(0, 90)} (D20: ask FarHaze or Aired)`;
      if (wait.has(path)) warnings.push(`${said}, until ${wait.get(path)}`);
      else errors.push(said);
    });
  }
  return { errors, warnings, reads };
}

export const bendSum = /0\.5\s*\*\s*WorldBend\(\)|WorldBend\(\)\s*\*\s*0\.5/g;
export const dropSumCs = /\w+\s*\*\s*\w+\s*\/\s*\(\s*2f\s*\*\s*radius\s*\)/;

export function bendFindings(files) {
  const errors = [];
  let sums = 0;
  for (const [path, text] of files) {
    const shader = /\.(shader|hlsl|compute)$/.test(path);
    blank(text).split('\n').forEach((l, i) => {
      if (shader) {
        sums += (l.match(bendSum) ?? []).length;
        if (!path.endsWith('/Air.hlsl') && /\bWorldBend\(\)/.test(l)) errors.push(`${path}:${i + 1}: the world's bend asked outside Air.hlsl: ${l.trim().slice(0, 90)} (F05: ask WorldDrop or WorldBent)`);
      } else if (path.endsWith('.cs') && !/\/(SphereWorld|FlatWorld)\.cs$/.test(path) && dropSumCs.test(l)) {
        errors.push(`${path}:${i + 1}: the world's drop outside its shape: ${l.trim().slice(0, 90)} (F05: ask IWorldShape.Drop)`);
      }
    });
  }
  if (sums !== 1) errors.push(`the world's drop, d * d * 0.5 * WorldBend(), is written ${sums} times in the shaders: once, in Air.hlsl's WorldDrop (F05)`);
  return { errors, sums };
}

export const screenRead = /\b(_CameraOpaqueTexture|_CameraDepthTexture|SampleSceneColor|SampleSceneDepth|LoadSceneDepth)\b/;

export const MostFarPixelReads = 0;
export const nearWater = /\/SeaNear\.hlsl$/;
const seaOwn = /\/Sea(\w*)\.(shader|hlsl)$/;

export function screenFindings(files, layerOf, most = MostFarPixelReads) {
  const errors = [], warnings = [], sea = [], farPixels = [];
  for (const [path, text] of files) {
    if (!/\.(shader|hlsl|compute)$/.test(path)) continue;
    const layers = layerOf(path) ?? [];
    const farOnly = layers.length > 0 && layers.every((l) => l === 'far' || l === 'sky');
    const onFarPixels = !farOnly && layers.includes('far');
    let fn = '';
    blank(text).split('\n').forEach((l, i) => {
      const head = l.match(/^\s*(?:half[234]?|float[234]?|bool|void|int)\s+(\w+)\s*\(/);
      if (head) fn = head[1];
      if (!screenRead.test(l) || /^\s*#include/.test(l)) return;
      if (farOnly) errors.push(`${path}:${i + 1}: the screen read in far or sky code: ${l.trim().slice(0, 90)} (D20: the far field is drawn from the world)`);
      else {
        if (onFarPixels) farPixels.push(`${path}:${i + 1} ${fn}`);
        if (nearWater.test(path)) sea.push(`${i + 1} ${fn}`);
        else if (seaOwn.test(path)) errors.push(`${path}:${i + 1}: the screen read in the sea outside its near water's include: ${l.trim().slice(0, 90)} (F07: only SeaNear.hlsl reads the screen)`);
      }
    });
  }
  if (farPixels.length > most) errors.push(`the screen read on far pixels: ${farPixels.length} lines, at most ${most} (T62, F07: a shader both near and far runs every line on far pixels too; the sea's screen reads are in its near water's include, SeaNear.hlsl, run only nearer than its reach): ${farPixels.join(', ')}`);
  else if (farPixels.length < most) warnings.push(`the screen read on far pixels: ${farPixels.length} lines, fewer than the ${most} kept: lower MostFarPixelReads in tools/work/rules/far.mjs to ${farPixels.length}`);
  return { errors, warnings, sea, farPixels };
}

export const shaderSums = ['unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', 'unity/Assets/Boat/Scripts/Sky/Shaders/SkyCommon.hlsl', 'unity/Assets/Boat/Scripts/Sky/Shaders/SkyOver.hlsl', 'unity/Assets/Boat/Scripts/Sky/Shaders/CloudPass.shader'];
export const farHazeFile = 'unity/Assets/Boat/Scripts/Air/FarHaze.cs';
const literal = /(?<![\w.])(\d+\.\d+(?:[eE][-+]?\d+)?|\d+[eE][-+]?\d+|\d+)[fF]?(?![\w.])/g;
const plain = (v) => v === 0.5 || (Number.isInteger(v) && v < 1000);

export function numbersIn(text) {
  const found = new Map();
  blank(text).split('\n').forEach((l, i) => {
    if (/^\s*#/.test(l)) return;
    for (const m of l.replace(/"[^"]*"/g, '').matchAll(literal)) {
      const v = Number(m[1]);
      if (plain(v)) continue;
      if (!found.has(v)) found.set(v, []);
      found.get(v).push(i + 1);
    }
  });
  return found;
}

export function twiceFindings(files) {
  const texts = new Map(files);
  const errors = [];
  const haze = texts.get(farHazeFile);
  if (haze === undefined) return { errors, twice: [] };
  const inShaders = new Map();
  for (const p of shaderSums) for (const [v, lines] of numbersIn(texts.get(p) ?? '')) inShaders.set(v, [...(inShaders.get(v) ?? []), `${p.split('/').pop()}:${lines[0]}`]);
  const twice = [];
  for (const [v, lines] of numbersIn(haze)) {
    if (!inShaders.has(v)) continue;
    twice.push(v);
    errors.push(`${farHazeFile}:${lines[0]}: the number ${v} is typed in the far haze and in the sky's shaders too (${inShaders.get(v).join(', ')}): F25, the far haze is the sky's own sum (SkyOver.hlsl), not a copy`);
  }
  return { errors, twice };
}

export const unbentKept = new Map([
  ['Sky/Shaders/Sky.shader', 'the sky, drawn at no distance'],
  ['Sky/Shaders/SkyTable.shader', "the sky's table, drawn into a texture"],
  ['Sky/Shaders/CloudPass.shader', "the clouds' pass over the whole screen"],
  ['Sky/Shaders/ToneCurve.shader', 'the tone curve over the whole screen'],
  ['Sky/Shaders/StormGrade.shader', "the storm's grade over the whole screen"],
  ['Sea/Shaders/Underwater.shader', 'the underwater look over the whole screen'],
  ['Sea/Shaders/Wake.shader', "the wake, drawn into its texture over the sea's plan"],
]);
const ourOwnPass = /#pragma\s+vertex\s+(LitPassVertex|DepthOnlyVertex|DepthNormalsVertex|LitGBufferPassVertex|SimpleLitPassVertex)\b/;
const ourOwnCall = /\breturn\s+(LitPassVertex|DepthOnlyVertex|DepthNormalsVertex|LitGBufferPassVertex)\s*\(/;
const toClip = /\bTransform(World|Object)ToHClip\s*\(\s*([^;]*)/g;
const bentArg = /^(WorldBent|EarthBent|ApplyShadowBias|ApplyShadowClamping)\s*\(|bent/i;

export function unbentFindings(files) {
  const errors = [];
  const shaders = [];
  for (const [path, text] of files) {
    if (!/\.(shader|hlsl)$/.test(path)) continue;
    const kept = [...unbentKept.keys()].find((k) => path.endsWith('/' + k));
    if (kept) continue;
    const lines = blank(text).split('\n');
    let clips = 0;
    lines.forEach((l, i) => {
      const at = `${path}:${i + 1}`;
      const placedBent = /\.position(OS)?\s*=.*Bent\w*\(/.test(lines.slice(Math.max(0, i - 8), i).join('\n'));
      if (ourOwnPass.test(l) || (ourOwnCall.test(l) && !placedBent)) errors.push(`${at}: URP's own vertex places the thing where the world is flat: ${l.trim().slice(0, 90)} (F27: wrap it and place it by WorldBent, as KitBent.hlsl does)`);
      for (const m of l.matchAll(toClip)) {
        clips++;
        const arg = m[2].trim();
        if (m[1] === 'World' && bentArg.test(arg)) continue;
        const name = /^([A-Za-z_][\w.]*)\s*\)/.exec(arg)?.[1];
        const before = lines.slice(Math.max(0, i - 8), i + 1).join('\n');
        if (m[1] === 'World' && name && new RegExp(`\\b${name.replace('.', '\\.')}\\s*=\\s*(WorldBent|EarthBent)\\s*\\(`).test(before)) continue;
        errors.push(`${at}: placed on the screen where the world is flat: ${l.trim().slice(0, 90)} (F27: TransformWorldToHClip(WorldBent(...)), Air.hlsl)`);
      }
    });
    if (path.endsWith('.shader')) shaders.push(path);
  }
  return { errors, shaders: shaders.length };
}
