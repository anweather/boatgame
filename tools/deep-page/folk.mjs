#!/usr/bin/env node
// The people of the city under the sea made ready for the game (brief 361): the page's own cast (page/lives.js: who lives where, what each does, where each sleeps) and its own bodies and movements (tools/reef-people/page), written into one file beside the kept city: each build's three levels, every act a build is seen doing laid as rows of bones a shader reads (as the towns' CrowdBake does), each person's skin, and where they are by day and by night. The game's reader is City/Game/Deep/DeepFolkKept.cs. Make the page first (make.mjs). Usage: node tools/deep-page/folk.mjs <the-deep.folk>
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { gunzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), Format = 2, Bones = 27, Levels = 3, Columns = 16;
const Fades = 1.2, Rate = 10, Long = 10, Spans = { swimming: [17.55, 10], darting: [1.84, 20], 'carrying a load': [11.4, 10], hauling: [3.4, 15] };
const PullAt = 1.05, soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u)), Hauls = { hauling: (t) => soft((t - PullAt) / 0.45) * (1 - soft((t - PullAt - 0.8) / 0.9)), 'a hand on the breastbone': () => 1 };
const Feelings = ['calm', 'glad', 'afraid', 'angry', 'joke'];

export class Told {
  constructor() {
    this.parts = [];
  }

  bytes(b) {
    this.parts.push(Buffer.from(b.buffer, b.byteOffset, b.byteLength));
  }

  whole(...v) {
    this.bytes(Int32Array.from(v));
  }

  real(...v) {
    this.bytes(Float32Array.from(v));
  }

  word(s) {
    const b = Buffer.from(s, 'utf8');
    this.whole(b.length);
    this.bytes(b);
  }

  block(b) {
    this.whole(b.byteLength);
    this.bytes(b);
  }
}

const Float = new Float32Array(1), Bits = new Uint32Array(Float.buffer);
export function halved(v) {
  Float[0] = v;
  const bits = Bits[0], sign = (bits >>> 16) & 0x8000, power = ((bits >>> 23) & 255) - 112;
  let rest = bits & 0x7fffff;
  if (power <= 0) {
    if (power < -10) return sign;
    rest |= 0x800000;
    const shift = 14 - power;
    return sign | ((rest + (1 << (shift - 1))) >> shift);
  }
  if (power >= 31) return sign | 0x7bff;
  return (sign | (power << 10) | (rest >> 13)) + ((rest >> 12) & 1);
}

function corners(folk, build, k) {
  const { corners: from, ends, body } = folk.level(build, k), n = from.length / 28, to = Buffer.alloc(from.length), ours = folk.builds[build].ours, signed = (v) => (v > 127 ? v - 256 : v), kept = (v) => signed(v) & 255, small = (v) => Math.round((v / 255) * 127);
  for (let i = 0; i < n; i++) {
    const o = i * 28, at = (b) => from[o + b];
    for (let b = 0; b < 6; b++) to[o + b] = at(b);
    to.writeInt16LE(at(6) + at(7) * 16 + at(11) * 256, o + 6);
    for (let b = 0; b < 3; b++) to[o + 8 + b] = kept(at(8 + b));
    to[o + 11] = small(at(23));
    for (let b = 0; b < 8; b++) to[o + 12 + b] = at(12 + b);
    for (let b = 0; b < 3; b++) to[o + 20 + b] = ours ? small(at(20 + b)) : kept(at(20 + b));
    to[o + 24] = at(24);
    to[o + 25] = at(25);
  }
  return { corners: to, ends, body, n };
}

function clip(folk, by, b, act) {
  const water = by.Water[act], rows = folk.rows.acts[act], [seconds, rate] = water ? Spans[act] ?? [Long, Rate] : [rows.seconds, Rate], loops = Boolean(water) || rows.loops, frames = Math.max(2, Math.round(seconds * rate) + (loops ? 0 : 1)), halves = new Uint16Array(frames * Bones * 8), exact = !water || act === 'swimming' || act === 'darting' || act === 'hauling';
  const laid = (body, t) => {
    if (water) {
      body.haul = Hauls[act]?.(t);
      water(body, t, 0);
      by.grips(body, act, t);
    } else folk.rows.lay(body, act, t);
    return body;
  };
  const one = new by.Body(b, folk.parents), two = new by.Body(b, folk.parents);
  for (let f = 0; f < frames; f++) {
    const t = (f * seconds) / (loops ? frames : frames - 1);
    laid(one, t);
    if (!exact && t > seconds - Fades) {
      const s = by.soft((t - seconds + Fades) / Fades);
      laid(two, t - seconds);
      one.q = one.q.map((q, i) => by.between(q, two.q[i], s));
      one.hips = one.hips.map((v, i) => by.mix(v, two.hips[i], s));
      one.solve();
    }
    for (let i = 0; i < Bones; i++) {
      const q = one.whole[i], p = by.less(one.at[i], by.turned(q, b.joints[i]));
      [...q, ...p, 1].forEach((v, c) => (halves[(f * Bones + i) * 8 + c] = halved(v)));
    }
  }
  return { act, frames, loops, seconds, halves, held: !by.Open.has(act) };
}

