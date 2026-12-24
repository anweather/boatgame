// One who stands on the peak and listens: where the ears are, which way they look, which hour it is, and what the walking page's own sound.js makes of it, with the wind from the place's shape. The page and the measuring tool (listen.mjs) both hear by this.
import { Ears } from './sound.js';
import { airAt, boxes, underfoot } from './wind.js';

export class Stander {
  constructor(context, { town, buffers }, shape) {
    this.places = shape.places;
    this.reach = boxes(Object.values(shape.solid));
    this.ears = new Ears(context, town, buffers, { rooms: [], canopies: [] });
    this.town = town;
    this.at = [...shape.places[0].at];
    this.turned = 0;
  }

  stands(key) {
    const p = this.places.find((q) => q.key === key);
    this.at = [...p.at];
    this.turned = p.turned;
  }

  hears(hour, clock, at) {
    const way = (this.turned * Math.PI) / 180;
    this.wind = airAt(this.town.wind, this.at, this.reach, hour, clock);
    this.ears.hear(this.at, [Math.sin(way), 0, Math.cos(way)], { clock, hour, ...this.wind }, at);
  }

  steps(at) {
    const feet = [this.at[0], this.at[1] - 1.6, this.at[2]];
    this.ears.walk(feet, 0, 1, false, underfoot(feet, this.reach), at);
  }
}
