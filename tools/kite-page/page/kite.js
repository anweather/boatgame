// Tomorrow's kite on the page (brief 381): the kite maker's rock in the city above the clouds, two kites on the beam there, one in the wind there is and one in the wind of a day later (airs.js, the game's own weather); a basket of wet washing, four bars at the rock's four edges, and time that runs while one sits. What a kite does in a wind and what becomes of a sheet is the game's rule (TomorrowsKite, kite-rules.js); here it is drawn, handed about and shared with friends. A child hangs a sheet by the kite of today.
import { Airs } from './airs.js';
import { Corners, Sheet } from './sheet.js';
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { TomorrowsKite$ } from './kite-rules.js';

const Day = 1200, Up = 17.05, High = 19, Long = 2.5, Slot = 0.62;
const Bars = [
  { name: 'west', at: [95.9, High, 61.3], along: [0, 0, 1], out: [-1, 0], stand: [96.75, 61.3] },
  { name: 'east', at: [104.15, High, 64.8], along: [0, 0, 1], out: [1, 0], stand: [103.3, 64.8] },
  { name: 'south', at: [98.4, High, 57.55], along: [1, 0, 0], out: [0, -1], stand: [98.4, 58.4] },
  { name: 'north', at: [101.6, High, 67.15], along: [1, 0, 0], out: [0, 1], stand: [101.6, 66.3] },
];
const Basket = [100.1, Up, 65.2], Beam = [[95.6, 22.62, 65], [98, 22.82, 58.4]];
const White = [0.68, 0.66, 0.6], Tawny = [0.42, 0.3, 0.17], Wood = [0.2, 0.165, 0.12], Withy = [0.3, 0.21, 0.1];
const Reach = 2.5, Lids = [19.1, 6.3], StormClear = 1.9, Hurries = 2, Sleeps = 16, Tears = 7, Gone = 9;
const Mirrit = 8, Pip = 9;
const First = fetch('airs.json').then((r) => r.json());
const Says = {
  greets: "Never mind the blue one. She's always early.", dries: 'Takes a day to dry, up here. Sit.', knew: 'How did you know?', hangs: 'Blown out over the edge, it dries. Blown in over the rock, it goes.', dry: 'Dry. And still here.', wet: 'Still wet, that.', sits: "Sit down. She'll be early sitting, too.", took: 'My best one!', again: 'It blew the other way yesterday!', lost: "That's gone to see the islands.", offers: 'Here. You have her.', gives: 'Take her along. Somebody down there has washing.',
  waves: { [Mirrit]: ['Both off the same bolt, both on the same beam.', 'My mother could not watch her. It made her seasick.'], [Pip]: ['I hang mine where the wind is.', 'There is always another sheet.'] },
};
const Linen = {
  vert: `uniform mat4 seen;
uniform vec3 base, sideways, upward, along;
layout(location=0) in vec3 place;
layout(location=1) in vec3 way;
layout(location=2) in vec2 part;
out vec3 at, facing;
out vec2 on;
void main() {
  at = base + sideways * place.x + upward * place.y + along * place.z;
  facing = sideways * way.x + upward * way.y + along * way.z;
  on = part;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
uniform vec3 tint;
uniform float wet;
in vec3 at, facing;
in vec2 on;
out vec4 colour;
void main() {
  vec3 n = normalize(facing + vec3(0.0, 1e-7, 0.0));
  if (dot(n, eye - at) < 0.0) n = -n;
  float sunny = clamp(dot(n, sunWay), 0.0, 1.0), through = clamp(-dot(n, sunWay), 0.0, 1.0), hem = max(smoothstep(0.965, 0.98, max(on.x, 1.0 - on.x)), smoothstep(0.96, 0.975, on.y)), lit_ = sunned(at, n);
  vec3 own = tint * (0.95 + 0.1 * noise(on * 60.0)) * (1.0 - 0.14 * hem) * (1.0 - 0.48 * wet);
  vec3 c = own * (skyLight(n) + sunLight * lit_ * (sunny + (0.5 - 0.35 * wet) * through)) + lampsAt(at, n).rgb * lamps * own;
  colour = vec4(toned(hazed(c, at)).rgb, 1.0);
}`,
};
const mix = (a, b, u) => a + (b - a) * u, soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u)), beam = (u) => Beam[0].map((v, c) => mix(v, Beam[1][c], u)), dot = (a, b) => a[0] * b[0] + a[1] * b[1];

