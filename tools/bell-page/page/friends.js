// Two to four friends in one round: each says where they are and what their hands hold, one of them (the lowest name in the room) steps the round and says how it stands; if that one leaves, the next goes on from what they last heard. What arrives is believed only if it is a number where a number belongs.
import { Place, vec } from './game.js';

const Most = 4, Every = 1 / 15, fine = (v, a = -100, b = 100) => typeof v === 'number' && v >= a && v <= b, short = (v) => Math.round(v * 1000) / 1000;

export class Together {
  constructor(room, game) {
    Object.assign(this, { room, g: game, peers: new Map(), since: 0, did: new Map(), told: 0 });
    this.stop = room.onPeers(({ peers }) => this.hears(peers));
    this.me = room.peers().find((p) => p.sameTab)?.peer;
  }

  idOf(peer) {
    let h = 7;
    for (const c of peer) h = (h * 31 + c.charCodeAt(0)) % 9973;
    return 100 + h;
  }

  hears(peers) {
    const g = this.g, here = peers.filter((p) => p.sameTab || p.presence?.bell === 1).sort((a, b) => (a.peer < b.peer ? -1 : 1)).slice(0, Most);
    this.me ??= peers.find((p) => p.sameTab)?.peer;
    const oldest = here.filter((p) => p.sameTab ? this.joined : fine(p.presence.since, 0, 1e15)).sort((a, b) => (a.sameTab ? this.joined : a.presence.since) - (b.sameTab ? this.joined : b.presence.since))[0];
    g.keeps = !oldest || oldest.sameTab;
    here.forEach((p, k) => g.look.set(p.sameTab ? g.id : this.idOf(p.peer), k));
    const now = new Set();
    for (const p of here) {
      if (p.sameTab) continue;
      const id = this.idOf(p.peer), s = p.presence.body;
      now.add(id);
      if (Array.isArray(s) && s.length === 10 && s.every((v) => fine(v, -1000, 1000))) this.body(id, s, p.presence.acts);
      if (p === oldest && p.presence.round) this.round(p.presence.round);
    }
    for (const id of [...g.friends.keys()]) if (!now.has(id)) {
      g.friends.delete(id);
      g.r.Gone(id);
    }
  }

  body(id, [place, x, y, z, yaw, pitch, left, right, push, up], acts) {
    const g = this.g, m = g.r.Man(id), f = g.friends.get(id) ?? {};
    g.friends.set(id, Object.assign(f, { yaw, pitch }));
    if (m.woke !== (f.woke ?? 0) && place !== Place.Deck) return;
    f.woke = m.woke;
    Object.assign(m, { place, at: vec([x, y, z]), left, right, push: Math.max(-1, Math.min(1, push)), up: up > 0 });
    if (!Array.isArray(acts)) return;
    const did = this.did.get(id) ?? (g.keeps ? acts.at(-1)?.[0] ?? 0 : 0);
    let last = did;
    for (const a of acts) if (Array.isArray(a) && fine(a[0], 0, 1e9) && a[0] > last) {
      last = a[0];
      if (g.keeps && fine(a[2], 0, 2)) g.does(id, a[1], a[2]);
    }
    this.did.set(id, last);
  }

  said() {
    const r = this.g.r, b = r.barrel, c = r.cord, l = r.lamp;
    return { n: [r.now, r.yard, r.side, r.rim, r.tip, r.slack, r.sinking, r.strain, r.rope.paid, r.rope.going, r.rope.Worn, r.rope.parted ? 1 : 0, r.air.held, r.air.foul, r.air.spilt, b.state, b.depth, b.air, b.tipped, b.lets, b.lost, c.pulls, c.from, c.since, l.at.x, l.at.y, l.at.z, l.light, l.state, r.ended ? 1 : 0, ...c.run, ...c.word].map(short), by: b.by, t: r.things.map((t) => [t.state, short(t.at.x), short(t.at.y), short(t.at.z), t.by, t.with]), m: r.crew.map((m) => [m.id, short(m.body.breath), short(m.body.waking), short(m.body.ears), short(m.body.ringing), m.woke, m.place, short(m.at.x), short(m.at.y), short(m.at.z), m.left, m.right]) };
  }

  round(s) {
    if (!Array.isArray(s.n) || s.n.length !== 36 || !s.n.every((v) => fine(v, -1e6, 1e6)) || !Array.isArray(s.t) || !Array.isArray(s.m) || s.n[0] === this.told) return;
    const r = this.g.r, b = r.barrel, c = r.cord, l = r.lamp, own = this.idOf(this.me);
    this.told = s.n[0];
    let worn, parted, ended, x, y, z, was = c.pulls;
    [r.now, r.yard, r.side, r.rim, r.tip, r.slack, r.sinking, r.strain, r.rope.paid, r.rope.going, worn, parted, r.air.held, r.air.foul, r.air.spilt, b.state, b.depth, b.air, b.tipped, b.lets, b.lost, c.pulls, c.from, c.since, x, y, z, l.light, l.state, ended] = s.n;
    for (let k = 0; k < 3; k++) [c.run[k], c.word[k]] = [s.n[30 + k], s.n[33 + k]];
    r.rope.wear[Math.min(r.rope.wear.length - 1, Math.max(0, Math.trunc(r.rope.paid / 0.5)))] = worn;
    Object.assign(r.rope, { parted: parted > 0 });
    r.ended = ended > 0;
    l.at = vec([x, y, z]);
    b.by = s.by === own ? this.g.id : s.by;
    s.t.slice(0, 3).forEach(([state, x1, y1, z1, by, with_], k) => Object.assign(r.things[k], { state, at: vec([x1, y1, z1]), by: by === own ? this.g.id : by, with: with_ === own ? this.g.id : with_ }));
    for (const m of [...r.crew]) if (m.id !== this.g.id && !s.m.some(([id]) => id === m.id)) r.Gone(m.id);
    for (const [id, breath, waking, ears, ringing, woke, place, mx, my, mz, left, right] of s.m) {
      const mine = id === own, m = r.Man(mine ? this.g.id : id);
      Object.assign(m.body, { breath, waking, ears, ringing });
      m.woke = woke;
      if (id < 100) Object.assign(m, { place, at: vec([mx, my, mz]), left, right });
    }
    return was;
  }

  step(dt) {
    this.since += dt;
    if (this.since < Every) return;
    this.since = 0;
    this.joined ??= Date.now();
    const g = this.g, m = g.man;
    this.room.presence({ bell: 1, since: this.joined, body: [m.place, m.at.x, m.at.y, m.at.z, g.yaw % 6.2832, g.pitch, m.left, m.right, m.push, m.up ? 1 : 0].map(short), acts: g.acts, round: g.keeps ? this.said() : null }).catch(() => {});
  }
}
