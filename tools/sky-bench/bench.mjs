// The sky's pictures drawn without Unity (#1547): Sky.shader's pass and SkyCommon.hlsl as they stand, compiled by dxc to SPIR-V and drawn on a software Vulkan driver (Mesa's lavapipe), with the sky's small table and the tone curve drawn by their own shaders, the inputs from the game's plain code (Inputs/) or from a dump of a running game (dumper/); and a picture set beside a golden view by the golden views' own sums. Usage: tools/sky-bench/README.md.
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync, readdirSync, statSync, copyFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { passProgram, countedMarch, countedTrace, camera, cameraPush, uniformBlock, toneNumbers, linearToRgb, png, horizonRow } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
const shaders = process.env.SKY_BENCH_SHADERS ?? join(root, 'unity/Assets/Boat/Scripts/Sky/Shaders');
const build = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const made = process.env.SKY_BENCH_INPUTS ?? join(build, 'inputs');

function arg(args, name, fallback) {
  const i = args.indexOf(`--${name}`);
  return i >= 0 ? args[i + 1] : fallback;
}

function all(args, name) {
  const out = [];
  args.forEach((a, i) => a === `--${name}` && out.push(args[i + 1]));
  return out;
}

function which(name, guesses) {
  const env = process.env[`SKY_BENCH_${name.toUpperCase().replace('-', '_')}`];
  if (env && existsSync(env)) return env;
  const onPath = spawnSync('sh', ['-c', `command -v ${name}`], { encoding: 'utf8' }).stdout.trim();
  if (onPath) return onPath;
  for (const g of guesses) {
    if (!existsSync(g.dir)) continue;
    for (const d of readdirSync(g.dir).sort().reverse()) {
      const p = join(g.dir, d, g.rest);
      if (existsSync(p)) return p;
    }
  }
  return null;
}

function tools() {
  const sdk = [{ dir: '/opt/vksdk', rest: 'x86_64/bin/dxc' }];
  const dxc = which('dxc', sdk);
  const cross = which('spirv-cross', [{ dir: '/opt/vksdk', rest: 'x86_64/bin/spirv-cross' }]);
  const dotnet = which('dotnet', [{ dir: '/opt', rest: 'dotnet' }]);
  const missing = [];
  if (!dxc) missing.push('dxc (the Vulkan SDK\'s, or SKY_BENCH_DXC)');
  if (!cross) missing.push('spirv-cross (the Vulkan SDK\'s, or SKY_BENCH_SPIRV_CROSS)');
  if (!dotnet) missing.push('dotnet 8');
  if (!existsSync('/usr/include/vulkan/vulkan.h')) missing.push('the Vulkan headers (libvulkan-dev)');
  if (missing.length) throw new Error(`missing: ${missing.join(', ')}; README.md says how to get them`);
  const lib = join(dirname(dxc), '../lib');
  return { dxc, cross, dotnet, env: { ...process.env, LD_LIBRARY_PATH: [lib, process.env.LD_LIBRARY_PATH].filter(Boolean).join(':') } };
}

function run(cmd, args, env) {
  const r = spawnSync(cmd, args, { env, encoding: 'utf8', maxBuffer: 64 << 20 });
  if (r.status !== 0) throw new Error(`${cmd} ${args.join(' ')} failed:\n${r.stdout}${r.stderr}`);
  return r.stdout + r.stderr;
}

const programs = [
  ['sky', 'Sky.shader', 0],
  ['table', 'SkyTable.shader', 0],
  ['tone', 'ToneCurve.shader', 0],
  ['trace', 'CloudPass.shader', 0],
  ['resolve', 'CloudPass.shader', 1],
  ['line', 'CloudPass.shader', 3],
  ['fields', 'CloudPass.shader', 5],
  ['wander', 'CloudPass.shader', 6],
  ['warp', 'CloudPass.shader', 7],
  ['push', 'CloudPass.shader', 8],
];

