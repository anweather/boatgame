// A rule on its page, in a real browser: a rule laid out as tools/make/new-rule.mjs lays one, moving; a file saved is on the page with everything where it was; a slider turns the rule and Keep writes that number alone; what the browser cannot run is said and the last rule goes on. Left out, and said so, without .NET 8 or Playwright.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet } from './dotnet.mjs';
import { here, kept, numbersIn, serve } from './serve.mjs';
import { rule } from '../make/new-rule.mjs';

let chromium = null;
try { ({ chromium } = createRequire(import.meta.url)('playwright')); } catch { }
const skip = !hasNet() ? 'no .NET 8 on this machine' : !chromium ? 'no Playwright on this machine' : false, text = rule('PageTried', 'It lifts off before you touch it.');

test('Keep changes one number of Settings.Usual and nothing else', () => {
  assert.deepEqual(numbersIn(text).map((n) => n.name), ['near', 'calm', 'speed', 'rises']);
  assert.equal(kept(text, 'speed', 5.25), text.replace('speed = 4f', 'speed = 5.25f'));
  assert.throws(() => kept(text, 'far', 1), /no number far/);
  assert.throws(() => kept(text, 'speed', NaN), /not a number/);
});

test('the rule moves, a save is taken up in its stride, a slider turns it, a refusal is said', { skip, timeout: 120000 }, async () => {
  const folder = mkdtempSync(join(here, 'out-')), file = join(folder, 'PageTried.cs');
  writeFileSync(file, text);
  const page = await serve('PageTried', 0, { name: 'PageTried', file, see: 'It lifts off.' }), b = await chromium.launch();
  try {
    const p = await b.newPage(), wrong = [], now = () => p.evaluate(() => JSON.parse(JSON.stringify(globalThis.shown)));
    p.on('pageerror', (e) => wrong.push(String(e)));
    await p.goto(page.url);
    await p.waitForFunction(() => globalThis.shown?.state);
    assert.equal((await now()).state.away, false);
    await p.keyboard.down('ArrowUp');
    await p.waitForFunction(() => globalThis.shown.state.away && globalThis.shown.state.at.y > 1);
    await p.keyboard.up('ArrowUp');
    writeFileSync(file, text.replace('near = 3f', 'near = 5f'));
    const after = await p.waitForFunction(() => globalThis.shown.settings.near === 5 && JSON.stringify(globalThis.shown), null, { polling: 'raf' });
    assert.ok(JSON.parse(await after.jsonValue()).state.at.y > 1, 'it began again instead of going on');
    await p.locator('input[name=speed]').evaluate((e) => { e.value = 7; e.oninput(); });
    assert.equal((await now()).settings.speed, 7);
    await p.locator('label', { hasText: 'speed' }).locator('button').click();
    await p.waitForFunction(() => document.querySelector('label:nth-child(3) button').disabled);
    assert.equal(readFileSync(file, 'utf8'), text.replace('near = 3f', 'near = 5f').replace('speed = 4f', 'speed = 7f'));
    writeFileSync(file, text.replace('float far = off.magnitude;', 'float far = new System.Random(1).Next();'));
    await p.locator('#refused').waitFor({ state: 'visible' });
    assert.match(await p.locator('#refused').textContent(), /PageTried\.cs:\d+ .*Random/);
    assert.ok((await now()).state, 'the last rule goes on');
    assert.deepEqual(wrong, []);
  } finally {
    await b.close();
    page.stop();
    rmSync(folder, { recursive: true });
  }
});
