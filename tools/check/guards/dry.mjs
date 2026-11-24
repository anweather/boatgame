// Guard (B301, wrapping tools/measure/boats/ship-dry.mjs): no sea drawn inside the ship, from stands in her lower deck, down her hatch and in her cabin, in three seas, level and heeled 15 degrees, from the build's own pictures; the number is the most of a view's pixels that are the sea's.
import path from 'node:path';
import { shipDry, SeaAllowed } from '../../measure/boats/ship-dry.mjs';

export default {
  name: 'dry', task: 'B301', what: 'no sea drawn inside the ship', unit: 'of a view the sea inside her', order: 64, build: true,
  async run(ctx) {
    const r = await shipDry(path.join(ctx.folder, 'take'));
    return { value: Number(r.most.toFixed(5)), max: SeaAllowed, pass: r.pass, lines: r.rows.filter((x) => x.missing || x.pixels).map((x) => (x.missing ? `${x.name}: no -nosea picture` : `${x.name}: ${x.pixels} pixels`)) };
  },
};
