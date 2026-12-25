// The three new ways drawn, on a clear sheet over the picture: words on a small dark pane that stands still by whoever speaks, tied to the mouth by a tail; words at the picture's foot, on the side the voice comes from; and a voice drawn as a line out of the mouth, on which the words one makes out stand and the rest is only a ripple. Which words, how much and how large are ways.js's; here they are placed, kept off each other and off faces, and written.
import { Foot, Mouth, Over, capitalAt, phrases, shown, soft } from './ways.js';

const Ink = '#fff3dc', Dark = '18,13,20', Row = 1.42, Comes = 0.18, Lingers = [1.1, 1.7];
const clamp = (v, lo, hi) => Math.max(lo, Math.min(hi, v)), mixed = (a, b, u) => a + (b - a) * u;

export class Sheet {
  constructor(canvas, high) {
    Object.assign(this, { canvas, pen: canvas.getContext('2d'), high, kept: new Map(), font: '"Boat Home", Georgia, serif', dirty: false });
  }

  sized(w, h) {
    if (this.canvas.width !== w || this.canvas.height !== h) Object.assign(this.canvas, { width: w, height: h });
  }

  clear() {
    if (!this.dirty) return;
    this.pen.clearRect(0, 0, this.canvas.width, this.canvas.height);
    this.dirty = false;
  }

  measured(line) {
    if (line.wide) return line;
    this.pen.font = `100px ${this.font}`;
    line.wide = line.words.map((w) => this.pen.measureText(w.text).width / 100);
    line.space = this.pen.measureText(' ').width / 100;
    return line;
  }

  rows(line, from, to, most) {
    const out = [];
    let x = Infinity, row = null;
    for (let k = from; k < to; k++) {
      const w = line.wide[k], after = k > from && /[.?!]$/.test(line.words[k - 1].text);
      if (x + line.space + w > most || (after && x > most * 0.5)) {
        out.push((row = { words: [], wide: 0 }));
        x = -line.space;
      }
      x += line.space;
      row.words.push({ k, x });
      x += w;
      row.wide = x;
    }
    return out;
  }

  seen(p, view) {
    const { eye, f, r, u } = view.basis, d = p.map((v, i) => v - eye[i]), dot = (a) => d[0] * a[0] + d[1] * a[1] + d[2] * a[2], ahead = dot(f), H = this.canvas.height, k = H / (2 * view.tall * Math.max(ahead, 0.05));
    return { x: this.canvas.width / 2 + dot(r) * k, y: H / 2 - dot(u) * k, ahead, k };
  }

  beyond(l, view, at) {
    const W = this.canvas.width, off = at.ahead < 0.25 || at.x < 0 || at.x > W;
    if (l.to !== 'me' || !off) return at;
    return { x: view.sideOf(l.who).aside < 0 ? 0 : W, y: this.canvas.height * 0.52, ahead: 2, k: this.canvas.height * 0.2, edge: true };
  }

  faces(view, people) {
    return people.map((p) => ({ p, ...this.seen(p.head, view) })).filter((s) => s.ahead > 0.2).map((s) => ({ p: s.p, x: s.x, y: s.y + 0.02 * s.k, w: 0.15 * s.k, h: 0.19 * s.k }));
  }

