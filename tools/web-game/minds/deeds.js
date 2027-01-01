import { isFoul } from './foul.js';
import { isKnock, isName, nameIn, partOf, underIt } from './knock.js';

import { usedIn } from './today.js';

export { isFoul };
export const Deeds = ['walk', 'look', 'point', 'take', 'give', 'haul', 'row', 'sit', 'wait', 'come', 'stay', 'say', 'nothing'];
export const Does = ['say', 'come', 'stay', 'haul', 'give', 'sit', 'row', 'board', 'point', 'tell', 'look', 'leave'];
const Room = 1.25, upTo = (told, sentences, letters) => ({ told, sentences, letters, words: Math.floor(told * Room) });
export const Short = upTo(12, 1, 90), Greets = upTo(20, 2, 140), Long = upTo(30, 2, 220), Words = Short.told, Letters = Short.letters, Label = 34, Typed = 200;
const Never = /\b(assistant|language model|chatbot|as an? ai|claude|anthropic|openai|gpt|prompt|quests?|side quest|level up|xp|hit ?points|game master|npc|happy to help|glad to help|how can i (help|assist)|feel free|certainly|absolutely|great question|sorry to hear|password|https?|www)\b|[<>{}[\]@#*_=\\|]|\d{3,}/i;
const Written = /^[A-Za-z0-9 .,;:'"!?()\u2018\u2019\u201c\u201d\u2026-]*$/, Named = /[a-z]\.[a-z]{2,}/i;
const Beside = { board: 'To the raft', come: 'Come with me.', stay: 'Wait here.', leave: 'Not now.', sit: 'Sit down here', row: 'You steer.', haul: { mast: 'Take an end', line: 'Haul the line', fire: 'Take the bellows', saw: 'Take the other end', cord: 'Hold the end', pole: 'Hold the pole' }, give: { coconut: 'Give the coconut', driftwood: 'Give the driftwood' }, look: 'Look there', point: { home: 'Point at the smoke', caps: 'Point at the red caps', mountain: 'Point at the mountain', salt: 'Point after the barges', saw: 'Point at the saw', fire: 'Point at the furnace', cay: 'Point at the cay', mast: 'Point at the mast', line: 'Point at the line', raft: 'Point at the raft', dock: 'Point at the dock', sea: 'Point out to sea', seat: 'Point at the seat' } };

const Instead = { home: 'Home instead', caps: 'To the red caps instead', mountain: 'To the mountain instead', cay: 'To the cay instead' };

export const wordsIn = (text) => text.split(/\s+/).filter(Boolean).length;
export const cleaned = (text, most) => (typeof text === 'string' ? text : '').toWellFormed().replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u2028-\u202e\u2066-\u2069]/g, ' ').replace(/[\u2013\u2014]/g, ', ').replace(/\s+/g, ' ').trim().slice(0, most);
const same = (all, deed, thing) => all.some((d) => d.deed === deed && d.with === thing);

export function dealt(m, world) {
  const out = [], person = world.people.get(m.who), stays = m.busy && !m.spoken && ['idle', 'happened'].includes(m.why) && m.what !== 'company', put = (deed, thing, told) => ((deed === 'point' && person.points === false) || (stays && ['walk', 'sit', 'come', 'stay', 'row', 'haul'].includes(deed)) ? 0 : out.push({ deed, with: thing, told }));
  const crew = m.is === 'crew';
  put('nothing', '', 'nothing: go on with what you do');
  put('say', '', 'only say something');
  put('look', 'you', 'look at the player');
  if (m.want?.at && m.want.at !== m.place && world.sails(m.want.at)) put('look', m.want.at, `look over at ${world.called(m.want.at)}`);
  for (const p of m.seen ?? []) {
    put('point', p, `point at ${world.called(p)}`);
    if (p !== m.want?.at) put('look', p, `look over at ${world.called(p)}`);
  }
  for (const t of m.near ?? []) {
    put('point', t, `point at ${world.called(t)}`);
    put('look', t, `look at ${world.called(t)}`);
    if (m.legs && !m.afloat && t !== 'sea' && !world.people.has(t)) put('walk', t, `walk over to ${world.called(t)}`);
  }
  if (m.held) put('take', m.held, `take ${world.called(m.held)}, which the player holds out to you`);
  if (m.holds) put('give', m.holds, `give the player ${world.called(m.holds)}`);
  if (!m.sits) put('sit', '', 'sit down');
  put('wait', '', 'stay as you are and wait');
  if (m.spoken) put('walk', 'away', 'turn away and leave them standing');
  if ((crew || person.hands) && m.near?.includes('mast') && !m.afloat) put('haul', 'mast', 'take the free end of the long mast');
  if (!crew) return out;
  if (m.near?.includes('line') && !m.afloat) put('haul', 'line', 'haul the lantern line down at its post');
  if (m.near?.includes('fire') && !m.afloat) put('haul', 'fire', 'work the bellows of the small furnace, while the player blows glass at its mouth');
  if (m.near?.includes('saw') && !m.afloat) put('haul', 'saw', 'take the free end of the long saw, to saw a slab of salt with the player');
  if (m.afloat && m.sail !== 'none') put('row', 'oar', 'take the steering oar and steer');
  if (m.afloat && m.sail !== 'up') put('row', 'oars', 'take the oars and row');
  if (!m.afloat && !m.comes && !m.taken) put('come', '', 'come along with the player from now on');
  if (!m.afloat && m.comes) put('stay', '', 'stay here and let the player go on alone');
  return out;
}

