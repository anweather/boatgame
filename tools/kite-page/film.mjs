// The short film of tomorrow's kite, played by a script on the page's own clock: three days at the kite maker's rock, from the first sight to the string in one's own hand, and the study's pictures out of it. Usage: node tools/kite-page/film.mjs <made folder> <new folder> [--ffmpeg <path>] (some ten minutes on a machine without a card).
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { opened } from './play.mjs';

const [made, to, ...more] = process.argv.slice(2), out = resolve(to), Every = 0.1, ffmpeg = more.includes('--ffmpeg') ? more[more.indexOf('--ffmpeg') + 1] : 'ffmpeg';
mkdirSync(out, { recursive: true });
const { page, said, close } = await opened(resolve(made), { size: [960, 540] });
await page.addStyleTag({ content: '#bar,#hint,#debug{display:none!important}' });
let n = 0;
const keys = (type, all) => page.evaluate(([t, a]) => a.forEach((c) => dispatchEvent(new KeyboardEvent(t, { code: c }))), [type, all]), runs = (s, draws) => page.evaluate(([a, b]) => window.clockwork.runs(a, b), [s, draws]);
const aims = (at, share) => page.evaluate(([p, u]) => {
  const k = window.kites, s = window.walk.state, { eye } = k.eyes(), d = p.map((v, i) => v - eye[i]), yaw = Math.atan2(d[0], d[2]), pitch = Math.atan2(d[1], Math.hypot(d[0], d[2]));
  s.yaw += Math.atan2(Math.sin(yaw - s.yaw), Math.cos(yaw - s.yaw)) * u;
  s.pitch += (pitch - s.pitch) * u;
}, [at, share]);
const shot = async (seconds, at, walks = [], name) => {
  if (walks.length) await keys('keydown', walks);
  for (let i = 0; i < Math.round(seconds / Every); i++) {
    if (at) await aims(at, 0.16);
    await runs(Every, 1);
    await page.screenshot({ path: join(out, `${String(n++).padStart(4, '0')}.jpg`), type: 'jpeg', quality: 90, timeout: 60000 });
  }
  if (walks.length) await keys('keyup', walks);
  if (name) await page.screenshot({ path: join(out, `${name}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
}, hand = () => page.evaluate(() => window.kites.hand()), day = () => page.evaluate(() => (window.kites.world - window.kites.airs.begins) / 1200), sits = () => keys('keydown', ['KeyC']);
const until = async (when, at, name) => {
  for (let i = 0; i < 160 && (await day()) < when; i++) {
    if (at && i < 4) await aims(at, i < 3 ? 0.5 : 1);
    await runs(i < 4 ? Every : 0.55, 1);
    await page.screenshot({ path: join(out, `${String(n++).padStart(4, '0')}.jpg`), type: 'jpeg', quality: 90, timeout: 60000 });
  }
  if (name) await page.screenshot({ path: join(out, `${name}.jpg`), type: 'jpeg', quality: 88, timeout: 60000 });
};
const Basket = [100.1, 17.4, 65.2], Kites = [97.6, 21.4, 60.8], West = [95.9, 18.8, 61.9], East = [104.15, 18.7, 64.2], Maker = [98.9, 18.4, 61.2], Yard = [102.6, 18.4, 65.6];

await runs(1.5, 14);
await shot(3.4, null, [], '1-first-sight');
await shot(1.4, Basket);
await shot(0.7, Basket, ['KeyW'], '2-the-basket');
await hand();
await shot(0.9, East);
await shot(1.7, East, ['KeyW']);
await shot(0.5, East);
await hand();
await shot(1.4, East, [], '3-hung');
await shot(1.2, [97, 20, 65]);
await shot(1.7, [97.2, 18.6, 65.6], ['KeyW']);
await shot(0.8, Kites);
await sits();
await until(0.93, Kites);
await until(1.02, [102.4, 20.4, 62.6], '4-next-day');
await sits();
await shot(1.6, [102, 19.4, 64.4]);
await shot(1.6, Basket);
await shot(0.9, Basket, ['KeyW']);
await shot(0.4, Basket);
await hand();
await shot(0.8, [97.6, 18.6, 63.4]);
await shot(2, [97.2, 18.6, 62.4], ['KeyW']);
await shot(0.8, West);
await shot(0.5, West, ['KeyW']);
await shot(0.3, West);
await hand();
await shot(1, West);
await shot(1, [98.4, 18.2, 65.8]);
await shot(1.7, [98.6, 18.4, 66], ['KeyW']);
await shot(1.6, Kites, [], '5-the-other-way');
await sits();
await until(1.96, Kites);
await until(2.0, [102.6, 20, 63.6], '6-gone');
await sits();
await shot(1.6, [102.8, 20.4, 63.4]);
await shot(1.6, West);
await until(2.02, West);
await shot(1.4, Maker);
await shot(1.7, Maker, ['KeyW']);
await shot(1.2, Maker);
await hand();
await shot(2, Maker);
await shot(1.4, Yard);
await shot(1.4, [98.7, 18, 70], ['KeyW']);
await shot(2.4, [99.4, 21, 72], [], '7-in-the-hand');
console.log(await page.evaluate(() => JSON.stringify({ free: window.kites.free, given: window.kites.given, said: [...window.kites.said] })), said.slice(0, 3));
await close();
execFileSync(ffmpeg, ['-y', '-loglevel', 'error', '-framerate', '10', '-i', join(out, '%04d.jpg'), '-c:v', 'libx264', '-crf', '27', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(out, 'film.mp4')]);
console.log(`film: ${n} pictures`);
