// "Look, there!": one touch for it. A finger that rests on something out there for half a moment, or a tap on it from the raft, and one's figure points at it; a mark in one's own colour stands on that very spot of the world, for oneself and for every friend near, with a call from where one stands; at the screen's edge it leans the way to turn. Whoever has looked there is seen to have looked. A ring that fills round the resting finger is all that teaches it. In the common world a stranger's "look!" goes as far as a voice and "help!" as far as one can still come; "you row!" is read by those on the same raft alone (heardAs). Where the spot is, is found by the sea's plane, the ground and the walls; the voyage carries it to the others.
import { Marks as Signs, Ring } from './ring.js';
import { Says as Words } from './says.js';
import { Who } from './friends.js';
import { edges, kept, walkingSide } from './screen.js';

export const Holds = 0.45, Lingers = 0.75, Begins = 0.14, Slips = 11, Lasts = 11, Looked = 0.7, After = 4, Answered = 6, Within = 0.2, Far = 900, AFrame = 0.15, Sky = 300, Wall = 60, Low = 0.62, HelpWithin = 90, LooksWithin = 40;
export const Cries = { None: 0, Help: 1, Row: 2 }, Says = Words.calls;
const around = (a) => Math.atan2(Math.sin(a), Math.cos(a)), svg = `<svg viewBox="-15 -15 30 39">${Signs.points}</svg><em><svg viewBox="-12 -12 24 24"><path d="M-6 0L-2 5L6 -5"/></svg></em>`;

export const holdsFor = (x, y, wide, high, walks) => (y > high * Low || y > high - 130 ? (walks ? null : Lingers) : Holds);

export function spotOn(eye, way, { water = 0, ground = () => -Infinity, walled = () => false, places = [] }) {
  const at = (far) => eye.map((v, k) => v + way[k] * far), flat = Math.hypot(way[0], way[2]) || 1e-6, yaw = Math.atan2(way[0], way[2]);
  let far = way[1] < -1e-4 ? (eye[1] - water) / -way[1] : Infinity;
  for (let d = 1; d < Math.min(far, 240); d *= 1.06) {
    const [x, y, z] = at(d);
    if (ground(x, z) <= y) continue;
    far = d;
    break;
  }
  for (let d = 0.6; d < Math.min(far, Wall); d += 1.2) if (walled(at(d), at(d + 1.25))) {
    far = d + 0.6;
    break;
  }
  if (far < Far) return at(far);
  const place = places.map((p) => ({ ...p, off: Math.abs(around(p.way - yaw)) })).sort((a, b) => a.off - b.off)[0];
  return at((place && place.off < Within ? place.far : Sky) / flat);
}

export const saysOf = ({ cry, there }) => (cry && cry[0] === there?.[0] ? (Says[cry[1]] ?? Says[0]) : Says[0]);

export function heardAs(said, { sails, common, far }) {
  const says = saysOf(said);
  if (sails) return says;
  if (common && !(far < (says === Says[Cries.Help] ? HelpWithin : LooksWithin))) return null;
  return says === Says[Cries.Row] ? Says[Cries.None] : says;
}

export class Looks {
  constructor(voyage) {
    Object.assign(this, { voyage, press: null, all: new Map(), sees: null });
    this.ring = Object.assign(document.createElement('div'), { id: 'presses', innerHTML: '<svg viewBox="-20 -20 40 40"><circle r="15.9"/><circle class="fills" r="15.9"/></svg>' });
    document.body.append(this.ring);
  }

  get clock() {
    return this.voyage.clock;
  }

  presses(id, x, y, from = performance.now()) {
    const { voyage: v } = this;
    if (!v.here?.drawn?.basis || v.page.state.wakes || v.climb || v.morning?.carries || Ring.near(x, y) || (v.minds?.markFor && Math.hypot(v.minds.markFor.at[0] - x, v.minds.markFor.at[1] - y) < 50)) return;
    this.press = this.press ? this.press : { id, x, y, from, held: 0, holds: holdsFor(x, y, innerWidth, innerHeight, walkingSide(x)), done: false };
  }

  moves(id, x, y) {
    if (this.press?.id === id && !this.press.done && Math.hypot(x - this.press.x, y - this.press.y) > Slips) this.press = null;
  }

  turned(far) {
    if (this.press && !this.press.done && (this.press.slid = (this.press.slid ?? 0) + far) > Slips) this.press = null;
  }

