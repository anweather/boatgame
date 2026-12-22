// Our shaders keep the effects' clock (X49, experiment #1164): no shader, include or compute shader of the game reads Unity's _Time, a float that only grows and steps after hours of a session; each reads _EffectTime (World/Shaders/EffectClock.hlsl), the game's clock wrapped. An error on any line, old or new, comments aside.
export const shaderKinds = ['.shader', '.hlsl', '.compute', '.cginc'];

export function unityTimeFindings(files) {
  const errors = [];
  for (const [path, text] of files) {
    if (!shaderKinds.some((k) => path.endsWith(k))) continue;
    const rows = text.replace(/\/\*[\s\S]*?\*\//g, (c) => c.replace(/[^\n]/g, ' ')).split('\n');
    for (let l = 0; l < rows.length; l++) {
      const code = rows[l].replace(/\/\/.*$/, '');
      if (/\b_Time(?:\b|\.)/.test(code) || /\b_(?:SinTime|CosTime|DeltaTime)\b/.test(code))
        errors.push(`${path}:${l + 1}: unity time: a shader reads Unity's own time; read _EffectTime from World/Shaders/EffectClock.hlsl, its rates whole over _EffectLoop (X49)`);
    }
  }
  return { errors };
}
