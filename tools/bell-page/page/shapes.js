// Shapes for the diving bell's page, made from sums: boxes, turned things, bars, the reef's wall, the ship, the bell, what lies on the ledges. A corner is ten numbers: place, way, colour, what it is made of.
import { BellSea$ } from './rules.js';

export const Of = { plain: 0, wood: 1, rock: 2, metal: 3, cloth: 4, skin: 5, light: 6, rope: 7, coral: 8, sand: 9, staves: 10 };
export const Six = 10;

export const hash = (a, b = 0, c = 0) => {
  const s = Math.sin(a * 127.1 + b * 311.7 + c * 74.7) * 43758.5453;
  return s - Math.floor(s);
};
export function noise(x, y) {
  const i = Math.floor(x), j = Math.floor(y), u = x - i, v = y - j, s = (t) => t * t * (3 - 2 * t), a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
  return a + (b - a) * s(u) + (c - a) * s(v) + (a - b - c + d) * s(u) * s(v);
}

export class Shape {
  constructor() {
    this.v = [];
    this.i = [];
  }
  corner(p, n, c, m) {
    this.v.push(p[0], p[1], p[2], n[0], n[1], n[2], c[0], c[1], c[2], m);
    return this.v.length / Six - 1;
  }
  quad(a, b, c, d, col, m) {
    const u = b.map((x, k) => x - a[k]), w = d.map((x, k) => x - a[k]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], l = Math.hypot(...n) || 1, k = n.map((x) => x / l), s = [a, b, c, d].map((p) => this.corner(p, k, col, m));
    this.i.push(s[0], s[1], s[2], s[0], s[2], s[3]);
    return this;
  }
  box(at, size, col, m, turn = 0) {
    const [x, y, z] = at, [w, h, d] = size.map((s) => s / 2), S = Math.sin(turn), C = Math.cos(turn), p = (a, b, c) => [x + a * w * C + c * d * S, y + b * h, z - a * w * S + c * d * C];
    this.quad(p(-1, -1, 1), p(1, -1, 1), p(1, 1, 1), p(-1, 1, 1), col, m).quad(p(1, -1, -1), p(-1, -1, -1), p(-1, 1, -1), p(1, 1, -1), col, m);
    this.quad(p(1, -1, 1), p(1, -1, -1), p(1, 1, -1), p(1, 1, 1), col, m).quad(p(-1, -1, -1), p(-1, -1, 1), p(-1, 1, 1), p(-1, 1, -1), col, m);
    return this.quad(p(-1, 1, 1), p(1, 1, 1), p(1, 1, -1), p(-1, 1, -1), col, m).quad(p(-1, -1, -1), p(1, -1, -1), p(1, -1, 1), p(-1, -1, 1), col, m);
  }
  turned(at, line, col, m, { round = 20, inside = false, skip = null, paint = null } = {}) {
    const s = inside ? -1 : 1, first = this.v.length / Six;
    line.forEach(([r, y], k) => {
      const a = line[Math.max(0, k - 1)], b = line[Math.min(line.length - 1, k + 1)], dr = b[0] - a[0], dy = b[1] - a[1], l = Math.hypot(dr, dy) || 1;
      for (let q = 0; q <= round; q++) {
        const t = (q / round) * Math.PI * 2, c = Math.cos(t), z = Math.sin(t);
        this.corner([at[0] + c * r, at[1] + y, at[2] + z * r], [(s * c * dy) / l, (-s * dr) / l, (s * z * dy) / l], paint ? paint(k, q) : col, m);
      }
    });
    for (let k = 0; k + 1 < line.length; k++) for (let q = 0; q < round; q++) {
      if (skip?.(k, q)) continue;
      const a = first + k * (round + 1) + q;
      this.i.push(a, a + round + 1, a + 1, a + 1, a + round + 1, a + round + 2);
    }
    return this;
  }
  ball(at, r, col, m, round = 14, tall = 1) {
    const line = [];
    for (let k = 0; k <= round / 2; k++) line.push([Math.sin((k / (round / 2)) * Math.PI) * r, -Math.cos((k / (round / 2)) * Math.PI) * r * tall]);
    return this.turned(at, line, col, m, { round });
  }
  bar(a, b, r, col, m, round = 8, thin = r) {
    const w = b.map((x, k) => x - a[k]), l = Math.hypot(...w) || 1, f = w.map((x) => x / l), o = Math.abs(f[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], cr = (p, q) => [p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0]], n1 = cr(f, o), k1 = Math.hypot(...n1), u = n1.map((x) => x / k1), v = cr(f, u), first = this.v.length / Six;
    for (const [p, R] of [[a, r], [b, thin]]) for (let q = 0; q <= round; q++) {
      const t = (q / round) * Math.PI * 2, n = u.map((x, k) => x * Math.cos(t) + v[k] * Math.sin(t));
      this.corner(p.map((x, k) => x + n[k] * R), n, col, m);
    }
    for (let q = 0; q < round; q++) this.i.push(first + q, first + q + 1, first + round + 1 + q, first + q + 1, first + round + 2 + q, first + round + 1 + q);
    return this;
  }
  packed() {
    return { v: new Float32Array(this.v), i: new Uint32Array(this.i) };
  }
}

