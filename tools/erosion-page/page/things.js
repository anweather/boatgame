// What stands on the erosion page's ground: a tree, a small town's houses and the works that keep its bank, as plain triangles.
export function mesh() {
  const place = [], way = [], paint = [];
  const tri = (a, b, c, col, n) => {
    if (!n) {
      const u = b.map((v, i) => v - a[i]), w = c.map((v, i) => v - a[i]);
      n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]];
      const l = Math.hypot(...n) || 1;
      n = n.map((v) => v / l);
    }
    place.push(...a, ...b, ...c);
    for (let k = 0; k < 3; k++) {
      way.push(...n);
      paint.push(...[col].flat());
    }
  };
  const quad = (a, b, c, d, col) => (tri(a, b, c, col), tri(a, c, d, col));
  const box = (at, turn, size, col, lean = [0, 0]) => {
    const [w, h, l] = size, c = Math.cos(turn), s = Math.sin(turn), p = (x, y, z) => [at[0] + (x * w + lean[0] * y * h) * c - (z * l + lean[1] * y * h) * s, at[1] + y * h, at[2] + (x * w + lean[0] * y * h) * s + (z * l + lean[1] * y * h) * c], q = [p(-0.5, 0, -0.5), p(0.5, 0, -0.5), p(0.5, 0, 0.5), p(-0.5, 0, 0.5), p(-0.5, 1, -0.5), p(0.5, 1, -0.5), p(0.5, 1, 0.5), p(-0.5, 1, 0.5)];
    for (const [a, b, d, e] of [[0, 4, 5, 1], [1, 5, 6, 2], [2, 6, 7, 3], [3, 7, 4, 0], [4, 7, 6, 5], [0, 1, 2, 3]]) quad(q[a], q[b], q[d], q[e], col);
  };
  const lump = (at, size, col, rough = 0.2, salt = 0) => {
    const v = [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]], f = [[2, 4, 0], [2, 1, 4], [2, 5, 1], [2, 0, 5], [3, 0, 4], [3, 4, 1], [3, 1, 5], [3, 5, 0]];
    const put = (p) => {
      const l = Math.hypot(...p), u = p.map((x) => x / l), r = 1 + rough * Math.sin(u[0] * 5.1 + salt * 3.7) * Math.cos(u[1] * 4.3 + salt) + rough * 0.6 * Math.sin(u[2] * 7.7 + salt * 1.9);
      return { p: u.map((x, i) => at[i] + x * r * size[i]), n: u };
    }, half = (a, b) => a.map((x, i) => (x + b[i]) / 2);
    for (const [a, b, c] of f) {
      const A = v[a], B = v[b], C = v[c], ab = half(A, B), bc = half(B, C), ca = half(C, A);
      for (const t of [[A, ab, ca], [ab, B, bc], [ca, bc, C], [ab, bc, ca]]) {
        const q = t.map(put);
        place.push(...q.flatMap((x) => x.p));
        way.push(...q.flatMap((x) => x.n));
        for (let k = 0; k < 3; k++) paint.push(...[col].flat());
      }
    }
  };
  return { place, way, paint, tri, quad, box, lump };
}

export function tree() {
  const m = mesh();
  m.box([0, 0, 0], 0.3, [0.34, 3.4, 0.34], 0, [0.05, 0]);
  m.lump([0.1, 5.2, 0], [2.3, 1.7, 2.2], 1, 0.24, 1);
  m.lump([1.3, 4.3, 0.9], [1.6, 1.2, 1.5], 1, 0.24, 2);
  m.lump([-1.2, 4.1, -0.5], [1.7, 1.2, 1.6], 1, 0.24, 3);
  return m;
}

const Wood = [0.24, 0.165, 0.10], Pale = [0.38, 0.28, 0.17], Thatch = [0.40, 0.32, 0.185], Wall = [0.45, 0.35, 0.215], Stone = [0.27, 0.255, 0.23], Leaf = [0.17, 0.25, 0.08], Dark = [0.05, 0.04, 0.03];

