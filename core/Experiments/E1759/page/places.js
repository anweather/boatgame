// Where one stands in each of the five places, and the three lights: noon, a low sun, after rain. An eye and what it looks at are the island's metres, x and z, the last the height over the ground there; the sun's bearing may be a place's own.
export const Places = [
  { name: 'a boulder slope', eye: [190, 40], at: [215, 75, 3], sun: [165, 118, 170] },
  { name: 'an outcrop on a hilltop', eye: [769, 132], at: [752, 119, 1.5], sun: [115, 95, 130] },
  { name: 'the foot of a broken cliff', eye: [122, 62], at: [88, 88, 7], sun: [150, 118, 150] },
  { name: 'a beach', eye: [-522, 371], at: [-540, 384, 0.2], sun: [185, 265, 200] },
  { name: 'the family side by side: broken, worn, weathered, a slab', eye: [-690.5, 90], at: [-711, 90, 0.3], fov: 46, sun: [150, 118, 150] },
  { name: 'a small cliff of nothing but this rock beside our broken cliff', eye: [236, -352], at: [214, -322, -1], sun: [130, 112, 135] },
];
export const Lights = [
  { name: 'noon', high: 56, from: 200, sun: [2.05, 1.94, 1.74], mean: [0.28, 0.35, 0.45], rise: [0.14, 0.2, 0.3], high_: [0.12, 0.27, 0.56], low: [0.52, 0.66, 0.8], glow: [0.25, 0.22, 0.16], haze: 5200, clouds: [0.42, 0.55, 0.2, 0.4], rained: 0 },
  { name: 'low sun', high: 13, from: 250, sun: [2.1, 1.22, 0.6], mean: [0.25, 0.28, 0.37], rise: [0.05, 0.09, 0.17], high_: [0.16, 0.25, 0.46], low: [0.78, 0.6, 0.45], glow: [0.7, 0.4, 0.18], haze: 4200, clouds: [0.4, 0.5, 1.2, 0.1], rained: 0 },
  { name: 'after rain', high: 34, from: 215, sun: [1.35, 1.3, 1.22], mean: [0.38, 0.43, 0.49], rise: [0.12, 0.14, 0.17], high_: [0.26, 0.33, 0.42], low: [0.6, 0.65, 0.69], glow: [0.14, 0.13, 0.1], haze: 2600, clouds: [0.75, 0.6, 0.7, 0.9], rained: 1 },
];
