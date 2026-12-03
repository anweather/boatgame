#!/usr/bin/env node
// Films Play mode in the open Editor in a held weather (a gale, rain) from the raft or a still place, at the game's own step, with the view turning if asked, and makes an MP4 of it; for judging how a storm looks and moves.
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { take } from '../lib/lock.mjs';
import { usage, parse, holdWeather, bringStorm, film, lastFrame, ffmpegArgs, summary } from '../lib/film-weather.mjs';

const argv = process.argv.slice(2);
if (argv.length === 0 || argv[0] === '--help' || argv[0] === '-h') { console.log(usage); process.exit(argv.length ? 0 : 1); }
let o;
try { o = parse(argv); } catch (e) { console.error(e.message); console.error(usage); process.exit(1); }

const out = path.resolve(o.out);
const framesDir = path.resolve(o.frames ?? out.replace(/\.mp4$/i, '') + '-frames');
rmSync(framesDir, { recursive: true, force: true });
mkdirSync(framesDir, { recursive: true });
mkdirSync(path.dirname(out), { recursive: true });
const dir = framesDir.replace(/\\/g, '/');

try {
  await take('film-weather.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && UnityEngine.Time.time > 4f' });
  if (o.boat === 'Village canoe') {
    await editor.evaluate('CanoeYard.Instance.Load(2, 5, GameClock.World - 1e7, GameClock.World - 1e7); return 1;');
    await editor.until('foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.name == "Village canoe") return !b.Stowed; return false;', { seconds: 30, what: 'the village canoe launched' });
  }
  if (o.met !== null) {
    await editor.begun();
    await editor.evaluate('Castaway.Instance.SkipToOpenSea(); return 1;');
  }
  await editor.evaluate(holdWeather(o));
  const from = Number(await editor.evaluate('return UnityEngine.Time.time;'));
  await editor.until(`return UnityEngine.Time.time >= ${from + o.settle}f;`, { seconds: o.settle * 20 + 120, every: 500, what: 'the view settled' });
  if (o.met !== null) {
    const [coming, x, z, world, signs, km] = editor.text(await editor.evaluate(bringStorm(o), { timeoutSeconds: 600 })).split(' ');
    if (coming !== 'True') throw new Error(`no storm over the open sea past the home waters on that way (out to ${km} km) in the seed's next 48 hours of weather`);
    console.log(`a storm brought over the raft, moved out past the home waters to (${x}, ${z}), ${km} km from the home island, ${o.met} s after ${world} s of the world's clock; its signs come ${signs} min before it`);
  }
  const t0 = Date.now();
  await editor.evaluate(film(o, dir));
  await editor.until(`return System.IO.File.Exists("${lastFrame(o, dir)}");`, { seconds: o.count * 10 + 300, every: 2000, what: 'the film' });
  await editor.until('return UnityEngine.Time.captureFramerate == 0;', { seconds: 60, what: 'the step given back' });
  const measured = path.join(framesDir, 'measure.txt');
  if (o.measure && existsSync(measured)) { const lines = readFileSync(measured, 'utf8'); process.stdout.write(lines); console.log(summary(lines)); }
  console.log(`${readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length} frames in ${framesDir} (${((Date.now() - t0) / 1000).toFixed(0)} s)`);
  await editor.stopPlay();
} catch (e) { editor.fail(e); }

const made = spawnSync('ffmpeg', ffmpegArgs(o, framesDir, out), { stdio: 'inherit' });
if (made.error || made.status !== 0) { console.error(`ffmpeg failed${made.error ? `: ${made.error.message}` : ''}; the frames are in ${framesDir}`); process.exit(1); }
console.log(`${out}: ${o.every > 1 ? `${o.seconds} s of the game in ${(o.count / 30).toFixed(0)} s at 30` : `${o.seconds} s at ${o.fps}`} fps, ${(statSync(out).size / 1048576).toFixed(1)} MB`);
process.exit(0);
