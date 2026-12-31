// Friends in the same town: what one says of oneself to the others there and what is believed of what they say (Said), a friend's way made smooth again from what arrives late, seldom or not at all (Motion), the friend as a whole person whose feet go as far as they do (Friend), and the room that carries it (Together). Whoever is alone has everything but the others.
import { Figure, RunStride, SeatHigh, Stride } from './people.js';

export const Doings = ['walk', 'air', 'swim', 'sit', 'seat', 'climb'];
export const Who = [
  { build: 0, look: [160, 58, 48], skin: [174, 126, 88], hair: [29, 22, 18], mark: '#f0705c' },
  { build: 1, look: [44, 108, 130], skin: [228, 187, 149], hair: [128, 62, 34], mark: '#4fb8d8' },
  { build: 2, look: [196, 146, 40], skin: [107, 69, 48], hair: [22, 17, 16], mark: '#f2c14a' },
  { build: 4, look: [104, 70, 140], skin: [78, 52, 38], hair: [30, 22, 18], mark: '#b48cf0' },
  { build: 5, look: [66, 122, 66], skin: [207, 159, 114], hair: [60, 38, 24], mark: '#7ccf78' },
  { build: 6, look: [190, 100, 44], skin: [234, 196, 163], hair: [204, 199, 189], mark: '#f59a4c' },
  { build: 8, look: [40, 90, 160], skin: [144, 101, 69], hair: [29, 22, 18], mark: '#6f9cf5' },
  { build: 9, look: [180, 72, 110], skin: [239, 205, 182], hair: [153, 104, 58], mark: '#f28ab4' },
  { build: 5, look: [226, 220, 204], skin: [107, 69, 48], hair: [29, 22, 18], mark: '#ffffff' },
  { build: 9, look: [52, 56, 66], skin: [207, 159, 114], hair: [22, 17, 16], mark: '#8d97a6' },
  { build: 4, look: [30, 150, 132], skin: [228, 187, 149], hair: [204, 199, 189], mark: '#2fd0b4' },
  { build: 6, look: [120, 84, 52], skin: [78, 52, 38], hair: [22, 17, 16], mark: '#b98a5e' },
  { build: 1, look: [176, 200, 72], skin: [144, 101, 69], hair: [29, 22, 18], mark: '#c9ea55' },
  { build: 0, look: [206, 160, 206], skin: [234, 196, 163], hair: [153, 104, 58], mark: '#ecb8f2' },
  { build: 8, look: [126, 30, 44], skin: [239, 205, 182], hair: [128, 62, 34], mark: '#c23a58' },
  { build: 2, look: [44, 52, 118], skin: [174, 126, 88], hair: [60, 38, 24], mark: '#4d5ce0' },
];
const MostFriends = 20, Turn = Math.PI * 2, Far = 6;

export const turnTo = (from, to) => ((((to - from + Math.PI) % Turn) + Turn) % Turn) - Math.PI;
const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u));
const number = (v, lo, hi) => typeof v === 'number' && Number.isFinite(v) && v >= lo && v <= hi;
const whole = (v, hi) => Number.isInteger(v) && v >= 0 && v <= hi;

export function bounds(town) {
  const g = town.grids[0], w = town.facts.water;
  return { lo: [g.x - 60, w - 9, g.z - 60], hi: [g.x + g.wide * g.step + 60, w + 160, g.z + g.deep * g.step + 60] };
}

const roped = (r) => (Array.isArray(r) && r.length >= 7 && r.length <= 80 && r.every((v) => typeof v === 'number' && Number.isFinite(v) && Math.abs(v) < 1e13) ? [...r] : null);
const sitting = (s) => (Array.isArray(s) && s.length === 3 && whole(s[0], 63) && number(s[1], 1, 60) && number(s[2], 0, 1e7) ? [s[0], s[1], s[2]] : [0, 1, 0]);

