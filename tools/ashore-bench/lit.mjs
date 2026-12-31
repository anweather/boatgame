// How much light each thing in an ashore picture gives back for its colour (--light): copies of the game's shaders that write light, colour and distance in place of a picture, and what is said of them.
import { said } from '../lib/cut-leaf.mjs';

const luma = (v) => `dot(${v}, float3(0.2126, 0.7152, 0.0722))`;
const gives = (light, colour, at, kind = '_BenchKind') => `return float4(${luma(light)}, ${luma(colour)}, distance(${at}, _WorldSpaceCameraPos), ${kind});`;
const cut = { kind: 10, swaps: [['half3 rgb = Aired(lit, p);', `half3 rgb = lit;\n                ${gives('lit', 'albedo', 'p')}`]] };
const land = { kind: 20, swaps: [['return half4(Aired(laid, p), 1.0);', gives('laid', 'color', 'p', '(bare > 0.5 ? 22.0 : grassy > 0.5 ? 21.0 : 20.0)')]] };
const grass = { kind: 13, swaps: [['return half4(Aired(c * lit + through, input.positionWS), 1.0);', gives('c * lit + through', 'c', 'p')]] };

export const Lit = {
  cut, palm: { ...cut, kind: 11 }, land, landfoot: land, grass, grassfoot: grass,
  tree: { kind: 12, swaps: [['return half4(Aired(albedo * lit + glint + through, p), 1.0);', gives('albedo * lit + glint + through', 'albedo', 'p', '_BenchKind + (input.leaf.x > 0.0 ? 0.0 : 3.0)')]] },
  farisland: { kind: 23, swaps: [['return half4(AiredToward(DulledFar(input.color.rgb * lit + input.through.rgb * sunHere, input.trueWS, 1.0 - input.color.a), input.trueWS), input.through.a);', gives('input.color.rgb * lit + input.through.rgb * sunHere', 'input.color.rgb', 'input.trueWS')]] },
};
const Names = { 10: 'cut leaves', 11: 'palm fronds', 12: 'solid leaves', 13: 'grass blades', 15: 'wood', 20: 'bare ground', 21: 'meadow ground', 22: 'rock', 23: 'far shape' };

export const litText = (name, text) => said(`float _BenchKind;\n${text}`, Lit[name].swaps);

export const skyLight = (harmonics, [x, y, z]) => {
  const b = [1, y, z, x, x * y, y * z, 3 * z * z - 1, x * z, x * x - y * y];
  return [0, 1, 2].map((c) => harmonics.reduce((sum, h, k) => sum + h[c] * b[k], 0));
};

export function lightSaid(px, harmonics) {
  const flat = skyLight(harmonics, [0, 1, 0]), over = 0.2126 * flat[0] + 0.7152 * flat[1] + 0.0722 * flat[2], sums = {};
  for (let i = 0; i < px.length; i += 4) {
    const name = Names[px[i + 3]];
    if (!name) continue;
    for (const key of [name, `${name} ${px[i + 2] < 25 ? 'near' : px[i + 2] < 90 ? 'middle' : 'far'}`]) {
      const s = (sums[key] ??= { light: 0, colour: 0, dots: 0 });
      s.light += px[i];
      s.colour += px[i + 1];
      s.dots++;
    }
  }
  return { flat: over, ...Object.fromEntries(Object.entries(sums).filter(([, s]) => s.dots > 150).map(([k, s]) => [k, { light: Number((s.light / Math.max(s.colour, 1e-9) / over).toFixed(3)), dots: s.dots }])) };
}
