// The long mast at home, for whoever has come over the sea (the game's own thing between two): it lies above the beach, and whoever takes an end drags it to its two crutches by the dock, alone or with a friend at the other end. There it stays with a ribbon round it in the colour of each who carried it, the next raft's mast, beside a raft that has none yet, and whoever comes by the same link finds it there; another lies where the first did. What may be done is the rules' (LongMast.cs); who has which end is told by each page for itself, and where it lies by whoever had it last.
import { kept } from './screen.js';
import { Arms } from './arms.js';
import { LongMast$ } from './crew.js';
import { Who } from './friends.js';
import { Pose } from './frames.js';
import { Ring } from './ring.js';

export const Lies = [[1322.4, 854.4], [1326, 851.9]], Built = [1313.4, 882.6], Crutch = [1317, 879.4], Lie = [-0.6, 0.8], Most = 10;
const Insists = 20, Caught = 4, Budges = 0.7;
const Past = [1318.4, 869], ByTheRack = [1320.6, 876.8], Shows = 95, Wide = 0.05, High = 0.86, Hand = 1.18, Wood = [0.24, 0.15, 0.077], Pole = [0.3, 0.2, 0.11], Rests = 0.7, Walks = 45, Cheers = 7, Returns = 300, xy = ([x, z]) => ({ x, y: z }), flat = ({ x, y }) => [x, y], far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
const Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);

export const isMast = (v) => Array.isArray(v) && v.length === 7 && v.every((n) => Number.isInteger(n) && Math.abs(n) < 4e5) && v[0] >= 0 && v[1] >= 0 && v[1] <= 2 && v[2] >= 0;

export class LongMast {
  constructor(voyage, place) {
    Object.assign(this, { shownFor: 0, voyage, place, laid: [], round: 0, ends: Lies.map((e) => [...e]), stamp: 0, end: 0, waits: 0, cheer: 0, mates: [], arms: null, spot: Crutch });
  }

  get ring() {
    return (this.own ??= this.voyage.morning?.ring ?? new Ring());
  }

  listens() {
    const line = globalThis.partyLine;
    if (this.line === line || !line?.onKept) return;
    this.line = line;
    line.onKept((...all) => this.finds(...all));
  }

  finds(all, many) {
    if (many < this.round) return;
    this.laid = all.slice(-Most);
    if (many <= this.round) return;
    if (this.held) Object.assign(this, { cheer: Cheers, done: true });
    this.again(many);
  }

  again(round = this.round + 1) {
    Object.assign(this, { round, ends: Lies.map((e) => [...e]), stamp: 0, end: 0 });
  }

  raft() {
    if (this.built) return this.built;
    const [x, z] = Built, [lx, lz] = Lie, high = (a, b) => this.high(x + a, z + b), ahead = [lx, (high(lx, lz) - high(-lx, -lz)) / 2, lz], side = [lz, (high(lz, -lx) - high(-lz, lx)) / 2, -lx], unit = (v) => v.map((q) => q / Math.hypot(...v)), f = unit(ahead), r = unit(side), pose = Object.assign(Object.create(Pose.prototype), { at: [x, high(0, 0) + 0.28, z], axes: [r, unit([f[1] * r[2] - f[2] * r[1], f[2] * r[0] - f[0] * r[2], f[0] * r[1] - f[1] * r[0]]), f] });
    return (this.built = { pose, drawn: this.voyage.hers.unmasted(pose) });
  }

  get at() {
    const { at } = this.place.body;
    return [at[0], at[2]];
  }

  get held() {
    return this.end > 0;
  }

  get busy() {
    return this.held || this.cheer > 0 || this.walking > 0 || performance.now() - (this.letAt ?? -1e9) < 25000;
  }

  tells() {
    return [this.round, this.end, this.stamp, ...this.ends.flat().map((v) => Math.round((v - 1000) * 100))];
  }

  hears() {
    this.mates = [];
    for (const f of this.voyage.page.together.friends.values()) {
      const m = f.said?.mast;
      if (!m || !f.at || f.said.on || m[0] !== this.round) continue;
      const ends = [[m[3], m[4]], [m[5], m[6]]].map((e) => e.map((v) => v / 100 + 1000));
      if (m[1]) this.mates.push({ f, end: m[1], me: f.said.me, ends });
      if (m[2] > this.stamp && !this.held) Object.assign(this, { stamp: m[2], ends });
    }
    const same = this.mates.find((m) => m.end === this.end && m.me < this.voyage.me);
    if (same) this.end = 0;
  }

