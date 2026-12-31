// How much of a far cloud is cut into level stripes, or by upright joints (#1795): a dot is in a gap when the light, taken along the stripe over nine dots, is darker than the lightest within a tenth of a degree on both its sides: a stripe is that narrow, a hollow of a real cloud is not. The bench draws the view at the game's own dot size and its kept clouds are read, before any land is laid over them.
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const skyBehind = 0.55, along = 4, gapDeep = 1 / 255, reach = 3;

export const userSaw = ['--hour', '10.5', '--x', '0', '--z', '1100', '--eye', '12', '--yaw', '191.1', '--pitch', '3', '--fov', '4.55', '--size', '640x256'];

export function lightKept(px, width, height) {
  const dots = new Float32Array(px.buffer.slice(px.byteOffset, px.byteOffset + px.length));
  return Float32Array.from({ length: width * height }, (_, i) => (dots[i * 4] + dots[i * 4 + 1] + dots[i * 4 + 2]) / 3 + dots[i * 4 + 3] * skyBehind);
}

export function gapsIn(light, width, height, upright = false) {
  const long = upright ? height : width, across = upright ? width : height, at = (a, c) => (upright ? light[a * width + c] : light[c * width + a]);
  let gaps = 0, dots = 0;
  for (let a = along; a < long - along; a++) {
    const line = Float64Array.from({ length: across }, (_, c) => {
      let sum = 0;
      for (let k = -along; k <= along; k++) sum += at(a + k, c);
      return sum / (2 * along + 1);
    });
    for (let c = reach; c < across - reach; c++) {
      const before = Math.max(...line.subarray(c - reach, c)), after = Math.max(...line.subarray(c + 1, c + 1 + reach));
      dots++;
      if (Math.min(before, after) - line[c] > gapDeep) gaps++;
    }
  }
  return (100 * gaps) / dots;
}

export function keptLight(view, more = [], env = {}) {
  const made = env.SKY_BENCH_BUILD ?? kept;
  const folder = mkdtempSync(join(tmpdir(), 'level-stripes-')), run = `level-stripes-${process.pid}-${folder.slice(-6)}`, [width, height] = view[view.indexOf('--size') + 1].split('x').map((n) => Number(n) / 2);
  try {
    const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--mask', '--run', run, '--out', join(folder, 'view.png'), ...view, ...more], { encoding: 'utf8', env: { ...process.env, ...env } });
    if (said.status !== 0) throw new Error(said.stderr);
    return { light: lightKept(readFileSync(join(made, run, 'clouds.f32')), width, height), width, height };
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(join(made, run), { recursive: true, force: true });
  }
}

export function stripesIn(view, more, env) {
  const { light, width, height } = keptLight(view, more, env);
  return { level: gapsIn(light, width, height), upright: gapsIn(light, width, height, true) };
}

if (process.argv[1] && process.argv[1].endsWith('level-stripes.mjs')) {
  const { level, upright } = stripesIn(process.argv.length > 2 ? process.argv.slice(2) : userSaw);
  console.log(`level gaps ${level.toFixed(2)} %, upright ${upright.toFixed(2)} % of the dots`);
}
