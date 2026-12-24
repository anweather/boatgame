// What moves by itself in the city under the sea: parrotfish in their pens, who go nose down to bite and up again; shoals; people carried along the three currents; everybody else at their work; what the hour changes: the herd driven out in the morning, children through their hoops by day, somebody feeding the street's lamps at dusk, people tied to a kelp with a bow at night; and the specks and bubbles.
import { Person } from './reef.js';
import { Mood } from './skin.js';
import { LampEvery, LampFrom, burns, feeds, pastured } from './hours.js';

const wave = (a) => Math.sin(a);

const Doing = { hangs: ['hanging still', 'listening', 'hanging still', 'upside down, not noticing', 'speaking'], trades: ['speaking', 'listening'], greets: ['greeting', 'glad, all of it'], carries: ['carrying a load'], shakes: ['shaking out a cloth'], 'chats by the door': ['sitting in a current'], sits: ['sitting in a current'], sleeps: ['asleep, wrapped in a leaf'], 'floats old': ['hanging still'], 'guest sits': ['arms round the knees, knees up'], 'guest tells': ['arms round the knees, knees up'], 'quarrels grower': ['shouting, pointing at it'], 'quarrels herder': ['taking it badly'], watches: ['listening'], laughs: ['laughing at it'], teaches: ['speaking'], learns: ['listening', 'hanging still'], 'learns badly': ['upside down, not noticing'], fills: ['holding out a bell'], minds: ['listening', 'speaking'], swings: ['sitting in a current'], grows: ['holding out a bell', 'speaking'], awaits: ['sitting in a current'] };
const Named = { 'quarrels grower': 'grower', 'quarrels herder': 'herder', watches: 'gossip-long', laughs: 'child', teaches: 'elder', fills: 'keeper', awaits: 'keeper', grows: 'grower' }, Felt = { 'quarrels grower': 'angry', 'quarrels herder': 'angry', laughs: 'joke', 'learns badly': 'joke', awaits: 'glad' };
const Round = [[11.5, -17, -29.5], [13, -10, -27.6], [14.6, -6.2, -27.6], [18.4, -7.3, -30.6], [22.6, -6.3, -33.2], [27, -7.2, -35.4], [31, -7, -36.4], [32.6, -9.6, -36.6], [32.2, -15, -37.2], [30.5, -20.5, -36.5], [24.5, -23, -31.5], [17, -21.5, -29]];
const Brings = { shells: ['basket', 'Shells'], 'kelp flour': ['basket', 'Kelp to be ground'], lamps: ['lamp', 'A lamp, fed and sleepy'], silk: ['bladder', 'Sea silk, by the bagful'], sponges: ['sponge0', 'A sponge that has let go'], 'things from above': ['jar', 'Something with a handle'], beads: ['jar', 'Beads'], 'salted light': ['lamp', 'Light, unsalted'], "babies' floats": ['float', 'A float with a new knot'] };
const Homely = [['lamp', 'A lamp that has just eaten'], ['basket', 'Kelp for a bed'], ['jar', 'Supper, still moving'], ['float', 'Whatever keeps the baby from drifting']];
const Grown = ['gossip-round', 'herder', 'keeper', 'grower', 'gossip-long', 'father', 'deepling'], Once = { 0: 'herder', 1: 'keeper', 2: 'father', 3: 'gossip-round', 4: 'gossip-long', 5: 'elder', 6: 'child', 7: 'deepling', 8: 'grower', 9: 'small' };

const Errands = [[20, -13, 9.5], [30, -14.5, 11], [40, -17, 10.5], [50, -19.5, 9.5], [56, -20, 10], [54, -30, 13], [44, -33, 13.5], [33, -30, 13], [23, -24, 10.5], [10, -27, 11], [-4, -30, 11], [-10, -20, 10], [2, -14.5, 9]];

