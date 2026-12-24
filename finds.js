// What there is to look for in a town: five small carved birds (facts.birds), found by coming near, their five outlines in a corner of the screen filling for everybody who is there together; and the name of a house, said for two seconds as one goes in at its door.
const Near = 1.15, Says = 2200, Outline = 'M2 13c4 1 5-1 7-4 2-3 5-5 8-4 1-2 5-2 5 1l3 1-3 1c0 6-4 9-9 9-4 0-8-1-11-4z';

export class Finds {
  constructor(under, name) {
    this.under = under;
    this.name = name;
  }

  take(town, solid, was) {
    Object.assign(this, { town, solid, birds: town.facts.birds ?? [], had: was, now: 0, asked: 0, inside: null });
    this.whole = (1 << this.birds.length) - 1;
    this.under.replaceChildren(...this.birds.map(() => {
      const s = document.createElementNS('http://www.w3.org/2000/svg', 'svg'), p = document.createElementNS('http://www.w3.org/2000/svg', 'path');
      s.setAttribute('viewBox', '0 0 28 20');
      p.setAttribute('d', Outline);
      s.append(p);
      return s;
    }));
    this.shows();
    this.houses = [];
    const rooms = new Map();
    for (const r of town.facts.rooms) rooms.set(r.building, [...(rooms.get(r.building) ?? []), r]);
    town.facts.names.forEach((n) => this.houses.push({ name: n.name, at: n.at, rooms: [] }));
    for (const list of rooms.values()) {
      const a = list[0].at, near = this.houses.filter((h) => !h.rooms.length).sort((p, q) => Math.hypot(p.at[0] - a[0], p.at[2] - a[2]) - Math.hypot(q.at[0] - a[0], q.at[2] - a[2]))[0];
      if (near) near.rooms = list;
    }
  }

  shows() {
    [...this.under.children].forEach((s, i) => s.classList.toggle('found', !!((this.had | this.now) & (1 << i))));
    this.under.setAttribute('aria-label', `${[...this.under.children].filter((s) => s.classList.contains('found')).length} of ${this.birds.length} carved birds found`);
  }

  together(mask) {
    return this.adds(mask & this.whole & ~this.now);
  }

  adds(mask) {
    if (!mask) return null;
    const whole = (this.had | this.now) === this.whole, fresh = this.birds.map((_, i) => i).filter((i) => mask & (1 << i));
    this.now |= mask;
    this.shows();
    return { fresh, all: !whole && (this.had | this.now) === this.whole && this.whole > 0 };
  }

  step(at) {
    let mask = 0;
    this.birds.forEach((b, i) => {
      if (!(this.now & (1 << i)) && Math.hypot(b[0] - at[0], b[2] - at[2]) < Near && b[1] - at[1] > -0.6 && b[1] - at[1] < 2.1) mask |= 1 << i;
    });
    return this.adds(mask);
  }

  within(at) {
    for (const h of this.houses) {
      for (const r of h.rooms) {
        const dx = at[0] - r.at[0], dz = at[2] - r.at[2], up = at[1] - r.at[1];
        if (up > -0.4 && up < r.size[1] && Math.abs(dx * r.turn[0] + dz * r.turn[1]) < r.size[0] && Math.abs(dz * r.turn[0] - dx * r.turn[1]) < r.size[2]) return h;
      }
    }
    if (this.town.facts.rooms.length || this.solid.under(at[0], at[2], at[1] + 1.7, at[1] + 7) === Infinity) return null;
    const near = this.houses.map((h) => [Math.hypot(h.at[0] - at[0], h.at[2] - at[2]) + Math.abs(h.at[1] - at[1]) * 0.7, h]).sort((a, b) => a[0] - b[0])[0];
    return near && near[0] < 3.2 ? near[1] : null;
  }

  enters(at, now) {
    if (now - this.asked < 220) return;
    this.asked = now;
    const h = this.within(at);
    if (h && h !== this.inside && h.name) {
      this.name.textContent = h.name[0].toUpperCase() + h.name.slice(1);
      this.name.classList.add('on');
      clearTimeout(this.saying);
      this.saying = setTimeout(() => this.name.classList.remove('on'), Says);
    }
    if (h) this.left = 0;
    else if (this.inside && !(this.left ||= now)) return;
    if (h || now - this.left > 1500) this.inside = h;
  }
}