const Oak = [0.36, 0.23, 0.13], Pale = [0.55, 0.41, 0.26], Dark = [0.17, 0.12, 0.085], Iron = [0.16, 0.16, 0.17], Lead = [0.33, 0.36, 0.38], Copper = [0.72, 0.36, 0.2], Bronze = [0.55, 0.42, 0.2], Rope = [0.62, 0.52, 0.36];
export const Colours = { Oak, Pale, Dark, Iron, Lead, Copper, Bronze, Rope };

export const Capstan = [-3.8, 9], Bars = 1.45, Brake = [-0.95, 10.3], Brace = [4.1, 6.75], Line = [1.9, 6.75], CordAt = [-1.55, 6.75], Glass = [-2.6, 6.55], DeckY = 1.5, Rail = 6.25, Mast = [0.4, 10.6];

export function wallAt(x, d) {
  const near = Math.min(1, Math.max(0, (Math.abs(x) - 1) / 3)), far = Math.min(14, Math.max(0, Math.abs(x) - 9)), lump = (noise(x * 0.55 + 7, d * 0.6) - 0.5) * 1.1 + (noise(x * 1.7, d * 1.9 + 3) - 0.5) * 0.45;
  return BellSea$.Wall(Math.min(d, 34.9)) + lump * (0.25 + 0.5 * near) - 0.02 * far * far + (noise(x * 0.16, 2) - 0.5) * far * 0.6;
}

export function reef() {
  const s = new Shape(), wide = 150, deep = 190, across = (i) => ((t) => 27 * t + 70 * t ** 5)((i / wide) * 2 - 1), top = 1.4, high = (35.6 - top) / deep, at = (i, j) => [across(i), -(top + j * high), wallAt(across(i), top + j * high)], sand = [0.52, 0.47, 0.34];
  for (let j = 0; j <= deep; j++) for (let i = 0; i <= wide; i++) {
    const p = at(i, j), a = at(i - 1, j), b = at(i + 1, j), c = at(i, Math.max(0, j - 1)), d = at(i, j + 1), u = [b[0] - a[0], 0, b[2] - a[2]], w = [0, c[1] - d[1], c[2] - d[2]], n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], l = Math.hypot(...n), k = noise(p[0] * 0.8, p[1] * 0.8), t = noise(p[0] * 0.31 + 50, p[1] * 0.37);
    const warm = [0.42, 0.33, 0.27], green = [0.24, 0.31, 0.2], pink = [0.5, 0.24, 0.3], col = warm.map((v, q) => v + (green[q] - v) * k + (t > 0.62 ? (pink[q] - v) * (t - 0.62) * 2.2 : 0));
    s.corner(p, n.map((v) => v / l), col.map((v) => v * (0.75 + 0.5 * hash(i, j))), Of.rock);
    if (i && j) {
      const e = j * (wide + 1) + i;
      s.i.push(e, e - 1, e - wide - 2, e, e - wide - 2, e - wide - 1);
    }
  }
  const zs = wallAt(0, 1.4);
  for (let i = 0; i < 110; i++) for (let j = 0; j < 8; j++) {
    const g = (a, b) => [-93 + a * 1.7, -1.4 + 0.35 * noise(a, b * 3) - (b > 0 ? 0 : 0) - 0.02 * b, (b ? zs - b * 3 - 0.4 : wallAt(-93 + a * 1.7, 1.4))];
    s.quad(g(i, j), g(i + 1, j), g(i + 1, j + 1), g(i, j + 1), [0.45, 0.36, 0.26].map((v) => v * (0.7 + 0.6 * hash(i, j, 3))), Of.rock);
  }
  for (let i = 0; i < 60; i++) for (let j = 0; j < 40; j++) {
    const g = (a, b) => [-120 + a * 4, -35 - 0.15 * b + 0.5 * noise(a * 0.7, b * 0.7), 1 + b * 4];
    s.quad(g(i, j + 1), g(i + 1, j + 1), g(i + 1, j), g(i, j), sand, Of.sand);
  }
  corals(s);
  return s.packed();
}