  handOf(at, yaw) {
    const { InHand: a, Beside: s } = LongMast$, [n, c] = [Math.sin(yaw), Math.cos(yaw)];
    return [at[0] + n * a + c * s, at[1] + c * a - n * s];
  }

  step(dt) {
    this.listens();
    this.hears();
    this.returns(dt);
    this.goes(dt);
    const { state } = this.voyage.page, afoot = !this.voyage.on && this.place.body.stands !== undefined, mate = this.mates.find((m) => m.end !== this.end), other = this.end ? 2 - this.end : 0;
    if (this.held && (!afoot || this.place.body.swims)) this.lets();
    this.caught(dt);
    if (this.held) {
      this.pace = LongMast$.Pace(!mate);
      if (mate) {
        const to = flat(LongMast$.Keeps(xy(this.at), xy([mate.f.at[0], mate.f.at[2]]))), by = to.map((v, i) => v - this.at[i]), off = Math.hypot(...by), most = off > 0.01 ? Math.min(1, (3 * dt) / off) : 0;
        if (most) this.place.body.move(by[0] * most, by[1] * most);
      }
      const hand = mate ? flat(LongMast$.HeldBy(xy(this.at), xy([mate.f.at[0], mate.f.at[2]]))) : this.handOf(this.at, state.yaw);
      this.ends[this.end - 1] = hand;
      this.ends[other] = mate ? flat(LongMast$.HeldBy(xy([mate.f.at[0], mate.f.at[2]]), xy(this.at))) : flat(LongMast$.Drags(xy(hand), xy(this.ends[other])));
      this.waits = this.ready ? this.waits + dt : 0;
      if (this.waits > Rests) this.lays(mate?.f);
    } else for (const m of this.mates) {
      const theirs = [m.f.at[0], m.f.at[2]], two = this.mates.find((o) => o.end !== m.end);
      this.ends[m.end - 1] = two ? flat(LongMast$.HeldBy(xy(theirs), xy([two.f.at[0], two.f.at[2]]))) : this.handOf(theirs, m.f.figure.yaw);
      if (!two) this.ends[2 - m.end] = flat(LongMast$.Drags(xy(this.ends[m.end - 1]), xy(this.ends[2 - m.end])));
    }
    this.cheers(dt);
    this.signs(afoot);
  }

  caught(dt) {
    const { state } = this.voyage.page, pushes = this.held && !!state.stick;
    if (!pushes || !this.caughtAt || far(this.at, this.caughtAt) > Budges) return void Object.assign(this, { caughtAt: pushes ? this.at : null, caughtFor: 0 });
    this.caughtFor += dt;
    if (this.caughtFor < Caught) return;
    Object.assign(this, { caughtAt: null, caughtFor: 0 });
    this.voyage.says('The mast is caught on something. Go round, or <b>let go</b> and take it again.', 6);
  }

  returns(dt) {
    const lies = !this.held && !this.mates.length && !this.walking && this.ends.some((e, i) => far(e, Lies[i]) > 0.5);
    this.left = lies && globalThis.walkSite?.isCommon && this.voyage.key === 'home-village' ? (this.left ?? 0) + dt : 0;
    if (this.left < Returns) return;
    Object.assign(this, { ends: Lies.map((e) => [...e]), stamp: this.stamp + 1, left: 0 });
    this.voyage.told_ = -9;
  }

  goes(dt) {
    const { voyage: v } = this;
    if (this.cheer > Cheers - 2.4 && !v.ownWay && !v.on) {
      v.facesBy(...Crutch, 3);
      v.page.state.pitch += (-0.16 - v.page.state.pitch) * (1 - Math.exp(-dt * 3));
    }
    if (!this.walking) return;
    this.walking -= dt;
    const free = this.held ? null : this.free(), there = this.held ? this.ready : !free || LongMast$.Reaches(xy(this.at), xy(this.ends[free.e - 1]));
    if (there || this.walking <= 0 || v.on || v.ownWay) {
      v.walksOn(false);
      if (free && this.walking > 0 && !v.on && !v.ownWay) this.takes(free.e);
      this.walking = 0;
      return;
    }
    this.walksRound(dt, free ? this.ends[free.e - 1] : this.at[1] < Past[1] - 1 ? Past : this.at[1] < ByTheRack[1] - 0.6 ? ByTheRack : Crutch);
  }

  walksRound(dt, [x, z]) {
    this.voyage.walksTo([x, z], dt);
  }

  get ready() {
    return this.held && LongMast$.OnItsCrutches(xy(this.ends[0]), xy(this.ends[1]), xy(Crutch));
  }

