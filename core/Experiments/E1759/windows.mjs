// Asks Windows' own way of drawing about every shader of the made page (#1759), by the walk page's asker (tools/walk-page/windows.mjs, its README says what it needs): `node core/Experiments/E1759/windows.mjs <made page>`. Each program is linked and drawn with once by Direct3D 11 under Wine.
import { mkdtempSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { served } from '../../../tools/walk-page/look.mjs';
import { asked, windows } from '../../../tools/walk-page/windows.mjs';

const there = windows();
if (there.missing) {
  console.log(`not run: ${there.missing}`);
  process.exit(1);
}
const site = await served(resolve(process.argv[2])), { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage();
await page.addInitScript(() => {
  window.programs = [];
  const P = WebGL2RenderingContext.prototype, links = P.linkProgram;
  P.linkProgram = function (p) {
    window.programs.push(this.getAttachedShaders(p).sort((a, b) => this.getShaderParameter(b, this.SHADER_TYPE) - this.getShaderParameter(a, this.SHADER_TYPE)).map((s) => this.getShaderSource(s)));
    return links.call(this, p);
  };
  window.requestAnimationFrame = () => 0;
});
await page.goto(site.at);
await page.waitForFunction(() => window.shown?.ready, null, { timeout: 60000, polling: 200 });
const programs = await page.evaluate(() => window.programs), folder = mkdtempSync(join(tmpdir(), 'one-rock-'));
await browser.close();
site.close();
const names = programs.map(([vert, frag], k) => {
  writeFileSync(join(folder, `p${k}.vert`), vert);
  writeFileSync(join(folder, `p${k}.frag`), frag);
  return `p${k}`;
});
const answers = await asked(there, names, folder, { remembers: false });
for (const n of names) console.log(n, answers.get(n).drawn ? 'draws' : 'FAILS', `${answers.get(n).seconds.toFixed(1)} s`, answers.get(n).said.slice(0, 600));
process.exitCode = names.every((n) => answers.get(n).drawn) ? 0 : 1;
