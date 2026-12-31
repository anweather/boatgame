// The scripted mind: rules and written lines alone, no network, the same answer for the same moment. The game is whole with it, and it stands behind every other mind: whatever comes late, wrong or not at all, this answers in its place. No browser, no server.
import { after, dealt, isFoul, mayDo } from './deeds.js';

const Rude = /\b(fuck\w*|shit\w*|bitch\w*|asshole|cunt|bastard|idiot|stupid|shut up|dumb|kill (you|yourself)|hate you|ugly)\b/i, Machine = /\b(are|r) (you|u|ya)\b.*\b(bot|robot|ai|a\.i\.|computer|machine|program|real|human|npc|chat ?gpt)\b|\bis this (an? )?(ai|bot|computer)\b/i;
export const isRude = (text) => Rude.test(text) || isFoul(text), asksMachine = (text) => Machine.test(text);
const Topics = [['verse', /\b(verse|song|sing|rhyme)\b/i], ['who', /\b(who|name|you do|what are you|making|cooking|net)\b/i], ['missing', /\b(lost|missing|mallet|find|found)\b/i], ['why', /\b(why|want|need|help|do for)\b/i], ['hello', /^(hi|hey|hello|yo|hallo|good (morning|day|evening))\b/i], ['come', /\b(come|join|with me|let'?s go|follow)\b/i], ['stay', /\b(wait|stay)\b/i]];

const picks = (list, n) => (Array.isArray(list) ? (list.length ? list[Math.abs(n) % list.length] : '') : (list ?? ''));

export class Scripted {
  constructor(world) {
    this.world = world;
  }

  thinks(m) {
    const p = this.world.people.get(m.who), deals = m.deals ?? dealt(m, this.world), can = (deed, thing = '') => deals.some((d) => d.deed === deed && d.with === thing), does = (deed, thing = '', say = '') => (can(deed, thing) ? { deed, with: thing, say } : { deed: say ? 'say' : 'nothing', with: '', say }), n = m.count ?? 0, { lines: l } = p;
    const answer = this.answers(m, p, l, n, can, does);
    return { ...answer, offers: m.spoken ? this.offers(after(m, answer), p) : [] };
  }

  shows(want, does, say) {
    const [deed, thing] = want.shows.split(' ');
    return does(deed, thing, say);
  }

  answers(m, p, l, n, can, does) {
    const want = m.want && this.world.wantOf(p.id, m.want.id);
    if (m.why === 'words') return this.hears(m, p, l, n, can, does, want);
    if (m.why === 'given') return can('take', m.held) ? does('take', m.held, l.given[m.held] ?? '') : does('look', 'you', picks(l.no, n));
    if (m.why === 'spoken') {
      if (m.fresh) return want ? this.shows(want, does, `${want.shown}`) : does('look', 'you', picks(l.hello, n));
      if (m.after && n % 3 === 1) return does('look', 'you', this.world.wantOf(p.id, m.after)?.after ?? picks(l.again, n));
      return n % 2 && want ? this.shows(want, does, want.asks) : does('look', 'you', picks(l.again, n));
    }
    if (m.why === 'said') return this.topic(m, m.chose?.with || this.about(m.chose?.say ?? ''), p, l, n, can, does, want);
    if (m.why === 'happened') return this.happened(m, p, l, n, can, does, want);
    if (m.why === 'idle') return this.idles(m, p, l, n, can, does, want);
    return does('nothing');
  }

  about(text) {
    return [...this.world.people.keys()].find((id) => new RegExp(`\\b${id}\\b`, 'i').test(text)) ?? this.placeIn(text)?.key ?? Topics.find(([, t]) => t.test(text))?.[0] ?? '';
  }

  placeIn(text) {
    const low = ` ${text.toLowerCase()} `;
    return [...this.world.places.values()].find((p) => p.called.some((c) => new RegExp(`\\b${c}\\b`).test(low)));
  }

  hears(m, p, l, n, can, does, want) {
    if (isRude(m.words)) return does('walk', 'away', l.rude);
    if (asksMachine(m.words)) return does('look', 'you', l.machine);
    return this.topic(m, this.about(m.words), p, l, n, can, does, want);
  }

  topic(m, topic, p, l, n, can, does, want) {
    if (topic === 'who') return does('look', 'you', l.who);
    if (topic === 'verse') return does('look', 'you', l.verse ?? picks(l.shrug, n));
    const other = [...this.world.people.values()].find((o) => o.id !== p.id && o.id === topic);
    if (other) return does('point', other.id, picks(l.sends, n));
    if (topic === 'missing') return does('look', 'dock', l.missing);
    if (topic === 'hello') return want ? this.shows(want, does, want.shown) : does('look', 'you', picks(l.hello, n));
    if (topic === 'why') return want ? (m.askedWhy ? this.shows(want, does, want.asks) : does('look', want.kind === 'taken' ? want.place : 'you', want.why)) : does('look', 'you', picks(l.shrug, n));
    if (topic === 'asks' && want) return this.shows(want, does, want.asks);
    if (topic === 'come') return can('come') ? does('come', '', picks(l.comes, n)) : m.comes ? does('look', 'you') : does('look', 'you', picks(l.no, n));
    if (topic === 'stay' && can('stay')) return does('stay', '', picks(l.stays, n));
    const place = this.world.places.get(topic);
    if (place) return does('point', place.key, place.reach === 'told' ? place.told : l.places?.[place.key] && place.key !== m.place ? l.places[place.key] : place.key === m.place ? 'You are standing on it.' : place.way.split('. ')[0].replace(/\.?$/, '.'));
    return does('look', 'you', picks(l.shrug, n));
  }

  happened(m, p, l, n, can, does, want) {
    const { what } = m;
    if (what === 'granted') return does('look', 'you', this.world.wantOf(p.id, m.done)?.thanks ?? '');
    if (what === 'company') return does('sit', '', l.company);
    if (what === 'asked come') return does('come', '', picks(l.comes, n));
    if (what === 'asked stay') return does('stay', '', picks(l.stays, n));
    if (what === 'asked steer') return does('row', 'oar', l.oar);
    if (what === 'asked back') return does('sit', '', l.back);
    if (what === 'nears') return does('point', m.thing, l.nears?.[m.thing] ?? '');
    if (what === 'asked board') return does('look', 'raft', picks(l.boards, n));
    if (what === 'asked mast' && m.is !== 'crew') return does('point', 'mast', want?.asks ?? '');
    if (what === 'asked mast' || what === 'has mast') return does('haul', 'mast', can('haul', 'mast') ? (n % 2 ? l.lifts : l.mast) : '');
    if (what === 'asked line' || what === 'has lantern') return does('haul', 'line', n % 2 ? '' : (l.lifts ?? ''));
    if (what === 'asked fire' || what === 'has pipe') return does('haul', 'fire', picks(l.bellows, n));
    if (what === 'asked saw' || what === 'has saw') return does('haul', 'saw', picks(l.saw, n));
    if (what === 'mast lies') return m.is === 'crew' && !m.comes ? does('come', '', l.laid) : does('look', 'you', l.laid);
    if (what === 'swims') return does('wait', '');
    if (what === 'pulled') return does('look', 'you', l.pulls);
    if (what === 'aboard') return does('sit', '', picks(l.aboard, n));
    if (what === 'no sail') return does('row', 'oars');
    if (what === 'has sea thing') return p.wants.some((w) => w.thing === m.thing) && want?.thing === m.thing ? this.shows(want, does, want.shown) : does('look', 'you');
    if (what === 'points') return can('point', m.thing) && this.world.sails(m.thing) ? does('point', m.thing, l.heads?.[m.thing] ?? '') : does('look', 'you');
    if (what === 'sits') return does('sit', '');
    if (what === 'comes') return does('look', 'you', picks(l.hello, 0));
    return does('nothing');
  }

  idles(m, p, l, n, can, does, want) {
    if (m.afloat) return m.quiet && l.sea ? does('say', '', picks(l.sea, n + Math.floor(n / 3))) : n % 5 === 4 && want && (!m.to || m.to === want.place) ? this.shows(want, does, '') : m.sits ? does('nothing') : does('sit');
    if (want && n % 4 === 1) return this.shows(want, does, m.comes && want.kind === 'taken' ? want.asks : '');
    if (want?.kind === 'taken' && n % 4 === 3) return does('look', 'raft');
    return does('nothing');
  }

  offers(m, p) {
    const said = new Set([...(m.topics ?? []), m.chose?.with]), far = (o) => (m.comes && this.world.sails(o.with) && o.with !== m.place ? 0 : 1), may = mayDo(m, this.world), says = Object.entries(p.offers).filter(([t]) => !said.has(t) && t !== m.to && (t !== 'why' || m.want)).map(([t, say]) => ({ do: 'say', with: t, say })).sort((a, b) => far(a) - far(b));
    const fitting = m.want && this.world.wantOf(p.id, m.want.id), order = (x) => (x.do === 'give' ? 0 : x.do === 'board' && fitting && fitting.place !== m.place ? 0.5 : x.do === 'haul' ? 1 : fitting?.kind === 'taken' && x.do === 'come' ? 1 : fitting?.kind === 'company' && x.do === 'sit' ? 1 : x.do === 'row' ? 2 : x.do === 'come' ? 3 : x.do === 'sit' ? 4 : x.do === 'stay' ? 5 : 6), deed = may.filter((x) => x.do !== 'leave').sort((a, b) => order(a) - order(b))[0];
    const asked = m.is === 'crew' && m.comes && m.why !== 'happened' && m.place === 'home' && may.find((x) => x.do === 'point' && x.with === (m.chose?.with || this.placeIn(m.words ?? '')?.key));
    const turns = asked || m.afloat && m.place === 'home' && m.steers && may.find((x) => x.do === 'point' && x.with !== m.to && !['home', 'cay'].includes(x.with));
    if (turns) return [{ do: 'point', with: turns.with }, ...(deed ? [{ do: deed.do, with: deed.with }] : []), { do: 'leave', with: '' }];
    return [...(says.length ? [says[0]] : []), ...(deed ? [{ do: deed.do, with: deed.with }] : []), { do: 'leave', with: '' }];
  }
}
