// The cards far trees are drawn by (602, Look/Shaders/TreePicture.shader), without Unity: a kind's pictures taken by the shader's own pass, then every tree of it round a place drawn as the game draws it, picture and slopes, by this checkout's shader and by another's, dot by dot against each other, and what each asks of the card counted. Usage: TREE_CARDS_TO=<folder> ashorelaid.dll castle-around bay,market ...; node tools/ashore-bench/tree-cards.mjs <that folder> [--was <another checkout's Scripts>] [--size 2560x1440] [--only bay-RedPine-0] [--up <metres above the eye, looking down on the wood>] [--off <metres farther off>] [--aside <metres to the side>] [--sun x,y,z] [--whole <path>] (every kind in one picture, <path>-now.png and <path>-was.png)
import { copyFileSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { passProgram, png } from '../sky-bench/lib.mjs';
import { seenFrom } from '../kit-bench/lib.mjs';
import { countedShader } from './counting.mjs';

const here = dirname(fileURLToPath(import.meta.url)), own = resolve(here, '../../unity/Assets/Boat/Scripts');
const args = process.argv.slice(2), flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const was = flag('--was'), size = flag('--size', '2560x1440').split('x').map(Number), only = flag('--only', ''), above = Number(flag('--up', 0)), off = Number(flag('--off', 0)), aside = Number(flag('--aside', 0)), sun = flag('--sun', '0.4,0.8,-0.45').split(',').map(Number), whole = flag('--whole', ''), folder = resolve(args[0]);
const Sides = 12, Heights = 4, Mips = 5, Slice = 40;
const t = tools();

const givens = 'float4x4 BenchLens;\n#define UNITY_MATRIX_P BenchLens\n#undef UNITY_UV_STARTS_AT_TOP\n#ifndef UNITY_REVERSED_Z\n#define UNITY_REVERSED_Z 1\n#endif\n';
function compiled(scripts, out) {
  mkdirSync(out, { recursive: true });
  const file = join(scripts, 'Look/Shaders/TreePicture.shader'), text = readFileSync(file, 'utf8'), reflects = {};
  for (const [name, index] of [['lit', 0], ['slopes', 2], ['taken', 3]]) {
    const p = passProgram(text, index), src = join(out, `${name}.hlsl`);
    writeFileSync(src, `#define _MAIN_LIGHT_SHADOWS 1\n#define LEAF_LIT 1\n${givens}${p.text}`);
    const made = (stage, entry, at) => {
      run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', `${stage}_6_0`, '-E', entry, ...[join(here, 'include'), dirname(file), join(here, '../sky-bench/include')].flatMap((i) => ['-I', i]), src, '-Fo', join(out, at)], t.env);
      return JSON.parse(run(t.cross, [join(out, at), '--reflect'], t.env));
    };
    reflects[name] = { vert: made('vs', p.vertex, `${name}.vert.spv`), frag: made('ps', p.fragment, `${name}.frag.spv`) };
    if (name !== 'taken') countedShader(run, t, out, name, `${name}.frag.spv`, { left: true });
  }
  return reflects;
}

function step(seq, program, r, { globals, images, places, outputs, depth, wipe = [], draw, adds }) {
  const name = program.replace('-counted', ''), textures = new Map(), samplers = new Map(), lists = new Map();
  for (const stage of [r.vert, r.frag]) {
    for (const i of stage.separate_images ?? []) textures.set(i.binding, i);
    for (const s of stage.separate_samplers ?? []) samplers.set(s.binding, s);
    for (const s of stage.ssbos ?? []) lists.set(s.binding, s);
  }
  seq.pass(program, { ...(r.frag.ubos?.length ? r.frag : r.vert), separate_images: [], separate_samplers: [] }, { vert: `${name}.vert.spv`, globals, outputs, images: {} });
  for (const [at, i] of textures) seq.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'white')}`);
  for (const [at, s] of samplers) seq.lines.push(`sampler ${at} ${s.name === 'sampler_BenchCompare' ? 'clamp linear compare' : 'clamp linear'}`);
  for (const at of lists.keys()) seq.lines.push(`buffer ${at} ${places}`);
  seq.lines.push(`into ${depth}`, ...(adds ? ['over'] : []));
  for (const [target, colour] of wipe) seq.lines.push(`wipe ${target} ${colour.join(' ')}`);
  seq.lines.push(`draw ${draw.mesh} 0 ${draw.count} 0 ${draw.instances ?? 1}`);
}

const plain = (seq) => {
  seq.known = new Set();
  seq.texture('white', { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array([1, 1, 1, 1]) });
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array(4) });
};

const halved = (px, w, h) => {
  const out = new Float32Array((w / 2) * (h / 2) * 4);
  for (let y = 0; y < h / 2; y++) for (let x = 0; x < w / 2; x++) for (let c = 0; c < 4; c++) out[(y * (w / 2) + x) * 4 + c] = (px[(2 * y * w + 2 * x) * 4 + c] + px[(2 * y * w + 2 * x + 1) * 4 + c] + px[((2 * y + 1) * w + 2 * x) * 4 + c] + px[((2 * y + 1) * w + 2 * x + 1) * 4 + c]) / 4;
  return out;
};
const joined = (all) => {
  const out = new Float32Array(all.reduce((n, a) => n + a.length, 0));
  all.reduce((at, a) => (out.set(a, at), at + a.length), 0);
  return out;
};
const mipsOf = (px, w, h, halfFirst) => {
  const all = [];
  let [now, wide, tall] = [px, w, h];
  if (halfFirst) [now, wide, tall] = [halved(now, w, h), w / 2, h / 2];
  const from = [wide, tall];
  for (let m = 0; m < Mips; m++) {
    all.push(now);
    if (m < Mips - 1) [now, wide, tall] = [halved(now, wide, tall), wide / 2, tall / 2];
  }
  return { data: joined(all), width: from[0], height: from[1] };
};

function pictures(shader, tree, work) {
  const dots = tree.tall < 6.5 ? 64 : 128, w = Sides * dots, h = Heights * dots, seq = new Sequence(work, shader.out), size4 = [...tree.size, Math.hypot(...tree.size), dots];
  plain(seq);
  seq.texture('leaves', { dims: 2, width: 2048, height: 1024, depth: 1, mips: 8, channels: 4, wrap: 'clamp', filter: 'linear', path: join(folder, 'leaves.f32') });
  copyFileSync(join(folder, `${tree.name}.bin`), join(work, 'tree.bin'));
  copyFileSync(join(folder, `${tree.name}-tris.bin`), join(work, 'tree-tris.bin'));
  seq.lines.push('mesh tree tree.bin tree-tris.bin 3,3,4,4');
  for (const n of ['colour', 'shape', 'open']) seq.target(n, w, h);
  seq.lines.push(`depth deep ${w} ${h}`);
  for (let view = 0; view < Sides * Heights; view++) step(seq, 'taken', shader.reflects.taken, { globals: { _TreeMiddle: [0, tree.middle, 0, 0], _TreeSize: size4, _TakenView: [view % Sides, Math.floor(view / Sides), 1, 0], _CutAloneFrom: 8 }, images: { _CutSheet: 'leaves' }, outputs: ['colour', 'shape', 'open'], depth: 'deep', wipe: view ? [] : ['colour', 'shape', 'open', 'deep'].map((n) => [n, [0, 0, 0, 0]]), draw: { mesh: 'tree', count: tree.tris } });
  for (const n of ['colour', 'shape', 'open']) seq.lines.push(`save ${n} ${n}-got.f32`);
  seq.run(t);
  const got = Object.fromEntries(['colour', 'shape', 'open'].map((n) => [n, seq.read(`${n}-got.f32`)]));
  return { size4, sheet: { px: got.colour, w, h }, colour: mipsOf(got.colour, w, h), shape: mipsOf(got.shape, w, h, true), open: mipsOf(got.open, w, h, true) };
}

function drawn(shader, kinds, work, outlined, view, litOnly = false) {
  const [w, h] = size, seq = new Sequence(work, shader.out);
  plain(seq);
  kinds.forEach(({ made }, j) => { for (const [n, m] of [['_TreeColour', made.colour], ['_TreeShape', made.shape], ['_TreeOpen', made.open]]) seq.texture(n + j, { dims: 2, width: m.width, height: m.height, depth: 1, mips: Mips, channels: 4, wrap: 'clamp', filter: 'linear', data: m.data }); });
  const levels = 6, corners = outlined ? Array.from({ length: levels }, (_, k) => [-1, k, 0, 1, 1, k, 0, 1]).flat() : [-1, -1, 0, 1, -1, 1, 0, 1, 1, 1, 0, 1, 1, -1, 0, 1];
  const tris = outlined ? Array.from({ length: levels - 1 }, (_, k) => [2 * k, 2 * k + 2, 2 * k + 3, 2 * k, 2 * k + 3, 2 * k + 1]).flat() : [0, 1, 2, 0, 2, 3];
  writeFileSync(join(work, 'card.bin'), Buffer.from(new Float32Array(corners).buffer));
  writeFileSync(join(work, 'card-tris.bin'), Buffer.from(new Int32Array(tris).buffer));
  const slices = kinds.flatMap(({ tree }, j) => {
    const bytes = readFileSync(join(folder, `${tree.name}.places`));
    return Array.from({ length: Math.ceil(tree.trees / Slice) }, (_, k) => ({ j, of: bytes.subarray(k * Slice * 64, Math.min((k + 1) * Slice, tree.trees) * 64) }));
  });
  slices.forEach(({ of }, k) => writeFileSync(join(work, `trees${k}.places`), of));
  seq.lines.push('mesh card card.bin card-tris.bin 4', ...slices.map((_, k) => `places trees${k} trees${k}.places`), `depth deep ${w} ${h}`);
  const seen = seenFrom({ ...view, fov: 60, width: w, height: h, near: 0.1 }), lens = 1 / Math.tan(Math.PI / 6);
  const given = kinds.map(({ tree, made }) => ({
    _TreeMiddle: [0, tree.middle, 0, 0], _TreeSize: made.size4, _TreeOutline: tree.outline, _TreeShaped: 1, _TreeTones: 1, _StandInLine: [12.5 * tree.tall, 0.22, 2, 0.16], unity_MatrixVP: seen.clip, BenchLens: [1, 0, 0, 0, 0, lens, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1], _WorldSpaceCameraPos: view.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h],
    _AlphaToMaskAvailable: 1, _BenchSunWay: [...sun.map((v) => v / Math.hypot(...sun)), 0], _BenchSunLight: sun[1] / Math.hypot(...sun) < 0.4 ? [3, 1.9, 1, 1] : [3, 2.8, 2.5, 1], _BenchHarmonics: [0.5, 0.6, 0.8, 0, 0.1, 0.12, 0.2, 0, ...Array(28).fill(0)], _BenchSkyMean: [0.5, 0.6, 0.8, 0], _FarTreeShade: [0.36, 0.5, 1, 0], _LeafCrown: [0, tree.middle, 0, tree.size[0]], _LeafLets: [0.4, 0.4, tree.size[1], 0], _FarHaze: [0.6, 0.7, 0.8, 1], _Air: [1 / 40000, 0, 0, 0],
  }));
  for (const pass of litOnly ? ['lit'] : ['lit', 'slopes']) {
    for (const n of [pass, `${pass}-counted`]) seq.target(n, w, h);
    slices.forEach(({ j, of }, k) => {
      for (const program of [...(litOnly ? [] : [`${pass}-counted`]), pass])
        step(seq, program, shader.reflects[pass], { globals: given[j], images: { _TreeColour: `_TreeColour${j}`, _TreeShape: `_TreeShape${j}`, _TreeOpen: `_TreeOpen${j}` }, places: `trees${k}`, outputs: [program], depth: 'deep', wipe: k ? [] : [[program, [0, 0, 0, 0]], ...(program === pass && !litOnly ? [] : [['deep', [0, 0, 0, 0]]])], draw: { mesh: 'card', count: tris.length, instances: of.length / 64 }, adds: program !== pass });
    });
    for (const n of litOnly ? [pass] : [pass, `${pass}-counted`]) seq.lines.push(`save ${n} ${n}.f32`);
  }
  seq.run(t);
  if (litOnly) return { lit: { px: seq.read('lit.f32') } };
  return Object.fromEntries(['lit', 'slopes'].map((p) => [p, { px: seq.read(`${p}.f32`), said: asked(seq.read(`${p}-counted.f32`)) }]));
}

const asked = (px) => {
  let sums = 0, reads = 0;
  for (let i = 0; i < px.length; i += 4) (sums += px[i], reads += px[i + 1]);
  return { 'million sums': Math.round(sums / 1e6), 'million reads': Math.round(reads / 1e5) / 10, 'sums a dot of the picture': Math.round(sums / (px.length / 4)) };
};

const against = (a, b) => {
  let over = 0, worst = 0, seen = 0, covered = 0;
  for (let i = 0; i < a.length; i += 4) {
    const one = a[i + 3] > 0 || b[i + 3] > 0 || a[i] !== 0 || b[i] !== 0;
    if (one) seen++;
    if (a[i + 3] !== b[i + 3]) covered++;
    const d = Math.max(...[0, 1, 2, 3].map((c) => Math.abs(Math.min(1, a[i + c]) - Math.min(1, b[i + c]))));
    if (d > 4 / 255) over++;
    worst = Math.max(worst, d);
  }
  return { dots: seen, 'cover another': covered, 'over 4 of 255': over, worst: Math.round(worst * 255) };
};
const picture = (px, w, h, at) => writeFileSync(at, png(w, h, Buffer.from(Uint8Array.from({ length: w * h * 3 }, (_, i) => Math.max(0, Math.min(255, 255 * Math.min(1, px[Math.floor(i / 3) * 4 + (i % 3)]) ** (1 / 2.2)))))));

function seenBy(tree) {
  const away = Math.hypot(tree.at[0] - tree.eye[0], tree.at[2] - tree.eye[2]), back = [(tree.eye[0] - tree.at[0]) / away, (tree.eye[2] - tree.at[2]) / away];
  const eye = [tree.eye[0] + back[0] * off - back[1] * aside, tree.eye[1], tree.eye[2] + back[1] * off + back[0] * aside];
  return above ? { eye: [eye[0], eye[1] + above, eye[2]], at: [eye[0] + (tree.at[0] - eye[0]) * 4, eye[1], eye[2] + (tree.at[2] - eye[2]) * 4] } : { eye, at: tree.at };
}

const shaders = [['now', own], ...(was ? [['was', resolve(was)]] : [])].map(([name, scripts]) => ({ name, outlined: readFileSync(join(scripts, 'Look/Shaders/TreePicture.shader'), 'utf8').includes('_TreeOutline'), out: join(folder, `spv-${name}`), reflects: compiled(scripts, join(folder, `spv-${name}`)) }));
const sum = {}, kinds = [];
for (const file of readdirSync(folder).filter((f) => f.endsWith('.json') && f.startsWith(only))) {
  const tree = JSON.parse(readFileSync(join(folder, file), 'utf8')), work = join(folder, 'work'), made = pictures(shaders[0], tree, work);
  kinds.push({ tree, made });
  if (whole) continue;
  const view = seenBy(tree);
  const all = shaders.map((s) => ({ name: s.name, ...drawn(s, [{ tree, made }], work, s.outlined, view) }));
  console.log(`${tree.name}: ${tree.trees} trees`);
  for (const a of all) for (const p of ['lit', 'slopes']) {
    console.log(`  ${a.name} ${p}: ${JSON.stringify(a[p].said)}`);
    const all = (sum[`${tree.name.split('-')[0]} ${a.name} ${p}`] ??= {});
    for (const [k, v] of Object.entries(a[p].said)) all[k] = Math.round(((all[k] ?? 0) + v) * 10) / 10;
  }
  if (all[1]) for (const p of ['lit', 'slopes']) console.log(`  ${p}: ${JSON.stringify(against(all[0][p].px, all[1][p].px))}`);
  if (only) {
    picture(made.sheet.px, made.sheet.w, made.sheet.h, join(folder, 'sheet.png'));
    for (const a of all) picture(a.lit.px, ...size, join(folder, `${tree.name}-${a.name}.png`));
  }
}
if (whole) for (const s of shaders) {
  const { px } = drawn(s, kinds, join(folder, 'work'), s.outlined, seenBy(kinds[0].tree), true).lit;
  picture(px.map((v, i) => { const c = i % 4, cover = Math.min(1, px[i - c + 3]); return c === 3 ? 1 : v * cover + [0.42, 0.55, 0.72][c] * (1 - cover); }), ...size, `${whole}-${s.name}.png`);
}
for (const [name, all] of Object.entries(sum)) console.log(`all of ${name}: ${JSON.stringify(all)}`);
