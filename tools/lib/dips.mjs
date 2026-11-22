// The horizon's dip worked out once (F03, D20): in the shaders the sum sqrt(2 h / R) (sqrt(2.0 * ... WorldBend())) is written only in Air.hlsl's HorizonDip, and no shader but Air.hlsl takes a square root of twice a height for the horizon; in the game's C# the dip is SphereWorld.HorizonDip alone.
const blank = (text) => text.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');

export const dipSum = /sqrt\(\s*2(?:\.0)?\s*\*[^;]*WorldBend\(\)/g;
export const horizonSum = /sqrt\(\s*2(?:\.0)?\s*\*/g;
export const dipSumCs = /Mathf\.Sqrt\(\s*2f\s*\*[^;]*\/\s*radius\s*\)/g;

export function dipFindings(files) {
  const errors = [];
  let dips = 0;
  for (const [path, text] of files) {
    const code = blank(text);
    const shader = /\.(shader|hlsl|compute)$/.test(path);
    const lines = code.split('\n');
    lines.forEach((l, i) => {
      if (shader) {
        dips += (l.match(dipSum) ?? []).length;
        if (!path.endsWith('/Air.hlsl') && horizonSum.test(l)) errors.push(`${path}:${i + 1}: the horizon's sum outside Air.hlsl: ${l.trim().slice(0, 90)} (F03: ask HorizonDip or HorizonAway)`);
        horizonSum.lastIndex = 0;
      } else if (path.endsWith('.cs') && !path.endsWith('/SphereWorld.cs') && dipSumCs.test(l)) {
        errors.push(`${path}:${i + 1}: the horizon's dip outside SphereWorld: ${l.trim().slice(0, 90)} (F03: ask IWorldShape.HorizonDip)`);
      }
      dipSumCs.lastIndex = 0;
    });
  }
  if (dips !== 1) errors.push(`the horizon's dip, sqrt(2.0 * h * WorldBend()), is written ${dips} times in the shaders: once, in Air.hlsl's HorizonDip (F03)`);
  return errors;
}
