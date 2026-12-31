// Things of straight sides, heaps and bent stems for what lies about at the White Salt City and on its barges: boxes, cones and rods, laid once into one drawing for each evenness of light and drawn with the raft's own shader (arms.js), as often as one likes and wherever a matrix puts them. They are laid three metres up and set down again by the matrix, for that shader takes whatever lies low for wet.
import { Arms } from './arms.js';

const Sides = 12, Dry = 3, Still = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);

export function box([x, y, z], [a, b, c], yaw, put) {
  const s = Math.sin(yaw), k = Math.cos(yaw), at = (u, v, w) => [x + u * a * k + w * c * s, y + v * b, z - u * a * s + w * c * k], turned = (u, v, w) => [u * k + w * s, v, -u * s + w * k];
  for (const [n, p, q] of [[[1, 0, 0], [0, 1, 0], [0, 0, 1]], [[-1, 0, 0], [0, 0, 1], [0, 1, 0]], [[0, 1, 0], [0, 0, 1], [1, 0, 0]], [[0, -1, 0], [1, 0, 0], [0, 0, 1]], [[0, 0, 1], [1, 0, 0], [0, 1, 0]], [[0, 0, -1], [0, 1, 0], [1, 0, 0]]]) {
    const of = (i, j) => at(...n.map((v, m) => v + p[m] * i + q[m] * j));
    for (const [i, j] of [[-1, -1], [1, -1], [1, 1], [-1, -1], [1, 1], [-1, 1]]) put(of(i, j), turned(...n));
  }
}

export function heap([x, y, z], wide, high, deep, put) {
  const rim = (i) => [Math.cos((i / Sides) * Math.PI * 2), Math.sin((i / Sides) * Math.PI * 2)], low = (i) => 0.92 + 0.08 * Math.sin(i * 2.4);
  for (let i = 0; i < Sides; i++) {
    const [a, b] = [rim(i), rim(i + 1)], n = ([c, s]) => [c * 0.6, 0.8, s * 0.6], foot = (r, k, up) => [x + r[0] * wide * k, y + high * up, z + r[1] * deep * k];
    const [p, q, r, t] = [foot(a, low(i), 0), foot(b, low((i + 1) % Sides), 0), foot(b, 0.45, 0.68), foot(a, 0.45, 0.68)];
    for (const [v, m] of [[p, a], [q, b], [r, b], [p, a], [r, b], [t, a]]) put(v, n(m));
    for (const [v, m] of [[t, a], [r, b]]) put(v, n(m));
    put([x, y + high, z], [0, 1, 0]);
  }
}

function dried(m) {
  const out = Float32Array.from(m);
  for (let i = 0; i < 3; i++) out[12 + i] -= m[4 + i] * Dry;
  return out;
}

export class Shapes extends Arms {
  lays(all) {
    this.standing([]);
    const { gl } = this, groups = [];
    for (const { put, tint, even = 1 } of all) {
      const key = tint.join(), fits = (o) => o.even === even && (o.keys.includes(key) || o.keys.length < 16);
      let g = groups.find(fits);
      if (!g) groups.push((g = { even, keys: [], looks: new Float32Array(48), at: [] }));
      if (!g.keys.includes(key)) g.looks.set(tint, g.keys.push(key) * 3 - 3);
      const look = g.keys.indexOf(key);
      put((p, n) => g.at.push(p[0], p[1] + Dry, p[2], look, ...n));
    }
    this.stands = groups.map(({ even, looks, at }) => {
      const g = { even, looks, many: at.length / 7, vao: gl.createVertexArray(), buffer: gl.createBuffer() };
      this.holds(g.vao, g.buffer, at);
      return g;
    });
    return this;
  }

  drawAt(matrix, all, counted) {
    this.raft = { pose: true, body: dried(matrix ?? Still), shade: (a) => ({ sunHere: a.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) };
    this.draw(all, counted);
  }
}

export const moved = (parts, m) => parts.map((part) => ({ ...part, put: (p) => part.put((v, n) => p(...[v, n].map((a, is) => [0, 1, 2].map((k) => m[k] * a[0] + m[4 + k] * a[1] + m[8 + k] * a[2] + (is ? 0 : m[12 + k]))))) }));

export const boxed = (at, half, tint, { yaw = 0, even = 1 } = {}) => ({ tint, even, put: (p) => box(at, half, yaw, p) });
export const heaped = (at, wide, high, tint, { deep = wide, even = 1 } = {}) => ({ tint, even, put: (p) => heap(at, wide, high, deep, p) });

export function rod(a, b, wide, tint, { to = wide, even = 1, sides = 6 } = {}) {
  const way = b.map((v, i) => v - a[i]), l = Math.hypot(...way) || 1, z = way.map((v) => v / l), up = Math.abs(z[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], cross = (p, q) => [p[1] * q[2] - p[2] * q[1], p[2] * q[0] - p[0] * q[2], p[0] * q[1] - p[1] * q[0]], x_ = cross(up, z), m = Math.hypot(...x_), x = x_.map((v) => v / m), y = cross(z, x);
  return { tint, even, put: (p) => {
    const out = (i) => x.map((v, k) => v * Math.cos((i / sides) * Math.PI * 2) + y[k] * Math.sin((i / sides) * Math.PI * 2)), at = (from, n, r) => from.map((v, k) => v + n[k] * r);
    for (let i = 0; i < sides; i++) {
      const [n, o] = [out(i), out(i + 1)];
      for (const [v, w] of [[at(a, n, wide), n], [at(a, o, wide), o], [at(b, o, to), o], [at(a, n, wide), n], [at(b, o, to), o], [at(b, n, to), n], [at(b, n, to), z], [at(b, o, to), z], [b, z]]) p(v, w);
    }
  } };
}
