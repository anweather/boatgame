// What a pixel of a built thing, a person or a deck costs with the shade by lamplight in it and without (#1739), and whether without it Kit.shader is the one it was before (--before <another checkout's root>): by Mesa's compiler for AMD's cards (../sky-bench/cost.mjs), one lamp asked a pixel, its shapes a loop the compiler counts once, so the cost of one more shape is said too. The soft patches on the ground (bench only) beside it. No frame is timed. node tools/kit-bench/lamp-shade-cost.mjs [--before <root>]
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, tools } from '../sky-bench/bench.mjs';
import { measured } from '../sky-bench/cost.mjs';
import { passProgram } from '../sky-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), now = resolve(here, '../..'), t = tools(), at = process.argv.indexOf('--before'), older = at > 0 ? resolve(process.argv[at + 1]) : null;
const include = [join(here, 'include'), join(here, '../sky-bench/include')], lit = ['_MAIN_LIGHT_SHADOWS', 'MAIN_LIGHT_CALCULATE_SHADOWS', '_SHADOWS_SOFT', '_LIGHT_LAYERS'];

function cost(root, name, file, words, mesh = true) {
  const out = join(here, 'build/cost', name.replace(/\W+/g, '-')), scripts = join(root, 'unity/Assets/Boat/Scripts');
  mkdirSync(out, { recursive: true });
  const p = passProgram(readFileSync(join(scripts, file), 'utf8').replaceAll('#include_with_pragmas', '#include'), 0), src = join(out, 'p.hlsl');
  writeFileSync(src, words.map((w) => `#define ${w.includes(' ') ? w : `${w} 1`}\n`).join('') + p.text);
  for (const [stage, entry, to] of [['vs', p.vertex, 'p.vert.spv'], ['ps', p.fragment, 'p.frag.spv']])
    run(t.dxc, ['-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-T', `${stage}_6_0`, '-E', entry, ...[...include, dirname(join(scripts, file))].flatMap((i) => ['-I', i]), src, '-Fo', join(out, to)], t.env);
  return { bytes: ['p.vert.spv', 'p.frag.spv'].map((f) => readFileSync(join(out, f)).toString('base64')).join(), ...measured(t, out, 'p.frag.spv', 'p.vert.spv', 1, mesh) };
}

const kit = 'Materials/Shaders/Kit.shader', tone = 'Sky/Shaders/ToneCurve.shader', off = cost(now, 'kit off', kit, lit), said = (what, m) => console.log(`| ${what} | ${m.instructions} | ${m.reads} | ${m.registers} | ${m.cycles} |`);
console.log('| a pixel of | instructions | texture reads | registers | cycles |\n|---|---|---|---|---|');
if (older) {
  const before = cost(older, 'kit before', kit, lit);
  said(`a built thing before (${before.bytes === off.bytes ? 'the same to the byte as now with the shade off' : 'NOT the same as now with the shade off'})`, before);
  said('the tone curve before the grain', cost(older, 'tone before', tone, [], false));
}
said('the tone curve with the grain', cost(now, 'tone', tone, [], false));
said('a built thing, the shade off', off);
said('a built thing, the shade on', cost(now, 'kit on', kit, [...lit, 'LAMP_SHADE']));
said('a built thing, soft patches on the ground', cost(now, 'kit patches', kit, [...lit, 'LAMP_SHADE', 'BENCH_SHADE_ELLIPSES']));
const on = (lamps, shapes) => cost(now, `kit ${lamps} ${shapes}`, kit, [...lit, 'LAMP_SHADE', `SHADE_PICKED ${lamps}`, `SHADE_MOST ${shapes}`]);
const none = on(0, 1), one = on(1, 1), two = on(1, 2);
said('a built thing where no lamp picks a shape', none);
said('and one lamp with one shape in the way', one);
said('and one lamp with two', two);
