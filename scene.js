// Lays the diving bell's round out for drawing: the ship and her yard, the ropes and how worn, the capstan, the bell as she hangs or tips, her lamp by the air, the barrel, what lies on the ledges, people with their hands on what they hold, fish, bubbles.
import { along, many, put, Still, turnX, turnY } from './draw.js';
import { times } from './gl.js';
import { BellSea$ } from './rules.js';
import { Hold, Is, list, Place } from './game.js';
import { Brace, Brake, Capstan, CordAt, DeckY, Glass, hash, Line, Mast, wallAt } from './shapes.js';

const Rope = [0.62, 0.52, 0.36], Blue = [0.16, 0.34, 0.5], Skins = [[0.72, 0.5, 0.36], [0.42, 0.27, 0.18], [0.85, 0.66, 0.52], [0.55, 0.37, 0.25]], Coats = [[0.62, 0.22, 0.17], [0.16, 0.36, 0.42], [0.72, 0.53, 0.2], [0.33, 0.42, 0.24], [0.42, 0.3, 0.45], [0.75, 0.7, 0.58]];
const mix = (a, b, t) => a.map((v, k) => v + (b[k] - v) * t);

export class Scene {
  constructor(drawn) {
    Object.assign(this, { d: drawn, bubbles: [], foam: [], owed: {}, flick: 1, fish: Array.from({ length: 46 }, (_, k) => ({ k, s: k < 26 ? 0 : 1 })) });
  }

  bubble(p, size, many_ = 1, spread = 0.2) {
    for (let k = 0; k < many_ && this.bubbles.length < 420; k++) this.bubbles.push({ p: p.map((v) => v + (Math.random() - 0.5) * spread), r: size * (0.4 + Math.random()), v: 0.5 + Math.random() * 0.8, t: Math.random() * 9 });
  }

  pour(key, rate, dt, f) {
    this.owed[key] = (this.owed[key] ?? 0) + rate * dt;
    while (this.owed[key] >= 1) {
      this.owed[key]--;
      f();
    }
  }

  lay(g, dt) {
    const d = this.d, r = g.r, n = r.now, M = g.deckMatrix, deck = (p) => put(M, p), bell = g.bellAt, tilt = r.tip * 1.1 + 0.02 * Math.sin(n * 0.7), B = many(Still(...bell), Still(0, 1.9, 0), turnX(-tilt), Still(0, -1.9, 0)), inBell = (p) => put(B, p), eye = g.eye;
    d.add('reef', Still());
    d.add('ship', M);
    this.marks(g, inBell);
    d.add('capstan', many(M, Still(Capstan[0], DeckY, Capstan[1]), turnY(g.turned)));
    d.add('bell', B);
    if (r.rim > -0.7) for (const y of [0.45, 0.88]) d.bar(deck([-1.35, DeckY + y, 6.31]), deck([1.45, DeckY + y - 0.03, 6.31]), 0.016, Rope);
    const coils = 2 + Math.round((1 - Math.min(1, r.rope.paid / 36)) * 5);
    for (let k = 0; k < coils; k++) d.add('coil', many(M, Still(Capstan[0], DeckY + 0.27 + k * 0.066, Capstan[1])));
    if (!g.has(Hold.Glass)) d.add('glass', many(M, Still(Glass[0], DeckY + 0.5, Glass[1] - 0.02)));
    this.rigs(g, deck, inBell);
    const lamp = this.lamp(g, B, dt);
    this.barrel(g, deck, B, dt);
    this.things(g, M, B);
    this.people(g, M, B);
    if (g.place !== Place.Bell && r.air.Flame > 0.03) for (const a of [0.157, 1.728, 3.299, 4.869]) {
      const p = inBell([Math.cos(a) * 0.55, 1.35, Math.sin(a) * 0.55]);
      d.add('sphere', Still(...p, 0.115), [0, 0, 0]);
      d.add('glow', Still(...p, 0.116), [1.7, 0.62, 0.28], (0.3 + 0.9 * r.air.Flame) * this.flick);
    }
    this.fishes(n, eye);
    const far = r.lamp.at, fine = r.lamp.light, there = list(far);
    if (fine > 0.01) {
      d.add('glow', Still(...there, 0.085), [1, 1, 1], 2.4 * fine);
      d.add('sphere', Still(there[0], there[1], there[2], 0.12 + 0.01 * Math.sin(n * 2)), [0.2, 0.5, 0.42], 1);
      if (fine > 0.4) this.keeper(there, n);
    }
    this.rises(g, dt, bell);
    return { lamp, far: [...there, fine * 1.2], B };
  }

