// The far field's rules (D20, F02, F05): the world's drop at a distance (the bend) worked out once, Air.hlsl's WorldDrop, every shader asking it (WorldBent, EarthBent) and no other shader touching WorldBend(), and in C# the drop written only in the world's shapes; the scene's fog colour, unity_FogColor (the far haze's mean, FarHaze.Mean), is read only in Air.hlsl, every other shader asking Air.hlsl (FarHaze for a bearing, Aired and AiredBy for its mean); a shader still reading it waits for the task named here and is a warning until then.
const blank = (text) => text.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');

export const fogColour = /\bunity_FogColor\b/;
const declared = /^\s*(?:float|half)4\s+unity_FogColor\s*;/;

export const waiting = new Map([
  ['unity/Assets/Boat/Shaders/Sky.shader', 'F04'],
  ['unity/Assets/Boat/Shaders/Sea.shader', 'F06'],
]);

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