  lifts(id, at = performance.now()) {
    const was = this.press;
    if (was?.id !== id) return false;
    this.press = null;
    if (!was.done && was.holds && (at - was.from) / 1000 >= was.holds) was.done = this.voyage.pointsTo(was.x, was.y);
    return was.done;
  }

  step() {
    const { press: p, ring } = this, held = p && !p.done && p.holds ? (p.held += Math.min(this.voyage.real, AFrame)) : 0, much = Math.max(0, Math.min(1, (held - Begins) / ((p?.holds ?? 1) - Begins)));
    ring.classList.toggle('on', much > 0);
    if (much > 0) {
      ring.style.transform = `translate(${p.x}px, ${p.y}px)`;
      ring.style.setProperty('--much', much.toFixed(3));
    }
    if (much >= 1) {
      p.done = true;
      this.voyage.pointsTo(p.x, p.y);
    }
    this.shows();
  }

  tapped(x, y) {
    const m = [...this.all.values()].find((o) => !o.own && o.on && Math.hypot(o.on[0] - x, o.on[1] - y) < 40);
    if (!m) return false;
    Object.assign(m, { till: this.clock + Answered, turns: true });
    return true;
  }

  turnsTo(m, at) {
    const { voyage: v } = this, { state } = v.page, [x, , z] = v.on ? v.feet() : v.page.body().at;
    if (state.look || (!v.works && (v.ownWay || Math.abs(around(Math.atan2(at[0] - x, at[2] - z) - state.yaw)) < 0.03))) return void (m.turns = false);
    v.lookedAt = this.clock;
    v.facesBy(at[0], at[2], 6);
  }

  spot(eye, way) {
    const { voyage: v } = this, { town, solid } = v.here, [x, z] = v.frame.world(eye[0], eye[2]);
    return spotOn(eye, way, { water: town.facts.water, ground: (a, b) => town.heightAt(a, b), walled: (a, b) => solid.between(a, b), places: (v.ways?.places ?? []).map((p) => ({ far: Math.hypot(p.to[0] - x, p.to[1] - z), way: Math.atan2(...v.frame.way(p.to[0] - x, p.to[1] - z)) })) });
  }

  own(at, n) {
    this.marks('own', { at, who: this.voyage.page.state.who, n, own: true });
  }

  hears(mate, at) {
    this.marks(mate, { at, who: mate.who, n: mate.said.there?.[0] ?? 0, mate, cry: this.voyage.hearsOf(mate) ?? saysOf(mate.said) });
    this.calls(2 + mate.who, mate.at);
  }

  marks(key, more) {
    const was = this.all.get(key), e = was?.e ?? document.body.appendChild(Object.assign(document.createElement('div'), { className: 'looks', innerHTML: svg })), [x, y, z] = more.at;
    e.style.setProperty('--mark', Who[more.who].mark);
    e.classList.remove('fresh', 'seen');
    void e.offsetWidth;
    e.classList.add('fresh');
    this.all.set(key, { ...more, e, since: this.clock, till: this.clock + Lasts, looked: 0, seen: null, world: [...this.voyage.frame.world(x, z), y] });
  }

  shows() {
    const { voyage: v } = this, basis = v.here?.drawn?.basis;
    if (!basis) return;
    for (const [key, m] of this.all) {
      if (this.clock > m.till) {
        m.e.remove();
        this.all.delete(key);
        continue;
      }
      const [x, z] = v.frame.here(m.world[0], m.world[1]), at = [x, m.world[2], z], { eye, f } = basis, to = at.map((a, k) => a - eye[k]), l = Math.hypot(...to) || 1, ahead = to.reduce((s, a, k) => s + (a / l) * f[k], 0);
      if (m.turns) this.turnsTo(m, at);
      m.looked = ahead > 0.96 ? m.looked + v.real : 0;
      if (!m.own && !m.seen && m.looked > Looked) this.isSeen(m);
      if (m.own && !m.seen) this.wasSeen(m);
      this.puts(m, v.shownAt(at), ahead, to);
    }
  }

  isSeen(m) {
    Object.assign(m, { seen: true, till: Math.min(m.till, this.clock + After) });
    if (!m.mate?.said || m.mate.mind) return;
    this.sees = [m.mate.said.me, m.n];
    this.voyage.told_ = -9;
  }

