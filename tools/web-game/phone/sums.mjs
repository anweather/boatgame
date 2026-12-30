// Counts what each shader of the two pages works out for one dot, with no browser and no card: the text turned to SPIR-V by glslang, made small and its loops unrolled by spirv-opt, then sums (each number of a vector by itself), hard sums (sine, power, root and the like) and readings of a picture. Both sides of every choice are counted, so it is the most a dot can cost, not what most cost. Usage: node tools/web-game/phone/sums.mjs [--was <commit>] (needs glslang-tools and spirv-tools)
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const Hard = /^(Sin|Cos|Tan|Asin|Acos|Atan|Atan2|Pow|Exp|Log|Exp2|Log2|Sqrt|InverseSqrt|Normalize|Length|Distance)$/, Sum = /^Op(F|I|S|U)(Add|Sub|Mul|Div|Mod|Rem|Negate)$|^Op(Dot|VectorTimesScalar|MatrixTimesVector|VectorTimesMatrix|MatrixTimesScalar|MatrixTimesMatrix|Select|DPdx|DPdy|Fwidth|ConvertFToS|ConvertSToF|ConvertUToF|FOrd\w+|FUnord\w+|SLessThan|SGreaterThan\w*|IEqual)$/;

const run = (cmd, args) => execFileSync(cmd, args, { stdio: ['ignore', 'pipe', 'pipe'], maxBuffer: 1e8 });

function made(text, half, then) {
  const work = mkdtempSync(join(tmpdir(), 'sums-')), at = (f) => join(work, f), src = at(`s.${half}`), whole = `${text.replace(/#version.*\n/, '')}`.replace(/\bround\b/g, 'round_');
  try {
    writeFileSync(src, `#version 310 es\nprecision highp float;\nprecision highp int;\nprecision highp sampler2D;\nprecision highp sampler3D;\nprecision highp sampler2DShadow;\nprecision highp samplerCubeShadow;\n${whole}`);
    try {
      run('glslangValidator', ['-G', '--auto-map-locations', '--auto-map-bindings', '-o', at('a.spv'), src]);
    } catch (e) {
      throw new Error(`${e.stdout}`.slice(0, 600));
    }
    run('spirv-opt', ['--inline-entry-points-exhaustive', '--convert-local-access-chains', '--eliminate-local-single-block', '--eliminate-local-single-store', '--eliminate-dead-branches', '--merge-blocks', '--eliminate-dead-code-aggressive', '-o', at('b.spv'), at('a.spv')]);
    run('spirv-dis', ['--raw-id', '--no-indent', '-o', at('c.txt'), at('b.spv')]);
    return then(readFileSync(at('c.txt'), 'utf8'), at);
  } finally {
    rmSync(work, { recursive: true });
  }
}

export const Units = ['32.0', '4.0', '1.0'];

export const counted = (text, half = 'frag') => made(text, half, (spv) => blocks(spv).reduce((sum, b) => ({ sums: sum.sums + b.sums, hard: sum.hard + b.hard, reads: sum.reads + b.reads, loops: sum.loops + b.loops }), { sums: 0, hard: 0, reads: 0, loops: 0 }));

function blocks(text) {
  const wide = new Map(), out = [];
  let on = null;
  text.split('\n').forEach((line, i) => {
    const m = line.match(/^(%\w+) = (Op\w+)(.*)$/), op = m?.[2] ?? line.split(' ')[0], rest = (m?.[3] ?? '').trim().split(' ');
    if (op === 'OpLabel') out.push((on = { from: i, sums: 0, hard: 0, reads: 0, loops: 0 }));
    if (op === 'OpLoopMerge') on.loops++;
    if (!m) return;
    if (op === 'OpTypeVector') wide.set(m[1], Number(rest[1]));
    if (op === 'OpTypeMatrix') wide.set(m[1], Number(rest[1]) * (wide.get(rest[0]) ?? 1));
    if (!on) return;
    const n = wide.get(rest[0]) ?? 1, whole = /Normalize|Length|Distance/.test(rest[2]);
    if (/^OpImage(Sample|Fetch)/.test(op)) on.reads++;
    else if (op === 'OpExtInst' && Hard.test(rest[2])) [on.hard, on.sums] = [on.hard + (whole ? 1 : n), on.sums + (whole ? 6 : 0)];
    else if (op === 'OpExtInst') on.sums += n * ({ FMix: 3, SmoothStep: 7, Reflect: 3, FClamp: 2 }[rest[2]] ?? 1);
    else if (op === 'OpDot') on.sums += 5;
    else if (/Matrix/.test(op)) on.sums += 28;
    else if (Sum.test(op)) on.sums += n;
  });
  return out;
}

