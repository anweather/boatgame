import { isFoul } from './foul.js';
import { isKnock, isName, nameIn, partOf, underIt } from './knock.js';

import { speaksOfNews } from './brings.js';
import { Tones } from './regard.js';
import { isFree, isWilling, sendOf } from './order.js';
import { givesAnyAway, givesAway, touchedBy, wayOf } from './matters.js';
import { wrongTold } from './telling.js';
import { mastOf, ownIn, usedIn } from './today.js';

export { isFoul };
export const Deeds = ['walk', 'look', 'point', 'take', 'give', 'haul', 'row', 'sit', 'wait', 'come', 'stay', 'go', 'say', 'nothing'];
export const Does = ['say', 'come', 'stay', 'haul', 'give', 'sit', 'row', 'board', 'point', 'tell', 'look', 'send', 'call', 'open', 'leave'];
const Room = 1.25, upTo = (told, letters, words = Math.floor(told * Room)) => ({ told, letters, words });
export const Short = upTo(12, 90), Greets = upTo(20, 140), Long = upTo(25, 220, 37), Words = Short.told, Letters = Short.letters, Label = 34, Earned = { letters: 46, words: 10 }, Typed = 200;
const Never = /\b(assistant|language model|chatbot|as an? ai|claude|anthropic|openai|gpt|prompt|quests?|side quest|level up|xp|hit ?points|game master|npc|happy to help|glad to help|how can i (help|assist)|feel free|certainly|absolutely|great question|sorry to hear|password|https?|www)\b|[<>{}[\]@#*_=\\|]|\d{3,}/i;
const Written = /^[A-Za-z0-9 .,;:'"!?()\u2018\u2019\u201c\u201d\u2026-]*$/, Named = /[a-z]\.[a-z]{2,}/i;
const Beside = { board: 'To the raft', come: 'Come with me.', stay: 'Wait here.', leave: 'Not now.', sit: 'Sit down here', row: 'You steer.', call: 'Call him back', send: { 'see far': 'See what is at the far end', 'fetch driftwood': 'Fetch me driftwood', 'ask loth': 'Find out what Loth wants' }, haul: { mast: 'Take an end', line: 'Haul the line', fire: 'Take the bellows', saw: 'Take the other end', cord: 'Hold the end', pole: 'Hold the pole' }, give: { coconut: 'Give the coconut', driftwood: 'Give the driftwood' }, look: 'Look there', point: { home: 'Point at the smoke', caps: 'Point at the red caps', mountain: 'Point at the mountain', salt: 'Point after the barges', saw: 'Point at the saw', fire: 'Point at the furnace', cay: 'Point at the cay', mast: 'Point at the mast', line: 'Point at the line', raft: 'Point at the raft', dock: 'Point at the dock', sea: 'Point out to sea', seat: 'Point at the seat' } };

const Instead = { home: 'Home instead', caps: 'To the red caps instead', mountain: 'To the mountain instead', cay: 'To the cay instead' };

export const wordsIn = (text) => text.split(/\s+/).filter(Boolean).length;
export const cleaned = (text, most) => (typeof text === 'string' ? text : '').toWellFormed().replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u2028-\u202e\u2066-\u2069]/g, ' ').replace(/[\u2013\u2014]/g, ', ').replace(/\s+/g, ' ').trim().slice(0, most);
const same = (all, deed, thing) => all.some((d) => d.deed === deed && d.with === thing);

