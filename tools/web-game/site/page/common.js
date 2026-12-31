// The common world in the page: whether one is in it, the hour there (it goes by the server's clock from a bright morning to dusk and back, an hour round, the same for all and nobody's to turn), which of several rafts has room, who tells what when many are in many places, and what is said of it on the first screen. No game in it, and nothing drawn.
export const Round = 3600e3, Step = 5000, Most = 4;

export const hourAt = (now) => 0.12 + 1.66 * ((1 - Math.cos((((Math.floor(now / Step) * Step) % Round) / Round) * 2 * Math.PI)) / 2) ** 1.25;

const joined = (names) => (names.length < 2 ? names.join('') : `${names.slice(0, -1).join(', ')} and ${names.at(-1)}`);

export function whoOf(there, isFoul = () => false) {
  const names = there.map((t) => (t.name && !isFoul(t.name) ? t.name : 'somebody')), known = names.filter((n) => n !== 'somebody').slice(0, 3), more = names.length - known.length, all = more ? [...known, known.length ? (more > 1 ? `${more} more` : 'somebody else') : more > 1 ? `${more} people` : 'somebody'] : known;
  const said = joined(all);
  return { said: said.charAt(0).toUpperCase() + said.slice(1), are: there.length > 1 ? 'are' : 'is' };
}

export function lineOf(common, isFoul) {
  const { there, full, n } = common, who = whoOf(there, isFoul), first = full ? `${full > 1 ? `The first ${full} worlds are` : 'The first world is'} full just now, so this is the ${['', 'first', 'second', 'third', 'fourth'][n] ?? `${n}th`}. ` : '';
  return `${first}${there.length ? `${who.said} ${who.are} there now.` : full ? 'Whoever comes next will be here too.' : 'Nobody is there just now. Whoever comes will be in the same world.'}`;
}

export function roomyIn(others, own = 0) {
  const aboard = new Map();
  for (const { said: s } of others) if (s.on === 'raft') aboard.set(s.raft, (aboard.get(s.raft) ?? 0) + 1);
  return others.filter(({ said: s }) => s.her && (aboard.get(s.raft) ?? 0) < Most).sort((a, b) => (b.said.raft === own) - (a.said.raft === own) || (aboard.get(b.said.raft) ?? 0) - (aboard.get(a.said.raft) ?? 0) || a.said.raft - b.said.raft)[0] ?? null;
}

export function sharesMorning(state, whole, known) {
  if (!state.dawn) return false;
  return known || (state.place === 'the-cay' && !state.on && !whole);
}
