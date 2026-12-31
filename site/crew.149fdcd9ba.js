const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
class Afloat {
  constructor() { }
}
class Crew {
  constructor() { this.all = []; this.captain = 0; this.heard = false; this.me = 0; this.oar = 0; this.sheet = 0; this.term = 0; }
  Counts() { { (this.all.length = 0);
}
}
  Decides() { let $1, $2; { let a = this.captain;
let b = null;
for (let c of this.all) { { if ((!c.sails || !Crew_There(c))) { continue;
}if ((c.id !== this.me)) { (this.heard = true);
}if (((b == null) || ($1 = c.term, $2 = b.term, (($1 > $2) || (($1 === $2) && (c.id < b.id)))))) { (b = c);
}}
}
(this.captain = ((b != null) ? b.id : 0));
if ((b != null)) { (this.term = ((b.term > this.term) ? b.term : this.term));
}let d = this.Next(b);
if ((((d != null) && (d.id === this.me)) && (this.captain !== this.me))) { (this.captain = this.me);
(this.term = (this.term + 1 | 0));
}
this.Shares();
return (this.captain !== a);
}
}
  First(e, f) { { let g = null;
for (let c of this.all) { { if (((!Crew_There(c) || (e && !c.works)) || (f && !c.aboard))) { continue;
}if (((g == null) || (c.id < g.id))) { (g = c);
}}
}
return g;
}
}
  Hands() { { let h = 0;
for (let c of this.all) { { if ((c.works && Crew_There(c))) { (h = (h + 1 | 0));
}}}
return h;
}
}
  Next(b) { { if (((b != null) && b.works)) { return null;
}let i = this.First(true, true);
if ((i != null)) { return i;
}if (((b != null) && b.aboard)) { return null;
}let j = this.First(false, true);
if ((j != null)) { return j;
}return ((b == null) ? this.First(false, false) : null);
}
}
  Of(k) { { for (let c of this.all) { { if ((c.id === k)) { return c;
}}}
return null;
}
}
  Person(k, f, e, l, m, n) { let $1; { this.all.push(($1 = new Crew_One(), ($1.id = k), ($1.aboard = f), ($1.works = (e && f)), ($1.sails = l), ($1.term = m), ($1.silent = n), $1));
}
}
  Shares() { { (this.oar = (this.sheet = 0));
let o = this.Of(this.captain);
if (((o != null) && o.works)) { (this.oar = this.captain);
}let p = null;
for (let c of this.all) { { if ((((c.works && Crew_There(c)) && (c.id !== this.oar)) && ((p == null) || (c.id < p.id)))) { (p = c);
}}}
if (((this.oar === 0) && (p != null))) { (this.oar = (this.sheet = p.id));
} else { (this.sheet = ((p != null) ? p.id : this.oar));
}}
}
}
class Crew_One {
  constructor() { this.aboard = false; this.id = 0; this.sails = false; this.silent = 0; this.term = 0; this.works = false; }
}
class Vector2 {
  constructor() { this.x = 0; this.y = 0; }
  $copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
  $set(o) { this.x = o.x; this.y = o.y; }
  $new(q, r) { { (this.x = q);
(this.y = r);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f(this.x * this.x) + $f(this.y * this.y))));
}
}
}
function Crew_Beats(m, k, s, p) { { return ((m > s) || ((m === s) && (k < p)));
}
}
function Crew_There(c) { { return (c.silent < 3.5999999046325684);
}
}
function Deck_Aside(t, p) { { let u = Vector2_op_Subtraction(t, p);
let v = $f(Math.sqrt($f($f(u.x * u.x) + $f(u.y * u.y))));
return (((v >= 0.5) || (v < 9.999999747378752E-05)) ? t : Vector2_op_Addition(p, Vector2_op_Multiply_Vector2_Single(u, $f(0.5 / v))));
}
}
function Deck_AtTheStern(t) { { return (t.y > (-2.1700000762939453));
}
}
function Deck_BeamOf(t) { { return new Vector2().$new(((t.x < 0) ? (-0.949999988079071) : 0.949999988079071), 1.1200000047683716);
}
}
function Deck_Beside(w) { { return (Deck_Gap(w) < 18);
}
}
function Deck_Boards(t, x, y) { { let z = $f(Math.sqrt($f($f(x.x * x.x) + $f(x.y * x.y))));
if (((((z < 9.999999747378752E-06) || (Deck_Gap(t) > 0.8500000238418579)) || (y < (-1.5))) || (y > 1.75))) { return false;
}let A = Deck_Kept(t);
return ((Deck_Gap(t) < 0.05000000074505806) || (Vector2_Dot(x, Vector2_op_Subtraction(Vector2_op_Multiply_Vector2_Single(A, 0.8999999761581421), t)) > 0));
}
}
function Deck_BoardsAt(t) { { return new Vector2().$new($f(Deck_Kept(t).x * 0.9200000166893005), $f(Deck_Kept(t).y * 0.9399999976158142));
}
}
function Deck_CallsForAHand(w) { { return (Deck_Gap(w) < 12);
}
}
function Deck_ClimbsOut(B) { { return (B > 1.600000023841858);
}
}
function Deck_Drawn(w, C) { let $1; { let D = Deck_Kept(w);
let E = ($1 = Vector2_op_Subtraction(w, D), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
return ((E < 0.30000001192092896) ? w : Deck_Toward(w, Vector2_op_Addition(D, Vector2_op_Multiply_Vector2_Single(Vector2_op_Subtraction(w, D), $f(0.30000001192092896 / E))), $f(3.5 * C)));
}
}
function Deck_FallsIn(F) { { return (F > 1.5);
}
}
function Deck_Forward(t) { { return (t.y > 0.699999988079071);
}
}
function Deck_Gap(t) { let $1; { return ($1 = Vector2_op_Subtraction(t, Deck_Kept(t)), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
}
}
function Deck_Hauled(t, C) { let $1, $2; { return new Vector2().$new(($1 = t.x, ((Math.abs($f(0 - $1)) <= C) ? 0 : $f($1 + $f((($f(0 - $1) >= 0) ? 1 : (-1)) * C)))), ($2 = $f(t.y + $f(0.8999999761581421 * C)), (((-2.070000171661377) < $2) ? (-2.070000171661377) : $2)));
}
}
function Deck_Hauls(B, G, t, C) { let $1; { return ((G && (Deck_Gap(t) < 0.8500000238418579)) ? $f(B + C) : ($1 = $f(B - C), ((0 > $1) ? 0 : $1)));
}
}
function Deck_HoldsTheRope(t) { { return (((Math.abs(t.x) < 1.149999976158142) && (t.y < (-1.7200000286102295))) && (t.y > (-8.819999694824219)));
}
}
function Deck_Kept(t) { { return new Vector2().$new(Mathf_Clamp_Single_Single_Single(t.x, (-1.0199999809265137), 1.0199999809265137), Mathf_Clamp_Single_Single_Single(t.y, (-1.8200000524520874), 1.8200000524520874));
}
}
function Deck_Leaning(F, H, C) { let $1; { return (((H.x === 0) && (H.y === 0)) ? ($1 = $f(F - $f(C * 2)), ((0 > $1) ? 0 : $1)) : $f(F + C));
}
}
function Deck_LiftsOut(I, w, J) { let $1; { return ((Deck_Gap(w) < 0.8999999761581421) && ((($1 = Vector2_op_Subtraction(I, w), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.0999999046325684) || (J > 2.5)));
}
}
function Deck_LooksAhead(K, L, M, N, C) { { if ((N < 2.200000047683716)) { return K;
}let O = $f(L + $f(0.10000000149011612 * Mathf_Clamp_Single_Single_Single(M, (-1), 1)));
return $f(O + $f($f(K - O) * $f(Math.exp($f((-1.7999999523162842) * C)))));
}
}
function Deck_NearTheOar(t) { let $1, $2; { return ((($1 = Vector2_op_Subtraction(t, new Vector2().$new(0.6000000238418579, (-1.4199999570846558))), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142) || (($2 = Vector2_op_Subtraction(t, new Vector2().$new((-0.6200000047683716), (-1.4199999570846558))), $f(Math.sqrt($f($f($2.x * $2.x) + $f($2.y * $2.y))))) < 1.899999976158142));
}
}
function Deck_Over(t) { { let q = $f(Math.abs(t.x) - 1.0199999809265137);
let P = $f(Math.abs(t.y) - 1.8200000524520874);
return new Vector2().$new(((q > 0.004000000189989805) ? ((t.x >= 0) ? 1 : (-1)) : 0), ((P > 0.004000000189989805) ? ((t.y >= 0) ? 1 : (-1)) : 0));
}
}
function Deck_SeatOf(Q) { { return new Vector2().$new((Q ? 0.6000000238418579 : (-0.6200000047683716)), (-1.4199999570846558));
}
}
function Deck_StepsAcross(t, x, y) { { let z = $f(Math.sqrt($f($f(x.x * x.x) + $f(x.y * x.y))));
if (((((z < 9.999999747378752E-06) || (Deck_Gap(t) > 2.5999999046325684)) || (y < (-1.5))) || (y > 0.4000000059604645))) { return false;
}let O = Vector2_op_Subtraction(Vector2_op_Multiply_Vector2_Single(Deck_Kept(t), 0.8999999761581421), t);
return ($f($f(x.x * O.x) + $f(x.y * O.y)) > $f($f(0.699999988079071 * z) * $f(Math.sqrt($f($f(O.x * O.x) + $f(O.y * O.y))))));
}
}
function Deck_StepsTo(t, w, C) { { return Deck_Walked(t, Vector2_op_Subtraction(Deck_Toward(t, Vector2_op_Multiply_Vector2_Single(Deck_Kept(w), 0.8999999761581421), $f(3.200000047683716 * C)), t));
}
}
function Deck_StillHolds(w) { { return (Deck_Gap(w) < 17);
}
}
function Deck_Toward(R, O, S) { { let x = Vector2_op_Subtraction(O, R);
let v = $f(Math.sqrt($f($f(x.x * x.x) + $f(x.y * x.y))));
return (((v <= S) || (v < 9.999999747378752E-05)) ? O : Vector2_op_Addition(R, Vector2_op_Multiply_Vector2_Single(x, $f(S / v))));
}
}
function Deck_Walked(R, x) { { let O = Vector2_op_Addition(R, x);
let T = new Vector2().$new(O.x, $f(O.y - 1.399999976158142));
let v = $f(Math.sqrt($f($f(T.x * T.x) + $f(T.y * T.y))));
if ((v < 0.23999999463558197)) { (O = Vector2_op_Addition(new Vector2().$new(0, 1.399999976158142), Vector2_op_Multiply_Vector2_Single(T, $f(0.23999999463558197 / ((v > 9.999999747378752E-05) ? v : 9.999999747378752E-05)))));
}return O;
}
}
function Deck_WashesUp(t) { { return (Deck_Gap(t) > 140);
}
}
function HerWord_Sound(U) { { if ((((U == null) || (U.length !== 26)) || ($at(U, 0) < 0))) { return false;
}{ let V = 0;
for (; (V < 3); (V = (V + 1 | 0))) { if ((Math.abs($at(U, (1 + V | 0))) > ((V === 1) ? 60000 : 20000000))) { return false;
}if ((((Math.abs($at(U, (4 + V | 0))) > 10000) || (Math.abs($at(U, (7 + V | 0))) > 20000)) || (Math.abs($at(U, (10 + V | 0))) > 20000))) { return false;
}}
}
if ((((((Math.abs($at(U, 13)) > 350) || (Math.abs($at(U, 14)) > 350)) || ($at(U, 15) < 0)) || ($at(U, 15) > 900)) || (Math.abs($at(U, 16)) > 900))) { return false;
}if ((((((((Math.abs($at(U, 17)) > 100) || (Math.abs($at(U, 18)) > 100)) || ($at(U, 19) < 0)) || ($at(U, 19) > 31)) || ($at(U, 20) < 0)) || ($at(U, 20) >= 5)) || ($at(U, 21) < (-1)))) { return false;
}return (((((Math.abs($at(U, 22)) <= 20000000) && (Math.abs($at(U, 23)) <= 20000000)) && ($at(U, 24) >= 0)) && ($at(U, 24) <= 20000)) && (Math.abs($at(U, 25)) <= 20000));
}
}
function LampLine_Goes(W, X, C) { { return Mathf_Clamp01($f(W + (X ? $f(C / 1.2999999523162842) : $f((-C) / 7))));
}
}
function LampLine_Hangs(t, Y, W) { let $1; { return ((W >= 0.44999998807907104) && (($1 = Vector2_op_Subtraction(t, Y), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.0999999046325684));
}
}
function LampLine_HighOf(W) { let $1, $2; { return $f(4 + $f($f(1.75 - 4) * Mathf_Clamp01(($1 = Mathf_Clamp01(W), $2 = $f($f($f($f((-2) * $1) * $1) * $1) + $f($f(3 * $1) * $1)), $f($f(1 * $2) + $f(0 * $f(1 - $2)))))));
}
}
function LampLine_Reaches(t, Z) { let $1; { return (($1 = Vector2_op_Subtraction(t, Z), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142);
}
}
function LongMast_Along(R, O, v) { { let x = Vector2_op_Subtraction(O, R);
let z = $f(Math.sqrt($f($f(x.x * x.x) + $f(x.y * x.y))));
return ((z < 0.0010000000474974513) ? Vector2_op_Addition(R, new Vector2().$new(v, 0)) : Vector2_op_Addition(R, Vector2_op_Multiply_Vector2_Single(x, $f(v / z))));
}
}
function LongMast_Drags(aa, p) { { return LongMast_Along(aa, p, 4.400000095367432);
}
}
function LongMast_HeldBy(aa, ab) { { return LongMast_Along(Vector2_op_Multiply_Vector2_Single(Vector2_op_Addition(aa, ab), 0.5), aa, 2.200000047683716);
}
}
function LongMast_Keeps(t, ab) { let $1; { let v = ($1 = Vector2_op_Subtraction(t, ab), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
let ac = 5.800000190734863;
return LongMast_Along(ab, t, Mathf_Clamp_Single_Single_Single(v, $f(ac - 0.949999988079071), $f(ac + 0.949999988079071)));
}
}
function LongMast_OnItsCrutches(ad, p, ae) { let $1, $2, $3; { return (((($1 = Vector2_op_Subtraction(Vector2_op_Multiply_Vector2_Single(Vector2_op_Addition(ad, p), 0.5), ae), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.299999952316284) || (($2 = Vector2_op_Subtraction(ad, ae), $f(Math.sqrt($f($f($2.x * $2.x) + $f($2.y * $2.y))))) < 1.840000033378601)) || (($3 = Vector2_op_Subtraction(p, ae), $f(Math.sqrt($f($f($3.x * $3.x) + $f($3.y * $3.y))))) < 1.840000033378601));
}
}
function LongMast_Pace(af) { { return (af ? 0.550000011920929 : 1.0499999523162842);
}
}
function LongMast_Reaches(t, ag) { let $1; { return (($1 = Vector2_op_Subtraction(t, ag), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142);
}
}
function OarInHand_GripAt(Q) { { return new Vector2().$new($f(0.23999999463558197 + $f($f($f(Math.sin($f(Q * 0.01745329238474369))) * 0.41999998688697815) / $f(Math.sin(0.6108652353286743)))), $f((-1.9500000476837158) + $f($f(Math.cos($f(Q * 0.01745329238474369))) * 1.5199999809265137)));
}
}
function OarInHand_Push(ah, Q) { { return Mathf_Clamp_Single_Single_Single($f($f(((Math.abs(ah) < 0.05999999865889549) ? 0 : $f(Mathf_Clamp_Single_Single_Single(ah, (-1), 1) * 35)) - Q) / 7), (-1), 1);
}
}
function OarInHand_Trails(Q, ai, u) { { return Mathf_Clamp_Single_Single_Single($f($f(Mathf_Clamp_Single_Single_Single($f($f((-ai) * 55) - $f(u * 130)), (-35), 35) - Q) / 7), (-1), 1);
}
}
function OarInHand_Wanted(ah) { { return ((Math.abs(ah) < 0.05999999865889549) ? 0 : $f(Mathf_Clamp_Single_Single_Single(ah, (-1), 1) * 35));
}
}
function SmallFurnace_Blows(t, aj) { let $1; { return (($1 = Vector2_op_Subtraction(t, aj), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.200000047683716);
}
}
function SmallFurnace_FliesFor(ak, al) { { return $f($f($f(ak * 10) + $f(Math.sqrt($f($f($f($f(ak * 10) * ak) * 10) + $f(19.600000381469727 * ((0.10000000149011612 > al) ? 0.10000000149011612 : al)))))) / 9.800000190734863);
}
}
function SmallFurnace_Goes(am, C) { let $1; { return ($1 = $f(am - $f(0.03999999910593033 * C)), ((0.11999999731779099 > $1) ? 0.11999999731779099 : $1));
}
}
function SmallFurnace_Grows(an, am, C) { let $1; { return ((am < 0.44999998807907104) ? an : ($1 = $f(an + $f(C / 11)), ((1 < $1) ? 1 : $1)));
}
}
function SmallFurnace_Reaches(t, Z) { let $1; { return (($1 = Vector2_op_Subtraction(t, Z), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142);
}
}
function SmallFurnace_Struck(am) { let $1; { return ($1 = $f(am + 0.2199999988079071), ((1 < $1) ? 1 : $1));
}
}
function Mathf_Abs_Single(ao) { { return Math.abs(ao);
}
}
function Mathf_Abs_Int32(ap) { { return Math.abs(ap);
}
}
function Mathf_Clamp_Single_Single_Single(ap, aq, ar) { { if ((ap < aq)) { (ap = aq);
} else { if ((ap > ar)) { (ap = ar);
}}return ap;
}
}
function Mathf_Clamp01(ap) { { if ((ap < 0)) { return 0;
}if ((ap > 1)) { return 1;
}return ap;
}
}
function Mathf_Cos(ao) { { return $f(Math.cos(ao));
}
}
function Mathf_Exp(as_) { { return $f(Math.exp(as_));
}
}
function Mathf_Lerp(at, au, av) { { return $f(at + $f($f(au - at) * Mathf_Clamp01(av)));
}
}
function Mathf_Max_Single_Single(at, au) { { return ((at > au) ? at : au);
}
}
function Mathf_Min_Single_Single(at, au) { { return ((at < au) ? at : au);
}
}
function Mathf_MoveTowards(aw, ax, ay) { { return ((Math.abs($f(ax - aw)) <= ay) ? ax : $f(aw + $f((($f(ax - aw) >= 0) ? 1 : (-1)) * ay)));
}
}
function Mathf_Sign(ao) { { return ((ao >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(ao) { { return $f(Math.sin(ao));
}
}
function Mathf_SmoothStep(R, O, av) { { (av = Mathf_Clamp01(av));
(av = $f($f($f($f((-2) * av) * av) * av) + $f($f(3 * av) * av)));
return $f($f(O * av) + $f(R * $f(1 - av)));
}
}
function Mathf_Sqrt(ao) { { return $f(Math.sqrt(ao));
}
}
function Vector2_Dot(az, aA) { { return $f($f(az.x * aA.x) + $f(az.y * aA.y));
}
}
function Vector2_op_Multiply_Vector2_Single(at, aB) { { return new Vector2().$new($f(at.x * aB), $f(at.y * aB));
}
}
function Vector2_op_Addition(at, au) { { return new Vector2().$new($f(at.x + au.x), $f(at.y + au.y));
}
}
function Vector2_op_Subtraction(at, au) { { return new Vector2().$new($f(at.x - au.x), $f(at.y - au.y));
}
}
function Which_Another(aC) { { return (aC > 40);
}
}
function Which_Of(aD, aE, aF, aG) { { if (aD) { return 0;
}if (((aG < 60) && (!aE || (aF > 60)))) { return 1;
}return ((aE && (aF > 60)) ? 2 : 0);
}
}
export const Crew$ = { Quiet: 3.5999999046325684, fresh: () => new Crew() };
export const Deck$ = { HalfWide: 1.0199999809265137, HalfLong: 1.8200000524520874, MastZ: 1.399999976158142, MastRound: 0.23999999463558197, SeatX: 0.6000000238418579, SeatZ: (-1.4199999570846558), MateX: (-0.6200000047683716), BeamX: 0.949999988079071, BeamZ: 1.1200000047683716, SeatNear: 1.899999976158142, Edge: 1.5, Reach: 0.8500000238418579, Swims: 1.5, Carried: 1.2999999523162842, Rope: 7, RopeWide: 1.149999976158142, RopeHauls: 0.8999999761581421, Climbs: 1.600000023841858, CallsFor: 12, PullReach: 2.0999999046325684, HoldsFast: 17, Strides: 3.200000047683716, Draws: 3.5, Lifts: 0.8999999761581421, Waits: 2.5, Washed: 140, NearHer: 18, Elbow: 0.5, TiedReach: 2.5999999046325684, TiedAim: 0.699999988079071, LooksBackAfter: 2.200000047683716, LooksBack: 1.7999999523162842, LooksOpen: 0.10000000149011612, make: (...a) => new Deck().$new(...a), NearTheOar: Deck_NearTheOar, SeatOf: Deck_SeatOf, Forward: Deck_Forward, BeamOf: Deck_BeamOf, Kept: Deck_Kept, Walked: Deck_Walked, Aside: Deck_Aside, Over: Deck_Over, Leaning: Deck_Leaning, FallsIn: Deck_FallsIn, Boards: Deck_Boards, StepsAcross: Deck_StepsAcross, BoardsAt: Deck_BoardsAt, Hauls: Deck_Hauls, ClimbsOut: Deck_ClimbsOut, HoldsTheRope: Deck_HoldsTheRope, Hauled: Deck_Hauled, AtTheStern: Deck_AtTheStern, StillHolds: Deck_StillHolds, StepsTo: Deck_StepsTo, Drawn: Deck_Drawn, LiftsOut: Deck_LiftsOut, CallsForAHand: Deck_CallsForAHand, Beside: Deck_Beside, WashesUp: Deck_WashesUp, LooksAhead: Deck_LooksAhead };
export const OarInHand$ = { Whole: 35, Least: 0.05999999865889549, Eases: 7, Meets: 55, Holds: 130, Grip: 1.5199999809265137, GripHigh: 0.5600000023841858, From: (-1.9500000476837158), ToTheSeat: 0.23999999463558197, Swings: 0.41999998688697815, Wanted: OarInHand_Wanted, Push: OarInHand_Push, Trails: OarInHand_Trails, GripAt: OarInHand_GripAt };
export const LongMast$ = { Long: 4.400000095367432, Takes: 1.899999976158142, Near: 2.299999952316284, AlonePace: 0.550000011920929, TwoPace: 1.0499999523162842, Gives: 0.949999988079071, InHand: 0.699999988079071, Beside: 0.25999999046325684, Drags: LongMast_Drags, HeldBy: LongMast_HeldBy, Pace: LongMast_Pace, Keeps: LongMast_Keeps, Reaches: LongMast_Reaches, OnItsCrutches: LongMast_OnItsCrutches };
export const LampLine$ = { Takes: 1.899999976158142, Under: 2.0999999046325684, Falls: 1.2999999523162842, Rises: 7, Holds: 0.44999998807907104, High: 4, Low: 1.75, Goes: LampLine_Goes, HighOf: LampLine_HighOf, Reaches: LampLine_Reaches, Hangs: LampLine_Hangs };
export const SmallFurnace$ = { Reach: 1.899999976158142, AtTheMouth: 2.200000047683716, Stroke: 0.2199999988079071, Cools: 0.03999999910593033, Hot: 0.44999998807907104, Ready: 0.800000011920929, Grown: 11, Beat: 0.6000000238418579, Speed: 10, Falls: 9.800000190734863, Dark: 0.11999999731779099, Strokes: 4, Struck: SmallFurnace_Struck, Goes: SmallFurnace_Goes, Grows: SmallFurnace_Grows, Reaches: SmallFurnace_Reaches, Blows: SmallFurnace_Blows, FliesFor: SmallFurnace_FliesFor };
export const HerWord$ = { Long: 26, At: 1, Turn: 4, Goes: 7, Oar: 14, Sheet: 15, Boom: 16, Is: 19, Leg: 20, Over: 25, Furled: 16, Sound: HerWord_Sound };
export const Which$ = { Near: 60, Same: 40, Stays: 0, Joins: 1, Fresh: 2, Of: Which_Of, Another: Which_Another };
export const Vector2$ = { fresh: () => new Vector2() };
export const Afloat$ = { Step: 0.02500000037252903, SheetRate: 30, Gathered: 0.14000000059604645, Lowers: 0.550000011920929, Hoists: 0.3499999940395355, ShoalFrom: 0.20000000298023224, ShoalTo: 3.200000047683716, LeastSea: 0.15000000596046448, Asks: 2, ToHome: 0, Out: 1, HomeFromFurther: 2, MostFurther: 2, OutAnew: 4, Legs: 5, Clear: 40, Points: 240, Draws: 1.5, DrawsNear: 5, LongestLine: 25, fresh: () => new Afloat() };
export const Crew_One$ = { fresh: () => new Crew_One() };
