// The three things two do with their hands that need no pair of hands of Rar's kind: Loth's measuring cord along the crutches at home, the pilot's sounding pole at the end of the pier in the caps, and the glass-blower's fire on the mountain, which he keeps hot while somebody blows. Whose hands they are tries it alone first, and one sees what is missing; a player takes the other end and stands; it is done, and a mark of it stays in the colour of whoever stood there. What is drawn is a handful of sticks, laid once while nothing moves. It decides nothing of what is said (minds.js).
import { Arms } from './arms.js';
import { dyeOf } from './dyes.js';
import { Bellows, Fire } from './furnacespots.js';
import { Glows, shapeOf } from './horizon.js';
import { Who } from './friends.js';
import { glassFloat } from './redlamp.js';
import { SmallFurnace$ } from './crew.js';
import { flatFar } from './walker.js';

const Reach = 4.2, Holds = 3.4, LetsGo = 1.5, Tries = 26, Near = 24, Seen = 40, Mouth = [457.7, 305.1], AtBellows = [460.55, 302.75], Warm = 0.92;
const Rope = [0.5, 0.4, 0.24], Wood = [0.27, 0.17, 0.1], Pale = [0.62, 0.5, 0.33], Dark = [0.1, 0.07, 0.05], Clear = [0.42, 0.55, 0.53], Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
export const Works = {
  cord: { who: 'loth', want: 'cord', place: 'home', one: [1317.9, 876.6], two: [1314.4, 881.2], rests: [1315.6, 879], tries: 5, sign: 'hauling', works: 'hauling' },
  pole: { who: 'pilot', want: 'pole', place: 'caps', one: [301.7, 107.4], two: [300.2, 107.6], rests: [299.9, 119], turns: [300, 112.5], tries: 3.4, sign: 'shading the eyes, standing', works: 'listening, standing' },
};
export const Stood = { loth: { at: [1315.1, 878.6], turn: 1.35 }, pilot: { at: [299.9, 119.5], high: 1.5, turn: Math.PI }, blower: { at: [455.3, 306.9], high: 2.2, turn: 3.7 } };
const PierEnd = [299.8, 109];

export class Hold {
  constructor(minds) {
    Object.assign(this, { minds, voyage: minds.voyage, has: null, at: new Map(), marks: new Map(), clock: 0, cold: 0 });
  }

  get work() {
    const place = this.voyage.on ? null : this.minds.place;
    return Object.entries(Works).find(([, w]) => w.place === place)?.[0] ?? null;
  }

  soul(id) {
    const one = this.minds.souls.get(id);
    return one?.here ? one : null;
  }

  isOpen(thing) {
    const w = Works[thing];
    return !this.marks.has(thing) && this.minds.wantNow(w.who)?.id === w.want;
  }

  holder(thing) {
    if (this.has === thing) return this.minds.player;
    const by = this.at.get(thing), f = by && this.voyage.page.together.friends.get(by.peer);
    return f?.at && !f.said?.on ? f.at : null;
  }

  takes(thing) {
    if (this.voyage.on || !this.soul(Works[thing].who)) return false;
    this.has = thing;
    if (!this.minds.knows(Works[thing].who)) this.minds.adds(Works[thing].who, 'met', '');
    this.minds.keeping.says(Works[thing].who, 'haul', thing, 0, '');
    this.goes(thing);
    this.voyage.morning?.noise('takes');
    return true;
  }

  isTaken(thing, peer) {
    if (!Works[thing]) return;
    this.at.set(thing, { peer });
    this.goes(thing);
  }

  goes(thing) {
    const w = Works[thing], one = this.soul(w.who);
    if (!one) return;
    this.cold = 0;
    one.goes(w.two, w.works, Holds, () => {}, { does: thing, quick: 1.25, faces: w.one });
  }

  step(dt) {
    this.clock += dt;
    this.keeps();
    const thing = this.work;
    if (this.has && this.has !== thing) this.has = null;
    if (thing) this.works(thing, dt);
    if (this.has) this.faces(dt);
    if (this.minds.place === 'mountain') this.stokes(dt);
  }

  faces(dt) {
    const { voyage: v } = this, { state } = v.page, to = this.has === 'cord' ? this.soul('loth')?.at : [303.4, 0, 106.2];
    if (state.look) this.lookedAt = this.clock;
    if (!to || v.ownWay || this.clock - (this.lookedAt ?? -9) < 4) return;
    v.facesBy(to[0], to[2], 3);
    state.pitch += ((this.has === 'cord' ? -0.22 : -0.3) - state.pitch) * (1 - Math.exp(-dt * 3));
  }

