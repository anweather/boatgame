// The rules of the game for whoever is under the water, made from the game's C# by tools/walk-page/under.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $l = (v) => BigInt.asIntN(64, v);
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $lay = (a, i, v) => (a[i] !== null && a[i]?.$set ? a[i].$set(v) : (a[i] = v));
const $clear = (a, none, from = 0, n = a.length) => { $within(a, from, n); for (let i = from; i < from + n; i++) $lay(a, i, none()); };
class FishKind {
constructor() { this.align = 0; this.apart = 0; this.back = new Color(); this.belly = new Color(); this.burst = 0; this.count = 0; this.cruise = 0; this.hunter = false; this.length = 0; this.name = null; this.streams = false; }
}
class ReefShape {
constructor() { this.colors = []; this.scatter = 0; this.sway = []; this.tris = []; this.verts = []; }
Again(a) { { (this.verts.length = 0);
(this.colors.length = 0);
(this.sway.length = 0);
(this.tris.length = 0);
(this.scatter = ((Math.imul((a >>> 0), 2654435761) >>> 0) + 1 >>> 0));
}
}
Boulder(b, c, d, e) { { let f = this.verts.length;
let g = $f(this.Next() * 6.28000020980835);
{ let h = 0;
for (; (h <= 3); (h = (h + 1 | 0))) { let i = $f($f($f($f(h) / 3) * 3.1415927410125732) * 0.5);
{ let j = 0;
for (; (j < 7); (j = (j + 1 | 0))) { let k = $f($f($f($f($f(j) * 3.1415927410125732) * 2) / 7) + g);
let l = $f($f(c * $f(1 + $f(e * $f(this.Next() - 0.5)))) * $f(Math.cos(i)));
this.Point(Vector3_op_Addition(b, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * l), $f($f($f($f(c * 0.75) * $f(Math.sin(i))) * $f(1 + $f($f(e * 0.5) * $f(this.Next() - 0.5)))) - 0.05000000074505806), $f($f(Math.sin(k)) * l))), Color_op_Multiply_Color_Single(d, $f($f(0.6499999761581421 + $f($f(0.44999998807907104 * $f(h)) / 3)) + $f(0.15000000596046448 * this.Next()))), 0, 0);
}
}
}
}
{ let h = 0;
for (; (h < 3); (h = (h + 1 | 0))) { { let j = 0;
for (; (j < 7); (j = (j + 1 | 0))) { let k = ((f + Math.imul(h, 7) | 0) + j | 0);
let m = ((f + Math.imul(h, 7) | 0) + ((j + 1 | 0) % 7 | 0) | 0);
let n = (k + 7 | 0);
let o = (m + 7 | 0);
this.Face(k, n, m);
this.Face(m, n, o);
}
}
}}
}
}
Branching(b, c, d) { { const p = (r, s, t, u, w) => { { let q = Vector3_op_Addition(r, Vector3_op_Multiply_Vector3_Single(s, t));
this.Limb(r, q, u, $f(u * 0.699999988079071), d, 0, 0.029999999329447746, v);
if ((w === 0)) { return;
}let x = (2 + ((this.Next() < 0.4000000059604645) ? 1 : 0) | 0);
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { let k = $f($f($f($f($f(j) + $f(this.Next() * 0.6000000238418579)) / $f(x)) * 3.1415927410125732) * 2);
let y = $f(0.5 + $f(0.5 * this.Next()));
let z = Vector3_op_Addition(s, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos(k)), 0, $f(Math.sin(k))), y)).normalized;
p(q, z, $f(t * $f(0.6200000047683716 + $f(0.20000000298023224 * this.Next()))), $f(u * 0.6800000071525574), (w - 1 | 0));
}
}
return;
}
};
let v = $f(this.Next() * 6.28000020980835);
p(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), Vector3_op_Addition(Vector3_get_up(), Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(this.Next() - 0.5), 0, $f(this.Next() - 0.5)), 0.30000001192092896)).normalized, $f(c * 0.30000001192092896), $f(c * 0.07000000029802322), 2);
}
}
Face(k, m, d) { { this.tris.push(k);
this.tris.push(m);
this.tris.push(d);
}
}
Fan(b, c, d) { { let g = $f(this.Next() * 3.1415927410125732);
let v = $f(this.Next() * 6.28000020980835);
let A = new Vector3().$new_Single_Single_Single($f(Math.cos(g)), 0, $f(Math.sin(g)));
let B = this.Point(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), Color_op_Multiply_Color_Single(d, 0.6000000238418579), 0, v);
let f = this.verts.length;
{ let j = 0;
for (; (j <= 6); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) / 6) - 0.5) * 2.200000047683716);
let l = $f(c * $f(0.75 + $f(0.25 * this.Next())));
this.Point(Vector3_op_Addition(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(A, $f($f(Math.sin(k)) * l))), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), $f($f(Math.cos(k)) * l))), Color_op_Multiply_Color_Single(d, $f(0.8999999761581421 + $f(0.25 * this.Next()))), 0.3499999940395355, v);
}
}
{ let j = 0;
for (; (j < 6); (j = (j + 1 | 0))) { this.Face(B, (f + j | 0), ((f + j | 0) + 1 | 0));
}
}
}
}
Grass(b, c, d) { { let C = (4 + $i($f(this.Next() * 4)) | 0);
{ let m = 0;
for (; (m < C); (m = (m + 1 | 0))) { let k = $f(this.Next() * 6.28000020980835);
let D = $f(c * $f(0.6000000238418579 + $f(0.6000000238418579 * this.Next())));
let E = $f(0.02500000037252903 + $f(0.019999999552965164 * this.Next()));
let v = $f(this.Next() * 6.28000020980835);
let B = Vector3_op_Subtraction(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos(k)), 0, $f(Math.sin(k))), $f(0.11999999731779099 * this.Next()))), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.03999999910593033));
let A = Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos($f(k + 1.2999999523162842))), 0, $f(Math.sin($f(k + 1.2999999523162842)))), E);
let y = Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos(k)), 0, $f(Math.sin(k))), D), 0.25);
let f = this.verts.length;
{ let F = 0;
for (; (F <= 3); (F = (F + 1 | 0))) { let G = $f($f(F) / 3);
let H = Vector3_op_Addition(Vector3_op_Addition(B, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), $f(D * G))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(y, G), G));
let I = Color_op_Multiply_Color_Single(d, $f(0.6000000238418579 + $f(0.6000000238418579 * G)));
this.Point(Vector3_op_Subtraction(H, Vector3_op_Multiply_Vector3_Single(A, $f(1 - $f(0.699999988079071 * G)))), I, $f(G * G), v);
this.Point(Vector3_op_Addition(H, Vector3_op_Multiply_Vector3_Single(A, $f(1 - $f(0.699999988079071 * G)))), I, $f(G * G), v);
}
}
{ let F = 0;
for (; (F < 3); (F = (F + 1 | 0))) { let J = (f + Math.imul(F, 2) | 0);
this.Face(J, (J + 2 | 0), (J + 1 | 0));
this.Face((J + 1 | 0), (J + 2 | 0), (J + 3 | 0));
}
}
}
}
}
}
Limb(r, q, u, K, d, L, M, v) { { let N = Vector3_op_Subtraction(q, r).normalized;
let O = Vector3_Cross(N, ((Math.abs(N.y) < 0.8999999761581421) ? Vector3_get_up() : Vector3_get_right())).normalized;
let P = Vector3_Cross(N, O);
let f = this.verts.length;
{ let j = 0;
for (; (j < 5); (j = (j + 1 | 0))) { let k = $f($f($f(j) * 3.1415927410125732) * 0.4000000059604645);
let Q = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(O, $f(Math.cos(k))), Vector3_op_Multiply_Vector3_Single(P, $f(Math.sin(k))));
this.Point(Vector3_op_Addition(r, Vector3_op_Multiply_Vector3_Single(Q, u)), Color_op_Multiply_Color_Single(d, 0.75), L, v);
this.Point(Vector3_op_Addition(q, Vector3_op_Multiply_Vector3_Single(Q, K)), d, M, v);
}
}
let R = this.Point(Vector3_op_Addition(q, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(N, K), 0.6000000238418579)), Color_op_Multiply_Color_Single(d, 1.100000023841858), M, v);
{ let j = 0;
for (; (j < 5); (j = (j + 1 | 0))) { let k = (f + Math.imul(j, 2) | 0);
let m = (f + Math.imul(((j + 1 | 0) % 5 | 0), 2) | 0);
this.Face(k, (k + 1 | 0), m);
this.Face(m, (k + 1 | 0), (m + 1 | 0));
this.Face((k + 1 | 0), R, (m + 1 | 0));
}
}
}
}
Next() { { (this.scatter = ((this.scatter ^ ((this.scatter << 13) >>> 0)) >>> 0));
(this.scatter = ((this.scatter ^ (this.scatter >>> 17)) >>> 0));
(this.scatter = ((this.scatter ^ ((this.scatter << 5) >>> 0)) >>> 0));
return $f($f((this.scatter >>> 8)) / 16777216);
}
}
Plate(b, c, d) { let $1; { const S = (k, l, i) => { { return Vector3_op_Addition(T, new Vector3().$new_Single_Single_Single($f($f(Math.cos($f(k + g))) * l), $f(i + $f($f(U * l) * $f(Math.cos(k)))), $f($f(Math.sin($f(k + g))) * l)));
}
};
let T = Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.20000000298023224));
this.Limb(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.029999999329447746)), $f(c * 0.1599999964237213), $f(c * 0.20000000298023224), Color_op_Multiply_Color_Single(d, 0.3499999940395355), 0, 0, 0);
let V = $made(9, () => 0);
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { $put(V, j, this.Next());
}}
let g = $f($at(V, 0) * 6.28000020980835);
let U = $f(0.07999999821186066 * $f($at(V, 1) - 0.5));
let W = this.Point(Vector3_op_Subtraction(T, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.019999999552965164)), Color_op_Multiply_Color_Single(d, 0.699999988079071), 0, 0);
let f = this.verts.length;
{ let j = 0;
for (; (j < 18); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) * 3.1415927410125732) * 2) / 18);
let A = $f($f(j) * 0.5);
let X = ($1 = $at(V, $i(A)), $f($1 + $f($f($at(V, (($i(A) + 1 | 0) % 9 | 0)) - $1) * Mathf_Clamp01($f(A - $f($i(A)))))));
let l = $f($f(c * $f(0.41999998688697815 + $f(0.20000000298023224 * X))) * (((j % 2 | 0) === 0) ? 1.0399999618530273 : 0.9700000286102295));
let i = $f(c * $f(0.029999999329447746 + $f(0.05000000074505806 * X)));
this.Point(S(k, $f(l * 0.6200000047683716), $f(i * 0.30000001192092896)), Color_op_Multiply_Color_Single(d, $f(0.7200000286102295 + $f(0.3499999940395355 * X))), 0, 0);
this.Point(S(k, $f(l * 0.9300000071525574), i), Color_op_Multiply_Color_Single(d, $f(0.949999988079071 + $f(0.20000000298023224 * X))), 0, 0);
this.Point(S(k, l, $f(i - $f(c * 0.014999999664723873))), Color_Lerp(Color_op_Multiply_Color_Single(d, 1.5), new Color().$new_Single_Single_Single(0.6200000047683716, 0.550000011920929, 0.41999998688697815), 0.3499999940395355), 0, 0);
this.Point(S(k, $f(l * 0.9399999976158142), $f(i - $f(c * 0.07500000298023224))), Color_op_Multiply_Color_Single(d, 0.30000001192092896), 0, 0);
}
}
let Y = this.Point(Vector3_op_Subtraction(T, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.09000000357627869)), Color_op_Multiply_Color_Single(d, 0.18000000715255737), 0, 0);
{ let j = 0;
for (; (j < 18); (j = (j + 1 | 0))) { let Z = (f + Math.imul(j, 4) | 0);
let z = (f + Math.imul(((j + 1 | 0) % 18 | 0), 4) | 0);
this.Face(W, z, Z);
{ let F = 0;
for (; (F < 3); (F = (F + 1 | 0))) { this.Face((Z + F | 0), (z + F | 0), ((Z + F | 0) + 1 | 0));
this.Face(((Z + F | 0) + 1 | 0), (z + F | 0), ((z + F | 0) + 1 | 0));
}
}
this.Face(Y, (Z + 3 | 0), (z + 3 | 0));
}
}
}
}
Point(aa, d, ab, v) { { this.verts.push(aa);
this.colors.push(d);
this.sway.push(new Vector2().$new(ab, v));
return (this.verts.length - 1 | 0);
}
}
$new(a) { { (this.scatter = ((Math.imul((a >>> 0), 2654435761) >>> 0) + 1 >>> 0));
}
return this; }
Table(b, c, d) { { let T = Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.44999998807907104));
this.Limb(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), T, $f(c * 0.09000000357627869), $f(c * 0.07000000029802322), Color_op_Multiply_Color_Single(d, 0.800000011920929), 0, 0, 0);
let W = this.Point(Vector3_op_Subtraction(T, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.03999999910593033)), Color_op_Multiply_Color_Single(d, 0.800000011920929), 0, 0);
let f = this.verts.length;
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) * 3.1415927410125732) * 2) / 9);
let l = $f(c * $f(0.5 + $f(0.11999999731779099 * this.Next())));
this.Point(Vector3_op_Addition(T, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * l), $f(c * 0.05000000074505806), $f($f(Math.sin(k)) * l))), Color_op_Multiply_Color_Single(d, $f(0.949999988079071 + $f(0.20000000298023224 * this.Next()))), 0.019999999552965164, k);
}
}
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { this.Face(W, (f + ((j + 1 | 0) % 9 | 0) | 0), (f + j | 0));
}
}
}
}
}
class SchoolGrid {
constructor() { this.Found = 0; this.best = null; this.bestD = null; this.cell = 0; this.cellOf = []; this.d = 0; this.h = 0; this.order = []; this.ox = 0; this.oy = 0; this.oz = 0; this.sorted = []; this.start = []; this.w = 0; }
Nearest(aa, ac, ad) { let $1, $2, $3; { let ae = this.best.length;
let af = 0;
let ag = aa.x;
let ah = aa.y;
let ai = aa.z;
let aj = ad;
let ak = ($1 = $f(Math.sqrt(ad)), $2 = $f(8192 * this.cell), (($1 < $2) ? $1 : $2));
let al = Math.max(($i(Math.floor($f($f(ag - ak) / this.cell))) - this.ox | 0), 0);
let am = Math.min(($i(Math.floor($f($f(ag + ak) / this.cell))) - this.ox | 0), (this.w - 1 | 0));
let an = Math.max(($i(Math.floor($f($f(ah - ak) / this.cell))) - this.oy | 0), 0);
let ao = Math.min(($i(Math.floor($f($f(ah + ak) / this.cell))) - this.oy | 0), (this.h - 1 | 0));
let ap = Math.max(($i(Math.floor($f($f(ai - ak) / this.cell))) - this.oz | 0), 0);
let aq = Math.min(($i(Math.floor($f($f(ai + ak) / this.cell))) - this.oz | 0), (this.d - 1 | 0));
{ let ar = ap;
for (; (ar <= aq); (ar = (ar + 1 | 0))) { { let as_ = an;
for (; (as_ <= ao); (as_ = (as_ + 1 | 0))) { let at = Math.imul((as_ + Math.imul(ar, this.h) | 0), this.w);
let q = $at(this.start, ((at + am | 0) + 1 | 0));
{ let h = $at(this.start, (at + al | 0));
for (; (h < q); (h = (h + 1 | 0))) { let J = $at(this.sorted, h);
let au = $f(J.x - ag);
let av = $f(J.y - ah);
let aw = $f(J.z - ai);
let ax = $f($f($f(au * au) + $f(av * av)) + $f(aw * aw));
if ((ax >= aj)) { continue;
}let ay = $at(this.order, h);
if ((ay === ac)) { continue;
}let az = ((af < ae) ? ($3 = af, (af = ($3 + 1 | 0)), $3) : (ae - 1 | 0));
{ for (; ((az > 0) && ($at(this.bestD, (az - 1 | 0)) > ax)); (az = (az - 1 | 0))) { $put(this.best, az, $at(this.best, (az - 1 | 0)));
$put(this.bestD, az, $at(this.bestD, (az - 1 | 0)));
}
}
$put(this.best, az, ay);
$put(this.bestD, az, ax);
if ((af === ae)) { (aj = $at(this.bestD, (ae - 1 | 0)));
}}
}
}
}
}}
(this.Found = af);
}
}
$new(ae) { { (this.best = $made(ae, () => 0));
(this.bestD = $made(ae, () => 0));
}
return this; }
Sort(b, aA, aB) { { if ((this.cellOf.length < aA)) { (this.cellOf = $made(aA, () => 0));
(this.order = $made(aA, () => 0));
(this.sorted = $made(aA, () => new Vector3()));
}
let aC = $at(b, 0).$copy();
let aD = $at(b, 0).$copy();
{ let j = 1;
for (; (j < aA); (j = (j + 1 | 0))) { (aC = Vector3_Min(aC, $at(b, j).$copy()));
(aD = Vector3_Max(aD, $at(b, j).$copy()));
}
}
(this.cell = aB);
{ while ((true)) { (this.ox = $i(Math.floor($f(aC.x / this.cell))));
(this.oy = $i(Math.floor($f(aC.y / this.cell))));
(this.oz = $i(Math.floor($f(aC.z / this.cell))));
(this.w = (($i(Math.floor($f(aD.x / this.cell))) - this.ox | 0) + 1 | 0));
(this.h = (($i(Math.floor($f(aD.y / this.cell))) - this.oy | 0) + 1 | 0));
(this.d = (($i(Math.floor($f(aD.z / this.cell))) - this.oz | 0) + 1 | 0));
if (($l($l(BigInt(this.w) * BigInt(this.h)) * BigInt(this.d)) <= 8192n)) { break;
}(this.cell = $f(this.cell * 2));
}
}
let aE = Math.imul(Math.imul(this.w, this.h), this.d);
if ((this.start.length < (aE + 1 | 0))) { (this.start = $made(Math.max((aE + 1 | 0), Math.imul(this.start.length, 2)), () => 0));
}$clear(this.start, () => 0, 0, (aE + 1 | 0));
{ let j = 0;
for (; (j < aA); (j = (j + 1 | 0))) { $put(this.cellOf, j, ((($i(Math.floor($f($at(b, j).x / this.cell))) - this.ox | 0) + Math.imul(($i(Math.floor($f($at(b, j).y / this.cell))) - this.oy | 0), this.w) | 0) + Math.imul(Math.imul(($i(Math.floor($f($at(b, j).z / this.cell))) - this.oz | 0), this.w), this.h) | 0));
let z = ($at(this.cellOf, j) + 1 | 0);
$put(this.start, z, ($at(this.start, z) + 1 | 0));
}
}
{ let d = 0;
for (; (d < aE); (d = (d + 1 | 0))) { $put(this.start, (d + 1 | 0), ($at(this.start, (d + 1 | 0)) + $at(this.start, d) | 0));
}}
{ let j = 0;
for (; (j < aA); (j = (j + 1 | 0))) { let d = $at(this.cellOf, j);
let aF = $at(this.start, d);
$put(this.start, d, (aF + 1 | 0));
$put(this.order, aF, j);
$at(this.sorted, aF).$set($at(b, j).$copy());
}
}
{ let d = aE;
for (; (d > 0); (d = (d - 1 | 0))) { $put(this.start, d, $at(this.start, (d - 1 | 0)));
}}
$put(this.start, 0, 0);
}
}
get_Item(F) { { return $at(this.best, F);
}
}
}
class Schooling {
constructor() { this.Alarm = 0; this.fear = null; this.grid = new SchoolGrid().$new(6); this.kind = null; this.mateCount = null; this.mates = null; this.wasFear = null; }
LastSeen(b, j) { let $1, $2; { if (($at(this.mateCount, j) < 6)) { return 3.4028234663852886E+38;
}let aj = 0;
{ let F = 0;
for (; (F < 6); (F = (F + 1 | 0))) { (aj = ($2 = ($1 = Vector3_op_Subtraction($at(b, $at(this.mates, (Math.imul(j, 6) + F | 0))).$copy(), $at(b, j).$copy()), $f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))), ((aj > $2) ? aj : $2)));
}}
return $f($f(aj * 1.000100016593933) + 9.999999974752427E-07);
}
}
Place(b, aG, W, s, aH, aI) { s = $copy(s); let $1, $2, $3, $4; { (s.y = 0);
(s = (($f($f($f(s.x * s.x) + $f(s.y * s.y)) + $f(s.z * s.z)) > 9.999999974752427E-07) ? s.normalized : Vector3_get_forward()));
{ let j = 0;
for (; (j < b.length); (j = (j + 1 | 0))) { let k = $f($f(j) * 2.3999600410461426);
let l = $f($f(this.kind.apart * $f(Math.sqrt($f($f(j) + 0.5)))) * 0.5);
let aa = Vector3_op_Addition(W, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * l), $f($f($f(Math.sin($f($f(j) * 1.7000000476837158))) * l) * 0.3499999940395355), $f($f(Math.sin(k)) * l)));
(aa.y = ($3 = ($1 = aa.y, $2 = $f(aI + 0.4000000059604645), (($1 > $2) ? $1 : $2)), $4 = $f(aH - 0.44999998807907104), (($3 < $4) ? $3 : $4)));
$at(b, j).$set(aa.$copy());
$at(aG, j).$set(Vector3_op_Multiply_Vector3_Single(s.$copy(), this.kind.cruise));
}
}
}
}
$new(aJ) { { (this.kind = aJ);
(this.mates = $made(Math.imul(aJ.count, 6), () => 0));
(this.mateCount = $made(aJ.count, () => 0));
(this.fear = $made(aJ.count, () => 0));
(this.wasFear = $made(aJ.count, () => 0));
}
return this; }
Swim(b, aG, W, aH, aI, aK, aL, aM, aN) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let x = b.length;
let T = $f(aH - 0.44999998807907104);
let aO = $f(aI + 0.4000000059604645);
($1 = [this.wasFear, this.fear], (this.fear = $1[0]), (this.wasFear = $1[1]));
let aP = Vector3_get_zero();
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { (aP = Vector3_op_Addition(aP, $at(b, j)));
}}
(aP = Vector3_op_Division(aP, $f(x)));
let aQ = false;
for (let aR of aK) { { (aQ = !!(aQ | (($2 = Vector3_op_Subtraction(aR, aP), $f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))) < 144)));
}}
(this.Alarm = ($3 = this.Alarm, $4 = (aQ ? 1 : 0), $5 = $f(aN / (aQ ? 0.5 : 4)), ((Math.abs($f($4 - $3)) <= $5) ? $4 : $f($3 + $f((($f($4 - $3) >= 0) ? 1 : (-1)) * $5)))));
let aS = $f(this.kind.apart * $f(1 - $f(0.4000000059604645 * this.Alarm)));
let aT = ($6 = $f($f(this.kind.apart * $f(Math.sqrt($f(x)))) * 0.75), (($6 > 0.10000000149011612) ? $6 : 0.10000000149011612));
let aU = $f(this.kind.align * $f(1 - this.Alarm));
let aV = $f(0.5 * $f(1 + $f(3 * this.Alarm)));
let aW = $f(this.kind.cruise * $f(1 + $f(1 * this.Alarm)));
let aX = $f(T - 1.5);
let aY = $f(1 - $f(Math.exp($f((-aN) / 0.30000001192092896))));
this.grid.Sort(b, x, $f(this.kind.apart * 2));
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { this.grid.Nearest($at(b, j).$copy(), j, this.LastSeen(b, j));
$put(this.mateCount, j, this.grid.Found);
{ let F = 0;
for (; (F < this.grid.Found); (F = (F + 1 | 0))) { $put(this.mates, (Math.imul(j, 6) + F | 0), this.grid.get_Item(F));
}}
}
}
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { let aa = $at(b, j).$copy();
let aZ = $at(aG, j).$copy();
let ba = Vector3_get_zero();
let bb = Vector3_get_zero();
let bc = Vector3_get_zero();
let bd = 0;
let aA = $at(this.mateCount, j);
{ let F = 0;
for (; (F < aA); (F = (F + 1 | 0))) { let ay = $at(this.mates, (Math.imul(j, 6) + F | 0));
(ba = Vector3_op_Addition(ba, $at(b, ay)));
(bb = Vector3_op_Addition(bb, $at(aG, ay)));
(bd = ($7 = $at(this.wasFear, ay), ((bd > $7) ? bd : $7)));
let be = Vector3_op_Subtraction(aa, $at(b, ay).$copy());
let o = $f(Math.sqrt($f($f($f(be.x * be.x) + $f(be.y * be.y)) + $f(be.z * be.z))));
if (((o < aS) && (o > 9.999999747378752E-05))) { bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(be, $f($f($f(aS - o) / $f(aS * o)) * 2.5))));
}}
}
if ((aA > 0)) { bc.$set(Vector3_op_Addition(bc, Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(Vector3_op_Division(bb, $f(aA)), aZ.$copy()), aU), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(Vector3_op_Division(ba, $f(aA)), aa), aV))));
}let bf = Vector3_op_Subtraction(W, aa);
bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(bf, $f(0.25 * ($8 = $f($f($f(Math.sqrt($f($f($f(bf.x * bf.x) + $f(bf.y * bf.y)) + $f(bf.z * bf.z)))) / aT) - 0.5), (($8 > 0) ? $8 : 0))))));
bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(aP, aa), $f(3 * this.Alarm))));
if ((aa.y < aX)) { (bc.y = $f(bc.y + $f($f($f(aX - aa.y) * 1.2000000476837158) * this.Alarm)));
}let bg = $f(Math.sqrt($f($f($f(aZ.x * aZ.x) + $f(aZ.y * aZ.y)) + $f(aZ.z * aZ.z))));
if ((bg > 0.0010000000474974513)) { bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(aZ.$copy(), $f($f($f(aW - bg) / bg) * 1))));
}let bh = 0;
for (let aR of aK) { { Schooling_Flee(aa, aR, 5.5, bc, { get v() { return bh; }, set v($q) { (bh = $q); } });
}}
if (aL) { Schooling_Flee(aa, aM, 3, bc, { get v() { return bh; }, set v($q) { (bh = $q); } });
}let bi = ($9 = $f(bd * 0.800000011920929), ((bh > $9) ? bh : $9));
$put(this.fear, j, bi);
if (((bi > bh) && (bg > 0.0010000000474974513))) { bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(aZ.$copy(), $f($f(bi * 4) / bg))));
}aZ.$set(Vector3_op_Addition(aZ, Vector3_op_Multiply_Vector3_Single(bc.$copy(), $f(aN * $f(1.600000023841858 + $f($f(6 - 1.600000023841858) * Mathf_Clamp01(bi)))))));
if ((aa.y > T)) { (aZ.y = $f(aZ.y - $f($f($f($f(aa.y - T) * 8) * aN) + $f(0.5 * aN))));
}if ((aa.y < aO)) { (aZ.y = $f(aZ.y + $f($f($f($f(aO - aa.y) * 8) * aN) + $f(0.5 * aN))));
}(aZ.y = $f(aZ.y * $f(1 - $f(1.5 * aN))));
(bg = $f(Math.sqrt($f($f($f(aZ.x * aZ.x) + $f(aZ.y * aZ.y)) + $f(aZ.z * aZ.z)))));
let bj = ($10 = $f(this.kind.cruise * 1.600000023841858), $f($10 + $f($f(this.kind.burst - $10) * Mathf_Clamp01(bi))));
if ((bg > bj)) { aZ.$set(Vector3_op_Multiply_Vector3_Single(aZ, $f(1 + $f($f($f(bj / bg) - 1) * Mathf_Clamp01(aY)))));
}if ((bg < $f(this.kind.cruise * 0.5))) { aZ.$set(Vector3_op_Addition(aZ, Vector3_op_Multiply_Vector3_Single(((bg > 0.0010000000474974513) ? Vector3_op_Division(aZ.$copy(), bg) : Vector3_get_forward()), $f(this.kind.cruise * aN))));
}let z = Vector3_op_Addition(aa, Vector3_op_Multiply_Vector3_Single(aZ.$copy(), aN));
Schooling_KeepInWater(z, aZ, aH, aI);
$at(aG, j).$set(aZ.$copy());
$at(b, j).$set(z.$copy());
}
}
}
}
}
class Shoal {
constructor() { this.bait = null; this.bed = 0; this.every = 0; this.home = new Vector3(); this.kind = null; this.range = 0; this.runsTo = 1; this.seed = 0; this.strikeFor = 0; }
Beyond(r, bk) { let $1; { let q = Vector3_op_Addition(bk, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(bk, r).normalized, 9));
if ((this.bait != null)) { (q.y = ($1 = q.y, (($1 < (-0.6000000238418579)) ? $1 : (-0.6000000238418579))));
}return q;
}
}
Lurk(Q) { { return new Vector3().$new_Single_Single_Single($f(this.home.x + $f($f(this.range * 0.3499999940395355) * $f(Math.sin(Q)))), this.home.y, $f(this.home.z + $f($f(this.range * 0.3499999940395355) * $f(Math.cos(Q)))));
}
}
Middle(bl) { let $1, $2, $3, $4; { let k = $f(Seeded_Shoal(this.seed, 1, 0) * 6.28000020980835);
let m = $f(Seeded_Shoal(this.seed, 2, 0) * 6.28000020980835);
let bm = $f($f($f(((bl / ($1 = $f(70 + $f(50 * Seeded_Shoal(this.seed, 3, 0))), $2 = $f($f(12 * this.range) / this.kind.cruise), (($1 > $2) ? $1 : $2))) % 1)) * 3.1415927410125732) * 2);
let bn = ($3 = $f((-this.home.y) + $f($f(0.3499999940395355 * Math.abs(this.home.y)) * $f(Math.sin($f($f(bm * 3) + k))))), $4 = $f((-this.bed) - 0.5), (($3 < $4) ? $3 : $4));
return new Vector3().$new_Single_Single_Single($f(this.home.x + $f($f(this.range * 0.75) * $f(Math.sin($f(bm + k))))), (-((bn > 0.6000000238418579) ? bn : 0.6000000238418579)), $f(this.home.z + $f($f(this.range * 0.6200000047683716) * $f(Math.sin($f($f(bm * 2) + m))))));
}
}
PackMiddle(bl, aQ) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { let bo, bk; let k = $f(Seeded_Shoal(this.seed, 4, 0) * 6.28000020980835);
let bp = $f(55 + $f(35 * Seeded_Shoal(this.seed, 5, 0)));
let bq = this.Lurk($f($f($f($f(((bl / bp) % 1)) * 3.1415927410125732) * 2) + k));
if (!($3 = this.Striking(bl, aQ, ($1 = { v: null }), ($2 = { v: null })), (bo = $1.v), (bk = $2.v), $3)) { return bq;
}let br = this.Beyond(bq, bk.Middle(bl));
if ((this.runsTo < 1)) { (br = Vector3_Lerp(bq, br, this.runsTo));
}return ((bo < 0.5) ? Vector3_Lerp(bq, br, ($4 = $f(bo / 0.5), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))) : Vector3_Lerp(br, bq, ($7 = $f($f(bo - 0.5) / 0.5), $8 = Mathf_Clamp01($7), $9 = $f($f($f($f((-2) * $8) * $8) * $8) + $f($f(3 * $8) * $8)), $f($f(1 * $9) + $f(0 * $f(1 - $9))))));
}
}
get Round() { let $1, $2; { return ($1 = $f(70 + $f(50 * Seeded_Shoal(this.seed, 3, 0))), $2 = $f($f(12 * this.range) / this.kind.cruise), (($1 > $2) ? $1 : $2));
}
}
Striking(bl, aQ, bo, bk) { let $1; { (bo.v = 0);
(bk.v = null);
if ((!this.kind.hunter || (this.every <= 0))) { return false;
}let bs = 30;
if ((this.bait != null)) { (bk.v = this.bait);
} else { for (let bt of aQ) { { if (bt.kind.hunter) { continue;
}let o = ($1 = Vector3_op_Subtraction(bt.home, this.home), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))));
if ((o < bs)) { (bs = o);
(bk.v = bt);
}
}
}
}if ((bk.v == null)) { return false;
}let bu = ((bl + $f(Seeded_Shoal(this.seed, 9, 0) * this.every)) % this.every);
if ((bu > this.strikeFor)) { return false;
}(bo.v = $f((bu / this.strikeFor)));
return true;
}
}
}
class UnderwaterClear_Line {
constructor() { this.overShare = 0; this.side = 0; }
$copy() { const o = new UnderwaterClear_Line(); o.overShare = this.overShare; o.side = this.side; return o; }
$set(o) { this.overShare = o.overShare; this.side = o.side; }
}
class UnderwaterClear_Water {
constructor() { this.bend = new Vector3(); this.depth = 0; this.here = 0; this.slope = new Vector2(); }
$copy() { const o = new UnderwaterClear_Water(); o.bend = $copy(this.bend); o.depth = this.depth; o.here = this.here; o.slope = $copy(this.slope); return o; }
$set(o) { this.bend = $copy(o.bend); this.depth = o.depth; this.here = o.here; this.slope = $copy(o.slope); }
High(bv) { { let E = Vector2_op_Multiply_Vector2_Single(bv, 1.2999999523162842);
return $f($f($f($f(this.here + Vector2_Dot(bv, this.slope)) + $f($f(this.bend.x * E.x) * E.x)) + $f($f(this.bend.y * E.y) * E.y)) + $f($f(this.bend.z * E.x) * E.y));
}
}
}
class Color {
constructor() { this.a = 0; this.b = 0; this.g = 0; this.r = 0; }
$copy() { const o = new Color(); o.a = this.a; o.b = this.b; o.g = this.g; o.r = this.r; return o; }
$set(o) { this.a = o.a; this.b = o.b; this.g = o.g; this.r = o.r; }
$new_Single_Single_Single(l, bw, m) { { (this.r = l);
(this.g = bw);
(this.b = m);
(this.a = 1);
}
return this; }
$new_Single_Single_Single_Single(l, bw, m, k) { { (this.r = l);
(this.g = bw);
(this.b = m);
(this.a = k);
}
return this; }
}
class Vector2 {
constructor() { this.x = 0; this.y = 0; }
$copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
$set(o) { this.x = o.x; this.y = o.y; }
$new(au, as_) { { (this.x = au);
(this.y = as_);
}
return this; }
}
class Vector3 {
constructor() { this.x = 0; this.y = 0; this.z = 0; }
$copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
$set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
$new_Single_Single_Single(au, as_, ar) { { (this.x = au);
(this.y = as_);
(this.z = ar);
}
return this; }
get magnitude() { { return $f(Math.sqrt($f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z))));
}
}
get normalized() { { return Vector3_Normalize_Vector3(this);
}
}
get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
class Vector4 {
constructor() { this.w = 0; this.x = 0; this.y = 0; this.z = 0; }
$copy() { const o = new Vector4(); o.w = this.w; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
$set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
$new(au, as_, ar, bx) { { (this.x = au);
(this.y = as_);
(this.z = ar);
(this.w = bx);
}
return this; }
}
class WhaleRoads {
constructor() { }
}
function SailorDeeds_DivedBack(by, bz, bA) { { return Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(by, $f(1 - $f(Math.cos($f(bz * 0.01745329238474369))))), Mathf_Clamp01(bA));
}
}
function SailorDeeds_RoofPush(bB) { { return $f(0.4000000059604645 - bB);
}
}
function SailorDeeds_SwimmingY(bC, bD, Y, bE) { { return $f($f($f(bC + bD) - Y) - bE);
}
}
function SailorSums_Breathed(bF, Y, aN, bG) { { return Mathf_Clamp01($f(bF + ((Y > 0.05000000074505806) ? $f((-aN) / bG) : $f(aN / 3))));
}
}
function SailorSums_Floated(bC, bH, aN, bI, bD) { let $1; { (bC = $f(bC + $f($f(bH - bC) * Mathf_Clamp01($f(1 - $f(Math.exp($f((-aN) / $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612) * Mathf_Clamp01(bI)))))))))));
return ($1 = $f($f(bH - bD) + 0.05000000074505806), ((bC > $1) ? bC : $1));
}
}
function SailorSums_Stroked(Y, bJ, aN) { { return $f($f(((Y > 0) ? 0.5 : 0.3499999940395355) * $f(1 - bJ)) * aN);
}
}
function SailorSums_SwimDown(bz, bK, bL, Y, bF, bM) { { let bN = $f($f($f(Math.sin($f(bz * 0.01745329238474369))) * bK) * bL);
if (((Y <= 0) && (bz < 25))) { (bN = 0);
}if ((bF <= 0)) { (bN = (-1.600000023841858));
} else { if ((Y > 0)) { (bN = $f(bN - 0.30000001192092896));
}}if (bM) { (bN = 1.2000000476837158);
}return bN;
}
}
function SailorSums_UnderAtMost(bO, bP) { let $1, $2; { return ($2 = ($1 = $f(bP - 0.699999988079071), ((0 > $1) ? 0 : $1)), ((bO < $2) ? bO : $2));
}
}
function Schooling_Flee(aa, r, bQ, bc, bR) { let $1; { let be = Vector3_op_Subtraction(aa, r);
let o = $f(Math.sqrt($f($f($f(be.x * be.x) + $f(be.y * be.y)) + $f(be.z * be.z))));
if (((o >= bQ) || (o < 9.999999747378752E-05))) { return;
}let aQ = $f(1 - $f(o / bQ));
bc.$set(Vector3_op_Addition(bc, Vector3_op_Multiply_Vector3_Single(be, $f($f(aQ * 9) / o))));
(bR.v = ($1 = bR.v, (($1 > aQ) ? $1 : aQ)));
}
}
function Schooling_KeepInWater(b, aG, aH, aI) { let $1, $2; { let bS = $f($f(aI + 0.4000000059604645) - 0.20000000298023224);
let bT = $f($f(aH - 0.44999998807907104) + 0.20000000298023224);
if ((b.y < bS)) { (b.y = bS);
(aG.y = ($1 = aG.y, (($1 > 0) ? $1 : 0)));
}
if ((b.y > bT)) { (b.y = bT);
(aG.y = ($2 = aG.y, (($2 < 0) ? $2 : 0)));
}
}
}
function Seeded_Fraction(aR) { { return $f($f(((aR & 16777215) >>> 0)) / 16777216);
}
}
function Seeded_Shoal(a, j, F) { { { let aR = (((Math.imul((a >>> 0), 374761393) >>> 0) + (Math.imul((j >>> 0), 668265263) >>> 0) >>> 0) + (Math.imul((F >>> 0), 2246822519) >>> 0) >>> 0);
(aR = (Math.imul(((aR ^ (aR >>> 13)) >>> 0), 1274126177) >>> 0));
(aR = ((aR ^ (aR >>> 16)) >>> 0));
return Seeded_Fraction(aR);
}
}
}
function UnderSurge_Carries(bU, bV, aO) { let $1, $2; { let bW = ($1 = $f(bV * aO), (($1 > 0.009999999776482582) ? $1 : 0.009999999776482582));
return ((bW > 12) ? 0 : $f(bU * ($2 = $f(1 / $f(0.5 * $f($f(Math.exp(bW)) - $f(Math.exp((-bW)))))), (($2 < 4) ? $2 : 4))));
}
}
function UnderSurge_Pick(bb, bX, aA, bY, aO, bZ) { let $1, $2, $3; { { let F = 0;
for (; (F < 3); (F = (F + 1 | 0))) { $put(bZ, F, Vector4_get_zero());
}}
{ let j = 0;
for (; (j < aA); (j = (j + 1 | 0))) { let bV = $at(bb, j).z;
let ca = ($2 = ($1 = $f(bV * aO), (($1 > 0.009999999776482582) ? $1 : 0.009999999776482582)), (($2 > 12) ? 0 : $f($at(bb, j).w * ($3 = $f(1 / $f(0.5 * $f($f(Math.exp($2)) - $f(Math.exp((-$2)))))), (($3 < 4) ? $3 : 4)))));
let b = 3;
{ while ((((b > 0) && (ca > $at(bZ, (b - 1 | 0)).w)))) { (b = (b - 1 | 0));
}}
if ((b === 3)) { continue;
}{ let F = 2;
for (; (F > b); (F = (F - 1 | 0))) { $put(bZ, F, $at(bZ, (F - 1 | 0)));
}}
let v = $f($f(bV * $f($f($at(bb, j).x * bY.x) + $f($at(bb, j).y * bY.y))) - $at(bX, j).y);
$put(bZ, b, new Vector4().$new($f($at(bb, j).x * bV), $f($at(bb, j).y * bV), Mathf_Clamp_Single_Single_Single($f(v - $f($f(Math.floor($f(v / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465), ca));
}
}
}
}
function UnderSurge_Sinh(au) { { return $f(0.5 * $f($f(Math.exp(au)) - $f(Math.exp((-au)))));
}
}
function UnderwaterClear_Bed(bn) { { const cb = (bv) => { { return Mathf_Clamp_Single_Single_Single(bn(bv), 0, 100);
}
};
let Z = cb(Vector2_get_zero());
let cc = 7;
let cd = $f(cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), cc)) + cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), 14)));
let ce = $f(cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), cc)) + cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), 14)));
let cf = $f(cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), cc)) + cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), 14)));
let cg = $f(cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), cc)) + cb(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), 14)));
return new Vector3().$new_Single_Single_Single($f($f($f($f($f($f(Z * 4) + cd) + ce) + cf) + cg) / 12), $f($f(cd - ce) / 42), $f($f(cf - cg) / 42));
}
}
function UnderwaterClear_Larger(ch) { let $1, $2, $3; { return $f(0.12999999523162842 * ($1 = Mathf_Clamp01($f(ch * 4)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function UnderwaterClear_Round(ci, cj) { let $1; { let Z = ci(Vector2_get_zero());
let cd = ci(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), 0.5));
let ce = ci(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), 0.5));
let cf = ci(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), 0.5));
let cg = ci(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), 0.5));
let ck = ci(Vector2_op_Multiply_Vector2_Single(Vector2_get_one(), 0.5));
let cl = Vector2_op_Division_Vector2_Single(new Vector2().$new($f(cd - ce), $f(cf - cg)), 1);
let cm = 0.25;
let au = $f($f($f(cd + ce) - $f(2 * Z)) / $f(2 * cm));
let as_ = $f($f($f(cf + cg) - $f(2 * Z)) / $f(2 * cm));
let A = $f($f($f($f($f(ck - Z) / cm) - $f($f(cl.x + cl.y) / 0.5)) - au) - as_);
return ($1 = new UnderwaterClear_Water(), ($1.here = Z), ($1.depth = $f(Z - cj)), ($1.slope = cl), ($1.bend = new Vector3().$new_Single_Single_Single(au, as_, A)), $1);
}
}
function UnderwaterClear_Seen(bH, bK, cn, av, co, cp) { let $1, $2; { let cq = 3.4028234663852886E+38;
let ae = (-3.4028234663852886E+38);
{ let h = (-1);
for (; (h <= 1); (h = (h + 1 | 0))) { { let j = (-1);
for (; (j <= 1); (j = (j + 1 | 0))) { let cr = Vector3_op_Multiply_Vector3_Single(Vector3_op_Addition(Vector3_op_Addition(bK, Vector3_op_Multiply_Vector3_Single(cn, $f($f($f(j) * co) * cp))), Vector3_op_Multiply_Vector3_Single(av, $f($f(h) * co))), 0.20000000298023224);
let cs = $f($f($f(bH.High(new Vector2().$new(cr.x, cr.z)) - bH.here) + bH.depth) - cr.y);
(cq = ((cq < cs) ? cq : cs));
(ae = ((ae > cs) ? ae : cs));
}
}
}}
return ($1 = new UnderwaterClear_Line(), ($1.side = ((cq > 0.012000000104308128) ? 1 : ((ae < (-0.012000000104308128)) ? 0 : 2))), ($1.overShare = Mathf_Clamp01($f((-cq) / ($2 = $f(ae - cq), (($2 > 9.999999747378752E-05) ? $2 : 9.999999747378752E-05))))), $1);
}
}
function UnderwaterClear_SunThrough(ct, cu) { let $1, $2, $3; { return $f(Mathf_Clamp01(ct) * ($1 = ((0 !== 0.05999999865889549) ? Mathf_Clamp01($f($f(cu - 0) / $f(0.05999999865889549 - 0))) : 0), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function Color_Lerp(k, m, bm) { { (bm = Mathf_Clamp01(bm));
return new Color().$new_Single_Single_Single_Single($f(k.r + $f($f(m.r - k.r) * bm)), $f(k.g + $f($f(m.g - k.g) * bm)), $f(k.b + $f($f(m.b - k.b) * bm)), $f(k.a + $f($f(m.a - k.a) * bm)));
}
}
function Color_op_Multiply_Color_Single(k, m) { { return new Color().$new_Single_Single_Single_Single($f(k.r * m), $f(k.g * m), $f(k.b * m), $f(k.a * m));
}
}
function Mathf_Abs_Single(G) { { return Math.abs(G);
}
}
function Mathf_Atan2(as_, au) { { return $f(Math.atan2(as_, au));
}
}
function Mathf_Clamp_Single_Single_Single(cv, cw, cx) { { if ((cv < cw)) { (cv = cw);
} else { if ((cv > cx)) { (cv = cx);
}}return cv;
}
}
function Mathf_Clamp01(cv) { { if ((cv < 0)) { return 0;
}if ((cv > 1)) { return 1;
}return cv;
}
}
function Mathf_Cos(G) { { return $f(Math.cos(G));
}
}
function Mathf_Exp(cy) { { return $f(Math.exp(cy));
}
}
function Mathf_Floor(G) { { return $f(Math.floor(G));
}
}
function Mathf_FloorToInt(G) { { return $i(Math.floor(G));
}
}
function Mathf_InverseLerp(k, m, cv) { { return ((k !== m) ? Mathf_Clamp01($f($f(cv - k) / $f(m - k))) : 0);
}
}
function Mathf_Lerp(k, m, bm) { { return $f(k + $f($f(m - k) * Mathf_Clamp01(bm)));
}
}
function Mathf_Max_Single_Single(k, m) { { return ((k > m) ? k : m);
}
}
function Mathf_Max_Int32_Int32(k, m) { { return ((k > m) ? k : m);
}
}
function Mathf_Min_Single_Single(k, m) { { return ((k < m) ? k : m);
}
}
function Mathf_Min_Int32_Int32(k, m) { { return ((k < m) ? k : m);
}
}
function Mathf_MoveTowards(cz, cA, cB) { { return ((Math.abs($f(cA - cz)) <= cB) ? cA : $f(cz + $f((($f(cA - cz) >= 0) ? 1 : (-1)) * cB)));
}
}
function Mathf_Repeat(bm, t) { { return Mathf_Clamp_Single_Single_Single($f(bm - $f($f(Math.floor($f(bm / t))) * t)), 0, t);
}
}
function Mathf_RoundToInt(G) { { return $i($round(G));
}
}
function Mathf_Sign(G) { { return ((G >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(G) { { return $f(Math.sin(G));
}
}
function Mathf_SmoothStep(r, q, bm) { { (bm = Mathf_Clamp01(bm));
(bm = $f($f($f($f((-2) * bm) * bm) * bm) + $f($f(3 * bm) * bm)));
return $f($f(q * bm) + $f(r * $f(1 - bm)));
}
}
function Mathf_Sqrt(G) { { return $f(Math.sqrt(G));
}
}
function Vector2_Dot(cC, cD) { { return $f($f(cC.x * cD.x) + $f(cC.y * cD.y));
}
}
function Vector2_get_down() { { return new Vector2().$new(0, (-1));
}
}
function Vector2_get_left() { { return new Vector2().$new((-1), 0);
}
}
function Vector2_get_one() { { return new Vector2().$new(1, 1);
}
}
function Vector2_op_Multiply_Vector2_Single(k, o) { { return new Vector2().$new($f(k.x * o), $f(k.y * o));
}
}
function Vector2_op_Division_Vector2_Single(k, o) { { return new Vector2().$new($f(k.x / o), $f(k.y / o));
}
}
function Vector2_get_right() { { return new Vector2().$new(1, 0);
}
}
function Vector2_get_up() { { return new Vector2().$new(0, 1);
}
}
function Vector2_get_zero() { { return new Vector2().$new(0, 0);
}
}
function Vector3_Cross(cC, cD) { { return new Vector3().$new_Single_Single_Single($f($f(cC.y * cD.z) - $f(cC.z * cD.y)), $f($f(cC.z * cD.x) - $f(cC.x * cD.z)), $f($f(cC.x * cD.y) - $f(cC.y * cD.x)));
}
}
function Vector3_Lerp(k, m, bm) { { (bm = Mathf_Clamp01(bm));
return new Vector3().$new_Single_Single_Single($f(k.x + $f($f(m.x - k.x) * bm)), $f(k.y + $f($f(m.y - k.y) * bm)), $f(k.z + $f($f(m.z - k.z) * bm)));
}
}
function Vector3_Magnitude(cE) { { return $f(Math.sqrt($f($f($f(cE.x * cE.x) + $f(cE.y * cE.y)) + $f(cE.z * cE.z))));
}
}
function Vector3_Max(cC, cD) { let $1, $2, $3, $4, $5, $6; { return new Vector3().$new_Single_Single_Single(($1 = cC.x, $2 = cD.x, (($1 > $2) ? $1 : $2)), ($3 = cC.y, $4 = cD.y, (($3 > $4) ? $3 : $4)), ($5 = cC.z, $6 = cD.z, (($5 > $6) ? $5 : $6)));
}
}
function Vector3_Min(cC, cD) { let $1, $2, $3, $4, $5, $6; { return new Vector3().$new_Single_Single_Single(($1 = cC.x, $2 = cD.x, (($1 < $2) ? $1 : $2)), ($3 = cC.y, $4 = cD.y, (($3 < $4) ? $3 : $4)), ($5 = cC.z, $6 = cD.z, (($5 < $6) ? $5 : $6)));
}
}
function Vector3_Normalize_Vector3(cv) { { let cF = Vector3_Magnitude(cv);
return ((cF > 9.999999747378752E-06) ? Vector3_op_Division(cv, cF) : Vector3_get_zero());
}
}
function Vector3_get_forward() { { return new Vector3().$new_Single_Single_Single(0, 0, 1);
}
}
function Vector3_op_Multiply_Vector3_Single(k, o) { { return new Vector3().$new_Single_Single_Single($f(k.x * o), $f(k.y * o), $f(k.z * o));
}
}
function Vector3_op_Addition(k, m) { { return new Vector3().$new_Single_Single_Single($f(k.x + m.x), $f(k.y + m.y), $f(k.z + m.z));
}
}
function Vector3_op_Subtraction(k, m) { { return new Vector3().$new_Single_Single_Single($f(k.x - m.x), $f(k.y - m.y), $f(k.z - m.z));
}
}
function Vector3_op_Division(k, o) { { return new Vector3().$new_Single_Single_Single($f(k.x / o), $f(k.y / o), $f(k.z / o));
}
}
function Vector3_get_right() { { return new Vector3().$new_Single_Single_Single(1, 0, 0);
}
}
function Vector3_get_up() { { return new Vector3().$new_Single_Single_Single(0, 1, 0);
}
}
function Vector3_get_zero() { { return new Vector3().$new_Single_Single_Single(0, 0, 0);
}
}
function Vector4_get_zero() { { return new Vector4().$new(0, 0, 0, 0);
}
}
function WaterlinePlan_Crossed(cG, cH) { { return ((cG > 0) !== (cH > 0));
}
}
function WaterlinePlan_Depth(cI, cJ) { { return (cJ ? ((cI < (-0.44999998807907104)) ? cI : (-0.44999998807907104)) : cI);
}
}
function WaterlinePlan_Drops(cK) { { return Mathf_Clamp01($f(1 - $f(cK / 1.600000023841858)));
}
}
function WaterlinePlan_Shown(bP, cK) { { return ((Math.abs(bP) < 0.44999998807907104) || (cK < 1.600000023841858));
}
}
function WaterlinePlan_Slope(Z, cd, cf) { { return new Vector2().$new($f($f(cd - Z) / 0.5), $f($f(cf - Z) / 0.5));
}
}
function WhaleRound_Behind(bm) { { return WhaleRound_Read(WhaleRound_behind, bm);
}
}
function WhaleRound_Breath(bm) { { return WhaleRound_Read(WhaleRound_breath, bm);
}
}
function WhaleRound_Full(bm) { let $1, $2, $3, $4, $5, $6; { let cL = 1;
for (let m of WhaleRound_Breaths) { { let o = $f(bm - m);
if (((o < 0) || (o > 2.3999998569488525))) { continue;
}(cL = ((o < 1.149999976158142) ? $f(1 - ($1 = $f(o / 1.149999976158142), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))) : ($4 = $f($f($f(o - 1.149999976158142) - 0.10000000149011612) / 0.949999988079071), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))));
}
}
return cL;
}
}
function WhaleRound_Height(bm) { { return WhaleRound_Read(WhaleRound_height, bm);
}
}
function WhaleRound_Pitch(bm) { { return WhaleRound_Read(WhaleRound_pitch, bm);
}
}
function WhaleRound_Read(r, bm) { let $1, $2, $3; { (bm = $f(Mathf_Clamp_Single_Single_Single($f(bm - $f($f(Math.floor($f(bm / 190))) * 190)), 0, 190) / 0.10000000149011612));
let j = ($1 = $i(bm), $2 = (r.length - 2 | 0), (($1 < $2) ? $1 : $2));
return ($3 = $at(r, j), $f($3 + $f($f($at(r, (j + 1 | 0)) - $3) * Mathf_Clamp01($f(bm - $f(j))))));
}
}
function WhaleRound_Shallow(bm) { let $1, $2, $3, $4, $5, $6; { let ae = 0;
for (let m of WhaleRound_Breaths) { { let o = $f(bm - m);
let bt = ((o < (-1.600000023841858)) ? $f(1 - ($1 = $f($f((-1.600000023841858) - o) / 8), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))) : ((o < 1.600000023841858) ? 1 : $f(1 - ($4 = $f($f(o - 1.600000023841858) / 8), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))));
(ae = ((ae > bt) ? ae : bt));
}
}
return $f((-5.400000095367432) + $f($f((-0.5) - (-5.400000095367432)) * Mathf_Clamp01(ae)));
}
}
let $1; let FishKind_Bait = ($1 = new FishKind(), ($1.name = "baitfish"), ($1.length = 0.14000000059604645), ($1.count = 90), ($1.apart = 0.30000001192092896), ($1.cruise = 0.8999999761581421), ($1.burst = 4.5), ($1.streams = true), ($1.align = 1.5), ($1.back = new Color().$new_Single_Single_Single(0.1599999964237213, 0.30000001192092896, 0.36000001430511475)), ($1.belly = new Color().$new_Single_Single_Single(0.8199999928474426, 0.8799999952316284, 0.8999999761581421)), $1);
let $2; let FishKind_Reef = ($2 = new FishKind(), ($2.name = "reef fish"), ($2.length = 0.2199999988079071), ($2.count = 36), ($2.apart = 0.550000011920929), ($2.cruise = 0.5), ($2.burst = 3.200000047683716), ($2.streams = true), ($2.align = 0.699999988079071), ($2.back = new Color().$new_Single_Single_Single(0.75, 0.6000000238418579, 0.11999999731779099)), ($2.belly = new Color().$new_Single_Single_Single(0.949999988079071, 0.8999999761581421, 0.6000000238418579)), $2);
let $3; let FishKind_Damsel = ($3 = new FishKind(), ($3.name = "damselfish"), ($3.length = 0.09000000357627869), ($3.count = 16), ($3.apart = 0.2199999988079071), ($3.cruise = 0.3499999940395355), ($3.burst = 2.5999999046325684), ($3.back = new Color().$new_Single_Single_Single(0.10000000149011612, 0.3499999940395355, 0.8500000238418579)), ($3.belly = new Color().$new_Single_Single_Single(0.44999998807907104, 0.75, 0.949999988079071)), $3);
let $4; let FishKind_Parrot = ($4 = new FishKind(), ($4.name = "parrotfish"), ($4.length = 0.41999998688697815), ($4.count = 5), ($4.apart = 1.100000023841858), ($4.cruise = 0.44999998807907104), ($4.burst = 3), ($4.streams = true), ($4.align = 0.30000001192092896), ($4.back = new Color().$new_Single_Single_Single(0.10000000149011612, 0.550000011920929, 0.5)), ($4.belly = new Color().$new_Single_Single_Single(0.8500000238418579, 0.550000011920929, 0.6000000238418579)), $4);
let $5; let FishKind_Jack = ($5 = new FishKind(), ($5.name = "jack"), ($5.hunter = true), ($5.length = 0.800000011920929), ($5.count = 4), ($5.apart = 1.600000023841858), ($5.cruise = 1.399999976158142), ($5.burst = 7), ($5.back = new Color().$new_Single_Single_Single(0.20000000298023224, 0.25999999046325684, 0.30000001192092896)), ($5.belly = new Color().$new_Single_Single_Single(0.699999988079071, 0.7400000095367432, 0.7200000286102295)), $5);
let $6; let FishKind_Shark = ($6 = new FishKind(), ($6.name = "shark"), ($6.hunter = true), ($6.length = 2.4000000953674316), ($6.count = 1), ($6.apart = 4), ($6.cruise = 1.100000023841858), ($6.burst = 6), ($6.back = new Color().$new_Single_Single_Single(0.27000001072883606, 0.30000001192092896, 0.3199999928474426)), ($6.belly = new Color().$new_Single_Single_Single(0.7799999713897705, 0.800000011920929, 0.800000011920929)), $6);
let FishKind_All = [FishKind_Bait, FishKind_Reef, FishKind_Damsel, FishKind_Parrot, FishKind_Jack, FishKind_Shark];
let WhaleRound_Breaths = [6, 33, 60, 87];
let WhaleRound_height = null;
let WhaleRound_pitch = null;
let WhaleRound_behind = null;
let WhaleRound_breath = null;
{ let $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29; { let x = $i($round(1900));
(WhaleRound_height = $made((x + 1 | 0), () => 0));
(WhaleRound_pitch = $made((x + 1 | 0), () => 0));
(WhaleRound_behind = $made((x + 1 | 0), () => 0));
(WhaleRound_breath = $made((x + 1 | 0), () => 0));
{ let j = 0;
for (; (j <= x); (j = (j + 1 | 0))) { $put(WhaleRound_breath, j, WhaleRound_Full($f($f(j) * 0.10000000149011612)));
}}
let cM = $i($round(905));
let aH = $i($round(1210));
let cN = $i($round(1580));
{ let j = 0;
for (; (j <= (cM + 1 | 0)); (j = (j + 1 | 0))) { $put(WhaleRound_height, j, WhaleRound_Shallow($f($f(j) * 0.10000000149011612)));
}}
{ let j = 0;
for (; (j <= cM); (j = (j + 1 | 0))) { $put(WhaleRound_pitch, j, $f($f(Math.atan2($f($at(WhaleRound_height, (j + 1 | 0)) - $at(WhaleRound_height, ($7 = (j - 1 | 0), (($7 > 0) ? $7 : 0)))), $f(0.20000000298023224 * ((j > 0) ? 2 : 1)))) * 57.295780181884766));
}}
let r = $at(WhaleRound_pitch, cM);
{ let j = (cM + 1 | 0);
for (; (j <= aH); (j = (j + 1 | 0))) { let bm = $f($f(j) * 0.10000000149011612);
$put(WhaleRound_pitch, j, ((bm < 109) ? $f(r + $f($f((-76) - r) * Mathf_Clamp01(($8 = $f($f(bm - 90.5) / 7.5), $9 = Mathf_Clamp01($8), $10 = $f($f($f($f((-2) * $9) * $9) * $9) + $f($f(3 * $9) * $9)), $f($f(1 * $10) + $f(0 * $f(1 - $10))))))) : $f((-76) + $f($f(0 - (-76)) * Mathf_Clamp01(($11 = $f($f(bm - 109) / 12), $12 = Mathf_Clamp01($11), $13 = $f($f($f($f((-2) * $12) * $12) * $12) + $f($f(3 * $12) * $12)), $f($f(1 * $13) + $f(0 * $f(1 - $13)))))))));
let k = $f($at(WhaleRound_pitch, j) * 0.01745329238474369);
let cO = $f($f(0.25 + $f($f(2.700000047683716 - 0.25) * Mathf_Clamp01(($14 = $f($f(bm - 98.5) / 5), $15 = Mathf_Clamp01($14), $16 = $f($f($f($f((-2) * $15) * $15) * $15) + $f($f(3 * $15) * $15)), $f($f(1 * $16) + $f(0 * $f(1 - $16))))))) * Mathf_Clamp01($f($f(121 - bm) / 6)));
let cP = $f(2 + $f($f(cO - 2) * Mathf_Clamp01(($17 = $f($f(bm - 90.5) / 3), $18 = Mathf_Clamp01($17), $19 = $f($f($f($f((-2) * $18) * $18) * $18) + $f($f(3 * $18) * $18)), $f($f(1 * $19) + $f(0 * $f(1 - $19)))))));
$put(WhaleRound_height, j, $f($at(WhaleRound_height, (j - 1 | 0)) + $f($f(cP * $f(Math.sin(k))) * 0.10000000149011612)));
$put(WhaleRound_behind, j, $f($at(WhaleRound_behind, (j - 1 | 0)) + $f($f(2 - $f(((cP < 2) ? cP : 2) * $f(Math.cos(k)))) * 0.10000000149011612)));
}
}
{ let j = (aH + 1 | 0);
for (; (j <= x); (j = (j + 1 | 0))) { let bm = $f($f(j) * 0.10000000149011612);
let cQ = WhaleRound_Shallow($f(bm - 190));
$put(WhaleRound_height, j, ((bm < 158) ? ($20 = $at(WhaleRound_height, aH), $f($20 + $f($f((-38) - $20) * Mathf_Clamp01(($21 = $f($f(bm - 121) / 14), $22 = Mathf_Clamp01($21), $23 = $f($f($f($f((-2) * $22) * $22) * $22) + $f($f(3 * $22) * $22)), $f($f(1 * $23) + $f(0 * $f(1 - $23)))))))) : $f((-38) + $f($f(cQ - (-38)) * Mathf_Clamp01(($24 = $f($f(bm - 158) / 32), $25 = Mathf_Clamp01($24), $26 = $f($f($f($f((-2) * $25) * $25) * $25) + $f($f(3 * $25) * $25)), $f($f(1 * $26) + $f(0 * $f(1 - $26)))))))));
$put(WhaleRound_behind, j, $f($at(WhaleRound_behind, aH) * $f(1 - ($27 = $f($f(bm - 121) / 69), $28 = Mathf_Clamp01($27), $29 = $f($f($f($f((-2) * $28) * $28) * $28) + $f($f(3 * $28) * $28)), $f($f(1 * $29) + $f(0 * $f(1 - $29)))))));
}
}
{ let j = (aH + 1 | 0);
for (; (j < x); (j = (j + 1 | 0))) { $put(WhaleRound_pitch, j, $f($f(Math.atan2($f($at(WhaleRound_height, (j + 1 | 0)) - $at(WhaleRound_height, (j - 1 | 0))), 0.4000000059604645)) * 57.295780181884766));
}}
$put(WhaleRound_pitch, x, $at(WhaleRound_pitch, 0));
$put(WhaleRound_height, x, $at(WhaleRound_height, 0));
}
}
export const ReefShape$ = { SwaysOut: 1, make: (...a) => new ReefShape().$new(...a), fresh: () => new ReefShape() };
export const Schooling$ = { Neighbours: 6, HunterWithin: 5.5, SwimmerWithin: 3, AlarmWithin: 12, UnderSurface: 0.44999998807907104, OverBed: 0.4000000059604645, Give: 0.20000000298023224, make: (...a) => new Schooling().$new(...a), KeepInWater: Schooling_KeepInWater, fresh: () => new Schooling() };
export const Shoal$ = { fresh: () => new Shoal() };
export const FishKind$ = { get Bait() { return FishKind_Bait; }, get Reef() { return FishKind_Reef; }, get Damsel() { return FishKind_Damsel; }, get Parrot() { return FishKind_Parrot; }, get Jack() { return FishKind_Jack; }, get Shark() { return FishKind_Shark; }, get All() { return FishKind_All; }, fresh: () => new FishKind() };
export const SailorSums$ = { Floated: SailorSums_Floated, SwimDown: SailorSums_SwimDown, UnderAtMost: SailorSums_UnderAtMost, Breathed: SailorSums_Breathed, Stroked: SailorSums_Stroked };
export const SailorDeeds$ = { RoofPush: SailorDeeds_RoofPush, DivedBack: SailorDeeds_DivedBack, SwimmingY: SailorDeeds_SwimmingY };
export const UnderwaterClear$ = { Lens: 0.20000000298023224, Edge: 0.012000000104308128, BendWider: 1.2999999523162842, FarFrom: 1, Round: UnderwaterClear_Round, Seen: UnderwaterClear_Seen, Larger: UnderwaterClear_Larger, Bed: UnderwaterClear_Bed, SunThrough: UnderwaterClear_SunThrough };
export const UnderSurge$ = { Kept: 3, Carries: UnderSurge_Carries, Pick: UnderSurge_Pick };
export const WaterlinePlan$ = { Within: 0.44999998807907104, Step: 0.5, DropsFor: 1.600000023841858, Shown: WaterlinePlan_Shown, Depth: WaterlinePlan_Depth, Crossed: WaterlinePlan_Crossed, Slope: WaterlinePlan_Slope, Drops: WaterlinePlan_Drops };
export const WhaleRound$ = { Seconds: 190, Down: 5.400000095367432, Up: 0.5, Deep: 38, TailUpAt: 100.5, Steepest: 76, Tick: 0.10000000149011612, Blows: 1.149999976158142, Draws: 0.949999988079071, get Breaths() { return WhaleRound_Breaths; }, Height: WhaleRound_Height, Pitch: WhaleRound_Pitch, Behind: WhaleRound_Behind, Breath: WhaleRound_Breath };
export const Vector2$ = { make: (...a) => new Vector2().$new(...a), fresh: () => new Vector2() };
export const Vector3$ = { make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const Vector4$ = { make: (...a) => new Vector4().$new(...a), fresh: () => new Vector4() };
export const Color$ = { make_Single_Single_Single_Single: (...a) => new Color().$new_Single_Single_Single_Single(...a), fresh: () => new Color() };
export const SchoolGrid$ = { make: (...a) => new SchoolGrid().$new(...a), fresh: () => new SchoolGrid() };
export const UnderwaterClear_Line$ = { fresh: () => new UnderwaterClear_Line() };
export const UnderwaterClear_Water$ = { fresh: () => new UnderwaterClear_Water() };
export const WhaleRoads$ = { Pace: 2, Widest: 2700, Held: 0.699999988079071, Clear: 350, Bends: 6, fresh: () => new WhaleRoads() };
