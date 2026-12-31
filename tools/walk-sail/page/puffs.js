// Gusts on the open sea: dark patches where the wind comes down harder, that drift the way it blows and are gone after a while. Where and when each lies is worked out from the sea's own clock and a grid over the world, so that every page has the same ones at the same places and nobody rolls for them; none is near a harbour. Whoever sails into one is carried faster (Afloat's `blown`). Pure sums.
export const Wide = 120, Lives = 46, Round = 21, Drifts = 2, Most = 4, Shore = 130, Runs = 0.8;
const part = (v) => v - Math.floor(v), mixed = (a, b, c, salt) => part(Math.sin(a * 127.1 + b * 311.7 + c * 74.7 + salt * 41.3) * 43758.5453), smooth = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v));

function puffOf(a, b, time, wind, heads) {
  const late = mixed(a, b, 0, 1) * Lives, turn = Math.floor((time + late) / Lives), old = time + late - turn * Lives, l = Math.hypot(...wind) || 1, from = [(a + 0.2 + 0.6 * mixed(a, b, turn, 2)) * Wide, (b + 0.2 + 0.6 * mixed(a, b, turn, 3)) * Wide], [x, z] = from.map((v, k) => v + (wind[k] / l) * Drifts * (old - Lives / 2));
  if (heads.some((h) => Math.hypot(h[0] - x, h[1] - z) < Shore)) return null;
  return [x, z, Round * (0.8 + 0.4 * mixed(a, b, turn, 4)), smooth(old / 6) * smooth((Lives - old) / 6)];
}

export function puffsNear([x, z], time, wind, heads) {
  const all = [], [i, j] = [Math.floor(x / Wide), Math.floor(z / Wide)];
  for (let a = i - 2; a <= i + 2; a++) for (let b = j - 2; b <= j + 2; b++) {
    const p = puffOf(a, b, time, wind, heads);
    if (p && p[3] > 0) all.push(p);
  }
  return all.sort((p, q) => Math.hypot(p[0] - x, p[1] - z) - Math.hypot(q[0] - x, q[1] - z)).slice(0, Most);
}

export const blowsAt = (puffs, [x, z]) => Math.max(0, ...puffs.map(([a, b, round, much]) => (Math.hypot(a - x, b - z) < round * Runs ? much : 0)));
