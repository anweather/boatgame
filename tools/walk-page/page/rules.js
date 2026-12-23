// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $char = String.fromCharCode;
const $chars = (s) => { const a = new Array(s.length); for (let i = 0; i < s.length; i++) a[i] = s.charCodeAt(i); return a; };
const $text = (a) => { let s = ''; for (const c of a) s += String.fromCharCode(c); return s; };
const $code = (s, i) => (i >= 0 && i < s.length ? s.charCodeAt(i) : $throw('IndexOutOfRangeException'));
const $letter = (c) => (c < 128 ? (c >= 65 && c <= 90) || (c >= 97 && c <= 122) : /\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne = (c) => { const l = String.fromCharCode(c).toLowerCase(); return l.length === 1 ? l.charCodeAt(0) : c; };
const $lower = (s) => (/^[\0-\x7f]*$/.test(s) ? s.toLowerCase() : $text($chars(s).map($lowerOne)));
const $l = (v) => BigInt.asIntN(64, v);
const $dl = (v) => (v >= -9223372036854775808 && v < 9223372036854775808 ? BigInt(Math.trunc(v)) : -9223372036854775808n);
const $trim = (s, all) => {
const out = (c) => (all?.length ? all.includes(c) : (c >= 9 && c <= 13) || c === 32 || c === 133 || c === 160 || c === 5760 || (c >= 8192 && c <= 8202) || c === 8232 || c === 8233 || c === 8239 || c === 8287 || c === 12288);
let from = 0, to = s.length;
while (from < to && out(s.charCodeAt(from))) from++;
while (to > from && out(s.charCodeAt(to - 1))) to--;
return s.slice(from, to);
};
const $less = (a, b) => (a < b ? -1 : a > b ? 1 : a === b ? 0 : a !== a ? (b !== b ? 0 : -1) : 1);
const $list = (a) => a.$sorted?.() ?? a;
const $most = (a, by) => { if (!a.length) $throw('InvalidOperationException'); let most = by(a[0]); for (let i = 1; i < a.length; i++) { const v = by(a[i]); if ($less(v, most) > 0) most = v; } return most; };
const $order = (from, by, way) => ({ from, by: [[by, way]], $sorted() { return $list(this.from).map((v) => [v, ...this.by.map(([k]) => k(v))]).sort((a, b) => { for (let i = 0; i < this.by.length; i++) { const l = $less(a[i + 1], b[i + 1]); if (l) return l * this.by[i][1]; } return 0; }).map((v) => v[0]); } });
const $then = (o, by, way) => ({ ...o, by: [...o.by, [by, way]] });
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
class Muffle {
constructor() { }
}
class MurmurBeat {
constructor() { this.at = 0; this.ends = false; this.loud = 0; this.onset = 32; this.pitch = 0; this.seconds = 0; this.sentence = (-1); this.small = false; this.stressed = false; this.vowel = 101; this.word = (-1); }
get End() { { return $f(this.at + this.seconds);
}
}
}
class TownNow {
constructor() { this.clock = 0; this.evening = null; this.hour = 0; this.jumps = 0; this.stirred = 0; this.wet = 0; }
$copy() { const o = new TownNow(); o.clock = this.clock; o.evening = this.evening; o.hour = this.hour; o.jumps = this.jumps; o.stirred = this.stirred; o.wet = this.wet; return o; }
$set(o) { this.clock = o.clock; this.evening = o.evening; this.hour = o.hour; this.jumps = o.jumps; this.stirred = o.stirred; this.wet = o.wet; }
}
class TownShape {
constructor() { this.canopies = []; this.rooms = []; }
}
class TownShape_Room {
constructor() { this.at = null; this.cos = 0; this.doors = null; this.sin = 0; this.size = null; }
$copy() { const o = new TownShape_Room(); o.at = this.at; o.cos = this.cos; o.doors = this.doors; o.sin = this.sin; o.size = this.size; return o; }
$set(o) { this.at = o.at; this.cos = o.cos; this.doors = o.doors; this.sin = o.sin; this.size = o.size; }
Holds(p) { { let q = this.Inside(p);
return ((((Math.abs($at(q, 0)) <= $at(this.size, 0)) && (Math.abs($at(q, 2)) <= $at(this.size, 2))) && ($at(q, 1) >= (-0.3))) && ($at(q, 1) <= $at(this.size, 1)));
}
}
Inside(p) { { let x = ($at(p, 0) - $at(this.at, 0));
let z = ($at(p, 2) - $at(this.at, 2));
return [((x * this.cos) - (z * this.sin)), ($at(p, 1) - $at(this.at, 1)), ((x * this.sin) + (z * this.cos))];
}
}
$new(at, size, sin, cos, doors) { { (this.at = at);
(this.size = size);
(this.sin = sin);
(this.cos = cos);
(this.doors = doors);
}
return this; }
}
class TownSounds {
constructor() { this.clips = new $Table(); this.seed = 0; this.sounds = []; }
}
class TownSounds_Clip {
constructor() { this.takes = null; }
get Loops() { { return (this.takes == null);
}
}
}
class TownSounds_Sound {
constructor() { this.at = null; this.bout = null; this.clip = null; this.every = 0; this.far = 0; this.hours = null; this.level = 0; this.line = null; this.loose = 0; this.near = 0; this.pace = 0; this.paths = null; this.pitch = null; this.place = null; this.rests = (-1); this.steep = 1; this.stirred = false; this.walks = null; this.wet = null; this.when = NaN; this.wind = false; }
get Spots() { let $1, $2; { return ((($1 = this.at) == null ? null : $1.length) ?? ((($2 = this.paths) == null ? null : $2.length) ?? 1));
}
}
}
class TownStroke {
constructor() { this.along = 0; this.k = 0n; this.loud = 0; this.pitch = 0; this.spot = 0; this.start = 0; this.take = 0; }
$copy() { const o = new TownStroke(); o.along = this.along; o.k = this.k; o.loud = this.loud; o.pitch = this.pitch; o.spot = this.spot; o.start = this.start; o.take = this.take; return o; }
$set(o) { this.along = o.along; this.k = o.k; this.loud = o.loud; this.pitch = o.pitch; this.spot = o.spot; this.start = o.start; this.take = o.take; }
}
class TownVoice {
constructor() { this.at = null; this.clip = null; this.dull = 0; this.k = 0n; this.loud = 0; this.pitch = 0; this.sound = 0; this.spot = 0; this.start = 0; this.stroke = false; this.take = 0; this.wet = 0; }
$copy() { const o = new TownVoice(); o.at = this.at; o.clip = this.clip; o.dull = this.dull; o.k = this.k; o.loud = this.loud; o.pitch = this.pitch; o.sound = this.sound; o.spot = this.spot; o.start = this.start; o.stroke = this.stroke; o.take = this.take; o.wet = this.wet; return o; }
$set(o) { this.at = o.at; this.clip = o.clip; this.dull = o.dull; this.k = o.k; this.loud = o.loud; this.pitch = o.pitch; this.sound = o.sound; this.spot = o.spot; this.start = o.start; this.stroke = o.stroke; this.take = o.take; this.wet = o.wet; }
get Key() { { return (this.stroke ? ('' + String(this.sound) + " " + String(this.spot) + " " + String(this.k)) : ('' + String(this.sound) + " " + String(this.spot)));
}
}
}
function Murmur_Beats(words, m, voice, luck) { let $4, $5, $6; { const Length = () => { let $3; { return $f(m.syllable * $f(1 + $f(m.spread * $f($f(2 * luck(($3 = n, (n = ($3 + 1 | 0)), $3))) - 1))));
}
};
let beats = [];
let t = m.before;
let n = 0;
{ let k = 0;
for (; (k < $i(m.lead)); (k = (k + 1 | 0))) { let len = Length();
beats.push(($4 = new MurmurBeat(), ($4.at = t), ($4.seconds = len), ($4.pitch = voice), ($4.loud = $f(m.loud * 0.5)), $4));
(t = $f(t + len));
}
}
if ((m.lead > 0)) { (t = $f(t + m.leadGap));
}let sentences = Murmur_Sentences(words);
let wordAt = 0;
{ let si = 0;
for (; (si < sentences.length); (si = (si + 1 | 0))) { let said, asked; ($5 = $at(sentences, si), (said = $5[0]), (asked = $5[1]));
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
beats.push(($6 = new MurmurBeat(), ($6.at = t), ($6.seconds = len), ($6.pitch = pitch), ($6.loud = loud), ($6.stressed = stressed), ($6.small = small), ($6.ends = (fromEnd === 0)), ($6.word = wordAt), ($6.sentence = si), ($6.onset = $at(sounds, k)[0]), ($6.vowel = $at(sounds, k)[1]), $6));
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
function TownHearing_CapOver(shape, ear) { let $7; { let best = (-1);
let under = 0;
{ let i = 0;
for (; (i < shape.canopies.length); (i = (i + 1 | 0))) { let c = $at(shape.canopies, i);
if (($at(c, 1) < ($at(ear, 1) + 1))) { continue;
}let share = TownHearing_Clamp(((1.25 - (TownHearing_Flat(($at(c, 0) - $at(ear, 0)), ($at(c, 2) - $at(ear, 2))) / $at(c, 3))) / 0.65));
if ((share > under)) { ($7 = [i, share], (best = $7[0]), (under = $7[1]));
}}
}
return [best, under];
}
}
function TownHearing_Clamp(v) { { return Math.max(0, Math.min(1, v));
}
}
function TownHearing_Crosses(r, a, b, enter, leave) { let $8; { let p = r.Inside(a);
let q = r.Inside(b);
($8 = [0, 1], (enter.v = $8[0]), (leave.v = $8[1]));
{ let i = 0;
for (; (i < 3); (i = (i + 1 | 0))) { let lo = ((i === 1) ? (-0.3) : (-$at(r.size, i)));
let hi = $at(r.size, i);
let d = ($at(q, i) - $at(p, i));
if ((Math.abs(d) < 1E-06)) { if ((($at(p, i) < lo) || ($at(p, i) > hi))) { return false;
}continue;
}
let s = ((lo - $at(p, i)) / d);
let t = ((hi - $at(p, i)) / d);
(enter.v = Math.max(enter.v, Math.min(s, t)));
(leave.v = Math.min(leave.v, Math.max(s, t)));
}
}
return (enter.v < leave.v);
}
}
function TownHearing_Cutoff(dull) { { return (16000 * Math.pow(0.02812499925494194, dull));
}
}
function TownHearing_DoorOff(r, p) { { let best = 9;
for (let d of r.doors) { { (best = Math.min(best, TownHearing_Far(d, p)));
}}
return best;
}
}
function TownHearing_Dulled(shape, ear, at) { let $9, $10, $11; { let walls = 0;
for (let r of shape.rooms) { { let enter, leave; if (!($11 = TownHearing_Crosses(r, ear, at, ($9 = { v: null }), ($10 = { v: null })), (enter = $9.v), (leave = $10.v), $11)) { continue;
}for (let t of [enter, leave]) { { if (((t <= 0) || (t >= 1))) { continue;
}let door = TownHearing_DoorOff(r, [($at(ear, 0) + (($at(at, 0) - $at(ear, 0)) * t)), ($at(ear, 1) + (($at(at, 1) - $at(ear, 1)) * t)), ($at(ear, 2) + (($at(at, 2) - $at(ear, 2)) * t))]);
if (r.Holds(ear)) { (door = Math.min(door, TownHearing_DoorOff(r, ear)));
}(walls = (walls + (0.35 + (0.65 * TownHearing_Clamp(((door - 0.8) / 2.6))))));
}
}
if (((walls * 0.75) >= 1)) { return 1;
}}
}
return (walls * 0.75);
}
}
function TownHearing_Fall(near, far, d, steep) { { if ((d >= far)) { return 0;
}let edge = TownHearing_Clamp(((d - (far * 0.6)) / (far * 0.4)));
return (((d <= near) ? 1 : Math.pow((near / d), steep)) * (1 - ((edge * edge) * (3 - (2 * edge)))));
}
}
function TownHearing_Far(a, b) { { return Math.sqrt((((($at(a, 0) - $at(b, 0)) * ($at(a, 0) - $at(b, 0))) + (($at(a, 1) - $at(b, 1)) * ($at(a, 1) - $at(b, 1)))) + (($at(a, 2) - $at(b, 2)) * ($at(a, 2) - $at(b, 2)))));
}
}
function TownHearing_Flat(x, z) { { return Math.sqrt(((x * x) + (z * z)));
}
}
function TownHearing_Gain(dull) { { return Math.pow(10, (((-12) * dull) / 20));
}
}
function TownHearing_Heard(town, shape, ear, now) { let $18, $19, $20; { let cap, under; const Add = (i, spot, struck, share) => { let $12, $13, $14, $15, $16, $17; { let s = $at(town.sounds, i);
let round = (s.place === "round");
let open = (round || (s.place === "canopy"));
let at = (round ? ear : TownHearing_PlaceOf(town, s, spot, (struck ?? new TownStroke()), ear, cap, shape));
if ((at == null)) { return;
}let loud = ((((s.level * share) * ((($12 = struck) == null ? null : $12.loud) ?? 1)) * (open ? (round ? 1 : under) : TownHearing_Fall(s.near, s.far, TownHearing_Far(at, ear), s.steep))) * (s.wind ? TownHearing_WindAt(now.clock) : 1));
if ((loud < 0.004)) { return;
}let dull = (open ? (indoors ? 0.75 : 0) : TownHearing_Dulled(shape, ear, at));
let together = (((!indoors && (cap >= 0)) && !open) && (TownHearing_Flat(($at(at, 0) - $at($at(shape.canopies, cap), 0)), ($at(at, 2) - $at($at(shape.canopies, cap), 2))) < $at($at(shape.canopies, cap), 3)));
(loud = (loud * (TownHearing_Gain(dull) * (together ? (1 + (0.25 * under)) : 1))));
if ((loud < 0.004)) { return;
}let wet = (open ? 0 : (indoors ? 0.12 : (0.06 + ((together ? 0.3 : 0.1) * under))));
all.push(($13 = new TownVoice(), ($13.sound = i), ($13.spot = spot), ($13.k = ((($14 = struck) == null ? null : $14.k) ?? 0n)), ($13.stroke = (struck != null)), ($13.clip = s.clip), ($13.at = at), ($13.loud = loud), ($13.dull = dull), ($13.wet = wet), ($13.start = ((($15 = struck) == null ? null : $15.start) ?? 0)), ($13.pitch = ((($16 = struck) == null ? null : $16.pitch) ?? 1)), ($13.take = ((($17 = struck) == null ? null : $17.take) ?? 0)), $13));
return;
}
};
($18 = TownHearing_CapOver(shape, ear), (cap = $18[0]), (under = $18[1]));
let indoors = $list(shape.rooms).some((v) => ((r) => { { return r.Holds(ear);
}
})(v));
let all = [];
{ let i = 0;
for (; (i < town.sounds.length); (i = (i + 1 | 0))) { let s = $at(town.sounds, i);
if ((s.walks != null)) { continue;
}let clip = town.clips.get(s.clip);
if (!Number.isNaN(s.when)) { let gone; let into = (($19 = now.evening, ($19 != null && ((gone = $19), true))) ? (gone - s.when) : (-Infinity));
if (((into > (-0.25)) && (into < $at($at(clip.takes, 0), 1)))) { Add(i, 0, ($20 = new TownStroke(), ($20.k = BigInt(now.jumps)), ($20.start = (now.clock - into)), ($20.pitch = 1), ($20.loud = 1), $20), 1);
}continue;
}
{ let spot = 0;
for (; (spot < s.Spots); (spot = (spot + 1 | 0))) { if (clip.Loops) { Add(i, spot, null, (TownHearing_ShareAt(s.hours, now.hour) * ((s.wet != null) ? ($at(s.wet, 0) + (($at(s.wet, 1) - $at(s.wet, 0)) * now.wet)) : 1)));
continue;
}
let lasts = ($most($list(clip.takes), ((t) => { { return $at(t, 1);
}
})) * 1.3);
for (let k of TownHearing_Strokes(town, i, spot, (now.clock - lasts), (now.clock + 0.25), now)) { { if (((k.start + ($at($at(clip.takes, k.take), 1) / k.pitch)) > now.clock)) { Add(i, spot, k, 1);
}}}
}
}
}
}
return $list($list($then($order(all, ((v) => { { return v.loud;
}
}), -1), ((v) => { { return v.Key;
}
}), 1)).slice(0, Math.max(0, 12))).slice().map($copy);
}
}
function TownHearing_Luck(seed, a, b, salt) { { { let h = (((((((Math.imul((seed >>> 0), 374761393) >>> 0) ^ (Math.imul((a >>> 0), 668265263) >>> 0)) >>> 0) ^ (Math.imul((b >>> 0), 1274126177) >>> 0)) >>> 0) ^ (Math.imul((salt >>> 0), 1103515245) >>> 0)) >>> 0);
(h = (Math.imul(((h ^ (h >>> 15)) >>> 0), 2246822519) >>> 0));
(h = (Math.imul(((h ^ (h >>> 13)) >>> 0), 3266489917) >>> 0));
return (((h ^ (h >>> 16)) >>> 0) / 4294967296);
}
}
}
function TownHearing_NearestOn(line, p) { let $21; { let best = $at(line, 0);
let least = Infinity;
{ let i = 1;
for (; (i < line.length); (i = (i + 1 | 0))) { let a = $at(line, (i - 1 | 0));
let b = $at(line, i);
let x = ($at(b, 0) - $at(a, 0));
let y = ($at(b, 1) - $at(a, 1));
let z = ($at(b, 2) - $at(a, 2));
let whole = ((x * x) + (z * z));
let t = TownHearing_Clamp((((($at(p, 0) - $at(a, 0)) * x) + (($at(p, 2) - $at(a, 2)) * z)) / ((whole === 0) ? 1 : whole)));
let q = [($at(a, 0) + (x * t)), ($at(a, 1) + (y * t)), ($at(a, 2) + (z * t))];
let off = TownHearing_Far(q, p);
if ((off < least)) { ($21 = [q, off], (best = $21[0]), (least = $21[1]));
}}
}
return best;
}
}
function TownHearing_OffLine(line, p) { { return TownHearing_Far(TownHearing_NearestOn(line, p), p);
}
}
function TownHearing_PlaceOf(town, s, spot, stroke, ear, cap, shape) { { if ((s.at != null)) { return $at(s.at, spot);
}if ((s.line != null)) { return TownHearing_NearestOn(s.line, ear);
}if ((s.paths != null)) { let a = $at($at(s.paths, spot), 0);
let b = $at($at(s.paths, spot), 1);
return [($at(a, 0) + (($at(b, 0) - $at(a, 0)) * stroke.along)), ($at(a, 1) + (($at(b, 1) - $at(a, 1)) * stroke.along)), ($at(a, 2) + (($at(b, 2) - $at(a, 2)) * stroke.along))];
}
if ((cap < 0)) { return null;
}let c = $at(shape.canopies, cap);
if ((s.place !== "rim")) { return [($at(c, 0) + (($at(ear, 0) - $at(c, 0)) * 0.6)), $at(c, 1), ($at(c, 2) + (($at(ear, 2) - $at(c, 2)) * 0.6))];
}let way = (Math.atan2(($at(ear, 2) - $at(c, 2)), ($at(ear, 0) - $at(c, 0))) + (2.4 * (TownHearing_Unit(town.seed, BigInt(cap), stroke.k, 9) - 0.5)));
return [($at(c, 0) + (Math.cos(way) * $at(c, 3))), ($at(ear, 1) - 1.4), ($at(c, 2) + (Math.sin(way) * $at(c, 3)))];
}
}
function TownHearing_ShareAt(hours, hour) { { if ((hours == null)) { return 1;
}let h = (((hour % 24) + 24) % 24);
{ let i = 0;
for (; (i < hours.length); (i = (i + 1 | 0))) { let a = $at(hours, i);
let b = $at(hours, $rem((i + 1 | 0), hours.length));
let lasts = ((($at(b, 0) - $at(a, 0)) + 24) % 24);
let gone = (((h - $at(a, 0)) + 24) % 24);
if ((lasts === 0)) { (lasts = 24);
}if ((gone <= lasts)) { return ($at(a, 1) + ((($at(b, 1) - $at(a, 1)) * gone) / lasts));
}}
}
return 0;
}
}
function TownHearing_Strokes(town, i, spot, from, to, now) { let $22, $23; { let s = $at(town.sounds, i);
let found = [];
let own = BigInt((Math.imul(i, 97) + spot | 0));
let path = (($22 = s.paths) == null ? null : $at($22, spot));
let on = ((path != null) ? (TownHearing_Far($at(path, 0), $at(path, 1)) / s.pace) : ((s.bout != null) ? $at(s.bout, 0) : 0));
let round = ((on > 0) ? (on + ((s.rests >= 0) ? s.rests : $at(s.bout, 1))) : 0);
let share = ((TownHearing_ShareAt(s.hours, now.hour) * ((s.wet != null) ? ($at(s.wet, 0) + (($at(s.wet, 1) - $at(s.wet, 0)) * now.wet)) : 1)) * (s.stirred ? now.stirred : 1));
let half = (town.clips.get(s.clip).takes.length >> 1);
let low = ((s.pitch != null) ? $at(s.pitch, 0) : 0.95);
let high = ((s.pitch != null) ? $at(s.pitch, 1) : 1.06);
{ let k = $l($dl(Math.floor((from / s.every))) - 1n);
for (; ((Number(k) * s.every) <= to); (k = $l(k + 1n))) { let start = ((Number(k) + (s.loose * TownHearing_Unit(town.seed, own, k, 1))) * s.every);
if (((start < from) || (start > to))) { continue;
}let along = 0;
let chance = TownHearing_Unit(town.seed, own, k, 2);
if ((round > 0)) { let run = (start + (round * TownHearing_Unit(town.seed, own, 0n, 3)));
let bout = $dl(Math.floor((run / round)));
(along = ((run - (Number(bout) * round)) / on));
if ((along > 1)) { continue;
}if ((TownHearing_Unit(town.seed, own, bout, 4) < 0.5)) { (along = (1 - along));
}(chance = TownHearing_Unit(town.seed, own, bout, 5));
}
if ((chance >= share)) { continue;
}found.push(($23 = new TownStroke(), ($23.spot = spot), ($23.k = k), ($23.start = start), ($23.along = along), ($23.take = ((half > 0) ? (Math.imul(Number(BigInt.asIntN(32, (k & 1n))), half) + $i(Math.floor((TownHearing_Unit(town.seed, own, k, 6) * half))) | 0) : 0)), ($23.pitch = (low + ((high - low) * TownHearing_Unit(town.seed, own, k, 7)))), ($23.loud = (0.72 + (0.28 * TownHearing_Unit(town.seed, own, k, 8)))), $23));
}
}
return found;
}
}
function TownHearing_Unit(seed, a, b, salt) { { return TownHearing_Luck(seed, Number(BigInt.asIntN(32, a)), Number(BigInt.asIntN(32, b)), salt);
}
}
function TownHearing_WindAt(clock) { { return ((0.62 + (0.24 * Math.sin(((clock * 0.19) + (1.7 * Math.sin((clock * 0.037))))))) + (0.14 * Math.sin(((clock * 0.43) + 2))));
}
}
let $24; let Murmur_smallWords = ($24 = new $Table(), $24.joins("a"), $24.joins("an"), $24.joins("the"), $24.joins("of"), $24.joins("by"), $24.joins("in"), $24.joins("on"), $24.joins("to"), $24.joins("is"), $24.joins("it"), $24.joins("at"), $24.joins("as"), $24.joins("and"), $24.joins("or"), $24.joins("if"), $24.joins("for"), $24.joins("you"), $24.joins("we"), $24.joins("he"), $24.joins("she"), $24.joins("they"), $24.joins("that"), $24.joins("than"), $24.joins("then"), $24.joins("be"), $24.joins("are"), $24.joins("was"), $24.joins("with"), $24.joins("from"), $24.joins("your"), $24.joins("our"), $24.joins("its"), $24.joins("do"), $24.joins("so"), $24);
let TalkWords_Ones = ["no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"];
let TalkWords_Tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
export const Murmur$ = { Salt: 5303, ChildPitch: 5, OldPitch: (-2), OwnPitch: 1.5, LeadSoftness: 0.5, Unstressed: 0.75, LastLeans: 1.5499999523162842, SmallLeans: 0.6800000071525574, StressLeans: 1.2200000286102295, OwnLean: 0.14000000059604645, FallSyllables: 3, RiseSyllables: 2, Syllables: Murmur_Syllables, Beats: Murmur_Beats, Seconds: Murmur_Seconds, Sounds: Murmur_Sounds };
export const TownHearing$ = { Most: 12, Salted: 97, WallDulls: 0.75, DoorDulls: 0.35, Ahead: 0.25, Quietest: 0.004, Luck: TownHearing_Luck, ShareAt: TownHearing_ShareAt, Fall: TownHearing_Fall, Cutoff: TownHearing_Cutoff, CapOver: TownHearing_CapOver, OffLine: TownHearing_OffLine, Strokes: TownHearing_Strokes, Heard: TownHearing_Heard, Unit: TownHearing_Unit, WindAt: TownHearing_WindAt, Dulled: TownHearing_Dulled, Gain: TownHearing_Gain };
export const TownShape_Room$ = { Below: 0.3, make: (...a) => new TownShape_Room().$new(...a) };
export const CityMurmur$ = { make: () => new CityMurmur() };
export const Muffle$ = { DownDb: (-12), OpenHz: 16000, ShutHz: 450, UnderAt: 0.25, UpAt: 0.05000000074505806, Hold: 0.3499999940395355, GoingUnder: 0.05999999865889549, ComingUp: 0.11999999731779099, FirstBreath: 1.399999976158142, make: () => new Muffle() };
export const MurmurBeat$ = { make: () => new MurmurBeat() };
export const TownNow$ = { make: () => new TownNow() };
export const TownShape$ = { make: () => new TownShape() };
export const TownSounds$ = { make: () => new TownSounds() };
export const TownSounds_Clip$ = { make: () => new TownSounds_Clip() };
export const TownSounds_Sound$ = { make: () => new TownSounds_Sound() };
export const TownStroke$ = { make: () => new TownStroke() };
export const TownVoice$ = { make: () => new TownVoice() };
