// A villager with a mind: one of the people the town already has (walk-page's life.js), who turns to whoever comes to them, listens, speaks, points, sits up, walks over to a thing and works at it, and goes back to what they did. How they do it is given from outside (`manner`, minds/regard.js): whom they know they notice from some way off, whom they rely on they come to meet, and whoever wronged them gets a shoulder and their back, and they go on with their work. Nothing here decides what they do; the villager is given back as they were when it is over.
import { Who } from './friends.js';
import { around, flatFar, Walker } from './walker.js';

const Postures = { sit: 'on a seat', floor: 'on the ground' }, Pace = 1.15, Ponders = 2, Shoulder = 1.1, Elsewhere = 0.5, Back = 2.5, Notices = 5, Steps = 3, Again = 60e3;
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v);

export class Soul {
  constructor(voyage, place, v, person) {
    Object.assign(this, { voyage, place, v, person, was: { p: v.p, kind: v.kind, turn: v.turn, stands: v.stands }, minds: false, speaksFor: 0, thinks: 0, looks: null, gesture: null, job: null, manner: null, noticed: 0 });
    v.mind = person.id;
  }

  get at() {
    return this.v.last ?? this.v.stands;
  }

  get friend() {
    return this.v;
  }

  get here() {
    return this.voyage.key === this.place.key && !!this.v.last;
  }

  far(player) {
    return this.here ? flatFar(this.at, player) : Infinity;
  }

  away(player) {
    return this.voyage.key === this.place.key ? flatFar(this.at, player) : Infinity;
  }

  busy() {
    return !!this.job;
  }

  pointsAt(yaw, seconds = 2.8) {
    this.looks = { yaw, for: seconds + 1 };
    this.over('pointing the way, standing', seconds);
  }

  looksAlong(yaw, seconds = 4) {
    this.looks = { yaw, for: seconds };
  }

  toward(at) {
    return Math.atan2(at[0] - this.at[0], at.at(-1) - this.at[2]);
  }

  over(name, seconds = null) {
    const act = this.v.figure.folk.act[name];
    if (act) this.gesture = { i: act.i, t: 0, for: seconds ?? act.seconds };
  }

  goes(at, works, seconds, then, more = {}) {
    this.job = { at, works, for: seconds, then, there: false, gone: 0, ...more };
    this.walker ??= new Walker(this.place, [this.at[0], this.at[2]], this.v.figure.yaw);
  }

  puts(name) {
    const { v } = this;
    if (v.p.a?.[0] === name && v.p.a.length === 1) return;
    v.p = { ...this.was.p, a: [name] };
    v.beat = -1;
  }

  back() {
    const { v, was } = this;
    if (v.p === was.p) return;
    Object.assign(v, { p: was.p, beat: -1, eyes: undefined });
    if (!this.job) Object.assign(v, { kind: was.kind, turn: was.turn });
  }

  step(dt, player, eyes) {
    const { v } = this;
    if (!v.last) return;
    this.speaksFor -= dt;
    if (this.looks && (this.looks.for -= dt) < 0) this.looks = null;
    this.waves(dt);
    if (this.job && (!this.minds || this.job.shows)) return this.works(dt);
    if (this.manner?.turns && (this.minds || this.speaksFor > 0) && !Postures[v.kind] && !(this.looks && Math.abs(around(this.looks.yaw - this.toward(player))) > Elsewhere)) return this.coldly(player, eyes);
    if (this.minds) this.noticed = 0;
    if (!this.minds && this.speaksFor <= 0 && !this.looks && this.notices(dt, player)) return this.greets(player, eyes);
    if (!this.minds && this.speaksFor <= 0 && !this.looks) {
      if (this.walker && flatFar(this.at, this.was.stands) > 0.6) return void (this.job = { at: this.was.stands, there: false, gone: 0, home: true, quick: 1 });
      return this.back();
    }
    const seated = Postures[v.kind], aside = this.looks?.yaw ?? this.toward(player);
    if (!seated && v.kind !== 'stand' && v.kind !== 'keep') v.kind = 'stand';
    if (!seated) v.turn = aside;
    v.eyes = this.looks ? [this.at[0] + Math.sin(aside) * 20, this.at[1] + 2.4, this.at[2] + Math.cos(aside) * 20] : eyes;
    this.puts(this.speaksFor > 0 ? `talking, ${seated ?? 'standing'}` : this.thinks > 0 ? this.ponders(seated ?? 'standing') : seated ? `hands in the lap, ${seated}` : 'listening, standing');
  }

