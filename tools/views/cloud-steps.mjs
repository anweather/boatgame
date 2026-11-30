#!/usr/bin/env node
// A film's clouds measured frame by frame (F37): in the sky over the horizon, at half size in grey, each block of 8 by 8 against the last frame's best match within a few pixels (the clouds move as the eye flies), and the frames where a block's brightness steps by more than --step of 255 (a cloud popping in or out); and the sky's ragged edges, at full size, every half second: the mean of each pixel against the two beside it and the two over and under it (combed, stepped cloud edges and streaks raise it), to set beside a still picture of the same sky (a .png given is measured alone). Needs ffmpeg.
import { execFileSync } from 'node:child_process';
import { existsSync, readdirSync, statSync } from 'node:fs';
import path from 'node:path';

const usage = 'node tools/views/cloud-steps.mjs <film folder or picture>... [--step 24] [--sky 0.5] [--search 4]';
const args = process.argv.slice(2);
if (!args.length || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args.length ? 0 : 1); }

const opt = (name, fallback) => {
  const i = args.indexOf(name);
  if (i < 0) return fallback;
  const v = Number(args[i + 1]);
  args.splice(i, 2);
  return v;
};
const stepLimit = opt('--step', 24);
const skyShare = opt('--sky', 0.5);
const search = opt('--search', 4);
const W = 640, H = 360, B = 8, FullW = 1280, FullH = 720;

function grey(input, w, h, extra = []) {
  return execFileSync('ffmpeg', ['-v', 'error', ...extra, '-i', input, '-vf', `scale=${w}:${h},format=gray`, '-f', 'rawvideo', '-'], { maxBuffer: 2 ** 31 });
}

export function frames(folder) {
  const files = readdirSync(folder).filter((f) => /^f\d+\.jpg$/.test(f)).sort();
  const raw = grey(path.join(folder, 'f%04d.jpg'), W, H, ['-start_number', '0']);
  const n = Math.min(files.length, Math.floor(raw.length / (W * H)));
  return Array.from({ length: n }, (_, i) => raw.subarray(i * W * H, (i + 1) * W * H));
}

function blockDiff(a, b, bx, by, dx, dy) {
  let s = 0;
  for (let y = 0; y < B; y++) {
    const ra = (by + y) * W + bx, rb = (by + y + dy) * W + bx + dx;
    for (let x = 0; x < B; x++) s += a[ra + x] - b[rb + x];
  }
  return Math.abs(s) / (B * B);
}

export function steps(prev, now, rows) {
  let worst = 0, over = 0;
  for (let by = search; by + B + search <= rows; by += B)
    for (let bx = search; bx + B + search <= W; bx += B) {
      let best = Infinity;
      for (let dy = -search; dy <= search && best > 0; dy++)
        for (let dx = -search; dx <= search; dx++) best = Math.min(best, blockDiff(now, prev, bx, by, dx, dy));
      worst = Math.max(worst, best);
      if (best > stepLimit) over++;
    }
  return { worst, over };
}

export function ragged(f) {
  const rows = Math.floor(FullH * skyShare);
  let sum = 0;
  for (let y = 1; y < rows - 1; y++)
    for (let x = 1; x < FullW - 1; x++) {
      const c = 2 * f[y * FullW + x];
      sum += Math.abs(c - f[(y - 1) * FullW + x] - f[(y + 1) * FullW + x]) + Math.abs(c - f[y * FullW + x - 1] - f[y * FullW + x + 1]);
    }
  return sum / ((rows - 2) * (FullW - 2));
}

for (const input of args) {
  if (!existsSync(input)) { console.log(`${input}: not there`); continue; }
  if (!statSync(input).isDirectory()) {
    console.log(`${path.basename(input)}: ragged ${ragged(grey(input, FullW, FullH)).toFixed(2)}`);
    continue;
  }
  const fs = frames(input);
  const rows = Math.floor(H * skyShare);
  const stepped = [];
  let worst = 0;
  for (let i = 1; i < fs.length; i++) {
    const s = steps(fs[i - 1], fs[i], rows);
    worst = Math.max(worst, s.worst);
    if (s.over > 0) stepped.push(`${i}:${s.worst.toFixed(0)}x${s.over}`);
  }
  const sampled = [];
  for (let i = 0; i < fs.length; i += 30) sampled.push(ragged(grey(path.join(input, `f${String(i).padStart(4, '0')}.jpg`), FullW, FullH)));
  const mean = sampled.reduce((a, b) => a + b, 0) / sampled.length;
  const at600 = sampled[20] ?? NaN;
  console.log(`${path.basename(input)}: ${fs.length} frames; ${stepped.length} with a cloud stepping over ${stepLimit} of 255 (the worst ${worst.toFixed(1)}); ragged ${mean.toFixed(2)} on the mean, ${at600.toFixed(2)} at frame 600`);
  if (stepped.length) console.log(`  frame:worst x blocks  ${stepped.slice(0, 40).join(' ')}${stepped.length > 40 ? ' ...' : ''}`);
}
