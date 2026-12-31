// What a mind may know: the places (places.json, one entry each: how it looks from the sea, the way there, what can be done there, who lives there), the people (standins.json until 652's are joined) and the storyteller's days (story.json), checked against one another once and asked for by name. A new place is an entry in the list and nothing more. No browser, no server.
export const Works = { mast: 'raised', line: 'hung', fire: 'blown', saw: 'sawn' }, Kinds = ['taken', 'raised', 'hung', 'company', 'sea'], SeaThings = ['coconut', 'driftwood'], Most = 12;
export const Called = { you: 'the player', mast: 'the long mast', line: 'the lantern line', lantern: 'a lantern', fire: 'the small furnace', glass: 'a float of glass', saw: 'the long saw', slab: 'a slab of salt', coconut: 'a coconut', driftwood: 'a piece of driftwood', raft: 'the raft', oar: 'the steering oar', oars: 'the oars', dock: 'the dock', sea: 'the sea', seat: 'the place beside them', away: 'away from the player', here: 'here' };

export class World {
  constructor({ places, people, story = [] }) {
    Object.assign(this, { places: new Map(places.map((p) => [p.key, p])), people: new Map(people.map((p) => [p.id, p])), story });
    for (const p of people) for (const w of p.wants) if (!this.grants(w)) throw new Error(`${p.id} wants ${w.id}, which the game cannot give`);
    for (const day of story) for (const [who, want] of Object.entries(day.wants)) if (!this.wantOf(who, want)) throw new Error(`day ${day.day}: ${who} has no want ${want}`);
  }

  sails(key) {
    return this.places.get(key)?.reach === 'sails';
  }

  grants({ kind, place, thing }) {
    if (!Kinds.includes(kind) || !this.sails(place)) return false;
    if (kind === 'raised' || kind === 'hung') return this.places.get(place).does.some((d) => Works[d] === kind);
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

  wants(who, granted = [], day = 1) {
    const own = this.people.get(who)?.wants ?? [], left = own.filter((w) => !granted.includes(w.id)), first = this.dayOf(day)?.wants[who];
    return left.find((w) => w.id === first) ?? left[0] ?? null;
  }

  called(id) {
    return this.places.get(id)?.name ?? this.people.get(id)?.name ?? Called[id] ?? id;
  }

  knows(id) {
    return id === '' || Object.hasOwn(Called, id) || this.places.has(id) || this.people.has(id);
  }
}
