// A pair of hands more: one person of the game's own who is, for all the rest of the page, a friend like any other. One page keeps them and moves them; the others are told where they stand and what they do, and show the same (keeping.js). Each moment this says of them what a friend's page would say (where they stand, which end of the mast, whether they haul, steer, row, reach into the water), so that whatever needs two works as it does with two. What they set out to do is a job, begun by a deed and carried on here to its end; nothing here decides which.
import { Mate } from './mates.js';
import { Figure } from './people.js';
import { Heap, Hook, Posts } from './caps.js';
import { Bellows } from './furnacespots.js';
import { standsAt } from './saltspots.js';
import { Deck$, LampLine$, LongMast$, SaltSaw$ } from './crew.js';
import { Gestures } from './folk.js';
import { Motion, Who } from './friends.js';
import { around, flatFar, Walker } from './walker.js';

export const Key = 'of the game', KeyKas = 'of the game, kas', isOwn = (k) => String(k).startsWith(Key), Seats = { home: { at: [1320.9, 871.6], yaw: 1.9 }, caps: { at: [300.6, 131.4], yaw: 0.3 }, mountain: { at: [448.4, 296], yaw: 2.4 }, salt: { at: [236.8, 69.4], yaw: 2.2 } }, AtTheMast = { home: { at: [1324.6, 853.9], yaw: 1.1 } }, SeaSteps = ['back', 'beats', 'ducks', 'ahead', 'trims'];
const Pace = 1.35, Runs = 3.4, Follows = 2.6, Turns = 6, Beside = 1.7, Tells = 0.06, HoldsFor = 9, HaulsFor = 40, ComesHome = 240, Boards = 2.5, Shoves = 0.95, Glowing = 0.92, AtBellows = [Bellows[0] - 0.1, Bellows[1] - 1.2], LandsFrom = 21, PassedAt = 60, Low = -0.3, Docks = { home: { foot: [1322.4, 872.6], within: (x) => x > 1323.4, high: 0.7 }, caps: { foot: [299.8, 134.4], within: (_, z) => z < 131, high: 1.2 }, mountain: { foot: [450, 303.4], within: (_, z) => z < 300, high: 1.2 }, salt: { foot: [238, 70], within: (_, z) => z < 66, high: 1.2 } }, Whole = LongMast$.Long + LongMast$.InHand * 2, Level = 0.02, xy = ([x, z]) => ({ x, y: z }), flat = ({ x, y }) => [x, y], ends = (e) => e.flat().map((v) => Math.round((v - 1000) * 100));

export class Hand {
  constructor(voyage, person, said, happens, { is = 0, key = Key, seats = Seats, colours = [4, 6] } = {}) {
    Object.assign(this, { voyage, person, said, happens, is, key_: key, seats, colours, me: 2 ** 31 - 2 - is, n: person.n, i: -1 - is, job: null, with: 0, on: null, raft: 0, local: [0, Level, 0], sits: true, waves: 0, told: -9, steers: false, rows: false, pulls: 0, points: null, looks: null, shy: false, lampHas: 0, strokes: 0, sawn: 0, home: 'home', key: 'home-village', walker: null, mine: false, term: 0, age: 0, heard: null, act: [0, 0], out: false, ducks: 0, atSea: 0, nth: 0, stoodStill: 0 });
  }

  get who() {
    return (this.whoIs ??= this.voyage.page.state.who === this.colours[0] ? this.colours[1] : this.colours[0]);
  }

  get comes() {
    return this.with === this.voyage.me;
  }

  set comes(on) {
    if (on) this.with = this.voyage.me;
    else if (this.comes) this.with = 0;
  }

  get taken() {
    return !!this.with && !this.comes && !!this.voyage.minds.keeping?.others().some((o) => o.me === this.with);
  }

  get hasHer() {
    return this.steers || !!this.rows;
  }

  get friend() {
    return this.voyage.page.together.friends.get(this.key_) ?? null;
  }

  get place() {
    const p = this.voyage.places[this.key];
    return p?.drawn && p.solid ? p : null;
  }

  get here() {
    return !this.on && this.voyage.key === this.key;
  }

  get seat() {
    return this.seats[this.home] ?? this.seats.home;
  }

  get spot() {
    return this.on ? this.friend?.at : ((this.mine ? this.walker?.at : this.heard?.at) ?? null);
  }

  get player() {
    const { voyage: v } = this;
    return v.on ? v.feet() : v.page.body().at;
  }

  far() {
    const at = this.spot;
    return at && (this.on || this.here) ? flatFar(at, this.player) : Infinity;
  }

  busy() {
    return !!this.job && this.job.does !== 'walk';
  }