function corals(s) {
  const Paints = [[0.75, 0.3, 0.25], [0.8, 0.52, 0.2], [0.55, 0.25, 0.55], [0.75, 0.68, 0.36], [0.3, 0.5, 0.36], [0.85, 0.5, 0.5], [0.35, 0.4, 0.62]];
  for (let n = 0; n < 1100; n++) {
    const x = -20 + 40 * hash(n, 1), d = 1.6 + 32.5 * Math.pow(hash(n, 2), 1.15), z = wallAt(x, d), r = 0.1 + 0.32 * hash(n, 3) ** 2, c = Paints[Math.floor(hash(n, 4) * 7)].map((v) => v * (0.6 + 0.5 * hash(n, 5))), kind = hash(n, 6);
    if (Math.abs(x) < 1.6 && kind > 0.5 || Math.abs(wallAt(x, d + 0.2) - wallAt(x, d - 0.2)) > 0.3) continue;
    if (kind < 0.33) s.ball([x, -d, z - r * 0.35], r, c, Of.coral, 10, 0.7);
    else if (kind < 0.62) for (let k = 0; k < 6; k++) {
      const a = (k / 6) * 6.28 + n, l = r * (1.3 + hash(n, k));
      s.bar([x, -d, z - 0.1], [x + Math.cos(a) * l * 0.7, -d + l * (0.6 + 0.4 * hash(k, n)), z + 0.1 + Math.abs(Math.sin(a)) * l], 0.035 + r * 0.1, c, Of.coral, 5, 0.015);
    } else for (let k = 0; k < 4; k++) s.turned([x + 0.16 * Math.cos(k * 1.7 + n), -d, z + 0.12 + 0.1 * Math.sin(k * 1.7)], [[0.05, 0], [0.07, r], [0.09, r * (1.4 + hash(n, k))], [0.05, r * (1.4 + hash(n, k)) - 0.03], [0, 0.1]], c, Of.coral, { round: 8 });
  }
}

