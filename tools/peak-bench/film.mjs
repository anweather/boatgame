#!/usr/bin/env node
// The last basket out of the cloud as a film (brief 411): node tools/peak-bench/film.mjs <folder of ride.mjs's pictures> <film.mp4> [--hour 11.2] [--base 1500]. Lays one's shadow over every picture where it stands at that height (cloud-peak ghost, the game's own sums; built with dotnet build core/Experiments/CloudPeak -c Release -o <bin>, named with --bin), and joins them at their own times: between two pictures the film is made up, faded in the grey and moved in the clear. Pictures at whole steps are needed: every 4 s to -10, every second to 0, every half to the end; the laid-over ones stay in <folder>/laid.
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { Out, Pace, looks } from './ride.mjs';

const [, , folder, film, ...args] = process.argv;
const value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const [wide, high] = value('size', '640x360').split('x').map(Number), base = value('base', '1500'), hour = value('hour', '11.2'), bin = value('bin', 'core/Experiments/CloudPeak/bin/film');
const named = (seconds) => `ride${String(Math.round((seconds + 100) * 10)).padStart(4, '0')}.png`;
const ffmpeg = (...a) => execFileSync('ffmpeg', ['-y', '-loglevel', 'error', ...a]);
const laid = join(resolve(folder), 'laid'), work = mkdtempSync(join(tmpdir(), 'film-'));
mkdirSync(laid, { recursive: true });

function lay(seconds) {
  const from = join(resolve(folder), named(seconds)), to = join(laid, named(seconds));
  if (seconds < -12 || seconds > 0) return copyFileSync(from, to);
  const { yaw, pitch } = looks(seconds), ghost = join(work, 'ghost.raw');
  execFileSync('dotnet', [join(resolve(bin), 'cloud-peak.dll'), 'ghost', ghost, wide, high, 70, yaw, pitch, hour, Out + seconds * Pace, base].map(String));
  ffmpeg('-i', from, '-f', 'rawvideo', '-pix_fmt', 'rgba', '-s', `${wide}x${high}`, '-i', ghost, '-filter_complex', '[0]format=gbrp[b];[b][1]overlay=format=gbrp:alpha=premultiplied', '-frames:v', '1', to);
}

const parts = [[-30, -10, 4, 'blend'], [-10, 0, 1, 'blend'], [0, 15, 0.5, 'mci']];
for (const seconds of new Set(parts.flatMap(([from, to, step]) => Array.from({ length: Math.round((to - from) / step) + 1 }, (_, k) => from + k * step)))) lay(seconds);
const list = parts.map(([from, to, step, how], n) => {
  const count = Math.round((to - from) / step) + 1, own = join(work, `part${n}`), out = join(work, `part${n}.mp4`);
  mkdirSync(own);
  for (let k = 0; k <= count; k++) copyFileSync(join(laid, named(Math.min(to, from + k * step))), join(own, `${String(k).padStart(3, '0')}.png`));
  ffmpeg('-framerate', String(1 / step), '-i', join(own, '%03d.png'), '-vf', `minterpolate=fps=24:mi_mode=${how}:scd=none`, '-t', String(to - from), '-c:v', 'libx264', '-crf', '16', '-pix_fmt', 'yuv420p', out);
  return `file '${out}'`;
});
writeFileSync(join(work, 'list.txt'), `${list.join('\n')}\n`);
ffmpeg('-f', 'concat', '-safe', '0', '-i', join(work, 'list.txt'), '-c:v', 'libx264', '-crf', '21', '-preset', 'slow', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', resolve(film));
