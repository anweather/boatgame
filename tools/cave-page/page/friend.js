// Two friends on the test ground, each with one thing to do. One stands on a shelf nothing leads up to, with a torch of her own; come to its foot and she kneels and holds a hand down, and draws up whoever takes it. The other stands on the balcony with a rope; wait under him and he lets it down, and he holds while one climbs.
import { add, lerp, long, sub, unit } from './math.js';
import { A, V, gripOf } from './hall.js';
import { CaveTorch$ } from './rules.js';

export class Friend {
  constructor(told, place, i) {
    Object.assign(this, { told, place, at: told.at, way: unit(told.look), tall: 1.68, offers: 0, look: told.look, clock: i * 3.1, stride: 0, draws: 0 });
    if (told.does !== 'hand') return;
    this.palm = gripOf(['Palm', ...told.palm, ...told.palm, ...told.side]);
    this.palm.offered = false;
    place.grips.push(this.palm);
    this.torch = CaveTorch$.fresh();
    this.torch.seed = 5;
    this.torch.at = V(add(told.at, [0, 1.5, 0]));
  }

  step(dt, one, clock) {
    this.clock += dt;
    const { told } = this, me = A(one.body.at), eyes = A(one.body.Eyes), k = 1 - Math.exp(-dt * 3), gap = Math.hypot(me[0] - (this.palm ? told.palm[0] : A(this.place.ropes[told.rope].over)[0]), me[2] - (this.palm ? told.palm[2] : A(this.place.ropes[told.rope].over)[2])), below = me[1] < this.at[1] - 0.6;
    this.look = unit(lerp(this.look, long(sub(eyes, this.at)) < 7 ? unit(sub(eyes, add(this.at, [0, this.tall, 0]))) : told.look, k));
    if (this.palm) {
      const holds = one.hands.left.grip === this.palm || one.hands.right.grip === this.palm;
      this.offers += ((below && gap < 2.4 ? 1 : 0) - this.offers) * k;
      this.palm.offered = this.offers > 0.75;
      this.draws = holds && one.hands.climbs ? Math.min(told.at[1] - told.palm[1] + 0.05, this.draws + dt * 0.42) : Math.max(0, this.draws - dt * 0.8);
      this.reach = add(add(told.palm, [0, 0.62 * (1 - this.offers) + this.draws, 0]), [told.side[0], 0, told.side[2]], -0.3 * (1 - this.offers));
      this.palm.a = this.palm.b = V(this.reach);
      this.tall = 1.68 - 0.95 * this.offers;
      this.torch.left = Math.max(this.torch.left, 200);
      const r = [-this.way[2], 0, this.way[0]], hand = add(add(add(this.at, r, -0.36), this.way, 0.2), [0, this.tall * 0.62 + 0.1, 0]);
      this.hand = hand;
      this.torch.Step(Math.fround(dt), V(add(hand, [0, 0.38, 0])), V(this.place.airAt(hand)), false);
      return;
    }
    const rope = this.place.ropes[told.rope], held = rope.loads.length > 0;
    if (!held) rope.Lets(Math.fround((below && gap < 3.2 ? 0.8 : gap > 5 ? -0.35 : 0) * dt));
    this.offers += ((held ? 1 : 0) - this.offers) * k;
    this.tall = 1.68 - 0.3 * this.offers;
  }
}
