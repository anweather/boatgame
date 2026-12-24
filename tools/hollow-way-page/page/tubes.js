// Shapes made of tubes and balls, a few numbers each: torches, cord with its knots, a rope, ledges to hold, stones, the old one's bones, and the plain houses that stand in for the city in the hall.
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

const Wood = [0.24, 0.15, 0.08, 0.05], Tar = [0.075, 0.05, 0.035, 0.2], Hemp = [0.27, 0.215, 0.135, 0.05], Stone = [0.24, 0.215, 0.185, 0.3], Bone = [0.4, 0.345, 0.25, 0.15];

function bent(points, parts) {
  const out = [];
  for (let i = 0; i + 1 < points.length; i++) {
    const [a, b, c, d] = [points[Math.max(0, i - 1)], points[i], points[i + 1], points[Math.min(points.length - 1, i + 2)]];
    for (let k = 0; k < parts; k++) {
      const t = k / parts;
      out.push(b.map((v, j) => 0.5 * (2 * v + (c[j] - a[j]) * t + (2 * a[j] - 5 * v + 4 * c[j] - d[j]) * t * t + (3 * v - a[j] - 3 * c[j] + d[j]) * t * t * t)));
    }
  }
  return [...out, points.at(-1)];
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
  const fine = bent(points, 3);
  for (let i = 0; i + 1 < fine.length; i += 48) s.tube(fine.slice(i, i + 49), 0.008, Hemp, 5);
  points.forEach((p, i) => i % 11 === 5 && s.ball(p, [0.022, 0.018, 0.022], Hemp, 0.2, i, 5));
  const end = points.at(-1);
  for (let k = 0; k < 3; k++) s.tube([end, add(end, [0.05 * (k - 1), -0.05, 0.03 * k])], [0.004, 0.001], Hemp, 4);
  return s;
}

export function rope(s, through) {
  const long = through.slice(1).reduce((sum, p, i) => sum + Math.hypot(...sub(p, through[i])), 0), points = bent(through, Math.max(1, Math.round(long / 0.4 / (through.length - 1))));
  s.tube(points, 0.016, Hemp, 7);
  for (let i = 1; i < points.length; i++) s.ball(points[i], [0.032, 0.03, 0.032], Hemp, 0.15, i, 5);
  return s;
}

export const pebble = (s, at, salt, size = 1) => s.ball([at[0], at[1] + 0.035 * size, at[2]], [0.085 * size, 0.042 * size, 0.07 * size], salt % 3 === 0 ? [0.6, 0.57, 0.5, 0.2] : Stone, 0.35, salt, 6);

export function heap(s, at, many) {
  for (let i = 0; i < many; i++) pebble(s, [at[0] + (luck(i, 1) - 0.5) * 0.7, at[1], at[2] + (luck(i, 2) - 0.5) * 0.7], i, 0.6 + luck(i, 3) * 0.7);
  return s;
}

export function cairn(s, at) {
  const [x, z] = at[0] > 212 ? [0.62, -0.78] : [0.965, 0.262];
  for (let i = 0; i < 4; i++) s.ball([at[0] + (luck(i, at[0]) - 0.5) * 0.05, at[1] + 0.04 + i * 0.085, at[2] + (luck(i, at[2]) - 0.5) * 0.05], [0.15 - i * 0.03, 0.05, 0.13 - i * 0.026], [0.42, 0.4, 0.35, 0.2], 0.35, i + at[0], 6);
  return s.tube([-0.1, 0, 0.12, 0.26, 0.36].map((on) => [at[0] + x * on, at[1] + 0.36, at[2] + z * on]), [0.03, 0.045, 0.045, 0.03, 0.006], [0.42, 0.4, 0.35, 0.2], 7, 0.6);
}

