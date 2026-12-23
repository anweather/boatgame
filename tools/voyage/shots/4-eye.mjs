// The eye: sun and blue straight over, a ring of white cloud all round, no wind; the raft lies on the long swell with her sail hanging, and the two of them look up.
import { mix, running, soft } from '../waves.mjs';

export const seconds = 5.2;

export function view(t) {
  const u = t / seconds;
  return {
    world: true, clock: t, eye: mix([5.0, 1.35, 5.4], [8.4, 2.3, 8.2], u), at: mix([-0.2, 1.7, 0], [-0.2, 3.1, 0], u), fov: 62, light: 'noon', wall: [0.3, -2.36, 2], lightOver: { clouds: [0, 0.5, 3, 8], high: [0.1, 0.32, 0.68], low: [0.5, 0.68, 0.84], sun: [58, 205] },
    waves: running([[20, 26, 0.3, 0.2], [45, 13, 0.07, 1.9], [340, 5.1, 0.015, 3.1], [70, 47, 0.42, 0.6]], t), rides: 0.9, raft: { steps: 8, days: 14, mark: 1, boom: 40 + 3 * Math.sin(t * 0.9), fill: 0.05 + 0.05 * Math.sin(t * 1.3), helm: 0 }, isle: -1,
    people: [
      { dye: 0, hips: [0.36, 0.2, -1.62], yaw: 0, lean: 4, left: [0.03, 0.13, -1.32], right: [0.5, 0.2, -1.2], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98], headYaw: 24 * soft(0.5, 2.5, t), headPitch: -22 * soft(0.3, 1.8, t) },
      { dye: 1, hips: [0.62, 0.36, 0.68], yaw: 60, lean: 0, left: [0.8, 0.4, 1.0], right: [0.95, 0.4, 0.6], footLeft: [0.98, 0.03, 0.9], footRight: [1.02, 0.03, 0.62], headYaw: 20 - 50 * soft(0.8, 3.6, t), headPitch: -30 * soft(0.2, 1.6, t) },
    ],
  };
}
