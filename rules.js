const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o === null ? null : o.$copy());
const $r = new Float64Array(4);
class BodyAsks {
  constructor() { this.ahead = 0; this.jump = false; this.left = false; this.pitch = 0; this.right = false; this.side = 0; this.yaw = 0; }
  $copy() { const o = new BodyAsks(); o.ahead = this.ahead; o.jump = this.jump; o.left = this.left; o.pitch = this.pitch; o.right = this.right; o.side = this.side; o.yaw = this.yaw; return o; }
  $set(o) { this.ahead = o.ahead; this.jump = o.jump; this.left = o.left; this.pitch = o.pitch; this.right = o.right; this.side = o.side; this.yaw = o.yaw; }
}
class CaveHall {
  constructor() { this.acrossX = 0; this.acrossZ = 0; this.at = new Vector3(); this.fallX = 0; this.fallZ = 0; this.high = 0; this.name = null; this.rough = 0; this.skyFrom = 0; }
  Floor(x, z) { { return $f($f(this.at.y + $f($f(x - this.at.x) * this.fallX)) + $f($f(z - this.at.z) * this.fallZ));
}
}
}
class CaveHold {
  constructor() { this.from = new Vector3(); this.fromAbove = false; this.name = null; this.outward = new Vector3(); this.over = new Vector3(); this.rope = false; this.to = new Vector3(); this.under = new Vector3(); }
  get Length() { let $1, $2, $3, $4, $5; { return ($1 = this.from, $2 = this.to, $3 = $f($1.x - $2.x), $4 = $f($1.y - $2.y), $5 = $f($1.z - $2.z), $f(Math.sqrt($f($f($f($3 * $3) + $f($4 * $4)) + $f($5 * $5)))));
}
}
}
class CaveMarked {
  constructor() { this.at = new Vector3(); this.mark = 0; this.size = 0; }
  $copy() { const o = new CaveMarked(); o.at = $copy(this.at); o.mark = this.mark; o.size = this.size; return o; }
  $set(o) { this.at = $copy(o.at); this.mark = o.mark; this.size = o.size; }
}
class CavePool {
  constructor() { this.deepest = 0; this.east = 0; this.level = 0; this.name = null; this.north = 0; this.south = 0; this.west = 0; }
  Over(x, y, z) { { return ((((((x >= this.west) && (x <= this.east)) && (z >= this.south)) && (z <= this.north)) && (y >= this.deepest)) && (y <= $f(this.level + 0.4000000059604645)));
}
}
}
class CaveStone {
  constructor() { this.at = new Vector3(); this.half = new Vector3(); this.kind = 0; this.tilt = 0; this.turn = 0; }
}
class PassageBody {
  constructor() { this.along = 0; this.at = new Vector3(); this.breath = 32; this.climbed = 0; this.fell = 0; this.gone = 0; this.grounded = false; this.high = 1.7200000286102295; this.holds = null; this.hurt = 0; this.lastAir = new Vector3(); this.lastStood = new Vector3(); this.over = 0; this.pitch = 0; this.rock = null; this.spent = false; this.swims = false; this.torch = false; this.turned = 0; this.under = false; this.upward = false; this.vel = new Vector3(); this.washed = 0; this.yaw = 0; }
  Breathes(dt) { let $1, $2, $3, $4; { let water = this.rock.WaterAt(this.at.x, $f($f($f(this.at.y + this.high) - 0.11999999731779099) - 0.20000000298023224), this.at.z);
(this.under = ((water > (-999)) && ($f($f(this.at.y + this.high) - 0.11999999731779099) < water)));
if (!this.under) { (this.breath = ($1 = $f(this.breath + $f(dt * 7)), ((32 < $1) ? 32 : $1)));
$2 = this.at, $3 = this.lastAir, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z;
return;
}
(this.breath = $f(this.breath - dt));
if ((this.breath > 0)) { return;
}($4 = this.lastAir, this.Lost$($4.x, $4.y, $4.z));
}
}
  Climbs(dt, asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49; { let h = this.holds;
if ((this.over > 0)) { (this.over = $f(this.over - $f(dt / 0.8999999761581421)));
$1 = (this.upward ? h.over.$copy() : h.under.$copy());
let to$x = $1.x, to$y = $1.y, to$z = $1.z;
$2 = this.at, $3 = $2.x, $4 = $2.y, $5 = $2.z, $6 = ((this.at.y < to$y) ? to$y : this.at.y), $7 = $f(1.899999976158142 * dt), $8 = $f(to$x - $3), $9 = $f($6 - $4), $10 = $f(to$z - $5), $11 = $f(Math.sqrt($f($f($f($8 * $8) + $f($9 * $9)) + $f($10 * $10)))), ((($11 <= $7) || ($11 < 9.999999974752427E-07)) ? ($12 = to$x, $13 = $6, $14 = to$z) : ($15 = $f($7 / $11), $12 = $f($3 + $f($8 * $15)), $13 = $f($4 + $f($9 * $15)), $14 = $f($5 + $f($10 * $15)))), $16 = this.at, $16.x = $12, $16.y = $13, $16.z = $14;
if ((this.at.y < to$y)) { (this.at.y = ($17 = $f(this.at.y + $f(1.7999999523162842 * dt)), ((to$y < $17) ? to$y : $17)));
}(this.high = ($18 = this.high, $19 = $f(dt * 2), ((Math.abs($f(1.2000000476837158 - $18)) <= $19) ? 1.2000000476837158 : $f($18 + $f((($f(1.2000000476837158 - $18) >= 0) ? 1 : (-1)) * $19)))));
if ((this.over > 0)) { return;
}(this.holds = null);
(this.spent = true);
(this.fell = this.at.y);
return;
}
if ((!asks.left && !(asks.right && !this.torch))) { (this.holds = null);
(this.fell = this.at.y);
return;
}
let both = ((asks.left && asks.right) && !this.torch);
let pull = $f(0.44999998807907104 + $f(1.100000023841858 * Math.abs($f(($20 = $f(this.climbed / 0.44999998807907104), Mathf_Clamp_Single_Single_Single($f($20 - $f($f(Math.floor($f($20 / 2))) * 2)), 0, 2)) - 1))));
let rate = $f((both ? 0.699999988079071 : 0.47999998927116394) * pull);
let way = ((this.pitch < (-0.44999998807907104)) ? (-1) : 1);
let by = $f($f($f(asks.ahead * way) * rate) * dt);
(this.climbed = $f(this.climbed + Math.abs(by)));
(this.along = $f(this.along + $f(by / ($21 = h.from, $22 = h.to, $23 = $f($21.x - $22.x), $24 = $f($21.y - $22.y), $25 = $f($21.z - $22.z), $f(Math.sqrt($f($f($f($23 * $23) + $f($24 * $24)) + $f($25 * $25))))))));
if (((this.along >= 1) && (by > 0))) { (this.upward = true);
(this.over = 1);
}
 else { if (((this.along <= 0) && (by < 0))) { (this.upward = false);
(this.over = 1);
}
}(this.along = Mathf_Clamp01(this.along));
$26 = h.from, $27 = $26.x, $28 = $26.y, $29 = $26.z, $30 = h.to, $31 = this.along, $32 = Mathf_Clamp01($31), $33 = h.outward;
let on$x = $f($f($27 + $f($f($30.x - $27) * $32)) + $f($33.x * 0.41999998688697815)), on$y = $f($f($28 + $f($f($30.y - $28) * $32)) + $f($33.y * 0.41999998688697815)), on$z = $f($f($29 + $f($f($30.z - $29) * $32)) + $f($33.z * 0.41999998688697815));
let want$x = on$x, want$y = $f(on$y - 0.949999988079071), want$z = on$z;
$34 = this.at, $35 = $34.x, $36 = $34.y, $37 = $34.z, $38 = $f(2.4000000953674316 * dt), $39 = $f(want$x - $35), $40 = $f(want$y - $36), $41 = $f(want$z - $37), $42 = $f(Math.sqrt($f($f($f($39 * $39) + $f($40 * $40)) + $f($41 * $41)))), ((($42 <= $38) || ($42 < 9.999999974752427E-07)) ? ($43 = want$x, $44 = want$y, $45 = want$z) : ($46 = $f($38 / $42), $43 = $f($35 + $f($39 * $46)), $44 = $f($36 + $f($40 * $46)), $45 = $f($37 + $f($41 * $46)))), $47 = this.at, $47.x = $43, $47.y = $44, $47.z = $45;
(this.high = ($48 = this.high, $49 = $f(dt * 1.5), ((Math.abs($f(1.5499999523162842 - $48)) <= $49) ? 1.5499999523162842 : $f($48 + $f((($f(1.5499999523162842 - $48) >= 0) ? 1 : (-1)) * $49)))));
}
}
  get Eye() { { return $f($f(this.at.y + this.high) - 0.11999999731779099);
}
}
  Floor(x, y, z, down, floor) { let $1; { let from = y;
let least = $f(y - down);
{ while (((y > least))) { let air = this.rock.Air(x, y, z);
if ((air < 0.012000000104308128)) { (floor.v = y);
return (y < from);
}
(y = $f(y - ($1 = $f(air * 0.699999988079071), (($1 > 0.00800000037997961) ? $1 : 0.00800000037997961))));
}
}
(floor.v = least);
return false;
}
}
  Goes(to, dt) { return this.Goes$(to.x, to.y, to.z, dt); }
  Goes$(to$x, to$y, to$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36; { let floor; let up = ($1 = $f(this.high * 0.5), ((0.44999998807907104 < $1) ? 0.44999998807907104 : $1));
let tight = 0.23999999463558197;
let mid = ($2 = $f(this.high * 0.550000011920929), (($2 > 0.23999999463558197) ? $2 : 0.23999999463558197));
let stoops = false;
{ let turn = 0;
for (; (turn < 8); (turn = (turn + 1 | 0))) { let worst = 0.23999999463558197;
let push$x = 0, push$y = 0, push$z = 0;
{ let part = 0;
for (; (part < 3); (part = (part + 1 | 0))) { let h = ((part === 0) ? ($3 = $f(up + 0.2199999988079071), (($3 < mid) ? $3 : mid)) : ((part === 1) ? mid : $f(this.high - 0.20000000298023224)));
let asked = ($4 = ((turn < 2) ? 0.23999999463558197 : ((turn < 5) ? 0.18000000715255737 : 0.14499999582767487)), $5 = $f(this.high * 0.3400000035762787), (($4 < $5) ? $4 : $5));
let c = this.rock.Air(to$x, $f(to$y + h), to$z);
if ((c >= asked)) { continue;
}$6 = this.rock, $7 = $f(to$y + h), $8 = $f($6.Air($f(to$x + 0.03999999910593033), $7, to$z) - $6.Air($f(to$x - 0.03999999910593033), $7, to$z)), $9 = $f($6.Air(to$x, $f($7 + 0.03999999910593033), to$z) - $6.Air(to$x, $f($7 - 0.03999999910593033), to$z)), $10 = $f($6.Air(to$x, $7, $f(to$z + 0.03999999910593033)) - $6.Air(to$x, $7, $f(to$z - 0.03999999910593033))), $11 = $f(Math.sqrt($f($f($f($8 * $8) + $f($9 * $9)) + $f($10 * $10)))), (($11 > 9.999999974752427E-07) ? ($12 = $f($8 / $11), $13 = $f($9 / $11), $14 = $f($10 / $11)) : ($12 = 0, $13 = 1, $14 = 0));
let way$x = $12, way$y = $13, way$z = $14;
let flat = $f(Math.sqrt($f($f(way$x * way$x) + $f(way$z * way$z))));
if ((flat < 0.75)) { (stoops = !!(stoops | ((part === 2) && (way$y < 0))));
continue;
}
let by = $f(asked - c);
if ((c < worst)) { (worst = c);
push$x = $f($f(way$x / flat) * by), push$y = $f(0 * by), push$z = $f($f(way$z / flat) * by);
}
}
}
(tight = worst);
if (($15 = $f(push$x - 0), $16 = $f(push$y - 0), $17 = $f(push$z - 0), ($f($f($f($15 * $15) + $f($16 * $16)) + $f($17 * $17)) < 9.999999439624929E-11))) { break;
}to$x = $f(to$x + $f(push$x * 0.6000000238418579)), to$y = $f(to$y + $f(push$y * 0.6000000238418579)), to$z = $f(to$z + $f(push$z * 0.6000000238418579));
}
}
if ((tight < 0.12999999523162842)) { return false;
}let room = $f(this.high * 0.5);
let start = $f(to$y + (this.grounded ? ((0.44999998807907104 < room) ? 0.44999998807907104 : room) : 0.11999999731779099));
if ((this.rock.Air(to$x, start, to$z) < 0.019999999552965164)) { return false;
}let found = ($20 = this.Floor(to$x, start, to$z, (this.grounded ? $f(((0.44999998807907104 < room) ? 0.44999998807907104 : room) + 0.3499999940395355) : $f(0.20000000298023224 + ($18 = $f((-this.vel.y) * dt), ((0 > $18) ? 0 : $18)))), ($19 = { v: null })), (floor = $19.v), $20);
if ((found && (this.vel.y <= 0))) { if ((!this.grounded && ($f(this.fell - floor) > 3.200000047683716))) { (this.hurt = ($21 = $f($f(this.fell - floor) / 3.200000047683716), ((2 < $21) ? 2 : $21)));
}(to$y = floor);
}
let head = $f(this.Head(to$x, $f(to$y + 0.1599999964237213), to$z) + 0.1599999964237213);
let fx = this.vel.x;
let fz = this.vel.z;
let fast = $f(Math.sqrt($f($f(fx * fx) + $f(fz * fz))));
if (((fast > 0.05000000074505806) && found)) { let ahead = $f(this.Head($f(to$x + $f($f(fx / fast) * 0.3499999940395355)), $f(to$y + 0.30000001192092896), $f(to$z + $f($f(fz / fast) * 0.3499999940395355))) + 0.30000001192092896);
if ((ahead > 0.4699999988079071)) { (head = ((head < ahead) ? head : ahead));
}}
if ((head < 0.4399999976158142)) { return false;
}$22 = this.at, $22.x = to$x, $22.y = to$y, $22.z = to$z;
let asks = Mathf_Clamp_Single_Single_Single((stoops ? ($23 = $f(head - 0.07000000029802322), $24 = $f(this.high - 0.10000000149011612), (($23 < $24) ? $23 : $24)) : $f(head - 0.07000000029802322)), 0.41999998688697815, 1.7200000286102295);
(this.high = ((asks < this.high) ? ($25 = this.high, $26 = $f(2.5999999046325684 * dt), ((Math.abs($f(asks - $25)) <= $26) ? asks : $f($25 + $f((($f(asks - $25) >= 0) ? 1 : (-1)) * $26)))) : ($27 = this.high, $28 = $f(1.100000023841858 * dt), ((Math.abs($f(asks - $27)) <= $28) ? asks : $f($27 + $f((($f(asks - $27) >= 0) ? 1 : (-1)) * $28))))));
if (($f(this.at.y + this.high) > $f(this.at.y + head))) { (this.high = ($29 = $f(head - 0.019999999552965164), ((0.41999998688697815 > $29) ? 0.41999998688697815 : $29)));
}(this.turned = ($30 = this.turned, $31 = Mathf_Clamp01($f($f(0.23999999463558197 - tight) / 0.05999999865889549)), $32 = $f(3 * dt), ((Math.abs($f($31 - $30)) <= $32) ? $31 : $f($30 + $f((($f($31 - $30) >= 0) ? 1 : (-1)) * $32)))));
if ((found && (this.vel.y <= 0))) { (this.grounded = true);
(this.fell = this.at.y);
if ((tight > 0.2199999988079071)) { $33 = this.at, $34 = this.lastStood, $34.x = $33.x, $34.y = $33.y, $34.z = $33.z;
}}
 else { (this.grounded = false);
(this.fell = ($35 = this.fell, $36 = this.at.y, (($35 > $36) ? $35 : $36)));
}
return true;
}
}
  Head(x, y, z) { let $1; { let up = 0;
{ while (((up < 1.9200000762939453))) { let air = this.rock.Air(x, $f(y + up), z);
if ((air < 0.012000000104308128)) { return up;
}(up = $f(up + ($1 = $f(air * 0.699999988079071), (($1 > 0.009999999776482582) ? $1 : 0.009999999776482582))));
}
}
return up;
}
}
  Lost(to) { return this.Lost$(to.x, to.y, to.z); }
  Lost$(to$x, to$y, to$z) { let $1, $2; { $1 = this.at, $1.x = to$x, $1.y = to$y, $1.z = to$z;
(this.fell = to$y);
$2 = this.vel, $2.x = 0, $2.y = 0, $2.z = 0;
(this.breath = 32);
(this.swims = false);
(this.washed = (this.washed + 1 | 0));
}
}
  Part(dt, asks) { let $1, $2; { (this.yaw = asks.yaw);
(this.pitch = asks.pitch);
(this.hurt = ($1 = $f(this.hurt - $f(dt / 14)), ((0 > $1) ? 0 : $1)));
if ((this.holds != null)) { this.Climbs(dt, asks);
} else { if (!this.Takes(asks)) { let water = this.rock.WaterAt(this.at.x, $f(this.at.y + 0.10000000149011612), this.at.z);
if (((water > (-999)) && (this.swims ? ($f(water - this.at.y) > 0.3499999940395355) : ($f(water - this.at.y) > 1.2000000476837158)))) { this.Swims(dt, asks, water);
} else { this.Walks(dt, asks, water);
}}
}if ((($f(this.fell - this.at.y) > 9) && (this.holds == null))) { ($2 = this.lastStood, this.Lost$($2.x, $2.y, $2.z));
}this.Breathes(dt);
}
}
  $new(rock, at) { let $1, $2, $3, $4, $5; { (this.rock = rock);
$4 = ($2 = ($1 = this.lastStood, $1.x = at.x, $1.y = at.y, $1.z = at.z, $1), $3 = this.lastAir, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z, $3), $5 = this.at, $5.x = $4.x, $5.y = $4.y, $5.z = $4.z;
(this.fell = at.y);
}
return this; }
  Step(dt, asks) { { { while (((dt > 0))) { let part = ((dt < 0.01666666753590107) ? dt : 0.01666666753590107);
this.Part(part, asks);
(dt = $f(dt - part));
}
}
}
}
  Swims(dt, asks, water) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36; { let floor; if (!this.swims) { let eye = $f($f(this.at.y + this.high) - 0.11999999731779099);
(this.high = 0.6000000238418579);
(this.at.y = $f($f(eye - this.high) + 0.11999999731779099));
(this.swims = true);
(this.vel.y = $f(this.vel.y * 0.30000001192092896));
}
(this.grounded = false);
let cp = $f(Math.cos(this.pitch));
let sp = $f(Math.sin(this.pitch));
let sy = $f(Math.sin(this.yaw));
let cy = $f(Math.cos(this.yaw));
let dives = (($f($f(this.at.y + this.high) - 0.11999999731779099) < $f(water - 0.15000000596046448)) || ((asks.ahead > 0) && (this.pitch < (-0.3499999940395355))));
let want$x = $f($f($f($f(sy * (dives ? cp : 1)) * asks.ahead) + $f(cy * asks.side)) * 1), want$y = $f((dives ? $f(sp * asks.ahead) : 0) * 1), want$z = $f($f($f($f(cy * (dives ? cp : 1)) * asks.ahead) - $f(sy * asks.side)) * 1);
if (asks.jump) { (want$y = $f(want$y + 0.800000011920929));
}let lift = (dives ? 0.11999999731779099 : Mathf_Clamp_Single_Single_Single($f($f($f(water + 0.10000000149011612) - $f($f(this.at.y + this.high) - 0.11999999731779099)) * 3), (-1), 1));
(want$y = $f(want$y + lift));
$1 = this.vel, $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = $f(2.5999999046325684 * dt), $6 = $f(want$x - $2), $7 = $f(want$y - $3), $8 = $f(want$z - $4), $9 = $f(Math.sqrt($f($f($f($6 * $6) + $f($7 * $7)) + $f($8 * $8)))), ((($9 <= $5) || ($9 < 9.999999974752427E-07)) ? ($10 = want$x, $11 = want$y, $12 = want$z) : ($13 = $f($5 / $9), $10 = $f($2 + $f($6 * $13)), $11 = $f($3 + $f($7 * $13)), $12 = $f($4 + $f($8 * $13)))), $14 = this.vel, $14.x = $10, $14.y = $11, $14.z = $12;
$15 = this.at, $16 = this.vel;
let next$x = $f($15.x + $f($16.x * dt)), next$y = $f($15.y + $f($16.y * dt)), next$z = $f($15.z + $f($16.z * dt));
if (($f($f($f(this.at.y + this.high) - 0.11999999731779099) + $f(this.vel.y * dt)) > $f(water + 0.11999999731779099))) { (next$y = ($19 = ($17 = this.at.y, $18 = $f($f($f(water + 0.11999999731779099) - this.high) + 0.11999999731779099), (($17 > $18) ? $17 : $18)), ((next$y < $19) ? next$y : $19)));
}let mid = $f(this.high * 0.5);
{ let turn = 0;
for (; (turn < 3); (turn = (turn + 1 | 0))) { let c = this.rock.Air(next$x, $f(next$y + mid), next$z);
if ((c >= 0.27000001072883606)) { break;
}$20 = this.rock, $21 = $f(next$y + mid), $22 = $f($20.Air($f(next$x + 0.05000000074505806), $21, next$z) - $20.Air($f(next$x - 0.05000000074505806), $21, next$z)), $23 = $f($20.Air(next$x, $f($21 + 0.05000000074505806), next$z) - $20.Air(next$x, $f($21 - 0.05000000074505806), next$z)), $24 = $f($20.Air(next$x, $21, $f(next$z + 0.05000000074505806)) - $20.Air(next$x, $21, $f(next$z - 0.05000000074505806))), $25 = $f(Math.sqrt($f($f($f($22 * $22) + $f($23 * $23)) + $f($24 * $24)))), (($25 > 9.999999974752427E-07) ? ($26 = $f($22 / $25), $27 = $f($23 / $25), $28 = $f($24 / $25)) : ($26 = 0, $27 = 1, $28 = 0)), $29 = $f(0.27000001072883606 - c), next$x = $f(next$x + $f($26 * $29)), next$y = $f(next$y + $f($27 * $29)), next$z = $f(next$z + $f($28 * $29));
}
}
(this.gone = $f(this.gone + ($30 = this.at, $31 = $f($30.x - next$x), $32 = $f($30.y - next$y), $33 = $f($30.z - next$z), $f(Math.sqrt($f($f($f($31 * $31) + $f($32 * $32)) + $f($33 * $33)))))));
$34 = this.at, $34.x = next$x, $34.y = next$y, $34.z = next$z;
(this.fell = this.at.y);
if (((($36 = this.Floor(this.at.x, $f(this.at.y + 0.30000001192092896), this.at.z, 1.399999976158142, ($35 = { v: null })), (floor = $35.v), $36) && ($f(water - floor) < 1.0800000429153442)) && (this.rock.Air(this.at.x, $f(floor + 1), this.at.z) > 0.10000000149011612))) { let eye = $f($f(this.at.y + this.high) - 0.11999999731779099);
(this.at.y = floor);
(this.high = Mathf_Clamp_Single_Single_Single($f($f(eye - floor) + 0.11999999731779099), 0.41999998688697815, 1.7200000286102295));
(this.swims = false);
(this.grounded = true);
}
}
}
  Takes(asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { (this.spent = !!(this.spent & (asks.left || (asks.right && !this.torch))));
if ((this.spent || (!asks.left && !(asks.right && !this.torch)))) { return false;
}let least = 3.4028234663852886E+38;
let best = null;
let shoulder$x = this.at.x, shoulder$y = $f(this.at.y + $f(this.high * 0.800000011920929)), shoulder$z = this.at.z;
for (let h of this.rock.net.holds) { { let t = PassageBody_Nearest$(h, shoulder$x, shoulder$y, shoulder$z);
let d = ($1 = h.from, $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = h.to, $6 = Mathf_Clamp01(t), $7 = $f(shoulder$x - $f($2 + $f($f($5.x - $2) * $6))), $8 = $f(shoulder$y - $f($3 + $f($f($5.y - $3) * $6))), $9 = $f(shoulder$z - $f($4 + $f($f($5.z - $4) * $6))), $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9)))));
let above = ((this.at.y > $f(h.over.y - 0.6000000238418579)) && (($10 = this.at, $11 = h.over, $12 = $f($10.x - $11.x), $13 = $f($10.y - $11.y), $14 = $f($10.z - $11.z), $f(Math.sqrt($f($f($f($12 * $12) + $f($13 * $13)) + $f($14 * $14))))) < 1.399999976158142));
if (above) { (d = ((d < 0.5) ? d : 0.5));
}if ((d >= 0.949999988079071)) { continue;
}(d = $f(d + $f(0.4000000059604645 * $f($f(1 + $f(h.outward.x * $f(Math.sin(this.yaw)))) + $f(h.outward.z * $f(Math.cos(this.yaw)))))));
if ((d >= least)) { continue;
}(least = d);
(best = h);
(this.along = (above ? 1 : t));
}
}
if ((best == null)) { return false;
}(this.holds = best);
$15 = this.vel, $15.x = 0, $15.y = 0, $15.z = 0;
(this.over = 0);
(this.upward = false);
(this.swims = false);
return true;
}
}
  Walks(dt, asks, water) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16; { (this.swims = false);
let sy = $f(Math.sin(this.yaw));
let cy = $f(Math.cos(this.yaw));
let m = $f(Math.sqrt($f($f(asks.ahead * asks.ahead) + $f(asks.side * asks.side))));
let low = Mathf_Clamp01($f($f(this.high - 0.41999998688697815) / 1.3000000715255737));
let speed = $f($f($f(1.5499999523162842 * $f(0.27000001072883606 + $f($f(0.7300000190734863 * low) * low))) * $f(1 + $f($f(0.3199999928474426 - 1) * Mathf_Clamp01(this.turned)))) * $f(1 - $f(0.5 * Mathf_Clamp01(this.hurt))));
if ((water > (-999))) { (speed = $f(speed * $f(1 - $f(0.44999998807907104 * Mathf_Clamp01($f($f(water - this.at.y) / 0.8999999761581421))))));
}if ((m > 1)) { (speed = $f(speed / m));
}let want$x = $f($f($f(sy * asks.ahead) + $f(cy * asks.side)) * speed), want$y = this.vel.y, want$z = $f($f($f(cy * asks.ahead) - $f(sy * asks.side)) * speed);
$1 = this.vel, $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = $f((this.grounded ? 9 : 2.5) * dt), $6 = $f(want$x - $2), $7 = $f(want$y - $3), $8 = $f(want$z - $4), $9 = $f(Math.sqrt($f($f($f($6 * $6) + $f($7 * $7)) + $f($8 * $8)))), ((($9 <= $5) || ($9 < 9.999999974752427E-07)) ? ($10 = want$x, $11 = want$y, $12 = want$z) : ($13 = $f($5 / $9), $10 = $f($2 + $f($6 * $13)), $11 = $f($3 + $f($7 * $13)), $12 = $f($4 + $f($8 * $13)))), $14 = this.vel, $14.x = $10, $14.y = $11, $14.z = $12;
(this.vel.y = (this.grounded ? 0 : $f(this.vel.y - $f(9.800000190734863 * dt))));
if (((asks.jump && this.grounded) && (this.high > 1.2999999523162842))) { (this.vel.y = 3.4000000953674316);
(this.grounded = false);
}
$15 = this.at;
let from$x = $15.x, from$y = $15.y, from$z = $15.z;
if ((((!this.Goes$($f(this.at.x + $f(this.vel.x * dt)), $f(this.at.y + $f(this.vel.y * dt)), $f(this.at.z + $f(this.vel.z * dt)), dt) && !this.Goes$($f(this.at.x + $f(this.vel.x * dt)), $f(this.at.y + $f(this.vel.y * dt)), this.at.z, dt)) && !this.Goes$(this.at.x, $f(this.at.y + $f(this.vel.y * dt)), $f(this.at.z + $f(this.vel.z * dt)), dt)) && !this.Goes$(this.at.x, $f(this.at.y + $f(this.vel.y * dt)), this.at.z, dt))) { $16 = this.vel, $16.x = 0, $16.y = 0, $16.z = 0;
}(this.gone = $f(this.gone + $f(Math.sqrt($f($f($f(this.at.x - from$x) * $f(this.at.x - from$x)) + $f($f(this.at.z - from$z) * $f(this.at.z - from$z)))))));
}
}
}
class PassageNet {
  constructor() { this.halls = []; this.holds = []; this.marks = []; this.passages = []; this.pools = []; this.seed = 0; this.stones = []; }
  Add(name, kind, right, draught, rill, points) { let $1; { let passage = ($1 = new WornPassage(), ($1.name = name), ($1.kind = kind), ($1.right = right), ($1.draught = draught), ($1.rill = rill), ($1.points = ((kind === 6) ? points : PassageNet_Smoothed(points))), $1);
this.passages.push(passage);
return passage;
}
}
  Hall(name, x, y, z, acrossX, acrossZ, high, rough) { let $1, $2; { let hall = ($1 = new CaveHall(), ($1.name = name), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($1.acrossX = acrossX), ($1.acrossZ = acrossZ), ($1.high = high), ($1.rough = rough), $1);
this.halls.push(hall);
return hall;
}
}
  HoldNamed(name) { { for (let h of this.holds) { { if ((h.name === name)) { return h;
}}}
return null;
}
}
  Named(name) { { for (let p of this.passages) { { if ((p.name === name)) { return p;
}}}
return null;
}
}
  $new(seed) { { (this.seed = seed);
}
return this; }
}
class PassagePoint {
  constructor() { this.at = new Vector3(); this.deep = 0; this.high = 0; this.wide = 0; }
  $copy() { const o = new PassagePoint(); o.at = $copy(this.at); o.deep = this.deep; o.high = this.high; o.wide = this.wide; return o; }
  $set(o) { this.at = $copy(o.at); this.deep = o.deep; this.high = o.high; this.wide = o.wide; }
  $new(x, y, z, wide, high) { let $1; { (this.deep = 0);
$1 = this.at, $1.x = x, $1.y = y, $1.z = z;
(this.wide = wide);
(this.high = high);
}
return this; }
}
class PassageRock {
  constructor() { this.deep = 0; this.halls = null; this.net = null; this.ofPassage = null; this.ofStep = null; this.south = 0; this.steps = null; this.stones = null; this.west = 0; this.wide = 0; }
  Air(x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let cell = ($1 = $i(Math.floor($f($f(x - this.west) / 4))), $2 = $i(Math.floor($f($f(z - this.south) / 4))), ((((($1 < 0) || ($2 < 0)) || ($1 >= this.wide)) || ($2 >= this.deep)) ? (-1) : (Math.imul($2, this.wide) + $1 | 0)));
if ((cell < 0)) { return (-2.200000047683716);
}let air = (-2.200000047683716);
let passage = (-1);
let mine = (-2.200000047683716);
for (let n of $at(this.steps, cell)) { { if (($at(this.ofPassage, n) !== passage)) { if ((mine > (-2.200000047683716))) { (air = ($4 = $f(($3 = $f(0.30000001192092896 - Math.abs($f(air - mine))), (($3 > 0) ? $3 : 0)) / 0.30000001192092896), $f(((air > mine) ? air : mine) + $f($f($f($4 * $4) * 0.30000001192092896) * 0.25))));
}(mine = (-2.200000047683716));
(passage = $at(this.ofPassage, n));
}
(mine = ($5 = this.InStep(n, x, y, z), ((mine > $5) ? mine : $5)));
}
}
if ((mine > (-2.200000047683716))) { (air = ($7 = $f(($6 = $f(0.30000001192092896 - Math.abs($f(air - mine))), (($6 > 0) ? $6 : 0)) / 0.30000001192092896), $f(((air > mine) ? air : mine) + $f($f($f($7 * $7) * 0.30000001192092896) * 0.25))));
}for (let h of $at(this.halls, cell)) { { (air = ($8 = this.InHall($at(this.net.halls, h), x, y, z), $10 = $f(($9 = $f(0.6000000238418579 - Math.abs($f(air - $8))), (($9 > 0) ? $9 : 0)) / 0.6000000238418579), $f(((air > $8) ? air : $8) + $f($f($f($10 * $10) * 0.6000000238418579) * 0.25))));
}}
if ((air < (-0.6000000238418579))) { return air;
}for (let s of $at(this.stones, cell)) { { (air = ($11 = this.OffStone($at(this.net.stones, s), x, y, z), $13 = $f(($12 = $f(0.11999999731779099 - Math.abs($f(air - $11))), (($12 > 0) ? $12 : 0)) / 0.11999999731779099), $f(((air < $11) ? air : $11) - $f($f($f($13 * $13) * 0.11999999731779099) * 0.25))));
}}
return air;
}
}
  Along(n, x, z, on, way) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { let points = $at(this.net.passages, $at(this.ofPassage, n)).points;
$1 = $at(points, $at(this.ofStep, n)).at;
let a$x = $1.x, a$y = $1.y, a$z = $1.z;
(way.v = ($2 = $at(points, ($at(this.ofStep, n) + 1 | 0)).at, new Vector3($f($2.x - a$x), $f($2.y - a$y), $f($2.z - a$z))));
let t = Mathf_Clamp01($f($f($f($f(x - a$x) * way.v.x) + $f($f(z - a$z) * way.v.z)) / ($3 = $f($f(way.v.x * way.v.x) + $f(way.v.z * way.v.z)), (($3 > 9.999999747378752E-06) ? $3 : 9.999999747378752E-06))));
(on.v = ($4 = way.v, new Vector3($f(a$x + $f($4.x * t)), $f(a$y + $f($4.y * t)), $f(a$z + $f($4.z * t)))));
(way.v = ($5 = way.v, $11 = ($10 = ($6 = way.v, $7 = $6.x, $8 = $6.y, $9 = $6.z, $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9))))), (($10 > 9.999999747378752E-06) ? $10 : 9.999999747378752E-06)), new Vector3($f($5.x / $11), $f($5.y / $11), $f($5.z / $11))));
}
}
  Bed(y) { { let row = $f(y / 0.5799999833106995);
let id = $i(Math.floor(row));
let f = $f(row - $f(id));
let own = $f($f(GorgeNoise_Hash(id, 5, 9, (this.net.seed + 30 | 0)) * 2) - 1);
let next = $f($f(GorgeNoise_Hash((id + 1 | 0), 5, 9, (this.net.seed + 30 | 0)) * 2) - 1);
return ((f < 0.7799999713897705) ? own : $f(own + $f($f(next - own) * Mathf_Clamp01($f($f(f - 0.7799999713897705) / 0.2199999988079071)))));
}
}
  CellOf(x, z) { { let i = $i(Math.floor($f($f(x - this.west) / 4)));
let j = $i(Math.floor($f($f(z - this.south) / 4)));
return (((((i < 0) || (j < 0)) || (i >= this.wide)) || (j >= this.deep)) ? (-1) : (Math.imul(j, this.wide) + i | 0));
}
}
  InHall(hall, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130, $131, $132, $133, $134, $135, $136, $137, $138, $139, $140, $141, $142, $143, $144, $145, $146, $147, $148, $149, $150, $151, $152, $153, $154, $155, $156, $157, $158, $159, $160, $161, $162, $163, $164, $165, $166, $167, $168, $169, $170, $171, $172, $173, $174, $175, $176, $177, $178, $179, $180, $181, $182, $183, $184, $185, $186, $187, $188, $189, $190, $191, $192, $193, $194, $195, $196, $197, $198, $199, $200, $201, $202, $203, $204, $205, $206, $207, $208, $209, $210, $211, $212, $213, $214, $215, $216, $217, $218, $219, $220, $221, $222, $223, $224, $225, $226, $227, $228, $229, $230, $231, $232, $233, $234, $235, $236, $237, $238, $239, $240, $241, $242, $243, $244, $245, $246, $247, $248, $249, $250; { let dx = ((hall.skyFrom > 0) ? ($1 = $f(x - hall.at.x), ((0 > $1) ? 0 : $1)) : $f(x - hall.at.x));
let dz = $f(z - hall.at.z);
let floorAt = $f($f(hall.at.y + $f($f(x - hall.at.x) * hall.fallX)) + $f($f(z - hall.at.z) * hall.fallZ));
let dy = $f($f(y - floorAt) - $f(hall.high * 0.20000000298023224));
let up = $f(hall.high * 0.800000011920929);
let ax = $f(dx / hall.acrossX);
let ay = $f(dy / up);
let az = $f(dz / hall.acrossZ);
let k0 = $f(Math.sqrt($f($f($f(ax * ax) + $f(ay * ay)) + $f(az * az))));
if (((k0 > 1.600000023841858) && ($f(Math.abs(dx) + Math.abs(dz)) > 8))) { return (-2.200000047683716);
}let gx = $f(ax / hall.acrossX);
let gy = $f(ay / up);
let gz = $f(az / hall.acrossZ);
let k1 = $f(Math.sqrt($f($f($f(gx * gx) + $f(gy * gy)) + $f(gz * gz))));
let air = ((k1 < 9.999999747378752E-05) ? ($4 = ($2 = hall.acrossX, $3 = hall.acrossZ, (($2 < $3) ? $2 : $3)), ((up < $4) ? up : $4)) : $f($f(k0 * $f(1 - k0)) / k1));
if ((k0 < 0.4000000059604645)) { (air = ($8 = $f(($7 = ($5 = hall.acrossX, $6 = hall.acrossZ, (($5 < $6) ? $5 : $6)), ((up < $7) ? up : $7)) * 0.6000000238418579), ((air > $8) ? air : $8)));
}let big = ($9 = $f(hall.high * 0.09000000357627869), (($9 < 1.7000000476837158) ? $9 : 1.7000000476837158));
let floor = $f(y - floorAt);
if ((air < $f(big * 2.5))) { (air = $f(air + $f($f($f(big * ($10 = $f(x / 5.5), $11 = $f(y / 4), $12 = $f(z / 5.5), $13 = (this.net.seed + 12 | 0), $14 = $i(Math.floor($10)), $15 = $i(Math.floor($11)), $16 = $i(Math.floor($12)), $18 = ($17 = $f($10 - $f($14)), $f($f($17 * $17) * $f(3 - $f(2 * $17)))), $20 = ($19 = $f($11 - $f($15)), $f($f($19 * $19) * $f(3 - $f(2 * $19)))), $22 = ($21 = $f($12 - $f($16)), $f($f($21 * $21) * $f(3 - $f(2 * $21)))), $29 = ($25 = ($23 = GorgeNoise_Hash($14, $15, $16, $13), $24 = GorgeNoise_Hash(($14 + 1 | 0), $15, $16, $13), $f($23 + $f($f($24 - $23) * Mathf_Clamp01($18)))), $28 = ($26 = GorgeNoise_Hash($14, ($15 + 1 | 0), $16, $13), $27 = GorgeNoise_Hash(($14 + 1 | 0), ($15 + 1 | 0), $16, $13), $f($26 + $f($f($27 - $26) * Mathf_Clamp01($18)))), $f($25 + $f($f($28 - $25) * Mathf_Clamp01($20)))), $36 = ($32 = ($30 = GorgeNoise_Hash($14, $15, ($16 + 1 | 0), $13), $31 = GorgeNoise_Hash(($14 + 1 | 0), $15, ($16 + 1 | 0), $13), $f($30 + $f($f($31 - $30) * Mathf_Clamp01($18)))), $35 = ($33 = GorgeNoise_Hash($14, ($15 + 1 | 0), ($16 + 1 | 0), $13), $34 = GorgeNoise_Hash(($14 + 1 | 0), ($15 + 1 | 0), ($16 + 1 | 0), $13), $f($33 + $f($f($34 - $33) * Mathf_Clamp01($18)))), $f($32 + $f($f($35 - $32) * Mathf_Clamp01($20)))), $f($f($f($29 + $f($f($36 - $29) * Mathf_Clamp01($22))) * 2) - 1))) + $f($f(big * 0.5) * ($37 = $f(x / 2.0999999046325684), $38 = $f(y / 1.2999999523162842), $39 = $f(z / 2.0999999046325684), $40 = (this.net.seed + 13 | 0), $41 = $i(Math.floor($37)), $42 = $i(Math.floor($38)), $43 = $i(Math.floor($39)), $45 = ($44 = $f($37 - $f($41)), $f($f($44 * $44) * $f(3 - $f(2 * $44)))), $47 = ($46 = $f($38 - $f($42)), $f($f($46 * $46) * $f(3 - $f(2 * $46)))), $49 = ($48 = $f($39 - $f($43)), $f($f($48 * $48) * $f(3 - $f(2 * $48)))), $56 = ($52 = ($50 = GorgeNoise_Hash($41, $42, $43, $40), $51 = GorgeNoise_Hash(($41 + 1 | 0), $42, $43, $40), $f($50 + $f($f($51 - $50) * Mathf_Clamp01($45)))), $55 = ($53 = GorgeNoise_Hash($41, ($42 + 1 | 0), $43, $40), $54 = GorgeNoise_Hash(($41 + 1 | 0), ($42 + 1 | 0), $43, $40), $f($53 + $f($f($54 - $53) * Mathf_Clamp01($45)))), $f($52 + $f($f($55 - $52) * Mathf_Clamp01($47)))), $63 = ($59 = ($57 = GorgeNoise_Hash($41, $42, ($43 + 1 | 0), $40), $58 = GorgeNoise_Hash(($41 + 1 | 0), $42, ($43 + 1 | 0), $40), $f($57 + $f($f($58 - $57) * Mathf_Clamp01($45)))), $62 = ($60 = GorgeNoise_Hash($41, ($42 + 1 | 0), ($43 + 1 | 0), $40), $61 = GorgeNoise_Hash(($41 + 1 | 0), ($42 + 1 | 0), ($43 + 1 | 0), $40), $f($60 + $f($f($61 - $60) * Mathf_Clamp01($45)))), $f($59 + $f($f($62 - $59) * Mathf_Clamp01($47)))), $f($f($f($56 + $f($f($63 - $56) * Mathf_Clamp01($49))) * 2) - 1)))) + $f(0.05000000074505806 * ($64 = $f(x / 0.5), $65 = $f(y / 0.4000000059604645), $66 = $f(z / 0.5), $67 = (this.net.seed + 14 | 0), $68 = $i(Math.floor($64)), $69 = $i(Math.floor($65)), $70 = $i(Math.floor($66)), $72 = ($71 = $f($64 - $f($68)), $f($f($71 * $71) * $f(3 - $f(2 * $71)))), $74 = ($73 = $f($65 - $f($69)), $f($f($73 * $73) * $f(3 - $f(2 * $73)))), $76 = ($75 = $f($66 - $f($70)), $f($f($75 * $75) * $f(3 - $f(2 * $75)))), $83 = ($79 = ($77 = GorgeNoise_Hash($68, $69, $70, $67), $78 = GorgeNoise_Hash(($68 + 1 | 0), $69, $70, $67), $f($77 + $f($f($78 - $77) * Mathf_Clamp01($72)))), $82 = ($80 = GorgeNoise_Hash($68, ($69 + 1 | 0), $70, $67), $81 = GorgeNoise_Hash(($68 + 1 | 0), ($69 + 1 | 0), $70, $67), $f($80 + $f($f($81 - $80) * Mathf_Clamp01($72)))), $f($79 + $f($f($82 - $79) * Mathf_Clamp01($74)))), $90 = ($86 = ($84 = GorgeNoise_Hash($68, $69, ($70 + 1 | 0), $67), $85 = GorgeNoise_Hash(($68 + 1 | 0), $69, ($70 + 1 | 0), $67), $f($84 + $f($f($85 - $84) * Mathf_Clamp01($72)))), $89 = ($87 = GorgeNoise_Hash($68, ($69 + 1 | 0), ($70 + 1 | 0), $67), $88 = GorgeNoise_Hash(($68 + 1 | 0), ($69 + 1 | 0), ($70 + 1 | 0), $67), $f($87 + $f($f($88 - $87) * Mathf_Clamp01($72)))), $f($86 + $f($f($89 - $86) * Mathf_Clamp01($74)))), $f($f($f($83 + $f($f($90 - $83) * Mathf_Clamp01($76))) * 2) - 1))))));
(air = $f(air + $f($f(big * 0.3499999940395355) * ($91 = (this.net.seed + 15 | 0), $92 = $i(Math.floor($f(y / 1.2000000476837158))), $93 = $f($f($f($f(x + $f(z * 0.699999988079071)) / 3.4000000953674316) + $f(0.5 * $f(($92 & 1)))) + $f(0.3499999940395355 * GorgeNoise_Hash($92, 1, 5, $91))), $94 = $f($f(y / 1.2000000476837158) - $f($92)), $95 = $i(Math.floor($93)), $96 = $f($93 - $f($95)), $98 = ($97 = GorgeNoise_Hash($92, $95, 11, $91), (($97 < 0.1599999964237213) ? 1 : (($97 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($97 - 0.47999998927116394) * 1.2999999523162842)))), $99 = $f(0.25 / 3.4000000953674316), $100 = $f(0.25 / 1.2000000476837158), $107 = (($96 < $99) ? ($102 = $f($f($98 + ($101 = GorgeNoise_Hash($92, ($95 - 1 | 0), 11, $91), (($101 < 0.1599999964237213) ? 1 : (($101 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($101 - 0.47999998927116394) * 1.2999999523162842))))) * 0.5), $f($102 + $f($f($98 - $102) * Mathf_Clamp01(($103 = $f($96 / $99), $f($f($103 * $103) * $f(3 - $f(2 * $103)))))))) : (($96 > $f(1 - $99)) ? ($105 = $f($f($98 + ($104 = GorgeNoise_Hash($92, ($95 + 1 | 0), 11, $91), (($104 < 0.1599999964237213) ? 1 : (($104 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($104 - 0.47999998927116394) * 1.2999999523162842))))) * 0.5), $f($105 + $f($f($98 - $105) * Mathf_Clamp01(($106 = $f($f(1 - $96) / $99), $f($f($106 * $106) * $f(3 - $f(2 * $106)))))))) : $98)), $112 = ($109 = $f(($108 = $f(1 - $96), (($96 < $108) ? $96 : $108)) * 3.4000000953674316), $111 = $f(($110 = $f(1 - $94), (($94 < $110) ? $94 : $110)) * 1.2000000476837158), (($109 < $111) ? $109 : $111)), $113 = Mathf_Clamp01($f(1 - $f($112 / $f(0.25 * 0.800000011920929)))), $116 = (($94 < $100) ? ($114 = $f($94 / $100), $f($f($114 * $114) * $f(3 - $f(2 * $114)))) : (($94 > $f(1 - $100)) ? ($115 = $f($f(1 - $94) / $100), $f($f($115 * $115) * $f(3 - $f(2 * $115)))) : 1)), $f($f($107 * $f(0.550000011920929 + $f(0.44999998807907104 * $116))) + $f($f(0.2800000011920929 * $113) * $113))))));
}
if ((floor < 1.600000023841858)) { (floor = $f(floor - $f($f(hall.rough * $f($f(0.6000000238418579 * ($117 = $f(x / 3.700000047683716), $118 = $f(z / 3.700000047683716), $119 = (this.net.seed + 16 | 0), $120 = $i(Math.floor($117)), $121 = $i(Math.floor(1)), $122 = $i(Math.floor($118)), $124 = ($123 = $f($117 - $f($120)), $f($f($123 * $123) * $f(3 - $f(2 * $123)))), $126 = ($125 = $f(1 - $f($121)), $f($f($125 * $125) * $f(3 - $f(2 * $125)))), $128 = ($127 = $f($118 - $f($122)), $f($f($127 * $127) * $f(3 - $f(2 * $127)))), $135 = ($131 = ($129 = GorgeNoise_Hash($120, $121, $122, $119), $130 = GorgeNoise_Hash(($120 + 1 | 0), $121, $122, $119), $f($129 + $f($f($130 - $129) * Mathf_Clamp01($124)))), $134 = ($132 = GorgeNoise_Hash($120, ($121 + 1 | 0), $122, $119), $133 = GorgeNoise_Hash(($120 + 1 | 0), ($121 + 1 | 0), $122, $119), $f($132 + $f($f($133 - $132) * Mathf_Clamp01($124)))), $f($131 + $f($f($134 - $131) * Mathf_Clamp01($126)))), $142 = ($138 = ($136 = GorgeNoise_Hash($120, $121, ($122 + 1 | 0), $119), $137 = GorgeNoise_Hash(($120 + 1 | 0), $121, ($122 + 1 | 0), $119), $f($136 + $f($f($137 - $136) * Mathf_Clamp01($124)))), $141 = ($139 = GorgeNoise_Hash($120, ($121 + 1 | 0), ($122 + 1 | 0), $119), $140 = GorgeNoise_Hash(($120 + 1 | 0), ($121 + 1 | 0), ($122 + 1 | 0), $119), $f($139 + $f($f($140 - $139) * Mathf_Clamp01($124)))), $f($138 + $f($f($141 - $138) * Mathf_Clamp01($126)))), $f($f($f($135 + $f($f($142 - $135) * Mathf_Clamp01($128))) * 2) - 1))) + $f(0.18000000715255737 * ($143 = $f(x / 1.100000023841858), $144 = $f(z / 1.100000023841858), $145 = (this.net.seed + 17 | 0), $146 = $i(Math.floor($143)), $147 = $i(Math.floor(1)), $148 = $i(Math.floor($144)), $150 = ($149 = $f($143 - $f($146)), $f($f($149 * $149) * $f(3 - $f(2 * $149)))), $152 = ($151 = $f(1 - $f($147)), $f($f($151 * $151) * $f(3 - $f(2 * $151)))), $154 = ($153 = $f($144 - $f($148)), $f($f($153 * $153) * $f(3 - $f(2 * $153)))), $161 = ($157 = ($155 = GorgeNoise_Hash($146, $147, $148, $145), $156 = GorgeNoise_Hash(($146 + 1 | 0), $147, $148, $145), $f($155 + $f($f($156 - $155) * Mathf_Clamp01($150)))), $160 = ($158 = GorgeNoise_Hash($146, ($147 + 1 | 0), $148, $145), $159 = GorgeNoise_Hash(($146 + 1 | 0), ($147 + 1 | 0), $148, $145), $f($158 + $f($f($159 - $158) * Mathf_Clamp01($150)))), $f($157 + $f($f($160 - $157) * Mathf_Clamp01($152)))), $168 = ($164 = ($162 = GorgeNoise_Hash($146, $147, ($148 + 1 | 0), $145), $163 = GorgeNoise_Hash(($146 + 1 | 0), $147, ($148 + 1 | 0), $145), $f($162 + $f($f($163 - $162) * Mathf_Clamp01($150)))), $167 = ($165 = GorgeNoise_Hash($146, ($147 + 1 | 0), ($148 + 1 | 0), $145), $166 = GorgeNoise_Hash(($146 + 1 | 0), ($147 + 1 | 0), ($148 + 1 | 0), $145), $f($165 + $f($f($166 - $165) * Mathf_Clamp01($150)))), $f($164 + $f($f($167 - $164) * Mathf_Clamp01($152)))), $f($f($f($161 + $f($f($168 - $161) * Mathf_Clamp01($154))) * 2) - 1))))) + $f(0.019999999552965164 * ($169 = $f(x / 0.30000001192092896), $170 = $f(z / 0.30000001192092896), $171 = (this.net.seed + 18 | 0), $172 = $i(Math.floor($169)), $173 = $i(Math.floor(1)), $174 = $i(Math.floor($170)), $176 = ($175 = $f($169 - $f($172)), $f($f($175 * $175) * $f(3 - $f(2 * $175)))), $178 = ($177 = $f(1 - $f($173)), $f($f($177 * $177) * $f(3 - $f(2 * $177)))), $180 = ($179 = $f($170 - $f($174)), $f($f($179 * $179) * $f(3 - $f(2 * $179)))), $187 = ($183 = ($181 = GorgeNoise_Hash($172, $173, $174, $171), $182 = GorgeNoise_Hash(($172 + 1 | 0), $173, $174, $171), $f($181 + $f($f($182 - $181) * Mathf_Clamp01($176)))), $186 = ($184 = GorgeNoise_Hash($172, ($173 + 1 | 0), $174, $171), $185 = GorgeNoise_Hash(($172 + 1 | 0), ($173 + 1 | 0), $174, $171), $f($184 + $f($f($185 - $184) * Mathf_Clamp01($176)))), $f($183 + $f($f($186 - $183) * Mathf_Clamp01($178)))), $194 = ($190 = ($188 = GorgeNoise_Hash($172, $173, ($174 + 1 | 0), $171), $189 = GorgeNoise_Hash(($172 + 1 | 0), $173, ($174 + 1 | 0), $171), $f($188 + $f($f($189 - $188) * Mathf_Clamp01($176)))), $193 = ($191 = GorgeNoise_Hash($172, ($173 + 1 | 0), ($174 + 1 | 0), $171), $192 = GorgeNoise_Hash(($172 + 1 | 0), ($173 + 1 | 0), ($174 + 1 | 0), $171), $f($191 + $f($f($192 - $191) * Mathf_Clamp01($176)))), $f($190 + $f($f($193 - $190) * Mathf_Clamp01($178)))), $f($f($f($187 + $f($f($194 - $187) * Mathf_Clamp01($180))) * 2) - 1))))));
}if ((hall.skyFrom > 0)) { let top = $f($f($f(hall.skyFrom + $f(0.30000001192092896 * dx)) + $f(3.200000047683716 * ($195 = $f(x / 11), $196 = $f(z / 11), $197 = (this.net.seed + 21 | 0), $198 = $i(Math.floor($195)), $199 = $i(Math.floor(3)), $200 = $i(Math.floor($196)), $202 = ($201 = $f($195 - $f($198)), $f($f($201 * $201) * $f(3 - $f(2 * $201)))), $204 = ($203 = $f(3 - $f($199)), $f($f($203 * $203) * $f(3 - $f(2 * $203)))), $206 = ($205 = $f($196 - $f($200)), $f($f($205 * $205) * $f(3 - $f(2 * $205)))), $213 = ($209 = ($207 = GorgeNoise_Hash($198, $199, $200, $197), $208 = GorgeNoise_Hash(($198 + 1 | 0), $199, $200, $197), $f($207 + $f($f($208 - $207) * Mathf_Clamp01($202)))), $212 = ($210 = GorgeNoise_Hash($198, ($199 + 1 | 0), $200, $197), $211 = GorgeNoise_Hash(($198 + 1 | 0), ($199 + 1 | 0), $200, $197), $f($210 + $f($f($211 - $210) * Mathf_Clamp01($202)))), $f($209 + $f($f($212 - $209) * Mathf_Clamp01($204)))), $220 = ($216 = ($214 = GorgeNoise_Hash($198, $199, ($200 + 1 | 0), $197), $215 = GorgeNoise_Hash(($198 + 1 | 0), $199, ($200 + 1 | 0), $197), $f($214 + $f($f($215 - $214) * Mathf_Clamp01($202)))), $219 = ($217 = GorgeNoise_Hash($198, ($199 + 1 | 0), ($200 + 1 | 0), $197), $218 = GorgeNoise_Hash(($198 + 1 | 0), ($199 + 1 | 0), ($200 + 1 | 0), $197), $f($217 + $f($f($218 - $217) * Mathf_Clamp01($202)))), $f($216 + $f($f($219 - $216) * Mathf_Clamp01($204)))), $f($f($f($213 + $f($f($220 - $213) * Mathf_Clamp01($206))) * 2) - 1)))) + $f(0.8999999761581421 * ($221 = $f(x / 2.700000047683716), $222 = $f(z / 2.700000047683716), $223 = (this.net.seed + 22 | 0), $224 = $i(Math.floor($221)), $225 = $i(Math.floor(3)), $226 = $i(Math.floor($222)), $228 = ($227 = $f($221 - $f($224)), $f($f($227 * $227) * $f(3 - $f(2 * $227)))), $230 = ($229 = $f(3 - $f($225)), $f($f($229 * $229) * $f(3 - $f(2 * $229)))), $232 = ($231 = $f($222 - $f($226)), $f($f($231 * $231) * $f(3 - $f(2 * $231)))), $239 = ($235 = ($233 = GorgeNoise_Hash($224, $225, $226, $223), $234 = GorgeNoise_Hash(($224 + 1 | 0), $225, $226, $223), $f($233 + $f($f($234 - $233) * Mathf_Clamp01($228)))), $238 = ($236 = GorgeNoise_Hash($224, ($225 + 1 | 0), $226, $223), $237 = GorgeNoise_Hash(($224 + 1 | 0), ($225 + 1 | 0), $226, $223), $f($236 + $f($f($237 - $236) * Mathf_Clamp01($228)))), $f($235 + $f($f($238 - $235) * Mathf_Clamp01($230)))), $246 = ($242 = ($240 = GorgeNoise_Hash($224, $225, ($226 + 1 | 0), $223), $241 = GorgeNoise_Hash(($224 + 1 | 0), $225, ($226 + 1 | 0), $223), $f($240 + $f($f($241 - $240) * Mathf_Clamp01($228)))), $245 = ($243 = GorgeNoise_Hash($224, ($225 + 1 | 0), ($226 + 1 | 0), $223), $244 = GorgeNoise_Hash(($224 + 1 | 0), ($225 + 1 | 0), ($226 + 1 | 0), $223), $f($243 + $f($f($244 - $243) * Mathf_Clamp01($228)))), $f($242 + $f($f($245 - $242) * Mathf_Clamp01($230)))), $f($f($f($239 + $f($f($246 - $239) * Mathf_Clamp01($232))) * 2) - 1))));
(air = ($247 = $f($f(y - top) * 0.699999988079071), ((air > $247) ? air : $247)));
}
return ($250 = ($249 = $f(($248 = $f(0.800000011920929 - Math.abs($f(air - floor))), (($248 > 0) ? $248 : 0)) / 0.800000011920929), $f(((air < floor) ? air : floor) - $f($f($f($249 * $249) * 0.800000011920929) * 0.25))), (((-2.200000047683716) > $250) ? (-2.200000047683716) : $250));
}
}
  InShaft(a, b, first, last, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66; { let t = Mathf_Clamp01($f($f(y - a.at.y) / $f(b.at.y - a.at.y)));
let dx = $f(x - ($1 = a.at.x, $f($1 + $f($f(b.at.x - $1) * Mathf_Clamp01(t)))));
let dz = $f(z - ($2 = a.at.z, $f($2 + $f($f(b.at.z - $2) * Mathf_Clamp01(t)))));
let half = $f(($3 = a.wide, $f($3 + $f($f(b.wide - $3) * Mathf_Clamp01(t)))) * 0.5);
let off = $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))));
let down = (a.at.y > b.at.y);
let low = $f(($4 = a.at.y, $5 = b.at.y, (($4 < $5) ? $4 : $5)) - y);
let tall = $f(y - ($6 = a.at.y, $7 = b.at.y, (($6 > $7) ? $6 : $7)));
if (!(down ? last : first)) { (low = $f(low - 1));
}if (!(down ? first : last)) { (tall = $f(tall - 1));
}let past = ((low > tall) ? low : tall);
if (((off > $f(half + 2.200000047683716)) || (past > 2.200000047683716))) { return (-2.200000047683716);
}let flutes = $f($f($f(half * 0.11999999731779099) * ($8 = $f(x / 0.699999988079071), $9 = $f(y / 4), $10 = $f(z / 0.699999988079071), $11 = (this.net.seed + 10 | 0), $12 = $i(Math.floor($8)), $13 = $i(Math.floor($9)), $14 = $i(Math.floor($10)), $16 = ($15 = $f($8 - $f($12)), $f($f($15 * $15) * $f(3 - $f(2 * $15)))), $18 = ($17 = $f($9 - $f($13)), $f($f($17 * $17) * $f(3 - $f(2 * $17)))), $20 = ($19 = $f($10 - $f($14)), $f($f($19 * $19) * $f(3 - $f(2 * $19)))), $27 = ($23 = ($21 = GorgeNoise_Hash($12, $13, $14, $11), $22 = GorgeNoise_Hash(($12 + 1 | 0), $13, $14, $11), $f($21 + $f($f($22 - $21) * Mathf_Clamp01($16)))), $26 = ($24 = GorgeNoise_Hash($12, ($13 + 1 | 0), $14, $11), $25 = GorgeNoise_Hash(($12 + 1 | 0), ($13 + 1 | 0), $14, $11), $f($24 + $f($f($25 - $24) * Mathf_Clamp01($16)))), $f($23 + $f($f($26 - $23) * Mathf_Clamp01($18)))), $34 = ($30 = ($28 = GorgeNoise_Hash($12, $13, ($14 + 1 | 0), $11), $29 = GorgeNoise_Hash(($12 + 1 | 0), $13, ($14 + 1 | 0), $11), $f($28 + $f($f($29 - $28) * Mathf_Clamp01($16)))), $33 = ($31 = GorgeNoise_Hash($12, ($13 + 1 | 0), ($14 + 1 | 0), $11), $32 = GorgeNoise_Hash(($12 + 1 | 0), ($13 + 1 | 0), ($14 + 1 | 0), $11), $f($31 + $f($f($32 - $31) * Mathf_Clamp01($16)))), $f($30 + $f($f($33 - $30) * Mathf_Clamp01($18)))), $f($f($f($27 + $f($f($34 - $27) * Mathf_Clamp01($20))) * 2) - 1))) + $f($f(half * 0.10000000149011612) * ($35 = $f(x / 1.600000023841858), $36 = $f(y / 1.100000023841858), $37 = $f(z / 1.600000023841858), $38 = (this.net.seed + 11 | 0), $39 = $i(Math.floor($35)), $40 = $i(Math.floor($36)), $41 = $i(Math.floor($37)), $43 = ($42 = $f($35 - $f($39)), $f($f($42 * $42) * $f(3 - $f(2 * $42)))), $45 = ($44 = $f($36 - $f($40)), $f($f($44 * $44) * $f(3 - $f(2 * $44)))), $47 = ($46 = $f($37 - $f($41)), $f($f($46 * $46) * $f(3 - $f(2 * $46)))), $54 = ($50 = ($48 = GorgeNoise_Hash($39, $40, $41, $38), $49 = GorgeNoise_Hash(($39 + 1 | 0), $40, $41, $38), $f($48 + $f($f($49 - $48) * Mathf_Clamp01($43)))), $53 = ($51 = GorgeNoise_Hash($39, ($40 + 1 | 0), $41, $38), $52 = GorgeNoise_Hash(($39 + 1 | 0), ($40 + 1 | 0), $41, $38), $f($51 + $f($f($52 - $51) * Mathf_Clamp01($43)))), $f($50 + $f($f($53 - $50) * Mathf_Clamp01($45)))), $61 = ($57 = ($55 = GorgeNoise_Hash($39, $40, ($41 + 1 | 0), $38), $56 = GorgeNoise_Hash(($39 + 1 | 0), $40, ($41 + 1 | 0), $38), $f($55 + $f($f($56 - $55) * Mathf_Clamp01($43)))), $60 = ($58 = GorgeNoise_Hash($39, ($40 + 1 | 0), ($41 + 1 | 0), $38), $59 = GorgeNoise_Hash(($39 + 1 | 0), ($40 + 1 | 0), ($41 + 1 | 0), $38), $f($58 + $f($f($59 - $58) * Mathf_Clamp01($43)))), $f($57 + $f($f($60 - $57) * Mathf_Clamp01($45)))), $f($f($f($54 + $f($f($61 - $54) * Mathf_Clamp01($47))) * 2) - 1))));
return ($66 = ($62 = $f($f(half - off) + flutes), $63 = (-past), $65 = $f(($64 = $f(0.30000001192092896 - Math.abs($f($62 - $63))), (($64 > 0) ? $64 : 0)) / 0.30000001192092896), $f((($62 < $63) ? $62 : $63) - $f($f($f($65 * $65) * 0.30000001192092896) * 0.25))), (((-2.200000047683716) > $66) ? (-2.200000047683716) : $66));
}
}
  InStep(n, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118; { let passage = $at(this.net.passages, $at(this.ofPassage, n));
let s = $at(this.ofStep, n);
let a = $at(passage.points, s);
let b = $at(passage.points, (s + 1 | 0));
if ((passage.kind === 6)) { return this.InShaft(a, b, (s === 0), ((s + 2 | 0) === passage.points.length), x, y, z);
}let dx = $f(b.at.x - a.at.x);
let dz = $f(b.at.z - a.at.z);
let px = $f(x - a.at.x);
let pz = $f(z - a.at.z);
let long2 = ($1 = $f($f(dx * dx) + $f(dz * dz)), (($1 > 9.999999747378752E-06) ? $1 : 9.999999747378752E-06));
let t = Mathf_Clamp01($f($f($f(px * dx) + $f(pz * dz)) / long2));
let w = ($2 = a.wide, $f($2 + $f($f(b.wide - $2) * Mathf_Clamp01(t))));
let high = ($3 = a.high, $f($3 + $f($f(b.high - $3) * Mathf_Clamp01(t))));
let h = $f(y - ($4 = a.at.y, $f($4 + $f($f(b.at.y - $4) * Mathf_Clamp01(t)))));
if (((h < (-2.200000047683716)) || (h > $f(high + 2.200000047683716)))) { return (-2.200000047683716);
}let ox = $f(px - $f(dx * t));
let oz = $f(pz - $f(dz * t));
let off = $f(Math.sqrt($f($f(ox * ox) + $f(oz * oz))));
let half = $f(w * 0.5);
if ((off > $f($f(half * 1.5) + 2.200000047683716))) { return (-2.200000047683716);
}let side = (($f($f(ox * dz) - $f(oz * dx)) >= 0) ? off : (-off));
let rough = ($5 = $f(w * 0.08500000089406967), (($5 < 0.30000001192092896) ? $5 : 0.30000001192092896));
let worn = $f($f(rough * ($6 = $f(x / 1.899999976158142), $7 = $f(y / 1.5), $8 = $f(z / 1.899999976158142), $9 = (this.net.seed + 3 | 0), $10 = $i(Math.floor($6)), $11 = $i(Math.floor($7)), $12 = $i(Math.floor($8)), $14 = ($13 = $f($6 - $f($10)), $f($f($13 * $13) * $f(3 - $f(2 * $13)))), $16 = ($15 = $f($7 - $f($11)), $f($f($15 * $15) * $f(3 - $f(2 * $15)))), $18 = ($17 = $f($8 - $f($12)), $f($f($17 * $17) * $f(3 - $f(2 * $17)))), $25 = ($21 = ($19 = GorgeNoise_Hash($10, $11, $12, $9), $20 = GorgeNoise_Hash(($10 + 1 | 0), $11, $12, $9), $f($19 + $f($f($20 - $19) * Mathf_Clamp01($14)))), $24 = ($22 = GorgeNoise_Hash($10, ($11 + 1 | 0), $12, $9), $23 = GorgeNoise_Hash(($10 + 1 | 0), ($11 + 1 | 0), $12, $9), $f($22 + $f($f($23 - $22) * Mathf_Clamp01($14)))), $f($21 + $f($f($24 - $21) * Mathf_Clamp01($16)))), $32 = ($28 = ($26 = GorgeNoise_Hash($10, $11, ($12 + 1 | 0), $9), $27 = GorgeNoise_Hash(($10 + 1 | 0), $11, ($12 + 1 | 0), $9), $f($26 + $f($f($27 - $26) * Mathf_Clamp01($14)))), $31 = ($29 = GorgeNoise_Hash($10, ($11 + 1 | 0), ($12 + 1 | 0), $9), $30 = GorgeNoise_Hash(($10 + 1 | 0), ($11 + 1 | 0), ($12 + 1 | 0), $9), $f($29 + $f($f($30 - $29) * Mathf_Clamp01($14)))), $f($28 + $f($f($31 - $28) * Mathf_Clamp01($16)))), $f($f($f($25 + $f($f($32 - $25) * Mathf_Clamp01($18))) * 2) - 1))) + $f($f(rough * 0.44999998807907104) * ($33 = $f(x / 0.6200000047683716), $34 = $f(y / 0.5), $35 = $f(z / 0.6200000047683716), $36 = (this.net.seed + 4 | 0), $37 = $i(Math.floor($33)), $38 = $i(Math.floor($34)), $39 = $i(Math.floor($35)), $41 = ($40 = $f($33 - $f($37)), $f($f($40 * $40) * $f(3 - $f(2 * $40)))), $43 = ($42 = $f($34 - $f($38)), $f($f($42 * $42) * $f(3 - $f(2 * $42)))), $45 = ($44 = $f($35 - $f($39)), $f($f($44 * $44) * $f(3 - $f(2 * $44)))), $52 = ($48 = ($46 = GorgeNoise_Hash($37, $38, $39, $36), $47 = GorgeNoise_Hash(($37 + 1 | 0), $38, $39, $36), $f($46 + $f($f($47 - $46) * Mathf_Clamp01($41)))), $51 = ($49 = GorgeNoise_Hash($37, ($38 + 1 | 0), $39, $36), $50 = GorgeNoise_Hash(($37 + 1 | 0), ($38 + 1 | 0), $39, $36), $f($49 + $f($f($50 - $49) * Mathf_Clamp01($41)))), $f($48 + $f($f($51 - $48) * Mathf_Clamp01($43)))), $59 = ($55 = ($53 = GorgeNoise_Hash($37, $38, ($39 + 1 | 0), $36), $54 = GorgeNoise_Hash(($37 + 1 | 0), $38, ($39 + 1 | 0), $36), $f($53 + $f($f($54 - $53) * Mathf_Clamp01($41)))), $58 = ($56 = GorgeNoise_Hash($37, ($38 + 1 | 0), ($39 + 1 | 0), $36), $57 = GorgeNoise_Hash(($37 + 1 | 0), ($38 + 1 | 0), ($39 + 1 | 0), $36), $f($56 + $f($f($57 - $56) * Mathf_Clamp01($41)))), $f($55 + $f($f($58 - $55) * Mathf_Clamp01($43)))), $f($f($f($52 + $f($f($59 - $52) * Mathf_Clamp01($45))) * 2) - 1))));
if (((passage.flow > 0) && (w < 13))) { (worn = $f(worn + $f($f(($60 = $f($f(y + $f(0.029999999329447746 * x)) / 0.5799999833106995), $61 = $i(Math.floor($60)), $62 = $f($60 - $f($61)), $63 = $f($f(GorgeNoise_Hash($61, 5, 9, (this.net.seed + 30 | 0)) * 2) - 1), $64 = $f($f(GorgeNoise_Hash(($61 + 1 | 0), 5, 9, (this.net.seed + 30 | 0)) * 2) - 1), (($62 < 0.7799999713897705) ? $63 : $f($63 + $f($f($64 - $63) * Mathf_Clamp01($f($f($62 - 0.7799999713897705) / 0.2199999988079071)))))) * ($65 = $f(w * 0.019999999552965164), ((0.15000000596046448 < $65) ? 0.15000000596046448 : $65))) * Mathf_Clamp01($f($f($f(h - $at(passage.points, s).deep) + 0.4000000059604645) * 2)))));
}let under = $f($f(0.05000000074505806 * ($66 = $f(x / 0.8999999761581421), $67 = $f(z / 0.8999999761581421), $68 = (this.net.seed + 5 | 0), $69 = $i(Math.floor($66)), $70 = $i(Math.floor(2)), $71 = $i(Math.floor($67)), $73 = ($72 = $f($66 - $f($69)), $f($f($72 * $72) * $f(3 - $f(2 * $72)))), $75 = ($74 = $f(2 - $f($70)), $f($f($74 * $74) * $f(3 - $f(2 * $74)))), $77 = ($76 = $f($67 - $f($71)), $f($f($76 * $76) * $f(3 - $f(2 * $76)))), $84 = ($80 = ($78 = GorgeNoise_Hash($69, $70, $71, $68), $79 = GorgeNoise_Hash(($69 + 1 | 0), $70, $71, $68), $f($78 + $f($f($79 - $78) * Mathf_Clamp01($73)))), $83 = ($81 = GorgeNoise_Hash($69, ($70 + 1 | 0), $71, $68), $82 = GorgeNoise_Hash(($69 + 1 | 0), ($70 + 1 | 0), $71, $68), $f($81 + $f($f($82 - $81) * Mathf_Clamp01($73)))), $f($80 + $f($f($83 - $80) * Mathf_Clamp01($75)))), $91 = ($87 = ($85 = GorgeNoise_Hash($69, $70, ($71 + 1 | 0), $68), $86 = GorgeNoise_Hash(($69 + 1 | 0), $70, ($71 + 1 | 0), $68), $f($85 + $f($f($86 - $85) * Mathf_Clamp01($73)))), $90 = ($88 = GorgeNoise_Hash($69, ($70 + 1 | 0), ($71 + 1 | 0), $68), $89 = GorgeNoise_Hash(($69 + 1 | 0), ($70 + 1 | 0), ($71 + 1 | 0), $68), $f($88 + $f($f($89 - $88) * Mathf_Clamp01($73)))), $f($87 + $f($f($90 - $87) * Mathf_Clamp01($75)))), $f($f($f($84 + $f($f($91 - $84) * Mathf_Clamp01($77))) * 2) - 1))) + $f(0.019999999552965164 * ($92 = $f(x / 0.30000001192092896), $93 = $f(z / 0.30000001192092896), $94 = (this.net.seed + 6 | 0), $95 = $i(Math.floor($92)), $96 = $i(Math.floor(5)), $97 = $i(Math.floor($93)), $99 = ($98 = $f($92 - $f($95)), $f($f($98 * $98) * $f(3 - $f(2 * $98)))), $101 = ($100 = $f(5 - $f($96)), $f($f($100 * $100) * $f(3 - $f(2 * $100)))), $103 = ($102 = $f($93 - $f($97)), $f($f($102 * $102) * $f(3 - $f(2 * $102)))), $110 = ($106 = ($104 = GorgeNoise_Hash($95, $96, $97, $94), $105 = GorgeNoise_Hash(($95 + 1 | 0), $96, $97, $94), $f($104 + $f($f($105 - $104) * Mathf_Clamp01($99)))), $109 = ($107 = GorgeNoise_Hash($95, ($96 + 1 | 0), $97, $94), $108 = GorgeNoise_Hash(($95 + 1 | 0), ($96 + 1 | 0), $97, $94), $f($107 + $f($f($108 - $107) * Mathf_Clamp01($99)))), $f($106 + $f($f($109 - $106) * Mathf_Clamp01($101)))), $117 = ($113 = ($111 = GorgeNoise_Hash($95, $96, ($97 + 1 | 0), $94), $112 = GorgeNoise_Hash(($95 + 1 | 0), $96, ($97 + 1 | 0), $94), $f($111 + $f($f($112 - $111) * Mathf_Clamp01($99)))), $116 = ($114 = GorgeNoise_Hash($95, ($96 + 1 | 0), ($97 + 1 | 0), $94), $115 = GorgeNoise_Hash(($95 + 1 | 0), ($96 + 1 | 0), ($97 + 1 | 0), $94), $f($114 + $f($f($115 - $114) * Mathf_Clamp01($99)))), $f($113 + $f($f($116 - $113) * Mathf_Clamp01($101)))), $f($f($f($110 + $f($f($117 - $110) * Mathf_Clamp01($103))) * 2) - 1))));
return ($118 = this.Worn(passage.kind, side, h, half, high, x, y, z, worn, under), (((-2.200000047683716) > $118) ? (-2.200000047683716) : $118));
}
}
  Lay(into, which, x0, z0, x1, z1) { let $1, $2, $3, $4, $5, $6; { let i0 = ($1 = $i(Math.floor($f($f(x0 - this.west) / 4))), ((0 > $1) ? 0 : $1));
let i1 = ($2 = (this.wide - 1 | 0), $3 = $i(Math.floor($f($f(x1 - this.west) / 4))), (($2 < $3) ? $2 : $3));
let j0 = ($4 = $i(Math.floor($f($f(z0 - this.south) / 4))), ((0 > $4) ? 0 : $4));
let j1 = ($5 = (this.deep - 1 | 0), $6 = $i(Math.floor($f($f(z1 - this.south) / 4))), (($5 < $6) ? $5 : $6));
{ let j = j0;
for (; (j <= j1); (j = (j + 1 | 0))) { { let i = i0;
for (; (i <= i1); (i = (i + 1 | 0))) { $at(into, (Math.imul(j, this.wide) + i | 0)).push(which);
}}
}}
}
}
  Lists() { { let all = $made(Math.imul(this.wide, this.deep), () => null);
{ let i = 0;
for (; (i < all.length); (i = (i + 1 | 0))) { $put(all, i, []);
}}
return all;
}
}
  OffStone(stone, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88; { let dx = $f(x - stone.at.x);
let dy = $f(y - stone.at.y);
let dz = $f(z - stone.at.z);
if ((stone.kind !== 0)) { let t = $f(dy / stone.half.y);
if ((stone.kind === 2)) { (t = (-t));
}let off = $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))));
let round = stone.half.x;
if ((stone.kind === 3)) { (round = $f(round * $f($f(0.6200000047683716 + $f($f(1.5 * $f(t - 0.5)) * $f(t - 0.5))) + $f(0.10000000149011612 * ($1 = $f(x / 0.800000011920929), $2 = $f(y / 0.44999998807907104), $3 = $f(z / 0.800000011920929), $4 = (this.net.seed + 19 | 0), $5 = $i(Math.floor($1)), $6 = $i(Math.floor($2)), $7 = $i(Math.floor($3)), $9 = ($8 = $f($1 - $f($5)), $f($f($8 * $8) * $f(3 - $f(2 * $8)))), $11 = ($10 = $f($2 - $f($6)), $f($f($10 * $10) * $f(3 - $f(2 * $10)))), $13 = ($12 = $f($3 - $f($7)), $f($f($12 * $12) * $f(3 - $f(2 * $12)))), $20 = ($16 = ($14 = GorgeNoise_Hash($5, $6, $7, $4), $15 = GorgeNoise_Hash(($5 + 1 | 0), $6, $7, $4), $f($14 + $f($f($15 - $14) * Mathf_Clamp01($9)))), $19 = ($17 = GorgeNoise_Hash($5, ($6 + 1 | 0), $7, $4), $18 = GorgeNoise_Hash(($5 + 1 | 0), ($6 + 1 | 0), $7, $4), $f($17 + $f($f($18 - $17) * Mathf_Clamp01($9)))), $f($16 + $f($f($19 - $16) * Mathf_Clamp01($11)))), $27 = ($23 = ($21 = GorgeNoise_Hash($5, $6, ($7 + 1 | 0), $4), $22 = GorgeNoise_Hash(($5 + 1 | 0), $6, ($7 + 1 | 0), $4), $f($21 + $f($f($22 - $21) * Mathf_Clamp01($9)))), $26 = ($24 = GorgeNoise_Hash($5, ($6 + 1 | 0), ($7 + 1 | 0), $4), $25 = GorgeNoise_Hash(($5 + 1 | 0), ($6 + 1 | 0), ($7 + 1 | 0), $4), $f($24 + $f($f($25 - $24) * Mathf_Clamp01($9)))), $f($23 + $f($f($26 - $23) * Mathf_Clamp01($11)))), $f($f($f($20 + $f($f($27 - $20) * Mathf_Clamp01($13))) * 2) - 1))))));
} else { if ((t > 1)) { return $f(Math.sqrt($f($f(off * off) + $f($f($f($f(t - 1) * $f(t - 1)) * stone.half.y) * stone.half.y))));
} else { (round = $f(round * $f($f(($28 = Mathf_Clamp01($f(1 - t)), $f(Math.sqrt($28))) * $f(0.550000011920929 + $f(0.44999998807907104 * $f(1 - t)))) * $f(1 + $f(0.1599999964237213 * ($29 = $f(x / 0.699999988079071), $30 = $f(y / 0.3499999940395355), $31 = $f(z / 0.699999988079071), $32 = (this.net.seed + 19 | 0), $33 = $i(Math.floor($29)), $34 = $i(Math.floor($30)), $35 = $i(Math.floor($31)), $37 = ($36 = $f($29 - $f($33)), $f($f($36 * $36) * $f(3 - $f(2 * $36)))), $39 = ($38 = $f($30 - $f($34)), $f($f($38 * $38) * $f(3 - $f(2 * $38)))), $41 = ($40 = $f($31 - $f($35)), $f($f($40 * $40) * $f(3 - $f(2 * $40)))), $48 = ($44 = ($42 = GorgeNoise_Hash($33, $34, $35, $32), $43 = GorgeNoise_Hash(($33 + 1 | 0), $34, $35, $32), $f($42 + $f($f($43 - $42) * Mathf_Clamp01($37)))), $47 = ($45 = GorgeNoise_Hash($33, ($34 + 1 | 0), $35, $32), $46 = GorgeNoise_Hash(($33 + 1 | 0), ($34 + 1 | 0), $35, $32), $f($45 + $f($f($46 - $45) * Mathf_Clamp01($37)))), $f($44 + $f($f($47 - $44) * Mathf_Clamp01($39)))), $55 = ($51 = ($49 = GorgeNoise_Hash($33, $34, ($35 + 1 | 0), $32), $50 = GorgeNoise_Hash(($33 + 1 | 0), $34, ($35 + 1 | 0), $32), $f($49 + $f($f($50 - $49) * Mathf_Clamp01($37)))), $54 = ($52 = GorgeNoise_Hash($33, ($34 + 1 | 0), ($35 + 1 | 0), $32), $53 = GorgeNoise_Hash(($33 + 1 | 0), ($34 + 1 | 0), ($35 + 1 | 0), $32), $f($52 + $f($f($53 - $52) * Mathf_Clamp01($37)))), $f($51 + $f($f($54 - $51) * Mathf_Clamp01($39)))), $f($f($f($48 + $f($f($55 - $48) * Mathf_Clamp01($41))) * 2) - 1)))))));
}}return ((t < (-0.30000001192092896)) ? 9 : $f(off - round));
}
let c = ($56 = stone.turn, $f($f($f($f(1 - $f($f($56 * $56) / 2)) + $f($f($f($f($56 * $56) * $56) * $56) / 24)) - $f($f($f($f($f($f($56 * $56) * $56) * $56) * $56) * $56) / 720)) + $f($f($f($f($f($f($f($f($56 * $56) * $56) * $56) * $56) * $56) * $56) * $56) / 40320)));
let s = ($57 = stone.turn, $f($f($f($57 - $f($f($f($57 * $57) * $57) / 6)) + $f($f($f($f($f($57 * $57) * $57) * $57) * $57) / 120)) - $f($f($f($f($f($f($f($57 * $57) * $57) * $57) * $57) * $57) * $57) / 5040)));
let lx = $f($f(dx * c) - $f(dz * s));
let lz = $f($f(dx * s) + $f(dz * c));
let ct = ($58 = stone.tilt, $f($f($f($f(1 - $f($f($58 * $58) / 2)) + $f($f($f($f($58 * $58) * $58) * $58) / 24)) - $f($f($f($f($f($f($58 * $58) * $58) * $58) * $58) * $58) / 720)) + $f($f($f($f($f($f($f($f($58 * $58) * $58) * $58) * $58) * $58) * $58) * $58) / 40320)));
let st = ($59 = stone.tilt, $f($f($f($59 - $f($f($f($59 * $59) * $59) / 6)) + $f($f($f($f($f($59 * $59) * $59) * $59) * $59) / 120)) - $f($f($f($f($f($f($f($59 * $59) * $59) * $59) * $59) * $59) * $59) / 5040)));
let ly = $f($f(dy * ct) - $f(lx * st));
(lx = $f($f(lx * ct) + $f(dy * st)));
let qx = $f($f(Math.abs(lx) - stone.half.x) + 0.11999999731779099);
let qy = $f($f(Math.abs(ly) - stone.half.y) + 0.11999999731779099);
let qz = $f($f(Math.abs(lz) - stone.half.z) + 0.11999999731779099);
let ox = ((qx > 0) ? qx : 0);
let oy = ((qy > 0) ? qy : 0);
let oz = ((qz > 0) ? qz : 0);
let box = $f($f($f(Math.sqrt($f($f($f(ox * ox) + $f(oy * oy)) + $f(oz * oz)))) + ($61 = ($60 = ((qy > qz) ? qy : qz), ((qx > $60) ? qx : $60)), (($61 < 0) ? $61 : 0))) - 0.11999999731779099);
return $f(box + $f(0.09000000357627869 * ($62 = $f(x / 0.800000011920929), $63 = $f(y / 0.800000011920929), $64 = $f(z / 0.800000011920929), $65 = (this.net.seed + 20 | 0), $66 = $i(Math.floor($62)), $67 = $i(Math.floor($63)), $68 = $i(Math.floor($64)), $70 = ($69 = $f($62 - $f($66)), $f($f($69 * $69) * $f(3 - $f(2 * $69)))), $72 = ($71 = $f($63 - $f($67)), $f($f($71 * $71) * $f(3 - $f(2 * $71)))), $74 = ($73 = $f($64 - $f($68)), $f($f($73 * $73) * $f(3 - $f(2 * $73)))), $81 = ($77 = ($75 = GorgeNoise_Hash($66, $67, $68, $65), $76 = GorgeNoise_Hash(($66 + 1 | 0), $67, $68, $65), $f($75 + $f($f($76 - $75) * Mathf_Clamp01($70)))), $80 = ($78 = GorgeNoise_Hash($66, ($67 + 1 | 0), $68, $65), $79 = GorgeNoise_Hash(($66 + 1 | 0), ($67 + 1 | 0), $68, $65), $f($78 + $f($f($79 - $78) * Mathf_Clamp01($70)))), $f($77 + $f($f($80 - $77) * Mathf_Clamp01($72)))), $88 = ($84 = ($82 = GorgeNoise_Hash($66, $67, ($68 + 1 | 0), $65), $83 = GorgeNoise_Hash(($66 + 1 | 0), $67, ($68 + 1 | 0), $65), $f($82 + $f($f($83 - $82) * Mathf_Clamp01($70)))), $87 = ($85 = GorgeNoise_Hash($66, ($67 + 1 | 0), ($68 + 1 | 0), $65), $86 = GorgeNoise_Hash(($66 + 1 | 0), ($67 + 1 | 0), ($68 + 1 | 0), $65), $f($85 + $f($f($86 - $85) * Mathf_Clamp01($70)))), $f($84 + $f($f($87 - $84) * Mathf_Clamp01($72)))), $f($f($f($81 + $f($f($88 - $81) * Mathf_Clamp01($74))) * 2) - 1))));
}
}
  Out(x, y, z, e) { this.Out$(x, y, z, e); return new Vector3($r[0], $r[1], $r[2]); }
  Out$(x, y, z, e) { let $1, $2, $3, $4, $5, $6; { $1 = $f(this.Air($f(x + e), y, z) - this.Air($f(x - e), y, z)), $2 = $f(this.Air(x, $f(y + e), z) - this.Air(x, $f(y - e), z)), $3 = $f(this.Air(x, y, $f(z + e)) - this.Air(x, y, $f(z - e)));
let way$x = $1, way$y = $2, way$z = $3;
let m = $f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z))));
((m > 9.999999974752427E-07) ? ($4 = $f(way$x / m), $5 = $f(way$y / m), $6 = $f(way$z / m)) : ($4 = 0, $5 = 1, $6 = 0)), $r[0] = $4, $r[1] = $5, $r[2] = $6;
return;
}
}
  $new(net) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { (this.net = net);
let loX = 3.4028234663852886E+38;
let loZ = 3.4028234663852886E+38;
let hiX = (-3.4028234663852886E+38);
let hiZ = (-3.4028234663852886E+38);
let count = 0;
for (let p of net.passages) { { for (let q of p.points) { { (loX = ($1 = $f(q.at.x - 8), ((loX < $1) ? loX : $1)));
(loZ = ($2 = $f(q.at.z - 8), ((loZ < $2) ? loZ : $2)));
(hiX = ($3 = $f(q.at.x + 8), ((hiX > $3) ? hiX : $3)));
(hiZ = ($4 = $f(q.at.z + 8), ((hiZ > $4) ? hiZ : $4)));
}
}
(count = (count + (p.points.length - 1 | 0) | 0));
}
}
for (let h of net.halls) { { (loX = ($5 = $f($f(h.at.x - h.acrossX) - 4), ((loX < $5) ? loX : $5)));
(loZ = ($6 = $f($f(h.at.z - h.acrossZ) - 4), ((loZ < $6) ? loZ : $6)));
(hiX = ($7 = $f($f(h.at.x + h.acrossX) + 4), ((hiX > $7) ? hiX : $7)));
(hiZ = ($8 = $f($f(h.at.z + h.acrossZ) + 4), ((hiZ > $8) ? hiZ : $8)));
}
}
(this.west = loX);
(this.south = loZ);
(this.wide = ($i(Math.ceil($f($f(hiX - loX) / 4))) + 1 | 0));
(this.deep = ($i(Math.ceil($f($f(hiZ - loZ) / 4))) + 1 | 0));
let stepsIn = this.Lists();
let hallsIn = this.Lists();
let stonesIn = this.Lists();
(this.ofPassage = $made(count, () => 0));
(this.ofStep = $made(count, () => 0));
let n = 0;
{ let p = 0;
for (; (p < net.passages.length); (p = (p + 1 | 0))) { let points = $at(net.passages, p).points;
{ let s = 0;
for (; ((s + 1 | 0) < points.length); (s = (s + 1 | 0))) { let a = $at(points, s);
let b = $at(points, (s + 1 | 0));
let most = $f($f(($9 = a.wide, $10 = b.wide, (($9 > $10) ? $9 : $10)) * 0.75) + 2.200000047683716);
$put(this.ofPassage, n, p);
$put(this.ofStep, n, s);
this.Lay(stepsIn, n, $f(($11 = a.at.x, $12 = b.at.x, (($11 < $12) ? $11 : $12)) - most), $f(($13 = a.at.z, $14 = b.at.z, (($13 < $14) ? $13 : $14)) - most), $f(($15 = a.at.x, $16 = b.at.x, (($15 > $16) ? $15 : $16)) + most), $f(($17 = a.at.z, $18 = b.at.z, (($17 > $18) ? $17 : $18)) + most));
(n = (n + 1 | 0));
}
}
}
}
{ let h = 0;
for (; (h < net.halls.length); (h = (h + 1 | 0))) { let hall = $at(net.halls, h);
this.Lay(hallsIn, h, $f($f(hall.at.x - hall.acrossX) - 2.200000047683716), $f($f(hall.at.z - hall.acrossZ) - 2.200000047683716), $f($f(hall.at.x + hall.acrossX) + 2.200000047683716), $f($f(hall.at.z + hall.acrossZ) + 2.200000047683716));
}
}
{ let s = 0;
for (; (s < net.stones.length); (s = (s + 1 | 0))) { let stone = $at(net.stones, s);
let most = $f($f($f(stone.half.x + stone.half.y) + stone.half.z) + 0.800000011920929);
if ((stone.kind !== 0)) { (most = $f($f(stone.half.x * 1.600000023841858) + 1.2000000476837158));
}this.Lay(stonesIn, s, $f(stone.at.x - most), $f(stone.at.z - most), $f(stone.at.x + most), $f(stone.at.z + most));
}
}
(this.steps = PassageRock_Kept(stepsIn));
(this.halls = PassageRock_Kept(hallsIn));
(this.stones = PassageRock_Kept(stonesIn));
}
return this; }
  PlaceAt(x, y, z) { { let n = this.StepAt(x, y, z);
if ((n >= 0)) { return $at(this.net.passages, $at(this.ofPassage, n)).name;
}for (let hall of this.net.halls) { { if ((this.InHall(hall, x, y, z) > (-0.30000001192092896))) { return hall.name;
}}}
return "";
}
}
  StepAt(x, y, z) { let $1, $2; { let cell = ($1 = $i(Math.floor($f($f(x - this.west) / 4))), $2 = $i(Math.floor($f($f(z - this.south) / 4))), ((((($1 < 0) || ($2 < 0)) || ($1 >= this.wide)) || ($2 >= this.deep)) ? (-1) : (Math.imul($2, this.wide) + $1 | 0)));
let best = (-1);
if ((cell < 0)) { return (-1);
}let most = (-0.5);
for (let n of $at(this.steps, cell)) { { let air = this.InStep(n, x, y, z);
if ((air <= most)) { continue;
}(most = air);
(best = n);
}
}
return best;
}
}
  WaterAt(x, y, z) { let $1, $2; { let on; for (let pool of this.net.pools) { { if (((((((x >= pool.west) && (x <= pool.east)) && (z >= pool.south)) && (z <= pool.north)) && (y >= pool.deepest)) && (y <= $f(pool.level + 0.4000000059604645)))) { return pool.level;
}}}
let n = this.StepAt(x, y, z);
if ((n < 0)) { return (-999);
}let passage = $at(this.net.passages, $at(this.ofPassage, n));
if (((passage.rill <= 0) && (passage.flow <= 0))) { return (-999);
}(this.Along(n, x, z, ($1 = { v: null }), ($2 = { v: null })), (on = $1.v));
if ((passage.flow > 0)) { let level = $f(on.y + $at(passage.points, $at(this.ofStep, n)).deep);
return ((y < $f(level + 0.4000000059604645)) ? level : (-999));
}
return ((y < $f(on.y + 1.5)) ? $f(on.y + passage.rill) : (-999));
}
}
  Worn(kind, side, h, half, high, x, y, z, worn, under) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124; { let floor = $f(h - under);
if ((kind === 0)) { let up = $f(high * 0.5799999833106995);
let q = $f($f(h - $f(high - up)) / up);
let r = $f(side / half);
let round = $f(1 - $f(Math.sqrt($f($f(q * q) + $f(r * r)))));
return ($1 = $f($f(round * ((half < up) ? half : up)) + worn), $3 = $f(($2 = $f(0.3499999940395355 - Math.abs($f($1 - floor))), (($2 > 0) ? $2 : 0)) / 0.3499999940395355), $f((($1 < floor) ? $1 : floor) - $f($f($f($3 * $3) * 0.3499999940395355) * 0.25)));
}
if ((kind === 3)) { return ($8 = ($4 = $f($f(half - Math.abs(side)) + worn), $5 = ((high < 0.30000001192092896) ? high : 0.30000001192092896), $7 = $f(($6 = $f($5 - Math.abs($f($4 - floor))), (($6 > 0) ? $6 : 0)) / $5), $f((($4 < floor) ? $4 : floor) - $f($f($f($7 * $7) * $5) * 0.25))), $9 = $f($f(high - h) + $f(worn * 0.30000001192092896)), $10 = ((high < 0.30000001192092896) ? high : 0.30000001192092896), $12 = $f(($11 = $f($10 - Math.abs($f($8 - $9))), (($11 > 0) ? $11 : 0)) / $10), $f((($8 < $9) ? $8 : $9) - $f($f($f($12 * $12) * $10) * 0.25)));
}if ((kind === 4)) { let lean = $f(side - $f($f(h - 1) * 0.07000000029802322));
return ($16 = ($13 = $f($f(half - Math.abs(lean)) + $f(worn * 0.5)), $15 = $f(($14 = $f(0.11999999731779099 - Math.abs($f($13 - floor))), (($14 > 0) ? $14 : 0)) / 0.11999999731779099), $f((($13 < floor) ? $13 : floor) - $f($f($f($15 * $15) * 0.11999999731779099) * 0.25))), $17 = $f(high - h), $19 = $f(($18 = $f(0.30000001192092896 - Math.abs($f($16 - $17))), (($18 > 0) ? $18 : 0)) / 0.30000001192092896), $f((($16 < $17) ? $16 : $17) - $f($f($f($19 * $19) * 0.30000001192092896) * 0.25)));
}
if ((kind === 5)) { let up = Mathf_Clamp01($f(h / high));
let narrows = $f(half * $f(1.1200000047683716 - $f($f(0.800000011920929 * up) * up)));
let bent = $f(side + $f($f(0.1599999964237213 * ($20 = $f(x / 3.0999999046325684), $21 = $f(y / 1.7000000476837158), $22 = $f(z / 3.0999999046325684), $23 = (this.net.seed + 7 | 0), $24 = $i(Math.floor($20)), $25 = $i(Math.floor($21)), $26 = $i(Math.floor($22)), $28 = ($27 = $f($20 - $f($24)), $f($f($27 * $27) * $f(3 - $f(2 * $27)))), $30 = ($29 = $f($21 - $f($25)), $f($f($29 * $29) * $f(3 - $f(2 * $29)))), $32 = ($31 = $f($22 - $f($26)), $f($f($31 * $31) * $f(3 - $f(2 * $31)))), $39 = ($35 = ($33 = GorgeNoise_Hash($24, $25, $26, $23), $34 = GorgeNoise_Hash(($24 + 1 | 0), $25, $26, $23), $f($33 + $f($f($34 - $33) * Mathf_Clamp01($28)))), $38 = ($36 = GorgeNoise_Hash($24, ($25 + 1 | 0), $26, $23), $37 = GorgeNoise_Hash(($24 + 1 | 0), ($25 + 1 | 0), $26, $23), $f($36 + $f($f($37 - $36) * Mathf_Clamp01($28)))), $f($35 + $f($f($38 - $35) * Mathf_Clamp01($30)))), $46 = ($42 = ($40 = GorgeNoise_Hash($24, $25, ($26 + 1 | 0), $23), $41 = GorgeNoise_Hash(($24 + 1 | 0), $25, ($26 + 1 | 0), $23), $f($40 + $f($f($41 - $40) * Mathf_Clamp01($28)))), $45 = ($43 = GorgeNoise_Hash($24, ($25 + 1 | 0), ($26 + 1 | 0), $23), $44 = GorgeNoise_Hash(($24 + 1 | 0), ($25 + 1 | 0), ($26 + 1 | 0), $23), $f($43 + $f($f($44 - $43) * Mathf_Clamp01($28)))), $f($42 + $f($f($45 - $42) * Mathf_Clamp01($30)))), $f($f($f($39 + $f($f($46 - $39) * Mathf_Clamp01($32))) * 2) - 1))) * Mathf_Clamp01($f(half * 1.600000023841858))));
return ($50 = ($47 = $f($f(narrows - Math.abs(bent)) + worn), $49 = $f(($48 = $f(0.15000000596046448 - Math.abs($f($47 - floor))), (($48 > 0) ? $48 : 0)) / 0.15000000596046448), $f((($47 < floor) ? $47 : floor) - $f($f($f($49 * $49) * 0.15000000596046448) * 0.25))), $51 = $f(high - h), $53 = $f(($52 = $f(0.5 - Math.abs($f($50 - $51))), (($52 > 0) ? $52 : 0)) / 0.5), $f((($50 < $51) ? $50 : $51) - $f($f($f($53 * $53) * 0.5) * 0.25)));
}
let ledge = $f($f(0.30000001192092896 * half) * ($54 = $f(x / 6), $55 = $f(y / 0.550000011920929), $56 = $f(z / 6), $57 = (this.net.seed + 8 | 0), $58 = $i(Math.floor($54)), $59 = $i(Math.floor($55)), $60 = $i(Math.floor($56)), $62 = ($61 = $f($54 - $f($58)), $f($f($61 * $61) * $f(3 - $f(2 * $61)))), $64 = ($63 = $f($55 - $f($59)), $f($f($63 * $63) * $f(3 - $f(2 * $63)))), $66 = ($65 = $f($56 - $f($60)), $f($f($65 * $65) * $f(3 - $f(2 * $65)))), $73 = ($69 = ($67 = GorgeNoise_Hash($58, $59, $60, $57), $68 = GorgeNoise_Hash(($58 + 1 | 0), $59, $60, $57), $f($67 + $f($f($68 - $67) * Mathf_Clamp01($62)))), $72 = ($70 = GorgeNoise_Hash($58, ($59 + 1 | 0), $60, $57), $71 = GorgeNoise_Hash(($58 + 1 | 0), ($59 + 1 | 0), $60, $57), $f($70 + $f($f($71 - $70) * Mathf_Clamp01($62)))), $f($69 + $f($f($72 - $69) * Mathf_Clamp01($64)))), $80 = ($76 = ($74 = GorgeNoise_Hash($58, $59, ($60 + 1 | 0), $57), $75 = GorgeNoise_Hash(($58 + 1 | 0), $59, ($60 + 1 | 0), $57), $f($74 + $f($f($75 - $74) * Mathf_Clamp01($62)))), $79 = ($77 = GorgeNoise_Hash($58, ($59 + 1 | 0), ($60 + 1 | 0), $57), $78 = GorgeNoise_Hash(($58 + 1 | 0), ($59 + 1 | 0), ($60 + 1 | 0), $57), $f($77 + $f($f($78 - $77) * Mathf_Clamp01($62)))), $f($76 + $f($f($79 - $76) * Mathf_Clamp01($64)))), $f($f($f($73 + $f($f($80 - $73) * Mathf_Clamp01($66))) * 2) - 1)));
let sway = $f($f($f(half * 0.5) * ($81 = $f(x / 4.199999809265137), $82 = $f(y / 1.899999976158142), $83 = $f(z / 4.199999809265137), $84 = (this.net.seed + 9 | 0), $85 = $i(Math.floor($81)), $86 = $i(Math.floor($82)), $87 = $i(Math.floor($83)), $89 = ($88 = $f($81 - $f($85)), $f($f($88 * $88) * $f(3 - $f(2 * $88)))), $91 = ($90 = $f($82 - $f($86)), $f($f($90 * $90) * $f(3 - $f(2 * $90)))), $93 = ($92 = $f($83 - $f($87)), $f($f($92 * $92) * $f(3 - $f(2 * $92)))), $100 = ($96 = ($94 = GorgeNoise_Hash($85, $86, $87, $84), $95 = GorgeNoise_Hash(($85 + 1 | 0), $86, $87, $84), $f($94 + $f($f($95 - $94) * Mathf_Clamp01($89)))), $99 = ($97 = GorgeNoise_Hash($85, ($86 + 1 | 0), $87, $84), $98 = GorgeNoise_Hash(($85 + 1 | 0), ($86 + 1 | 0), $87, $84), $f($97 + $f($f($98 - $97) * Mathf_Clamp01($89)))), $f($96 + $f($f($99 - $96) * Mathf_Clamp01($91)))), $107 = ($103 = ($101 = GorgeNoise_Hash($85, $86, ($87 + 1 | 0), $84), $102 = GorgeNoise_Hash(($85 + 1 | 0), $86, ($87 + 1 | 0), $84), $f($101 + $f($f($102 - $101) * Mathf_Clamp01($89)))), $106 = ($104 = GorgeNoise_Hash($85, ($86 + 1 | 0), ($87 + 1 | 0), $84), $105 = GorgeNoise_Hash(($85 + 1 | 0), ($86 + 1 | 0), ($87 + 1 | 0), $84), $f($104 + $f($f($105 - $104) * Mathf_Clamp01($89)))), $f($103 + $f($f($106 - $103) * Mathf_Clamp01($91)))), $f($f($f($100 + $f($f($107 - $100) * Mathf_Clamp01($93))) * 2) - 1))) * Mathf_Clamp01($f($f(h - 1.399999976158142) / 1.5)));
let slot = $f($f($f(half - Math.abs($f(side + sway))) + worn) + $f(ledge * Mathf_Clamp01($f($f(h - 0.8999999761581421) * 0.800000011920929))));
if ((kind === 2)) { let radius = ($108 = $f(half * 1.7000000476837158), $109 = $f(high * 0.20000000298023224), (($108 > $109) ? $108 : $109));
let top = $f(high - $f(radius * 0.7200000286102295));
let flat = $f(Math.sqrt($f($f($f(side * side) / $f(radius * radius)) + $f($f($f(h - top) * $f(h - top)) / $f($f(radius * radius) * 0.5199999809265137)))));
let bore = $f($f($f($f(1 - flat) * radius) * 0.7200000286102295) + worn);
return ($116 = ($113 = ($110 = $f(top - h), $112 = $f(($111 = $f(0.30000001192092896 - Math.abs($f(slot - $110))), (($111 > 0) ? $111 : 0)) / 0.30000001192092896), $f(((slot < $110) ? slot : $110) - $f($f($f($112 * $112) * 0.30000001192092896) * 0.25))), $115 = $f(($114 = $f(0.3499999940395355 - Math.abs($f($113 - bore))), (($114 > 0) ? $114 : 0)) / 0.3499999940395355), $f((($113 > bore) ? $113 : bore) + $f($f($f($115 * $115) * 0.3499999940395355) * 0.25))), $118 = $f(($117 = $f(0.30000001192092896 - Math.abs($f($116 - floor))), (($117 > 0) ? $117 : 0)) / 0.30000001192092896), $f((($116 < floor) ? $116 : floor) - $f($f($f($118 * $118) * 0.30000001192092896) * 0.25)));
}
return ($121 = ($120 = $f(($119 = $f(0.30000001192092896 - Math.abs($f(slot - floor))), (($119 > 0) ? $119 : 0)) / 0.30000001192092896), $f(((slot < floor) ? slot : floor) - $f($f($f($120 * $120) * 0.30000001192092896) * 0.25))), $122 = $f($f(high - h) + worn), $124 = $f(($123 = $f(0.699999988079071 - Math.abs($f($121 - $122))), (($123 > 0) ? $123 : 0)) / 0.699999988079071), $f((($121 < $122) ? $121 : $122) - $f($f($f($124 * $124) * 0.699999988079071) * 0.25)));
}
}
}
class PassageWalker {
  constructor() { this.body = null; this.came = false; this.holdAt = []; this.holdOf = []; this.next = 0; this.pitch = 0; this.rock = null; this.sought = 0; this.way = []; this.yaw = 0; }
  Asks(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { let asks = ($1 = new BodyAsks(), ($1.yaw = this.yaw), ($1.pitch = this.pitch), $1);
if ((this.next >= this.way.length)) { return asks;
}if (((this.next > 0) && ($at(this.holdAt, (this.next - 1 | 0)) !== 0))) { return this.Climbs(asks.$copy(), $at(this.holdAt, (this.next - 1 | 0)), dt);
}$2 = this.body.at, $3 = (this.body.swims ? 0.30000001192092896 : 0);
let mine$x = $f($2.x + $f(0 * $3)), mine$y = $f($2.y + $f(1 * $3)), mine$z = $f($2.z + $f(0 * $3));
{ while ((((((this.next + 1 | 0) < this.way.length) && ($at(this.holdAt, this.next) === 0)) && (($4 = $at(this.way, this.next), $5 = $4.x, $6 = $4.y, $7 = $4.z, $f(Math.sqrt($f($f($f($5 - mine$x) * $f($5 - mine$x)) + $f($f($7 - mine$z) * $f($7 - mine$z)))))) < $f((this.body.swims ? 0.800000011920929 : 0.6000000238418579) + 0.30000001192092896))))) { (this.next = (this.next + 1 | 0));
}}
$8 = $at(this.way, this.next);
let to$x = $f($8.x - mine$x), to$y = $f($8.y - mine$y), to$z = $f($8.z - mine$z);
if (((($9 = $at(this.way, this.next), $10 = $9.x, $11 = $9.y, $12 = $9.z, $f(Math.sqrt($f($f($f($10 - mine$x) * $f($10 - mine$x)) + $f($f($12 - mine$z) * $f($12 - mine$z)))))) < 0.30000001192092896) || (($at(this.holdAt, this.next) !== 0) && (($13 = $at(this.way, this.next), $14 = $13.x, $15 = $13.y, $16 = $13.z, $f(Math.sqrt($f($f($f($14 - mine$x) * $f($14 - mine$x)) + $f($f($16 - mine$z) * $f($16 - mine$z)))))) < 0.550000011920929)))) { (this.next = (this.next + 1 | 0));
return asks;
}
let flat = $f(Math.sqrt($f($f(to$x * to$x) + $f(to$z * to$z))));
let want = $f(Math.atan2(to$x, to$z));
let off = $f(($17 = $f($f(want - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($17 - $f($f(Math.floor($f($17 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(this.yaw = $f(this.yaw + Mathf_Clamp_Single_Single_Single(off, $f((-2.200000047683716) * dt), $f(2.200000047683716 * dt))));
let tilt = (this.body.swims ? $f(Math.atan2(to$y, flat)) : 0);
(this.pitch = $f(this.pitch + Mathf_Clamp_Single_Single_Single($f(tilt - this.pitch), $f((-1.2000000476837158) * dt), $f(1.2000000476837158 * dt))));
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(asks.ahead = ((Math.abs(off) < 0.8999999761581421) ? 1 : 0.15000000596046448));
return asks;
}
}
  Climbs(asks, up, dt) { asks = $copy(asks); let $1, $2, $3, $4, $5, $6, $7, $8; { let hold = $at(this.holdOf, (this.next - 1 | 0));
$1 = ((up > 0) ? hold.under.$copy() : hold.over.$copy());
let start$x = $1.x, start$y = $1.y, start$z = $1.z;
if (((((!this.came && (this.body.holds == null)) && (Math.abs($f(this.body.at.y - start$y)) < 0.800000011920929)) && (($2 = this.body.at, $3 = $2.x, $4 = $2.y, $5 = $2.z, $f(Math.sqrt($f($f($f(start$x - $3) * $f(start$x - $3)) + $f($f(start$z - $5) * $f(start$z - $5)))))) > 0.25)) && (this.sought < 2.5))) { (this.sought = $f(this.sought + dt));
return ($6 = this.body.at, this.Towards$(asks.$copy(), $f(start$x - $6.x), $f(start$y - $6.y), $f(start$z - $6.z), dt));
}
(this.came = true);
let want = $f(Math.atan2((-hold.outward.x), (-hold.outward.z)));
let off = $f(($7 = $f($f(want - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($7 - $f($f(Math.floor($f($7 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(this.yaw = $f(this.yaw + Mathf_Clamp_Single_Single_Single(off, $f((-2) * dt), $f(2 * dt))));
(this.pitch = $f(this.pitch + Mathf_Clamp_Single_Single_Single($f(((up > 0) ? 0.800000011920929 : (-0.8500000238418579)) - this.pitch), $f((-1.399999976158142) * dt), $f(1.399999976158142 * dt))));
(asks.left = ((this.body.holds != null) || (Math.abs(off) < 0.6000000238418579)));
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(asks.ahead = ((up > 0) ? ((this.pitch > (-0.30000001192092896)) ? 1 : 0) : ((this.pitch < (-0.5)) ? 1 : 0)));
$8 = ((up > 0) ? hold.over.$copy() : hold.under.$copy());
let to$x = $8.x, to$y = $8.y, to$z = $8.z;
if (((this.body.holds == null) && (Math.abs($f(this.body.at.y - to$y)) < 0.800000011920929))) { (asks.left = (this.came = false));
(this.sought = 0);
(this.next = (this.next + 1 | 0));
}
return asks.$copy();
}
}
  get Done() { { return (this.next >= this.way.length);
}
}
  $new(rock, body) { { (this.rock = rock);
(this.body = body);
}
return this; }
  Through(name, back) { let $1, $2, $3, $4, $5, $6; { let hold = this.rock.net.HoldNamed(name);
if ((hold != null)) { if (hold.fromAbove) { (back = !back);
}($1 = (back ? hold.over.$copy() : hold.under.$copy()), this.To_Vector3$($1.x, $1.y, $1.z));
$put(this.holdAt, (this.holdAt.length - 1 | 0), (back ? (-1) : 1));
$put(this.holdOf, (this.holdOf.length - 1 | 0), hold);
($2 = (back ? hold.under.$copy() : hold.over.$copy()), this.To_Vector3$($2.x, $2.y, $2.z));
return this;
}
let passage = this.rock.net.Named(name);
if ((passage == null)) { for (let hall of this.rock.net.halls) { { if ((hall.name === name)) { ($3 = hall.at, this.To_Vector3$($f($3.x + $f(0 * 0.5)), $f($3.y + $f(1 * 0.5)), $f($3.z + $f(0 * 0.5))));
}}}
return this;
}
let points = passage.points;
{ let i = 0;
for (; (i < points.length); (i = (i + 1 | 0))) { ($4 = $at(points, (back ? ((points.length - 1 | 0) - i | 0) : i)).at, $6 = ($5 = $f($at(points, (back ? ((points.length - 1 | 0) - i | 0) : i)).high * 0.4000000059604645), (($5 < 0.800000011920929) ? $5 : 0.800000011920929)), this.To_Vector3$($f($4.x + $f(0 * $6)), $f($4.y + $f(1 * $6)), $f($4.z + $f(0 * $6))));
}}
return this;
}
}
  To_Vector3(at) { return this.To_Vector3$(at.x, at.y, at.z); }
  To_Vector3$(at$x, at$y, at$z) { { this.way.push(new Vector3(at$x, at$y, at$z));
this.holdAt.push(0);
this.holdOf.push(null);
return this;
}
}
  To_Single_Single_Single(x, y, z) { { return this.To_Vector3$(x, y, z);
}
}
  Towards(asks, to, dt) { return this.Towards$(asks, to.x, to.y, to.z, dt); }
  Towards$(asks, to$x, to$y, to$z, dt) { let $1; { let off = $f(($1 = $f($f($f(Math.atan2(to$x, to$z)) - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(this.yaw = $f(this.yaw + Mathf_Clamp_Single_Single_Single(off, $f((-2.200000047683716) * dt), $f(2.200000047683716 * dt))));
(asks.yaw = this.yaw);
(asks.ahead = ((Math.abs(off) < 0.6000000238418579) ? 0.800000011920929 : 0));
return asks.$copy();
}
}
}
class RiverCrew {
  constructor() { this.beat = 0; this.body = null; this.does = 0; this.fell = false; this.high = 1.7200000286102295; this.hold = new Vector3(); this.lamp = null; this.left = 0; this.on = new Vector3(); this.onLine = false; this.paddleFree = true; this.pitch = 0; this.polesFree = true; this.raft = null; this.reached = 0; this.right = 0; this.rock = null; this.roof = 9; this.ropeFree = true; this.taken = 0; this.tip = new Vector3(); this.wasLeft = false; this.wasRight = false; this.where = 0; this.yaw = 0; }
  Aboard(dt, asks, pressedLeft, pressedRight) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26; { ((this.where === 0) ? ($4 = this.raft, $5 = this.on.x, $6 = this.on.z, $7 = $f(Math.sin($4.yaw)), $8 = $f(Math.cos($4.yaw)), $1 = $f($f($4.at.x + $f($8 * $5)) + $f($7 * $6)), $2 = $f($f($f($4.at.y + 0.03999999910593033) - $f($4.dip * $6)) + $f($4.lean * $5)), $3 = $f($f($4.at.z - $f($7 * $5)) + $f($8 * $6))) : ($9 = this.body.at, $1 = $9.x, $2 = $9.y, $3 = $9.z));
let feet$x = $1, feet$y = $2, feet$z = $3;
(this.roof = this.Up$(feet$x, feet$y, feet$z));
let wants = Mathf_Clamp_Single_Single_Single($f(this.roof - 0.07999999821186066), 0.41999998688697815, 1.7200000286102295);
(this.high = ($10 = this.high, $11 = $f(dt * ((wants < this.high) ? 2.799999952316284 : 0.8999999761581421)), ((Math.abs($f(wants - $10)) <= $11) ? wants : $f($10 + $f((($f(wants - $10) >= 0) ? 1 : (-1)) * $11)))));
if ((this.high > $f(this.roof - 0.029999999329447746))) { (this.high = ($12 = $f(this.roof - 0.029999999329447746), ((0.30000001192092896 > $12) ? 0.30000001192092896 : $12)));
}if ((this.high < 1)) { this.Lays(2);
this.Lays(3);
}
if (pressedLeft) { this.Presses(true);
}if (pressedRight) { this.Presses(false);
}let using_ = this.Uses(dt, asks);
if (!using_) { this.Walks(dt, asks);
}((this.where === 0) ? ($16 = this.raft, $17 = this.on.x, $18 = this.on.z, $19 = $f(Math.sin($16.yaw)), $20 = $f(Math.cos($16.yaw)), $13 = $f($f($16.at.x + $f($20 * $17)) + $f($19 * $18)), $14 = $f($f($f($16.at.y + 0.03999999910593033) - $f($16.dip * $18)) + $f($16.lean * $17)), $15 = $f($f($16.at.z - $f($19 * $17)) + $f($20 * $18))) : ($21 = this.body.at, $13 = $21.x, $14 = $21.y, $15 = $21.z)), $22 = this.body.at, $22.x = $13, $22.y = $14, $22.z = $15;
$25 = ($23 = this.body.at, $24 = this.body.lastAir, $24.x = $23.x, $24.y = $23.y, $24.z = $23.z, $24), $26 = this.body.lastStood, $26.x = $25.x, $26.y = $25.y, $26.z = $25.z;
}
}
  Ashore(asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let s = $f(Math.sin(this.yaw));
let c = $f(Math.cos(this.yaw));
let wx = $f($f(s * asks.ahead) + $f(c * asks.side));
let wz = $f($f(c * asks.ahead) - $f(s * asks.side));
let m = ($1 = $f(Math.sqrt($f($f(wx * wx) + $f(wz * wz)))), (($1 > 0.0010000000474974513) ? $1 : 0.0010000000474974513));
((this.where === 0) ? ($5 = this.raft, $6 = this.on.x, $7 = this.on.z, $8 = $f(Math.sin($5.yaw)), $9 = $f(Math.cos($5.yaw)), $2 = $f($f($5.at.x + $f($9 * $6)) + $f($8 * $7)), $3 = $f($f($f($5.at.y + 0.03999999910593033) - $f($5.dip * $7)) + $f($5.lean * $6)), $4 = $f($f($5.at.z - $f($8 * $6)) + $f($9 * $7))) : ($10 = this.body.at, $2 = $10.x, $3 = $10.y, $4 = $10.z));
let feet$x = $2, feet$y = $3, feet$z = $4;
{ let far = 0.3499999940395355;
for (; (far < 1.149999976158142); (far = $f(far + 0.20000000298023224))) { let x = $f(feet$x + $f($f(wx / m) * far));
let z = $f(feet$z + $f($f(wz / m) * far));
{ let y = $f(feet$y + 0.75);
for (; (y > $f(feet$y - 0.75)); (y = $f(y - 0.05000000074505806))) { if ((this.rock.Air(x, y, z) > 0.029999999329447746)) { continue;
}if ((((y > $f(feet$y + 0.699999988079071)) || (this.rock.Air(x, $f(y + 0.8999999761581421), z) < 0.25)) || (this.rock.Air(x, $f(y + 0.5), z) < 0.23999999463558197))) { break;
}this.Leaves$(1, x, $f(y + 0.03999999910593033), z);
return true;
}
}
}
}
if (!asks.jump) { return false;
}let into$x = $f(feet$x + $f($f(wx / m) * 0.8999999761581421)), into$y = $f(this.raft.at.y - 0.550000011920929), into$z = $f(feet$z + $f($f(wz / m) * 0.8999999761581421));
if ((this.rock.Air(into$x, into$y, into$z) < 0.30000001192092896)) { return false;
}this.Leaves$(2, into$x, into$y, into$z);
return true;
}
}
  Aside(at, far) { return this.Aside$(at.x, at.y, at.z, far); }
  Aside$(at$x, at$y, at$z, far) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { ((this.where === 0) ? (((this.where === 0) ? ($7 = this.raft, $8 = this.on.x, $9 = this.on.z, $10 = $f(Math.sin($7.yaw)), $11 = $f(Math.cos($7.yaw)), $4 = $f($f($7.at.x + $f($11 * $8)) + $f($10 * $9)), $5 = $f($f($f($7.at.y + 0.03999999910593033) - $f($7.dip * $9)) + $f($7.lean * $8)), $6 = $f($f($7.at.z - $f($10 * $8)) + $f($11 * $9))) : ($12 = this.body.at, $4 = $12.x, $5 = $12.y, $6 = $12.z)), $13 = $f(this.high - 0.11999999731779099), $1 = $f($4 + $f(0 * $13)), $2 = $f($5 + $f(1 * $13)), $3 = $f($6 + $f(0 * $13))) : ($1 = this.body.at.x, $2 = ($14 = this.body, $f($f($14.at.y + $14.high) - 0.11999999731779099)), $3 = this.body.at.z));
let way$x = $f(at$x - $1), way$y = $f(at$y - $2), way$z = $f(at$z - $3);
(far.v = $f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))));
return ((far.v < 0.0010000000474974513) ? 1 : $f($f($f($f(way$x * $f($f(Math.sin(this.yaw)) * $f(Math.cos(this.pitch)))) + $f(way$y * $f(Math.sin(this.pitch)))) + $f(way$z * $f($f(Math.cos(this.yaw)) * $f(Math.cos(this.pitch))))) / far.v));
}
}
  Away(dt, asks, pressedLeft, pressedRight) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { (this.body.torch = ((this.left === 1) || (this.right === 1)));
if (pressedLeft) { this.Presses(true);
}if (pressedRight) { this.Presses(false);
}if ((((this.left === 4) || (this.right === 4)) && (((this.left === 4) && asks.left) || ((this.right === 4) && asks.right)))) { this.Hauls(dt);
}this.body.Step(dt, asks);
(this.where = (this.body.swims ? 2 : 1));
(this.high = this.body.high);
if (this.body.swims) { this.raft.run.Current$(this.body.at.x, this.body.at.y, this.body.at.z), $1 = $r[0], $2 = $r[1];
let water$x = $1, water$y = $2;
$3 = this.body.at;
let to$x = $f($3.x + $f(water$x * dt)), to$y = $f($3.y + $f(0 * dt)), to$z = $f($3.z + $f(water$y * dt));
if ((this.rock.Air(to$x, $f(to$y + 0.30000001192092896), to$z) > 0.27000001072883606)) { $4 = this.body.at, $4.x = to$x, $4.y = to$y, $4.z = to$z;
}}
if ((this.raft.half || (this.raft.falls > 0))) { return;
}$5 = this.raft, $6 = this.body.at, $7 = $f(Math.sin($5.yaw)), $8 = $f(Math.cos($5.yaw)), $9 = $f($6.x - $5.at.x), $10 = $f($6.z - $5.at.z), $11 = $f($f($8 * $9) - $f($7 * $10)), $12 = $f($f($7 * $9) + $f($8 * $10));
let mine$x = $11, mine$y = $f($f($f($6.y - $5.at.y) + $f($5.dip * $12)) - $f($5.lean * $11)), mine$z = $12;
let past = ($13 = $f(Math.abs(mine$x) - 1.2000000476837158), $14 = $f(Math.abs(mine$z) - 2), (($13 > $14) ? $13 : $14));
let turn = $f(this.yaw - this.raft.yaw);
let wx = $f($f($f(Math.sin(turn)) * asks.ahead) + $f($f(Math.cos(turn)) * asks.side));
let wz = $f($f($f(Math.cos(turn)) * asks.ahead) - $f($f(Math.sin(turn)) * asks.side));
if ((((past > (this.body.swims ? 0.75 : 0.550000011920929)) || (Math.abs(mine$y) > 1.100000023841858)) || ($f($f(wx * mine$x) + $f(wz * mine$z)) > (-0.20000000298023224)))) { return;
}(this.where = 0);
(this.body.swims = false);
$15 = Mathf_Clamp_Single_Single_Single(mine$x, (-0.949999988079071), 0.949999988079071), $16 = Mathf_Clamp_Single_Single_Single(mine$z, (-1.7000000476837158), 1.7000000476837158), $17 = this.on, $17.x = $15, $17.y = 0, $17.z = $16;
(this.high = ($18 = this.body.high, (($18 < 1) ? $18 : 1)));
}
}
  get Eye() { this.Eye$(); return new Vector3($r[0], $r[1], $r[2]); }
  Eye$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { ((this.where === 0) ? (((this.where === 0) ? ($7 = this.raft, $8 = this.on.x, $9 = this.on.z, $10 = $f(Math.sin($7.yaw)), $11 = $f(Math.cos($7.yaw)), $4 = $f($f($7.at.x + $f($11 * $8)) + $f($10 * $9)), $5 = $f($f($f($7.at.y + 0.03999999910593033) - $f($7.dip * $9)) + $f($7.lean * $8)), $6 = $f($f($7.at.z - $f($10 * $8)) + $f($11 * $9))) : ($12 = this.body.at, $4 = $12.x, $5 = $12.y, $6 = $12.z)), $13 = $f(this.high - 0.11999999731779099), $1 = $f($4 + $f(0 * $13)), $2 = $f($5 + $f(1 * $13)), $3 = $f($6 + $f(0 * $13))) : ($1 = this.body.at.x, $2 = ($14 = this.body, $f($f($14.at.y + $14.high) - 0.11999999731779099)), $3 = this.body.at.z)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  get Feet() { this.Feet$(); return new Vector3($r[0], $r[1], $r[2]); }
  Feet$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { ((this.where === 0) ? ($4 = this.raft, $5 = this.on.x, $6 = this.on.z, $7 = $f(Math.sin($4.yaw)), $8 = $f(Math.cos($4.yaw)), $1 = $f($f($4.at.x + $f($8 * $5)) + $f($7 * $6)), $2 = $f($f($f($4.at.y + 0.03999999910593033) - $f($4.dip * $6)) + $f($4.lean * $5)), $3 = $f($f($4.at.z - $f($7 * $5)) + $f($8 * $6))) : ($9 = this.body.at, $1 = $9.x, $2 = $9.y, $3 = $9.z)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  Hands(asks, feet, free) { return this.Hands$(asks, feet.x, feet.y, feet.z, free); }
  Hands$(asks, feet$x, feet$y, feet$z, free) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46; { let line, along; ((this.where === 0) ? (((this.where === 0) ? ($7 = this.raft, $8 = this.on.x, $9 = this.on.z, $10 = $f(Math.sin($7.yaw)), $11 = $f(Math.cos($7.yaw)), $4 = $f($f($7.at.x + $f($11 * $8)) + $f($10 * $9)), $5 = $f($f($f($7.at.y + 0.03999999910593033) - $f($7.dip * $9)) + $f($7.lean * $8)), $6 = $f($f($7.at.z - $f($10 * $8)) + $f($11 * $9))) : ($12 = this.body.at, $4 = $12.x, $5 = $12.y, $6 = $12.z)), $13 = $f(this.high - 0.11999999731779099), $1 = $f($4 + $f(0 * $13)), $2 = $f($5 + $f(1 * $13)), $3 = $f($6 + $f(0 * $13))) : ($1 = this.body.at.x, $2 = ($14 = this.body, $f($f($14.at.y + $14.high) - 0.11999999731779099)), $3 = this.body.at.z));
let shoulder$x = $f($1 - $f(0 * 0.11999999731779099)), shoulder$y = $f($2 - $f(1 * 0.11999999731779099)), shoulder$z = $f($3 - $f(0 * 0.11999999731779099));
if (($17 = this.OnTheLine(new Vector3(shoulder$x, shoulder$y, shoulder$z), ($15 = { v: null }), ($16 = { v: null })), (line = $15.v), (along = $16.v), $17)) { (this.does = 6);
(this.onLine = true);
$18 = this.hold, $18.x = line.x, $18.y = line.y, $18.z = line.z;
RiverCrew_Toward$(this.yaw, asks, false), $19 = $r[0], $20 = $r[1];
let way$x = $19, way$y = $20;
let pull = $f($f(way$x * along.x) + $f(way$y * along.y));
$21 = this.raft;
let mine$x = $f($21.vel.x + $f($21.spin * $f(feet$z - $21.at.z))), mine$y = $f($21.vel.y - $f($21.spin * $f(feet$x - $21.at.x)));
$22 = $f(pull * 0.75);
let wants$x = $f(along.x * $22), wants$y = $f(along.y * $22);
let force$x = $f($f($f(wants$x - mine$x) * 2600) + $f($f(line.x - shoulder$x) * 420)), force$y = $f($f($f(wants$y - mine$y) * 2600) + $f($f(line.z - shoulder$z) * 420));
let m = $f(Math.sqrt($f($f(force$x * force$x) + $f(force$y * force$y))));
let most = $f(560 + $f(190 * $f(free)));
(((m > most) ? ($25 = $f(most / m), $23 = $f(force$x * $25), $24 = $f(force$y * $25)) : ($23 = force$x, $24 = force$y)), this.raft.Push$($23, $24, feet$x, feet$y, feet$z));
return true;
}
if (((this.roof < $f($f(this.high + 1.0499999523162842) - 0.20000000298023224)) && (this.high < 1.25))) { (this.does = 4);
$26 = $f(feet$x + $f($f(Math.sin(this.yaw)) * 0.25)), $27 = $f(feet$y + this.roof), $28 = $f(feet$z + $f($f(Math.cos(this.yaw)) * 0.25)), $29 = this.hold, $29.x = $26, $29.y = $27, $29.z = $28;
this.raft.Press($f(free));
($30 = this.raft, RiverCrew_Toward$(this.yaw, asks, false), $31 = $r[0], $32 = $r[1], $33 = $f($f(85 * $f(0.5 + $f(0.5 * $f(free)))) * $f(0.30000001192092896 + $f(0.5 - $f(0.5 * $f(Math.cos($f($f(this.beat * 3.1415927410125732) * 2))))))), $34 = $f($31 * $33), $35 = $f($32 * $33), $30.Push$($34, $35, feet$x, feet$y, feet$z));
return true;
}
{ let far = 0.20000000298023224;
for (; (far < 1.0499999523162842); (far = $f(far + 0.05000000074505806))) { let p$x = $f(shoulder$x + $f($f($f(Math.sin(this.yaw)) * $f(Math.cos(this.pitch))) * far)), p$y = $f(shoulder$y + $f($f(Math.sin(this.pitch)) * far)), p$z = $f(shoulder$z + $f($f($f(Math.cos(this.yaw)) * $f(Math.cos(this.pitch))) * far));
if ((this.rock.Air(p$x, p$y, p$z) > 0.019999999552965164)) { continue;
}if (((asks.ahead > 0) && (p$y > $f(feet$y + 0.8999999761581421)))) { return false;
}$36 = this.rock, $37 = $f($36.Air($f(p$x + 0.07999999821186066), p$y, p$z) - $36.Air($f(p$x - 0.07999999821186066), p$y, p$z)), $38 = $f($36.Air(p$x, $f(p$y + 0.07999999821186066), p$z) - $36.Air(p$x, $f(p$y - 0.07999999821186066), p$z)), $39 = $f($36.Air(p$x, p$y, $f(p$z + 0.07999999821186066)) - $36.Air(p$x, p$y, $f(p$z - 0.07999999821186066))), $40 = $f(Math.sqrt($f($f($f($37 * $37) + $f($38 * $38)) + $f($39 * $39)))), (($40 > 9.999999974752427E-07) ? ($41 = $f($37 / $40), $42 = $f($38 / $40), $43 = $f($39 / $40)) : ($41 = 0, $42 = 1, $43 = 0));
let n$x = $41, n$y = $42, n$z = $43;
let flat = ($44 = $f(Math.sqrt($f($f(n$x * n$x) + $f(n$z * n$z)))), (($44 > 0.20000000298023224) ? $44 : 0.20000000298023224));
(this.does = 5);
$45 = this.hold, $45.x = p$x, $45.y = p$y, $45.z = p$z;
($46 = $f(free), this.raft.Push$($f($f($f(n$x / flat) * 230) * $46), $f($f($f(n$z / flat) * 230) * $46), feet$x, feet$y, feet$z));
return true;
}
}
return false;
}
}
  Hangs() { { if ((this.left === 1)) { (this.left = 0);
}if ((this.right === 1)) { (this.right = 0);
}(this.lamp.holder = null);
(this.lamp.hangs = true);
(this.reached = 1);
}
}
  Has(what) { { return ((this.left === what) || (this.right === what));
}
}
  Hauls(dt) { let $1, $2, $3, $4; { $1 = this.raft, $2 = $f(Math.sin($1.yaw)), $3 = $f(Math.cos($1.yaw));
let bow$x = $f($f($1.at.x + $f($3 * 0)) + $f($2 * (-1.7799999713897705))), bow$y = $f($f($f($1.at.y + 0.30000001192092896) - $f($1.dip * (-1.7799999713897705))) + $f($1.lean * 0)), bow$z = $f($f($1.at.z - $f($2 * 0)) + $f($3 * (-1.7799999713897705)));
$4 = this.body.at;
let to$x = $f($4.x - bow$x), to$y = $f($4.y - bow$y), to$z = $f($4.z - bow$z);
let far = $f(Math.sqrt($f($f(to$x * to$x) + $f(to$z * to$z))));
if (((far < 0.6000000238418579) || (far > 9))) { return;
}(this.does = 9);
this.raft.Push$($f($f(to$x / far) * 230), $f($f(to$z / far) * 230), bow$x, bow$y, bow$z);
}
}
  LampAt() { this.LampAt$(); return new Vector3($r[0], $r[1], $r[2]); }
  LampAt$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { if ((this.lamp.holder == null)) { this.lamp.On$(this.raft), $1 = $r[0], $2 = $r[1], $3 = $r[2], $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}let h = this.lamp.holder;
let side = ((h.left === 1) ? (-0.30000001192092896) : 0.30000001192092896);
let c = $f(Math.cos(h.yaw));
let s = $f(Math.sin(h.yaw));
let up = ((h.high > 1.2000000476837158) ? 0.019999999552965164 : (-0.05999999865889549));
((h.where === 0) ? (((h.where === 0) ? ($10 = h.raft, $11 = h.on.x, $12 = h.on.z, $13 = $f(Math.sin($10.yaw)), $14 = $f(Math.cos($10.yaw)), $7 = $f($f($10.at.x + $f($14 * $11)) + $f($13 * $12)), $8 = $f($f($f($10.at.y + 0.03999999910593033) - $f($10.dip * $12)) + $f($10.lean * $11)), $9 = $f($f($10.at.z - $f($13 * $11)) + $f($14 * $12))) : ($15 = h.body.at, $7 = $15.x, $8 = $15.y, $9 = $15.z)), $16 = $f(h.high - 0.11999999731779099), $4 = $f($7 + $f(0 * $16)), $5 = $f($8 + $f(1 * $16)), $6 = $f($9 + $f(0 * $16))) : ($4 = h.body.at.x, $5 = ($17 = h.body, $f($f($17.at.y + $17.high) - 0.11999999731779099)), $6 = h.body.at.z)), $r[0] = $f($4 + $f($f(side * c) + $f(0.41999998688697815 * s))), $r[1] = $f($5 + up), $r[2] = $f($6 + $f($f(0.41999998688697815 * c) - $f(side * s)));
return;
}
}
  Lays(what) { let $1, $2, $3; { if (!((this.left === what) || (this.right === what))) { return;
}if ((this.left === what)) { (this.left = 0);
}if ((this.right === what)) { (this.right = 0);
}if ((what === 2)) { (this.polesFree = true);
}if ((what === 3)) { (this.paddleFree = true);
}if ((what === 4)) { (this.ropeFree = true);
}if (((what !== 1) || (this.lamp.holder !== this))) { return;
}(this.lamp.holder = null);
(this.lamp.hangs = false);
$1 = Mathf_Clamp_Single_Single_Single($f(this.on.x + 0.30000001192092896), (-0.800000011920929), 0.800000011920929), $2 = Mathf_Clamp_Single_Single_Single($f(this.on.z + 0.3499999940395355), (-1.600000023841858), 1.600000023841858), $3 = this.lamp.lies, $3.x = $1, $3.y = 0, $3.z = $2;
}
}
  Leaves(to, at) { return this.Leaves$(to, at.x, at.y, at.z); }
  Leaves$(to, at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7; { (this.where = to);
$4 = ($2 = ($1 = this.body.lastAir, $1.x = at$x, $1.y = at$y, $1.z = at$z, $1), $3 = this.body.lastStood, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z, $3), $5 = this.body.at, $5.x = $4.x, $5.y = $4.y, $5.z = $4.z;
$6 = this.body.vel, $6.x = 0, $6.y = 0, $6.z = 0;
(this.body.high = ((to === 2) ? 0.6000000238418579 : ($7 = this.high, (($7 < 1.2000000476837158) ? $7 : 1.2000000476837158))));
(this.body.swims = (to === 2));
(this.body.holds = null);
(this.body.breath = 32);
this.Lays(2);
this.Lays(3);
if (((to === 2) && (this.lamp.holder === this))) { (this.lamp.lit = false);
}}
}
  get Looks() { this.Looks$(); return new Vector3($r[0], $r[1], $r[2]); }
  Looks$() { { $r[0] = $f($f(Math.sin(this.yaw)) * $f(Math.cos(this.pitch))), $r[1] = $f(Math.sin(this.pitch)), $r[2] = $f($f(Math.cos(this.yaw)) * $f(Math.cos(this.pitch)));
return;
}
}
  OnTheLine(shoulder, at, along) { return this.OnTheLine$(shoulder.x, shoulder.y, shoulder.z, at, along); }
  OnTheLine$(shoulder$x, shoulder$y, shoulder$z, at, along) { let $1, $2, $3, $4; { let a$x = BlackRiver_LineFrom.x, a$y = BlackRiver_LineFrom.y, a$z = BlackRiver_LineFrom.z;
let way$x = $f(BlackRiver_LineTo.x - a$x), way$y = $f(BlackRiver_LineTo.y - a$y), way$z = $f(BlackRiver_LineTo.z - a$z);
let t = Mathf_Clamp01($f($f($f($f($f(shoulder$x - a$x) * way$x) + $f($f(shoulder$y - a$y) * way$y)) + $f($f(shoulder$z - a$z) * way$z)) / $f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z))));
let flat = $f(Math.sqrt($f($f(way$x * way$x) + $f(way$z * way$z))));
(at.v = new Vector3($f(a$x + $f(way$x * t)), $f(a$y + $f(way$y * t)), $f(a$z + $f(way$z * t))));
(along.v = new Vector2($f(way$x / flat), $f(way$z / flat)));
return (($1 = at.v, $2 = $f($1.x - shoulder$x), $3 = $f($1.y - shoulder$y), $4 = $f($1.z - shoulder$z), $f(Math.sqrt($f($f($f($2 * $2) + $f($3 * $3)) + $f($4 * $4))))) < (((this.beat > 0) && this.onLine) ? 2.700000047683716 : 1.75));
}
}
  Poles(asks, feet) { return this.Poles$(asks, feet.x, feet.y, feet.z); }
  Poles$(asks, feet$x, feet$y, feet$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29; { ((this.where === 0) ? (((this.where === 0) ? ($7 = this.raft, $8 = this.on.x, $9 = this.on.z, $10 = $f(Math.sin($7.yaw)), $11 = $f(Math.cos($7.yaw)), $4 = $f($f($7.at.x + $f($11 * $8)) + $f($10 * $9)), $5 = $f($f($f($7.at.y + 0.03999999910593033) - $f($7.dip * $9)) + $f($7.lean * $8)), $6 = $f($f($7.at.z - $f($10 * $8)) + $f($11 * $9))) : ($12 = this.body.at, $4 = $12.x, $5 = $12.y, $6 = $12.z)), $13 = $f(this.high - 0.11999999731779099), $1 = $f($4 + $f(0 * $13)), $2 = $f($5 + $f(1 * $13)), $3 = $f($6 + $f(0 * $13))) : ($1 = this.body.at.x, $2 = ($14 = this.body, $f($f($14.at.y + $14.high) - 0.11999999731779099)), $3 = this.body.at.z));
let from$x = $f($1 - $f(0 * 0.3499999940395355)), from$y = $f($2 - $f(1 * 0.3499999940395355)), from$z = $f($3 - $f(0 * 0.3499999940395355));
let looks$x = $f($f(Math.sin(this.yaw)) * $f(Math.cos(this.pitch))), looks$y = $f(Math.sin(this.pitch)), looks$z = $f($f(Math.cos(this.yaw)) * $f(Math.cos(this.pitch)));
let down = ((looks$y < (-0.10000000149011612)) ? looks$y : (-0.10000000149011612));
{ let far = 0.6000000238418579;
for (; (far < 4.199999809265137); (far = $f(far + 0.10000000149011612))) { let p$x = $f(from$x + $f(looks$x * far)), p$y = $f(from$y + $f(looks$y * far)), p$z = $f(from$z + $f(looks$z * far));
if ((this.rock.Air(p$x, p$y, p$z) > 0.019999999552965164)) { continue;
}$15 = this.rock, $16 = $f($15.Air($f(p$x + 0.07999999821186066), p$y, p$z) - $15.Air($f(p$x - 0.07999999821186066), p$y, p$z)), $17 = $f($15.Air(p$x, $f(p$y + 0.07999999821186066), p$z) - $15.Air(p$x, $f(p$y - 0.07999999821186066), p$z)), $18 = $f($15.Air(p$x, p$y, $f(p$z + 0.07999999821186066)) - $15.Air(p$x, p$y, $f(p$z - 0.07999999821186066))), $19 = $f(Math.sqrt($f($f($f($16 * $16) + $f($17 * $17)) + $f($18 * $18)))), (($19 > 9.999999974752427E-07) ? ($20 = $f($16 / $19), $21 = $f($17 / $19), $22 = $f($18 / $19)) : ($20 = 0, $21 = 1, $22 = 0));
let n$x = $20, n$y = $21, n$z = $22;
let flat = $f(Math.sqrt($f($f(n$x * n$x) + $f(n$z * n$z))));
if ((flat < 0.550000011920929)) { break;
}$23 = this.tip, $23.x = p$x, $23.y = p$y, $23.z = p$z;
(this.does = 2);
($24 = $f(312.5 * $f(0.3499999940395355 + $f(0.6499999761581421 * $f(0.5 - $f(0.5 * $f(Math.cos($f($f(this.beat * 3.1415927410125732) * 2)))))))), this.raft.Push$($f($f(n$x / flat) * $24), $f($f(n$z / flat) * $24), feet$x, feet$y, feet$z));
return true;
}
}
let s = $f(Math.sin(this.yaw));
let c = $f(Math.cos(this.yaw));
RiverCrew_Toward$(this.yaw, asks, true), $25 = $r[0], $26 = $r[1];
let way$x = $25, way$y = $26;
{ let depth = 0.20000000298023224;
for (; (depth < 3.1499998569488525); (depth = $f(depth + 0.10000000149011612))) { let p$x = $f($f(feet$x + $f(1.350000023841858 * c)) - $f(way$x * 0.5)), p$y = $f(feet$y - depth), p$z = $f($f(feet$z - $f(1.350000023841858 * s)) - $f(way$y * 0.5));
if ((this.rock.Air(p$x, p$y, p$z) > 0.019999999552965164)) { continue;
}$27 = this.tip, $27.x = p$x, $27.y = p$y, $27.z = p$z;
(this.does = 1);
($28 = $f($f(500 * $f(0.5 - $f(0.5 * $f(Math.cos($f($f(this.beat * 3.1415927410125732) * 2)))))) * 0.800000011920929), this.raft.Push$($f(way$x * $28), $f(way$y * $28), feet$x, feet$y, feet$z));
this.raft.Turn($f(Math.atan2(way$x, way$y)), 364);
return true;
}
}
$29 = this.tip, $29.x = $f(from$x + $f($f(s * 0.800000011920929) + $f(c * 0.699999988079071))), $29.y = $f(from$y + (-3.1499998569488525)), $29.z = $f(from$z + $f($f(c * 0.800000011920929) - $f(s * 0.699999988079071)));
(this.does = 9);
return true;
}
}
  Presses(leftHand) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32; { let other; let held = (leftHand ? this.left : this.right);
if ((held === 0)) { if ((this.raft.tied && this.SeesHorn(($1 = { v: null })))) { (this.raft.tied = false);
(this.reached = 1);
return;
}
let sees = ((this.where === 2) ? 0 : this.Sees());
if ((sees === 0)) { return;
}(this.reached = 1);
(this.taken = (this.taken + 1 | 0));
if (((sees === 2) || (sees === 3))) { if (((this.left === 1) || (this.right === 1))) { this.Hangs();
}this.Lays(1);
this.Lays(4);
this.Lays(2);
this.Lays(3);
(this.left = (this.right = sees));
if ((sees === 2)) { (this.polesFree = false);
} else { (this.paddleFree = false);
}return;
}
if (leftHand) { (this.left = sees);
} else { (this.right = sees);
}if ((sees === 4)) { (this.ropeFree = false);
}if ((sees === 1)) { (this.lamp.holder = this);
}return;
}
if ((held === 4)) { let horn; if (($3 = this.SeesHorn(($2 = { v: null })), (horn = $2.v), $3)) { (this.raft.tied = true);
$4 = this.raft.horn, $4.x = horn.x, $4.y = horn.y, $4.z = horn.z;
this.Lays(4);
(this.reached = 1);
}
 else { if (((this.pitch < (-0.800000011920929)) && (this.where === 0))) { this.Lays(4);
}}return;
}
if ((this.where !== 0)) { return;
}if ((held === 1)) { let far; let hook = ($9 = this.Aside(($5 = this.raft, $6 = $f(Math.sin($5.yaw)), $7 = $f(Math.cos($5.yaw)), new Vector3($f($f($5.at.x + $f($7 * 0.949999988079071)) + $f($6 * 1.75)), $f($f($f($5.at.y + 0.44999998807907104) - $f($5.dip * 1.75)) + $f($5.lean * 0.949999988079071)), $f($f($5.at.z - $f($6 * 0.949999988079071)) + $f($7 * 1.75)))), ($8 = { v: null })), (far = $8.v), $9);
if (((hook > 0.9200000166893005) && (far < 2.5))) { this.Hangs();
} else { if (((this.pitch < (-0.800000011920929)) && !this.SeesTheEmber())) { this.Lays(1);
}}return;
}
if ((($10 = this.Sees(), ((other = $10), true)) && (((other === 2) || (other === 3)) || (other === 1)))) { this.Lays(held);
(this.left = (this.right = 0));
this.Presses(leftHand);
}
 else { let x; if ((((this.pitch < (-1)) && ($11 = ($12 = this.raft, ((this.where === 0) ? (((this.where === 0) ? ($19 = this.raft, $20 = this.on.x, $21 = this.on.z, $22 = $f(Math.sin($19.yaw)), $23 = $f(Math.cos($19.yaw)), $16 = $f($f($19.at.x + $f($23 * $20)) + $f($22 * $21)), $17 = $f($f($f($19.at.y + 0.03999999910593033) - $f($19.dip * $21)) + $f($19.lean * $20)), $18 = $f($f($19.at.z - $f($22 * $20)) + $f($23 * $21))) : ($24 = this.body.at, $16 = $24.x, $17 = $24.y, $18 = $24.z)), $25 = $f(this.high - 0.11999999731779099), $13 = $f($16 + $f(0 * $25)), $14 = $f($17 + $f(1 * $25)), $15 = $f($18 + $f(0 * $25))) : ($13 = this.body.at.x, $14 = ($26 = this.body, $f($f($26.at.y + $26.high) - 0.11999999731779099)), $15 = this.body.at.z)), $27 = $f(Math.sin($12.yaw)), $28 = $f(Math.cos($12.yaw)), $29 = $f($f($13 + $f($f($f(Math.sin(this.yaw)) * $f(Math.cos(this.pitch))) * 1.7000000476837158)) - $12.at.x), $30 = $f($f($15 + $f($f($f(Math.cos(this.yaw)) * $f(Math.cos(this.pitch))) * 1.7000000476837158)) - $12.at.z), $31 = $f($f($28 * $29) - $f($27 * $30)), $32 = $f($f($27 * $29) + $f($28 * $30)), $31), ((x = $11), true))) && (Math.abs(x) < 1.2000000476837158))) { this.Lays(held);
}}
}
}
  get Pulse() { { return $f(0.5 - $f(0.5 * $f(Math.cos($f($f(this.beat * 3.1415927410125732) * 2)))));
}
}
  $new(raft, lamp, on) { let $1, $2, $3, $4, $5; { (this.raft = raft);
(this.lamp = lamp);
$1 = this.on, $1.x = on.x, $1.y = on.y, $1.z = on.z;
(this.rock = raft.rock);
(this.body = new PassageBody().$new(this.rock, ($2 = on.x, $3 = on.z, $4 = $f(Math.sin(raft.yaw)), $5 = $f(Math.cos(raft.yaw)), new Vector3($f($f(raft.at.x + $f($5 * $2)) + $f($4 * $3)), $f($f($f(raft.at.y + 0.03999999910593033) - $f(raft.dip * $3)) + $f(raft.lean * $2)), $f($f(raft.at.z - $f($4 * $2)) + $f($5 * $3))))));
}
return this; }
  Seen(lies, near, best) { return this.Seen$(lies.x, lies.y, lies.z, near, best); }
  Seen$(lies$x, lies$y, lies$z, near, best) { let $1, $2, $3, $4, $5; { let far; let faces = ($5 = this.Aside(($1 = this.raft, $2 = $f(Math.sin($1.yaw)), $3 = $f(Math.cos($1.yaw)), new Vector3($f($f($1.at.x + $f($3 * lies$x)) + $f($2 * lies$z)), $f($f($f($1.at.y + lies$y) - $f($1.dip * lies$z)) + $f($1.lean * lies$x)), $f($f($1.at.z - $f($2 * lies$x)) + $f($3 * lies$z)))), ($4 = { v: null })), (far = $4.v), $5);
if ((((far > near) || (faces < 0.8999999761581421)) || (faces <= best.v))) { return false;
}(best.v = faces);
return true;
}
}
  Sees() { let $1, $2, $3, $4, $5; { let far; let best = 0;
let sees = 0;
if (this.raft.half) { return sees;
}{ let z = (-1.5);
for (; (z < 1.600000023841858); (z = $f(z + 0.5))) { if ((this.polesFree && this.Seen(new Vector3(RiverCrew_PoleLies.x, RiverCrew_PoleLies.y, z), 2.299999952316284, { get v() { return best; }, set v($q) { (best = $q); } }))) { (sees = 2);
}}}
{ let z = (-1.2000000476837158);
for (; (z < 0.30000001192092896); (z = $f(z + 0.5))) { if ((this.paddleFree && this.Seen(new Vector3(RiverCrew_PaddleLies.x, RiverCrew_PaddleLies.y, z), 2.299999952316284, { get v() { return best; }, set v($q) { (best = $q); } }))) { (sees = 3);
}}}
if ((this.ropeFree && this.Seen(RiverCrew_RopeLies.$copy(), 2.299999952316284, { get v() { return best; }, set v($q) { (best = $q); } }))) { (sees = 4);
}if (((this.lamp.holder != null) || this.lamp.lost)) { return sees;
}let faces = ($5 = this.Aside((this.lamp.On$(this.raft), $1 = $r[0], $2 = $r[1], $3 = $r[2], new Vector3($1, $2, $3)), ($4 = { v: null })), (far = $4.v), $5);
return ((((far < 2.5) && (faces > 0.8999999761581421)) && (faces >= $f(best - 0.019999999552965164))) ? 1 : sees);
}
}
  SeesHorn(horn) { let $1, $2; { (horn.v = new Vector3(0, 0, 0));
for (let landing of BlackRiver_Landings) { { let far; let faces = ($2 = this.Aside(landing.horn.$copy(), ($1 = { v: null })), (far = $1.v), $2);
if (((far > 4.199999809265137) || ((faces < 0.8199999928474426) && (far > 1.2999999523162842)))) { continue;
}(horn.v = landing.horn.$copy());
return true;
}
}
return false;
}
}
  SeesTheEmber() { let $1, $2, $3, $4, $5, $6, $7; { let far; return ((($7 = this.Aside(($1 = this.raft, $2 = RiverCrew_EmberStands.x, $3 = RiverCrew_EmberStands.z, $4 = $f(Math.sin($1.yaw)), $5 = $f(Math.cos($1.yaw)), new Vector3($f($f($1.at.x + $f($5 * $2)) + $f($4 * $3)), $f($f($f($1.at.y + RiverCrew_EmberStands.y) - $f($1.dip * $3)) + $f($1.lean * $2)), $f($f($1.at.z - $f($4 * $2)) + $f($5 * $3)))), ($6 = { v: null })), (far = $6.v), $7) > 0.8999999761581421) && (far < 2.299999952316284));
}
}
  Spray() { let $1, $2, $3, $4, $5; { let here; if ((!this.lamp.lit || ((this.lamp.holder != null) && (this.lamp.holder !== this)))) { return;
}this.LampAt$(), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
if ((((((this.raft.whiteHere > 0.4000000059604645) && ($5 = this.raft.run.At(at$x, this.raft.at.y, at$z, ($4 = { v: null })), (here = $4.v), $5)) && ($at(this.raft.run.arms, here.passage).name === "the race")) && (here.along > 55)) && (at$y < $f(this.raft.at.y + 1.149999976158142)))) { (this.lamp.lit = false);
}let water = this.rock.WaterAt(at$x, at$y, at$z);
if (((water > (-999)) && (at$y < water))) { (this.lamp.lit = false);
}}
}
  Step(dt, asks) { let $1; { (this.yaw = asks.yaw);
(this.pitch = asks.pitch);
(this.does = 0);
(this.reached = ($1 = $f(this.reached - $f(dt * 2)), ((0 > $1) ? 0 : $1)));
let pressedLeft = (asks.left && !this.wasLeft);
let pressedRight = (asks.right && !this.wasRight);
(this.wasLeft = asks.left);
(this.wasRight = asks.right);
if ((this.raft.over && !this.fell)) { this.Thrown();
}if ((this.where === 0)) { this.Aboard(dt, asks, pressedLeft, pressedRight);
} else { this.Away(dt, asks, pressedLeft, pressedRight);
}if (((this.does === 0) || (this.does === 9))) { (this.beat = 0);
} else { (this.beat = $f(this.beat + $f(dt / 1.7000000476837158)));
}this.Spray();
}
}
  Thrown() { let $1, $2, $3, $4, $5, $6; { (this.fell = true);
(this.left = (this.right = 0));
if ((this.lamp.holder === this)) { (this.lamp.holder = null);
}(this.lamp.lit = false);
(this.lamp.lost = true);
if ((this.where !== 0)) { return;
}(this.where = 2);
$4 = ($2 = ($1 = this.body.lastStood, $1.x = $f(this.raft.at.x - 1.399999976158142), $1.y = $f(this.raft.at.y - 1.600000023841858), $1.z = $f(this.raft.at.z + 1.600000023841858), $1), $3 = this.body.lastAir, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z, $3), $5 = this.body.at, $5.x = $4.x, $5.y = $4.y, $5.z = $4.z;
(this.body.swims = true);
(this.body.high = 0.6000000238418579);
$6 = this.body.vel, $6.x = 0, $6.y = 0, $6.z = 0;
}
}
  Up(feet) { return this.Up$(feet.x, feet.y, feet.z); }
  Up$(feet$x, feet$y, feet$z) { let $1; { let up = 0.11999999731779099;
{ while (((up < 2.619999885559082))) { let air = this.rock.Air(feet$x, $f(feet$y + up), feet$z);
if ((air < 0.012000000104308128)) { return up;
}(up = $f(up + ($1 = $f(air * 0.699999988079071), (($1 > 0.019999999552965164) ? $1 : 0.019999999552965164))));
}
}
return up;
}
}
  Uses(dt, asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23; { let to; let uses = (asks.left || asks.right);
(this.onLine = !!(this.onLine & uses));
(this.lamp.blown = (((((this.lamp.holder === this) && !this.lamp.lit) && uses) && this.SeesTheEmber()) ? $f(this.lamp.blown + dt) : 0));
if (!uses) { return false;
}if ((this.lamp.blown > 0)) { (this.does = 8);
if ((this.lamp.blown > 1.600000023841858)) { (this.lamp.lit = true);
}return true;
}
((this.where === 0) ? ($4 = this.raft, $5 = this.on.x, $6 = this.on.z, $7 = $f(Math.sin($4.yaw)), $8 = $f(Math.cos($4.yaw)), $1 = $f($f($4.at.x + $f($8 * $5)) + $f($7 * $6)), $2 = $f($f($f($4.at.y + 0.03999999910593033) - $f($4.dip * $6)) + $f($4.lean * $5)), $3 = $f($f($4.at.z - $f($7 * $5)) + $f($8 * $6))) : ($9 = this.body.at, $1 = $9.x, $2 = $9.y, $3 = $9.z));
let feet$x = $1, feet$y = $2, feet$z = $3;
if (((this.left === 2) || (this.right === 2))) { return this.Poles$(asks, feet$x, feet$y, feet$z);
}if (((this.left === 3) || (this.right === 3))) { (this.does = 3);
RiverCrew_Toward$(this.yaw, asks, true), $10 = $r[0], $11 = $r[1];
let way$x = $10, way$y = $11;
$12 = $f(feet$x + $f($f($f(Math.sin(this.yaw)) * 0.699999988079071) + $f($f(Math.cos(this.yaw)) * 0.6000000238418579))), $13 = $f(feet$y + 0), $14 = $f(feet$z + $f($f($f(Math.cos(this.yaw)) * 0.699999988079071) - $f($f(Math.sin(this.yaw)) * 0.6000000238418579))), $15 = this.tip, $15.x = $12, $15.y = $13, $15.z = $14;
($16 = $f(210 * $f(0.5 - $f(0.5 * $f(Math.cos($f($f(this.beat * 3.1415927410125732) * 2)))))), this.raft.Push$($f(way$x * $16), $f(way$y * $16), feet$x, feet$y, feet$z));
this.raft.Turn($f(Math.atan2(way$x, way$y)), 260);
return true;
}
let free = (((asks.left && (this.left === 0)) ? 1 : 0) + ((asks.right && (this.right === 0)) ? 1 : 0) | 0);
if ((free === 0)) { return false;
}if (((((this.raft.mast > 0) && !this.raft.mastBroken) && (($23 = this.Aside(($17 = this.raft, $18 = RiverCrew_MastStands.x, $19 = RiverCrew_MastStands.z, $20 = $f(Math.sin($17.yaw)), $21 = $f(Math.cos($17.yaw)), new Vector3($f($f($17.at.x + $f($21 * $18)) + $f($20 * $19)), $f($f($f($17.at.y + 1.100000023841858) - $f($17.dip * $19)) + $f($17.lean * $18)), $f($f($17.at.z - $f($20 * $18)) + $f($21 * $19)))), ($22 = { v: null })), (to = $22.v), $23) > 0.800000011920929)) && (to < 2))) { (this.does = 7);
this.raft.Lower(dt, $f($f(free) * 0.5));
return true;
}
return this.Hands$(asks, feet$x, feet$y, feet$z, free);
}
}
  Walks(dt, asks) { let $1, $2, $3, $4, $5; { let m = $f(Math.sqrt($f($f(asks.ahead * asks.ahead) + $f(asks.side * asks.side))));
if ((m < 0.05000000074505806)) { return;
}let speed = $f($f(1.149999976158142 * ($1 = Mathf_Clamp01($f($f(this.high - 0.5) / 1.100000023841858)), $f(0.30000001192092896 + $f($f(1 - 0.30000001192092896) * Mathf_Clamp01($1))))) / ((1 > m) ? 1 : m));
let turn = $f(this.yaw - this.raft.yaw);
let s = $f(Math.sin(turn));
let c = $f(Math.cos(turn));
$2 = this.on;
let to$x = $f($2.x + $f($f($f($f(s * asks.ahead) + $f(c * asks.side)) * speed) * dt)), to$y = $f($2.y + 0), to$z = $f($2.z + $f($f($f($f(c * asks.ahead) - $f(s * asks.side)) * speed) * dt));
let out_ = ((Math.abs(to$x) > 1.0500000715255737) || (Math.abs(to$z) > 1.850000023841858));
if ((out_ && this.Ashore(asks))) { return;
}$3 = Mathf_Clamp_Single_Single_Single(to$x, (-1.0500000715255737), 1.0500000715255737), $4 = Mathf_Clamp_Single_Single_Single(to$z, (-1.850000023841858), 1.850000023841858), $5 = this.on, $5.x = $3, $5.y = 0, $5.z = $4;
}
}
}
class RiverDanger {
  constructor() { this.at = 0; this.name = null; this.way = null; }
}
class RiverLamp {
  constructor() { this.blown = 0; this.hangs = true; this.holder = null; this.lies = new Vector3(); this.lit = true; this.lost = false; }
  On(raft) { this.On$(raft); return new Vector3($r[0], $r[1], $r[2]); }
  On$(raft) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { (this.hangs ? ($4 = $f(Math.sin(raft.yaw)), $5 = $f(Math.cos(raft.yaw)), $1 = $f($f(raft.at.x + $f($5 * 0.949999988079071)) + $f($4 * 1.75)), $2 = $f($f($f(raft.at.y + 0.36000001430511475) - $f(raft.dip * 1.75)) + $f(raft.lean * 0.949999988079071)), $3 = $f($f(raft.at.z - $f($4 * 0.949999988079071)) + $f($5 * 1.75))) : ($6 = this.lies.x, $7 = this.lies.z, $8 = $f(Math.sin(raft.yaw)), $9 = $f(Math.cos(raft.yaw)), $1 = $f($f(raft.at.x + $f($9 * $6)) + $f($8 * $7)), $2 = $f($f($f(raft.at.y + 0.17000000178813934) - $f(raft.dip * $7)) + $f(raft.lean * $6)), $3 = $f($f(raft.at.z - $f($8 * $6)) + $f($9 * $7)))), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
}
class RiverLanding {
  constructor() { this.at = new Vector3(); this.horn = new Vector3(); this.name = null; }
}
class RiverPilot {
  constructor() { this.ahead = 6; this.crew = null; this.eases = 1; this.ends = false; this.leg = 0; this.pitch = 0; this.taps = 0; this.through = null; this.waits = 0; this.yaw = 0; }
  Asks(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130, $131, $132, $133, $134, $135, $136, $137, $138, $139, $140, $141, $142, $143, $144, $145, $146, $147, $148, $149, $150, $151, $152, $153, $154, $155, $156, $157, $158, $159, $160, $161, $162, $163, $164, $165, $166, $167, $168, $169, $170, $171, $172, $173, $174, $175, $176, $177, $178, $179, $180, $181, $182, $183, $184, $185, $186, $187, $188, $189, $190, $191, $192, $193, $194, $195, $196, $197, $198, $199, $200, $201, $202, $203, $204, $205, $206, $207, $208, $209, $210, $211, $212, $213, $214, $215, $216, $217, $218, $219, $220, $221, $222, $223, $224, $225, $226, $227, $228, $229, $230, $231, $232, $233, $234, $235, $236, $237, $238, $239, $240, $241, $242, $243, $244, $245, $246, $247, $248, $249, $250, $251, $252, $253, $254, $255, $256, $257, $258, $259, $260, $261, $262, $263, $264, $265, $266, $267; { let here; let raft = this.crew.raft;
let asks = ($1 = new BodyAsks(), ($1.yaw = this.yaw), ($1.pitch = this.pitch), $1);
if (((raft.falls > 0) || (this.crew.where !== 0))) { return asks;
}this.Next$(this.ahead), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let next$x = $2, next$y = $3, next$z = $4;
if (((raft.mast > 0) && !raft.mastBroken)) { $5 = $f(Math.sin(raft.yaw)), $6 = $f(Math.cos(raft.yaw));
let p$x = $f($f(raft.at.x + $f($6 * 0)) + $f($5 * 1.399999976158142)), p$y = $f($f($f(raft.at.y + 1.2000000476837158) - $f(raft.dip * 1.399999976158142)) + $f(raft.lean * 0)), p$z = $f($f(raft.at.z - $f($5 * 0)) + $f($6 * 1.399999976158142));
this.Turns($f(Math.atan2($f(p$x - ($7 = this.crew, (($7.where === 0) ? ((($7.where === 0) ? ($14 = $7.raft, $15 = $7.on.x, $16 = $7.on.z, $17 = $f(Math.sin($14.yaw)), $18 = $f(Math.cos($14.yaw)), $11 = $f($f($14.at.x + $f($18 * $15)) + $f($17 * $16)), $12 = $f($f($f($14.at.y + 0.03999999910593033) - $f($14.dip * $16)) + $f($14.lean * $15)), $13 = $f($f($14.at.z - $f($17 * $15)) + $f($18 * $16))) : ($19 = $7.body.at, $11 = $19.x, $12 = $19.y, $13 = $19.z)), $20 = $f($7.high - 0.11999999731779099), $8 = $f($11 + $f(0 * $20)), $9 = $f($12 + $f(1 * $20)), $10 = $f($13 + $f(0 * $20))) : ($8 = $7.body.at.x, $9 = ($21 = $7.body, $f($f($21.at.y + $21.high) - 0.11999999731779099)), $10 = $7.body.at.z)), $8)), $f(p$z - ($22 = this.crew, (($22.where === 0) ? ((($22.where === 0) ? ($29 = $22.raft, $30 = $22.on.x, $31 = $22.on.z, $32 = $f(Math.sin($29.yaw)), $33 = $f(Math.cos($29.yaw)), $26 = $f($f($29.at.x + $f($33 * $30)) + $f($32 * $31)), $27 = $f($f($f($29.at.y + 0.03999999910593033) - $f($29.dip * $31)) + $f($29.lean * $30)), $28 = $f($f($29.at.z - $f($32 * $30)) + $f($33 * $31))) : ($34 = $22.body.at, $26 = $34.x, $27 = $34.y, $28 = $34.z)), $35 = $f($22.high - 0.11999999731779099), $23 = $f($26 + $f(0 * $35)), $24 = $f($27 + $f(1 * $35)), $25 = $f($28 + $f(0 * $35))) : ($23 = $22.body.at.x, $24 = ($36 = $22.body, $f($f($36.at.y + $36.high) - 0.11999999731779099)), $25 = $22.body.at.z)), $25)))), ($37 = this.crew, (($37.where === 0) ? ((($37.where === 0) ? ($44 = $37.raft, $45 = $37.on.x, $46 = $37.on.z, $47 = $f(Math.sin($44.yaw)), $48 = $f(Math.cos($44.yaw)), $41 = $f($f($44.at.x + $f($48 * $45)) + $f($47 * $46)), $42 = $f($f($f($44.at.y + 0.03999999910593033) - $f($44.dip * $46)) + $f($44.lean * $45)), $43 = $f($f($44.at.z - $f($47 * $45)) + $f($48 * $46))) : ($49 = $37.body.at, $41 = $49.x, $42 = $49.y, $43 = $49.z)), $50 = $f($37.high - 0.11999999731779099), $38 = $f($41 + $f(0 * $50)), $39 = $f($42 + $f(1 * $50)), $40 = $f($43 + $f(0 * $50))) : ($38 = $37.body.at.x, $39 = ($51 = $37.body, $f($f($51.at.y + $51.high) - 0.11999999731779099)), $40 = $37.body.at.z)), $52 = $f(p$x - $38), $53 = $f(p$y - $39), $54 = $f(p$z - $40), $f(Math.atan2($53, $f(Math.sqrt($f($f($52 * $52) + $f($54 * $54))))))), dt, 1.600000023841858);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
$55 = this.crew, (($55.where === 0) ? ((($55.where === 0) ? ($62 = $55.raft, $63 = $55.on.x, $64 = $55.on.z, $65 = $f(Math.sin($62.yaw)), $66 = $f(Math.cos($62.yaw)), $59 = $f($f($62.at.x + $f($66 * $63)) + $f($65 * $64)), $60 = $f($f($f($62.at.y + 0.03999999910593033) - $f($62.dip * $64)) + $f($62.lean * $63)), $61 = $f($f($62.at.z - $f($65 * $63)) + $f($66 * $64))) : ($67 = $55.body.at, $59 = $67.x, $60 = $67.y, $61 = $67.z)), $68 = $f($55.high - 0.11999999731779099), $56 = $f($59 + $f(0 * $68)), $57 = $f($60 + $f(1 * $68)), $58 = $f($61 + $f(0 * $68))) : ($56 = $55.body.at.x, $57 = ($69 = $55.body, $f($f($69.at.y + $69.high) - 0.11999999731779099)), $58 = $55.body.at.z));
let way$x = $f(p$x - $56), way$y = $f(p$y - $57), way$z = $f(p$z - $58);
if (($f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))) > 1.5)) { (asks.ahead = 0.800000011920929);
} else { (asks.left = (asks.right = (($70 = $f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))), (($70 > 9.999999747378752E-06) ? ($71 = $f(way$x / $70), $72 = $f(way$y / $70), $73 = $f(way$z / $70)) : ($71 = 0, $72 = 0, $73 = 0)), $74 = this.crew, $f($f($f($71 * $f($f(Math.sin($74.yaw)) * $f(Math.cos($74.pitch)))) + $f($72 * $f(Math.sin($74.pitch)))) + $f($73 * $f($f(Math.cos($74.yaw)) * $f(Math.cos($74.pitch)))))) > 0.8500000238418579)));
}return asks;
}
if (((!this.crew.lamp.lit && !this.crew.lamp.lost) && (raft.whiteHere < 0.10000000149011612))) { (this.waits = $f(this.waits + dt));
if ((this.waits < 3)) { return asks;
}if ((this.crew.lamp.holder !== this.crew)) { return ((this.crew.lamp.hangs ? ($75 = 0.949999988079071, $76 = 0.36000001430511475, $77 = 1.75) : ($75 = this.crew.lamp.lies.x, $76 = 0.17000000178813934, $77 = this.crew.lamp.lies.z)), this.Takes$(asks.$copy(), $75, $76, $77, dt));
}$78 = RiverCrew_EmberStands.x, $79 = RiverCrew_EmberStands.z, $80 = $f(Math.sin(raft.yaw)), $81 = $f(Math.cos(raft.yaw));
let ember$x = $f($f(raft.at.x + $f($81 * $78)) + $f($80 * $79)), ember$y = $f($f($f(raft.at.y + RiverCrew_EmberStands.y) - $f(raft.dip * $79)) + $f(raft.lean * $78)), ember$z = $f($f(raft.at.z - $f($80 * $78)) + $f($81 * $79));
this.Turns($f(Math.atan2($f(ember$x - ($82 = this.crew, (($82.where === 0) ? ((($82.where === 0) ? ($89 = $82.raft, $90 = $82.on.x, $91 = $82.on.z, $92 = $f(Math.sin($89.yaw)), $93 = $f(Math.cos($89.yaw)), $86 = $f($f($89.at.x + $f($93 * $90)) + $f($92 * $91)), $87 = $f($f($f($89.at.y + 0.03999999910593033) - $f($89.dip * $91)) + $f($89.lean * $90)), $88 = $f($f($89.at.z - $f($92 * $90)) + $f($93 * $91))) : ($94 = $82.body.at, $86 = $94.x, $87 = $94.y, $88 = $94.z)), $95 = $f($82.high - 0.11999999731779099), $83 = $f($86 + $f(0 * $95)), $84 = $f($87 + $f(1 * $95)), $85 = $f($88 + $f(0 * $95))) : ($83 = $82.body.at.x, $84 = ($96 = $82.body, $f($f($96.at.y + $96.high) - 0.11999999731779099)), $85 = $82.body.at.z)), $83)), $f(ember$z - ($97 = this.crew, (($97.where === 0) ? ((($97.where === 0) ? ($104 = $97.raft, $105 = $97.on.x, $106 = $97.on.z, $107 = $f(Math.sin($104.yaw)), $108 = $f(Math.cos($104.yaw)), $101 = $f($f($104.at.x + $f($108 * $105)) + $f($107 * $106)), $102 = $f($f($f($104.at.y + 0.03999999910593033) - $f($104.dip * $106)) + $f($104.lean * $105)), $103 = $f($f($104.at.z - $f($107 * $105)) + $f($108 * $106))) : ($109 = $97.body.at, $101 = $109.x, $102 = $109.y, $103 = $109.z)), $110 = $f($97.high - 0.11999999731779099), $98 = $f($101 + $f(0 * $110)), $99 = $f($102 + $f(1 * $110)), $100 = $f($103 + $f(0 * $110))) : ($98 = $97.body.at.x, $99 = ($111 = $97.body, $f($f($111.at.y + $111.high) - 0.11999999731779099)), $100 = $97.body.at.z)), $100)))), ($112 = this.crew, (($112.where === 0) ? ((($112.where === 0) ? ($119 = $112.raft, $120 = $112.on.x, $121 = $112.on.z, $122 = $f(Math.sin($119.yaw)), $123 = $f(Math.cos($119.yaw)), $116 = $f($f($119.at.x + $f($123 * $120)) + $f($122 * $121)), $117 = $f($f($f($119.at.y + 0.03999999910593033) - $f($119.dip * $121)) + $f($119.lean * $120)), $118 = $f($f($119.at.z - $f($122 * $120)) + $f($123 * $121))) : ($124 = $112.body.at, $116 = $124.x, $117 = $124.y, $118 = $124.z)), $125 = $f($112.high - 0.11999999731779099), $113 = $f($116 + $f(0 * $125)), $114 = $f($117 + $f(1 * $125)), $115 = $f($118 + $f(0 * $125))) : ($113 = $112.body.at.x, $114 = ($126 = $112.body, $f($f($126.at.y + $126.high) - 0.11999999731779099)), $115 = $112.body.at.z)), $127 = $f(ember$x - $113), $128 = $f(ember$y - $114), $129 = $f(ember$z - $115), $f(Math.atan2($128, $f(Math.sqrt($f($f($127 * $127) + $f($129 * $129))))))), dt, 2);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
if ((($130 = this.crew, (($130.where === 0) ? ((($130.where === 0) ? ($137 = $130.raft, $138 = $130.on.x, $139 = $130.on.z, $140 = $f(Math.sin($137.yaw)), $141 = $f(Math.cos($137.yaw)), $134 = $f($f($137.at.x + $f($141 * $138)) + $f($140 * $139)), $135 = $f($f($f($137.at.y + 0.03999999910593033) - $f($137.dip * $139)) + $f($137.lean * $138)), $136 = $f($f($137.at.z - $f($140 * $138)) + $f($141 * $139))) : ($142 = $130.body.at, $134 = $142.x, $135 = $142.y, $136 = $142.z)), $143 = $f($130.high - 0.11999999731779099), $131 = $f($134 + $f(0 * $143)), $132 = $f($135 + $f(1 * $143)), $133 = $f($136 + $f(0 * $143))) : ($131 = $130.body.at.x, $132 = ($144 = $130.body, $f($f($144.at.y + $144.high) - 0.11999999731779099)), $133 = $130.body.at.z)), $145 = $f(ember$x - $131), $146 = $f(ember$y - $132), $147 = $f(ember$z - $133), $f(Math.sqrt($f($f($f($145 * $145) + $f($146 * $146)) + $f($147 * $147))))) > 1.7999999523162842)) { (asks.ahead = 0.699999988079071);
} else { (asks.left = (asks.right = true));
}return asks;
}
(this.waits = 0);
if ((this.crew.lamp.holder === this.crew)) { $148 = $f(Math.sin(raft.yaw)), $149 = $f(Math.cos(raft.yaw));
let hook$x = $f($f(raft.at.x + $f($149 * 0.949999988079071)) + $f($148 * 1.75)), hook$y = $f($f($f(raft.at.y + 0.44999998807907104) - $f(raft.dip * 1.75)) + $f(raft.lean * 0.949999988079071)), hook$z = $f($f(raft.at.z - $f($148 * 0.949999988079071)) + $f($149 * 1.75));
this.Turns($f(Math.atan2($f(hook$x - ($150 = this.crew, (($150.where === 0) ? ((($150.where === 0) ? ($157 = $150.raft, $158 = $150.on.x, $159 = $150.on.z, $160 = $f(Math.sin($157.yaw)), $161 = $f(Math.cos($157.yaw)), $154 = $f($f($157.at.x + $f($161 * $158)) + $f($160 * $159)), $155 = $f($f($f($157.at.y + 0.03999999910593033) - $f($157.dip * $159)) + $f($157.lean * $158)), $156 = $f($f($157.at.z - $f($160 * $158)) + $f($161 * $159))) : ($162 = $150.body.at, $154 = $162.x, $155 = $162.y, $156 = $162.z)), $163 = $f($150.high - 0.11999999731779099), $151 = $f($154 + $f(0 * $163)), $152 = $f($155 + $f(1 * $163)), $153 = $f($156 + $f(0 * $163))) : ($151 = $150.body.at.x, $152 = ($164 = $150.body, $f($f($164.at.y + $164.high) - 0.11999999731779099)), $153 = $150.body.at.z)), $151)), $f(hook$z - ($165 = this.crew, (($165.where === 0) ? ((($165.where === 0) ? ($172 = $165.raft, $173 = $165.on.x, $174 = $165.on.z, $175 = $f(Math.sin($172.yaw)), $176 = $f(Math.cos($172.yaw)), $169 = $f($f($172.at.x + $f($176 * $173)) + $f($175 * $174)), $170 = $f($f($f($172.at.y + 0.03999999910593033) - $f($172.dip * $174)) + $f($172.lean * $173)), $171 = $f($f($172.at.z - $f($175 * $173)) + $f($176 * $174))) : ($177 = $165.body.at, $169 = $177.x, $170 = $177.y, $171 = $177.z)), $178 = $f($165.high - 0.11999999731779099), $166 = $f($169 + $f(0 * $178)), $167 = $f($170 + $f(1 * $178)), $168 = $f($171 + $f(0 * $178))) : ($166 = $165.body.at.x, $167 = ($179 = $165.body, $f($f($179.at.y + $179.high) - 0.11999999731779099)), $168 = $165.body.at.z)), $168)))), ($180 = this.crew, (($180.where === 0) ? ((($180.where === 0) ? ($187 = $180.raft, $188 = $180.on.x, $189 = $180.on.z, $190 = $f(Math.sin($187.yaw)), $191 = $f(Math.cos($187.yaw)), $184 = $f($f($187.at.x + $f($191 * $188)) + $f($190 * $189)), $185 = $f($f($f($187.at.y + 0.03999999910593033) - $f($187.dip * $189)) + $f($187.lean * $188)), $186 = $f($f($187.at.z - $f($190 * $188)) + $f($191 * $189))) : ($192 = $180.body.at, $184 = $192.x, $185 = $192.y, $186 = $192.z)), $193 = $f($180.high - 0.11999999731779099), $181 = $f($184 + $f(0 * $193)), $182 = $f($185 + $f(1 * $193)), $183 = $f($186 + $f(0 * $193))) : ($181 = $180.body.at.x, $182 = ($194 = $180.body, $f($f($194.at.y + $194.high) - 0.11999999731779099)), $183 = $180.body.at.z)), $195 = $f(hook$x - $181), $196 = $f(hook$y - $182), $197 = $f(hook$z - $183), $f(Math.atan2($196, $f(Math.sqrt($f($f($195 * $195) + $f($197 * $197))))))), dt, 2);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(this.taps = $f(this.taps + dt));
(asks.left = (asks.right = ((($198 = this.crew, (($198.where === 0) ? ((($198.where === 0) ? ($205 = $198.raft, $206 = $198.on.x, $207 = $198.on.z, $208 = $f(Math.sin($205.yaw)), $209 = $f(Math.cos($205.yaw)), $202 = $f($f($205.at.x + $f($209 * $206)) + $f($208 * $207)), $203 = $f($f($f($205.at.y + 0.03999999910593033) - $f($205.dip * $207)) + $f($205.lean * $206)), $204 = $f($f($205.at.z - $f($208 * $206)) + $f($209 * $207))) : ($210 = $198.body.at, $202 = $210.x, $203 = $210.y, $204 = $210.z)), $211 = $f($198.high - 0.11999999731779099), $199 = $f($202 + $f(0 * $211)), $200 = $f($203 + $f(1 * $211)), $201 = $f($204 + $f(0 * $211))) : ($199 = $198.body.at.x, $200 = ($212 = $198.body, $f($f($212.at.y + $212.high) - 0.11999999731779099)), $201 = $198.body.at.z)), $213 = $f(hook$x - $199), $214 = $f(hook$y - $200), $215 = $f(hook$z - $201), $216 = $f(Math.sqrt($f($f($f($213 * $213) + $f($214 * $214)) + $f($215 * $215)))), (($216 > 9.999999747378752E-06) ? ($217 = $f($213 / $216), $218 = $f($214 / $216), $219 = $f($215 / $216)) : ($217 = 0, $218 = 0, $219 = 0)), $220 = this.crew, $f($f($f($217 * $f($f(Math.sin($220.yaw)) * $f(Math.cos($220.pitch)))) + $f($218 * $f(Math.sin($220.pitch)))) + $f($219 * $f($f(Math.cos($220.yaw)) * $f(Math.cos($220.pitch)))))) > 0.9800000190734863) && ($f(this.taps % 0.6000000238418579) > 0.30000001192092896))));
return asks;
}
if ((this.crew.high < 1.149999976158142)) { this.Turns($f(Math.atan2($f(next$x - ($221 = this.crew, (($221.where === 0) ? ((($221.where === 0) ? ($228 = $221.raft, $229 = $221.on.x, $230 = $221.on.z, $231 = $f(Math.sin($228.yaw)), $232 = $f(Math.cos($228.yaw)), $225 = $f($f($228.at.x + $f($232 * $229)) + $f($231 * $230)), $226 = $f($f($f($228.at.y + 0.03999999910593033) - $f($228.dip * $230)) + $f($228.lean * $229)), $227 = $f($f($228.at.z - $f($231 * $229)) + $f($232 * $230))) : ($233 = $221.body.at, $225 = $233.x, $226 = $233.y, $227 = $233.z)), $234 = $f($221.high - 0.11999999731779099), $222 = $f($225 + $f(0 * $234)), $223 = $f($226 + $f(1 * $234)), $224 = $f($227 + $f(0 * $234))) : ($222 = $221.body.at.x, $223 = ($235 = $221.body, $f($f($235.at.y + $235.high) - 0.11999999731779099)), $224 = $221.body.at.z)), $222)), $f(next$z - ($236 = this.crew, (($236.where === 0) ? ((($236.where === 0) ? ($243 = $236.raft, $244 = $236.on.x, $245 = $236.on.z, $246 = $f(Math.sin($243.yaw)), $247 = $f(Math.cos($243.yaw)), $240 = $f($f($243.at.x + $f($247 * $244)) + $f($246 * $245)), $241 = $f($f($f($243.at.y + 0.03999999910593033) - $f($243.dip * $245)) + $f($243.lean * $244)), $242 = $f($f($243.at.z - $f($246 * $244)) + $f($247 * $245))) : ($248 = $236.body.at, $240 = $248.x, $241 = $248.y, $242 = $248.z)), $249 = $f($236.high - 0.11999999731779099), $237 = $f($240 + $f(0 * $249)), $238 = $f($241 + $f(1 * $249)), $239 = $f($242 + $f(0 * $249))) : ($237 = $236.body.at.x, $238 = ($250 = $236.body, $f($f($250.at.y + $250.high) - 0.11999999731779099)), $239 = $236.body.at.z)), $239)))), ((this.crew.high < 0.800000011920929) ? 0.5 : 0.10000000149011612), dt, 1.2000000476837158);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(asks.ahead = 1);
(asks.left = (asks.right = true));
return asks;
}
($252 = raft.run.At(raft.at.x, raft.at.y, raft.at.z, ($251 = { v: null })), (here = $251.v), $252);
let shallow = ((here.deep < 2.299999952316284) || ((this.crew.does === 1) && (here.deep < 2.5999999046325684)));
if ((shallow && !($253 = this.crew, (($253.left === 2) || ($253.right === 2))))) { return ($254 = asks.$copy(), $255 = Mathf_Clamp_Single_Single_Single(this.crew.on.z, (-1), 1), this.Takes$($254, (-0.9800000190734863), 0.11999999731779099, $255, dt));
}if ((((!shallow && !($256 = this.crew, (($256.left === 3) || ($256.right === 3)))) && !($257 = this.crew, (($257.left === 2) || ($257.right === 2)))) || ((here.deep > 2.9000000953674316) && !($258 = this.crew, (($258.left === 3) || ($258.right === 3)))))) { return ($259 = asks.$copy(), $260 = Mathf_Clamp_Single_Single_Single(this.crew.on.z, (-1.100000023841858), 0), this.Takes$($259, 0.9800000190734863, 0.11999999731779099, $260, dt));
}new Vector2($f(next$x - raft.at.x), $f(next$z - raft.at.z)).normalized$(), $261 = $r[0], $262 = $r[1];
let to$x = $261, to$y = $262;
$263 = raft.vel, $264 = $263.x, $265 = $263.y, raft.run.Current$(raft.at.x, raft.at.y, raft.at.z), $266 = $r[0], $267 = $r[1];
let past$x = $f($264 - $266), past$y = $f($265 - $267);
let across = $f($f(raft.vel.x * to$y) - $f(raft.vel.y * to$x));
let wants$x = $f(to$x - $f($f(to$y * across) * 0.699999988079071)), wants$y = $f(to$y + $f($f(to$x * across) * 0.699999988079071));
this.Turns($f(Math.atan2(wants$x, wants$y)), (-0.10000000149011612), dt, 1.2999999523162842);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(asks.left = (asks.right = ((Math.abs(across) > 0.3499999940395355) || ($f($f(past$x * to$x) + $f(past$y * to$y)) < $f(0.75 * this.eases)))));
return asks;
}
}
  Next(on) { this.Next$(on); return new Vector3($r[0], $r[1], $r[2]); }
  Next$(on) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { let here; let run = this.crew.raft.run;
let k = ($1 = this.leg, $2 = (this.through.length - 1 | 0), (($1 < $2) ? $1 : $2));
let arm = run.ArmNamed($at(this.through, k));
($4 = run.On(arm, this.crew.raft.at.x, this.crew.raft.at.z, ($3 = { v: null })), (here = $3.v), $4);
{ while ((((this.leg < (this.through.length - 1 | 0)) && (here.along > $f($at($at(run.alongs, arm), ($at(run.alongs, arm).length - 1 | 0)) - 1.5))))) { (this.leg = (this.leg + 1 | 0));
(arm = run.ArmNamed($at(this.through, this.leg)));
($6 = run.On(arm, this.crew.raft.at.x, this.crew.raft.at.z, ($5 = { v: null })), (here = $5.v), $6);
}
}
(this.ends = ((this.leg === (this.through.length - 1 | 0)) && (here.along > $f($at($at(run.alongs, arm), ($at(run.alongs, arm).length - 1 | 0)) - 1.5))));
let left = $f(here.along + on);
(k = this.leg);
{ while ((((k < (this.through.length - 1 | 0)) && (left > $at($at(run.alongs, arm), ($at(run.alongs, arm).length - 1 | 0)))))) { (left = $f(left - $at($at(run.alongs, arm), ($at(run.alongs, arm).length - 1 | 0))));
(k = (k + 1 | 0));
(arm = run.ArmNamed($at(this.through, k)));
}
}
let points = $at(run.arms, arm).points;
{ let i = 1;
for (; (i < points.length); (i = (i + 1 | 0))) { $7 = $at(points, (i - 1 | 0)).at;
let a$x = $7.x, a$y = $7.y, a$z = $7.z;
$8 = $at(points, i).at;
let b$x = $8.x, b$y = $8.y, b$z = $8.z;
let m = $f(Math.sqrt($f($f($f(b$x - a$x) * $f(b$x - a$x)) + $f($f(b$z - a$z) * $f(b$z - a$z)))));
if (((left <= m) || (i === (points.length - 1 | 0)))) { $9 = Mathf_Clamp01($f(left / m)), $10 = Mathf_Clamp01($9), $11 = $f(a$x + $f($f(b$x - a$x) * $10)), $12 = $f(a$y + $f($f(b$y - a$y) * $10)), $13 = $f(a$z + $f($f(b$z - a$z) * $10)), $14 = $at(points, i).deep, $15 = $f(0 * $14), $16 = $f(1 * $14), $17 = $f(0 * $14), $r[0] = $f($11 + $15), $r[1] = $f($12 + $16), $r[2] = $f($13 + $17);
return;
}(left = $f(left - m));
}
}
$18 = this.crew.raft.at, $r[0] = $18.x, $r[1] = $18.y, $r[2] = $18.z;
return;
}
}
  PitchTo(p) { return this.PitchTo$(p.x, p.y, p.z); }
  PitchTo$(p$x, p$y, p$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { $1 = this.crew, (($1.where === 0) ? ((($1.where === 0) ? ($8 = $1.raft, $9 = $1.on.x, $10 = $1.on.z, $11 = $f(Math.sin($8.yaw)), $12 = $f(Math.cos($8.yaw)), $5 = $f($f($8.at.x + $f($12 * $9)) + $f($11 * $10)), $6 = $f($f($f($8.at.y + 0.03999999910593033) - $f($8.dip * $10)) + $f($8.lean * $9)), $7 = $f($f($8.at.z - $f($11 * $9)) + $f($12 * $10))) : ($13 = $1.body.at, $5 = $13.x, $6 = $13.y, $7 = $13.z)), $14 = $f($1.high - 0.11999999731779099), $2 = $f($5 + $f(0 * $14)), $3 = $f($6 + $f(1 * $14)), $4 = $f($7 + $f(0 * $14))) : ($2 = $1.body.at.x, $3 = ($15 = $1.body, $f($f($15.at.y + $15.high) - 0.11999999731779099)), $4 = $1.body.at.z));
let way$x = $f(p$x - $2), way$y = $f(p$y - $3), way$z = $f(p$z - $4);
return $f(Math.atan2(way$y, $f(Math.sqrt($f($f(way$x * way$x) + $f(way$z * way$z))))));
}
}
  $new(crew, through) { { (this.crew = crew);
(this.through = through);
(this.yaw = crew.raft.yaw);
}
return this; }
  Takes(asks, lies, dt) { return this.Takes$(asks, lies.x, lies.y, lies.z, dt); }
  Takes$(asks, lies$x, lies$y, lies$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71; { $1 = this.crew.raft, $2 = $f(Math.sin($1.yaw)), $3 = $f(Math.cos($1.yaw));
let p$x = $f($f($1.at.x + $f($3 * lies$x)) + $f($2 * lies$z)), p$y = $f($f($f($1.at.y + lies$y) - $f($1.dip * lies$z)) + $f($1.lean * lies$x)), p$z = $f($f($1.at.z - $f($2 * lies$x)) + $f($3 * lies$z));
this.Turns($f(Math.atan2($f(p$x - ($4 = this.crew, (($4.where === 0) ? ((($4.where === 0) ? ($11 = $4.raft, $12 = $4.on.x, $13 = $4.on.z, $14 = $f(Math.sin($11.yaw)), $15 = $f(Math.cos($11.yaw)), $8 = $f($f($11.at.x + $f($15 * $12)) + $f($14 * $13)), $9 = $f($f($f($11.at.y + 0.03999999910593033) - $f($11.dip * $13)) + $f($11.lean * $12)), $10 = $f($f($11.at.z - $f($14 * $12)) + $f($15 * $13))) : ($16 = $4.body.at, $8 = $16.x, $9 = $16.y, $10 = $16.z)), $17 = $f($4.high - 0.11999999731779099), $5 = $f($8 + $f(0 * $17)), $6 = $f($9 + $f(1 * $17)), $7 = $f($10 + $f(0 * $17))) : ($5 = $4.body.at.x, $6 = ($18 = $4.body, $f($f($18.at.y + $18.high) - 0.11999999731779099)), $7 = $4.body.at.z)), $5)), $f(p$z - ($19 = this.crew, (($19.where === 0) ? ((($19.where === 0) ? ($26 = $19.raft, $27 = $19.on.x, $28 = $19.on.z, $29 = $f(Math.sin($26.yaw)), $30 = $f(Math.cos($26.yaw)), $23 = $f($f($26.at.x + $f($30 * $27)) + $f($29 * $28)), $24 = $f($f($f($26.at.y + 0.03999999910593033) - $f($26.dip * $28)) + $f($26.lean * $27)), $25 = $f($f($26.at.z - $f($29 * $27)) + $f($30 * $28))) : ($31 = $19.body.at, $23 = $31.x, $24 = $31.y, $25 = $31.z)), $32 = $f($19.high - 0.11999999731779099), $20 = $f($23 + $f(0 * $32)), $21 = $f($24 + $f(1 * $32)), $22 = $f($25 + $f(0 * $32))) : ($20 = $19.body.at.x, $21 = ($33 = $19.body, $f($f($33.at.y + $33.high) - 0.11999999731779099)), $22 = $19.body.at.z)), $22)))), ($34 = this.crew, (($34.where === 0) ? ((($34.where === 0) ? ($41 = $34.raft, $42 = $34.on.x, $43 = $34.on.z, $44 = $f(Math.sin($41.yaw)), $45 = $f(Math.cos($41.yaw)), $38 = $f($f($41.at.x + $f($45 * $42)) + $f($44 * $43)), $39 = $f($f($f($41.at.y + 0.03999999910593033) - $f($41.dip * $43)) + $f($41.lean * $42)), $40 = $f($f($41.at.z - $f($44 * $42)) + $f($45 * $43))) : ($46 = $34.body.at, $38 = $46.x, $39 = $46.y, $40 = $46.z)), $47 = $f($34.high - 0.11999999731779099), $35 = $f($38 + $f(0 * $47)), $36 = $f($39 + $f(1 * $47)), $37 = $f($40 + $f(0 * $47))) : ($35 = $34.body.at.x, $36 = ($48 = $34.body, $f($f($48.at.y + $48.high) - 0.11999999731779099)), $37 = $34.body.at.z)), $49 = $f(p$x - $35), $50 = $f(p$y - $36), $51 = $f(p$z - $37), $f(Math.atan2($50, $f(Math.sqrt($f($f($49 * $49) + $f($51 * $51))))))), dt, 2.5999999046325684);
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
$52 = this.crew, (($52.where === 0) ? ((($52.where === 0) ? ($59 = $52.raft, $60 = $52.on.x, $61 = $52.on.z, $62 = $f(Math.sin($59.yaw)), $63 = $f(Math.cos($59.yaw)), $56 = $f($f($59.at.x + $f($63 * $60)) + $f($62 * $61)), $57 = $f($f($f($59.at.y + 0.03999999910593033) - $f($59.dip * $61)) + $f($59.lean * $60)), $58 = $f($f($59.at.z - $f($62 * $60)) + $f($63 * $61))) : ($64 = $52.body.at, $56 = $64.x, $57 = $64.y, $58 = $64.z)), $65 = $f($52.high - 0.11999999731779099), $53 = $f($56 + $f(0 * $65)), $54 = $f($57 + $f(1 * $65)), $55 = $f($58 + $f(0 * $65))) : ($53 = $52.body.at.x, $54 = ($66 = $52.body, $f($f($66.at.y + $66.high) - 0.11999999731779099)), $55 = $52.body.at.z));
let way$x = $f(p$x - $53), way$y = $f(p$y - $54), way$z = $f(p$z - $55);
(this.taps = $f(this.taps + dt));
if (((($67 = $f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))), (($67 > 9.999999747378752E-06) ? ($68 = $f(way$x / $67), $69 = $f(way$y / $67), $70 = $f(way$z / $67)) : ($68 = 0, $69 = 0, $70 = 0)), $71 = this.crew, $f($f($f($68 * $f($f(Math.sin($71.yaw)) * $f(Math.cos($71.pitch)))) + $f($69 * $f(Math.sin($71.pitch)))) + $f($70 * $f($f(Math.cos($71.yaw)) * $f(Math.cos($71.pitch)))))) > 0.9850000143051147) && ($f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))) < 2.200000047683716))) { (asks.right = ($f(this.taps % 0.6000000238418579) > 0.30000001192092896));
} else { if (($f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)))) > 1.899999976158142)) { (asks.ahead = 0.800000011920929);
}}return asks.$copy();
}
}
  Turns(toYaw, toPitch, dt, quick) { let $1; { let off = $f(($1 = $f($f(toYaw - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(this.yaw = $f(this.yaw + $f(Mathf_Clamp_Single_Single_Single($f(off * 2.4000000953674316), (-quick), quick) * dt)));
(this.pitch = $f(this.pitch + $f(Mathf_Clamp_Single_Single_Single($f($f(toPitch - this.pitch) * 2.4000000953674316), (-quick), quick) * dt)));
}
}
  YawTo(p) { return this.YawTo$(p.x, p.y, p.z); }
  YawTo$(p$x, p$y, p$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30; { return $f(Math.atan2($f(p$x - ($1 = this.crew, (($1.where === 0) ? ((($1.where === 0) ? ($8 = $1.raft, $9 = $1.on.x, $10 = $1.on.z, $11 = $f(Math.sin($8.yaw)), $12 = $f(Math.cos($8.yaw)), $5 = $f($f($8.at.x + $f($12 * $9)) + $f($11 * $10)), $6 = $f($f($f($8.at.y + 0.03999999910593033) - $f($8.dip * $10)) + $f($8.lean * $9)), $7 = $f($f($8.at.z - $f($11 * $9)) + $f($12 * $10))) : ($13 = $1.body.at, $5 = $13.x, $6 = $13.y, $7 = $13.z)), $14 = $f($1.high - 0.11999999731779099), $2 = $f($5 + $f(0 * $14)), $3 = $f($6 + $f(1 * $14)), $4 = $f($7 + $f(0 * $14))) : ($2 = $1.body.at.x, $3 = ($15 = $1.body, $f($f($15.at.y + $15.high) - 0.11999999731779099)), $4 = $1.body.at.z)), $2)), $f(p$z - ($16 = this.crew, (($16.where === 0) ? ((($16.where === 0) ? ($23 = $16.raft, $24 = $16.on.x, $25 = $16.on.z, $26 = $f(Math.sin($23.yaw)), $27 = $f(Math.cos($23.yaw)), $20 = $f($f($23.at.x + $f($27 * $24)) + $f($26 * $25)), $21 = $f($f($f($23.at.y + 0.03999999910593033) - $f($23.dip * $25)) + $f($23.lean * $24)), $22 = $f($f($23.at.z - $f($26 * $24)) + $f($27 * $25))) : ($28 = $16.body.at, $20 = $28.x, $21 = $28.y, $22 = $28.z)), $29 = $f($16.high - 0.11999999731779099), $17 = $f($20 + $f(0 * $29)), $18 = $f($21 + $f(1 * $29)), $19 = $f($22 + $f(0 * $29))) : ($17 = $16.body.at.x, $18 = ($30 = $16.body, $f($f($30.at.y + $30.high) - 0.11999999731779099)), $19 = $16.body.at.z)), $19))));
}
}
}
class RiverPlace {
  constructor() { this.along = 0; this.deep = 0; this.half = 0; this.level = 0; this.off = 0; this.passage = 0; this.slope = 0; this.speed = 0; this.step = 0; this.way = new Vector2(); }
  $copy() { const o = new RiverPlace(); o.along = this.along; o.deep = this.deep; o.half = this.half; o.level = this.level; o.off = this.off; o.passage = this.passage; o.slope = this.slope; o.speed = this.speed; o.step = this.step; o.way = $copy(this.way); return o; }
  $set(o) { this.along = o.along; this.deep = o.deep; this.half = o.half; this.level = o.level; this.off = o.off; this.passage = o.passage; this.slope = o.slope; this.speed = o.speed; this.step = o.step; this.way = $copy(o.way); }
}
class RiverRaft {
  constructor() { this.at = new Vector3(); this.clock = 0; this.dip = 0; this.fallen = 0; this.falls = 0; this.grounded = false; this.half = false; this.horn = new Vector3(); this.knock = new Vector2(); this.knocked = 0; this.lean = 0; this.mast = 1; this.mastBroken = false; this.over = false; this.pinned = false; this.presses = 0; this.pushes = new Vector2(); this.rock = null; this.run = null; this.scrapes = 0; this.spin = 0; this.sunk = 0; this.tied = false; this.turns = 0; this.vel = new Vector2(); this.whiteHere = 0; this.yaw = 0; }
  get Ahead() { this.Ahead$(); return new Vector2($r[0], $r[1]); }
  Ahead$() { { $r[0] = $f(Math.sin(this.yaw)), $r[1] = $f(Math.cos(this.yaw));
return;
}
}
  Carried(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { let here; $1 = this.pushes;
let sum$x = $1.x, sum$y = $1.y;
let turn = this.turns;
(this.whiteHere = 0);
{ let k = 0;
for (; (k < 6); (k = (k + 1 | 0))) { let px = (((k % 2 | 0) === 0) ? (-0.8500000238418579) : 0.8500000238418579);
let pz = $f($f(((k / 2 | 0) - 1 | 0)) * 1.4500000476837158);
$2 = $f(Math.sin(this.yaw)), $3 = $f(Math.cos(this.yaw));
let p$x = $f($f(this.at.x + $f($3 * px)) + $f($2 * pz)), p$y = $f($f($f(this.at.y + 0) - $f(this.dip * pz)) + $f(this.lean * px)), p$z = $f($f(this.at.z - $f($2 * px)) + $f($3 * pz));
this.run.Current$(p$x, this.at.y, p$z), $4 = $r[0], $5 = $r[1];
let water$x = $4, water$y = $5;
let mine$x = $f(this.vel.x + $f(this.spin * $f(p$z - this.at.z))), mine$y = $f(this.vel.y - $f(this.spin * $f(p$x - this.at.x)));
let past$x = $f(water$x - mine$x), past$y = $f(water$y - mine$y);
let m = $f(Math.sqrt($f($f(past$x * past$x) + $f(past$y * past$y))));
let strong = $f(30 + $f(170 * m));
let force$x = $f(past$x * strong), force$y = $f(past$y * strong);
(this.whiteHere = $f(this.whiteHere + $f(this.run.White(p$x, this.at.y, p$z) / 6)));
sum$x = $f(sum$x + $f(force$x / 6)), sum$y = $f(sum$y + $f(force$y / 6));
(turn = $f(turn + $f($f($f($f(p$z - this.at.z) * force$x) - $f($f(p$x - this.at.x) * force$y)) / 6)));
}
}
if ((($7 = this.run.At(this.at.x, this.at.y, this.at.z, ($6 = { v: null })), (here = $6.v), $7) && (Math.abs(here.off) < $f(here.half * 1.2999999523162842)))) { $8 = here.way, $9 = $f($f(here.slope * 900) * 9.800000190734863), sum$x = $f(sum$x + $f($8.x * $9)), sum$y = $f(sum$y + $f($8.y * $9));
}if ((((($at(this.run.arms, here.passage).name === "the river") && (here.along > 62)) && (here.along < 150)) && (Math.abs(here.off) < $f(here.half * 1.399999976158142)))) { let off = $f(here.off / here.half);
let keeps = $f($f(Mathf_Clamp_Single_Single_Single($f($f((-off) * Math.abs(off)) * 3), (-1), 1) * 520) * Mathf_Clamp01(here.speed));
sum$x = $f(sum$x + $f(here.way.y * keeps)), sum$y = $f(sum$y + $f((-here.way.x) * keeps));
let turned = $f(($10 = $f($f($f(Math.atan2(here.way.x, here.way.y)) - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($10 - $f($f(Math.floor($f($10 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(turn = $f(turn + $f($f(Mathf_Clamp_Single_Single_Single($f($f(turned * 1.5) - $f(this.spin * 1.600000023841858)), (-1), 1) * 420) * Mathf_Clamp01(here.speed))));
}
$11 = $f(this.whiteHere * 260), sum$x = $f(sum$x + $f($f(Math.sin($f(this.clock * 1.7000000476837158))) * $11)), sum$y = $f(sum$y + $f($f(Math.cos($f(this.clock * 1.2999999523162842))) * $11));
(turn = $f(turn + $f($f(this.whiteHere * 240) * $f(Math.sin($f($f(this.clock * 0.800000011920929) + 1))))));
$12 = this.vel, $13 = $f(dt / 900), $14 = this.vel, $14.x = $f($12.x + $f(sum$x * $13)), $14.y = $f($12.y + $f(sum$y * $13));
(this.spin = $f(this.spin + $f($f(turn * dt) / 1650)));
(this.spin = $f(this.spin * $f(1 - $f(0.550000011920929 * dt))));
}
}
  Floats(dt) { { const Water = (z) => { let $1, $2; { $1 = $f(Math.sin(this.yaw)), $2 = $f(Math.cos(this.yaw));
let p$x = $f($f(this.at.x + $f($2 * 0)) + $f($1 * z)), p$y = $f($f($f(this.at.y + 0) - $f(this.dip * z)) + $f(this.lean * 0)), p$z = $f($f(this.at.z - $f($1 * 0)) + $f($2 * z));
return $f(this.run.Level(p$x, this.at.y, p$z) + this.run.Wave(p$x, p$z, this.whiteHere, this.clock));
}
};
let fore = Water(1.7000000476837158);
let aft = Water((-1.7000000476837158));
let mid = Water(0);
if ((((mid <= (-999)) || (fore <= (-999))) || (aft <= (-999)))) { return;
}let level = $f($f($f($f(fore + aft) + mid) / 3) - this.sunk);
let tilt = $f($f(aft - fore) / 3.4000000953674316);
(this.at.y = $f(this.at.y + $f($f(level - this.at.y) * $f(1 - $f(Math.exp($f((-dt) * 5)))))));
(this.dip = $f(this.dip + $f($f($f(tilt + $f(0.012000000104308128 * $f(Math.sin($f(this.clock * 0.8999999761581421))))) - this.dip) * $f(1 - $f(Math.exp($f((-dt) * 4)))))));
(this.lean = $f(this.lean + $f($f($f($f(0.014000000432133675 * $f(Math.sin($f($f(this.clock * 0.699999988079071) + 1)))) + $f($f(this.whiteHere * 0.09000000357627869) * $f(Math.sin($f(this.clock * 3.0999999046325684))))) - this.lean) * $f(1 - $f(Math.exp($f((-dt) * 4)))))));
}
}
  Held(dt) { let $1, $2, $3, $4, $5; { $1 = $f(Math.sin(this.yaw)), $2 = $f(Math.cos(this.yaw));
let bow$x = $f($f(this.at.x + $f($2 * 0)) + $f($1 * (-1.7799999713897705))), bow$y = $f($f($f(this.at.y + 0.30000001192092896) - $f(this.dip * (-1.7799999713897705))) + $f(this.lean * 0)), bow$z = $f($f(this.at.z - $f($1 * 0)) + $f($2 * (-1.7799999713897705)));
let dx = $f(this.horn.x - bow$x);
let dz = $f(this.horn.z - bow$z);
let far = $f(Math.sqrt($f($f(dx * dx) + $f(dz * dz))));
if ((far < 5.5)) { return;
}let way$x = $f(dx / far), way$y = $f(dz / far);
let leaving = (-$f($f($f(this.vel.x + $f(this.spin * $f(bow$z - this.at.z))) * way$x) + $f($f(this.vel.y - $f(this.spin * $f(bow$x - this.at.x))) * way$y)));
let pull = Mathf_Clamp_Single_Single_Single($f($f($f(far - 5.5) * 2600) + $f(leaving * 900)), 0, 5200);
$3 = this.vel, $4 = $f($f(pull * dt) / 900), $5 = this.vel, $5.x = $f($3.x + $f(way$x * $4)), $5.y = $f($3.y + $f(way$y * $4));
(this.spin = $f(this.spin + $f($f($f($f($f($f(bow$z - this.at.z) * way$x) - $f($f(bow$x - this.at.x) * way$y)) * pull) * dt) / 1650)));
}
}
  In(p) { this.In$(p.x, p.y, p.z); return new Vector3($r[0], $r[1], $r[2]); }
  In$(p$x, p$y, p$z) { { let s = $f(Math.sin(this.yaw));
let c = $f(Math.cos(this.yaw));
let dx = $f(p$x - this.at.x);
let dz = $f(p$z - this.at.z);
let x = $f($f(c * dx) - $f(s * dz));
let z = $f($f(s * dx) + $f(c * dz));
$r[0] = x, $r[1] = $f($f($f(p$y - this.at.y) + $f(this.dip * z)) - $f(this.lean * x)), $r[2] = z;
return;
}
}
  Knocked(hard, way) { return this.Knocked$(hard, way.x, way.y); }
  Knocked$(hard, way$x, way$y) { let $1; { if ((hard < this.knocked)) { return;
}(this.knocked = hard);
$1 = this.knock, $1.x = way$x, $1.y = way$y;
}
}
  Lower(dt, hands) { let $1; { if ((this.mastBroken || (this.mast <= 0))) { return;
}(this.mast = ($1 = $f(this.mast - $f($f(hands * dt) / 5)), ((0 > $1) ? 0 : $1)));
}
}
  Met(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28; { (this.grounded = false);
let touch = 0;
{ let k = 0;
for (; (k < 14); (k = (k + 1 | 0))) { let px = 0;
let pz = 0;
if ((k < 5)) { ($1 = [(-1.2000000476837158), $f((-2) + $f($f($f(k) * 2) * 0.5))], (px = $1[0]), (pz = $1[1]));
} else { if ((k < 10)) { ($2 = [1.2000000476837158, $f((-2) + $f($f($f((k - 5 | 0)) * 2) * 0.5))], (px = $2[0]), (pz = $2[1]));
} else { if ((k < 12)) { ($3 = [((k === 10) ? (-0.44999998807907104) : 0.44999998807907104), 2], (px = $3[0]), (pz = $3[1]));
} else { ($4 = [((k === 12) ? (-0.44999998807907104) : 0.44999998807907104), (-2)], (px = $4[0]), (pz = $4[1]));
}}}$5 = $f(Math.sin(this.yaw)), $6 = $f(Math.cos(this.yaw));
let p$x = $f($f(this.at.x + $f($6 * px)) + $f($5 * pz)), p$y = $f($f($f(this.at.y + 0) - $f(this.dip * pz)) + $f(this.lean * px)), p$z = $f($f(this.at.z - $f($5 * px)) + $f($6 * pz));
let low = this.rock.Air(p$x, $f(this.at.y - 0.30000001192092896), p$z);
if ((low >= 0.05000000074505806)) { continue;
}$7 = this.rock, $8 = $f(this.at.y - 0.30000001192092896), $9 = $f($7.Air($f(p$x + 0.07999999821186066), $8, p$z) - $7.Air($f(p$x - 0.07999999821186066), $8, p$z)), $10 = $f($7.Air(p$x, $f($8 + 0.07999999821186066), p$z) - $7.Air(p$x, $f($8 - 0.07999999821186066), p$z)), $11 = $f($7.Air(p$x, $8, $f(p$z + 0.07999999821186066)) - $7.Air(p$x, $8, $f(p$z - 0.07999999821186066))), $12 = $f(Math.sqrt($f($f($f($9 * $9) + $f($10 * $10)) + $f($11 * $11)))), (($12 > 9.999999974752427E-07) ? ($13 = $f($9 / $12), $14 = $f($10 / $12), $15 = $f($11 / $12)) : ($13 = 0, $14 = 1, $15 = 0));
let way$x = $13, way$y = $14, way$z = $15;
let flat = $f(Math.sqrt($f($f(way$x * way$x) + $f(way$z * way$z))));
let deepIn = $f(0.05000000074505806 - low);
if ((way$y > 0.800000011920929)) { (touch = $f(touch + 1));
if (((deepIn > 0.20000000298023224) && (flat > 0.05000000074505806))) { (this.at.x = $f(this.at.x + $f($f($f($f(way$x / flat) * deepIn) * dt) * 1.5)));
(this.at.z = $f(this.at.z + $f($f($f($f(way$z / flat) * deepIn) * dt) * 1.5)));
}
continue;
}
if ((flat < 0.10000000149011612)) { continue;
}let n$x = $f(way$x / flat), n$y = $f(way$z / flat);
let by = $f(((deepIn < 0.3499999940395355) ? deepIn : 0.3499999940395355) * 0.44999998807907104);
(this.at.x = $f(this.at.x + $f(n$x * by)));
(this.at.z = $f(this.at.z + $f(n$y * by)));
let mine$x = $f(this.vel.x + $f(this.spin * $f(p$z - this.at.z))), mine$y = $f(this.vel.y - $f(this.spin * $f(p$x - this.at.x)));
let into = $f($f(mine$x * n$x) + $f(mine$y * n$y));
if ((into >= 0)) { continue;
}let arm = $f($f($f(p$z - this.at.z) * n$x) - $f($f(p$x - this.at.x) * n$y));
let mass = $f(1 / $f(0.0011111111380159855 + $f($f(arm * arm) / 1650)));
let hit = $f($f((-into) * 1.1200000047683716) * mass);
let along$x = (-n$y), along$y = n$x;
let slides = $f($f(mine$x * along$x) + $f(mine$y * along$y));
let rub = Mathf_Clamp_Single_Single_Single($f($f((-slides) * mass) * 0.5), $f((-hit) * 0.30000001192092896), $f(hit * 0.30000001192092896));
let armAlong = $f($f($f(p$z - this.at.z) * along$x) - $f($f(p$x - this.at.x) * along$y));
$16 = this.vel, $17 = $f(hit / 900), $18 = $f(rub / 900), $19 = this.vel, $19.x = $f($16.x + $f($f(n$x * $17) + $f(along$x * $18))), $19.y = $f($16.y + $f($f(n$y * $17) + $f(along$y * $18)));
(this.spin = $f(this.spin + $f($f($f(arm * hit) + $f(armAlong * rub)) / 1650)));
if (((-into) > 0.18000000715255737)) { ($20 = Mathf_Clamp01($f((-into) / 1.600000023841858)), this.Knocked$($20, n$x, n$y));
} else { (this.scrapes = ($21 = this.scrapes, $22 = Mathf_Clamp01(Math.abs(slides)), (($21 > $22) ? $21 : $22)));
}}
}
if ((touch <= 0)) { return;
}(this.grounded = (touch > 1));
let slow = $f(Math.exp($f($f((-dt) * ((touch < 5) ? touch : 5)) * 0.44999998807907104)));
$23 = this.vel, $24 = this.vel, $24.x = $f($23.x * slow), $24.y = $f($23.y * slow);
(this.spin = $f(this.spin * slow));
if ((($25 = this.vel, $26 = $25.x, $27 = $25.y, $f(Math.sqrt($f($f($26 * $26) + $f($27 * $27))))) > 0.10000000149011612)) { (this.scrapes = ($28 = this.scrapes, (($28 > 0.5) ? $28 : 0.5)));
}}
}
  Out(x, y, z) { this.Out$(x, y, z); return new Vector3($r[0], $r[1], $r[2]); }
  Out$(x, y, z) { { let s = $f(Math.sin(this.yaw));
let c = $f(Math.cos(this.yaw));
$r[0] = $f($f(this.at.x + $f(c * x)) + $f(s * z)), $r[1] = $f($f($f(this.at.y + y) - $f(this.dip * z)) + $f(this.lean * x)), $r[2] = $f($f(this.at.z - $f(s * x)) + $f(c * z));
return;
}
}
  Over(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { (this.falls = $f(this.falls - dt));
(this.fallen = $f(this.fallen + $f(7.350000381469727 * dt)));
let way$x = 0.23999999463558197, way$y = 0.9700000286102295;
$1 = this.vel, $2 = $1.x, $3 = $1.y, $4 = $f(dt * 2), $5 = Mathf_Clamp01($4), $6 = this.vel, $6.x = $f($2 + $f($f($f(way$x * 3.4000000953674316) - $2) * $5)), $6.y = $f($3 + $f($f($f(way$y * 3.4000000953674316) - $3) * $5));
(this.at.x = $f(this.at.x + $f(this.vel.x * dt)));
(this.at.z = $f(this.at.z + $f(this.vel.y * dt)));
(this.dip = ($7 = this.dip, $8 = $f(dt * 0.800000011920929), ((Math.abs($f(0.8999999761581421 - $7)) <= $8) ? 0.8999999761581421 : $f($7 + $f((($f(0.8999999761581421 - $7) >= 0) ? 1 : (-1)) * $8)))));
(this.at.y = $f(this.at.y - $f(this.fallen * dt)));
if (((this.at.y > (-5.599999904632568)) && (this.falls > 0))) { return;
}(this.falls = 0);
(this.half = true);
(this.over = true);
(this.mast = 0);
(this.dip = 0.20000000298023224);
$9 = this.at, $9.x = 163.39999389648438, $9.y = (-5), $9.z = (-36);
$10 = this.vel, $10.x = 0.10000000149011612, $10.y = 0.6000000238418579;
(this.spin = 0.5);
(this.knocked = 1);
}
}
  Part(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let here; (this.clock = $f(this.clock + dt));
(this.knocked = ($1 = $f(this.knocked - $f(dt * 2.5)), ((0 > $1) ? 0 : $1)));
(this.scrapes = ($2 = $f(this.scrapes - $f(dt * 3)), ((0 > $2) ? 0 : $2)));
if ((this.falls > 0)) { this.Over(dt);
return;
}
(this.sunk = ($3 = this.sunk, $5 = ($4 = $f(this.presses * 0.10999999940395355), ((0.20000000298023224 < $4) ? 0.20000000298023224 : $4)), $6 = $f(dt * 0.25), ((Math.abs($f($5 - $3)) <= $6) ? $5 : $f($3 + $f((($f($5 - $3) >= 0) ? 1 : (-1)) * $6)))));
this.Carried(dt);
if (this.tied) { this.Held(dt);
}this.Roof(dt);
(this.at.x = $f(this.at.x + $f(this.vel.x * dt)));
(this.at.z = $f(this.at.z + $f(this.vel.y * dt)));
(this.yaw = $f(this.yaw + $f(this.spin * dt)));
this.Met(dt);
this.Floats(dt);
if (((((!this.half && ($8 = this.run.At(this.at.x, this.at.y, this.at.z, ($7 = { v: null })), (here = $7.v), $8)) && ($at(this.run.arms, here.passage).name === "the loud arm")) && (Math.abs(here.off) < $f(here.half * 1.600000023841858))) && (here.along > $f(($9 = this.run, $10 = here.passage, $at($at($9.alongs, $10), ($at($9.alongs, $10).length - 1 | 0))) - 2.4000000953674316)))) { (this.falls = 2.4000000953674316);
(this.tied = false);
(this.fallen = 0);
}
}
}
  Press(much) { { (this.presses = $f(this.presses + much));
}
}
  Push(force, from) { return this.Push$(force.x, force.y, from.x, from.y, from.z); }
  Push$(force$x, force$y, from$x, from$y, from$z) { let $1, $2; { $1 = this.pushes, $2 = this.pushes, $2.x = $f($1.x + force$x), $2.y = $f($1.y + force$y);
(this.turns = $f(this.turns + $f($f($f(from$z - this.at.z) * force$x) - $f($f(from$x - this.at.x) * force$y))));
}
}
  $new(run, at, yaw) { let $1, $2, $3, $4; { (this.run = run);
(this.rock = run.rock);
$1 = this.at, $1.x = at.x, $1.y = at.y, $1.z = at.z;
(this.yaw = yaw);
run.Current$(at.x, at.y, at.z), $2 = $r[0], $3 = $r[1], $4 = this.vel, $4.x = $2, $4.y = $3;
}
return this; }
  Roof(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { (this.pinned = false);
if (((this.mast > 0.3499999940395355) && !this.mastBroken)) { { let up = 0.800000011920929;
for (; (up < $f(4.199999809265137 * this.mast)); (up = $f(up + 0.3499999940395355))) { $1 = $f(1.399999976158142 - $f($f(1 - this.mast) * up)), $2 = $f(Math.sin(this.yaw)), $3 = $f(Math.cos(this.yaw));
let top$x = $f($f(this.at.x + $f($3 * 0)) + $f($2 * $1)), top$y = $f($f($f(this.at.y + up) - $f(this.dip * $1)) + $f(this.lean * 0)), top$z = $f($f(this.at.z - $f($2 * 0)) + $f($3 * $1));
if ((this.rock.Air(top$x, top$y, top$z) > 0)) { continue;
}(this.mastBroken = true);
(this.mast = 0);
$4 = this.vel, $5 = this.vel, $5.x = $f($4.x * 0.550000011920929), $5.y = $f($4.y * 0.550000011920929);
(this.spin = $f(this.spin + 0.25));
this.Knocked$(1, (-$f(Math.sin(this.yaw))), (-$f(Math.cos(this.yaw))));
return;
}
}
}
$6 = $f(Math.sin(this.yaw)), $7 = $f(Math.cos(this.yaw));
let post$x = $f($f(this.at.x + $f($7 * 0)) + $f($6 * (-1.7799999713897705))), post$y = $f($f($f(this.at.y + $f(0.4300000071525574 - this.sunk)) - $f(this.dip * (-1.7799999713897705))) + $f(this.lean * 0)), post$z = $f($f(this.at.z - $f($6 * 0)) + $f($7 * (-1.7799999713897705)));
$8 = $f(Math.sin(this.yaw)), $9 = $f(Math.cos(this.yaw));
let bow$x = $f($f(this.at.x + $f($9 * 0.949999988079071)) + $f($8 * 1.75)), bow$y = $f($f($f(this.at.y + $f(0.5600000023841858 - this.sunk)) - $f(this.dip * 1.75)) + $f(this.lean * 0.949999988079071)), bow$z = $f($f(this.at.z - $f($8 * 0.949999988079071)) + $f($9 * 1.75));
let least = ($10 = this.rock.Air(post$x, post$y, post$z), $11 = this.rock.Air(bow$x, bow$y, bow$z), (($10 < $11) ? $10 : $11));
if ((least > 0)) { return;
}(this.pinned = true);
(this.scrapes = 1);
let holds = Mathf_Clamp01($f((-least) * 14));
$12 = this.vel, $13 = $f(Math.exp($f((-dt) * $f(0.6000000238418579 + $f(7 * holds))))), $14 = this.vel, $14.x = $f($12.x * $13), $14.y = $f($12.y * $13);
(this.spin = $f(this.spin * $f(Math.exp($f((-dt) * $f(0.6000000238418579 + $f(7 * holds)))))));
}
}
  Step(dt) { let $1; { { while (((dt > 0))) { let part = ((dt < 0.01666666753590107) ? dt : 0.01666666753590107);
this.Part(part);
(dt = $f(dt - part));
}
}
$1 = this.pushes, $1.x = 0, $1.y = 0;
(this.turns = (this.presses = 0));
}
}
  Turn(toYaw, strong) { let $1; { let off = $f(($1 = $f($f(toYaw - this.yaw) + 3.1415927410125732), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 6.2831854820251465))) * 6.2831854820251465)), 0, 6.2831854820251465)) - 3.1415927410125732);
(this.turns = $f(this.turns + $f(Mathf_Clamp_Single_Single_Single($f($f(off * 1.600000023841858) - $f(this.spin * 1.399999976158142)), (-1), 1) * strong)));
}
}
  VelocityAt(p) { this.VelocityAt$(p.x, p.y, p.z); return new Vector2($r[0], $r[1]); }
  VelocityAt$(p$x, p$y, p$z) { { $r[0] = $f(this.vel.x + $f(this.spin * $f(p$z - this.at.z))), $r[1] = $f(this.vel.y - $f(this.spin * $f(p$x - this.at.x)));
return;
}
}
}
class RiverRun {
  constructor() { this.alongs = []; this.arms = []; this.deep = 0; this.nearest = null; this.rock = null; this.south = 0; this.west = 0; this.wide = 0; }
  ArmNamed(name) { { { let a = 0;
for (; (a < this.arms.length); (a = (a + 1 | 0))) { if (($at(this.arms, a).name === name)) { return a;
}}}
return (-1);
}
}
  At(x, y, z, place) { let $1, $2; { (place.v = new RiverPlace());
let most = 0;
{ let a = 0;
for (; (a < this.arms.length); (a = (a + 1 | 0))) { let here; if ((!($2 = this.On(a, x, z, ($1 = { v: null })), (here = $1.v), $2) || !RiverRun_Beside(here, y))) { continue;
}let w = RiverRun_Weight(here);
if ((w <= most)) { continue;
}(most = w);
(place.v = here);
}
}
return (most > 0);
}
}
  Current(x, y, z) { this.Current$(x, y, z); return new Vector2($r[0], $r[1]); }
  Current$(x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let cx = 0;
let cz = 0;
let whole = 0;
{ let a = 0;
for (; (a < this.arms.length); (a = (a + 1 | 0))) { let here; if ((!($2 = this.On(a, x, z, ($1 = { v: null })), (here = $1.v), $2) || !RiverRun_Beside(here, y))) { continue;
}let w = RiverRun_Weight(here);
let over = $f(Math.abs(here.off) / here.half);
(whole = $f(whole + w));
if ((over > 6)) { continue;
}let share = ((over < 1) ? $f(1.2200000286102295 - $f($f(0.7200000286102295 * over) * over)) : ((over < 1.4500000476837158) ? $f($f(0.5 * $f(1.4500000476837158 - over)) / 0.4500000476837158) : $f($f((-0.10000000149011612) * Mathf_Clamp01($f($f(over - 1.4500000476837158) * 2))) * Mathf_Clamp01($f(3 - over)))));
let speed = $f(here.speed * share);
let closing = 0;
let points = $at(this.arms, a).points;
if ((over < 1)) { (closing = $f($f($f($f($f($f($at(points, (here.step + 1 | 0)).wide - $at(points, here.step).wide) * 0.5) / ($11 = ($3 = $at(points, here.step).at, $4 = $3.x, $5 = $3.y, $6 = $3.z, $7 = $at(points, (here.step + 1 | 0)).at, $8 = $7.x, $9 = $7.y, $10 = $7.z, $f(Math.sqrt($f($f($f($4 - $8) * $f($4 - $8)) + $f($f($6 - $10) * $f($6 - $10)))))), ((0.5 > $11) ? 0.5 : $11))) * here.off) / here.half) * speed));
}(cx = $f(cx + $f(w * $f($f(here.way.x * speed) + $f(here.way.y * closing)))));
(cz = $f(cz + $f(w * $f($f(here.way.y * speed) - $f(here.way.x * closing)))));
}
}
((whole > 0) ? ($12 = $f(cx / whole), $13 = $f(cz / whole)) : ($12 = 0, $13 = 0)), $r[0] = $12, $r[1] = $13;
return;
}
}
  Level(x, y, z) { let $1, $2; { let sum = 0;
let whole = 0;
{ let a = 0;
for (; (a < this.arms.length); (a = (a + 1 | 0))) { let here; if ((!($2 = this.On(a, x, z, ($1 = { v: null })), (here = $1.v), $2) || !RiverRun_Beside(here, y))) { continue;
}let w = RiverRun_Weight(here);
(sum = $f(sum + $f(here.level * w)));
(whole = $f(whole + w));
}
}
return ((whole > 0) ? $f(sum / whole) : (-999));
}
}
  LongOf(arm) { { return $at($at(this.alongs, arm), ($at(this.alongs, arm).length - 1 | 0));
}
}
  On(arm, x, z, place) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { (place.v = new RiverPlace());
let i = $i(Math.floor($f($f(x - this.west) / 4)));
let j = $i(Math.floor($f($f(z - this.south) / 4)));
if (((((i < 0) || (j < 0)) || (i >= this.wide)) || (j >= this.deep))) { return false;
}let near = $at($at(this.nearest, arm), (Math.imul(j, this.wide) + i | 0));
if ((near < 0)) { return false;
}let points = $at(this.arms, arm).points;
let least = 3.4028234663852886E+38;
let on = 0;
let past = 0;
let best = (-1);
{ let k = ($1 = (near - 5 | 0), ((0 > $1) ? 0 : $1));
for (; (k < ($2 = (points.length - 1 | 0), $3 = (near + 5 | 0), (($2 < $3) ? $2 : $3))); (k = (k + 1 | 0))) { $4 = $at(points, k).at;
let a$x = $4.x, a$y = $4.y, a$z = $4.z;
$5 = $at(points, (k + 1 | 0)).at;
let b$x = $5.x, b$y = $5.y, b$z = $5.z;
let dx = $f(b$x - a$x);
let dz = $f(b$z - a$z);
let t = $f($f($f($f(x - a$x) * dx) + $f($f(z - a$z) * dz)) / ($6 = $f($f(dx * dx) + $f(dz * dz)), (($6 > 9.999999747378752E-06) ? $6 : 9.999999747378752E-06)));
let held = Mathf_Clamp01(t);
let ox = $f($f(x - a$x) - $f(dx * held));
let oz = $f($f(z - a$z) - $f(dz * held));
let d = $f($f(ox * ox) + $f(oz * oz));
if ((d >= least)) { continue;
}(least = d);
(best = k);
(on = held);
(past = ((((k === 0) && (t < 0)) || ((k === (points.length - 2 | 0)) && (t > 1))) ? 1 : 0));
}
}
if ((best < 0)) { return false;
}let p = $at(points, best);
let q = $at(points, (best + 1 | 0));
let wx = $f(q.at.x - p.at.x);
let wz = $f(q.at.z - p.at.z);
let m = ($7 = $f(Math.sqrt($f($f(wx * wx) + $f(wz * wz)))), (($7 > 9.999999747378752E-05) ? $7 : 9.999999747378752E-05));
let off = $f(Math.sqrt(least));
(place.v.passage = arm);
(place.v.step = best);
(place.v.along = $f($at($at(this.alongs, arm), best) + $f(m * on)));
$8 = place.v.way, $8.x = $f(wx / m), $8.y = $f(wz / m);
(place.v.off = (($f($f($f(x - p.at.x) * wz) - $f($f(z - p.at.z) * wx)) >= 0) ? off : (-off)));
(place.v.half = $f(($9 = p.wide, $f($9 + $f($f(q.wide - $9) * Mathf_Clamp01(on)))) * 0.5));
(place.v.deep = ($10 = p.deep, $f($10 + $f($f(q.deep - $10) * Mathf_Clamp01(on)))));
(place.v.level = ($11 = $f(p.at.y + p.deep), $f($11 + $f($f($f(q.at.y + q.deep) - $11) * Mathf_Clamp01(on)))));
(place.v.slope = $f($f($f($f(p.at.y + p.deep) - q.at.y) - q.deep) / m));
(place.v.speed = $f($at(this.arms, arm).flow / $f($f($f(place.v.half * 2) * place.v.deep) * 0.800000011920929)));
if ((past > 0)) { (place.v.off = $f(place.v.off + ((place.v.off >= 0) ? 100 : (-100))));
}return true;
}
}
  $new(rock, names) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { (this.rock = rock);
let loX = 3.4028234663852886E+38;
let loZ = 3.4028234663852886E+38;
let hiX = (-3.4028234663852886E+38);
let hiZ = (-3.4028234663852886E+38);
for (let name of names) { { let arm = rock.net.Named(name);
this.arms.push(arm);
let along = $made(arm.points.length, () => 0);
{ let i = 0;
for (; (i < arm.points.length); (i = (i + 1 | 0))) { $1 = $at(arm.points, i).at;
let p$x = $1.x, p$y = $1.y, p$z = $1.z;
if ((i > 0)) { $put(along, i, $f($at(along, (i - 1 | 0)) + ($2 = $at(arm.points, (i - 1 | 0)).at, $3 = $2.x, $4 = $2.y, $5 = $2.z, $f(Math.sqrt($f($f($f($3 - p$x) * $f($3 - p$x)) + $f($f($5 - p$z) * $f($5 - p$z))))))));
}(loX = ($6 = $f(p$x - 40), ((loX < $6) ? loX : $6)));
(loZ = ($7 = $f(p$z - 40), ((loZ < $7) ? loZ : $7)));
(hiX = ($8 = $f(p$x + 40), ((hiX > $8) ? hiX : $8)));
(hiZ = ($9 = $f(p$z + 40), ((hiZ > $9) ? hiZ : $9)));
}
}
this.alongs.push(along);
}
}
(this.west = loX);
(this.south = loZ);
(this.wide = ($i(Math.ceil($f($f(hiX - loX) / 4))) + 1 | 0));
(this.deep = ($i(Math.ceil($f($f(hiZ - loZ) / 4))) + 1 | 0));
(this.nearest = $made(this.arms.length, () => null));
{ let a = 0;
for (; (a < this.arms.length); (a = (a + 1 | 0))) { let points = $at(this.arms, a).points;
let kept = $made(Math.imul(this.wide, this.deep), () => 0);
{ let j = 0;
for (; (j < this.deep); (j = (j + 1 | 0))) { { let i = 0;
for (; (i < this.wide); (i = (i + 1 | 0))) { let x = $f(this.west + $f($f($f(i) + 0.5) * 4));
let z = $f(this.south + $f($f($f(j) + 0.5) * 4));
let least = 1600;
let best = (-1);
{ let k = 0;
for (; (k < points.length); (k = (k + 1 | 0))) { let dx = $f($at(points, k).at.x - x);
let dz = $f($at(points, k).at.z - z);
let d = $f($f(dx * dx) + $f(dz * dz));
if ((d >= least)) { continue;
}(least = d);
(best = k);
}
}
$put(kept, (Math.imul(j, this.wide) + i | 0), (best << 16 >> 16));
}
}
}}
$put(this.nearest, a, kept);
}
}
}
return this; }
  Wave(x, z, white, clock) { { if ((white <= 0)) { return 0;
}return $f(white * $f($f($f(0.15000000596046448 * $f(Math.sin($f($f($f(x * 1.2999999523162842) + $f(z * 0.8999999761581421)) - $f(clock * 1.100000023841858))))) + $f(0.10000000149011612 * $f(Math.sin($f($f($f(x * 0.699999988079071) - $f(z * 2.299999952316284)) + $f(clock * 2.299999952316284)))))) + $f(0.05999999865889549 * $f(Math.sin($f($f($f(x * 3.0999999046325684) + $f(z * 2.700000047683716)) - $f(clock * 4.099999904632568)))))));
}
}
  White(x, y, z) { let $1, $2; { let here; if (!($2 = this.At(x, y, z, ($1 = { v: null })), (here = $1.v), $2)) { return 0;
}let over = $f(Math.abs(here.off) / here.half);
return $f(Mathf_Clamp01($f($f(here.slope * 26) - 0.18000000715255737)) * Mathf_Clamp01($f(1.5 - over)));
}
}
}
class RiverSign {
  constructor() { this.from = 0; this.kind = 0; this.of = null; this.side = 0; this.till = 0; }
}
class Vector2 {
  constructor(x = 0, y = 0) { this.x = x; this.y = y; }
  $copy() { return new Vector2(this.x, this.y); }
  $set(o) { this.x = o.x; this.y = o.y; }
  Normalize() { let $1, $2; { let mag = ($1 = this.x, $2 = this.y, $f(Math.sqrt($f($f($1 * $1) + $f($2 * $2)))));
if ((mag > 9.999999747378752E-06)) { this.$set(new Vector2($f(this.x / mag), $f(this.y / mag)));
} else { this.$set(new Vector2(0, 0));
}}
}
  $new(x, y) { { (this.x = x);
(this.y = y);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f(this.x * this.x) + $f(this.y * this.y))));
}
}
  get normalized() { this.normalized$(); return new Vector2($r[0], $r[1]); }
  normalized$() { { let v = new Vector2(this.x, this.y);
v.Normalize();
$r[0] = v.x, $r[1] = v.y;
return;
}
}
}
class Vector3 {
  constructor(x = 0, y = 0, z = 0) { this.x = x; this.y = y; this.z = z; }
  $copy() { return new Vector3(this.x, this.y, this.z); }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(x, y, z) { { (this.x = x);
(this.y = y);
(this.z = z);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z))));
}
}
  get normalized() { this.normalized$(); return new Vector3($r[0], $r[1], $r[2]); }
  normalized$() { let $1, $2, $3, $4, $5, $6, $7; { $1 = this.x, $2 = this.y, $3 = this.z, $4 = $f(Math.sqrt($f($f($f($1 * $1) + $f($2 * $2)) + $f($3 * $3)))), (($4 > 9.999999747378752E-06) ? ($5 = $f($1 / $4), $6 = $f($2 / $4), $7 = $f($3 / $4)) : ($5 = 0, $6 = 0, $7 = 0)), $r[0] = $5, $r[1] = $6, $r[2] = $7;
return;
}
}
  get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
