// A sea comes aboard: it rises ahead under the sail, breaks over the bow and comes down the deck at whoever is steering, and the shot ends in the white of it.
import { mix, running, soft } from '../waves.mjs';

export const seconds = 2.2;

export function view(t) {
  const hit = 1.3, along = mix(8.4, 1.9, Math.min(1, t / hit)) - Math.max(0, t - hit) * 2.35, after = Math.max(0, t - hit), burst = t < hit - 0.12 ? 0 : 1.7 * Math.min(1, (t - hit + 0.12) / 0.3), blow = Math.exp(-after * 3) * (t > hit ? 1 : 0);
  const pitch = -9 * soft(0.3, hit, t) + 15 * soft(hit + 0.05, hit + 0.75, t) - 5 * soft(2.1, 3.0, t), shake = 0.05 * blow * Math.sin(t * 41);
  return {
    clock: t + 4.2, eye: [0.36, 1.0, -1.5], at: [0.12 + shake, 0.78 + shake, 2.2], fov: 74, light: 'storm', wall: [2.2, 0.06, 1], lightOver: { deep: [0.01, 0.04, 0.048], strength: 0.12, sky: [0.4, 0.46, 0.51], side: [0.34, 0.4, 0.44], haze: [150, 14] },
    waves: running([[20, 14, 0.32, 0.2], [45, 6.5, 0.12, 1.9], [340, 4.1, 0.06, 3.1], [10, 31, 0.5, 0.6]], t + 4.2), rides: 0.75, lift: -0.1, pitch, roll: 3.5 * Math.sin(t * 2.1),
    ridge: [15, along, 0.75 + 0.5 * (1 - Math.min(1, t / hit)), 1.75 * soft(-0.9, 1.1, t) * (1 - 0.1 * soft(hit + 0.3, 2.5, t))], spray: burst > 0 ? 3400 : 0, burst: burst * (1 - 0.25 * soft(0.3, 1.4, after)), fallen: 4.2 * after * after * 0.4, sprayFrom: [0, 0.2, 1.9 - after * 1.6],
    raft: { steps: 8, days: 14, mark: 1, over: t > hit ? 0.3 : -1, boom: 80 + 6 * Math.sin(t * 7), fill: 0.95 - 0.4 * Math.max(0, Math.sin(t * 8)), helm: -8 }, foam: 0.3, isle: -1, rain: 3800,
    people: [
      { own: true, dye: 0, hips: [0.36, 0.2, -1.62], yaw: 0, lean: 8, left: [0.03, 0.13, -1.32], right: [0.5, 0.32, -1.2], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98] },
      { dye: 1, hips: [0.62, 0.36, 0.6], yaw: 18, lean: 38 + 10 * soft(1.0, 1.4, t), left: [0.3, 0.16, 0.86], right: [0.9, 0.3, 0.86], footLeft: [0.46, 0.03, 1.04], footRight: [0.8, 0.03, 1.02], headYaw: 0, headPitch: 34 },
    ],
  };
}