  does(does, more = {}) {
    this.lets();
    this.job = { does, for: 0, ...more };
    this.sits = false;
  }

  lets() {
    Object.assign(this, { job: null, steers: false, rows: false, lampHas: 0 });
  }

  sit() {
    this.lets();
    this.sits = true;
  }

  pointsAt(yaw, seconds = 2.8) {
    this.points = { yaw, n: (this.points?.n ?? 0) + 1, for: seconds };
    this.looks = { yaw, for: seconds + 1 };
  }

  looksAlong(yaw, seconds = 4) {
    this.looks = { yaw, for: seconds };
  }

  toward(at) {
    const own = this.spot ?? [0, 0, 0];
    return Math.atan2(at[0] - own[0], at.at(-1) - own.at(-1));
  }

  get ready() {
    return !!(this.on || this.walker || this.heard);
  }

  get talker() {
    const m = this.voyage.minds, by = m.talkerTo(this.person.id) ?? m.comerTo(this.person.id);
    return by && Math.hypot(by[0] - (this.spot?.[0] ?? 1e9), by.at(-1) - this.spot.at(-1)) < Turns ? by : null;
  }

  keeps(term, by) {
    const { heard: h } = this;
    Object.assign(this, { mine: true, term, age: 0, with: by, heard: null, walker: null });
    if (!h) return;
    Object.assign(this, { on: h.raft ? 'raft' : null, raft: h.raft, local: h.raft ? [h.at[0], Level, h.at[2]] : this.local, yaw: h.raft ? h.yaw : 0, lands: h.raft ? null : { at: h.at, yaw: h.yaw }, home: h.home_, key: h.key_, lampHas: 0, steers: false, rows: false, pulls: 0, job: h.raft && ['steer', 'row'].includes(h.job) ? { does: h.job, for: 0, to: h.to_ } : null });
  }

  isTold(h) {
    const m = this.voyage.minds, was = this.heard;
    Object.assign(h, { home_: m.placeAt(h.home), key_: m.townOf(m.placeAt(h.place)), to_: m.placeAt(h.to) });
    if (this.mine || was?.me !== h.me) {
      if (this.friend) this.friend.motion = new Motion();
      this.toldAs = null;
    }
    Object.assign(this, { mine: false, heard: h, term: h.term, walker: null, job: h.job ? { does: h.job, to: h.to_, hauls: h.hauls, for: 0 } : null, on: h.raft ? 'raft' : null, raft: h.raft, local: h.raft ? h.at : this.local, sits: h.sits, with: h.with, whoIs: h.who, band: h.band < 0 ? null : Who[h.band].look, bandOf: h.band, home: h.home_, key: h.key_, steers: h.steers, rows: h.rows, pulls: h.pulls, strokes: h.strokes, lampHas: h.lamp, ducks: h.ducks ? 0.2 : 0 });
  }

  state() {
    if (!this.mine) return this.heard;
    const { voyage: v } = this, m = v.minds, now = performance.now() / 1000;
    return { is: this.is, term: this.term, age: this.age, s: now, place: m.indexAt(m.keyOf(this.on ? v.key : this.key) ?? 'home'), home: m.indexAt(this.home), raft: this.on ? v.raft : 0, at: this.on ? this.local : (this.walker?.at ?? this.lands?.at ?? [this.seat.at[0], 1, this.seat.at[1]]), yaw: (this.on ? this.yaw : (this.walker?.yaw ?? this.seat.yaw)) ?? 0, sits: this.sits, with: this.with, who: this.who, band: this.bandOf ?? -1, waves: this.waves, pulls: this.pulls, job: this.job?.does ?? null, to: m.indexAt(this.job?.to && typeof this.job.to === 'string' ? this.job.to : 'home'), hauls: !!this.job?.hauls, lamp: this.lampHas, strokes: this.strokes, ducks: this.ducks > 0, steers: this.steers, rows: this.rows || null, points: [this.points?.n ?? 0, this.points ? around(this.points.yaw - (this.on ? v.pose.yaw : 0)) : 0], act: this.act, mast: this.job?.holds && v.mast ? [v.mast.round, this.job.end, v.mast.stamp, ...ends(v.mast.ends)] : null, saw: [this.job?.does === 'saw' && this.job.holds ? this.job.end : 0, this.sawn, Math.round((this.job?.cut ?? 0) * 100)] };
  }

