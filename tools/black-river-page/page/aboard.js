// Friends on one raft: each says what their hands ask, where on the deck they stand and what they hold; whoever has been on the river longest works the raft for all, the others work her too and are drawn gently to what is told; whoever changed the lamp, the rope or the mast last is believed. A friend is drawn as the walking page draws one, and lies down where the roof is low.
import { Figure } from './walk/people.js';
import { Friend, Together } from './walk/friends.js';

const ok = (v, most = 1000) => typeof v === 'number' && Number.isFinite(v) && Math.abs(v) <= most, all = (a, n, most) => Array.isArray(a) && a.length === n && a.every((v) => ok(v, most)), r2 = (v) => Math.round(v * 1000) / 1000;

function laidLow(into, row) {
  Figure.prototype.lay.call(this, into, row);
  if (!(this.low > 0.02)) return this;
  const t = this.low * 1.45, c = Math.cos(t), s = Math.sin(t), side = [Math.cos(this.yaw), 0, -Math.sin(this.yaw)], hips = [this.at[0], this.at[1] + 0.95, this.at[2]], to = [this.at[0], this.at[1] + 0.95 - 0.78 * this.low, this.at[2]];
  const m = [0, 1, 2].map((i) => [0, 1, 2].map((j) => (i === j ? c : 0) + (1 - c) * side[i] * side[j] - s * [[0, -side[2], side[1]], [side[2], 0, -side[0]], [-side[1], side[0], 0]][i][j]));
  for (let b = 0, o = row; b < this.folk.bones; b++, o += 12) {
    const was = into.slice(o, o + 12);
    for (let i = 0; i < 3; i++) for (let k = 0; k < 4; k++) into[o + i * 4 + k] = [0, 1, 2].reduce((sum, j) => sum + m[i][j] * (was[j * 4 + k] - (k === 3 ? hips[j] : 0)), k === 3 ? to[i] : 0);
  }
  return this;
}

export class Aboard {
  constructor(given) {
    Object.assign(this, given, { leads: true, friends: new Map(), sent: 0, turns: 0, was: '' });
    this.who = Math.floor(Math.random() * 8);
  }

  async start() {
    this.room = new Together({ onChange: () => {} });
    this.room.makes = () => ({ step: () => true, heard() {} });
    this.room.reads = (p) => this.believed(p);
    this.room.told = (peer, said) => this.hears(String(peer), said);
    this.room.stay = (peers) => {
      for (const [k, f] of this.friends) if (!peers.has(k)) this.leaves(k, f);
    };
    await this.room.start();
    await this.room.enter('black-river', { grids: [{ x: -150, z: -160, wide: 600, deep: 340, step: 1 }], facts: { water: 0 } }, this.folk);
  }

  believed(p) {
    if (!p || p.river !== 1 || !all(p.at, 3) || !all(p.on, 2, 3) || !all(p.look, 2, 1e5) || !all(p.asks, 5, 2) || !all(p.held, 2, 5) || !all(p.raft, 11) || !all(p.gear, 9, 1e6) || !ok(p.long, 1e6) || !ok(p.high, 3) || ![0, 1, 2].includes(p.where)) return null;
    return { ...p, who: Number.isInteger(p.who) && p.who >= 0 && p.who < 8 ? p.who : 0, waves: 0 };
  }

  leaves(k, f) {
    this.friends.delete(k);
    this.mates.splice(this.mates.indexOf(f.crew), 1);
    if (this.lamp.holder === f.crew) Object.assign(this.lamp, { holder: null, hangs: true });
    this.changed(this.friends.size);
  }

  hears(peer, p) {
    let f = this.friends.get(peer);
    if (!f) {
      const crew = this.RiverCrew$.make(this.raft, this.lamp, this.vec(p.on[0], 0, p.on[1]));
      f = { crew, friend: new Friend(this.folk, p.who), low: 0, turns: -1 };
      f.friend.figure.lay = laidLow;
      this.friends.set(peer, f);
      this.mates.push(crew);
      this.changed(this.friends.size);
    }
    f.said = p;
    f.fresh = true;
    const c = f.crew;
    c.where = p.where;
    c.on = this.vec(p.on[0], 0, p.on[1]);
    c.high = p.high;
    [c.left, c.right] = p.held;
    if (p.where !== 0) c.body.at = this.vec(...p.at);
    if (p.gear[0] > this.turns) this.believes(p.gear, c);
  }

  believes(g, by) {
    const { raft, lamp, vec } = this;
    this.turns = g[0];
    lamp.lit = g[1] === 1;
    lamp.hangs = g[2] === 1;
    lamp.lies = vec(g[3], 0, g[4]);
    lamp.holder = g[8] === 1 ? by : lamp.holder === by ? null : lamp.holder;
    raft.tied = g[5] === 1;
    if (raft.tied) raft.horn = vec(g[6], raft.at.y + 0.9, g[7]);
    this.was = this.gear().slice(1).join();
  }