function compile(t, reuse = false, { defines = [], count = false } = {}) {
  mkdirSync(build, { recursive: true });
  const kept = join(build, 'reflects.json');
  if (reuse && existsSync(kept)) return JSON.parse(readFileSync(kept, 'utf8'));
  const include = join(here, 'include');
  const counting = join(build, 'counted');
  if (count) {
    mkdirSync(counting, { recursive: true });
    writeFileSync(join(counting, 'SkyCommon.hlsl'), countedMarch(readFileSync(join(shaders, 'SkyCommon.hlsl'), 'utf8')));
  }
  const given = [...defines.flatMap((d) => ['-D', `${d}=1`]), ...(count ? ['-D', 'BENCH_COUNT=1', '-I', counting] : [])];
  const dxc = (src, stage, entry, out) =>
    run(t.dxc, ['-spirv', '-fspv-entrypoint-name=main', '-T', `${stage}_6_0`, '-E', entry, ...given, '-I', include, '-I', shaders, src, '-Fo', out], t.env);
  const reflects = {};
  for (const [name, file, index] of programs) {
    if (index >= readFileSync(join(shaders, file), 'utf8').split('HLSLPROGRAM').length - 1) continue;
    const p = passProgram(readFileSync(join(shaders, file), 'utf8'), index);
    const src = join(build, `${name}-pass.hlsl`);
    writeFileSync(src, count && name === 'trace' ? countedTrace(p.text) : p.text);
    dxc(src, 'ps', p.fragment, join(build, `${name}.frag.spv`));
    if (name !== 'sky' && name !== 'table') dxc(src, 'vs', p.vertex, join(build, `${name}.vert.spv`));
    reflects[name] = JSON.parse(run(t.cross, [join(build, `${name}.frag.spv`), '--reflect'], t.env));
  }
  dxc(join(here, 'camera.hlsl'), 'vs', 'BenchVert', join(build, 'camera.vert.spv'));
  dxc(join(here, 'over.hlsl'), 'ps', 'BenchOver', join(build, 'over.frag.spv'));
  reflects.over = JSON.parse(run(t.cross, [join(build, 'over.frag.spv'), '--reflect'], t.env));
  const host = join(build, 'host');
  if (!existsSync(host) || statSync(host).mtimeMs < statSync(join(here, 'host.c')).mtimeMs)
    run('cc', ['-O2', '-o', host, join(here, 'host.c'), '-lvulkan'], t.env);
  writeFileSync(kept, JSON.stringify(reflects));
  return reflects;
}

function inputs(t, view) {
  const key = `seed${view.seed}-w${view.world}-h${view.hour}-x${view.x}-z${view.z}-e${view.eye}${view.weather ? `-${view.weather}` : ''}${view.looks ? `-${view.looks}` : ''}${view.month ? `-m${view.month}` : ''}`;
  const folder = join(made, key);
  if (!existsSync(join(folder, 'inputs.json'))) {
    const dll = join(build, 'skyinputs', 'skyinputs.dll');
    if (!existsSync(dll)) run(t.dotnet, ['build', join(here, 'Inputs'), '-c', 'Release', '-o', join(build, 'skyinputs')], t.env);
    run(t.dotnet, [dll, folder, view.seed, view.world, view.hour, view.x, view.z, view.eye, view.weather, view.looks, view.month], t.env);
  }
  return folder;
}

const looksRead = /^_(CloudFluff|CloudGold|CloudRim|CloudSea|CirrusCombed|Afterglow)=/;
const fieldsRead = ['_CloudFields', '_CloudWander', '_CloudWarp', '_CloudPush'];

class Sequence {
  constructor(folder) {
    this.folder = folder;
    this.lines = [];
    this.unset = new Set();
    this.missing = new Set();
    this.files = 0;
    mkdirSync(folder, { recursive: true });
  }

  texture(name, tex) {
    const file = `${name.replace(/^_/, '')}.f32`;
    if (tex.data) writeFileSync(join(this.folder, file), Buffer.from(tex.data.buffer, tex.data.byteOffset, tex.data.byteLength));
    else copyFileSync(tex.path, join(this.folder, file));
    this.lines.push(`tex ${name} ${tex.dims} ${tex.width} ${tex.height} ${tex.depth} ${tex.mips} ${tex.channels} ${tex.wrap} ${tex.filter} ${file}`);
  }

  target(name, width, height, channels = 4, wrap = 'clamp') {
    this.lines.push(`target ${name} ${width} ${height} ${channels} ${wrap} linear`);
  }

