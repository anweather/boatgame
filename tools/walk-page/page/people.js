// The people of the towns: ten builds of the game's own crowd and what they can be seen doing (made by Folk/, sent once for every town), each town's own outfits (sent with the town, moving as the build nearest to them does), a body laid from what it does now, what it did before and where it looks, and all of them drawn a build at a draw. The laying (Folk, Figure) needs no browser; the drawing (Crowd) does.
import { linked, program, told, within } from './gl.js';
import * as shaders from './shaders.js';
import { Inside } from './manners.js';
import { atOnce } from './town.js';

const Unpacked = 4095, Hidden = 255, Most = 320, Hard = 128, Burning = 9, Hair = 2, Pressed = 254;
export const Neck = 21, Head = 22, Hips = 1, Waist = 10, SeatHigh = 0.42, Stride = 1.01, RunStride = 1.85;
const LeansBy = 0.13;
const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u));

async function breathing(steps) {
  for (;;) {
    const { done, value } = steps.next();
    if (done) return value;
    await new Promise((r) => setTimeout(r, 0));
  }
}

export class Folk {
  constructor(said, bytes, opens = true) {
    Object.assign(this, said);
    this.bytes = bytes;
    this.act = Object.fromEntries(said.acts.map((a, i) => [a.name, Object.assign(a, { i })]));
    this.wide = this.bones * 3 + 4;
    if (opens) atOnce(this.opening());
  }

  *opening() {
    for (const b of this.builds) {
      this.open(b);
      yield;
    }
    if (this.plain) for (const { levels } of this.builds) while (levels.length < 3) levels.push(levels.at(-1));
  }

  static async opened(texts) {
    const folk = new Folk(...(await Folk.unpacked(texts)), false);
    await breathing(folk.opening());
    return folk;
  }

