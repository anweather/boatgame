// The deep's hearing, made from the game's C# by tools/deep-by-ear/rules.mjs and never changed here.
const $f = Math.fround;
function DeepHearing_Body(a) { { return $f(0.30000001192092896 + $f(0.699999988079071 * $f(Math.exp($f((-((0 > a) ? 0 : a)) / 13)))));
}
}
function DeepHearing_BodyHz(a) { { return $f(110 + $f(260 * $f(Math.exp($f((-((0 > a) ? 0 : a)) / 14)))));
}
}
function DeepHearing_BubblePitch(a) { { return $f(Math.sqrt($f($f(1 + $f(((0 > a) ? 0 : a) / 10)) / $f(1 + $f(((0 > 2) ? 0 : 2) / 10)))));
}
}
function DeepHearing_Crackle(a, b, c) { let $1, $2, $3; { return $f($f($f(0.5 + $f(0.5 * ($1 = DeepHearing_Hours(b, 5.699999809265137, 0.8999999761581421), $2 = DeepHearing_Hours(b, 18.5, 0.8999999761581421), (($1 > $2) ? $1 : $2)))) * $f(Math.pow(10, $f($f((-0.5) * ($3 = $f(a - 8), ((0 > $3) ? 0 : $3))) / 20)))) / $f(1 + $f(((0 > c) ? 0 : c) / 14)));
}
}
function DeepHearing_CrackleHour(b) { let $1, $2; { return $f(0.5 + $f(0.5 * ($1 = DeepHearing_Hours(b, 5.699999809265137, 0.8999999761581421), $2 = DeepHearing_Hours(b, 18.5, 0.8999999761581421), (($1 > $2) ? $1 : $2))));
}
}
function DeepHearing_CrackleHz(a, c) { let $1; { return $f(1100 + $f(8000 * $f(Math.exp($f($f((-($1 = $f(a - 8), ((0 > $1) ? 0 : $1))) / 16) - $f(((0 > c) ? 0 : c) / 45))))));
}
}
function DeepHearing_EarHz(d, e) { { let f = (e ? 1.9500000476837158 : 0.2199999988079071);
return ((d < f) ? 620 : $f(620 + $f(14380 * $f(1 - $f(Math.exp($f((-$f(d - f)) / 0.04500000178813934)))))));
}
}
function DeepHearing_Grotto(c, g) { let $1, $2, $3; { return $f(1 - ($1 = Mathf_Clamp01($f($f(c - $f(g * 0.75)) / $f(g * 0.44999998807907104))), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function DeepHearing_Heart(a) { let $1, $2, $3; { return ($1 = Mathf_Clamp01($f($f(a - 5) / 29)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))));
}
}
function DeepHearing_HeartApart(a) { let $1; { return $f(60 / ($1 = Mathf_Clamp01($f(a / 34)), $f(74 + $f($f(48 - 74) * Mathf_Clamp01($1)))));
}
}
function DeepHearing_Hours(b, h, g) { let $1; { let i = Math.abs($f(b - h));
(i = $f(($1 = $f(24 - i), ((i < $1) ? i : $1)) / g));
return $f(Math.exp($f((-i) * i)));
}
}
function DeepHearing_Hum(c, j) { { return $f(1 / $f(1 + $f(Math.pow($f(((0 > c) ? 0 : c) / ((0.5 > j) ? 0.5 : j)), 1.7000000476837158))));
}
}
function DeepHearing_HumHz(c) { { return $f(220 + $f(1000 * $f(Math.exp($f((-((0 > c) ? 0 : c)) / 22)))));
}
}
function DeepHearing_Laps(a) { { return $f(Math.exp($f((-((0 > a) ? 0 : a)) / 5)));
}
}
function DeepHearing_Near(c, j) { { return $f(1 / $f(1 + $f(Math.pow($f(((0 > c) ? 0 : c) / j), 1.600000023841858))));
}
}
function DeepHearing_Pressure(a) { { return $f(1 + $f(((0 > a) ? 0 : a) / 10));
}
}
function DeepHearing_Rain(a) { { return $f(Math.exp($f((-((0 > a) ? 0 : a)) / 40)));
}
}
function DeepHearing_RainHz(a) { { return $f($f(8000 * $f(Math.exp($f((-((0 > a) ? 0 : a)) / 22)))) + 700);
}
}
function DeepHearing_Swell(a) { { return $f(Math.exp($f((-((0 > a) ? 0 : a)) / 15)));
}
}
function Seeded_Finish(k) { { { (k = ((k ^ (k >>> 15)) >>> 0));
(k = (Math.imul(k, 739982445) >>> 0));
(k = ((k ^ (k >>> 12)) >>> 0));
(k = (Math.imul(k, 695872825) >>> 0));
(k = ((k ^ (k >>> 15)) >>> 0));
return Seeded_Fraction(k);
}
}
}
function Seeded_Fraction(k) { { return $f($f((((k & 16777215) >>> 0) | 0)) / 16777216);
}
}
function Seeded_Unit_Int32_Int32(l, m) { { { return Seeded_Finish((((Math.imul((l >>> 0), 2654435761) >>> 0) ^ (Math.imul(((m + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0));
}
}
}
function Seeded_Unit_Int32_Int32_Int32(l, m, n) { { { return Seeded_Finish((((((Math.imul((l >>> 0), 2654435761) >>> 0) ^ (Math.imul(((m + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0) ^ (Math.imul(((n + 1 | 0) >>> 0), 3266489917) >>> 0)) >>> 0));
}
}
}
function Seeded_Unit_Int32_Int32_Int32_Int32(l, m, o, n) { { { return Seeded_Finish((((((((Math.imul((l >>> 0), 2654435761) >>> 0) ^ (Math.imul((m >>> 0), 2246822519) >>> 0)) >>> 0) ^ (Math.imul((o >>> 0), 3266489917) >>> 0)) >>> 0) ^ (Math.imul(((n + 1 | 0) >>> 0), 668265263) >>> 0)) >>> 0));
}
}
}
function Mathf_Abs_Single(p) { { return Math.abs(p);
}
}
function Mathf_Clamp01(q) { { if ((q < 0)) { return 0;
}if ((q > 1)) { return 1;
}return q;
}
}
function Mathf_Exp(r) { { return $f(Math.exp(r));
}
}
function Mathf_Lerp(s, t, u) { { return $f(s + $f($f(t - s) * Mathf_Clamp01(u)));
}
}
function Mathf_Max_Single_Single(s, t) { { return ((s > t) ? s : t);
}
}
function Mathf_Min_Single_Single(s, t) { { return ((s < t) ? s : t);
}
}
function Mathf_Pow(p, v) { { return $f(Math.pow(p, v));
}
}
function Mathf_SmoothStep(f, w, u) { { (u = Mathf_Clamp01(u));
(u = $f($f($f($f((-2) * u) * u) * u) + $f($f(3 * u) * u)));
return $f($f(w * u) + $f(f * $f(1 - u)));
}
}
function Mathf_Sqrt(p) { { return $f(Math.sqrt(p));
}
}
export const DeepHearing$ = { Sides: 0.30000001192092896, SkinDb: (-29), SkinHz: 520, FirstEar: 0.2199999988079071, SecondEar: 1.9500000476837158, EarShutHz: 620, EarOpenHz: 15000, EarSwallows: 0.04500000178813934, TownAt: 18.600000381469727, BubblePitch: DeepHearing_BubblePitch, Laps: DeepHearing_Laps, Swell: DeepHearing_Swell, Rain: DeepHearing_Rain, RainHz: DeepHearing_RainHz, Crackle: DeepHearing_Crackle, CrackleHz: DeepHearing_CrackleHz, Body: DeepHearing_Body, BodyHz: DeepHearing_BodyHz, Heart: DeepHearing_Heart, HeartApart: DeepHearing_HeartApart, Hum: DeepHearing_Hum, HumHz: DeepHearing_HumHz, Near: DeepHearing_Near, EarHz: DeepHearing_EarHz, Grotto: DeepHearing_Grotto };
export const Seeded$ = { Unit_Int32_Int32: Seeded_Unit_Int32_Int32, Unit_Int32_Int32_Int32: Seeded_Unit_Int32_Int32_Int32, Unit_Int32_Int32_Int32_Int32: Seeded_Unit_Int32_Int32_Int32_Int32 };
