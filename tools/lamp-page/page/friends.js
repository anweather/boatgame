// The other raft over the page's room: where it is, whether it rows, and the last turns of its lid with the moments they were made. The two pages have no shared clock, so each keeps the least it has seen the other's clock behind its own, and the winks are laid on that. What arrives is believed only if it is a number where a number belongs.
const Every = 1 / 15, fine = (v, a, b) => typeof v === 'number' && v >= a && v <= b, short = (v) => Math.round(v * 1000) / 1000;

export class Together {
  constructor(room, game) {
    Object.assign(this, { room, g: game, since: 0, behind: Infinity, joined: Date.now(), last: -Infinity, side: null, sent: 0, bytes: 0 });
    this.stop = room.onPeers(({ peers }) => this.hears(peers));
  }

  hears(peers) {
    const g = this.g, o = g.other, me = peers.find((p) => p.sameTab)?.peer ?? '', them = peers.filter((p) => !p.sameTab && p.presence?.lamp === 1).sort((a, b) => a.presence.joined - b.presence.joined || (a.peer < b.peer ? -1 : 1))[0];
    if (!them) {
      o.here = false;
      return;
    }
    const s = them.presence;
    if (!Array.isArray(s.body) || s.body.length !== 5 || !s.body.every((v) => fine(v, -1e5, 1e5)) || !fine(s.now, 0, 1e6)) return;
    if (this.side === null && fine(s.joined, 0, 1e15)) this.takes(s.joined < this.joined || (s.joined === this.joined && them.peer < me) ? 1 : 0);
    if (this.peer !== them.peer) Object.assign(this, { peer: them.peer, behind: Infinity, last: -Infinity });
    this.behind = Math.min(this.behind, g.now - s.now);
    const [x, z, yaw, rows, rests] = s.body, first = !o.here;
    Object.assign(o, { at: first ? [x, z] : o.at, to: [x, z], yaw, rows: rows > 0, here: true });
    for (const t of Array.isArray(s.turns) ? s.turns.slice(-12) : []) if (Array.isArray(t) && fine(t[0], 0, 1e6) && t[0] > this.last) {
      this.last = t[0];
      if (!first) o.line.Hear(t[0] + this.behind, t[1] === 1, g.now);
    }
    o.line.Rests(rests === 1, g.now);
  }

  takes(side) {
    this.side = side;
    this.g.sits(side);
  }

  step(dt) {
    const o = this.g.other;
    if (o.here && o.to) o.at = o.at.map((v, i) => v + (o.to[i] - v) * Math.min(1, dt * 6));
    this.since += dt;
    if (this.since < Every) return;
    this.since = 0;
    const g = this.g, says = { lamp: 1, joined: this.joined, now: short(g.now), body: [short(g.at[0]), short(g.at[1]), short(g.yaw % 6.2832), g.rowing > 0.5 ? 1 : 0, g.lid.up ? 1 : 0], turns: g.turns };
    this.sent++;
    this.bytes = JSON.stringify(says).length;
    this.room.presence(says).catch(() => {});
  }
}