const Granting = { company: ['sit'], sailed: ['board', 'come'], taken: ['board', 'come'], hung: ['haul', 'board', 'come'], blown: ['haul'], back: ['board', 'come'], raised: ['haul'], held: ['haul'], told: ['tell'], looks: ['look'] };
const Holds = { line: 'go to the post and hold the lantern line down for you', cord: 'take the end of your measuring cord and stand still with it', pole: 'hold the sounding pole on the water side while you read it' };
export const grantsIt = (want, does) => (Granting[want?.kind] ?? []).includes(does);

export function mayDo(m, world) {
  const person = world.people.get(m.who), want = m.want && world.wantOf(m.who, m.want.id), out = [], crew = m.is === 'crew', labels = person.labels ?? {}, put = (does, thing, told, label = labels[`${does} ${thing}`.trim()] ?? labels[does] ?? defaultLabel({ do: does, with: thing })) => out.push({ do: does, with: thing, told, label });
  if (m.held) put('give', m.held, `give you ${world.called(m.held)}`);
  for (const w of world.words.values()) if (w.to === m.who && m.knows?.includes(w.id) && !m.told?.includes(w.id) && !m.granted?.includes(w.grants) && (!w.after || m.granted?.includes(w.after))) put('tell', w.id, `tell you ${w.is}`, w.button);
  if (want?.kind === 'looks' && m.hinted) put('look', want.shows.split(' ')[1], `look where you point, at ${world.called(want.shows.split(' ')[1])}`);
  if (want?.kind === 'held' && m.near?.includes(want.thing ?? 'line')) put('haul', want.thing ?? 'line', Holds[want.thing ?? 'line']);
  if (person.helps?.includes('fire') && m.near?.includes('fire')) put('haul', 'fire', 'take a pipe and blow, while you keep the fire hot');
  if (crew && !m.afloat && m.comes && m.near?.includes('raft')) put('board', 'raft', 'go aboard the raft with you');
  if (crew && !m.afloat && !m.comes && !m.taken) put('come', '', 'ask you to come along');
  if ((person.hands || want?.kind === 'raised' || (crew && !m.near?.includes('kas'))) && !m.afloat && m.near?.includes('mast')) put('haul', 'mast', 'take one end of the long mast with you');
  if (crew && !m.afloat && m.near?.includes('line')) put('haul', 'line', 'have you haul the line down, to hang a lantern themselves');
  if (crew && !m.afloat && m.near?.includes('fire')) put('haul', 'fire', 'have you work the bellows, to blow a float of glass themselves');
  if (crew && !m.afloat && m.near?.includes('saw')) put('haul', 'saw', 'have you take the other end of the long saw');
  if (crew && m.afloat && m.sail !== 'none') put('row', m.steers ? 'back' : 'oar', m.steers ? 'take the steering oar back from you' : 'have you take the steering oar');
  if (!m.afloat && !m.together) put('sit', '', 'sit down with you for a while');
  const said = (m.talk ?? []).map(([, text]) => text.toLowerCase()).join(' ');
  for (const p of m.seen ?? []) if ((crew && m.afloat) || m.chose?.with === p || world.places.get(p)?.called.some((c) => said.includes(c))) put('point', p, `point at ${world.called(p)}`, m.steers && m.to && p !== m.to ? Instead[p] : undefined);
  if (crew && !m.afloat && m.comes) put('stay', '', 'ask you to wait here');
  if (!out.length) put('point', m.near?.includes('sea') ? 'sea' : (m.near?.[0] ?? 'sea'), 'point at something near by');
  put('leave', '', 'leave you be');
  return out;
}

