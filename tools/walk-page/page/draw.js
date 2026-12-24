// Draws a town: its squares near, plain or far by how far off they stand, its rooms when one is close, the ground in patches, grass round the eye, people of the hour, the water with the town upside down in it, the sky, and halos round the lamps. The sun's shadows are two pictures, one of the whole town and a sharp one round the eye, drawn again only when the sun or the eye has moved.
import { Heaven, askedFor } from './heaven.js';
import { program, linked, told, texture, pictured, eyeMatrix, mirrored, sunMatrix, farthest, within } from './gl.js';
import { Crowd } from './people.js';
import { Brook, carved, Flying, Heave, HeaveWide, looksUp } from './alive.js';
import { nighted, tints, turns } from './nights.js';
import { Fall, Surf, Vista } from './afar.js';
import { Flora } from './flora.js';
import { Gorge } from './gorge.js';
import { Crown } from './crown.js';
import { flatGrains } from './grains.js';
import { Heat } from './heat.js';
import { Motes } from './motes.js';
import { Snails } from './snails.js';
import { Whale } from './whale.js';
import { Terns } from './terns.js';
import { Ropes } from './ropes.js';
import { Peak } from './peak.js';
import { WayUp, aired } from './wayup.js';
import * as shaders from './shaders.js';
import { airBox, hourAt, linear, rekindled, roomsOf } from './light.js';
import { kindledIn } from './evening.js';
import { Stride } from './town.js';

const Masonry = /^kit\.(rubble|pumicewarm|cob|dulled|smoked|ashstone)$/;
const PhoneMost = [245e3, 92], PaintsIn = 0.7;
const Clear = { band: [0, -9e5, 0, 85], bandDim: [0, 0, 0, 0], bandLit: [0, 0, 0, 34], bandFalls: 0, bandGone: 0, cloudScreen: [1, 1, 0] };
const NearHalf = 34, FolkHalf = 20;
const away = (cell, eye) => (cell.moves ? 0 : 1) * Math.hypot(...[0, 1, 2].map((c) => Math.max(cell.lo[c] - eye[c], 0, eye[c] - cell.hi[c])));

function dimmed(h, by) {
  if (!(by < 1)) return h;
  for (const k of ['sunLight', 'mean', 'rise', 'bend', 'high', 'low', 'glow']) if (h[k]?.map) h[k] = h[k].map((v, i) => (i < 3 ? v * (k === 'sunLight' ? by * by : by) : v));
  return h;
}

