// What a pixel of the rock, of a built thing, of the tone curve and of the beam costs with the dark in it and without, and whether without it the shaders are the ones they were before (--before <another checkout's root>, byte for byte): instructions, texture reads, and the registers and cycles Mesa's compiler for AMD's cards gives (sky-bench/cost.c; no card needed). Usage: tools/dark-bench/README.md.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, tools } from '../sky-bench/bench.mjs';
import { measured } from '../sky-bench/cost.mjs';
import { passProgram } from '../sky-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), now = resolve(here, '../..'), t = tools(), at = process.argv.indexOf('--before'), older = at > 0 ? resolve(process.argv[at + 1]) : null;
const sky = join(here, '../sky-bench/include'), ashore = [join(here, 'include'), join(here, '../ashore-bench/include'), sky], kit = [join(here, '../kit-bench/include'), sky];
const lit = ['_MAIN_LIGHT_SHADOWS', 'MAIN_LIGHT_CALCULATE_SHADOWS', '_SHADOWS_SOFT', '_LIGHT_LAYERS'];
const shaders = [
  ["the rock of a gorge's cave", 'Land/Shaders/BrokenCliff.shader', ['_MAIN_LIGHT_SHADOWS', '_ROCK_GORGE'], ashore, true],
  ['a built thing, a person, a hand', 'Materials/Shaders/Kit.shader', lit, kit, true],
  ['the tone curve (every pixel once)', 'Sky/Shaders/ToneCurve.shader', [], [sky], false],
  ["the city in the cave's rock", 'Land/Shaders/BrokenCliff.shader', ['_MAIN_LIGHT_SHADOWS'], ashore, true, ['_ROCK_PAVED']],
  ["the city in the cave's rock, its joints deep", 'Land/Shaders/BrokenCliff.shader', ['_MAIN_LIGHT_SHADOWS'], ashore, true, ['_ROCK_PAVED', '_ROCK_PAVED_DEEP']],
  ['the lake (its own pixels alone)', 'Dark/Shaders/StillWater.shader', [], ashore, true],
  ['the rock of the two ways', 'City/Game/Shaders/CaveRock.shader', ['BENCH_NO_LAMP_SHADOW'], ashore, true],
  ['the water of the two ways', 'City/Game/Shaders/BlackWater.shader', [], ashore, true],
  ['the beam (its own pixels alone)', 'Dark/Shaders/DarkBeam.shader', [], ashore, true],
];

function program(root, name, file, words, include, mesh) {
  const out = join(here, 'build/cost', name.replace(/\W+/g, '-')), scripts = join(root, 'unity/Assets/Boat/Scripts'), folder = dirname(join(scripts, file));
  mkdirSync(out, { recursive: true });
  const p = passProgram(readFileSync(join(scripts, file), 'utf8').replaceAll('#include_with_pragmas', '#include'), 0), src = join(out, 'p.hlsl');
  writeFileSync(src, words.map((w) => `#define ${w} 1\n`).join('') + p.text);
  for (const [stage, entry, to] of [['vs', p.vertex, 'p.vert.spv'], ['ps', p.fragment, 'p.frag.spv']])
    run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', ...(include[0].includes('kit-bench') ? [] : ['-fvk-auto-shift-bindings']), '-T', `${stage}_6_0`, '-E', entry, ...[...include, folder].flatMap((i) => ['-I', i]), src, '-Fo', join(out, to)], t.env);
  const same = ['p.vert.spv', 'p.frag.spv'].map((f) => readFileSync(join(out, f)).toString('base64')).join();
  return { same, ...measured(t, out, 'p.frag.spv', 'p.vert.spv', 1, mesh) };
}

const alone = (file) => /Dark|StillWater|CaveRock|BlackWater/.test(file);

console.log('| what is drawn | the dark | instructions | texture reads | registers | cycles |\n|---|---|---|---|---|---|');
for (const [name, file, words, include, mesh, inside = []] of shaders) {
  const line = (what, m) => console.log(`| ${name} | ${what} | ${m.instructions} | ${m.reads} | ${m.registers} | ${m.cycles} |`);
  const off = program(now, `${name} off`, file, words, include, mesh), before = older && !alone(file) && program(older, `${name} before`, file, words, include, mesh);
  line(before ? `out of doors, ${before.same === off.same ? 'the same to the byte as before' : `NOT as before (${before.instructions} instructions, ${before.cycles} cycles)`}` : alone(file) ? 'only ever drawn in a dark place' : 'out of doors', off);
  if (!alone(file)) line('in a dark place or beside one', program(now, `${name} on`, file, [...words, ...inside, 'DARK_PLACES', 'BENCH_NO_LAMP_SHADOW'], include, mesh));
}
