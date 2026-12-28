// Do the clouds before land hold at the edges as the head turns (brief 346): node tools/peak-bench/steady.mjs [views] [degrees a frame] [frames] [folder] [640x360] turns the look at a steady pace over the view, and sets the last frame's cloud before each solid pixel beside the truth: every pixel of the screen marched by itself and gathered over 48 frames at rest. Of 255: the mean, the 99th percentile, and the same for pixels beside an edge alone. With a folder, both pictures and their difference eight times over.
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { png } from '../sky-bench/lib.mjs';
import { drawnView } from './draw.mjs';

const [only = 'grey', degrees = '0.1', frames = '24', folder, size = '640x360'] = process.argv.slice(2), [wide, high] = size.split('x').map(Number), shown = (r, g, b) => (Math.min(Math.max(0.2126 * r + 0.7152 * g + 0.0722 * b, 0), 1) ** (1 / 2.2)) * 255;

export function apart(ours, truth, width) {
  const all = [], edge = [], holds = (i) => truth[i * 4] >= 0 && ours[i * 4] >= 0, n = truth.length / 4;
  const seen = (px, i) => shown(...[0, 1, 2].map((c) => px[i * 4 + c] + 0.1 * px[i * 4 + 3]));
  for (let i = width; i < n - width; i++) {
    if (!holds(i)) continue;
    const off = Math.abs(seen(ours, i) - seen(truth, i)), beside = [i - 1, i + 1, i - width, i + width].some((k) => !holds(k) || Math.abs(seen(truth, k) - seen(truth, i)) > 12);
    all.push(off);
    if (beside) edge.push(off);
  }
  const told = (v) => { v.sort((a, b) => a - b); return { pixels: v.length, mean: v.reduce((a, b) => a + b, 0) / Math.max(v.length, 1), p99: v[Math.floor(v.length * 0.99)] ?? 0 }; };
  return { all: told(all), edge: told(edge) };
}

function pictured(ours, truth, view) {
  const px = Buffer.alloc(wide * high * 9), at = (of, i) => (of[i * 4] < 0 ? 0 : shown(...[0, 1, 2].map((c) => of[i * 4 + c] + 0.1 * of[i * 4 + 3])));
  for (let i = 0; i < wide * high; i++) [at(ours, i), at(truth, i), Math.min(8 * Math.abs(at(ours, i) - at(truth, i)), 255)].forEach((v, k) => px.fill(Math.round(v), (i + k * wide * high) * 3, (i + k * wide * high) * 3 + 3));
  mkdirSync(folder, { recursive: true });
  writeFileSync(join(folder, `${view}.png`), png(wide, high * 3, px));
}

if (process.argv[1]?.endsWith('steady.mjs')) for (const view of only.split(',')) {
  drawnView(view, { frames: 8, size: `${wide}x${high}`, turning: { degrees: Number(degrees), frames: Number(frames) }, after: (seq) => {
    if (folder) pictured(seq.read('turned.f32'), seq.read('truth.f32'), view);
    const { all, edge } = apart(seq.read('turned.f32'), seq.read('truth.f32'), wide), said = (t) => `mean ${t.mean.toFixed(2)}, 99th ${t.p99.toFixed(1)} (${t.pixels} pixels)`;
    console.log(`${view} at ${degrees} degrees a frame: all ${said(all)}; beside an edge ${said(edge)}`);
  } });
}
