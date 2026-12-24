// Opens the hollow's made page as a visitor does, on a computer and on a phone: steps out on the ledge, walks, jumps, goes to three of its places and to the Light, and says every error and how long it took. With --chair the chair's page, and there a hand on the old one and the chair as well. Usage: node tools/hollow-page/open.mjs [--chair] [folder for two pictures].
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), chair = args.includes('--chair'), folder = args.find((a) => a !== '--chair'), { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, chair ? 'out-chair' : 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
let wrong = 0;
for (const [name, more] of [['computer', { viewport: { width: 640, height: 360 } }], ['phone', { viewport: { width: 240, height: 480 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 }]]) {
  const context = await browser.newContext(more), page = await context.newPage(), said = [], from = Date.now();
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(site.at);
  await page.waitForSelector('.ready', { timeout: 60000 });
  const opened = Date.now() - from;
  await page.click('#go');
  const was = await page.evaluate(() => [...window.hollow.body.at]);
  await page.evaluate(() => {
    window.hollow.state.keys.add('w');
    window.hollow.state.yaw = -0.9;
  });
  await page.waitForTimeout(6000);
  const now = await page.evaluate(() => [...window.hollow.body.at]), went = Math.hypot(now[0] - was[0], now[2] - was[2]);
  if (!(await page.evaluate(() => window.hollow.state.ears?.rooms.length === 7))) said.push('nothing is heard');
  if (chair) {
    const took = await page.evaluate(async () => {
      const { chair: c, state, body, goes } = window.hollow, { frame } = await import('./main.js'), done = [];
      state.keys.clear();
      goes([c.rule.x - 1.4, 1.6, c.rule.z + 0.5], [1.4, 0, -0.5]);
      state.blind = true;
      for (const wants of [1, 2, 3]) {
        const dx = (wants === 1 ? c.rule.oldX : c.rule.x) - body.at[0], dz = (wants === 1 ? c.rule.oldZ : c.rule.z) - body.at[2];
        if (wants < 3) state.yaw = Math.atan2(dx, dz);
        done.push(c.would());
        c.hand();
        for (let i = 0; i < 100; i++) frame(1 / 30);
      }
      state.blind = false;
      return done;
    });
    if (took.join() !== '1,2,3') said.push(`the hands took ${took}, not the arm, the chair and its place`);
  }
  if (folder) await page.screenshot({ path: join(folder, `open-${name}.png`), timeout: 60000 });
  const broken = await page.evaluate(async () => {
    const { hall, state } = window.hollow, gl = hall.gl, { Spots } = await import('./spots.js'), { frame } = await import('./main.js'), out = [];
    state.keys.clear();
    for (const [name, at, way] of Spots) {
      state.held = { eye: [at[0], at[1] + 1.6, at[2]], way, fov: 66 };
      frame(0.01, true);
      const { wide, high, frame: from } = hall.main, d = new Float32Array(wide * high * 4);
      gl.bindFramebuffer(gl.FRAMEBUFFER, from);
      gl.readPixels(0, 0, wide, high, gl.RGBA, gl.FLOAT, d);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
      const bad = d.reduce((n, v) => n + (Number.isFinite(v) ? 0 : 1), 0);
      if (bad) out.push(`${name}: ${bad} values are not numbers`);
    }
    state.held = null;
    return out;
  });
  said.push(...broken);
  await page.evaluate(() => {
    const w = window.hollow;
    w.state.keys.clear();
    [2, 5, 8].forEach((i) => document.querySelectorAll('#places button')[i].click());
    document.querySelector('#light').click();
  });
  await page.waitForTimeout(3000);
  if (went < 0.5) said.push(`the walker stood still (${went.toFixed(2)} m)`);
  console.log(`${name}: open after ${opened} ms, walked ${went.toFixed(1)} m, ${JSON.stringify(await page.evaluate(() => window.hollow.hall.counted))}${said.length ? `\n${said.join('\n')}` : ', no error'}`);
  wrong += said.length;
  await context.close();
}
await browser.close();
site.close();
process.exitCode = wrong ? 1 : 0;
