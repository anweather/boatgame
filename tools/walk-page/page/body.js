// The body that walks: a person 0.3 m wide and 1.7 m tall against the triangles that are drawn and the ground under them. It steps up what is no higher than a knee, stops at the edge of a drop taller than itself unless it jumps, is held off by anything between knee and crown, falls where nothing holds it, swims, climbs out on to a low edge, and is set back on the last ground it stood on if it ever drops out of the world. No drawing here, so that its tests can walk it.
import { BodyState$, ClimbLine$, LadderWalk$, OneBody$, KnockedDown$, OwnDeck$, OwnDive$, OwnFall$, OwnHang$, OwnRest$, OwnSwim$, OwnWalk$, OwnWalk_Seen$, Rest$, SailorSums$, TownStride$, Vector2$ } from './rules.js';
import { Stride, Unit } from './town.js';
import { at3 } from './words.js';

export const Wide = 0.3, Tall = 1.7, Eye = 1.6, Knee = 0.46, SwimFigure = 0.19;
const Bin = 0.75, Part = 0.05, Steep = Math.tan((TownStride$.Slope * Math.PI) / 180), Dares = 2.2, Ahead = 0.24;

export class Solid {
  constructor(town) {
    this.town = town;
    this.across = town.facts.cell;
    this.by = new Map();
    this.gathers();
    this.seen = new Uint32Array(0);
    this.stamp = 0;
  }

  gathers() {
    this.wide = [...this.town.cells.filter((c) => !c.hour), ...(this.town.flora?.cells ?? []), ...(this.town.gorge?.cells ?? [])];
  }

  put(cell, laid) {
    if (cell.solid) return;
    if (cell.rock) return this.binned(cell, this.town.gorge.triangles(cell));
    if (cell.flora) return this.binned(cell, this.town.flora.triangles(cell));
    const at = [];
    for (const l of laid) {
      const n = l.corners, u = new Uint16Array(l.bytes.buffer, l.bytes.byteOffset, (n * Stride) / 2), t = l.tri, [x, y, z] = l.from, v = new Float32Array(t.length * 3);
      for (let i = 0; i < t.length; i++) {
        const s = (t[i] * Stride) / 2;
        v[i * 3] = x + u[s] * Unit;
        v[i * 3 + 1] = y + u[s + 1] * Unit;
        v[i * 3 + 2] = z + u[s + 2] * Unit;
      }
      at.push(v);
    }
    const all = new Float32Array(at.reduce((n, v) => n + v.length, 0));
    let o = 0;
    for (const v of at) {
      all.set(v, o);
      o += v.length;
    }
    this.binned(cell, all);
  }

  binned(cell, all) {
    const count = all.length, bins = new Map();
    for (let t = 0; t < count; t += 9) {
      if (thin(all, t)) continue;
      const x0 = Math.floor(Math.min(all[t], all[t + 3], all[t + 6]) / Bin), x1 = Math.floor(Math.max(all[t], all[t + 3], all[t + 6]) / Bin), z0 = Math.floor(Math.min(all[t + 2], all[t + 5], all[t + 8]) / Bin), z1 = Math.floor(Math.max(all[t + 2], all[t + 5], all[t + 8]) / Bin);
      for (let i = x0; i <= x1; i++)
        for (let j = z0; j <= z1; j++) {
          const key = i * 65536 + j;
          let l = bins.get(key);
          if (!l) bins.set(key, (l = []));
          l.push(t);
        }
    }
    cell.solid = { all, bins, seen: new Uint32Array(count / 9) };
  }

  ready(x, z) {
    return this.near(x, z).every((c) => c.solid);
  }

  near(x, z, r = 1) {
    return this.wide.filter((c) => c.lo[0] < x + r && c.hi[0] > x - r && c.lo[2] < z + r && c.hi[2] > z - r);
  }

  each(x, z, r, lo, hi, told) {
    const stamp = ++this.stamp, i0 = Math.floor((x - r) / Bin), i1 = Math.floor((x + r) / Bin), j0 = Math.floor((z - r) / Bin), j1 = Math.floor((z + r) / Bin);
    for (const c of this.near(x, z, r)) {
      if (!c.solid) continue;
      const { all, bins, seen } = c.solid;
      for (let i = i0; i <= i1; i++)
        for (let j = j0; j <= j1; j++) {
          const l = bins.get(i * 65536 + j);
          if (!l) continue;
          for (const t of l) {
            if (seen[t / 9] === stamp) continue;
            seen[t / 9] = stamp;
            if (Math.min(all[t + 1], all[t + 4], all[t + 7]) > hi || Math.max(all[t + 1], all[t + 4], all[t + 7]) < lo) continue;
            told(all, t);
          }
        }
    }
  }

