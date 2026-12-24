// What grows, lies and stands on an island, by the ten thousand: each kind's shape is sent once at three levels with a colour a corner, each plant is where its foot is, its turn and its size, and the graphics card lays them. Which plants are drawn, and how fine, is picked anew when the eye has moved or turned: near ones whole, far ones plain, and of the small ones far off only some, larger, so that a hillside of flowers stays a hillside of flowers. What is hard to walk through is handed to the body as triangles, a square at a time.
import { linked, program, told, within } from './gl.js';
import { Leafage, Leaves } from './leaves.js';
import * as shaders from './shaders.js';

const Square = 16, Hard = /^(GiantCap|Puffball|ShelfStump|WhaleRibs|Backbone|JawGate|Seat|Hearth|WindWall|Cairn|CinderStones|SulphurVent|BankLedge|DeadThorn|BrushTree|StormLeft|WarmPools|Driftwood|Palm|Oak|Birch|RedPine|GreyStones|Sarsen|FallenPalm|RottenPalm|Forest|HillTree|Candlenut|Bamboo|Ironwood|ButtressTree|Pandanus|TreeFern|TreeHeliotrope|TropicalAlmond|BeachMahogany|Breadfruit|TallTree|MossLog|Worn|Peg|Pole)/, Lies = /^(Driftwood|StormLeft|FallenPalm|RottenPalm)/, Alike = /^(BoneCrust|Fireweed|CinderStones|BrushTree|DeadThorn|StepLog|Cairn|Bracken|GlowMoss|BankMoss|BankLedge|WetStreak|LaidBranch|ShelfStump|Marram|SeaKale|AirKelp|KelpHeap|Backbone|WoodFern|HillTree|Candlenut|Bamboo|ButtressTree|Taro|Ironwood|SwordGrass|Naupaka|TreeFern|Pandanus|Ginger|Palm|SpiderLily|RowWater|HillBush|Orchid|Husks|TreeHeliotrope|TropicalAlmond|BeachMahogany|MossLog|Croton|FallenFruit) /, Round = 24;
const PalmsWholeTo = 100, PalmsSooner = 0.42, AmongPeople = 0.6;
const hashed = (n) => ((Math.imul(n ^ (n >>> 13), 0x5bd1e995) >>> 8) & 0xffff) / 65536;

function fewer(all, most) {
  const filled = all.flatMap(([k, lists]) => lists.map((list, l) => ({ lists, l, held: l < 2 && k.reach * k.most > 2.5 })).filter((o) => o.lists[o.l].length));
  let left = filled.length;
  for (const { lists, l, held } of filled.sort((a, b) => a.lists[a.l].length - b.lists[b.l].length)) {
    if (left <= most) return;
    if (held) continue;
    const to = [l + 1, l - 1, l + 2, l - 2].find((o) => lists[o]?.length);
    if (to === undefined) continue;
    for (const v of lists[l]) lists[to].push(v);
    lists[l].length = 0;
    lists.seen[to] += lists.seen[l];
    left--;
  }
}

const asks = (level) => (level.tris ? 1 : 0) + (level.leaf ? 1 : 0);

function smallest(all, most) {
  const filled = all.flatMap(([k, lists]) => lists.map((list, l) => ({ lists, l, draws: asks(k.levels[l]), seen: lists.seen[l] })).filter((o) => o.lists[o.l].length)).sort((a, b) => a.seen / a.draws - b.seen / b.draws);
  let left = filled.reduce((n, o) => n + o.draws, 0);
  for (const { lists, l, draws } of filled) {
    if (left <= most) return;
    lists[l] = [];
    left -= draws;
  }
}