export class Lives {
  constructor(deep, folk) {
    const f = deep.facts;
    this.deep = deep;
    this.souls = f.souls.map((s, i) => {
      const seat = s.pose === 'sits' || s.pose === 'awaits' || s.pose.startsWith('chats') || s.pose === 'swings' || s.pose.startsWith('guest'), name = Named[s.pose] ? Named[s.pose] : s.pose.startsWith('guest') ? 'ours' : s.pose === 'floats old' ? 'elder' : s.size < 0.7 ? (i % 3 ? 'child' : 'small') : s.pose === 'carries' && s.at[1] > -12 ? 'herder' : Grown[(i * 5 + s.family) % (s.at[1] < -38 ? 7 : 6)], acts = Doing[s.pose];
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
      else if (i % 5 === 0 && s.pose !== 'sleeps' && !Felt[s.pose]) p.mood = new Mood(i % 10 ? 'glad' : 'joke');
      if (Felt[s.pose]) p.mood = new Mood(Felt[s.pose]);
      p.feltBefore = p.mood.feeling;
      p.pose = s.pose;
      const leans = /^(hangs|trades|greets|floats old)$/.test(s.pose) && !p.act.startsWith('upside') ? [0.12, 0.55, -0.3, 0.8, 0.3, -0.5, 0.65][(i * 3) % 7] : 0;
      if (leans) {
        const c = p.at[1] + h * 0.55;
        p.tilt = leans;
        p.at = [p.at[0] - Math.sin(p.yaw) * Math.sin(leans) * h * 0.55, c - Math.cos(leans) * h * 0.55, p.at[2] - Math.cos(p.yaw) * Math.sin(leans) * h * 0.55];
      }
      p.day = { at: [...p.at], yaw: p.yaw, act: p.act, tilt: p.tilt };
      p.out = !seat && s.pose !== 'sleeps' && !deep.solid.within(s.at) && (i % 7 || s.size < 0.7) && s.pose !== 'teaches' && s.pose !== 'fills';
      if (s.pose === 'swings') p.out = true;
      if (/^(shakes|chats)/.test(s.pose)) p.out = false;
      if (s.pose === 'carries') this.sent(p, i);
      return p;
    });
    for (const p of Errands) if (p.length === 3 && !p.laid) p[2] += f.edge[Math.round(p[0] - f.solid.lo[0])], (p.laid = true);
    this.carried = Array.from({ length: 30 }, (_, i) => {
      const p = new Person(folk, i % 6 === 4 ? 'child' : Grown[(i * 3) % 7], { family: 3 + ((i * 11) % 40), off: i * 1.3 });
      return Object.assign(p, { act: 'swimming', rests: 'swimming', line: i % 5 < 3 ? 0 : i % 5 - 2, from: (i * 0.3819 + 0.11) % 1, side: wave(i * 2.3) * 0.9, up: wave(i * 3.1) * 0.6 });
    });
    this.playing = Array.from({ length: 7 }, (_, i) => Object.assign(new Person(folk, i % 3 === 2 ? 'small' : 'child', { family: 3 + ((i * 13) % 40), off: i * 1.9 }), { act: i % 2 ? 'darting' : 'swimming', rests: 'swimming', from: i / 7 + 0.05 * wave(i * 5), mood: new Mood('glad') }));
    this.feeder = Object.assign(new Person(folk, 'deepling', { off: 2 }), { act: 'swimming', rests: 'swimming' });
    this.driver = Object.assign(new Person(folk, 'herder', { off: 5 }), { act: 'swimming', rests: 'swimming', holds: false });
    this.walking = Array.from({ length: 13 }, (_, i) => Object.assign(new Person(folk, Grown[(i * 4 + 1) % 6], { family: 3 + ((i * 17) % 40), off: i * 2.1 }), { act: i % 3 ? 'swimming' : 'turning', rests: 'swimming', from: i / 13 + 0.03 * wave(i * 3), aside: 0.8 * wave(i * 5) }));
    this.beds = this.made();
    this.h = 0;
    this.bells = f.bells;
    const n = f.pens.reduce((s, p) => s + Math.round(p.wide * 3.4), 0);
    this.parrots = new Float32Array(n * 14);
    this.small = new Float32Array(330 * 14);
    this.specks = Array.from({ length: 2600 }, (_, i) => ({ a: Math.abs(wave(i * 12.9898) * 43758.5453) % 1, b: Math.abs(wave(i * 78.233) * 43758.5453) % 1, c: Math.abs(wave(i * 37.719) * 43758.5453) % 1 }));
  }

