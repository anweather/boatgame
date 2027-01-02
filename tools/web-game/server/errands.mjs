// The errands of the kept worlds on the server (the rules of them are in ../minds: errand.js, outings.js, lies.js): who asks for one, whether he can go, the plan of a mind when there is one and it can be done, the clock looked at four times a second, and what every page there is told: where he is under way, and to whoever sent him, and to nobody else, what there is to tell. What a player typed is read for the plan and then forgotten: an errand lies in the world in the tools' own words alone. What is believed of a file is errandkept.mjs's.
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { Town } from './errandkept.mjs';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), part = (f) => import(new URL(f, home).href);
const [{ Outings, seenOf }, { isGoal }, { piecesOf, tideOf }, { sound }] = await Promise.all(['outings.js', 'errand.js', 'lies.js', 'moment.js'].map(part));
export const Who = 'rar', Kas = 1, Day = 86400e3, Row = { is: 0, place: 4, raft: 6, x: 7, z: 9, sits: 11, with: 12 };

const spotIn = (v) => (Array.isArray(v) && v.length === 2 && v.every((n) => Number.isFinite(n) && Math.abs(n) < 1e5) ? v : null);

export class Errands {
  constructor(server, world) {
    Object.assign(this, { server, world, outings: world.errands ? new Outings(world.errands) : null, thinking: new Map(), whose: new Map() });
  }

  byOf({ crew, peer }) {
    return crew?.id ?? peer;
  }

  seatOf(party, by) {
    return [...party.seats.values()].find((s) => s.line && !s.silent && this.byOf(s) === by) ?? null;
  }

  isAt(seat) {
    return seat?.where?.how === 'land' && seat.where.place === Town;
  }

  so(party, by, now) {
    const { world } = party, kas = world.folk?.find(({ h }) => h[Row.is] === Kas)?.h;
    return {
      lit: party.litMany, isThere: () => this.isAt(this.seatOf(party, by)),
      isHere: (who) => who !== 'kas' || !kas || (!kas[Row.raft] && !kas[Row.place] && !kas[Row.with]),
      wants: (who) => this.world.wants(who, this.grantedOf(party, by, who), Math.floor(now / Day), 'home')?.id ?? null,
      cameIn: (from, to) => (world.came > from && world.came <= to ? world.came : null),
    };
  }

  grantedOf(party, by, who) {
    return (party.world.crew.find((c) => c.id === by)?.rows ?? []).filter((r) => r[1] === who && r[2] === 'granted').map((r) => r[3]);
  }

  async hears(line, word) {
    const { seat } = line, { party } = seat, by = this.byOf(seat), now = this.server.time(), { world } = party;
    if (!this.outings) return this.answers(line, word, null);
    if (word.do === 'back') return this.outings.back(world, by, now) && this.looks(party, true, true);
    if (word.do === 'told') return Number.isSafeInteger(word.k) && this.outings.isTold(world, by, word.k, word.gave === true, now) && this.looks(party, true, true);
    if (word.do !== 'go' || !Number.isSafeInteger(word.n)) return;
    return this.answers(line, word, await this.goes(line, word, by));
  }

  answers(line, { n }, a) {
    this.server.tell(line, JSON.stringify({ t: 'sent', n, a }));
  }

  async goes(line, { o }, by) {
    const { party } = line.seat, start = spotIn(o?.at), goal = isGoal(o?.goal, this.outings.ways) ? o.goal : null;
    if (party.world.errand || this.thinking.has(party.code)) return { no: 'out' };
    if (!start || !goal) return null;
    const e = this.outings.begins(party.world, { who: Who, by, goal, start, halves: o.halves === true, odd: o.odd === true }, this.server.time());
    this.looks(party, true, true);
    return { n: e.n };
  }

  looks(party, always = false, asked = false) {
    const { world } = party, now = this.server.time();
    if (!this.outings || (!world.errand && !world.tales && !always)) return this.turns(party, now);
    const { errand } = world, says = this.outings.looks(world, this.so(party, errand?.by, now), now);
    if (errand && !world.errand) this.comesHome(world, errand);
    if (!says.length && !always) return this.turns(party, now);
    this.tells(party);
    if (says.length || asked) this.server.stores(party);
  }

  turns(party, now) {
    if (party.seats.size && party.tide !== undefined && party.tide !== tideOf(now)) this.tells(party);
  }

  comesHome(world, { steps, start }) {
    const row = world.folk?.find(({ h }) => h[Row.is] === 0), [x, z] = steps.at(-1)?.to ?? start;
    if (!row) return;
    Object.assign(row, { home: 'home-village', place: 'home-village' });
    Object.assign(row.h, { [Row.place]: 0, 5: 0, [Row.raft]: 0, [Row.x]: Math.round(x * 100), 8: 100, [Row.z]: Math.round(z * 100), [Row.sits]: 1, [Row.with]: 0 });
  }

  tells(party) {
    for (const s of party.seats.values()) if (s.line) this.tellsOne(s);
  }

  tellsOne(seat) {
    const { party, line } = seat, { world } = party, now = this.server.time(), by = this.byOf(seat), held = (world.fetched ?? []).filter((f) => f.is === 'held');
    if (!this.outings || !line) return;
    party.tide = tideOf(now);
    this.server.tell(line, JSON.stringify({ t: 'errand', now, errand: seenOf(world, by), by: world.errand ? (this.seatOf(party, world.errand.by)?.peer ?? null) : null, tale: world.tales?.[by] ?? null, rests: world.rests ?? null, holds: held.length ? [held[0].thing, held.length] : null, lies: piecesOf(world, now, this.world.errands).map(({ thing, spot, at }) => [thing, spot, ...at]) }));
  }
}
