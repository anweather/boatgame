// Stills of the page `a-day-above-the-clouds` at chosen seconds of a day, from a real browser with a software renderer: the clock is held at each second, a few dozen small frames let the clouds settle, then full-size ones are taken. Usage: node tools/above-page/stills.mjs <folder> <second>[:<az>,<up>] ... [--day 12] [--size 1600x900] [--frames 20]
import { mkdirSync } from 'node:fs';
import { join, resolve, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, or) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : or);
const tried = taken('try', ''), day = Number(taken('day', 12)), size = taken('size', '1600x900').split('x').map(Number), frames = Number(taken('frames', 20)), full = Number(taken('full', 6)), [folder, ...seconds] = args;
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened(join(here, 'out'), null, { size, screen: { width: 1600, height: 900 } });
const began = Date.now(), gone = () => `${((Date.now() - began) / 1000).toFixed(0)} s`;
await page.goto(`${page.url().split('#')[0]}#day=${day}`);
await page.reload();
await page.waitForFunction(() => window.walk?.state.day?.ready, null, { timeout: 180000 });
console.log(`ready ${gone()}`);
await page.evaluate(() => {
  const w = window.walk;
  w.state.share = 0.12;
  document.getElementById('front').remove();
  document.head.append(Object.assign(document.createElement('style'), { textContent: '#bar,#hint,#debug,#birds,#house,#wait{display:none!important}' }));
  Object.assign(w.state.day, { waits: false });
  w.state.day.sit();
});
for (const one of seconds) {
  const [second, look] = one.split(':'), t = Date.now();
  const facts = await page.evaluate(async ([second, look, frames, full, tried]) => {
    const w = window.walk, { day } = w.state, turn = () => new Promise((r) => requestAnimationFrame(r)), step = day.step;
    day.step = function (dt, now) {
      step.call(this, 0, now);
      if (tried) new Function('plan', 'day', 'w', tried)(this.plan, this, w);
      this.moves(0.5, now);
      this.company?.steps(this.number, this.gone, 0.5);
    };
    day.s = Number(second);
    day.turn = [0, 0];
    if (look) {
      const [az, up] = look.split(',').map((v) => (Number(v) * Math.PI) / 180);
      w.state.held = { eye: day.eye(0).eye, way: [Math.sin(az) * Math.cos(up), Math.sin(up), Math.cos(az) * Math.cos(up)], fov: 64 };
    } else w.state.held = null;
    w.state.share = 0.15;
    for (let i = 0, still = 0; i < 160 && still < 3; i++) {
      await turn();
      still = i > 3 && w.state.left < 5 && w.mountain.heaven?.ready && w.mountain.heaven.clouds.marched ? still + 1 : 0;
      if (w.mountain.heaven) w.mountain.heaven.much = w.mountain.heaven.clouds.come = 1;
    }
    w.state.share = 0.5;
    for (let i = 0; i < frames; i++) await turn();
    w.state.share = 1;
    w.mountain.heaven.clouds.forced = 0;
    for (let i = 0; i < full; i++) await turn();
    w.state.walking = false;
    day.step = step;
    return { hour: day.plan.hour.toFixed(2), left: w.state.left, triangles: w.drawn.counted.triangles, march: w.mountain.heaven.clouds.marched };
  }, [second, look, frames, full, tried]);
  await page.screenshot({ path: join(folder, `s${String(second).padStart(3, '0')}${look ? `-${look.replace(',', '_')}` : ''}.png`), timeout: 90000 });
  await page.evaluate(() => (window.walk.state.walking = true));
  console.log(one, JSON.stringify(facts), `${((Date.now() - t) / 1000).toFixed(0)} s`);
}
if (said.length) console.log([...new Set(said)].join('\n').slice(0, 3000));
await close();
