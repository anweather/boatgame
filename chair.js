// The chair on the page: the game's own rule (HollowChair.cs, turned into rules-chair.js) given a body, faces and hands. The old one by the quay, the chair in two hands, one's own arms, the crowd that makes way for it and for nothing else, the last seat at the wall, a friend who takes the other side, and the one thing that is said.
import { Figure, RunStride, Stride } from './people.js';
import { line, niche } from './laid.js';
import { rounder } from './rounder.js';
import { Company } from './company.js';
import { ChairForTwo$, HollowChair$ as Rule } from './rules-chair.js';

const Old = { Sits: 0, Rises: 1, Stands: 2, Goes: 3, Lowers: 4, Shows: 5 }, Hand = { Nothing: 0, Arm: 1, Chair: 2, Down: 3, Seat: 4 }, Mood = { Dark: 0, Coming: 1, Basks: 2, Gone: 3, Laughs: 4, Still: 5, Rests: 6 };
const Quay = [-31.3, 27.7, -1.36], Begins = [[-36.6, 1.6, 29.8], [0.95, -0.1, -0.29]], Beam = 22.1, Lift = 0.5, Round = 0.44, Said = 'Go on. I have had eleven thousand.';
const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u)), turn = (a, b) => ((((b - a + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI, nearer = (a, b, by) => a + (b - a) * Math.min(1, by);

function lightens(folk) {
  const b = folk.builds.find((k) => /elder/.test(k.name));
  for (const l of b?.levels ?? []) {
    const back = (v) => {
      const [r, , blue, part] = b.painted[l.square[v]] ?? [];
      return part === 0 && l.first[v] === 12 && !l.thing[v] && r > 100 && r < 160 && blue < 102 && l.at[2][v] / folk.grain < -0.14;
    };
    for (let t = 0; t < l.tri.length; t += 3) if ([0, 1, 2].some((k) => back(l.tri[t + k]))) l.tri[t + 1] = l.tri[t + 2] = l.tri[t];
  }
  if (!b) return;
  const hood = new Set(), l = b.levels[0];
  for (let v = 0; v < l.n; v++) if (l.first[v] === 12 && !l.thing[v] && l.at[1][v] / folk.grain > 1.36 && b.painted[l.square[v]][3] === 0 && Math.min(...b.painted[l.square[v]].slice(0, 3)) > 150) hood.add(l.square[v]);
  const even = [0, 1, 2].map((k) => [...hood].reduce((n, i) => n + b.painted[i][k], 0) / hood.size);
  for (const i of hood) b.painted[i] = [...b.painted[i].slice(0, 3).map((c, k) => Math.round(even[k] + (c - even[k]) * 0.22)), 0];
  rounder(l);
}

export class Chair {
  constructor({ hall, crowd, life, body, state, facts }) {
    Object.assign(this, { hall, crowd, life, body, state, facts, floor: life.floor, clock: 0, talk: -1, hands: 0, went: 0, gaits: new Map(), ring: document.getElementById('ring'), word: document.getElementById('word') });
    lightens(life.folk);
    const looks = facts.looks.map((l) => l.name), studs = Array.from({ length: 21 }, (_, i) => ({ x: Rule.NoonX - 16.5 + i * 1.65, great: i % 5 === 0 }));
    this.still = [];
    line(looks, (x, z) => this.floor(x, z, 4) ?? 1.6, -18, 24.9, Beam, studs).forEach((l, i) => {
      hall.add(`line ${i}`, ...l.shape);
      this.still.push({ name: `line ${i}`, at: l.at, yaw: 0 });
    });
    hall.add('niche', ...niche(looks, Rule.WallHigh));
    const s = Math.sin(Rule.SeatFaces), c = Math.cos(Rule.SeatFaces);
    this.wall = [Rule.SeatX - s * Rule.WallBehind, 3, Rule.SeatZ - c * Rule.WallBehind];
    this.still.push({ name: 'niche', at: this.wall, yaw: Rule.SeatFaces });
    this.posts = [...[-0.95, -0.5, 0, 0.5, 0.95].map((u) => [u, 0.3 * u * u - 0.42, 0.4]), ...[1.35, 1.8, 2.3, 2.8].flatMap((u) => [-u, u].map((v) => [v, 0.16 * (u - 1.06) ** 2 - 0.33, 0.44]))].map(([u, on, r]) => [this.wall[0] + c * u + s * on, this.wall[2] - s * u + c * on, r]);
    hall.closes = (minutes) => {
      const v = Rule.Slit(minutes);
      hall.slit = [v.x, v.y, v.z, v.w];
      hall.open = Rule.Open(minutes);
      hall.skyShare = minutes < -17 ? 0.3 : 1;
      hall.share = minutes < 0 ? hall.open : 0.05 * hall.open + 0.95 * hall.open * (1 - Rule.Closed(minutes)) ** 1.4;
    };
    Object.assign(life, { hurries: 'the first street', keeps: -1.1, until: 23, stays: (p, minutes) => p.role === 'old' && minutes < -19.6 });
    life.strays = (at, side, own) => this.strays(at, side, own);
    this.company = new Company(this, () => this.tells?.());
    life.parts = (p, want) => this.parts(p, want);
    this.again();
    [this.old, this.me, this.child, this.mate].forEach((f) => crowd.rowOf(f));
  }

  figure(which, size = 1) {
    const { folk } = this.life, l = folk.looks.filter((k) => k.own && which(k))[0] ?? folk.looks[0];
    return new Figure(folk, l.build, l.wears, { size });
  }

  again() {
    const { life, state } = this, named = (l) => life.folk.builds[l.build].name;
    this.rule = Rule.make(...Quay);
    this.old ??= this.figure((l) => l.old, 0.97);
    const plain = life.folk.looks.find((l) => !l.own && l.build === 0);
    this.me ??= new Figure(life.folk, 0, plain.wears);
    this.child ??= this.figure((l) => l.child);
    this.mate ??= this.figure((l) => /crystal|smith/.test(named(l)));
    Object.assign(this.old, { share: 1, fine: true });
    Object.assign(this.child, { at: [-17.2, 1.7, 24.2], yaw: 1.85, share: 1 });
    this.child.does('pointing the way, standing');
    Object.assign(state, { at: 0, share: 1, sees: 3 });
    Object.assign(this, { talk: -1, two: null, told: false, drawn: null });
    this.body.home = null;
    if (this.company.clock > 1) this.company.takes();
    if (this.friend) this.friend.at = [Begins[0][0] + 0.6, 1.6, Begins[0][2] + 1.4];
    return Begins;
  }

  hour(seconds) {
    return 12 + Rule.Minutes(seconds) / 60;
  }

  befriends() {
    const { body, state } = this;
    if (this.friend) return void ((this.friend = null), (this.two = null));
    this.friend = this.mate;
    this.friend.at = [body.at[0] + Math.cos(state.yaw) * 1.1, body.at[1], body.at[2] - Math.sin(state.yaw) * 1.1];
    this.friend.share = 1;
  }

  would() {
    const { mine, beside } = this.company;
    if (!mine && (this.rule.carried || this.rule.seated || this.two) && !beside) return Hand.Nothing;
    if (this.two) return Hand.Down;
    return this.rule.Would(this.body.at[0], this.body.at[2], this.state.yaw);
  }

  hand() {
    const { rule, body, state } = this, hand = this.would();
    this.hands = 0.4;
    if (hand === Hand.Nothing) return false;
    if (!this.company.mine) this.company.takes();
    if (this.two) return this.letDown(), true;
    const live = this.company.near(rule.x, rule.z);
    if (hand === Hand.Arm && rule.old === Old.Sits && !rule.over && (live || (this.friend && Math.hypot(this.friend.at[0] - rule.x, this.friend.at[2] - rule.z) < 3.2))) {
      this.two = { rule: ChairForTwo$.fresh(), yaw: state.yaw, late: 0, peer: live?.peer };
      return true;
    }
    if (hand === Hand.Down && !this.clear()) return false;
    rule.Takes(body.at[0], body.at[2], state.yaw);
    if (hand === Hand.Seat) this.sat = this.clock;
    if (hand === Hand.Down) this.knocks();
    return true;
  }

  clear() {
    const { body, state } = this, x = body.at[0] + Math.sin(state.yaw) * Rule.SetsAhead, z = body.at[2] + Math.cos(state.yaw) * Rule.SetsAhead, y = this.floor(x, z, body.at[1] + 0.6);
    return y !== null && Math.abs(y - body.at[1]) < 0.4 && y > 0.4 && body.held(x, y, z).deep < 0.06;
  }

  letDown() {
    this.two = null;
    this.rule.LetDown();
    this.knocks();
  }

  knocks() {
    this.state.ears?.once('tuff', Math.floor(this.clock), [this.rule.x, this.body.at[1], this.rule.z], 1.1, 0.62);
  }

  walks(dt, wish, other) {
    this.moves = !!(wish[0] || wish[1]);
    const { rule, body, state, company } = this;
    company.wish = wish;
    if (company.beside) {
      const s = Math.sin(this.two.yaw), c = Math.cos(this.two.yaw), x = rule.x + s * 0.72, z = rule.z + c * 0.72;
      body.at = [x, this.floor(x, z, body.at[1] + 0.9) ?? body.at[1], z];
      return true;
    }
    if (!company.mine) return false;
    if (rule.seated) {
      if ((wish[0] || wish[1]) && this.clock - this.sat > 1.2) {
        rule.StandsUp();
        body.set(rule.x + Math.sin(rule.yaw) * 0.75, 3.2, rule.z + Math.cos(rule.yaw) * 0.75);
      } else {
        body.at = [rule.x, 3, rule.z];
        const u = 1 - (this.clock - this.sat) / 1.5;
        if (u > 0) {
          state.yaw += turn(state.yaw, rule.yaw) * Math.min(1, dt * 4);
          state.pitch = nearer(state.pitch, 0.02, dt * 4);
        }
        return true;
      }
    }
    if (this.two) return this.carries(dt, wish, other), true;
    const pace = rule.carried ? Rule.CarryPace : 0, was = [...body.at];
    if (!pace) return false;
    body.step(dt, wish[0] * pace * dt, wish[1] * pace * dt, false);
    this.went += Math.hypot(body.at[0] - was[0], body.at[2] - was[2]);
    this.keepsOff(true);
    return true;
  }

  carries(dt, wish, other) {
    const { two, rule, body, state } = this, theirs = this.company.theirs() ?? other ?? this.follows(dt, wish);
    if (two.peer) two.rule.AllowsForTheLine(dt);
    const falls = two.rule.Step(dt, wish[0], wish[1], theirs[0], theirs[1]);
    body.step(dt, two.rule.goX * dt, two.rule.goZ * dt, false);
    two.yaw += Math.max(-dt, Math.min(dt, turn(two.yaw, state.yaw)));
    const sway = two.rule.sway * Math.sin(this.clock * 6.5) * 0.16, s = Math.sin(two.yaw), c = Math.cos(two.yaw), by = 1 - Math.exp(-dt * 6);
    rule.Borne(nearer(rule.x, body.at[0] + s * 0.86 + c * sway * 0.4, by * 3), nearer(rule.z, body.at[2] + c * 0.86 - s * sway * 0.4, by * 3), rule.yaw + turn(rule.yaw, two.yaw + Math.PI + sway) * by);
    if (falls) this.letDown(), (this.jolted = this.clock);
  }

  follows(dt, wish) {
    const { two } = this, goes = Math.hypot(...wish) > 0.1;
    two.late = goes ? two.late + dt || dt : 0;
    if (!goes || two.late < 0.06) return [0, 0];
    two.rule.theirs += (two.rule.mine - two.rule.theirs) * dt * 0.9;
    return wish;
  }

  keepsOff(chairs) {
    const { rule, body, life } = this, [x, , z] = body.at, firm = [...this.posts];
    if (!rule.carried && !this.two && !rule.seated) firm.push([rule.x, rule.z, Round]);
    if (!this.two && !(chairs && rule.holds)) firm.push([rule.oldX, rule.oldZ, chairs ? 0.3 : rule.old === Old.Sits ? 0.78 : Round]);
    if (!chairs) for (const p of [...life.light, ...life.all]) if (Math.abs(p.f.at[1] - body.at[1]) < 1) firm.push([p.f.at[0], p.f.at[2], p.role === 'child' ? 0.32 : 0.46]);
    for (const [px, pz, r] of firm) {
      const dx = body.at[0] - px, dz = body.at[2] - pz, d = Math.hypot(dx, dz);
      if (d < r && d > 1e-4) body.move((dx / d) * (r - d), (dz / d) * (r - d));
    }
  }

  parts(p, want) {
    const { rule, state, body } = this, { at } = p.f, minutes = Rule.Minutes(state.at), who = this.company.holder, out = { want, now: false };
    if (minutes > Rule.ClosesFrom - 1.5 && minutes < 24) {
      const s = Math.sin(Rule.SeatFaces), c = Math.cos(Rule.SeatFaces);
      let dx = want[0] - this.wall[0], dz = want[1] - this.wall[2], on = dx * s + dz * c, aside = dx * c - dz * s;
      if (on < 3.4) on = 3.4 + Math.abs(on - 3.4) * 0.45;
      if (on < 5 && Math.abs(aside) < 0.8) aside = aside < 0 ? -1.1 : 1.1;
      out.want = [this.wall[0] + s * on + c * aside, this.wall[2] + c * on - s * aside];
      out.faces = Math.atan2(this.wall[0] - at[0], this.wall[2] - at[2]);
    }
    if (p.role === 'seller') {
      out.want = [want[0], Math.max(28.6, out.want[1])];
      return out;
    }
    if (p.role === 'sheet') {
      const own = [(p.off[0] + 2.4) * 0.94, (p.off[1] - 1) * 0.94];
      let mid = [out.want[0] - own[0], out.want[1] - own[1]];
      for (const [x, z, r] of [[rule.x, rule.z, 2.9], [body.at[0], body.at[2], 3.3]]) {
        const dx = mid[0] - x, dz = mid[1] - z, d = Math.hypot(dx, dz) || 1;
        if (d < r) mid = [x + (dx / d) * r, z + (dz / d) * r];
      }
      return { want: [mid[0] + own[0], mid[1] + own[1]], now: false };
    }
    const both = rule.carried || this.two, way = both ? [Math.sin(who.yaw), Math.cos(who.yaw)] : null;
    let by = both ? Rule.Aside(at[0], at[2], who.at[0], who.at[2], way[0], way[1], 3.4, this.two ? 1.9 : 1.25) : null;
    if (!by || (!by.x && !by.y)) {
      by = null;
      for (const [x, z, r] of [[rule.x + Math.sin(rule.yaw) * 0.5, rule.z + Math.cos(rule.yaw) * 0.5, 1.5], [rule.oldX, rule.oldZ, 0.85], [body.at[0], body.at[2], rule.seated ? 1.5 : 1.3], [this.wall[0], this.wall[2], 1.5], ...[-2, 2].map((u) => [this.wall[0] + Math.cos(Rule.SeatFaces) * u, this.wall[2] - Math.sin(Rule.SeatFaces) * u, 1.1]), [(body.at[0] + rule.oldX) / 2, (body.at[2] + rule.oldZ) / 2, Math.hypot(body.at[0] - rule.oldX, body.at[2] - rule.oldZ) < 3.4 ? 0.95 : 0]]) {
        const d = Math.hypot(at[0] - x, at[2] - z), w = Math.hypot(out.want[0] - x, out.want[1] - z);
        if (d < r) by = { x: ((at[0] - x) / (d || 1)) * (r + 0.1 - d), y: ((at[2] - z) / (d || 1)) * (r + 0.1 - d) };
        else if (w < r) out.want = [x + ((out.want[0] - x) / (w || 1)) * (r + 0.15), z + ((out.want[1] - z) / (w || 1)) * (r + 0.15)];
      }
    }
    if (!by && p.hub) for (const o of this.life.light) {
      if (o === p || !o.hub) continue;
      const dx = at[0] - o.f.at[0], dz = at[2] - o.f.at[2], d = Math.hypot(dx, dz);
      if (d < 0.52) by = { x: ((dx || (p.n % 2) - 0.5) / (d || 1)) * 0.3, y: ((dz || 0.3) / (d || 1)) * 0.3 };
    }
    if (by) Object.assign(out, { want: [at[0] + by.x, at[2] + by.y], now: true, faces: Math.atan2(body.at[0] - at[0], body.at[2] - at[2]) });
    return out;
  }

  strays(at, side, own) {
    const { rule, body } = this;
    let by = 0;
    for (const [x, z] of [[body.at[0], body.at[2]], [rule.x, rule.z], [rule.oldX, rule.oldZ]]) {
      const dx = x - at[0], dz = z - at[2], off = dx * side[0] + dz * side[1] - own, on = Math.abs(dx * side[1] - dz * side[0]), near = soft((2.6 - on) / 1.8) * (1.05 - Math.abs(off));
      if (near > 0) by = Math.abs(by) > near ? by : off > 0 ? -near : near;
    }
    return by;
  }

  gait(f, dt, stands = 'standing easy') {
    const g = this.gaits.get(f) ?? { was: [...f.at], pace: 0 }, far = Math.hypot(f.at[0] - g.was[0], f.at[2] - g.was[2]);
    g.pace = nearer(g.pace, far / Math.max(dt, 1e-3), dt * 9);
    g.was = [...f.at];
    this.gaits.set(f, g);
    const { act } = f.folk, moves = g.pace > 0.14, runs = g.pace > 2.6;
    f.does(moves ? (runs ? 'chasing' : 'walking') : stands, f.time);
    f.time += moves ? (far / (runs ? RunStride : Stride)) * act[runs ? 'chasing' : 'walking'].seconds : dt;
    f.share = Math.min(1, f.share + dt * 4);
  }

  step(dt, minutes, eye) {
    const { rule, body, state, life } = this;
    this.clock += dt;
    this.hands = Math.max(0, this.hands - dt);
    if (state.walking && !state.boat) {
      if (!this.company.mine ? !this.company.beside : !rule.carried && !this.two && !rule.seated) this.keepsOff(!this.moves);
      if (this.company.mine) rule.Step(dt, body.at[0], body.at[2], state.yaw, minutes);
    }
    const others = this.company.step(dt, { seated: rule.seated && this.company.mine }), people = [this.poses(dt, minutes, eye), ...others], up = rule.carried ? Lift : this.two ? 0.16 + 0.03 * Math.sin(this.clock * 11) * (0.3 + this.two.rule.sway) : 0, high = this.floor(rule.x, rule.z, body.at[1] + 1) ?? body.at[1];
    this.lifted = nearer(this.lifted ?? 0, up, dt * 9);
    const by = rule.carried || this.two || !this.drawn ? 1 : Math.min(1, dt * 3.5);
    this.drawn = this.drawn ? [nearer(this.drawn[0], rule.x, by), nearer(this.drawn[1], rule.z, by), this.drawn[2] + turn(this.drawn[2], rule.yaw) * by] : [rule.x, rule.z, rule.yaw];
    this.chairAt = { name: 'chair', at: [this.drawn[0], (rule.carried || this.two ? this.company.holder.at[1] : high) + this.lifted, this.drawn[1]], yaw: this.drawn[2] };
    if (this.two) this.old.at[1] = this.chairAt.at[1];
    if (state.walking && !state.boat && !state.ladder && !body.swims) people.push(this.own(dt));
    if (this.friend) people.push(this.friends(dt));
    this.company.dressed((end) => (this.two ? this.holds(end) : end > 0 && rule.carried ? this.grips(this.company.holder.yaw) : null));
    if (minutes < -14) {
      this.child.time += dt;
      people.push(this.child);
    }
    this.says(minutes, dt);
    this.hushes(minutes);
    const shut = Rule.Closed(minutes) * Rule.Open(minutes), s = Math.sin(Rule.SeatFaces), c = Math.cos(Rule.SeatFaces);
    this.glow = shut > 0.01 ? [this.wall[0] + s * 0.7, this.wall[1] + Math.max(0.6, Math.min(4.6, Rule.Climbed(minutes) * 0.5 + 2.4)), this.wall[2] + c * 0.7, 9 * shut * Math.min(1, (Rule.WallHigh + 0.4 - Rule.Climbed(minutes)) / 3)] : null;
    const h = this.old.head, y = this.old.yaw, lamps = h && Rule.Open(minutes) < 0.5 ? [[h[0] - Math.cos(y) * 0.24, h[1] - 0.2, h[2] + Math.sin(y) * 0.24, 0.5]] : [];
    return { people, lamps, loose: [this.chairAt, ...this.still] };
  }

  poses(dt, minutes, eye) {
    const { rule, old: f, state } = this, body = this.company.holder, seatedNow = rule.old === Old.Sits, floor = this.floor(rule.oldX, rule.oldZ, body.at[1] + 1.2) ?? f.at[1], s = Math.sin(rule.oldYaw), c = Math.cos(rule.oldYaw), hand = (side, on, y, out = 0) => [f.at[0] + s * on + c * side, f.at[1] + y + out, f.at[2] + c * on - s * side];
    f.at = [rule.oldX, floor, rule.oldZ];
    f.yaw = rule.oldYaw;
    const you = [body.at[0] - f.at[0], body.at[2] - f.at[2]], far = Math.hypot(...you), toYou = turn(f.yaw, Math.atan2(you[0], you[1])), side = toYou < 0 ? 0 : 1;
    let head = [0, 0], reach = null, palms = 0, mouth = 0, lean = 0.25, shut = false;
    if (rule.old === Old.Rises || rule.old === Old.Lowers) {
      const u = soft(rule.since / (rule.old === Old.Rises ? Rule.RiseTakes : Rule.LowerTakes)), stands = rule.old === Old.Rises;
      f.does(stands ? 'standing easy' : 'hands in the lap, on a seat', 0, 0.45);
      f.time += dt;
      f.share = u;
      lean = 0.25 + 2.3 * Math.sin(Math.PI * Math.min(1, u * 1.1));
      head = [Math.max(-0.8, Math.min(0.8, toYou)), 0];
      if (stands && far < 2) reach = this.arm(side, 0.94);
    } else if (seatedNow) {
      f.time += dt;
      f.share = Math.min(1, f.share + dt * 1.5);
      const { mood } = rule, warm = soft(rule.warm), sun = Math.max(-0.75, Math.min(0.75, turn(f.yaw, Rule.SunYaw(minutes)))), asks = (mood === Mood.Gone || mood === Mood.Dark) && far < 9 && !rule.seated;
      f.does(mood === Mood.Still ? 'chin in hand, on a seat' : 'hands in the lap, on a seat', 0, 0.45);
      lean = 0.25 - 1.15 * warm;
      if (warm > 0.02) {
        const at = (k) => hand(k * 0.19, 0.4 + 0.03 * warm, 0.6 + 0.03 * warm);
        reach = [at(-1), at(1)];
        this.palming = warm;
        head = [sun * warm, 0.42 * warm];
        palms = 2.5 * warm;
        shut = warm > 0.45;
        mouth = 0.14 * warm * (0.5 + 0.5 * Math.sin(this.clock * 0.8));
      } else if (mood === Mood.Laughs) {
        const shakes = Math.sin(this.clock * 15) * soft(rule.dark) * (1 - soft((rule.dark - Rule.Laughing + 1.4) / 1.4));
        lean = 0.9 + 0.5 * shakes;
        head = [Math.max(-0.9, Math.min(0.9, toYou)), 0.05 + 0.06 * shakes];
        mouth = 0.5 + 0.3 * shakes;
        shut = true;
        reach = [null, hand(0.07, 0.27, 1.0 + 0.012 * shakes)];
      } else if (asks) {
        head = [Math.max(-1.1, Math.min(1.1, toYou)), 0.2];
        const u = soft((9 - far) / 1.2) * (mood === Mood.Gone ? soft((rule.dark - Rule.Notices) / 0.8) : 1), a = f.yaw + Math.max(-1.2, Math.min(1.2, toYou)), to = [f.at[0] + Math.sin(a) * 0.62, f.at[1] + 1.02 + 0.03 * Math.sin(this.clock * 2.4) + (far > 3 ? 0.3 + 0.1 * Math.sin(this.clock * 5) : 0), f.at[2] + Math.cos(a) * 0.62], lap = hand(side ? 0.12 : -0.12, 0.3, 0.62), mine = to.map((v, i) => lap[i] + (v - lap[i]) * u);
        reach = side ? [null, mine] : [mine, null];
        palms = 1.6 * u;
        if (mood === Mood.Gone) {
          const to_ = rule.Wants(minutes) ? [this.wall[0], this.wall[2]] : [this.hall.at[0], this.hall.at[2]], e = turn(f.yaw, Math.atan2(to_[0] - f.at[0], to_[1] - f.at[2])), looks = Math.sin(this.clock * 1.1) > 0.35;
          if (looks) head = [Math.max(-1.1, Math.min(1.1, e)), 0.1];
        }
      } else if (mood === Mood.Still) head = [toYou < 0 ? 0.9 : -0.9, -0.25];
      else if (mood === Mood.Rests) {
        const thanks = soft((rule.since - 0.6) / 0.9) * soft((3.4 - far) / 0.6);
        head = [Math.max(-1, Math.min(1, toYou)), 0.12 - 0.3 * thanks * Math.max(0, Math.sin(rule.since * 1.3))];
        reach = thanks > 0 ? [null, hand(0.03, 0.3 - 0.13 * thanks, 0.6 + 0.36 * thanks)] : null;
      } else if (mood === Mood.Coming) head = [Math.max(-0.9, Math.min(0.9, turn(f.yaw, Math.atan2(this.hall.at[0] - f.at[0], this.hall.at[2] - f.at[2])))), 0.12];
      if (this.two) {
        reach = [hand(-0.24, 0.16, 0.5), hand(0.24, 0.16, 0.5)];
        mouth = this.two.rule.sway * 0.8;
        head = [Math.max(-0.8, Math.min(0.8, toYou)), 0];
      }
    } else {
      this.gait(f, dt);
      lean = 0.55;
      if (rule.old === Old.Stands) {
        const still = (this.gaits.get(f)?.pace ?? 1) < 0.12;
        this.stood = still ? (this.stood ?? 0) + dt : 0;
        const goal = Math.max(-1.3, Math.min(1.3, turn(f.yaw, Math.atan2(Math.max(-8, this.hall.at[0]) - f.at[0], this.hall.at[2] - f.at[2])))), shows = rule.holds && minutes < 14 && this.stood > 0.3 && this.stood < 7;
        if (rule.holds) reach = [this.arm(0, 1.04)?.[0] ?? null, shows ? [f.at[0] + Math.sin(f.yaw + goal) * 0.62, f.at[1] + 1.22, f.at[2] + Math.cos(f.yaw + goal) * 0.62] : null];
        else if (far < 9) {
          const a = f.yaw + Math.max(-0.8, Math.min(0.8, toYou));
          reach = [null, [f.at[0] + Math.sin(a) * 0.5, f.at[1] + 1.1, f.at[2] + Math.cos(a) * 0.5]];
        }
        head = [Math.max(-0.8, Math.min(0.8, rule.holds ? (shows && Math.sin(this.clock * 1.6) < 0.4 ? goal : toYou * 0.5) : toYou)), 0.1];
      } else if (rule.old === Old.Shows) {
        const chair = rule.seated ? 0 : Math.sin(this.clock * 1.9) > 0, a = rule.seated ? null : chair ? [rule.x, 3.55, rule.z] : [body.at[0], body.at[1] + 1.25, body.at[2]], d = a && Math.hypot(a[0] - f.at[0], a[1] - f.at[1] - 1.25, a[2] - f.at[2]);
        this.points = this.points ?? [f.at[0], f.at[1] + 0.9, f.at[2]];
        const to = a ? [0, 1, 2].map((k) => [f.at[0], f.at[1] + 1.25, f.at[2]][k] + ((a[k] - [f.at[0], f.at[1] + 1.25, f.at[2]][k]) / d) * 0.62) : hand(-0.2, 0.12, 0.86);
        this.points = this.points.map((v, k) => nearer(v, to[k], dt * 6));
        const which = turn(f.yaw, Math.atan2(rule.x - f.at[0], rule.z - f.at[2])) < 0 ? 0 : 1;
        reach = which ? [null, this.points] : [this.points, null];
        if (rule.seated && Rule.Open(minutes) <= 0) reach = which ? [null, [body.at[0], 3 + 1.0, body.at[2]]] : [[body.at[0], 3 + 1.0, body.at[2]], null];
        head = [Math.max(-1, Math.min(1, toYou)), 0.05];
      }
    }
    f.headYaw = nearer(f.headYaw, head[0], dt * 3.2);
    f.headPitch = nearer(f.headPitch, head[1], dt * 2.6);
    f.lean = nearer(f.lean, -lean, dt * 5);
    f.mouth = nearer(f.mouth ?? 0, mouth, dt * 8);
    Object.assign(f, { shut, palms, reaches: reach });
    return f;
  }

  arm(side, high) {
    const { rule } = this, body = this.company.holder, s = Math.sin(body.yaw), c = Math.cos(body.yaw), a = rule.carried ? [0.3, 0.05] : [0.3, 0.2], to = [body.at[0] + c * a[0] + s * a[1], body.at[1] + high, body.at[2] - s * a[0] + c * a[1]];
    return side ? [null, to] : [to, null];
  }

  own(dt) {
    const { me: f, body, state, company } = this, rule = company.mine ? this.rule : { yaw: this.rule.yaw }, s = Math.sin(state.yaw), c = Math.cos(state.yaw), back = rule.seated ? 0.02 : 0.1;
    f.at = [body.at[0] - s * back, body.at[1], body.at[2] - c * back];
    f.yaw = rule.seated ? rule.yaw + Math.max(-0.5, Math.min(0.5, turn(rule.yaw, state.yaw))) : state.yaw;
    f.reaches = null;
    f.mine = !state.held;
    if (rule.seated) {
      f.does('hands on the knees, on a seat', 0, 0.45);
      f.time += dt;
      f.share = Math.min(1, f.share + dt * 2);
    } else this.gait(f, dt);
    if (rule.carried) f.reaches = this.grips(state.yaw);
    else if (this.two && (company.mine || company.beside)) f.reaches = this.holds(company.mine ? 1 : -1);
    else if (rule.old === Old.Rises || (rule.old === Old.Stands && rule.holds)) f.reaches = [null, [f.at[0] + c * 0.27 + s * 0.3, f.at[1] + 1.02, f.at[2] - s * 0.27 + c * 0.3]];
    else if (this.hands > 0) f.reaches = [null, [f.at[0] + c * 0.2 + s * 0.5, f.at[1] + 1.05, f.at[2] - s * 0.2 + c * 0.5]];
    return f;
  }

  grips(yaw) {
    const { rule, chairAt } = this, s = Math.sin(yaw), c = Math.cos(yaw);
    return [-1, 1].map((k) => [rule.x + c * k * 0.25 - s * 0.12, chairAt.at[1] + 0.4, rule.z - s * k * 0.25 - c * 0.12]);
  }

  holds(end) {
    const { chairAt: { at }, two } = this, s = Math.sin(two.yaw), c = Math.cos(two.yaw), on = end * -0.2;
    return [-1, 1].map((k) => [at[0] + c * k * end * 0.25 + s * on, at[1] + (end > 0 ? 0.38 : 0.72), at[2] - s * k * end * 0.25 + c * on]);
  }

  friends(dt) {
    const { friend: f, two, rule, body, state } = this;
    if (two) {
      const s = Math.sin(two.yaw), c = Math.cos(two.yaw), x = rule.x + s * 0.66, z = rule.z + c * 0.66;
      f.at = [x, this.floor(x, z, body.at[1] + 0.9) ?? body.at[1], z];
      f.yaw = two.yaw + Math.PI;
      f.reaches = this.holds(-1);
      f.headYaw = nearer(f.headYaw, 0, dt * 3);
    } else {
      const old = rule.old === Old.Sits && !rule.seated && Math.hypot(body.at[0] - rule.x, body.at[2] - rule.z) < 2.6, gone = Math.hypot(rule.x - body.at[0], rule.z - body.at[2]) || 1;
      const to = old ? [rule.x + ((rule.x - body.at[0]) / gone) * 0.75, rule.z + ((rule.z - body.at[2]) / gone) * 0.75] : [body.at[0] - Math.cos(state.yaw) * 1.1 - Math.sin(state.yaw) * 0.5, body.at[2] + Math.sin(state.yaw) * 1.1 - Math.cos(state.yaw) * 0.5], dx = to[0] - f.at[0], dz = to[1] - f.at[2], far = Math.hypot(dx, dz), go = far > (old ? 0.1 : 0.5) ? Math.min(far, 2.1 * dt * Math.min(1, far)) : 0;
      if (go) {
        f.at = [f.at[0] + (dx / far) * go, f.at[1], f.at[2] + (dz / far) * go];
        f.yaw += turn(f.yaw, Math.atan2(dx, dz)) * Math.min(1, dt * 6);
      } else if (old) f.yaw += turn(f.yaw, Math.atan2(rule.x - f.at[0], rule.z - f.at[2])) * Math.min(1, dt * 5);
      f.at[1] = this.floor(f.at[0], f.at[2], body.at[1] + 0.9) ?? body.at[1];
      f.reaches = null;
      f.headYaw = nearer(f.headYaw, 0, dt * 3);
    }
    this.gait(f, dt);
    return f;
  }

  hushes(minutes) {
    const { ears } = this.state, still = Math.max(soft((minutes + 21) / 0.8) * (1 - soft((minutes + 18.6) / 1.2)), soft((minutes - 17.6) / 1.2) * (1 - soft((minutes - 20.6) / 1.5)));
    ears?.all.gain.setTargetAtTime(0.9 * (1 - 0.78 * still), ears.context.currentTime, 0.25);
  }

  says(minutes, dt) {
    const { rule, body, old } = this, near = Math.hypot(body.at[0] - old.at[0], body.at[2] - old.at[2]) < 6;
    if (rule.old === Old.Shows && near && !this.told) Object.assign(this, { told: true, talk: 0 });
    if (this.talk >= 0) this.talk += dt;
    if (this.talk > 0.6 && this.talk < 5.5) old.mouth = 0.35 + 0.35 * Math.sin(this.clock * 11) * Math.sin(this.clock * 5.3);
    if (this.talk > 7.5) this.talk = -1;
  }

  shows(view, wide, high) {
    const hand = this.would(), { ring, word } = this;
    ring.className = hand === Hand.Nothing ? '' : hand === Hand.Down ? 'holds' : 'takes';
    if (this.talk < 0.4 || !this.old.head) return void (word.style.opacity = 0);
    const [x, y, z] = [this.old.head[0], this.old.head[1] + 0.34, this.old.head[2]], m = view.seen, w = m[3] * x + m[7] * y + m[11] * z + m[15], px = (m[0] * x + m[4] * y + m[8] * z + m[12]) / w, py = (m[1] * x + m[5] * y + m[9] * z + m[13]) / w;
    word.textContent = Said;
    const seen = w > 0 && Math.abs(px) < 1.2;
    word.style.opacity = Math.min(1, (this.talk - 0.4) * 2, (7.5 - this.talk) * 1.5);
    word.style.left = `${Math.max(18, Math.min(82, seen ? 50 + px * 50 : 50))}%`;
    word.style.top = `${Math.max(12, Math.min(80, seen ? 50 - py * 50 : 76))}%`;
  }

  eye() {
    return this.rule.seated && this.company.mine ? 1.2 : null;
  }
}
