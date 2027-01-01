// The others on the raft and in the water beside her: what a page says of its own sailor and what is believed of another's (said, told), somebody seen on a deck that tilts, seated at the oar, with the rope in their hand, pointing, reaching for one who fell in, or swimming (Mate); and the rafts of people one does not sail with (Other). Who has the oar, and whose word counts, is the rules' to say (Crew).
import { Friend, Motion, Who, turnTo } from './friends.js';
import { SeatHigh as FolkSeat } from './people.js';
import { HerWord$ } from './crew.js';
import { sound } from './drift.js';
import { isMast } from './longmast.js';
import { isFolk } from './folk.js';
import { isCargo, isFire, isLamp, isPair, isSalt, Towns } from './ports.js';

export const Stands = 0, AtTheOar = 1, Sits = 2;
export const Rooms = { 'the-cay': 'the-crossing', 'home-village': 'the-crossing', ...Object.fromEntries(Towns.map((key) => [key, 'the-crossing'])) };
const Sea = 1.25, Low = 0.26, Far = 2e7, Points = 2.8, Hails = 2.4;
const whole = (v, hi, lo = 0) => Number.isInteger(v) && v >= lo && v <= hi, row = (a, n, hi) => Array.isArray(a) && a.length === n && a.every((v) => whole(v, hi, -hi));

export const said = ({ on, local, yaw, pitch, how, works, sheet, lean, sea, by = null }) => {
  const round = (v, k) => Math.round(v * k);
  if (on === 'raft') return { aboard: [round(local[0], 100), round(local[2], 100), round(yaw, 1000), round(pitch, 1000), how, works ? 1 : 0, sheet < 0 ? -1 : round(sheet, 10), round(lean, 100)], swims: null, by: null, at: null };
  return { by: by && [round(by.x, 100), round(by.y, 100)], swims: [round(sea[0], 100), round(sea[1], 100), round(yaw, 1000), round(pitch, 1000)], aboard: null, at: null };
};

export function believedAtSea(p) {
  if (!p || typeof p !== 'object' || !whole(p.me, 2 ** 31 - 1, 1)) return null;
  const her = p.her && Array.isArray(p.her) && p.her.length === HerWord$.Long && p.her.every((v) => whole(v, 2 ** 31 - 1, -(2 ** 31))) && HerWord$.Sound(p.her) ? p.her : null;
  const out = { me: p.me, raft: whole(p.raft, 1e6) ? p.raft : 0, term: whole(p.term, 1e6) ? p.term : 0, turn: whole(p.turn, 1e6) ? p.turn : 0, her, pulls: whole(p.pulls, 2 ** 31 - 1) ? p.pulls : 0, on: null, place: typeof p.place === 'string' ? p.place : null, dawn: row(p.dawn, 3, 36000) && p.dawn[1] >= 0 ? p.dawn : null, day: whole(p.day, 1e6) ? p.day : null, mast: isMast(p.mast) ? p.mast : null, lamp: isLamp(p.lamp) ? p.lamp : null, fire: isFire(p.fire) ? p.fire : null, salt: isSalt(p.salt) ? p.salt : null, red: p.red === 1, folk: isFolk(p.folk) ? p.folk : null, glass: isCargo(p.glass) ? p.glass : null, bears: isPair(p.bears) ? p.bears : null, white: p.white === 1, knees: p.knees === 1, drift: p.drift && sound(p.drift) ? p.drift : null, furls: row(p.furls, 2, 1e6) ? p.furls : null, points: row(p.points, 3, 1e6) ? p.points : null, there: row(p.there, 4, Far) ? p.there : null, cry: row(p.cry, 2, 1e9) ? p.cry : null, sees: row(p.sees, 2, 2 ** 31 - 1) ? p.sees : null, rows: row(p.rows, 3, 1e6) ? [p.rows[0] ? 1 : 0, p.rows[1], Math.max(-100, Math.min(100, p.rows[2]))] : null };
  const person = typeof p.s === 'number' && Number.isFinite(p.s) && whole(p.who, Who.length - 1) ? { s: p.s, who: p.who, waves: whole(p.waves, 1e6) ? p.waves : 0, found: whole(p.found, 31) ? p.found : 0, high: Low, hour: null, evening: null } : null;
  if (person && Array.isArray(p.hour) && typeof p.hour[0] === 'number' && p.hour[0] >= 0 && p.hour[0] <= 2 && whole(p.hour[1], 1e9)) person.hour = [p.hour[0], p.hour[1]];
  if (person && out.raft && row(p.aboard, 8, 1e6) && Math.abs(p.aboard[0]) < 250 && Math.abs(p.aboard[1]) < 300 && Math.abs(p.aboard[7]) < 200) {
    const [x, z, yaw, pitch, how, works, sheet, lean] = p.aboard;
    return Object.assign(out, person, { on: 'raft', frame: `raft ${out.raft}`, at: [x / 100, 0.02, z / 100], yaw: yaw / 1000, pitch: Math.max(-1.6, Math.min(1.6, pitch / 1000)), how, works: works === 1, sheet: sheet < 0 ? -1 : sheet / 10, lean: lean / 100, doing: how === Stands ? 'walk' : 'seat' });
  }
  if (person && row(p.swims, 4, Far)) {
    const [x, z, yaw, pitch] = p.swims;
    const by = out.raft && row(p.by, 2, 2500) ? p.by : null;
    return Object.assign(out, person, { on: 'sea', frame: by ? `beside ${out.raft}` : 'sea', at: by ? [by[0] / 100, 0, by[1] / 100] : [x / 100, 0, z / 100], yaw: yaw / 1000, pitch: Math.max(-1.6, Math.min(1.6, pitch / 1000)), doing: 'swim' });
  }
  return out;
}

