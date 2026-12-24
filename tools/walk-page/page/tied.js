// Hold the rope on the page (the city above the clouds, brief 349): the game's own rule (rules.js: RopeRound, Games/RopeRound.cs) is given where the hands are and what they do, and says what the rope, she and one's feet do then; here is what that looks like from behind one's own two hands. One page among friends keeps the round and the others go by what it says. It draws through tieddraw.js, sounds through tiedsound.js, and begins nothing where a place has no rope.
import { Figure, Stride, pared } from './people.js';
import { Friend, turnTo } from './friends.js';
import { RidgeGust$, RopeHolder$, RopeRound$ } from './rules.js';
import { Blue, Cane, Dark, Grey, Hemp, TiedDrawn } from './tieddraw.js';
import { TiedSound } from './tiedsound.js';

export const Stage = { Ties: 0, Offers: 1, Looks: 2, Goes: 3, Leans: 4, Slips: 5, Hangs: 6, Climbs: 7, Rests: 8, Hooked: 9, Returns: 10, Thread: 11, Done: 12, Caught: 13, Alone: 14, Coils: 15, Stares: 16, Sits: 17, Tomorrow: 18 };
const Near = 5.5, Reach = 1.6, Wound = 0.112, Rope = 0.0098, Said = 28, Watch = 'peak-kite-maker', Tall = 1.08;
const mix = (a, b, u) => a + (b - a) * u, clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v)), soft = (u) => ((u = clamp(u)), u * u * (3 - 2 * u)), lerp = (a, b, u) => a.map((v, i) => mix(v, b[i], u)), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]), unit = (v) => {
  const m = Math.hypot(...v) || 1;
  return v.map((x) => x / m);
};

export function idOf(peer) {
  let h = 5381;
  for (const c of String(peer)) h = (Math.imul(h, 33) ^ c.charCodeAt(0)) >>> 0;
  return 1 + (h % 1000000);
}

function turnedAbout(p, { pivot, axis: [x, y, z], by }) {
  const v = p.map((c, i) => c - pivot[i]), c = Math.cos(by), s = Math.sin(by), d = (v[0] * x + v[1] * y + v[2] * z) * (1 - c);
  return [pivot[0] + v[0] * c + (y * v[2] - z * v[1]) * s + x * d, pivot[1] + v[1] * c + (z * v[0] - x * v[2]) * s + y * d, pivot[2] + v[2] * c + (x * v[1] - y * v[0]) * s + z * d];
}

export class Tied {
  constructor({ drawn, town, solid, folk, life, state, together, touch, kept, hints }) {
    const peak = town.facts.peak, said = peak.rope;
    Object.assign(this, { drawn, town, solid, folk, life, state, together, touch, kept, hints, said, round: RopeRound$.fresh(), hands: { left: false, right: false }, since: Date.now(), low: false, wears: kept('thread') === '1' ? 1 : 0, jerk: 0, jerks: 0, reachedOut: [0, 0], shown: null, told: [], nodded: new Map(), day: 0, clock: 0, tugs: 0, creaks: 0, stage: -1, wind: 0, kids: [], fades: 0, had: false, walkedBy: 0 });
    this.sketch = new TiedDrawn(drawn.gl, said, peak.runnels[said.street]);
    this.sound = new TiedSound();
    drawn.peak.more = this.sketch;
    drawn.peak.gust = { front: -1e6, at: (x) => this.round.gust.At(x - said.edge[0]) };
    const kind = folk.builds.findIndex((b) => b.name === Watch), look = folk.looks.find((l) => l.build === kind) ?? folk.looks[0];
    this.her = new Figure(folk, pared(folk, drawn.crowd, look.build, (l, v, b) => l.first[v] !== 12 || l.at[2][v] / folk.grain > -0.095 || b.painted[l.square[v]][3] !== 0 || b.painted[l.square[v]][0] > 1.4 * b.painted[l.square[v]][1]), [...look.wears], { hat: true, size: Tall });
    this.smiling = this.her.build;
    this.grave = pared(folk, drawn.crowd, this.smiling, () => true, true);
    this.her.phase = 0;
    this.voice = { figure: this.her, n: 901, i: -1, kind: 'stand', talk: { speaks: false }, child: false, stands: said.edge };
    this.own = new Friend(folk, state.who).figure;
    this.own.build = pared(folk, drawn.crowd, this.own.build, (l, v, b) => b.painted[l.square[v]]?.[3] !== 2);
    Object.assign(this.own, { mine: true, bare: true });
    const child = folk.builds.findIndex((b) => b.name === 'peak-child'), kin = folk.looks.filter((l) => l.build === child);
    this.kids = [[121.7, 93.6], [122.6, 92.3], [120.9, 94.0]].map(([x, z], i) => ({ x, z, from: x, late: i * 0.55, figure: Object.assign(new Figure(folk, child, [...(kin[i % kin.length] ?? look).wears], { hat: i !== 1, size: [0.98, 0.86, 1.06][i] }), { yaw: Math.PI }) }));
    for (const f of [this.her, this.own]) f.at = [...said.edge];
    this.listens();
  }

  listens() {
    this.hears = [];
    const put = (name, side) => (e) => {
      if (e.code !== name || e.repeat) return;
      this.hands[side] = e.type === 'keydown';
    }, mouse = (e) => {
      if (this.touch || (e.button !== 0 && e.button !== 2) || !this.near) return;
      if (e.type === 'mousedown' && !document.pointerLockElement) return;
      this.hands[e.button ? 'right' : 'left'] = e.type === 'mousedown';
    }, opens = () => Object.assign(this.hands, { left: false, right: false });
    for (const [kind, f] of [['keydown', put('KeyQ', 'left')], ['keyup', put('KeyQ', 'left')], ['keydown', put('KeyE', 'right')], ['keyup', put('KeyE', 'right')], ['mousedown', mouse], ['mouseup', mouse], ['blur', opens]]) {
      addEventListener(kind, f);
      this.hears.push([kind, f]);
    }
  }

  gone() {
    for (const [kind, f] of this.hears) removeEventListener(kind, f);
    this.sketch.gone();
    this.sound.gone();
    if (this.drawn.peak?.more === this.sketch) Object.assign(this.drawn.peak, { more: null, gust: null });
    this.state.figures = null;
  }

  thumb(x, down) {
    if (!this.near) return null;
    const side = x < innerWidth / 2 ? 'left' : 'right';
    if (down) this.hands[side] = true;
    return side;
  }

  get me() {
    return idOf(this.together.me || 'alone');
  }

  get out() {
    const { outer, stage } = this.round;
    return outer >= 0 && outer === this.me && (stage < Stage.Thread || stage === Stage.Caught || stage === Stage.Alone);
  }

  get mine() {
    return this.round.Holder(this.me);
  }

  get holds() {
    return !!this.mine && !this.round.lies && this.closed > 0 && this.round.stage < Stage.Thread;
  }

  get closed() {
    return (this.hands.left ? 1 : 0) + (this.hands.right ? 1 : 0);
  }

  place(at) {
    return [at[2] - this.said.edge[2], at[0] - this.said.edge[0]];
  }

  high(outBy) {
    return mix(this.said.edge[1], this.said.top, soft((outBy + 0.35) / 0.35));
  }

  feet(r = this.round) {
    const { edge } = this.said, hangs = r.stage === Stage.Slips || r.stage === Stage.Hangs || r.stage === Stage.Caught, off = r.drop > 0 ? (hangs ? 0.56 : 0.42) * soft(r.drop * 2.2) : 0, sways = r.drop > 0.3 && hangs ? 0.3 * Math.sin(r.since * 2.1) * Math.min(1, r.drop) : 0;
    return [edge[0] + (this.falls ?? 1) * off + sways, this.high(r.outBy) - r.drop - 0.95 * soft(r.drop * 1.6), edge[2] - r.outBy - (r.stage === Stage.Slips || r.stage === Stage.Hangs ? 0.25 * soft(r.drop) : 0)];
  }

  before(dt, body) {
    this.body = body;
    this.clock += dt;
    const r = this.round, keeper = this.keeper();
    this.keeps = !keeper;
    const [back, aside] = this.place(body.at), here = far(body.at, this.said.edge) < Near;
    this.near = here && r.stage !== Stage.Ties || this.out;
    this.takes(back, aside);
    if (this.keeps) this.steps(dt);
    else this.follows(keeper, dt);
    this.marks(dt);
  }

  keeper() {
    let best = null;
    for (const [peer, f] of this.together.friends) {
      const s = f.last?.rope && f.said?.rope;
      if (!s || !(s[0] < this.since || (s[0] === this.since && String(peer) < this.together.me))) continue;
      if (!best || s[0] < best.said.rope[0]) best = f;
    }
    return best;
  }

  takes(back, aside) {
    const r = this.round, me = this.me, at = this.body.at, loop = this.her.at, rope = this.mine;
    const reaches = Math.min(far(at, loop), Math.hypot(at[0] - this.said.edge[0], at[2] - this.said.edge[2] - 1)) < Reach + 1.1 || this.others().some((f) => f.at && far(at, f.at) < Reach + 0.6);
    const pressed = this.closed > (this.was ?? 0);
    this.was = this.closed;
    if (this.out) {
      this.wants = 2;
      return;
    }
    if (rope) {
      this.wants = 1;
      if (this.closed === 0 && this.keeps && r.stage >= Stage.Thread && !(r.stage === Stage.Caught)) r.Leaves(me);
      if (this.closed === 0 && r.stage >= Stage.Thread) this.wants = 0;
      return;
    }
    const taken = r.stage === Stage.Offers && r.since < 0.4 && this.closed > 0;
    if (pressed && r.stage === Stage.Sits && far(at, loop) < 2.4) this.wants = 3;
    else if (pressed && r.holders.length && (r.stage === Stage.Looks ? this.toHer(2.2) : r.StillOnTheBoards && this.offered && this.toHer(1.5))) this.wants = 2;
    else if ((pressed || taken) && reaches && r.stage >= Stage.Offers && r.stage <= Stage.Returns) this.wants = 1;
    else if (this.closed === 0) this.wants = 0;
  }

