// What the cliffs' paint costs a dot (#1660): `node core/Experiments/E1660Flows/sums.mjs` compiles the rock painted alone at each width of a pixel, before (BrokenRockOf) and in the layers of each page (LayeredRockOf), so that what is not asked at that distance falls away, and counts the sums left, every branch taken.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { counted } from '../../../tools/sea-bench/reads.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../../..'), sdk = '/opt/vksdk', dxc = join(sdk, readdirSync(sdk)[0], 'x86_64/bin/dxc'), work = mkdtempSync(join(tmpdir(), 'sums-'));
const widths = { '0.4 cm (4 m)': 0.004, '3 cm (28 m)': 0.03, '10 cm (95 m)': 0.1, '35 cm (330 m)': 0.35, '1.1 m (1 km)': 1.1 };
const pages = { before: null, 'basalt flows': '0.0, 1.6, 0.55, 0.15 | 0.0 | 0.0', 'basalt flows, wet': '0.0, 1.6, 0.55, 0.15 | 0.0 | 1.0', 'chalk with flint lines': '2.0, 9.5, 1.0, 0.1 | 1.45 | 0.0', 'sandstone ledges': '3.0, 6.4, 1.0, 3.5 | 0.0, 1.0 | 0.0', 'jointed granite': '3.0, 5.4, 1.0, 1.0 | 0.0, 0.0 | 0.0', 'organ pipes': '0.0, 2.5, 1.0, 1.0 | 0.0 | 0.0' };
const sums = (page, footprint, plain) => {
  const [parted, line, threads] = (page ?? '').split(' | ');
  const file = join(work, 'dot.hlsl');
  writeFileSync(file, `#define half float
#define half3 float3
#define _ROCK_LAYERS 1
${plain ? '#define _ROCK_PLAIN 1' : ''}
#include "${root}/unity/Assets/Boat/Scripts/Land/Shaders/BrokenRock.hlsl"
float4 a, b, d, e, f, laid, bedded, lined, watered;
float4 main(float3 p : A, float3 n : B, float4 look : C, float lies : D) : SV_Target
{
    BrokenStone s;
    s.old = a.rgb; s.dark = b.rgb; s.pale = d.rgb; s.rust = e.rgb; s.turfDeep = f.rgb * 0.75; s.turfPale = f.rgb * 1.3;
    look.w = 0.0;
    ${page ? `RockPage g; g.laid = laid; g.bedded = bedded; g.parted = float4(${parted}); g.lined = float4(${line.includes(',') ? line : `${line}, lined.y`}, lined.zw); g.watered = float4(watered.x, ${threads}, watered.zw);
    BrokenRock r = LayeredRockOf(s, g, p, n, look, lies, ${footprint});` : `BrokenRock r = BrokenRockOf(s, p, n, look, lies, ${footprint});`}
    return float4(r.colour + r.bump, r.wet);
}
`);
  execFileSync(dxc, ['-T', 'ps_6_0', '-E', 'main', '-spirv', '-O3', '-Fo', join(work, 'dot.spv'), file], { stdio: ['ignore', 'ignore', 'inherit'] });
  const bytes = readFileSync(join(work, 'dot.spv'));
  return counted(new Uint32Array(new Uint8Array(bytes).buffer)).sums;
};
console.log(`| a pixel is | ${Object.keys(pages).join(' | ')} |`);
console.log(`|---|${Object.keys(pages).map(() => '---|').join('')}`);
for (const [name, wide] of Object.entries(widths)) console.log(`| ${name} | ${Object.values(pages).map((p) => sums(p, wide).toLocaleString('en')).join(' | ')} |`);
console.log(`| ${Object.keys(widths)[0]}, low detail | ${Object.values(pages).map((p) => sums(p, 0.004, true).toLocaleString('en')).join(' | ')} |`);