  keeps() {
    for (const [thing, w] of [...Object.entries(Works), ['float', { who: 'blower', want: 'float' }]]) {
      const row = this.minds.all.of(w.who).find((r) => r[2] === 'granted' && r[3] === w.want);
      if (row) this.marks.set(thing, row[0]);
    }
    const p = this.soul('pilot');
    if (!p || p.atTheEnd || !this.marks.has('pole') || p.job || this.minds.meets) return;
    p.atTheEnd = true;
    p.was = { ...p.was, stands: [PierEnd[0], Stood.pilot.high, PierEnd[1]] };
    p.goes(p.was.stands, 'standing easy', 0, () => {});
  }

  works(thing, dt) {
    const w = Works[thing], one = this.soul(w.who), { minds } = this, held = this.holder(thing), job = one?.job?.does === thing ? one.job : null;
    if (!one) return;
    if (job && !job.sign) {
      const own = this.has === thing;
      this.since = own || held ? 0 : (this.since ?? 0) + dt;
      if (own ? flatFar(held, w.one) > LetsGo + (job.there ? 0 : 1) : this.since > 3 || (held && job.there && flatFar(held, w.one) > LetsGo + 2)) this.lets(thing, one);
      else if (job.there && job.gone > Holds - 0.4 && !job.done) this.done(thing, job);
      return;
    }
    if (!this.isOpen(thing) || minds.meets || one.job || minds.isComingTo(one.person.id) || this.voyage.on || this.clock < (this.triesAt ?? 0) || flatFar(minds.player, one.at) > Near) return;
    this.triesAt = this.clock + Tries;
    one.goes(w.turns ?? w.two, w.sign, w.tries, () => {}, { does: thing, sign: true, quick: 0.95, faces: w.turns ? [w.two[0] + 6, w.two[1] - 9] : w.one });
  }

  lets(thing, one) {
    const own = this.has === thing;
    one.job.for = 0;
    one.job.there = true;
    this.at.delete(thing);
    if (!own) return;
    this.has = null;
    this.minds.letGo(Works[thing].who);
    this.voyage.morning?.noise('falls');
  }

  shows(thing) {
    const w = Works[thing], one = this.soul(w.who);
    if (!one || one.job?.does === thing) return;
    if (flatFar(w.two, this.minds.player) > Reach) one.pointsAt(one.toward(w.one));
    else one.goes(w.two, w.sign, w.tries, () => {}, { does: thing, sign: true, shows: true, quick: 1.15, faces: w.one });
  }

  done(thing, job) {
    job.done = true;
    const own = this.has === thing;
    this.has = null;
    this.at.delete(thing);
    if (!own) return;
    this.voyage.morning?.noise('goes in');
    this.minds.grants((x) => x.id === Works[thing].want, Works[thing].who);
    this.minds.makesUp(Works[thing].who);
  }

  get dye() {
    return this.voyage.page.state.who === 3 ? 2 : 3;
  }

  stokes(dt) {
    const fire = this.voyage.ways?.thing, one = this.soul('blower'), { minds } = this;
    if (!fire?.stones || !one) return;
    const theirs = fire.mates.filter((m) => !m.f.said.own), blows = fire.has === 1 || theirs.some((m) => m.has === 1), helped = minds.hand?.job?.does === 'fire' || theirs.some((m) => m.pumps);
    this.waits = blows && !helped ? (this.waits ?? 0) + dt : 0;
    const job = one.job?.does === 'fire' ? one.job : null;
    if (this.waits > (minds.helps(minds.hand) ? 4 : 0.4) && !job) one.goes(AtBellows, 'hauling', 40, () => {}, { does: 'fire', quick: 1.4, faces: Bellows });
    if (job && !job.sign && !blows) job.there = true, job.for = 0;
    if (job?.there) {
      this.beat = (this.beat ?? 0) - dt;
      if (this.beat <= 0 && fire.heat < (job.sign ? 0.62 : Warm) && job.gone < job.for - 0.6) {
        this.beat = SmallFurnace$.Beat ?? 0.95;
        fire.strikes(1, this.dye);
      }
    }
    if (this.had === 1 && fire.has === 2 && fire.made === this.dye) {
      minds.adds('blower', 'blew', 'glass');
      minds.grants((x) => x.id === 'float', 'blower');
    }
    this.had = fire.has;
    if (!minds.wantNow('blower') || minds.wantNow('blower').id !== 'float' || blows || minds.meets || one.job || minds.isComingTo(one.person.id) || this.voyage.on || this.clock < (this.triesAt ?? 0) || flatFar(minds.player, one.at) > Near || fire.has) return;
    this.triesAt = this.clock + Tries;
    one.goes(AtBellows, 'hauling', 3.2, () => {}, { does: 'fire', sign: true, quick: 1.1, faces: Bellows, next: () => one.goes([Mouth[0] - 0.35, Mouth[1] - 0.2], 'hands on the hips, standing', 2.2, () => {}, { does: 'late', quick: 1.5, faces: Fire }) });
  }

