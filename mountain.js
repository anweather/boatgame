// One mountain out of the pieces its makers build apart: the way up from the harbour, the hanging side, and the crown, each a town of its own with its own measures, laid into one world by where its zero stands. One of them is walked in; the others are drawn into the same picture by their own drawers, near where they are near and as far shapes where they are not. One sky for all: the cloud that lies round the mountain (wayup.js) and the game's great clouds (heaven.js) are asked in the world's metres whichever piece one is in. Here too is how one gets from one piece to the next: the hoist from the shoulder to the hanging side, and the ladder way to the crown.
import { Drawn } from './draw.js';
import { Body, Solid } from './body.js';
import { ahead, times } from './gl.js';
import { rockSources } from './gorge.js';
import { crownSources } from './crown.js';
import { peakSources } from './peak.js';
import { belowSources } from './below.js';
import { clothSources } from './cloth-wing.js';
import { personBurning } from './shaders.js';
import { fetched } from './town.js';
import { cloudOn } from './wayup.js';

export const Zero = { 'the-way-up': [0, 0, 0], 'peak-hanging': [943, 522, 586], 'peak-crown': [818, 622, 534] };
export const Lifts = 120, HoistLasts = 46, HoistWaits = 1.4;
export const Spots = {
  quay: ['the-way-up', [84, 1.85, 45.5], [86, 6, 64]], out: ['the-way-up', [979, 321.2, 516], [1011, 350, 544]], shoulder: ['the-way-up', [1096, 406.1, 652], [1096, 430, 700]],
  hanging: ['peak-hanging', [154, 4.04 - Lifts, 82.05], [60, 20, 40]], boards: ['peak-hanging', [154, 4.04, 86.6], [100, 16, 92]], bench: ['peak-hanging', [63.4, 27.02, 73.4], [100, 24, 92]], lip: ['peak-hanging', [28, 20.03, 111.2], [0, 18, 111.2]], ladder: ['peak-hanging', [131, 24.04, 92.6], [143, 34, 93]],
  crown: ['peak-crown', [250, 4.2, 180], [300, 30, 215]], seat: ['peak-crown', [240.9, 96.4, 351.6], [225, 92, 330]], green: ['peak-crown', [318, 57.2, 277], [340, 58, 277]], bowl: ['peak-crown', [272, 96.2, 374], [248, 96, 376]],
};

export const seaBy = ({ peak, crown }) => !crown && (!peak || !!peak.said.way);

export function bankAt(up, off) {
  const within = 1 - soft((off - 2) / 3);
  return { grey: within * soft((up - 3) / 9) * (1 - soft((up - 66) / 32)), gold: soft((up - 45) / 50) };
}

const slid = ([x, y, z]) => new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, x, y, z, 1]), less = (a, b) => a.map((v, i) => v - b[i]), plus = (a, b) => a.map((v, i) => v + b[i]);
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v));

export class Hoist {
  constructor({ basketAt, half }) {
    Object.assign(this, { o: basketAt, half, down: 0, rides: false, to: 0, waits: 0, speed: 0 });
  }

  rests(high) {
    if (!this.rides) this.down = high < this.o[1] - Lifts / 2 ? Lifts : 0;
  }

  takes([x, y, z]) {
    if (this.rides) return false;
    this.rests(y);
    if (Math.abs(x - this.o[0]) > this.half - 0.1 || Math.abs(z - this.o[2]) > this.half - 0.1 || Math.abs(y - this.o[1] + this.down) > 1.1) return false;
    return Object.assign(this, { rides: true, waits: 0, speed: 0, to: this.down > 0 ? 1 : -1 }) && true;
  }