  wasSeen(m) {
    const { voyage: v } = this, by = v.present().find((o) => o.said.sees?.[0] === v.me && o.said.sees[1] === m.n), hand = v.minds?.hand, his = !by && hand?.comes && hand.friend?.at && this.clock - m.since > 1.1 ? hand.friend : null;
    if (!by && !his) return;
    Object.assign(m, { seen: true, till: this.clock + After });
    m.e.style.setProperty('--by', Who[(by ?? his).who].mark);
    m.e.classList.add('seen');
    this.chirps();
  }

  puts(m, p, ahead, to) {
    const { e } = m, safe = edges(), within = ahead > 0 && p[0] > safe.left + 24 && p[0] < innerWidth - safe.right - 24 && p[1] > Math.max(safe.top + 124, safe.words + 104) && p[1] < innerHeight - 20;
    const { yaw } = this.voyage.page.state, off = around(Math.atan2(to[0], to[2]) - yaw), right = off > 0, aside = !within && (ahead <= 0 || p[0] < 24 || p[0] > innerWidth - 24), up = aside ? null : p[1] < innerHeight / 2 ? -1 : 1;
    const at = within ? p : aside ? kept([right ? innerWidth : 0, innerHeight * 0.4]) : kept([p[0], up < 0 ? 0 : innerHeight]), says = m.own ? '' : `${m.mate?.name ? `${m.mate.name}: ` : ''}${m.cry ?? Says[0]}`;
    m.on = within ? [at[0], at[1] - 46] : at;
    e.classList.toggle('aside', !within);
    e.classList.add('on');
    e.style.setProperty('--way', aside ? (right ? '0rad' : `${Math.PI}rad`) : `${(up * Math.PI) / 2}rad`);
    e.style.setProperty('--over', !aside ? '50%' : right ? '100%' : '0%');
    e.style.setProperty('--off', !aside ? '-50%' : right ? '-100%' : '0%');
    e.style.transform = `translate(${at[0].toFixed(1)}px, ${(within ? at[1] : at[1] + 6).toFixed(1)}px)`;
    if (m.says === says) return;
    m.says = says;
    e.querySelector('span')?.remove();
    if (says) e.append(Object.assign(document.createElement('span'), { textContent: says }));
  }

  chirps() {
    const on = this.voyage.heard.on;
    if (!on || on.state === 'suspended') return;
    const now = on.currentTime, o = on.createOscillator(), g = on.createGain();
    o.type = 'sine';
    o.frequency.setValueAtTime(520, now);
    o.frequency.linearRampToValueAtTime(690, now + 0.09);
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(0.12, now + 0.02);
    g.gain.linearRampToValueAtTime(0, now + 0.2);
    o.connect(g).connect(on.destination);
    o.start(now);
    o.stop(now + 0.22);
  }

  calls(who, from = null) {
    const on = this.voyage.heard.on, eye = this.voyage.here?.drawn?.basis?.eye;
    if (!on || on.state === 'suspended') return;
    const now = on.currentTime, o = on.createOscillator(), g = on.createGain(), high = 210 + 34 * (who % 5), side = on.createStereoPanner?.(), far = from && eye ? Math.hypot(from[0] - eye[0], from[2] - eye[2]) : 0;
    if (side) side.pan.value = far > 0.5 ? 0.8 * Math.sin(Math.atan2(from[0] - eye[0], from[2] - eye[2]) - this.voyage.page.state.yaw) : 0;
    o.type = 'sawtooth';
    o.frequency.setValueAtTime(high, now);
    o.frequency.linearRampToValueAtTime(high * 1.28, now + 0.12);
    o.frequency.linearRampToValueAtTime(high * 0.9, now + 0.42);
    const loud = 0.5 / (1 + far / 60);
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(loud, now + 0.05);
    g.gain.linearRampToValueAtTime(0, now + 0.46);
    for (const [at, q] of [[620, 7], [1080, 9]]) {
      const f = on.createBiquadFilter();
      Object.assign(f, { type: 'bandpass' });
      f.frequency.setValueAtTime(at * 0.8, now);
      f.frequency.linearRampToValueAtTime(at, now + 0.15);
      f.Q.value = q;
      o.connect(f).connect(g);
    }
    if (side) g.connect(side).connect(on.destination);
    else g.connect(on.destination);
    o.start(now);
    o.stop(now + 0.5);
  }

  ends() {
    this.ring.remove();
    for (const m of this.all.values()) m.e.remove();
    this.all.clear();
  }
}