  static async unpacked(texts) {
    const bytes = texts.map((t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)));
    const all = new Uint8Array(await new Response(new Blob(bytes).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
    return Folk.read(all);
  }

  static sent(count, own = '') {
    return Promise.all(Array.from({ length: count }, async (_, i) => {
      const r = await fetch(`people/${own}${i}.json`);
      if (!r.ok) throw new Error(`the people did not come: ${r.status}`);
      return r.json();
    }));
  }

  static async plainOne() {
    const r = await fetch('people/plain.json');
    if (!r.ok) throw new Error(`the plain figure did not come: ${r.status}`);
    return Folk.opened([await r.json()]);
  }

  static async fetched(count) {
    return Folk.opened(await Folk.sent(count));
  }

  async joined(city, count) {
    return breathing(this.withs(...(await Folk.unpacked(await Folk.sent(count, `${city}/`)))));
  }

  with(...asked) {
    return atOnce(this.withs(...asked));
  }

  *withs(said, bytes) {
    const own = Object.assign(Object.create(Folk.prototype), this, { bytes }), first = this.builds.length;
    for (const b of said.builds) {
      own.open(b);
      yield;
    }
    own.builds = [...this.builds, ...said.builds];
    own.looks = said.looks.map((l) => ({ ...l, build: l.build + first, own: true }));
    return own;
  }

  static read(all) {
    const size = new DataView(all.buffer, all.byteOffset).getUint32(0, true);
    return [JSON.parse(new TextDecoder().decode(all.subarray(4, 4 + size))), all.subarray(4 + size)];
  }

  open(b) {
    let o = b.from;
    const shorts = (n) => {
      const out = new Int16Array(n);
      for (let i = 0; i < n; i++) out[i] = this.bytes[o + i] | (this.bytes[o + n + i] << 8);
      o += n * 2;
      return out;
    };
    const small = (n, kind) => {
      const out = new kind(this.bytes.slice(o, o + n).buffer);
      o += n;
      return out;
    };
    const stepped = (n, kind) => {
      const by = shorts(n), out = new kind(n);
      for (let i = 0, was = 0; i < n; i++) {
        const d = by[i] & 0xffff;
        out[i] = was += (d >>> 1) ^ -(d & 1);
      }
      return out;
    };
    b.levels = b.levels.map(([n, count]) => {
      const l = { n, at: [0, 1, 2].map(() => stepped(n, Int16Array)), seated: [0, 1, 2].map(() => small(n, Int8Array)) };
      [l.first, l.second, l.share, l.thing] = [0, 1, 2, 3].map(() => small(n, Uint8Array));
      l.square = shorts(n);
      if (b.name === 'home-grower') for (let v = 0; v < n; v++) if (!l.thing[v] && l.at[1][v] / this.grain > b.height - 0.03 && (b.painted[l.square[v]]?.[3] !== 2 || Math.hypot(l.at[0][v], l.at[2][v] - b.joints[Head][2] * this.grain) > 0.16 * this.grain)) l.thing[v] = Hidden;
      l.held = b.name === 'home-grower';
      l.tri = stepped(count, Uint16Array);
      if (l.held) for (let t = 0; t < count; t += 3) {
        const hidden = [0, 1, 2].filter((k) => l.thing[l.tri[t + k]] === Hidden).length;
        if (hidden === 1 || hidden === 2) l.tri[t + 1] = l.tri[t + 2] = l.tri[t];
      }
      l.normal = turnedOf(l);
      return l;
    });
    b.offsets = b.joints.map((j, i) => (i ? j.map((v, c) => v - b.joints[this.parents[i]][c]) : j));
    if (b.like >= 0) {
      b.laid = this.builds[b.like].laid;
      b.lifts = this.builds[b.like].joints[2][1] - b.joints[2][1];
      return;
    }
    b.leg = 1;
    b.lifts = 0;
    b.laid = new Float32Array(this.rows * this.wide);
    for (let c = 0; c < this.wide; c++) {
      const by = c < this.bones * 3 ? 1 / Unpacked : c < this.wide - 1 ? 1 / this.hipGrain : 1 / 255;
      for (let r = 0, was = 0; r < this.rows; r++) {
        const d = this.bytes[o + r] | (this.bytes[o + this.rows + r] << 8);
        was += (d >>> 1) ^ -(d & 1);
        b.laid[r * this.wide + c] = was * by;
      }
      o += this.rows * 2;
    }
  }

  painted(build, wears) {
    const b = this.builds[build], own = b.wears, [skin, hair, upper, lower, iris, dye, crew] = wears, out = new Uint8Array(b.painted.length * 4);
    const by = { 1: [own[0], skin], 2: [own[1], hair], 3: [own[2] ?? own[6], upper ?? dye ?? crew], 4: [own[3] ?? own[6], lower ?? dye ?? crew], 5: [own[4], iris], 6: [own[6], dye ?? crew], 8: [own[6], dye ?? crew] };
    b.painted.forEach(([r, g, bl, part], i) => {
      const c = [r, g, bl], turned = by[part], even = wears.even && part > 2 && turned?.[0] && turned[1] ? Math.min(1.3, (r + g + bl) / Math.max(1, turned[0][0] + turned[0][1] + turned[0][2])) : 0;
      for (let k = 0; k < 3; k++) out[i * 4 + k] = even ? Math.min(255, turned[1][k] * even) : turned && turned[0][k] ? Math.min(255, (c[k] * turned[1][k]) / turned[0][k]) : c[k];
      out[i * 4 + 3] = part;
    });
    return out;
  }
}

function turnedOf(l) {
  const own = new Float32Array(l.n * 3), sums = new Map(), key = new Array(l.n), [x, y, z] = l.at, out = [0, 1, 2].map(() => new Int8Array(l.n));
  for (let v = 0; v < l.n; v++) key[v] = l.first[v] & Hard ? -1 : ((x[v] + 4096) * 8192 + (y[v] + 4096)) * 8192 + (z[v] + 4096) + (l.thing[v] + 1) * 2 ** 40;
  for (let t = 0; t < l.tri.length; t += 3) {
    const [a, b, c] = [l.tri[t], l.tri[t + 1], l.tri[t + 2]], ux = x[b] - x[a], uy = y[b] - y[a], uz = z[b] - z[a], vx = x[c] - x[a], vy = y[c] - y[a], vz = z[c] - z[a], n = [uy * vz - uz * vy, uz * vx - ux * vz, ux * vy - uy * vx];
    for (const v of [a, b, c]) {
      if (key[v] < 0) for (let k = 0; k < 3; k++) own[v * 3 + k] += n[k];
      else {
        const s = sums.get(key[v]);
        if (s) for (let k = 0; k < 3; k++) s[k] += n[k];
        else sums.set(key[v], [...n]);
      }
    }
  }
  for (let v = 0; v < l.n; v++) {
    const n = key[v] < 0 ? own.subarray(v * 3, v * 3 + 3) : (sums.get(key[v]) ?? [0, 1, 0]), long = Math.hypot(...n) || 1;
    for (let k = 0; k < 3; k++) out[k][v] = Math.round((n[k] / long) * 127);
    l.first[v] &= ~Hard;
  }
  return out;
}

function sampled(folk, build, act, t, into) {
  const a = folk.acts[act], n = a.rows, wide = folk.wide, laid = build.laid, u = a.loops ? (t / a.seconds - Math.floor(t / a.seconds)) * n : Math.min(1, Math.max(0, t / a.seconds)) * (n - 1);
  const k = Math.min(Math.floor(u), n - 1), next = a.loops ? (k + 1) % n : Math.min(k + 1, n - 1), s = u - k, p = (a.row + k) * wide, q = (a.row + next) * wide;
  for (let c = 0; c < wide; c++) into[c] = laid[p + c] + (laid[q + c] - laid[p + c]) * s;
}

const Plain = [1, 1, 1], from_ = new Float32Array(80), to_ = new Float32Array(80), whole = new Float32Array(92), place = new Float32Array(69);

function blended(folk, a, b, u, first) {
  const last = folk.bones * 3;
  for (let i = first * 3; i < last; i += 3) {
    const aw = Math.sqrt(Math.max(0, 1 - a[i] ** 2 - a[i + 1] ** 2 - a[i + 2] ** 2)), bw = Math.sqrt(Math.max(0, 1 - b[i] ** 2 - b[i + 1] ** 2 - b[i + 2] ** 2)), sign = a[i] * b[i] + a[i + 1] * b[i + 1] + a[i + 2] * b[i + 2] + aw * bw < 0 ? -1 : 1;
    let x = a[i] * (1 - u) + b[i] * u * sign, y = a[i + 1] * (1 - u) + b[i + 1] * u * sign, z = a[i + 2] * (1 - u) + b[i + 2] * u * sign, w = aw * (1 - u) + bw * u * sign;
    const m = (w < 0 ? -1 : 1) / (Math.sqrt(x * x + y * y + z * z + w * w) || 1);
    a[i] = x * m;
    a[i + 1] = y * m;
    a[i + 2] = z * m;
  }
  if (first === 0) for (let i = last; i < folk.wide; i++) a[i] += (b[i] - a[i]) * u;
}

const quatTimes = (o, out, ax, ay, az, aw, bx, by, bz, bw) => {
  out[o] = aw * bx + ax * bw + ay * bz - az * by;
  out[o + 1] = aw * by - ax * bz + ay * bw + az * bx;
  out[o + 2] = aw * bz + ax * by - ay * bx + az * bw;
  out[o + 3] = aw * bw - ax * bx - ay * by - az * bz;
};

export class Figure {
  constructor(folk, build, wears, { hat = false, size = 1, face = null } = {}) {
    Object.assign(this, { folk, build, wears, hat, size, face, now: folk.act['standing easy'].i, time: 0, was: 0, wasTime: 0, share: 1, over: -1, overTime: 0, overShare: 0, at: [0, 0, 0], yaw: 0, headYaw: 0, headPitch: 0, seat: SeatHigh, wasSeat: SeatHigh, things: 0, lean: 0 });
  }

