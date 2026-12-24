// The chart drawn: the sea, its islands from above, and the layers one switches on, for one world on one canvas. It pans, pinches, wraps east to west, and says what a finger is on; it works nothing out about the game.
export const Layers = [
  ['names', 'Names', true], ['places', 'Places and paths', true], ['lanes', 'Trade lanes and ships', true], ['towns', 'Where the ten towns are stood', false], ['reach', "The raft's and the canoe's reach", false],
  ['wind', 'Wind now', false], ['belts', 'Wind belts', false], ['streams', 'Streams and channels', false], ['storms', 'Storms and their tracks', true], ['light', 'Night and day', true],
  ['depths', 'Shallows: where a hull touches', false], ['whales', "Whales and their roads", false], ['pools', 'Whirlpools', false], ['legends', 'Giants and legends', false], ['ice', 'Ice and cold', true], ['empty', 'The emptiest sea', false],
];
const Ink = { sea: '#2a6973', deep: '#23606b', label: '#f7f3e6', edge: 'rgba(12,42,50,.75)', line: 'rgba(247,243,230,.55)', faint: 'rgba(247,243,230,.13)', passage: '#ff5a36', city: '#ffd95e', ice: '#eaf4f4', night: '9,20,48', storm: '34,32,56', whale: '#bfe6ea' };
const Serif = '"Iowan Old Style", "Palatino Linotype", Palatino, Georgia, serif', Sans = 'system-ui, -apple-system, "Segoe UI", sans-serif';

export class Chart {
  constructor(canvas, taps) {
    this.canvas = canvas;
    this.pen = canvas.getContext('2d');
    this.taps = taps;
    this.view = { x: 0, z: 0, scale: 0.01 };
    this.on = Object.fromEntries(Layers.map(([k, , is]) => [k, is]));
    this.marks = [];
    this.fingers();
    new ResizeObserver(() => this.size()).observe(canvas);
  }

  show(world) {
    this.world = world;
    this.day = this.winds = this.passage = null;
    this.points = [];
    this.marks = [];
    this.chosen = null;
    this.whole(true);
  }

  size() {
    const r = this.canvas.getBoundingClientRect(), sharp = Math.min(window.devicePixelRatio || 1, 2.5);
    if (!r.width) return;
    const was = this.w;
    [this.w, this.h, this.sharp] = [r.width, r.height, sharp];
    this.canvas.width = Math.round(r.width * sharp);
    this.canvas.height = Math.round(r.height * sharp);
    if (!was && this.world?.told) this.whole(true);
    this.hold();
    this.draw();
  }

  whole(filled = false) {
    if (!this.w || !this.world?.told) return;
    const t = this.world.told;
    this.view = { x: 0, z: t.south + t.northSouth / 2, scale: Math.max(this.w / t.around, filled ? this.h / t.northSouth : 0) };
    this.hold();
    this.draw();
  }

  hold() {
    const t = this.world?.told;
    if (!t || !this.w) return;
    const v = this.view;
    v.scale = Math.min(1.6, Math.max(v.scale, this.w / t.around));
    const half = this.h / 2 / v.scale, north = t.south + t.northSouth + 3000, south = t.south - 3000;
    v.z = half * 2 > north - south ? (north + south) / 2 : Math.min(north - half, Math.max(south + half, v.z));
    v.x = ((((v.x - t.west) % t.around) + t.around) % t.around) + t.west;
  }

  go(x, z, metres) {
    const from = { ...this.view }, to = { x: this.near(x), z, scale: metres ? Math.min(this.w, this.h) / metres : from.scale }, begun = performance.now(), takes = matchMedia('(prefers-reduced-motion: reduce)').matches ? 1 : 650;
    const step = (now) => {
      const t = Math.min(1, (now - begun) / takes), e = t * t * (3 - 2 * t);
      this.view = { x: from.x + (to.x - from.x) * e, z: from.z + (to.z - from.z) * e, scale: Math.exp(Math.log(from.scale) + (Math.log(to.scale) - Math.log(from.scale)) * e) };
      if (t === 1) this.hold();
      this.draw();
      if (t < 1) requestAnimationFrame(step);
      else this.settled?.();
    };
    requestAnimationFrame(step);
  }

