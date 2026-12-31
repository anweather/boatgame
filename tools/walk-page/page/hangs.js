// What would hang in the air when a town is drawn coarsely from afar: thin legs, lines and poles are the first that a coarse shape leaves out, and the slab, the square or the gourd they held up stays behind with nothing under it. Of each shape that stands once in the town the coarse form is taken apart into its pieces, and a small piece, or a cloth or a plank that was strung on ropes, that touches neither the ground nor anything that does is named, face by face, so that it is not laid. Asked once when a page is made (web-game/site/make.mjs), not while one walks.
import { placed } from './town.js';

const Cloth = /(pandanus|indigo|saffron|mat|treebark|darkwood|rope|oldplank)$/, Leaves = /leaf|flame/, Strung = 9, Reaches = 0.3, Small = 3.6, Clear = 0.45, Touches = 0.12, Square = 4;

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
    const r = root(own[tri[f * 3]]), p = all.get(r) ?? all.set(r, { faces: [], tris: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] }).get(r);
    p.faces.push(f);
    for (let k = 0; k < 3; k++) {
      const c = tri[f * 3 + k] * 3, w = put(at[c], at[c + 1], at[c + 2]);
      p.tris.push(...w);
      for (let x = 0; x < 3; x++) {
        p.lo[x] = Math.min(p.lo[x], w[x]);
        p.hi[x] = Math.max(p.hi[x], w[x]);
      }
    }
  }
  return [...all.values()];
}

const less = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2], unit = (v) => Math.max(0, Math.min(1, v));

export function offTriangle(p, a, b, c) {
  const ab = less(b, a), ac = less(c, a), ap = less(p, a), aa = dot(ab, ab), cc = dot(ac, ac), m = dot(ab, ac), d = dot(ap, ab), e = dot(ap, ac), all = aa * cc - m * m, v = (cc * d - m * e) / all, w = (aa * e - m * d) / all;
  const to = (u, x) => less(ap, [ab[0] * u + ac[0] * x, ab[1] * u + ac[1] * x, ab[2] * u + ac[2] * x]), long = (q) => Math.hypot(...q);
  if (all > 1e-12 && v >= 0 && w >= 0 && v + w <= 1) return long(to(v, w));
  const u = unit((dot(ap, ac) - dot(ap, ab) - m + aa) / Math.max(aa + cc - 2 * m, 1e-12));
  return Math.min(long(to(unit(d / Math.max(aa, 1e-12)), 0)), long(to(0, unit(e / Math.max(cc, 1e-12)))), long(to(1 - u, u)));
}

function* spotsOn(a, b, c) {
  const steps = Math.min(24, Math.max(1, Math.ceil(Math.max(Math.hypot(...less(b, a)), Math.hypot(...less(c, a)), Math.hypot(...less(c, b))) / 0.15)));
  for (let i = 0; i <= steps; i++) for (let j = 0; i + j <= steps; j++) yield [0, 1, 2].map((k) => a[k] + ((b[k] - a[k]) * i + (c[k] - a[k]) * j) / steps);
}

export function touching(p, q) {
  if (!p.tris || !q.tris) return true;
  const [few, many] = p.tris.length < q.tris.length ? [p.tris, q.tris] : [q.tris, p.tris], at = (l, i) => [[l[i], l[i + 1], l[i + 2]], [l[i + 3], l[i + 4], l[i + 5]], [l[i + 6], l[i + 7], l[i + 8]]];
  const box = (t) => [0, 1, 2].map((k) => [Math.min(t[0][k], t[1][k], t[2][k]) - Reaches / 2, Math.max(t[0][k], t[1][k], t[2][k]) + Reaches / 2]);
  const others = [];
  for (let i = 0; i < many.length; i += 9) others.push([at(many, i), box(at(many, i))]);
  for (let i = 0; i < few.length; i += 9) {
    const t = at(few, i), b = box(t);
    for (const [o, ob] of others) {
      if (!b.every(([lo, hi], k) => lo < ob[k][1] && ob[k][0] < hi)) continue;
      for (const [x, y] of [[t, o], [o, t]]) for (const s of spotsOn(...x)) if (offTriangle(s, ...y) < Reaches) return true;
    }
  }
  return false;
}

export function hanging(pieces, groundAt) {
  const by = new Map(), up = pieces.map((_, i) => i), firm = pieces.map((p) => p.stands || p.lo[1] < groundAt((p.lo[0] + p.hi[0]) / 2, (p.lo[2] + p.hi[2]) / 2) + Clear || Math.hypot(p.hi[0] - p.lo[0], p.hi[2] - p.lo[2]) > (p.strung ? Strung : Small));
  const root = (i) => {
    while (up[i] !== i) i = up[i] = up[up[i]];
    return i;
  };
  const meets = (a, b) => [0, 1, 2].every((k) => a.lo[k] - (a.tris ? Reaches : Touches) < b.hi[k] && b.lo[k] - (a.tris ? Reaches : Touches) < a.hi[k]);
  pieces.forEach((p, i) => {
    for (let x = Math.floor((p.lo[0] - Reaches) / Square); x <= Math.floor((p.hi[0] + Reaches) / Square); x++) for (let z = Math.floor((p.lo[2] - Reaches) / Square); z <= Math.floor((p.hi[2] + Reaches) / Square); z++) {
      const key = `${x},${z}`, there = by.get(key) ?? by.set(key, []).get(key);
      for (const j of there) {
        const a = root(i), b = root(j);
        if (a === b || (firm[a] && firm[b]) || !meets(p, pieces[j]) || !touching(p, pieces[j])) continue;
        up[a] = b;
        firm[b] ||= firm[a];
      }
      there.push(i);
    }
  });
  return pieces.filter((_, i) => !firm[root(i)]);
}

export function hangsOf(town) {
  const { parts, names } = town.facts, leaves = new Set((town.facts.gives ?? []).filter((i) => Leaves.test(town.facts.lookNames[i]))), many = new Map(), out = {};
  for (const [s] of parts) many.set(s, (many.get(s) ?? 0) + 1);
  for (const level of [1, 2]) {
    const all = [], named = {};
    parts.forEach((p, i) => {
      const shape = town.shapes[p[0]], put = (x, y, z) => placed(p, x, y, z);
      const cut = many.get(p[0]) === 1 && i >= names.length && shape.levels[level]?.length ? town.cut(shape, level) : null;
      if (many.get(p[0]) === 1 && i >= names.length) return void (cut && all.push(...piecesOf(cut, put).map((q) => ({ ...q, shape: p[0], strung: Cloth.test(town.facts.lookNames[cut.look[cut.tri[q.faces[0] * 3]]] ?? ''), ...(leaves.has(cut.look[cut.tri[q.faces[0] * 3]]) ? { stands: true } : {}) }))));
      const own = shape.levels[level]?.length ? level : 0, held = shape.levels[own]?.length ? town.cut(shape, own) : null, tris = [];
      for (const c of held?.tri ?? []) tris.push(...put(held.at[c * 3], held.at[c * 3 + 1], held.at[c * 3 + 2]));
      const { lo, hi } = town.boundsOf(shape), whole = { lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9], stands: true, tris };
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
