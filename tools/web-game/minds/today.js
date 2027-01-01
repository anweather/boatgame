// What the people know of a player's day: a dozen kinds of things a page saw happen (fell in, lost the mast, dragged the long one down alone, six on one raft, was told a joke), each a word both page and server know, with whom or what, how often and how long ago. Told to a mind in the game's own words, the newest and strangest first, never what was typed. No browser, no server.
const Told = {
  'fell in': { odd: 7, is: (n) => `fell off the raft into the water${times(n)}` },
  'lost mast': { odd: 8, is: () => 'lost the mast of their raft to a gust, and had to row' },
  'mast alone': { odd: 9, is: () => 'dragged the long mast down to the dock with nobody at the other end' },
  'mast with': { odd: 5, of: 'people', is: (n, thing) => `carried the long mast down to the dock, with ${thing} at the other end` },
  'sailed many': { odd: 8, is: (n) => `sailed as one of ${n} on a single raft` },
  'sailed to': { odd: 2, of: 'places', is: (n, thing) => `sailed to ${thing}` },
  'in the dark': { odd: 5, of: 'places', is: (n, thing) => `came in at ${thing} after dark` },
  'hung': { odd: 5, is: (n) => `hung a lantern on the line at the caps${times(n)}` },
  'blew': { odd: 5, is: (n) => `blew a float of glass on the mountain${times(n)}` },
  'sawed': { odd: 5, is: (n) => `sawed a slab of salt in the white city${times(n)}` },
  'rude': { odd: 6, of: 'people', is: (n, thing) => `was rude to ${thing}` },
  'heard joke': { odd: 4, of: 'people', is: (n, thing) => `was told ${n > 1 ? `${n} jokes` : 'a joke'} by ${thing}` },
  'told joke': { odd: 6, of: 'people', is: (n, thing) => `told ${thing} a joke of their own` },
  'back after': { odd: 7, is: (n) => `came back after ${n === 1 ? 'a day' : `${n} days`} away` },
  'washed up': { odd: 4, is: () => 'woke up on the sand of the cay this morning, with nothing' },
};
function times(n) {
  return n > 2 ? `, ${n} times by now` : n > 1 ? ', twice by now' : '';
}

export const Seen = Object.keys(Told), Most = 12, Tells = 4, Day = 1440;
const odd = ([what, , , ago]) => Told[what].odd - ago / 45, when = (ago) => (ago < 4 ? 'just now' : ago < 45 ? 'a little while ago' : 'earlier today');

export function isSeen(v, world) {
  const [what, thing, n, ago] = Array.isArray(v) && v.length === 4 ? v : [], of = Object.hasOwn(Told, what) ? Told[what].of : null;
  return of !== null && (of ? world[of].has(thing) : thing === '') && Number.isInteger(n) && n > 0 && n < 100 && Number.isInteger(ago) && ago >= 0 && ago <= Day;
}

export const tellsToday = (rows, who, world, most = Tells) => [...rows].sort((a, b) => odd(b) - odd(a)).slice(0, most).map(([what, thing, n, ago]) => `${Told[what].is(n, thing === who ? 'you' : world.called(thing))}, ${when(ago)}`);

export class Today {
  constructor(rows = []) {
    this.rows = rows;
  }

  sees(what, thing = '', n = 0, now = Date.now()) {
    const was = this.rows.find((r) => r[0] === what && r[1] === thing);
    this.rows = [...this.rows.filter((r) => r !== was && now - r[3] < Day * 60e3), [what, thing, n || (was?.[2] ?? 0) + 1, now]].slice(-Most);
  }

  tells(now = Date.now()) {
    return this.rows.map(([what, thing, n, at]) => [what, thing, n, Math.max(0, Math.floor((now - at) / 60e3))]).filter((r) => r[3] <= Day);
  }
}