  draw(way, view) {
    this.clear();
    if (way === 0) return;
    this.dirty = true;
    const { round } = view, alive = new Set();
    this.laid = [];
    this.facesNow = this.faces(view, round.people);
    const lines = round.lines.map((l) => ({ l, ...shown(way, l, view), far: Math.hypot(l.who.head[0] - view.me.eye[0], l.who.head[2] - view.me.eye[2]) })).sort((a, b) => (b.l.to === 'me') - (a.l.to === 'me') || a.far - b.far);
    for (const s of lines) {
      const { l } = s, one = this.kept.get(l) ?? this.kept.set(l, { shows: 0, got: new Set() }).get(l), lasts = l.to === 'me' ? Lingers[1] : Lingers[0], hidden = way !== 2 && l.to !== 'me' && view.walled(l.who), on = round.now < round.gives(l, lasts) && !hidden && (s.words > 0 || (way === 3 && s.much > 0 && !round.over(l)));
      alive.add(l);
      if (one.way !== way) Object.assign(one, { way, shows: 0, x: undefined, side: 0, got: new Set(), slid: 0 });
      one.shows = clamp(one.shows + (on ? view.dt / 0.18 : -view.dt / 0.3), 0, 1);
      if (one.shows <= 0) continue;
      this.measured(l);
      if (way === 1) this.pane(l, one, s, view);
      else if (way === 2) this.foot(l, one, s, view);
      else this.voice(l, one, s, view);
    }
    for (const l of this.kept.keys()) if (!alive.has(l)) this.kept.delete(l);
  }

  come(line, k, now) {
    return soft((now - line.from - line.words[k].at + 0.05) / Comes);
  }

  meets(b, but) {
    return this.laid.find((o) => Math.abs(o.x - b.x) < o.w + b.w && Math.abs(o.y - b.y) < o.h + b.h) ?? this.facesNow.find((o) => o.p !== but && Math.abs(o.x - b.x) < (o.w + b.w) * 0.96 && Math.abs(o.y - b.y) < (o.h + b.h) * 0.96);
  }

  pane(l, one, s, view) {
    const W = this.canvas.width, H = this.canvas.height, c = this.pen, head = this.beyond(l, view, this.seen(l.who.hang, view)), mouth = head.edge ? head : this.seen(view.mouth(l.who), view), { now } = view.round;
    if (head.ahead < 0.25 || head.x < -0.06 * W || head.x > 1.06 * W) return;
    const cap = capitalAt(Mouth, head.ahead, view.tall) * H, em = cap / this.high, rows = (one.rows ??= this.rows(l, 0, l.words.length, 15.5)), wide = Math.max(...rows.map((r) => r.wide)) * em, w = wide / 2 + em * 0.6, h = (rows.length * Row * em) / 2 + em * 0.34, gap = em * 0.75, k = head.k;
    const over = { x: head.x, y: head.y - 0.2 * k - gap - h }, spots = [over, ...[1, -1].map((side) => ({ x: head.x + side * (0.2 * k + gap + w), y: head.y - 0.1 * k }))];
    const inside = (b) => ({ ...b, x: clamp(b.x, w + em * 0.5, W - w - em * 0.5), y: clamp(b.y, h + em * 0.5, H - h - em * 0.5 - H * 0.07) }), worth = (b, i) => {
      const at = inside(b), moved = Math.hypot(at.x - b.x, at.y - b.y) / H, face = Math.abs(at.x - head.x) < w + 0.13 * k && Math.abs(at.y - head.y) < h + 0.16 * k;
      return moved * 3 + (face ? 2 : 0) + (this.meets({ x: at.x, y: at.y, w, h }, l.who) ? 1.2 : 0) + (i ? 0.25 : 0) - (one.spot === i ? 0.35 : 0);
    };
    const best = spots.map(worth).reduce((b, v, i, a) => (v < a[b] ? i : b), 0);
    if (one.spot !== best) [one.spot, one.was, one.slid] = [best, one.at && [one.at[0] - head.x, one.at[1] - head.y], one.at ? 0 : 1];
    one.slid = Math.min(1, one.slid + view.dt / 0.35);
    const to = inside(spots[best]), u = soft(one.slid), at = one.was && u < 1 ? { x: mixed(head.x + one.was[0], to.x, u), y: mixed(head.y + one.was[1], to.y, u) } : to;
    let lift = 0;
    for (let n = 0; n < 4; n++) {
      const o = this.laid.find((q) => Math.abs(q.x - at.x) < q.w + w && Math.abs(q.y - at.y + lift) < q.h + h);
      if (!o) break;
      lift = at.y - (o.y - o.h - h - em * 0.25);
    }
    one.lift = one.lift === undefined ? lift : one.lift + (lift - one.lift) * (1 - Math.exp(-view.dt * 9));
    at.y = Math.max(h + em * 0.3, at.y - one.lift);
    one.at = [at.x, at.y];
    this.laid.push({ x: at.x, y: at.y, w, h });
    const shows = soft(one.shows) * s.much;
    c.globalAlpha = shows;
    c.beginPath();
    this.outline(c, at, w, h, em, mouth, head, k);
    c.lineJoin = 'round';
    c.lineWidth = Math.max(2, em * 0.13);
    c.strokeStyle = `rgba(${Dark},0.45)`;
    c.stroke();
    c.fillStyle = `rgba(${Dark},0.78)`;
    c.fill();
    c.lineWidth = Math.max(1.2, em * 0.055);
    c.strokeStyle = 'rgba(255,226,176,0.8)';
    c.stroke();
    this.written(l, rows, { x: at.x, y: at.y - h + em * 0.34, em, now, middle: true });
    c.globalAlpha = 1;
  }

