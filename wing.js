// A wing of sailcloth flown from the Lip of the city above the clouds (brief 334): the page's part of it. The flying is the game's own rule (ClothWing.cs and WingAir.cs, out of rules.js); here are the hands (keys or a thumb to a bar and a lean), the eyes, which go with the wing and within the cloud believe what is not so, where the ground and the water are, the raft that waits, the friend's oar, the second wing, and what is said of it to friends.
import { ClothWing$, Vector2$, Vector3$, WingAir$ } from './rules.js';
import { Figure } from './people.js';
import { Who, turnTo } from './friends.js';
import { Below, Sea, Base } from './below.js';
import { Cloth } from './cloth-wing.js';
import { WingHeard } from './wing-heard.js';
import { Great } from './wing-sky.js';

export const Lip = { x: 30.4, y: 20.06, z: 111.2, ends: 22.5, heading: -Math.PI / 2, half: 1.5 }, Raft = [-2330, 395], Stage = { Afoot: 0, Aloft: 1, Skims: 2, Down: 3 }, End = { None: 0, Stood: 1, RanTheWaves: 2, Plunged: 3, InTheTrees: 4 };
const Wind = [0.9, 1.3], Breath = [3.4, 0], Step = 1 / 60, clamp = (v, a, b) => (v < a ? a : v > b ? b : v), ease = (dt, k) => 1 - Math.exp(-dt * k), soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v));
const V3 = (x, y, z) => Vector3$.make_Single_Single_Single(x, y, z), V2 = (x, y) => Vector2$.make(x, y);
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];

export function frameOf({ heading, bank, nose }) {
  const s = Math.sin(heading), c = Math.cos(heading), f = [s * Math.cos(nose), Math.sin(nose), c * Math.cos(nose)], r0 = [c, 0, -s], u0 = cross(f, r0), k = Math.cos(bank), n = Math.sin(bank);
  return { f, r: r0.map((v, i) => v * k - u0[i] * n), u: u0.map((v, i) => v * k + r0[i] * n) };
}

export const noseOf = (w) => w.climb + ((w.steep - 7) * Math.PI) / 180;

export class Air {
  constructor(peak, below) {
    const rule = (this.rule = WingAir$.fresh());
    Object.assign(this, { peak, below, clock: 0 });
    Object.assign(rule, { ground: (x, z) => this.ground(x, z), top: (x, z) => this.top(x, z), thick: (x, z) => clamp((this.top(x, z) + 860) / 420, 0, 1), sea: Sea, floor: Base, seed: 1 });
    rule.wind = V2(...Wind);
    rule.breath = V2(...Breath);
    rule.wall = V2(Lip.x, Lip.z);
  }

  top(x, z) {
    if (this.peak.heaven?.shows) return this.peak.heaven.top(this.eyeAt);
    return this.peak.clouds.high(x, z, this.clock, this.peak.swells ?? 1);
  }

  ground(x, z) {
    return x > 44 && x < 330 && z > 98 && z < 300 ? 330 : Sea + this.below.high(x, z);
  }

  at(p) {
    this.eyeAt = p.y;
    return this.rule.At(p);
  }
}

export function steers(w, to, air, dt, mind) {
  const p = w.at, within = air.rule.Within(p) > 0.3, over = p.y - Math.max(Sea, air.ground(p.x, p.z));
  mind.t = (mind.t ?? 0) - dt;
  if (mind.t <= 0) {
    mind.t = 0.4;
    if (within) mind.lean = Math.abs(w.DropsRun) < 0.008 ? 0 : -Math.sign(w.DropsRun) * 0.4;
    else {
      const dx = to[0] - p.x, dz = to[1] - p.z, far = Math.hypot(dx, dz), high = p.y - Sea, spare = high * 4 - far, off = turnTo(w.heading, spare > 500 && far < 500 ? Math.atan2(dx, dz) + 1.35 : Math.atan2(dx, dz)), want = clamp(off * 0.8, -0.5, 0.5);
      mind.lean = clamp((want - w.bank) * 2.2, -1, 1);
      mind.pull = clamp(spare / 3200, 0.05, 0.5);
    }
  }
  if (over < 3.6) return [mind.push = Math.max(-0.32, (mind.push ?? 0) - dt * 0.6), clamp(-w.bank * 3, -1, 1)];
  return [mind.pull ?? 0, mind.lean];
}

