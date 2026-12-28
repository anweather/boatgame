// The few things the chair's page lays into the town by itself, as plain corners in the way of the maker's loose things: the brass line of the day with its studs, and at its end the last seat, a hollowed white stone polished by backs, up which the line goes on.
const Grain = 4000;

class Shape {
  constructor() {
    Object.assign(this, { at: [], ends: [] });
  }

  four(look, tint, a, b, c, d, out) {
    const u = b.map((v, i) => v - a[i]), w = d.map((v, i) => v - a[i]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], long = Math.hypot(...n) || 1, side = out && n.reduce((s, v, i) => s + v * out[i], 0) < 0 ? -1 : 1, first = this.at.length;
    for (const p of [a, b, c, d]) this.at.push([p, look, tint, n.map((v) => (v / long) * side)]);
    this.ends.push(first, first + 1, first + 2, first, first + 2, first + 3);
  }

  smooth(look, tint, a, b, c, d, normals) {
    const first = this.at.length;
    [a, b, c, d].forEach((p, i) => this.at.push([p, look, tint, normals[i]]));
    this.ends.push(first, first + 1, first + 2, first, first + 2, first + 3);
  }

  told() {
    const bytes = new ArrayBuffer(this.at.length * 12), s = new Int16Array(bytes), u = new Uint8Array(bytes), i8 = new Int8Array(bytes);
    this.at.forEach(([p, look, tint, n], k) => {
      for (let c = 0; c < 3; c++) {
        s[k * 6 + c] = Math.round(p[c] * Grain);
        i8[k * 12 + 8 + c] = Math.round(n[c] * 127);
      }
      u[k * 12 + 6] = look;
      u[k * 12 + 7] = tint;
    });
    return [new Uint8Array(bytes), new Uint16Array(this.ends)];
  }
}

function stud(s, look, [x, y, z], r, up = [0, 1, 0], right = [1, 0, 0]) {
  const on = [up[1] * right[2] - up[2] * right[1], up[2] * right[0] - up[0] * right[2], up[0] * right[1] - up[1] * right[0]], at = (a, w, h) => [x, y, z].map((v, i) => v + (right[i] * Math.cos(a) + on[i] * Math.sin(a)) * w + up[i] * h), n = (a, flat) => right.map((v, i) => (v * Math.cos(a) + on[i] * Math.sin(a)) * flat + up[i] * Math.sqrt(1 - flat * flat));
  for (let i = 0; i < 12; i++) {
    const a = (i / 12) * Math.PI * 2, b = ((i + 1) / 12) * Math.PI * 2;
    s.smooth(look, 220, at(a, r, 0), at(b, r, 0), at(b, r * 0.8, r * 0.28), at(a, r * 0.8, r * 0.28), [n(a, 0.8), n(b, 0.8), n(b, 0.4), n(a, 0.4)]);
    s.smooth(look, 235, at(a, r * 0.8, r * 0.28), at(b, r * 0.8, r * 0.28), at(b, 0, r * 0.36), at(a, 0, r * 0.36), [n(a, 0.4), n(b, 0.4), up, up]);
  }
}

export function line(looks, floor, from, to, z, studs) {
  const out = [], brass = looks.indexOf('brass');
  for (let x = from; x < to; x += 6) {
    const s = new Shape(), end = Math.min(to, x + 6), at = [x, floor(x, z), z];
    for (let a = x; a < end - 1e-6; a += 0.5) {
      const b = Math.min(end, a + 0.5), ya = floor(a, z) - at[1] + 0.022, yb = floor(b, z) - at[1] + 0.022;
      s.four(brass, 200, [a - x, ya, -0.035], [b - x, yb, -0.035], [b - x, yb, 0.035], [a - x, ya, 0.035], [0, 1, 0]);
    }
    for (const p of studs) if (p.x >= x && p.x < end) stud(s, brass, [p.x - x, floor(p.x, z) - at[1] + 0.012, 0], p.great ? 0.15 : 0.085);
    out.push({ at, shape: s.told() });
  }
  return out;
}

