// The chair's rule, made from the game's HollowChair.cs by tools/hollow-page/make.mjs --chair and never changed here.
const $f = Math.fround;
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
class ChairForTwo {
  constructor() { this.goX = 0; this.goZ = 0; this.mine = 0; this.still = 0; this.stillToo = 0; this.sway = 0; this.theirs = 0; }
  AllowsForTheLine(a) { let $1; { let b = $f(this.mine - this.theirs);
if ((((this.mine > 0) && (this.theirs > 0)) && (Math.abs(b) < 0.7199999690055847))) { (this.theirs = $f(this.theirs + $f(b * ($1 = $f(a * 7), ((1 < $1) ? 1 : $1)))));
}}
}
  Off() { let $1; { let c = $f(this.mine - this.theirs);
(c = $f(c - $f(Math.floor(c))));
return $f(($1 = $f(1 - c), ((c < $1) ? c : $1)) * 2);
}
}
  Step(a, d, e, f, g) { let $1, $2; { let h = ($1 = $f(Math.sqrt($f($f(d * d) + $f(e * e)))), ((1 < $1) ? 1 : $1));
let i = ($2 = $f(Math.sqrt($f($f(f * f) + $f(g * g)))), ((1 < $2) ? 1 : $2));
let j = $f(Math.sqrt($f($f($f(d - f) * $f(d - f)) + $f($f(e - g) * $f(e - g)))));
(this.still = ((h > 0.10000000149011612) ? 0 : $f(this.still + a)));
(this.stillToo = ((i > 0.10000000149011612) ? 0 : $f(this.stillToo + a)));
(this.mine = ((this.still > 0.2199999988079071) ? 0 : $f(this.mine + $f($f(h * 1.7999999523162842) * a))));
(this.theirs = ((this.stillToo > 0.2199999988079071) ? 0 : $f(this.theirs + $f($f(i * 1.7999999523162842) * a))));
(this.goX = $f($f($f(d + f) * 0.5) * 1.350000023841858));
(this.goZ = $f($f($f(e + g) * 0.5) * 1.350000023841858));
(this.sway = Mathf_Clamp01($f(this.sway + $f(a * $f($f($f(j * 1.100000023841858) + (((h > 0.10000000149011612) && (i > 0.10000000149011612)) ? $f(this.Off() * 1.100000023841858) : 0)) - 0.550000011920929)))));
return (this.sway >= 1);
}
}
}
class HollowChair {
  constructor() { this.atWall = false; this.basked = 0; this.borne = false; this.carried = false; this.counted = false; this.dark = 0; this.first = false; this.given = false; this.holds = false; this.idle = 0; this.judged = false; this.late = 0; this.mood = 0; this.moved = false; this.old = 0; this.oldX = 0; this.oldYaw = 0; this.oldZ = 0; this.over = false; this.seated = false; this.since = 0; this.times = 0; this.turned = 0; this.warm = 0; this.wasWarm = false; this.x = 0; this.yaw = 0; this.z = 0; }
  Borne(k, l, m) { { (this.borne = true);
(this.atWall = (this.first = (this.judged = (this.counted = (this.wasWarm = false)))));
(this.basked = (this.dark = 0));
(this.x = (this.oldX = k));
(this.z = (this.oldZ = l));
(this.yaw = (this.oldYaw = m));
}
}
  Does(n) { { (this.old = n);
(this.since = 0);
}
}
  Down(k, l, m) { { (this.carried = false);
(this.moved = true);
(this.holds = false);
(this.idle = 0);
(this.atWall = ($f(Math.sqrt($f($f($f(k - 26) * $f(k - 26)) + $f($f(l - 22.100000381469727) * $f(l - 22.100000381469727))))) < 3.4000000953674316));
(this.x = (this.atWall ? 26 : k));
(this.z = (this.atWall ? 22.100000381469727 : l));
(this.yaw = (this.atWall ? 3.6649999618530273 : m));
}
}
  Facing(o) { let $1; { return Mathf_Clamp01($f($f(2.0999999046325684 - ($1 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(o)), Math.abs($1))) / 0.6000000238418579));
}
}
  Gives(o) { let $1, $2; { return (((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432))));
}
}
  Goes(a, o) { let $1, $2; { if (this.carried) { this.Does(2);
return;
}
if ((((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432))))) { if (this.Walks(a, $f($f(this.x - $f($f(Math.cos(this.yaw)) * 1.2000000476837158)) + $f($f(Math.sin(this.yaw)) * 0.15000000596046448)), $f($f(this.z + $f($f(Math.sin(this.yaw)) * 1.2000000476837158)) + $f($f(Math.cos(this.yaw)) * 0.15000000596046448)), 0.05000000074505806)) { this.Does(5);
}return;
}
let p = $f(Math.sin(this.yaw));
let q = $f(Math.cos(this.yaw));
let r = $f(this.oldX - this.x);
let s = $f(this.oldZ - this.z);
let t = $f($f(r * p) + $f(s * q));
let u = $f($f(r * q) - $f(s * p));
if (((t < 0.30000001192092896) && (Math.abs(u) < 0.6000000238418579))) { this.Walks(a, $f($f(this.x + $f($f(q * 0.800000011920929) * ((u < 0) ? (-1) : 1))) + $f(p * ((0 < t) ? 0 : t))), $f($f(this.z - $f($f(p * 0.800000011920929) * ((u < 0) ? (-1) : 1))) + $f(q * ((0 < t) ? 0 : t))), 0.019999999552965164);
} else { if ((t < 0.30000001192092896)) { this.Walks(a, $f($f(this.x + $f($f(q * 0.699999988079071) * ((u < 0) ? (-1) : 1))) + $f(p * 0.550000011920929)), $f($f(this.z - $f($f(p * 0.699999988079071) * ((u < 0) ? (-1) : 1))) + $f(q * 0.550000011920929)), 0.05000000074505806);
} else { if (this.Walks(a, $f(this.x + $f(p * 0.5)), $f(this.z + $f(q * 0.5)), 0.10000000149011612)) { this.Does(4);
}}}}
}
  $new(v, w, x) { { (this.x = (this.oldX = v));
(this.z = (this.oldZ = w));
(this.yaw = (this.oldYaw = x));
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
  Light(o) { { return (((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, o) : 0);
}
}
  Lowers() { let $1, $2, $3; { let y = ($1 = $f(this.since / 1.7000000476837158), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, this.yaw) * ($3 = $f(y + 0.07999999821186066), ((1 < $3) ? 1 : $3)))));
(this.oldX = $f(this.x + $f($f($f(Math.sin(this.yaw)) * 0.5) * $f(1 - y))));
(this.oldZ = $f(this.z + $f($f($f(Math.cos(this.yaw)) * 0.5) * $f(1 - y))));
if ((this.since < 1.7000000476837158)) { return;
}this.Does(0);
(this.first = (this.moved = (this.wasWarm = (this.counted = (this.judged = false)))));
(this.turned = (this.basked = (this.dark = 0)));
(this.mood = 1);
}
}
  Rises(z, A, o) { let $1, $2, $3, $4, $5, $6; { let y = ($1 = $f(this.since / 2.4000000953674316), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
(this.oldX = $f(this.x + $f($f($f(Math.sin(this.yaw)) * 0.5) * y)));
(this.oldZ = $f(this.z + $f($f($f(Math.cos(this.yaw)) * 0.5) * y)));
(this.oldYaw = this.yaw);
if ((this.since < 2.4000000953674316)) { return;
}(this.holds = (!((((o > 11.199999809265137) && (o < 17.799999237060547)) && !this.atWall) && !(((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($3 = this.x, $4 = this.z, $f(Math.sqrt($f($f($f($3 - 26) * $f($3 - 26)) + $f($f($4 - 22.100000381469727) * $f($4 - 22.100000381469727)))))) < 6.400000095367432))))) && (($5 = this.oldX, $6 = this.oldZ, $f(Math.sqrt($f($f($f(z - $5) * $f(z - $5)) + $f($f(A - $6) * $f(A - $6)))))) < 2.0999999046325684)));
this.Does(2);
}
}
  Shows(a, z, A) { let $1; { let B = $f(Math.atan2($f(z - this.oldX), $f(A - this.oldZ)));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, (this.seated ? $f(this.yaw + $f(HollowChair_Turn(this.yaw, B) * 0.550000011920929)) : B)) * ($1 = $f(a * 3), ((1 < $1) ? 1 : $1)))));
}
}
  Sits(a, o) { let $1, $2, $3, $4, $5, $6, $7, $8; { (this.oldX = this.x);
(this.oldZ = this.z);
(this.oldYaw = this.yaw);
if (this.borne) { (this.mood = 1);
(this.warm = Mathf_Clamp01($f(this.warm + (((((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, o) : 0) > 0.5) ? $f(a * 0.8999999761581421) : $f((-a) * 0.550000011920929)))));
return;
}
if (($1 = $f(o - 0.5), ((($1 > 12.399999618530273) && ($1 < 20)) && (this.atWall || (($1 > 16.200000762939453) && (($2 = this.x, $3 = this.z, $f(Math.sqrt($f($f($f($2 - 26) * $f($2 - 26)) + $f($f($3 - 22.100000381469727) * $f($3 - 22.100000381469727)))))) < 6.400000095367432)))))) { this.Does(3);
return;
}
if ((this.turned < 1.2000000476837158)) { let C = HollowChair_Turn(this.yaw, HollowChair_SunYaw(o));
let D = $f($f(1.25 * a) / 1.2000000476837158);
if ((this.since > 0.4000000059604645)) { (this.turned = $f(this.turned + a));
if (((Math.abs(C) > 1.0499999523162842) && HollowChair_WillBeLit(this.x, 4.119999885559082, this.z, o))) { (this.yaw = $f(this.yaw + Mathf_Clamp_Single_Single_Single(C, (-D), D)));
}}
}
let E = ((((o > 11.199999809265137) && (o < 17.799999237060547)) && !this.atWall) && !(((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($4 = this.x, $5 = this.z, $f(Math.sqrt($f($f($f($4 - 26) * $f($4 - 26)) + $f($f($5 - 22.100000381469727) * $f($5 - 22.100000381469727)))))) < 6.400000095367432)))));
let F = (((this.old === 0) && !this.carried) ? HollowChair_Lit(this.oldX, 4.119999885559082, this.oldZ, o) : 0);
let G = (E ? 0 : $f(F * Mathf_Clamp01($f($f(2.0999999046325684 - ($6 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(o)), Math.abs($6))) / 0.6000000238418579))));
(this.warm = Mathf_Clamp01($f(this.warm + ((G > 0.5) ? $f(a * 0.8999999761581421) : $f((-a) * 0.550000011920929)))));
if ((G > 0.5)) { (this.basked = $f(this.basked + a));
(this.dark = 0);
(this.wasWarm = true);
(this.mood = 2);
if ((!this.counted && (this.basked > 3))) { (this.counted = true);
(this.times = (this.times + 1 | 0));
}
return;
}
(this.dark = $f(this.dark + a));
if (((E && !this.first) && (this.dark > 2.5999999046325684))) { (this.moved = false);
(this.idle = 0);
this.Does(1);
return;
}
if (this.first) { (this.mood = 0);
} else { if (E) { (this.mood = ((this.dark < 0.4000000059604645) ? this.mood : 3));
} else { if (this.wasWarm) { (this.mood = ((this.dark < 1.600000023841858) ? 2 : 3));
} else { if (((this.turned < 1.2000000476837158) || (HollowChair_WillBeLit(this.x, 4.119999885559082, this.z, o) && (Mathf_Clamp01($f($f(2.0999999046325684 - ($7 = HollowChair_Turn(this.yaw, HollowChair_SunYaw(o)), Math.abs($7))) / 0.6000000238418579)) > 0.5)))) { (this.mood = 1);
} else { if ((o < 20)) { if (!this.judged) { (this.mood = ((($8 = this.late, (this.late = ($8 + 1 | 0)), $8) === 0) ? 4 : 5));
}(this.judged = true);
if (((this.mood === 4) && (this.dark > 5))) { (this.mood = 3);
}}
 else { (this.mood = 6);
}}}}}}
}
  Stands(a, z, A, H, o) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20; { let I = ($1 = this.oldX, $2 = this.oldZ, $f(Math.sqrt($f($f($f(z - $1) * $f(z - $1)) + $f($f(A - $2) * $f(A - $2))))));
if (((!this.carried && (this.moved || (((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($3 = this.x, $4 = this.z, $f(Math.sqrt($f($f($f($3 - 26) * $f($3 - 26)) + $f($f($4 - 22.100000381469727) * $f($4 - 22.100000381469727)))))) < 6.400000095367432)))))) && (($5 = this.x, $6 = this.z, $7 = this.oldX, $8 = this.oldZ, $f(Math.sqrt($f($f($f($5 - $7) * $f($5 - $7)) + $f($f($6 - $8) * $f($6 - $8)))))) < 9))) { this.Does(3);
return;
}
if ((this.holds && (I > 2.0999999046325684))) { (this.holds = false);
} else { if (((!this.holds && (I < 1.5)) && (this.carried || !((((o > 11.199999809265137) && (o < 17.799999237060547)) && !this.atWall) && !(((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($9 = this.x, $10 = this.z, $f(Math.sqrt($f($f($f($9 - 26) * $f($9 - 26)) + $f($f($10 - 22.100000381469727) * $f($10 - 22.100000381469727)))))) < 6.400000095367432)))))))) { (this.holds = true);
}}let J = (!this.carried && (($11 = this.x, $12 = this.z, $f(Math.sqrt($f($f($f(z - $11) * $f(z - $11)) + $f($f(A - $12) * $f(A - $12)))))) > 2.5999999046325684));
(this.idle = ((this.holds && !J) ? 0 : $f(this.idle + a)));
if ((this.holds && !J)) { let K = $f($f(z + $f($f(Math.cos(H)) * 0.8399999737739563)) + $f($f(Math.sin(H)) * 0.6200000047683716));
let L = $f($f(A - $f($f(Math.sin(H)) * 0.8399999737739563)) + $f($f(Math.cos(H)) * 0.6200000047683716));
if (this.Walks(a, K, L, 0.2199999988079071)) { (this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, H) * ($13 = $f(a * 4), ((1 < $13) ? 1 : $13)))));
}}
 else { if (((!this.holds && !this.carried) && ((((o > 11.199999809265137) && (o < 17.799999237060547)) && !this.atWall) && !(((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($14 = this.x, $15 = this.z, $f(Math.sqrt($f($f($f($14 - 26) * $f($14 - 26)) + $f($f($15 - 22.100000381469727) * $f($15 - 22.100000381469727)))))) < 6.400000095367432))))))) { let C = ($18 = ($16 = this.x, $17 = this.z, $f(Math.sqrt($f($f($f($16 - 26) * $f($16 - 26)) + $f($f($17 - 22.100000381469727) * $f($17 - 22.100000381469727)))))), ((0.5 > $18) ? 0.5 : $18));
let t = ((C < 6.400000095367432) ? $f(C - 1) : 2.299999952316284);
(this.idle = 0);
if (this.Walks(a, $f(this.x + $f($f($f(26 - this.x) / C) * t)), $f(this.z + $f($f($f(22.100000381469727 - this.z) / C) * t)), 0.10000000149011612)) { (this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, $f(Math.atan2($f(z - this.oldX), $f(A - this.oldZ)))) * ($19 = $f(a * 4), ((1 < $19) ? 1 : $19)))));
}}
 else { (this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, $f(Math.atan2($f((J ? this.x : z) - this.oldX), $f((J ? this.z : A) - this.oldZ)))) * ($20 = $f(a * 3), ((1 < $20) ? 1 : $20)))));
}}if ((!this.carried && (this.idle > 14))) { (this.moved = true);
}}
}
  StandsUp() { { (this.seated = false);
}
}
  Step(a, z, A, H, o) { let $1; { (this.since = $f(this.since + a));
(this.over = (o >= 20));
if (this.carried) { (this.x = $f(z + $f($f(Math.sin(H)) * 0.550000011920929)));
(this.z = $f(A + $f($f(Math.cos(H)) * 0.550000011920929)));
(this.yaw = $f(H + 3.1415927410125732));
}
if ((this.old === 0)) { this.Sits(a, o);
} else { if ((this.old === 1)) { this.Rises(z, A, o);
} else { if ((this.old === 2)) { this.Stands(a, z, A, H, o);
} else { if ((this.old === 3)) { this.Goes(a, o);
} else { if ((this.old === 4)) { this.Lowers();
} else { this.Shows(a, z, A);
}}}}}if ((this.old !== 0)) { (this.warm = ($1 = $f(this.warm - $f(a * 0.550000011920929)), ((0 > $1) ? 0 : $1)));
}}
}
  Takes(z, A, M) { { let N = this.Would(z, A, M);
if ((N === 1)) { (this.idle = 0);
if ((this.old === 0)) { this.Does(1);
} else { if ((this.old === 5)) { this.Does(2);
}}if ((this.old === 2)) { (this.holds = true);
}(this.moved = false);
}
 else { if ((N === 2)) { (this.carried = true);
(this.atWall = false);
if ((this.old === 3)) { this.Does(2);
}}
 else { if ((N === 3)) { this.Down($f(z + $f($f(Math.sin(M)) * 0.949999988079071)), $f(A + $f($f(Math.cos(M)) * 0.949999988079071)), $f(M + 3.1415927410125732));
} else { if ((N === 4)) { (this.seated = (this.given = true));
}}}}return N;
}
}
  Walks(a, k, l, O) { let $1, $2, $3, $4, $5; { let I = ($1 = this.oldX, $2 = this.oldZ, $f(Math.sqrt($f($f($f($1 - k) * $f($1 - k)) + $f($f($2 - l) * $f($2 - l))))));
if ((I <= O)) { return true;
}let P = ($3 = $f(I - O), $4 = $f(1.0499999523162842 * a), (($3 < $4) ? $3 : $4));
(this.oldX = $f(this.oldX + $f($f($f(k - this.oldX) / I) * P)));
(this.oldZ = $f(this.oldZ + $f($f($f(l - this.oldZ) / I) * P)));
(this.oldYaw = $f(this.oldYaw + $f(HollowChair_Turn(this.oldYaw, $f(Math.atan2($f(k - this.oldX), $f(l - this.oldZ)))) * ($5 = $f(a * 5), ((1 < $5) ? 1 : $5)))));
return ($f(I - P) <= $f(O + 0.0010000000474974513));
}
}
  Wants(o) { let $1, $2; { return ((((o > 11.199999809265137) && (o < 17.799999237060547)) && !this.atWall) && !(((o > 12.399999618530273) && (o < 20)) && (this.atWall || ((o > 16.200000762939453) && (($1 = this.x, $2 = this.z, $f(Math.sqrt($f($f($f($1 - 26) * $f($1 - 26)) + $f($f($2 - 22.100000381469727) * $f($2 - 22.100000381469727)))))) < 6.400000095367432)))));
}
}
  Would(z, A, M) { let $1, $2, $3, $4, $5, $6; { if (this.seated) { return 0;
}if (this.carried) { return 3;
}let Q = ((this.old === 5) ? 3.5 : 2.5);
let R = ($1 = this.x, $2 = this.z, $3 = $f(Math.sqrt($f($f($f(z - $1) * $f(z - $1)) + $f($f(A - $2) * $f(A - $2))))), (($3 < Q) && (($3 < 0.5) || ($f($f($f($f(Math.sin(M)) * $f($1 - z)) + $f($f(Math.cos(M)) * $f($2 - A))) / $3) > 0.7200000286102295))));
let S = ($4 = this.oldX, $5 = this.oldZ, $6 = $f(Math.sqrt($f($f($f(z - $4) * $f(z - $4)) + $f($f(A - $5) * $f(A - $5))))), (($6 < Q) && (($6 < 0.5) || ($f($f($f($f(Math.sin(M)) * $f($4 - z)) + $f($f(Math.cos(M)) * $f($5 - A))) / $6) > 0.7200000286102295))));
if (((this.old === 5) && this.over)) { return (S ? 1 : 0);
}if ((this.old === 5)) { return ((R || S) ? 4 : 0);
}if ((this.old === 0)) { return (S ? 1 : 0);
}if (((this.old === 1) || (this.old === 4))) { return 0;
}if (R) { return 2;
}return ((S && !this.holds) ? 1 : 0);
}
}
}
class Vector2 {
  constructor() { this.x = 0; this.y = 0; }
  $copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
  $set(o) { this.x = o.x; this.y = o.y; }
  $new(v, T) { { (this.x = v);
(this.y = T);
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
  $new_Single_Single_Single(v, T, w) { { (this.x = v);
(this.y = T);
(this.z = w);
}
return this; }
}
class Vector4 {
  constructor() { this.w = 0; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector4(); o.w = this.w; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(v, T, w, U) { { (this.x = v);
(this.y = T);
(this.z = w);
(this.w = U);
}
return this; }
}
function HollowChair_Apart(d, e, f, g) { { return $f(Math.sqrt($f($f($f(d - f) * $f(d - f)) + $f($f(e - g) * $f(e - g)))));
}
}
function HollowChair_Aside(V, W, X, Y, Z, aa, t, ab) { { let r = $f(V - X);
let s = $f(W - Y);
let ac = $f($f(r * Z) + $f(s * aa));
let C = $f($f(r * aa) - $f(s * Z));
if ((((ac < (-0.699999988079071)) || (ac > t)) || (Math.abs(C) >= ab))) { return Vector2_get_zero();
}let ad = $f($f(((C < 0) ? (-1) : 1) * $f(ab - Math.abs(C))) * Mathf_Clamp01($f($f(t - ac) / 0.800000011920929)));
return new Vector2().$new($f(aa * ad), $f((-Z) * ad));
}
}
function HollowChair_Climbed(o) { let $1; { return ($1 = Mathf_Clamp01($f($f(o - 17.200000762939453) / 2.75)), $f((-2.200000047683716) + $f($f(5.099999904632568 - (-2.200000047683716)) * Mathf_Clamp01($1))));
}
}
function HollowChair_Closed(o) { let $1, $2; { return ($1 = $f($f(o - 15.600000381469727) / 2.1999988555908203), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
}
}
function HollowChair_Lit(V, ae, W, o) { { let af = ((o < 0) ? Mathf_Clamp01($f($f(20 - Math.abs(o)) / 2.5)) : ((o < 19.950000762939453) ? 1 : 0));
if ((af <= 0)) { return 0;
}let ag = HollowChair_Off(V, ae, W, o);
let ah = HollowChair_Slit(o);
let ai = (((Math.abs($f(ag.x - ah.x)) < ah.y) && (ag.y > ah.z)) && (ag.y < ah.w));
return (ai ? $f(af * Mathf_Clamp01($f($f(6.25 - $f(Math.sqrt($f($f(ag.x * ag.x) + $f(ag.y * ag.y))))) / 0.5))) : 0);
}
}
function HollowChair_Minutes(aj) { let $1; { if ((aj < 120)) { return $f((-45) + $f($f(25 * ((0 > aj) ? 0 : aj)) / 120));
}if ((aj < 310)) { return $f((-20) + $f($f(40 * $f(aj - 120)) / 190));
}return ($1 = $f(20 + $f($f(25 * $f($f(aj - 120) - 190)) / 120)), ((45 < $1) ? 45 : $1));
}
}
function HollowChair_Off(V, ae, W, o) { { let p = HollowSun_Toward(o, (-10));
let ak = $f($f(150 - ae) / p.y);
return new Vector2().$new($f($f(V + $f(p.x * ak)) - HollowSun_Mouth.x), $f($f(W + $f(p.z * ak)) - HollowSun_Mouth.z));
}
}
function HollowChair_Open(o) { { return ((o < 0) ? Mathf_Clamp01($f($f(20 - Math.abs(o)) / 2.5)) : ((o < 19.950000762939453) ? 1 : 0));
}
}
function HollowChair_Slit(o) { let $1, $2, $3; { if ((o <= 15.600000381469727)) { return new Vector4().$new(0, 20, (-20), 20);
}let al = $f(26 - $f($f(Math.sin(3.6649999618530273)) * 0.6200000047683716));
let am = $f(22.100000381469727 - $f($f(Math.cos(3.6649999618530273)) * 0.6200000047683716));
let an = ($1 = $f($f(o - 15.600000381469727) / 2.1999988555908203), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
let ao = HollowChair_Off(al, 3, am, o);
let ap = HollowChair_Off(al, 4, am, o);
let aq = $f(ap.y - ao.y);
let ar = $f(ao.y + $f(aq * ($3 = Mathf_Clamp01($f($f(o - 17.200000762939453) / 2.75)), $f((-2.200000047683716) + $f($f(5.099999904632568 - (-2.200000047683716)) * Mathf_Clamp01($3))))));
let as_ = $f(ao.y + $f(aq * 5));
return new Vector4().$new(ao.x, $f(12 + $f($f(0.6200000047683716 - 12) * Mathf_Clamp01(an))), ((o < 17.200000762939453) ? $f((-8) + $f($f(ar - (-8)) * Mathf_Clamp01(an))) : ar), $f(8 + $f($f(as_ - 8) * Mathf_Clamp01(an))));
}
}
function HollowChair_Soft(y) { { (y = Mathf_Clamp01(y));
return $f($f(y * y) * $f(3 - $f(2 * y)));
}
}
function HollowChair_SunYaw(o) { { let p = HollowSun_Toward(o, (-10));
return $f(Math.atan2(p.x, p.z));
}
}
function HollowChair_Turn(at, au) { { let c = $f(au - at);
{ while (((c > 3.1415927410125732))) { (c = $f(c - 6.2831854820251465));
}}
{ while (((c < (-3.1415927410125732)))) { (c = $f(c + 6.2831854820251465));
}}
return c;
}
}
function HollowChair_WillBeLit(V, ae, W, o) { { { let av = (((-19) > o) ? (-19) : o);
for (; (av < 20); (av = $f(av + 0.5))) { if ((HollowChair_Lit(V, ae, W, av) > 0.5)) { return true;
}}}
return false;
}
}
function HollowChair_Within(z, A, M, V, W, Q) { { let I = $f(Math.sqrt($f($f($f(z - V) * $f(z - V)) + $f($f(A - W) * $f(A - W)))));
return ((I < Q) && ((I < 0.5) || ($f($f($f($f(Math.sin(M)) * $f(V - z)) + $f($f(Math.cos(M)) * $f(W - A))) / I) > 0.7200000286102295)));
}
}
function HollowSun_DayMark(aq, aw) { { return HollowSun_Spot(0, aq, aw).z;
}
}
function HollowSun_Lit(ax, ay, aw) { let $1, $2; { let p = HollowSun_Toward(ay, aw);
let ak = $f($f(150 - ax.y) / p.y);
let ag = Vector3_op_Addition(ax, Vector3_op_Multiply_Vector3_Single(p, ak));
let C = ($1 = new Vector2().$new($f(ag.x - HollowSun_Mouth.x), $f(ag.z - HollowSun_Mouth.z)), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
let az = ($2 = $f(ak * 0.004650000017136335), ((0.05000000074505806 > $2) ? 0.05000000074505806 : $2));
return $f(Mathf_Clamp01($f($f($f(6 + az) - C) / $f(2 * az))) * Mathf_Clamp01($f($f(20 - Math.abs(ay)) / 2.5)));
}
}
function HollowSun_Open(ay) { { return Mathf_Clamp01($f($f(20 - Math.abs(ay)) / 2.5));
}
}
function HollowSun_Spot(ay, aq, aw) { { let p = HollowSun_Toward(ay, aw);
return Vector3_op_Subtraction(HollowSun_Mouth, Vector3_op_Multiply_Vector3_Single(p, $f($f(150 - aq) / p.y)));
}
}
function HollowSun_Toward(ay, aw) { { let aA = $f($f(ay * 0.25) * 0.01745329238474369);
let c = $f(aw * 0.01745329238474369);
let aB = 0.5235987901687622;
return new Vector3().$new_Single_Single_Single($f((-$f(Math.cos(c))) * $f(Math.sin(aA))), $f($f($f(Math.sin(aB)) * $f(Math.sin(c))) + $f($f($f(Math.cos(aB)) * $f(Math.cos(c))) * $f(Math.cos(aA)))), $f($f($f(Math.cos(aB)) * $f(Math.sin(c))) - $f($f($f(Math.sin(aB)) * $f(Math.cos(c))) * $f(Math.cos(aA)))));
}
}
function Mathf_Abs_Single(aC) { { return Math.abs(aC);
}
}
function Mathf_Atan2(T, v) { { return $f(Math.atan2(T, v));
}
}
function Mathf_Clamp_Single_Single_Single(aD, aE, aF) { { if ((aD < aE)) { (aD = aE);
} else { if ((aD > aF)) { (aD = aF);
}}return aD;
}
}
function Mathf_Clamp01(aD) { { if ((aD < 0)) { return 0;
}if ((aD > 1)) { return 1;
}return aD;
}
}
function Mathf_Cos(aC) { { return $f(Math.cos(aC));
}
}
function Mathf_Floor(aC) { { return $f(Math.floor(aC));
}
}
function Mathf_Lerp(h, i, aG) { { return $f(h + $f($f(i - h) * Mathf_Clamp01(aG)));
}
}
function Mathf_Max_Single_Single(h, i) { { return ((h > i) ? h : i);
}
}
function Mathf_Min_Single_Single(h, i) { { return ((h < i) ? h : i);
}
}
function Mathf_Sin(aC) { { return $f(Math.sin(aC));
}
}
function Mathf_Sqrt(aC) { { return $f(Math.sqrt(aC));
}
}
function Vector2_get_zero() { { return new Vector2().$new(0, 0);
}
}
function Vector3_op_Multiply_Vector3_Single(h, c) { { return new Vector3().$new_Single_Single_Single($f(h.x * c), $f(h.y * c), $f(h.z * c));
}
}
function Vector3_op_Addition(h, i) { { return new Vector3().$new_Single_Single_Single($f(h.x + i.x), $f(h.y + i.y), $f(h.z + i.z));
}
}
function Vector3_op_Subtraction(h, i) { { return new Vector3().$new_Single_Single_Single($f(h.x - i.x), $f(h.y - i.y), $f(h.z - i.z));
}
}
let HollowSun_Mouth = new Vector3().$new_Single_Single_Single(8, 150, (-101.30000305175781));
export const HollowChair$ = { Before: 120, Lasts: 190, After: 120, From: (-20), To: 20, EarlyFrom: (-45), LateTo: 45, RiseTakes: 2.4000000953674316, LowerTakes: 1.7000000476837158, OldPace: 1.0499999523162842, CarryPace: 1.0499999523162842, Sleeve: 2.0999999046325684, SideOff: 0.8399999737739563, SideOn: 0.6200000047683716, Again: 1.5, Comes: 9, Tether: 2.5999999046325684, Tires: 14, ArmLong: 2.5, Cone: 0.7200000286102295, HoldsAhead: 0.550000011920929, SetsAhead: 0.949999988079071, Shuffle: 1.25, Enough: 1.0499999523162842, ShuffleTakes: 1.2000000476837158, HeadHigh: 1.1200000047683716, Warms: 0.8999999761581421, Cools: 0.550000011920929, Laughing: 5, Notices: 1.600000023841858, SeatX: 26, SeatZ: 22.100000381469727, SeatFaces: 3.6649999618530273, SeatNear: 3.4000000953674316, GivesNear: 6.400000095367432, WallBehind: 0.6200000047683716, WallHigh: 4.599999904632568, GivesFrom: 12.399999618530273, WantsFrom: 11.199999809265137, Anywhere: 16.200000762939453, Impatient: 2.5999999046325684, GoesAhead: 2.299999952316284, ClosesFrom: 15.600000381469727, ClosesTo: 17.799999237060547, ClimbsFrom: 17.200000762939453, ClimbsTo: 19.950000762939453, SlitHalf: 0.6200000047683716, NearHead: 1.100000023841858, Floor: 3, NoonX: 8, make: (...a) => new HollowChair().$new(...a), Minutes: HollowChair_Minutes, Closed: HollowChair_Closed, Climbed: HollowChair_Climbed, Slit: HollowChair_Slit, Open: HollowChair_Open, Lit: HollowChair_Lit, WillBeLit: HollowChair_WillBeLit, Soft: HollowChair_Soft, Turn: HollowChair_Turn, SunYaw: HollowChair_SunYaw, Aside: HollowChair_Aside, fresh: () => new HollowChair() };
export const ChairForTwo$ = { Pace: 1.350000023841858, Steps: 1.7999999523162842, Pulls: 1.100000023841858, OutOfStep: 1.100000023841858, Calms: 0.550000011920929, Rests: 0.2199999988079071, Late: 0.4000000059604645, Mends: 7, fresh: () => new ChairForTwo() };
export const HollowSun$ = { North: 30, Today: (-10), Minutes: 40, MouthHigh: 150, MouthRadius: 6, SunHalfWide: 0.004650000017136335, get Mouth() { return HollowSun_Mouth; }, Toward: HollowSun_Toward, Spot: HollowSun_Spot, Lit: HollowSun_Lit, Open: HollowSun_Open, DayMark: HollowSun_DayMark };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), get zero() { return Vector2_get_zero(); }, fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const Vector4$ = { make: (...a) => new Vector4().$new(...a), fresh: () => new Vector4() };