  toHer(near) {
    const d = [this.her.at[0] - this.body.at[0], this.her.at[2] - this.body.at[2]], m = Math.hypot(...d);
    return m < near && (Math.sin(this.state.yaw) * d[0] + Math.cos(this.state.yaw) * d[1]) / m > 0.55;
  }

  free() {
    const all = [...this.together.friends].map(([peer, f]) => ({ id: idOf(peer), at: f.at })).concat({ id: this.me, at: this.body.at });
    return all.filter((o) => o.at && far(o.at, this.said.edge) < Near && !this.round.Holder(o.id)).sort((a, b) => a.id - b.id)[0];
  }

  others() {
    return [...this.together.friends.values()];
  }

  given(id, [back, aside, bits]) {
    const r = this.round, h = r.Holder(id) ?? r.Takes(id);
    if (h) Object.assign(h, { back, aside, left: !!(bits & 1), right: !!(bits & 2), leans: !!(bits & 4), sits: !!(bits & 8) });
    return h;
  }

  asked(id, wants, back, aside, bits, go) {
    const r = this.round;
    if (wants === 3 && r.stage === Stage.Sits) r.Asks();
    if (r.outer === id) {
      if (wants !== 2 && this.together.friends.size === 0 && id !== this.me) r.Leaves(id);
      Object.assign(r, { go, crouches: !!(bits & 16), handsOn: (bits & 3) === 3 });
      return;
    }
    if (wants === 2 && r.outer < 0) return void r.GoesOut(id);
    if (wants === 1) this.given(id, [back, aside, bits]);
    else if (r.Holder(id) && wants === 0) r.Leaves(id);
  }

  bits() {
    return (this.hands.left ? 1 : 0) + (this.hands.right ? 2 : 0) + (this.leans ? 4 : 0) + (this.sat ? 8 : 0) + (this.low ? 16 : 0);
  }

  steps(dt) {
    const r = this.round, [back, aside] = this.place(this.body.at), known = new Set([this.me]);
    r.friends = this.others().filter((f) => f.at && far(f.at, this.said.edge) < Near).length;
    if (r.stage !== Stage.Ties || far(this.body.at, this.said.edge) < 9) {
      this.asked(this.me, this.wants, back, aside, this.bits(), this.go ?? 0);
      for (const [peer, f] of this.together.friends) {
        const s = f.said?.rope, id = idOf(peer);
        known.add(id);
        if (!s) continue;
        this.asked(id, s[1], s[2], s[3], s[4], s[5]);
        const jerks = s[6] - (f.jerked ?? s[6]);
        f.jerked = s[6];
        if (jerks > 0 && r.outer === id) r.tugs += jerks;
      }
      for (const h of [...r.holders]) if (!known.has(h.id)) r.Leaves(h.id);
      if (r.outer >= 0 && !known.has(r.outer)) r.Leaves(r.outer);
      r.Step(dt);
    }
    const mine = this.mine;
    this.slides = mine && !this.out ? mine.slides : 0;
    this.pull = mine ? mine.pull : this.out ? r.load : 0;
    this.runs = r.runs;
    this.heat = mine?.Burnt ?? 0;
    if (mine?.sits && !this.sat && mine.back <= 0.45) this.sits(true);
    this.shown = r;
  }

  follows(keeper, dt) {
    const r = this.round, s = keeper.said.rope, told = s.slice(7, 7 + Said);
    if (told.length < Said) return;
    if (this.heardLast !== s) {
      this.heardLast = s;
      const was = [r.outBy, r.drop, r.lean];
      r.Hears(told);
      r.holders.length = 0;
      for (let i = 7 + Said; i + 5 < s.length; i += 6) r.holders.push(Object.assign(RopeHolder$.fresh(), { id: s[i], back: s[i + 1], aside: s[i + 2], left: !!(s[i + 3] & 1), right: !!(s[i + 3] & 2), leans: !!(s[i + 3] & 4), sits: !!(s[i + 3] & 8), pull: s[i + 4], heat: s[i + 5] }));
      if (Math.abs(was[1] - r.drop) < 2) [r.outBy, r.drop, r.lean] = [r.outBy, r.drop, r.lean].map((v, i) => mix(was[i], v, 0.6));
    } else {
      r.since += dt;
      r.now += dt;
      r.gust.Step(dt);
      if (r.water > 0) r.water += dt * 2.1;
    }
    const mine = this.mine;
    this.pull = mine ? mine.pull : this.out ? r.load : 0;
    this.runs = r.runs;
    this.heat = mine?.Burnt ?? 0;
    if (mine) {
      const own = (this.ownFeet ??= RopeHolder$.fresh()), [back, aside] = this.place(this.body.at);
      Object.assign(own, { back, aside, left: this.hands.left, right: this.hands.right, leans: !!this.leans, sits: !!this.sat, pull: mine.pull });
      own.Slides(dt, r.gust.Here);
      this.slides = own.slides;
      if (own.sits && !this.sat) this.sits(true);
    } else this.slides = 0;
    this.shown = r;
  }

  tells() {
    const [back, aside] = this.place(this.body.at), n = (v) => Math.round(v * 1000) / 1000, r = this.round, own = [this.since, this.wants ?? 0, n(back), n(aside), this.bits(), n(this.go ?? 0), this.jerks];
    if (!this.keeps) return own;
    return [...own, ...r.Told().map((v) => (Math.abs(v) > 1e12 ? 1e12 : n(v))), ...r.holders.slice(0, 6).flatMap((h) => [h.id, n(h.back), n(h.aside), (h.left ? 1 : 0) + (h.right ? 2 : 0) + (h.leans ? 4 : 0) + (h.sits ? 8 : 0), n(h.pull), n(h.heat)])];
  }

  marks(dt) {
    const r = this.round, { stage } = r;
    if (r.tugs !== this.tugs) {
      if (r.tugs > this.tugs) {
        this.jerk = Math.min(1.6, this.jerk + 1);
        this.sound.tug(this.holds || this.out ? 1 : 0.4);
        this.tuggedAt = this.clock;
      }
      this.tugs = r.tugs;
    }
    this.jerk *= Math.exp(-dt * 7);
    if (r.creaks > this.creaks) this.sound.creak(1);
    this.creaks = r.creaks;
    if (stage !== this.stage) {
      this.turns(stage);
      this.stage = stage;
    }
    this.wind = r.gust.Here;
    this.drawn.peak.gust.front = r.gust.Blows ? r.gust.front + this.said.edge[0] : -1e6;
    this.sketch.reach = r.water;
    this.sketch.hung = r.hung;
    this.sketch.blows = this.wind;
    if (stage === Stage.Offers && r.since > 4 && !this.hinted && this.near) {
      this.hinted = true;
      this.tellsHands();
    }
    const one = stage === Stage.Leans && r.holders.length > 0 && r.holders.every((h) => h.Closed < 2) && r.holders.some((h) => h.Closed === 1);
    this.oneHand = one ? (this.oneHand ?? 0) + dt : 0;
    this.sound.step(dt, { r, holds: this.holds, pull: this.pull ?? 0, runs: this.holds ? this.runs : 0, wind: this.wind, comes: r.gust.At(-22), ear: this.body.at, said: this.said, slides: this.slides, yaw: this.state.yaw });
    this.turnsToHer(dt);
    if (stage === Stage.Tomorrow) this.sleeps(dt);
    else if (this.fades > 0) {
      this.fades = Math.max(0, this.fades - dt * 0.5);
      document.getElementById('dark').style.opacity = this.fades;
    }
  }

  tellsHands() {
    this.hints(this.touch ? 'Your two hands: a thumb held on the left, a thumb held on the right' : 'Your two hands: the two mouse buttons, or Q and E. Held down, a hand is closed', 6);
  }

  turns(stage) {
    if (stage === Stage.Looks) this.hinted = true;
    if (stage === Stage.Looks && !this.spoke) this.spoke = this.says('One, wait. Two, more.', 1.1);
    if (stage === Stage.Tomorrow) this.says('Tomorrow.', 0.3);
    if (stage === Stage.Slips) this.falls = (this.round.First?.aside ?? 1) < 0 ? -1 : 1;
    if (stage === Stage.Hooked) this.sound.clicks();
    if (stage === Stage.Thread && this.round.outer === this.me) this.stepsIn = { from: [...this.body.at], to: this.roomBeside(), t: 0 };
    if (stage === Stage.Thread) Object.assign(this, { sat: false, comesTo: null, refused: false });
    if (stage === Stage.Done && (this.had || this.out)) {
      this.wears = 1;
      this.kept('thread', '1');
    }
    if (stage === Stage.Offers) this.spoke = this.offered = false;
  }

  says(text, wait) {
    window.townTalk?.now?.freely(this.voice, text, wait);
    return true;
  }