export function ship() {
  const s = new Shape(), L = 11, plank = (k) => Pale.map((v) => v * (0.78 + 0.3 * hash(k, 9)));
  const hull = (x, t) => {
    const e = Math.max(0, Math.abs(x) - 5) / 7, half = 2.75 * (1 - e * e) * (1 - 0.75 * t ** 2.2), y = DeckY - 0.02 - t * 3.6;
    return [y, 9 - half, 9 + half];
  };
  for (let i = -24; i < 24; i++) for (let j = 0; j < 9; j++) {
    const a = i / 2, b = (i + 1) / 2, [y0, p0, q0] = hull(a, j / 9), [y1, p1, q1] = hull(a, (j + 1) / 9), [, p2, q2] = hull(b, j / 9), [, p3, q3] = hull(b, (j + 1) / 9), c = j === 1 ? [0.2, 0.33, 0.36] : Dark.map((v) => v * (0.9 + 0.5 * hash(j, 4)));
    s.quad([b, y0, p2], [a, y0, p0], [a, y1, p1], [b, y1, p3], c, Of.wood).quad([a, y0, q0], [b, y0, q2], [b, y1, q3], [a, y1, q1], c, Of.wood);
  }
  for (let k = 0; k < 22; k++) {
    const z = 6.36 + k * 0.243, e = Math.sqrt(Math.max(0, 1 - ((z - 9) / 2.75) ** 2)), l = 5 + 7 * Math.sqrt(1 - Math.abs(z - 9) / 2.76);
    if (e > 0) s.box([0, DeckY - 0.04, z], [2 * Math.min(l, L + 0.7), 0.08, 0.232], plank(k), Of.wood);
  }
  const rail = (a, b) => {
    for (let x = a; x <= b + 0.01; x += (b - a) / Math.round((b - a) / 1.1)) s.box([x, DeckY + 0.42, Rail + 0.06], [0.09, 0.85, 0.09], Oak, Of.wood);
    s.box([(a + b) / 2, DeckY + 0.88, Rail + 0.06], [b - a + 0.14, 0.08, 0.17], Pale, Of.wood);
    s.box([(a + b) / 2, DeckY + 0.45, Rail + 0.06], [b - a, 0.05, 0.06], Oak, Of.wood);
  };
  rail(-5, -1.35);
  rail(1.45, 5);
  for (let x = -6; x <= 6; x += 1.2) s.box([x, DeckY + 0.42, 11.68], [0.09, 0.85, 0.09], Oak, Of.wood);
  s.box([0, DeckY + 0.88, 11.68], [12.2, 0.08, 0.17], Pale, Of.wood);
  s.bar([Mast[0], DeckY, Mast[1]], [Mast[0], 13, Mast[1]], 0.19, Oak, Of.wood, 14, 0.12);
  for (const x of [-3.2, 4]) for (const z of [6.4, 11.6]) s.bar([x, DeckY + 0.8, z], [Mast[0], 11.5, Mast[1]], 0.02, Dark, Of.rope, 5);
  s.bar([Mast[0] - 3.6, 9.6, Mast[1] - 0.2], [Mast[0] + 3.6, 9.6, Mast[1] - 0.2], 0.1, Oak, Of.wood, 10, 0.08);
  for (let k = 0; k < 12; k++) s.ball([Mast[0] - 3.2 + k * 0.58, 9.42, Mast[1] - 0.24], 0.22, [0.74, 0.69, 0.58], Of.cloth, 10, 0.8);
  s.box([7.4, DeckY + 0.3, 9], [1.7, 0.6, 1.9], Oak, Of.wood).box([7.4, DeckY + 0.62, 9], [1.8, 0.07, 2], Pale, Of.wood);
  for (let k = 0; k < 3; k++) barrel(s, [-7.2 - 0.45 * (k % 2), DeckY, 7.9 + k * 0.75], 0.31, 0.85);
  for (let k = 0; k < 5; k++) s.turned([4.6, DeckY + 0.03 + k * 0.05, 10.6], [[0.34, -0.03], [0.39, 0], [0.34, 0.03], [0.29, 0], [0.34, -0.03]], Rope.map((v) => v * (0.8 + 0.1 * k)), Of.rope, { round: 18 });
  s.box([Brake[0], DeckY + 0.25, Brake[1]], [0.24, 0.5, 0.3], Dark, Of.wood);
  for (const [x, z] of [Brace, Line, CordAt]) s.box([x, DeckY + 0.5, z - 0.32], [0.16, 1, 0.16], Oak, Of.wood).box([x, DeckY + 0.98, z - 0.32], [0.4, 0.07, 0.07], Iron, Of.metal);
  return s.packed();
}