  pass(program, reflect, { vert, globals, push, outputs, images }) {
    const n = this.files++;
    const block = uniformBlock(reflect, globals);
    block.unset.forEach((u) => this.unset.add(u));
    writeFileSync(join(this.folder, `ubo${n}.bin`), block.bytes);
    let pushFile = '-';
    if (push) {
      pushFile = `push${n}.bin`;
      writeFileSync(join(this.folder, pushFile), push);
    }
    this.lines.push(`pass ${vert} ${program}.frag.spv ${block.binding} ubo${n}.bin ${pushFile} ${outputs.join(',')}`);
    const foot = reflect.separate_samplers?.find((s) => s.name === 'sampler_CloudFoot');
    if (foot && !reflect.separate_images.some((i) => i.name === '_CloudFoot')) this.lines.push(`sampler ${foot.binding} _CloudFoot`);
    for (const image of reflect.separate_images) {
      if (fieldsRead.includes(image.name)) {
        if (!this.known.has(image.name)) this.missing.add(image.name);
        this.lines.push(`image ${image.binding} ${this.known.has(image.name) ? image.name : 'black'}`);
        continue;
      }
      const sampler = reflect.separate_samplers.find((s) => s.name === `sampler${image.name}`) ?? reflect.separate_samplers[0];
      const name = images[image.name] ?? (this.known.has(image.name) ? image.name : null);
      if (!name) {
        this.missing.add(image.name);
        this.lines.push(`bind ${image.binding} ${sampler.binding} ${image.type === 'texture3D' ? 'black3d' : 'black'}`);
      } else this.lines.push(`bind ${image.binding} ${sampler.binding} ${name}`);
    }
  }

  run(t) {
    for (const spv of readdirSync(build).filter((f) => f.endsWith('.spv'))) copyFileSync(join(build, spv), join(this.folder, spv));
    writeFileSync(join(this.folder, 'manifest.txt'), this.lines.join('\n') + '\n');
    return run(join(build, 'host'), [this.folder], t.env);
  }

  read(file) {
    const out = readFileSync(join(this.folder, file));
    return new Float32Array(out.buffer, out.byteOffset, out.byteLength / 4);
  }
}

export function counted(px) {
  const rays = [];
  for (let i = 0; i < px.length; i += 4) if (px[i] >= 0) rays.push([px[i], px[i + 1], px[i + 2], px[i + 3]]);
  const of = (k) => {
    const v = rays.map((r) => r[k]).sort((a, b) => a - b);
    return { mean: v.reduce((a, b) => a + b, 0) / Math.max(v.length, 1), p99: v[Math.floor(v.length * 0.99)] ?? 0, worst: v[v.length - 1] ?? 0 };
  };
  return { rays: rays.length, steps: of(0), looks: of(1), cloudReads: of(2), reads: of(3) };
}

const turns = [[0, 0], [1, 1], [1, 0], [0, 1]];

