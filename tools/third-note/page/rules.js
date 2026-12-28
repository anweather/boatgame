// The third note's rules, made from the game's C# by tools/third-note/rules.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
class ThirdNoteLeft {
  constructor() { this.any = false; this.beat = 0; this.beside = 0; this.family = 0; this.filled = false; this.free = 2; this.gives = 0; this.kept = false; this.own = 0; this.phase = 0; this.shimmer = 0; this.sought = 2; this.still = 0; }
  Answers(a) { let $1, $2, $3; { if (!this.filled) { (this.sought = ThirdNote_Sought(this.family, this.free, this.any, a));
}return ($1 = $at(ReefChord_chords, (Math.imul((((this.family % 10 | 0) + 10 | 0) % 10 | 0), 3) + this.sought | 0)), $2 = $f(Math.abs($f(a - $1)) * 82.5), (($2 >= 2.4000000953674316) ? a : $f($1 + $f($f(a - $1) * ($3 = $f($f($2 - 1) / 1.4000000953674316), ((0 > $3) ? 0 : $3))))));
}
}
  Begins(b, c, d) { { (this.family = b);
(this.free = (this.sought = c));
(this.any = d);
(this.filled = (this.kept = false));
(this.gives = (this.beat = (this.still = (this.beside = (this.shimmer = (this.own = 0))))));
}
}
  get Note() { { return $at(ReefChord_chords, (Math.imul((((this.family % 10 | 0) + 10 | 0) % 10 | 0), 3) + this.sought | 0));
}
}
  Step(e, a, f, g, h) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let i = ($f(f * $f(1 / $f(1 + $f(Math.pow($f(((0 > g) ? 0 : g) / ((0.5 > 7) ? 0.5 : 7)), 1.7000000476837158))))) > 0.2199999988079071);
let j = this.filled;
(this.own = (i ? a : 0));
let k = ((i && !this.filled) ? $f(1 - ($1 = $f($f(Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((this.family % 10 | 0) + 10 | 0) % 10 | 0), 3) + this.sought | 0)))))) / $f(Math.log(2)))) - 70) / 190), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))))) : 0);
(this.gives = $f(this.gives + $f($f(k - this.gives) * $f(1 - $f(Math.exp($f((-e) * ((k > this.gives) ? 7 : 3))))))));
(this.beat = (i ? $f(Math.abs($f(a - $at(ReefChord_chords, (Math.imul((((this.family % 10 | 0) + 10 | 0) % 10 | 0), 3) + this.sought | 0)))) * 82.5) : 0));
(this.still = ((i && (this.beat < 0.75)) ? $f(this.still + e) : ($3 = $f(this.still - $f(2 * e)), ((0 > $3) ? 0 : $3))));
(this.shimmer = (i ? $f($f(1 - ($4 = $f($f(Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((this.family % 10 | 0) + 10 | 0) % 10 | 0), 3) + this.sought | 0)))))) / $f(Math.log(2)))) - 70) / 190), $5 = Mathf_Clamp01($4), $f($f($5 * $5) * $f(3 - $f(2 * $5))))) * $f(1 - ($6 = $f($f(this.beat - 8) / 8), $7 = Mathf_Clamp01($6), $f($f($7 * $7) * $f(3 - $f(2 * $7)))))) : ($8 = $f(this.shimmer - $f(2 * e)), ((0 > $8) ? 0 : $8))));
(this.phase = ($9 = $f(this.phase + $f(e * $f(2.5999999046325684 * $f(1 - $f(Math.exp($f((-this.beat) / 2.5))))))), Mathf_Clamp_Single_Single_Single($f($9 - $f($f(Math.floor($f($9 / 1))) * 1)), 0, 1)));
if ((this.still >= 1.5)) { (this.filled = true);
}let l = (((!i && (f < 0.05000000074505806)) && (g < 2.299999952316284)) && (h < 0.3499999940395355));
(this.beside = (l ? $f(this.beside + e) : ($10 = $f(this.beside - $f(1.5 * e)), ((0 > $10) ? 0 : $10))));
if ((this.beside >= 12)) { (this.kept = true);
}return (this.filled && !j);
}
}
}
function DeepHearing_Hum(g, m) { { return $f(1 / $f(1 + $f(Math.pow($f(((0 > g) ? 0 : g) / ((0.5 > m) ? 0.5 : m)), 1.7000000476837158))));
}
}
function DeepHearing_HumHz(g) { { return $f(220 + $f(1000 * $f(Math.exp($f((-((0 > g) ? 0 : g)) / 22)))));
}
}
function ReefChord_Of(n, o) { { return $at(ReefChord_chords, (Math.imul((((n % 10 | 0) + 10 | 0) % 10 | 0), 3) + o | 0));
}
}
function ReefHum_Rings(p, q) { { const r = (t, u, s) => { { return $f(s / $f(1 + $f($f($f(p - $f(t * q)) * $f(p - $f(t * q))) / $f(u * u))));
}
};
return $f($f(r(165, 70, 1) + r(340, 85, 0.550000011920929)) + r(610, 120, 0.20000000298023224));
}
}
function ReefSpeaks_Chord(n, o) { { return $at(ReefChord_chords, (Math.imul((((n % 10 | 0) + 10 | 0) % 10 | 0), 3) + o | 0));
}
}
function ThirdNote_Apart(a, o) { { return $f(Math.abs($f(a - o)) * 82.5);
}
}
function ThirdNote_Between(g) { { return $f(1 / $f(1 + $f(Math.pow($f(((0 > g) ? 0 : g) / ((0.5 > 14) ? 0.5 : 14)), 1.7000000476837158))));
}
}
function ThirdNote_Breath(v, w, e) { { return Mathf_Clamp01((w ? $f(v - $f(e / 13)) : $f(v + $f(e / 4.5))));
}
}
function ThirdNote_BreathLoud(v) { let $1, $2; { return ($1 = $f(v / 0.20000000298023224), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
}
}
function ThirdNote_Cents(a, o) { { return $f($f(1200 * $f(Math.log($f(a / o)))) / $f(Math.log(2)));
}
}
function ThirdNote_Drawn(a, o) { let $1; { let x = $f(Math.abs($f(a - o)) * 82.5);
return ((x >= 2.4000000953674316) ? a : $f(o + $f($f(a - o) * ($1 = $f($f(x - 1) / 1.4000000953674316), ((0 > $1) ? 0 : $1)))));
}
}
function ThirdNote_Eased(y) { { (y = Mathf_Clamp01(y));
return $f($f(y * y) * $f(3 - $f(2 * y)));
}
}
function ThirdNote_Gives(a, o) { let $1, $2; { return $f(1 - ($1 = $f($f(Math.abs($f($f(1200 * $f(Math.log($f(a / o)))) / $f(Math.log(2)))) - 70) / 190), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2)))));
}
}
function ThirdNote_Heard(f, g) { { return ($f(f * $f(1 / $f(1 + $f(Math.pow($f(((0 > g) ? 0 : g) / ((0.5 > 7) ? 0.5 : 7)), 1.7000000476837158))))) > 0.2199999988079071);
}
}
function ThirdNote_InTown(a, z) { let $1, $2, $3, $4, $5; { if (((z >= 34) && (z < 41))) { return $f(1 - ($1 = $f($f(Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((3 % 10 | 0) + 10 | 0) % 10 | 0), 3) + 2 | 0)))))) / $f(Math.log(2)))) - 70) / 190), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2)))));
}let A = 0;
{ let B = 0;
for (; (B < 10); (B = (B + 1 | 0))) { { let C = 0;
for (; (C < 3); (C = (C + 1 | 0))) { (A = ($5 = $f(1 - ($3 = $f(Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((B % 10 | 0) + 10 | 0) % 10 | 0), 3) + C | 0)))))) / $f(Math.log(2)))) / 70), $4 = Mathf_Clamp01($3), $f($f($4 * $4) * $f(3 - $f(2 * $4))))), ((A > $5) ? A : $5)));
}}
}}
return A;
}
}
function ThirdNote_LookFor(a) { { return $f((-42) + $f(84 * $f($f(Math.log($f(a / 0.699999988079071))) / $f(Math.log(4.857142925262451)))));
}
}
function ThirdNote_OfHand(D) { let $1; { return $f(0.699999988079071 * ($1 = Mathf_Clamp01(D), $f(Math.pow(4.857142925262451, $1))));
}
}
function ThirdNote_OfLook(E) { let $1; { return $f(0.699999988079071 * ($1 = Mathf_Clamp01($f($f(E - (-42)) / 84)), $f(Math.pow(4.857142925262451, $1))));
}
}
function ThirdNote_PullsWith(F, G) { let $1, $2; { let H = $f(1 - ($1 = $f($f(Math.abs($f(F - 1.0499999523162842)) - 0.12999999523162842) / 0.21000000834465027), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2)))));
return $f(H * $f(1 + $f($f(0.30000001192092896 - 1) * Mathf_Clamp01($f($f(Math.abs(G) - 45) / 175)))));
}
}
function ThirdNote_Raised(a) { { return $f($f(Math.log($f(a / 0.699999988079071))) / $f(Math.log(4.857142925262451)));
}
}
function ThirdNote_Risen(I, J) { { return Mathf_Clamp_Single_Single_Single($f($f($f(I + 0.10000000149011612) + $f(0.5 * J)) - 0.07000000029802322), 0, 3);
}
}
function ThirdNote_SameNote(a, o) { let $1, $2; { return ($1 = $f($f(120 - Math.abs($f($f(1200 * $f(Math.log($f(a / o)))) / $f(Math.log(2))))) / 40), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
}
}
function ThirdNote_Shimmer(K) { { return $f(2.5999999046325684 * $f(1 - $f(Math.exp($f((-K) / 2.5)))));
}
}
function ThirdNote_ShimmerSeen(K, L) { let $1, $2; { return $f(L * $f(1 - ($1 = $f($f(K - 8) / 8), $2 = Mathf_Clamp01($1), $f($f($2 * $2) * $f(3 - $f(2 * $2))))));
}
}
function ThirdNote_Slides(M, N, e) { { return $f(M * $f(Math.pow($f(N / M), $f(1 - $f(Math.exp($f((-e) / 0.10999999940395355)))))));
}
}
function ThirdNote_Sought(n, O, P, a) { { if (!P) { return O;
}let A = 0;
{ let C = 1;
for (; (C < 3); (C = (C + 1 | 0))) { if ((Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((n % 10 | 0) + 10 | 0) % 10 | 0), 3) + C | 0)))))) / $f(Math.log(2)))) < Math.abs($f($f(1200 * $f(Math.log($f(a / $at(ReefChord_chords, (Math.imul((((n % 10 | 0) + 10 | 0) % 10 | 0), 3) + A | 0)))))) / $f(Math.log(2)))))) { (A = C);
}}}
return A;
}
}
function ThirdNote_TownLacks(z) { { return ((z >= 34) && (z < 41));
}
}
function ThirdTone_Partial(Q, p) { { return (($f(p * $f(Q)) > 1020) ? 0 : $f(ReefHum_Rings($f(p * $f(Q)), 1) / $f(Math.pow($f(Q), 0.3499999940395355))));
}
}
function Mathf_Abs_Single(B) { { return Math.abs(B);
}
}
function Mathf_Clamp_Single_Single_Single(R, S, T) { { if ((R < S)) { (R = S);
} else { if ((R > T)) { (R = T);
}}return R;
}
}
function Mathf_Clamp01(R) { { if ((R < 0)) { return 0;
}if ((R > 1)) { return 1;
}return R;
}
}
function Mathf_Exp(U) { { return $f(Math.exp(U));
}
}
function Mathf_Floor(B) { { return $f(Math.floor(B));
}
}
function Mathf_Lerp(V, W, X) { { return $f(V + $f($f(W - V) * Mathf_Clamp01(X)));
}
}
function Mathf_Log_Single(B) { { return $f(Math.log(B));
}
}
function Mathf_Max_Single_Single(V, W) { { return ((V > W) ? V : W);
}
}
function Mathf_Pow(B, Y) { { return $f(Math.pow(B, Y));
}
}
function Mathf_Repeat(X, Z) { { return Mathf_Clamp_Single_Single_Single($f(X - $f($f(Math.floor($f(X / Z))) * Z)), 0, Z);
}
}
let ReefChord_chords = [1, 1.5, 2.5, 1.25, 2, 3, 1.5, 2, 2.5, 1, 1.6666667461395264, 2.5, 1.125, 2, 1.5, 2, 2.5, 3, 0.75, 1.5, 2.5, 0.8333333134651184, 2, 2.5, 1, 2.25, 1.5, 1.6666667461395264, 2, 3];
export const ThirdTone$ = { Partials: 8, Partial: ThirdTone_Partial };
export const ThirdNote$ = { LooksLow: (-42), LooksHigh: 42, BreathBegins: 0.18000000715255737, StillUnder: 0.75, PullEvery: 3.4000000953674316, PullAt: 1.0499999523162842, NetDeep: 3, OfHand: ThirdNote_OfHand, OfLook: ThirdNote_OfLook, Raised: ThirdNote_Raised, LookFor: ThirdNote_LookFor, Cents: ThirdNote_Cents, Apart: ThirdNote_Apart, Slides: ThirdNote_Slides, Drawn: ThirdNote_Drawn, SameNote: ThirdNote_SameNote, Gives: ThirdNote_Gives, Breath: ThirdNote_Breath, BreathLoud: ThirdNote_BreathLoud, Shimmer: ThirdNote_Shimmer, Heard: ThirdNote_Heard, Between: ThirdNote_Between, PullsWith: ThirdNote_PullsWith, Risen: ThirdNote_Risen, TownLacks: ThirdNote_TownLacks, InTown: ThirdNote_InTown };
export const ThirdNoteLeft$ = { fresh: () => new ThirdNoteLeft() };
export const ReefSpeaks$ = { Ground: 82.5, Lacking: 3, GapFrom: 34, GapFilled: 41, Chord: ReefSpeaks_Chord };
export const DeepHearing$ = { Hum: DeepHearing_Hum, HumHz: DeepHearing_HumHz };