export function barrel(s, at, r, h) {
  const line = [];
  for (let k = 0; k <= 8; k++) line.push([r * (0.82 + 0.18 * Math.sin((k / 8) * Math.PI)), (k / 8) * h]);
  s.turned(at, [[0, 0], ...line], Oak, Of.wood, { round: 16 }).turned(at, [[r * 0.82, h], [0, h]], Pale, Of.wood, { round: 16 });
  for (const k of [0.12, 0.35, 0.65, 0.88]) {
    const R = r * (0.835 + 0.18 * Math.sin(k * Math.PI));
    s.turned([at[0], at[1] + k * h, at[2]], [[R, -0.03], [R + 0.01, 0], [R, 0.03]], Iron, Of.metal, { round: 16 });
  }
  return s;
}

export function airBarrel() {
  const s = new Shape();
  barrel(s, [0, -0.42, 0], 0.31, 0.84);
  for (let k = 0; k < 6; k++) s.box([0.28 * Math.cos(k), -0.42, 0.28 * Math.sin(k)], [0.13, 0.13, 0.13], Lead, Of.metal, k);
  for (let k = 0; k < 9; k++) s.bar([0.34 * Math.cos(k * 0.7), 0.35, 0.34 * Math.sin(k * 0.7)], [0.25 * Math.cos(k * 0.7 + 0.3), -0.75, 0.25 * Math.sin(k * 0.7 + 0.3)], 0.01, Rope, Of.rope, 4);
  s.bar([0, 0.42, 0], [0, 0.7, 0], 0.03, Rope, Of.rope);
  return s.packed();
}

export function capstan() {
  const s = new Shape();
  s.turned([0, 0, 0], [[0.62, 0], [0.62, 0.12], [0.3, 0.16], [0.24, 0.45], [0.3, 0.72], [0.48, 0.8], [0.48, 1.06], [0.4, 1.12], [0, 1.12]], Oak, Of.wood, { round: 16 });
  for (let k = 0; k < 6; k++) s.bar([Math.cos((k * Math.PI) / 3) * 0.4, 0.94, Math.sin((k * Math.PI) / 3) * 0.4], [Math.cos((k * Math.PI) / 3) * 1.85, 0.97, Math.sin((k * Math.PI) / 3) * 1.85], 0.05, Pale, Of.wood, 8, 0.04);
  return s.packed();
}

export const coil = () => new Shape().turned([0, 0, 0], [[0.26, -0.03], [0.31, 0], [0.26, 0.03]], Rope, Of.rope, { round: 16 }).packed();

export function glass() {
  return new Shape().turned([0, 0, 0], [[0.15, 0], [0.19, 0.34]], Oak, Of.wood, { round: 14 }).turned([0, 0, 0], [[0.135, 0], [0.175, 0.34]], Pale, Of.wood, { round: 14, inside: true }).turned([0, 0.03, 0], [[0, 0], [0.14, 0]], [0.35, 0.6, 0.6], Of.metal, { round: 14 }).turned([0, 0.26, 0], [[0.18, -0.02], [0.2, 0], [0.185, 0.02]], Iron, Of.metal, { round: 14 }).packed();
}

export const Ports = [0, 5, 10, 15];