function looked(p) {
  const f = p.family, e = p.b.eyes[0] ?? [0, 1.62, 0.1, 0.02], up = 1.76 / p.b.height, iris = p.b.glows ? [0.42, 0.75, 0.72] : [Math.min(1, f.light[0] * 0.9 + 0.12), f.light[1] * 0.75 + 0.1, f.light[2] * 0.45 + 0.02];
  const row = [[...f.base, f.kind], [...f.mark, f.size], [...f.edge, f.wander], [...f.light, f.masked], [f.gloved, (f.seed * 3.17) % 50, p.b.height, 0], [e[0] * up, e[1] * up, e[2] * up, 0], [...iris, 0], [0, 0, 0, 0], ...(p.wears ?? p.b.palette.map((c) => c.map((v) => (v / 255) ** 2.2 * 0.82))).map((c) => [...c, 0])];
  while (row.length < Columns) row.push([0, 0, 0, 0]);
  return row.flat();
}

const Pose = { 'quarrels grower': 1, 'quarrels herder': 2, shakes: 3, awaits: 4 };

function person(to, p) {
  to.whole(p.build, p.folkClips.get(p.act), Feelings.indexOf(p.mood.feeling), Pose[p.pose] ?? 0, /^sitting/.test(p.act) ? 1 : 0);
  to.real(p.off, p.at[0], p.at[1], p.at[2], p.yaw, p.tilt);
}

export async function made() {
  const sent = JSON.parse(readFileSync(join(out, 'deep.json'), 'utf8')), from = (f) => import(pathToFileURL(join(out, f)).href);
  const [{ Deep }, { Lives, Round, Errands }, reef, moves, turns] = await Promise.all(['deep.js', 'lives.js', 'reef.js', 'moves.js', 'turns.js'].map(from));
  await from('third/acts.js');
  const deep = new Deep(new Uint8Array(gunzipSync(Buffer.concat(Array.from({ length: sent.parts }, (_, i) => Buffer.from(JSON.parse(readFileSync(join(out, 'deep', `${i}.json`), 'utf8')), 'base64'))))));
  const said = JSON.parse(readFileSync(join(out, 'people/people.json'), 'utf8')), folk = new reef.Folk(said, await reef.Folk.unpacked(Array.from({ length: said.files }, (_, i) => JSON.parse(readFileSync(join(out, `people/people-${i}.json`), 'utf8')))));
  return { deep, folk, lives: new Lives(deep, folk), Round, Errands, by: { ...moves, ...turns, Open: reef.Open, Person: reef.Person } };
}

const Asleep = 'asleep, wrapped in a leaf', Always = ['hanging still', 'greeting'], Says = ['pointing the way, standing', 'shrugging, standing', 'listening', 'glad, all of it', 'a hand on the breastbone', 'upside down, not noticing', 'sitting in a current'], Moves = ['swimming', 'darting', 'turning', 'holding out a bell', 'carrying a load'], Quarrel = ['shouting, pointing at it', 'shouting, arms flung', 'taking it badly'];

function thirds(folk, by) {
  const one = (name, act, more) => Object.assign(new by.Person(folk, name, more), { act, rests: act, at: [0, 0, 0], yaw: 0, tilt: 0, pose: '' });
  const alone = one('elder', 'a hand on the shut door', { family: 16, off: 5 });
  alone.wears = alone.b.palette.map((c) => c.map((v, i) => Math.min(0.85, (v / 255) ** 1.7 * [1.5, 1.35, 1.15][i % 3] + 0.04)));
  return [one('child', 'hanging still', { family: 24, off: 1 }), one('grower', 'hauling', { family: 11, off: 3 }), alone, one('ours', 'a hand on the breastbone', { off: 2 })];
}

