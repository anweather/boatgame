const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
class Beach {
  constructor() { this.atFirst = 0; this.groundAt = null; this.hand = new HandTaught(); this.held = (-1); this.lays = false; this.length = 0; this.level = 0; this.looked = (-1); this.mastForward = 0; this.mended = false; this.on = new Vector3(); this.raft = null; this.said = null; this.site = new Vector3(); this.thick = 0; this.things = null; this.tooEarly = 0; }
  $new(a, b, c, d, e, f, g) { let $1; { (this.raft = new RaftBuilding().$new(a));
(this.atFirst = a);
(this.site = new Vector3().$new_Single_Single_Single(b, 0, c));
(this.thick = d);
(this.length = e);
(this.mastForward = f);
(this.things = $made((g.length / 8 | 0), () => null));
(this.said = $made(Math.imul(this.things.length, 9), () => 0));
{ let h = 0;
for (; (h < this.things.length); (h = (h + 1 | 0))) { let i = Math.imul(h, 8);
let j = ($at(g, i) > 1.5);
$put(this.things, h, ($1 = new Beach_Thing(), ($1.kind = (j ? 2 : 1)), ($1.at = new Vector3().$new_Single_Single_Single($at(g, (i + 1 | 0)), $at(g, (i + 2 | 0)), $at(g, (i + 3 | 0)))), ($1.turn = new Quaternion().$new($at(g, (i + 4 | 0)), $at(g, (i + 5 | 0)), $at(g, (i + 6 | 0)), $at(g, (i + 7 | 0)))), ($1.round = (j ? 0.12999999523162842 : $f(d * 0.5))), ($1.half = (j ? 2 : $f(e * 0.5))), $1));
}
}
}
return this; }
  Carries(k, l, m, n) { let $1, $2; { let o = $at(this.things, this.held);
(o.at = (this.mended ? PartInHands_InSightAt(k, Quaternion_LookRotation_Vector3_Vector3(l, Vector3_get_up())) : PartInHands_At(k, m)));
(o.turn = PartInHands_Across(m));
let p = (o.kind === 1);
if (($1 = this.raft, $2 = o.kind, (($2 === 1) ? !($1.LogsPlaced >= 6) : (($2 === 2) && ($1.LogsPlaced >= 6))))) { (this.on = this.Place(o.kind));
(this.lays = CastawayPlaces_Lays(p, new Vector3().$new_Single_Single_Single(k.x, 0, k.z), this.site, this.on, k, l, 2, this.mended));
}
if (n) { return;
}(o.held = false);
(this.held = (-1));
if ((this.lays && this.raft.Lay(o.kind))) { (o.laid = true);
return;
}
if ((!p && CastawayPlaces_Within(k, this.site, 3.5999999046325684))) { (this.tooEarly = (this.tooEarly + 1 | 0));
}(o.falls = true);
(o.speed = 0);
}
}
  Falls(o, q) { let $3, $4; { const r = (s) => { let $1, $2; { return ($1 = $f(this.groundAt(s.x, s.z) + $f(o.round * 0.8399999737739563)), $2 = $f($f(this.level + $f(o.round * 0.3499999940395355)) - 0.10000000149011612), (($1 > $2) ? $1 : $2));
}
};
let t = o.Way;
(t.y = 0);
(t = t.normalized);
let u = r(Vector3_op_Subtraction(o.at, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(t.$copy(), o.half), 0.800000011920929)));
let v = r(Vector3_op_Addition(o.at, Vector3_op_Multiply_Vector3_Single(Vector3_op_Multiply_Vector3_Single(t.$copy(), o.half), 0.800000011920929)));
let w = ($3 = $f($f(u + v) * 0.5), $4 = r(o.at), (($3 > $4) ? $3 : $4));
(o.speed = $f(o.speed + $f(9.8100004196167 * q)));
(o.at = new Vector3().$new_Single_Single_Single(o.at.x, $f(o.at.y - $f(o.speed * q)), o.at.z));
let x = Quaternion_LookRotation_Vector3_Vector3(new Vector3().$new_Single_Single_Single($f($f(t.x * o.half) * 1.600000023841858), $f(v - u), $f($f(t.z * o.half) * 1.600000023841858)), Vector3_get_up());
(o.turn = Quaternion_Slerp(o.turn, x, $f(1 - $f(Math.exp($f((-q) * 9))))));
if ((o.at.y > w)) { return;
}(o.at = new Vector3().$new_Single_Single_Single(o.at.x, w, o.at.z));
(o.turn = x);
(o.speed = 0);
(o.falls = false);
}
}
  Finds(k, l, y) { let $1, $2, $3, $4; { let z = 3.4028234663852886E+38;
{ let h = 0;
for (; (h < this.things.length); (h = (h + 1 | 0))) { let A, B; let o = $at(this.things, h);
if (o.laid) { continue;
}let C = Vector3_op_Multiply_Vector3_Single(o.Way, o.half);
if (!($3 = PartInHands_Toward(k, l, Vector3_op_Subtraction(o.at, C), Vector3_op_Addition(o.at, C), 3.200000047683716, ($1 = { v: null }), ($2 = { v: null })), (A = $1.v), (B = $2.v), $3)) { continue;
}let D = ($4 = Vector3_op_Subtraction(A, k), $f(Math.sqrt($f($f($f($4.x * $4.x) + $f($4.y * $4.y)) + $f($4.z * $4.z)))));
if (((B > $f(0.30000001192092896 + o.round)) || (D >= z))) { continue;
}(z = D);
(this.looked = h);
(this.on = A);
}
}
if (((this.looked < 0) || !y)) { return;
}(this.held = this.looked);
($at(this.things, this.held).held = true);
($at(this.things, this.held).falls = false);
}
}
  get Foot() { { return this.Place(2);
}
}
  Place(E) { { return ((E === 1) ? this.PlaceOf(this.raft.LogsPlaced, 0) : Vector3_op_Addition(new Vector3().$new_Single_Single_Single(this.site.x, this.level, this.site.z), RaftBuilding_SocketAt(this.thick, this.mastForward)));
}
}
  PlaceOf(p, F) { { return new Vector3().$new_Single_Single_Single($f(this.site.x + $f($f($f($at(RaftBuilding_FromOutside, p)) - 2.5) * this.thick)), this.level, $f(this.site.z + $f(F * this.length)));
}
}
  Say() { { { let h = 0;
for (; (h < this.things.length); (h = (h + 1 | 0))) { let o = $at(this.things, h);
let i = Math.imul(h, 9);
$put(this.said, i, o.at.x);
$put(this.said, (i + 1 | 0), o.at.y);
$put(this.said, (i + 2 | 0), o.at.z);
$put(this.said, (i + 3 | 0), o.turn.x);
$put(this.said, (i + 4 | 0), o.turn.y);
$put(this.said, (i + 5 | 0), o.turn.z);
$put(this.said, (i + 6 | 0), o.turn.w);
$put(this.said, (i + 7 | 0), (o.laid ? 2 : (o.held ? 1 : 0)));
$put(this.said, (i + 8 | 0), ((o.kind === 2) ? 2 : 1));
}
}
}
}
  ShowsGaps(o, G) { let $1, $2; { return (($1 = this.raft, $2 = this.mended, (!(($1.LogsPlaced >= 6) && $1.MastPlaced) && ((this.held >= 0) ? (!($1.LogsPlaced >= 6) || $2) : ($2 && ($1.LogsPlaced > this.atFirst))))) && CastawayPlaces_Within(new Vector3().$new_Single_Single_Single(o, 0, G), this.site, 25));
}
}
  Step(H, I, J, K, L, M, m, y, n, N, O, q) { { (this.level = O);
let k = new Vector3().$new_Single_Single_Single(H, I, J);
let l = new Vector3().$new_Single_Single_Single(K, L, M);
(this.looked = (-1));
(this.lays = false);
if (((this.held < 0) && N)) { this.Finds(k, l, y);
} else { if ((this.held >= 0)) { this.Carries(k, l, m, (n && N));
}}this.hand.Step((this.held >= 0), k);
{ let h = 0;
for (; (h < this.things.length); (h = (h + 1 | 0))) { if ($at(this.things, h).falls) { this.Falls($at(this.things, h), q);
}}}
this.Say();
}
}
  get Whole() { let $1; { return ($1 = this.raft, (($1.LogsPlaced >= 6) && $1.MastPlaced));
}
}
}
class Beach_Thing {
  constructor() { this.at = new Vector3(); this.falls = false; this.half = 0; this.held = false; this.kind = 0; this.laid = false; this.round = 0; this.speed = 0; this.turn = new Quaternion(); }
  get Way() { { return Quaternion_op_Multiply_Quaternion_Vector3(this.turn, Vector3_get_forward());
}
}
}
class Greeter {
  constructor() { this.free = null; this.people = null; this.rule = null; }
  Clear() { { (this.people.length = 0);
(this.free.length = 0);
}
}
  $new() { { (this.rule = new HandFirst());
(this.people = []);
(this.free = []);
}
return this; }
  Stands(o, G, P) { { this.people.push(new Vector2().$new(o, G));
this.free.push(P);
}
}
  Step(o, G, Q) { { return this.rule.Step(this.people, this.free, new Vector2().$new(o, G), Q);
}
}
}
class HandFirst {
  constructor() { this.Holds = (-1); this.Met = false; this.spoke = (-1); }
  Step(R, N, S, Q) { let $1, $2, $3; { if (this.Met) { return (-1);
}if (((this.Holds >= 0) && (((this.Holds >= R.length) || !$at(N, this.Holds)) || (($1 = Vector2_op_Subtraction($at(R, this.Holds), S), $f(Math.sqrt($f($f($1.x * $1.x) + $f($1.y * $1.y))))) > 12)))) { (this.Holds = (-1));
}if ((((((this.Holds < 0) && (this.spoke >= 0)) && (this.spoke < R.length)) && $at(N, this.spoke)) && (($2 = Vector2_op_Subtraction($at(R, this.spoke), S), $f(Math.sqrt($f($f($2.x * $2.x) + $f($2.y * $2.y))))) <= 12))) { (this.Holds = this.spoke);
}if ((this.Holds < 0)) { let T = 5;
{ let h = 0;
for (; (h < R.length); (h = (h + 1 | 0))) { let D = ($3 = Vector2_op_Subtraction($at(R, h), S), $f(Math.sqrt($f($f($3.x * $3.x) + $f($3.y * $3.y)))));
if ((!$at(N, h) || (D >= T))) { continue;
}(T = D);
(this.Holds = h);
}
}
}
if (((this.Holds < 0) || !Q)) { return this.Holds;
}(this.Met = true);
let U = this.Holds;
(this.Holds = (-1));
return U;
}
}
}
class HandTaught {
  constructor() { this.Knows = false; this.carrying = false; this.gone = 0; this.last = new Vector3(); }
  Step(V, W) { let $1; { if (this.Knows) { return;
}if (!V) { (this.gone = 0);
} else { if (this.carrying) { (this.gone = $f(this.gone + ($1 = Vector3_op_Subtraction(W, this.last), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))))));
}}(this.carrying = V);
(this.last = W);
(this.Knows = (this.gone >= 2));
}
}
}
class RaftBuilding {
  constructor() { this.LogsPlaced = 0; this.MastPlaced = false; }
  Lay(E) { { if (!((E === 1) ? !(this.LogsPlaced >= 6) : ((E === 2) && (this.LogsPlaced >= 6)))) { return false;
}if ((E === 1)) { (this.LogsPlaced = (this.LogsPlaced + 1 | 0));
} else { (this.MastPlaced = true);
}return true;
}
}
  get LogsAllIn() { { return (this.LogsPlaced >= 6);
}
}
  $new(a) { { (this.LogsPlaced = a);
}
return this; }
  ShowsWhatIsMissing(V, X, Y) { { return (!((this.LogsPlaced >= 6) && this.MastPlaced) && (V ? (!(this.LogsPlaced >= 6) || X) : (X && (this.LogsPlaced > Y))));
}
}
  Takes(E) { { return ((E === 1) ? !(this.LogsPlaced >= 6) : ((E === 2) && (this.LogsPlaced >= 6)));
}
}
  get Whole() { { return ((this.LogsPlaced >= 6) && this.MastPlaced);
}
}
}
class Quaternion {
  constructor() { this.w = 0; this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Quaternion(); o.w = this.w; o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(o, Z, G, aa) { { (this.x = o);
(this.y = Z);
(this.z = G);
(this.w = aa);
}
return this; }
}
class Vector2 {
  constructor() { this.x = 0; this.y = 0; }
  $copy() { const o = new Vector2(); o.x = this.x; o.y = this.y; return o; }
  $set(o) { this.x = o.x; this.y = o.y; }
  $new(o, Z) { { (this.x = o);
(this.y = Z);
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
  $new_Single_Single_Single(o, Z, G) { { (this.x = o);
(this.y = Z);
(this.z = G);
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
function CastawayPlaces_Lays(p, ab, ac, W, k, ad, ae, af) { { let ag = Vector3_op_Subtraction(ab, ((p || af) ? ac : W));
(ag.y = 0);
let ah = Vector3_op_Subtraction(W, k);
let ai = (($f(Math.sqrt($f($f($f(ah.x * ah.x) + $f(ah.y * ah.y)) + $f(ah.z * ah.z)))) < $f(ae + 2.5)) && (Vector3_Angle(ad, ah) < 30));
return (ai || ($f(Math.sqrt($f($f($f(ag.x * ag.x) + $f(ag.y * ag.y)) + $f(ag.z * ag.z)))) < (af ? 5.599999904632568 : (p ? 3.5999999046325684 : 1.7999999523162842))));
}
}
function CastawayPlaces_Within(ab, ac, aj) { { let ag = Vector3_op_Subtraction(ab, ac);
(ag.y = 0);
return ($f(Math.sqrt($f($f($f(ag.x * ag.x) + $f(ag.y * ag.y)) + $f(ag.z * ag.z)))) < aj);
}
}
function PartInHands_Across(m) { { return Quaternion_LookRotation_Vector3_Vector3(Vector3_Cross(Vector3_get_up(), Quaternion_op_Multiply_Quaternion_Vector3(Quaternion_Euler_Single_Single_Single(0, m, 0), Vector3_get_forward())), Vector3_get_up());
}
}
function PartInHands_At(ak, m) { { return Vector3_op_Addition(ak, Quaternion_op_Multiply_Quaternion_Vector3(Quaternion_Euler_Single_Single_Single(0, m, 0), PartInHands_Carried));
}
}
function PartInHands_InSightAt(ak, al) { { return Vector3_op_Addition(ak, Quaternion_op_Multiply_Quaternion_Vector3(al, PartInHands_InSight));
}
}
function PartInHands_Toward(k, l, u, v, am, A, B) { let $1; { let an = Vector3_op_Subtraction(v, u);
let e = $f(Math.sqrt($f($f($f(an.x * an.x) + $f(an.y * an.y)) + $f(an.z * an.z))));
(an = ((e > 9.999999747378752E-05) ? Vector3_op_Division(an, e) : Vector3_get_forward()));
let aa = Vector3_op_Subtraction(k, u);
let ao = Vector3_Dot(an, l);
let ap = Vector3_Dot(an, aa);
let aq = Vector3_Dot(l, aa);
let ar = $f(1 - $f(ao * ao));
let as_ = ((ar > 9.999999747378752E-05) ? Mathf_Clamp_Single_Single_Single($f($f(ap - $f(ao * aq)) / ar), 0, e) : 0);
(A.v = Vector3_op_Addition(u, Vector3_op_Multiply_Vector3_Single(an, as_)));
let at = Vector3_Dot(Vector3_op_Subtraction(A.v, k), l);
(B.v = ($1 = Vector3_op_Subtraction(Vector3_op_Addition(k, Vector3_op_Multiply_Vector3_Single(l, ((at > 0) ? at : 0))), A.v), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))));
return ((at > 0) && (at < am));
}
}
function RaftBuilding_Across(p, d) { { return $f($f($f($at(RaftBuilding_FromOutside, p)) - 2.5) * d);
}
}
function RaftBuilding_SocketAt(d, f) { { return new Vector3().$new_Single_Single_Single(0, $f(d * 0.5), f);
}
}
function Mathf_Acos(aq) { { return $f(Math.acos(aq));
}
}
function Mathf_Clamp_Single_Single_Single(au, av, aw) { { if ((au < av)) { (au = av);
} else { if ((au > aw)) { (au = aw);
}}return au;
}
}
function Mathf_Clamp01(au) { { if ((au < 0)) { return 0;
}if ((au > 1)) { return 1;
}return au;
}
}
function Mathf_Cos(aq) { { return $f(Math.cos(aq));
}
}
function Mathf_Exp(ax) { { return $f(Math.exp(ax));
}
}
function Mathf_Max_Single_Single(u, v) { { return ((u > v) ? u : v);
}
}
function Mathf_Sin(aq) { { return $f(Math.sin(aq));
}
}
function Mathf_Sqrt(aq) { { return $f(Math.sqrt(aq));
}
}
function Quaternion_Euler_Single_Single_Single(o, Z, G) { { let ay = $f($f(o * 0.01745329238474369) * 0.5);
let az = $f($f(Z * 0.01745329238474369) * 0.5);
let aA = $f($f(G * 0.01745329238474369) * 0.5);
let aB = $f(Math.sin(ay));
let aC = $f(Math.cos(ay));
let aD = $f(Math.sin(az));
let aE = $f(Math.cos(az));
let aF = $f(Math.sin(aA));
let aG = $f(Math.cos(aA));
return new Quaternion().$new($f($f($f(aE * aB) * aG) + $f($f(aD * aC) * aF)), $f($f($f(aD * aC) * aG) - $f($f(aE * aB) * aF)), $f($f($f(aE * aC) * aF) - $f($f(aD * aB) * aG)), $f($f($f(aE * aC) * aG) + $f($f(aD * aB) * aF)));
}
}
function Quaternion_LookRotation_Vector3_Vector3(ad, aH) { { let G = ad.normalized;
let o = Vector3_Cross(aH, G).normalized;
let Z = Vector3_Cross(G, o);
let aI = $f($f(o.x + Z.y) + G.z);
if ((aI > 0)) { let aJ = $f($f(Math.sqrt($f(aI + 1))) * 2);
return new Quaternion().$new($f($f(Z.z - G.y) / aJ), $f($f(G.x - o.z) / aJ), $f($f(o.y - Z.x) / aJ), $f(0.25 * aJ));
}
if (((o.x > Z.y) && (o.x > G.z))) { let aJ = $f($f(Math.sqrt($f($f($f(1 + o.x) - Z.y) - G.z))) * 2);
return new Quaternion().$new($f(0.25 * aJ), $f($f(Z.x + o.y) / aJ), $f($f(G.x + o.z) / aJ), $f($f(Z.z - G.y) / aJ));
}
if ((Z.y > G.z)) { let aJ = $f($f(Math.sqrt($f($f($f(1 + Z.y) - o.x) - G.z))) * 2);
return new Quaternion().$new($f($f(Z.x + o.y) / aJ), $f(0.25 * aJ), $f($f(G.y + Z.z) / aJ), $f($f(G.x - o.z) / aJ));
}
let aK = $f($f(Math.sqrt($f($f($f(1 + G.z) - o.x) - Z.y))) * 2);
return new Quaternion().$new($f($f(G.x + o.z) / aK), $f($f(G.y + Z.z) / aK), $f(0.25 * aK), $f($f(o.y - Z.x) / aK));
}
}
function Quaternion_Normalize(aL) { { let aM = $f(Math.sqrt($f($f($f($f(aL.x * aL.x) + $f(aL.y * aL.y)) + $f(aL.z * aL.z)) + $f(aL.w * aL.w))));
return new Quaternion().$new($f(aL.x / aM), $f(aL.y / aM), $f(aL.z / aM), $f(aL.w / aM));
}
}
function Quaternion_Slerp(u, v, at) { { (at = Mathf_Clamp01(at));
let aN = $f($f($f($f(u.x * v.x) + $f(u.y * v.y)) + $f(u.z * v.z)) + $f(u.w * v.w));
let aO = ((aN < 0) ? (-1) : 1);
let aP = $f(1 - at);
let ah = at;
(aN = $f(aN * aO));
if ((aN < 0.9994999766349792)) { let aQ = $f(Math.acos(aN));
let aR = $f(Math.sin(aQ));
(aP = $f($f(Math.sin($f(aP * aQ))) / aR));
(ah = $f($f(Math.sin($f(ah * aQ))) / aR));
}
(ah = $f(ah * aO));
return Quaternion_Normalize(new Quaternion().$new($f($f(u.x * aP) + $f(v.x * ah)), $f($f(u.y * aP) + $f(v.y * ah)), $f($f(u.z * aP) + $f(v.z * ah)), $f($f(u.w * aP) + $f(v.w * ah))));
}
}
function Quaternion_op_Multiply_Quaternion_Vector3(aS, A) { { let o = $f(aS.x * 2);
let Z = $f(aS.y * 2);
let G = $f(aS.z * 2);
let aT = $f(aS.x * o);
let aU = $f(aS.y * Z);
let aV = $f(aS.z * G);
let aW = $f(aS.x * Z);
let aX = $f(aS.x * G);
let aY = $f(aS.y * G);
let aZ = $f(aS.w * o);
let ba = $f(aS.w * Z);
let bb = $f(aS.w * G);
return new Vector3().$new_Single_Single_Single($f($f($f($f(1 - $f(aU + aV)) * A.x) + $f($f(aW - bb) * A.y)) + $f($f(aX + ba) * A.z)), $f($f($f($f(aW + bb) * A.x) + $f($f(1 - $f(aT + aV)) * A.y)) + $f($f(aY - aZ) * A.z)), $f($f($f($f(aX - ba) * A.x) + $f($f(aY + aZ) * A.y)) + $f($f(1 - $f(aT + aU)) * A.z)));
}
}
function Vector2_op_Subtraction(u, v) { { return new Vector2().$new($f(u.x - v.x), $f(u.y - v.y));
}
}
function Vector3_Angle(aP, ah) { { let bc = $f(Math.sqrt($f($f($f($f(aP.x * aP.x) + $f(aP.y * aP.y)) + $f(aP.z * aP.z)) * $f($f($f(ah.x * ah.x) + $f(ah.y * ah.y)) + $f(ah.z * ah.z)))));
if ((bc < 1.0000000036274937E-15)) { return 0;
}let aN = Mathf_Clamp_Single_Single_Single($f(Vector3_Dot(aP, ah) / bc), (-1), 1);
return $f($f(Math.acos(aN)) * 57.295780181884766);
}
}
function Vector3_Cross(bd, be) { { return new Vector3().$new_Single_Single_Single($f($f(bd.y * be.z) - $f(bd.z * be.y)), $f($f(bd.z * be.x) - $f(bd.x * be.z)), $f($f(bd.x * be.y) - $f(bd.y * be.x)));
}
}
function Vector3_Dot(bd, be) { { return $f($f($f(bd.x * be.x) + $f(bd.y * be.y)) + $f(bd.z * be.z));
}
}
function Vector3_Magnitude(bf) { { return $f(Math.sqrt($f($f($f(bf.x * bf.x) + $f(bf.y * bf.y)) + $f(bf.z * bf.z))));
}
}
function Vector3_Normalize_Vector3(au) { { let bg = Vector3_Magnitude(au);
return ((bg > 9.999999747378752E-06) ? Vector3_op_Division(au, bg) : Vector3_get_zero());
}
}
function Vector3_get_forward() { { return new Vector3().$new_Single_Single_Single(0, 0, 1);
}
}
function Vector3_op_Multiply_Vector3_Single(u, ao) { { return new Vector3().$new_Single_Single_Single($f(u.x * ao), $f(u.y * ao), $f(u.z * ao));
}
}
function Vector3_op_Addition(u, v) { { return new Vector3().$new_Single_Single_Single($f(u.x + v.x), $f(u.y + v.y), $f(u.z + v.z));
}
}
function Vector3_op_Subtraction(u, v) { { return new Vector3().$new_Single_Single_Single($f(u.x - v.x), $f(u.y - v.y), $f(u.z - v.z));
}
}
function Vector3_op_Division(u, ao) { { return new Vector3().$new_Single_Single_Single($f(u.x / ao), $f(u.y / ao), $f(u.z / ao));
}
}
function Vector3_get_up() { { return new Vector3().$new_Single_Single_Single(0, 1, 0);
}
}
function Vector3_get_zero() { { return new Vector3().$new_Single_Single_Single(0, 0, 0);
}
}
let PartInHands_Carried = new Vector3().$new_Single_Single_Single(0, (-0.5), 0.11999999731779099);
let PartInHands_InSight = new Vector3().$new_Single_Single_Single(0, (-0.6399999856948853), 0.8500000238418579);
let RaftBuilding_FromOutside = [0, 5, 1, 4, 2, 3];
export const Beach$ = { ArmsReach: 2, Fall: 9.8100004196167, FloatsUpTo: 0.3499999940395355, Told: 9, make: (...a) => new Beach().$new(...a), fresh: () => new Beach() };
export const Greeter$ = { make: (...a) => new Greeter().$new(...a), fresh: () => new Greeter() };
export const Beach_Thing$ = { fresh: () => new Beach_Thing() };
export const HandFirst$ = { Flag: "-hand-first", RaisedWithin: 5, LetSinkBeyond: 12, fresh: () => new HandFirst() };
export const HandTaught$ = { Flag: "-hand-shown", CarriedFar: 2, fresh: () => new HandTaught() };
export const RaftBuilding$ = { Logs: 6, AtStart: 2, make: (...a) => new RaftBuilding().$new(...a), Across: RaftBuilding_Across, SocketAt: RaftBuilding_SocketAt, fresh: () => new RaftBuilding() };
export const Quaternion$ = { make: (...a) => new Quaternion().$new(...a), LookRotation_Vector3_Vector3: Quaternion_LookRotation_Vector3_Vector3, Slerp: Quaternion_Slerp, Euler_Single_Single_Single: Quaternion_Euler_Single_Single_Single, fresh: () => new Quaternion() };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), Dot: Vector3_Dot, Cross: Vector3_Cross, get up() { return Vector3_get_up(); }, Angle: Vector3_Angle, get forward() { return Vector3_get_forward(); }, Normalize_Vector3: Vector3_Normalize_Vector3, Magnitude: Vector3_Magnitude, get zero() { return Vector3_get_zero(); }, fresh: () => new Vector3() };
