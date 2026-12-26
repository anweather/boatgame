#!/usr/bin/env node
// The film of flying: the built game played in real time by a made gamepad (a play file, HomeTried's words) and recorded off its own window by the graphics card's encoder, with the sound it makes. Each `pad record <name> <seconds>` in the play becomes <name>.mp4 beside its frame times (<name>.csv); nothing is stepped and no frame is held, so what pops in or hitches is in it. It takes the graphics lock.
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { take } from '../../lib/lock.mjs';
import { here, normalGame, playing, startGame, stopGames, toolSaves } from '../../lib/machine.mjs';

const usage = 'node tools/views/flying/film.mjs <play file> <folder> [--size 1920x1080] [--rate 60] [--minutes 8] [--hour 9] [--build <Boat.exe>] [-- <the game\'s own flags>]';
const args = process.argv.slice(2);
const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const [width, height] = flag('--size', '1920x1080').split('x');
const rate = flag('--rate', '60'), minutes = Number(flag('--minutes', '8')), hour = flag('--hour', '9');
const game = path.resolve(flag('--build', here.game));
if (args.length < 2) { console.log(usage); process.exit(1); }
const folder = path.resolve(args[1]);
mkdirSync(folder, { recursive: true });
const file = path.join(folder, 'play.txt'), log = path.join(folder, 'play.log'), said = path.join(folder, 'play.said.txt');
writeFileSync(file, readFileSync(args[0], 'utf8'));
for (const f of [log, said]) rmSync(f, { force: true });
const saves = path.join(toolSaves, 'film-flying');
rmSync(saves, { recursive: true, force: true });
mkdirSync(saves, { recursive: true });

const recordings = [];
function record(name, seconds) {
  const to = path.join(folder, `${name}-seen.mp4`);
  const grab = `gfxcapture=hwnd=${windowOf(child.pid)}:capture_cursor=0:max_framerate=${rate * 4}:width=${width}:height=${height}:resize_mode=scale`;
  const f = spawn('ffmpeg', ['-y', '-hide_banner', '-loglevel', 'verbose', '-filter_complex', grab, '-t', String(seconds), '-r', rate, '-c:v', 'h264_nvenc', '-preset', 'p5', '-rc', 'constqp', '-qp', '19', to], { stdio: ['ignore', 'ignore', 'pipe'] });
  const r = { name, to, asked: Date.now(), began: null, words: '' };
  f.stderr.on('data', (d) => { r.words += d; if (r.began === null && /Output #0/.test(r.words)) r.began = Date.now(); });
  r.done = new Promise((resolve) => f.on('exit', (code) => { r.code = code; resolve(); }));
  recordings.push(r);
}

const windowOf = (pid) => spawnSync('powershell', ['-NoProfile', '-Command', `(Get-Process -Id ${pid}).MainWindowHandle`], { encoding: 'utf8' }).stdout.trim();

await take('film.mjs');
const child = startGame(playing(normalGame, ['-aboard', '-home-try', file, '-ways', path.dirname(fileURLToPath(import.meta.url)), '-start-hour', hour, '-save-folder', saves, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0', '-popupwindow', ...own]), { game });
const began = Date.now();
let read = 0;
while (Date.now() - began < minutes * 60000 && child.exitCode === null) {
  await new Promise((r) => setTimeout(r, 50));
  const lines = existsSync(said) ? readFileSync(said, 'utf8').split('\n').slice(0, -1) : [];
  for (const l of lines.slice(read)) {
    console.log(l);
    const asked = /: RECORD (\S+) (\S+)/.exec(l);
    if (asked) record(asked[1], Number(asked[2]));
  }
  read = lines.length;
}
if (child.exitCode === null) console.log(`stopped after ${minutes} minutes`);
await Promise.all(recordings.map((r) => r.done));
stopGames([child]);
for (const r of recordings) {
  const wav = path.join(folder, `${r.name}.wav`), out = path.join(folder, `${r.name}.mp4`);
  if (r.code !== 0) { console.log(`${r.name}: not recorded: ${r.words.trim().split('\n').slice(-3).join(' | ')}`); continue; }
  const late = Math.max(0, (r.began - r.asked) / 1000).toFixed(3);
  const sound = existsSync(wav) ? ['-ss', late, '-i', wav, '-c:a', 'aac', '-b:a', '160k', '-shortest'] : [];
  const f = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', r.to, ...sound, '-c:v', 'copy', out], { encoding: 'utf8' });
  console.log(f.status === 0 ? `${out}: begun ${late} s after it was asked for${sound.length ? ', with its sound' : ', silent'}` : f.stderr);
}
for (const l of new Set((existsSync(log) ? readFileSync(log, 'utf8') : '').split('\n').filter((x) => /Exception|Error:/.test(x)))) console.log(l.trim().slice(0, 300));