export class Drawn {
  constructor(canvas, small, beside = null) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance' }));
    if (!gl) throw new Error('This browser cannot draw the town (it has no WebGL2).');
    this.canvas = canvas;
    this.small = small;
    this.tight = 1;
    this.can = { nearTo: small ? 26 : 44, plainTo: small ? 95 : 190, roomsTo: small ? 9 : 24, nearMost: small ? 56e3 : 520e3, plainMost: small ? 40e3 : 340e3, allMost: small ? 130e3 : Infinity, patch: small ? 64 : 32, tile: small ? 11 : 6, grassTo: small ? 21 : 36, deep: small ? 16 : 24, shade: small ? 1280 : 4096, near: small ? 1024 : 2048, grass: small ? 0.45 : 1, folk: small ? 512 : 1024, folkNear: small ? 9 : 20, folkWhole: small ? 4.5 : 12, wholeMost: small ? 1 : 10, folkMost: small ? 4 : 30, folkTo: small ? 80 : 120, mirror: small ? 0.35 : 0.5, flora: small ? 0.5 : 1, floraTo: small ? 130 : 420, floraAll: small ? 17 : 48, floraFew: small, floraDraws: small ? 19 : 200, floraMost: small ? 112e3 : 2.9e5 };
    this.names = ['town', 'room', 'shade', 'ground', 'grass', 'sky', 'water', 'halo', 'smoke', 'shine', ...(small ? [] : ['hides'])];
    this.programs = beside?.programs ?? Object.fromEntries(this.names.map((n) => [n, program(gl, shaders[n])]));
    gl.enable(gl.DEPTH_TEST);
    gl.depthFunc(gl.LEQUAL);
    gl.frontFace(gl.CW);
    this.grains = beside?.grains ?? flatGrains(gl);
    this.counted = { triangles: 0, draws: 0 };
    this.shadows = beside ? { ...beside.shadows, far: this.map(small ? 1024 : 2048) } : { far: this.map(this.can.shade), near: this.map(this.can.near), folk: this.map(this.can.folk) };
  }

  airs(own) {
    const { gl } = this;
    if ((gl.airs ?? null) === own) return;
    gl.airs = own;
    this.crowd?.gone();
    this.crowd = this.ropes = null;
    this.programs = Object.fromEntries(this.names.map((n) => [n, program(gl, shaders[n])]));
  }

  map(size) {
    const gl = this.gl, picture = texture(gl, { wide: size, deep: size, inside: this.can.deep === 16 ? gl.DEPTH_COMPONENT16 : gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: this.can.deep === 16 ? gl.UNSIGNED_SHORT : gl.UNSIGNED_INT, filter: gl.LINEAR, compare: true }), into = gl.createFramebuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, into);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, picture, 0);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return { size, picture, into, seen: new Float32Array(16) };
  }

  peopled(folk) {
    if (this.crowd?.folk === folk) return;
    this.crowd?.gone();
    this.crowd = new Crowd(this.gl, folk, this.crowd?.programs);
  }

  take(town, place = '') {
    nighted(town, place);
    this.place = place;
    const gl = this.gl, f = town.facts;
    this.paint = null;
    this.paintedAt = null;
    this.airs(town.facts.peak?.way || this.mountain ? aired : null);
    for (const n of this.names) if (!this.programs[n].at) this.programs[n] = linked(gl, this.programs[n]);
    this.leave();
    this.town = town;
    this.own = [];
    const painted = [...f.looks, [0.42, 0.075, 0.03, 0.45, 0, 0], [0.7, 0.42, 0.12, 0.4, 0, 0], [0.01, 0.01, 0.01, 0.6, 0, 0]], Wide = f.paint ? 5 : 3, each = Wide * 4, data = new Float32Array(painted.length * each);
    painted.forEach((l, i) => data.set([l[0], l[1], l[2], l[3], l[4], l[5], 0, 0, ...(f.nightly?.[i] ?? l.slice(0, 3)), f.aloft && f.lookNames[i] === 'kit.cliffbare' ? 2 : (f.peak?.way ? /^(rock|stone)|drystone|rubble|cliff(bare|deep)|slate|travertine|ashstone|pumice/ : /^(rock|stone)/).test(f.lookNames[i] ?? '') || (f.aloft && Masonry.test(f.lookNames[i] ?? '')) || (f.grains && new RegExp(`^(${f.grains})$`).test(f.lookNames[i] ?? '')) ? 1 : 0], i * each));
    for (const { look, painting, much = 0 } of f.paint?.looks ?? []) {
      const { x, y, wide, deep, mean } = f.paint.paintings[painting], own = painted[look];
      data.set([x / f.paint.wide, y / f.paint.deep, wide / f.paint.wide, deep / f.paint.deep, ...mean.map((m, c) => own[c] / Math.max(m, 1e-4)), much], look * each + 12);
    }
    const kept = (t) => (this.own.push(t), t);
    this.looks = kept(texture(gl, { wide: Wide, deep: painted.length, inside: gl.RGBA32F, format: gl.RGBA, type: gl.FLOAT, data, filter: gl.NEAREST }));
    const box = airBox(town), solid = { wide: box.n[0], deep: box.n[1], high: box.n[2], inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR };
    this.air = { bytes: box.light.length * (this.small ? 1.13 : 2), boxFrom: box.from, boxSize: box.size, lampLight: kept(texture(gl, { ...solid, data: box.light })), lampWay: kept(texture(gl, { ...solid, ...(this.small ? halved(box) : { data: box.way }) })) };
    this.box = box.houses ? box : null;
    this.grids = town.grids.map((g) => {
      const slopes = new Float32Array(g.wide * g.deep * 2), h = g.heights;
      for (let j = 0, k = 0; j < g.deep; j++)
        for (let i = 0; i < g.wide; i++, k++) {
          const x0 = i ? k - 1 : k, x1 = i < g.wide - 1 ? k + 1 : k, z0 = j ? k - g.wide : k, z1 = j < g.deep - 1 ? k + g.wide : k;
          slopes[k * 2] = (h[x1] - h[x0]) / ((x1 - x0) * g.step);
          slopes[k * 2 + 1] = (h[z1] - h[z0]) / (((z1 - z0) / g.wide) * g.step);
        }
      return {
        grid: [g.x, g.z, g.step, 0], gridSize: [g.wide, g.deep], x1: g.x + (g.wide - 1) * g.step, z1: g.z + (g.deep - 1) * g.step, step: g.step,
        heights: kept(texture(gl, { wide: g.wide, deep: g.deep, inside: gl.R32F, format: gl.RED, type: gl.FLOAT, data: h, filter: gl.NEAREST })),
        slopes: kept(texture(gl, { wide: g.wide, deep: g.deep, inside: gl.RG16F, format: gl.RG, type: gl.FLOAT, data: slopes, filter: gl.LINEAR })),
        colours: kept(texture(gl, { wide: g.wide, deep: g.deep, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: g.colours, filter: gl.LINEAR })),
      };
    });
    const above = askedFor(f, location.hash);
    this.opens = () => this.town === town && (this.heaven ??= new Heaven(gl, above));
    if (this.waits || this.mountain) this.heaven = null;
    else if (above && this.heavenFor !== JSON.stringify(above)) Object.assign(this, { heavenFor: JSON.stringify(above), heaven: new Heaven(gl, above) });
    if (!above) Object.assign(this, { heavenFor: null, heaven: null });
    this.lawn = f.lawn ? this.lawned(f.lawn, kept) : null;
    this.heave = new Heave(town, f.heave);
    this.heaveMap = kept(texture(gl, { wide: HeaveWide, deep: HeaveWide, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, data: this.heave.map, filter: gl.LINEAR }));
    this.flying = new Flying(gl, town, place);
    this.brook = f.brook ? new Brook(gl, town, f.brook) : null;
    this.vista = f.vista ? new Vista(gl, town, !!f.coarse) : null;
    this.fall = f.fall ? new Fall(gl, town) : null;
    if (f.coarse) this.shadows.ring ??= this.map(this.small ? 1024 : 2048);
    this.ringWas = null;
    this.surf = f.surf ? new Surf(gl, town) : null;
    this.ropes ??= new Ropes(gl);
    this.flora = town.flora ? new Flora(gl, town, this.can) : null;
    this.gorge = town.gorge ? new Gorge(gl, town, this.small) : null;
    this.crown = f.aloft ? new Crown(gl, town, this.small) : null;
    this.holed(town, kept);
    this.peak = f.peak ? new (f.peak.way ? WayUp : Peak)(gl, town, this.small) : null;
    if (f.peak?.way) {
      this.peak.heaven = this.heaven;
      if (this.small) this.tight = 0.4;
    }
    this.heat = f.heat ? new Heat(gl, f.heat) : null;
    this.snails = f.snails ? new Snails(gl, town, f.snails, this.small) : null;
    this.motes = f.motes ? new Motes(gl, f.motes) : null;
    this.whale = f.whale ? new Whale(gl, { ...f.whale, up: f.water }) : null;
    this.terns = f.terns ? new Terns(gl, f.terns) : null;
    this.birds = this.perched(town);
    this.rooms = roomsOf(town);
    this.patches = this.patched(town);
    this.sheets ??= [64, 32, 16, 8].map((n) => this.sheet(n));
    this.blades ??= this.bladed();
    this.sea ??= this.seaLaid();
    this.lamps = this.lampLaid(town);
    this.smokes = this.smokeLaid(town);
    this.shines = this.shineLaid(town);
    this.sunWas = null;
    this.nearWas = null;
    this.pickedAt = null;
    this.seaFrom = null;
    this.crowd?.forget();
  }

  holed({ gorge }, kept) {
    const { gl, programs } = this;
    if (!gorge?.hole) return;
    const { wide, step, x, z } = gorge.said.hole;
    programs.holed ??= linked(gl, program(gl, shaders.holedGround));
    this.holes = { holes: kept(texture(gl, { wide, deep: wide, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, data: gorge.hole.map((v) => v * 255), filter: gl.NEAREST })), holeAt: [x, z, step] };
  }

  async paintedFrom(folder) {
    const { town } = this;
    if (!town.facts.paint) return;
    const r = await fetch(`${folder}/paint.webp`);
    if (!r.ok) throw new Error(`the paint did not come: ${r.status}`);
    const picture = await createImageBitmap(await r.blob(), { colorSpaceConversion: 'none', premultiplyAlpha: 'none' });
    if (this.town === town) this.paints(picture, performance.now() / 1000);
  }

  paints(picture, now) {
    this.paint = pictured(this.gl, picture, this.small ? 2 : 4);
    this.own.push(this.paint);
    this.paintBytes = picture.width * picture.height * 5.4;
    this.paintedAt = now;
  }

  leave() {
    const gl = this.gl;
    for (const t of this.own ?? []) gl.deleteTexture(t);
    for (const c of [...(this.town?.cells ?? []), ...(this.town?.wide ?? [])]) for (const m of c.made ?? []) this.drop(m);
    for (const r of this.rooms ?? []) this.drop(r.made);
    for (const b of this.birds ?? []) this.drop(b.mesh);
    for (const m of [this.flying?.bird, this.flying?.many, this.flying?.lights, this.vista, this.surf, this.fall, this.heat, this.snails, this.motes, this.whale, this.terns]) this.drop(m);
    this.flora?.gone();
    this.flora = null;
    this.gorge?.gone();
    this.crown?.gone();
    this.crown = null;
    this.gorge = null;
    this.peak?.gone();
    this.peak = null;
    this.drop(this.lamps);
    this.drop(this.smokes);
    this.drop(this.shines);
    this.town = null;
  }

  perched(town) {
    const c = carved(), n = c.at.length / 3, first = town.facts.looks.length;
    return (town.facts.birds ?? []).map(([x, y, z, turn = 0], i) => {
      const bytes = new ArrayBuffer(n * Stride), at = new Uint16Array(bytes), facing = new Int8Array(bytes), from = [x - 60, y - 60, z - 60], s = Math.sin(turn), k = Math.cos(turn);
      for (let v = 0; v < n; v++) {
        const [px, py, pz] = [c.at[v * 3], c.at[v * 3 + 1], c.at[v * 3 + 2]].map((q) => q * 1.35), [nx, ny, nz] = c.normal.slice(v * 3, v * 3 + 3);
        at.set([(60 + px * k + pz * s) / 0.002, (60 + py) / 0.002, (60 + pz * k - px * s) / 0.002, first + c.look[v]], (v * Stride) / 2);
        facing.set([(nx * k + nz * s) * 127, ny * 127, (nz * k - nx * s) * 127, 127], v * Stride + 8);
      }
      return { i, at: [x, y, z], from, found: 0, mesh: this.mesh({ bytes, tri: new Uint32Array(c.tri), from }) };
    });
  }

  held() {
    let sum = this.air.bytes + 1.1e6 + (this.gorge ? 4.3e6 : 0) + [this.can.shade, this.can.near, this.can.folk].reduce((n, x) => n + (x * x * this.can.deep) / 8, 0) + this.canvas.width * this.canvas.height * 8;
    for (const c of [...this.town.cells, ...this.town.wide]) for (const m of c.made ?? []) sum += m?.bytes ?? 0;
    for (const r of this.rooms) sum += r.made?.bytes ?? 0;
    for (const g of this.town.grids) sum += g.wide * g.deep * 12;
    if (this.paint) sum += this.paintBytes;
    return sum + (this.glass ? this.glass.wide * this.glass.deep * 8 : 0) + (this.crowd ? 3e6 : 0) + (this.flora?.held() ?? 0);
  }

  drop(m) {
    if (!m) return;
    this.gl.deleteVertexArray(m.vao);
    for (const b of m.buffers) this.gl.deleteBuffer(b);
  }

  mesh(laid) {
    const gl = this.gl, vao = gl.createVertexArray(), corners = gl.createBuffer(), order = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, corners);
    gl.bufferData(gl.ARRAY_BUFFER, laid.bytes, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 4, gl.UNSIGNED_SHORT, Stride, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 4, gl.BYTE, true, Stride, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 2, gl.SHORT, false, Stride, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, order);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, laid.tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, buffers: [corners, order], count: laid.tri.length, from: laid.from, bytes: laid.bytes.byteLength + laid.tri.byteLength };
  }

  sheet(n) {
    const gl = this.gl, at = [], tri = [], wide = n + 3;
    for (let j = 0; j < wide; j++)
      for (let i = 0; i < wide; i++) {
        const x = Math.min(Math.max(i - 1, 0), n), z = Math.min(Math.max(j - 1, 0), n);
        at.push(x / n, z / n, i === 0 || j === 0 || i === wide - 1 || j === wide - 1 ? 1.5 : 0);
      }
    for (let j = 0; j < wide - 1; j++)
      for (let i = 0; i < wide - 1; i++) {
        const k = j * wide + i;
        tri.push(k, k + wide + 1, k + 1, k, k + wide, k + wide + 1);
      }
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return { vao, count: tri.length };
  }

  patched(town) {
    const out = [];
    if (town.facts.aloft) return out;
    town.grids.forEach((g, which) => {
      const x1 = g.x + (g.wide - 1) * g.step, z1 = g.z + (g.deep - 1) * g.step, fine = this.grids[0], across = which ? Math.max(64, Math.ceil((g.wide * g.step) / 900) * 64) * (this.small ? 2 : 1) : this.small && town.flora ? 128 : this.can.patch;
      for (let z = g.z; z < z1; z += across)
        for (let x = g.x; x < x1; x += across) {
          if (which && x >= fine.grid[0] && z >= fine.grid[1] && x + across <= fine.x1 && z + across <= fine.z1) continue;
          let lo = 1e9, hi = -1e9;
          for (let j = 0; j <= across; j += g.step * 2)
            for (let i = 0; i <= across; i += g.step * 2) {
              const h = g.heights[Math.min(g.deep - 1, Math.round((z + j - g.z) / g.step)) * g.wide + Math.min(g.wide - 1, Math.round((x + i - g.x) / g.step))];
              lo = Math.min(lo, h);
              hi = Math.max(hi, h);
            }
          if (hi < town.facts.water - 3) continue;
          out.push({ which, patchAt: [x, z, across], lo: [x, lo - 1.5, z], hi: [x + across, hi + 0.5, z + across] });
        }
    });
    return out;
  }

  lawned({ x, z, step, wide, heights, grass }, kept) {
    const gl = this.gl, colours = new Uint8Array(wide * wide * 4);
    grass.forEach((g, k) => colours.set([66 + 26 * ((k * 7) % 5) / 5, 92 + 18 * ((k * 3) % 4) / 4, 34, g * 255], k * 4));
    return {
      grid: [x, z, step, 0], gridSize: [wide, wide], lo: [x, Math.min(...heights) - 1, z], hi: [x + wide * step, Math.max(...heights) + 1, z + wide * step], across: (wide - 1) * step,
      heights: kept(texture(gl, { wide, deep: wide, inside: gl.R32F, format: gl.RED, type: gl.FLOAT, data: new Float32Array(heights), filter: gl.NEAREST })),
      colours: kept(texture(gl, { wide, deep: wide, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: colours, filter: gl.LINEAR })),
    };
  }

  bladed() {
    const gl = this.gl, n = 9000, data = new Float32Array(n * 7);
    for (let i = 0; i < data.length; i++) data[i] = Math.random();
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 28, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    return { vao, n };
  }

  seaLaid() {
    const gl = this.gl, at = [], rings = [0, 40, 160, 600, 1500, 40000], sides = 24;
    for (let r = 0; r + 1 < rings.length; r++)
      for (let s = 0; s < sides; s++) {
        const P = (k, q) => [rings[k] * Math.cos((q / sides) * 6.28318530718), rings[k] * Math.sin((q / sides) * 6.28318530718)];
        at.push(...P(r, s), ...P(r + 1, s), ...P(r + 1, s + 1), ...P(r, s), ...P(r + 1, s + 1), ...P(r, s + 1));
      }
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 2, gl.FLOAT, false, 0, 0);
    gl.bindVertexArray(null);
    return { vao, count: at.length / 2 };
  }

  bySea(eye) {
    if (this.seaFrom && Math.hypot(eye[0] - this.seaFrom[0], eye[2] - this.seaFrom[2]) < 4) return this.nearSea;
    this.seaFrom = [...eye];
    this.nearSea = false;
    for (let far = 2; far <= 47 && !this.nearSea; far += 5) for (let k = 0; k < 16; k++) if (this.town.heightAt(eye[0] + far * Math.sin(k * 0.3927), eye[2] + far * Math.cos(k * 0.3927)) < this.town.facts.water) this.nearSea = true;
    return this.nearSea;
  }

  kindles(gone) {
    const { town, box, gl } = this, sets = town.facts.sets, lit = (house) => house < 0 || kindledIn(sets, house, box.houses.many, gone);
    if (!rekindled(town, box, lit)) return;
    const put = (picture, [wide, deep, high], data) => {
      gl.activeTexture(gl.TEXTURE0);
      gl.bindTexture(gl.TEXTURE_3D, picture);
      gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
      gl.texSubImage3D(gl.TEXTURE_3D, 0, 0, 0, 0, wide, deep, high, gl.RGBA, gl.UNSIGNED_BYTE, data);
    };
    put(this.air.lampLight, box.n, box.light);
    const way = this.small ? halved(box) : { wide: box.n[0], deep: box.n[1], high: box.n[2], data: box.way };
    put(this.air.lampWay, [way.wide, way.deep, way.high], way.data);
    this.drop(this.lamps);
    this.lamps = this.lampLaid(town);
  }

  lampLaid(town) {
    const gl = this.gl, l = town.facts.lamps.filter((o, i) => o.size > 0.16 && (!this.box || this.box.on[i])), data = new Float32Array(l.flatMap((o) => [...o.at, Math.min(o.size, 1), ...o.colour.map((c) => linear(c) * o.much)])), vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 28, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    return { vao, buffers: [buffer], n: l.length };
  }

  smokeLaid(town) {
    const gl = this.gl, data = [];
    for (const [x, y, z, reach, rise, lean, dark, glow] of town.facts.smokes) {
      const n = Math.round(Math.min(this.small ? 70 : 150, (town.facts.peak ? 58 : 16) + reach * (this.small ? 2.4 : 3)));
      for (let i = 0; i < n; i++) data.push(x, y, z, reach, rise, lean, dark, glow, i / n, Math.random(), Math.random());
    }
    if (!data.length) return null;
    const vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(data), gl.STATIC_DRAW);
    for (const [i, size, at] of [[0, 4, 0], [1, 4, 16], [2, 3, 32]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 44, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
    return { vao, buffers: [buffer], n: data.length / 11 };
  }

  shineLaid(town) {
    const gl = this.gl, at = [], put = (x, y, z, sx, sz, up, pane) => at.push(...[[-1, -1], [1, -1], [1, 1], [-1, -1], [1, 1], [-1, 1]].flatMap(([a, b]) => [x + sx * a, y + up * b, z + sz * a, pane]));
    for (const [x, y, z, sx, sz, deep, up, kind] of town.facts.shines ?? []) {
      const l = Math.hypot(sx, sz) || 1, nx = -sz / l, nz = sx / l;
      if (kind === 0) put(x, y, z, sx, sz, up, 1);
      else if (kind === 1) for (const k of [-1, 1]) {
        put(x + nx * deep * k, y, z + nz * deep * k, sx, sz, up, 0);
        put(x + (sx / l) * l * k, y, z + (sz / l) * l * k, nx * deep, nz * deep, up, 0);
      } else {
        const on = (i, j) => [x + sx * Math.cos(i * 0.7854) * Math.cos(j * 0.7854), y + up * Math.sin(j * 0.7854), z + sx * Math.sin(i * 0.7854) * Math.cos(j * 0.7854), 0];
        for (let i = 0; i < 8; i++) for (let j = -2; j < 2; j++) at.push(...on(i, j), ...on(i + 1, j), ...on(i + 1, j + 1), ...on(i, j), ...on(i + 1, j + 1), ...on(i, j + 1));
      }
    }
    if (!at.length) return null;
    const vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    gl.bindVertexArray(null);
    return { vao, buffers: [buffer], n: at.length / 4 };
  }

  shone(all) {
    if (!this.shines || all.lit < (this.crown ? 0.9 : 0.13)) return;
    const gl = this.gl, s = this.programs.shine;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    told(gl, s, { ...all, ...tints(this.place, all.lit) });
    gl.bindVertexArray(this.shines.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.shines.n);
    gl.disable(gl.BLEND);
    this.counted.draws++;
    this.counted.triangles += this.shines.n / 3;
  }

  smoked(all, cam) {
    if (!this.smokes) return;
    const gl = this.gl, s = this.programs.smoke;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    told(gl, s, { ...all, across: cam.r, upward: cam.u, smokeWay: this.smokeWay ?? [1, 0.25] });
    gl.bindVertexArray(this.smokes.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.smokes.n);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    this.counted.draws++;
  }

  laid(cell, level) {
    cell.made ??= [];
    return (cell.made[level] ??= this.mesh(this.town.lay(cell, level, false, !level && !this.small)));
  }

  fill(eye, ms, solid) {
    const began = performance.now(), waits = [];
    this.picks(eye);
    for (const c of this.town.cells) {
      const far = away(c, eye), near = c.near ? 1e9 : -100, plain = c.plain ? 1e9 : this.small ? -100 : this.plainOf(c);
      if (far < 4 && !c.hour && !c.solid) waits.push([far, c, -1]);
      if (far < plain + 30 && !c.made?.[1]) waits.push([far + 60, c, 1]);
      else if (far > plain + 90 && c.made?.[1]) {
        this.drop(c.made[1]);
        c.made[1] = undefined;
        this.sunWas = null;
      }
      if (c.near && !c.made?.[0]) waits.push([c.hour ? far + 8 : far, c, 0]);
      else if (!c.near && c.made?.[0] && far > (this.small ? 8 : this.can.nearTo + 30)) {
        this.drop(c.made[0]);
        c.made[0] = undefined;
      }
      if (c.solid && far > this.can.nearTo + 30) c.solid = undefined;
    }
    for (const w of this.town.wide) if (!w.made?.[2]) waits.push([away(w, eye) + 100, w, 2]);
    waits.sort((a, b) => a[0] - b[0]);
    for (const [, c, level] of waits) {
      if (performance.now() - began > ms) return waits.length;
      if (level > 0) this.laid(c, level);
      else if (level < 0) this.near(c, solid);
      else {
        this.laid(c, 0);
        this.nearWas = null;
      }
    }
    return 0;
  }

  weigh(c, level) {
    c.weight ??= [];
    return (c.weight[level] ??= c.parts.reduce((n, i) => n + (this.town.stirs.has(i) ? 0 : (this.town.shapes[this.town.facts.parts[i][0]].weight ??= this.town.shapes[this.town.facts.parts[i][0]].levels.map((l) => l.reduce((m, g) => m + (this.town.facts.dry && g.kind & 2 ? 0 : g.tri.length / 3), 0)))[level]), 0));
  }

  comes(bytes) {
    const { cells, parts } = this.town.more(bytes), far = new Set(this.town.facts.far ?? []);
    if (this.town.facts.coarse && !this.small) {
      this.drop(this.vista);
      this.vista = new Vista(this.gl, this.town);
      this.ringWas = null;
    }
    for (const c of cells) {
      if (c.made?.[0]) this.drop(c.made[0]);
      if (c.made) c.made[0] = undefined;
      if (c.made?.[1] && c.parts.some((i) => far.has(this.town.facts.parts[i][0]))) {
        this.drop(c.made[1]);
        c.made[1] = undefined;
        this.sunWas = null;
      }
      Object.assign(c, { solid: undefined, weight: undefined });
    }
    this.rooms.forEach((r, i) => {
      if (!parts.has(i) || !r.made) return;
      this.drop(r.made);
      r.made = null;
    });
    this.pickedAt = this.nearWas = null;
    if (this.gorge) this.sunWas = null;
    this.gorge?.forgets();
    this.crown?.forgets();
  }

  eased() {
    const { triangles = 0, draws = 0 } = this.counted ?? {}, over = triangles > PhoneMost[0] || draws > PhoneMost[1], was = this.tight;
    if (over) this.tight = Math.max(0.4, this.tight * 0.85);
    else if (this.tight < 1 && triangles < PhoneMost[0] * 0.7 && draws < PhoneMost[1] * 0.7 && this.pickedAt !== this.easedAt) this.tight = Math.min(1, this.tight * 1.1);
    if (over && this.tight !== was) this.pickedAt = null;
    this.easedAt = this.pickedAt;
  }

  picks(eye) {
    if (this.pickedAt && Math.hypot(...this.pickedAt.map((v, i) => v - eye[i])) < 1.5) return;
    this.pickedAt = [...eye];
    const all = this.town.cells.map((c) => [away(c, eye), c]).sort((a, b) => a[0] - b[0]);
    for (let least = 1; least > 0.3 && this.pickedIn(all, eye, least) > this.can.allMost * this.tight; ) least *= 0.7;
  }

  pickedIn(all, eye, share) {
    let near = this.can.nearMost * share * (this.crown && !this.small ? 2.2 : 1), plain = this.can.plainMost * this.tight, sum = 0;
    for (const [far, c] of all) {
      const fine = this.weigh(c, 0);
      c.near = far < this.can.nearTo * (c.wood ? 0.4 : 1) * (c.near ? 1.08 : 1) && (near >= fine || (far < 1 && fine < this.can.nearMost * 1.2));
      if (c.near) near -= fine;
      if (c.near) sum += fine;
      if (c.hour) c.plain = true;
    }
    for (const w of [...this.town.wide].sort((a, b) => away(a, eye) - away(b, eye))) {
      const bare = w.cells.reduce((n, c) => n + (c.near ? 0 : this.weigh(c, 1)), 0);
      w.off = !w.cells.some((c) => c.near) && (bare > plain || away(w, eye) > this.can.plainTo * this.tight * (w.wood ? 0.55 : 1));
      for (const c of w.cells) c.plain = !w.off;
      if (!w.off) plain -= bare;
      if (!w.off) sum += bare;
    }
    return sum;
  }

  nearOf(c) {
    return this.can.nearTo * (c.wood ? 0.4 : 1);
  }

  plainOf(c) {
    return this.can.plainTo * (c.wood ? 0.55 : 1);
  }

  near(c, solid) {
    if (c.solid || c.hour) return;
    solid.put(c, this.town.trodden(c));
  }

  call(m) {
    if (!m?.count) return;
    this.gl.bindVertexArray(m.vao);
    this.gl.drawElements(this.gl.TRIANGLES, m.count, this.gl.UNSIGNED_INT, 0);
    this.counted.triangles += m.count / 3;
    this.counted.draws++;
  }

  farShades(h, still) {
    if (!this.sunWas || h.sunLight[0] > 0.004) this.shades(h, this.middle ?? [0, 0, 0], still, true);
  }

  shades(h, eye, still, farOnly = false) {
    const gl = this.gl, { far, near } = this.shadows, s = this.programs.shade, roams = this.town.facts.peak?.way ? eye.map((v) => Math.round(v / 50) * 50) : null, key = `${h.sun.map((v) => v.toFixed(still ? 4 : 2))}${this.open}${roams ?? ''}`, g = this.grids[0];
    const cast = (map, half, middle, deep, level) => {
      map.seen = sunMatrix(h.sun, middle, half, deep);
      gl.bindFramebuffer(gl.FRAMEBUFFER, map.into);
      gl.viewport(0, 0, map.size, map.size);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      gl.useProgram(s.p);
      told(gl, s, { seen: map.seen });
      for (const c of this.town.cells) {
        if (c.hour && !this.stands(c)) continue;
        if (!within(map.seen, c.lo, c.hi)) continue;
        const m = c.made?.[level] ?? c.made?.[1];
        if (!m || (c.moves && (this.peak.lift || this.peak.hoist || this.peak.down > 0.01))) continue;
        told(gl, s, { from: m.from });
        this.call(m);
      }
      for (const w of this.town.wide) {
        if (!w.made?.[2] || w.cells.every((c) => c.made?.[1]) || !within(map.seen, w.lo, w.hi)) continue;
        told(gl, s, { from: w.made[2].from });
        this.call(w.made[2]);
      }
      if (this.flora) {
        const own = this.flora.casts(map === near ? 'near' : 'far', map.seen, middle, half);
        this.counted.triangles += own.triangles;
        this.counted.draws += own.draws;
      }
      this.gorge?.casts(map.seen, middle, map === near, this.counted);
      this.crown?.casts(map.seen, this.clockWas ?? 0, this.sharedWas ?? 0);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    };
    const was = { ...this.counted };
    if (!this.mountain && this.vista && this.town.facts.coarse && this.ringWas !== key) {
      const map = this.shadows.ring, half = this.town.facts.size * 0.52, c = (this.programs.cast ??= linked(gl, program(gl, shaders.cast)));
      map.seen = sunMatrix(h.sun, [this.town.facts.size / 2, 60, this.town.facts.size / 2], half, half + 300);
      gl.bindFramebuffer(gl.FRAMEBUFFER, map.into);
      gl.viewport(0, 0, map.size, map.size);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      gl.useProgram(c.p);
      told(gl, c, { seen: map.seen });
      this.vista.casts();
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
      this.ringWas = key;
    }
    if (this.sunWas !== key) {
      const half = roams ? 150 : Math.hypot(g.x1 - g.grid[0], g.z1 - g.grid[1]) / 2;
      cast(far, half, roams ?? [(g.grid[0] + g.x1) / 2, this.crown ? 50 : 8, (g.grid[1] + g.z1) / 2], half + (roams ? 260 : 60), 1);
      this.sunWas = key;
      this.nearWas = null;
    }
    if (farOnly) return void (this.counted = was);
    const middle = [Math.round(eye[0] / 6) * 6, Math.round(eye[1] / 6) * 6, Math.round(eye[2] / 6) * 6], place = `${middle}${key}`;
    if (this.nearWas !== place) {
      cast(near, NearHalf, middle, 260, 0);
      this.nearWas = place;
    }
    this.shadowed = { triangles: this.counted.triangles - was.triangles, draws: this.counted.draws - was.draws };
    this.counted = was;
  }

  folkShades(h, eye) {
    const gl = this.gl, map = this.shadows.folk, was = { ...this.counted };
    map.seen = sunMatrix(h.sun, [Math.round(eye[0]), Math.round(eye[1]), Math.round(eye[2])], FolkHalf, 90);
    gl.bindFramebuffer(gl.FRAMEBUFFER, map.into);
    gl.viewport(0, 0, map.size, map.size);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    this.crowd.draw('shade', { seen: map.seen }, (o) => o.far < FolkHalf * 1.4, this.counted, 2);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    this.shadowed.triangles += this.counted.triangles - was.triangles;
    this.counted = was;
  }

  mirror(wide, deep) {
    const gl = this.gl;
    if (this.glass?.wide === wide && this.glass.deep === deep) return this.glass;
    if (this.glass) {
      gl.deleteTexture(this.glass.picture);
      gl.deleteRenderbuffer(this.glass.depth);
      gl.deleteFramebuffer(this.glass.into);
    }
    const picture = texture(gl, { wide, deep, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, filter: gl.LINEAR }), into = gl.createFramebuffer(), depth = gl.createRenderbuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, into);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, picture, 0);
    gl.bindRenderbuffer(gl.RENDERBUFFER, depth);
    gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT24, wide, deep);
    gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, depth);
    return (this.glass = { wide, deep, picture, into, depth });
  }

  frame({ eye, way, fov, t, clock, still, figures = [], shared = clock, gone = null, roll = null, deep = null, also = [], skyTurn = [0, 0], flight = null }) {
    const mountain = flight ? null : this.mountain, over = mountain?.at() ?? [0, 0, 0], air = mountain?.way ?? this.peak, heaven = mountain ? mountain.heaven : flight ? null : this.heaven, high = (v) => v.map((c, i) => c + over[i]);
    const gl = this.gl, town = this.town, f = town.facts, h = dimmed(hourAt(f.hours, t), this.dims), fete = this.flying.much(clock), own = this.flying.fete, { width, height } = this.canvas;
    if (fete && own.lamps) h.lit = Math.max(h.lit, h.lit + (own.lamps - Math.min(h.lit, own.lamps) * 0.5) * fete);
    this.heave.deep = 1 + 0.6 * (own.eye ? fete : 0);
    this.open = !!own.eye && (fete > 0.3 || looksUp(shared));
    const keel = this.heave.keel(shared), aboard = this.heave.said?.lean ? this.heave.much(eye[0], eye[2]) : 0, up = aboard ? this.heave.turned([0, 1, 0], aboard, keel) : roll ?? [0, 1, 0];
    eye = this.heave.moves(eye, shared);
    if (aboard) way = this.heave.turned(way, aboard, keel);
    if (flight && !this.peak.under) flight.skies({ eye, way, up, fov, clock: shared % 7200, wide: width, deep: height, sun: h.sun, t, dusk: hourAt(f.hours, 1).sun });
    if (this.peak && !flight && !air.fades) this.peak.great = !!heaven?.stands;
    if (mountain) air.bank = mountain.bank(eye);
    air?.greys(h, high(eye), shared % 7200, t);
    if (this.small) this.eased();
    this.counted = { triangles: 0, draws: 0 };
    if (this.box && gone !== null) this.kindles(gone);
    if (!(flight && this.peak.under) && (!this.sunWas || h.sunLight[0] > 0.004)) this.shades(h, eye, still);
    mountain?.shades(h, still);
    this.mountain?.sunken(eye.map((v, i) => v + (this.mountain.at()[i])));
    this.sharedWas = shared;
    const under = !!flight && !!this.peak?.under, cam = eyeMatrix(eye, way, fov, width / height, under ? 0.5 : 0.07, under ? 42000 : this.mountain ? 4200 : this.crown ? 16000 : 1600, up);
    this.seen = cam.seen;
    this.basis = { eye, f: cam.f, r: cam.r, u: cam.u };
    const folks = this.crowd && figures.length > 0;
    if (folks) {
      this.crowd.take(figures.filter((f) => Math.hypot(f.at[0] - eye[0], f.at[2] - eye[2]) < this.can.folkTo), eye, cam.seen, this.can);
      if (h.sunLight[0] > 0.004 || !this.shadows.folk.seen[15]) this.folkShades(h, eye);
    }
    const all = {
      folkShade: this.shadows.folk.picture, folkSun: this.shadows.folk.seen, folks: folks ? 1 : 0,
      eye, clock, skyTurn, sunWay: h.sun, sunLight: h.sunLight, skyMean: h.mean, skyRise: h.rise, skyBend: h.bend, high: h.high, low: h.low, glow: h.glow, haze: [...h.haze, 0, 0], clouds: h.clouds, disc: f.disc ?? 0, discTint: h.tint ?? h.sunLight, ember: [...(h.ember ?? [0, 0, 0]), h.ember ? 1 : 0], doorAt: f.sets?.door ?? [0, 0, 0], hearth: [...(f.sets?.hearth ?? [0, 0, 0]), f.sets ? 6 + 22 * Math.max(0, Math.min(1, t - 0.9)) : 0], stars: h.stars?.[0] ?? 0, firstStar: [...(f.sets?.first ?? [0, 1, 0]), h.stars?.[1] ?? 0], dotted: ((fov * Math.PI) / 180 / height) * 1.1, kindles: this.box ? 1 : 0, bounces: f.bounces ?? 0, ringed: f.coarse ? 1 : 0, ringShade: (f.coarse ? this.shadows.ring : this.shadows.near).picture, ringSun: this.shadows.ring?.seen ?? this.shadows.near.seen,
      farShade: this.shadows.far.picture, nearShade: this.shadows.near.picture, farSun: this.shadows.far.seen, nearSun: this.shadows.near.seen, shadeStep: [1 / this.can.near, 1 / this.can.shade],
      heaveMap: this.heaveMap, heaveAt: this.heave.at, heave: this.heave.now(shared), keelAt: keel.at, keelLean: [...keel.way, keel.s, keel.c],
      ...this.air, flatGrains: this.grains, lamps: h.lit, lit: h.lit, turned: turns(h.lit), least: h.shade, plainly: this.small ? 1 : 0, looks: this.looks, sheet: this.paint ?? this.looks, painted: this.paint ? Math.min(1, (clock - this.paintedAt) / PaintsIn) : 0, sheetSize: this.town.facts.paint ? [this.town.facts.paint.wide, this.town.facts.paint.deep] : [1, 1], water: f.water, level: f.water, under: -1e4, back: cam.back,
    };
    if (this.crown) Object.assign(all, this.crown.told(all, t, shared), { tops: this.grids[0].colours, topsAt: this.grids[0].grid });
    if (air) {
      air.given(all);
      mountain?.sinks(all);
      all.clock = shared % 7200;
    }
    this.flora?.picks(eye, cam, { seen: eyeMatrix(eye, way, Math.min(fov + 22, 120), width / height, 0.07, 1600, up).seen, key: `${fov}${width}` });
    let sea = false;
    let shore = 1e9;
    for (const p of this.patches) if (p.lo[1] + 1.5 < f.water && within(cam.seen, p.lo, p.hi)) [sea, shore] = [true, Math.min(shore, away(p, eye))];
    if (f.open) [sea, shore] = [true, Math.min(shore, 40)];
    sea = sea && eye[1] > f.water && !under && !(heaven?.lift > 300 && !heaven.rests);
    const glassy = sea && !deep && (!this.small || (shore < 45 && this.bySea(eye)));
    if (glassy) {
      const wide = Math.round(width * this.can.mirror), deep = Math.round(height * this.can.mirror), glass = this.mirror(wide, deep), seen = mirrored(cam.seen, f.water);
      gl.bindFramebuffer(gl.FRAMEBUFFER, glass.into);
      gl.viewport(0, 0, wide, deep);
      gl.clearColor(0, 0, 0, 0);
      gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
      gl.frontFace(gl.CCW);
      this.stood({ ...all, seen, plainly: 1, under: f.water - 0.02 }, seen, eye, h, 1);
      if (folks) this.crowd.draw('person', { ...all, seen, plainly: 1, under: f.water - 0.02 }, (o) => o.far < (this.small ? 8 : 40) && !o.near, this.counted, 2);
      this.grounded({ ...all, seen, plainly: 1, under: f.water - 0.02 }, seen, eye, this.small ? 3 : 2);
      this.flora?.mirrored({ ...all, seen, plainly: 1, under: f.water - 0.02 }, this.counted);
      if (f.coarse) this.vista?.draw({ ...all, seen, plainly: 1, under: f.water - 0.02 }, eye, this.counted);
      gl.frontFace(gl.CW);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    }
    const still_ = this.crown?.near(eye) ? this.bowled(all, cam, eye, h, folks) : null;
    heaven?.makes({ eye: high(eye), way, up, fov, clock, wide: width, deep: height, sun: h.sun, t, dusk: hourAt(f.hours, 1).sun });
    if (air?.seen_) Object.assign(all, air.seen_(all));
    gl.viewport(0, 0, width, height);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    all.seen = cam.seen;
    const veiled = under || (!!flight && this.peak.inCloud > 0.72);
    if (!veiled && !this.small) this.hidden(all, cam.seen, eye, h);
    if (!veiled) this.stood(all, cam.seen, eye, h, 0);
    if (!veiled) this.gorge?.draw(all, eye, cam.seen, this.counted, this.tight, this.sunk, this.peak);
    if (flight && this.mountain) Object.assign(all, Clear);
    if (!veiled) this.mountain?.others(all, eye, cam.seen, h, this.counted, cam, t, shared);
    if (!veiled) this.crown?.hangs(all, cam.seen, eye, clock, shared, this.counted);
    this.flora?.draw(all, this.counted);
    this.snails?.draw(all, eye, cam.seen, shared, Math.min(0.1, Math.max(0, clock - (this.clockWas ?? clock))), this.counted);
    this.clockWas = clock;
    this.whale?.draw(all, cam.seen, shared, this.counted);
    this.terns?.draw(all, cam.seen, shared, this.counted);
    if (!veiled) this.roomed(all, cam.seen, eye, h);
    if (!veiled) this.grounded(all, cam.seen, eye, 0);
    this.snails?.left(all, eye, this.counted);
    if (!under) this.shone(all);
    for (const o of also) o.draw(all, this.counted, this);
    if (folks) this.crowd.under(all, this.counted);
    if (folks) this.crowd.draw('person', all, (o) => o.f.inView, this.counted);
    const held = figures.flatMap((f) => (f.rope && f.hands ? [{ from: f.hands[1], to: f.hands[0], sag: 0.02 }, { from: f.hands[f.rope.hand ?? 0], to: f.rope.to, sag: f.rope.sag ?? 0.1 }, ...(f.rope.falls ? [{ from: f.hands[1], to: f.rope.falls, sag: -0.06 }] : [])] : []));
    if (f.strings && Math.hypot(f.strings[0][0][0] - eye[0], f.strings[0][0][2] - eye[2]) < 40) f.strings.forEach(([from, to], i) => held.push({ from, to, wide: 0.004, sag: 0.006 * Math.sin(clock * (31 + 7 * i)) * (0.5 + 0.5 * Math.sin(clock * 0.26 + i)) }));
    if (this.crown) held.push(...this.crown.ropes(shared));
    if (held.length) this.ropes.draw(all, eye, held, this.counted);
    if (under) {
      this.peak.below.draw(all, this.peak, this.counted, flight);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      this.flown(all, flight, eye, way, fov, width / height, up);
      return h;
    }
    this.grassed(all, cam.seen, eye);
    if (!this.mountain) this.vista?.draw(all, eye, this.counted);
    const grey = air?.fades ? 0 : (this.peak?.inCloud ?? 0), stands = air?.fades ? !!heaven?.shows : this.peak ? this.peak.great && !flight : heaven?.ready, share = stands ? (air?.fades ? heaven.much * (1 - (air.bank?.grey ?? 0)) : 1 - grey) : 0;
    if (share < 1) {
      const s = this.programs.sky;
      gl.useProgram(s.p);
      gl.bindVertexArray(this.empty ??= gl.createVertexArray());
      told(gl, s, all);
      gl.drawArrays(gl.TRIANGLES, 0, 3);
    }
    if (air?.fades && share > 0 && share < 1) air.draw(all, [width, height], this.counted, over[1]);
    if (share > 0) heaven.behind(share);
    air?.fogs?.(all, this.counted);
    if (!this.mountain) this.crown?.sea(all, cam, height, this.counted);
    this.crown?.water(all, still_, [width, height], this.counted);
    if (deep) deep.draw({ ...all, heights: this.grids[1].heights, grid: this.grids[1].grid, gridSize: this.grids[1].gridSize }, this.counted);
    else if (sea) {
      const w = this.programs.water, g = this.grids[1];
      gl.useProgram(w.p);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
      const c = h.sea;
      told(gl, w, { ...all, heights: g.heights, grid: g.grid, gridSize: g.gridSize, mirror: this.glass?.picture ?? this.looks, mirrors: glassy ? 1 : 0, screen: [width, height], shallow: c ? c.slice(0, 3).map(linear) : [0.12, 0.105, 0.075], deepest: c ? c.slice(3, 6).map(linear) : [0.045, 0.065, 0.05], clearTo: c ? c[6] : 1.3, dries: f.dry ? 1 : 0, ...(f.dry ? { dryAt: [...f.dry.at, ...f.dry.way], dryEnds: [f.dry.from, f.dry.to], dryHalf: f.dry.half } : {}) });
      gl.bindVertexArray(this.sea.vao);
      gl.drawArrays(gl.TRIANGLES, 0, this.sea.count);
      gl.disable(gl.BLEND);
      this.counted.draws++;
    }
    if (!(air?.fades && share > 0)) air?.draw(all, [width, height], this.counted, over[1]);
    this.peak?.runs(all, eye, this.counted, cam, way);
    if (air !== this.peak) air?.falls(all, eye, this.counted, cam, way);
    air?.casts_?.(all, this.counted);
    this.surf?.draw(all, this.counted);
    this.fall?.draw(all, this.counted);
    this.brook?.draw(all, cam.seen, this.counted);
    this.gorge?.runs(all, cam, this.counted);
    this.heat?.draw(all, eye, cam.seen, [width, height], this.counted);
    this.whale?.blows(all, cam, this.counted);
    this.smoked(all, cam);
    if (share > 0 && !heaven.bare) heaven.veils({ eye, way, up, seen: cam.seen, much: share, stands: this.lastOf(eye, cam.seen) });
    this.motes?.draw(all, cam, h.lit, this.counted);
    this.flying.draw(all, clock, shared, this.counted);
    this.crown?.pours(all, eye, this.grids[0], this.counted);
    this.haloed(all, cam, h);
    if (this.mountain) for (const p of this.mountain.pieces) if (p.drawn !== this) p.drawn.lately();
    if (flight) this.flown(all, flight, eye, way, fov, width / height, up);
    return h;
  }

  haloed(all, cam, h) {
    const { gl } = this, { width, height } = this.canvas;
    if (h.lit > 0.4) {
      const l = this.programs.halo;
      gl.useProgram(l.p);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.ONE, gl.ONE);
      gl.depthMask(false);
      told(gl, l, { ...all, shape: [(cam.t * height) / width, cam.t], lit: h.lit - 0.35 });
      gl.bindVertexArray(this.lamps.vao);
      gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.lamps.n);
      gl.depthMask(true);
      gl.disable(gl.BLEND);
      this.counted.draws++;
    }
  }

  wears(clock) {
    return { ...this.air, looks: this.looks, sheet: this.paint ?? this.looks, painted: this.paint ? Math.min(1, (clock - this.paintedAt) / PaintsIn) : 0, sheetSize: this.town.facts.paint ? [this.town.facts.paint.wide, this.town.facts.paint.deep] : [1, 1], water: this.town.facts.water, level: this.town.facts.water, farShade: this.shadows.far.picture, farSun: this.shadows.far.seen, kindles: 0, folks: 0, plainly: 1 };
  }

  beside(told_, eye, h, cam, t, shared) {
    if (!this.shadows.far.seen[15]) return;
    const all = { ...told_, ...this.wears(told_.clock), band: told_.band }, { seen } = all, far = Math.hypot(...[0, 1, 2].map((c) => Math.max(this.lo()[c] - eye[c], 0, eye[c] - this.hi()[c])));
    if (this.crown) Object.assign(all, this.crown.told(all, t, shared), { tops: this.grids[0].colours, topsAt: this.grids[0].grid });
    if (far < 40) Object.assign(all, { plainly: this.small ? 1 : 0 });
    this.stood(all, seen, eye, h, 0);
    this.gorge?.draw(all, eye, seen, this.counted, this.tight * (far > 60 ? 0.6 : 1), this.sunk);
    if (far < 420) this.crown?.hangs(all, seen, eye, all.clock, shared, this.counted);
    if (far < 30) this.roomed(all, seen, eye, h);
    if (this.brightest() < (this.sunk ?? -1e9)) return;
    this.shone(all);
    this.late = [all, cam, h];
  }

  lo() {
    return (this.least ??= [0, 1, 2].map((c) => Math.min(...this.town.cells.map((q) => q.lo[c]))));
  }

  hi() {
    return (this.most ??= [0, 1, 2].map((c) => Math.max(...this.town.cells.map((q) => q.hi[c]))));
  }

  brightest() {
    return (this.lampsTo ??= Math.max(-1e9, ...this.town.facts.lamps.map((l) => l.at[1] + 3)));
  }

  lately() {
    if (!this.late) return;
    const [all, cam, h] = this.late;
    this.smoked(all, cam);
    this.haloed(all, cam, h);
    this.late = null;
  }

  bowled(all, cam, eye, h, folks) {
    const { gl } = this, level = this.town.facts.bowl[1], wide = Math.round(this.canvas.width * this.can.mirror), deep = Math.round(this.canvas.height * this.can.mirror), glass = this.mirror(wide, deep), seen = mirrored(cam.seen, level), own = { ...all, seen, plainly: 1, under: level - 0.02 };
    gl.bindFramebuffer(gl.FRAMEBUFFER, glass.into);
    gl.viewport(0, 0, wide, deep);
    gl.clearColor(0, 0, 0, 0);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.frontFace(gl.CCW);
    this.stood(own, seen, eye, h, 1);
    this.crown.hangs(own, seen, eye, own.clock, this.sharedWas, this.counted, 1);
    if (folks) this.crowd.draw('person', own, (o) => o.far < (this.small ? 8 : 40) && !o.near, this.counted, 2);
    gl.frontFace(gl.CW);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return glass;
  }

  flown(all, flight, eye, way, fov, aspect, up) {
    flight.draws({ ...all, seen: eyeMatrix(eye, way, fov, aspect, 0.07, 1600, up).seen }, this.counted, flight.friends ?? []);
  }

  lastOf(eye, seen) {
    if (!this.peak || !this.gorge || this.vista || this.flora) return 1e9;
    const far = [...this.town.cells, ...this.patches].reduce((most, c) => (within(seen, c.lo, c.hi) ? Math.max(most, farthest(eye, c.lo, c.hi)) : most), 0);
    return Math.max(far, this.gorge.stands(eye, seen), this.peak.stands(eye));
  }

  stands(c) {
    return c.hour === (this.open ? 'open' : 'shut');
  }

  hidden(all, seen, eye, h) {
    const gl = this.gl, was = { ...this.counted };
    gl.colorMask(false, false, false, false);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1, 2);
    this.stood(all, seen, eye, h, 0, this.programs.hides);
    this.gorge?.hides(eye, seen, this.counted, this.tight, this.sunk, this.peak);
    gl.disable(gl.POLYGON_OFFSET_FILL);
    gl.colorMask(true, true, true, true);
    this.laidFirst = { triangles: this.counted.triangles - was.triangles, draws: this.counted.draws - was.draws };
    this.counted = was;
  }

  stood(all, seen, eye, h, least, s = this.crown?.programs.stone ?? this.programs.town) {
    const gl = this.gl, list = [], rough = least > 0 && this.small;
    for (const w of this.town.wide) {
      const far = away(w, eye);
      w.far = w.made?.[2] && (rough || w.off || !w.cells.every((c) => c.made?.[1] || c.made?.[0]));
      if (w.far && w.hi[1] > (this.sunk ?? -1e9) && far < (rough ? 170 : 1e9) && within(seen, w.lo, w.hi) && !this.peak?.hides?.(w.lo, w.hi, eye)) list.push([far, w.made[2]]);
    }
    if (rough) {
      list.sort((a, b) => a[0] - b[0]);
      for (let i = 0, left = 14e3; i < list.length; i++) if ((left -= list[i][1].count / 3) < 0 && i) list.length = i;
    }
    for (const c of this.town.cells) {
      if (rough || (c.hour && !this.stands(c))) continue;
      if (c.moves && (this.peak.lift || this.peak.hoist || this.peak.down > 0.01)) {
        const m = c.made?.[0] ?? c.made?.[1], from = this.peak.shifts([0, 0, 0], c.moves);
        if (m) list.push([0, { ...m, from: m.from.map((v, i) => v + from[i]) }]);
        continue;
      }
      if (c.hi[1] < (this.sunk ?? -1e9) || !within(seen, c.lo, c.hi) || this.peak?.hides?.(c.lo, c.hi, eye)) continue;
      const far = away(c, eye);
      if (c.hour || c.moves ? false : c.wide.far) continue;
      const m = c.made?.[Math.max(least, c.near ? 0 : 1)] ?? c.made?.[1] ?? c.made?.[0];
      if (m && c.hour === 'open') m.wakes = true;
      if (m) list.push([far, m]);
    }
    if (!rough) for (const b of this.birds) {
      const since = b.found ? all.clock - b.found : 0, far = Math.hypot(b.at[0] - eye[0], b.at[2] - eye[2]);
      if (since > 5 || far > 60 || b.gone) continue;
      b.mesh.from = [b.from[0] + Math.sin(since * 2.4) * since * 0.35, b.from[1] + since * since * 0.5, b.from[2] + (1 - Math.cos(since * 2.4)) * since * 0.35];
      list.push([far, b.mesh]);
    }
    list.sort((a, b) => a[0] - b[0]);
    if (this.small && this.flora) list.length = Math.min(list.length, 13);
    gl.useProgram(s.p);
    told(gl, s, all);
    for (const [, m] of list) {
      told(gl, s, { from: m.from, wakes: m.wakes ? 1.1 : 0 });
      this.call(m);
    }
  }

  roomed(all, seen, eye, h) {
    const gl = this.gl, s = this.crown?.programs.inside ?? this.programs.room, near = [];
    this.rooms.forEach((r, i) => {
      const shape = this.town.boundsOf(this.town.shapes[this.town.facts.parts[i][0]]), round = Math.hypot(shape.hi[0] - shape.lo[0], shape.hi[2] - shape.lo[2]) / 2, at = r.rooms[0]?.at ?? r.at, far = Math.hypot(at[0] - eye[0], (at[1] - eye[1]) * 1.5, at[2] - eye[2]) - Math.min(round, 6);
      if (far < this.can.roomsTo + 8) near.push([far, i, r]);
      else if (far > this.can.roomsTo * 3 && r.made) {
        this.drop(r.made);
        r.made = null;
      }
    });
    near.sort((a, b) => a[0] - b[0]);
    gl.useProgram(s.p);
    told(gl, s, { ...all, burning: [Math.max(Math.min(h.lit, 1), h.indoors[3] * 0.9), 0, 0] });
    let made = 0;
    this.opening = near.some((n) => !n[2].made);
    for (const [far, i, r] of near) {
      if (!r.made) {
        if (made++ > 0) continue;
        const p = this.town.facts.parts[i];
        r.made = this.mesh(this.town.layOne(i, [p[1] - 65.5, p[2] - 40, p[3] - 65.5]));
      }
      if (far > this.can.roomsTo) continue;
      r.said ??= roomTold(r.rooms);
      const [fire, lamp, panes, small] = h.indoors, { k, day } = { ...r.said, day: [0, 1, 2].map((c) => h.mean[c] + 0.35 * h.rise[c] + 0.05 * h.sunLight[c]) };
      told(gl, s, {
        from: r.made.from, rooms: r.rooms.length, roomAt: k.at, roomSize: k.size, roomDoor: k.door, roomFire: k.fire.map((v, n) => (n % 4 === 3 ? Math.min(v, fire * (v > 0)) : v)), roomLamp: k.lamp.map((v, n) => (n % 4 === 3 ? v * lamp : v)),
        roomPane: k.pane.map((v, n) => (n % 4 === 3 ? v * panes : v)), small: k.small, smallColour: k.colour.map((v, n) => (n % 4 === 3 ? 0 : v * (k.colour[n - (n % 4) + 3] ? day[n % 4] * panes : small))),
      });
      this.call(r.made);
    }
  }

  grounded(all, seen, eye, rough) {
    const gl = this.gl, s = this.holes && this.gorge?.kept.hole ? this.programs.holed : (this.crown?.programs.topped ?? this.programs.ground), fine = this.grids[0];
    gl.useProgram(s.p);
    if (s === this.programs.holed) told(gl, s, this.holes);
    let was = -1;
    for (const p of this.patches) {
      if (!within(seen, p.lo, p.hi)) continue;
      const g = this.grids[p.which], far = away(p, eye);
      if (rough > 2 && (far > (this.flora ? 90 : 200) || p.hi[1] < this.town.facts.water + 0.7)) continue;
      if (was !== p.which) told(gl, s, { ...all, heights: g.heights, slopes: g.slopes, colours: g.colours, grid: g.grid, gridSize: g.gridSize, hole: p.which ? [fine.grid[0], fine.grid[1], fine.x1, fine.z1] : [0, 0, 0, 0] });
      was = p.which;
      const sheet = this.sheets[Math.min(3, Math.max(rough, this.small ? (p.which ? 2 : far < 6 ? 0 : far < 60 ? 1 : 2) : p.which ? 1 : far < 36 ? 0 : far < 90 ? 1 : 2) + (p.which && far > 200 ? 1 : 0))];
      told(gl, s, { patchAt: p.patchAt });
      gl.bindVertexArray(sheet.vao);
      gl.drawElements(gl.TRIANGLES, sheet.count, gl.UNSIGNED_SHORT, 0);
      this.counted.triangles += sheet.count / 3;
      this.counted.draws++;
    }
  }

  grassed(all, seen, eye) {
    const gl = this.gl, s = this.programs.grass, g = this.grids[0], reach = this.can.grassTo, Tile = this.can.tile, denser = (Tile / 6) ** 2;
    gl.useProgram(s.p);
    told(gl, s, { ...all, heights: g.heights, colours: g.colours, grid: g.grid, gridSize: g.gridSize, spread: [0, reach] });
    gl.bindVertexArray(this.blades.vao);
    const l = this.lawn, off = l ? away(l, eye) : 1e9;
    if (off < reach && within(seen, l.lo, l.hi)) {
      const n = Math.round(this.blades.n * this.can.grass * (l.across / 6) ** 2 * Math.min(1, 8 / (off + 5)));
      for (let left = Math.min(n, 27000), part = 0; left > 0; left -= this.blades.n, part++) {
        const across = l.across * (1 - part * 0.013);
        told(gl, s, { heights: l.heights, colours: l.colours, grid: l.grid, gridSize: l.gridSize, patchAt: [l.grid[0] + part * 0.04, l.grid[1] + part * 0.07, across] });
        gl.drawArraysInstanced(gl.TRIANGLES, 0, 3, Math.min(left, this.blades.n));
        this.counted.triangles += Math.min(left, this.blades.n);
        this.counted.draws++;
      }
      told(gl, s, { heights: g.heights, colours: g.colours, grid: g.grid, gridSize: g.gridSize });
    }
    const i0 = Math.floor((eye[0] - reach) / Tile), i1 = Math.floor((eye[0] + reach) / Tile), j0 = Math.floor((eye[2] - reach) / Tile), j1 = Math.floor((eye[2] + reach) / Tile);
    for (let i = i0; i <= i1; i++)
      for (let j = j0; j <= j1; j++) {
        const x = i * Tile, z = j * Tile, y = this.town.landAt(x + Tile / 2, z + Tile / 2), lo = [x, y - 3, z], hi = [x + Tile, y + 3, z + Tile];
        if (x < g.grid[0] || z < g.grid[1] || x + Tile > g.x1 || z + Tile > g.z1 || y < this.town.facts.water - 1 || !within(seen, lo, hi)) continue;
        const far = away({ lo, hi }, eye);
        if (far > reach) continue;
        const n = Math.round(this.blades.n * this.can.grass * Math.min(1, 8 / (far + 5)));
        told(gl, s, { patchAt: [x, z, Tile] });
        gl.drawArraysInstanced(gl.TRIANGLES, 0, 3, n);
        this.counted.triangles += n;
        this.counted.draws++;
      }
  }
}

