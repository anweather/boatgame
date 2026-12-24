// Something to do with one's own breath in the city under the sea (brief 351): one lays a closed hand on one's breastbone and hums, as high as one looks; a child leaves a note free for anybody, somebody hauls a net in time, somebody sits before a shut door. Who does what when, and what each of their throats and one's own hums at any moment, with no sound and no drawing in it: voices.js plays it, the deep's page draws it, the tests and the measuring run step it. The sums are the game's (rules.js).
import { DeepHearing$, ReefSpeaks$ as Reef, ThirdNote$ as Rule, ThirdNoteLeft$ } from './rules.js';

export const Begins = { eye: [-15.4, -16.9, 9.6], yaw: -2.32, pitch: 0.02 };
export const Stations = [[-16.55, -16.95, 8.52], [-21.6, -17.6, 9.4], [-24.6, -18.4, 9.9], [-16.8, -22.6, 11.6]];
export const Net = [-27.2, -18.7, 8.3], Alone = [-13.2, -24.45, 8.85], Door = [-13.1, -24.5, 7.8];
export const Listening = 2 / 3;
export const Families = { child: 8, net: 0, alone: Reef.Lacking };
const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u)), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
const held = (t, from, long, comes = 0.18, goes = 0.35) => soft((t - from) / comes) * (1 - soft((t - from - long) / goes)), mixed = (a, b, u) => a.map((v, i) => v + (b[i] - v) * u), tau = (dt, s) => 1 - Math.exp(-dt / s);

export class Hummer {
  constructor(name, family, at, any = false) {
    Object.assign(this, { name, family, at: [...at], left: ThirdNoteLeft$.fresh(), t: 0, state: 'asks', notes: [0, 0, 0], skips: 0, lit: 0, rings: 0, low: 1, reach: { child: 7, net: 4.2, alone: 5 }[name], metres: 99, breathes: 0 });
    this.left.Begins(family, 2, any);
  }

  goesTo(state) {
    this.state = state;
    this.t = 0;
  }

  get ratios() {
    return [0, 1, 2].map((n) => Reef.Chord(this.family, n) * this.low);
  }

  two(loud, own = 0) {
    return [0, 1, 2].map((n) => (n === this.left.sought ? 0 : loud * (1 - (own ? 0.75 * Rule.SameNote(own, this.ratios[n]) : 0))));
  }

  get breathed() {
    return this.left.gives * (1 - 0.7 * soft(this.left.still / 0.6));
  }
}

export class Third {
  constructor({ byHand = false } = {}) {
    this.own = { hand: false, ratio: 1, loud: 0, breath: 1, spent: false, since: 9, byHand, raised: 0.45 };
    this.child = Object.assign(new Hummer('child', Families.child, Stations[0], true), { station: 0, round: 0, way: [0, 0, 1], swims: false });
    this.net = Object.assign(new Hummer('net', Families.net, Net), { clock: 0, turn: 0, net: 0, shown: 0, begun: null, cents: null, light: 0, pulls: 0, state: 'hauls' });
    this.alone = new Hummer('alone', Families.alone, Alone);
    this.town = ThirdNoteLeft$.fresh();
    this.town.Begins(Reef.Lacking, 2, false);
    Object.assign(this, { all: [this.child, this.net, this.alone], takes: 0, rings: 0, friends: new Map(), told: [], time: 0 });
  }

  step(dt, { eye, pitch = 0, pace = 0, hand = false, town = null }) {
    this.time += dt;
    for (const h of this.all) {
      h.t += dt;
      h.metres = far(h.at, eye);
    }
    this.near = this.all.reduce((a, b) => (b.metres < a.metres ? b : a));
    this.hushed = town !== null;
    this.hums(dt, pitch, hand, town);
    this.asksChild(dt, eye, pace, town);
    this.hauls(dt, town);
    this.waits(dt, pace, town);
    this.inTown(dt, town);
    this.rings += (Math.max(...this.all.map((h) => h.rings * soft((9 - h.metres) / 4)), this.town.filled && town !== null && town < Reef.GapFilled + 4 ? 1 : 0) - this.rings) * tau(dt, 0.35);
  }

