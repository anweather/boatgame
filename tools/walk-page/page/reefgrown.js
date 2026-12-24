// Grows a reef a piece at a time beside the page's own work: each piece is a list of what the game's ReefGrowing asked for (what, where, how large, its colour and its scatter, `reef.bin`), made here by the game's own ReefShape into corners, and gathered twice coarser for further off. It is a worker; the page's tests call `grown` themselves.
import { Color$, ReefShape$, Vector3$ } from './underrules.js';

export const Things = 16, Coarser = [0, 0.16, 0.5], Unit = 0.002, Corner = 16;
const What = { 0: 'Branching', 5: 'Grass' }, InLife = { 2: 0.5, 3: 0.7, 4: 0.9 }, Roomy = 99;

export function readOf(bytes, many) {
  const b = (k, i) => bytes[k * many + i], half = (k, i) => b(k, i) | (b(k + 1, i) << 8);
  return (i) => ({ what: b(0, i) & 7, lumps: (b(0, i) >> 3) / 40, at: [half(1, i) / 1000, half(3, i) / 1000 - 60, half(5, i) / 1000], size: half(7, i) / 1000, colour: [9, 10, 11].map((k) => (b(k, i) / 255) * 1.2), scatter: (half(12, i) | (half(14, i) << 16)) >>> 0 });
}

export function shaped(read, first, n) {
  const shape = ReefShape$.make(1), ends = [];
  shape.Again(1);
  for (let i = first; i < first + n; i++) {
    const t = read(i), at = Vector3$.make_Single_Single_Single(...t.at), c = Color$.make_Single_Single_Single_Single(...t.colour, 1);
    shape.scatter = t.scatter;
    if (t.what === 1) shape.Boulder(at, t.size, c, t.lumps);
    else if (t.what === 6) shape.Knobbed(at, t.size, c, t.lumps, 0);
    else if (InLife[t.what]) shape.InLife(at, InLife[t.what], t.size, c, Roomy);
    else shape[What[t.what]](at, t.size, c);
    ends.push(shape.verts.length);
  }
  return Object.assign(shape, { ends });
}

function gathered({ at, colour, sway, tris, ends }, cell) {
  const n = at.length / 3, name = new Uint32Array(n), known = new Map(), to = { at: [], colour: [], sway: [], many: [] };
  for (let v = 0, thing = 0; v < n; v++) {
    while (v >= ends[thing]) {
      thing++;
      known.clear();
    }
    const key = (Math.floor(at[v * 3] / cell) + 512) * 1048576 + (Math.floor(at[v * 3 + 1] / cell) + 512) * 1024 + Math.floor(at[v * 3 + 2] / cell) + 512;
    let i = known.get(key);
    if (i === undefined) {
      known.set(key, (i = to.many.length));
      to.at.push(0, 0, 0);
      to.colour.push(0, 0, 0);
      to.sway.push(sway[v * 2], sway[v * 2 + 1]);
      to.many.push(0);
    }
    to.many[i]++;
    for (let c = 0; c < 3; c++) {
      to.at[i * 3 + c] += at[v * 3 + c];
      to.colour[i * 3 + c] += colour[v * 3 + c];
    }
    name[v] = i;
  }
  to.many.forEach((m, i) => {
    for (let c = 0; c < 3; c++) {
      to.at[i * 3 + c] /= m;
      to.colour[i * 3 + c] /= m;
    }
  });
  const seen = new Set(), out = [], all = to.many.length;
  for (let t = 0; t < tris.length; t += 3) {
    const a = name[tris[t]], b = name[tris[t + 1]], c = name[tris[t + 2]];
    if (a === b || b === c || a === c) continue;
    const least = Math.min(a, b, c), most = Math.max(a, b, c), key = (least * all + (a + b + c - least - most)) * all + most;
    if (seen.has(key)) continue;
    seen.add(key);
    out.push(a, b, c);
  }
  return { at: Float32Array.from(to.at), colour: Float32Array.from(to.colour), sway: Float32Array.from(to.sway), tris: Uint32Array.from(out) };
}

function packed({ at, colour, sway, tris }) {
  const n = at.length / 3, normal = new Float32Array(n * 3);
  for (let t = 0; t < tris.length; t += 3) {
    const [a, b, c] = [tris[t] * 3, tris[t + 1] * 3, tris[t + 2] * 3], ux = at[b] - at[a], uy = at[b + 1] - at[a + 1], uz = at[b + 2] - at[a + 2], vx = at[c] - at[a], vy = at[c + 1] - at[a + 1], vz = at[c + 2] - at[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
    for (const k of [a, b, c]) {
      normal[k] += x;
      normal[k + 1] += y;
      normal[k + 2] += z;
    }
  }
  const bytes = new ArrayBuffer(n * Corner), half = new Int16Array(bytes), whole = new Uint8Array(bytes), own = new Int8Array(bytes);
  for (let v = 0; v < n; v++) {
    const long = Math.hypot(normal[v * 3], normal[v * 3 + 1], normal[v * 3 + 2]) || 1;
    for (let c = 0; c < 3; c++) {
      half[v * 8 + c] = Math.round(at[v * 3 + c] / Unit);
      own[v * 16 + 8 + c] = Math.round((normal[v * 3 + c] / long) * 127);
      whole[v * 16 + 12 + c] = Math.round(Math.sqrt(Math.min(1, colour[v * 3 + c])) * 255);
    }
    own[v * 16 + 11] = Math.round(Math.min(1, sway[v * 2]) * 127);
    whole[v * 16 + 15] = Math.round((((sway[v * 2 + 1] / 6.2831853) % 1) + 1) % 1 * 255);
  }
  return { bytes, tris };
}

export function grown(read, first, n) {
  const s = shaped(read, first, n), m = s.verts.length, whole = { ends: s.ends, at: new Float32Array(m * 3), colour: new Float32Array(m * 3), sway: new Float32Array(m * 2), tris: Uint32Array.from(s.tris) };
  for (let v = 0; v < m; v++) {
    const p = s.verts[v], c = s.colors[v];
    whole.at.set([p.x, p.y, p.z], v * 3);
    whole.colour.set([c.r, c.g, c.b], v * 3);
    whole.sway.set([s.sway[v].x, s.sway[v].y], v * 2);
  }
  return Coarser.map((cell) => packed(cell ? gathered(whole, cell) : whole));
}

if (typeof WorkerGlobalScope !== 'undefined' && self instanceof WorkerGlobalScope) {
  let read = null;
  self.onmessage = ({ data }) => {
    if (data.bytes) {
      read = readOf(data.bytes, data.many);
      return;
    }
    const levels = grown(read, data.first, data.n);
    self.postMessage({ i: data.i, levels }, levels.flatMap((l) => [l.bytes, l.tris.buffer]));
  };
}
