// How long the picture stands still while a town comes in on the way there, on a phone of 390 by 844 with the processor slowed four times: she is put on her way from home, and every frame from the first file asked for until the town is whole and she is well into it is timed. Usage: node tools/web-game/phone/comes.mjs [cone-landing | cap-landing | salt-quarter] [--was <commit>]
import { join } from 'node:path';
import { here, laid, opened } from './lib.mjs';

const args = process.argv.slice(2), key = args[0] && !args[0].startsWith('--') ? args[0] : 'cone-landing', was = args.includes('--was') ? args[args.indexOf('--was') + 1] : null, folder = laid(was ? { from: was, to: join(here, 'out-was') } : {});
const { page, said, close } = await opened({ folder, share: 0.3, further: true, slow: 1 }), slows = await page.context().newCDPSession(page);
await page.evaluate(() => window.through.goes('dock'));
await page.waitForFunction(() => window.walk.voyage.ways?.seen, null, { timeout: 20000 });
await page.waitForTimeout(2000);
await slows.send('Emulation.setCPUThrottlingRate', { rate: 4 });
const all = await page.evaluate(async (key) => {
  window.books.blind = true;
  const { voyage: v } = window.walk, home = v.crossing.home.dockHead, to = v.headOf(key), at = (k) => home.map((h, i) => h + (to[i] - h) * k), yaw = (Math.atan2(to[0] - home[0], to[1] - home[1]) * 180) / Math.PI, frames = [];
  v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
  v.worker.postMessage({ castOff: true, puts: [...at(0.12), yaw] });
  let last = performance.now(), whole = 0, moved = false;
  for (const from = last; performance.now() - from < 60000 && (!whole || performance.now() - whole < 4000); ) {
    await new Promise((r) => requestAnimationFrame(r));
    const now = performance.now();
    frames.push(now - last);
    last = now;
    if (v.places[key]?.life && !moved) {
      moved = true;
      v.worker.postMessage({ puts: [...at(0.62), yaw] });
    }
    if (!whole && moved && v.key === key && window.walk.state.left === 0) whole = now;
  }
  return { frames, whole: !!whole };
}, key);
const sorted = [...all.frames].sort((a, b) => b - a);
console.log(`${key}${was ? ` as ${was} has it` : ''}: ${all.whole ? 'whole' : 'NOT whole'} after ${(all.frames.reduce((a, b) => a + b, 0) / 1000 - 4).toFixed(1)} s; the longest frames ${sorted.slice(0, 5).map((f) => f.toFixed(0)).join(', ')} ms, the slowest twentieth over ${sorted[Math.floor(sorted.length / 20)].toFixed(0)}, the middle one ${sorted[Math.floor(sorted.length / 2)].toFixed(0)}`);
if (said.length) console.log(said.slice(0, 3).join('\n'));
await close();
process.exit(0);