  step(dt) {
    const { voyage: v } = this;
    if (!this.mine) {
      if (!this.heard || !(this.on ? v.poseOf(this.raft) : v.key === this.key)) return this.isGone();
      return this.tells();
    }
    this.ducks = Math.max(0, this.ducks - dt);
    this.speaksFor = Math.max(0, (this.speaksFor ?? 0) - dt);
    this.goesHome(dt);
    if (this.on) this.aboard(dt);
    else if (this.place && this.here) this.ashore(dt);
    for (const k of ['points', 'looks']) if (this[k] && (this[k].for -= dt) < 0) this[k] = k === 'points' ? { ...this[k], for: 0 } : null;
    if (this.job) this.job.for += dt;
    if (this.on) this.raft = v.raft;
    if (!(this.on ? v.touched && v.pose : this.here && this.walker)) return this.isGone();
    this.tells();
  }

  goesHome(dt) {
    const { voyage: v } = this, town = 'home-village', left = globalThis.walkSite?.isCommon && !this.with && !this.on && this.key !== town && v.key !== this.key && !v.minds.keeping.others().some((o) => o.place === this.key && o.on !== 'raft');
    this.alone = left ? (this.alone ?? 0) + dt : 0;
    if (this.alone > ComesHome) Object.assign(this, { alone: 0, home: 'home', key: town, lands: null, walker: null, job: null, sits: true });
  }

  isGone() {
    const { together } = this.voyage.page;
    if (together.friends.has(this.key_)) {
      together.friends.delete(this.key_);
      this.voyage.others.delete(this.key_);
    }
    this.made = null;
  }

  ashore(dt) {
    const { voyage: v, place } = this;
    if (this.walker?.place !== place) {
      const { at, yaw } = this.lands ?? this.seat;
      this.walker = new Walker(place, [at[0], at.at(-1)], yaw);
      this.lands = null;
    }
    if (['steer', 'row'].includes(this.job?.does) || (this.comes && v.on === 'raft' && this.job?.does === 'walk')) this.lets();
    if (this.climbsOut(dt)) return;
    const { walker: w, job } = this;
    if (job && this[`${job.does}s_`]) return this[`${job.does}s_`](dt, job);
    if (this.comes && (v.on !== 'sea')) return this.follows(dt);
    if (!this.comes && !this.sits && !job && !this.talker) {
      if (!w.walks(this.seat.at, Pace, dt, 0.4)) return;
      w.turns(this.seat.yaw, dt, 4);
      if (Math.abs(around(this.seat.yaw - w.yaw)) < 0.12) this.sits = true;
      return;
    }
    w.stands(dt);
    const cold = this.talker && this.manner?.turns;
    if (cold && !this.comes) this.sits = false;
    if (this.looks && !(cold && Math.abs(around(this.looks.yaw - this.toward(this.talker))) < 0.5)) w.turns(this.looks.yaw, dt, 3);
    else if (cold) w.turns(this.toward(this.talker) + (this.speaksFor > 0 ? 1.1 : 2.5), dt, 3);
    else if (this.talker && !this.sits) w.turns(this.toward(this.talker), dt, 3);
    else if (this.sits && !this.talker) w.turns(this.seat.yaw, dt, 1);
  }

  follows(dt) {
    const { voyage: v, walker: w } = this;
    if (v.on === 'raft') return this.goesAboard(dt);
    this.toBoard = 0;
    const at = this.player, far = flatFar(at, w.at);
    if (far > 45 && !this.friend?.figure.inView) return this.catchesUp();
    const beside = Beside + (this.manner?.beside ?? 0);
    this.going = far > (this.going ? beside + 0.3 : Follows + beside - Beside);
    if (this.going) {
      this.sits = false;
      const by = [w.at[0] - at[0], w.at[2] - at[2]], l = Math.hypot(...by) || 1;
      return void w.walks([at[0] + (by[0] / l) * beside * 0.8, at[2] + (by[1] / l) * beside * 0.8], far > 6 ? Runs : Pace * 1.05, dt, 0.4);
    }
    w.stands(dt);
    w.turns(this.looks?.yaw ?? this.toward(at), dt, 3);
  }

  catchesUp() {
    const at = this.player, { yaw } = this.voyage.page.state;
    this.walker.puts([at[0] - Math.sin(yaw) * 5, at[1] + 0.3, at[2] - Math.cos(yaw) * 5]);
  }

  goesAboard(dt) {
    const { voyage: v, walker: w } = this, local = v.pose.in(w.at), on = [Math.max(-0.9, Math.min(0.9, local[0])), 0, Math.max(-1.6, Math.min(1.6, local[2]))], to = v.pose.out(on);
    this.sits = false;
    if (v.isFull) {
      this.comes = false;
      return this.happens('left');
    }
    this.toBoard = (this.toBoard ?? 0) + dt;
    const far = Math.hypot(v.row[0] - this.world(w.at)[0], v.row[2] - this.world(w.at)[1]);
    if (flatFar(to, w.at) < Boards || (this.toBoard > 22 && far < 12)) return this.boards();
    if (!v.tied && far > 26) {
      this.comes = false;
      return this.happens('left');
    }
    w.walks(this.via([to[0], to[2]]), flatFar(to, w.at) > 5 ? Runs : Pace, dt, 0.5);
  }

