#!/usr/bin/env node
// The shaders' forms recorded, and what making them ready ahead is worth (unity/docs/first-met.md), in a build. It starts the game, so it takes the graphics lock.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { bundleId, here, normalGame, playing, root, runGame, startGame, stopGames } from '../../lib/machine.mjs';
import { keptFolder, metaFor, newSwitches, recordedChapters, sceneCities, startIn, stopsIn } from '../../lib/firstmet.mjs';
import { chapterOf } from '../../lib/always-on.mjs';
import { joined } from '../../lib/forms-joined.mjs';
import { driverStore, driverStoreOf, restoreLeft } from '../../lib/driver-store.mjs';
import { median } from '../../lib/frames.mjs';
import { readStamp } from '../../lib/release-guards.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/forms.mjs record [--fresh] [--pass plain|new] [--only home,walk] [--scenes] [--played]     in a development build (node tools/make/build.mjs --development): home's
      views, a scripted walk at home, home in every weather, a great city from the sea, every great city stood in, the far places (the ice among them) and the gorge, once as everybody has the game and once with ${newSwitches.join(' ')}; then both joined, a file a chapter, and kept with the build's files (${keptFolder}); --only: those chapters again; --scenes: only ${sceneCities.join(', ')}, each in a scene of its own with those switches; --played: you play, and quit when done
node tools/measure/play/forms.mjs join     what was recorded on this machine joined and kept again
node tools/measure/play/forms.mjs stops [--rounds 1] [--fresh]     toward a great city, first without, then with -warm-ahead: the stops over 100 ms
node tools/measure/play/forms.mjs start [--rounds 3] [--fresh]     the seconds from the click until one can move, without and with -warm-ahead
node tools/measure/play/forms.mjs put-back                     the driver's kept shaders put back, after a --fresh run that was killed
    --fresh: the driver's kept shaders put aside before each start, as on a machine that never had the game, and put back at the end: on the Mac by this tool;
      on Windows they are the driver's own files and cleared by hand, so --fresh is refused there (one round, clearing between the two)`;
const args = process.argv.slice(2), what = args[0], has = (f) => args.includes(f);
const rounds = Number(has('--rounds') ? args[args.indexOf('--rounds') + 1] : what === 'start' ? 3 : 1);
if (!['record', 'join', 'stops', 'start', 'put-back'].includes(what) || !(rounds >= 1)) { console.log(usage); process.exit(1); }
if (['record', 'join'].includes(what) && process.platform === 'win32') { console.log('on the PC (Direct3D 11) Unity keeps no pipeline states, and the forms are recorded by their names: node tools/measure/play/forms-tour.mjs'); process.exit(1); }
if (has('--fresh') && process.platform !== 'darwin') { console.log(usage); process.exit(1); }
const kept = () => driverStoreOf(bundleId(readFileSync(path.join(root, 'unity/ProjectSettings/ProjectSettings.asset'), 'utf8')));
if (what === 'put-back') { console.log(restoreLeft(kept())); process.exit(0); }
const out = path.join(root, 'unity', 'Builds', 'forms'), size = ['-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0'];
mkdirSync(out, { recursive: true });
if (what !== 'join') await take('forms.mjs');

let store = null;

function putAside() {
  if (has('--fresh')) (store ??= driverStore(kept())).empty();
}

const sceneMinutes = 20, gorge = { name: 'gorge', in: 'places', file: '14-gorge' }, raw = path.join(out, 'made'), passes = { plain: [], new: newSwitches };

