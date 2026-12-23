// First light on an empty sea: a bare raft, somebody asleep on it, breathing; the eye drifts nearer.
import { mix, running, soft } from '../waves.mjs';

export const seconds = 8.6;

export function view(t) {
  const u = t / seconds, dawn = soft(0, 8.6, t), breath = 0.012 * Math.sin((t * 2 * Math.PI) / 4.2);
  return {
    world: true, clock: t, eye: mix([9.4, 1.25, -12.4], [3.8, 1.5, -5.0], u), at: mix([-0.3, 1.3, 0.2], [-0.15, 0.62, 0], u), fov: 40, light: 'dusk',
    lightOver: { sun: [mix(0.8, 3.2, dawn), 305], strength: mix(0.1, 0.85, dawn), colour: [1, 0.6, 0.4], high: mix([0.05, 0.09, 0.2], [0.2, 0.3, 0.5], dawn), low: mix([0.2, 0.19, 0.28], [0.8, 0.6, 0.52], dawn), glow: mix([0.24, 0.09, 0.07], [0.95, 0.45, 0.2], dawn), sky: mix([0.12, 0.15, 0.26], [0.33, 0.36, 0.5], dawn), side: mix([0.12, 0.12, 0.2], [0.36, 0.31, 0.35], dawn), deep: mix([0.004, 0.013, 0.024], [0.01, 0.034, 0.05], dawn), clouds: [0.4, 0.5, 4 + t * 0.012, 4], lit: 0 },
    waves: running([[20, 11, 0.06, 0.4], [55, 5.3, 0.022, 1.9], [350, 3.1, 0.013, 3.1], [80, 27, 0.13, 0.8]], t), raft: { steps: 0, days: 1, boom: 62, fill: 0.12 + 0.05 * Math.sin(t * 0.8), mark: 0 }, isle: -1,
    people: [{ bare: true, dye: 0, hips: [0.1, 0.2 + breath * 0.4, -0.15], yaw: 188, lean: 86 - breath * 60, headYaw: 14, headPitch: 74, left: [0.42, 0.12, -0.75], right: [-0.16, 0.16, -0.72], footLeft: [-0.08, 0.05, 0.62], footRight: [0.2, 0.05, 0.5] }],
  };
}
