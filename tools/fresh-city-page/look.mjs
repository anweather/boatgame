// Pictures of the fresh city's page (#1792), drawn in Chromium with no graphics card. Usage: node tools/fresh-city-page/look.mjs <made page> <folder> <name:view[:step=5,late=1,yaw=1,pitch=0,far=200,map=3,bare]> ... [--size 1280x800]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { opened } from '../erosion-page/look.mjs';

const args = process.argv.slice(2), size = (args.includes('--size') ? args.splice(args.indexOf('--size'), 2)[1] : '1280x800').split('x').map(Number), [made, folder, ...all] = args;
mkdirSync(folder, { recursive: true });
const { page, wrong, close } = await opened(made, { size });
for (const one of all) {
  const [name, view, more = ''] = one.split(':'), dials = Object.fromEntries(more.split(',').filter(Boolean).map((v) => [v.split('=')[0], v.split('=')[1] ?? true]));
  await page.evaluate(({ view, dials }) => {
    const p = window.page, step = document.getElementById('step');
    p.seen(view);
    step.value = dials.step ?? 8;
    step.oninput({ target: step });
    if (dials.map) document.getElementById('map').value = dials.map;
    for (const id of ['grow', 'tools', 'keys']) document.getElementById(id).hidden = !!dials.bare;
    Object.assign(p.state, { shown: Number(step.value), late: Number(dials.late ?? 0), time: 3 });
    for (const k of ['far', 'yaw', 'pitch']) if (dials[k]) p.state[k] = Number(dials[k]);
    for (let k = 0; k < 2; k++) p.draw();
  }, { view, dials });
  await page.screenshot({ path: join(folder, `${name}.jpg`), quality: 88, type: 'jpeg' });
}
console.log(wrong.length ? wrong.join('\n') : `${all.length} pictures`, await page.evaluate(() => window.page.wrong ?? ''));
await close();