async function record() {
  if (!readStamp(here.folder)?.development) { console.log('the build is not a development build, and Unity traces shaders in no other: node tools/make/build.mjs --development'); return 1; }
  const played = has('--played'), chapters = played ? ['played'] : has('--only') ? args[args.indexOf('--only') + 1].split(',') : [...recordedChapters, gorge.name], asked = has('--pass') ? [args[args.indexOf('--pass') + 1]] : played ? ['plain'] : Object.keys(passes);
  if (asked.some((p) => !passes[p])) { console.log(usage); return 1; }
  putAside();
  if (has('--scenes')) return await scenes() ? join() : 1;
  for (const pass of asked) {
    const made = path.join(raw, pass), looked = chapters.filter((c) => !['walk', 'cities', 'played', gorge.name].includes(c));
    if (!played && !has('--only')) rmSync(made, { recursive: true, force: true });
    mkdirSync(made, { recursive: true });
    const tried = (name) => { const file = path.join(out, `${name}.txt`); copyFileSync(path.join(root, `tools/measure/land/tries/${name}-recorded.txt`), file); return ['-home-try', file]; };
    const runs = [
      ...(chapters.includes('walk') ? [['walk', tried('home'), 'walk', 'home']] : []),
      ...(looked.length ? [['views', ['-bench', path.join(out, 'record.csv'), '-bench-settle', '2', '-bench-seconds', '2'], looked.join(',')]] : []),
      ...(chapters.includes('cities') ? [['cities', tried('cities'), 'cities', 'cities']] : []),
      ...(chapters.includes(gorge.name) ? [['gorge', tried('gorge'), gorge.in, 'gorge']] : []),
      ...(played ? [['played', [], 'played']] : []),
    ];
    for (const [name, more, which, script] of runs) if (!await recorded(`${pass}-${name}`, name === gorge.name ? path.join(made, gorge.name) : made, [...passes[pass], ...more], which, script)) return 1;
    const commits = path.join(made, 'commits.json'), from = existsSync(commits) ? JSON.parse(readFileSync(commits, 'utf8')) : {};
    writeFileSync(commits, JSON.stringify({ ...from, ...Object.fromEntries(chapters.map((c) => [c, readStamp(here.folder).commit])) }, null, 1));
  }
  return played || has('--only') || has('--pass') || await scenes() ? join() : 1;
}

function asksToEnd(pid) {
  if (process.platform === 'win32') execFileSync('taskkill', ['/PID', String(pid)], { stdio: 'ignore' });
  else execFileSync('osascript', ['-l', 'JavaScript', '-e', `ObjC.import("AppKit"); $.NSRunningApplication.runningApplicationWithProcessIdentifier(${pid}).terminate`], { stdio: 'ignore' });
}

async function scenes() {
  for (const city of sceneCities) {
    const name = city.replace(':', '-'), made = path.join(raw, `scene-${name}`), log = path.join(out, `record-scene-${name}.log`), began = Date.now();
    rmSync(made, { recursive: true, force: true });
    rmSync(log, { force: true });
    mkdirSync(made, { recursive: true });
    const game = startGame(playing(normalGame, [...size, '-not', 'warm-ahead', '-city', '-city-at', city, ...newSwitches, '-city-looks', path.join(out, `looks-${name}`), '-record-forms', made, 'cities', '-logFile', log]), { saves: 'forms-record' });
    let asked = null, text = '';
    while (game.exitCode === null && game.signalCode === null && Date.now() - began < sceneMinutes * 60000) {
      await new Promise((r) => setTimeout(r, 1000));
      text = existsSync(log) ? readFileSync(log, 'utf8') : '';
      if (asked === null && /^CITY LOOKS done/m.test(text)) { asked = Date.now(); asksToEnd(game.pid); }
    }
    stopGames([game]);
    for (const l of text.split(/\r?\n/).filter((l) => /^FORMS /.test(l))) console.log(l);
    console.log(`${city}: ${(text.match(/^CITY LOOK /gm) ?? []).length} places looked at, ${((Date.now() - began) / 60000).toFixed(1)} minutes`);
    if (asked === null || !/^FORMS recorded/m.test(text) || /NOT KEPT/.test(text)) { console.log(`NOT recorded (${log})`); return false; }
    writeFileSync(path.join(made, 'commits.json'), JSON.stringify({ scene: readStamp(here.folder).commit }));
  }
  return true;
}

async function recorded(name, made, more, which, script) {
  const log = path.join(out, `record-${name}.log`), words = script ? path.join(out, `${script}.said.txt`) : null, began = Date.now();
  for (const f of [log, words].filter(Boolean)) rmSync(f, { force: true });
  const code = await runGame(playing(normalGame, [...size, '-not', 'warm-ahead', '-record-forms', made, which, '-logFile', log, ...more]), { saves: 'forms-record' });
  const text = existsSync(log) ? readFileSync(log, 'utf8') : '', told = words && existsSync(words) ? readFileSync(words, 'utf8') : '';
  for (const l of text.split(/\r?\n/).filter((l) => /^FORMS /.test(l))) console.log(l);
  for (const l of told.split('\n').filter((l) => /stood in|NOT /.test(l))) console.log(l);
  console.log(`${name}: ${((Date.now() - began) / 60000).toFixed(1)} minutes`);
  if (code === 0 && /^FORMS recorded/m.test(text) && !/NOT KEPT/.test(text) && (!words || /: ends:/.test(told) && !/NOT /.test(told))) return true;
  console.log(`NOT recorded (the game ended with ${code}; ${log})`);
  return false;
}

