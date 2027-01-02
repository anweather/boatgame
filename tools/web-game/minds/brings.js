// What one of the people may bring up of their own accord, one thing at most in a moment: the next thing this player has not found, when they have been finding nothing for a while (a hint in three steps: a look, a remark, plain words when asked outright); what they wear, when it is new to this person; and a piece of news of the world that touches them, once. All of it is worked out by the game from what was done and not done: the lists are here, the words in steering/words.json (`hints`, `news`, `wears`). News lies in the world as rows of small words and is known where it happened at once, elsewhere when a raft has come over from there. No browser, no server.
import { kindOf } from './hears.js';

const Minute = 60e3, Day = 24 * 60 * Minute;
export const Bands = ['red', 'sea-blue', 'yellow', 'purple', 'green', 'orange', 'blue', 'pink', 'cream', 'dark grey', 'sea-green', 'brown', 'lime-green', 'lilac', 'wine-red', 'dark blue'];
export const wearsOf = (v) => (Array.isArray(v) && v.length === 3 && Number.isInteger(v[0]) && v[0] >= 0 && v[0] < 16 && Bands.includes(v[1]) && [0, 1].includes(v[2]) ? { figure: v[0], band: v[1], hat: v[2] === 1 } : null);
export const wornAs = ({ band, hat }) => `${band.replace('-', ' ')} ${hat ? 'hat' : 'bare'}`;

export const Hints = [
  { id: 'mast', did: 'mast', who: ['loth', 'kas', 'rar'], look: 'mast' },
  { id: 'caps', place: 'caps', who: ['rar', 'zer', 'niloth', 'loth'], look: 'caps' },
  { id: 'lantern', did: 'hung', after: 'caps', who: ['widow', 'pilot', 'rar'], look: 'line' },
  { id: 'mountain', place: 'mountain', who: ['pilot', 'rar', 'kas'], look: 'mountain' },
  { id: 'glass', did: 'blew', after: 'mountain', who: ['blower', 'rar'], look: 'fire' },
  { id: 'salt', place: 'salt', who: ['rar', 'zer', 'pilot'], look: 'salt' },
  { id: 'slab', did: 'sawed', after: 'salt', who: ['rar', 'niloth'], look: 'saw' },
];
export const Waits = { look: 5 * Minute, remark: 10 * Minute, between: 4 * Minute }, Did = { carried: 'mast', hung: 'hung', blew: 'blew', sawed: 'sawed', 'mast alone': 'mast', 'mast with': 'mast', 'mast by two': 'mast' };
const Stuck = /\b(stuck|bored|boring|no idea what|nothing to do|what now|give me a hint|a hint)\b/i;

export const asksWhatToDo = (text = '') => Stuck.test(text) || kindOf(text) === 'next';

export function nextFor({ places = [], did = [] } = {}, rows = []) {
  const been = new Set([...places, ...rows.filter((r) => r[2] === 'sailed').map((r) => r[3])]), done = new Set([...did, ...rows.map((r) => Did[r[2]])]);
  return Hints.find((h) => (h.place ? !been.has(h.place) : !done.has(h.did)) && (!h.after || been.has(h.after))) ?? null;
}

export function hintFor(m, { stats = {}, hint = null, rows = [], played = 0 }) {
  const next = nextFor(stats, rows), text = m.words ?? m.chose?.say ?? '';
  if (!next || !['spoken', 'words', 'said'].includes(m.why)) return null;
  if (m.why !== 'spoken' && asksWhatToDo(text)) return { ...next, step: 3 };
  const still = played - (stats.newAt ?? 0), since = played - (hint?.at ?? -Infinity), step = hint?.id === next.id ? hint.step : 0;
  if (m.why === 'said' || !next.who.includes(m.who) || since < Waits.between) return null;
  if (still >= Waits.remark && step >= 1) return { ...next, step: 2 };
  return still >= Waits.look && step === 0 ? { ...next, step: 1 } : null;
}

export const News = { first: /\b(first|never been|reached|found)\b/i, lantern: /\b(lanterns?|glow|hung|line)\b/i, mast: /\b(others|somebody|someone|they|people)\b.*\b(mast|crutches)\b|\bmast\b.*\b(on the crutches|brought|carried)\b/i, storm: /\b(storm|gust|squall)\b|\b(lost|took) (a|the|their) mast\b/i, six: /\b(six|seven|eight|all of them|so many|crowd|one raft)\b/i }, Lasts = 5 * Day, MostNews = 12;
export const isNews = (v) => Array.isArray(v) && v.length === 7 && Number.isSafeInteger(v[0]) && v[0] > 0 && Object.hasOwn(News, v[1]) && typeof v[2] === 'string' && /^[a-z]{1,15}$/.test(v[2]) && Number.isInteger(v[3]) && v[3] > 0 && v[3] < 1000 && Number.isSafeInteger(v[4]) && v[4] >= 0 && /^([0-9a-f]{20})?$/.test(v[5]) && Array.isArray(v[6]) && v[6].length <= 12 && v[6].every((p) => typeof p === 'string' && /^[a-z]{1,15}$/.test(p));

export function happens(news, [what, place, n, by], now, at = place) {
  const at_ = at ? [at] : [];
  const fresh = news.filter((o) => now - o[4] < Lasts), same = fresh.find((o) => o[1] === what && o[2] === place && now - o[4] < Day);
  if (same) return fresh.map((o) => (o === same ? [o[0], what, place, what === 'six' || what === 'first' ? Math.max(o[3], n) : o[3] + n, now, o[5] === by ? by : '', [...new Set([...o[6], ...at_])]] : o));
  return [...fresh, [(news.at(-1)?.[0] ?? 0) + 1, what, place, n, now, by, at_]].slice(-MostNews);
}

export const spreads = (news, from, to) => news.map((o) => (o[6].includes(from) && !o[6].includes(to) ? [...o.slice(0, 6), [...o[6], to]] : o));

export function newsFor(m, person, news, { told = [], own = '', now }) {
  const one = [...news].reverse().find(([id, what, , , at, by, knows]) => person.touched?.includes(what) && now - at < Lasts && by !== (own || null) && knows.includes(person.crew && m.afloat ? person.place : m.place) && !told.includes(`${id} ${m.who}`));
  return one ? { id: one[0], what: one[1], place: one[2], n: one[3] } : null;
}
export const speaksOfNews = (say, uses, { what }) => uses === 'news' || News[what].test(say);

const Serious = /\b(sad|died|dead|death|lonely|alone|afraid|scared|cry|crying|hurt|miss(ed|ing)?)\b/i;
export function bringsUp(m, person, kept) {
  if (!m.spoken || !['spoken', 'words', 'said'].includes(m.why) || Serious.test(m.words ?? '')) return {};
  const hint = hintFor(m, kept);
  if (hint) return { hint };
  const { wore = null, wears = null, news = [] } = kept;
  if (wears && m.why !== 'said' && m.stands?.stage !== 'wronged' && wore?.[0] !== wornAs(wears)) return { wears };
  const one = m.stands?.stage === 'wronged' || m.fresh || m.first ? null : newsFor(m, person, news, kept);
  return one ? { news: one } : {};
}
