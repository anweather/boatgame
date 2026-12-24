// Stands in rooms of a made town and takes a picture of each at an hour, to judge the rooms' light: node tools/walk-page/rooms.mjs <key> <folder> <hour 0 to 1> <room number,number,...>.
import { mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const [key, folder, hour, which] = process.argv.slice(2);
mkdirSync(folder, { recursive: true });
const { page, said, close } = await opened(process.argv[6] ?? join(dirname(fileURLToPath(import.meta.url)), 'out'), key);
await page.addStyleTag({ content: '#bar,#hint,#debug{display:none!important}' });
for (const n of which.split(',').map(Number)) {
  await page.evaluate(async ([k, t]) => {
    const w = window.walk, r = w.drawn.town.facts.rooms[k], door = r.doors[0] ?? r.at, eye = [r.at[0] * 0.35 + door[0] * 0.65, r.at[1] + 1.55, r.at[2] * 0.35 + door[2] * 0.65], way = [r.at[0] - eye[0], -0.45, r.at[2] - eye[2]], far = Math.hypot(...way);
    w.state.held = { eye, way: way.map((c) => c / far), fov: 80 };
    w.state.t = w.state.want = t;
    for (let i = 0; i < 200; i++) {
      await new Promise((d) => requestAnimationFrame(d));
      if (i > 5 && !w.state.left && !w.drawn.opening) break;
    }
  }, [n, Number(hour)]);
  await page.screenshot({ path: join(folder, `${key}-${n}.png`), timeout: 60000 });
}
if (said.length) console.log(said.join('\n'));
await close();