  world(at) {
    return this.voyage.frames[this.key].world(at[0], at[2]);
  }

  boards() {
    const { voyage: v } = this, { x, y: z } = v.aboard.Free();
    this.lets();
    Object.assign(this, { on: 'raft', local: [x, Level, z], sits: false, yaw: 0, comes: true, toBoard: 0 });
    this.happens('aboard');
  }

  stepsOff() {
    const { voyage: v } = this, body = v.page.body(), at = v.pose.out(this.local), way = [body.at[0] - at[0], body.at[2] - at[2]], l = Math.hypot(...way) || 1;
    this.lets();
    const on = v.ledge(v.pose.out([Math.max(-1, Math.min(1, v.pose.in(body.at)[0])), Level, Math.max(-1.8, Math.min(1.8, v.pose.in(body.at)[2]))]), way[0] / l, way[1] / l) ?? this.stoodAt ?? body.at;
    Object.assign(this, { on: null, key: v.key, home: v.minds.keyOf(v.key), lands: { at: [...on], yaw: Math.atan2(...way) }, walker: null, sits: false });
    v.moors();
  }

  aboard(dt) {
    const { voyage: v, job } = this;
    if (!v.pose) return;
    if (!v.on && v.page.body().stands) {
      this.stoodAt ??= [...v.page.body().at];
      this.leaves = (this.leaves ?? 0) + dt;
      if (this.leaves > 0.9) {
        this.leaves = 0;
        this.stepsOff();
        this.stoodAt = null;
      }
      return;
    }
    this.leaves = 0;
    this.stoodAt = null;
    const swims = v.on === 'sea' ? v.pose.in(v.feet()) : null;
    if (swims && Deck$.StillHolds(xy([swims[0], swims[2]]))) return this.reachesFor(swims, dt);
    if (this.pulls) {
      this.pulls = 0;
      if (v.on === 'raft') this.happens('pulled');
      Object.assign(this, { job: this.resumes ?? null, resumes: null });
    }
    if (job?.does === 'steer') return this.steers_(dt, job);
    if (job?.does === 'row') return this.rows_(dt, job);
    this.catches();
    this.givesRoom(dt);
    this.passesTime(dt);
    this.yaw += around((this.looks ? this.looks.yaw - v.pose.yaw : this.talker ? this.towardPlayer() : this.sits ? 0.5 : 0) - this.yaw) * (1 - Math.exp(-dt * 3));
  }

  passesTime(dt) {
    const { voyage: v } = this, going = Math.hypot(v.row[7], v.row[9]) > 0.8 && !v.tied;
    this.atSea = going && !this.talker && !this.looks ? this.atSea + dt : 0;
    if (this.atSea < 7 + (this.nth % 3) * 2.5) return;
    this.atSea = 0;
    const what = SeaSteps[this.nth++ % SeaSteps.length];
    this.seaStep(this.steers && ['beats', 'trims'].includes(what) ? 'back' : what);
  }

  seaStep(what) {
    const { voyage: v } = this, m = v.minds, away = (key) => {
      const [x, z] = v.frame.here(...v.headOf(m.townOf(key))), at = this.spot ?? v.pose.at;
      return Math.atan2(x - at[0], z - at[2]);
    };
    if (what === 'back') this.looksAlong(away(v.dockFar > 60 && m.heads() !== 'home' ? 'home' : 'caps'), 4.5);
    else if (what === 'ahead') {
      const o = [...v.drift.all.values()].find((d) => d.is === 0 && Math.hypot(d.v[0] / 100 - v.row[0], d.v[1] / 100 - v.row[2]) < 40), [x, z] = o ? v.frame.here(o.v[0] / 100, o.v[1] / 100) : [0, 0], at = this.spot ?? v.pose.at;
      this.pointsAt(o ? Math.atan2(x - at[0], z - at[2]) : away(m.heads()));
    } else if (what === 'beats') {
      this.sits = true;
      this.acts('clapping, on a seat');
    } else if (what === 'ducks') Object.assign(this, { ducks: 2.6, sits: !this.steers });
    else if (!v.bare && !v.sailDown) {
      Object.assign(this, { sits: false, looks: { yaw: v.pose.yaw, for: 3 } });
      this.acts('hauling');
    }
    this.did = what;
  }

