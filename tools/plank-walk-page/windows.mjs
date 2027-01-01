// Asks Windows' own way of drawing about every shader of the plank walk's page, with no Windows (the tool is tools/walk-page/windows.mjs of feature/walk-page-third: Direct3D 11 and Microsoft's compiler under Wine). Usage: node tools/plank-walk-page/windows.mjs.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { asked, windows } from '../walk-page/windows.mjs';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), folder = join(here, 'build/texts'), there = windows();
if (there.missing) console.log(`not run: ${there.missing}`);
else {
  mkdirSync(folder, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width: 320, height: 200 } });
  await page.addInitScript(() => {
    window.programs = [];
    const P = WebGL2RenderingContext.prototype, links = P.linkProgram;
    P.linkProgram = function (p) {
      window.programs.push(this.getAttachedShaders(p).sort((a, b) => this.getShaderParameter(b, this.SHADER_TYPE) - this.getShaderParameter(a, this.SHADER_TYPE)).map((s) => this.getShaderSource(s)));
      return links.call(this, p);
    };
  });
  await page.goto(`file://${resolve(here, 'out/plank-walk.html')}`);
  await page.waitForFunction(() => window.plank?.state.drawn > 0, null, { timeout: 50000 });
  const names = await page.evaluate(() => window.programs), ids = names.map((_, k) => `plank-${k}`);
  await browser.close();
  names.forEach(([vert, frag], k) => { writeFileSync(join(folder, `${ids[k]}.vert`), vert); writeFileSync(join(folder, `${ids[k]}.frag`), frag); });
  const answers = await asked(there, ids, folder, { hands: 3, remembers: false }), bad = ids.filter((id) => !answers.get(id).drawn);
  for (const id of ids) console.log(`${id} ${answers.get(id).seconds.toFixed(1)} s ${answers.get(id).drawn ? 'draws' : `FAILS: ${answers.get(id).said}`}`);
  console.log(bad.length ? `${bad.length} of ${ids.length} do not draw on Windows` : `all ${ids.length} draw by Direct3D 11`);
  process.exitCode = bad.length ? 1 : 0;
}
