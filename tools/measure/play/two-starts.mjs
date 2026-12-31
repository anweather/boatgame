#!/usr/bin/env node
// How long one waits from the click until one can move, until home stands and until nothing more is worked out, for two builds side by side: each started twice, first with nothing of its own kept on the disk and then with what the first start kept (brief 655, docs/research/speed/from-click-to-beach/); with --from-save, until one is where one was saved (brief 661, docs/research/speed/saved-game-start/).
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdtempSync, readFileSync, readdirSync, renameSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, playing, startGame } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';
import { cacheOf } from '../../make/island-files.mjs';

const usage = `node tools/measure/play/two-starts.mjs <build's folder> <other build's folder> [--seconds 150] [--from-save <a folder with a save in it>] [-- <the game's own words>]
What a build had kept beside it (IslandCache) is set aside for the while and put back; the files that came with a build stay, as a player has them.
With --from-save each start goes on from a copy of that folder's save; the folder itself is only read.`;

export const marks = [
  ['the log begins', /\S/],
  ['one can move', /^START one can move/m],
  ['home stands', /^ISLAND RAISED High/m],
  ["the village's people live", /^PEOPLE /m],
  ["the ask board's sea is read", /^TRADE the sea/m],
  ['the shaders are made ready', /^WARM AHEAD .*done/m],
  ["the village's shade is known", /^SHADE of the village: what the sun meets first is known/m],
];

export const savedMarks = [
  ['the save is read', /^SAVE opens where one was|^SAVE not opened where one was|^SAVE loaded/m],
  ['one is put where one was', /^SAVE patches read for/m],
  ['held there until the land stood', /^SAVE held [\d.]+ s/m],
];

export const saveIn = (names) => names.some((n) => /^(save|kept|before)(\.\d)?\.(json|bak)$/.test(n));

export function metIn(text, seconds, met = {}) {
  for (const [name, says] of [...marks, ...savedMarks]) if (met[name] === undefined && says.test(text)) met[name] = seconds;
  return met;
}

export const partsOf = (text) => /^START one can move [\d.]+ s after the click: (.*)$/m.exec(text)?.[1]?.trim() ?? null;

export function table(runs, fromSave = false) {
  const named = [...(fromSave ? [...savedMarks, ...marks] : marks).map(([name]) => name), 'work of one core until the end'];
  const wide = Math.max(...named.map((n) => n.length)), each = Math.max(12, ...runs.map((r) => r.name.length + 2));
  const cell = (r, n) => (r.met[n] === undefined ? 'never' : `${r.met[n].toFixed(1)} s`).padStart(each);
  return [' '.repeat(wide) + runs.map((r) => r.name.padStart(each)).join(''), ...named.map((n) => n.padEnd(wide) + runs.map((r) => cell(r, n)).join(''))].join('\n');
}

function coreSeconds(pid) {
  try {
    if (process.platform === 'win32') return Number(execFileSync('powershell', ['-NoProfile', '-Command', `[string]::Format([cultureinfo]::InvariantCulture, '{0:0.0}', (Get-Process -Id ${pid}).TotalProcessorTime.TotalSeconds)`], { encoding: 'utf8' }));
    const [seconds, minutes, hours = 0] = execFileSync('ps', ['-o', 'time=', '-p', String(pid)], { encoding: 'utf8' }).trim().split(':').reverse().map(Number);
    return seconds + 60 * minutes + 3600 * hours;
  } catch { return undefined; }
}

async function started(name, exe, own, seconds, folder, save) {
  const said = name.replace(/\W+/g, '-'), log = path.join(folder, `${said}.log`), saves = path.join(folder, `${said}-saves`);
  if (save) cpSync(save, saves, { recursive: true });
  const going = save ? ['-continue', '-save-folder', saves] : [], from = Date.now();
  const game = startGame(playing(normalGame, [...own, ...going, '-logFile', log]), { game: exe });
  const met = {};
  let text = '';
  while ((Date.now() - from) / 1000 < seconds && game.exitCode === null) {
    await new Promise((r) => setTimeout(r, 200));
    text = existsSync(log) ? readFileSync(log, 'utf8') : '';
    metIn(text, (Date.now() - from) / 1000, met);
  }
  const ended = game.exitCode;
  met['work of one core until the end'] = coreSeconds(game.pid);
  if (ended === null) {
    const gone = new Promise((r) => game.on('exit', r));
    game.kill('SIGKILL');
    await gone;
  } else console.log(`${name}: the game ended by itself (${ended})`);
  console.log(`${name}: ${partsOf(text) ?? 'nobody could move'}; ${(text.match(/^STOP /gm) ?? []).length} stops, ${(text.match(/^\w*Exception/gm) ?? []).length} exceptions; ${log}`);
  return { name, met };
}

async function main(args) {
  const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const at = args.indexOf('--seconds'), seconds = at >= 0 ? Number(args.splice(at, 2)[1]) : 150;
  const saved = args.indexOf('--from-save'), save = saved >= 0 ? path.resolve(args.splice(saved, 2)[1] ?? '') : null;
  if (save && !(existsSync(save) && saveIn(readdirSync(save)))) throw new Error(`no save in ${save}`);
  if (args.length !== 2 || !(seconds > 0)) { console.log(usage); process.exitCode = 1; return; }
  await take('two-starts');
  const folder = mkdtempSync(path.join(tmpdir(), 'two-starts-')), runs = [];
  for (const [which, given] of args.entries()) {
    const build = path.resolve(given), exe = path.join(build, path.relative(here.folder, here.game));
    const kept = path.dirname(cacheOf(build)), aside = `${kept}.aside`;
    if (existsSync(aside)) throw new Error(`${aside} is left from a run that was cut short: put it back as ${kept} or take it away`);
    if (existsSync(kept)) renameSync(kept, aside);
    try {
      for (const turn of ['first', 'second']) runs.push(await started(`${'AB'[which]} ${turn}`, exe, own, seconds, folder, save));
    } finally {
      rmSync(kept, { recursive: true, force: true });
      if (existsSync(aside)) renameSync(aside, kept);
    }
  }
  console.log(`\nA ${path.resolve(args[0])}\nB ${path.resolve(args[1])}\nseconds after the click; each start watched for ${seconds} s\n\n${table(runs, !!save)}`);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(`NOT measured: ${e.message}`); process.exit(1); });
