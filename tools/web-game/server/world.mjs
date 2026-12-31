// What a kept world is (worlds.mjs lays it on the disk, parties.mjs plays it): which sea, its name, its crew and what each of them has and remembers, where the rafts lie, the hour, what was hung and built, how far the first morning is, and the game's own people. Everything a page says of it is taken apart here into small numbers and words the game knows; of what players type only names are kept. Two numbers stand first: `v`, the format it was written in, and `least`, the oldest format that may still open it. A field this version does not know is carried along untouched, a field that is not sound is left out, and only a text that is no world at all is refused.
import { createHash } from 'node:crypto';

export const Version = 1, Least = 1, Sea = 1, Crew = 32, Rafts = 4, NameLong = 12, WorldLong = 24, Passes = 5 * 60e3;
export const Lefts = ['kept', 'lit', 'glass', 'hung', 'salt'];
const Word = 26, Mast = 7, Folk = 42, Figures = 8, Day = 86400e3;

export const isPlain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const whole = (v, hi, lo = -hi) => Number.isInteger(v) && v >= lo && v <= hi, wholes = (v, n, hi, lo = -hi) => Array.isArray(v) && v.length === n && v.every((x) => whole(x, hi, lo));
const numbers = (v, n, hi) => Array.isArray(v) && v.length === n && v.every((x) => Number.isFinite(x) && Math.abs(x) <= hi) ? v.map((x) => Math.round(x * 100) / 100) : null;
const place = (v) => typeof v === 'string' && /^[a-z][a-z-]{0,23}$/.test(v), when = (v) => Number.isSafeInteger(v) && v >= 0, id = (v) => typeof v === 'string' && /^[0-9a-f]{20}$/.test(v);
const pair = (v) => wholes(v, 2, Figures - 1, -1) && v[0] >= 0;

export const cleaned = (name, long = NameLong) => (typeof name === 'string' ? Array.from(name.slice(0, 200).toWellFormed().normalize('NFC').replace(/[\p{C}\p{Zl}\p{Zp}<>]/gu, '').replace(/\s+/g, ' ').trim()).slice(0, long).join('').trim() : '');
export const crewOf = (code, key) => createHash('sha256').update(`crew ${code} ${key}`).digest('hex').slice(0, 20);

export function raftOf(v) {
  if (!isPlain(v) || !whole(v.id, 1e6, 1) || !wholes(v.her, Word, 2 ** 31 - 1)) return null;
  const glass = Array.isArray(v.glass) ? v.glass.filter(pair).slice(0, 3) : [];
  return { id: v.id, her: v.her, ...(glass.length ? { glass } : {}), ...(v.red === 1 ? { red: 1 } : {}), ...(v.white === 1 ? { white: 1 } : {}) };
}

const morningOf = (v) => (wholes(v, 5, 65535, 0) ? v : null), hourOf = (v) => (wholes(v, 2, 1e9, 0) && v[0] <= 2000 ? v : null);
const folkOf = (v) => (Array.isArray(v) ? v.filter((f) => isPlain(f) && wholes(f.h, Folk, 2 ** 31 - 1) && place(f.home) && place(f.place) && place(f.to)).slice(0, 4).map(({ h, home, place: at, to }) => ({ h, home, place: at, to })) : null);

export function commonOf(v) {
  if (!isPlain(v)) return null;
  const out = {}, put = (name, is) => is !== null && is !== undefined && (out[name] = is);
  put('raft', raftOf(v.raft));
  put('hour', hourOf(v.hour));
  put('gone', whole(v.gone, 36000, 0) ? v.gone : null);
  put('morning', morningOf(v.morning));
  put('mast', wholes(v.mast, Mast, 4e5) ? v.mast : null);
  put('folk', folkOf(v.folk));
  return out;
}

export function ownOf(v) {
  if (!isPlain(v) || !place(v.place)) return null;
  const spot = numbers(v.spot, 4, 1e5), local = numbers(v.local, 2, 10);
  if (!spot) return null;
  const birds = isPlain(v.birds) ? Object.fromEntries(Object.entries(v.birds).filter(([k, n]) => place(k) && whole(n, 31, 1)).slice(0, 8)) : {};
  return {
    place: v.place, on: v.on === 1 ? 1 : 0, spot, raft: whole(v.raft, 1e6, 0) ? v.raft : 0, ...(whole(v.who, Figures - 1, 0) ? { who: v.who } : {}), ...(local ? { local } : {}), ...(whole(v.holds, 5, 0) ? { holds: v.holds } : {}),
    ...(Array.isArray(v.has) && v.has.length === 3 && place(v.has[0]) && whole(v.has[1], 9, 1) && whole(v.has[2], Figures - 1, -1) ? { has: [...v.has] } : {}), ...(pair(v.glass) ? { glass: v.glass } : {}), ...(v.knees === 1 ? { knees: 1 } : {}), ...(typeof v.with === 'string' && /^[a-z]{1,15}$/.test(v.with) ? { with: v.with } : {}), ...(Object.keys(birds).length ? { birds } : {}),
  };
}

