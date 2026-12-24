// The days after those told beforehand, worked out beside the page by the game's own weather while one is there: a row at a time, in order, three days ahead of nobody.
import * as rules from './weather.js';
import { rowsOf } from './row.js';

onmessage = async ({ data: { seed, from, each, k } }) => {
  const worlds = await (await fetch('worlds.json')).json(), { row } = rowsOf(rules, worlds);
  const next = (at) => {
    postMessage({ k: at, row: row(seed, from + at * each) });
    if (at < k + 960) setTimeout(() => next(at + 1), 20);
  };
  next(k);
};
