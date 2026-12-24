// Friends on other computers in the same Light: one chair, one old one and one noon for all of them. Whoever last laid a hand on the chair works its rule and says how it stands; the others show what they are told, and take it over by laying a hand on it themselves. Two at the chair: one works it, the other's steps come by the room. What arrives is believed only within its bounds.
import { believed, bounds, Friend, Together } from './friends.js';

const Numbers = { x: 200, z: 200, yaw: 1e5, oldX: 200, oldZ: 200, oldYaw: 1e5, since: 1e5, warm: 1, basked: 1e5, dark: 1e5, idle: 1e5, turned: 1e5 }, Whole = { old: 5, mood: 6, times: 1e3, late: 1e3 }, Flags = ['carried', 'borne', 'holds', 'moved', 'seated', 'atWall', 'given', 'first', 'over'];
const Eased = ['x', 'z', 'yaw', 'oldX', 'oldZ', 'oldYaw'], Room = 'the-chair', Often = 0.1, Near = 3.6, Silent = 1.2, Town = { grids: [{ x: -170, z: -130, wide: 1, deep: 1, step: 340 }], facts: { water: 0 } };
const number = (v, most) => typeof v === 'number' && Number.isFinite(v) && Math.abs(v) <= most, turn = (a, b) => ((((b - a + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI;

export function told(p) {
  if (!p || typeof p !== 'object' || !Number.isInteger(p.n) || p.n < 0 || p.n > 1e9) return null;
  const out = { n: p.n, wish: Array.isArray(p.wish) && p.wish.length === 2 && p.wish.every((v) => number(v, 1)) ? [...p.wish] : [0, 0] };
  if (!p.rule) return out;
  const r = {};
  for (const k in Numbers) if (number(p.rule[k], Numbers[k])) r[k] = p.rule[k];
  else return out;
  for (const k in Whole) if (Number.isInteger(p.rule[k]) && p.rule[k] >= 0 && p.rule[k] <= Whole[k]) r[k] = p.rule[k];
  else return out;
  for (const k of Flags) r[k] = p.rule[k] === true;
  if (!number(p.noon, 1e4) || p.noon < 0) return out;
  return { ...out, rule: r, noon: p.noon, sway: number(p.sway, 1) ? p.sway : null, way: number(p.way, 1e5) ? p.way : 0, other: typeof p.other === 'string' ? p.other.slice(0, 80) : null };
}

export class Company {
  constructor(chair, onChange) {
    Object.assign(this, { chair, n: 0, owner: null, last: new Map(), sent: 0, wish: [0, 0], clock: 0 });
    this.together = new Together({ onChange });
    this.together.reads = (p) => {
      const state = believed(p, bounds(Town));
      return state && Object.assign(state, { chair: told(p.chair) });
    };
    this.together.makes = (folk, who) => {
      const f = new Friend(folk, who), far = [...chair.life.all].sort((a, b) => b.f.at[1] - a.f.at[1])[0];
      chair.crowd.leaves(far.f);
      chair.crowd.rowOf(f.figure);
      return f;
    };
    this.together.told = (peer, state, now, fresh) => fresh && state.chair && this.hears(peer, state.chair);
  }

  async start(folk) {
    this.together.wants = [Room, Town, folk, Room];
    await this.together.start();
  }

  get many() {
    return this.together.friends.size;
  }

  get mine() {
    return this.owner === null;
  }

  get beside() {
    return !this.mine && this.last.get(this.owner)?.other === this.together.me && !!this.chair.two;
  }

  get holder() {
    const { chair } = this, f = this.mine ? null : this.together.friends.get(this.owner);
    return f?.at ? { at: f.at, yaw: f.motion.out?.yaw ?? f.figure.yaw } : { at: chair.body.at, yaw: chair.state.yaw };
  }

  near(x, z) {
    let best = null;
    for (const [peer, f] of this.together.friends) if (f.at) {
      const d = Math.hypot(f.at[0] - x, f.at[2] - z);
      if (d < (best?.d ?? Near)) best = { d, peer, f };
    }
    return best;
  }

  takes() {
    this.owner = null;
    this.n++;
    this.sent = 0;
  }

  hears(peer, said) {
    this.last.set(peer, { ...said, heard: this.clock });
    if (!said.rule) return;
    const later = said.n > this.n || (said.n === this.n && this.mine && String(peer) < this.together.me);
    if (!later && peer !== this.owner) return;
    const came = this.owner !== peer;
    this.owner = peer;
    this.n = said.n;
    this.follows(said, came);
  }

  follows(said, came) {
    const { chair } = this, { rule, state } = chair;
    for (const k in said.rule) if (came || !Eased.includes(k)) rule[k] = said.rule[k];
    this.to = said.rule;
    if (came || Math.abs(state.at - said.noon) > 0.6) state.at = said.noon;
    if (said.sway === null) chair.two = null;
    else chair.two = Object.assign(chair.two ?? { late: 0 }, { rule: { sway: said.sway }, yaw: said.way });
  }

  mirrors(dt) {
    const { chair, to } = this, { rule } = chair;
    if (to) for (const k of Eased) rule[k] += (/yaw/i.test(k) ? turn(rule[k], to[k]) : to[k] - rule[k]) * Math.min(1, dt * 11);
    rule.since += dt;
    if (this.together.friends.has(this.owner) && this.clock - (this.last.get(this.owner)?.heard ?? 0) < 4) return;
    if (chair.two) {
      chair.two = null;
      rule.LetDown();
    }
    if (rule.carried) rule.Down(rule.x, rule.z, rule.yaw);
    if (rule.seated) rule.StandsUp();
    this.takes();
  }

  theirs() {
    const { two } = this.chair, said = this.last.get(two?.peer);
    return two?.peer && said && this.clock - said.heard < Silent ? said.wish : two?.peer ? [0, 0] : null;
  }

  step(dt, { seated }) {
    this.clock += dt;
    const { chair, together } = this, { rule, body, state, two } = chair, out = [];
    if (!this.mine) this.mirrors(dt);
    else if (!this.n && this.clock > 5) this.n = 1;
    for (const f of together.step(dt)) out.push(f.figure);
    if (!together.here || !state.walking) return out;
    if ((this.sent -= dt) > 0) return out;
    this.sent = Often;
    const now = together.clock(), r3 = (v) => Math.round(v * 1000) / 1000, said = { n: this.n, wish: this.wish.map(r3) };
    if (this.mine) {
      const r = {};
      for (const k in Numbers) r[k] = r3(Math.min(Numbers[k], rule[k]));
      for (const k in Whole) r[k] = rule[k];
      for (const k of Flags) if (rule[k]) r[k] = true;
      Object.assign(said, { rule: r, noon: r3(state.at) }, two && { sway: r3(two.rule.sway), way: r3(two.yaw), other: two.peer ?? '' });
    }
    together.tell({ place: Room, at: body.at.map(r3), yaw: r3(state.yaw), pitch: r3(state.pitch), s: r3(now), doing: seated ? 'seat' : body.swims ? 'swim' : body.stands ? 'walk' : 'air', who: (this.as ??= Math.floor(Math.random() * 8)), waves: 0, high: 0.45, chair: said });
    return out;
  }

  dressed(reach) {
    for (const o of this.together.friends.values()) o.figure.reaches = null;
    const { chair } = this, holder = this.together.friends.get(this.owner);
    const stands = (f, end) => {
      if (!chair.two) return;
      const s = Math.sin(chair.two.yaw), c = Math.cos(chair.two.yaw), on = end > 0 ? -0.86 : 0.72, x = chair.rule.x + s * on, z = chair.rule.z + c * on;
      f.figure.at = [x, chair.floor(x, z, f.figure.at[1] + 0.9) ?? f.figure.at[1], z];
      f.figure.yaw = chair.two.yaw + (end > 0 ? 0 : Math.PI);
    };
    if (holder) stands(holder, 1);
    if (holder) holder.figure.reaches = reach(1);
    const other = this.mine ? this.together.friends.get(chair.two?.peer) : this.together.friends.get(this.last.get(this.owner)?.other);
    if (other) stands(other, -1);
    if (other) other.figure.reaches = reach(-1);
  }
}