export function bell() {
  const s = new Shape(), round = 20, line = [[0.8, 0], [0.752, 0.3], [0.705, 0.6], [0.66, 0.9], [0.611, 1.2], [0.56, 1.5], [0.5, 1.9]], open = (k, q) => k === 4 && Ports.includes(q), stave = (inner) => (k, q) => (inner ? [0.3, 0.2, 0.12] : [0.3, 0.33, 0.35]).map((v) => v * (0.8 + 0.35 * hash(q, inner ? 2 : 1)));
  s.turned([0, 0, 0], line, Lead, Of.metal, { round, skip: open, paint: stave(false) });
  s.turned([0, 0, 0], line.map(([r, y]) => [r - 0.05, y]), Oak, Of.staves, { round, inside: true, skip: open, paint: stave(true) });
  s.turned([0, 0, 0], [[0.75, 0], [0.8, 0], [0.86, 0.05], [0.86, 0.14], [0.78, 0.18]], Lead, Of.metal, { round });
  s.turned([0, 1.9, 0], [[0.5, 0], [0.46, 0.06], [0.16, 0.12]], Lead, Of.metal, { round }).turned([0, 1.86, 0], [[0.16, 0.02], [0.45, 0]], Oak, Of.wood, { round, inside: true });
  for (const h of [0.45, 1.12]) s.turned([0, h, 0], [[0.735 - h * 0.158 + 0.052, -0.04], [0.735 - h * 0.158 + 0.075, 0], [0.735 - h * 0.158 + 0.05, 0.04]], Iron, Of.metal, { round });
  for (const q of Ports) {
    const t = ((q + 0.5) / round) * Math.PI * 2, c = Math.cos(t), z = Math.sin(t);
    for (let k = 0; k < 20; k++) {
      const a = (k / 20) * 6.283, b = ((k + 1) / 20) * 6.283, p = (w) => [c * (0.565 - 0.024 * Math.sin(w)) - z * Math.cos(w) * 0.085, 1.35 + Math.sin(w) * 0.12, z * (0.565 - 0.024 * Math.sin(w)) + c * Math.cos(w) * 0.085];
      const corner = Math.atan2(0.151, 0.0935), edge = (v, out) => {
        const w = [corner, Math.PI - corner, Math.PI + corner, Math.PI * 2 - corner].find((o) => Math.abs(o - v) < 0.1) ?? v;
        const e = 1 / Math.max(Math.abs(Math.cos(w)) / 0.0935, Math.abs(Math.sin(w)) / 0.151), u = Math.cos(w) * e, y = Math.sin(w) * e, r = 0.8 - 0.158 * (1.35 + y) + (out ? -0.004 : -0.048);
        return [c * r - z * u, 1.35 + y, z * r + c * u];
      };
      for (const out of [true, false]) s.quad(p(a), p(b), edge(b, out), edge(a, out), Copper, Of.metal);
      s.bar(p(a), p(b), 0.02, Copper, Of.metal, 6);
    }
  }
  s.box([0, 0.62, -0.46], [0.8, 0.05, 0.2], Pale, Of.wood);
  for (let k = 0; k < 3; k++) s.bar([0.1 * Math.cos(k * 2.1), 2, 0.1 * Math.sin(k * 2.1)], [0, 2.28, 0], 0.025, Iron, Of.metal);
  for (let k = 0; k < 7; k++) s.bar([0.7 * Math.cos(k * 0.9), 0.02, 0.7 * Math.sin(k * 0.9)], [0.5 * Math.cos(k * 0.9 + 0.2), -0.5, 0.5 * Math.sin(k * 0.9 + 0.2)], 0.009, Rope, Of.rope, 4);
  return s.packed();
}

export function lamp() {
  const s = new Shape();
  s.turned([0, 0, 0], [[0.06, 0], [0.075, 0.02], [0.075, 0.05], [0.05, 0.06]], Copper, Of.metal, { round: 12 }).turned([0, 0.2, 0], [[0.075, 0], [0.05, 0.05], [0.015, 0.08]], Copper, Of.metal, { round: 12 });
  for (let k = 0; k < 4; k++) s.bar([0.065 * Math.cos(k * 1.57), 0.05, 0.065 * Math.sin(k * 1.57)], [0.065 * Math.cos(k * 1.57), 0.2, 0.065 * Math.sin(k * 1.57)], 0.005, Copper, Of.metal, 5);
  return s.packed();
}

