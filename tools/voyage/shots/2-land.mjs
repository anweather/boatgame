// Aboard in the morning, from the helm: the friend at the bow looks out ahead, lifts an arm and points, and turns to say so; an island stands there.
import { mix, running, soft } from '../waves.mjs';

export const seconds = 5.4;

export function view(t) {
  const up = soft(0.7, 1.7, t), turn = soft(2.0, 2.9, t), sway = 0.6 * Math.sin(t * 1.9), hail = 0.02 * Math.sin(t * 9) * up * (1 - turn);
  return {
    clock: t, eye: [0.36, 1.0, -1.5], at: mix([0.45, 0.86, 2.5], [1.0, 0.88, 2.5], soft(0.6, 3.4, t)), fov: 66, light: 'low', lightOver: { sun: [13, 300], clouds: [0.45, 0.5, 9 + t * 0.015, 2] },
    waves: running([[20, 9, 0.06, 0.4], [55, 4.3, 0.022, 1.9], [350, 2.6, 0.013, 3.1], [80, 23, 0.12, 0.8]], t), raft: { steps: 2, days: 5, boom: 84, fill: 0.78 + 0.05 * Math.sin(t * 1.7), helm: 3 * Math.sin(t * 0.9), mark: 0 }, isle: 31, isleFar: 1050,
    people: [
      { own: true, dye: 0, hips: [0.36, 0.2, -1.62], yaw: 0, lean: 8, left: [0.03, 0.13, -1.32], right: [0.5, 0.32, -1.2], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98] },
      { dye: 1, hips: [0.62, 0.36, 0.78], yaw: mix(28, 44, turn), lean: mix(14, 2, up) + sway, left: [0.5, 0.42, 1.12], right: mix([0.86, 0.42, 1.06], [1.24, 0.98 + hail, 1.16], up), footLeft: [0.56, 0.03, 1.22], footRight: [0.86, 0.03, 1.2], headYaw: mix(-4, 112, turn), headPitch: mix(4, -3, up) },
    ],
  };
}