  outline(c, at, w, h, em, mouth, head, k) {
    const r = em * 0.5, half = em * 0.3, [x0, x1, y0, y1] = [at.x - w, at.x + w, at.y - h, at.y + h], over = y1 < mouth.y - 0.05 * k, right = at.x > mouth.x, side = over ? (mouth.x + 0.3 * k < x1 - r - half ? 1 : -1) : right ? 1 : -1;
    const tip = [mouth.x + side * 0.055 * k, mouth.y], foot = over ? clamp(mouth.x + side * Math.max(0.19 * k, em * 0.5), x0 + r + half, x1 - r - half) : 0, high = clamp(mouth.y - em * 0.2, y0 + r + half, y1 - r - half), bend = over ? [foot + side * 0.02 * k, mouth.y - 0.02 * k] : null;
    c.moveTo(x0 + r, y0);
    c.lineTo(x1 - r, y0);
    c.arcTo(x1, y0, x1, y0 + r, r);
    if (!over && !right) this.beak(c, x1, high, half, tip);
    c.lineTo(x1, y1 - r);
    c.arcTo(x1, y1, x1 - r, y1, r);
    if (over) {
      c.lineTo(foot + half, y1);
      c.quadraticCurveTo(bend[0] + half * 0.3, bend[1], ...tip);
      c.quadraticCurveTo(bend[0] - half * 0.9, bend[1] - em * 0.12, foot - half, y1);
    }
    c.lineTo(x0 + r, y1);
    c.arcTo(x0, y1, x0, y1 - r, r);
    if (!over && right) this.beak(c, x0, high, -half, tip);
    c.lineTo(x0, y0 + r);
    c.arcTo(x0, y0, x0 + r, y0, r);
    c.closePath();
  }

  beak(c, x, y, half, [tx, ty]) {
    const mx = (x + tx) / 2;
    c.lineTo(x, y - half);
    c.quadraticCurveTo(mx, y - half * 0.3, tx, ty);
    c.quadraticCurveTo(mx, y + half * 0.8, x, y + half);
  }

  written(l, rows, { x, y, em, now, middle }) {
    const c = this.pen;
    c.font = `${em}px ${this.font}`;
    c.textBaseline = 'alphabetic';
    c.fillStyle = Ink;
    const all = c.globalAlpha;
    rows.forEach((r, i) => {
      const left = middle ? x - (r.wide * em) / 2 : x, base = y + (i * Row + 1.02) * em;
      for (const w of r.words) {
        const come = this.come(l, w.k, now);
        if (come <= 0) continue;
        c.globalAlpha = all * come;
        c.fillText(l.words[w.k].text, left + w.x * em, base);
      }
    });
    c.globalAlpha = all;
  }