  get frame() {
    return this.folk.builds[this.build];
  }

  does(name, t = 0, seat = SeatHigh) {
    const i = this.folk.act[name].i;
    if (i === this.now) return;
    Object.assign(this, { was: this.now, wasTime: this.time, wasSeat: this.seat, now: i, time: t, seat, share: this.share > 0.35 || this.laid === undefined ? 0 : 1 - this.share });
  }

  lay(into, row) {
    const { folk } = this, b = this.frame, acts = folk.acts, s = soft(this.share);
    sampled(folk, b, this.now, this.time, from_);
    if (s < 1) {
      sampled(folk, b, this.was, this.wasTime, to_);
      blended(folk, from_, to_, 1 - s, 0);
    }
    if (this.over >= 0 && this.overShare > 0) {
      sampled(folk, b, this.over, this.overTime, to_);
      blended(folk, from_, to_, soft(this.overShare), Waist);
    }
    const last = folk.bones * 3, up = (acts[this.now].seated ? this.seat - SeatHigh : 0) * s + (acts[this.was].seated ? this.wasSeat - SeatHigh : 0) * (1 - s);
    this.laid = from_[last + 3];
    for (let i = 0; i < folk.bones; i++) {
      const o = i * 4, l = i * 3, x = from_[l], y = from_[l + 1], z = from_[l + 2], w = Math.sqrt(Math.max(0, 1 - x * x - y * y - z * z)), p = folk.parents[i];
      if (p < 0) {
        const h = Math.sin(this.yaw / 2), c = Math.cos(this.yaw / 2);
        quatTimes(o, whole, 0, h, 0, c, x, y, z, w);
        const sits = (acts[this.now].seated ? s : 0) + (acts[this.was].seated ? 1 - s : 0), falls = from_[last + 1] * b.leg + sits * (from_[last + 1] * (1 - b.leg) + b.lifts);
        const off = turned(0, h, 0, c, b.joints[0][0] + from_[last] * b.leg, b.joints[0][1] + falls + up / this.size, b.joints[0][2] + from_[last + 2] * b.leg);
        for (let k = 0; k < 3; k++) place[l + k] = this.at[k] + off[k] * this.size;
        continue;
      }
      const q = p * 4, j = b.offsets[i];
      quatTimes(o, whole, whole[q], whole[q + 1], whole[q + 2], whole[q + 3], x, y, z, w);
      const off = turned(whole[q], whole[q + 1], whole[q + 2], whole[q + 3], j[0], j[1], j[2]);
      for (let k = 0; k < 3; k++) place[l + k] = place[p * 3 + k] + off[k] * this.size;
      const much = i === Neck ? 0.4 : i === Head ? 0.6 : 0;
      if (much) {
        const a = (this.headYaw * much) / 2, e = (-this.headPitch * much) / 2, sy = Math.sin(this.yaw + this.headYaw), cy = Math.cos(this.yaw + this.headYaw), h = Math.sin(e), hx = cy * h, hz = -sy * h, hw = Math.cos(e), sa = Math.sin(a), ca = Math.cos(a);
        const [ox, oy, oz, ow] = [whole[o], whole[o + 1], whole[o + 2], whole[o + 3]];
        quatTimes(o, whole, 0, sa, 0, ca, ox, oy, oz, ow);
        quatTimes(o, whole, hx, 0, hz, hw, whole[o], whole[o + 1], whole[o + 2], whole[o + 3]);
      }
      if (i === Waist && this.lean) {
        const h = Math.sin(-this.lean * LeansBy), hw = Math.cos(this.lean * LeansBy);
        quatTimes(o, whole, Math.cos(this.yaw) * h, 0, -Math.sin(this.yaw) * h, hw, whole[o], whole[o + 1], whole[o + 2], whole[o + 3]);
      }
    }
    if (this.tilt) tipped(folk.bones, this.tilt);
    if (this.deck) for (let i = 0; i < folk.bones; i++) place[i * 3 + 1] += this.deck[0] * (place[i * 3] - this.at[0]) + this.deck[1] * (place[i * 3 + 2] - this.at[2]);
    if (this.reaches) this.reaches.forEach((to, side) => to && reached(side ? 18 : 15, to));
    if (this.palms) for (const [i, side] of [[17, 1], [20, -1]]) rolled(i, this.palms * side);
    for (let i = 0, o = row; i < folk.bones; i++, o += 12) {
      const q = i * 4, x = whole[q], y = whole[q + 1], z = whole[q + 2], w = whole[q + 3], j = b.joints[i], z_ = this.bare && (i === 17 || i === 20) ? 0.001 : this.size, [fx, fy, fz] = i === Head && this.face ? this.face : Plain;
      const m = [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w), 2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)];
      for (let r = 0; r < 3; r++) {
        const a = m[r * 3] * z_ * fx, c = m[r * 3 + 1] * z_ * fy, d = m[r * 3 + 2] * z_ * fz;
        into[o + r * 4] = a;
        into[o + r * 4 + 1] = c;
        into[o + r * 4 + 2] = d;
        into[o + r * 4 + 3] = place[i * 3 + r] - (a * j[0] + c * j[1] + d * j[2]);
      }
    }
    const h = Head * 3;
    this.head = [place[h], place[h + 1] + 0.1, place[h + 2]];
    this.hands = [17, 20].map((f) => [0, 1, 2].map((k) => place[f * 3 + k] + (place[f * 3 + k] - place[(f - 1) * 3 + k]) * 0.3));
    this.wrists = [17, 20].map((f) => [f - 1, f].map((i) => [place[i * 3], place[i * 3 + 1], place[i * 3 + 2]]));
    this.feet = [4, 8].map((f) => [place[f * 3], place[f * 3 + 1], place[f * 3 + 2]]);
    return this;
  }
}

