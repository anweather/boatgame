// The parties of the web game with no socket in it: who sits in which party, in which of its rooms, and what each last said of themselves. It is told what happens and the time, and says through `tell(line, message)` (or `tell(line, null, seat, room)`: that seat's newest there, `wordOf`, when it suits) and `ends(line, why)` what the others must hear. A `line` is whatever carries words to one page; a seat outlives its line for a minute. Whoever made the party (`makes`) may put somebody out and shut the door: then only who has been there may come, and never who was put out. What two of them left in the village (`keeps`: the colours of who carried a mast to its crutches) and at the landing of the caps (the same with a 1 behind it: who hung a lantern, who hauled) and at the Smoking Mountain (with a 2: who blew a float of glass, who worked the bellows) stays as long as the party does; so does what each did with the people of the game (`did`: rows of small words both sides know, the newest, stamped here, and only in one's own figure: one that somebody else there goes by is refused). A party nobody ever came into makes room for a new one when there are too many. Each party plays a world (world.mjs): who comes with a secret of their own is one of its crew, whatever window they come in, and what the pages say of the raft, the hour and themselves is put into it; a party whose world is kept on the disk (worlds.mjs) leaves the memory a minute after the last one. In a common world (`commons.mjs`: everybody lands there) nobody has made it and it is never shut: several of those who have been there a while must want somebody out (`wants`), and then it is for a day. Nothing is written down here.
import { createHash, randomInt } from 'node:crypto';
import { gapsFor } from './nears.mjs';
import { Town } from './errandkept.mjs';
import { Ties } from './ties.mjs';
import { crewOf, Figures, fresh, hears as worldHears, Lefts, mate } from './world.mjs';

export const Signs = '34679CDFHJKMNPQRTVWXY', CodeLong = 6;
export const isCode = (v) => typeof v === 'string' && v.length === CodeLong && [...v].every((c) => Signs.includes(c));
export const isKey = (v) => typeof v === 'string' && /^[0-9a-f]{32}$/.test(v);
export const isPeer = (v) => typeof v === 'string' && /^[0-9a-f]{20}$/.test(v);
export const isRoom = (v) => typeof v === 'string' && /^[a-z0-9][a-z0-9_.-]{0,47}$/.test(v);
export const isLeft = (v) => Array.isArray(v) && (v.length === 2 || (v.length === 3 && [1, 2, 3, 4].includes(v[2]))) && v.every((n) => Number.isInteger(n) && n >= -1 && n < Figures) && v[0] >= 0;
export const isDid = (v) => Array.isArray(v) && v.length === 4 && Number.isInteger(v[0]) && v[0] >= 0 && v[0] < Figures && v.slice(1).every((s) => typeof s === 'string' && /^[a-z][a-z ]{0,15}$|^$/.test(s));
export const isSaw = (v) => Array.isArray(v) && v.length === 3 && v.slice(0, 2).every((s) => typeof s === 'string' && /^[a-z][a-z ]{0,15}$|^$/.test(s)) && Number.isInteger(v[2]) && v[2] >= 0 && v[2] < 100;
export const keptOf = ({ kept, keptMany, lit, litMany, glass, glassMany, hung, hungMany, salt, saltMany }) => ({ all: kept, many: keptMany, ...(litMany ? { lit, lits: litMany } : {}), ...(glassMany ? { glass, glasses: glassMany } : {}), ...(hungMany ? { hung, hungs: hungMany } : {}), ...(saltMany ? { salt, salts: saltMany } : {}) });
export const newCode = () => Array.from({ length: CodeLong }, () => Signs[randomInt(Signs.length)]).join('');
export const peerOf = (code, key) => createHash('sha256').update(`${code} ${key}`).digest('hex').slice(0, 20);

export class Parties {
  constructor({ limits, now, tell, ends, met = () => {}, believes = () => true, remembers = null, time = Date.now, isTaken = () => false, common = () => 0 }) {
    Object.assign(this, { limits, began: now, tell, ends, met, believes, remembers, time, isTaken, common, ties: new Ties(limits.together), all: new Map() });
  }