  over(x, z, from, to) {
    let best = -Infinity;
    this.each(x, z, 0.01, from, to, (a, t) => {
      const y = through(a, t, x, z);
      if (y >= from && y <= to && y > best) best = y;
    });
    return best;
  }

  between(a, b) {
    const d = [b[0] - a[0], b[1] - a[1], b[2] - a[2]], long = Math.hypot(d[0], d[2]), n = Math.max(1, Math.ceil(long / 0.5)), lo = Math.min(a[1], b[1]), hi = Math.max(a[1], b[1]);
    let met = false;
    for (let i = 0; i <= n && !met; i++) {
      const u = i / n;
      this.each(a[0] + d[0] * u, a[2] + d[2] * u, 0.26, lo, hi, (all, t) => (met ||= pierced(all, t, a, d)));
    }
    return met;
  }

  tops(x, y, z) {
    let n = 0;
    this.each(x, z, 0.01, y, y + 4, (a, t) => {
      const h = through(a, t, x, z);
      if (h > y && h < y + 4) n += Math.sign((a[t + 5] - a[t + 2]) * (a[t + 6] - a[t]) - (a[t + 3] - a[t]) * (a[t + 8] - a[t + 2]));
    });
    return n;
  }

  under(x, z, from, to) {
    let best = Infinity;
    this.each(x, z, 0.01, from, to, (a, t) => {
      const y = through(a, t, x, z);
      if (y >= from && y <= to && y < best) best = y;
    });
    return best;
  }
}

function pierced(m, t, a, d) {
  const e1x = m[t + 3] - m[t], e1y = m[t + 4] - m[t + 1], e1z = m[t + 5] - m[t + 2], e2x = m[t + 6] - m[t], e2y = m[t + 7] - m[t + 1], e2z = m[t + 8] - m[t + 2];
  const px = d[1] * e2z - d[2] * e2y, py = d[2] * e2x - d[0] * e2z, pz = d[0] * e2y - d[1] * e2x, det = e1x * px + e1y * py + e1z * pz;
  if (Math.abs(det) < 1e-9) return false;
  const sx = a[0] - m[t], sy = a[1] - m[t + 1], sz = a[2] - m[t + 2], u = (sx * px + sy * py + sz * pz) / det;
  if (u < 0 || u > 1) return false;
  const qx = sy * e1z - sz * e1y, qy = sz * e1x - sx * e1z, qz = sx * e1y - sy * e1x, v = (d[0] * qx + d[1] * qy + d[2] * qz) / det, k = (e2x * qx + e2y * qy + e2z * qz) / det;
  return v >= 0 && u + v <= 1 && k > 0.02 && k < 0.98;
}

function thin(a, t) {
  const ux = a[t + 3] - a[t], uy = a[t + 4] - a[t + 1], uz = a[t + 5] - a[t + 2], vx = a[t + 6] - a[t], vy = a[t + 7] - a[t + 1], vz = a[t + 8] - a[t + 2];
  return (uy * vz - uz * vy) ** 2 + (uz * vx - ux * vz) ** 2 + (ux * vy - uy * vx) ** 2 < 1e-11;
}

function through(a, t, x, z) {
  const x0 = a[t], z0 = a[t + 2], x1 = a[t + 3] - x0, z1 = a[t + 5] - z0, x2 = a[t + 6] - x0, z2 = a[t + 8] - z0, d = x1 * z2 - x2 * z1;
  if (Math.abs(d) < 1e-7) return NaN;
  const u = ((x - x0) * z2 - (z - z0) * x2) / d, v = ((z - z0) * x1 - (x - x0) * z1) / d;
  if (u < -1e-4 || v < -1e-4 || u + v > 1.0001) return NaN;
  return a[t + 1] + u * (a[t + 4] - a[t + 1]) + v * (a[t + 7] - a[t + 1]);
}

