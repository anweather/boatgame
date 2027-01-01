// What hands find on the quay of the White Salt City (ports.js asks for this once somebody is on the way). The long saw, the thing between two there: one at each grip, a pull each, and a slab of rose salt comes off the block; carried to the palm-wood frame by the causeway and set before its flame it glows there in the colours of both, and stays for whoever comes by the same link; one alone pushes the blade back between two pulls. A tub of brine: a dry palm frond stood in it comes out white with grown salt, and stands at the raft's bow on every sea after. A handful of salt: thrown into the fire it makes the flame leap up yellow. And whoever has waded in the brine is white to the knee, and stays so. What may be done is the rules' (SaltSaw.cs); how one is shown a thing and walks to it is the small furnace's (cone.js).
import { rimmed } from './screen.js';
import { Says } from './says.js';
import { Furnace } from './cone.js';
import { SaltSaw$ } from './crew.js';
import { dyeOf } from './dyes.js';
import { Who } from './friends.js';
import { Glows, shapeOf } from './horizon.js';
import { Arms } from './arms.js';
import { LongMast } from './longmast.js';
import { Basket, Block, Fire, Frame, Grips, Heap, standsAt, Tub } from './saltspots.js';
import { boxed, heaped, moved as laidAt, rod, Shapes } from './shapes.js';
import { frond, stoodAt } from './whitebough.js';

export const Slab = 1, Frond = 2, Bough = 3, Handful = 4;
const Most = 10, Across = 5, Shows = 26, Calls = 60, Near = 12, Aboard = 4.8, Seen = 85, Walks = 28, Cheers = 7, Flares = 2.4, Edge = [[195, 62, 286, 84.6], [236, 80, 245, 131]], High = 1.6, ClimbsFor = 0.9, Low = 0.6, Ledge = 1.4, EdgeStand = 62.9;
const Hall = { x: 231, z: [63.6, 75.6], door: 69.8 };
const Rose = [0.93, 0.55, 0.5], Deep = [0.82, 0.36, 0.33], Pale = [1, 0.98, 0.96], Palm = [0.36, 0.26, 0.16], Steel = [0.5, 0.52, 0.55], Stone = [0.8, 0.77, 0.72], Brine = [0.86, 0.45, 0.5], Iron = [0.1, 0.1, 0.11], Straw = [0.6, 0.46, 0.22], Ember = [1.8, 0.7, 0.16], Yellow = [3.4, 2.5, 0.3];
const Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]), BlockHalf = [0.62, 0.45, 0.72], SlabHalf = [0.27, 0.22, 0.05];
const xy = ([x, z]) => ({ x, y: z }), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), colour = (c) => c.map((x) => (x / 255) ** 2.2), mixed = (a, b, k) => a.map((v, i) => v + (b[i] - v) * k), inside = (n, a, b) => Math.max(a, Math.min(b, n));
const oneFlame = (tint) => [rod([0, 0, 0], [0.1, 0.35, 0], 0.7, tint, { to: 1 }), rod([0.1, 0.35, 0], [-0.1, 0.7, 0.1], 1, tint, { to: 0.55 }), rod([-0.1, 0.7, 0.1], [0.15, 1, 0], 0.55, tint, { to: 0.03 })];
const flameOf = (tint) => [[0, 0, 1], [1.1, 0.4, 0.7], [-0.9, 0.8, 0.6]].flatMap(([x, z, k]) => laidAt(oneFlame(tint), [k, 0, 0, 0, 0, k, 0, 0, 0, 0, k, 0, x, 0, z, 1]));
const Slot = (i) => [Frame[0] + ((i % Across) - 2) * 0.72, 0.66 + Math.floor(i / Across) * 0.62, Frame[1]];