export class Wing {
  constructor({ state, drawn, body, hints, said, place }) {
    Object.assign(this, { state, drawn, hints, said, place, body, bar: 0, lean: 0, hands: 2, point: 0, over: 0, swum: null, clock: 0, wet: 0, runs: [0, 0], rolled: 0, spent: 0 });
    const { gl, peak } = drawn;
    this.below = new Below(gl, place, drawn.small);
    this.cloth = new Cloth(gl);
    this.air = new Air(peak, this.below);
    this.heard = new WingHeard();
    this.was = { said: peak.said, drift: peak.clouds.drift };
    peak.flying(this.below);
    this.great = peak.heaven = !place.heaven && (drawn.small || !place.great) ? null : new Great(gl, place.heaven, place.over);
    this.begins();
  }

  begins() {
    this.w = ClothWing$.make(V3(Lip.x, Lip.y + 1.5, Lip.z), Lip.heading);
    Object.assign(this, { bar: 0, lean: 0, swum: null, wet: 0, spent: 0, over: 0, second: null, mind: { over: 0 }, dark: 0, raft: { at: [Raft[0], Raft[1]], yaw: 0.5, comes: 0 }, ended: 0, told: new Set(), track: [] });
    Object.assign(this.state, { yaw: Lip.heading, pitch: -0.03, sat: null, climb: null, falls: null });
    this.second = this.goesFirst();
    this.says('begins', this.state.touch ? 'Left thumb forward: run, off the end.' : 'W: run, off the end.', 7);
    this.follows();
  }

  says(once, line, seconds) {
    if (this.told.has(once)) return;
    this.told.add(once);
    this.hints(line, seconds);
  }

  get aloft() {
    return this.w.stage !== Stage.Afoot;
  }

  reads(dt) {
    const { keys, stick } = this.state, has = (...k) => k.some((c) => keys.has(c));
    let x = (has('KeyD', 'ArrowRight') ? 1 : 0) - (has('KeyA', 'ArrowLeft') ? 1 : 0), y = (has('KeyW', 'ArrowUp') ? 1 : 0) - (has('KeyS', 'ArrowDown') ? 1 : 0);
    if (stick) {
      const dx = stick.x - stick.x0, dy = stick.y - stick.y0, dead = (v) => (Math.abs(v) < 8 ? 0 : clamp((v - Math.sign(v) * 8) / 60, -1, 1));
      [x, y] = [dead(dx), dead(-dy)];
      this.bar += (y - this.bar) * ease(dt, 6);
    } else {
      const to = y, rate = to < this.bar ? (this.bar > 0.02 ? 2.2 : y ? 0.5 : 1.8) : this.bar < -0.02 ? 1.8 : y ? 0.8 : 1.6;
      this.bar += clamp(to - this.bar, -rate * dt, rate * dt);
    }
    this.lean += (x - this.lean) * ease(dt, 4.5);
    if (this.flownBy && this.w.stage === Stage.Aloft) [this.bar, this.lean] = this.flownBy(this.w, dt);
    this.point = clamp(this.point + (has('KeyF') || this.state.points > 0 ? dt : -dt) * 4, 0, 1);
    this.state.points = Math.max(0, (this.state.points ?? 0) - dt);
    this.hands = this.point > 0.5 ? 1 : 2;
    return [x, y];
  }

  moves(dt, jumped) {
    if (this.stilled) return this.follows();
    this.clock += dt;
    this.air.clock = (Date.now() / 1000) % 7200;
    const [x, y] = this.reads(dt), { w } = this;
    this.dims(dt);
    if (this.swum) return this.swims(dt, x, y, jumped);
    if (w.stage === Stage.Down) return this.stays(dt, jumped);
    for (this.over += dt; this.over >= Step; this.over -= Step) this.one(Step, y);
    this.seconds(dt);
    this.feels(dt);
    this.follows();
  }

