// What the people know of a player's day: a dozen kinds of things a page saw happen (fell in, lost the mast, dragged the long one down alone, six on one raft, was told a joke), each a word both page and server know, with whom or what, how often and how long ago. Told to a mind in the game's own words (steering/words.json, `seen`), the newest and strangest first, never what was typed. At most three stand in a moment and not everybody is given the same; whatever two people have said to the player is used up, and nobody says a thing twice. No browser, no server.
const Told = {
  'fell in': { says: /\b(fell|wet|soak\w*|drip\w*|swam|swim\w*|dunk\w*|went in|in the water)\b/i, odd: 7 },
  'lost mast': { says: /\b(lost|lose|losing|broke|took|snapped) (a|the|your|that) mast\b|\bmast (you lost|that broke|off (your|the) raft)|\bwithout (a|your) mast\b|\byou (have |had to |must have |still )?row(ed)?\b/i, odd: 8 },
  'mast alone': { says: /\b(alone|by yourself|dragg?ed|nobody at)\b/i, odd: 9 },
  'mast with': { says: /\b(carried|brought|took|dragged)\b.*\bmast\b|\bmast\b.*\b(carried|brought|dragged)\b/i, odd: 5, of: 'people' },
  'mast by two': { says: /\b(carried|brought|took|dragged)\b.*\bmast\b|\bmast\b.*\b(carried|brought|dragged)\b/i, odd: 6 },
  'sailed many': { says: /\b(two|three|four|five|six|seven|eight|all) of you\b|\b(crowd|so many|on one raft)\b/i, odd: 8 },
  'sailed to': { says: /\b(sailed|crossed|crossing|came over|been to)\b/i, odd: 2, of: 'places' },
  'in the dark': { says: /\b(after dark|in the dark|at night)\b/i, odd: 5, of: 'places' },
  'hung': { says: /\b(hung|your lantern|your light|your glow)\b/i, odd: 5 },
  'blew': { says: /\b(blew|your float|your glass)\b/i, odd: 5 },
  'sawed': { says: /\b(sawed|slab)\b/i, odd: 5 },
  'rude': { says: /\b(rude|shout\w*|insult\w*)\b/i, odd: 6, of: 'people' },
  'heard joke': { says: /\bjokes?\b/i, odd: 4, of: 'people' },
  'told joke': { says: /\b(joke|knock)\b/i, odd: 6, of: 'people' },
  'back after': { says: /\b(days|a day|away)\b/i, odd: 7 },
  'washed up': { says: /\b(washed|woke|the sand|the cay)\b/i, odd: 4 },
};

export const Seen = Object.keys(Told), Most = 12, Tells = 3, UsedUp = 2, Day = 1440;
const odd = ([what, , , ago]) => Told[what].odd - ago / 45, when = (ago) => (ago < 4 ? 'just now' : ago < 45 ? 'a while' : 'today');

export function isSeen(v, world) {
  const [what, thing, n, ago] = Array.isArray(v) && v.length === 4 ? v : [], of = Object.hasOwn(Told, what) ? Told[what].of : null;
  return of !== null && (of ? world[of].has(thing) : thing === '') && Number.isInteger(n) && n > 0 && n < 100 && Number.isInteger(ago) && ago >= 0 && ago <= Day;
}

const keyed = ([what, thing]) => `${what} ${thing}`.trim();
export function givenTo(who, rows, world) {
  const all = [...rows].sort((a, b) => odd(b) - odd(a)), from = [...world.people.keys()].indexOf(who) % (all.length || 1), many = Math.min(Tells, Math.ceil(all.length / 2));
  return all.filter((_, i) => (i - from + all.length) % all.length < many);
}

export const tellsToday = (rows, who, world) => givenTo(who, rows, world).map(([what, thing, n, ago]) => ({ key: keyed([what, thing]), what, thing, n, when: when(ago) }));
export const usedIn = (say, uses, rows, who, world) => givenTo(who, rows, world).filter((r) => keyed(r) === uses || Told[r[0]].says.test(say)).map(keyed);

const Carried = ['mast alone', 'mast with', 'mast by two'];
export function mastOf({ laid = 0, today = [], rows = [], me = 0, carried = false, news = null }) {
  const own = carried || today.some(([what]) => Carried.includes(what)) || rows.some((r) => r[0] === me && r[2] === 'carried');
  return { own, laid: Math.max(laid, (own ? 1 : 0) + (news?.what === 'mast' ? 1 : 0)) };
}

export const ownIn = (say, uses, small = []) => small.filter(({ key, says }) => key === uses || new RegExp(says, 'i').test(say)).map(({ key }) => key);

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
