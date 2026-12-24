// The chair's rule, made from the game's HollowChair.cs by tools/hollow-page/make.mjs --chair and never changed here.
const $f = Math.fround;
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
class ChairForTwo {
  constructor() { this.goX = 0; this.goZ = 0; this.mine = 0; this.still = 0; this.stillToo = 0; this.sway = 0; this.theirs = 0; }
  Off() { let $1; { let a = $f(this.mine - this.theirs);
(a = $f(a - $f(Math.floor(a))));
return $f(($1 = $f(1 - a), ((a < $1) ? a : $1)) * 2);
}
}
  Step(b, c, d, e, f) { let $1, $2; { let g = ($1 = $f(Math.sqrt($f($f(c * c) + $f(d * d)))), ((1 < $1) ? 1 : $1));
let h = ($2 = $f(Math.sqrt($f($f(e * e) + $f(f * f)))), ((1 < $2) ? 1 : $2));
let i = $f(Math.sqrt($f($f($f(c - e) * $f(c - e)) + $f($f(d - f) * $f(d - f)))));
(this.still = ((g > 0.10000000149011612) ? 0 : $f(this.still + b)));
(this.stillToo = ((h > 0.10000000149011612) ? 0 : $f(this.stillToo + b)));
(this.mine = ((this.still > 0.2199999988079071) ? 0 : $f(this.mine + $f($f(g * 1.7999999523162842) * b))));
(this.theirs = ((this.stillToo > 0.2199999988079071) ? 0 : $f(this.theirs + $f($f(h * 1.7999999523162842) * b))));
(this.goX = $f($f($f(c + e) * 0.5) * 1.350000023841858));
(this.goZ = $f($f($f(d + f) * 0.5) * 1.350000023841858));
(this.sway = Mathf_Clamp01($f(this.sway + $f(b * $f($f($f(i * 1.100000023841858) + (((g > 0.10000000149011612) && (h > 0.10000000149011612)) ? $f(this.Off() * 1.100000023841858) : 0)) - 0.550000011920929)))));
return (this.sway >= 1);
}
}
}
class HollowChair {
  constructor() { this.atWall = false; this.basked = 0; this.borne = false; this.carried = false; this.counted = false; this.dark = 0; this.first = false; this.given = false; this.holds = false; this.idle = 0; this.judged = false; this.late = 0; this.mood = 0; this.moved = false; this.old = 0; this.oldX = 0; this.oldYaw = 0; this.oldZ = 0; this.seated = false; this.since = 0; this.times = 0; this.turned = 0; this.warm = 0; this.wasWarm = false; this.x = 0; this.yaw = 0; this.z = 0; }
  Borne(j, k, l) { { (this.borne = true);
(this.atWall = (this.first = (this.judged = (this.counted = (this.wasWarm = false)))));
(this.basked = (this.dark = 0));
(this.x = (this.oldX = j));
(this.z = (this.oldZ = k));
(this.yaw = (this.oldYaw = l));
}
}
  Does(m) { { (this.old = m);
(this.since = 0);
}
}
  Down(j, k, l) { { (this.carried = false);
(this.moved = true);
(this.holds = false);
(this.idle = 0);
(this.atWall = ($f(Math.sqrt($f($f($f(j - 26) * $f(j - 26)) + $f($f(k - 22.100000381469727) * $f(k - 22.100000381469727))))) < 2.0999999046325684));
(this.x = (this.atWall ? 26 : j));
(this.z = (this.atWall ? 22.100000381469727 : k));
(this.yaw = (this.atWall ? 3.6649999618530273 : l));
}
}
  Facing(n) { let $1; { return Mathf_Clamp01($f($f(2.0999999046325684 - ($1 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(n)), Math.abs($1))) / 0.6000000238418579));
}
}
  Gives(n) { let $1, $2; { return ((n > 12.399999618530273) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432));
}
}
  Goes(b, n) { let $1, $2; { if (this.carried) { this.Does(2);
return;
}
if (((n > 12.399999618530273) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432))) { if (this.Walks(b, $f($f(this.x - $f($f(Math.cos(this.yaw)) * 1.2000000476837158)) + $f($f(Math.sin(this.yaw)) * 0.15000000596046448)), $f($f(this.z + $f($f(Math.sin(this.yaw)) * 1.2000000476837158)) + $f($f(Math.cos(this.yaw)) * 0.15000000596046448)), 0.05000000074505806)) { this.Does(5);
}return;
}
let o = $f(Math.sin(this.yaw));
let p = $f(Math.cos(this.yaw));
let q = $f(this.oldX - this.x);
let r = $f(this.oldZ - this.z);
let s = $f($f(q * o) + $f(r * p));
let t = $f($f(q * p) - $f(r * o));
if (((s < 0.30000001192092896) && (Math.abs(t) < 0.6000000238418579))) { this.Walks(b, $f($f(this.x + $f($f(p * 0.800000011920929) * ((t < 0) ? (-1) : 1))) + $f(o * ((0 < s) ? 0 : s))), $f($f(this.z - $f($f(o * 0.800000011920929) * ((t < 0) ? (-1) : 1))) + $f(p * ((0 < s) ? 0 : s))), 0.019999999552965164);
} else { if ((s < 0.30000001192092896)) { this.Walks(b, $f($f(this.x + $f($f(p * 0.699999988079071) * ((t < 0) ? (-1) : 1))) + $f(o * 0.550000011920929)), $f($f(this.z - $f($f(o * 0.699999988079071) * ((t < 0) ? (-1) : 1))) + $f(p * 0.550000011920929)), 0.05000000074505806);
} else { if (this.Walks(b, $f(this.x + $f(o * 0.5)), $f(this.z + $f(p * 0.5)), 0.10000000149011612)) { this.Does(4);
}}}}
}
  $new(u, v, w) { { (this.x = (this.oldX = u));
(this.z = (this.oldZ = v));
(this.yaw = (this.oldYaw = w));
(this.old = 0);
(this.mood = 0);
(this.first = true);
(this.since = 10.699999809265137);
(this.turned = 1.2000000476837158);
}
return this; }
  LetDown() { { (this.borne = false);
this.Down(this.x, this.z, this.yaw);
(this.moved = false);
(this.turned = (this.since = 0));
(this.mood = 1);
}
}
  Light(n) { { return (((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, n) : 0);
}
}
  Lowers() { let $1, $2, $3; { let x = ($1 = $f(this.since / 1.7000000476837158), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, this.yaw) * ($3 = $f(x + 0.07999999821186066), ((1 < $3) ? 1 : $3)))));
