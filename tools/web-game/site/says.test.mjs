// The page's sentences (walk-page/page/says.js) held to the rules they are written by: everyday words, at most two short sentences of twelve words, nothing of the old way of speaking; and no sentence shown that is written anywhere else, neither in the page's code nor in index.html.
import assert from 'node:assert/strict';
import { readdirSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { Says } from '../../walk-page/page/says.js';
import { said } from './make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), tools = join(here, '../..'), Whole = { aiSent: 1, askGoes: 1 };
const Banned = [/\bjust now\b/i, /\bshall\b/i, /at the least/i, /on its way/i, /\bwhoever\b/i, /\bsomebody\b/i, /\bnobody\b/i, /\beverybody\b/i, /out of reach/i, /\bput out\b/i, /\bthrow\b.*\baway\b/i, /\bshut\b/i, /\bthe line\b/i, /\byour line\b/i, /\bkeep it\b/i, /\baboard her\b/i, /\bone's\b/i, /\boneself\b/i, /(?<!\bno )\bone (can|may|is|comes|stands)\b/i, /\bhaul/i, /\bbring\b.*\b(friend|world)\b/i, /\bbegin\b/i, /\bparty\b/i, /\bashore\b.*\blast\b/i, /\bsmoke\b(?!.*mountain)/i];

function all(of = Says, path = []) {
  return Object.entries(of).flatMap(([k, v]) => {
    const at = [...path, k];
    if (typeof v === 'string') return [[at.join('.'), v]];
    if (typeof v !== 'function') return all(v, at);
    const samples = v.length === 1 ? [[3], [true], [false], [['Mia', 'Joe']], ['Mia']] : v.length === 2 ? [['Mia', 'on the beach'], [['Mia'], 'on the beach'], [2, 3]] : [['On the beach', 1, 4]];
    return samples.flatMap((s) => {
      try {
        return [[at.join('.'), v(...s)]];
      } catch {
        return [];
      }
    });
  });
}

test('no word of the old way of speaking is left', () => {
  const wrong = all().filter(([, text]) => Banned.some((b) => b.test(text))).map(([k, text]) => `${k}: ${text}`);
  assert.deepEqual(wrong, []);
});

test('at most two sentences, of twelve words each', () => {
  const wrong = [];
  for (const [k, text] of all()) {
    if (Whole[k] || k === 'hints.walks') continue;
    const parts = text.replace(/<br>/g, ' ').replace(/<[^>]*>/g, '').split(/(?<=[.!?:])\s+/).filter((s) => /\w/.test(s)), sentences = text.replace(/<br>/g, ' ').replace(/<[^>]*>/g, '').split(/(?<=[.!?])\s+/).filter((s) => /\w/.test(s));
    if (sentences.length > (k.startsWith('sails.') ? 3 : 2)) wrong.push(`${k} has ${sentences.length} sentences: ${text}`);
    for (const s of parts) if (s.split(/\s+/).length > 12) wrong.push(`${k} is long: ${s}`);
  }
  assert.deepEqual(wrong, []);
});

test('one name for one thing, whatever sentence it stands in', () => {
  for (const [k, text] of all()) {
    assert.doesNotMatch(text, /\b(common|own) world\b/i, k);
    assert.doesNotMatch(text, /\bbring a friend\b|\blanding\b|\bpier\b/i, k);
  }
});

const Speaks = /(['"`])((?:(?!\1)[^\\\n]|\\.)*)\1/g;

test('no sentence that is shown is written anywhere else', () => {
  const page = join(here, 'page'), files = [...readdirSync(page).filter((f) => f.endsWith('.js')).map((f) => join(page, f)), ...['main.js', 'speed.js'].map((f) => join(tools, 'walk-page/page', f)), ...['voyage.js', 'morning.js', 'cone.js', 'salt.js', 'caps.js', 'ring.js', 'signs.js', 'longmast.js', 'along.js', 'looks.js', 'homeline.js'].map((f) => join(tools, 'walk-sail/page', f))], wrong = [];
  for (const f of files.filter((f) => !f.endsWith('says.js'))) for (const row of readFileSync(f, 'utf8').split('\n')) {
    if (row.startsWith('//')) continue;
    if (!/textContent|innerHTML|news\(|plain\(|says\(|hints?\(|hint\(|waits|placeholder|ariaLabel|aria-label|put\(/.test(row)) continue;
    for (const [, , text] of row.matchAll(Speaks)) if (/^[A-Z][a-z]+('[a-z]+)? [a-z]/.test(text.replace(/<[^>]*>/g, '')) || /[a-z]{2,} [a-z]{2,}.*[.!?]$/.test(text)) wrong.push(`${f.slice(tools.length + 1)}: ${text}`);
  }
  assert.deepEqual(wrong, []);
});

test('index.html says nothing of its own', () => {
  const html = readFileSync(join(here, 'page/index.html'), 'utf8'), bare = html.replace(/<(script|style)[\s\S]*?<\/\1>/g, '').replace(/\{[\w.]+\}/g, '');
  assert.deepEqual([...bare.matchAll(/>([^<]*[A-Za-z]{2,}[^<]*)</g)].map((m) => m[1].trim()), []);
  assert.deepEqual([...bare.matchAll(/(?:aria-label|placeholder|title)="([^"]+)"/g)].map((m) => m[1]), []);
  assert.doesNotMatch(said(html), /\{says\./);
  assert.throws(() => said('{says.nothing_of_the_kind}'), /says.js does not have/);
});
