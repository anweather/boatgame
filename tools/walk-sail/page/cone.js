// What hands find at the landing of the Smoking Mountain (ports.js asks for this once somebody is on the way). The small furnace, the thing between two there: one works its bellows and another holds a pipe at its mouth, and the glass on it grows to a float in the colours of both, which is hung on the line by the steps and stays for whoever comes by the same link; one alone does both by turns. A heap of pumice on the mole: a stone, and thrown into the sea it floats. And red lamps at the mole's head: one carried back to the raft hangs from her mast and burns there on every sea after. What may be done is the rules' (SmallFurnace.cs).
import { Says } from './says.js';
import { Arms } from './arms.js';
import { SmallFurnace$ } from './crew.js';
import { dyeOf } from './dyes.js';
import { Glows, shapeOf } from './horizon.js';
import { LongMast } from './longmast.js';
import { Bellows, Fire } from './furnacespots.js';
import { glassFloat, redLamp } from './redlamp.js';
import { Vaults } from './vaultlamps.js';
import { Who } from './friends.js';

export const Walls = [[446.6, 258, 453.4, 302], [400, 300.4, 500, 306]], Pipes = [456.4, 303.6], Mouth = [457.7, 305.1], Line = [[440.6, 305.4], [446, 305.4]], Heap = [452.5, 284], Stand = [447.6, 266], Most = 10;
const Pipe = 1, Glass = 2, Lamp = 3, Stone = 4, Hook = [443.3, 304.6], Fountain = [[444.9, 321.2], [445.2, 317.6]], Shows = 46, Near = 13, Walks = 28, Cheers = 7, Pumped = 9, Aboard = 4.6, Stones = 6, Follows = 3.2, Leaves = 5, Turns = [0, 0.4, -0.4, 0.8, -0.8, 1.2, -1.2, 1.6, -1.6, 2.2, -2.2, 3.1], Lasts = 150, Seen = 80, Lies = 8, Sees = 3, Beckons = 24, InSight = 0.8, Behind = 60, Shop = 6.5, Root = 300.5;
const Lava = [0.075, 0.062, 0.058], Pale = [0.4, 0.37, 0.33], Wood = [0.26, 0.16, 0.09], Rope = [0.42, 0.33, 0.2], Iron = [0.1, 0.1, 0.11], Skin = [0.3, 0.17, 0.09], Hot = [1, 0.36, 0.07], Ruby = [0.75, 0.06, 0.03], Pumice = [0.52, 0.49, 0.45], Amber = [2.2, 1.15, 0.38];
const ClimbsFrom = 1.4, Low = 0.8, MoleHigh = 1.5, Round = 1.7, ClimbsFor = 0.9;
const Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
const xy = ([x, z]) => ({ x, y: z }), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), colour = (c) => c.map((x) => (x / 255) ** 2.2), mixed = (a, b, k) => a.map((v, i) => v + (b[i] - v) * k);

export const berthed = ([x, z]) => Walls.some(([x0, z0, x1, z1]) => Math.hypot(Math.max(x0 - x, 0, x - x1), Math.max(z0 - z, 0, z - z1)) < Lies);

export function by([x, z], to) {
  const [ashore, there] = [z > Root, to[1] > Root];
  if (ashore === there || (!ashore && Math.abs(x - 450) > 5)) return to;
  if (ashore) return Math.abs(x - 450) > 1.6 ? [450, Root + 2.4] : [450, Math.min(z - 3, Math.max(262, to[1]))];
  return Math.abs(x - 450) > 2 ? [450, z + 3] : [450, Root + 3];
}

export class Furnace extends LongMast {
  constructor(voyage, place) {
    super(voyage, place);
    Object.assign(this, { spot: Fire, hung: [], has: 0, strokes: 0, beats: 0, grown: 0, heat: SmallFurnace$.Dark, blows: false, struck: 0, heardOf: new Map(), stones: [], thrown: [0, 0, 0], clock: 0, helped: null, tried: new Set() });
  }

  finds(_, __, ___, ____, glass = [], glasses = 0) {
    if (glasses < this.round) return;
    const fresh = glasses > this.round && this.round > 0;
    Object.assign(this, { hung: glass.slice(-Most), round: glasses });
    if (fresh) this.sounds('glass', Hook, 2.5, 'goes in');
    if (fresh && this.helped && this.clock - this.helped.at < 60) this.did();
  }

