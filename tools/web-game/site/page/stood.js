// Where one comes back to, whichever way one went (the page shut, the line cut, thrown out of the phone's memory, from the water or in the middle of a climb): where one last stood. That is the raft, where she lies now, or the last dry place; and whoever last stood on the raft but finds her gone or full gets the last dry place before her. The water is no place to come back to. It is looked at a few times a second and knows nothing of the page.
const Wet = 0.1, round = (list) => list.map((n) => Math.round(n * 100) / 100);

export const isDry = (body) => !!body?.stands && !body.swims && !(body.at[1] < body.water - Wet);

export class Stood {
  constructor() {
    Object.assign(this, { dry: null, aboard: null });
  }

  begins(mine) {
    if (this.dry || !mine) return;
    this.dry = mine.on ? (mine.dry ?? null) : mine.spot ? [mine.place, mine.spot] : null;
  }

  sees({ place, on = null, raft = 0, her = null, local = null, spot = null }) {
    if (on === 'raft' && her) this.aboard = { place, raft, her: round([her[0], her[1], her[2], 0]), local: round([local[0], local[2]]) };
    else if (this.aboard && raft) this.aboard = { ...this.aboard, raft, her: her ? round([her[0], her[1], her[2], 0]) : this.aboard.her, local: [0, -0.6] };
    if (!on && spot) Object.assign(this, { dry: [place, round(spot)], aboard: null });
  }

  get is() {
    const { dry, aboard: a } = this;
    if (a) return { place: a.place, on: 1, spot: a.her, raft: a.raft, local: a.local, ...(dry ? { dry } : {}) };
    return dry && { place: dry[0], on: 0, spot: dry[1] };
  }
}