  makes(now, named = () => {}) {
    if (this.all.size >= this.limits.parties && !this.makesRoom(now)) return null;
    let code = newCode();
    while (this.all.has(code) || this.isTaken(code)) code = newCode();
    named(code);
    return this.opens(code, now);
  }

  makesRoom(now) {
    const { unused } = this.limits;
    for (const p of this.all.values()) if (!p.most && now - p.emptySince >= unused) return this.all.delete(p.code);
    return false;
  }

  opens(code, now, kept = null) {
    const number = this.common(code), world = kept ?? fresh(code, this.time(), number), left = Object.fromEntries(Lefts.flatMap((k) => [[k, world.left[k]?.all ?? []], [`${k}Many`, world.left[k]?.many ?? 0]]));
    if (number) Object.assign(world, { common: number, shut: false, outTill: world.outTill ?? {}, mastAt: world.mastAt ?? 0, folkAt: world.folkAt ?? [] });
    const party = { code, common: !!world.common, wanted: new Map(), rafts: new Map(), seats: new Map(), rooms: new Map(), emptySince: now, most: 0, shut: world.shut, known: new Set(), out: new Set(), outCrew: new Set(world.out), ...left, done: world.done, world, stored: !!kept, didAt: -1e9, keptAt: -1e9 };
    this.all.set(code, party);
    return party;
  }

  mayStillStand(code, now) {
    return this.all.has(code) || (now - this.began < this.limits.empty && this.all.size < this.limits.parties);
  }

  seatsOf(party) {
    return party.common ? this.limits.ofAll : this.limits.seats;
  }

  forgives(party, own) {
    if (!party.common || !party.outCrew.has(own) || (party.world.outTill[own] ?? 0) > this.time()) return;
    party.outCrew.delete(own);
    delete party.world.outTill[own];
  }

  sits(code, key, line, keeps, now, door = null, secret = null) {
    const party = this.all.get(code) ?? (this.mayStillStand(code, now) ? this.opens(code, now) : null);
    if (!party) return { why: 'gone' };
    const peer = peerOf(code, key), own = secret && crewOf(code, secret), isCrew = !!own && party.world.crew.some((c) => c.id === own);
    let seat = party.seats.get(peer);
    this.forgives(party, own);
    if (door && !party.common) this.recalls(party, door);
    else if (party.out.has(peer) || party.outCrew.has(own)) return { why: 'out' };
    else if (!seat && party.shut && !party.known.has(peer) && !isCrew) return { why: 'shut' };
    if (!seat && own) this.leavesTheirSeat(party, own);
    if (!seat && party.seats.size >= this.seatsOf(party)) return { why: 'full' };
    if (!seat) party.seats.set(peer, (seat = { peer, party, line: null, rooms: new Map(), heard: now, silent: false, makes: false, came: now }));
    this.knows(party, peer);
    if (door && !party.common) seat.makes = true;
    if (own) this.joinsCrew(seat, own);
    if (party.common && party.wanted.size) this.saysWanted(party);
    const before = seat.line;
    Object.assign(seat, { line, heard: now });
    if (before && before !== line) this.ends(before, 'taken');
    party.emptySince = null;
    for (const room of [...seat.rooms.keys()]) if (!keeps.includes(room)) this.leaves(seat, room);
    if (seat.silent) this.speaksAgain(seat);
    return { seat };
  }

  leavesTheirSeat(party, own) {
    for (const s of [...party.seats.values()]) if (s.crew?.id === own && !s.line) this.goes(s, null, s.heard);
  }

  joinsCrew(seat, own) {
    const { party } = seat, there = (id) => [...party.seats.values()].some((s) => s.crew?.id === id && s !== seat);
    if (seat.crew || there(own)) return;
    seat.crew = mate(party.world, own, this.time(), there);
    if (!seat.crew) return;
    if (!party.common) {
      seat.crew.makes ||= seat.makes;
      seat.makes ||= seat.crew.makes;
    }
    this.remembers?.came(seat.crew, this.time());
    this.freesFrom(seat, () => true);
    Object.assign(seat.crew, { seen: this.time() });
    seat.sinceAt = this.time();
  }

