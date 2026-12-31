// The reefs that lie across the ways out from home: a row of pale places in the open sea with breakers over them and one dark gap to sail through, the same for everybody and always where they are. Over one of them she scrapes and is slow until she is past (Afloat's OverReefs); nothing breaks. Pure sums: where they lie, how far off the nearest is, and which way its gap is.
export const Round = 8, Apart = 9, Row = 5, Gap = 13, Clear = 10, SeenFrom = 260, ReadiedFrom = 420;
const Offs = { 'the-cay': { off: 410, gap: -Gap }, 'cap-landing': { off: 330, gap: Gap }, 'cone-landing': { off: 330, gap: -Gap }, 'salt-quarter': { off: 330, gap: Gap } };

export function reefTo(key, home, to) {
  const { off, gap } = Offs[key], far = Math.hypot(to[0] - home[0], to[1] - home[1]), [a, b] = [0, 1].map((k) => (to[k] - home[k]) / far), put = (across, along = 0) => [home[0] + a * (off + along) + b * across, home[1] + b * (off + along) - a * across], all = [];
  for (let k = -Row; k <= Row; k++) if (Math.abs(k * Apart - gap) >= Clear) all.push([...put(k * Apart, 3 * Math.sin(k * 2.4)), Round - 1.5 * Math.abs(Math.sin(k * 1.7))]);
  return { key, at: put(0), gap: put(gap), all };
}

export const reefsOf = (ends, home) => Object.keys(Offs).filter((key) => ends[key]).map((key) => reefTo(key, home, ends[key]));

export const nearest = (reefs, [x, z]) => reefs.map((r) => ({ r, far: Math.hypot(r.at[0] - x, r.at[1] - z) })).sort((a, b) => a.far - b.far)[0] ?? null;

export const over = ({ all }, [x, z]) => all.some(([a, b, round]) => Math.hypot(a - x, b - z) < round);
