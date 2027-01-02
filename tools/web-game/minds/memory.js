// What somebody remembers: rows of who did what with them, with what, and when, never a typed word; a dozen at most, and what is older worn down to one line. What they think of a player follows from the rows (regard), and nobody is ever shown a number. How it is told to a mind stands in steering/words.json (`rows`, `feels`). No browser, no server.
import { Most } from './world.js';

export const Whats = ['met', 'carried', 'hung', 'sailed', 'gave', 'sat', 'blew', 'sawed', 'pulled', 'left', 'rude', 'heard', 'saw', 'told', 'granted'], Hour = 3600e3, Day = 24 * Hour;
const Worth = { met: 0, carried: 1, hung: 1, sailed: 1, gave: 1, sat: 1, blew: 1, sawed: 1, pulled: 3, left: -2, rude: -3, heard: 0, saw: 0, told: 1, granted: 3 }, Stays = ['granted', 'heard', 'saw', 'told'];

export const isRow = (v, world) => Array.isArray(v) && v.length === 5 && Number.isInteger(v[0]) && v[0] >= 0 && v[0] < 16 && world.people.has(v[1]) && Whats.includes(v[2]) && typeof v[3] === 'string' && (v[2] === 'granted' ? !!world.wantOf(v[1], v[3]) : ['heard', 'saw', 'told'].includes(v[2]) ? world.words.has(v[3]) : world.knows(v[3])) && Number.isSafeInteger(v[4]) && v[4] >= 0;

export function whenOf(at, now) {
  const gone = Math.max(0, now - at);
  if (gone < Hour / 4) return ['just now'];
  if (gone < Hour * 10) return ['today'];
  const days = Math.max(1, Math.round(gone / Day));
  return days === 1 ? ['yesterday'] : days < 14 ? ['days', days] : ['long'];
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
    return n < -1 ? 'wary' : n < 1 ? (this.of(who).some((r) => r[2] !== 'saw') ? 'unsure' : 'stranger') : n < 5 ? 'well' : 'relied';
  }

  tells(who, me, now) {
    const same = new Map();
    for (const r of this.of(who).filter((o) => o[2] !== 'saw')) {
      const key = `${r[0] === me} ${r[2]} ${r[3]}`, n = (same.get(key)?.n ?? 0) + 1;
      same.delete(key);
      same.set(key, { r, n });
    }
    const rows = [...same.values()].map(({ r, n }) => ({ what: r[2], thing: r[3], mine: r[0] === me, n, when: whenOf(r[4], now) })), worn = this.worn[who] ?? 0;
    return worn ? [{ what: worn > 0 ? 'worn good' : 'worn bad' }, ...rows] : rows;
  }
}