  one(dt, y) {
    const { w } = this, was = w.heading, at = w.at, wind = this.air.at(at), high = at.y - Sea;
    if (w.stage === Stage.Afoot) {
      if (w.foot > 0.4 || y > 0) this.spent += dt;
      w.Runs(dt, y > 0 ? 1 : y < 0 ? -0.2 : 0, clamp(Lip.z - at.z, -0.4, 0.4) * 0.6 - this.lean * 0.5, Lip.y, at.x > Lip.ends, wind, high + 1000);
      at.z = clamp(at.z, Lip.z - Lip.half, Lip.z + Lip.half);
      if (at.x > Lip.x + 0.6) Object.assign(at, { x: Lip.x + 0.6 }), (w.foot = 0);
      if (w.stage === Stage.Aloft) Object.assign(this, { bar: 0, off: this.clock });
      return;
    }
    this.spent += dt;
    const under = Math.max(Sea, this.surface(at.x, at.z)), over = at.y - 1.5 - under, begun = soft((this.clock - this.off - 0.6) / 1.6), look = clamp(turnTo(w.heading, this.state.yaw) / 1.2, -1, 1);
    if (w.stage === Stage.Aloft) w.Flies(dt, this.bar > 0 ? this.bar * begun : this.bar, this.lean, look, this.hands, wind, this.air.rule.Tilts(at), this.sees, over, high);
    this.state.yaw += w.heading - was;
    if (this.meetsRock(at)) return;
    const wet = under <= Sea + 0.05;
    w.Meets(dt, under, wet, !wet && this.wooded(at.x, at.z), wind);
    if (w.stage === Stage.Down) this.lands();
    if (Math.floor(this.spent) !== Math.floor(this.spent - dt)) this.track.push([Math.round(at.x), Math.round(at.y - Sea), Math.round(at.z), Math.round(w.fast * 10) / 10, Math.round(w.sinks * 10) / 10]);
  }

  get sees() {
    return 1 - soft((this.within ?? 0) * 1.6);
  }

  surface(x, z) {
    return Sea + Math.max(this.below.high(x, z), this.below.roof(x, z));
  }

  wooded(x, z) {
    return this.below.roof(x, z) < 1 && this.below.wooded(x, z);
  }

  meetsRock(at) {
    if (at.y < -300 || this.air.ground(at.x, at.z) < 0) return false;
    this.w.stage = Stage.Down;
    this.ended = 0;
    this.nets = true;
    this.hints('The nets held. Somebody pulls you in.', 5);
    return true;
  }

  lands() {
    const { w } = this, wet = w.end === End.RanTheWaves || w.end === End.Plunged;
    this.ended = 0;
    this.heard.splash(wet ? (w.end === End.Plunged ? 1 : 0.6) : 0.15);
    if (!wet) return void this.hints(w.end === End.Stood ? 'You stand, and the wing is whole. It has to go back up.' : 'Wet leaves, a broken spar, and both your legs.', 7);
    const far = Math.hypot(this.raft.at[0] - w.at.x, this.raft.at[1] - w.at.z);
    this.swum = { at: [w.at.x, w.at.z], s: 0, wing: { at: [w.at.x, w.at.z], heading: w.heading }, far, aboard: 0 };
    if (far > 45) this.raft.comes = 1;
  }

  dims(dt) {
    const to = this.dark > 0 ? 1 : 0, d = document.getElementById('dark');
    this.dark = Math.max(0, this.dark - dt);
    this.shade = (this.shade ?? 0) + (to - (this.shade ?? 0)) * ease(dt, 3.2);
    if (d) d.style.opacity = this.shade > 0.004 ? this.shade.toFixed(3) : 0;
  }

