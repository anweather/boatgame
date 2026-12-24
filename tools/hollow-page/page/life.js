// The people of the hollow by its clock: those who sit, work and talk in their places; those who go along its ways with a lamp; the boats on the lake; and the crowd that goes with the Light, each with a place of their own in it, who move when it has left them: old people with their chairs, four who hold a sheet up into it, sellers who drag their sledges after it.
import { Figure } from './people.js';

const Turn = Math.PI * 2, hashed = (n) => {
  const x = Math.sin(n * 127.1 + 11.7) * 43758.5453;
  return x - Math.floor(x);
}, toward = (from, to) => ((((to - from + Math.PI) % Turn) + Turn) % Turn) - Math.PI;

const Does = {
  sits: ['hands on the knees, on a seat', 'elbows on the knees', 'hands in the lap, on a seat', 'chin in hand, on a seat'], eats: ['eating, on a seat'], cooks: ['stirring a pot'], talks: ['talking, on a seat', 'nodding, on a seat', 'talking, on a seat'],
  stands: ['listening, standing', 'hands on the hips, standing'], sells: ['hands on the hips, standing', 'talking, standing'], mends: ['twisting cord, on a seat', 'plaiting a basket, on a seat'], stirs: ['stirring a pot'], weaves: ['weaving at the loom, standing'],
  hammers: ['hammering'], pumps: ['hauling'], learns: ['hands in the lap, on a seat', 'elbows on the knees', 'listening, standing'], teaches: ['pointing the way, standing', 'talking, standing'], drinks: ['drinking, on a seat', 'a cup in the hand, on a seat'], fills: ['filling a gourd, on the heels'],
  fishes: ['arms round the knees, knees up'], hauls: ['hauling'], carries: ['a jar on the head, standing'], washes: ['rubbing the hands, on the heels'], plays: ['hopping', 'cheering, standing'], gathers: ['digging, on the heels'], shouts: ['hailing, standing'], cuts: ['hammering'],
};
const Holds = { 'eating, on a seat': 'Plate', 'a cup in the hand, on a seat': 'Cup', 'drinking, on a seat': 'Cup', 'twisting cord, on a seat': 'Cord', 'plaiting a basket, on a seat': 'Basket', 'stirring a pot': 'Spoon', hammering: 'Mallet', 'filling a gourd, on the heels': 'Gourd', 'a jar on the head, standing': 'Jar', 'carrying a basket': 'FullBasket' };
const Old = [6, 7], Young = [8, 9], Grown = [0, 1, 2, 3, 4, 5];
const Cloth = [[196, 184, 154], [150, 131, 100], [134, 58, 34], [176, 116, 40], [44, 52, 72], [92, 46, 54], [168, 158, 138], [120, 104, 84]];

export class Life {
  constructor(folk, facts, floor) {
    Object.assign(this, { folk, facts, floor, all: [], light: [], walkers: [], boats: [], sledges: [], sheets: [], chairs: [], looks: folk.looks.filter((l) => !l.own), own: folk.looks.filter((l) => l.own) });
    this.n = 0;
    for (const s of facts.stands) this.stands(s);
    this.crowd();
    this.ways();
    this.rowed();
    this.talkers = facts.lamps.map((l, i) => [l, i]).filter(([l]) => !l[8] && l[3] > 1.4 && l[1] > 1).filter((_, i) => i % 13 === 4).map(([, i]) => i);
  }

  person(builds, salt, only) {
    const n = ++this.n, child = builds === Young, named = (l) => this.folk.builds[l.build].name, greens = (l) => /cress|keeper/.test(named(l)), grownOwn = this.own.filter((l) => !l.child && !l.old && (only ? named(l).includes(only) : !greens(l))), pick = hashed(n * 3 + salt);
    const theirs = child ? this.own.filter((l) => l.child) : builds === Old ? this.own.filter((l) => l.old) : grownOwn;
    if (theirs.length && !(builds === Old && salt === 5)) {
      const l = theirs[Math.floor(hashed(n * 7) * theirs.length)];
      return new Figure(this.folk, l.build, l.wears, { size: 0.95 + 0.1 * hashed(n * 5) });
    }
    const build = builds[Math.floor(hashed(n * 13 + salt) * builds.length)], some = this.looks.filter((l) => l.build === build), base = (some.length ? some : this.looks)[Math.floor(hashed(n * 29) * (some.length || this.looks.length))];
    const c = (k) => Cloth[Math.floor(hashed(n * k) * Cloth.length)];
    return new Figure(this.folk, build, [base.wears[0], base.wears[1], c(11), c(17), base.wears[4], c(23), c(19)], { size: 0.95 + 0.09 * hashed(n * 5) });
  }

