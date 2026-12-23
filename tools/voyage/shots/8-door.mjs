// The Evening Door: far off through the arch the sun comes down and the ship rides against it; the eye draws back over the beach and the roofs until the whole village is there round its fire, and the light goes.
import { pathOf } from '../path.mjs';

export const seconds = 17.5, tree = 'rock', land = [300, 9, -10, -300, 50, -8, 'day:24 ship rock:<places>/rock-made,0'];
const way = pathOf([
  { t: 0, eye: [196, 5.5, 9], at: [-300, 44, -9], fov: 26 },
  { t: 0.35, eye: [226, 8.5, 9], at: [-300, 40, -9], fov: 34 },
  { t: 0.75, eye: [320, 19, 4], at: [-300, 20, -8], fov: 50 },
  { t: 1, eye: [368, 26, -4], at: [-300, 2, -9], fov: 54 },
]);

export function view(t) {
  const k = way(t / seconds), hour = 17.42 + Math.min(t, 14) * 0.0465 + Math.max(0, t - 14) * 0.09;
  return { ...k, hour: hour.toFixed(4), world: (2400 + t).toFixed(3), weather: 'humidity=0.12,wind=2', fire: 1 + 1.4 * Math.max(0, (t - 9) / 8.5) + 0.12 * Math.sin(t * 11.3) + 0.08 * Math.sin(t * 23.1), set: hour > 18.12 ? { _SunDisc: 0 } : {} };
}