export function believed(p, within) {
  if (!p || typeof p !== 'object' || !Array.isArray(p.at) || p.at.length !== 3) return null;
  if (!p.at.every((v, i) => number(v, within.lo[i], within.hi[i])) || !number(p.yaw, -1e6, 1e6) || !number(p.pitch, -2, 2) || !number(p.s, 0, 1e9) || !Doings.includes(p.doing) || !whole(p.who, Who.length - 1)) return null;
  const hour = Array.isArray(p.hour) && p.hour.length === 2 && number(p.hour[0], 0, 2) && whole(p.hour[1], 1e9) ? [p.hour[0], p.hour[1]] : null;
  const evening = Array.isArray(p.evening) && p.evening.length === 2 && number(p.evening[0], -100, 1e6) && whole(p.evening[1], 1e9) ? [p.evening[0], p.evening[1]] : null;
  return { at: [...p.at], yaw: p.yaw % Turn, pitch: p.pitch, s: p.s, doing: p.doing, who: p.who, waves: whole(p.waves, 1e6) ? p.waves : 0, high: number(p.high, 0.2, 0.75) ? p.high : SeatHigh, found: whole(p.found, 31) ? p.found : 0, hour, evening, sits: sitting(p.sits), ...(roped(p.rope) ? { rope: roped(p.rope) } : {}) };
}

export class Motion {
  constructor() {
    Object.assign(this, { kept: [], late: null, delay: 0.14, gap: 0.05, err: [0, 0, 0], out: null });
  }

  push(state, now) {
    const last = this.kept.at(-1);
    if (last && state.s <= last.s) {
      if (last.s - state.s < 2) return;
      this.kept = [];
      this.late = null;
    }
    const late = now - state.s;
    this.late = this.late === null ? late : Math.min(this.late + 0.002, late);
    if (last && this.kept.length) {
      const gap = state.s - last.s;
      if (gap > 1.2) this.kept.push({ ...last, s: state.s - Math.min(this.gap * 1.2, 0.3) });
      else this.gap = Math.max(gap + Math.max(0, late - this.late), this.gap * 0.97);
    }
    this.kept.push(state);
    while (this.kept.length > 40) this.kept.shift();
  }

  raw(s) {
    const k = this.kept, n = k.length;
    if (s <= k[0].s) return { ...k[0], at: [...k[0].at] };
    const speed = (i) => {
      const a = k[Math.max(0, i - 1)], b = k[Math.min(n - 1, i + 1)], c = k[i], v = [0, 0, 0];
      if (a === c || b === c) return a === b ? v : v.map((_, j) => (b.at[j] - a.at[j]) / Math.max(1e-3, b.s - a.s));
      const p = Math.max(1e-3, c.s - a.s), q = Math.max(1e-3, b.s - c.s);
      return v.map((_, j) => {
        const u = (c.at[j] - a.at[j]) / p, w = (b.at[j] - c.at[j]) / q;
        return u * w <= 0 ? 0 : (u * q + w * p) / (p + q);
      });
    };
    let i = n - 1;
    while (i > 0 && k[i].s > s) i--;
    const a = k[i], b = k[i + 1];
    if (!b) {
      const on = Math.min(s - a.s, 0.4), go = on - (on * on) / 0.8, v = n > 1 ? speed(i) : [0, 0, 0];
      return { ...a, at: a.at.map((x, j) => x + v[j] * go) };
    }
    const d = b.s - a.s, u = (s - a.s) / d;
    if (Math.hypot(...a.at.map((x, j) => b.at[j] - x)) > Far) return { ...(u < 0.5 ? a : b), at: [...(u < 0.5 ? a : b).at], leapt: true };
    const va = speed(i), vb = speed(i + 1), u2 = u * u, u3 = u2 * u;
    return {
      ...(u < 0.5 ? a : b), yaw: a.yaw + turnTo(a.yaw, b.yaw) * u, pitch: a.pitch + (b.pitch - a.pitch) * u,
      at: a.at.map((x, j) => (2 * u3 - 3 * u2 + 1) * x + (u3 - 2 * u2 + u) * d * va[j] + (3 * u2 - 2 * u3) * b.at[j] + (u3 - u2) * d * vb[j]),
    };
  }

