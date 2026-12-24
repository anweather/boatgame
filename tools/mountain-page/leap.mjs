// Takes the leap in a real browser: from the Lip to the lent wing by the page's own body, its bar taken, a run off the end, and the flight down by the friend's own steering (wing.js: steers) in quick time, with a picture at each stage; says where it ended. Usage: node tools/mountain-page/leap.mjs <folder> [--out made page's folder] [--size 800x450].
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), out = resolve(taken('out') ?? join(here, 'out')), size = (taken('size') ?? '800x450').split('x').map(Number), [folder] = args;
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened(out, 'the-way-up', { size, great: true });
const shot = async (name) => {
  await page.evaluate(() => (window.walk.state.walking = false));
  await page.screenshot({ path: join(folder, `${name}.png`), timeout: 60000 });
  await page.evaluate(() => (window.walk.state.walking = true));
};
await page.waitForFunction(() => window.walk?.mountain?.whole && window.walk.mountain.heaven?.ready, null, { timeout: 90000 });
await page.addStyleTag({ content: '#bar,#debug,#birds,#house{display:none!important}' });
console.log(await page.evaluate(async () => {
  const w = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r)), began = performance.now();
  w.goes('lip');
  w.mountain.heaven.clouds.come = 1;
  w.state.share = 0.4;
  w.body.set(34, 20.05, 111);
  w.state.t = w.state.want = 0.5;
  for (let i = 0; i < 14; i++) await turn();
  w.state.yaw = -1.45;
  w.state.pitch = -0.02;
  for (let i = 0; i < 4; i++) await turn();
  return `on the Lip after ${((performance.now() - began) / 1000).toFixed(0)} s in ${w.key}`;
}));
await shot('1-lent');
console.log(await page.evaluate(async () => {
  const w = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r)), began = performance.now();
  while (!w.wing && performance.now() - began < 25000) {
    const [x, , z] = w.body.at, dx = 31.1 - x, dz = 111.75 - z;
    w.state.yaw = Math.atan2(dx, dz);
    if (Math.hypot(dx, dz) > 0.4) w.state.keys.add('KeyW');
    else w.state.keys.delete('KeyW');
    await turn();
  }
  w.state.keys.delete('KeyW');
  for (let i = 0; i < 5; i++) await turn();
  return `the wing ${w.wing ? 'taken' : 'NOT taken'}, standing at ${w.body.at.map((v) => v.toFixed(1))}`;
}));
await shot('2-taken');
for (const [name, until] of [['3-off', 60], ['4-over', 330], ['5-within', 860], ['6-below', 1150], ['7-down', 1e5]]) {
  console.log(await page.evaluate(async ([until]) => {
    const { wing } = window.walk, { steers, Lip } = await import('./wing.js'), turn = () => new Promise((r) => requestAnimationFrame(r)), mind = (wing.auto ??= { over: 0 });
    wing.flownBy = (w, dt) => steers(w, [wing.raft.at[0], wing.raft.at[1]], wing.air, dt, mind);
    const from = Lip.y, began = performance.now();
    window.walk.state.keys.add('KeyW');
    while (performance.now() - began < 45000 && window.walk.wing === wing && wing.w.stage !== 3 && from - wing.w.at.y < until) {
      for (let k = 0; k < 24 && wing.w.stage !== 3 && from - wing.w.at.y < until; k++) wing.moves(0.05, false);
      await turn();
    }
    window.walk.state.keys.delete('KeyW');
    for (let i = 0; i < 6; i++) await turn();
    const p = wing.w.at;
    return `stage ${wing.w.stage}, end ${wing.w.end}, at ${[p.x, p.y, p.z].map((v) => v.toFixed(0))}, ${wing.spent.toFixed(0)} s flown, great ${!!wing.great?.shows}, ${Math.round(window.walk.drawn.counted.triangles / 1e3)}k`;
  }, [until]).catch((e) => e.message.slice(0, 400)));
  await shot(name);
}
console.log(await page.evaluate(async () => {
  const w = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r));
  w.wing?.place.home(1);
  for (let i = 0; i < 8; i++) await turn();
  return `home: ${w.key} at ${w.body.at.map((v) => v.toFixed(1))}, wing ${!!w.wing}`;
}));
await shot('8-home');
if (said.length) console.log([...new Set(said)].join('\n').slice(0, 1500));
await close();
