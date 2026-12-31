// Pictures and films of the page falling-water with no person there, and what the browser complained of. Usage: node tools/falling-water/shot.mjs <folder> <round>/<fall>/<metres or photo>/<light>[/<seconds>] ... [--size 960x540] [--film <frames> (60 a second)] [--might 1] [--peat 0.6] [--eye x,y,z,yaw,pitch (metres and radians; every fall lands near 0,0,1.5 and runs toward +z)].
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { here } from './make.mjs';

const { chromium } = createRequire(import.meta.url)('playwright'), args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d);
const size = taken('size', '960x540').split('x').map(Number), film = Number(taken('film', 1)), might = Number(taken('might', 1)), peat = Number(taken('peat', 0.6)), eye = taken('eye')?.split(',').map(Number), folder = args.shift();
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width: 1280, height: 900 } }), wrong = [];
page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
page.on('pageerror', (e) => wrong.push(String(e)));
await page.goto(`file://${resolve(here, 'out/falling-water.html')}`);
await page.waitForFunction(() => window.water?.state.drawn > 1 || document.querySelector('#wait').textContent, null, { timeout: 60000 }).catch(() => {});
const trouble = await page.evaluate(() => document.querySelector('#wait').textContent);
if (trouble) {
  console.log(trouble.slice(0, 3000));
  await browser.close();
  process.exit(1);
}
for (const one of args) {
  const [round, fall, far, light, clock = 40] = one.split('/');
  for (let k = 0; k < film; k++) {
    const data = await page.evaluate(async (o) => {
      const { state } = window.water;
      Object.assign(state, o, { still: true, held: true });
      await window.water.readied(o.round);
      window.water.goes();
      if (o.eye) [state.at, state.yaw, state.pitch] = [o.eye.slice(0, 3), o.eye[3], o.eye[4]];
      window.water.draws();
      return document.querySelector('#view').toDataURL('image/png');
    }, { round, fall, far, light, clock: Number(clock) + k / 60, size, might, peat, eye });
    writeFileSync(join(folder, `${[round, fall, far, light].join('-')}${film > 1 ? `-${String(k).padStart(3, '0')}` : ''}.png`), Buffer.from(data.split(',')[1], 'base64'));
  }
}
console.log(`${args.length} drawn; ${wrong.length ? [...new Set(wrong)].join('\n').slice(0, 3000) : 'nothing wrong'}`);
await browser.close();
