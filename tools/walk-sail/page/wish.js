// Where one would like to go, told by nobody and asked of nobody: the place out at sea one last looked at for a while, or pointed to. Whoever then takes the oar at home is pushed off that way and has the wind for it, and the oar keeps her on it until a hand moves the oar itself; left pointing nearly at a place, it settles on its landing. Pure sums but for what `Ways` (ports.js) hands in.
export const Near = 0.2, Points = 0.3, Fades = 30, Least = 0.5, Kept = 120, Beyond = 1.5, There = 9, Drifts = 0.8, MostUp = 0.35, Settles = 0.2;

const around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

export class Wish {
  constructor() {
    Object.assign(this, { looked: new Map(), pointed: null, goes: null });
  }

  looks(dt, yaw, places) {
    const fades = Math.exp(-dt / Fades);
    for (const [key, much] of this.looked) this.looked.set(key, much * fades);
    for (const { key, way } of places) {
      const off = Math.abs(around(way - yaw));
      if (off < Near) this.looked.set(key, (this.looked.get(key) ?? 0) + dt * (1 - off / Near) * 2);
    }
    if (this.pointed && (this.pointed.for += dt) > Kept) this.pointed = null;
  }

  points(yaw, places) {
    const [near] = places.map(({ key, way }) => ({ key, off: Math.abs(around(way - yaw)) })).sort((a, b) => a.off - b.off);
    if (!near || near.off > Points) return null;
    this.pointed = { key: near.key, for: 0 };
    return near.key;
  }

  near(yaw, places) {
    return places.map(({ key, way }) => ({ key, off: Math.abs(around(way - yaw)) })).filter((p) => p.off < Settles).sort((a, b) => a.off - b.off)[0]?.key ?? null;
  }

  get key() {
    if (this.pointed) return this.pointed.key;
    const [first, second] = [...this.looked].sort((a, b) => b[1] - a[1]);
    return first && first[1] > Least && first[1] > (second?.[1] ?? 0) * Beyond ? first[0] : null;
  }

  sets(key) {
    this.goes = key;
    this.looked.clear();
    this.pointed = null;
  }

  heads(at, to, mine, ownHand, goes = [0, 0]) {
    if (!this.goes) return null;
    const [x, z] = [to[0] - at[0], to[1] - at[1]];
    if (!mine || ownHand || Math.hypot(x, z) < There) return (this.goes = null);
    const way = Math.atan2(x, z);
    return Math.hypot(...goes) < Drifts ? way : way + Math.max(-MostUp, Math.min(MostUp, around(way - Math.atan2(...goes))));
  }
}
