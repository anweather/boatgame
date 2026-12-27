// The clouds' march in 16-bit numbers, tried on a copy (#1647): writes a copy of the sky's shaders where colours, light, thickness and shares are `half` and places, distances and what a ray has left stay `float`, for the bench to draw with real 16-bit numbers (SKY_BENCH_HALF=1). The game's own shaders are not touched. Usage: node tools/sky-bench/halves.mjs <out folder> [march|light|none]; then SKY_BENCH_HALF=1 SKY_BENCH_SHADERS=<out folder>/Sky/Shaders node tools/sky-bench/bench.mjs draw ...
import { cpSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const scripts = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts');
const places = new Set('p q qd dq o d at fq xz qxz uv lean isles bulge wobble seaBend off dist stepLong size lod spot castSpot mip t ds way sun turn twist seaTwist reach apart close texels from to room column need cell range slice sunlit rimHere rimLast lightLast l c most held warp wander push layer top bottom low envelope v'.split(' '));
const largest = 32, least = 1e-3;

function declared(line) {
  if (/^\s*static const (float|int)/.test(line)) {
    const numbers = [...line.replace(/float\d/g, '').matchAll(/(?<![\w.])-?\d+\.?\d*(?:e-?\d+)?/g)].map((m) => Math.abs(Number(m[0])));
    return numbers.every((n) => n === 0 || (n <= largest && n >= least)) ? line.replace(/\bfloat(?=[234]?\b)/g, 'half') : line;
  }
  const local = /^(\s*)float([234]?) (.+);\s*$/.exec(line);
  if (!local) return line;
  let depth = 0, flat = '';
  for (const c of local[3]) {
    if ('([{'.includes(c)) depth++;
    if (depth === 0) flat += c;
    if (')]}'.includes(c)) depth--;
  }
  const names = flat.split(',').map((n) => n.trim().split(/\s|=/)[0]);
  return names.some((n) => places.has(n)) ? line : line.replace(/\bfloat(?=[234]?\b)/, 'half');
}

function signature(line) {
  const m = /^(float|half)([234]?) (\w+)\((.*)\)$/.exec(line);
  if (!m) return line;
  const params = m[4].split(/,\s*/).map((p) => {
    const [, how = '', wide, name] = /^((?:out|inout) )?float([234]?) (\w+)$/.exec(p) ?? [];
    return name === undefined || places.has(name) ? p : `${how ?? ''}half${wide} ${name}`;
  });
  return `${/Place$/.test(m[3]) ? m[1] : 'half'}${m[2]} ${m[3]}(${params.join(', ')})`;
}

export const halved = (text) => text.split('\n').map((l) => signature(declared(l))).join('\n');

export function within(text, from, till) {
  const a = text.indexOf(from), b = text.indexOf(till, a);
  if (a < 0 || b < 0) throw new Error(`halves.mjs no longer finds "${from}" and "${till}" in the shader`);
  return text.slice(0, a) + halved(text.slice(a, b)) + text.slice(b);
}

export function written(out, how = 'march') {
  rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  for (const f of ['Sky', 'Air/Shaders', 'World/Shaders', 'Light/Shaders', 'Sea/Shaders']) cpSync(join(scripts, f), join(out, f), { recursive: true });
  const change = (file, by) => writeFileSync(join(out, 'Sky/Shaders', file), by(readFileSync(join(out, 'Sky/Shaders', file), 'utf8')));
  if (how === 'none') return;
  change('CloudGold.hlsl', halved);
  change('SkyCommon.hlsl', (text) => {
    const lit = within(text, '            float od = floorHere', '            castSeen = max(castSeen, cast);').replace(/^float HeapSunlit.*$/m, signature);
    return how === 'light' ? lit : within(lit, 'float Density(float3 p', 'float LandTops(');
  });
  if (how === 'march') for (const file of ['HeapsDensity.hlsl', 'PlainHeaps.hlsl', 'HeapShapes.hlsl']) change(file, halved);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [out, how] = process.argv.slice(2);
  if (!out || (how && !['march', 'light', 'none'].includes(how))) {
    console.log('usage: halves.mjs <out folder> [march|light|none]');
    process.exit(2);
  }
  written(resolve(out), how);
}
