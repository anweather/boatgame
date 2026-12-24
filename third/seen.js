// What one sees of the third note (brief 351): the child, the one at the net and the one before the door as people of the reef, whose pattern runs fast, slows and stands as the two notes come together; the net and the shut door made of what the town has; one's own hand on one's breastbone when one looks down, the small bubbles a hum lets go, and a friend. Only loaded where the third note is.
import { Person } from '../reef.js';
import { Water } from '../moves.js';
import { about, add, by, cross, less, unit } from '../turns.js';
import { Alone, Door, Net, far, soft } from './third.js';

const pitch = (a) => about([1, 0, 0], a), sin = Math.sin;
Water.hauling = (b, t, o) => {
  const u = b.haul ?? 0;
  b.rest().floats(t, 0.6, o).turn(1, pitch(0.34 - 0.42 * u)).spine(0.12 - 0.3 * u).turn(22, pitch(0.3 - 0.3 * u)).solve().treads(t, 0.7, o);
  for (const s of [0, 1]) b.arm(s, [0.02, -0.72 + 0.34 * u + (s ? 0.12 : 0), 0.62 - 0.2 * u], [0.9, -0.3, -0.5], { along: [-0.2, -0.75 + 0.6 * u, 0.6], palm: [-0.8, -0.2, 0.2], curl: 1.1 });
  return b;
};
Water['a hand on the breastbone'] = (b, t, o) => {
  const u = b.haul ?? 0;
  b.rest().floats(t, 0.5, o).solve().treads(t, 0.8, o).sculls(0, t, o);
  return b.arm(1, [0.3 - 0.4 * u, -0.7 + 0.42 * u, 0.24 + 0.1 * u], [0.9, -0.6, 0], { along: [-0.4 - 0.5 * u, 0.1, 0.4 * (1 - u)], palm: [0, -0.3, -1], curl: 0.2 + 0.9 * u });
};
const sits = (b, t, o, bows) => {
  const g = sin(t * 0.9 + o) * 0.5;
  b.rest();
  b.hips = [0, -b.joints[2][1] + 0.3 * b.k, -0.05 * b.k];
  b.turn(1, pitch(0.04 + 0.02 * g)).spine(0.18 + 0.25 * bows + 0.02 * g).turn(21, pitch(0.1 * bows)).turn(22, pitch(0.35 * bows)).solve();
  b.leg(0, [0.05, -0.34, 0.56], [0.1, 1, 0.5], [0.1, -0.75, 0.7]);
  return b.leg(1, [0.05, -0.62, 0.62], [0.1, 1, 0.5], [0.1, -0.5, 0.9]);
};
Water['a hand on the shut door'] = (b, t, o) => {
  sits(b, t, o, 1);
  b.arm(0, [-0.1, -0.42, 0.42], [0.9, -0.5, 0], { along: [-0.8, -0.1, 0.4], palm: [0, -0.9, -0.3], curl: 0.4 });
  return b.arm(1, [-0.05, 0.22 + 0.01 * sin(t), 0.94], [0.8, -0.8, 0], { along: [0, 0.97, 0.2], palm: [0, -0.2, 1], curl: 0.05 });
};
Water['leaning to whoever stayed'] = (b, t, o) => {
  sits(b, t, o, 0.15);
  b.turn(22, about([0, 0, 1], 0.24)).solve(21);
  b.arm(0, [-0.05, -0.5, 0.42], [0.9, -0.5, 0], { along: [-0.8, -0.1, 0.4], palm: [0, -0.9, -0.3], curl: 0.4 });
  return b.arm(1, [0.22, -0.3 + 0.01 * sin(t), 0.78], [0.7, -0.8, -0.2], { along: [0.15, 0, 1], palm: [-0.1, 1, 0.1], curl: 0.16 });
};

class Woven {
  constructor() {
    Object.assign(this, { corners: [], faces: [] });
  }

  corner(at, out, shade = 1, pale = 0, sways = 0) {
    return this.corners.push(...at, ...out, shade, pale, sways) / 9 - 1;
  }