export function oldOne(s, at) {
  const [x, y0, z] = at, y = y0 - 0.34, gone = new Set([4, 11]), spine = Array.from({ length: 19 }, (_, i) => [x - 4.4 + i * 0.41, y + 0.8 + Math.sin(i * 0.2) * 0.42 - (i > 12 ? (i - 12) * 0.03 : 0) + (luck(i, 61) - 0.5) * 0.05, z + 0.5 + Math.sin(i * 0.32) * 0.35 + (luck(i, 62) - 0.5) * 0.07]);
  spine.forEach((p, i) => {
    if (gone.has(i)) return;
    const big = 1.15 - Math.abs(i - 7) * 0.05, lean = (luck(i, 63) - 0.5) * 0.12;
    s.tube([add(p, [-0.16, 0, lean]), add(p, [-0.12, 0, lean]), p, add(p, [0.12, 0, -lean]), add(p, [0.16, 0, -lean])], [0.1, 0.125, 0.085, 0.125, 0.1].map((r) => r * big), Bone, 11);
    if (luck(i, 64) > 0.2) s.tube([p, add(p, [-0.05, 0.2 * big, lean * 0.5]), add(p, [-0.15, 0.4 * big * (0.6 + 0.4 * luck(i, 65)), lean])], [0.06, 0.036, 0.02], Bone, 7, 0.55);
    for (const m of [-1, 1]) s.tube([p, add(p, [-0.03, 0.02, 0.24 * m * big])], [0.045, 0.02], Bone, 6);
  });
  for (let i = 2; i < 15; i++) for (const m of [-1, 1]) {
    if (gone.has(i) || (i === 7 && m > 0) || luck(i, m + 70) > 0.87) continue;
    const p = spine[i], r = 1.08 - Math.abs(i - 7) * 0.075, ends = luck(i, m + 66) > 0.68 ? 0.4 + 0.25 * luck(i, 67) : 1, falls = (luck(i, m + 68) - 0.5) * 0.3;
    s.tube(Array.from({ length: 11 }, (_, k) => {
      const a = (k / 10) * 2.6 * ends;
      return [p[0] - 0.05 * k - falls * (k / 10) ** 2, p[1] + r * (Math.cos(a) - 1) * 0.9, p[2] + m * r * (Math.sin(a) * 0.95 + 0.06)];
    }), Array.from({ length: 11 }, (_, k) => (k === 0 ? 0.075 : 0.052 - 0.0022 * k) * (0.9 + 0.2 * luck(i * 11 + k, 69))), Bone, 8, 0.7);
  }
  s.tube([[x - 0.6, y0 + 0.05, z - 0.95], [x - 0.1, y0 + 0.07, z - 1.12], [x + 0.35, y0 + 0.02, z - 1.05]], [0.045, 0.04, 0.02], Bone, 8, 0.7);
  const h = [x + 3.75, y0 + 0.32, z + 0.75];
  s.tube([add(h, [-0.78, 0.4, 0]), add(h, [-0.62, 0.52, 0]), add(h, [-0.2, 0.52, 0]), add(h, [0.25, 0.42, 0]), add(h, [0.6, 0.25, 0]), add(h, [1.2, 0.09, 0]), add(h, [1.9, -0.02, 0]), add(h, [2.45, -0.07, 0]), add(h, [2.6, -0.11, 0])], [0.2, 0.36, 0.4, 0.42, 0.29, 0.21, 0.155, 0.12, 0.05], Bone, 18, 0.62);
  s.tube([add(h, [-0.6, 0.76, 0]), add(h, [-0.1, 0.8, 0]), add(h, [0.5, 0.52, 0])], [0.05, 0.075, 0.03], Bone, 8);
  const hole = [0.004, 0.0035, 0.003, 0];
  for (const m of [-1, 1]) {
    s.tube([add(h, [-0.62, 0.3, 0.38 * m]), add(h, [-0.15, 0.12, 0.47 * m]), add(h, [0.35, 0.12, 0.4 * m]), add(h, [0.75, 0.1, 0.25 * m])], [0.07, 0.055, 0.06, 0.05], Bone, 9);
    s.ball(add(h, [0.2, 0.44, 0.33 * m]), [0.17, 0.12, 0.1], hole, 0, 0, 10);
    s.tube(Array.from({ length: 13 }, (_, k) => add(h, [0.2 + 0.19 * Math.cos(k * 0.5236), 0.45 + 0.13 * Math.sin(k * 0.5236), (0.415 - 0.03 * Math.cos(k * 0.5236)) * m])), 0.034, Bone, 7);
    s.ball(add(h, [-0.38, 0.42, 0.31 * m]), [0.17, 0.13, 0.09], hole, 0, 0, 9);
    s.ball(add(h, [2.05, 0.05, 0.075 * m]), [0.1, 0.035, 0.05], hole, 0, 0, 7);
    s.tube([add(h, [-0.62, 0.1, 0.42 * m]), add(h, [-0.35, 0, 0.44 * m]), add(h, [0.2, -0.17, 0.4 * m]), add(h, [0.9, -0.28, 0.28 * m]), add(h, [1.7, -0.33, 0.14 * m]), add(h, [2.4, -0.32, 0.05 * m])], [0.06, 0.1, 0.1, 0.08, 0.062, 0.04], Bone, 10);
    for (let k = 0; k < 19; k++) for (const low of [0, 1]) {
      if (luck(k, 71 + m + low * 3) > 0.8) continue;
      const on = 0.62 + k * 0.098 + low * 0.045, wide = 0.255 - k * 0.0095, tall = (0.075 + 0.07 * luck(k, 74 + low)) * (1 - k * 0.018), root = low ? -0.235 - k * 0.0035 : 0.02 - k * 0.0065, way = low ? 1 : -1;
      s.tube([add(h, [on, root, m * wide]), add(h, [on + 0.01, root + way * tall * 0.55, m * (wide + 0.012)]), add(h, [on - 0.02, root + way * tall, m * wide])], [0.021, 0.015, 0.002], [0.5, 0.44, 0.33, 0.5], 6);
    }
  }
  return s;
}

export function straw(s, at, tall) {
  const lean = (luck(at[0], 7) - 0.5) * 0.01;
  return s.tube([[at[0], at[1] + 0.03, at[2]], [at[0], at[1] - 0.02, at[2]], [at[0] + lean, at[1] - tall, at[2]]], [0.012, 0.0045, 0.0032], [0.66, 0.63, 0.56, 0.8], 5);
}
