#!/usr/bin/env node
// The hurried passage in a build (C72's CityPassage): started with the island maker's islands on and aboard (-made-islands -aboard -passage <folder>), the raft (or with --ship the ship) jumped off the village's dock head and sailed by the tool's helm to the great city nearest home (--to <n>: the nth nearest, B365), the player sitting and sitting again after each stop, a PASSAGE line a real minute and the real minutes, the world minutes at each top, the stops and what was told at the end; --rate measures the world's speed on open sea plain and hurried at its top instead, --film films two minutes hurried through an ordinary weather's first signs (film/*.jpg, film.wav, made into passage-film.mp4); --frames <n> holds the game to n frames a second. Prints the lines. Build first (node tools/make/build.mjs). Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { startGame, stopGames, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/play/passage.mjs <folder> [--ship] [--to <n>] [--rate | --film] [--frames <n>] [--size 1920x1080] [--minutes 200] [--game <a copy of the build exe>]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const log = path.join(folder, 'passage.log');
const [width, height] = flag('--size', '1920x1080').split('x');
const minutes = Number(flag('--minutes', '200'));
const frames = flag('--frames', '');
const film = args.includes('--film');
mkdirSync(folder, { recursive: true });
rmSync(log, { force: true });
await take('passage.mjs');
const asked = ['-passage', folder, ...(args.includes('--ship') ? ['-passage-ship'] : []), ...(flag('--to', '') ? ['-passage-to', flag('--to', '')] : []), ...(args.includes('--rate') ? ['-passage-rate'] : []), ...(film ? ['-passage-film'] : []), ...(frames ? ['-passage-frames', frames] : [])];
const child = startGame(playing(oldGame, ['-made-islands', '-aboard', ...asked, '-logFile', log, '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0']), { saves: args.includes('--ship') ? 'passage-ship' : 'passage', ...(flag('--game', '') ? { game: path.resolve(flag('--game', '')) } : {}) });
const began = Date.now();
let text = '';
let shown = 0;
while (Date.now() - began < minutes * 60000) {
  await new Promise((r) => setTimeout(r, 5000));
  text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  const lines = text.split('\n').filter((l) => /PASSAGE/.test(l));
  for (const l of lines.slice(shown)) console.log(l.trim());
  shown = lines.length;
  if (/PASSAGE (done|FAILED)/.test(text) || child.exitCode !== null) break;
}
stopGames([child]);
const said = text.split('\n').filter((l) => /HURRY|Exception/.test(l));
for (const l of said) console.log(l.trim());
if (film && existsSync(path.join(folder, 'film'))) {
  const wav = path.join(folder, 'film.wav');
  const input = ['-framerate', '15', '-i', path.join(folder, 'film', '%04d.jpg'), ...(existsSync(wav) ? ['-i', wav] : [])];
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', ...input, '-c:v', 'libx264', '-pix_fmt', 'yuv420p', ...(existsSync(wav) ? ['-c:a', 'aac', '-shortest'] : []), path.join(folder, 'passage-film.mp4')], { stdio: 'inherit' });
  console.log(made.status === 0 ? `the film: ${path.join(folder, 'passage-film.mp4')} (15 pictures a real second, as played, with its sound)` : 'the film was not made (ffmpeg)');
}
if (!/PASSAGE done/.test(text)) { console.error('the passage did not end (no "PASSAGE done" line in the log)'); process.exit(1); }
