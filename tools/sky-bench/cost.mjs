// What each compiled variant of the sky's and the sea's shaders holds (#1647): its instructions and texture reads, and the registers, spills and cycles Mesa's compiler for AMD's cards gives it (cost.c, no card needed; an Apple card's compiler is another, so read these as more or less, not as its numbers), for the variant that draws today's game or every look at noon, under a low sun and in a storm; and how many variants each pass is compiled into. Usage: node tools/sky-bench/cost.mjs table [--before <another checkout's root>]; node tools/sky-bench/cost.mjs variants.
import { existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import { spawn, spawnSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { partsName } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = 'unity/Assets/Boat/Scripts';
const card = process.env.RADV_FORCE_FAMILY ?? 'navi21';

export function variantsOf(shaderText) {
  const shared = [...shaderText.matchAll(/HLSLINCLUDE([\s\S]*?)ENDHLSL/g)].map((m) => m[1]).join('\n');
  return [...shaderText.matchAll(/HLSLPROGRAM([\s\S]*?)ENDHLSL/g)].map((m) => [...(shared + m[1]).matchAll(/#pragma multi_compile\w*[ \t]+(.*)/g)].map((l) => l[1].trim().split(/\s+/)));
}

function built(t, from, out) {
  const host = join(out, 'cost');
  if (!existsSync(host) || statSync(host).mtimeMs < statSync(join(from, 'cost.c')).mtimeMs) {
    const r = spawnSync('cc', ['-O1', '-o', host, join(from, 'cost.c'), '-lvulkan'], { encoding: 'utf8' });
    if (r.status !== 0) throw new Error(r.stderr);
  }
  return host;
}

export function measured(t, out, frag, vert, writes, mesh) {
  const text = (cmd, args, env = t.env) => {
    const r = spawnSync(cmd, args, { env, encoding: 'utf8', maxBuffer: 256 << 20 });
    if (r.status !== 0) throw new Error(`${cmd}: ${r.stderr}`);
    return r.stdout;
  };
  const files = [frag, vert].map((f) => join(out, f)), kinds = { ubos: 'u', separate_images: 'i', separate_samplers: 's' }, bound = new Map();
  for (const f of files) {
    const r = JSON.parse(text(t.cross, [f, '--reflect']));
    for (const [k, c] of Object.entries(kinds)) for (const b of r[k] ?? []) bound.set(b.binding, c);
  }
  const body = text(join(dirname(t.cross), 'spirv-dis'), [files[0], '--raw-id']).split('\n');
  const code = body.slice(body.findIndex((l) => / OpFunction /.test(l))).filter((l) => /\bOp[A-Z]/.test(l) && !/ Op(Function|FunctionEnd|FunctionParameter|Label|Variable)\b/.test(l));
  const icd = '/usr/share/vulkan/icd.d/radeon_icd.json';
  const said = JSON.parse(text(built(t, here, out), [files[1], files[0], String(writes), mesh ? '1' : '0', ...[...bound].map(([b, k]) => `${b}:${k}`)], { ...process.env, VK_ICD_FILENAMES: icd, VK_DRIVER_FILES: icd, RADV_FORCE_FAMILY: card }));
  return { instructions: code.length, reads: code.filter((l) => /OpImage(Sample|Fetch|Read|Gather)/.test(l)).length, registers: said.VGPRs, spills: said['Spilled SGPRs'] + said['Spilled VGPRs'], cycles: said.Latency };
}

const times = { noon: { rays: false, flash: false }, 'low sun': { rays: true, flash: false }, storm: { rays: false, flash: true } };

async function programs(from, looks, sea, stars = '') {
  const out = join(here, 'build', 'cost', `${from === root ? 'now' : 'before'}${looks ? `-${looks}` : ''}${stars}`);
  mkdirSync(out, { recursive: true });
  process.env.SKY_BENCH_SHADERS = join(from, scripts, 'Sky/Shaders');
  process.env.SEA_BENCH_SHADERS = join(from, scripts, 'Sea/Shaders');
  process.env.SEA_BENCH_BUILD = join(out, 'sea');
  const sky = await import('./bench.mjs'), seaBench = await import('../sea-bench/bench.mjs'), t = sky.tools();
  sky.compile(t, out, { defines: looks ? looks.split('+') : [], reuse: false });
  const drawnBy = seaBench.seaProgram(t, out, sea);
  const of = {};
  for (const [when, parts] of Object.entries(times)) {
    const trace = partsName('trace', { flash: parts.flash }), skybox = partsName('sky', { rays: parts.rays, stars: stars === '-stars' });
    of[when] = { "the clouds' trace": measured(t, out, `${trace}.frag.spv`, 'trace.vert.spv', 2), ...(parts.rays ? { "the rays' own pass": measured(t, out, 'rays.frag.spv', 'rays.vert.spv', 2) } : {}), "the player's skybox": measured(t, out, `${skybox}.frag.spv`, 'camera.vert.spv', 1),
      "the reflection's skybox": measured(t, out, 'skymarch.frag.spv', 'camera.vert.spv', 1), 'the sea': measured(t, out, `${drawnBy.name}.frag.spv`, drawnBy.vert, 1, true) };
  }
  return of;
}

function child(from, looks, sea, stars = '') {
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [fileURLToPath(import.meta.url), 'one', from, looks, sea, stars], { stdio: ['ignore', 'pipe', 'inherit'] });
    let said = '';
    p.stdout.on('data', (d) => (said += d));
    p.on('close', (code) => (code === 0 ? done(JSON.parse(said.trim().split('\n').pop())) : failed(new Error(`${from} ${looks}: failed`))));
  });
}

const [what, ...rest] = process.argv.slice(2);
if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (what === 'one') console.log(JSON.stringify(await programs(rest[0], rest[1], rest[2], rest[3])));
  else if (what === 'table') {
    const older = rest[0] === '--before' ? resolve(rest[1]) : null;
    console.log(`| looks | when | what draws | instructions | texture reads | registers (of 256; fewer, more pixels at once) | spilled | cycles |\n|---|---|---|---|---|---|---|---|`);
    const asked = [['today, no look', '', ''], ['every look', 'SKY_ALL', 'SEA_ALL'], ['every look and the many stars', 'SKY_ALL', 'SEA_ALL_STARS', '-stars'], ...(rest.includes('--evenings') ? [['every look and the sheet', 'SKY_ALL+SKY_CIRRUS_SHEET', 'SEA_ALL', '-sheet'], ['every look and the clear evening', 'SKY_ALL+SKY_CLEAR_EVENING', 'SEA_ALL', '-evening']] : [])];
    const taken = await Promise.all(asked.map(([, looks, sea, stars]) => Promise.all([older && !stars && child(older, looks, sea), child(root, looks, sea, stars)])));
    for (const [i, [name]] of asked.entries()) {
      const [before, now] = taken[i];
      for (const when of Object.keys(times))
        for (const part of Object.keys(now[when])) {
          const cell = (k) => `${before ? `${before[when][part]?.[k] ?? 0} to ` : ''}${now[when][part][k]}`;
          console.log(`| ${name} | ${when} | ${part} | ${cell('instructions')} | ${cell('reads')} | ${cell('registers')} | ${cell('spills')} | ${cell('cycles')} |`);
        }
    }
  } else if (what === 'variants') {
    for (const file of ['Sky/Shaders/Sky.shader', 'Sky/Shaders/CloudPass.shader', 'Sky/Shaders/PeakCap.shader', 'Sea/Shaders/Sea.shader'])
      variantsOf(readFileSync(join(root, scripts, file), 'utf8')).forEach((sets, i) => console.log(`${file} pass ${i}: ${sets.reduce((n, s) => n * s.length, 1)}${sets.length ? ` (${sets.map((s) => s.length).join(' x ')})` : ''}`));
  } else {
    console.log('usage: cost.mjs table [--before <another checkout>] | variants');
    process.exit(2);
  }
}