export class Plants {
  constructor(town) {
    const f = town.facts.flora, s = town.section('flora-shapes'), p = town.section('flora-places'), n = f.corners, m = f.places;
    Object.assign(this, { said: f, kinds: [], n, m });
    this.corners = new Uint8Array(n * 16);
    for (let i = 0; i < n; i++) {
      for (let k = 0; k < 3; k++) {
        this.corners[i * 16 + k * 2] = s[k * n + i];
        this.corners[i * 16 + k * 2 + 1] = s[(k + 3) * n + i];
      }
      this.corners.set(s.subarray(n * 6 + i * 8, n * 6 + i * 8 + 8), i * 16 + 8);
    }
    const t = f.faces * 3, from = n * 14;
    this.tris = new Uint16Array(t);
    for (let i = 0; i < t; i++) this.tris[i] = s[from + i] | (s[from + t + i] << 8);
    this.places = new Float32Array(m * 9);
    const wide = (k, i) => p[k * m + i] | (p[(k + 3) * m + i] << 8), small = (k, i) => ((p[k * m + i] << 24) >> 24) / 127;
    this.leafage = f.leafFaces ? new Leafage(town) : null;
    let corner = 0, face = 0;
    for (const k of f.kinds) {
      const kind = { ...k, cells: [], glow: null, levels: k.levels.map((l) => {
        const own = { ...l, to: l.to > PalmsWholeTo && l.to < 1e3 && k.name.startsWith('Palm ') ? l.to * PalmsSooner : l.to, corner, face, whole: l.tris + (l.leaf?.tris ?? 0) };
        corner += l.corners;
        face += l.tris;
        return own;
      }) };
      let reach = 0;
      for (let i = 0, o = kind.levels[0].corner * 16; i < kind.levels[0].corners; i++, o += 16) for (let c = 0; c < 3; c++) reach = Math.max(reach, Math.abs((this.corners[o + c * 2] | (this.corners[o + c * 2 + 1] << 8)) - 32768) * k.step);
      kind.reach = Math.max(reach, kind.levels[0].leaf ? this.leafReach(kind) : 0);
      const by = new Map();
      for (let i = k.first; i < k.first + k.count; i++) {
        const o = i * 9, q = [small(6, i), small(7, i), small(8, i)];
        this.places.set([wide(0, i) / f.grain, wide(1, i) / f.rise - 40, wide(2, i) / f.grain, (p[9 * m + i] / 255) * k.most, ...q, (p[10 * m + i] / 255) * k.most, (p[11 * m + i] / 255) * k.most], o);
        const x = this.places[o], y = this.places[o + 1], z = this.places[o + 2], key = Math.floor(x / Square) * 4096 + Math.floor(z / Square), far = reach * Math.max(this.places[o + 3], this.places[o + 7]);
        let c = by.get(key);
        if (!c) by.set(key, (c = { own: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] }));
        c.own.push(i);
        [x, y, z].forEach((v, a) => {
          c.lo[a] = Math.min(c.lo[a], v - far);
          c.hi[a] = Math.max(c.hi[a], v + far);
        });
      }
      kind.cells = [...by.values()].map((c) => ({ ...c, own: Uint32Array.from(c.own) }));
      this.kinds.push(kind);
    }
    for (const k of this.kinds) k.as = Alike.test(k.name) ? this.kinds.find((o) => o.name.split(' ')[0] === k.name.split(' ')[0]) : k;
    this.cells = this.squares();
  }

  squares() {
    const by = new Map();
    this.kinds.forEach((k, which) => {
      if (!Hard.test(k.name)) return;
      for (let i = k.first; i < k.first + k.count; i++) {
        const [x, y, z, size, , , , high] = this.places.subarray(i * 9, i * 9 + 9), key = `${Math.floor(x / Round)},${Math.floor(z / Round)}`, r = k.reach * Math.max(size, high);
        if (!by.has(key)) by.set(key, { flora: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] });
        const c = by.get(key);
        c.flora.push([which, i]);
        [x, y, z].forEach((v, a) => {
          c.lo[a] = Math.min(c.lo[a], v - r);
          c.hi[a] = Math.max(c.hi[a], v + r);
        });
      }
    });
    return [...by.values()];
  }

  leafReach(kind) {
    const { corner, corners } = kind.levels[0].leaf, c = this.leafage.corners;
    let reach = 0;
    for (let o = corner * 24; o < (corner + corners) * 24; o += 24) for (let a = 0; a < 3; a++) reach = Math.max(reach, Math.abs((c[o + a * 2] | (c[o + a * 2 + 1] << 8)) - 32768) * kind.step);
    return reach;
  }

  corner(k, level, v) {
    const o = (level.corner + v) * 16, c = this.corners;
    return [0, 1, 2].map((a) => ((c[o + a * 2] | (c[o + a * 2 + 1] << 8)) - 32768) * k.step);
  }

  triangles(cell) {
    const out = [];
    for (const [which, i] of cell.flora) {
      const k = this.kinds[which], level = k.levels[/^(Seat|Hearth|WarmPools|WhaleRibs)/.test(k.name) ? 0 : Math.min(1, k.levels.length - 1)], at = this.stood(k, level, i);
      for (let t = 0; t < level.tris * 3; t++) {
        const v = this.tris[level.face * 3 + t] * 3;
        out.push(at[v], at[v + 1], at[v + 2]);
      }
    }
    return Float32Array.from(out);
  }

  stood(k, level, i) {
    const p = this.places.subarray(i * 9, i * 9 + 9), at = new Float32Array(level.corners * 3), [qx, qy, qz] = p.subarray(4, 7), qw = Math.sqrt(Math.max(0, 1 - qx * qx - qy * qy - qz * qz));
    for (let v = 0; v < level.corners; v++) {
      const c = this.corner(k, level, v), x = c[0] * p[3], y = c[1] * p[7], z = c[2] * p[8], tx = 2 * (qy * z - qz * y), ty = 2 * (qz * x - qx * z), tz = 2 * (qx * y - qy * x);
      at.set([p[0] + x + qw * tx + qy * tz - qz * ty, p[1] + y + qw * ty + qz * tx - qx * tz, p[2] + z + qw * tz + qx * ty - qy * tx], v * 3);
    }
    return at;
  }

  picked(eye, seen, can, share = 1, only = null) {
    let triangles = 0, many = 0;
    const by = new Map();
    for (const k of this.kinds) {
      if (only && !only(k)) continue;
      const tall = k.reach * k.most, sparse = tall < 1.6, reaches = k.levels.map((l, i) => l.to * can.flora * share * (i === k.levels.length - 1 && sparse ? 1 : 1)), last = Math.min(reaches.at(-1), can.floraTo * (tall > 3 ? 4 : 1)), own = can.floraFew ? k.as : k, lists = by.get(own) ?? Object.assign(k.levels.map(() => []), { seen: k.levels.map(() => 0) });
      by.set(own, lists);
      if (tall > 2.5 && reaches.length > 2) reaches[1] = Math.max(reaches[1], 26);
      for (const c of k.cells) {
        const far = Math.hypot(...[0, 1, 2].map((a) => Math.max(c.lo[a] - eye[a], 0, eye[a] - c.hi[a])));
        if (far > last || (seen && !within(seen, c.lo, c.hi))) continue;
        for (const i of c.own) {
          const o = i * 9, d = Math.hypot(this.places[o] - eye[0], this.places[o + 1] - eye[1], this.places[o + 2] - eye[2]);
          if (d > last) continue;
          let l = 0;
          while (l < reaches.length - 1 && d > reaches[l]) l++;
          let grows = 1;
          if (sparse && d > can.floraAll * share) {
            const kept = Math.max(0.05, (can.floraAll * share / d) ** 1.5);
            if (hashed(i) > kept) continue;
            grows = Math.min(2.4, 1 / Math.sqrt(kept));
          }
          lists[l].push(i, grows);
          lists.seen[l] += (tall / Math.max(d, 3)) ** 2;
        }
      }
    }
    fewer([...by], can.floraDraws ?? 1e9);
    if (can.floraAsks) smallest([...by], can.floraAsks);
    const out = [...by].flatMap(([k, lists]) => lists.flatMap((list, l) => (list.length ? [{ k, level: k.levels[l], list }] : [])));
    for (const { level, list } of out) {
      triangles += (level.whole * list.length) / 2;
      many += list.length / 2;
    }
    return { out, triangles, many };
  }
}