  hums(dt, pitch, hand, town) {
    const o = this.own, { near } = this, begins = hand && !o.hand;
    o.hand = hand;
    if (!hand) o.spent = false;
    if (begins && o.breath < Rule.BreathBegins) o.spent = true;
    const humming = hand && !o.spent;
    o.breath = Rule.Breath(o.breath, humming, dt);
    if (humming && o.breath <= 0) o.spent = true;
    const wanted = o.byHand ? Rule.OfHand(o.raised) : Rule.OfLook((pitch * 180) / Math.PI), drawn = town !== null && Rule.TownLacks(town) ? this.town.Answers(wanted) : near.metres < 9 ? near.left.Answers(wanted) : wanted;
    if (begins && o.loud < 0.02) o.ratio = drawn;
    o.ratio = Rule.Slides(o.ratio, drawn, dt);
    o.loud += ((humming ? Rule.BreathLoud(o.breath) : 0) - o.loud) * tau(dt, humming ? 0.05 : 0.09);
    o.since = begins && humming ? 0 : o.since + dt;
    o.begins = begins && humming;
  }

  answers(h, dt, pace) {
    return h.left.Step(dt, this.own.ratio, h === this.near && !this.hushed ? this.own.loud : 0, h.metres, pace);
  }

  lights(h, dt, to, slow = 0.5) {
    h.lit += (to - h.lit) * tau(dt, to > h.lit ? slow : 1.1);
  }

  asksChild(dt, eye, pace, town) {
    const c = this.child, l = c.left, to = Stations[c.station], off = far(c.at, to);
    c.swims = off > 0.12;
    if (c.swims) {
      const way = to.map((v, i) => (v - c.at[i]) / off), go = Math.min(off, dt * 2.1 * Math.min(1, 0.25 + off * 0.8));
      c.way = way;
      c.at = c.at.map((v, i) => v + way[i] * go);
    }
    c.rings = 0;
    const softer = town !== null ? Listening : 1;
    if (c.state === 'asks') {
      if (!c.swims && this.answers(c, dt, pace)) {
        this.told.push('child');
        c.goesTo('laughs');
        return;
      }
      const answered = l.own > 0, loud = answered ? 0.75 - 0.3 * l.gives : 0.8 * held(c.t % 4.2, 0.25, 2.2);
      c.notes = c.swims ? [0, 0, 0] : c.two(loud * softer, l.own);
      if (!c.swims) c.notes[l.sought] = 0.95 * c.breathed * softer;
      this.lights(c, dt, 0);
    } else if (c.state === 'laughs') {
      const t = c.t, hop = Math.floor((t - 1.5) / 0.13), chord = t < 1.5;
      c.rings = held(t, 0, 1.7, 0.1, 1.2);
      c.notes = chord ? [0.8, 0.8, 0.8].map((v, n) => (n === l.sought ? v * 0.35 : v) * held(t, 0, 1.3, 0.05, 0.2)) : [0, 1, 2].map((n) => ([0, 2, 1, 2, 0, 1, 2, 2, 1, 0, 2, 1][hop % 12] === n && t < 3.4 && (t - 1.5) % 0.13 < 0.09 ? 0.85 : 0));
      this.lights(c, dt, 1, 0.18);
      if (t > 3.8) {
        c.round++;
        if (c.station < 2) c.station++;
        l.Begins(c.family, [2, 1, 0][c.round % 3], false);
        c.goesTo('asks');
      }
    } else {
      c.notes = c.swims ? [0, 0, 0] : c.two(0.8 * Listening * held(c.t % 4.2, 0.25, 2.2));
      this.lights(c, dt, 0.35 * this.alone.lit);
    }
    if (this.net.full && c.state === 'asks' && !l.own && c.station < 3 && this.net.t > 5) {
      c.station = 3;
      c.goesTo('hushed');
    }
  }