(this.oldX = $f(this.x + $f($f($f(Math.sin(this.yaw)) * 0.5) * $f(1 - x))));
(this.oldZ = $f(this.z + $f($f($f(Math.cos(this.yaw)) * 0.5) * $f(1 - x))));
if ((this.since < 1.7000000476837158)) { return;
}this.Does(0);
(this.first = (this.moved = (this.wasWarm = (this.counted = (this.judged = false)))));
(this.turned = (this.basked = (this.dark = 0)));
(this.mood = 1);
}
}
  Rises(y, z) { let $1, $2, $3, $4; { let x = ($1 = $f(this.since / 2.4000000953674316), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
(this.oldX = $f(this.x + $f($f($f(Math.sin(this.yaw)) * 0.5) * x)));
(this.oldZ = $f(this.z + $f($f($f(Math.cos(this.yaw)) * 0.5) * x)));
(this.oldYaw = this.yaw);
if ((this.since < 2.4000000953674316)) { return;
}(this.holds = (($3 = this.oldX, $4 = this.oldZ, $f(Math.sqrt($f($f($f(y - $3) * $f(y - $3)) + $f($f(z - $4) * $f(z - $4)))))) < 2.0999999046325684));
this.Does(2);
}
}
  Shows(b, y, z) { let $1; { let A = $f(Math.atan2($f(y - this.oldX), $f(z - this.oldZ)));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, (this.seated ? $f(this.yaw + $f(HollowChair_Turn(this.yaw, A) * 0.550000011920929)) : A)) * ($1 = $f(b * 3), ((1 < $1) ? 1 : $1)))));
}
}
  Sits(b, n) { let $1, $2, $3, $4, $5; { (this.oldX = this.x);
(this.oldZ = this.z);
(this.oldYaw = this.yaw);
if (this.borne) { (this.mood = 1);
(this.warm = Mathf_Clamp01($f(this.warm + (((((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, n) : 0) > 0.5) ? $f(b * 0.8999999761581421) : $f((-b) * 0.550000011920929)))));
return;
}
if ((($f(n - 0.5) > 12.399999618530273) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432))) { this.Does(3);
return;
}
if ((this.turned < 1.2000000476837158)) { let B = HollowChair_Turn(this.yaw, HollowChair_SunYaw(n));
let C = $f($f(1.25 * b) / 1.2000000476837158);
if ((this.since > 0.4000000059604645)) { (this.turned = $f(this.turned + b));
if (((Math.abs(B) > 1.0499999523162842) && HollowChair_WillBeLit(this.x, 4.119999885559082, this.z, n))) { (this.yaw = $f(this.yaw + Mathf_Clamp_Single_Single_Single(B, (-C), C)));
}}
}
let D = (((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, n) : 0);
let E = $f(D * Mathf_Clamp01($f($f(2.0999999046325684 - ($3 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(n)), Math.abs($3))) / 0.6000000238418579)));
(this.warm = Mathf_Clamp01($f(this.warm + ((E > 0.5) ? $f(b * 0.8999999761581421) : $f((-b) * 0.550000011920929)))));
if ((E > 0.5)) { (this.basked = $f(this.basked + b));
(this.dark = 0);
(this.wasWarm = true);
(this.mood = 2);
if ((!this.counted && (this.basked > 3))) { (this.counted = true);
(this.times = (this.times + 1 | 0));
}
return;
}
(this.dark = $f(this.dark + b));
if (this.first) { (this.mood = 0);
} else { if (this.wasWarm) { (this.mood = ((this.dark < 1.600000023841858) ? 2 : 3));
} else { if (((this.turned < 1.2000000476837158) || (HollowChair_WillBeLit(this.x, 4.119999885559082, this.z, n) && (Mathf_Clamp01($f($f(2.0999999046325684 - ($4 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(n)), Math.abs($4))) / 0.6000000238418579)) > 0.5)))) { (this.mood = 1);
} else { if ((n < 20)) { if (!this.judged) { (this.mood = ((($5 = this.late, (this.late = ($5 + 1 | 0)), $5) === 0) ? 4 : 5));
}(this.judged = true);
if (((this.mood === 4) && (this.dark > 5))) { (this.mood = 3);
}}
 else { (this.mood = 5);
}}}}}
}
  Stands(b, y, z, F, n) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let G = ($1 = this.oldX, $2 = this.oldZ, $f(Math.sqrt($f($f($f(y - $1) * $f(y - $1)) + $f($f(z - $2) * $f(z - $2))))));