  rigs(g, deck, inBell) {
    const d = this.d, r = g.r, end = deck([0, 5.6, r.side]), foot = deck([Mast[0], 3.4, Mast[1] - 0.25]), top = inBell([0, 2.26, 0]), worn = r.rope.parted ? 1 : r.rope.Worn, tired = mix(Rope, [0.85, 0.8, 0.68], Math.min(1, worn * 1.2));
    const out = foot.map((v, k) => v + (end[k] - v) * 1.09);
    d.bar(foot, out, 0.1, [0.36, 0.24, 0.14]);
    d.bar(deck([Mast[0], 9, Mast[1]]), end, 0.018, Rope);
    d.add('sphere', Still(end[0], end[1] - 0.12, end[2], 0.16), [0.2, 0.14, 0.09]);
    if (!r.rope.parted) {
      const slack = Math.min(1, r.slack), mid = end.map((v, k) => (v + top[k]) / 2 + (k === 0 ? slack * 0.6 : 0));
      d.bar(end, mid, 0.032 * (1 - 0.35 * worn), tired);
      d.bar(mid, top, 0.032, Rope);
    } else d.bar(end, [end[0] + 0.2 * Math.sin(r.now), end[1] - 1.1, end[2]], 0.03, tired);
    const strands = Math.floor(Math.max(0, worn - 0.25) * 34);
    for (let k = 0; k < strands; k++) {
      const a = hash(k, 1) * 6.28, y = end[1] - 0.3 - 0.75 * hash(k, 2), l = 0.1 + 0.2 * hash(k, 3) * worn;
      d.bar([end[0], y, end[2]], [end[0] + Math.cos(a) * l, y + 0.07 + 0.05 * Math.sin(r.now * 3 + k), end[2] + Math.sin(a) * l], 0.007, [0.9, 0.85, 0.72]);
    }
    const lead = deck([Mast[0] - 0.3, 2, Mast[1] - 0.3]);
    d.bar(end, deck([Mast[0], 6.6, Mast[1]]), 0.028, Rope);
    d.bar(deck([Mast[0], 6.6, Mast[1]]), lead, 0.028, Rope);
    d.bar(lead, deck([Capstan[0], DeckY + 0.42, Capstan[1] + 0.3]), 0.028, Rope);
    const lifted = r.crew.some((m) => m.place === Place.Deck && (m.left === Hold.Brake || m.right === Hold.Brake));
    this.brakeUp = (this.brakeUp ?? 0) + ((lifted ? 1 : 0) - (this.brakeUp ?? 0)) * 0.25;
    d.bar(deck([Capstan[0] + 0.6, DeckY + 0.14, Capstan[1] + 0.2]), deck([Brake[0] + 0.1, DeckY + 0.62 + 0.5 * this.brakeUp, Brake[1]]), 0.045, [0.42, 0.28, 0.16]);
    this.brakeAt = deck([Brake[0] - 0.1, DeckY + 0.62 + 0.48 * this.brakeUp, Brake[1]]);
    d.bar(deck([Brace[0], DeckY + 1, Brace[1] - 0.3]), out, 0.014, Rope);
    for (const p of [Brace, Line, CordAt]) d.bar(deck([p[0], DeckY + 1.02, p[1] - 0.3]), deck([p[0] + 0.05, DeckY + 0.3, p[1] - 0.24]), p === CordAt ? 0.011 : 0.018, p === CordAt ? [0.72, 0.24, 0.17] : p === Line ? Blue : Rope);
    const pull = r.cord.since < 0.45 ? Math.abs(Math.sin(r.cord.since * 14)) * 0.18 : 0, up = deck([CordAt[0], DeckY + 1.02 + pull, CordAt[1] - 0.3]), red = [0.72, 0.24, 0.17];
    d.bar(up, inBell([0.13, 1.9, -0.36]), 0.009, red);
    d.bar(inBell([0.13, 1.9, -0.36]), g.cordBelow(), 0.009, red);
    d.add('sphere', Still(...g.cordBelow(), 0.034), [0.5, 0.34, 0.2]);
    const c = r.cord;
    const told = c.word[0] * 100 + c.word[2];
    if (c.run[0] || c.run[2]) this.tally = c.run[0] || c.run[2];
    else if (told !== this.told) this.tally = c.from === 2 ? c.word[2] : c.word[0];
    this.told = told;
    d.bar(deck([CordAt[0] - 0.42, DeckY + 1.3, CordAt[1] - 0.85]), deck([CordAt[0] + 0.42, DeckY + 1.3, CordAt[1] - 0.85]), 0.035, [0.42, 0.28, 0.16]);
    for (const q of [-0.38, 0.38]) d.bar(deck([CordAt[0] + q * 0.3, DeckY + 0.95, CordAt[1] - 0.32]), deck([CordAt[0] + q, DeckY + 1.3, CordAt[1] - 0.85]), 0.022, [0.42, 0.28, 0.16]);
    for (let k = 0; k < 4; k++) {
      const on = k < Math.min(4, this.tally ?? 0), a = on ? -1.35 - (k === (this.tally ?? 0) - 1 ? pull * 2 : 0) : 1.35, x = CordAt[0] - 0.3 + k * 0.2;
      d.bar(deck([x, DeckY + 1.3, CordAt[1] - 0.8]), deck([x, DeckY + 1.3 + Math.sin(a) * 0.24, CordAt[1] - 0.8 + Math.cos(a) * 0.1]), 0.055, on ? [0.85, 0.3, 0.18] : [0.3, 0.24, 0.18]);
    }
  }