export const turnAfter = (others, raft) => 1 + Math.max(0, ...others.filter(({ said: s }) => s.on === 'raft' && s.raft === raft).map(({ said: s }) => s.turn ?? 0));

export function toldNow(told, others) {
  const rafts = new Set(others.map(({ said: s }) => s.raft));
  for (const { said: s } of others) if (s.her) told.add(s.raft);
  for (const raft of told) if (!rafts.has(raft)) told.delete(raft);
  return told;
}

export function steppedOn(others, place, told) {
  const aboard = others.filter(({ said: s }) => s.on === 'raft' && s.place === place && !told.has(s.raft)), rafts = aboard.map(({ said: s }) => s.raft);
  return rafts.length ? Math.min(...rafts) : 0;
}

export const atTheOars = (crew) => crew.filter((s) => s.rows || (s.how === AtTheOar && !s.works)).sort((a, b) => a.me - b.me);

const pulls = ({ rows }) => !!rows && (rows[0] ? rows[2] : Math.hypot(rows[1], rows[2])) > 5;

export function secondAtTheOars(crew, rowsMyself) {
  const all = crew.flatMap((s, i) => (pulls(s) ? [i + 1] : []));
  return all[rowsMyself ? 0 : 1] ?? -1;
}

const eased = (u) => u * u * (3 - 2 * u);

export class Mate extends Friend {
  heard(state, now) {
    const frame = state.frame ?? 'land';
    if (this.frame !== undefined && frame !== this.frame) {
      this.motion = new Motion();
      this.was = null;
      if (this.at) this.crosses = { from: [...this.at], u: 0 };
    }
    this.frame = frame;
    super.heard(state, now);
    this.heardPoint(state.points ?? [0, 0, 0]);
  }

  heardPoint([n, yaw, up]) {
    if (this.said.own && !this.said.on) return void (this.pointN = n);
    if (this.pointN !== undefined && n !== this.pointN) {
      Object.assign(this, { points: Points, pointAt: [yaw / 1000, Math.max(-1.4, Math.min(1.4, up / 1000))] });
      this.voyage?.looksWith(this);
    }
    this.pointN = n;
  }

  greets() {
    if (this.said?.on !== 'raft') return super.greets();
    this.hails = Hails;
    this.voyage?.morning?.hearsCall(this);
  }

