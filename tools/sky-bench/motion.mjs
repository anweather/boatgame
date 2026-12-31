// The clouds in the frames just after something new comes into sight (brief 579): a quarter turn of the head in a quarter of a second, a slow steady turn, a cliff's edge that lets go of them; drawn as the game does at 60 and at 120 frames a second, and measured by motion.py against the same sky long at rest.
import { spawn, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const shore = ['--x', '0', '--z', '1100', '--eye', '12', '--pitch', '14'];
export const skies = {
  broken: { said: [...shore, '--hour', '12', '--weather', 'humidity=0.6,overcast=0.5'], quarter: 175, slow: 140, cliff: 165 },
  fair: { said: [...shore, '--hour', '10.5'], quarter: 175, slow: 125, cliff: 150 },
  low: { said: [...shore, '--hour', '17.3'], quarter: 270, slow: 235, cliff: 250 },
};
export const frames = [1, 2, 4, 8, 16, 30, 60], slowly = 20, edgeAt = 20, fov = 60;

export function takesOf(sky, rate) {
  const { said, quarter, slow, cliff } = skies[sky], quick = Math.round(rate / 4), steady = Math.round((rate * 2) / 3), still = 3, on = ['--at', rate];
  const film = (n) => ['--film', n, '--shows', frames.filter((f) => f <= n).map((f) => f - 1).join(',')];
  return {
    quarter: [...said, ...on, '--yaw', quarter - 90, '--turns', 360, '--moving', quick, '--holds', 59, '--frames', still + quick + 59, ...film(60)],
    slow: [...said, ...on, '--yaw', slow - (slowly * steady) / rate, '--turns', slowly, '--moving', steady, '--frames', still + steady, ...film(30)],
    cliff: [...said, ...on, '--yaw', cliff, '--wall', `${edgeAt - (slowly * steady) / rate},${slowly}`, '--moving', steady, '--frames', still + steady, ...film(30)],
  };
}

const drawn = (args) => new Promise((done, failed) => {
  const child = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', '--as-kept', '--fov', fov, ...args].map(String), { stdio: ['ignore', 'ignore', 'inherit'] });
  child.on('exit', (code) => (code ? failed(new Error(args.join(' '))) : done()));
});

export async function allAtOnce(jobs, most) {
  const left = [...jobs];
  await Promise.all(Array.from({ length: most }, async () => {
    while (left.length) await left.shift()();
  }));
}

async function take(folder, args) {
  const value = (name, fallback) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : fallback);
  const more = args.includes('--') ? args.slice(args.indexOf('--') + 1) : [], size = value('size', '1280x720'), rest = resolve(value('rest', folder));
  const chosen = value('only', Object.keys(skies).join(',')).split(','), rates = value('rates', '60,120').split(',').map(Number), cases = value('cases', 'quarter,slow,cliff').split(',');
  mkdirSync(folder, { recursive: true });
  mkdirSync(rest, { recursive: true });
  const jobs = [];
  for (const sky of chosen) {
    for (const what of cases) {
      const still = join(rest, `${sky}-${what}-rest.png`);
      if (!existsSync(still)) jobs.push(() => drawn([...skies[sky].said, '--yaw', skies[sky][what], '--frames', 200, '--size', size, '--out', still]));
      for (const rate of rates) jobs.push(() => drawn([...takesOf(sky, rate)[what], '--size', size, '--out', join(folder, `${sky}-${what}-${rate}.png`), ...more]));
    }
  }
  await allAtOnce(jobs, Number(value('at-once', 3)));
  const asked = { folder: resolve(folder), rest, skies: chosen, rates, cases, frames, slowly, edgeAt, fov };
  writeFileSync(join(folder, 'asked.json'), JSON.stringify(asked, null, 1) + '\n');
  return execFileSync('python3', [join(here, 'motion.py'), join(folder, 'asked.json')], { encoding: 'utf8' });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, folder, ...args] = process.argv.slice(2);
  if (what !== 'take' || !folder) {
    console.log('node tools/sky-bench/motion.mjs take <folder> [--only broken,fair,low] [--cases quarter,slow,cliff] [--rates 60,120] [--size 1280x720] [--rest <the folder of the skies at rest>] [--at-once 3] [-- anything draw takes]');
    process.exit(2);
  }
  console.log(await take(folder, args));
}
