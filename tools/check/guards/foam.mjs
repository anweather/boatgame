// Guard (B407): a view with foam comes out the same whatever came before it in the run. The built game takes the whitecaps golden view three times in one run (tools/views/near/b407-foam-same-views.txt), the first straight after the start; the number is the largest mean difference (0 to 255, grey) between any two of the three. Foam stepped by the frame's real time differed by up to 21 between two (develop, 2026-12-12).
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, root } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';

export const viewsFile = path.join(root, 'tools', 'views', 'near', 'b407-foam-same-views.txt');
export const takes = ['whitecaps-a', 'whitecaps-b', 'whitecaps-c'];
export const most = 2;

export function pairs(names) {
  const out = [];
  for (let i = 0; i < names.length; i++) for (let j = i + 1; j < names.length; j++) out.push([names[i], names[j]]);
  return out;
}

export function judged(apart) {
  const worst = apart.reduce((w, p) => (p.mean > w.mean ? p : w), { mean: 0 });
  return {
    value: worst.mean,
    max: most,
    lines: apart.map((p) => `${p.a} against ${p.b}: ${p.mean.toFixed(2)} apart${p.mean > most ? ' (too far)' : ''}`),
  };
}

export function meanApart(a, b) {
  const py = 'import sys\nfrom PIL import Image, ImageChops, ImageStat\nx, y = (Image.open(f).convert("L") for f in sys.argv[1:3])\nprint(ImageStat.Stat(ImageChops.difference(x, y)).mean[0])';
  return Number(execFileSync(here.python, ['-c', py, a, b], { encoding: 'utf8' }).trim());
}

export default {
  name: 'foam',
  task: 'B407',
  what: 'the whitecaps view the same three times in one run, whatever came before it',
  unit: 'mean difference between two takes',
  editor: false,
  build: true,
  order: 56,
  async run(ctx) {
    const folder = ctx.from ?? path.join(ctx.folder, 'takes');
    if (!ctx.from) await takeViews(viewsFile, folder);
    const apart = pairs(takes).map(([a, b]) => ({ a, b, mean: meanApart(path.join(folder, `${a}.png`), path.join(folder, `${b}.png`)) }));
    const r = judged(apart);
    return { ...r, lines: [...r.lines, `pictures: ${folder}`], film: r.value > most ? folder : undefined };
  },
};

if (process.argv[1] === fileURLToPath(import.meta.url)) console.log(judged(pairs(takes).map(([a, b]) => ({ a, b, mean: meanApart(path.join(process.argv[2], `${a}.png`), path.join(process.argv[2], `${b}.png`)) }))));
