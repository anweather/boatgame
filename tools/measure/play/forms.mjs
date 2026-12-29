#!/usr/bin/env node
// The shaders' forms recorded, and what making them ready ahead is worth (unity/docs/first-met.md), in a build. It starts the game, so it takes the graphics lock.
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { bundleId, here, normalGame, playing, root, runGame, startGame, stopGames } from '../../lib/machine.mjs';
import { keptFolder, metaFor, recordedChapters, startIn, stopsIn } from '../../lib/firstmet.mjs';
import { driverStore, driverStoreOf, restoreLeft } from '../../lib/driver-store.mjs';
import { median } from '../../lib/frames.mjs';
import { readStamp } from '../../lib/release-guards.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/forms.mjs record [--only home,walk] [--played]     in a development build (node tools/make/build.mjs --development): home's
      views, a scripted walk at home, home in every weather, a great city and the far places (the ice among them), or only the chapters named (FormChapters), a file a chapter kept with the build's files (${keptFolder}); --played: you play, and quit when done
node tools/measure/play/forms.mjs stops [--rounds 1] [--fresh]     toward a great city, first without, then with -warm-ahead: the stops over 100 ms
node tools/measure/play/forms.mjs start [--rounds 3] [--fresh]     the seconds from the click until one can move, without and with -warm-ahead
node tools/measure/play/forms.mjs put-back                     the driver's kept shaders put back, after a --fresh run that was killed
    --fresh: the driver's kept shaders put aside before each start, as on a machine that never had the game, and put back at the end: on the Mac by this tool;
      on Windows they are the driver's own files and cleared by hand, so --fresh is refused there (one round, clearing between the two)`;
const args = process.argv.slice(2), what = args[0], has = (f) => args.includes(f);
const rounds = Number(has('--rounds') ? args[args.indexOf('--rounds') + 1] : what === 'start' ? 3 : 1);
if (!['record', 'stops', 'start', 'put-back'].includes(what) || !(rounds >= 1)) { console.log(usage); process.exit(1); }
if (has('--fresh') && process.platform !== 'darwin') { console.log(usage); process.exit(1); }
const kept = () => driverStoreOf(bundleId(readFileSync(path.join(root, 'unity/ProjectSettings/ProjectSettings.asset'), 'utf8')));
if (what === 'put-back') { console.log(restoreLeft(kept())); process.exit(0); }
const out = path.join(root, 'unity', 'Builds', 'forms'), size = ['-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0'];
mkdirSync(out, { recursive: true });
await take('forms.mjs');

let store = null;

function putAside() {
  if (has('--fresh')) (store ??= driverStore(kept())).empty();
}

async function record() {
  if (!readStamp(here.folder)?.development) { console.log('the build is not a development build, and Unity traces shaders in no other: node tools/make/build.mjs --development'); return 1; }
  const made = path.join(out, 'made'), played = has('--played'), chapters = played ? ['played'] : has('--only') ? args[args.indexOf('--only') + 1].split(',') : recordedChapters;
  rmSync(made, { recursive: true, force: true });
  mkdirSync(made, { recursive: true });
  const walk = path.join(out, 'walk.txt'), looked = chapters.filter((c) => c !== 'walk' && c !== 'played');
  copyFileSync(path.join(root, 'tools/measure/land/tries/home-recorded.txt'), walk);
  const runs = [
    ...(chapters.includes('walk') ? [['walk', ['-home-try', walk], 'walk']] : []),
    ...(looked.length ? [['views', ['-bench', path.join(out, 'record.csv'), '-bench-settle', '2', '-bench-seconds', '2'], looked.join(',')]] : []),
    ...(played ? [['played', [], 'played']] : []),
  ];
  for (const [name, more, which] of runs) if (!await recorded(name, made, more, which)) return 1;
  return keep(made, chapters);
}