  coldly(player, eyes) {
    const { v, was } = this, says = this.speaksFor > 0;
    v.kind = 'stand';
    v.turn = this.toward(player) + (says ? Shoulder : Back);
    v.eyes = says ? eyes : undefined;
    if (says) return this.puts('talking, standing');
    if (v.p !== was.p) Object.assign(v, { p: was.p, beat: -1 });
  }

  notices(dt, player) {
    const within = this.manner?.notices ?? 0, far = flatFar(this.at, player);
    if (!within || far > within + 3) this.noticed = 0;
    if (!within || (far > within && !this.noticed)) return false;
    this.noticed += dt;
    return this.noticed < Notices;
  }

  greets(player, eyes) {
    const { v, manner: { comes } } = this, far = flatFar(this.at, player), seated = Postures[v.kind];
    v.eyes = eyes;
    if (seated) return;
    v.kind = 'stand';
    v.turn = this.toward(player);
    this.puts('listening, standing');
    if (!comes || far < comes + 1 || this.hasCome > performance.now() - Again) return;
    this.hasCome = performance.now();
    const step = Math.min(Steps, far - comes), yaw = this.toward(player);
    this.goes([this.at[0] + Math.sin(yaw) * step, this.at[2] + Math.cos(yaw) * step], 'listening, standing', 7, () => {}, { does: 'greets', quick: 1.1, faces: player });
  }

  ponders(how) {
    const { act } = this.v.figure.folk, name = this.person.thinks[this.thinks < Ponders ? 0 : 1];
    return [`${name}, ${how}`, `chin in hand, ${how}`, 'listening, standing'].find((n) => act[n]);
  }

  waves(dt) {
    const g = this.gesture, f = this.v.figure;
    if (!g) return;
    g.t += dt;
    const left = g.for - g.t;
    Object.assign(f, left > 0 ? { over: g.i, overTime: g.t, overShare: soft(Math.min(g.t, left) / 0.3) } : { over: -1, overShare: 0 });
    if (left <= 0) this.gesture = null;
  }

  works(dt) {
    const { v, walker: w, job: j } = this;
    v.kind = 'stand';
    v.eyes = undefined;
    j.gone += dt;
    if (!j.there) {
      this.puts('standing easy');
      const there = w.walks([j.at[0], j.at.at(-1)], Pace * (j.quick ?? 1.35), dt, 0.5) || j.gone > 60;
      v.stands = [...w.at];
      v.turn = w.yaw;
      if (!there) return;
      Object.assign(j, { there: true, gone: 0 });
      if (j.home) return this.rests();
      j.then?.();
      return;
    }
    w.stands(dt);
    if (j.faces) v.turn = this.toward(j.faces);
    this.puts(j.works);
    if (j.gone < j.for) return;
    if (j.next) return j.next();
    this.job = { at: this.was.stands, there: false, gone: 0, home: true, quick: 1 };
  }

  rests() {
    const { v, was } = this;
    this.job = null;
    Object.assign(v, { stands: was.stands, kind: was.kind, turn: was.turn, p: was.p, beat: -1 });
  }

  wearsYours(who) {
    const { look } = Who[who], { figure: f } = this.v, wears = f.wears.map((c) => c);
    wears.even = f.wears.even;
    wears[5] = wears[6] = look;
    f.wears = wears;
    this.place.drawn.crowd?.leaves(f);
  }
}