if (((!this.carried && (this.moved || ((n > 12.399999618530273) && (($3 = this.x, $4 = this.z, $f(Math.sqrt($f($f($f($3 - 26) * $f($3 - 26)) + $f($f($4 - 22.100000381469727) * $f($4 - 22.100000381469727)))))) < 6.400000095367432)))) && (($5 = this.x, $6 = this.z, $7 = this.oldX, $8 = this.oldZ, $f(Math.sqrt($f($f($f($5 - $7) * $f($5 - $7)) + $f($f($6 - $8) * $f($6 - $8)))))) < 9))) { this.Does(3);
return;
}
if ((this.holds && (G > 2.0999999046325684))) { (this.holds = false);
} else { if ((!this.holds && (G < 1.25))) { (this.holds = true);
}}let H = (!this.carried && (($9 = this.x, $10 = this.z, $f(Math.sqrt($f($f($f(y - $9) * $f(y - $9)) + $f($f(z - $10) * $f(z - $10)))))) > 2.5999999046325684));
(this.idle = ((this.holds && !H) ? 0 : $f(this.idle + b)));
if ((this.holds && !H)) { let I = $f($f(y + $f($f(Math.cos(F)) * 0.6200000047683716)) - $f($f(Math.sin(F)) * 0.11999999731779099));
let J = $f($f(z - $f($f(Math.sin(F)) * 0.6200000047683716)) - $f($f(Math.cos(F)) * 0.11999999731779099));
if (this.Walks(b, I, J, 0.2199999988079071)) { (this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, F) * ($11 = $f(b * 4), ((1 < $11) ? 1 : $11)))));
}}
 else { (this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, $f(Math.atan2($f((H ? this.x : y) - this.oldX), $f((H ? this.z : z) - this.oldZ)))) * ($12 = $f(b * 3), ((1 < $12) ? 1 : $12)))));
}if ((!this.carried && (this.idle > 14))) { (this.moved = true);
}}
}
  StandsUp() { { (this.seated = false);
}
}
  Step(b, y, z, F, n) { let $1; { (this.since = $f(this.since + b));
if (this.carried) { (this.x = $f(y + $f($f(Math.sin(F)) * 0.550000011920929)));
(this.z = $f(z + $f($f(Math.cos(F)) * 0.550000011920929)));
(this.yaw = $f(F + 3.1415927410125732));
}
if ((this.old === 0)) { this.Sits(b, n);
} else { if ((this.old === 1)) { this.Rises(y, z);
} else { if ((this.old === 2)) { this.Stands(b, y, z, F, n);
} else { if ((this.old === 3)) { this.Goes(b, n);
} else { if ((this.old === 4)) { this.Lowers();
} else { this.Shows(b, y, z);
}}}}}if ((this.old !== 0)) { (this.warm = ($1 = $f(this.warm - $f(b * 0.550000011920929)), ((0 > $1) ? 0 : $1)));
}}
}
  Takes(y, z, K) { { let L = this.Would(y, z, K);
if ((L === 1)) { (this.idle = 0);
if ((this.old === 0)) { this.Does(1);
} else { (this.holds = true);
}(this.moved = false);
}
 else { if ((L === 2)) { (this.carried = true);
(this.atWall = false);
if ((this.old === 3)) { this.Does(2);
}}
 else { if ((L === 3)) { this.Down($f(y + $f($f(Math.sin(K)) * 0.949999988079071)), $f(z + $f($f(Math.cos(K)) * 0.949999988079071)), $f(K + 3.1415927410125732));
} else { if ((L === 4)) { (this.seated = (this.given = true));
}}}}return L;
}
}
  Walks(b, j, k, M) { let $1, $2, $3, $4, $5; { let G = ($1 = this.oldX, $2 = this.oldZ, $f(Math.sqrt($f($f($f($1 - j) * $f($1 - j)) + $f($f($2 - k) * $f($2 - k))))));
if ((G <= M)) { return true;
}let N = ($3 = $f(G - M), $4 = $f(1.0499999523162842 * b), (($3 < $4) ? $3 : $4));
(this.oldX = $f(this.oldX + $f($f($f(j - this.oldX) / G) * N)));
(this.oldZ = $f(this.oldZ + $f($f($f(k - this.oldZ) / G) * N)));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, $f(Math.atan2($f(j - this.oldX), $f(k - this.oldZ)))) * ($5 = $f(b * 5), ((1 < $5) ? 1 : $5)))));
return ($f(G - N) <= $f(M + 0.0010000000474974513));
}
}
  Would(y, z, K) { let $1, $2, $3, $4, $5, $6; { if (this.seated) { return 0;
}if (this.carried) { return 3;
}let O = ((this.old === 5) ? 3.5 : 2.5);
let P = ($1 = this.x, $2 = this.z, $3 = $f(Math.sqrt($f($f($f(y - $1) * $f(y - $1)) + $f($f(z - $2) * $f(z - $2))))), (($3 < O) && (($3 < 0.5) || ($f($f($f($f(Math.sin(K)) * $f($1 - y)) + $f($f(Math.cos(K)) * $f($2 - z))) / $3) > 0.7200000286102295))));
let Q = ($4 = this.oldX, $5 = this.oldZ, $6 = $f(Math.sqrt($f($f($f(y - $4) * $f(y - $4)) + $f($f(z - $5) * $f(z - $5))))), (($6 < O) && (($6 < 0.5) || ($f($f($f($f(Math.sin(K)) * $f($4 - y)) + $f($f(Math.cos(K)) * $f($5 - z))) / $6) > 0.7200000286102295))));
if ((this.old === 5)) { return ((P || Q) ? 4 : 0);
}if ((this.old === 0)) { return (Q ? 1 : 0);
}if (((this.old === 1) || (this.old === 4))) { return 0;
}if (P) { return 2;
}return ((Q && !this.holds) ? 1 : 0);
}
}
}
class Vector2 {
  constructor() { this.x = 0; this.y = 0; }
  $copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
  $set(o) { this.x = o.x; this.y = o.y; }
  $new(u, R) { { (this.x = u);
(this.y = R);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f(this.x * this.x) + $f(this.y * this.y))));
}
}
}
class Vector3 {
  constructor() { this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(u, R, v) { { (this.x = u);
(this.y = R);
(this.z = v);
}
return this; }
}
class Vector4 {
  constructor() { this.w = 0; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector4(); o.w = this.w; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(u, R, v, S) { { (this.x = u);
(this.y = R);
(this.z = v);
(this.w = S);
}
return this; }
}
function HollowChair_Apart(c, d, e, f) { { return $f(Math.sqrt($f($f($f(c - e) * $f(c - e)) + $f($f(d - f) * $f(d - f)))));
}
}
function HollowChair_Aside(T, U, V, W, X, Y, s, Z) { { let q = $f(T - V);
let r = $f(U - W);
let aa = $f($f(q * X) + $f(r * Y));
let B = $f($f(q * Y) - $f(r * X));
if ((((aa < (-0.699999988079071)) || (aa > s)) || (Math.abs(B) >= Z))) { return Vector2_get_zero();
}let ab = $f($f(((B < 0) ? (-1) : 1) * $f(Z - Math.abs(B))) * Mathf_Clamp01($f($f(s - aa) / 0.800000011920929)));
return new Vector2().$new($f(Y * ab), $f((-X) * ab));
}
}
function HollowChair_Climbed(n) { let $1; { return ($1 = Mathf_Clamp01($f($f(n - 17.200000762939453) / 2.75)), $f((-2.200000047683716) + $f($f(5.099999904632568 - (-2.200000047683716)) * Mathf_Clamp01($1))));
}
}
function HollowChair_Closed(n) { let $1, $2; { return ($1 = $f($f(n - 15.600000381469727) / 2.1999988555908203), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
}
}
function HollowChair_Lit(T, ac, U, n) { { let ad = ((n < 0) ? Mathf_Clamp01($f($f(20 - Math.abs(n)) / 2.5)) : ((n < 19.950000762939453) ? 1 : 0));
if ((ad <= 0)) { return 0;
}let ae = HollowChair_Off(T, ac, U, n);
let af = HollowChair_Slit(n);
let ag = (((Math.abs($f(ae.x - af.x)) < af.y) && (ae.y > af.z)) && (ae.y < af.w));
return (ag ? $f(ad * Mathf_Clamp01($f($f(6.25 - $f(Math.sqrt($f($f(ae.x * ae.x) + $f(ae.y * ae.y))))) / 0.5))) : 0);
}
}
function HollowChair_Minutes(ah) { let $1; { if ((ah < 120)) { return $f((-45) + $f($f(25 * ((0 > ah) ? 0 : ah)) / 120));
}if ((ah < 310)) { return $f((-20) + $f($f(40 * $f(ah - 120)) / 190));
}return ($1 = $f(20 + $f($f(25 * $f($f(ah - 120) - 190)) / 120)), ((45 < $1) ? 45 : $1));
}
}
function HollowChair_Off(T, ac, U, n) { { let o = HollowSun_Toward(n, (-10));
let ai = $f($f(150 - ac) / o.y);
return new Vector2().$new($f($f(T + $f(o.x * ai)) - HollowSun_Mouth.x), $f($f(U + $f(o.z * ai)) - HollowSun_Mouth.z));
}
}
function HollowChair_Open(n) { { return ((n < 0) ? Mathf_Clamp01($f($f(20 - Math.abs(n)) / 2.5)) : ((n < 19.950000762939453) ? 1 : 0));
}
}
function HollowChair_Slit(n) { let $1, $2, $3; { if ((n <= 15.600000381469727)) { return new Vector4().$new(0, 20, (-20), 20);
}let aj = $f(26 - $f($f(Math.sin(3.6649999618530273)) * 0.6200000047683716));
let ak = $f(22.100000381469727 - $f($f(Math.cos(3.6649999618530273)) * 0.6200000047683716));
let al = ($1 = $f($f(n - 15.600000381469727) / 2.1999988555908203), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
let am = HollowChair_Off(aj, 3, ak, n);
let an = HollowChair_Off(aj, 4, ak, n);
let ao = $f(an.y - am.y);
let ap = $f(am.y + $f(ao * ($3 = Mathf_Clamp01($f($f(n - 17.200000762939453) / 2.75)), $f((-2.200000047683716) + $f($f(5.099999904632568 - (-2.200000047683716)) * Mathf_Clamp01($3))))));
let aq = $f(am.y + $f(ao * 5));
return new Vector4().$new(am.x, $f(12 + $f($f(0.6200000047683716 - 12) * Mathf_Clamp01(al))), ((n < 17.200000762939453) ? $f((-8) + $f($f(ap - (-8)) * Mathf_Clamp01(al))) : ap), $f(8 + $f($f(aq - 8) * Mathf_Clamp01(al))));
}
}
function HollowChair_Soft(x) { { (x = Mathf_Clamp01(x));
return $f($f(x * x) * $f(3 - $f(2 * x)));
}
}
function HollowChair_SunYaw(n) { { let o = HollowSun_Toward(n, (-10));
return $f(Math.atan2(o.x, o.z));
}
}
function HollowChair_Turn(ar, as_) { { let a = $f(as_ - ar);
{ while (((a > 3.1415927410125732))) { (a = $f(a - 6.2831854820251465));
}}
{ while (((a < (-3.1415927410125732)))) { (a = $f(a + 6.2831854820251465));
}}
return a;
}
}
function HollowChair_WillBeLit(T, ac, U, n) { { { let at = (((-19) > n) ? (-19) : n);
for (; (at < 20); (at = $f(at + 0.5))) { if ((HollowChair_Lit(T, ac, U, at) > 0.5)) { return true;
}}}
return false;
}
}
function HollowChair_Within(y, z, K, T, U, O) { { let G = $f(Math.sqrt($f($f($f(y - T) * $f(y - T)) + $f($f(z - U) * $f(z - U)))));
return ((G < O) && ((G < 0.5) || ($f($f($f($f(Math.sin(K)) * $f(T - y)) + $f($f(Math.cos(K)) * $f(U - z))) / G) > 0.7200000286102295)));
}
}
function HollowSun_DayMark(ao, au) { { return HollowSun_Spot(0, ao, au).z;
}
}
function HollowSun_Lit(av, aw, au) { let $1, $2; { let o = HollowSun_Toward(aw, au);
let ai = $f($f(150 - av.y) / o.y);
let ae = Vector3_op_Addition(av, Vector3_op_Multiply_Vector3_Single(o, ai));
let B = ($1 = new Vector2().$new($f(ae.x - HollowSun_Mouth.x), $f(ae.z - HollowSun_Mouth.z)), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
let ax = ($2 = $f(ai * 0.004650000017136335), ((0.05000000074505806 > $2) ? 0.05000000074505806 : $2));
return $f(Mathf_Clamp01($f($f($f(6 + ax) - B) / $f(2 * ax))) * Mathf_Clamp01($f($f(20 - Math.abs(aw)) / 2.5)));
}
}
function HollowSun_Open(aw) { { return Mathf_Clamp01($f($f(20 - Math.abs(aw)) / 2.5));
}
}
function HollowSun_Spot(aw, ao, au) { { let o = HollowSun_Toward(aw, au);
return Vector3_op_Subtraction(HollowSun_Mouth, Vector3_op_Multiply_Vector3_Single(o, $f($f(150 - ao) / o.y)));
}
}
function HollowSun_Toward(aw, au) { { let ay = $f($f(aw * 0.25) * 0.01745329238474369);
let a = $f(au * 0.01745329238474369);
let az = 0.5235987901687622;
return new Vector3().$new_Single_Single_Single($f((-$f(Math.cos(a))) * $f(Math.sin(ay))), $f($f($f(Math.sin(az)) * $f(Math.sin(a))) + $f($f($f(Math.cos(az)) * $f(Math.cos(a))) * $f(Math.cos(ay)))), $f($f($f(Math.cos(az)) * $f(Math.sin(a))) - $f($f($f(Math.sin(az)) * $f(Math.cos(a))) * $f(Math.cos(ay)))));
}
}
function Mathf_Abs_Single(aA) { { return Math.abs(aA);
}
}
function Mathf_Atan2(R, u) { { return $f(Math.atan2(R, u));
}
}
function Mathf_Clamp_Single_Single_Single(aB, aC, aD) { { if ((aB < aC)) { (aB = aC);
} else { if ((aB > aD)) { (aB = aD);
}}return aB;
}
}
function Mathf_Clamp01(aB) { { if ((aB < 0)) { return 0;
}if ((aB > 1)) { return 1;
}return aB;
}
}
function Mathf_Cos(aA) { { return $f(Math.cos(aA));
}
}
function Mathf_Floor(aA) { { return $f(Math.floor(aA));
}
}
function Mathf_Lerp(g, h, aE) { { return $f(g + $f($f(h - g) * Mathf_Clamp01(aE)));
}
}
function Mathf_Max_Single_Single(g, h) { { return ((g > h) ? g : h);
}
}
function Mathf_Min_Single_Single(g, h) { { return ((g < h) ? g : h);
}
}
function Mathf_Sin(aA) { { return $f(Math.sin(aA));
}
}
function Mathf_Sqrt(aA) { { return $f(Math.sqrt(aA));
}
}
function Vector2_get_zero() { { return new Vector2().$new(0, 0);
}
}
function Vector3_op_Multiply_Vector3_Single(g, a) { { return new Vector3().$new_Single_Single_Single($f(g.x * a), $f(g.y * a), $f(g.z * a));
}
}
function Vector3_op_Addition(g, h) { { return new Vector3().$new_Single_Single_Single($f(g.x + h.x), $f(g.y + h.y), $f(g.z + h.z));
}
}
function Vector3_op_Subtraction(g, h) { { return new Vector3().$new_Single_Single_Single($f(g.x - h.x), $f(g.y - h.y), $f(g.z - h.z));
}
}
let HollowSun_Mouth = new Vector3().$new_Single_Single_Single(8, 150, (-101.30000305175781));
export const HollowChair$ = { Before: 120, Lasts: 190, After: 120, From: (-20), To: 20, EarlyFrom: (-45), LateTo: 45, RiseTakes: 2.4000000953674316, LowerTakes: 1.7000000476837158, OldPace: 1.0499999523162842, CarryPace: 1.0499999523162842, Sleeve: 2.0999999046325684, Again: 1.25, Comes: 9, Tether: 2.5999999046325684, Tires: 14, ArmLong: 2.5, Cone: 0.7200000286102295, HoldsAhead: 0.550000011920929, SetsAhead: 0.949999988079071, Shuffle: 1.25, Enough: 1.0499999523162842, ShuffleTakes: 1.2000000476837158, HeadHigh: 1.1200000047683716, Warms: 0.8999999761581421, Cools: 0.550000011920929, Laughing: 5, Notices: 1.600000023841858, SeatX: 26, SeatZ: 22.100000381469727, SeatFaces: 3.6649999618530273, SeatNear: 2.0999999046325684, GivesNear: 6.400000095367432, WallBehind: 0.6200000047683716, WallHigh: 4.599999904632568, GivesFrom: 12.399999618530273, ClosesFrom: 15.600000381469727, ClosesTo: 17.799999237060547, ClimbsFrom: 17.200000762939453, ClimbsTo: 19.950000762939453, SlitHalf: 0.6200000047683716, NearHead: 1.100000023841858, Floor: 3, NoonX: 8, make: (...a) => new HollowChair().$new(...a), Minutes: HollowChair_Minutes, Closed: HollowChair_Closed, Climbed: HollowChair_Climbed, Slit: HollowChair_Slit, Open: HollowChair_Open, Lit: HollowChair_Lit, WillBeLit: HollowChair_WillBeLit, Soft: HollowChair_Soft, Turn: HollowChair_Turn, SunYaw: HollowChair_SunYaw, Aside: HollowChair_Aside, fresh: () => new HollowChair() };
export const ChairForTwo$ = { Pace: 1.350000023841858, Steps: 1.7999999523162842, Pulls: 1.100000023841858, OutOfStep: 1.100000023841858, Calms: 0.550000011920929, Rests: 0.2199999988079071, fresh: () => new ChairForTwo() };
export const HollowSun$ = { North: 30, Today: (-10), Minutes: 40, MouthHigh: 150, MouthRadius: 6, SunHalfWide: 0.004650000017136335, get Mouth() { return HollowSun_Mouth; }, Toward: HollowSun_Toward, Spot: HollowSun_Spot, Lit: HollowSun_Lit, Open: HollowSun_Open, DayMark: HollowSun_DayMark };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), get zero() { return Vector2_get_zero(); }, fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const Vector4$ = { make: (...a) => new Vector4().$new(...a), fresh: () => new Vector4() };