  sleeps(dt) {
    if (this.round.since < 2.6) return;
    this.fades = Math.min(1, this.fades + dt * 0.45);
    document.getElementById('dark').style.opacity = this.fades;
    if (this.fades < 1 || !this.keeps) return;
    this.round = RopeRound$.fresh();
    Object.assign(this, { tugs: 0, creaks: 0, day: this.day + 1, wants: 0, spoke: false, offered: false });
    this.state.want = this.state.t = 0.12 + 0.2 * (this.day % 2);
  }

  sits(on) {
    this.sat = on;
    this.sound.thud(0.5);
  }

  moves(dt, vx, vz, body, jumped) {
    const r = this.round;
    if (this.out) return this.outMoves(dt, vz);
    if (this.stepsIn) return this.comesIn(dt);
    if (!this.mine || r.lies || this.closed === 0) {
      this.leans = false;
      if (this.sat && (vx || vz || jumped)) this.sat = false;
      return this.sat ? [0, 0] : null;
    }
    this.had = true;
    const taut = r.Slack < 0.05 || this.pull > 25, away = vz > 0.25, toward = this.slides ?? 0;
    this.leans = away && taut;
    if (this.sat && ((vx || vz) && !away || jumped) && this.pull < 60) this.sat = false;
    let x = this.sat || this.leans ? 0 : vx * 0.7, z = this.sat ? 0 : vz * 0.7;
    if (z > 0) z = taut || body.at[2] - this.said.edge[2] > 3.2 ? 0 : z * 0.55;
    if (r.Slack < 0.05 && Math.abs(x) > 0) {
      const p = body.at, to = [p[0] + x * dt, 0, p[2] + z * dt], from = [this.said.edge[0], 0, this.said.edge[2] - r.outBy];
      if (Math.hypot(to[0] - from[0], to[2] - from[2]) > Math.hypot(p[0] - from[0], p[2] - from[2])) x = 0;
    }
    z -= toward;
    if (toward > 0 && !this.sat) x += -Math.sign(body.at[0] - this.said.edge[0]) * Math.min(0.3, Math.abs(body.at[0] - this.said.edge[0])) * toward * 0.6;
    if (body.at[2] - this.said.edge[2] < 0.38 && z < 0) z = 0;
    return [x, z];
  }

  comesIn(dt) {
    const { from, to } = this.stepsIn, t = (this.stepsIn.t += dt / 1.5), z = soft(t * 1.5), x = soft((t - 0.35) * 1.55);
    this.body.at = [mix(from[0], to[0], x), mix(from[1], to[1], z), mix(from[2], to[2], z)];
    Object.assign(this.body, { up: 0, stands: true, swims: false });
    if (t >= 1) this.stepsIn = null;
    return 'out';
  }

  roomBeside() {
    const { edge } = this.said, holds = this.others().filter((f) => f.at), room = (x) => Math.min(9, ...holds.map((f) => Math.hypot(f.at[0] - x, f.at[2] - edge[2] - 1.1)));
    return [edge[0] + [0, 0.85, -0.85].reduce((a, b) => (room(edge[0] + b) > room(edge[0] + a) + 0.1 ? b : a)), edge[1], edge[2] + 1.1];
  }

  outMoves(dt, vz) {
    const s = Math.cos(this.state.yaw), keys = this.state.ahead ?? 0;
    this.go = Math.abs(keys) > 0.1 ? (s < 0 ? keys : -keys) : 0;
    if (this.closed > (this.outWas ?? 0) && this.round.stage === Stage.Goes && (this.closed === 1 || this.round.outBy < 3.8)) this.jerks++;
    this.outWas = this.closed;
    if (this.keeps && this.jerks !== this.jerked) {
      if (this.jerked !== undefined) this.round.tugs += this.jerks - this.jerked;
      this.jerked = this.jerks;
    }
    this.had = true;
    const stands = this.feet(), r = this.round, tying = r.stage === Stage.Goes && r.gust.many === 0 && r.since < 4, at = tying ? lerp((this.stoodTied ??= [...this.body.at]), stands, soft((r.since - 2.6) / 1.4)) : stands;
    if (!tying) this.stoodTied = null;
    this.body.at = at;
    Object.assign(this.body, { up: 0, stands: true, swims: false });
    return 'out';
  }

  eye(eye, way, dt) {
    const r = this.round, on = this.holds || this.sat || this.out, b = (this.held = mix(this.held ?? 0, this.holds ? 1 : 0, 1 - Math.exp(-dt * 5))), pull = clamp((this.pull ?? 0) / 420);
    this.leaning = mix(this.leaning ?? 0, this.leans ? 1 : this.sat ? 0.5 : 0, 1 - Math.exp(-dt * 6));
    const head = this.sat || this.low ? clamp(1.62 - (this.headHigh ?? 0.8), 0.45, 0.95) : 0;
    this.down = mix(this.down ?? 0, head, 1 - Math.exp(-dt * 7));
    this.eyesFollow(eye, dt);
    const shake = (this.wind * 0.012 + clamp(this.runs ?? 0) * 0.02) * (on ? 1 : 0.4), t = this.clock;
    let e = [eye[0] + shake * Math.sin(t * 13), eye[1] - this.down - 0.12 * this.leaning + shake * Math.sin(t * 17 + 1) - 0.03 * pull, eye[2] + 0.3 * this.leaning * b + 0.12 * b - 0.09 * this.jerk * b - 0.06 * pull * b];
    if (this.out && r.drop > 0) e = [e[0], e[1] - 0.25, e[2]];
    if (this.out && r.lean > 0) e = [e[0], e[1] - 0.35 * r.lean, e[2] - 0.9 * r.lean];
    return e;
  }

  get narrows() {
    return -9 * (this.held ?? 0) - 3 * clamp((this.pull ?? 0) / 400);
  }

  eyesFollow(e, dt) {
    const r = this.round, s = this.state, falls = this.hangs, fishes = falls || (this.out && r.stage === Stage.Leans && r.handsOn && r.lean > 0.02);
    if (falls !== this.fell) this.drawnTo = null;
    this.fell = falls;
    this.drawnTo = fishes ? (this.drawnTo ?? (falls ? 1 : 1.6)) - dt : null;
    if (!(this.drawnTo > 0)) return;
    if (falls) {
      s.pitch += (0.3 - s.pitch) * (1 - Math.exp(-dt * 4));
      return;
    }
    const to = this.gutterEnd().map((v, i) => v - e[i]), by = 1 - Math.exp(-dt * 3.2), aim = turnTo(s.yaw, Math.atan2(to[0], to[2]));
    s.yaw += aim * by;
    s.pitch += (Math.atan2(to[1], Math.hypot(to[0], to[2])) + 0.12 - s.pitch) * by;
  }

  figures(dt, stood) {
    const all = [this.poses(dt)];
    for (const k of this.kids) all.push(this.runs_(k, dt));
    if (this.holds || this.sat || this.out || this.round.stage === Stage.Thread || (this.round.stage === Stage.Done && this.round.since < 3 && this.had) || (this.wears && this.state.pitch < -0.25)) all.push(this.self(dt, stood));
    this.sketch.begins();
    this.lays(dt);
    this.nods(stood, dt);
    return all;
  }

  goes(f, name, dt, walked = null, back = false) {
    const acts = f.folk.act, one = acts[name];
    if (walked !== null) {
      f.phase = (f.phase ?? 0) + ((back ? -1 : 1) * walked) / (Stride * f.frame.share * f.size);
      f.does(name, f.phase * one.seconds);
      f.time = f.phase * one.seconds;
    } else {
      f.does(name);
      f.time += dt;
    }
    if (f.share < 1) {
      f.wasTime += dt;
      f.share = Math.min(1, f.share + dt / 0.35);
    }
    const now = f.folk.acts[f.now];
    f.things = 0;
    return now;
  }

  looksAt(f, to, dt, most = 1.2) {
    let yaw = 0, pitch = 0;
    if (to && f.head) {
      const d = to.map((v, i) => v - f.head[i]);
      yaw = clamp(turnTo(f.yaw, Math.atan2(d[0], d[2])), -most, most);
      pitch = clamp(Math.atan2(d[1], Math.hypot(d[0], d[2])), -0.65, 0.6);
    }
    const ease = 1 - Math.exp(-dt * 5);
    f.headYaw += (yaw - f.headYaw) * ease;
    f.headPitch += (pitch - f.headPitch) * ease;
  }

  whom() {
    const h = this.round.First;
    if (this.had) return this.body.at;
    if (h && h.id !== this.me) for (const [peer, f] of this.together.friends) if (idOf(peer) === h.id && f.at) return f.at;
    return h || !this.near ? this.body.at : this.body.at;
  }