  marks(g, inBell) {
    const d = this.d, r = g.r, end = put(g.deckMatrix, [0, 5.6, r.side]), top = inBell([0, 2.26, 0]), cloths = [[0.75, 0.2, 0.14], [0.9, 0.86, 0.74], [0.85, 0.62, 0.18]];
    if (r.rope.parted) return;
    for (let k = 0; k <= 7; k++) {
      const y = top[1] + 1.6 + k * 5, u = (y - top[1]) / Math.max(0.1, end[1] - top[1]);
      if (u >= 0.99) break;
      const p = mix(top, end, u), w = 0.05 * Math.sin(r.now * 1.4 + k);
      for (let j = 0; j <= k % 3; j++) d.bar([p[0], p[1] - j * 0.17, p[2]], [p[0] + 0.24, p[1] - 0.07 - j * 0.17 + w, p[2] + 0.1], 0.045, cloths[k % 3]);
    }
    const from = put(g.deckMatrix, [Mast[0] - 0.02, 6.6, Mast[1]]), down = put(g.deckMatrix, [Mast[0] - 0.3, 2, Mast[1] - 0.3]);
    for (let k = 0; k < 2; k++) {
      const u = (((r.rope.paid + k * 2.3) % 4.6) + 4.6) % 4.6 / 4.6, p = mix(down, from, u);
      d.bar([p[0], p[1], p[2]], [p[0] - 0.2, p[1] - 0.08, p[2] - 0.08], 0.035, cloths[k]);
    }
  }

  lamp(g, B, dt) {
    const f = g.r.air.Flame, at = [-0.33, 1.3, -0.27];
    this.flick += (0.85 + 0.3 * Math.random() * (f < 0.4 ? 1.7 : 1) - this.flick) * Math.min(1, dt * 11);
    const high = f <= 0.02 ? 0 : (0.25 + 1.1 * f) * this.flick, base = put(B, [at[0], at[1] + 0.05, at[2]]);
    this.d.add('lamp', times(B, Still(...at)));
    this.d.bar(put(B, [at[0], at[1] + 0.27, at[2]]), put(B, [at[0] * 0.95, 1.85, at[2]]), 0.006, [0.3, 0.25, 0.2]);
    if (high) this.d.add('flame', new Float32Array([0.8, 0, 0, 0, 0, high * 0.75, 0, 0, 0, 0, 0.8, 0, ...base, 1]), mix([1, 0.42, 0.08], [1, 0.92, 0.75], f), 2.2);
    return { at: [base[0], base[1] + 0.05, base[2], high * 0.17 * (0.35 + 0.65 * f)], col: mix([1, 0.38, 0.09], [1, 0.72, 0.42], f) };
  }