  get held() {
    return this.has > 0;
  }

  get busy() {
    return this.has > 0 || this.cheer > 0;
  }

  get red() {
    return this.voyage.ways.red;
  }

  tells() {
    return [this.has, this.strokes, Math.round(this.grown * 100), ...this.thrown];
  }

  hears() {
    this.mates = [];
    for (const f of this.voyage.page.together.friends.values()) {
      const said = f.said?.fire;
      if (!said || !f.at || f.said.on) continue;
      const [has, strokes, grown, n, x, z] = said, was = this.heardOf.get(f.said.me);
      if (was && strokes > was.strokes) this.strikes(Math.min(4, strokes - was.strokes), f.said.who);
      if (was && n > was.n) this.flies([f.at[0], f.at[1] + 1.5, f.at[2]], [x / 100, z / 100]);
      this.heardOf.set(f.said.me, { strokes, n });
      this.mates.push({ f, has, grown: grown / 100, pumps: was && (strokes > was.strokes || this.clock < (was.till ?? 0)) });
      this.heardOf.get(f.said.me).till = was && strokes > was.strokes ? this.clock + 3 : (was?.till ?? 0);
    }
  }

  strikes(many, who) {
    for (let i = 0; i < many; i++) this.heat = SmallFurnace$.Struck(this.heat);
    Object.assign(this, { struck: this.clock, pumper: { who, at: this.clock } });
    if (who !== this.voyage.page.state.who) this.sounds('bellows', Bellows, 1, 'hauls');
  }

  sounds(clip, [x, z], up, other) {
    this.voyage.rings(clip, [x, this.high(x, z) + up, z], 0.75 * Math.min(1, 4 / Math.max(1, far(this.at, [x, z]))), other);
  }

  sets(what) {
    Object.assign(this, what);
    this.voyage.told_ = -9;
  }

  step(dt) {
    this.clock += dt;
    this.listens();
    this.hears();
    this.heat = SmallFurnace$.Goes(this.heat, dt);
    this.beaten(dt);
    this.goes(dt);
    const { body } = this.place, afoot = !this.voyage.on && body.stands !== undefined;
    if (this.has && this.has !== Lamp && this.has !== Glass && (!afoot || body.swims || (this.has === Pipe && far(this.at, Fire) > Shows))) this.lets();
    if ((this.heat >= SmallFurnace$.Ready && !this.beats) || (this.mates.some((m) => m.pumps) && this.heat >= SmallFurnace$.Hot)) this.blows = true;
    else if (this.heat < SmallFurnace$.Hot) this.blows = false;
    if (this.has === Pipe && afoot && SmallFurnace$.Blows(xy(this.at), xy(Mouth))) this.grows(dt);
    this.climbsOut(dt);
    if (afoot) this.keepsOff(body);
    this.cheers(dt);
    this.signs(afoot);
    this.offers(afoot);
    this.stones = this.stones.filter((s) => (s.since += dt) < Lasts);
    if (this.voyage.on === 'raft' && !this.voyage.climb) this[{ [Lamp]: 'hangsAboard', [Glass]: 'boards' }[this.has]]?.();
  }

  high(x, z, up = 0) {
    const [x0, z0, x1, z1] = Walls[0];
    return (x > x0 && x < x1 && z > z0 && z < z1 - 2 ? MoleHigh : super.high(x, z)) + up;
  }

  keepsOff(body) {
    const by = [this.at[0] - Fire[0], this.at[1] - Fire[1]], off = Math.hypot(...by), most = Math.min(0.08, Round - off);
    if (most > 0 && off > 0.01) body.move((by[0] / off) * most, (by[1] / off) * most);
  }

