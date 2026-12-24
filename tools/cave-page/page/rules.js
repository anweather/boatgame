// The game's rules of a body in a cave, made from its C# by tools/cave-page/rules.mjs and never changed here.
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => a[i];
const $put = (a, i, v) => (a[i] = v);
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $cut = (a, from, n) => { $within(a, from, n); a.splice(from, n); };
class CaveBody {
  constructor() { this.ahead = 0; this.at = new Vector3(); this.backTo = (-1); this.backed = 0; this.climbs = 0.46000000834465027; this.easy = 0; this.eyes = 1.600000023841858; this.fell = 0; this.free = 2; this.gatheredAt = new Vector3().$new_Single_Single_Single(1000000, 0, 0); this.goes = []; this.goesIn = 0; this.goesTall = 0; this.gone = 0; this.held = false; this.hereLow = 0; this.hereTall = 0; this.hereY = 0; this.leans = 0; this.leftFree = 1; this.looked = 0; this.mine = (-1); this.n = null; this.needed = 0; this.needs = 0; this.pushes = 0; this.retreat = 0.1599999964237213; this.rightFree = 1; this.roomy = 0; this.seen = 1.7000000476837158; this.skin = null; this.stands = true; this.stopped = 0; this.swims = false; this.tall = 1.7000000476837158; this.top = 0; this.trail = []; this.tryX = 0; this.tryY = 0; this.tryZ = 0; this.turned = 0; this.up = 0; this.water = (-1000000); this.way = new Vector3().$new_Single_Single_Single(0, 0, 1); this.ways = new Vector3(); this.went = 0; this.will = 1.149999976158142; }
  Backs(far) { let $1, $2; { if (((this.backTo < 0) || (this.backTo >= this.trail.length))) { (this.backTo = (-1));
if (!this.Behind()) { return false;
}}
(this.backed = $f(this.backed + far));
{ while ((((this.backed > 0) && (this.trail.length > this.backTo)))) { let last = $at(this.trail, (this.trail.length - 1 | 0));
let dx = $f(last.x - this.at.x);
let dy = $f(last.y - this.at.y);
let dz = $f(last.z - this.at.z);
if ((($f($f(dx * dx) + $f(dz * dz)) > 0.03999999910593033) || (Math.abs(dy) > 0.6000000238418579))) { (this.trail.length = 0);
break;
}
(this.backed = $f(this.backed - $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))))));
(this.at = new Vector3().$new_Single_Single_Single(last.x, last.y, last.z));
(this.tall = last.w);
$removeAt(this.trail, (this.trail.length - 1 | 0));
}
}
(this.climbs = 0.46000000834465027);
if ((this.tall < 1.149999976158142)) { (this.will = ($1 = this.will, $2 = ((this.tall < 0.6200000047683716) ? 0.3400000035762787 : 0.6200000047683716), (($1 < $2) ? $1 : $2)));
}if ((this.trail.length <= this.backTo)) { (this.backTo = (-1));
}return true;
}
}
  Behind() { let $1; { { let i = (this.trail.length - 1 | 0);
for (; (i >= 0); (i = (i - 1 | 0))) { let dx = $f($at(this.trail, i).x - this.at.x);
let dz = $f($at(this.trail, i).z - this.at.z);
let d = $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))));
if ((((d < 0.1599999964237213) || (($f($f((this.trail.length - i | 0)) * 0.03999999910593033) < this.retreat) && (i > 0))) || ($f($f(dx * this.way.x) + $f(dz * this.way.z)) < $f(d * 0.6000000238418579)))) { continue;
}(this.backTo = i);
(this.retreat = ($1 = $f(this.retreat * 1.7999999523162842), ((6 < $1) ? 6 : $1)));
(this.easy = 0);
return true;
}
}
return false;
}
}
  $new(skin, n) { { (this.skin = skin);
(this.n = n);
}
return this; }
  get Chest() { let $1; { return new Vector3().$new_Single_Single_Single(this.at.x, $f(this.at.y + ($1 = $f(this.tall * 0.800000011920929), (($1 > 0.21000000834465027) ? $1 : 0.21000000834465027))), this.at.z);
}
}
  Clear(x, h, z) { { this.Near(x, h, h, z);
return (this.skin.Deep_Single_Single_Single_Single_Single(x, h, h, z, 0.12999999523162842) <= 0.004000000189989805);
}
}
  Clears(a, b, t) { { let d = Vector3_op_Subtraction(b, a);
let parts = $i(Math.ceil($f($f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z)))) / 0.05000000074505806)));
{ let i = 0;
for (; (i <= parts); (i = (i + 1 | 0))) { let p = ((parts === 0) ? a : Vector3_op_Addition(a, Vector3_op_Multiply_Vector3_Single(d, $f($f(i) / $f(parts)))));
if (!this.Fits(p.x, p.y, p.z, t)) { return false;
}}
}
return true;
}
}
  Column(x, lo, hi, z) { { this.Near(x, lo, hi, z);
return (this.skin.Deep_Single_Single_Single_Single_Single(x, lo, hi, z, 0.12999999523162842) <= 0.004000000189989805);
}
}
  Crown(x, h, z, most) { let $1; { let top = h;
{ while (((top < $f(most - 9.999999747378752E-05)))) { let next = ($1 = $f(top + 0.30000001192092896), ((most < $1) ? most : $1));
if (this.Column(x, top, next, z)) { (top = next);
continue;
}
{ let i = 0;
for (; (i < 6); (i = (i + 1 | 0))) { let mid = $f($f(top + next) * 0.5);
if (this.Column(x, top, mid, z)) { (top = mid);
} else { (next = mid);
}}
}
break;
}
}
return top;
}
}
  get Depth() { let $1; { return ($1 = $f(this.water - this.at.y), ((0 > $1) ? 0 : $1));
}
}
  Drifts(to) { to = $copy(to); let $1, $2, $3, $4, $5; { if ((to.y < this.at.y)) { (to.y = ($1 = this.at.y, $5 = ($2 = to.y, $4 = this.Under5(to.x, $f($f(this.at.y + ($3 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $3) ? 0.46000000834465027 : $3))) + 0.12999999523162842), to.z), (($2 > $4) ? $2 : $4)), (($1 < $5) ? $1 : $5)));
}let d = Vector3_op_Subtraction(to.$copy(), this.at.$copy());
let parts = $i(Math.ceil($f($f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z)))) / 0.05000000074505806)));
if ((parts === 0)) { return true;
}(d = Vector3_op_Division(d, $f(parts)));
{ let i = 0;
for (; (i < parts); (i = (i + 1 | 0))) { if (this.Eased($f(this.at.x + d.x), $f(this.at.y + d.y), $f(this.at.z + d.z), this.tall, 0.11999999731779099)) { (this.at = new Vector3().$new_Single_Single_Single(this.tryX, this.tryY, this.tryZ));
} else { if (this.Eased($f(this.at.x + d.x), this.at.y, $f(this.at.z + d.z), this.tall, 0.11999999731779099)) { (this.at = new Vector3().$new_Single_Single_Single(this.tryX, this.tryY, this.tryZ));
} else { if (this.Fits(this.at.x, $f(this.at.y + d.y), this.at.z, this.tall)) { (this.at.y = $f(this.at.y + d.y));
} else { return false;
}}}}
}
(this.top = this.at.y);
(this.stands = (this.swims = false));
return true;
}
}
  Eased(x, y, z, t, most) { let $1; { (this.tryX = x);
(this.tryY = y);
(this.tryZ = z);
let from = $f($f(y + ($1 = $f(t - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842);
let to = $f($f(y + t) - 0.12999999523162842);
this.Near(x, from, to, z);
{ let turn = 0;
for (; (turn < 10); (turn = (turn + 1 | 0))) { let worst = this.skin.Deep_Single_Single_Single_Single_Single(this.tryX, from, to, this.tryZ, 0.12999999523162842);
let ox = this.skin.outX;
let oz = this.skin.outZ;
let side = $f(Math.sqrt($f($f(ox * ox) + $f(oz * oz))));
if ((worst <= 0.0020000000949949026)) { return true;
}if ((side < 0.20000000298023224)) { return false;
}let by = $f($f(worst + 0.0005000000237487257) / ((side > 0.44999998807907104) ? side : 0.44999998807907104));
(this.tryX = $f(this.tryX + $f($f(ox / side) * by)));
(this.tryZ = $f(this.tryZ + $f($f(oz / side) * by)));
if (($f($f($f(this.tryX - x) * $f(this.tryX - x)) + $f($f(this.tryZ - z) * $f(this.tryZ - z))) > $f(most * most))) { return false;
}}
}
return this.Fits(this.tryX, y, this.tryZ, t);
}
}
  get EyeOver() { { return $f(this.tall - 0.10000000149011612);
}
}
  get Eyes() { { return new Vector3().$new_Single_Single_Single(this.at.x, this.eyes, this.at.z);
}
}
  Falls(dt, leaps) { let $1, $2, $3, $4, $5, $6; { let floor = this.Rests(this.at.x, $f($f(this.at.y + ($1 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842), this.at.z);
let afloat = $f(this.water - 1.25);
if (((floor < afloat) && (this.at.y <= $f(afloat + 0.029999999329447746)))) { if ((!this.swims && (this.up < (-1)))) { (this.fell = ($2 = $f($f(this.top - this.at.y) * 0.30000001192092896), ((0 > $2) ? 0 : $2)));
}(this.swims = true);
(this.stands = false);
(this.up = 0);
(this.top = this.at.y);
let rise = $f($f(afloat - this.at.y) * ($3 = $f(dt * 4), ((1 < $3) ? 1 : $3)));
if (this.Fits(this.at.x, $f(this.at.y + rise), this.at.z, this.tall)) { (this.at.y = $f(this.at.y + rise));
}return;
}
(this.swims = false);
if (((leaps && this.stands) && (this.tall > 1.149999976158142))) { (this.up = this.n.leap);
(this.stands = false);
(this.top = this.at.y);
}
if ((this.stands && (floor > $f(this.at.y - 0.019999999552965164)))) { return;
}if (this.stands) { (this.top = this.at.y);
}(this.stands = false);
(this.up = $f(this.up - $f(this.n.falls * dt)));
(this.top = ($4 = this.top, $5 = this.at.y, (($4 > $5) ? $4 : $5)));
let left = $f(this.up * dt);
{ while (((Math.abs(left) > 9.999999974752427E-07))) { let part = Mathf_Clamp_Single_Single_Single(left, (-0.07999999821186066), 0.07999999821186066);
let y = $f(this.at.y + part);
(left = $f(left - part));
(floor = this.Rests(this.at.x, $f($f(this.at.y + ($6 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $6) ? 0.46000000834465027 : $6))) + 0.12999999523162842), this.at.z));
if (((part < 0) && (floor >= y))) { if (this.Fits(this.at.x, floor, this.at.z, this.tall)) { (this.at.y = floor);
}this.Lands();
return;
}
if (this.Fits(this.at.x, y, this.at.z, this.tall)) { (this.at.y = y);
continue;
}
if (this.Eased(this.at.x, y, this.at.z, this.tall, 0.09000000357627869)) { (this.at = new Vector3().$new_Single_Single_Single(this.tryX, this.tryY, this.tryZ));
continue;
}
if ((part > 0)) { (this.up = 0);
return;
}
this.Lands();
return;
}
}
}
}
  FeetDown() { let $1; { let floor = this.Under5(this.at.x, $f($f(this.at.y + ($1 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842), this.at.z);
return ((floor > $f(this.at.y - 0.05999999865889549)) && (floor < $f(this.at.y + 0.10000000149011612)));
}
}
  Fits(x, y, z, t) { let $1; { let from = $f($f(y + ($1 = $f(t - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842);
let to = $f($f(y + t) - 0.12999999523162842);
this.Near(x, from, to, z);
return (this.skin.Deep_Single_Single_Single_Single_Single(x, from, to, z, 0.12999999523162842) <= 0.004000000189989805);
}
}
  Floor(x, y, z, t) { let $1; { return this.Under5(x, $f($f(y + ($1 = $f(t - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842), z);
}
}
  Forward(dx, dz, step) { { return ($f($f($f(this.tryX - this.at.x) * dx) + $f($f(this.tryZ - this.at.z) * dz)) > $f($f(step * step) * 0.11999999731779099));
}
}
  Goes_Vector3_Vector3_Single_Single(corner, to, t, takes) { { if (((((!this.Fits(to.x, to.y, to.z, t) || !this.Fits(corner.x, corner.y, corner.z, t)) || !this.Clears(this.at.$copy(), this.at.$copy(), t)) || !this.Clears(this.at.$copy(), corner, t)) || !this.Clears(corner, to, t))) { return false;
}(this.goes.length = 0);
this.goes.push(this.at.$copy());
this.goes.push(corner);
this.goes.push(to);
(this.trail.length = 0);
(this.gone = 0);
(this.goesIn = takes);
(this.goesTall = t);
if ((t < 1.149999976158142)) { (this.will = ((t < 0.6200000047683716) ? 0.3400000035762787 : 0.6200000047683716));
}(this.up = 0);
return true;
}
}
  Goes_Single(dt) { let $1, $2, $3, $4, $5; { (this.tall = this.goesTall);
(this.gone = $f(this.gone + $f(dt / this.goesIn)));
let one = ($1 = Vector3_op_Subtraction($at(this.goes, 1), $at(this.goes, 0)), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z)))));
let two = ($2 = Vector3_op_Subtraction($at(this.goes, 2), $at(this.goes, 1)), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z)))));
let s = $f(($3 = Mathf_Clamp01(this.gone), $4 = Mathf_Clamp01($3), $5 = $f($f($f($f((-2) * $4) * $4) * $4) + $f($f(3 * $4) * $4)), $f($f(1 * $5) + $f(0 * $f(1 - $5)))) * $f(one + two));
(this.at = ((s < one) ? Vector3_op_Addition($at(this.goes, 0), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.goes, 1), $at(this.goes, 0)), $f(s / one))) : Vector3_op_Addition($at(this.goes, 1), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.goes, 2), $at(this.goes, 1)), Mathf_Clamp01($f($f(s - one) / ((two > 9.999999747378752E-05) ? two : 9.999999747378752E-05)))))));
if ((this.gone < 1)) { return;
}(this.at = $at(this.goes, 2).$copy());
(this.goes.length = 0);
(this.stands = !this.held);
(this.swims = false);
(this.top = this.at.y);
(this.climbs = 0.46000000834465027);
(this.up = 0);
}
}
  Goes_Single_Single_Single(dx, dz, step) { let $1, $2, $3, $4, $5, $6; { let y = this.at.y;
let to = this.hereY;
let t = this.hereTall;
let over = (to < $f(y - 0.46000000834465027));
if ((this.swims && (to < $f(this.water - 1.25)))) { (to = y);
(over = false);
(t = ($1 = this.tall, ((1.7000000476837158 < $1) ? 1.7000000476837158 : $1)));
if (!this.Fits(this.tryX, to, this.tryZ, t)) { return 1;
}}
 else { if (over) { if ((this.stands && !this.Safe(this.tryX, y, this.tryZ, to, $f(dx / step), $f(dz / step)))) { return 3;
}(to = y);
(t = this.tall);
if (!this.Fits(this.tryX, to, this.tryZ, t)) { return 1;
}}
 else { if ((!this.stands && !this.swims)) { (to = ((y > to) ? y : to));
(t = ($2 = this.tall, ((t < $2) ? t : $2)));
if (!this.Fits(this.tryX, to, this.tryZ, t)) { return 1;
}}
}}if ((($f(to - y) > this.climbs) || (this.stands && ($f(y - to) > this.climbs)))) { return 4;
}if (($f(to + t) < $f(this.water + 0.20000000298023224))) { return 1;
}if ((t < $f(this.tall - 0.019999999552965164))) { (this.needs = ($3 = this.needs, (($3 > t) ? $3 : t)));
return 2;
}
let moved = $f(Math.sqrt($f($f($f(this.tryX - this.at.x) * $f(this.tryX - this.at.x)) + $f($f(this.tryZ - this.at.z) * $f(this.tryZ - this.at.z)))));
let gives = ($6 = ($4 = this.tall, $5 = $f(t - 0.0010000000474974513), (($4 < $5) ? $4 : $5)), ((0.3400000035762787 > $6) ? 0.3400000035762787 : $6));
if (!this.Fits(this.tryX, to, this.tryZ, gives)) { return 1;
}(this.tall = gives);
(this.climbs = Mathf_Clamp_Single_Single_Single($f($f(this.climbs + $f(moved * 1.25)) - Math.abs($f(to - y))), 0, 0.46000000834465027));
(this.at = new Vector3().$new_Single_Single_Single(this.tryX, to, this.tryZ));
this.Trails();
return 0;
}
}
  get Going() { { return (this.goes.length > 0);
}
}
  Hangs(dt) { let $1, $2; { (this.went = (this.fell = 0));
(this.held = true);
(this.stands = false);
let room = $f($f(this.Crown(this.at.x, $f($f(this.at.y + this.tall) - 0.12999999523162842), this.at.z, $f($f(this.at.y + 1.7000000476837158) - 0.12999999523162842)) + 0.12999999523162842) - this.at.y);
if ((room > $f(this.tall + 0.03999999910593033))) { (this.tall = ($1 = $f(room - 0.019999999552965164), $2 = $f(this.tall + $f(this.n.risesBy * dt)), (($1 < $2) ? $1 : $2)));
}this.Widths();
this.Looks(dt);
}
}
  Heights(dt, push) { let $1, $2, $3, $4, $5, $6, $7, $8; { let here = $f($f(this.Crown(this.at.x, $f($f(this.at.y + this.tall) - 0.12999999523162842), this.at.z, $f($f(this.at.y + 1.7000000476837158) - 0.12999999523162842)) + 0.12999999523162842) - this.at.y);
let want = here;
let crown = $f($f(this.at.y + this.tall) - 0.12999999523162842);
(this.looked = (this.looked + 1 | 0));
if (((push <= 0.05000000074505806) || !this.stands)) { (this.seen = 1.7000000476837158);
} else { if (((this.looked % 4 | 0) === 0)) { (this.seen = 1.7000000476837158);
{ let i = 1;
for (; (i <= 2); (i = (i + 1 | 0))) { let x = $f(this.at.x + $f($f(this.way.x * 0.23999999463558197) * $f(i)));
let z = $f(this.at.z + $f($f(this.way.z * 0.23999999463558197) * $f(i)));
let h = crown;
{ while ((((h > $f($f(this.at.y + this.will) - 0.12999999523162842)) && !this.Clear(x, h, z)))) { (h = $f(h - 0.07999999821186066));
}}
if ((((!this.Clear(x, h, z) || !this.Poses(x, h, z)) || (this.hereY < $f(this.at.y - 0.46000000834465027))) || (this.hereY > $f(this.at.y + 0.46000000834465027)))) { break;
}(this.seen = ($1 = this.seen, $2 = this.hereTall, (($1 < $2) ? $1 : $2)));
}
}
}
}(want = ($5 = ($3 = this.seen, $4 = this.will, (($3 > $4) ? $3 : $4)), ((want < $5) ? want : $5)));
(this.roomy = ((((here >= 1.25) && (want >= 1.149999976158142)) && (this.pushes <= 0)) ? $f(this.roomy + dt) : 0));
if ((this.roomy > 0.3499999940395355)) { (this.will = 1.149999976158142);
}if ((want < this.tall)) { this.Lowers(($6 = $f(this.tall - $f(this.n.lowersBy * dt)), ((want > $6) ? want : $6)));
} else { if (((want > $f(this.tall + 0.05000000074505806)) && ((push <= 0.05000000074505806) || (this.pushes <= 0)))) { (this.tall = ($7 = $f(want - 0.019999999552965164), $8 = $f(this.tall + $f(this.n.risesBy * dt)), (($7 < $8) ? $7 : $8)));
}}}
}
  Hoists() { { if ((!this.stands && !this.swims)) { return false;
}{ let ahead = 0.20000000298023224;
for (; (ahead < 0.75); (ahead = $f(ahead + 0.09000000357627869))) { let x = $f(this.at.x + $f(this.way.x * ahead));
let z = $f(this.at.z + $f(this.way.z * ahead));
let most = (this.swims ? $f(this.water + 0.699999988079071) : $f(this.at.y + 1.100000023841858));
let floor = this.Under(x, z, $f(most + 0.20000000298023224), $f($f(most + 0.20000000298023224) - this.at.y));
if (((floor < $f(this.at.y + 0.10000000149011612)) || (floor > most))) { continue;
}let over = new Vector3().$new_Single_Single_Single(x, floor, z);
{ let k = 0;
for (; (k < 4); (k = (k + 1 | 0))) { let t = ((k === 0) ? this.tall : ((k === 1) ? 1.149999976158142 : ((k === 2) ? 0.6200000047683716 : 0.3400000035762787)));
if ((t > this.tall)) { continue;
}if (this.Takes(over, t, this.n.hoistsIn)) { return true;
}}
}
}
}
return false;
}
}
  Lands() { let $1; { (this.fell = ($1 = $f(this.top - this.at.y), ((0 > $1) ? 0 : $1)));
if ((this.fell > 0.5)) { (this.trail.length = 0);
}(this.stands = true);
(this.up = 0);
(this.top = this.at.y);
(this.climbs = 0.46000000834465027);
}
}
  Leans(dt) { let $1, $2; { if ((this.needs >= this.will)) { this.Lowers(($1 = $f(this.needs - 0.004000000189989805), $2 = $f(this.tall - $f(this.n.lowersBy * dt)), (($1 > $2) ? $1 : $2)));
return;
}
(this.leans = $f(this.leans + dt));
if ((this.leans < ((this.will > 0.6200000047683716) ? this.n.kneelsAfter : this.n.liesAfter))) { return;
}(this.will = (((this.needs >= 0.6200000047683716) && (this.will > 0.6200000047683716)) ? 0.6200000047683716 : 0.3400000035762787));
(this.leans = 0);
}
}
  LetsGo() { { (this.held = false);
(this.stands = false);
(this.up = 0);
(this.top = this.at.y);
}
}
  Looks(dt) { let $1, $2, $3, $4; { let sideways = Mathf_Clamp01($f($f(0.5600000023841858 - this.free) / 0.24000000953674316));
(this.turned = ($1 = this.turned, $2 = ((this.tall < 0.6200000047683716) ? $f(sideways * 0.30000001192092896) : sideways), $3 = $f(dt * 3), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
let to = $f(this.at.y + $f(this.tall - 0.10000000149011612));
let share = $f(1 - $f(Math.exp($f((-dt) * 13))));
(this.eyes = $f(this.eyes + $f($f(to - this.eyes) * share)));
(this.eyes = Mathf_Clamp_Single_Single_Single(this.eyes, $f($f(this.at.y + ($4 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $4) ? 0.46000000834465027 : $4))) + 0.06499999761581421), $f($f(this.at.y + this.tall) - 0.07999999821186066)));
}
}
  get Low() { { return (this.tall < 1.149999976158142);
}
}
  Lower(x, z, dx, dz, step, crown) { let $1; { let how = 1;
let low = this.Lowest();
{ let h = crown;
for (; (h > $f(low - 9.999999747378752E-05)); (h = $f(h - 0.05000000074505806))) { if (((!this.Eased(x, $f($f(h - 0.3400000035762787) + 0.12999999523162842), z, 0.3400000035762787, 0.06400000303983688) || !($f($f($f(this.tryX - this.at.x) * dx) + $f($f(this.tryZ - this.at.z) * dz)) > $f($f(step * step) * 0.11999999731779099))) || !this.Poses(this.tryX, h, this.tryZ))) { continue;
}let said = this.Goes_Single_Single_Single(dx, dz, step);
if (((said === 4) || (said === 3))) { (how = said);
(h = ($1 = this.hereLow, ((h < $1) ? h : $1)));
continue;
}
return said;
}
}
return how;
}
}
  Lowers(to) { { if (((to >= this.tall) || !this.Fits(this.at.x, this.at.y, this.at.z, to))) { return false;
}(this.tall = to);
return true;
}
}
  Lowest() { let $1, $2, $3; { let h = $f($f(this.at.y + ($1 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842);
{ while (((h > $f($f($f(this.at.y + 0.3400000035762787) - 0.12999999523162842) + 9.999999747378752E-05)))) { let next = ($2 = $f($f(this.at.y + 0.3400000035762787) - 0.12999999523162842), $3 = $f(h - 0.05000000074505806), (($2 > $3) ? $2 : $3));
if (!this.Column(this.at.x, next, h, this.at.z)) { break;
}(h = next);
}
}
return h;
}
}
  Near(x, lo, hi, z) { { if ((((((this.mine === this.skin.now) && (Math.abs($f(x - this.gatheredAt.x)) < 0.30000001192092896)) && (Math.abs($f(z - this.gatheredAt.z)) < 0.30000001192092896)) && ($f(lo - 0.12999999523162842) > $f(this.gatheredAt.y - 2.5999999046325684))) && ($f(hi + 0.12999999523162842) < $f(this.gatheredAt.y + 2.5999999046325684)))) { return;
}(this.gatheredAt = new Vector3().$new_Single_Single_Single(x, $f($f(lo + hi) * 0.5), z));
this.skin.Gather($f(x - 0.550000011920929), $f(this.gatheredAt.y - 2.5999999046325684), $f(z - 0.550000011920929), $f(x + 0.550000011920929), $f(this.gatheredAt.y + 2.5999999046325684), $f(z + 0.550000011920929));
(this.mine = this.skin.now);
}
}
  Pace(runs) { let $1, $2, $3, $4; { let pace = ((this.tall >= 1.149999976158142) ? ($1 = this.n.bent, $f($1 + $f($f((runs ? this.n.run : this.n.walk) - $1) * Mathf_Clamp01($f($f(this.tall - 1.149999976158142) / 0.4500000476837158))))) : ((this.tall >= 0.6200000047683716) ? ($2 = this.n.knees, $f($2 + $f($f(this.n.bent - $2) * Mathf_Clamp01($f($f(this.tall - 0.6200000047683716) / 0.5299999713897705))))) : ($3 = this.n.belly, $f($3 + $f($f(this.n.knees - $3) * Mathf_Clamp01($f($f(this.tall - 0.3400000035762787) / 0.2800000011920929)))))));
if (this.swims) { (pace = this.n.swim);
} else { if ((this.at.y < this.water)) { (pace = $f(pace * $f(1 + $f($f(this.n.wade - 1) * Mathf_Clamp01($f(($4 = $f(this.water - this.at.y), ((0 > $4) ? 0 : $4)) / 0.6000000238418579))))));
}}return $f(pace * $f(1 + $f($f(this.n.squeezed - 1) * Mathf_Clamp01(this.turned))));
}
}
  Poses(x, h, z) { let $1; { (this.hereY = this.Rests(x, h, z));
if ((this.hereY < $f($f(h - 2.9000000953674316) + 0.6000000238418579))) { return true;
}(this.hereTall = ($1 = $f($f(this.Crown(x, h, z, $f($f(this.hereY + 1.7000000476837158) - 0.12999999523162842)) + 0.12999999523162842) - this.hereY), ((1.7000000476837158 < $1) ? 1.7000000476837158 : $1)));
return (this.hereTall >= 0.3400000035762787);
}
}
  Rests(x, h, z) { let $1, $2, $3; { let floor = this.Under5(x, h, z);
let goal = ($1 = $f($f(floor + 0.46000000834465027) + 0.12999999523162842), $2 = $f(h - 1.2000000476837158), (($1 > $2) ? $1 : $2));
let low = h;
(this.hereLow = ((h < goal) ? h : goal));
if ((goal >= h)) { return floor;
}{ while (((low > $f(goal + 9.999999747378752E-05)))) { let next = ($3 = $f(low - 0.30000001192092896), ((goal > $3) ? goal : $3));
if (this.Column(x, next, low, z)) { (low = next);
continue;
}
{ let i = 0;
for (; (i < 6); (i = (i + 1 | 0))) { let mid = $f($f(low + next) * 0.5);
if (this.Column(x, mid, low, z)) { (low = mid);
} else { (next = mid);
}}
}
(this.hereLow = low);
return $f($f(low - 0.12999999523162842) - 0.46000000834465027);
}
}
return floor;
}
}
  Room() { { return $f($f(this.Crown(this.at.x, $f($f(this.at.y + this.tall) - 0.12999999523162842), this.at.z, $f($f(this.at.y + 1.7000000476837158) - 0.12999999523162842)) + 0.12999999523162842) - this.at.y);
}
}
  Safe(x, y, z, under, dx, dz) { { if (((this.water > $f(y - 0.8999999761581421)) && (under < $f(this.water - 0.5)))) { return true;
}if ((under < $f(y - 1.100000023841858))) { return false;
}return (this.Under5($f(x + $f(dx * 0.25)), $f(y + 0.20000000298023224), $f(z + $f(dz * 0.25))) > $f(under - 0.30000001192092896));
}
}
  Set(to) { let $1, $2; { (this.at = to.$copy());
(this.tall = 1.7000000476837158);
{ while ((((this.tall > 0.3400000035762787) && !this.Fits(this.at.x, this.at.y, this.at.z, this.tall)))) { (this.tall = ($1 = $f(this.tall - 0.03999999910593033), ((0.3400000035762787 > $1) ? 0.3400000035762787 : $1)));
}}
(this.up = (this.fell = (this.leans = (this.pushes = (this.turned = 0)))));
(this.will = ((this.tall < 0.6200000047683716) ? 0.3400000035762787 : ((this.tall < 1.149999976158142) ? 0.6200000047683716 : 1.149999976158142)));
(this.climbs = 0.46000000834465027);
(this.top = this.at.y);
(this.stands = true);
(this.swims = (this.held = false));
(this.goes.length = 0);
(this.trail.length = 0);
let rests = this.Rests(this.at.x, $f($f(this.at.y + ($2 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $2) ? 0.46000000834465027 : $2))) + 0.12999999523162842), this.at.z);
if (((rests > $f(this.at.y - 2)) && this.Fits(this.at.x, rests, this.at.z, this.tall))) { (this.at.y = rests);
}(this.eyes = $f(this.at.y + $f(this.tall - 0.10000000149011612)));
}
}
  StandsHere() { let $1; { (this.held = false);
(this.stands = true);
(this.up = 0);
(this.top = this.at.y);
(this.climbs = 0.46000000834465027);
let floor = this.Under5(this.at.x, $f($f(this.at.y + ($1 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1))) + 0.12999999523162842), this.at.z);
if (((floor > $f(this.at.y - 0.10000000149011612)) && this.Fits(this.at.x, floor, this.at.z, this.tall))) { (this.at.y = floor);
}}
}
  Step(dt, wish, runs, leaps) { let $1; { (this.went = 0);
(this.fell = 0);
if ((this.goes.length > 0)) { this.Goes_Single(dt);
this.Looks(dt);
return;
}
let flat = new Vector3().$new_Single_Single_Single(wish.x, 0, wish.z);
let push = ($1 = $f(Math.sqrt($f($f($f(flat.x * flat.x) + $f(flat.y * flat.y)) + $f(flat.z * flat.z)))), ((1 < $1) ? 1 : $1));
if ((push > 0.05000000074505806)) { (this.way = flat.normalized);
}this.Widths();
this.Heights(dt, push);
if ((push > 0.05000000074505806)) { this.Walks(dt, push, runs);
} else { (this.leans = (this.pushes = (this.ahead = 0)));
(this.backTo = (-1));
}
if ((this.goes.length > 0)) { return;
}this.Falls(dt, leaps);
this.Looks(dt);
}
}
  Takes(to, t, takes) { { if ((to.y >= this.at.y)) { { let raised = 0;
for (; (raised < 0.1599999964237213); (raised = $f(raised + 0.05000000074505806))) { if (this.Goes_Vector3_Vector3_Single_Single(new Vector3().$new_Single_Single_Single(this.at.x, $f(to.y + raised), this.at.z), new Vector3().$new_Single_Single_Single(to.x, $f(to.y + raised), to.z), t, takes)) { return true;
}}}
return false;
}
return this.Goes_Vector3_Vector3_Single_Single(new Vector3().$new_Single_Single_Single(to.x, this.at.y, to.z), to, t, takes);
}
}
  Trails() { { if ((this.trail.length > 0)) { let last = $at(this.trail, (this.trail.length - 1 | 0));
if (($f($f($f($f(last.x - this.at.x) * $f(last.x - this.at.x)) + $f($f(last.y - this.at.y) * $f(last.y - this.at.y))) + $f($f(last.z - this.at.z) * $f(last.z - this.at.z))) < 0.0015999999595806003)) { return;
}}
{ let i = 0;
for (; (i < (this.trail.length - 4 | 0)); (i = (i + 1 | 0))) { let dx = $f($at(this.trail, i).x - this.at.x);
let dy = $f($at(this.trail, i).y - this.at.y);
let dz = $f($at(this.trail, i).z - this.at.z);
if ((($f($f($f(dx * dx) + $f(dy * dy)) + $f(dz * dz)) > 0.0015999999595806003) || (Math.abs($f($at(this.trail, i).w - this.tall)) > 0.07999999821186066))) { continue;
}$cut(this.trail, (i + 1 | 0), ((this.trail.length - i | 0) - 1 | 0));
return;
}
}
if ((this.trail.length > 1200)) { $cut(this.trail, 0, 400);
}this.trail.push(new Vector4().$new(this.at.x, this.at.y, this.at.z, this.tall));
}
}
  Tries(dx, dz) { let $1; { let step = $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))));
