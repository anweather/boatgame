// Whether an evening stays an evening, for both players: two unseen browsers on the real room server with a bad line, half past five in the afternoon by the game's day; they sail to each town in turn, sit down side by side, one opens the page again, somebody comes by the link; each time both must have the same hour, no earlier than before, and the same height of the sun. Usage: node tools/web-game/site/try-evening.mjs <folder> [--part towns|ashore]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { lets, pair, stands, steers } from './asea.mjs';
import { browsed, goes, isKept, once, passes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), [folder] = args, part = args.includes('--part') ? args[args.indexOf('--part') + 1] : null, Evening = 530, b = await browsed({ server: { late: 75, more: 25 } }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} evening: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });

const sky = (p) => p.evaluate(() => {
  const { state, drawn, key } = window.walk, { hours } = drawn.town.facts, all = [[0, hours.noon], [0.5, hours.low], [1, hours.dusk], ...(hours.after ?? []).map((h) => [h.at, h])], i = Math.max(1, all.findIndex(([at]) => at >= state.t)), [[a, h], [c, k]] = [all[i - 1], all[i]];
  return { key, t: Math.round(state.t * 100) / 100, sun: Math.round(h.sunHigh + ((state.t - a) / (c - a)) * (k.sunHigh - h.sunHigh)) };
});
let last = 0;

async function evening(what, ...pages) {
  const isEvening = (all) => all.every((s) => s.t >= last - 0.01 && s.sun <= 25 && Math.abs(s.t - all[0].t) < 0.06 && Math.abs(s.sun - all[0].sun) < 4), all = await once(() => Promise.all(pages.map(sky)), isEvening);
  holds(what, isEvening(all), JSON.stringify(all));
  last = Math.max(last, Math.min(...all.map((s) => s.t)));
}

async function begun() {
  const both = await pair(b);
  await Promise.all(both.map((p) => p.evaluate((gone) => window.walk.voyage.morning && (window.walk.voyage.morning.gone = gone), Evening)));
  await both[0].evaluate(() => window.walk.voyage.uses(true));
  await steers(both[0], 0.02);
  for (const p of both) await until(p, () => window.walk.key === 'home-village');
  return both;
}

async function towns([ann, ben]) {
  await evening('at home both have it', ann, ben);
  for (const [key, name] of [['cap-landing', 'the caps'], ['cone-landing', 'the mountain'], ['salt-quarter', 'the salt city']]) {
    await steers(ann, 0.12, key);
    for (const p of [ann, ben]) await until(p, (key) => window.walk.voyage.places[key]?.drawn, key);
    await steers(ann, 0.9, key);
    for (const p of [ann, ben]) await until(p, (key) => window.walk.key === key, key);
    await Promise.all([ann, ben].map((p) => passes(p, 1.5)));
    await evening(`before ${name} both have it`, ann, ben);
    for (const p of [ann, ben]) await p.evaluate((key) => {
      const { voyage: v, state } = window.walk, [x, z] = v.frame.here(...v.headOf(key)), at = v.feet();
      Object.assign(state, { yaw: Math.atan2(x - at[0], z - at[2]) + 0.45, pitch: 0.03 });
    }, key);
    await Promise.all([ann, ben].map((p) => shot(p, join(folder, `evening-${key}-${p.name}.png`))));
  }
}

async function ashore([ann, ben]) {
  await lets(ann);
  for (const [p, z] of [[ann, 873.6], [ben, 875]]) {
    await stands(p, 1331, z, 1345, z);
    await p.evaluate(() => window.walk.voyage.morning && (window.walk.voyage.morning.done = true));
  }
  await Promise.all([ann, ben].map((p) => passes(p, 1.5)));
  await evening('ashore both have it', ann, ben);
  for (const p of [ann, ben]) await p.evaluate(() => window.dispatchEvent(new KeyboardEvent('keydown', { code: 'KeyC' })));
  await Promise.all([ann, ben].map((p) => passes(p, 14)));
  await evening('after sitting side by side both have it', ann, ben);
  const eve = await b.opens(ann.url().slice(b.at.length), { name: 'eve' });
  await until(eve, () => /in the home village/.test(document.getElementById('first-line').textContent));
  await goes(eve, 'Eve');
  await passes(eve, 1.5);
  await evening('whoever comes by the link has it too', eve, ann, ben);
  await shot(eve, join(folder, 'evening-comes-eve.png'));
  await Promise.all([ben, eve].map((p) => p.close()));
  await until(ann, () => ![...window.walk.together.friends.values()].some((f) => !f.said?.own));
  await ann.evaluate(() => void (window.kept_ = null));
  await isKept(ann, () => true);
  await ann.reload();
  await goes(ann);
  await passes(ann, 1.5);
  await evening('and whoever opens the page again, with nobody there', ann);
  await shot(ann, join(folder, 'evening-again-ann.png'));
}

try {
  for (const [name, plays] of Object.entries({ towns, ashore })) if (!part || part === name) await plays(await begun());
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 4).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
