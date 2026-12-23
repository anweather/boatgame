// How steady a dusk or a dawn is (#1518): one sky as the seed gives it, held still, drawn from a raft's deck at hour after hour, and how far each band of the picture, five of the sky and five of the sea and the raft, moves between two of them. The hours asked are halved until no band moves more than the limit between two neighbours, so a jump cannot hide between them (the stars stand still, for a star that walks from one part to the next is no jump); two neighbours half a second apart that still differ by more are a jump. `node steady.mjs <folder> <sky> dusk|dawn [--limit 6] [--from h --to h [--every h] | --hours h,h] [--looks all] [--size 128x144] [--pictures]`: sky is a name of skies.json (seed, world, x, z), the limit in steps of CIE Lab for a band's mean colour in half a second of the even sun, which is 0.01 hours (the slow sun takes three times as long over it). With no looks it holds the evening the slow sun alone gives, since its mends come with it or with a look; --looks '' is every switch off, develop's own evening, which jumps. Prints the worst; the folder's report.json has every part at every hour.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { options } from './bench.mjs';
import { FaceSide } from './lib.mjs';
import { drawn, seasMade, skiesBehind } from './moments.mjs';
import { inputs as skyInputs, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, png } from '../sky-bench/lib.mjs';
import { HalfSecond, apart, bands, between, parts, steps } from './steadiness.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const skies = JSON.parse(readFileSync(join(here, 'skies.json'), 'utf8'));
const waits = { dusk: [12, 14, 16, 17, 17.4, 17.6, 17.75, 17.85, 17.95, 18.05, 18.15, 18.3, 18.5, 18.75, 19, 19.5, 20.5], dawn: [3.5, 4.5, 5, 5.25, 5.5, 5.7, 5.85, 5.95, 6.05, 6.15, 6.25, 6.4, 6.6, 7, 8, 10, 12] };