  step(dt, body, [vx, vz]) {
    const reach = this.half - 0.32, x = Math.max(-reach, Math.min(reach, body.at[0] - this.o[0] + vx * dt)), z = Math.max(-reach, Math.min(reach, body.at[2] - this.o[2] + vz * dt)), left = this.to > 0 ? this.down : Lifts - this.down, gone = Lifts - left, pace = Lifts / (HoistLasts - 8);
    this.waits += dt;
    const wants = this.waits < HoistWaits ? 0 : pace * Math.min(1, 0.12 + gone / 7, 0.06 + left / 8);
    this.speed += Math.max((-dt * pace) / 1.4, Math.min((dt * pace) / 2.5, wants - this.speed));
    this.down = Math.max(0, Math.min(Lifts, this.down - this.to * this.speed * dt));
    body.at = [this.o[0] + x + 0.03 * Math.sin(this.waits * 0.9) * Math.min(1, this.down / 30), this.o[1] - this.down + 0.04, this.o[2] + z];
    Object.assign(body, { up: 0, stands: true, swims: false });
    const there = left < 0.02 && this.waits > HoistWaits + 1, begun = gone < 0.02 && this.waits < HoistWaits;
    if (there) this.speed = 0;
    const high = this.down < 1, off = high ? vz : -vz;
    if ((there || begun) && off > 0.4 && (high ? z : -z) > reach - 0.05) {
      this.rides = false;
      return { high };
    }
    return null;
  }
}

const Sags = 0.9;

export class Ways {
  constructor(ways) {
    Object.assign(this, { ways, last: null, under: 0 });
  }

  off([x, y, z]) {
    let best = null;
    for (const { half, line } of this.ways) for (let i = 1; i < line.length; i++) {
      const a = line[i - 1], b = line[i], dx = b[0] - a[0], dz = b[2] - a[2], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (z - a[2]) * dz) / (dx * dx + dz * dz || 1))), out = Math.hypot(a[0] + dx * t - x, a[2] + dz * t - z) - half, high = a[1] + (b[1] - a[1]) * t;
      if (Math.abs(y - high) < (out < 0 ? Sags : 0.55) && (!best || out < best.out)) best = { out, at: [a[0] + dx * t, high, a[2] + dz * t] };
    }
    return best;
  }

  stranded(dt, body) {
    const on = this.off(body.at);
    if (on && on.out < 0.5 && body.stands) Object.assign(this, { last: on.at, under: 0 });
    this.under = this.last && body.stands && body.at[1] < this.last[1] - Trapped && !(on && on.out < 1.2) ? this.under + dt : 0;
    return this.under > 0.9 ? this.last : null;
  }
}

const Stood = 350, Patient = 9000, Trapped = 1;

export class Mountain {
  constructor(first, { canvas, small, list }) {
    Object.assign(this, { canvas, small, place: first.place, pieces: [first], here: first, list, hoist: null, whole: 0 });
    first.drawn.mountain = this;
    this.way = first.drawn.peak;
  }

  get heaven() {
    return this.way.heaven;
  }

  async opens(still) {
    if (this.small && !location.hash.includes('great')) return;
    if (this.atOnce) return void (this.way.heaven = this.pieces[0].drawn.opens());
    const waits = (s) => new Promise((r) => setTimeout(r, s * 1000)), began = performance.now();
    while (still() && ((!this.whole && performance.now() - began < 60000) || !this.way.clouds.ready())) await waits(0.5);
    await waits(2);
    if (still()) this.way.heaven = this.pieces[0].drawn.opens();
  }

  at(piece = this.here) {
    return Zero[piece.key];
  }

  async stills(hurries) {
    const began = performance.now();
    let was = null, since = began;
    while (!hurries && performance.now() - began < Patient) {
      const now = performance.now(), at = this.here.body.at.join();
      if (at !== was) [was, since] = [at, now];
      if (now - since > Stood) return;
      await new Promise((r) => setTimeout(r, 50));
    }
  }