export const flame = () => new Shape().turned([0, 0, 0], [[0.004, 0], [0.02, 0.025], [0.016, 0.055], [0.006, 0.09], [0, 0.115]], [1, 0.75, 0.35], Of.light, { round: 10 }).packed();
export const glow = () => new Shape().ball([0, 0, 0], 1, [0.55, 1, 0.85], Of.light, 14).packed();
export const unit = () => new Shape().turned([0, 0, 0], [[1, 0], [1, 1]], [1, 1, 1], Of.plain, { round: 10 }).turned([0, 0, 0], [[0, 0], [1, 0]], [1, 1, 1], Of.plain, { round: 10 }).turned([0, 1, 0], [[1, 0], [0, 0]], [1, 1, 1], Of.plain, { round: 10 }).packed();
export const sphere = () => new Shape().ball([0, 0, 0], 1, [1, 1, 1], Of.plain, 14).packed();

export function kettle() {
  const s = new Shape().turned([0, -0.16, 0], [[0, 0], [0.13, 0], [0.2, 0.08], [0.2, 0.17], [0.12, 0.26], [0.07, 0.29], [0.09, 0.33]], Copper, Of.metal, { round: 18 });
  s.bar([0.17, 0, 0], [0.32, 0.14, 0], 0.03, Copper, Of.metal, 8, 0.018);
  for (let k = 0; k < 8; k++) s.bar([-0.12 - 0.13 * Math.sin((k / 8) * 3.14), -0.06 + 0.2 * (k / 8), 0], [-0.12 - 0.13 * Math.sin(((k + 1) / 8) * 3.14), -0.06 + 0.2 * ((k + 1) / 8), 0], 0.016, Copper, Of.metal, 6);
  return s.packed();
}
export function chest() {
  const s = new Shape().box([0, -0.08, 0], [0.62, 0.28, 0.4], Oak, Of.wood).turned([0, 0, 0], [[0, 0]], Oak, Of.wood);
  for (let k = 0; k < 6; k++) {
    const a = (k / 6) * Math.PI, b = ((k + 1) / 6) * Math.PI, p = (t, x) => [x, 0.06 + 0.14 * Math.sin(t), 0.2 * Math.cos(t)];
    s.quad(p(a, 0.31), p(b, 0.31), p(b, -0.31), p(a, -0.31), Pale, Of.wood);
  }
  for (const x of [-0.22, 0.22]) s.box([x, -0.08, 0], [0.06, 0.3, 0.42], Iron, Of.metal);
  return s.box([0, 0.03, 0.21], [0.1, 0.12, 0.03], Bronze, Of.metal).packed();
}
export function figure() {
  const s = new Shape().turned([0, -0.35, 0], [[0, 0], [0.16, 0.02], [0.24, 0.25], [0.2, 0.5], [0.1, 0.66], [0.075, 0.8]], Bronze, Of.metal, { round: 14 });
  s.ball([0, 0.42, 0], 0.085, Bronze, Of.metal, 10);
  let last = [0, 0.4, 0];
  for (let k = 1; k <= 8; k++) {
    const p = [0.3 * Math.sin((k / 8) * 2.2), 0.42 + 0.055 * k, 0];
    s.bar(last, p, 0.072 - k * 0.003, Bronze, Of.metal, 8, 0.069 - k * 0.003);
    last = p;
  }
  s.ball([0.29, 0.88, 0], 0.085, Bronze, Of.metal, 10).bar([0.33, 0.87, 0], [0.52, 0.8, 0], 0.035, [0.3, 0.24, 0.13], Of.metal, 6, 0.01);
  for (const z of [-1, 1]) for (let k = 0; k < 5; k++) s.bar([-0.02, 0.1 - k * 0.07, z * 0.19], [-0.42 + k * 0.03, 0.22 - k * 0.11, z * (0.3 - k * 0.02)], 0.05, Bronze.map((v) => v * (0.8 + k * 0.06)), Of.metal, 6, 0.015);
  return s.packed();
}
export function fish() {
  const s = new Shape(), c = [0.9, 0.7, 0.25];
  s.turned([0, 0, 0], [[0, -0.5], [0.1, -0.3], [0.15, 0], [0.09, 0.3], [0.02, 0.42]], c, Of.plain, { round: 8 });
  return s.quad([0, 0.38, 0], [0.16, 0.6, 0], [0, 0.52, 0], [-0.16, 0.6, 0], c, Of.plain).packed();
}