  says_(seat, name, own, common) {
    const { party, crew } = seat, now = this.time();
    if (crew) {
      const gone = now - (seat.sinceAt ?? now);
      Object.assign(crew, { seen: now, played: crew.played + (gone > 0 && gone < 60e3 ? gone : 0) });
      seat.sinceAt = now;
      if (name) crew.name = name;
      if (own) Object.assign(crew, { mine: own, who: own.who ?? crew.who });
    }
    worldHears(party.world, common ?? {}, now);
  }

  snaps(party) {
    const { world } = party;
    if (!world.crew.length) return null;
    return Object.assign(world, { shut: party.shut, out: [...party.outCrew].slice(-this.limits.sentOut), done: party.done, left: Object.fromEntries(Lefts.map((k) => [k, { all: party[k], many: party[`${k}Many`] }]).filter(([, { many }]) => many)) });
  }

  takesOff(party, own) {
    for (const s of party.seats.values()) if (s.crew?.id === own) s.crew = null;
    party.world.crew = party.world.crew.filter((c) => c.id !== own);
  }

  knows(party, peer) {
    party.known.delete(peer);
    party.known.add(peer);
    if (party.known.size > this.limits.known) party.known.delete(party.known.values().next().value);
    if (party.seats.size > party.most) this.met((party.most = party.seats.size));
  }

  recalls(party, { shut, out, been }) {
    for (const peer of been) if (!party.out.has(peer) && party.known.size < this.limits.known) party.known.add(peer);
    for (const peer of out) this.bars(party, peer);
    if (shut && !party.shut) this.shuts(party, true);
  }

  bars(party, peer) {
    const seat = party.seats.get(peer);
    if (seat?.makes || (!party.out.has(peer) && party.out.size >= this.limits.sentOut)) return false;
    party.out.add(peer);
    party.known.delete(peer);
    if (seat?.crew) {
      party.outCrew.add(seat.crew.id);
      this.takesOff(party, seat.crew.id);
    }
    if (!seat) return true;
    const { line } = seat;
    this.goes(seat, line, seat.heard);
    if (line) this.ends(line, 'out');
    return true;
  }

  mayWant(seat, now) {
    return !!seat.line && !seat.silent && now - seat.came >= this.limits.wants.been;
  }

  wantsOf(party, peer, now) {
    const by = [...(party.wanted.get(peer) ?? [])].filter((s) => party.seats.get(s.peer) === s), others = [...party.seats.values()].filter((s) => s.peer !== peer && this.mayWant(s, now)).length;
    return { by, of: Math.max(this.limits.wants.least, Math.ceil(others / 2)) };
  }

  wants(seat, peer, now) {
    const { party } = seat, them = party.seats.get(peer);
    if (!party.common || !them || them === seat || !this.mayWant(seat, now)) return false;
    party.wanted.set(peer, new Set(this.wantsOf(party, peer, now).by).add(seat));
    const { by, of } = this.wantsOf(party, peer, now);
    if (by.length < of) return this.saysWanted(party), true;
    const own = them.crew?.id;
    party.wanted.delete(peer);
    if (own) party.world.outTill[own] = this.time() + this.limits.wants.out;
    if (own && party.outCrew.size >= this.limits.sentOut) party.outCrew.delete(party.outCrew.values().next().value);
    if (own) party.outCrew.add(own), this.takesOff(party, own);
    else party.out.add(peer);
    const { line } = them;
    this.goes(them, line, them.heard);
    if (line) this.ends(line, 'out');
    this.saysWanted(party);
    return true;
  }

