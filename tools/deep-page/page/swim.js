// A swimmer: the game's own body in the water (DeepSwim.cs, by rules.js), with its places as the page has them. No drawing here, so that its tests can swim it.
import { told, placed } from './solid.js';
import { DeepSwim$, DeepWish$ } from './rules.js';

export const Wide = DeepSwim$.Wide, Pace = DeepSwim$.Stroke;

export class Swimmer {
  constructor(solid, at) {
    Object.assign(this, { solid, at: [...at], going: [0, 0, 0], dry: null, run: { off: 9, line: 0 }, of: DeepSwim$.make(solid.rules, placed(at)) });
  }

  step(dt, { ahead = 0, side = 0, up = 0, yaw = 0, pitch = 0, hurry = false }) {
    const b = this.of, turn = 180 / Math.PI;
    this.solid.hangs();
    b.at = placed(this.at);
    b.going = placed(this.going);
    b.Step(dt, Object.assign(DeepWish$.fresh(), { ahead, side, up, yaw: yaw * turn, pitch: pitch * turn, hurry }));
    told(b.at).forEach((v, i) => (this.at[i] = v));
    this.going = told(b.going);
    this.run = { off: b.run.off, line: b.run.line, along: b.run.along, flow: told(b.run.flow) };
    this.dry = this.solid.bell(this.at) ?? null;
    return this;
  }
}
