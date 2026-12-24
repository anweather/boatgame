// The page's shapes as plain triangles with a colour at each corner: the raft, a body with its two hands, the four places, and the lidded lamp itself, whose triangles are the game's own.
import { LidLampShape$ } from './rules.js';
import { Hut, Places } from './world.js';

export class Shape {
  constructor() {
    this.v = [];
  }

  tri(a, b, c, n, col, glow = 0) {
    for (const [p, m] of [[a, n[0]], [b, n[1]], [c, n[2]]]) this.v.push(...p, ...m, ...col, glow);
  }

  flat(a, b, c, col) {
    const u = b.map((v, i) => v - a[i]), w = c.map((v, i) => v - a[i]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], l = Math.hypot(...n) || 1, m = n.map((v) => v / l);
    this.tri(a, b, c, [m, m, m], col);
  }

  rod(a, b, r0, r1, col, sides = 8) {
    const d = b.map((v, i) => v - a[i]), l = Math.hypot(...d) || 1, f = d.map((v) => v / l), h = Math.abs(f[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], s = [f[1] * h[2] - f[2] * h[1], f[2] * h[0] - f[0] * h[2], f[0] * h[1] - f[1] * h[0]], sl = Math.hypot(...s), x = s.map((v) => v / sl), y = [x[1] * f[2] - x[2] * f[1], x[2] * f[0] - x[0] * f[2], x[0] * f[1] - x[1] * f[0]];
    const at = (o, r, k) => {
      const q = (k * 2 * Math.PI) / sides, n = x.map((v, i) => v * Math.cos(q) + y[i] * Math.sin(q));
      return [o.map((v, i) => v + n[i] * r), n];
    };
    for (let k = 0; k < sides; k++) {
      const [p, n] = at(a, r0, k), [q, m] = at(a, r0, k + 1), [u, o] = at(b, r1, k + 1), [w, e] = at(b, r1, k), back = f.map((v) => -v);
      this.tri(p, q, u, [n, m, o], col);
      this.tri(p, u, w, [n, o, e], col);
      this.tri(a, q, p, [back, back, back], col);
      this.tri(b, w, u, [f, f, f], col);
    }
    return this;
  }

  ball(at, r, col, wide = 10) {
    const p = (i, j) => {
      const a = (i * 2 * Math.PI) / wide, b = (j * Math.PI) / 6 - Math.PI / 2, n = [Math.cos(a) * Math.cos(b), Math.sin(b), Math.sin(a) * Math.cos(b)];
      return [n.map((v, k) => at[k] + v * r[k]), n];
    };
    for (let i = 0; i < wide; i++) for (let j = 0; j < 6; j++) {
      const [a, n] = p(i, j), [b, m] = p(i + 1, j), [c, o] = p(i + 1, j + 1), [d, e] = p(i, j + 1);
      this.tri(a, b, c, [n, m, o], col);
      this.tri(a, c, d, [n, o, e], col);
    }
    return this;
  }

  piece(p, col, glow = 0) {
    const t = p.triangles, at = (l, i) => [l[i].x, l[i].y, l[i].z];
    for (let i = 0; i < t.length; i += 3) this.tri(at(p.vertices, t[i]), at(p.vertices, t[i + 1]), at(p.vertices, t[i + 2]), [at(p.normals, t[i]), at(p.normals, t[i + 1]), at(p.normals, t[i + 2])], col, glow);
    return this;
  }
}

const Wood = [0.42, 0.3, 0.19], Dark = [0.27, 0.19, 0.13], Rope = [0.62, 0.52, 0.34], Skin = [0.5, 0.31, 0.2], Cloth = [0.6, 0.55, 0.42], Clay = [0.34, 0.19, 0.12], Stone = [0.2, 0.2, 0.2], Leaf = [0.09, 0.13, 0.07];
const noise = (x, y) => {
  const v = Math.sin(x * 127.1 + y * 311.7) * 43758.5453;
  return v - Math.floor(v);
};

export function raft() {
  const s = new Shape();
  for (let i = 0; i < 7; i++) {
    const x = (i - 3) * 0.42, l = 2.7 + 0.35 * noise(i, 3), tone = 0.85 + 0.3 * noise(i, 5);
    s.rod([x, 0.06, -l], [x + 0.02, 0.09, l], 0.205, 0.185, Wood.map((v) => v * tone), 9);
  }
  for (const z of [-1.9, 0, 1.9]) {
    s.rod([-1.55, 0.3, z], [1.55, 0.3, z], 0.055, 0.05, Dark, 6);
    for (let i = 0; i < 7; i++) s.rod([(i - 3) * 0.42 - 0.1, 0.31, z - 0.07], [(i - 3) * 0.42 + 0.1, 0.31, z + 0.07], 0.05, 0.05, Rope, 5);
  }
  s.rod([0, 0.2, -1.05], [0.03, 4.3, -1.1], 0.065, 0.045, Wood, 8);
  s.rod([-1.25, 3.7, -1], [1.3, 3.8, -1], 0.13, 0.11, Cloth, 8);
  for (const x of [-0.9, -0.4, 0.3, 0.9]) s.rod([x, 3.6, -1], [x + 0.03, 3.93, -1], 0.15, 0.15, Rope, 7);
  s.rod([0, 3.9, -1.1], [-1.3, 0.25, -2.4], 0.012, 0.012, Rope, 4).rod([0, 3.9, -1.1], [1.3, 0.25, -2.4], 0.012, 0.012, Rope, 4);
  s.rod([0.62, 0.2, 0.95], [0.62, 0.99, 0.95], 0.04, 0.035, Dark, 6);
  s.rod([1.2, 0.33, -1.6], [1.15, 0.36, 0.7], 0.022, 0.022, Wood, 5).rod([1.15, 0.36, 0.7], [1.15, 0.37, 1.15], 0.075, 0.06, Wood, 5);
  return s;
}

export function body() {
  const s = new Shape();
  s.rod([-0.1, 0.28, 0], [-0.09, 1.05, 0], 0.075, 0.095, Dark, 7).rod([0.1, 0.28, 0], [0.09, 1.05, 0], 0.075, 0.095, Dark, 7);
  s.rod([0, 0.98, 0], [0, 1.6, 0], 0.16, 0.19, Cloth, 9).ball([0, 1.84, 0.01], [0.1, 0.13, 0.115], Skin).ball([0, 1.88, -0.015], [0.108, 0.115, 0.115], [0.08, 0.06, 0.05]);
  s.rod([-0.2, 1.52, 0], [-0.16, 1.3, 0.24], 0.05, 0.042, Cloth, 6).rod([-0.16, 1.3, 0.24], [-0.02, 1.38, 0.42], 0.04, 0.032, Skin, 6);
  s.rod([0.2, 1.52, 0], [0.2, 1.3, 0.22], 0.05, 0.042, Cloth, 6).rod([0.2, 1.3, 0.22], [0.08, 1.5, 0.45], 0.04, 0.032, Skin, 6);
  return s;
}

export function hand(side) {
  const s = new Shape(), m = side;
  s.rod([m * 0.2, -0.34, -0.36], [m * 0.03, -0.05, -0.05], 0.04, 0.029, Skin, 10);
  s.ball([0, 0, 0], [0.043, 0.036, 0.05], Skin);
  for (let i = 0; i < 4; i++) s.rod([(i - 1.5) * 0.019, 0.012, 0.03], [(i - 1.5) * 0.017, 0.032 - 0.004 * Math.abs(i - 1.5), 0.064], 0.0115, 0.0105, Skin, 6).rod([(i - 1.5) * 0.017, 0.032 - 0.004 * Math.abs(i - 1.5), 0.064], [(i - 1.5) * 0.015, 0.006, 0.081], 0.0105, 0.009, Skin, 6);
  s.rod([-m * 0.036, 0.004, 0], [-m * 0.044, 0.026, 0.05], 0.013, 0.01, Skin, 6);
  return s;
}

export const lamp = () => new Shape().piece(LidLampShape$.Clay(), Clay).piece(LidLampShape$.Pane(), [1, 0.62, 0.26], 1);
export const lid = () => new Shape().piece(LidLampShape$.Hood(), Clay.map((v) => v * 0.85));

function hill(s, at, round, high, sharp, col, seed) {
  const N = 28, M = 9, p = (i, j) => {
    const a = (i * 2 * Math.PI) / N, k = j / M, rough = 1 + 0.32 * (noise((i % N) + seed, j) - 0.5) + 0.16 * Math.sin(a * 3 + seed), r = round * (1 - k) * rough;
    return [at[0] + Math.sin(a) * r, (j === 0 ? -1 : high * Math.pow(k, sharp) * (0.94 + 0.12 * noise((i % N) + seed * 3, j + 7))), at[1] + Math.cos(a) * r];
  };
  for (let i = 0; i < N; i++) for (let j = 0; j < M; j++) {
    const c = col.map((v) => v * (0.75 + 0.5 * noise(i + seed, j + 9)));
    s.flat(p(i, j), p(i + 1, j), p(i + 1, j + 1), c);
    s.flat(p(i, j), p(i + 1, j + 1), p(i, j + 1), c);
  }
}

export function places() {
  const s = new Shape(), of = (id) => Places.find((p) => p.id === id);
  const rock = of('rock'), two = of('sisters'), cay = of('tree'), w = of('wreck');
  hill(s, rock.at, 34, 40, 0.5, Stone, 3);
  hill(s, [rock.at[0] + 2, rock.at[1] - 3], 19, 74, 0.55, Stone, 8);
  hill(s, [two.at[0] - 34, two.at[1]], 58, 46, 1.15, Leaf, 5);
  hill(s, [two.at[0] + 40, two.at[1] - 12], 50, 33, 1.1, Leaf, 11);
  hill(s, cay.at, 24, 3.2, 0.7, [0.4, 0.36, 0.27], 2);
  const [cx, cz] = cay.at;
  let a = [cx, 2.6, cz];
  for (let i = 1; i <= 7; i++) {
    const k = i / 7, b = [cx + 8.5 * k * k, 2.6 + 12.5 * Math.sin(k * 1.35), cz + 1.5 * k];
    s.rod(a, b, 0.42 - 0.03 * i, 0.39 - 0.03 * i, Dark, 7);
    a = b;
  }
  for (let i = 0; i < 11; i++) {
    const q = (i * 2 * Math.PI) / 11 + 0.2, out = (r, y) => [a[0] + Math.sin(q) * r, a[1] + y, a[2] + Math.cos(q) * r], side = [Math.cos(q) * 0.55, -0.1, -Math.sin(q) * 0.55], off = (p, k) => p.map((v, n) => v + side[n] * k);
    const l = [out(0, 0), out(1.9, 0.75), out(3.7, 0.15), out(4.8, -1.4)];
    for (let k = 0; k < 3; k++) for (const m of [-1, 1]) {
      s.flat(l[k], l[k + 1], off(l[k + 1], m * (k === 2 ? 0.1 : 1)), Leaf);
      s.flat(l[k], off(l[k + 1], m * (k === 2 ? 0.1 : 1)), off(l[k], m * (k === 0 ? 0.2 : 1)), Leaf);
    }
  }
  hill(s, w.at, 17, 1.4, 0.6, [0.3, 0.28, 0.23], 14);
  for (let i = 0; i < 8; i++) {
    const z = w.at[1] + (i - 3.5) * 2.7, h = 5.4 - Math.abs(i - 3.5) * 0.5;
    for (const m of [-1, 1]) {
      let b = [w.at[0] + 0.3 * m, 0.4, z];
      for (let k = 1; k <= 4; k++) {
        const n = [w.at[0] + m * 3.4 * Math.sin((k / 4) * 1.45) + 0.5 * k, 0.4 + h * (1 - Math.cos((k / 4) * 1.45)), z];
        if (m < 0 || i % 3 !== 1 || k < 3) s.rod(b, n, 0.22, 0.18, Dark, 5);
        b = n;
      }
    }
  }
  s.rod([w.at[0], 0.4, w.at[1] - 11], [w.at[0], 0.6, w.at[1] + 11.5], 0.35, 0.3, Dark, 6).rod([w.at[0], 0, w.at[1] + 1], [w.at[0] + 8, 21, w.at[1] - 3], 0.32, 0.15, Dark, 7).rod([w.at[0] + 2.2, 14.6, w.at[1] - 5.8], [w.at[0] + 8.8, 13.2, w.at[1] + 2], 0.13, 0.11, Dark, 5);
  const [hx, hz] = Hut.at, y = Hut.high - 1.2, box = (x0, x1, y0, y1, z0, z1, c) => {
    const p = (i) => [i & 1 ? x1 : x0, i & 2 ? y1 : y0, i & 4 ? z1 : z0];
    for (const [q, r, t, u] of [[0, 1, 3, 2], [5, 4, 6, 7], [4, 0, 2, 6], [1, 5, 7, 3], [2, 3, 7, 6]]) (s.flat(p(q), p(r), p(t), c), s.flat(p(q), p(t), p(u), c));
  };
  box(hx - 2.6, hx + 2.6, y - 7, y + 2.6, hz - 6, hz - 0.6, Wood);
  s.flat([hx - 3.2, y + 2.4, hz], [hx + 3.2, y + 2.4, hz], [hx, y + 5, hz - 3.3], Rope);
  s.flat([hx - 3.2, y + 2.4, hz - 6.6], [hx - 3.2, y + 2.4, hz], [hx, y + 5, hz - 3.3], Rope);
  s.flat([hx + 3.2, y + 2.4, hz], [hx + 3.2, y + 2.4, hz - 6.6], [hx, y + 5, hz - 3.3], Rope);
  return s;
}
