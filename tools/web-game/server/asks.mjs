// What a browser asks about kept worlds when nobody plays yet, each a `POST /party` with a word `t`: how the worlds it has the keys of stand and who is there now (`worlds`), that it wants one no more (`off`), what its crew calls it (`names`), a word of eight signs by which another device of the same person gets the key of one, good once and for ten minutes (`lends`, `brings`). A world is answered only to whoever shows a key that is of its crew; a wrong key, a wrong code and a world that is gone are the same answer.
import { randomInt } from 'node:crypto';
import { isCode, isKey, Signs } from './parties.mjs';
import { cleaned, crewOf, told, WorldLong } from './world.mjs';

const WordLong = 8, isWord = (v) => typeof v === 'string' && v.length === WordLong && [...v].every((c) => Signs.includes(c));
const isAt = (v) => Array.isArray(v) && v.length === 2 && isCode(v[0]) && isKey(v[1]);

const placeOf = ({ mine }) => (mine ? { place: mine.place, on: mine.on } : {});

async function toldOf(server, [code, key]) {
  const { parties, worlds, limits } = server, own = crewOf(code, key), how = { now: server.time(), days: worlds?.room.days ?? 0 }, party = parties.all.get(code);
  if (party) return told(party.world, own, { ...how, there: new Map([...party.seats.values()].filter((s) => s.crew && s.line && !s.silent).map((s) => [s.crew.id, placeOf(s.crew)])) });
  const world = await worlds?.peeks(code);
  return world ? told(world, own, how) : null;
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
  if (party.world.crew.length) return server.stores(party, null, true);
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

export async function asksOf(server, { t, all, at, word, name: called }, name) {
  const now = server.clock(), { limits } = server;
  if (!server.mayTake('looks', name, now)) return { code: 429 };
  if (t === 'worlds' && Array.isArray(all) && all.length <= limits.listed && all.every(isAt)) {
    const out = [];
    for (const one of all) out.push(await toldOf(server, one));
    return { code: 200, body: { all: out } };
  }
  if (t === 'off' && isAt(at)) return await takesOff(server, at), { code: 204 };
  if (t === 'names' && isAt(at) && typeof called === 'string') {
    const party = await partyOf(server, at);
    if (!party) return { code: 404 };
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