  lays(mate) {
    const who = [this.voyage.page.state.who, mate?.said.who ?? -1];
    this.laid = [...this.laid, who].slice(-Most);
    globalThis.partyLine?.leaves?.(who);
    this.again();
    Object.assign(this, { waits: 0, cheer: Cheers, done: true });
    this.voyage.morning?.noise('goes in');
    this.letAt = performance.now();
    this.voyage.told_ = -9;
  }

  takes(end) {
    this.end = end;
    this.voyage.told_ = -9;
    this.voyage.morning?.noise('takes');
    return true;
  }

  tapped(x, y) {
    const at = globalThis.document?.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [x, y];
    if (!this.restAt || Math.hypot(at[0] - this.restAt[0], at[1] - this.restAt[1]) > 56) return this.lets();
    this.walking = Walks;
    return true;
  }

  lets() {
    if (!this.held) return false;
    Object.assign(this, { end: 0, walking: 0, letAt: performance.now(), stamp: this.stamp + 1, waits: 0 });
    this.voyage.told_ = -9;
    this.voyage.morning?.noise('falls');
    return true;
  }

  free() {
    return [1, 2].filter((e) => !this.mates.some((m) => m.end === e)).map((e) => ({ e, far: far(this.at, this.ends[e - 1]) })).sort((a, b) => a.far - b.far)[0] ?? null;
  }

  high(x, z, up = 0) {
    return Math.max(this.place.town.heightAt(x, z), this.place.town.facts.water) + up;
  }

  signs(afoot) {
    const { morning: m } = this.voyage, screen = (p) => this.voyage.shownAt(p), rim = (p, near) => {
      if (p[0] >= 1e8) return near ? [innerWidth / 2, innerHeight - 120] : null;
      return kept(p);
    };
    this.signAt = this.dropAt = null;
    if (!this.held) this.ring.offers(null);
    const touch = this.voyage.page.touch, free = this.held ? null : this.free(), beside = this.held || (free && LongMast$.Reaches(xy(this.at), xy(this.ends[free.e - 1])));
    if (!afoot && this.showing) {
      this.showing = false;
      this.ring.on(null);
    }
    if (!afoot || (m && !beside && (m.greets >= 0 || (m.met && !m.done && m.met.t < 7)))) return;
    if (this.held) {
      const p = screen([Crutch[0], this.high(...Crutch, 1.1), Crutch[1]]);
      this.dropAt = touch ? kept([innerWidth / 2, innerHeight]) : null;
      this.ring.offers(this.dropAt, 'drops');
      this.restAt = p[0] < 1e8 ? rim(p) : rim([this.turnsRight(Crutch) ? 1e4 : -1e4, innerHeight / 2]);
      return void this.ring.on(this.restAt, 'rests');
    }
    if (!free || free.far > Shows || (this.done && free.far > 9)) {
      if (this.showing) this.ring.on(null);
      this.showing = false;
      return;
    }
    const end = this.ends[free.e - 1], near = LongMast$.Reaches(xy(this.at), xy(end)), p = screen([end[0], this.high(...end, 0.15), end[1]]);
    const at = near ? rim(p, true) : p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth ? rim(p) : rim([this.turnsRight(end) ? 1e4 : -1e4, innerHeight / 2]);
    const inView = p[0] > 0 && p[0] < innerWidth;
    this.shownFor = near ? 0 : this.shownFor + this.voyage.real;
    if (this.shownFor > Insists && !inView) {
      if (this.showing) this.ring.on(null);
      return void (this.showing = false);
    }
    Object.assign(this, { signAt: at, showing: true });
    this.ring.on(at, near ? (touch ? 'finger' : 'mouse') : 'pole');
  }

  turnsRight([x, z]) {
    const [a, b] = this.at, { yaw } = this.voyage.page.state, off = Math.atan2(x - a, z - b) - yaw;
    return Math.sin(off) > 0;
  }