  foot(l, one, s, view) {
    const W = this.canvas.width, H = this.canvas.height, c = this.pen, { now } = view.round, em = (Foot.capital * H) / this.high, rows = (one.rows ??= this.rows(l, 0, l.words.length, Math.min(27, (W * 0.8) / em))), wide = Math.max(...rows.map((r) => r.wide)) * em, w = wide / 2 + em * 0.8, h = (rows.length * Row * em) / 2 + em * 0.4;
    if (this.laid.length) return;
    const side = view.sideOf(l.who), want = W / 2 + clamp(side.aside / 0.55, -1, 1) * Math.max(0, W / 2 - w - W * 0.04);
    one.x = one.x === undefined ? want : one.x + (want - one.x) * (1 - Math.exp(-view.dt * 2.2));
    const y = H * 0.905 - h;
    this.laid.push({ x: one.x, y, w, h });
    c.globalAlpha = soft(one.shows);
    c.fillStyle = `rgba(${Dark},0.66)`;
    c.beginPath();
    c.roundRect(one.x - w, y - h, w * 2, h * 2, em * 0.3);
    if (side.out) {
      const d = side.aside < 0 ? -1 : 1, x = one.x + d * (w + em * 0.18), t = em * 0.42;
      c.moveTo(x, y - t);
      c.lineTo(x + d * t * 1.3, y);
      c.lineTo(x, y + t);
      c.closePath();
    }
    c.fill();
    this.written(l, rows, { x: one.x, y: y - h + em * 0.4, em, now, middle: true });
    c.globalAlpha = 1;
  }

  voice(l, one, s, view) {
    const W = this.canvas.width, H = this.canvas.height, c = this.pen, { now } = view.round, head = this.beyond(l, view, this.seen(l.who.hang, view)), mouth = head.edge ? head : this.seen(view.mouth(l.who), view), t = now - l.from;
    if (mouth.ahead < 0.25 || mouth.x < -0.04 * W || mouth.x > 1.04 * W) return;
    const em = (capitalAt(Over, mouth.ahead, view.tall) * H) / this.high, parts = (one.parts ??= phrases(l.words)), at = Math.max(0, parts.findLastIndex(([from]) => l.words[from].at <= t + 0.08)), [from, to] = parts[at], rows = this.rows(l, from, to, 1e6), wide = rows[0].wide * em, quiet = s.words <= 0;
    for (let k = from; k < to; k++) if (l.words[k].at <= t + 0.08 && s.words > 0 && (s.words >= 1 || view.hears(l, k, s.words))) one.got.add(k);
    const room = { right: W - mouth.x, left: mouth.x }, reach = Math.max(em * (quiet ? 0.7 : 1.1), (quiet ? 0.13 : 0.16) * mouth.k), need = reach + (quiet ? em * 3 : wide) + em;
    if (!one.side) one.side = this.sideFor(l, view, mouth, need, room, em);
    if ((one.side > 0 ? room.right : room.left) < need && (one.side > 0 ? room.left : room.right) > need) one.side = -one.side;
    one.lean = one.lean === undefined ? one.side : one.lean + (one.side - one.lean) * (1 - Math.exp(-view.dt * 8));
    const d = one.side, up = em * 0.55, base0 = quiet ? mouth.y - em * 0.5 : head.y + 0.05 * head.k - up, x0 = mouth.x + d * 0.055 * mouth.k, xa = mouth.x + one.lean * reach, long = quiet ? em * 2.6 : wide;
    one.high = one.high === undefined ? base0 - mouth.y : one.high + (base0 - mouth.y - one.high) * (1 - Math.exp(-view.dt * 10));
    let base = clamp(mouth.y + one.high, em * 1.6, H * 0.88);
    const box = { x: xa + (d * long) / 2, y: base - em * 0.35, w: long / 2, h: em * 0.75 };
    for (let n = 0; n < 5; n++) {
      const o = this.laid.find((q) => Math.abs(q.x - box.x) < q.w + box.w && Math.abs(q.y - box.y) < q.h + box.h) ?? this.facesNow.find((q) => q.p !== l.who && Math.abs(q.x - box.x) < q.w + box.w && Math.abs(q.y - box.y) < q.h + box.h);
      if (!o) break;
      box.y = o.y - o.h - box.h - em * 0.1;
    }
    const risen = box.y + em * 0.35 - base;
    one.risen = one.risen === undefined ? risen : one.risen + (risen - one.risen) * (1 - Math.exp(-view.dt * 9));
    base += one.risen;
    this.laid.push({ ...box, y: base - em * 0.35 });
    const shows = soft(one.shows) * (quiet ? 0.75 : 1), left = d > 0 ? xa : xa - long, gone = now > view.round.ends(l) ? 1 : 0, said = quiet ? 1 : this.through(l, rows[0], from, to, t);
    const path = (thick, colour) => {
      c.lineWidth = thick;
      c.strokeStyle = colour;
      c.lineCap = c.lineJoin = 'round';
      c.beginPath();
      c.moveTo(x0, mouth.y);
      c.quadraticCurveTo(xa - d * reach * 0.35, base + em * 0.24, xa, base + em * 0.24);
      this.ripple(c, l, one, rows[0], { left, base: base + em * 0.24, em, d, long, quiet, t, said, gone });
      c.stroke();
    };
    c.globalAlpha = shows;
    path(em * 0.26, `rgba(${Dark},0.4)`);
    path(Math.max(1.3, em * 0.065), 'rgba(255,226,176,0.95)');
    if (!quiet) {
      c.font = `${em}px ${this.font}`;
      c.textBaseline = 'alphabetic';
      for (const w of rows[0].words) {
        const come = one.got.has(w.k) ? this.come(l, w.k, now) : 0;
        if (come <= 0) continue;
        c.globalAlpha = shows * come;
        c.lineJoin = 'round';
        for (const [thick, dark] of [[0.42, 0.22], [0.2, 0.5]]) {
          c.lineWidth = em * thick;
          c.strokeStyle = `rgba(${Dark},${dark})`;
          c.strokeText(l.words[w.k].text, left + w.x * em, base);
        }
        c.fillStyle = Ink;
        c.fillText(l.words[w.k].text, left + w.x * em, base);
      }
    }
    c.globalAlpha = 1;
  }