const off_ = [0, 0, 0];
function turned(x, y, z, w, a, b, c) {
  const tx = 2 * (y * c - z * b), ty = 2 * (z * a - x * c), tz = 2 * (x * b - y * a);
  off_[0] = a + w * tx + y * tz - z * ty;
  off_[1] = b + w * ty + z * tx - x * tz;
  off_[2] = c + w * tz + x * ty - y * tx;
  return off_;
}

function tipped(bones, { pivot, axis, by }) {
  const h = Math.sin(by / 2), w = Math.cos(by / 2), [x, y, z] = axis.map((v) => v * h);
  for (let i = 0; i < bones; i++) {
    const l = i * 3, o = i * 4, to = turned(x, y, z, w, place[l] - pivot[0], place[l + 1] - pivot[1], place[l + 2] - pivot[2]);
    for (let k = 0; k < 3; k++) place[l + k] = pivot[k] + to[k];
    quatTimes(o, whole, x, y, z, w, whole[o], whole[o + 1], whole[o + 2], whole[o + 3]);
  }
}

function swung(o, from, to) {
  const [ax, ay, az] = from, [bx, by, bz] = to, l = Math.hypot(ax, ay, az) * Math.hypot(bx, by, bz) || 1, w = l + ax * bx + ay * by + az * bz, x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, m = Math.hypot(x, y, z, w) || 1;
  quatTimes(o, whole, x / m, y / m, z / m, w / m, whole[o], whole[o + 1], whole[o + 2], whole[o + 3]);
}

