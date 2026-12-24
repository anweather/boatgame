// One's own raft, body and lamp in the round, and what one sees of the other's: the lid, the winks and how far they are seen are the game's own C# (rules.js); rowing and the place reached are the page's stand-ins. Alone, the other raft gives back every wink as it got it and comes toward a lamp that burns on.
import { Air$, Color$, LampLid$, LampSeen$, Vector3$, WinkAnswer$, WinkLine$ } from './rules.js';
import { Eye, Hung, Hut, LampHigh, Near, Places, Reached, Rows, Starts, StoodHigh, Turns, WorldRadius, far, hidden, swell } from './world.js';

const vec = (v) => Vector3$.make_Single_Single_Single(...v), clamp = (v, a, b) => Math.max(a, Math.min(b, v));
export const Kept = 12;

class Other {
  constructor(k) {
    Object.assign(this, { at: [...Starts[k].at], yaw: Starts[k].yaw, line: WinkLine$.make(true), rows: false, here: false, seen: false, reaches: 0, told: 0 });
  }
}

export class Game {
  constructor({ side = 0, alone = true, air = null, answers = true } = {}) {
    Object.assign(this, { side, alone, answers, now: 0, at: [...Starts[side].at], yaw: Starts[side].yaw, look: Starts[side].yaw, pitch: -0.03, keys: { x: 0, y: 0 }, hand: false, lid: LampLid$.Begin(true), turns: [], wasUp: true, rowing: 0, dark: 0, dawn: 0, met: null, saw: [], aside: 0.3 });
    this.other = new Other(1 - side);
    this.other.here = alone;
    this.hut = { state: WinkAnswer$.Begin, sees: false, up: false, seen: false, reaches: 0 };
    this.air = air ?? Air$.Of(0.0011, 0, 0, 0.3, 0, 0, 0, 0, Color$.make_Single_Single_Single(0, 0, 0));
    this.needs = LampSeen$.Needs(0, 0, true);
    this.echo = { waits: [], quiet: 0, plays: null, lit: 0, own: LampLid$.Begin(true) };
  }

  sits(side) {
    Object.assign(this, { side, at: [...Starts[side].at], yaw: Starts[side].yaw, look: Starts[side].yaw });
    if (!this.other.to) this.other.at = [...Starts[1 - side].at];
  }

  get bob() {
    return swell(this.at[0], this.at[1], this.now);
  }

  get eye() {
    return [this.at[0], Eye + this.bob, this.at[1]];
  }

  get way() {
    const c = Math.cos(this.pitch);
    return [Math.sin(this.look) * c, Math.sin(this.pitch), Math.cos(this.look) * c];
  }

  get lampAt() {
    const e = this.eye, k = this.rowing, s = Math.sin(this.look), c = Math.cos(this.look), sy = Math.sin(this.yaw), cy = Math.cos(this.yaw);
    const held = [e[0] - this.aside * c + 0.55 * s, e[1] - 0.33, e[2] + this.aside * s + 0.55 * c], stood = [this.at[0] + Hung[0] * cy + Hung[1] * sy, StoodHigh + this.bob, this.at[1] - Hung[0] * sy + Hung[1] * cy];
    return held.map((v, i) => v + (stood[i] - v) * k);
  }

  looks(x, y) {
    this.look += x;
    this.pitch = clamp(this.pitch - y, -1.35, 1.2);
  }

  sees(it, lamp, up, eye = this.eye, own = this.lid.Shows) {
    const d = Math.hypot(lamp[0] - eye[0], lamp[1] - eye[1], lamp[2] - eye[2]);
    it.reaches = LampSeen$.Reaches(2, d, this.air);
    it.needs = LampSeen$.Needs(this.dawn * 0.8, 0, own);
    it.seen = up && LampSeen$.Sees(it.seen, it.reaches, it.needs) && LampSeen$.Clear(eye[1], lamp[1], d, WorldRadius, 0.35) && !hidden([eye[0], eye[2]], [lamp[0], lamp[2]]);
    return it.seen;
  }

  step(dt) {
    this.now += dt;
    const rows = this.keys.x !== 0 || this.keys.y !== 0, was = this.at;
    this.rowing = clamp(this.rowing + (rows ? 4 : -3) * dt, 0, 1);
    if (rows) {
      const turn = this.keys.x * Turns * dt;
      this.yaw += turn;
      this.look += turn;
      const go = this.keys.y * (this.keys.y > 0 ? Rows : 2) * dt, to = [was[0] + Math.sin(this.yaw) * go, was[1] + Math.cos(this.yaw) * go];
      if (!Places.some((p) => far(to, p.at) < p.round + 4 && far(to, p.at) < far(was, p.at))) this.at = to;
    }
    const hand = this.hand && this.rowing < 0.2;
    this.lid = LampLid$.Step(this.lid, hand, LampLid$.LooksAt(vec(this.eye), vec(this.way), vec(this.lampAt)), dt);
    if (this.lid.up !== this.wasUp) {
      this.wasUp = this.lid.up;
      this.turns = [...this.turns, [Math.round(this.now * 1000) / 1000, this.lid.up ? 1 : 0]].slice(-Kept);
    }
    this.dark = clamp(this.dark + (this.lid.Shows ? -dt / 0.4 : dt / 3), 0, 1);
    if (this.alone) this.mate(dt);
    const o = this.other, before = o.seen, up = o.line.Shown(this.now);
    if (o.here) this.sees(o, this.lampOf(o), up);
    else o.seen = false;
    if (o.seen !== before) this.saw.push([this.now, o.seen]);
    if (this.answers) this.answered(dt);
    this.ends(dt);
  }