class WornPassage {
  constructor() { this.draught = 0; this.flow = 0; this.kind = 0; this.name = null; this.points = null; this.right = false; this.rill = 0; }
}
function BlackRiver_Afoot(net) { { net.Add("the way up from the pool", 1, false, 1.2000000476837158, 0, [BlackRiver_P(171, (-4.300000190734863), (-34), 2.4000000953674316, 3), BlackRiver_P(181, (-4.199999809265137), (-30), 1.7999999523162842, 2.799999952316284), BlackRiver_P(196, (-4.599999904632568), (-33), 1.600000023841858, 3), BlackRiver_P(212, (-5), (-26), 1.7000000476837158, 3.200000047683716), BlackRiver_P(232, (-5.400000095367432), (-20), 1.5, 2.799999952316284), BlackRiver_P(247, (-5.599999904632568), (-7), 1.7000000476837158, 2.5999999046325684), BlackRiver_P(253, (-5.699999809265137), 2, 2, 2.799999952316284), BlackRiver_P(256, (-5.800000190734863), 6, 2.4000000953674316, 3)]);
net.Hall("the dry hall", 257, (-5.800000190734863), 8, 9, 11, 9, 0.3499999940395355);
net.Add("the way up under the arch", 0, false, 1.2000000476837158, 0, [BlackRiver_P(261, (-5.599999904632568), 17, 2.200000047683716, 2.5999999046325684), BlackRiver_P(270, (-5.400000095367432), 34, 2, 2.299999952316284), BlackRiver_P(274, (-5.199999809265137), 56, 1.899999976158142, 2.200000047683716), BlackRiver_P(271, (-4.599999904632568), 80, 1.7999999523162842, 2.0999999046325684), BlackRiver_P(265, (-3.4000000953674316), 104, 1.7000000476837158, 2.200000047683716), BlackRiver_P(266, (-1.7999999523162842), 126, 1.7000000476837158, 2.200000047683716), BlackRiver_P(262, 0.30000001192092896, 141, 1.7999999523162842, 2.299999952316284), BlackRiver_P(256, 1.149999976158142, 147.3000030517578, 1.899999976158142, 2.299999952316284), BlackRiver_P(250.5, 1.350000023841858, 147.5, 2, 2.4000000953674316)]);
BlackRiver_Mark(net, 2, 172.8000030517578, (-4.199999809265137), (-33));
BlackRiver_Mark(net, 2, 256, (-5.599999904632568), 13);
BlackRiver_Mark(net, 1, 176, (-4.199999809265137), (-31.399999618530273));
BlackRiver_Mark(net, 1, 252, (-5.599999904632568), 1);
BlackRiver_Mark(net, 1, 262, (-5.599999904632568), 15.399999618530273);
}
}
function BlackRiver_Block(net, x, y, z, halfX, halfY, halfZ, turn, tilt) { let $1, $2, $3; { net.stones.push(($1 = new CaveStone(), ($1.kind = 0), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($3 = $1.half, $3.x = halfX, $3.y = halfY, $3.z = halfZ, $3), ($1.turn = turn), ($1.tilt = tilt), $1));
}
}
function BlackRiver_Cove(net) { { let cove = net.Hall("the cove", (-112), (-0.5), (-95), 53, 46, 60, 0.800000011920929);
(cove.skyFrom = 15);
(cove.fallX = 0.09000000357627869);
BlackRiver_Block(net, (-74), 3.5999999046325684, (-108), 2.5999999046325684, 1.899999976158142, 2.200000047683716, 0.5, 0.20000000298023224);
BlackRiver_Block(net, (-71), 3.9000000953674316, (-112.5), 1.7000000476837158, 2.200000047683716, 1.5, (-0.4000000059604645), (-0.20000000298023224));
BlackRiver_Block(net, (-72), 3.4000000953674316, (-80), 2.200000047683716, 1.7000000476837158, 2.799999952316284, 1, 0.15000000596046448);
BlackRiver_Block(net, (-76), 2.9000000953674316, (-76), 1.399999976158142, 1.600000023841858, 1.2999999523162842, 0.20000000298023224, 0.30000001192092896);
BlackRiver_Block(net, (-90), 3.0999999046325684, (-122), 3, 2.5999999046325684, 2.4000000953674316, 0.800000011920929, 0.10000000149011612);
BlackRiver_Pools(net, "the cove", (-150), (-66), (-150), (-40), 4);
}
}
function BlackRiver_Dark(net) { let $1; { BlackRiver_River(net, "the river", 0, 18, [BlackRiver_W((-138), (-96), 4, 74, 6.400000095367432, 0.4000000059604645), BlackRiver_W((-118), (-96), 4, 56, 6, 0.4000000059604645), BlackRiver_W((-98), (-95.5), 4, 36, 3.5999999046325684, 0.4000000059604645), BlackRiver_W((-84), (-95), 4, 22, 2.4000000953674316, 0.4000000059604645), BlackRiver_W((-73), (-95), 4, 13, 2.4000000953674316, 0.6000000238418579), BlackRiver_W((-66), (-95), 3.9800000190734863, 8.800000190734863, 2.4000000953674316, 2.200000047683716), BlackRiver_W((-60), (-95), 3.950000047683716, 7.199999809265137, 2.5, 1.9500000476837158), BlackRiver_W((-52), (-94.5), 3.9000000953674316, 7.400000095367432, 2.700000047683716, 2.4000000953674316), BlackRiver_W((-44), (-94), 3.859999895095825, 8, 2.700000047683716, 3), BlackRiver_W((-28), (-98), 3.7799999713897705, 8.399999618530273, 2.5999999046325684, 3.200000047683716), BlackRiver_W((-16), (-108), 3.7200000286102295, 8.199999809265137, 2.5999999046325684, 2.9000000953674316), BlackRiver_W((-8), (-118), 3.6600000858306885, 9, 2.700000047683716, 2.700000047683716), BlackRiver_W(2, (-124), 3.619999885559082, 20, 2.9000000953674316, 1), BlackRiver_W(20, (-127), 3.5999999046325684, 25, 3, 1), BlackRiver_W(36, (-125), 3.5899999141693115, 20, 3, 1), BlackRiver_W(46, (-121), 3.5799999237060547, 10.5, 3.5999999046325684, 1.5)]);
BlackRiver_River(net, "the low roof", 3, 18, [BlackRiver_W(46, (-121), 3.5799999237060547, 10.5, 3.5999999046325684, 1.5), BlackRiver_W(50.5, (-118.80000305175781), 3.569999933242798, 10, 3.9000000953674316, 0.699999988079071), BlackRiver_W(55, (-117), 3.565000057220459, 9.600000381469727, 4, 0.5199999809265137), BlackRiver_W(62, (-115), 3.559999942779541, 9.399999618530273, 4, 0.46000000834465027), BlackRiver_W(68.5, (-113.9000015258789), 3.549999952316284, 9.600000381469727, 3.9000000953674316, 0.5199999809265137), BlackRiver_W(73, (-113), 3.5399999618530273, 10, 3.5999999046325684, 1.2999999523162842)]);
BlackRiver_River(net, "the bay", 0, 18, [BlackRiver_W(73, (-113), 3.5399999618530273, 10, 3.5999999046325684, 1.5), BlackRiver_W(80, (-111.5), 3.5199999809265137, 12, 3, 1), BlackRiver_W(88, (-110), 3.5, 12, 2.799999952316284, 1), BlackRiver_W(97, (-106), 3.4600000381469727, 9.399999618530273, 2.700000047683716, 2.4000000953674316), BlackRiver_W(106, (-100), 3.4000000953674316, 8.399999618530273, 2.700000047683716, 3), BlackRiver_W(115, (-94), 3.3399999141693115, 8.399999618530273, 2.5999999046325684, 3), BlackRiver_W(123, (-90), 3.2899999618530273, 9.399999618530273, 2.5999999046325684, 2.5999999046325684), BlackRiver_W(131, (-88), 3.25, 11, 2.5999999046325684, 2.200000047683716)]);
let glass = net.Hall("the black glass", 20, 1, (-125.5), 31, 15.5, 13, 0.3499999940395355);
(glass.fallZ = 0.2199999988079071);
BlackRiver_Pools(net, "the black glass", (-8), 48, (-143), (-108), 3.5999999046325684);
let bay = net.Hall("the bay of the wreck", 87, 2.5, (-106.5), 14, 11.5, 8, 0.25);
(bay.fallZ = 0.1599999964237213);
BlackRiver_Pools(net, "the bay of the wreck", 74, 100, (-120), (-94), 3.509999990463257);
BlackRiver_Block(net, 12, 3.200000047683716, (-114.4000015258789), 1.2999999523162842, 0.8999999761581421, 1.600000023841858, 0.4000000059604645, 0.20000000298023224);
BlackRiver_Block(net, 30, 3, (-137), 1.7000000476837158, 1.2999999523162842, 1.2000000476837158, 0.8999999761581421, 0.10000000149011612);
BlackRiver_Drip(net, 3, 7, 0, (-134), 1.100000023841858, 13);
BlackRiver_Drip(net, 3, 33, 0, (-115.5), 0.800000011920929, 12);
BlackRiver_Drip(net, 3, 34.599998474121094, 0, (-114.19999694824219), 0.5, 12);
{ let i = 0;
for (; (i < 44); (i = (i + 1 | 0))) { let x = $f(2 + $f(38 * GorgeNoise_Hash(i, 1, 0, 647)));
let z = $f((-137) + $f(23 * GorgeNoise_Hash(i, 2, 0, 647)));
let across = $f($f(x - 20) / 31);
let along = $f($f(z + 125.5) / 15.5);
let top = $f($f(1 + $f(0.2199999988079071 * $f(z + 125.5))) + $f(13 * $f(0.20000000298023224 + $f(0.800000011920929 * $f(Math.sqrt(($1 = $f($f(1 - $f(across * across)) - $f(along * along)), ((0.029999999329447746 > $1) ? 0.029999999329447746 : $1))))))));
BlackRiver_Drip(net, 2, x, $f(top + 0.5), z, $f(0.10000000149011612 + $f(0.2199999988079071 * GorgeNoise_Hash(i, 3, 0, 647))), $f(0.8999999761581421 + $f($f(2.5999999046325684 * GorgeNoise_Hash(i, 4, 0, 647)) * GorgeNoise_Hash(i, 5, 0, 647))));
}
}
}
}
function BlackRiver_Drip(net, kind, x, y, z, round, tall) { let $1, $2, $3; { net.stones.push(($1 = new CaveStone(), ($1.kind = kind), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($3 = $1.half, $3.x = round, $3.y = tall, $3.z = round, $3), $1));
}
}
function BlackRiver_Luck(i, k) { { return GorgeNoise_Hash(i, k, 0, 647);
}
}
function BlackRiver_Make() { { let net = HollowWayIn_Make();
BlackRiver_Cove(net);
BlackRiver_Dark(net);
BlackRiver_ToTheFall(net);
BlackRiver_ToTheLake(net);
BlackRiver_Afoot(net);
return net;
}
}
function BlackRiver_Mark(net, mark, x, y, z) { let $1, $2; { net.marks.push(($1 = new CaveMarked(), ($1.mark = mark), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($1.size = 1), $1));
}
}
function BlackRiver_OutOfTheHall(x, z) { BlackRiver_OutOfTheHall$(x, z); return new Vector3($r[0], $r[1], $r[2]); }
function BlackRiver_OutOfTheHall$(x, z) { { let a = $f(x + 108);
let b = $f(z + 58);
$r[0] = $f(309.5 + $f($f(a + b) * 0.7071067690849304)), $r[1] = 0, $r[2] = $f(50 + $f($f(b - a) * 0.7071067690849304));
return;
}
}
function BlackRiver_P(x, y, z, wide, high) { { return new PassagePoint().$new(x, y, z, wide, high);
}
}
function BlackRiver_Pools(net, name, west, east, south, north, level) { let $1; { net.pools.push(($1 = new CavePool(), ($1.name = name), ($1.west = west), ($1.east = east), ($1.south = south), ($1.north = north), ($1.level = level), ($1.deepest = $f(level - 9)), $1));
}
}
function BlackRiver_River(net, name, kind, flow, points) { { (net.Add(name, kind, ((name !== "the loud arm") && (name !== "the pool under the fall")), 0.8999999761581421, 0, points).flow = flow);
}
}
function BlackRiver_ToTheFall(net) { { let fork = net.Hall("the fork of the river", 136, 1.75, (-86.5), 12, 10, 9, 0.15000000596046448);
(fork.fallX = 0.2199999988079071);
(fork.fallZ = 0.029999999329447746);
BlackRiver_Block(net, 146.5, 3.700000047683716, (-89.5), 1.5, 1.2999999523162842, 1.2000000476837158, 0.4000000059604645, 0.10000000149011612);
BlackRiver_Pools(net, "the fork of the river", 122, 146, (-99), (-75), 3.240000009536743);
BlackRiver_River(net, "the loud arm", 1, 11, [BlackRiver_W(131, (-88), 3.25, 9, 2.5999999046325684, 4), BlackRiver_W(137, (-82.5), 3.2200000286102295, 8.399999618530273, 2.5, 5.5), BlackRiver_W(144, (-77), 3.1700000762939453, 9, 2.4000000953674316, 6.400000095367432), BlackRiver_W(150, (-71), 3.0999999046325684, 7, 2.200000047683716, 6.800000190734863), BlackRiver_W(155, (-64), 3.0199999809265137, 6.599999904632568, 1.899999976158142, 7), BlackRiver_W(158, (-57), 2.9200000762939453, 6, 1.5, 7), BlackRiver_W(160, (-50), 2.799999952316284, 5.599999904632568, 1, 7), BlackRiver_W(161.5, (-45.5), 2.7200000286102295, 6, 1, 7)]);
(net.Hall("the hall of the fall", 164, (-7.199999809265137), (-36), 11, 11.5, 19, 0.25).fallX = 0.30000001192092896);
BlackRiver_River(net, "the pool under the fall", 0, 5, [BlackRiver_W(161.5, (-44), (-5), 9, 3.200000047683716, 1), BlackRiver_W(162.5, (-37), (-5), 11, 3, 1), BlackRiver_W(163.5, (-30), (-5), 8, 2.4000000953674316, 1)]);
BlackRiver_Pools(net, "the hall of the fall", 150, 178, (-50), (-22), (-5));
BlackRiver_Block(net, 156, (-5.400000095367432), (-31), 1.399999976158142, 1.2000000476837158, 1.600000023841858, 0.5, 0.30000001192092896);
}
}
function BlackRiver_ToTheLake(net) { let $1, $2, $3, $4; { BlackRiver_River(net, "the quiet arm", 0, 7, [BlackRiver_W(131, (-88), 3.25, 9, 2.5999999046325684, 2), BlackRiver_W(137, (-93.5), 3.2200000286102295, 7.400000095367432, 2.5, 2), BlackRiver_W(143, (-99.5), 3.190000057220459, 6.400000095367432, 2.5, 1.899999976158142), BlackRiver_W(152, (-104.5), 3.1500000953674316, 6.599999904632568, 2.4000000953674316, 2.4000000953674316), BlackRiver_W(161, (-106), 3.0999999046325684, 7, 1.899999976158142, 3)]);
BlackRiver_River(net, "the race", 1, 7, [BlackRiver_W(161, (-106), 3.0999999046325684, 7, 1.899999976158142, 4), BlackRiver_W(168, (-103.5), 3, 6.400000095367432, 1.0499999523162842, 6), BlackRiver_W(176, (-99), 2.6500000953674316, 6.199999809265137, 0.800000011920929, 8), BlackRiver_W(184, (-101), 2.25, 6.199999809265137, 0.75, 9), BlackRiver_W(192, (-104), 1.850000023841858, 6, 0.7200000286102295, 9), BlackRiver_W(200, (-100.5), 1.4500000476837158, 6.199999809265137, 0.75, 9), BlackRiver_W(208, (-95.5), 1.0499999523162842, 6, 0.75, 9), BlackRiver_W(216, (-92), 0.699999988079071, 6.599999904632568, 0.8999999761581421, 9), BlackRiver_W(223, (-90), 0.5, 8, 1.7000000476837158, 10)]);
BlackRiver_Block(net, 173.1999969482422, 2.5999999046325684, (-103.0999984741211), 0.6000000238418579, 0.8999999761581421, 0.699999988079071, 0.4000000059604645, 0.20000000298023224);
BlackRiver_Block(net, 182.1999969482422, 2.200000047683716, (-97.69999694824219), 0.6000000238418579, 0.800000011920929, 0.699999988079071, 1, 0.10000000149011612);
BlackRiver_Block(net, 190.39999389648438, 1.7999999523162842, (-106.69999694824219), 0.6000000238418579, 0.8999999761581421, 0.699999988079071, 0.20000000298023224, 0.20000000298023224);
BlackRiver_Block(net, 201.60000610351562, 1.399999976158142, (-96.9000015258789), 0.6000000238418579, 0.8999999761581421, 0.6000000238418579, 0.699999988079071, (-0.10000000149011612));
BlackRiver_Block(net, 210.60000610351562, 0.8999999761581421, (-97.5), 0.6000000238418579, 0.800000011920929, 0.699999988079071, 0.10000000149011612, 0.20000000298023224);
BlackRiver_River(net, "the rain", 0, 7, [BlackRiver_W(223, (-90), 0.5, 8, 1.7000000476837158, 4), BlackRiver_W(232, (-87.5), 0.44999998807907104, 15, 2.4000000953674316, 1), BlackRiver_W(246, (-84.5), 0.4300000071525574, 21, 2.799999952316284, 1), BlackRiver_W(262, (-82), 0.41999998688697815, 17, 2.799999952316284, 1), BlackRiver_W(273, (-78), 0.4000000059604645, 8, 2.5999999046325684, 2.4000000953674316)]);
let rain = net.Hall("the hall of rain", 248, (-1.899999976158142), (-84), 29, 21, 40, 0.5);
(rain.fallZ = 0.1599999964237213);
BlackRiver_Pools(net, "the hall of rain", 220, 276, (-106), (-62), 0.4300000071525574);
BlackRiver_Drip(net, 3, 241, (-4), (-95), 2, 40);
BlackRiver_Drip(net, 1, 256.5, (-1), (-70.5), 1.2999999523162842, 5.5);
BlackRiver_Drip(net, 1, 259, (-1), (-69), 0.800000011920929, 3.5999999046325684);
BlackRiver_Block(net, 252, 0.8999999761581421, (-67.5999984741211), 1.600000023841858, 1, 1.399999976158142, 0.30000001192092896, 0.15000000596046448);
BlackRiver_River(net, "the last water", 0, 7, [BlackRiver_W(273, (-78), 0.4000000059604645, 8, 2.5999999046325684, 2.4000000953674316), BlackRiver_W(281, (-73), 0.3400000035762787, 6.400000095367432, 2.5, 2.200000047683716), BlackRiver_W(290, (-65), 0.27000001072883606, 6.199999809265137, 2.5, 2.299999952316284), BlackRiver_W(299, (-55.5), 0.18000000715255737, 6.199999809265137, 2.5999999046325684, 2.5999999046325684), BlackRiver_W(311, (-48), 0.10000000149011612, 6.599999904632568, 2.700000047683716, 3), BlackRiver_W(320, (-42), 0.05000000074505806, 8, 3, 3.5999999046325684), BlackRiver_W(326, (-38.599998474121094), 0.029999999329447746, 11, 3.4000000953674316, 5), BlackRiver_W(334, (-34), 0.019999999552965164, 20, 4, 7)]);
let over = [[(-31.299999237060547), (-100), 16], [(-33), (-86), 18], [(-35.5), (-72), 17], [(-31), (-58), 16], [(-22), (-40), 26], [(-24), (-10), 30], [(-40), 22, 26]];
let across = $made(over.length, () => new PassagePoint());
{ let i = 0;
for (; (i < over.length); (i = (i + 1 | 0))) { $1 = $f($at(over, i)[0] + 108), $2 = $f($at(over, i)[1] + 58);
let at$x = $f(309.5 + $f($f($1 + $2) * 0.7071067690849304)), at$y = 0, at$z = $f(50 + $f($f($2 - $1) * 0.7071067690849304));
$put(across, i, BlackRiver_W(at$x, at$z, 0.019999999552965164, $at(over, i)[2], 4.400000095367432, 9));
}
}
BlackRiver_River(net, "the lake\u0027s water", 0, 1.399999976158142, across);
net.Hall("the lake", 354.79998779296875, (-5), 41.5, 67, 60, 34, 0.30000001192092896);
BlackRiver_Pools(net, "the lake", 326, 440, (-46), 100, 0.019999999552965164);
for (let p of [new Vector3((-22), 7.5, (-72)), new Vector3((-38), 4.400000095367432, (-44))]) { { $3 = $f(p.x + 108), $4 = $f(p.z + 58);
let at$x = $f(309.5 + $f($f($3 + $4) * 0.7071067690849304)), at$y = 0, at$z = $f(50 + $f($f($4 - $3) * 0.7071067690849304));
BlackRiver_Drip(net, 3, at$x, (-6), at$z, p.y, 30);
}
}
}
}
function BlackRiver_W(x, z, level, wide, deep, roof) { let $1; { return ($1 = new PassagePoint().$new(x, $f(level - deep), z, wide, $f(deep + roof)), ($1.deep = deep), $1);
}
}
function GorgeNoise_At(x, y, z, salt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { let i = $i(Math.floor(x));
let j = $i(Math.floor(y));
let k = $i(Math.floor(z));
let u = ($1 = $f(x - $f(i)), $f($f($1 * $1) * $f(3 - $f(2 * $1))));
let v = ($2 = $f(y - $f(j)), $f($f($2 * $2) * $f(3 - $f(2 * $2))));
let w = ($3 = $f(z - $f(k)), $f($f($3 * $3) * $f(3 - $f(2 * $3))));
let a = ($6 = ($4 = GorgeNoise_Hash(i, j, k, salt), $5 = GorgeNoise_Hash((i + 1 | 0), j, k, salt), $f($4 + $f($f($5 - $4) * Mathf_Clamp01(u)))), $9 = ($7 = GorgeNoise_Hash(i, (j + 1 | 0), k, salt), $8 = GorgeNoise_Hash((i + 1 | 0), (j + 1 | 0), k, salt), $f($7 + $f($f($8 - $7) * Mathf_Clamp01(u)))), $f($6 + $f($f($9 - $6) * Mathf_Clamp01(v))));
let b = ($12 = ($10 = GorgeNoise_Hash(i, j, (k + 1 | 0), salt), $11 = GorgeNoise_Hash((i + 1 | 0), j, (k + 1 | 0), salt), $f($10 + $f($f($11 - $10) * Mathf_Clamp01(u)))), $15 = ($13 = GorgeNoise_Hash(i, (j + 1 | 0), (k + 1 | 0), salt), $14 = GorgeNoise_Hash((i + 1 | 0), (j + 1 | 0), (k + 1 | 0), salt), $f($13 + $f($f($14 - $13) * Mathf_Clamp01(u)))), $f($12 + $f($f($15 - $12) * Mathf_Clamp01(v))));
return $f($f($f(a + $f($f(b - a) * Mathf_Clamp01(w))) * 2) - 1);
}
}
function GorgeNoise_Block(along, up, wide, tall, soft, salt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let row = $i(Math.floor($f(up / tall)));
let shifted = $f($f($f(along / wide) + $f(0.5 * $f((row & 1)))) + $f(0.3499999940395355 * GorgeNoise_Hash(row, 1, 5, salt)));
let v = $f($f(up / tall) - $f(row));
let col = $i(Math.floor(shifted));
let u = $f(shifted - $f(col));
let own = ($1 = GorgeNoise_Hash(row, col, 11, salt), (($1 < 0.1599999964237213) ? 1 : (($1 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($1 - 0.47999998927116394) * 1.2999999523162842))));
let edgeU = $f(soft / wide);
let edgeV = $f(soft / tall);
let beside = ((u < edgeU) ? ($3 = $f($f(own + ($2 = GorgeNoise_Hash(row, (col - 1 | 0), 11, salt), (($2 < 0.1599999964237213) ? 1 : (($2 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($2 - 0.47999998927116394) * 1.2999999523162842))))) * 0.5), $f($3 + $f($f(own - $3) * Mathf_Clamp01(($4 = $f(u / edgeU), $f($f($4 * $4) * $f(3 - $f(2 * $4)))))))) : ((u > $f(1 - edgeU)) ? ($6 = $f($f(own + ($5 = GorgeNoise_Hash(row, (col + 1 | 0), 11, salt), (($5 < 0.1599999964237213) ? 1 : (($5 > 0.800000011920929) ? (-0.8999999761581421) : $f($f($5 - 0.47999998927116394) * 1.2999999523162842))))) * 0.5), $f($6 + $f($f(own - $6) * Mathf_Clamp01(($7 = $f($f(1 - u) / edgeU), $f($f($7 * $7) * $f(3 - $f(2 * $7)))))))) : own));
let rim = ($9 = $f(($8 = $f(1 - u), ((u < $8) ? u : $8)) * wide), $11 = $f(($10 = $f(1 - v), ((v < $10) ? v : $10)) * tall), (($9 < $11) ? $9 : $11));
let joint = Mathf_Clamp01($f(1 - $f(rim / $f(soft * 0.800000011920929))));
let fade = ((v < edgeV) ? ($12 = $f(v / edgeV), $f($f($12 * $12) * $f(3 - $f(2 * $12)))) : ((v > $f(1 - edgeV)) ? ($13 = $f($f(1 - v) / edgeV), $f($f($13 * $13) * $f(3 - $f(2 * $13)))) : 1));
return $f($f(beside * $f(0.550000011920929 + $f(0.44999998807907104 * fade))) + $f($f(0.2800000011920929 * joint) * joint));
}
}
function GorgeNoise_Eased(t) { { return $f($f(t * t) * $f(3 - $f(2 * t)));
}
}
function GorgeNoise_Hash(x, y, z, salt) { { { let h = ((((Math.imul((x >>> 0), 374761393) >>> 0) + (Math.imul((y >>> 0), 668265263) >>> 0) >>> 0) + (Math.imul((z >>> 0), 2147483647) >>> 0) >>> 0) + (Math.imul((salt >>> 0), 2246822519) >>> 0) >>> 0);
(h = (Math.imul(((h ^ (h >>> 13)) >>> 0), 1274126177) >>> 0));
(h = ((h ^ (h >>> 16)) >>> 0));
(h = (Math.imul(((h ^ (h >>> 15)) >>> 0), 2246822519) >>> 0));
(h = ((h ^ (h >>> 13)) >>> 0));
return $f($f(((h & 16777215) >>> 0)) / 16777215);
}
}
}
function GorgeNoise_Out(row, col, salt) { { let h = GorgeNoise_Hash(row, col, 11, salt);
return ((h < 0.1599999964237213) ? 1 : ((h > 0.800000011920929) ? (-0.8999999761581421) : $f($f(h - 0.47999998927116394) * 1.2999999523162842)));
}
}
function HollowWayIn_Before(net) { let $1; { net.Add("sea cave", 0, true, 0, 0, [HollowWayIn_P(0, 0.20000000298023224, (-1), 12, 8.399999618530273), HollowWayIn_P(8, 0.8999999761581421, 0.5, 10, 6.599999904632568), HollowWayIn_P(15, 0.699999988079071, 0, 8, 5.400000095367432), HollowWayIn_P(20, (-0.6000000238418579), 0, 6.400000095367432, 5), HollowWayIn_P(23.5, (-2.799999952316284), 0, 4.599999904632568, 5.599999904632568)]);
net.Add("the mouth", 0, false, 0, 0, [HollowWayIn_P((-24), (-5), (-4), 24, 17), HollowWayIn_P((-9), (-1.600000023841858), (-2), 16, 11), HollowWayIn_P(0, 0.20000000298023224, (-1), 12, 8.399999618530273)]);
net.Add("the dive", 0, true, 0, 0, [HollowWayIn_P(22.5, (-3), 0, 3.200000047683716, 2.4000000953674316), HollowWayIn_P(26, (-3.5999999046325684), 0.6000000238418579, 2.0999999046325684, 1.7999999523162842), HollowWayIn_P(29.5, (-3.4000000953674316), 1.600000023841858, 2, 1.7999999523162842), HollowWayIn_P(32, (-3.0999999046325684), 2.200000047683716, 2.4000000953674316, 2.200000047683716), HollowWayIn_P(35, (-3.700000047683716), 1.7999999523162842, 1.899999976158142, 1.7000000476837158), HollowWayIn_P(38.5, (-3.5), 0.800000011920929, 2.0999999046325684, 1.899999976158142), HollowWayIn_P(41.5, (-3), 0.6000000238418579, 3, 2.5999999046325684)]);
net.Hall("the pocket", 31.799999237060547, (-2.4000000953674316), 2.0999999046325684, 1.5, 1.350000023841858, 3.5, 0.05000000074505806);
net.Hall("the grey pool", 43, (-3.200000047683716), 0.6000000238418579, 4.199999809265137, 3.4000000953674316, 7, 0.10000000149011612);
net.Add("the shore", 0, true, 0, 0, [HollowWayIn_P(42.5, (-2.9000000953674316), 0.6000000238418579, 5, 5), HollowWayIn_P(46, (-1.5), 0.800000011920929, 5, 5), HollowWayIn_P(50, 0.4000000059604645, 1.399999976158142, 5, 5), HollowWayIn_P(53, 1, 2.4000000953674316, 5, 5)]);
(net.Hall("the grey hall", 53, 1, 2.5, 12, 9.5, 10.5, 0.4000000059604645).fallX = 0.07000000029802322);
net.Add("the slit", 6, false, 0, 0, [HollowWayIn_P(51, 9, 4, 2.200000047683716, 2.200000047683716), HollowWayIn_P(49.5, 17, 6, 1.2999999523162842, 1.2999999523162842), HollowWayIn_P(49, 27, 6.599999904632568, 1.600000023841858, 1.600000023841858)]);
net.pools.push(($1 = new CavePool(), ($1.name = "sea"), ($1.west = (-40)), ($1.east = 49.5), ($1.south = (-20)), ($1.north = 20), ($1.level = 0), ($1.deepest = (-9)), $1));
HollowWayIn_Block(net, 57, 1.2999999523162842, (-2.5999999046325684), 1.600000023841858, 0.800000011920929, 1.100000023841858, 0.4000000059604645, 0.20000000298023224);
HollowWayIn_Block(net, 57.599998474121094, 1.399999976158142, 9, 1.2000000476837158, 1, 0.8999999761581421, 1.100000023841858, (-0.25));
HollowWayIn_Block(net, 50.599998474121094, 0.699999988079071, 6.599999904632568, 1, 0.6000000238418579, 1.399999976158142, 0.20000000298023224, 0.15000000596046448);
HollowWayIn_Block(net, 11.5, 0.6000000238418579, (-3.200000047683716), 1.100000023841858, 0.699999988079071, 0.8999999761581421, 0.699999988079071, 0.20000000298023224);
HollowWayIn_Block(net, 5, 0.6000000238418579, 3.5999999046325684, 1.399999976158142, 0.800000011920929, 1, (-0.5), 0.10000000149011612);
HollowWayIn_Drip(net, 2, 55, 11.199999809265137, 0.5, 0.5, 2.5999999046325684);
HollowWayIn_Drip(net, 2, 56.400001525878906, 10.800000190734863, 1.600000023841858, 0.3499999940395355, 1.7999999523162842);
HollowWayIn_Drip(net, 1, 55, 1, 0.5, 0.5, 1.2999999523162842);
}
}
function HollowWayIn_Black(net) { { net.Add("the pit", 6, true, 1.399999976158142, 0, [HollowWayIn_P(137.39999389648438, 11.199999809265137, 58.20000076293945, 1.899999976158142, 1.899999976158142), HollowWayIn_P(137.8000030517578, 6, 58.20000076293945, 2.0999999046325684, 2.0999999046325684), HollowWayIn_P(138, 2, 58.400001525878906, 2.5999999046325684, 2.5999999046325684)]);
net.Add("under the pit", 0, true, 1.399999976158142, 0.05999999865889549, [HollowWayIn_P(138, 2, 58.400001525878906, 2.4000000953674316, 2.200000047683716), HollowWayIn_P(142.5, 1.899999976158142, 60, 2, 1.7999999523162842), HollowWayIn_P(147, 1.75, 63, 2.799999952316284, 2.200000047683716), HollowWayIn_P(151, 1.7000000476837158, 65, 4.400000095367432, 3.5999999046325684)]);
let black = net.Hall("the black hall", 178, 1.5, 72, 34, 25, 24, 0.550000011920929);
(black.fallX = (-0.012000000104308128));
net.Add("the rill", 0, true, 0, 0.07000000029802322, [HollowWayIn_P(150, 1.6200000047683716, 64.5999984741211, 2.4000000953674316, 1.600000023841858), HollowWayIn_P(158, 1.350000023841858, 66, 1.5, 1.399999976158142), HollowWayIn_P(167, 1.2999999523162842, 70.5, 1.399999976158142, 1.399999976158142), HollowWayIn_P(176, 1.2000000476837158, 70, 1.399999976158142, 1.399999976158142), HollowWayIn_P(186, 1.100000023841858, 75, 1.5, 1.399999976158142), HollowWayIn_P(196, 0.9800000190734863, 77.5, 1.5, 1.399999976158142), HollowWayIn_P(208, 0.8600000143051147, 80, 1.600000023841858, 1.399999976158142), HollowWayIn_P(216, 0.800000011920929, 81.5, 1.399999976158142, 1.399999976158142)]);
{ let i = 0;
for (; (i < 46); (i = (i + 1 | 0))) { let a = GorgeNoise_Hash(i, 1, 0, 354);
let b = GorgeNoise_Hash(i, 2, 0, 354);
let size = $f(0.3499999940395355 + $f($f(1.5 * GorgeNoise_Hash(i, 3, 0, 354)) * GorgeNoise_Hash(i, 4, 0, 354)));
let x = $f(150 + $f(a * 56));
let z = $f(50 + $f(b * 44));
if ((Math.abs($f(z - $f(65 + $f($f(79 - 65) * Mathf_Clamp01($f($f(x - 150) / 58)))))) < $f(3.5999999046325684 + size))) { continue;
}HollowWayIn_Block(net, x, $f($f($f(black.at.y + $f($f(x - black.at.x) * black.fallX)) + $f($f(z - black.at.z) * black.fallZ)) + $f(size * 0.25)), z, $f(size * 1.2999999523162842), $f(size * 0.699999988079071), size, $f($f(GorgeNoise_Hash(i, 5, 0, 354) * 3) - 1.5), $f($f(GorgeNoise_Hash(i, 6, 0, 354) * 0.699999988079071) - 0.3499999940395355));
}
}
HollowWayIn_Drip(net, 3, 171, 0.800000011920929, 80.5, 1.5, 24);
HollowWayIn_Drip(net, 1, 173.39999389648438, 1.2999999523162842, 82, 0.800000011920929, 3.4000000953674316);
HollowWayIn_Drip(net, 1, 168.60000610351562, 1.2999999523162842, 78.5999984741211, 0.5, 1.5);
HollowWayIn_Drip(net, 1, 186, 1.2000000476837158, 63, 0.8999999761581421, 4.400000095367432);
HollowWayIn_Drip(net, 1, 188, 1.2000000476837158, 61.400001525878906, 0.550000011920929, 2);
HollowWayIn_Block(net, 162, 1.100000023841858, 91.30000305175781, 1.7999999523162842, 1, 1.100000023841858, 0.30000001192092896, 0.11999999731779099);
net.Hall("the fork", 214, 1.0499999523162842, 83, 6, 5.400000095367432, 5.400000095367432, 0.15000000596046448);
}
}
function HollowWayIn_Block(net, x, y, z, halfX, halfY, halfZ, turn, tilt) { let $1, $2, $3; { net.stones.push(($1 = new CaveStone(), ($1.kind = 0), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($3 = $1.half, $3.x = halfX, $3.y = halfY, $3.z = halfZ, $3), ($1.turn = turn), ($1.tilt = tilt), $1));
}
}
function HollowWayIn_Drip(net, kind, x, y, z, round, tall) { let $1, $2, $3; { net.stones.push(($1 = new CaveStone(), ($1.kind = kind), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($3 = $1.half, $3.x = round, $3.y = tall, $3.z = round, $3), $1));
}
}
function HollowWayIn_Left(net) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24; { net.holds.push(($1 = new CaveHold(), ($1.name = "the pit"), ($2 = $1.from, $2.x = 138.75, $2.y = 3, $2.z = 57.5, $2), ($3 = $1.to, $3.x = 136.9499969482422, $3.y = 9.350000381469727, $3.z = 57.5, $3), ($4 = $1.outward, $4.x = 0.11999999731779099, $4.y = 0, $4.z = 0.9900000095367432, $4), ($5 = $1.over, $5.x = 135.39999389648438, $5.y = 9, $5.z = 58.400001525878906, $5), ($6 = $1.under, $6.x = 138.3000030517578, $6.y = 2, $6.z = 58.70000076293945, $6), ($1.fromAbove = true), $1));
net.holds.push(($7 = new CaveHold(), ($7.name = "the balcony"), ($8 = $7.from, $8.x = 163.5, $8.y = 2.5999999046325684, $8.z = 94.55000305175781, $8), ($9 = $7.to, $9.x = 163.39999389648438, $9.y = 6.700000286102295, $9.z = 94.75, $9), ($10 = $7.outward, $10.x = 0, $10.y = 0, $10.z = (-1), $10), ($11 = $7.over, $11.x = 163, $11.y = 6.400000095367432, $11.z = 97.5999984741211, $11), ($12 = $7.under, $12.x = 163.39999389648438, $12.y = 1.600000023841858, $12.z = 93.19999694824219, $12), ($7.rope = true), $7));
net.holds.push(($13 = new CaveHold(), ($13.name = "the chimney"), ($14 = $13.from, $14.x = 253.89999389648438, $14.y = 2.299999952316284, $14.z = 55.900001525878906, $14), ($15 = $13.to, $15.x = 253.89999389648438, $15.y = 8.15000057220459, $15.z = 55.5, $15), ($16 = $13.outward, $16.x = (-0.9800000190734863), $16.y = 0, $16.z = 0.10000000149011612, $16), ($17 = $13.over, $17.x = 253.5, $17.y = 7.800000190734863, $17.z = 57.20000076293945, $17), ($18 = $13.under, $18.x = 252.60000610351562, $18.y = 1.2999999523162842, $18.z = 56, $18), $13));
net.holds.push(($19 = new CaveHold(), ($19.name = "the upper chimney"), ($20 = $19.from, $20.x = 253.14999389648438, $20.y = 8.800000190734863, $20.z = 58.20000076293945, $20), ($21 = $19.to, $21.x = 253.1999969482422, $21.y = 14.950000762939453, $21.z = 58, $21), ($22 = $19.outward, $22.x = 1, $22.y = 0, $22.z = 0, $22), ($23 = $19.over, $23.x = 255.39999389648438, $23.y = 14.600000381469727, $23.z = 56.900001525878906, $23), ($24 = $19.under, $24.x = 253.8000030517578, $24.y = 7.800000190734863, $24.z = 57.900001525878906, $24), $19));
HollowWayIn_Mark(net, 2, 48.599998474121094, 0.699999988079071, 5);
HollowWayIn_Mark(net, 2, 111.5999984741211, 9.399999618530273, 60.900001525878906);
HollowWayIn_Mark(net, 2, 152.60000610351562, 1.600000023841858, 67.4000015258789);
HollowWayIn_Mark(net, 2, 212.60000610351562, 1.0499999523162842, 79.5999984741211);
HollowWayIn_Mark(net, 2, 201.1999969482422, 6.400000095367432, 119);
HollowWayIn_Mark(net, 2, 250.60000610351562, 1.2999999523162842, 56.70000076293945);
HollowWayIn_Mark(net, 6, 181, 10.300000190734863, 162.39999389648438);
HollowWayIn_Mark(net, 7, 187.39999389648438, 11.399999618530273, 160);
HollowWayIn_Mark(net, 5, 98.5999984741211, 9.199999809265137, 49.79999923706055);
HollowWayIn_Mark(net, 5, 154, 1.600000023841858, 62.599998474121094);
HollowWayIn_Mark(net, 5, 211, 1.0499999523162842, 80.80000305175781);
HollowWayIn_Mark(net, 5, 203, 6.400000095367432, 117);
{ let x = 154;
for (; (x < 210); (x = $f(x + 5.5))) { HollowWayIn_Mark(net, 1, x, 1.399999976158142, $f(66.5999984741211 + $f($f(81.5999984741211 - 66.5999984741211) * Mathf_Clamp01($f($f(x - 154) / 55)))));
}}
}
}
function HollowWayIn_Make() { { let net = new PassageNet().$new(314);
HollowWayIn_Before(net);
HollowWayIn_Narrower(net);
HollowWayIn_Black(net);
HollowWayIn_Wrong(net);
HollowWayIn_Onward(net);
HollowWayIn_Left(net);
return net;
}
}
function HollowWayIn_Mark(net, mark, x, y, z) { let $1, $2; { net.marks.push(($1 = new CaveMarked(), ($1.mark = mark), ($2 = $1.at, $2.x = x, $2.y = y, $2.z = z, $2), ($1.size = 1), $1));
}
}
function HollowWayIn_Narrower(net) { { net.Add("the canyon", 2, true, 1.399999976158142, 0, [HollowWayIn_P(61, 1.600000023841858, 5, 1.899999976158142, 6.5), HollowWayIn_P(68, 2.5999999046325684, 11, 1.5, 6.400000095367432), HollowWayIn_P(65.5, 3.4000000953674316, 20, 1.350000023841858, 6), HollowWayIn_P(73.5, 4.400000095367432, 27.5, 1.25, 5.599999904632568), HollowWayIn_P(83, 5.400000095367432, 23.5, 1.2000000476837158, 5.199999809265137), HollowWayIn_P(89.5, 6.5, 31, 1.100000023841858, 4.800000190734863), HollowWayIn_P(84.5, 7.599999904632568, 40, 1.0499999523162842, 4.400000095367432), HollowWayIn_P(91, 8.699999809265137, 47, 1, 3.799999952316284), HollowWayIn_P(96, 9.100000381469727, 50, 1.2000000476837158, 3)]);
net.Hall("the first rest", 98, 9.199999809265137, 51.5, 3.200000047683716, 3, 3.5999999046325684, 0.11999999731779099);
net.Add("the squeeze", 4, true, 1.399999976158142, 0, [HollowWayIn_P(100, 9.300000190734863, 53, 0.6200000047683716, 2.4000000953674316), HollowWayIn_P(102.5, 9.399999618530273, 54.599998474121094, 0.44999998807907104, 2.299999952316284), HollowWayIn_P(105.5, 9.5, 55.20000076293945, 0.41999998688697815, 2.200000047683716), HollowWayIn_P(108.5, 9.5, 57, 0.46000000834465027, 2.299999952316284), HollowWayIn_P(110.5, 9.399999618530273, 58.599998474121094, 0.6600000262260437, 2.299999952316284)]);
net.Hall("the breath", 112, 9.350000381469727, 59.599998474121094, 1.899999976158142, 1.7999999523162842, 2.700000047683716, 0.05000000074505806);
net.Add("the crawl", 3, true, 1.399999976158142, 0.20000000298023224, [HollowWayIn_P(113, 9.25, 60.20000076293945, 1.600000023841858, 1.100000023841858), HollowWayIn_P(116, 9.199999809265137, 62, 1.5, 0.8399999737739563), HollowWayIn_P(119, 9.170000076293945, 64.5999984741211, 1.2999999523162842, 0.7799999713897705), HollowWayIn_P(122.5, 9.149999618530273, 66, 1.600000023841858, 1), HollowWayIn_P(125.5, 9.119999885559082, 64.5999984741211, 1.149999976158142, 0.7599999904632568), HollowWayIn_P(128, 9.079999923706055, 61.599998474121094, 1.2999999523162842, 0.7799999713897705), HollowWayIn_P(131, 9.050000190734863, 60.20000076293945, 1.7000000476837158, 1.0499999523162842), HollowWayIn_P(133, 9, 59, 1.7999999523162842, 1.5)]);
net.Hall("the bell", 122.30000305175781, 9.149999618530273, 66.0999984741211, 1.25, 1.100000023841858, 2, 0.029999999329447746);
net.Hall("over the pit", 135.1999969482422, 9, 58.400001525878906, 2.5999999046325684, 2.299999952316284, 3.5999999046325684, 0.05000000074505806);
}
}
function HollowWayIn_Onward(net) { let $1; { net.Add("the low arch", 0, true, 1.399999976158142, 0.09000000357627869, [HollowWayIn_P(216, 0.8500000238418579, 81, 1.5, 1.350000023841858), HollowWayIn_P(221, 0.800000011920929, 76, 1.2000000476837158, 1.2000000476837158), HollowWayIn_P(229, 0.949999988079071, 72.5, 1.100000023841858, 1.4500000476837158), HollowWayIn_P(236, 1.0499999523162842, 77, 1.100000023841858, 1.7999999523162842), HollowWayIn_P(243, 1.100000023841858, 72, 1.100000023841858, 1.600000023841858), HollowWayIn_P(241, 1.149999976158142, 63.5, 1.2000000476837158, 1.850000023841858), HollowWayIn_P(247, 1.25, 57, 1.2000000476837158, 1.899999976158142), HollowWayIn_P(251.39999389648438, 1.2999999523162842, 56, 1.600000023841858, 2.4000000953674316), HollowWayIn_P(253.3000030517578, 1.2999999523162842, 56, 1.600000023841858, 2.4000000953674316)]);
net.Add("the chimney", 6, true, 1.399999976158142, 0, [HollowWayIn_P(253.1999969482422, 1.2999999523162842, 56, 1.7000000476837158, 1.7000000476837158), HollowWayIn_P(253.3000030517578, 5, 55.70000076293945, 1.350000023841858, 1.350000023841858), HollowWayIn_P(253.1999969482422, 9.800000190734863, 55.599998474121094, 1.600000023841858, 1.600000023841858)]);
net.Hall("the perch", 253.5, 7.800000190734863, 57.099998474121094, 1.5, 1.7000000476837158, 2.5, 0.029999999329447746);
net.Add("the upper chimney", 6, true, 1.399999976158142, 0, [HollowWayIn_P(253.6999969482422, 8, 58.099998474121094, 1.7000000476837158, 1.7000000476837158), HollowWayIn_P(253.89999389648438, 11, 58.20000076293945, 1.399999976158142, 1.399999976158142), HollowWayIn_P(253.8000030517578, 16.600000381469727, 57.900001525878906, 1.7999999523162842, 1.7999999523162842)]);
net.Hall("over the chimney", 255.6999969482422, 14.600000381469727, 56.20000076293945, 2.5, 2.5, 2.799999952316284, 0.05000000074505806);
net.Add("the breathing crack", 5, true, 1.399999976158142, 0, [HollowWayIn_P(256.79998779296875, 14.649999618530273, 54.599998474121094, 0.8999999761581421, 3), HollowWayIn_P(261, 16, 52, 0.6200000047683716, 4), HollowWayIn_P(268, 18.399999618530273, 53.5, 0.5600000023841858, 4.599999904632568), HollowWayIn_P(275, 21, 49.5, 0.6000000238418579, 4.599999904632568), HollowWayIn_P(282, 23.600000381469727, 51, 0.6600000262260437, 4), HollowWayIn_P(288, 25.799999237060547, 46.5, 0.8500000238418579, 3.4000000953674316)]);
net.Add("the glow", 1, true, 1.399999976158142, 0, [HollowWayIn_P(287, 25.450000762939453, 47.20000076293945, 0.8999999761581421, 3.200000047683716), HollowWayIn_P(293, 27.600000381469727, 43, 1.399999976158142, 3), HollowWayIn_P(299, 29.299999237060547, 44.5, 1.7999999523162842, 2.799999952316284), HollowWayIn_P(305, 30, 49, 2.200000047683716, 2.5), HollowWayIn_P(309.5, 30, 50, 6.5, 5.5), HollowWayIn_P(312.5, 30, 50, 11, 9)]);
net.Hall("the great hall", 347, (-4), 50, 35, 42, 76, 0.4000000059604645);
net.pools.push(($1 = new CavePool(), ($1.name = "lake"), ($1.west = 310), ($1.east = 318), ($1.south = 10), ($1.north = 90), ($1.level = 0.019999999552965164), ($1.deepest = (-9)), $1));
}
}
function HollowWayIn_P(x, y, z, wide, high) { { return new PassagePoint().$new(x, y, z, wide, high);
}
}
function HollowWayIn_Wrong(net) { let $1, $2; { net.Add("the wide way", 1, false, 0, 0, [HollowWayIn_P(217, 1.100000023841858, 86, 3.200000047683716, 4.199999809265137), HollowWayIn_P(224, 1.399999976158142, 93, 3, 4), HollowWayIn_P(229.5, 2, 104, 2.799999952316284, 4.199999809265137), HollowWayIn_P(224, 2.299999952316284, 116, 2.5, 3.799999952316284), HollowWayIn_P(228, 1.7999999523162842, 128, 2.200000047683716, 3.200000047683716), HollowWayIn_P(236, 1.100000023841858, 136, 1.7000000476837158, 2.299999952316284), HollowWayIn_P(240, 0.699999988079071, 143, 1.899999976158142, 2.200000047683716), HollowWayIn_P(243, 0.5, 148, 2.4000000953674316, 2.4000000953674316)]);
(net.Hall("the still pool", 246, 0.4000000059604645, 152, 10, 9, 5.199999809265137, 0.10000000149011612).fallZ = (-0.20000000298023224));
net.pools.push(($1 = new CavePool(), ($1.name = "still"), ($1.west = 232), ($1.east = 262), ($1.south = 144.5), ($1.north = 166), ($1.level = 0.11999999731779099), ($1.deepest = (-6)), $1));
{ let i = 0;
for (; (i < 64); (i = (i + 1 | 0))) { let a = GorgeNoise_Hash(i, 1, 0, 364);
let b = GorgeNoise_Hash(i, 2, 0, 364);
let size = $f(0.09000000357627869 + $f(0.25999999046325684 * GorgeNoise_Hash(i, 3, 0, 364)));
let x = $f(239 + $f(a * 14));
let z = $f(149 + $f(b * 10));
let across = $f($f(x - 246) / 10);
let along = $f($f(z - 152) / 9);
let top = $f($f(0.4000000059604645 - $f(0.20000000298023224 * $f(z - 152))) + $f(5.199999809265137 * $f(0.20000000298023224 + $f(0.800000011920929 * $f(Math.sqrt(($2 = $f($f(1 - $f(across * across)) - $f(along * along)), ((0.05000000074505806 > $2) ? 0.05000000074505806 : $2))))))));
HollowWayIn_Drip(net, (((i % 9 | 0) === 4) ? 3 : 2), x, (((i % 9 | 0) === 4) ? (-1.899999976158142) : $f(top + 0.4000000059604645)), z, size, (((i % 9 | 0) === 4) ? $f(top + 2.4000000953674316) : $f(0.5 + $f($f(size * 6) * b))));
}
}
net.Add("the high way", 1, false, 0, 0, [HollowWayIn_P(211, 1.2000000476837158, 86.5, 1.7000000476837158, 3), HollowWayIn_P(207, 2.4000000953674316, 94, 1.399999976158142, 3), HollowWayIn_P(210, 4, 103, 1.2999999523162842, 3.200000047683716), HollowWayIn_P(206, 5.400000095367432, 112, 1.399999976158142, 3), HollowWayIn_P(202, 6.300000190734863, 118, 2, 3), HollowWayIn_P(199, 7.199999809265137, 127, 1.399999976158142, 3.4000000953674316), HollowWayIn_P(205, 8.399999618530273, 137, 1.25, 3), HollowWayIn_P(199, 9.399999618530273, 146, 1.2000000476837158, 2.5999999046325684), HollowWayIn_P(191, 10, 149, 1.2999999523162842, 2.200000047683716), HollowWayIn_P(186, 10.199999809265137, 154, 1.7000000476837158, 2.299999952316284), HollowWayIn_P(183, 10.199999809265137, 157.5, 2.200000047683716, 2.5999999046325684)]);
net.Hall("the old one\u0027s hall", 181, 10.199999809265137, 160, 7.5, 7, 5.5, 0.15000000596046448);
net.Add("the way round", 0, false, 0, 0, [HollowWayIn_P(202, 6.400000095367432, 118, 1.7999999523162842, 1.7999999523162842), HollowWayIn_P(194, 6.699999809265137, 121, 1.399999976158142, 1.5), HollowWayIn_P(185, 6.900000095367432, 117, 1.2999999523162842, 1.350000023841858), HollowWayIn_P(177, 6.800000190734863, 120, 1.2999999523162842, 1.25), HollowWayIn_P(168, 6.699999809265137, 114, 1.399999976158142, 1.5), HollowWayIn_P(163.5, 6.599999904632568, 106, 1.5, 1.7000000476837158), HollowWayIn_P(163, 6.400000095367432, 99, 1.7999999523162842, 2), HollowWayIn_P(163, 6.400000095367432, 96, 3.5999999046325684, 3.5999999046325684)]);
}
}
function PassageBody_Nearest(h, p) { return PassageBody_Nearest$(h, p.x, p.y, p.z); }
function PassageBody_Nearest$(h, p$x, p$y, p$z) { let $1, $2, $3, $4; { $1 = h.to, $2 = h.from;
let way$x = $f($1.x - $2.x), way$y = $f($1.y - $2.y), way$z = $f($1.z - $2.z);
return Mathf_Clamp01($f(($3 = h.from, $f($f($f($f(p$x - $3.x) * way$x) + $f($f(p$y - $3.y) * way$y)) + $f($f(p$z - $3.z) * way$z))) / ($4 = $f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z)), (($4 > 9.999999747378752E-06) ? $4 : 9.999999747378752E-06))));
}
}
function PassageBody_Toward(from, to, most) { PassageBody_Toward$(from.x, from.y, from.z, to.x, to.y, to.z, most); return new Vector3($r[0], $r[1], $r[2]); }
function PassageBody_Toward$(from$x, from$y, from$z, to$x, to$y, to$z, most) { let $1, $2, $3, $4; { let way$x = $f(to$x - from$x), way$y = $f(to$y - from$y), way$z = $f(to$z - from$z);
let m = $f(Math.sqrt($f($f($f(way$x * way$x) + $f(way$y * way$y)) + $f(way$z * way$z))));
(((m <= most) || (m < 9.999999974752427E-07)) ? ($1 = to$x, $2 = to$y, $3 = to$z) : ($4 = $f(most / m), $1 = $f(from$x + $f(way$x * $4)), $2 = $f(from$y + $f(way$y * $4)), $3 = $f(from$z + $f(way$z * $4)))), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function PassageNet_Curve(a, b, c, d, t) { PassageNet_Curve$(a.x, a.y, a.z, b.x, b.y, b.z, c.x, c.y, c.z, d.x, d.y, d.z, t); return new Vector3($r[0], $r[1], $r[2]); }
function PassageNet_Curve$(a$x, a$y, a$z, b$x, b$y, b$z, c$x, c$y, c$z, d$x, d$y, d$z, t) { let $1, $2, $3, $4; { let t2 = $f(t * t);
let t3 = $f(t2 * t);
let m0$x = $f($f(c$x - a$x) * 0.4000000059604645), m0$y = $f($f(c$y - a$y) * 0.4000000059604645), m0$z = $f($f(c$z - a$z) * 0.4000000059604645);
let m1$x = $f($f(d$x - b$x) * 0.4000000059604645), m1$y = $f($f(d$y - b$y) * 0.4000000059604645), m1$z = $f($f(d$z - b$z) * 0.4000000059604645);
$1 = $f($f($f(2 * t3) - $f(3 * t2)) + 1), $2 = $f($f(t3 - $f(2 * t2)) + t), $3 = $f($f(3 * t2) - $f(2 * t3)), $4 = $f(t3 - t2), $r[0] = $f($f($f($f(b$x * $1) + $f(m0$x * $2)) + $f(c$x * $3)) + $f(m1$x * $4)), $r[1] = $f($f($f($f(b$y * $1) + $f(m0$y * $2)) + $f(c$y * $3)) + $f(m1$y * $4)), $r[2] = $f($f($f($f(b$z * $1) + $f(m0$z * $2)) + $f(c$z * $3)) + $f(m1$z * $4));
return;
}
}
function PassageNet_Smoothed(given) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43; { let all = ($1 = [], $1.push($at(given, 0)), $1);
{ let i = 0;
for (; ((i + 1 | 0) < given.length); (i = (i + 1 | 0))) { let a = $at(given, ($2 = (i - 1 | 0), (($2 > 0) ? $2 : 0)));
let b = $at(given, i);
let c = $at(given, (i + 1 | 0));
let d = $at(given, ($3 = (i + 2 | 0), $4 = (given.length - 1 | 0), (($3 < $4) ? $3 : $4)));
let parts = ($10 = $i(Math.ceil($f(($5 = b.at, $6 = c.at, $7 = $f($5.x - $6.x), $8 = $f($5.y - $6.y), $9 = $f($5.z - $6.z), $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9))))) / 1))), ((1 > $10) ? 1 : $10));
{ let k = 1;
for (; (k <= parts); (k = (k + 1 | 0))) { let t = $f($f(k) / $f(parts));
$11 = a.at, $12 = $11.x, $13 = $11.y, $14 = $11.z, $15 = b.at, $16 = $15.x, $17 = $15.y, $18 = $15.z, $19 = c.at, $20 = $19.x, $21 = $19.y, $22 = $19.z, $23 = d.at, $24 = $23.x, $25 = $23.y, $26 = $23.z, $27 = $f(t * t), $28 = $f($27 * t), $29 = $f($f($20 - $12) * 0.4000000059604645), $30 = $f($f($21 - $13) * 0.4000000059604645), $31 = $f($f($22 - $14) * 0.4000000059604645), $32 = $f($f($24 - $16) * 0.4000000059604645), $33 = $f($f($25 - $17) * 0.4000000059604645), $34 = $f($f($26 - $18) * 0.4000000059604645), $35 = $f($f($f(2 * $28) - $f(3 * $27)) + 1), $36 = $f($f($28 - $f(2 * $27)) + t), $37 = $f($f(3 * $27) - $f(2 * $28)), $38 = $f($28 - $27);
let at$x = $f($f($f($f($16 * $35) + $f($29 * $36)) + $f($20 * $37)) + $f($32 * $38)), at$y = $f($f($f($f($17 * $35) + $f($30 * $36)) + $f($21 * $37)) + $f($33 * $38)), at$z = $f($f($f($f($18 * $35) + $f($31 * $36)) + $f($22 * $37)) + $f($34 * $38));
all.push(($42 = new PassagePoint().$new(at$x, ($39 = b.at.y, $f($39 + $f($f(c.at.y - $39) * Mathf_Clamp01(t)))), at$z, ($40 = b.wide, $f($40 + $f($f(c.wide - $40) * Mathf_Clamp01(t)))), ($41 = b.high, $f($41 + $f($f(c.high - $41) * Mathf_Clamp01(t))))), ($42.deep = ($43 = b.deep, $f($43 + $f($f(c.deep - $43) * Mathf_Clamp01(t))))), $42));
}
}
}
}
return all.slice().map($copy);
}
}
function PassageRock_Cos(a) { { return $f($f($f($f(1 - $f($f(a * a) / 2)) + $f($f($f($f(a * a) * a) * a) / 24)) - $f($f($f($f($f($f(a * a) * a) * a) * a) * a) / 720)) + $f($f($f($f($f($f($f($f(a * a) * a) * a) * a) * a) * a) * a) / 40320));
}
}
function PassageRock_Kept(lists) { { let all = $made(lists.length, () => null);
{ let i = 0;
for (; (i < all.length); (i = (i + 1 | 0))) { $put(all, i, $at(lists, i).slice());
}}
return all;
}
}
function PassageRock_Least(a, b, over) { let $1; { let t = $f(($1 = $f(over - Math.abs($f(a - b))), (($1 > 0) ? $1 : 0)) / over);
return $f(((a < b) ? a : b) - $f($f($f(t * t) * over) * 0.25));
}
}
function PassageRock_Most(a, b, over) { let $1; { let t = $f(($1 = $f(over - Math.abs($f(a - b))), (($1 > 0) ? $1 : 0)) / over);
return $f(((a > b) ? a : b) + $f($f($f(t * t) * over) * 0.25));
}
}
function PassageRock_Sin(a) { { return $f($f($f(a - $f($f($f(a * a) * a) / 6)) + $f($f($f($f($f(a * a) * a) * a) * a) / 120)) - $f($f($f($f($f($f($f(a * a) * a) * a) * a) * a) * a) / 5040));
}
}
function PassageWalker_Flat(a, b) { return PassageWalker_Flat$(a.x, a.y, a.z, b.x, b.y, b.z); }
function PassageWalker_Flat$(a$x, a$y, a$z, b$x, b$y, b$z) { { return $f(Math.sqrt($f($f($f(a$x - b$x) * $f(a$x - b$x)) + $f($f(a$z - b$z) * $f(a$z - b$z)))));
}
}
function RiverCrew_Toward(yaw, asks, plain) { RiverCrew_Toward$(yaw, asks, plain); return new Vector2($r[0], $r[1]); }
function RiverCrew_Toward$(yaw, asks, plain) { let $1; { let ahead = asks.ahead;
let side = asks.side;
if ((plain && ($f($f(ahead * ahead) + $f(side * side)) < 0.019999999552965164))) { (ahead = 1);
}let s = $f(Math.sin(yaw));
let c = $f(Math.cos(yaw));
let m = ($1 = $f(Math.sqrt($f($f(ahead * ahead) + $f(side * side)))), ((1 > $1) ? 1 : $1));
$r[0] = $f($f($f(s * ahead) + $f(c * side)) / m), $r[1] = $f($f($f(c * ahead) - $f(s * side)) / m);
return;
}
}
function RiverRun_Beside(p, y) { { return ((y > $f(p.level - 6.5)) && (y < $f(p.level + 3.5)));
}
}
function RiverRun_Flat(a, b) { return RiverRun_Flat$(a.x, a.y, a.z, b.x, b.y, b.z); }
function RiverRun_Flat$(a$x, a$y, a$z, b$x, b$y, b$z) { { return $f(Math.sqrt($f($f($f(a$x - b$x) * $f(a$x - b$x)) + $f($f(a$z - b$z) * $f(a$z - b$z)))));
}
}
function RiverRun_Weight(p) { { let over = $f(Math.abs(p.off) / p.half);
return ((over > 25) ? $f(9.999999747378752E-05 / $f(over * over)) : ((over < 1.7000000476837158) ? $f(0.019999999552965164 + $f($f(1.7000000476837158 - over) * $f(1.7000000476837158 - over))) : $f(0.019999999552965164 / $f(over - 0.699999988079071))));
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
}
}
function Mathf_Atan2(y, x) { { return $f(Math.atan2(y, x));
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
function Mathf_Sign(f) { { return ((f >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(f) { { return $f(Math.sin(f));
}
}
function Mathf_Sqrt(f) { { return $f(Math.sqrt(f));
}
}
function Vector2_Dot(lhs, rhs) { return Vector2_Dot$(lhs.x, lhs.y, rhs.x, rhs.y); }
function Vector2_Dot$(lhs$x, lhs$y, rhs$x, rhs$y) { { return $f($f(lhs$x * rhs$x) + $f(lhs$y * rhs$y));
}
}
function Vector2_Lerp(a, b, t) { Vector2_Lerp$(a.x, a.y, b.x, b.y, t); return new Vector2($r[0], $r[1]); }
function Vector2_Lerp$(a$x, a$y, b$x, b$y, t) { { (t = Mathf_Clamp01(t));
$r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t));
return;
}
}
function Vector2_op_Multiply_Vector2_Single(a, d) { Vector2_op_Multiply_Vector2_Single$(a.x, a.y, d); return new Vector2($r[0], $r[1]); }
function Vector2_op_Multiply_Vector2_Single$(a$x, a$y, d) { { $r[0] = $f(a$x * d), $r[1] = $f(a$y * d);
return;
}
}
function Vector2_op_Addition(a, b) { Vector2_op_Addition$(a.x, a.y, b.x, b.y); return new Vector2($r[0], $r[1]); }
function Vector2_op_Addition$(a$x, a$y, b$x, b$y) { { $r[0] = $f(a$x + b$x), $r[1] = $f(a$y + b$y);
return;
}
}
function Vector2_op_Subtraction(a, b) { Vector2_op_Subtraction$(a.x, a.y, b.x, b.y); return new Vector2($r[0], $r[1]); }
function Vector2_op_Subtraction$(a$x, a$y, b$x, b$y) { { $r[0] = $f(a$x - b$x), $r[1] = $f(a$y - b$y);
return;
}
}
function Vector2_op_Division_Vector2_Single(a, d) { Vector2_op_Division_Vector2_Single$(a.x, a.y, d); return new Vector2($r[0], $r[1]); }
function Vector2_op_Division_Vector2_Single$(a$x, a$y, d) { { $r[0] = $f(a$x / d), $r[1] = $f(a$y / d);
return;
}
}
function Vector2_get_zero() { Vector2_get_zero$(); return new Vector2($r[0], $r[1]); }
function Vector2_get_zero$() { { $r[0] = 0, $r[1] = 0;
return;
}
}
function Vector3_Distance(a, b) { return Vector3_Distance$(a.x, a.y, a.z, b.x, b.y, b.z); }
function Vector3_Distance$(a$x, a$y, a$z, b$x, b$y, b$z) { { let dx = $f(a$x - b$x);
let dy = $f(a$y - b$y);
let dz = $f(a$z - b$z);
return $f(Math.sqrt($f($f($f(dx * dx) + $f(dy * dy)) + $f(dz * dz))));
}
}
function Vector3_Dot(lhs, rhs) { return Vector3_Dot$(lhs.x, lhs.y, lhs.z, rhs.x, rhs.y, rhs.z); }
function Vector3_Dot$(lhs$x, lhs$y, lhs$z, rhs$x, rhs$y, rhs$z) { { return $f($f($f(lhs$x * rhs$x) + $f(lhs$y * rhs$y)) + $f(lhs$z * rhs$z));
}
}
function Vector3_Lerp(a, b, t) { Vector3_Lerp$(a.x, a.y, a.z, b.x, b.y, b.z, t); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_Lerp$(a$x, a$y, a$z, b$x, b$y, b$z, t) { { (t = Mathf_Clamp01(t));
$r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t)), $r[2] = $f(a$z + $f($f(b$z - a$z) * t));
return;
}
}
function Vector3_Magnitude(vector) { return Vector3_Magnitude$(vector.x, vector.y, vector.z); }
function Vector3_Magnitude$(vector$x, vector$y, vector$z) { { return $f(Math.sqrt($f($f($f(vector$x * vector$x) + $f(vector$y * vector$y)) + $f(vector$z * vector$z))));
}
}
function Vector3_Normalize_Vector3(value) { Vector3_Normalize_Vector3$(value.x, value.y, value.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_Normalize_Vector3$(value$x, value$y, value$z) { let $1, $2, $3; { let mag = $f(Math.sqrt($f($f($f(value$x * value$x) + $f(value$y * value$y)) + $f(value$z * value$z))));
((mag > 9.999999747378752E-06) ? ($1 = $f(value$x / mag), $2 = $f(value$y / mag), $3 = $f(value$z / mag)) : ($1 = 0, $2 = 0, $3 = 0)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function Vector3_op_Multiply_Vector3_Single(a, d) { Vector3_op_Multiply_Vector3_Single$(a.x, a.y, a.z, d); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Multiply_Vector3_Single$(a$x, a$y, a$z, d) { { $r[0] = $f(a$x * d), $r[1] = $f(a$y * d), $r[2] = $f(a$z * d);
return;
}
}
function Vector3_op_Addition(a, b) { Vector3_op_Addition$(a.x, a.y, a.z, b.x, b.y, b.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Addition$(a$x, a$y, a$z, b$x, b$y, b$z) { { $r[0] = $f(a$x + b$x), $r[1] = $f(a$y + b$y), $r[2] = $f(a$z + b$z);
return;
}
}
function Vector3_op_Subtraction(a, b) { Vector3_op_Subtraction$(a.x, a.y, a.z, b.x, b.y, b.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Subtraction$(a$x, a$y, a$z, b$x, b$y, b$z) { { $r[0] = $f(a$x - b$x), $r[1] = $f(a$y - b$y), $r[2] = $f(a$z - b$z);
return;
}
}
function Vector3_op_Division(a, d) { Vector3_op_Division$(a.x, a.y, a.z, d); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Division$(a$x, a$y, a$z, d) { { $r[0] = $f(a$x / d), $r[1] = $f(a$y / d), $r[2] = $f(a$z / d);
return;
}
}
function Vector3_op_Equality(lhs, rhs) { return Vector3_op_Equality$(lhs.x, lhs.y, lhs.z, rhs.x, rhs.y, rhs.z); }
function Vector3_op_Equality$(lhs$x, lhs$y, lhs$z, rhs$x, rhs$y, rhs$z) { { let dx = $f(lhs$x - rhs$x);
let dy = $f(lhs$y - rhs$y);
let dz = $f(lhs$z - rhs$z);
return ($f($f($f(dx * dx) + $f(dy * dy)) + $f(dz * dz)) < 9.999999439624929E-11);
}
}
function Vector3_get_up() { Vector3_get_up$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_up$() { { $r[0] = 0, $r[1] = 1, $r[2] = 0;
return;
}
}
function Vector3_get_zero() { Vector3_get_zero$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_zero$() { { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}
}
let BlackRiver_Begin = new Vector3((-85), 4, (-97.5));
let BlackRiver_LineFrom = new Vector3(146.3000030517578, 4.5, (-82.19999694824219));
let BlackRiver_LineTo = new Vector3(154, 4.349999904632568, (-58.599998474121094));
let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; let BlackRiver_Landings = [($1 = new RiverLanding(), ($1.name = "the shelf of the black glass"), ($2 = $1.at, $2.x = 20, $2.y = 3.9000000953674316, $2.z = (-112.5), $2), ($3 = $1.horn, $3.x = 18.600000381469727, $3.y = 4.300000190734863, $3.z = (-112.9000015258789), $3), $1), ($4 = new RiverLanding(), ($4.name = "the bay of the wreck"), ($5 = $4.at, $5.x = 88, $5.y = 3.9000000953674316, $5.z = (-98.5), $5), ($6 = $4.horn, $6.x = 85, $6.y = 4.199999809265137, $6.z = (-98.5999984741211), $6), $4), ($7 = new RiverLanding(), ($7.name = "the black beach"), ($8 = $7.at, $8.x = 145, $8.y = 3.700000047683716, $8.z = (-86.30000305175781), $8), ($9 = $7.horn, $9.x = 145, $9.y = 4.300000190734863, $9.z = (-88.0999984741211), $9), $7), ($10 = new RiverLanding(), ($10.name = "the shore in the rain"), ($11 = $10.at, $11.x = 248, $11.y = 0.8999999761581421, $11.z = (-66.5), $11), ($12 = $10.horn, $12.x = 250.1999969482422, $12.y = 1.2999999523162842, $12.z = (-66.9000015258789), $12), $10)];
let BlackRiver_RightWay = ["the river", "the low roof", "the bay", "the quiet arm", "the race", "the rain", "the last water", "the lake\u0027s water"];
let BlackRiver_Rivers = ["the river", "the low roof", "the bay", "the loud arm", "the quiet arm", "the race", "the rain", "the last water", "the lake\u0027s water", "the pool under the fall"];
let $13, $14, $15, $16, $17; let BlackRiver_Dangers = [($13 = new RiverDanger(), ($13.name = "the mouth"), ($13.way = "the river"), ($13.at = 78), $13), ($14 = new RiverDanger(), ($14.name = "the low roof"), ($14.way = "the low roof"), ($14.at = 5.5), $14), ($15 = new RiverDanger(), ($15.name = "the fall"), ($15.way = "the loud arm"), ($15.at = 49), $15), ($16 = new RiverDanger(), ($16.name = "the race"), ($16.way = "the race"), ($16.at = 7), $16), ($17 = new RiverDanger(), ($17.name = "the last wave"), ($17.way = "the race"), ($17.at = 57), $17)];
let $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34; let BlackRiver_Signs = [($18 = new RiverSign(), ($18.kind = 0), ($18.of = "the mouth"), ($18.from = 6), ($18.till = 78), $18), ($19 = new RiverSign(), ($19.kind = 1), ($19.of = "the mouth"), ($19.from = 14), ($19.till = 78), $19), ($20 = new RiverSign(), ($20.kind = 2), ($20.of = "the mouth"), ($20.from = 40), ($20.till = 80), $20), ($21 = new RiverSign(), ($21.kind = 4), ($21.of = "the mouth"), ($21.from = 60), ($21.till = 80), $21), ($22 = new RiverSign(), ($22.kind = 2), ($22.of = "the low roof"), ($22.from = (-22)), ($22.till = 5.5), $22), ($23 = new RiverSign(), ($23.kind = 3), ($23.of = "the low roof"), ($23.from = (-14)), ($23.till = 10), $23), ($24 = new RiverSign(), ($24.kind = 4), ($24.of = "the low roof"), ($24.from = (-10)), ($24.till = 5), $24), ($25 = new RiverSign(), ($25.kind = 5), ($25.of = "the low roof"), ($25.from = (-12)), ($25.till = 2), $25), ($26 = new RiverSign(), ($26.kind = 2), ($26.of = "the fall"), ($26.from = (-62)), ($26.till = 49), $26), ($27 = new RiverSign(), ($27.kind = 0), ($27.of = "the fall"), ($27.from = (-14)), ($27.till = 47), $27), ($28 = new RiverSign(), ($28.kind = 7), ($28.of = "the fall"), ($28.from = 8), ($28.till = 41), ($28.side = 1), $28), ($29 = new RiverSign(), ($29.kind = 6), ($29.of = "the fall"), ($29.from = 22), ($29.till = 49), $29), ($30 = new RiverSign(), ($30.kind = 2), ($30.of = "the race"), ($30.from = (-26)), ($30.till = 60), $30), ($31 = new RiverSign(), ($31.kind = 0), ($31.of = "the race"), ($31.from = (-10)), ($31.till = 7), $31), ($32 = new RiverSign(), ($32.kind = 4), ($32.of = "the race"), ($32.from = (-8)), ($32.till = 30), $32), ($33 = new RiverSign(), ($33.kind = 6), ($33.of = "the last wave"), ($33.from = 34), ($33.till = 57), $33), ($34 = new RiverSign(), ($34.kind = 2), ($34.of = "the last wave"), ($34.from = 20), ($34.till = 57), $34)];
let RiverCrew_PoleLies = new Vector3((-0.9800000190734863), 0.11999999731779099, 0);
let RiverCrew_PaddleLies = new Vector3(0.9800000190734863, 0.11999999731779099, (-0.6000000238418579));
let RiverCrew_RopeLies = new Vector3(0, 0.30000001192092896, (-1.7000000476837158));
let RiverCrew_EmberStands = new Vector3((-0.3799999952316284), 0.1599999964237213, 1.600000023841858);
let RiverCrew_MastStands = new Vector3(0, 0.8999999761581421, 1.399999976158142);
export const BlackRiver$ = { Loud: "the loud arm", get Begin() { return BlackRiver_Begin; }, get LineFrom() { return BlackRiver_LineFrom; }, get LineTo() { return BlackRiver_LineTo; }, get Landings() { return BlackRiver_Landings; }, get RightWay() { return BlackRiver_RightWay; }, get Rivers() { return BlackRiver_Rivers; }, get Dangers() { return BlackRiver_Dangers; }, get Signs() { return BlackRiver_Signs; }, Make: BlackRiver_Make };
export const RiverRun$ = { make: (...a) => new RiverRun().$new(...a), fresh: () => new RiverRun() };
export const RiverRaft$ = { make: (...a) => new RiverRaft().$new(...a), fresh: () => new RiverRaft() };
export const RiverLamp$ = { fresh: () => new RiverLamp() };
export const RiverCrew$ = { PoleLong: 4.199999809265137, get EmberStands() { return RiverCrew_EmberStands; }, get MastStands() { return RiverCrew_MastStands; }, get PoleLies() { return RiverCrew_PoleLies; }, get PaddleLies() { return RiverCrew_PaddleLies; }, get RopeLies() { return RiverCrew_RopeLies; }, make: (...a) => new RiverCrew().$new(...a), fresh: () => new RiverCrew() };
export const RiverPilot$ = { make: (...a) => new RiverPilot().$new(...a), fresh: () => new RiverPilot() };
export const PassageBody$ = { make: (...a) => new PassageBody().$new(...a), fresh: () => new PassageBody() };
export const BodyAsks$ = { fresh: () => new BodyAsks() };
export const PassageRock$ = { make: (...a) => new PassageRock().$new(...a), fresh: () => new PassageRock() };
export const PassageWalker$ = { make: (...a) => new PassageWalker().$new(...a), fresh: () => new PassageWalker() };
export const CaveHall$ = { fresh: () => new CaveHall() };
export const CaveHold$ = { fresh: () => new CaveHold() };
export const CaveMarked$ = { fresh: () => new CaveMarked() };
export const CavePool$ = { fresh: () => new CavePool() };
export const CaveStone$ = { fresh: () => new CaveStone() };
export const PassageNet$ = { StepLong: 1, make: (...a) => new PassageNet().$new(...a), fresh: () => new PassageNet() };
export const PassagePoint$ = { make: (...a) => new PassagePoint().$new(...a), fresh: () => new PassagePoint() };
export const RiverDanger$ = { fresh: () => new RiverDanger() };
export const RiverLanding$ = { fresh: () => new RiverLanding() };
export const RiverPlace$ = { fresh: () => new RiverPlace() };
export const RiverSign$ = { fresh: () => new RiverSign() };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), Dot: Vector2_Dot, get zero() { return Vector2_get_zero(); }, Lerp: Vector2_Lerp, fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), Dot: Vector3_Dot, Lerp: Vector3_Lerp, get up() { return Vector3_get_up(); }, get zero() { return Vector3_get_zero(); }, Normalize_Vector3: Vector3_Normalize_Vector3, Distance: Vector3_Distance, Magnitude: Vector3_Magnitude, fresh: () => new Vector3() };
export const WornPassage$ = { fresh: () => new WornPassage() };
export const $classes = { BodyAsks, CaveHall, CaveHold, CaveMarked, CavePool, CaveStone, PassageBody, PassageNet, PassagePoint, PassageRock, PassageWalker, RiverCrew, RiverDanger, RiverLamp, RiverLanding, RiverPilot, RiverPlace, RiverRaft, RiverRun, RiverSign, Vector2, Vector3, WornPassage };
