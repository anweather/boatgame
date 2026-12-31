// Two people on one raft over the page's room: whoever took the helm last has the raft and says where she is; the other's page follows it. Each says where they stand and look, the pegs they set, the board in their hand and the way they point. What arrives is believed only if it is a number where a number belongs.
const Every = 1 / 12, fine = (v, a, b) => typeof v === 'number' && v >= a && v <= b, all = (list, count, most) => Array.isArray(list) && list.length === count && list.every((v) => fine(v, -most, most)), short = (v) => Math.round(v * 1000) / 1000;

export class Aboard {
  constructor(room, says) {
    Object.assign(this, { room, says, joined: Date.now(), took: 0, since: 0, other: null, points: 0 });
    this.stop = room.onPeers(({ peers }) => this.hears(peers));
  }

  hears(peers) {
    const them = peers.filter((p) => !p.sameTab && p.presence?.way === 1 && fine(p.presence.joined, 0, 1e15) && fine(p.presence.took, 0, 1e15)).sort((a, b) => a.presence.joined - b.presence.joined || (a.peer < b.peer ? -1 : 1))[0];
    if (!them) { this.other = null; return; }
    const s = them.presence;
    if (!all(s.body, 4, 1e4) || !all(s.raft, 8, 1e7)) return;
    const list = (v, most) => (Array.isArray(v) ? v.slice(0, most).filter((d) => fine(d, -360, 360)) : []), was = this.other;
    this.other = { peer: them.peer, joined: s.joined, took: s.took, body: s.body, stands: was?.stands ?? s.body.slice(0, 2), raft: s.raft, pegs: list(s.pegs, 6), notches: list(s.notches, 1), cut: fine(s.cut, 0, 1e15) ? s.cut : 0, board: fine(s.board, -360, 360) ? s.board : null, points: s.points === 1 };
  }

  get follows() {
    const o = this.other;
    return !!o && (o.took > this.took || (o.took === this.took && o.joined < this.joined));
  }

  takes() { this.took = Date.now(); }

  step(dt) {
    const o = this.other;
    this.points = Math.max(0, this.points - dt);
    if (o) o.stands = o.stands.map((v, i) => v + (o.body[i] - v) * Math.min(1, dt * 7));
    this.since += dt;
    if (this.since < Every) return;
    this.since = 0;
    const s = this.says();
    this.room.presence({ way: 1, joined: this.joined, took: this.took, body: s.body.map(short), raft: s.raft.map(short), pegs: s.pegs.map(short), notches: s.notches.map(short), cut: s.cut, board: s.board === null ? null : short(s.board), points: this.points > 0 ? 1 : 0 }).catch(() => {});
  }
}
