// A shader's own shadow pass casts for a point light as well as the sun (X42): one biasing by _LightDirection alone and clamping its depth the sun's way shadows the ground under a fire's light with itself, a dark square under the bonfire; it must read _CASTING_PUNCTUAL_LIGHT_SHADOW and _LightPosition.
export function shadowCasterFindings(texts) {
  const errors = [];
  let passes = 0;
  for (const [path, text] of texts) {
    if (!path.endsWith('.shader')) continue;
    const parts = text.split(/"LightMode"\s*=\s*"ShadowCaster"/).slice(1);
    for (const part of parts) {
      const pass = part.split(/\bENDHLSL\b/)[0];
      if (!/_LightDirection/.test(pass)) continue;
      passes++;
      if (!/_CASTING_PUNCTUAL_LIGHT_SHADOW/.test(pass) || !/_LightPosition/.test(pass))
        errors.push(`${path}: its shadow pass biases by _LightDirection alone, so a point light's shadow (a fire's) shadows the surface with itself: read _CASTING_PUNCTUAL_LIGHT_SHADOW and bias toward _LightPosition, clamping with ApplyShadowClamping (X42, Land.shader)`);
    }
  }
  return { errors, passes };
}
