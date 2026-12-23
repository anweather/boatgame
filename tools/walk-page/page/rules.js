// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $char = String.fromCharCode;
const $chars = (s) => { const a = new Array(s.length); for (let i = 0; i < s.length; i++) a[i] = s.charCodeAt(i); return a; };
const $text = (a) => { let s = ''; for (const c of a) s += String.fromCharCode(c); return s; };
const $code = (s, i) => (i >= 0 && i < s.length ? s.charCodeAt(i) : $throw('IndexOutOfRangeException'));
const $letter = (c) => (c < 128 ? (c >= 65 && c <= 90) || (c >= 97 && c <= 122) : /\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne = (c) => { const l = String.fromCharCode(c).toLowerCase(); return l.length === 1 ? l.charCodeAt(0) : c; };
const $lower = (s) => (/^[\0-\x7f]*$/.test(s) ? s.toLowerCase() : $text($chars(s).map($lowerOne)));
const $trim = (s, all) => {
const out = (c) => (all?.length ? all.includes(c) : (c >= 9 && c <= 13) || c === 32 || c === 133 || c === 160 || c === 5760 || (c >= 8192 && c <= 8202) || c === 8232 || c === 8233 || c === 8239 || c === 8287 || c === 12288);
let from = 0, to = s.length;
while (from < to && out(s.charCodeAt(from))) from++;
while (to > from && out(s.charCodeAt(to - 1))) to--;
return s.slice(from, to);
};
class $Keyed {
constructor(by) { this.by = by; this.of = new Map(); }
get size() { return this.of.size; }
has(k) { return this.of.has(this.by(k)); }
get(k) { return this.of.get(this.by(k)); }
set(k, v) { this.of.set(this.by(k), v); }
delete(k) { return this.of.delete(this.by(k)); }
clear() { this.of.clear(); }
}
class $Table {
constructor(by) { this.where = by ? new $Keyed(by) : new Map(); this.kept = []; this.free = []; }
get size() { return this.where.size; }
has(k) { return this.where.has(k ?? $throw('ArgumentNullException')); }
get(k) { const i = this.where.get(k ?? $throw('ArgumentNullException')); return i === undefined ? $throw('KeyNotFoundException') : this.kept[i].Value; }
read(k, box, none) { const i = this.where.get(k ?? $throw('ArgumentNullException')); box.v = i === undefined ? none : this.kept[i].Value; return i !== undefined; }
set(k, Value) {
const was = this.where.get(k ?? $throw('ArgumentNullException'));
if (was !== undefined) return void (this.kept[was] = { Key: k, Value });
const i = this.free.length ? this.free.pop() : this.kept.length;
this.where.set(k, i);
this.kept[i] = { Key: k, Value };
}
add(k, v) { if (this.has(k)) $throw('ArgumentException'); this.set(k, v); }
joins(k) { if (this.has(k)) return false; this.set(k, true); return true; }
delete(k) {
const i = this.where.get(k ?? $throw('ArgumentNullException'));
if (i === undefined) return false;
this.where.delete(k);
this.kept[i] = null;
this.free.push(i);
return true;
}
clear() { this.where.clear(); this.kept = []; this.free = []; }
*[Symbol.iterator]() { for (const e of this.kept) if (e) yield e; }
*values() { for (const e of this.kept) if (e) yield e.Value; }
*keys() { for (const e of this.kept) if (e) yield e.Key; }
}
class CityMurmur {
constructor() { this.afterNumber = 0; this.before = 0.10000000149011612; this.fall = (-1); this.lead = 0; this.leadGap = 0; this.loud = 0.5; this.question = 1; this.second = 1; this.sentenceGap = 0.800000011920929; this.spread = 0.10000000149011612; this.stress = "first"; this.syllable = 0.20000000298023224; this.wordGap = 0.05999999865889549; }
}
class MurmurBeat {
constructor() { this.at = 0; this.ends = false; this.loud = 0; this.onset = 32; this.pitch = 0; this.seconds = 0; this.sentence = (-1); this.small = false; this.stressed = false; this.vowel = 101; this.word = (-1); }
get End() { { return $f(this.at + this.seconds);
}
}
}
function Murmur_Beats(words, m, voice, luck) { let $2, $3, $4; { const Length = () => { let $1; { return $f(m.syllable * $f(1 + $f(m.spread * $f($f(2 * luck(($1 = n, (n = ($1 + 1 | 0)), $1))) - 1))));
}
};
let beats = [];
let t = m.before;
let n = 0;
{ let k = 0;
for (; (k < $i(m.lead)); (k = (k + 1 | 0))) { let len = Length();
beats.push(($2 = new MurmurBeat(), ($2.at = t), ($2.seconds = len), ($2.pitch = voice), ($2.loud = $f(m.loud * 0.5)), $2));
(t = $f(t + len));
}
}
if ((m.lead > 0)) { (t = $f(t + m.leadGap));
}let sentences = Murmur_Sentences(words);
let wordAt = 0;
{ let si = 0;
for (; (si < sentences.length); (si = (si + 1 | 0))) { let said, asked; ($3 = $at(sentences, si), (said = $3[0]), (asked = $3[1]));
let total = 0;
for (let w of said) { { (total = (total + Murmur_Syllables(w) | 0));
}}
let at = 0;
{ let wi = 0;
for (; (wi < said.length); (wi = (wi + 1 | 0))) { let syl = Murmur_Syllables($at(said, wi));
let sounds = Murmur_Sounds($at(said, wi));
let small = ((syl === 1) && Murmur_IsSmall($at(said, wi)));
{ let k = 0;
for (; (k < syl); (k = (k + 1 | 0)), (at = (at + 1 | 0))) { let len = Length();
let stressed = ((m.stress === "first") ? (k === 0) : ((m.stress === "last") ? (k === (syl - 1 | 0)) : false));
let fromEnd = ((total - 1 | 0) - at | 0);
let pitch = voice;
if ((asked && (fromEnd < 2))) { (pitch = $f(pitch + $f($f(m.question * $f((2 - fromEnd | 0))) / 2)));
} else { if ((!asked && (fromEnd < 3))) { (pitch = $f(pitch + $f($f(m.fall * $f((3 - fromEnd | 0))) / 3)));
}}let loud = $f($f(m.loud * ((stressed || (m.stress === "even")) ? 1 : 0.75)) * ((Math.imul(at, 2) >= total) ? m.second : 1));
beats.push(($4 = new MurmurBeat(), ($4.at = t), ($4.seconds = len), ($4.pitch = pitch), ($4.loud = loud), ($4.stressed = stressed), ($4.small = small), ($4.ends = (fromEnd === 0)), ($4.word = wordAt), ($4.sentence = si), ($4.onset = $at(sounds, k)[0]), ($4.vowel = $at(sounds, k)[1]), $4));
(t = $f(t + len));
}
}
(wordAt = (wordAt + 1 | 0));
if ((wi < (said.length - 1 | 0))) { (t = $f(t + m.wordGap));
if (TalkWords_IsNumberWord($at(said, wi))) { (t = $f(t + m.afterNumber));
}}
}
}
if ((si < (sentences.length - 1 | 0))) { (t = $f(t + m.sentenceGap));
}}
}
return beats;
}
}
function Murmur_IsSmall(word) { { return Murmur_smallWords.has($trim($lower(word), [46, 44, 63, 33, 59, 58, 39]));
}
}
function Murmur_Seconds(beats) { { return ((beats.length === 0) ? 0 : $at(beats, (beats.length - 1 | 0)).End);
}
}
function Murmur_Sentences(text) { { let all = [];
let words = [];
for (let raw of text.split($char(32))) { { if ((raw.length === 0)) { continue;
}if ((Murmur_Syllables(raw) > 0)) { words.push(raw);
}let last = $code(raw, (raw.length - 1 | 0));
if ((((last === 46) || (last === 63)) || (last === 33))) { if ((words.length > 0)) { all.push([words, (last === 63)]);
}(words = []);
}
}
}
if ((words.length > 0)) { all.push([words, false]);
}return all;
}
}
function Murmur_Sounds(word) { { let all = [];
for (let part of $lower(word).split($char(45))) { { let want = Murmur_Syllables(part);
let from = all.length;
let onset = 32;
let before = 32;
for (let c of $chars(part)) { { if (!$letter(c)) { continue;
}if (("aeiouy".indexOf($char(c)) < 0)) { (onset = c);
} else { if (("aeiouy".indexOf($char(before)) < 0)) { if (((all.length - from | 0) < want)) { all.push([onset, c]);
}(onset = 32);
}
}(before = c);
}
}
{ while ((((all.length - from | 0) < want))) { all.push([onset, 101]);
}}
}
}
return all;
}
}
function Murmur_Syllables(word) { { let n = 0;
for (let part of $lower(word).split($char(45))) { { let groups = 0;
let letters = 0;
let inVowel = false;
for (let c of $chars(part)) { { if (!$letter(c)) { continue;
}(letters = (letters + 1 | 0));
let v = ("aeiouy".indexOf($char(c)) >= 0);
if ((v && !inVowel)) { (groups = (groups + 1 | 0));
}(inVowel = v);
}
}
if ((letters === 0)) { continue;
}let bare = $text($chars(part).filter((v) => $letter(v)));
if ((((groups > 1) && bare.endsWith("e")) && !bare.endsWith("le"))) { (groups = (groups - 1 | 0));
}(n = (n + Math.max(1, groups) | 0));
}
}
return n;
}
}
function TalkWords_IsNumberWord(word) { { let w = $lower($trim(word, [46, 44, 63, 33, 59, 58]));
for (let part of w.split($char(45))) { { if (((part.length > 0) && ((((TalkWords_Ones.indexOf(part) > 0) || (TalkWords_Tens.indexOf(part) > 1)) || (part === "hundred")) || (part === "thousand")))) { return true;
}}}
return false;
}
}
let $5; let Murmur_smallWords = ($5 = new $Table(), $5.joins("a"), $5.joins("an"), $5.joins("the"), $5.joins("of"), $5.joins("by"), $5.joins("in"), $5.joins("on"), $5.joins("to"), $5.joins("is"), $5.joins("it"), $5.joins("at"), $5.joins("as"), $5.joins("and"), $5.joins("or"), $5.joins("if"), $5.joins("for"), $5.joins("you"), $5.joins("we"), $5.joins("he"), $5.joins("she"), $5.joins("they"), $5.joins("that"), $5.joins("than"), $5.joins("then"), $5.joins("be"), $5.joins("are"), $5.joins("was"), $5.joins("with"), $5.joins("from"), $5.joins("your"), $5.joins("our"), $5.joins("its"), $5.joins("do"), $5.joins("so"), $5);
let TalkWords_Ones = ["no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"];
let TalkWords_Tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
export const Murmur$ = { Salt: 5303, ChildPitch: 5, OldPitch: (-2), OwnPitch: 1.5, LeadSoftness: 0.5, Unstressed: 0.75, LastLeans: 1.5499999523162842, SmallLeans: 0.6800000071525574, StressLeans: 1.2200000286102295, OwnLean: 0.14000000059604645, FallSyllables: 3, RiseSyllables: 2, Syllables: Murmur_Syllables, Beats: Murmur_Beats, Seconds: Murmur_Seconds, Sounds: Murmur_Sounds };
export const CityMurmur$ = { make: () => new CityMurmur() };
export const MurmurBeat$ = { make: () => new MurmurBeat() };
