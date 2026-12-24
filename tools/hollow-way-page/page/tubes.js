// Shapes made of tubes and balls, a few numbers each: hands and sleeves, torches, cord with its knots, a rope, ledges to hold, stones, the old one's bones, and the plain houses that stand in for the city in the hall.
const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]], add = (a, b, k = 1) => [a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k], cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const unit = (v) => {
  const m = Math.hypot(...v) || 1;
  return [v[0] / m, v[1] / m, v[2] / m];
};
export const luck = (i, k = 0) => {
  const v = Math.sin(i * 127.1 + k * 311.7 + 7.3) * 43758.5453;
  return v - Math.floor(v);
};

export class Shapes {
  constructor() {
    this.v = [];
  }

  tri(a, b, c, na, nb, nc, tint) {
    for (const [p, n] of [[a, na], [b, nb], [c, nc]]) this.v.push(p[0], p[1], p[2], n[0], n[1], n[2], ...tint);
  }

  tube(points, round, tint, sides = 8, flat = 1) {
    const rings = [];
    let side = null;
    points.forEach((p, i) => {
      const way = unit(sub(points[Math.min(i + 1, points.length - 1)], points[Math.max(i - 1, 0)]));
      side = unit(side ? sub(side, way.map((v) => v * (side[0] * way[0] + side[1] * way[1] + side[2] * way[2]))) : cross(way, Math.abs(way[1]) < 0.9 ? [0, 1, 0] : [1, 0, 0]));
      const up = cross(way, side), r = Array.isArray(round) ? round[i] : round;
      rings.push(Array.from({ length: sides }, (_, k) => {
        const a = (k / sides) * Math.PI * 2, n = [0, 1, 2].map((j) => side[j] * Math.cos(a) + up[j] * Math.sin(a) * flat);
        return [add(p, n, r), unit(n)];
      }));
    });
    for (let i = 0; i + 1 < rings.length; i++)
      for (let k = 0; k < sides; k++) {
        const [a, na] = rings[i][k], [b, nb] = rings[i][(k + 1) % sides], [c, nc] = rings[i + 1][k], [d, nd] = rings[i + 1][(k + 1) % sides];
        this.tri(a, b, c, na, nb, nc, tint);
        this.tri(b, d, c, nb, nd, nc, tint);
      }
    for (const [ring, at, s] of [[rings[0], points[0], 1], [rings.at(-1), points.at(-1), -1]]) {
      const way = unit(sub(at, points[s > 0 ? 1 : points.length - 2]));
      for (let k = 0; k < sides; k++) this.tri(at, ring[k][0], ring[(k + 1) % sides][0], way, ring[k][1], ring[(k + 1) % sides][1], tint);
    }
    return this;
  }

  ball(at, half, tint, rough = 0, salt = 0, parts = 7) {
    const point = (i, j) => {
      const a = (j / (parts + 2)) * Math.PI * 2, b = (i / parts) * Math.PI, n = [Math.sin(b) * Math.cos(a), Math.cos(b), Math.sin(b) * Math.sin(a)], much = 1 + rough * (luck(i * 13 + (j % (parts + 2)) * (i > 0 && i < parts ? 1 : 0), salt) - 0.5);
      return [[at[0] + n[0] * half[0] * much, at[1] + n[1] * half[1] * much, at[2] + n[2] * half[2] * much], unit([n[0] / half[0], n[1] / half[1], n[2] / half[2]])];
    };
    for (let i = 0; i < parts; i++)
      for (let j = 0; j < parts + 2; j++) {
        const [a, na] = point(i, j), [b, nb] = point(i, j + 1), [c, nc] = point(i + 1, j), [d, nd] = point(i + 1, j + 1);
        if (rough) {
          const n = unit(cross(sub(b, a), sub(c, a))), m = unit(cross(sub(d, b), sub(c, b)));
          this.tri(a, b, c, n, n, n, tint);
          this.tri(b, d, c, m, m, m, tint);
        } else {
          this.tri(a, b, c, na, nb, nc, tint);
          this.tri(b, d, c, nb, nd, nc, tint);
        }
      }
    return this;
  }

  box(at, half, turn, tint) {
    const c = Math.cos(turn), s = Math.sin(turn), p = (x, y, z) => [at[0] + x * half[0] * c + z * half[2] * s, at[1] + y * half[1], at[2] - x * half[0] * s + z * half[2] * c];
    for (const [a, b, d, n] of [[[-1, -1, 1], [1, -1, 1], [-1, 1, 1], [0, 0, 1]], [[1, -1, -1], [-1, -1, -1], [1, 1, -1], [0, 0, -1]], [[1, -1, 1], [1, -1, -1], [1, 1, 1], [1, 0, 0]], [[-1, -1, -1], [-1, -1, 1], [-1, 1, -1], [-1, 0, 0]], [[-1, 1, 1], [1, 1, 1], [-1, 1, -1], [0, 1, 0]]]) {
      const e = [b[0] + d[0] - a[0], b[1] + d[1] - a[1], b[2] + d[2] - a[2]], m = [n[0] * c + n[2] * s, n[1], -n[0] * s + n[2] * c];
      this.tri(p(...a), p(...b), p(...d), m, m, m, tint);
      this.tri(p(...b), p(...e), p(...d), m, m, m, tint);
    }
    return this;
  }
}