let x = $f(this.at.x + dx);
let z = $f(this.at.z + dz);
let crown = $f($f(this.at.y + this.tall) - 0.12999999523162842);
if (((this.Eased(x, this.at.y, z, this.tall, 0.06400000303983688) && ($f($f($f(this.tryX - this.at.x) * dx) + $f($f(this.tryZ - this.at.z) * dz)) > $f($f(step * step) * 0.11999999731779099))) && this.Poses(this.tryX, crown, this.tryZ))) { let said = this.Goes_Single_Single_Single(dx, dz, step);
if (((said !== 4) && (said !== 2))) { return said;
}}
if ((((this.pushes > 0.15000000596046448) && ((this.looked % 5 | 0) !== 0)) && (($1 = Vector3_op_Subtraction(this.ways, this.way), $f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))) < 9.999999747378752E-05))) { (this.needs = this.needed);
return this.stopped;
}
(this.ways = this.way);
(this.needed = 0);
(this.stopped = this.Lower(x, z, dx, dz, step, crown));
(this.needed = this.needs);
return this.stopped;
}
}
  Under(x, z, from, far) { { this.skin.Gather($f(x - 0.05000000074505806), $f(from - far), $f(z - 0.05000000074505806), $f(x + 0.05000000074505806), from, $f(z + 0.05000000074505806));
let k = this.skin.Meets(x, from, z, 0, (-far), 0);
return ((k < 1) ? $f(from - $f(far * k)) : (-Infinity));
}
}
  Under5(x, h, z) { { this.Near(x, $f(h - 2.9000000953674316), h, z);
return this.skin.Floor(x, h, z, 0.08500000089406967, 2.9000000953674316);
}
}
  Walks(dt, push, runs) { let $1, $2, $3, $4; { let far = $f($f(this.Pace(runs) * push) * dt);
let step = Vector3_op_Multiply_Vector3_Single(this.way, far);
if ((this.free < 0.699999988079071)) { let aside = $f(Mathf_Clamp_Single_Single_Single($f($f(this.rightFree - this.leftFree) * 0.5), (-1), 1) * ($1 = $f(far * 4), ((1 < $1) ? 1 : $1)));
(step = Vector3_op_Addition(step, Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single(this.way.z, 0, (-this.way.x)), aside)));
}
if (($f($f($f(step.x * step.x) + $f(step.y * step.y)) + $f(step.z * step.z)) < 1.000000013351432E-10)) { return;
}let parts = ($2 = $i(Math.ceil($f($f(Math.sqrt($f($f($f(step.x * step.x) + $f(step.y * step.y)) + $f(step.z * step.z)))) / 0.03999999910593033))), ((1 > $2) ? 1 : $2));
let from = this.at.$copy();
let said = 0;
(this.needs = 0);
if (((this.backTo >= 0) && this.Backs(far))) { (this.went = far);
return;
}
{ let i = 0;
for (; (i < parts); (i = (i + 1 | 0))) { (said = this.Tries($f(step.x / $f(parts)), $f(step.z / $f(parts))));
if ((said !== 0)) { break;
}}
}
(this.went = ($3 = new Vector3().$new_Single_Single_Single($f(this.at.x - from.x), 0, $f(this.at.z - from.z)), $f(Math.sqrt($f($f($f($3.x * $3.x) + $f($3.y * $3.y)) + $f($3.z * $3.z))))));
(this.ahead = $f(this.ahead + $f($f($f($f($f($f(this.at.x - from.x) * this.way.x) + $f($f(this.at.z - from.z) * this.way.z)) - $f(far * 0.11999999731779099)) - this.ahead) * ($4 = $f(dt * 5), ((1 < $4) ? 1 : $4)))));
if (((this.ahead > 0) && ((said === 0) || (this.went > $f(far * 0.30000001192092896))))) { (this.leans = (this.pushes = 0));
(this.easy = $f(this.easy + dt));
if ((this.easy > 2.5)) { (this.retreat = 0.1599999964237213);
}return;
}
if ((said === 2)) { this.Leans(dt);
}(this.pushes = $f(this.pushes + dt));
if (((this.stands && (this.pushes > 0.11999999731779099)) && this.Backs(far))) { return;
}if ((((this.pushes > this.n.hoistsAfter) && (said !== 3)) && this.Hoists())) { (this.pushes = 0);
}}
}
  get Wet() { { return (this.at.y < this.water);
}
}
  Widths() { let $1, $2, $3; { let side = new Vector3().$new_Single_Single_Single(this.way.z, 0, (-this.way.x));
let y = $f(this.at.y + ($2 = $f(($1 = $f(this.tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1)) + 0.12999999523162842), $3 = $f(this.tall * 0.7200000286102295), (($2 > $3) ? $2 : $3)));
this.Near(this.at.x, y, y, this.at.z);
(this.rightFree = $f(this.skin.Meets(this.at.x, y, this.at.z, $f(side.x * 0.5), 0, $f(side.z * 0.5)) * 0.5));
(this.leftFree = $f(this.skin.Meets(this.at.x, y, this.at.z, $f((-side.x) * 0.5), 0, $f((-side.z) * 0.5)) * 0.5));
(this.free = $f(this.leftFree + this.rightFree));
}
}
}
class CaveBodyNumbers {
  constructor() { this.alone = 1.4500000476837158; this.belly = 0.3199999928474426; this.bent = 1; this.falls = 11; this.feetHelp = 0.3499999940395355; this.goesOverIn = 1.100000023841858; this.handOverHand = 0.5; this.hoistsAfter = 0.30000001192092896; this.hoistsIn = 0.75; this.kneelsAfter = 0.2199999988079071; this.knees = 0.6200000047683716; this.ladderPace = 0.75; this.leap = 4.099999904632568; this.liesAfter = 0.30000001192092896; this.lonePace = 0.41999998688697815; this.lowersBy = 2.5999999046325684; this.plainRope = 0.550000011920929; this.restsIn = 4.5; this.risesBy = 1.100000023841858; this.run = 3.5999999046325684; this.slides = 1.2999999523162842; this.slipsAt = 1; this.squeezed = 0.44999998807907104; this.swim = 0.800000011920929; this.tires = false; this.tiresBoth = 38; this.tiresOne = 17; this.topsOutIn = 0.8999999761581421; this.wade = 0.6000000238418579; this.walk = 1.399999976158142; }
}
class CaveFelt {
  constructor() { this.ahead = 0; this.breath = 0; this.breaths = 12; this.close = 0; this.cold = 0; this.draws = 0; this.loud = 0; this.roll = 0; this.scrapes = 0; }
  get Breathes() { { return ((this.breath < 0.4000000059604645) ? $f(Math.sin($f($f($f(this.breath / 0.4000000059604645) * 3.1415927410125732) * 0.5))) : $f(Math.cos($f($f($f($f(this.breath - 0.4000000059604645) / 0.6000000238418579) * 3.1415927410125732) * 0.5))));
}
}
  Step(dt, body, look, dark, weary) { let $1, $2, $3, $4, $5, $6, $7, $8; { let near = CaveFelt_Ahead(body, look);
(this.ahead = $f(this.ahead + $f($f(near - this.ahead) * $f(1 - $f(Math.exp($f((-dt) * ((near > this.ahead) ? 3 : 0.800000011920929))))))));
let here = ($1 = $f(body.turned * 0.800000011920929), $2 = Mathf_Clamp01($f($f(1.149999976158142 - body.tall) / 0.809999942779541)), (($1 > $2) ? $1 : $2));
(this.close = ($3 = $f(this.ahead * 0.75), (($3 > here) ? $3 : here)));
(this.cold = $f(this.cold + $f($f(((body.at.y < body.water) ? Mathf_Clamp01($f(0.4000000059604645 + ($4 = $f(body.water - body.at.y), ((0 > $4) ? 0 : $4)))) : 0) - this.cold) * $f(1 - $f(Math.exp($f((-dt) * ((body.at.y < body.water) ? 5 : 0.30000001192092896))))))));
let want = ($5 = Mathf_Clamp01($f($f($f($f(this.close * 0.800000011920929) + $f(this.cold * 0.4000000059604645)) + $f(weary * 0.5)) + (dark ? 0.25 : 0))), $f(12 + $f($f(27 - 12) * Mathf_Clamp01($5))));
(this.breaths = $f(this.breaths + $f($f(want - this.breaths) * $f(1 - $f(Math.exp($f((-dt) * 0.8999999761581421)))))));
(this.breath = ($6 = $f(this.breath + $f($f(this.breaths / 60) * dt)), Mathf_Clamp_Single_Single_Single($f($6 - $f($f(Math.floor($f($6 / 1))) * 1)), 0, 1)));
(this.loud = Mathf_Clamp01($f($f($f(0.11999999731779099 + $f(0.75 * this.close)) + $f(0.30000001192092896 * weary)) + $f(0.30000001192092896 * this.cold))));
(this.draws = $f(this.draws + $f($f($f(this.close * 7) - this.draws) * $f(1 - $f(Math.exp($f((-dt) * 2)))))));
let leads = ((body.rightFree > body.leftFree) ? 1 : (-1));
(this.roll = $f(this.roll + $f($f($f($f(body.turned * 7) * leads) - this.roll) * $f(1 - $f(Math.exp($f((-dt) * 2.5)))))));
let goes = ((dt > 0) ? $f(body.went / dt) : 0);
(this.scrapes = $f(Mathf_Clamp01(goes) * ($7 = body.turned, $8 = ((body.tall < 0.6200000047683716) ? 1 : 0), (($7 > $8) ? $7 : $8))));
}
}
}
class CaveGrip {
  constructor() { this.a = new Vector3(); this.b = new Vector3(); this.kind = 0; this.offered = true; this.side = new Vector3(); }
  $new(kind, a, b, side) { { (this.kind = kind);
(this.a = a);
(this.b = b);
(this.side = new Vector3().$new_Single_Single_Single(side.x, 0, side.z).normalized);
}
return this; }
  get Feet() { { return (this.kind !== 3);
}
}
  Nearest(to) { { let d = Vector3_op_Subtraction(this.b, this.a);
let long_ = $f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z));
return ((long_ < 9.99999993922529E-09) ? this.a : Vector3_op_Addition(this.a, Vector3_op_Multiply_Vector3_Single(d, Mathf_Clamp01($f(Vector3_Dot(Vector3_op_Subtraction(to, this.a), d) / long_)))));
}
}
}
class CaveHands {
  constructor() { this.body = null; this.climbs = false; this.grips = []; this.laden = false; this.left = new CaveHands_Hand(); this.n = null; this.nextTry = 0; this.onFoot = 0; this.over = 0; this.right = new CaveHands_Hand(); this.ropes = []; this.speed = new Vector3(); this.still = 0; this.teeth = false; this.tired = 0; this.torchHand = 0; this.who = 0; }
  Along(look) { { if (((this.left.closed && (this.left.rope != null)) || (this.right.closed && (this.right.rope != null)))) { return ((Math.abs(look.y) < 0.3400000035762787) ? Vector3_get_zero() : new Vector3().$new_Single_Single_Single(0, ((look.y >= 0) ? 1 : (-1)), 0));
}let side = this.Side();
let d = Vector3_op_Subtraction(look, Vector3_op_Multiply_Vector3_Single(side, Vector3_Dot(look, side)));
if (($f($f($f(side.x * side.x) + $f(side.y * side.y)) + $f(side.z * side.z)) < 0.5)) { (d = new Vector3().$new_Single_Single_Single(0, look.y, 0));
}return (($f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z)))) < 0.3400000035762787) ? Vector3_get_zero() : d.normalized);
}
}
  $new(body, n, who) { { (this.body = body);
(this.n = n);
(this.who = who);
}
return this; }
  Climbs(dt, along, both) { let $1, $2, $3, $4; { let a = (this.left.closed ? this.left : this.right);
let b = ((this.left.closed && this.right.closed) ? this.right : a);
let la = (a.reaching ? a.at : a.to);
let lb = (b.reaching ? b.at : b.to);
let mid = Vector3_op_Multiply_Vector3_Single(Vector3_op_Addition(la, lb), 0.5);
let firm = (a.reaching ? b : (b.reaching ? a : ((a.to.y < b.to.y) ? a : b)));
let side = this.Side();
let under = ((both && (along.y > 0.30000001192092896)) ? ($1 = Mathf_Clamp01($f($f(this.still - 0.10000000149011612) / 0.699999988079071)), $f(1.2799999713897705 + $f($f(0.8199999928474426 - 1.2799999713897705) * Mathf_Clamp01($1)))) : ((both && (along.y < (-0.30000001192092896))) ? 1.8600000143051147 : Mathf_Clamp_Single_Single_Single($f(firm.to.y - this.body.at.y), 1.4500000476837158, 1.8600000143051147)));
let to = Vector3_op_Addition(new Vector3().$new_Single_Single_Single(mid.x, $f(firm.to.y - under), mid.z), Vector3_op_Multiply_Vector3_Single(side, 0.3700000047683716));
let d = Vector3_op_Subtraction(to, this.body.at.$copy());
let pace = $f((this.laden ? this.n.lonePace : this.n.ladderPace) * 1.5);
let far = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
if ((far < 9.999999747378752E-05)) { return;
}let was = this.body.at.$copy();
this.body.Drifts(Vector3_op_Addition(this.body.at.$copy(), Vector3_op_Multiply_Vector3_Single(d, ($4 = ($2 = $f($f(pace * dt) / far), $3 = $f(1 - $f(Math.exp($f((-dt) * 9)))), (($2 < $3) ? $2 : $3)), ((1 < $4) ? 1 : $4)))));
(this.speed = ((dt > 0) ? Vector3_op_Division(Vector3_op_Subtraction(this.body.at.$copy(), was), dt) : Vector3_get_zero()));
}
}
  Falls() { { for (let r of this.ropes) { { r.Leaves(this.who);
}}
(this.climbs = false);
this.body.LetsGo();
(this.body.up = Mathf_Clamp_Single_Single_Single(this.speed.y, (-4), 2));
}
}
  Feet() { { return (((this.left.grip != null) && (this.left.grip.kind !== 3)) || ((this.right.grip != null) && (this.right.grip.kind !== 3)));
}
}
  Goes(h, grip, rope, to, takes) { let $1, $2; { (h.from = (h.closed ? h.at : this.Shoulder));
(h.closed = (h.reaching = true));
(h.grip = grip);
(h.rope = rope);
(h.along = ((rope == null) ? 0 : ($1 = rope.Nearest(to), Mathf_Clamp_Single_Single_Single((rope.knotted ? $f($f($round($f($1 / 0.3499999940395355))) * 0.3499999940395355) : $1), $f((rope.bends ? ($2 = Vector3_op_Subtraction(rope.over, rope.tied), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))) : 0) + 0.05000000074505806), $f(rope.length - 0.05000000074505806)))));
(h.to = to);
(h.took = 0);
(h.takes = takes);
(h.open = 0);
}
}
  Highest() { { let a = ((this.left.rope != null) ? this.left.along : 3.4028234663852886E+38);
let b = ((this.right.rope != null) ? this.right.along : 3.4028234663852886E+38);
return ((a < b) ? a : b);
}
}
  Holds(h, dt) { let $1, $2, $3; { if ((h.rope != null)) { (h.to = h.rope.At(h.along));
} else { if ((h.grip.kind === 3)) { (h.to = h.grip.a);
}}if (!h.reaching) { (h.at = h.to);
return;
}
(h.took = $f(h.took + $f(dt / h.takes)));
let s = ($1 = Mathf_Clamp01(h.took), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))));
(h.at = Vector3_op_Addition(h.from, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(h.to, h.from), s)));
if ((h.took >= 1)) { (h.reaching = false);
}}
}
  Keeps(h, down, look, dt) { let $1, $2, $3; { (h.open = $f(h.open + dt));
if (!down) { this.Opens(h);
(h.slipped = false);
return;
}
if (h.closed) { if (((h.grip != null) && !h.grip.offered)) { this.Opens(h);
} else { this.Holds(h, dt);
}return;
}
if ((h.slipped || (this.body.goes.length > 0))) { return;
}let eye = this.body.Eyes;
let best = 1;
let grip = null;
let rope = null;
let at = eye;
for (let g of this.grips) { { if ((!g.offered || ((((($1 = g.side, $f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))) > 0.5) && !this.climbs) && (Vector3_Dot(Vector3_op_Subtraction(eye, g.a), g.side) < (-0.05000000074505806))) && (eye.y < g.a.y)))) { continue;
}{ let far = 0.4000000059604645;
for (; (far < 2.299999952316284); (far = $f(far + 0.30000001192092896))) { let p = g.Nearest(Vector3_op_Addition(eye, Vector3_op_Multiply_Vector3_Single(look, far)));
let score = this.Scores(p, eye, look, h, g.side);
if ((score >= best)) { continue;
}(best = score);
(grip = g);
(rope = null);
(at = p);
}
}
}
}
for (let r of this.ropes) { { { let far = 0.4000000059604645;
for (; (far < 1.7000000476837158); (far = $f(far + 0.30000001192092896))) { let s = r.Nearest(Vector3_op_Addition(eye, Vector3_op_Multiply_Vector3_Single(look, far)));
if ((s < $f((r.bends ? ($2 = Vector3_op_Subtraction(r.over, r.tied), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))) : 0) + 0.05000000074505806))) { continue;
}let p = r.At(Mathf_Clamp_Single_Single_Single((r.knotted ? $f($f($round($f(s / 0.3499999940395355))) * 0.3499999940395355) : s), $f((r.bends ? ($3 = Vector3_op_Subtraction(r.over, r.tied), $f(Math.sqrt($f($f($f($3.x * $3.x) + $f($3.y * $3.y)) + $f($3.z * $3.z))))) : 0) + 0.05000000074505806), $f(r.length - 0.05000000074505806)));
let score = this.Scores(p, eye, look, h, Vector3_get_zero());
if ((score >= best)) { continue;
}(best = score);
(rope = r);
(grip = null);
(at = p);
}
}
}}
if (((grip == null) && (rope == null))) { return;
}this.Goes(h, grip, rope, at, 0.1599999964237213);
}
}
  Knots() { { return (((this.left.rope != null) && this.left.rope.knotted) || ((this.right.rope != null) && this.right.rope.knotted));
}
}
  LowersOver(look) { let $1, $2, $3; { if ((!this.body.stands || (look.y > (-0.5)))) { return false;
}let h = (($1 = this.left, ($1.closed && !$1.reaching)) ? this.left : (($2 = this.right, ($2.closed && !$2.reaching)) ? this.right : null));
if (((h == null) || (h.to.y > $f(this.body.at.y + 0.3499999940395355)))) { return false;
}let side = new Vector3();
if ((h.rope != null)) { let d = Vector3_op_Subtraction(h.to, this.body.at.$copy());
(side = new Vector3().$new_Single_Single_Single(d.x, 0, d.z).normalized);
}
 else { (side = h.grip.side);
}if ((($f($f($f(side.x * side.x) + $f(side.y * side.y)) + $f(side.z * side.z)) < 0.5) || ((h.grip != null) && (h.grip.kind === 3)))) { return false;
}{ let out2 = 0.20999999344348907;
for (; (out2 < 0.5); (out2 = $f(out2 + 0.05999999865889549))) { let x = $f(h.to.x + $f(side.x * out2));
let z = $f(h.to.z + $f(side.z * out2));
let to = $f($f(h.to.y - 1.2799999713897705) - 0.20000000298023224);
let floor = this.body.Under(x, z, $f(h.to.y + 0.20000000298023224), 1.899999976158142);
if ((floor > $f(h.to.y - 1.2000000476837158))) { continue;
}(to = ($3 = $f(floor + 0.009999999776482582), ((to > $3) ? to : $3)));
{ let k = 0;
for (; (k < 3); (k = (k + 1 | 0))) { let t = ((k === 0) ? this.body.tall : ((k === 1) ? 1.149999976158142 : 0.6200000047683716));
if ((t > this.body.tall)) { continue;
}(this.body.held = true);
if (this.body.Takes(new Vector3().$new_Single_Single_Single(x, to, z), t, this.n.goesOverIn)) { (this.climbs = true);
return true;
}
(this.body.held = false);
}
}
}
}
return false;
}
}
  Mounts(goes, holds, along, takes) { let $1, $2, $3; { for (let r of this.ropes) { { let s = r.Nearest(Vector3_op_Addition(holds.to, Vector3_op_Multiply_Vector3_Single(along, 0.4399999976158142)));
if ((s < $f((r.bends ? ($1 = Vector3_op_Subtraction(r.over, r.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0) + 0.05000000074505806))) { continue;
}let p = r.At(Mathf_Clamp_Single_Single_Single((r.knotted ? $f($f($round($f(s / 0.3499999940395355))) * 0.3499999940395355) : s), $f((r.bends ? ($2 = Vector3_op_Subtraction(r.over, r.tied), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))) : 0) + 0.05000000074505806), $f(r.length - 0.05000000074505806)));
if ((((Vector3_Dot(Vector3_op_Subtraction(p, holds.to), along) < 0.10000000149011612) || (($3 = Vector3_op_Subtraction(p, holds.to), $f(Math.sqrt($f($f($f($3.x * $3.x) + $f($3.y * $3.y)) + $f($3.z * $3.z))))) > 0.8999999761581421)) || !this.Reached(p, Vector3_get_zero()))) { continue;
}this.Goes(goes, null, r, p, takes);
return true;
}
}
return false;
}
}
  Next(goes, holds, along, lone, takes) { let $1, $2, $3, $4, $5; { let side = this.Side();
let across = Vector3_op_Multiply_Vector3_Single(Vector3_Cross(Vector3_get_up(), side), ((goes === this.left) ? (-1) : 1));
if ((Math.abs(along.y) < 0.6000000238418579)) { (across = Vector3_get_zero());
}let ideal = Vector3_op_Subtraction(Vector3_op_Addition(holds.to, Vector3_op_Multiply_Vector3_Single(along, (lone ? 0.36000001430511475 : 0.4399999976158142))), Vector3_op_Multiply_Vector3_Single(across, 0.11999999731779099));
let best = 0.6200000047683716;
let to = null;
let at = ideal;
for (let g of this.grips) { { if ((!g.offered || ((($f($f($f(side.x * side.x) + $f(side.y * side.y)) + $f(side.z * side.z)) > 0.5) && (($1 = g.side, $f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))) > 0.5)) && (Vector3_Dot(side, g.side) < (-0.20000000298023224))))) { continue;
}let p = g.Nearest(ideal);
let gains = Vector3_Dot(Vector3_op_Subtraction(p, holds.to), along);
let off = ($2 = Vector3_op_Subtraction(p, ideal), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z)))));
if (((((gains < 0.10000000149011612) || (off >= best)) || (($3 = Vector3_op_Subtraction(p, goes.to), $f(Math.sqrt($f($f($f($3.x * $3.x) + $f($3.y * $3.y)) + $f($3.z * $3.z))))) < 0.05000000074505806)) || !this.Reached(p, g.side))) { continue;
}(best = off);
(to = g);
(at = p);
}
}
if ((to == null)) { return this.Mounts(goes, holds, along, takes);
}this.Goes(goes, to, null, at, $f(takes * ($5 = $f(($4 = Vector3_op_Subtraction(at, goes.to), $f(Math.sqrt($f($f($f($4.x * $4.x) + $f($4.y * $4.y)) + $f($4.z * $4.z))))) / 0.800000011920929), ((0.699999988079071 > $5) ? 0.699999988079071 : $5))));
return true;
}
}
  get OnRope() { { return ((this.left.closed && (this.left.rope != null)) || (this.right.closed && (this.right.rope != null)));
}
}
  Open(from, to, less) { { let d = Vector3_op_Subtraction(to, from);
let far = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
return ((far < 0.20000000298023224) || (this.body.skin.Free(from, Vector3_op_Division(d, far), $f(far - less)) > $f($f(far - less) - 0.009999999776482582)));
}
}
  Opens(h) { { (h.closed = (h.reaching = false));
(h.grip = null);
(h.rope = null);
}
}
  Other(h) { { return ((h === this.left) ? this.right : this.left);
}
}
  Over(along) { { if (((this.still < this.nextTry) || (along.y <= 0.30000001192092896))) { return false;
}(this.nextTry = $f(this.still + 0.30000001192092896));
return this.TopsOut();
}
}
  Reached(p, side) { let $1, $2, $3, $4; { let s = this.Shoulder;
let flat = $f(Math.sqrt($f($f($f(p.x - s.x) * $f(p.x - s.x)) + $f($f(p.z - s.z) * $f(p.z - s.z)))));
let reach = (this.climbs ? 0.9800000190734863 : 0.9200000166893005);
let low = ((this.climbs || !this.body.stands) ? s.y : ($1 = $f(this.body.at.y + 0.44999998807907104), $4 = ($2 = s.y, $3 = $f(p.y + 0.30000001192092896), (($2 < $3) ? $2 : $3)), (($1 > $4) ? $1 : $4)));
if (($f($f(flat * flat) + $f($f(p.y - low) * $f(p.y - low))) > $f(reach * reach))) { return false;
}let from = new Vector3().$new_Single_Single_Single(s.x, low, s.z);
return (this.Open(from, p, 0.14000000059604645) || this.Open(from, Vector3_op_Addition(Vector3_op_Addition(p, Vector3_op_Multiply_Vector3_Single(side, 0.14000000059604645)), Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.09000000357627869)), 0.019999999552965164));
}
}
  Reaches(dt, along, lone) { let $1, $2, $3, $4; { if ((this.left.reaching || this.right.reaching)) { return;
}if ((($f($f($f(along.x * along.x) + $f(along.y * along.y)) + $f(along.z * along.z)) < 0.5) || (this.body.goes.length > 0))) { (this.still = 0);
return;
}
let goes = (lone ? this.Other(this.Torch) : ((Vector3_Dot(Vector3_op_Subtraction(this.left.to, this.right.to), along) < 0) ? this.left : this.right));
if (!goes.closed) { (goes = this.Other(goes));
}let holds = (lone ? goes : this.Other(goes));
if ((!holds.closed || ((lone && !(((this.left.grip != null) && (this.left.grip.kind !== 3)) || ((this.right.grip != null) && (this.right.grip.kind !== 3)))) && (along.y > 0)))) { (this.still = $f(this.still + dt));
if (this.Over(along)) { (this.still = 0);
}return;
}
let takes = (lone ? this.n.alone : this.n.handOverHand);
if (((this.left.closed && (this.left.rope != null)) || (this.right.closed && (this.right.rope != null)))) { let rope = (holds.rope ?? goes.rope);
let step = (rope.knotted ? 0.3499999940395355 : 0.30000001192092896);
let want = ($1 = $f(((holds.rope == null) ? rope.Nearest(holds.to) : holds.along) - $f(along.y * step)), Mathf_Clamp_Single_Single_Single((rope.knotted ? $f($f($round($f($1 / 0.3499999940395355))) * 0.3499999940395355) : $1), $f((rope.bends ? ($2 = Vector3_op_Subtraction(rope.over, rope.tied), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))) : 0) + 0.05000000074505806), $f(rope.length - 0.05000000074505806)));
let at = rope.At(want);
if ((((Math.abs($f(want - goes.along)) > 0.10000000149011612) && ((along.y < 0) || (want < $f(($3 = ((this.left.rope != null) ? this.left.along : 3.4028234663852886E+38), $4 = ((this.right.rope != null) ? this.right.along : 3.4028234663852886E+38), (($3 < $4) ? $3 : $4)) - 0.05000000074505806)))) && this.Reached(at, Vector3_get_zero()))) { this.Goes(goes, null, rope, at, (rope.knotted ? takes : $f(takes * 1.25)));
(this.still = 0);
return;
}
}
if (this.Next(goes, holds, along, lone, takes)) { (this.still = 0);
} else { (this.still = $f(this.still + dt));
}if (this.Over(along)) { (this.still = 0);
}}
}
  Scores(p, eye, look, h, side) { let $1; { let d = Vector3_op_Subtraction(p, eye);
let far = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
if ((((far > 0.0010000000474974513) && (Vector3_Dot(Vector3_op_Division(d, far), look) < 0.7799999713897705)) && (far > 0.30000001192092896))) { return 9;
}if (!this.Reached(p, side)) { return 9;
}let o = this.Other(h);
if ((o.closed && (($1 = Vector3_op_Subtraction(o.to, p), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) < 0.05999999865889549))) { return 9;
}return $f($f(((far > 0.0010000000474974513) ? $f(1 - Vector3_Dot(Vector3_op_Division(d, far), look)) : 0) * 3) + $f(far * 0.10000000149011612));
}
}
  get Shoulder() { let $1; { return new Vector3().$new_Single_Single_Single(this.body.at.x, $f(this.body.at.y + ($1 = $f(this.body.tall - 0.2800000011920929), ((0.20000000298023224 > $1) ? 0.20000000298023224 : $1))), this.body.at.z);
}
}
  Side() { { let s = Vector3_get_zero();
if ((this.left.closed && (this.left.grip != null))) { (s = Vector3_op_Addition(s, this.left.grip.side));
}if ((this.right.closed && (this.right.grip != null))) { (s = Vector3_op_Addition(s, this.right.grip.side));
}return (($f($f($f(s.x * s.x) + $f(s.y * s.y)) + $f(s.z * s.z)) < 0.009999999776482582) ? Vector3_get_zero() : s.normalized);
}
}
  Stands() { { for (let r of this.ropes) { { r.Leaves(this.who);
}}
(this.climbs = false);
(this.still = 0);
this.body.StandsHere();
}
}
  Starts(both, along) { { if ((this.left.reaching || this.right.reaching)) { return false;
}if (!this.body.stands) { return true;
}return (both && (along.y > 0.30000001192092896));
}
}
  Step(dt, leftDown, rightDown, look, wish) { let $1, $2, $3; { (look = look.normalized);
let both = (leftDown && rightDown);
let lone = ((this.torchHand !== 0) && !this.teeth);
this.Keeps(this.left, leftDown, look, dt);
this.Keeps(this.right, rightDown, look, dt);
if (((this.torchHand !== 0) && this.Torch.closed)) { (this.teeth = true);
} else { if ((((this.teeth && !this.climbs) && !this.left.closed) && !this.right.closed)) { (this.teeth = false);
}}(lone = ((this.torchHand !== 0) && !this.teeth));
(this.laden = lone);
this.Tires(dt);
if ((this.body.goes.length > 0)) { if (this.climbs) { this.body.Step(dt, Vector3_get_zero(), false, false);
}return;
}
if ((!this.left.closed && !this.right.closed)) { if (this.climbs) { this.Falls();
}return;
}
if (lone) { (both = this.Other(this.Torch).closed);
}let along = this.Along(look);
if (!this.climbs) { if (this.LowersOver(look)) { return;
}if (!this.Starts(both, along)) { return;
}}
(this.climbs = true);
if ((both || (lone && ($f($f($f(along.x * along.x) + $f(along.y * along.y)) + $f(along.z * along.z)) > 0)))) { this.Reaches(dt, along, lone);
} else { (this.still = 0);
}if ((this.still <= 0)) { (this.nextTry = 0.11999999731779099);
}if (((this.left.closed && (this.left.rope != null)) || (this.right.closed && (this.right.rope != null)))) { this.Swings(dt, wish, along);
} else { this.Climbs(dt, along, both);
}this.body.Hangs(dt);
this.Stretched(dt);
(this.onFoot = (($1 = this.body, $3 = $1.Under5($1.at.x, $f($f($1.at.y + ($2 = $f($1.tall - 0.25999999046325684), ((0.46000000834465027 < $2) ? 0.46000000834465027 : $2))) + 0.12999999523162842), $1.at.z), (($3 > $f($1.at.y - 0.05999999865889549)) && ($3 < $f($1.at.y + 0.10000000149011612)))) ? $f(this.onFoot + dt) : 0));
if (((((this.onFoot > 0) && (along.y <= 0)) && !this.left.reaching) && !this.right.reaching)) { this.Stands();
}}
}
  Stretched(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let far = 0;
let s = this.Shoulder;
if (($1 = this.left, ($1.closed && !$1.reaching))) { (far = ($3 = ($2 = Vector3_op_Subtraction(this.left.to, s), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))), ((far > $3) ? far : $3)));
}if (($4 = this.right, ($4.closed && !$4.reaching))) { (far = ($6 = ($5 = Vector3_op_Subtraction(this.right.to, s), $f(Math.sqrt($f($f($f($5.x * $5.x) + $f($5.y * $5.y)) + $f($5.z * $5.z))))), ((far > $6) ? far : $6)));
}(this.over = ((far > 1.25) ? $f(this.over + dt) : 0));
if ((this.over < 0.4000000059604645)) { return;
}(this.over = 0);
let h = ((($7 = this.left, ($7.closed && !$7.reaching)) && (!($8 = this.right, ($8.closed && !$8.reaching)) || (($9 = Vector3_op_Subtraction(this.left.to, s), $f($f($f($9.x * $9.x) + $f($9.y * $9.y)) + $f($9.z * $9.z))) > ($10 = Vector3_op_Subtraction(this.right.to, s), $f($f($f($10.x * $10.x) + $f($10.y * $10.y)) + $f($10.z * $10.z)))))) ? this.left : this.right);
this.Opens(h);
(h.slipped = true);
}
}
  Swings(dt, wish, along) { let $1, $2, $3, $4, $5; { let up = (((this.left.rope != null) && (((this.right.rope == null) || !this.right.closed) || (this.left.along <= this.right.along))) ? this.left : this.right);
if (((up.reaching && this.Other(up).closed) && (this.Other(up).rope != null))) { (up = this.Other(up));
}let rope = up.rope;
let hold = rope.At(up.along);
let load = (rope.Of(this.who) ?? rope.Takes(this.who, up.along, hold, (this.body.stands ? Vector3_get_zero() : this.speed), dt));
let pace = $f((rope.knotted ? 1 : ((along.y < 0) ? $f(this.n.slides / this.n.ladderPace) : this.n.plainRope)) * this.n.ladderPace);
(load.along = ($1 = load.along, $2 = up.along, $3 = $f(pace * dt), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
(load.push = Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single(wish.x, 0, wish.z), 1.5));
let out2 = new Vector3().$new_Single_Single_Single($f(this.body.at.x - load.at.x), 0, $f(this.body.at.z - load.at.z));
if (($f(Math.sqrt($f($f($f(out2.x * out2.x) + $f(out2.y * out2.y)) + $f(out2.z * out2.z)))) > 0.1599999964237213)) { (out2 = Vector3_op_Multiply_Vector3_Single(out2.normalized, 0.1599999964237213));
}let to = Vector3_op_Addition(new Vector3().$new_Single_Single_Single(load.at.x, $f(load.at.y - 1.7200000286102295), load.at.z), out2);
let was = this.body.at.$copy();
let d = Vector3_op_Subtraction(to, this.body.at.$copy());
let most = $f(9 * dt);
if (($f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z)))) > most)) { (d = Vector3_op_Multiply_Vector3_Single(d.normalized, most));
}this.body.Drifts(Vector3_op_Addition(this.body.at.$copy(), d));
(this.speed = ((dt > 0) ? Vector3_op_Division(Vector3_op_Subtraction(this.body.at.$copy(), was), dt) : Vector3_get_zero()));
let off = Vector3_op_Subtraction(Vector3_op_Subtraction(this.body.at.$copy(), was), d);
if (($f(Math.sqrt($f($f($f(off.x * off.x) + $f(off.y * off.y)) + $f(off.z * off.z)))) < 0.003000000026077032)) { return;
}let stopped = Vector3_op_Subtraction(new Vector3().$new_Single_Single_Single(this.body.at.x, $f(this.body.at.y + 1.7200000286102295), this.body.at.z), out2);
(load.at = new Vector3().$new_Single_Single_Single(stopped.x, ($4 = load.at.y, $5 = stopped.y, (($4 > $5) ? $4 : $5)), stopped.z));
(load.was = Vector3_op_Subtraction(Vector3_op_Subtraction(load.at, Vector3_op_Multiply_Vector3_Single(this.speed, $f(dt * 0.4000000059604645))), Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single(off.x, 0, off.z), 0.25)));
}
}
  Tires(dt) { let $1; { if (!this.n.tires) { (this.tired = 0);
return;
}
if (!this.climbs) { (this.tired = ($1 = $f(this.tired - $f(dt / this.n.restsIn)), ((0 > $1) ? 0 : $1)));
return;
}
let one = (this.left.closed !== this.right.closed);
let by = $f(1 / (one ? this.n.tiresOne : this.n.tiresBoth));
if (((this.left.closed && (this.left.rope != null)) || (this.right.closed && (this.right.rope != null)))) { (by = $f(by * ((((this.left.rope != null) && this.left.rope.knotted) || ((this.right.rope != null) && this.right.rope.knotted)) ? 1 : 1.399999976158142)));
} else { if ((((this.left.grip != null) && (this.left.grip.kind !== 3)) || ((this.right.grip != null) && (this.right.grip.kind !== 3)))) { (by = $f(by * this.n.feetHelp));
}}(this.tired = $f(this.tired + $f(by * dt)));
if ((this.tired < this.n.slipsAt)) { return;
}let slips = ((this.left.closed && (!this.right.closed || (this.left.to.y < this.right.to.y))) ? this.left : this.right);
this.Opens(slips);
(slips.slipped = true);
(this.tired = (one ? this.n.slipsAt : $f(this.n.slipsAt - 0.20000000298023224)));
}
}
  TopsOut() { { let side = this.Side();
let hold = ((((this.left.to.y > this.right.to.y) && this.left.closed) || !this.right.closed) ? this.left : this.right);
let way = (($f($f($f(side.x * side.x) + $f(side.y * side.y)) + $f(side.z * side.z)) > 0.5) ? new Vector3().$new_Single_Single_Single((-side.x), 0, (-side.z)) : Vector3_get_zero());
if (((hold.rope != null) && hold.rope.bends)) { (way = new Vector3().$new_Single_Single_Single($f(hold.rope.tied.x - hold.rope.over.x), 0, $f(hold.rope.tied.z - hold.rope.over.z)).normalized);
}{ let turn = 0;
for (; (turn < 8); (turn = (turn + 1 | 0))) { let w = way;
if (($f($f($f(way.x * way.x) + $f(way.y * way.y)) + $f(way.z * way.z)) < 0.5)) { (w = new Vector3().$new_Single_Single_Single($f(Math.sin($f($f($f(turn) * 3.1415927410125732) / 4))), 0, $f(Math.cos($f($f($f(turn) * 3.1415927410125732) / 4)))));
} else { if ((turn > 2)) { return false;
} else { if ((turn > 0)) { (w = new Vector3().$new_Single_Single_Single($f($f(way.x * 0.8199999928474426) + $f(way.z * ((turn === 1) ? 0.5699999928474426 : (-0.5699999928474426)))), 0, $f($f(way.z * 0.8199999928474426) - $f(way.x * ((turn === 1) ? 0.5699999928474426 : (-0.5699999928474426))))));
}}}{ let ahead = 0.23999999463558197;
for (; (ahead < 0.9200000166893005); (ahead = $f(ahead + 0.11999999731779099))) { let x = $f(hold.to.x + $f(w.x * ahead));
let z = $f(hold.to.z + $f(w.z * ahead));
let floor = this.body.Under(x, z, $f(hold.to.y + 0.75), 1.100000023841858);
if (((floor < $f(this.body.at.y + 0.3499999940395355)) || (floor > $f(hold.to.y + 0.6000000238418579)))) { continue;
}{ let k = 0;
for (; (k < 4); (k = (k + 1 | 0))) { let t = ((k === 0) ? this.body.tall : ((k === 1) ? 1.149999976158142 : ((k === 2) ? 0.6200000047683716 : 0.3400000035762787)));
if (((t > this.body.tall) || !this.body.Takes(new Vector3().$new_Single_Single_Single(x, floor, z), t, this.n.topsOutIn))) { continue;
}for (let rope of this.ropes) { { rope.Leaves(this.who);
}}
(this.climbs = false);
(this.body.held = false);
(this.left.slipped = (this.right.slipped = true));
this.Opens(this.left);
this.Opens(this.right);
return true;
}
}
}
}
}
}
return false;
}
}
  get Torch() { { return ((this.torchHand < 0) ? this.left : this.right);
}
}
  get Trembling() { { return (this.n.tires ? Mathf_Clamp01($f($f(this.tired - 0.6000000238418579) / $f(this.n.slipsAt - 0.6000000238418579))) : 0);
}
}
}
class CaveHands_Hand {
  constructor() { this.along = 0; this.at = new Vector3(); this.closed = false; this.from = new Vector3(); this.grip = null; this.open = 0; this.reaching = false; this.rope = null; this.slipped = false; this.takes = 0; this.to = new Vector3(); this.took = 0; }
  get Holds() { { return (this.closed && !this.reaching);
}
}
}
class CaveRope {
  constructor() { this.before = null; this.bends = false; this.chain = null; this.holder = (-1); this.knotted = false; this.length = 0; this.loads = []; this.most = 0; this.over = new Vector3(); this.tied = new Vector3(); }
  At(along) { let $1, $2; { let u = $f(Mathf_Clamp_Single_Single_Single($f(along / this.length), 0, 1) * $f((this.chain.length - 1 | 0)));
let i = ($1 = (this.chain.length - 2 | 0), $2 = $i(Math.floor(u)), (($1 < $2) ? $1 : $2));
return Vector3_op_Addition($at(this.chain, i), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.chain, (i + 1 | 0)), $at(this.chain, i)), $f(u - $f(i))));
}
}
  $new(tied, over, bends, length, knotted) { let $1, $2; { (this.tied = tied);
(this.over = (bends ? over : tied));
(this.bends = bends);
(this.length = length);
(this.knotted = knotted);
(this.most = length);
(this.chain = $made(($i(Math.ceil($f(length / 0.25))) + 1 | 0), () => new Vector3()));
(this.before = $made(this.chain.length, () => new Vector3()));
{ let i = 0;
for (; (i < this.chain.length); (i = (i + 1 | 0))) { $put(this.before, i, $put(this.chain, i, Vector3_op_Addition(this.over, Vector3_op_Multiply_Vector3_Single(Vector3_get_down(), ($2 = $f($f($f($f(i) * length) / $f((this.chain.length - 1 | 0))) - (this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0)), ((0 > $2) ? 0 : $2))))));
}}
}
return this; }
  Chains(dt, skin) { let $1, $2; { let n = this.chain.length;
let each = $f(this.length / $f((n - 1 | 0)));
{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { let v = Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.chain, i), $at(this.before, i)), 0.9700000286102295);
if (($f(Math.sqrt($f($f($f(v.x * v.x) + $f(v.y * v.y)) + $f(v.z * v.z)))) > 0.20000000298023224)) { (v = Vector3_op_Multiply_Vector3_Single(v.normalized, 0.20000000298023224));
}$put(this.before, i, $at(this.chain, i));
$put(this.chain, i, Vector3_op_Addition($at(this.chain, i), Vector3_op_Addition(v, Vector3_op_Multiply_Vector3_Single(Vector3_get_down(), $f($f(9.8100004196167 * dt) * dt)))));
}
}
{ let turn = 0;
for (; (turn < 24); (turn = (turn + 1 | 0))) { { let i = 0;
for (; ((i + 1 | 0) < n); (i = (i + 1 | 0))) { let d = Vector3_op_Subtraction($at(this.chain, (i + 1 | 0)), $at(this.chain, i));
let now = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
if (((now <= each) || (now < 9.999999974752427E-07))) { continue;
}(d = Vector3_op_Multiply_Vector3_Single(d, $f($f($f(now - each) / now) * 0.5)));
$put(this.chain, i, Vector3_op_Addition($at(this.chain, i), d));
$put(this.chain, (i + 1 | 0), Vector3_op_Subtraction($at(this.chain, (i + 1 | 0)), d));
}
}
this.Pins(each);
}
}
if ((skin == null)) { return;
}{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { if (($f($f(i) * each) < $f((this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0) + 0.10000000149011612))) { continue;
}skin.GatherRound($at(this.chain, i).x, $at(this.chain, i).y, $at(this.chain, i).z, 0.02500000037252903);
let into = ($2 = $at(this.chain, i).y, skin.Deep_Single_Single_Single_Single_Single($at(this.chain, i).x, $2, $2, $at(this.chain, i).z, 0.02500000037252903));
if ((into <= 0)) { continue;
}$put(this.chain, i, Vector3_op_Addition($at(this.chain, i), Vector3_op_Multiply_Vector3_Single(new Vector3().$new_Single_Single_Single(skin.outX, skin.outY, skin.outZ), into)));
$put(this.before, i, $at(this.chain, i));
}
}
}
}
  get Laid() { let $1; { return (this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0);
}
}
  Leaves(who) { { { let i = (this.loads.length - 1 | 0);
for (; (i >= 0); (i = (i - 1 | 0))) { if (($at(this.loads, i).who === who)) { $removeAt(this.loads, i);
}}}
}
}
  Lets(by) { let $1, $2, $3; { (this.length = Mathf_Clamp_Single_Single_Single($f(this.length + by), ($2 = $f((this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0) + 0.6000000238418579), $3 = $f(((this.loads.length === 0) ? 0 : $at(this.loads, (this.loads.length - 1 | 0)).along) + 0.30000001192092896), (($2 > $3) ? $2 : $3)), this.most));
}
}
  Lowest() { { return ((this.loads.length === 0) ? 0 : $at(this.loads, (this.loads.length - 1 | 0)).along);
}
}
  Nearest(to) { let $1, $2; { let best = 3.4028234663852886E+38;
let along = 0;
let each = $f(this.length / $f((this.chain.length - 1 | 0)));
{ let i = 0;
for (; ((i + 1 | 0) < this.chain.length); (i = (i + 1 | 0))) { let d = Vector3_op_Subtraction($at(this.chain, (i + 1 | 0)), $at(this.chain, i));
let u = Mathf_Clamp01($f(Vector3_Dot(Vector3_op_Subtraction(to, $at(this.chain, i)), d) / ($1 = $f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z)), (($1 > 9.99999993922529E-09) ? $1 : 9.99999993922529E-09))));
let far = ($2 = Vector3_op_Subtraction(Vector3_op_Addition($at(this.chain, i), Vector3_op_Multiply_Vector3_Single(d, u)), to), $f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z)));
if ((far >= best)) { continue;
}(best = far);
(along = $f($f($f(i) + u) * each));
}
}
return along;
}
}
  Of(who) { { for (let l of this.loads) { { if ((l.who === who)) { return l;
}}}
return null;
}
}
  Pins(each) { let $1, $2; { $put(this.chain, 0, this.tied);
{ let i = 1;
for (; ((this.bends && (i < this.chain.length)) && ($f($f(i) * each) <= (this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0))); (i = (i + 1 | 0))) { $put(this.chain, i, Vector3_op_Addition(this.tied, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(this.over, this.tied), $f($f($f(i) * each) / (this.bends ? ($2 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($2.x * $2.x) + $f($2.y * $2.y)) + $f($2.z * $2.z))))) : 0)))));
}}
for (let l of this.loads) { { let u = $f(l.along / each);
let i = Mathf_Clamp_Int32_Int32_Int32($i(Math.floor(u)), 0, (this.chain.length - 2 | 0));
let s = Mathf_Clamp01($f(u - $f(i)));
let off = Vector3_op_Subtraction(l.at, Vector3_op_Addition($at(this.chain, i), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction($at(this.chain, (i + 1 | 0)), $at(this.chain, i)), s)));
let w = $f($f($f(1 - s) * $f(1 - s)) + $f(s * s));
$put(this.chain, i, Vector3_op_Addition($at(this.chain, i), Vector3_op_Multiply_Vector3_Single(off, $f($f(1 - s) / w))));
$put(this.chain, (i + 1 | 0), Vector3_op_Addition($at(this.chain, (i + 1 | 0)), Vector3_op_Multiply_Vector3_Single(off, $f(s / w))));
}
}
}
}
  get Slips() { { return ((this.holder >= 0) && (this.loads.length > 1));
}
}
  Snapped(along) { let $1; { return Mathf_Clamp_Single_Single_Single((this.knotted ? $f($f($round($f(along / 0.3499999940395355))) * 0.3499999940395355) : along), $f((this.bends ? ($1 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) : 0) + 0.05000000074505806), $f(this.length - 0.05000000074505806));
}
}
  Step(dt, skin) { let $1, $2, $3, $4, $5, $6; { if (((this.holder >= 0) && (this.loads.length > 1))) { (this.length = ($1 = $f(this.most + 6), $2 = $f(this.length + $f(0.3499999940395355 * dt)), (($1 < $2) ? $1 : $2)));
for (let l of this.loads) { { (l.along = ($3 = $f(this.length - 0.10000000149011612), $4 = $f(l.along + $f(0.3499999940395355 * dt)), (($3 < $4) ? $3 : $4)));
}}
}
let damp = $f(Math.exp($f((-0.2199999988079071) * dt)));
for (let l of this.loads) { { let v = Vector3_op_Addition(Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(l.at, l.was), damp), Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(l.push, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 9.8100004196167)), $f(dt * dt)));
if (($f(Math.sqrt($f($f($f(v.x * v.x) + $f(v.y * v.y)) + $f(v.z * v.z)))) > $f(12 * dt))) { (v = Vector3_op_Multiply_Vector3_Single(v.normalized, $f(12 * dt)));
}(l.was = l.at);
(l.at = Vector3_op_Addition(l.at, v));
(l.push = Vector3_get_zero());
}
}
{ let turn = 0;
for (; (turn < 12); (turn = (turn + 1 | 0))) { { let i = 0;
for (; (i < this.loads.length); (i = (i + 1 | 0))) { let l = $at(this.loads, i);
let from = ((i === 0) ? this.over : $at(this.loads, (i - 1 | 0)).at);
let far = ($6 = $f(l.along - ((i === 0) ? (this.bends ? ($5 = Vector3_op_Subtraction(this.over, this.tied), $f(Math.sqrt($f($f($f($5.x * $5.x) + $f($5.y * $5.y)) + $f($5.z * $5.z))))) : 0) : $at(this.loads, (i - 1 | 0)).along)), ((0.05000000074505806 > $6) ? 0.05000000074505806 : $6));
let d = Vector3_op_Subtraction(l.at, from);
let now = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
if (((now <= far) || (now < 9.999999747378752E-06))) { continue;
}(d = Vector3_op_Multiply_Vector3_Single(d, $f($f(now - far) / now)));
if ((i === 0)) { (l.at = Vector3_op_Subtraction(l.at, d));
continue;
}
let share = $f($at(this.loads, (i - 1 | 0)).mass / $f($at(this.loads, (i - 1 | 0)).mass + l.mass));
(l.at = Vector3_op_Subtraction(l.at, Vector3_op_Multiply_Vector3_Single(d, share)));
($at(this.loads, (i - 1 | 0)).at = Vector3_op_Addition($at(this.loads, (i - 1 | 0)).at, Vector3_op_Multiply_Vector3_Single(d, $f(1 - share))));
}
}
}}
this.Chains(dt, skin);
}
}
  Takes(who, along, at, speed, dt) { let $1; { this.Leaves(who);
let l = ($1 = new CaveRope_Load(), ($1.who = who), ($1.along = along), ($1.at = at), ($1.was = Vector3_op_Subtraction(at, Vector3_op_Multiply_Vector3_Single(speed, dt))), $1);
let i = 0;
{ while ((((i < this.loads.length) && ($at(this.loads, i).along <= along)))) { (i = (i + 1 | 0));
}}
this.loads.splice(i, 0, l);
return l;
}
}
}
class CaveRope_Load {
  constructor() { this.along = 0; this.at = new Vector3(); this.mass = 75; this.push = new Vector3(); this.was = new Vector3(); this.who = 0; }
}
class CaveSkin {
  constructor() { this.all = null; this.close = []; this.deep = 0; this.first = null; this.flat = null; this.held = null; this.high = 0; this.hitX = 0; this.hitY = 0; this.hitZ = 0; this.many = 0; this.most = 0; this.near = []; this.now = 0; this.outX = 0; this.outY = 0; this.outZ = 0; this.round = null; this.stamp = null; this.wide = 0; this.x0 = 0; this.y0 = 0; this.z0 = 0; }
  Boxed(t, way) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24; { let o = Math.imul(t, 9);
let i0 = $i(Math.floor($f($f(($1 = $at(this.all, o), $4 = ($2 = $at(this.all, (o + 3 | 0)), $3 = $at(this.all, (o + 6 | 0)), (($2 < $3) ? $2 : $3)), (($1 < $4) ? $1 : $4)) - this.x0) / 0.6000000238418579)));
let i1 = $i(Math.floor($f($f(($5 = $at(this.all, o), $8 = ($6 = $at(this.all, (o + 3 | 0)), $7 = $at(this.all, (o + 6 | 0)), (($6 > $7) ? $6 : $7)), (($5 > $8) ? $5 : $8)) - this.x0) / 0.6000000238418579)));
let j0 = $i(Math.floor($f($f(($9 = $at(this.all, (o + 1 | 0)), $12 = ($10 = $at(this.all, (o + 4 | 0)), $11 = $at(this.all, (o + 7 | 0)), (($10 < $11) ? $10 : $11)), (($9 < $12) ? $9 : $12)) - this.y0) / 0.6000000238418579)));
let j1 = $i(Math.floor($f($f(($13 = $at(this.all, (o + 1 | 0)), $16 = ($14 = $at(this.all, (o + 4 | 0)), $15 = $at(this.all, (o + 7 | 0)), (($14 > $15) ? $14 : $15)), (($13 > $16) ? $13 : $16)) - this.y0) / 0.6000000238418579)));
let k0 = $i(Math.floor($f($f(($17 = $at(this.all, (o + 2 | 0)), $20 = ($18 = $at(this.all, (o + 5 | 0)), $19 = $at(this.all, (o + 8 | 0)), (($18 < $19) ? $18 : $19)), (($17 < $20) ? $17 : $20)) - this.z0) / 0.6000000238418579)));
let k1 = $i(Math.floor($f($f(($21 = $at(this.all, (o + 2 | 0)), $24 = ($22 = $at(this.all, (o + 5 | 0)), $23 = $at(this.all, (o + 8 | 0)), (($22 > $23) ? $22 : $23)), (($21 > $24) ? $21 : $24)) - this.z0) / 0.6000000238418579)));
{ let i = i0;
for (; (i <= i1); (i = (i + 1 | 0))) { { let j = j0;
for (; (j <= j1); (j = (j + 1 | 0))) { { let k = k0;
for (; (k <= k1); (k = (k + 1 | 0))) { let c = (Math.imul((Math.imul(i, this.high) + j | 0), this.deep) + k | 0);
if ((way > 0)) { $put(this.first, c, ($at(this.first, c) + 1 | 0));
} else { $put(this.held, $put(this.first, c, ($at(this.first, c) - 1 | 0)), t);
}}
}
}}
}}
}
}
  $new(all) { let $1, $2, $3, $4, $5, $6; { (this.all = all);
(this.many = (all.length / 9 | 0));
(this.flat = $made(Math.imul(this.many, 4), () => 0));
(this.round = $made(Math.imul(this.many, 4), () => 0));
(this.stamp = $made(this.many, () => 0));
let ax = 3.4028234663852886E+38;
let ay = 3.4028234663852886E+38;
let az = 3.4028234663852886E+38;
let bx = (-3.4028234663852886E+38);
let by = (-3.4028234663852886E+38);
let bz = (-3.4028234663852886E+38);
{ let i = 0;
for (; (i < Math.imul(this.many, 9)); (i = (i + 3 | 0))) { (ax = ($1 = $at(all, i), ((ax < $1) ? ax : $1)));
(ay = ($2 = $at(all, (i + 1 | 0)), ((ay < $2) ? ay : $2)));
(az = ($3 = $at(all, (i + 2 | 0)), ((az < $3) ? az : $3)));
(bx = ($4 = $at(all, i), ((bx > $4) ? bx : $4)));
(by = ($5 = $at(all, (i + 1 | 0)), ((by > $5) ? by : $5)));
(bz = ($6 = $at(all, (i + 2 | 0)), ((bz > $6) ? bz : $6)));
}
}
if ((this.many === 0)) { (ax = (ay = (az = (bx = (by = (bz = 0))))));
}(this.x0 = $f(ax - 0.6000000238418579));
(this.y0 = $f(ay - 0.6000000238418579));
(this.z0 = $f(az - 0.6000000238418579));
(this.wide = ($i(Math.floor($f($f(bx - this.x0) / 0.6000000238418579))) + 2 | 0));
(this.high = ($i(Math.floor($f($f(by - this.y0) / 0.6000000238418579))) + 2 | 0));
(this.deep = ($i(Math.floor($f($f(bz - this.z0) / 0.6000000238418579))) + 2 | 0));
(this.first = $made((Math.imul(Math.imul(this.wide, this.high), this.deep) + 1 | 0), () => 0));
{ let t = 0;
for (; (t < this.many); (t = (t + 1 | 0))) { this.Faces(t);
}}
{ let t = 0;
for (; (t < this.many); (t = (t + 1 | 0))) { this.Boxed(t, 1);
}}
{ let i = 1;
for (; (i < this.first.length); (i = (i + 1 | 0))) { $put(this.first, i, ($at(this.first, i) + $at(this.first, (i - 1 | 0)) | 0));
}}
(this.held = $made($at(this.first, (this.first.length - 1 | 0)), () => 0));
{ let t = (this.many - 1 | 0);
for (; (t >= 0); (t = (t - 1 | 0))) { this.Boxed(t, (-1));
}}
}
return this; }
  Column(t, f, x, lo, hi, z, r, a, b) { { if (($f(a * b) < 0)) { let y = $f(lo + $f($f($f(hi - lo) * a) / $f(a - b)));
if (this.Inside(t, f, x, y, z)) { (this.most = r);
let side = $f(Math.sqrt($f($f($at(this.flat, f) * $at(this.flat, f)) + $f($at(this.flat, (f + 2 | 0)) * $at(this.flat, (f + 2 | 0))))));
(this.outX = ((side > 0.009999999776482582) ? $f($at(this.flat, f) / side) : 0));
(this.outY = ((side > 0.009999999776482582) ? 0 : 1));
(this.outZ = ((side > 0.009999999776482582) ? $f($at(this.flat, (f + 2 | 0)) / side) : 0));
return;
}
}
this.Nearest(t, x, lo, z);
this.Nearer($f(x - this.hitX), $f(lo - this.hitY), $f(z - this.hitZ), r, f);
if (($f(hi - lo) < 9.999999747378752E-06)) { return;
}this.Nearest(t, x, hi, z);
this.Nearer($f(x - this.hitX), $f(hi - this.hitY), $f(z - this.hitZ), r, f);
{ let e = 0;
for (; (e < 3); (e = (e + 1 | 0))) { let p = (t + Math.imul(e, 3) | 0);
let q = (t + Math.imul(((e + 1 | 0) % 3 | 0), 3) | 0);
let ex = $f($at(this.all, q) - $at(this.all, p));
let ez = $f($at(this.all, (q + 2 | 0)) - $at(this.all, (p + 2 | 0)));
let long_ = $f($f(ex * ex) + $f(ez * ez));
if ((long_ < 1.000000013351432E-10)) { continue;
}let u = Mathf_Clamp01($f($f($f($f(x - $at(this.all, p)) * ex) + $f($f(z - $at(this.all, (p + 2 | 0))) * ez)) / long_));
let y = $f($at(this.all, (p + 1 | 0)) + $f($f($at(this.all, (q + 1 | 0)) - $at(this.all, (p + 1 | 0))) * u));
if (((y <= lo) || (y >= hi))) { continue;
}this.Nearer($f($f(x - $at(this.all, p)) - $f(ex * u)), 0, $f($f(z - $at(this.all, (p + 2 | 0))) - $f(ez * u)), r, f);
}
}
}
}
  Deep_Single_Single_Single_Single(x, y, z, r) { { return this.Deep_Single_Single_Single_Single_Single(x, y, y, z, r);
}
}
  Deep_Single_Single_Single_Single_Single(x, lo, hi, z, r) { let $1; { (this.most = 0);
let mid = $f($f(lo + hi) * 0.5);
let half = $f($f(hi - lo) * 0.5);
{ let n = 0;
for (; (n < this.near.length); (n = (n + 1 | 0))) { let c = Math.imul(n, 4);
let cx = $f($at(this.close, c) - x);
let cz = $f($at(this.close, (c + 2 | 0)) - z);
let reach = $f($f($at(this.close, (c + 3 | 0)) + r) - this.most);
let off = $f($f(cx * cx) + $f(cz * cz));
if ((off > $f(reach * reach))) { continue;
}let cy = ($1 = $f(Math.abs($f($at(this.close, (c + 1 | 0)) - mid)) - half), ((0 > $1) ? 0 : $1));
if (($f(off + $f(cy * cy)) > $f(reach * reach))) { continue;
}let f = Math.imul($at(this.near, n), 4);
let level = $f($f($f($at(this.flat, f) * x) + $f($at(this.flat, (f + 2 | 0)) * z)) - $at(this.flat, (f + 3 | 0)));
let a = $f(level + $f($at(this.flat, (f + 1 | 0)) * lo));
let b = $f(level + $f($at(this.flat, (f + 1 | 0)) * hi));
if ((((a >= $f(r - this.most)) && (b >= $f(r - this.most))) || ((a <= $f(this.most - r)) && (b <= $f(this.most - r))))) { continue;
}this.Column(Math.imul($at(this.near, n), 9), f, x, lo, hi, z, r, a, b);
}
}
return this.most;
}
}
  Faces(t) { let $1; { let i = Math.imul(t, 9);
let cx = $f($f($f($at(this.all, i) + $at(this.all, (i + 3 | 0))) + $at(this.all, (i + 6 | 0))) / 3);
let cy = $f($f($f($at(this.all, (i + 1 | 0)) + $at(this.all, (i + 4 | 0))) + $at(this.all, (i + 7 | 0))) / 3);
let cz = $f($f($f($at(this.all, (i + 2 | 0)) + $at(this.all, (i + 5 | 0))) + $at(this.all, (i + 8 | 0))) / 3);
let far = 0;
{ let e = i;
for (; (e < (i + 9 | 0)); (e = (e + 3 | 0))) { (far = ($1 = $f($f($f($f($at(this.all, e) - cx) * $f($at(this.all, e) - cx)) + $f($f($at(this.all, (e + 1 | 0)) - cy) * $f($at(this.all, (e + 1 | 0)) - cy))) + $f($f($at(this.all, (e + 2 | 0)) - cz) * $f($at(this.all, (e + 2 | 0)) - cz))), ((far > $1) ? far : $1)));
}}
$put(this.round, Math.imul(t, 4), cx);
$put(this.round, (Math.imul(t, 4) + 1 | 0), cy);
$put(this.round, (Math.imul(t, 4) + 2 | 0), cz);
$put(this.round, (Math.imul(t, 4) + 3 | 0), $f($f(Math.sqrt(far)) + 9.999999747378752E-05));
let ux = $f($at(this.all, (i + 3 | 0)) - $at(this.all, i));
let uy = $f($at(this.all, (i + 4 | 0)) - $at(this.all, (i + 1 | 0)));
let uz = $f($at(this.all, (i + 5 | 0)) - $at(this.all, (i + 2 | 0)));
let vx = $f($at(this.all, (i + 6 | 0)) - $at(this.all, i));
let vy = $f($at(this.all, (i + 7 | 0)) - $at(this.all, (i + 1 | 0)));
let vz = $f($at(this.all, (i + 8 | 0)) - $at(this.all, (i + 2 | 0)));
let nx = $f($f(uy * vz) - $f(uz * vy));
let ny = $f($f(uz * vx) - $f(ux * vz));
let nz = $f($f(ux * vy) - $f(uy * vx));
let long_ = $f(Math.sqrt($f($f($f(nx * nx) + $f(ny * ny)) + $f(nz * nz))));
if ((long_ < 9.999999717180685E-10)) { return;
}$put(this.flat, Math.imul(t, 4), $f(nx / long_));
$put(this.flat, (Math.imul(t, 4) + 1 | 0), $f(ny / long_));
$put(this.flat, (Math.imul(t, 4) + 2 | 0), $f(nz / long_));
$put(this.flat, (Math.imul(t, 4) + 3 | 0), $f($f($f($f(nx * $at(this.all, i)) + $f(ny * $at(this.all, (i + 1 | 0)))) + $f(nz * $at(this.all, (i + 2 | 0)))) / long_));
}
}
  Floor(x, y, z, r, far) { { let best = $f(y - far);
let least = best;
{ let n = 0;
for (; (n < this.near.length); (n = (n + 1 | 0))) { let c = Math.imul(n, 4);
let cx = $f($at(this.close, c) - x);
let cz = $f($at(this.close, (c + 2 | 0)) - z);
let reach = $f($at(this.close, (c + 3 | 0)) + r);
if ((($f($f(cx * cx) + $f(cz * cz)) > $f(reach * reach)) || ($f($at(this.close, (c + 1 | 0)) + $at(this.close, (c + 3 | 0))) <= best))) { continue;
}let f = Math.imul($at(this.near, n), 4);
let up = $at(this.flat, (f + 1 | 0));
if ((Math.abs(up) < 9.999999747378752E-05)) { continue;
}let t = Math.imul($at(this.near, n), 9);
let ax = $at(this.all, t);
let az = $at(this.all, (t + 2 | 0));
let ux = $f($at(this.all, (t + 3 | 0)) - ax);
let uz = $f($at(this.all, (t + 5 | 0)) - az);
let vx = $f($at(this.all, (t + 6 | 0)) - ax);
let vz = $f($at(this.all, (t + 8 | 0)) - az);
let area = $f($f(ux * vz) - $f(uz * vx));
{ let k = 0;
for (; (k < 5); (k = (k + 1 | 0))) { let px = $f(x + ((k === 1) ? r : ((k === 2) ? (-r) : 0)));
let pz = $f(z + ((k === 3) ? r : ((k === 4) ? (-r) : 0)));
let a = $f($f($f($f(px - ax) * vz) - $f($f(pz - az) * vx)) / area);
let b = $f($f($f($f(pz - az) * ux) - $f($f(px - ax) * uz)) / area);
if ((((a < (-9.999999747378752E-05)) || (b < (-9.999999747378752E-05))) || ($f(a + b) > 1.000100016593933))) { continue;
}let at = $f($f($f($at(this.flat, (f + 3 | 0)) - $f($at(this.flat, f) * px)) - $f($at(this.flat, (f + 2 | 0)) * pz)) / up);
if (((at > best) && (at <= y))) { (best = at);
}}
}
}
}
return ((best > least) ? best : (-Infinity));
}
}
  Free(from, way, far) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let dx = $f(way.x * far);