export function niche(looks, high) {
  const s = new Shape(), white = looks.indexOf('white'), brass = looks.indexOf('brass'), Parts = 14, Rows = 12, wide = 1.12, deep = 0.5;
  const top = (u) => high * (1 - 0.16 * u * u), wall = (u, v, back) => {
    const y = top(u) * v, shrinks = 1 - 0.16 * v, x = u * wide * shrinks, curve = deep * (Math.sqrt(Math.max(0, 1 - u * u * 0.86)) - 0.37) * (1 - 0.35 * v), lean = -0.16 * v * v, worn = 0.05 * Math.exp(-(((y - 0.85) / 0.45) ** 2)) * Math.exp(-u * u * 7);
    return back ? [x * (1.12 - 0.05 * v), y + 0.02, lean - 0.66 + 0.18 * v - 0.12 * (1 - u * u)] : [x, y, lean - curve + 0.12 - worn];
  };
  const normal = (u, v, back) => {
    const e = 0.02, a = wall(Math.max(-1, u - e), v, back), b = wall(Math.min(1, u + e), v, back), c = wall(u, Math.max(0, v - e), back), d = wall(u, Math.min(1, v + e), back), p = b.map((x, i) => x - a[i]), q = d.map((x, i) => x - c[i]), n = [p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0]], long = Math.hypot(...n) || 1, way = back ? -1 : 1;
    return n.map((x) => (x / long) * way);
  };
  for (let i = 0; i < Parts; i++) for (let j = 0; j < Rows; j++) {
    const a = (i / Parts) * 2 - 1, b = ((i + 1) / Parts) * 2 - 1, c = j / Rows, d = (j + 1) / Rows;
    for (const back of [false, true]) s.smooth(white, back ? 60 : 110 - 50 * Math.abs(a), wall(a, c, back), wall(b, c, back), wall(b, d, back), wall(a, d, back), [normal(a, c, back), normal(b, c, back), normal(b, d, back), normal(a, d, back)]);
  }
  for (let i = 0; i < Parts; i++) {
    const a = (i / Parts) * 2 - 1, b = ((i + 1) / Parts) * 2 - 1;
    s.four(white, 90, wall(a, 1, false), wall(b, 1, false), wall(b, 1, true), wall(a, 1, true), [0, 1, 0]);
  }
  for (const u of [-1, 1]) for (let j = 0; j < Rows; j++) s.four(white, 80, wall(u, j / Rows, false), wall(u, j / Rows, true), wall(u, (j + 1) / Rows, true), wall(u, (j + 1) / Rows, false), [u, 0, 0]);
  const rubble = looks.indexOf('rubble'), Blocks = 4;
  for (const side of [-1, 1]) for (let i = 0; i < Blocks; i++) {
    const a = 1.06 + i * 0.5, b = a + 0.5, tall = (x) => 1.12 - 0.16 * (x - 1.06), bend = (x) => -0.3 + 0.16 * (x - 1.06) ** 2, face = (x, y, front) => [side * x, y, bend(x) + (front ? 0.2 : -0.26)];
    for (const front of [true, false]) s.four(rubble, 120 + ((i * 53) % 70), face(a, 0, front), face(b, 0, front), face(b, tall(b) - 0.09, front), face(a, tall(a) - 0.09, front), [0, 0, front ? 1 : -1]);
    const cap = (x, y, front) => face(x, y, front).map((v, k) => (k === 2 ? v + (front ? 0.05 : -0.05) : v));
    for (const front of [true, false]) s.four(white, 100, cap(a, tall(a) - 0.09, front), cap(b, tall(b) - 0.09, front), cap(b, tall(b), front), cap(a, tall(a), front), [0, 0, front ? 1 : -1]);
    s.four(white, 110, cap(a, tall(a), true), cap(b, tall(b), true), cap(b, tall(b), false), cap(a, tall(a), false), [0, 1, 0]);
    if (i === Blocks - 1) s.four(rubble, 140, face(b, 0, true), face(b, 0, false), face(b, tall(b), false), face(b, tall(b), true), [side, 0, 0]);
  }
  for (let j = 0; j < 40; j++) {
    const v = 0.02 + j * 0.0235, a = wall(0, v, false), b = wall(0, v + 0.0235, false);
    s.four(brass, 215, [-0.022, a[1], a[2] + 0.012], [0.022, a[1], a[2] + 0.012], [0.022, b[1], b[2] + 0.012], [-0.022, b[1], b[2] + 0.012], [0, 0, 1]);
  }
  for (let j = 0; j < 7; j++) {
    const v = 0.36 + j * 0.095;
    stud(s, brass, wall(0, v, false), j === 6 ? 0.13 : 0.07, normal(0, v, false));
  }
  return s.told();
}