  poses(dt) {
    const r = this.round, f = this.her, { edge, hook, spout } = this.said, S = Stage, st = r.stage, whom = this.whom(), eyes = [whom[0], whom[1] + 1.5, whom[2]], friend = r.outer >= 0, away = Math.PI;
    f.reaches = null;
    f.tilt = null;
    f.floats = false;
    this.loop = null;
    f.build = st < S.Looks || st >= S.Hooked && st <= S.Done ? this.smiling : this.grave;
    let at = this.feet(), yaw = Math.atan2(whom[0] - at[0], whom[2] - at[2]), look = eyes, name = 'standing easy', turnBy = 5;
    const water = [edge[0], edge[1] + 3 + 2 * Math.sin(this.clock * 0.4), hook[2]];
    if (friend) {
      const tied = this.outAt(true), tying = tied && st === S.Goes && r.gust.many === 0 && r.since < 4;
      at = [edge[0] - 1.35, edge[1], edge[2] + 0.55];
      yaw = Math.PI;
      if (tying) {
        const from = (this.tyingFrom ??= [...f.at]), d = unit([from[0] - tied[0], 0, from[2] - tied[2]]), by = [tied[0] + d[0] * 0.62, edge[1], tied[2] + d[2] * 0.62];
        at = lerp(lerp(from, by, soft(r.since / 0.9)), at, soft((r.since - 2.9) / 1.1));
        at[1] = edge[1];
      } else this.tyingFrom = null;
      look = st === S.Thread || st === S.Done ? eyes : this.outAt() ?? water;
      name = st === S.Slips || st === S.Hangs ? 'hands on the hips, standing' : 'standing easy';
      if (tying && r.since < 2.9) {
        yaw = Math.atan2(tied[0] - at[0], tied[2] - at[2]);
        look = [tied[0], tied[1] + 0.95, tied[2]];
        turnBy = 9;
        const w = r.since * 6, d = [Math.sin(yaw), Math.cos(yaw)];
        f.reaches = [[tied[0] - d[0] * 0.18 + d[1] * 0.17 * Math.cos(w), tied[1] + 1 + 0.05 * Math.sin(w), tied[2] - d[1] * 0.18 - d[0] * 0.17 * Math.cos(w)], [tied[0] - d[0] * 0.18 - d[1] * 0.17 * Math.cos(w), tied[1] + 1 - 0.05 * Math.sin(w), tied[2] - d[1] * 0.18 + d[0] * 0.17 * Math.cos(w)]];
      } else if ((st === S.Goes || st === S.Leans) && r.outBy > 3.6 && r.lean < 0.02 && r.low < 0.6 && r.lifts === 0) {
        this.idles = (this.idles ?? 0) + dt;
        if (this.idles > 1.5) name = 'pointing the way, standing';
        if (this.idles > 2) {
          this.says('Both hands. Fish it up.', 0.2);
          this.idles = -11;
        }
      }
      const o = this.out ? null : this.others().find((q) => q.at && idOf([...this.together.friends].find(([, p]) => p === q)[0]) === r.outer);
      if (o && st >= S.Goes && st <= S.Returns) {
        const g = o.figure, bal = 0.55, c = Math.cos(g.yaw), n = Math.sin(g.yaw);
        g.tilt = r.lean > 0.02 ? { pivot: o.at, axis: [-1, 0, 0], by: 0.72 * soft((r.lean / 0.75) * 1.25) } : r.drop > 0.3 ? { pivot: [o.at[0], o.at[1] + 1, o.at[2]], axis: [1, 0, 0], by: -0.4 } : null;
        g.reaches = r.drop > 0.3 || r.low > 0.4 || r.lean > 0.02 ? null : [[o.at[0] - c * bal, o.at[1] + 1.2, o.at[2] + n * bal], [o.at[0] + c * bal, o.at[1] + 1.2, o.at[2] - n * bal]];
      }
    }
    const chest = (up, on, side = 0) => [at[0] + Math.sin(f.yaw) * on + Math.cos(f.yaw) * side, at[1] + up * f.size, at[2] + Math.cos(f.yaw) * on - Math.sin(f.yaw) * side];
    if (st === S.Ties && !friend) {
      const u = r.since;
      look = u < 2.6 ? water : u < 6 ? chest(0.9, 0.5) : eyes;
      if (u < 5.4) yaw = away + 0.5;
      const w = u * 3.4;
      f.reaches = u > 2.2 && u < 7 ? [chest(0.98 + 0.05 * Math.sin(w), 0.22, -0.12 + 0.08 * Math.cos(w)), chest(0.98 - 0.05 * Math.sin(w), 0.22, 0.12 + 0.08 * Math.cos(w))] : null;
    } else if (st === S.Offers || st === S.Looks) {
      if (st === S.Offers) f.reaches = [null, chest(1.12, 0.48, 0.08)];
      else if (r.since > 4.4 && r.since < 6) f.reaches = [null, chest(1.0, 0.3 - 0.12 * Math.abs(Math.sin(r.since * 4)), 0.05)];
      const next = r.holders.length === 1 && r.since > 6.2 && !friend ? this.free() : null;
      if (next?.at) {
        yaw = Math.atan2(next.at[0] - at[0], next.at[2] - at[2]);
        look = [next.at[0], next.at[1] + 1.5, next.at[2]];
        const off = soft((r.since - 6.2) / 1.1), up = 0.98 + 0.14 * off, on = 0.04 + 0.44 * off;
        f.reaches = [chest(up, on, -0.21), chest(up, on, 0.21)];
        this.loop = { at: chest(up, on), yaw: f.yaw, leans: off };
        if (r.since > 7.2 && !this.offered) this.offered = this.says('Or you?', 0.1);
      }
    } else if (!friend && st >= S.Goes && st <= S.Returns) {
      const moved = f.last ? Math.abs(r.outBy - f.last) : 0, back = st === S.Returns;
      yaw = back ? 0 : away;
      look = back ? eyes : st === S.Goes ? [at[0], at[1] + 0.9, at[2] - 2.2] : water;
      const tugs = this.clock - (this.tuggedAt ?? -9) < 0.45, waist = chest(0.98, 0.1);
      if (moved > 1e-4 && dt > 0) {
        this.goes(f, 'walking', dt, moved);
        name = null;
      }
      if (r.shaken > 0 && st !== S.Rests) {
        yaw = 0;
        look = eyes;
      }
      const bal = 0.5 + 0.1 * Math.sin(this.clock * 1.7);
      if (st === S.Goes || back) f.reaches = [chest(1.12 + 0.12 * Math.sin(this.clock * 1.3), 0.1, -bal), chest(1.12 - 0.12 * Math.sin(this.clock * 1.3), 0.1, bal)];
      if (tugs || (st === S.Goes && r.Slack < 0.25 && r.word === 2)) {
        const u = this.clock - (this.tuggedAt ?? -9);
        f.reaches = [f.reaches?.[0] ?? null, chest(0.96, -0.24 + (u < 0.45 ? 0.2 * Math.sin((u / 0.45) * Math.PI) : 0), 0.2)];
        look = st === S.Goes && u > 0.45 ? eyes : look;
      }
      if (r.low > 0.4 || r.blown > 0) {
        name = r.blown > 0 ? 'arms round the knees, knees up' : 'hands on the knees, on the heels';
        f.reaches = [[at[0] + 0.14, at[1] + 0.02, at[2] - 0.32], [at[0] - 0.14, at[1] + 0.02, at[2] - 0.3]];
        look = [edge[0] - 14, at[1] + 1, at[2] - 3];
      } else if (st === S.Leans && r.shaken <= 0) {
        const u = r.lean / 0.75, by = 0.72 * soft(u * 1.25);
        f.tilt = { pivot: at, axis: [-1, 0, 0], by };
        const to = this.gutterEnd(), grip = turnedAbout(chest(1.25, 0.34), f.tilt), way = unit(to.map((v, i) => v - grip[i]));
        this.pole = { from: grip.map((v, i) => v - way[i] * 0.55), to: to.map((v, i) => v - (i === 1 ? 0.1 : 0)) };
        f.reaches = [grip.map((v, i) => v + way[i] * 0.22), grip.map((v, i) => v - way[i] * 0.2)];
        look = to;
        if (this.oneHand > 2.5) {
          const lifts = 0.06 * Math.sin(this.clock * 5);
          f.tilt = null;
          yaw = 0;
          look = eyes;
          this.pole = null;
          f.reaches = [chest(1.24 + lifts, 0.3, -0.13), chest(1.24 + lifts, 0.3, 0.13)];
        }
      } else if (st === S.Slips || st === S.Hangs) {
        if (r.drop > 0.02) {
          name = 'leaping';
          f.floats = true;
          const u = soft(r.drop);
          f.tilt = { pivot: chest(0.98, 0), axis: [1, 0, 0], by: -0.55 * u + 0.12 * Math.sin(this.clock * 2.1) };
          const w = this.waist(at, f.tilt);
          f.reaches = st === S.Hangs ? [[w[0] + 0.03, w[1] + 0.62, w[2] + 0.12], [w[0] - 0.03, w[1] + 0.4, w[2] + 0.1]] : [[w[0] + 0.5, w[1] + 0.7, w[2]], [w[0] - 0.4, w[1] + 0.8, w[2] + 0.3]];
          look = st === S.Hangs ? eyes : null;
          yaw = away + 2.4 * u;
        } else {
          f.reaches = [chest(1.0, 0.1, -0.6), chest(1.0, 0.1, 0.6)];
          look = [at[0], at[1], at[2] - 0.5];
        }
      } else if (st === S.Climbs) {
        name = 'climbing';
        f.floats = true;
        yaw = (-Math.PI / 2) * (this.falls ?? 1);
        look = null;
      } else if (st === S.Rests) {
        name = 'arms round the knees, knees up';
        yaw = 0.3;
        look = r.since > 2 ? eyes : [at[0], at[1], at[2] + 1];
      } else if (st === S.Hooked) {
        name = r.since > 2.4 ? 'hands on the hips, standing' : 'standing easy';
        const run = clamp(r.water / 34);
        yaw = r.since < 2 ? away : 0.7;
        look = run < 0.16 ? hook : [mix(120, 150, run), 9, 94.4];
      }
    } else if (st === S.Caught || st === S.Alone) {
      if (!friend) {
        if (r.drop > 0.05) {
          name = st === S.Alone ? 'climbing' : 'leaping';
          f.floats = true;
          yaw = st === S.Alone ? (-Math.PI / 2) * (this.falls ?? 1) : 0.6;
          look = st === S.Alone ? null : eyes;
          const w = [at[0], at[1] + 0.98 * f.size, at[2]];
          if (st === S.Caught) f.reaches = [[w[0], w[1] + 0.66, w[2]], [w[0], w[1] + 0.44, w[2]]];
        } else {
          const moved = f.last ? Math.abs(r.outBy - f.last) : 0;
          yaw = 0;
          look = [at[0], at[1] + 0.8, at[2] + 2];
          if (moved > 1e-4) {
            this.goes(f, 'walking', dt, moved);
            name = null;
          }
        }
      }
    } else if (st === S.Coils) {
      yaw = 0.9;
      const w = this.clock * 4.2;
      f.reaches = [chest(1.02, 0.3, -0.2), chest(0.98 + 0.24 * Math.sin(w), 0.34 + 0.1 * Math.cos(w), 0.16 + 0.12 * Math.cos(w))];
      look = r.since > 5 ? eyes : chest(0.95, 0.5);
    } else if (st === S.Stares || st === S.Tomorrow) {
      f.reaches = [chest(1.0, 0.24, -0.16), null];
      if (st === S.Tomorrow) f.over = -1;
    } else if (st === S.Sits) {
      at = [edge[0] - 1.1, edge[1], edge[2] + 0.42];
      yaw = Math.PI - 0.35;
      name = 'arms round the knees, knees up';
      look = far(whom, at) < 2.6 ? eyes : water;
    }
    if (st === S.Thread || st === S.Done) this.gives(r, f, at, (o) => ({ at, yaw, look, name } = { at, yaw, look, name, ...o }));
    f.last = r.outBy;
    if (name) this.goes(f, name, dt);
    f.at = at;
    f.yaw += turnTo(f.yaw, yaw) * (1 - Math.exp(-dt * turnBy));
    this.looksAt(f, look, dt, 1.35);
    f.mouth = this.voice.sings ? this.sings() : 0;
    return f;
  }

