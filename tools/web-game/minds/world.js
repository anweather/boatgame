// What a mind may know: the places (places.json, one entry each: how it looks from the sea, the way there, what can be done there, who lives there), the people (people.json: wants, signs, lines and what one may ask them; who they are stands in people/), the words one player can carry from one of them to another, and the storyteller's days (story.json), checked against one another once and asked for by name. A new place is an entry in the list and nothing more. No browser, no server.
import { goalCalled } from './telling.js';

export const Works = { mast: 'raised', line: 'hung', fire: 'blown', cord: 'held', pole: 'held', saw: 'sawn' }, Kinds = ['taken', 'sailed', 'back', 'raised', 'hung', 'blown', 'held', 'told', 'looks', 'company', 'sea'], SeaThings = ['coconut', 'driftwood'], Most = 12;
export const Called = { you: 'the player', mast: 'the long mast', line: 'the lantern line', lantern: 'a lantern', amber: 'the old amber lantern', fire: 'the small furnace', cord: 'the measuring cord', pole: 'the sounding pole', crutches: 'the two crutches by the dock', glass: 'a float of glass', saw: 'the long saw', slab: 'a slab of salt', coconut: 'a coconut', driftwood: 'a piece of driftwood', raft: 'the raft', oar: 'the steering oar', oars: 'the oars', dock: 'the dock', sea: 'the sea', seat: 'the place beside them', away: 'away from the player', here: 'here' };

export class World {
  constructor({ places, people, words = [], overheard = [], story = [], sheets = {}, steering = null, errands = null, matters = null }) {
    Object.assign(this, { places: new Map(places.map((p) => [p.key, p])), people: new Map(people.map((p) => [p.id, p])), words: new Map(words.map((w) => [w.id, w])), sheets: new Map(Object.entries(sheets)), story, overheard, steering, errands, matters: new Map((matters?.matters ?? []).map((x) => [x.id, x])), leaves: matters?.left ?? {} });
    for (const p of people) for (const w of p.wants) if (!this.grants(w)) throw new Error(`${p.id} wants ${w.id}, which the game cannot give`);
    for (const w of words) if (!this.wantOf(w.to, w.grants)) throw new Error(`the word ${w.id} is for ${w.to}, who has no want ${w.grants}`);
    for (const t of overheard) for (const who of t.two) if (who !== 'beside' && this.people.get(who)?.place !== t.place) throw new Error(`${who} is not there to say ${t.id}`);
    for (const { key, who } of errands?.spots ?? []) if (who && this.people.get(who)?.place !== errands.place) throw new Error(`the spot ${key} is ${who}'s, who is not there`);
    for (const { id, who, later } of matters?.matters ?? []) if (!this.people.has(who) || (later && !this.people.has(later.by))) throw new Error(`the matter ${id} is somebody's who is not there`);
    for (const day of story) for (const [who, want] of Object.entries(day.wants)) if (!this.wantOf(who, want)) throw new Error(`day ${day.day}: ${who} has no want ${want}`);
  }

  sails(key) {
    return this.places.get(key)?.reach === 'sails';
  }

  grants({ kind, place, thing, word }) {
    if (!Kinds.includes(kind) || !this.sails(place)) return false;
    if (['raised', 'hung', 'blown'].includes(kind)) return this.places.get(place).does.some((d) => Works[d] === kind);
    if (kind === 'held') return this.places.get(place).does.includes(thing ?? 'line');
    if (kind === 'told') return this.words.has(word);
    return kind !== 'sea' || SeaThings.includes(thing);
  }

  placeOf(town) {
    return [...this.places.values()].find((p) => p.town === town)?.key ?? null;
  }

  wantOf(who, id) {
    return this.people.get(who)?.wants.find((w) => w.id === id) ?? null;
  }

  dayOf(day) {
    return this.story.length ? this.story[(Math.max(1, day) - 1) % this.story.length] : null;
  }

  left(who, granted = []) {
    return (this.people.get(who)?.wants ?? []).filter((w) => !granted.includes(w.id) && (!w.needs || granted.includes(w.needs)));
  }

  wants(who, granted = [], day = 1, place = null, afloat = false) {
    const left = this.left(who, granted).filter((w) => !afloat || !['company', 'raised', 'looks', 'held', 'blown'].includes(w.kind)), first = this.dayOf(day)?.wants[who], { place: home } = this.people.get(who) ?? {}, here = place && place !== home ? left.find((w) => w.place === place && w.kind !== 'sailed') : null, back = place && place !== home ? left.find((w) => w.kind === 'back') : null;
    return here ?? back ?? left.find((w) => w.id === first) ?? left[0] ?? null;
  }

  called(id) {
    const [, does, thing] = /^(see|fetch|ask|watch) ([a-z]+)$/.exec(id) ?? [];
    if (does && this.errands) return goalCalled(this, { does, thing });
    return this.places.get(id)?.name ?? this.people.get(id)?.name ?? Called[id] ?? id;
  }

  knows(id) {
    return id === '' || Object.hasOwn(Called, id) || this.places.has(id) || this.people.has(id);
  }
}
