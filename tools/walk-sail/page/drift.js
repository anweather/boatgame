// What the sea brings on the way, for whoever has no oar in their hands: coconuts and bits of driftwood that lie ahead of her, are hauled in by the rope as a friend is, held, thrown where one looks, caught by a friend one throws them to, and hauled in again. Whoever sails her lays them on her way; each thing is told as a row of whole numbers with a count of its changes, and the highest count is believed, so that everybody has them alike. No drawing here but which limbs a thing is made of.
export const Afloat = 0, Roped = 1, Held = 2, Lies = 3, Flies = 4, Many = 6, Long = 7;
export const Gone = -9e7;
export const nameOf = (k) => (k % 3 === 1 ? 'driftwood' : 'coconut');
export const Laid = [610, 545, 480, 420, 365, 315], Ahead = 34, Reach = 13, RopeFor = 1.5, FlyFor = 0.9, Speed = 11, Falls = 9.8, Behind = 260;
const Shell = [0.2, 0.13, 0.07], Husk = [0.13, 0.2, 0.05], Wood = [0.47, 0.43, 0.36], Rows = 2 ** 31;
const flatFar = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), whole = (v) => Number.isInteger(v) && Math.abs(v) <= Rows, soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v));

export const sound = (row) => Array.isArray(row) && row.length % Long === 0 && row.length <= Many * Long && row.every(whole) && Array.from({ length: row.length / Long }, (_, i) => row.slice(i * Long, i * Long + Long)).every(([k, n, is]) => k >= 0 && k < Many && n > 0 && n < 1e6 && is >= Afloat && is <= Flies);

export function landing(from, way, level) {
  const up = way[1] * Speed, t = (up + Math.sqrt(up * up + 2 * Falls * Math.max(0.1, from[1] - level))) / Falls;
  return { at: [from[0] + way[0] * Speed * t, from[2] + way[2] * Speed * t], for: t };
}

export class Drift {
  constructor() {
    Object.assign(this, { all: new Map(), mine: new Set() });
  }

  sets(k, is, ...four) {
    const n = (this.all.get(k)?.n ?? 0) + 1;
    this.all.set(k, { k, n, is, v: [0, 1, 2, 3].map((i) => Math.round(four[i] ?? 0)), since: 0 });
    this.mine.add(k);
    this.fresh = true;
  }

  hears(row) {
    for (let i = 0; i < row.length; i += Long) {
      const [k, n, is, ...v] = row.slice(i, i + Long), o = this.all.get(k);
      if (o && o.n >= n) continue;
      this.all.set(k, { k, n, is, v, since: 0 });
      this.mine.delete(k);
    }
  }

  tells(all) {
    const out = [...this.all.values()].filter((o) => all || this.mine.has(o.k)).flatMap(({ k, n, is, v }) => [k, n, is, ...v]);
    return out.length ? out : null;
  }

  lays(far, at, going, sea) {
    const speed = Math.hypot(...going);
    if (speed < 0.7) return;
    Laid.forEach((from, k) => {
      const o = this.all.get(k);
      if ((o && !(o.is === Afloat && flatFar(o.v.map((v) => v / 100), at) > Behind)) || far > from || far < from - 40) return;
      const side = (k % 2 ? -1 : 1) * (4.2 + (k * 1.7) % 3), [a, b] = going.map((v) => v / speed), spot = [at[0] + a * Ahead - b * side, at[1] + b * Ahead + a * side];
      if (sea(...spot)) this.sets(k, Afloat, spot[0] * 100, spot[1] * 100);
    });
  }

  of(me) {
    return [...this.all.values()].find((o) => (o.is === Held || o.is === Roped) && o.v[0] === me) ?? null;
  }

  near(at) {
    return [...this.all.values()].filter((o) => o.is === Afloat).map((o) => ({ o, far: flatFar(o.v.map((v) => v / 100), at) })).filter((o) => o.far < Reach).sort((a, b) => a.far - b.far)[0]?.o ?? null;
  }

  ropes(o, me) {
    this.sets(o.k, Roped, me, o.v[0], o.v[1]);
  }

  lets(me, x, z) {
    const o = this.of(me);
    if (o?.is === Held) this.sets(o.k, Lies, x * 100, z * 100);
    else if (o) this.sets(o.k, Afloat, o.v[1], o.v[2]);
  }

  gives(me) {
    const o = this.of(me);
    if (o) this.sets(o.k, Afloat, Gone, Gone);
    return o;
  }

  throws(me, x, z, friend = 0) {
    const o = this.of(me);
    if (o?.is === Held) this.sets(o.k, Flies, me, x * 100, z * 100, friend);
  }

  step(dt, me, there) {
    for (const o of this.all.values()) {
      o.since += dt;
      if (o.is === Roped && o.v[0] === me && o.since > RopeFor) this.sets(o.k, Held, me);
      if (o.is === Flies && o.since > FlyFor) {
        if (o.v[3] === me) this.sets(o.k, Held, me);
        else if (o.v[0] === me && (!o.v[3] || o.since > FlyFor + 1.5)) {
          this.sets(o.k, Afloat, o.v[1], o.v[2]);
          this.splashed = true;
        }
      }
      if ((o.is === Held || o.is === Roped) && o.v[0] !== me && !there(o.v[0]) && o.since > 5) this.sets(o.k, Lies, 40 - o.k * 18, 60);
    }
  }

  whereIs(o, { hand, sea, deck }) {
    const at = (x, z) => sea(o.k, x / 100, z / 100);
    if (o.is === Afloat) return at(o.v[0], o.v[1]);
    if (o.is === Lies) return deck(o.v[0] / 100, o.v[1] / 100);
    if (o.is === Held) return (o.was = hand(o.v[0]));
    const [from, to, u] = o.is === Roped ? [at(o.v[1], o.v[2]), hand(o.v[0]), soft(o.since / RopeFor)] : [(o.from ??= hand(o.v[0])), o.v[3] ? hand(o.v[3]) : at(o.v[1], o.v[2]), Math.min(1, o.since / FlyFor)];
    return from && to ? from.map((v, i) => v + (to[i] - v) * u + (i === 1 ? (o.is === Flies ? 1.6 : 0.5) * 4 * u * (1 - u) : 0)) : null;
  }

  static limbs(k, at, clock) {
    const turn = k * 1.3 + 0.15 * Math.sin(clock * 0.9 + k), [s, c] = [Math.sin(turn), Math.cos(turn)], put = (half, wide, tint) => [at.map((v, i) => v - [s, 0.12, c][i] * half), at.map((v, i) => v + [s, 0.12, c][i] * half), wide, tint];
    if (k % 3 === 1) {
      const [[one, two]] = [put(0.24, 0, Wood)], bend = at.map((v, i) => v + [c * 0.035, 0.03, -s * 0.035][i]), past = (from) => from.map((v, i) => v + (bend[i] - v) * 0.94), twig = at.map((v, i) => v + [c * 0.11 + s * 0.05, 0.08, c * 0.05 - s * 0.11][i]);
      return [[one, past(one), 0.036, Wood], [two, past(two), 0.031, Wood], [twig, bend, 0.014, Wood]];
    }
    const tint = k % 3 ? Husk : Shell;
    return [[...put(0.115, 0.098, tint), 0.45, true]];
  }
}