export function counting(text) {
  return made(text, 'frag', (spv, at) => {
    const lines = spv.split('\n'), all = blocks(spv), id = (n) => lines.find((l) => l.endsWith(n))?.split(' ')[0], type = (what, name) => {
      const was = id(`= ${what}`);
      if (was) return was;
      own.push(`${name} = ${what}`);
      return name;
    }, own = [], real = type('OpTypeFloat 32', '%90001'), three = type(`OpTypeVector ${real} 3`, '%90002'), four = type(`OpTypeVector ${real} 4`, '%90003'), kept = '%90004', nought = type(`OpConstant ${real} 0`, '%90005'), out = spv.match(/OpEntryPoint Fragment (%\w+) "main"(.*)/), [entry] = out.slice(1), colour = out[2].trim().split(' ').find((v) => new RegExp(`^${v} = OpVariable %\\w+ Output`, 'm').test(spv)), next = ((n) => () => `%${n++}`)(91000);
    if (!colour) return null;
    own.push(`${kept} = OpTypePointer Private ${three}`, `%90006 = OpConstantComposite ${three} ${nought} ${nought} ${nought}`, `%90007 = OpVariable ${kept} Private %90006`, `%90008 = OpConstant ${real} 1`);
    const put = all.map((b) => {
      const c = ['sums', 'hard', 'reads'].map((k) => {
        const n = next();
        own.push(`${n} = OpConstant ${real} ${b[k]}`);
        return n;
      }), whole = next(), was = next(), sum = next();
      own.push(`${whole} = OpConstantComposite ${three} ${c.join(' ')}`);
      return { from: b.from, text: [`${was} = OpLoad ${three} %90007`, `${sum} = OpFAdd ${three} ${was} ${whole}`, `OpStore %90007 ${sum}`] };
    });
    const begins = lines.findIndex((l) => l.startsWith(`${entry} = OpFunction`)), ends = lines.findIndex((l, i) => i > begins && l === 'OpFunctionEnd'), said = [];
    let wait = null;
    lines.forEach((l, i) => {
      if (/= OpFunction /.test(l) && own.length) said.push(...own.splice(0));
      if (wait && !/= Op(Phi|Variable) |^OpLine/.test(l)) {
        said.push(...wait);
        wait = null;
      }
      if (i > begins && i < ends && l === 'OpReturn') {
        const [v, c] = [next(), next()];
        said.push(`${v} = OpLoad ${three} %90007`, `${c} = OpCompositeConstruct ${four} ${v} %90008`, `OpStore ${colour} ${c}`);
      }
      said.push(l);
      wait ??= put.find((b) => b.from === i)?.text ?? null;
    });
    writeFileSync(at('d.txt'), said.join('\n'));
    run('spirv-as', ['--preserve-numeric-ids', '-o', at('d.spv'), at('d.txt')]);
    const back = `${run('spirv-cross', ['--es', '--version', '300', '--no-420pack-extension', at('d.spv')])}`, name = lines.find((l) => l.startsWith(`OpName ${colour} `)).match(/"(.*)"/)[1];
    return back.replace('\nvoid main()', '\nuniform highp vec4 counts_;\nvoid main()').replaceAll(`${name} = vec4(_90007, 1.0);`, `${name} = counts_.a > 0.5 ? vec4(counts_.rgb / 255.0, 1.0) : vec4(floor(_90007 / vec3(${Units.join()}) + fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715))))) / 255.0, 1.0);`);
  });
}

export async function shadersOf(folder) {
  const out = {};
  for (const f of ['shaders', 'water', 'raft', 'beachseen']) {
    const own = await import(`${pathToFileURL(join(folder, `${f}.js`))}`);
    for (const [n, s] of Object.entries(own)) if (typeof s?.vert === 'string') out[f === 'shaders' ? n : `${f} ${n}`] = s;
  }
  return out;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const { laid, here } = await import('./lib.mjs'), at = process.argv.indexOf('--was'), folder = laid(at > 0 ? { from: process.argv[at + 1], to: join(here, 'out-was') } : {});
  writeFileSync(join(folder, 'package.json'), '{ "type": "module" }');
  const all = Object.entries(await shadersOf(folder)).map(([name, s]) => [name, counted(s.frag), counted(s.vert, 'vert')]).sort((a, b) => b[1].sums + 4 * b[1].hard - a[1].sums - 4 * a[1].hard);
  console.log('a dot: sums, hard sums, readings | a corner: sums, hard sums, readings');
  for (const [name, f, v] of all) console.log(`${name.padEnd(18)} ${String(f.sums).padStart(5)} ${String(f.hard).padStart(4)} ${String(f.reads).padStart(3)}${f.loops ? ` (${f.loops} loops kept)` : ''} | ${v.sums} ${v.hard} ${v.reads}${v.loops ? ` (${v.loops} loops kept)` : ''}`);
}