const { Swims, FellIn, Stands } = { Swims: 1, FellIn: 2, Stands: 3 }, near_ = [0, 0, 0];
function nearest(a, t, px, py, pz) {
  const ax = a[t], ay = a[t + 1], az = a[t + 2], abx = a[t + 3] - ax, aby = a[t + 4] - ay, abz = a[t + 5] - az, acx = a[t + 6] - ax, acy = a[t + 7] - ay, acz = a[t + 8] - az;
  const apx = px - ax, apy = py - ay, apz = pz - az, d1 = abx * apx + aby * apy + abz * apz, d2 = acx * apx + acy * apy + acz * apz;
  const set = (u, v) => {
    near_[0] = ax + abx * u + acx * v;
    near_[1] = ay + aby * u + acy * v;
    near_[2] = az + abz * u + acz * v;
  };
  if (d1 <= 0 && d2 <= 0) return set(0, 0);
  const bpx = apx - abx, bpy = apy - aby, bpz = apz - abz, d3 = abx * bpx + aby * bpy + abz * bpz, d4 = acx * bpx + acy * bpy + acz * bpz;
  if (d3 >= 0 && d4 <= d3) return set(1, 0);
  const vc = d1 * d4 - d3 * d2;
  if (vc <= 0 && d1 >= 0 && d3 <= 0) return set(d1 / (d1 - d3), 0);
  const cpx = apx - acx, cpy = apy - acy, cpz = apz - acz, d5 = abx * cpx + aby * cpy + abz * cpz, d6 = acx * cpx + acy * cpy + acz * cpz;
  if (d6 >= 0 && d5 <= d6) return set(0, 1);
  const vb = d5 * d2 - d1 * d6;
  if (vb <= 0 && d2 >= 0 && d6 <= 0) return set(0, d2 / (d2 - d6));
  const va = d3 * d6 - d5 * d4;
  if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) {
    const w = (d4 - d3) / (d4 - d3 + (d5 - d6));
    return set(1 - w, w);
  }
  const s = 1 / (va + vb + vc);
  set(vb * s, vc * s);
}

export class Body {
  static felt = true;

  constructor(solid, water) {
    this.solid = solid;
    this.water = water;
    this.at = [0, 0, 0];
    this.up = 0;
    this.stands = true;
    this.swims = false;
    this.kept = null;
    this.home = null;
    this.going = [0, 0];
    this.looks = 0;
    this.swam = false;
    this.raft = this.aboard = this.grip = null;
    this.wish = { x: 0, y: 0 };
    this.own = BodyState$.fresh();
    this.knocked = KnockedDown$.fresh();
    this.time = 0;
    this.stride = TownStride$.make((...a) => this.moves(...a), this.numbers);
  }

  get numbers() {
    return OneBody$.Numbers(Body.felt);
  }

  get shown() {
    return this.at[1] + this.stride.Lift;
  }

  get down() {
    return this.knocked.Down;
  }

  knock(seconds, push = [0, 0]) {
    OwnFall$.Pushed(this.own, at3([push[0], 0, push[1]]), this.time);
    if (seconds > 0 && this.knocked.Knock_Single(seconds)) OwnFall$.Lies(this.numbers, this.own);
  }

  rests(dt, pressed, walks, runs, jumps) {
    const { own } = this, [x, y, z] = this.at, wasDown = this.down;
    this.time += dt;
    this.knocked.Step_Single_Boolean_Boolean_Boolean(dt, false, this.swims, true);
    if (wasDown && !this.down) OwnRest$.StandsUp(this.numbers, own);
    const leaps = OwnRest$.Rises(this.numbers, own, jumps && !this.down), s = Math.sin((own.yaw * Math.PI) / 180), c = Math.cos((own.yaw * Math.PI) / 180);
    const high = (px, pz) => Math.max(this.floor(px, pz, y + 0.5), this.water), seat = { v: 0 };
    OwnRest$.Settles(this.numbers, own, this.knocked, pressed, walks && !this.down, runs, this.stands && this.water - y < Rest$.Wet, true, () => {
      if (!Rest$.EdgeAt(y, (d) => high(x + s * d, z + c * d), seat)) return false;
      this.at = [x + s * seat.v, y, z + c * seat.v];
      return true;
    }, () => Rest$.CanLie(y, high(x - s * Rest$.HeadAt, z - c * Rest$.HeadAt)));
    return leaps;
  }

