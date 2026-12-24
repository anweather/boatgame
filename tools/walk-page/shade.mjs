// The soft shade of a made town, worked out before it is sent: for every corner of every shape how much of the air within a step of it is taken by what stands round it (its own shape's faces and the ground), so that corners of rooms, undersides of tables and feet of walls are darker; and for every lamp which squares of the box of air (page/light.js) it can see past the walls. Several threads; `shaded(folder)` is called by make.mjs. The corners are told in the order in which page/town.js cuts them.
import { Worker, isMainThread, parentPort, workerData } from 'node:worker_threads';
import { createHash } from 'node:crypto';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { cpus } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { deserialize, serialize } from 'node:v8';
import { Town, placed } from './page/town.js';
import { lampSquares } from './page/light.js';
import { groundIn } from './ways.mjs';

const Reach = 1, Bin = 0.4, Rays = 13, Off = 0.015, Levels = 7;
const golden = Math.PI * (3 - Math.sqrt(5)), fan = Array.from({ length: Rays }, (_, i) => {
  const u = (i + 0.5) / Rays, r = Math.sqrt(u), a = i * golden;
  return [r * Math.cos(a), r * Math.sin(a), Math.sqrt(1 - u)];
});

class Faces {
  constructor(at, tri) {
    const v = (this.v = new Float32Array(tri.length * 3)), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
    for (let i = 0; i < tri.length; i++)
      for (let c = 0; c < 3; c++) {
        const w = (v[i * 3 + c] = at[tri[i] * 3 + c]);
        if (w < lo[c]) lo[c] = w;
        if (w > hi[c]) hi[c] = w;
      }
    let bin = Bin;
    const size = () => lo.map((l, c) => Math.floor(hi[c] / bin) - Math.floor(l / bin) + 1);
    while (size().reduce((p, q) => p * q, 1) > 3e6) bin *= 1.3;
    this.bin = bin;
    this.lo = lo.map((l) => Math.floor(l / bin));
    [this.nx, this.ny, this.nz] = size();
    this.seen = new Uint32Array(tri.length / 3);
    this.stamp = 0;
    const put = [], from = (this.from = new Uint32Array(this.nx * this.ny * this.nz + 1));
    for (let t = 0; t < v.length; t += 9) {
      const l = [0, 1, 2].map((c) => Math.floor(Math.min(v[t + c], v[t + 3 + c], v[t + 6 + c]) / bin)), h = [0, 1, 2].map((c) => Math.floor(Math.max(v[t + c], v[t + 3 + c], v[t + 6 + c]) / bin)), one = l[0] === h[0] && l[1] === h[1] && l[2] === h[2];
      const e = [v[t + 3] - v[t], v[t + 4] - v[t + 1], v[t + 5] - v[t + 2], v[t + 6] - v[t], v[t + 7] - v[t + 1], v[t + 8] - v[t + 2]], n = [e[1] * e[5] - e[2] * e[4], e[2] * e[3] - e[0] * e[5], e[0] * e[4] - e[1] * e[3]], m = Math.hypot(...n) || 1, d = (n[0] * v[t] + n[1] * v[t + 1] + n[2] * v[t + 2]) / m, wide = ((Math.abs(n[0]) + Math.abs(n[1]) + Math.abs(n[2])) / m) * bin * 0.51;
      for (let x = l[0]; x <= h[0]; x++)
        for (let y = l[1]; y <= h[1]; y++)
          for (let z = l[2]; z <= h[2]; z++) {
            if (!one && Math.abs((n[0] * (x + 0.5) * bin + n[1] * (y + 0.5) * bin + n[2] * (z + 0.5) * bin) / m - d) > wide) continue;
            const cell = ((x - this.lo[0]) * this.ny + y - this.lo[1]) * this.nz + z - this.lo[2];
            put.push(cell, t);
            from[cell + 1]++;
          }
    }
    for (let i = 1; i < from.length; i++) from[i] += from[i - 1];
    const next = from.slice(), all = (this.all = new Uint32Array(put.length / 2));
    for (let i = 0; i < put.length; i += 2) all[next[put[i]]++] = put[i + 1];
  }

