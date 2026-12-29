// Pictures of the page of finding the way, at eye height, one a place and a few with things in the hand. Usage: node tools/way-page/look.mjs <folder> [place ...] [--sharp (twice the dots, for people)] [--phone]
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { createRequire } from 'node:module';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), folder = resolve(args.find((a) => !a.startsWith('--'))), asked = args.filter((a) => !a.startsWith('--')).slice(1), sharp = args.includes('--sharp'), phone = args.includes('--phone');
export const Shots = {
  slip: '', evening: '', noon: '', foam: '', cloud: '', dusk: '', night: '', grey: '', raised: '',
  board: `way.opens('noon'); way.does.board(); const n = way.now; way.held.turn = ((-n.heading + 540) % 360) - 180; way.held.notches = [n.bearing]; way.me.pitch = -0.72;`,
  peg: `way.opens('night'); way.held.pegs = [((-way.now.heading + 540) % 360) - 180]; way.me.pitch = -0.02;`,
  friend: `way.opens('dusk'); way.does.friend(); way.me.z = 0.9; way.me.x = -0.9; way.me.yaw = 160; way.me.pitch = -0.06;`,
  home: `way.opens('evening'); way.runs(24); way.me.yaw = ((way.now.home.way.x * 0 + Math.atan2(way.now.home.way.x, way.now.home.way.y) * 180 / Math.PI) - way.now.heading + 540) % 360 - 180; way.me.pitch = 0.02;`,
  stream: `way.opens('foam'); way.runs(4); way.me.yaw = 60; way.me.pitch = -0.16;`,
  streamlater: `way.runs(1.2);`,
  birds: `way.opens('dusk'); way.me.z = 2.2; way.me.yaw = -12; way.me.pitch = 0.1; way.runs(1);`,
  birdslater: `way.runs(1.5);`,
  down: `way.opens('foam'); way.me.pitch = -0.2;`,
  sail: `way.opens('noon'); way.me.pitch = 0.05; way.me.yaw = 12;`,
};

mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: phone ? { width: 390, height: 844 } : { width: 1280, height: 720 }, deviceScaleFactor: sharp ? 2 : 1 }), faults = [];
page.on('pageerror', (e) => faults.push(e.message)); page.on('console', (m) => { if (m.type() === 'error') faults.push(m.text()); });
await page.goto(pathToFileURL(join(here, 'out/finding-the-way.html')).href);
await page.waitForTimeout(300);
if (faults.length) { console.error(faults.join('\n')); process.exit(1); }
await page.evaluate((s) => { window.sharp = s; window.way.still(); }, sharp ? 2 : 1);
for (const name of asked.length ? asked : Object.keys(Shots)) {
  const told = await page.evaluate(([name, does]) => { if (does) new Function(does)(); else way.opens(name); if (name !== 'slip') way.runs(0.5); way.draws(); const n = way.now; return { hour: n.signs.hour.toFixed(1), heading: Math.round(n.heading), look: Math.round(way.me.yaw), overcast: n.signs.overcast.toFixed(2), land: n.signs.landAway | 0, foam: [n.signs.foamAway | 0, ...way.line().map((v) => +v.toFixed(2))], birds: +n.signs.birds.toFixed(2), home: +n.home.birds.toFixed(2) }; }, [name, Shots[name] ?? '']);
  if (!phone) await page.evaluate(() => document.body.classList.add('bare'));
  await page.screenshot({ path: join(folder, `${name}${phone ? '-phone' : ''}.${sharp ? 'jpg' : 'png'}`), ...(sharp ? { type: 'jpeg', quality: 84 } : {}) });
  console.log(name, JSON.stringify(told));
}
await browser.close();
if (faults.length) { console.error(faults.join('\n')); process.exit(1); }
