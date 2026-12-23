// A phone for somebody who cannot hold one: keeps the page open at a phone's size and does what a file of touches says, time standing still between them, so that one can think. Usage: node tools/walk-sail/stranger.mjs <folder> (then write touches into <folder>/do.json; see.png and done.json answer). A touch: {"fingers":[{"from":[90,640],"to":[90,560]}],"ms":1200} or {"tap":[195,420]} or {"taps":[195,420]} (two quick ones). What happened is kept, a line a touch, in <folder>/log.jsonl, for whoever set the trial.
import { appendFileSync, existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { opened } from './see.mjs';

const folder = process.argv[2], until = Date.now() + 100 * 60e3;
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened({ phone: true, share: 0.7 }), cdp = await page.context().newCDPSession(page), pause = (on) => page.evaluate((p) => void (window.sailing.state.paused = p), on), send = (type, points) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: points });
await page.addStyleTag({ content: '#debug{display:none!important}' });
const facts = () => page.evaluate(() => {
  const { me, state, crossing } = window.sailing, d = state.said, h = crossing.home.dockHead;
  return { clock: Math.round(state.clock * 10) / 10, on: me.on, holds: me.holds, at: [Math.round(d[0]), Math.round(d[2])], left: Math.round(Math.hypot(d[0] - h[0], d[2] - h[1])), speed: Math.round(Math.hypot(d[7], d[9]) * 10) / 10, sheet: Math.round(d[17]), best: Math.round(d[29]), oar: Math.round(d[16]), arrived: state.arrived, hint: document.getElementById('hint').classList.contains('on') ? document.getElementById('hint').textContent : '' };
});
async function seen(n) {
  await page.screenshot({ path: join(folder, 'see.png'), timeout: 60000 });
  await page.screenshot({ path: join(folder, `see-${String(n).padStart(3, '0')}.jpg`), type: 'jpeg', quality: 60, timeout: 60000 });
}
let n = 0;
await seen(n);
writeFileSync(join(folder, 'done.json'), '{"n":0}');
while (Date.now() < until && !existsSync(join(folder, 'stop'))) {
  const file = join(folder, 'do.json');
  if (!existsSync(file)) {
    await new Promise((r) => setTimeout(r, 100));
    continue;
  }
  let say = '';
  try {
    const { fingers = [], ms = 600, tap, taps } = JSON.parse(readFileSync(file, 'utf8'));
    rmSync(file);
    await pause(false);
    if (tap || taps) for (let i = 0; i < (taps ? 2 : 1); i++) await page.touchscreen.tap(...(tap ?? taps));
    else if (fingers.length) {
      const at = (k) => fingers.map((f, id) => ({ id, x: f[k][0], y: f[k][1] }));
      await send('touchStart', at('from'));
      for (let i = 1; i <= 4; i++) await send('touchMove', fingers.map((f, id) => ({ id, x: f.from[0] + ((f.to[0] - f.from[0]) * i) / 4, y: f.from[1] + ((f.to[1] - f.from[1]) * i) / 4 })));
    }
    await page.waitForTimeout(Math.min(20000, ms));
    if (fingers.length) await send('touchEnd', []);
    await page.waitForTimeout(150);
    await pause(true);
  } catch (e) {
    say = e.message;
    if (existsSync(file)) rmSync(file);
  }
  await seen(++n);
  appendFileSync(join(folder, 'log.jsonl'), `${JSON.stringify({ n, ...(await facts()), said: said.splice(0) })}\n`);
  writeFileSync(join(folder, 'done.json'), JSON.stringify({ n, trouble: say }));
}
await close();
