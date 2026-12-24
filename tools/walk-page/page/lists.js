// The page's small lists by place or by people (what is heard, what is said, whose letters), each kind in one file that is asked for once: joined by tools/walk-page/lists.mjs.
const kept = new Map();

export async function listed(kind, key) {
  if (!kept.has(kind)) kept.set(kind, fetch(`${kind}s.json`).then((r) => (r.ok ? r.json() : {})));
  return (await kept.get(kind))[key] ?? null;
}