  turns(yaw, pitch) {
    const { own } = this, deg = 180 / Math.PI, [y, p] = this.gave ?? [yaw * deg, -pitch * deg];
    if (!this.gave) Object.assign(own, { yaw: y, pitch: p });
    OwnRest$.Looks(own, Object.assign(Vector2$.fresh(), { x: yaw * deg - y, y: pitch * deg + p }));
    this.gave = [own.yaw, own.pitch];
    this.looks = own.pitch;
    return [own.yaw / deg, -own.pitch / deg];
  }

  eyes(dt) {
    const { own } = this, n = this.numbers;
    own.at = at3(this.at);
    OwnWalk$.Gives(n, own, dt);
    OwnSwim$.Eases(n, own, this.swam !== this.swims, dt);
    this.swam = this.swims;
    OwnRest$.Lowers(n, own, n.eyesHigh, false, 0, dt);
    return n.eyesHigh - own.lowered + (this.swims ? SailorSums$.Afloat(own.under > OwnSwim$.Dived, own.stroke) : OwnWalk$.Eyes(n, own)) + own.eyesOff;
  }

  strides(dt, [x, z], runs) {
    const turned = (this.own.yaw * Math.PI) / 180, s_ = Math.sin(turned), c_ = Math.cos(turned);
    this.wish = { x: x * c_ - z * s_, y: x * s_ + z * c_ };
    this.runs = runs;
    const { own, at } = this;
    own.at = at3(at);
    own.inAir = !this.stands && !this.swims;
    own.swimming = this.swims;
    const step = OwnWalk$.Strides(this.numbers, own, Object.assign(OwnWalk_Seen$.fresh(), { heading: at3([x, 0, z]), runs, strokesHard: runs, pushed: OwnFall$.Staggers(own, this.time, dt), hauls: 1, going: 1, crouches: Rest$.Pace(own.pose), depth: this.stands ? this.water - at[1] : 0 }), dt);
    OwnWalk$.Moves(this.numbers, own, step, Object.assign(Vector2$.fresh(), { x, y: z }), dt);
    return [step.x / dt, step.z / dt];
  }

  twin() {
    const b = Object.assign(new Body(this.solid, this.water), { at: [...this.at], up: this.up, stands: this.stands, swims: this.swims, kept: this.kept, home: this.home, going: this.going, looks: this.looks, time: this.time, lifted: this.lifted });
    Object.assign(b.own, this.own, { at: at3(this.at) });
    return b;
  }

  set(x, y, z) {
    y ??= Math.max(this.ground(x, z), this.water) + 2.5;
    const floor = this.floor(x, z, y + 1.2);
    this.at = [x, Math.abs(floor - y) < 2.51 ? floor : y, z];
    this.up = 0;
    this.kept = [...this.at];
    this.home ??= [...this.at];
  }

  ground(x, z) {
    return this.solid.town.heightAt(x, z);
  }

  floor(x, z, most) {
    let best = Math.max(this.ground(x, z) <= most ? this.ground(x, z) : -Infinity, this.solid.over(x, z, -60, most));
    for (const [i, j] of [[0.09, 0], [-0.09, 0], [0, 0.09], [0, -0.09]]) best = Math.max(best, this.solid.over(x + i, z + j, best, most));
    return best;
  }

  held(x, y, z, over = Knee) {
    const r = Wide / 2;
    let px = x, pz = z, deep = 0;
    for (let turn = 0; turn < 4; turn++) {
      let mx = 0, mz = 0, most = 0;
      this.solid.each(px, pz, r, y + over, y + Tall, (a, t) => {
        if (a[t] > px + r && a[t + 3] > px + r && a[t + 6] > px + r) return;
        if (a[t] < px - r && a[t + 3] < px - r && a[t + 6] < px - r) return;
        if (a[t + 2] > pz + r && a[t + 5] > pz + r && a[t + 8] > pz + r) return;
        if (a[t + 2] < pz - r && a[t + 5] < pz - r && a[t + 8] < pz - r) return;
        const lo = Math.min(a[t + 1], a[t + 4], a[t + 7]) - y - r, hi = Math.max(a[t + 1], a[t + 4], a[t + 7]) - y + r;
        for (let h = over + r; h <= Tall - r + 0.01; h += 0.2) {
          if (h < lo || h > hi) continue;
          nearest(a, t, px, y + h, pz);
          const dx = px - near_[0], dy = y + h - near_[1], dz = pz - near_[2], d = Math.sqrt(dx * dx + dy * dy + dz * dz);
          if (!(d < r)) continue;
          const flat = Math.hypot(dx, dz), in_ = r - d;
          if (in_ <= most) continue;
          most = in_;
          if (flat > 1e-5) {
            const need = Math.sqrt(Math.max(r * r - dy * dy, 0)) - flat;
            mx = (dx / flat) * need;
            mz = (dz / flat) * need;
          } else mx = mz = 0;
        }
      });
      deep = most;
      if (most < 0.002) break;
      px += mx * 1.001;
      pz += mz * 1.001;
    }
    return { x: px, z: pz, deep };
  }

