// Plays one whole night in a real browser as a person does, by dragging and pressing, and takes the page's pictures at a phone's size and a desk's: node pictures.mjs [night]. It fails if the page logs an error, scrolls sideways or a round does not end.
import assert from 'node:assert/strict';
import { createRequire } from 'node:module';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright');
const here = path.dirname(fileURLToPath(import.meta.url));
const night = Number(process.argv[2] ?? 214);
const browser = await chromium.launch({ args: ['--autoplay-policy=no-user-gesture-required'] });

async function play(name, width, height, hasTouch) {
  const page = await (await browser.newContext({ viewport: { width, height }, deviceScaleFactor: 2, hasTouch })).newPage();
  const wrong = [];
  page.on('pageerror', (e) => wrong.push(String(e)));
  page.on('console', (m) => { if (m.type() === 'error') wrong.push(m.text()); });
  await page.goto(`${pathToFileURL(path.join(here, 'page', 'index.html')).href}#night=${night}`);
  const shot = async (what) => { await page.waitForTimeout(120); await page.screenshot({ path: path.join(here, 'pictures', `${name}-${what}.png`) }); };
  const where = () => page.evaluate(() => Game.where());
  const until = (phase) => page.waitForFunction((p) => Game.where().phase === p, phase);
  const press = (text) => page.getByRole('button', { name: text, exact: true }).click();
  await shot('0-start');
  await press('Listen');
  const rounds = ['1-wind', '2-reef', '3-bell'];
  for (let r = 0; r < 3; r++) {
    await until('intro');
    await press('Listen');
    for (let g = 0; g < 10; g++) {
      await until('listening');
      if (r === 1) {
        if (g === 2) await shot(rounds[r]);
        const astern = await page.evaluate(([n, g]) => Night.plan(n).rounds[1][g].astern, [night, g]);
        await press(astern !== (g % 4 === 1) ? 'Behind' : 'Ahead');
      } else if (g % 3 === 2) {
        const { off } = await where();
        const key = off > 0 ? 'ArrowRight' : 'ArrowLeft';
        await page.keyboard.down(key);
        await page.waitForFunction((s) => s * Game.where().off < 9, Math.sign(off));
        await page.keyboard.up(key);
        await page.keyboard.press('Enter');
      } else {
        const short = [7, -14, 0][g % 3];
        for (let drag = 0; drag < 4; drag++) {
          const { off } = await where(), per = await page.evaluate(() => Game.degreesPerPixel());
          const px = Math.max(-width * 0.4, Math.min(width * 0.4, (off - short) / per));
          if (Math.abs(px) < 1) break;
          await page.mouse.move(width / 2, height * 0.47);
          await page.mouse.down();
          await page.mouse.move(width / 2 - px, height * 0.47, { steps: 6 });
          await page.mouse.up();
        }
        if (g === 1) await shot(rounds[r]);
        await press('I face it');
      }
      await until('answered');
      if (g === 1) await shot(`${rounds[r]}-answered`);
      await press('Next');
    }
  }
  await until('asked');
  await press('Hear the first');
  await shot('4-which');
  await press('Second');
  await until('end');
  await shot('5-end');
  const [wide, tall] = await page.evaluate(() => [document.documentElement.scrollWidth, document.documentElement.scrollHeight]);
  assert.ok(wide <= width, `${name} scrolls sideways: ${wide}`);
  assert.deepEqual(wrong, []);
  console.log(`${name}: a whole night played, the end ${tall} high of ${height}`);
  console.log(await page.locator('.told').innerText(), '\n', await page.locator('input').inputValue());
  await page.context().close();
}

await Promise.all([play('phone', 390, 844, true), play('desk', 1280, 720, false)]);
await browser.close();