function halved({ n, way }) {
  const m = n.map((v) => Math.max(1, v >> 1)), data = new Uint8Array(m[0] * m[1] * m[2] * 4);
  for (let k = 0, o = 0; k < m[2]; k++)
    for (let j = 0; j < m[1]; j++)
      for (let i = 0; i < m[0]; i++, o += 4)
        for (let c = 0; c < 4; c++) {
          let sum = 0;
          for (let q = 0; q < 8; q++) sum += way[((k * 2 + (q >> 2)) * n[0] * n[1] + (j * 2 + ((q >> 1) & 1)) * n[0] + i * 2 + (q & 1)) * 4 + c];
          data[o + c] = sum / 8;
        }
  return { wide: m[0], deep: m[1], high: m[2], data };
}

function roomTold(rooms) {
  const k = { at: [], size: [], door: [], fire: [], lamp: [], pane: [], small: [], colour: [] }, none = [0, 0, 0, 0];
  for (let i = 0; i < 4; i++) {
    const r = rooms[i];
    k.at.push(...(r ? [...r.at, r.turn[0]] : none));
    k.size.push(...(r ? [...r.size, r.turn[1]] : none));
    for (let d = 0; d < 2; d++) k.door.push(...(r?.doors[d] ? [...r.doors[d], 1] : none));
    k.fire.push(...(r?.fire ? [...r.fire, r.fireMost] : none));
    k.lamp.push(...(r?.lamp ? [...r.lamp, 1] : none));
    for (let p = 0; p < 4; p++) k.pane.push(...(r?.panes[p] ?? none));
    const small = r ? [...r.skins.map((w) => [w.at, 3 + 3 * w.size, w.colour.map((c) => (0.7 * linear(c) + 0.12) * 24 * w.size), 1]), ...[...r.small].sort((a, b) => b.size - a.size).map((w) => [w.at, 2 + 5 * w.size, w.colour.map((c) => (0.8 * linear(c) + 0.08) * w.size * 9), 0])].slice(0, 10) : [];
    for (let l = 0; l < 10; l++) {
      k.small.push(...(small[l] ? [...small[l][0], small[l][1]] : none));
      k.colour.push(...(small[l] ? [...small[l][2], small[l][3]] : none));
    }
  }
  return { k };
}