export class Flora {
  constructor(gl, town, can) {
    const p = (this.plants = town.flora);
    Object.assign(this, { gl, can, few: town.facts.life ? AmongPeople : 1, s: linked(gl, program(gl, shaders.flora)), shade: linked(gl, program(gl, shaders.floraShade)), buffers: [gl.createBuffer(), gl.createBuffer()], sets: {}, glows: town.facts.flora.glows ?? {}, through: town.facts.flora.through ?? {} });
    gl.bindVertexArray(null);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, p.corners, gl.STATIC_DRAW);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, p.tris, gl.STATIC_DRAW);
    for (const name of ['seen', 'near', 'far']) this.sets[name] = { buffer: gl.createBuffer(), room: 0, drawn: [], vao: gl.createVertexArray() };
    this.bytes = p.corners.length + p.tris.byteLength;
    this.leaves = p.leafage ? new Leaves(gl, p.leafage, this.buffers, can.floraFew) : null;
  }

  gone() {
    this.leaves?.gone();
    for (const b of [...this.buffers, ...Object.values(this.sets).map((s) => s.buffer)]) this.gl.deleteBuffer(b);
    for (const s of Object.values(this.sets)) this.gl.deleteVertexArray(s.vao);
  }

  held() {
    return this.bytes + (this.leaves?.bytes ?? 0) + Object.values(this.sets).reduce((n, s) => n + s.room * 4, 0);
  }

  put(name, picked) {
    const { gl } = this, set = this.sets[name], data = new Float32Array(picked.many * 9), places = this.plants.places;
    let at = 0;
    set.drawn = picked.out.map(({ k, level, list }) => {
      const from = at;
      for (let i = 0; i < list.length; i += 2, at++) {
        const o = list[i] * 9, g = list[i + 1], t = at * 9;
        for (let c = 0; c < 9; c++) data[t + c] = places[o + c];
        data[t + 3] *= g;
        data[t + 7] *= 1 + (g - 1) * 0.4;
        data[t + 8] *= g;
      }
      return { k, level, from, count: list.length / 2 };
    });
    gl.bindBuffer(gl.ARRAY_BUFFER, set.buffer);
    if (data.length > set.room) {
      set.room = Math.ceil(data.length * 1.3);
      gl.bufferData(gl.ARRAY_BUFFER, set.room * 4, gl.DYNAMIC_DRAW);
    }
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, data);
  }

  picks(eye, cam, wider) {
    const w = this.was, turned = w && cam.f[0] * w.f[0] + cam.f[1] * w.f[1] + cam.f[2] * w.f[2];
    if (w && Math.hypot(eye[0] - w.eye[0], eye[1] - w.eye[1], eye[2] - w.eye[2]) < 0.8 && turned > 0.996 && w.wider === wider.key) return;
    this.was = { eye: [...eye], f: [...cam.f], wider: wider.key };
    let picked;
    for (let share = 1; share > 0.12; share *= 0.88) if ((picked = this.plants.picked(eye, wider.seen, this.can, share)).triangles < this.can.floraMost * this.few) break;
    this.put('seen', picked);
  }

  call(s, name, all, counted, wanted = () => true) {
    const { gl } = this, set = this.sets[name];
    gl.useProgram(s.p);
    told(gl, s, all);
    gl.bindVertexArray(set.vao);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    for (const d of set.drawn) {
      if (!d.level.tris || !wanted(d)) continue;
      gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
      const o = d.level.corner * 16;
      [0, 1, 2].forEach((i) => gl.enableVertexAttribArray(i));
      gl.vertexAttribPointer(0, 3, gl.UNSIGNED_SHORT, false, 16, o);
      gl.vertexAttribPointer(1, 3, gl.BYTE, true, 16, o + 8);
      gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, 16, o + 11);
      gl.enableVertexAttribArray(6);
      gl.vertexAttribPointer(6, 1, gl.UNSIGNED_BYTE, true, 16, o + 15);
      gl.bindBuffer(gl.ARRAY_BUFFER, set.buffer);
      for (const [i, size, at] of [[3, 4, 0], [4, 4, 16], [5, 1, 32]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, gl.FLOAT, false, 36, d.from * 36 + at);
        gl.vertexAttribDivisor(i, 1);
      }
      const glow = this.glows[d.k.name] ?? this.glows[d.k.name.split(' ')[0]] ?? [0, 0, 0, 0];
      told(gl, s, { through_: this.through[d.k.name.split(' ')[0]] ?? [0, 0, 0, 0], step_: d.k.step, tall: d.k.reach, glowing_: glow, lies: Lies.test(d.k.name) ? 1 : 0 });
      gl.drawElementsInstanced(gl.TRIANGLES, d.level.tris * 3, gl.UNSIGNED_SHORT, d.level.face * 6, d.count);
      counted.triangles += d.level.tris * d.count;
      counted.draws++;
    }
    gl.bindVertexArray(null);
  }

  draw(all, counted) {
    this.call(this.s, 'seen', all, counted);
    this.leaves?.call('seen', this.sets.seen, 'seen', all, counted);
  }

  mirrored(all, counted) {
    let left = (this.can.floraFew ? 24e3 : 6e4) * this.few, draws = this.can.floraFew ? 2 : 99;
    const chosen = new Set(this.sets.seen.drawn.filter((d) => d.k.reach * d.k.most > 3 && (d.level !== d.k.levels[0] || d.k.levels.length === 1) && (left -= d.level.whole * d.count) > 0 && draws-- > 0));
    this.call(this.s, 'seen', all, counted, (d) => chosen.has(d));
    this.leaves?.call('seen', this.sets.seen, 'seen', all, counted, (d) => chosen.has(d));
  }

  casts(which, seen, middle, half, sunWay) {
    const { drawn } = this.sets[which], near = which === 'near', can = { floraFew: true, flora: near ? 0.6 : 0, floraTo: near ? half * 1.6 : 1e4, floraAll: 1e9 }, counted = { triangles: 0, draws: 0 };
    drawn.length = 0;
    const picked = this.plants.picked(middle, seen, near ? can : { ...can, flora: 1 }, 1, (k) => k.shadow && (near || k.reach * k.most > 2.5));
    if (!near) for (const o of picked.out) o.level = o.k.levels.at(-1);
    this.put(which, picked);
    this.call(this.shade, which, { seen, clock: 0 }, counted);
    this.leaves?.call('shade', this.sets[which], which, { seen, clock: 0, sunWay }, counted);
    return counted;
  }
}
