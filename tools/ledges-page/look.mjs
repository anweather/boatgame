// Pictures of the pass's page in a browser, and a check that nothing fails in it. Usage: node tools/ledges-page/look.mjs <folder> [<place>/<light>[/<kind of steps>[/<age>]],... (every place by morning when none)] [--size 1200x675] [--walked (walks the whole way by the page's own keys and says where it stops)].
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
const [width, height] = taken('size', '1200x675').split('x').map(Number), walked = flag('walked'), [folder, asked] = args;
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width, height } }), wrong = [], from = Date.now();
page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
page.on('pageerror', (e) => wrong.push(String(e)));
await page.addInitScript(() => { window.requestAnimationFrame = () => 0; });
await page.goto(`file://${resolve(here, 'out/ledges-pass.html')}`);
await page.waitForFunction(() => window.ledges?.hold?.frame || document.querySelector('#wait')?.textContent.includes('not'), null, { timeout: 60000 }).catch(() => wrong.push('never ready'));
const trouble = await page.evaluate(() => document.querySelector('#wait')?.textContent ?? '');
if (trouble) wrong.push(trouble);
else {
  console.log(`ready in ${((Date.now() - from) / 1000).toFixed(1)} s; ${await page.evaluate(() => { const l = window.ledges; return `${l.hold.stepTris} triangles of steps, ${Math.round(l.things.reduce((n, t) => n + t.mesh.count / 3 * (t.mesh.many ?? 1), 0))} in all`; })}`);
  if (walked) {
    const led = await page.evaluate(() => {
      const l = window.ledges, s = l.state;
      l.go(0);
      let gone = 0;
      const end = l.told.way.at(-1);
      for (let at = -3; at < 49.5; at += 0.4) {
        const to = l.along(at);
        for (let n = 0; n < 60 && Math.hypot(to[0] - s.at[0], to[1] - s.at[2]) > 0.12; n++) { s.yaw = Math.atan2(to[0] - s.at[0], to[1] - s.at[2]); s.keys.add('w'); l.step(0.05); gone += 0.05; }
      }
      s.keys.clear();
      return { gone, off: Math.hypot(end[0] - s.at[0], end[1] - s.at[2]), high: s.feet };
    });
    console.log(`walked ${led.gone.toFixed(0)} s, ${led.off.toFixed(1)} m from the end, ${led.high.toFixed(1)} m up`);
    if (led.off > 1.5) wrong.push('the way is not walked to its end');
  }
  const all = asked ? asked.split(',') : Array.from({ length: await page.evaluate(() => window.ledges.Places.length) }, (_, k) => `${k}/morning`);
  for (const one of all) {
    const [where, light = 'morning', stuff, age] = one.split('/');
    const data = await page.evaluate(({ where, light, stuff, age }) => {
      const l = window.ledges;
      l.state.light = light;
      if (stuff !== undefined) { l.state.stuff = Number(stuff); if (age !== undefined) l.state.age = Number(age); l.stepped(); }
      const [s, to, up, off] = where.split(':').map(Number);
      l.go(where.includes(':') ? { s, to, up, off: off || 0 } : Number(where));
      l.draw();
      return document.querySelector('#view').toDataURL('image/jpeg', 0.93);
    }, { where, light, stuff, age });
    writeFileSync(join(folder, `${one.replace(/[^\w.-]/g, '_')}.jpg`), Buffer.from(data.split(',')[1], 'base64'));
  }
  console.log(`${all.length} drawn, ${((Date.now() - from) / 1000).toFixed(0)} s`);
}
console.log(wrong.length ? [...new Set(wrong)].join('\n').slice(0, 3000) : 'nothing wrong');
await browser.close();
if (wrong.length) process.exitCode = 1;