  sings() {
    const t = (performance.now() - this.voice.sings.from) / 1000, b = this.voice.sings.beats.find((o) => t >= o.at && t < o.at + o.seconds);
    return b ? Math.sin((Math.PI * (t - b.at)) / b.seconds) * 0.8 : 0;
  }

  along(from, street, gone) {
    let at = [from[0], from[2]], left = gone;
    this.ended = false;
    for (const to of street) {
      const d = Math.hypot(to[0] - at[0], to[1] - at[1]);
      if (left < d) {
        at = [at[0] + ((to[0] - at[0]) * left) / d, at[1] + ((to[1] - at[1]) * left) / d];
        left = 0;
        break;
      }
      left -= d;
      at = to;
      this.ended = to === street.at(-1);
    }
    const was = this.her.at[1], floor = this.solid.over(at[0], at[1], was - 0.9, was + 0.6), y = Number.isFinite(floor) ? floor : was;
    return [at[0], mix(was, y, 0.3), at[1]];
  }

  beside(whom) {
    const [ex, ey, ez] = this.said.edge;
    for (const turn of [0, 0.5, -0.5, 0.9, -0.9, 1.3, -1.3, 1.7, -1.7, 2.2, -2.2, 3.1]) {
      const a = this.state.yaw + turn, x = whom[0] + Math.sin(a) * 0.74, z = whom[2] + Math.cos(a) * 0.74, floor = this.solid.over(x, z, ey - 0.3, ey + 0.4);
      if (z > ez + 0.4 && Math.abs(floor - ey) < 0.25 && Math.abs(x - ex) < 6 && Math.hypot(x - this.said.post[0], z - this.said.post[2]) > 0.35) return [x, ey, z];
    }
    return [whom[0], ey, whom[2] + 0.74];
  }

  turnsToHer(dt) {
    const { state } = this, r = this.round;
    if (r.stage !== Stage.Thread || r.since > 3.4 || !this.comesTo || !(this.had || this.out)) return void (this.expects = null);
    if (this.expects && (Math.abs(state.yaw - this.expects[0]) > 0.004 || Math.abs(state.pitch - this.expects[1]) > 0.004)) this.refused = true;
    if (this.refused) return;
    const p = this.comesTo, to = Math.atan2(p[0] - this.body.at[0], p[2] - this.body.at[2]), by = 1 - Math.exp(-dt * 2.2 * soft(r.since / 0.8));
    state.yaw += turnTo(state.yaw, to) * by;
    state.pitch += (-0.3 - state.pitch) * by;
    this.expects = [state.yaw, state.pitch];
  }

  gives(r, f, at, put) {
    if (r.stage === Stage.Thread && r.since < 1.6 && r.outer >= 0) this.comesTo = null;
    const whom = this.whom(), s = r.stage === Stage.Done ? 1 : soft((r.since - 0.4) / 2.6), by = (this.comesTo ??= this.beside(whom)), gone = r.stage === Stage.Done ? Math.max(0, r.since - 3.2) * 0.95 : 0, street = [[122.4, 92.7], [130.8, 92.6], [135.4, 92.9]], p = gone > 0 ? this.along(by, street, gone) : lerp(at, by, s), ends = gone > 0 && this.ended, moved = f.stood ? Math.hypot(p[0] - f.stood[0], p[2] - f.stood[2]) : 0;
    f.stood = p;
    if (gone <= 0) p[1] = this.said.edge[1];
    const walks = moved > 0.002 && moved < 1, to = walks ? Math.atan2(p[0] - (f.at[0] ?? p[0]), p[2] - (f.at[2] ?? p[2])) : ends ? 0.3 : Math.atan2(whom[0] - p[0], whom[2] - p[2]);
    put({ at: p, yaw: to, look: ends ? [p[0] + 0.6, p[1] + 1.2, 94.3] : gone > 3 && gone < 5.5 || gone === 0 ? [whom[0], whom[1] + 1.5, whom[2]] : walks ? [p[0] + 3, p[1] + 1, 93.6] : [whom[0], whom[1] + 1.5, whom[2]], name: 'standing easy' });
    if (r.stage === Stage.Done && gone === 0) {
      const c = [p[0] + Math.sin(f.yaw) * 0.15, p[1] + 1.24, p[2] + Math.cos(f.yaw) * 0.15], tap = r.since > 0.7 && r.since < 2.2 ? 0.07 * Math.abs(Math.cos((r.since - 0.7) * Math.PI * 1.35)) : 0.2;
      f.reaches = [null, r.since > 0.3 && r.since < 2.6 ? [c[0] + Math.sin(f.yaw) * tap, c[1], c[2] + Math.cos(f.yaw) * tap] : null];
    }
    if (r.stage === Stage.Thread && r.since > 3 && this.wrist) {
      const w = r.since * 4.5, c = this.wrist;
      const ties = r.since < 7.4, pull = ties ? 0.09 + 0.05 * Math.sin(w * 0.5) : 0;
      const by = (side, up, on) => [c[0] + Math.cos(f.yaw) * side + Math.sin(f.yaw) * on, c[1] + up, c[2] - Math.sin(f.yaw) * side + Math.cos(f.yaw) * on];
      f.reaches = ties ? [by(-0.07, -0.04, -0.05), by(0.05 + (0.05 + pull) * (0.5 + 0.5 * Math.cos(w)), 0.05 + 0.04 * Math.sin(w) + pull * 0.5, -0.05)] : null;
      this.strand = ties && r.since > 3.5 ? [f.reaches[1], c] : null;
      if (r.since < 7.6) put({ look: c });
      if (this.had || this.out) this.wears = Math.max(this.wears, clamp((r.since - 3.6) / 3.6));
    }
    if (walks) {
      this.goes(f, 'walking', this.dt ?? 0.016, moved);
      put({ name: null });
    }
  }

  outAt(feet = false) {
    if (this.out) return [this.body.at[0], this.body.at[1] + (feet ? 0 : 1), this.body.at[2]];
    for (const [peer, f] of this.together.friends) if (idOf(peer) === this.round.outer && f.at) return [f.at[0], f.at[1] + (feet ? 0 : 1), f.at[2]];
    return null;
  }

  runs_(k, dt) {
    const r = this.round, f = k.figure, floor = (x, z, y) => {
      const v = this.solid.over(x, z, y - 1.2, y + 0.7);
      return Number.isFinite(v) ? v : y;
    }, front = 119.5 + Math.max(0, r.water - 10.8 - k.late * 2), runs = r.water > 11 && k.x < 149.4 && front > k.x - 0.5 && !this.life?.quiet;
    k.y ??= this.said.edge[1];
    if (runs) {
      const by = Math.min(2.5 * dt, Math.max(0, front - k.x + 0.4));
      k.x += by;
      k.z += (92.2 + k.late - k.z) * Math.min(1, dt);
      this.goes(f, 'chasing', dt, by * 0.55);
      f.yaw += turnTo(f.yaw, Math.PI / 2) * (1 - Math.exp(-dt * 7));
      this.looksAt(f, [k.x + 2, k.y + 1.2, 94.6], dt);
    } else {
      this.goes(f, r.water > 11 ? 'cheering, standing' : r.stage === Stage.Hangs || r.stage === Stage.Slips ? 'listening, standing' : k.late > 0.8 ? 'pointing the way, standing' : 'standing easy', dt);
      const to = r.water > 11 ? [k.x + 1, k.y + 1.4, 94.4] : [this.her.at[0], this.her.at[1] + 1, this.her.at[2]];
      f.yaw += turnTo(f.yaw, Math.atan2(to[0] - k.x, to[2] - k.z)) * (1 - Math.exp(-dt * 4));
      this.looksAt(f, to, dt);
    }
    k.y = mix(k.y, floor(k.x, k.z, k.y), 1 - Math.exp(-dt * 12));
    f.at = [k.x, k.y, k.z];
    return f;
  }