  acts(name) {
    const i = Gestures.indexOf(name);
    if (i > 0) this.act = [this.act[0] + 1, i];
  }

  givesRoom(dt) {
    const { voyage: v } = this, near = Math.hypot(v.local[0] - this.local[0], v.local[2] - this.local[2]) < 0.7, aft = this.local[2] < 0.1;
    if (v.on !== 'raft') return;
    const to = !(near || aft) ? v.aboard.MakesRoom(this.me, xy([this.local[0], this.local[2]]), false, dt) : Deck$.StepsTo(xy([this.local[0], this.local[2]]), xy(v.works || v.local[0] > 0 ? [-0.85, 0.7] : [0.85, 0.55]), dt * 0.4);
    this.local = [to.x, Level, to.y];
  }

  towardPlayer() {
    const { voyage: v, talker } = this, local = talker && talker !== this.player ? v.pose.in(talker) : v.local;
    return Math.atan2(local[0] - this.local[0], local[2] - this.local[2]);
  }

  reachesFor(swims, dt) {
    const { voyage: v } = this, to = Deck$.StepsTo(xy([this.local[0], this.local[2]]), xy([swims[0], swims[2]]), dt);
    if (this.job) this.resumes = this.job;
    this.lets();
    Object.assign(this, { local: [to.x, Level, to.y], sits: false, pulls: v.me, yaw: Math.atan2(swims[0] - to.x, swims[2] - to.y) });
  }

  catches() {
    const { drift } = this.voyage;
    for (const o of drift.all.values()) if (o.is === 4 && o.v[3] === this.me && o.since > 0.9) {
      drift.sets(o.k, 2, this.me);
      this.happens('given', { k: o.k });
    }
  }

  course() {
    const { voyage: v } = this, to = this.job?.to ?? 'home', [a, b] = v.crossing.home.dockHead, [sx, sz] = v.crossing.home.seaWay, [x, z] = [v.row[0], v.row[2]];
    if (to === 'home') {
      const k = Math.hypot(x - a, z - b) > 60 ? 14 : 3.4;
      return [a + sx * k, b + sz * k];
    }
    if (to === 'cay') return v.crossing.told.slice(10, 12);
    const town = v.minds.townOf(to), [c, d] = v.headOf(town), [p, q] = v.frames[town].wayOut(0, -1), k = Math.hypot(x - c, z - d) > 60 ? 10 : 3.4;
    return [c + p * k, d + q * k];
  }

  steers_(dt, job) {
    const { voyage: v } = this, seat = Deck$.SeatOf(true), k = 1 - Math.exp(-dt * 5);
    if (v.works || v.climb || v.bare) return this.sit();
    if (this.rowsOut(job)) return;
    this.passesTime(dt);
    this.local = [this.local[0] + (seat.x - this.local[0]) * k, Level, this.local[2] + (seat.y - this.local[2]) * k];
    this.yaw += around((this.looks ? this.looks.yaw - v.pose.yaw : 0) - this.yaw) * k;
    if (!this.steers) {
      this.steers = true;
      if (v.tied) v.casts();
      else v.sheeted = v.sailed = true;
    }
    const goal = this.course(), far = Math.hypot(goal[0] - v.row[0], goal[1] - v.row[2]);
    job.least = Math.min(job.least ?? far, far);
    if (far > LandsFrom && !(job.least < PassedAt && far > job.least + 5) && !(job.for > 8 && v.aground())) return;
    if (!v.sailDown) v.hauls(true);
    this.does('row', { to: job.to });
  }