export function dealt(m, world) {
  const out = [], person = world.people.get(m.who), stays = m.busy && !m.spoken && ['idle', 'happened'].includes(m.why) && m.what !== 'company', put = (deed, thing) => ((deed === 'point' && person.points === false) || (stays && ['walk', 'sit', 'come', 'stay', 'row', 'haul'].includes(deed)) ? 0 : out.push({ deed, with: thing }));
  const crew = m.is === 'crew';
  put('nothing', '');
  put('say', '');
  put('look', 'you');
  if (m.out && person.errands) return out;
  if (m.why === 'words' && isWilling(m, world)) put('go', 'errand');
  if (m.want?.at && m.want.at !== m.place && world.sails(m.want.at)) put('look', m.want.at);
  for (const p of m.seen ?? []) {
    put('point', p);
    if (p !== m.want?.at) put('look', p);
  }
  for (const t of m.near ?? []) {
    put('point', t);
    put('look', t);
    if (m.legs && !m.afloat && t !== 'sea' && !world.people.has(t)) put('walk', t);
  }
  if (m.held) put('take', m.held);
  if (m.holds) put('give', m.holds);
  if (!m.sits) put('sit', '');
  put('wait', '');
  if (m.spoken) put('walk', 'away');
  if ((crew || person.hands) && m.near?.includes('mast') && !m.afloat) put('haul', 'mast');
  const asks = world.wantOf(m.who, m.want?.id);
  if (!crew && asks?.kind === 'held' && asks.thing === 'cord' && m.near?.includes('cord')) put('haul', 'cord');
  if (!crew) return out;
  if (m.near?.includes('line') && !m.afloat) put('haul', 'line');
  if (m.near?.includes('fire') && !m.afloat) put('haul', 'fire');
  if (m.near?.includes('saw') && !m.afloat) put('haul', 'saw');
  if (m.afloat && m.sail !== 'none') put('row', 'oar');
  if (m.afloat && m.sail !== 'up') put('row', 'oars');
  if (!m.afloat && !m.comes && !m.taken) put('come', '');
  if (!m.afloat && m.comes) put('stay', '');
  return out;
}

const Granting = { company: ['sit'], sailed: ['board', 'come'], taken: ['board', 'come'], hung: ['haul', 'board', 'come'], blown: ['haul'], back: ['board', 'come'], raised: ['haul'], held: ['haul'], told: ['tell'], looks: ['look'] };
export const grantsIt = (want, does) => (Granting[want?.kind] ?? []).includes(does);

export function mendIn(m, person) {
  if (m.stands?.stage !== 'wronged' || m.afloat) return null;
  return (person.mendBy ?? []).map((d) => d.split(' ')).map(([does, thing = '']) => ({ do: does === 'come' && m.comes ? 'board' : does, with: does === 'come' && m.comes ? 'raft' : thing })).find((d) => (d.with ? !!m.near?.includes(d.with) : d.do === 'sit' ? !m.together : !m.taken)) ?? null;
}

export function mayDo(m, world) {
  const person = world.people.get(m.who), want = m.want && world.wantOf(m.who, m.want.id), out = [], crew = m.is === 'crew', labels = person.labels ?? {}, put = (does, thing, how = '', label = labels[`${does} ${thing}`.trim()] ?? labels[does] ?? defaultLabel({ do: does, with: thing })) => out.push({ do: does, with: thing, label, ...(how ? { how } : {}) });
  if (m.out && person.errands) return [...(m.out.by === 'you' && m.what !== 'called back' ? [{ do: 'call', with: '', label: Beside.call }] : []), { do: 'leave', with: '', label: Beside.leave }];
  if (m.held) put('give', m.held);
  for (const o of m.matters?.open ?? []) put('open', o.id, '', wayOf(world, o).button);
  for (const w of world.words.values()) if (w.to === m.who && m.knows?.includes(w.id) && !m.told?.includes(w.id) && !(m.what === 'told' && m.thing === w.id) && !m.granted?.includes(w.grants) && (!w.after || m.granted?.includes(w.after))) put('tell', w.id, '', w.button);
  if (want?.kind === 'looks' && m.hinted) put('look', want.shows.split(' ')[1]);
  if (want?.kind === 'held' && m.near?.includes(want.thing ?? 'line')) put('haul', want.thing ?? 'line', 'held');
  if (person.helps?.includes('fire') && m.near?.includes('fire')) put('haul', 'fire', 'helped');
  if (crew && !m.afloat && m.comes && m.near?.includes('raft')) put('board', 'raft');
  if (crew && !m.afloat && !m.comes && !m.taken) put('come', '');
  if ((person.hands || want?.kind === 'raised' || m.hint?.id === 'mast' || (crew && !m.near?.includes('kas'))) && !m.afloat && m.near?.includes('mast')) put('haul', 'mast', crew || person.hands ? '' : 'alone');
  if (crew && !m.afloat && m.near?.includes('line')) put('haul', 'line');
  if (crew && !m.afloat && m.near?.includes('fire')) put('haul', 'fire');
  if (crew && !m.afloat && m.near?.includes('saw')) put('haul', 'saw');
  if (crew && m.afloat && m.sail !== 'none') put('row', m.steers ? 'back' : 'oar');
  if (!m.afloat && !m.together) put('sit', '');
  if (isFree(m, world) && !m.fresh) put('send', sendOf(m));
  const said = (m.talk ?? []).map(([, text]) => text.toLowerCase()).join(' ');
  for (const p of m.seen ?? []) if ((crew && m.afloat) || m.chose?.with === p || world.places.get(p)?.called.some((c) => said.includes(c))) put('point', p, '', m.steers && m.to && p !== m.to ? Instead[p] : undefined);
  if (crew && !m.afloat && m.comes) put('stay', '');
  const mend = mendIn(m, person);
  if (mend && !same(out.map((o) => ({ ...o, deed: o.do })), mend.do, mend.with)) put(mend.do, mend.with, ['cord', 'line'].includes(mend.with) ? 'held' : mend.with === 'mast' && !crew && !person.hands ? 'alone' : '');
  const isDeed = (o) => o.do !== 'open', turned = m.left || (m.stands?.stage === 'wronged' && !m.stands.sorry), stays = (o) => !turned || !['come', 'sit'].includes(o.do) || (!m.left && (o.do === mend?.do || grantsIt(want, o.do)));
  out.splice(0, out.length, ...out.filter(stays));
  if (!out.some(isDeed) && !m.together) put('point', m.near?.includes('sea') ? 'sea' : (m.near?.[0] ?? 'sea'));
  put('leave', '');
  return out;
}

