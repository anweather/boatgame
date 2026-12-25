#!/usr/bin/env node
// The game takes its own pictures of a list of views (T52): node tools/views/views.mjs <views file> <folder> runs the build with -views (ViewTaker, ViewList; the golden views' syntax), which goes to each view, holds its clock and weather, waits for the islands and far shapes, saves its own frame as a PNG (and films a view given film=<seconds>, made into an MP4 with ffmpeg) and quits; --editor runs the same code in the open Editor's Play mode, so the two can be set side by side.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { onExit } from '../lib/steps.mjs';
import { clearEditorSaves, here, root, runGame, stopGames, oldGame, playing } from '../lib/machine.mjs';
import { release as unlock, take as lock } from '../lib/lock.mjs';
import { waitForEditors } from '../lib/beside.mjs';
import { views as parseViews } from '../lib/views.mjs';

const usage = `node tools/views/views.mjs <views file> <folder> [--editor] [--only a,b] [--keep] [--size WxH] [--story-weather] [--game <arg>]...
    the build (node tools/make/build.mjs first) takes each view's picture into <folder> as <view>.png (1280x720), and
    views.txt says where each was taken from and how long it took; --editor takes them in the open Editor's Play
    mode instead, by the same code (ViewTaker); --only takes the views named; --keep leaves the folder's other files;
    --game passes an argument to the build (--game -made-islands: the island maker's islands, I07); --size another window, the pictures still scaled to 1280x720 (F36);
    the build's weather is the seed's without the story's rules (-fair-minutes 0 -fog-days 1 -showers 0), so what a view does not
    name stays as the pictures it is held to have it; --story-weather takes them as a player has it
node tools/views/views.mjs compare <folder a> <folder b> [out]
    each picture of b beside a by region (the golden views' sums, tools/check/golden.py, the horizon from pictures.json; the
    limits times the view's loose=): a line a picture, compare.json and the pictures side by side in out; exits 1 when any moved
node tools/views/views.mjs sheet <folder> <out.jpg> [title]
    a contact sheet of a take's pictures (not their -without and -outline)
A view at the place way with way=<file> (beside the views file; FilmWay) is a flight filmed 60 a second, every=4 one frame in four`;

export const width = 1280, height = 720;

const steadyWeather = [['-fair-minutes', '0'], ['-fog-days', '1'], ['-showers', '0']];

export const gameArgs = (game = [], storyWeather = false) => [...game, ...(storyWeather ? [] : steadyWeather.filter(([flag]) => !game.includes(flag)).flat())];

