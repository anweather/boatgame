// A town as it was sent, read back: fetches its files, opens the gzip, and gives its facts and its shapes; then lays the shapes that stand in one square of the town into corners ready to be drawn, with their normals worked out here (soft over a curved skin, hard at an edge). No drawing here: the page and its tests both use it.
import { Plants } from './flora.js';

const Curved = 1, Indoors = 2;
const Band = 50, Large = 17, Small = 2.6, Bulges = 0.75, Bends = 0.985;
export const Unit = 0.002, Reach = 65.5;

const read = async (folder, names, told = () => {}) => {
  let done = 0;
  return Promise.all(names.map(async (n) => {
    const r = await fetch(`${folder}/${n}.json`);
    if (!r.ok) throw new Error(`the town did not come: ${r.status}`);
    const text = await r.json();
    told(++done / names.length);
    return text;
  }));
};

export async function fetched(folder, count, told = () => {}, across = 0, later = 0) {
  const town = await opened(await read(folder, Array.from({ length: count }, (_, i) => String(i)), told), across);
  if (later) town.follows = () => read(folder, Array.from({ length: later }, (_, i) => `later-${i}`)).then(unzipped);
  return town;
}

export async function unzipped(texts) {
  const bytes = texts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
  return new Uint8Array(await new Response(new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

export async function opened(texts, across = 0) {
  return new Town(await unzipped(texts), across);
}

const unfolded = (v) => (v >>> 1) ^ -(v & 1);

export class Town {
  constructor(bytes, across = 0) {
    const size = new DataView(bytes.buffer, bytes.byteOffset).getUint32(0, true);
    this.facts = JSON.parse(new TextDecoder().decode(bytes.subarray(4, 4 + size)));
    this.bytes = bytes.subarray(4 + size);
    if (this.facts.flora) this.facts.cell = across ? 66 : 48;
    else if (across) this.facts.cell = across;
    this.shapes = this.facts.shapes.map((step) => ({ step }));
    this.read((name) => this.section(name), this.shapes, [0, 1, 2]);
    for (const i of this.facts.late ?? []) this.shapes[i].late = true;
    this.grids = this.facts.land.map((g) => this.land(g));
    this.cells = this.squares();
    this.wide = this.widened();
    this.flora = this.facts.flora ? new Plants(this) : null;
  }

  section(name) {
    if (!this.facts.sections[name] && this.restAt?.[name]) return this.rest.subarray(this.restAt[name][0], this.restAt[name][0] + this.restAt[name][1]);
    const [from, long] = this.facts.sections[name];
    return this.bytes.subarray(from, from + long);
  }

  more(bytes) {
    const size = new DataView(bytes.buffer, bytes.byteOffset).getUint32(0, true), at = JSON.parse(new TextDecoder().decode(bytes.subarray(4, 4 + size))), rest = (this.rest = bytes.subarray(4 + size)), late = (this.facts.late ?? []).map((i) => this.shapes[i]);
    this.restAt = at;
    this.read((name) => rest.subarray(at[name][0], at[name][0] + at[name][1]), late, [0]);
    for (const s of late) Object.assign(s, { late: false, cuts: undefined, weight: undefined, lo: undefined, hi: undefined });
    const parts = new Set(this.facts.parts.flatMap((p, i) => (late.includes(this.shapes[p[0]]) ? [i] : [])));
    const cells = this.cells.filter((c) => c.parts.some((i) => parts.has(i)));
    for (const c of cells) {
      for (const i of c.parts) if (parts.has(i)) this.reaches(c, i);
      if (!c.wide) continue;
      for (let k = 0; k < 3; k++) {
        c.wide.lo[k] = Math.min(c.wide.lo[k], c.lo[k]);
        c.wide.hi[k] = Math.max(c.wide.hi[k], c.hi[k]);
      }
    }
    return { cells, parts };
  }

  read(section, shapes, levels) {
    const heads = section('heads'), names = section('names');
    const low = [0, 1, 2].map((c) => section(`low${c}`)), high = [0, 1, 2].map((c) => section(`high${c}`));
    let h = 0, n = 0, v = 0;
    const head = () => {
      let out = 0, up = 0, b;
      do {
        b = heads[h++];
        out |= (b & 127) << up;
        up += 7;
      } while (b & 128);
      return out;
    };
    for (const shape of shapes) {
      shape.levels ??= [];
      for (const level of levels) shape.levels[level] = Array.from({ length: head() }, () => {
        const look = head(), kind = head(), corners = head(), triangles = head();
        const at = new Int32Array(corners * 3), tri = new Uint32Array(triangles * 3);
        let told = 0;
        for (let t = 0; t < triangles; t++) {
          const f = t * 3;
          for (let k = 0; k < 3; k++) {
            let back = 0, up = 0, b;
            do {
              b = names[n++];
              back |= (b & 127) << up;
              up += 7;
            } while (b & 128);
            const own = told - back;
            tri[f + k] = own;
            if (back) continue;
            told++;
            let other = -1;
            if (k === 2)
              for (let g = f - 3; g >= 0 && g >= f - 6 && other < 0; g -= 3) {
                const a = tri[f], c = tri[f + 1], p = tri[g], q = tri[g + 1], r = tri[g + 2];
                if ((p === a || q === a || r === a) && (p === c || q === c || r === c)) other = p !== a && p !== c ? p : q !== a && q !== c ? q : r;
              }
            for (let c = 0; c < 3; c++) {
              const guess = other >= 0 ? at[tri[f] * 3 + c] + at[tri[f + 1] * 3 + c] - at[other * 3 + c] : k > 0 ? at[tri[f + k - 1] * 3 + c] : own > 0 ? at[(own - 1) * 3 + c] : 0;
              at[own * 3 + c] = guess + unfolded(low[c][v] | (high[c][v] << 8));
            }
            v++;
          }
        }
        return { look, kind, at, tri };
      });
    }
  }

  land(g) {
    const h = this.section(`${g.name}-heights`), c = this.section(`${g.name}-colours`), n = g.wide * g.deep, high = new Float32Array(n), kept = new Int32Array(n), colours = new Uint8Array(n * 4);
    for (let k = 0; k < n; k++) {
      const x = k % g.wide, left = x ? kept[k - 1] : k ? kept[k - g.wide] : 0, up = k >= g.wide ? kept[k - g.wide] : left, corner = x && k >= g.wide ? kept[k - g.wide - 1] : left;
      kept[k] = left + up - corner + unfolded(h[k] | (h[n + k] << 8));
      high[k] = kept[k] * g.high;
    }
    for (let s = 0; s < 4; s++)
      for (let k = 0, was = 0, row = 0; k < n; k++) {
        if (k % g.wide === 0) was = row;
        was += unfolded(c[s * n + k]);
        if (k % g.wide === 0) row = was;
        colours[k * 4 + s] = Math.round((was * 255) / (s < 3 ? g.shades : 15));
      }
    return { ...g, heights: high, colours };
  }

  heightAt(x, z) {
    for (const g of this.grids) {
      const u = (x - g.x) / g.step, v = (z - g.z) / g.step;
      if (u < 0 || v < 0 || u >= g.wide - 1 || v >= g.deep - 1) continue;
      const i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, k = j * g.wide + i, h = g.heights;
      return a >= b ? h[k] + (h[k + 1] - h[k]) * a + (h[k + g.wide + 1] - h[k + 1]) * b : h[k] + (h[k + g.wide + 1] - h[k + g.wide]) * a + (h[k + g.wide] - h[k]) * b;
    }
    return this.facts.water - 9;
  }

  boundsOf(shape) {
    if (shape.lo) return shape;
    const lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
    for (const g of shape.levels[0].length ? shape.levels[0] : shape.levels[1] ?? [])
      for (let i = 0; i < g.at.length; i++) {
        const c = i % 3, v = g.at[i] * shape.step;
        if (v < lo[c]) lo[c] = v;
        if (v > hi[c]) hi[c] = v;
      }
    return Object.assign(shape, { lo, hi });
  }

  squares() {
    const across = this.facts.cell, by = new Map(), folk = this.facts.when ?? {};
    const hourOf = (i) => Object.keys(folk).find((h) => i >= folk[h][0] && i < folk[h][0] + folk[h][1]) ?? '';
    this.facts.parts.forEach((p, i) => {
      const s = this.boundsOf(this.shapes[p[0]]);
      if (s.lo[0] > s.hi[0]) return;
      const mid = placed(p, (s.lo[0] + s.hi[0]) / 2, (s.lo[1] + s.hi[1]) / 2, (s.lo[2] + s.hi[2]) / 2), hour = hourOf(i);
      const x = Math.floor(mid[0] / across), z = Math.floor(mid[2] / across), wood = this.facts.lookNames[(this.shapes[p[0]].levels[0][0] ?? this.shapes[p[0]].levels[1][0] ?? { look: 0 }).look]?.startsWith('tree ') ? 'wood' : '', large = !hour && !wood && Math.hypot(s.hi[0] - s.lo[0], s.hi[2] - s.lo[2]) > Large, band = this.facts.coarse ? Math.floor(mid[1] / Band) : 0, key = large ? `large ${i}` : `${x},${z},${hour}${wood}${band || ''}`;
      if (!by.has(key)) by.set(key, { x, z, hour, wood, from: large ? [mid[0] - Reach, mid[1] - Reach, mid[2] - Reach] : [(x + 0.5) * across - Reach, this.facts.coarse ? band * Band - 40 : Math.floor(this.heightAt(mid[0], mid[2])) - 40, (z + 0.5) * across - Reach], parts: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
      const cell = by.get(key);
      cell.parts.push(i);
      this.reaches(cell, i);
    });
    return [...by.values()];
  }

  reaches(cell, i) {
    const p = this.facts.parts[i], s = this.boundsOf(this.shapes[p[0]]);
    if (s.lo[0] > s.hi[0]) return;
    for (let k = 0; k < 8; k++) {
      const w = placed(p, k & 1 ? s.hi[0] : s.lo[0], k & 2 ? s.hi[1] : s.lo[1], k & 4 ? s.hi[2] : s.lo[2]);
      for (let c = 0; c < 3; c++) {
        cell.lo[c] = Math.min(cell.lo[c], w[c]);
        cell.hi[c] = Math.max(cell.hi[c], w[c]);
      }
    }
  }

  widened() {
    const across = 72, by = new Map();
    for (const c of this.cells) {
      if (c.hour) continue;
      const x = Math.floor((c.from[0] + Reach) / across), z = Math.floor((c.from[2] + Reach) / across), band = this.facts.coarse ? Math.floor((c.lo[1] + c.hi[1]) / 2 / Band) : 0, key = `${x},${z},${c.wood}${band || ''}`;
      if (!by.has(key)) by.set(key, { wood: c.wood, from: [(x + 0.5) * across - Reach, this.facts.coarse ? band * Band - 40 : this.facts.water - 20, (z + 0.5) * across - Reach], cells: [], parts: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
      const w = by.get(key);
      w.cells.push(c);
      w.parts.push(...c.parts);
      c.wide = w;
      for (let k = 0; k < 3; k++) {
        w.lo[k] = Math.min(w.lo[k], c.lo[k]);
        w.hi[k] = Math.max(w.hi[k], c.hi[k]);
      }
    }
    return [...by.values()];
  }

  lay(cell, level, within = false, rounds = false) {
    if (cell.flora) return null;
    const out = new Laid(cell.from);
    for (const i of cell.parts) {
      const roomed = i < this.facts.names.length, p = this.facts.parts[i];
      if (within && !roomed) continue;
      const shape = this.shapes[p[0]], cut = this.cut(shape, level);
      out.part(p, rounds && !roomed ? this.rounded(shape, cut) : cut, within ? Indoors : 0, !roomed);
    }
    return out.done();
  }

  layOne(i, from) {
    const out = new Laid(from), p = this.facts.parts[i];
    out.part(p, this.cut(this.shapes[p[0]], 0), Indoors, false);
    return out.done();
  }

  cut(shape, level) {
    if (shape.late && !level) level = 1;
    shape.cuts ??= [];
    const kept = shape.cuts[level]?.deref?.() ?? null;
    if (kept) return kept;
    const made = cutOf(shape, level);
    this.shaded(shape, level, made);
    shape.cuts[level] = new WeakRef(made);
    return made;
  }

  rounded(shape, cut) {
    const s = this.boundsOf(shape), wide = Math.max(s.hi[0] - s.lo[0], s.hi[1] - s.lo[1], s.hi[2] - s.lo[2]);
    if (wide > Small || !cut.soft.some((v) => v)) return cut;
    return (cut.round ??= roundedOf(cut));
  }

  shaded(shape, level, cut) {
    if (!this.facts.sections.shades || level > 1) return;
    if (!this.shadeFrom) this.shadeFrom = this.facts.shadeAt;
    const s = this.section('shades'), [from, was] = this.shadeFrom[this.shapes.indexOf(shape) * 2 + level], out = new Uint8Array(cut.corners);
    let v = was;
    for (let c = 0; c < cut.corners; c++) {
      const i = from + c;
      v = (v + ((s[i >> 1] >> ((i & 1) * 4)) & 15)) & 7;
      out[c] = Math.round((v / 7) * 127);
    }
    cut.shade = out;
  }
}

function cutOf(shape, level) {
  const groups = shape.levels[level], step = shape.step;
  let corners = 0, count = 0;
  for (const g of groups) {
    corners += g.at.length / 3;
    count += g.tri.length;
  }
  const faces = count / 3, same = new Map(), first = [], at = new Float32Array(corners * 3), tri = new Uint32Array(count), look = new Uint16Array(faces), soft = new Uint8Array(faces), kinds = new Uint8Array(faces);
  let v = 0, t = 0;
  for (const g of groups) {
    const from = v, inner = g.kind & Indoors ? 1 : 0;
    for (let i = 0; i < g.at.length; i += 3, v++) {
      const key = ((g.at[i] + 65536) * 131072 * 131072 + (g.at[i + 1] + 65536) * 131072 + g.at[i + 2] + 65536) * 2 + inner, was = same.get(key);
      if (was === undefined) same.set(key, v);
      first[v] = was ?? v;
      for (let c = 0; c < 3; c++) at[v * 3 + c] = g.at[i + c] * step;
    }
    for (let i = 0; i < g.tri.length; i++) tri[t + i] = first[from + g.tri[i]];
    look.fill(g.look, t / 3, (t + g.tri.length) / 3);
    soft.fill(g.kind & Curved, t / 3, (t + g.tri.length) / 3);
    kinds.fill(g.kind & Indoors, t / 3, (t + g.tri.length) / 3);
    t += g.tri.length;
  }
  const n = new Float32Array(faces * 3), area = new Float32Array(faces), start = new Uint32Array(corners + 2);
  for (let f = 0; f < faces; f++) {
    const a = tri[f * 3] * 3, b = tri[f * 3 + 1] * 3, c = tri[f * 3 + 2] * 3;
    const ux = at[b] - at[a], uy = at[b + 1] - at[a + 1], uz = at[b + 2] - at[a + 2], vx = at[c] - at[a], vy = at[c + 1] - at[a + 1], vz = at[c + 2] - at[a + 2];
    const x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, m = Math.sqrt(x * x + y * y + z * z) || 1e-9;
    n[f * 3] = x / m;
    n[f * 3 + 1] = y / m;
    n[f * 3 + 2] = z / m;
    area[f] = m;
    for (let k = 0; k < 3; k++) start[tri[f * 3 + k] + 2]++;
  }
  for (let i = 2; i < start.length; i++) start[i] += start[i - 1];
  const round = new Uint32Array(count), out = new Uint32Array(count), made = [], from = [], facing = [], looks = [];
  for (let i = 0; i < count; i++) round[start[tri[i] + 1]++] = i;
  for (let p = 0; p < corners; p++) {
    made.length = 0;
    for (let r = start[p]; r < start[p + 1]; r++) {
      const corner = round[r], f = (corner / 3) | 0, bends = soft[f], x0 = n[f * 3], y0 = n[f * 3 + 1], z0 = n[f * 3 + 2];
      let x = 0, y = 0, z = 0;
      for (let q = start[p]; q < start[p + 1]; q++) {
        const g = (round[q] / 3) | 0, d = n[g * 3] * x0 + n[g * 3 + 1] * y0 + n[g * 3 + 2] * z0;
        if (soft[g] !== bends || d < (bends ? 0.25 : 0.985)) continue;
        x += n[g * 3] * area[g];
        y += n[g * 3 + 1] * area[g];
        z += n[g * 3 + 2] * area[g];
      }
      const m = Math.sqrt(x * x + y * y + z * z) || 1, X = Math.round((x / m) * 127), Y = Math.round((y / m) * 127), Z = Math.round((z / m) * 127), own = look[f];
      let k = -1;
      for (const o of made) if (o[1] === X && o[2] === Y && o[3] === Z && o[4] === own) k = o[0];
      if (k < 0) {
        k = from.length;
        made.push([k, X, Y, Z, own]);
        from.push(p);
        facing.push(X, Y, Z);
        looks.push(own);
      }
      out[corner] = k;
    }
  }
  const many = from.length, where = new Float32Array(many * 3), mid = new Float32Array(many * 3), times = new Uint16Array(many);
  from.forEach((p, k) => where.set(at.subarray(p * 3, p * 3 + 3), k * 3));
  for (let f = 0; f < faces; f++)
    for (let k = 0; k < 3; k++) {
      const o = out[f * 3 + k];
      times[o]++;
      for (let c = 0; c < 3; c++) mid[o * 3 + c] += (at[tri[f * 3] * 3 + c] + at[tri[f * 3 + 1] * 3 + c] + at[tri[f * 3 + 2] * 3 + c]) / 3;
    }
  for (let k = 0; k < many; k++) for (let c = 0; c < 3; c++) mid[k * 3 + c] /= times[k] || 1;
  return { corners: many, at: where, mid, facing: Int8Array.from(facing), look: Uint16Array.from(looks), tri: out, soft, kinds, kind: kinds[0] ?? 0, mixed: kinds.some((k) => k !== kinds[0]) };
}

export function roundedOf(cut) {
  const at = Array.from(cut.at), facing = Array.from(cut.facing), look = Array.from(cut.look), shade = Array.from(cut.shade ?? new Uint8Array(cut.corners).fill(127)), tri = [], kinds = [], between = new Map(), whole = new Map(), spot = new Array(cut.corners);
  for (let c = 0; c < cut.corners; c++) {
    const key = `${Math.round(at[c * 3] * 1000)},${Math.round(at[c * 3 + 1] * 1000)},${Math.round(at[c * 3 + 2] * 1000)}`;
    if (!whole.has(key)) whole.set(key, [0, 0, 0]);
    spot[c] = whole.get(key);
  }
  const held = new Set();
  for (let f = 0; f < cut.tri.length / 3; f++) for (let k = 0; k < 3; k++) {
    const c = cut.tri[f * 3 + k];
    if (!cut.soft[f]) held.add(spot[c]);
    for (let x = 0; x < 3; x++) spot[c][x] += facing[c * 3 + x];
  }
  for (const n of whole.values()) {
    const l = Math.hypot(...n) || 1;
    for (let x = 0; x < 3; x++) n[x] /= l;
  }
  const half = (a, b) => {
    const key = a < b ? a * 1e7 + b : b * 1e7 + a, was = between.get(key);
    if (was !== undefined) return was;
    const A = [0, 1, 2].map((c) => at[a * 3 + c]), B = [0, 1, 2].map((c) => at[b * 3 + c]), m = A.map((v, c) => (v + B[c]) / 2), n = [spot[a], spot[b]];
    let made = -1;
    if (!(held.has(n[0]) && held.has(n[1])) && n[0][0] * n[1][0] + n[0][1] * n[1][1] + n[0][2] * n[1][2] < Bends) {
      const [da, db] = [A, B].map((p, k) => n[k].reduce((s, x, c) => s + x * (m[c] - p[c]), 0));
      made = look.length;
      for (let c = 0; c < 3; c++) at.push(m[c] - (Bulges * (n[0][c] * da + n[1][c] * db)) / 2);
      const f = [0, 1, 2].map((c) => facing[a * 3 + c] + facing[b * 3 + c]), l = Math.hypot(...f) || 1;
      facing.push(...f.map((x) => Math.round((x / l) * 127)));
      look.push(look[a]);
      shade.push(Math.round((shade[a] + shade[b]) / 2));
    }
    between.set(key, made);
    return made;
  };
  const put = (kind, ...corners) => {
    tri.push(...corners);
    kinds.push(kind);
  };
  for (let f = 0; f < cut.tri.length / 3; f++) {
    const [a, b, c] = [cut.tri[f * 3], cut.tri[f * 3 + 1], cut.tri[f * 3 + 2]], k = cut.kinds[f];
    const [x, y, z] = cut.soft[f] ? [half(a, b), half(b, c), half(c, a)] : [-1, -1, -1];
    if (x >= 0 && y >= 0 && z >= 0) put(k, a, x, z), put(k, x, b, y), put(k, z, y, c), put(k, x, y, z);
    else if (x >= 0 && y >= 0) put(k, x, b, y), put(k, a, x, y), put(k, a, y, c);
    else if (y >= 0 && z >= 0) put(k, y, c, z), put(k, b, y, z), put(k, b, z, a);
    else if (z >= 0 && x >= 0) put(k, z, a, x), put(k, c, z, x), put(k, c, x, b);
    else if (x >= 0) put(k, a, x, c), put(k, x, b, c);
    else if (y >= 0) put(k, b, y, a), put(k, y, c, a);
    else if (z >= 0) put(k, c, z, b), put(k, z, a, b);
    else put(k, a, b, c);
  }
  return { ...cut, corners: look.length, at: Float32Array.from(at), facing: Int8Array.from(facing), look: Uint16Array.from(look), shade: Uint8Array.from(shade), tri: Uint32Array.from(tri), kinds: Uint8Array.from(kinds), soft: null };
}

export function placed(p, x, y, z) {
  const [, px, py, pz, a, b, c, w, size = 1] = p;
  x *= size;
  y *= size;
  z *= size;
  const tx = 2 * (b * z - c * y), ty = 2 * (c * x - a * z), tz = 2 * (a * y - b * x);
  return [px + x + w * tx + b * tz - c * ty, py + y + w * ty + c * tx - a * tz, pz + z + w * tz + a * ty - b * tx];
}

class Laid {
  constructor(from) {
    this.from = from;
    this.room(4096, 8192);
    this.corners = this.count = 0;
  }

  room(corners, count) {
    const bytes = new ArrayBuffer(corners * 12), tri = new Uint32Array(count);
    if (this.bytes) new Uint8Array(bytes).set(new Uint8Array(this.bytes));
    if (this.tri) tri.set(this.tri.subarray(0, this.count));
    Object.assign(this, { bytes, tri, at: new Uint16Array(bytes), facing: new Int8Array(bytes) });
  }

  part(p, cut, wanted, whole) {
    const many = cut.corners, [, , , , qa, qb, qc, qw, size = 1] = p, [fx, fy, fz] = this.from, first = this.corners, to = whole || !cut.mixed ? null : new Int32Array(many).fill(-1);
    if (!many || (!whole && !cut.mixed && cut.kind !== wanted)) return;
    if (this.corners + many > this.bytes.byteLength / 12 || this.count + cut.tri.length > this.tri.length) this.room(Math.max((this.bytes.byteLength / 12) * 2, this.corners + many), Math.max(this.tri.length * 2, this.count + cut.tri.length));
    const put = (c) => {
      const x = cut.at[c * 3] * size, y = cut.at[c * 3 + 1] * size, z = cut.at[c * 3 + 2] * size, tx = 2 * (qb * z - qc * y), ty = 2 * (qc * x - qa * z), tz = 2 * (qa * y - qb * x), s = this.corners * 6, b = this.corners * 12;
      this.at[s] = (p[1] + x + qw * tx + qb * tz - qc * ty - fx) / Unit;
      this.at[s + 1] = (p[2] + y + qw * ty + qc * tx - qa * tz - fy) / Unit;
      this.at[s + 2] = (p[3] + z + qw * tz + qa * ty - qb * tx - fz) / Unit;
      this.at[s + 3] = cut.look[c];
      const X = cut.facing[c * 3], Y = cut.facing[c * 3 + 1], Z = cut.facing[c * 3 + 2], ux = 2 * (qb * Z - qc * Y), uy = 2 * (qc * X - qa * Z), uz = 2 * (qa * Y - qb * X);
      this.facing[b + 8] = Math.round(X + qw * ux + qb * uz - qc * uy);
      this.facing[b + 9] = Math.round(Y + qw * uy + qc * ux - qa * uz);
      this.facing[b + 10] = Math.round(Z + qw * uz + qa * uy - qb * ux);
      this.facing[b + 11] = cut.shade ? cut.shade[c] : 127;
      return this.corners++;
    };
    if (!to) {
      for (let c = 0; c < many; c++) put(c);
      for (let i = 0; i < cut.tri.length; i++) this.tri[this.count + i] = first + cut.tri[i];
      this.count += cut.tri.length;
      return;
    }
    for (let i = 0; i < cut.tri.length; i++) {
      if (cut.kinds[(i / 3) | 0] !== wanted) continue;
      const c = cut.tri[i];
      if (to[c] < 0) to[c] = put(c);
      this.tri[this.count++] = to[c];
    }
  }

  done() {
    return { from: this.from, bytes: new Uint8Array(this.bytes, 0, this.corners * 12), tri: this.tri.slice(0, this.count), corners: this.corners };
  }
}
