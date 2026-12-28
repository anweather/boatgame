// The few shapes the page makes for itself (brief 421): three trees as trunks under heaps of leaves, near and far, and the raft with her mast, her sail and two people. Corners as the shaders take them: place, way (the fourth says leaf), look (paint, the fourth says cloth).
const ico = (() => {
  const t = (1 + Math.sqrt(5)) / 2, p = [[-1, t, 0], [1, t, 0], [-1, -t, 0], [1, -t, 0], [0, -1, t], [0, 1, t], [0, -1, -t], [0, 1, -t], [t, 0, -1], [t, 0, 1], [-t, 0, -1], [-t, 0, 1]].map((v) => v.map((x) => x / Math.hypot(1, t)));
  return { p, f: [[0, 11, 5], [0, 5, 1], [0, 1, 7], [0, 7, 10], [0, 10, 11], [1, 5, 9], [5, 11, 4], [11, 10, 2], [10, 7, 6], [7, 1, 8], [3, 9, 4], [3, 4, 2], [3, 2, 6], [3, 6, 8], [3, 8, 9], [4, 9, 5], [2, 4, 11], [6, 2, 10], [8, 6, 7], [9, 8, 1]] };
})();
const split = (s) => {
  const p = [...s.p], f = [], kept = {}, mid = (a, b) => {
    const k = a < b ? `${a},${b}` : `${b},${a}`;
    if (kept[k] === undefined) {
      const m = p[a].map((x, i) => x + p[b][i]), l = Math.hypot(...m);
      kept[k] = p.push(m.map((x) => x / l)) - 1;
    }
    return kept[k];
  };
  for (const [a, b, c] of s.f) {
    const x = mid(a, b), y = mid(b, c), z = mid(c, a);
    f.push([a, x, z], [b, y, x], [c, z, y], [x, y, z]);
  }
  return { p, f };
};
const round = split(ico), rand = (k) => {
  const s = Math.sin(k * 127.1 + 311.7) * 43758.5453;
  return s - Math.floor(s);
};