  holds(f, act) {
    const t = Holds[act];
    f.things = t ? this.folk.things.indexOf(t) + 1 : 0;
  }

  stands([what, x, y, z, faces, high]) {
    const acts = Does[what];
    if (!acts) return;
    const child = what === 'learns' || what === 'plays', f = this.person(child ? Young : what === 'sits' && hashed(x) < 0.5 ? Old : Grown, 1), n = this.n;
    let act = acts[Math.floor(hashed(n * 31) * acts.length)];
    if (!this.folk.act[act]) act = 'standing easy';
    f.at = [x, y, z];
    f.yaw = faces;
    f.does(act, hashed(n) * 6, high);
    f.share = 1;
    this.holds(f, act);
    this.all.push({ f, what, n, home: [x, y, z], early: hashed(n * 37), day: true, act });
  }

  crowd() {
    const kinds = [], hubs = [[3.6, 3.2], [-5.6, -2.6], [1.2, -4.8], [5.9, -1.2], [-6.2, 2.8], [0.6, 6.2], [3.1, -0.9], [-4.2, 6.4], [6.4, 5], [-1.8, -7.4], [4.9, -5.6]];
    hubs.forEach(([x, z], h) => {
      const many = [4, 3, 5, 2, 3, 4, 3, 2, 3, 3, 2][h], turn = hashed(h * 7) * 6.28;
      for (let i = 0; i < many; i++) {
        const a = turn + (i / many) * 6.28 + 0.5 * hashed(h * 5 + i), r = many === 2 ? 0.55 : 0.62 + 0.12 * many;
        kinds.push({ off: [x + Math.cos(a) * r, z + Math.sin(a) * r], hub: [x, z], sits: h % 4 === 1, role: h === 0 && i < 2 ? 'old' : h === 4 && i < 2 ? 'old' : h === 8 && i === 0 ? 'old' : 'grown' });
      }
    });
    for (let i = 0; i < 9; i++) kinds.push({ off: [0, 0], role: 'child', runs: i });
    for (let i = 0; i < 4; i++) kinds.push({ off: [-2.4 + (i === 0 || i === 3 ? -1.55 : 1.55), 1 + (i < 2 ? -1.05 : 1.05)], role: 'sheet', corner: i });
    kinds.forEach((k, i) => {
      const f = this.person(k.role === 'old' ? Old : k.role === 'child' ? Young : Grown, 5, i === 0 ? 'keeper' : undefined), n = this.n;
      const a = i * 2.39996, home = [10.4 + Math.cos(a) * (11 + 7 * hashed(n)), 3, 23.4 + Math.sin(a) * (7.5 + 3 * hashed(n * 3))];
      home[0] = Math.max(-7.6, Math.min(28.6, home[0]));
      home[2] = Math.max(13.6, Math.min(34.6, home[2]));
      f.at = [...home];
      f.yaw = hashed(n * 5) * Turn;
      const h = k.hub ? hubs.findIndex((o) => o[0] === k.hub[0] && o[1] === k.hub[1]) : 0, p = { ...k, f, n, home, camp: [[-5, 31], [2, 32.6], [14, 33.4], [24, 32], [27, 25], [26.6, 17.4], [18, 14.6], [9.5, 15.2], [-0.5, 17.4], [-6.2, 22], [20.5, 23.6]][h], waits: k.hub ? 1.2 + 0.9 * hashed(h * 9) : 1.4, pace: 0.95 + 0.15 * hashed(n * 15), yaw: f.yaw };
      if (k.role === 'old') this.chairs.push({ name: 'chair', at: [...home], yaw: 0, of: p });
      this.light.push(p);
    });
    ['cress', 'bread', 'cloth', 'mushroom', 'clay', 'fish', 'crystal'].forEach((name, i) => {
      const a = (-78 + i * 26) * (Math.PI / 180), off = [Math.sin(a) * 10.4, Math.cos(a) * 10.4], f = this.person(Grown, 9, name === 'cress' ? 'cress' : undefined), home = [-6 + i * 5.2, 3, 33.2 - (i % 2) * 0.8];
      const p = { off, role: 'seller', f, n: this.n, home: [...home], waits: 2.6, pace: 0.55, yaw: Math.PI, face: a + Math.PI, own: { name, at: [...home], yaw: Math.PI } };
      f.at = [...home];
      this.light.push(p);
      this.sledges.push(p.own);
    });
  }