  barrel(g, deck, B, dt) {
    const r = g.r, b = r.barrel, at = list(b.At(r.Bell, r.now)), top = deck([1.1, 5.1, 5.75]), held = b.by >= 0 && r.Man(b.by).place === Place.Bell, goal = held ? put(B, [0.1, -0.35 + b.tipped * 0.3, 0.12]) : at, was = this.barrelAt ?? goal, far = Math.hypot(...goal.map((v, k) => v - was[k])), p = (this.barrelAt = far > 4 ? goal : mix(was, goal, Math.min(1, dt * 5)));
    this.d.add('airBarrel', many(Still(...p), turnY(0.4 * Math.sin(r.now * 0.5)), turnX(-b.tipped * 1.9 + 0.08 * Math.sin(r.now * 1.3))));
    const led = held ? [r.Bell.x + 0.5, r.Bell.y - 0.12, r.Bell.z + 0.95] : null;
    if (led) this.d.bar(top, led, 0.014, Blue);
    this.d.bar(led ?? top, [p[0], p[1] + 0.65 - (held ? 0.3 : 0), p[2]], 0.014, Blue);
    this.d.bar(top, deck([Line[0], DeckY + 1.02, Line[1] - 0.3]), 0.018, Blue);
    this.d.bar(deck([Mast[0], 6, Mast[1]]), deck([1.2, 5.15, 5.4]), 0.07, [0.36, 0.24, 0.14]);
  }

  things(g, M, B) {
    const kinds = ['kettle', 'chest', 'figure'], own = g.r.ThingBy(g.id);
    g.r.things.forEach((t, k) => {
      if (t.state === Is.Lost) return;
      if (t.state === Is.OnDeck) return void this.d.add(kinds[k], many(M, Still(4.2 + k * 1.05, DeckY + [0.17, 0.23, 0.36][k], 8.2 + 0.4 * k), turnY(k * 2 + 2.4)));
      if (t.state === Is.InBell) return void this.d.add(kinds[k], many(B, Still(-0.3 + 0.3 * k, -0.33, 0.1), turnY(k)));
      let p = list(t.at);
      if (t.state === Is.InBarrel) p = [this.barrelAt[0], this.barrelAt[1] - 0.72, this.barrelAt[2]];
      if (k === own) {
        const w = g.way, e = g.eye;
        const sp = Math.sin(g.pitch), cp = Math.cos(g.pitch), S = Math.sin(g.yaw), C = Math.cos(g.yaw), low = k === 2 ? 0.95 : 0.6;
        p = [e[0] + w[0] * 0.7 + S * sp * low, e[1] + w[1] * 0.7 - cp * low, e[2] + w[2] * 0.7 + C * sp * low];
      }
      const glint = Math.max(0, Math.sin(g.r.now * 1.7 + k * 2)) ** 5;
      if (t.state === Is.Lying && glint > 0.05) this.d.add('glow', Still(p[0] + 0.05, p[1] + 0.12, p[2] + 0.12, 0.05 + 0.09 * glint), [2, 1, 0.8], 2.2 * glint);
      this.d.add(kinds[k], many(Still(...p), turnY(k * 1.3 + 0.6 + (k === own ? g.yaw : 0)), turnX(t.state === Is.Lying ? [0.25, 0.05, 1.25][k] : 0), Still(0, 0, 0, k === 2 ? 1.25 : 1)));
    });
  }

  hand(p, from, skin, coat, thick = 1) {
    const d = this.d, far = Math.hypot(...p.map((v, k) => v - from[k]));
    if (far > 0.92) p = mix(from, p, 0.92 / far);
    const mid = mix(from, p, 0.55);
    mid[1] -= 0.09;
    d.bar(from, mid, 0.058 * thick, coat);
    d.bar(mid, mix(mid, p, 0.8), 0.046 * thick, coat);
    d.add('sphere', Still(...p, 0.052), skin);
    d.bar(mix(mid, p, 0.75), p, 0.036, skin);
  }

