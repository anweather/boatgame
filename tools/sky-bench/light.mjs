// The clouds' cost and their look, held side by side from one version of the sky's shaders to the next (#1647): ten views drawn by the sky bench, each with the steps and the texture reads a ray takes, then two versions compared picture by picture. Usage: node tools/sky-bench/light.mjs take <folder> [--shaders <a checkout's Sky/Shaders>] [--only a,b] [--no-pictures] [-- <more for every draw>]; node tools/sky-bench/light.mjs time <folder> [--card] [--beside <commit or folder>] [--only a,b] [--size 1280x720]; node tools/sky-bench/light.mjs against <before> <after> [sheet.jpg]; more in README.md.
import { spawn, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { availableParallelism } from 'node:os';
import { cardTaken } from '../bench-card/machine.mjs';
import { timeTable } from '../bench-card/time.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const every = 'all';
const sea = '--x 455.7 --z 372.2', home = '--x 2469.2 --z 691.1', out = '--x 3122.5 --z 794.6';

export const views = {
  'all-noon': `--hour 12 ${sea} --yaw 81 --pitch 12 --weather humidity=0.5,overcast=0.2 --looks ${every}`,
  'all-sunset': `--hour 17.6 ${home} --yaw sun --pitch 10 --weather humidity=0.6,overcast=0.3 --looks ${every}`,
  'all-overcast': `--hour 12 ${home} --yaw 0 --pitch 12 --weather humidity=0.5,overcast=0.6 --looks ${every}`,
  'all-above': `--hour 17.55 ${out} --eye 6000 --yaw sun --pitch -10 --fov 70 --weather humidity=0.8,overcast=0.25 --looks ${every}`,
  storm: `--hour 12 ${home} --yaw 0 --pitch 12 --weather humidity=0.8,storm=0.8,size=0.8,tops=0.8,overcast=0.6`,
  'noon-off': `--hour 12 ${sea} --yaw 81 --pitch 12 --weather humidity=0.5,overcast=0.2`,
  'night-off': `--hour 23 ${home} --yaw 90 --pitch 15 --month 0.03 --weather humidity=0.6,overcast=0.3`,
  dusk: `--hour 18.138 ${home} --yaw sun --pitch 12 --weather humidity=0.6,overcast=0.3 --looks ${every}`,
  'sunset-off': `--hour 17.6 ${home} --yaw sun --pitch 10 --weather humidity=0.6,overcast=0.3`,
  'storm-all': `--hour 12 ${home} --yaw 0 --pitch 12 --weather humidity=0.8,storm=0.8,size=0.8,tops=0.8,overcast=0.6 --looks ${every}`,
};

function value(args, name, fallback) {
  const i = args.indexOf(`--${name}`);
  return i >= 0 ? args[i + 1] : fallback;
}

function run(args, env) {
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', ...args], { env });
    let said = '';
    p.stdout.on('data', (d) => (said += d));
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (code) => (code === 0 ? done(said) : failed(new Error(`${args.join(' ')}: ${said}`))));
  });
}

async function take(args) {
  const split = args.indexOf('--');
  const more = split >= 0 ? args.slice(split + 1) : [];
  const own = split >= 0 ? args.slice(0, split) : args;
  const folder = resolve(own[0]);
  mkdirSync(folder, { recursive: true });
  const only = value(own, 'only', Object.keys(views).join(',')).split(',');
  const shaders = value(own, 'shaders');
  const base = { ...process.env, SKY_BENCH_INPUTS: process.env.SKY_BENCH_INPUTS ?? join(here, 'build', 'inputs'), LP_NUM_THREADS: '1', ...(shaders ? { SKY_BENCH_SHADERS: resolve(shaders) } : {}) };
  const kept = join(folder, 'counts.json');
  const counts = existsSync(kept) ? JSON.parse(readFileSync(kept, 'utf8')) : {};
  const jobs = only.flatMap((name) => {
    const words = [...views[name].split(' '), '--size', '1280x720', ...more];
    const count = async () => {
      const said = await run([...words, '--count', '--run', `${name}-count`], { ...base, SKY_BENCH_BUILD: join(folder, 'build', `${name}-count`) });
      counts[name] = JSON.parse(said.trim().split('\n').pop());
    };
    const picture = () => run([...words, '--out', join(folder, `${name}.png`)], { ...base, SKY_BENCH_BUILD: join(folder, 'build', name) });
    return own.includes('--no-pictures') ? [count] : [async () => { await count(); await picture(); }];
  });
  const working = Array.from({ length: Math.max(1, availableParallelism()) }, async () => {
    for (let job = jobs.shift(); job; job = jobs.shift()) await job();
  });
  await Promise.all(working);
  writeFileSync(kept, JSON.stringify(counts, null, 1) + '\n');
  return counts;
}

async function time(args) {
  const [folder, ...own] = await cardTaken(args, 'light'), beside = value(own, 'beside'), rows = {};
  mkdirSync(resolve(folder), { recursive: true });
  for (const name of value(own, 'only', Object.keys(views).join(',')).split(',')) {
    if (!views[name]) throw new Error(`no view ${name}: one of ${Object.keys(views).join(', ')}`);
    const out = join(resolve(folder), `${name}.png`);
    await run([...views[name].split(' '), '--size', value(own, 'size', '1280x720'), '--time', ...(beside ? ['--beside', beside] : []), '--out', out], process.env);
    const { time: taken, moved } = JSON.parse(readFileSync(out.replace(/\.png$/, '.json'), 'utf8'));
    rows[name] = { ...taken, moved };
    console.error(`light: ${name} timed`);
  }
  writeFileSync(join(resolve(folder), 'times.json'), JSON.stringify(rows, null, 1) + '\n');
  return timeTable(rows);
}

export function table(before, after) {
  const n = (v) => Math.round(v);
  const lines = ['| view | steps a ray, mean (worst) | looks at the cloud, mean (worst) | texture reads of the march, mean (worst) | of the whole trace |', '|---|---|---|---|---|'];
  for (const name of Object.keys(views)) {
    if (!after[name]) continue;
    const cell = (k) => {
      const b = before?.[name]?.[k], a = after[name][k];
      return `${b ? `${n(b.mean)} (${n(b.worst)}) to ` : ''}${n(a.mean)} (${n(a.worst)})`;
    };
    lines.push(`| ${name} | ${cell('steps')} | ${cell('looks')} | ${cell('cloudReads')} | ${cell('reads')} |`);
  }
  return lines.join('\n');
}

const [what, ...rest] = process.argv.slice(2);
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (what === 'take') console.log(table(null, await take(rest)));
  else if (what === 'time') console.log(await time(rest));
  else if (what === 'against') {
    const [before, after, sheet] = rest;
    const read = (f) => JSON.parse(readFileSync(join(f, 'counts.json'), 'utf8'));
    console.log(table(read(before), read(after)));
    process.stdout.write(execFileSync('python3', [join(here, 'light.py'), before, after, sheet ?? '', ...Object.keys(views)], { encoding: 'utf8' }));
  } else {
    console.log('usage: light.mjs take <folder> [--shaders <folder>] [--only a,b] [--no-pictures] | time <folder> [--card] [--beside <commit or folder>] [--only a,b] [--size 1280x720] | against <before> <after> [sheet.jpg]');
    process.exit(2);
  }
}