const Stands = [[Tub, 1.15], [Block, 1.35], [Fire, 1], [Heap, 1.15]];
export function pastThings([x, z], to) {
  const by = [to[0] - x, to[1] - z], l = Math.hypot(...by) || 1, f = by.map((v) => v / l);
  for (const [[a, b], wide] of Stands) {
    const on = (a - x) * f[0] + (b - z) * f[1], off = (a - x) * f[1] - (b - z) * f[0];
    if (on < 0 || on > l - 0.2 || Math.abs(off) >= wide || Math.hypot(to[0] - a, to[1] - b) < wide + 0.6) continue;
    const s = off > 0 ? -1 : 1;
    return [a + f[1] * s * (wide + 0.5) + f[0] * 0.3, b - f[0] * s * (wide + 0.5) + f[1] * 0.3];
  }
  return to;
}

export function wayTo([x, z], to) {
  const strip = z < Hall.z[0] && x < Hall.x, inHall = !strip && x < Hall.x && z < Hall.z[1], goal = to[0] < Hall.x && to[1] < Hall.z[0] ? 'strip' : 'quay';
  if (inHall) return Math.abs(z - Hall.door) > 0.9 && x < Hall.x - 1 ? [x, Hall.door] : [Hall.x + 1.6, Hall.door];
  if (strip && goal === 'quay') return [Hall.x + 1.4, EdgeStand];
  if (!strip && goal === 'strip' && x > Hall.x) return z > EdgeStand + 0.8 ? [Math.max(x, Hall.x + 1.2), EdgeStand] : to;
  return to;
}

export class Quay extends Furnace {
  constructor(voyage, place) {
    super(voyage, place);
    Object.assign(this, { stones: undefined, saws: true, spot: Frame, has: 0, end: 0, blade: 1, to: 1, pulls: 0, queue: 0, cut: 0, cuts: 0, waited: 0, thrown: 0, flare: 0, dip: 0, flying: [] });
  }

  finds(_, __, ___, ____, _____, ______, _______, ________, salt = [], salts = 0) {
    if (salts < this.round) return;
    const fresh = salts > this.round && this.round > 0;
    Object.assign(this, { hung: salt.slice(-Most), round: salts });
    if (fresh && this.sawed && this.clock - this.sawed < 60) this.did();
  }

  did() {
    Object.assign(this, { cheer: Cheers, spot: Frame });
  }

  get held() {
    return this.has > 0 || this.end > 0;
  }

  get busy() {
    return this.held || this.cheer > 0;
  }

  get white() {
    return this.voyage.ways.white;
  }

  tells() {
    return [this.has, this.end, this.pulls, Math.round(this.cut * 100), this.cuts, this.thrown];
  }

  hears() {
    this.mates = [];
    for (const f of this.voyage.page.together.friends.values()) {
      const said = f.said?.salt;
      if (!said || !f.at || f.said.on) continue;
      const [has, end, pulls, cut, cuts, thrown] = said, was = this.heardOf.get(f.said.me);
      if (was && pulls > was.pulls && end) this.moves(SaltSaw$.Side(end), false);
      if (was && thrown > was.thrown) this.throwsFrom([f.at[0], f.at[1] + 1.3, f.at[2]]);
      if (cuts > this.cuts) {
        Object.assign(this, { cuts, cut: cut / 100 });
        if (this.end) this.leavesSaw(f.said.who);
      } else if (cuts === this.cuts) this.cut = Math.max(this.cut, cut / 100);
      this.heardOf.set(f.said.me, { pulls, thrown });
      this.mates.push({ f, has, end });
    }
    if (this.end && this.mates.some((m) => m.end === this.end && m.f.said.me < this.voyage.me)) this.leavesSaw();
  }

  get mateAtTheSaw() {
    return this.mates.find((m) => m.end && m.end !== this.end) ?? null;
  }

  moves(to, pushed) {
    Object.assign(this, { to, pushed });
    this.voyage.morning?.noise('hauls');
  }

  leavesSaw(sawedWith) {
    if (sawedWith !== undefined) this.sawed = this.clock;
    this.sets({ end: 0, queue: 0, waited: 0, mine: false });
  }