  climbsOut(dt) {
    if (!this.voyage.on && far(this.at, Fountain[0]) < 1.5) {
      this.wades = (this.wades ?? 0) + dt;
      if (this.wades > ClimbsFor) {
        const from = [...this.place.body.at];
        this.wades = 0;
        this.place.body.set(Fountain[1][0], undefined, Fountain[1][1]);
        this.voyage.page.lands(from);
      }
      return;
    }
    this.wades = 0;
    const { voyage: v } = this, { body } = this.place, [x, z] = v.on === 'sea' ? v.frame.here(...v.sea) : this.at, inside = (n, a, b) => Math.max(a, Math.min(b, n)), to = !(v.on === 'sea' || (!v.on && (body.swims || body.at[1] < Low))) ? null : Walls.map(([x0, z0, x1, z1]) => [inside(x, x0 + 0.6, x1 - 0.6), inside(z, z0 + 0.6, z1 - 0.6)]).find((p) => far(p, [x, z]) < ClimbsFrom + 0.6);
    this.clings = to ? (this.clings ?? 0) + dt : 0;
    if (this.clings < ClimbsFor) return;
    this.clings = 0;
    const from = v.on === 'sea' ? v.feet() : [...body.at];
    body.set(to[0], undefined, to[1]);
    if (v.on === 'sea') v.leaves(from);
    else v.page.lands(from);
  }

  grows(dt) {
    const was = this.grown;
    this.grown = SmallFurnace$.Grows(this.grown, this.heat, dt);
    if (Math.floor(was * 20) !== Math.floor(this.grown * 20)) this.voyage.told_ = -9;
    if (this.grown < 1) return;
    this.sets({ has: Glass, grown: 0, made: this.pumper && this.pumper.who !== this.voyage.page.state.who && this.clock - this.pumper.at < Pumped ? this.pumper.who : -1 });
    this.sounds('glass', this.at, 1.5, 'goes in');
  }

  goes(dt) {
    const { voyage: v } = this;
    if (this.sees > 0 && v.pose && !v.on) this.sees -= dt, this.looksAt(dt * 1.5, [v.pose.at[0], v.pose.at[2]], 2);
    else if (this.cheer > Cheers - 4) this.looksAt(dt, Hook, 2.6);
    else if (this.follows?.for > 0) {
      this.follows.for -= dt;
      const [x, y, z] = this.stoneAt(this.follows.stone);
      this.looksAt(dt * 2, [x, z], y - this.high(x, z));
    } else if (this.has === Pipe && far(this.at, Mouth) < SmallFurnace$.AtTheMouth && !this.walking) this.looksAt(dt, Fire, 0.9);
    if (!this.walking) return;
    this.walking -= v.paced(dt);
    const wants = this.walksFor === 'boards' ? this.also : this.wants, there = wants && this.near(wants);
    if (this.walking <= 0 || v.on || v.ownWay || !wants || there || wants.does !== this.walksFor) {
      v.walksOn(false);
      this.walking = 0;
      if (there && wants.does === this.walksFor && !v.on && !v.ownWay) this[wants.does]?.();
      return;
    }
    this.walksRound(dt, by(this.at, wants.at));
  }

  looksAt(dt, to, up) {
    const { voyage: v } = this, { state } = v.page;
    if (state.look) this.lookedAt = this.clock;
    if (v.ownWay || v.on || this.clock - (this.lookedAt ?? -9) < Leaves) return;
    v.facesBy(...to, 3);
    state.pitch += (Math.max(-0.5, Math.min(0.6, Math.atan2(this.high(...to) + up - state.high - 1.6, Math.max(1.4, far(this.at, to))))) - state.pitch) * (1 - Math.exp(-dt * 3));
  }

  get rafts() {
    const { voyage: v } = this, at = v.pose && [v.pose.at[0], v.pose.at[2]];
    return v.touched && at && berthed(at) && !this.red.has(v.raft) ? at : null;
  }

  get also() {
    const { voyage: v } = this, at = this.has === Glass && !v.on && v.touched && v.pose && !v.bare && !v.ways.full(v.raft) ? [v.pose.at[0], v.pose.at[2]] : null;
    return at && berthed(at) ? { at, does: 'boards', mark: 'boards', up: 1.8 } : null;
  }

  behind(w) {
    const [x, z] = this.at, off = Math.atan2(w.at[0] - x, w.at[1] - z) - this.voyage.page.state.yaw;
    return this.near(w) || Math.cos(off) > InSight ? 0 : Behind;
  }

  isOnTheWay({ does }) {
    return this.walking > 0 && does === this.walksFor;
  }

