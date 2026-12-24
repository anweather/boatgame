// Pictures of the page as somebody sees it, stepped by hand so that every picture is the same each time: node tools/reef-people/look.mjs <folder> [phone] [only,these].
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { opened } from './picture.mjs';

const [folder, ...more] = process.argv.slice(2), phone = more.includes('phone'), only = more.find((m) => m !== 'phone')?.split(',');
mkdirSync(folder, { recursive: true });
const s = await opened(phone ? [390, 844] : [1280, 720], 'index.html#still', { phone });
await s.page.waitForFunction(() => window.reef || !document.getElementById('trouble').hidden, null, { timeout: 60000 });
const steps = (n) => s.page.evaluate((k) => {
  for (let i = 0; i < k; i++) window.reef.frame(0, 0.05, i > k - 3);
}, n);
const Views = {
  first: async () => steps(12),
  gossip: async () => (await s.page.evaluate(() => window.reef.goes(0)), steps(40)),
  greets: async () => (await s.page.evaluate(() => window.reef.goes(2)), steps(38)),
  child: async () => (await s.page.evaluate(() => window.reef.goes(3)), await steps(30), await s.page.click('#say'), steps(40)),
  elder: async () => (await s.page.evaluate(() => window.reef.goes(4)), await steps(30), await s.page.click('#say'), steps(40)),
  father: async () => (await s.page.evaluate(() => window.reef.goes(7)), await steps(30), await s.page.click('#say'), steps(40)),
  close: async () => (await s.page.evaluate(() => (window.reef.goes(5), (window.reef.orbit[2] = 1.0))), await steps(30), await s.page.click('#say'), steps(40)),
  angry: async () => (await s.page.evaluate(() => (window.reef.goes(6), window.reef.felt('angry'))), steps(30)),
  swims: async () => (await s.page.evaluate(() => (window.reef.goes(2), window.reef.moves(window.reef.people[2]), window.reef.moves(window.reef.people[2]))), steps(60)),
  sleeps: async () => (await s.page.evaluate(() => (window.reef.goes(2), [0, 0, 0, 0, 0, 0].forEach(() => window.reef.moves(window.reef.people[2])))), steps(60)),
  bell: async () => (await s.page.evaluate(() => window.reef.set('bell')), steps(30)),
  ideas: async () => (await s.page.click('[data-scene=ideas]'), await s.page.waitForTimeout(1500), steps(12)),
};
for (const [name, does] of Object.entries(Views)) {
  if (only && !only.includes(name)) continue;
  await does();
  await s.page.waitForTimeout(260);
  await steps(1);
  await s.page.screenshot({ path: join(folder, `${name}.jpg`), quality: 88, type: 'jpeg' });
}
console.log(await s.page.evaluate(() => JSON.stringify(window.reef?.stage.counted)), s.said.join('\n').slice(0, 1500));
await s.close();
