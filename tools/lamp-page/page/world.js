// The page's own sea: where the two rafts begin and the four places one could mean, by where they stand (metres, x to the east, z to the north) and how wide and high they are.
export const Starts = [{ at: [0, 0], yaw: Math.PI / 2 }, { at: [1000, 0], yaw: -Math.PI / 2 }];
export const Places = [
  { id: 'rock', said: 'at the rock', at: [480, 330], round: 34, high: 74 },
  { id: 'sisters', said: 'under the two hills', at: [560, -390], round: 88, high: 46 },
  { id: 'tree', said: 'at the leaning tree', at: [130, -400], round: 24, high: 3.2 },
  { id: 'wreck', said: 'at the wreck', at: [890, 370], round: 17, high: 2 },
];
export const Reached = 45, Near = 110, Hut = { at: [512, -330], high: 9 };
export const Eye = 1.95, LampHigh = 1.55, StoodHigh = 1.15, Hung = [0.62, 0.95], WorldRadius = 2e6, Rows = 5, Turns = 0.7;

export const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);

export function swell(x, z, t) {
  return 0.22 * Math.sin(x * 0.11 + z * 0.05 - t * 0.9) + 0.13 * Math.sin(-x * 0.07 + z * 0.16 - t * 1.17 + 2) + 0.05 * Math.sin(x * 0.31 - z * 0.27 - t * 1.9);
}

export function hidden(from, to) {
  return Places.some((p) => {
    const dx = to[0] - from[0], dz = to[1] - from[1], l = dx * dx + dz * dz || 1, k = Math.max(0, Math.min(1, ((p.at[0] - from[0]) * dx + (p.at[1] - from[1]) * dz) / l)), d = Math.hypot(from[0] + dx * k - p.at[0], from[1] + dz * k - p.at[1]);
    return p.high * (1 - d / p.round) > 1.6 && far(to, p.at) > d + 0.5 && far(from, p.at) > d + 0.5;
  });
}
