// A place's whole set of pictures taken again with one command, so every round of a study looks from the same places: reads a list of views (JSON: size, lights by name, views each with its place's key, eye, at, fov, its light or several, and any of a scene's other words) and has the bench draw each, three at a time once the first has built it, as <name>.jpg in the folder (<name>-<light>.jpg for a view in several lights). Usage: node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--size 960x540] [--fine 1] [--png] (kept without loss, to hold two versions together dot by dot).
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from '../sky-bench/bench.mjs';
import { meshesBuilt } from './bench.mjs';

const usage = 'usage: node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--size 960x540] [--fine 1] [--thin] [--shade-light] [--trodden] [--underfoot]';
const own = ['name', 'seconds', 'light', 'lights', 'key', 'eye', 'at', 'figures', 'at-once', 'title'];

export function shotsOf(set, only) {
  const words = (o) => Object.entries(o).filter(([k, v]) => !own.includes(k) && v !== undefined && v !== false).flatMap(([k, v]) => [`--${k}`, ...(v === true ? [] : [String(v)])]);
  const shots = set.views.flatMap((v) => (v.lights ?? [v.light]).map((light) => {
    if (!set.lights[light]) throw new Error(`${v.name}: no light ${light}: one of ${Object.keys(set.lights).join(', ')}`);
    const { lights: _, ...said } = { size: set.size, reach: 260, ...set.lights[light], ...v }, key = v.key ?? set.key;
    return { name: v.lights ? `${v.name}-${light}` : v.name, key, look: `${v.eye}:${v.at}`, args: ['--eye', String(v.eye), '--at', String(v.at), ...words(said), ...(v.figures ?? []).flatMap((f) => ['--figure', String(f)])] };
  }));
  return shots.filter((s) => !only || only.some((o) => s.name.startsWith(o)));
}

const run = (program, args) => new Promise((done, fail) => {
  const p = spawn(program, args, { stdio: ['ignore', 'pipe', 'pipe'] });
  let said = '';
  p.stdout.on('data', (d) => (said += d));
  p.stderr.on('data', (d) => (said += d));
  p.on('close', (code) => (code ? fail(new Error(said.slice(-3000))) : done(said)));
});

async function main() {
  const args = process.argv.slice(2), more = [], here = dirname(fileURLToPath(import.meta.url));
  const taken = (name) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? undefined : args.splice(i, 2)[1];
  };
  if (args.includes('--shade-light')) more.push(...args.splice(args.indexOf('--shade-light'), 1));
  const lossless = args.includes('--png') && args.splice(args.indexOf('--png'), 1).length > 0;
  if (args.includes('--thin')) more.push(...args.splice(args.indexOf('--thin'), 1));
  for (const word of ['--trodden', '--underfoot', '--cut-leaves']) if (args.includes(word)) more.push(...args.splice(args.indexOf(word), 1));
  const only = taken('only')?.split(','), size = taken('size'), fine = taken('fine'), flames = taken('flames'), [list, folder] = args;
  if (!list || !folder || args.length > 2) throw new Error(usage);
  const set = JSON.parse(readFileSync(list, 'utf8'));
  if (fine) more.push('--fine', fine);
  if (flames) more.push('--flames', flames);
  const waiting = shotsOf({ ...set, size: size ?? set.size }, only);
  if (!waiting.length) throw new Error(`no view of ${list} is asked for`);
  mkdirSync(folder, { recursive: true });
  const work = mkdtempSync(join(tmpdir(), 'scenes-'));
  let failed = 0;
  const shoot = async (s) => {
    const began = Date.now();
    try {
      await run('node', [join(here, 'bench.mjs'), 'scene', s.key, s.name, work, ...s.args, ...more]);
      const jpg = join(folder, `${s.name}.${lossless ? 'png' : 'jpg'}`);
      await run('python3', ['-c', 'import sys; from PIL import Image; Image.open(sys.argv[1]).convert("RGB").save(sys.argv[2], quality=88, optimize=True)', join(work, `${s.key}-${s.name}-given.png`.replace(/[^a-z0-9.]+/gi, '-').replace(/\.(?!png$)/g, '-').toLowerCase()), jpg]);
      console.log(`scenes: ${jpg}, ${((Date.now() - began) / 1000).toFixed(0)} s`);
    } catch (e) {
      failed++;
      console.error(`scenes: ${s.name} failed: ${e.message}`);
    }
  };
  const worker = async () => {
    for (let s = waiting.shift(); s; s = waiting.shift()) await shoot(s);
  };
  if (more.includes('--thin')) {
    const t = tools(), dll = meshesBuilt(t);
    process.env.BENCH_THIN = work;
    for (const key of new Set(waiting.map((s) => s.key))) await run(t.dotnet, [dll, work, `thin:${key}`, ...new Set(waiting.filter((s) => s.key === key).map((s) => s.look))]);
  }
  await shoot(waiting.shift());
  await Promise.all([worker(), worker(), worker()]);
  rmSync(work, { recursive: true });
  process.exit(failed ? 1 : 0);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  main().catch((e) => {
    console.error(e.message);
    process.exit(1);
  });