function join() {
  const all = Object.fromEntries(Object.keys(passes).map((pass) => {
    const folder = path.join(raw, pass), files = existsSync(folder) ? readdirSync(folder).filter((f) => f.endsWith('.forms.txt')).sort().map((f) => f.slice(0, -'.forms.txt'.length)) : [];
    const kept = (at, file, as = file) => ({ file: as, states: readFileSync(path.join(at, `${file}.graphicsstate`), 'utf8'), list: readFileSync(path.join(at, `${file}.forms.txt`), 'utf8') });
    const inGorge = path.join(folder, gorge.name), found = existsSync(inGorge) ? readdirSync(inGorge).filter((f) => f.endsWith('.forms.txt')).map((f) => kept(inGorge, f.slice(0, -'.forms.txt'.length), gorge.file)) : [];
    return [pass, [...files.map((file) => kept(folder, file)), ...found].sort((a, b) => a.file.localeCompare(b.file, 'en'))];
  }));
  const sceneOf = (city) => path.join(raw, `scene-${city.replace(':', '-')}`), inScenes = sceneCities.filter((city) => existsSync(path.join(sceneOf(city), 'commits.json'))), alone = inScenes.map((city) => { const at = sceneOf(city), file = readdirSync(at).find((f) => f.endsWith('.forms.txt')).slice(0, -'.forms.txt'.length); return { file: city, states: readFileSync(path.join(at, `${file}.graphicsstate`), 'utf8'), list: readFileSync(path.join(at, `${file}.forms.txt`), 'utf8') }; });
  const lacking = Object.entries(all).flatMap(([pass, files]) => [...recordedChapters, gorge.name].filter((c) => !files.some((f) => chapterOf(f.file) === c)).map((c) => `${pass} ${c}`));
  if (lacking.length) { console.log(`NOT kept: not recorded on this machine yet: ${lacking.join(', ')} (${raw}). What was recorded stays there: record the rest, --pass plain|new --only a,b`); return 1; }
  const commits = new Set([...Object.keys(passes).map((pass) => path.join(raw, pass)), ...inScenes.map(sceneOf)].flatMap((at) => Object.values(JSON.parse(readFileSync(path.join(at, 'commits.json'), 'utf8')))));
  for (const city of sceneCities.filter((c) => !inScenes.includes(c))) console.log(`${city} in a scene of its own: not recorded on this machine`);
  if (commits.size > 1) console.log(`recorded in builds of more than one commit: ${[...commits].join(', ')}`);
  const kind = /^# ([^,]+),/.exec(all.plain[0].list)[1], folder = `${keptFolder}/${kind}`, to = path.join(root, folder), every = joined(all.plain, all.new, alone), files = every.filter((f) => f.list);
  for (const f of every.filter((f) => !f.list)) console.log([`${f.file}: ${f.made} states the recording lacked, of ${f.forms} forms, ${f.besides.length} of them new`, ...f.besides].join('\n    '));
  mkdirSync(to, { recursive: true });
  for (const f of readdirSync(to)) rmSync(path.join(to, f), { force: true });
  const meta = (f) => { if (!existsSync(path.join(root, `${f}.meta`))) writeFileSync(path.join(root, `${f}.meta`), metaFor(f)); };
  [keptFolder, folder].forEach(meta);
  for (const f of files) {
    for (const [end, text] of [['.graphicsstate', f.states], ['.forms.txt', f.list]]) if (text) { writeFileSync(path.join(to, f.file + end), text); meta(`${folder}/${f.file}${end}`); }
    console.log(`${f.file}: ${f.forms} forms and ${f.made} states no chapter before it has`);
  }
  console.log(`kept in ${folder}: ${files.length} chapters, ${files.reduce((n, f) => n + f.forms, 0)} forms, ${files.reduce((n, f) => n + f.made, 0)} states. Commit them, build again without --development, then: node tools/check/first-met.mjs`);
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

process.exit(await { record, join, stops, start }[what]());