export function house(m, at, turn, size = 1) {
  const c = Math.cos(turn), s = Math.sin(turn), p = (x, y, z) => [at[0] + (x * c - z * s) * size, at[1] + y * size, at[2] + (x * s + z * c) * size];
  for (const x of [-2.3, 0, 2.3]) for (const z of [-1.6, 1.6]) m.box(p(x, -1.2, z), turn, [0.2 * size, 1.9 * size, 0.2 * size], Wood);
  m.box(p(0, 0.6, 0), turn, [5.4 * size, 0.16 * size, 4 * size], Pale);
  m.box(p(0, 0.76, 0), turn, [4.7 * size, 1.75 * size, 3.2 * size], Wall);
  m.box(p(0.5, 0.76, 1.61), turn, [0.85 * size, 1.45 * size, 0.06 * size], Dark);
  for (const x of [-2.35, -1.2, 1.4, 2.35]) for (const z of [-1.63, 1.63]) m.box(p(x, 0.76, z), turn, [0.13 * size, 1.75 * size, 0.1 * size], Wood);
  const e = 2.15, r = 4.5, w = 3.3, l = 2.7, k = 2.3;
  m.quad(p(-w, e, l), p(w, e, l), p(k, r, 0), p(-k, r, 0), Thatch);
  m.quad(p(w, e, -l), p(-w, e, -l), p(-k, r, 0), p(k, r, 0), Thatch);
  m.tri(p(w, e, l), p(w, e, -l), p(k, r, 0), Thatch);
  m.tri(p(-w, e, -l), p(-w, e, l), p(-k, r, 0), Thatch);
  m.quad(p(-w, e - 0.02, -l), p(w, e - 0.02, -l), p(w, e - 0.02, l), p(-w, e - 0.02, l), Dark);
  m.box(p(0, r - 0.08, 0), turn, [4.9 * size, 0.2 * size, 0.3 * size], Wood);
}

export function works(m, all, high, forsaken) {
  all.forEach((w, i) => {
    const out = high(w.x + -w.ay * w.side * 0.7, w.y + w.ax * w.side * 0.7), here = high(w.x, w.y), top = Math.max(out, here) + 0.12, turn = Math.atan2(-w.ay, w.ax), odd = Math.sin(i * 12.9) * 0.5 + 0.5;
    if (!w.stands) {
      if (!forsaken && w.kind !== 0) m.box([w.x - -w.ay * w.side * 0.7, here - 0.3, -(w.y - w.ax * w.side * 0.7)], turn + odd, [0.13, 0.75, 0.13], Wood, [0.7, -0.5 * w.side]);
      return;
    }
    if (w.kind === 0) for (let k = 0; k < 5; k++) m.lump([w.x + w.ax * (k * 0.24 - 0.5), top - 0.12 - (k % 3) * 0.36, -(w.y + w.ay * (k * 0.24 - 0.5))], [0.36, 0.24, 0.32], Stone.map((v) => v * (0.8 + 0.4 * ((k * 7 + i * 3) % 5) / 5)), 0.2, i + k);
    if (w.kind === 1) {
      for (const k of [-0.33, 0, 0.33]) m.box([w.x + w.ax * k, top - 1.5, -(w.y + w.ay * k)], turn, [0.13, 1.8 + 0.14 * Math.sin(i * 5 + k * 9), 0.13], Wood);
      for (const y of [0.1, 0.42]) m.box([w.x, top - y, -w.y], turn, [1.08, 0.09, 0.2], Pale);
    }
    if (w.kind === 2) {
      m.box([w.x, top - 0.6, -w.y], turn, [0.15, 1.2, 0.15], Wood, [0, 0.15]);
      for (let k = 0; k < 7; k++) {
        const a = k * 0.9 + odd * 6, r = 0.35 + 0.12 * (k % 3);
        m.box([w.x, top + 0.45, -w.y], a, [0.05, 1.05 + 0.3 * odd, 0.05], Leaf, [r, 0.1]);
      }
      m.lump([w.x, top + 1.15, -w.y], [0.72, 0.55, 0.72], Leaf, 0.25, i);
    }
  });
}