export function onlyText(text, only) {
  if (!only) return text;
  return text.split(/\r?\n/).filter((l) => /^\s*(#|$)/.test(l) || only.includes(l.trim().split(/\s+/)[0])).join('\n') + '\n';
}

export const waysFrom = (text, folder) => text.replace(/\bway=([^,\s]+)/g, (_, way) => `way=${path.resolve(folder, way).replaceAll('\\', '/')}`);

export const viewNames = (text) => parseViews(text, ['name', 'rest']).map((v) => v.name);

export const detailMeant = 1;

export const cloudsMeant = (platform = process.platform) => (platform === 'darwin' ? ['-clouds-light'] : []);

export function missingViews(asked, pictures, said, exists) {
  const missing = [];
  for (const view of asked) {
    const of = pictures.filter((p) => p.view === view);
    if (!of.length) { missing.push({ view, why: 'no picture in pictures.json' }); continue; }
    const gone = of.flatMap((p) => [p.file, p.without, p.outline]).filter((f) => f && !exists(f));
    if (gone.length) missing.push({ view, why: `no ${gone.join(', ')}` });
  }
  for (const m of (said ?? '').matchAll(/^(\S+): eye [^\n]*NOT all made/gm)) if (asked.includes(m[1])) missing.push({ view: m[1], why: 'taken before the far shapes or islands were all made (views.txt)' });
  return missing;
}

export function notTaken(folder, asked) {
  const listed = existsSync(path.join(folder, 'pictures.json')) ? JSON.parse(readFileSync(path.join(folder, 'pictures.json'), 'utf8')) : [];
  const said = existsSync(path.join(folder, 'views.txt')) ? readFileSync(path.join(folder, 'views.txt'), 'utf8') : '';
  return missingViews(asked, listed, said, (f) => existsSync(path.join(folder, f)));
}

export async function takeViews(file, folder, { editor: inEditor = false, only = null, keep = false, timeoutMinutes = 40, before = null, game = [], storyWeather = false, size = [width, height] } = {}) {
  const out = path.resolve(folder);
  if (!keep) rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  const list = path.join(out, 'views-asked.txt');
  writeFileSync(list, onlyText(waysFrom(readFileSync(file, 'utf8'), path.dirname(path.resolve(file))), only));
  await lock('views.mjs');
  try {
    return await takeLocked(list, out, { inEditor, timeoutMinutes, before, game: gameArgs(game, storyWeather), size });
  } finally {
    unlock();
  }
}

async function takeLocked(list, out, { inEditor, timeoutMinutes, before, game = [], size = [width, height] }) {
  const began = Date.now();
  if (inEditor) {
    const editor = await import('../lib/editor.mjs');
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    clearEditorSaves();
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance != null && SkyInScene.Handed.InScene != null', seconds: 300 });
    try {
      if (before) console.log(await editor.text(await editor.evaluate(before)));
      await editor.evaluate(`CloudsLight.Asked = ${cloudsMeant().length > 0}; ViewTaker.Run(${JSON.stringify(list)}, ${JSON.stringify(out)}, false); return 1;`);
      await editor.until('return ViewTaker.Finished;', { seconds: timeoutMinutes * 60, every: 2000, what: 'the views taken' });
    } finally {
      await editor.stopPlay().catch(() => { });
    }
  } else {
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    await waitForEditors();
    const code = await runGame(playing(oldGame, ['-screen-width', String(size[0]), '-screen-height', String(size[1]), '-screen-fullscreen', '0', '-aboard', '-detail', String(detailMeant), ...cloudsMeant(), '-views', list, out, '-logFile', path.join(out, 'game.log'), ...game]), { timeoutSeconds: timeoutMinutes * 60 });
    stopGames();
    if (code !== 0) console.log(`the game ended with ${code}`);
  }
  const seconds = (Date.now() - began) / 1000;
  const said = existsSync(path.join(out, 'views.txt')) ? readFileSync(path.join(out, 'views.txt'), 'utf8') : '';
  const pictures = readdirSync(out).filter((f) => f.endsWith('.png'));
  return { folder: out, seconds, said, pictures, asked: viewNames(readFileSync(list, 'utf8')) };
}

const py = (args) => spawnSync(here.python, [path.join(root, 'tools', 'check', 'golden.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });

export const mainPictures = (pictures) => pictures.filter((p) => !/-(without|outline)$/.test(p.name));

function jpgsOf(folder, names, into) {
  rmSync(into, { recursive: true, force: true });
  mkdirSync(into, { recursive: true });
  for (const n of names) if (existsSync(path.join(folder, `${n}.png`))) copyFileSync(path.join(folder, `${n}.png`), path.join(into, `${n}.png`));
  const j = py(['jpg', into]);
  if (j.status !== 0) throw new Error(`golden.py jpg: ${j.stderr}`);
}

export async function comparePictures(a, b, out) {
  const { limits } = await import('../lib/limits.mjs');
  const pictures = mainPictures(JSON.parse(readFileSync(path.join(b, 'pictures.json'), 'utf8')));
  const names = pictures.map((p) => p.name);
  jpgsOf(a, names, path.join(out, 'a'));
  jpgsOf(b, names, path.join(out, 'b'));
  const vj = path.join(out, 'views.json');
  writeFileSync(vj, JSON.stringify(pictures.map((p) => ({ name: p.name, horizon: p.rows[1] >= 0 && p.rows[1] <= 1 ? p.rows[1] : null, near: null })), null, 1));
  const c = py(['compare', path.join(out, 'b'), path.join(out, 'a'), out, vj]);
  if (c.status !== 0) throw new Error(`golden.py compare: ${c.stderr}`);
  const loose = Object.fromEntries(pictures.map((p) => [p.name, p.loose ?? 1]));
  const results = JSON.parse(c.stdout).map((r) => {
    if (r.missing) return { ...r, pass: false };
    const l = loose[r.name] ?? 1;
    const moved = Object.entries(r.regions).filter(([, x]) => x.mean > limits.mean * l || x.p95 > limits.p95 * l).map(([k]) => k);
    return { ...r, loose: l, pass: !moved.length, moved };
  });
  writeFileSync(path.join(out, 'compare.json'), JSON.stringify({ limits, results }, null, 1));
  return results;
}

const every = (folder, dir) => Number(new RegExp(`^${dir.replace(/-film$/, '')}\\s.*\\bevery=(\\d+)`, 'm').exec(readFileSync(path.join(folder, 'views-asked.txt'), 'utf8'))?.[1] ?? 1);

export function filmsOf(folder) {
  const made = [];
  for (const dir of readdirSync(folder).filter((f) => f.endsWith('-film'))) {
    const mp4 = path.join(folder, `${dir}.mp4`);
    const f = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(60 / every(folder, dir)), '-i', path.join(folder, dir, existsSync(path.join(folder, dir, 'f0000.png')) ? 'f%04d.png' : 'f%04d.jpg'), '-c:v', 'libx264', '-crf', '20', '-pix_fmt', 'yuv420p', mp4], { encoding: 'utf8' });
    made.push(f.status === 0 ? `${mp4}: the film at 60 frames a second` : `${dir}: no film made (${(f.stderr || f.error?.message || '').trim()})`);
  }
  return made;
}

async function main() {
  onExit('views.mjs', 'measure');
  const args = process.argv.slice(2);
  if (args[0] === 'compare') {
    const out = path.resolve(args[3] ?? path.join(args[2], 'compare'));
    const results = await comparePictures(path.resolve(args[1]), path.resolve(args[2]), out);
    for (const r of results) console.log(`${r.pass ? 'PASS ' : 'MOVED'} ${r.name}${r.loose > 1 ? ` (loose ${r.loose})` : ''}: ${r.missing ? `no ${r.missing} picture` : Object.entries(r.regions).map(([k, x]) => `${k} ${x.mean.toFixed(1)}/${x.p95.toFixed(1)}`).join(', ')}`);
    const moved = results.filter((r) => !r.pass);
    console.log(`${results.length - moved.length} of ${results.length} within the golden limits${moved.length ? `; moved: ${moved.map((r) => r.name).join(', ')}` : ''}; side by side in ${out}`);
    process.exit(moved.length ? 1 : 0);
  }
  if (args[0] === 'sheet') {
    const folder = path.resolve(args[1]);
    const names = mainPictures(JSON.parse(readFileSync(path.join(folder, 'pictures.json'), 'utf8'))).map((p) => p.name);
    const tmp = path.join(folder, 'sheet-jpgs');
    jpgsOf(folder, names, tmp);
    const s = py(['sheet', tmp, path.resolve(args[2]), args[3] ?? path.basename(folder)]);
    if (s.status !== 0) throw new Error(s.stderr);
    rmSync(tmp, { recursive: true, force: true });
    console.log(path.resolve(args[2]));
    return;
  }
  if (args.length < 2 || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args.length < 2 ? 1 : 0); }
  const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : null; };
  const plain = args.filter((a, i) => !a.startsWith('--') && args[i - 1] !== '--only' && args[i - 1] !== '--game' && args[i - 1] !== '--size');
  const game = args.flatMap((a, i) => (args[i - 1] === '--game' ? [a] : []));
  const r = await takeViews(path.resolve(plain[0]), plain[1], { editor: args.includes('--editor'), only: flag('--only')?.split(','), keep: args.includes('--keep'), game, storyWeather: args.includes('--story-weather'), size: flag('--size')?.split('x').map(Number) });
  process.stdout.write(r.said);
  for (const film of filmsOf(r.folder)) console.log(film);
  const missing = notTaken(r.folder, r.asked);
  console.log(`${r.pictures.length} pictures in ${r.folder}, ${r.seconds.toFixed(0)} s from start to end${missing.length ? `; NOT taken: ${missing.map((m) => `${m.view} (${m.why})`).join(', ')}` : ''}`);
  process.exit(missing.length ? 1 : 0);
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main();