export function steady(folder, name, when, args) {
  const taken = (n, otherwise) => {
    const i = args.indexOf(`--${n}`);
    return i < 0 ? otherwise : args.splice(i, 2)[1];
  };
  const flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
  const limit = Number(taken('limit', '6')), from = Number(taken('from', '-1')), to = Number(taken('to', '99')), batch = Number(taken('batch', '20')), pictures = flag('pictures'), every = Number(taken('every', '0')), given = taken('hours', '');
  const v = options(['--size', taken('size', '128x144'), '--frames', '6', '--looks', taken('looks', 'slow-sun'), ...args]), t = tools(), sky = skies[name];
  Object.assign(v, { seed: String(sky.seed), world: sky.world, x: String(sky.x ?? 455.7), z: String(sky.z ?? 372.2), yaw: when === 'dusk' ? -90 : 90, weather: sky.weather ?? '', faceSide: FaceSide });
  v.more = { boat: `0.7,-1.7,${v.yaw},0.2`, aboard: '1', ...v.more };
  mkdirSync(folder, { recursive: true });
  const seen = new Map(), stars = {};
  let hours = waits[when].filter((h) => h >= from && h <= to);
  if (every > 0) hours = Array.from({ length: Math.floor((to - from) / every + 1.001) }, (_, i) => from + i * every);
  if (given) hours = given.split(',').map(Number);
  while (hours.length) {
    if (process.env.STEADY_SAYS) console.error(process.uptime().toFixed(0) + ' s',`${hours.length} hours, ${hours[0].toFixed(3)} to ${hours.at(-1).toFixed(3)}`);
    for (let at = 0; at < hours.length; at += batch) look(hours.slice(at, at + batch));
    hours = every > 0 || given ? [] : between([...seen.keys()], (a, b) => apart(bands(seen.get(a)), bands(seen.get(b))).most, limit);
  }
  const all = [...seen.keys()].sort((a, b) => a - b), found = steps(all, (h) => seen.get(h));
  const report = { sky: name, when, looks: v.looks, limit, hours: all.length, worst: found.slice(0, 8), over: found.filter((s) => s.half > limit).length, parts: Object.fromEntries(all.map((h) => [h, seen.get(h)])) };
  writeFileSync(join(folder, 'report.json'), JSON.stringify(report));
  return report;

  function look(some) {
    const world = v.world, listed = some.map((hour, n) => ({ hour, world, n }));
    const skyWeather = v.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',');
    const made = skiesMade(listed.map((j) => ({ ...j, into: join(folder, `sky${j.n}`) })), skyWeather);
    const jobs = listed.map((j, i) => ({ ...j, sky: made[i], into: join(folder, `sea${j.n}`) }));
    seasMade(t, v, jobs, join(folder, 'many-sea.txt'));
    const read = jobs.map((j) => ({ skyFolder: j.sky, sky: JSON.parse(readFileSync(join(j.sky, 'inputs.json'), 'utf8')), sea: JSON.parse(readFileSync(join(j.into, 'sea.json'), 'utf8')) }));
    for (const turn of ['_StarTurnX', '_StarTurnY', '_StarTurnZ']) for (const r of read) r.sky.globals[turn] = stars[turn] ??= r.sky.globals[turn];
    const moments = skiesBehind(t, v, join(folder, 'run'), read).map((b, n) => ({ into: jobs[n].into, keyword: read[n].sky.keyword, regions: read[n].sky.textures, regionsIn: jobs[n].sky, globals: read[n].sky.globals, seen: b.globals, pictures: b.pictures }));
    if (process.env.STEADY_SAYS) moments.forEach((m, n) => writeFileSync(join(folder, `given-${jobs[n].hour.toFixed(3)}.json`), JSON.stringify({ ...m.globals, ...read[n].sea.globals, ...m.seen })));
    drawn(t, v, join(folder, 'run'), moments).forEach((toned, n) => {
      const rgb = linearToRgb(toned, v.width, v.height);
      seen.set(jobs[n].hour, parts(rgb, v.width, v.height));
      if (pictures) writeFileSync(join(folder, `${jobs[n].hour.toFixed(3)}.png`), png(v.width, v.height, rgb));
    });
    for (const j of jobs) for (const f of [j.into, ...(j.n ? [j.sky] : [])]) rmSync(f, { recursive: true, force: true });
  }

  function skiesMade(jobs, weather) {
    const list = join(folder, 'many-sky.txt'), dll = join(here, '../sky-bench/build/skyinputs/skyinputs.dll');
    if (!existsSync(dll)) skyInputs(t, { seed: v.seed, world: '0', hour: '12', x: v.x, z: v.z, eye: '1.7', weather, looks: v.looks, month: v.month });
    for (const j of jobs) rmSync(j.into, { recursive: true, force: true });
    writeFileSync(list, jobs.map((j) => [j.into, v.seed, j.world, j.hour, v.x, v.z, v.eye, weather, v.looks, sky.month ?? v.month].join('\t')).join('\n') + '\n');
    execFileSync(t.dotnet, [dll, 'many', list], { env: t.env, stdio: ['ignore', 'ignore', 'inherit'] });
    return jobs.map((j) => j.into);
  }
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const [folder, name, when, ...args] = process.argv.slice(2), began = Date.now();
  if (!skies[name] || !waits[when]) throw new Error(`node steady.mjs <folder> ${Object.keys(skies).join('|')} dusk|dawn`);
  const r = steady(resolve(folder), name, when, args);
  console.log(`${name} ${when} ${r.looks === 'slow-sun' ? 'no looks' : r.looks ? 'the looks asked for' : 'every switch off'}: ${r.hours} hours in ${((Date.now() - began) / 1000).toFixed(0)} s, ${r.over} over ${r.limit}; in half a second of the even sun (${HalfSecond} h):`);
  for (const s of r.worst) console.log(`  ${s.half.toFixed(2)} at ${s.from.toFixed(3)} to ${s.to.toFixed(3)} h, band ${s.where} (its quickest patch ${s.patch.toFixed(1)}), ${s.was.map((x) => x.toFixed(0))} to ${s.is.map((x) => x.toFixed(0))}`);
}