  hit(ox, oy, oz, dx, dy, dz, most) {
    const v = this.v, Bin = this.bin, { nx, ny, nz, from, all, seen } = this, [lx, ly, lz] = this.lo, stamp = ++this.stamp, sx = dx > 0 ? 1 : -1, sy = dy > 0 ? 1 : -1, sz = dz > 0 ? 1 : -1, ix = Math.abs(1 / (dx || 1e-9)) * Bin, iy = Math.abs(1 / (dy || 1e-9)) * Bin, iz = Math.abs(1 / (dz || 1e-9)) * Bin;
    let x = Math.floor(ox / Bin), y = Math.floor(oy / Bin), z = Math.floor(oz / Bin), tx = (dx > 0 ? x + 1 - ox / Bin : ox / Bin - x) * ix, ty = (dy > 0 ? y + 1 - oy / Bin : oy / Bin - y) * iy, tz = (dz > 0 ? z + 1 - oz / Bin : oz / Bin - z) * iz, best = most, t0 = 0;
    while (t0 < best) {
      const cx = x - lx, cy = y - ly, cz = z - lz;
      if (cx >= 0 && cy >= 0 && cz >= 0 && cx < nx && cy < ny && cz < nz) {
        const cell = (cx * ny + cy) * nz + cz;
        for (let q = from[cell]; q < from[cell + 1]; q++) {
          const t = all[q], one = (t / 9) | 0;
          if (seen[one] === stamp) continue;
          seen[one] = stamp;
          const e1x = v[t + 3] - v[t], e1y = v[t + 4] - v[t + 1], e1z = v[t + 5] - v[t + 2], e2x = v[t + 6] - v[t], e2y = v[t + 7] - v[t + 1], e2z = v[t + 8] - v[t + 2];
          const px = dy * e2z - dz * e2y, py = dz * e2x - dx * e2z, pz = dx * e2y - dy * e2x, det = e1x * px + e1y * py + e1z * pz;
          if (det > -1e-10 && det < 1e-10) continue;
          const qx0 = ox - v[t], qy0 = oy - v[t + 1], qz0 = oz - v[t + 2], a = (qx0 * px + qy0 * py + qz0 * pz) / det;
          if (a < 0 || a > 1) continue;
          const qx = qy0 * e1z - qz0 * e1y, qy = qz0 * e1x - qx0 * e1z, qz = qx0 * e1y - qy0 * e1x, b = (dx * qx + dy * qy + dz * qz) / det;
          if (b < 0 || a + b > 1) continue;
          const k = (e2x * qx + e2y * qy + e2z * qz) / det;
          if (k > 0.004 && k < best) best = k;
        }
      }
      if (tx < ty && tx < tz) {
        t0 = tx;
        tx += ix;
        x += sx;
      } else if (ty < tz) {
        t0 = ty;
        ty += iy;
        y += sy;
      } else {
        t0 = tz;
        tz += iz;
        z += sz;
      }
    }
    return best;
  }
}

