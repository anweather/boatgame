const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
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
function Deck_Boards(t, w, x) { { let y = $f(Math.sqrt($f($f(w.x * w.x) + $f(w.y * w.y))));
if (((((y < 9.999999747378752E-06) || (Deck_Gap(t) > 0.8500000238418579)) || (x < (-1.5))) || (x > 1.75))) { return false;
}let z = Deck_Kept(t);
return ((Deck_Gap(t) < 0.05000000074505806) || (Vector2_Dot(w, Vector2_op_Subtraction(Vector2_op_Multiply_Vector2_Single(z, 0.8999999761581421), t)) > 0));
}
}
function Deck_BoardsAt(t) { { return new Vector2().$new($f(Deck_Kept(t).x * 0.9200000166893005), $f(Deck_Kept(t).y * 0.9399999976158142));
}
}
function Deck_CallsForAHand(A) { { return (Deck_Gap(A) < 4);
}
}
function Deck_CanPull(B, A) { let $1; { return ((($1 = Vector2_op_Subtraction(B, A), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.0999999046325684) && (Deck_Gap(A) < 1.600000023841858));
}
}
function Deck_ClimbsOut(C) { { return (C > 1.600000023841858);
}
}
function Deck_FallsIn(D) { { return (D > 0.800000011920929);
}
}
function Deck_Forward(t) { { return (t.y > 0.699999988079071);
}
}
function Deck_Gap(t) { let $1; { return ($1 = Vector2_op_Subtraction(t, Deck_Kept(t)), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y)))));
}
}
function Deck_Hauled(t, E) { let $1, $2; { return new Vector2().$new(($1 = t.x, ((Math.abs($f(0 - $1)) <= E) ? 0 : $f($1 + $f((($f(0 - $1) >= 0) ? 1 : (-1)) * E)))), ($2 = $f(t.y + $f(0.8999999761581421 * E)), (((-2.070000171661377) < $2) ? (-2.070000171661377) : $2)));
}
}
function Deck_Hauls(C, F, t, E) { let $1; { return ((F && (Deck_Gap(t) < 0.8500000238418579)) ? $f(C + E) : ($1 = $f(C - E), ((0 > $1) ? 0 : $1)));
}
}
function Deck_HoldsTheRope(t) { { return (((Math.abs(t.x) < 1.149999976158142) && (t.y < (-1.7200000286102295))) && (t.y > (-8.819999694824219)));
}
}
function Deck_Kept(t) { { return new Vector2().$new(Mathf_Clamp_Single_Single_Single(t.x, (-1.0199999809265137), 1.0199999809265137), Mathf_Clamp_Single_Single_Single(t.y, (-1.8200000524520874), 1.8200000524520874));
}
}
function Deck_Leaning(D, G, E) { let $1; { return (((G.x === 0) && (G.y === 0)) ? ($1 = $f(D - $f(E * 2)), ((0 > $1) ? 0 : $1)) : $f(D + E));
}
}
function Deck_LooksAhead(H, I, J, K, E) { { if ((K < 2.200000047683716)) { return H;
}let L = $f(I + $f(0.10000000149011612 * Mathf_Clamp_Single_Single_Single(J, (-1), 1)));
return $f(L + $f($f(H - L) * $f(Math.exp($f((-1.7999999523162842) * E)))));
}
}
function Deck_NearTheOar(t) { let $1, $2; { return ((($1 = Vector2_op_Subtraction(t, new Vector2().$new(0.6000000238418579, (-1.4199999570846558))), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142) || (($2 = Vector2_op_Subtraction(t, new Vector2().$new((-0.6200000047683716), (-1.4199999570846558))), $f(Math.sqrt($f($f($2.x * $2.x) + $f($2.y * $2.y))))) < 1.899999976158142));
}
}
function Deck_Over(t) { { let q = $f(Math.abs(t.x) - 1.0199999809265137);
let M = $f(Math.abs(t.y) - 1.8200000524520874);
return new Vector2().$new(((q > 0.004000000189989805) ? ((t.x >= 0) ? 1 : (-1)) : 0), ((M > 0.004000000189989805) ? ((t.y >= 0) ? 1 : (-1)) : 0));
}
}
function Deck_SeatOf(N) { { return new Vector2().$new((N ? 0.6000000238418579 : (-0.6200000047683716)), (-1.4199999570846558));
}
}
function Deck_StepsAcross(t, w, x) { { let y = $f(Math.sqrt($f($f(w.x * w.x) + $f(w.y * w.y))));
if (((((y < 9.999999747378752E-06) || (Deck_Gap(t) > 2.5999999046325684)) || (x < (-1.5))) || (x > 0.4000000059604645))) { return false;
}let L = Vector2_op_Subtraction(Vector2_op_Multiply_Vector2_Single(Deck_Kept(t), 0.8999999761581421), t);
return ($f($f(w.x * L.x) + $f(w.y * L.y)) > $f($f(0.699999988079071 * y) * $f(Math.sqrt($f($f(L.x * L.x) + $f(L.y * L.y))))));
}
}
function Deck_Walked(O, w) { { let L = Vector2_op_Addition(O, w);
let P = new Vector2().$new(L.x, $f(L.y - 1.399999976158142));
let v = $f(Math.sqrt($f($f(P.x * P.x) + $f(P.y * P.y))));
if ((v < 0.23999999463558197)) { (L = Vector2_op_Addition(new Vector2().$new(0, 1.399999976158142), Vector2_op_Multiply_Vector2_Single(P, $f(0.23999999463558197 / ((v > 9.999999747378752E-05) ? v : 9.999999747378752E-05)))));
}return L;
}
}
function Deck_WashesUp(t) { { return (Deck_Gap(t) > 140);
}
}
function HerWord_Sound(Q) { { if ((((Q == null) || (Q.length !== 26)) || ($at(Q, 0) < 0))) { return false;
}{ let R = 0;
for (; (R < 3); (R = (R + 1 | 0))) { if ((Math.abs($at(Q, (1 + R | 0))) > ((R === 1) ? 60000 : 20000000))) { return false;
}if ((((Math.abs($at(Q, (4 + R | 0))) > 10000) || (Math.abs($at(Q, (7 + R | 0))) > 20000)) || (Math.abs($at(Q, (10 + R | 0))) > 20000))) { return false;
}}
}
if ((((((Math.abs($at(Q, 13)) > 350) || (Math.abs($at(Q, 14)) > 350)) || ($at(Q, 15) < 0)) || ($at(Q, 15) > 900)) || (Math.abs($at(Q, 16)) > 900))) { return false;
}if ((((((((Math.abs($at(Q, 17)) > 100) || (Math.abs($at(Q, 18)) > 100)) || ($at(Q, 19) < 0)) || ($at(Q, 19) > 15)) || ($at(Q, 20) < 0)) || ($at(Q, 20) > 1)) || ($at(Q, 21) < (-1)))) { return false;
}return (((((Math.abs($at(Q, 22)) <= 20000000) && (Math.abs($at(Q, 23)) <= 20000000)) && ($at(Q, 24) >= 0)) && ($at(Q, 24) <= 20000)) && (Math.abs($at(Q, 25)) <= 20000));
}
}
function Mathf_Abs_Single(S) { { return Math.abs(S);
}
}
function Mathf_Abs_Int32(T) { { return Math.abs(T);
}
}
function Mathf_Clamp_Single_Single_Single(T, U, V) { { if ((T < U)) { (T = U);
} else { if ((T > V)) { (T = V);
}}return T;
}
}
function Mathf_Exp(W) { { return $f(Math.exp(W));
}
}
function Mathf_Max_Single_Single(X, Y) { { return ((X > Y) ? X : Y);
}
}
function Mathf_Min_Single_Single(X, Y) { { return ((X < Y) ? X : Y);
}
}
function Mathf_MoveTowards(Z, aa, ab) { { return ((Math.abs($f(aa - Z)) <= ab) ? aa : $f(Z + $f((($f(aa - Z) >= 0) ? 1 : (-1)) * ab)));
}
}
function Mathf_Sign(S) { { return ((S >= 0) ? 1 : (-1));
}
}
function Mathf_Sqrt(S) { { return $f(Math.sqrt(S));
}
}
function Vector2_Dot(ac, ad) { { return $f($f(ac.x * ad.x) + $f(ac.y * ad.y));
}
}
function Vector2_op_Multiply_Vector2_Single(X, ae) { { return new Vector2().$new($f(X.x * ae), $f(X.y * ae));
}
}
function Vector2_op_Addition(X, Y) { { return new Vector2().$new($f(X.x + Y.x), $f(X.y + Y.y));
}
}
function Vector2_op_Subtraction(X, Y) { { return new Vector2().$new($f(X.x - Y.x), $f(X.y - Y.y));
}
}
function Which_Another(af) { { return (af > 40);
}
}
function Which_Of(ag, ah, ai, aj) { { if (ag) { return 0;
}if (((aj < 60) && (!ah || (ai > 60)))) { return 1;
}return ((ah && (ai > 60)) ? 2 : 0);
}
}
export const Crew$ = { Quiet: 3.5999999046325684, fresh: () => new Crew() };
export const Deck$ = { HalfWide: 1.0199999809265137, HalfLong: 1.8200000524520874, MastZ: 1.399999976158142, MastRound: 0.23999999463558197, SeatX: 0.6000000238418579, SeatZ: (-1.4199999570846558), MateX: (-0.6200000047683716), BeamX: 0.949999988079071, BeamZ: 1.1200000047683716, SeatNear: 1.899999976158142, Edge: 0.800000011920929, Reach: 0.8500000238418579, Swims: 1.5, Carried: 1.2999999523162842, Rope: 7, RopeWide: 1.149999976158142, RopeHauls: 0.8999999761581421, Climbs: 1.600000023841858, CallsFor: 4, Pulls: 0.699999988079071, PullReach: 2.0999999046325684, PullStands: 1.600000023841858, Washed: 140, Elbow: 0.5, TiedReach: 2.5999999046325684, TiedAim: 0.699999988079071, LooksBackAfter: 2.200000047683716, LooksBack: 1.7999999523162842, LooksOpen: 0.10000000149011612, make: (...a) => new Deck().$new(...a), NearTheOar: Deck_NearTheOar, SeatOf: Deck_SeatOf, Forward: Deck_Forward, BeamOf: Deck_BeamOf, Kept: Deck_Kept, Walked: Deck_Walked, Aside: Deck_Aside, Over: Deck_Over, Leaning: Deck_Leaning, FallsIn: Deck_FallsIn, Boards: Deck_Boards, StepsAcross: Deck_StepsAcross, BoardsAt: Deck_BoardsAt, Hauls: Deck_Hauls, ClimbsOut: Deck_ClimbsOut, HoldsTheRope: Deck_HoldsTheRope, Hauled: Deck_Hauled, AtTheStern: Deck_AtTheStern, CanPull: Deck_CanPull, CallsForAHand: Deck_CallsForAHand, WashesUp: Deck_WashesUp, LooksAhead: Deck_LooksAhead };
export const HerWord$ = { Long: 26, At: 1, Turn: 4, Goes: 7, Oar: 14, Sheet: 15, Boom: 16, Is: 19, Leg: 20, Over: 25, Sound: HerWord_Sound };
export const Which$ = { Near: 60, Same: 40, Stays: 0, Joins: 1, Fresh: 2, Of: Which_Of, Another: Which_Another };
export const Vector2$ = { fresh: () => new Vector2() };
export const Crew_One$ = { fresh: () => new Crew_One() };