  saysWanted(party, now = this.newest(party)) {
    for (const peer of party.wanted.keys()) if (!party.seats.has(peer)) party.wanted.delete(peer);
    for (const s of party.seats.values()) if (s.line) this.tell(s.line, JSON.stringify({ t: 'wanted', all: [...party.wanted.keys()].filter((p) => p !== s.peer).map((p) => ((w) => [p, w.by.length, w.of, w.by.includes(s) ? 1 : 0])(this.wantsOf(party, p, now))) }));
  }

  newest(party) {
    return Math.max(...[...party.seats.values()].map((s) => s.heard), 0);
  }

  putsOut(seat, peer) {
    const { party } = seat;
    if (!seat.makes || !party.seats.has(peer) || !this.bars(party, peer)) return false;
    this.shuts(party, true);
    return true;
  }

  shuts(party, shut) {
    if (party.common) return;
    party.shut = shut;
    for (const s of party.seats.values()) if (s.line) this.tell(s.line, JSON.stringify({ t: 'door', shut }));
  }

  keeps(seat, who, now) {
    const { party } = seat;
    if (now - party.keptAt < this.limits.keepsEach) return false;
    party.keptAt = now;
    const [all, many] = { 1: ['lit', 'litMany'], 2: ['glass', 'glassMany'], 3: ['hung', 'hungMany'], 4: ['salt', 'saltMany'] }[who[2]] ?? ['kept', 'keptMany'];
    party[many]++;
    party[all] = [...party[all], who.slice(0, 2)].slice(-this.limits.kept);
    for (const s of party.seats.values()) if (s.line) this.tell(s.line, JSON.stringify({ t: 'kept', ...keptOf(party) }));
    return true;
  }

  isWho(seat, who) {
    for (const s of seat.party.seats.values()) if (s !== seat && s.who === who) return false;
    seat.who = who;
    return true;
  }

  did(seat, row, at) {
    const { party, crew } = seat;
    if (!this.believes(row) || !this.isWho(seat, row[0])) return false;
    if (crew && this.remembers) this.touches(party, this.remembers.did(crew, [...row, at], this.matesOf(seat)));
    if (at - party.didAt < this.limits.didEach) return false;
    party.didAt = at;
    party.done = [...party.done, [...row, at]].slice(-this.limits.done);
    for (const s of party.seats.values()) if (s.line) this.tell(s.line, JSON.stringify({ t: 'did', all: party.done }));
    return true;
  }

  saw(seat, v, at) {
    if (!seat.crew || !this.remembers) return false;
    this.remembers.tellsNews(seat.party.world, seat.crew, v, at, 1 + this.matesOf(seat).length);
    return this.remembers.saw(seat.crew, v, at, [...seat.party.seats.values()].filter((s) => s !== seat && s.line).length);
  }

  stands(seat) {
    const { where, land } = seat;
    seat.sailed ||= where?.how === 'raft';
    if (where?.how !== 'land' || !where.place || where.place === land) return;
    if (land && seat.crew) this.remembers?.landed(seat.party.world, seat.crew, land, where.place);
    seat.land = where.place;
    if (seat.sailed && where.place === Town) seat.party.world.came = this.time();
    seat.sailed = false;
  }

  matesOf(seat) {
    return this.ties.matesOf(seat, this.time()).map((s) => s.crew);
  }

  isWith(seat, id) {
    return this.ties.isTied(seat, id, this.time());
  }

  touches(party, crews) {
    for (const s of crews.length ? party.seats.values() : []) if (s.line && crews.includes(s.crew)) this.tell(s.line, JSON.stringify({ t: 'regard', all: s.crew.regard }));
  }

  freesFrom(seat, by) {
    const { crew } = seat, all = Object.entries(crew?.regard ?? {}).filter(([, e]) => e.company?.[0] < 0 && by(e.company[3]));
    for (const [who, { company, ...rest }] of all) crew.regard = { ...crew.regard, [who]: rest };
    return all.length > 0;
  }

  sailTogether() {
    for (const party of this.all.values()) for (const seat of this.ties.looks(party, this.time())) if (this.freesFrom(seat, (id) => !this.isWith(seat, id))) this.touches(party, [seat.crew]);
  }