  swims(dt, x, y, jumped) {
    const s = this.swum, { raft, state } = this;
    s.s += dt;
    if (raft.comes === 1 && s.s > 5) {
      this.dark = 1.6;
      raft.comes = 2;
      s.fetched = s.s + 1.3;
    }
    if (raft.comes === 2 && s.s > s.fetched) {
      raft.at = [s.at[0] + Math.sin(state.yaw) * 11, s.at[1] + Math.cos(state.yaw) * 11];
      raft.yaw = state.yaw + 1.2;
      raft.comes = 3;
      this.hints('They rowed out for you. It took them an hour.', 5);
    }
    const dx = raft.at[0] - s.at[0], dz = raft.at[1] - s.at[1], far = Math.hypot(dx, dz);
    if (!s.aboard) {
      const pace = 1.5 * (y || x ? 1 : 0), a = state.yaw, vx = (Math.sin(a) * y + Math.cos(a) * x) * pace, vz = (Math.cos(a) * y - Math.sin(a) * x) * pace;
      s.at[0] += vx * dt;
      s.at[1] += vz * dt;
      if (far < 9 && raft.comes !== 1) this.says('oar', '\u201cTake the oar.\u201d', 5);
      else if (s.s > 1.5 && far < 60) this.says('swim', this.state.touch ? 'Left thumb swims.' : 'W swims. Somebody on the raft is waving.', 6);
      if (far < 3.4) s.aboard = 1e-3;
    } else if (s.aboard < 1) {
      s.aboard = Math.min(1, s.aboard + dt / 2.2);
      if (s.aboard === 1) this.hints(this.state.touch ? (this.place.home ? 'Tap: they row you home.' : 'Tap: the lift goes up again.') : this.place.home ? 'Space: they row you home.' : 'Space: the lift goes up again.', 9);
    } else if (jumped) return this.again();
    this.follows();
  }

  stays(dt, jumped) {
    this.ended += dt;
    if (this.nets) {
      if (this.ended > 1.6) this.dark = Math.max(this.dark, 0.5);
      if (this.ended > 3) {
        this.nets = false;
        if (this.place.home) return this.place.home(0);
        this.begins();
      }
      return;
    }
    if (this.ended > 6) this.says('up', this.state.touch ? (this.place.home ? 'Tap: they row you home.' : 'Tap: the lift goes up again.') : this.place.home ? 'Space: they row you home.' : 'Space: the lift goes up again.', 9);
    if (jumped && this.ended > 1.5) this.again();
    this.follows();
  }

  again() {
    if (this.place.home) return this.place.home(this.w.end);
    this.dark = 1.2;
    this.begins();
  }

  goesFirst() {
    if (this.lonely) return null;
    const o = ClothWing$.make(V3(25.6, Lip.y + 1.5, Lip.z), Lip.heading);
    this.mind = { over: 0, since: 0 };
    return o;
  }

  leads(o) {
    const { w } = this, p = o.at, gap = Math.hypot(p.x - w.at.x, p.z - w.at.z), raft = [this.raft.at[0] + 25, this.raft.at[1] - 20];
    if (this.mind.since < 13) return raft;
    if (w.stage === Stage.Afoot && this.mind.since < 90) return [-95 + 70 * Math.sin(this.mind.since * 0.16), Lip.z - 70 + 70 * Math.cos(this.mind.since * 0.16)];
    if (w.stage !== Stage.Aloft || gap < 75 || gap > 1100 || w.at.y - Sea < 130) return raft;
    return [w.at.x + Math.sin(w.heading) * 48 + Math.cos(w.heading) * 14, w.at.z + Math.cos(w.heading) * 48 - Math.sin(w.heading) * 14];
  }

  seconds(dt) {
    const o = this.second, { w, mind } = this;
    if (!o || o.stage === Stage.Down) return;
    for (mind.over += dt; mind.over >= Step; mind.over -= Step) {
      const p = o.at, wind = this.air.at(p);
      mind.since += Step;
      if (o.stage === Stage.Afoot) {
        o.Runs(Step, mind.since > 1.6 ? 1 : 0, 0, Lip.y, p.x > Lip.ends, wind, p.y - Sea + 1000);
        continue;
      }
      const under = Math.max(Sea, this.surface(p.x, p.z)), [pull, lean] = steers(o, this.leads(o), this.air, Step, mind), high = p.y > Base + 60;
      if (o.stage === Stage.Aloft) o.Flies(Step, high ? clamp((p.y - w.at.y + 3) / 45, -0.14, 0.45) : pull, lean, 0, 2, wind, this.air.rule.Tilts(p), 0, p.y - 1.5 - under, p.y - Sea);
      if (p.y > -300 && this.air.ground(p.x, p.z) > 0) return void (this.second = null);
      o.Meets(Step, under, under <= Sea + 0.05, under > Sea + 0.05 && this.wooded(p.x, p.z), wind);
    }
  }

  sheIsAhead() {
    const o = this.second, { w } = this;
    if (!o || o.stage !== Stage.Aloft) return false;
    const dx = o.at.x - w.at.x, dz = o.at.z - w.at.z, far = Math.hypot(dx, dz);
    return far < 220 && Math.abs(turnTo(this.state.yaw, Math.atan2(dx, dz))) < 0.4;
  }