  near(x) {
    const { around } = this.world.told;
    return this.view.x + ((((x - this.view.x + around / 2) % around) + around) % around) - around / 2;
  }

  X = (x) => this.w / 2 + (this.near(x) - this.view.x) * this.view.scale;
  Z = (z) => this.h / 2 - (z - this.view.z) * this.view.scale;

  under(px, py) {
    const v = this.view, t = this.world.told, x = v.x + (px - this.w / 2) / v.scale;
    return { x: ((((x - t.west) % t.around) + t.around) % t.around) + t.west, z: v.z - (py - this.h / 2) / v.scale };
  }

  islandAt(px, py) {
    let best = null, least = 1;
    for (const i of this.world.islands.values()) {
      const off = Math.hypot(this.X(i.x) - px, this.Z(i.z) - py) / Math.max(14, i.land * 1.25 * this.view.scale + 6);
      if (off < least) [best, least] = [i, off];
    }
    return best;
  }

  fingers() {
    const c = this.canvas, down = new Map();
    let moved = 0, gap = 0;
    const at = (e) => {
      const r = c.getBoundingClientRect();
      return [e.clientX - r.left, e.clientY - r.top];
    };
    const zoom = (px, py, by) => {
      const v = this.view, x = v.x + (px - this.w / 2) / v.scale, z = v.z - (py - this.h / 2) / v.scale;
      v.scale = Math.min(1.6, Math.max(v.scale * by, this.w / this.world.told.around));
      v.x = x - (px - this.w / 2) / v.scale;
      v.z = z + (py - this.h / 2) / v.scale;
      this.hold();
      this.draw();
    };
    this.zoom = (by) => {
      zoom(this.w / 2, this.h / 2, by);
      this.settled?.();
    };
    c.addEventListener('pointerdown', (e) => {
      if (!this.world?.told) return;
      c.setPointerCapture(e.pointerId);
      down.set(e.pointerId, at(e));
      if (down.size === 1) moved = 0;
      const [a, b] = [...down.values()];
      if (b) gap = Math.hypot(a[0] - b[0], a[1] - b[1]);
    });
    c.addEventListener('pointermove', (e) => {
      const was = down.get(e.pointerId);
      if (!was) return;
      const now = at(e);
      down.set(e.pointerId, now);
      const share = 1 / down.size, dx = (now[0] - was[0]) * share, dy = (now[1] - was[1]) * share;
      moved += Math.abs(dx) + Math.abs(dy);
      this.view.x -= dx / this.view.scale;
      this.view.z += dy / this.view.scale;
      const [a, b] = [...down.values()];
      if (b) {
        const wide = Math.hypot(a[0] - b[0], a[1] - b[1]);
        zoom((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, wide / Math.max(gap, 1));
        gap = wide;
      }
      this.hold();
      this.draw();
    });
    const up = (e) => {
      const was = down.get(e.pointerId);
      down.delete(e.pointerId);
      if (was && e.type === 'pointerup' && moved < 8 && down.size === 0) this.taps(this, this.islandAt(...was), this.under(...was));
      else this.settled?.();
    };
    c.addEventListener('pointerup', up);
    c.addEventListener('pointercancel', up);
    c.addEventListener('wheel', (e) => {
      if (!this.world?.told) return;
      e.preventDefault();
      zoom(...at(e), Math.exp(-e.deltaY * (e.deltaMode ? 0.05 : 0.0016)));
      clearTimeout(this.wheeled);
      this.wheeled = setTimeout(() => this.settled?.(), 250);
    }, { passive: false });
    c.addEventListener('keydown', (e) => {
      const by = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, 1], ArrowDown: [0, -1] }[e.key];
      if (by) {
        this.view.x += (by[0] * 80) / this.view.scale;
        this.view.z += (by[1] * 80) / this.view.scale;
        this.hold();
        this.draw();
      } else if (e.key === '+' || e.key === '=') this.zoom(1.4);
      else if (e.key === '-') this.zoom(1 / 1.4);
      else return;
      e.preventDefault();
    });
  }

  draw() {
    if (this.drawing) return;
    this.drawing = requestAnimationFrame(() => {
      this.drawing = 0;
      if (this.w) this.paint();
    });
  }

  line(points, closed = false) {
    const p = this.pen, { around } = this.world.told, s = this.view.scale, wide = around * s;
    let last = null, off = 0;
    const xs = points.map(([x]) => {
      if (last !== null) off += x - last > around / 2 ? -around : x - last < -around / 2 ? around : 0;
      last = x;
      return this.w / 2 + (x + off - this.view.x) * s;
    });
    let lo = Infinity, hi = -Infinity;
    for (const x of xs) [lo, hi] = [Math.min(lo, x), Math.max(hi, x)];
    p.beginPath();
    for (let k = Math.ceil(-hi / wide); lo + k * wide <= this.w; k++) {
      points.forEach(([, z], n) => p[n ? 'lineTo' : 'moveTo'](xs[n] + k * wide, this.Z(z)));
      if (closed) p.closePath();
    }
  }

  ring(x, z, round) {
    this.pen.beginPath();
    this.pen.arc(this.X(x), this.Z(z), Math.max(0.5, round * this.view.scale), 0, 7);
  }

  seen = (x, y, pad = 40) => x > -pad && y > -pad && x < this.w + pad && y < this.h + pad;

  words(text, x, y, { size = 13, serif = true, italic = false, colour = Ink.label, bold = false, must = false, middle = true } = {}) {
    const p = this.pen;
    p.font = `${italic ? 'italic ' : ''}${bold ? 600 : 400} ${size}px ${serif ? Serif : Sans}`;
    p.textAlign = middle ? 'center' : 'left';
    const wide = p.measureText(text).width, left = middle ? x - wide / 2 : x, box = [left - 4, y - size, left + wide + 4, y + 5];
    if (!must && this.boxes.some((b) => box[0] < b[2] && box[2] > b[0] && box[1] < b[3] && box[3] > b[1])) return false;
    this.boxes.push(box);
    p.lineJoin = 'round';
    p.strokeStyle = Ink.edge;
    p.lineWidth = 3;
    p.strokeText(text, x, y);
    p.fillStyle = colour;
    p.fillText(text, x, y);
    return true;
  }

  paint() {
    const p = this.pen, world = this.world;
    p.setTransform(this.sharp, 0, 0, this.sharp, 0, 0);
    p.fillStyle = Ink.sea;
    p.fillRect(0, 0, this.w, this.h);
    this.boxes = [];
    if (!world?.told) return;
    this.grid();
    if (this.on.belts && world.still) this.belts();
    if (this.on.streams && world.still) this.streams();
    if (this.on.ice && world.still) this.ice();
    if (this.on.whales && world.creatures) this.whales();
    if (this.on.lanes) this.lanes();
    if (this.on.reach) this.reaches();
    this.islands();
    if (this.on.pools && world.creatures) this.pools();
    if (this.on.towns) this.towns();
    if (this.on.legends) this.legends();
    if (this.on.empty) this.emptiest();
    if (this.on.storms && this.day) this.storms();
    if (this.on.light && this.day) this.light();
    if (this.on.wind && this.winds) this.wind();
    this.way();
    this.found();
    if (this.on.names) this.names();
    this.measure();
  }

  grid() {
    const p = this.pen, t = this.world.told, s = this.view.scale, step = [50000, 20000, 10000, 5000, 1000].find((m) => m * s < 170) ?? 1000;
    p.strokeStyle = Ink.faint;
    p.lineWidth = 1;
    p.beginPath();
    for (let x = Math.ceil((this.view.x - this.w / 2 / s) / step) * step; (x - this.view.x) * s < this.w / 2; x += step) {
      const X = Math.round(this.w / 2 + (x - this.view.x) * s) + 0.5;
      p.moveTo(X, Math.max(0, this.Z(t.south + t.northSouth)));
      p.lineTo(X, Math.min(this.h, this.Z(t.south)));
    }
    for (let z = Math.ceil(t.south / step) * step; z <= t.south + t.northSouth; z += step) {
      const Z = Math.round(this.Z(z)) + 0.5;
      p.moveTo(0, Z);
      p.lineTo(this.w, Z);
    }
    p.stroke();
    p.fillStyle = 'rgba(10,36,44,.55)';
    const north = this.Z(t.south + t.northSouth), south = this.Z(t.south);
    if (north > 0) p.fillRect(0, 0, this.w, north);
    if (south < this.h) p.fillRect(0, south, this.w, this.h - south);
  }

  belts() {
    const p = this.pen, { edges } = this.world.still.belts;
    p.strokeStyle = 'rgba(247,243,230,.45)';
    p.setLineDash([2, 6]);
    p.lineWidth = 1.5;
    p.lineCap = 'round';
    for (const e of edges) {
      this.line(e);
      p.stroke();
    }
    p.setLineDash([]);
    for (const s of this.world.still.belts.streams) {
      const [x, z] = s.way[Math.floor(s.way.length / 2)], X = this.w * 0.5, near = s.way.reduce((a, b) => (Math.abs(this.X(b[0]) - X) < Math.abs(this.X(a[0]) - X) ? b : a), [x, z]);
      this.words(s.trade ? 'trade wind, from the east-north-east' : 'return wind, from the west-south-west', X, this.Z(near[1]) - 14, { italic: true, size: 13 });
    }
  }

  streams() {
    const p = this.pen, still = this.world.still, s = this.view.scale;
    for (const { way, east } of still.belts.streams) {
      p.strokeStyle = 'rgba(150,226,226,.2)';
      p.lineWidth = Math.max(2, still.streamHalf * 2 * s);
      this.line(way);
      p.stroke();
      p.strokeStyle = p.fillStyle = 'rgba(200,244,240,.8)';
      p.lineWidth = 1.2;
      const every = 110 / s;
      for (let x = Math.ceil((this.view.x - this.w / 2 / s) / every) * every; (x - this.view.x) * s < this.w / 2; x += every) {
        const at = this.near(x), t = this.world.told, wx = ((((at - t.west) % t.around) + t.around) % t.around) + t.west, k = Math.min(way.length - 2, Math.floor((wx - way[0][0]) / (way[1][0] - way[0][0]))), u = (wx - way[k][0]) / (way[k + 1][0] - way[k][0]);
        this.arrow(this.w / 2 + (x - this.view.x) * s, this.Z(way[k][1] + (way[k + 1][1] - way[k][1]) * u), (east ? 1 : -1) * 22, (-(way[k + 1][1] - way[k][1]) / (way[1][0] - way[0][0])) * (east ? 22 : -22));
      }
    }
    if (s < 0.006) return;
    for (const [ax, az, bx, bz, wx, wz] of still.channels) {
      const X = (this.X(ax) + this.X(bx)) / 2, Y = (this.Z(az) + this.Z(bz)) / 2;
      if (this.seen(X, Y) && Math.abs(this.X(ax) - this.X(bx)) < this.w) this.arrow(X, Y, wx * 14, -wz * 14);
    }
  }

  arrow(x, y, dx, dy) {
    const p = this.pen, long = Math.hypot(dx, dy) || 1, head = Math.min(6, long * 0.4), [ux, uy] = [dx / long, dy / long];
    p.beginPath();
    p.moveTo(x - dx / 2, y - dy / 2);
    p.lineTo(x + dx / 2, y + dy / 2);
    p.lineTo(x + dx / 2 - (ux + uy * 0.6) * head, y + dy / 2 - (uy - ux * 0.6) * head);
    p.moveTo(x + dx / 2, y + dy / 2);
    p.lineTo(x + dx / 2 - (ux - uy * 0.6) * head, y + dy / 2 - (uy + ux * 0.6) * head);
    p.stroke();
  }

  ice() {
    const p = this.pen, still = this.world.still, wall = still.wall, north = this.world.told.south + this.world.told.northSouth, top = this.Z(north), foot = this.Z(still.iceFrom);
    if (foot < 0) return;
    const cold = p.createLinearGradient(0, top, 0, this.Z(still.coldFrom));
    cold.addColorStop(0, 'rgba(232,244,246,.42)');
    cold.addColorStop(1, 'rgba(232,244,246,0)');
    p.fillStyle = cold;
    p.fillRect(0, top, this.w, this.Z(still.coldFrom) - top);
    p.fillStyle = 'rgba(240,248,248,.75)';
    const thick = this.Z(still.iceThick);
    for (let k = 0; k < 260; k++) {
      const a = Math.sin(k * 127.1) * 43758.5, b = Math.sin(k * 311.7) * 24634.6, u = a - Math.floor(a), v = b - Math.floor(b), t = this.world.told;
      p.beginPath();
      p.arc(this.X(t.west + u * t.around), foot + (thick - foot) * Math.sqrt(v), 0.7 + (k % 3) * 0.5, 0, 7);
      p.fill();
    }
    const face = wall.map(([x, z]) => [this.X(x), this.Z(z)]).sort((a, b) => a[0] - b[0]);
    p.beginPath();
    p.moveTo(-10, top - 6);
    p.lineTo(-10, face[0][1]);
    for (const [X, Y] of face) p.lineTo(X, Y);
    p.lineTo(this.w + 10, face.at(-1)[1]);
    p.lineTo(this.w + 10, top - 6);
    p.fillStyle = Ink.ice;
    p.fill();
    this.words('the ice wall', this.w / 2, this.Z(wall[0][1]) + 16, { italic: true });
  }

  whales() {
    const p = this.pen;
    p.strokeStyle = 'rgba(191,230,234,.3)';
    p.setLineDash([1, 5]);
    p.lineWidth = 1.3;
    p.lineCap = 'round';
    for (const r of this.world.creatures.roads) {
      this.line(r);
      p.stroke();
    }
    p.setLineDash([]);
    if (!this.day) return;
    p.fillStyle = Ink.whale;
    const size = Math.min(9, 2.6 + this.view.scale * 90);
    for (const [x, z] of this.day.whales) {
      const X = this.X(x), Y = this.Z(z);
      if (!this.seen(X, Y)) continue;
      p.beginPath();
      p.ellipse(X, Y, size, size * 0.42, 0, 0, 7);
      p.moveTo(X + size * 0.8, Y);
      p.lineTo(X + size * 1.6, Y - size * 0.5);
      p.lineTo(X + size * 1.6, Y + size * 0.5);
      p.fill();
    }
  }

  lanes() {
    const p = this.pen;
    p.strokeStyle = Ink.line;
    p.setLineDash([7, 6]);
    p.lineWidth = 1.1;
    for (const l of this.world.told.lanes) {
      if (!l.way.length) continue;
      this.line(l.way);
      p.stroke();
    }
    p.setLineDash([]);
    p.fillStyle = Ink.label;
    const size = Math.min(1, 0.55 + this.view.scale * 35);
    for (const t of this.day?.traders ?? []) {
      const X = this.X(t.x), Y = this.Z(t.z), at = (x, y, first) => p[first ? 'moveTo' : 'lineTo'](X + x * size, Y + y * size);
      if (!this.seen(X, Y) || t.docked) continue;
      p.beginPath();
      at(0, -7, true);
      at(6, 2);
      at(0, 2);
      p.closePath();
      at(-6, 3.5, true);
      at(7, 3.5);
      at(3, 7);
      at(-3, 7);
      p.fill();
    }
  }

  reaches() {
    const p = this.pen, t = this.world.told;
    for (const [km, who] of [[t.raftReach, 'raft'], [t.canoeReach, 'canoe']]) {
      p.strokeStyle = Ink.label;
      p.lineWidth = 1.2;
      p.setLineDash([3, 5]);
      this.ring(...t.dock, km * 1000);
      p.stroke();
      p.setLineDash([]);
      this.words(`${km} km, a ${who}'s ask`, this.X(t.dock[0]), this.Z(t.dock[1] + km * 1000) - 5, { italic: true, size: 12 });
    }
    p.setLineDash([]);
  }

  islands() {
    const p = this.pen, s = this.view.scale;
    for (const i of this.world.islands.values()) {
      const X = this.X(i.x), Y = this.Z(i.z), made = this.world.made.get(i.key), half = (made?.reach ?? i.reach) * s;
      if (!this.seen(X, Y, half + 10)) continue;
      const picture = half * this.sharp > made?.n * 0.75 && made?.finePicture ? made.finePicture : made?.picture;
      if (picture) {
        p.imageSmoothingEnabled = true;
        p.imageSmoothingQuality = 'high';
        if (half < 3.5) {
          p.fillStyle = i.low ?? '#7c9b57';
          p.beginPath();
          p.arc(X, Y, Math.max(1.5, i.land * s), 0, 7);
          p.fill();
        }
        p.drawImage(picture, X - half, Y - half, half * 2, half * 2);
        if (this.on.depths && made.shoals) p.drawImage(made.shoals, X - half, Y - half, half * 2, half * 2);
      } else {
        p.fillStyle = i.low ?? '#7c9b57';
        p.globalAlpha = 0.7;
        p.beginPath();
        p.arc(X, Y, Math.max(2.2, i.land * s), 0, 7);
        p.fill();
        p.globalAlpha = 1;
      }
      if (this.on.places && made && s > 0.07) this.ashore(made);
      if (i.city) this.city(X, Y);
      else if (this.on.places && made?.sites?.some((q) => q.home) && s <= 0.07) {
        p.fillStyle = Ink.label;
        p.strokeStyle = Ink.edge;
        p.lineWidth = 1;
        p.beginPath();
        p.rect(X - 2, Y - 2, 4, 4);
        p.stroke();
        p.fill();
      }
      if (this.chosen === i.key) {
        p.strokeStyle = Ink.label;
        p.lineWidth = 2;
        p.beginPath();
        p.arc(X, Y, Math.max(12, i.land * 1.35 * s + 6), 0, 7);
        p.stroke();
      }
    }
  }

  city(X, Y) {
    const p = this.pen;
    p.fillStyle = Ink.city;
    p.strokeStyle = '#17383f';
    p.lineWidth = 1.5;
    p.beginPath();
    for (let k = 0; k < 10; k++) {
      const r = k % 2 ? 3.4 : 7.5, a = (k * Math.PI) / 5 - Math.PI / 2;
      p.lineTo(X + r * Math.cos(a), Y + r * Math.sin(a));
    }
    p.closePath();
    p.stroke();
    p.fill();
  }

  ashore(made) {
    const p = this.pen, s = this.view.scale;
    p.strokeStyle = 'rgba(250,240,214,.8)';
    p.lineWidth = Math.min(3, 1 + s * 2);
    for (const w of made.ways ?? []) {
      this.line(w.p);
      p.stroke();
    }
    for (const q of made.sites ?? []) {
      const X = this.X(q.x), Y = this.Z(q.z);
      if (!this.seen(X, Y)) continue;
      const r = q.tier === 'Great' ? 6 : q.tier === 'Major' ? 4.5 : 3;
      p.fillStyle = q.home || q.tier === 'Great' ? Ink.city : q.tier === 'Major' ? '#ffffff' : 'rgba(247,243,230,.85)';
      p.strokeStyle = '#17383f';
      p.lineWidth = 1.2;
      p.beginPath();
      if (q.home) p.rect(X - r, Y - r, 2 * r, 2 * r);
      else p.arc(X, Y, r, 0, 7);
      p.fill();
      p.stroke();
      if (s > (q.tier === 'Minor' ? 0.3 : 0.12)) this.words(q.home ? `a ${q.home}` : q.name, X, Y - r - 5, { size: 12, serif: false });
    }
    if (made.ship && s > 0.15) this.words('⚓', this.X(made.ship.x), this.Z(made.ship.z) + 5, { size: 15, serif: false });
  }

  pools() {
    const p = this.pen;
    p.strokeStyle = '#c8f4f0';
    p.lineWidth = 1.3;
    for (const [x, z] of this.world.creatures.pools) {
      const X = this.X(x), Y = this.Z(z);
      if (!this.seen(X, Y)) continue;
      p.beginPath();
      for (let a = 0; a < 11; a += 0.4) p.lineTo(X + a * 0.55 * Math.cos(a), Y + a * 0.55 * Math.sin(a));
      p.stroke();
    }
  }

  towns() {
    const p = this.pen;
    for (const t of this.world.told.towns) {
      p.lineWidth = 1.4;
      p.strokeStyle = Ink.city;
      p.setLineDash([3, 3]);
      this.ring(t.x, t.z, Math.max(t.reach, 3 / this.view.scale));
      p.stroke();
      p.setLineDash([]);
      if (this.view.scale > 0.02) this.words(t.key.replace(/-/g, ' '), this.X(t.x), this.Z(t.z) + 4, { size: 12, colour: Ink.city });
    }
  }

  legends() {
    for (const i of this.world.islands.values()) {
      if (!i.legends) continue;
      const X = this.X(i.x), Y = this.Z(i.z);
      if (this.seen(X, Y)) this.words(i.legends.join(', '), X, Y + Math.max(9, i.land * this.view.scale) + 12, { italic: true, size: 12, colour: '#ffe9a3' });
    }
  }

  emptiest() {
    const e = this.world.told.emptiest, p = this.pen;
    p.strokeStyle = Ink.label;
    p.setLineDash([2, 5]);
    p.lineWidth = 1.4;
    this.ring(e.x, e.z, e.off);
    p.stroke();
    p.setLineDash([]);
    this.words(`no shore within ${(e.off / 1000).toFixed(0)} km`, this.X(e.x), this.Z(e.z), { italic: true, must: true });
  }

  storms() {
    const p = this.pen, s = this.view.scale;
    for (const q of this.day.storms) {
      if (q.fade <= 0.02) continue;
      const X = this.X(q.x), Y = this.Z(q.z), r = Math.max(4, q.round * s);
      p.strokeStyle = `rgba(${Ink.storm},.55)`;
      p.lineWidth = 1.2;
      p.setLineDash([4, 4]);
      this.line(q.track);
      p.stroke();
      p.setLineDash([]);
      if (!this.seen(X, Y, r)) continue;
      if (q.on) {
        const g = p.createRadialGradient(X, Y, 0, X, Y, r);
        g.addColorStop(0, `rgba(${Ink.storm},${0.85 * q.fade})`);
        g.addColorStop(0.7, `rgba(${Ink.storm},${0.6 * q.fade})`);
        g.addColorStop(1, `rgba(${Ink.storm},0)`);
        p.fillStyle = g;
        p.beginPath();
        p.arc(X, Y, r, 0, 7);
        p.fill();
      }
      if (r > 16 && q.on) this.words(`${q.kind} storm`, X, Y + 4, { italic: true, size: 12 });
    }
  }

  light() {
    const p = this.pen, t = this.world.told, n = this.day.light.length, wide = (t.around / n) * this.view.scale, top = this.Z(t.south + t.northSouth), high = t.northSouth * this.view.scale;
    for (let k = 0; k < n; k++) {
      const sun = this.day.light[k], dark = Math.min(0.55, Math.max(0, (0.1 - sun) / 0.35) * 0.55);
      if (!dark) continue;
      const first = this.w / 2 + (t.west + (k * t.around) / n - this.view.x) * this.view.scale;
      p.fillStyle = `rgba(${Ink.night},${dark})`;
      for (const x of [first - t.around * this.view.scale, first, first + t.around * this.view.scale]) if (x < this.w && x + wide > 0) p.fillRect(Math.round(x), top, Math.round(x + wide) - Math.round(x), high);
    }
  }

  wind() {
    const p = this.pen, t = this.world.told, { around, north, winds } = this.winds, s = this.view.scale;
    p.strokeStyle = 'rgba(255,255,255,.85)';
    for (let j = 0; j < north; j++)
      for (let i = 0; i < around; i++) {
        const k = (j * around + i) * 3, X = this.X(t.west + ((i + 0.5) * t.around) / around), Y = this.Z(t.south + ((j + 0.5) * t.northSouth) / north);
        if (!this.seen(X, Y) || (s * t.around < 700 && (i + j) % 2)) continue;
        const [x, y] = [winds[k], winds[k + 1]], speed = Math.hypot(x, y);
        if (speed < 0.3) continue;
        const long = Math.min(30, 8 + speed * 1.7);
        p.lineWidth = Math.min(2.6, 0.8 + speed * 0.13);
        this.arrow(X, Y, (x / speed) * long, (-y / speed) * long);
      }
  }

  way() {
    const p = this.pen;
    if (this.passage?.way) {
      p.lineJoin = p.lineCap = 'round';
      for (const [colour, wide] of [['rgba(20,20,20,.35)', 6], [Ink.passage, 3]]) {
        p.strokeStyle = colour;
        p.lineWidth = wide;
        this.line(this.passage.way);
        p.stroke();
      }
      for (const m of this.passage.met) {
        if (m.kind === 'light' || m.kind === 'sight') continue;
        const X = this.X(m.x), Y = this.Z(m.z);
        p.fillStyle = m.kind === 'storm' ? '#4b4668' : m.kind === 'whales' ? Ink.whale : Ink.label;
        p.strokeStyle = '#17383f';
        p.lineWidth = 1;
        p.beginPath();
        p.arc(X, Y, 3.5, 0, 7);
        p.fill();
        p.stroke();
      }
    }
    (this.points ?? []).forEach((q, n) => {
      const X = this.X(q.x), Y = this.Z(q.z);
      p.fillStyle = Ink.passage;
      p.strokeStyle = '#fff';
      p.lineWidth = 2;
      p.beginPath();
      p.arc(X, Y, 9, 0, 7);
      p.fill();
      p.stroke();
      p.fillStyle = '#fff';
      p.font = `600 11px ${Sans}`;
      p.textAlign = 'center';
      p.fillText(n + 1, X, Y + 4);
    });
  }

  found() {
    const p = this.pen;
    for (const m of this.marks) {
      const X = this.X(m.x), Y = this.Z(m.z);
      if (!this.seen(X, Y)) continue;
      p.fillStyle = Ink.passage;
      p.strokeStyle = '#fff';
      p.lineWidth = 1.5;
      p.beginPath();
      p.moveTo(X, Y);
      p.bezierCurveTo(X - 12, Y - 15, X - 8, Y - 26, X, Y - 26);
      p.bezierCurveTo(X + 8, Y - 26, X + 12, Y - 15, X, Y);
      p.fill();
      p.stroke();
      p.fillStyle = '#fff';
      p.font = `600 11px ${Sans}`;
      p.textAlign = 'center';
      p.fillText(m.n, X, Y - 13);
      this.boxes.push([X - 10, Y - 28, X + 10, Y]);
    }
  }

  names() {
    const s = this.view.scale, all = [...this.world.islands.values()].filter((i) => this.seen(this.X(i.x), this.Z(i.z)));
    const weight = (i) => (i.key === this.chosen ? 1e9 : 0) + (i.city ? 1e8 : 0) + (i.handed ? 1e7 - i.key : 0) + (i.legends ? 3000 : 0) + i.land;
    for (const i of all.sort((a, b) => weight(b) - weight(a))) {
      const special = i.city || i.handed || i.key === this.chosen;
      if (!special && i.land * s < 4.5) continue;
      if (i.handed && s < 0.0085 && ![1, 6].includes(i.key)) continue;
      const Y = this.Z(i.z) + Math.max(i.city ? 11 : 6, i.land * s * 1.05) + 13;
      this.words(i.name, this.X(i.x), Y, { size: i.city ? 16 : special ? 14 : 13, bold: !!i.city });
      if (i.city && s > 0.004) this.words(i.cityKind, this.X(i.x), Y + 14, { size: 12, italic: true });
    }
  }

  measure() {
    const p = this.pen, s = this.view.scale, metres = [50000, 20000, 10000, 5000, 2000, 1000, 500, 200, 100].find((m) => m * s < 130) ?? 50, wide = metres * s, x = 16, y = this.h - 16 - (this.foot ?? 0);
    p.strokeStyle = p.fillStyle = Ink.label;
    p.lineWidth = 1.5;
    p.beginPath();
    p.moveTo(x, y - 5);
    p.lineTo(x, y);
    p.lineTo(x + wide, y);
    p.lineTo(x + wide, y - 5);
    p.stroke();
    this.words(metres >= 1000 ? `${metres / 1000} km` : `${metres} m`, x + 4, y - 7, { size: 12, serif: false, middle: false, must: true });
  }
}
