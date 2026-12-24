// Films two friends at one fire through the page's own eyes (#1667): one sits down, the other is asked, sits too, time runs, one gets up. Two tabs of a real browser in the stand-in room. It says how far apart their times were and how quick the pictures came. Usage: node tools/walk-page/sitting.mjs <folder> [--out the made page's folder] [--gone 330 (the evening's second it begins at)] [--size 640x360] [--deep (sit on until it runs at its quickest)]
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : usual), folder = resolve(args[0]), size = taken('size', '640x360').split('x').map(Number);
mkdirSync(folder, { recursive: true });
const { pages, said, close } = await opened(resolve(taken('out', join(dirname(fileURLToPath(import.meta.url)), 'out'))), 'evening-door', { size, standin: { rate: 15 }, tabs: 2 });
const [a, b] = pages, both = (f, x) => Promise.all(pages.map((p, i) => p.evaluate(f, [i, x])));
await both(([i, gone]) => {
  const w = window.walk, [x, , z] = w.drawn.town.facts.sets.hearth, side = i ? 0.9 : -0.9;
  document.head.append(Object.assign(document.createElement('style'), { textContent: '#hint,#debug,#birds{display:none!important}' }));
  w.body.set(x + 3.4, undefined, z + side);
  w.state.high = w.body.at[1];
  Object.assign(w.state, { yaw: Math.atan2(-3.4, -side), pitch: -0.02, wakes: null, share: 0.6 });
  if (!i) w.state.evening.turned(0.76 + (gone / 421) * 0.2187, Date.now() / 1000);
}, Number(taken('gone', '330')));
const began = Date.now(), told = [];
const looks = async (name) => {
  const now = await both(() => {
    const w = window.walk;
    return { ahead: w.sits.ahead, pace: w.sits.pace, gone: w.state.gone, says: document.getElementById('sits').style.opacity > 0.3 ? document.getElementById('sits').textContent : '', asks: w.sits.own.Asks };
  });
  told.push(now);
  console.log(`${((Date.now() - began) / 1000).toFixed(0)} s ${name}: ${now.map((n, i) => `${'AB'[i]} pace ${n.pace} evening ${n.gone?.toFixed(1)}${n.says ? ` "${n.says}"` : ''}`).join(' | ')}`);
  for (const [i, p] of pages.entries()) await p.screenshot({ path: join(folder, `${String(told.length).padStart(2, '0')}-${name}-${'ab'[i]}.jpg`), type: 'jpeg', quality: 85, timeout: 60000 });
};
const until = (p, f, most = 60000) => p.waitForFunction(f, null, { timeout: most, polling: 100 }).catch(() => said.push(`waited in vain: ${f}`));
await a.waitForTimeout(1500);
await looks('both-stand');
await a.keyboard.press('KeyC');
await until(b, () => window.walk.sits.asked.Now === 1 && window.walk.sits.asked.Much > 0.9);
await until(a, () => window.walk.sits.asked.Now === 2 && window.walk.sits.asked.Much > 0.9);
await looks('one-sits');
await b.keyboard.press('KeyC');
await until(a, () => window.walk.sits.pace > 3.9);
for (let i = 0; i < 5; i++) {
  await looks('time-runs');
  await a.waitForTimeout(3000);
}
if (args.includes('--deep')) {
  await until(a, () => window.walk.sits.pace > 7.9, 150000);
  for (let i = 0; i < 4; i++) {
    await looks('runs-deep');
    await a.waitForTimeout(2500);
  }
}
await b.keyboard.down('KeyW');
await until(a, () => window.walk.sits.asked.Now === 3 && window.walk.sits.asked.Much > 0.9);
await b.keyboard.up('KeyW');
await looks('one-gets-up');
if (said.length) console.log(said.slice(0, 5).join('\n'));
await close();