  step(now, dt) {
    const { voyage: v, said: s } = this;
    if (this.frame === undefined || !s) return false;
    if (this.frame === 'land' && !this.crosses) {
      this.figure.deck = this.figure.reaches = null;
      const moved = super.step(now, dt);
      if (moved && this.points > 0) this.pointing(this.figure, 0, dt, s.doing === 'sit' || s.doing === 'seat', (reach, side) => (this.figure.reaches = side ? [null, reach] : [reach, null]));
      return moved;
    }
    const m = this.motion.step(now, dt), f = this.figure;
    if (!m) return false;
    const was = this.was ?? m.at, gone = m.leapt ? [0, 0, 0] : m.at.map((p, i) => p - was[i]);
    this.was = m.at;
    let at = [...m.at], { yaw } = m, pose = null;
    if (this.frame.startsWith('raft')) {
      pose = v?.poseOf(s.raft);
      if (!pose) return false;
      this.leans = (this.leans ?? 0) + (Math.max(-0.45, Math.min(0.45, s.lean * 0.45)) - (this.leans ?? 0)) * (1 - Math.exp(-dt * 5));
      const x = Math.max(-1.12, Math.min(1.12, m.at[0] + this.leans));
      at = pose.out([x, m.at[1], m.at[2]]);
      yaw += pose.yaw;
      const c = Math.cos(pose.yaw), n = Math.sin(pose.yaw);
      [gone[0], gone[2]] = [gone[0] * c + gone[2] * n, gone[2] * c - gone[0] * n];
    } else if (this.frame !== 'land') {
      if (!v) return false;
      const her = this.frame === 'sea' ? null : v.poseOf(s.raft);
      if (this.frame !== 'sea' && !her) return false;
      const [x, , z] = her ? her.out([m.at[0], 0, m.at[2]]) : [v.frame.here(m.at[0], m.at[2])[0], 0, v.frame.here(m.at[0], m.at[2])[1]];
      at = [x, v.heightFor(this, ...v.frame.world(x, z)) - Sea, z];
      const l = her?.axes, [a, b] = her ? [gone[0] * l[0][0] + gone[2] * l[2][0], gone[0] * l[0][2] + gone[2] * l[2][2]] : v.frame.way(gone[0], gone[2]), [p, q] = v.frame.way(Math.sin(yaw), Math.cos(yaw));
      [gone[0], gone[2]] = [a, b];
      yaw = Math.atan2(p, q);
    }
    if (this.crosses) {
      this.crosses.u = Math.min(1, this.crosses.u + (v?.real ?? dt) / 0.7);
      const u = eased(this.crosses.u), { from } = this.crosses;
      if (Math.hypot(...at.map((p, i) => p - from[i])) > 4) this.crosses = null;
      else {
        at = at.map((p, i) => from[i] + (p - from[i]) * u + (i === 1 ? 0.2 * Math.sin(Math.PI * u) : 0));
        if (u >= 1) this.crosses = null;
      }
    }
    this.vel = this.at && !m.leapt ? at.map((p, i) => (p - this.at[i]) / Math.max(dt, 1e-3)) : [0, 0, 0];
    this.at = at;
    this.posed({ ...m, yaw, high: Low }, gone, dt);
    f.at = [...at];
    if (pose) this.aboard(pose, m, yaw, dt);
    else f.deck = f.reaches = null;
    return true;
  }

  pointing(f, turn, dt, low, takes) {
    this.points -= dt;
    const p = this.pointAt[1], yaw = this.pointAt[0] + turn, side = turnTo(f.yaw, yaw) < 0 ? 0 : 1, c = Math.cos(f.yaw), n = Math.sin(f.yaw), out = side ? 0.19 : -0.19, up = (low ? 0.86 : 1.4) * f.size * (f.frame.height / 1.76);
    takes([f.at[0] + c * out + Math.sin(yaw) * Math.cos(p), f.at[1] + up + Math.sin(p), f.at[2] - n * out + Math.cos(yaw) * Math.cos(p)], side);
  }

