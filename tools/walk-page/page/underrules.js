// The rules of the game for whoever is under the water, made from the game's C# by tools/walk-page/under.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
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
FanInLife(b, c, d) { { let g = $f(this.Next() * 3.1415927410125732);
let v = $f(this.Next() * 6.28000020980835);
let C = $f(this.Next() * 6.28000020980835);
let D = $f(0.25 * $f(this.Next() - 0.5));
let A = new Vector3().$new_Single_Single_Single($f(Math.cos(g)), 0, $f(Math.sin(g)));
let E = new Vector3().$new_Single_Single_Single((-A.z), 0, A.x);
let B = this.Point(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), Color_op_Multiply_Color_Single(d, 0.3499999940395355), 0, v);
let f = this.verts.length;
{ let j = 0;
for (; (j <= 9); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) / 9) - 0.5) * 2.299999952316284);
let l = $f(c * $f($f(0.8600000143051147 + $f(0.10000000149011612 * $f(Math.sin($f($f(k * 5) + C))))) + $f(0.11999999731779099 * $f(this.Next() - 0.5))));
let F = (((j % 2 | 0) === 0) ? 0.6800000071525574 : 1.0499999523162842);
let s = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(A, $f(Math.sin(k))), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), $f(Math.cos(k))));
this.Point(Vector3_op_Addition(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(s, $f(l * 0.550000011920929))), Vector3_op_Multiply_Vector3_Single(E, $f($f($f($f(D * c) * k) * k) * 0.30000001192092896))), Color_op_Multiply_Color_Single(d, $f(0.800000011920929 * F)), 0.15000000596046448, v);
this.Point(Vector3_op_Addition(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(s, l)), Vector3_op_Multiply_Vector3_Single(E, $f($f($f(D * c) * k) * k))), Color_op_Multiply_Color_Single(d, F), 0.3499999940395355, v);
}
}
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { let k = (f + Math.imul(j, 2) | 0);
this.Face(B, k, (k + 2 | 0));
this.Face(k, (k + 1 | 0), (k + 2 | 0));
this.Face((k + 2 | 0), (k + 1 | 0), (k + 3 | 0));
}
}
}
}
Grass(b, c, d) { { let G = (4 + $i($f(this.Next() * 4)) | 0);
{ let m = 0;
for (; (m < G); (m = (m + 1 | 0))) { let k = $f(this.Next() * 6.28000020980835);
let H = $f(c * $f(0.6000000238418579 + $f(0.6000000238418579 * this.Next())));
let I = $f(0.02500000037252903 + $f(0.019999999552965164 * this.Next()));
let v = $f(this.Next() * 6.28000020980835);
let B = Vector3_op_Subtraction(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos(k)), 0, $f(Math.sin(k))), $f(0.11999999731779099 * this.Next()))), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.03999999910593033));
let A = Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos($f(k + 1.2999999523162842))), 0, $f(Math.sin($f(k + 1.2999999523162842)))), I);
let y = Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single($f(Math.cos(k)), 0, $f(Math.sin(k))), H), 0.25);
let f = this.verts.length;
{ let J = 0;
for (; (J <= 3); (J = (J + 1 | 0))) { let K = $f($f(J) / 3);
let L = Vector3_op_Addition(Vector3_op_Addition(B, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), $f(H * K))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(y, K), K));
let M = Color_op_Multiply_Color_Single(d, $f(0.6000000238418579 + $f(0.6000000238418579 * K)));
this.Point(Vector3_op_Subtraction(L, Vector3_op_Multiply_Vector3_Single(A, $f(1 - $f(0.699999988079071 * K)))), M, $f(K * K), v);
this.Point(Vector3_op_Addition(L, Vector3_op_Multiply_Vector3_Single(A, $f(1 - $f(0.699999988079071 * K)))), M, $f(K * K), v);
}
}
{ let J = 0;
for (; (J < 3); (J = (J + 1 | 0))) { let N = (f + Math.imul(J, 2) | 0);
this.Face(N, (N + 2 | 0), (N + 1 | 0));
this.Face((N + 1 | 0), (N + 2 | 0), (N + 3 | 0));
}
}
}
}
}
}
InLife(b, O, c, P, Q) { let $1, $2; { if ((O < 0.36000001430511475)) { this.Branching(b, ($1 = $f(c * 1.2999999523162842), (($1 < Q) ? $1 : Q)), P);
} else { if ((O < 0.6200000047683716)) { this.Knobbed(b, $f(c * 0.550000011920929), Color_Lerp(P, ReefPalette_Brain, 0.5), 0.25, 6.800000190734863);
} else { if ((O < 0.8399999737739563)) { this.Plates(b, $f(c * 1.2000000476837158), P);
} else { if ((O < 0.9300000071525574)) { this.FanInLife(b, c, ReefPalette_Fan(this.Next()));
} else { this.Grass(b, ($2 = $f(0.5 + $f(0.5 * c)), (($2 < Q) ? $2 : Q)), ReefPalette_Weed);
}}}}}
}
Knobbed(b, c, d, e, R = 0) { { let S = this.scatter;
{ let j = 0;
for (; (j < 85); (j = (j + 1 | 0))) { this.Next();
}}
let T = this.scatter;
(this.scatter = S);
let g = $f(this.Next() * 6.28000020980835);
let U = $f(this.Next() * 6.28000020980835);
let V = $f(this.Next() * 6.28000020980835);
let W = $f(this.Next() * 6.28000020980835);
let X = $f(0.699999988079071 + $f(0.20000000298023224 * this.Next()));
let f = this.verts.length;
{ let h = 0;
for (; (h < 4); (h = (h + 1 | 0))) { let i = $f($f($f($f(h) / 4) * 3.1415927410125732) * 0.5);
{ let j = 0;
for (; (j < 10); (j = (j + 1 | 0))) { let k = $f($f($f($f($f(j) + $f(0.5 * $f((h % 2 | 0)))) * 3.1415927410125732) * 2) / 10);
let Y = $f($f($f($f($f(Math.sin($f($f($f(k * 2) + U) + $f(i * 2)))) * 0.3499999940395355) + $f($f(Math.sin($f($f($f(k * 3) + V) - $f(i * 3)))) * 0.3499999940395355)) + $f($f(Math.sin($f($f($f(k * 5) + W) + $f(i * 5)))) * 0.2199999988079071)) + $f(0.20000000298023224 * $f(this.Next() - 0.5)));
let l = $f(c * $f(1 + $f(e * Y)));
let Z = $f($f(Math.cos(i)) * ((h === 0) ? 0.8600000143051147 : 1));
this.Point(Vector3_op_Addition(b, new Vector3().$new_Single_Single_Single($f($f($f(Math.cos($f(k + g))) * l) * Z), $f($f($f(X * l) * $f(Math.sin(i))) - 0.05000000074505806), $f($f($f(Math.sin($f(k + g))) * l) * Z))), Color_op_Multiply_Color_Single(d, ((h === 0) ? 0.6200000047683716 : $f($f($f(0.6800000071525574 + $f($f(0.41999998688697815 * $f(h)) / 4)) + $f($f(0.3499999940395355 * e) * Y)) + $f(0.10000000149011612 * this.Next())))), 0, R);
}
}
}
}
let aa = this.Point(Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), $f($f($f(X * c) * $f(1 + $f($f(0.30000001192092896 * e) * $f(this.Next() - 0.5)))) - 0.05000000074505806))), Color_op_Multiply_Color_Single(d, 1.149999976158142), 0, R);
{ let h = 0;
for (; (h < 4); (h = (h + 1 | 0))) { { let j = 0;
for (; (j < 10); (j = (j + 1 | 0))) { let k = ((f + Math.imul(h, 10) | 0) + j | 0);
let m = ((f + Math.imul(h, 10) | 0) + ((j + 1 | 0) % 10 | 0) | 0);
if ((h === 3)) { this.Face(k, aa, m);
continue;
}
let o = (k + 10 | 0);
let ab = (m + 10 | 0);
if (((h % 2 | 0) === 0)) { this.Face(k, o, m);
this.Face(m, o, ab);
}
else { this.Face(k, o, ab);
this.Face(k, ab, m);
}
}
}
}}
(this.scatter = T);
}
}
Limb(r, q, u, ac, d, ad, ae, v) { { let af = Vector3_op_Subtraction(q, r).normalized;
let ag = Vector3_Cross(af, ((Math.abs(af.y) < 0.8999999761581421) ? Vector3_get_up() : Vector3_get_right())).normalized;
let ah = Vector3_Cross(af, ag);
let f = this.verts.length;
{ let j = 0;
for (; (j < 5); (j = (j + 1 | 0))) { let k = $f($f($f(j) * 3.1415927410125732) * 0.4000000059604645);
let ai = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(ag, $f(Math.cos(k))), Vector3_op_Multiply_Vector3_Single(ah, $f(Math.sin(k))));
this.Point(Vector3_op_Addition(r, Vector3_op_Multiply_Vector3_Single(ai, u)), Color_op_Multiply_Color_Single(d, 0.75), ad, v);
this.Point(Vector3_op_Addition(q, Vector3_op_Multiply_Vector3_Single(ai, ac)), d, ae, v);
}
}
let aj = this.Point(Vector3_op_Addition(q, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(af, ac), 0.6000000238418579)), Color_op_Multiply_Color_Single(d, 1.100000023841858), ae, v);
{ let j = 0;
for (; (j < 5); (j = (j + 1 | 0))) { let k = (f + Math.imul(j, 2) | 0);
let m = (f + Math.imul(((j + 1 | 0) % 5 | 0), 2) | 0);
this.Face(k, (k + 1 | 0), m);
this.Face(m, (k + 1 | 0), (m + 1 | 0));
this.Face((k + 1 | 0), aj, (m + 1 | 0));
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
Plate(ak, I, d) { { let C = $f(this.Next() * 6.28000020980835);
let al = $f(this.Next() * 6.28000020980835);
let am = $f(this.Next() * 6.28000020980835);
let y = $f(0.05000000074505806 + $f(0.12999999523162842 * this.Next()));
let an = Color_Lerp(d, ReefPalette_Rim, 0.550000011920929);
let ao = this.Point(Vector3_op_Subtraction(ak, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.10000000149011612)), Color_op_Multiply_Color_Single(d, 0.699999988079071), 0, 0);
let f = this.verts.length;
{ let j = 0;
for (; (j < 14); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) * 3.1415927410125732) * 2) / 14);
let l = $f(I * $f($f($f(1 + $f(0.15000000596046448 * $f(Math.sin($f($f(k * 3) + C))))) + $f(0.09000000357627869 * $f(Math.sin($f($f(k * 5) + al))))) + $f(0.07999999821186066 * $f(this.Next() - 0.5))));
let s = new Vector3().$new_Single_Single_Single($f(Math.cos(k)), $f(y * $f(Math.cos($f(k - am)))), $f(Math.sin(k)));
let ap = $f(0.8199999928474426 + $f(0.36000001430511475 * this.Next()));
this.Point(Vector3_op_Subtraction(Vector3_op_Addition(ak, Vector3_op_Multiply_Vector3_Single(s, $f(l * 0.6200000047683716))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.03500000014901161)), Color_op_Multiply_Color_Single(d, ap), 0, 3);
this.Point(Vector3_op_Addition(Vector3_op_Addition(ak, Vector3_op_Multiply_Vector3_Single(s, $f(l * 0.8999999761581421))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.019999999552965164)), Color_op_Multiply_Color_Single(Color_Lerp(d, an, 0.30000001192092896), ap), 0, 3);
this.Point(Vector3_op_Addition(Vector3_op_Addition(ak, Vector3_op_Multiply_Vector3_Single(s, l)), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.014999999664723873)), an, 0, 3);
this.Point(Vector3_op_Subtraction(Vector3_op_Addition(ak, Vector3_op_Multiply_Vector3_Single(s, $f(l * 0.9300000071525574))), Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.05999999865889549)), Color_op_Multiply_Color_Single(d, 0.2199999988079071), 0, 3);
}
}
let B = this.Point(Vector3_op_Subtraction(ak, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), I), 0.41999998688697815)), Color_op_Multiply_Color_Single(d, 0.10000000149011612), 0, 3);
{ let j = 0;
for (; (j < 14); (j = (j + 1 | 0))) { let k = (f + Math.imul(j, 4) | 0);
let m = (f + Math.imul(((j + 1 | 0) % 14 | 0), 4) | 0);
this.Face(ao, m, k);
{ let aq = 0;
for (; (aq < 3); (aq = (aq + 1 | 0))) { this.Face((k + aq | 0), (m + aq | 0), ((k + aq | 0) + 1 | 0));
this.Face((m + aq | 0), ((m + aq | 0) + 1 | 0), ((k + aq | 0) + 1 | 0));
}
}
this.Face((k + 3 | 0), (m + 3 | 0), B);
}
}
}
}
Plates(b, c, d) { { let ar = ((c > 0.699999988079071) ? 3 : 2);
let g = $f(this.Next() * 6.28000020980835);
{ let as_ = 0;
for (; (as_ < ar); (as_ = (as_ + 1 | 0))) { let k = $f(g + $f($f(as_) * 2.4000000953674316));
let at = ((as_ === 0) ? 0 : $f(c * $f(0.23999999463558197 + $f(0.11999999731779099 * this.Next()))));
let I = $f($f(c * ((as_ === 0) ? 0.5600000023841858 : $f(0.4000000059604645 - $f(0.07000000029802322 * $f(as_))))) * $f(0.8999999761581421 + $f(0.25 * this.Next())));
let ak = Vector3_op_Addition(b, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * at), $f($f(c * $f(0.12999999523162842 - $f(0.07500000298023224 * $f(as_)))) + 0.029999999329447746), $f($f(Math.sin(k)) * at)));
this.Plate(ak, I, Color_op_Multiply_Color_Single(d, $f(0.8500000238418579 + $f(0.30000001192092896 * this.Next()))));
}
}
}
}
Point(au, d, av, v) { { this.verts.push(au);
this.colors.push(d);
this.sway.push(new Vector2().$new(av, v));
return (this.verts.length - 1 | 0);
}
}
$new(a) { { (this.scatter = ((Math.imul((a >>> 0), 2654435761) >>> 0) + 1 >>> 0));
}
return this; }
Table(b, c, d) { { let aa = Vector3_op_Addition(b, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.44999998807907104));
this.Limb(Vector3_op_Subtraction(b, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.05000000074505806)), aa, $f(c * 0.09000000357627869), $f(c * 0.07000000029802322), Color_op_Multiply_Color_Single(d, 0.800000011920929), 0, 0, 0);
let ak = this.Point(Vector3_op_Subtraction(aa, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), c), 0.03999999910593033)), Color_op_Multiply_Color_Single(d, 0.800000011920929), 0, 0);
let f = this.verts.length;
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { let k = $f($f($f($f(j) * 3.1415927410125732) * 2) / 9);
let l = $f(c * $f(0.5 + $f(0.11999999731779099 * this.Next())));
this.Point(Vector3_op_Addition(aa, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * l), $f(c * 0.05000000074505806), $f($f(Math.sin(k)) * l))), Color_op_Multiply_Color_Single(d, $f(0.949999988079071 + $f(0.20000000298023224 * this.Next()))), 0.019999999552965164, k);
}
}
{ let j = 0;
for (; (j < 9); (j = (j + 1 | 0))) { this.Face(ak, (f + ((j + 1 | 0) % 9 | 0) | 0), (f + j | 0));
}
}
}
}
}
class SchoolGrid {
constructor() { this.Found = 0; this.best = null; this.bestD = null; this.cell = 0; this.cellOf = []; this.d = 0; this.h = 0; this.order = []; this.ox = 0; this.oy = 0; this.oz = 0; this.sorted = []; this.start = []; this.w = 0; }
Nearest(au, aw, ax) { let $1, $2, $3; { let ay = this.best.length;
let az = 0;
let aA = au.x;
let aB = au.y;
let aC = au.z;
let aD = ax;
let aE = ($1 = $f(Math.sqrt(ax)), $2 = $f(8192 * this.cell), (($1 < $2) ? $1 : $2));
let aF = Math.max(($i(Math.floor($f($f(aA - aE) / this.cell))) - this.ox | 0), 0);
let aG = Math.min(($i(Math.floor($f($f(aA + aE) / this.cell))) - this.ox | 0), (this.w - 1 | 0));
let aH = Math.max(($i(Math.floor($f($f(aB - aE) / this.cell))) - this.oy | 0), 0);
let aI = Math.min(($i(Math.floor($f($f(aB + aE) / this.cell))) - this.oy | 0), (this.h - 1 | 0));
let aJ = Math.max(($i(Math.floor($f($f(aC - aE) / this.cell))) - this.oz | 0), 0);
let aK = Math.min(($i(Math.floor($f($f(aC + aE) / this.cell))) - this.oz | 0), (this.d - 1 | 0));
{ let aL = aJ;
for (; (aL <= aK); (aL = (aL + 1 | 0))) { { let aM = aH;
for (; (aM <= aI); (aM = (aM + 1 | 0))) { let aN = Math.imul((aM + Math.imul(aL, this.h) | 0), this.w);
let q = $at(this.start, ((aN + aG | 0) + 1 | 0));
{ let h = $at(this.start, (aN + aF | 0));
for (; (h < q); (h = (h + 1 | 0))) { let N = $at(this.sorted, h);
let aO = $f(N.x - aA);
let aP = $f(N.y - aB);
let aQ = $f(N.z - aC);
let aR = $f($f($f(aO * aO) + $f(aP * aP)) + $f(aQ * aQ));
if ((aR >= aD)) { continue;
}let aS = $at(this.order, h);
if ((aS === aw)) { continue;
}let aT = ((az < ay) ? ($3 = az, (az = ($3 + 1 | 0)), $3) : (ay - 1 | 0));
{ for (; ((aT > 0) && ($at(this.bestD, (aT - 1 | 0)) > aR)); (aT = (aT - 1 | 0))) { $put(this.best, aT, $at(this.best, (aT - 1 | 0)));
$put(this.bestD, aT, $at(this.bestD, (aT - 1 | 0)));
}
}
$put(this.best, aT, aS);
$put(this.bestD, aT, aR);
if ((az === ay)) { (aD = $at(this.bestD, (ay - 1 | 0)));
}}
}
}
}
}}
(this.Found = az);
}
}
$new(ay) { { (this.best = $made(ay, () => 0));
(this.bestD = $made(ay, () => 0));
}
return this; }
Sort(b, aU, aV) { { if ((this.cellOf.length < aU)) { (this.cellOf = $made(aU, () => 0));
(this.order = $made(aU, () => 0));
(this.sorted = $made(aU, () => new Vector3()));
}
let aW = $at(b, 0).$copy();
let aX = $at(b, 0).$copy();
{ let j = 1;
for (; (j < aU); (j = (j + 1 | 0))) { (aW = Vector3_Min(aW, $at(b, j).$copy()));
(aX = Vector3_Max(aX, $at(b, j).$copy()));
}
}
(this.cell = aV);
{ while ((true)) { (this.ox = $i(Math.floor($f(aW.x / this.cell))));
(this.oy = $i(Math.floor($f(aW.y / this.cell))));
(this.oz = $i(Math.floor($f(aW.z / this.cell))));
(this.w = (($i(Math.floor($f(aX.x / this.cell))) - this.ox | 0) + 1 | 0));
(this.h = (($i(Math.floor($f(aX.y / this.cell))) - this.oy | 0) + 1 | 0));
(this.d = (($i(Math.floor($f(aX.z / this.cell))) - this.oz | 0) + 1 | 0));
if (($l($l(BigInt(this.w) * BigInt(this.h)) * BigInt(this.d)) <= 8192n)) { break;
}(this.cell = $f(this.cell * 2));
}
}
let aY = Math.imul(Math.imul(this.w, this.h), this.d);
if ((this.start.length < (aY + 1 | 0))) { (this.start = $made(Math.max((aY + 1 | 0), Math.imul(this.start.length, 2)), () => 0));
}$clear(this.start, () => 0, 0, (aY + 1 | 0));
{ let j = 0;
for (; (j < aU); (j = (j + 1 | 0))) { $put(this.cellOf, j, ((($i(Math.floor($f($at(b, j).x / this.cell))) - this.ox | 0) + Math.imul(($i(Math.floor($f($at(b, j).y / this.cell))) - this.oy | 0), this.w) | 0) + Math.imul(Math.imul(($i(Math.floor($f($at(b, j).z / this.cell))) - this.oz | 0), this.w), this.h) | 0));
let z = ($at(this.cellOf, j) + 1 | 0);
$put(this.start, z, ($at(this.start, z) + 1 | 0));
}
}
{ let d = 0;
for (; (d < aY); (d = (d + 1 | 0))) { $put(this.start, (d + 1 | 0), ($at(this.start, (d + 1 | 0)) + $at(this.start, d) | 0));
}}
{ let j = 0;
for (; (j < aU); (j = (j + 1 | 0))) { let d = $at(this.cellOf, j);
let aZ = $at(this.start, d);
$put(this.start, d, (aZ + 1 | 0));
$put(this.order, aZ, j);
$at(this.sorted, aZ).$set($copy($at(b, j).$copy()));
}
}
{ let d = aY;
for (; (d > 0); (d = (d - 1 | 0))) { $put(this.start, d, $at(this.start, (d - 1 | 0)));
}}
$put(this.start, 0, 0);
}
}
get_Item(J) { { return $at(this.best, J);
}
}
}
class Schooling {
constructor() { this.Alarm = 0; this.fear = null; this.grid = new SchoolGrid().$new(6); this.kind = null; this.mateCount = null; this.mates = null; this.wasFear = null; }
LastSeen(b, j) { let $1, $2; { if (($at(this.mateCount, j) < 6)) { return 3.4028234663852886E+38;
}let aD = 0;
{ let J = 0;
for (; (J < 6); (J = (J + 1 | 0))) { (aD = ($2 = ($1 = Vector3_op_Subtraction($at(b, $at(this.mates, (Math.imul(j, 6) + J | 0))).$copy(), $at(b, j).$copy()), $f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))), ((aD > $2) ? aD : $2)));
}}
return $f($f(aD * 1.000100016593933) + 9.999999974752427E-07);
}
}
Place(b, ba, ak, s, bb, bc) { s = $copy(s); let $1, $2, $3, $4; { (s.y = 0);
(s = (($f($f($f(s.x * s.x) + $f(s.y * s.y)) + $f(s.z * s.z)) > 9.999999974752427E-07) ? s.normalized : Vector3_get_forward()));
{ let j = 0;
for (; (j < b.length); (j = (j + 1 | 0))) { let k = $f($f(j) * 2.3999600410461426);
let l = $f($f(this.kind.apart * $f(Math.sqrt($f($f(j) + 0.5)))) * 0.5);
let au = Vector3_op_Addition(ak, new Vector3().$new_Single_Single_Single($f($f(Math.cos(k)) * l), $f($f($f(Math.sin($f($f(j) * 1.7000000476837158))) * l) * 0.3499999940395355), $f($f(Math.sin(k)) * l)));
(au.y = ($3 = ($1 = au.y, $2 = $f(bc + 0.4000000059604645), (($1 > $2) ? $1 : $2)), $4 = $f(bb - 0.44999998807907104), (($3 < $4) ? $3 : $4)));
$at(b, j).$set($copy(au.$copy()));
$at(ba, j).$set(Vector3_op_Multiply_Vector3_Single(s.$copy(), this.kind.cruise));
}
}
}
}
$new(O) { { (this.kind = O);
(this.mates = $made(Math.imul(O.count, 6), () => 0));
(this.mateCount = $made(O.count, () => 0));
(this.fear = $made(O.count, () => 0));
(this.wasFear = $made(O.count, () => 0));
}
return this; }
Swim(b, ba, ak, bb, bc, bd, be, bf, bg) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let x = b.length;
let aa = $f(bb - 0.44999998807907104);
let bh = $f(bc + 0.4000000059604645);
($1 = [this.wasFear, this.fear], (this.fear = $1[0]), (this.wasFear = $1[1]));
let bi = Vector3_get_zero();
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { (bi = Vector3_op_Addition(bi, $at(b, j)));
}}
(bi = Vector3_op_Division(bi, $f(x)));
let bj = false;
for (let bk of bd) { { (bj = !!(bj | (($2 = Vector3_op_Subtraction(bk, bi), $f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))) < 144)));
}}
(this.Alarm = ($3 = this.Alarm, $4 = (bj ? 1 : 0), $5 = $f(bg / (bj ? 0.5 : 4)), ((Math.abs($f($4 - $3)) <= $5) ? $4 : $f($3 + $f((($f($4 - $3) >= 0) ? 1 : (-1)) * $5)))));
let bl = $f(this.kind.apart * $f(1 - $f(0.4000000059604645 * this.Alarm)));
let bm = ($6 = $f($f(this.kind.apart * $f(Math.sqrt($f(x)))) * 0.75), (($6 > 0.10000000149011612) ? $6 : 0.10000000149011612));
let bn = $f(this.kind.align * $f(1 - this.Alarm));
let bo = $f(0.5 * $f(1 + $f(3 * this.Alarm)));
let bp = $f(this.kind.cruise * $f(1 + $f(1 * this.Alarm)));
let bq = $f(aa - 1.5);
let br = $f(1 - $f(Math.exp($f((-bg) / 0.30000001192092896))));
this.grid.Sort(b, x, $f(this.kind.apart * 2));
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { this.grid.Nearest($at(b, j).$copy(), j, this.LastSeen(b, j));
$put(this.mateCount, j, this.grid.Found);
{ let J = 0;
for (; (J < this.grid.Found); (J = (J + 1 | 0))) { $put(this.mates, (Math.imul(j, 6) + J | 0), this.grid.get_Item(J));
}}
}
}
{ let j = 0;
for (; (j < x); (j = (j + 1 | 0))) { let au = $at(b, j).$copy();
let bs = $at(ba, j).$copy();
let bt = Vector3_get_zero();
let bu = Vector3_get_zero();
let bv = Vector3_get_zero();
let bw = 0;
let aU = $at(this.mateCount, j);
{ let J = 0;
for (; (J < aU); (J = (J + 1 | 0))) { let aS = $at(this.mates, (Math.imul(j, 6) + J | 0));
(bt = Vector3_op_Addition(bt, $at(b, aS)));
(bu = Vector3_op_Addition(bu, $at(ba, aS)));
(bw = ($7 = $at(this.wasFear, aS), ((bw > $7) ? bw : $7)));
let bx = Vector3_op_Subtraction(au, $at(b, aS).$copy());
let o = $f(Math.sqrt($f($f($f(bx.x * bx.x) + $f(bx.y * bx.y)) + $f(bx.z * bx.z))));
if (((o < bl) && (o > 9.999999747378752E-05))) { bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(bx, $f($f($f(bl - o) / $f(bl * o)) * 2.5))));
}}
}
if ((aU > 0)) { bv.$set(Vector3_op_Addition(bv, Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(Vector3_op_Division(bu, $f(aU)), bs.$copy()), bn), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(Vector3_op_Division(bt, $f(aU)), au), bo))));
}let by = Vector3_op_Subtraction(ak, au);
bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(by, $f(0.25 * ($8 = $f($f($f(Math.sqrt($f($f($f(by.x * by.x) + $f(by.y * by.y)) + $f(by.z * by.z)))) / bm) - 0.5), (($8 > 0) ? $8 : 0))))));
bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(bi, au), $f(3 * this.Alarm))));
if ((au.y < bq)) { (bv.y = $f(bv.y + $f($f($f(bq - au.y) * 1.2000000476837158) * this.Alarm)));
}let bz = $f(Math.sqrt($f($f($f(bs.x * bs.x) + $f(bs.y * bs.y)) + $f(bs.z * bs.z))));
if ((bz > 0.0010000000474974513)) { bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(bs.$copy(), $f($f($f(bp - bz) / bz) * 1))));
}let bA = 0;
for (let bk of bd) { { Schooling_Flee(au, bk, 5.5, bv, { get v() { return bA; }, set v($q) { (bA = $q); } });
}}
if (be) { Schooling_Flee(au, bf, 3, bv, { get v() { return bA; }, set v($q) { (bA = $q); } });
}let bB = ($9 = $f(bw * 0.800000011920929), ((bA > $9) ? bA : $9));
$put(this.fear, j, bB);
if (((bB > bA) && (bz > 0.0010000000474974513))) { bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(bs.$copy(), $f($f(bB * 4) / bz))));
}bs.$set(Vector3_op_Addition(bs, Vector3_op_Multiply_Vector3_Single(bv.$copy(), $f(bg * $f(1.600000023841858 + $f($f(6 - 1.600000023841858) * Mathf_Clamp01(bB)))))));
if ((au.y > aa)) { (bs.y = $f(bs.y - $f($f($f($f(au.y - aa) * 8) * bg) + $f(0.5 * bg))));
}if ((au.y < bh)) { (bs.y = $f(bs.y + $f($f($f($f(bh - au.y) * 8) * bg) + $f(0.5 * bg))));
}(bs.y = $f(bs.y * $f(1 - $f(1.5 * bg))));
(bz = $f(Math.sqrt($f($f($f(bs.x * bs.x) + $f(bs.y * bs.y)) + $f(bs.z * bs.z)))));
let bC = ($10 = $f(this.kind.cruise * 1.600000023841858), $f($10 + $f($f(this.kind.burst - $10) * Mathf_Clamp01(bB))));
if ((bz > bC)) { bs.$set(Vector3_op_Multiply_Vector3_Single(bs, $f(1 + $f($f($f(bC / bz) - 1) * Mathf_Clamp01(br)))));
}if ((bz < $f(this.kind.cruise * 0.5))) { bs.$set(Vector3_op_Addition(bs, Vector3_op_Multiply_Vector3_Single(((bz > 0.0010000000474974513) ? Vector3_op_Division(bs.$copy(), bz) : Vector3_get_forward()), $f(this.kind.cruise * bg))));
}let z = Vector3_op_Addition(au, Vector3_op_Multiply_Vector3_Single(bs.$copy(), bg));
Schooling_KeepInWater(z, bs, bb, bc);
$at(ba, j).$set($copy(bs.$copy()));
$at(b, j).$set($copy(z.$copy()));
}
}
}
}
}
class Shoal {
constructor() { this.bait = null; this.bed = 0; this.every = 0; this.home = new Vector3(); this.kind = null; this.range = 0; this.runsTo = 1; this.seed = 0; this.strikeFor = 0; }
Beyond(r, bD) { let $1; { let q = Vector3_op_Addition(bD, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(bD, r).normalized, 9));
if ((this.bait != null)) { (q.y = ($1 = q.y, (($1 < (-0.6000000238418579)) ? $1 : (-0.6000000238418579))));
}return q;
}
}
Lurk(ai) { { return new Vector3().$new_Single_Single_Single($f(this.home.x + $f($f(this.range * 0.3499999940395355) * $f(Math.sin(ai)))), this.home.y, $f(this.home.z + $f($f(this.range * 0.3499999940395355) * $f(Math.cos(ai)))));
}
}
Middle(bE) { let $1, $2, $3, $4; { let k = $f(Seeded_Shoal(this.seed, 1, 0) * 6.28000020980835);
let m = $f(Seeded_Shoal(this.seed, 2, 0) * 6.28000020980835);
let as_ = $f($f($f(((bE / ($1 = $f(70 + $f(50 * Seeded_Shoal(this.seed, 3, 0))), $2 = $f($f(12 * this.range) / this.kind.cruise), (($1 > $2) ? $1 : $2))) % 1)) * 3.1415927410125732) * 2);
let bF = ($3 = $f((-this.home.y) + $f($f(0.3499999940395355 * Math.abs(this.home.y)) * $f(Math.sin($f($f(as_ * 3) + k))))), $4 = $f((-this.bed) - 0.5), (($3 < $4) ? $3 : $4));
return new Vector3().$new_Single_Single_Single($f(this.home.x + $f($f(this.range * 0.75) * $f(Math.sin($f(as_ + k))))), (-((bF > 0.6000000238418579) ? bF : 0.6000000238418579)), $f(this.home.z + $f($f(this.range * 0.6200000047683716) * $f(Math.sin($f($f(as_ * 2) + m))))));
}
}
PackMiddle(bE, bj) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { let bG, bD; let k = $f(Seeded_Shoal(this.seed, 4, 0) * 6.28000020980835);
let bH = $f(55 + $f(35 * Seeded_Shoal(this.seed, 5, 0)));
let bI = this.Lurk($f($f($f($f(((bE / bH) % 1)) * 3.1415927410125732) * 2) + k));
if (!($3 = this.Striking(bE, bj, ($1 = { v: null }), ($2 = { v: null })), (bG = $1.v), (bD = $2.v), $3)) { return bI;
}let bJ = this.Beyond(bI, bD.Middle(bE));
if ((this.runsTo < 1)) { (bJ = Vector3_Lerp(bI, bJ, this.runsTo));
}return ((bG < 0.5) ? Vector3_Lerp(bI, bJ, ($4 = $f(bG / 0.5), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))) : Vector3_Lerp(bJ, bI, ($7 = $f($f(bG - 0.5) / 0.5), $8 = Mathf_Clamp01($7), $9 = $f($f($f($f((-2) * $8) * $8) * $8) + $f($f(3 * $8) * $8)), $f($f(1 * $9) + $f(0 * $f(1 - $9))))));
}
}
get Round() { let $1, $2; { return ($1 = $f(70 + $f(50 * Seeded_Shoal(this.seed, 3, 0))), $2 = $f($f(12 * this.range) / this.kind.cruise), (($1 > $2) ? $1 : $2));
}
}
Striking(bE, bj, bG, bD) { let $1; { (bG.v = 0);
(bD.v = null);
if ((!this.kind.hunter || (this.every <= 0))) { return false;
}let bK = 30;
if ((this.bait != null)) { (bD.v = this.bait);
} else { for (let bL of bj) { { if (bL.kind.hunter) { continue;
}let o = ($1 = Vector3_op_Subtraction(bL.home, this.home), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))));
if ((o < bK)) { (bK = o);
(bD.v = bL);
}
}
}
}if ((bD.v == null)) { return false;
}let bM = ((bE + $f(Seeded_Shoal(this.seed, 9, 0) * this.every)) % this.every);
if ((bM > this.strikeFor)) { return false;
}(bG.v = $f((bM / this.strikeFor)));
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
High(at) { { let I = Vector2_op_Multiply_Vector2_Single(at, 1.2999999523162842);
return $f($f($f($f(this.here + Vector2_Dot(at, this.slope)) + $f($f(this.bend.x * I.x) * I.x)) + $f($f(this.bend.y * I.y) * I.y)) + $f($f(this.bend.z * I.x) * I.y));
}
}
}
class Color {
constructor() { this.a = 0; this.b = 0; this.g = 0; this.r = 0; }
$copy() { const o = new Color(); o.a = this.a; o.b = this.b; o.g = this.g; o.r = this.r; return o; }
$set(o) { this.a = o.a; this.b = o.b; this.g = o.g; this.r = o.r; }
$new_Single_Single_Single(l, bN, m) { { (this.r = l);
(this.g = bN);
(this.b = m);
(this.a = 1);
}
return this; }
$new_Single_Single_Single_Single(l, bN, m, k) { { (this.r = l);
(this.g = bN);
(this.b = m);
(this.a = k);
}
return this; }
}
class Vector2 {
constructor() { this.x = 0; this.y = 0; }
$copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
$set(o) { this.x = o.x; this.y = o.y; }
$new(aO, aM) { { (this.x = aO);
(this.y = aM);
}
return this; }
}
class Vector3 {
constructor() { this.x = 0; this.y = 0; this.z = 0; }
$copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
$set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
$new_Single_Single_Single(aO, aM, aL) { { (this.x = aO);
(this.y = aM);
(this.z = aL);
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
$new(aO, aM, aL, bO) { { (this.x = aO);
(this.y = aM);
(this.z = aL);
(this.w = bO);
}
return this; }
}
class WhaleRoads {
constructor() { }
}
function ReefPalette_Coral(bP) { let $1, $2; { return $at(ReefPalette_Corals, ($1 = $i($f(bP * $f(ReefPalette_Corals.length))), $2 = (ReefPalette_Corals.length - 1 | 0), (($1 < $2) ? $1 : $2)));
}
}
function ReefPalette_Fan(bP) { let $1, $2; { return $at(ReefPalette_Fans, ($1 = $i($f(bP * $f(ReefPalette_Fans.length))), $2 = (ReefPalette_Fans.length - 1 | 0), (($1 < $2) ? $1 : $2)));
}
}
function ReefShape_CoralInLife(bP) { { return ReefPalette_Coral(bP);
}
}
function ReefShape_FootInLife(bQ) { { return (bQ ? ReefPalette_HeadRock : ReefPalette_ReefRock);
}
}
function ReefShape_GreenInLife(bR) { { return (bR ? ReefPalette_Weed : ReefPalette_Grass);
}
}
function SailorDeeds_DivedBack(bS, bT, bU) { { return Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(bS, $f(1 - $f(Math.cos($f(bT * 0.01745329238474369))))), Mathf_Clamp01(bU));
}
}
function SailorDeeds_RoofPush(bV) { { return $f(0.4000000059604645 - bV);
}
}
function SailorDeeds_SwimmingY(bW, bX, bY, bZ) { { return $f($f($f(bW + bX) - bY) - bZ);
}
}
function SailorSums_Breathed(ca, bY, bg, cb) { { return Mathf_Clamp01($f(ca + ((bY > 0.05000000074505806) ? $f((-bg) / cb) : $f(bg / 3))));
}
}
function SailorSums_Floated(bW, cc, bg, cd, bX) { let $1; { (bW = $f(bW + $f($f(cc - bW) * Mathf_Clamp01($f(1 - $f(Math.exp($f((-bg) / $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612) * Mathf_Clamp01(cd)))))))))));
return ($1 = $f($f(cc - bX) + 0.05000000074505806), ((bW > $1) ? bW : $1));
}
}
function SailorSums_Stroked(bY, ce, bg) { { return $f($f(((bY > 0) ? 0.5 : 0.3499999940395355) * $f(1 - ce)) * bg);
}
}
function SailorSums_SwimDown(bT, cf, cg, bY, ca, ch, ci = 0.30000001192092896, cj = 0.30000001192092896) { { let ck = $f($f($f(Math.sin($f(bT * 0.01745329238474369))) * cf) * cg);
if (((bY <= 0) && (bT < 25))) { (ck = 0);
}if ((ca <= 0)) { (ck = (-1.600000023841858));
} else { if ((bY > 0)) { (ck = $f(ck - ((ck > 0) ? cj : ci)));
}}if (ch) { (ck = 1.2000000476837158);
}return ck;
}
}
function SailorSums_UnderAtMost(cl, cm) { let $1, $2; { return ($2 = ($1 = $f(cm - 0.699999988079071), ((0 > $1) ? 0 : $1)), ((cl < $2) ? cl : $2));
}
}
function Schooling_Flee(au, r, cn, bv, co) { let $1; { let bx = Vector3_op_Subtraction(au, r);
let o = $f(Math.sqrt($f($f($f(bx.x * bx.x) + $f(bx.y * bx.y)) + $f(bx.z * bx.z))));
if (((o >= cn) || (o < 9.999999747378752E-05))) { return;
}let bj = $f(1 - $f(o / cn));
bv.$set(Vector3_op_Addition(bv, Vector3_op_Multiply_Vector3_Single(bx, $f($f(bj * 9) / o))));
(co.v = ($1 = co.v, (($1 > bj) ? $1 : bj)));
}
}
function Schooling_KeepInWater(b, ba, bb, bc) { let $1, $2; { let cp = $f($f(bc + 0.4000000059604645) - 0.20000000298023224);
let cq = $f($f(bb - 0.44999998807907104) + 0.20000000298023224);
if ((b.y < cp)) { (b.y = cp);
(ba.y = ($1 = ba.y, (($1 > 0) ? $1 : 0)));
}
if ((b.y > cq)) { (b.y = cq);
(ba.y = ($2 = ba.y, (($2 < 0) ? $2 : 0)));
}
}
}
function Seeded_Fraction(bk) { { return $f($f((((bk & 16777215) >>> 0) | 0)) / 16777216);
}
}
function Seeded_Shoal(a, j, J) { { { let bk = (((Math.imul((a >>> 0), 374761393) >>> 0) + (Math.imul((j >>> 0), 668265263) >>> 0) >>> 0) + (Math.imul((J >>> 0), 2246822519) >>> 0) >>> 0);
(bk = (Math.imul(((bk ^ (bk >>> 13)) >>> 0), 1274126177) >>> 0));
(bk = ((bk ^ (bk >>> 16)) >>> 0));
return Seeded_Fraction(bk);
}
}
}
function UnderSurge_Carries(cr, cs, bh) { let $1, $2; { let ct = ($1 = $f(cs * bh), (($1 > 0.009999999776482582) ? $1 : 0.009999999776482582));
return ((ct > 12) ? 0 : $f(cr * ($2 = $f(1 / $f(0.5 * $f($f(Math.exp(ct)) - $f(Math.exp((-ct)))))), (($2 < 4) ? $2 : 4))));
}
}
function UnderSurge_Pick(bu, cu, aU, cv, bh, cw) { let $1, $2, $3; { { let J = 0;
for (; (J < 3); (J = (J + 1 | 0))) { $put(cw, J, Vector4_get_zero());
}}
{ let j = 0;
for (; (j < aU); (j = (j + 1 | 0))) { let cs = $at(bu, j).z;
let cx = ($2 = ($1 = $f(cs * bh), (($1 > 0.009999999776482582) ? $1 : 0.009999999776482582)), (($2 > 12) ? 0 : $f($at(bu, j).w * ($3 = $f(1 / $f(0.5 * $f($f(Math.exp($2)) - $f(Math.exp((-$2)))))), (($3 < 4) ? $3 : 4)))));
let b = 3;
{ while ((((b > 0) && (cx > $at(cw, (b - 1 | 0)).w)))) { (b = (b - 1 | 0));
}}
if ((b === 3)) { continue;
}{ let J = 2;
for (; (J > b); (J = (J - 1 | 0))) { $put(cw, J, $at(cw, (J - 1 | 0)));
}}
let v = $f($f(cs * $f($f($at(bu, j).x * cv.x) + $f($at(bu, j).y * cv.y))) - $at(cu, j).y);
$put(cw, b, new Vector4().$new($f($at(bu, j).x * cs), $f($at(bu, j).y * cs), Mathf_Clamp_Single_Single_Single($f(v - $f($f(Math.floor($f(v / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465), cx));
}
}
}
}
function UnderSurge_Sinh(aO) { { return $f(0.5 * $f($f(Math.exp(aO)) - $f(Math.exp((-aO)))));
}
}
function UnderwaterClear_Bed(bF) { { const cy = (at) => { { return Mathf_Clamp_Single_Single_Single(bF(at), 0, 100);
}
};
let cz = cy(Vector2_get_zero());
let cA = 7;
let cB = $f(cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), cA)) + cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), 14)));
let cC = $f(cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), cA)) + cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), 14)));
let cD = $f(cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), cA)) + cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), 14)));
let cE = $f(cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), cA)) + cy(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), 14)));
return new Vector3().$new_Single_Single_Single($f($f($f($f($f($f(cz * 4) + cB) + cC) + cD) + cE) / 12), $f($f(cB - cC) / 42), $f($f(cD - cE) / 42));
}
}
function UnderwaterClear_Larger(cF) { let $1, $2, $3; { return $f(0.12999999523162842 * ($1 = Mathf_Clamp01($f(cF * 4)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function UnderwaterClear_Round(cG, cH) { let $1; { let cz = cG(Vector2_get_zero());
let cB = cG(Vector2_op_Multiply_Vector2_Single(Vector2_get_right(), 0.5));
let cC = cG(Vector2_op_Multiply_Vector2_Single(Vector2_get_left(), 0.5));
let cD = cG(Vector2_op_Multiply_Vector2_Single(Vector2_get_up(), 0.5));
let cE = cG(Vector2_op_Multiply_Vector2_Single(Vector2_get_down(), 0.5));
let cI = cG(Vector2_op_Multiply_Vector2_Single(Vector2_get_one(), 0.5));
let cJ = Vector2_op_Division_Vector2_Single(new Vector2().$new($f(cB - cC), $f(cD - cE)), 1);
let cK = 0.25;
let aO = $f($f($f(cB + cC) - $f(2 * cz)) / $f(2 * cK));
let aM = $f($f($f(cD + cE) - $f(2 * cz)) / $f(2 * cK));
let A = $f($f($f($f($f(cI - cz) / cK) - $f($f(cJ.x + cJ.y) / 0.5)) - aO) - aM);
return ($1 = new UnderwaterClear_Water(), ($1.here = cz), ($1.depth = $f(cz - cH)), ($1.slope = cJ), ($1.bend = new Vector3().$new_Single_Single_Single(aO, aM, A)), $1);
}
}
function UnderwaterClear_Seen(cc, cf, cL, aP, cM, cN) { let $1, $2; { let cO = 3.4028234663852886E+38;
let ay = (-3.4028234663852886E+38);
{ let h = (-1);
for (; (h <= 1); (h = (h + 1 | 0))) { { let j = (-1);
for (; (j <= 1); (j = (j + 1 | 0))) { let cP = Vector3_op_Multiply_Vector3_Single(Vector3_op_Addition(Vector3_op_Addition(cf, Vector3_op_Multiply_Vector3_Single(cL, $f($f($f(j) * cM) * cN))), Vector3_op_Multiply_Vector3_Single(aP, $f($f(h) * cM))), 0.20000000298023224);
let cQ = $f($f($f(cc.High(new Vector2().$new(cP.x, cP.z)) - cc.here) + cc.depth) - cP.y);
(cO = ((cO < cQ) ? cO : cQ));
(ay = ((ay > cQ) ? ay : cQ));
}
}
}}
return ($1 = new UnderwaterClear_Line(), ($1.side = ((cO > 0.012000000104308128) ? 1 : ((ay < (-0.012000000104308128)) ? 0 : 2))), ($1.overShare = Mathf_Clamp01($f((-cO) / ($2 = $f(ay - cO), (($2 > 9.999999747378752E-05) ? $2 : 9.999999747378752E-05))))), $1);
}
}
function UnderwaterClear_SunThrough(cR, cS) { let $1, $2, $3; { return $f(Mathf_Clamp01(cR) * ($1 = ((0 !== 0.05999999865889549) ? Mathf_Clamp01($f($f(cS - 0) / $f(0.05999999865889549 - 0))) : 0), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function Color_Lerp(k, m, as_) { { (as_ = Mathf_Clamp01(as_));
return new Color().$new_Single_Single_Single_Single($f(k.r + $f($f(m.r - k.r) * as_)), $f(k.g + $f($f(m.g - k.g) * as_)), $f(k.b + $f($f(m.b - k.b) * as_)), $f(k.a + $f($f(m.a - k.a) * as_)));
}
}
function Color_op_Multiply_Color_Single(k, m) { { return new Color().$new_Single_Single_Single_Single($f(k.r * m), $f(k.g * m), $f(k.b * m), $f(k.a * m));
}
}
function Mathf_Abs_Single(K) { { return Math.abs(K);
}
}
function Mathf_Atan2(aM, aO) { { return $f(Math.atan2(aM, aO));
}
}
function Mathf_Clamp_Single_Single_Single(cT, cU, cV) { { if ((cT < cU)) { (cT = cU);
} else { if ((cT > cV)) { (cT = cV);
}}return cT;
}
}
function Mathf_Clamp01(cT) { { if ((cT < 0)) { return 0;
}if ((cT > 1)) { return 1;
}return cT;
}
}
function Mathf_Cos(K) { { return $f(Math.cos(K));
}
}
function Mathf_Exp(cW) { { return $f(Math.exp(cW));
}
}
function Mathf_Floor(K) { { return $f(Math.floor(K));
}
}
function Mathf_FloorToInt(K) { { return $i(Math.floor(K));
}
}
function Mathf_InverseLerp(k, m, cT) { { return ((k !== m) ? Mathf_Clamp01($f($f(cT - k) / $f(m - k))) : 0);
}
}
function Mathf_Lerp(k, m, as_) { { return $f(k + $f($f(m - k) * Mathf_Clamp01(as_)));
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
function Mathf_MoveTowards(cX, cY, cZ) { { return ((Math.abs($f(cY - cX)) <= cZ) ? cY : $f(cX + $f((($f(cY - cX) >= 0) ? 1 : (-1)) * cZ)));
}
}
function Mathf_Repeat(as_, t) { { return Mathf_Clamp_Single_Single_Single($f(as_ - $f($f(Math.floor($f(as_ / t))) * t)), 0, t);
}
}
function Mathf_RoundToInt(K) { { return $i($round(K));
}
}
function Mathf_Sign(K) { { return ((K >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(K) { { return $f(Math.sin(K));
}
}
function Mathf_SmoothStep(r, q, as_) { { (as_ = Mathf_Clamp01(as_));
(as_ = $f($f($f($f((-2) * as_) * as_) * as_) + $f($f(3 * as_) * as_)));
return $f($f(q * as_) + $f(r * $f(1 - as_)));
}
}
function Mathf_Sqrt(K) { { return $f(Math.sqrt(K));
}
}
function Vector2_Dot(da, db) { { return $f($f(da.x * db.x) + $f(da.y * db.y));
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
function Vector3_Cross(da, db) { { return new Vector3().$new_Single_Single_Single($f($f(da.y * db.z) - $f(da.z * db.y)), $f($f(da.z * db.x) - $f(da.x * db.z)), $f($f(da.x * db.y) - $f(da.y * db.x)));
}
}
function Vector3_Lerp(k, m, as_) { { (as_ = Mathf_Clamp01(as_));
return new Vector3().$new_Single_Single_Single($f(k.x + $f($f(m.x - k.x) * as_)), $f(k.y + $f($f(m.y - k.y) * as_)), $f(k.z + $f($f(m.z - k.z) * as_)));
}
}
function Vector3_Magnitude(dc) { { return $f(Math.sqrt($f($f($f(dc.x * dc.x) + $f(dc.y * dc.y)) + $f(dc.z * dc.z))));
}
}
function Vector3_Max(da, db) { let $1, $2, $3, $4, $5, $6; { return new Vector3().$new_Single_Single_Single(($1 = da.x, $2 = db.x, (($1 > $2) ? $1 : $2)), ($3 = da.y, $4 = db.y, (($3 > $4) ? $3 : $4)), ($5 = da.z, $6 = db.z, (($5 > $6) ? $5 : $6)));
}
}
function Vector3_Min(da, db) { let $1, $2, $3, $4, $5, $6; { return new Vector3().$new_Single_Single_Single(($1 = da.x, $2 = db.x, (($1 < $2) ? $1 : $2)), ($3 = da.y, $4 = db.y, (($3 < $4) ? $3 : $4)), ($5 = da.z, $6 = db.z, (($5 < $6) ? $5 : $6)));
}
}
function Vector3_Normalize_Vector3(cT) { { let dd = Vector3_Magnitude(cT);
return ((dd > 9.999999747378752E-06) ? Vector3_op_Division(cT, dd) : Vector3_get_zero());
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
function WaterlinePlan_Crossed(de, df) { { return ((de > 0) !== (df > 0));
}
}
function WaterlinePlan_Depth(dg, dh) { { return (dh ? ((dg < (-0.44999998807907104)) ? dg : (-0.44999998807907104)) : dg);
}
}
function WaterlinePlan_Drops(di) { { return Mathf_Clamp01($f(1 - $f(di / 1.600000023841858)));
}
}
function WaterlinePlan_Shown(cm, di) { { return ((Math.abs(cm) < 0.44999998807907104) || (di < 1.600000023841858));
}
}
function WaterlinePlan_Slope(cz, cB, cD) { { return new Vector2().$new($f($f(cB - cz) / 0.5), $f($f(cD - cz) / 0.5));
}
}
function WhaleRound_Behind(as_) { { return WhaleRound_Read(WhaleRound_behind, as_);
}
}
function WhaleRound_Breath(as_) { { return WhaleRound_Read(WhaleRound_breath, as_);
}
}
function WhaleRound_Full(as_) { let $1, $2, $3, $4, $5, $6; { let dj = 1;
for (let m of WhaleRound_Breaths) { { let o = $f(as_ - m);
if (((o < 0) || (o > 2.3999998569488525))) { continue;
}(dj = ((o < 1.149999976158142) ? $f(1 - ($1 = $f(o / 1.149999976158142), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))) : ($4 = $f($f($f(o - 1.149999976158142) - 0.10000000149011612) / 0.949999988079071), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))));
}
}
return dj;
}
}
function WhaleRound_Height(as_) { { return WhaleRound_Read(WhaleRound_height, as_);
}
}
function WhaleRound_Pitch(as_) { { return WhaleRound_Read(WhaleRound_pitch, as_);
}
}
function WhaleRound_Read(r, as_) { let $1, $2, $3; { (as_ = $f(Mathf_Clamp_Single_Single_Single($f(as_ - $f($f(Math.floor($f(as_ / 190))) * 190)), 0, 190) / 0.10000000149011612));
let j = ($1 = $i(as_), $2 = (r.length - 2 | 0), (($1 < $2) ? $1 : $2));
return ($3 = $at(r, j), $f($3 + $f($f($at(r, (j + 1 | 0)) - $3) * Mathf_Clamp01($f(as_ - $f(j))))));
}
}
function WhaleRound_Shallow(as_) { let $1, $2, $3, $4, $5, $6; { let ay = 0;
for (let m of WhaleRound_Breaths) { { let o = $f(as_ - m);
let bL = ((o < (-1.600000023841858)) ? $f(1 - ($1 = $f($f((-1.600000023841858) - o) / 8), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))) : ((o < 1.600000023841858) ? 1 : $f(1 - ($4 = $f($f(o - 1.600000023841858) / 8), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))));
(ay = ((ay > bL) ? ay : bL));
}
}
return $f((-5.400000095367432) + $f($f((-0.5) - (-5.400000095367432)) * Mathf_Clamp01(ay)));
}
}
let $1; let FishKind_Bait = ($1 = new FishKind(), ($1.name = "baitfish"), ($1.length = 0.14000000059604645), ($1.count = 90), ($1.apart = 0.30000001192092896), ($1.cruise = 0.8999999761581421), ($1.burst = 4.5), ($1.streams = true), ($1.align = 1.5), ($1.back = new Color().$new_Single_Single_Single(0.1599999964237213, 0.30000001192092896, 0.36000001430511475)), ($1.belly = new Color().$new_Single_Single_Single(0.8199999928474426, 0.8799999952316284, 0.8999999761581421)), $1);
let $2; let FishKind_Reef = ($2 = new FishKind(), ($2.name = "reef fish"), ($2.length = 0.2199999988079071), ($2.count = 36), ($2.apart = 0.550000011920929), ($2.cruise = 0.5), ($2.burst = 3.200000047683716), ($2.streams = true), ($2.align = 0.699999988079071), ($2.back = new Color().$new_Single_Single_Single(0.75, 0.6000000238418579, 0.11999999731779099)), ($2.belly = new Color().$new_Single_Single_Single(0.949999988079071, 0.8999999761581421, 0.6000000238418579)), $2);
let $3; let FishKind_Damsel = ($3 = new FishKind(), ($3.name = "damselfish"), ($3.length = 0.09000000357627869), ($3.count = 16), ($3.apart = 0.2199999988079071), ($3.cruise = 0.3499999940395355), ($3.burst = 2.5999999046325684), ($3.back = new Color().$new_Single_Single_Single(0.10000000149011612, 0.3499999940395355, 0.8500000238418579)), ($3.belly = new Color().$new_Single_Single_Single(0.44999998807907104, 0.75, 0.949999988079071)), $3);
let $4; let FishKind_Parrot = ($4 = new FishKind(), ($4.name = "parrotfish"), ($4.length = 0.41999998688697815), ($4.count = 5), ($4.apart = 1.100000023841858), ($4.cruise = 0.44999998807907104), ($4.burst = 3), ($4.streams = true), ($4.align = 0.30000001192092896), ($4.back = new Color().$new_Single_Single_Single(0.10000000149011612, 0.550000011920929, 0.5)), ($4.belly = new Color().$new_Single_Single_Single(0.8500000238418579, 0.550000011920929, 0.6000000238418579)), $4);
let $5; let FishKind_Jack = ($5 = new FishKind(), ($5.name = "jack"), ($5.hunter = true), ($5.length = 0.800000011920929), ($5.count = 4), ($5.apart = 1.600000023841858), ($5.cruise = 1.399999976158142), ($5.burst = 7), ($5.back = new Color().$new_Single_Single_Single(0.20000000298023224, 0.25999999046325684, 0.30000001192092896)), ($5.belly = new Color().$new_Single_Single_Single(0.699999988079071, 0.7400000095367432, 0.7200000286102295)), $5);
let $6; let FishKind_Shark = ($6 = new FishKind(), ($6.name = "shark"), ($6.hunter = true), ($6.length = 2.4000000953674316), ($6.count = 1), ($6.apart = 4), ($6.cruise = 1.100000023841858), ($6.burst = 6), ($6.back = new Color().$new_Single_Single_Single(0.27000001072883606, 0.30000001192092896, 0.3199999928474426)), ($6.belly = new Color().$new_Single_Single_Single(0.7799999713897705, 0.800000011920929, 0.800000011920929)), $6);
let FishKind_All = [FishKind_Bait, FishKind_Reef, FishKind_Damsel, FishKind_Parrot, FishKind_Jack, FishKind_Shark];
let ReefPalette_Corals = [new Color().$new_Single_Single_Single(0.17000000178813934, 0.10000000149011612, 0.041999999433755875), new Color().$new_Single_Single_Single(0.3100000023841858, 0.1899999976158142, 0.05999999865889549), new Color().$new_Single_Single_Single(0.12999999523162842, 0.13500000536441803, 0.05000000074505806), new Color().$new_Single_Single_Single(0.17000000178813934, 0.11500000208616257, 0.18000000715255737), new Color().$new_Single_Single_Single(0.2199999988079071, 0.20000000298023224, 0.10000000149011612), new Color().$new_Single_Single_Single(0.25, 0.10999999940395355, 0.07000000029802322)];
let ReefPalette_Fans = [new Color().$new_Single_Single_Single(0.4399999976158142, 0.05000000074505806, 0.05000000074505806), new Color().$new_Single_Single_Single(0.36000001430511475, 0.07500000298023224, 0.12999999523162842), new Color().$new_Single_Single_Single(0.4399999976158142, 0.20000000298023224, 0.04500000178813934)];
let ReefPalette_Rim = new Color().$new_Single_Single_Single(0.46000000834465027, 0.4000000059604645, 0.30000001192092896);
let ReefPalette_Brain = new Color().$new_Single_Single_Single(0.17000000178813934, 0.15000000596046448, 0.05999999865889549);
let ReefPalette_HeadRock = new Color().$new_Single_Single_Single(0.13500000536441803, 0.11500000208616257, 0.08500000089406967);
let ReefPalette_ReefRock = new Color().$new_Single_Single_Single(0.17000000178813934, 0.11500000208616257, 0.08500000089406967);
let ReefPalette_Grass = new Color().$new_Single_Single_Single(0.05000000074505806, 0.10000000149011612, 0.029999999329447746);
let ReefPalette_Weed = new Color().$new_Single_Single_Single(0.07999999821186066, 0.08500000089406967, 0.02500000037252903);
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
let dk = $i($round(905));
let bb = $i($round(1210));
let dl = $i($round(1580));
{ let j = 0;
for (; (j <= (dk + 1 | 0)); (j = (j + 1 | 0))) { $put(WhaleRound_height, j, WhaleRound_Shallow($f($f(j) * 0.10000000149011612)));
}}
{ let j = 0;
for (; (j <= dk); (j = (j + 1 | 0))) { $put(WhaleRound_pitch, j, $f($f(Math.atan2($f($at(WhaleRound_height, (j + 1 | 0)) - $at(WhaleRound_height, ($7 = (j - 1 | 0), (($7 > 0) ? $7 : 0)))), $f(0.20000000298023224 * ((j > 0) ? 2 : 1)))) * 57.295780181884766));
}}
let r = $at(WhaleRound_pitch, dk);
{ let j = (dk + 1 | 0);
for (; (j <= bb); (j = (j + 1 | 0))) { let as_ = $f($f(j) * 0.10000000149011612);
$put(WhaleRound_pitch, j, ((as_ < 109) ? $f(r + $f($f((-76) - r) * Mathf_Clamp01(($8 = $f($f(as_ - 90.5) / 7.5), $9 = Mathf_Clamp01($8), $10 = $f($f($f($f((-2) * $9) * $9) * $9) + $f($f(3 * $9) * $9)), $f($f(1 * $10) + $f(0 * $f(1 - $10))))))) : $f((-76) + $f($f(0 - (-76)) * Mathf_Clamp01(($11 = $f($f(as_ - 109) / 12), $12 = Mathf_Clamp01($11), $13 = $f($f($f($f((-2) * $12) * $12) * $12) + $f($f(3 * $12) * $12)), $f($f(1 * $13) + $f(0 * $f(1 - $13)))))))));
let k = $f($at(WhaleRound_pitch, j) * 0.01745329238474369);
let dm = $f($f(0.25 + $f($f(2.700000047683716 - 0.25) * Mathf_Clamp01(($14 = $f($f(as_ - 98.5) / 5), $15 = Mathf_Clamp01($14), $16 = $f($f($f($f((-2) * $15) * $15) * $15) + $f($f(3 * $15) * $15)), $f($f(1 * $16) + $f(0 * $f(1 - $16))))))) * Mathf_Clamp01($f($f(121 - as_) / 6)));
let dn = $f(2 + $f($f(dm - 2) * Mathf_Clamp01(($17 = $f($f(as_ - 90.5) / 3), $18 = Mathf_Clamp01($17), $19 = $f($f($f($f((-2) * $18) * $18) * $18) + $f($f(3 * $18) * $18)), $f($f(1 * $19) + $f(0 * $f(1 - $19)))))));
$put(WhaleRound_height, j, $f($at(WhaleRound_height, (j - 1 | 0)) + $f($f(dn * $f(Math.sin(k))) * 0.10000000149011612)));
$put(WhaleRound_behind, j, $f($at(WhaleRound_behind, (j - 1 | 0)) + $f($f(2 - $f(((dn < 2) ? dn : 2) * $f(Math.cos(k)))) * 0.10000000149011612)));
}
}
{ let j = (bb + 1 | 0);
for (; (j <= x); (j = (j + 1 | 0))) { let as_ = $f($f(j) * 0.10000000149011612);
let do_ = WhaleRound_Shallow($f(as_ - 190));
$put(WhaleRound_height, j, ((as_ < 158) ? ($20 = $at(WhaleRound_height, bb), $f($20 + $f($f((-38) - $20) * Mathf_Clamp01(($21 = $f($f(as_ - 121) / 14), $22 = Mathf_Clamp01($21), $23 = $f($f($f($f((-2) * $22) * $22) * $22) + $f($f(3 * $22) * $22)), $f($f(1 * $23) + $f(0 * $f(1 - $23)))))))) : $f((-38) + $f($f(do_ - (-38)) * Mathf_Clamp01(($24 = $f($f(as_ - 158) / 32), $25 = Mathf_Clamp01($24), $26 = $f($f($f($f((-2) * $25) * $25) * $25) + $f($f(3 * $25) * $25)), $f($f(1 * $26) + $f(0 * $f(1 - $26)))))))));
$put(WhaleRound_behind, j, $f($at(WhaleRound_behind, bb) * $f(1 - ($27 = $f($f(as_ - 121) / 69), $28 = Mathf_Clamp01($27), $29 = $f($f($f($f((-2) * $28) * $28) * $28) + $f($f(3 * $28) * $28)), $f($f(1 * $29) + $f(0 * $f(1 - $29)))))));
}
}
{ let j = (bb + 1 | 0);
for (; (j < x); (j = (j + 1 | 0))) { $put(WhaleRound_pitch, j, $f($f(Math.atan2($f($at(WhaleRound_height, (j + 1 | 0)) - $at(WhaleRound_height, (j - 1 | 0))), 0.4000000059604645)) * 57.295780181884766));
}}
$put(WhaleRound_pitch, x, $at(WhaleRound_pitch, 0));
$put(WhaleRound_height, x, $at(WhaleRound_height, 0));
}
}
export const ReefShape$ = { RockSkin: 0, FineSkin: 3, FoldedSkin: 6.800000190734863, SwaysOut: 1, make: (...a) => new ReefShape().$new(...a), CoralInLife: ReefShape_CoralInLife, FootInLife: ReefShape_FootInLife, GreenInLife: ReefShape_GreenInLife, fresh: () => new ReefShape() };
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
