// Strips of pictures of the trials (trials.mjs) as one sees them: the eye of each picture laid in the page itself for a town's trial, in the drawn yard for the yard's, today's numbers above and the felt ones below. A strip is `--many` pictures from `--from` seconds, `--every` sixtieths apart. Usage: node tools/walk-page/trials-film.mjs <the trials' folder> <strip.png> <trial> [--from 1.2] [--every 2] [--many 12] [--by felt]
import { execFileSync, spawn } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : usual);
const from = taken('from', '0').split(',').map(Number), every = Number(taken('every', 2)), many = Number(taken('many', 12)), bys = taken('by', 'today,felt').split(','), [folder, to, name] = args, size = [480, 300], shots = mkdtempSync(join(tmpdir(), 'strip-'));
const read = (by) => JSON.parse(readFileSync(join(folder, `${name}-${by}.json`), 'utf8')), { key } = read(bys[0]);

async function theYard() {
  const port = 8161, served = spawn(process.execPath, [join(here, '../walk-code/serve.mjs'), 'yard', '--quiet', '--port', String(port)], { stdio: ['ignore', 'pipe', 'inherit'] });
  await new Promise((done) => served.stdout.once('data', done));
  const browser = await createRequire(import.meta.url)('playwright').chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: size[0], height: size[1] } });
  await page.goto(`http://127.0.0.1:${port}/yard.html`);
  await page.waitForFunction(() => window.yard);
  await page.addStyleTag({ content: '#told,#drawer,#drawer-knob{display:none!important}' });
  return { page, lays: (r) => page.evaluate(([, x, y, z, yaw, pitch]) => window.yard.hold([x, y, z], (yaw * Math.PI) / 180, (pitch * Math.PI) / 180, { time: 0, tips: 0, swell: 0, tipped: null }), r), close: async () => (await browser.close(), served.kill()) };
}

async function aTown() {
  const { page, close } = await opened(join(here, 'out'), key, { size });
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#panel{display:none!important}' });
  return { page, close, lays: (r) => page.evaluate(async ([, x, y, z, yaw, pitch]) => {
    const w = window.walk, a = (yaw * Math.PI) / 180, u = (pitch * Math.PI) / 180, first = !w.state.held, turn = () => new Promise((r) => requestAnimationFrame(r));
    w.state.held = { eye: [x, y, z], way: [Math.sin(a) * Math.cos(u), Math.sin(u), Math.cos(a) * Math.cos(u)], fov: 64 };
    for (let i = 0; i < 300; i++) {
      await turn();
      if (i > (first ? 5 : 1) && !w.state.left && !w.drawn.opening) break;
    }
  }, r) };
}

const { page, lays, close } = key === 'yard' ? await theYard() : await aTown(), rows = [];
mkdirSync(dirname(resolve(to)), { recursive: true });
for (const [k, by] of bys.entries()) {
  const all = read(by).rows, begin = all.findIndex((r) => r[0] >= (from[k] ?? from[0])), strip = [];
  for (let i = 0; i < many; i++) {
    const r = all[Math.min(all.length - 1, begin + i * every)], file = join(shots, `${by}-${i}.png`);
    await lays(r);
    await page.screenshot({ path: file, timeout: 60000 });
    strip.push([file, `${r[0].toFixed(2)} s`]);
  }
  rows.push([by, strip]);
}
await close();
execFileSync('python3', ['-c', `
import json,sys
from PIL import Image,ImageDraw
rows=json.loads(sys.argv[1]);across=6;w,h=320,200
deep=sum((len(s)+across-1)//across for _,s in rows)
out=Image.new("RGB",(across*w,deep*h),"white");y=0
for by,strip in rows:
    for i,(f,t) in enumerate(strip):
        im=Image.open(f).convert("RGB").resize((w-2,h-2));d=ImageDraw.Draw(im);d.rectangle((0,0,96,14),fill="black");d.text((3,2),by+" "+t,fill="white")
        out.paste(im,((i%across)*w,y+(i//across)*h))
    y+=((len(strip)+across-1)//across)*h
out.save(sys.argv[2])`, JSON.stringify(rows), resolve(to)]);
console.log(`${to}: ${name}, ${rows.map(([b, s]) => `${b} ${s[0][1]} to ${s.at(-1)[1]}`).join('; ')}`);