  coat(g, id) {
    return Coats[(g.look.get(id) ?? id) % Coats.length];
  }

  own(g) {
    if (g.has(Hold.Glass)) return;
    const e = g.eye, w = g.way, S = Math.sin(g.yaw), C = Math.cos(g.yaw), spots = g.spots();
    g.hands.forEach((h, k) => {
      const side = k ? 1 : -1, sp = Math.sin(g.pitch), cp = Math.cos(g.pitch), from = [e[0] + C * 0.24 * side + S * sp * 0.46 - w[0] * 0.12, e[1] - cp * 0.46 - w[1] * 0.12, e[2] - S * 0.24 * side + C * sp * 0.46 - w[2] * 0.12];
      let p = [e[0] + C * 0.2 * side + w[0] * 0.4, e[1] - 0.27 + w[1] * 0.4, e[2] - S * 0.2 * side + w[2] * 0.4], found = spots.find((s) => s[0] === h.hold)?.[1];
      if (h.hold === Hold.Bar) found = put(g.deckMatrix, [Capstan[0] + Math.cos(g.bar) * 0.95 + side * C * 0.03 + Math.sin(g.bar) * -0.05, DeckY + 1, Capstan[1] + Math.sin(g.bar) * (0.95 + 0.0) + 0.02]), found = found.map((v, q) => v + [C, 0, -S][q] * 0.13 * side);
      if (h.hold === Hold.Brake) found = this.brakeAt;
      if (h.hold === Hold.Barrel && this.barrelAt) found = this.barrelAt.map((v, q) => v + [C, 0.1, -S][q] * 0.28 * (q === 1 ? 1 : side));
      if (h.hold === Hold.Thing) found = [e[0] + w[0] * 0.68 + C * 0.2 * side + S * sp * 0.46, e[1] + w[1] * 0.68 - cp * 0.46, e[2] + w[2] * 0.68 - S * 0.2 * side + C * sp * 0.46];
      if (found) p = found;
      else if (g.place !== Place.Water) return;
      else p = p.map((v, q) => v + w[q] * 0.12 * Math.sin((g.steps ?? 0) * 1.4 + k * 3) + [0, -0.06, 0][q]);
      const was = this[`own${k}`], far = was ? Math.hypot(...p.map((v, q) => v - was[q])) : 9;
      this[`own${k}`] = p = far > 1.2 ? p : mix(was, p, 0.45);
      this.hand(p, from, Skins[g.id % 4], this.coat(g, g.id), 0.78);
      if (g.woke) this.d.bar(mix(p, from, 0.18), mix(p, from, 0.24), 0.05, [0.2, 0.42, 0.24]);
    });
  }