export function after(m, { deed, with: thing }) {
  const next = { ...m }, to = m.want?.shows?.split(' ')[1];
  if (to && ['point', 'look', 'walk'].includes(deed) && thing === to) next.hinted = true;
  if (deed === 'come') next.comes = true;
  if (deed === 'stay') next.comes = false;
  if (deed === 'take') next.held = null;
  if (deed === 'row') next.steers = thing === 'oar';
  if (['sit', 'wait'].includes(deed) && m.what === 'asked back') next.steers = false;
  return next;
}

export function defaultLabel({ do: does, with: thing }) {
  if (does === 'row' && thing === 'back') return 'I steer again.';
  const l = Beside[does];
  return typeof l === 'string' ? l : (l?.[thing] ?? 'Look there!');
}

export const fits = (text, most = Letters, words = Words) => typeof text === 'string' && text.length <= most && wordsIn(text) <= words && Written.test(text) && !Never.test(text) && !Named.test(text) && !isFoul(text);

const Hourly = [[/\b(good ?night|sleep well|sweet dreams)\b/i, ['evening', 'night']], [/\bgood evening\b/i, ['evening', 'night']], [/\bgood morning\b/i, ['morning']], [/\bgood (day|afternoon)\b/i, ['morning', 'day']]];
export const isTimely = (text, hour) => !hour || Hourly.every(([says, hours]) => !says.test(text) || hours.includes(hour));

export function threeOf(offers, may, hour = null, under = null) {
  const out = [], can = (o) => o.do === 'say' ? fits(o.say, Label + 8, 8) && o.say.length > 1 && isTimely(o.say, hour) : may.some((x) => x.do === o.do && x.with === (o.with ?? '')), has = (o) => out.some((x) => x.do === o.do && x.with === o.with && (o.do !== 'say' || x.say === o.say));
  const put = (o) => out.length < 3 && !has(o) && out.push(o);
  if (under) out.push({ do: 'say', with: '', say: under });
  for (const o of Array.isArray(offers) ? offers : []) {
    if (under && o?.do === 'say') continue;
    if (!o || typeof o !== 'object' || !Does.includes(o.do) || o.do === 'leave' || !can(o) || out.length >= 2) continue;
    put({ do: o.do, with: String(o.with ?? '').slice(0, 24), say: o.do === 'say' ? cleaned(o.say, Label + 8) : may.find((x) => x.do === o.do && x.with === (o.with ?? '')).label });
  }
  const deed = may.find((x) => x.do !== 'leave' && !has(x));
  if (deed && !out.some((o) => o.do !== 'say')) {
    if (out.length > 1) out.pop();
    put({ do: deed.do, with: deed.with, say: deed.label });
  }
  for (const x of may) if (out.length < 2 && x.do !== 'leave' && !has(x)) put({ do: x.do, with: x.with, say: x.label });
  if (out.length < 2) put({ do: 'say', with: '', say: 'Quiet here.' });
  const last = (Array.isArray(offers) ? offers : []).find((o) => o?.do === 'leave'), bye = cleaned(last?.say, Label);
  put({ do: 'leave', with: '', say: bye.length > 1 && fits(bye, Label, 6) && isTimely(bye, hour) ? bye : Beside.leave });
  return out;
}

const Lights = /\b(lanterns?|lights?|one more|yours|ours)\b/i, Hangs = /\b(hangs?|hung|is up|burns?|glows?|lit)\b/i, Old = /\b(amber|old|zer|mine|somebody|everybody|they|them|want|would|one lantern)\b|\?/i, Below = /\b(it|mast) (is|lies|stands) (on|down)\b/i;
export const untrue = (say, m) => (!m.lit && !m.knows?.includes('second') && !m.granted?.includes('light') && !m.done?.includes('rar light') && Lights.test(say) && Hangs.test(say) && !Old.test(say)) || (m.place === 'home' && !m.laid && Below.test(say) && /\b(mast|crutch\w*)\b/i.test(say));

export const isAsked = (m) => ['words', 'said'].includes(m.why);

export const roomOf = (m) => (isAsked(m) ? Long : m.spoken || m.what === 'granted' ? Greets : Short);

