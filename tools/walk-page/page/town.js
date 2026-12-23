// A town as it was sent, read back: fetches its files, opens the gzip, and gives its facts and its shapes; then lays the shapes that stand in one square of the town into corners ready to be drawn, with their normals worked out here (soft over a curved skin, hard at an edge). No drawing here: the page and its tests both use it.
export const Levels = 3;
const Curved = 1, Indoors = 2;
const Large = 17;
export const Unit = 0.002, Reach = 65.5;

export async function fetched(folder, count, told = () => {}) {
  let done = 0;
  const texts = await Promise.all(Array.from({ length: count }, async (_, i) => {
    const r = await fetch(`${folder}/${i}.json`);
    if (!r.ok) throw new Error(`the town did not come: ${r.status}`);
    const text = await r.json();
    told(++done / count);
    return text;
  }));
  return opened(texts);
}

export async function opened(texts) {
  const bytes = texts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
  const stream = new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'));
  return new Town(new Uint8Array(await new Response(stream).arrayBuffer()));
}

const unfolded = (v) => (v >>> 1) ^ -(v & 1);

export class Town {
  constructor(bytes) {
    const size = new DataView(bytes.buffer, bytes.byteOffset).getUint32(0, true);
    this.facts = JSON.parse(new TextDecoder().decode(bytes.subarray(4, 4 + size)));
    this.bytes = bytes.subarray(4 + size);
    this.shapes = this.read();
    this.grids = this.facts.land.map((g) => this.land(g));
    this.cells = this.squares();
    this.wide = this.widened();
  }

  section(name) {
    const [from, long] = this.facts.sections[name];
    return this.bytes.subarray(from, from + long);
  }

  read() {
    const heads = this.section('heads'), names = this.section('names');
    const low = [0, 1, 2].map((c) => this.section(`low${c}`)), high = [0, 1, 2].map((c) => this.section(`high${c}`));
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
    return this.facts.shapes.map((step) => ({
      step,
      levels: Array.from({ length: Levels }, () => Array.from({ length: head() }, () => {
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
      })),
    }));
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
    for (const g of shape.levels[0])
      for (let i = 0; i < g.at.length; i++) {
        const c = i % 3, v = g.at[i] * shape.step;
        if (v < lo[c]) lo[c] = v;
        if (v > hi[c]) hi[c] = v;
      }
    return Object.assign(shape, { lo, hi });
  }

