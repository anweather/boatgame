// How near people come to the eye that looks at them, between the page and the game's own rules (SolidFolk.cs and FolkManners.cs, D50, out of rules.js): who walks slows and stands before they are upon somebody, who stands gives half a step, and the one who looks is stopped by nobody and slides round them, at an arm's length where there is room and closer where there is not. Here is what hands the page's people and its ground over to them, how near a head is no longer drawn, and whether there is a way beyond, which only the page's own ground can say.
import { FolkManners$, SolidWalk$ } from './rules.js';
import { at3, faceIs } from './words.js';

export const { Clears, Gives, Back } = FolkManners$, Inside = 0.35, Met = 1.7, FaceKept = SolidWalk$.FaceKept;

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

export class Slides {
  constructor() {
    this.walk = SolidWalk$.fresh();
    this.near = new Set();
    this.least = 0;
  }

  bent(body, low, wish, dt, people) {
    const { walk, near } = this, [x, y, z] = body.at;
    for (const v of people) {
      const f = v.figure, p = v.last, by = p && f.head && v.kind !== 'swim' && Math.abs(p[1] - y) <= 1.4 && Math.min(Math.hypot(f.head[0] - x, f.head[2] - z), Math.hypot(p[0] - x, p[2] - z)) <= Met;
      if (by) near.add(v), walk.Stand(v, [at3(p)], [faceIs(f)]);
      else if (near.delete(v)) walk.Stand(v, null);
    }
    if (!near.size) return wish;
    const to = walk.Step(at3(body.at), at3([wish[0] * dt, 0, wish[1] * dt]), dt, low, (way) => opens(body, [way.x, way.z]));
    for (const v of near) this.least = Math.max(this.least, walk.Given(v));
    return [to.x / dt, to.z / dt];
  }
}
