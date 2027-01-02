// What the game's people have learnt of one player, as it lies in that player's own entry of the kept world: how they stand with each (regard), what they did, counted (stats), their day, short notes of talks, and a few small marks of what has been said to them already. Here each is only taken apart into small numbers and words of a known shape, with its size capped, and what is not sound is left out; what it means is worked out elsewhere (../minds/regard.js, notes.js; standing.mjs). It has nothing of the minds in it, so that a world can be read without them.
const isPlain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v), who = (k) => /^[a-z]{1,15}$/.test(k), when = (v) => Number.isSafeInteger(v) && v >= 0, count = (v) => (Number.isSafeInteger(v) && v > 0 ? Math.min(v, 1e6) : 0), small = (v) => Number.isFinite(v) && Math.abs(v) <= 10, word = (v, long = 24) => typeof v === 'string' && v.length <= long && /^[a-z][a-z ]*$|^$/.test(v), key = (v) => typeof v === 'string' && /^[a-z0-9 ]{1,48}$/.test(v);
const People = 12, Note = 140;
const byWho = (v, of) => (isPlain(v) ? Object.fromEntries(Object.entries(v).filter(([k]) => who(k)).map(([k, x]) => [k, of(x)]).filter(([, x]) => x !== null).slice(0, People)) : {});
const rated = (v) => Array.isArray(v) && v.length >= 3 && small(v[0]) && small(v[1]) && when(v[2]);

export const regardOf = (v) => byWho(v, (e) => {
  const tone = rated(e?.tone) ? { tone: e.tone.slice(0, 3) } : {}, company = rated(e?.company) && /^[0-9a-f]{20}$/.test(e.company[3]) ? { company: e.company.slice(0, 4) } : {};
  return tone.tone || company.company ? { ...tone, ...company } : null;
});
export function statsOf(v) {
  const s = isPlain(v) ? v : {}, out = Object.fromEntries(['back', 'wishes', 'gifts', 'rescues', 'falls', 'told', 'heard', 'teases', 'newAt'].map((k) => [k, k === 'newAt' ? (when(s[k]) ? s[k] : 0) : count(s[k])]).filter(([, n]) => n)), places = Array.isArray(s.places) ? [...new Set(s.places.filter((p) => word(p) && p))].slice(0, 16) : [], talks = byWho(s.talks, (n) => count(n) || null), did = Array.isArray(s.did) ? [...new Set(s.did.filter((p) => word(p) && p))].slice(0, 8) : [], words = Array.isArray(s.words) && s.words.length === 2 ? s.words.map(count) : [0, 0];
  return { ...out, ...(places.length ? { places } : {}), ...(did.length ? { did } : {}), ...(Object.keys(talks).length ? { talks } : {}), ...(words[0] ? { words } : {}) };
}
export function dayOf(v) {
  if (!isPlain(v)) return null;
  const rows = (Array.isArray(v.rows) ? v.rows : []).filter((r) => Array.isArray(r) && r.length === 4 && word(r[0]) && word(r[1]) && count(r[2]) && when(r[3])).slice(-12), keys = new Set(rows.map(([what, thing]) => `${what} ${thing}`.trim()));
  return { at: when(v.at) ? v.at : 0, rows, used: isPlain(v.used) ? Object.fromEntries(Object.entries(v.used).filter(([k, by]) => keys.has(k) && Array.isArray(by)).map(([k, by]) => [k, by.filter((x) => typeof x === 'string' && who(x)).slice(0, People)])) : {} };
}
export const notesOf = (v) => byWho(v, (o) => {
  const all = Array.isArray(o?.all) ? o.all.filter((n) => Array.isArray(n) && typeof n[0] === 'string' && n[0].length <= Note && /^They [A-Za-z0-9 .,;:'"!?()-]*$/.test(n[0]) && when(n[1])).map((n) => n.slice(0, 2)).slice(-3) : [];
  return all.length || count(o?.more) ? { all, more: count(o?.more) } : null;
});
export function marksOf(v) {
  const m = isPlain(v) ? v : {}, own = byWho(m.own, (k) => (Array.isArray(k) ? k.filter(key).slice(-6) : null)), laughs = byWho(m.laughs, (k) => (Array.isArray(k) ? k.map(count).slice(0, 4) : null)), jokes = byWho(m.jokes, (n) => count(n) || null), wore = byWho(m.wore, (o) => (Array.isArray(o) && key(o[0]) && when(o[1]) ? o.slice(0, 2) : null)), news = Array.isArray(m.news) ? m.news.filter((k) => key(k)).slice(-48) : [], h = m.hint, hint = isPlain(h) && word(h.id) && [0, 1, 2, 3].includes(h.step) && when(h.at) ? { id: h.id, step: h.step, at: h.at, ...(typeof h.by === 'string' && who(h.by) ? { by: h.by } : {}) } : null;
  return Object.fromEntries(Object.entries({ own, laughs, jokes, wore, news, hint }).filter(([, x]) => x && Object.keys(x).length));
}

export const newsOf = (v) => (Array.isArray(v) ? v.filter((o) => Array.isArray(o) && o.length === 7 && count(o[0]) && word(o[1], 15) && word(o[2], 15) && count(o[3]) && when(o[4]) && /^([0-9a-f]{20})?$/.test(o[5]) && Array.isArray(o[6]) && o[6].length <= 12 && o[6].every((p) => word(p, 15))).slice(-12) : []);
export const learntOf = (v) => ({ regard: regardOf(v.regard), stats: statsOf(v.stats), day: dayOf(v.day), notes: notesOf(v.notes), marks: marksOf(v.marks) });
export const nothing = () => learntOf({});
export const leaner = () => ({ day: null, notes: {}, marks: {} });
