// The people who live in a town, alive: where each is and what they do at any second is worked out from the clock alone (facts.life, made by ways.mjs), so that friends see the same people at the same corner with nothing sent; time goes in beats of six seconds, in each of which everybody in a circle does something else, one of them speaks and the rest look there. On top of that, and for these eyes only, they make way: they see somebody coming, step to the side that is free or wait, look at whoever comes near, and nobody is walked through.
import { Figure, RunStride, SeatHigh, Stride } from './people.js';
import { turnTo } from './friends.js';
import { sungAt } from './evening.js';
import { eyesOf, givesTo, goesOn } from './manners.js';
import { FolkManners$, WalkedLine$ } from './rules.js';

const Beat = 6, Changes = 0.5, Near = 24;
const Dyes = [[153, 60, 42], [51, 80, 115], [92, 99, 69], [178, 128, 56], [102, 115, 87], [120, 78, 56], [142, 108, 62], [84, 62, 104]];
const Acts = {
  stand: ['standing easy', 'listening, standing', 'a cup in the hand, standing', 'hands on the hips, standing', 'eating, standing', 'standing easy', 'shading the eyes, standing', 'drinking, standing', 'nodding, standing'],
  keep: ['beckoning, standing', 'hands on the hips, standing', 'pointing the way, standing', 'standing easy', 'listening, standing'],
  sit: ['hands on the knees, on a seat', 'eating, on a seat', 'drinking, on a seat', 'chin in hand, on a seat', 'elbows on the knees', 'whittling, on a seat', 'hands in the lap, on a seat', 'a cup in the hand, on a seat', 'nodding, on a seat'],
  floor: ['hands in the lap, on the ground', 'eating, on the ground', 'drinking, on the ground', 'arms round the knees, knees up'],
  squat: ['hands on the knees, on the heels', 'digging, on the heels', 'filling a gourd, on the heels', 'rubbing the hands, on the heels'],
  work: ['sweeping', 'hammering', 'filling a gourd, on the heels', 'digging, on the heels'],
  play: ['hopping', 'clapping, standing', 'cheering, standing', 'standing easy', 'hands on the hips, standing', 'listening, standing'],
  swim: ['treading water'],
};
const rope = { stand: ['hauling', 'hammering', 'hauling'], sit: ['twisting cord, on a seat', 'whittling, on a seat'], floor: ['twisting cord, on the ground'] };
const looks = { stand: ['shading the eyes, standing', 'pointing the way, standing', 'standing easy', 'shading the eyes, standing'], sit: ['twisting cord, on a seat'], floor: ['arms round the knees, knees up'] };
const basket = { stand: ['sweeping', 'standing easy'], sit: ['plaiting a basket, on a seat'], floor: ['plaiting a basket, on the ground'] };
const fish = { stand: ['hanging fish, standing', 'hauling'], sit: ['twisting cord, on a seat'], floor: ['twisting cord, on the ground'] };
const Trades = {
  'hulks-lasher': rope, 'hulks-breaker': { ...rope, stand: ['hammering', 'scraping a hull'] }, 'hulks-tar-boiler': { ...rope, stand: ['stirring a pot', 'scraping a hull'] }, 'hulks-fire-watch': looks, 'hulks-pumper': { ...rope, stand: ['hauling'] }, 'hulks-net-seller': fish, 'hulks-elder': { ...rope, stand: ['sweeping', 'standing easy'] },
  'rookery-climber': { ...rope, stand: ['hauling', 'shading the eyes, standing'] }, 'rookery-egg-taker': basket, 'rookery-lift-keeper': { ...rope, stand: ['hauling'] }, 'rookery-down-sorter': basket, 'rookery-guano-digger': { ...basket, stand: ['sweeping', 'digging, on the heels'] }, 'rookery-skua-watcher': { ...looks, stand: ['shading the eyes, standing', 'hailing, standing', 'cheering, standing'] }, 'rookery-elder': looks,
  'peak-cloud-watcher': looks, 'peak-carrier': { stand: ['standing easy', 'hauling', 'drinking, standing'] }, 'peak-net-keeper': fish, 'peak-brake-hand': { ...rope, stand: ['hauling'] }, 'peak-kite-maker': { ...rope, stand: ['shading the eyes, standing', 'hauling'] }, 'peak-goat-keeper': { ...looks, stand: ['hailing, standing', 'shading the eyes, standing', 'standing easy'] }, 'peak-elder': { ...rope, stand: ['shading the eyes, standing', 'nodding, standing'] },
  'hollow-keeper-of-the-Light': { stand: ['pointing the way, standing', 'beckoning, standing', 'listening, standing'] }, 'hollow-cress-grower': basket, 'hollow-mushroom-grower': { ...basket, stand: ['digging, on the heels', 'listening, standing'] }, 'hollow-lake-hand': { ...rope, stand: ['listening, standing', 'hauling'] }, 'hollow-crystal-cutter': { ...rope, stand: ['hammering', 'listening, standing'] }, 'hollow-smith': { ...rope, stand: ['hammering', 'warming the hands, standing'] },
  'home-fisher': fish, 'home-reef-fisher': fish, 'home-weaver': { ...basket, stand: ['weaving at the loom, standing'] }, 'home-boatwright': { ...rope, stand: ['hammering', 'scraping a hull'] }, 'home-grower': basket, 'home-elder': basket,
};
const Speech = { stand: ['talking, standing', 'talking, standing', 'shrugging, standing', 'telling them no, standing', 'pointing the way, standing'], sit: ['talking, on a seat', 'talking, on a seat', 'shrugging, on a seat', 'telling them no, on a seat'], floor: ['talking, on the ground'] };
const Kinds = ['stand', 'sit', 'floor', 'squat', 'work', 'play', 'swim', 'keep', 'walk', 'carry', 'run'];