  step(now, dt) {
    if (!this.kept.length) return null;
    const want = Math.min(0.75, this.gap * 1.25 + 0.03);
    this.delay += Math.max(-0.06 * dt, Math.min(0.12 * dt, want - this.delay));
    const r = this.raw(now - this.late - this.delay), o = this.out;
    if (!o) return (this.out = { ...r, near: r.at });
    const next = this.raw(now - this.late - this.delay - dt), off = Math.hypot(...r.at.map((x, j) => x - o.at[j]));
    if (off > Far) this.err = [0, 0, 0];
    else {
      for (let j = 0; j < 3; j++) {
        const jump = o.raw === undefined ? 0 : o.raw[j] - next.at[j];
        this.err[j] = (this.err[j] + jump) * Math.exp(-dt * 5);
      }
    }
    const leapt = off > Far, close = leapt ? 1 : 1 - Math.exp(-dt * 20), near = r.at.map((x, j) => o.near[j] + (x + this.err[j] - o.near[j]) * close), at = near.map((x, j) => o.at[j] + (x - o.at[j]) * close), ease = 1 - Math.exp(-dt * 14);
    return (this.out = { ...r, raw: r.at, near, at, leapt, yaw: leapt ? r.yaw : o.yaw + turnTo(o.yaw, r.yaw) * ease, pitch: o.pitch + (r.pitch - o.pitch) * ease });
  }
}

function figureOf(folk, who) {
  const w = Who[who], build = folk.plain ? 0 : w.build, wears = folk.builds[build].wears.map((c) => c);
  wears[0] = w.skin;
  wears[1] = w.hair;
  wears[5] = wears[6] = w.look;
  if (wears[2]) wears[2] = w.look;
  return new Figure(folk, build, wears);
}

export class Friend {
  constructor(folk, who) {
    this.who = who;
    this.figure = figureOf(folk, who);
    this.motion = new Motion();
    this.pace = 0;
    this.phase = 0;
    this.waves = null;
    this.stood = 0;
  }

  becomes(folk) {
    const was = this.figure, is = (this.figure = figureOf(folk, this.who)), named = (i) => folk.act[was.folk.acts[i].name].i;
    for (const k of ['at', 'yaw', 'headYaw', 'headPitch', 'time', 'wasTime', 'share', 'seat', 'wasSeat', 'overTime', 'overShare', 'floats', 'deck', 'reaches', 'sheets']) is[k] = was[k];
    Object.assign(is, { now: named(was.now), was: named(was.was), over: was.over < 0 ? -1 : named(was.over) });
  }

  heard(state, now) {
    this.said = state;
    if (this.waves !== null && state.waves !== this.waves) this.greets();
    this.waves = state.waves;
    this.motion.push(state, now);
  }

  greets() {
    Object.assign(this.figure, { over: this.figure.folk.act['hailing, standing'].i, overTime: 0 });
  }

  step(now, dt) {
    const m = this.motion.step(now, dt), f = this.figure;
    if (!m) return false;
    const was = this.at ?? m.at;
    this.at = m.at;
    this.vel = m.leapt ? [0, 0, 0] : m.at.map((v, i) => (v - was[i]) / Math.max(dt, 1e-3));
    this.posed(m, m.leapt ? [0, 0, 0] : m.at.map((v, i) => v - was[i]), dt);
    f.at = [...m.at];
    return true;
  }

