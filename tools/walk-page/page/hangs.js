// What would hang in the air when a town is drawn coarsely from afar: thin legs, lines and poles are the first that a coarse shape leaves out, and the slab, the square or the gourd they held up stays behind with nothing under it. Of each shape that stands once in the town the coarse form is taken apart into its pieces, and a small piece, or a cloth or a plank that was strung on ropes, that touches neither the ground nor anything that does is named, face by face, so that it is not laid. Asked once when a page is made (web-game/site/make.mjs), not while one walks.
import { placed } from './town.js';

const Cloth = /(pandanus|indigo|saffron|mat|treebark|darkwood|rope|oldplank)$/, Strung = 9, Small = 3.6, Clear = 0.45, Touches = 0.12, Square = 4;

export function piecesOf(cut, put) {
  const { at, tri } = cut, faces = tri.length / 3, spot = new Map(), own = new Int32Array(cut.corners), up = [];
  const root = (i) => {
    while (up[i] !== i) i = up[i] = up[up[i]];
    return i;
  };
  for (let c = 0; c < cut.corners; c++) {
    const key = `${Math.round(at[c * 3] * 100)},${Math.round(at[c * 3 + 1] * 100)},${Math.round(at[c * 3 + 2] * 100)}`;
    if (!spot.has(key)) up.push(spot.set(key, up.length).get(key));
    own[c] = spot.get(key);
  }
  for (let f = 0; f < faces; f++) for (const k of [1, 2]) {
    const a = root(own[tri[f * 3]]), b = root(own[tri[f * 3 + k]]);
    if (a !== b) up[a] = b;
  }
  const all = new Map();
  for (let f = 0; f < faces; f++) {
    const r = root(own[tri[f * 3]]), p = all.get(r) ?? all.set(r, { faces: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] }).get(r);
    p.faces.push(f);
    for (let k = 0; k < 3; k++) {
      const c = tri[f * 3 + k] * 3, w = put(at[c], at[c + 1], at[c + 2]);
      for (let x = 0; x < 3; x++) {
        p.lo[x] = Math.min(p.lo[x], w[x]);
        p.hi[x] = Math.max(p.hi[x], w[x]);
      }
    }
  }
  return [...all.values()];
}

export function hanging(pieces, groundAt) {
  const by = new Map(), up = pieces.map((_, i) => i), firm = pieces.map((p) => p.stands || p.lo[1] < groundAt((p.lo[0] + p.hi[0]) / 2, (p.lo[2] + p.hi[2]) / 2) + Clear || Math.hypot(p.hi[0] - p.lo[0], p.hi[2] - p.lo[2]) > (p.strung ? Strung : Small));
  const root = (i) => {
    while (up[i] !== i) i = up[i] = up[up[i]];
    return i;
  };
  const meets = (a, b) => [0, 1, 2].every((k) => a.lo[k] - Touches < b.hi[k] && b.lo[k] - Touches < a.hi[k]);
  pieces.forEach((p, i) => {
    for (let x = Math.floor((p.lo[0] - Touches) / Square); x <= Math.floor((p.hi[0] + Touches) / Square); x++) for (let z = Math.floor((p.lo[2] - Touches) / Square); z <= Math.floor((p.hi[2] + Touches) / Square); z++) {
      const key = `${x},${z}`, there = by.get(key) ?? by.set(key, []).get(key);
      for (const j of there) {
        const a = root(i), b = root(j);
        if (a === b || (firm[a] && firm[b]) || !meets(p, pieces[j])) continue;
        up[a] = b;
        firm[b] ||= firm[a];
      }
      there.push(i);
    }
  });
  return pieces.filter((_, i) => !firm[root(i)]);
}

export function hangsOf(town) {
  const { parts, names } = town.facts, many = new Map(), out = {};
  for (const [s] of parts) many.set(s, (many.get(s) ?? 0) + 1);
  for (const level of [1, 2]) {
    const all = [], named = {};
    parts.forEach((p, i) => {
      const shape = town.shapes[p[0]], put = (x, y, z) => placed(p, x, y, z);
      const cut = many.get(p[0]) === 1 && i >= names.length && shape.levels[level]?.length ? town.cut(shape, level) : null;
      if (many.get(p[0]) === 1 && i >= names.length) return void (cut && all.push(...piecesOf(cut, put).map((q) => ({ ...q, shape: p[0], strung: Cloth.test(town.facts.lookNames[cut.look[cut.tri[q.faces[0] * 3]]] ?? '') }))));
      const { lo, hi } = town.boundsOf(shape), whole = { lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9], stands: true };
      if (lo[0] > hi[0]) return;
      for (let q = 0; q < 8; q++) put(q & 1 ? hi[0] : lo[0], q & 2 ? hi[1] : lo[1], q & 4 ? hi[2] : lo[2]).forEach((v, x) => {
        whole.lo[x] = Math.min(whole.lo[x], v);
        whole.hi[x] = Math.max(whole.hi[x], v);
      });
      all.push(whole);
    });
    for (const p of hanging(all, (x, z) => town.heightAt(x, z))) (named[p.shape] ??= []).push(...p.faces);
    if (Object.keys(named).length) out[level] = named;
  }
  return out;
}