function reached(first, to) {
  const at = (i) => [place[i * 3], place[i * 3 + 1], place[i * 3 + 2]], less = (a, b) => a.map((v, k) => v - b[k]), dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
  const shoulder = at(first), elbow = at(first + 1), hand = at(first + 2), upper = Math.hypot(...less(elbow, shoulder)), lower = Math.hypot(...less(hand, elbow)), way = less(to, shoulder), far = Math.hypot(...way) || 1, long = Math.max(0.12, Math.min(far, (upper + lower) * 0.995)), n = way.map((v) => v / far);
  const along = (upper * upper - lower * lower + long * long) / (2 * long), aside = Math.sqrt(Math.max(0, upper * upper - along * along)), hangs = less(elbow, shoulder).map((v, k) => v * 0.4 - (k === 1 ? 0.3 : 0)), off = dot(hangs, n), bend = hangs.map((v, k) => v - n[k] * off), much = Math.hypot(...bend) || 1;
  const bent = shoulder.map((v, k) => v + n[k] * along + (bend[k] / much) * aside), held = shoulder.map((v, k) => v + n[k] * long);
  swung(first * 4, less(elbow, shoulder), less(bent, shoulder));
  for (const i of [first + 1, first + 2]) swung(i * 4, less(hand, elbow), less(held, bent));
  place.set(bent, (first + 1) * 3);
  place.set(held, (first + 2) * 3);
}

function rolled(i, by) {
  const a = place.subarray(i * 3 - 3, i * 3), b = place.subarray(i * 3, i * 3 + 3), far = Math.hypot(b[0] - a[0], b[1] - a[1], b[2] - a[2]) || 1, s = Math.sin(by / 2) / far;
  quatTimes(i * 4, whole, (b[0] - a[0]) * s, (b[1] - a[1]) * s, (b[2] - a[2]) * s, Math.cos(by / 2), whole[i * 4], whole[i * 4 + 1], whole[i * 4 + 2], whole[i * 4 + 3]);
}