  step(dt) {
    this.clock += dt;
    this.listens();
    this.hears();
    this.saw(dt);
    this.dips(dt);
    this.goes(dt);
    const { body } = this.place, { voyage: v } = this, afoot = !v.on && body.stands !== undefined;
    if (this.has && this.has !== Bough && this.has !== Frond && (!afoot || body.swims)) this.lets();
    this.climbsOut(dt);
    if (afoot) this.keepsOff(body);
    this.wades(afoot, body);
    this.cheers(dt);
    this.signs(afoot);
    this.flying = this.flying.filter((s) => {
      s.since += dt;
      if (s.since < s.for) return true;
      this.flare = Flares;
      return false;
    });
    this.flare = Math.max(0, this.flare - dt);
    if (this.has === Bough && v.on === 'raft' && !v.climb) this.fastens();
  }

  saw(dt) {
    const was = this.blade;
    this.blade = SaltSaw$.Goes(this.blade, this.to, dt, !!this.pushed);
    if (!this.end) return;
    if (this.voyage.on || far(this.at, Grips[this.end - 1]) > SaltSaw$.LetsGo) return this.leavesSaw();
    if (this.blade !== this.to) return;
    if (was !== this.blade && this.mine) {
      this.mine = false;
      this.cut = SaltSaw$.Cut(this.cut);
      this.voyage.told_ = -9;
      if (this.cut >= 1) return this.comesOff();
    }
    if (!this.queue) return;
    if (SaltSaw$.MayPull(this.blade, this.end)) {
      this.queue--;
      this.waited = 0;
      this.mine = true;
      this.pulls++;
      this.moves(SaltSaw$.Side(this.end), false);
      this.voyage.told_ = -9;
      return;
    }
    this.waited += dt;
    if (!SaltSaw$.Pushes(!!this.mateAtTheSaw, this.waited)) return;
    this.waited = 0;
    this.moves(-SaltSaw$.Side(this.end), true);
  }

  comesOff() {
    const made = this.mateAtTheSaw?.f.said.who ?? -1;
    this.sets({ has: Slab, end: 0, queue: 0, cut: 0, cuts: this.cuts + 1, made, mine: false });
    this.voyage.morning?.noise('falls');
  }

  dips(dt) {
    if (this.has !== Frond || !this.dip) return;
    if (this.voyage.on || far(this.at, Tub) > SaltSaw$.LetsGo) return void (this.dip = 0);
    this.dip += dt;
    if (this.dip < SaltSaw$.Dips) return;
    this.dip = 0;
    this.sets({ has: Bough });
    this.voyage.morning?.noise('goes in');
    this.voyage.says(Says.sails.boughSalted, 5, 'bough');
  }

  wades(afoot, body) {
    const { ways } = this.voyage, [x, y, z] = body.at, ground = this.place.town.heightAt(x, z);
    if (ways.knees || !afoot || z < 132 || y > SaltSaw$.KneeDeep || ground > SaltSaw$.KneeDeep) return;
    ways.knees = true;
    this.voyage.told_ = -9;
    this.voyage.says(Says.sails.saltKnees, 6, 'knees');
  }

  high(x, z, up = 0) {
    const on = Edge.some(([x0, z0, x1, z1]) => x > x0 && x < x1 && z > z0 && z < z1);
    return (on ? High : LongMast.prototype.high.call(this, x, z)) + up;
  }

  keepsOff(body) {
    for (const [[x, z], a, b] of [[Block, BlockHalf[0] + 0.3, BlockHalf[2] + 0.3], [Tub, 0.85, 0.85], [Fire, 0.7, 0.7]]) {
      const dx = this.at[0] - x, dz = this.at[1] - z, ox = a - Math.abs(dx), oz = b - Math.abs(dz);
      if (ox <= 0 || oz <= 0) continue;
      if (ox < oz) body.move(Math.sign(dx || 1) * Math.min(0.08, ox), 0);
      else body.move(0, Math.sign(dz || 1) * Math.min(0.08, oz));
    }
  }

