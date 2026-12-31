// The colour of each figure one can be, as what they leave behind wears it (a lantern, a float of glass).
import { Who } from './friends.js';

export const dyeOf = (who) => {
  const hex = Who[who]?.mark ?? '#f4d58a';
  return [1, 3, 5].map((i) => (parseInt(hex.slice(i, i + 2), 16) / 255) ** 2.2);
};
