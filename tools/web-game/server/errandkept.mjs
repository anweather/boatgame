// What of the errands lies in a kept world, taken apart when it is read from the disk: the one that is under way, what was fetched and where it is, what is still to be told and to whom, and when a raft last came in. What is not sound is left out. It is apart from errands.mjs so that a world can be read and a party played with nothing of the errands' keeper in it.
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('errand.js', d)))), part = (f) => import(new URL(f, home).href);
const [{ errandOf, taleIn }, { fetchedOf }] = await Promise.all(['errand.js', 'lies.js'].map(part));
export const Town = 'home-village';
const isPlain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v), when = (v) => Number.isSafeInteger(v) && v >= 0;

export function errandsIn(raw) {
  const tales = isPlain(raw.tales) ? Object.entries(raw.tales).map(([k, t]) => [k, taleIn(t), t?.laid === true]).filter(([k, t]) => /^[0-9a-f]{20}$/.test(k) && t).slice(-24).map(([k, t, laid]) => [k, { ...t, ...(laid ? { laid } : {}) }]) : [];
  return { errand: errandOf(raw.errand), fetched: fetchedOf(raw.fetched), tales: Object.fromEntries(tales), outings: when(raw.outings) ? raw.outings : 0, came: when(raw.came) ? raw.came : 0, rests: null };
}
