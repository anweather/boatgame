// The cave's hearing, made from the game's C# by tools/dark-by-ear/rules.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $l = (v) => BigInt.asIntN(64, v);
const $dl = (v) => (v >= -9223372036854775808 && v < 9223372036854775808 ? BigInt(Math.trunc(v)) : -9223372036854775808n);
const $lf = (v) => $f(Number(v > -9007199254740992n && v < 9007199254740992n ? v : ((v >> 11n) | (v & 2047n ? 1n : 0n)) << 11n));
class CaveCome {
  constructor() { this.comes = false; this.corners = 0; this.dull = 0; this.loud = 0; this.metres = 0; this.turned = 0; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new CaveCome(); o.comes = this.comes; o.corners = this.corners; o.dull = this.dull; o.loud = this.loud; o.metres = this.metres; o.turned = this.turned; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.comes = o.comes; this.corners = o.corners; this.dull = o.dull; this.loud = o.loud; this.metres = o.metres; this.turned = o.turned; this.x = o.x; this.y = o.y; this.z = o.z; }
}
class CaveDripped {
  constructor() { this.at = 0; this.drop = 0; this.k = 0n; this.loud = 0; }
  $copy() { const o = new CaveDripped(); o.at = this.at; o.drop = this.drop; o.k = this.k; o.loud = this.loud; return o; }
  $set(o) { this.at = o.at; this.drop = o.drop; this.k = o.k; this.loud = o.loud; }
}
class CaveDrop {
  constructor() { this.every = 0; this.falls = 0; this.first = 0; this.x = 0; }
  $copy() { const o = new CaveDrop(); o.every = this.every; o.falls = this.falls; o.first = this.first; o.x = this.x; return o; }
  $set(o) { this.every = o.every; this.falls = o.falls; this.first = o.first; this.x = o.x; }
}
class CaveHeard {
  constructor() { this.hollow = 0; this.left = null; this.lost = 0; this.nearest = 0; this.open = 0; this.right = null; this.singsHz = 0; this.singsSeconds = 0; this.wall = 0; }
  Answer(a) { let $1, $2, $3, $4; { let b = 0;
let c = 0;
{ let d = ($1 = $i($f(a / 0.009999999776482582)), ((25 > $1) ? 25 : $1));
for (; (((d + 4 | 0) + 25 | 0) < $at(this.left, 0).length); (d = (d + 1 | 0))) { let e = 0;
let f = 0;
{ let g = 0;
for (; (g < 4); (g = (g + 1 | 0))) { (e = $f(e + ($2 = (d + g | 0), $f($at($at(this.left, 1), $2) + $at($at(this.right, 1), $2)))));
}}
{ let g = 1;
for (; (g <= 25); (g = (g + 1 | 0))) { (f = $f(f + ($3 = (d - g | 0), $f($at($at(this.left, 1), $3) + $at($at(this.right, 1), $3)))));
}}
let h = $f($f(e / 4) / $f($f(f / 25) + 9.999999717180685E-10));
if (((e < 1.999999987845058E-08) || (h <= b))) { continue;
}(b = h);
let i = d;
{ let g = 1;
for (; (g < 4); (g = (g + 1 | 0))) { if ((($4 = (d + g | 0), $f($at($at(this.left, 1), $4) + $at($at(this.right, 1), $4))) > $f($at($at(this.left, 1), i) + $at($at(this.right, 1), i)))) { (i = (d + g | 0));
}}}
(c = $f($f($f(i) + 0.5) * 0.009999999776482582));
}
}
return [c, b];
}
}
  At(j, k) { { return $f($at($at(this.left, j), k) + $at($at(this.right, j), k));
}
}
  Between(j, l, m) { let $1, $2, $3; { let n = 0;
{ let d = ($1 = $i($f(l / 0.009999999776482582)), ((0 > $1) ? 0 : $1));
for (; (d < ($2 = $at(this.left, 0).length, $3 = $i($f(m / 0.009999999776482582)), (($2 < $3) ? $2 : $3))); (d = (d + 1 | 0))) { (n = $f(n + $f($at($at(this.left, j), d) + $at($at(this.right, j), d))));
}}
return n;
}
}
  get Bins() { { return $at(this.left, 0).length;
}
}
  $new(o) { { (this.left = $made(3, () => null));
(this.right = $made(3, () => null));
{ let p = 0;
for (; (p < 3); (p = (p + 1 | 0))) { $put(this.left, p, $made(o, () => 0));
$put(this.right, p, $made(o, () => 0));
}
}
}
return this; }
  get Close() { { return this.Between(1, 0, 0.019999999552965164);
}
}
  Dies(j) { let $1; { let q = this.Between(j, 0, $f($f($at(this.left, 0).length) * 0.009999999776482582));
if ((q <= 0)) { return 0;
}let r = q;
let l = (-1);
{ let d = 0;
for (; (d < $at(this.left, 0).length); (d = (d + 1 | 0))) { (r = $f(r - $f($at($at(this.left, j), d) + $at($at(this.right, j), d))));
let s = $f(((r > 0) ? r : 0) / q);
if (((l < 0) && (s < 0.31619998812675476))) { (l = $f($f(d) * 0.009999999776482582));
}if ((s < 0.003160000080242753)) { return $f(($1 = $f($f($f(d) * 0.009999999776482582) - l), ((0.009999999776482582 > $1) ? 0.009999999776482582 : $1)) * 3);
}}
}
return $f($f($at(this.left, 0).length) * 0.009999999776482582);
}
}
  get Late() { { return this.Between(1, 0.07999999821186066, $f($f($at(this.left, 0).length) * 0.009999999776482582));
}
}
}
class CaveWays {
  constructor() { this.metres = null; this.points = null; this.rock = null; }
  $new(t, u, v) { { (this.rock = t);
(this.points = u);
(this.metres = $made(u.length, () => null));
{ let g = 0;
for (; (g < u.length); (g = (g + 1 | 0))) { $put(this.metres, g, $made(u.length, () => 0));
}}
{ let g = 0;
for (; (g < u.length); (g = (g + 1 | 0))) { { let d = (g + 1 | 0);
for (; (d < u.length); (d = (d + 1 | 0))) { let w = CaveWays_Far($at(u, g), $at(u, d));
let x = ((w <= v) && CaveEcho_Sees(t, $at($at(u, g), 0), $at($at(u, g), 1), $at($at(u, g), 2), $at($at(u, d), 0), $at($at(u, d), 1), $at($at(u, d), 2)));
$put($at(this.metres, g), d, $put($at(this.metres, d), g, (x ? w : (-1))));
}
}
}}
}
return this; }
  Comes(l, y) { let $1, $2, $3, $4; { if (this.Open(l, y)) { return this.Told(($1 = [], $1.push(l), $1.push(y), $1));
}let z = this.points.length;
let A = $made(z, () => 0);
let B = $made(z, () => 0);
let C = $made(z, () => false);
{ let g = 0;
for (; (g < z); (g = (g + 1 | 0))) { $put(B, g, (-1));
$put(A, g, (((CaveWays_Far(l, $at(this.points, g)) < 200) && this.Open(l, $at(this.points, g))) ? CaveWays_Far(l, $at(this.points, g)) : 3.4028234663852886E+38));
}
}
let D = (-1);
let E = 3.4028234663852886E+38;
{ let F = 0;
for (; (F < z); (F = (F + 1 | 0))) { let c = (-1);
{ let g = 0;
for (; (g < z); (g = (g + 1 | 0))) { if (((!$at(C, g) && ($at(A, g) < 3.4028234663852886E+38)) && ((c < 0) || ($at(A, g) < $at(A, c))))) { (c = g);
}}}
if (((c < 0) || ($at(A, c) >= E))) { break;
}$put(C, c, true);
let f = (($at(B, c) < 0) ? l : $at(this.points, $at(B, c)));
if (((CaveWays_Far($at(this.points, c), y) < 200) && this.Open($at(this.points, c), y))) { let G = $f($f($at(A, c) + CaveWays_Far($at(this.points, c), y)) + $f(5 * CaveWays_Turn(f, $at(this.points, c), y)));
if ((G < E)) { ($2 = [G, c], (E = $2[0]), (D = $2[1]));
}}
{ let g = 0;
for (; (g < z); (g = (g + 1 | 0))) { if (($at(C, g) || ($at($at(this.metres, c), g) < 0))) { continue;
}let H = $f($f($at(A, c) + $at($at(this.metres, c), g)) + $f(5 * CaveWays_Turn(f, $at(this.points, c), $at(this.points, g))));
if ((H >= $at(A, g))) { continue;
}$put(A, g, H);
$put(B, g, c);
}
}
}
}
if ((D < 0)) { return ($3 = new CaveCome(), ($3.comes = false), $3);
}let I = ($4 = [], $4.push(y), $4);
{ let c = D;
for (; (c >= 0); (c = $at(B, c))) { I.splice(0, 0, $at(this.points, c));
}}
I.splice(0, 0, l);
return this.Told(I);
}
}
  Open(J, p) { { return CaveEcho_Sees(this.rock, $at(J, 0), $at(J, 1), $at(J, 2), $at(p, 0), $at(p, 1), $at(p, 2));
}
}
  Told(I) { let $1, $2, $3; { let K = ($1 = new CaveCome(), ($1.comes = true), ($1.loud = 1), $1);
let L = 0;
{ let g = 1;
for (; (g < I.length); (g = (g + 1 | 0))) { let M = CaveWays_Far($at(I, (g - 1 | 0)), $at(I, g));
(K.metres = $f(K.metres + M));
if ((this.rock($f($f($at($at(I, (g - 1 | 0)), 0) + $at($at(I, g), 0)) * 0.5), $f($f($at($at(I, (g - 1 | 0)), 1) + $at($at(I, g), 1)) * 0.5), $f($f($at($at(I, (g - 1 | 0)), 2) + $at($at(I, g), 2)) * 0.5)) < 5)) { (L = $f(L + M));
}if (((g + 1 | 0) >= I.length)) { continue;
}let N = CaveWays_Turn($at(I, (g - 1 | 0)), $at(I, g), $at(I, (g + 1 | 0)));
(K.turned = $f(K.turned + N));
if ((N > 0.11999999731779099)) { (K.corners = (K.corners + 1 | 0));
}let O = $f(2 * this.rock($at($at(I, g), 0), $at($at(I, g), 1), $at($at(I, g), 2)));
let P = Mathf_Clamp01($f(1 - $f(O / 1.2000000476837158)));
(K.loud = $f(K.loud * $f(1 - $f(0.5 * P))));
}
}
(K.loud = $f(K.loud * $f($f($f(Math.exp($f((-1.6799999475479126) * K.turned))) * $f(Math.pow($f(1 / ($2 = K.metres, ((1 > $2) ? 1 : $2))), 0.75))) * $f(Math.pow(10, $f($f((-0.15000000596046448) * L) / 20))))));
(K.dull = Mathf_Clamp01($f($f(0.800000011920929 * K.turned) + $f(0.0010999999940395355 * K.metres))));
let Q = $at(I, (I.length - 2 | 0));
let y = $at(I, (I.length - 1 | 0));
let R = ($3 = CaveWays_Far(Q, y), ((9.999999747378752E-05 > $3) ? 9.999999747378752E-05 : $3));
(K.x = $f($at(y, 0) + $f($f($f($at(Q, 0) - $at(y, 0)) / R) * K.metres)));
(K.y = $f($at(y, 1) + $f($f($f($at(Q, 1) - $at(y, 1)) / R) * K.metres)));
(K.z = $f($at(y, 2) + $f($f($f($at(Q, 2) - $at(y, 2)) / R) * K.metres)));
return K;
}
}
}
class Muffle {
  constructor() { }
}
function CaveAir_Along(S) { let $1; { return $f($f($f(($1 = $f(S / 11), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1)) * 2) - 1) * 7);
}
}
function CaveAir_Breath(S) { { let N = $f(S / 11);
let T = $f(0.5 - $f(0.5 * $f(Math.cos($f(6.2831854820251465 * $f(N + $f(0.11999999731779099 * $f(Math.sin($f(N * 1.7000000476837158))))))))));
return $f($f(0.35749998688697815 + $f(0.44999998807907104 * T)) + $f(0.19249999523162842 * $f(0.5 + $f(0.5 * $f(Math.sin($f($f(N * 2.309999942779541) + 1)))))));
}
}
function CaveAir_Drips(U, l, m) { let $1, $2, $3; { let q = [];
{ let g = 0;
for (; (g < U.length); (g = (g + 1 | 0))) { let V = $at(U, g);
{ let d = $dl(($1 = $f(Math.floor($f($f(l - V.first) / V.every))), ((0 > $1) ? 0 : $1)));
for (; ($f(V.first + $f($lf(d) * V.every)) < m); (d = $l(d + 1n))) { let c = $f(V.first + $f($lf(d) * V.every));
if ((c < l)) { continue;
}q.push(($2 = new CaveDripped(), ($2.drop = g), ($2.k = d), ($2.at = c), ($2.loud = $f(Mathf_Clamp_Single_Single_Single($f(0.3499999940395355 + $f(0.10000000149011612 * $f(Math.sqrt(($3 = V.falls, ((0 > $3) ? 0 : $3)))))), 0.3499999940395355, 1) * $f(0.8500000238418579 + $f(0.15000000596046448 * CaveEcho_Luck(g, Number(BigInt.asIntN(32, d)), 21))))), $2));
}
}
}
}
return q;
}
}
function CaveAir_Falls(W) { { return $f(Math.sqrt($f($f(2 * W) / 9.8100004196167)));
}
}
function CaveAir_HeardAfter(W) { { return $f($f(Math.sqrt($f($f(2 * W) / 9.8100004196167))) + $f(W / 343));
}
}
function CaveAir_Hz(X, O) { { return Mathf_Clamp_Single_Single_Single($f(260 + $f($f($f(0.20000000298023224 * Math.abs(X)) * 70) / ((0.10000000149011612 > O) ? 0.10000000149011612 : O))), 260, 1100);
}
}
function CaveAir_Loud(X) { { let Y = Mathf_Clamp01($f($f(Math.abs(X) - 0.6000000238418579) / 5.400000095367432));
return $f(Y * Y);
}
}
function CaveAir_ShowsAlong(S) { let $1; { let c = ($1 = $f(S / 11), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1));
return $f(Math.pow($f(Math.sin($f(3.1415927410125732 * c))), 1.5));
}
}
function CaveAir_Struck(Z) { { return Mathf_Clamp_Single_Single_Single($f(0.3499999940395355 + $f(0.10000000149011612 * $f(Math.sqrt(((0 > Z) ? 0 : Z))))), 0.3499999940395355, 1);
}
}
function CaveAnswer_Large(aa) { { return Mathf_Clamp01($f($f($f(aa.open - aa.lost) - 0.03999999910593033) / 0.11999999731779099));
}
}
function CaveAnswer_Lift(W, ab) { let $1; { return $f(Math.pow(($1 = $f(W / 12), ((1 > $1) ? 1 : $1)), $f(1.2999999523162842 * ab)));
}
}
function CaveAnswer_Samples(aa, ac, ad) { let $1, $2, $3; { let o = $at(aa.left, 0).length;
let ae = $i($f(0.009999999776482582 * $f(ad)));
let z = Math.imul(o, ae);
let af = $made(z, () => 0);
let ag = $f(1 - $f(Math.exp($f((-2638.93798828125) / $f(ad)))));
let ah = $f(1 - $f(Math.exp($f((-16336.2822265625) / $f(ad)))));
let ab = CaveAnswer_Large(aa);
let W = 3.429999828338623;
{ let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { let ai = (ac ? $at(aa.right, j) : $at(aa.left, j));
let J = 0;
let p = 0;
let aj = 0;
{ let d = 0;
for (; (d < o); (d = (d + 1 | 0))) { let ak = $f($at(ai, d) * $f(Math.pow(($1 = $f($f($f($f(d) + 0.5) * W) / 12), ((1 > $1) ? 1 : $1)), $f(1.2999999523162842 * ab))));
let H = (((d + 1 | 0) < o) ? $f($at(ai, (d + 1 | 0)) * $f(Math.pow(($2 = $f($f($f($f(d) + 1.5) * W) / 12), ((1 > $2) ? 1 : $2)), $f(1.2999999523162842 * ab)))) : 0);
let al = ($f($f(d) * 0.009999999776482582) < 0.09000000357627869);
let l = $f(Math.sqrt($f($f(2 * ak) / $f(ae))));
let m = $f(Math.sqrt($f($f(2 * H) / $f(ae))));
{ let g = 0;
for (; (g < ae); (g = (g + 1 | 0))) { let c = (Math.imul(d, ae) + g | 0);
let am = CaveEcho_Luck(c, j, (ac ? 12 : 11));
let an = 0;
if (al) { (an = (((g % 11 | 0) === $i($f(CaveEcho_Luck((c / 11 | 0), 7, 13) * 11))) ? $f(((am < 0.5) ? (-1) : 1) * $f(Math.sqrt($f($f(22 * ak) / $f(ae))))) : 0));
}
 else { (an = $f($f($f($f(am * 2) - 1) * 1.7319999933242798) * $f(l + $f($f(m - l) * Mathf_Clamp01($f($f(g) / $f(ae)))))));
}if ((j === 0)) { (J = $f(J + $f($f(an - J) * ag)));
(p = $f(p + $f($f(J - p) * ag)));
$put(af, c, $f($at(af, c) + p));
}
 else { if ((j === 1)) { (J = $f(J + $f($f(an - J) * ag)));
(p = $f(p + $f($f(an - p) * ah)));
(aj = $f(aj + $f($f($f(p - J) - aj) * ah)));
$put(af, c, $f($at(af, c) + aj));
}
 else { (J = $f(J + $f($f(an - J) * ah)));
$put(af, c, $f($at(af, c) + $f(an - J)));
}
}}
}
}
}
}
}
CaveAnswer_Sing(aa, af, ad);
let ao = ($3 = $i($f(0.11999999731779099 * $f(ad))), ((z < $3) ? z : $3));
{ let g = 0;
for (; (g < ao); (g = (g + 1 | 0))) { $put(af, ((z - 1 | 0) - g | 0), $f($at(af, ((z - 1 | 0) - g | 0)) * $f($f(g) / $f(ao))));
}}
return af;
}
}
function CaveAnswer_Sing(aa, af, ad) { let $1; { if ((aa.singsHz <= 0)) { return;
}{ let ap = 1;
for (; (ap <= 3); (ap = (ap + 1 | 0))) { let aq = $f(aa.singsHz * $f(ap));
let ar = $f(6.900000095367432 / $f($f(aa.singsSeconds / $f(ap)) * $f(ad)));
let as_ = $f($f(6.2831854820251465 * aq) / $f(ad));
let at = $f($f(0.05000000074505806 * $f(Math.sqrt($f($f(aa.Between(1, 0, 0.019999999552965164) * aq) / $f(ad))))) / $f(ap));
{ let g = 0;
for (; (g < af.length); (g = (g + 1 | 0))) { let au = $f(Math.exp($f((-ar) * $f(g))));
if ((au < 9.999999747378752E-05)) { break;
}$put(af, g, $f($at(af, g) + $f($f($f(at * au) * $f(Math.sin($f(as_ * $f(g))))) * ($1 = $f($f(g) / $f(0.004000000189989805 * $f(ad))), ((1 < $1) ? 1 : $1)))));
}
}
}
}
}
}
function CaveEcho_AirDrinks(j) { { return ((j === 0) ? 2.9999999242136255E-05 : ((j === 1) ? 0.00039999998989515007 : 0.004000000189989805));
}
}
function CaveEcho_Give(af, r, av, s, ai) { { let k = $i($f($f(av / 343) / 0.009999999776482582));
if ((k >= $at(af.left, 0).length)) { return;
}let aw = $f(0.5 + $f(0.41999998688697815 * Mathf_Clamp_Single_Single_Single(ai, (-1), 1)));
{ let p = 0;
for (; (p < 3); (p = (p + 1 | 0))) { let ax = $at(af.right, p);
let ay = $at(af.left, p);
$put(ax, k, $f($at(ax, k) + $f($f($at(r, p) * s) * aw)));
$put(ay, k, $f($at(ay, k) + $f($f($at(r, p) * s) * $f(1 - aw))));
}
}
}
}
function CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single(t, az, l, y, I, aA, aB) { { return CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32(t, az, l, y, I, aA, aB, 384);
}
}
function CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32(t, az, l, y, I, aA, aB, aC) { let $1, $2, $3, $4, $5, $6; { let af = new CaveHeard().$new($i($f(((aA < 6) ? aA : 6) / 0.009999999776482582)));
let w = $f($f($f($at(af.left, 0).length) * 0.009999999776482582) * 343);
let aD = ($1 = $f(Math.sqrt($f($f($at(I, 0) * $at(I, 0)) + $f($at(I, 2) * $at(I, 2))))), ((9.999999747378752E-05 > $1) ? 9.999999747378752E-05 : $1));
let aE = $f($at(I, 2) / aD);
let aF = $f((-$at(I, 0)) / aD);
let aG = 0;
let aH = 0;
let aI = 0;
let x = 0;
(af.nearest = 3.4028234663852886E+38);
let r = $made(3, () => 0);
{ let g = 0;
for (; (g < aC); (g = (g + 1 | 0))) { let aJ = $f(1 - $f($f(2 * $f($f(g) + 0.5)) / $f(aC)));
let aK = $f(Math.sqrt($f(1 - $f(aJ * aJ))));
let N = $f($f(g) * 2.399963140487671);
let aL = $f(aK * $f(Math.cos(N)));
let aM = aJ;
let aN = $f(aK * $f(Math.sin(N)));
let an = $at(l, 0);
let aO = $at(l, 1);
let aP = $at(l, 2);
let av = 0;
let aQ = 0;
let aR = false;
{ let p = 0;
for (; (p < 3); (p = (p + 1 | 0))) { $put(r, p, $f(1 / $f(aC)));
}}
{ let d = 0;
for (; (d < 160); (d = (d + 1 | 0))) { let aS = CaveEcho_Reach(t, an, aO, aP, aL, aM, aN, $f(w - av));
let aT = $f($at(y, 0) - an);
let aU = $f($at(y, 1) - aO);
let aV = $f($at(y, 2) - aP);
let aW = Mathf_Clamp_Single_Single_Single($f($f($f(aT * aL) + $f(aU * aM)) + $f(aV * aN)), 0, aS);
let aX = $f(aT - $f(aL * aW));
let aY = $f(aU - $f(aM * aW));
let aZ = $f(aV - $f(aN * aW));
let ba = $f($f($f(aX * aX) + $f(aY * aY)) + $f(aZ * aZ));
if ((aR && (aW > 0))) { let G = $f(aQ + aW);
let bb = $f($f($f(G * G) * 4) / $f(aC));
if ((ba < bb)) { CaveEcho_Give(af, r, $f(av + aW), $f(4 / ((bb > 0.1224999949336052) ? bb : 0.1224999949336052)), (-$f($f(aL * aE) + $f(aN * aF))));
}}
if (((d > 0) && (ba < 0.10239999741315842))) { { let p = 0;
for (; (p < 3); (p = (p + 1 | 0))) { $put(r, p, $f($at(r, p) * 0.3500000238418579));
}}
}(an = $f(an + $f(aL * aS)));
(aO = $f(aO + $f(aM * aS)));
(aP = $f(aP + $f(aN * aS)));
(av = $f(av + aS));
(aQ = $f(aQ + aS));
if (((av >= w) || ((av > aB) && (d === 0)))) { if ((d === 0)) { (aI = $f(aI + 1));
}break;
}
let bc = $f(t($f(an + 0.019999999552965164), aO, aP) - t($f(an - 0.019999999552965164), aO, aP));
let bd = $f(t(an, $f(aO + 0.019999999552965164), aP) - t(an, $f(aO - 0.019999999552965164), aP));
let be = $f(t(an, aO, $f(aP + 0.019999999552965164)) - t(an, aO, $f(aP - 0.019999999552965164)));
let z = $f(Math.sqrt($f($f($f(bc * bc) + $f(bd * bd)) + $f(be * be))));
if ((z < 9.999999974752427E-07)) { break;
}(bc = $f(bc / z));
(bd = $f(bd / z));
(be = $f(be / z));
let bf = az(an, aO, aP, bd);
let bg = ($2 = (-$f($f($f(aL * bc) + $f(aM * bd)) + $f(aN * be))), ((0.05000000074505806 > $2) ? 0.05000000074505806 : $2));
if ((d === 0)) { let bh = ((aS < aB) ? aS : aB);
if ((aS > 30)) { (x = $f(x + 1));
}(aG = $f(aG + $f($f(bh * bh) * bh)));
(aH = $f(aH + $f($f(bh * bh) / bg)));
(af.nearest = ($3 = af.nearest, (($3 < aS) ? $3 : aS)));
}
if ((bf === 4)) { if ((d === 0)) { (aI = $f(aI + 1));
}break;
}
{ let p = 0;
for (; (p < 3); (p = (p + 1 | 0))) { $put(r, p, $f($at(r, p) * $f($f(1 - $at(CaveWalls_drinks, (Math.imul(bf, 3) + p | 0))) * $f(Math.exp($f((-((p === 0) ? 2.9999999242136255E-05 : ((p === 1) ? 0.00039999998989515007 : 0.004000000189989805))) * aS))))));
}}
(an = $f(an + $f($f(bc * 0.019999999552965164) * 1.5)));
(aO = $f(aO + $f($f(bd * 0.019999999552965164) * 1.5)));
(aP = $f(aP + $f($f(be * 0.019999999552965164) * 1.5)));
let bi = $at(CaveWalls_scatters, bf);
(aT = $f($at(y, 0) - an));
(aU = $f($at(y, 1) - aO));
(aV = $f($at(y, 2) - aP));
let m = $f(Math.sqrt($f($f($f(aT * aT) + $f(aU * aU)) + $f(aV * aV))));
let bj = $f($f($f($f(aT * bc) + $f(aU * bd)) + $f(aV * be)) / ((m > 9.999999747378752E-05) ? m : 9.999999747378752E-05));
if (((((bj > 0) && ($f(av + m) < w)) && ($at(r, 1) > 9.999999960041972E-13)) && CaveEcho_Sees(t, an, aO, aP, $at(y, 0), $at(y, 1), $at(y, 2)))) { CaveEcho_Give(af, r, $f(av + m), $f($f($f(4 * bi) * bj) / ($4 = $f(m * m), (($4 > 0.1224999949336052) ? $4 : 0.1224999949336052))), $f((-$f($f(aT * aE) + $f(aV * aF))) / ((m > 9.999999747378752E-05) ? m : 9.999999747378752E-05)));
}if (($at(r, 0) < 9.999999717180685E-10)) { break;
}(aR = (CaveEcho_Luck(g, d, 1) >= bi));
if (aR) { let bk = $f(2 * $f($f($f(aL * bc) + $f(aM * bd)) + $f(aN * be)));
(aL = $f(aL - $f(bk * bc)));
(aM = $f(aM - $f(bk * bd)));
(aN = $f(aN - $f(bk * be)));
}
 else { let bl = $f($f(2 * CaveEcho_Luck(g, d, 2)) - 1);
let F = $f(6.2831854820251465 * CaveEcho_Luck(g, d, 3));
let bm = $f(Math.sqrt($f(1 - $f(bl * bl))));
(aL = $f(bc + $f(bm * $f(Math.cos(F)))));
(aM = $f(bd + bl));
(aN = $f(be + $f(bm * $f(Math.sin(F)))));
(aQ = 0);
}
let bn = ($5 = $f(Math.sqrt($f($f($f(aL * aL) + $f(aM * aM)) + $f(aN * aN)))), ((9.999999747378752E-05 > $5) ? 9.999999747378752E-05 : $5));
(aL = $f(aL / bn));
(aM = $f(aM / bn));
(aN = $f(aN / bn));
}
}
}
}
(af.hollow = $f($f($f($f(aG / $f(aC)) * 4) / 3) * 3.1415927410125732));
(af.wall = $f($f($f(aH / $f(aC)) * 4) * 3.1415927410125732));
(af.lost = $f(aI / $f(aC)));
(af.open = $f(x / $f(aC)));
($6 = CaveEcho_Sings(t, y), (af.singsHz = $6[0]), (af.singsSeconds = $6[1]));
return af;
}
}
function CaveEcho_Luck(bo, bp, bq) { { { let br = (((((Math.imul((bo >>> 0), 374761393) >>> 0) ^ (Math.imul((bp >>> 0), 668265263) >>> 0)) >>> 0) ^ (Math.imul((bq >>> 0), 1274126177) >>> 0)) >>> 0);
(br = (Math.imul(((br ^ (br >>> 15)) >>> 0), 2246822519) >>> 0));
(br = (Math.imul(((br ^ (br >>> 13)) >>> 0), 3266489917) >>> 0));
return $f($f((((br ^ (br >>> 16)) >>> 0) >>> 8)) / 16777216);
}
}
}
function CaveEcho_Reach(t, an, aO, aP, aL, aM, aN, w) { { let aS = 0;
{ let d = 0;
for (; (d < 400); (d = (d + 1 | 0))) { let V = t($f(an + $f(aL * aS)), $f(aO + $f(aM * aS)), $f(aP + $f(aN * aS)));
if ((V < 0.019999999552965164)) { return aS;
}(aS = $f(aS + V));
if ((aS >= w)) { return w;
}}
}
return aS;
}
}
function CaveEcho_Sees(t, an, aO, aP, bs, bt, bu) { { let aL = $f(bs - an);
let aM = $f(bt - aO);
let aN = $f(bu - aP);
let w = $f(Math.sqrt($f($f($f(aL * aL) + $f(aM * aM)) + $f(aN * aN))));
if ((w < 0.05000000074505806)) { return true;
}return (CaveEcho_Reach(t, an, aO, aP, $f(aL / w), $f(aM / w), $f(aN / w), w) >= w);
}
}
function CaveEcho_Sings(t, c) { { let b = 0;
let aq = 0;
let aA = 0;
let bv = CaveEcho_Reach(t, $at(c, 0), $at(c, 1), $at(c, 2), 0, 1, 0, 60);
{ let d = 0;
for (; (d < 24); (d = (d + 1 | 0))) { let J = $f($f($f(d) * 3.1415927410125732) / 24);
let aL = $f(Math.cos(J));
let aN = $f(Math.sin(J));
let bw = CaveEcho_Reach(t, $at(c, 0), $at(c, 1), $at(c, 2), aL, 0, aN, 2.5999999046325684);
let bx = CaveEcho_Reach(t, $at(c, 0), $at(c, 1), $at(c, 2), (-aL), 0, (-aN), 2.5999999046325684);
let O = $f(bw + bx);
if (((O > 1.600000023841858) || (bv < $f(O * 3)))) { continue;
}let by = 0;
{ let aJ = 0;
for (; (aJ < 4); (aJ = (aJ + 1 | 0))) { let aO = $f($at(c, 1) + $f($f($f(aJ) * O) * 0.699999988079071));
let as_ = $f(CaveEcho_Reach(t, $at(c, 0), aO, $at(c, 2), aL, 0, aN, 4) + CaveEcho_Reach(t, $at(c, 0), aO, $at(c, 2), (-aL), 0, (-aN), 4));
(by = $f(by + $f(0.25 * Mathf_Clamp01($f(1 - $f($f(2 * Math.abs($f(as_ - O))) / O))))));
}
}
if (((by < 0.800000011920929) || ($f(by / O) <= b))) { continue;
}(b = $f(by / O));
(aq = $f(343 / $f(2 * O)));
(aA = $f($f($f(6.900000095367432 * O) / 343) / $f(0.07000000029802322 + $f(0.5 * $f(1 - by)))));
}
}
return [aq, aA];
}
}
function CaveWalls_Drinks(az, j) { { return $at(CaveWalls_drinks, (Math.imul(az, 3) + j | 0));
}
}
function CaveWalls_Scatters(az) { { return $at(CaveWalls_scatters, az);
}
}
function CaveWays_Far(J, p) { { return $f(Math.sqrt($f($f($f($f($at(J, 0) - $at(p, 0)) * $f($at(J, 0) - $at(p, 0))) + $f($f($at(J, 1) - $at(p, 1)) * $f($at(J, 1) - $at(p, 1)))) + $f($f($at(J, 2) - $at(p, 2)) * $f($at(J, 2) - $at(p, 2))))));
}
}
function CaveWays_Turn(J, p, aj) { let $1, $2; { let bz = ($1 = CaveWays_Far(J, p), ((9.999999747378752E-05 > $1) ? 9.999999747378752E-05 : $1));
let bA = ($2 = CaveWays_Far(p, aj), ((9.999999747378752E-05 > $2) ? 9.999999747378752E-05 : $2));
let aW = $f($f($f($f($f($at(p, 0) - $at(J, 0)) * $f($at(aj, 0) - $at(p, 0))) + $f($f($at(p, 1) - $at(J, 1)) * $f($at(aj, 1) - $at(p, 1)))) + $f($f($at(p, 2) - $at(J, 2)) * $f($at(aj, 2) - $at(p, 2)))) / $f(bz * bA));
return Mathf_Clamp01($f($f(1 - aW) * 0.5));
}
}
function Muffle_Cutoff(bB) { let $1; { return $f(16000 * ($1 = Mathf_Clamp01(bB), $f(Math.pow(0.02812499925494194, $1))));
}
}
function Mathf_Abs_Single(bC) { { return Math.abs(bC);
}
}
function Mathf_Clamp_Single_Single_Single(bD, bE, bF) { { if ((bD < bE)) { (bD = bE);
} else { if ((bD > bF)) { (bD = bF);
}}return bD;
}
}
function Mathf_Clamp01(bD) { { if ((bD < 0)) { return 0;
}if ((bD > 1)) { return 1;
}return bD;
}
}
function Mathf_Cos(bC) { { return $f(Math.cos(bC));
}
}
function Mathf_Exp(bG) { { return $f(Math.exp(bG));
}
}
function Mathf_Floor(bC) { { return $f(Math.floor(bC));
}
}
function Mathf_Lerp(J, p, bH) { { return $f(J + $f($f(p - J) * Mathf_Clamp01(bH)));
}
}
function Mathf_Max_Single_Single(J, p) { { return ((J > p) ? J : p);
}
}
function Mathf_Max_Int32_Int32(J, p) { { return ((J > p) ? J : p);
}
}
function Mathf_Min_Single_Single(J, p) { { return ((J < p) ? J : p);
}
}
function Mathf_Min_Int32_Int32(J, p) { { return ((J < p) ? J : p);
}
}
function Mathf_Pow(bC, bI) { { return $f(Math.pow(bC, bI));
}
}
function Mathf_Repeat(bH, bJ) { { return Mathf_Clamp_Single_Single_Single($f(bH - $f($f(Math.floor($f(bH / bJ))) * bJ)), 0, bJ);
}
}
function Mathf_Sin(bC) { { return $f(Math.sin(bC));
}
}
function Mathf_Sqrt(bC) { { return $f(Math.sqrt(bC));
}
}
let CaveWalls_drinks = [0.029999999329447746, 0.05000000074505806, 0.09000000357627869, 0.029999999329447746, 0.03999999910593033, 0.07000000029802322, 0.1599999964237213, 0.3400000035762787, 0.550000011920929, 0.00800000037997961, 0.012000000104308128, 0.019999999552965164, 1, 1, 1, 0.019999999552965164, 0.029999999329447746, 0.05000000074505806, 0.30000001192092896, 0.44999998807907104, 0.6000000238418579];
let CaveWalls_scatters = [0.44999998807907104, 0.30000001192092896, 0.699999988079071, 0.05000000074505806, 0, 0.11999999731779099, 0.800000011920929];
export const CaveEcho$ = { Bands: 3, Speed: 343, Bin: 0.009999999776482582, Luck: CaveEcho_Luck, Reach: CaveEcho_Reach, Sees: CaveEcho_Sees, Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single: CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single, Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32: CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32, Sings: CaveEcho_Sings };
export const CaveHeard$ = { make: (...a) => new CaveHeard().$new(...a), fresh: () => new CaveHeard() };
export const CaveAnswer$ = { Large: CaveAnswer_Large, Lift: CaveAnswer_Lift, Samples: CaveAnswer_Samples };
export const CaveWays$ = { make: (...a) => new CaveWays().$new(...a), fresh: () => new CaveWays() };
export const CaveCome$ = { fresh: () => new CaveCome() };
export const CaveAir$ = { Breath: CaveAir_Breath, Loud: CaveAir_Loud, Hz: CaveAir_Hz, Along: CaveAir_Along, ShowsAlong: CaveAir_ShowsAlong, Drips: CaveAir_Drips, Falls: CaveAir_Falls, HeardAfter: CaveAir_HeardAfter };
export const CaveDrop$ = { fresh: () => new CaveDrop() };
export const CaveDripped$ = { fresh: () => new CaveDripped() };
export const Muffle$ = { Cutoff: Muffle_Cutoff, fresh: () => new Muffle() };
