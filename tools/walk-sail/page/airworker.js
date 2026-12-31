// The other half of airbox.js, on another of the machine's cores: it sums the lamps' light in a town's air and hands the box back.
import { airBox, halved } from './light.js';

onmessage = ({ data: { town, small } }) => {
  const box = airBox({ ...town, section: () => town.seen });
  if (small) box.half = halved(box);
  postMessage(box, [box.light.buffer, box.way.buffer, ...(box.half ? [box.half.data.buffer] : [])]);
};
