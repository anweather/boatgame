// The cave's hearing, made from the game's C# by tools/dark-by-ear/rules.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $l = (v) => BigInt.asIntN(64, v);
const $dl = (v) => (v >= -9223372036854775808 && v < 9223372036854775808 ? BigInt(Math.trunc(v)) : -9223372036854775808n);
const $lf = (v) => $f(Number(v > -9007199254740992n && v < 9007199254740992n ? v : ((v >> 11n) | (v & 2047n ? 1n : 0n)) << 11n));
class CaveAnswer_Split {
  constructor() { this.a = 0; this.b = 0; this.c = 0; }
  Step(a, b, c, d) { { if ((b === 0)) { (this.a = $f(this.a + $f($f(a - this.a) * c)));
(this.b = $f(this.b + $f($f(this.a - this.b) * c)));
return this.b;
}
if ((b === 1)) { (this.a = $f(this.a + $f($f(a - this.a) * c)));
(this.b = $f(this.b + $f($f(a - this.b) * d)));
(this.c = $f(this.c + $f($f($f(this.b - this.a) - this.c) * d)));
return this.c;
}
(this.a = $f(this.a + $f($f(a - this.a) * d)));
return $f(a - this.a);
}
}
}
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
class CaveEcho_Ray {
  constructor() { this.dx = 0; this.dy = 0; this.dz = 0; this.ear = null; this.far = 0; this.hollow = 0; this.left = $made(3, () => 0); this.lost = 0; this.made = null; this.mirrored = false; this.number = 0; this.nx = 0; this.ny = 0; this.nz = 0; this.open = 0; this.outside = 0; this.path = 0; this.rays = 0; this.rock = null; this.rx = 0; this.rz = 0; this.since = 0; this.wall = null; this.walls = 0; this.x = 0; this.y = 0; this.z = 0; }
  Begins(e, f) { let $1, $2; { (this.number = e);
let g = $f(1 - $f($f(2 * $f($f(e) + 0.5)) / $f(this.rays)));
let h = $f(Math.sqrt($f(1 - $f(g * g))));
let i = $f($f(e) * 2.399963140487671);
($1 = [$f(h * $f(Math.cos(i))), g, $f(h * $f(Math.sin(i)))], (this.dx = $1[0]), (this.dy = $1[1]), (this.dz = $1[2]));
($2 = [$at(f, 0), $at(f, 1), $at(f, 2)], (this.x = $2[0]), (this.y = $2[1]), (this.z = $2[2]));
(this.path = (this.since = 0));
(this.mirrored = false);
{ let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { $put(this.left, j, $f(1 / $f(this.rays)));
}}
}
}
  Faces() { { (this.nx = $f(this.rock($f(this.x + 0.019999999552965164), this.y, this.z) - this.rock($f(this.x - 0.019999999552965164), this.y, this.z)));
(this.ny = $f(this.rock(this.x, $f(this.y + 0.019999999552965164), this.z) - this.rock(this.x, $f(this.y - 0.019999999552965164), this.z)));
(this.nz = $f(this.rock(this.x, this.y, $f(this.z + 0.019999999552965164)) - this.rock(this.x, this.y, $f(this.z - 0.019999999552965164))));
let k = $f(Math.sqrt($f($f($f(this.nx * this.nx) + $f(this.ny * this.ny)) + $f(this.nz * this.nz))));
if ((k < 9.999999974752427E-07)) { return false;
}(this.nx = $f(this.nx / k));
(this.ny = $f(this.ny / k));
(this.nz = $f(this.nz / k));
return true;
}
}
  Goes(l) { { let m = CaveEcho_Reach(this.rock, this.x, this.y, this.z, this.dx, this.dy, this.dz, $f(this.far - this.path));
this.Passes(l, m);
(this.x = $f(this.x + $f(this.dx * m)));
(this.y = $f(this.y + $f(this.dy * m)));
(this.z = $f(this.z + $f(this.dz * m)));
(this.path = $f(this.path + m));
(this.since = $f(this.since + m));
if (((this.path >= this.far) || ((this.path > this.outside) && (l === 0)))) { return this.Lost(l);
}if (!this.Faces()) { return false;
}let n = this.wall(this.x, this.y, this.z, this.ny);
if ((l === 0)) { this.Measures(m);
}if ((n === 4)) { return this.Lost(l);
}{ let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { $put(this.left, j, $f($at(this.left, j) * $f($f(1 - $at(CaveWalls_drinks, (Math.imul(n, 3) + j | 0))) * $f(Math.exp($f((-((j === 0) ? 2.9999999242136255E-05 : ((j === 1) ? 0.00039999998989515007 : 0.004000000189989805))) * m))))));
}}
(this.x = $f(this.x + $f($f(this.nx * 0.019999999552965164) * 1.5)));
(this.y = $f(this.y + $f($f(this.ny * 0.019999999552965164) * 1.5)));
(this.z = $f(this.z + $f($f(this.nz * 0.019999999552965164) * 1.5)));
let o = $at(CaveWalls_scatters, n);
this.Scatters(o);
if (($at(this.left, 0) < 9.999999717180685E-10)) { return false;
}this.Turns(l, o);
return true;
}
}
  Lost(l) { { if ((l === 0)) { (this.lost = $f(this.lost + 1));
}return false;
}
}
  Measures(m) { let $1, $2, $3; { let p = ($1 = (-$f($f($f(this.dx * this.nx) + $f(this.dy * this.ny)) + $f(this.dz * this.nz))), ((0.05000000074505806 > $1) ? 0.05000000074505806 : $1));
let q = ($2 = this.outside, ((m < $2) ? m : $2));
if ((m > 30)) { (this.open = $f(this.open + 1));
}(this.hollow = $f(this.hollow + $f($f(q * q) * q)));
(this.walls = $f(this.walls + $f($f(q * q) / p)));
(this.made.nearest = ($3 = this.made.nearest, (($3 < m) ? $3 : m)));
}
}
  Passes(l, m) { { let r = $f($at(this.ear, 0) - this.x);
let s = $f($at(this.ear, 1) - this.y);
let t = $f($at(this.ear, 2) - this.z);
let u = Mathf_Clamp_Single_Single_Single($f($f($f(r * this.dx) + $f(s * this.dy)) + $f(t * this.dz)), 0, m);
let v = $f(r - $f(this.dx * u));
let w = $f(s - $f(this.dy * u));
let x = $f(t - $f(this.dz * u));
let y = $f($f($f(v * v) + $f(w * w)) + $f(x * x));
if ((this.mirrored && (u > 0))) { let z = $f(this.since + u);
let A = $f($f($f(z * z) * 4) / $f(this.rays));
if ((y < A)) { CaveEcho_Give(this.made, this.left, $f(this.path + u), $f(4 / ((A > 0.1224999949336052) ? A : 0.1224999949336052)), (-$f($f(this.dx * this.rx) + $f(this.dz * this.rz))));
}}
if (((l > 0) && (y < 0.10239999741315842))) { { let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { $put(this.left, j, $f($at(this.left, j) * 0.3500000238418579));
}}
}}
}
  $new(B, C, D, E, F, G, H) { let $1, $2; { ($1 = [B, C, D, F, G, H], (this.rock = $1[0]), (this.wall = $1[1]), (this.ear = $1[2]), (this.made = $1[3]), (this.outside = $1[4]), (this.rays = $1[5]));
(this.far = $f($f($f($at(F.left, 0).length) * 0.009999999776482582) * 343));
let I = ($2 = $f(Math.sqrt($f($f($at(E, 0) * $at(E, 0)) + $f($at(E, 2) * $at(E, 2))))), ((9.999999747378752E-05 > $2) ? 9.999999747378752E-05 : $2));
(this.rx = $f($at(E, 2) / I));
(this.rz = $f((-$at(E, 0)) / I));
}
return this; }
  Scatters(o) { let $1; { let r = $f($at(this.ear, 0) - this.x);
let s = $f($at(this.ear, 1) - this.y);
let t = $f($at(this.ear, 2) - this.z);
let J = $f(Math.sqrt($f($f($f(r * r) + $f(s * s)) + $f(t * t))));
let K = $f($f($f($f(r * this.nx) + $f(s * this.ny)) + $f(t * this.nz)) / ((J > 9.999999747378752E-05) ? J : 9.999999747378752E-05));
if (((((K > 0) && ($f(this.path + J) < this.far)) && ($at(this.left, 1) > 9.999999960041972E-13)) && CaveEcho_Sees(this.rock, this.x, this.y, this.z, $at(this.ear, 0), $at(this.ear, 1), $at(this.ear, 2)))) { CaveEcho_Give(this.made, this.left, $f(this.path + J), $f($f($f(4 * o) * K) / ($1 = $f(J * J), (($1 > 0.1224999949336052) ? $1 : 0.1224999949336052))), $f((-$f($f(r * this.rx) + $f(t * this.rz))) / ((J > 9.999999747378752E-05) ? J : 9.999999747378752E-05)));
}}
}
  Turns(l, o) { let $1; { (this.mirrored = (CaveEcho_Luck(this.number, l, 1) >= o));
if (this.mirrored) { let L = $f(2 * $f($f($f(this.dx * this.nx) + $f(this.dy * this.ny)) + $f(this.dz * this.nz)));
(this.dx = $f(this.dx - $f(L * this.nx)));
(this.dy = $f(this.dy - $f(L * this.ny)));
(this.dz = $f(this.dz - $f(L * this.nz)));
}
 else { let M = $f($f(2 * CaveEcho_Luck(this.number, l, 2)) - 1);
let N = $f(6.2831854820251465 * CaveEcho_Luck(this.number, l, 3));
let O = $f(Math.sqrt($f(1 - $f(M * M))));
(this.dx = $f(this.nx + $f(O * $f(Math.cos(N)))));
(this.dy = $f(this.ny + M));
(this.dz = $f(this.nz + $f(O * $f(Math.sin(N)))));
(this.since = 0);
}
let P = ($1 = $f(Math.sqrt($f($f($f(this.dx * this.dx) + $f(this.dy * this.dy)) + $f(this.dz * this.dz)))), ((9.999999747378752E-05 > $1) ? 9.999999747378752E-05 : $1));
(this.dx = $f(this.dx / P));
(this.dy = $f(this.dy / P));
(this.dz = $f(this.dz / P));
}
}
}
class CaveHeard {
  constructor() { this.hollow = 0; this.left = null; this.lost = 0; this.nearest = 0; this.open = 0; this.right = null; this.singsHz = 0; this.singsSeconds = 0; this.wall = 0; }
  Answer(Q) { let $1, $2, $3, $4; { let R = 0;
let S = 0;
{ let l = ($1 = $i($f(Q / 0.009999999776482582)), ((25 > $1) ? 25 : $1));
for (; (((l + 4 | 0) + 25 | 0) < $at(this.left, 0).length); (l = (l + 1 | 0))) { let T = 0;
let U = 0;
{ let e = 0;
for (; (e < 4); (e = (e + 1 | 0))) { (T = $f(T + ($2 = (l + e | 0), $f($at($at(this.left, 1), $2) + $at($at(this.right, 1), $2)))));
}}
{ let e = 1;
for (; (e <= 25); (e = (e + 1 | 0))) { (U = $f(U + ($3 = (l - e | 0), $f($at($at(this.left, 1), $3) + $at($at(this.right, 1), $3)))));
}}
let V = $f($f(T / 4) / $f($f(U / 25) + 9.999999717180685E-10));
if (((T < 1.999999987845058E-08) || (V <= R))) { continue;
}(R = V);
let W = l;
{ let e = 1;
for (; (e < 4); (e = (e + 1 | 0))) { if ((($4 = (l + e | 0), $f($at($at(this.left, 1), $4) + $at($at(this.right, 1), $4))) > $f($at($at(this.left, 1), W) + $at($at(this.right, 1), W)))) { (W = (l + e | 0));
}}}
(S = $f($f($f(W) + 0.5) * 0.009999999776482582));
}
}
return [S, R];
}
}
  At(b, X) { { return $f($at($at(this.left, b), X) + $at($at(this.right, b), X));
}
}
  Between(b, f, J) { let $1, $2, $3; { let Y = 0;
{ let l = ($1 = $i($f(f / 0.009999999776482582)), ((0 > $1) ? 0 : $1));
for (; (l < ($2 = $at(this.left, 0).length, $3 = $i($f(J / 0.009999999776482582)), (($2 < $3) ? $2 : $3))); (l = (l + 1 | 0))) { (Y = $f(Y + $f($at($at(this.left, b), l) + $at($at(this.right, b), l))));
}}
return Y;
}
}
  get Bins() { { return $at(this.left, 0).length;
}
}
  $new(Z) { { (this.left = $made(3, () => null));
(this.right = $made(3, () => null));
{ let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { $put(this.left, j, $made(Z, () => 0));
$put(this.right, j, $made(Z, () => 0));
}
}
}
return this; }
  get Close() { { return this.Between(1, 0, 0.019999999552965164);
}
}
  Dies(b) { let $1; { let aa = this.Between(b, 0, $f($f($at(this.left, 0).length) * 0.009999999776482582));
if ((aa <= 0)) { return 0;
}let ab = aa;
let f = (-1);
{ let l = 0;
for (; (l < $at(this.left, 0).length); (l = (l + 1 | 0))) { (ab = $f(ab - $f($at($at(this.left, b), l) + $at($at(this.right, b), l))));
let ac = $f(((ab > 0) ? ab : 0) / aa);
if (((f < 0) && (ac < 0.31619998812675476))) { (f = $f($f(l) * 0.009999999776482582));
}if ((ac < 0.003160000080242753)) { return $f(($1 = $f($f($f(l) * 0.009999999776482582) - f), ((0.009999999776482582 > $1) ? 0.009999999776482582 : $1)) * 3);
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
  $new(B, ad, ae) { { (this.rock = B);
(this.points = ad);
(this.metres = $made(ad.length, () => null));
{ let e = 0;
for (; (e < ad.length); (e = (e + 1 | 0))) { $put(this.metres, e, $made(ad.length, () => 0));
}}
{ let e = 0;
for (; (e < ad.length); (e = (e + 1 | 0))) { { let l = (e + 1 | 0);
for (; (l < ad.length); (l = (l + 1 | 0))) { let af = CaveWays_Far($at(ad, e), $at(ad, l));
let ag = ((af <= ae) && CaveEcho_Sees(B, $at($at(ad, e), 0), $at($at(ad, e), 1), $at($at(ad, e), 2), $at($at(ad, l), 0), $at($at(ad, l), 1), $at($at(ad, l), 2)));
$put($at(this.metres, e), l, $put($at(this.metres, l), e, (ag ? af : (-1))));
}
}
}}
}
return this; }
  Comes(f, D) { let $1, $2, $3, $4; { if (this.Open(f, D)) { return this.Told(($1 = [], $1.push(f), $1.push(D), $1));
}let k = this.points.length;
let ah = $made(k, () => 0);
let ai = $made(k, () => 0);
let aj = $made(k, () => false);
{ let e = 0;
for (; (e < k); (e = (e + 1 | 0))) { $put(ai, e, (-1));
$put(ah, e, (((CaveWays_Far(f, $at(this.points, e)) < 200) && this.Open(f, $at(this.points, e))) ? CaveWays_Far(f, $at(this.points, e)) : 3.4028234663852886E+38));
}
}
let ak = (-1);
let al = 3.4028234663852886E+38;
{ let N = 0;
for (; (N < k); (N = (N + 1 | 0))) { let S = (-1);
{ let e = 0;
for (; (e < k); (e = (e + 1 | 0))) { if (((!$at(aj, e) && ($at(ah, e) < 3.4028234663852886E+38)) && ((S < 0) || ($at(ah, e) < $at(ah, S))))) { (S = e);
}}}
if (((S < 0) || ($at(ah, S) >= al))) { break;
}$put(aj, S, true);
let U = (($at(ai, S) < 0) ? f : $at(this.points, $at(ai, S)));
if (((CaveWays_Far($at(this.points, S), D) < 200) && this.Open($at(this.points, S), D))) { let z = $f($f($at(ah, S) + CaveWays_Far($at(this.points, S), D)) + $f(5 * CaveWays_Turn(U, $at(this.points, S), D)));
if ((z < al)) { ($2 = [z, S], (al = $2[0]), (ak = $2[1]));
}}
{ let e = 0;
for (; (e < k); (e = (e + 1 | 0))) { if (($at(aj, e) || ($at($at(this.metres, S), e) < 0))) { continue;
}let am = $f($f($at(ah, S) + $at($at(this.metres, S), e)) + $f(5 * CaveWays_Turn(U, $at(this.points, S), $at(this.points, e))));
if ((am >= $at(ah, e))) { continue;
}$put(ah, e, am);
$put(ai, e, S);
}
}
}
}
if ((ak < 0)) { return ($3 = new CaveCome(), ($3.comes = false), $3);
}let E = ($4 = [], $4.push(D), $4);
{ let S = ak;
for (; (S >= 0); (S = $at(ai, S))) { E.splice(0, 0, $at(this.points, S));
}}
E.splice(0, 0, f);
return this.Told(E);
}
}
  Open(an, j) { { return CaveEcho_Sees(this.rock, $at(an, 0), $at(an, 1), $at(an, 2), $at(j, 0), $at(j, 1), $at(j, 2));
}
}
  Told(E) { let $1, $2, $3; { let ao = ($1 = new CaveCome(), ($1.comes = true), ($1.loud = 1), $1);
let ap = 0;
{ let e = 1;
for (; (e < E.length); (e = (e + 1 | 0))) { let aq = CaveWays_Far($at(E, (e - 1 | 0)), $at(E, e));
(ao.metres = $f(ao.metres + aq));
if ((this.rock($f($f($at($at(E, (e - 1 | 0)), 0) + $at($at(E, e), 0)) * 0.5), $f($f($at($at(E, (e - 1 | 0)), 1) + $at($at(E, e), 1)) * 0.5), $f($f($at($at(E, (e - 1 | 0)), 2) + $at($at(E, e), 2)) * 0.5)) < 5)) { (ap = $f(ap + aq));
}if (((e + 1 | 0) >= E.length)) { continue;
}let i = CaveWays_Turn($at(E, (e - 1 | 0)), $at(E, e), $at(E, (e + 1 | 0)));
(ao.turned = $f(ao.turned + i));
if ((i > 0.11999999731779099)) { (ao.corners = (ao.corners + 1 | 0));
}let ar = $f(2 * this.rock($at($at(E, e), 0), $at($at(E, e), 1), $at($at(E, e), 2)));
let as_ = Mathf_Clamp01($f(1 - $f(ar / 1.2000000476837158)));
(ao.loud = $f(ao.loud * $f(1 - $f(0.5 * as_))));
}
}
(ao.loud = $f(ao.loud * $f($f($f(Math.exp($f((-1.6799999475479126) * ao.turned))) * $f(Math.pow($f(1 / ($2 = ao.metres, ((1 > $2) ? 1 : $2))), 0.75))) * $f(Math.pow(10, $f($f((-0.15000000596046448) * ap) / 20))))));
(ao.dull = Mathf_Clamp01($f($f(0.800000011920929 * ao.turned) + $f(0.0010999999940395355 * ao.metres))));
let at = $at(E, (E.length - 2 | 0));
let D = $at(E, (E.length - 1 | 0));
let au = ($3 = CaveWays_Far(at, D), ((9.999999747378752E-05 > $3) ? 9.999999747378752E-05 : $3));
(ao.x = $f($at(D, 0) + $f($f($f($at(at, 0) - $at(D, 0)) / au) * ao.metres)));
(ao.y = $f($at(D, 1) + $f($f($f($at(at, 1) - $at(D, 1)) / au) * ao.metres)));
(ao.z = $f($at(D, 2) + $f($f($f($at(at, 2) - $at(D, 2)) / au) * ao.metres)));
return ao;
}
}
}
class Muffle {
  constructor() { }
}
function CaveAir_Along(av) { let $1; { return $f($f($f(($1 = $f(av / 11), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1)) * 2) - 1) * 7);
}
}
function CaveAir_Breath(av) { { let i = $f(av / 11);
let aw = $f(0.5 - $f(0.5 * $f(Math.cos($f(6.2831854820251465 * $f(i + $f(0.11999999731779099 * $f(Math.sin($f(i * 1.7000000476837158))))))))));
return $f($f(0.35749998688697815 + $f(0.44999998807907104 * aw)) + $f(0.19249999523162842 * $f(0.5 + $f(0.5 * $f(Math.sin($f($f(i * 2.309999942779541) + 1)))))));
}
}
function CaveAir_Drips(ax, f, J) { let $1, $2, $3; { let aa = [];
{ let e = 0;
for (; (e < ax.length); (e = (e + 1 | 0))) { let ay = $at(ax, e);
{ let l = $dl(($1 = $f(Math.floor($f($f(f - ay.first) / ay.every))), ((0 > $1) ? 0 : $1)));
for (; ($f(ay.first + $f($lf(l) * ay.every)) < J); (l = $l(l + 1n))) { let S = $f(ay.first + $f($lf(l) * ay.every));
if ((S < f)) { continue;
}aa.push(($2 = new CaveDripped(), ($2.drop = e), ($2.k = l), ($2.at = S), ($2.loud = $f(Mathf_Clamp_Single_Single_Single($f(0.3499999940395355 + $f(0.10000000149011612 * $f(Math.sqrt(($3 = ay.falls, ((0 > $3) ? 0 : $3)))))), 0.3499999940395355, 1) * $f(0.8500000238418579 + $f(0.15000000596046448 * CaveEcho_Luck(e, Number(BigInt.asIntN(32, l)), 21))))), $2));
}
}
}
}
return aa;
}
}
function CaveAir_Falls(az) { { return $f(Math.sqrt($f($f(2 * az) / 9.8100004196167)));
}
}
function CaveAir_HeardAfter(az) { { return $f($f(Math.sqrt($f($f(2 * az) / 9.8100004196167))) + $f(az / 343));
}
}
function CaveAir_Hz(aA, ar) { { return Mathf_Clamp_Single_Single_Single($f(260 + $f($f($f(0.20000000298023224 * Math.abs(aA)) * 70) / ((0.10000000149011612 > ar) ? 0.10000000149011612 : ar))), 260, 1100);
}
}
function CaveAir_Loud(aA) { { let aB = Mathf_Clamp01($f($f(Math.abs(aA) - 0.6000000238418579) / 5.400000095367432));
return $f(aB * aB);
}
}
function CaveAir_ShowsAlong(av) { let $1; { let S = ($1 = $f(av / 11), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 1))) * 1)), 0, 1));
return $f(Math.pow($f(Math.sin($f(3.1415927410125732 * S))), 1.5));
}
}
function CaveAir_Struck(aC) { { return Mathf_Clamp_Single_Single_Single($f(0.3499999940395355 + $f(0.10000000149011612 * $f(Math.sqrt(((0 > aC) ? 0 : aC))))), 0.3499999940395355, 1);
}
}
function CaveAnswer_Large(aD) { { return Mathf_Clamp01($f($f($f(aD.open - aD.lost) - 0.03999999910593033) / 0.11999999731779099));
}
}
function CaveAnswer_Lift(az, aE) { let $1; { return $f(Math.pow(($1 = $f(az / 12), ((1 > $1) ? 1 : $1)), $f(1.2999999523162842 * aE)));
}
}
function CaveAnswer_Raw(S, e, aF, b, aG, aH, aI, f, J) { { let aJ = CaveEcho_Luck(S, b, (aG ? 12 : 11));
if (!aH) { return $f($f($f($f(aJ * 2) - 1) * 1.7319999933242798) * $f(f + $f($f(J - f) * Mathf_Clamp01($f($f(e) / $f(aF))))));
}return (((e % 11 | 0) === $i($f(CaveEcho_Luck((S / 11 | 0), 7, 13) * 11))) ? $f(((aJ < 0.5) ? (-1) : 1) * $f(Math.sqrt($f($f(22 * aI) / $f(aF))))) : 0);
}
}
function CaveAnswer_Samples(aD, aG, aK) { let $1, $2, $3; { let Z = $at(aD.left, 0).length;
let aF = $i($f(0.009999999776482582 * $f(aK)));
let k = Math.imul(Z, aF);
let F = $made(k, () => 0);
let c = $f(1 - $f(Math.exp($f((-2638.93798828125) / $f(aK)))));
let d = $f(1 - $f(Math.exp($f((-16336.2822265625) / $f(aK)))));
let aE = CaveAnswer_Large(aD);
let az = 3.429999828338623;
{ let b = 0;
for (; (b < 3); (b = (b + 1 | 0))) { let aL = (aG ? $at(aD.right, b) : $at(aD.left, b));
let aM = new CaveAnswer_Split();
{ let l = 0;
for (; (l < Z); (l = (l + 1 | 0))) { let aI = $f($at(aL, l) * $f(Math.pow(($1 = $f($f($f($f(l) + 0.5) * az) / 12), ((1 > $1) ? 1 : $1)), $f(1.2999999523162842 * aE))));
let am = (((l + 1 | 0) < Z) ? $f($at(aL, (l + 1 | 0)) * $f(Math.pow(($2 = $f($f($f($f(l) + 1.5) * az) / 12), ((1 > $2) ? 1 : $2)), $f(1.2999999523162842 * aE)))) : 0);
let aH = ($f($f(l) * 0.009999999776482582) < 0.09000000357627869);
let f = $f(Math.sqrt($f($f(2 * aI) / $f(aF))));
let J = $f(Math.sqrt($f($f(2 * am) / $f(aF))));
{ let e = 0;
for (; (e < aF); (e = (e + 1 | 0))) { $put(F, (Math.imul(l, aF) + e | 0), $f($at(F, (Math.imul(l, aF) + e | 0)) + aM.Step(CaveAnswer_Raw((Math.imul(l, aF) + e | 0), e, aF, b, aG, aH, aI, f, J), b, c, d)));
}}
}
}
}
}
CaveAnswer_Sing(aD, F, aK);
let aN = ($3 = $i($f(0.11999999731779099 * $f(aK))), ((k < $3) ? k : $3));
{ let e = 0;
for (; (e < aN); (e = (e + 1 | 0))) { $put(F, ((k - 1 | 0) - e | 0), $f($at(F, ((k - 1 | 0) - e | 0)) * $f($f(e) / $f(aN))));
}}
return F;
}
}
function CaveAnswer_Sing(aD, F, aK) { let $1; { if ((aD.singsHz <= 0)) { return;
}{ let aO = 1;
for (; (aO <= 3); (aO = (aO + 1 | 0))) { let aP = $f(aD.singsHz * $f(aO));
let aQ = $f(6.900000095367432 / $f($f(aD.singsSeconds / $f(aO)) * $f(aK)));
let aR = $f($f(6.2831854820251465 * aP) / $f(aK));
let aS = $f($f(0.05000000074505806 * $f(Math.sqrt($f($f(aD.Between(1, 0, 0.019999999552965164) * aP) / $f(aK))))) / $f(aO));
{ let e = 0;
for (; (e < F.length); (e = (e + 1 | 0))) { let aT = $f(Math.exp($f((-aQ) * $f(e))));
if ((aT < 9.999999747378752E-05)) { break;
}$put(F, e, $f($at(F, e) + $f($f($f(aS * aT) * $f(Math.sin($f(aR * $f(e))))) * ($1 = $f($f(e) / $f(0.004000000189989805 * $f(aK))), ((1 < $1) ? 1 : $1)))));
}
}
}
}
}
}
function CaveEcho_AirDrinks(b) { { return ((b === 0) ? 2.9999999242136255E-05 : ((b === 1) ? 0.00039999998989515007 : 0.004000000189989805));
}
}
function CaveEcho_Give(F, ab, aU, ac, aL) { { let X = $i($f($f(aU / 343) / 0.009999999776482582));
if ((X >= $at(F.left, 0).length)) { return;
}let aV = $f(0.5 + $f(0.41999998688697815 * Mathf_Clamp_Single_Single_Single(aL, (-1), 1)));
{ let j = 0;
for (; (j < 3); (j = (j + 1 | 0))) { let aW = $at(F.right, j);
let aX = $at(F.left, j);
$put(aW, X, $f($at(aW, X) + $f($f($at(ab, j) * ac) * aV)));
$put(aX, X, $f($at(aX, X) + $f($f($at(ab, j) * ac) * $f(1 - aV))));
}
}
}
}
function CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single(B, C, f, D, E, aY, G) { { return CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32(B, C, f, D, E, aY, G, 384);
}
}
function CaveEcho_Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32(B, C, f, D, E, aY, G, H) { let $1; { let F = new CaveHeard().$new($i($f(((aY < 6) ? aY : 6) / 0.009999999776482582)));
(F.nearest = 3.4028234663852886E+38);
let aZ = new CaveEcho_Ray().$new(B, C, D, E, F, G, H);
{ let e = 0;
for (; (e < H); (e = (e + 1 | 0))) { aZ.Begins(e, f);
{ let l = 0;
for (; (l < 160); (l = (l + 1 | 0))) { if (!aZ.Goes(l)) { break;
}}}
}
}
(F.hollow = $f($f($f($f(aZ.hollow / $f(H)) * 4) / 3) * 3.1415927410125732));
(F.wall = $f($f($f(aZ.walls / $f(H)) * 4) * 3.1415927410125732));
(F.lost = $f(aZ.lost / $f(H)));
(F.open = $f(aZ.open / $f(H)));
($1 = CaveEcho_Sings(B, D), (F.singsHz = $1[0]), (F.singsSeconds = $1[1]));
return F;
}
}
function CaveEcho_Luck(aZ, ba, bb) { { { let bc = (((((Math.imul((aZ >>> 0), 374761393) >>> 0) ^ (Math.imul((ba >>> 0), 668265263) >>> 0)) >>> 0) ^ (Math.imul((bb >>> 0), 1274126177) >>> 0)) >>> 0);
(bc = (Math.imul(((bc ^ (bc >>> 15)) >>> 0), 2246822519) >>> 0));
(bc = (Math.imul(((bc ^ (bc >>> 13)) >>> 0), 3266489917) >>> 0));
return $f($f((((bc ^ (bc >>> 16)) >>> 0) >>> 8)) / 16777216);
}
}
}
function CaveEcho_Reach(B, a, bd, be, bf, bg, bh, af) { { let m = 0;
{ let l = 0;
for (; (l < 400); (l = (l + 1 | 0))) { let ay = B($f(a + $f(bf * m)), $f(bd + $f(bg * m)), $f(be + $f(bh * m)));
if ((ay < 0.019999999552965164)) { return m;
}(m = $f(m + ay));
if ((m >= af)) { return af;
}}
}
return m;
}
}
function CaveEcho_Sees(B, a, bd, be, bi, bj, bk) { { let bf = $f(bi - a);
let bg = $f(bj - bd);
let bh = $f(bk - be);
let af = $f(Math.sqrt($f($f($f(bf * bf) + $f(bg * bg)) + $f(bh * bh))));
if ((af < 0.05000000074505806)) { return true;
}return (CaveEcho_Reach(B, a, bd, be, $f(bf / af), $f(bg / af), $f(bh / af), af) >= af);
}
}
function CaveEcho_Sings(B, S) { { let R = 0;
let aP = 0;
let aY = 0;
let bl = CaveEcho_Reach(B, $at(S, 0), $at(S, 1), $at(S, 2), 0, 1, 0, 60);
{ let l = 0;
for (; (l < 24); (l = (l + 1 | 0))) { let an = $f($f($f(l) * 3.1415927410125732) / 24);
let bf = $f(Math.cos(an));
let bh = $f(Math.sin(an));
let bm = CaveEcho_Reach(B, $at(S, 0), $at(S, 1), $at(S, 2), bf, 0, bh, 2.5999999046325684);
let bn = CaveEcho_Reach(B, $at(S, 0), $at(S, 1), $at(S, 2), (-bf), 0, (-bh), 2.5999999046325684);
let ar = $f(bm + bn);
if (((ar > 1.600000023841858) || (bl < $f(ar * 3)))) { continue;
}let bo = 0;
{ let g = 0;
for (; (g < 4); (g = (g + 1 | 0))) { let bd = $f($at(S, 1) + $f($f($f(g) * ar) * 0.699999988079071));
let aR = $f(CaveEcho_Reach(B, $at(S, 0), bd, $at(S, 2), bf, 0, bh, 4) + CaveEcho_Reach(B, $at(S, 0), bd, $at(S, 2), (-bf), 0, (-bh), 4));
(bo = $f(bo + $f(0.25 * Mathf_Clamp01($f(1 - $f($f(2 * Math.abs($f(aR - ar))) / ar))))));
}
}
if (((bo < 0.800000011920929) || ($f(bo / ar) <= R))) { continue;
}(R = $f(bo / ar));
(aP = $f(343 / $f(2 * ar)));
(aY = $f($f($f(6.900000095367432 * ar) / 343) / $f(0.07000000029802322 + $f(0.5 * $f(1 - bo)))));
}
}
return [aP, aY];
}
}
function CaveWalls_Drinks(C, b) { { return $at(CaveWalls_drinks, (Math.imul(C, 3) + b | 0));
}
}
function CaveWalls_Scatters(C) { { return $at(CaveWalls_scatters, C);
}
}
function CaveWays_Far(an, j) { { return $f(Math.sqrt($f($f($f($f($at(an, 0) - $at(j, 0)) * $f($at(an, 0) - $at(j, 0))) + $f($f($at(an, 1) - $at(j, 1)) * $f($at(an, 1) - $at(j, 1)))) + $f($f($at(an, 2) - $at(j, 2)) * $f($at(an, 2) - $at(j, 2))))));
}
}
function CaveWays_Turn(an, j, bp) { let $1, $2; { let bq = ($1 = CaveWays_Far(an, j), ((9.999999747378752E-05 > $1) ? 9.999999747378752E-05 : $1));
let br = ($2 = CaveWays_Far(j, bp), ((9.999999747378752E-05 > $2) ? 9.999999747378752E-05 : $2));
let u = $f($f($f($f($f($at(j, 0) - $at(an, 0)) * $f($at(bp, 0) - $at(j, 0))) + $f($f($at(j, 1) - $at(an, 1)) * $f($at(bp, 1) - $at(j, 1)))) + $f($f($at(j, 2) - $at(an, 2)) * $f($at(bp, 2) - $at(j, 2)))) / $f(bq * br));
return Mathf_Clamp01($f($f(1 - u) * 0.5));
}
}
function Muffle_Cutoff(bs) { let $1; { return $f(16000 * ($1 = Mathf_Clamp01(bs), $f(Math.pow(0.02812499925494194, $1))));
}
}
function Mathf_Abs_Single(bt) { { return Math.abs(bt);
}
}
function Mathf_Clamp_Single_Single_Single(bu, bv, bw) { { if ((bu < bv)) { (bu = bv);
} else { if ((bu > bw)) { (bu = bw);
}}return bu;
}
}
function Mathf_Clamp01(bu) { { if ((bu < 0)) { return 0;
}if ((bu > 1)) { return 1;
}return bu;
}
}
function Mathf_Cos(bt) { { return $f(Math.cos(bt));
}
}
function Mathf_Exp(bx) { { return $f(Math.exp(bx));
}
}
function Mathf_Floor(bt) { { return $f(Math.floor(bt));
}
}
function Mathf_Lerp(an, j, by) { { return $f(an + $f($f(j - an) * Mathf_Clamp01(by)));
}
}
function Mathf_Max_Single_Single(an, j) { { return ((an > j) ? an : j);
}
}
function Mathf_Max_Int32_Int32(an, j) { { return ((an > j) ? an : j);
}
}
function Mathf_Min_Single_Single(an, j) { { return ((an < j) ? an : j);
}
}
function Mathf_Min_Int32_Int32(an, j) { { return ((an < j) ? an : j);
}
}
function Mathf_Pow(bt, bz) { { return $f(Math.pow(bt, bz));
}
}
function Mathf_Repeat(by, bA) { { return Mathf_Clamp_Single_Single_Single($f(by - $f($f(Math.floor($f(by / bA))) * bA)), 0, bA);
}
}
function Mathf_Sin(bt) { { return $f(Math.sin(bt));
}
}
function Mathf_Sqrt(bt) { { return $f(Math.sqrt(bt));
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
export const CaveAnswer_Split$ = { fresh: () => new CaveAnswer_Split() };
export const CaveEcho_Ray$ = { make: (...a) => new CaveEcho_Ray().$new(...a), fresh: () => new CaveEcho_Ray() };