  sent(p, i) {
    const from = [p.day.at[0], p.day.at[1] + p.b.height * 0.55, p.day.at[2]], goals = [];
    for (const h of this.deep.solid.homes) {
      if (h.away || h.kind === 'Bell' || h.kind === 'Skull') continue;
      const front = h.kind === 'Stall' ? [[h.at[0] + h.s * 1.9, h.at[1] + 1.8, h.at[2] + h.c * 1.9]] : h.doors.map((d) => d.at.map((v, c) => v + d.way[c] * 1.15));
      for (const at of front) {
        const m = Math.hypot(...at.map((v, c) => v - from[c]));
        if (m > 5.5 && m < 24 && !this.taken?.has(h) && this.deep.solid.clear(from, at, 0.6)) goals.push({ h, at, m });
      }
    }
    if (!goals.length) return void (p.thing = 'basket');
    const g = goals.sort((a, b) => a.m - b.m)[Math.min(goals.length - 1, i % 3)], [thing, what] = g.h.kind === 'Stall' ? Brings[g.h.who] ?? ['jar', 'More of the same'] : Homely[i % Homely.length], who = g.h.who;
    (this.taken ??= new Set()).add(g.h);
    Object.assign(p, { errand: { from, to: g.at, long: g.m, off: i * 7.3 }, thing, says: [['calm', g.h.kind === 'Stall' ? `${what}, for the one who sells ${who}.` : `${what}, for ${who}.`]] });
  }

  runs(p, time) {
    const { from, to, long, off } = p.errand, goes = long / 0.85, comes = long / 1.5, waits = 5, whole = goes + comes + waits * 2, t = (time + off) % whole, mix = (s) => from.map((v, i) => v + (to[i] - v) * s), way = to.map((v, i) => v - from[i]);
    p.full = t < goes + waits * 0.6 || t > whole - waits * 0.5;
    if (p === this.met) return;
    if (t < goes) (p.does('carrying a load'), this.along(p, mix(t / goes), way, true));
    else if (t < goes + waits) (p.does(p.full ? 'holding out a bell' : 'greeting'), this.along(p, to, way, true));
    else if (t < goes + waits + comes) (p.does('swimming'), this.along(p, mix(1 - (t - goes - waits) / comes), way.map((v) => -v)));
    else (p.does('hanging still'), this.along(p, from, way, true));
  }

  thing(at, size, up, turn, colour) {
    const a = this.air?.(at) ?? { sky: 0.6, lamp: [0, 0, 0] }, l = a.lamp.map((v) => Math.min(255, Math.floor(Math.sqrt(v / 4) * 255)));
    return [...at, size, ...up, turn, ...colour, a.sky, l[0] + l[1] * 256, l[2]];
  }

  hands(p) {
    const [a, b] = [17, 20].map((k) => p.place(k));
    return { mid: a.map((v, i) => (v + b[i]) / 2), wide: Math.hypot(...a.map((v, i) => v - b[i])), turn: Math.atan2(a[2] - b[2], b[0] - a[0]) };
  }

