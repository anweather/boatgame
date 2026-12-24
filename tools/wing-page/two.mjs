// Two friends over the white: two tabs of one browser in the stand-in room (tools/walk-page/standin), each with a wing, one 26 m beside the other; says what goes over the line, how far the seen wing is from where it truly is, and takes one's picture of the other. Usage: node tools/wing-page/two.mjs <picture.jpg>
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), [picture] = process.argv.slice(2), { pages, said, close } = await opened(join(here, 'out'), 'peak-hanging', { size: [960, 540], standin: { rate: 20 }, tabs: 2 });
for (const [i, page] of pages.entries()) await page.evaluate(async ([i]) => {
  const w = window.walk, g = w.wing, { steers } = await import('./wing.js');
  w.state.share = 0.3;
  w.state.who = i ? 6 : 3;
  g.begins();
  g.lonely = true;
  Object.assign(g.w, { stage: 1, fast: 11, climb: -0.21 });
  Object.assign(g.w.at, { x: -300 - i * 24, y: -90, z: 60 + i * 13 });
  g.off = g.clock;
  g.flownBy = (o) => [0.1, Math.max(-1, Math.min(1, ((i ? 0.12 : 0) - o.bank) * 2))];
}, [i]);
const seen = [];
for (let k = 0; k < 5; k++) {
  await pages[0].bringToFront();
  await pages[0].waitForTimeout(1500);
  const [a, b] = await Promise.all([pages[0].evaluate(() => [...window.walk.together.friends.values()].map((f) => ({ at: f.at, wing: f.said?.wing }))), pages[1].evaluate(() => ({ at: [window.walk.wing.w.at.x, window.walk.wing.w.at.y - 1.5, window.walk.wing.w.at.z], tells: window.walk.wing.tells() }))]);
  seen.push(a[0]?.at ? { off: Math.hypot(...a[0].at.map((v, i) => v - b.at[i])).toFixed(1), wing: a[0].wing, tells: b.tells.wing } : a);
}
console.log(seen.map((s) => JSON.stringify(s)).join('\n'));
await pages[0].evaluate(() => {
  const w = window.walk, f = [...w.together.friends.values()][0], p = w.wing.w.at;
  if (f?.at) Object.assign(w.state, { yaw: Math.atan2(f.at[0] - p.x, f.at[2] - p.z), pitch: 0 });
  w.state.share = 1;
});
await pages[0].addStyleTag({ content: '#bar,#hint,#debug,#birds,#house,#dark{display:none!important}' });
await pages[0].waitForTimeout(1500);
await pages[0].screenshot({ path: picture, type: 'jpeg', quality: 88, timeout: 60000 });
if (said.length) console.log(said.join('\n').slice(0, 1500));
await close();
