// How often one of a crowd hears another: whoever is with the same raft (but for two who both stand ashore) or right beside one, at every word; the rest of those in sight a few times a second; whoever is in another place or far over the sea once a second. It reads of a page's word only where somebody is: which place, which raft, and the spot. Who are the nearest is worked out anew twice a second for each who listens, and at once for all when somebody steps aboard, ashore or into the water: who has the oar is settled in those moments. No socket in it and no clock of its own.
export const Beside = 25, InSight = 90, OverSea = 400, Nearest = 5, Anew = 500, Often = { beside: 0, inSight: 200, there: 400, away: 1000 };

const number = (v) => typeof v === 'number' && Number.isFinite(v), At = 1, Mixed = 40;

export function whereIn(s) {
  if (!s || typeof s !== 'object') return null;
  const place = typeof s.place === 'string' ? s.place : '', raft = Number.isInteger(s.raft) ? s.raft : 0, her = raft && Array.isArray(s.her) && number(s.her[At]) && number(s.her[At + 2]) ? [s.her[At] / 1000, s.her[At + 2] / 1000] : null;
  if (Array.isArray(s.aboard)) return { place, raft, how: 'raft', her, at: null };
  if (Array.isArray(s.swims) && number(s.swims[0]) && number(s.swims[1])) return { place, raft: s.by ? raft : 0, owns: raft, how: 'sea', her, at: [s.swims[0] / 100, s.swims[1] / 100] };
  return Array.isArray(s.at) && number(s.at[0]) && number(s.at[2]) ? { place, raft: 0, owns: raft, how: 'land', her, at: [s.at[0], s.at[2]] } : null;
}

const idOf = (w) => w.raft || w.owns || 0;

export const movedOn = (was, is) => !was || !is || was.place !== is.place || was.how !== is.how || idOf(was) !== idOf(is);

export function farOf(a, b, rafts) {
  if (!a || !b) return 0;
  if (idOf(a) && idOf(a) === idOf(b) && !(a.how === 'land' && b.how === 'land')) return 0;
  const spot = (w) => (w.how === 'raft' ? rafts.get(w.raft) : w.at), land = (w) => w.how === 'land', p = spot(a), q = spot(b);
  if (land(a) && land(b)) return a.place === b.place ? Math.hypot(p[0] - q[0], p[1] - q[1]) : Infinity;
  if (land(a) || land(b)) return a.place === b.place ? Mixed : Infinity;
  return p && q ? Math.hypot(p[0] - q[0], p[1] - q[1]) : Mixed;
}

export function oftenOf(far, before, isSea) {
  if (far <= 0 || (far < Beside && before < Nearest)) return Often.beside;
  if (far < InSight) return Often.inSight;
  return far < (isSea ? OverSea : Infinity) ? Often.there : Often.away;
}

export function gapsFor(own, others, rafts) {
  const gaps = new Map();
  others.map((o) => ({ o, far: farOf(own.where, o.where, rafts) })).sort((a, b) => a.far - b.far).forEach(({ o, far }, i) => gaps.set(o.peer, oftenOf(far, i, own.where?.how !== 'land')));
  return gaps;
}
