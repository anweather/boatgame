// Walks the castle town's page (#1824) by its own keys and buttons, with no screen: up the castle's stair, stopped by a wall, over a bridge that is down and not over one drawn up. Usage: node tools/castle-town/walked.mjs [pinehold.html]
import { resolve } from 'node:path';
import { createRequire } from 'node:module';

const file = resolve(process.argv[2] ?? new URL('build/pinehold.html', import.meta.url).pathname), { chromium } = createRequire(import.meta.url)('playwright');
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), tab = await browser.newPage({ viewport: { width: 320, height: 200 } }), wrong = [];
tab.on('pageerror', (e) => wrong.push(e.message));
await tab.goto(`file://${file}?still`);
await tab.waitForFunction(() => window.page?.ready || window.page?.wrong, null, { timeout: 60000 });
const at = () => tab.evaluate(() => ({ x: window.page.state.at[0], z: window.page.state.at[1], up: window.page.state.feet, wrong: window.page.wrong }));
const ask = (name, ok, said) => { console.log(`${ok ? 'ok' : 'WRONG'}: ${name} (${said})`); if (!ok) wrong.push(name); };
const go = async (from, yaw, seconds, keys = ['KeyW']) => { await tab.evaluate(([p, y]) => window.page.stand(p[0], p[1], y, 0, p[2] ?? null), [from, yaw]); await tab.locator('#view').focus(); for (const k of keys) await tab.keyboard.down(k); await tab.evaluate((many) => { for (let k = 0; k < many; k++) window.page.move(1 / 30); }, Math.round(seconds * 30)); for (const k of keys) await tab.keyboard.up(k); return at(); };
const begun = await at();
if (begun.wrong) throw new Error(begun.wrong);
let p = await go([-146 + 24, 0], -90, 18);
ask('over the castle\'s bridge and in at its gate', p.x < -150, `x ${p.x.toFixed(0)}`);
await tab.locator('#bridges').click();
p = await go([-146 + 24, 0], -90, 9);
ask('not over it when it is drawn up', p.x > -140, `x ${p.x.toFixed(0)}`);
await tab.locator('#bridges').click();
p = await go([-300, 60], 180, 1);
const wall = await go([-150, 30], 90, 5);
ask('stopped by the castle\'s wall', wall.x < -143, `x ${wall.x.toFixed(1)}`);
const climbed = await tab.evaluate(() => {
  const m = window.page.town.plan.middle, r = 5.8, first = 87.35;
  let y = first, ok = true;
  for (let t = 0; t < 4 * 360 && ok; t += 1.5) { const a = (t * Math.PI) / 180, h = window.page.firm(m[0] + Math.cos(a) * r, m[1] + Math.sin(a) * r, y); if (h === null) ok = false; else y = h; }
  return y - first;
});
ask('up one flight of the double stair from the ground to the roof', climbed > 31.5, `${climbed.toFixed(1)} m`);
for (let k = 0; k < 3; k++) await tab.keyboard.press('KeyT');
ask('nothing thrown', wrong.length === 0, `${wrong.length} errors`);
await browser.close();
process.exitCode = wrong.length ? 1 : 0;