  ways() {
    const goes = [['the first street', 4], ['white lane', 3], ['the school lane', 3], ['the back lane', 2], ['the gate quay', 3], ['the quiet walk', 1], ['the year stair', 2], ['the long stair', 1], ['the lane nobody lights', 1], ['the crooked stair', 1], ["the smith's way", 1]];
    for (const [name, many] of goes) {
      const way = this.facts.ways.find((w) => w.name === name), long = [0];
      for (let k = 1; k < way.at.length; k++) long.push(long[k - 1] + Math.hypot(...way.at[k].map((v, i) => v - way.at[k - 1][i])));
      for (let i = 0; i < many; i++) {
        const f = this.person(i % 5 === 4 ? Young : Grown, 3), n = this.n;
        this.walkers.push({ f, n, way, long, whole: long[long.length - 1], from: hashed(n * 3), side: (i % 2 ? 1 : -1) * way.wide * 0.22, pace: 0.95 + 0.3 * hashed(n * 7), lamp: name !== 'the lane nobody lights' && hashed(n * 21) < 0.6, load: hashed(n * 41) < 0.3 });
      }
    }
  }

  rowed() {
    const loops = [[[-24, 4], [-40, -20], [-74, -30], [-88, -10], [-78, -4], [-50, 12], [-30, 14]], [[-16, -6], [-30, -40], [0, -62], [14, -44], [2, -24]], [[-96, 22], [-90, -28], [-60, -46], [-34, -30], [-50, 18], [-80, 24]]];
    loops.forEach((at, i) => {
      const f = this.person(Grown, 7);
      f.does('hands on the knees, on a seat', 0, 0.36);
      f.share = 1;
      const long = [0];
      for (let k = 1; k <= at.length; k++) long.push(long[k - 1] + Math.hypot(at[k % at.length][0] - at[k - 1][0], at[k % at.length][1] - at[k - 1][1]));
      this.boats.push({ f, at, long, whole: long[at.length], from: i * 0.3, own: { name: 'boat', at: [0, 0, 0], yaw: 0 } });
    });
  }