  handed(near) {
    const all = { bow: [], cloth: [], wrap: [] }, put = (name, ...how) => (all[name] ??= []).push(...this.thing(...how));
    for (const b of this.beds) if (b.whose.asleep && b.whose.far < 40) all.bow.push(...b.bow);
    for (const p of near) {
      if (p.far > 34) continue;
      if (p.act === 'asleep, wrapped in a leaf') {
        const [at, up] = [p.place(1, [0, -p.b.joints[1][1] - 0.02, 0]), p.place(1, [0, 1 - p.b.joints[1][1], 0])], axis = up.map((v, i) => v - at[i]), hips = p.place(1), front = p.place(1, [0, 0, 1]).map((v, i) => v - hips[i]), across = Math.hypot(axis[0], axis[2]) || 1, side = [axis[2] / across, 0, -axis[0] / across], fore = [side[1] * axis[2] - side[2] * axis[1], side[2] * axis[0] - side[0] * axis[2], side[0] * axis[1] - side[1] * axis[0]];
        put('wrap', at, p.b.height * 0.73, axis, Math.atan2(-front.reduce((n, v, i) => n + v * side[i], 0), front.reduce((n, v, i) => n + v * fore[i], 0)), [[0.56, 0.64, 0.26], [0.78, 0.66, 0.26], [0.62, 0.5, 0.28]][Math.round(p.off * 7) % 3]);
      } else if (p.pose === 'shakes' && p.act === 'shaking out a cloth') {
        const h = this.hands(p);
        put('cloth', [h.mid[0], h.mid[1] + 0.03, h.mid[2]], Math.max(0.62, h.wide * 2.6), [0, 1, 0], -p.yaw, p.off % 2 > 1 ? [0.88, 0.8, 0.62] : [0.86, 0.48, 0.5]);
      } else if (p.pose === 'quarrels grower') put('lettuce0', p.place(17, [0, 0.06, 0.04]), 0.34, [0, 1, 0], 1, [0.86, 0.48, 0.5]);
      else if (p.thing && p.full !== false && /load|bell/.test(p.act)) {
        const h = this.hands(p), up = p.thing === 'basket' ? 0 : 0.1;
        put(p.thing, [h.mid[0], h.mid[1] + up, h.mid[2]], { basket: 0.24, jar: 0.15, float: 0.17, bladder: 0.2, sponge0: 0.4, lamp: 1 }[p.thing], [0, 1, 0], h.turn, p.thing === 'lamp' ? [1, 0.5, 0.2] : p.thing === 'basket' ? [0.72, 0.64, 0.44] : p.thing === 'jar' ? [0.84, 0.62, 0.28] : [0.86, 0.48, 0.5]);
        if (p.thing === 'basket') for (let i = 0; i < 4; i++) put('shell', [h.mid[0] + 0.09 * Math.cos(i * 1.6), h.mid[1] + 0.17, h.mid[2] + 0.09 * Math.sin(i * 1.6)], 0.07, [0, 1, 0], i * 2, i % 2 ? [0.88, 0.8, 0.62] : [0.86, 0.48, 0.5]);
      } else if (p.act === 'holding out a bell') {
        const h = this.hands(p);
        put('jar', [h.mid[0], h.mid[1] - 0.08, h.mid[2]], 0.13, [0, 1, 0], h.turn, [0.88, 0.8, 0.62]);
      }
    }
    return Object.fromEntries(Object.entries(all).map(([k, v]) => [k, Float32Array.from(v)]));
  }

  quarrels(time) {
    for (const p of this.souls) {
      if (!p.pose.startsWith('quarrels') || p === this.met) continue;
      const mine = Math.floor(time / 4.4) % 2 === (p.pose.endsWith('herder') ? 1 : 0);
      p.does(mine ? (p.pose.endsWith('herder') ? 'shouting, arms flung' : 'shouting, pointing at it') : 'taking it badly', { eases: 0.35 });
      p.mouth = mine ? 0.55 + 0.6 * Math.abs(wave(time * 7.1) * wave(time * 2.3 + 1)) : 0;
    }
  }

