import { airBox, halved } from './light.8a1e551f76.js';

onmessage = ({ data: { town, small } }) => {
  const box = airBox({ ...town, section: () => town.seen });
  if (small) box.half = halved(box);
  postMessage(box, [box.light.buffer, box.way.buffer, ...(box.half ? [box.half.data.buffer] : [])]);
};
