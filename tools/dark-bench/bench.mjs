// One step of a picture drawn by a shader of the game's as it stands, on a software Vulkan driver through the sky bench's host, and the beam's own round shape: what hollow.mjs draws the city in the hollow with. Usage: tools/dark-bench/README.md.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';

export function step(seq, reflects, name, { globals, images = {}, outputs = ['-'], depth, wipe = [], draw, over }) {
  const r = reflects[name], textures = new Map(), samplers = new Map();
  for (const s of [r.vert, r.frag]) {
    for (const i of s.separate_images ?? []) textures.set(i.binding, i);
    for (const x of s.separate_samplers ?? []) samplers.set(x.binding, x);
  }
  seq.pass(name, { ...(r.frag.ubos?.length ? r.frag : r.vert), separate_images: [] }, { vert: `${name}.vert.spv`, globals, outputs, images: {} });
  for (const [at, i] of textures) seq.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'white')}`);
  for (const [at, s] of samplers) seq.lines.push(`sampler ${at} ${/compare/i.test(s.name) ? 'clamp linear compare' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : s.name === 'sampler_CaveHollows' || (s.name === 'sampler_BaseMap' && images._BaseMap?.startsWith('paint')) ? 'repeat linear' : 'clamp linear'}`);
  if (depth) seq.lines.push(`into ${depth}`);
  if (over) seq.lines.push('over');
  for (const [target, colour] of wipe) seq.lines.push(`wipe ${target} ${colour.join(' ')}`);
  if (draw) seq.lines.push(`draw ${draw.mesh} ${draw.first ?? 0} ${draw.count} ${draw.cull ? 1 : 0} 1`);
}

export function cylinder(folder) {
  const at = [], tris = [], n = 32;
  for (let y = 0; y < 2; y++) for (let k = 0; k < n; k++) at.push(Math.cos((k * 2 * Math.PI) / n), y, Math.sin((k * 2 * Math.PI) / n));
  for (let k = 0; k < n; k++) tris.push(k, (k + 1) % n, n + k, (k + 1) % n, n + ((k + 1) % n), n + k);
  writeFileSync(join(folder, 'beam.bin'), Buffer.from(new Float32Array(at).buffer));
  writeFileSync(join(folder, 'beam-tris.bin'), Buffer.from(new Uint32Array(tris).buffer));
  return tris.length;
}
