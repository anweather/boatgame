// What lies about at home and where it went: what each tide leaves on the shore (from the world's code and the tide's number, so it is the same for everybody and after every new start, and never by chance) and, over it, one list of what was taken up, by whom it was sent for, and where it is now: in hand, put down somewhere, or given. Whoever says, draws, fetches or judges a piece asks here (piecesOf). Its data is `tide` in errands.json. No clock, no browser, no server.
export const Tide = 6 * 3600e3, Day = 24 * 3600e3, MostFetched = 24, States = ['held', 'lies', 'given'];

const mixed = (text) => {
  let h = 2166136261;
  for (let i = 0; i < text.length; i++) h = Math.imul(h ^ text.charCodeAt(i), 16777619);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return (h ^ (h >>> 16)) >>> 0;
};

export const tideOf = (now) => Math.floor(now / Tide), ageOf = (now) => (now % Tide < 3600e3 ? 'fresh' : now % Tide > Tide - 3600e3 ? 'old' : '');

export function laidBy(code, tide, laid) {
  return Object.entries(laid).flatMap(([thing, { many, lies }]) => {
    const seed = mixed(`${code} ${tide} ${thing}`), first = (seed >>> 8) % lies.length, left = lies.map((_, i) => lies[(first + i * 5) % lies.length]);
    return left.slice(0, many[seed % many.length]).map(([spot, x, z], i) => ({ id: `${tide} ${thing} ${i}`, thing, spot, at: [x, z] }));
  });
}

export function piecesOf({ code, fetched = [] }, now, data) {
  const gone = new Map(fetched.map((f) => [f.id, f]));
  return [...laidBy(code, tideOf(now), data.tide).filter((p) => !gone.has(p.id)), ...fetched.filter((f) => f.is === 'lies' && now - f.since < Day).map(({ id, thing, spot, at }) => ({ id, thing, spot, at }))];
}

export const liesAt = (world, spot, thing, now, data) => piecesOf(world, now, data).filter((p) => p.spot === spot && p.thing === thing);

export function moved(fetched, piece, { is, spot = '', at = null, by = '' }, now) {
  const was = fetched.find((f) => f.id === piece.id), row = { id: piece.id, thing: piece.thing, by: was?.by || by, is, spot, at, since: now };
  return [...fetched.filter((f) => f !== was && (f.is === 'held' || now - f.since < Day)), row].slice(-MostFetched);
}

const isSpot = (v) => v === null || (Array.isArray(v) && v.length === 2 && v.every((n) => Number.isFinite(n) && Math.abs(n) < 1e5));
export const fetchedOf = (v) => (Array.isArray(v) ? v.filter((f) => f && typeof f === 'object' && /^\d{1,9} [a-z]{1,15} \d$/.test(f.id) && /^[a-z]{1,15}$/.test(f.thing) && /^[0-9a-f]{0,20}$/.test(f.by) && States.includes(f.is) && /^[a-z]{0,15}$/.test(f.spot) && isSpot(f.at) && Number.isSafeInteger(f.since) && f.since >= 0).map(({ id, thing, by, is, spot, at, since }) => ({ id, thing, by, is, spot, at, since })).slice(-MostFetched) : []);