const rowsOf = (v, most) => (Array.isArray(v) ? v.filter((r) => Array.isArray(r) && r.length === 5 && whole(r[0], Figures - 1, 0) && r.slice(1, 4).every((s) => typeof s === 'string' && /^[a-z][a-z ]{0,15}$|^$/.test(s)) && when(r[4])).slice(-most) : []);
const wornOf = (v) => (isPlain(v) ? Object.fromEntries(Object.entries(v).filter(([k, n]) => /^[a-z]{1,15}$/.test(k) && whole(n, 1e6)).slice(0, 40)) : {});

function mateOf(v) {
  if (!isPlain(v) || !id(v.id)) return null;
  return { ...v, id: v.id, name: cleaned(v.name), who: whole(v.who, Figures - 1, 0) ? v.who : 0, since: when(v.since) ? v.since : 0, seen: when(v.seen) ? v.seen : 0, played: when(v.played) ? v.played : 0, makes: v.makes === true, mine: ownOf(v.mine), rows: rowsOf(v.rows, 400), worn: wornOf(v.worn) };
}

export const fresh = (code, now) => ({ v: Version, least: Least, code, sea: Sea, name: '', made: now, played: now, shut: false, out: [], crew: [], left: {}, done: [], rafts: [], hour: null, gone: 0, morning: null, mast: null, folk: null });

export function worldOf(raw, code, format = { version: Version, least: Least }) {
  if (!isPlain(raw) || raw.code !== code || !whole(raw.v, 1e6, 1) || !whole(raw.least, raw.v, 1)) return null;
  const { raft, ...common } = commonOf({ ...raw, raft: null }), left = Object.fromEntries(Lefts.flatMap((k) => {
    const own = isPlain(raw.left) ? raw.left[k] : null;
    return isPlain(own) && Array.isArray(own.all) && whole(own.many, 1e9, 0) ? [[k, { all: own.all.filter(pair).slice(-10), many: own.many }]] : [];
  }));
  return {
    ...raw, ...fresh(code, 0), ...common, v: Math.max(raw.v, format.version), least: Math.max(raw.least, format.least), sea: whole(raw.sea, 1e6, 1) ? raw.sea : Sea, name: cleaned(raw.name, WorldLong), made: when(raw.made) ? raw.made : 0, played: when(raw.played) ? raw.played : 0, shut: raw.shut === true,
    out: Array.isArray(raw.out) ? raw.out.filter(id).slice(-32) : [], crew: Array.isArray(raw.crew) ? raw.crew.map(mateOf).filter(Boolean).slice(0, Crew) : [], left, done: rowsOf(raw.done, 48),
    rafts: Array.isArray(raw.rafts) ? raw.rafts.map((r) => (raftOf(r) ? { ...raftOf(r), at: when(r.at) ? r.at : 0 } : null)).filter(Boolean).slice(-Rafts) : [],
  };
}

export function mate(world, own, now, there = () => false) {
  const known = world.crew.find((c) => c.id === own);
  if (known) return known;
  if (world.crew.length >= Crew) {
    const passing = world.crew.filter((c) => !there(c.id) && !c.makes && c.played < Passes).sort((a, b) => a.seen - b.seen)[0];
    if (!passing) return null;
    world.crew.splice(world.crew.indexOf(passing), 1);
  }
  const one = { id: own, name: '', who: 0, since: now, seen: now, played: 0, makes: false, mine: null, rows: [], worn: {} };
  world.crew.push(one);
  return one;
}

export function hears(world, common, now) {
  const { raft, ...rest } = common;
  Object.assign(world, rest, { played: now });
  if (raft) world.rafts = [...world.rafts.filter((r) => r.id !== raft.id), { ...raft, at: now }].slice(-Rafts);
}

export function lightened(world, most) {
  let text = JSON.stringify(world);
  for (const one of [...world.crew].sort((a, b) => a.seen - b.seen)) {
    if (Buffer.byteLength(text) <= most) break;
    Object.assign(one, { rows: one.rows.filter((r) => r[2] === 'granted') });
    text = JSON.stringify(world);
  }
  return Buffer.byteLength(text) <= most ? text : null;
}

export const daysLeft = (played, now, days) => Math.max(0, Math.ceil((played + days * Day - now) / Day));

export function told(world, own, { now, days, there = new Map() }) {
  const me = world.crew.find((c) => c.id === own);
  if (!me) return null;
  const others = world.crew.filter((c) => c !== me && (c.name || there.has(c.id))).sort((a, b) => there.has(b.id) - there.has(a.id) || b.seen - a.seen).slice(0, 8);
  return { sea: world.sea, name: world.name, played: world.played, seen: me.seen, days: daysLeft(world.played, now, days), hour: world.hour?.[0] ?? null, gone: world.gone, whole: !world.morning || world.morning[1] === 1, mine: me.mine && { place: me.mine.place, on: me.mine.on, ...(me.mine.with ? { with: me.mine.with } : {}) }, crew: others.map((c) => ({ name: c.name, who: c.who, ...(there.has(c.id) ? { here: there.get(c.id) } : {}) })), more: Math.max(0, world.crew.length - 1 - others.length) };
}