  get wants() {
    const raft = this.rafts;
    if (this.has === Pipe) return this.blows ? { at: Mouth, does: 'blown', mark: 'blows', up: 1.1 } : { at: Bellows, does: 'pumps', mark: 'pumps', up: 1.1 };
    if (this.has === Glass) return { at: Hook, does: 'hangs', mark: 'hangs', up: 2.3 };
    if (this.has === Lamp) return raft ? { at: raft, does: 'hangsAboard', mark: 'boards', up: 1.8 } : null;
    if (this.has === Stone) return { at: this.aims(), does: 'throws', mark: 'throws', up: -1.2 };
    const { at } = this, waits = this.mates.some((m) => m.has === Pipe), pumped = this.mates.some((m) => m.pumps), all = [{ at: waits && !pumped ? Bellows : Pipes, does: waits && !pumped ? 'pumps' : 'takesPipe', mark: waits && !pumped ? 'pumps' : 'pipe', up: 1.05, shows: Shows }, { at: Heap, does: 'takesStone', mark: 'stone', up: 0.5, shows: Near }];
    if (raft) all.push({ at: Stand, does: 'takesLamp', mark: 'lamp', up: 1.1, shows: Near });
    return all.map((w) => ({ ...w, far: far(at, w.at) })).filter((w) => this.isOnTheWay(w) || w.far < (this.tried.has(w.does) ? 5 : w.shows)).sort((a, b) => this.isOnTheWay(b) - this.isOnTheWay(a) || a.far + this.behind(a) - b.far - this.behind(b))[0] ?? null;
  }

  blown() {
    return true;
  }

  near({ at, does }) {
    if (does === 'throws') return true;
    if (does === 'hangsAboard' || does === 'boards') return far(this.at, at) < Aboard || (this.walking > 0 && this.stuck > 0.3 && far(this.at, at) < Lies);
    return does === 'blown' ? SmallFurnace$.Blows(xy(this.at), xy(at)) : SmallFurnace$.Reaches(xy(this.at), xy(at));
  }

  offers(afoot) {
    const { voyage: v, also } = this, p = afoot && also && v.shownAt([also.at[0], also.up + 0.3, also.at[1]]), seen = p && p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth && p[1] > -60;
    this.alsoAt = !p ? null : seen ? [Math.max(46, Math.min(innerWidth - 46, p[0])), Math.max(84, Math.min(innerHeight - 60, p[1]))] : [this.turnsRight(also.at) ? innerWidth - 46 : 46, innerHeight / 2 + 76];
    if (this.alsoAt && this.signAt && Math.hypot(this.alsoAt[0] - this.signAt[0], this.alsoAt[1] - this.signAt[1]) < 70) this.alsoAt[1] = this.signAt[1] + 76;
    this.ring.offers(this.alsoAt, also?.mark);
  }

  signs(afoot) {
    const { voyage: v } = this, { wants } = this;
    this.signAt = null;
    if (!afoot || !wants || (!this.has && this.follows?.for > 0) || this.beats) {
      if (this.showing) this.ring.on(null);
      this.showing = false;
      return;
    }
    const { at, does, mark, up } = wants, near = this.near(wants), p = does === 'throws' ? [innerWidth / 2, innerHeight * 0.62] : v.shownAt([at[0], this.high(...at) + up, at[1]]), side = this.turnsRight(at) ? innerWidth - 46 : 46;
    const seen = p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth && p[1] > -60;
    if (!seen && !near && !this.has && !(does === 'takesPipe' && !this.tried.has(does) && !this.hung.length && wants.far < Beckons)) {
      if (this.showing) this.ring.on(null);
      this.showing = false;
      return;
    }
    this.signAt = seen ? [Math.max(46, Math.min(innerWidth - 46, p[0])), Math.max(84, Math.min(innerHeight - 60, p[1]))] : near ? [innerWidth / 2, innerHeight * 0.6] : [side, innerHeight / 2];
    this.showing = true;
    this.ring.on(this.signAt, near && does.startsWith('takes') ? (v.page.touch ? 'finger' : 'mouse') : mark);
  }