  sinks(x, y, z) {
    const [ox, oy, oz] = this.at;
    return this.solid.tops(x, y + Eye, z) > 0 && !(this.solid.tops(ox, oy + Eye, oz) > 0);
  }

  tried(x, z, over, sx, sz) {
    const [ox, oy, oz] = this.at, to = this.held(x, oy, z, over), away = Math.hypot(to.x - ox, to.z - oz);
    if (to.deep > 0.02 || away > Part * 2.4 || away * away > ((to.x - ox) * sx + (to.z - oz) * sz) * 1.3 + (sx * sx + sz * sz) * 0.06) return false;
    const floor = this.floor(to.x, to.z, oy + over), ground = this.ground(to.x, to.z);
    if (ground > oy + over || (away > 1e-4 && ground > floor - 0.02 && ground > oy + 0.02 && ground - this.ground(ox, oz) > Steep * away + 0.01)) return false;
    if (floor > oy && this.solid.under(to.x, to.z, floor + 1, floor + Tall) < Infinity && this.held(to.x, floor, to.z).deep > Math.max(0.02, this.held(ox, oy, oz).deep)) return false;
    if (this.stands && oy - Math.max(floor, floor < this.water - 0.2 ? this.water - 0.6 : floor) > Dares) return false;
    if (floor > oy + 0.02 && (this.solid.under(to.x, to.z, floor + 0.5, floor + Tall - 0.12) < Infinity || this.held(to.x, floor, to.z, over).deep > 0.02)) return false;
    if (this.sinks(to.x, Math.max(floor, oy), to.z)) return false;
    this.at = [to.x, Math.max(floor, oy), to.z];
    return true;
  }

  mounts(dx, dz, over) {
    const far = Math.hypot(dx, dz), [ox, oy, oz] = this.at, x = ox + (dx / far) * Ahead, z = oz + (dz / far) * Ahead, floor = this.floor(x, z, oy + over);
    if (floor < oy + 0.05 || this.ground(x, z) > floor - 0.02) return false;
    const to = this.held(ox + dx, floor, oz + dz, over);
    if (to.deep > 0.02 || Math.hypot(to.x - ox, to.z - oz) > Part * 2.4 || this.solid.under(to.x, to.z, floor + 0.5, floor + Tall - 0.12) < Infinity) return false;
    if (this.sinks(to.x, floor, to.z)) return false;
    this.at = [to.x, floor, to.z];
    this.lifted = floor;
    return true;
  }

  slides(dx, dz, over) {
    const far = Math.hypot(dx, dz), parts = Math.max(1, Math.ceil(far / Part)), sx = dx / parts, sz = dz / parts;
    for (let i = 0; i < parts; i++) if (!this.slid(sx, sz, over) && this.pushedOut()) this.slid(sx, sz, over);
  }

  slid(sx, sz, over) {
    const [x, , z] = this.at, a = 0.7071 * 0.7;
    if (this.tried(x + sx, z + sz, over, sx, sz) || (over >= this.numbers.stepUp && this.stands && this.mounts(sx, sz, over))) return true;
    if (this.tried(x + sx, z, over, sx, sz) || this.tried(x, z + sz, over, sx, sz)) return true;
    return this.tried(x + (sx - sz) * a, z + (sz + sx) * a, over, sx, sz) || this.tried(x + (sx + sz) * a, z + (sz - sx) * a, over, sx, sz);
  }

  move(dx, dz) {
    const [x, , z] = this.at;
    this.slides(dx, dz, Knee);
    return this.at[0] !== x || this.at[2] !== z;
  }

  pushedOut() {
    const [x, y, z] = this.at, to = this.held(x, y, z), away = Math.hypot(to.x - x, to.z - z);
    if (away < 1e-3 || to.deep > 0.02 || away > Part * 2.4 || this.ground(to.x, to.z) > y + 0.02) return false;
    this.at = [to.x, y, to.z];
    return true;
  }