const within = (text, room) => text.length <= room.letters && wordsIn(text) <= room.words, isOpen = (text) => /[?:,]["'\u201d\u2019)]*$/.test(text) || (text.match(/"/g) ?? []).length % 2 > 0 || (text.match(/\u201c/g) ?? []).length !== (text.match(/\u201d/g) ?? []).length;
export function cutTo(text, room) {
  if (within(text, room)) return text;
  const ends = [...text.matchAll(/[.!?\u2026]["'\u201d\u2019)]*(?=\s)/g)].map((e) => text.slice(0, e.index + e[0].length)).filter((t) => within(t, room) && !isOpen(t) && wordsIn(t) * 2 >= wordsIn(text));
  return ends.at(-1) ?? '';
}

const isEnd = (then, name) => {
  const end = cleaned(then, 400);
  return end.length > 0 && !/who\?$/i.test(end) && within(end, Long) && fits(end, Long.letters, Long.words) && end.toLowerCase().includes(nameIn(name).toLowerCase().split(' ')[0]);
};
const keepsTurn = (at, say) => !at || ({ begins: isKnock(say), who: /\bwho\b/i.test(say), asks: /\bwho\W*$/i.test(say), name: isName(say) && !isKnock(say) }[at.part] ?? true);

const Ends = /^[\s\S]*?[.!\u2026]["'\u201d\u2019)]*(?=\s)/;
export function sayIn(json) {
  const [, from, quoted, end] = /^\s*(\{\s*"say"\s*:\s*")((?:[^"\\]|\\u[0-9a-fA-F]{4}|\\[^u])*)("?)/.exec(json) ?? [];
  if (from === undefined) return null;
  return { say: JSON.parse(`"${quoted}"`), whole: end === '"' };
}

export function soFar({ say, whole }, m, world) {
  const at = partOf(m), look = { say, deed: 'look', with: 'you', offers: [] };
  if (whole) return passes(look, m, world).say ?? '';
  const first = Ends.exec(say)?.[0] ?? '';
  return !first || at || isOpen(first) || !within(first, roomOf(m)) ? '' : (passes({ ...look, say: first }, m, world).say ?? '');
}

export function keepsTo(said, answer, m, world) {
  if (!answer.why && (answer.say ?? '').startsWith(said)) return answer;
  return { ...passes({ say: said, deed: 'look', with: 'you', offers: answer.offers ?? [] }, m, world), cut: true };
}

export function passes(answer, m, world) {
  if (!answer || typeof answer !== 'object') return { why: 'no answer' };
  const deals = m.deals ?? dealt(m, world), thing = String(answer.with ?? '');
  let { deed } = answer;
  if (!Deeds.includes(deed)) return { why: `no such deed: ${String(deed).slice(0, 24)}` };
  if (!same(deals, deed, thing)) {
    const alike = deals.filter((d) => d.deed === deed);
    if (['look', 'point'].includes(deed)) return passes({ ...answer, deed: 'look', with: 'you' }, m, world);
    if (alike.length !== 1) return { why: `not possible now: ${deed} ${thing.slice(0, 24)}` };
    return passes({ ...answer, with: alike[0].with }, m, world);
  }
  const at = partOf(m), whole = cleaned(answer.say, 400), say = cutTo(whole, roomOf(m)), asked = isAsked(m);
  if ((asked || (m.why === 'spoken' && answer.by !== 'rules')) && !whole) return { why: 'silent' };
  if (whole && !say) return { why: 'too long' };
  if (answer.by !== 'rules' && m.spoken && m.why !== 'spoken' && say && (m.talk ?? []).some(([who, text]) => who && text === say)) return asked ? { why: 'said before' } : passes({ ...answer, say: '' }, m, world);
  if (say && !fits(say, Long.letters, Long.words)) return { why: 'a word nobody here says' };
  if (say && untrue(say, m)) return { why: 'not so' };
  if (answer.by !== 'rules' && !keepsTurn(at, say)) return { why: 'no knock' };
  if (deed === 'say' && !say) deed = 'nothing';
  const offers = m.spoken ? threeOf(answer.offers, mayDo(after(m, { deed, with: thing }), world), m.hour, underIt(say, at)) : [];
  const used = say ? usedIn(say, answer.uses, m.today ?? [], m.who, world) : [];
  return { deed, with: thing, say, offers, ...(used.length ? { used } : {}), ...(at?.part === 'name' && isEnd(answer.then, say) ? { then: cleaned(answer.then, 400) } : {}), ...(say && say !== whole ? { cut: true } : {}), ...(answer.learns && world.words.has(answer.learns) ? { learns: answer.learns } : {}), ...(answer.faces && world.sails(answer.faces) ? { faces: answer.faces } : {}) };
}
