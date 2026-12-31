// How deep somebody thinks: never, when spoken to, now and then, or with a plan; who rises and who sinks again; and how a purse that runs low takes everybody down with it. No browser, no server.
export const Tiers = ['scripted', 'simple', 'crew', 'main'];
export const Depth = {
  scripted: { every: 0, spoken: false },
  simple: { every: 0, spoken: true, model: 'claude-haiku-5-5', out: 400, talk: 4, rows: 6 },
  crew: { every: 20, spoken: true, model: 'claude-haiku-5-5', out: 400, talk: 6, rows: 12 },
  main: { every: 60, spoken: true, model: 'claude-sonnet-5-5', out: 700, talk: 8, rows: 12, plans: true },
};
export const Storyteller = { model: 'claude-opus-5-5', out: 4000 }, Alone = 90;

export const below = (tier, by) => Tiers[Math.max(0, Tiers.indexOf(tier) - by)];

export function tierOf({ base = 'scripted', spoken = false, typed = false, aboard = false, since = Infinity, sinks = 0 }) {
  let at = Tiers.indexOf(base);
  if (spoken || since < Alone) at = Math.max(at, 1);
  if (aboard || typed) at = Math.max(at, 2);
  return below(Tiers[at], sinks);
}

export function thinksNow(tier, { why, spoken = false, since = Infinity, alone = false }) {
  if (alone || tier === 'scripted') return false;
  if (spoken || ['spoken', 'said', 'words', 'given'].includes(why)) return true;
  if (tier === 'simple') return false;
  return why === 'happened' || since >= Depth[tier].every;
}
