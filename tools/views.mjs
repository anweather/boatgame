#!/usr/bin/env node
// The game takes its own pictures of a list of views (T52): node tools/views.mjs <views file> <folder> runs the build with -views (ViewTaker, ViewList; the golden views' syntax), which goes to each view, holds its clock and weather, waits for the islands and far shapes, saves its own frame as a PNG and quits; --editor runs the same code in the open Editor's Play mode, so the two can be set side by side.
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, root, runGame, stopGames } from './lib/machine.mjs';
import { take as lock } from './lib/lock.mjs';
import { waitForEditors } from './lib/beside.mjs';
import { views as parseViews } from './lib/views.mjs';

const usage = `node tools/views.mjs <views file> <folder> [--editor] [--only a,b] [--keep]
    the build (node tools/build.mjs first) takes each view's picture into <folder> as <view>.png (1280x720), and
    views.txt says where each was taken from and how long it took; --editor takes them in the open Editor's Play
    mode instead, by the same code (ViewTaker); --only takes the views named; --keep leaves the folder's other files`;

export const width = 1280, height = 720;

export function onlyText(text, only) {
  if (!only) return text;
  return text.split(/\r?\n/).filter((l) => /^\s*(#|$)/.test(l) || only.includes(l.trim().split(/\s+/)[0])).join('\n') + '\n';
}

export const viewNames = (text) => parseViews(text, ['name', 'rest']).map((v) => v.name);

export async function takeViews(file, folder, { editor: inEditor = false, only = null, keep = false, timeoutMinutes = 40, before = null } = {}) {
  const out = path.resolve(folder);
  if (!keep) rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  const list = path.join(out, 'views-asked.txt');
  writeFileSync(list, onlyText(readFileSync(file, 'utf8'), only));
  await lock('views.mjs');
  const began = Date.now();
  if (inEditor) {
    const editor = await import('./lib/editor.mjs');
    await editor.ready();
    if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance != null && Sky.Instance != null', seconds: 300 });
    try {
      if (before) console.log(await editor.text(await editor.evaluate(before)));
      await editor.evaluate(`ViewTaker.Run(${JSON.stringify(list)}, ${JSON.stringify(out)}, false); return 1;`);
      await editor.until('return ViewTaker.Finished;', { seconds: timeoutMinutes * 60, every: 2000, what: 'the views taken' });
    } finally {
      await editor.stopPlay().catch(() => { });
    }
  } else {
    if (!existsSync(here.game)) throw new Error('no build: node tools/build.mjs first');
    await waitForEditors();
    const code = await runGame(['-screen-width', String(width), '-screen-height', String(height), '-screen-fullscreen', '0', '-aboard', '-views', list, out, '-logFile', path.join(out, 'game.log')], { timeoutSeconds: timeoutMinutes * 60 });
    stopGames();
    if (code !== 0) console.log(`the game ended with ${code}`);
  }
  const seconds = (Date.now() - began) / 1000;
  const said = existsSync(path.join(out, 'views.txt')) ? readFileSync(path.join(out, 'views.txt'), 'utf8') : '';
  const pictures = readdirSync(out).filter((f) => f.endsWith('.png'));
  return { folder: out, seconds, said, pictures, asked: viewNames(readFileSync(list, 'utf8')) };
}

async function main() {
  const args = process.argv.slice(2);
  if (args.length < 2 || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args.length < 2 ? 1 : 0); }
  const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : null; };
  const plain = args.filter((a, i) => !a.startsWith('--') && args[i - 1] !== '--only');
  const r = await takeViews(path.resolve(plain[0]), plain[1], { editor: args.includes('--editor'), only: flag('--only')?.split(','), keep: args.includes('--keep') });
  process.stdout.write(r.said);
  const missing = r.asked.filter((n) => !r.pictures.some((p) => p === `${n}.png` || p.startsWith(`${n}-`)));
  console.log(`${r.pictures.length} pictures in ${r.folder}, ${r.seconds.toFixed(0)} s from start to end${missing.length ? `; NOT taken: ${missing.join(', ')}` : ''}`);
  process.exit(missing.length ? 1 : 0);
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main();