  climbsOut(dt) {
    const { voyage: v } = this, { body } = this.place, sea = v.on === 'sea', [x, z] = sea ? v.frame.here(...v.sea) : this.at, wet = sea || (!v.on && (body.swims || (body.at[1] < (z < 62 ? Ledge : Low) && z < 130))), to = wet ? Edge.map(([x0, z0, x1, z1]) => [inside(x, x0 + 1.4, x1 - 1.4), inside(z, z0 + 1.4, z1 - 1.4)]).find((p) => far(p, [x, z]) < 3) : null;
    this.clings = to ? (this.clings ?? 0) + dt : 0;
    if (this.clings < ClimbsFor) return;
    this.clings = 0;
    const from = sea ? v.feet() : [...body.at];
    body.set(to[0], undefined, to[1]);
    if (sea) v.leaves(from);
    else v.page.lands(from);
  }

  goes(dt) {
    const { voyage: v } = this;
    if (this.cheer > Cheers - 4) this.looksAt(dt, Frame, 1);
    else if (this.end && !this.walking) this.looksAt(dt, Block, 0.75);
    else if (this.dip) this.looksAt(dt, Tub, 1);
    else if (this.clock - (this.fastened ?? -9) < 3.5 && this.voyage.pose) this.looksAt(dt * 2, [this.voyage.pose.at[0], this.voyage.pose.at[2]], this.voyage.pose.at[1] + 1.2 - this.high(this.voyage.pose.at[0], this.voyage.pose.at[2]));
    else if (this.flying.length || this.flare > 1) this.looksAt(dt * 2, Fire, 1.2);
    if (!this.walking) return;
    this.walking -= v.paced(dt);
    const { wants } = this, there = wants && this.near(wants);
    if (this.walking <= 0 || v.on || v.ownWay || !wants || there || wants.does !== this.walksFor) {
      v.walksOn(false);
      this.walking = 0;
      if (there && wants.does === this.walksFor && !v.on && !v.ownWay) this[wants.does]?.();
      return;
    }
    this.walksRound(dt, pastThings(this.at, wayTo(this.at, wants.stands ?? wants.at)));
  }

  get rafts() {
    const { voyage: v } = this;
    return v.touched && v.pose && !this.white.has(v.raft) ? [v.pose.at[0], v.pose.at[2]] : null;
  }

  sawAt(end) {
    return { at: Grips[end - 1], stands: standsAt(end), does: end === 1 ? 'takesLeft' : 'takesRight', mark: 'saws', up: 0.95 };
  }

  get wants() {
    const raft = this.rafts, { at } = this;
    if (this.end) return { at: Block, does: 'pullsIt', mark: 'saws', up: 0.6 };
    if (this.has === Slab) return { at: [Frame[0], Frame[1] - 0.5], does: 'hangs', mark: 'hangs', up: 1.5 };
    if (this.has === Handful) return { at: Fire, does: 'throws', mark: 'throws', up: 1.4 };
    if (this.has === Frond) return this.dip ? null : { at: Tub, does: 'puts', mark: 'dips', up: 1.1 };
    if (this.has === Bough) return raft ? { at: raft, stands: [inside(raft[0], 198, 284), EdgeStand], does: 'fastens', mark: 'aboard', up: 1.8 } : null;
    const taken = this.mates.map((m) => m.end), free = [1, 2].filter((e) => !taken.includes(e)).map((e) => this.sawAt(e)).sort((a, b) => far(at, a.stands) - far(at, b.stands))[0], all = [{ at: Heap, does: 'takesSalt', mark: 'stone', up: 0.6, shows: Near }];
    if (free) all.push({ ...free, shows: taken.some(Boolean) ? Calls : Shows, less: taken.some(Boolean) ? 20 : 0 });
    if (raft && !this.mates.some((m) => m.has === Frond || m.has === Bough)) all.push({ at: Basket, stands: [Basket[0] + 1.1, Basket[1] + 1], does: 'takesFrond', mark: 'frond', up: 1.1, shows: Near });
    return all.map((w) => ({ ...w, far: far(at, w.at) })).filter((w) => this.isOnTheWay(w) || w.far < (this.tried.has(w.does) && !w.less ? 5 : w.shows)).sort((a, b) => this.isOnTheWay(b) - this.isOnTheWay(a) || a.far - (a.less ?? 0) + this.behind(a) - b.far + (b.less ?? 0) - this.behind(b))[0] ?? null;
  }

