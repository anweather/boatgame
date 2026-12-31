// The common world in the page: whether one is in it, the hour there (it goes by the server's clock from a bright morning to dusk and back, an hour round, the same for all and nobody's to turn), which of several rafts has room, who tells what when many are in many places, and what is said of it on the first screen. No game in it, and nothing drawn.
import { listing, Says } from './says.js';

export const Round = 3600e3, Step = 5000, Most = 4;

export const hourAt = (now) => 0.12 + 1.66 * ((1 - Math.cos((((Math.floor(now / Step) * Step) % Round) / Round) * 2 * Math.PI)) / 2) ** 1.25;

export function whoOf(there, isFoul = () => false) {
  const names = there.map((t) => (t.name && !isFoul(t.name) ? t.name : '')), known = names.filter(Boolean).slice(0, 3), more = names.length - known.length, all = more ? [...known, known.length ? (more > 1 ? Says.andMore(more) : Says.someoneElse) : more > 1 ? Says.people(more) : Says.someone] : known;
  return { all, said: listing(all) };
}

export function lineOf(common, isFoul) {
  const { there, full, n } = common, { all } = whoOf(there, isFoul), playing = there.length ? Says.playing(all, there.length) : full ? '' : Says.noOne;
  return [full ? Says.worldFull(full, n) : '', playing].filter(Boolean).join(' ');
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