  pressed(t, mouse) {
    if (this.voyage.on) return false;
    const at = globalThis.document?.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y], { signAt, wants } = this;
    if (this.alsoAt && Math.hypot(at[0] - this.alsoAt[0], at[1] - this.alsoAt[1]) < 46) {
      if (this.near(this.also)) return this.boards();
      Object.assign(this, { walking: Walks, walksFor: 'boards' });
      return true;
    }
    if (!signAt || !wants) return false;
    const near = this.near(wants), off = Math.hypot(at[0] - signAt[0], at[1] - signAt[1]);
    if (off > (near ? (mouse || wants.does === 'throws' ? 220 : 80) : 48)) return false;
    if (near) return this[wants.does]?.() ?? false;
    Object.assign(this, { walking: Walks, walksFor: wants.does });
    return true;
  }

  touched() {
    const shop = Vaults.map((l) => l[4]).find(([x, , z]) => far(this.at, [x, z - 2]) < Shop);
    if (shop) this.sounds('glass', this.at, 1.2, 'takes');
  }

  tapped(x, y) {
    return this.pressed({ x, y }, true) || (!this.wants && this.lets());
  }

  takes_(has, does, more = {}) {
    this.tried.add(does);
    this.sets({ has, ...more });
    this.voyage.morning?.noise('takes');
    return true;
  }

  takesPipe() {
    return this.takes_(Pipe, 'takesPipe', { grown: 0 });
  }

  takesStone() {
    return this.takes_(Stone, 'takesStone');
  }

  takesLamp() {
    return this.takes_(Lamp, 'takesLamp');
  }

  pumps() {
    if (!this.beats) this.beatAt = 0;
    this.beats = SmallFurnace$.Strokes;
    return true;
  }

  beaten(dt) {
    if (!this.beats) return;
    if (this.voyage.on || far(this.at, Bellows) > SmallFurnace$.Reach + 0.5) return void (this.beats = 0);
    this.beatAt -= dt;
    if (this.beatAt > 0) return;
    this.beatAt = SmallFurnace$.Beat;
    this.beats--;
    if (!this.beats && this.has === Pipe && !this.voyage.ownWay) Object.assign(this, { blows: true, walking: Follows, walksFor: 'blown' });
    this.strikes(1, this.voyage.page.state.who);
    this.helped = { at: this.clock };
    this.sets({ strokes: this.strokes + 1 });
    this.sounds('bellows', Bellows, 1, 'hauls');
  }

  lets() {
    if (!this.has) return false;
    this.sets({ has: 0, grown: 0 });
    this.voyage.morning?.noise('falls');
    return true;
  }

  hangs() {
    const glass = [this.voyage.page.state.who, this.made ?? -1, 2];
    globalThis.partyLine?.leaves?.(glass);
    Object.assign(this, { hung: [...this.hung, glass].slice(-Most), round: this.round + 1 });
    this.sets({ has: 0 });
    this.did();
    this.sounds('glass', Hook, 2.5, 'goes in');
    return true;
  }

  boards() {
    const { voyage: v } = this;
    if (this.has !== Glass || !v.ways.loads(v.raft, [v.page.state.who, this.made ?? -1])) return false;
    this.sets({ has: 0 });
    v.morning?.noise('goes in');
    v.says(Says.sails.glassAboard, 5, 'glass aboard');
    this.sees = Sees;
    return true;
  }

  hangsAboard() {
    this.red.add(this.voyage.raft);
    this.sets({ has: 0 });
    this.voyage.morning?.noise('goes in');
    this.voyage.says(Says.sails.lampAboard, 5, 'lamp aboard');
    this.sees = Sees;
    return true;
  }

  aims() {
    const { yaw } = this.voyage.page.state, [x, z] = this.at;
    return [x + Math.sin(yaw) * 9, z + Math.cos(yaw) * 9];
  }

  throws() {
    const { pitch } = this.voyage.page.state, [x, y, z] = this.place.body.at, rises = Math.sin(Math.max(0.1, Math.min(1, pitch + 0.42))), on = Math.cos(Math.asin(rises)) * SmallFurnace$.Speed * SmallFurnace$.FliesFor(rises, y + 1.5 - this.place.town.facts.water), there = (yaw) => [x + Math.sin(yaw) * on, z + Math.cos(yaw) * on], looks = this.voyage.page.state.yaw, yaw = looks + (Turns.find((t) => this.wet(there(looks + t))) ?? 0), to = there(yaw);
    this.flies([x + Math.sin(yaw) * 0.4, y + 1.5, z + Math.cos(yaw) * 0.4], to);
    this.follows = { stone: this.stones.at(-1), for: Follows };
    this.sets({ has: 0, thrown: [this.thrown[0] + 1, ...to.map((v) => Math.round(v * 100))] });
    this.voyage.morning?.noise('falls');
    if (this.wet(to)) this.voyage.says(Says.sails.pumice, 5, 'pumice');
    return true;
  }

  wet([x, z]) {
    return this.place.town.heightAt(x, z) < this.place.town.facts.water - 0.2;
  }

  flies(from, to) {
    this.stones = [...this.stones, { from, to, since: 0, wet: this.wet(to), k: ((this.many = (this.many ?? 0) + 1) % 7) }].slice(-Stones);
  }

  stoneAt({ from, to, since, wet, k }) {
    const for_ = Math.max(0.5, far([from[0], from[2]], to) / 9), u = Math.min(1, since / for_), rests = since - for_;
    if (u < 1) {
      const end = wet ? this.place.town.facts.water : this.high(...to) + 0.1;
      return [from[0] + (to[0] - from[0]) * u, from[1] + (end - from[1]) * u + 4 * 1.7 * u * (1 - u), from[2] + (to[1] - from[2]) * u];
    }
    if (!wet) return [to[0], this.high(...to) + 0.1, to[1]];
    const [x, z] = [to[0] + Math.sin(k) * rests * 0.03, to[1] - rests * 0.07], dips = Math.exp(-rests * 2.2) * Math.cos(rests * 7) * 0.5;
    return [x, this.voyage.heightFor(`stone ${k}`, ...this.place.frame.world(x, z)) + 0.05 - Math.max(0, dips), z];
  }

  did() {
    Object.assign(this, { cheer: Cheers, spot: Hook });
  }

  hands() {
    for (const { f, has, pumps } of this.mates) {
      const { yaw } = f.figure, s = Math.sin(yaw), c = Math.cos(yaw), at = f.at, y = this.high(...Bellows) + 1.05 - 0.25 * this.squeezed;
      if (pumps && !has) f.figure.reaches = [[Bellows[0] - 0.12, y, Bellows[1] + 0.3], [Bellows[0] + 0.12, y, Bellows[1] + 0.3]];
      else if (has) f.figure.reaches = [[at[0] + s * 0.42 - c * 0.1, at[1] + 1.15, at[2] + c * 0.42 + s * 0.1], [at[0] + s * 0.42 + c * 0.1, at[1] + 1.12, at[2] + c * 0.42 - s * 0.1]];
    }
  }

  get squeezed() {
    const u = (this.clock - this.struck) / 0.55;
    return this.struck && u < 1 ? Math.sin(Math.PI * u) : 0;
  }

  shaped(gl, eye) {
    const limbs = [], glows = [], still = [], put = (a, b, wide, tint, even = 0.3, ball = false) => limbs.push([a, b, wide, tint, even, ball]), stays = (a, b, wide, tint, even = 1, ball = false) => still.push([a, b, wide, tint, even, ball]), round = ([x, y, z], r, tint, even = 1) => put([x, y - r, z], [x, y + r, z], r, tint, even, true), close = ([x, z], most = Seen) => far([eye[0], eye[2]], [x, z]) < most, { heat } = this, warm = Math.max(0, (heat - SmallFurnace$.Dark) / (1 - SmallFurnace$.Dark)), lights = this.lit ?? 0, dims = Math.round(Math.min(1.2, lights) * 8) / 8;
    const float = (at, r, who, glow, lay = put) => glassFloat(at, r, who, glow, lay, glows);
    if (close(Fire)) {
      const y = this.high(...Fire), [x, z] = Fire, in_ = [Fire[0] - 0.5, y + 0.92, Fire[1] - 0.44], burns = mixed([0.5, 0.09, 0.02], [2.2, 1.05, 0.3], warm);
      stays([x, y - 0.3, z], [x, y + 0.55, z], 0.95, Lava, 1);
      stays([x, y + 0.5, z], [x, y + 1.35, z], 0.78, Lava, 1);
      stays([x + 0.1, y + 1.3, z + 0.1], [x + 0.1, y + 2.5, z + 0.1], 0.26, Pale, 1);
      round(in_, 0.32, burns);
      glows.push([in_[0] - 0.12, in_[1], in_[2] - 0.1, 0.35 + 0.25 * warm, ...Hot.map((v) => v * (1 + 2.6 * warm))]);
      const b = this.high(...Bellows), [bx, bz] = [Bellows[0] - 0.35, Bellows[1] + 0.55], up = 0.5 * (1 - 0.75 * this.squeezed);
      stays([bx, b + 0.45, bz], [bx, b + 0.5, bz], 0.42, Wood);
      put([bx, b + 0.5, bz], [bx, b + 0.5 + up, bz], 0.33, Skin);
      put([bx, b + 0.5 + up, bz], [bx, b + 0.55 + up, bz], 0.42, Wood);
      put([bx, b + 0.55 + up, bz], [Bellows[0], b + 0.62 + up, Bellows[1] + 0.05], 0.035, Wood);
      stays([bx, b + 0.55, bz], [x + 0.25, y + 0.4, z - 0.6], 0.07, Iron, 1);
      for (const [a, c] of [[-0.28, 0.2], [0.28, 0.2]]) stays([bx + a, b - 0.05, bz + c], [bx + a, b + 0.45, bz + c], 0.05, Wood);
      const p = this.high(...Pipes);
      stays([Pipes[0] - 0.6, p + 0.8, Pipes[1]], [Pipes[0] + 0.6, p + 0.8, Pipes[1]], 0.04, Wood);
      for (const q of [-0.55, 0.55]) stays([Pipes[0] + q, p - 0.05, Pipes[1]], [Pipes[0] + q, p + 0.84, Pipes[1]], 0.04, Wood);
      for (const q of this.has === Pipe ? [-0.2, 0.25] : [-0.25, 0, 0.28]) stays([Pipes[0] + q, p + 0.02, Pipes[1] - 0.18], [Pipes[0] + q, p + 1.35, Pipes[1] + 0.12], 0.018, Iron, 1);
    }
    if (close(Hook)) {
      const [a, b] = Line, tops = [a, b].map((p) => [p[0], this.high(...p) + 3.1, p[1]]), along = (u) => [0, 1, 2].map((i) => tops[0][i] + (tops[1][i] - tops[0][i]) * u - (i === 1 ? 0.35 * (1 - (2 * u - 1) ** 2) : 0));
      for (const t of tops) stays([t[0], t[1] - 3.3, t[2]], [t[0], t[1] + 0.1, t[2]], 0.07, Wood);
      for (let i = 0; i < 4; i++) stays(along(i / 4), along((i + 1) / 4), 0.02, Rope);
      [[-1, -1], ...this.hung].forEach((who, i) => {
        const k = Math.ceil(i / 2) * (i % 2 ? 1 : -1), [x, y, z] = along(0.5 + k * 0.085), at = [x, y - 0.42, z];
        stays([x, y, z], [at[0], at[1] + 0.15, at[2]], 0.012, Rope);
        float(at, 0.17, who, lights, stays);
      });
    }
    if (close(Heap, 45)) {
      const y = this.high(...Heap);
      for (const [x, h, z, r] of [[0, 0.14, 0, 0.24], [-0.34, 0.1, 0.16, 0.18], [0.28, 0.1, 0.3, 0.19], [-0.05, 0.34, 0.12, 0.17], [0.1, 0.1, -0.36, 0.17]]) stays([Heap[0] + x, y + h - r, Heap[1] + z], [Heap[0] + x, y + h + r, Heap[1] + z], r, Pumice, 1, true);
    }
    if (close(Stand, 45)) {
      const y = this.high(...Stand);
      for (const q of [-0.6, 0.6]) stays([Stand[0], y - 0.05, Stand[1] + q], [Stand[0], y + 1.6, Stand[1] + q], 0.05, Wood);
      stays([Stand[0], y + 1.55, Stand[1] - 0.75], [Stand[0], y + 1.55, Stand[1] + 0.75], 0.04, Wood);
      for (const q of this.has === Lamp ? [-0.36, 0.36] : [-0.36, 0, 0.36]) redLamp([Stand[0], y + 1.5, Stand[1] + q], stays, glows, dims);
    }
    for (const lamps of Vaults) if (close([lamps[4][0], lamps[4][2]], 32)) for (const [x, y, z] of lamps) {
      stays([x, y, z], [x, y + 4.3, z], 0.014, Iron);
      stays([x, y - 0.44, z], [x, y - 0.38, z], 0.13, Iron, 1);
      stays([x, y - 0.62, z], [x, y - 0.1, z], 0.2, Amber, 1, true);
      glows.push([x, y - 0.35, z, 0.55, 1.5, 0.75, 0.22]);
    }
    const holds = (at, yaw, has, grown, who, made) => {
      const s = Math.sin(yaw), c = Math.cos(yaw), out = (k, up = 0) => [at[0] + s * k, at[1] + up, at[2] + c * k];
      if (has === Pipe) {
        put(out(-0.05, 0.1), out(0.72, -0.2), 0.018, Iron, 1);
        round(out(0.78, -0.22), 0.05 + 0.13 * grown, mixed(Hot.map((v) => v * (0.5 + warm)), dyeOf(who), grown * 0.5));
        glows.push([...out(0.78, -0.22), 0.15 + 0.1 * grown, ...Hot.map((v) => v * (0.5 + warm))]);
      } else if (has === Glass) float(out(0.3, -0.12), 0.12, [who, made], Math.max(0.3, lights));
      else if (has === Lamp) redLamp(out(0.15, 0.1), put, glows, Math.max(0.5, lights));
      else if (has === Stone) round(out(0.1), 0.13, Pumice, 0.25);
    };
    for (const { f, has, grown } of this.mates) if (has) holds([f.at[0] + Math.sin(f.figure.yaw) * 0.4, f.at[1] + 1.15, f.at[2] + Math.cos(f.figure.yaw) * 0.4], f.figure.yaw, has, grown, f.said.who, -1);
    this.stones.forEach((s) => round(this.stoneAt(s), 0.13, Pumice, 0.25));
    const arms = [], { yaw, who } = this.voyage.page.state, { skin, look } = Who[who], s = Math.sin(yaw), c = Math.cos(yaw), limb = (q, hand, along) => arms.push({ shoulder: [eye[0] + c * 0.2 * q, eye[1] - 0.3, eye[2] - s * 0.2 * q], hand, skin: colour(skin), sleeve: colour(look), along });
    if (this.has && !this.voyage.on) {
      const at = [eye[0] + s * 0.62 + c * 0.2, eye[1] - 0.3, eye[2] + c * 0.62 - s * 0.2];
      holds(at, yaw, this.has, this.grown, who, this.made ?? -1);
      limb(1, at, [c, 0, -s]);
      if (this.has === Pipe) limb(-1, [at[0] + s * 0.18, at[1] + 0.05, at[2] + c * 0.18], [c, 0, -s]);
    } else if (this.squeezed > 0 && this.helped && this.clock - this.helped.at < 0.8) {
      const y = this.high(...Bellows) + 1.12 - 0.35 * this.squeezed;
      for (const q of [-1, 1]) limb(q, [Bellows[0] + c * 0.09 * q, Math.min(eye[1] - 0.35, y), Bellows[1] + 0.12 - s * 0.09 * q], [c, 0, -s]);
    }
    const key = `${this.hung} ${close(Fire)} ${close(Hook)} ${close(Heap, 45)} ${close(Stand, 45)} ${Vaults.map((l) => close([l[4][0], l[4][2]], 32))} ${this.has === Lamp} ${dims} ${this.has === Pipe}`;
    this.arms ??= new Arms(gl);
    if (this.stood !== key) {
      this.stood = key;
      this.arms.standing(still);
    }
    this.arms.shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, limbs);
    this.glows ??= new Glows(gl);
    this.glows.lays(glows);
    this.ends_ ??= { draw: (all, counted) => {
      this.lit = all.lit;
      this.arms.draw(all, counted);
      this.glows.draw(all, shapeOf(this.voyage, this.voyage.fov), Math.max(0.35, Math.min(1.1, all.lit)), counted);
    } };
    return this.ends_;
  }
}
