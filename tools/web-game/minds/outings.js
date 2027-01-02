// Keeps the errands of a world: one at a time for whoever goes on them. It begins one, lets the clock end its steps, calls it back, and when it is over leaves a tale for whoever sent them, and for nobody else. A world is any object with `code`, and here `errand`, `fetched`, `tales` and `outings` (how many there were) are laid in it; what else is so (who is there, what somebody wants, whether a raft came in) is asked of `is`, given with each call. The server does this for everybody, a page that has no server for itself. No clock of its own, no browser, no server.
import { begun, callsBack, changes, goesOn, MostFilled, planFor, taleOf, Ways, whereIs, wrongWith } from './errand.js';
import { ageOf, liesAt, moved, piecesOf } from './lies.js';

export const Keeps = 24 * 3600e3, Waits = 120e3, MostTales = 24, ByTheSeat = [1322.3, 869.9];

export class Outings {
  constructor(data) {
    this.ways = new Ways(data);
    this.data = data;
  }

  how(world, is, now) {
    const { data } = this, e = () => world.errand, held = () => world.fetched.filter((f) => f.is === 'held'), puts = (f, where, at) => (world.fetched = moved(world.fetched, f, where, at));
    return {
      things: data.things, isHere: is.isHere, isThere: is.isThere, wants: is.wants, cameIn: is.cameIn,
      sees: (key, at) => {
        const who = this.ways.spots.get(key)?.who, isBare = !Object.keys(data.things).some((t) => liesAt(world, key, t, at, data).length), out = [...(who && is.isHere(who) ? [[who, 1]] : []), ...Object.keys(data.things).map((t) => [t, liesAt(world, key, t, at, data).length]).filter(([, n]) => n), ...data.sights.filter((s) => s.at.includes(key) && (isBare || !s.bare) && (s.when !== 'lit' || is.lit > 0)).map((s) => [s.key, s.when === 'lit' ? Math.min(99, is.lit) : 1])];
        return out.length ? out : [['nothing', 1]];
      },
      takes: (thing, spot, most, at) => {
        const all = liesAt(world, spot, thing, at, data).slice(0, most);
        for (const p of all) puts(p, { is: 'held', by: e().by }, at);
        return all.length;
      },
      puts: ({ spot = '', to = '' }, at, many = Infinity) => {
        for (const f of held().slice(0, many)) puts(f, to ? { is: 'given', spot: to } : { is: 'lies', spot, at: ByTheSeat }, at);
      },
      loses: (spot, at, when) => puts(held()[0], { is: 'lies', spot, at }, when),
      where: (thing, at, eyes, from) => piecesOf(world, at, data).filter((p) => p.thing === thing && eyes.includes(p.spot) && data.tide[thing].lies.some(([s]) => s === p.spot)).map((p) => p.spot).sort((a, b) => this.ways.long(from, this.ways.at.get(a)) - this.ways.long(from, this.ways.at.get(b)))[0] ?? null,
    };
  }

  begins(world, { who, by, goal, steps = null, gives = 'time', halves = false, odd = false, soft = false, wish = '', start }, now) {
    if (world.errand) return null;
    const from = this.ways.nearestWay(start).off < 14 ? start : this.ways.at.get('seat'), minded = !!steps && !halves && !wrongWith(steps, this.ways, { most: MostFilled }), n = (world.outings ?? 0) + 1;
    world.fetched ??= [];
    this.settles(world, now, by);
    Object.assign(world, { outings: n, errand: begun({ n, who, by, goal, steps: minded ? steps : planFor({ ...goal, halves }, this.ways, from), gives, halves, odd, soft, wish, minded, start: from }, now) });
    return world.errand;
  }

  looks(world, is, now) {
    if (world.tales) this.settles(world, now);
    if (world.errand?.begun > now + Waits) world.errand = null;
    if (!world.errand) return [];
    const e = world.errand, how = this.how(world, is, now), says = goesOn(e, now, this.ways, how);
    if (e.is !== 'back') return says;
    const tale = taleOf(e, ageOf(e.ended));
    if (e.holds && !is.isThere()) how.puts({ spot: 'seat' }, e.ended), (tale.laid = true);
    world.tales = Object.fromEntries([...Object.entries(world.tales ?? {}).filter(([k]) => k !== e.by), [e.by, tale]].slice(-MostTales));
    Object.assign(world, { errand: null, rests: e.steps.at(-1)?.to ?? e.start });
    return says;
  }

  settles(world, now, by = null) {
    for (const [k, t] of Object.entries(world.tales ?? {})) {
      if (t.has && !t.laid && (k === by || now - t.ended > Waits)) this.laysDown(world, k, now);
      if (now - t.ended > Keeps || k === by) delete world.tales[k];
    }
  }

  laysDown(world, by, now) {
    for (const f of world.fetched.filter((o) => o.is === 'held' && o.by === by)) world.fetched = moved(world.fetched, f, { is: 'lies', spot: 'seat', at: ByTheSeat }, now);
    world.tales[by].laid = true;
  }

  isTold(world, by, n, gave, now) {
    const t = world.tales?.[by];
    if (t?.n !== n) return false;
    const own = (fits) => world.fetched.filter((f) => f.by === by && f.thing === t.has?.[0] && fits(f)).at(-1), piece = gave ? (own((f) => f.is === 'held') ?? own((f) => f.is === 'lies' && f.spot === 'seat')) : null;
    if (piece) world.fetched = moved(world.fetched, piece, { is: 'given', spot: 'you' }, now);
    if (!gave && t.has && !t.laid) this.laysDown(world, by, now);
    delete world.tales[by];
    return true;
  }

  back(world, by, now) {
    return !!world.errand && world.errand.by === by && callsBack(world.errand, now, this.ways);
  }

  turns(world, n, steps, gives) {
    const e = world.errand, { length } = e?.steps ?? [], since = length ? (e.steps.at(-1).done - e.begun) / 1000 : 0;
    return e?.n === n && !wrongWith(steps, this.ways, { at: e.steps.at(-1)?.at, holds: e.holds?.thing ?? null, told: !!e.told, since, most: MostFilled }) && changes(e, steps, gives);
  }

  where(world, now) {
    return world.errand && whereIs(world.errand, now, this.ways);
  }
}

export function seenOf({ errand: e, fetched = [] }, by) {
  if (!e) return null;
  const { n, who, goal, odd, soft, steps, start, begun: at, is, why, holds } = e;
  return { n, who, goal, odd, soft, start, begun: at, steps: steps.slice(-1), nth: steps.length, is, why, holds, mine: e.by === by };
}