  others(seat, room, does) {
    for (const o of seat.party.rooms.get(room) ?? []) if (o !== seat && o.line) does(o);
  }

  enters(seat, room, presence) {
    if (!seat.rooms.has(room) && seat.rooms.size >= this.limits.rooms) return false;
    const { rooms } = seat.party, there = rooms.get(room) ?? rooms.set(room, new Set()).get(room);
    there.add(seat);
    seat.rooms.set(room, presence);
    const all = [...there].filter((o) => o !== seat && !o.silent).map((o) => `${JSON.stringify(o.peer)}:${o.rooms.get(room)}`);
    this.tell(seat.line, `{"t":"all","r":"${room}","all":{${all.join(',')}}}`);
    this.says(seat, room, presence);
    return true;
  }

  says(seat, room, presence) {
    if (!seat.rooms.has(room)) return false;
    seat.rooms.set(room, presence);
    if (seat.silent) return true;
    this.others(seat, room, (o) => this.tell(o.line, null, seat, room));
    return true;
  }

  gapOf(to, seat, room, now) {
    if (room === 'lobby' || this.limits.everybody) return 0;
    if (!to.gaps || now - to.gapsAt >= this.limits.anew) {
      const { rafts } = to.party;
      for (const s of to.party.seats.values()) if (s.where?.her && s.where.raft) rafts.set(s.where.raft, s.where.her);
      if (rafts.size > this.limits.known) rafts.clear();
      Object.assign(to, { gaps: gapsFor(to, [...(to.party.rooms.get(room) ?? [])].filter((o) => o !== to), rafts), gapsAt: now });
    }
    return to.gaps.get(seat.peer) ?? 0;
  }

  wordOf(seat, room) {
    return `{"t":"is","r":"${room}","p":"${seat.peer}","s":${seat.rooms.get(room)}}`;
  }

  leaves(seat, room) {
    if (!seat.rooms.has(room)) return;
    this.isGoneFrom(seat, room);
    seat.rooms.delete(room);
    const there = seat.party.rooms.get(room);
    there.delete(seat);
    if (!there.size) seat.party.rooms.delete(room);
  }

  isGoneFrom(seat, room) {
    if (!seat.silent) this.others(seat, room, (o) => this.tell(o.line, `{"t":"left","r":"${room}","p":"${seat.peer}"}`));
  }

  hears(seat, now) {
    seat.heard = now;
    if (seat.silent) this.speaksAgain(seat);
  }

  fallsSilent(seat) {
    for (const room of seat.rooms.keys()) this.isGoneFrom(seat, room);
    seat.silent = true;
  }

  speaksAgain(seat) {
    seat.silent = false;
    for (const [room, presence] of seat.rooms) this.says(seat, room, presence);
  }

  dropped(seat, line) {
    if (seat.line === line) seat.line = null;
  }

  goes(seat, line, now) {
    if (seat.line !== line) return;
    for (const room of [...seat.rooms.keys()]) this.leaves(seat, room);
    seat.party.seats.delete(seat.peer);
    if (seat.party.wanted.size) this.saysWanted(seat.party);
    if (!seat.party.seats.size) seat.party.emptySince = now;
  }

  looks(now) {
    const { silent, held, empty, stays } = this.limits;
    this.sailTogether();
    for (const party of this.all.values()) {
      for (const seat of party.seats.values()) {
        const quiet = now - seat.heard;
        if (quiet >= silent && !seat.silent) this.fallsSilent(seat);
        if (quiet >= held && !seat.line) this.goes(seat, null, seat.heard);
      }
      if (party.emptySince !== null && now - party.emptySince >= (party.stored ? stays : empty)) this.all.delete(party.code);
    }
  }

  counts() {
    let seats = 0, there = 0;
    for (const p of this.all.values()) for (const s of p.seats.values()) (seats++, (there += s.line ? 1 : 0));
    return { parties: this.all.size, seats, there };
  }
}
