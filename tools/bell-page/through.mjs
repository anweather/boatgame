// Plays the diving bell's round through by its two mates, by the cord alone, in a second: how long each was busy, the longest stretch with nothing to do, words, barrels, things, and the dangers met. Usage: node tools/bell-page/through.mjs
import { BellRound$, BellSea$, MateAbove$, MateBelow$ } from './out/rules.js';

const Names = ['waits', 'lowers', 'heaves', 'sends air', 'swings', 'eases the rope'], dt = 1 / 30, r = BellRound$.fresh(), above = MateAbove$.make(r, 1), below = MateBelow$.make(r, 2), spent = {}, seen = {};
let idle = 0, longest = 0, out = 0, quiet = 0, quietest = 0, words = 0;
while (r.now < 900 && !r.ended && !(r.now > 300 && r.rope.paid < 0.05)) {
  above.Step(r, dt);
  below.Step(r, dt);
  r.Step(dt);
  spent[Names[above.does]] = (spent[Names[above.does]] ?? 0) + dt;
  idle = above.does ? 0 : idle + dt;
  longest = Math.max(longest, idle);
  quiet = r.cord.words === words ? quiet + dt : 0;
  words = r.cord.words;
  quietest = Math.max(quietest, quiet);
  if (below.me.place === 2) out += dt;
  for (const [k, on] of [['flame low', r.air.Flame < 0.4], ['rope frayed', r.rope.Worn > 0.4], ['swell told', BellSea$.Told(r.now) > 0.5], ['the lamp pulls', r.lamp.state === 2], ['breath under a quarter', below.me.body.breath < 0.25]]) if (on) seen[k] ??= Math.round(r.now);
}
const whole = Object.fromEntries(Object.entries(spent).map(([k, v]) => [k, Math.round(v)]));
console.log(`${Math.round(r.now)} s; ${r.things.filter((t) => t.state === 4).length} of 3 things; ${above.sent} barrels; ${words} words on the cord, the longest silence ${Math.round(quietest)} s`);
console.log(`on deck: ${Object.entries(whole).map(([k, v]) => `${k} ${v} s`).join(', ')}; longest with nothing to do ${Math.round(longest)} s`);
console.log(`below: out in the water ${Math.round(out)} s in ${below.trips} trips; woke on deck ${below.me.woke} times`);
console.log(`first met: ${Object.entries(seen).map(([k, v]) => `${k} at ${v} s`).join(', ')}`);
