// How near people come to the eye that looks at them, between the page and the game's own rules (SolidFolk.cs and FolkManners.cs, D50, out of rules.js): who walks slows and stands before they are upon somebody, who stands gives half a step, and the one who looks is stopped by nobody and slides round them, at an arm's length where there is room and closer where there is not. Here is what hands the page's people and its ground over to them, how near a head is no longer drawn, and whether there is a way beyond, which only the page's own ground can say. Whoever stays where they are, seated above all, is solid besides (Firm): their seat and their knees are walked round, and only somebody shut in for some seconds is let past.
import { FolkManners$, SolidWalk$ } from './rules.js';
import { at3, faceIs } from './words.js';

export const Inside = 0.35, Inner = 0.3, Met = 1.7, FaceKept = SolidWalk$.FaceKept;

export const eyesOf = (c) => [c.at[0], c.at[1] + (c.low ?? 1.6), c.at[2]];
export const goesOn = (p, [x, y], pace, comer) => FolkManners$.GoesOn(at3(p), { x, y }, pace, at3(comer.at));

export function givesTo(p, comer, free) {
  const by = FolkManners$.GivesTo(at3(p), at3(comer.at), free);
  return by && [by.x, by.y];
}

export function opens(body, way) {
  const [x, y, z] = body.at, long = Math.hypot(way[0], way[1]) || 1;
  let up = y;
  for (const far of [0.35, 0.7, 1.05, 1.4]) {
    const px = x + (way[0] / long) * far, pz = z + (way[1] / long) * far, on = body.floor(px, pz, up + 0.45);
    if (on < up - 0.6 || body.held(px, on, pz).deep > 0.03) return false;
    up = on;
  }
  return true;
}

const Knees = { sit: [0.46, 0.28], floor: [0.5, 0.3], squat: [0.2, 0.34], work: [0.2, 0.34] };

const within = (v, x, z) => Math.hypot(v.last[0] - x, v.last[2] - z) < Inner;

export class Firm {
  static Round = 0.36;
  static Waits = 2.5;

  rounds(v) {
    const [x, , z] = v.last, legs = Knees[v.kind], yaw = v.figure.yaw;
    return [[x, z, Firm.Round], ...(legs ? [[x + Math.sin(yaw) * legs[0], z + Math.cos(yaw) * legs[0], legs[1]]] : [])];
  }

  holds(body, was, people, wish, dt) {
    const [, y] = body.at, long = Math.hypot(...wish), dir = long ? [wish[0] / long, wish[1] / long] : [0, 0];
    let met = false;
    for (const v of people) {
      if (v.way || !v.last || v.kind === 'swim' || Math.abs(v.last[1] - y) > 1.2 || Math.hypot(v.last[0] - body.at[0], v.last[2] - body.at[2]) > 1.3) continue;
      if (this.past === v || within(v, was[0], was[2])) {
        met = true;
        continue;
      }
      for (const [x, z, round] of this.rounds(v)) {
        const dx = body.at[0] - x, dz = body.at[2] - z, d = Math.hypot(dx, dz);
        if (d >= round) continue;
        const out = d > 1e-3 ? [dx / d, dz / d] : [-dir[0], -dir[1]], side = (this.side ??= Math.sign(out[1] * dir[0] - out[0] * dir[1]) || 1), slides = long ? Math.max(0, -(out[0] * dir[0] + out[1] * dir[1])) * long * dt * side : 0, by = Math.min(round - d, 3 * dt);
        if (!body.move(out[0] * by + out[1] * slides, out[1] * by - out[0] * slides)) this.side = -side;
        [met, this.last] = [true, v];
      }
    }
    if (!met) return void Object.assign(this, { side: undefined, past: null, shut: 0 });
    const went = (body.at[0] - was[0]) * dir[0] + (body.at[2] - was[2]) * dir[1];
    this.shut = long && Math.hypot(body.at[0] - was[0], body.at[2] - was[2]) < 0.2 * long * dt && went < 0.2 * long * dt ? (this.shut ?? 0) + dt : Math.max(0, (this.shut ?? 0) - dt);
    if (this.shut > Firm.Waits) [this.past, this.shut] = [this.last, 0];
  }
}

export class Slides {
  constructor() {
    this.walk = SolidWalk$.fresh();
    this.near = new Set();
    this.least = 0;
  }

  bent(body, low, wish, dt, people) {
    const { walk, near } = this, [x, y, z] = body.at;
    for (const v of people) {
      const f = v.figure, p = v.last, by = p && f.head && v.kind !== 'swim' && !within(v, x, z) && Math.abs(p[1] - y) <= 1.4 && Math.min(Math.hypot(f.head[0] - x, f.head[2] - z), Math.hypot(p[0] - x, p[2] - z)) <= Met;
      if (by) near.add(v), walk.Stand(v, [at3(p)], [faceIs(f)]);
      else if (near.delete(v)) walk.Stand(v, null);
    }
    if (!near.size) return wish;
    const to = walk.Step(at3(body.at), at3([wish[0] * dt, 0, wish[1] * dt]), dt, low, (way) => opens(body, [way.x, way.z]));
    for (const v of near) this.least = Math.max(this.least, walk.Given(v));
    return [to.x / dt, to.z / dt];
  }
}
