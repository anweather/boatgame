// The quarter as it was sent, read back: its pieces fetched and unzipped, its facts, and each named part of its bytes; and the solid one swims against, asked how far any place is from rock or a house, and how the water runs there.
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

export class Solid {
  constructor(deep) {
    const f = deep.facts, s = f.solid;
    this.lo = s.lo;
    this.n = s.n;
    this.cell = s.cell;
    this.fine = s.fine;
    this.rock = new Int8Array(deep.part('solid').buffer);
    this.homes = f.homes.map((h, i) => ({ ...h, d: new Int8Array(deep.part(`solid-${i}`).buffer), c: Math.cos((h.yaw * Math.PI) / 180), s: Math.sin((h.yaw * Math.PI) / 180), r: Math.hypot(...[0, 1, 2].map((k) => Math.max(Math.abs(h.low[k]), Math.abs(h.high[k])))) }));
    this.lines = f.lines.map((l) => ({ ...l, at: deep.floats(`line-${l.name}`) }));
    this.current = f.current;
    this.bells = f.bells;
    this.air = { ...f.air, far: deep.part('toair') };
    this.edge = f.edge;
    this.diving = null;
  }

  static between(d, n, x, y, z) {
    const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z), u = x - i, v = y - j, w = z - k, row = n[0], slab = n[0] * n[1], at = k * slab + j * row + i;
    const a = (d[at] * (1 - u) + d[at + 1] * u) * (1 - v) + (d[at + row] * (1 - u) + d[at + row + 1] * u) * v;
    const b = (d[at + slab] * (1 - u) + d[at + slab + 1] * u) * (1 - v) + (d[at + slab + row] * (1 - u) + d[at + slab + row + 1] * u) * v;
    return a * (1 - w) + b * w;
  }

  off(p) {
    const q = p.map((v, i) => (v - this.lo[i]) / this.cell);
    let d = 3;
    if (q[1] < this.n[1] - 1) d = Solid.between(this.rock, this.n, ...q.map((v, i) => Math.min(Math.max(v, 0), this.n[i] - 1.01))) / 40;
    for (const h of this.homes) {
      const x = p[0] - h.at[0], y = p[1] - h.at[1], z = p[2] - h.at[2];
      if (Math.abs(x) > h.r || Math.abs(z) > h.r || Math.abs(y) > h.r) continue;
      const l = [x * h.c - z * h.s, y, x * h.s + z * h.c].map((v, i) => (v - h.lo[i]) / this.fine);
      if (l.some((v, i) => v < 0 || v >= h.n[i] - 1)) continue;
      d = Math.min(d, Solid.between(h.d, h.n, ...l) / 100);
    }
    return this.diving ? Math.min(d, Solid.shell(p, this.diving.at)) : d;
  }

  static shell(p, at) {
    const y = p[1] - at[1], r = Math.hypot(p[0] - at[0], p[2] - at[2]);
    if (r > 6 || y < -5 || y > 8) return 3;
    if (y < 0) return Math.hypot(y, r - 1.36) - 0.06;
    return Math.max(Math.abs(Math.max((r - 1.36 + 0.17 * Math.min(y, 2)) * 0.98, y - 2.45)) - 0.06, -y);
  }

  out(p) {
    const e = 0.12, g = [0, 1, 2].map((i) => {
      const a = [...p], b = [...p];
      a[i] += e;
      b[i] -= e;
      return this.off(a) - this.off(b);
    }), m = Math.hypot(...g) || 1;
    return g.map((v) => v / m);
  }

  farFromAir(q) {
    const { n, far } = this.air;
    return q.some((v, i) => v < 0 || v >= n[i]) ? 255 : far[(q[2] * n[1] + q[1]) * n[0] + q[0]];
  }

  toAir(p) {
    const { n, lo, cell } = this.air, path = [], near = (at, reach, wide) => {
      let best = null, least = 255;
      const q = at.map((v, i) => Math.round((v - lo[i]) / cell - 0.5));
      for (let c = 0; c < reach ** 3; c++) {
        const o = [c % reach, Math.floor(c / reach) % reach, Math.floor(c / reach / reach)].map((v, i) => q[i] + v - (reach - 1) / 2), to = o.map((v, i) => lo[i] + (v + 0.5) * cell), far = this.farFromAir(o) + 1.2 * Math.hypot(...to.map((v, i) => v - at[i]));
        if (this.farFromAir(o) < 255 && far < least && this.clear(at, to, wide)) [best, least] = [o, far];
      }
      return best;
    };
    let from = [...p];
    if (!near(p, 3, 0.25)) {
      path.push(...this.wayOut(p));
      from = path.at(-1);
    }
    let q = near(from, 3, 0.25) ?? near(from, 3, 0.12) ?? near(from, 5, 0.25) ?? near(from, 3, 0.02) ?? near(from, 5, 0.02) ?? near(from, 5, -9);
    const placed = (o) => o.map((v, i) => lo[i] + (v + 0.5) * cell);
    for (let k = 0; q && k < 200; k++) {
      path.push(placed(q));
      if (this.farFromAir(q) <= 5) break;
      let next = null, least = this.farFromAir(q);
      for (const wide of [0.28, 0.1, 0.02]) for (let c = 0; c < 27 && !(next && c === 0); c++) {
        const o = [q[0] + (c % 3) - 1, q[1] + (Math.floor(c / 3) % 3) - 1, q[2] + Math.floor(c / 9) - 1], far = this.farFromAir(o);
        if (far < least && this.clear(placed(q), placed(o), wide)) [next, least] = [o, far];
      }
      if (!next) break;
      q = next;
    }
    const end = path.at(-1) ?? p, bell = this.bells.reduce((a, b) => (Math.hypot(...b.at.map((v, i) => v - end[i])) < Math.hypot(...a.at.map((v, i) => v - end[i])) ? b : a));
    while (path.length > 1 && Math.hypot(path.at(-1)[0] - bell.at[0], path.at(-1)[2] - bell.at[2]) < bell.wide + 0.4 && path.at(-1)[1] > bell.at[1] - 1.2 && path.at(-1)[1] < bell.at[1] + 4 && Math.hypot(path.at(-2)[0] - bell.at[0], path.at(-2)[2] - bell.at[2]) < 6 && this.clear(path.at(-2), [bell.at[0], bell.at[1] - 1.5, bell.at[2]], 0.2)) path.pop();
    if (Math.hypot(...bell.at.map((v, i) => v - end[i])) < 6) path.push([bell.at[0], bell.at[1] - 1.5, bell.at[2]], [bell.at[0], bell.at[1] + 0.62, bell.at[2]]);
    else path.push([end[0], -0.35, end[2]]);
    return { path, bell: path.at(-1)[1] < -1 ? bell : null };
  }

  wayOut(p) {
    const { lo, cell } = this.air, step = 0.32, key = (o) => (o[0] + 64) * 16384 + (o[1] + 64) * 128 + o[2] + 64, placed = (o) => o.map((v, i) => p[i] + v * step), from = new Map([[key([0, 0, 0]), null]]);
    let last = null;
    for (let ring = [[0, 0, 0]]; ring.length && !last; ) {
      const next = [];
      for (const o of ring) {
        const at = placed(o), q = at.map((v, i) => Math.round((v - lo[i]) / cell - 0.5));
        if (this.farFromAir(q) < 255 && this.clear(at, q.map((v, i) => lo[i] + (v + 0.5) * cell), 0.15)) {
          last = o;
          break;
        }
        for (let c = 0; c < 6; c++) {
          const n = o.map((v, i) => v + (i === c >> 1 ? (c & 1 ? 1 : -1) : 0));
          if (Math.max(...n.map(Math.abs)) > 50 || from.has(key(n)) || this.off(placed(n)) < 0.2) continue;
          from.set(key(n), o);
          next.push(n);
        }
      }
      ring = next;
    }
    if (!last) return [p];
    const all = [];
    for (let o = last; o; o = from.get(key(o))) all.unshift(placed(o));
    const kept = [];
    for (let i = 0; i < all.length - 1; ) {
      let k = all.length - 1;
      while (k > i + 1 && !this.clear(all[i], all[k], 0.15)) k--;
      kept.push(all[(i = k)]);
    }
    return kept.length ? kept : all;
  }

  clear(a, b, wide = 0.25) {
    const m = Math.hypot(...b.map((v, i) => v - a[i]));
    for (let s = 0; s <= m; s += 0.2) if (this.off(a.map((v, i) => v + ((b[i] - v) * s) / (m || 1))) < wide) return false;
    return true;
  }

  turnsBack(p) {
    const edge = this.edge[Math.max(0, Math.min(this.edge.length - 1, Math.round(p[0] - this.lo[0])))], k = (v) => 3.4 * Math.min(1, Math.max(0, v / 9)) ** 1.5;
    return [k(-104 - p[0]) - k(p[0] - 108), k(-57 - p[1]), k(-70 - p[2]) - k(p[2] - Math.max(edge, 30) - 24)];
  }

  runs(p) {
    let off = 1e9, way = [0, 0, 0], line = -1, along = 0;
    this.lines.forEach((l, which) => {
      for (let i = 0; i + 5 < l.at.length; i += 3) {
        const a = l.at, d = Math.hypot(p[0] - a[i], p[1] - a[i + 1], p[2] - a[i + 2]);
        if (d >= off) continue;
        off = d;
        const w = [a[i + 3] - a[i], a[i + 4] - a[i + 1], a[i + 5] - a[i + 2]], m = Math.hypot(...w) || 1;
        way = w.map((v, k) => v / m + (a[i + k] - p[k]) * 0.12);
        line = which;
        along = i / 3;
      }
    });
    const { pace, wide } = this.current, k = pace * Math.min(1, Math.max(0, 1 - (off - wide * 0.5) / wide));
    return { flow: way.map((v) => v * k), off, line, along };
  }

  bell(p) {
    const d = this.diving?.skin;
    if (d && p[1] > d.at[1] - 0.02 && p[1] < d.at[1] + 2.5 && Math.hypot(p[0] - d.at[0], p[2] - d.at[2]) < 1.32) return d;
    return this.bells.find((b) => p[1] > b.at[1] - 0.02 && p[1] < b.at[1] + b.high && Math.hypot(p[0] - b.at[0], p[2] - b.at[2]) < b.wide + 0.3);
  }

  within(p) {
    return this.homes.find((h) => {
      const x = p[0] - h.at[0], y = p[1] - h.at[1], z = p[2] - h.at[2], l = [x * h.c - z * h.s, y, x * h.s + z * h.c];
      return h.kind !== 'Stall' && h.kind !== 'Bell' && h.rooms.some((r) => Math.hypot(...r.map((v, i) => v - p[i])) < 1.9) && l.every((v, i) => v > h.low[i] && v < h.high[i]);
    });
  }
}
