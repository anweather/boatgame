// The page's opening as it plays, in six pictures: the squall, the brim close, the first dry seconds, the sun under the cloud, further in, and out of the shaft's mouth by then: node tools/stem-page/story.mjs <folder> [--size 960x540].
import { mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { served } from './see.mjs';

const args = process.argv.slice(2), to = resolve(args[0]), [width, height] = (args.includes('--size') ? args[args.indexOf('--size') + 1] : '960x540').split('x').map(Number);
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
mkdirSync(to, { recursive: true });
const page = await browser.newPage({ viewport: { width, height } });
page.on('pageerror', (e) => console.log(String(e)));
await page.goto(`http://127.0.0.1:${site.address().port}/`);
await page.waitForFunction(() => !document.getElementById('go').disabled, null, { timeout: 60000 });
await page.screenshot({ path: join(to, '0-first.png'), timeout: 60000 });
await page.click('#go');
for (const [name, off, dry, pitch] of [['1-squall', 0, 0, 0.16], ['2-the-brim', 60, 0, 0.3], ['3-dry', 125, 3, 0.35], ['4-the-sun-comes', 150, 12, 0.32], ['5-gold', 165, 24, 0.3], ['6-further-in', 205, 40, 0.25]]) {
  await page.waitForFunction(() => document.documentElement.dataset.whole, null, { timeout: 90000 });
  await page.evaluate(([off, dry, pitch]) => {
    const { raft, world, me } = window.stem, m = window.began ??= [raft.x, raft.z], far = Math.hypot(...m);
    [raft.x, raft.z, world.sheltered, me.pitch] = [m[0] * (1 - off / far), m[1] * (1 - off / far), dry, pitch];
  }, [off, dry, pitch]);
  await page.waitForTimeout(900);
  await page.screenshot({ path: join(to, `${name}.png`), timeout: 60000 });
}
await browser.close();
site.close();