  made() {
    const k = this.deep.floats('things-kelp'), beds = [];
    for (let i = 0; i < k.length; i += 14) {
      const size = k[i + 3], t = (size > 3.2 ? 1.9 : 1.45) / size;
      if (size < 2.6) continue;
      const by = size * 0.62 * t * t, stem = [k[i] + k[i + 4] * by, k[i + 1] + t * size - size * 0.2 * t * t * Math.hypot(k[i + 4], k[i + 5], k[i + 6]) + k[i + 5] * by, k[i + 2] + k[i + 6] * by];
      if (beds.some((b) => Math.hypot(...b.stem.map((v, c) => v - stem[c])) < 1.5) || this.deep.solid.off(stem) < 0.7) continue;
      beds.push({ stem, yaw: Math.atan2(k[i + 4], k[i + 6]) + 0.6 * wave(i), colour: [[0.86, 0.42, 0.5], [0.9, 0.72, 0.3], [0.35, 0.6, 0.62], [0.88, 0.8, 0.62]][(i / 14) % 4] });
    }
    for (const p of this.souls.filter((p) => p.out)) {
      let best = null, off = 60;
      for (const b of beds) {
        const d = b.whose ? 1e9 : Math.hypot(...b.stem.map((v, c) => v - p.day.at[c]));
        if (d < off) [best, off] = [b, d];
      }
      if (!best) continue;
      best.whose = p;
      const f = [Math.sin(best.yaw), Math.cos(best.yaw)], h = p.b.height;
      const tilt = -1.36 - 0.08 * wave(p.off * 5), high = h * 0.58, c = [best.stem[0] + f[0] * 0.24, best.stem[1], best.stem[2] + f[1] * 0.24], yaw = best.yaw + Math.PI, out = Math.sin(tilt) * high;
      p.bed = { at: [c[0] - Math.sin(yaw) * out, c[1] - Math.cos(tilt) * high, c[2] - Math.cos(yaw) * out], yaw, tilt, act: 'asleep, wrapped in a leaf' };
      best.bow = [c[0], c[1] + 0.22, c[2], 0.17, 0, 1, 0, best.yaw + Math.PI, ...best.colour.map((v) => v * 0.7), 0.35, 8 + 16 * 256, 16];
    }
    return beds.filter((b) => b.whose);
  }

  sleeps(p, h, eye, way, held) {
    const night = h > 0.8 || h < -0.86;
    if (p.asleep === night || !p.bed) return;
    const to = [p.at[0] - eye[0], p.at[1] + 1 - eye[1], p.at[2] - eye[2]], far = Math.hypot(...to), seen = far < 28 && (!way || (to[0] * way[0] + to[1] * way[1] + to[2] * way[2]) / far > 0.35);
    if (seen && !held) return;
    p.asleep = night;
    const place = night ? p.bed : p.day;
    p.tilt = place.tilt ?? 0;
    p.at = [...place.at];
    p.yaw = p.usual = place.yaw;
    p.act = p.rests = place.act;
    p.mood = new Mood(night ? 'calm' : p.feltBefore);
  }

  along(p, at, way, act) {
    const high = p.b.height * 0.55, m = Math.hypot(...way) || 1, w = way.map((v) => v / m);
    p.yaw = Math.atan2(w[0], w[2]);
    p.tilt = act ? 0 : -Math.asin(w[1]) * 0.9;
    const out = Math.sin(p.tilt) * high;
    p.at = [at[0] - Math.sin(p.yaw) * out, at[1] - Math.cos(p.tilt) * high, at[2] - Math.cos(p.yaw) * out];
    p.flow = w.map((v) => v * -0.4);
  }

  ring(share, by = Round) {
    const n = by.length, s = (((share % 1) + 1) % 1) * n, i = Math.floor(s), t = s - i, [a, b, c, d] = [-1, 0, 1, 2].map((k) => by[(i + k + n) % n]);
    const at = b.map((v, k) => 0.5 * (2 * v + (c[k] - a[k]) * t + (2 * a[k] - 5 * v + 4 * c[k] - d[k]) * t * t + (3 * v - a[k] - 3 * c[k] + d[k]) * t ** 3)), way = b.map((v, k) => 0.5 * (c[k] - a[k] + 2 * (2 * a[k] - 5 * v + 4 * c[k] - d[k]) * t + 3 * (3 * v - a[k] - 3 * c[k] + d[k]) * t * t));
    return { at, way };
  }