export function lightClouds(cloudsLightCs) {
  const number = (name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f?[,;]`).exec(cloudsLightCs)[1]);
  const sparse = number('Sparse'), order = /Order = \{([^}]+)\}/.exec(cloudsLightCs)[1].split(',').map(Number);
  return { sparse, turns: order.map((k) => [k % sparse, Math.floor(k / sparse)]), scale: number('StepScale'), most: number('StepsMost'), blend: number('Blend'), raysBlend: number('RaysBlend'), untraced: number('UntracedShare') };
}
const cloudScale = 0.5, cloudBlend = 0.15, raysBlend = 0.03, quarterRays = 2.5;

function parseSets(list) {
  const out = {};
  for (const s of list) {
    const [name, values] = s.split('=');
    out[name] = values.split(',').map(Number);
  }
  return out;
}

export function draw(args) {
  const began = Date.now();
  const [width, height] = arg(args, 'size', '1280x720').split('x').map(Number);
  const view = {
    seed: arg(args, 'seed', '1'), world: arg(args, 'world', '2400'), hour: arg(args, 'hour', '12'),
    x: arg(args, 'x', '0'), z: arg(args, 'z', '0'), eye: arg(args, 'eye', '1.7'), weather: arg(args, 'weather', ''), looks: arg(args, 'looks', ''), month: arg(args, 'month', ''),
    yaw: arg(args, 'yaw', '0'), pitch: Number(arg(args, 'pitch', '10')), fov: Number(arg(args, 'fov', '60')),
  };
  const count = args.includes('--count');
  const frames = count ? 1 : Number(arg(args, 'frames', '48'));
  const direct = args.includes('--direct');
  const out = resolve(arg(args, 'out', join(build, 'sky.png')));
  const t = tools();
  const folder = resolve(arg(args, 'inputs', '') || inputs(t, view));
  const given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8'));
  const compiling = Date.now();
  const reflects = compile(t, args.includes('--compiled'), { defines: [...all(args, 'define'), given.keyword ?? ''].filter(Boolean), count });
  const compiled = (Date.now() - compiling) / 1000;
  const sets = parseSets(all(args, 'set'));
  const base = { ...given.globals, ...toneNumbers(readFileSync(join(shaders, '..', 'ToneCurve.cs'), 'utf8')) };
  const seq = new Sequence(join(build, arg(args, 'run', 'run')));
  seq.known = new Set(Object.keys(given.textures));
  for (const [name, tex] of Object.entries(given.textures)) seq.texture(name, { ...tex, path: join(folder, tex.file) });
  const black = { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) };
  seq.texture('black', black);
  seq.texture('black3d', { ...black, dims: 3 });
  const report = { view, frames: direct ? 0 : frames, path: direct ? 'the skybox marching the clouds itself' : 'the cloud pass traced and kept, the skybox laying it in', inputs: folder, made: given.made, here: given.here, seconds: { compile: compiled } };

  const fromDump = given.made?.forward && !args.includes('--yaw');
  if (fromDump) {
    const [fx, fy, fz] = given.made.forward;
    view.yaw = (Math.atan2(fx, fz) * 180) / Math.PI;
    view.pitch = (Math.asin(fy) * 180) / Math.PI;
    view.fov = given.made.fov;
  } else if (view.yaw === 'sun') {
    const [sx, , sz] = given.globals._TrueSun;
    view.yaw = (Math.atan2(sx, sz) * 180) / Math.PI;
  } else view.yaw = Number(view.yaw);
  report.camera = fromDump ? 'the dump\'s' : 'given';
  const cam = camera({ yaw: view.yaw, pitch: view.pitch, fov: view.fov, width, height });
  const viewGlobals = {
    _CloudViewRight: cam.right, _CloudViewUp: cam.up, _CloudViewForward: cam.forward, _CloudViewTan: [cam.tanRight, cam.tanUp],
    _PrevViewRight: cam.right, _PrevViewUp: cam.up, _PrevViewForward: cam.forward, _PrevViewTan: [cam.tanRight, cam.tanUp],
  };
  const eye = base._WorldSpaceCameraPos, tr = cam.tanRight, tu = cam.tanUp;
  viewGlobals._ScaledScreenParams = [width, height, 1 + 1 / width, 1 + 1 / height];
  viewGlobals.unity_MatrixInvVP = [...cam.right.map((v) => v * tr), 0, ...cam.up.map((v) => v * tu), 0, 0, 0, 0, 0, ...cam.forward.map((v, i) => v + eye[i]), 1];
  const g = (more) => ({ ...base, ...viewGlobals, ...more, ...sets });
  const fluffed = g({})._CloudFluff?.[0] > 0 ? [['_CloudFields', 'fields', 1024], ['_CloudWander', 'wander', 256]] : [];
  const baked = [...fluffed, ['_CloudWarp', 'warp', 64], ['_CloudPush', 'push', 64]].filter(([, pass]) => reflects[pass]);
  for (const [name, pass, side] of baked) {
    seq.target(name, side, side, 4, 'repeat');
    seq.pass(pass, reflects[pass], { vert: `${pass}.vert.spv`, globals: g({}), outputs: [name], images: {} });
    seq.known.add(name);
  }

  if (!given.textures._SkyTable) {
    const [tw, th] = base._SkyTableSize ?? [192, 108];
    seq.target('_SkyTable', tw, th);
    seq.pass('table', reflects.table, { vert: 'camera.vert.spv', globals: g({}), push: cameraPush(camera({ yaw: 0, pitch: 0, fov: 60, width: tw, height: th })), outputs: ['_SkyTable'], images: {} });
    seq.known.add('_SkyTable');
  }
  if (args.includes('--line')) {
    const looks = 4, rows = readFileSync(join(shaders, 'CloudPass.shader'), 'utf8').includes('int looks') ? 1 : looks;
    seq.target('line', 256, rows);
    seq.pass('line', reflects.line, { vert: 'line.vert.spv', globals: g({ _HazeLine: [256, 0.003, looks, 0], _HazeGrey: base.unity_FogColor, _CloudStepScale: 1 }), outputs: ['line'], images: {} });
    seq.lines.push('save line line.f32');
    seq.run(t);
    const drawn = seq.read('line.f32');
    return { ways: Array.from({ length: 256 }, (_, i) => [0, 1, 2].map((c) => Array.from({ length: rows }, (_, r) => drawn[(r * 256 + i) * 4 + c]).reduce((a, b) => a + b) / rows)) };
  }
  let clouds = {};
  const how = args.includes('--light') ? lightClouds(readFileSync(join(shaders, '..', 'CloudsLight.cs'), 'utf8'))
    : { sparse: 2, turns, scale: 1, most: 0, blend: cloudBlend, raysBlend: Math.min(1, raysBlend * quarterRays), untraced: 0 };
  if (!direct) {
    const w = Math.max(16, Math.round(width * cloudScale)), h = Math.max(16, Math.round(height * cloudScale));
    const tw = Math.ceil(w / how.sparse), th = Math.ceil(h / how.sparse);
    seq.target('traced', tw, th);
    seq.target('raysTraced', tw, th);
    for (const k of [0, 1]) {
      seq.target(`kept${k}`, w, h);
      seq.target(`raysKept${k}`, w, h);
    }
    const texel = [1 / w, 1 / h, w, h];
    let write = 0;
    for (let f = 0; f < frames; f++) {
      const turn = how.turns[f % how.turns.length];
      const frame = { _CloudFrame: f % 1024, _CloudSparse: [turn[0], turn[1], how.sparse, how.untraced], _CloudTexel: texel, _CloudStepScale: how.scale, _CloudStepsMost: how.most };
      seq.pass('trace', reflects.trace, {
        vert: 'trace.vert.spv', globals: g(frame),
        outputs: ['traced', 'raysTraced'], images: {},
      });
      if (count) {
        seq.lines.push('save traced counted.f32');
        break;
      }
      seq.pass('resolve', reflects.resolve, {
        vert: 'resolve.vert.spv',
        globals: g({ ...frame, _CloudBlend: how.blend, _CloudRaysBlend: how.raysBlend, _CloudHistoryValid: f > 0 ? 1 : 0, _CloudMoved: [0, 0, 0], _CloudStepScale: 1 }),
        outputs: [`kept${write}`, `raysKept${write}`],
        images: { _CloudTraced: 'traced', _CloudHistory: `kept${1 - write}`, _CloudRaysTraced: 'raysTraced', _CloudRaysHistory: `raysKept${1 - write}` },
      });
      write = 1 - write;
    }
    clouds = { _CloudsTex: `kept${1 - write}`, _CloudRaysTex: `raysKept${1 - write}` };
  }
  if (count) {
    seq.run(t);
    return { ...counted(seq.read('counted.f32')), here: given.here };
  }
  seq.target('sky', width, height);
  seq.pass('sky', reflects.sky, {
    vert: 'camera.vert.spv', globals: g(direct ? { _CloudsFromPass: 0, _CloudStepScale: 0.35 } : { _CloudsFromPass: 1, _CloudStepScale: 1 }),
    push: cameraPush(cam), outputs: ['sky'], images: clouds,
  });
  let seen = 'sky';
  if (!direct && g({})._CloudSea?.[0] > 0) {
    seen = 'laid';
    seq.target('laid', width, height);
    seq.pass('over', reflects.over, { vert: 'camera.vert.spv', globals: g({}), push: cameraPush(cam), outputs: ['laid'], images: { _BenchSky: 'sky', _BenchClouds: clouds._CloudsTex } });
  }
  seq.target('toned', width, height);
  seq.pass('tone', reflects.tone, { vert: 'tone.vert.spv', globals: g({}), outputs: ['toned'], images: { _BlitTexture: seen } });
  seq.lines.push('save toned toned.f32');
  const masked = args.includes('--mask') && clouds._CloudsTex;
  if (masked) seq.lines.push(`save ${clouds._CloudsTex} clouds.f32`);
  const drawn = Date.now();
  seq.run(t);
  report.seconds.draw = (Date.now() - drawn) / 1000;
  report.unset = [...seq.unset].sort();
  report.texturesMissing = [...seq.missing].sort();
  mkdirSync(dirname(out), { recursive: true });
  writeFileSync(out, png(width, height, linearToRgb(seq.read('toned.f32'), width, height)));
  if (masked) {
    const w = Math.max(16, Math.round(width * cloudScale)), h = Math.max(16, Math.round(height * cloudScale)), kept = seq.read('clouds.f32');
    const grey = Buffer.alloc(w * h * 3);
    for (let i = 0; i < w * h; i++) grey.fill(Math.round(Math.min(Math.max(1 - kept[i * 4 + 3], 0), 1) * 255), i * 3, i * 3 + 3);
    writeFileSync(out.replace(/\.png$/, '.mask.png'), png(w, h, grey));
  }
  report.picture = out;
  report.horizon = horizonRow(view.pitch, view.fov);
  report.seconds.all = (Date.now() - began) / 1000;
  writeFileSync(out.replace(/\.png$/, '.json'), JSON.stringify(report, null, 1) + '\n');
  return report;
}

export function names() {
  const t = tools();
  const reflects = compile(t, false, { defines: ['SKY_MIXED'] });
  const globals = new Map(), images = new Map();
  for (const r of Object.values(reflects)) {
    const ubo = r.ubos?.[0];
    if (ubo) for (const m of r.types[ubo.type].members) globals.set(m.name, `global ${m.name} ${m.type} ${m.array ? m.array[0] : 1}`);
    for (const i of r.separate_images) images.set(i.name, `texture ${i.name} ${i.type === 'texture3D' ? '3d' : '2d'}`);
  }
  return [...[...globals.keys()].sort().map((k) => globals.get(k)), ...[...images.keys()].sort().map((k) => images.get(k))].join('\n') + '\n';
}

export function compare(args) {
  const [ours, golden, outFolder] = args;
  const name = arg(args, 'name', 'view');
  const horizon = Number(arg(args, 'horizon', 'NaN'));
  const taken = join(outFolder, 'taken');
  mkdirSync(taken, { recursive: true });
  const py = `from PIL import Image; Image.open(${JSON.stringify(ours)}).convert('RGB').resize((640, 360), Image.LANCZOS).save(${JSON.stringify(join(taken, name + '.jpg'))}, quality=92)`;
  execFileSync('python3', ['-c', py]);
  const goldenFolder = join(outFolder, 'golden');
  mkdirSync(goldenFolder, { recursive: true });
  copyFileSync(golden, join(goldenFolder, name + '.jpg'));
  const views = join(outFolder, 'views.json');
  writeFileSync(views, JSON.stringify([{ name, horizon: Number.isFinite(horizon) ? horizon : null }]));
  const res = execFileSync('python3', [join(root, 'tools/check/golden.py'), 'compare', taken, goldenFolder, outFolder, views], { encoding: 'utf8' });
  return JSON.parse(res)[0];
}

const usage = `usage:
  node tools/sky-bench/bench.mjs draw --out <file.png> [--hour 12] [--yaw 0|sun] [--pitch 10] [--fov 60] [--size 1280x720]
       [--seed 1] [--world 2400] [--x 0] [--z 0] [--eye 1.7] [--weather humidity=0.5,overcast=0.6] [--looks cloud-fluff,afterglow] [--set _Name=a,b,c ...] [--inputs <a dump's folder>]
       [--month 0.03] [--define NAME ...] [--count] [--line] [--light] [--frames 48] [--direct] [--compiled] [--run <folder's name>] [--mask]   (--compiled takes the shaders as last compiled; --run lets several draw at once; --mask writes how much of the view the clouds hide beside it)
  node tools/sky-bench/bench.mjs names   (the globals and textures the passes read, for the dumper)
  node tools/sky-bench/bench.mjs compare <ours.png> <golden.jpg> <out folder> [--name <view>] [--horizon <share from the top>]`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  try {
    if (what === 'draw') {
      const r = draw(rest);
      if (rest.includes('--count') || rest.includes('--line')) {
        console.log(JSON.stringify(r));
        process.exit(0);
      }
      console.log(`sky-bench: ${r.picture} in ${r.seconds.all.toFixed(1)} s (compile ${r.seconds.compile.toFixed(1)}, draw ${r.seconds.draw.toFixed(1)}; ${r.path}${r.frames ? `, ${r.frames} frames` : ''})`);
      console.log(`sky-bench: the weather here ${JSON.stringify(r.here)}`);
      console.log(`sky-bench: globals the shader reads and nothing set (left 0): ${r.unset.join(', ') || 'none'}`);
      if (r.texturesMissing.length) console.log(`sky-bench: textures the shader reads and nothing made (left black): ${r.texturesMissing.join(', ')}`);
    } else if (what === 'names') {
      writeFileSync(join(here, 'dumper', 'names.txt'), names());
      console.log('sky-bench: wrote tools/sky-bench/dumper/names.txt');
    } else if (what === 'compare') {
      console.log(JSON.stringify(compare(rest)));
    } else {
      console.log(usage);
      process.exit(what ? 2 : 0);
    }
  } catch (e) {
    console.error(`sky-bench: ${e.message}`);
    process.exit(1);
  }
}