  cord(way, thick, shade, pale, sides = 5) {
    let was = null;
    way.forEach((p, i) => {
      const a = way[Math.max(0, i - 1)], b = way[Math.min(way.length - 1, i + 1)], w = unit(less(b, a)), s = unit(cross(w, Math.abs(w[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0])), u = cross(w, s), row = Array.from({ length: sides }, (_, k) => {
        const g = (k / sides) * Math.PI * 2, n = add(by(s, sin(g)), by(u, Math.cos(g)));
        return this.corner(add(p, by(n, thick)), n, shade, pale);
      });
      if (was) for (let k = 0; k < sides; k++) this.faces.push(was[k], row[k], row[(k + 1) % sides], was[k], row[(k + 1) % sides], was[(k + 1) % sides]);
      was = row;
    });
  }

  get all() {
    return [Float32Array.from(this.corners), Uint16Array.from(this.faces)];
  }
}

function netWoven() {
  const w = new Woven(), wide = (v) => 0.06 + 0.5 * Math.sqrt(Math.max(0, sin(Math.min(1, v * 1.02) * Math.PI * 0.5))) * (1 - 0.55 * soft((v - 0.45) / 0.55)), Many = 12;
  const at = (a, v) => [wide(v) * sin(a), v * 1.25 - 0.62, wide(v) * Math.cos(a)];
  for (let k = 0; k < Many; k++) for (const s of [1, -1]) w.cord(Array.from({ length: 15 }, (_, i) => at((k / Many) * Math.PI * 2 + (s * i * Math.PI) / 14, i / 14)), 0.009, 0.95, 0.25, 4);
  w.cord(Array.from({ length: 25 }, (_, i) => at((i / 24) * Math.PI * 2, 1)), 0.022, 0.9, 0.1);
  for (let k = 0; k < 4; k++) w.cord([at(k * 1.571, 1), [0, 1.05, 0]], 0.012, 0.9, 0.2, 4);
  return w.all;
}

function doorGrown() {
  const w = new Woven(), Rings = 12, Round = 96, Leaves = 8, rows = [];
  const high = (r, a) => {
    const u = ((a / (Math.PI * 2)) * Leaves + r * 1.15 + 9) % 1;
    return 0.30 * (1 - r * r) + 0.085 * u * (0.25 + r) + 0.012 * sin(u * 34);
  };
  for (let i = 0; i <= Rings; i++) rows.push(Array.from({ length: Round }, (_, k) => {
    const r = i / Rings, a = (k / Round) * Math.PI * 2, u = ((k / Round) * Leaves + r * 1.15 + 9) % 1, e = 0.02, p = (q, b) => [q * sin(b), high(q, b), q * Math.cos(b)], n = unit(cross(less(p(r + e, a), p(Math.max(0.001, r - e), a)), less(p(Math.max(r, 0.03), a + e), p(Math.max(r, 0.03), a - e))));
    return w.corner(p(r, a), n[1] < 0 ? by(n, -1) : n, 0.5 + 0.5 * u, u > 0.86 ? 0.6 : 0);
  }));
  for (let i = 0; i < Rings; i++) for (let k = 0; k < Round; k++) {
    const l = (k + 1) % Round;
    w.faces.push(rows[i][k], rows[i + 1][k], rows[i + 1][l], rows[i][k], rows[i + 1][l], rows[i][l]);
  }
  for (const a of [0.5, 2.1]) w.cord(Array.from({ length: 13 }, (_, i) => {
    const s = (i / 12) * 2.1 - 1.05;
    return [s * sin(a), 0.40 - 0.34 * s * s, s * Math.cos(a)];
  }), 0.026, 0.8, 0.3);
  return w.all;
}

export class Seen {
  constructor(deep, folk, lives, third) {
    Object.assign(this, { deep, folk, lives, third, friends: new Map() });
    this.child = new Person(folk, 'child', { family: 24, off: 1 });
    this.net = new Person(folk, 'grower', { family: 11, off: 3 });
    this.alone = new Person(folk, 'elder', { family: 16, off: 5 });
    this.self = new Person(folk, 'ours', { off: 2 });
    this.net.act = this.net.rests = 'hauling';
    this.net.holds = this.alone.holds = this.child.holds = false;
    this.alone.act = this.alone.rests = 'a hand on the shut door';
    this.alone.hues = this.alone.b.palette.flat().map((v, i) => Math.min(0.85, (v / 255) ** 1.7 * [1.5, 1.35, 1.15][i % 3] + 0.04));
    for (const p of [this.child, this.net, this.alone]) p.beats = { phase: 0, much: 0, lit: 0 };
    for (const s of lives.souls) if ([Net, Alone, [-16.5, -16.9, 8.6]].some((a) => far(s.at, a) < 2.2)) s.away = true;
  }