  busy(time, h) {
    const all = [], edge = this.deep.facts.edge, at = (x) => edge[Math.max(0, Math.min(edge.length - 1, Math.round(x - this.deep.solid.lo[0])))];
    if (h > -0.72 && h < 0.62) for (const p of this.playing) {
      const { at, way } = this.ring(p.from + time / 38);
      this.along(p, at, way);
      all.push(p);
    }
    if (Math.abs(h) < 0.8) for (const p of this.walking) {
      const { at, way } = this.ring(p.from + time / 150, Errands);
      this.along(p, [at[0], at[1] + p.aside, at[2]], way);
      all.push(p);
    }
    const f = feeds(h);
    if (f) {
      const p = this.feeder, x = f.x, lamp = LampFrom - LampEvery * Math.round((LampFrom - x) / LampEvery), rests = f.rests;
      this.along(p, [x + 0.9, -41.5 + 0.25 * wave(time * 0.7), at(x) + 7.4], [-1, 0, 0], true);
      p.yaw = rests ? Math.atan2(lamp - x - 0.9, 2.6) : -Math.PI / 2;
      p.does(rests ? 'holding out a bell' : 'swimming');
      all.push(p);
    }
    const flock = pastured(h);
    if (flock.moves) {
      const p = this.driver;
      this.along(p, flock.at.map((v, i) => v + flock.way[i] * -2.6 + (i === 1 ? 0.9 : 0)), flock.way);
      all.push(p);
    }
    for (const p of all) p.playing = true;
    return all;
  }

  foam(data, eye, time, diving, t, breath = null) {
    let n = 0;
    const put = (x, y, z, r) => n < data.length / 4 && data.set([x, y, z, r], n++ * 4), u = (i, s) => Math.abs(wave(i * 12.9898 + s * 78.233) * 43758.5453) % 1;
    breath?.foam(put, time);
    for (const [k, c] of this.deep.facts.kitchens.entries()) {
      const far = Math.hypot(...c.map((v, i) => v - eye[i]));
      if (far > 62 || k % 7 === 5) continue;
      const many = 22, fat = Math.max(1, far / 11);
      for (let i = 0; i < many; i++) {
        const own = u(i, k + 9), s = (time / 11 + (i + 0.6 * own) / many) % 1, up = 9.5 * s, big = (0.022 + 0.05 * own ** 3) * (1 + s) * fat;
        if (c[1] + up < -0.2) put(c[0] + (0.05 + 0.5 * s) * wave(up * 1.1 - time * 0.8 + k + own), c[1] + up, c[2] + (0.05 + 0.4 * s) * wave(up * 0.9 - time * 0.6 + k * 2 + own * 2), big * Math.min(1, (1 - s) * 5));
      }
    }
    for (const p of this.nearOnes ?? []) if (p.act === 'asleep, wrapped in a leaf' && p.far < 16) {
      const s = ((time + p.off * 3) / 6.5) % 1, m = p.place(22, [0, 0.0, 0.13]);
      for (let i = 0; i < 3; i++) if (s > i * 0.05) put(m[0] + 0.04 * wave(time * 3 + i), m[1] + 0.05 + (s - i * 0.05) * 3.2, m[2] + 0.04 * wave(time * 2.6 + i * 2), (0.016 + 0.012 * i) * Math.min(1, s * 9) * Math.min(1, (1 - s) * 6));
    }
    if (diving) {
      const [x, y, z] = diving.at, rush = Math.max(0, 1 - t / 7);
      for (let i = 0; i < 40 + 110 * rush; i++) {
        const life = i < 40 ? 7 : 2.4, s = (time / life + u(i, 1)) % 1, a = u(i, 2) * 6.283, up = s * Math.min(9, 1.2 - y) , r = 1.46 + 0.3 * s + 0.12 * wave(time * 3 + i);
        if (y + up < -0.1) put(x + Math.cos(a) * r, y + up, z + Math.sin(a) * r, (0.012 + 0.045 * u(i, 3) ** 3) * (1 + s));
      }
    }
    for (const b of this.bells) for (let i = 0; i < 46; i++) {
      const s = (time / 9 + u(i, b.wide)) % 1, a = (u(i, 5) - 0.5) * 1.5, off = b.wide + 0.32 + 3.2 * Math.min(1, s * 2.4), rises = s < 0.3 ? s * 1.4 : 0.42 + (s - 0.3) * 12;
      put(b.at[0] + Math.sin(a) * off + 0.08 * wave(time * 2.6 + i), b.at[1] - 0.04 + rises, b.at[2] + Math.cos(a) * off + 0.08 * wave(time * 2.1 + i * 3), (0.02 + 0.08 * u(i, 3) ** 3) * (1 + 0.6 * s));
    }
    return n;
  }