async function recorded(name, made, more, which) {
  const log = path.join(out, `record-${name}.log`);
  rmSync(log, { force: true });
  const code = await runGame(playing(normalGame, [...size, '-not', 'warm-ahead', '-record-forms', made, which, '-logFile', log, ...more]), { saves: 'forms-record' });
  const said = existsSync(log) ? readFileSync(log, 'utf8') : '';
  for (const l of said.split(/\r?\n/).filter((l) => /^FORMS /.test(l))) console.log(l);
  if (code === 0 && /^FORMS recorded/m.test(said) && !/NOT KEPT/.test(said)) return true;
  console.log(`NOT recorded (the game ended with ${code}; ${log})`);
  return false;
}

function keep(made, chapters) {
  const lists = readdirSync(made).filter((f) => f.endsWith('.forms.txt'));
  if (lists.length !== chapters.length) { console.log(`NOT kept: ${lists.length} chapters were recorded of ${chapters.length} asked for (${made})`); return 1; }
  const kind = /^# (\S+),/.exec(readFileSync(path.join(made, lists[0]), 'utf8'))[1], folder = `${keptFolder}/${kind}`, to = path.join(root, folder);
  mkdirSync(to, { recursive: true });
  const meta = (f) => { if (!existsSync(path.join(root, `${f}.meta`))) writeFileSync(path.join(root, `${f}.meta`), metaFor(f)); };
  [keptFolder, folder].forEach(meta);
  for (const f of readdirSync(made)) { copyFileSync(path.join(made, f), path.join(to, f)); meta(`${folder}/${f}`); }
  console.log(`kept in ${folder}: ${lists.length} chapters. Commit them, build again without --development, then: node tools/check/first-met.mjs`);
  return 0;
}

const ways = [['without', ['-not', 'warm-ahead']], ['with -warm-ahead', ['-warm-ahead']]];

async function stops() {
  const found = ways.map(() => []);
  for (let r = 1; r <= rounds; r++) for (const [i, [name, more]] of ways.entries()) {
    putAside();
    const log = path.join(out, `stops-${i}-${r}.log`);
    rmSync(log, { force: true });
    const code = await runGame(playing(normalGame, [...size, '-bench', path.join(out, `stops-${i}-${r}.csv`), '-bench-views', 'fair-sea', '-bench-seconds', '5', '-bench-city', '15,8,5,2.4,1', '-bench-city-hours', '15.5,22', '-logFile', log, ...more]), { saves: 'forms-stops' });
    if (code !== 0) { console.log(`the game ended with ${code} (${log})`); return 1; }
    const text = readFileSync(log, 'utf8'), s = stopsIn(text);
    found[i].push(s);
    console.log(`round ${r}, ${name}: ${s.count} stops, ${s.all} ms in all, the longest ${s.longest} ms`);
    for (const l of text.split(/\r?\n/).filter((l) => /^(STOP|WARM AHEAD) /.test(l))) console.log(`    ${l.slice(0, 400)}`);
  }
  for (const [i, [name]] of ways.entries()) console.log(`${name}: ${median(found[i].map((s) => s.count))} stops, ${median(found[i].map((s) => s.all))} ms in all, the longest ${median(found[i].map((s) => s.longest))} ms (the medians of ${rounds})`);
  return 0;
}

async function oneStart(log, more) {
  rmSync(log, { force: true });
  const game = startGame(playing(normalGame, [...size, '-logFile', log, ...more]), { saves: 'forms-start' }), began = Date.now();
  let took = null;
  while (took === null && game.exitCode === null && Date.now() - began < 300000) {
    await new Promise((r) => setTimeout(r, 1000));
    took = existsSync(log) ? startIn(readFileSync(log, 'utf8')) : null;
  }
  stopGames([game]);
  return took;
}

async function start() {
  const took = ways.map(() => []);
  for (let r = 1; r <= rounds; r++) for (const i of r % 2 ? [0, 1] : [1, 0]) {
    putAside();
    const log = path.join(out, `start-${i}-${r}.log`), s = await oneStart(log, ways[i][1]);
    if (s === null) { console.log(`no "START one can move" line in five minutes (${log})`); return 1; }
    took[i].push(s);
    console.log(`round ${r}, ${ways[i][0]}: ${s} s`);
  }
  console.log(ways.map(([name], i) => `${name} ${median(took[i]).toFixed(1)} s`).join(', '));
  return 0;
}

process.exit(await { record, stops, start }[what]());
