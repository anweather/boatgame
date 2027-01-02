// The words put to a mind, as data: `rules.md` (what holds for everybody) and `words.json` (everything else, by name, with a version) in steering/, and how a name in braces, a slot, is filled. Another set of them may stand in for these without a new build, if it passes here: every text of ours is there and no other, each with the very slots ours has, none empty and none much longer than ours, for what they cost is counted in letters; a person's file may come along, with the same things told in it. What is wrong is said by its place, never by its words. No browser, no server.
const Slot = /\{([a-z ]+)\}/g, Longest = 3, Least = 400, Whole = 1.5, Version = /^[\w.-]{1,24}$/;
export const Files = ['rules.md', 'words.json'];

export const slotsIn = (text) => [...new Set([...text.matchAll(Slot)].map(([, name]) => name))].sort();
export const filled = (text, slots = {}) => text.replace(Slot, (all, name) => (Object.hasOwn(slots, name) ? String(slots[name] ?? '') : all));

const isPlain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v), lettersIn = (v) => (typeof v === 'string' ? v.length : v && typeof v === 'object' ? Object.values(v).reduce((n, x) => n + lettersIn(x), 0) : 0);

function unlike(own, given, at, slots) {
  if (typeof own === 'string') {
    if (typeof given !== 'string' || !given.trim()) return [`${at} is no text`];
    if (given.length > Math.max(Least, own.length * Longest)) return [`${at} is too long`];
    if (!slots) return [];
    const has = slotsIn(given), needs = slotsIn(own);
    return [...needs.filter((s) => !has.includes(s)).map((s) => `${at} lacks {${s}}`), ...has.filter((s) => !needs.includes(s)).map((s) => `${at} has a slot nobody fills`)];
  }
  if (Array.isArray(own)) return Array.isArray(given) && given.length && given.length <= own.length + 4 ? given.flatMap((v, i) => unlike(own[i] ?? own[0], v, `${at} ${i}`, slots)) : [`${at} is no list, or too long a one`];
  if (!isPlain(own)) return typeof given === typeof own ? [] : [`${at} is of another kind`];
  if (!isPlain(given)) return [`${at} is missing`];
  return [...Object.keys(own).flatMap((k) => (Object.hasOwn(given, k) ? unlike(own[k], given[k], `${at} ${k}`, slots) : [`${at} ${k} is missing`])), ...Object.keys(given).filter((k) => !Object.hasOwn(own, k)).map(() => `${at} has something nobody asks for`)];
}

export function wrongIn(own, given) {
  if (!isPlain(given) || !Version.test(given.words?.version ?? '')) return ['words.json has no version'];
  const wrong = [...unlike(own.rules, given.rules, 'rules.md', true), ...unlike(own.words, given.words, 'words.json', true)];
  return wrong.length || lettersIn(given.rules) + lettersIn(given.words) <= (lettersIn(own.rules) + lettersIn(own.words)) * Whole ? wrong : ['all of it together is too long'];
}

const Told = ['is', 'day', 'good', 'bad', 'speaks', 'funny', 'lines', 'honest', 'likes', 'avoids', 'hands', 'never', 'crew', 'main', 'grows', 'small', 'found'];
function isPattern(text) {
  try {
    return !!new RegExp(text ?? '');
  } catch {
    return false;
  }
}
export const wrongInSheet = (own, given) => (isPlain(given) && given.key === own.key ? Told.filter((k) => Object.hasOwn(own, k)).flatMap((k) => (['likes', 'avoids'].includes(k) ? [] : unlike(own[k], given[k], `people ${own.key} ${k}`, false))).concat(isPattern(given.never?.words) ? [] : [`people ${own.key} never is no pattern`]) : ['a person nobody here knows']);
export const steeringOf = ({ rules, words }) => ({ rules: rules.trim(), words, version: words.version });
