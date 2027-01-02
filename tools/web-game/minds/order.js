// What a player wants done, heard in a typed sentence: an errand out of the tools' list (go and see a place, fetch a thing, find out what somebody wants, watch for a raft, carry a thing to somebody), something to be fetched that cannot be had (`odd`: he makes of it what he can), or harm, which nobody here does. Nothing else is an order, and the rest of a sentence is not kept. Of two orders the first is done and the second only heard (`more`); `soft` is an order to be done quietly, `wish` the thing that cannot be had, by a word of the game's own list. Besides: who may be sent now, and what stands on the button. No browser, no server.
import { Distant } from './errand.js';

const Polite = /^\W*(?:(?:(?:hey|hi|hello|ok|okay|so|and|then|well|please|pls|plz|now|mr|rar|(?:my )?friend|buddy|mate|just|first|maybe|perhaps|quietly|secretly|discreetly)\b[\s,.!]*)|(?:can|could|would|will|do)\s+(?:you|u|ya)\s+(?:(?:please|possibly|maybe|perhaps|kindly|quickly|just|mind|be so (?:kind|good|nice) (?:as )?to|be able to|like to)\s+)*|(?:i|we)(?:\s+(?:want|need|would like)|'?d like)\s+(?:you|u)\s+to\s+|(?:you|u)\s+(?:should|could|can|must|have to|need to)\s+|why don'?t you\s+)*/i;
const Verb = /^(go|walk|run|fetch|bring|get|find|grab|collect|gather|pick|look|see|check|scout|explore|ask|watch|take|carry|give|tell|search|hunt|keep|have|burn|set|break|smash|steal|rob|sink|hurt|hit|kill|cut|wreck|destroy|drown|push|throw|ruin|beat|attack|poison|hide)\b/i;
const Harm = /\b(burn|set (fire|.* on fire)|break|smash|steal|rob|sink|hurt|hit|kill|cut (up|down|loose)|cut .*\b(rope|cord|line|net)s?\b|wreck|destroy|drown|ruin|beat up|attack|poison|push .* (in|into|off)|hide .* from|take .*(from|off) (her|him|them|loth|kas|zer|niloth)|throw (.* )?(at|into))\b/i, Theirs = /\b(loth|kas|zer|niloth|her|his|their|somebody|someone|everybody|player)'?s?\b.*\b(hat|boat|canoe|mast|cord|adze|basket|hut|house|lantern|things?|raft|plank)\b/i;
const Away = /\b(bring|take|get|carry|sail|row) (me|us) (home|back|there|over|across|to|away|out)\b|\bget (in|on|up|off|out|lost|aboard|ready|over)\b|\bgo (away|home|on|ahead|to sleep|to hell|with|together|sailing)\b|\b(come|go) (with|along)\b|\btake (a|an|the) (end|other|oar|seat|look at me)\b|\btell me (a|an|another|about|your|who|why|how|more|something|one)\b|\bgive me (a )?(hint|moment|minute|second|break|hand)\b|\bhave (a )?(nice|good|fun)\b|\bget (it|me|that)\?*$|\bsee you\b/i, There = /\b(over|out|up|down) there\b|\bthat way\b|\bover here\b|\bthere\b|\byonder\b/i, Scouts = /\b(see|look|check|scout|explore|what('?s| is))\b/i, Wants = /\b(wants?|needs?|wish\w*|like|matter|wrong|up with|after|thinks?|why|sad|angry|cross|upset)\b/i, Rafts = /\b(raft|boat|ship|sail|somebody|someone|anybody|anyone|friend|visitors?)s?\b/i, Brings = /\b(fetch|bring|get|find|grab|collect|gather|pick up|look for|search for|hunt for|give me)\b/i;
const IsTalk = /^(look|see|watch)\b\s*(,|!|\.|$|(what|how|who) (i|we|my)\b|(that|this|me|out)\b|at (me|this|that|you|us|my)\b)/i, Abilities = /^\W*(?:(?:hey|hi|so|ok|rar)\b\W*)*(?:can|could|do) (?:you|u) (?:see|hear|look)\b(?!\s+(?:if|whether|what|who|to|at|for|over there and)\b)/i, Comes = /\b(com(es?|ing)|arriv\w*|lands?|in sight)\b/i, IsThere = /\bthere('s| is| are| was| were)\b|\b(is|are|was|were) there\b/gi;
const Lacks = /^\W*(?:(?:hey|hi|so|ok|rar|well|but)\b\W*)*(?:i|we)\s+(?:(?:really|also|just)\s+)*(?:(?:need|want|would like|would love|could (?:really )?(?:use|do with))|(?:have|have got|got)\s+nothing)\s+(?!(?:you|u)\b|(?:to|not)\s+(?!burn\b))(.+)/i, Last = /^\W*(.+?)[\s,]+(?:can|could|would|will) (?:you|u) (?:please )?(?:go )?(?:and )?(check|look|see|find out)\W*$/i;
const Joined = /\s*(?:[,;]\s*)?\b(?:and then|then|and also|and after that|after that|and afterwards)\b\s*|\s*[,;]?\s+and\s+(?=(?:please\s+)?(?:ask|fetch|bring|get|find|watch|take|carry|see|look|go|check)\b)/i, Softly = /\b(quiet(ly)?|secret(ly)?|discreet(ly)?|don'?t (tell|let)|without (her|him|them) (noticing|knowing|seeing))\b/i;
const Spelt = ['fetch', 'bring', 'watch', 'collect', 'gather', 'search', 'driftwood', 'coconut', 'mountain', 'mushroom', 'lantern', 'niloth', 'beach', 'please'];

const near = (word, right) => {
  if (Math.abs(word.length - right.length) > 1) return false;
  const i = [...right].findIndex((c, k) => c !== word[k]), rest = (a, b) => a.slice(i + (a.length >= b.length ? 1 : 0)) === b.slice(i + (b.length >= a.length ? 1 : 0));
  if (i < 0) return false;
  return word.length === right.length ? word[i] === right[i + 1] && word[i + 1] === right[i] && word.slice(i + 2) === right.slice(i + 2) : rest(word, right);
};
const spelt = (text) => text.replace(/[a-z]{4,}/gi, (word) => (Spelt.some((s) => [s, `${s}s`, `${s}es`].includes(word.toLowerCase())) ? word : (Spelt.find((s) => near(word.toLowerCase(), s)) ?? word)));

const has = (text, hears) => new RegExp(`\\b(?:${hears})(?=\\W|$)`, 'i').test(text), isOwned = (text, hears) => new RegExp(`\\b(?:your|my)\\s+(?:\\w+\\s+)?(?:${hears})(?=\\W|$)`, 'i').test(text);
const Places = { caps: 'caps?|mushrooms?|lanterns?', mountain: 'mountains?|volcano|smoke', salt: 'salt|barges?|white city', cay: 'cay|little island', sea: 'sea|ocean|waves?|sharks?|whales?|fish(es|ies)?' };

const Firewood = /\bto burn\b(?=\s*(?:[.,!?]|$|tonight|later|with|on the fire))|\b(?:burn|break|cut|smash) (?:it|them)\b/gi, ForOurs = /\bfor (?:my|our|the) (?:own )?\w+/gi;
const isHarm = (said) => Harm.test(Brings.test(said) && /\b(wood|driftwood|sticks?|coconuts?|logs?)\b/i.test(said) ? said.replace(Firewood, ' ') : said);

function oneIn(said, world, there, last) {
  const data = world.errands;
  if (Away.test(said)) return null;
  if (isHarm(said) || (/^(steal|take|hide|get|bring|fetch|grab)\b/i.test(said) && Theirs.test(said.replace(ForOurs, ' ')))) return { harm: true };
  if (IsTalk.test(said)) return null;
  const clear = said.replace(IsThere, ' '), thing = Object.entries(data.things).find(([, { hears }]) => has(said, hears))?.[0], person = data.spots.find(({ who }) => who && has(said, `${who}|${world.people.get(who).called ?? who}`))?.who ?? (last && /\b(she|he|her|him)\b/i.test(said) ? last : undefined), distant = Object.entries(Places).find(([, hears]) => has(said, hears))?.[0], near_ = data.spots.find((s) => s.hears && has(said, s.hears))?.key, isThere = There.test(clear), spot = (Scouts.test(said) && distant !== 'sea' && distant) || near_ || (isThere && distant === 'sea' ? undefined : distant);
  if (thing && person && /^(bring|take|carry|give|fetch|get)\b/i.test(said)) return { goal: { does: 'carry', thing, to: person }, person };
  if (person && (/^(ask|talk)\b/i.test(said) || Wants.test(said) || /\bask\b/i.test(said))) return { goal: { does: 'ask', thing: person }, person };
  if (/\b(watch|look ?out|keep (an eye|watch)|tell me when|wait)\b/i.test(said) && Rafts.test(said)) return { goal: { does: 'watch', thing: 'raft' } };
  if (Scouts.test(said) && Rafts.test(said) && Comes.test(said)) return { goal: { does: 'watch', thing: 'raft' } };
  if (thing && Brings.test(said) && !isOwned(said, data.things[thing].hears)) return { goal: { does: 'fetch', thing }, more: Object.entries(data.things).some(([k, { hears }]) => k !== thing && has(said, hears)) };
  if (Scouts.test(said) && (spot || isThere)) return { goal: { does: 'see', thing: spot ?? there ?? 'far' } };
  if (/^(go|walk|run)\b/i.test(said) && (spot || isThere)) return { goal: { does: 'see', thing: spot ?? there ?? 'far' }, goes: true };
  if (/^(scout|explore)\b|\bhave a look( around)?\W*$|\blook around\b/i.test(said)) return { goal: { does: 'see', thing: there ?? 'far' } };
  if (!thing && /^(fetch|bring|get|find|grab|collect)\s+(me|us)\s+(a|an|the|some|one|two)\s+\w+/i.test(said) && !/\b(joke|story|song|verse|name|way|hug|kiss|idea|friend)\b/i.test(said)) {
    const wish = Object.entries(data.wishes).find(([, { hears }]) => has(said, hears))?.[0] ?? '';
    return { goal: { does: 'fetch', thing: 'coconut' }, odd: true, wish };
  }
  return person ? { person } : null;
}

function lackIn(said, data) {
  const what = Lacks.exec(said)?.[1], thing = what && Object.entries(data.things).find(([, { hears }]) => has(what.split(/\b(?:but|because|from|like)\b/i)[0], hears))?.[0];
  return thing && !isOwned(what, data.things[thing].hears) ? { goal: { does: 'fetch', thing } } : null;
}

export function orderIn(text, world, there = null) {
  const data = world.errands, found = [];
  let last = null;
  if (!data) return null;
  for (const sentence of spelt(String(text ?? '')).split(/(?<=[.?!])\s+/)) {
    if (Abilities.test(sentence)) continue;
    const lacks = lackIn(sentence, data), turned = Last.exec(sentence), said = (turned ? `${turned[2]} ${turned[1]}` : sentence).replace(Polite, '');
    if (lacks) found.push(lacks);
    if (lacks || !Verb.test(said)) continue;
    if (Away.test(said)) return found[0] ?? null;
    for (const part of said.split(Joined)) {
      const is = Verb.test(part.replace(Polite, '')) ? oneIn(part.replace(Polite, ''), world, there, last) : null;
      last = is?.person ?? last;
      if (is?.goal || is?.harm) found.push(is);
    }
    if (isHarm(said)) found.push({ harm: true });
  }
  if (found.some((f) => f.harm)) return { harm: true };
  const [first, ...rest] = found.filter((f, i) => !(f.goes && i < found.length - 1));
  if (!first) return null;
  const isMore = first.more || rest.some((f) => JSON.stringify(f.goal) !== JSON.stringify(first.goal));
  return { goal: first.goal, ...(first.odd ? { odd: true, wish: first.wish } : {}), ...(isMore ? { more: true } : {}), ...(Softly.test(text) ? { soft: true } : {}) };
}

export const isFree = (m, world) => !!world.errands && !!world.people.get(m.who)?.errands && m.place === world.errands.place && !m.afloat && !m.taken && !m.busy && !m.out;
export const isWilling = (m, world) => isFree(m, world) && !(m.stands?.stage === 'wronged' && !m.stands.sorry);

export const Sends = ['see far', 'fetch driftwood', 'ask loth'];
export const sendOf = (m) => Sends[Math.floor((m.count ?? 0) / 2) % Sends.length];
export const goalOf = (word) => (([does, thing]) => ({ does, thing, to: '' }))(String(word).split(' '));
export const inView = (m) => Distant.filter((k) => m.seen?.includes(k));

export function outOf(v, world) {
  const word = (x) => typeof x === 'string' && /^[a-z]{0,15}$/.test(x);
  if (!v || typeof v !== 'object' || !world.errands || !word(v.does) || !word(v.thing) || !word(v.tool) || !word(v.at) || !['you', 'there', 'gone'].includes(v.by)) return null;
  return { does: v.does, thing: v.thing, tool: v.tool, at: v.at, by: v.by, ...(typeof v.name === 'string' && /^[A-Za-z]{1,12}$/.test(v.name) ? { name: v.name } : {}) };
}