function unsmiled(l, b, grain) {
  const part = (v) => b.painted[l.square[v]]?.[3], own = (v) => (l.first[v] === Head || l.second[v] === Head) && !l.thing[v], at = (v, c) => l.at[c][v] / grain, all = Array.from({ length: l.n }, (_, v) => v).filter(own), iris = all.filter((v) => part(v) === 5), high = l.at[1].slice();
  if (!iris.length) return high;
  const eye = iris.reduce((n, v) => n + at(v, 1), 0) / iris.length, teeth = all.filter((v) => part(v) === 0 && at(v, 1) < eye - 0.045 && Math.abs(at(v, 0)) < 0.04);
  if (!teeth.length) return high;
  const line = teeth.reduce((n, v) => n + at(v, 1), 0) / teeth.length, front = teeth.reduce((n, v) => Math.max(n, at(v, 2)), -9);
  for (const v of all) {
    const wide = Math.abs(at(v, 0)), off = at(v, 1) - line, near = soft(1 - Math.abs(off) / 0.026) * soft(1 - Math.max(0, wide - 0.03) / 0.022) * (at(v, 2) > front - 0.045 ? 1 : 0);
    if (near > 0) high[v] = Math.round((at(v, 1) - near * (0.55 * off + 0.0085 * (wide / 0.03) ** 2 - 0.002)) * grain);
  }
  return high;
}

export function pared(folk, crowd, build, stays, grave = false) {
  const b = folk.builds[build], levels = b.levels.map((l) => {
    const tri = l.tri.slice();
    for (let t = 0; t < tri.length; t += 3) if (![0, 1, 2].every((k) => stays(l, tri[t + k], b))) tri[t + 1] = tri[t + 2] = tri[t];
    return grave ? { ...l, tri, at: [l.at[0], unsmiled(l, b, folk.grain), l.at[2]] } : { ...l, tri };
  });
  crowd.meshes[folk.builds.length] = [];
  return folk.builds.push({ ...b, levels }) - 1;
}

const Shuts = 0.14, Jaw = 0.05;

export function blinks(f, now = performance.now() / 1000) {
  f.blinksOff ??= Math.random() * 60;
  const t = (now + f.blinksOff) / 3.1, k = Math.floor(t), at = 0.15 + 0.7 * Math.abs(Math.sin(k * 12.9898 + f.blinksOff) * 43758.5453 % 1);
  return Math.abs((t - k - at) * 3.1) < Shuts / 2;
}

export function faceOf(l, b, grain) {
  const out = new Int8Array(l.n), part = (v) => b.painted[l.square[v]]?.[3], own = (v) => (l.first[v] === Head || l.second[v] === Head) && !l.thing[v], at = (v, c) => l.at[c][v] / grain, iris = [], teeth = [];
  if (b.lid === undefined) b.lid = Math.max(0, b.painted.findIndex((c) => c[3] === 1 && b.wears[0] && c[0] === b.wears[0][0] && c[1] === b.wears[0][1]));
  for (let v = 0; v < l.n; v++) if (own(v) && part(v) === 5) iris.push(v);
  if (!iris.length) return out;
  const eye = iris.reduce((n, v) => n + at(v, 1), 0) / iris.length;
  for (let v = 0; v < l.n; v++) {
    if (!own(v)) continue;
    if (part(v) === 5 || (part(v) === 0 && Math.abs(at(v, 1) - eye) < 0.022)) out[v] = 127;
    else if (part(v) === 0 && at(v, 1) < eye - 0.045) teeth.push(v);
  }
  if (!teeth.length) return out;
  const line = teeth.reduce((n, v) => n + at(v, 1), 0) / teeth.length, front = teeth.reduce((n, v) => Math.max(n, at(v, 2)), -9);
  for (let v = 0; v < l.n; v++) {
    const under = line - at(v, 1), wide = Math.abs(at(v, 0));
    if (!own(v) || out[v] || part(v) === 2 || part(v) === 0 || under < 0.0005 || under > Jaw || wide > Jaw || at(v, 2) < front - 0.03) continue;
    out[v] = -Math.round(126 * soft(under / 0.004) * (1 - soft((under - 0.018) / (Jaw - 0.018))) * (1 - soft((wide - 0.012) / (Jaw - 0.012))));
  }
  return out;
}

