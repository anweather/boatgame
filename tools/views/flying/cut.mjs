#!/usr/bin/env node
// The takes of the film of flying (film.mjs) cut together by a list, plain cuts and nothing else: node tools/views/flying/cut.mjs <folder of takes> <out folder> writes flying-best.mp4, flying.mp4 (under 50 MB) and flying-times.txt (each cut's place in the film, and the frame times of the seconds shown).
import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const [takes, out] = process.argv.slice(2);
if (!out) { console.log('node tools/views/flying/cut.mjs <folder of takes> <out folder>'); process.exit(1); }
const list = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'cuts.txt'), 'utf8').split('\n').map((l) => l.split('#')[0].trim()).filter(Boolean).map((l) => { const [take, from, to] = l.split(/\s+/); return { take, from: Number(from), to: Number(to) }; });
const best = path.join(out, 'flying-best.mp4'), small = path.join(out, 'flying.mp4');
const ffmpeg = (args) => { const f = spawnSync('ffmpeg', ['-y', '-hide_banner', '-loglevel', 'error', ...args], { encoding: 'utf8' }); if (f.status !== 0) throw new Error(f.stderr); };
const pieces = list.map((c, i) => `[${i}:v]trim=${c.from}:${c.to},setpts=PTS-STARTPTS,fps=60[v${i}];[${i}:a]atrim=${c.from}:${c.to},asetpts=PTS-STARTPTS,afade=t=in:d=0.08,afade=t=out:st=${c.to - c.from - 0.08}:d=0.08[a${i}]`);
ffmpeg([...list.flatMap((c) => ['-i', path.join(takes, `${c.take}.mp4`)]), '-filter_complex', `${pieces.join(';')};${list.map((_, i) => `[v${i}][a${i}]`).join('')}concat=n=${list.length}:v=1:a=1[v][a]`, '-map', '[v]', '-map', '[a]', '-c:v', 'libx264', '-preset', 'medium', '-crf', '18', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '160k', '-movflags', '+faststart', best]);
const seconds = list.reduce((s, c) => s + c.to - c.from, 0), kbits = Math.floor(47.5 * 8 * 1000 / seconds) - 128, log = path.join(out, 'two-pass');
const twice = ['-i', best, '-c:v', 'libx264', '-preset', 'slow', '-b:v', `${kbits}k`, '-pix_fmt', 'yuv420p', '-passlogfile', log];
ffmpeg([...twice, '-pass', '1', '-an', '-f', 'null', '-']);
ffmpeg([...twice, '-pass', '2', '-c:a', 'aac', '-b:a', '128k', '-movflags', '+faststart', small]);
for (const end of ['-0.log', '-0.log.mbtree']) rmSync(log + end, { force: true });
const said = [];
let at = 0;
for (const c of list) {
  const rows = existsSync(path.join(takes, `${c.take}.csv`)) ? readFileSync(path.join(takes, `${c.take}.csv`), 'utf8').trim().split('\n').slice(1).map((l) => Number(l.split(',')[0])) : [];
  const took = rows.slice(1).map((t, i) => [t, (t - rows[i]) * 1000]).filter(([t]) => t >= c.from && t <= c.to);
  const by = took.map(([, ms]) => ms).sort((a, b) => a - b);
  said.push(`${at.toFixed(1)} to ${(at + c.to - c.from).toFixed(1)} s: ${c.take} ${c.from} to ${c.to}; ${(took.length / (c.to - c.from)).toFixed(0)} frames a second, middle ${by[by.length >> 1]?.toFixed(1)} ms, one in a hundred over ${by[Math.floor(by.length * 0.99)]?.toFixed(1)}, over 20 ms at ${took.filter(([, ms]) => ms > 20).map(([t, ms]) => `${(at + t - c.from).toFixed(1)} s (${ms.toFixed(0)})`).join(', ') || 'none'}`);
  at += c.to - c.from;
}
writeFileSync(path.join(out, 'flying-times.txt'), said.join('\n') + '\n');
console.log(said.join('\n'));
