// Asks Windows' own compiler, under Wine, about every shader of the page falling-water, by tools/walk-page/windows.mjs's own asking (needs what that file's top says). Usage: node tools/falling-water/windows.mjs
import { createHash } from 'node:crypto';
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { asked, windows } from '../walk-page/windows.mjs';
import { build, here } from './make.mjs';

const { chromium } = createRequire(import.meta.url)('playwright'), there = windows(), folder = join(build, 'texts');
if (there.missing) throw new Error(`not run: ${there.missing}`);
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage();
await page.addInitScript(() => {
  window.programs = [];
  const P = WebGL2RenderingContext.prototype, links = P.linkProgram;
  P.linkProgram = function (p) {
    window.programs.push(this.getAttachedShaders(p).sort((a, b) => (this.getShaderParameter(a, this.SHADER_TYPE) === this.VERTEX_SHADER ? -1 : 1)).map((s) => this.getShaderSource(s)));
    return links.call(this, p);
  };
});
await page.goto(`file://${resolve(here, 'out/falling-water.html')}`);
await page.waitForFunction(() => window.water?.state.drawn > 0, null, { timeout: 60000 });
const programs = await page.evaluate(async () => {
  for (const name of Object.keys(rounds)) await window.water.readied(name);
  return window.programs;
}), ids = programs.map(([vert, frag]) => {
  const id = createHash('sha1').update(`${vert}\0${frag}`).digest('hex').slice(0, 12);
  writeFileSync(join(folder, `${id}.vert`), vert);
  writeFileSync(join(folder, `${id}.frag`), frag);
  return id;
});
await browser.close();
const answers = await asked(there, ids, folder), bad = ids.filter((id) => !answers.get(id).drawn);
for (const id of ids) console.log(`${answers.get(id).seconds.toFixed(1)} s ${id} ${answers.get(id).said}`);
console.log(bad.length ? `${bad.length} of ${ids.length} do not draw on Windows` : `all ${ids.length} draw by Direct3D 11`);
process.exitCode = bad.length ? 1 : 0;