  lampOf(o) {
    const h = swell(o.at[0], o.at[1], this.now), s = Math.sin(o.yaw), c = Math.cos(o.yaw);
    return o.rows ? [o.at[0] + Hung[0] * c + Hung[1] * s, StoodHigh + h, o.at[1] - Hung[0] * s + Hung[1] * c] : [o.at[0] + 0.45 * s, LampHigh + h, o.at[1] + 0.45 * c];
  }

  answered(dt) {
    const h = this.hut, at = [Hut.at[0], Hut.high, Hut.at[1]], mine = this.lampAt, d = Math.hypot(at[0] - mine[0], at[2] - mine[2]);
    h.sees = this.lid.Shows && LampSeen$.Sees(h.sees, LampSeen$.Reaches(2, d, this.air), LampSeen$.Needs(0, 0, false)) && !hidden(this.at, Hut.at);
    h.state = WinkAnswer$.Step(h.state, h.sees, dt);
    h.up = WinkAnswer$.LidUp(h.state);
    const was = h.seen;
    this.sees(h, at, h.up);
    if (h.seen !== was) this.saw.push([this.now, h.seen, 'hut']);
  }

  mate(dt) {
    const o = this.other, e = this.echo, eye = [o.at[0], Eye, o.at[1]], view = { seen: e.sees ?? true };
    const lit = this.lid.Shows && this.sees(view, this.lampAt, true, eye, true), changed = lit !== (e.sees ?? true);
    e.sees = lit;
    e.quiet = changed ? 0 : e.quiet + dt;
    e.lit = lit ? e.lit + dt : 0;
    if (changed && !e.plays) e.waits.push([this.now, lit]);
    if (!e.plays && e.waits.length > 1 && e.quiet > 2.2) {
      const from = e.waits[0][0], rest = !e.waits[0][1];
      e.plays = { at: this.now + 0.5, turns: e.waits.map(([t, up]) => [t - from, rest ? up : !up]) };
      e.waits = [];
    }
    if (e.quiet > 2.2) e.waits = [];
    if (e.plays) {
      const [next] = e.plays.turns;
      if (next && this.now >= e.plays.at + next[0]) {
        o.line.Hear(this.now, !next[1], this.now);
        e.plays.turns.shift();
      }
      if (!next) {
        if (!o.line.Open && o.line.Quieted(this.now)) o.line.Hear(this.now, true, this.now);
        if (o.line.Open) e.plays = null;
      }
    }
    o.rows = e.lit > 9 && far(o.at, this.at) > 14 && !e.plays;
    if (!o.rows) return;
    const want = Math.atan2(this.at[0] - o.at[0], this.at[1] - o.at[1]), off = Math.atan2(Math.sin(want - o.yaw), Math.cos(want - o.yaw));
    o.yaw += clamp(off, -Turns * dt, Turns * dt);
    const to = [o.at[0] + Math.sin(o.yaw) * Rows * dt, o.at[1] + Math.cos(o.yaw) * Rows * dt], stop = Places.find((p) => far(to, p.at) < p.round + 6);
    o.at = stop ? this.round(o.at, stop, dt) : to;
  }

  round(at, p, dt) {
    const a = Math.atan2(at[0] - p.at[0], at[1] - p.at[1]), b = Math.atan2(this.at[0] - p.at[0], this.at[1] - p.at[1]), way = Math.sin(b - a) >= 0 ? 1 : -1, r = p.round + 8, n = a + (way * Rows * dt) / r;
    return [p.at[0] + Math.sin(n) * r, p.at[1] + Math.cos(n) * r];
  }

  placeOf(at) {
    return Places.find((p) => far(at, p.at) < p.round + Reached);
  }

  ends(dt) {
    const o = this.other;
    if (!this.met && o.here) {
      const p = this.placeOf(this.at);
      if (p && p === this.placeOf(o.at) && far(this.at, o.at) < Near) this.met = { place: p, at: this.now };
    }
    if (this.met) this.dawn = clamp(this.dawn + dt / 16, 0, 1);
  }
}
