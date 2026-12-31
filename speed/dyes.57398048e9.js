import { Who } from './friends.4264d2e067.js';

export const dyeOf = (who) => {
  const hex = Who[who]?.mark ?? '#f4d58a';
  return [1, 3, 5].map((i) => (parseInt(hex.slice(i, i + 2), 16) / 255) ** 2.2);
};
