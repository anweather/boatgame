// Where the clouds' trace spends its sums and texture reads (#1647, the fluffy heaps): by function, or with --lines by line, at a mean traced dot and by the branches truly taken, dearest first. Every block of the compiled trace adds what it holds to a counter of the line it came from; one frame is drawn for every four counters. Usage: node tools/sky-bench/where.mjs [--lines] [--top 40] [--size 96x54, the traced dots] <a view as bench.mjs draw takes it>; SKY_BENCH_SHADERS names another version's Sky/Shaders.
import { mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { weightOf } from '../ashore-bench/counting.mjs';
import { asUnityReads, bearing, compiledOnce, inputs, lookOf, partsIn, run, Sequence, skyBegun, skyReady, tools } from './bench.mjs';
import { camera, looksOf, passProgram } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), shaders = process.env.SKY_BENCH_SHADERS ?? resolve(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders'), build = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const args = process.argv.slice(2), arg = (name, fallback) => (args.includes(`--${name}`) ? args[args.lastIndexOf(`--${name}`) + 1] : fallback);

export function functionsOf(text) {
  let inside = '';
  return text.split('\n').map((line) => {
    const opens = line.match(/^\s{0,12}\w+ (\w+)\([^;]*$/);
    if (opens && !/^\s*(return|else)\b/.test(line)) inside = opens[1];
    return { inside, line: line.trim() };
  });
}

function placed(lines, byLine) {
  const names = new Map(), files = new Map();
  for (const l of lines) {
    const m = l.match(/^\s*%(\w+) = OpString "(.*)"/);
    if (m) names.set(m[1], m[2]);
  }
  return (id, at) => {
    const file = names.get(id);
    if (!files.has(file)) files.set(file, functionsOf(readFileSync(file, 'utf8')));
    const { inside, line } = files.get(file)[at - 1] ?? { inside: '?', line: '' };
    return byLine ? `${basename(file)}:${at} ${inside}: ${line.slice(0, 130)}` : inside;
  };
}

function widths(lines) {
  const wide = new Map();
  for (const l of lines) {
    const type = l.match(/^\s*%(\w+) = OpTypeVector %\w+ (\d)/), made = l.match(/^\s*%(\w+) = Op\w+ %(\w+)/);
    if (type) wide.set(type[1], Number(type[2]));
    if (made && wide.has(made[2])) wide.set(`of${made[1]}`, wide.get(made[2]));
  }
  return wide;
}

export function byPlace(text, byLine) {
  const lines = text.split('\n'), from = lines.findIndex((l) => / OpFunction /.test(l)), wide = widths(lines), nameOf = placed(lines, byLine), counters = [], known = new Map(), blocks = new Map();
  const counter = (kind, place) => {
    const key = `${kind} ${place}`;
    if (!known.has(key)) known.set(key, counters.push({ kind, place }) - 1);
    return known.get(key);
  };
  let block = null, place = 'nowhere named';
  lines.forEach((l, i) => {
    if (i < from) return;
    const at = l.match(/OpLine %(\w+) (\d+)/);
    if (/ OpLabel/.test(l)) blocks.set(i, (block = new Map()));
    else if (at) place = nameOf(at[1], Number(at[2]));
    else if (block) for (const [kind, n] of Object.entries(weightOf(l, wide))) if (n > 0) block.set(counter(kind, place), (block.get(counter(kind, place)) ?? 0) + n);
  });
  return { lines, from, blocks, counters };
}

export function counting({ lines, from, blocks, counters }) {
  let last = Math.max(...lines.flatMap((l) => [...l.matchAll(/%(\d+)/g)].map((m) => Number(m[1]))));
  const id = () => `%${++last}`, declared = [], body = [], numbers = new Map(), named = (pattern) => lines.find((l) => pattern.test(l)).match(/%\w+/)[0];
  const float = named(/OpTypeFloat 32/), whole = named(/OpTypeInt 32 1/), four = named(new RegExp(`OpTypeVector ${float} 4`)), target = named(/OpName %\w+ "out\.var\.SV_Target0?"/);
  const number = (type, v) => {
    const key = `${type} ${v}`;
    if (!numbers.has(key)) {
      numbers.set(key, id());
      declared.push(`${numbers.get(key)} = OpConstant ${type} ${v}`);
    }
    return numbers.get(key);
  };
  const [array, held, none, all, one] = Array.from({ length: 5 }, id), size = number(whole, Math.ceil(counters.length / 4) * 4);
  declared.push(`${array} = OpTypeArray ${float} ${size}`, `${held} = OpTypePointer Private ${array}`, `${none} = OpConstantNull ${array}`, `${all} = OpVariable ${held} Private ${none}`, `${one} = OpTypePointer Private ${float}`);
  const member = lines.map((l) => l.match(/OpMemberName %\w+ (\d+) "_CloudFrame"/)).find(Boolean)[1], index = named(new RegExp(`= OpConstant ${whole} ${member}\\s*$`)), frame = lines.find((l) => new RegExp(`OpAccessChain %\\w+ %\\w+ ${index}\\s*$`).test(l)).trim().split(/\s+/).slice(3);
  const made = (said) => {
    const a = id();
    body.push(`${a} = ${said}`);
    return a;
  };
  for (let i = from; i < lines.length; i++) {
    const block = blocks.get(i);
    if (block) {
      body.push(lines[i]);
      while (/ OpPhi | OpVariable |OpLine|OpNoLine/.test(lines[i + 1])) body.push(lines[++i]);
      for (const [k, n] of block) {
        const at = made(`OpAccessChain ${one} ${all} ${number(whole, k)}`), was = made(`OpLoad ${float} ${at}`), now = made(`OpFAdd ${float} ${was} ${number(float, n)}`);
        body.push(`OpStore ${at} ${now}`);
      }
    } else if (lines[i].includes(`OpStore ${target} `)) {
      const at = made(`OpAccessChain ${frame.join(' ')}`), f = made(`OpLoad ${float} ${at}`), n = made(`OpConvertFToS ${whole} ${f}`), first = made(`OpIMul ${whole} ${n} ${number(whole, 4)}`);
      const got = [0, 1, 2, 3].map((k) => made(`OpLoad ${float} ${made(`OpAccessChain ${one} ${all} ${made(`OpIAdd ${whole} ${first} ${number(whole, k)}`)}`)}`));
      body.push(`OpStore ${target} ${made(`OpCompositeConstruct ${four} ${got.join(' ')}`)}`);
    } else body.push(lines[i]);
  }
  return [...lines.slice(0, from), ...declared, ...body].join('\n');
}

function spent() {
  const t = tools(), view = { seed: arg('seed', '1'), world: arg('world', '2400'), hour: arg('hour', '12'), x: arg('x', '0'), z: arg('z', '0'), eye: arg('eye', '1.7'), weather: arg('weather', ''), looks: looksOf(arg('looks', 'all')).sky, month: arg('month', '') };
  const folder = inputs(t, view), given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8')), look = given.keyword ? [given.keyword] : [], { folder: compiled, reflects } = compiledOnce(t, { defines: look });
  const own = join(build, `where-${process.pid}`), defines = [...look, ...(partsIn(given.globals).flash ? ['SKY_FLASH'] : [])].flatMap((d) => ['-D', `${d}=1`]);
  mkdirSync(own, { recursive: true });
  try {
    for (const f of readdirSync(compiled).filter((n) => n.endsWith('.spv'))) writeFileSync(join(own, f), readFileSync(join(compiled, f)));
    writeFileSync(join(own, 'where.hlsl'), passProgram(readFileSync(join(shaders, 'CloudPass.shader'), 'utf8'), 0).text);
    run(t.dxc, ['-fspv-debug=line', ...asUnityReads, '-spirv', '-fspv-entrypoint-name=main', '-T', 'ps_6_0', '-E', 'Trace', ...defines, '-I', join(here, 'include'), '-I', shaders, join(own, 'where.hlsl'), '-Fo', join(own, 'plain.spv')], t.env);
    const asked = byPlace(run('spirv-dis', ['--raw-id', join(own, 'plain.spv')], process.env), args.includes('--lines'));
    writeFileSync(join(own, 'where.txt'), counting(asked));
    run('spirv-as', ['--target-env', 'vulkan1.0', join(own, 'where.txt'), '-o', join(own, 'where.frag.spv')], process.env);
    const [w, h] = arg('size', '96x54').split('x').map(Number), cam = camera({ yaw: bearing(arg('yaw', '0'), given.globals), pitch: Number(arg('pitch', '10')), fov: Number(arg('fov', '60')), width: w * 4, height: h * 4 });
    const globals = { ...given.globals, ...lookOf(cam, given.globals._WorldSpaceCameraPos, w * 4, h * 4), _CloudSparse: [0, 0, 2, 0], _CloudTexel: [0.5 / w, 0.5 / h, w * 2, h * 2], _CloudStepScale: 1, _CloudStepsMost: 0 };
    const seq = skyBegun(new Sequence(join(own, 'run'), own), given.textures, folder), reflect = JSON.parse(run(t.cross, [join(own, 'plain.spv'), '--reflect'], t.env)), frames = Math.ceil(asked.counters.length / 4);
    skyReady(seq, reflects, globals);
    seq.target('rays', w, h);
    for (let f = 0; f < frames; f++) {
      seq.target(`counts${f}`, w, h);
      seq.pass('where', reflect, { vert: 'trace.vert.spv', globals: { ...globals, _CloudFrame: f }, outputs: [`counts${f}`, 'rays'], images: {} });
      seq.lines.push(`save counts${f} counts${f}.f32`);
    }
    seq.run(t);
    const places = new Map();
    for (let f = 0; f < frames; f++) {
      const px = seq.read(`counts${f}.f32`);
      asked.counters.slice(f * 4, f * 4 + 4).forEach(({ kind, place }, k) => {
        const row = places.get(place) ?? { sums: 0, reads: 0 };
        for (let i = k; i < px.length; i += 4) row[kind] += px[i] / (w * h);
        places.set(place, row);
      });
    }
    return [...places].sort(([, a], [, b]) => b.sums + 10 * b.reads - a.sums - 10 * a.reads);
  } finally {
    rmSync(own, { recursive: true, force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const rows = spent(), all = (kind) => rows.reduce((sum, [, r]) => sum + r[kind], 0);
  console.log(`a traced dot: ${Math.round(all('sums'))} sums, ${all('reads').toFixed(1)} texture reads`);
  for (const [place, r] of rows.slice(0, Number(arg('top', '40')))) console.log(`${Math.round(r.sums).toString().padStart(7)} ${r.reads.toFixed(1).padStart(7)}  ${place}`);
}