  gear() {
    const { raft, lamp, crew } = this;
    return [this.turns, lamp.lit ? 1 : 0, lamp.hangs ? 1 : 0, r2(lamp.lies.x), r2(lamp.lies.z), raft.tied ? 1 : 0, r2(raft.horn.x), r2(raft.horn.z), lamp.holder === crew ? 1 : 0];
  }

  before(dt) {
    const { crew, mates, state, raft } = this;
    let longest = state.seconds, lead = null;
    for (const f of this.friends.values()) if (f.said.long > longest + 0.5) [longest, lead] = [f.said.long, f];
    this.leads = !lead;
    this.lead = lead;
    for (const [free, what] of [['polesFree', 2], ['paddleFree', 3], ['ropeFree', 4]]) {
      const held = mates.some((c) => c.left === what || c.right === what);
      for (const c of mates) c[free] = !held;
    }
    for (const f of this.friends.values()) {
      const a = this.BodyAsks$.fresh();
      [a.ahead, a.side, a.left, a.right, a.jump] = [f.said.asks[0], f.said.asks[1], f.said.asks[2] === 1, f.said.asks[3] === 1, false];
      [a.yaw, a.pitch] = f.said.look;
      f.crew.asks = a;
    }
    const now = this.gear().slice(1).join();
    if (now !== this.was) {
      this.was = now;
      this.turns++;
    }
    this.sent += dt;
    if (this.sent < 0.08 || !this.room.here) return;
    this.sent = 0;
    const k = state.keys, body = crew.where === 0 ? raft.Out(crew.on.x, 0, crew.on.z) : crew.body.at;
    this.room.tell({
      river: 1, who: this.who, long: r2(state.seconds), where: crew.where, at: this.arr(body).map(r2), on: [r2(crew.on.x), r2(crew.on.z)], look: [r2(state.yaw), r2(state.pitch)], high: r2(crew.high), held: [crew.left, crew.right],
      asks: [(k.has('KeyW') ? 1 : 0) - (k.has('KeyS') ? 1 : 0), (k.has('KeyD') ? 1 : 0) - (k.has('KeyA') ? 1 : 0), state.left ? 1 : 0, state.right ? 1 : 0, 0], gear: this.gear(),
      raft: [raft.at.x, raft.at.y, raft.at.z, raft.vel.x, raft.vel.y, raft.yaw, raft.spin, raft.mast, raft.mastBroken ? 1 : 0, raft.falls, raft.half ? 1 : 0].map(r2),
    });
  }

  follows(dt) {
    const { raft, vec, lead } = this;
    raft.Step(dt);
    const [x, y, z, vx, vz, yaw, spin, mast, broken, falls, half] = lead.said.raft, away = Math.hypot(raft.at.x - x, raft.at.z - z), soft = away > 6 ? 1 : 1 - Math.exp(-dt * 3), near = (a, b) => a + (b - a) * soft;
    if (lead.fresh || away > 6) {
      raft.at = vec(near(raft.at.x, x + vx * 0.1), near(raft.at.y, y), near(raft.at.z, z + vz * 0.1));
      Object.assign(raft.vel, { x: near(raft.vel.x, vx), y: near(raft.vel.y, vz) });
      raft.yaw = near(raft.yaw, yaw);
      raft.spin = near(raft.spin, spin);
    }
    lead.fresh = false;
    raft.mast = Math.min(raft.mast, mast);
    raft.mastBroken ||= broken === 1;
    if (falls > 0 && !raft.half && !(raft.falls > 0)) raft.falls = falls;
    if (half && !raft.half && !(raft.falls > 0)) Object.assign(raft, { half: true, over: true });
  }

  shown(dt) {
    const out = [];
    for (const f of this.friends.values()) {
      const c = f.crew, on = c.where === 0, at = on ? this.arr(this.raft.Out(c.on.x, 0.03, c.on.z)) : f.said.at, was = f.was ?? c.on, gone = on ? [c.on.x - was.x, 0, c.on.z - was.z] : at.map((v, i) => v - (f.friend.figure.at[i] ?? v)), fig = f.friend.figure;
      f.was = c.on;
      f.friend.posed({ yaw: f.said.look[0], pitch: f.said.look[1], doing: c.where === 2 ? 'swim' : c.body.holds ? 'climb' : 'walk' }, gone, dt);
      const low = Math.max(0, Math.min(1, (1.35 - c.high) / 0.75));
      f.low += (low - f.low) * (1 - Math.exp(-dt * 6));
      Object.assign(fig, { at, low: f.low });
      out.push({ figure: fig, mate: c });
    }
    return out;
  }
}
