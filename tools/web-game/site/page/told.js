// What somebody would do next, as they said it at the end of the crossing: a face and a few words, kept on this phone alone. told() is where a server will take them from later; nothing leaves the page here.
const Kept = 'told', Most = 20;

export function told(said) {
  const all = kept();
  all.push({ face: said.face ?? null, words: String(said.words ?? '').slice(0, 600), minutes: said.minutes ?? null, party: said.party ?? 1, at: new Date().toISOString() });
  try {
    localStorage.setItem(Kept, JSON.stringify(all.slice(-Most)));
  } catch {
    return false;
  }
  return true;
}

export function kept() {
  try {
    const all = JSON.parse(localStorage.getItem(Kept) ?? '[]');
    return Array.isArray(all) ? all : [];
  } catch {
    return [];
  }
}