  through(l, row, from, to, t) {
    let far = 0;
    for (const w of row.words) if (l.words[w.k].at <= t + 0.05) far = (w.x + l.wide[w.k]) / row.wide;
    return far;
  }

  ripple(c, l, one, row, { left, base, em, d, long, quiet, t, said, gone }) {
    const steps = Math.max(8, Math.round(long / (em * 0.13))), end = d > 0 ? said : 1;
    const heard = (x) => row.words.some((w) => one.got.has(w.k) && x > w.x - l.space * 0.5 && x < w.x + l.wide[w.k] + l.space * 0.5);
    for (let i = 0; i <= steps; i++) {
      const u = i / steps, x = d > 0 ? left + long * u : left + long * (1 - u), on = (x - left) / em;
      if (d > 0 && u > end) break;
      const calm = !quiet && heard(on) ? 0 : 1, size = quiet ? 0.2 * Math.sin(Math.PI * u) : 0.17, move = gone ? 0 : 1;
      c.lineTo(x, base - calm * size * em * Math.sin(on * 5.2 - t * 9 * d) * (0.6 + 0.4 * Math.sin(on * 1.7 + l.id)) * move);
    }
  }

  sideFor(l, view, mouth, need, room, em) {
    const worth = (d) => {
      const x = mouth.x + (d * need) / 2, b = { x, y: mouth.y - em * 0.5, w: need / 2, h: em };
      return ((d > 0 ? room.right : room.left) < need ? 3 : 0) + (this.meets(b, l.who) ? 1 : 0) + (d < 0 ? 0.1 : 0);
    };
    return worth(1) <= worth(-1) ? 1 : -1;
  }
}