  weaves(drawn) {
    drawn.adds('net', ...netWoven());
    drawn.adds('door', ...doorGrown());
    const line = new Woven();
    line.cord(Array.from({ length: 9 }, (_, i) => [0, i / 8, 0]), 0.016, 0.9, 0.3);
    drawn.adds('line', ...line.all, 40);
  }

  stands(p, at, yaw, dt, turns = 3) {
    p.yaw += (((yaw - p.yaw + Math.PI * 3) % (Math.PI * 2)) - Math.PI) * (1 - Math.exp(-dt * turns));
    p.at = [at[0], at[1] - p.b.height * 0.92, at[2]];
  }

  people(dt, eye, yaw, looks) {
    const { child, net, alone, self, third } = this, c = third.child, to = (at) => Math.atan2(eye[0] - at[0], eye[2] - at[2]), level = (p) => (p.level = far(p.at, eye) < 5 ? 0 : 1), all = [];
    child.mood.feels(c.state === 'laughs' ? 'joke' : c.state === 'hushed' ? (third.alone.state === 'asks' ? 'afraid' : 'calm') : c.left.own ? 'calm' : 'glad');
    if (c.swims) {
      child.does('darting', { eases: 0.35 });
      this.lives.along(child, c.at, c.way);
      child.look = null;
    } else {
      child.tilt = 0;
      child.flow = [0, 0, 0];
      child.does(c.state === 'laughs' ? 'glad, all of it' : c.state === 'hushed' ? 'listening' : c.left.own ? 'listening' : 'hanging still', { eases: 0.4 });
      const at = c.state === 'hushed' ? Alone : null;
      if (c.state === 'laughs' && c.t > 1.5 && c.t < 2.7) child.yaw += dt * 5.2;
      else this.stands(child, c.at, at ? Math.atan2(at[0] - c.at[0], at[2] - c.at[2]) : to(c.at), dt);
      if (c.state === 'laughs') child.at = [c.at[0], c.at[1] - child.b.height * 0.92, c.at[2]];
      child.look = at ?? eye;
    }
    child.mouth = 0.5 * Math.max(...c.notes);
    const n = third.net;
    net.body.haul = net.was.haul = n.haul ?? 0;
    net.mood.feels(n.state === 'full' ? 'glad' : 'calm');
    net.does(n.state === 'full' ? 'glad, all of it' : 'hauling', { eases: 0.5 });
    this.stands(net, Net, n.state === 'full' ? to(Net) : 0.55, dt);
    net.look = n.light > 0.5 || n.state === 'full' ? eye : [Net[0], Net[1] - 2, Net[2] + 0.4];
    const a = third.alone;
    alone.mood.feels(a.state === 'filled' ? 'glad' : 'calm');
    alone.does(a.state === 'filled' && a.t > 1 ? 'greeting' : a.state === 'kept' ? 'leaning to whoever stayed' : 'a hand on the shut door', { eases: 1.6 });
    this.stands(alone, Alone, a.state === 'asks' || (a.state === 'filled' && a.t < 1) ? Math.PI + 0.3 : to(Alone), dt, 1.1);
    alone.at[1] = Alone[1] - alone.b.height * 0.53;
    alone.look = a.state === 'filled' && a.t > 1 ? eye : a.state === 'kept' ? eye : Door;
    for (const [p, h] of [[child, c], [net, n], [alone, a]]) {
      p.beats = { phase: h.left.phase, much: h.state === 'asks' ? h.left.shimmer : 0, lit: h.lit };
      p.far = far(p.at, eye);
      level(p);
      if (p.far > 46) continue;
      p.goes(dt);
      all.push(p);
    }
    const o = third.own;
    self.body.haul = self.was.haul = this.raised = (this.raised ?? 0) + ((o.hand ? 1 : 0) - (this.raised ?? 0)) * (1 - Math.exp(-dt * 9));
    self.does('a hand on the breastbone');
    self.yaw = yaw;
    self.at = [eye[0] - sin(yaw) * 0.17, eye[1] - 1.63, eye[2] - Math.cos(yaw) * 0.17];
    self.level = 0;
    if (looks[1] < -0.35) {
      self.goes(dt);
      const neck = self.place(21);
      for (let r = 0; r < 3; r++) self.bones.set([0, 0, 0, neck[r]], 22 * 12 + r * 4);
      all.push(self);
    }
    for (const [id, f] of third.friends) {
      if (!this.friends.has(id)) this.friends.set(id, new Person(this.folk, 'ours', { off: 4 }));
      const p = this.friends.get(id);
      p.body.haul = p.was.haul = (p.body.haul ?? 0) + ((f.loud > 0.05 ? 1 : 0) - (p.body.haul ?? 0)) * (1 - Math.exp(-dt * 9));
      p.does('a hand on the breastbone');
      p.yaw = f.yaw;
      p.at = [f.at[0], f.at[1] - 1.63, f.at[2]];
      p.look = eye;
      p.level = 0;
      p.goes(dt);
      all.push(p);
    }
    return all;
  }