let dy = $f(way.y * far);
let dz = $f(way.z * far);
this.Gather(($1 = from.x, $2 = $f(from.x + dx), (($1 < $2) ? $1 : $2)), ($3 = from.y, $4 = $f(from.y + dy), (($3 < $4) ? $3 : $4)), ($5 = from.z, $6 = $f(from.z + dz), (($5 < $6) ? $5 : $6)), ($7 = from.x, $8 = $f(from.x + dx), (($7 > $8) ? $7 : $8)), ($9 = from.y, $10 = $f(from.y + dy), (($9 > $10) ? $9 : $10)), ($11 = from.z, $12 = $f(from.z + dz), (($11 > $12) ? $11 : $12)));
return $f(this.Meets(from.x, from.y, from.z, dx, dy, dz) * far);
}
}
  Gather(ax, ay, az, bx, by, bz) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { (this.near.length = 0);
(this.close.length = 0);
(this.now = (this.now + 1 | 0));
let i0 = ($1 = $i(Math.floor($f($f(ax - this.x0) / 0.6000000238418579))), ((0 > $1) ? 0 : $1));
let i1 = ($2 = (this.wide - 1 | 0), $3 = $i(Math.floor($f($f(bx - this.x0) / 0.6000000238418579))), (($2 < $3) ? $2 : $3));
let j0 = ($4 = $i(Math.floor($f($f(ay - this.y0) / 0.6000000238418579))), ((0 > $4) ? 0 : $4));
let j1 = ($5 = (this.high - 1 | 0), $6 = $i(Math.floor($f($f(by - this.y0) / 0.6000000238418579))), (($5 < $6) ? $5 : $6));
let k0 = ($7 = $i(Math.floor($f($f(az - this.z0) / 0.6000000238418579))), ((0 > $7) ? 0 : $7));
let k1 = ($8 = (this.deep - 1 | 0), $9 = $i(Math.floor($f($f(bz - this.z0) / 0.6000000238418579))), (($8 < $9) ? $8 : $9));
{ let i = i0;
for (; (i <= i1); (i = (i + 1 | 0))) { { let j = j0;
for (; (j <= j1); (j = (j + 1 | 0))) { { let k = k0;
for (; (k <= k1); (k = (k + 1 | 0))) { let c = (Math.imul((Math.imul(i, this.high) + j | 0), this.deep) + k | 0);
let to = $at(this.first, (c + 1 | 0));
{ let h = $at(this.first, c);
for (; (h < to); (h = (h + 1 | 0))) { let t = $at(this.held, h);
if (($at(this.stamp, t) === this.now)) { continue;
}$put(this.stamp, t, this.now);
let r = $at(this.round, (Math.imul(t, 4) + 3 | 0));
if ((((((($f($at(this.round, Math.imul(t, 4)) + r) < ax) || ($f($at(this.round, Math.imul(t, 4)) - r) > bx)) || ($f($at(this.round, (Math.imul(t, 4) + 2 | 0)) + r) < az)) || ($f($at(this.round, (Math.imul(t, 4) + 2 | 0)) - r) > bz)) || ($f($at(this.round, (Math.imul(t, 4) + 1 | 0)) + r) < ay)) || ($f($at(this.round, (Math.imul(t, 4) + 1 | 0)) - r) > by))) { continue;
}this.near.push(t);
this.close.push($at(this.round, Math.imul(t, 4)));
this.close.push($at(this.round, (Math.imul(t, 4) + 1 | 0)));
this.close.push($at(this.round, (Math.imul(t, 4) + 2 | 0)));
this.close.push(r);
}
}
}
}
}}
}}
return this.near.length;
}
}
  GatherRound(x, y, z, r) { { this.Gather($f(x - r), $f(y - r), $f(z - r), $f(x + r), $f(y + r), $f(z + r));
}
}
  get Gathered() { { return this.now;
}
}
  Inside(t, f, x, y, z) { { { let e = 0;
for (; (e < 3); (e = (e + 1 | 0))) { let a = (t + Math.imul(e, 3) | 0);
let b = (t + Math.imul(((e + 1 | 0) % 3 | 0), 3) | 0);
let ex = $f($at(this.all, b) - $at(this.all, a));
let ey = $f($at(this.all, (b + 1 | 0)) - $at(this.all, (a + 1 | 0)));
let ez = $f($at(this.all, (b + 2 | 0)) - $at(this.all, (a + 2 | 0)));
let px = $f(x - $at(this.all, a));
let py = $f(y - $at(this.all, (a + 1 | 0)));
let pz = $f(z - $at(this.all, (a + 2 | 0)));
if (($f($f($f($f($f(ey * pz) - $f(ez * py)) * $at(this.flat, f)) + $f($f($f(ez * px) - $f(ex * pz)) * $at(this.flat, (f + 1 | 0)))) + $f($f($f(ex * py) - $f(ey * px)) * $at(this.flat, (f + 2 | 0)))) < (-9.999999974752427E-07))) { return false;
}}
}
return true;
}
}
  Meets(ax, ay, az, dx, dy, dz) { { let best = 1;
{ let n = 0;
for (; (n < this.near.length); (n = (n + 1 | 0))) { let f = Math.imul($at(this.near, n), 4);
let a = $f($f($f($f($at(this.flat, f) * ax) + $f($at(this.flat, (f + 1 | 0)) * ay)) + $f($at(this.flat, (f + 2 | 0)) * az)) - $at(this.flat, (f + 3 | 0)));
let d = $f($f($f($at(this.flat, f) * dx) + $f($at(this.flat, (f + 1 | 0)) * dy)) + $f($at(this.flat, (f + 2 | 0)) * dz));
if (((((a > 0) && ($f(a + $f(d * best)) > 0)) || ((a < 0) && ($f(a + $f(d * best)) < 0))) || (Math.abs(d) < 9.999999717180685E-10))) { continue;
}let k = $f((-a) / d);
if (((k < 0) || (k >= best))) { continue;
}if (this.Inside(Math.imul($at(this.near, n), 9), f, $f(ax + $f(dx * k)), $f(ay + $f(dy * k)), $f(az + $f(dz * k)))) { (best = k);
}}
}
return best;
}
}
  Nearer(dx, dy, dz, r, f) { { let d = $f(Math.sqrt($f($f($f(dx * dx) + $f(dy * dy)) + $f(dz * dz))));
let into = $f(r - d);
if ((into <= this.most)) { return;
}(this.most = into);
(this.outX = ((d > 9.999999747378752E-06) ? $f(dx / d) : $at(this.flat, f)));
(this.outY = ((d > 9.999999747378752E-06) ? $f(dy / d) : $at(this.flat, (f + 1 | 0))));
(this.outZ = ((d > 9.999999747378752E-06) ? $f(dz / d) : $at(this.flat, (f + 2 | 0))));
}
}
  Nearest(t, px, py, pz) { { let ax = $at(this.all, t);
let ay = $at(this.all, (t + 1 | 0));
let az = $at(this.all, (t + 2 | 0));
let abx = $f($at(this.all, (t + 3 | 0)) - ax);
let aby = $f($at(this.all, (t + 4 | 0)) - ay);
let abz = $f($at(this.all, (t + 5 | 0)) - az);
let acx = $f($at(this.all, (t + 6 | 0)) - ax);
let acy = $f($at(this.all, (t + 7 | 0)) - ay);
let acz = $f($at(this.all, (t + 8 | 0)) - az);
let apx = $f(px - ax);
let apy = $f(py - ay);
let apz = $f(pz - az);
let d1 = $f($f($f(abx * apx) + $f(aby * apy)) + $f(abz * apz));
let d2 = $f($f($f(acx * apx) + $f(acy * apy)) + $f(acz * apz));
let u = 0;
let v = 0;
let bpx = $f(apx - abx);
let bpy = $f(apy - aby);
let bpz = $f(apz - abz);
let d3 = $f($f($f(abx * bpx) + $f(aby * bpy)) + $f(abz * bpz));
let d4 = $f($f($f(acx * bpx) + $f(acy * bpy)) + $f(acz * bpz));
let cpx = $f(apx - acx);
let cpy = $f(apy - acy);
let cpz = $f(apz - acz);
let d5 = $f($f($f(abx * cpx) + $f(aby * cpy)) + $f(abz * cpz));
let d6 = $f($f($f(acx * cpx) + $f(acy * cpy)) + $f(acz * cpz));
let va = $f($f(d3 * d6) - $f(d5 * d4));
let vb = $f($f(d5 * d2) - $f(d1 * d6));
let vc = $f($f(d1 * d4) - $f(d3 * d2));
if (((d1 <= 0) && (d2 <= 0))) { (u = (v = 0));
} else { if (((d3 >= 0) && (d4 <= d3))) { (u = 1);
(v = 0);
}
 else { if ((((vc <= 0) && (d1 >= 0)) && (d3 <= 0))) { (u = $f(d1 / $f(d1 - d3)));
(v = 0);
}
 else { if (((d6 >= 0) && (d5 <= d6))) { (u = 0);
(v = 1);
}
 else { if ((((vb <= 0) && (d2 >= 0)) && (d6 <= 0))) { (u = 0);
(v = $f(d2 / $f(d2 - d6)));
}
 else { if ((((va <= 0) && ($f(d4 - d3) >= 0)) && ($f(d5 - d6) >= 0))) { (v = $f($f(d4 - d3) / $f($f(d4 - d3) + $f(d5 - d6))));
(u = $f(1 - v));
}
 else { let s = $f(1 / $f($f(va + vb) + vc));
(u = $f(vb * s));
(v = $f(vc * s));
}
}}}}}(this.hitX = $f($f(ax + $f(abx * u)) + $f(acx * v)));
(this.hitY = $f($f(ay + $f(aby * u)) + $f(acy * v)));
(this.hitZ = $f($f(az + $f(abz * u)) + $f(acz * v)));
}
}
  Sees(a, b) { { let d = Vector3_op_Subtraction(b, a);
let far = $f(Math.sqrt($f($f($f(d.x * d.x) + $f(d.y * d.y)) + $f(d.z * d.z))));
return ((far < 9.999999747378752E-05) || (this.Free(a, Vector3_op_Division(d, far), far) > $f(far - 0.0010000000474974513)));
}
}
}
class CaveTorch {
  constructor() { this.at = new Vector3(); this.bright = 1; this.clock = 0; this.flutter = 0; this.lean = new Vector3(); this.left = 660; this.lit = true; this.reach = 5; this.seed = 0; }
  get Flame() { { return Vector3_op_Addition(Vector3_op_Addition(this.at, Vector3_op_Multiply_Vector3_Single(Vector3_get_up(), 0.09000000357627869)), Vector3_op_Multiply_Vector3_Single(this.lean, 0.10000000149011612));
}
}
  Flicker() { { let t = $f(this.clock + $f($f(this.seed) * 17.299999237060547));
return $f($f($f(0.5 + $f(0.2199999988079071 * $f(Math.sin($f(t * 9.100000381469727))))) + $f(0.1599999964237213 * $f(Math.sin($f($f(t * 14.699999809265137) + 1.2999999523162842))))) + $f(0.11999999731779099 * $f(Math.sin($f($f(t * 23.899999618530273) + 4.099999904632568)))));
}
}
  LitFrom(other) { let $1; { if ((((this.lit || !other.lit) || (this.left <= 0)) || (($1 = Vector3_op_Subtraction(other.Flame, this.Flame), $f(Math.sqrt($f($f($f($1.x * $1.x) + $f($1.y * $1.y)) + $f($1.z * $1.z))))) > 0.3499999940395355))) { return false;
}(this.lit = true);
return true;
}
}
  Step(dt, to, air, wet) { let $1, $2; { let moved = ((dt > 0) ? Vector3_op_Division(Vector3_op_Subtraction(to, this.at), dt) : Vector3_get_zero());
if (($f(Math.sqrt($f($f($f(moved.x * moved.x) + $f(moved.y * moved.y)) + $f(moved.z * moved.z)))) > 8)) { (moved = Vector3_get_zero());
}(this.at = to);
(this.clock = $f(this.clock + dt));
if (wet) { (this.lit = false);
}if (this.lit) { (this.left = ($1 = $f(this.left - dt), ((0 > $1) ? 0 : $1)));
}if ((this.left <= 0)) { (this.lit = false);
}let wind = Vector3_op_Subtraction(air, moved);
let blows = $f(Math.sqrt($f($f($f(wind.x * wind.x) + $f(wind.y * wind.y)) + $f(wind.z * wind.z))));
let want = ((blows > 9.999999747378752E-05) ? Vector3_op_Multiply_Vector3_Single(Vector3_op_Division(wind, blows), $f(0.8500000238418579 * $f(1 - $f(Math.exp($f((-blows) * 1.2999999523162842)))))) : Vector3_get_zero());
(this.lean = Vector3_op_Addition(this.lean, Vector3_op_Multiply_Vector3_Single(Vector3_op_Subtraction(want, this.lean), $f(1 - $f(Math.exp($f((-dt) * 7)))))));
(this.flutter = $f(this.flutter + $f($f(Mathf_Clamp01($f($f(Math.sqrt($f($f($f(air.x * air.x) + $f(air.y * air.y)) + $f(air.z * air.z)))) * 0.800000011920929)) - this.flutter) * $f(1 - $f(Math.exp($f((-dt) * 3)))))));
let dying = Mathf_Clamp01($f(this.left / 75));
let deep = $f($f(0.05000000074505806 + $f(0.1599999964237213 * this.flutter)) + $f(0.20000000298023224 * $f(1 - dying)));
(this.bright = (this.lit ? $f($f(0.25 + $f(0.75 * $f(Math.sqrt(dying)))) * $f(1 - $f(deep * ($2 = $f(this.clock + $f($f(this.seed) * 17.299999237060547)), $f($f($f(0.5 + $f(0.2199999988079071 * $f(Math.sin($f($2 * 9.100000381469727))))) + $f(0.1599999964237213 * $f(Math.sin($f($f($2 * 14.699999809265137) + 1.2999999523162842))))) + $f(0.11999999731779099 * $f(Math.sin($f($f($2 * 23.899999618530273) + 4.099999904632568))))))))) : 0));
(this.reach = (this.lit ? $f(3.200000047683716 + $f($f(5 - 3.200000047683716) * Mathf_Clamp01(this.bright))) : 0));
}
}
}
class Vector3 {
  constructor() { this.x = 0; this.y = 0; this.z = 0; }
  $copy() { const o = new Vector3(); o.x = this.x; o.y = this.y; o.z = this.z; return o; }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(x, y, z) { { (this.x = x);
(this.y = y);
(this.z = z);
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
  $new(x, y, z, w) { { (this.x = x);
(this.y = y);
(this.z = z);
(this.w = w);
}
return this; }
}
function CaveBody_Lift(tall) { let $1; { return ($1 = $f(tall - 0.25999999046325684), ((0.46000000834465027 < $1) ? 0.46000000834465027 : $1));
}
}
function CaveFelt_Ahead(b, look) { let $1, $2, $3, $4; { let flat = new Vector3().$new_Single_Single_Single(look.x, 0, look.z);
if (($f($f($f(flat.x * flat.x) + $f(flat.y * flat.y)) + $f(flat.z * flat.z)) < 9.999999747378752E-05)) { return 0;
}(flat = flat.normalized);
let side = new Vector3().$new_Single_Single_Single(flat.z, 0, (-flat.x));
let most = 0;
{ let i = 1;
for (; (i <= 2); (i = (i + 1 | 0))) { let from = b.Chest;
let open = b.skin.Free(from, flat, $f($f(i) * 0.800000011920929));
if (((open < $f($f($f(i) * 0.800000011920929) - 0.05000000074505806)) && (i > 1))) { break;
}let p = Vector3_op_Addition(from, Vector3_op_Multiply_Vector3_Single(flat, ($1 = $f(open - 0.05000000074505806), ((0 > $1) ? 0 : $1))));
let wide = $f(b.skin.Free(p, side, 0.800000011920929) + b.skin.Free(p, new Vector3().$new_Single_Single_Single((-side.x), 0, (-side.z)), 0.800000011920929));
let high = $f(b.skin.Free(p, Vector3_get_up(), 1.2000000476837158) + b.skin.Free(p, Vector3_get_down(), 1.399999976158142));
(most = ($4 = ($2 = Mathf_Clamp01($f($f(1.100000023841858 - wide) / 0.75)), $3 = Mathf_Clamp01($f($f(1.7000000476837158 - high) / 1.2999999523162842)), (($2 > $3) ? $2 : $3)), ((most > $4) ? most : $4)));
}
}
return most;
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
}
}
function Mathf_CeilToInt(f) { { return $i(Math.ceil(f));
}
}
function Mathf_Clamp_Single_Single_Single(value, min, max) { { if ((value < min)) { (value = min);
} else { if ((value > max)) { (value = max);
}}return value;
}
}
function Mathf_Clamp_Int32_Int32_Int32(value, min, max) { { if ((value < min)) { (value = min);
} else { if ((value > max)) { (value = max);
}}return value;
}
}
function Mathf_Clamp01(value) { { if ((value < 0)) { return 0;
}if ((value > 1)) { return 1;
}return value;
}
}
function Mathf_Cos(f) { { return $f(Math.cos(f));
}
}
function Mathf_Exp(power) { { return $f(Math.exp(power));
}
}
function Mathf_Floor(f) { { return $f(Math.floor(f));
}
}
function Mathf_FloorToInt(f) { { return $i(Math.floor(f));
}
}
function Mathf_Lerp(a, b, t) { { return $f(a + $f($f(b - a) * Mathf_Clamp01(t)));
}
}
function Mathf_Max_Single_Single(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Max_Int32_Int32(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Min_Single_Single(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_Min_Int32_Int32(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_MoveTowards(current, target, maxDelta) { { return ((Math.abs($f(target - current)) <= maxDelta) ? target : $f(current + $f((($f(target - current) >= 0) ? 1 : (-1)) * maxDelta)));
}
}
function Mathf_Repeat(t, length) { { return Mathf_Clamp_Single_Single_Single($f(t - $f($f(Math.floor($f(t / length))) * length)), 0, length);
}
}
function Mathf_Round(f) { { return $f($round(f));
}
}
function Mathf_Sign(f) { { return ((f >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(f) { { return $f(Math.sin(f));
}
}
function Mathf_SmoothStep(from, to, t) { { (t = Mathf_Clamp01(t));
(t = $f($f($f($f((-2) * t) * t) * t) + $f($f(3 * t) * t)));
return $f($f(to * t) + $f(from * $f(1 - t)));
}
}
function Mathf_Sqrt(f) { { return $f(Math.sqrt(f));
}
}
function Vector3_Cross(lhs, rhs) { { return new Vector3().$new_Single_Single_Single($f($f(lhs.y * rhs.z) - $f(lhs.z * rhs.y)), $f($f(lhs.z * rhs.x) - $f(lhs.x * rhs.z)), $f($f(lhs.x * rhs.y) - $f(lhs.y * rhs.x)));
}
}
function Vector3_Dot(lhs, rhs) { { return $f($f($f(lhs.x * rhs.x) + $f(lhs.y * rhs.y)) + $f(lhs.z * rhs.z));
}
}
function Vector3_Magnitude(vector) { { return $f(Math.sqrt($f($f($f(vector.x * vector.x) + $f(vector.y * vector.y)) + $f(vector.z * vector.z))));
}
}
function Vector3_Normalize_Vector3(value) { { let mag = Vector3_Magnitude(value);
return ((mag > 9.999999747378752E-06) ? Vector3_op_Division(value, mag) : Vector3_get_zero());
}
}
function Vector3_get_down() { { return new Vector3().$new_Single_Single_Single(0, (-1), 0);
}
}
function Vector3_op_Multiply_Vector3_Single(a, d) { { return new Vector3().$new_Single_Single_Single($f(a.x * d), $f(a.y * d), $f(a.z * d));
}
}
function Vector3_op_Addition(a, b) { { return new Vector3().$new_Single_Single_Single($f(a.x + b.x), $f(a.y + b.y), $f(a.z + b.z));
}
}
function Vector3_op_Subtraction(a, b) { { return new Vector3().$new_Single_Single_Single($f(a.x - b.x), $f(a.y - b.y), $f(a.z - b.z));
}
}
function Vector3_op_Division(a, d) { { return new Vector3().$new_Single_Single_Single($f(a.x / d), $f(a.y / d), $f(a.z / d));
}
}
function Vector3_get_up() { { return new Vector3().$new_Single_Single_Single(0, 1, 0);
}
}
function Vector3_get_zero() { { return new Vector3().$new_Single_Single_Single(0, 0, 0);
}
}
export const Vector3$ = { make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), fresh: () => new Vector3() };
export const CaveSkin$ = { make: (...a) => new CaveSkin().$new(...a), fresh: () => new CaveSkin() };
export const CaveBodyNumbers$ = { fresh: () => new CaveBodyNumbers() };
export const CaveBody$ = { Upright: 1.7000000476837158, Bent: 1.149999976158142, Knees: 0.6200000047683716, Least: 0.3400000035762787, make: (...a) => new CaveBody().$new(...a), fresh: () => new CaveBody() };
export const CaveGrip$ = { make: (...a) => new CaveGrip().$new(...a), fresh: () => new CaveGrip() };
export const CaveRope$ = { make: (...a) => new CaveRope().$new(...a), fresh: () => new CaveRope() };
export const CaveRope_Load$ = { fresh: () => new CaveRope_Load() };
export const CaveHands$ = { make: (...a) => new CaveHands().$new(...a), fresh: () => new CaveHands() };
export const CaveHands_Hand$ = { fresh: () => new CaveHands_Hand() };
export const CaveTorch$ = { Burns: 660, fresh: () => new CaveTorch() };
export const CaveFelt$ = { fresh: () => new CaveFelt() };
export const Vector4$ = { make: (...a) => new Vector4().$new(...a), fresh: () => new Vector4() };
export const $classes = { CaveBody, CaveBodyNumbers, CaveFelt, CaveGrip, CaveHands, CaveHands_Hand, CaveRope, CaveRope_Load, CaveSkin, CaveTorch, Vector3, Vector4 };
