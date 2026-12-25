// The six views and the three lights (#1761). A view is from the raft: where, or how far into the cave, and which way one looks: at a place, or further along the cave or back out. The lights are the bank's page's own but for the low sun, which stands before the wall here.
export const Views = [
  { at: [70, -1000], look: [0, 0], up: 1, fov: 40 },
  { line: 9, look: [-160, -700], up: -9 },
  { at: [5, -34], look: [0, 0], up: 6 },
  { into: 17, look: 34, up: 4 },
  { into: 40, look: 22, up: 4 },
  { into: 70, look: 94, up: 11, turn: -30, fov: 78 },
];
export const Lights = [
  { name: 'noon', high: 58, from: 205, sun: [1.85, 1.77, 1.62], mean: [0.28, 0.36, 0.48], rise: [0.14, 0.2, 0.31], high_: [0.12, 0.27, 0.56], low: [0.52, 0.67, 0.82], glow: [0.25, 0.22, 0.16], haze: 12000, clouds: [0.4, 0.55, 0.2, 0.4], shut: 0 },
  { name: 'low sun', high: 11, from: 214, sun: [2.1, 1.22, 0.6], mean: [0.25, 0.28, 0.37], rise: [0.05, 0.09, 0.17], high_: [0.16, 0.25, 0.46], low: [0.78, 0.6, 0.45], glow: [0.7, 0.4, 0.18], haze: 9000, clouds: [0.4, 0.5, 1.2, 0.1], shut: 0 },
  { name: 'overcast', high: 50, from: 205, sun: [0.34, 0.34, 0.33], mean: [0.62, 0.67, 0.72], rise: [0.2, 0.21, 0.22], high_: [0.5, 0.55, 0.6], low: [0.66, 0.7, 0.73], glow: [0.05, 0.05, 0.05], haze: 6500, clouds: [0.95, 0.7, 0.5, 0.8], shut: 0.9 },
];