const Skin = [0.42, 0.27, 0.18, 0.15], Cloth = [0.2, 0.23, 0.24, 0.05], Wood = [0.24, 0.15, 0.08, 0.05], Tar = [0.075, 0.05, 0.035, 0.2], Hemp = [0.46, 0.36, 0.21, 0.05], Stone = [0.24, 0.215, 0.185, 0.3], Bone = [0.62, 0.55, 0.42, 0.15];

export function handed(s, wrist, way, up, grips, mirrored = 1) {
  const f = unit(way), r = unit(cross(up, f)), u = cross(f, r), at = (x, y, z) => add(add(add(wrist, r, x * mirrored), u, y), f, z);
  s.tube([at(0, 0, -0.01), at(0, 0.002, 0.035), at(0, 0.002, 0.085), at(0, 0, 0.105)], [0.026, 0.036, 0.04, 0.03], Skin, 14, 0.6);
  for (let k = 0; k < 4; k++) {
    const x = -0.03 + k * 0.02, long = [0.062, 0.074, 0.07, 0.054][k], g = grips;
    s.tube([at(x, 0, 0.092), at(x, -0.012 * g, 0.092 + long * (0.52 - 0.12 * g)), at(x, -0.042 * g - 0.004, 0.092 + long * (0.82 - 0.5 * g)), at(x, -0.062 * g - 0.008, 0.092 + long * (1 - 1.15 * g))], [0.0105, 0.0102, 0.0092, 0.007], Skin, 8);
  }
  s.tube([at(-0.03, -0.006, 0.025), at(-0.056, -0.018, 0.055), at(-0.05 + 0.02 * grips, -0.036 * grips - 0.012, 0.085)], [0.015, 0.0125, 0.009], Skin, 6);
  return s;
}

export function arm(s, shoulder, wrist, way, up, grips, mirrored, thin = 1) {
  const middle = add(shoulder.map((v, i) => (v + wrist[i]) / 2), [0, thin < 1 ? -0.16 : -0.09, 0]), cuff = add(wrist, unit(sub(middle, wrist)), 0.07), line = [0, 0.25, 0.5, 0.75, 1], bent = (a, b, c, t) => a.map((v, i) => v * (1 - t) * (1 - t) + 2 * b[i] * t * (1 - t) + c[i] * t * t);
  s.tube([...line, 1.02].map((t) => bent(shoulder, middle, cuff, Math.min(t, 1.02))), [0.072, 0.07, 0.06, 0.059, 0.049, 0.036].map((v) => v * (thin < 1 ? 0.8 : 1)), Cloth, 14, 0.92);
  s.tube([cuff, wrist], [0.031, 0.026], Skin, 12);
  return handed(s, wrist, way, up, grips, mirrored);
}

export function torch(s, foot, way, left = 1) {
  const w = unit(way);
  s.tube([foot, add(foot, w, 0.13), add(foot, w, 0.27), add(foot, w, 0.42)], [0.0085, 0.0115, 0.0105, 0.0125], Wood, 9);
  s.tube([add(foot, w, 0.36), add(foot, w, 0.4), add(foot, w, 0.44 + 0.06 * left), add(foot, w, 0.46 + 0.07 * left)], [0.012, 0.019, 0.02, 0.013], Tar, 10);
  return add(foot, w, 0.42 + 0.06 * left);
}

export function bundle(s, at, turn) {
  for (let i = 0; i < 6; i++) {
    const a = turn + (luck(i, turn * 10) - 0.5) * 0.35, x = (i % 3) * 0.055 - 0.055, y = 0.03 + Math.floor(i / 3) * 0.05, c = Math.cos(a), d = Math.sin(a);
    torch(s, [at[0] + x * d - 0.24 * c, at[1] + y, at[2] - x * c - 0.24 * d], [c, 0.02, d]);
  }
  s.ball([at[0] + 0.42, at[1] + 0.03, at[2] + 0.1], [0.08, 0.05, 0.07], Stone, 0.5, 3);
  return s;
}

export function cord(s, points) {
  if (points.length < 2) return s;
  for (let i = 0; i + 1 < points.length; i += 24) s.tube(points.slice(i, i + 25), 0.009, Hemp, 5);
  points.forEach((p, i) => i % 11 === 5 && s.ball(p, [0.022, 0.018, 0.022], Hemp, 0.2, i, 5));
  const end = points.at(-1);
  for (let k = 0; k < 3; k++) s.tube([end, add(end, [0.05 * (k - 1), -0.05, 0.03 * k])], [0.004, 0.001], Hemp, 4);
  return s;
}

