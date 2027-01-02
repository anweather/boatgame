// How deep somebody thinks: what kind of talk a moment is (talkOf), and one table that says which kind goes where (Goes: `own` is the person's own depth, the small model for most; the others are deeper ones of the list); what each depth asks of which model, for how long at most; and how a purse that runs low takes everybody down with it: what would go to the large model goes to the middle one first, and only then to the person's own. No browser, no server.
import { partOf } from './knock.js';
import { besideOf, goesOn, kindOf, partsOf } from './typed.js';

export const Goes = {
  first: 'deep',
  again: 'own',
  small: 'own',
  chosen: 'own',
  happened: 'own',
  idle: 'own',
  typed: 'deep',
  granted: 'middle',
  errand: 'middle',
  joke: 'deeper',
  story: 'deeper',
  knock: 'deeper',
};

export const Tiers = ['scripted', 'simple', 'crew', 'main'];
export const Depth = {
  scripted: { every: 0, spoken: false },
  simple: { every: 0, spoken: true, model: 'claude-haiku-5-5', effort: 'low', out: 400, talk: 6, rows: 6 },
  crew: { every: 20, spoken: true, model: 'claude-haiku-5-5', effort: 'low', out: 400, talk: 8, rows: 12 },
  main: { every: 60, spoken: true, model: 'claude-sonnet-5-5', effort: 'low', out: 700, talk: 8, rows: 12, plans: true },
  note: { every: 0, spoken: false, model: 'claude-haiku-5-5', effort: 'low', out: 80, talk: 8, rows: 0 },
  plan: { every: 0, spoken: true, model: 'claude-sonnet-5-5', effort: 'low', out: 600, talk: 4, rows: 6, within: 6000 },
  middle: { every: 0, spoken: true, model: 'claude-sonnet-5-5', effort: 'low', out: 700, talk: 8, rows: 12, within: 5000 },
  deep: { every: 0, spoken: true, model: 'claude-opus-5-5', effort: 'low', out: 900, talk: 8, rows: 12, thinks: true, within: 7000 },
  deeper: { every: 0, spoken: true, model: 'claude-opus-5-5', effort: 'medium', out: 2400, talk: 8, rows: 12, thinks: true, within: 9000 },
};
export const Storyteller = { model: 'claude-opus-5-5', out: 4000 }, Alone = 90;

const Small = /^\W*(hi|hey|hello|yo|hallo|howdy|good (morning|day|evening|night)|thanks|thank you|cheers)( (there|again|so much|a lot|rar|kas|zer|loth|niloth|pilot|widow|friend))*\W*$/i, kinds = (text) => partsOf(text).map(kindOf);
export function talkOf(m) {
  const text = m.words ?? m.chose?.say ?? '';
  if (m.why === 'spoken') return m.first ? 'first' : 'again';
  if (m.why === 'idle') return 'idle';
  if (m.why === 'given' || ['granted', 'told'].includes(m.what)) return 'granted';
  if (m.what === 'is back') return 'errand';
  if (m.why === 'happened') return 'happened';
  if (partOf(m)) return 'knock';
  const asked = ['joke', 'story'].find((k) => kinds(text).includes(k));
  if (asked) return asked;
  if (/\b(another|one more|again)\b/i.test(text) && goesOn(text, (m.talk ?? []).slice(-5, -1).filter(([who]) => !who).map(([, t]) => t))) return 'joke';
  if (m.why === 'said') return 'chosen';
  return Small.test(text) || (besideOf(text) && text.trim().split(/\s+/).length < 4) ? 'small' : 'typed';
}

export const below = (tier, by) => Tiers[Math.max(0, Tiers.indexOf(tier) - by)];

export function tierOf({ base = 'scripted', spoken = false, typed = false, aboard = false, since = Infinity, sinks = 0, talk = null, lows = 0 }) {
  let at = Tiers.indexOf(base);
  const low = Math.max(sinks, lows);
  if (talk && Goes[talk] !== 'own' && low < 2) return low ? 'middle' : Goes[talk];
  if (spoken || since < Alone) at = Math.max(at, 1);
  if (aboard || typed) at = Math.max(at, 2);
  return below(Tiers[at], sinks);
}

export const isDeep = (tier) => !!Depth[tier]?.thinks;

export function thinksNow(tier, { why, spoken = false, since = Infinity, alone = false }) {
  if (alone || tier === 'scripted') return false;
  if (spoken || isDeep(tier) || ['spoken', 'said', 'words', 'given'].includes(why)) return true;
  if (tier === 'simple') return false;
  return why === 'happened' || since >= Depth[tier].every;
}