function cornersOf(town, s) {
  const shape = town.shapes[s], p = town.facts.parts.find((q) => q[0] === s), out = [];
  const wood = shape.levels[0].length > 0 && shape.levels[0].every((g) => town.facts.lookNames[g.look]?.startsWith('tree '));
  if (!p) return shape.levels.slice(0, 2).map(() => new Uint8Array(0));
  for (let level = 0; level < 2; level++) {
    const cut = town.cut(shape, level);
    if (!cut.corners) {
      out.push(new Uint8Array(0));
      continue;
    }
    if (wood) {
      out.push(new Uint8Array(cut.corners).fill(Levels));
      continue;
    }
    const faces = new Faces(cut.at, cut.tri), shades = new Uint8Array(cut.corners), size = p[8] ?? 1;
    const roomed = level === 0 && town.facts.parts.indexOf(p) < town.facts.names.length, inner = new Uint8Array(cut.corners);
    if (roomed) for (let f = 0; f < cut.kinds.length; f++) if (cut.kinds[f]) for (let k = 0; k < 3; k++) inner[cut.tri[f * 3 + k]] = 1;
    for (let c = 0; c < cut.corners; c++) {
      if (!inner[c]) {
        shades[c] = Levels;
        continue;
      }
      const nx = cut.facing[c * 3] / 127, ny = cut.facing[c * 3 + 1] / 127, nz = cut.facing[c * 3 + 2] / 127, x = cut.at[c * 3] * 0.985 + cut.mid[c * 3] * 0.015 + nx * Off, y = cut.at[c * 3 + 1] * 0.985 + cut.mid[c * 3 + 1] * 0.015 + ny * Off, z = cut.at[c * 3 + 2] * 0.985 + cut.mid[c * 3 + 2] * 0.015 + nz * Off;
      const flat = Math.abs(ny) > 0.9, tx = flat ? 1 : nz, ty = 0, tz = flat ? 0 : -nx, m = Math.hypot(tx, tz), ux = tx / m, uz = tz / m, vx = ny * uz - nz * ty, vy = nz * ux - nx * uz, vz = nx * ty - ny * ux, w = placed(p, x, y, z), over = w[1] - town.heightAt(w[0], w[2]);
      let open = 0;
      for (const [a, b, h] of fan) {
        const dx = ux * a + vx * b + nx * h, dy = vy * b + ny * h, dz = uz * a + vz * b + nz * h;
        let far = faces.hit(x, y, z, dx, dy, dz, Reach);
        if (dy < -0.05 && over > -0.4) far = Math.min(far, Math.max(0, over) / (-dy * size));
        open += Math.min(1, far / Reach);
      }
      shades[c] = Math.round(Math.pow(open / Rays, 0.9) * Levels);
    }
    out.push(shades);
  }
  return out;
}

function lampsSeen(town, from, to) {
  const body = groundIn(town), lamps = town.facts.lamps.slice(from, to), out = [];
  for (const lamp of lamps) {
    const at = [], seen = new Map(), key = (i, j, k) => i * 1048576 + j * 1024 + k, reach = lamp.wide ?? 4 + 7 * Math.min(lamp.size, 3), own = 0.16 + 0.55 * lamp.size;
    for (let x = lamp.at[0] - reach; x <= lamp.at[0] + reach + 4; x += 4) for (let z = lamp.at[2] - reach; z <= lamp.at[2] + reach + 4; z += 4) body.ready(x, z);
    lampSquares(town, lamp, (i, j, k, x, y, z, d) => {
      const off = Math.min(own, d * 0.8) / (d || 1), a = [lamp.at[0] + (x - lamp.at[0]) * off, lamp.at[1] + (y - lamp.at[1]) * off, lamp.at[2] + (z - lamp.at[2]) * off];
      const v = d < own + 0.2 || !body.solid.between(a, [x, y, z]) ? 1 : 0;
      at.push([i, j, k]);
      seen.set(key(i, j, k), v);
    });
    for (const [i, j, k] of at) {
      let v = seen.get(key(i, j, k)) * 3;
      if (!v) {
        let n = 0;
        for (const [a, b, c] of [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]]) n += seen.get(key(i + a, j + b, k + c)) ? 1 : 0;
        v = n > 1 ? 2 : n;
      }
      out.push(v);
    }
  }
  const bytes = new Uint8Array(Math.ceil(out.length / 4));
  out.forEach((v, i) => (bytes[i >> 2] |= v << ((i & 3) * 2)));
  return { bytes, count: out.length };
}

