// The far field's rules (D20, F02): the scene's fog colour, unity_FogColor (the far haze's mean, FarHaze.Mean), is read only in Air.hlsl, every other shader asking Air.hlsl (FarHaze for a bearing, Aired and AiredBy for its mean); a shader still reading it waits for the task named here and is a warning until then.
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
