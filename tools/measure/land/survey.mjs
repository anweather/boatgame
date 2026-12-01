#!/usr/bin/env node
// Island surveys (T130): node tools/measure/land/survey.mjs <folder> has the build (with the island maker's islands) fly the camera to each of IslandSurvey's stops (home, the forest island, the city nearest home, the first ten crossings), 45 degrees down, and film a 20 s drift across each island and in toward it, with --arrive first its arrival from 3 km out with every island let go (T131); then makes each film an MP4, counts its pops and the frames the island is not drawn as itself (survey.py), and lays out a contact sheet.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here } from '../../lib/machine.mjs';
import { filmsOf, takeViews } from '../../views/views.mjs';

const usage = `node tools/measure/land/survey.mjs <folder> [--only survey-00-home,...] [--seconds 20] [--arrive [20]] [--count-only] [--keep-frames]
    the build (node tools/make/build.mjs first) films each island of tools/measure/land/survey-views.txt (-made-islands) into
    <folder>: <view>-film.mp4, <view>.png (its first frame), <view>-pop1..3.jpg (its worst pops, the frame before and after),
    sheet.jpg (six frames a film), survey.json and survey.txt (a line an island: its pops and the frames not drawn as
    itself); --arrive films each island's arrival first, so many seconds in from 3 km out with every island let go, from
    before it is raised, its pops on the way in and when it is raised, built and handed over from its far shape counted
    apart; --count-only counts a take already made; the frames are deleted once counted unless --keep-frames`;

const here_ = path.dirname(fileURLToPath(import.meta.url));
export const viewsFile = path.join(here_, 'survey-views.txt');

export function withSeconds(text, seconds) {
  return text.replace(/film=[\d.]+/g, `film=${seconds}`);
}

export function withArrival(text, seconds) {
  return text.replace(/drift=1(?!,arrive)/g, `drift=1,arrive=${seconds}`);
}

function count(folder) {
  const r = spawnSync(here.python, [path.join(here_, 'survey.py'), folder], { encoding: 'utf8', maxBuffer: 1 << 26 });
  if (r.status !== 0) throw new Error(`survey.py: ${r.stderr}`);
  writeFileSync(path.join(folder, 'survey.txt'), r.stdout);
  return r.stdout;
}

async function main() {
  const args = process.argv.slice(2);
  if (!args.length || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args.length ? 0 : 1); }
  const folder = path.resolve(args[0]);
  const opt = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : null; };
  const only = opt('--only')?.split(',') ?? null;
  const seconds = Number(opt('--seconds') ?? 20);
  const ai = args.indexOf('--arrive');
  const arrive = ai < 0 ? 0 : Number(/^[\d.]+$/.test(args[ai + 1] ?? '') ? args[ai + 1] : 20);
  if (!args.includes('--count-only')) {
    mkdirSync(folder, { recursive: true });
    const file = path.join(path.dirname(folder), `${path.basename(folder)}-views.txt`);
    const views = withSeconds(readFileSync(viewsFile, 'utf8'), seconds);
    writeFileSync(file, arrive > 0 ? withArrival(views, arrive) : views);
    const took = await takeViews(file, folder, { only, game: ['-made-islands'], timeoutMinutes: 90 });
    rmSync(file, { force: true });
    console.log(`taken in ${took.seconds.toFixed(0)} s:\n${took.said.trim()}`);
    for (const line of filmsOf(folder)) console.log(line);
  }
  console.log(count(folder).trim());
  if (!args.includes('--keep-frames'))
    for (const d of readdirSync(folder).filter((f) => f.endsWith('-film') && existsSync(path.join(folder, `${f}.mp4`))))
      for (const f of readdirSync(path.join(folder, d)).filter((f) => f.endsWith('.jpg'))) rmSync(path.join(folder, d, f));
  console.log(`the films, the sheet and the counts: ${folder}`);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
