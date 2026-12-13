// Guard (T65): two golden views taken alone and in the whole set are the same picture, the night to the north and the storm's edge (tools/check/golden-views.txt); the number is the larger mean difference of the two. When a view kept the wake, the calm and the sky's reflection the views before it left, the storm's edge was 2.4 apart and the night 0.6 (develop, 2026-12-12); since, 0.37 and 0.08.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';
import { meanApart } from './foam.mjs';

export const viewsFile = path.join(root, 'tools', 'check', 'golden-views.txt');
export const watched = ['night-north', 'storm-edge'];
export const most = 1;

export function judged(apart) {
  const worst = apart.reduce((w, p) => (p.mean > w.mean ? p : w), { mean: 0 });
  return {
    value: worst.mean,
    max: most,
    lines: apart.map((p) => `${p.name} alone against in the set: ${p.mean.toFixed(3)} mean difference${p.mean > most ? ' (too much)' : ''}`),
  };
}

const measured = (folder) => watched.map((name) => ({ name, mean: meanApart(path.join(folder, 'set', `${name}.png`), path.join(folder, name, `${name}.png`)) }));

export default {
  name: 'alone',
  task: 'T65',
  what: 'the night to the north and the storm\'s edge the same picture taken alone and in the golden set',
  unit: 'mean difference, alone against in the set',
  editor: false,
  build: true,
  order: 59,
  async run(ctx) {
    const folder = ctx.from ?? path.join(ctx.folder, 'takes');
    if (!ctx.from) {
      fs.rmSync(folder, { recursive: true, force: true });
      await takeViews(viewsFile, path.join(folder, 'set'));
      for (const name of watched) await takeViews(viewsFile, path.join(folder, name), { only: [name] });
    }
    const r = judged(measured(folder));
    return { ...r, lines: [...r.lines, `pictures: ${folder}`], film: r.value > most ? folder : undefined };
  },
};

if (process.argv[1] === fileURLToPath(import.meta.url)) console.log(judged(measured(process.argv[2])));
