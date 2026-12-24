// How high the game's clouds stand (brief 312): node tools/peak-bench/tops.mjs prints, for each weather, how much of the sky holds cloud at each height, asked of the sky's own shader over 512 places round the mountain, and how far one sees inside it.
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { compiledOnce, inputs, run, Sequence, skyBegun, skyReady, tools } from '../sky-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build'), shaders = join(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders');
const weathers = { 'the seed\'s own': '', 'fair, dry': 'humidity=0.3', 'fair, heaped': 'humidity=0.5', damp: 'humidity=0.7', 'broken': 'humidity=0.7,overcast=0.5', 'overcast': 'humidity=0.9,overcast=1,mid=0.5' };
const from = 1300, to = 6500, rows = 208, columns = 512;
const [x, z, only] = [process.argv[2] ?? '0', process.argv[3] ?? '0', process.argv[4]];
const t = tools();
mkdirSync(build, { recursive: true });
for (const hour of ['7', '13']) for (const [name, weather] of Object.entries(weathers)) {
  if (only && !name.includes(only)) continue;
  const folder = inputs(t, { seed: '1', world: '2400', hour, x, z, eye: '2300', weather, looks: 'cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow,moon-silver,fog-drifts' });
  const given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8')), { folder: spv, reflects } = compiledOnce(t, { defines: [given.keyword].filter(Boolean) });
  const dxc = (stage, entry, out) => run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-T', `${stage}_6_0`, '-E', entry, ...(given.keyword ? ['-D', `${given.keyword}=1`] : []), '-I', join(here, '../sky-bench/include'), '-I', shaders, join(here, 'tops.hlsl'), '-Fo', join(spv, out)], t.env);
  dxc('ps', 'Tops', 'tops.frag.spv');
  const reflect = JSON.parse(run(t.cross, [join(spv, 'tops.frag.spv'), '--reflect'], t.env)), at = join(build, `run-${process.pid}`);
  const seq = skyBegun(new Sequence(at, spv), given.textures, folder);
  const globals = { ...given.globals, _TopsLook: [3000, from, to, rows] };
  skyReady(seq, reflects, globals);
  seq.target('tops', columns, rows);
  seq.pass('tops', reflect, { vert: 'tone.vert.spv', globals, outputs: ['tops'], images: {} });
  seq.lines.push('save tops tops.f32');
  seq.run(t);
  const px = seq.read('tops.f32'), dens = (c, r) => px[(r * columns + c) * 4];
  const high = (r) => from + ((r + 0.5) * (to - from)) / rows, share = [];
  for (let r = 0; r < rows; r++) {
    let n = 0, sum = 0;
    for (let c = 0; c < columns; c++) if (dens(c, r) > 1e-5) (n++, (sum += dens(c, r)));
    share.push([high(r), n / columns, n ? sum / n : 0]);
  }
  const near = (h) => share.reduce((a, b) => (Math.abs(b[0] - h) < Math.abs(a[0] - h) ? b : a));
  const tops = Array.from({ length: columns }, (_, c) => { for (let r = rows - 1; r >= 0; r--) if (dens(c, r) > 1e-4 && high(r) < 4900) return high(r); return 0; }).filter(Boolean).sort((a, b) => a - b);
  const tenth = (channel) => { const v = Array.from({ length: columns * rows }, (_, i) => px[i * 4 + channel]).sort((a, b) => a - b); return [0.1, 0.5, 0.9].map((q) => v[Math.floor(q * v.length)].toFixed(2)).join(' '); };
  if (process.argv.includes('--grain')) console.log(`the noise's tenth, half and nine tenths: broad ${tenth(1)}, fine ${tenth(2)}`);
  console.log(`${hour} h ${name.padEnd(16)} cloud at ${[1550, 1700, 1850, 2000, 2250, 2450, 2600, 3000, 4000].map((h) => `${h}: ${(100 * near(h)[1]).toFixed(0)}%`).join('  ')} | columns with cloud ${(100 * tops.length / columns).toFixed(0)}%, tops half under ${tops[tops.length >> 1]?.toFixed(0)}, nine in ten under ${tops[Math.floor(tops.length * 0.9)]?.toFixed(0)} | sees ${(3.9 / Math.max(near(1700)[2], 1e-6)).toFixed(0)} m inside`);
  rmSync(at, { recursive: true, force: true });
}
