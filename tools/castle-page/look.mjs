// Pictures of the castle island's page (#1823) in Chromium with no graphics card. Usage: node tools/castle-page/look.mjs <page.html> <folder> <key[,key ...] | {"eye":[x,y,z],"yaw":0,...} ...> [--size 1280x720] [--sharp 1] [--lanes 3]. A key is one of the page's own places (its stops); a view may be given whole, with a name; "people":0 is the island before anybody came, "tide":-1.9 low water.
import { mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

export async function opened(file, { size = [1280, 720], sharp = 1 } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await (await browser.newContext({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: sharp })).newPage(), wrong = [];
  page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
  page.on('pageerror', (e) => wrong.push(e.message));
  await page.addInitScript('window.keepsPicture = true');
  await page.goto(pathToFileURL(resolve(file)).href);
  await page.waitForFunction(() => window.castle?.trouble || window.castle?.ready, null, { timeout: 90000 }).catch((e) => { throw new Error(`${wrong.join('\n')}\n${e.message}`); });
  const trouble = await page.evaluate(() => { window.castle.state.still = true; document.body.classList.add('bare'); return window.castle.trouble; });
  if (trouble) throw new Error(`${trouble}\n${wrong.join('\n')}`);
  return { page, wrong, close: () => browser.close() };
}

if (process.argv[1]?.endsWith('look.mjs') && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const args = process.argv.slice(2), take = (n, d) => (args.includes(n) ? args.splice(args.indexOf(n), 2)[1] : d), size = take('--size', '1280x720').split('x').map(Number), sharp = Number(take('--sharp', '1')), lanes = Number(take('--lanes', '3')), [file, folder, ...asked] = args;
  mkdirSync(folder, { recursive: true });
  const all = asked.flatMap((a) => (a.startsWith('{') ? [JSON.parse(a)] : a.split(',').map((key) => ({ key }))));
  await Promise.all(Array.from({ length: Math.min(lanes, all.length) }, (_, k) => all.filter((_, i) => i % lanes === k)).map(async (mine) => {
    const { page, wrong, close } = await opened(file, { size, sharp });
    for (const v of mine) {
      const told = await page.evaluate((view) => {
        const c = window.castle, from = performance.now();
        c.see(view.key ? { ...c.views[view.key], ...view } : view);
        Object.assign(c.state, { time: view.time ?? 12, people: view.people ?? 1, tide: view.tide ?? 0 });
        for (let i = 0; i < (view.wait ?? 20) * 10; i++) c.swim(0.1);
        c.draw();
        c.draw();
        return `${Math.round(performance.now() - from)} ms, ${Math.round(c.state.counted.triangles / 1000)} thousand triangles, ${c.state.counted.draws} draws, ${JSON.stringify(Object.fromEntries(Object.entries(c.byKind()).filter((e) => e[1] > 6000).map(([k, n]) => [k, Math.round(n / 1000)])))} eye ${c.state.eye.map((e) => e.toFixed(1))}`;
      }, v);
      await page.locator('#view').screenshot({ path: join(folder, `${v.name ?? v.key}.png`), timeout: 60000 });
      console.log(`${v.name ?? v.key}: ${told}`);
    }
    if (wrong.length) console.log(wrong.join('\n').slice(0, 2000));
    await close();
  }));
}