export class Crowd {
  constructor(gl, folk, programs) {
    Object.assign(this, { gl, folk, bones: new Float32Array(Most * folk.bones * 12), rows: new Map(), count: 0, said: new Float32Array(Most * 8) });
    this.programs = programs ?? { person: linked(gl, program(gl, shaders.person)), shade: linked(gl, program(gl, shaders.personShade)), foot: linked(gl, program(gl, shaders.foot)), burns: () => linked(gl, program(gl, shaders.personBurning)) };
    const burns = folk.builds.some((b) => b.painted.some((p) => p[3] === Burning));
    if (burns && this.programs.burns) this.programs.burning ??= this.programs.burns();
    this.person = burns && this.programs.burning ? 'burning' : 'person';
    this.picture = this.sheet(folk.bones * 3, Most, gl.RGBA32F, gl.FLOAT);
    this.wide = Math.max(...folk.builds.map((b) => b.painted.length));
    this.colours = this.sheet(this.wide, Most, gl.RGBA8, gl.UNSIGNED_BYTE);
    this.each = gl.createBuffer();
    this.meshes = folk.builds.map(() => []);
    this.feet = this.discs();
  }

  sheet(wide, high, inside, type) {
    const gl = this.gl, t = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texStorage2D(gl.TEXTURE_2D, 1, inside, wide, high);
    for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
    return Object.assign(t, { wide, type });
  }

  meshNow(build, level) {
    const kept = this.meshes[build];
    if (kept[level] || !this.eases) return this.mesh(build, level);
    if (this.fresh) return kept.find((m) => m) ?? null;
    this.fresh = true;
    return this.mesh(build, level);
  }

  mesh(build, level) {
    return (this.meshes[build][level] ??= this.made(this.folk.builds[build].levels[level], this.folk.builds[build]));
  }

