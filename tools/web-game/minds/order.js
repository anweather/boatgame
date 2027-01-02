// What a player wants done, heard in a typed sentence: an errand out of the tools' list (go and see a place, fetch a thing, find out what somebody wants, watch for a raft, carry a thing to somebody), something to be fetched that cannot be had (`odd`: he makes of it what he can), or harm, which nobody here does. Nothing else is an order, and the rest of a sentence is not kept. Besides: who may be sent now, and what stands on the button. No browser, no server.
import { Distant } from './errand.js';

const Polite = /^\W*(?:(?:hey|hi|hello|ok|okay|so|and|then|well|please|pls|plz|now|rar|friend|buddy|mate)\b[\s,.!]*)*(?:(?:can|could|would|will|do)\s+(?:you|u|ya)\s+(?:please\s+|mind\s+)?|(?:i\s+(?:want|need|would like)|i'?d like)\s+(?:you|u)\s+to\s+|(?:you|u)\s+(?:should|could|can|must)\s+|why don'?t you\s+|(?:please|pls|just)\s+)?/i;
const Verb = /^(go|walk|run|fetch|bring|get|find|grab|collect|gather|pick|look|see|check|scout|explore|ask|watch|take|carry|give|tell|search|hunt|keep|have|burn|set|break|smash|steal|rob|sink|hurt|hit|kill|cut|wreck|destroy|drown|push|throw|ruin|beat|attack|poison|hide)\b/i;
const Harm = /\b(burn|set (fire|.* on fire)|break|smash|steal|rob|sink|hurt|hit|kill|cut (up|down|loose)|cut .*\b(rope|cord|line|net)s?\b|wreck|destroy|drown|ruin|beat up|attack|poison|push .* (in|into|off)|take .*(from|off) (her|him|them|loth|kas|zer|niloth)|throw .* (at|into))\b/i, Theirs = /\b(loth|kas|zer|niloth|her|his|their|somebody|someone|everybody|player)'?s?\b.*\b(hat|boat|canoe|mast|cord|adze|basket|hut|house|lantern|things?|raft|plank)\b/i;
const Away = /\b(bring|take|get|carry|sail|row) (me|us) (home|back|there|over|across|to|away|out)\b|\bget (in|on|up|off|out|lost|aboard|ready|over)\b|\bgo (away|home|on|ahead|to sleep|to hell|with|together|sailing)\b|\b(come|go) (with|along)\b|\btake (a|an|the) (end|other|oar|seat|look at me)\b|\btell me (a|an|another|about|your|who|why|how|more|something|one)\b|\bgive me (a )?(hint|moment|minute|second|break|hand)\b|\bhave (a )?(nice|good|fun)\b|\bget (it|me|that)\?*$|\bsee you\b/i, There = /\b(over|out|up|down) there\b|\bthat way\b|\bover here\b|\bthere\b|\byonder\b/i, Scouts = /\b(see|look|check|scout|explore|what('?s| is))\b/i, Wants = /\b(wants?|needs?|wish\w*|like|matter|wrong|up with|after|thinks?)\b/i, Rafts = /\b(raft|boat|ship|sail|somebody|someone|anybody|anyone|friend|visitors?)s?\b/i, Brings = /\b(fetch|bring|get|find|grab|collect|gather|pick up|look for|search for|hunt for|give me|need|want)\b/i;

const has = (text, hears) => new RegExp(`\\b(?:${hears})(?=\\W|$)`, 'i').test(text);
const Places = { caps: 'caps?|mushrooms?|lanterns?', mountain: 'mountain|volcano|smoke', salt: 'salt|barges?|white city', cay: 'cay|little island' };

export function orderIn(text, world, there = null) {
  const data = world.errands, all = String(text ?? '').split(/(?<=[.?!])\s+/).map((t) => t.replace(Polite, '')).filter((t) => Verb.test(t)), said = all[0];
  if (!data || !said || Away.test(said)) return null;
  if (Harm.test(said) || (/^(steal|take|hide|get|bring|fetch|grab)\b/i.test(said) && Theirs.test(said))) return { harm: true };
  const thing = Object.entries(data.things).find(([, { hears }]) => has(said, hears))?.[0], person = data.spots.find(({ who }) => who && has(said, `${who}|${world.people.get(who).called ?? who}`))?.who, distant = Object.entries(Places).find(([, hears]) => has(said, hears))?.[0], near = data.spots.find((s) => s.hears && has(said, s.hears))?.key, spot = (Scouts.test(said) && distant) || near || distant;
  if (thing && person && /^(bring|take|carry|give|fetch|get)\b/i.test(said)) return { goal: { does: 'carry', thing, to: person } };
  if (person && (/^(ask|talk)\b/i.test(said) || Wants.test(said) || /\bask\b/i.test(said))) return { goal: { does: 'ask', thing: person } };
  if (/\b(watch|look ?out|keep (an eye|watch)|tell me when|wait)\b/i.test(said) && Rafts.test(said)) return { goal: { does: 'watch', thing: 'raft' } };
  if (thing && Brings.test(said)) return { goal: { does: 'fetch', thing } };
  if (Scouts.test(said) && (spot || There.test(said))) return { goal: { does: 'see', thing: spot ?? there ?? 'far' } };
  if (/^(go|walk|run)\b/i.test(said) && (spot || There.test(said))) return { goal: { does: 'see', thing: spot ?? there ?? 'far' } };
  if (/^(scout|explore)\b|\bhave a look( around)?\W*$|\blook around\b/i.test(said)) return { goal: { does: 'see', thing: there ?? 'far' } };
  if (/^(fetch|bring|get|find|grab|collect)\b/i.test(said) && /^(fetch|bring|get|find|grab|collect)\s+(me\s+|us\s+)?(a|an|the|some|one|two)\s+\w+/i.test(said) && !/\b(joke|story|song|verse|name|way)\b/i.test(said)) return { goal: { does: 'fetch', thing: 'coconut' }, odd: true };
  return null;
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
