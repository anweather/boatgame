// What moves by itself in the city under the sea: parrotfish in their pens, who go nose down to bite and up again; shoals; people carried along the three currents; everybody else at their work; and the specks that show how the water runs.
import { Person } from './reef.js';
import { Mood } from './skin.js';

const wave = (a) => Math.sin(a);

const Doing = { hangs: ['hanging still', 'listening', 'hanging still', 'upside down, not noticing', 'speaking'], trades: ['speaking', 'listening'], greets: ['greeting', 'glad, all of it'], carries: ['carrying a load'], sits: ['sitting in a current'], sleeps: ['sleeping, tied to a kelp'], 'floats old': ['hanging still'], 'guest sits': ['arms round the knees, knees up'], 'guest tells': ['arms round the knees, knees up'] };
const Grown = ['gossip-round', 'herder', 'keeper', 'grower', 'gossip-long', 'father', 'deepling'], Once = { 0: 'herder', 1: 'keeper', 2: 'father', 3: 'gossip-round', 4: 'gossip-long', 5: 'elder', 6: 'child', 7: 'deepling', 8: 'grower', 9: 'small' };

export class Lives {
  constructor(deep, folk) {
    const f = deep.facts;
    this.deep = deep;
    this.souls = f.souls.map((s, i) => {
      const seat = s.pose === 'sits' || s.pose.startsWith('guest'), name = s.pose.startsWith('guest') ? 'ours' : s.pose === 'floats old' ? 'elder' : s.size < 0.7 ? (i % 3 ? 'child' : 'small') : s.pose === 'carries' && s.at[1] > -12 ? 'herder' : Grown[(i * 5 + s.family) % (s.at[1] < -38 ? 7 : 6)], acts = Doing[s.pose];
      const p = new Person(folk, name, { family: 3 + ((s.family * 7 + (i % 3) * 5) % 40), off: i * 0.73 }), h = p.b.height;
      p.yaw = p.usual = (s.turn * Math.PI) / 180;
      p.act = p.rests = acts[i % acts.length];
      p.at = [...s.at];
      if (s.pose === 'sleeps') {
        const way = p.yaw + Math.PI / 2;
        p.yaw = way + Math.PI;
        p.tilt = -Math.PI / 2;
        p.at = [s.at[0] - Math.sin(way) * h * 0.52, s.at[1] + 0.02, s.at[2] - Math.cos(way) * h * 0.52];
      } else p.at[1] -= seat ? (name === 'ours' ? 0.06 : 0.12) : h * 0.53;
      if (name === 'ours') p.level = 0;
      else if (i % 5 === 0 && s.pose !== 'sleeps') p.mood = new Mood(i % 10 ? 'glad' : 'joke');
      p.feltBefore = p.mood.feeling;
      return p;
    });
    this.carried = Array.from({ length: 30 }, (_, i) => {
      const p = new Person(folk, i % 6 === 4 ? 'child' : Grown[(i * 3) % 7], { family: 3 + ((i * 11) % 40), off: i * 1.3 });
      return Object.assign(p, { act: 'swimming', rests: 'swimming', line: i % 5 < 3 ? 0 : i % 5 - 2, from: (i * 0.3819 + 0.11) % 1, side: wave(i * 2.3) * 0.9, up: wave(i * 3.1) * 0.6 });
    });
    const n = f.pens.reduce((s, p) => s + Math.round(p.wide * 3.4), 0);
    this.parrots = new Float32Array(n * 14);
    this.small = new Float32Array(330 * 14);
    this.specks = Array.from({ length: 2600 }, (_, i) => ({ a: Math.abs(wave(i * 12.9898) * 43758.5453) % 1, b: Math.abs(wave(i * 78.233) * 43758.5453) % 1, c: Math.abs(wave(i * 37.719) * 43758.5453) % 1 }));
  }

  people(time, dt, eye, most = 60) {
    for (const p of this.carried) {
      const l = this.deep.solid.lines[p.line], { at, way } = this.on(p.line, p.from + (time * 1.9) / l.long_, [p.side, p.up]);
      p.yaw = Math.atan2(way[0], way[2]);
      p.tilt = -Math.asin(way[1]) * 0.9;
      const high = p.b.height * 0.55, out = Math.sin(p.tilt) * high;
      p.at = [at[0] - Math.sin(p.yaw) * out, at[1] - Math.cos(p.tilt) * high, at[2] - Math.cos(p.yaw) * out];
      p.flow = way.map((v) => v * -0.4);
    }
    const near = [];
    for (const p of [...this.souls, ...this.carried]) if ((p.far = Math.hypot(p.at[0] - eye[0], p.at[1] + 1 - eye[1], p.at[2] - eye[2])) < 44) near.push(p);
    near.sort((a, b) => a.far - b.far).splice(most);
    for (const p of near) {
      p.look = p.far < 5 && !p.act.startsWith('sleeping') ? eye : null;
      p.goes(dt);
    }
    return near;
  }

