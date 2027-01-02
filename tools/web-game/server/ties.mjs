// Who came with whom: two who have sailed on one raft under way for a minute are known together (`Ties`), on the water and ashore after it. It ends when one of them has sailed a minute without the other, when one of them is no longer there, or after some hours. Whoever steps aboard uninvited and is gone again before that is tied to nobody, and so is everybody who only stands in the same place. Nobody is told of it. No socket in it and no clock of its own.
export const Together = { for: 60e3, apart: 60e3, lasts: 3 * 3600e3, each: 1000, moves: 0.4, gap: 5000 };

export class Ties {
  constructor(limits = {}) {
    this.limits = { ...Together, ...limits };
  }

  looks(party, now) {
    const { each, moves, gap } = this.limits, since = now - (party.tiedAt ?? -Infinity);
    if (since < each) return [];
    party.tiedAt = now;
    const were = party.spots ?? new Map(), is = new Map(), dt = Math.min(since, gap);
    for (const s of party.seats.values()) if (s.where?.raft && s.where.her) is.set(s.where.raft, s.where.her);
    party.spots = is;
    const going = new Set([...is].filter(([raft, at]) => were.has(raft) && Math.hypot(at[0] - were.get(raft)[0], at[1] - were.get(raft)[1]) > (moves * dt) / 1000).map(([raft]) => raft)), aboard = [...party.seats.values()].filter((s) => s.crew && s.where?.how === 'raft' && going.has(s.where.raft));
    for (const s of aboard) this.sails(s, aboard.filter((o) => o !== s && o.where.raft === s.where.raft).map((o) => o.crew.id), dt, now);
    return [...party.seats.values()].filter((s) => s.crew && this.looses(s, now));
  }

  looses(seat, now) {
    const were = seat.tiedTo ?? '';
    for (const id of seat.ties?.keys() ?? []) if (seat.ties.get(id).for >= this.limits.for && !this.isTied(seat, id, now)) seat.ties.delete(id);
    seat.tiedTo = [...(seat.ties?.keys() ?? [])].join();
    return seat.tiedTo !== were;
  }

  sails(seat, others, dt, now) {
    seat.ties ??= new Map();
    for (const id of others) {
      const t = seat.ties.get(id) ?? { for: 0, apart: 0, at: now };
      seat.ties.set(id, { for: t.for + dt, apart: 0, at: now });
    }
    for (const [id, t] of seat.ties) {
      if (others.includes(id)) continue;
      t.apart += dt;
      if (t.apart >= this.limits.apart || now - t.at > this.limits.lasts) seat.ties.delete(id);
    }
  }

  isTied(seat, id, now) {
    const t = seat.ties?.get(id);
    return !!t && t.for >= this.limits.for && now - t.at <= this.limits.lasts && [...seat.party.seats.values()].some((s) => s.crew?.id === id);
  }

  matesOf(seat, now) {
    return [...seat.party.seats.values()].filter((s) => s !== seat && s.crew && seat.crew && this.isTied(s, seat.crew.id, now));
  }
}
