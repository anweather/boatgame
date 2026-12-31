// The worlds this browser has the keys of, twelve at the most, and the common ones (common.js) beside them: kept in its memory with a secret for each (32 signs, told to the server alone), what the server last said of them, what each is called and its sign (a sail in colours of its own over the place and the hour one left), and the asking: how they stand, off the list, another name, a word for another phone. No game in it, and nothing drawn but the sign.
export const Most = 12, Commons = 6, Near = 14, WordLong = 8, Shelf = 'worlds';
const Signs = '34679CDFHJKMNPQRTVWXY', Code = /^[A-Z0-9]{6}$/, Key = /^[0-9a-f]{32}$/, Day = 86400e3;
const Firsts = ['Long', 'Quiet', 'Red', 'Early', 'Salt', 'Low', 'Bright', 'Slow', 'High', 'Warm', 'Grey', 'Far', 'Small', 'Late', 'Blue', 'Windy', 'Old', 'Still', 'White', 'Green', 'Round', 'Steady', 'Wide', 'Golden'];
const Seconds = ['Swell', 'Tern', 'Reef', 'Lantern', 'Cay', 'Rope', 'Heron', 'Tide', 'Kelp', 'Oar', 'Cowrie', 'Smoke', 'Palm', 'Gull', 'Shoal', 'Raft', 'Current', 'Mast', 'Lagoon', 'Driftwood', 'Breaker', 'Harbour', 'Conch', 'Sail'];
const Places = { 'the-cay': 'on the beach', 'home-village': 'in the village', 'cap-landing': 'in the town in the caps', 'cone-landing': 'at the smoking mountain', 'salt-quarter': 'in the white salt city', 'near-village': 'in the near village', 'home-hill': 'on the hill behind the village' };
const With = { rar: 'Rar', kas: 'Kas' };
const Sails = ['#c9503c', '#e0a13a', '#3f7f8c', '#7a9a4a', '#d8c9a4', '#8a5a86', '#d77f5b', '#4b6ea8'];
const Lands = { 'the-cay': 'M4 41Q16 34 30 41Z', 'home-village': 'M2 41Q10 27 20 33T38 41Z', 'cap-landing': 'M5 41V33Q9 25 14 33V41ZM15 41V30Q21 19 28 30V41Z', 'cone-landing': 'M2 41L17 18L21 18L36 41Z', 'salt-quarter': 'M3 41V31H12V26H22V31H32V41Z' };

