// What a browser asks about kept worlds when nobody plays yet, each a `POST /party` with a word `t`: how the worlds it has the keys of stand and who is there now (`worlds`), that it wants one no more (`off`), what its crew calls it (`names`), a word of eight signs by which another device of the same person gets the key of one, good once and for ten minutes (`lends`, `brings`). With `common` in it, `worlds` also says which common world one would land in now and who is there (commons.mjs); that is told to anybody. A world is answered only to whoever shows a key that is of its crew; a wrong key, a wrong code and a world that is gone are the same answer.
import { randomInt } from 'node:crypto';
import { isCode, isKey, Signs } from './parties.mjs';
import { cleaned, crewOf, told, WorldLong } from './world.mjs';

const WordLong = 8, isWord = (v) => typeof v === 'string' && v.length === WordLong && [...v].every((c) => Signs.includes(c));
const isAt = (v) => Array.isArray(v) && v.length === 2 && isCode(v[0]) && isKey(v[1]);

const Spots = { beach: 'the-cay', sea: 'the-cay', village: 'home-village', hill: 'home-hill', near: 'near-village', caps: 'cap-landing', mountain: 'cone-landing', salt: 'salt-quarter' };

function saidIn(seat) {
  try {
    const { name, at } = JSON.parse(seat.rooms.get('lobby') ?? '{}');
    return { name: cleaned(name), ...(Object.hasOwn(Spots, at) ? { here: { place: Spots[at], on: at === 'sea' ? 1 : 0 } } : {}) };
  } catch {
    return {};
  }
}

const placeOf = ({ mine }) => (mine ? { place: mine.place, on: mine.on } : {});

async function toldOf(server, [code, key]) {
  const { parties, worlds, limits } = server, own = crewOf(code, key), how = { now: server.time(), days: worlds?.room.days ?? 0 }, party = parties.all.get(code);
  if (party) return told(party.world, own, { ...how, there: new Map([...party.seats.values()].filter((s) => s.crew && s.line && !s.silent).map((s) => [s.crew.id, placeOf(s.crew)])) });
  const world = await worlds?.peeks(code);
  return world ? told(world, own, how) : null;
}

const thereIn = (party) => [...(party?.seats.values() ?? [])].filter((s) => s.crew && s.line && !s.silent);

function commonIn(server, all, told, not) {
  if (!server.welcomesAll) return null;
  const { commons, limits } = server, been = new Map(all.flatMap(([code], i) => (told[i] && commons.has(code) ? [[code, told[i].seen]] : []))), code = server.commonFor(been, not);
  if (!code) return null;
  const n = commons.numberOf(code), there = thereIn(server.parties.all.get(code));
  return { code, n, mine: been.has(code), many: server.manyIn(code), most: limits.ofAll, there: there.map((s) => ({ s: saidIn(s), c: s.crew })).map(({ s, c }) => ({ name: s.name || c.name, who: c.who, here: s.here ?? placeOf(c) })), ...(n > 1 && server.manyIn(commons.all[0]) >= limits.ofAll ? { full: n - 1 } : {}), codes: commons.all.slice(0, 40) };
}

async function partyOf(server, [code, key]) {
  const { parties, worlds } = server, isTheirs = (world) => !!world?.crew.some((c) => c.id === crewOf(code, key));
  if (!parties.all.has(code) && !(worlds?.has(code) && isTheirs(await worlds.peeks(code)) && (await server.wakes(code, server.clock())))) return null;
  const party = parties.all.get(code);
  return isTheirs(party?.world) ? party : null;
}

async function takesOff(server, [code, key]) {
  const { parties, worlds } = server, own = crewOf(code, key), party = await partyOf(server, [code, key]);
  if (!party) return;
  parties.takesOff(party, own);
  if (party.world.crew.length || party.common) return server.stores(party, null, true);
  if (party.stored) await worlds.removes(code);
  party.stored = false;
  if (!party.seats.size) parties.all.delete(code);
}

async function lends(server, at) {
  if (server.lent.size >= server.limits.lends || !(await toldOf(server, at))) return null;
  let word = '';
  do word = Array.from({ length: WordLong }, () => Signs[randomInt(Signs.length)]).join('');
  while (server.lent.has(word));
  server.lent.set(word, { at, till: server.clock() + server.limits.lent });
  return { word, minutes: Math.round(server.limits.lent / 60000) };
}

export async function asksOf(server, { t, all, at, word, name: called, common = false, not = '' }, name) {
  const now = server.clock(), { limits } = server;
  if (!server.mayTake('looks', name, now)) return { code: 429 };
  if (t === 'worlds' && Array.isArray(all) && all.length <= limits.listed && all.every(isAt)) {
    const out = [];
    for (const one of all) out.push(await toldOf(server, one));
    return { code: 200, body: { all: out, ...(common === true ? { common: commonIn(server, all, out, isCode(not) ? not : '') } : {}) } };
  }
  if (t === 'off' && isAt(at)) return await takesOff(server, at), { code: 204 };
  if (t === 'names' && isAt(at) && typeof called === 'string') {
    const party = await partyOf(server, at);
    if (!party || party.common) return { code: 404 };
    party.world.name = cleaned(called, WorldLong);
    server.stores(party, null, true);
    return { code: 204 };
  }
  if (t === 'lends' && isAt(at)) {
    if (!server.mayTake('lends', name, now)) return { code: 429 };
    const lent = await lends(server, at);
    return lent ? { code: 200, body: lent } : { code: 404 };
  }
  if (t === 'brings' && isWord(word)) {
    const { misses } = server.addresses.of(name, now);
    if (misses.filled(now) < 1 || server.wrong.filled(now) < 1) return { code: 429 };
    const lent = server.lent.get(word);
    server.lent.delete(word);
    if (lent && lent.till > now) return { code: 200, body: { party: lent.at[0], key: lent.at[1] } };
    misses.takes(1, now);
    server.wrong.takes(1, now);
    return { code: 404 };
  }
  return { code: 400 };
}
