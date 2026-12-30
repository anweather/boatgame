#!/usr/bin/env node
// Five places with many people, timed on the card in a build, before and after (#607): a coast village at supper and in rain, the castle town's market, a great city's market at noon, home in the evening; each by PeopleTried (-people-try), its frame's time, Unity's own counts, its draws by kind and a picture in a folder of its own, and a table at the end. Build first (node tools/make/build.mjs) and write the village's file (node tools/make/town.mjs file coastal-village); how the older build is made: docs/research/speed/people-draws/README.md.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { runGame, oldGame, playing, here } from '../lib/machine.mjs';
import { take } from '../lib/lock.mjs';

export const places = {
  supper: { at: 'town:259.63,5.6,220.55:-0.63,-0.7,-3.55', flags: ['-town', 'coastal-village', '-town-start', '-start-hour', '18.6'] },
  rain: { at: 'town:259.63,5.6,220.55:-0.63,-0.7,-3.55', flags: ['-town', 'coastal-village', '-town-start', '-start-hour', '18.6', '-town-storm', '1@0:1'] },
  castle: { at: 'castle:173.5,37.4,15.6:0,-0.6,-9', flags: ['-castle-town', '-made-islands', '-people', '-start-hour', '11'] },
  city: { at: 'city:343.5,13.6,-432.3:-7.8,-0.6,4.5', flags: ['-city', '-city-at', 'chalk:6', '-start-hour', '12'] },
  home: { at: 'world:100,5.2,308:4.5,-0.6,7.8', flags: ['-people', '-home-village-made', '-start-hour', '19'] },
};

const usage = 'node tools/people-draws/pc.mjs <folder> [--before <the older build\'s game>] [--only supper,castle] [--size 2560x1440]';

export function readSaid(text) {
  const n = (of) => Number(of?.[1] ?? NaN);
  return { middle: n(/middle ([\d.]+) ms/.exec(text)), late: n(/hundred over ([\d.]+) ms/.exec(text)), draws: n(/DRAWS (\d+) counted/.exec(text)), people: [...text.matchAll(/^\s+(people[^\d]*|villagers|what [^\d]*|rain cloaks) (\d+) \(/gm)].reduce((t, m) => t + Number(m[2]), 0) };
}

async function main(args) {
  const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
  if (!args[0] || args[0].startsWith('-')) { console.log(usage); return 1; }
  const folder = path.resolve(args[0]), [width, height] = flag('--size', '2560x1440').split('x'), only = flag('--only', Object.keys(places).join(',')).split(','), before = flag('--before', null);
  await take('people-draws/pc.mjs');
  const rows = [];
  for (const name of only)
    for (const [which, game] of [...(before ? [['before', path.resolve(before)]] : []), ['now', here.game]]) {
      const into = path.join(folder, `${name}-${which}`), said = path.join(into, 'said.txt');
      mkdirSync(into, { recursive: true });
      rmSync(said, { force: true });
      await runGame([...playing(oldGame, [...places[name].flags, '-city-clothes', '-people-try', `${into}@${places[name].at}`], []), '-screen-width', width, '-screen-height', height, '-logFile', path.join(into, 'game.log')], { timeoutSeconds: 420, game });
      const text = existsSync(said) ? readFileSync(said, 'utf8') : 'nothing said';
      rows.push([name, which, readSaid(text)]);
      if (!/middle/.test(text)) console.log(`${name}, ${which}: ${text.trim()} (${path.join(into, 'game.log')})`);
    }
  console.log('place      build    middle ms   1 in 100 ms   all draws   of people');
  for (const [name, which, r] of rows) console.log(`${name.padEnd(10)} ${which.padEnd(8)} ${String(r.middle).padStart(9)} ${String(r.late).padStart(13)} ${String(r.draws).padStart(11)} ${String(r.people).padStart(11)}`);
  return rows.every(([, , r]) => r.middle > 0) ? 0 : 1;
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(import.meta.filename)) process.exit(await main(process.argv.slice(2)));