  posed(m, gone, dt) {
    const f = this.figure, share = f.frame.share * f.size, flat = Math.hypot(gone[0], gone[2]), speed = flat / Math.max(dt, 1e-3);
    this.pace += (speed - this.pace) * (1 - Math.exp(-dt * 12));
    const acts = f.folk.act, heading = Math.atan2(gone[0], gone[2]), off = turnTo(m.yaw, heading), back = Math.abs(off) > 1.9, moves = this.pace > 0.12;
    if (this.first === undefined) {
      this.first = false;
      f.yaw = m.yaw;
    }
    let name = 'standing easy', body = f.yaw, quick = 9;
    f.floats = m.doing === 'swim' || m.doing === 'air' || m.doing === 'climb';
    if (m.doing === 'swim') {
      name = this.pace > 0.35 ? 'swimming' : 'treading water';
      body = this.pace > 0.35 ? heading : m.yaw;
      quick = 5;
    } else if (m.doing === 'sit' || m.doing === 'seat') {
      name = m.doing === 'sit' ? 'arms round the knees, knees up' : 'hands on the knees, on a seat';
      this.sat ??= m.yaw;
      body = this.sat;
    } else if (m.doing === 'climb') {
      name = 'climbing';
      body = m.yaw;
    } else if (m.doing === 'air') {
      name = 'leaping';
      if (moves) body = back ? heading + Math.PI : heading;
    } else if (moves) {
      this.runs = this.pace > (this.runs ? 2.1 : 2.6);
      name = this.runs ? 'chasing' : 'walking';
      body = flat > 1e-4 ? (back ? heading + Math.PI : heading) : f.yaw;
    } else if (Math.abs(turnTo(f.yaw, m.yaw)) > 0.9 || this.turns) {
      body = m.yaw;
      quick = 6;
      this.turns = Math.abs(turnTo(f.yaw, m.yaw)) > 0.12;
    }
    if (m.doing !== 'sit' && m.doing !== 'seat') this.sat = undefined;
    if (moves) this.turns = false;
    f.does(name, name === 'walking' || name === 'chasing' ? this.phase * acts[name].seconds : 0, m.high ?? SeatHigh);
    f.yaw += turnTo(f.yaw, body) * (1 - Math.exp(-dt * quick));
    const one = f.folk.acts[f.now], stride = one.name === 'chasing' ? RunStride : Stride;
    if (one.name === 'walking' || one.name === 'chasing') {
      this.phase += ((back ? -1 : 1) * flat) / (stride * share);
      f.time = this.phase * one.seconds;
    } else if (one.name === 'climbing') f.time += dt;
    else f.time += dt * (one.name === 'swimming' ? Math.min(1.5, 0.6 + this.pace * 0.5) : 1);
    if (f.share < 1) f.wasTime += dt * 0.5;
    f.share = Math.min(1, f.share + dt / (one.name === 'climbing' || one.name === 'leaping' ? 0.16 : 0.32));
    f.headYaw += (Math.max(-1.25, Math.min(1.25, turnTo(f.yaw, m.yaw))) - f.headYaw) * (1 - Math.exp(-dt * 10));
    f.headPitch += (Math.max(-0.7, Math.min(0.7, m.pitch)) - f.headPitch) * (1 - Math.exp(-dt * 10));
    if (f.over >= 0) {
      const hail = f.folk.acts[f.over], left = hail.seconds - f.overTime;
      f.overTime += dt;
      f.overShare = Math.min(f.overTime / 0.3, left / 0.3, 1);
      if (left <= 0) Object.assign(f, { over: -1, overShare: 0 });
    }
    return soft(f.share);
  }
}

export class Together {
  constructor({ onChange = () => {}, clock = () => performance.now() / 1000 } = {}) {
    Object.assign(this, { onChange, clock, friends: new Map(), lobby: new Map(), room: null, here: null, unseen: new Set(), turn: 0, reached: false, me: '' });
  }

  async start() {
    try {
      this.room = (await window.claude?.use?.('room')) ?? null;
      if (!this.room) return;
      this.room.onPeers(({ peers }) => {
        this.lobby.clear();
        for (const p of peers) if (!p.sameTab && typeof p.presence?.town === 'string') this.lobby.set(p.peer, p.presence.town);
        this.onChange();
      }, () => {});
      if (this.wants) await this.enter(...this.wants);
    } catch {
      this.room = null;
    }
    this.onChange();
  }

