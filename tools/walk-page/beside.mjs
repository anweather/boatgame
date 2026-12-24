// The page as it was beside the page as it is, from the same eyes: each view (as see.mjs takes them) from both folders, the old one left. What the old one showed is kept (build/was), for it does not change. Usage: node tools/walk-page/beside.mjs <key> <sheet.jpg> <old made page's folder> <view> [<view> ...] [--phone].
import { execFile, execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), phone = args.includes('--phone'), [key, sheet, old, ...views] = args.filter((a) => a !== '--phone'), work = mkdtempSync(join(tmpdir(), 'walk-beside-'));
const kept = join(here, 'build/was'), keeps = (v) => join(kept, `${createHash('sha1').update([key, v, phone, resolve(old)].join()).digest('hex')}.png`);
const taken = await Promise.all([['was', resolve(old)], ['now', join(here, 'out')]].map(([name, out]) => {
  mkdirSync(join(work, name));
  mkdirSync(kept, { recursive: true });
  const asked = views.filter((v) => name === 'now' || !existsSync(keeps(v)));
  if (name === 'was') for (const v of views) if (!asked.includes(v)) copyFileSync(keeps(v), join(work, name, `${v.split(':')[0]}.png`));
  if (!asked.length) return { stdout: 'kept' };
  return promisify(execFile)(process.execPath, [join(here, 'see.mjs'), key, join(work, name, 'sheet.jpg'), ...asked, '--each', '--out', out, ...(phone ? ['--phone'] : [])], { maxBuffer: 1e8 }).then((t) => {
    if (name === 'was') for (const v of asked) copyFileSync(join(work, name, `${v.split(':')[0]}.png`), keeps(v));
    return t;
  });
}));
taken.forEach((t, i) => console.log(`${i ? 'now' : 'was'}\n${t.stdout.trim()}`));
const names = views.map((v) => v.split(':')[0]), layout = `
import sys
from PIL import Image, ImageDraw
work, to, phone, names = sys.argv[1], sys.argv[2], sys.argv[3] == 'true', sys.argv[4:]
wide, tall = (390, 844) if phone else (960, 540)
rows = 1 if phone else len(names)
sheet = Image.new('RGB', ((2 * wide + 6) * (len(names) if phone else 1), (tall + 22) * rows), (20, 20, 20))
for i, name in enumerate(names):
    for k, side in enumerate(('was', 'now')):
        x, y = ((2 * wide + 6) * i + (wide + 2) * k, 0) if phone else ((wide + 6) * k, (tall + 22) * i)
        sheet.paste(Image.open(f'{work}/{side}/{name}.png').convert('RGB').resize((wide, tall), Image.LANCZOS), (x, y + 20))
        ImageDraw.Draw(sheet).text((x + 6, y + 4), f'{name}: {side}', fill=(230, 230, 230))
sheet.save(to, quality=88)`;
execFileSync('python3', ['-c', layout, work, resolve(sheet), String(phone), ...names], { stdio: 'inherit' });
rmSync(work, { recursive: true });