const mixed = (n) => ((n = Math.imul(n ^ (n >>> 15), 2246822519)), (n = Math.imul(n ^ (n >>> 13), 3266489917)), (n ^ (n >>> 16)) >>> 0);
export const hashOf = (code) => mixed([...code].reduce((n, c) => Math.imul(n ^ c.charCodeAt(0), 16777619) >>> 0, 2166136261));
export const ownName = (code) => `The ${Firsts[hashOf(code) % 24]} ${Seconds[Math.floor(hashOf(`${code}.`) / 24) % 24]}`;
export const nameOf = ({ code, told, common }, isFoul = () => false) => (common ? 'The world everybody comes to' : told?.name && !isFoul(told.name) ? told.name : ownName(code));
export const wordIn = (hash) => {
  const word = hash.replace(/^#/, '').replace(/[\s-]/g, '').toUpperCase();
  return word.length === WordLong && [...word].every((c) => Signs.includes(c)) ? word : null;
};
export const spelt = (word) => `${word.slice(0, 4)} ${word.slice(4)}`;

const stored = (v) => {
  try {
    if (v) localStorage.setItem(Shelf, JSON.stringify(v));
    return JSON.parse(localStorage.getItem(Shelf) ?? '[]');
  } catch {
    return [];
  }
};

export function listed() {
  const all = stored();
  return Array.isArray(all) ? all.filter((w) => w && Code.test(w.code) && Key.test(w.key)).slice(0, Most + Commons) : [];
}

export const ownOf = (all = listed()) => all.filter((w) => !w.common);
export const isKept = (code) => listed().find((w) => w.code === code) ?? null;
export const freshKey = () => Array.from(crypto.getRandomValues(new Uint8Array(16)), (b) => b.toString(16).padStart(2, '0')).join('');

export function takes(code, key = null, now = Date.now(), common = false) {
  const all = listed(), was = all.find((w) => w.code === code), isCommon = common || !!was?.common;
  if (!was && !isCommon && ownOf(all).length >= Most) return null;
  const one = { ...(isCommon ? { common: true } : {}), ...(was ?? { code }), key: key ?? was?.key ?? freshKey(), at: now };
  return stored([one, ...all.filter((w) => w !== was)]).some?.((w) => w.code === code) ? one : null;
}

export function lasts(code) {
  if (listed().some((w) => w.code === code && !w.lasted)) stored(listed().map((w) => (w.code === code ? { ...w, lasted: true } : w)));
}

export function forgets(code) {
  stored(listed().filter((w) => w.code !== code));
  try {
    localStorage.removeItem(`minds ${code}`);
  } catch {}
}

const isIn = (common, code) => Array.isArray(common?.codes) && common.codes.includes(code);

async function posts(base, body) {
  const r = await fetch(`${base}party`, { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify(body) });
  return { ok: r.ok, code: r.status, said: r.status === 200 ? await r.json() : null };
}

export async function asks(base, { common = false, not = '' } = {}) {
  const all = listed();
  if (!all.length && !common) return false;
  const { said } = await posts(base, { t: 'worlds', all: all.map(({ code, key }) => [code, key]), ...(common ? { common, not } : {}) }).catch(() => ({}));
  if (!Array.isArray(said?.all)) return false;
  const now = new Map(all.map((w, i) => [w.code, said.all[i]]));
  stored(listed().filter((w) => !now.has(w.code) || now.get(w.code) || w.told || w.lasted).map((w) => (!now.has(w.code) ? w : now.get(w.code) ? { ...w, told: now.get(w.code), gone: false } : { ...w, gone: true })).map(({ common: was, ...w }) => (isIn(said.common, w.code) || (was && !said.common) ? { ...w, common: true } : w)));
  return common && Code.test(said.common?.code) && Array.isArray(said.common.there) ? { common: said.common } : true;
}

export async function takesOff(base, { code, key }) {
  const { ok } = await posts(base, { t: 'off', at: [code, key] }).catch(() => ({}));
  if (ok) forgets(code);
  return !!ok;
}

export async function calls(base, { code, key }, name) {
  const { ok } = await posts(base, { t: 'names', at: [code, key], name }).catch(() => ({}));
  return !!ok;
}

export const lends = async (base, { code, key }) => (await posts(base, { t: 'lends', at: [code, key] }).catch(() => ({}))).said ?? null;

export async function brings(base, word) {
  const { said } = await posts(base, { t: 'brings', word }).catch(() => ({}));
  if (!Code.test(said?.party) || !Key.test(said?.key)) return { why: 'none' };
  const one = takes(said.party, said.key);
  return one ? { one } : { why: 'full' };
}

export function whenOf(at, now = Date.now()) {
  const gone = Math.max(0, now - at), days = Math.round((new Date(now).setHours(0, 0, 0, 0) - new Date(at).setHours(0, 0, 0, 0)) / Day);
  if (gone < 3600e3) return 'just now';
  if (days <= 0) return 'earlier today';
  if (days === 1) return 'yesterday';
  return days < 14 ? `${days} days ago` : days < 60 ? `${Math.round(days / 7)} weeks ago` : `${Math.round(days / 30)} months ago`;
}

const joined = (names) => (names.length < 2 ? names.join('') : `${names.slice(0, -1).join(', ')} and ${names.at(-1)}`), placed = (at) => (!at?.place ? '' : at.on ? ' on the raft' : ` ${Places[at.place] ?? ''}`);

export function awayOf(w, there = [], isFoul = () => false) {
  const names = [...new Set((w?.told?.crew ?? []).filter((c) => c.name && !isFoul(c.name) && !there.includes(c.name)).map((c) => c.name))], some = names.slice(0, 3), more = names.length - some.length;
  return names.length ? `${joined(more > 0 ? [...some, `${more} more`] : some)} ${names.length > 1 ? 'are' : 'is'} not here now.` : '';
}

export function linesOf({ told, gone }, { isFoul = () => false, now = Date.now() } = {}) {
  if (gone) return { who: 'It is no longer there.', here: '', when: '' };
  if (!told) return { who: '', here: '', when: '' };
  const called = (c) => (!c.name || isFoul(c.name) ? 'Somebody' : c.name), there = told.crew.filter((c) => c.here), rest = told.crew.filter((c) => !c.here).map(called), many = rest.slice(0, 3), more = rest.length - many.length + told.more;
  const here = there.length ? `${joined(there.slice(0, 3).map(called))} ${there.length > 1 ? 'are' : 'is'} there now${there.length === 1 ? `,${placed(there[0].here)}`.replace(/,$/, '') : ''}` : '';
  return { here, who: many.length ? `With ${joined(more > 0 ? [...many, `${more} more`] : many)}` : there.length ? '' : 'Nobody else yet', when: `${there.length ? '' : `Last played ${whenOf(told.played, now)}`}${told.days <= Near ? `${there.length ? '' : '. '}Gone in ${told.days} ${told.days === 1 ? 'day' : 'days'} if nobody plays` : ''}`, mine: told.mine ? `You were${placed(told.mine)}${With[told.mine.with] ? ` with ${With[told.mine.with]}` : ''}` : '' };
}

export function signOf({ code, told }) {
  const n = hashOf(code), a = Sails[n % 8], b = ['#fff4d9', '#2a1d10', '#f2c276', '#1d3f4a'][(n >>> 5) % 4], late = (told?.hour ?? 500) / 1000, sky = late > 1.6 ? ['#2f3a5c', '#8a6a78'] : late > 0.9 ? ['#7a88a0', '#efb27c'] : ['#8fc0cc', '#e6e4cc'], sun = [46, 16 + 20 * Math.min(1, late / 1.6)], land = told?.mine?.on ? '' : `<path d="${Lands[told?.mine?.place] ?? Lands['the-cay']}" fill="#3b4a3f"/>`;
  const mark = [`<circle cx="40.5" cy="30" r="4.4" fill="${b}"/>`, `<path d="M34 22L47 37" stroke="${b}" stroke-width="3.4"/>`, `<path d="M34 31H48" stroke="${b}" stroke-width="3.4"/>`, `<path d="M39 23L45 34H36Z" fill="${b}"/>`][(n >>> 9) % 4];
  return `<svg viewBox="0 0 64 64" aria-hidden="true"><defs><linearGradient id="s${code}" x2="0" y2="1"><stop stop-color="${sky[0]}"/><stop offset="1" stop-color="${sky[1]}"/></linearGradient><clipPath id="c${code}"><circle cx="32" cy="32" r="31"/></clipPath></defs><g clip-path="url(#c${code})"><path d="M0 0H64V42H0Z" fill="url(#s${code})"/><circle cx="${sun[0]}" cy="${sun[1]}" r="5" fill="#fff0c7"/>${land}<path d="M0 41H64V64H0Z" fill="#2b5a68"/><path d="M34 7L53 41H34Z" fill="${a}"/>${mark}<path d="M33 5V46" stroke="#3a2417" stroke-width="2"/><path d="M22 45H50L47 50H25Z" fill="#6b4a2c"/><path d="M0 55Q8 52 16 55T32 55T48 55T64 55" fill="none" stroke="#8fc0cc" stroke-width="1.5"/></g></svg>`;
}