  town(near) {
    const { takes, time } = this.third;
    for (const p of near) {
      if (p === this.child || p === this.net || p === this.alone || p === this.self || p.name === 'ours') continue;
      const much = takes * soft((16 - p.far) / 8);
      p.beats = much > 0.02 ? { phase: (time * 0.35 + p.off) % 1, much: 0.5 * much, lit: much } : null;
    }
  }

  things() {
    const n = this.third.net, up = Math.min(3, n.shown), low = Net[1] - 1.15 - (3 - up) * 0.8, all = { net: [], door: [], sponge0: [], shell: [], star: [], line: [] }, sway = 0.06 * sin(this.third.time * 0.9), hands = this.hands();
    const lay = (name, p, size, upward, turn, colour, sky = 0.5, lamp = [40, 60, 60]) => all[name].push(...p, size, ...upward, turn, ...colour, sky, lamp[0] + lamp[1] * 256, lamp[2]), at = [hands[0] + sway, low, hands[2] + 0.03];
    lay('net', at, 1.15, [0, 1, 0], this.third.time * 0.05, [0.92, 0.84, 0.6], 0.8);
    for (let i = 0; i < 14; i++) lay(['sponge0', 'shell', 'star'][i % 3], [at[0] + 0.27 * sin(i * 2.4) * (1 - i / 30), at[1] - 0.45 + 0.05 * i, at[2] + 0.27 * Math.cos(i * 2.4) * (1 - i / 30)], [0.2, 0.17, 0.16][i % 3], [sin(i), 1, Math.cos(i * 3)], i, [[0.9, 0.52, 0.3], [0.92, 0.8, 0.62], [0.8, 0.36, 0.4]][i % 3], 0.6);
    for (let y = low + 1.2, top = Math.max(hands[1], low + 1.3); y < top; y += 0.24) lay('line', [hands[0] + (sway * (top - y)) / Math.max(0.3, top - low - 1.2), y, hands[2] + 0.03], 0.25, [0, 1, 0], y, [0.92, 0.84, 0.6], 0.8);
    lay('door', [Door[0] + 0.05, Door[1], Door[2] + 0.1], 0.86, [0.3, 0, 0.95], 0, [0.5, 0.36, 0.42], 0.5);
    return Object.entries(all).filter(([, v]) => v.length).map(([k, v]) => [k, Float32Array.from(v)]);
  }

  hands() {
    const a = this.net.place(17), b = this.net.place(20);
    return a.map((v, i) => (Number.isFinite(v) && far(a, Net) < 3 ? (v + b[i]) / 2 : Net[i]));
  }

  bubbles(data, n, eye, way, time) {
    const o = this.third.own, much = Math.floor(26 * o.loud);
    for (let i = 0; i < much && n < data.length / 4; i++, n++) {
      const s = (time * 0.9 + i * 0.618) % 1, a = i * 2.4 + time;
      data.set([eye[0] + way[0] * 0.55 + (0.05 + 0.16 * s) * sin(a), eye[1] - 0.24 + way[1] * 0.2 + 1.3 * s, eye[2] + way[2] * 0.55 + (0.05 + 0.16 * s) * Math.cos(a)], n * 4);
      data[n * 4 + 3] = (0.004 + 0.009 * ((i * 0.37) % 1)) * (1 + s);
    }
    return n;
  }
}
