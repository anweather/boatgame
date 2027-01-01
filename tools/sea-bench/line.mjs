// What the horizon's guards ask of the sea (never one flat patch, no block on the line, by night no brighter than the sky it mirrors), asked of the sea bench's own pictures by the guards' own sums, so that it can be held with no Unity: node tools/sea-bench/line.mjs <folder> [--only sunset,moon-0000] [--set-of evening,night] [--part 0/2] [--size 1280x720] [--at-once 3] [--foam-seconds 20] [--judge] [--views aloft-views.txt] (line-views.txt; --judge measures what is drawn already). SEA_BENCH_SHADERS and SEA_BENCH_BUILD draw another checkout's sea.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { cpus } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { farBandExcused, judge } from '../check/guards/horizon-rules.mjs';

const here = dirname(fileURLToPath(import.meta.url)), rad = (d) => (d * Math.PI) / 180;
export const WorldKm = 2000, Fov = 60;

export function viewsOf(text) {
  return text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
    const [name, set, hour, eye, yaw, weather, month] = l.trim().split(/\s+/).map((x) => (x === '-' ? '' : x));
    return { name, set, hour, eye: Number(eye), yaw, weather, month };
  });
}

export function rowsOf(eye, aspect, worldKm = WorldKm, fov = Fov) {
  const radius = worldKm * 1000, dip = Math.tan(Math.acos(radius / (radius + eye))), half = Math.tan(rad(fov) / 2);
  const row = (across) => 0.5 + (dip * Math.hypot(1, across * half * aspect)) / (2 * half);
  return [row(-1), row(0), row(1)];
}

export function seenAt(way, yaw, aspect, fov = Fov) {
  const s = Math.sin(rad(yaw)), c = Math.cos(rad(yaw)), ahead = way[0] * s + way[2] * c, half = Math.tan(rad(fov) / 2);
  return ahead <= 0 ? null : [0.5 + (way[0] * c - way[2] * s) / ahead / (2 * half * aspect), 0.5 - way[1] / ahead / (2 * half)];
}

export function itemOf(view, report, file) {
  const [w, h] = report.view.size, sun = report.light.trueSun;
  return { name: view.name, view: view.name, file, layer: 'all', fov: Fov, eye: view.eye, world: WorldKm, sun: sun[1], rows: rowsOf(view.eye, w / h), sunAt: seenAt(report.light.sunWay, report.view.yaw, w / h),
    farBand: [farBandExcused.to, farBandExcused.past, farBandExcused.sunPast], landSame: 3 };
}

export function roundsOf(views) {
  const laid = new Set(), first = [], rest = [];
  for (const v of views) (laid.has(`${v.hour} ${v.weather}`) ? rest : first).push(v) && laid.add(`${v.hour} ${v.weather}`);
  return [first.splice(0, 1), first, rest].filter((r) => r.length);
}

const measured = (folder, items) => {
  const asked = join(folder, 'line-items.json'), out = join(folder, 'line-measures.json');
  writeFileSync(asked, JSON.stringify(items, null, 1));
  execFileSync('python3', [join(here, '../check/guards/horizon_rules.py'), 'measure', asked, out]);
  return JSON.parse(readFileSync(out, 'utf8'));
};

const shown = (rule) => (rule ? `${rule.pass ? '' : 'FAIL '}${rule.value.toFixed(2)}` : '-');

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const own = process.argv.slice(2), value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), only = value('only')?.split(','), sets = value('set-of')?.split(','), dark = value('dark-nights'), atOnce = Number(value('at-once', String(Math.max(1, cpus().length - 1))));
  mkdirSync(folder, { recursive: true });
  const views = viewsOf(readFileSync(join(here, value('views', 'line-views.txt')), 'utf8')).filter((v) => (!only || only.some((o) => v.name.startsWith(o))) && (!sets || sets.includes(v.set)));
  const picture = (v) => join(folder, `${v.name}.png`), jobs = own.includes('--judge') ? [] : [...views];
  let failed = 0;
  const next = () => {
    const v = jobs.shift();
    if (!v) return Promise.resolve();
    const args = ['draw', '--many-stars', '--hour', v.hour, '--eye', String(v.eye), '--yaw', v.yaw, '--weather', v.weather, ...(v.month ? ['--month', v.month] : []), '--fov', String(Fov), ...(v.set === 'night' ? (dark === undefined ? ['--probe-stars', '1'] : ['--dark-nights', dark]) : []), '--size', value('size', '1280x720'), '--foam-seconds', value('foam-seconds', '20'), '--out', picture(v)];
    return new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), ...args], { maxBuffer: 1 << 26, env: { ...process.env, LP_NUM_THREADS: process.env.LP_NUM_THREADS ?? '1' } }, (e, out, err) => {
      if (e) failed++;
      console.log(e ? `${v.name}: ${err.trim().split('\n').pop()}` : `${v.name}: ${out.split('\n')[0].replace(/.* in /, 'in ')}`);
      done();
    })).then(next);
  };
  const rounds = roundsOf(jobs.splice(0));
  for (const round of rounds) {
    jobs.push(...round);
    await Promise.all(Array.from({ length: atOnce }, next));
  }
  const items = views.filter((v) => existsSync(picture(v))).map((v) => itemOf(v, JSON.parse(readFileSync(picture(v).replace(/png$/, 'json'), 'utf8')), picture(v)));
  const lines = measured(folder, items).map((m, i) => {
    const j = judge(items[i], m);
    if (Object.values(j).some((r) => !r.pass)) failed++;
    return `| ${m.name} | ${m.flat.lit.toFixed(1)} | ${m.flat.dark.toFixed(1)} | ${m.meets?.brighter?.toFixed(1) ?? '-'} | ${shown(j.flat)} | ${shown(j.haze)} | ${shown(j.block)} | ${shown(j.black)} |`;
  });
  const table = ['| view | flat, square degrees (8) | flat and too dark to show any (200) | brighter than the sky at the line, of 255 (4, by night) | flat | haze | block | black |', '|---|---|---|---|---|---|---|---|', ...lines].join('\n');
  writeFileSync(join(folder, 'line.md'), `${table}\n`);
  console.log(table);
  process.exit(failed ? 1 : 0);
}