  made(l, build) {
    const face = faceOf(l, build, this.folk.grain), gl = this.gl, corners = gl.createBuffer(), ends = gl.createBuffer(), bytes = new ArrayBuffer(l.n * 20), s = new Int16Array(bytes), b = new Uint8Array(bytes), i8 = new Int8Array(bytes), vao = gl.createVertexArray();
    for (let v = 0; v < l.n; v++) {
      for (let c = 0; c < 3; c++) {
        s[v * 10 + c] = l.at[c][v];
        i8[v * 20 + 8 + c] = l.normal[c][v];
        i8[v * 20 + 12 + c] = l.seated[c][v];
      }
      i8[v * 20 + 11] = face[v];
      s[v * 10 + 3] = l.square[v];
      [l.thing, l.first, l.second, l.share].forEach((from, k) => (b[v * 20 + 16 + k] = from[v]));
      if (!l.thing[v] && build.painted[l.square[v]]?.[3] === Hair) b[v * 20 + 16] = Pressed;
    }
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, corners);
    gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 4, gl.SHORT, 20, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.BYTE, true, 20, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribIPointer(2, 4, gl.BYTE, 20, 12);
    gl.enableVertexAttribArray(3);
    gl.vertexAttribIPointer(3, 4, gl.UNSIGNED_BYTE, 20, 16);
    gl.enableVertexAttribArray(4);
    gl.vertexAttribDivisor(4, 1);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, ends);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, l.tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, count: l.tri.length, kept: [corners, ends] };
  }

  discs() {
    const gl = this.gl, vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribDivisor(0, 1);
    gl.bindVertexArray(null);
    return vao;
  }

  forget() {
    this.rows.clear();
  }

  rowOf(f) {
    let row = this.rows.get(f);
    if (row !== undefined) return row;
    const gl = this.gl, taken = new Set(this.rows.values());
    row = 0;
    while (taken.has(row)) row++;
    if (row >= Most) return -1;
    this.rows.set(f, row);
    const c = this.folk.painted(f.build, f.wears);
    gl.bindTexture(gl.TEXTURE_2D, this.colours);
    gl.texSubImage2D(gl.TEXTURE_2D, 0, 0, row, c.length / 4, 1, gl.RGBA, gl.UNSIGNED_BYTE, c);
    return row;
  }

  leaves(f) {
    this.rows.delete(f);
  }

  gone() {
    const gl = this.gl;
    for (const m of this.meshes.flat()) {
      gl.deleteVertexArray(m.vao);
      m.kept.forEach((k) => gl.deleteBuffer(k));
    }
    gl.deleteTexture(this.picture);
    gl.deleteTexture(this.colours);
    gl.deleteBuffer(this.each);
    gl.deleteVertexArray(this.feet);
  }

  take(figures, eye, seen, { folkNear: nearTo, folkMost: most, folkWhole: wholeTo, wholeMost }) {
    const gl = this.gl, wide = this.folk.bones * 12, by = new Map();
    let n = 0, wholes = 0;
    this.clock = (this.clock ?? 0) + 1;
    const all = figures.map((f) => [Math.hypot(f.at[0] - eye[0], f.at[1] - eye[1], f.at[2] - eye[2]), f]).sort((a, b) => a[0] - b[0]);
    this.shown = [];
    this.fresh = false;
    all.forEach(([far, f], i) => {
      const row = this.rowOf(f);
      if (row < 0) return;
      f.headless = !!f.mine || !!f.head && Math.hypot(f.head[0] - eye[0], f.head[1] - 0.04 - eye[1], f.head[2] - eye[2]) < Inside + (f.headless ? 0.04 : 0);
      f.inView = within(seen, [f.at[0] - 1, f.at[1] - 0.5, f.at[2] - 1], [f.at[0] + 1, f.at[1] + 2.2, f.at[2] + 1]);
      if (far > nearTo && f.laidAt === row && (this.clock + i) % (far > nearTo * 2 ? 4 : 2)) n = Math.max(n, row + 1);
      else {
        f.lay(this.bones, row * wide);
        f.laidAt = row;
        n = Math.max(n, row + 1);
      }
      const whole = f.inView && far < wholeTo && wholes < wholeMost;
      if (whole) wholes++;
      this.shown.push({ f, row, far, near: i < most && far < nearTo, level: this.only ?? (whole ? 0 : i < most && far < nearTo ? 1 : 2) });
    });
    this.many = n;
    if (!n) return;
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, this.picture);
    gl.texSubImage2D(gl.TEXTURE_2D, 0, 0, 0, this.picture.wide, n, gl.RGBA, gl.FLOAT, this.bones, 0);
  }

  draw(kind, all, chosen, told_, level) {
    const gl = this.gl, s = this.programs[kind === 'person' ? this.person : kind], by = new Map();
    for (const o of this.shown ?? []) {
      if (!chosen(o)) continue;
      const key = o.f.build * 3 + (level ?? o.level);
      if (!by.has(key)) by.set(key, []);
      by.get(key).push(o);
    }
    gl.useProgram(s.p);
    told(gl, s, { ...all, bones: this.picture, colours: this.colours, grain: this.folk.grain, seatGrain: this.folk.seatGrain });
    for (const [key, list] of by) {
      const m = this.meshNow(Math.floor(key / 3), key % 3);
      if (!m) continue;
      told(gl, s, { lid: this.folk.builds[Math.floor(key / 3)].lid ?? 0, neck: this.folk.builds[Math.floor(key / 3)].joints[Neck] });
      list.forEach(({ f, row }, i) => this.said.set([row, f.laid ?? 0, f.things, (f.hat ? 1 : 0) + 2 * Math.round(15 * Math.min(1, f.mouth ?? 0)) + (f.shut || blinks(f) ? 64 : 0) + (f.headless ? 128 : 0)], i * 4));
      gl.bindVertexArray(m.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.each);
      gl.bufferData(gl.ARRAY_BUFFER, this.said.subarray(0, list.length * 4), gl.DYNAMIC_DRAW);
      gl.vertexAttribPointer(4, 4, gl.FLOAT, false, 16, 0);
      gl.drawElementsInstanced(gl.TRIANGLES, m.count, gl.UNSIGNED_SHORT, 0, list.length);
      told_.triangles += (m.count / 3) * list.length;
      told_.draws++;
    }
    gl.bindVertexArray(null);
  }

  under(all, counted) {
    const gl = this.gl, s = this.programs.foot, list = (this.shown ?? []).filter((o) => o.f.inView && o.far < 40 && !o.f.floats);
    if (!list.length) return;
    list.forEach(({ f }, i) => this.said.set([f.at[0], f.at[1], f.at[2], f.folk.acts[f.now].seated || f.laid > 0.5 ? 0.42 : 0.3], i * 4));
    gl.useProgram(s.p);
    told(gl, s, all);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ZERO, gl.SRC_COLOR);
    gl.depthMask(false);
    gl.bindVertexArray(this.feet);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.each);
    gl.bufferData(gl.ARRAY_BUFFER, this.said.subarray(0, list.length * 4), gl.DYNAMIC_DRAW);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 16, 0);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, list.length);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
  }
}

export const HatShown = Hidden;
