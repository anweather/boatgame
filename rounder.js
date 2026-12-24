// Makes one of the people rounder for whoever stands close: every triangle of their finest shape becomes four, its new corners pushed out by how the shape bends there, and the light goes over from side to side where the edge is not meant as one.
const Crease = 0.42, Bulge = 0.7;

export function rounder(level, { hard = Crease } = {}) {
  const l = level, [x, y, z] = l.at, tris = l.tri.length / 3, spot = (v) => `${x[v]},${y[v]},${z[v]},${l.thing[v]}`, faces = [], by = new Map();
  for (let t = 0; t < tris; t++) {
    const [a, b, c] = [l.tri[t * 3], l.tri[t * 3 + 1], l.tri[t * 3 + 2]], u = [x[b] - x[a], y[b] - y[a], z[b] - z[a]], w = [x[c] - x[a], y[c] - y[a], z[c] - z[a]], n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]], size = Math.hypot(...n);
    faces.push(size > 0 ? { n: n.map((v) => v / size), size } : null);
    if (size > 0) for (const v of [a, b, c]) {
      const key = spot(v);
      if (!by.has(key)) by.set(key, []);
      by.get(key).push(t);
    }
  }
  const unit = (n) => {
    const m = Math.hypot(...n) || 1;
    return n.map((v) => v / m);
  }, sum = (list, near) => unit(list.reduce((s, t) => {
    const f = faces[t];
    return !near || f.n[0] * near[0] + f.n[1] * near[1] + f.n[2] * near[2] > hard ? s.map((v, k) => v + f.n[k] * f.size) : s;
  }, [0, 0, 0])), shared = new Map([...by].map(([key, list]) => [key, sum(list)]));
  const out = { at: [[], [], []], seated: [[], [], []], normal: [[], [], []], first: [], second: [], share: [], thing: [], square: [], tri: [] }, corner = new Map(), add = (from, p, n, k, seated) => {
    const key = `${from},${p.map(Math.round)},${n.map((v) => Math.round(v * 24))}`;
    if (corner.has(key)) return corner.get(key);
    const at = out.first.length;
    for (let c = 0; c < 3; c++) {
      out.at[c].push(Math.round(p[c]));
      out.normal[c].push(Math.round(n[c] * 127));
      out.seated[c].push(Math.round(seated[c]));
    }
    for (const name of ['first', 'second', 'share', 'thing', 'square']) out[name].push(l[name][from]);
    corner.set(key, at);
    return at;
  };
  for (let t = 0; t < tris; t++) {
    if (!faces[t]) continue;
    const v = [0, 1, 2].map((k) => l.tri[t * 3 + k]), p = v.map((i) => [x[i], y[i], z[i]]), n = v.map((i) => sum(by.get(spot(i)), faces[t].n)), whole = v.map((i) => shared.get(spot(i))), sits = v.map((i) => l.seated.map((s) => s[i])), ends = v.map((i, k) => add(i, p[k], n[k], k, sits[k]));
    const mids = [[0, 1], [1, 2], [2, 0]].map(([a, b]) => {
      const m = p[a].map((c, k) => (c + p[b][k]) / 2), off = (i) => (m[0] - p[i][0]) * whole[i][0] + (m[1] - p[i][1]) * whole[i][1] + (m[2] - p[i][2]) * whole[i][2], da = off(a), db = off(b), long = Math.hypot(...p[a].map((c, k) => c - p[b][k])), most = Math.min(1, (long * 0.16) / (Math.abs(da + db) / 2 || 1)), to = m.map((c, k) => c - (Bulge * most * (da * whole[a][k] + db * whole[b][k])) / 2), from = l.share[v[a]] >= l.share[v[b]] ? v[a] : v[b];
      return add(from, to, unit(n[a].map((c, k) => c + n[b][k])), 0, sits[a].map((s, k) => (s + sits[b][k]) / 2));
    });
    out.tri.push(ends[0], mids[0], mids[2], mids[0], ends[1], mids[1], mids[2], mids[1], ends[2], mids[0], mids[1], mids[2]);
  }
  if (out.first.length > 65535) return l;
  return Object.assign(l, { n: out.first.length, at: out.at.map((a) => Int16Array.from(a)), seated: out.seated.map((a) => Int8Array.from(a)), normal: out.normal.map((a) => Int8Array.from(a)), first: Uint8Array.from(out.first), second: Uint8Array.from(out.second), share: Uint8Array.from(out.share), thing: Uint8Array.from(out.thing), square: Int16Array.from(out.square), tri: Uint16Array.from(out.tri) });
}
