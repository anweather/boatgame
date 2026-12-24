// The quarter as it was sent, read back: its pieces fetched and unzipped, its facts, and each named part of its bytes (the solid one swims against is solid.js's).
import { Solid } from './solid.js';

export async function fetched(folder, count, told = () => {}) {
  let done = 0;
  const texts = await Promise.all(Array.from({ length: count }, async (_, i) => {
    const r = await fetch(`${folder}/${i}.json`);
    if (!r.ok) throw new Error(`the town did not come: ${r.status}`);
    const t = await r.json();
    told(++done / count);
    return t;
  }));
  const bytes = texts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
  return new Deep(new Uint8Array(await new Response(new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer()));
}

export function unlaid(from, wide) {
  const n = from.length / wide, out = new Uint8Array(from.length);
  for (let c = 0; c < wide; c++) {
    let was = 0;
    for (let i = 0; i < n; i++) out[i * wide + c] = was = (was + from[c * n + i]) & 255;
  }
  return out;
}

export class Deep {
  constructor(bytes) {
    const size = new DataView(bytes.buffer).getUint32(0, true);
    this.facts = JSON.parse(new TextDecoder().decode(bytes.subarray(4, 4 + size)));
    this.bytes = bytes;
    this.from = 4 + size;
    this.from += (4 - (this.from % 4)) % 4;
    this.kept = new Map();
    this.solid = new Solid(this);
  }

  part(name) {
    if (this.kept.has(name)) return this.kept.get(name);
    const [at, long, wide] = this.facts.sections[name], raw = this.bytes.subarray(this.from + at, this.from + at + long), out = wide ? unlaid(raw, wide) : raw.slice();
    this.kept.set(name, out);
    return out;
  }

  floats(name) {
    const b = this.part(name);
    return new Float32Array(b.buffer, b.byteOffset, b.byteLength / 4);
  }
}
