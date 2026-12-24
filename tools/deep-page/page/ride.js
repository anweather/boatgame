// The way down (brief 329): the bell is let down by those on deck, a pull at a time, one on its bench; the water climbs a little in it as it sinks; the rope stops over the town, and one dives out under the rim. It hangs there, and one may come back to its air. No drawing here.
export const Long = 27, Above = -2.7, Below = -10.9, Over = [27.5, 9.6];

const soft = (t) => t * t * (3 - 2 * t);

export class Ride {
  constructor(deep, begun = 0) {
    const f = deep.facts, z = f.edge[Math.round(Over[0] - f.solid.lo[0])] + Over[1];
    this.foot = [Over[0], z];
    this.t = begun;
    this.solid = deep.solid;
    this.goes(0);
  }

  get done() {
    return this.t >= Long;
  }

  low(t) {
    const u = Math.min(1, Math.max(0, (t - 2.2) / (Long - 2.2))), pulls = u * 11, i = Math.floor(pulls);
    return Above + (Below - Above) * (u >= 1 ? 1 : 0.35 * soft(u) + 0.65 * ((i + soft(Math.min(1, (pulls - i) / 0.82))) / 11));
  }

  goes(dt) {
    this.t += dt;
    const t = this.t, y = this.low(t), swing = 0.1 * Math.exp(-t / 30) + 0.025, at = [this.foot[0] + swing * Math.sin(t * 0.83), y + 0.02 * Math.sin(t * 1.1), this.foot[1] + swing * Math.cos(t * 0.71)], water = at[1] + 0.06 + 0.3 * (-y / (10 - y));
    this.solid.diving = { at, ship: [this.foot[0] - 1, 0.1, this.foot[1] + 5.2], skin: { at: [at[0], water, at[2]], wide: 1.29 - 0.17 * (water - at[1]), sits: 0.82, diving: true, stirred: 0.34 * Math.exp(-t / 3.2) } };
    return this.solid.diving;
  }

  get milky() {
    return 1 + 5 * Math.exp(-this.t / 4.5);
  }

  get seat() {
    const { at } = this.solid.diving;
    return [at[0] - 0.5, at[1] + 1.42, at[2] + 0.38];
  }
}