  people(g, M, B) {
    this.own(g);
    let n = 0;
    for (const m of g.r.crew) {
      if (m.id === g.id) continue;
      const f = g.friends.get(m.id), seat = n++, key = `at${m.id}`;
      if (m.place === Place.Deck) {
        let [x, , z] = list(m.at), yaw = f?.yaw ?? Math.PI, reach = null, both = false;
        const bar = m.left === Hold.Bar || m.right === Hold.Bar;
        if (bar) {
          const mine = f ? Math.atan2(z - Capstan[1], x - Capstan[0]) : g.has(Hold.Bar) ? g.bar + Math.PI * 0.67 * (1 + (seat % 2)) : -g.turned + 2.6 + seat, a = mine;
          [x, z] = [Capstan[0] + Math.cos(a) * 1.55, Capstan[1] + Math.sin(a) * 1.55];
          yaw = Math.atan2(Math.sin(a), -Math.cos(a));
          reach = [x + Math.sin(yaw) * 0.45 - Math.cos(a) * 0.1, DeckY + 0.98, z + Math.cos(yaw) * 0.45 - Math.sin(a) * 0.1];
          both = true;
        } else for (const [h, p] of [[Hold.Glass, [Glass[0], DeckY + 0.7, Glass[1]]], [Hold.Brake, [Brake[0] - 0.1, DeckY + 1.05, Brake[1]]], [Hold.Line, [Line[0], DeckY + 1, Line[1] - 0.25]], [Hold.Brace, [Brace[0], DeckY + 1, Brace[1] - 0.25]]]) if (m.left === h || m.right === h) {
          reach = p;
          if (!f) [x, z, yaw] = h === Hold.Brake ? [Brake[0] - 0.5, Brake[1] + 0.55, 2.4] : [p[0] + 0.1, p[2] + 0.62, Math.PI];
        }
        const near = this[key] ?? [x, z];
        if (reach && Math.hypot(reach[0] - near[0], reach[2] - near[1]) > 1.15) reach = null, both = false;
        if (!f && !reach && !bar && m.left === 0) [x, z, yaw] = g.r.cord.since < 1.5 && g.r.cord.from === 1 ? [CordAt[0] + 0.1, CordAt[1] + 0.5, Math.PI] : m.id === 92 ? [-5.7, 9.6, 1.6] : [-0.95, 7.3, Math.PI - 0.4];
        const was = this[key] ?? [x, z], to = [was[0] + (x - was[0]) * 0.08, was[1] + (z - was[1]) * 0.08], paces = Math.hypot(to[0] - was[0], to[1] - was[1]);
        this[key] = to;
        const step = (this[`${key}s`] = (this[`${key}s`] ?? 0) + paces * 5);
        this.stands(this.coat(g, m.id), m.id, to[0], to[1], yaw, reach, both, step, M, f?.pitch ?? -0.2);
        this[`${key}h`] = put(M, [to[0], DeckY + 2, to[1]]);
      } else if (m.place === Place.Bell) {
        const p = put(B, [0.24 - 0.44 * (seat % 2), 0.55, -0.2]), yaw = f?.yaw ?? 0.6;
        this.sits(this.coat(g, m.id), m.id, p, yaw);
      } else this.floats(this.coat(g, m.id), m, f, g.r.now);
    }
  }

  stands(coat, id, x, z, yaw, reach, both, step, M, pitch) {
    const d = this.d, S = Math.sin(yaw), C = Math.cos(yaw), at = (r, y, f) => put(M, [x + C * r + S * f, DeckY + y, z - S * r + C * f]), lean = both ? 0.22 : 0.04, skin = Skins[(id >> 1) % 4], breeches = [0.23, 0.2, 0.17];
    for (const s of [-1, 1]) {
      const w = Math.sin(step + (s > 0 ? Math.PI : 0)) * 0.24, knee = at(s * 0.1, 0.46, w * 0.5 + 0.06), foot = at(s * 0.1, 0.06, w);
      d.bar(at(s * 0.09, 0.9, 0), knee, 0.085, breeches);
      d.bar(knee, foot, 0.062, [0.62, 0.56, 0.45]);
      d.bar(foot, at(s * 0.11, 0.045, w + 0.17), 0.048, [0.14, 0.1, 0.08]);
      const sh = at(s * 0.21, 1.4, lean), h = reach && (both || s < 0) ? put(M, [reach[0] + C * 0.1 * s, reach[1], reach[2] - S * 0.1 * s]) : at(s * 0.27, 0.88, 0.1 - w * 0.6);
      this.hand(h, sh, skin, coat);
    }
    d.bar(at(0, 0.86, 0), at(0, 1.42, lean), 0.17, coat);
    d.add('sphere', Still(...at(0, 1.42, lean), 0.17), coat);
    d.bar(at(0, 0.84, 0), at(0, 0.93, 0), 0.178, [0.16, 0.11, 0.08]);
    this.head(at(0, 1.65, lean + 0.03), S, C, skin, id);
  }

  head(p, S, C, skin, id) {
    const d = this.d, hair = [[0.12, 0.08, 0.06], [0.4, 0.2, 0.1], [0.62, 0.55, 0.45]][id % 3];
    d.add('sphere', new Float32Array([0.098, 0, 0, 0, 0, 0.125, 0, 0, 0, 0, 0.105, 0, ...p, 1]), skin);
    d.bar([p[0], p[1] - 0.2, p[2]], p, 0.052, skin);
    d.add('sphere', new Float32Array([0.108, 0, 0, 0, 0, 0.1, 0, 0, 0, 0, 0.11, 0, p[0] - S * 0.022, p[1] + 0.05, p[2] - C * 0.022, 1]), id % 2 ? hair : [0.55, 0.18, 0.14]);
    d.add('sphere', Still(p[0] + S * 0.105, p[1] - 0.01, p[2] + C * 0.105, 0.017), skin);
    for (const s of [-1, 1]) d.add('sphere', Still(p[0] + S * 0.09 + C * 0.036 * s, p[1] + 0.02, p[2] + C * 0.09 - S * 0.036 * s, 0.013), [0.05, 0.04, 0.04]);
  }

