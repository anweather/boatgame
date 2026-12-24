// Two at the chair on two pages of one browser, joined by the walking page's stand-in for the room (tools/walk-page/standin/room.js), with words late and lost: they carry it from the quay into the Light in step, one lets it down, the other takes it alone, one goes away in the middle; says what was wrong. Usage: node tools/hollow-page/two.mjs [folder for pictures] (after make.mjs --chair).
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), folder = process.argv[2], { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out-chair')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: 960, height: 540 } }), wrong = [];
await context.addInitScript(`window.standin=${JSON.stringify({ rate: 30, lost: 0.15, late: 0.02 })};\n${readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8')}`);
const tabs = [];
for (let i = 0; i < 2; i++) {
  const page = await context.newPage();
  page.on('pageerror', (e) => wrong.push(`${i}: ${e.message}`));
  await page.goto(`${site.at}#still`);
  await page.waitForFunction(() => window.hollow?.chair.company.together.here, null, { timeout: 60000 });
  await page.evaluate(async (i) => {
    const w = window.hollow, { frame } = await import('./main.js');
    let now = 0;
    Object.assign(w.state, { scale: 1, walking: true, began: performance.now() - 60000, blind: true });
    w.chair.company.together.clock = () => now;
    w.runs = (keys, face) => {
      w.state.keys.clear();
      keys.forEach((k) => w.state.keys.add(k));
      if (face !== null) w.state.yaw = face;
      for (let k = 0; k < 3; k++) {
        now += 1 / 30;
        frame(1 / 30);
      }
    };
    if (i) w.goes([-35.6, 1.6, 28.6], [1, 0, -0.1]);
  }, i);
  tabs.push(page);
}
const both = async (seconds, a, b) => {
  for (let t = 0; t < seconds - 1e-6; t += 0.1) {
    await Promise.all(tabs.map((p, i) => p.evaluate(([k, f]) => window.hollow.runs(k, f), [i ? b : a, null])));
    await new Promise((r) => setTimeout(r, 24));
  }
}, does = (i, f, arg) => tabs[i].evaluate(f, arg), facts = (i) => does(i, () => {
  const { chair: { rule, two, company }, body, state } = window.hollow;
  return { n: company.n, mine: company.mine, beside: company.beside, many: company.many, x: rule.x, z: rule.z, oldX: rule.oldX, oldZ: rule.oldZ, old: rule.old, mood: rule.mood, carried: rule.carried, holds: rule.holds, two: !!two, sway: two?.rule.sway ?? 0, at: state.at, you: [...body.at] };
}), holds = (what, ok, ...more) => {
  console.log(`${ok ? 'ok' : 'NOT'}: ${what}${ok ? '' : ` ${JSON.stringify(more)}`}`);
  if (!ok) wrong.push(what);
}, near = (a, b, most) => Math.hypot(a.x - b.x, a.z - b.z) < most, shot = async (name) => {
  if (folder) for (const i of [0, 1]) {
    await does(i, async () => {
      const { frame } = await import('./main.js');
      Object.assign(window.hollow.state, { blind: false, sees: 2 });
      frame(0);
      frame(0);
      window.hollow.state.blind = true;
    });
    await tabs[i].screenshot({ path: join(folder, `${name}-${i + 1}.png`), timeout: 60000 });
    await both(0.6, [], []);
  }
  await both(2, [], []);
}, faces = (i, x, z) => does(i, ([x, z]) => {
  const { state, body } = window.hollow;
  state.yaw = x === null ? Math.atan2(window.hollow.chair.rule.x - body.at[0], window.hollow.chair.rule.z - body.at[2]) : Math.atan2(x - body.at[0], z - body.at[2]);
}, [x ?? null, z ?? null]);

await both(1.5, [], []);
let [a, b] = [await facts(0), await facts(1)];
holds('each sees the other', a.many === 1 && b.many === 1, a, b);
holds('one of them works the chair', a.mine !== b.mine, a, b);
await faces(0);
await both(1.9, ['w'], []);
await faces(1);
await both(1, [], ['w']);
await both(1, [], []);
await shot('1-both-there');
await faces(0);
holds('the hand lifts it with the old one in it', await does(0, () => window.hollow.chair.hand() && !!window.hollow.chair.two?.peer));
await both(0.6, [], []);
b = await facts(1);
holds('the other has the other side', b.beside, b);
for (const [x, z] of [[-20, 25.2], [-12, 22.7], [-6, 22.2]]) {
  for (let k = 0; k < 80; k++) {
    const f = await facts(0);
    if (Math.hypot(f.you[0] - x, f.you[2] - z) < 0.8 || !f.two) break;
    await faces(0, x, z);
    const yaw = await does(0, () => window.hollow.state.yaw);
    await does(1, (y) => void (window.hollow.state.yaw = y), yaw);
    await both(0.3, ['w'], ['w']);
  }
}
[a, b] = [await facts(0), await facts(1)];
holds('in step they carry it to the Light', a.two && a.you[0] > -8, a);
holds('both see it in one place', near(a, b, 0.5), a, b);
holds('both have one noon', Math.abs(a.at - b.at) < 0.7, a.at, b.at);
await shot('2-carried');
await both(2.5, ['w'], ['s']);
a = await facts(0);
holds('pulled two ways it is set down, and nobody falls', !a.two && a.old === 0, a);
await both(1, [], []);
await faces(1);
let took = await does(1, () => [window.hollow.chair.would(), window.hollow.chair.hand()]);
for (let k = 0; k < 6 && !took[1]; k++) {
  await both(0.3, [], ['w']);
  await faces(1);
  took = await does(1, () => [window.hollow.chair.would(), window.hollow.chair.hand()]);
}
await both(0.5, [], []);
[a, b] = [await facts(0), await facts(1)];
holds('then the other works it, and the first follows', b.mine && !a.mine && b.n === a.n, took, a, b);
await shot('3-the-other');
await tabs[1].close();
for (let t = 0; t < 60; t++) {
  await does(0, () => window.hollow.runs([], null));
  await new Promise((r) => setTimeout(r, 5));
}
a = await facts(0);
holds('when one goes, the chair stands and the other can take it', a.mine && !a.two && !a.carried, a);
console.log(wrong.length ? `${wrong.length} wrong\n${wrong.join('\n')}` : 'no error');
await browser.close();
site.close();
process.exitCode = wrong.length ? 1 : 0;
