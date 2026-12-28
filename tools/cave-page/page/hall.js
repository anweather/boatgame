// The test ground read back: its corners, triangles and what the place says of itself, and the game's rules set up in it: the skin a body meets, the grips, the ropes. The page and the tests both take it from here.
import { CaveBody$, CaveBodyNumbers$, CaveFelt$, CaveGrip$, CaveHands$, CaveRope$, CaveSkin$, CaveTorch$, Vector3$ } from './rules.js';

export const V = (a) => Vector3$.make_Single_Single_Single?.(Math.fround(a[0]), Math.fround(a[1]), Math.fround(a[2])) ?? Vector3$.make(...a.map(Math.fround));
export const A = (v) => [v.x, v.y, v.z];

export async function unpacked(told, parts) {
  const text = parts.map((p) => atob(p)), long = text.reduce((n, t) => n + t.length, 0), packed = new Uint8Array(long);
  let o = 0;
  for (const t of text) for (let i = 0; i < t.length; i++) packed[o++] = t.charCodeAt(i);
  const all = await new Response(new Blob([packed]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer(), n = told.many;
  const tri = new Uint32Array(all, 0, told.tris * 3), raw = new Uint16Array(all, told.tris * 12, n * 3), at = new Float32Array(n * 3);
  for (let i = 0; i < n * 3; i++) at[i] = told.from[i % 3] + raw[i] * told.unit;
  return { n, tri, at, normal: new Int8Array(all, told.tris * 12 + n * 6, n * 3), shade: new Uint8Array(all, told.tris * 12 + n * 9, n * 3), place: told.place };
}

export function soup(hall) {
  const all = new Float32Array(hall.tri.length * 3);
  for (let i = 0; i < hall.tri.length; i++) for (let k = 0; k < 3; k++) all[i * 3 + k] = hall.at[hall.tri[i] * 3 + k];
  return all;
}

const Kinds = ['Ledge', 'Rung', 'Root', 'Palm'];
export const gripOf = (g) => CaveGrip$.make(Kinds.indexOf(g[0]), V(g.slice(1, 4)), V(g.slice(4, 7)), V(g.slice(7, 10)));

export class Place {
  constructor(hall, soupOf = soup(hall)) {
    this.told = hall.place;
    this.skin = CaveSkin$.make(soupOf);
    this.grips = this.told.grips.map(gripOf);
    this.ropes = this.told.ropes.map((r) => {
      const rope = CaveRope$.make(V(r.tied), V(r.over), r.bends, Math.fround(r.length), r.knotted);
      if (r.most) rope.most = Math.fround(r.most);
      if (r.holder !== undefined) rope.holder = 100 + r.holder;
      return rope;
    });
  }

  one(who = 0, numbers = CaveBodyNumbers$.fresh(), at = this.told.start.at) {
    const body = CaveBody$.make(this.skin, numbers), hands = CaveHands$.make(body, numbers, who);
    hands.grips = this.grips;
    hands.ropes = this.ropes;
    body.Set(V([at[0], at[1] + 0.3, at[2]]));
    return { body, hands, numbers, felt: CaveFelt$.fresh(), torch: CaveTorch$.fresh() };
  }

  waterAt([x, , z]) {
    for (const w of this.told.water) if (x > w.lo[0] && x < w.hi[0] && z > w.lo[1] && z < w.hi[1]) return w.level;
    return -1e6;
  }

  airAt(p) {
    const all = [0, 0, 0];
    for (const a of this.told.air) {
      const far = Math.hypot(...a.at.map((v, i) => v - p[i])), share = Math.max(0, 1 - far / a.r);
      a.way.forEach((v, i) => (all[i] += v * share));
    }
    return all;
  }

  steps(one, dt, { left = false, right = false, look, wish = [0, 0, 0], runs = false, leaps = false }) {
    const t = Math.fround(dt), w = V(wish);
    one.body.water = Math.fround(this.waterAt(A(one.body.at)));
    one.hands.Step(t, left, right, V(look), w);
    if (!one.hands.climbs) one.body.Step(t, w, runs, leaps);
  }
}
