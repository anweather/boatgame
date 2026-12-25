#!/usr/bin/env node
// Vertical stripes in a film's band just under the horizon measured (F36): each frame's columns averaged over the band (--band, degrees under the horizon's row from pictures.json, or --far, the sea from so many km to so many km off, from the eye's height and the world's radius there), each column held to --clip of 255 (a sun's glitter or a mast is not a stripe), less their own running mean (--wide px), so what is left is how each column stands out from its neighbours; its spectrum over --periods px, the strongest period and its strength in 255ths a frame and in the film's mean (stripes fixed on the screen keep it), how far the pattern moves a frame against the last (a stripe sweeping across moves it; one fixed to the world moves it by the camera's turn), and a picture of the columns down the frames (time runs down; a sweeping stripe is a slant), written as <film>-stripes.png. Needs ffmpeg.
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';

const usage = 'node tools/views/stripes.mjs <film folder>... [--band 0.3,3.5 | --far 1,8] [--periods 16,240] [--wide 121] [--clip 3] [--json out.json]';

export function horizonRows(rows, width, height) {
  const [l, m, r] = rows.map((s) => s * height);
  return Array.from({ length: width }, (_, x) => {
    const t = (2 * x) / (width - 1) - 1;
    return m + ((r - l) / 2) * t + ((l + r) / 2 - m) * t * t;
  });
}

export function highPass(profile, wide) {
  const n = profile.length, half = Math.floor(wide / 2), out = new Float64Array(n);
  const sum = new Float64Array(n + 1);
  for (let i = 0; i < n; i++) sum[i + 1] = sum[i] + profile[i];
  for (let i = 0; i < n; i++) {
    const a = Math.max(0, i - half), b = Math.min(n, i + half + 1);
    out[i] = profile[i] - (sum[b] - sum[a]) / (b - a);
  }
  return out;
}

export function spectrum(r, shortest, longest) {
  const n = r.length, bins = [];
  let windowSum = 0;
  const w = new Float64Array(n);
  for (let i = 0; i < n; i++) { w[i] = 0.5 - 0.5 * Math.cos((2 * Math.PI * i) / (n - 1)); windowSum += w[i]; }
  for (let k = Math.max(1, Math.floor(n / longest)); k <= Math.ceil(n / shortest); k++) {
    let re = 0, im = 0;
    for (let i = 0; i < n; i++) {
      const a = (2 * Math.PI * k * i) / n, v = r[i] * w[i];
      re += v * Math.cos(a);
      im -= v * Math.sin(a);
    }
    bins.push({ period: n / k, amplitude: (2 * Math.hypot(re, im)) / windowSum });
  }
  return bins;
}

export function shiftBetween(a, b, most) {
  let best = 0, bestScore = -Infinity;
  for (let s = -most; s <= most; s++) {
    let score = 0, count = 0;
    for (let i = Math.max(0, -s); i < a.length && i + s < b.length; i++) { score += a[i] * b[i + s]; count++; }
    score /= count;
    if (score > bestScore) { bestScore = score; best = s; }
  }
  return best;
}

function png(width, height, grey) {
  const raw = Buffer.alloc((width + 1) * height);
  for (let y = 0; y < height; y++) {
    raw[y * (width + 1)] = 0;
    for (let x = 0; x < width; x++) raw[y * (width + 1) + 1 + x] = grey[y * width + x];
  }
  const crcTable = Array.from({ length: 256 }, (_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; return c >>> 0; });
  const crc = (buf) => { let c = 0xffffffff; for (const b of buf) c = crcTable[(c ^ b) & 0xff] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; };
  const chunk = (type, data) => {
    const len = Buffer.alloc(4); len.writeUInt32BE(data.length);
    const td = Buffer.concat([Buffer.from(type), data]);
    const c = Buffer.alloc(4); c.writeUInt32BE(crc(td));
    return Buffer.concat([len, td, c]);
  };
  const head = Buffer.alloc(13);
  head.writeUInt32BE(width, 0); head.writeUInt32BE(height, 4); head[8] = 8; head[9] = 0;
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', head), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
}

function sizeOf(file) {
  const r = spawnSync('ffmpeg', ['-hide_banner', '-i', file], { encoding: 'utf8' });
  const m = /Video:.*?(\d{2,5})x(\d{2,5})/.exec(r.stderr);
  if (!m) throw new Error(`no size for ${file}`);
  return { w: Number(m[1]), h: Number(m[2]) };
}

export function underFor(km, eye, worldKm) {
  const d = km * 1000, R = worldKm * 1000;
  return (Math.atan(eye / d) + d / (2 * R) - Math.sqrt((2 * eye) / R)) * (180 / Math.PI);
}

