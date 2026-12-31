// What somebody would do next, as they said it at the end of the crossing: a face and a few words. told() sends them to whoever makes the game when the room's server hears (asked() says so, whether a mind stands behind the people there, and whether worlds are kept, null if it could not be asked), and says whether they arrived; where nobody hears they are kept on this device alone, as before. Which version of the game it was goes with them; no name, no party and no address do. leaves() sends a message that must arrive while the page goes away.
const Kept = 'told', Most = 20, Long = 300;

export async function asked(base) {
  try {
    const r = await fetch(`${base}heard`, { cache: 'no-store', signal: AbortSignal.timeout(6000) }), said = r.ok ? await r.json() : {};
    return { hears: said.hears === true, minds: said.minds === true, worlds: said.worlds === true };
  } catch {
    return { hears: false, minds: false, worlds: null };
  }
}

export const hearing = async (base) => (await asked(base)).hears;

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