  moves(from, by, over, below, above) {
    this.at = [from.x, from.y, from.z];
    if (by.x || by.z) this.slides(by.x, by.z, over);
    const [x, y, z] = this.at;
    below.v = above.v = false;
    if (by.y > 0) {
      const roof = this.solid.under(x, z, y + 1, y + Tall + by.y);
      above.v = roof < Infinity;
      if (!above.v) this.at[1] = y + by.y;
    } else if (by.y < 0) {
      const under = this.floor(x, z, y + 0.1), floor = (this.lifted === y && this.propped()) || (under < y - 0.03 && under > y - this.numbers.stepUp && this.bridged()) ? y : under;
      below.v = floor >= y + by.y;
      this.at[1] = Math.max(floor, y + by.y);
    }
    return at3(this.at);
  }

  bridged() {
    const [x, y, z] = this.at, [dx, dz] = this.going, far = Math.hypot(dx, dz), n = this.numbers;
    return far > 1e-6 && this.floor(x + (dx / far) * Ahead, z + (dz / far) * Ahead, y + n.stepUp) > y - 0.03;
  }

  propped() {
    const [x, y, z] = this.at, [dx, dz] = this.going, far = Math.hypot(dx, dz);
    return !far || this.floor(x + (dx / far) * Ahead, z + (dz / far) * Ahead, y + 0.05) > y - 0.03;
  }

  climbs(dx, dz, most = this.water + this.numbers.haulsOutHigh) {
    const far = Math.hypot(dx, dz);
    if (far < 1e-6) return false;
    const [x, y, z] = this.at;
    for (const ahead of [0.3, 0.45, 0.65]) {
      const tx = x + (dx / far) * ahead, tz = z + (dz / far) * ahead, floor = this.floor(tx, tz, most);
      if (floor < y + (this.swims ? 0.1 : this.numbers.stepUp) || this.held(tx, floor, tz).deep > 0.03) continue;
      if (this.solid.under(tx, tz, floor + 0.5, floor + Tall - 0.1) < Infinity) continue;
      this.at = [tx, floor, tz];
      this.up = 0;
      this.swims = false;
      this.stands = true;
      this.stride.Settled();
      return true;
    }
    return false;
  }

  step(dt, dx, dz, leaps) {
    const { own, stride } = this, n = this.numbers, [x0, , z0] = this.at;
    stride.numbers = n;
    this.going = [dx, dz];
    if (this.aboard) return this.decked(dt, leaps, n);
    if (own.diving) return this.dived(dt, n);
    if (this.swims) return this.swum(dt, dx, dz, leaps, n);
    own.at = at3(this.at);
    const jumps = OwnWalk$.Leaps(n, own, this.stands, leaps, 0, dt);
    if (jumps) this.stands = false;
    if (jumps && this.dives(dx, dz, n)) return;
    const falling = this.stands ? 0 : -this.up;
    stride.Steps(own.at, at3([dx, 0, dz]), this.up, !this.stands && !jumps, jumps, n.jumpSpeed, dt);
    this.at = [stride.At.x, stride.At.y, stride.At.z];
    this.up = stride.Rise;
    this.stands = !stride.InAir;
    if (this.stands) OwnWalk$.Lands(n, own, falling);
    if (own.leapt && this.up > 0 && (dx || dz) && n.hoistsUp > 0 && Math.hypot(this.at[0] - x0, this.at[2] - z0) < Math.hypot(dx, dz) * 0.5) this.climbs(dx, dz, own.jumpedFrom.y + n.hoistsUp);
    if (this.raft && this.up <= 0 && this.raft.holds(this.at)) {
      OwnWalk$.Lands(n, own, falling);
      return this.boards(this.raft);
    }
    this.deep(n, dt);
    this.lasts();
  }

  boards(raft) {
    const { own } = this, [x, , z] = raft.inside(this.at);
    own.feet = at3([x, 0, z]);
    own.pace = own.fly = at3([0, 0, 0]);
    Object.assign(own, { diving: false, swimming: false, under: 0, leapt: false });
    Object.assign(this, { aboard: raft, stands: true, swims: false, up: 0 });
    this.at = raft.world([x, 0, z]);
    this.stride.Settled();
  }

