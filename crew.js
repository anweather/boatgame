const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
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
function Deck_CanPull(A, B) { let $1; { return ((($1 = Vector2_op_Subtraction(A, B), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 2.0999999046325684) && (Deck_Gap(B) < 1.600000023841858));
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
function Deck_LeanFor(G, H, I, J, K, L) { { let M = $f(Math.sin($f(J * 0.01745329238474369)));
let o = $f(Math.cos($f(J * 0.01745329238474369)));
let N = new Vector2().$new($f(I.x - $f(M * K)), $f(I.y - $f(o * K)));
let O = new Vector2().$new($f(I.x + $f(M * K)), $f(I.y + $f(o * K)));
if ((N.x > O.x)) { let p = N;
(N = O);
(O = p);
}
let P = Deck_Past(G, H, O, 1);
let Q = Deck_Past(G, H, N, (-1));
if (((P <= 0) || (Q >= 0))) { return 0;
}let R = ((L > 0.05000000074505806) ? (P < $f((-Q) + 1.2000000476837158)) : ((L < (-0.05000000074505806)) ? (P < $f((-Q) - 1.2000000476837158)) : (P <= (-Q))));
return Mathf_Clamp_Single_Single_Single((R ? P : Q), (-1.399999976158142), 1.399999976158142);
}
}
function Deck_Leaning(D, S, E) { let $1; { return (((S.x === 0) && (S.y === 0)) ? ($1 = $f(D - $f(E * 2)), ((0 > $1) ? 0 : $1)) : $f(D + E));
}
}
function Deck_LooksAhead(T, H, U, V, E) { { if ((V < 2.200000047683716)) { return T;
}let W = $f(H + $f(0.10000000149011612 * Mathf_Clamp_Single_Single_Single(U, (-1), 1)));
return $f(W + $f($f(T - W) * $f(Math.exp($f((-1.7999999523162842) * E)))));
}
}
function Deck_NearTheOar(t) { let $1, $2; { return ((($1 = Vector2_op_Subtraction(t, new Vector2().$new(0.6000000238418579, (-1.4199999570846558))), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) < 1.899999976158142) || (($2 = Vector2_op_Subtraction(t, new Vector2().$new((-0.6200000047683716), (-1.4199999570846558))), $f(Math.sqrt($f($f($2.x * $2.x) + $f($2.y * $2.y))))) < 1.899999976158142));
}
}
function Deck_Over(t) { { let q = $f(Math.abs(t.x) - 1.0199999809265137);
let X = $f(Math.abs(t.y) - 1.8200000524520874);
return new Vector2().$new(((q > 0.004000000189989805) ? ((t.x >= 0) ? 1 : (-1)) : 0), ((X > 0.004000000189989805) ? ((t.y >= 0) ? 1 : (-1)) : 0));
}
}
function Deck_Past(G, H, Y, Z) { { let v = $f(Y.y - G.y);
if (((v < 0.05000000074505806) || (H.y < 0.05000000074505806))) { return 0;
}let aa = $f($f(Y.x + $f(Z * 0.05000000074505806)) - $f(v * $f($f(H.x / H.y) - $f(Z * 0.12999999523162842))));
return $f(aa - G.x);
}
}
function Deck_SeatOf(ab) { { return new Vector2().$new((ab ? 0.6000000238418579 : (-0.6200000047683716)), (-1.4199999570846558));
}
}
function Deck_Walked(ac, w) { { let W = Vector2_op_Addition(ac, w);
let I = new Vector2().$new(W.x, $f(W.y - 1.399999976158142));
let v = $f(Math.sqrt($f($f(I.x * I.x) + $f(I.y * I.y))));
if ((v < 0.23999999463558197)) { (W = Vector2_op_Addition(new Vector2().$new(0, 1.399999976158142), Vector2_op_Multiply_Vector2_Single(I, $f(0.23999999463558197 / ((v > 9.999999747378752E-05) ? v : 9.999999747378752E-05)))));
}return W;
}
}
function Deck_WashesUp(t) { { return (Deck_Gap(t) > 140);
}
}
function HerWord_Sound(ad) { { if ((((ad == null) || (ad.length !== 26)) || ($at(ad, 0) < 0))) { return false;
}{ let ae = 0;
for (; (ae < 3); (ae = (ae + 1 | 0))) { if ((Math.abs($at(ad, (1 + ae | 0))) > ((ae === 1) ? 60000 : 20000000))) { return false;
}if ((((Math.abs($at(ad, (4 + ae | 0))) > 10000) || (Math.abs($at(ad, (7 + ae | 0))) > 20000)) || (Math.abs($at(ad, (10 + ae | 0))) > 20000))) { return false;
}}
}
if ((((((Math.abs($at(ad, 13)) > 350) || (Math.abs($at(ad, 14)) > 350)) || ($at(ad, 15) < 0)) || ($at(ad, 15) > 900)) || (Math.abs($at(ad, 16)) > 900))) { return false;
}if ((((((((Math.abs($at(ad, 17)) > 100) || (Math.abs($at(ad, 18)) > 100)) || ($at(ad, 19) < 0)) || ($at(ad, 19) > 15)) || ($at(ad, 20) < 0)) || ($at(ad, 20) > 1)) || ($at(ad, 21) < (-1)))) { return false;
}return (((((Math.abs($at(ad, 22)) <= 20000000) && (Math.abs($at(ad, 23)) <= 20000000)) && ($at(ad, 24) >= 0)) && ($at(ad, 24) <= 20000)) && (Math.abs($at(ad, 25)) <= 20000));
}
}
function Mathf_Abs_Single(af) { { return Math.abs(af);
}
}
function Mathf_Abs_Int32(ag) { { return Math.abs(ag);
}
}
function Mathf_Clamp_Single_Single_Single(ag, ah, ai) { { if ((ag < ah)) { (ag = ah);
} else { if ((ag > ai)) { (ag = ai);
}}return ag;
}
}
function Mathf_Cos(af) { { return $f(Math.cos(af));
}
}
function Mathf_Exp(aj) { { return $f(Math.exp(aj));
}
}
function Mathf_Max_Single_Single(ak, al) { { return ((ak > al) ? ak : al);
}
}
function Mathf_Min_Single_Single(ak, al) { { return ((ak < al) ? ak : al);
}
}
function Mathf_MoveTowards(am, an, ao) { { return ((Math.abs($f(an - am)) <= ao) ? an : $f(am + $f((($f(an - am) >= 0) ? 1 : (-1)) * ao)));
}
}
function Mathf_Sign(af) { { return ((af >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(af) { { return $f(Math.sin(af));
}
}
function Vector2_Dot(ap, aq) { { return $f($f(ap.x * aq.x) + $f(ap.y * aq.y));
}
}
function Vector2_op_Multiply_Vector2_Single(ak, ar) { { return new Vector2().$new($f(ak.x * ar), $f(ak.y * ar));
}
}
function Vector2_op_Addition(ak, al) { { return new Vector2().$new($f(ak.x + al.x), $f(ak.y + al.y));
}
}
function Vector2_op_Subtraction(ak, al) { { return new Vector2().$new($f(ak.x - al.x), $f(ak.y - al.y));
}
}
function Which_Another(as_) { { return (as_ > 40);
}
}
function Which_Of(at, au, av, aw) { { if (at) { return 0;
}if (((aw < 60) && (!au || (av > 60)))) { return 1;
}return ((au && (av > 60)) ? 2 : 0);
}
}
export const Crew$ = { Quiet: 3.5999999046325684, fresh: () => new Crew() };
export const Deck$ = { HalfWide: 1.0199999809265137, HalfLong: 1.8200000524520874, MastZ: 1.399999976158142, MastRound: 0.23999999463558197, SeatX: 0.6000000238418579, SeatZ: (-1.4199999570846558), MateX: (-0.6200000047683716), BeamX: 0.949999988079071, BeamZ: 1.1200000047683716, SeatNear: 1.899999976158142, Edge: 0.800000011920929, Reach: 0.8500000238418579, Swims: 1.5, Carried: 1.2999999523162842, Rope: 7, RopeWide: 1.149999976158142, RopeHauls: 0.8999999761581421, Climbs: 1.600000023841858, Pulls: 0.699999988079071, PullReach: 2.0999999046325684, PullStands: 1.600000023841858, Washed: 140, Elbow: 0.5, LeansMost: 1.399999976158142, LooksPast: 0.12999999523162842, LooksBackAfter: 2.200000047683716, LooksBack: 1.7999999523162842, LooksOpen: 0.10000000149011612, make: (...a) => new Deck().$new(...a), NearTheOar: Deck_NearTheOar, SeatOf: Deck_SeatOf, Forward: Deck_Forward, BeamOf: Deck_BeamOf, Kept: Deck_Kept, Walked: Deck_Walked, Aside: Deck_Aside, Over: Deck_Over, Leaning: Deck_Leaning, FallsIn: Deck_FallsIn, Boards: Deck_Boards, BoardsAt: Deck_BoardsAt, Hauls: Deck_Hauls, ClimbsOut: Deck_ClimbsOut, HoldsTheRope: Deck_HoldsTheRope, Hauled: Deck_Hauled, AtTheStern: Deck_AtTheStern, CanPull: Deck_CanPull, WashesUp: Deck_WashesUp, LooksAhead: Deck_LooksAhead, LeanFor: Deck_LeanFor };
export const HerWord$ = { Long: 26, At: 1, Turn: 4, Goes: 7, Oar: 14, Sheet: 15, Boom: 16, Is: 19, Leg: 20, Over: 25, Sound: HerWord_Sound };
export const Which$ = { Near: 60, Same: 40, Stays: 0, Joins: 1, Fresh: 2, Of: Which_Of, Another: Which_Another };
export const Vector2$ = { fresh: () => new Vector2() };
export const Crew_One$ = { fresh: () => new Crew_One() };