  aboard(pose, m, yaw, dt) {
    const f = this.figure, { said: s, voyage: v } = this, [x, , z] = pose.axes, helm = v.helmOf(s.raft), hands = v.handsOf(s.me, s.raft), reaches = [null, null];
    f.deck = [x[1] * x[0] + z[1] * z[0], x[1] * x[2] + z[1] * z[2]];
    f.sheets = null;
    if (s.how !== Stands) {
      f.yaw += turnTo(f.yaw, pose.yaw) * (1 - Math.exp(-dt * 10));
      f.headYaw = Math.max(-1.25, Math.min(1.25, turnTo(f.yaw, yaw)));
    }
    if (s.works && hands.oar) reaches[0] = pose.out(v.gripOf(helm));
    if (s.works && hands.sheet) {
      this.slides = (this.slides ?? 0) + (0.16 * Math.sin(v.sheetOf(s.raft) * 0.3) - (this.slides ?? 0)) * (1 - Math.exp(-dt * 8));
      const side = m.at[0] < 0 ? -1 : 1;
      f.sheets = [m.at[0] + side * 0.3, 0.62 + this.slides * 0.4, m.at[2] + 0.42 + this.slides];
      reaches[side < 0 ? 0 : 1] = pose.out(f.sheets);
    }
    if (this.points > 0) this.pointing(f, pose.yaw, dt, s.how !== Stands, (reach, side) => (reaches[side] = reach));
    if (this.hails > 0) {
      this.hails -= dt;
      const c = Math.cos(f.yaw), n = Math.sin(f.yaw), out = 0.3 + 0.16 * Math.sin(this.hails * 9), up = (s.how === Stands ? 1.95 : 1.42) * f.size * (f.frame.height / 1.76);
      reaches[1] = [f.at[0] + c * out + n * 0.12, f.at[1] + up, f.at[2] - n * out + c * 0.12];
    }
    if (s.ducks) for (const q of [0, 1]) {
      const c = Math.cos(f.yaw), n = Math.sin(f.yaw), out = q ? 0.13 : -0.13;
      reaches[q] = [f.at[0] + c * out + n * 0.16, f.at[1] + 1.12 * f.size * (f.frame.height / 1.76), f.at[2] - n * out + c * 0.16];
    }
    if (v.holdsLoose(s.me)) reaches[1] = f.reached = [f.at[0] + 0.2 * Math.cos(f.yaw) + 0.4 * Math.sin(f.yaw), f.at[1] + (s.how === Stands ? 1.12 : 0.7), f.at[2] - 0.2 * Math.sin(f.yaw) + 0.4 * Math.cos(f.yaw)];
    const pulled = s.pulls ? v.swimmer(s.pulls) : null;
    if (pulled) reaches[0] = reaches[1] = [pulled[0], pulled[1] + 1.35, pulled[2]];
    f.reaches = reaches[0] || reaches[1] ? reaches : null;
  }
}

export class Other {
  constructor(raft) {
    Object.assign(this, { raft: raft?.another() ?? null, at: null, turn: null });
  }

  hears(word, now) {
    if (this.word?.[0] === word[0]) return;
    Object.assign(this, { word, now });
  }

  step(now, dt, height) {
    const w = this.word, on = Math.min(0.8, now - this.now), to = [0, 1, 2].map((k) => (w[HerWord$.At + k] + w[HerWord$.Goes + k] * on * (k === 1 ? 0 : 1)) / 1000), t = [0, 1, 2].map((k) => w[HerWord$.Turn + k] / 1e4);
    t.push(Math.sqrt(Math.max(0, 1 - t[0] ** 2 - t[1] ** 2 - t[2] ** 2)));
    to[1] = height + w[HerWord$.Over] / 1000;
    if (!this.at || Math.hypot(to[0] - this.at[0], to[2] - this.at[2]) > 12) [this.at, this.turn] = [to, t];
    const k = 1 - Math.exp(-dt * 5), same = this.turn.reduce((s, v, i) => s + v * t[i], 0) < 0 ? -1 : 1, q = this.turn.map((v, i) => v + (t[i] * same - v) * k), l = Math.hypot(...q);
    this.at = this.at.map((v, i) => v + (to[i] - v) * k + (i === 1 ? 0 : (w[HerWord$.Goes + i] / 1000) * dt * (1 - k)));
    this.turn = q.map((v) => v / l);
  }

  get helm() {
    return this.word[HerWord$.Oar] / 10;
  }
}