  rowsOut(job) {
    const { voyage: v } = this, [a, , b] = [v.row[0], 0, v.row[2]], towns = ['home-village', ...v.ways.towns], from = towns.findIndex((t) => Math.hypot(a - v.headOf(t)[0], b - v.headOf(t)[1]) < (job.out ? 26 : 20)), goal = this.course(), q = v.row.subarray(3, 7), bow = Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1])), leaving = Math.hypot(goal[0] - a, goal[1] - b) > 60;
    if (from >= 0 && leaving && (job.out || Math.abs(around(Math.atan2(goal[0] - a, goal[1] - b) - bow)) > 0.8)) {
      job.out = true;
      this.steers = false;
      if (v.tied) v.casts();
      if (!v.sailDown) v.hauls(true);
      const way = from ? v.frames[towns[from]].wayOut(0, -1) : v.crossing.home.seaWay;
      this.rows = [1, Math.round(((Math.atan2(way[0], way[1]) * 180) / Math.PI) * 10), 100];
      this.local = [this.local[0] * 0.9, Level, this.local[2] + (-0.45 - this.local[2]) * 0.1];
      return true;
    }
    this.rows = false;
    if (v.sailDown && !job.up) {
      job.up = true;
      v.hauls(false);
    }
    job.out = false;
    return false;
  }

  steering(d) {
    const [x, z] = this.course(), q = d.subarray(3, 7), going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1])), off = (around(Math.atan2(x - d[0], z - d[2]) - going) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45)) - d[16], sheet = d[29] - d[17];
    return { steer: Math.abs(wants) > 2 ? Math.sign(wants) * Math.min(1, Math.abs(wants) / 8) : 0, haul: Math.abs(sheet) > 4 ? Math.sign(sheet) : 0 };
  }

  rows_(dt, job) {
    const { voyage: v } = this, k = 1 - Math.exp(-dt * 5), goal = this.course();
    if (!v.bare && !v.sailDown && job.for > 4) return this.sit();
    this.local = [this.local[0] * (1 - k), Level, this.local[2] + (-0.45 - this.local[2]) * k];
    this.yaw += around(-this.yaw) * k;
    const heading = (Math.atan2(goal[0] - v.row[0], goal[1] - v.row[2]) * 180) / Math.PI, far = Math.hypot(goal[0] - v.row[0], goal[1] - v.row[2]), close = far < 3 || (far < 13 && job.for - job.gained > 4);
    if (!(far > job.least - 0.3)) Object.assign(job, { least: far, gained: job.for });
    this.rows = !v.tied && !close ? [1, Math.round(heading * 10), 100] : false;
    job.rests = (close || v.aground()) && job.for > 3 ? (job.rests ?? 0) + dt : 0;
    if (job.rests <= 1.5) return;
    this.sit();
    if (far > 4.6 && job.to !== 'cay') v.comesIn(true);
    else v.moors();
    this.happens('there');
  }

  planks(at) {
    const { voyage: v } = this, d = Docks[v.minds.keyOf(this.key)];
    if (!d) return null;
    const head = v.frames[this.key].here(...v.headOf(this.key)), [a, b] = [head[0] - d.foot[0], head[1] - d.foot[1]], l = Math.hypot(a, b), x = at[0] - d.foot[0], z = at.at(-1) - d.foot[1];
    return { d, l, along: (x * a + z * b) / l, off: Math.abs(x * b - z * a) / l, on: (k) => [d.foot[0] + (a / l) * k, d.foot[1] + (b / l) * k] };
  }

  climbsOut(dt) {
    const { at } = this.walker, p = at[1] < Low ? this.planks(at) : null, beside = p && p.off < 4.5 && p.along > 2 && p.along < p.l + 6;
    this.wet = beside ? (this.wet ?? 0) + dt : 0;
    if (this.wet < 1) return false;
    const [x, z] = p.on(Math.min(p.along, p.l - 1));
    this.walker.puts([x, p.d.high + 0.7, z]);
    this.wet = 0;
    return true;
  }

  via(to) {
    const { at } = this.walker, p = this.planks(at), z = to.at(-1);
    if (!p) return to;
    const { d, l } = p;
    const out = d.within(to[0], z), on = d.within(at[0], at[2]) && at[1] > d.high;
    if (!on) return out && flatFar(at, d.foot) > 1.4 ? d.foot : to;
    const left = (out ? Math.min(l, this.planks(to).along) : 0) - p.along;
    if (Math.abs(left) < 1.6) return to;
    return p.on(p.along + Math.sign(left) * Math.min(Math.abs(left), p.off > 0.35 ? 0.5 : 2.5));
  }

  walks_(dt, job) {
    const { walker: w } = this;
    if (!job.there) {
      if (job.to) job.at = [job.to()[0], job.to()[2]];
      const to = this.via(job.at);
      if ((w.walks(to, Pace, dt, to === job.at ? (job.near ?? 0.5) : 0.4) && to === job.at) || job.for > 40) {
        Object.assign(job, { there: true, for: 0 });
        job.then?.();
      }
      return;
    }
    w.stands(dt);
    w.turns(this.looks?.yaw ?? (job.looks && this.far() > 2.6 ? this.toward(job.looks) : job.faces && !job.looks ? this.toward(job.faces) : this.toward(this.player)), dt, 3);
    if (job.for > (job.stays ?? 14)) this.job = null;
  }

  masts_(dt, job) {
    const { voyage: v, walker: w } = this, { mast } = v;
    if (!mast || (job.round ??= mast.round) !== mast.round) return void (this.job = null);
    const own = mast.end > 0, other_ = own ? null : mast.mates.find((m) => !m.f.said.own), holds = own ? mast.end : (other_?.end ?? 0), theirs = own ? mast.at : other_ && [other_.f.at[0], other_.f.at[2]];
    if (!job.holds) {
      if (holds === job.end || !job.end) job.end = holds ? 3 - holds : (mast.free()?.e ?? 1) === 1 ? 2 : 1;
      const at = mast.ends[job.end - 1];
      if (w.walks(at, Runs * 0.8, dt, 0.75) || (job.for > 14 && flatFar(at, w.at) < 5)) Object.assign(job, { holds: true, for: 0 });
      else if (job.for > 25) this.job = null;
      return;
    }
    const other = mast.ends[2 - job.end];
    if (holds === job.end) return void (this.job = null);
    if (!holds) {
      w.stands(dt);
      w.turns(this.toward(other), dt);
      if (job.for > HoldsFor * 2) this.job = null;
      return;
    }
    job.for = 0;
    const me = [w.at[0], w.at[2]], to = flat(LongMast$.Keeps(xy(me), xy(theirs))), out = [to[0] - theirs[0], to[1] - theirs[1]], l = Math.hypot(...out) || 1, goal = [theirs[0] + (out[0] / l) * Whole, theirs[1] + (out[1] / l) * Whole], by = [goal[0] - me[0], goal[1] - me[1]], far = Math.hypot(...by), most = far > 1e-3 ? Math.min(1, (2.4 * dt) / far) : 0;
    w.firm(goal[0], goal[1]);
    w.body.step(dt, by[0] * most, by[1] * most, false);
    if (flatFar(goal, w.at) > 1.3) w.puts([goal[0], undefined, goal[1]]);
    w.turns(this.toward(theirs), dt, 9);
  }

  lines_(dt, job) {
    const { voyage: v, walker: w } = this, line = v.key === this.key ? v.ways?.thing : null;
    if (!line || job.for > HaulsFor || (job.round ??= line.round) !== line.round) return void Object.assign(this, { job: null, lampHas: 0 });
    const friends = line.mates.filter((m) => !m.f.said.own), has = line.has || friends.some((m) => m.has), hauls = line.hauls || friends.some((m) => m.hauls);
    if (hauls && !has) {
      const to = this.lampHas ? Hook : Heap;
      job.hauls = false;
      if (!w.walks(to, Pace * 1.3, dt, 1.1)) return;
      if (!this.lampHas) this.lampHas = 1;
      else if (LampLine$.Hangs(xy([w.at[0], w.at[2]]), xy(Hook), line.down)) {
        line.hangsFor(this.who, line.hauls ? v.page.state.who : friends.find((m) => m.hauls).f.said.who);
        line.sets({ hauls: 0 });
        this.job = null;
        this.lampHas = 0;
      }
      return;
    }
    const at = [Posts[0][0] - 0.75, Posts[0][1] - 0.55];
    job.hauls = w.walks(at, Pace * 1.4, dt, 0.55) || LampLine$.Reaches(xy([w.at[0], w.at[2]]), xy(Posts[0]));
    if (job.hauls) w.turns(this.toward([Posts[0][0], Posts[0][1]]), dt, 6);
    if (job.hauls && has) job.for = Math.min(job.for, 15);
  }

  fires_(dt, job) {
    const { voyage: v, walker: w } = this, fire = v.key === this.key ? v.ways?.thing : null;
    if (!fire?.stones || job.for > HaulsFor || (job.round ??= fire.round) !== fire.round) return void (this.job = null);
    const to = this.via(AtBellows);
    if (!w.walks(to, Pace * 1.4, dt, to === AtBellows ? 0.5 : 0.4) || to !== AtBellows) return;
    w.turns(this.toward(Bellows), dt, 6);
    job.rests = (job.rests ?? 0) + dt;
    if (!fire.has) return;
    job.for = Math.min(job.for, 15);
    if (job.rests < Shoves || fire.has !== 1 || fire.heat > Glowing) return;
    job.rests = 0;
    this.strokes++;
  }

  saws_(dt, job) {
    const { voyage: v, walker: w } = this, saw = v.key === this.key ? v.ways?.thing : null;
    if (!saw?.saws || job.for > HaulsFor || (job.cuts ??= saw.cuts) !== saw.cuts) return void (this.job = null);
    job.end = saw.end ? 3 - saw.end : (job.end ?? (flatFar(standsAt(1), w.at) < flatFar(standsAt(2), w.at) ? 1 : 2));
    const to = this.via(standsAt(job.end)), there = w.walks(to, Pace * 1.4, dt, 0.45);
    job.holds = there || (job.holds && flatFar(standsAt(job.end), w.at) < 1.2);
    if (!job.holds) return;
    w.turns(this.toward([standsAt(3 - job.end)[0], standsAt(3 - job.end)[1]]), dt, 6);
    if (!saw.end) return;
    job.for = Math.min(job.for, 12);
    job.rests = saw.blade === saw.to ? (job.rests ?? 0) + dt : 0;
    if (job.rests < 0.12 || !SaltSaw$.MayPull(saw.blade, job.end) || saw.cut + SaltSaw$.Bite * 1.5 >= 1) return;
    job.rests = 0;
    job.cut = SaltSaw$.Cut(saw.cut);
    this.sawn++;
    this.told = -9;
  }

  tells() {
    const { voyage: v } = this, { together } = v.page, now = performance.now() / 1000;
    if (!together.folk) return;
    let f = this.friend;
    if (!f || f !== this.made) {
      f = this.made = Object.assign(new Mate(together.folk, this.who), { voyage: v, who: this.who, i: this.i, n: this.n, kind: 'stand', mind: this.person.id });
      this.dresses(f);
      together.friends.set(this.key_, f);
      this.told = -9;
      this.toldAs = null;
      f.acted = this.state()?.act[0];
    } else if (f.figure.wears !== this.dress || f.figure.folk !== together.folk || this.dressedAs !== this.bandOf) this.dresses(f);
    if (this.mine ? now - this.told < Tells : this.toldAs === this.heard.s) return;
    this.told = now;
    const s = this.state(), said = this.saidOf(s, this.mine ? now : s.s);
    this.toldAs = s.s;
    f.heard(said, now);
    v.others.set(this.key_, { said, at: now });
    this.gestures(f, said, s);
  }

  saidOf(s, at) {
    const { voyage: v } = this, points = [s.points[0], Math.round(s.points[1] * 1000), 60], base = { s: at, who: this.who, waves: s.waves, high: 0.42, found: 0, hour: null, evening: null, me: this.me, own: true, stays: !this.comes, term: 0, her: null, dawn: null, mast: null, lamp: null, pulls: s.pulls, drift: null, furls: null, rows: s.rows, pitch: 0, sits: [0, 1, 0] }, seated = s.sits || s.steers || s.rows || s.ducks;
    if (s.raft) return { ...base, on: 'raft', raft: s.raft, frame: `raft ${s.raft}`, at: [...s.at], yaw: s.yaw, how: s.steers || s.rows ? 1 : seated ? 2 : 0, works: s.steers, helps: true, sheet: -1, lean: 0, doing: seated ? 'seat' : 'walk', points, ducks: s.ducks };
    return { ...base, on: null, raft: 0, frame: 'land', at: [...s.at], yaw: s.yaw, doing: s.sits ? 'sit' : 'walk', points: [s.points[0], 0, 0], mast: s.mast, fire: this.home === 'mountain' ? [0, s.strokes, 0, 0, 0, 0] : null, lamp: s.job === 'line' ? [s.lamp, s.hauls ? 1 : 0] : null, salt: this.home === 'salt' ? [0, s.saw[0], s.saw[1], s.saw[2], v.ways?.thing?.cuts ?? 0, 0] : null };
  }

  gestures(f, said, s) {
    if (f.acted !== s.act[0]) {
      f.acted = s.act[0];
      this.over(f, Gestures[s.act[1]]);
    }
    if (said.on || !s.points[0] || f.pointedAt === s.points[0]) return;
    f.pointedAt = s.points[0];
    this.over(f, 'pointing the way, standing');
  }

  over(f, name) {
    const act = f.figure.folk.act[name];
    if (act) Object.assign(f.figure, { over: act.i, overTime: 0 });
  }

  dresses(f) {
    const { folk } = this.voyage.page.together, look = this.said, build = folk.builds.findIndex((b) => b.name === look.b), was = f.figure;
    if (build < 0 || folk.plain) return void (this.dress = f.figure.wears);
    const wears = look.w.map((c) => c);
    wears[5] = wears[6] = this.band ?? look.w[5];
    this.dress = wears;
    this.dressedAs = this.bandOf;
    f.figure = new Figure(folk, build, wears, { hat: !!look.hat, size: look.z ?? 1, face: look.f ?? null });
    if (was) for (const k of ['at', 'yaw', 'headYaw', 'headPitch', 'time', 'seat', 'deck', 'reaches']) f.figure[k] = was[k];
    Object.defineProperty(f, 'mark', { value: Who[this.who].mark, configurable: true });
  }

  wearsYours(who) {
    this.bandOf = this.wearsOf = who;
    this.band = Who[this.bandOf].look;
    if (this.made) this.dresses(this.made);
  }
}