export function rope(s, from, to) {
  const n = 16, points = Array.from({ length: n + 1 }, (_, i) => from.map((v, k) => v + ((to[k] - v) * i) / n));
  s.tube(points, 0.016, Hemp, 7);
  for (let i = 1; i < n; i += 1) s.ball(points[i], [0.032, 0.03, 0.032], Hemp, 0.15, i, 5);
  return s;
}

export function rung(s, at, outward, half) {
  const side = unit(cross([0, 1, 0], outward));
  for (const [on, big] of [[-0.45, 0.9], [0.1, 1.15], [0.6, 0.75]]) s.ball(add(add(at, side, on * half), [0, 1, 0], (luck(at[1], on) - 0.6) * 0.035), [Math.abs(side[0]) * half * 0.75 * big + 0.07, 0.055 * big + 0.02, Math.abs(side[2]) * half * 0.75 * big + 0.07], [0.17, 0.15, 0.13, 0.35], 0.3, at[1] + on, 7);
  return s;
}

export const pebble = (s, at, salt, size = 1) => s.ball([at[0], at[1] + 0.035 * size, at[2]], [0.085 * size, 0.042 * size, 0.07 * size], salt % 3 === 0 ? [0.6, 0.57, 0.5, 0.2] : Stone, 0.35, salt, 6);

export function heap(s, at, many) {
  for (let i = 0; i < many; i++) pebble(s, [at[0] + (luck(i, 1) - 0.5) * 0.7, at[1], at[2] + (luck(i, 2) - 0.5) * 0.7], i, 0.6 + luck(i, 3) * 0.7);
  return s;
}

export function cairn(s, at) {
  for (let i = 0; i < 4; i++) s.ball([at[0] + (luck(i, at[0]) - 0.5) * 0.05, at[1] + 0.04 + i * 0.085, at[2] + (luck(i, at[2]) - 0.5) * 0.05], [0.15 - i * 0.03, 0.05, 0.13 - i * 0.026], [0.58, 0.55, 0.48, 0.2], 0.35, i + at[0], 6);
  return s;
}

export function oldOne(s, at) {
  const [x, y, z] = at, spine = Array.from({ length: 15 }, (_, i) => [x - 4.2 + i * 0.52, y + 0.72 + Math.sin(i * 0.23) * 0.6, z + 0.5 + Math.sin(i * 0.4) * 0.35]);
  spine.forEach((p, i) => {
    s.tube([add(p, [-0.235, 0, 0]), p, add(p, [0.235, 0, 0])], [0.1, 0.085, 0.11].map((r) => r * (1.25 - Math.abs(i - 6) * 0.06)), Bone, 8);
    s.tube([p, add(p, [-0.08, 0.38, 0])], [0.055, 0.02], Bone, 6);
  });
  for (let i = 2; i < 12; i++) for (const m of [-1, 1]) {
    const p = spine[i], r = 0.98 - Math.abs(i - 6) * 0.06, broken = luck(i, m) > 0.78 ? 0.55 : 1;
    s.tube(Array.from({ length: 9 }, (_, k) => {
      const a = (k / 8) * 2.75 * broken;
      return [p[0] - 0.05 * k, p[1] + r * (Math.cos(a) - 1) * 0.86, p[2] + m * r * Math.sin(a)];
    }), [0.055, 0.052, 0.05, 0.048, 0.045, 0.04, 0.035, 0.03, 0.02], Bone, 7);
  }
  const h = [x + 3.7, y + 0.75, z + 0.7];
  s.tube([add(h, [-0.7, 0.45, 0]), add(h, [-0.25, 0.5, 0]), add(h, [0.5, 0.32, 0]), add(h, [1.4, 0.06, 0]), add(h, [2.5, -0.1, 0])], [0.3, 0.5, 0.42, 0.24, 0.07], Bone, 12, 0.72);
  for (const m of [-1, 1]) {
    s.tube([add(h, [-0.5, 0.05, 0.42 * m]), add(h, [0.5, -0.36, 0.4 * m]), add(h, [1.6, -0.5, 0.18 * m]), add(h, [2.35, -0.48, 0.04 * m])], [0.09, 0.1, 0.075, 0.045], Bone, 8);
    s.ball(add(h, [0.02, 0.5, 0.4 * m]), [0.19, 0.15, 0.07], [0.015, 0.012, 0.01, 0], 0, 0, 8);
    for (let k = 0; k < 16; k++) s.tube([add(h, [0.75 + k * 0.1, -0.02 - k * 0.012, m * (0.27 - k * 0.015)]), add(h, [0.77 + k * 0.1, -0.15 - k * 0.01, m * (0.26 - k * 0.015)])], [0.022, 0.004], [0.75, 0.7, 0.58, 0.4], 5);
  }
  return s;
}
