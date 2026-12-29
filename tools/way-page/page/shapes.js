// The page's stand-in shapes: the raft with her rail, sail and tiller, the sun board in the hand, a peg, a low island and home as they stand on the sea's line, and a bird. Corners are place, outward way and colour (fourth: 1 grain, 2 cloth, 0 plain).
import { cross3, unit3 } from './gl.js';

export class Shape {
  constructor() { this.c = []; }
  tri(a, b, c, hue, out) { const n = out ?? unit3(cross3([b[0] - a[0], b[1] - a[1], b[2] - a[2]], [c[0] - a[0], c[1] - a[1], c[2] - a[2]])); for (const p of [a, b, c]) this.c.push(...p, ...n, ...hue); }
  quad(a, b, c, d, hue, out) { this.tri(a, b, c, hue, out); this.tri(a, c, d, hue, out); }
  rod(a, b, r0, r1, hue, sides = 9, caps = true) {
    const way = unit3([b[0] - a[0], b[1] - a[1], b[2] - a[2]]), side = unit3(cross3(way, Math.abs(way[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0])), up = cross3(side, way), at = (p, k, r) => { const t = (k / sides) * 2 * Math.PI, o = [0, 1, 2].map((i) => side[i] * Math.cos(t) + up[i] * Math.sin(t)); return [[p[0] + o[0] * r, p[1] + o[1] * r, p[2] + o[2] * r], o]; };
    for (let k = 0; k < sides; k++) {
      const [p, n] = at(a, k, r0), [q, m] = at(a, k + 1, r0), [s, m2] = at(b, k + 1, r1), [t, n2] = at(b, k, r1);
      for (const [v, o] of [[p, n], [q, m], [s, m2], [p, n], [s, m2], [t, n2]]) this.c.push(...v, ...o, ...hue);
      if (caps) { const pale = [hue[0] * 1.25, hue[1] * 1.2, hue[2] * 1.1, hue[3]]; this.tri(a, p, q, pale, way.map((v) => -v)); this.tri(b, t, s, pale, way); }
    }
  }
  box(x, y, z, w, h, d, hue) {
    const p = (i, j, k) => [x + (i * w) / 2, y + (j * h) / 2, z + (k * d) / 2];
    this.quad(p(-1, 1, -1), p(1, 1, -1), p(1, 1, 1), p(-1, 1, 1), hue, [0, 1, 0]); this.quad(p(-1, -1, -1), p(1, -1, -1), p(1, -1, 1), p(-1, -1, 1), hue, [0, -1, 0]);
    this.quad(p(-1, -1, -1), p(1, -1, -1), p(1, 1, -1), p(-1, 1, -1), hue, [0, 0, -1]); this.quad(p(-1, -1, 1), p(1, -1, 1), p(1, 1, 1), p(-1, 1, 1), hue, [0, 0, 1]);
    this.quad(p(-1, -1, -1), p(-1, -1, 1), p(-1, 1, 1), p(-1, 1, -1), hue, [-1, 0, 0]); this.quad(p(1, -1, -1), p(1, -1, 1), p(1, 1, 1), p(1, 1, -1), hue, [1, 0, 0]);
  }
  get corners() { return new Float32Array(this.c); }
}

const Wood = [0.36, 0.25, 0.15, 1], Pale = [0.50, 0.38, 0.24, 1], Dark = [0.20, 0.135, 0.085, 1], Rope = [0.55, 0.46, 0.30, 1], Cloth = [0.74, 0.65, 0.49, 2], Clay = [0.46, 0.22, 0.13, 0];
export const Rail = { side: 1.78, bow: 2.75, stern: -2.75, high: 0.86 }, Helm = [0, 1.62, -1.95], Mast = 1.15;

export function raft() {
  const s = new Shape();
  for (let i = -5; i <= 5; i++) { const x = i * 0.35, wob = Math.sin(i * 5.3) * 0.12, tone = 0.86 + 0.22 * Math.abs(Math.sin(i * 2.7)); s.rod([x, -0.14, -3.05 + wob], [x + 0.02 * Math.sin(i), -0.14, 3.1 + (5 - Math.abs(i)) * 0.09 - wob], 0.18, 0.165, Wood.map((v, k) => (k < 3 ? v * tone : v)), 10); }
  for (const z of [-2.3, -0.7, 0.9, 2.3]) { s.rod([-1.95, 0.085, z], [1.95, 0.085, z], 0.065, 0.06, Dark, 8); for (let i = -5; i <= 5; i++) s.box(i * 0.35, 0.09, z, 0.055, 0.17, 0.16, Rope); }
  const posts = [[-1, -1], [-1, -0.33], [-1, 0.36], [-1, 1], [1, -1], [1, -0.33], [1, 0.36], [1, 1]];
  for (const [i, k] of posts) s.rod([i * Rail.side, 0, k * Rail.bow], [i * Rail.side, Rail.high + 0.05, k * Rail.bow], 0.045, 0.036, Pale, 7);
  for (const i of [-1, 1]) s.rod([i * Rail.side, Rail.high, Rail.stern - 0.12], [i * Rail.side, Rail.high, Rail.bow + 0.12], 0.042, 0.038, Pale, 8);
  s.rod([-Rail.side - 0.1, Rail.high, Rail.bow], [Rail.side + 0.1, Rail.high, Rail.bow], 0.042, 0.042, Pale, 8);
  s.rod([-Rail.side - 0.1, Rail.high, Rail.stern], [Rail.side + 0.1, Rail.high, Rail.stern], 0.042, 0.042, Pale, 8);
  s.rod([0, 0, Rail.bow + 0.42], [0, 1.18, Rail.bow + 0.56], 0.07, 0.045, Dark, 8); s.rod([0, 1.18, Rail.bow + 0.56], [0, 1.34, Rail.bow + 0.58], 0.075, 0.03, Rope, 8);
  s.rod([0.42, 0, Mast], [0.46, 5.3, Mast - 0.1], 0.085, 0.05, Pale, 10); s.rod([-1.45, 4.75, Mast + 0.12], [2.15, 4.95, Mast + 0.02], 0.05, 0.04, Pale, 8); s.rod([-1.4, 2.35, Mast + 0.2], [2.05, 2.42, Mast + 0.1], 0.04, 0.034, Pale, 8);
  const at = (u, v) => { const b = Math.sin(Math.PI * u) * Math.sin(Math.PI * (0.12 + v * 0.8)) * 0.52; return [-1.36 + u * 3.38, 2.38 + v * 2.42 + u * 0.12, Mast + 0.16 + b]; };
  for (let i = 0; i < 12; i++) for (let j = 0; j < 8; j++) { const a = at(i / 12, j / 8), b = at((i + 1) / 12, j / 8), c = at((i + 1) / 12, (j + 1) / 8), d = at(i / 12, (j + 1) / 8), t = (i % 3 === 0 ? 0.9 : 1) * (j === 3 ? 0.93 : 1); s.quad(a, b, c, d, [Cloth[0] * t, Cloth[1] * t, Cloth[2] * t, 2], unit3([(0.5 - (i + 0.5) / 12) * 0.5, 0.12, -1])); }
  for (const [x, z] of [[-1.78, -2.6], [1.78, -2.6]]) s.rod([x < 0 ? -1.4 : 2.05, 2.38, Mast + 0.2], [x, 0.84, z], 0.012, 0.012, Rope, 5, false);
  for (const x of [-1.7, 1.7]) s.rod([0.45, 4.9, Mast - 0.08], [x, 0.84, 0.3], 0.012, 0.012, Rope, 5, false);
  s.box(-1.15, 0.24, 0.55, 0.72, 0.36, 0.46, Dark); s.box(-1.15, 0.44, 0.55, 0.76, 0.05, 0.5, Pale);
  s.rod([1.2, 0.03, 0.2], [1.2, 0.3, 0.2], 0.13, 0.19, Clay, 12); s.rod([1.2, 0.3, 0.2], [1.2, 0.46, 0.2], 0.19, 0.08, Clay, 12);
  for (let k = 0; k < 3; k++) for (let i = 0; i < 14; i++) { const t = (i / 14) * 6.283, u = ((i + 1) / 14) * 6.283, r = 0.27 - k * 0.05; s.rod([-1.2 + Math.cos(t) * r, 0.05 + k * 0.05, -0.75 + Math.sin(t) * r], [-1.2 + Math.cos(u) * r, 0.05 + k * 0.05, -0.75 + Math.sin(u) * r], 0.028, 0.028, Rope, 5, false); }
  for (const side of [-1, 1]) for (let k = 0; k < 11; k++) s.box(side * Rail.side, Rail.high + 0.032, -2.3 + k * 0.42, 0.06, 0.02, 0.022, [0.80, 0.66, 0.44, 0]);
  for (let k = 0; k < 7; k++) if (k !== 3) s.box(-1.26 + k * 0.42, Rail.high + 0.032, Rail.bow, 0.022, 0.02, 0.06, [0.80, 0.66, 0.44, 0]);
  s.rod([1.78, Rail.high, 0.9], [1.78, Rail.high + 0.68, 0.9], 0.016, 0.011, Pale, 6);
  for (const [x, z] of [[-1.78, -1.88], [-1.78, -1.46], [1.78, 0.22]]) { s.rod([x, Rail.high, z], [x, Rail.high + 0.4, z], 0.0085, 0.006, [0.92, 0.84, 0.66, 0], 6); }
  s.rod([0, 0.3, Rail.stern + 0.02], [0, 0.98, Rail.stern + 0.02], 0.07, 0.06, Dark, 8);
  return s.corners;
}

export function tiller() {
  const s = new Shape();
  s.rod([0, 0, -0.55], [0, 0.12, 1.05], 0.045, 0.028, Pale, 8); s.rod([0, 0.05, -0.35], [0, -1.5, -1.0], 0.05, 0.045, Dark, 8); s.box(0, -1.25, -0.92, 0.045, 0.8, 0.42, Dark);
  return s.corners;
}

export function peg(high) {
  const s = new Shape();
  s.box(0, 0.005, 0, 0.055, 0.09, 0.095, [0.86, 0.74, 0.52, 0]); s.rod([0, 0, 0], [0, high, 0], 0.0085, 0.006, [0.92, 0.84, 0.66, 0], 6);
  return s.corners;
}

export function board(pin, rim, line, notches) {
  const s = new Shape(), n = 48, face = [0.34, 0.225, 0.13, 1], thick = 0.018, at = (t, r, y) => [Math.sin(t) * r, y, Math.cos(t) * r];
  for (let i = 0; i < n; i++) {
    const a = (i / n) * 6.2832, b = ((i + 1) / n) * 6.2832;
    s.tri([0, 0, 0], at(a, rim, 0), at(b, rim, 0), face, [0, 1, 0]);
    s.quad(at(a, rim, 0), at(b, rim, 0), at(b, rim, -thick), at(a, rim, -thick), Dark, at((a + b) / 2, 1, 0));
    s.quad(at(a, rim * 0.93, 0.0006), at(b, rim * 0.93, 0.0006), at(b, rim * 0.945, 0.0006), at(a, rim * 0.945, 0.0006), [0.16, 0.09, 0.05, 0], [0, 1, 0]);
  }
  const wide = Math.sqrt(rim * rim * 0.84 - line * line);
  s.quad([-wide, 0.0012, line - 0.0023], [wide, 0.0012, line - 0.0023], [wide, 0.0012, line + 0.0023], [-wide, 0.0012, line + 0.0023], [0.93, 0.88, 0.74, 0], [0, 1, 0]);
  for (let k = -5; k <= 5; k++) if (k) { const x = k * 0.0245; if (Math.abs(x) < wide) s.quad([x - 0.0008, 0.0012, line - 0.005], [x + 0.0008, 0.0012, line - 0.005], [x + 0.0008, 0.0012, line + 0.005], [x - 0.0008, 0.0012, line + 0.005], [0.93, 0.88, 0.74, 0], [0, 1, 0]); }
  for (const [x, hue] of [[-0.098, [0.96, 0.84, 0.42, 0]], [0.098, [0.42, 0.09, 0.05, 0]]]) for (let i = 0; i < 16; i++) {
    const a = (i / 16) * 6.2832, b = ((i + 1) / 16) * 6.2832, on = (t, r) => [x + Math.sin(t) * r, 0.0018, line + Math.cos(t) * r];
    s.tri([x, 0.0018, line], on(a, 0.011), on(b, 0.011), hue, [0, 1, 0]);
    if (i % 2 === 0) s.tri(on(a, 0.013), on(b, 0.013), on((a + b) / 2, 0.021), hue, [0, 1, 0]);
  }
  for (const deg of notches) {
    const t = (deg * Math.PI) / 180, w = 0.075, red = [0.80, 0.12, 0.05, 0];
    s.tri(at(t - w, rim * 1.004, 0.002), at(t + w, rim * 1.004, 0.002), at(t, rim * 0.80, 0.002), [0.05, 0.03, 0.02, 0], [0, 1, 0]);
    s.quad(at(t - 0.03, rim * 0.79, 0.0016), at(t + 0.03, rim * 0.79, 0.0016), at(t + 0.12, rim * 0.18, 0.0016), at(t - 0.12, rim * 0.18, 0.0016), red, [0, 1, 0]);
  }
  s.rod([0, 0, 0], [0, pin, 0], 0.0036, 0.0022, [0.90, 0.86, 0.76, 0], 8);
  return s.corners;
}

export function ribbon() {
  const s = new Shape(), red = [0.62, 0.10, 0.06, 0], w = (z) => Math.sin(z * 9) * 0.035;
  for (let i = 0; i < 10; i++) { const a = i * 0.075, b = a + 0.075, h = 0.045 * (1 - i / 13), k = 0.045 * (1 - (i + 1) / 13); s.quad([w(a), -h, a], [w(b), -k, b], [w(b), k, b], [w(a), h, a], red); }
  return s.corners;
}

export function mate() {
  const s = new Shape(), skin = [0.42, 0.25, 0.16, 0], shirt = [0.52, 0.20, 0.11, 1], cloth = [0.22, 0.24, 0.27, 1], hair = [0.07, 0.05, 0.04, 0];
  for (const x of [-0.1, 0.1]) { s.rod([x * 1.25, 0.03, 0], [x, 0.84, 0], 0.062, 0.088, cloth, 9); s.box(x * 1.25, 0.03, 0.05, 0.1, 0.06, 0.24, skin); }
  s.rod([0, 0.80, 0], [0, 1.12, 0], 0.155, 0.15, shirt, 12); s.rod([0, 1.12, 0], [0, 1.40, 0], 0.15, 0.19, shirt, 12); s.rod([0, 1.40, 0], [0, 1.47, 0], 0.19, 0.06, shirt, 12); s.rod([0, 1.45, 0], [0, 1.53, 0], 0.052, 0.05, skin, 9);
  s.rod([0, 1.51, 0.012], [0, 1.62, 0.012], 0.066, 0.092, skin, 12); s.rod([0, 1.62, 0.012], [0, 1.71, 0.005], 0.092, 0.08, skin, 12); s.rod([0, 1.655, -0.018], [0, 1.755, -0.012], 0.103, 0.055, hair, 12); s.box(0, 1.615, 0.105, 0.022, 0.035, 0.03, skin);
  s.rod([-0.20, 1.38, 0], [-0.25, 1.08, 0.02], 0.052, 0.042, shirt, 8); s.rod([-0.25, 1.08, 0.02], [-0.24, 0.82, 0.07], 0.038, 0.03, skin, 8);
  return s.corners;
}

export function arm() {
  const s = new Shape(), skin = [0.42, 0.25, 0.16, 0];
  s.rod([0, 0, 0], [0, 0, 0.30], 0.052, 0.042, [0.52, 0.20, 0.11, 1], 8); s.rod([0, 0, 0.30], [0, 0, 0.58], 0.038, 0.030, skin, 8); s.rod([0, 0, 0.58], [0, 0, 0.76], 0.022, 0.012, skin, 7);
  return s.corners;
}

export function hand() {
  const s = new Shape(), skin = [0.42, 0.25, 0.16, 0];
  s.rod([0.10, -0.06, -0.20], [0.055, -0.045, -0.06], 0.036, 0.034, skin, 10); s.rod([0.13, -0.10, -0.42], [0.10, -0.06, -0.20], 0.046, 0.036, skin, 10);
  for (let k = 0; k < 4; k++) s.rod([0.06 - k * 0.026, -0.042, -0.07 + k * 0.006], [0.045 - k * 0.028, -0.028, 0.045 + k * 0.006], 0.0125, 0.010, skin, 7);
  s.rod([0.085, -0.04, -0.10], [0.125, 0.004, -0.045], 0.014, 0.011, skin, 7);
  return s.corners;
}

const steady = (n) => { const v = Math.sin(n * 127.1 + 11.7) * 43758.5453; return v - Math.floor(v); };

export function lowIsland(radius, top, seed) {
  const out = [], sand = [0.86, 0.80, 0.62], leaf = [0.055, 0.105, 0.05], trunk = [0.22, 0.17, 0.12], put = (x, y, z, hue) => out.push([x, y, z, hue]), tri = (a, b, c, hue) => { put(...a, hue); put(...b, hue); put(...c, hue); };
  const n = 90, ground = (u) => Math.max(0, 1 - Math.pow(Math.abs(u), 3.2)) * (1.5 + 1.1 * Math.sin(u * 5 + seed) * Math.sin(u * 3 + 1)), at = (u) => u * radius;
  for (let i = 0; i < n; i++) {
    const u = (i / n) * 2 - 1, v = ((i + 1) / n) * 2 - 1, a = ground(u), b = ground(v), ha = a + Math.max(0, 1 - Math.abs(u * 1.12)) ** 0.5 * top * 0.36 * (0.55 + 0.6 * steady(i + seed)), hb = b + Math.max(0, 1 - Math.abs(v * 1.12)) ** 0.5 * top * 0.36 * (0.55 + 0.6 * steady(i + 1 + seed));
    tri([at(u), -1, 0], [at(v), -1, 0], [at(v), b, 0], sand); tri([at(u), -1, 0], [at(v), b, 0], [at(u), a, 0], sand);
    if (Math.abs(u) < 0.86) { tri([at(u), a, 1], [at(v), b, 1], [at(v), hb, 1], leaf); tri([at(u), a, 1], [at(v), hb, 1], [at(u), ha, 1], leaf); }
  }
  for (let k = 0; k < Math.round(radius / 7); k++) {
    const u = (steady(k * 3 + seed) * 2 - 1) * 0.84, x = at(u), h = top * (0.62 + 0.42 * steady(k * 3 + 1 + seed)) * (1 - 0.3 * u * u), lean = (steady(k * 3 + 2 + seed) - 0.35) * h * 0.32, y = ground(u);
    tri([x - 0.35, y, 2], [x + 0.35, y, 2], [x + lean, h, 2], trunk);
    for (let f = 0; f < 7; f++) { const t = (f / 6) * Math.PI * 1.25 - 0.4, r = 4.3 + steady(k + f * 7) * 1.6, fx = x + lean + Math.cos(t) * r, fy = h + Math.sin(t) * r * 0.42 - 0.9; tri([x + lean, h + 0.55, 2], [x + lean, h - 0.55, 2], [fx, fy, 2], leaf); }
  }
  return out;
}

export function homeLand(radius, seed) {
  const out = [], n = 80, hill = (u) => Math.max(0, 1 - u * u) * (26 + 44 * Math.exp(-((u - 0.18) ** 2) / 0.05) + 24 * Math.exp(-((u + 0.45) ** 2) / 0.03) + 5 * steady(Math.round(u * 31) + seed)), sand = [0.76, 0.70, 0.54], green = [0.16, 0.23, 0.12];
  for (let i = 0; i < n; i++) { const u = (i / n) * 2 - 1, v = ((i + 1) / n) * 2 - 1, a = [u * radius, -1, 0], b = [v * radius, -1, 0], c = [v * radius, 3.5, 0], d = [u * radius, 3.5, 0], e = [v * radius, 3 + hill(v), 1], f = [u * radius, 3 + hill(u), 1], t = 0.86 + 0.25 * steady(i); for (const [p, q, r, hue] of [[a, b, c, sand], [a, c, d, sand], [d, c, e, green], [d, e, f, green]]) for (const w of [p, q, r]) out.push([...w, hue.map((h) => h * t)]); }
  return out;
}