  rope() {
    const r = this.round, tip = this.waistOut(), points = [];
    const h = r.First;
    return { r, tip, h, points };
  }

  waist(at, tilt) {
    const p = [at[0], at[1] + 0.98, at[2]];
    return tilt ? turnedAbout(p, tilt) : p;
  }

  ring({ at, yaw, leans }) {
    const side = [Math.cos(yaw), 0, -Math.sin(yaw)], on = [Math.sin(yaw), 0, Math.cos(yaw)];
    return Array.from({ length: 29 }, (_, i) => {
      const a = (i / 28) * Math.PI * 2, x = 0.23 * Math.cos(a), z = 0.25 * Math.sin(a);
      return at.map((v, k) => v + side[k] * x + on[k] * z * (1 - 0.8 * leans) + (k === 1 ? z * leans : 0));
    });
  }

  get hangs() {
    return this.out && this.round.drop > 0.2 && !!this.eyeAt;
  }

  bend() {
    const { edge, top } = this.said;
    return [edge[0] + 0.17 * (this.falls ?? 1), top + 0.015, edge[2] - this.round.outBy];
  }

  waistOut() {
    const r = this.round;
    if (this.loop) return this.loop.at.map((v, i) => v - (i === 1 ? 0.25 * this.loop.leans : 0));
    if (r.outer >= 0) {
      const at = this.out ? this.body.at : this.others().find((f) => f.at && idOf([...this.together.friends].find(([, q]) => q === f)[0]) === r.outer)?.at ?? this.feet();
      if (this.hangs) return this.eyeAt.map((v, i) => v + [Math.sin(this.state.yaw) * 0.56, -0.66, Math.cos(this.state.yaw) * 0.56][i]);
      const leans = this.out && r.stage === Stage.Leans ? r.lean : 0;
      return [at[0], at[1] + (r.low > 0.5 ? 0.45 : 0.96) - 0.35 * leans, at[2] - 0.9 * leans];
    }
    const seated = r.low > 0.4 || r.blown > 0 || r.stage === Stage.Rests;
    return this.waist(this.her.at, this.her.tilt).map((v, i) => v - (i === 1 && seated ? 0.62 : 0));
  }

  grips(at, yaw, sat, leans, hands, toward) {
    const c = [at[0], at[1] + (sat ? 0.66 : 1.38) - 0.05 * leans, at[2] + 0.26 * leans], d = unit([toward[0] - c[0], clamp((toward[1] - c[1]) * 0.6, -0.4, 0.3), toward[2] - c[2]]), side = unit([d[2], 0, -d[0]]);
    return [(hands[0] ? 0.58 : 0.53) + (sat ? 0.05 : 0), (hands[1] ? 0.37 : 0.33) + (sat ? 0.05 : 0)].map((on, i) => c.map((v, k) => v + d[k] * (on + 0.06 * leans) + side[k] * (0.02 + (hands[i] ? 0 : (i ? 0.09 : -0.09))) + (k === 1 ? (hands[i] ? -0.02 : 0.05) : 0)));
  }

  reached(hands, dt, kept) {
    for (const i of [0, 1]) {
      if (hands[i] && !kept.was[i]) kept.pulls[i] = 1;
      kept.was[i] = hands[i];
      kept.pulls[i] = Math.max(0, kept.pulls[i] - dt * 2.8);
    }
    return kept.pulls.map((v) => Math.sin(soft(v) * Math.PI) * 0.22);
  }

  self(dt, stood) {
    const f = this.own, r = this.round, e = this.eyeAt ?? [stood[0], stood[1] + 1.6, stood[2]], scratch = (this.scratch ??= new Float32Array(this.folk.bones * 12)), had = [f.reaches, f.tilt, f.wrists, f.hands];
    Object.assign(f, { at: [...stood], reaches: null, tilt: null });
    f.lay(scratch, 0);
    const h = f.head, face = f.yaw, at = [stood[0] + clamp(e[0] - Math.sin(face) * (this.out ? 0.2 : 0.11) - h[0], -0.7, 0.7), stood[1] + clamp(e[1] - (this.out ? 0.12 : 0.03) - h[1], -0.6, 0), stood[2] + clamp(e[2] - Math.cos(face) * (this.out ? 0.2 : 0.11) - h[2], -0.7, 0.7)], next = this.out ? this.toHolder() : this.nextPoint(), way = Math.atan2(next[0] - at[0], next[2] - at[2]), on = this.holds || this.out;
    this.headHigh = h[1] - stood[1];
    [f.reaches, f.tilt, f.wrists, f.hands] = had;
    f.at = at;
    f.yaw += turnTo(f.yaw, on && !this.out ? way : this.state.yaw) * (1 - Math.exp(-dt * 8));
    this.goes(f, this.sat ? 'hands in the lap, on the ground' : this.low ? 'hands on the knees, on the heels' : 'standing easy', dt);
    f.share = 1;
    f.tilt = this.leaning > 0.02 && !this.sat && !this.out ? { pivot: [at[0], at[1] + 1.5, at[2]], axis: [1, 0, 0], by: 0.2 * this.leaning } : null;
    const hands = [this.hands.left, this.hands.right], kept = (this.keptHands ??= { was: [false, false], pulls: [0, 0] }), pulls = this.reached(hands, dt, kept);
    this.shows = null;
    const jerk = this.jerk * 0.09, d = unit(next.map((v, i) => v - at[i] - (i === 1 ? 1.2 : 0)));
    if (this.holds) {
      this.mineGrips = this.grips([at[0], stood[1], at[2]], f.yaw, this.sat, this.leaning, hands, next).map((p, i) => p.map((v, k) => v + d[k] * (jerk + pulls[i])));
      f.reaches = this.mineGrips.map((p, i) => (this.arms?.[i] ? p.map((v, k) => v - this.arms[i][k] * 0.12) : p));
    } else if (this.out && r.stage === Stage.Leans && r.handsOn) {
      const to = this.gutterEnd(), e = this.eyeAt ?? [at[0], at[1] + 1.5, at[2]], way_ = unit(to.map((v, i) => v - e[i])), grip = e.map((v, i) => v + way_[i] * 0.55 - (i === 1 ? 0.2 : 0));
      this.pole = { from: grip.map((v, i) => v - way_[i] * 0.4), to: to.map((v, i) => v - (i === 1 ? 0.1 : 0)) };
      f.reaches = [grip.map((v, i) => v + way_[i] * 0.2), grip];
    } else if ((r.stage === Stage.Thread ? r.since > 2.4 : r.stage === Stage.Done && r.since < 3) && (this.had || this.out)) {
      const s = this.state.yaw, up = r.stage === Stage.Done ? 1 - soft((r.since - 1.6) / 1.4) : soft((r.since - 2.4) / 1.2);
const g = [stood[0] + Math.sin(s) * 0.5 - Math.cos(s) * 0.09, stood[1] + mix(0.95, 1.36, up), stood[2] + Math.cos(s) * 0.5 + Math.sin(s) * 0.09], arm = this.arms?.[0];
      this.shows = g;
      f.reaches = [arm ? g.map((v, k) => v - arm[k] * 0.12) : g, null];
    } else if (this.hangs) {
      const from = this.waistOut(), up = unit(this.bend().map((v, i) => v - from[i]));
      f.reaches = [0.62, 0.38].map((on) => from.map((v, i) => v + up[i] * on));
      this.climbs = { from, to: this.bend() };
    } else f.reaches = this.out && this.poleAt ? [null, this.poleAt] : null;
    this.fists(f, hands, next);
    f.headYaw = clamp(turnTo(f.yaw, this.state.yaw), -1.3, 1.3);
    f.headPitch = clamp(this.state.pitch, -0.7, 0.7);
    return f;
  }

  fists(f, hands, next) {
    this.gripped = [0, 1].map((i) => {
      const wrist = f.wrists?.[i], at = (this.holds ? this.mineGrips?.[i] : i ? null : this.shows) ?? f.reaches?.[i] ?? wrist?.[1];
      if (!at || !wrist) return null;
      const hangs = this.hangs && this.climbs, on = !!f.reaches?.[i] && (this.holds || hangs || (this.out && this.round.stage === Stage.Leans)), arm = unit(at.map((v, k) => v - wrist[0][k])), rope = hangs ? unit(this.climbs.to.map((v, k) => v - this.climbs.from[k])) : this.pole && this.out && this.round.stage === Stage.Leans ? unit(this.pole.to.map((v, k) => v - this.pole.from[k])) : unit(next.map((v, k) => v - at[k]));
      return { at, arm, rope, shut: hangs ? true : on && hands[i], side: i ? -1 : 1 };
    });
    this.arms = this.gripped.map((g) => g?.arm);
  }

  toHolder() {
    const h = this.round.First;
    if (!h) return [this.said.edge[0], this.said.edge[1] + 1.2, this.said.edge[2] + 1.5];
    return [this.said.edge[0] + h.aside, this.said.edge[1] + 1.2, this.said.edge[2] + h.back];
  }

