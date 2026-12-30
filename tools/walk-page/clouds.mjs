// Brings the game's own clouds to the browser: the sky's shaders as they stand (Sky/Shaders), compiled by the sky bench's own compiler to SPIR-V and written from there as WebGL2's language by spirv-cross, and what they read (the noise volumes, three weathers' maps, the light of every hour under a full moon and none) from the game's plain C# through the sky bench's Inputs; all into page/clouds/, never changed there. clouds.test.mjs says when the shaders and the files part. Usage: node tools/walk-page/clouds.mjs [shaders|light], with the sky bench's tools (tools/sky-bench/README.md)
import { createHash } from 'node:crypto';
import { execFile } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { availableParallelism, tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { passProgram, looksOf, toHalf } from '../sky-bench/lib.mjs';
import { Named, kindWritten, kindsOf, partsOf } from './cloudkinds.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = join(root, 'unity/Assets/Boat/Scripts'), sky = join(scripts, 'Sky/Shaders'), bench = join(root, 'tools/sky-bench');
export const kept = join(here, 'page/clouds');
const included = join(bench, 'include');

export const Programs = [
  ...kindsOf().map((kind) => [kind.name, 'cloudpasses.shader', 1, partsOf(kind), kind]),
  ['airs', 'cloudpasses.shader', 0, [], {}],
  ['ends-fair', 'cloudpasses.shader', 2, [], { sky: 'broken' }],
  ['ends-storm', 'cloudpasses.shader', 2, [], { sky: 'storm' }],
  ['resolve', 'CloudPass.shader', 1, []],
  ['fields', 'CloudPass.shader', 5, []],
  ['wander', 'CloudPass.shader', 6, []],
  ['warp', 'CloudPass.shader', 7, []],
  ['push', 'CloudPass.shader', 8, []],
  ['table', 'SkyTable.shader', 0, []],
  ['tone', 'ToneCurve.shader', 0, []],
  ['sky', 'Sky.shader', 0, ['SKY_KEPT'], {}],
];

export const Weathers = {
  whole: 'humidity=0.6,overcast=0.95',
  broken: 'humidity=0.8,overcast=0.5',
  storm: 'storm=14@90:0.7,humidity=0.8,overcast=0.5',
};
export const Moons = { full: 0.02, none: 0.5 };
const Seed = 1, World = 1000, Eye = 2250, Place = [60000, 0];
export const Hours = [...new Set([...Array.from({ length: 97 }, (_, i) => i / 4), ...[5, 17].flatMap((h) => Array.from({ length: 41 }, (_, i) => h + i * 0.05))].map((h) => Math.round(h * 100) / 100))].filter((h) => h < 24).sort((a, b) => a - b);

const asText = (file) => readFileSync(file, 'utf8');
const shaderText = (folder, file, read = asText) => (file === 'cloudpasses.shader' ? read(join(folder, 'CloudPass.shader')).replace(/HLSLPROGRAM[\s\S]*?ENDHLSL/g, '') + read(join(here, file)) : read(join(folder, file)));
const Included = /^[ \t]*#[ \t]*include[ \t]+["<]([^">]+)[">]/gm;

function follow(text, from, read, found) {
  for (const [, name] of text.matchAll(Included)) {
    const file = [from, included, sky].map((folder) => join(folder, name)).find((f) => existsSync(f));
    if (!file) throw new Error(`no file ${name}, asked for from ${from}`);
    if (found.has(file)) continue;
    found.set(file, read(file));
    follow(found.get(file), dirname(file), read, found);
  }
  return found;
}

export function sources(read = asText) {
  const sum = createHash('sha256').update(JSON.stringify(Programs)).update(read(join(here, 'cloudkinds.mjs'))), found = new Map();
  for (const [name, file, index] of Programs) {
    const { text } = passProgram(shaderText(sky, file, read), index);
    sum.update(name).update(text);
    follow(text, sky, read, found);
  }
  for (const [file, text] of [...found].sort(([a], [b]) => (a < b ? -1 : 1))) sum.update(file.slice(root.length).replaceAll('\\', '/')).update(text);
  return sum.digest('hex').slice(0, 24);
}

const Pairs = /SPIRV_Cross_Combined(_\w+?)(?:sampler_\w+|SPIRV_Cross_DummySampler)/g;

const Bare = /^\s*(OpCapability (?!Shader\b)|OpExtension )/;

function bared(t, run, spv) {
  const dis = join(dirname(t.dxc), 'spirv-dis'), as = join(dirname(t.dxc), 'spirv-as'), text = `${spv}asm`;
  writeFileSync(text, run(dis, [spv], t.env).split('\n').filter((l) => !Bare.test(l)).join('\n'));
  run(as, ['--preserve-numeric-ids', '--target-env', 'vulkan1.1', text, '-o', spv], t.env);
  return spv;
}

const brief = (w) => {
  const s = String(Number(Number(w).toPrecision(9)));
  return /^\d+$/.test(s) ? `${s}.0` : s;
};

export function shortened(text) {
  const names = new Map(), pictures = new Set();
  const short = text.replace(/\/\/[^\n]*/g, '').replace(Pairs, '$1').replace(/\btype_Globals\b/g, 'Told').replace(/\b_Globals\b/g, 'told').replace(/^uniform \w+ sampler\w+ (\w+);\n/gm, (line, name) => (pictures.has(name) ? '' : (pictures.add(name), line)));
  return short
    .replace(/\b(_\d+|param_var_\w+|in_var_\w+)\b/g, (w) => (w.startsWith('in_var') ? w : names.get(w) ?? names.set(w, `v${names.size.toString(36)}`).get(w)))
    .replace(/(\d\.\d{7})\d+/g, (w) => brief(w))
    .split('\n').map((l) => l.trim()).filter(Boolean).join('\n')
    .replace(/ ?([=+\-*/<>?:,(){};&|]) ?(?!\n)/g, (w, c) => ('+-'.includes(c) ? w : c))
    .replace(/;\n/g, ';').replace(/\{\n/g, '{').replace(/\n\}/g, '}').replace(/\}\n(?!#)/g, '}');
}

async function sideBySide(commands, env) {
  const left = [...commands];
  await Promise.all(Array.from({ length: availableParallelism() }, async () => {
    for (let words; (words = left.shift()); ) await new Promise((done, fails) => execFile(words[0], words.slice(1), { env, maxBuffer: 64 << 20 }, (wrong, out, said) => (wrong ? fails(new Error(`a compile failed:\n${out}${said}`)) : done())));
  }));
}

async function spirvOf(work) {
  const { tools, run } = await import('../sky-bench/bench.mjs');
  const t = tools(), lit = JSON.parse(readFileSync(join(kept, 'light.json'), 'utf8'));
  await sideBySide(Programs.map(([name, file, index, parts, kind]) => {
    const own = kind ? kindWritten(scripts, join(work, name), lit, kind) : sky, p = passProgram(shaderText(own, file), index), src = join(work, `${name}.hlsl`);
    writeFileSync(src, p.text);
    return [t.dxc, '-HV', '2018', '-spirv', '-fvk-use-gl-layout', '-fspv-entrypoint-name=main', '-fcgl', '-T', 'ps_6_0', '-E', p.fragment, ...['SKY_ALL', ...parts].flatMap((d) => ['-D', `${d}=1`]), '-I', join(bench, 'include'), '-I', own, src, '-Fo', join(work, `${name}.spv`)];
  }), t.env);
  return { cross: (args) => run(t.cross, args, t.env), each: Programs.map(([name]) => [name, bared(t, run, join(work, `${name}.spv`))]) };
}

export async function shaders(into = kept) {
  const work = mkdtempSync(join(tmpdir(), 'clouds-'));
  mkdirSync(into, { recursive: true });
  try {
    const all = { from: sources(), programs: {} }, { cross, each } = await spirvOf(work);
    for (const [name, spv] of each) {
      const told = JSON.parse(cross([spv, '--reflect'])), block = told.ubos?.[0], members = block ? told.types[block.type].members : [];
      writeFileSync(join(into, `${name}.glsl`), shortened(cross([spv, '--es', '--version', '300', '--relax-nan-checks'])));
      all.programs[name] = { size: block?.block_size ?? 0, told: Object.fromEntries(members.map((m) => [m.name, [m.offset / 4, m.type, ...(m.array ? [m.array[0], m.array_stride / 4] : [])]])), pictures: (told.separate_images ?? []).map((i) => i.name) };
    }
    writeFileSync(join(into, 'shaders.json'), JSON.stringify(all));
  } finally {
    rmSync(work, { recursive: true });
  }
}

const Most = 900000;
const Halves = ['_CloudNeeds'];
const Eights = ['_CloudShape', '_CloudDetail', '_CloudFoot', '_CirrusWisps', '_CloudRegion', '_CloudRegion2'];
const Alike = ['_CloudShape', '_CloudDetail', '_CloudFoot', '_CirrusWisps', '_AtmoTransmittance', '_AtmoMulti', '_CloudNeeds'];

function pictureOf(name, t, folder) {
  const raw = readFileSync(join(folder, t.file)), floats = new Float32Array(raw.buffer, raw.byteOffset, raw.byteLength / 4);
  const eight = Eights.includes(name);
  if (eight) {
    const skip = name === '_CirrusWisps' ? 1 : 0;
    let texels = 0;
    for (let m = 0; m < (name === '_CloudFoot' ? 1 : t.mips); m++) texels += Math.max(1, t.width >> m) * Math.max(1, t.height >> m) * (t.dims === 3 ? Math.max(1, t.depth >> m) : 1);
    const { file, ...as } = t, from = skip * t.width * t.height * t.channels;
    if (skip) Object.assign(as, { width: t.width / 2, height: t.height / 2, mips: t.mips - 1 });
    return { as: { ...as, eight }, bytes: Buffer.from(Uint8Array.from(floats.subarray(from, texels * t.channels), (v) => Math.round(v * 255))) };
  }
  const { file, ...as } = t;
  if (Halves.includes(name)) return { as: { ...as, half: true }, bytes: Buffer.from(Uint16Array.from(floats, toHalf).buffer) };
  return { as: { ...as, eight }, bytes: Buffer.from(floats.buffer, floats.byteOffset, floats.byteLength) };
}

const packed = (file, into, pictures) => {
  let at = 0;
  const bytes = [], index = {};
  for (const [name, { as, bytes: b }] of Object.entries(pictures)) {
    index[name] = { ...as, at, long: b.length };
    bytes.push(b);
    at += b.length;
  }
  const all = gzipSync(Buffer.concat(bytes), { level: 9 }), files = [];
  for (let k = 0; k * Most < all.length; k++) {
    files.push(`${file}-${k}.gz`);
    writeFileSync(join(into, files[k]), all.subarray(k * Most, (k + 1) * Most));
  }
  return { files, index };
};

export async function light(into = kept) {
  const { tools, plainBuilt } = await import('../sky-bench/bench.mjs');
  const t = tools(), dll = plainBuilt(t), work = mkdtempSync(join(tmpdir(), 'clouds-light-')), looks = looksOf('all').sky;
  mkdirSync(into, { recursive: true });
  const wanted = new Set([...Named, ...Object.values(JSON.parse(readFileSync(join(into, 'shaders.json'), 'utf8')).programs).flatMap((p) => Object.keys(p.told))]);
  try {
    const each = Object.keys(Weathers).flatMap((weather) => Object.keys(Moons).map((moon) => ({ weather, moon })));
    const { spawn } = await import('node:child_process');
    const place = (w, m, i) => join(work, `${w}-${m}-${i}`);
    await Promise.all(Object.keys(Weathers).map((weather) => new Promise((done, fails) => {
      const list = join(work, `${weather}.txt`), own = Object.keys(Moons).flatMap((moon) => Hours.map((hour, i) => [place(weather, moon, i), Seed, World, hour, ...Place, Eye, Weathers[weather], looks, Moons[moon]].join('\t')));
      writeFileSync(list, own.join('\n'));
      const child = spawn(t.dotnet, [dll, 'many', list], { env: t.env, stdio: ['ignore', 'ignore', 'inherit'] });
      child.on('exit', (code) => (code ? fails(new Error(`skyinputs: ${code}`)) : done()));
    })));
    const first = JSON.parse(readFileSync(join(place('whole', 'full', 0), 'inputs.json'), 'utf8'));
    const all = { hours: Hours, seed: Seed, eye: Eye, place: Place, pictures: packed('volumes', into, Object.fromEntries(Alike.filter((n) => first.textures[n]).map((n) => [n, pictureOf(n, first.textures[n], place('whole', 'full', 0))]))), weathers: {}, moons: Moons };
    for (const { weather, moon } of each) {
      const told = Hours.map((_, i) => JSON.parse(readFileSync(join(place(weather, moon, i), 'inputs.json'), 'utf8')));
      const rings = await hazes(told, place(weather, moon, 0), looks);
      told.forEach((x, i) => (x.globals._Haze = rings[i]));
      wanted.add('_Haze');
      const names = Object.keys(told[0].globals).filter((n) => wanted.has(n) && n !== '_FarHaze' && n !== '_WorldSpaceCameraPos'), still = {}, moves = [], rows = [];
      for (const n of names) {
        const v = told.map((x) => x.globals[n]);
        if (v.every((x) => x.every((k, i) => k === v[0][i]))) still[n] = v[0];
        else moves.push([n, v[0].length]);
      }
      for (const x of told) rows.push(...moves.flatMap(([n]) => x.globals[n]));
      const w = (all.weathers[weather] ??= { pictures: packed(weather, into, Object.fromEntries(['_CloudRegion', '_CloudRegion2', '_CloudCeilings', '_CloudWilds'].map((n) => [n, pictureOf(n, told[0].textures[n], place(weather, moon, 0))]))), moons: {} });
      const file = `${weather}-${moon}.gz`;
      writeFileSync(join(into, file), gzipSync(Buffer.from(Float32Array.from(rows).buffer), { level: 9 }));
      w.moons[moon] = { still, moves, file };
    }
    writeFileSync(join(into, 'light.json'), JSON.stringify(all));
  } finally {
    rmSync(work, { recursive: true });
  }
}

const HazeWays = 32;

async function hazes(told, place, looks) {
  const { tools, compiledOnce, Sequence, skyBegun, skyReady, meanOfLooks, partsIn, lookOf } = await import('../sky-bench/bench.mjs'), { camera, partsName } = await import('../sky-bench/lib.mjs');
  const t = tools(), { folder: spv, reflects } = compiledOnce(t, { defines: ['SKY_ALL'] }), run = mkdtempSync(join(tmpdir(), 'clouds-haze-'));
  try {
    const seq = skyBegun(new Sequence(run, spv), told[0].textures, place), view = lookOf(camera({ yaw: 90, pitch: -7, fov: 62, width: 1280, height: 720 }), told[0].globals._WorldSpaceCameraPos, 1280, 720);
    told.forEach(({ globals }, i) => {
      const all = { ...globals, ...view }, program = partsName('line', { flash: partsIn(all).flash });
      skyReady(seq, reflects, all);
      seq.known.delete('_SkyTable');
      seq.known.add('_SkyTable');
      seq.target(`line${i}`, 256, 4);
      seq.pass(program, reflects[program], { vert: `${program}.vert.spv`, globals: { ...all, _HazeLine: [256, 0.003, 4, 0], _HazeGrey: globals._HorizonColor, _CloudStepScale: 1, _CloudStepsMost: 0, _CloudStepsGrow: [1, 0.07] }, outputs: [`line${i}`], images: {} });
      seq.lines.push(`save line${i} line${i}.f32`);
      seq.known.delete('_SkyTable');
    });
    seq.run(t);
    return told.map((_, i) => {
      const ring = meanOfLooks(seq.read(`line${i}.f32`)), each = 256 / HazeWays;
      return Array.from({ length: HazeWays * 3 }, (_, k) => Array.from({ length: each }, (_, j) => ring[(Math.floor(k / 3) * each + j) * 4 + (k % 3)]).reduce((a, b) => a + b, 0) / each);
    });
  } finally {
    rmSync(run, { recursive: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const only = process.argv[2];
  if (only !== 'light') await shaders();
  if (only !== 'shaders') await light();
  for (const f of readdirSync(kept)) console.log(`${f}: ${readFileSync(join(kept, f)).length} bytes`);
}
