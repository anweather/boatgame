// A party: its code in the address, who is in it by the room's lobby (a name, a figure, where they are), what is said of them on the first screen, beside whom somebody who comes should wake, and what is said when a friend's page is older or newer than one's own (Edition: one more with each version whose pages say something new to one another). Names are cleaned on the way in and on the way out, shown to the party alone and kept on this phone alone.
import { Places, Says } from './says.js';

const First = [0, 1, 2, 3, 8, 9, 10, 11, 12, 13, 14, 15, 4, 5, 6, 7];
export const Words = ['Tern', 'Heron', 'Cowrie', 'Limpet', 'Kelp', 'Flax', 'Taro', 'Reef', 'Palm', 'Sheet', 'Driftwood', 'Swell', 'Raft', 'Lamp', 'Gull', 'Rope'], NameLong = 12, Figures = 16;
export { Places };
export const KeyOf = { beach: 'the-cay', sea: 'the-cay', village: 'home-village', hill: 'home-hill', near: 'near-village', caps: 'cap-landing', mountain: 'cone-landing', salt: 'salt-quarter' }, Code = /^[A-Z0-9]{6}$/;

export const Edition = 6;

export const cleaned = (name) => Array.from(String(name ?? '').normalize('NFC').replace(/[\p{C}\p{Zl}\p{Zp}<>]/gu, '').replace(/\s+/g, ' ').trim()).slice(0, NameLong).join('').trim();
export const codeIn = (path) => /\/p\/([A-Za-z0-9]{6})\/?$/.exec(path)?.[1].toUpperCase() ?? null;
export const linkTo = (origin, base, code) => `${origin}${base}p/${code}`;

export function wordFor(taken, luck = Math.random()) {
  const free = Words.filter((w) => !taken.includes(w)), from = free.length ? free : Words;
  return from[Math.floor(luck * from.length)];
}

const number = (v) => typeof v === 'number' && Number.isFinite(v) && Math.abs(v) < 1e5;

export function membersOf(peers, isFoul = () => false) {
  return peers.filter((p) => !p.sameTab && typeof p.presence?.at === 'string' && Object.hasOwn(Places, p.presence.at)).map(({ peer, presence: s }) => ({ peer, edition: Number.isInteger(s.v) && s.v > 0 && s.v < 1e6 ? s.v : 0, name: isFoul(cleaned(s.name)) ? Says.someone : cleaned(s.name) || Says.someone, who: Number.isInteger(s.who) && s.who >= 0 && s.who < Figures ? s.who : 0, at: s.at, spot: Array.isArray(s.spot) && s.spot.length === 4 && s.spot.every(number) ? s.spot : null }));
}

export function ofAnotherPage(members, { own = Edition, common = false, sails = () => true } = {}) {
  const newer = members.filter((m) => m.edition > own), older = members.filter((m) => m.edition < own && (!common || sails(m.peer)));
  if (newer.length) return { renews: true, line: Says.newerPage(newer.map((m) => m.name)) };
  return older.length ? { renews: false, line: Says.olderPage(older.map((m) => m.name)) } : null;
}

export function lineOf(members) {
  if (!members.length) return '';
  const best = besideWhom(members), there = members.filter((m) => m.at === best.at), names = there.slice(0, 3).map((m) => m.name), more = there.length - names.length;
  return Says.is(more > 0 ? [...names, Says.andMore(more)] : names, Places[best.at]);
}

export function besideWhom(members) {
  const many = (at) => members.filter((m) => m.at === at).length;
  return [...members].sort((a, b) => (b.at === 'sea') - (a.at === 'sea') || many(b.at) - many(a.at) || String(a.peer).localeCompare(String(b.peer)))[0] ?? null;
}

export function freeWho(members, own) {
  const taken = new Set(members.map((m) => m.who));
  return [own, ...First].find((k) => !taken.has(k)) ?? own;
}

export const whereOf = (key, on) => (on ? 'sea' : (Object.keys(KeyOf).find((k) => KeyOf[k] === key) ?? 'beach'));

export async function madeCode(base) {
  const r = await fetch(`${base}party`, { method: 'POST' });
  if (!r.ok) throw new Error(`no party: ${r.status}`);
  const { party, keeper } = await r.json();
  if (!Code.test(party)) throw new Error('no party: no code');
  try {
    if (keeper) sessionStorage.setItem(`keeps ${party}`, JSON.stringify({ keeper }));
  } catch {}
  return party;
}
