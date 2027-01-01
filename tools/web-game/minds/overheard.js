// What two of them say to each other about what the players did, when somebody stands near and nobody is spoken to: which of the told talks (people.json, `overheard`) fits this place and what has happened, never the same one twice, and never one that is meant for whoever hears it. No browser, no server.
export const Beside = 'beside';

export function overheardNow(all, { place, facts, had = [], here }) {
  return all.find((t) => t.place === place && !had.includes(t.id) && [t.if].flat().every((f) => facts.has(f)) && t.two.every((id) => here(id))) ?? null;
}

export const factsOfAll = (done, more = []) => new Set([...done.map((d) => `did ${d}`), ...more]);
