const Kept = 'told', Most = 20, Long = 300;

export async function hearing(base) {
  try {
    const r = await fetch(`${base}heard`, { cache: 'no-store' });
    return r.ok && (await r.json()).hears === true;
  } catch {
    return false;
  }
}

export async function told(said, base = null) {
  const own = { face: said.face?.toLowerCase() ?? null, words: Array.from(String(said.words ?? '')).slice(0, Long).join(''), where: said.where ?? null, after: said.after ?? null, minutes: said.minutes ?? null, people: said.people ?? 1, phone: said.phone === true, version: said.version || null };
  if (base === null) return keeps(own);
  try {
    return (await fetch(`${base}heard`, { method: 'POST', body: JSON.stringify({ t: 'told', ...own }), signal: AbortSignal.timeout(8000) })).ok;
  } catch {
    return false;
  }
}

export function leaves(message, base) {
  const body = JSON.stringify({ t: 'went', ...message });
  if (!navigator.sendBeacon?.(`${base}heard`, body)) fetch(`${base}heard`, { method: 'POST', body, keepalive: true }).catch(() => {});
}

function keeps(own) {
  try {
    localStorage.setItem(Kept, JSON.stringify([...kept(), { ...own, at: new Date().toISOString() }].slice(-Most)));
    return true;
  } catch {
    return false;
  }
}

export function kept() {
  try {
    const all = JSON.parse(localStorage.getItem(Kept) ?? '[]');
    return Array.isArray(all) ? all : [];
  } catch {
    return [];
  }
}
