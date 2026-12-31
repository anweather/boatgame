// How high the ground lies under a spot of the raft's sea, from the heights of every place that is there: each has a fine grid within a wide one, and where the wide grids of two islands lie over each other (home's reaches to the Smoking Mountain) the higher ground counts, or a raft would sail through the one that was asked second.
const Deep = -30;

function heightIn({ frame: f, grids }, x, y) {
  const dx = x - f.at[0], dz = y - f.at[1], u = f.side[0] * dx + f.side[1] * dz + f.middle[0], v = f.ahead[0] * dx + f.ahead[1] * dz + f.middle[1];
  for (const g of grids) {
    const a = (u - g.x) / g.step, b = (v - g.z) / g.step;
    if (!(a >= 0 && b >= 0 && a < g.wide - 1 && b < g.deep - 1)) continue;
    const i = a | 0, j = b | 0, s = a - i, t = b - j, k = j * g.wide + i, h = g.heights;
    return (h[k] * (1 - s) + h[k + 1] * s) * (1 - t) + (h[k + g.wide] * (1 - s) + h[k + g.wide + 1] * s) * t;
  }
  return Deep;
}

export function bedOf(grounds, x, y) {
  let best = Deep;
  for (const g of grounds) best = Math.max(best, heightIn(g, x, y));
  return best;
}
