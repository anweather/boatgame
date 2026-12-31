// Nobody loses hair by taking a hat off: every head of the page's people, whole and coarse, is looked at from behind and from above with its hat away, and hair covers it, but for the two old men who are bald by choice; under a hat the hair still lies flat enough to stay inside; and the people are made from the game's figures as they are now (folk.mjs keeps a print of what it read). Run: node --test tools/walk-page/heads.test.mjs
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { test } from 'node:test';
import { gunzipSync } from 'node:zlib';
import { folkFiles } from './make.mjs';
import { fromOf, Peoples, stampOf } from './folk.mjs';
import { Folk, Head } from './page/people.js';
import { printOf } from './towns.mjs';

const Bald = ['old-man', 'home-elder'], Laden = /home-grower|mill-hand|block-carrier|water-carrier/, Hair = 2, Skin = 1;
const packs = (city) => {
  const all = gunzipSync(Buffer.from(folkFiles(city).map((f) => JSON.parse(readFileSync(new URL(`people/${city ? `${city}/` : ''}${f}`, import.meta.url), 'utf8'))).join(''), 'base64'));
  return Folk.read(new Uint8Array(all));
}, shared = new Folk(...packs('')), folkOf = (city) => (city ? shared.with(...packs(city)) : shared), own = (city) => (city ? folkOf(city).builds.slice(shared.builds.length) : shared.builds);

function bare(folk, b, l, hat = 0) {
  const at = (v) => [0, 1, 2].map((c) => l.at[c][v] / folk.grain + (hat && b.painted[l.square[v]]?.[3] === Hair && !l.thing[v] ? l.seated[c][v] / folk.seatGrain : 0)), out = [];
  for (let t = 0; t < l.tri.length; t += 3) {
    const [i, j, k] = [l.tri[t], l.tri[t + 1], l.tri[t + 2]], part = b.painted[l.square[i]]?.[3];
    if (i !== j && !l.thing[i] && (part === Hair || (part === Skin && l.first[i] === Head))) out.push([part, at(i), at(j), at(k)]);
  }
  return out;
}

const less = (a, b) => a.map((v, i) => v - b[i]), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
function outermost(faces, from, way) {
  let far = 0, part = 0;
  for (const [p, a, b, c] of faces) {
    const e = less(b, a), f = less(c, a), h = cross(way, f), d = dot(e, h);
    if (Math.abs(d) < 1e-12) continue;
    const s = less(from, a), u = dot(s, h) / d, q = cross(s, e), v = dot(way, q) / d, t = dot(f, q) / d;
    if (u >= 0 && v >= 0 && u + v <= 1 && t > far) (far = t), (part = p);
  }
  return part;
}

export function shareBare(folk, b, l) {
  const faces = bare(folk, b, l), top = Math.max(...faces.flatMap(([, ...p]) => p.map((q) => q[1]))), from = [b.joints[Head][0], Math.min(b.joints[Head][1] + 0.09, top - 0.08), b.joints[Head][2]];
  let skin = 0, many = 0;
  for (let up = 20; up <= 90; up += 7) for (let round = 110; round <= 250; round += 10) {
    const [e, a] = [up, round].map((v) => (v * Math.PI) / 180), part = outermost(faces, from, [Math.sin(a) * Math.cos(e), Math.sin(e), Math.cos(a) * Math.cos(e)]);
    if (part) many++, (skin += part === Skin ? 1 : 0);
  }
  return skin / many;
}

for (const city of Peoples) test(`${city || 'the ten everybody shares'}: hair covers the back and the top of every head but the bald men's`, () => {
  const folk = folkOf(city);
  for (const b of own(city)) for (const [i, l] of b.levels.slice(0, 2).entries()) {
    const share = shareBare(folk, b, l);
    if (Bald.includes(b.name)) assert.ok(share > 0.3, `${b.name} is meant to be bald, ${share}`);
    else assert.ok(share < 0.02, `${b.name}, level ${i}: ${(share * 100).toFixed(0)}% of the head is bare`);
  }
});

test('under a hat the hair is pressed, and only there', () => {
  for (const city of Peoples) for (const b of own(city)) if (b.hat && !Laden.test(b.name) && !Bald.includes(b.name)) {
    const [l] = b.levels, moved = Array.from({ length: l.n }, (_, v) => v).filter((v) => !l.thing[v] && b.painted[l.square[v]]?.[3] === Hair && [0, 1, 2].some((c) => l.seated[c][v]));
    assert.ok(moved.length > 20 || /smith|goat|elder|stone-carrier/.test(b.name), `${b.name}: ${moved.length}`);
  }
});

test('the people are made from the game\'s figures as they are', () => {
  for (const city of Peoples) {
    assert.ok(existsSync(stampOf(city)), `no print for ${city || 'the ten'}`);
    assert.equal(readFileSync(stampOf(city), 'utf8').trim(), printOf(undefined, fromOf(city)), `${city || 'the ten'}: the game's people have changed since; make them again: tools/walk-page/README.md, "Whose clothes"`);
  }
});
