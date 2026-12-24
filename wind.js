// The wind where one stands, for a place that knows its own (heard/<key>.json's `wind`: how strong by the hour, and from which bearing): the shape of the place says the rest by the game's own WindByShape.cs (out of rules.js). Whoever has the shape hands over `reach(from, way, most)`: how many metres from a point along a way to the first solid thing, `most` when there is none. Without it a place's wind sounds stay at their middle. By the same reach a floor with nothing under it answers a step hollow (underfoot). A place drawn in triangles hands over the body's own Solid instead (reachOf, boardsUnder); its walls are made ready a piece a turn as one comes near (learns), and the wind is taken again.
import { TownHearing$, WindByShape$ } from './rules.js';

const stood = { reach: null, known: 0, from: null, ear: null, is: null };

export const bearing = (wind, hour) => {
  const b = (TownHearing$.ShareAt(wind.from, hour) * Math.PI) / 180;
  return [Math.sin(b), 0, Math.cos(b)];
};

export function standing(ear, from, reach) {
  const near = (a, b, by) => a && Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]) < by;
  if (stood.reach !== reach || stood.known !== reach.known || !near(stood.ear, ear, 0.5) || !near(stood.from, from, 0.03)) Object.assign(stood, { reach, known: reach.known, ear: [...ear], from: [...from], is: WindByShape$.At(ear, from, reach) });
  return stood.is;
}

export function airAt(wind, ear, reach, hour, clock) {
  const here = globalThis.windHere, from = here ? [-here.toward[0], 0, -here.toward[1]] : bearing(wind, hour), { speed, over } = standing(ear, from, reach);
  return { air: (here ? Math.min(1.25, here.speed / 14) : TownHearing$.ShareAt(wind.day, hour)) * speed * TownHearing$.WindAt(clock), over, from };
}

export const underfoot = (feet, reach) => (reach([feet[0], feet[1] - 0.4, feet[2]], [0, -1, 0], 4) >= 4 ? 'hollow' : 'tuff');

const Piece = 3;

export function reachOf(solid) {
  const reach = (from, way, most) => {
    for (let at = 0; at < most; at += Piece) {
      const on = Math.min(most, at + Piece);
      if (solid.between(from.map((v, i) => v + way[i] * at), from.map((v, i) => v + way[i] * on))) return at + (on - at) / 2;
    }
    return most;
  };
  return Object.assign(reach, { known: 0 });
}

export function learns(reach, solid, drawn, at) {
  const lacks = solid.near(at[0], at[2], WindByShape$.Lee).filter((c) => !c.solid && !c.hour && !c.flora), next = lacks.find((c) => c.rock) ?? lacks[0];
  if (!next) return;
  drawn.near(next, solid);
  reach.known++;
}

export function boardsUnder(solid, feet) {
  const down = (dx, dz, a, b) => solid.between([feet[0] + dx, feet[1] + a, feet[2] + dz], [feet[0] + dx, feet[1] + b, feet[2] + dz]), stands = [[0, 0], [0.17, 0.05], [-0.05, 0.17]].filter(([x, z]) => down(x, z, 0.15, -0.03));
  for (const [x, z] of stands) if (down(x, z, -0.03, -0.5)) return down(x, z, -0.5, -4.5) ? 'boards' : 'hollow';
  return stands.length ? 'tuff' : 'hollow';
}

export function boxes(solid) {
  return (from, way, most) => {
    let best = most;
    for (const [lo, hi] of solid) {
      let enter = 0, leave = most;
      for (let i = 0; i < 3 && enter <= leave; i++) {
        if (Math.abs(way[i]) < 1e-9) {
          if (from[i] < lo[i] || from[i] > hi[i]) leave = -1;
          continue;
        }
        const s = (lo[i] - from[i]) / way[i], t = (hi[i] - from[i]) / way[i];
        enter = Math.max(enter, Math.min(s, t));
        leave = Math.min(leave, Math.max(s, t));
      }
      if (enter <= leave) best = Math.min(best, enter);
    }
    return best;
  };
}