  near({ at, does }) {
    const off = far(this.at, at);
    if (does === 'pullsIt') return true;
    if (does === 'throws') return off < SaltSaw$.Throws;
    if (does === 'fastens') return off < Aboard;
    return SaltSaw$.Reaches(xy(this.at), xy(at));
  }

  signs(afoot) {
    super.signs(afoot);
    const { wants } = this;
    if (!afoot || this.signAt || wants?.mark !== 'saws' || this.end || !this.mates.some((m) => m.end)) return;
    this.signAt = rimmed(this.turnsRight(wants.at), innerHeight * 0.58);
    this.showing = true;
    this.ring.on(this.signAt, 'saws');
  }

  walksToTheSaw() {
    const free = [1, 2].filter((e) => !this.mates.some((m) => m.end === e)).map((e) => this.sawAt(e)).sort((a, b) => far(this.at, a.stands) - far(this.at, b.stands))[0];
    if (free) Object.assign(this, { walking: Walks, walksFor: free.does });
  }

  takesEnd(end) {
    if (this.mates.some((m) => m.end === end)) return false;
    this.tried.add(end === 1 ? 'takesLeft' : 'takesRight');
    this.sets({ end, queue: SaltSaw$.Pulls, waited: 0 });
    this.voyage.morning?.noise('takes');
    return true;
  }

  takesLeft() {
    return this.takesEnd(1);
  }

  takesRight() {
    return this.takesEnd(2);
  }

  pullsIt() {
    this.queue = SaltSaw$.Pulls;
    return true;
  }

  takesFrond() {
    return this.takes_(Frond, 'takesFrond');
  }

  takesSalt() {
    return this.takes_(Handful, 'takesSalt');
  }

  puts() {
    this.dip = 0.001;
    this.voyage.morning?.noise('goes in');
    return true;
  }

  fastens() {
    this.white.add(this.voyage.raft);
    this.sets({ has: 0 });
    this.fastened = this.clock;
    this.voyage.says(Says.sails.boughAboard, 6, 'bow');
    this.voyage.morning?.noise('goes in');
    return true;
  }

  throws() {
    this.throwsFrom([this.at[0], this.place.body.at[1] + 1.3, this.at[1]]);
    this.sets({ has: 0, thrown: this.thrown + 1 });
    this.voyage.morning?.noise('falls');
    return true;
  }

  throwsFrom(from) {
    this.flying.push({ from, since: 0, for: 0.35 + far([from[0], from[2]], Fire) / 9 });
  }

  lets() {
    if (this.end) return this.leavesSaw(), true;
    if (!this.has || this.dip) return false;
    this.sets({ has: 0 });
    this.voyage.morning?.noise('falls');
    return true;
  }

  hangs() {
    const slab = [this.voyage.page.state.who, this.made ?? -1, 4];
    globalThis.partyLine?.leaves?.(slab);
    Object.assign(this, { hung: [...this.hung, slab].slice(-Most), round: this.round + 1 });
    this.sets({ has: 0 });
    this.did();
    this.voyage.morning?.noise('goes in');
    return true;
  }

  gripAt(end) {
    return [Grips[end - 1][0] + this.blade * 0.42, this.sawHigh + 0.05, Grips[end - 1][1]];
  }

  get sawHigh() {
    return this.high(...Block) + 0.12 + BlockHalf[1] * 2 * (1 - this.cut * 0.92);
  }

  hands() {
    for (const { f, has, end } of this.mates) {
      const { yaw } = f.figure, s = Math.sin(yaw), c = Math.cos(yaw), at = f.at;
      if (end) {
        const [x, y, z] = this.gripAt(end);
        f.figure.reaches = [[x, y + 0.08, z], [x, y - 0.08, z]];
      } else if (has) f.figure.reaches = [[at[0] + s * 0.42 - c * 0.12, at[1] + 1.12, at[2] + c * 0.42 + s * 0.12], [at[0] + s * 0.42 + c * 0.12, at[1] + 1.12, at[2] + c * 0.42 - s * 0.12]];
    }
  }

