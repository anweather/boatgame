// The wall of the great storm: the raft small on a dark sea and before her a cliff of rain as wide as the world, lightning in it, coming on.
import { mix, running, soft } from '../waves.mjs';

export const seconds = 4.4;
const flash = (t, at) => (t < at || t > at + 0.55 ? 0 : Math.exp(-(t - at) * 8) * (0.6 + 0.4 * Math.cos((t - at) * 52)) + 0.55 * Math.exp(-Math.abs(t - at - 0.24) * 34));

export function view(t) {
  const u = t / seconds, near = soft(-1, 5.2, t), one = flash(t, 0.8), two = flash(t, 2.55), lit = one + two, gust = soft(0, 0.9, t);
  return {
    world: true, clock: t, eye: mix([7.6, 1.9, -17.5], [6.2, 1.5, -14.6], u), at: mix([-0.6, 5.6, 6], [-0.8, 6.0, 6], u), fov: 54, light: 'storm', wall: [mix(0.42, 0.66, near), -0.1, 1], flash: one > two ? [one * 1.5, 0.27, 0.2, 3] : [two * 1.8, -0.42, 0.24, 11],
    lightOver: { sun: [24, 190], strength: mix(0.75, 0.3, near), colour: [1, 0.93, 0.82], high: [0.2, 0.25, 0.31], low: [0.5, 0.55, 0.57], sky: mix([0.5, 0.55, 0.6], [0.36, 0.42, 0.48], near).map((v) => v + 0.3 * lit), side: mix([0.42, 0.47, 0.5], [0.3, 0.35, 0.4], near).map((v) => v + 0.3 * lit), deep: [0.008, 0.03, 0.038], clouds: [0.8, 0.45, 2 + t * 0.1, 6], haze: [900, 80] },
    waves: running([[20, 19, 0.42, 0.2], [45, 7.5, 0.12, 1.9], [340, 4.1, 0.05, 3.1], [10, 38, 0.62, 0.6]], t), rides: 0.8, raft: { steps: 8, days: 14, mark: 1, boom: 76 + 6 * Math.sin(t * 5) * gust, fill: 0.95 - 0.45 * gust * Math.max(0, Math.sin(t * 6.3)), helm: -6 + 4 * Math.sin(t * 3) }, foam: 0.25, isle: -1, rain: Math.round(700 * soft(2.2, 4.4, t)),
    people: [
      { dye: 0, hips: [0.36, 0.2, -1.62], yaw: 0, lean: 8, left: [0.03, 0.13, -1.32], right: [0.5, 0.32, -1.2], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98] },
      { dye: 1, hips: [0.62, 0.36, 0.68], yaw: 20, lean: 12 + 10 * gust, left: [0.36, 0.46, 1.0], right: [0.86, 0.46, 0.98], footLeft: [0.5, 0.03, 1.16], footRight: [0.82, 0.03, 1.14], headYaw: -14, headPitch: -8 + 6 * gust },
    ],
  };
}
