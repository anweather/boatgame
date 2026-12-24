// How words stand in the air (page/words.js, talks.mjs) and on a cloth (page/moments.js), held to the user's rules of 2026-12-23: 400 talks in every town where somebody lives, from 1 to 5 metres, all round the speaker, standing, sitting and walking, by day and night, wide and on a phone, cover no face, put no letter outside the picture and never change their side; no capital is under 2.6 or over 5 in a hundred of the picture's height; letters are at least 7 to 1 against anything behind them; a line stays long enough to be read slowly; and only the song at the Evening Door comes on a cloth, once in ten minutes.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { Apart, Moments, Rare, Song, sungWords, wordsAt } from './page/moments.js';
import { WordsLaid$ } from './page/rules.js';
import { capitalAt, lastsFor, lineOf } from './page/words.js';
import { lights } from './talks.mjs';

const read = (f) => JSON.parse(readFileSync(new URL(f, import.meta.url), 'utf8')), made = existsSync(new URL('out/index.html', import.meta.url));

test('400 talks: no face is covered, no letter leaves the picture, no line changes its side', { skip: made ? false : 'the page is not made' }, () => {
  const all = JSON.parse(execFileSync(process.execPath, [fileURLToPath(new URL('talks.mjs', import.meta.url)), '--many', '420', '--json'], { encoding: 'utf8' }));
  assert.ok(all.talks >= 400, `${all.talks} talks`);
  for (const k of ['faces covered', 'letters out of the picture', 'changes of side']) assert.ok(all[k] < 1e-3, `${k}: ${all[k]}`);
  assert.ok(all['the most of one face'] < 0.02, `${all['the most of one face']} of a face`);
  assert.ok(all['least capital'] > 0.0259);
});

test('nothing in the world can stand before the letters: they are laid last, with no asking what is nearer', () => {
  for (const f of ['page/letters.js', 'page/cloth.js']) {
    const text = readFileSync(new URL(f, import.meta.url), 'utf8');
    assert.ok(text.indexOf('gl.disable(gl.DEPTH_TEST)') > 0 && text.indexOf('gl.disable(gl.DEPTH_TEST)') < text.indexOf('gl.drawArrays'), f);
  }
});

test('a capital is 2.6 to 5 in a hundred of the picture at any distance and any setting', () => {
  for (const tall of [Math.tan(0.55), Math.tan(0.67)]) for (let step = 0; step < WordsLaid$.Sizes.length; step++) for (let far = 0.3; far < 15; far += 0.1) {
    const c = capitalAt(far, tall, step);
    assert.ok(c >= 0.026 - 1e-9 && c <= 0.05 + 1e-9, `${far} m, step ${step}: ${c}`);
    assert.ok(step === 0 || c >= capitalAt(far, tall, step - 1) - 1e-9);
  }
});

test('every letter is 7 to 1 against anything from black to white, more with a stronger glow', () => {
  assert.ok(lights() >= 7 && lights(undefined, 1) > lights() && lights(undefined, 2) > lights(undefined, 1), `${lights()}`);
});

test('a line stays a third of a second a word and a second more, and no word is lost however it is broken', () => {
  const text = 'Take the burnt one. The burnt ones are for friends.', words = text.split(' ').map((w) => ({ text: w, wide: w.length * 0.5 })), all = WordsLaid$.Several_Line_Single(lineOf(words, 0.3), 9);
  assert.ok(Math.abs(lastsFor(text, 2.9) - (2.9 + words.length / 3 + 1)) < 1e-6);
  assert.ok(all.length > 2);
  for (const l of all) {
    assert.deepEqual(l.parts.map((p) => p.word), words.map((_, i) => i));
    assert.ok(l.parts.every((p) => p.to <= l.rows[p.row] + 1e-6) && l.wide <= 9);
  }
});

test('every people has its letters, with its licence, small enough to send', () => {
  const faces = read('../words/faces.json'), voices = new Set(readdirSync(new URL('page/', import.meta.url)).filter((f) => /^talk-.*json$/.test(f)).map((f) => read(`page/${f}`).voice));
  for (const v of voices) {
    const l = read(`page/letters-${v}.json`);
    assert.ok(faces[v] && /SIL OPEN FONT LICENSE Version 1\.1/i.test(l.licence) && l.font.length < 90e3 && l.high > 0.6, v);
    assert.ok(!l.name.includes(faces[v].font), 'renamed, as the licence asks');
  }
  assert.equal(new Set(Object.values(faces).map((f) => f.font)).size, Object.keys(faces).length);
});

test('only the song comes on a cloth, one at a time and once in ten minutes', () => {
  assert.deepEqual(Object.keys(Moments), ['song']);
  const r = new Rare();
  assert.ok(r.begins('song', 100) && !r.begins('song', 101) && !r.begins('a talk', 5000));
  r.ends();
  assert.ok(!r.begins('song', 100 + Apart - 1) && r.begins('song', 100 + Apart));
});

test('each word of the song is lit as it is sung, twice through', () => {
  const sung = sungWords(read('heard-song.json').notes);
  assert.equal(sung.length, Song.join(' ').split(' ').length * 2);
  assert.ok(sung.every((w, i) => w.to > w.at && (!i || w.at >= sung[i - 1].at)));
  assert.equal(wordsAt(sung, -1), -1);
  assert.equal(sung.at(-1).text, 'home.');
  assert.ok(Math.abs(sung.at(-1).at - 77.62) < 0.01);
});
