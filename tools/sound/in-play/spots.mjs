// Where to stand with shut eyes in the cities of the game, five spots each, in the city's own metres: the ears, the hour, the share of the open wind there (the shape's, as measured on the quarter as built: docs/design/cities/peak/sound.md), and what one must hear there, first and in this order of loudness (`first`) or at all (`hears`), and what one must not (`never`).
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
};
