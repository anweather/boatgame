// What opens what: every matter of the people with its door, its ways in, what it leaves behind and what that opens in turn, and whether it can be had at all from a new game. It ends with an error when one of them can never open. Usage: node tools/web-game/minds/matters.mjs [loth|zer]
import { worldOf } from './hears.mjs';
import { openedBy, reachable } from './matters.js';

const world = worldOf(), who = process.argv[2], all = reachable(world).filter(({ matter }) => !who || matter.who === who), never = all.filter((r) => r.never);
for (const { matter: x, ways, leaves, never: shut } of all) {
  console.log(`${x.who}: ${x.id} (${x.door}, weight ${x.weight})${shut ? '  CAN NEVER OPEN' : ''}\n    ${x.about}`);
  for (const w of ways) console.log(`    opens by: ${w.if.join(' and ')}${w.lacks.length ? `  (never so: ${w.lacks.join(', ')})` : ''}  "${w.button}"`);
  const next = openedBy(world, `opened ${x.id}`);
  console.log(`    writes: ${leaves.join('; ')}${next.length ? `; which opens ${next.join(', ')}` : ''}`);
}
console.log(never.length ? `\n${never.length} can never open: ${never.map(({ matter }) => matter.id).join(', ')}` : `\n${all.length} matters, each can be opened from a new game.`);
process.exit(never.length ? 1 : 0);