  feels(dt) {
    const { w } = this, within = (this.within = this.aloft ? this.air.rule.Within(w.at) : 0);
    this.wet = clamp(this.wet + dt * (within > 0.4 ? 0.16 : -0.02), 0, 1);
    this.quick = clamp(w.DropsRun * 9, -0.9, 0.9);
    this.runs[0] += this.quick * dt;
    this.runs[1] = this.runs[1] + 0.05 * dt;
    this.rolled += (soft(within * 1.4) - this.rolled) * ease(dt, 0.9);
    if (w.stage !== Stage.Aloft) return;
    const since = this.clock - this.off;
    if (since > 0.4) this.says('bar', this.state.touch ? 'Thumb forward pulls the bar in, back pushes it out. Sideways leans.' : 'W pulls the bar in, S pushes it out. A and D lean.', 7);
    if (since > 8 && within < 0.05 && this.sheIsAhead()) this.says('first', 'She goes first. She knows where the raft is.', 6);
    if (within > 0.5) this.says('drops', 'The drops run to the low side. The ribbon blows to the high one.', 8);
    if (w.at.y < Base - 60 && within < 0.05) this.says('below', 'Your raft lies off the smoke. It flies a blue pennant.', 8);
    if (w.at.y - Sea < Math.max(26, 11 * w.sinks) && w.at.y - Sea > 6 && this.below.high(w.at.x, w.at.z) < 0) this.says('flare', this.state.touch ? 'Close over the water: thumb back, gently.' : 'Close over the water: S, gently.', 9);
  }

  follows() {
    const { body, w, state } = this, s = this.swum, at = s ? [s.at[0], Sea - 1.2, s.at[1]] : [w.at.x, w.at.y - 1.5, w.at.z];
    body.at = at;
    Object.assign(body, { stands: w.stage === Stage.Afoot, swims: false, up: 0 });
    state.high = at[1];
  }

  heave(x, z, k = 1) {
    const t = this.clock;
    return k * (0.16 * Math.sin(t * 1.1 + x * 0.05) + 0.1 * Math.sin(t * 1.7 + z * 0.09));
  }

  eye(dt) {
    const { w, state } = this, s = this.swum, way = (y, p) => [Math.sin(y) * Math.cos(p), Math.sin(p), Math.cos(y) * Math.cos(p)];
    if (s) {
      const a = soft(s.aboard), up = Sea + 0.34 + this.heave(...s.at) - Math.max(0, 0.9 - s.s * 1.1) * (w.end === End.Plunged ? 1 : 0.4), on = this.raftAt([-0.9, 1.6, -1.9]);
      return { eye: [s.at[0], up, s.at[1]].map((v, i) => v + (on[i] - v) * a), way: way(state.yaw, state.pitch), roll: null };
    }
    const bob = w.stage === Stage.Afoot || w.stage === Stage.Skims ? 0.045 * Math.sin(w.steps * Math.PI * 2) * Math.min(1, (w.stage === Stage.Skims ? 4 : w.foot) / 3) : 0;
    const f = this.frame(), believes = this.rolled, tilts = w.bank * (0.45 + 0.55 * believes), look = way(state.yaw, state.pitch + (w.stage === Stage.Aloft ? clamp(w.climb + 0.21, -0.5, 0.4) * 0.6 : 0)), side = [Math.cos(state.yaw), 0, -Math.sin(state.yaw)], up0 = cross(look, side), ahead = Math.cos(turnTo(w.heading, state.yaw)), k = tilts * ahead, shakes = this.within > 0.3 ? 0.004 * Math.sin(this.clock * 17) * this.within : 0;
    return { eye: [w.at.x, w.at.y + bob, w.at.z], way: look, roll: up0.map((v, i) => v * Math.cos(k + shakes) + side[i] * Math.sin(k + shakes)), frame: f };
  }

  frame(w = this.w) {
    const afoot = w.stage === Stage.Afoot, nose = afoot ? 0.12 : noseOf(w);
    return { at: [w.at.x, w.at.y, w.at.z], ...frameOf({ heading: w.heading - w.slip, bank: w.bank, nose }) };
  }