  sign() {
    const thing = this.work;
    if (!thing || this.has || !this.isOpen(thing) || !(this.minds.hinted?.has(`${Works[thing].who} ${Works[thing].want}`) || this.minds.knows(Works[thing].who))) return null;
    const { one } = Works[thing], far = flatFar(this.minds.player, one);
    return far < Near ? { thing, far, near: far < LetsGo - 0.3, at: [one[0], this.high(one) + 1.05, one[1]] } : null;
  }

  high([x, z]) {
    const key = `${x} ${z}`, { body } = this.voyage.here;
    this.highs ??= new Map();
    if (!this.highs.has(key)) this.highs.set(key, body.floor(x, z, 3.4));
    const y = this.highs.get(key);
    return Number.isFinite(y) ? y : 1;
  }

  draws(gl, eye) {
    const { place } = this.minds, still = [], loose = [], arms = [], glows = [], close = (at) => Math.hypot(at[0] - eye[0], at[1] - eye[2]) < Seen;
    if (place === 'home' && close(Works.cord.one)) this.cord(still, loose, arms, eye);
    else if (place === 'caps' && close(Works.pole.one)) this.pole(still, loose, arms, eye);
    else if (place === 'mountain' && close(Fire)) this.glass(still, glows);
    if (place === 'home') this.minds.errands.lays(loose, eye);
    if (!still.length && !loose.length) return null;
    this.arms ??= new Arms(gl);
    const key = `${place} ${[...this.marks].join()} ${still.length}`;
    if (this.laid !== key) this.arms.standing(still), (this.laid = key);
    this.arms.shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, loose);
    this.glows ??= glows.length ? new Glows(gl) : null;
    this.glows?.lays(glows);
    return (this.drawn ??= { draw: (all, counted) => {
      this.arms.draw(all, counted);
      if (this.minds.place === 'mountain') this.glows?.draw(all, shapeOf(this.voyage, this.voyage.fov), Math.max(0.3, Math.min(1, all.lit)), counted);
    } });
  }

  own(arms, eye, hand) {
    const { yaw, who } = this.voyage.page.state, { skin, look } = Who[who], tint = (c) => c.map((x) => (x / 255) ** 2.2), c = Math.cos(yaw), s = Math.sin(yaw);
    for (const q of [-1, 1]) arms.push({ shoulder: [eye[0] + c * 0.2 * q, eye[1] - 0.3, eye[2] - s * 0.2 * q], hand: [hand[0], hand[1] + q * 0.09, hand[2]], skin: tint(skin), sleeve: tint(look), along: [0, 1, 0] });
  }

  handOf(one, out = 0.42, up = 1.1) {
    const f = one.v.figure;
    return [f.at[0] + Math.sin(f.yaw) * out, f.at[1] + up, f.at[2] + Math.cos(f.yaw) * out];
  }

  reach(one, hand) {
    if (one) one.v.figure.reaches = hand ? [[hand[0] - 0.03, hand[1] + 0.05, hand[2]], [hand[0] + 0.03, hand[1] - 0.12, hand[2]]] : null;
  }

  cord(still, loose, arms, eye) {
    const { one: a, two: b } = Works.cord, one = this.soul('loth'), job = one?.job?.does === 'cord' ? one.job : null, held = this.holder('cord'), from = [a[0], this.high(a), a[1]], mark = this.marks.get('cord');
    still.push([[from[0], from[1] - 0.2, from[2]], [from[0], from[1] + 0.3, from[2]], 0.035, Wood]);
    if (mark !== undefined) {
      const dye = dyeOf(mark), to = [b[0], this.high(b), b[1]];
      for (const p of [from, to]) still.push([[p[0], p[1] - 0.2, p[2]], [p[0], p[1] + 0.62, p[2]], 0.04, Wood], [[p[0], p[1] + 0.44, p[2]], [p[0], p[1] + 0.56, p[2]], 0.062, dye]);
      still.push([[from[0], from[1] + 0.5, from[2]], [to[0], to[1] + 0.5, to[2]], 0.012, dye]);
    }
    const hand = one && this.handOf(one);
    this.reach(one, job ? hand : null);
    if (!one || !job) return mark === undefined ? void still.push(...[0, 1, 2].map((i) => [[from[0] + 0.1, from[1] + 0.02 + i * 0.03, from[2] - 0.12], [from[0] + 0.1, from[1] + 0.045 + i * 0.03, from[2] - 0.12], 0.13 - i * 0.02, Rope])) : null;
    const taut = !!held && job.there, start = held ? [held[0] + (b[0] - a[0]) * 0.07, held[1] + 1.05, held[2] + (b[1] - a[1]) * 0.07] : [from[0], from[1] + 0.05, from[2]], sag = taut ? 0.02 : held ? 0.45 : 0.75, n = 6;
    const at = (u) => [0, 1, 2].map((i) => start[i] + (hand[i] - start[i]) * u - (i === 1 ? sag * 4 * u * (1 - u) : 0)), low = (p) => [p[0], Math.max(p[1], this.high([Math.round(p[0] * 2) / 2, Math.round(p[2] * 2) / 2]) + 0.03), p[2]];
    for (let i = 0; i < n; i++) loose.push([low(at(i / n)), low(at((i + 1) / n)), 0.013, Rope]);
    if (this.has === 'cord') this.own(arms, eye, start);
  }

  pole(still, loose, arms, eye) {
    const { one: a } = Works.pole, one = this.soul('pilot'), job = one?.job?.does === 'pole' ? one.job : null, held = this.holder('pole'), mark = this.marks.get('pole'), long = 6.4, notches = (put, foot, top) => {
      put.push([foot, top, 0.032, Pale]);
      for (let k = 1; k < 12; k++) put.push([[0, 1, 2].map((i) => foot[i] + (top[i] - foot[i]) * (k / 12)), [0, 1, 2].map((i) => foot[i] + (top[i] - foot[i]) * (k / 12 + 0.006)), 0.04, Dark]);
    };
    this.reach(one, null);
    const side = [a[0] + 1.15, a[1]];
    if (mark !== undefined) {
      const dye = dyeOf(mark);
      notches(still, [side[0] - 0.25, -3.2, side[1]], [side[0] - 0.25, long - 3.2, side[1]]);
      still.push([[side[0] - 0.25, 1.95, side[1]], [side[0] - 0.25, 2.2, side[1]], 0.06, dye]);
      return;
    }
    if (held) {
      const down = Math.min(1, (this.dips = Math.min(1, (this.dips ?? 0) + 0.02))), x = held[0] + 0.62, z = held[2] - 0.44, foot = [x, 0.4 - 4 * down, z], top = [x, foot[1] + long, z];
      notches(loose, foot, top);
      if (this.has === 'pole') this.own(arms, eye, [x, held[1] + 1.15, z]);
      return;
    }
    this.dips = 0;
    const lies = [302.15, this.high([300, 118]) + 0.06];
    if (!job) return notches(still, [lies[0], lies[1], 114.6], [lies[0], lies[1], 121]);
    notches(still, [lies[0], lies[1], 114.6], [lies[0], lies[1], 121]);
  }

  glass(still, glows) {
    const at = [454.2, 307.5], y = this.high(at), mark = this.marks.get('float');
    for (const q of [-0.35, 0.35]) still.push([[at[0] + q, y - 0.05, at[1]], [at[0] + q, y + 0.62, at[1]], 0.035, Wood]);
    still.push([[at[0] - 0.55, y + 0.62, at[1]], [at[0] + 0.55, y + 0.62, at[1]], 0.07, Wood]);
    still.push([[at[0] - 0.42, y + 0.78, at[1]], [at[0] + 0.1, y + 0.8, at[1]], 0.075, Clear, 1], [[at[0] - 0.12, y + 0.79, at[1] - 0.02], [at[0] - 0.02, y + 0.84, at[1] - 0.02], 0.045, Pale, 1, true]);
    if (mark !== undefined) glassFloat([at[0] + 0.36, y + 0.83, at[1]], 0.12, [mark, this.dye], 0.5, (...a) => still.push(a), glows);
  }
}
