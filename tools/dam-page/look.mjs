// Pictures of the dam's page (701) in Chromium with no graphics card. Usage: node tools/dam-page/look.mjs <folder> <key[,key ...] | {"key":"crest","hour":17.1,"mist":0,"level":24.2,"opened":1,...} ...> [--size 1280x720] [--sharp 1] [--lanes 3]. `level` puts the lake there, `opened` the gate, `wait` lets seconds pass first.
import { mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const file = join(dirname(fileURLToPath(import.meta.url)), 'out/the-dam.html');
export async function opened({ size = [1280, 720], sharp = 1 } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await (await browser.newContext({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: sharp })).newPage(), wrong = [];
  page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
  page.on('pageerror', (e) => wrong.push(e.message));
  await page.addInitScript('window.keepsPicture = true');
  await page.goto(pathToFileURL(file).href);
  for (let k = 0; k < 300 && !(await page.evaluate(() => window.dam?.trouble || window.dam?.ready)); k++) {
    if (wrong.length || k === 299) throw new Error(wrong.join('\n') || 'not ready in a minute');
    await page.waitForTimeout(200);
  }
  const trouble = await page.evaluate(() => { window.dam.state.still = true; document.body.classList.add('bare'); return window.dam.trouble; });
  if (trouble) throw new Error(`${trouble}\n${wrong.join('\n')}`);
  return { page, wrong, close: () => browser.close() };
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const args = process.argv.slice(2), take = (n, d) => (args.includes(n) ? args.splice(args.indexOf(n), 2)[1] : d), size = take('--size', '1280x720').split('x').map(Number), sharp = Number(take('--sharp', '1')), lanes = Number(take('--lanes', '3')), [folder, ...asked] = args;
  mkdirSync(folder, { recursive: true });
  const all = asked.flatMap((a) => (a.startsWith('{') ? [JSON.parse(a)] : a.split(',').map((key) => ({ key }))));
  await Promise.all(Array.from({ length: Math.min(lanes, all.length) }, (_, k) => all.filter((_, i) => i % lanes === k)).map(async (mine) => {
    const { page, wrong, close } = await opened({ size, sharp });
    for (const v of mine) {
      const told = await page.evaluate((view) => {
        const d = window.dam, from = performance.now();
        d.lets(view.level ?? 30.25, view.opened ?? 0);
        d.see({ ...d.views[view.key], ...view, hour: view.hour ?? 12, mist: view.mist ?? 0 });
        d.state.time = view.time ?? 40;
        d.state.roused = view.roused ?? 0;
        d.state.two = !!view.two;
        if (view.wait) for (let i = 0; i < view.wait * 10; i++) d.runs(0.1);
        d.runs(0.001);
        d.draw();
        return `${Math.round(performance.now() - from)} ms, ${Math.round(d.state.counted.triangles / 1000)} thousand triangles, ${d.state.counted.draws} draws, eye ${d.state.eye.map((e) => e.toFixed(1))}, lake ${d.water().level.toFixed(2)}, flood ${d.water().flood.toFixed(2)}`;
      }, v);
      await page.locator('#view').screenshot({ path: join(folder, `${v.name ?? v.key}.png`), timeout: 60000 });
      console.log(`${v.name ?? v.key}: ${told}`);
    }
    if (wrong.length) console.log(wrong.join('\n').slice(0, 2000));
    await close();
  }));
}
