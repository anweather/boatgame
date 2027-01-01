// Plays the plank walk's page by its own body and checks what a visitor does (brief 700): led from the landing's stone to the hollow, alone and with a second one beside, by each light; back again through the second; over the edge, down, up again and out at the landing. Usage: node tools/plank-walk-page/play.mjs.
import { createRequire } from 'node:module';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), wrong = [];
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width: 320, height: 200 } });
page.on('pageerror', (e) => wrong.push(String(e)));
await page.goto(`file://${resolve(here, 'out/plank-walk.html')}`);
await page.waitForFunction(() => window.plank?.state.drawn > 0, null, { timeout: 50000 });
const told = await page.evaluate(async () => {
  const r = window.plank, said = {}, way = r.told.way, end = way.at(-1);
  r.state.held = true;
  await new Promise((done) => requestAnimationFrame(() => requestAnimationFrame(done)));
  const led = (light, second) => {
    r.lit(light);
    r.stand({ eye: [way[0][0], way[0][1] + 1.6, way[0][2]], at: way[3] });
    r.with(second);
    r.state.led = true;
    let seconds = 0;
    while (r.state.led && seconds < 400) { r.state.clock += 0.05; r.step(0.05); seconds += 0.05; }
    return { seconds: Math.round(seconds), off: Math.hypot(r.me.at.x - end[0], r.me.at.z - end[2]), falls: r.me.falls + r.other.falls };
  };
  said.noon = led('noon', false);
  said.second = led('fog', true);
  const least = { gap: 9 };
  for (let k = way.length - 4; k > 300; k--) for (let n = 0; n < 9; n++) { const x = way[k][0] - r.me.at.x, z = way[k][2] - r.me.at.z, l = Math.hypot(x, z); if (l < 0.3) break; r.state.yaw = Math.atan2(x, z); r.state.keys.add('KeyW'); r.state.clock += 0.05; r.step(0.05); least.gap = Math.min(least.gap, Math.hypot(r.me.at.x - r.other.at.x, r.me.at.z - r.other.at.z)); }
  r.state.keys.clear();
  said.back = { gap: least.gap, at: r.line.Near(r.me.at).x, falls: r.me.falls + r.other.falls };
  r.with(false);
  said.storm = led('storm', false);
  r.lit('noon');
  said.over = r.told.places.slice(1, 7).map((place) => {
    r.stand(place);
    const s = r.line.Near(r.me.at).x, out = r.line.Seaward(s);
    r.state.yaw = Math.atan2(out.x, out.y);
    let k = 0;
    r.state.keys.add('KeyW');
    for (; k < 200 && r.me.state === 0; k++) r.step(0.05);
    r.state.keys.clear();
    for (; k < 400 && r.me.state === 1; k++) r.step(0.05);
    const n = r.line.Near(r.me.at), clear = n.y - r.feet.Shore(n.x), fell = r.me.fallen;
    r.state.led = true;
    let swims = 0, deep = 0;
    for (; swims < 240 && r.me.state === 2; swims += 0.05) { r.step(0.05); deep = Math.min(deep, r.me.at.y); }
    return { from: Math.round(s), fell: +fell.toFixed(1), clear: +clear.toFixed(1), deep: +deep.toFixed(1), swims: Math.round(swims), up: r.me.state === 0 };
  });
  return said;
});
await browser.close();
for (const k of ['noon', 'second', 'storm']) if (told[k].off > 1.6 || told[k].falls) wrong.push(`${k}: not led to the end`);
if (told.back.falls || told.back.gap < 0.35) wrong.push('two do not pass');
for (const o of told.over) if (!o.up || o.clear < 3) wrong.push(`over the edge at ${o.from}: ${JSON.stringify(o)}`);
console.log(JSON.stringify(told, null, 1).replace(/\n\s{3,}/g, ' '));
console.log(wrong.length ? wrong.join('\n') : 'nothing wrong');
if (wrong.length) process.exitCode = 1;