export function after(m, { deed, with: thing }) {
  const next = { ...m }, to = m.want?.shows?.split(' ')[1];
  if (to && ['point', 'look', 'walk'].includes(deed) && thing === to) next.hinted = true;
  if ((deed === 'walk' && thing === 'away') || deed === 'go') next.left = true;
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

export function threeOf(offers, may, hour = null, under = null, must = null, isEarned = false) {
  const out = [], ready = may.filter((x) => x.do === 'open'), isDeed = (x) => !['leave', 'open'].includes(x.do), can = (o) => o.do === 'say' ? fits(o.say, Label + 8, 8) && o.say.length > 1 && isTimely(o.say, hour) : may.some((x) => x.do === o.do && x.with === (o.with ?? '')), has = (o) => out.some((x) => x.do === o.do && x.with === o.with && (o.do !== 'say' || x.say === o.say));
  const put = (o) => out.length < 3 && !has(o) && out.push(o), asEarned = (x, said) => ((text) => ({ do: 'open', with: x.with, say: text.length > 9 && fits(text, Earned.letters, Earned.words) ? text : x.label }))(cleaned(said, 80));
  if (under) out.push({ do: 'say', with: '', say: under });
  const named = (Array.isArray(offers) ? offers : []).find((o) => o?.do === 'open' && ready.some((x) => x.with === o.with)), earned = ready.find((x) => (named ? x.with === named.with : isEarned));
  if (earned && !under) put(asEarned(earned, named?.say));
  for (const o of Array.isArray(offers) ? [...offers].sort((a, b) => (earned ? (a?.do === 'say') - (b?.do === 'say') : 0)) : []) {
    if (under && o?.do === 'say') continue;
    if (!o || typeof o !== 'object' || !Does.includes(o.do) || o.do === 'leave' || o.do === 'open' || (must && o.do !== 'say') || !can(o) || out.length >= 2) continue;
    put({ do: o.do, with: String(o.with ?? '').slice(0, 24), say: o.do === 'say' ? cleaned(o.say, Label + 8) : may.find((x) => x.do === o.do && x.with === (o.with ?? '')).label });
  }
  const deed = may.find((x) => must && x.do === must.do && x.with === must.with) ?? may.find((x) => isDeed(x) && !has(x));
  if (deed && !out.some((o) => o.do !== 'say' && o.do !== 'open')) {
    if (out.length > 1) out.pop();
    put({ do: deed.do, with: deed.with, say: deed.label });
  }
  for (const x of may) if (out.length < 2 && isDeed(x) && !has(x)) put({ do: x.do, with: x.with, say: x.label });
  for (const say of ['Quiet here.', 'Go on.']) if (out.length < 2) put({ do: 'say', with: '', say });
  const last = (Array.isArray(offers) ? offers : []).find((o) => o?.do === 'leave'), bye = cleaned(last?.say, Label);
  put({ do: 'leave', with: '', say: bye.length > 1 && fits(bye, Label, 6) && isTimely(bye, hour) ? bye : Beside.leave });
  return out;
}

const Lights = /\b(lanterns?|lights?|one more|yours|ours)\b/i, Hangs = /\b(hangs?|hung|is up|burns?|glows?|lit)\b/i, Old = /\b(amber|old|zer|mine|somebody|everybody|they|them|want|would|one lantern)\b|\?/i, Below = /\b(it|mast) (is|lies|stands) (on|down)\b/i;
export const untrue = (say, m) => (!m.lit && !m.knows?.includes('second') && !m.granted?.includes('light') && !m.done?.includes('rar light') && Lights.test(say) && Hangs.test(say) && !Old.test(say)) || (m.place === 'home' && !mastOf(m).laid && Below.test(say) && /\b(mast|crutch\w*)\b/i.test(say));

const Secrets = new Map();
export function isSecret(text, sheet) {
  const words = sheet?.never?.words;
  if (!words || typeof text !== 'string') return false;
  if (!Secrets.has(words)) Secrets.set(words, new RegExp(`\\b(?:${words})\\b`, 'i'));
  return Secrets.get(words).test(text.replace(/[\u2018\u2019]/g, "'"));
}

export const isAsked = (m) => ['words', 'said'].includes(m.why);

export const roomOf = (m) => (isAsked(m) || m.what === 'is back' || m.matters?.late ? Long : m.spoken || m.what === 'granted' ? Greets : Short);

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
const hasNone = (then) => cleaned(then, 12).toLowerCase().replace(/\W/g, '') === 'none', keepsTurn = (at, say, then) => !at || ({ begins: isKnock(say), who: /\bwho\b/i.test(say), asks: /\bwho\W*$/i.test(say), name: (isName(say) || hasNone(then)) && !isKnock(say) }[at.part] ?? true);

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
  const sheet = world.sheets.get(m.who), isMind = answer.by !== 'rules', tells = (text) => isMind && isSecret(text, sheet);
  if (tells(say) || tells(answer.then) || (isMind && (givesAway(say, m, world) || givesAway(answer.then, m, world)))) return { why: 'kept to oneself' };
  if (say && untrue(say, m)) return { why: 'not so' };
  const told = isMind && m.what === 'is back' && m.tale ? (say ? wrongTold(say, m.tale, world) : 'silent') : '';
  if (told) return { why: told };
  if (answer.by !== 'rules' && !keepsTurn(at, say, answer.then)) return { why: 'no knock' };
  const { why: untold, ...touched } = touchedBy({ say, uses: answer.uses }, m, world);
  if (untold) return { why: untold };
  if (deed === 'say' && !say) deed = 'nothing';
  const kept = (offers) => offers.filter((o) => !tells(o?.say)).flatMap((o) => (!isMind || !givesAnyAway(o?.say, m, world) ? [o] : o.do === 'open' ? [{ ...o, say: '' }] : []));
  const then = after(touched.opened ? { ...m, matters: { ...m.matters, open: m.matters.open.filter(({ id }) => id !== touched.opened) } } : m, { deed, with: thing }), person = world.people.get(m.who), must = then.left ? null : mendIn(then, person) ?? (m.hint?.id === 'mast' ? { do: 'haul', with: 'mast' } : m.why === 'spoken' && m.stands?.stage !== 'mended' && (m.count ?? 0) % 2 && !m.fresh && isFree(then, world) ? { do: 'send', with: sendOf(m) } : null), offers = m.spoken ? threeOf(Array.isArray(answer.offers) ? kept(answer.offers) : answer.offers, mayDo(then, world), m.hour, underIt(say, at), must, m.why === 'spoken') : [];
  const used = say ? usedIn(say, answer.uses, m.today ?? [], m.who, world) : [];
  const look = m.hint?.step === 1 && say && (['say', 'nothing'].includes(deed) || (deed === 'look' && thing === 'you')) && same(deals, 'look', m.hint.look);
  const own = say ? ownIn(say, answer.uses, sheet?.small) : [];
  return { ...(look ? { deed: 'look', with: m.hint.look } : { deed, with: thing }), say, offers, ...touched, ...(m.hint ? { hint: m.hint.id } : {}), ...(m.news && say && speaksOfNews(say, answer.uses, m.news) ? { news: m.news.id } : {}), ...(used.length ? { used } : {}), ...(own.length ? { own } : {}), ...(m.why === 'words' && Tones.includes(answer.tone) ? { tone: answer.tone } : {}), ...(at?.part === 'name' && isEnd(answer.then, say) ? { then: cleaned(answer.then, 400) } : {}), ...(say && say !== whole ? { cut: true } : {}), ...(answer.learns && world.words.has(answer.learns) ? { learns: answer.learns } : {}), ...(answer.faces && world.sails(answer.faces) ? { faces: answer.faces } : {}) };
}
