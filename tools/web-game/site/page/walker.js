// Legs for the game's own people in the page: a body of the walk's own (walk-page's body.js) led to a spot on the ground, stepping aside when something is in the way, and what of the town is near it made firm in time. It knows nothing of who walks or why.
import { Body } from './body.js';

export const flatFar = (a, b) => Math.hypot(a[0] - b[0], a[a.length - 1] - b[b.length - 1]), around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

export class Walker {
  constructor(place, [x, z], yaw = 0) {
    this.place = place;
    this.body = new Body(place.solid, place.town.facts.water);
    this.yaw = yaw;
    this.stuck = this.tries = 0;
    this.firm(x, z);
    this.body.set(x, undefined, z);
  }

  get at() {
    return this.body.at;
  }

  firm(x, z) {
    const { solid, drawn } = this.place;
    for (const c of solid.near(x, z, 2)) if (!c.solid) drawn.near(c, solid);
  }

  puts([x, y, z]) {
    this.firm(x, z);
    this.body.set(x, y, z);
    this.stuck = 0;
  }

  turns(yaw, dt, quick = 5) {
    this.yaw += around(yaw - this.yaw) * (1 - Math.exp(-dt * quick));
  }

  faces([x, z], dt) {
    this.turns(Math.atan2(x - this.at[0], z - this.at[2]), dt);
  }

  stands(dt) {
    this.stuck = 0;
    this.body.step(dt, 0, 0, false);
  }

  walks([x, z], pace, dt, near = 0.35) {
    const [a, , b] = this.at, far = Math.hypot(x - a, z - b);
    if (far < near || (far < 4 && this.stuck > 2.5)) return this.stands(dt), true;
    if (this.stuck > 0.35) this.tries += dt;
    else if (this.stuck <= 0) this.tries = 0;
    const aside = this.stuck > 0.35 ? 1.3 * (Math.floor(this.tries / 1.6) % 2 ? -1 : 1) : 0, on = Math.atan2(x - a, z - b) + aside, by = Math.min(pace * dt, far);
    this.firm(a + Math.sin(on) * 0.6, b + Math.cos(on) * 0.6);
    this.body.step(dt, Math.sin(on) * by, Math.cos(on) * by, false);
    const went = Math.hypot(this.at[0] - a, this.at[2] - b);
    this.stuck = went < by * 0.35 ? this.stuck + dt : Math.max(0, this.stuck - dt * 0.5);
    this.turns(on, dt, 8);
    return false;
  }
}
