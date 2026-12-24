// What the raft's sums cost a frame in a browser, on this machine and on one slowed four times by Chromium itself, on an empty page so that nothing else is counted: a sixtieth of a second passed and said, 700 times after 300 to warm up, two aboard, in the open sea; the same with no WebAssembly, for a browser that lacks it. Usage: node tools/walk-sail/cost.mjs
import { createRequire } from 'node:module';
import { served } from './see.mjs';

const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch(), out = [];
for (const [slow, bare] of [[1, false], [4, false], [4, true]]) {
  const page = await browser.newPage(), cdp = await page.context().newCDPSession(page);
  if (bare) await page.addInitScript(() => delete globalThis.WebAssembly);
  await page.goto(`${site.at}page.css`);
  await cdp.send('Emulation.setCPUThrottlingRate', { rate: slow });
  out.push(await page.evaluate(async ([slow, bare]) => {
    const { Aboard$ } = await import('/sails.js'), { told } = await (await fetch('/crossing.json')).json(), a = Aboard$.make(Float32Array.from(told)), took = [];
    a.Stands(0, true, 0.6, -1.4, true);
    a.Stands(1, true, -0.6, -1.4, false);
    a.Holds(true);
    for (let i = 0; i < (bare ? 160 : 1000); i++) {
      const from = performance.now();
      a.Pass(1 / 60, i / 60);
      a.Say(1 / 60);
      took.push(performance.now() - from);
      if (i % 30 === 0) await new Promise((r) => setTimeout(r, 0));
    }
    const all = took.slice(bare ? 80 : 300).sort((x, y) => x - y), at = (s) => Math.round(all[Math.floor(all.length * s)] * 100) / 100;
    return { slow, wasm: !bare, mean: Math.round((all.reduce((x, y) => x + y) / all.length) * 100) / 100, half: at(0.5), worst5: at(0.95) };
  }, [slow, bare]));
  await page.close();
}
console.log(out.map((o) => JSON.stringify(o)).join('\n'));
await browser.close();
site.close();