  meets(eye, dt) {
    let p = null;
    for (const s of this.souls) if (s.far < 2.4 && !s.b.ours && !s.act.startsWith('sleeping') && (!p || s.far < p.far)) p = s;
    if (p !== this.met) {
      if (this.met) {
        this.met.does(this.met.rests);
        this.met.mood.feels(this.met.feltBefore);
      }
      this.met = p;
      if (p && !p.act.startsWith('sitting')) p.does('greeting', { eases: 0.6 });
      p?.mood.feels('glad');
      return p;
    }
    if (p && !p.tilt) p.yaw += (((Math.atan2(eye[0] - p.at[0], eye[2] - p.at[2]) - p.yaw + Math.PI * 3) % (Math.PI * 2)) - Math.PI) * (1 - Math.exp(-dt * 1.6)) * (p.act.startsWith('sitting') ? 0 : 1);
    return null;
  }

  on(line, share, off = [0, 0]) {
    const l = this.deep.solid.lines[line], n = l.at.length / 3 - 2, s = (((share % 1) + 1) % 1) * n, i = Math.floor(s), t = s - i, a = l.at, p = [0, 1, 2].map((k) => a[i * 3 + k] * (1 - t) + a[i * 3 + 3 + k] * t), w = [0, 1, 2].map((k) => a[Math.min(i + 2, n) * 3 + k] - a[Math.max(i - 1, 0) * 3 + k]), m = Math.hypot(...w) || 1, d = w.map((v) => v / m), h = Math.hypot(d[0], d[2]) || 1;
    return { at: [p[0] + (d[2] / h) * off[0], p[1] + off[1], p[2] - (d[0] / h) * off[0]], way: d };
  }

  fish(time) {
    const f = this.deep.facts, put = (to, o, at, size, pitch, yaw, colour, sky, beat) => to.set([...at, size, pitch, sky, 0, yaw, ...colour, beat, 0, 0], o * 14);
    let o = 0;
    for (const p of f.pens)
      for (let i = 0; i < Math.round(p.wide * 3.4); i++) {
        const seed = i * 2.399 + p.at[0], r = p.wide * 0.86 * Math.sqrt(((i * 0.618) % 1) * 0.9 + 0.06), pace = 0.1 + 0.05 * wave(seed), a = seed + time * pace, bite = Math.max(0, wave(time * 0.35 + seed * 5)) ** 3, y = p.at[1] + 0.35 + (1.2 + 0.7 * wave(seed * 3 + time * 0.2)) * (1 - bite), at = [p.at[0] + Math.cos(a) * r, y, p.at[2] + Math.sin(a) * r];
        put(this.parrots, o++, at, 0.62 + 0.34 * ((i * 0.37) % 1), 0.7 * bite, -a + (pace > 0 ? 0 : Math.PI), i % 3 === 0 ? [0.78, 0.4, 0.5] : i % 3 === 1 ? [0.2, 0.66, 0.62] : [0.3, 0.5, 0.78], 0.95, seed % 1);
      }
    [[8, -13, 12, 16], [52, -19, 17, 11], [-28, -27, 14, 13]].forEach(([x, y, z, wide], s) => {
      const t = time * 0.11 + s * 2, c = [x + Math.cos(t) * wide, y + 2.5 * wave(t * 1.7), z + this.deep.facts.edge[Math.max(0, Math.round(x + 104))] * 0.5 + wave(t * 1.3) * 4], v = [-Math.sin(t) * wide, 4.2 * Math.cos(t * 1.7), Math.cos(t * 1.3) * 5], yaw = Math.atan2(v[0], v[2]);
      for (let i = 0; i < 110; i++) {
        const u = this.specks[s * 110 + i], q = [(u.a - 0.5) * 7, (u.b - 0.5) * 2.6, (u.c - 0.5) * 7], k = 1 + 0.12 * wave(time * 0.7 + i);
        const at = [c[0] + q[0] * k, c[1] + q[1] * k, c[2] + q[2] * k];
        put(this.small, s * 110 + i, at, 0.2, 0.1 * wave(time + i), yaw + 0.25 * wave(time * 0.9 + i * 0.7), s === 1 ? [0.9, 0.7, 0.25] : [0.72, 0.82, 0.86], 0.9, u.a);
      }
    });
    return { parrotfish: this.parrots, smallfish: this.small };
  }

  drift(data, many, eye, time) {
    for (let i = 0; i < many; i++) {
      const s = this.specks[i], o = i * 8;
      let at, back, bright;
      if (i % 4) {
        const line = i % 3, l = this.deep.solid.lines[line], a = s.a * 6.283, r = 2.1 * Math.sqrt(s.b), off = [Math.cos(a) * r, Math.sin(a) * r * 0.8], q = this.on(line, s.c + (time * 1.9) / l.long_, off);
        at = q.at;
        back = q.way.map((v) => v * -0.2);
        bright = 0.5 + s.a * 0.5;
      } else {
        const box = 16, q = [s.a * box + time * 0.05, s.b * box - time * 0.02, s.c * box + time * 0.04];
        at = q.map((v, k) => eye[k] + ((((v - eye[k]) % box) + box) % box) - box / 2);
        back = [0.012, 0.012, 0];
        bright = 0.35;
      }
      data[o] = at[0];
      data[o + 1] = at[1];
      data[o + 2] = at[2];
      data[o + 3] = bright;
      data[o + 4] = at[0] + back[0];
      data[o + 5] = at[1] + back[1];
      data[o + 6] = at[2] + back[2];
      data[o + 7] = bright * 0.15;
    }
  }
}