  along(at, long, s, closed) {
    let k = 0;
    while (k < long.length - 2 && long[k + 1] < s) k++;
    const t = (s - long[k]) / (long[k + 1] - long[k] || 1), n = at.length, p = (i) => (closed ? at[((i % n) + n) % n] : at[Math.max(0, Math.min(n - 1, i))]), [a, b, c, d] = [p(k - 1), p(k), p(k + 1), p(k + 2)];
    if (!closed) return { at: b.map((v, i) => v + (c[i] - v) * t), way: c.map((v, i) => v - b[i]) };
    const f = (i) => 0.5 * (2 * b[i] + (c[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i]) * t * t + (3 * b[i] - a[i] - 3 * c[i] + d[i]) * t ** 3), g = (i) => 0.5 * (c[i] - a[i] + 2 * (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i]) * t + 3 * (3 * b[i] - a[i] - 3 * c[i] + d[i]) * t * t);
    return { at: [f(0), f(1)], way: [g(0), g(1)] };
  }

  step(dt, { clock, minutes, hour, spot, eye, jump }) {
    const people = [], carried = [], hands = [], night = hour < 5.6 || hour > 22.2, near = minutes > -34 && minutes < (this.until ?? 27), lit = Math.abs(minutes) < 20;
    this.wakes = [];
    for (const p of this.all) {
      const f = p.f;
      if (night && p.early > 0.22 && p.what !== 'hammers') continue;
      if (p.what === 'learns' && lit && p.early < 0.6) continue;
      f.time += dt;
      people.push(f);
    }
    const s = [Math.max(-8.4, Math.min(27, spot[0])), spot[2]];
    if (minutes < -20) s[0] = -2.4;
    for (const p of this.light) {
      const { f } = p;
      if (this.stays?.(p, minutes)) continue;
      if (night && hashed(p.n * 43) > 0.2 && p.role !== 'seller') continue;
      f.time += dt;
      const wide = p.role === 'seller' ? 1 : 0.94;
      if (p.runs !== undefined && lit) {
        const a = clock * 0.55 * (p.runs % 2 ? 1 : -1) + p.runs * 0.7, r = 2.2 + (p.runs % 3) * 0.6;
        p.off = [Math.cos(a) * r - 0.4, Math.sin(a) * r * 0.8 + 0.6];
      } else if (p.runs !== undefined) p.off = [-6 + p.runs * 1.3, 7.4 + 0.6 * (p.runs % 2)];
      let want = near ? [s[0] + p.off[0] * wide, s[1] + p.off[1] * wide] : p.hub ? [p.camp[0] + p.off[0] - p.hub[0], p.camp[1] + p.off[1] - p.hub[1]] : [p.home[0], p.home[2]];
      const least = p.role === 'seller' ? [-8, 13] : [-9.3, 12.6];
      want = [Math.max(least[0], Math.min(29.3, want[0])), Math.max(least[1], Math.min(p.role === 'seller' ? 34 : 35, want[1]))];
      if (p.own && p.goal && near) want = [want[0], want[1]];
      const parts = this.parts?.(p, want);
      if (parts) want = parts.want;
      const off = Math.hypot(want[0] - f.at[0], want[1] - f.at[2]);
      if (jump) {
        [f.at[0], f.at[2]] = want;
        p.goal = null;
      } else if (!p.goal && off > (parts?.now ? 0.05 : p.runs !== undefined && lit ? 0.3 : near ? p.waits : 0.6)) p.goal = want;
      if (p.goal) {
        if (near) p.goal = want;
        const dx = p.goal[0] - f.at[0], dz = p.goal[1] - f.at[2], far = Math.hypot(dx, dz), go = Math.min(far, p.pace * (p.role === 'child' || parts?.now ? 2 : 1) * dt * (this.quick ?? 1));
        if (far > 0.05) {
          f.at[0] += (dx / far) * go;
          f.at[2] += (dz / far) * go;
          p.yaw = p.role === 'seller' ? p.yaw : Math.atan2(dx, dz);
          this.does(f, p.role === 'child' ? 'chasing' : p.role === 'seller' ? 'hauling' : 'walking');
        } else p.goal = null;
      }
      if (!p.goal) {
        const face = p.role === 'seller' ? p.face : p.hub && p.role !== 'old' ? Math.atan2(p.hub[0] - p.off[0], p.hub[1] - p.off[1]) + (hashed(p.n * 5) - 0.5) * 0.5 : near && p.role !== 'sheet' ? Math.PI + (hashed(p.n * 51) - 0.5) * (p.role === 'child' ? 5 : 1.5) : p.role === 'sheet' ? Math.atan2(-2.4 - p.off[0], 1 - p.off[1]) : Math.atan2(10 - f.at[0], 23 - f.at[2]) + (hashed(p.n) - 0.5) * 2;
        p.yaw = parts?.faces ?? face;
        this.does(f, this.rests(p, near, lit, clock));
      }
      f.at[1] = this.floor(f.at[0], f.at[2], 3.6) ?? 3;
      f.yaw += toward(f.yaw, p.yaw) * Math.min(1, dt * 5 + (jump ? 1 : 0));
      if (jump) {
        f.share = 1;
        f.yaw = p.yaw;
      } else f.share = Math.min(1, f.share + dt * 3);
      if (p.own) {
        const back = 1.05;
        p.own.at = [f.at[0] + Math.sin(p.face) * back, f.at[1], f.at[2] + Math.cos(p.face) * back];
        p.own.yaw = near ? p.face : Math.PI;
        if (!near) p.own.at = [f.at[0], f.at[1], f.at[2] - back];
        if (!near && !p.goal) p.yaw = Math.PI;
      }
      people.push(f);
    }
    const sheet = this.light.filter((p) => p.role === 'sheet');
    this.sheets = [];
    if (near && minutes < 21 && sheet.every((p) => !night)) {
      const at = sheet.map(({ f }) => [f.at[0], f.at[1] + 1.88 + 0.05 * Math.sin(clock * 0.9 + f.at[0]), f.at[2]]), mid = [0, 2].map((k) => at.reduce((n, p) => n + p[k], 0) / 4);
      sheet.forEach(({ f }, i) => {
        const to = [at[i][0] + (mid[0] - at[i][0]) * 0.24, at[i][1], at[i][2] + (mid[1] - at[i][2]) * 0.24], side = [Math.cos(f.yaw) * 0.16, -Math.sin(f.yaw) * 0.16];
        f.reaches = [[to[0] - side[0], to[1], to[2] - side[1]], [to[0] + side[0], to[1], to[2] + side[1]]];
        at[i] = to;
      });
      this.sheets.push({ corners: at, sags: 0.22 });
    } else sheet.forEach(({ f }) => (f.reaches = null));
    for (const c of this.chairs) {
      const p = c.of, sits = !p.goal;
      c.at = sits ? [...p.f.at] : [p.f.at[0] + Math.sin(p.f.yaw) * 0.42, p.f.at[1] + 0.62, p.f.at[2] + Math.cos(p.f.yaw) * 0.42];
      c.yaw = p.f.yaw;
      const s = Math.sin(c.yaw), k = Math.cos(c.yaw);
      p.f.reaches = sits ? null : [-1, 1].map((side) => [c.at[0] + k * side * 0.24 - s * 0.14, c.at[1] + 0.4, c.at[2] - s * side * 0.24 - k * 0.14]);
    }
    for (const w of this.walkers) {
      if (night && hashed(w.n * 47) > 0.3) continue;
      const { f } = w, both = w.whole * 2, hurries = this.hurries === w.way.name, d = hurries ? (w.from * w.whole + clock * 2.1) % w.whole : (w.from * both + clock * w.pace) % both, back = d > w.whole, { at, way } = this.along(w.way.at, w.long, back ? both - d : d), flat = Math.hypot(way[0], way[2]) || 1, sx = way[2] / flat, sz = -way[0] / flat;
      const own = hurries ? this.keeps - 0.5 * w.from : w.side, side = own + (this.strays?.(at, [sx, sz], own) ?? 0);
      f.at = [at[0] + sx * side, at[1], at[2] + sz * side];
      if (Math.hypot(f.at[0] - eye[0], f.at[2] - eye[2]) < 45) f.at[1] = this.floor(f.at[0], f.at[2], at[1] + 0.6) ?? at[1];
      f.yaw = Math.atan2(way[0], way[2]) + (back ? Math.PI : 0);
      f.does(w.load ? 'carrying a basket' : 'walking');
      this.holds(f, w.load ? 'carrying a basket' : 'walking');
      f.share = 1;
      f.time = (clock * (hurries ? 2.1 : w.pace)) / 1.25;
      if (w.lamp && !w.load) {
        const side = 0.2, l = [f.at[0] + Math.cos(f.yaw) * side + Math.sin(f.yaw) * 0.16, f.at[1] + 1.36 + 0.02 * Math.sin(clock * 6), f.at[2] - Math.sin(f.yaw) * side + Math.cos(f.yaw) * 0.16];
        carried.push([...l, 0.5]);
        hands.push([...l, 0.85]);
      }
      people.push(f);
    }
    for (const b of this.boats) {
      const d = (b.from * b.whole + clock * 0.75) % b.whole, { at, way } = this.along(b.at, b.long, d, true), yaw = Math.atan2(way[0], way[1]), stroke = Math.sin(clock * 1.7 + b.from * 9);
      b.own.at = [at[0], 0.02 * Math.sin(clock * 1.1 + b.from), at[1]];
      b.own.yaw = yaw;
      b.f.at = [at[0] + Math.sin(yaw) * -0.1, -0.06, at[1] + Math.cos(yaw) * -0.1];
      b.f.yaw = yaw;
      b.f.time += dt;
      const hand = (side) => [b.f.at[0] + Math.sin(yaw) * (0.42 + 0.16 * stroke) + Math.cos(yaw) * side * 0.24, 0.62 + 0.05 * Math.cos(clock * 1.7 + b.from * 9), b.f.at[2] + Math.cos(yaw) * (0.42 + 0.16 * stroke) - Math.sin(yaw) * side * 0.24];
      b.f.reaches = [hand(-1), hand(1)];
      b.f.floats = true;
      people.push(b.f);
      const l = [at[0] + Math.sin(yaw) * 2.71, 0.98, at[1] + Math.cos(yaw) * 2.71];
      carried.push([...l, 0.8]);
      hands.push([...l, 1.6]);
      this.wakes.push([at[0], at[1], yaw, 1]);
    }
    return { people, carried, hands, loose: [...(near || !night ? this.chairs.filter((c) => !this.stays?.(c.of, minutes)) : []), ...this.sledges, ...this.boats.map((b) => b.own)], sheets: this.sheets };
  }

  does(f, act) {
    if (f.act_ === act) return;
    f.act_ = act;
    this.holds(f, act);
    f.does(act, hashed(f.at[0]) * 3, 0.45);
  }

  rests(p, near, lit, clock) {
    const k = hashed(p.n * 61), t = Math.floor(clock / 9 + k * 9), h = hashed(p.n * 71 + t);
    if (p.role === 'old') return k < 0.5 ? 'hands on the knees, on a seat' : 'hands in the lap, on a seat';
    if (p.role === 'sheet') return near && !p.f.reaches ? 'listening, standing' : near ? 'standing easy' : 'talking, standing';
    if (p.role === 'seller') return h < 0.5 ? 'talking, standing' : 'hands on the hips, standing';
    if (p.role === 'child') return near && lit ? (h < 0.5 ? 'hopping' : 'cheering, standing') : 'hands in the lap, on the ground';
    if (p.sits) return h < 0.5 ? 'talking, on the ground' : h < 0.75 ? 'eating, on the ground' : 'hands in the lap, on the ground';
    if (p.hub) return h < 0.4 ? 'talking, standing' : h < 0.6 ? 'nodding, standing' : h < 0.72 ? 'a cup in the hand, standing' : h < 0.8 ? 'clapping, standing' : lit && h < 0.9 ? 'shading the eyes, standing' : 'listening, standing';
    if (lit) return h < 0.24 ? 'shading the eyes, standing' : h < 0.42 ? 'hands in the lap, on the ground' : h < 0.6 ? 'talking, standing' : h < 0.78 ? 'listening, standing' : 'standing easy';
    return h < 0.4 ? 'talking, standing' : h < 0.6 ? 'hands on the hips, standing' : 'listening, standing';
  }

  winks(clock, minutes) {
    const out = [];
    this.talkers.forEach((lamp, i) => {
      const pair = i >> 1, t = (clock + hashed(pair) * 40) / 5.5, turn = Math.floor(t), mine = turn % 2 === i % 2, talk = hashed(pair * 13 + Math.floor(turn / 6)) < 0.5, u = (t - turn) * 5.5;
      if (!mine || !talk || u > 3.6) return;
      const beat = Math.floor(u / 0.3), long = hashed(turn * 7 + beat + i * 3) < 0.45;
      if (long) out.push([lamp, 0.04]);
    });
    if (minutes > -21 && minutes < 25) {
      this.facts.lamps.forEach((l, i) => {
        if (l[8]) return;
        const own = hashed(i * 3), down = minutes > -20.5 + own * 3 && minutes < 20 + own * 5;
        if (down) out.push([i, 0.35]);
      });
    }
    return out;
  }
}