  hangs(dt, dx, dz, far, n) {
    const { own, raft } = this, [x, , z] = raft.inside(this.at), on = [Math.max(-raft.half, Math.min(raft.half, x)), 0, Math.max(-raft.long / 2, Math.min(raft.long / 2, z))];
    const near = Math.hypot(x - on[0], z - on[2]) < (this.grip ? 0.7 : 0.5) && own.under < 0.3, grip = raft.world(this.grip ?? on), to = [raft.middle[0] - this.at[0], raft.middle[2] - this.at[2]], pushes = far > 1e-6 && dx * to[0] + dz * to[1] > 0, away = far > 1e-6 && !pushes;
    if (!near || away || !(this.grip || pushes)) return void (this.grip = null);
    this.grip ??= on;
    own.at = at3(this.at);
    const now = OwnHang$.Step(n, own, at3(grip), at3(raft.middle), true, this.water, 0, true, true, pushes ? 1 : 0, dt);
    this.at = [own.at.x, own.at.y, own.at.z];
    if (now === 2) {
      this.grip = null;
      this.boards(raft);
    }
    return true;
  }

  leaves(way, by) {
    const { own, aboard } = this, f = own.feet;
    this.aboard = null;
    this.at = aboard.world([f.x + way[0] * by, 0, f.z + way[2] * by]);
    this.stands = false;
    this.up = 0;
  }

  decked(dt, leaps, n) {
    const { own, aboard } = this, half = aboard.half * 0.9, turned = own.yaw;
    own.yaw = turned - aboard.yaw;
    const by = OwnDeck$.Walks(n, own, Object.assign(Vector2$.fresh(), this.wish), this.runs, false, Rest$.Pace(own.pose), dt), fwd = [Math.sin((own.yaw * Math.PI) / 180), 0, Math.cos((own.yaw * Math.PI) / 180)];
    own.yaw = turned;
    own.feet = at3([own.feet.x + by.x, own.feet.y, own.feet.z + by.z]);
    const slope = aboard.down(), now = OwnDeck$.Slides(n, own, at3(slope), half, aboard.long, true, dt);
    this.slidingDown = now === 1;
    if (now === 2) {
      this.leaves(slope, 0.9 / Math.hypot(slope[0], slope[2]));
      return;
    }
    if (leaps) {
      const to = [own.feet.x + fwd[0] * 0.7, 0, own.feet.z + fwd[2] * 0.7];
      if (Math.abs(to[0]) > half || Math.abs(to[2]) > aboard.long * 0.42) {
        const out = aboard.along(fwd);
        this.leaves(fwd, 0.9);
        this.stands = false;
        own.leapt = true;
        if (OwnDive$.DeepEnough((d) => this.water - this.floor(this.at[0] + out[0] * d, this.at[2] + out[2] * d, this.at[1] + 0.1))) {
          OwnDive$.Begins(n, own, at3([0, 0, 0]), at3(out));
        } else {
          this.up = n.jumpSpeed;
          own.fly = at3(out.map((v) => v * n.jumpsOffPace));
        }
        return;
      }
    }
    OwnDeck$.Keeps(own, half, aboard.long, 0);
    this.at = aboard.world([own.feet.x, 0, own.feet.z]);
  }

  dives(dx, dz, n) {
    const far = Math.hypot(dx, dz), [x, y, z] = this.at;
    if (!OwnDive$.OffLand(n, this.looks, far > 1e-6) || !OwnDive$.DeepEnough((d) => this.water - this.floor(x + (dx / far) * d, z + (dz / far) * d, y + 0.1))) return false;
    OwnDive$.Begins(n, this.own, at3([0, 0, 0]), at3([dx, 0, dz]));
    return true;
  }

  dived(dt, n) {
    const { own } = this;
    own.at = at3(this.at);
    this.wetNow = OwnDive$.Falls(n, own, this.water, dt);
    OwnDive$.Glides(n, own, this.water, this.floor(own.at.x, own.at.z, own.at.y + Eye - 0.05), dt);
    this.at = [own.at.x, own.at.y, own.at.z];
    Object.assign(this, { stands: !own.diving && !own.swimming, swims: !own.diving && own.swimming, up: 0 });
    this.lasts();
  }