  nextPoint() {
    const r = this.round, { edge, post } = this.said;
    if (r.wound !== 0) return [post[0], post[1] + 0.55, post[2]];
    if (r.drop > 0.15) return [edge[0] + 0.16 * (this.falls ?? 1), this.said.top, edge[2] - r.outBy];
    return this.waistOut();
  }

  gutterEnd(hung = this.round.hung) {
    const { hook, swings } = this.said, d = [hook[0] - swings[0], hook[1] - swings[1], hook[2] - swings[2]], flat = Math.hypot(d[0], d[2]), long = Math.hypot(flat, d[1]), top = Math.atan2(d[1], flat), a = mix(-1.02 + 0.03 * Math.sin(this.clock * 0.9) * (1 - hung), top, hung >= 1 ? 1 : soft(hung) * 0.985);
    return [swings[0] + (d[0] / flat) * long * Math.cos(a), swings[1] + long * Math.sin(a), swings[2] + (d[2] / flat) * long * Math.cos(a)];
  }

  sagged(a, b, long, into, { steps = 26, blows = 0, hums = 0, phase = 0 } = {}) {
    const d = far(a, b), sag = Math.min(1.7, Math.sqrt(Math.max(0, ((long - d) * d * 3) / 8))), { edge, top } = this.said, t = this.clock;
    for (let i = 0; i <= steps; i++) {
      const u = i / steps, hump = 4 * u * (1 - u), p = a.map((v, k) => mix(v, b[k], u));
      p[1] -= sag * hump;
      p[0] += hump * (blows * (0.12 + sag * 0.5) + hums * Math.sin(t * 61 + phase) * 0.011);
      p[1] += hump * (hums * Math.sin(t * 53) * 0.009 + blows * 0.1 * Math.sin(t * 9 + u * 9));
      const pulse = this.clock - (this.tuggedAt ?? -9), front = 1 - pulse * 3.2;
      if (front > -0.2) p[1] += 0.09 * Math.exp(-(((u - front) / 0.09) ** 2)) * hump ** 0.3;
      if (p[2] > edge[2] - 0.05) p[1] = Math.max(p[1], edge[1] + 0.03);
      else if (Math.abs(p[0] - edge[0]) < 0.19) p[1] = Math.max(p[1], top + 0.02);
      into.push(p);
    }
  }

  coil(at, long, tint = Hemp) {
    const turns = clamp(long / 1.35, 0, 9);
    if (turns < 0.2) return null;
    const line = [];
    for (let i = 0; i <= turns * 13; i++) {
      const a = (i / 13) * Math.PI * 2, round = 0.21 + 0.035 * Math.sin(a * 0.37 + 1), k = i / 13;
      line.push([at[0] + Math.cos(a) * round + 0.03 * Math.sin(k * 2.1), at[1] + 0.02 + 0.013 * k + 0.008 * Math.sin(a * 2), at[2] + Math.sin(a) * round * 0.9]);
    }
    this.sketch.tube(line, Rope, tint, { sides: 6 });
    return line.at(-1);
  }

  lays(dt) {
    const r = this.round, k = this.sketch, { edge, post, hook, swings, top } = this.said, S = Stage, st = r.stage, end = this.gutterEnd();
    k.trough(end, swings, 0.085, Cane);
    const lip = unit(end.map((v, i) => v - swings[i]));
    k.trough(end.map((v, i) => v + lip[i] * 0.02), end.map((v, i) => v - lip[i] * 0.42), 0.13, Grey);
    const tip = this.waistOut(), seated = r.low > 0.4 || r.blown > 0 || st === S.Rests, wraps = (c, round, n, tint, yaw = 0, thick = Rope) => k.tube(Array.from({ length: n * 14 + 1 }, (_, i) => {
      const a = (i / 14) * Math.PI * 2, x = Math.cos(a) * round * 1.06, z = Math.sin(a) * round * 0.84;
      return [c[0] + x * Math.cos(yaw) + z * Math.sin(yaw), c[1] - 0.03 + (i / 14) * thick * 2, c[2] - x * Math.sin(yaw) + z * Math.cos(yaw)];
    }), thick, tint, { sides: 5 });
    const tied = st !== S.Ties || r.since > 4;
    if (this.loop) k.tube(this.ring(this.loop), Rope, Hemp, { sides: 6 });
    else if (tied && r.outer < 0 && st < S.Coils && !(st === S.Done)) wraps(this.waist(this.her.at, this.her.tilt).map((v, i) => v - (i === 1 && seated ? 0.62 : 0)), 0.152 * this.her.size, 2, Hemp, this.her.yaw);
    else if (r.outer >= 0 && !this.out && st < S.Thread) wraps(tip, 0.16, 2, Hemp);
    const heel = [edge[0] - 0.2, top - 0.14, edge[2] + 0.1];
    if ((st >= S.Goes && st <= S.Returns) || st === S.Caught || st === S.Alone) {
      const line = [heel], bends = [edge[0] - 0.2, top - 0.05, edge[2] - r.outBy], down = r.drop > 0.2, d = far(heel, down ? bends : tip);
      if (down) {
        this.sagged(heel, bends, d + (st === S.Caught || st === S.Alone ? 0 : 0.1), line, { steps: 10 });
        const long = st === S.Caught || st === S.Alone ? 0 : Math.max(0, 4.7 - r.drop) * 0.35;
        this.sagged([bends[0], bends[1], bends[2]], tip, far(bends, tip) + long, line, { steps: 10 });
      } else this.sagged(heel, tip.map((v, i) => v - (i === 1 ? 0.02 : 0)), d + 0.35 + 0.25 * Math.max(0, 4.25 - r.outBy) * 0.3, line, { steps: 16, blows: this.wind * 0.4 });
      k.tube(line, 0.007, Dark.map((v) => v * 1.5), { sides: 5 });
    }
    if (st === S.Leans && this.pole) k.tube([this.pole.from, this.pole.to], 0.017, Cane, { sides: 6, twists: false });
    else if (st < S.Hooked && r.outer < 0 && r.drop <= 0) {
      const f = this.her, h = f.hands?.[0] ?? f.at, held = far(h, f.at) < 2.2 ? h : [f.at[0], f.at[1] + 1, f.at[2]], tips = [0.1 * Math.sin(f.yaw), 1, 0.1 * Math.cos(f.yaw)], low = Math.min(0.95, held[1] - f.at[1] - 0.03);
      k.tube([held.map((v, i) => v - tips[i] * low), held.map((v, i) => v + tips[i] * (1.75 - low))], 0.015, Cane, { sides: 6, twists: false });
    }
    if (this.gripped && (this.holds || this.sat || this.out || this.wears || st === S.Thread)) for (const g of this.gripped) if (g) k.hand(g, this.own.wears[0], this.heat ?? 0);

    if (r.outer >= 0 && (st === S.Goes && (r.gust.many > 0 || r.since > 2.9) || st === S.Leans && r.lean < 0.02 || st === S.Rests) && r.low < 0.4) {
      const a = this.outAt(true) ?? this.feet(), side = this.out ? this.state.yaw : this.others().find((f) => f.at && far(f.at, a) < 0.1)?.figure.yaw ?? Math.PI, h = [a[0] - Math.cos(side) * 0.34 + Math.sin(side) * 0.3, a[1] + 1.05, a[2] + Math.sin(side) * 0.34 + Math.cos(side) * 0.3];
      if (this.out) this.poleAt = h;
      k.tube([[h[0], h[1] - 0.95, h[2]], [h[0] + 0.05, h[1] + 0.9, h[2]]], 0.015, Cane, { sides: 6, twists: false });
    } else this.poleAt = null;
    this.main(dt, tip);
    for (const f of [this.wears > 0 && this.own.hands ? this.own : null, ...this.others().filter((o) => o.rope?.[7] === 1).map((o) => o.figure)]) if (f?.hands) this.thread(f, f === this.own ? this.wears : 1);
    if (this.own.hands && st === S.Thread && !this.wears) this.thread(this.own, 0);
    if (this.strand && st === S.Thread) {
      const line = [];
      this.sagged(this.strand[0], this.strand[1], far(...this.strand) + 0.03, line, { steps: 8 });
      k.tube(line, 0.0035, Blue, { sides: 5 });
    }
    const g = this.wind, c = r.gust;
    k.puffs = c.Blows && c.front > -30 ? Array.from({ length: 9 }, (_, i) => {
      const u = (c.front + 30 + i * 6.7) / 70, s = u - Math.floor(u), x = edge[0] - 9 + ((i * 5.3) % 17) + s * 7, z = edge[2] - 1.6 - ((i * 3.1) % 7), over = clamp((c.front + 30) / 16) * clamp((44 - c.front) / 14);
      return [x, edge[1] - 6 + s * 9.5, z, 1.5 + 1.3 * s, over * Math.sin(Math.PI * s) * 0.8];
    }) : [];
  }

  thread(f, much) {
    const [elbow, hand] = f.wrists[0], e = f === this.own ? (this.gripped?.[0]?.at ?? hand) : hand, way = unit(e.map((v, i) => v - elbow[i])), w = e.map((v, i) => v - way[i] * (f === this.own ? 0.14 : 0.02)), side = unit([way[2], 0, -way[0]]), up = [way[1] * side[2] - way[2] * side[1], way[2] * side[0] - way[0] * side[2], way[0] * side[1] - way[1] * side[0]], n = Math.max(2, Math.round(40 * much));
    if (f === this.own) this.wrist = w;
    if (much <= 0) return;
    this.sketch.tube(Array.from({ length: n }, (_, i) => {
      const a = (i / 12) * Math.PI * 2;
      return w.map((v, k) => v + (side[k] * Math.cos(a) + up[k] * Math.sin(a)) * (f === this.own ? 0.0335 : 0.037) + way[k] * ((i / 12) * 0.0085 - 0.02));
    }), 0.0052, Blue, { sides: 5 });
  }

