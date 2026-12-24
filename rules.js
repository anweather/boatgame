const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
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
  constructor() { this.acrossX = 0; this.acrossZ = 0; this.at = new Vector3(); this.fallX = 0; this.fallZ = 0; this.high = 0; this.name = null; this.rough = 0; }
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
  constructor() { this.along = 0; this.aside = 0; this.at = new Vector3(); this.blocked = 0; this.breath = 32; this.climbed = 0; this.fell = 0; this.follows = null; this.gone = 0; this.grounded = false; this.high = 1.7200000286102295; this.holds = null; this.hurt = 0; this.last = 0; this.lastAir = new Vector3(); this.lastStood = new Vector3(); this.onward = 0; this.over = 0; this.pitch = 0; this.pressed = 0; this.pressedAt = new Vector3(); this.rock = null; this.sinks = false; this.slowFrom = new Vector3(); this.slowed = 0; this.spent = false; this.swims = false; this.teeth = false; this.torch = false; this.toward = 0; this.trail = $made(24, () => new Vector3()); this.turned = 0; this.under = false; this.upward = false; this.vel = new Vector3(); this.washed = 0; this.yaw = 0; }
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
  Climbs(dt, asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50; { let h = this.holds;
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
if ((!asks.left && !asks.right)) { (this.holds = null);
(this.fell = this.at.y);
return;
}
let both = (asks.left && asks.right);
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
$26 = h.from, $27 = $26.x, $28 = $26.y, $29 = $26.z, $30 = h.to, $31 = this.along, $32 = Mathf_Clamp01($31), $33 = h.outward, $34 = (h.rope ? 0.6200000047683716 : 0.41999998688697815);
let on$x = $f($f($27 + $f($f($30.x - $27) * $32)) + $f($33.x * $34)), on$y = $f($f($28 + $f($f($30.y - $28) * $32)) + $f($33.y * $34)), on$z = $f($f($29 + $f($f($30.z - $29) * $32)) + $f($33.z * $34));
let want$x = on$x, want$y = $f(on$y - 0.949999988079071), want$z = on$z;
$35 = this.at, $36 = $35.x, $37 = $35.y, $38 = $35.z, $39 = $f(2.4000000953674316 * dt), $40 = $f(want$x - $36), $41 = $f(want$y - $37), $42 = $f(want$z - $38), $43 = $f(Math.sqrt($f($f($f($40 * $40) + $f($41 * $41)) + $f($42 * $42)))), ((($43 <= $39) || ($43 < 9.999999974752427E-07)) ? ($44 = want$x, $45 = want$y, $46 = want$z) : ($47 = $f($39 / $43), $44 = $f($36 + $f($40 * $47)), $45 = $f($37 + $f($41 * $47)), $46 = $f($38 + $f($42 * $47)))), $48 = this.at, $48.x = $44, $48.y = $45, $48.z = $46;
(this.high = ($49 = this.high, $50 = $f(dt * 1.5), ((Math.abs($f(1.5499999523162842 - $49)) <= $50) ? 1.5499999523162842 : $f($49 + $f((($f(1.5499999523162842 - $49) >= 0) ? 1 : (-1)) * $50)))));
}
}
  get Eye() { { return $f($f(this.at.y + this.high) - 0.11999999731779099);
}
}
  Feeling(asks) { { let from$x = this.at.x, from$y = $f(this.at.y + $f(this.high * 0.5)), from$z = this.at.z;
let best = this.pitch;
let most = (-9);
{ let k = (-5);
for (; (k <= 5); (k = (k + 1 | 0))) { let tilt = $f(this.pitch + $f($f(k) * 0.2199999988079071));
if (((tilt < (-1.2999999523162842)) || (tilt > 1.2999999523162842))) { continue;
}let open = $f(this.Open$(from$x, from$y, from$z, asks.yaw, tilt) - $f($f(Math.abs(k)) * 0.09000000357627869));
if ((open <= most)) { continue;
}(most = open);
(best = tilt);
}
}
return best;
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
  Follows() { this.Follows$(); return new Vector3($r[0], $r[1], $r[2]); }
  Follows$() { let $1, $2, $3, $4; { { while ((true)) { let p = $at(this.follows.points, this.toward);
$1 = p.at, $2 = $f($f(p.high * 0.44999998807907104) - $f(this.high * 0.5)), $3 = this.at;
let to$x = $f($f($1.x + $f(0 * $2)) - $3.x), to$y = $f($f($1.y + $f(1 * $2)) - $3.y), to$z = $f($f($1.z + $f(0 * $2)) - $3.z);
if (($f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z)))) > 0.6000000238418579)) { $4 = $f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z)))), $r[0] = $f(to$x / $4), $r[1] = $f(to$y / $4), $r[2] = $f(to$z / $4);
return;
}(this.toward = (this.toward + this.onward | 0));
if (((this.toward >= 0) && (this.toward < this.follows.points.length))) { continue;
}(this.sinks = false);
$r[0] = to$x, $r[1] = to$y, $r[2] = to$z;
return;
}
}
}
}
  Frees(dt, want, speed) { return this.Frees$(dt, want.x, want.y, want.z, speed); }
  Frees$(dt, want$x, want$y, want$z, speed) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31; { if ((this.grounded && (($1 = this.at, $2 = $at(this.trail, this.last), $3 = $f($1.x - $2.x), $4 = $f($1.y - $2.y), $5 = $f($1.z - $2.z), $f(Math.sqrt($f($f($f($3 * $3) + $f($4 * $4)) + $f($5 * $5))))) > 0.25))) { (this.last = $rem((this.last + 1 | 0), this.trail.length));
$6 = this.at, $7 = $at(this.trail, this.last), $7.x = $6.x, $7.y = $6.y, $7.z = $6.z;
(this.blocked = 0);
return;
}
let asked = $f(Math.sqrt($f($f($f(want$x * want$x) + $f(want$y * want$y)) + $f(want$z * want$z))));
(this.blocked = ((asked > 0.30000001192092896) ? $f(this.blocked + dt) : 0));
if ((this.blocked < 1.100000023841858)) { return;
}let most = 0.25;
$8 = this.at;
let back$x = $8.x, back$y = $8.y, back$z = $8.z;
for (let p of this.trail) { { $9 = this.at;
let to$x = $f(p.x - $9.x), to$y = $f(p.y - $9.y), to$z = $f(p.z - $9.z);
let m = $f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z))));
if (((m < 0.05999999865889549) || (m > 1.100000023841858))) { continue;
}let along = $f($f($f($f(to$x * want$x) + $f(to$y * want$y)) + $f(to$z * want$z)) / $f(m * asked));
if ((along <= most)) { continue;
}(most = along);
back$x = p.x, back$y = p.y, back$z = p.z;
}
}
if (($10 = this.at, $11 = $f(back$x - $10.x), $12 = $f(back$y - $10.y), $13 = $f(back$z - $10.z), ($f($f($f($11 * $11) + $f($12 * $12)) + $f($13 * $13)) < 9.999999439624929E-11))) { this.Loose$($f(want$x / asked), $f(want$y / asked), $f(want$z / asked)), $14 = $r[0], $15 = $r[1], $16 = $r[2], back$x = $14, back$y = $15, back$z = $16;
}$17 = this.at, $18 = $17.x, $19 = $17.y, $20 = $17.z, $22 = $f(($21 = $f(speed * 0.6000000238418579), (($21 > 0.5) ? $21 : 0.5)) * dt), $23 = $f(back$x - $18), $24 = $f(back$y - $19), $25 = $f(back$z - $20), $26 = $f(Math.sqrt($f($f($f($23 * $23) + $f($24 * $24)) + $f($25 * $25)))), ((($26 <= $22) || ($26 < 9.999999974752427E-07)) ? ($27 = back$x, $28 = back$y, $29 = back$z) : ($30 = $f($22 / $26), $27 = $f($18 + $f($23 * $30)), $28 = $f($19 + $f($24 * $30)), $29 = $f($20 + $f($25 * $30)))), $31 = this.at, $31.x = $27, $31.y = $28, $31.z = $29;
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
  Loose(want) { this.Loose$(want.x, want.y, want.z); return new Vector3($r[0], $r[1], $r[2]); }
  Loose$(want$x, want$y, want$z) { let $1, $2; { $1 = this.at;
let best$x = $1.x, best$y = $1.y, best$z = $1.z;
let most = (-9);
{ let k = 0;
for (; (k < 16); (k = (k + 1 | 0))) { { let ring = 1;
for (; (ring <= 2); (ring = (ring + 1 | 0))) { { let down = (-1);
for (; (down <= 2); (down = (down + 1 | 0))) { let a = $f($f(k) * 0.3926999866962433);
let x = $f(Math.sin(a));
let z = $f(Math.cos(a));
let good = $f($f($f($f(x * want$x) + $f(z * want$z)) - $f($f(ring) * 0.4000000059604645)) - $f($f(Math.abs(down)) * 0.10000000149011612));
if ((good <= most)) { continue;
}$2 = this.at;
let p$x = $f($2.x + $f($f(x * $f(ring)) * 0.3499999940395355)), p$y = $f($2.y + $f($f((-down | 0)) * 0.25)), p$z = $f($2.z + $f($f(z * $f(ring)) * 0.3499999940395355));
if ((((this.rock.Air(p$x, $f(p$y + 0.6000000238418579), p$z) < 0.23999999463558197) || (this.rock.Air(p$x, $f(p$y + 0.949999988079071), p$z) < 0.23999999463558197)) || (this.rock.Air(p$x, $f(p$y + 0.30000001192092896), p$z) < 0.05000000074505806))) { continue;
}(most = good);
best$x = p$x, best$y = p$y, best$z = p$z;
}
}
}}
}}
$r[0] = best$x, $r[1] = best$y, $r[2] = best$z;
return;
}
}
  Lost(to) { return this.Lost$(to.x, to.y, to.z); }
  Lost$(to$x, to$y, to$z) { let $1, $2; { $1 = this.at, $1.x = to$x, $1.y = to$y, $1.z = to$z;
(this.fell = to$y);
$2 = this.vel, $2.x = 0, $2.y = 0, $2.z = 0;
(this.breath = 32);
(this.swims = (this.sinks = false));
(this.washed = (this.washed + 1 | 0));
}
}
  Open(from, way, tilt) { return this.Open$(from.x, from.y, from.z, way, tilt); }
  Open$(from$x, from$y, from$z, way, tilt) { let $1; { let cp = $f(Math.cos(tilt));
let on = 0;
let to$x = $f($f(Math.sin(way)) * cp), to$y = $f(Math.sin(tilt)), to$z = $f($f(Math.cos(way)) * cp);
{ while (((on < 2.4000000953674316))) { let p$x = $f(from$x + $f(to$x * on)), p$y = $f(from$y + $f(to$y * on)), p$z = $f(from$z + $f(to$z * on));
let air = $f(this.rock.Air(p$x, p$y, p$z) - 0.20000000298023224);
if ((air < 0.029999999329447746)) { return on;
}(on = $f(on + ($1 = $f(air * 0.800000011920929), (($1 > 0.05000000074505806) ? $1 : 0.05000000074505806))));
}
}
return 2.4000000953674316;
}
}
  Part(dt, asks) { let $1, $2; { (this.yaw = asks.yaw);
(this.pitch = asks.pitch);
(this.hurt = ($1 = $f(this.hurt - $f(dt / 14)), ((0 > $1) ? 0 : $1)));
(this.teeth = (((this.holds != null) && this.torch) && (asks.right || ((this.over > 0) && this.teeth))));
if ((this.holds != null)) { this.Climbs(dt, asks);
} else { if (!this.Takes(asks)) { let water = this.rock.WaterAt(this.at.x, $f(this.at.y + 0.10000000149011612), this.at.z);
this.Presses(dt, asks, water);
if ((this.sinks || ((water > (-999)) && (this.swims ? ($f(water - this.at.y) > 0.3499999940395355) : ($f(water - this.at.y) > 1.2000000476837158))))) { this.Swims(dt, asks, water);
} else { this.Walks(dt, asks, water);
}}
}if ((($f(this.fell - this.at.y) > 9) && (this.holds == null))) { ($2 = this.lastStood, this.Lost$($2.x, $2.y, $2.z));
}this.Breathes(dt);
}
}
  $new(rock, at) { let $1, $2, $3, $4, $5, $6; { (this.rock = rock);
$4 = ($2 = ($1 = this.lastStood, $1.x = at.x, $1.y = at.y, $1.z = at.z, $1), $3 = this.lastAir, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z, $3), $5 = this.at, $5.x = $4.x, $5.y = $4.y, $5.z = $4.z;
(this.fell = at.y);
{ let i = 0;
for (; (i < this.trail.length); (i = (i + 1 | 0))) { $6 = $at(this.trail, i), $6.x = at.x, $6.y = at.y, $6.z = at.z;
}}
}
return this; }
  Presses(dt, asks, water) { let $1, $2; { let wades = ((water > (-999)) && ($f(water - this.at.y) > 0.3499999940395355));
if ((this.sinks && (asks.ahead <= 0))) { (this.sinks = false);
}let went = $f(Math.sqrt($f($f($f(this.at.x - this.pressedAt.x) * $f(this.at.x - this.pressedAt.x)) + $f($f(this.at.z - this.pressedAt.z) * $f(this.at.z - this.pressedAt.z)))));
if ((((this.sinks || (!wades && !this.under)) || (asks.ahead < 0.5)) || (went > 0.30000001192092896))) { (this.pressed = 0);
$1 = this.at, $2 = this.pressedAt, $2.x = $1.x, $2.y = $1.y, $2.z = $1.z;
return;
}
(this.pressed = $f(this.pressed + dt));
if ((this.pressed < 0.699999988079071)) { return;
}(this.pressed = 0);
(this.sinks = this.WayBelow(asks.yaw));
}
}
  Slips(dt, want) { this.Slips$(dt, want.x, want.y, want.z); return new Vector3($r[0], $r[1], $r[2]); }
  Slips$(dt, want$x, want$y, want$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let fast = $f(Math.sqrt($f($f(want$x * want$x) + $f(want$z * want$z))));
(this.aside = ($1 = this.aside, $2 = $f(dt * 0.8999999761581421), ((Math.abs($f(0 - $1)) <= $2) ? 0 : $f($1 + $f((($f(0 - $1) >= 0) ? 1 : (-1)) * $2)))));
if ((fast < 0.10000000149011612)) { (this.slowed = (this.aside = 0));
$3 = this.at, $4 = this.slowFrom, $4.x = $3.x, $4.y = $3.y, $4.z = $3.z;
$r[0] = want$x, $r[1] = want$y, $r[2] = want$z;
return;
}
(this.slowed = $f(this.slowed + dt));
if ((($5 = this.at, $6 = this.slowFrom, $7 = $f($5.x - $6.x), $8 = $f($5.y - $6.y), $9 = $f($5.z - $6.z), $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9))))) > 0.2199999988079071)) { (this.slowed = 0);
$10 = this.at, $11 = this.slowFrom, $11.x = $10.x, $11.y = $10.y, $11.z = $10.z;
}
if ((this.slowed > 0.3499999940395355)) { let most = 0.029999999329447746;
(this.slowed = 0);
{ let k = (-4);
for (; (k <= 4); (k = (k + 1 | 0))) { let turn = $f($f(k) * 0.33000001311302185);
let c = $f(Math.cos(turn));
let n = $f(Math.sin(turn));
let x = $f($f($f(want$x * c) + $f(want$z * n)) / fast);
let z = $f($f($f(want$z * c) - $f(want$x * n)) / fast);
let open = 0;
{ let on = 1;
for (; (on <= 3); (on = (on + 1 | 0))) { let air = ($12 = this.rock.Air($f(this.at.x + $f($f(x * $f(on)) * 0.2800000011920929)), $f(this.at.y + $f(this.high * 0.41999998688697815)), $f(this.at.z + $f($f(z * $f(on)) * 0.2800000011920929))), $13 = this.rock.Air($f(this.at.x + $f($f(x * $f(on)) * 0.2800000011920929)), $f(this.at.y + $f(this.high * 0.8500000238418579)), $f(this.at.z + $f($f(z * $f(on)) * 0.2800000011920929))), (($12 < $13) ? $12 : $13));
if ((air < 0.10000000149011612)) { break;
}(open = $f(open + ((air < 0.3499999940395355) ? air : 0.3499999940395355)));
}
}
(open = $f(open - $f($f(Math.abs(k)) * 0.019999999552965164)));
if (((k === 0) || (open <= most))) { continue;
}(most = open);
(this.aside = turn);
}
}
}
if ((this.aside === 0)) { $r[0] = want$x, $r[1] = want$y, $r[2] = want$z;
return;
}let ca = $f(Math.cos(this.aside));
let sa = $f(Math.sin(this.aside));
$r[0] = $f($f(want$x * ca) + $f(want$z * sa)), $r[1] = want$y, $r[2] = $f($f(want$z * ca) - $f(want$x * sa));
return;
}
}
  Step(dt, asks) { { { while (((dt > 0))) { let part = ((dt < 0.01666666753590107) ? dt : 0.01666666753590107);
this.Part(part, asks);
(dt = $f(dt - part));
}
}
}
}
  Swims(dt, asks, water) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43; { let floor; if (!this.swims) { let eye = $f($f(this.at.y + this.high) - 0.11999999731779099);
(this.high = 0.6000000238418579);
(this.at.y = $f($f(eye - this.high) + 0.11999999731779099));
(this.swims = true);
(this.vel.y = $f(this.vel.y * 0.30000001192092896));
}
(this.grounded = false);
let feels = (((asks.ahead > 0) && this.under) && (Math.abs(this.pitch) < 0.6000000238418579));
let goes = (feels ? this.Feeling(asks) : this.pitch);
let cp = $f(Math.cos(goes));
let sp = $f(Math.sin(goes));
let sy = $f(Math.sin(this.yaw));
let cy = $f(Math.cos(this.yaw));
let dives = (($f($f(this.at.y + this.high) - 0.11999999731779099) < $f(water - 0.15000000596046448)) || ((asks.ahead > 0) && (this.pitch < (-0.3499999940395355))));
$1 = (feels ? 1.2999999523162842 : 1);
let want$x = $f($f($f($f(sy * (dives ? cp : 1)) * asks.ahead) + $f(cy * asks.side)) * $1), want$y = $f((dives ? $f(sp * asks.ahead) : 0) * $1), want$z = $f($f($f($f(cy * (dives ? cp : 1)) * asks.ahead) - $f(sy * asks.side)) * $1);
if (asks.jump) { (want$y = $f(want$y + 0.800000011920929));
}let lift = (dives ? (feels ? 0 : ((asks.ahead > 0) ? 0.11999999731779099 : 0.550000011920929)) : Mathf_Clamp_Single_Single_Single($f($f($f(water + 0.10000000149011612) - $f($f(this.at.y + this.high) - 0.11999999731779099)) * 3), (-1), 1));
(want$y = $f(want$y + lift));
if (this.sinks) { this.Follows$(), $2 = $r[0], $3 = $r[1], $4 = $r[2], $5 = $f($2 * 1), $6 = $f($3 * 1), $7 = $f($4 * 1), want$x = $f($5 * 1.25), want$y = $f($6 * 1.25), want$z = $f($7 * 1.25);
}
$8 = this.vel, $9 = $8.x, $10 = $8.y, $11 = $8.z, $12 = $f(2.5999999046325684 * dt), $13 = $f(want$x - $9), $14 = $f(want$y - $10), $15 = $f(want$z - $11), $16 = $f(Math.sqrt($f($f($f($13 * $13) + $f($14 * $14)) + $f($15 * $15)))), ((($16 <= $12) || ($16 < 9.999999974752427E-07)) ? ($17 = want$x, $18 = want$y, $19 = want$z) : ($20 = $f($12 / $16), $17 = $f($9 + $f($13 * $20)), $18 = $f($10 + $f($14 * $20)), $19 = $f($11 + $f($15 * $20)))), $21 = this.vel, $21.x = $17, $21.y = $18, $21.z = $19;
$22 = this.at, $23 = this.vel;
let next$x = $f($22.x + $f($23.x * dt)), next$y = $f($22.y + $f($23.y * dt)), next$z = $f($22.z + $f($23.z * dt));
if ((!this.sinks && ($f($f($f(this.at.y + this.high) - 0.11999999731779099) + $f(this.vel.y * dt)) > $f(water + 0.11999999731779099)))) { (next$y = ($26 = ($24 = this.at.y, $25 = $f($f($f(water + 0.11999999731779099) - this.high) + 0.11999999731779099), (($24 > $25) ? $24 : $25)), ((next$y < $26) ? next$y : $26)));
}let mid = $f(this.high * 0.5);
{ let turn = 0;
for (; (turn < 3); (turn = (turn + 1 | 0))) { let c = this.rock.Air(next$x, $f(next$y + mid), next$z);
if ((c >= 0.27000001072883606)) { break;
}$27 = this.rock, $28 = $f(next$y + mid), $29 = $f($27.Air($f(next$x + 0.05000000074505806), $28, next$z) - $27.Air($f(next$x - 0.05000000074505806), $28, next$z)), $30 = $f($27.Air(next$x, $f($28 + 0.05000000074505806), next$z) - $27.Air(next$x, $f($28 - 0.05000000074505806), next$z)), $31 = $f($27.Air(next$x, $28, $f(next$z + 0.05000000074505806)) - $27.Air(next$x, $28, $f(next$z - 0.05000000074505806))), $32 = $f(Math.sqrt($f($f($f($29 * $29) + $f($30 * $30)) + $f($31 * $31)))), (($32 > 9.999999974752427E-07) ? ($33 = $f($29 / $32), $34 = $f($30 / $32), $35 = $f($31 / $32)) : ($33 = 0, $34 = 1, $35 = 0)), $36 = $f(0.27000001072883606 - c), next$x = $f(next$x + $f($33 * $36)), next$y = $f(next$y + $f($34 * $36)), next$z = $f(next$z + $f($35 * $36));
}
}
(this.gone = $f(this.gone + ($37 = this.at, $38 = $f($37.x - next$x), $39 = $f($37.y - next$y), $40 = $f($37.z - next$z), $f(Math.sqrt($f($f($f($38 * $38) + $f($39 * $39)) + $f($40 * $40)))))));
$41 = this.at, $41.x = next$x, $41.y = next$y, $41.z = next$z;
(this.fell = this.at.y);
if ((((!this.sinks && ($43 = this.Floor(this.at.x, $f(this.at.y + 0.30000001192092896), this.at.z, 1.399999976158142, ($42 = { v: null })), (floor = $42.v), $43)) && ($f(water - floor) < 1.0800000429153442)) && (this.rock.Air(this.at.x, $f(floor + 1), this.at.z) > 0.10000000149011612))) { let eye = $f($f(this.at.y + this.high) - 0.11999999731779099);
(this.at.y = floor);
(this.high = Mathf_Clamp_Single_Single_Single($f($f(eye - floor) + 0.11999999731779099), 0.41999998688697815, 1.7200000286102295));
(this.swims = false);
(this.grounded = true);
}
}
}
  Takes(asks) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { (this.spent = !!(this.spent & (asks.left || asks.right)));
if ((this.spent || (!asks.left && !asks.right))) { return false;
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
  Walks(dt, asks, water) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19; { (this.swims = false);
let sy = $f(Math.sin(this.yaw));
let cy = $f(Math.cos(this.yaw));
let m = $f(Math.sqrt($f($f(asks.ahead * asks.ahead) + $f(asks.side * asks.side))));
let low = Mathf_Clamp01($f($f(this.high - 0.41999998688697815) / 1.3000000715255737));
let speed = $f($f($f(1.5499999523162842 * $f(0.27000001072883606 + $f($f(0.7300000190734863 * low) * low))) * $f(1 + $f($f(0.3199999928474426 - 1) * Mathf_Clamp01(this.turned)))) * $f(1 - $f(0.5 * Mathf_Clamp01(this.hurt))));
if ((water > (-999))) { (speed = $f(speed * $f(1 - $f(0.44999998807907104 * Mathf_Clamp01($f($f(water - this.at.y) / 0.8999999761581421))))));
}if ((m > 1)) { (speed = $f(speed / m));
}let want$x = $f($f($f(sy * asks.ahead) + $f(cy * asks.side)) * speed), want$y = this.vel.y, want$z = $f($f($f(cy * asks.ahead) - $f(sy * asks.side)) * speed);
this.Slips$(dt, want$x, want$y, want$z), $1 = $r[0], $2 = $r[1], $3 = $r[2], want$x = $1, want$y = $2, want$z = $3;
$4 = this.vel, $5 = $4.x, $6 = $4.y, $7 = $4.z, $8 = $f((this.grounded ? 9 : 2.5) * dt), $9 = $f(want$x - $5), $10 = $f(want$y - $6), $11 = $f(want$z - $7), $12 = $f(Math.sqrt($f($f($f($9 * $9) + $f($10 * $10)) + $f($11 * $11)))), ((($12 <= $8) || ($12 < 9.999999974752427E-07)) ? ($13 = want$x, $14 = want$y, $15 = want$z) : ($16 = $f($8 / $12), $13 = $f($5 + $f($9 * $16)), $14 = $f($6 + $f($10 * $16)), $15 = $f($7 + $f($11 * $16)))), $17 = this.vel, $17.x = $13, $17.y = $14, $17.z = $15;
(this.vel.y = (this.grounded ? 0 : $f(this.vel.y - $f(9.800000190734863 * dt))));
if (((asks.jump && this.grounded) && (this.high > 1.2999999523162842))) { (this.vel.y = 3.4000000953674316);
(this.grounded = false);
}
$18 = this.at;
let from$x = $18.x, from$y = $18.y, from$z = $18.z;
if ((((!this.Goes$($f(this.at.x + $f(this.vel.x * dt)), $f(this.at.y + $f(this.vel.y * dt)), $f(this.at.z + $f(this.vel.z * dt)), dt) && !this.Goes$($f(this.at.x + $f(this.vel.x * dt)), $f(this.at.y + $f(this.vel.y * dt)), this.at.z, dt)) && !this.Goes$(this.at.x, $f(this.at.y + $f(this.vel.y * dt)), $f(this.at.z + $f(this.vel.z * dt)), dt)) && !this.Goes$(this.at.x, $f(this.at.y + $f(this.vel.y * dt)), this.at.z, dt))) { $19 = this.vel, $19.x = 0, $19.y = 0, $19.z = 0;
}this.Frees$(dt, $f($f(sy * asks.ahead) + $f(cy * asks.side)), 0, $f($f(cy * asks.ahead) - $f(sy * asks.side)), speed);
(this.gone = $f(this.gone + $f(Math.sqrt($f($f($f(this.at.x - from$x) * $f(this.at.x - from$x)) + $f($f(this.at.z - from$z) * $f(this.at.z - from$z)))))));
}
}
  WayBelow(yaw) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let least = 4.5;
let found = false;
for (let passage of this.rock.net.passages) { { let points = passage.points;
let middle = $at(points, (points.length / 2 | 0));
if ((this.rock.WaterAt(middle.at.x, $f(middle.at.y + 0.30000001192092896), middle.at.z) < $f(middle.at.y + middle.high))) { continue;
}{ let i = 0;
for (; (i < points.length); (i = (i + 1 | 0))) { let far = ($1 = this.at, $2 = $at(points, i).at, $3 = $f($1.x - $f($2.x + 0)), $4 = $f($1.y - $f($2.y + 1)), $5 = $f($1.z - $f($2.z + 0)), $f(Math.sqrt($f($f($f($3 * $3) + $f($4 * $4)) + $f($5 * $5)))));
$8 = $at(points, ($6 = (i + 1 | 0), $7 = (points.length - 1 | 0), (($6 < $7) ? $6 : $7))).at, $10 = $at(points, ($9 = (i - 1 | 0), (($9 > 0) ? $9 : 0))).at;
let along$x = $f($8.x - $10.x), along$y = $f($8.y - $10.y), along$z = $f($8.z - $10.z);
let with_ = $f($f(along$x * $f(Math.sin(yaw))) + $f(along$z * $f(Math.cos(yaw))));
if (((far >= least) || (Math.abs(with_) < $f(0.20000000298023224 * $f(Math.sqrt($f($f($f(along$x * along$x) + $f(along$y * along$y)) + $f(along$z * along$z)))))))) { continue;
}(least = far);
(found = true);
(this.follows = passage);
(this.onward = ((with_ > 0) ? 1 : (-1)));
(this.toward = i);
}
}
}
}
return found;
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
  constructor() { this.at = new Vector3(); this.high = 0; this.wide = 0; }
  $copy() { const o = new PassagePoint(); o.at = $copy(this.at); o.high = this.high; o.wide = this.wide; return o; }
  $set(o) { this.at = $copy(o.at); this.high = o.high; this.wide = o.wide; }
  $new(x, y, z, wide, high) { let $1; { $1 = this.at, $1.x = x, $1.y = y, $1.z = z;
(this.wide = wide);
(this.high = high);
}
return this; }
}
class PassageRock {
  constructor() { this.deep = 0; this.halls = null; this.net = null; this.ofPassage = null; this.ofStep = null; this.south = 0; this.steps = null; this.stones = null; this.west = 0; this.wide = 0; }
  Air(x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { let cell = ($1 = $i(Math.floor($f($f(x - this.west) / 4))), $2 = $i(Math.floor($f($f(z - this.south) / 4))), ((((($1 < 0) || ($2 < 0)) || ($1 >= this.wide)) || ($2 >= this.deep)) ? (-1) : (Math.imul($2, this.wide) + $1 | 0)));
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
}for (let s of $at(this.stones, cell)) { { (air = ($11 = this.OffStone($at(this.net.stones, s), x, y, z), $12 = (($at(this.net.stones, s).kind === 0) ? 0.019999999552965164 : 0.11999999731779099), $14 = $f(($13 = $f($12 - Math.abs($f(air - $11))), (($13 > 0) ? $13 : 0)) / $12), $f(((air < $11) ? air : $11) - $f($f($f($14 * $14) * $12) * 0.25))));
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
  ByRope(x, z) { let $1; { let all = 1;
for (let h of this.net.holds) { { if (h.rope) { (all = ($1 = Mathf_Clamp01($f($f(Math.sqrt($f($f($f(x - h.from.x) * $f(x - h.from.x)) + $f($f(z - h.from.z) * $f(z - h.from.z))))) - 0.8999999761581421)), ((all < $1) ? all : $1)));
}}}
return all;
}
}
  CellOf(x, z) { { let i = $i(Math.floor($f($f(x - this.west) / 4)));
let j = $i(Math.floor($f($f(z - this.south) / 4)));
return (((((i < 0) || (j < 0)) || (i >= this.wide)) || (j >= this.deep)) ? (-1) : (Math.imul(j, this.wide) + i | 0));
}
}
  Draught(x, y, z) { this.Draught$(x, y, z); return new Vector3($r[0], $r[1], $r[2]); }
  Draught$(x, y, z) { let $1, $2, $3, $4; { let way; let n = this.StepAt(x, y, z);
if ((n < 0)) { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}let passage = $at(this.net.passages, $at(this.ofPassage, n));
if ((passage.draught === 0)) { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}(this.Along(n, x, z, ($1 = { v: null }), ($2 = { v: null })), (way = $2.v));
let p = $at(passage.points, $at(this.ofStep, n));
let open = ((passage.kind === 6) ? $f($f(p.wide * p.wide) * 0.800000011920929) : $f($f(p.wide * p.high) * 0.8500000238418579));
$4 = ($3 = $f(passage.draught / ((open > 0.30000001192092896) ? open : 0.30000001192092896)), (($3 < 2.5) ? $3 : 2.5)), $r[0] = $f(way.x * $4), $r[1] = $f(way.y * $4), $r[2] = $f(way.z * $4);
return;
}
}
  InHall(hall, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130, $131, $132, $133, $134, $135, $136, $137, $138, $139, $140, $141, $142, $143, $144, $145, $146, $147, $148, $149, $150, $151, $152, $153, $154, $155, $156, $157, $158, $159, $160, $161, $162, $163, $164, $165, $166, $167, $168, $169, $170, $171, $172, $173, $174, $175, $176, $177, $178, $179, $180, $181, $182, $183, $184, $185, $186, $187, $188, $189, $190, $191, $192, $193, $194, $195, $196, $197, $198, $199, $200, $201, $202, $203, $204, $205, $206, $207, $208, $209, $210; { let dx = $f(x - hall.at.x);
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
let air = ((k1 < 9.999999747378752E-05) ? ($3 = ($1 = hall.acrossX, $2 = hall.acrossZ, (($1 < $2) ? $1 : $2)), ((up < $3) ? up : $3)) : $f($f(k0 * $f(1 - k0)) / k1));
if ((k0 < 0.4000000059604645)) { (air = ($7 = $f(($6 = ($4 = hall.acrossX, $5 = hall.acrossZ, (($4 < $5) ? $4 : $5)), ((up < $6) ? up : $6)) * 0.6000000238418579), ((air > $7) ? air : $7)));
}let big = ($8 = $f(hall.high * 0.09000000357627869), (($8 < 1.7000000476837158) ? $8 : 1.7000000476837158));
let floor = $f(y - floorAt);
if ((air < $f(big * 2.5))) { (air = $f(air + $f($f($f(big * ($9 = $f(x / 5.5), $10 = $f(y / 4), $11 = $f(z / 5.5), $12 = (this.net.seed + 12 | 0), $13 = $i(Math.floor($9)), $14 = $i(Math.floor($10)), $15 = $i(Math.floor($11)), $17 = ($16 = $f($9 - $f($13)), $f($f($16 * $16) * $f(3 - $f(2 * $16)))), $19 = ($18 = $f($10 - $f($14)), $f($f($18 * $18) * $f(3 - $f(2 * $18)))), $21 = ($20 = $f($11 - $f($15)), $f($f($20 * $20) * $f(3 - $f(2 * $20)))), $28 = ($24 = ($22 = GorgeNoise_Hash($13, $14, $15, $12), $23 = GorgeNoise_Hash(($13 + 1 | 0), $14, $15, $12), $f($22 + $f($f($23 - $22) * Mathf_Clamp01($17)))), $27 = ($25 = GorgeNoise_Hash($13, ($14 + 1 | 0), $15, $12), $26 = GorgeNoise_Hash(($13 + 1 | 0), ($14 + 1 | 0), $15, $12), $f($25 + $f($f($26 - $25) * Mathf_Clamp01($17)))), $f($24 + $f($f($27 - $24) * Mathf_Clamp01($19)))), $35 = ($31 = ($29 = GorgeNoise_Hash($13, $14, ($15 + 1 | 0), $12), $30 = GorgeNoise_Hash(($13 + 1 | 0), $14, ($15 + 1 | 0), $12), $f($29 + $f($f($30 - $29) * Mathf_Clamp01($17)))), $34 = ($32 = GorgeNoise_Hash($13, ($14 + 1 | 0), ($15 + 1 | 0), $12), $33 = GorgeNoise_Hash(($13 + 1 | 0), ($14 + 1 | 0), ($15 + 1 | 0), $12), $f($32 + $f($f($33 - $32) * Mathf_Clamp01($17)))), $f($31 + $f($f($34 - $31) * Mathf_Clamp01($19)))), $f($f($f($28 + $f($f($35 - $28) * Mathf_Clamp01($21))) * 2) - 1))) + $f($f(big * 0.5) * ($36 = $f(x / 2.0999999046325684), $37 = $f(y / 1.2999999523162842), $38 = $f(z / 2.0999999046325684), $39 = (this.net.seed + 13 | 0), $40 = $i(Math.floor($36)), $41 = $i(Math.floor($37)), $42 = $i(Math.floor($38)), $44 = ($43 = $f($36 - $f($40)), $f($f($43 * $43) * $f(3 - $f(2 * $43)))), $46 = ($45 = $f($37 - $f($41)), $f($f($45 * $45) * $f(3 - $f(2 * $45)))), $48 = ($47 = $f($38 - $f($42)), $f($f($47 * $47) * $f(3 - $f(2 * $47)))), $55 = ($51 = ($49 = GorgeNoise_Hash($40, $41, $42, $39), $50 = GorgeNoise_Hash(($40 + 1 | 0), $41, $42, $39), $f($49 + $f($f($50 - $49) * Mathf_Clamp01($44)))), $54 = ($52 = GorgeNoise_Hash($40, ($41 + 1 | 0), $42, $39), $53 = GorgeNoise_Hash(($40 + 1 | 0), ($41 + 1 | 0), $42, $39), $f($52 + $f($f($53 - $52) * Mathf_Clamp01($44)))), $f($51 + $f($f($54 - $51) * Mathf_Clamp01($46)))), $62 = ($58 = ($56 = GorgeNoise_Hash($40, $41, ($42 + 1 | 0), $39), $57 = GorgeNoise_Hash(($40 + 1 | 0), $41, ($42 + 1 | 0), $39), $f($56 + $f($f($57 - $56) * Mathf_Clamp01($44)))), $61 = ($59 = GorgeNoise_Hash($40, ($41 + 1 | 0), ($42 + 1 | 0), $39), $60 = GorgeNoise_Hash(($40 + 1 | 0), ($41 + 1 | 0), ($42 + 1 | 0), $39), $f($59 + $f($f($60 - $59) * Mathf_Clamp01($44)))), $f($58 + $f($f($61 - $58) * Mathf_Clamp01($46)))), $f($f($f($55 + $f($f($62 - $55) * Mathf_Clamp01($48))) * 2) - 1)))) + $f(0.05000000074505806 * ($63 = $f(x / 0.5), $64 = $f(y / 0.4000000059604645), $65 = $f(z / 0.5), $66 = (this.net.seed + 14 | 0), $67 = $i(Math.floor($63)), $68 = $i(Math.floor($64)), $69 = $i(Math.floor($65)), $71 = ($70 = $f($63 - $f($67)), $f($f($70 * $70) * $f(3 - $f(2 * $70)))), $73 = ($72 = $f($64 - $f($68)), $f($f($72 * $72) * $f(3 - $f(2 * $72)))), $75 = ($74 = $f($65 - $f($69)), $f($f($74 * $74) * $f(3 - $f(2 * $74)))), $82 = ($78 = ($76 = GorgeNoise_Hash($67, $68, $69, $66), $77 = GorgeNoise_Hash(($67 + 1 | 0), $68, $69, $66), $f($76 + $f($f($77 - $76) * Mathf_Clamp01($71)))), $81 = ($79 = GorgeNoise_Hash($67, ($68 + 1 | 0), $69, $66), $80 = GorgeNoise_Hash(($67 + 1 | 0), ($68 + 1 | 0), $69, $66), $f($79 + $f($f($80 - $79) * Mathf_Clamp01($71)))), $f($78 + $f($f($81 - $78) * Mathf_Clamp01($73)))), $89 = ($85 = ($83 = GorgeNoise_Hash($67, $68, ($69 + 1 | 0), $66), $84 = GorgeNoise_Hash(($67 + 1 | 0), $68, ($69 + 1 | 0), $66), $f($83 + $f($f($84 - $83) * Mathf_Clamp01($71)))), $88 = ($86 = GorgeNoise_Hash($67, ($68 + 1 | 0), ($69 + 1 | 0), $66), $87 = GorgeNoise_Hash(($67 + 1 | 0), ($68 + 1 | 0), ($69 + 1 | 0), $66), $f($86 + $f($f($87 - $86) * Mathf_Clamp01($71)))), $f($85 + $f($f($88 - $85) * Mathf_Clamp01($73)))), $f($f($f($82 + $f($f($89 - $82) * Mathf_Clamp01($75))) * 2) - 1))))));
(air = $f(air - $f($f(($90 = $f(big * 0.41999998688697815), (($90 < 0.550000011920929) ? $90 : 0.550000011920929)) * this.ByRope(x, z)) * ($91 = this.net.seed, $92 = CaveBeds_At(y, $91), $93 = $f($f($f($92) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash($92, 3, 7, $91) * 2) - 1))) * 0.4399999976158142), $94 = $f(y - $93), $111 = ($95 = CaveBeds_Own($92, $91), $110 = ($96 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($92, 1, 1, $91))), $97 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($92, 1, 2, $91))), $98 = $i(Math.floor($96)), $99 = $i(Math.floor($97)), $100 = $f($96 - $f($98)), $101 = $f($97 - $f($99)), $102 = Mathf_Clamp01($f($f($100 - 0.9599999785423279) / 0.03999999910593033)), $103 = Mathf_Clamp01($f($f($101 - 0.9700000286102295) / 0.029999999329447746)), $106 = ($104 = GorgeNoise_Hash($92, $98, $99, ($91 + 1 | 0)), $105 = GorgeNoise_Hash($92, ($98 + 1 | 0), $99, ($91 + 1 | 0)), $f($104 + $f($f($105 - $104) * Mathf_Clamp01($102)))), $109 = (($103 > 0) ? ($107 = GorgeNoise_Hash($92, $98, ($99 + 1 | 0), ($91 + 1 | 0)), $108 = GorgeNoise_Hash($92, ($98 + 1 | 0), ($99 + 1 | 0), ($91 + 1 | 0)), $f($107 + $f($f($108 - $107) * Mathf_Clamp01($102)))) : $106), $f($106 + $f($f($109 - $106) * Mathf_Clamp01($103)))), ((($95 > 0.8999999761581421) && ($110 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($95 + $f($f($110 - 0.5) * 0.6000000238418579)))), (($94 >= 0.04500000178813934) ? $111 : ($129 = ($112 = ($92 - 1 | 0), $113 = CaveBeds_Own($112, $91), $128 = ($114 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($112, 1, 1, $91))), $115 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($112, 1, 2, $91))), $116 = $i(Math.floor($114)), $117 = $i(Math.floor($115)), $118 = $f($114 - $f($116)), $119 = $f($115 - $f($117)), $120 = Mathf_Clamp01($f($f($118 - 0.9599999785423279) / 0.03999999910593033)), $121 = Mathf_Clamp01($f($f($119 - 0.9700000286102295) / 0.029999999329447746)), $124 = ($122 = GorgeNoise_Hash($112, $116, $117, ($91 + 1 | 0)), $123 = GorgeNoise_Hash($112, ($116 + 1 | 0), $117, ($91 + 1 | 0)), $f($122 + $f($f($123 - $122) * Mathf_Clamp01($120)))), $127 = (($121 > 0) ? ($125 = GorgeNoise_Hash($112, $116, ($117 + 1 | 0), ($91 + 1 | 0)), $126 = GorgeNoise_Hash($112, ($116 + 1 | 0), ($117 + 1 | 0), ($91 + 1 | 0)), $f($125 + $f($f($126 - $125) * Mathf_Clamp01($120)))) : $124), $f($124 + $f($f($127 - $124) * Mathf_Clamp01($121)))), ((($113 > 0.8999999761581421) && ($128 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($113 + $f($f($128 - 0.5) * 0.6000000238418579)))), $f($129 + $f($f($111 - $129) * Mathf_Clamp01($f($94 / 0.04500000178813934))))))))));
}
if ((floor < 1.600000023841858)) { (floor = $f(floor - $f($f(hall.rough * $f($f(0.6000000238418579 * ($130 = $f(x / 3.700000047683716), $131 = $f(z / 3.700000047683716), $132 = (this.net.seed + 16 | 0), $133 = $i(Math.floor($130)), $134 = $i(Math.floor(1)), $135 = $i(Math.floor($131)), $137 = ($136 = $f($130 - $f($133)), $f($f($136 * $136) * $f(3 - $f(2 * $136)))), $139 = ($138 = $f(1 - $f($134)), $f($f($138 * $138) * $f(3 - $f(2 * $138)))), $141 = ($140 = $f($131 - $f($135)), $f($f($140 * $140) * $f(3 - $f(2 * $140)))), $148 = ($144 = ($142 = GorgeNoise_Hash($133, $134, $135, $132), $143 = GorgeNoise_Hash(($133 + 1 | 0), $134, $135, $132), $f($142 + $f($f($143 - $142) * Mathf_Clamp01($137)))), $147 = ($145 = GorgeNoise_Hash($133, ($134 + 1 | 0), $135, $132), $146 = GorgeNoise_Hash(($133 + 1 | 0), ($134 + 1 | 0), $135, $132), $f($145 + $f($f($146 - $145) * Mathf_Clamp01($137)))), $f($144 + $f($f($147 - $144) * Mathf_Clamp01($139)))), $155 = ($151 = ($149 = GorgeNoise_Hash($133, $134, ($135 + 1 | 0), $132), $150 = GorgeNoise_Hash(($133 + 1 | 0), $134, ($135 + 1 | 0), $132), $f($149 + $f($f($150 - $149) * Mathf_Clamp01($137)))), $154 = ($152 = GorgeNoise_Hash($133, ($134 + 1 | 0), ($135 + 1 | 0), $132), $153 = GorgeNoise_Hash(($133 + 1 | 0), ($134 + 1 | 0), ($135 + 1 | 0), $132), $f($152 + $f($f($153 - $152) * Mathf_Clamp01($137)))), $f($151 + $f($f($154 - $151) * Mathf_Clamp01($139)))), $f($f($f($148 + $f($f($155 - $148) * Mathf_Clamp01($141))) * 2) - 1))) + $f(0.18000000715255737 * ($156 = $f(x / 1.100000023841858), $157 = $f(z / 1.100000023841858), $158 = (this.net.seed + 17 | 0), $159 = $i(Math.floor($156)), $160 = $i(Math.floor(1)), $161 = $i(Math.floor($157)), $163 = ($162 = $f($156 - $f($159)), $f($f($162 * $162) * $f(3 - $f(2 * $162)))), $165 = ($164 = $f(1 - $f($160)), $f($f($164 * $164) * $f(3 - $f(2 * $164)))), $167 = ($166 = $f($157 - $f($161)), $f($f($166 * $166) * $f(3 - $f(2 * $166)))), $174 = ($170 = ($168 = GorgeNoise_Hash($159, $160, $161, $158), $169 = GorgeNoise_Hash(($159 + 1 | 0), $160, $161, $158), $f($168 + $f($f($169 - $168) * Mathf_Clamp01($163)))), $173 = ($171 = GorgeNoise_Hash($159, ($160 + 1 | 0), $161, $158), $172 = GorgeNoise_Hash(($159 + 1 | 0), ($160 + 1 | 0), $161, $158), $f($171 + $f($f($172 - $171) * Mathf_Clamp01($163)))), $f($170 + $f($f($173 - $170) * Mathf_Clamp01($165)))), $181 = ($177 = ($175 = GorgeNoise_Hash($159, $160, ($161 + 1 | 0), $158), $176 = GorgeNoise_Hash(($159 + 1 | 0), $160, ($161 + 1 | 0), $158), $f($175 + $f($f($176 - $175) * Mathf_Clamp01($163)))), $180 = ($178 = GorgeNoise_Hash($159, ($160 + 1 | 0), ($161 + 1 | 0), $158), $179 = GorgeNoise_Hash(($159 + 1 | 0), ($160 + 1 | 0), ($161 + 1 | 0), $158), $f($178 + $f($f($179 - $178) * Mathf_Clamp01($163)))), $f($177 + $f($f($180 - $177) * Mathf_Clamp01($165)))), $f($f($f($174 + $f($f($181 - $174) * Mathf_Clamp01($167))) * 2) - 1))))) + $f(0.019999999552965164 * ($182 = $f(x / 0.30000001192092896), $183 = $f(z / 0.30000001192092896), $184 = (this.net.seed + 18 | 0), $185 = $i(Math.floor($182)), $186 = $i(Math.floor(1)), $187 = $i(Math.floor($183)), $189 = ($188 = $f($182 - $f($185)), $f($f($188 * $188) * $f(3 - $f(2 * $188)))), $191 = ($190 = $f(1 - $f($186)), $f($f($190 * $190) * $f(3 - $f(2 * $190)))), $193 = ($192 = $f($183 - $f($187)), $f($f($192 * $192) * $f(3 - $f(2 * $192)))), $200 = ($196 = ($194 = GorgeNoise_Hash($185, $186, $187, $184), $195 = GorgeNoise_Hash(($185 + 1 | 0), $186, $187, $184), $f($194 + $f($f($195 - $194) * Mathf_Clamp01($189)))), $199 = ($197 = GorgeNoise_Hash($185, ($186 + 1 | 0), $187, $184), $198 = GorgeNoise_Hash(($185 + 1 | 0), ($186 + 1 | 0), $187, $184), $f($197 + $f($f($198 - $197) * Mathf_Clamp01($189)))), $f($196 + $f($f($199 - $196) * Mathf_Clamp01($191)))), $207 = ($203 = ($201 = GorgeNoise_Hash($185, $186, ($187 + 1 | 0), $184), $202 = GorgeNoise_Hash(($185 + 1 | 0), $186, ($187 + 1 | 0), $184), $f($201 + $f($f($202 - $201) * Mathf_Clamp01($189)))), $206 = ($204 = GorgeNoise_Hash($185, ($186 + 1 | 0), ($187 + 1 | 0), $184), $205 = GorgeNoise_Hash(($185 + 1 | 0), ($186 + 1 | 0), ($187 + 1 | 0), $184), $f($204 + $f($f($205 - $204) * Mathf_Clamp01($189)))), $f($203 + $f($f($206 - $203) * Mathf_Clamp01($191)))), $f($f($f($200 + $f($f($207 - $200) * Mathf_Clamp01($193))) * 2) - 1))))));
}return ($210 = ($209 = $f(($208 = $f(0.800000011920929 - Math.abs($f(air - floor))), (($208 > 0) ? $208 : 0)) / 0.800000011920929), $f(((air < floor) ? air : floor) - $f($f($f($209 * $209) * 0.800000011920929) * 0.25))), (((-2.200000047683716) > $210) ? (-2.200000047683716) : $210));
}
}
  InShaft(a, b, first, last, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105; { let t = Mathf_Clamp01($f($f(y - a.at.y) / $f(b.at.y - a.at.y)));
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
}let flutes = $f($f($f($f((-($8 = this.net.seed, $9 = CaveBeds_At(y, $8), $10 = $f($f($f($9) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash($9, 3, 7, $8) * 2) - 1))) * 0.4399999976158142), $11 = $f(y - $10), $28 = ($12 = CaveBeds_Own($9, $8), $27 = ($13 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($9, 1, 1, $8))), $14 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($9, 1, 2, $8))), $15 = $i(Math.floor($13)), $16 = $i(Math.floor($14)), $17 = $f($13 - $f($15)), $18 = $f($14 - $f($16)), $19 = Mathf_Clamp01($f($f($17 - 0.9599999785423279) / 0.03999999910593033)), $20 = Mathf_Clamp01($f($f($18 - 0.9700000286102295) / 0.029999999329447746)), $23 = ($21 = GorgeNoise_Hash($9, $15, $16, ($8 + 1 | 0)), $22 = GorgeNoise_Hash($9, ($15 + 1 | 0), $16, ($8 + 1 | 0)), $f($21 + $f($f($22 - $21) * Mathf_Clamp01($19)))), $26 = (($20 > 0) ? ($24 = GorgeNoise_Hash($9, $15, ($16 + 1 | 0), ($8 + 1 | 0)), $25 = GorgeNoise_Hash($9, ($15 + 1 | 0), ($16 + 1 | 0), ($8 + 1 | 0)), $f($24 + $f($f($25 - $24) * Mathf_Clamp01($19)))) : $23), $f($23 + $f($f($26 - $23) * Mathf_Clamp01($20)))), ((($12 > 0.8999999761581421) && ($27 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($12 + $f($f($27 - 0.5) * 0.6000000238418579)))), (($11 >= 0.04500000178813934) ? $28 : ($46 = ($29 = ($9 - 1 | 0), $30 = CaveBeds_Own($29, $8), $45 = ($31 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($29, 1, 1, $8))), $32 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($29, 1, 2, $8))), $33 = $i(Math.floor($31)), $34 = $i(Math.floor($32)), $35 = $f($31 - $f($33)), $36 = $f($32 - $f($34)), $37 = Mathf_Clamp01($f($f($35 - 0.9599999785423279) / 0.03999999910593033)), $38 = Mathf_Clamp01($f($f($36 - 0.9700000286102295) / 0.029999999329447746)), $41 = ($39 = GorgeNoise_Hash($29, $33, $34, ($8 + 1 | 0)), $40 = GorgeNoise_Hash($29, ($33 + 1 | 0), $34, ($8 + 1 | 0)), $f($39 + $f($f($40 - $39) * Mathf_Clamp01($37)))), $44 = (($38 > 0) ? ($42 = GorgeNoise_Hash($29, $33, ($34 + 1 | 0), ($8 + 1 | 0)), $43 = GorgeNoise_Hash($29, ($33 + 1 | 0), ($34 + 1 | 0), ($8 + 1 | 0)), $f($42 + $f($f($43 - $42) * Mathf_Clamp01($37)))) : $41), $f($41 + $f($f($44 - $41) * Mathf_Clamp01($38)))), ((($30 > 0.8999999761581421) && ($45 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($30 + $f($f($45 - 0.5) * 0.6000000238418579)))), $f($46 + $f($f($28 - $46) * Mathf_Clamp01($f($11 / 0.04500000178813934)))))))) * half) * 0.17000000178813934) + $f($f(half * 0.07999999821186066) * ($47 = $f(x / 0.699999988079071), $48 = $f(y / 4), $49 = $f(z / 0.699999988079071), $50 = (this.net.seed + 10 | 0), $51 = $i(Math.floor($47)), $52 = $i(Math.floor($48)), $53 = $i(Math.floor($49)), $55 = ($54 = $f($47 - $f($51)), $f($f($54 * $54) * $f(3 - $f(2 * $54)))), $57 = ($56 = $f($48 - $f($52)), $f($f($56 * $56) * $f(3 - $f(2 * $56)))), $59 = ($58 = $f($49 - $f($53)), $f($f($58 * $58) * $f(3 - $f(2 * $58)))), $66 = ($62 = ($60 = GorgeNoise_Hash($51, $52, $53, $50), $61 = GorgeNoise_Hash(($51 + 1 | 0), $52, $53, $50), $f($60 + $f($f($61 - $60) * Mathf_Clamp01($55)))), $65 = ($63 = GorgeNoise_Hash($51, ($52 + 1 | 0), $53, $50), $64 = GorgeNoise_Hash(($51 + 1 | 0), ($52 + 1 | 0), $53, $50), $f($63 + $f($f($64 - $63) * Mathf_Clamp01($55)))), $f($62 + $f($f($65 - $62) * Mathf_Clamp01($57)))), $73 = ($69 = ($67 = GorgeNoise_Hash($51, $52, ($53 + 1 | 0), $50), $68 = GorgeNoise_Hash(($51 + 1 | 0), $52, ($53 + 1 | 0), $50), $f($67 + $f($f($68 - $67) * Mathf_Clamp01($55)))), $72 = ($70 = GorgeNoise_Hash($51, ($52 + 1 | 0), ($53 + 1 | 0), $50), $71 = GorgeNoise_Hash(($51 + 1 | 0), ($52 + 1 | 0), ($53 + 1 | 0), $50), $f($70 + $f($f($71 - $70) * Mathf_Clamp01($55)))), $f($69 + $f($f($72 - $69) * Mathf_Clamp01($57)))), $f($f($f($66 + $f($f($73 - $66) * Mathf_Clamp01($59))) * 2) - 1)))) + $f($f(half * 0.10000000149011612) * ($74 = $f(x / 1.600000023841858), $75 = $f(y / 1.100000023841858), $76 = $f(z / 1.600000023841858), $77 = (this.net.seed + 11 | 0), $78 = $i(Math.floor($74)), $79 = $i(Math.floor($75)), $80 = $i(Math.floor($76)), $82 = ($81 = $f($74 - $f($78)), $f($f($81 * $81) * $f(3 - $f(2 * $81)))), $84 = ($83 = $f($75 - $f($79)), $f($f($83 * $83) * $f(3 - $f(2 * $83)))), $86 = ($85 = $f($76 - $f($80)), $f($f($85 * $85) * $f(3 - $f(2 * $85)))), $93 = ($89 = ($87 = GorgeNoise_Hash($78, $79, $80, $77), $88 = GorgeNoise_Hash(($78 + 1 | 0), $79, $80, $77), $f($87 + $f($f($88 - $87) * Mathf_Clamp01($82)))), $92 = ($90 = GorgeNoise_Hash($78, ($79 + 1 | 0), $80, $77), $91 = GorgeNoise_Hash(($78 + 1 | 0), ($79 + 1 | 0), $80, $77), $f($90 + $f($f($91 - $90) * Mathf_Clamp01($82)))), $f($89 + $f($f($92 - $89) * Mathf_Clamp01($84)))), $100 = ($96 = ($94 = GorgeNoise_Hash($78, $79, ($80 + 1 | 0), $77), $95 = GorgeNoise_Hash(($78 + 1 | 0), $79, ($80 + 1 | 0), $77), $f($94 + $f($f($95 - $94) * Mathf_Clamp01($82)))), $99 = ($97 = GorgeNoise_Hash($78, ($79 + 1 | 0), ($80 + 1 | 0), $77), $98 = GorgeNoise_Hash(($78 + 1 | 0), ($79 + 1 | 0), ($80 + 1 | 0), $77), $f($97 + $f($f($98 - $97) * Mathf_Clamp01($82)))), $f($96 + $f($f($99 - $96) * Mathf_Clamp01($84)))), $f($f($f($93 + $f($f($100 - $93) * Mathf_Clamp01($86))) * 2) - 1))));
return ($105 = ($101 = $f($f($f(half - off) + flutes) - this.Ledges(x, y, z)), $102 = (-past), $104 = $f(($103 = $f(0.30000001192092896 - Math.abs($f($101 - $102))), (($103 > 0) ? $103 : 0)) / 0.30000001192092896), $f((($101 < $102) ? $101 : $102) - $f($f($f($104 * $104) * 0.30000001192092896) * 0.25))), (((-2.200000047683716) > $105) ? (-2.200000047683716) : $105));
}
}
  InStep(n, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130, $131, $132, $133, $134, $135, $136, $137, $138, $139, $140, $141, $142, $143, $144, $145, $146, $147, $148, $149, $150, $151, $152, $153, $154, $155; { let passage = $at(this.net.passages, $at(this.ofPassage, n));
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
let rough = ($5 = $f(w * 0.05999999865889549), (($5 < 0.30000001192092896) ? $5 : 0.30000001192092896));
let worn = $f($f(rough * ($6 = $f(x / 1.899999976158142), $7 = $f(y / 1.5), $8 = $f(z / 1.899999976158142), $9 = (this.net.seed + 3 | 0), $10 = $i(Math.floor($6)), $11 = $i(Math.floor($7)), $12 = $i(Math.floor($8)), $14 = ($13 = $f($6 - $f($10)), $f($f($13 * $13) * $f(3 - $f(2 * $13)))), $16 = ($15 = $f($7 - $f($11)), $f($f($15 * $15) * $f(3 - $f(2 * $15)))), $18 = ($17 = $f($8 - $f($12)), $f($f($17 * $17) * $f(3 - $f(2 * $17)))), $25 = ($21 = ($19 = GorgeNoise_Hash($10, $11, $12, $9), $20 = GorgeNoise_Hash(($10 + 1 | 0), $11, $12, $9), $f($19 + $f($f($20 - $19) * Mathf_Clamp01($14)))), $24 = ($22 = GorgeNoise_Hash($10, ($11 + 1 | 0), $12, $9), $23 = GorgeNoise_Hash(($10 + 1 | 0), ($11 + 1 | 0), $12, $9), $f($22 + $f($f($23 - $22) * Mathf_Clamp01($14)))), $f($21 + $f($f($24 - $21) * Mathf_Clamp01($16)))), $32 = ($28 = ($26 = GorgeNoise_Hash($10, $11, ($12 + 1 | 0), $9), $27 = GorgeNoise_Hash(($10 + 1 | 0), $11, ($12 + 1 | 0), $9), $f($26 + $f($f($27 - $26) * Mathf_Clamp01($14)))), $31 = ($29 = GorgeNoise_Hash($10, ($11 + 1 | 0), ($12 + 1 | 0), $9), $30 = GorgeNoise_Hash(($10 + 1 | 0), ($11 + 1 | 0), ($12 + 1 | 0), $9), $f($29 + $f($f($30 - $29) * Mathf_Clamp01($14)))), $f($28 + $f($f($31 - $28) * Mathf_Clamp01($16)))), $f($f($f($25 + $f($f($32 - $25) * Mathf_Clamp01($18))) * 2) - 1))) + $f($f(rough * 0.44999998807907104) * ($33 = $f(x / 0.6200000047683716), $34 = $f(y / 0.5), $35 = $f(z / 0.6200000047683716), $36 = (this.net.seed + 4 | 0), $37 = $i(Math.floor($33)), $38 = $i(Math.floor($34)), $39 = $i(Math.floor($35)), $41 = ($40 = $f($33 - $f($37)), $f($f($40 * $40) * $f(3 - $f(2 * $40)))), $43 = ($42 = $f($34 - $f($38)), $f($f($42 * $42) * $f(3 - $f(2 * $42)))), $45 = ($44 = $f($35 - $f($39)), $f($f($44 * $44) * $f(3 - $f(2 * $44)))), $52 = ($48 = ($46 = GorgeNoise_Hash($37, $38, $39, $36), $47 = GorgeNoise_Hash(($37 + 1 | 0), $38, $39, $36), $f($46 + $f($f($47 - $46) * Mathf_Clamp01($41)))), $51 = ($49 = GorgeNoise_Hash($37, ($38 + 1 | 0), $39, $36), $50 = GorgeNoise_Hash(($37 + 1 | 0), ($38 + 1 | 0), $39, $36), $f($49 + $f($f($50 - $49) * Mathf_Clamp01($41)))), $f($48 + $f($f($51 - $48) * Mathf_Clamp01($43)))), $59 = ($55 = ($53 = GorgeNoise_Hash($37, $38, ($39 + 1 | 0), $36), $54 = GorgeNoise_Hash(($37 + 1 | 0), $38, ($39 + 1 | 0), $36), $f($53 + $f($f($54 - $53) * Mathf_Clamp01($41)))), $58 = ($56 = GorgeNoise_Hash($37, ($38 + 1 | 0), ($39 + 1 | 0), $36), $57 = GorgeNoise_Hash(($37 + 1 | 0), ($38 + 1 | 0), ($39 + 1 | 0), $36), $f($56 + $f($f($57 - $56) * Mathf_Clamp01($41)))), $f($55 + $f($f($58 - $55) * Mathf_Clamp01($43)))), $f($f($f($52 + $f($f($59 - $52) * Mathf_Clamp01($45))) * 2) - 1))));
let under = $f($f(0.05000000074505806 * ($60 = $f(x / 0.8999999761581421), $61 = $f(z / 0.8999999761581421), $62 = (this.net.seed + 5 | 0), $63 = $i(Math.floor($60)), $64 = $i(Math.floor(2)), $65 = $i(Math.floor($61)), $67 = ($66 = $f($60 - $f($63)), $f($f($66 * $66) * $f(3 - $f(2 * $66)))), $69 = ($68 = $f(2 - $f($64)), $f($f($68 * $68) * $f(3 - $f(2 * $68)))), $71 = ($70 = $f($61 - $f($65)), $f($f($70 * $70) * $f(3 - $f(2 * $70)))), $78 = ($74 = ($72 = GorgeNoise_Hash($63, $64, $65, $62), $73 = GorgeNoise_Hash(($63 + 1 | 0), $64, $65, $62), $f($72 + $f($f($73 - $72) * Mathf_Clamp01($67)))), $77 = ($75 = GorgeNoise_Hash($63, ($64 + 1 | 0), $65, $62), $76 = GorgeNoise_Hash(($63 + 1 | 0), ($64 + 1 | 0), $65, $62), $f($75 + $f($f($76 - $75) * Mathf_Clamp01($67)))), $f($74 + $f($f($77 - $74) * Mathf_Clamp01($69)))), $85 = ($81 = ($79 = GorgeNoise_Hash($63, $64, ($65 + 1 | 0), $62), $80 = GorgeNoise_Hash(($63 + 1 | 0), $64, ($65 + 1 | 0), $62), $f($79 + $f($f($80 - $79) * Mathf_Clamp01($67)))), $84 = ($82 = GorgeNoise_Hash($63, ($64 + 1 | 0), ($65 + 1 | 0), $62), $83 = GorgeNoise_Hash(($63 + 1 | 0), ($64 + 1 | 0), ($65 + 1 | 0), $62), $f($82 + $f($f($83 - $82) * Mathf_Clamp01($67)))), $f($81 + $f($f($84 - $81) * Mathf_Clamp01($69)))), $f($f($f($78 + $f($f($85 - $78) * Mathf_Clamp01($71))) * 2) - 1))) + $f(0.019999999552965164 * ($86 = $f(x / 0.30000001192092896), $87 = $f(z / 0.30000001192092896), $88 = (this.net.seed + 6 | 0), $89 = $i(Math.floor($86)), $90 = $i(Math.floor(5)), $91 = $i(Math.floor($87)), $93 = ($92 = $f($86 - $f($89)), $f($f($92 * $92) * $f(3 - $f(2 * $92)))), $95 = ($94 = $f(5 - $f($90)), $f($f($94 * $94) * $f(3 - $f(2 * $94)))), $97 = ($96 = $f($87 - $f($91)), $f($f($96 * $96) * $f(3 - $f(2 * $96)))), $104 = ($100 = ($98 = GorgeNoise_Hash($89, $90, $91, $88), $99 = GorgeNoise_Hash(($89 + 1 | 0), $90, $91, $88), $f($98 + $f($f($99 - $98) * Mathf_Clamp01($93)))), $103 = ($101 = GorgeNoise_Hash($89, ($90 + 1 | 0), $91, $88), $102 = GorgeNoise_Hash(($89 + 1 | 0), ($90 + 1 | 0), $91, $88), $f($101 + $f($f($102 - $101) * Mathf_Clamp01($93)))), $f($100 + $f($f($103 - $100) * Mathf_Clamp01($95)))), $111 = ($107 = ($105 = GorgeNoise_Hash($89, $90, ($91 + 1 | 0), $88), $106 = GorgeNoise_Hash(($89 + 1 | 0), $90, ($91 + 1 | 0), $88), $f($105 + $f($f($106 - $105) * Mathf_Clamp01($93)))), $110 = ($108 = GorgeNoise_Hash($89, ($90 + 1 | 0), ($91 + 1 | 0), $88), $109 = GorgeNoise_Hash(($89 + 1 | 0), ($90 + 1 | 0), ($91 + 1 | 0), $88), $f($108 + $f($f($109 - $108) * Mathf_Clamp01($93)))), $f($107 + $f($f($110 - $107) * Mathf_Clamp01($95)))), $f($f($f($104 + $f($f($111 - $104) * Mathf_Clamp01($97))) * 2) - 1))));
let beds = $f(($112 = this.net.seed, $113 = CaveBeds_At(y, $112), $114 = $f($f($f($113) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash($113, 3, 7, $112) * 2) - 1))) * 0.4399999976158142), $115 = $f(y - $114), $132 = ($116 = CaveBeds_Own($113, $112), $131 = ($117 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($113, 1, 1, $112))), $118 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($113, 1, 2, $112))), $119 = $i(Math.floor($117)), $120 = $i(Math.floor($118)), $121 = $f($117 - $f($119)), $122 = $f($118 - $f($120)), $123 = Mathf_Clamp01($f($f($121 - 0.9599999785423279) / 0.03999999910593033)), $124 = Mathf_Clamp01($f($f($122 - 0.9700000286102295) / 0.029999999329447746)), $127 = ($125 = GorgeNoise_Hash($113, $119, $120, ($112 + 1 | 0)), $126 = GorgeNoise_Hash($113, ($119 + 1 | 0), $120, ($112 + 1 | 0)), $f($125 + $f($f($126 - $125) * Mathf_Clamp01($123)))), $130 = (($124 > 0) ? ($128 = GorgeNoise_Hash($113, $119, ($120 + 1 | 0), ($112 + 1 | 0)), $129 = GorgeNoise_Hash($113, ($119 + 1 | 0), ($120 + 1 | 0), ($112 + 1 | 0)), $f($128 + $f($f($129 - $128) * Mathf_Clamp01($123)))) : $127), $f($127 + $f($f($130 - $127) * Mathf_Clamp01($124)))), ((($116 > 0.8999999761581421) && ($131 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($116 + $f($f($131 - 0.5) * 0.6000000238418579)))), (($115 >= 0.04500000178813934) ? $132 : ($150 = ($133 = ($113 - 1 | 0), $134 = CaveBeds_Own($133, $112), $149 = ($135 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($133, 1, 1, $112))), $136 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($133, 1, 2, $112))), $137 = $i(Math.floor($135)), $138 = $i(Math.floor($136)), $139 = $f($135 - $f($137)), $140 = $f($136 - $f($138)), $141 = Mathf_Clamp01($f($f($139 - 0.9599999785423279) / 0.03999999910593033)), $142 = Mathf_Clamp01($f($f($140 - 0.9700000286102295) / 0.029999999329447746)), $145 = ($143 = GorgeNoise_Hash($133, $137, $138, ($112 + 1 | 0)), $144 = GorgeNoise_Hash($133, ($137 + 1 | 0), $138, ($112 + 1 | 0)), $f($143 + $f($f($144 - $143) * Mathf_Clamp01($141)))), $148 = (($142 > 0) ? ($146 = GorgeNoise_Hash($133, $137, ($138 + 1 | 0), ($112 + 1 | 0)), $147 = GorgeNoise_Hash($133, ($137 + 1 | 0), ($138 + 1 | 0), ($112 + 1 | 0)), $f($146 + $f($f($147 - $146) * Mathf_Clamp01($141)))) : $145), $f($145 + $f($f($148 - $145) * Mathf_Clamp01($142)))), ((($134 > 0.8999999761581421) && ($149 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($134 + $f($f($149 - 0.5) * 0.6000000238418579)))), $f($150 + $f($f($132 - $150) * Mathf_Clamp01($f($115 / 0.04500000178813934))))))) * ($151 = $f(w * PassageRock_StandsOut(passage.kind)), (($151 < 0.30000001192092896) ? $151 : 0.30000001192092896)));
if ((h < 1.9500000476837158)) { (beds = ($153 = ($152 = $f(half - 0.5299999713897705), (($152 > 0) ? $152 : 0)), ((beds < $153) ? beds : $153)));
}if (((passage.kind === 0) && (high < 2.1500000953674316))) { (beds = ($154 = $f(beds * 0.6000000238418579), (($154 < 0) ? $154 : 0)));
}return ($155 = this.Worn(passage.kind, side, h, half, high, x, y, z, $f(worn - beds), under), (((-2.200000047683716) > $155) ? (-2.200000047683716) : $155));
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
  Ledges(x, y, z) { let $1, $2; { for (let h of this.net.holds) { { if (((h.rope || (y < $f(h.from.y - 1))) || (y > $f(h.to.y + 0.10000000149011612)))) { continue;
}let t = $f($f(y - h.from.y) / $f(h.to.y - h.from.y));
let dx = $f(x - ($1 = h.from.x, $f($1 + $f($f(h.to.x - $1) * t))));
let dz = $f(z - ($2 = h.from.z, $f($2 + $f($f(h.to.z - $2) * t))));
let u = $f($f(dx * h.outward.z) - $f(dz * h.outward.x));
let out_ = $f($f(dx * h.outward.x) + $f(dz * h.outward.z));
if (((((u < (-0.6200000047683716)) || (u > 0.6200000047683716)) || (out_ < (-0.6000000238418579))) || (out_ > 0.6000000238418579))) { continue;
}let column = $i(Math.floor($f(u / 0.23000000417232513)));
let up = $f($f($f(y / 0.36000001430511475) + $f(0.5 * $f((column & 1)))) + $f(0.23999999463558197 * GorgeNoise_Hash(column, 2, 3, (this.net.seed + 21 | 0))));
let row = $i(Math.floor(up));
let luck = GorgeNoise_Hash(column, row, 5, (this.net.seed + 22 | 0));
let on = $f(up - $f(row));
let under = $f(0.3499999940395355 + $f(0.3499999940395355 * GorgeNoise_Hash(column, row, 6, (this.net.seed + 22 | 0))));
if (((luck < 0.1599999964237213) || (on < under))) { return 0;
}return $f($f($f(0.07999999821186066 + $f(0.10000000149011612 * luck)) * Mathf_Clamp01($f($f(on - under) / 0.2199999988079071))) * Mathf_Clamp01($f($f(1 - on) / 0.07999999821186066)));
}
}
return 0;
}
}
  Lists() { { let all = $made(Math.imul(this.wide, this.deep), () => null);
{ let i = 0;
for (; (i < all.length); (i = (i + 1 | 0))) { $put(all, i, []);
}}
return all;
}
}
  OffStone(stone, x, y, z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94; { let dx = $f(x - stone.at.x);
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
let qx = $f(Math.abs(lx) - stone.half.x);
let qy = $f(Math.abs(ly) - stone.half.y);
let qz = $f(Math.abs(lz) - stone.half.z);
let ox = ((qx > 0) ? qx : 0);
let oy = ((qy > 0) ? qy : 0);
let oz = ((qz > 0) ? qz : 0);
let box = $f($f(Math.sqrt($f($f($f(ox * ox) + $f(oy * oy)) + $f(oz * oz)))) + ($61 = ($60 = ((qy > qz) ? qy : qz), ((qx > $60) ? qx : $60)), (($61 < 0) ? $61 : 0)));
if ((box > 0.6000000238418579)) { return box;
}let salt = ($i(Math.floor($f(stone.at.x * 7))) + Math.imul($i(Math.floor($f(stone.at.z * 13))), 31) | 0);
let least = ($62 = stone.half.x, $65 = ($63 = stone.half.y, $64 = stone.half.z, (($63 < $64) ? $63 : $64)), (($62 < $65) ? $62 : $65));
{ let cut = 0;
for (; (cut < 5); (cut = (cut + 1 | 0))) { let nx = $f($f(GorgeNoise_Hash(salt, cut, 1, 77) * 2) - 1);
let ny = $f($f(GorgeNoise_Hash(salt, cut, 2, 77) * 1.399999976158142) - 0.4000000059604645);
let nz = $f($f(GorgeNoise_Hash(salt, cut, 3, 77) * 2) - 1);
let m = $f($f(Math.sqrt($f($f($f(nx * nx) + $f(ny * ny)) + $f(nz * nz)))) + 9.999999747378752E-05);
let reach = $f($f($f($f(Math.abs(nx) * stone.half.x) + $f(Math.abs(ny) * stone.half.y)) + $f(Math.abs(nz) * stone.half.z)) / m);
(box = ($66 = $f($f($f($f($f(lx * nx) + $f(ly * ny)) + $f(lz * nz)) / m) - $f(reach * $f(0.6200000047683716 + $f(0.2199999988079071 * GorgeNoise_Hash(salt, cut, 4, 77))))), ((box > $66) ? box : $66)));
}
}
return $f(box + $f(($67 = $f(least * 0.11999999731779099), ((0.05000000074505806 < $67) ? 0.05000000074505806 : $67)) * ($68 = $f(x / 0.5), $69 = $f(y / 0.30000001192092896), $70 = $f(z / 0.5), $71 = (this.net.seed + 20 | 0), $72 = $i(Math.floor($68)), $73 = $i(Math.floor($69)), $74 = $i(Math.floor($70)), $76 = ($75 = $f($68 - $f($72)), $f($f($75 * $75) * $f(3 - $f(2 * $75)))), $78 = ($77 = $f($69 - $f($73)), $f($f($77 * $77) * $f(3 - $f(2 * $77)))), $80 = ($79 = $f($70 - $f($74)), $f($f($79 * $79) * $f(3 - $f(2 * $79)))), $87 = ($83 = ($81 = GorgeNoise_Hash($72, $73, $74, $71), $82 = GorgeNoise_Hash(($72 + 1 | 0), $73, $74, $71), $f($81 + $f($f($82 - $81) * Mathf_Clamp01($76)))), $86 = ($84 = GorgeNoise_Hash($72, ($73 + 1 | 0), $74, $71), $85 = GorgeNoise_Hash(($72 + 1 | 0), ($73 + 1 | 0), $74, $71), $f($84 + $f($f($85 - $84) * Mathf_Clamp01($76)))), $f($83 + $f($f($86 - $83) * Mathf_Clamp01($78)))), $94 = ($90 = ($88 = GorgeNoise_Hash($72, $73, ($74 + 1 | 0), $71), $89 = GorgeNoise_Hash(($72 + 1 | 0), $73, ($74 + 1 | 0), $71), $f($88 + $f($f($89 - $88) * Mathf_Clamp01($76)))), $93 = ($91 = GorgeNoise_Hash($72, ($73 + 1 | 0), ($74 + 1 | 0), $71), $92 = GorgeNoise_Hash(($72 + 1 | 0), ($73 + 1 | 0), ($74 + 1 | 0), $71), $f($91 + $f($f($92 - $91) * Mathf_Clamp01($76)))), $f($90 + $f($f($93 - $90) * Mathf_Clamp01($78)))), $f($f($f($87 + $f($f($94 - $87) * Mathf_Clamp01($80))) * 2) - 1))));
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
if ((passage.rill <= 0)) { return (-999);
}(this.Along(n, x, z, ($1 = { v: null }), ($2 = { v: null })), (on = $1.v));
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
if ((kind === 3)) { return ($8 = ($4 = $f($f(half - Math.abs(side)) + worn), $5 = ((high < 0.30000001192092896) ? high : 0.30000001192092896), $7 = $f(($6 = $f($5 - Math.abs($f($4 - floor))), (($6 > 0) ? $6 : 0)) / $5), $f((($4 < floor) ? $4 : floor) - $f($f($f($7 * $7) * $5) * 0.25))), $9 = $f($f(high - h) + $f(worn * 0.20000000298023224)), $10 = ((high < 0.30000001192092896) ? high : 0.30000001192092896), $12 = $f(($11 = $f($10 - Math.abs($f($8 - $9))), (($11 > 0) ? $11 : 0)) / $10), $f((($8 < $9) ? $8 : $9) - $f($f($f($12 * $12) * $10) * 0.25)));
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
let slot = $f($f($f(half - Math.abs($f(side + sway))) + worn) + $f($f(ledge * 0.5) * Mathf_Clamp01($f($f(h - 0.8999999761581421) * 0.800000011920929))));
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
(asks.left = (asks.right = ((this.body.holds != null) || (Math.abs(off) < 0.6000000238418579))));
(asks.yaw = this.yaw);
(asks.pitch = this.pitch);
(asks.ahead = ((up > 0) ? ((this.pitch > (-0.30000001192092896)) ? 1 : 0) : ((this.pitch < (-0.5)) ? 1 : 0)));
$8 = ((up > 0) ? hold.over.$copy() : hold.under.$copy());
let to$x = $8.x, to$y = $8.y, to$z = $8.z;
if (((this.body.holds == null) && (Math.abs($f(this.body.at.y - to$y)) < 0.800000011920929))) { (asks.left = (asks.right = (this.came = false)));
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
  get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
class WornPassage {
  constructor() { this.draught = 0; this.kind = 0; this.name = null; this.points = null; this.right = false; this.rill = 0; }
}
function CaveBeds_At(y, seed) { let $1; { let bed = $i(Math.floor($f(y / 0.4399999976158142)));
if ((y < $f($f($f(bed) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash(bed, 3, 7, seed) * 2) - 1))) * 0.4399999976158142))) { return (bed - 1 | 0);
}return ((y >= ($1 = (bed + 1 | 0), $f($f($f($1) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash($1, 3, 7, seed) * 2) - 1))) * 0.4399999976158142))) ? (bed + 1 | 0) : bed);
}
}
function CaveBeds_Joined(bed, x, z, seed) { let $1, $2, $3, $4; { let u = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash(bed, 1, 1, seed)));
let v = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash(bed, 1, 2, seed)));
let i = $i(Math.floor(u));
let j = $i(Math.floor(v));
let du = $f(u - $f(i));
let dv = $f(v - $f(j));
let a = Mathf_Clamp01($f($f(du - 0.9599999785423279) / 0.03999999910593033));
let b = Mathf_Clamp01($f($f(dv - 0.9700000286102295) / 0.029999999329447746));
let near = ($1 = GorgeNoise_Hash(bed, i, j, (seed + 1 | 0)), $2 = GorgeNoise_Hash(bed, (i + 1 | 0), j, (seed + 1 | 0)), $f($1 + $f($f($2 - $1) * Mathf_Clamp01(a))));
let next = ((b > 0) ? ($3 = GorgeNoise_Hash(bed, i, (j + 1 | 0), (seed + 1 | 0)), $4 = GorgeNoise_Hash(bed, (i + 1 | 0), (j + 1 | 0), (seed + 1 | 0)), $f($3 + $f($f($4 - $3) * Mathf_Clamp01(a)))) : near);
return $f(near + $f($f(next - near) * Mathf_Clamp01(b)));
}
}
function CaveBeds_Out(x, y, z, seed) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34; { let bed = CaveBeds_At(y, seed);
let under = $f($f($f(bed) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash(bed, 3, 7, seed) * 2) - 1))) * 0.4399999976158142);
let up = $f(y - under);
let mine = ($1 = CaveBeds_Own(bed, seed), $16 = ($2 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash(bed, 1, 1, seed))), $3 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash(bed, 1, 2, seed))), $4 = $i(Math.floor($2)), $5 = $i(Math.floor($3)), $6 = $f($2 - $f($4)), $7 = $f($3 - $f($5)), $8 = Mathf_Clamp01($f($f($6 - 0.9599999785423279) / 0.03999999910593033)), $9 = Mathf_Clamp01($f($f($7 - 0.9700000286102295) / 0.029999999329447746)), $12 = ($10 = GorgeNoise_Hash(bed, $4, $5, (seed + 1 | 0)), $11 = GorgeNoise_Hash(bed, ($4 + 1 | 0), $5, (seed + 1 | 0)), $f($10 + $f($f($11 - $10) * Mathf_Clamp01($8)))), $15 = (($9 > 0) ? ($13 = GorgeNoise_Hash(bed, $4, ($5 + 1 | 0), (seed + 1 | 0)), $14 = GorgeNoise_Hash(bed, ($4 + 1 | 0), ($5 + 1 | 0), (seed + 1 | 0)), $f($13 + $f($f($14 - $13) * Mathf_Clamp01($8)))) : $12), $f($12 + $f($f($15 - $12) * Mathf_Clamp01($9)))), ((($1 > 0.8999999761581421) && ($16 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($1 + $f($f($16 - 0.5) * 0.6000000238418579))));
return ((up >= 0.04500000178813934) ? mine : ($34 = ($17 = (bed - 1 | 0), $18 = CaveBeds_Own($17, seed), $33 = ($19 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash($17, 1, 1, seed))), $20 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash($17, 1, 2, seed))), $21 = $i(Math.floor($19)), $22 = $i(Math.floor($20)), $23 = $f($19 - $f($21)), $24 = $f($20 - $f($22)), $25 = Mathf_Clamp01($f($f($23 - 0.9599999785423279) / 0.03999999910593033)), $26 = Mathf_Clamp01($f($f($24 - 0.9700000286102295) / 0.029999999329447746)), $29 = ($27 = GorgeNoise_Hash($17, $21, $22, (seed + 1 | 0)), $28 = GorgeNoise_Hash($17, ($21 + 1 | 0), $22, (seed + 1 | 0)), $f($27 + $f($f($28 - $27) * Mathf_Clamp01($25)))), $32 = (($26 > 0) ? ($30 = GorgeNoise_Hash($17, $21, ($22 + 1 | 0), (seed + 1 | 0)), $31 = GorgeNoise_Hash($17, ($21 + 1 | 0), ($22 + 1 | 0), (seed + 1 | 0)), $f($30 + $f($f($31 - $30) * Mathf_Clamp01($25)))) : $29), $f($29 + $f($f($32 - $29) * Mathf_Clamp01($26)))), ((($18 > 0.8999999761581421) && ($33 < 0.30000001192092896)) ? (-0.3499999940395355) : $f($18 + $f($f($33 - 0.5) * 0.6000000238418579)))), $f($34 + $f($f(mine - $34) * Mathf_Clamp01($f(up / 0.04500000178813934))))));
}
}
function CaveBeds_Own(bed, seed) { { let luck = GorgeNoise_Hash(bed, 5, 1, seed);
if ((luck > 0.7799999713897705)) { return 1;
}return ((luck < 0.36000001430511475) ? $f((-0.8500000238418579) + luck) : $f($f(luck - 0.550000011920929) * 0.8999999761581421));
}
}
function CaveBeds_Under(bed, seed) { { return $f($f($f(bed) + $f(0.3400000035762787 * $f($f(GorgeNoise_Hash(bed, 3, 7, seed) * 2) - 1))) * 0.4399999976158142);
}
}
function CaveBeds_Whole(bed, x, z, seed) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { let own = CaveBeds_Own(bed, seed);
let broken = ($1 = $f($f($f($f(x * 0.8299999833106995) + $f(z * 0.5569999814033508)) / 1.4500000476837158) + $f(3 * GorgeNoise_Hash(bed, 1, 1, seed))), $2 = $f($f($f($f(z * 0.8299999833106995) - $f(x * 0.5569999814033508)) / 1.899999976158142) + $f(3 * GorgeNoise_Hash(bed, 1, 2, seed))), $3 = $i(Math.floor($1)), $4 = $i(Math.floor($2)), $5 = $f($1 - $f($3)), $6 = $f($2 - $f($4)), $7 = Mathf_Clamp01($f($f($5 - 0.9599999785423279) / 0.03999999910593033)), $8 = Mathf_Clamp01($f($f($6 - 0.9700000286102295) / 0.029999999329447746)), $11 = ($9 = GorgeNoise_Hash(bed, $3, $4, (seed + 1 | 0)), $10 = GorgeNoise_Hash(bed, ($3 + 1 | 0), $4, (seed + 1 | 0)), $f($9 + $f($f($10 - $9) * Mathf_Clamp01($7)))), $14 = (($8 > 0) ? ($12 = GorgeNoise_Hash(bed, $3, ($4 + 1 | 0), (seed + 1 | 0)), $13 = GorgeNoise_Hash(bed, ($3 + 1 | 0), ($4 + 1 | 0), (seed + 1 | 0)), $f($12 + $f($f($13 - $12) * Mathf_Clamp01($7)))) : $11), $f($11 + $f($f($14 - $11) * Mathf_Clamp01($8))));
return (((own > 0.8999999761581421) && (broken < 0.30000001192092896)) ? (-0.3499999940395355) : $f(own + $f($f(broken - 0.5) * 0.6000000238418579)));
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
for (; (i < 190); (i = (i + 1 | 0))) { let a = GorgeNoise_Hash(i, 1, 0, 354);
let b = GorgeNoise_Hash(i, 2, 0, 354);
let size = $f(0.2199999988079071 + $f($f($f(1.7000000476837158 * GorgeNoise_Hash(i, 3, 0, 354)) * GorgeNoise_Hash(i, 4, 0, 354)) * GorgeNoise_Hash(i, 7, 0, 354)));
let x = $f(150 + $f(a * 56));
let z = $f(50 + $f(b * 44));
if ((((Math.abs($f(z - $f(65 + $f($f(79 - 65) * Mathf_Clamp01($f($f(x - 150) / 58)))))) < $f(2.5999999046325684 + size)) || ((x < 153) && (Math.abs($f(z - 65)) < 14))) || (((x > 158) && (x < 169)) && (z > 85)))) { continue;
}HollowWayIn_Block(net, x, $f($f($f(black.at.y + $f($f(x - black.at.x) * black.fallX)) + $f($f(z - black.at.z) * black.fallZ)) + $f(size * 0.25)), z, $f(size * 1.2999999523162842), $f(size * 0.699999988079071), size, $f($f(GorgeNoise_Hash(i, 5, 0, 354) * 3) - 1.5), $f($f(GorgeNoise_Hash(i, 6, 0, 354) * 0.699999988079071) - 0.3499999940395355));
}
}
HollowWayIn_Drip(net, 3, 171, 0.800000011920929, 80.5, 1.5, 24);
HollowWayIn_Drip(net, 1, 173.39999389648438, 1.2999999523162842, 82, 0.800000011920929, 3.4000000953674316);
HollowWayIn_Drip(net, 1, 168.60000610351562, 1.2999999523162842, 78.5999984741211, 0.5, 1.5);
HollowWayIn_Drip(net, 1, 186, 1.2000000476837158, 63, 0.8999999761581421, 4.400000095367432);
HollowWayIn_Drip(net, 1, 188, 1.2000000476837158, 61.400001525878906, 0.550000011920929, 2);
HollowWayIn_Block(net, 162, 1.100000023841858, 91.30000305175781, 1.7999999523162842, 1, 1.100000023841858, 0.30000001192092896, 0.11999999731779099);
net.Add("a blind hole", 0, false, 0, 0, [HollowWayIn_P(151.5, 1.75, 59.5, 3.4000000953674316, 2.799999952316284), HollowWayIn_P(147.5, 1.7999999523162842, 57.20000076293945, 2.5999999046325684, 2.200000047683716), HollowWayIn_P(144.5, 2, 54, 2, 1.7999999523162842), HollowWayIn_P(143, 2.5, 51, 1.399999976158142, 1.100000023841858)]);
net.Add("another blind hole", 0, false, 0, 0, [HollowWayIn_P(152, 1.75, 71.5, 3.799999952316284, 3), HollowWayIn_P(147.5, 1.7999999523162842, 73, 2.700000047683716, 2.200000047683716), HollowWayIn_P(143.5, 1.899999976158142, 76.5, 2.0999999046325684, 1.899999976158142), HollowWayIn_P(142, 2.299999952316284, 80, 1.2999999523162842, 1.2000000476837158)]);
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
HollowWayIn_Mark(net, 5, 263.20001220703125, 3.5, 118.19999694824219);
HollowWayIn_Mark(net, 2, 272.6000061035156, 5.300000190734863, 116.19999694824219);
HollowWayIn_Mark(net, 5, 203, 6.400000095367432, 117);
HollowWayIn_Mark(net, 1, 214.60000610351562, 1.0499999523162842, 80);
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
HollowWayIn_Wedged(net, "the canyon", 9, 3.299999952316284, 0.3499999940395355);
HollowWayIn_Wedged(net, "the canyon", 14, 2.9000000953674316, 0.5);
HollowWayIn_Wedged(net, "the canyon", 27, 2.700000047683716, 0.30000001192092896);
HollowWayIn_Wedged(net, "the canyon", 41, 2.5, 0.41999998688697815);
HollowWayIn_Wedged(net, "the canyon", 52, 2.3499999046325684, 0.2800000011920929);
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
HollowWayIn_Block(net, 252.6199951171875, 4.599999904632568, 55.150001525878906, 0.07000000029802322, 1.7000000476837158, 0.3400000035762787, 0.5, 0.05999999865889549);
HollowWayIn_Block(net, 253.75, 6.199999809265137, 54.95000076293945, 0.30000001192092896, 0.07000000029802322, 0.25999999046325684, 0.20000000298023224, 0.11999999731779099);
HollowWayIn_Block(net, 252.5500030517578, 7.300000190734863, 56.099998474121094, 0.3400000035762787, 0.05999999865889549, 0.23999999463558197, (-0.30000001192092896), (-0.10000000149011612));
HollowWayIn_Block(net, 254.5500030517578, 11.600000381469727, 58.75, 0.05999999865889549, 1.5, 0.30000001192092896, (-0.6000000238418579), 0.05000000074505806);
HollowWayIn_Block(net, 254.5, 10.100000381469727, 57.5, 0.2800000011920929, 0.07000000029802322, 0.25999999046325684, 0.699999988079071, 0.10000000149011612);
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
function HollowWayIn_Wedged(net, name, step, up, half) { let $1, $2, $3, $4; { let points = net.Named(name).points;
let p = $at(points, ($1 = (points.length - 2 | 0), ((step < $1) ? step : $1)));
$3 = $at(points, (($2 = (points.length - 2 | 0), ((step < $2) ? step : $2)) + 1 | 0)).at, $4 = p.at;
let way$x = $f($3.x - $4.x), way$y = $f($3.y - $4.y), way$z = $f($3.z - $4.z);
HollowWayIn_Block(net, p.at.x, $f(p.at.y + up), p.at.z, $f($f(p.wide * 0.5) + 0.5), $f(half * 0.6000000238418579), half, (($f(way$x * way$x) > $f(way$z * way$z)) ? 1.399999976158142 : 0.20000000298023224), 0.18000000715255737);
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
net.Add("the long way", 1, false, 0, 0, [HollowWayIn_P(229, 2, 104, 1.899999976158142, 3), HollowWayIn_P(238, 2.299999952316284, 108.5, 1.600000023841858, 3), HollowWayIn_P(247, 2.200000047683716, 103, 1.5, 3.4000000953674316), HollowWayIn_P(256, 2.799999952316284, 108, 1.399999976158142, 3), HollowWayIn_P(262, 3.4000000953674316, 117, 1.899999976158142, 3.200000047683716), HollowWayIn_P(254, 4.199999809265137, 126, 1.5, 3), HollowWayIn_P(262, 4.800000190734863, 135, 1.399999976158142, 2.799999952316284), HollowWayIn_P(274, 5, 129, 1.5, 3.200000047683716), HollowWayIn_P(273, 5.199999809265137, 117, 1.899999976158142, 3.200000047683716), HollowWayIn_P(282, 5.400000095367432, 107, 1.399999976158142, 3), HollowWayIn_P(275, 5.199999809265137, 96, 1.2999999523162842, 2.799999952316284), HollowWayIn_P(263, 4.900000095367432, 92, 1.5, 3), HollowWayIn_P(251, 4.300000190734863, 95, 1.399999976158142, 2.5999999046325684), HollowWayIn_P(241, 3.5, 90, 1.5, 2.4000000953674316), HollowWayIn_P(231, 2.4000000953674316, 88, 1.7000000476837158, 2.4000000953674316), HollowWayIn_P(224.5, 1.399999976158142, 83.5, 1.7000000476837158, 2.0999999046325684), HollowWayIn_P(218.5, 1.100000023841858, 83.5999984741211, 1.7999999523162842, 2)]);
net.Add("the ring", 1, false, 0, 0, [HollowWayIn_P(262, 3.4000000953674316, 117, 1.899999976158142, 3.200000047683716), HollowWayIn_P(266, 4, 119.5, 1.399999976158142, 2.799999952316284), HollowWayIn_P(270, 4.699999809265137, 119, 1.399999976158142, 2.799999952316284), HollowWayIn_P(273, 5.199999809265137, 117, 1.899999976158142, 3.200000047683716)]);
HollowWayIn_Wedged(net, "the long way", 22, 2.4000000953674316, 0.30000001192092896);
HollowWayIn_Wedged(net, "the long way", 74, 2.299999952316284, 0.4000000059604645);
HollowWayIn_Wedged(net, "the long way", 98, 2.200000047683716, 0.30000001192092896);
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
function PassageNet_Smoothed(given) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41; { let all = ($1 = [], $1.push($at(given, 0)), $1);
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
all.push(new PassagePoint().$new(at$x, ($39 = b.at.y, $f($39 + $f($f(c.at.y - $39) * Mathf_Clamp01(t)))), at$z, ($40 = b.wide, $f($40 + $f($f(c.wide - $40) * Mathf_Clamp01(t)))), ($41 = b.high, $f($41 + $f($f(c.high - $41) * Mathf_Clamp01(t))))));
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
function PassageRock_StandsOut(kind) { let $1; { return ($1 = kind, $1 === 0 ? 0.04500000178813934 : $1 === 3 ? 0.05999999865889549 : $1 === 4 ? 0.07000000029802322 : $1 === 5 ? 0.17000000178813934 : true ? 0.15000000596046448 : $throw('SwitchExpressionException'));
}
}
function PassageWalker_Flat(a, b) { return PassageWalker_Flat$(a.x, a.y, a.z, b.x, b.y, b.z); }
function PassageWalker_Flat$(a$x, a$y, a$z, b$x, b$y, b$z) { { return $f(Math.sqrt($f($f($f(a$x - b$x) * $f(a$x - b$x)) + $f($f(a$z - b$z) * $f(a$z - b$z)))));
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
}
}
function Mathf_Abs_Int32(value) { { return Math.abs(value);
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
function Mathf_Floor(f) { { return $f(Math.floor(f));
}
}
function Mathf_FloorToInt(f) { { return $i(Math.floor(f));
}
}
function Mathf_Lerp(a, b, t) { { return $f(a + $f($f(b - a) * Mathf_Clamp01(t)));
}
}
function Mathf_LerpUnclamped(a, b, t) { { return $f(a + $f($f(b - a) * t));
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
let HollowWayIn_RightWay = ["sea cave", "the dive", "the shore", "the canyon", "the squeeze", "the crawl", "the pit", "under the pit", "the rill", "the low arch", "the chimney", "the upper chimney", "the breathing crack", "the glow"];
export const PassageBody$ = { make: (...a) => new PassageBody().$new(...a), fresh: () => new PassageBody() };
export const BodyAsks$ = { fresh: () => new BodyAsks() };
export const PassageRock$ = { make: (...a) => new PassageRock().$new(...a), fresh: () => new PassageRock() };
export const PassageWalker$ = { make: (...a) => new PassageWalker().$new(...a), fresh: () => new PassageWalker() };
export const HollowWayIn$ = { get RightWay() { return HollowWayIn_RightWay; }, Make: HollowWayIn_Make };
export const CaveHall$ = { fresh: () => new CaveHall() };
export const CaveHold$ = { fresh: () => new CaveHold() };
export const CaveMarked$ = { fresh: () => new CaveMarked() };
export const CavePool$ = { fresh: () => new CavePool() };
export const CaveStone$ = { fresh: () => new CaveStone() };
export const PassageNet$ = { StepLong: 1, make: (...a) => new PassageNet().$new(...a), fresh: () => new PassageNet() };
export const PassagePoint$ = { make: (...a) => new PassagePoint().$new(...a), fresh: () => new PassagePoint() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), get up() { return Vector3_get_up(); }, get zero() { return Vector3_get_zero(); }, Lerp: Vector3_Lerp, Distance: Vector3_Distance, Dot: Vector3_Dot, fresh: () => new Vector3() };
export const WornPassage$ = { fresh: () => new WornPassage() };
export const $classes = { BodyAsks, CaveHall, CaveHold, CaveMarked, CavePool, CaveStone, PassageBody, PassageNet, PassagePoint, PassageRock, PassageWalker, Vector3, WornPassage };
