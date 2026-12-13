// Guard (B410): the storm at dawn comes out the same three times running in one run (tools/views/far/b410-rain-same-views.txt, horizon-views.txt's hz-0530-storm), its rain round the view, its spray and the wind's lines laid still from the views' own scatter; the number is the largest share of the picture (%) apart by more than 10 grey levels between any two of the three. Stepped by the frame's real time, 0.37 to 0.76% were (develop, 2026-12-12): the rain's drops and the wind's lines.
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, root } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';
import { pairs } from './foam.mjs';

export const viewsFile = path.join(root, 'tools', 'views', 'far', 'b410-rain-same-views.txt');
export const takes = ['storm-a', 'storm-b', 'storm-c'];
export const most = 0.05;
export const apartBy = 10;

export function judged(apart) {
  const worst = apart.reduce((w, p) => (p.share > w.share ? p : w), { share: 0 });
  return {
    value: worst.share,
    max: most,
    lines: apart.map((p) => `${p.a} against ${p.b}: ${p.share.toFixed(3)}% apart by more than ${apartBy}${p.share > most ? ' (too much)' : ''}`),
  };
}

export function shareApart(a, b) {
  const py = `import sys\nfrom PIL import Image, ImageChops\nx, y = (Image.open(f).convert("L") for f in sys.argv[1:3])\nh = ImageChops.difference(x, y).histogram()\nprint(100 * sum(h[${apartBy + 1}:]) / sum(h))`;
  return Number(execFileSync(here.python, ['-c', py, a, b], { encoding: 'utf8' }).trim());
}

const measured = (folder) => pairs(takes).map(([a, b]) => ({ a, b, share: shareApart(path.join(folder, `${a}.png`), path.join(folder, `${b}.png`)) }));

export default {
  name: 'rain',
  task: 'B410',
  what: 'the storm at dawn the same three times running in one run: its rain, spray and wind lines laid still',
  unit: '% of the picture apart between two takes',
  editor: false,
  build: true,
  order: 57,
  async run(ctx) {
    const folder = ctx.from ?? path.join(ctx.folder, 'takes');
    if (!ctx.from) await takeViews(viewsFile, folder);
    const r = judged(measured(folder));
    return { ...r, lines: [...r.lines, `pictures: ${folder}`], film: r.value > most ? folder : undefined };
  },
};

if (process.argv[1] === fileURLToPath(import.meta.url)) console.log(judged(measured(process.argv[2])));
