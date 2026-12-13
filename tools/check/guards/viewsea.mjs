// Guard (B411): a view given a wind is the same picture taken first and taken after a storm whose sky drives the sea (tools/views/near/b411-view-sea-views.txt); the number is the mean difference between the two, as the foam guard's (whitecaps taken back to back differ by about 0.3 there). When the view kept the wind's way and the swell the view before left, 9.2 (develop, 2026-12-12); since, 0.44 to 0.66.
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';
import { meanApart } from './foam.mjs';

export const viewsFile = path.join(root, 'tools', 'views', 'near', 'b411-view-sea-views.txt');
export const most = 2;

export function judged(apart) {
  return { value: apart, max: most, lines: [`first against after the storm: ${apart.toFixed(3)} mean difference${apart > most ? ' (too much)' : ''}`] };
}

const measured = (folder) => meanApart(path.join(folder, 'first.png'), path.join(folder, 'after.png'));

export default {
  name: 'viewsea',
  task: 'B411',
  what: 'a view given a wind the same picture taken first and after a storm whose sky drives the sea',
  unit: 'mean difference between the two',
  editor: false,
  build: true,
  order: 58,
  async run(ctx) {
    const folder = ctx.from ?? path.join(ctx.folder, 'takes');
    if (!ctx.from) await takeViews(viewsFile, folder);
    const r = judged(measured(folder));
    return { ...r, lines: [...r.lines, `pictures: ${folder}`], film: r.value > most ? folder : undefined };
  },
};

if (process.argv[1] === fileURLToPath(import.meta.url)) console.log(judged(measured(process.argv[2])));
