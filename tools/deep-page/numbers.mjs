// Writes the numbers of the water over the city under the sea (LandPlan/Deep/DeepWater.cs, the one place they are said) as the game's shaders read them (City/Game/Shaders/DeepNumbers.hlsl) and as the page does (page/water.js). Run it after changing one; its test says when they are not the same. Usage: node tools/deep-page/numbers.mjs
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), scripts = join(root, 'unity/Assets/Boat/Scripts');
export const Files = { hlsl: join(scripts, 'City/Game/Shaders/DeepNumbers.hlsl'), js: join(root, 'tools/deep-page/page/water.js') };

export function numbers() {
  const text = readFileSync(join(scripts, 'LandPlan/Deep/DeepWater.cs'), 'utf8');
  return [...text.matchAll(/\((?:"(\w+)"|nameof\((\w+)\)), (?:(-?[\d.]+)f|\2)\)/g)].map((m) => [m[1] ?? m[2], Number(m[3] ?? text.match(new RegExp(`\\b${m[2]} = (-?[\\d.]+)f`))[1])]);
}

const whole = (v) => (Number.isInteger(v) ? v.toFixed(1) : String(v));

export function told() {
  const all = numbers(), from = 'LandPlan/Deep/DeepWater.cs by tools/deep-page/numbers.mjs; change them there';
  return {
    hlsl: `// The numbers of the water over the city under the sea, written from ${from}.\n#ifndef BOAT_DEEP_NUMBERS\n#define BOAT_DEEP_NUMBERS\n\n${all.map(([n, v]) => `static const float Deep${n} = ${whole(v)};`).join('\n')}\n\n#endif\n`,
    js: `// The numbers of the water over the city under the sea, written from ${from}.\nexport const Water = { ${all.map(([n, v]) => `${n}: '${whole(v)}'`).join(', ')} };\n`,
  };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) for (const [k, text] of Object.entries(told())) writeFileSync(Files[k], text);