  raftAt([x, y, z]) {
    const { at, yaw } = this.raft, s = Math.sin(yaw), c = Math.cos(yaw);
    return [at[0] + x * c + z * s, Sea + y + 0.12 + this.heave(at[0], at[1], 0.8), at[1] + z * c - x * s];
  }

  clears(figures) {
    return figures.filter((f) => !(f.at[0] < 39 && f.at[1] > 18 && f.at[1] < 23 && Math.abs(f.at[2] - Lip.z) < 2.6));
  }

  figures(folk, dt) {
    if (!folk) return [];
    if (!this.mates || this.mates.folk !== folk) {
      const one = (who) => {
        const o = Who[who], wears = folk.builds[o.build].wears.map((c) => c);
        Object.assign(wears, { 0: o.skin, 1: o.hair, 5: o.look, 6: o.look });
        if (wears[2]) wears[2] = o.look;
        return new Figure(folk, o.build, wears);
      };
      this.mates = { folk, friend: one(4), flies: one(1) };
    }
    const { friend, flies } = this.mates, out = [], me = this.swum ? this.swum.at : [this.w.at.x, this.w.at.z], { at } = this.raft, near = Math.hypot(at[0] - me[0], at[1] - me[1]), high = this.w.at.y - Sea;
    friend.does(this.swum?.aboard === 1 ? 'hands on the hips, standing' : near < 9 ? 'hauling' : 'hailing, standing');
    friend.time += dt;
    friend.share = Math.min(1, friend.share + dt / 0.3);
    friend.at = this.raftAt([0.9, 0.3, 0.5]);
    friend.yaw = Math.atan2(me[0] - friend.at[0], me[1] - friend.at[2]);
    friend.floats = true;
    friend.laidAt = flies.laidAt = -1;
    if (high < 400 || this.swum) out.push(friend);
    const o = this.second;
    if (o && o.stage !== Stage.Down) {
      const f = this.frame(o);
      const foot = o.stage === Stage.Afoot;
      flies.does(foot ? (o.foot > 0.5 ? 'chasing' : 'standing easy') : 'swimming');
      flies.floats = !foot;
      flies.time = foot ? o.steps * 0.36 : 0.4;
      flies.share = 1;
      flies.yaw = o.heading;
      flies.at = foot ? [f.at[0], Lip.y, f.at[2]] : f.at.map((v, i) => v - f.u[i] * 0.35 - f.f[i] * 0.4);
      out.push(flies);
    }
    return out;
  }

  others(friends) {
    const out = [];
    for (const f of friends) {
      const w = f.said?.wing;
      if (!w || !f.at) continue;
      f.figure.laidAt = -1;
      f.wingAt = f.wingAt ? f.wingAt.map((v, i) => v + (i === 2 ? turnTo(v, w[i]) : w[i] - v) * 0.2) : [...w];
      out.push({ at: [f.at[0], f.at[1] + 1.5, f.at[2]], ...frameOf({ bank: f.wingAt[0], nose: f.wingAt[1], heading: f.wingAt[2] }), bar: 0, flutter: 0.1, wet: 0 });
    }
    return out;
  }

  sprays() {
    const { w } = this, s = this.swum, runs = w.stage === Stage.Skims, since = s ? s.s : 0, out = [];
    if (!runs && !(s && since < 1.3)) return out;
    const size = runs ? 1 : w.end === End.Plunged ? 2.4 : 1.5, [x, z] = s ? s.wing.at : [w.at.x, w.at.z], f = [Math.sin(w.heading), Math.cos(w.heading)];
    for (let i = 0; i < 46; i++) {
      const own = (n) => ((i + 1) * n) % 1, step = Math.floor(w.steps) - (i % 2), age = runs ? (w.steps - step) * 0.32 + own(0.37) * 0.1 : since * (0.8 + 0.4 * own(0.71)), a = own(0.618) * 6.2832, out_ = (0.5 + 1.6 * own(0.29)) * size, up = (0.9 + 1.7 * own(0.83)) * (0.7 + 0.4 * size), y = up * age - 4.9 * age * age, back = runs ? 0.9 - w.fast * age * 0.75 : 1.2, side = (i % 2 ? 0.2 : -0.2) + Math.sin(a) * out_ * age;
      if (y > -0.05) out.push([x + f[0] * (back + Math.cos(a) * out_ * age) + f[1] * side, Sea + y, z + f[1] * (back + Math.cos(a) * out_ * age) - f[0] * side, (0.006 + 0.013 * own(0.47)) * (0.8 + 0.3 * size)]);
    }
    return out;
  }