  main(dt, tip) {
    const r = this.round, k = this.sketch, S = Stage, st = r.stage, { edge, post, top } = this.said, h = r.First, hums = clamp((r.load - 40) / 260), blows = this.wind;
    if (st === S.Ties) {
      if (r.since < 2) this.coil([edge[0] + 0.5, edge[1], edge[2] + 0.75], 12);
      else {
        const line = [];
        this.sagged(tip, [edge[0] + 0.5, edge[1] + 0.14, edge[2] + 0.98], 1.9, line, { steps: 14 });
        k.tube(line, Rope, Hemp);
        this.coil([edge[0] + 0.5, edge[1], edge[2] + 0.75], 10);
      }
      return;
    }
    if (st === S.Offers) {
      const hand = this.her.reaches?.[1] ?? tip, line = [], pile = [edge[0] + 0.5, edge[1], edge[2] + 0.75], over = this.her.yaw;
      this.sagged(tip, [pile[0], pile[1] + 0.13, pile[2] + 0.2], 1.7, line, { steps: 12 });
      k.tube(line, Rope, Hemp);
      const last = this.coil(pile, 9), lifts = [];
      this.sagged(last, hand, far(last, hand) + 0.35, lifts, { steps: 12 });
      const f = [Math.sin(over), 0, Math.cos(over)];
      for (let i = 1; i <= 5; i++) lifts.push([hand[0] + f[0] * 0.05 * i, hand[1] - 0.012 * i * i, hand[2] + f[2] * 0.05 * i]);
      k.tube(lifts, Rope, Hemp);
      k.tube([lifts.at(-1), lifts.at(-1).map((v, i) => v - (i === 1 ? 0.05 : 0))], 0.027, Hemp, { sides: 6 });
      return;
    }
    if (st >= S.Coils || st === S.Thread || st === S.Done) {
      const at = st === S.Coils && r.since < 6.5 ? null : [edge[0] + 0.55, edge[1], edge[2] + 0.7];
      if (st === S.Coils || st === S.Stares || st === S.Tomorrow) {
        const c = this.her.reaches?.[0] ?? tip, much = st === S.Coils ? clamp(r.since / 6.5) : 1, n = Math.round(1 + 6 * much);
        for (let i = 0; i < n; i++) k.tube(Array.from({ length: 17 }, (_, q) => {
          const a = (q / 16) * Math.PI * 2;
          return [c[0] + Math.sin(a) * (0.12 + 0.006 * i) + 0.008 * i, c[1] - 0.24 + Math.cos(a) * 0.25, c[2] + 0.012 * i + 0.03 * Math.sin(a + i)];
        }), Rope, Hemp, { sides: 5 });
        if (much < 1) this.coil([edge[0] + 0.5, edge[1], edge[2] + 0.9], 9 * (1 - much));
      } else if (at) this.coil(at, 12);
      return;
    }
    const line = [];
    if (!h || r.lies) {
      const lies = [edge[0] + 0.3, edge[1] + 0.03, edge[2] + 0.5];
      if (r.drop > 0.15) {
        line.push(tip);
        this.sagged(tip, [edge[0] + 0.17 * (this.falls ?? 1), top, edge[2] - r.outBy], far(tip, [edge[0] + 0.17 * (this.falls ?? 1), top, edge[2] - r.outBy]) + 0.3, line, { steps: 8 });
        this.sagged([edge[0] + 0.17 * (this.falls ?? 1), top, edge[2] - r.outBy], lies, far(tip, lies) + 0.2, line, { steps: 12 });
      } else this.sagged(tip, lies, far(tip, lies) + 0.5, line, { blows });
      k.tube(line, Rope, Hemp);
      if (st !== S.Caught && st !== S.Alone) this.coil([edge[0] + 0.45, edge[1], edge[2] + 0.75], 7);
      return;
    }
    const grips = this.gripsOf(h), front = grips[0], slack = Math.max(0, r.Slack);
    if (r.drop > 0.15) {
      const bends = this.bend();
      this.sagged(tip, bends, far(tip, bends) + 0.02, line, { steps: 8, hums });
      this.sagged(bends, this.towards(front, line), far(bends, front) + slack, line, { steps: 16, hums, blows: blows * 0.3 });
    } else this.sagged(tip, this.towards(front, line), far(tip, front) + slack, line, { hums, blows: blows * (0.3 + slack) });
    if (r.wound !== 0) {
      const from = line.at(-1), a0 = Math.atan2(from[2] - post[2], from[0] - post[0]) + (r.wound > 0 ? 0.3 : -0.3), n = Math.max(6, Math.round(Math.abs(r.wound) * 5)), out = [];
      const last = line.pop();
      for (let i = 0; i <= n; i++) {
        const a = a0 + r.wound * (i / n);
        out.push([post[0] + Math.cos(a) * Wound, post[1] + 0.52 + 0.02 * (Math.abs(r.wound) / 6.28) * (i / n) * 6, post[2] + Math.sin(a) * Wound]);
      }
      line.push(...out);
      this.sagged(out.at(-1), front, far(out.at(-1), front) + 0.01, line, { steps: 6, hums });
      if (!last) return;
    }
    line.push(front, grips[1]);
    let at = grips[1], left = Math.max(0, 15 - r.paid);
    for (const o of r.holders) {
      if (o === h || o.Closed === 0) continue;
      const g = this.gripsOf(o);
      this.sagged(at, g[0], far(at, g[0]) + 0.05, line, { steps: 8, hums: hums * 0.5 });
      line.push(g[1]);
      at = g[1];
    }
    const yaw = this.behind ?? 0, pile = [at[0] - 0.32, edge[1], Math.max(edge[2] + 0.5, at[2] + 0.3)];
    this.pileAt = this.pileAt && far(this.pileAt, pile) < 1.6 ? this.pileAt : pile;
    const floor = this.solid.over(this.pileAt[0], this.pileAt[2], edge[1] - 0.4, edge[1] + 0.4);
    this.pileAt[1] = Number.isFinite(floor) ? floor : edge[1];
    if (left > 0.3) this.sagged(at, [this.pileAt[0] + 0.2, this.pileAt[1] + 0.04 + 0.013 * (left / 1.35), this.pileAt[2]], far(at, this.pileAt) + 0.35, line, { steps: 10 });
    k.tube(line, Rope, Hemp);
    this.coil(this.pileAt, left);
    if (yaw > 9) return;
  }

  towards(front) {
    const r = this.round, { post } = this.said;
    if (r.wound === 0) return front;
    return [post[0] + (r.wound > 0 ? -1 : 1) * Wound, post[1] + 0.52, post[2] - 0.02];
  }

  gripsOf(h) {
    if (h.id === this.me && this.mineGrips) return this.mineGrips;
    const { edge } = this.said, f = this.others().find((o) => o.at && idOf([...this.together.friends].find(([, q]) => q === o)[0]) === h.id), at = f?.at ?? [edge[0] + h.aside, edge[1], edge[2] + h.back], sat = h.sits, g = this.grips(at, 0, sat, h.leans ? 1 : 0, [h.left, h.right], this.nextPoint());
    if (f) {
      f.figure.reaches = g;
      f.figure.tilt = h.leans && !sat ? { pivot: at, axis: [1, 0, 0], by: 0.2 } : null;
    }
    return g;
  }

  nods(stood, dt) {
    const all = this.life?.all ?? [], done = this.wears >= 1 && this.round.stage !== Stage.Thread;
    for (const f of this.others()) if (f.figure.reaches && !(this.round.outer === idOf([...this.together.friends].find(([, q]) => q === f)[0]) && this.round.stage < Stage.Thread) && !this.round.holders.some((h) => h.id === idOf([...this.together.friends].find(([, q]) => q === f)[0]))) Object.assign(f.figure, { reaches: null, tilt: null });
    const falls = this.round.stage === Stage.Slips || this.round.stage === Stage.Hangs || this.round.stage === Stage.Climbs;
    if (falls || this.fell) for (const v of all) if (far(v.last ?? v.stands, this.said.edge) < 24) v.eyes = falls ? [this.said.edge[0], this.said.edge[1], this.said.edge[2] - 4] : undefined;
    this.fell = falls;
    if (!done) return;
    for (const v of all) {
      const at = v.last ?? v.stands, n = this.nodded.get(v);
      if (n !== undefined && n.t < 3) {
        n.t += dt;
        const act = v.kind === 'sit' ? 'nodding, on a seat' : 'nodding, standing', one = v.figure.folk.act[act], left = one.seconds - n.t;
        if (left > 0 && v.kind !== 'floor') Object.assign(v.figure, { over: one.i, overTime: n.t, overShare: clamp(Math.min(n.t / 0.3, left / 0.3)) });
        else if (v.figure.over === one.i) Object.assign(v.figure, { over: -1, overShare: 0 });
        v.eyes = [stood[0], stood[1] + 1.5, stood[2]];
        if (n.t >= 3) v.eyes = undefined;
      } else if (n === undefined && far(at, stood) < 5) this.nodded.set(v, { t: 0 });
      else if (n !== undefined && far(at, stood) > 14) this.nodded.delete(v);
    }
  }
}

export const ropeAt = (town) => !!town.facts.peak?.rope, gustOf = () => RidgeGust$.fresh();
