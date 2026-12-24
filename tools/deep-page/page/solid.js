// The city under the sea as a body meets it: the game's own solid (DeepSolid.cs, by rules.js), given what was sent to the page, and its answers as the page has its places, [x, y, z]. A bell that is still on its way down is told anew each time (hangs).
import { DeepAir$, DeepSolid$, DeepSolid_House$, Vector3$ } from './rules.js';

export const placed = (p) => Vector3$.make_Single_Single_Single(Math.fround(p[0]), Math.fround(p[1]), Math.fround(p[2]));
export const told = (v) => [v.x, v.y, v.z];

const air = (b, high, wide) => Object.assign(DeepAir$.fresh(), { at: placed(b.at), high: Math.fround(high), wide: Math.fround(wide), sits: Math.fround(b.sits ?? 0.62) });

export class Solid {
  constructor(deep) {
    const f = deep.facts, s = f.solid, a = f.air;
    this.homes = f.homes.map((h) => ({ ...h, c: Math.cos((h.yaw * Math.PI) / 180), s: Math.sin((h.yaw * Math.PI) / 180) }));
    this.lines = f.lines.map((l) => ({ ...l, at: deep.floats(`line-${l.name}`) }));
    Object.assign(this, { lo: s.lo, bells: f.bells, diving: null });
    const homes = f.homes.map((h, i) => {
      const o = Object.assign(DeepSolid_House$.fresh(), { at: placed(h.at), lo: placed(h.lo), low: placed(h.low), high: placed(h.high), yaw: Math.fround(h.yaw), nx: h.n[0], ny: h.n[1], nz: h.n[2], d: new Int8Array(deep.part(`solid-${i}`).buffer) });
      o.Settled();
      return o;
    });
    this.rules = Object.assign(DeepSolid$.fresh(), {
      lo: placed(s.lo), nx: s.n[0], ny: s.n[1], nz: s.n[2], cell: Math.fround(s.cell), fine: Math.fround(s.fine), rock: new Int8Array(deep.part('solid').buffer), homes, edge: f.edge.map(Math.fround),
      airLo: placed(a.lo), ax: a.n[0], ay: a.n[1], az: a.n[2], airCell: Math.fround(a.cell), far: deep.part('toair'), pace: Math.fround(f.current.pace), wide: Math.fround(f.current.wide),
      lines: this.lines.map((l) => Array.from({ length: l.at.length / 3 }, (_, i) => placed(l.at.subarray(i * 3, i * 3 + 3)))), bells: [], hanging: false,
    });
    this.fixed = f.bells.map((b) => air(b, b.high, b.wide));
    this.hangs();
  }

  hangs() {
    const r = this.rules, d = this.diving;
    r.hanging = Boolean(d);
    if (d) r.hangs = placed(d.at);
    r.bells = d ? [air(d.skin, 2.5, 1.32), ...this.fixed] : this.fixed;
  }

  quiet() {
    const q = Object.create(this);
    q.rules = Object.assign(DeepSolid$.fresh(), this.rules, { lines: [], bells: [] });
    q.hangs = () => {};
    return q;
  }

  off(p) {
    if (this.rules.hanging || this.diving) this.hangs();
    return this.rules.Off(placed(p));
  }

  runs(p) {
    const r = this.rules.Runs(placed(p));
    return { flow: told(r.flow), off: r.off, line: r.line };
  }

  clear(a, b, room = 0.25) {
    return this.rules.Clear(placed(a), placed(b), room);
  }

  bell(p) {
    this.hangs();
    const to = { v: null };
    if (!this.rules.AirAt(placed(p), to)) return undefined;
    const i = this.rules.bells.indexOf(to.v) - (this.diving ? 1 : 0);
    return i < 0 ? this.diving.skin : this.bells[i];
  }

  within(p) {
    return this.homes.find((h) => {
      const x = p[0] - h.at[0], y = p[1] - h.at[1], z = p[2] - h.at[2], l = [x * h.c - z * h.s, y, x * h.s + z * h.c];
      return h.kind !== 'Stall' && h.kind !== 'Bell' && h.rooms.some((r) => Math.hypot(...r.map((v, i) => v - p[i])) < 1.9) && l.every((v, i) => v > h.low[i] && v < h.high[i]);
    });
  }
}
