// The sums a cave's rock is made of: a hollow is a number at every point, under nothing in the air and over nothing in the stone; passages, rooms and shafts are joined softly, roughened by beds and grain, and made into one skin (surface nets) with no seam in it. Used by hall.mjs, and for hands and figures by shapes.mjs.
export const clamp = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));
export const mix = (a, b, t) => a + (b - a) * t;
export const joined = (a, b, k) => {
  const h = Math.max(k - Math.abs(a - b), 0) / k;
  return Math.min(a, b) - h * h * k * 0.25;
};
export const cut = (a, b, k) => -joined(-a, -b, k);

const seedOf = (x, y, z) => {
  let h = Math.imul(x, 374761393) ^ Math.imul(y, 668265263) ^ Math.imul(z, 2147483647 ^ 1274126177);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967295;
};
export function noise(x, y, z) {
  const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z), f = (t) => t * t * (3 - 2 * t), u = f(x - i), v = f(y - j), w = f(z - k);
  const at = (a, b, c) => seedOf(i + a, j + b, k + c);
  return mix(mix(mix(at(0, 0, 0), at(1, 0, 0), u), mix(at(0, 1, 0), at(1, 1, 0), u), v), mix(mix(at(0, 0, 1), at(1, 0, 1), u), mix(at(0, 1, 1), at(1, 1, 1), u), v), w) * 2 - 1;
}

export function passage(points, sharp = 2.6) {
  const lo = [Infinity, Infinity, Infinity], hi = [-Infinity, -Infinity, -Infinity];
  for (const [x, y, z, w, h] of points)
    for (const [i, a, b] of [[0, x - w, x + w], [1, y - 0.6, y + h + 0.6], [2, z - w, z + w]]) {
      lo[i] = Math.min(lo[i], a);
      hi[i] = Math.max(hi[i], b);
    }
  const f = (x, y, z) => {
    const out = Math.max(lo[0] - x, x - hi[0], lo[1] - y, y - hi[1], lo[2] - z, z - hi[2]);
    if (out > 0.8) return out;
    let best = Infinity;
    for (let i = 0; i + 1 < points.length; i++) {
      const a = points[i], b = points[i + 1], dx = b[0] - a[0], dz = b[2] - a[2], long = dx * dx + dz * dz, raw = ((x - a[0]) * dx + (z - a[2]) * dz) / long, t = clamp(raw), s = t * t * (3 - 2 * t);
      const w = mix(a[3], b[3], s) / 2, h = mix(a[4], b[4], s) / 2, u = Math.hypot(x - a[0] - dx * t, z - a[2] - dz * t) / w, v = Math.abs(y - mix(a[1], b[1], t) - h) / h;
      best = Math.min(best, (Math.pow(Math.pow(u, sharp) + Math.pow(v, sharp), 1 / sharp) - 1) * Math.min(w, h));
    }
    return best;
  };
  return Object.assign(f, { lo, hi });
}

export const shaft = (x0, z0, lo, hi, r) => (x, y, z) => {
  const s = clamp((y - lo) / (hi - lo)), wide = typeof r === 'function' ? r(s) : r;
  return Math.hypot(x - x0, Math.max(lo - y, y - hi, 0), z - z0) - wide;
};
export const room = (c, half, sharp = 3) => (x, y, z) => (Math.pow(Math.pow(Math.abs(x - c[0]) / half[0], sharp) + Math.pow(Math.abs(y - c[1]) / half[1], sharp) + Math.pow(Math.abs(z - c[2]) / half[2], sharp), 1 / sharp) - 1) * Math.min(...half);

export function skin(f, lo, hi, step) {
  const n = [0, 1, 2].map((i) => Math.ceil((hi[i] - lo[i]) / step) + 1), [nx, ny, nz] = n, v = new Float32Array(nx * ny * nz), id = (i, j, k) => (i * ny + j) * nz + k;
  const Big = 6;
  for (let i = 0; i < nx; i += Big)
    for (let j = 0; j < ny; j += Big)
      for (let k = 0; k < nz; k += Big) {
        const half = (Big * step) / 2, mid = f(lo[0] + i * step + half, lo[1] + j * step + half, lo[2] + k * step + half), far = Math.abs(mid) > Big * step * 1.9;
        for (let a = i; a < Math.min(nx, i + Big); a++)
          for (let b = j; b < Math.min(ny, j + Big); b++)
            for (let c = k; c < Math.min(nz, k + Big); c++) v[id(a, b, c)] = far ? mid : f(lo[0] + a * step, lo[1] + b * step, lo[2] + c * step);
      }
  const at = [], tri = [], cell = new Int32Array(nx * ny * nz).fill(-1), E = [[0, 1], [2, 3], [4, 5], [6, 7], [0, 2], [1, 3], [4, 6], [5, 7], [0, 4], [1, 5], [2, 6], [3, 7]];
  for (let i = 0; i + 1 < nx; i++)
    for (let j = 0; j + 1 < ny; j++)
      for (let k = 0; k + 1 < nz; k++) {
        const c = [];
        let inside = 0;
        for (let q = 0; q < 8; q++) {
          const s = v[id(i + (q & 1), j + ((q >> 1) & 1), k + ((q >> 2) & 1))];
          c.push(s);
          if (s < 0) inside++;
        }
        if (inside === 0 || inside === 8) continue;
        let x = 0, y = 0, z = 0, m = 0;
        for (const [a, b] of E) {
          if (c[a] < 0 === c[b] < 0) continue;
          const t = c[a] / (c[a] - c[b]);
          x += mix(a & 1, b & 1, t);
          y += mix((a >> 1) & 1, (b >> 1) & 1, t);
          z += mix((a >> 2) & 1, (b >> 2) & 1, t);
          m++;
        }
        cell[id(i, j, k)] = at.length / 3;
        at.push(lo[0] + (i + x / m) * step, lo[1] + (j + y / m) * step, lo[2] + (k + z / m) * step);
      }
  const quad = (a, b, c, d, turn) => (turn ? tri.push(a, b, c, a, c, d) : tri.push(a, c, b, a, d, c));
  for (let i = 1; i + 1 < nx; i++)
    for (let j = 1; j + 1 < ny; j++)
      for (let k = 1; k + 1 < nz; k++) {
        const s = v[id(i, j, k)] < 0;
        if (s !== v[id(i + 1, j, k)] < 0) quad(cell[id(i, j - 1, k - 1)], cell[id(i, j, k - 1)], cell[id(i, j, k)], cell[id(i, j - 1, k)], s);
        if (s !== v[id(i, j + 1, k)] < 0) quad(cell[id(i - 1, j, k - 1)], cell[id(i - 1, j, k)], cell[id(i, j, k)], cell[id(i, j, k - 1)], s);
        if (s !== v[id(i, j, k + 1)] < 0) quad(cell[id(i - 1, j - 1, k)], cell[id(i, j - 1, k)], cell[id(i, j, k)], cell[id(i - 1, j, k)], s);
      }
  return { at, tri };
}

export function slope(f, x, y, z, e = 0.03) {
  const g = [f(x + e, y, z) - f(x - e, y, z), f(x, y + e, z) - f(x, y - e, z), f(x, y, z + e) - f(x, y, z - e)], l = Math.hypot(...g) || 1;
  return g.map((v) => v / l);
}

export function met(f, from, way, far = 12) {
  for (let s = 0; s < far; s += 0.02) {
    const p = from.map((v, i) => v + way[i] * s);
    if (f(...p) > 0) return p;
  }
  throw new Error(`no rock from ${from} toward ${way}`);
}