export function measure(folder, { band = [0.3, 3.5], far = null, periods = [16, 240], wide = 121, clip = 3 } = {}) {
  const files = readdirSync(folder).filter((f) => /^f\d+\.(png|jpg)$/.test(f)).sort();
  if (!files.length) throw new Error(`no frames in ${folder}`);
  const ext = path.extname(files[0]);
  const { w, h } = sizeOf(path.join(folder, files[0]));
  const view = path.basename(folder).replace(/-film$/, '');
  const record = JSON.parse(readFileSync(path.join(folder, '..', 'pictures.json'), 'utf8')).find((p) => p.name === view);
  const fov = record?.fov ?? 60;
  const focal = h / 2 / Math.tan((fov * Math.PI) / 360);
  const horizon = horizonRows(record?.rows ?? [0.5, 0.5, 0.5], w, h);
  const degrees = far ? far.map((km) => underFor(km, record?.eye ?? 30, record?.world ?? 6371)).sort((a, b) => a - b) : band;
  const under = degrees.map((d) => focal * Math.tan((d * Math.PI) / 180));
  const top = Math.max(0, Math.floor(Math.min(...horizon) + under[0]));
  const bottom = Math.min(h, Math.ceil(Math.max(...horizon) + under[1]) + 1);
  const rows = bottom - top;
  const raw = execFileSync('ffmpeg', ['-v', 'error', '-start_number', '0', '-i', path.join(folder, `f%04d${ext}`), '-vf', `crop=${w}:${rows}:0:${top},format=gray`, '-f', 'rawvideo', '-'], { maxBuffer: 2 ** 31 });
  const n = Math.min(files.length, Math.floor(raw.length / (w * rows)));
  const trim = Math.round(w * 0.02), cols = w - 2 * trim;
  const profiles = [];
  const mean = new Float64Array(cols);
  for (let f = 0; f < n; f++) {
    const p = new Float64Array(cols);
    for (let c = 0; c < cols; c++) {
      const x = c + trim, a = Math.round(horizon[x] + under[0]) - top, b = Math.round(horizon[x] + under[1]) - top;
      let s = 0;
      for (let y = a; y <= b; y++) s += raw[f * w * rows + y * w + x];
      p[c] = s / (b - a + 1);
    }
    const r = highPass(p, wide).map((v) => Math.max(-clip, Math.min(clip, v)));
    profiles.push(r);
    for (let c = 0; c < cols; c++) mean[c] += r[c] / n;
  }
  const step = Math.max(1, Math.floor(n / 60));
  const sums = new Map();
  let strongestFrame = 0;
  for (let f = 0; f < n; f += step) {
    const s = spectrum(profiles[f], periods[0], periods[1]);
    for (const b of s) sums.set(b.period, (sums.get(b.period) ?? 0) + (b.amplitude * b.amplitude));
    strongestFrame = Math.max(strongestFrame, Math.max(...s.map((b) => b.amplitude)));
  }
  const taken = Math.ceil(n / step);
  const perFrame = [...sums].map(([period, p]) => ({ period, amplitude: Math.sqrt(p / taken) })).sort((a, b) => b.amplitude - a.amplitude);
  const still = spectrum(mean, periods[0], periods[1]).sort((a, b) => b.amplitude - a.amplitude);
  const shifts = [];
  for (let f = 1; f < n; f++) shifts.push(shiftBetween(profiles[f - 1], profiles[f], 12));
  shifts.sort((a, b) => a - b);
  const rms = Math.sqrt(profiles.reduce((s, r) => s + r.reduce((t, v) => t + v * v, 0) / r.length, 0) / n);
  const gain = 64;
  const grey = new Uint8Array(cols * n);
  for (let f = 0; f < n; f++) for (let c = 0; c < cols; c++) grey[f * cols + c] = Math.max(0, Math.min(255, Math.round(128 + profiles[f][c] * gain)));
  const picture = `${folder.replace(/[\\/]$/, '')}-stripes.png`;
  writeFileSync(picture, png(cols, n, grey));
  const degreesPerPixel = (180 / Math.PI) / focal;
  return {
    film: folder, frames: n, size: `${w}x${h}`, bandRows: [Math.round(under[0]), Math.round(under[1])],
    rms: +rms.toFixed(3),
    peak: { period: +perFrame[0].period.toFixed(1), degrees: +(perFrame[0].period * degreesPerPixel).toFixed(2), amplitude: +perFrame[0].amplitude.toFixed(3) },
    strongestFrame: +strongestFrame.toFixed(3),
    still: { period: +still[0].period.toFixed(1), amplitude: +still[0].amplitude.toFixed(3) },
    movesPerFrame: { median: shifts[Math.floor(shifts.length / 2)] ?? 0, q10: shifts[Math.floor(shifts.length * 0.1)] ?? 0, q90: shifts[Math.floor(shifts.length * 0.9)] ?? 0 },
    picture,
  };
}

async function main() {
  const args = process.argv.slice(2);
  if (!args.length || args.includes('--help')) { console.log(usage); process.exit(args.length ? 0 : 1); }
  const opt = (name) => { const i = args.indexOf(name); if (i < 0) return null; const v = args[i + 1]; args.splice(i, 2); return v; };
  const band = opt('--band')?.split(',').map(Number) ?? [0.3, 3.5];
  const periods = opt('--periods')?.split(',').map(Number) ?? [16, 240];
  const wide = Number(opt('--wide') ?? 121);
  const far = opt('--far')?.split(',').map(Number) ?? null;
  const clip = Number(opt('--clip') ?? 3);
  const json = opt('--json');
  const all = [];
  for (const folder of args) {
    if (!existsSync(folder)) { console.log(`${folder}: not found`); continue; }
    const m = measure(path.resolve(folder), { band, far, periods, wide, clip });
    all.push(m);
    console.log(`${path.basename(folder)}: ${m.frames} frames ${m.size}, band ${m.bandRows.join('-')} px under the line; rms ${m.rms}/255; strongest period ${m.peak.period} px (${m.peak.degrees} deg) at ${m.peak.amplitude}/255 a frame (the most in one frame ${m.strongestFrame}); in the film's mean ${m.still.period} px at ${m.still.amplitude}; moves ${m.movesPerFrame.median} px a frame (10-90%: ${m.movesPerFrame.q10} to ${m.movesPerFrame.q90})`);
  }
  if (json) writeFileSync(json, JSON.stringify(all, null, 1));
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname)) await main();
