// How much a film of a slowly turning view flickers (#1518): each frame of `bench.mjs draw --film <n> --turns <degrees a second>` laid on the one before and the one after by the camera's turning, and how far each patch of it stands off the mean of those two, in CIE Lab, by how far the patch looks from the sun. What moves or changes evenly cancels; what flares up for a frame does not. `node tools/sky-bench/flicker.mjs <film.png> [--patch 8] [--from 0 --to 1]`: the picture asked of the bench, its film's frames beside it; from and to a share of the picture from the top. Prints a line for each 10 degrees from the sun: the mean, the 99th percentile and the worst patch (2 is just seen).
import { existsSync, readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { camera, pngRead } from './lib.mjs';
import { lab } from '../sea-bench/steadiness.mjs';

const linear = Float64Array.from({ length: 256 }, (_, v) => (v / 255 <= 0.04045 ? v / 255 / 12.92 : ((v / 255 + 0.055) / 1.055) ** 2.4));
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const wayAt = (cam, x, y) => [0, 1, 2].map((k) => cam.forward[k] + x * cam.tanRight * cam.right[k] + y * cam.tanUp * cam.up[k]);

export function patches({ rgb, width, height }, from, to, at, side) {
  return at.map(({ u, v }) => {
    const sum = [0, 0, 0];
    for (let j = 0; j < side; j++)
      for (let i = 0; i < side; i++) {
        const way = wayAt(from, ((u + i + 0.5) / width) * 2 - 1, 1 - ((v + j + 0.5) / height) * 2), deep = dot(way, to.forward);
        const x = ((dot(way, to.right) / deep / to.tanRight + 1) / 2) * width - 0.5, y = ((1 - dot(way, to.up) / deep / to.tanUp) / 2) * height - 0.5;
        const x0 = Math.floor(x + 1e-6), y0 = Math.floor(y + 1e-6), fx = x - x0, fy = y - y0;
        if (!(deep > 0 && x0 >= 0 && y0 >= 0 && x0 < width && y0 < height)) return null;
        const x1 = Math.min(x0 + 1, width - 1), y1 = Math.min(y0 + 1, height - 1);
        for (let c = 0; c < 3; c++) {
          const px = (a, b) => linear[rgb[(b * width + a) * 3 + c]];
          sum[c] += (px(x0, y0) * (1 - fx) + px(x1, y0) * fx) * (1 - fy) + (px(x0, y1) * (1 - fx) + px(x1, y1) * fx) * fy;
        }
      }
    return lab(sum.map((s) => s / side / side));
  });
}

export const flares = (before, now, after) => now.map((p, i) => (p && before[i] && after[i] ? Math.hypot(...p.map((v, c) => v - (before[i][c] + after[i][c]) / 2)) : null));

export function byAway(frames, cameraOf, sun, { side = 8, from = 0, to = 1 } = {}) {
  const { width, height } = frames[0], at = [], bins = new Map();
  for (let v = Math.round(from * height); v + side <= to * height; v += side) for (let u = 0; u + side <= width; u += side) at.push({ u, v });
  for (let n = 1; n < frames.length - 1; n++) {
    const now = cameraOf(n), [a, b, c] = [-1, 0, 1].map((k) => patches(frames[n + k], now, cameraOf(n + k), at, side));
    flares(a, b, c).forEach((off, i) => {
      if (off === null) return;
      const way = wayAt(now, ((at[i].u + side / 2) / width) * 2 - 1, 1 - ((at[i].v + side / 2) / height) * 2);
      const away = Math.floor((Math.acos(dot(way, sun) / Math.hypot(...way) / Math.hypot(...sun)) * 18) / Math.PI) * 10;
      if (!bins.has(away)) bins.set(away, []);
      bins.get(away).push(off);
    });
  }
  return [...bins].sort((a, b) => a[0] - b[0]).map(([away, offs]) => {
    offs.sort((a, b) => a - b);
    return { away, patches: offs.length, mean: offs.reduce((s, v) => s + v, 0) / offs.length, p99: offs[Math.floor(offs.length * 0.99)], worst: offs.at(-1) };
  });
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? Number(args[args.indexOf(`--${name}`) + 1]) : otherwise);
  const picture = resolve(args[0]), beside = (end) => picture.replace(/\.png$/, end), { view, inputs, moved } = JSON.parse(readFileSync(beside('.json'), 'utf8')), frames = [];
  for (let n = 0; existsSync(beside(`-${String(n).padStart(3, '0')}.png`)); n++) frames.push(pngRead(readFileSync(beside(`-${String(n).padStart(3, '0')}.png`))));
  if (frames.length < 3) throw new Error(`no film beside ${picture}: draw it with --film`);
  const { width, height } = frames[0], sun = JSON.parse(readFileSync(`${inputs}/inputs.json`, 'utf8')).globals._TrueSun;
  const cameraOf = (n) => camera({ yaw: view.yaw + (moved.turns * (n + 1)) / 60, pitch: view.pitch, fov: view.fov, width, height });
  for (const b of byAway(frames, cameraOf, sun, { side: value('patch', 8), from: value('from', 0), to: value('to', 1) }))
    console.log(`${String(b.away).padStart(3)} to ${b.away + 10} degrees from the sun: mean ${b.mean.toFixed(3)}, 99th ${b.p99.toFixed(2)}, worst ${b.worst.toFixed(2)} (${b.patches} patches)`);
}
