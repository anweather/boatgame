#!/usr/bin/env node
// The first minutes after a start, on the built game on Windows: one of its start files is started with a save folder of its own, a scripted player stands at one place, and the frames, the threads, the card, the stops and the memory are written down a minute at a time. node first-minutes.mjs <build folder> <start file's number> <place>.isle.txt <out folder> [seconds] [-- <more switches>]; with the word read in the build folder's place it reads a run again that lies in the out folder.
import { execSync, spawn } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';

const args = process.argv.slice(2);
const more = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const [build, number, tried, folder, seconds = '345'] = args;
const out = path.resolve(folder);
const file = path.join(out, path.basename(tried)), log = path.join(out, 'game.log');

async function run() {
  if (/^(MCC|Boat\.exe)/im.test(execSync('tasklist', { encoding: 'utf8' }))) { console.log('somebody plays: not started'); process.exit(2); }

  const cmd = readdirSync(build).find((f) => f.startsWith(`${number} `) && f.endsWith('.cmd'));
  const line = readFileSync(path.join(build, cmd), 'utf8').split(/\r?\n/).find((l) => l.startsWith('start ""'));
  const words = [...line.slice(8).matchAll(/"([^"]*)"|(\S+)/g)].map((m) => m[1] ?? m[2]).slice(1);
  for (const drop of ['-save-folder', '-logFile']) words.splice(words.indexOf(drop), 2);
  const save = path.join(out, 'save');
  rmSync(save, { recursive: true, force: true });
  mkdirSync(save, { recursive: true });
  copyFileSync(tried, file);
  const given = [...words, ...(words.includes('-new-game') ? [] : ['-new-game']), '-home-try', file, '-frame-watch', '0.025', '-save-folder', save, '-logFile', log, '-screen-width', '2560', '-screen-height', '1440', '-screen-fullscreen', '0', ...more];
  writeFileSync(path.join(out, 'command.txt'), ['Boat.exe', ...given].map((w) => (/\s/.test(w) ? `"${w}"` : w)).join(' ') + '\n');
  const began = Date.now();
  const child = spawn(path.join(build, 'Boat.exe'), given, { stdio: 'ignore' });

  const watch = `$n=${child.pid}; while ($p = Get-Process -Id $n -ErrorAction SilentlyContinue) { $g = (& nvidia-smi --query-gpu=memory.used,utilization.gpu,clocks.sm --format=csv,noheader,nounits) -replace ' ',''; '{0:0.0},{1:0},{2:0},{3:0.0},{4}' -f ((Get-Date)-$p.StartTime).TotalSeconds,($p.WorkingSet64/1MB),($p.PrivateMemorySize64/1MB),$p.TotalProcessorTime.TotalSeconds,$g; Start-Sleep 5 }`;
  const watcher = spawn('powershell', ['-NoProfile', '-Command', watch], { stdio: ['ignore', 'pipe', 'ignore'] });
  let held = '';
  watcher.stdout.on('data', (d) => { held += d; });
  while (child.exitCode === null && Date.now() - began < Number(seconds) * 1000) await new Promise((r) => setTimeout(r, 1000));
  if (child.exitCode === null) { console.log(`stopped after ${seconds} s`); child.kill(); }
  await new Promise((r) => setTimeout(r, 6000));
  writeFileSync(path.join(out, 'memory.csv'), 'second,working set MB,private MB,processor s,card MB,card %,card MHz\n' + held.replace(/\r/g, ''));
}

if (build !== 'read') await run();
const said = file.replace(/\.txt$/, '.said.txt');
const told = existsSync(said) ? readFileSync(said, 'utf8').split('\n') : [];
const frames = [];
for (const l of told) {
  const m = /^([\d.]+) s,.*FPS (\S+): (\d+) frames a second, middle ([\d.]+) ms, one in a hundred over ([\d.]+) ms, the worst ([\d.]+) ms.*main thread ([\d.]+) ms, the render thread ([\d.]+) ms, the graphics card ([\d.]+) ms/.exec(l);
  if (m) frames.push({ at: +m[1], name: m[2], fps: +m[3], middle: +m[4], hundredth: +m[5], worst: +m[6], main: +m[7], render: +m[8], card: +m[9], long: /^\d+$/.test(m[2]) ? 5 : 4 });
}
const slow = [...readFileSync(log, 'utf8').matchAll(/FRAME SLOW ([\d.]+) (.*?) world=\S+ gc=(\d+) making=(\S+) real=([\d.]+)/g)].map((m) => ({ ms: m[1] * 1000, did: m[2], gc: +m[3], making: m[4], at: +m[5] }));
const kept = readFileSync(path.join(out, 'memory.csv'), 'utf8').trim().split('\n').slice(1).map((l) => l.trim().split(',').map(Number));
const mean = (all, of) => all.reduce((a, f) => a + of(f) * f.fps * f.long, 0) / all.reduce((a, f) => a + f.fps * f.long, 0);
const row = [];
for (let k = 0; k < Math.ceil(Number(seconds) / 60); k++) {
  const within = (at) => at > k * 60 && at <= (k + 1) * 60;
  const f = frames.filter((x) => within(x.at)), s = slow.filter((x) => within(x.at)), h = kept.filter((x) => within(x[0]));
  if (!f.length && !s.length) continue;
  const longest = s.reduce((a, b) => (b.ms > a.ms ? b : a), { ms: 0, at: 0 });
  const n = (v, d = 1) => v.toFixed(d);
  const paced = f.length ? `${n(f.reduce((a, x) => a + x.fps * x.long, 0) / f.reduce((a, x) => a + x.long, 0), 0)} (${Math.min(...f.map((x) => x.fps))} to ${Math.max(...f.map((x) => x.fps))}) | ${n(mean(f, (x) => x.main))} | ${n(mean(f, (x) => x.render))} | ${n(mean(f, (x) => x.card))}` : 'not asked: the place does not stand yet | | |';
  row.push(`| ${k + 1} | ${paced} | ${n(longest.ms, 0)} ms at ${n(longest.at, 0)} s | ${s.length}, ${n(s.reduce((a, x) => a + x.ms, 0) / 1000)} s | ${h.length ? `${n(h.at(-1)[2] / 1024)}, ${n(h.at(-1)[1] / 1024)}, ${n(h.at(-1)[4] / 1024)}` : ''} |`);
}
const table = ['| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |', '|---|---|---|---|---|---|---|---|', ...row].join('\n');
writeFileSync(path.join(out, 'table.md'), table + '\n');
writeFileSync(path.join(out, 'frames.csv'), 'second,frames a second,middle ms,one in a hundred ms,worst ms,main ms,render ms,card ms\n' + frames.map((f) => [f.at, f.fps, f.middle, f.hundredth, f.worst, f.main, f.render, f.card].join(',')).join('\n') + '\n');
writeFileSync(path.join(out, 'stops.csv'), 'second,ms,collections,island being made,what of ours cost most\n' + slow.map((s) => [s.at, s.ms.toFixed(0), s.gc, s.making, `"${s.did.slice(0, 400)}"`].join(',')).join('\n') + '\n');
console.log(table);
console.log(told.filter((l) => /ISLE|ends:|begins|SEEN/.test(l)).join('\n'));
process.exit(0);