  pressed(t, mouse) {
    if (this.voyage.on) return false;
    if (this.held) return this.dropAt && Math.hypot(t.x - this.dropAt[0], t.y - this.dropAt[1]) < 44 ? this.lets() : mouse ? this.tapped(t.x, t.y) : false;
    const at = globalThis.document?.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y], free = this.signAt && this.free();
    if (!free) return false;
    const near = LongMast$.Reaches(xy(this.at), xy(this.ends[free.e - 1])), off = Math.hypot(at[0] - this.signAt[0], at[1] - this.signAt[1]);
    if (off > (near ? (mouse ? 200 : 70) : 46)) return false;
    if (near) return this.takes(free.e);
    this.walking = Walks;
    return true;
  }

  cheers(dt) {
    if (this.cheer <= 0) return;
    const { spot } = this, folk = this.place.life?.all.filter((v) => !v.way && v.last && ['stand', 'keep'].includes(v.kind) && far([v.last[0], v.last[2]], spot) < 34) ?? [];
    this.cheer -= dt;
    for (const v of folk) {
      if (this.cheer > 0) {
        v.wasP ??= v.p;
        if (v.p.a?.[0] !== 'cheering, standing') Object.assign(v, { p: { ...v.p, a: ['cheering, standing'] }, beat: -1, turn: Math.atan2(spot[0] - v.last[0], spot[1] - v.last[2]) });
      } else if (v.wasP) Object.assign(v, { p: v.wasP, wasP: undefined, beat: -1 });
    }
  }

  hands() {
    for (const m of this.mates) {
      const e = this.ends[m.end - 1], o = this.ends[2 - m.end], l = far(e, o) || 1, at = (k) => [e[0] + ((o[0] - e[0]) / l) * k, this.high(e[0], e[1], Hand), e[1] + ((o[1] - e[1]) / l) * k];
      m.f.figure.reaches = [at(0.02), at(0.3)];
    }
  }

  shaped(gl, eye) {
    const { voyage: v } = this, limbs = [], put = (a, b, wide, tint, even = 0) => limbs.push([a, b, wide, tint, even]), pole = (a, b) => {
      put(a, b, Wide, Pole);
      return (k, wide, long, tint) => {
        const p = a.map((x, i) => x + (b[i] - x) * k), w = b.map((x, i) => (x - a[i]) / LongMast$.Long);
        put(p, p.map((x, i) => x + w[i] * long), wide, tint, 1);
      };
    }, [lx, lz] = Lie, tint = (c) => c.map((x) => (x / 255) ** 2.2), dye = (who) => {
      const hex = Who[who]?.mark ?? '#ffffff';
      return tint([1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16)));
    }, level = this.high(...Crutch, High);
    for (const s of [-1.3, 1.3]) {
      const x = Crutch[0] + lx * s, z = Crutch[1] + lz * s;
      for (const q of [-1, 1]) put([x - lz * 0.42 * q, this.high(x, z, -0.25), z + lx * 0.42 * q], [x + lz * 0.5 * q, level + 0.28, z - lx * 0.5 * q], 0.045, Wood);
      put([x - lz * 0.5, level - 0.06, z + lx * 0.5], [x + lz * 0.5, level - 0.06, z - lx * 0.5], 0.035, Wood);
    }
    this.laid.forEach(([a, b], i) => {
      const row = Math.floor(i / 5), across = ((i % 5) - 2) * 0.115 + (row ? 0.05 : 0), y = level + 0.02 + row * 0.1, end = (s) => [Crutch[0] + lx * s + lz * across, y, Crutch[1] + lz * s - lx * across], band = pole(end(-LongMast$.Long / 2), end(LongMast$.Long / 2));
      for (const [who, k] of [[a, 0.31], [b, 0.64]]) if (who >= 0) {
        band(k, Wide + 0.022, 0.3, dye(who));
        const [x, h, z] = end((k - 0.5) * LongMast$.Long + 0.15);
        for (const q of [-0.05, 0.06]) put([x + lx * q, h, z + lz * q], [x + lx * q * 2 + lz * 0.05, h - 0.42 - q, z + lz * q * 2 - lx * 0.05], 0.016, dye(who), 1);
      }
    });
    const holds = (e) => this.end === e || this.mates.some((m) => m.end === e), ends = this.ends.map(([x, z], i) => [x, this.high(x, z, holds(i + 1) ? Hand : 0.06), z]);
    pole(...ends);
    const arms = [];
    if (this.held) {
      const { yaw, who } = v.page.state, { skin, look } = Who[who], s = Math.sin(yaw), c = Math.cos(yaw), hand = ends[this.end - 1], other = ends[2 - this.end], way = other.map((x, i) => x - hand[i]), l = Math.hypot(...way) || 1;
      for (const q of [-1, 1]) arms.push({ shoulder: [eye[0] + c * 0.2 * q, eye[1] - 0.3, eye[2] - s * 0.2 * q], hand: hand.map((x, i) => x + (way[i] / l) * (q > 0 ? 0.05 : 0.22)), skin: tint(skin), sleeve: tint(look), along: way.map((x) => x / l) });
    }
    (this.arms ??= new Arms(gl)).shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, limbs);
    return this.arms;
  }
}
