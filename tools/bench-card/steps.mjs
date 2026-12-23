// The list of steps the host plays, as the three benches write it: textures, targets, passes with their globals and pictures, parts by name, the frames that are timed or filmed; and two such lists played by turns in one run.
import { createHash } from 'node:crypto';
import { copyFileSync, linkSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { uniformBlock } from './lib.mjs';
import { hostRun } from './machine.mjs';

const nothing = { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear' };
const blockEdge = 256;

const samplers = {
  sampler_LinearClamp: 'clamp linear', sampler_linear_clamp: 'clamp linear', sampler_PointClamp: 'clamp nearest', sampler_point_clamp: 'clamp nearest', sampler_LinearRepeat: 'repeat linear',
  sampler_LinearClampCompare: 'clamp linear compare', sampler_BaseMap: 'repeat linear', sampler_SeaBed: 'clamp linear', sampler_CloudShadowTex: 'clamp linear',
  sampler_SeaDetail: 'repeat linear slanted', sampler_SeaSmall0: 'repeat linear slanted', sampler_BlitTexture: 'clamp linear',
};

export const newest = (folder, kind = /./) => readdirSync(folder, { withFileTypes: true }).reduce((most, f) => {
  if (['bin', 'obj', 'build'].includes(f.name)) return most;
  const p = join(folder, f.name);
  if (f.isDirectory()) return Math.max(most, newest(p, kind));
  return kind.test(f.name) ? Math.max(most, statSync(p).mtimeMs) : most;
}, 0);

export function laid(from, to) {
  rmSync(to, { force: true });
  try {
    linkSync(from, to);
  } catch {
    copyFileSync(from, to);
  }
}

export class Sequence {
  constructor(folder, compiled) {
    this.folder = folder;
    this.compiled = compiled;
    this.lines = [];
    this.unset = new Set();
    this.missing = new Set();
    this.known = new Set();
    this.files = 0;
    this.blocks = [];
    this.blocksAt = 0;
    this.blockSeen = new Map();
    mkdirSync(folder, { recursive: true });
  }

  texture(name, tex) {
    const file = `${name.replace(/^_/, '')}.f32`;
    if (tex.data) writeFileSync(join(this.folder, file), Buffer.from(tex.data.buffer, tex.data.byteOffset, tex.data.byteLength));
    else laid(tex.path, join(this.folder, file));
    this.lines.push(`tex ${name} ${tex.dims} ${tex.width} ${tex.height} ${tex.depth} ${tex.mips} ${tex.channels} ${tex.wrap} ${tex.filter} ${file}`);
  }

  blacks() {
    this.texture('black', { ...nothing, data: new Float32Array(4) });
    this.texture('black3d', { ...nothing, dims: 3, data: new Float32Array(4) });
    this.texture('blackslices', { ...nothing, dims: 4, depth: 2, data: new Float32Array(8) });
  }

  target(name, width, height, channels = 4, wrap = 'clamp') {
    const line = `target ${name} ${width} ${height} ${channels} ${wrap} linear`;
    if (!this.lines.includes(line)) this.lines.push(line);
  }

  part(name) {
    this.lines.push(`part ${name}`);
  }

  frame() {
    this.lines.push('frame');
  }

  block(bytes) {
    const key = createHash('sha1').update(bytes).digest('latin1');
    if (!this.blockSeen.has(key)) {
      this.blockSeen.set(key, this.blocksAt);
      const room = Math.max(1, Math.ceil(bytes.length / blockEdge)) * blockEdge;
      this.blocks.push(bytes, Buffer.alloc(room - bytes.length));
      this.blocksAt += room;
    }
    return `@${this.blockSeen.get(key)}:${bytes.length}`;
  }

  globals(reflect, globals) {
    const block = uniformBlock(reflect, globals);
    block.unset.forEach((u) => this.unset.add(u));
    return `${block.binding} ${this.block(block.bytes)}`;
  }

  begun(vert, frag, reflect, { globals, push, outputs }) {
    let pushFile = '-';
    if (push) {
      pushFile = `push${this.files++}.bin`;
      writeFileSync(join(this.folder, pushFile), push);
    }
    this.lines.push(`pass ${vert} ${frag}.frag.spv ${this.globals(reflect, globals)} ${pushFile} ${outputs?.length ? outputs.join(',') : '-'}`);
  }

  absent() {
    return 'black';
  }

  binds(reflect, images = {}) {
    for (const image of reflect.separate_images ?? []) {
      const name = images[image.name] ?? (this.known.has(image.name) ? image.name : null);
      if (!name) this.missing.add(image.name);
      this.lines.push(`image ${image.binding} ${name ?? this.absent(image)}`);
    }
    for (const s of reflect.separate_samplers ?? []) {
      if (!samplers[s.name]) throw new Error(`the shader reads a sampler the bench does not know: ${s.name}`);
      this.lines.push(`sampler ${s.binding} ${samplers[s.name]}`);
    }
    for (const image of reflect.images ?? []) this.lines.push(`store ${image.binding} ${images[image.name]}`);
  }

  step(vert, frag, reflect, { globals, push, images, outputs, depth, wipe = [], draw }) {
    this.begun(vert, frag, reflect, { globals, push, outputs });
    this.binds(reflect, images);
    if (depth) this.lines.push(`into ${depth}`);
    for (const [name, colour] of wipe) this.lines.push(`wipe ${name} ${colour.join(' ')}`);
    if (draw) this.lines.push(`draw ${draw.mesh} ${draw.first ?? 0} ${draw.count} ${draw.cull ? 1 : 0}`);
  }

  compute(program, reflect, { globals, images, groups }) {
    this.lines.push(`compute ${program}.comp.spv ${this.globals(reflect, globals)} ${groups.join(' ')}`);
    this.binds(reflect, images);
  }

  filled() {
    for (const spv of readdirSync(this.compiled).filter((f) => f.endsWith('.spv'))) copyFileSync(join(this.compiled, spv), join(this.folder, spv));
    writeFileSync(join(this.folder, 'blocks.bin'), Buffer.concat(this.blocks));
  }

  run(t) {
    this.filled();
    writeFileSync(join(this.folder, 'manifest.txt'), this.lines.join('\n') + '\n');
    return hostRun(t, this.folder);
  }

  read(file) {
    const out = readFileSync(join(this.folder, file));
    return new Float32Array(out.buffer, out.byteOffset, out.byteLength / 4);
  }
}

export function framesOf(lines) {
  const at = lines.flatMap((l, i) => (l === 'frame' ? [i] : [])), savings = lines.filter((l) => l.startsWith('save ')), unsaved = (part) => part.filter((l) => !l.startsWith('save '));
  if (!at.length) throw new Error('nothing here is marked as a frame to time');
  return { before: unsaved(lines.slice(0, at[0])), frames: at.map((from, k) => unsaved(lines.slice(from, at[k + 1]))), kept: savings };
}

export function byTurns(lists, rounds) {
  const all = lists.map(({ name, lines }) => ({ name, ...framesOf(lines) })), out = ['clock'], most = Math.max(...all.map((l) => l.frames.length));
  for (const l of all) out.push(`in ${l.name}`, ...l.before);
  for (let f = 0; f < most; f++) for (const l of f % 2 ? [...all].reverse() : all) if (l.frames[f]) out.push(`in ${l.name}`, ...l.frames[f]);
  for (const l of all) out.push(`in ${l.name}`, ...l.kept);
  if (most === 1) out.push(`again ${rounds}`);
  return out;
}
