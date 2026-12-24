// How the people of the third note hold themselves (brief 351): hauling a net in time, a hand on one's breastbone, a hand on a shut door, leaning to whoever stayed. Laid beside the reef people's other moves (moves.js), for the page (seen.js) and for the game's file of them (tools/deep-page/folk.mjs).
import { Water } from '../moves.js';
import { about } from '../turns.js';

const pitch = (a) => about([1, 0, 0], a), sin = Math.sin;
Water.hauling = (b, t, o) => {
  const u = b.haul ?? 0;
  b.rest().floats(t, 0.6, o).turn(1, pitch(0.34 - 0.42 * u)).spine(0.12 - 0.3 * u).turn(22, pitch(0.3 - 0.3 * u)).solve().treads(t, 0.7, o);
  for (const s of [0, 1]) b.arm(s, [0.02, -0.72 + 0.34 * u + (s ? 0.12 : 0), 0.62 - 0.2 * u], [0.9, -0.3, -0.5], { along: [-0.2, -0.75 + 0.6 * u, 0.6], palm: [-0.8, -0.2, 0.2], curl: 1.1 });
  return b;
};
Water['a hand on the breastbone'] = (b, t, o) => {
  const u = b.haul ?? 0;
  b.rest().floats(t, 0.5, o).solve().treads(t, 0.8, o).sculls(0, t, o);
  return b.arm(1, [0.3 - 0.4 * u, -0.7 + 0.42 * u, 0.24 + 0.1 * u], [0.9, -0.6, 0], { along: [-0.4 - 0.5 * u, 0.1, 0.4 * (1 - u)], palm: [0, -0.3, -1], curl: 0.2 + 0.9 * u });
};
const sits = (b, t, o, bows) => {
  const g = sin(t * 0.9 + o) * 0.5;
  b.rest();
  b.hips = [0, -b.joints[2][1] + 0.3 * b.k, -0.05 * b.k];
  b.turn(1, pitch(0.04 + 0.02 * g)).spine(0.18 + 0.25 * bows + 0.02 * g).turn(21, pitch(0.1 * bows)).turn(22, pitch(0.35 * bows)).solve();
  b.leg(0, [0.05, -0.34, 0.56], [0.1, 1, 0.5], [0.1, -0.75, 0.7]);
  return b.leg(1, [0.05, -0.62, 0.62], [0.1, 1, 0.5], [0.1, -0.5, 0.9]);
};
Water['a hand on the shut door'] = (b, t, o) => {
  sits(b, t, o, 1);
  b.arm(0, [-0.1, -0.42, 0.42], [0.9, -0.5, 0], { along: [-0.8, -0.1, 0.4], palm: [0, -0.9, -0.3], curl: 0.4 });
  return b.arm(1, [-0.05, 0.22 + 0.01 * sin(t), 0.94], [0.8, -0.8, 0], { along: [0, 0.97, 0.2], palm: [0, -0.2, 1], curl: 0.05 });
};
Water['leaning to whoever stayed'] = (b, t, o) => {
  sits(b, t, o, 0.15);
  b.turn(22, about([0, 0, 1], 0.24)).solve(21);
  b.arm(0, [-0.05, -0.5, 0.42], [0.9, -0.5, 0], { along: [-0.8, -0.1, 0.4], palm: [0, -0.9, -0.3], curl: 0.4 });
  return b.arm(1, [0.22, -0.3 + 0.01 * sin(t), 0.78], [0.7, -0.8, -0.2], { along: [0.15, 0, 1], palm: [-0.1, 1, 0.1], curl: 0.16 });
};
