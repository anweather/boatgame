// What somebody hears in a sentence a player typed: the thoughts in it, each for itself; what kind of question one is when nobody here has a line for its matter (who, when, how, which, whether, what one thinks, fears, loves, remembers, what to do next); and the word a player carries, when they say it in their own way instead of taking the button. Rules alone. No browser, no server.
const Begins = 'who|what|where|why|how|when|which|is|are|do|does|did|can|could|will|would|should|have|has|i|we|you|my|let|please|tell|then|maybe|because|she|he|they|it|there|this|that', Joins = new RegExp(`\\s*[,;:]\\s*(?=(?:${Begins})\\b)|(?<!\\byou|\\bme|\\bhim|\\bher)\\s+(?:and|but|also|so|because)\\s+(?=(?:${Begins})\\b)`, 'i');

export const thoughtsIn = (text) => text.split(/(?<=[.?!])\s+|\n+/).flatMap((s) => {
  const parts = s.split(Joins).map((t) => t.trim()).filter(Boolean), asks = /\?\s*$/.test(s);
  return parts.map((t, i) => (asks && i === parts.length - 1 ? t.replace(/\??$/, '?') : t));
});

const Kinds = [
  ['next', /\bwhat (should|shall|can|could|do|must|would) (i|we) (do|see|try)\b|\bwhat now\b|\bwhat('?s| is| comes| happens)? next\b|\bwhere (should|shall|can|do) (i|we) (go|sail|start)\b|\b(any(thing)?|something) (i|we|to|for me) ?(can |could |to )?do\b|\bwhat (do|would|did) you (need|want|wish|like)\b(?! (best|most|better))|\bdo you (need|want) (anything|something|help)\b|\bhow do (i|we) (win|play|begin|start)\b/i],
  ['me', /\b(remember|know|recogni[sz]e|forget|forgot) (me|us)\b|\bwho am i\b|\bwhat (did|have) (i|we) (do|done)\b|\b(think|make) of (me|us)\b|\blike (me|us)\b|\b(are|were) (we|you and i) friends\b|\bam i\b/i],
  ['fear', /\b(afraid|scared?|fears?|frighten\w*|worr(y|ied|ies)|dangerous|dangers?|die[sd]?|dead|death|drown\w*|monsters?|sharks?|ghosts?)\b/i],
  ['love', /\b(love|loves|loved|marry|married|husband|wife|kiss|sweetheart|friends?|family|children|kids|lonely|alone)\b/i],
  ['think', /\b(what|how) (do|did|would) you (think|feel|like)\b|\bfavou?rite\b|\b(like|enjoy) (best|most|better)\b|\bif you (could|were|had)\b|\bwould you rather\b|\bdo you (ever|believe|think|like|enjoy|dream|wonder)\b|\bmeaning of\b|\bbeautiful\b/i],
  ['which', /\bwhich\b|\w+ or \w+[^?]*\?/i],
  ['when', /^(\w+ )?when\b|\bhow (long|old|soon|often)\b|\bsince when\b|\bwhat time\b/i],
  ['where', /^(\w+ )?where\b|\bhow far\b|\bwhich way\b/i],
  ['how', /^(\w+ )?how\b/i],
  ['love', /^(\w+ )?whom?\b/i],
  ['why', /\bwhy\b|\bhow come\b/i],
  ['what', /^(\w+ )?what\b/i],
  ['yes', /^(\w+,? )?(is|are|was|were|do|does|did|can|could|will|would|should|have|has|isn'?t|aren'?t|don'?t|doesn'?t|won'?t|can'?t)\b/i],
];
export const kindOf = (text) => Kinds.find(([k, t]) => t.test(text) && (k === 'next' || /\?/.test(text) || new RegExp(`^(${Begins})\\b`, 'i').test(text)))?.[0] ?? (/\?/.test(text) ? 'yes' : null);

export function broughtIn(text, who, { words, knows = [], told = [], granted = [] }) {
  if (/^\s*(who|what|where|why|how|when|whose|which)\b[^.!]*\?\s*$/i.test(text)) return null;
  return [...words.values()].find((w) => w.to === who && w.typed && knows.includes(w.id) && !told.includes(w.id) && !granted.includes(w.grants) && (!w.after || granted.includes(w.after)) && new RegExp(`\\b(?:${w.typed})`, 'i').test(text))?.id ?? null;
}