  squares() {
    const across = this.facts.cell, by = new Map(), folk = this.facts.folk ?? {};
    const hourOf = (i) => Object.keys(folk).find((h) => i >= folk[h][0] && i < folk[h][0] + folk[h][1]) ?? '';
    this.facts.parts.forEach((p, i) => {
      const s = this.boundsOf(this.shapes[p[0]]);
      if (s.lo[0] > s.hi[0]) return;
      const mid = placed(p, (s.lo[0] + s.hi[0]) / 2, (s.lo[1] + s.hi[1]) / 2, (s.lo[2] + s.hi[2]) / 2), hour = hourOf(i);
      const x = Math.floor(mid[0] / across), z = Math.floor(mid[2] / across), wood = this.facts.lookNames[(this.shapes[p[0]].levels[0][0] ?? { look: 0 }).look]?.startsWith('tree ') ? 'wood' : '', large = !hour && !wood && Math.hypot(s.hi[0] - s.lo[0], s.hi[2] - s.lo[2]) > Large, key = large ? `large ${i}` : `${x},${z},${hour}${wood}`;
      if (!by.has(key)) by.set(key, { x, z, hour, wood, from: large ? [mid[0] - Reach, mid[1] - Reach, mid[2] - Reach] : [(x + 0.5) * across - Reach, Math.floor(this.heightAt(mid[0], mid[2])) - 40, (z + 0.5) * across - Reach], parts: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
      const cell = by.get(key);
      cell.parts.push(i);
      for (let k = 0; k < 8; k++) {
        const w = placed(p, k & 1 ? s.hi[0] : s.lo[0], k & 2 ? s.hi[1] : s.lo[1], k & 4 ? s.hi[2] : s.lo[2]);
        for (let c = 0; c < 3; c++) {
          cell.lo[c] = Math.min(cell.lo[c], w[c]);
          cell.hi[c] = Math.max(cell.hi[c], w[c]);
        }
      }
    });
    return [...by.values()];
  }

  widened() {
    const across = 72, by = new Map();
    for (const c of this.cells) {
      if (c.hour) continue;
      const x = Math.floor((c.from[0] + Reach) / across), z = Math.floor((c.from[2] + Reach) / across), key = `${x},${z},${c.wood}`;
      if (!by.has(key)) by.set(key, { wood: c.wood, from: [(x + 0.5) * across - Reach, this.facts.water - 20, (z + 0.5) * across - Reach], cells: [], parts: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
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

  lay(cell, level, within = false) {
    const out = new Laid(cell.from);
    for (const i of cell.parts) {
      const roomed = i < this.facts.names.length;
      if (within && !roomed) continue;
      out.part(this.facts.parts[i], this.shapes[this.facts.parts[i][0]], level, within ? Indoors : 0, !roomed);
    }
    return out.done();
  }

  layOne(i, from) {
    const out = new Laid(from), p = this.facts.parts[i];
    out.part(p, this.shapes[p[0]], 0, Indoors, false);
    return out.done();
  }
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

  part(p, shape, level, wanted, whole) {
    const groups = shape.levels[level].filter((g) => whole || (g.kind & Indoors) === wanted);
    if (!groups.length) return;
    let corners = 0, count = 0;
    for (const g of groups) {
      corners += g.at.length / 3;
      count += g.tri.length;
    }
    const same = new Map(), first = [], at = new Float64Array(corners * 3), tri = new Uint32Array(count), look = new Uint16Array(count / 3), curved = new Uint8Array(count / 3);
    let v = 0, t = 0;
    for (const g of groups) {
      const from = v;
      for (let i = 0; i < g.at.length; i += 3, v++) {
        const key = (g.at[i] + 262144) * 274877906944 + (g.at[i + 1] + 262144) * 524288 + g.at[i + 2] + 262144;
        const was = same.get(key);
        if (was === undefined) same.set(key, v);
        first[v] = was ?? v;
        const w = placed(p, g.at[i] * shape.step, g.at[i + 1] * shape.step, g.at[i + 2] * shape.step);
        at[v * 3] = w[0];
        at[v * 3 + 1] = w[1];
        at[v * 3 + 2] = w[2];
      }
      for (let i = 0; i < g.tri.length; i++) tri[t + i] = first[from + g.tri[i]];
      look.fill(g.look, t / 3, (t + g.tri.length) / 3);
      curved.fill(g.kind & Curved, t / 3, (t + g.tri.length) / 3);
      t += g.tri.length;
    }
    this.lay(at, tri, look, curved, corners);
  }

  lay(at, tri, look, curved, corners) {
    const faces = tri.length / 3, n = new Float32Array(faces * 3), area = new Float32Array(faces), start = new Uint32Array(corners + 2);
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
    const round = new Uint32Array(tri.length);
    for (let i = 0; i < tri.length; i++) round[start[tri[i] + 1]++] = i;
    if (this.corners + tri.length > this.bytes.byteLength / 12 || this.count + tri.length > this.tri.length) this.room(Math.max((this.bytes.byteLength / 12) * 2, this.corners + tri.length), Math.max(this.tri.length * 2, this.count + tri.length));
    const made = [], [fx, fy, fz] = this.from;
    for (let v = 0; v < corners; v++) {
      made.length = 0;
      for (let r = start[v]; r < start[v + 1]; r++) {
        const corner = round[r], f = (corner / 3) | 0, soft = curved[f], x0 = n[f * 3], y0 = n[f * 3 + 1], z0 = n[f * 3 + 2];
        let x = 0, y = 0, z = 0;
        for (let q = start[v]; q < start[v + 1]; q++) {
          const g = (round[q] / 3) | 0, d = n[g * 3] * x0 + n[g * 3 + 1] * y0 + n[g * 3 + 2] * z0;
          if (curved[g] !== soft || d < (soft ? 0.25 : 0.985)) continue;
          x += n[g * 3] * area[g];
          y += n[g * 3 + 1] * area[g];
          z += n[g * 3 + 2] * area[g];
        }
        const m = Math.sqrt(x * x + y * y + z * z) || 1, X = Math.round((x / m) * 127), Y = Math.round((y / m) * 127), Z = Math.round((z / m) * 127), own = look[f];
        let own_ = -1;
        for (const o of made) if (o[1] === X && o[2] === Y && o[3] === Z && o[4] === own) own_ = o[0];
        if (own_ < 0) {
          own_ = this.corners++;
          made.push([own_, X, Y, Z, own]);
          const s = own_ * 6, b = own_ * 12;
          this.at[s] = (at[v * 3] - fx) / Unit;
          this.at[s + 1] = (at[v * 3 + 1] - fy) / Unit;
          this.at[s + 2] = (at[v * 3 + 2] - fz) / Unit;
          this.at[s + 3] = own;
          this.facing[b + 8] = X;
          this.facing[b + 9] = Y;
          this.facing[b + 10] = Z;
        }
        this.tri[this.count + corner] = own_;
      }
    }
    this.count += tri.length;
  }

  done() {
    return { from: this.from, bytes: new Uint8Array(this.bytes, 0, this.corners * 12), tri: this.tri.slice(0, this.count), corners: this.corners };
  }
}
