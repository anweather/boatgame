// The people of the loop's world (K04, B32, S02, X04): each settlement's people from the seed by its kind, their jobs and where each is at every hour, and the story's move: a great storm strips home and the ship carries the village to a new island, chosen by water, landings, room, no hunters, how far it is and how many trips the people and their stores take.
import * as R from './rules.js';

export const Sizes = { 'the village': [36, 48], 'a small village': [14, 24], 'a farmstead and its fields': [4, 8], "a hermit's hut": [1, 1], city: [600, 1500], great: [150, 400] };

export const Jobs = [
  { id: 'fisher', share: 0.25, work: 'the dock', from: 5, to: 13 },
  { id: 'grower', share: 0.2, work: 'the fields', from: 7, to: 16 },
  { id: 'weaver', share: 0.1, work: 'the loft', from: 8, to: 17 },
  { id: 'boatwright', share: 0.08, work: 'the beach', from: 7, to: 17 },
  { id: 'gatherer', share: 0.12, work: 'the woods', from: 8, to: 15 },
  { id: 'cook', share: 0.08, work: 'the fire', from: 10, to: 20 },
  { id: 'elder', share: 0.07, work: 'the fire', from: 9, to: 21 },
  { id: 'child', share: 0.1, work: 'the shore', from: 8, to: 18 },
];

export function sizeOf(isl) {
  const site = isl.sites.find(s => s.kind === 'Settlement');
  const [lo, hi] = isl.city ? Sizes.city : site?.t === 'Great' ? Sizes.great : Sizes[site?.n] ?? [1, 3];
  return lo + Math.floor(R.unit(isl.key, 41) * (hi - lo + 1));
}

export function peopleOf(isl) {
  const n = sizeOf(isl);
  const out = [];
  for (let k = 0; k < n; k++) {
    let x = R.unit(isl.key, k, 42), job = Jobs[Jobs.length - 1];
    for (const j of Jobs) { if ((x -= j.share) < 0) { job = j; break; } }
    if (n === 1) job = Jobs.find(j => j.id === 'gatherer');
    const shift = Math.floor(R.unit(isl.key, k, 43) * 3) - 1;
    out.push({ name: R.nameFor(isl.key * 131 + k), job: job.id, work: job.work, from: job.from + shift, to: job.to + shift });
  }
  return out;
}

export function whereAt(p, hour) {
  if (hour >= p.from && hour < p.to) return p.work;
  if (hour >= 18 && hour < 21) return 'the fire';
  return 'home';
}

export const Move = { most: 60000, perTrip: 20, minutesAboard: 4, storesKg: 25 };

export function newHomes(s) {
  const w = s.w, home = w.islands[w.home];
  const out = [];
  for (const isl of w.islands) {
    if (isl.id === w.home || isl.settled || isl.city) continue;
    const d = R.metres(w, home, isl);
    if (d > Move.most || !isl.water || isl.landings < 2 || isl.reach < home.reach || R.dangers(isl).length) continue;
    out.push({ isl, km: d / 1000 });
  }
  return out.sort((a, b) => a.km - b.km);
}

export function moveVillage(s, to) {
  const w = s.w, home = w.islands[w.home];
  const people = peopleOf(home).length;
  const kg = people * Move.storesKg;
  const trips = Math.max(Math.ceil(people / Move.perTrip), Math.ceil(kg / R.Boats.ship.kg));
  const gap = Math.max(200, R.metres(w, home, to) - home.shore - to.shore);
  const leg = gap / R.Boats.ship.speed / 60 / R.Pace.peg;
  const minutes = trips * (2 * leg + 2 * Move.minutesAboard) - leg;
  return { people, trips, legMinutes: leg, minutes };
}
