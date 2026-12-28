// The fresh city's page (#1792): it opens without a fault, draws every step, and feet get along every street from end to end on what it holds firm. PAGE=<made page> node --test tools/fresh-city-page/page.test.mjs
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { test } from 'node:test';
import { opened } from '../erosion-page/look.mjs';

const made = process.env.PAGE;

test('every step draws and every street is walked', { skip: !made || !existsSync(made) ? 'PAGE names no made page' : false }, async () => {
  const { page, wrong, close } = await opened(made, { size: [320, 200] });
  const told = await page.evaluate(() => {
    const p = window.page, step = document.getElementById('step'), city = p.city(), [mx, my] = city.middle, stops = [];
    for (let k = 0; k <= 8; k++) {
      step.value = k;
      step.oninput({ target: step });
      p.state.shown = k;
      p.draw();
    }
    for (const w of city.ways)
      for (let k = 1; k < w.line.length; k++) {
        const a = [w.line[k - 1][0] - mx, w.line[k - 1][1] - my], b = [w.line[k][0] - mx, w.line[k][1] - my], n = Math.max(1, Math.round(Math.hypot(b[0] - a[0], b[1] - a[1]) / 0.5));
        if (Math.max(...a.map(Math.abs), ...b.map(Math.abs)) > city.half - 4 || city.courts.some((c) => Math.hypot(a[0] + mx - c.at[0], a[1] + my - c.at[1]) < c.radius + 9)) continue;
        for (let i = 0; i < n; i++) {
          const at = (t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t], from = at(i / n), to = at((i + 1) / n);
          if (p.barred(...to)) stops.push(`${w.name}: a building at ${to.map(Math.round)}`);
          else if (Math.abs(p.firm(...to) - p.firm(...from)) > 0.9) stops.push(`${w.name}: a step of ${(p.firm(...to) - p.firm(...from)).toFixed(1)} m at ${to.map(Math.round)}`);
        }
      }
    return { stops, wrong: p.wrong ?? null };
  });
  await close();
  assert.equal(told.wrong, null);
  assert.deepEqual(wrong, []);
  assert.deepEqual(told.stops, []);
});