  hauls(dt, town) {
    const n = this.net, o = this.own;
    if (n.state === 'full') {
      const t = n.t;
      n.rings = held(t, 0, 3, 0.2, 1.4);
      n.notes = [1, 1, 0.8].map((v) => v * 0.75 * held(t, 0, 3.4, 0.3, 1.2));
      this.lights(n, dt, t < 6 ? 1 : 0, 0.3);
      if (t > 7) n.net = Math.max(0, n.net - dt * 0.6);
      n.shown += (n.net - n.shown) * tau(dt, 0.4);
      if (t > 14) {
        n.goesTo('hauls');
        n.clock = 0;
      }
      return;
    }
    n.clock += dt;
    const near = town === null && Rule.Heard(o.loud, n.metres);
    if (town === null && o.begins && Rule.Heard(1, n.metres)) n.begun = n.clock;
    if (near && n.begun !== null && n.clock - n.begun > 0.16 && n.cents === null) n.cents = Rule.Cents(o.ratio, Reef.Chord(n.family, 2));
    if (n.clock > Rule.PullAt + 0.5 && !n.pulled) {
      n.pulled = true;
      n.light = n.begun !== null && n.cents !== null ? Rule.PullsWith(n.begun, n.cents) : near ? 0.2 : 0;
      n.net = Rule.Risen(n.net, n.light);
      if (n.light > 0.55) this.told.push('pull');
    }
    if (n.clock >= Rule.PullEvery) Object.assign(n, { clock: n.clock - Rule.PullEvery, pulled: false, begun: null, cents: null, turn: n.turn + 1 });
    const t = n.clock, pull = held(t, Rule.PullAt - 0.05, 0.85, 0.08, 0.3), softer = town !== null ? Listening : 1;
    n.haul = held(t, Rule.PullAt, 0.8, 0.45, 0.9);
    n.notes = [Math.max(held(t, 0.42, 0.26, 0.04, 0.1), 0.7 * pull), Math.max(0.9 * held(t, 0, 0.2, 0.03, 0.1), 0.55 * pull), 0].map((v) => v * 0.95 * softer);
    n.rings = n.light > 0.55 && n.pulled ? 0.6 * pull : 0;
    n.shown += (n.net + 0.06 * n.haul - n.shown) * tau(dt, 0.28);
    this.lights(n, dt, n.pulled ? n.light * (1 - soft((t - 1.6) / 1.4)) : 0, 0.12);
    if (n.net >= Rule.NetDeep) {
      n.full = true;
      this.told.push('net');
      n.goesTo('full');
    }
  }

  waits(dt, pace, town) {
    const a = this.alone, l = a.left, was = l.kept, filled = this.answers(a, dt, pace), softer = town !== null ? Listening : 1;
    a.rings = 0;
    if (filled) {
      this.told.push('alone filled');
      a.goesTo('filled');
    } else if (l.kept && !was && a.state === 'asks') {
      this.told.push('alone kept');
      a.goesTo('kept');
    }
    const t = a.t;
    if (a.state === 'asks') {
      const u = t % 8.6, near = l.own > 0, still = 1 - soft(l.beside / 9) * 0.55;
      a.notes = near ? a.two(0.62 - 0.22 * l.gives, l.own) : [0.72 * held(u, 2.2, 2.1, 0.45, 1), 0.66 * held(u, 0.2, 1.6, 0.45, 0.7), 0].map((v) => v * still);
      a.notes[2] = 0.9 * a.breathed;
      a.low = 1;
      this.lights(a, dt, 0);
      a.breathes = soft(l.beside / 10);
    } else if (a.state === 'filled') {
      const u = t < 13 ? t : 13 + ((t - 13) % 16);
      a.rings = held(t, 0, 4.2, 0.4, 2);
      a.notes = t < 6 ? [0.62, 0.58, 0.3].map((v) => v * held(t, 0, 4.4, 0.05, 1.4)) : [0.5, 0.5, 0.62].map((v, n) => v * held(t < 13 ? t - 7 : u - 13, 0.4 * n, 3.6, 0.6, 1.5));
      this.lights(a, dt, 0.4 + 0.6 * held(t, 0, 9, 3, 5), 1.8);
      a.breathes = 0;
    } else {
      a.low = 1;
      a.notes = [0.5 * held(t < 4 ? -1 : (t - 4) % 11, 0, 4.5, 1.2, 2), 0, 0];
      this.lights(a, dt, 0.22, 3);
      a.breathes = 1;
    }
    a.notes = a.notes.map((v) => v * softer);
  }

  inTown(dt, town) {
    const o = this.own;
    if (town === null) {
      if (this.wasTown) this.town.Begins(Reef.Lacking, 2, false);
      this.wasTown = false;
      this.townHums = 0;
      this.takes += (0 - this.takes) * tau(dt, 0.6);
      return;
    }
    this.wasTown = true;
    if (Rule.TownLacks(town) && this.town.Step(dt, o.ratio, o.loud, 0, 9)) this.told.push('town');
    this.townHums = town > Reef.GapFilled + 1 ? 0 : this.town.filled ? 0.8 : this.town.gives * (1 - 0.7 * soft(this.town.still / 0.6));
    const to = this.town.filled && town < Reef.GapFilled + 6 ? 1 : o.loud > 0.2 ? Rule.InTown(o.ratio, town) * 0.8 : 0;
    this.takes += (to - this.takes) * tau(dt, 0.45);
  }

  hears(id, said) {
    if (said.gone) return void this.friends.delete(id);
    this.friends.set(id, { ...this.friends.get(id), ...said });
  }

  hush(metres) {
    return Listening + (1 - Listening) * soft((metres - 6) / 10);
  }

  nearest(eye) {
    return Math.min(...this.all.map((h) => far(h.at, eye)));
  }
}

export { DeepHearing$, Reef, Rule, far, held, mixed, soft };
