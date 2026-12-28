// Guard (#1779): no black in the sky beside land while the head turns quickly, 200 degrees a second past an island one way and the other in the game as played (tools/views/far/black-sky-views.txt); the number is the black dots above the horizon in all the frames, none allowed. The clouds left out behind land were once chosen by the depth of the frame before, and nothing that turns fast was looked at.
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { python, root } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';

export const viewsFile = path.join(root, 'tools', 'views', 'far', 'black-sky-views.txt');
export const turns = ['right', 'left'];
export const framesATurn = 60;

export function judged(counted) {
  const black = counted.reduce((sum, t) => sum + t.black.reduce((a, b) => a + b, 0), 0);
  const whole = counted.length === turns.length && counted.every((t) => t.black.length === framesATurn);
  return {
    value: whole ? black : NaN,
    max: 0,
    pass: whole && black === 0,
    lines: counted.map((t) => `turned ${t.name}: ${t.black.length} frames, ${t.black.filter((b) => b > 0).length} with black, at most ${Math.max(0, ...t.black)} dots`),
  };
}

export function blackIn(folder) {
  const py = `import sys, glob, os\nfrom PIL import Image, ImageChops\nfor f in sorted(glob.glob(os.path.join(sys.argv[1], "*.png"))):\n    p = Image.open(f).convert("RGB")\n    r, g, b = p.crop((0, 0, p.width, p.height * 11 // 20)).split()\n    print(sum(ImageChops.lighter(ImageChops.lighter(r, g), b).histogram()[:2]))`;
  return execFileSync(python, ['-c', py, folder], { encoding: 'utf8' }).trim().split(/\s+/).filter(Boolean).map(Number);
}

const measured = (folder) => turns.map((name) => ({ name, black: blackIn(path.join(folder, `${name}-film`)) }));

export default {
  name: 'black-sky',
  task: '#1779',
  what: 'no black in the sky beside land while the head turns at 200 degrees a second',
  unit: 'black dots above the horizon',
  editor: false,
  build: true,
  order: 59,
  async run(ctx) {
    const folder = ctx.from ?? path.join(ctx.folder, 'takes');
    if (!ctx.from) await takeViews(viewsFile, folder, { game: ['-all-new'] });
    const r = judged(measured(folder));
    return { ...r, lines: [...r.lines, `pictures: ${folder}`], film: r.pass ? undefined : folder };
  },
};

if (process.argv[1] === fileURLToPath(import.meta.url)) console.log(judged(measured(process.argv[2])));
