#!/usr/bin/env node
// The first five minutes after one can move, a line a minute, of one build or of several side by side, at home, in the castle town, in the valley and before the great fall: the game's own MINUTE and STOP lines (Play/MinutesTold, Play/StopLines) put in one table (brief 696, docs/research/speed/the-first-three-minutes/). It takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, playing, startGame } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/first-minutes.mjs <build's folder> [<another>] [--places home,castle,valley,fall] [--minutes 5] [--out <folder>] [-- <the game's own words>]
Each place of each build is started once and watched till its last minute is told; nobody touches the keyboard, and the window stays in front. Some seven minutes a place and build.`;

const everything = '-land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening'.split(' ');
export const places = {
  home: [],
  castle: ['-start-hour', '8.5', '-castle-town-start'],
  valley: ['-start-hour', '8.5', '-valley-start'],
  fall: ['-start-hour', '8.5', '-great-fall-start'],
};

const minute = /^MINUTE (\d+): ([\d.]+) pictures a second, half within ([\d.]+) ms, 99 in 100 within ([\d.]+), the longest ([\d.]+); (\d+) over \d+ ms, (\d+) over \d+; brought in ([\d.]+) ms a picture, ([\d.]+) at most; ([\d.]+) MB asked for, swept (\d+) times; ([\d.]+) cores at work; (.*)$/gm;

export const minutesIn = (log) => [...log.matchAll(minute)].map((m) => ({ minute: +m[1], rate: +m[2], half: +m[3], most: +m[4], longest: +m[5], hitches: +m[6], stops: +m[7], brought: +m[8], broughtMost: +m[9], asked: +m[10], swept: +m[11], cores: +m[12], dearest: m[13].trim() }));

export const stopsIn = (log) => [...log.matchAll(/^STOP (\d+) ms, (\d+) s after the start, (.*)$/gm)].map((m) => ({ ms: +m[1], at: +m[2], did: m[3] })).sort((a, b) => b.ms - a.ms);

export function table(runs) {
  const heads = ['place', 'build', 'min', 'a second', 'half ms', '99% ms', 'longest', '>33 ms', '>100 ms', 'brought ms', 'most', 'MB asked', 'swept', 'cores'];
  const rows = runs.flatMap((r) => (r.minutes.length ? r.minutes.map((m) => [r.place, r.build, m.minute, m.rate, m.half, m.most, m.longest, m.hitches, m.stops, m.brought, m.broughtMost, m.asked, m.swept, m.cores]) : [[r.place, r.build, 'none told']]));
  const wide = heads.map((h, k) => Math.max(h.length, ...rows.map((r) => String(r[k] ?? '').length)));
  return [heads, ...rows].map((r) => r.map((c, k) => String(c ?? '').padStart(wide[k])).join('  ')).join('\n');
}

async function watched(place, build, game, own, minutes, out) {
  const log = path.join(out, `${place}-${build}.log`), saves = path.join(out, `${place}-${build}-saves`);
  mkdirSync(saves, { recursive: true });
  const child = startGame(playing(normalGame, [...places[place], ...everything, ...own, '-save-folder', saves, '-logFile', log]), { game });
  const from = Date.now(), most = (minutes + 4) * 60000;
  let text = '';
  while (child.exitCode === null && Date.now() - from < most && minutesIn(text).length < minutes) {
    await new Promise((r) => setTimeout(r, 1000));
    text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  }
  if (child.exitCode === null) {
    const gone = new Promise((r) => child.on('exit', r));
    child.kill('SIGKILL');
    await gone;
  } else console.log(`${place} ${build}: the game ended by itself (${child.exitCode})`);
  return { place, build, minutes: minutesIn(text), stops: stopsIn(text), log };
}

async function main(args) {
  const own = args.includes('--') ? args.splice(args.indexOf('--')).slice(1) : [];
  const flag = (name, off) => { const i = args.indexOf(name); return i >= 0 ? args.splice(i, 2)[1] : off; };
  const minutes = Number(flag('--minutes', 5)), asked = flag('--places', Object.keys(places).join(',')).split(',');
  const out = path.resolve(flag('--out', path.join(tmpdir(), `first-minutes-${Date.now()}`)));
  if (args.length < 1 || !(minutes >= 1 && minutes <= 5) || asked.some((p) => !places[p])) { console.log(usage); process.exitCode = 1; return; }
  mkdirSync(out, { recursive: true });
  await take('first-minutes');
  const runs = [];
  for (const place of asked)
    for (const [k, given] of args.entries()) runs.push(await watched(place, 'ABCDEFG'[k], path.join(path.resolve(given), path.relative(here.folder, here.game)), own, minutes, out));
  const said = [...args.map((a, k) => `${'ABCDEFG'[k]} ${path.resolve(a)}`), '', table(runs), '', ...runs.flatMap((r) => [`${r.place} ${r.build}, the longest stops:`, ...r.stops.slice(0, 5).map((s) => `  ${s.ms} ms at ${s.at} s ${s.did}`), ...r.minutes.map((m) => `  minute ${m.minute}: ${m.dearest}`)])].join('\n');
  writeFileSync(path.join(out, 'first-minutes.txt'), said + '\n');
  console.log(`${said}\n\nkept in ${out}`);
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) main(process.argv.slice(2)).catch((e) => { console.log(`NOT measured: ${e.message}`); process.exit(1); });
