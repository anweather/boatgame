// How far the clouds as drawn stray, row by row, from the same clouds with the weather map asked nine times as often (#1795): in strips 64 dots wide, each row's mean brightness in the finished picture less the asked-often picture's, beside the rows round it. What is really in a cloud is in both pictures and is not counted; a level streak the march makes is in one alone. In the screen's 0 to 255: the share of rows off by more than one, and the worst. Usage: node rows.mjs [<a view as bench.mjs draw takes it>]; README.md.
import { spawnSync } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { pngRead } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), shaders = process.env.SKY_BENCH_SHADERS ?? resolve(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders');
const wide = 64, round = 6, seen = 1, often = 300;

export const underTheFoot = ['--hour', '10.5', '--x', '0', '--z', '1100', '--eye', '12', '--yaw', '184.5', '--pitch', '3.4', '--fov', '4.55', '--size', '640x256', '--frames', '30'];

export function strays(drawn, right, width, height, upright = false) {
  const long = upright ? height : width, across = upright ? width : height, at = (light, i, c) => (upright ? light[i * width + c] : light[c * width + i]);
  let off = 0, all = 0, worst = 0;
  for (let i = 0; i + wide <= long; i += wide / 2) {
    const row = Float64Array.from({ length: across }, (_, c) => {
      let sum = 0;
      for (let k = 0; k < wide; k++) sum += at(drawn, i + k, c) - at(right, i + k, c);
      return sum / wide;
    });
    for (let c = round; c < across - round; c++) {
      const by = Math.abs(row[c] - row.subarray(c - round, c + round + 1).reduce((a, b) => a + b, 0) / (2 * round + 1));
      all++;
      if (by > seen) off++;
      worst = Math.max(worst, by);
    }
  }
  return { share: (100 * off) / all, worst };
}

export function askedOften(folder) {
  for (const module of ['Sky', 'Air', 'World', 'Light']) cpSync(resolve(shaders, '../..', module), join(folder, module), { recursive: true });
  const at = join(folder, 'Sky/Shaders/PlainHeaps.hlsl'), text = readFileSync(at, 'utf8'), told = /CastShareEvery = [\d.]+/;
  if (!told.test(text)) throw new Error('PlainHeaps.hlsl no longer says CastShareEvery');
  writeFileSync(at, text.replace(told, `CastShareEvery = ${often}.0`));
  return join(folder, 'Sky/Shaders');
}

export function brightness(view, more = [], from = shaders) {
  const folder = mkdtempSync(join(tmpdir(), 'rows-')), out = join(folder, 'view.png');
  try {
    const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--out', out, ...view, ...more], { encoding: 'utf8', env: { ...process.env, SKY_BENCH_SHADERS: from } });
    if (said.status !== 0) throw new Error(said.stderr);
    const { width, height, rgb } = pngRead(readFileSync(out));
    return { width, height, light: Float32Array.from({ length: width * height }, (_, i) => 0.2126 * rgb[i * 3] + 0.7152 * rgb[i * 3 + 1] + 0.0722 * rgb[i * 3 + 2]) };
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

export function rowsOf(view, ways) {
  const folder = mkdtempSync(join(tmpdir(), 'rows-often-'));
  try {
    const right = brightness(view, [], askedOften(folder));
    return ways.map((more) => {
      const { light, width, height } = brightness(view, more);
      return { level: strays(light, right.light, width, height), upright: strays(light, right.light, width, height, true) };
    });
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

if (process.argv[1] && process.argv[1].endsWith('rows.mjs')) {
  const ways = { 'as drawn': [], '-no-stripes': ['--looks', 'all,no-stripes'] }, said = rowsOf(process.argv.length > 2 ? process.argv.slice(2) : underTheFoot, Object.values(ways));
  Object.keys(ways).forEach((name, i) => console.log(`${name}: level ${said[i].level.share.toFixed(2)} % of rows, ${said[i].level.worst.toFixed(1)} at worst; upright ${said[i].upright.share.toFixed(2)} %, ${said[i].upright.worst.toFixed(1)}`));
}
