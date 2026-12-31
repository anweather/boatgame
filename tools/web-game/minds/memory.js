// What somebody remembers: rows of who did what with them, with what, and when, never a typed word; a dozen at most, and what is older worn down to one line. What they think of a player follows from the rows (regard), and nobody is ever shown a number. No browser, no server.
import { Most } from './world.js';

export const Whats = ['met', 'carried', 'hung', 'sailed', 'gave', 'sat', 'blew', 'sawed', 'pulled', 'left', 'rude', 'heard', 'saw', 'told', 'granted'], Hour = 3600e3, Day = 24 * Hour;
const Worth = { met: 0, carried: 1, hung: 1, sailed: 1, gave: 1, sat: 1, blew: 1, sawed: 1, pulled: 3, left: -2, rude: -3, heard: 0, saw: 0, told: 1, granted: 3 }, Stays = ['granted', 'heard', 'saw', 'told'];
const Told = {
  met: () => 'spoke with you for the first time', carried: () => 'carried the long mast down to the dock with you', hung: () => 'hung a lantern in the caps with you', sailed: (w, world) => `sailed with you to ${world.called(w)}`,
  gave: (w, world) => `gave you ${world.called(w)}`, sat: () => 'sat with you a while', blew: () => 'blew a float of glass on the mountain with you', sawed: () => 'sawed a slab of salt in the white city with you', pulled: () => 'pulled you out of the water', left: (w, world) => `went off without you from ${world.called(w)}`, rude: () => 'was rude to you', heard: (w, world) => `heard from you ${world.words.get(w).is}`, saw: (w, world) => `saw ${world.words.get(w).is}`, told: (w, world) => `told you ${world.words.get(w).is}`,
};

export const isRow = (v, world) => Array.isArray(v) && v.length === 5 && Number.isInteger(v[0]) && v[0] >= 0 && v[0] < 16 && world.people.has(v[1]) && Whats.includes(v[2]) && typeof v[3] === 'string' && (v[2] === 'granted' ? !!world.wantOf(v[1], v[3]) : ['heard', 'saw', 'told'].includes(v[2]) ? world.words.has(v[3]) : world.knows(v[3])) && Number.isSafeInteger(v[4]) && v[4] >= 0;

export function whenOf(at, now) {
  const gone = Math.max(0, now - at);
  if (gone < Hour / 4) return 'just now';
  if (gone < Hour * 10) return 'earlier today';
  const days = Math.max(1, Math.round(gone / Day));
  return days === 1 ? 'yesterday' : days < 14 ? `${days} days ago` : 'a long time ago';
}

export class Memory {
  constructor(rows = [], worn = {}) {
    Object.assign(this, { rows: [...rows], worn: { ...worn } });
  }

  of(who) {
    return this.rows.filter((r) => r[1] === who);
  }

  adds(row) {
    this.rows.push(row);
    const own = this.of(row[1]);
    if (own.length <= Most) return;
    const old = own.find((r) => !Stays.includes(r[2])) ?? own[0];
    this.rows.splice(this.rows.indexOf(old), 1);
    this.worn[row[1]] = (this.worn[row[1]] ?? 0) + (Worth[old[2]] > 0 ? 1 : Worth[old[2]] < 0 ? -1 : 0);
  }

  granted(who) {
    return this.of(who).filter((r) => r[2] === 'granted').map((r) => r[3]);
  }

  told(who) {
    return this.of(who).filter((r) => r[2] === 'told').map((r) => r[3]);
  }

  words() {
    return [...new Set(this.rows.filter((r) => r[2] === 'heard' || r[2] === 'saw').map((r) => r[3]))];
  }

  regard(who, dislikes = [], me = null) {
    const worn = Math.max(-2, Math.min(3, this.worn[who] ?? 0));
    return this.of(who).filter((r) => me === null || r[0] === me).reduce((n, r) => n + (dislikes.includes(r[2]) ? -1 : Worth[r[2]]), worn);
  }

  feels(who, dislikes, me) {
    const n = this.regard(who, dislikes, me);
    return n < -1 ? 'wary of them' : n < 1 ? (this.of(who).some((r) => r[2] !== 'saw') ? 'not sure of them yet' : 'a stranger to you') : n < 5 ? 'well disposed to them' : 'somebody you rely on';
  }

  tells(who, me, world, now) {
    const same = new Map();
    for (const r of this.of(who).filter((o) => o[2] !== 'saw')) {
      const key = `${r[0] === me} ${r[2]} ${r[3]}`, n = (same.get(key)?.n ?? 0) + 1;
      same.delete(key);
      same.set(key, { r, n });
    }
    const lines = [...same.values()].map(({ r, n }) => {
      const one = r[0] === me ? 'The player' : 'Another visitor', when = n > 1 ? `${n === 2 ? 'twice' : `${n} times`}, last ${whenOf(r[4], now)}` : whenOf(r[4], now);
      return r[2] === 'granted' ? `${one} did what you had wished for (${world.wantOf(who, r[3]).asks}), ${when}.` : `${one} ${Told[r[2]](r[3], world)}, ${when}.`;
    });
    const worn = this.worn[who] ?? 0;
    return worn ? [`Longer ago there was more between you, mostly ${worn > 0 ? 'good' : 'bad'}.`, ...lines] : lines;
  }
}
