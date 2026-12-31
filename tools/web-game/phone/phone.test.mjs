// What phones do not all have, asked of this branch's page in a browser at the four places: no shader leans on a coarser number than highp, on more pictures, numbers or ways between corner and dot than the least WebGL2 promises, no extension is needed, nothing goes wrong on the card, and it all lies under 250 MB at the finest measure (a card taken away: lost.mjs). And the speed test's one line is as it is told. Needs the made page (node tools/walk-sail/make.mjs).
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { join } from 'node:path';
import { after, before, test } from 'node:test';
import { browserOf, lineOf, named, rateOf } from '../../walk-page/page/speed.js';
import { Places, laid, opened, root } from './lib.mjs';

const skip = existsSync(join(root, 'tools/walk-sail/out/the-cay')) ? false : 'the page is not made', Most = 250e6;
let on = null;
before(async () => {
  if (!skip) on = await opened({ folder: laid(), still: true, share: 0.4, before: `window.asked = new Set(); { const g = WebGL2RenderingContext.prototype, real = g.getExtension; g.getExtension = function (n) { window.asked.add(n); return null; }; }` });
});
after(() => on?.close());

test('the four places are drawn with no extension at all, and the card has nothing to say', { skip }, async () => {
  for (const p of Places) assert.equal(await on.page.evaluate(async (p) => (await window.goes(p, 12), window.walk.drawn.gl.getError()), p), 0, p);
  assert.deepEqual(on.said, []);
});

test('no shader asks for more than every phone has', { skip }, async () => {
  const all = await on.page.evaluate(() => {
    const { gl } = window.walk.drawn, out = [];
    for (const { p, source } of gl.made.values()) {
      const images = new Set([gl.SAMPLER_2D, gl.SAMPLER_3D, gl.SAMPLER_2D_SHADOW, gl.SAMPLER_CUBE_SHADOW]), rows = { [gl.FLOAT_MAT4]: 4 };
      let pictures = 0, numbers = 0;
      for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) {
        const u = gl.getActiveUniform(p, i);
        if (images.has(u.type)) pictures++;
        else numbers += u.size * (rows[u.type] ?? 1);
      }
      out.push({ name: source.frag.slice(-80), pictures, numbers, ways: (source.vert.match(/^\s*(flat )?out /gm) ?? []).length, coarse: /\b(mediump|lowp)\b/.test(source.vert + source.frag) });
    }
    return out;
  });
  assert.ok(all.length > 12, `${all.length}`);
  for (const s of all) assert.ok(s.pictures <= 16 && s.numbers <= 224 && s.ways <= 15 && !s.coarse, JSON.stringify(s));
});

test('it all lies under 250 MB at the finest measure', { skip }, async () => {
  const held = await on.page.evaluate(() => [...window.books.held.values()].reduce((s, h) => s + h.bytes, 0)), dots = 430 * 932 * 1.8 ** 2;
  assert.ok(held + dots * 44 < Most, `${Math.round((held + dots * 44) / 1e6)} MB`);
});

test('the line says what was seen, in one row', () => {
  const rates = Object.fromEntries(Places.map((p) => [p, rateOf([...Array(95).fill(16.7), ...Array(5).fill(33.3)])]));
  assert.equal(lineOf({ rates, size: [700, 1519], screen: [1170, 2532], card: 'ANGLE (Qualcomm, Adreno (TM) 619, OpenGL ES 3.2)', sent: 9.2e6, measure: '1.80 dots, 60, 4 of 4', browser: 'Chrome 143' }), 'Boat speed: cay 57/30, sea 57/30, dock 57/30, fire 57/30; 700x1519 of 1170x2532 (1.80 dots, 60, 4 of 4); Qualcomm Adreno (TM) 619; Chrome 143; 9.2 MB');
  assert.equal(named('Apple GPU'), 'Apple GPU');
  assert.equal(named('ANGLE (NVIDIA, NVIDIA GeForce GTX 980 Direct3D11 vs_5_0 ps_5_0), or similar'), 'NVIDIA NVIDIA GeForce GTX 980 or similar', 'Firefox says a cover name, and says so');
  assert.equal(named('Apple M1, or similar'), 'Apple M1 or similar');
  assert.match(named(`${'A card with a long name '.repeat(5)}, or similar`), /^.{40,48} or similar$/);
});

test('the speed line names the browser and its version', () => {
  const mac = 'Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko)', phone = 'Mozilla/5.0 (iPhone; CPU iPhone OS 19_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko)';
  assert.deepEqual(
    [`${mac} Chrome/143.0.0.0 Safari/537.36`, `${mac} Chrome/143.0.0.0 Safari/537.36 Edg/142.0.0.0`, 'Mozilla/5.0 (Macintosh; Intel Mac OS X 10.15; rv:146.0) Gecko/20100101 Firefox/146.0', `${phone} Version/19.1 Mobile/15E148 Safari/604.1`, `${phone} CriOS/143.0.1 Mobile/15E148 Safari/604.1`, `${mac} SamsungBrowser/29.0 Chrome/136.0.0.0 Mobile Safari/537.36`, 'a kettle'].map(browserOf),
    ['Chrome 143', 'Edge 142', 'Firefox 146', 'Safari 19.1', 'Chrome 143', 'Samsung 29', 'another browser']
  );
});