  reach(s) {
    const from = this.raftAt([0.9, 1.35, 0.5]), dx = from[0] - s.at[0], dz = from[2] - s.at[1], far = Math.hypot(dx, dz) || 1, short = Math.min(0.9, far * 0.4);
    return [s.at[0] + (dx / far) * short + (dz / far) * 0.45, Sea + 0.1 + this.heave(...s.at), s.at[1] + (dz / far) * short - (dx / far) * 0.45];
  }

  tells() {
    const { w } = this, round = (v) => Math.round(v * 1000) / 1000;
    return w.stage === Stage.Down ? {} : { wing: [round(w.bank), round(noseOf(w)), round(w.heading % (Math.PI * 2))] };
  }

  draws(all, counted, friends) {
    const { w } = this, s = this.swum, list = [];
    if (w.stage !== Stage.Down) list.push({ ...this.frame(), own: true, bar: this.bar, lean: this.lean, flutter: w.stage === Stage.Afoot ? 0.25 : w.Flutters, wet: this.wet, runs: this.runs, quick: this.quick, ribbon: w.RibbonTo, fast: w.fast, point: this.point, look: [Math.sin(this.state.yaw) * Math.cos(this.state.pitch), Math.sin(this.state.pitch), Math.cos(this.state.yaw) * Math.cos(this.state.pitch)], who: Who[this.state.who] });
    else if (s || w.end) {
      const age = s ? s.s : 0, h = s ? s.wing.heading : w.heading, x = s ? s.wing.at[0] : w.at.x, z = s ? s.wing.at[1] : w.at.z, f = frameOf({ heading: h, bank: s ? 0.12 * Math.sin(this.clock * 0.7) : 0.5, nose: s ? -0.12 : -0.35 });
      list.push({ ...f, at: [x + Math.sin(h) * 4.5, (s ? Sea - 1.0 - Math.min(1.4, age * 0.03) : w.at.y - 0.6) + this.heave(x, z), z + Math.cos(h) * 4.5], bar: 0, flutter: 0.05, wet: 1, runs: this.runs, lies: true });
    }
    if (this.second && this.second.stage !== Stage.Down) list.push({ ...this.frame(this.second), bar: 0, flutter: this.second.Flutters, wet: this.wet * 0.5, runs: this.runs, ribbon: this.second.RibbonTo, fast: this.second.fast });
    list.push(...friends);
    const beside = s && !s.aboard && this.mates && Math.hypot(this.raft.at[0] - s.at[0], this.raft.at[1] - s.at[1]) < 9;
    const oar = beside || (s && s.aboard && s.aboard < 1) ? { from: this.raftAt([0.9, 1.35, 0.5]), to: this.reach(s) } : null;
    if ((this.within ?? 0) > 0.02 && !s) this.cloth.rags(all, this.within, w.at.y > Base ? Math.min(1, (w.at.y - Base) / 260) : 0, counted);
    this.cloth.draw(all, list, counted, { oar, spray: this.sprays() });
  }

  skies(seen) {
    if (this.great && !this.swum) this.great.makes(seen);
  }

  hears() {
    const { w } = this;
    this.heard.hear({ fast: w.stage === Stage.Down ? 0 : w.fast, flutter: w.Flutters, stall: w.stage === Stage.Aloft ? ClothWing$.Stalled(w.steep) : 0, within: this.within ?? 0, high: w.at.y - Sea, sinks: w.stage === Stage.Aloft ? w.sinks : 0, afoot: w.stage === Stage.Afoot ? w.foot : 0, steps: w.steps, wet: this.wet, skims: w.stage === Stage.Skims, swims: !!this.swum });
  }

  gone() {
    const { peak } = this.drawn;
    if (peak && this.was) {
      peak.said = this.was.said;
      Object.assign(peak.clouds, { drift: this.was.drift, glory: 0 });
      peak.below = peak.heaven = null;
      Object.assign(peak, { under: false, inCloud: 0 });
    }
    this.below.gone();
    this.cloth.gone();
    this.heard.gone();
  }
}
