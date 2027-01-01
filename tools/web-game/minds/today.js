// What the people know of a player's day: a dozen kinds of things a page saw happen (fell in, lost the mast, dragged the long one down alone, six on one raft, was told a joke), each a word both page and server know, with whom or what, how often and how long ago. Told to a mind in the game's own words, the newest and strangest first, never what was typed. At most three stand in a moment and not everybody is given the same; whatever two people have said to the player is used up, and nobody says a thing twice. No browser, no server.
const Told = {
  'fell in': { says: /\b(fell|wet|soak\w*|drip\w*|swam|swim\w*|dunk\w*|went in|in the water)\b/i, odd: 7, is: (n) => `fell off the raft into the water${times(n)}` },
  'lost mast': { says: /\b(mast|rowed|rowing)\b/i, odd: 8, is: () => 'lost the mast of their raft to a gust, and had to row' },
  'mast alone': { says: /\b(alone|by yourself|dragg?ed|nobody at)\b/i, odd: 9, is: () => 'dragged the long mast down to the dock with nobody at the other end' },
  'mast with': { says: /\b(carried|mast)\b/i, odd: 5, of: 'people', is: (n, thing) => `carried the long mast down to the dock, with ${thing} at the other end` },
  'sailed many': { says: /\b(two|three|four|five|six|seven|eight|all) of you\b|\b(crowd|so many|on one raft)\b/i, odd: 8, is: (n) => `sailed as one of ${n} on a single raft` },
  'sailed to': { says: /\b(sailed|crossed|crossing|came over|been to)\b/i, odd: 2, of: 'places', is: (n, thing) => `sailed to ${thing}` },
  'in the dark': { says: /\b(after dark|in the dark|at night)\b/i, odd: 5, of: 'places', is: (n, thing) => `came in at ${thing} after dark` },
  'hung': { says: /\b(hung|your lantern|your light|your glow)\b/i, odd: 5, is: (n) => `hung a lantern on the line at the caps${times(n)}` },
  'blew': { says: /\b(blew|your float|your glass)\b/i, odd: 5, is: (n) => `blew a float of glass on the mountain${times(n)}` },
  'sawed': { says: /\b(sawed|slab)\b/i, odd: 5, is: (n) => `sawed a slab of salt in the white city${times(n)}` },
  'rude': { says: /\b(rude|shout\w*|insult\w*)\b/i, odd: 6, of: 'people', is: (n, thing) => `was rude to ${thing}` },
  'heard joke': { says: /\bjokes?\b/i, odd: 4, of: 'people', is: (n, thing) => `was told ${n > 1 ? `${n} jokes` : 'a joke'} by ${thing}` },
  'told joke': { says: /\b(joke|knock)\b/i, odd: 6, of: 'people', is: (n, thing) => `told ${thing} a joke of their own` },
  'back after': { says: /\b(days|a day|away)\b/i, odd: 7, is: (n) => `came back after ${n === 1 ? 'a day' : `${n} days`} away` },
  'washed up': { says: /\b(washed|woke|the sand|the cay)\b/i, odd: 4, is: () => 'woke up on the sand of the cay this morning, with nothing' },
};
function times(n) {
  return n > 2 ? `, ${n} times by now` : n > 1 ? ', twice by now' : '';
}

export const Seen = Object.keys(Told), Most = 12, Tells = 3, UsedUp = 2, Day = 1440;
const odd = ([what, , , ago]) => Told[what].odd - ago / 45, when = (ago) => (ago < 4 ? 'just now' : ago < 45 ? 'a little while ago' : 'earlier today');

export function isSeen(v, world) {
  const [what, thing, n, ago] = Array.isArray(v) && v.length === 4 ? v : [], of = Object.hasOwn(Told, what) ? Told[what].of : null;
  return of !== null && (of ? world[of].has(thing) : thing === '') && Number.isInteger(n) && n > 0 && n < 100 && Number.isInteger(ago) && ago >= 0 && ago <= Day;
}

const keyed = ([what, thing]) => `${what} ${thing}`.trim();
export function givenTo(who, rows, world) {
  const all = [...rows].sort((a, b) => odd(b) - odd(a)), from = [...world.people.keys()].indexOf(who) % (all.length || 1), many = Math.min(Tells, Math.ceil(all.length / 2));
  return all.filter((_, i) => (i - from + all.length) % all.length < many);
}

export const tellsToday = (rows, who, world) => givenTo(who, rows, world).map(([what, thing, n, ago]) => [keyed([what, thing]), `${Told[what].is(n, thing === who ? 'you' : world.called(thing))}, ${when(ago)}`]);
export const usedIn = (say, uses, rows, who, world) => givenTo(who, rows, world).filter((r) => keyed(r) === uses || Told[r[0]].says.test(say)).map(keyed);

export class Today {
  constructor(rows = [], used = {}) {
    Object.assign(this, { rows, used });
  }

  uses(key, who) {
    if (!this.used[key]?.includes(who)) this.used[key] = [...(this.used[key] ?? []), who];
  }

  isFresh(row, who) {
    const by = this.used[keyed(row)] ?? [];
    return by.length < UsedUp && !by.includes(who);
  }

  sees(what, thing = '', n = 0, now = Date.now()) {
    const was = this.rows.find((r) => r[0] === what && r[1] === thing);
    this.rows = [...this.rows.filter((r) => r !== was && now - r[3] < Day * 60e3), [what, thing, n || (was?.[2] ?? 0) + 1, now]].slice(-Most);
    for (const key of Object.keys(this.used)) if (!this.rows.some((r) => keyed(r) === key)) delete this.used[key];
  }

  tells(now = Date.now(), who = null) {
    return this.rows.filter((r) => this.isFresh(r, who)).map(([what, thing, n, at]) => [what, thing, n, Math.max(0, Math.floor((now - at) / 60e3))]).filter((r) => r[3] <= Day);
  }
}