  slabLaid([x, y, z], [one, two], half = SlabHalf) {
    const own = one >= 0 ? mixed(Rose, dyeOf(one), 0.34) : Rose, other = two >= 0 ? mixed(Rose, dyeOf(two), 0.34) : own;
    return [boxed([x - half[0] / 2, y, z], [half[0] / 2, half[1], half[2]], own), boxed([x + half[0] / 2, y, z], [half[0] / 2, half[1], half[2]], other)];
  }

  standsStill() {
    const y = this.high(...Block), all = [], [bx, bz] = Block, legs = [[-0.5, -0.5], [0.5, -0.5], [-0.5, 0.5], [0.5, 0.5]];
    all.push(boxed([bx, y + 0.12 + BlockHalf[1], bz + 0.12], [BlockHalf[0], BlockHalf[1], BlockHalf[2] - 0.12], Rose), boxed([bx - 0.2, y + 0.12 + BlockHalf[1] * 2.02, bz + 0.25], [0.3, 0.03, 0.4], Pale), boxed([bx, y + 0.05, bz], [0.75, 0.07, 0.85], Palm));
    for (const [a, b] of [[-0.9, -0.95], [0.75, -0.9], [0.1, -1.05]]) all.push(heaped([bx + a, y, bz + b], 0.3, 0.14, Pale));
    const t = this.high(...Tub), [tx, tz] = Tub;
    all.push(rod([tx, t - 0.05, tz], [tx, t + 0.62, tz], 0.6, Stone, { to: 0.68, sides: 12 }), rod([tx, t + 0.62, tz], [tx, t + 0.63, tz], 0.58, Brine, { sides: 12 }), rod([tx - 0.62, t + 0.62, tz], [tx - 0.62, t + 0.66, tz], 0.12, Pale));
    const b = this.high(...Basket), [kx, kz] = Basket;
    all.push(rod([kx, b, kz], [kx, b + 0.55, kz], 0.26, Straw, { to: 0.34, sides: 10 }));
    for (const [q, yaw] of [[-0.12, 0.4], [0.1, 2.2], [0, 4]]) all.push(...laidAt(frond(0), stoodAt([kx + q, b + 0.2, kz + q], yaw)));
    all.push(...laidAt(frond(1), stoodAt([tx - 0.28, t + 0.3, tz + 0.22], 2.6)), boxed([bx, y + 0.12 + BlockHalf[1], Grips[0][1] - 0.085], [0.62, 0.45, 0.06], Rose));
    const h = this.high(...Heap), [hx, hz] = Heap;
    all.push(heaped([hx, h, hz], 0.8, 0.75, Pale), rod([hx + 0.3, h + 0.3, hz - 0.3], [hx + 0.75, h + 1.15, hz - 0.65], 0.03, Palm));
    const f = this.high(...Fire), [fx, fz] = Fire;
    all.push(rod([fx, f + 0.55, fz], [fx, f + 0.85, fz], 0.26, Iron, { to: 0.5, sides: 10 }), rod([fx, f + 0.82, fz], [fx, f + 0.87, fz], 0.42, Ember, { sides: 8 }), ...legs.slice(0, 3).map(([p, q]) => rod([fx + p * 0.75, f, fz + q * 0.75], [fx + p * 0.4, f + 0.65, fz + q * 0.4], 0.03, Iron)));
    const p = this.high(...Frame), [x, z] = Frame, wide = Across * 0.36 + 0.1;
    for (const q of [-wide, wide]) all.push(boxed([x + q, p + 0.85, z], [0.06, 0.9, 0.09], Palm));
    for (const q of [0.38, 1.0, 1.64]) all.push(boxed([x, p + q, z], [wide, 0.035, 0.1], Palm));
    [[-1, -1], ...this.hung].slice(-Most).forEach((who, i) => {
      const [a, up, c] = Slot(i);
      all.push(...this.slabLaid([a, p + up, c], who));
    });
    return all;
  }