  deep(n, dt) {
    const { own } = this, [x, y, z] = this.at, ground = this.floor(x, z, y + 0.1);
    Object.assign(own, { at: at3(this.at), rise: this.up, inAir: !this.stands && !this.swims, swimming: this.swims });
    const now = OwnSwim$.Judges(n, own, this.water, ground, true, dt);
    if (now === Swims || now === FellIn) Object.assign(this, { swims: true, stands: false, up: 0 }), (own.floatAt = this.water), (this.at[1] = this.water + n.headAboveWater - own.under - n.eyesHigh);
    else if (now === Stands) Object.assign(this, { swims: false, stands: true, at: [x, Math.max(ground, y), z] });
    if (!this.swims) OwnSwim$.Dry(own, this.water, dt);
    return ground;
  }

  swum(dt, dx, dz, leaps, n) {
    const { own } = this, [x0, , z0] = this.at, far = Math.hypot(dx, dz);
    if (this.raft && this.hangs(dt, dx, dz, far, n)) return;
    if (far) this.slides(dx, dz, n.stepUp);
    const held = far && (leaps || Math.hypot(this.at[0] - x0, this.at[2] - z0) < far * 0.2);
    if (this.stride.Hauls(!!held, leaps ? 1 : dt) && this.climbs(dx, dz)) return;
    const [x, , z] = this.at, ground = this.deep(n, dt);
    if (!this.swims) return;
    own.at = at3([x, this.at[1], z]);
    const forward = far ? 1 : 0, eye = OwnSwim$.Sinks(n, own, this.looks, forward, this.water, this.water - ground, false, -1, dt);
    if (own.under > OwnSwim$.Dived) OwnSwim$.RoofAt(own, this.solid.under(x, z, eye, eye + 3) - eye);
    OwnSwim$.Settles(n, own, at3([dx, 0, dz]), this.looks, forward, dt);
    this.at = [own.at.x, own.at.y, own.at.z];
  }

  lasts() {
    if (this.stands) this.kept = [...this.at];
    if (!Number.isFinite(this.at[0] + this.at[1] + this.at[2]) || this.at[1] < this.water - 8) this.back(this.kept ?? this.home);
  }

  back(to = this.home) {
    this.aboard = null;
    this.own.diving = false;
    this.at = [...to];
    this.stride.Settled();
    this.own.pace = at3([0, 0, 0]);
    this.up = 0;
    this.stands = true;
    this.swims = false;
  }
}

const Out = ClimbLine$.FeetOut, flat = ([ax, , az], [bx, , bz]) => {
  const x = bx - ax, z = bz - az, far = Math.hypot(x, z) || 1;
  return [x / far, 0, z / far];
};
const lineOf = ({ stand, foot, head, top }) => {
  const f = flat(head, top), out = ([x, y, z]) => at3([x + f[0] * Out, y, z + f[2] * Out]);
  return ClimbLine$.make(out(foot), out(head), at3(f), 0.5, at3(stand), at3(top));
};

export class Ladder {
  constructor(ladder, down) {
    this.walk = LadderWalk$.fresh();
    this.line = lineOf(ladder);
    this.walk.TakesHold(this.line, down ? 1000 : 0, down);
    this.ladder = ladder;
  }

  static met(ladders, body, dx, dz) {
    const far = Math.hypot(dx, dz), [x, y, z] = body.at;
    if (far < 1e-6) return null;
    const toward = (a, b, r) => Math.hypot(a[0] - x, a[2] - z) < r && ((b[0] - x) * dx + (b[2] - z) * dz) / far > 0.35 * Math.hypot(b[0] - x, b[2] - z);
    for (const l of ladders ?? []) {
      if (body.stands && Math.abs(y - l.stand[1]) < 0.7 && toward(l.stand, l.foot, 0.75)) return new Ladder(l, false);
      if (body.swims && Math.abs(l.foot[1] - body.water) < 1 && Math.hypot(l.foot[0] - x, l.foot[2] - z) < 0.9) return new Ladder(l, false);
      if (body.stands && Math.abs(y - l.top[1]) < 0.5 && toward(l.top, l.head, 0.6)) return new Ladder(l, true);
    }
    return null;
  }

  step(dt, ahead, body, pitch = 0) {
    this.walk.pace = OneBody$.Ladders(Body.felt);
    const how = this.walk.Climbs(ahead, (-pitch * 180) / Math.PI, 0, false, dt), to = this.walk.Onto(how);
    if (how !== 0) {
      body.set(to.x, to.y + 0.2, to.z);
      return true;
    }
    body.at = [to.x, to.y, to.z];
    Object.assign(body, { up: 0, stands: true, swims: false });
    return false;
  }
}
