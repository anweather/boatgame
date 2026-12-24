// The page's noise laid once. The flat noise's chances at its corners (shaders.js, `noise`), the very ones it reckoned, as one picture that repeats where the noise always did. The rock's own in space (the game's RockNoise) as an atlas of layers, each with the one above it in its second colour, so that one flat read gives both and a mix of the two is the noise: the game's own chances from -64 to 63 corners about the middle; past that they come again, which only finer grain does.
import { texture } from './gl.js';

export const Flat = 1021, Deep = 128, Side = Deep + 1, Across = 16;
const f = Math.fround, fract = (v) => f(v - Math.floor(v));

export function flatChances() {
  const data = new Uint8Array(Flat * Flat);
  for (let j = 0, k = 0; j < Flat; j++) for (let i = 0; i < Flat; i++, k++) data[k] = fract(f(Math.sin(f(f(i * f(127.1)) + f(j * f(311.7)))) * f(43758.5453))) * 255.999;
  return data;
}

export function flatGrains(gl) {
  const t = texture(gl, { wide: Flat, deep: Flat, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, data: flatChances(), filter: gl.LINEAR });
  gl.bindTexture(gl.TEXTURE_2D, t);
  for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, w, gl.REPEAT);
  return t;
}

export function rockChance(i, j, k) {
  let x = fract(f(i * f(0.1031))), y = fract(f(j * f(0.103))), z = fract(f(k * f(0.0973)));
  const d = f(f(f(x * f(y + f(33.33))) + f(y * f(x + f(33.33)))) + f(z * f(z + f(33.33))));
  [x, y, z] = [f(x + d), f(y + d), f(z + d)];
  return fract(f(f(x + y) * z));
}

export function rockChances() {
  const one = new Uint8Array(Deep ** 3), at = (n) => (n < Deep / 2 ? n : n - Deep), wide = Side * Across, deep = Side * (Deep / Across), data = new Uint8Array(wide * deep * 2);
  for (let k = 0, o = 0; k < Deep; k++) for (let j = 0; j < Deep; j++) for (let i = 0; i < Deep; i++, o++) one[o] = rockChance(at(i), at(j), at(k)) * 255.999;
  for (let k = 0; k < Deep; k++)
    for (let j = 0; j < Side; j++)
      for (let i = 0, o = (((k / Across) | 0) * Side + j) * wide + (k % Across) * Side; i < Side; i++, o++) {
        const from = (j % Deep) * Deep + (i % Deep);
        data[o * 2] = one[k * Deep * Deep + from];
        data[o * 2 + 1] = one[((k + 1) % Deep) * Deep * Deep + from];
      }
  return { wide, deep, data };
}

export const rockGrains = (gl) => (gl.rockGrains ??= texture(gl, { ...rockChances(), inside: gl.RG8, format: gl.RG, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }));

const Read = `uniform highp sampler2D rockGrains;
float RockNoise(vec3 p)
{
vec3 i = floor(p), f = p - i;
f = f * f * (3.0 - 2.0 * f);
ivec3 c = ivec3(i) & ${Deep - 1};
vec2 two = textureLod(rockGrains, (vec2(c.xy + ${Side} * ivec2(c.z & ${Across - 1}, c.z / ${Across})) + f.xy + 0.5) / vec2(${Side * Across}.0, ${Side * (Deep / Across)}.0), 0.0).rg;
return mix(two.x, two.y, f.z) * 2.0 - 1.0;
}`;

export function readsRock(text) {
  const read = text.replace(/float RockNoise\(vec3 p\)\n\{[\s\S]*?\n\}/, Read);
  if (read === text) throw new Error('the rock has no noise of its own to read');
  return read;
}