if (!isMainThread) {
  const town = new Town(new Uint8Array(workerData.packet));
  town.more(new Uint8Array(workerData.later));
  parentPort.on('message', ({ kind, from, to }) => {
    if (kind === 'lamps') return parentPort.postMessage({ kind, from, ...lampsSeen(town, from, to) });
    parentPort.postMessage({ kind, from, shapes: Array.from({ length: to - from }, (_, i) => cornersOf(town, from + i)) });
  });
}

export async function shaded(packet, later, kept) {
  const f = new Town(packet).facts, from = Math.min(...Object.values(f.sections).map((x) => x[0])), mark = createHash('sha1').update(later).update(packet.subarray(4 + packet.readUInt32LE(0) + from)).update(JSON.stringify([f.parts, f.shapes, f.names, f.lookNames, f.water, f.canopies, f.lamps.map((l) => (l.wide ? [l.at, l.size, l.wide] : [l.at, l.size]))])).update(readFileSync(fileURLToPath(import.meta.url))).digest('hex'), file = kept && join(kept, 'shade.kept');
  if (file && existsSync(file)) {
    const was = deserialize(readFileSync(file));
    if (was.mark === mark) return was;
  }
  const made = await worked(packet, later);
  if (file) writeFileSync(file, serialize({ ...made, mark }));
  return made;
}

async function worked(packet, later) {
  const sharedLater = new SharedArrayBuffer(later.length);
  new Uint8Array(sharedLater).set(later);
  const shared = new SharedArrayBuffer(packet.length);
  new Uint8Array(shared).set(packet);
  const town = new Town(new Uint8Array(shared)), whole = town.more(new Uint8Array(sharedLater)), jobs = [], threads = Math.max(1, Math.min(4, cpus().length));
  const weigh = town.shapes.map((s) => s.levels[0].reduce((n, g) => n + g.tri.length, 0) + 60);
  for (let from = 0, sum = 0, i = 0; whole && i < weigh.length; i++) {
    sum += weigh[i];
    if (sum > 60000 || i === weigh.length - 1) {
      jobs.push({ kind: 'corners', from, to: i + 1 });
      from = i + 1;
      sum = 0;
    }
  }
  for (let from = 0; from < town.facts.lamps.length; from += 32) jobs.push({ kind: 'lamps', from, to: Math.min(from + 32, town.facts.lamps.length) });
  const shapes = new Map(), lamps = new Map();
  await Promise.all(Array.from({ length: threads }, () => new Promise((done, fails) => {
    const w = new Worker(fileURLToPath(import.meta.url), { workerData: { packet: shared, later: sharedLater } }), next = () => (jobs.length ? w.postMessage(jobs.shift()) : w.terminate().then(done));
    w.on('error', fails);
    w.on('message', (m) => {
      if (m.kind === 'lamps') lamps.set(m.from, m);
      else m.shapes.forEach((s, i) => shapes.set(m.from + i, s));
      next();
    });
    next();
  })));
  const all = town.shapes.flatMap((_, i) => shapes.get(i)), many = all.reduce((n, s) => n + s.length, 0), corners = new Uint8Array(many);
  let o = 0;
  const at = [];
  for (const s of all) {
    at.push([o, o ? corners[o - 1] : 0]);
    corners.set(s, o);
    o += s.length;
  }
  let was = 0;
  const steps = corners.map((v) => {
    const d = (v - was) & 7;
    was = v;
    return d;
  }), folded = new Uint8Array(Math.ceil(many / 2));
  steps.forEach((v, i) => (folded[i >> 1] |= v << ((i & 1) * 4)));
  const seen = [...lamps.keys()].sort((a, b) => a - b).map((k) => lamps.get(k));
  return { at, corners: folded, lamps: Buffer.concat(seen.map((s) => { const b = Buffer.alloc(4 + s.bytes.length); b.writeUInt32LE(s.count); b.set(s.bytes, 4); return b; })), said: `${many.toLocaleString('en')} corners shaded, ${seen.reduce((n, s) => n + s.count, 0).toLocaleString('en')} squares of lamplight` };
}