  people(time, dt, eye, most = 60, h = 0, way = null, held = false) {
    this.h = h;
    for (const p of this.souls) this.sleeps(p, h, eye, way, held);
    for (const p of this.carried) {
      const l = this.deep.solid.lines[p.line], { at, way } = this.on(p.line, p.from + (time * 1.9) / l.long_, [p.side, p.up]);
      p.yaw = Math.atan2(way[0], way[2]);
      p.tilt = -Math.asin(way[1]) * 0.9;
      const high = p.b.height * 0.55, out = Math.sin(p.tilt) * high;
      p.at = [at[0] - Math.sin(p.yaw) * out, at[1] - Math.cos(p.tilt) * high, at[2] - Math.cos(p.yaw) * out];
      p.flow = way.map((v) => v * -0.4);
    }
    for (const p of this.souls) if (p.errand && !p.asleep) this.runs(p, time);
    this.quarrels(time);
    const near = [];
    for (const p of [...this.souls, ...(Math.abs(h) > 0.8 ? this.carried.slice(0, 7) : this.carried), ...this.busy(time, h)]) if ((p.far = Math.hypot(p.at[0] - eye[0], p.at[1] + 1 - eye[1], p.at[2] - eye[2])) < 44) near.push(p);
    near.sort((a, b) => a.far - b.far).splice(most);
    this.turn = (this.turn ?? 0) + 1;
    near.forEach((p, i) => {
      if (p.name !== 'ours') p.level = p.far < 2.7 ? 0 : p.far < 8.5 ? 1 : 2;
      p.owed = (p.owed ?? 0) + dt;
      const to = p.far > 4 && way ? ((p.at[0] - eye[0]) * way[0] + (p.at[1] + 1 - eye[1]) * way[1] + (p.at[2] - eye[2]) * way[2]) / p.far : 1;
      if (!held && (to < 0.2 || (p.far > 9 && (i + this.turn) % 3 && p.gone))) return;
      p.gone = true;
      p.look = p.pose?.startsWith('quarrels') ? this.other(p) : p.far < 5 && !/^(sleeping|asleep)/.test(p.act) ? eye : null;
      p.goes(p.owed);
      p.owed = 0;
    });
    return (this.nearOnes = near);
  }

  other(p) {
    const o = this.souls.find((s) => s !== p && s.pose.startsWith('quarrels'));
    return [o.at[0], o.at[1] + o.b.height * 0.92, o.at[2]];
  }

