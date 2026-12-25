// The seven views and the three lights (#1760). A view says what one stands on (the raft, the ship, or nothing: one flies), where, how high, which way one looks in degrees from north, and down or up. The lights are the walk page's own terms: the sun's height and bearing, its light, the sky's, the haze and the clouds, and how shut the sky is over the sea.
export const Views = [
  { on: 'raft', at: [-60, 95], way: 205, up: -13, turn: 8, back: 1.35 },
  { on: 'ship', at: [0, 0], channel: 0.36, up: -7 },
  { on: 'fly', at: [-150, 330], high: 40, way: 200, up: -19 },
  { on: 'fly', at: [-560, -720], high: 250, way: 28, up: -24 },
  { on: 'raft', spire: 0, from: [-40, -118], up: 13 },
  { on: 'raft', arch: 17, up: 11 },
  { on: 'fly', spire: 0, from: [-1330, -690], high: 9, up: 2, fov: 42 },
];
export const Lights = [
  { name: 'noon', high: 58, from: 205, sun: [1.85, 1.77, 1.62], mean: [0.28, 0.36, 0.48], rise: [0.14, 0.2, 0.31], high_: [0.12, 0.27, 0.56], low: [0.52, 0.67, 0.82], glow: [0.25, 0.22, 0.16], haze: 9000, clouds: [0.4, 0.55, 0.2, 0.4], shut: 0 },
  { name: 'low sun', high: 11, from: 262, sun: [2.1, 1.22, 0.6], mean: [0.25, 0.28, 0.37], rise: [0.05, 0.09, 0.17], high_: [0.16, 0.25, 0.46], low: [0.78, 0.6, 0.45], glow: [0.7, 0.4, 0.18], haze: 7000, clouds: [0.4, 0.5, 1.2, 0.1], shut: 0 },
  { name: 'overcast', high: 50, from: 205, sun: [0.34, 0.34, 0.33], mean: [0.62, 0.67, 0.72], rise: [0.2, 0.21, 0.22], high_: [0.5, 0.55, 0.6], low: [0.66, 0.7, 0.73], glow: [0.05, 0.05, 0.05], haze: 5200, clouds: [0.95, 0.7, 0.5, 0.8], shut: 0.9 },
];