class Made {
  constructor() {
    this.v = [];
    this.t = [];
  }
  corner(p, w, l) { return this.v.push(...p, ...w, ...l) / 11 - 1; }
  ball(s, at, size, leaf, look, rough, seed) {
    const first = this.v.length / 11;
    s.p.forEach((q, k) => {
      const r = 1 + rough * (rand(k * 3.1 + seed) - 0.5) * 2;
      this.corner(q.map((x, i) => at[i] + x * size[i] * r), [...q, leaf], look);
    });
    for (const f of s.f) this.t.push(...f.map((i) => first + i));
  }
  tube(a, b, ra, rb, look, sides = 6) {
    const way = b.map((x, i) => x - a[i]), l = Math.hypot(...way), f = way.map((x) => x / l), u = Math.abs(f[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], r = [f[1] * u[2] - f[2] * u[1], f[2] * u[0] - f[0] * u[2], f[0] * u[1] - f[1] * u[0]], m = Math.hypot(...r), x = r.map((v) => v / m), y = [f[1] * x[2] - f[2] * x[1], f[2] * x[0] - f[0] * x[2], f[0] * x[1] - f[1] * x[0]], first = this.v.length / 11;
    for (let k = 0; k <= sides; k++) {
      const t = (k / sides) * 2 * Math.PI, w = x.map((v, i) => v * Math.cos(t) + y[i] * Math.sin(t));
      this.corner(a.map((v, i) => v + w[i] * ra), [...w, 0], look);
      this.corner(b.map((v, i) => v + w[i] * rb), [...w, 0], look);
    }
    for (let k = 0; k < sides; k++) this.t.push(first + 2 * k, first + 2 * k + 1, first + 2 * k + 2, first + 2 * k + 2, first + 2 * k + 1, first + 2 * k + 3);
  }
  done() { return { corners: new Float32Array(this.v), tris: new Uint16Array(this.t) }; }
}

export function tree(kind, near) {
  const m = new Made(), s = near ? round : ico, bark = [0, 0, 0, 0], heaps = near ? [13, 11, 10][kind] : [6, 5, 5][kind], trunk = [0.5, 0.34, 0.46][kind];
  if (near) {
    m.tube([0, -0.05, 0], [0.02, trunk, 0.01], 0.024, 0.014, bark, 5);
    for (let k = 0; k < 4; k++) m.tube([0.02, trunk * (0.7 + 0.08 * k), 0.01], [0.24 * Math.cos(k * 1.7 + kind), trunk + 0.16 + 0.05 * k, 0.24 * Math.sin(k * 1.7 + kind)], 0.011, 0.005, bark, 4);
  } else m.tube([0, -0.05, 0], [0.02, trunk + 0.1, 0.01], 0.022, 0.012, bark, 3);
  for (let k = 0; k < heaps; k++) {
    const a = k * 2.4 + kind, r = Math.sqrt((k + 0.3) / heaps) * [0.26, 0.23, 0.36][kind], up = [0.62 + 0.3 * (1 - r / 0.27) + 0.05 * rand(k), 0.44 + 0.42 * (1 - r / 0.24), 0.66 + 0.12 * (1 - r / 0.37)][kind], size = [0.13, 0.125, 0.12][kind] * (0.8 + 0.5 * rand(k + 9)) * (near ? 1 : 1.35);
    m.ball(s, [r * Math.cos(a), up, r * Math.sin(a)], [size, size * [0.72, 0.8, 0.42][kind], size], 1, bark, 0.17, k + 20 * kind);
  }
  return m.done();
}

export function raft() {
  const m = new Made(), wood = (k) => [0.5 + 0.04 * (k % 3), 0.4 + 0.035 * (k % 3), 0.29 + 0.03 * (k % 2), 0], rope = [0.72, 0.62, 0.42, 0], first = () => m.v.length / 11;
  for (let k = 0; k < 8; k++) m.tube([-2.1 + 0.6 * k, 0, -4.4 + 0.25 * (k % 3)], [-2.1 + 0.6 * k, 0.02, 4.4 - 0.3 * ((k * 2) % 3)], 0.3, 0.28, wood(k), 9);
  for (const z of [-3, 0.2, 3]) m.tube([-2.4, 0.33, z], [2.4, 0.33, z], 0.1, 0.1, wood(1), 7);
  m.tube([0, 0.1, 0.9], [0, 8.3, 0.9], 0.13, 0.09, wood(2), 8);
  m.tube([-1.9, 7.9, 1.05], [2.7, 7.9, 1.05], 0.06, 0.06, wood(0), 6);
  m.tube([-1.8, 4.05, 1.05], [2.6, 4.05, 1.05], 0.045, 0.045, wood(0), 6);
  for (const [x, z] of [[-2.25, 0.2], [2.25, 0.2], [0, 4.2]]) m.tube([0, 8, 0.9], [x, 0.3, z], 0.018, 0.018, rope, 4);
  for (const s of [1, -1]) {
    const f = first(), n = 10;
    for (let j = 0; j <= n; j++) for (let i = 0; i <= n; i++) m.corner([-1.7 + 4.2 * (i / n), 4.1 + 3.75 * (j / n), 1.1], [0, 0, s, 0], [0.9 - 0.05 * (i % 2), 0.84 - 0.05 * (i % 2), 0.68, 1]);
    for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) m.t.push(f + j * (n + 1) + i, f + j * (n + 1) + i + 1, f + (j + 1) * (n + 1) + i, f + (j + 1) * (n + 1) + i, f + j * (n + 1) + i + 1, f + (j + 1) * (n + 1) + i + 1);
  }
  const person = (x, z, cloth, sits) => {
    const y = 0.42, skin = [0.6, 0.41, 0.29, 0], h = sits ? 0.45 : 0.86;
    for (const s of [-0.1, 0.1]) m.tube([x + s, y, z + (sits ? 0.45 : 0)], [x + s, y + h, z], 0.07, 0.09, [0.3, 0.26, 0.22, 0], 6);
    m.tube([x, y + h - 0.08, z], [x, y + h + 0.36, z], 0.15, 0.2, cloth, 9);
    m.ball(round, [x, y + h + 0.4, z], [0.23, 0.14, 0.14], 0, cloth, 0.02, 1);
    for (const s of [-1, 1]) m.tube([x + s * 0.2, y + h + 0.5, z], [x + s * 0.27, y + h + 0.02, z + 0.22], 0.05, 0.04, skin, 5);
    m.ball(round, [x, y + h + 0.79, z + 0.02], [0.105, 0.13, 0.115], 0, skin, 0.02, 2);
    m.ball(round, [x, y + h + 0.84, z - 0.02], [0.115, 0.11, 0.12], 0, [0.16, 0.12, 0.09, 0], 0.05, 3);
  };
  person(-1.3, 2.6, [0.3, 0.38, 0.5, 0], true);
  return m.done();
}

export function cairn() {
  const m = new Made();
  let y = 0;
  for (let k = 0; k < 8; k++) {
    const wide = 0.46 - 0.05 * k, tall = 0.12 - 0.006 * k, shade = 0.56 + 0.06 * (k % 3);
    m.ball(round, [0.05 * Math.sin(k * 2.1), y + tall * 0.8, 0.05 * Math.cos(k * 3.3)], [wide, tall, wide * (0.78 + 0.1 * (k % 2))], 0, [shade, shade * 0.8, shade * 0.66, 0], 0.09, k + 3);
    y += tall * 1.62;
  }
  return m.done();
}

export function pennant() {
  const m = new Made(), f = 0;
  for (let i = 0; i <= 8; i++) for (const s of [-1, 1]) m.corner([s * 0.16 * (1 - i / 9), 0.03 * Math.sin(i), i * 0.19], [0, 1, 0, 0], [0.86, 0.24, 0.16, 0]);
  for (let i = 0; i < 8; i++) m.t.push(f + 2 * i, f + 2 * i + 1, f + 2 * i + 2, f + 2 * i + 2, f + 2 * i + 1, f + 2 * i + 3);
  return m.done();
}