  meets(eye, dt) {
    let p = null;
    for (const s of this.souls) if (s.far < (s.pose === 'awaits' ? 5 : 2.4) && !s.asleep && !s.b.ours && !/^(sleeping|asleep)/.test(s.act) && (!p || s.far < p.far)) p = s;
    if (p !== this.met) {
      if (this.met) {
        this.met.does(this.met.rests);
        this.met.mood.feels(this.met.feltBefore);
      }
      this.met = p;
      if (p && !p.act.startsWith('sitting') && p.feltBefore !== 'angry') p.does('greeting', { eases: 0.6 });
      if (p && p.feltBefore !== 'angry') p.mood.feels('glad');
      return p;
    }
    if (p && Math.abs(p.tilt) < 1) p.yaw += (((Math.atan2(eye[0] - p.at[0], eye[2] - p.at[2]) - p.yaw + Math.PI * 3) % (Math.PI * 2)) - Math.PI) * (1 - Math.exp(-dt * 1.6)) * (p.act.startsWith('sitting') ? 0 : 1);
    return null;
  }

  on(line, share, off = [0, 0]) {
    const l = this.deep.solid.lines[line], n = l.at.length / 3 - 2, s = (((share % 1) + 1) % 1) * n, i = Math.floor(s), t = s - i, a = l.at, p = [0, 1, 2].map((k) => a[i * 3 + k] * (1 - t) + a[i * 3 + 3 + k] * t), w = [0, 1, 2].map((k) => a[Math.min(i + 2, n) * 3 + k] - a[Math.max(i - 1, 0) * 3 + k]), m = Math.hypot(...w) || 1, d = w.map((v) => v / m), h = Math.hypot(d[0], d[2]) || 1;
    return { at: [p[0] + (d[2] / h) * off[0], p[1] + off[1], p[2] - (d[0] / h) * off[0]], way: d };
  }

  fish(time) {
    const f = this.deep.facts, put = (to, o, at, size, pitch, yaw, colour, sky, beat) => to.set([...at, size, pitch, sky, 0, yaw, ...colour, beat, 0, 0], o * 14);
    let o = 0;
    const flock = pastured(this.h);
    for (const p of f.pens)
      for (let i = 0; i < Math.round(p.wide * 3.4); i++) {
        const seed = i * 2.399 + p.at[0], r = p.wide * 0.86 * Math.sqrt(((i * 0.618) % 1) * 0.9 + 0.06), pace = 0.1 + 0.05 * wave(seed), a = seed + time * pace, bite = Math.max(0, wave(time * 0.35 + seed * 5)) ** 3, y = p.at[1] + 0.35 + (1.2 + 0.7 * wave(seed * 3 + time * 0.2)) * (1 - bite), at = [p.at[0] + Math.cos(a) * r, y, p.at[2] + Math.sin(a) * r];
        if (p === f.pens[0] && flock.out > 0) {
          const u = this.specks[i], own = 0.9 + 0.25 * wave(i), q = [(u.a - 0.5) * 7, (u.b - 0.35) * 1.9, (u.c - 0.5) * 7], from = [...at];
          for (let c = 0; c < 3; c++) at[c] = from[c] * (1 - flock.out) + (flock.at[c] + q[c] * own + 0.3 * wave(time * 0.6 + i + c)) * flock.out;
        }
        put(this.parrots, o++, at, 0.62 + 0.34 * ((i * 0.37) % 1), 0.7 * bite, p === f.pens[0] && flock.moves ? Math.atan2(flock.way[0], flock.way[2]) + 0.3 * wave(i) : -a + (pace > 0 ? 0 : Math.PI), i % 3 === 0 ? [0.78, 0.4, 0.5] : i % 3 === 1 ? [0.2, 0.66, 0.62] : [0.3, 0.5, 0.78], 0.95, seed % 1);
      }
    [[8, -13, 12, 16], [52, -19, 17, 11], [-28, -27, 14, 13]].forEach(([x, y, z, wide], s) => {
      const t = time * 0.11 + s * 2, c = [x + Math.cos(t) * wide, y + 2.5 * wave(t * 1.7), z + this.deep.facts.edge[Math.max(0, Math.round(x - this.deep.solid.lo[0]))] * 0.5 + wave(t * 1.3) * 4], v = [-Math.sin(t) * wide, 4.2 * Math.cos(t * 1.7), Math.cos(t * 1.3) * 5], yaw = Math.atan2(v[0], v[2]);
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