  async enter(key, town, folk, name = key) {
    this.wants = [key, town, folk, name];
    if (this.here && this.name === name) {
      Object.assign(this, { within: bounds(town), folk });
      this.room?.presence({ town: key })?.catch?.(() => {});
      return this.onChange();
    }
    const turn = ++this.turn;
    this.out();
    if (!this.room) return;
    this.room.presence({ town: key })?.catch?.(() => {});
    for (let i = 0; i < 4 && turn === this.turn; i++) {
      try {
        const here = await this.room.join(name);
        if (turn !== this.turn) return void here.leave();
        this.here = here;
        this.name = name;
        this.within = bounds(town);
        this.folk = folk;
        const gone = () => {
          if (this.here !== here) return;
          this.friends.clear();
          this.here = null;
          this.reached = false;
          this.onChange();
        };
        this.stops = [here.onPeers((c) => this.here === here && this.heard(c), gone), here.onConnection((on) => {
          if (this.here !== here) return;
          clearTimeout(this.lost);
          if (on) this.reached = true;
          else this.lost = setTimeout(() => {
            this.reached = false;
            this.friends.clear();
            this.onChange();
          }, 2000);
          this.onChange();
        }, gone)];
        return this.onChange();
      } catch (e) {
        if (e?.code === 'not_permitted' || e?.code === 'not_granted' || e?.code === 'revoked') return;
        await new Promise((r) => setTimeout(r, 3000 * (i + 1)));
      }
    }
  }

  out() {
    clearTimeout(this.lost);
    for (const s of this.stops ?? []) s();
    this.stops = [];
    this.friends.clear();
    this.here?.leave()?.catch?.(() => {});
    this.here = null;
    this.reached = false;
  }

  leave() {
    this.turn++;
    this.wants = null;
    this.out();
    this.room?.presence({ town: null })?.catch?.(() => {});
    this.onChange();
  }

  heard({ peers }) {
    const now = this.clock(), seen = new Set();
    for (const p of peers) {
      if (p.sameTab) {
        this.me = String(p.peer);
        continue;
      }
      if (this.unseen.has(p.peer)) continue;
      const state = this.reads ? this.reads(p.presence) : this.elsewhere(p.presence) ? null : believed(p.presence, this.within);
      if (state) this.told?.(p.peer, state, now, this.friends.get(p.peer)?.last !== p.presence);
      if (!state || state.hidden || (seen.size >= MostFriends && !this.friends.has(p.peer))) continue;
      seen.add(p.peer);
      let f = this.friends.get(p.peer);
      if (!f || f.who !== state.who) this.friends.set(p.peer, (f = this.makes ? this.makes(this.folk, state.who) : new Friend(this.folk, state.who)));
      if (f.last === p.presence) continue;
      f.last = p.presence;
      f.heard(state, now);
      this.hourSaid?.(state.hour, String(p.peer) < this.me);
      this.eveningSaid?.(state.evening);
      this.foundSaid?.(state.found);
    }
    const own = [...this.friends].filter(([, f]) => f.said?.own).map(([k]) => k);
    for (const k of own) seen.add(k);
    this.stay?.(new Set([...peers.map((p) => p.peer).filter((p) => !this.unseen.has(p)), ...own]));
    const were = this.friends.size;
    for (const k of this.friends.keys()) if (!seen.has(k)) this.friends.delete(k);
    if (were !== this.friends.size || were !== this.count) {
      this.count = this.friends.size;
      this.onChange();
    }
  }

  elsewhere(p) {
    if (p?.raft && p.her) this.sees?.();
    return !!p?.place && p.place !== this.wants?.[0];
  }

  tell(state) {
    this.here?.presence(state)?.catch?.(() => {});
  }

  step(dt) {
    const now = this.clock(), out = [];
    for (const f of this.friends.values()) if (f.step(now, dt)) out.push(f);
    return out;
  }

  in(key) {
    let n = 0;
    for (const t of this.lobby.values()) if (t === key) n++;
    return n;
  }
}