  shaped(gl, eye) {
    const limbs = [], glows = [], put = (a, b, wide, tint, even = 1, ball = false) => limbs.push([a, b, wide, tint, even, ball]), round = ([x, y, z], r, tint) => put([x, y - r, z], [x, y + r, z], r, tint, 1, true), close = far([eye[0], eye[2]], Block) < Seen, lights = Math.max(0, Math.min(1.2, this.lit ?? 0)), moved = [], pieces = (this.pieces ??= { still: new Shapes(gl), dry: new Shapes(gl).lays(frond(0)), white: new Shapes(gl).lays(frond(1)), blade: new Shapes(gl).lays([boxed([0, 0.05, 0], [1.72, 0.08, 0.01], Steel), ...Array.from({ length: 22 }, (_, i) => heaped([-1.4 + i * 0.133, -0.03, 0], 0.066, -0.07, Steel, { deep: 0.008 })), ...[-1, 1].map((q) => rod([q * 1.75, -0.16, 0], [q * 1.75, 0.24, 0], 0.035, Palm))]), flame: new Shapes(gl).lays(flameOf(Ember)), leap: new Shapes(gl).lays(flameOf(Yellow)), crack: new Shapes(gl).lays([boxed([0, 0, 0], [0.625, 1, 0.022], Deep)]) });
    const key = `${this.hung}`;
    if (this.stoodKey !== key) {
      this.stoodKey = key;
      pieces.still.lays(this.standsStill());
    }
    const at = ([x, y, z], yaw = 0) => stoodAt([x, y, z], yaw), tubs = (yaw = 0) => [Tub[0] + 0.05, this.high(...Tub) + 0.42 + yaw, Tub[1]];
    if (close) {
      const y = this.high(...Block), top = y + 0.12 + BlockHalf[1] * 2, deep = Math.max(0.004, this.cut) * BlockHalf[1], z = Grips[0][1];
      moved.push([pieces.still, null]);
      const crack = at([Block[0], top - deep, z]);
      crack[5] = deep;
      if (this.cut > 0) moved.push([pieces.crack, crack]);
      moved.push([pieces.blade, at([Block[0] + this.blade * 0.42, this.sawHigh, z])]);
      if (this.blade !== this.to && !this.pushed) for (let i = 0; i < 4; i++) {
        const falls = (this.clock * 1.7 + i * 0.27) % 1, side = i % 2 ? 1 : -1;
        round([Block[0] + side * (0.64 + falls * 0.16), top - this.cut * BlockHalf[1] * 2 - falls * falls * 0.7, z + (i - 1.5) * 0.03], 0.022, Pale);
      }
      if (this.cut > 0) glows.push([Block[0], top - deep, z - 0.2, 0.3 + 0.2 * this.cut, ...Rose.map((v) => v * this.cut * (0.7 + lights))]);
      if (this.dip) moved.push([this.dip > SaltSaw$.Dips * 0.45 ? pieces.white : pieces.dry, at(tubs(), 0.5)]);
      const f = this.high(...Fire) + 0.9, leaps = this.flare > 0 ? Math.sin((Math.PI * Math.min(this.flare, Flares * 0.8)) / (Flares * 0.8)) : 0, licks = 0.1 * Math.sin(this.clock * 9), tint = mixed(Ember, Yellow, leaps), flame = leaps > 0.12 ? pieces.leap : pieces.flame;
      const burns = at([Fire[0], f, Fire[1]], this.clock * 1.3), wide = 0.13 + 0.14 * leaps;
      for (const i of [0, 2, 8, 10]) burns[i] *= wide;
      burns[5] = 0.42 + licks + 1.6 * leaps;
      moved.push([flame, burns]);
      glows.push([Fire[0], f + 0.3 + leaps * 0.7, Fire[1], 0.5 + 1.3 * leaps, ...tint.map((v) => v * (0.7 + 1.6 * leaps))]);
      [[-1, -1], ...this.hung].slice(-Most).forEach(([a, b], i) => {
        const [x, up, w] = Slot(i), own = a >= 0 ? dyeOf(a) : Rose, other = b >= 0 ? dyeOf(b) : own;
        glows.push([x, this.high(...Frame) + up, w - 0.12, 0.32, ...mixed(Rose, mixed(own, other, 0.5), 0.35).map((v) => v * (0.25 + 2 * lights))]);
      });
    }
    for (const { from, since, for: lasts } of this.flying) {
      const u = since / lasts, to = [Fire[0], this.high(...Fire) + 0.95, Fire[1]];
      for (const q of [0, 0.05, 0.1]) {
        const k = Math.max(0, u - q);
        round(from.map((v, i) => v + (to[i] - v) * k + (i === 1 ? 1.6 * k * (1 - k) : q * 0.6)), 0.045, Pale);
      }
    }
    const holds = (p, yaw, has, tints) => {
      const s = Math.sin(yaw), c = Math.cos(yaw);
      if (has === Slab) {
        moved.push([(pieces[`slab ${tints}`] ??= new Shapes(gl).lays(this.slabLaid([0, 0, 0], tints))), at([p[0] + s * 0.12, p[1] + 0.08, p[2] + c * 0.12], yaw)]);
        glows.push([p[0], p[1] + 0.05, p[2], 0.3, ...Rose.map((v) => v * (0.3 + lights))]);
      } else if (has === Frond || has === Bough) moved.push([has === Bough ? pieces.white : pieces.dry, stoodAt([p[0], p[1] - 0.25, p[2]], yaw, 0.35)]);
      else if (has === Handful) round([p[0], p[1] + 0.03, p[2]], 0.07, Pale);
    };
    for (const { f, has } of this.mates) if (has) holds([f.at[0] + Math.sin(f.figure.yaw) * 0.42, f.at[1] + 1.15, f.at[2] + Math.cos(f.figure.yaw) * 0.42], f.figure.yaw, has, [f.said.who, -1]);
    const arms = [], { yaw, who } = this.voyage.page.state, { skin, look } = Who[who], s = Math.sin(yaw), c = Math.cos(yaw), limb = (q, hand, along) => arms.push({ shoulder: [eye[0] + c * 0.2 * q, eye[1] - 0.3, eye[2] - s * 0.2 * q], hand, skin: colour(skin), sleeve: colour(look), along });
    if (this.end && !this.voyage.on) {
      const [x, y, z] = this.gripAt(this.end);
      for (const q of [-1, 1]) limb(q, [x, y + 0.08 * q, z], [0, 1, 0]);
    } else if (this.has && !this.dip && !this.voyage.on) {
      const p = [eye[0] + s * (this.has === Slab ? 0.8 : 0.66) + c * (this.has === Slab ? 0 : 0.2), eye[1] - (this.has === Slab ? 0.6 : 0.36), eye[2] + c * (this.has === Slab ? 0.8 : 0.66) - s * (this.has === Slab ? 0 : 0.2)];
      holds(p, yaw, this.has, [who, this.made ?? -1]);
      if (this.has === Slab) for (const q of [-1, 1]) limb(q, [p[0] + c * 0.27 * q, p[1], p[2] - s * 0.27 * q], [0, 1, 0]);
      else limb(1, p, [0, 1, 0]);
    }
    this.arms ??= new Arms(gl);
    this.arms.shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, limbs);
    this.glows ??= new Glows(gl);
    this.glows.lays(glows);
    this.moved = moved;
    this.ends_ ??= { draw: (all, counted) => {
      this.lit = all.lit;
      for (const [shape, m] of this.moved) shape.drawAt(m, all, counted);
      this.arms.draw(all, counted);
      this.glows.draw(all, shapeOf(this.voyage, this.voyage.fov), Math.max(0.4, Math.min(1.1, all.lit)), counted);
    } };
    return this.ends_;
  }
}