export function written({ deep, folk, lives, Round, Errands, by }) {
  const to = new Told(), helper = new by.Person(folk, 'gossip-long', { off: 1 }), all = [...lives.souls, ...lives.carried, ...lives.playing, ...lives.walking, lives.feeder, lives.driver, helper], third = thirds(folk, by), acts = folk.builds.map(() => new Set());
  const does = (p, ...a) => a.forEach((x) => acts[p.build].add(x));
  for (const p of all) does(p, p.act, p.rests ?? p.act);
  for (const p of lives.souls) if (!p.b.ours) does(p, ...Always, ...Says);
  for (const p of lives.souls) if (p.bed) does(p, Asleep);
  for (const p of lives.souls) if (p.errand) does(p, 'carrying a load', 'holding out a bell', 'swimming');
  for (const p of lives.souls) if (p.pose.startsWith('quarrels')) does(p, ...Quarrel);
  for (const p of [...lives.playing, ...lives.walking, lives.feeder, lives.driver]) does(p, 'swimming');
  all.push(...third);
  third.forEach((p, i) => does(p, p.act, ...[['darting', 'glad, all of it', 'listening'], ['glad, all of it'], ['greeting', 'leaning to whoever stayed'], []][i]));
  does(lives.feeder, 'holding out a bell');
  does(helper, ...Moves, 'leading by the wrist', 'hanging still');
  to.word('the deep, its people');
  to.whole(Format, Bones, Columns, folk.builds.length);
  const clips = folk.builds.map((b, i) => [...acts[i]].sort().map((a) => clip(folk, by, b, a)));
  folk.builds.forEach((b, i) => {
    to.word(b.name);
    to.whole(b.ours ? 1 : 0, clips[i].length);
    const e = b.eyes[0] ? (b.eyes[0][1] + b.eyes[1][1]) / 2 : b.height * 0.94;
    to.real(b.height, e, ...b.joints[21], ...b.joints[17], ...b.joints[20], ...b.joints[1]);
    let row = 0;
    for (const c of clips[i]) {
      to.word(c.act);
      to.whole(row, c.frames, c.loops ? 1 : 0, c.held ? 1 : 0);
      to.real(c.seconds);
      row += c.frames;
    }
    to.whole(row);
    to.block(Buffer.concat(clips[i].map((c) => Buffer.from(c.halves.buffer))));
    for (let k = 0; k < Levels; k++) {
      const l = corners(folk, i, k);
      to.whole(l.n, l.ends.length, l.body);
      to.block(l.corners);
      to.block(l.ends);
    }
  });
  for (const p of all) p.folkClips = new Map(clips[p.build].map((c, i) => [c.act, i]));
  to.whole(all.length);
  to.real(...all.flatMap(looked));
  to.whole(lives.souls.length);
  for (const p of lives.souls) {
    person(to, p);
    to.word(p.thing ?? '');
    to.whole(p.bed ? 1 : 0, p.errand ? 1 : 0);
    if (p.bed) to.real(...p.bed.at, p.bed.yaw, p.bed.tilt);
    if (p.errand) to.real(...p.errand.from, ...p.errand.to, p.errand.long, p.errand.off);
  }
  to.whole(lives.carried.length);
  for (const p of lives.carried) {
    person(to, p);
    to.whole(p.line);
    to.real(p.from, p.side, p.up);
  }
  for (const [some, ring] of [[lives.playing, Round], [lives.walking, Errands]]) {
    to.whole(ring.length);
    to.real(...ring.flatMap((q) => q.slice(0, 3)));
    to.whole(some.length);
    for (const p of some) {
      person(to, p);
      to.real(p.from, p.aside ?? 0);
    }
  }
  for (const p of [lives.feeder, lives.driver, helper]) person(to, p);
  const beds = lives.beds.map((b) => ({ b, whose: lives.souls.indexOf(b.whose) }));
  to.whole(beds.length);
  for (const { b, whose } of beds) {
    to.whole(whose);
    to.real(...b.bow.slice(0, 11));
  }
  to.whole(deep.facts.pens.length);
  for (const p of deep.facts.pens) to.real(...p.at, p.wide);
  to.whole(third.length);
  for (const p of third) person(to, p);
  return { file: Buffer.concat(to.parts), people: all.length, clips: clips.reduce((n, c) => n + c.length, 0), rows: clips.flat().reduce((n, c) => n + c.frames, 0) };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const to = process.argv[2];
  if (!to || !existsSync(join(out, 'deep.json'))) {
    console.log('node tools/deep-page/folk.mjs <the-deep.folk>, after node tools/deep-page/make.mjs');
    process.exit(1);
  }
  const all = written(await made());
  writeFileSync(to, all.file);
  console.log(`folk: ${all.people} people, ${all.clips} acts in ${all.rows} rows of bones, ${(all.file.length / 1e6).toFixed(1)} MB in ${to}`);
}
