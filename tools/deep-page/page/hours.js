// The day of the city under the sea, from -1 (midnight) over 0 (noon) to 1 (midnight again): how long it takes, what it is called, when the street's lamps tire and somebody goes along and feeds them one after another, and where the herd is. Sums only, so that its tests can ask any hour.
export const Day = 15 * 60, LampFrom = 66, LampEvery = 8.9, Lamps = 13, Tires = 0.4, Feeds = 0.55, Fed = 0.73;

const soft = (a, b, v) => {
  const t = Math.min(1, Math.max(0, (v - a) / (b - a)));
  return t * t * (3 - 2 * t);
};
const Pasture = [[49, -8.4, -40], [47, -5.4, -35.5], [44, -7.4, -27], [37, -7.7, -18], [26, -7.7, -15.5]];

export const named = (h) => (h < -0.84 || h > 0.82 ? 'Night' : h < -0.45 ? 'Morning' : h < -0.12 ? 'Forenoon' : h < 0.14 ? 'Noon' : h < 0.5 ? 'Afternoon' : 'Dusk');

export const passes = (h, dt) => {
  const on = h + (2 / Day) * dt;
  return on > 1 ? on - 2 : on;
};

export function feeds(h) {
  if (h < Feeds || h > Fed) return null;
  const s = ((h - Feeds) / (Fed - Feeds)) * Lamps, i = Math.min(Lamps - 1, Math.floor(s)), t = s - i;
  return { x: LampFrom - LampEvery * (i - 1 + soft(0, 0.55, t)), rests: t > 0.55 };
}

export function burns(h) {
  const f = feeds(h), low = 1 - 0.86 * soft(Tires, Feeds - 0.02, h);
  if (f) return [f.x - 1.5, low, 0.55];
  return h > Fed || h < Tires ? [-999, 1, 0] : [999, low, 0];
}

export function pastured(h) {
  const goes = soft(-0.8, -0.62, h), back = soft(-0.3, -0.12, h), u = (goes - back) * (Pasture.length - 1), i = Math.min(Pasture.length - 2, Math.floor(u)), t = u - i, at = Pasture[i].map((v, k) => v + (Pasture[i + 1][k] - v) * t), sign = back > 0 ? -1 : 1, way = Pasture[i].map((v, k) => (Pasture[i + 1][k] - v) * sign), m = Math.hypot(...way);
  return { at, way: way.map((v) => v / m), out: soft(0, 0.5, u), moves: u > 0.02 && (h < -0.6 || h > -0.32) };
}