  sits(coat, id, p, yaw) {
    const S = Math.sin(yaw), C = Math.cos(yaw), at = (r, y, f) => [p[0] + C * r + S * f, p[1] + y, p[2] - S * r + C * f], skin = Skins[(id >> 1) % 4], d = this.d;
    d.bar(at(0, 0.05, 0), at(0, 0.5, 0.02), 0.145, coat);
    for (const s of [-1, 1]) {
      d.bar(at(s * 0.09, 0.05, 0), at(s * 0.1, 0.02, 0.32), 0.07, [0.23, 0.2, 0.17]);
      d.bar(at(s * 0.1, 0.02, 0.32), at(s * 0.1, -0.42, 0.3), 0.055, skin);
      this.hand(at(s * 0.12, 0.1, 0.3), at(s * 0.17, 0.48, 0.02), skin, coat);
    }
    this.head(at(0, 0.74, 0.03), S, C, skin, id);
  }

  floats(coat, m, f, now) {
    const p = list(m.at), was = this[`w${m.id}`] ?? p, v = p.map((x, k) => x - was[k]), l = Math.hypot(...v), yaw = f?.yaw ?? (l > 0.002 ? Math.atan2(v[0], v[2]) : (this[`y${m.id}`] ?? 0)), S = Math.sin(yaw), C = Math.cos(yaw), at = (r, y, g) => [p[0] + C * r + S * g, p[1] + y, p[2] - S * r + C * g], skin = Skins[(m.id >> 1) % 4], d = this.d, k = now * 5;
    this[`w${m.id}`] = p;
    this[`y${m.id}`] = yaw;
    d.bar(at(0, -0.12, -0.12), at(0, -0.25, -0.65), 0.15, coat);
    for (const s of [-1, 1]) {
      const w = Math.sin(k + s * 1.57) * 0.18;
      d.bar(at(s * 0.09, -0.27, -0.65), at(s * 0.1, -0.3 + w * 0.5, -1.05), 0.075, [0.23, 0.2, 0.17]);
      d.bar(at(s * 0.1, -0.3 + w * 0.5, -1.05), at(s * 0.1, -0.32 - w, -1.45), 0.055, skin);
      this.hand(at(s * 0.16, -0.3, 0.42 + w * 0.6), at(s * 0.18, -0.14, -0.15), skin, coat);
    }
    this.head(p, S, C, skin, m.id);
  }

  keeper(p, n) {
    const d = this.d, dark = [0.03, 0.07, 0.08], at = (x, y, z) => [p[0] + x, p[1] + y, p[2] + z], w = Math.sin(n * 1.3) * 0.12;
    this.hand(at(0.03, 0.12, 0), at(0.42, 0.26, -0.3), [0.07, 0.15, 0.14], dark);
    d.bar(at(0.55, 0.22, -0.38), at(0.95, -0.28, -0.55), 0.13, dark);
    d.bar(at(0.6, 0.2, -0.4), at(0.5, 0.42, -0.32), 0.055, [0.06, 0.13, 0.12]);
    d.add('sphere', Still(...at(0.5, 0.45, -0.32), 0.115), [0.06, 0.13, 0.12]);
    for (const s of [-1, 1]) d.add('sphere', Still(...at(0.43 + s * 0.02, 0.47, -0.32 + 0.1 + s * 0.045), 0.02), [0.2, 0.4, 0.33], 1);
    for (const s of [-1, 1]) d.bar(at(0.95, -0.28, -0.55 + s * 0.06), at(1.3 + w * s, -1.05, -0.62 + s * 0.1), 0.055, dark);
  }

