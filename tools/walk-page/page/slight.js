// The small things a shape would lose where it is drawn plainly: a path's row of stones, the ring round a post, a pot. A shape has its fine form and a plain one for afar, and some of what it is made of has all but gone from the plain one; whoever stands beside it on a phone that can draw no more fine shapes would see it go. So each such thing, a body of its own by its corners, gets a form in between: its corners gathered on a small lattice, a few faces each. No drawing here and no town.
const Gone = 0.08, Least = 0.1, Few = 14, Across = 2, Unseen = 2 | 8;

const faces = (groups = []) => {
  const by = new Map();
  for (const g of groups) by.set(g.look, (by.get(g.look) ?? 0) + g.tri.length / 3);
  return by;
};

export function goneFrom(shape, afar = 1) {
  const fine = faces(shape.levels[0]), plain = faces(shape.levels[afar]), all = [...fine].filter(([look, n]) => n && (plain.get(look) ?? 0) < n * Gone);
  return { looks: new Set(all.map(([look]) => look)), whole: fine.size > 0 && plain.size === 0 };
}

function bodiesOf({ at, tri }) {
  const n = at.length / 3, over = Int32Array.from({ length: n }, (_, i) => i), same = new Map(), bodies = new Map(), top = (i) => {
    while (over[i] !== i) i = over[i] = over[over[i]];
    return i;
  };
  for (let i = 0; i < n; i++) {
    const key = `${at[i * 3]},${at[i * 3 + 1]},${at[i * 3 + 2]}`, was = same.get(key);
    if (was === undefined) same.set(key, i);
    else over[top(i)] = top(was);
  }
  for (let t = 0; t < tri.length; t += 3) for (const k of [1, 2]) over[top(tri[t + k])] = top(tri[t]);
  for (let t = 0; t < tri.length; t += 3) {
    const own = top(tri[t]);
    if (!bodies.has(own)) bodies.set(own, []);
    bodies.get(own).push(t);
  }
  return bodies.values();
}

function gathered({ at, tri }, starts, lo, long) {
  const first = new Map(), to = (v) => {
    const key = [0, 1, 2].map((c) => Math.round(((at[v * 3 + c] - lo[c]) / (long[c] || 1)) * Across)).join();
    if (!first.has(key)) first.set(key, v);
    return first.get(key);
  }, met = new Set(), out = [];
  for (const t of starts) {
    const three = [0, 1, 2].map((k) => to(tri[t + k])), key = [...three].sort((a, b) => a - b).join();
    if (new Set(three).size < 3 || met.has(key)) continue;
    met.add(key);
    out.push(...three);
  }
  return out;
}

export function* slighting(shape, afar = 1) {
  const { looks, whole } = goneFrom(shape, afar), out = [];
  for (const g of shape.levels[0]) {
    if (!looks.has(g.look) || g.kind & Unseen) continue;
    const { at, tri, place } = g, kept = [];
    yield;
    let many = 0;
    for (const starts of bodiesOf(g)) {
      if (!(++many & 31)) yield;
      const lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
      for (const t of starts) for (let k = 0; k < 9; k++) {
        const c = k % 3, v = at[tri[t + ((k / 3) | 0)] * 3 + c];
        if (v < lo[c]) lo[c] = v;
        if (v > hi[c]) hi[c] = v;
      }
      const long = hi.map((v, c) => v - lo[c]), [, second] = long.map((v) => v * shape.step).sort((a, b) => a - b);
      if (!whole && second < Least) continue;
      kept.push(...(starts.length <= Few ? starts.flatMap((t) => [tri[t], tri[t + 1], tri[t + 2]]) : gathered(g, starts, lo, long)));
    }
    yield;
    if (!kept.length) continue;
    const own = new Map();
    for (const v of kept) if (!own.has(v)) own.set(v, own.size);
    const all = [...own.keys()];
    out.push({ ...g, at: Int32Array.from(all.flatMap((v) => [at[v * 3], at[v * 3 + 1], at[v * 3 + 2]])), tri: Uint32Array.from(kept, (v) => own.get(v)), ...(place ? { place: place.constructor.from(all.flatMap((v) => [place[v * 2], place[v * 2 + 1]])) } : {}) });
  }
  return { step: shape.step, looks, levels: [out] };
}