  async gathers(keys, onto = () => {}, hurries = false) {
    const { gl } = this.pieces[0].drawn;
    await ahead(gl, [...crownSources, ...peakSources, ...rockSources(this.small), ...rockSources(this.small), personBurning]);
    for (const key of keys) {
      const place = this.list.find((p) => p.key === key), town = await fetched(key, place.parts, () => {}, this.small ? 36 : 0, place.later);
      await this.stills(hurries);
      const drawn = new Drawn(this.canvas, this.small, this.pieces[0].drawn);
      await new Promise((r) => setTimeout(r, 0));
      drawn.mountain = this;
      drawn.take(town, key);
      const solid = new Solid(town), piece = { key, place, town, drawn, solid, body: new Body(solid, town.facts.water) };
      this.pieces.push(piece);
      if (town.facts.peak) Object.assign(this, { hoist: new Hoist(town.facts.peak), ways: new Ways(town.facts.peak.ways) });
      drawn.paintedFrom(key).catch((e) => console.error(e));
      town.follows?.().then(async (bytes) => {
        if (!bytes) return;
        await this.stills(hurries);
        drawn.comes(bytes);
        solid.gathers();
      });
      onto(piece);
    }
    this.whole = 1;
    await ahead(gl, [...belowSources, ...clothSources, ...clothSources]);
  }

  of(key) {
    return this.pieces.find((p) => p.key === key);
  }

  into(piece, from) {
    return less(plus(from, this.at()), this.at(piece));
  }

  fills(eye, ms) {
    let left = 0;
    if (this.hidden && eye[1] + this.at()[1] < 120) return 0;
    for (const p of this.pieces) {
      if (p === this.here) continue;
      const n = p.drawn.fill(this.into(p, eye), ms / Math.max(1, this.pieces.length - 1), p.solid);
      if (p.left && !n) p.drawn.sunWas = null;
      left += p.left = n;
    }
    return left;
  }

  crosses(body) {
    const { here } = this, w = plus(body.at, this.at());
    if (here.key === 'peak-hanging' && w[1] > 620 && w[2] > 709.2) return this.of('peak-crown');
    if (here.key === 'peak-crown' && w[1] < 630 && w[2] < 708.2 && body.stands) return this.of('peak-hanging');
    return null;
  }

  boards(body) {
    if (!this.hoist || this.here.key === 'peak-crown') return null;
    const piece = this.of('peak-hanging'), at = this.into(piece, body.at);
    return this.hoist.takes(at) ? { piece, at } : null;
  }

  sinks(all) {
    const [, y] = this.at();
    if (all.band) all.band = [all.band[0] - y, all.band[1] - y, all.band[2], all.band[3]];
    return all;
  }

  bank(eye) {
    if (!this.hoist) return null;
    const [x, y, z] = this.into(this.of('peak-hanging'), eye), [a, b, c] = this.hoist.o;
    return bankAt(y - 1.6 - b + Lifts, Math.hypot(x - a, z - c));
  }

  get hidden() {
    return !this.way.own?.clear && this.way.out <= 0;
  }

  sunken([, y]) {
    const top = cloudOn(this.way.day, this.way.t ?? 0), under = !top.clear && y > top.top + 12 ? top.top - 42 : -1e9;
    for (const p of this.pieces) p.drawn.sunk = under - this.at(p)[1];
  }

  others(all, eye, seen, h, counted, cam, t, shared) {
    if (this.hidden) return;
    const o = this.at(), near = this.pieces.filter((p) => p !== this.here).map((p) => [p, less(eye, less(this.at(p), o))]).sort((a, b) => b[0].key.localeCompare(a[0].key));
    for (const [p, e] of near) {
      const off = less(this.at(p), o), by = slid(off);
      p.drawn.counted = counted;
      p.drawn.beside({ ...all, eye: e, seen: times(seen, by), nearSun: times(all.nearSun, by), folkSun: times(all.folkSun, by), band: all.band && [all.band[0] - off[1], all.band[1] - off[1], all.band[2], all.band[3]] }, e, h, cam, t, shared);
    }
  }

  shades(h, still) {
    if (this.hidden) return;
    for (const p of this.pieces) if (p !== this.here) p.drawn.farShades(h, still);
  }
}
