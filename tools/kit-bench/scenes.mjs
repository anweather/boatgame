// A settlement's whole set of pictures taken again with one command, so every round of a study looks from the same places: reads a list of views (JSON: size, lights by name, views each with its settlement key, eye, at, fov, light, figures) and has the bench draw each, three at a time once the first has built it, as <name>.jpg in the folder. Usage: node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--draft].
import { spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const given = process.argv.slice(2), draft = given.includes('--draft'), [list, folder, flag, names] = given.filter((a) => a !== '--draft');
if (!list || !folder || (flag && (flag !== '--only' || !names))) {
  console.error('usage: node tools/kit-bench/scenes.mjs <views.json> <folder> [--only name,name] [--draft: half the size, no second look at a pixel]');
  process.exit(1);
}
const here = dirname(fileURLToPath(import.meta.url)), set = JSON.parse(readFileSync(list, 'utf8')), only = names?.split(',');
const views = set.views.filter((v) => !only || only.some((o) => v.name.startsWith(o)));
mkdirSync(folder, { recursive: true });
const work = mkdtempSync(join(tmpdir(), 'scenes-'));

const run = (program, args) => new Promise((done, fail) => {
  const p = spawn(program, args, { stdio: ['ignore', 'pipe', 'pipe'] });
  let said = '';
  p.stdout.on('data', (d) => (said += d));
  p.stderr.on('data', (d) => (said += d));
  p.on('close', (code) => (code ? fail(new Error(said.slice(-3000))) : done(said)));
});

async function taken(v) {
  const began = Date.now(), light = Object.entries(set.lights[v.light]).flatMap(([k, a]) => [`--${k}`, String(a)]);
  const args = ['scene', v.key, v.name, work, '--eye', v.eye.join(','), '--at', v.at.join(','), '--fov', v.fov, '--size', draft ? set.size.split('x').map((n) => n / 2).join('x') : set.size, ...(draft ? ['--fine', 1] : []), ...(v.whole ? ['--whole', v.whole] : []), '--reach', v.reach ?? 260, ...light, ...(v.figures ?? []).flatMap((f) => ['--figure', f.join(',')])];
  await run('node', [join(here, 'bench.mjs'), ...args.map(String)]);
  const png = join(work, `${v.key}-${v.name}-given.png`.toLowerCase()), jpg = join(folder, `${v.name}.jpg`);
  await run('python3', ['-c', 'import sys; from PIL import Image; Image.open(sys.argv[1]).convert("RGB").save(sys.argv[2], quality=88, optimize=True)', png, jpg]);
  console.log(`scenes: ${jpg}, ${((Date.now() - began) / 1000).toFixed(0)} s`);
}

let failed = 0;
const waiting = [...views];
const worker = async () => {
  for (let v = waiting.shift(); v; v = waiting.shift())
    try { await taken(v); } catch (e) {
      failed++;
      console.error(`scenes: ${v.name} failed: ${e.message}`);
    }
};
if (waiting.length) {
  await taken(waiting.shift()).catch((e) => { failed++; console.error(`scenes: ${e.message}`); });
  await Promise.all([worker(), worker(), worker()]);
}
rmSync(work, { recursive: true });
process.exit(failed ? 1 : 0);
