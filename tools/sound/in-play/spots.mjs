// Where to stand with shut eyes in the cities of the game, five spots each, in the city's own metres: the ears, the hour, the share of the open wind there (the shape's, as measured on the quarter as built: docs/design/cities/peak/sound.md), and what one must hear there, first and in this order of loudness (`first`) or at all (`hears`), and what one must not (`never`).
import { readFileSync } from 'node:fs';

const kept = JSON.parse(readFileSync(new URL('./hollow-comes.json', import.meta.url), 'utf8'));

function inTheCave(name, said, rest) {
  const frames = kept[name], at = (t) => frames[Math.min(frames.length - 1, Math.floor((t / (rest.seconds ?? 30)) * frames.length))];
  return { said, ear: (t) => at(t).ear, close: (t) => at(t).close, wind: (t) => at(t).draught, comes: (t) => at(t).comes, ...rest };
}

// How a sound comes in the water and into a bell, as DeepEars says it (core/Tests.Landplan/DeepEarsTests holds the numbers): the look is along the world's south, the town's own z.
const inTheDeep = (said, own, rest) => {
  const at = (t) => {
    const [x, y, z] = typeof own === 'function' ? own(t) : own;
    return [-x || 0, y, -z || 0];
  }, dry = rest.dry ?? 0;
  return { said, ear: at, faces: rest.looks ?? 180, close: dry, wind: 0, listens: { dry }, ...rest };
};

const ride = (t) => {
  const u = Math.min(1, t / 74), slow = 26 / 74, soft = (v) => Math.max(0, Math.min(1, v)) ** 2 * (3 - 2 * Math.max(0, Math.min(1, v)));
  return 742 * (1 - (u < slow ? 0.12 * (u / slow) : 0.12 + 0.88 * soft((u - slow) / (1 - slow))));
};
const hurries = (t) => (t >= 74 ? 0 : Math.min(1, (ride(t) - ride(t + 0.1)) / 2.05));

export const spots = {
  'peak-hanging': {
    basket: { said: 'in the basket, from the cloud to the boards', ear: (t) => [154, 5.64 - ride(t), 82.05], hour: 9, wind: (t) => (ride(t) > 330 ? 0.2 : 0.7), over: 0.9, gone: (t) => t, stirred: hurries, grey: (t) => Math.max(0, Math.min(1, (ride(t) - 330) / 55)), seconds: 80, hears: ['the drum that draws one up, and its brake', "one's own rope", 'the grey', 'drops off the basket', "the wind at one's ears"] },
    street: { said: 'the plank street, by the wall', ear: [143.5, 5.64, 92.3], hour: 17, wind: 0.11, over: 0.3, hears: ['the gutter along the street', 'somebody on the planks', 'single voices', 'ropes that hold houses'], never: ['the wind torn on edges'] },
    market: { said: 'the market', ear: [95, 13.6, 86], hour: 11, wind: 0.5, over: 0.2, hears: ["the market's murmur", 'single voices', 'cloth on the lines', 'a loom', "the wind at one's ears"] },
    lip: { said: 'the Lip, over the edge', ear: [23.2, 21.6, 111.2], hour: 18, wind: 0.78, over: 0.6, hears: ["the wind at one's ears", 'the wind torn on edges', "the drop's breath", "a big kite's line"] },
    homes: { said: "the goats' ledge, under the nets, before the wind wakes", ear: [104, 25.6, 93.4], hour: 7.2, wind: 0.2, over: 0.1, hears: ['the nets drip on the ledge', 'the runnels by the homes', 'goats on the roofs'], never: ['the wind torn on edges', 'thunder under the floor'] },
  },
  hollow: {
    crack: inTheCave('crack', 'the breathing crack, before the town is seen', { hour: 11, between: [-46, -26], hears: ["one's own breath, in", "one's own breath, out", 'the draught that hums in the crack', 'the town, all of it together'], never: ['the lake at its shore', 'the race'] }),
    ledge: inTheCave('ledge', 'the ledge, the town below', { hour: 11, faces: 52, between: [-39, -24], hears: ['the market', 'the town, all of it together', 'the smith', 'drops in the hall'], never: ["one's own breath, in"] }),
    light: inTheCave('light', 'the market as the Light goes through it', { hour: 12, lit: 1, light: [8, 3, 24], hears: ['the market in the Light', 'children in the Light', 'voices'], never: ['the smith'] }),
    lake: inTheCave('lake', 'the quay by the lake, at night', { hour: 0.5, between: [-42, -26], hears: ['the lake at its shore', 'water at the quay', 'drops far out on the lake'], never: ['the smith', 'voices'] }),
    river: inTheCave('river', 'on the raft from the fork down the quiet arm into the race', { hour: 12, seconds: 40, between: [-34, -18], hears: ['the race', "the race's own water", 'the fall'], never: ['the market'] }),
  },
  'the-deep': {
    wall: inTheDeep('over the edge at dusk, eight metres down', [20, -9, 4], { hour: 18, between: [-34, -16], hears: ['the reef crackles', 'the swell overhead', 'a snap by itself', "one's heart, slow"], never: ['the air in a bell', 'the long hum asks'] }),
    pens: inTheDeep('by the pens', [56, -11, -36], { hour: 11, between: [-38, -18], hears: ['fish that bite the coral', 'the reef crackles'], never: ['drops in a bell'] }),
    street: inTheDeep('the deep street, by the net mender', [-20, -22, 8], { hour: 11, seconds: 80, between: [-40, -18], hears: ["one's heart, slower", 'the net mender hums, and all pull', "the water's own body"], never: ["the waves' laps overhead"] }),
    current: inTheDeep('in the current', [30, -30, 10], { hour: 14, wind: 0.95, between: [-38, -16], hears: ['the current', "the current in one's ears"] }),
    bell: inTheDeep('up into a bell of air', [13.2, -38.6, 0.62], { hour: 11, dry: 1, gone: (t) => t, between: [-40, -18], hears: ["the water runs off one's head", 'and in', 'the air in a bell', 'drops in a bell', "one's breath in a bell, in"], never: ['the current', "one's heart, slower"] }),
  },
};
