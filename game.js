// One's own body and two hands in the diving bell's round, on the deck, in the bell and in the water, and the round itself, stepped here or by the friend who keeps it. What a hand holds decides what walking does.
import { AirBarrel$, BellDiver$, BellRound$, BellSea$, MateAbove$, MateBelow$, MateBeside$, Vector3$ } from './rules.js';
import { put, Still, turnX } from './draw.js';
import { times } from './gl.js';
import { Brace, Brake, Bars, Capstan, CordAt, DeckY, Glass, Line, Mast, wallAt } from './shapes.js';

export const Place = { Deck: 0, Bell: 1, Water: 2 }, Hold = { Nothing: 0, Bar: 1, Brake: 2, Brace: 3, Line: 4, Cord: 5, Barrel: 6, Thing: 7, Glass: 8 };
export const Is = { Lying: 0, Carried: 1, InBell: 2, InBarrel: 3, OnDeck: 4, Lost: 5 };
export const vec = (p) => Vector3$.make_Single_Single_Single(Math.fround(p[0]), Math.fround(p[1]), Math.fround(p[2])), list = (v) => [v.x, v.y, v.z];
const Mates = { above: 90, below: 91, beside: 92 }, EyeHigh = 1.62, InBell = 1.36, clamp = (v, a, b) => Math.min(b, Math.max(a, v));
export const unturned = (a) => ((((a + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI;

export class Game {
  constructor({ id = 1, mode = 'below' } = {}) {
    Object.assign(this, { id, mode, r: BellRound$.fresh(), at: mode === 'above' ? [0.4, DeckY, 10.9] : [mode === 'friends' ? ((id * 37) % 5) * 0.8 - 1.4 : 0.1, DeckY, 9.4], look: new Map(), place: Place.Deck, yaw: mode === 'above' ? 3.75 : Math.PI, pitch: -0.12, keys: { x: 0, y: 0, up: false }, hands: [this.empty(), this.empty()], vel: [0, 0, 0], turned: 0, since: 0, dips: 0, woke: 0, wakes: 0, acts: [], n: 0, seen: { words: 0, pulls: 0 }, happened: [], friends: new Map(), keeps: true, sway: [0, 0], bar: 0 });
    this.man = this.r.Man(id);
    this.mates = {};
    if (mode === 'below') this.mates.above = MateAbove$.make(this.r, Mates.above);
    if (mode === 'above') Object.assign(this.mates, { below: MateBelow$.make(this.r, Mates.below), beside: MateBeside$.make(this.r, Mates.beside) });
    if (mode === 'friends') this.mates.beside = MateBeside$.make(this.r, Mates.beside);
  }

  empty() {
    return { down: false, hold: Hold.Nothing, thing: -1, squeeze: 0 };
  }

  get deckMatrix() {
    const n = this.r.now, back = Still(0, -1, -9), roll = turnX(BellSea$.Roll(n) * 0.5);
    return times(Still(0, 1 + BellSea$.Lift(n), 9), times(roll, back));
  }

  get bellAt() {
    return list(this.r.Bell);
  }

  get eye() {
    if (this.has(Hold.Glass)) return [Glass[0] + 0.3, BellSea$.Lift(this.r.now) - 0.7, 5.75];
    if (this.place === Place.Deck) return put(this.deckMatrix, [this.at[0], this.at[1] + EyeHigh + 0.02 * Math.sin(this.steps ?? 0), this.at[2]]);
    if (this.place === Place.Water) return [...this.at];
    const [x, y, z] = this.bellAt, up = this.r.air.WaterUp(this.r.rim);
    return [x + this.sway[0], y + clamp(Math.max(InBell, up + 0.14), InBell, 1.72), z + this.sway[1]];
  }

  get way() {
    const c = Math.cos(this.pitch);
    return [Math.sin(this.yaw) * c, Math.sin(this.pitch), Math.cos(this.yaw) * c];
  }

  cordBelow() {
    const [x, y, z] = this.bellAt, felt = this.r.cord.since < 0.45 ? Math.sin(this.r.cord.since * 14) * 0.12 : 0;
    return [x + 0.13, y + 1.26 + felt, z - 0.4];
  }

  spots() {
    const all = [], M = this.deckMatrix, deck = (p, h) => put(M, [p[0], DeckY + h, p[1]]);
    if (this.place === Place.Deck) {
      const dx = this.at[0] - Capstan[0], dz = this.at[2] - Capstan[1], l = Math.hypot(dx, dz) || 1;
      if (l < 2.9) all.push([Hold.Bar, deck([Capstan[0] + (dx / l) * Math.max(0.5, l - 0.55), Capstan[1] + (dz / l) * Math.max(0.5, l - 0.55)], 0.97), 0.35]);
      all.push([Hold.Brake, deck(Brake, 1.1), 0.3], [Hold.Brace, deck(Brace, 1.05)], [Hold.Line, deck(Line, 1.05)], [Hold.Cord, deck(CordAt, 1.1)], [Hold.Glass, deck(Glass, 0.75)]);
    }
    if (this.place === Place.Bell) all.push([Hold.Cord, this.cordBelow(), 0.15], [Hold.Cord, this.cordBelow().map((v, k) => v + [0, 0.35, 0][k])]);
    if (this.place !== Place.Deck && this.r.barrel.CanCatch(vec(this.place === Place.Bell ? this.handIn() : this.at), this.r.Bell, this.r.now)) all.push([Hold.Barrel, list(this.r.barrel.At(this.r.Bell, this.r.now)), this.place === Place.Bell ? 0.1 : 0.4]);
    if (this.place === Place.Water && this.r.ThingBy(this.id) < 0) this.r.things.forEach((t, i) => t.state <= Is.Carried && all.push([Hold.Thing, list(t.at), 0.5, i]));
    return all;
  }

  handIn() {
    const [x, y, z] = this.bellAt;
    return [x, y - 0.2, z + 0.3];
  }

  target() {
    if (this.has(Hold.Glass)) return null;
    const e = this.eye, w = this.way, best = { score: 0.58 };
    for (const [hold, p, ease = 0, thing = -1] of this.spots()) {
      const d = p.map((v, k) => v - e[k]), far = Math.hypot(...d), off = Math.acos(clamp((d[0] * w[0] + d[1] * w[1] + d[2] * w[2]) / (far || 1), -1, 1)), reach = hold === Hold.Thing ? 1.9 : hold === Hold.Barrel ? 2.6 : 2.6;
      if (far > reach) continue;
      const score = off - ease * 0.6;
      if (score < best.score) Object.assign(best, { score, hold, p, thing });
    }
    return best.hold ? best : null;
  }

  act(k, a = 0) {
    this.acts.push([++this.n, k, a]);
    if (this.acts.length > 5) this.acts.shift();
    if (this.keeps) this.does(this.id, k, a);
  }

  does(id, k, a) {
    const r = this.r;
    if (k === 'pull') r.Pulls(id);
    if (k === 'take') r.Takes(id, a);
    if (k === 'leave') r.Leaves(id);
    if (k === 'catch') r.Catches(id);
    if (k === 'free') r.Frees(id);
  }

  press(which) {
    const h = this.hands[which];
    if (h.down && h.hold !== Hold.Nothing) return;
    h.down = true;
    const t = this.target();
    if (!t) return;
    Object.assign(h, { hold: t.hold, thing: t.thing });
    if (t.hold === Hold.Cord) {
      this.act('pull');
      this.happened.push('cord');
    }
    if (t.hold === Hold.Glass) {
      this.before = [this.yaw, this.pitch];
      const e = this.eye, b = this.bellAt, d = b.map((v, k) => v - e[k]);
      Object.assign(this, { yaw: Math.atan2(d[0], d[2]), pitch: clamp(Math.atan2(d[1], Math.hypot(d[0], d[2])), -1.4, -0.35) });
    }
    if (t.hold === Hold.Thing) this.act('take', t.thing);
    if (t.hold === Hold.Barrel) this.act('catch');
    if (t.hold === Hold.Bar) this.bar = Math.atan2(this.at[2] - Capstan[1], this.at[0] - Capstan[0]);
    this.happened.push('grab');
  }

  let(which) {
    const h = this.hands[which], other = this.hands[1 - which];
    h.down = false;
    if (h.hold === Hold.Thing && other.hold !== Hold.Thing) this.act('leave');
    if (h.hold === Hold.Barrel && other.hold !== Hold.Barrel) this.act('free');
    if (h.hold === Hold.Glass && other.hold !== Hold.Glass) [this.yaw, this.pitch] = this.before;
    h.hold = Hold.Nothing;
  }

  has(hold) {
    return this.hands.some((h) => h.hold === hold);
  }

  looks(dx, dy) {
    this.yaw += dx;
    this.pitch = clamp(this.pitch - dy, -1.5, 1.45);
  }

  step(dt) {
    this.since += dt;
    if (this.man.woke !== this.woke) this.wakesUp();
    this.moves(dt);
    const m = this.man, held = [Hold.Bar, Hold.Brace, Hold.Line].find((h) => this.has(h));
    m.place = this.place;
    m.at = vec(this.place === Place.Bell ? this.handIn() : this.at);
    [m.left, m.right] = this.hands.map((h) => h.hold);
    m.push = held === Hold.Bar ? Math.max(Math.abs(this.keys.y), Math.abs(this.keys.x)) * (this.hands.every((h) => h.hold === Hold.Bar) ? 1 : 0.85) : held ? this.keys.y : 0;
    m.up = this.has(Hold.Barrel) && (this.pitch > 0.12 || this.keys.y !== 0 || this.keys.up || this.hands.every((h) => h.hold === Hold.Barrel));
    if (this.keeps) {
      const r = this.r, people = [this.id, ...this.friends.keys()], above = people.some((id) => r.Man(id).place === Place.Deck);
      if (this.mode === 'friends' && above && this.mates.above) {
        r.Gone(Mates.above);
        this.mates.above = null;
      }
      if (this.mode === 'friends' && !above && !this.mates.above) this.mates.above = MateAbove$.make(r, Mates.above);
      this.mates.above?.Step(r, dt);
      this.mates.below?.Step(r, dt);
      this.mates.beside?.Step(r);
      r.Step(dt);
    } else this.guesses(dt);
    if (this.has(Hold.Barrel) && this.r.barrel.by !== this.id && this.keeps) this.hands.forEach((h) => h.hold === Hold.Barrel && (h.hold = Hold.Nothing));
    this.turned -= (this.r.rope.going * dt) / 0.3;
  }

  guesses(dt) {
    const r = this.r;
    r.now += dt;
    r.rim += r.sinking * dt;
    r.cord.since += dt;
  }

  wakesUp() {
    this.woke = this.man.woke;
    this.wakes = 1;
    this.hands = [this.empty(), this.empty()];
    Object.assign(this, { place: Place.Deck, at: [3.5, DeckY, 8.2], yaw: Math.PI, pitch: 1.2, vel: [0, 0, 0], since: 0 });
    this.happened.push('woke');
  }

  moves(dt) {
    const { x, y } = this.keys, S = Math.sin(this.yaw), C = Math.cos(this.yaw);
    this.wakes = Math.max(0, this.wakes - dt / 4);
    if (this.place === Place.Deck) this.walks(dt, x, y, S, C);
    else if (this.place === Place.Bell) this.rides(dt, x, y, S, C);
    else this.swims(dt, x, y, S, C);
  }

  walks(dt, x, y, S, C) {
    const p = this.at;
    if (this.has(Hold.Bar)) {
      const go = this.r.rope.going * dt / 0.3, a = (this.bar -= go), want = Math.atan2(Math.sin(a), -Math.cos(a));
      p[0] = Capstan[0] + Math.cos(a) * (Bars + 0.05);
      p[2] = Capstan[1] + Math.sin(a) * (Bars + 0.05);
      this.yaw += go + unturned(want - this.yaw) * Math.max(0, 1 - this.since * 0) * dt * 1.6;
      this.steps = (this.steps ?? 0) + Math.abs(go) * 9;
      return;
    }
    if ([Hold.Brake, Hold.Brace, Hold.Line, Hold.Glass].some((h) => this.has(h))) return;
    const pace = 2.3 * (this.wakes > 0.3 ? 0.2 : 1);
    p[0] += (S * y + C * x) * pace * dt;
    p[2] += (C * y - S * x) * pace * dt;
    this.steps = (this.steps ?? 0) + Math.hypot(x, y) * dt * 7;
    for (const [cx, cz, r] of [[...Capstan, 0.85], [...Mast, 0.45], [...Brake, 0.35], [7.4, 9, 1.3], [-7.4, 8.7, 1]]) {
      const dx = p[0] - cx, dz = p[2] - cz, l = Math.hypot(dx, dz);
      if (l < r) [p[0], p[2]] = [cx + (dx / l) * r, cz + (dz / l) * r];
    }
    p[0] = clamp(p[0], -7.6, 7.6);
    const gap = Math.abs(p[0] - 0.05) < 1.15;
    const there = this.r.rim < -0.7 && this.r.side > 4.2;
    p[2] = clamp(p[2], gap && (there || this.keys.up) ? 5.9 : 6.55, 11.4);
    if (p[2] > 6.3 || y * C - 0 >= 0 && p[2] > 6.05) return;
    const r = this.r;
    if (r.rim < -0.85 && r.side > 4.2 && !r.rope.parted) this.enters();
    else if (p[2] < 6.1) {
      const w = put(this.deckMatrix, [p[0], DeckY - 1.2, 5.6]);
      Object.assign(this, { place: Place.Water, at: w, vel: [0, -2.5, -0.6], since: 0 });
      this.happened.push('splash');
    }
  }

  enters() {
    const others = this.r.crew.filter((m) => m.id !== this.id && m.place === Place.Bell).length;
    Object.assign(this, { place: Place.Bell, sway: [others % 2 ? 0.2 : -0.1, others > 1 ? -0.1 : 0.16], since: 0, dips: 0 });
    this.home = [...this.sway];
    this.happened.push('enters');
  }

  rides(dt, x, y, S, C) {
    const lean = [S * y + C * x, C * y - S * x], o = this.sway;
    for (const k of [0, 1]) o[k] += (this.home[k] + lean[k] * 0.16 - o[k]) * Math.min(1, dt * 5);
    if (this.r.rim < -0.7 && y > 0 && C > 0.45 && this.since > 1) {
      Object.assign(this, { place: Place.Deck, at: [0, DeckY, 6.8], since: 0 });
      return;
    }
    this.dips = y > 0 && this.pitch < -0.62 && !this.has(Hold.Barrel) ? this.dips + dt : 0;
    if (this.dips < 0.45 || this.r.rim < 0.5) return;
    const b = this.bellAt;
    Object.assign(this, { place: Place.Water, at: [b[0] + S * 0.3, b[1] - 0.45, b[2] + C * 0.3], vel: [S * 0.8, -0.7, C * 0.8], since: 0, dips: 0 });
    this.pitch = Math.max(this.pitch, -0.35);
    this.happened.push('dips');
  }

  swims(dt, x, y, S, C) {
    const p = this.at, w = this.way, load = this.r.Load(this.id), pace = BellDiver$.Pace(load), lift = BellSea$.Lift(this.r.now), over = p[1] > lift - 0.1, b = this.bellAt, was = p[1], v = this.vel;
    const want = [w[0] * y + C * x * 0.7, w[1] * y + (this.keys.up ? 0.8 : 0) - load * 1.4, w[2] * y - S * x * 0.7].map((q) => q * pace);
    for (const k of [0, 1, 2]) {
      v[k] += (want[k] - v[k]) * Math.min(1, dt * 2.6);
      p[k] += v[k] * dt;
    }
    if (p[1] > lift + 0.16) {
      p[1] = lift + 0.16;
      v[1] = Math.min(0, v[1]);
    }
    this.steps = (this.steps ?? 0) + Math.hypot(...v) * dt * 4;
    const d = Math.max(0, -p[1]), wall = Math.max(wallAt(p[0], d), wallAt(p[0], d + 0.3)) + 0.4;
    if (d > 1.3 && p[2] < wall) p[2] += (wall - p[2]) * Math.min(1, dt * 12);
    p[0] = clamp(p[0], -17, 17);
    p[2] = clamp(p[2], d < 1.4 ? 1.2 : -4, 30);
    p[1] = Math.max(p[1], -34.4);
    if (d < 2.2 && p[2] > 5.9) {
      p[2] = 5.9;
      if (over && y > 0 && C > 0.3) {
        Object.assign(this, { place: Place.Deck, at: [clamp(p[0], -4.5, 4.5), DeckY, 6.9], since: 0 });
        this.hands.forEach((_, k) => this.let(k));
        this.happened.push('boards');
        return;
      }
    }
    const dx = p[0] - b[0], dz = p[2] - b[2], l = Math.hypot(dx, dz), rim = b[1];
    if (p[1] < rim + 1.95 && l < 1.05 && p[1] > rim - 0.18) {
      if (l < 0.78 && was <= rim + 0.05 && this.since > 1.4) {
        const with_ = this.has(Hold.Thing);
        this.enters();
        this.man.place = Place.Bell;
        if (with_) this.hands.forEach((h, k) => h.hold === Hold.Thing && this.let(k));
      } else if (l >= 0.78 || was > rim + 0.05) {
        p[0] = b[0] + (dx / (l || 1)) * 1.05;
        p[2] = b[2] + (dz / (l || 1)) * 1.05;
      }
    }
  }
}

export const Barrels = AirBarrel$;