  fishes(n, eye) {
    if (eye[1] > 0.5) return;
    for (const { k, s } of this.fish) {
      const t = n * (s ? 0.16 : 0.24) + k * 0.19 + s * 2, wide = s ? 6 : 9, mid = s ? [3, -19, 2.4] : [-3, -8.5, 3.4], p = (u) => [mid[0] + Math.sin(u) * wide + Math.sin(k * 7) * 0.8, mid[1] + Math.sin(u * 1.7 + k) * 0.9 + Math.cos(k * 3) * 1.1, mid[2] + Math.cos(u) * 1.8 + Math.sin(k * 5) * 0.7], a = p(t), b = p(t + 0.03), w = b.map((v, q) => v - a[q]), l = Math.hypot(...w), z = a[2] < wallAt(a[0], -a[1]) + 0.5;
      if (z) continue;
      const size = (s ? 0.34 : 0.2) * (0.7 + 0.5 * hash(k, 8));
      this.d.add('fish', along(a, a.map((v, q) => v + (w[q] / l) * size), size * 0.8), s ? [0.35, 0.55, 0.9] : [1, 0.95, 0.9]);
    }
  }

  rises(g, dt, bell) {
    const r = g.r, foam = (v) => Math.min(60, v * 55), rim = () => {
      const a = r.tip > 0.05 ? 1.57 + (Math.random() - 0.5) * 1.4 : Math.random() * 6.28;
      return [bell[0] + Math.cos(a) * 0.85, bell[1], bell[2] + Math.sin(a) * 0.85];
    };
    if (r.rim > 0.4) this.pour('spilt', foam(r.air.spilt), dt, () => this.bubble(rim(), 0.05));
    if (this.barrelAt) {
      this.pour('lost', foam(r.barrel.lost), dt, () => this.bubble(this.barrelAt, 0.09, 1, 0.5));
      this.pour('lets', foam(r.barrel.lets) * 0.5, dt, () => this.bubble(this.barrelAt, 0.05, 1, 0.5));
      if (r.barrel.state === 0 && r.barrel.depth > 0.5) this.pour('drip', 2, dt, () => this.bubble(this.barrelAt, 0.02));
    }
    for (const m of r.crew) if (m.place === Place.Water) this.pour(`b${m.id}`, 1.2 + 14 * Math.max(0, 0.3 - m.body.breath), dt, () => this.bubble(m.id === g.id ? g.eye.map((v, k) => v + g.way[k] * 0.25 - (k === 1 ? 0.14 : 0)) : list(m.at), 0.022, 2, 0.1));
    for (const b of this.bubbles) {
      b.t += dt;
      b.p[1] += b.v * dt * (0.8 + b.r * 6);
      b.p[0] += Math.sin(b.t * 5) * dt * 0.12;
      const inside = Math.hypot(b.p[0] - bell[0], b.p[2] - bell[2]) < 0.72 && b.p[1] > -r.Inside && b.p[1] < bell[1] + 1.7;
      if (!inside && b.p[1] > BellSea$.Lift(r.now) && b.r > 0.02) this.foam.push({ p: [b.p[0], 0.06, b.p[2]], t: 0, r: b.r * 5 });
      if (inside || b.p[1] > BellSea$.Lift(r.now)) b.t = 1e9;
    }
    this.bubbles = this.bubbles.filter((b) => b.t < 1e8);
    this.foam = this.foam.filter((f) => (f.t += dt) < 3.5).slice(-90);
    for (const f of this.foam) f.p[1] = BellSea$.Lift(r.now) * 0.4 + 0.08;
  }

  dots(eye, n) {
    const all = [];
    for (const b of this.bubbles) all.push(...b.p, b.r * 1.1);
    if (eye[1] > 0) for (const f of this.foam) all.push(...f.p, f.r * (1 + f.t) * (1 - f.t / 3.6));
    if (eye[1] < 0) for (let k = 0; k < 150; k++) {
      const c = (v, w, e) => e + ((((v - e) % w) + w * 1.5) % w) - w / 2;
      all.push(c(hash(k, 1) * 9 + 0.2 * Math.sin(n * 0.3 + k), 9, eye[0]), c(hash(k, 2) * 9 - n * 0.05, 9, eye[1]), c(hash(k, 3) * 9, 9, eye[2]), 0.006);
    }
    return all;
  }
}
