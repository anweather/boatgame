// Makes the page's sounds (page/sounds.js) from the game's own: node make-sounds.mjs <folder of render -sound-2> <folder of render>. The wind levelled and its gusts kept apart as one loudness for both ears, the surf cut to whole waves, each loop's end faded into its start, the bell as it is and with a brighter strike; all as WAVs in base64, so the page opens from any folder.
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const [newer, asNow] = process.argv.slice(2);
const Rate = 22050, EnvelopeRate = 10, WindSeconds = 42, SurfSeconds = 36;

function read(file) {
  const b = readFileSync(file);
  if (b.readUInt32LE(24) !== Rate || b.readUInt16LE(22) !== 1) throw new Error(`${file} is not one channel at ${Rate}`);
  const at = b.indexOf('data', 12, 'latin1') + 8;
  return Float32Array.from({ length: (b.length - at) >> 1 }, (_, i) => b.readInt16LE(at + 2 * i) / 32768);
}

function looped(x, seconds, fade) {
  const n = seconds * Rate, f = fade * Rate, y = x.slice(0, n);
  for (let i = 0; i < f; i++) {
    const a = (i / f) * Math.PI * 0.5;
    y[i] = x[i] * Math.sin(a) + x[n + i] * Math.cos(a);
  }
  return y;
}

function loudness(x) {
  const n = Math.round((x.length / Rate) * EnvelopeRate), half = Rate / 2;
  return Array.from({ length: n }, (_, k) => {
    let sum = 0, weight = 0;
    for (let i = -half; i < half; i += 3) {
      const v = x[(Math.round((k * Rate) / EnvelopeRate) + i + x.length) % x.length], w = 0.5 + 0.5 * Math.cos((Math.PI * i) / half);
      sum += w * v * v;
      weight += w;
    }
    return Math.sqrt(sum / weight);
  });
}

const eased = (env, t) => {
  const p = t * EnvelopeRate, i = Math.floor(p), u = p - i;
  return env[i % env.length] * (1 - u) + env[(i + 1) % env.length] * u;
};

function peaked(x, top) {
  const most = x.reduce((m, v) => Math.max(m, Math.abs(v)), 0);
  return x.map((v) => (v * top) / most);
}

function wav(x) {
  const b = Buffer.alloc(44 + 2 * x.length);
  b.write('RIFF', 0); b.writeUInt32LE(36 + 2 * x.length, 4); b.write('WAVEfmt ', 8); b.writeUInt32LE(16, 16);
  b.writeUInt16LE(1, 20); b.writeUInt16LE(1, 22); b.writeUInt32LE(Rate, 24); b.writeUInt32LE(2 * Rate, 28);
  b.writeUInt16LE(2, 32); b.writeUInt16LE(16, 34); b.write('data', 36); b.writeUInt32LE(2 * x.length, 40);
  x.forEach((v, i) => b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, v)) * 32767), 44 + 2 * i));
  return b.toString('base64');
}

function brighter(bell) {
  const y = bell.slice(), start = bell.findIndex((v) => Math.abs(v) > 0.02);
  const rings = [[4300, 0.12, 0.16], [5700, 0.1, 0.11], [7400, 0.08, 0.07], [9100, 0.05, 0.05]];
  for (let i = start; i < y.length; i++) {
    const t = (i - start) / Rate, rise = Math.min(1, t / 0.0015);
    for (const [hz, loud, dies] of rings) y[i] += rise * loud * Math.exp(-t / dies) * Math.sin(2 * Math.PI * hz * t);
  }
  return y;
}

const wind = looped(read(path.join(newer, 'wind-breeze.wav')), WindSeconds, 2);
const env = loudness(wind), mean = Math.sqrt(env.reduce((s, v) => s + v * v, 0) / env.length);
const level = wind.map((v, i) => v / eased(env, i / Rate));
const surf = looped(read(path.join(asNow, 'surf-swell.wav')), SurfSeconds, 1);
const bell = read(path.join(asNow, 'asked-bell-rung.wav'));
const made = {
  gustsPerSecond: EnvelopeRate,
  gusts: env.map((v) => Number((v / mean).toFixed(3))),
  wind: wav(peaked(level, 0.95)),
  surf: wav(peaked(surf, 0.9)),
  bell: wav(peaked(bell, 0.8)),
  brightBell: wav(peaked(brighter(bell), 0.8)),
};
const out = path.join(path.dirname(fileURLToPath(import.meta.url)), 'page', 'sounds.js');
writeFileSync(out, `// The game's own sounds, made by ../make-sounds.mjs: not by hand.\nwindow.Sounds = ${JSON.stringify(made)};\n`);
console.log(`${out}: ${(readFileSync(out).length / 1e6).toFixed(1)} MB`);
