// A knock-knock goes over turns, and either may begin it: whose turn it is and which part comes next is read from what was said last, tapped or typed alike; the parts that are the same for everybody (the knock itself, "who's there?", "<name> who?") are answered here at once, in each one's own way, and only the name and the end are a mind's, which makes up both together (`then` in its answer) so that the end is ready when it is asked for. No browser, no server.
const Knock = /\bknock\W{0,3}knock\b/i, Bare = /^\W*((hi|hey|hello|ok|okay|so|now|my turn|listen)\W+)?knock\W{0,3}knock\W*$/i, Not = /\b(no|not|don'?t|stop|hate|enough)\b/i, Who = /\b(who|whos|who'?s)\b/i, Opens = /^\W*(come in|yes|it is open|it'?s open|enter)\W*$/i, Again = /^\W*((haha|ok|okay|good one)\W+)?(tell me |do |got )?(another|one more|again|next|more)\b/i, There = /\bwho\b.*\b(there|it|that)\b/i, NameWords = 4;
const letters = (text) => text.toLowerCase().replace(/[^\p{L}\p{N}]+/gu, ' ').trim(), words = (text) => text.split(/\s+/).filter(Boolean).length;
export const WhosThere = 'Who\'s there?', isKnock = (line) => Knock.test(line);

export const nameIn = (text) => text.replace(/^\W*(it is|it's|its|this is|i am|i'm|me,)\s+/i, '').replace(/[\s,]*\bwho\b\W*$/i, '').replace(/[^\p{L}\p{N}')]+$/u, '').replace(/^[^\p{L}\p{N}(]+/u, '').trim();
export const whoOf = (name) => `${name[0].toUpperCase()}${name.slice(1)} who?`;
const same = (a, b) => letters(nameIn(a)) === letters(nameIn(b));

export function partOf(m) {
  const text = m.words ?? m.chose?.say ?? '', all = m.talk ?? [], before = all.at(-1)?.[0] === 0 && all.at(-1)[1] === text ? all.slice(0, -1) : all, [a, b, c, d] = [1, 2, 3, 4].map((n) => before.at(-n) ?? [-1, '']);
  if (!text || !['words', 'said'].includes(m.why)) return null;
  if (Bare.test(text)) return { part: 'who' };
  if (a[0] === 1 && isKnock(a[1]) && (Who.test(text) || Opens.test(text))) return { part: 'name' };
  if (a[0] === 1 && b[0] === 0 && c[0] === 1 && isKnock(c[1]) && (Who.test(b[1]) || Opens.test(b[1])) && !isKnock(a[1]) && isName(a[1]) && (Who.test(text) || same(text, a[1]))) return { part: 'end', name: nameIn(a[1]) };
  if (a[0] === 1 && There.test(a[1]) && b[0] === 0 && Bare.test(b[1]) && nameIn(text)) return { part: 'asks', name: nameIn(text) };
  if (a[0] === 1 && /\bwho\W*$/i.test(a[1]) && c[0] === 1 && There.test(c[1]) && d[0] === 0 && Bare.test(d[1])) return { part: 'hears', name: nameIn(a[1]) };
  if (Again.test(text) && a[0] === 1 && before.slice(-7).some(([who, t]) => who === 1 && isKnock(t))) return { part: 'begins' };
  return Knock.test(text) && !Not.test(text) ? { part: 'begins' } : null;
}

export const isName = (say) => words(nameIn(say)) > 0 && words(nameIn(say)) <= NameWords && !/\?\W*$/.test(say);

export function underIt(say, part) {
  if (isKnock(say)) return WhosThere;
  return part?.part === 'name' && isName(say) ? whoOf(nameIn(say)) : null;
}

export function atOnce(m, person, { minds = false } = {}) {
  const at = partOf(m), { knock } = person.lines, one = (list) => list[(m.count ?? 0) % list.length], says = (say) => ({ deed: 'look', with: 'you', say, offers: [], by: 'rules' });
  if (at?.part === 'who') return says(one(knock.who));
  if (at?.part === 'asks' && words(at.name) <= NameWords) return says(whoOf(at.name));
  return at?.part === 'begins' && minds ? says(one(knock.begins)) : null;
}