function boxed(out, a, b, wide) {
  const way = b.map((v, i) => v - a[i]), l = Math.hypot(...way), f = way.map((v) => v / l), up = Math.abs(f[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], s0 = [f[1] * up[2] - f[2] * up[1], f[2] * up[0] - f[0] * up[2], f[0] * up[1] - f[1] * up[0]], sl = Math.hypot(...s0), s = s0.map((v) => (v / sl) * wide), t = [s0[1] * f[2] - s0[2] * f[1], s0[2] * f[0] - s0[0] * f[2], s0[0] * f[1] - s0[1] * f[0]].map((v) => (v / sl) * wide);
  const P = (e, i, j) => e.map((v, c) => v + s[c] * i + t[c] * j), quad = (p, q, r, o) => [p, q, r, p, r, o].forEach((v) => out.push(...v, 0));
  for (const [i, j, k, m] of [[-1, -1, 1, -1], [1, -1, 1, 1], [1, 1, -1, 1], [-1, 1, -1, -1]]) quad(P(a, i, j), P(b, i, j), P(b, k, m), P(a, k, m));
  for (const e of [a, b]) quad(P(e, -1, -1), P(e, 1, -1), P(e, 1, 1), P(e, -1, 1));
}

function woven(out, at, low, wide, high) {
  for (let k = 0; k < 12; k++) {
    const [a, b] = [k, k + 1].map((n) => [Math.cos((n * Math.PI) / 6), Math.sin((n * Math.PI) / 6)]), p = (c, r, y) => [at[0] + c[0] * r, at[1] + y, at[2] + c[1] * r, 0];
    out.push(...p(a, low, 0), ...p(b, low, 0), ...p(b, wide, high), ...p(a, low, 0), ...p(b, wide, high), ...p(a, wide, high));
    out.push(...p(a, wide, high), ...p(b, wide, high), ...p(b, wide - 0.05, high - 0.02), ...p(a, wide, high), ...p(b, wide - 0.05, high - 0.02), ...p(a, wide - 0.05, high - 0.02));
  }
}

const pinsOf = (bar, slot) => (u) => [0, 1, 2].map((c) => bar.at[c] + bar.along[c] * ((slot ? Slot : -Slot) + (u - 0.5) * 1.08));

export class Kites {
  static place(town) {
    Object.assign(town.facts, { eye: [99.2, Up, 67.2], look: [97.5, 0, 61], tilt: 0.24, birds: [] });
    Object.assign(town.facts.peak, { again: [99.4, Up, 66.4], faces: [97.5, 0, 61] });
    town.facts.peak.nets = town.facts.peak.nets.filter((n) => Math.hypot(n.a[0] - Beam[0][0], n.a[2] - Beam[0][2]) > 1);
    for (const k of town.facts.peak.kites) k.blue = false;
    const lies = town.facts.parts.findIndex((p) => Math.hypot(p[1] - 97.4, p[3] - 62.6) < 0.3 && Math.abs(p[2] - 17) < 0.4);
    for (const c of [...town.cells, ...(town.wide ?? [])]) c.parts = c.parts.filter((i) => i !== lies);
  }

  static async begun(page, drawn, town) {
    return new Kites(page, drawn, town, new Airs(await First, () => new Worker(new URL('./airs-worker.js', import.meta.url), { type: 'module' })));
  }

  constructor(page, drawn, town, airs) {
    Object.assign(this, { page, drawn, town, airs, world: airs.begins, more: 0, mine: [], theirs: new Map(), dropped: [], carries: null, free: 0, given: 0, took: 0, said: new Set(), folk: null, clock: 0, lids: 0, sunAt: null, still: false, stays: 0 });
    this.now = airs.at(this.world);
    this.next = airs.at(this.world + Day);
    this.today = { from: beam(0.55), length: 2.7, size: 1.3, blue: false, now: null, air: () => this.now };
    this.blue = { from: beam(0.97), length: 2.7, size: 1.3, blue: true, now: null, air: () => this.next };
    const { peak } = drawn;
    peak.more = [this.today, this.blue];
    peak.blown = (k, i, clock) => this.blown(k, i, clock);
    this.child = this.hung(0, 0, this.world - 1.02 * Day, 'child');
    this.wood = this.laidOnce(peak.gl);
    this.ring = document.getElementById('ring');
    this.also = [this];
    this.lit();
  }

  hung(bar, slot, at, whose) {
    return { bar, slot, at, whose, sheet: new Sheet(pinsOf(Bars[bar], slot), whose === 'child' ? Tawny : White), into: 0, gone: 0, lostAt: null };
  }

  laidOnce(gl) {
    const wood = [], withy = [], linen = [];
    for (const b of Bars) {
      const end = (s) => b.at.map((v, c) => v + b.along[c] * s * (Long / 2));
      boxed(wood, end(-1.04), end(1.04), 0.04);
      for (const s of [-1, 1]) {
        const e = end(s);
        boxed(wood, [e[0], 15.9, e[2]], [e[0], High + 0.12, e[2]], 0.055);
        boxed(wood, [e[0], High - 0.42, e[2]], [e[0] - b.out[0] * 0.5, Up - 0.2, e[2] - b.out[1] * 0.5], 0.035);
      }
    }
    woven(withy, Basket, 0.3, 0.43, 0.46);
    for (let k = 0; k < 9; k++) {
      const turn = k * 2.4, long = 0.3 - 0.018 * k, at = [Basket[0] + 0.05 * Math.sin(k * 5.1), Up + 0.36 + 0.021 * k, Basket[2] + 0.05 * Math.cos(k * 3.7)];
      for (let n = -3; n < 4; n++) boxed(linen, [at[0] + Math.cos(turn) * long + Math.sin(turn) * n * 0.05, at[1] - 0.004 * n * n, at[2] - Math.sin(turn) * long + Math.cos(turn) * n * 0.05], [at[0] - Math.cos(turn) * long + Math.sin(turn) * n * 0.05, at[1] - 0.004 * n * n - 0.012, at[2] + Math.sin(turn) * long + Math.cos(turn) * n * 0.05], 0.027);
    }
    const made = (list, sizes = [4]) => {
      const each = sizes.reduce((a, b) => a + b), vao = gl.createVertexArray(), buffer = gl.createBuffer();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
      gl.bufferData(gl.ARRAY_BUFFER, list, gl.DYNAMIC_DRAW);
      sizes.reduce((from, size, i) => {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, gl.FLOAT, false, each * 4, from * 4);
        return from + size;
      }, 0);
      gl.bindVertexArray(null);
      return { vao, buffer, n: list.length / each };
    };
    this.cloth = made(new Float32Array(Corners * 8), [3, 3, 2]);
    this.linen = linked(gl, program(gl, Linen));
    return [[made(new Float32Array(wood)), Wood], [made(new Float32Array(withy)), Withy], [made(new Float32Array(linen)), White]];
  }

  blown(k, i, clock) {
    const air = k.air?.() ?? this.now, rise = (TomorrowsKite$.Rise(air.speed) * Math.PI) / 180, c = Math.cos(rise), pulls = Math.min(1, air.speed / 14), a = Math.sin(clock * 0.83 + i * 2.1), b = Math.sin(clock * 1.37 + i * 1.3), much = 0.02 + 0.09 * pulls * (0.6 + air.gusts), to = [air.toward[0] * c + much * a, Math.sin(rise) + 0.7 * much * b, air.toward[1] * c - much * a * b];
    const dt = Math.min(0.1, Math.max(0, clock - (k.was ?? clock))), u = k.now ? 1 - Math.exp(-dt * (0.9 + 1.6 * pulls)) : 1, way = to.map((v, c) => mix(k.now?.[c] ?? v, v, u)), l = Math.hypot(...way);
    k.was = clock;
    k.now = l > 0.08 ? way.map((v) => v / l) : [way[0], way[1] + 0.2, way[2]];
    return k.now;
  }

  lit() {
    const { sun, hour } = this.now, high = (Math.asin(Math.max(-1, Math.min(1, sun[1]))) * 180) / Math.PI, from = ((Math.atan2(sun[0], sun[2]) * 180) / Math.PI + 360) % 360, { hours } = this.town.facts, { state } = this.page;
    for (const h of [hours.noon, hours.low, hours.dusk]) h.sunFrom = from;
    state.t = state.want = high > 44 ? 0 : high > 15 ? ((44 - high) / 29) * 0.5 : high > 5 ? 0.5 + ((15 - high) / 10) * 0.5 : high > -16 ? 1 + (5 - high) / 21 : 2;
    this.still = !!this.sunAt && Math.hypot(sun[0] - this.sunAt[0], sun[1] - this.sunAt[1], sun[2] - this.sunAt[2]) < 0.006;
    if (!this.still) this.sunAt = sun;
    const { heaven } = this.drawn;
    if (!heaven) return;
    heaven.told = hour;
    const { file, light } = heaven.clouds;
    if (file) this.stormy(file.still, light.place);
  }

  stormy(still, place) {
    const at = new Array(16).fill(0), life = new Array(16).fill(0), all = this.now.storms.filter((s) => s.whole > 0.02).slice(0, 4);
    all.forEach((s, k) => {
      const far = Math.hypot(...s.at) || 1, out = Math.max(1, (s.wide * StormClear) / far);
      [place[0] + s.at[0] * out, place[1] + s.at[1] * out, s.wide, s.whole].forEach((v, c) => (at[k * 4 + c] = v));
      s.life.forEach((v, c) => (life[k * 4 + c] = v));
    });
    Object.assign(still, { _StormAfar: at, _StormAfarLife: life, _StormAfarWay: [...still._StormAfarWay.slice(0, 3), all.length] });
  }

  step(dt, now) {
    this.clock = now / 1000;
    const { hour } = this.now, asleep = hour > Lids[0] || hour < Lids[1], runs = this.more > dt * 2;
    this.lids += Math.sign((asleep && runs ? 1 : 0) - this.lids) * Math.min(Math.abs((asleep && runs ? 1 : 0) - this.lids), dt / 0.9);
    let goes = dt + this.more * (this.lids > 0.98 ? Sleeps : Hurries);
    this.more = 0;
    if (!this.airs.reaches(this.world + Day + goes)) goes = 0;
    this.world = Math.max(this.world + goes, this.furthest());
    this.now = this.airs.at(this.world);
    this.next = this.airs.at(this.world + Day);
    globalThis.windHere = this.now;
    this.drawn.smokeWay = [this.now.toward[0] * Math.min(1.6, this.now.speed / 7), this.now.toward[1] * Math.min(1.6, this.now.speed / 7)];
    this.lit();
    if (!this.page.state.falls) document.getElementById('dark').style.opacity = (soft(this.lids) * 0.72).toFixed(3);
    this.stands();
    this.meets();
    this.friends();
    this.sheets(dt);
    this.childs(dt);
    this.maker(dt);
    this.aims();
  }

  stands() {
    const body = this.page.body(), [x, y, z] = body.at, firm = (a, b) => b > 68 || y > Up + 0.7 || body.floor(a, b, Up + 0.5) > Up - 0.5;
    if (y < Up - 3 || z > 68) return void (this.stood = null);
    if (!this.stood || firm(x, z)) return void (this.stood = [x, y, z]);
    const [a, up, b] = this.stood, [p, q] = firm(x, b) ? [x, b] : firm(a, z) ? [a, z] : [a, b];
    body.at = [p, up, q];
    body.up = 0;
    this.page.state.falls = null;
    this.stood = [p, up, q];
  }

  furthest() {
    let most = 0;
    for (const f of this.page.together.friends.values()) {
      const w = f.last?.kite?.[0];
      if (typeof w === 'number' && w > this.world + 2 && w < this.airs.begins + 20 * Day && this.airs.reaches(w + Day)) most = Math.max(most, w);
    }
    return most;
  }

  says() {
    return [Math.round(this.world * 10) / 10, this.mine.filter((s) => s.gone < Gone).map((s) => [s.bar, s.slot, Math.round(s.at)])];
  }

  friends() {
    const all = this.page.together.friends;
    for (const [key, s] of this.theirs) if (!all.has(s.peer) || !s.seen) this.theirs.delete(key);
    for (const s of this.theirs.values()) s.seen = false;
    for (const [peer, f] of all) {
      const said = f.last?.kite?.[1];
      if (!Array.isArray(said)) continue;
      for (const one of said.slice(0, 4)) {
        if (!Array.isArray(one) || !Bars[one[0]] || ![0, 1].includes(one[1]) || !Number.isFinite(one[2])) continue;
        const key = `${peer} ${one}`;
        if (!this.theirs.has(key)) this.theirs.set(key, Object.assign(this.hung(...one, 'friend'), { peer }));
        this.theirs.get(key).seen = true;
      }
    }
  }

  get all() {
    return [...this.mine, ...this.theirs.values(), ...(this.child ? [this.child] : [])];
  }

  sheets(dt) {
    const wind = [this.now.toward[0] * this.now.speed, 0, this.now.toward[1] * this.now.speed], air = { toward: { x: this.now.toward[0], y: this.now.toward[1] }, speed: this.now.speed }, floor = (x, z) => (x > 95.9 && x < 104.2 && z > 57.6 && z < 67.4 ? Up + 0.02 : -1e3);
    for (const s of this.all) {
      const out = { x: Bars[s.bar].out[0], y: Bars[s.bar].out[1] }, days = (this.world - s.at) / Day, dry = TomorrowsKite$.Dry(days);
      if (s.lostAt === null && dry > 0.95 && TomorrowsKite$.Lost(air, out)) s.into += dt * (this.lids > 0.02 ? 0 : 1);
      else if (s.lostAt === null) s.into = Math.max(0, s.into - dt);
      if (s.into > Tears * 0.4 && s.lostAt === null) s.sheet.lets(((s.into / Tears - 0.4) / 0.6) * 1.01);
      if (s.into >= Tears && s.lostAt === null) {
        s.lostAt = this.world;
        this.loses(s);
      }
      if (s.lostAt !== null) s.gone += dt;
      s.dry = dry;
      s.streams = s.lostAt === null && dry > 0.95 && TomorrowsKite$.Free(air, out);
      if (s.streams && !s.praised && s.whose === 'mine') {
        s.praised = true;
        this.free++;
        this.praise = this.free;
      }
      s.sheet.step(dt, wind, dry, this.now.gusts, s.gone > 0 && s.gone < 1.5 ? floor : s.lostAt === null ? floor : () => -1e3, this.clock);
    }
    this.mine = this.mine.filter((s) => s.gone < Gone);
    if (this.child?.gone >= Gone) this.child = null;
    this.carries?.sheet.step(dt, [0, 0, 0], 0.05, 0, () => -1e3, this.clock);
  }

  loses(s) {
    if (s.whose === 'mine' && !s.praised) this.say(Mirrit, Says.lost, 'lost');
    if (s.whose === 'child') this.say(Pip, this.took++ ? Says.again : Says.took, `took ${this.took}`);
  }

  eyes() {
    const { state, body } = this.page, at = body();
    return { eye: [at.at[0], state.high + (state.low ?? 1.6), at.at[2]], way: [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)] };
  }

  slotAt(bar, p) {
    const b = Bars[bar], off = (p[0] - b.at[0]) * b.along[0] + (p[2] - b.at[2]) * b.along[2], want = off > 0 ? 1 : 0, taken = (n) => this.all.some((s) => s.bar === bar && s.slot === n && s.lostAt === null);
    return !taken(want) ? want : !taken(1 - want) ? 1 - want : null;
  }

  aims() {
    const { eye, way } = this.eyes(), near = (p, most = Reach, wide = 0.42) => {
      const d = p.map((v, i) => v - eye[i]), l = Math.hypot(...d);
      return l < most && Math.acos(Math.max(-1, Math.min(1, dot([d[0], d[1]], [way[0], way[1]]) / l + (d[2] * way[2]) / l))) < wide ? l : null;
    };
    this.would = null;
    if (this.given === 1 && [near(this.blue.from, 3, 0.5), near([this.blue.from[0], Up + 1.5, this.blue.from[2]], 3, 0.6)].some((l) => l !== null)) this.would = { does: 'takes the string' };
    else if (this.carries) {
      if (near([Basket[0], Up + 0.4, Basket[2]], 2.2) !== null) this.would = { does: 'puts back' };
      Bars.forEach((b, i) => {
        for (const s of [-0.62, 0.62]) {
          const p = b.at.map((v, c) => v + b.along[c] * s), l = near(p, Reach, 0.42 + 0.3 / Math.max(0.45, Math.hypot(...p.map((v, c) => v - eye[c]))));
          if (l === null || (this.would?.far ?? 9) <= l) continue;
          const slot = this.slotAt(i, p);
          if (slot !== null) this.would = { does: 'hangs', bar: i, slot, far: l };
        }
      });
    } else {
      if (near([Basket[0], Up + 0.4, Basket[2]], 2.4, 0.5) !== null) this.would = { does: 'takes' };
      for (const s of this.mine) if (s.lostAt === null && near(s.sheet.middle, 2.4) !== null) this.would = { does: 'takes in', sheet: s };
    }
    if (this.page.state.sat || !this.page.state.walking) this.would = null;
    this.ring.classList.toggle('on', !!this.would);
  }

  hand() {
    const w = this.would;
    if (!w) return false;
    if (w.does === 'takes') {
      this.carried();
      this.say(Mirrit, Says.dries, 'dries', true);
    } else if (w.does === 'takes in') {
      this.mine = this.mine.filter((s) => s !== w.sheet);
      this.carried(w.sheet.dry);
      this.say(Mirrit, w.sheet.dry > 0.95 ? Says.dry : Says.wet, 'taken in');
    } else if (w.does === 'puts back') this.carries = null;
    else if (w.does === 'hangs') {
      this.carries = null;
      this.mine.push(this.hung(w.bar, w.slot, this.world, 'mine'));
      this.hangsAt ??= this.clock + 2.5;
    } else if (w.does === 'takes the string') {
      this.given = 2;
      Object.assign(this.blue, { length: 4.4 });
      this.say(Mirrit, Says.gives, 'gives');
    }
    this.would = null;
    return true;
  }

  carried(dry = 0) {
    const sheet = new Sheet((u) => [(u - 0.5) * 0.46 + 0.1, -0.23 + 0.02 * Math.sin(u * Math.PI), 0.6 + 0.07 * Math.sin(u * Math.PI)], White, 0.42);
    this.carries = {
      sheet,
      dry,
      sides: () => {
        const { eye, way } = this.eyes(), l = Math.hypot(way[0], way[2]) || 1, f = [way[0] / l, 0, way[2] / l];
        return { base: eye, sideways: [f[2], 0, -f[0]], upward: [0, 1, 0], along: f };
      },
    };
  }

  meets() {
    const { life } = globalThis.walk;
    if (!life || this.folk === life) return;
    this.folk = life;
    const [m, p] = [Mirrit, Pip].map((n) => life.by.noon.find((v) => v.n === n));
    Object.assign(m, { stands: [98.9, Up, 61.2], turn: 0.1, circle: -801, round: [m], place: 0 });
    m.p = { ...m.p, r: undefined, a: ['shading the eyes, standing', 'standing easy', 'hands on the hips, standing'] };
    Object.assign(p, { stands: [103, Up, 66], turn: Math.PI * 1.25, circle: -802, round: [p], place: 0, at: () => p.stands });
    p.p = { ...p.p, a: ['standing easy', 'shading the eyes, standing', 'pointing the way, standing'] };
    life.by.dusk = [...life.by.dusk.filter((v) => v.n !== Mirrit && v.n !== Pip), m, p];
    life.settled = undefined;
    Object.assign(this, { maker_: m, pip: p, does: null });
  }

  talk() {
    const t = globalThis.townTalk?.now;
    if (!t || t.life !== this.folk) return null;
    if (!t.kites) {
      t.kites = true;
      t.met = true;
      const line = (text) => (t.data.lines.includes(text) ? t.data.lines.indexOf(text) : t.data.lines.push(text) - 1);
      for (const n of [Mirrit, Pip]) {
        const own = t.data.noon.find((o) => o[0] === n), mine = [n, own[1], -1, -1, Says.waves[n].map(line)];
        for (const h of ['noon', 'dusk']) t.data[h] = [...t.data[h].filter((o) => o[0] !== n), mine];
      }
      for (const s of Object.values(Says)) if (typeof s === 'string') line(s);
      t.size.lines = t.data.lines.length;
    }
    return t;
  }

  say(n, text, once, only = false) {
    const t = this.talk(), v = n === Mirrit ? this.maker_ : this.pip;
    if (!t || !v || (only && this.said.has(once)) || (v === this.pip && this.pip.way)) return false;
    this.said.add(once);
    t.lets(true);
    const { state, body } = this.page;
    t.stops(v, () => [body().at[0], state.high + 1.55, body().at[2]]);
    t.mine = { v, count: 1 };
    t.speaks(t.mine, t.data.lines.indexOf(text));
    return true;
  }

  maker(dt) {
    if (!this.maker_) return;
    const me = this.page.body().at, far = Math.hypot(me[0] - 98.9, me[2] - 61.2);
    this.stays += dt;
    if (!this.said.has('greets') && far < 7 && this.stays > 3) this.say(Mirrit, Says.greets, 'greets');
    if (this.stays > 50 && this.world - this.airs.begins < 90 && !this.carries && !this.said.has('dries') && !this.said.has('sits') && far < 8) this.say(Mirrit, Says.sits, 'sits');
    if (this.hangsAt && this.clock > this.hangsAt && !this.said.has('hangs')) this.say(Mirrit, Says.hangs, 'hangs');
    if (this.given === 0 && this.free >= 2 && !this.praise && this.lids < 0.1) {
      this.given = 1;
      this.say(Mirrit, Says.offers, 'offers');
    }
    const at = this.maker_.last ?? this.maker_.stands;
    if (this.given === 1) {
      this.maker_.p.a = ['beckoning, standing'];
      this.blue.from = this.blue.from.map((v, c) => mix(v, [at[0] + 0.1, 18.25, at[2] + 0.3][c], 0.04));
    }
    if (this.given !== 2) return;
    this.maker_.p.a = ['shading the eyes, standing', 'standing easy'];
    const { eye, way } = this.eyes(), l = Math.hypot(way[0], way[2]) || 1;
    this.blue.from = [eye[0] + (way[0] / l) * 0.45 + (way[2] / l) * 0.24, eye[1] - 0.4, eye[2] + (way[2] / l) * 0.45 - (way[0] / l) * 0.24];
  }

  walks(points, then) {
    globalThis.townTalk?.now?.mine?.v === this.pip && globalThis.townTalk.now.lets(true);
    const from = this.pip.stands, way = [from, ...points.map(([x, z]) => [x, Up, z])];
    this.does = { way, k: 1, then };
    Object.assign(this.pip, { way, act: 'walking', pace: 1.5, beat: -1 });
  }

  childs(dt) {
    const p = this.pip, d = this.does;
    if (!p) return;
    if (this.praise && !p.way) {
      if (this.praise > 1 || this.say(Pip, Says.knew, 'knew')) this.praise = 0;
    }
    if (d?.way) {
      let left = dt * 1.5;
      while (left > 0 && d.k < d.way.length) {
        const to = d.way[d.k], v = [to[0] - p.stands[0], to[2] - p.stands[2]], l = Math.hypot(...v);
        if (l <= left) {
          p.stands = [...to];
          d.k++;
          left -= l;
        } else {
          p.stands = [p.stands[0] + (v[0] / l) * left, Up, p.stands[2] + (v[1] / l) * left];
          left = 0;
        }
      }
      if (d.k < d.way.length) return;
      Object.assign(p, { way: undefined, act: undefined, beat: -1 });
      this.does = null;
      d.then?.();
      return;
    }
    if (this.waits > 0) return void (this.waits -= dt);
    const { hour } = this.now, light = hour > 7 && hour < 18.6, s = this.child;
    if (s?.lostAt !== null && s && !s.mourned) {
      s.mourned = true;
      p.p.a = ['telling them no, standing', 'shading the eyes, standing'];
      p.beat = -1;
      this.waits = 2.5;
      return;
    }
    if (!light || p.talk || this.lids > 0) return;
    if (s && s.lostAt === null && !(s.streams && this.world - s.at > 1.08 * Day)) return;
    if (!TomorrowsKite$.Flies(this.now.speed)) return;
    const best = Bars.map((b, i) => [dot(b.out, this.now.toward), i]).sort((a, b) => b[0] - a[0]).find(([, i]) => this.slotAt(i, Bars[i].at) !== null)?.[1];
    if (best === undefined) return;
    this.child = null;
    p.p.a = ['standing easy', 'shading the eyes, standing', 'pointing the way, standing'];
    const b = Bars[best], round = best === 0 || best === 2 ? [[98, 64.4], [97.4, 62.6]] : [], back = best === 0 || best === 2 ? [[97.4, 62.6], [98, 64.4]] : [];
    this.walks([[Basket[0] - 0.7, Basket[2] + 0.5]], () => this.walks([...round, b.stand], () => {
      const slot = this.slotAt(best, b.at);
      if (slot !== null) this.child = this.hung(best, slot, this.world, 'child');
      p.turn = Math.atan2(b.out[0], b.out[1]);
      this.waits = 2;
      this.does = null;
      setTimeout(() => !this.does && this.walks([...back, [103, 66]], () => (p.turn = Math.PI * 1.25)), 2200);
    }));
  }

  draw(all, counted, drawn) {
    const { gl, kites } = drawn.peak, whole = { ...all, base: [0, 0, 0], sideways: [1, 0, 0], upward: [0, 1, 0], along: [0, 0, 1], size: 1, trail: 1 };
    const whole_ = { base: [0, 0, 0], sideways: [1, 0, 0], upward: [0, 1, 0], along: [0, 0, 1] };
    const culls = gl.isEnabled(gl.CULL_FACE);
    gl.disable(gl.CULL_FACE);
    gl.useProgram(kites.p);
    told(gl, kites, whole);
    for (const [part, tint] of this.wood) {
      told(gl, kites, { tint });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.n);
      counted.triangles += part.n / 3;
      counted.draws++;
    }
    gl.useProgram(this.linen.p);
    told(gl, this.linen, whole);
    gl.bindVertexArray(this.cloth.vao);
    for (const s of [...this.all, ...(this.carries ? [this.carries] : [])]) {
      told(gl, this.linen, { tint: s.sheet.tint, wet: 1 - (s.dry ?? 0), ...(s.sides?.() ?? whole_) });
      gl.bindBuffer(gl.ARRAY_BUFFER, this.cloth.buffer);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, s.sheet.laid());
      gl.drawArrays(gl.TRIANGLES, 0, this.cloth.n);
      counted.triangles += this.cloth.n / 3;
      counted.draws++;
    }
    gl.bindVertexArray(null);
    if (culls) gl.enable(gl.CULL_FACE);
  }
}