export function unit(a, b, c = 0) {
  let h = Math.imul(a + 1, 374761393) ^ Math.imul(b + 7, 668265263) ^ Math.imul(c + 13, 2147483647 / 3);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

function walked(d) {
  const at = [];
  for (let i = 0; i < d.length / 3; i++) at.push([0, 1, 2].map((c) => d[i * 3 + c] / 100 + (i ? at[i - 1][c] : 0)));
  return at;
}

export class Villager {
  constructor(folk, p, i, who = null, cloths = null, trims = null) {
    const build = who ? folk.builds.findIndex((b) => b.name === who.b) : -1, look = build < 0 ? folk.looks[p.l] : { build, wears: who.w, child: folk.builds[build].child, old: !!who.old, own: true }, wears = [...look.wears], b = folk.builds[look.build];
    if (build >= 0) wears[5] = wears[6] = who.w[5];
    else if (look.own) {
      const kin = folk.looks.filter((l) => l.child === look.child && l.old === look.old), like = kin[Math.floor(unit(p.n, 33) * kin.length)];
      for (const c of [0, 1, 4]) wears[c] = like.wears[c];
      for (const c of [2, 3]) wears[c] = (cloths && wears[c] ? cloths[Math.floor(unit(p.n, 40 + c) * cloths.length)] : wears[c])?.map((v) => Math.min(255, v * (0.86 + 0.26 * unit(p.n, 30 + c))));
      if (cloths) wears.forEach((v, c) => v && c > 1 && Math.max(...v) - Math.min(...v) > 46 && (wears[c] = cloths[Math.floor(unit(p.n, 50 + c) * cloths.length)]));
      wears.even = !!trims;
      if (trims) for (const c of [5, 6]) wears[c] = trims[Math.floor(unit(p.n, 42 + c) * trims.length)];
    } else {
      wears[5] = wears[6] = p.d ?? Dyes[Math.floor(unit(p.n, 3) * Dyes.length)];
      if (p.d && wears[2]) wears[2] = p.d;
    }
    this.kind = Kinds[p.k];
    this.child = b.child;
    this.old = !!look.old || /^old/.test(b.name);
    this.figure = new Figure(folk, look.build, wears, { hat: who ? !!who.hat : look.own || (!b.child && unit(p.n, 4) < 0.3 && this.kind !== 'carry'), face: who?.f ?? [0.92 + 0.17 * unit(p.n, 61), 0.92 + 0.15 * unit(p.n, 62), 0.97 + 0.08 * unit(p.n, 63)], size: p.z ?? 0.95 + 0.1 * unit(p.n, 5) });
    Object.assign(this, { p, i, n: p.n, stands: p.at, turn: p.t, circle: p.c ?? -1 - i, off: [0, 0], push: [0, 0], behind: 0, glance: 0, seen: -99 });
    this.figure.floats = this.kind === 'swim';
    if (p.p) this.path(p.p, look, b);
    if (p.w) this.pace = p.w;
    if (p.g) this.act = p.g;
    if (p.e) this.later = { from: p.e.f, line: walked(p.e.p), kind: Kinds[p.e.k], stands: p.e.at, turn: p.e.t, circle: p.e.c, seat: p.e.s, acts: p.e.a };
    this.stage = 0;
  }

  stageAt(gone) {
    const l = this.later;
    if (!l || gone === null || gone < l.from) return 0;
    const first = l.line[0], start = this.leaves ?? first, long = Math.hypot(first[0] - start[0], first[2] - start[2]) + l.line.slice(1).reduce((n, p, i) => n + Math.hypot(p[0] - l.line[i][0], p[2] - l.line[i][2]), 0);
    return gone < l.from + long / this.goesAt ? 1 : 2;
  }

  get goesAt() {
    return this.child ? 1.55 : this.old ? 0.8 : 1.02 + 0.14 * unit(this.n, 44);
  }

  goes(stage, clock, gone) {
    const l = this.later, first = this.stage === 0;
    this.day ??= { kind: this.kind, stands: this.stands, turn: this.turn, act: this.act, pace: this.pace, from: this.from, way: this.way, along: this.along, long: this.long, p: this.p, round: this.round, place: this.place, beatOff: this.beatOff, circle: this.circle };
    if (first) this.leaves = stage === 1 && gone - l.from < 2.5 ? [...this.at(clock)] : null;
    this.stage = stage;
    this.beat = undefined;
    if (!stage) {
      this.leaves = null;
      Object.assign(this, this.day);
      return;
    }
    Object.assign(this, { behind: 0, off: [0, 0] });
    if (stage === 1) {
      const start = this.leaves ?? l.line[0], line = this.leaves ? [start, ...l.line] : l.line;
      this.way = line;
      this.along = [0];
      for (let i = 1; i < line.length; i++) this.along.push(this.along[i - 1] + Math.hypot(line[i][0] - line[i - 1][0], line[i][2] - line[i - 1][2]));
      Object.assign(this, { long: this.along.at(-1), pace: this.goesAt, act: 'walking', kind: 'walk', once: clock - (gone - l.from), p: { n: this.p.n } });
      return;
    }
    Object.assign(this, { way: undefined, once: undefined, kind: l.kind, stands: l.stands, turn: l.turn, p: { n: this.p.n, s: l.seat, a: l.acts }, circle: l.circle });
  }

  backs(clock) {
    if (!this.p.b || !this.way) return false;
    const gone = this.from + (clock - this.behind) * this.pace, s = (((gone % this.long) + this.long) % this.long) / this.long;
    return s < this.p.b;
  }

  path(d, look, b) {
    const n = d.length / 3, at = [];
    for (let i = 0; i < n; i++) at.push([0, 1, 2].map((c) => d[i * 3 + c] / 100 + (i ? at[i - 1][c] : 0)));
    this.way = [...at, at[0]];
    this.along = [0];
    for (let i = 1; i < this.way.length; i++) this.along.push(this.along[i - 1] + Math.hypot(this.way[i][0] - this.way[i - 1][0], this.way[i][2] - this.way[i - 1][2]));
    this.long = this.along.at(-1);
    this.pace = this.kind === 'run' ? 2.7 : (this.child ? 0.95 : 0.9) + 0.35 * unit(this.n, 6);
    this.act = this.kind === 'run' ? 'chasing' : this.kind === 'carry' ? (!(look.own && b.hat) && unit(this.n, 7) < 0.55 ? 'a jar on the head, going' : 'carrying a basket') : 'walking';
    this.from = unit(this.n, 8) * this.long * 0.2;
  }

  spot(gone) {
    const [k, u] = WalkedLine$.At(this.along, ((gone % this.long) + this.long) % this.long), p = this.way[k], q = this.way[k + 1] ?? p;
    return [p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u, p[2] + (q[2] - p[2]) * u];
  }

  at(clock) {
    if (this.once !== undefined && this.way) return this.spot(Math.max(0, Math.min(this.long - 1e-3, (clock - this.once - this.behind) * this.pace)));
    return this.way ? this.spot(this.from + (clock - this.behind) * this.pace) : this.stands;
  }
}

export class Life {
  constructor(folk, town, body) {
    this.folk = folk;
    this.body = body;
    this.water = town.facts.water;
    this.gone = null;
    this.song = town.facts.sets?.song ?? null;
    this.hums = town.facts.hums ?? null;
    this.by = {};
    for (const hour of ['noon', 'dusk']) {
      const all = (town.facts.life?.[hour] ?? []).map((p, i) => new Villager(folk, p, i, town.facts.who?.[p.n], town.facts.cloths, town.facts.trims)), circles = new Map();
      for (const v of all) {
        if (v.way) continue;
        if (!circles.has(v.circle)) circles.set(v.circle, []);
        circles.get(v.circle).push(v);
      }
      for (const [c, list] of circles) list.forEach((v, k) => Object.assign(v, { round: list, place: k, beatOff: unit(Math.abs(c), 9) * Beat }));
      this.by[hour] = all;
    }
    this.all = [];
  }

  does(v, beat) {
    if (this.sung !== null && this.sung !== undefined && !v.way) {
      const seat = v.kind === 'sit' ? 'hands in the lap, on a seat' : v.kind === 'floor' ? 'hands in the lap, on the ground' : null;
      if (seat) return { name: seat, speaks: false };
    }
    if (v.p.a) {
      const own = v.p.a, talks = v.round.length > 1 && !v.child && Math.floor(unit(Math.abs(v.circle), beat, 1) * v.round.length) === v.place && Speech[v.kind];
      if (talks && !v.p.r && unit(v.n, beat, 63) < 0.5) return { name: talks[Math.floor(unit(v.n, beat, 64) * talks.length)], speaks: true };
      return { name: own[Math.floor(unit(v.n, Math.floor(beat / 3), 62) * own.length)], speaks: false };
    }
    const c = Math.abs(v.circle) * 2 + (v.circle < 0 ? 1 : 0), speaks = v.round.length > 1 && !v.child && Math.floor(unit(c, beat, 1) * v.round.length) === v.place, said = speaks && Speech[v.kind === 'keep' ? 'stand' : v.kind];
    if (said) return { name: said[Math.floor(unit(c, beat, 2) * said.length)], speaks: true };
    const trade = Trades[v.figure.frame.name]?.[v.kind === 'work' ? 'stand' : v.kind];
    if (trade && unit(v.n, 61) < 0.6) {
      const name = trade[Math.floor(unit(v.n, Math.floor(beat / 6), 62) * trade.length)];
      return { name: name === 'hauling' && v.round.length > 1 ? 'hands on the hips, standing' : name, speaks: false };
    }
    const list = Acts[v.kind], slow = v.kind === 'work' || v.kind === 'squat' ? Math.floor(beat / 5) : v.kind === 'floor' ? Math.floor(beat / 3) : beat - (unit(v.n, beat, 5) < 0.45 ? 1 : 0);
    return { name: list[(Math.floor(unit(c, slow, 3) * list.length) + v.place * (list.length > 5 ? 2 : 1)) % list.length], speaks: false };
  }

  hour(name, eye, seconds, t = 0) {
    this.t = t;
    if (this.now !== name) {
      const first = this.now === undefined;
      this.now = name;
      this.since = seconds;
      if (first) return void (this.all = [...this.by[name]]);
    }
    if (this.settled === name) return;
    const waits = seconds - this.since, want = new Set(this.by[name]), have = new Set(this.all), far = (v) => {
      const a = v.figure.at[0] || v.figure.at[2] ? v.figure.at : v.stands;
      return Math.hypot(a[0] - eye[0], a[2] - eye[2]);
    };
    const unseen = (v) => far(v) > 45 || (!v.figure.inView && far(v) > 5) || (waits > 9 && far(v) > 14) || waits > 25;
    this.all = this.all.filter((v) => want.has(v) || !unseen(v));
    for (const v of this.by[name]) if (!have.has(v) && (this.sees ? !this.sees(v.stands) || far(v) > 45 || (waits > 9 && far(v) > 14) || waits > 25 : true)) this.all.push(v);
    if (this.all.length === this.by[name].length && this.all.every((v) => want.has(v))) this.settled = name;
  }

  evens(clock) {
    let moved = false;
    for (const v of this.all) {
      if (!v.later || v.talk) continue;
      const stage = v.stageAt(this.gone);
      if (stage === v.stage) continue;
      v.goes(stage, clock, this.gone);
      moved = true;
    }
    if (!moved) return;
    const circles = new Map();
    for (const v of this.by.dusk) if (!v.way) circles.set(v.circle, [...(circles.get(v.circle) ?? []), v]);
    for (const [c, list] of circles) list.forEach((v, k) => Object.assign(v, { round: list, place: k, beatOff: unit(Math.abs(c), 9) * Beat }));
  }

  singing() {
    const t = this.song && this.gone !== null ? this.gone - this.song.from : -1;
    return t > -3 && t < this.song?.long + 3 ? t : null;
  }

  step(dt, clock, eye, comers, reach) {
    const out = [];
    this.evens(clock);
    const was = this.sung;
    this.sung = this.singing();
    if ((was ?? null) === null !== (this.sung === null)) for (const v of this.all) v.beat = -1;
    for (const v of this.all) {
      const b = v.at(clock), d = Math.hypot(b[0] - eye[0], b[2] - eye[2]);
      if (d > reach) continue;
      const kept = d < Near && v.last ? { off: v.off, gave: v.gave, behind: v.behind } : null;
      if (d < Near) this.makesWay(v, b, dt, clock, comers);
      else {
        v.off = [v.off[0] * Math.exp(-dt), v.off[1] * Math.exp(-dt)];
        v.behind = v.behind > 0.01 ? v.behind * Math.exp(-dt * 0.1) : 0;
      }
      this.gives(v, b, dt, clock, comers);
      if (kept) this.keepsFrom(v, kept, dt, clock, comers);
      this.laid(v, dt, clock, eye, comers);
      out.push(v.figure);
    }
    return out;
  }

  free(x, y, z) {
    const h = this.body.held(x, y, z);
    if (h.deep > 0.05 || Math.hypot(h.x - x, h.z - z) > 0.06) return false;
    const f = this.body.floor(x, z, y + 0.4);
    return Math.abs(f - y) < 0.4 && f > this.water;
  }

  makesWay(v, base, dt, clock, comers) {
    if (v.kind === 'swim' || (!v.way && (v.given || (v.gave && Math.hypot(...v.gave) > 0.02)))) return;
    const ahead = v.way ? v.at(clock + 0.5) : base, hx = ahead[0] - base[0], hz = ahead[2] - base[2], hl = Math.hypot(hx, hz) || 1, ux = v.way ? hx / hl : Math.sin(v.turn), uz = v.way ? hz / hl : Math.cos(v.turn), px = base[0] + v.off[0], pz = base[2] + v.off[1];
    const had = v.off;
    let wx = 0, wz = 0, waits = false;
    const others = v.way ? [...comers, ...this.near(v, px, pz)] : comers;
    for (const c of others) {
      const dx = px - c.at[0], dz = pz - c.at[2], d = Math.hypot(dx, dz);
      if (d > 4.2 || Math.abs(base[1] - c.at[1]) > 1.6) continue;
      const vx = (v.way ? ux * v.pace : 0) - c.vel[0], vz = (v.way ? uz * v.pace : 0) - c.vel[2], sp = vx * vx + vz * vz, soon = sp > 0.04 ? Math.max(0, Math.min(2.4, -(dx * vx + dz * vz) / sp)) : 0, mx = dx + vx * soon, mz = dz + vz * soon, miss = Math.hypot(mx, mz), need = v.way ? (c.person ? 0.85 : FolkManners$.Clears + 0.1) : c.person ? 0 : 0.7;
      if (miss > need) continue;
      const right = v.side ?? (v.side = Math.abs(mx * uz - mz * ux) > 0.12 ? Math.sign(mx * uz - mz * ux) : c.person ? 1 : v.n % 2 ? 1 : -1), much = (need - miss) + 0.15;
      wx += uz * right * much;
      wz += -ux * right * much;
      v.clears = clock + 0.8;
      if (v.way && d < 1.15 && dx * ux + dz * uz < -0.35) waits ||= !c.person || v.i > c.person.i;
    }
    if (clock > (v.clears ?? 0)) v.side = undefined;
    if (v.kind === 'sit' || v.kind === 'floor' || v.kind === 'squat' || v.kind === 'work') wx = wz = 0;
    let tx = clock > (v.clears ?? 0) ? 0 : v.off[0] + wx, tz = clock > (v.clears ?? 0) ? 0 : v.off[1] + wz;
    const l = Math.hypot(tx, tz), most = v.way ? 1.1 : 0.8;
    if (l > most) [tx, tz] = [(tx / l) * most, (tz / l) * most];
    const go = Math.min(1, (v.way ? 1.1 : 0.9) * dt / Math.max(0.02, Math.hypot(tx - v.off[0], tz - v.off[1]))), nx = v.off[0] + (tx - v.off[0]) * Math.min(go, dt * 3.5), nz = v.off[1] + (tz - v.off[1]) * Math.min(go, dt * 3.5);
    if (Math.hypot(nx - v.off[0], nz - v.off[1]) > 1e-4) {
      if (this.free(base[0] + nx, base[1], base[2] + nz) && !this.crowds(v, px, pz, base[0] + nx, base[2] + nz)) v.off = [nx, nz];
      else if (wx || wz) {
        v.side = v.side ? -v.side : undefined;
        waits = !!v.way;
      } else v.off = [v.off[0] * Math.exp(-dt * 2), v.off[1] * Math.exp(-dt * 2)];
    }
    if (!v.way) return;
    if (Math.hypot(...v.off) > 0.05 && ![base, v.at(clock + 0.15), v.at(clock + 0.4)].every((b) => this.free(b[0] + v.off[0], b[1], b[2] + v.off[1]))) {
      const less = Math.max(0, 1 - (2.2 * dt) / Math.hypot(...v.off)), dx = v.off[0] * less - had[0], dz = v.off[1] * less - had[1], most = Math.min(1, (2 * dt) / Math.max(1e-6, Math.hypot(dx, dz)));
      v.off = [had[0] + dx * most, had[1] + dz * most];
      v.behind += dt;
      return;
    }
    const goes = v.gave && Math.hypot(...v.gave) > 0.02 ? 0 : Math.min(1, ...comers.map((c) => goesOn([base[0] + v.off[0], base[1], base[2] + v.off[1]], [ux, uz], v.pace, c)));
    if (goes < 1) waits = true;
    v.slow = (v.slow ?? 0) + ((waits ? 1 : 0) - (v.slow ?? 0)) * (1 - Math.exp(-dt * 7));
    v.behind += dt * Math.max(v.slow, 1 - goes);
    if (!waits && v.behind > 0) v.behind = Math.max(0, v.behind - dt * 0.18);
  }

  keepsFrom(v, kept, dt, clock, comers) {
    const b = v.at(clock), x = b[0] + v.off[0] + (v.gave?.[0] ?? 0), z = b[2] + v.off[1] + (v.gave?.[1] ?? 0);
    const nears = (c, least) => {
      const d = Math.hypot(c.at[0] - x, c.at[2] - z);
      return d < least && Math.abs(c.at[1] - b[1]) < 1.6 && d < Math.hypot(c.at[0] - v.last[0], c.at[2] - v.last[2]) - 1e-4;
    }, met = comers.some((c) => nears(c, FolkManners$.Clears)), jams = !met && this.near(v, x, z).some((o) => nears(o, (v.jams ?? 0) < 4 ? 0.4 : 0.31));
    v.jams = jams ? (v.jams ?? 0) + dt : 0;
    if (!met && !(jams && v.jams < 4)) return;
    Object.assign(v, { off: kept.off, gave: kept.gave });
    if (v.way) v.behind = kept.behind + dt;
  }

  gives(v, base, dt, clock, comers) {
    v.gave ??= [0, 0];
    v.leans ??= 0;
    if (v.kind === 'swim') return;
    const p = v.last ?? [base[0] + v.off[0], base[1], base[2] + v.off[1]];
    let near = null, far = Infinity;
    for (const c of comers) {
      const d = Math.hypot(c.at[0] - p[0], c.at[2] - p[2]);
      if (d < far && Math.abs(c.at[1] - p[1]) < 1.6) [near, far] = [c, d];
    }
    const down = v.kind === 'sit' || v.kind === 'floor' || v.kind === 'squat' || v.kind === 'work', stands = !down && !(v.way && (v.slow ?? 0) < 0.5 && (v.moving ?? 0) > 0.3);
    if (far < FolkManners$.Gives) {
      v.minds = clock + 1.5;
      v.eyes = eyesOf(near);
      if (stands && !v.given && (v.givesAt ?? 0) <= clock) {
        v.givesAt = clock + 0.25;
        v.given = givesTo(p, near, (x, z) => this.free(x, p[1], z) && !this.near(v, x, z).some((o) => Math.hypot(o.at[0] - x, o.at[2] - z) < 0.5));
      }
    }
    if (far > FolkManners$.Back && clock > (v.minds ?? 0)) v.given = v.eyes = undefined;
    if (near && v.way && v.given && far > FolkManners$.Gives && goesOn(base, [Math.sin(v.figure.yaw), Math.cos(v.figure.yaw)], 0, near) >= 1) v.given = undefined;
    const to = v.given ?? [0, 0], dx = to[0] - v.gave[0], dz = to[1] - v.gave[1], l = Math.hypot(dx, dz), go = l < 1e-4 ? 0 : Math.min(1, ((v.given ? 1.3 : 0.6) * dt) / l);
    if (go) {
      const next = [v.gave[0] + dx * go, v.gave[1] + dz * go];
      const x = base[0] + v.off[0] + next[0], z = base[2] + v.off[1] + next[1], d = near ? Math.hypot(near.at[0] - x, near.at[2] - z) : 9;
      if (!this.crowds(v, p[0], p[2], x, z) && (d > FolkManners$.Gives || d > far) && this.free(x, base[1], z)) v.gave = next;
    }
    const facing = near ? Math.abs(turnTo(v.figure.yaw, Math.atan2(near.at[0] - p[0], near.at[2] - p[2]))) : 9, leans = down && far < FolkManners$.Gives + 0.15 ? (facing < 1.7 ? 1 : -0.5) : 0;
    v.leans += (leans - v.leans) * (1 - Math.exp(-dt * 5));
    v.figure.lean = Math.abs(v.leans) < 1e-3 ? 0 : v.leans;
  }

  crowds(v, x0, z0, x, z) {
    return this.near(v, x, z).some((o) => {
      const d = Math.hypot(o.at[0] - x, o.at[2] - z);
      return d < 0.5 && d < Math.hypot(o.at[0] - x0, o.at[2] - z0) - 1e-5;
    });
  }

  near(v, x, z) {
    const out = [];
    for (const o of this.all) {
      if (o === v || !o.last || Math.abs(o.last[0] - x) > 3 || Math.abs(o.last[2] - z) > 3) continue;
      out.push({ at: o.last, vel: o.vel ?? [0, 0, 0], person: o });
    }
    return out;
  }

  laid(v, dt, clock, eye, comers) {
    const f = v.figure, acts = this.folk.act, base = v.at(clock), at = [base[0] + v.off[0] + (v.gave?.[0] ?? 0), base[1], base[2] + v.off[1] + (v.gave?.[1] ?? 0)], was = v.last, step = was ? Math.hypot(at[0] - was[0], at[2] - was[2]) : 0, jump = step > 1.5;
    if (was && Math.abs(at[1] - was[1]) < 1.5) at[1] = was[1] + (at[1] - was[1]) * (1 - Math.exp(-dt * 11));
    v.vel = was && !jump && dt > 0 ? [(at[0] - was[0]) / dt, 0, (at[2] - was[2]) / dt] : [0, 0, 0];
    const pace = was && !jump ? step / Math.max(dt, 1e-3) : 0;
    v.moving = (v.moving ?? pace) + (pace - (v.moving ?? pace)) * (1 - Math.exp(-dt * 9));
    v.last = at;
    f.at = at;
    let look = null;
    if (v.way || v.moving > 0.25) {
      const goes = v.moving > 0.2, name = goes ? v.act ?? 'walking' : v.act === 'a jar on the head, going' ? 'a jar on the head, standing' : v.act === 'carrying a basket' ? 'carrying a basket' : 'standing easy', one = acts[name], share = f.frame.share * f.size;
      if (goes && step > 1e-4 && !jump) {
        const heading = Math.atan2(v.vel[0], v.vel[2]), off = turnTo(f.yaw, heading), back = v.way && !v.given ? v.backs(clock) : Math.abs(off) > (v.given ? 1.3 : 2);
        v.phase = (v.phase ?? unit(v.n, 11)) + ((back ? -1 : 1) * step) / ((name === 'chasing' ? RunStride : Stride) * share);
        f.yaw += turnTo(f.yaw, back ? heading + Math.PI : heading) * (was ? 1 - Math.exp(-dt * 8) : 1);
      }
      f.does(name, (v.phase ?? 0) * one.seconds);
      if (one.posture === 'Go') f.time = (v.phase ?? 0) * one.seconds;
      else f.time += dt;
    } else {
      const t = clock + v.beatOff, beat = Math.floor(t / Beat), into = t - beat * Beat;
      if (v.beat !== beat) {
        const first = v.beat === undefined, now = this.does(v, beat);
        v.beat = beat;
        v.speaks = now.speaks;
        f.does(now.name, acts[now.name].loops ? unit(v.n, 12) * 5 + clock % 60 : 0, v.p.s ?? SeatHigh);
        if (first) Object.assign(f, { share: 1, yaw: v.turn });
        else if (acts[now.name].i !== f.now) f.share = 0;
      }
      f.time += dt;
      const speaker = v.round.find((o) => o.speaks);
      if (speaker && speaker !== v) look = speaker.figure.head;
      else if (speaker === v) look = v.round[(v.place + 1 + (into > 3 ? 1 : 0)) % v.round.length]?.figure.head;
      if (look === f.head) look = null;
      if (v.kind !== 'sit' && v.kind !== 'floor') f.yaw += turnTo(f.yaw, v.turn) * (1 - Math.exp(-dt * 3));
    }
    if (this.sung !== null && this.sung !== undefined && !v.way) {
      const lead = this.lead ??= this.all.find((o) => o.p.n === this.song.lead), mine = this.song.joins[v.p.n] ?? 4, line = this.song.notes.find((o) => this.sung < o[0] + o[1])?.[2] ?? 8;
      look = v !== lead && line < mine && lead?.figure.head ? lead.figure.head : this.song.toward;
    }
    const comer = comers.find((c) => Math.hypot(c.at[0] - at[0], c.at[2] - at[2]) < 3.4 && Math.abs(c.at[1] - at[1]) < 2);
    if (comer && clock - v.seen > 14) {
      v.seen = clock;
      v.glance = 1.6 + unit(v.n, Math.floor(clock), 6) * 1.8;
    }
    if (comer && v.glance > 0) look = [comer.at[0], comer.at[1] + 1.55, comer.at[2]];
    if (v.eyes) look = v.eyes;
    v.glance -= dt;
    let yaw = 0, pitch = 0;
    if (look && f.head) {
      const dx = look[0] - f.head[0], dy = look[1] - f.head[1], dz = look[2] - f.head[2];
      yaw = turnTo(f.yaw, Math.atan2(dx, dz));
      pitch = Math.max(-0.5, Math.min(0.5, Math.atan2(dy, Math.hypot(dx, dz))));
      if (Math.abs(yaw) > 1.9) yaw = pitch = 0;
      yaw = Math.max(-1.15, Math.min(1.15, yaw));
    }
    const ease = 1 - Math.exp(-dt * 6);
    f.headYaw += (yaw - f.headYaw) * ease;
    f.headPitch += (pitch - f.headPitch) * ease;
    if (f.share < 1) {
      f.wasTime += dt;
      f.share = Math.min(1, f.share + dt / Changes);
    }
    this.holds(v, dt, clock);
    const one = this.folk.acts[f.now];
    f.things = one.thing + one.other * 16;
  }

  mouthOf(v, clock) {
    if (this.sung !== null && this.sung !== undefined && !v.talk) {
      const open = sungAt(this.song, this.song.joins[v.p.n] ?? 4, this.sung - 0.05 * unit(v.n, 45));
      return Math.min(1, open);
    }
    if (this.hums?.who === v.p.n && !v.talk) {
      const t = this.humming(clock);
      if (t !== null) return 0.4 * sungAt(this.hums, 0, t);
    }
    if (v.sings) {
      const t = (performance.now() - v.sings.from) / 1000, last = v.sings.beats.at(-1), b = v.sings.beats.find((o) => t >= o.at && t < o.at + o.seconds);
      if (!last || t > last.at + last.seconds) v.sings = null;
      return b ? Math.sin((Math.PI * (t - b.at)) / b.seconds) * (0.55 + 0.45 * Math.min(1, b.loud)) : 0;
    }
    if (!v.speaks) return 0;
    const t = clock * 5.3 + v.n, k = Math.floor(t), pauses = unit(v.n, Math.floor(k / 6), 71) < 0.25;
    return pauses ? 0 : Math.sin(Math.PI * (t - k)) * (0.35 + 0.6 * unit(v.n, k, 72));
  }

  humming(clock) {
    const { every, long, from } = this.hums, t = clock % every;
    return this.t >= from && t < long ? t : null;
  }

  hauled(v) {
    const [x, y, z] = v.stands, s = Math.sin(v.turn), c = Math.cos(v.turn), behind = this.body.floor(x - s * 0.5, z - c * 0.5, y + 0.4);
    const falls = [x - s * 0.5, Math.max(behind, y - 0.6) + 0.03, z - c * 0.5];
    for (let far = 0.9; far < 5.5; far += 0.2) if (this.body.held(x + s * far, y, z + c * far).deep > 0.05) return { to: [x + s * (far + 0.12), y + 0.95, z + c * (far + 0.12)], sag: 0.05, falls };
    const px = x + s * 3.4, pz = z + c * 3.4, floor = this.body.floor(px, pz, y + 0.4);
    return { to: [px, Math.max(floor, this.water - 0.2, y - 6) + 0.05, pz], sag: 0.04, falls };
  }

  holds(v, dt, clock) {
    v.figure.mouth = this.mouthOf(v, clock);
    const f = v.figure, pays = v.p.b && v.backs(clock);
    if (v.p.o) {
      const over = this.folk.act[v.p.o], on = !v.p.b || pays;
      f.over = over.i;
      f.overTime += dt;
      f.overShare = Math.max(0, Math.min(1, f.overShare + (on ? dt : -dt) * 1.6));
    }
    f.rope = v.p.r && (v.p.b ? pays : this.folk.acts[f.now].name === 'hauling') ? { to: v.p.r, sag: v.p.b ? 0.02 * Math.hypot(v.p.r[0] - f.at[0], v.p.r[2] - f.at[2]) ** 0.8 : 0.05 } : null;
    if (!v.p.a && !v.way && f.rope === null && this.folk.acts[f.now].name === 'hauling' && f.share > 0.6 && this.body.solid.ready(v.stands[0], v.stands[2])) f.rope = v.hauls ??= this.hauled(v);
  }
}
