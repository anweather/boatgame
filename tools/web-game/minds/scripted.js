// The scripted mind: rules and written lines alone, no network, the same answer for the same moment. The game is whole with it, and it stands behind every other mind: whatever comes late, wrong or not at all, this answers in its place. A line may say when it is so (`if`, `not`: factsOf), and none is said again while another is left. No browser, no server.
import { after, dealt, grantsIt, isFoul, mayDo } from './deeds.js';
import { atOnce, partOf } from './knock.js';
import { kindOf as cleverOf, thoughtsIn } from './hears.js';
import { matches } from './matters.js';
import { orderIn } from './order.js';
import { goesBy, toldBy, whereGone } from './telling.js';
import { Asks, besideOf, kindOf } from './typed.js';

const Rude = /\b(fuck\w*|shit\w*|bitch\w*|asshole|cunt|bastard|idiot|shut up|kill (you|yourself)|hate (you|u))\b|\b(you|u|ur|your)\b.*\b(stupid|dumb|ugly|useless)\b/i, Machine = /\b(are|r) (you|u|ya)\b.*\b(bot|robot|ai|a\.i\.|computer|machine|program|real|human|npc|chat ?gpt)\b|\bis this (an? )?(ai|bot|computer)\b/i;
export const isRude = (text) => Rude.test(text) || isFoul(text), asksMachine = (text) => Machine.test(text);
const Hello = /^(hi|hey|hello|yo|hallo|good (morning|day|evening))\b/i, Takes = /\b(take|bring|sail|go|get|steer|head|row|travel|visit)\b/i, Stay = /\b(wait|stay) (here|there|for me)\b|^(wait|stay)\b/i, Come = /\b(come (with|along|on)|join me|with me|let'?s go|follow me|get in|hop on|sail with|(go|sail|leave) (out |over |there |home )?together)\b/i;
const Carries = /\b(anything|something|what|a (word|message)|news)\b.*\b(tell|carry|bring|say|take|give|pass)\b.*\b(her|him|them|back|home|over|there|zer|loth|pilot|widow)\b/i, Points = /\b(it|that|this|them|her|him|she|he|they|one)\b/i;
const Way = /\b(right|wrong) (way|direction|course)\b|\bwhich way\b|\bwhere are we\b|\bare we (there|lost|close|near|going)\b|\bhow (far|long|much (further|longer))\b|\bbehind us\b/i;
const Self = /\bwho (are|r) (you|u|ya)\b|\bwhat are you( called)?\s*\?|\byour name\b|\bdo you do\b|\bare you called\b|\byour (job|work)\b/i;
const Offer = /\b(together|shall we|let'?s|we (could|can|should)|can i|may i|could i|i('?ll| will| can| could)|want me to|(?<!what )(would you like|do you want)|both of us|you and (i|me)|with you|help|needs? doing|useful|of use|good with my hands|lend a hand|give (you|them) a hand)\b/i, Shared = /\b(together|we|us|both|let'?s|with you|you and (i|me)|join)\b/i, OnesOwn = /^(small |hello$)/, Named = ['again', 'missed', 'hear', 'joke', 'story', 'lost', 'grief', 'friend', 'feast'], Everytime = ['sad', 'grief'];

const Matters = { come: 8, stay: 8, offered: 7.2, word: 7.5, way: 8, hello: 1, 'small thanks': 2, 'small praise': 2, 'small name': 3, 'small sorry': 3, 'small how': 5.2, 'small sad': 4.5 };
const Small = [['sorry', /\b(sorry|sorri|srr?y|soz|excuse me|my fault|my bad|pardon)\b/i], ['thanks', /\b(thanks|thank you|cheers)\b/i], ['how', /\bhow (are|do) you\b|\bhow('?s| is) (it going|life|your day)\b|\bwhat'?s up\W*$|^(wh?a+s+u+p|sup)\b|\bhow('?ve| have) you been\b|\bare you (ok|okay|well|happy)\b/i], ['name', /\b([Mm]y name is|[Ii] am called|[Cc]all me|I'?m [A-Z][a-z]+)\b/], ['sad', /\b(sad|lonely|tired|lost|afraid|scared|cold|sick|hurt|hurts|cry|miss (him|her|them|my))\b/i], ['praise', /\b(beautiful|lovely|nice|pretty|great|wonderful|like (it|this|that|your|you)|love)\b/i]];

export function factsOf(m) {
  const out = new Set([`at ${m.place}`, m.hour, `wants ${m.want?.id}`, ...(m.near ?? []).map((t) => `near ${t}`), ...(m.knows ?? []).map((w) => `knows ${w}`), ...(m.granted ?? []).flatMap((g) => [`did ${g}`, `shown ${g}`]), ...(m.done ?? []).map((d) => `did ${d}`)]);
  for (const text of [...(m.said ?? []), ...(m.talk ?? []).map(([, t]) => t), ...(m.met ?? [])]) for (const word of text.toLowerCase().match(/[a-z]+/g) ?? []) out.add(`heard ${word}`);
  for (const [is, word] of [[m.afloat, 'afloat'], [m.comes, 'comes'], [m.yours, 'you steer'], [m.steers, 'steers'], [m.lit > 0, 'lit'], [m.laid > 0, 'laid'], [m.friends > 0, 'friend'], [m.afloat && m.to !== 'home', 'from home'], [m.hinted, `shown ${m.want?.id}`]]) if (is) out.add(word);
  return out;
}

const all = (v, facts) => [v ?? []].flat().every((f) => facts.has(f)), none = (v, facts) => ![v ?? []].flat().some((f) => facts.has(f));
export const holds = (e, facts) => typeof e === 'string' || (all(e.if, facts) && none(e.not, facts));

const plain = (text) => text.toLowerCase().replace(/[^\p{L}\p{N}]+/gu, ' ').trim();

export class Scripted {
  constructor(world) {
    this.world = world;
  }

  thinks(m) {
    const p = this.world.people.get(m.who), deals = m.deals ?? dealt(m, this.world), facts = factsOf(m), can = (deed, thing = '') => deals.some((d) => d.deed === deed && d.with === thing), asked = m.why === 'words' && (m.talk ?? []).slice(0, -1).some(([who, t]) => !who && plain(t) === plain(m.words)), lately = [...(m.said ?? []), ...(m.talk ?? []).filter(([who]) => who).map(([, t]) => t)], n = m.count ?? 0;
    const does = (deed, thing = '', say = '') => (can(deed, thing) ? { deed, with: thing, say } : { deed: say ? 'say' : 'nothing', with: '', say });
    const pick = (list, most = false, topical = false) => {
      const fits = [list ?? []].flat().filter((e) => holds(e, facts)).map((e) => (typeof e === 'string' ? { say: e } : e)), told = fits.filter((e) => e.if), rest = fits.filter((e) => !e.if), from = (m.day ?? 0) % (rest.length || 1), order = topical ? [...fits] : [...told, ...rest.slice(from), ...rest.slice(0, from)], fresh = order.find((e) => !e.say || !lately.includes(e.say));
      return fresh ?? (topical && m.why === 'words' && list !== p.lines.typed.same && asked ? pick(p.lines.typed.same) : null) ?? (most ? { say: '' } : (order.sort((a, b) => lately.lastIndexOf(a.say) - lately.lastIndexOf(b.say))[0] ?? { say: '' }));
    };
    const says = (list, deed = 'look', thing = 'you', most = false, topical = false) => {
      const e = pick(list, most, topical), [own, ...to] = (e.deed ?? '').split(' ');
      return e.deed && can(own, to.join(' ')) ? { deed: own, with: to.join(' '), say: e.say } : does(deed, thing, e.say);
    };
    const answer = this.answers({ m, p, l: p.lines, n, facts, can, does, says, pick, lately, want: m.want && this.world.wantOf(p.id, m.want.id) });
    if (['words', 'said'].includes(m.why) && !answer.say) Object.assign(answer, { say: pick(Asks.test(m.words ?? m.chose?.say ?? '') ? p.lines.shrug : p.lines.heard).say });
    if (m.why === 'spoken' && !answer.say) Object.assign(answer, { say: pick([...p.lines.again, ...p.lines.hello]).say });
    return { ...answer, by: 'rules', offers: m.spoken ? this.offers(after(m, answer), p) : [] };
  }

  shows({ does, pick, m }, want, which) {
    const [deed, thing] = want.shows.split(' '), { say } = pick(want[which], true), learns = say && want.learns?.[which];
    return { ...does(deed, thing, say), ...(learns ? { learns } : {}) };
  }

  answers(s) {
    const { m, l, says, does, want } = s;
    if (m.out && s.p.errands) return this.walks(s);
    if (['words', 'said'].includes(m.why) && !isRude(m.words ?? '') && partOf(m)) return this.knocks(s);
    if (m.why === 'words') return this.hears(s);
    if (m.why === 'given') return s.can('take', m.held) ? does('take', m.held, l.given[m.held] ?? '') : says(l.no);
    if (m.why === 'spoken') return this.spoken(s);
    if (m.why === 'said' && m.matters?.tells) return this.opens(s, m.matters.tells.id);
    if (m.why === 'said') return m.chose?.with && m.chose.do !== 'open' ? this.topic(s, m.chose.with) : this.heard(s, m.chose?.say ?? '');
    if (m.why === 'happened') return this.happened(s);
    if (m.why === 'idle') return this.idles(s);
    return does('nothing');
  }

  walks({ m, l, n, lately, does }) {
    if (m.why === 'words' && isRude(m.words)) return does('walk', 'away', l.rude);
    const { lines } = this.world.errands, list = m.what === 'called back' ? lines.turns : m.why === 'words' && orderIn(m.words, this.world)?.goal ? lines.goes.out : lines.walks;
    return does('look', 'you', list.find((x) => !lately.includes(x)) ?? list[n % list.length]);
  }

  knocks(s) {
    const { m, p, l, says } = s, { part } = partOf(m);
    return atOnce(m, p) ?? (part === 'begins' ? this.typed(s, 'joke') : says(part === 'hears' ? l.typed.funny : l.knock.gone, 'look', 'you', false, true));
  }

  spoken(s) {
    const { m, l, n, says, want } = s, kept = m.after && this.world.wantOf(m.who, m.after)?.after;
    if (m.stands?.stage === 'wronged') return says(l.cold, ...(want?.place === m.place ? want.shows.split(' ') : ['look', 'sea']));
    if (m.stands?.stage === 'mended' && !s.lately.includes(l.mended[0])) return says(l.mended);
    if (m.stands?.stage === 'relied' && n % 2 === 0 && !this.bears(m)) return says(l.warm);
    const owed = this.owes(s);
    if (owed) return owed;
    if (m.fresh) return want ? this.shows(s, want, 'shown') : says(l.hello);
    if (this.bears(m)) return says([...l.again, ...l.hello]);
    if (want && !m.hinted && !s.lately.includes([want.shown].flat()[0])) return this.shows(s, want, 'shown');
    if (kept && !s.lately.includes(kept)) return says(kept);
    return n % 2 && want && !s.lately.includes(want.asks) ? this.shows(s, want, 'asks') : says([...l.again, ...l.hello]);
  }

  opens({ does }, id) {
    return { ...does('look', 'you', this.world.matters.get(id).say), uses: id };
  }

  shuts({ m, does }) {
    const { id } = m.matters.shut, { closed } = this.world.matters.get(id);
    return { ...does(...closed.deed.split(' '), closed.say), uses: id };
  }

  owes(s) {
    const { m, n, does, want, lately } = s, { late, left, shut } = m.matters ?? {};
    if (late) return { ...does('look', 'you', this.world.matters.get(late).later.say), uses: late };
    if (left) return does('look', 'you', this.world.leaves[m.who][left]);
    return shut && !m.hint && !this.bears(m) && (!want || m.hinted || lately.includes([want.shown].flat()[0]) || n % 2) ? this.shuts(s) : null;
  }

  bears(m) {
    return mayDo(m, this.world).some((o) => o.do === 'tell');
  }

  placeIn(text) {
    const low = ` ${text.toLowerCase()} `;
    return [...this.world.places.values()].find((p) => p.called.some((c) => new RegExp(`\\b${c}\\b`).test(low)));
  }

  invites(text, s) {
    if (s.m.is !== 'crew' && /\b(come|sail|go|join|take you|bring you)\b.*\b(sea|raft|boat|aboard|with me|over there|caps|mountain|across)\b/i.test(text) && /\b(you|we|us|let'?s|come)\b/i.test(text) && text.split(/(?<=[.?!])\s+/).some((t) => /\?|^(come|let'?s|join)\b/i.test(t))) return 'invited';
    return '';
  }

  about(text, s) {
    const found = this.finds(text, s);
    return found.kind ? `typed ${found.kind}` : found.topic;
  }

  finds(text, s) {
    if (this.invites(text, s)) return { topic: 'invited' };
    return thoughtsIn(text).map((part, i) => ({ i, ...this.kindIn(part, s) })).filter((t) => t.much).sort((a, b) => b.much - a.much || b.i - a.i)[0] ?? { topic: '' };
  }

  weighs(topic, text, { p }) {
    if (!topic) return 0;
    if (Matters[topic]) return Matters[topic];
    if (/^clever (yes|what|who|how|think)$/.test(topic) && Points.test(text)) return 4;
    if (topic.startsWith('clever')) return topic === 'clever next' ? 5.4 : 5;
    if (['why', 'who'].includes(topic)) return 5.5;
    return Asks.test(text) ? (p.topics[topic] ? 7 : 6.5) : 5;
  }

  aboutOne(text, { p, facts, can, m }) {
    const place = this.placeIn(text), tells = Object.entries(p.topics).filter(([k, t]) => k !== 'who' && k !== 'why' && holds(t, facts)).map(([k, t]) => [k, new RegExp(`\\b(?:${t.hears})\\b`, 'i').exec(text)?.[0].length ?? 0]).sort((a, b) => b[1] - a[1]).find(([, n]) => n)?.[0], asks = Asks.test(text);
    if (Come.test(text) && (can('come') || m.comes || m.taken)) return 'come';
    if (Stay.test(text)) return 'stay';
    if (m.afloat && Way.test(text)) return 'way';
    if (place?.reach === 'told') return place.key;
    if (Carries.test(text) && asks) return 'word';
    if (Offer.test(text) && !/^(who|what|where|why|how)\b/i.test(text)) return 'offered';
    if (tells) return tells;
    const other = [...this.world.people.values()].find((o) => o.id !== p.id && new RegExp(`\\b(?:${o.id}|${o.called ?? o.id})\\b`, 'i').test(text))?.id;
    if (other) return other;
    if (place) return place.key;
    const small = !asks || /^(how|are you)\b/i.test(text) ? Small.find(([k, t]) => (k !== 'sad' || !asks) && t.test(text))?.[0] : null;
    if (small) return `small ${small}`;
    if (Hello.test(text)) return 'hello';
    const kind = cleverOf(text);
    if (['next', 'me'].includes(kind)) return `clever ${kind}`;
    if (asks && Self.test(text)) return 'who';
    if (asks && new RegExp(`\\b(${p.topics.why.hears.replace(/\b(why|want|need|waiting)\|?/g, '') || '(?!)'})`, 'i').test(text) && holds(p.topics.why, facts)) return 'why';
    return kind ? `clever ${kind}` : '';
  }

  hears(s) {
    const { m, l, does } = s;
    if (isRude(m.words)) return does('walk', 'away', l.rude);
    if (asksMachine(m.words)) return does('look', 'you', l.machine);
    const order = s.p.errands && this.world.errands && m.stands?.stage !== 'wronged' ? orderIn(m.words, this.world) : null;
    if (order?.harm) return does('look', 'you', goesBy({ no: 'harm' }, this.world, s));
    return this.meant(s) ?? this.heard(s, m.words);
  }

  meant(s) {
    const { m } = s, { open = [], shut } = m.matters ?? {}, one = open.find(({ id }) => matches(this.world.matters.get(id).hears, m.words));
    if (one) return this.opens(s, one.id);
    return shut?.asked ? this.shuts(s) : null;
  }

  heard(s, text) {
    const found = this.finds(text, s);
    return found.kind ? this.typed(s, found.kind) : this.topic(s, found.topic);
  }

  kindIn(part, s) {
    const { typed } = s.l, kind = kindOf(part), beside = besideOf(part), topic = this.aboutOne(part, s), much = this.weighs(topic, part, s), names = this.world.people.has(topic) || this.world.places.has(topic);
    if (kind && (typed[kind] || ['asks', 'again', 'who'].includes(kind)) && (!names || Named.includes(kind))) {
      const kinds = Named.includes(kind) ? 9 : ['yes', 'no'].includes(kind) ? 1.5 : kind === 'who' ? 6.4 : 6;
      if (kinds >= much) return { kind, much: kinds };
    }
    if (beside && typed[beside] && (!topic || OnesOwn.test(topic) || topic.startsWith('clever'))) return { kind: beside, much: 1.2 };
    return { topic, much };
  }

  typed(s, kind) {
    const { l, says, want, does } = s, { typed } = l, last = (s.m.talk ?? []).filter(([who]) => who).at(-1)?.[1];
    if (kind === 'asks') return want && !s.lately.includes(want.asks) ? this.shows(s, want, 'asks') : says(typed.want, 'look', 'you', false, true);
    if (kind === 'who') return says([s.p.topics.who.say, typed.who].flat(), 'look', 'you', false, true);
    if (kind === 'why' && want && !s.lately.includes(want.why) && ([want.shown, want.asks].includes(last) || /\bwhy\b.*\b(want|need|wish|like to)\b/i.test(s.m.words ?? ''))) return this.shows(s, want, 'why');
    if (kind === 'again') return last ? does('look', 'you', last) : says(typed.huh, 'look', 'you', false, true);
    return says(typed[kind], 'look', 'you', false, !Everytime.includes(kind));
  }

  topic(s, topic) {
    const { m, p, l, facts, can, does, says, want } = s, own = p.topics[topic];
    const place = this.world.places.get(topic) ?? this.placeIn(m.words ?? '');
    if (place && m.is === 'crew' && m.words && Takes.test(m.words) && !/^(who|what|where|why)\b/i.test(m.words.trim()) && this.world.sails(place.key) && place.key !== m.place) return m.comes || m.afloat ? does('point', place.key, l.heads[place.key]) : can('come') ? does('come', '', l.heads[place.key]) : says(l.no);
    if (topic === 'rar' && m.out) return does('look', 'you', whereGone(m.out, p.id, this.world));
    if (topic === 'offered') return this.offered(s);
    if (topic.startsWith('small ')) return says(l.small[topic.slice(6)], 'look', 'you', false, !Everytime.includes(topic.slice(6)));
    if (topic === 'why' && want && m.words && !s.lately.includes(want.why) && ([want.shown, want.asks].includes(s.lately.at(-1)) || !own || !holds(own, facts) || /\bwhy\b.*\b(want|need|wish|like to)\b/i.test(m.words))) return this.shows(s, want, 'why');
    if (topic === 'word') return this.wordFor(s);
    if (topic === 'way') return this.wayOf(s);
    if (topic.startsWith('clever ')) return this.clever(s, topic.slice(7));
    if (topic === 'invited') return says(l.invited);
    if (own && holds(own, facts)) {
      const answer = says(own.say, ...(own.shows ?? 'look you').split(' '), false, true);
      return own.learns && answer.say ? { ...answer, learns: own.learns } : answer;
    }
    if (topic === 'hello') return want && !s.lately.includes(want.shown) ? this.shows(s, want, 'shown') : says(l.hello);
    if (topic === 'asks' && want) return this.shows(s, want, 'asks');
    if (topic === 'come') return can('come') ? does('come', '', s.pick(l.comes).say) : m.comes ? says(l.offered) : says(m.taken && l.taken ? l.taken : l.no);
    if (topic === 'stay') return can('stay') ? does('stay', '', s.pick(l.stays).say) : says(l.typed.stay, 'look', 'you', false, true);
    if (this.world.people.has(topic) && topic !== p.id) {
      const deed = ['point', 'look'].find((d) => can(d, topic)), known = [l.of?.[topic] ?? [], l.typed[`of ${topic}`] ?? []].flat();
      if (deed && (/\bwhere\b/i.test(m.words ?? '') || !known.length)) return says(l.sends, deed, topic);
      return known.length ? says(known, ...(deed ? [deed, topic] : ['look', 'you']), false, true) : this.clever(s, cleverOf(m.words ?? '') ?? 'yes');
    }
    if (this.world.places.has(topic)) return does('point', place.key, place.reach === 'told' ? place.told : place.key === m.place ? (m.afloat ? (l.nears?.[place.key] ?? l.heads?.[place.key] ?? '') : 'You are standing on it.') : (l.places?.[place.key] ?? place.way.split('. ')[0].replace(/\.?$/, '.')));
    if (!Asks.test(m.words ?? m.chose?.say ?? '')) return says(l.heard);
    return this.clever(s, cleverOf(m.words ?? m.chose?.say ?? ''));
  }

  wayOf(s) {
    const { m, l, says, can } = s, to = m.to ?? m.want?.at ?? null, place = to && this.world.sails(to) ? to : null;
    return { ...says(l.way, ...(place && can('point', place) ? ['point', place] : ['look', 'you'])), ...(place ? { faces: place } : {}) };
  }

  wordFor(s) {
    const { p, facts, says } = s, [, t] = Object.entries(p.topics).find(([, o]) => o.learns && holds(o, facts)) ?? [];
    if (!t) return this.clever(s, 'next');
    const { say } = s.pick(t.say);
    return { ...says([say], ...(t.shows ?? 'look you').split(' ')), learns: t.learns };
  }

  clever(s, kind) {
    const { l, want, says, m } = s;
    if (kind === 'next' && want) return this.shows(s, want, s.lately.includes(want.asks) ? 'why' : m.hinted || s.lately.includes(want.shown) ? 'asks' : 'shown');
    const { say } = s.pick(l.clever?.[kind], true);
    return say ? says(l.clever[kind], 'look', 'you', true) : says(l.shrug);
  }

  offered(s) {
    const { m, want, says, l } = s, sent = m.words && !Shared.test(m.words) && [l.helped].flat().find((e) => e.deed && holds(e, s.facts) && !s.lately.includes(e.say) && s.can(...e.deed.split(' ')));
    if (sent && want?.kind !== 'held' && want?.kind !== 'blown') return s.does(...sent.deed.split(' '), sent.say);
    const deed = want && mayDo(m, this.world).some((o) => grantsIt(want, o.do));
    if (deed && want.kind === 'company' && m.is !== 'crew' && !s.lately.includes(want.asks)) return this.shows(s, want, 'asks');
    return m.words && !Shared.test(m.words) ? (want && !s.lately.includes(want.asks) ? this.shows(s, want, 'asks') : says(l.helped)) : says(l.offered);
  }

  happened(s) {
    const { m, l, can, does, says, want, pick } = s, { what } = m;
    if (what === 'granted') return says(this.world.wantOf(m.who, m.which)?.thanks ?? '');
    if (what === 'told') return this.told(s);
    if (what === 'company') return says(l.company, 'look', 'you', true);
    if (what === 'friend') return says(l.friend, 'look', 'you', true);
    if (what === 'asked come') return does('come', '', pick(l.comes).say);
    if (what === 'asked stay') return does('stay', '', pick(l.stays).say);
    if (what === 'asked steer' && m.behind && !s.lately.includes(l.behind)) return does('look', 'you', l.behind);
    if (what === 'asked steer') return does('row', 'oar', l.oar);
    if (what === 'asked back') return does('sit', '', pick(l.back).say);
    if (what === 'nears') return does('point', m.thing, l.nears?.[m.thing] ?? '');
    if (what === 'asked board') return does('look', 'raft', pick(l.boards).say);
    if (what === 'asked mast' && m.is !== 'crew' && !can('haul', 'mast')) return says(l.offered, 'look', 'mast');
    if (what === 'asked mast' || what === 'has mast') return does('haul', 'mast', can('haul', 'mast') ? pick(what === 'asked mast' ? l.lifts : l.mast).say : '');
    if (what === 'asked line' && want?.kind === 'held') return says(l.offered, 'look', 'line');
    if (what === 'asked line' || what === 'has lantern') return does('haul', 'line', what === 'asked line' ? pick(l.lifts).say : '');
    if (['asked hold', 'asked fire'].includes(what) && m.is !== 'crew') return says(l.holding, 'look', want?.kind === 'held' ? (want.thing ?? 'line') : 'fire');
    if (what === 'is back') return does('look', 'you', toldBy(m.tale, this.world, s));
    if (what === 'let go') return says(l.letgo ?? '', 'look', 'you', true);
    if (what === 'asked fire' || what === 'has pipe') return does('haul', 'fire', pick(l.bellows).say);
    if (what === 'asked saw' || what === 'has saw') return does('haul', 'saw', pick(l.saw).say);
    if (what === 'mast lies') return says(l.laid, 'look', 'you', true);
    if (what === 'swims') return does('wait', '');
    if (what === 'pulled') return does('look', 'you', l.pulls);
    if (what === 'aboard') return does('sit', '', pick(l.aboard).say);
    if (what === 'no sail') return does('row', 'oars');
    if (what === 'has sea thing') return does('look', 'you');
    if (what === 'points') return can('point', m.thing) && this.world.sails(m.thing) ? does('point', m.thing, l.heads?.[m.thing] ?? '') : does('look', 'you');
    if (what === 'sits') return says(want?.kind === 'company' ? l.sits : '', 'sit', '');
    if (what === 'looks') return does('look', want?.shows.split(' ')[1] ?? 'you');
    if (what === 'lands') return says(l.landed, 'look', m.who === 'widow' ? 'amber' : 'you', true);
    if (what === 'hung') return says(l.hung, 'look', 'line', true);
    if (what === 'goes') return says(l.goes, 'look', 'raft', true);
    if (what === 'comes') return m.fresh !== false && want ? this.shows(s, want, 'shown') : says(l.hello);
    return does('nothing');
  }

  told(s) {
    const { m, l, says } = s, word = this.world.words.get(m.thing);
    return says(l.told?.[word.id] || this.world.wantOf(m.who, word.grants).thanks, ...this.world.wantOf(m.who, word.grants).shows.split(' '));
  }

  idles(s) {
    const { m, l, n, does, pick, want } = s;
    if (m.afloat) {
      const e = m.quiet ? pick(l.sea, true) : { say: '' }, [deed, thing] = (e.deed ?? 'say').split(' ');
      return e.say ? does(deed, thing, e.say) : m.sits ? does('nothing') : does('sit');
    }
    if (want && n % 4 === 1) return this.shows(s, want, m.comes && m.quiet ? 'asks' : 'none');
    return does('nothing');
  }

  offers(m, p) {
    if (m.stands?.stage === 'wronged') return [{ do: 'say', with: '', say: m.stands.sorry ? 'What would help?' : 'I am sorry.' }, { do: 'leave', with: '' }];
    const facts = factsOf(m), want = m.want && this.world.wantOf(p.id, m.want.id), asked = new Set([...(m.topics ?? []), m.chose?.with]), may = mayDo(m, this.world), deeds = may.filter((x) => !['leave', 'open'].includes(x.do)), earned = may.find((x) => x.do === 'open');
    const far = (t) => (m.comes && this.world.sails(t) && t !== m.place ? 0 : p.topics[t].learns ? 1 : t === 'who' ? 3 : 2), says = Object.entries(p.topics).filter(([t, o]) => !asked.has(t) && t !== m.to && holds(o, facts) && (t !== 'why' || want)).map(([t, o]) => ({ do: 'say', with: t, say: o.ask })).sort((a, b) => far(a.with) - far(b.with));
    const order = (x) => (x.do === 'tell' ? 0 : p.helps?.includes(x.with) && want?.kind !== 'blown' ? 4.2 : x.do === 'haul' && x.with === 'mast' && m.granted?.includes('carry') ? 4.5 : x.do === 'give' ? 0.2 : x.do === 'send' ? 3.5 : x.do === 'call' ? 0.1 : x.do === 'board' ? 0.4 : want && grantsIt(want, x.do) && !(x.do === 'haul' && x.with === 'mast' && want.kind !== 'raised') && (want.place === m.place || x.do !== 'haul') ? 0.5 : { haul: 1, row: 2, come: 3, board: 3, sit: 4, look: 5, stay: 6 }[x.do] ?? 7), deed = [...deeds].sort((a, b) => order(a) - order(b))[0];
    if (earned && m.why !== 'happened') return [{ do: 'open', with: earned.with, say: earned.label }, ...(deed ? [{ do: deed.do, with: deed.with }] : []), { do: 'leave', with: '' }];
    const to = m.is === 'crew' && m.comes && m.why !== 'happened' && m.place === 'home' && may.find((x) => x.do === 'point' && x.with === (m.chose?.with || this.placeIn(m.words ?? '')?.key)), turns = to || (m.afloat && m.place === 'home' && m.steers && may.find((x) => x.do === 'point' && x.with !== m.to && !['home', 'cay'].includes(x.with)));
    if (turns) return [{ do: 'point', with: turns.with }, ...(deed ? [{ do: deed.do, with: deed.with }] : []), { do: 'leave', with: '' }];
    const along = m.is === 'crew' && want?.kind === 'company' && deed?.do === 'sit' && may.some((x) => x.do === 'come');
    if (along) return [...(m.why === 'spoken' ? [{ do: 'sit', with: '' }] : says.slice(0, 1)), { do: 'come', with: '' }, { do: 'leave', with: '' }];
    return [...(says.length ? [says[0]] : []), ...(deed ? [{ do: deed.do, with: deed.with }] : []), { do: 'leave', with: '' }];
  }
}
