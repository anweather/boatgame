// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
const $round=(v)=>{const r=Math.round(v);return Math.abs(v % 1)===0.5&&r % 2 !==0?r - 1:r;};
const $at=(a,i)=>(i>=0&&i<a.length?a[i]:$throw('ArgumentOutOfRangeException'));
const $put=(a,i,v)=>(i>=0&&i<a.length?(a[i]=v):$throw('ArgumentOutOfRangeException'));
const $made=(n,one)=>{const a=new Array(n);for(let i=0;i<n;i++)a[i]=one();return a;};
const $copy=(o)=>(Array.isArray(o)?o.slice():o?.$copy?o.$copy():o);
const $char=String.fromCharCode;
const $chars=(s)=>{const a=new Array(s.length);for(let i=0;i<s.length;i++)a[i]=s.charCodeAt(i);return a;};
const $text=(a)=>{let s='';for(const c of a)s +=String.fromCharCode(c);return s;};
const $code=(s,i)=>(i>=0&&i<s.length?s.charCodeAt(i):$throw('IndexOutOfRangeException'));
const $letter=(c)=>(c<128?(c>=65&&c<=90)||(c>=97&&c<=122):/\p{L}/u.test(String.fromCharCode(c)));
const $lowerOne=(c)=>{const l=String.fromCharCode(c).toLowerCase();return l.length===1?l.charCodeAt(0):c;};
const $lower=(s)=>(/^[\0-\x7f]*$/.test(s)?s.toLowerCase():$text($chars(s).map($lowerOne)));
const $removeAt=(a,i)=>{if(!(i>=0&&i<a.length))$throw('ArgumentOutOfRangeException');a.splice(i,1);};
const $l=(v)=>BigInt.asIntN(64,v);
const $dl=(v)=>(v>=-9223372036854775808&&v<9223372036854775808?BigInt(Math.trunc(v)):-9223372036854775808n);
const $lf=(v)=>$f(Number(v>-9007199254740992n&&v<9007199254740992n?v:((v>>11n)|(v&2047n?1n:0n))<<11n));
const $ldiv=(a,b,rest)=>(b===0n?$throw('DivideByZeroException'):b===-1n&&a===-9223372036854775808n?$throw('OverflowException'):rest?a % b:a / b);
const $back=(a,n,reads)=>reads(a,a.length - n);
const $lends=(a,i,field)=>(field||(i>=0&&i<a.length)?{get v(){return a[i];},set v(q){a[i]=q;}}:$throw('IndexOutOfRangeException'));
const $trim=(s,all)=>{
const out=(c)=>(all?.length?all.includes(c):(c>=9&&c<=13)||c===32||c===133||c===160||c===5760||(c>=8192&&c<=8202)||c===8232||c===8233||c===8239||c===8287||c===12288);
let from=0,to=s.length;
while(from<to&&out(s.charCodeAt(from)))from++;
while(to>from&&out(s.charCodeAt(to - 1)))to--;
return s.slice(from,to);
};
const $within=(a,from,n)=>(from<0||n<0||from + n>a.length?$throw('ArgumentException'):null);
const $sized=(a,n,none,shares)=>$made(n,none).map((v,i)=>(a&&i<a.length?(shares?$copy(a[i]):a[i]):v));
const $less=(a,b)=>(a<b?-1:a>b?1:a===b?0:a !==a?(b !==b?0:-1):1);
const $list=(a)=>a.$sorted?.()??a;
const $most=(a,by)=>{if(!a.length)$throw('InvalidOperationException');let most=by(a[0]);for(let i=1;i<a.length;i++){const v=by(a[i]);if($less(v,most)>0)most=v;}return most;};
const $order=(from,by,way)=>({from,by:[[by,way]],$sorted(){return $list(this.from).map((v)=>[v,...this.by.map(([k])=>k(v))]).sort((a,b)=>{for(let i=0;i<this.by.length;i++){const l=$less(a[i + 1],b[i + 1]);if(l)return l*this.by[i][1];}return 0;}).map((v)=>v[0]);}});
const $then=(o,by,way)=>({...o,by:[...o.by,[by,way]]});
const $sorts=(a,less,items=null,from=0,n=a.length)=>{
$within(a,from,n);
const swap=(i,j)=>{const v=a[i];a[i]=a[j];a[j]=v;if(items){const w=items[i];items[i]=items[j];items[j]=w;}},tidy=(i,j)=>{if(less(a[i],a[j])>0)swap(i,j);};
const down=(i,many,lo)=>{
const v=a[lo + i - 1],w=items?.[lo + i - 1];
while(i<=many>>1){
let c=2*i;
if(c<many&&less(a[lo + c - 1],a[lo + c])<0)c++;
if(!(less(v,a[lo + c - 1])<0))break;
a[lo + i - 1]=a[lo + c - 1];
if(items)items[lo + i - 1]=items[lo + c - 1];
i=c;
}
a[lo + i - 1]=v;
if(items)items[lo + i - 1]=w;
};
const sort=(lo,many,deep)=>{
while(many>1){
if(many===2)return tidy(lo,lo + 1);
if(many===3)return tidy(lo,lo + 1),tidy(lo,lo + 2),tidy(lo + 1,lo + 2);
if(many<=16){
for(let i=lo;i<lo + many - 1;i++){
const v=a[i + 1],w=items?.[i + 1];
let j=i;
for(;j>=lo&&less(v,a[j])<0;j--){a[j + 1]=a[j];if(items)items[j + 1]=items[j];}
a[j + 1]=v;
if(items)items[j + 1]=w;
}
return;
}
if(deep--===0){
for(let i=many>>1;i>=1;i--)down(i,many,lo);
for(let i=many;i>1;i--){swap(lo,lo + i - 1);down(1,i - 1,lo);}
return;
}
const hi=lo + many - 1,mid=lo +((many - 1)>>1);
tidy(lo,mid),tidy(lo,hi),tidy(mid,hi);
const pivot=a[mid];
swap(mid,hi - 1);
let l=lo,r=hi - 1;
while(l<r){
while(less(a[++l],pivot)<0);
while(less(pivot,a[--r])<0);
if(l>=r)break;
swap(l,r);
}
if(l !==hi - 1)swap(l,hi - 1);
sort(l + 1,hi - l,deep);
many=l - lo;
}
};
let at=from;
if(less===$less)for(let i=from;i<from + n;i++)if(a[i] !==a[i])swap(at++,i);
n -=at - from;
if(n>1)sort(at,n,2*(32 - Math.clz32(n)));
};
class $Keyed{
constructor(by){this.by=by;this.of=new Map();}
get size(){return this.of.size;}
has(k){return this.of.has(this.by(k));}
get(k){return this.of.get(this.by(k));}
set(k,v){this.of.set(this.by(k),v);}
delete(k){return this.of.delete(this.by(k));}
clear(){this.of.clear();}
}
class $Table{
constructor(by){this.where=by?new $Keyed(by):new Map();this.kept=[];this.free=[];}
get size(){return this.where.size;}
has(k){return this.where.has(k??$throw('ArgumentNullException'));}
get(k){const i=this.where.get(k??$throw('ArgumentNullException'));return i===undefined?$throw('KeyNotFoundException'):this.kept[i].Value;}
read(k,box,none){const i=this.where.get(k??$throw('ArgumentNullException'));box.v=i===undefined?none:this.kept[i].Value;return i !==undefined;}
set(k,Value){
const was=this.where.get(k??$throw('ArgumentNullException'));
if(was !==undefined)return void(this.kept[was]={Key:k,Value});
const i=this.free.length?this.free.pop():this.kept.length;
this.where.set(k,i);
this.kept[i]={Key:k,Value};
}
add(k,v){if(this.has(k))$throw('ArgumentException');this.set(k,v);}
joins(k){if(this.has(k))return false;this.set(k,true);return true;}
delete(k){
const i=this.where.get(k??$throw('ArgumentNullException'));
if(i===undefined)return false;
this.where.delete(k);
this.kept[i]=null;
this.free.push(i);
return true;
}
clear(){this.where.clear();this.kept=[];this.free=[];}
*[Symbol.iterator](){for(const e of this.kept)if(e)yield e;}
*values(){for(const e of this.kept)if(e)yield e.Value;}
*keys(){for(const e of this.kept)if(e)yield e.Key;}
}
class _0{
constructor(){this.diveKeepsLook=1;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.floatsUpBy=0.699999988079071;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.02500000037252903;this.headBobsRound=1;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0.15000000596046448;this.jumpHangs=0.7799999713897705;this.jumpHigh=0.949999988079071;this.jumpLateBy=0.15000000596046448;this.keepsToGround=0.20000000298023224;this.ladderDownTimesAsFast=1.25;this.ladderPullsAtEachRung=0.3499999940395355;this.ladderUp=1.100000023841858;this.ladderUpLaden=0.6000000238418579;this.landingDips=0.4000000059604645;this.liesBackIn=0.20000000298023224;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.800000011920929;this.runTimesAsFast=2.0999999046325684;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0.30000001192092896;this.steersInAir=4;this.stepLong=0.550000011920929;this.stepLongerByPace=0.25;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.11999999731779099;this.stopsIn=0.20000000298023224;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0.30000001192092896;this.walkPace=2.5999999046325684;this.waterEasesIn=0.18000000715255737;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveKeepsLook=0;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.floatsUpBy=0.30000001192092896;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.landingDips=0;this.liesBackIn=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepLong=0;this.stepLongerByPace=0;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsDownAgainst=0.30000001192092896;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterEasesIn=0;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _y();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _y();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _y();this.floatAt=0;this.fly=new _y();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _y();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _y();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _y();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.before=new $Table();this.loads=[];this.now=new $Table();}
Begin(){{(this.loads.length=0);
this.now.clear();
}
}
End(){let $1;{this.before.clear();
for(let $it of this.now){let a,b;$1=$it;(a=$1.Key);(b=$1.Value);{this.before.set(a,b);
}}
}
}
Take(c,a,d,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let f,g,b;if(!($3=c.Over(d,($1={v:null}),($2={v:null})),(f=$1.v),(g=$2.v),$3)){return;
}let h=$f(d.y - c.Place_Single_Single_Single(f,g,0).y);
let i=($5=this.before.read(a,($4={v:null}),new _4()),(b=$4.v),$5);
let j=(((i&&(b.high>0.44999998807907104))&&(h<=0.3499999940395355))?0.10000000149011612:(i?($6=$f(b.landed - e),((0>$6)?0:$6)):0));
let k=((h>0.3499999940395355)?($7=(i?b.high:0),((h>$7)?h:$7)):h);
this.now.set(a,($8=new _4(),($8.side=g),($8.high=k),($8.landed=j),$8));
if(((h>0.3499999940395355)||(h<(-0.3499999940395355)))){return;
}let l=((i&&(e>9.999999747378752E-05))?_51($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _5(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
}
class _4{
constructor(){this.before=new _y();this.faces=new _y();this.foot=new _y();this.head=new _y();this.past=new _y();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _5y(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _y().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _5y(this.On(g),_5w(this.faces,0.20000000298023224));
}
}
get Length(){{return _5y(this.head,this.foot).magnitude;
}
}
On(g){{return _5x(this.foot,_5w(this.Along,_4w(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _y();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
constructor(){this.give1=0;this.give2=0;this.give3=0;this.swing1=0;this.swing2=0;this.twist=0;}
$copy(){const o=new _6();o.give1=this.give1;o.give2=this.give2;o.give3=this.give3;o.swing1=this.swing1;o.swing2=this.swing2;o.twist=this.twist;return o;}
$set(o){this.give1=o.give1;this.give2=o.give2;this.give3=o.give3;this.swing1=o.swing1;this.swing2=o.swing2;this.twist=o.twist;}
}
class _7{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _8{
constructor(){this.before=new _12();this.faces=new _12();this.foot=new _12();this.head=new _12();this.past=new _12();this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _65(this.head,this.foot).normalized;
}
}
$new(m,n,o,p,q,r){{(this.foot=m);
(this.head=n);
(this.faces=new _12().$new_Single_Single_Single(o.x,0,o.z).normalized);
(this.wide=p);
(this.before=q);
(this.past=r);
}
return this;}
FeetAt(s){{return _65(this.On(s),_63(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_65(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1;{return _64(this.foot,_63(this.Along,_51(s,0,($1=_65(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
}
}
}
class _9{
constructor(){this.at=new _12();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _9();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _a{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _7{
constructor(){this.asked=0;this.why="";}
}
class _8{
constructor(){this.ComesTo=30;this.Down=false;this.DownFor=0;this.Helped=0;}
Knock(){{return this.Knock_Single(30);
}
}
Knock_Single(t){{if(this.Down){(this.ComesTo=Math.max(this.ComesTo,$f(this.DownFor + t)));
return false;
}
(this.Down=true);
(this.DownFor=(this.Helped=0));
(this.ComesTo=t);
return true;
}
}
Next(i,j,k,l,m,n,o){{return this.Pose(_31(i,j,k,l,m,n,o));
}
}
Pose(B){{return(this.Down?3:B);
}
}
Step_Single_Boolean_Boolean(e,C,D){{return this.Step_Single_Boolean_Boolean_Boolean(e,C,D,false);
}
}
Step_Single_Boolean_Boolean_Boolean(e,C,D,E){{if(!this.Down){return 0;
}if((D&&!E)){return this.Up(4);
}(this.DownFor=$f(this.DownFor + e));
(this.Helped=((C&&!D)?$f(this.Helped + e):0));
if((this.Helped>=1.999899983406067)){return this.Up(2);
}if((this.DownFor>=$f(this.ComesTo - 9.999999747378752E-05))){return this.Up(3);
}return 1;
}
}
Up(F){{(this.Down=false);
return F;
}
}
}
class _9{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _a{
constructor(){this.At=0;this.Climbing=false;this.On=new _4();this.cameOffTheFloor=false;this.pace=new _9();this.since=0.3499999940395355;}
Climbs(x,z,w,v,q){{if(!this.Climbing){return 0;
}if((v||!_1d(w))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_4t(x)>=0.10000000149011612)));
let y=(this.cameOffTheFloor?(-_4t(x)):_1e(x,z));
(this.At=$f(this.At + $f($f(y*_1f(this.pace,y,(w>0),this.At))*q)));
if(((y>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((y<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_4w(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(F){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_4w(this.At,0,this.On.Length));
return u;
}
}
Onto(F){let $1;{return($1=F,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){{(this.On=A);
(this.At=_4w(B,0,A.Length));
(this.cameOffTheFloor=C);
(this.Climbing=true);
}
}
}
class _b{
constructor(){}
}
class _c{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _d{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _y();this.laden=false;this.pushed=new _y();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _d();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _e{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(E,F,G,H,L,K,I,N,O,J){{let D=_2s(E,F,G,H,I,J);
(K=_56(0,K));
if((D<=1)){if((this.Pace>1)){(this.Stopped=(((H>0)&&(F>=E))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(S !==0))){if(!this.Held){(this.Stopped=S);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=_58(D,$f(this.Pace + $f($f($f(D - 1)*K)/ 3))));
}}let M=(N +(this.Pace*K));
if(((this.Pace>1)&&(M>=O))){(M=O);
if((G>=E)){_1c("a night slept");
}(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(Z - V));
return Z;
}
}
}
class _f{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(v){{if(((!v||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(aC){{{let aD=(this.asked.length - 1|0);
for(;(aD>=0);(aD=(aD - 1|0))){if(($at(this.asked,aD)===aC)){$removeAt(this.asked,aD);
}}}
}
}
KnowsAll(){{for(let aC of this.sat){{if(!this.asked.includes(aC)){this.asked.push(aC);
}}}
}
}
Shows(L,aE,t){{(this.Now=L);
(this.About=aE);
(this.left=t);
}
}
Sits(aF,ae){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((aF>=0)){this.Shows(3,aF,4);
}else{if(((ae===0)&&(this.Now===2))){(this.left=0);
}else{if((((ae>0)&&(ae !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(U,W,V){{if(((((this.Now===1)&&(U||!_3z(V,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((U||(W<0))||(this.sinceAsked<60))){return;
}this.Shows(1,W,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(Y,U,V,K){{(K=_56(0,K));
(this.sinceAsked=$f(this.sinceAsked + K));
let S=(-1);
let W=(-1);
let T=0;
{let P=(this.sat.length - 1|0);
for(;(P>=0);(P=(P - 1|0))){if(!_3z(V,$at(this.sat,P))){if(_40(V,$at(this.sat,P))){(S=$at(this.sat,P));
}this.Forgets($at(this.sat,P));
$removeAt(this.sat,P);
}
}}
for(let aK of aI){{if(!aK.asks){(ae=(ae +(aK.told?101:100)|0));
continue;
}
if(!this.sat.includes(aK.id)){this.sat.push(aK.id);
}if(((aH<0)&&!this.asked.includes(aK.id))){(aH=aK.id);
}}
}
if(Y){this.Sits(S,T);
}else{this.Stands(U,W,V);
}(this.Told=((!Y&&(this.sat.length>0))&&(W<0)));
(this.upWas=(Y?T:0));
(this.left=_56(0,$f(this.left - K)));
(this.Much=_59(this.Much,((this.left>0)?1:0),$f(K / 0.4000000059604645)));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(Z,K){{(this.holds=(Z?_56(0,$f(this.holds - K)):0));
return(this.holds>0);
}
}
}
class _g{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _g();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _h{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(E,ab,H,K){{let aa=((E>0)&&(ab>=E));
if((aa&&!this.Everybody)){(this.AtSea=(H>0));
}if(!aa){(this.AtSea=false);
}(this.SatFor=(aa?$f(this.SatFor + _56(0,K)):0));
(this.Everybody=aa);
}
}
$new(){this.$new_Hurry_PassingTime(new _6(),new _e());
{}
return this;}
$new_Hurry_PassingTime(aO,aP){{(this.hurry=aO);
(this.passing=aP);
}
return this;}
StepAshore(E,ab,G,H,L,K,I,N,O){{return this.passing.Step(E,((this.AtSea||this.hurry.Hurrying)?0:ab),G,H,L,K,I,N,O,_41(this.SatFor));
}
}
}
class _i{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(af,aj,ah,ai,K){{(K=_56(0,K));
let ae=(this.answered>0);
(this.answered=_56(0,$f(this.answered - K)));
if(!af){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let ag=((!this.sat||(_4t(_50(this.yaw,ah))>8))||(_4t($f(this.pitch - ai))>8));
if(ag){(this.yaw=ah);
(this.pitch=ai);
}
(this.sat=true);
if(this.Roused){return false;
}if(aU){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + T));
if((((!aV||aR)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=_58(20,$f(this.wants*2)));
return false;
}
(this.Still=((aV&&!aR)?0:$f(this.Still + T)));
if((this.Still<(aR?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _j{
constructor(){this.before=new _y();this.stand=new $Table();this.stepped=false;this.wished=new _y();}
Given(am){let $1,$2;{let ak;let al=0;
if(($2=this.stand.read(am,($1={v:null}),null),(ak=$1.v),$2)){{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){(al=_56(al,$at(ak.room,P).given));
}}
}return aY;
}
}
Stand(aW,M,o){let $1,$2;{let aX;if(((M==null)||(M.length===0))){this.stand.delete(aW);
return;
}
if(!($2=this.stand.read(am,($1={v:null}),null),(ak=$1.v),$2)){this.stand.set(am,(ak=new _l()));
}(ak.at=B);
(ak.faces=c);
if((ak.room.length<B.length)){(ak.room=$sized(ak.room,B.length,()=>new _k(),true));
}}
}
Step(B,an,q,av,as_){let $1,$2,$3;{if((this.stand.size===0)){return an;
}let ao=new _x().$new(an.x,an.z).magnitude;
let ap=((this.stepped&&(ao>9.999999747378752E-06))&&(new _x().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _x().$new(this.wished.x,this.wished.z).magnitude)));
let aq=null;
for(let ak of this.stand.values()){{{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){let ar=$at(ak.room,P);
if((ar.met&&ap)){(ar.stuck=$f(ar.stuck + q));
if(((ar.stuck>0.10000000149011612)&&!ar.turned)){($1=[true,(-ar.side|0),0],(ar.turned=$1[0]),(ar.side=$1[1]),(ar.stuck=$1[2]));
}else{if((ar.turned&&((aq??(aq=((as_==null)||as_(_5z(an,ao)))))===true))){(ar.given=_58(2,$f(ar.given + $f(q /((ar.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!ar.met){($2=[_56(0,$f(ar.given - $f(q / 1.2000000476837158))),0,(ar.turned&&(ar.given>0))],(ar.given=$2[0]),(ar.stuck=$2[1]),(ar.turned=$2[2]));
}}(ar.met=false);
}
}
}}
($3=[B,an,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let at=0;
for(;(at<2);(at=(at + 1|0))){for(let ak of this.stand.values()){{{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){let ar=$at(ak.room,P);
if((_4t($f($at(ak.at,P).y - B.y))>1.399999976158142)){continue;
}if((ak.faces !=null)){let au=$at(ak.faces,P);
(an=_46(B,an,au.at,_48($f($f(au.at.y - B.y)- av),ar.given),$f(2*q),ar));
}
(an=_46(B,an,$at(ak.at,P),_47(ar.given),$f(2*q),ar));
}
}
}}
}}
return ay;
}
}
}
class _k{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _k();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _l{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _k());}
}
class _m{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _m();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _n{
constructor(){this.canopies=[];this.rooms=[];}
}
class _o{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _o();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(aa){{let bg=this.Inside(aa);
return((((Math.abs($at(bg,0))<=$at(this.size,0))&&(Math.abs($at(bg,2))<=$at(this.size,2)))&&($at(bg,1)>=(-0.3)))&&($at(bg,1)<=$at(this.size,1)));
}
}
Inside(aa){{let ab=($at(aa,0)- $at(this.at,0));
let ac=($at(aa,2)- $at(this.at,2));
return [((ab*this.cos)-(ac*this.sin)),($at(aa,1)- $at(this.at,1)),((ab*this.sin)+(ac*this.cos))];
}
}
$new(M,bh,bi,bj,bk){{(this.at=M);
(this.size=bh);
(this.sin=bi);
(this.cos=bj);
(this.doors=bk);
}
return this;}
}
class _p{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _q{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _r{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _s{
constructor(){this.At=new _y();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aG,an,q){let $1,$2,$3;{let aE,aF;(this.Rise=_3p(this.Rise,q,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(aG,_5x(an,_5w(_60(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(aE=$1.v),(aF=$2.v),$3));
if(((this.Rise>0)&&aF)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_5y(this.At,aG).sqrMagnitude<9.999999974752427E-07))?$f(this.still + q):0));
(this.InAir=((this.Rise>0)||(!aE&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(bo,e){{(this.hauled=(bo?$f(this.hauled + e):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(bl,ay,bp,bq,br,bs,e){let $1;{(this.Rise=bp);
(this.InAir=bq);
(this.At=bl);
if((bq||br)){if(br){(this.Rise=bs);
}this.Flies(bl,ay,e);
}
else{this.Walks(aG,an);
}(this.Lift=$f((((aJ||aK)||this.InAir)?this.Lift:_4w($f($f(this.Lift + aG.y)- this.At.y),(-0.5),0.5))*_51($f((-q)/ _56(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(aG,an){let $1,$2,$3;{let aM=aG;
let al=(-1);
let aN=_37(an).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let T of this.lifts){{let M=this.moves(aG,an,T,($1={v:null}),($2={v:null}));
let aO=_37(_5y(M,aG)).magnitude;
if((aO>$f(al + 9.999999747378752E-05))){($3=[M,aO],(aM=$3[0]),(al=$3[1]));
}if((aO>=$f(aN*this.numbers.slidesByStepsAt))){break;
}}
}
return bt;
}
}
$new(bw,bx){{(this.moves=bw);
(this.numbers=(bx??new _1()));
}
return this;}
Walks(aG,an){let $1,$2,$3;{let aE;let aR=this.Strode(aG,an);
let aS=($3=this.moves(aR,_5w(_5u(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(aE=$1.v),$3);
(this.At=(aE?aS:aR));
(this.InAir=!aE);
(this.Rise=0);
}
}
}
class _t{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _t();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _u{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _u();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _v{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _v();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(be,bA,ap,ao){{(this.r=be);
(this.g=bA);
(this.b=ap);
(this.a=ao);
}
return this;}
get linear(){{return new _v().$new_Single_Single_Single_Single(_53(this.r),_53(this.g),_53(this.b),this.a);
}
}
}
class _w{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _w();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ab,bB,ac,aX){{(this.x=ab);
(this.y=bB);
(this.z=ac);
(this.w=aX);
}
return this;}
}
class _x{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _x();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let aX=this.magnitude;
if((aX>9.999999747378752E-06)){this.$set(_5n($copy(this),aX));
}else{this.$set(_5o());
}}
}
$new(ab,bB){{(this.x=ab);
(this.y=bB);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let aY=new _x().$new(this.x,this.y);
aY.Normalize();
return aY;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _y{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _y();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ab,bB,ac){{(this.x=ab);
(this.y=bB);
(this.z=ac);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _5t(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _z{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _z();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(aZ){{let aV=_56(0,$f($f(_4t($f(this.x - aZ.x))- this.w)- aZ.w));
let aU=_56(0,$f($f(_4t($f(this.y - aZ.y))- this.h)- aZ.h));
return _5e($f($f(aV*aV)+ $f(aU*aU)));
}
}
In(ba){{return(($f(_4t(this.x)- this.w)<$f(ba*0.5))&&($f(_4t(this.y)- this.h)<0.5));
}
}
Over(aZ){{return $f(_56(0,$f(_58($f(this.x + this.w),$f(aZ.x + aZ.w))- _56($f(this.x - this.w),$f(aZ.x - aZ.w))))*_56(0,$f(_58($f(this.y + this.h),$f(aZ.y + aZ.h))- _56($f(this.y - this.h),$f(aZ.y - aZ.h)))));
}
}
}
class _10{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _11{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _11();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _12{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _13{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _13();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _14{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _y();this.hem=0;this.placed=false;this.pos=new _x();this.share=0;this.side=0;this.size=(-1);this.x=new _15();this.xs=[];this.y=new _15();this.ys=[];}
Best(aa,bf,U){let $1,$2,$3,$4;{$sorts(aa,((aV,aU)=>{{return $less(aV[0],aU[0]);
}
}));
let bb=Infinity;
{let P=0;
for(;((P<aa.length)&&(P<10));(P=(P + 1|0))){let B,aU,bc,bd;let be=$f($at(aa,P)[0] +((($1=U)==null?null:$1($at(aa,P)[1]))??0));
if((be>=bb)){continue;
}(bb=be);
($2=$at(aa,P),(B=$2[1]),(aU=$2[2]),(bc=$2[3]),(bd=$2[4]));
($3=[aU,bc,bd],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_6e(B.x,B.w,bf.x,bf.w),_6e(B.y,B.h,bf.y,bf.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,bh,bg,bf,bk,bj,U){let $1;{let aa=[];
for(let aU of _6b(A,$f($f($f($f(bg.aspect - 0.07999999821186066)*bh)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let bc of _6o){{let ak,bi;if(((bc<1)&&($f(bj*bc)<0.025974001735448837))){continue;
}($1=this.Sized(aU,bj,bc,bh,bg.aspect),(ak=$1[0]),(bi=$1[1]));
this.Weigh(aa,aU,ak,bi,bc,bf,bk,bg.aspect);
}
}
}}
this.Best(aN,bG,aG);
}
}
Hang(ak,bi,bg,bl,c,q){let $1;{let bf=bg.Box(bl.at,_6n,bl.size);
if((!this.placed||(this.aspect !==bg.aspect))){let aa=[];
this.Weigh(aa,null,ak,bi,1,bf,c,bg.aspect);
if((aa.length===0)){return null;
}this.Best(aa,bf,null);
(this.aspect=bg.aspect);
}
let bm=this.Keep(new _x().$new(this.x.At(ak,bf.x,bf.w),this.y.At(bi,bf.y,bf.h)),ak,bi,bf,c,bg.aspect);
(this.pos=(this.placed?_5i(this.pos,bm,$f(1 - _51($f((-5)*q)))):bm));
(this.placed=true);
let B=this.Keep(this.pos,ak,bi,bf,c,bg.aspect);
return($1=new _z(),($1.x=B.x),($1.y=B.y),($1.w=ak),($1.h=bi),($1.ahead=bf.ahead),($1.far=bf.far),($1.much=1),$1);
}
}
Keep(bm,ak,bi,bf,bk,ba){let $1,$2,$3;{let bn=_56(0,$f($f($f(ba*0.5)- 0.03999999910593033)- ak));
let bo=_56(0,$f(0.46000000834465027 - bi));
let bp=($1=new _z(),($1.x=_4w(bm.x,(-bn),bn)),($1.y=_4w(bm.y,(-bo),bo)),($1.w=ak),($1.h=bi),$1);
if((_6d(bp,bk)<=0)){return new _x().$new(bp.x,bp.y);
}this.Rooms(ak,bi,bf,bk,ba,bp);
let bb=Infinity;
let aM=new _x().$new(bp.x,bp.y);
for(let bq of this.xs){{for(let br of this.ys){{let bs=_6d(($2=new _z(),($2.x=bq),($2.y=br),($2.w=ak),($2.h=bi),$2),bk);
let be=$f($f($f(bs*4000)+((bs>0)?60:0))+ new _x().$new($f(bq - bp.x),$f(br - bp.y)).magnitude);
if((be<bb)){($3=[be,new _x().$new(bq,br)],(bb=$3[0]),(aM=$3[1]));
}}
}
}}
return bt;
}
}
PlaceLine(A,bh,bg,bl,c,aA,q,U){let $1,$2,$3;{let ak,bi,bt;(this.head=((this.placed&&(_5y(bl.at,this.head).magnitude<1))?_5q(this.head,bl.at,$f(1 - _51($f((-9)*q)))):bl.at));
let bf=bg.Box(this.head,_6n,bl.size);
let bk=c;
let bu=$copy(bg.Box(bl.at,_6m,$f(bl.size*1.1200000047683716)));
(bu.much=3);
if(bu.In(bg.aspect)){bk.push($copy(bu));
}let bj=_65(bf.far,bg.tall,aA);
if((((this.block==null)||(this.aspect !==bg.aspect))||(this.size !==aA))){this.Choose(A,bh,bg,bf,bk,bj,U);
}($1=[aA,bg.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,bj,this.share,bh,bg.aspect),(ak=$2[0]),(bi=$2[1]),(bt=$2[2]));
(this.em=bt);
let bm=this.Keep(new _x().$new(this.x.At(ak,bf.x,bf.w),this.y.At(bi,bf.y,bf.h)),ak,bi,bf,bk,bg.aspect);
if(!this.placed){(this.pos=bm);
}(this.placed=true);
let bv=((_5m(bm,this.pos).magnitude<0.029999999329447746)?bm:_5i(this.pos,bm,$f(1 - _51($f((-14)*q)))));
(this.pos=this.Keep(bv,ak,bi,bf,bk,bg.aspect));
return($3=new _z(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=ak),($3.h=bi),($3.ahead=bf.ahead),($3.far=bf.far),($3.much=1),$3);
}
}
Rooms(ak,bi,bf,bk,ba,bz){let $1;{let X;const bw=(aY)=>{{this.xs.push(_4w(aY,(-bn),bn));
return;
}
};
const bx=(aY)=>{{this.ys.push(_4w(aY,(-bo),bo));
return;
}
};
const cb=(ap)=>{{{let an=(-1);
for(;(an<2);(an=(an + 2|0))){bZ($f(ap.x + $f($f(an)*$f($f(ap.w + aX)+ 0.012000000104308128))));
ca($f(ap.y + $f($f(an)*$f($f(ap.h + bM)+ 0.012000000104308128))));
}
}
return;
}
};
let bP=$f($f($f(bF*0.5)- 0.03999999910593033)- aX);
let bQ=$f(0.46000000834465027 - bM);
(this.xs.length=0);
(this.ys.length=0);
if(((bP<0)||(bQ<0))){return;
}cb(bG);
bZ(bG.x);
ca($f(bG.y - $f(0.6000000238418579*bG.h)));
ca(bG.y);
ca($f(bG.y + $f(0.5*bG.h)));
for(let ap of bK){{cb(ap);
}}
if(($1=bY,($1 !=null&&((aK=$1),true)))){bZ(aK.x);
ca(aK.y);
}
{let au=(-2);
for(;(au<3);(au=(au + 1|0))){bZ($f($f($f(au)*0.5)*bP));
ca($f($f($f(au)*0.5)*bQ));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aU,bj,bc,bh,ba){{let bt=$f(_56(_58($f(bj*bc),$f($f($f(ba - 0.07999999821186066)/ $f(aU.wide + $f(2*this.hem)))*bh)),0.026000000536441803)/ bh);
return [$f($f($f(aU.wide*0.5)+ this.hem)*bt),$f($f($f(aU.High*0.5)+ this.hem)*bt),bt];
}
}
Weigh(aa,aU,ak,bi,bc,bf,bk,ba){let $1;{this.Rooms(ak,bi,bf,bk,ba,null);
for(let bq of this.xs){{for(let br of this.ys){{let B=($1=new _z(),($1.x=bq),($1.y=br),($1.w=ak),($1.h=bi),($1.ahead=bf.ahead),($1.far=bf.far),$1);
let bs=_6d(B,bk);
let bd=(($f(bq - ak)>=$f(bf.x + bf.w))?1:(($f(bq + ak)<=$f(bf.x - bf.w))?(-1):0));
let aE=($f(br + bi)<=$f(bf.y - $f(bf.h*0.5)));
let bp=(bf.far<1.7000000476837158);
let be=$f($f($f($f($f($f($f($f($f($f($f(bs*4000)+((bs>0)?60:0))+ $f(B.Apart(bf)*7))+ $f(_56(0,$f($f(2*ak)- $f(ba*0.6200000047683716)))*1.5))+((aU==null)?0:$f($f($f(_57(0,(aU.lines - 3|0)))*0.11999999731779099)+ $f(aU.uneven*0.30000001192092896))))+ $f($f(1 - bc)*3))+((bd !==0)?$f(_4t($f(br - bf.y))*0.800000011920929):(aE?0.1599999964237213:0.10000000149011612)))+(((bp&&(bd===0))&&!aE)?6:0))+(((bp&&(bd !==0))&&($f(br - bi)>bf.y))?2:0))-(((bd !==0)&&(((bf.x>0)?(-1):1)===bd))?0.05000000074505806:0))+ $f(_4t(bq)*0.05000000074505806));
aa.push([be,B,aU,bc,bd]);
}
}
}}
}
}
}
class _15{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _15();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cc,ap,cd){{return((this.s !==0)?$f(ap + $f($f(this.s)*$f($f(cd + cc)+ this.gap))):$f(ap + $f(this.gap*cd)));
}
}
}
class _16{
constructor(){this.ahead=new _y();this.aspect=0;this.eye=new _y();this.right=new _y();this.tall=0;this.up=new _y();}
$copy(){const o=new _16();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,bB,aA){let $1,$2,$3;{let bC=_5y(B,this.eye);
let bD=_5p(bC,this.ahead);
let ay=_5p(bC,this.right);
let aW=_5p(bC,this.up);
let bc=$f(aA / $f($f(2*this.tall)*_56($f(bD - 0.09000000357627869),0.10000000149011612)));
let aU=($1=new _z(),($1.w=$f(bB.x*bc)),($1.h=$f(bB.y*bc)),($1.ahead=bD),($1.far=bC.magnitude),($1.much=1),$1);
if((bD>0.11999999731779099)){($2=[$f(ay / $f($f(bD*2)*this.tall)),$f(aW / $f($f(bD*2)*this.tall))],(aU.x=$2[0]),(aU.y=$2[1]));
}else{($3=[((ay<0)?(-9):9),_4w($f(aW / $f($f(_56(_4t(ay),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aU.x=$3[0]),(aU.y=$3[1]));
}return aU;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cf,cg,ch,ae,ci,bF){let $1;{($1=[cf,cg,ch,ae,ci,bF],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _17(ay,bB){{return _4w(ay,(-bB),bB);
}
}
function _18(bI,bJ,bK){{return(bI?bJ:bK);
}
}
function _19(bM,bL,q){{(bL.v=$f(bL.v + $f($f($f((-bM.v)*180)- $f(bL.v*16))*q)));
(bM.v=$f(bM.v + $f(bL.v*q)));
}
}
function _1a(B,bN,m){{let aG=new _x().$new($f(B.x - bN.x),$f(B.z - bN.z));
let bO=_4u(aG.x,aG.y);
let bb=$f(aG.magnitude + 0.03999999910593033);
{let bc=0;
for(;(bc<2);(bc=(bc + 1|0))){for(let aV of _6f){{let bf=_5j(new _x().$new(_5d($f(bO + aV)),_4z($f(bO + aV))),((bc===0)?0.44999998807907104:0.30000001192092896));
if((((_5k(aG,bf).magnitude>bb)&&m($f(B.x + $f(bf.x*0.5)),$f(B.z + $f(bf.y*0.5))))&&m($f(B.x + bf.x),$f(B.z + bf.y)))){return bf;
}}
}
}}
return null;
}
}
function _1b(B,bQ,bR,bN){{let M=new _x().$new($f(bN.x - B.x),$f(bN.z - B.z));
let bP=M.magnitude;
if(((((bP>2.3499999046325684)||(_4t($f(bN.y - B.y))>1.600000023841858))||(_5h(M,bQ)<=0))||(_4t($f($f(M.x*bQ.y)- $f(M.y*bQ.x)))>=0.8999999761581421))){return 1;
}return _4y($f($f($f(bP - 1.2000000476837158)- $f(bR*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1c(bS){{(_6g.why=bS);
(_6g.asked=(_6g.asked + 1|0));
}
}
function _1d(w){{return(w<2);
}
}
function _1e(x,z){{return((_4t(x)<0.10000000149011612)?0:((z>32)?(-x):x));
}
}
function _1f(ax,y,bT,B){{let bR=(bT?ax.upLaden:ax.up);
if((y<0)){(bR=$f(bR*ax.downTimesAsFast));
}return((ax.pullsAtEachRung<=0)?bR:$f(bR*$f(1 - $f(ax.pullsAtEachRung*_4z($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _1g(cb,X,bZ,bV){let $2,$3,$4;{const bU=()=>{let $1;{return $f(X.syllable*$f(1 + $f(X.spread*$f($f(2*bV(($1=bW,(bW=($1 + 1|0)),$1)))- 1))));
}
};
let bX=[];
let g=X.before;
let bW=0;
{let bc=0;
for(;(bc<$i(X.lead));(bc=(bc + 1|0))){let bY=bU();
bX.push(($2=new _c(),($2.at=g),($2.seconds=bY),($2.pitch=bZ),($2.loud=$f(X.loud*0.5)),$2));
(g=$f(g + bY));
}
}
if((X.lead>0)){(g=$f(g + X.leadGap));
}let ca=_1j(cb);
let cc=0;
{let cd=0;
for(;(cd<ca.length);(cd=(cd + 1|0))){let ce,cf;($3=$at(ca,cd),(ce=$3[0]),(cf=$3[1]));
let cg=0;
for(let ak of ce){{(cg=(cg + _1l(ak)|0));
}}
let B=0;
{let ch=0;
for(;(ch<ce.length);(ch=(ch + 1|0))){let ci=_1l($at(ce,ch));
let cj=_1k($at(ce,ch));
let ck=((ci===1)&&_1h($at(ce,ch)));
{let bc=0;
for(;(bc<ci);(bc=(bc + 1|0)),(B=(B + 1|0))){let bY=bU();
let cl=((X.stress==="first")?(bc===0):((X.stress==="last")?(bc===(ci - 1|0)):false));
let cm=((cg - 1|0)- B|0);
let z=bZ;
if((cf&&(cm<2))){(z=$f(z + $f($f(X.question*$f((2 - cm|0)))/ 2)));
}else{if((!cf&&(cm<3))){(z=$f(z + $f($f(X.fall*$f((3 - cm|0)))/ 3)));
}}let cn=$f($f(X.loud*((cl||(X.stress==="even"))?1:0.75))*((Math.imul(B,2)>=cg)?X.second:1));
bX.push(($4=new _c(),($4.at=g),($4.seconds=bY),($4.pitch=z),($4.loud=cn),($4.stressed=cl),($4.small=ck),($4.ends=(cm===0)),($4.word=cc),($4.sentence=cd),($4.onset=$at(cj,bc)[0]),($4.vowel=$at(cj,bc)[1]),$4));
(g=$f(g + bY));
}
}
(cc=(cc + 1|0));
if((ch<(ce.length - 1|0))){(g=$f(g + X.wordGap));
if(_49($at(ce,ch))){(g=$f(g + X.afterNumber));
}}
}
}
if((cd<(ca.length - 1|0))){(g=$f(g + X.sentenceGap));
}}
}
return bX;
}
}
function _1h(co){{return Murmur_smallWords.has($trim($lower(co),[46,44,63,33,59,58,39]));
}
}
function _1i(bX){{return((bX.length===0)?0:$at(bX,(bX.length - 1|0)).End);
}
}
function _1j(cp){{let aa=[];
let cb=[];
for(let cq of cp.split($char(32))){{if((cq.length===0)){continue;
}if((_1l(cq)>0)){cb.push(cq);
}let cr=$code(cq,(cq.length - 1|0));
if((((cr===46)||(cr===63))||(cr===33))){if((cb.length>0)){aa.push([cb,(cr===63)]);
}(cb=[]);
}
}
}
if((cb.length>0)){aa.push([cb,false]);
}return aa;
}
}
function _1k(co){{let aa=[];
for(let cs of $lower(co).split($char(45))){{let bm=_1l(cs);
let aG=aa.length;
let ct=32;
let e=32;
for(let cu of $chars(cs)){{if(!$letter(cu)){continue;
}if(("aeiouy".indexOf($char(cu))<0)){(ct=cu);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((aa.length - aG|0)<bm)){aa.push([ct,cu]);
}(ct=32);
}
}(e=cu);
}
}
{while((((aa.length - aG|0)<bm))){aa.push([ct,101]);
}}
}
}
return aN;
}
}
function _1p(cP){{let cz=0;
for(let cT of $lower(cP).split($char(45))){{let cV=0;
let cW=0;
let cX=false;
for(let am of $chars(cT)){{if(!$letter(am)){continue;
}(cW=(cW + 1|0));
let bD=("aeiouy".indexOf($char(am))>=0);
if((bD&&!cX)){(cV=(cV + 1|0));
}(cX=bD);
}
}
if((cW===0)){continue;
}let cY=$text($chars(cT).filter((v)=>$letter(v)));
if((((cV>1)&&cY.endsWith("e"))&&!cY.endsWith("le"))){(cV=(cV - 1|0));
}(cz=(cz + Math.max(1,cV)|0));
}
}
return cz;
}
}
function _1q(cZ){{let aa=new _c();
if(!cZ){return aa;
}let bf=new _0();
(aa.up=bf.ladderUp);
(aa.upLaden=bf.ladderUpLaden);
(aa.downTimesAsFast=bf.ladderDownTimesAsFast);
(aa.pullsAtEachRung=bf.ladderPullsAtEachRung);
return aa;
}
}
function _1l(co){{let bW=0;
for(let cs of $lower(co).split($char(45))){{let cv=0;
let cw=0;
let cx=false;
for(let cu of $chars(cs)){{if(!$letter(cu)){continue;
}(cw=(cw + 1|0));
let aY=("aeiouy".indexOf($char(cu))>=0);
if((aY&&!cx)){(cv=(cv + 1|0));
}(cx=aY);
}
}
if((cw===0)){continue;
}let cy=$text($chars(cs).filter((v)=>$letter(v)));
if((((cv>1)&&cy.endsWith("e"))&&!cy.endsWith("le"))){(cv=(cv - 1|0));
}(bW=(bW + Math.max(1,cv)|0));
}
}
return bW;
}
}
function _1m(cz){{let ax=new _9();
if(!cz){return ax;
}let au=new _0();
(ax.up=au.ladderUp);
(ax.upLaden=au.ladderUpLaden);
(ax.downTimesAsFast=au.ladderDownTimesAsFast);
(ax.pullsAtEachRung=au.ladderPullsAtEachRung);
return ax;
}
}
function _1n(bh,cA){{return $f($f(4*bh)/ cA);
}
}
function _1o(cz){{let bW=new _1();
if(!cz){return bW;
}let au=new _0();
(bW.walkPace=au.walkPace);
(bW.runTimesAsFast=au.runTimesAsFast);
(bW.startsIn=au.startsIn);
(bW.stopsIn=au.stopsIn);
(bW.turnsRoundIn=au.turnsRoundIn);
(bW.jumpSpeed=_1n(au.jumpHigh,au.jumpHangs));
(bW.fallsBy=_1p(au.jumpHigh,au.jumpHangs));
(bW.jumpLateBy=au.jumpLateBy);
(bW.jumpEarlyBy=au.jumpEarlyBy);
(bW.steersInAir=au.steersInAir);
(bW.keepsToGround=au.keepsToGround);
(bW.stepUp=au.stepUp);
(bW.slidesByStepsAt=au.slidesByStepsAt);
(bW.stepsEaseIn=au.stepsEaseIn);
(bW.hoistsUp=au.hoistsUp);
(bW.ropeLadderPace=au.ropeLadderPace);
(bW.swimPace=au.swimPace);
(bW.swimHardTimesAsFast=au.swimHardTimesAsFast);
(bW.floatsUpBy=au.floatsUpBy);
(bW.headAboveWater=au.headAboveWater);
(bW.haulsOutAfter=au.haulsOutAfter);
(bW.diveOut=au.diveOut);
(bW.diveUp=au.diveUp);
(bW.waterStops=au.waterStops);
(bW.divesLookingDown=au.divesLookingDown);
(bW.diveKeepsLook=au.diveKeepsLook);
(bW.haulsOntoRaftIn=au.haulsOntoRaftIn);
(bW.haulsOntoHullIn=au.haulsOntoHullIn);
(bW.posesIn=au.posesIn);
(bW.liesBackIn=au.liesBackIn);
(bW.headBobs=au.headBobs);
(bW.headBobsRound=au.headBobsRound);
(bW.stepLong=au.stepLong);
(bW.stepLongerByPace=au.stepLongerByPace);
(bW.landingDips=au.landingDips);
(bW.waterEasesIn=au.waterEasesIn);
return bW;
}
}
function _1p(bh,cA){{return $f($f(8*bh)/ $f(cA*cA));
}
}
function _1q(bd,bB,cB,cC){{(bd.feet.z=_3l(bd.feet.z,cB));
(bd.feet.x=_17(bd.feet.x,bB));
(bd.feet.y=cC);
}
}
function _1r(bW,bd,cE,bB,cB,bI,q){{let cD=_37(cE);
let cF=cD.magnitude;
let cG=_1s(bW,bI);
if((cF<=cG)){return 0;
}(bd.feet=$copy(_3t($copy(bd.feet),cD,cF,cG,bW.slidesBy,bW.slidesAtMost,q)));
return(_3u($copy(bd.feet),bB,cB,cF,cG,bI,bW.tippedOffFrom)?2:1);
}
}
function _1s(bW,bI){{return _18(bI,bW.slipsOnRaft,bW.slipsInHull);
}
}
function _1t(bW,bd,cJ,cH,bT,cI,q){{let bR=$f($f(bW.deckPace*_2q(bW,cH,bT))*cI);
if((((bW.startsIn<=0)&&(bW.stopsIn<=0))&&(bW.turnsRoundIn<=0))){return _3y(bd.yaw,cJ,$f(bR*q));
}(bd.pace=_2p(bW,bd.pace,_3y(bd.yaw,cJ,bR),q));
return _5w(bd.pace,q);
}
}
function _1u(bW,bd,cK,cL){{(bd.diving=true);
(bd.diveWet=false);
(bd.rise=0);
(bd.diveLook=bd.pitch);
(bd.diveSpeed=$copy(_3o(cK,cL,bW.diveOut,bW.diveUp)));
}
}
function _1v(cM){{{let bC=1;
for(;(bC<=3.009999990463257);(bC=$f(bC + 0.5))){if((cM(bC)<1.5)){return false;
}}}
return true;
}
}
function _1w(bW,bd,cO,q){{let cN=false;
if(!bd.diveWet){(bd.diveSpeed=_5x(bd.diveSpeed,_5w(_5u(),$f(bW.fallsBy*q))));
(cN=(bd.diveWet=($f(bd.at.y + bW.eyesHigh)<=cO)));
}
else{(bd.diveSpeed=_5w(bd.diveSpeed,_51($f((-q)*bW.waterStops))));
}(bd.at=_5x(bd.at,_5w($copy(bd.diveSpeed),q)));
return cN;
}
}
function _1x(bW,bd,cO,cP,q){{if(((!bd.diveWet&&(cP>cO))&&(bd.at.y<=cP))){(bd.diving=(bd.swimming=(bd.inAir=false)));
(bd.at.y=cP);
(bd.rise=0);
(bd.fly=_61());
return 1;
}
if((bd.at.y<$f($f($f(cP + 0.20000000298023224)- bW.eyesHigh)+ 0.8999999761581421))){(bd.at.y=$f($f(cP + 1.100000023841858)- bW.eyesHigh));
(bd.diveSpeed.y=_56(bd.diveSpeed.y,0));
}
let cQ=$f(_4u((-bd.diveSpeed.y),new _x().$new(bd.diveSpeed.x,bd.diveSpeed.z).magnitude)*57.295780181884766);
(bd.pitch=_59(bd.pitch,_4w(cQ,_1y(bW,bd),80),$f(160*q)));
(bd.swimming=true);
(bd.floatAt=cO);
(bd.under=_56(0,$f($f(cO + bW.headAboveWater)- $f(bd.at.y + bW.eyesHigh))));
if((!bd.diveWet||(bd.diveSpeed.magnitude>=0.8999999761581421))){return 0;
}(bd.diving=false);
return 2;
}
}
function _1y(bW,bd){{return(((bW.diveKeepsLook<=0)||bd.diveWet)?(-30):_55((-30),_4w(bd.diveLook,(-30),80),bW.diveKeepsLook));
}
}
function _1z(bW,z,y){{return(((bW.divesLookingDown>0)&&y)&&(z>=bW.divesLookingDown));
}
}
function _20(bW,bd){{(bd.bodyYaw=bd.yaw);
_24(bW,bd);
(bd.pose=3);
(bd.onEdge=false);
(bd.restingAt=(-1));
}
}
function _21(bd,cK,i){cK=$copy(cK);{(cK.y=0);
(bd.stagger=_5x(bd.stagger,cK));
(bd.staggeredAt=i);
}
}
function _22(bd,i,q){{if(_3d(i,bd.staggeredAt)){(bd.stagger=_61());
}let bf=bd.stagger;
(bd.stagger=_2v(bd.stagger,q));
return bf;
}
}
function _23(bW,bd,cU,cV,bI,cO,cT,cR,bG,x,q){{if((!cR&&!bG)){(bd.haul=0);
return 1;
}
let cS=((cR&&bG)&&(x>0.30000001192092896));
(bd.haul=_35(bd.haul,cS,q,_34(bI,bW.haulsOntoRaftIn,bW.haulsOntoHullIn,cT)));
if((bd.haul>=1)){(bd.haul=0);
return 2;
}
(bd.at=$copy(_38(cU,_3a(cU,cV),cO,bW.headAboveWater,bW.eyesHigh,bd.haul)));
(bd.swimming=true);
(bd.under=0);
(bd.floatAt=cO);
(bd.moving=_39(bd.moving,(cS?1:0),q));
return 0;
}
}
function _24(bW,bd){{let M=_58(bd.pitch,(-40));
if((bW.liesBackIn>0)){(bd.tilts=$f(M - bd.pitch));
}else{(bd.pitch=M);
}}
}
function _25(bd,cW){{(bd.yaw=$f(bd.yaw + cW.x));
if(((bd.pose===3)||bd.onEdge)){(bd.yaw=_30(bd.yaw,bd.bodyYaw));
}else{(bd.bodyYaw=bd.yaw);
}(bd.pitch=_3b(bd.pitch,cW.y,(bd.pose===3)));
}
}
function _26(bW,bd,T,cY,cZ,q){{let cX=$f(1 - _51($f((-q)/ bW.posesIn)));
(bd.restLowered=$f(T - _2z(bd.pose,cY,T)));
(bd.lowered=_55(bd.lowered,$f(bd.restLowered + cZ),cX));
(bd.backBy=_55(bd.backBy,_2w(bd.pose),cX));
if(((bd.tilts===0)||(bW.liesBackIn<=0))){return;
}let bf=((_4t(bd.tilts)<0.05000000074505806)?bd.tilts:$f(bd.tilts*$f(1 - _51($f((-q)/ bW.liesBackIn)))));
(bd.pitch=$f(bd.pitch + bf));
(bd.tilts=$f(bd.tilts - bf));
}
}
function _27(bW,bd,v){{if((!v||(bd.pose===0))){return v;
}let af=_33(bd.pose);
_29(bW,bd);
return !af;
}
}
function _28(bW,bd,db,j,k,l,m,n,dc,da){{let o=((bd.pose===3)||((j&&(bd.pose===2))&&da()));
let bv=db.Next(bd.pose,j,k,l,m,n,o);
if((bv===bd.pose)){return false;
}if(((bv===2)&&!_33(bd.pose))){(bd.bodyYaw=bd.yaw);
(bd.onEdge=dc());
}
if((bv===3)){_24(bW,bd);
}if(_33(bv)){(bd.pose=bv);
}else{_29(bW,bd);
}(bd.pose=bv);
return true;
}
}
function _29(bW,bd){{if(((bW.liesBackIn>0)&&(bd.pose===3))){(bd.tilts=_56(0,$f((-5)- bd.pitch)));
}(bd.pose=0);
(bd.onEdge=false);
(bd.restingAt=(-1));
}
}
function _2a(bW,bd,dd,de,df,dg){{(bd.bodyYaw=(bd.yaw=dd));
(bd.pose=de);
(bd.onEdge=df);
(bd.restingAt=dg);
if((de===3)){_24(bW,bd);
}}
}
function _2b(bd,cO,q){{(bd.floatAt=cO);
(bd.under=0);
(bd.breath=_4y($f(bd.breath + $f(q / 3))));
}
}
function _2c(bW,bd,dh,q){{if((bW.waterEasesIn>0)){if(dh){(bd.eyesOff=$f(bd.eyesOff + $f(bd.eyeWas - bd.at.y)));
}(bd.eyesOff=$f(bd.eyesOff*_51($f((-q)/ bW.waterEasesIn))));
}
(an.eyeWas=an.at.y);
}
}
function _2d(bW,bd,cO,cP,dk,q){{let di=bd.swimming;
let dj=_3k(bd.at.y,cP,cO,bW.headAboveWater,bW.eyesHigh);
(bd.settledWater=_3s(dk,bd.settledWater,cO,q,bW.waterSettlesIn));
(bd.swimming=(_3n($f(cO - cP),$f(bd.settledWater - cP),di,bW.eyesHigh,bW.swimsFromDeep,bW.swimMargin)&&(di||!dj)));
let dl=((bd.swimming&&!di)&&bd.inAir);
if(dl){(bd.under=_3h(bd.rise));
(bd.floatAt=cO);
}
if(bd.swimming){(bd.inAir=false);
}return((bd.swimming===di)?0:(dl?2:(di?3:1)));
}
}
function _2e(bd,dm){{if((dm<0.4000000059604645)){(bd.under=$f(bd.under + _3c(dm)));
}}
}
function _2f(bW,bd,an,z,x,q){{(bd.breath=_3m(bd.breath,bd.under,q,bW.breathLasts));
if((bd.under>0)){(bd.at=_5y(bd.at,_36(an,z,x)));
}(bd.at.y=_3g(bd.floatAt,bW.headAboveWater,bd.under,bW.eyesHigh));
(bd.stroke=$f(bd.stroke + _3v(bd.under,bd.moving,q)));
}
}
function _2g(bW,bd,z,x,cO,do_,dn,dp,q){{(bd.floatAt=_3q(bd.floatAt,cO,q,bW.swimCalm,bW.headAboveWater));
let cE=_3w(z,x,bW.swimPace,bd.under,bd.breath,dn,bW.floatsUpBy,bW.swimsDownAgainst);
let al=_3x(bW.divesDeepest,do_);
(bd.under=_4w($f(bd.under + $f(cE*q)),0,al));
if((dp>=0)){(bd.under=_4w(dp,0,al));
(bd.breath=1);
}
return $f($f(bd.floatAt + bW.headAboveWater)- bd.under);
}
}
function _2h(bW,bd){{if((bW.stepLong>0)){return $f($f($f(bW.headBobs*bd.moving)*0.5)*$f(1 - _4z($f(6.2831854820251465*bd.footfall))));
}let dq=$f(bd.stroke*2.5999999046325684);
let dr=$f(bW.headBobs*_4t(_5d(dq)));
return((bW.headBobsRound<=0)?dr:_55(dr,$f($f($f(bW.headBobs*bd.moving)*0.5)*$f(1 - _4z($f(2*dq)))),bW.headBobsRound));
}
}
function _2i(bW,bd){{return((bW.landingDips>0)?$f(_2h(bW,bd)+ _4w(bd.dip,(-0.3499999940395355),0.10000000149011612)):_2h(bW,bd));
}
}
function _2j(bW,bd,cP,v,do_,q){{let ds=((bd.at.y<=$f(cP + 0.029999999329447746))||((!bd.inAir&&(bd.rise<=0))&&(bd.at.y<=$f(cP + bW.keepsToGround))));
let aK=_2n(bW,bd,ds,v,do_,q);
if(aK){(bd.rise=bW.jumpSpeed);
}else{if(((ds&&(bW.keepsToGround>0))&&(bd.at.y>cP))){(bd.at.y=cP);
}}if((!ds||(bd.rise>0))){(bd.rise=_3p(bd.rise,q,bW.fallsBy,bW.fallsAtMost));
(bd.at.y=$f(bd.at.y + $f(bd.rise*q)));
}
if((bd.at.y<=cP)){if(bd.inAir){_2m(bW,bd,(-bd.rise));
}(bd.at.y=cP);
(bd.rise=0);
}
(bd.inAir=(bd.at.y>$f(cP + 0.029999999329447746)));
(bd.jumpTop=_56(bd.jumpTop,bd.at.y));
return aK;
}
}
function _2k(bW,bd,q){{if((bW.landingDips>0)){_19($lends(bd,'dip',true),$lends(bd,'dipSpeed',true),q);
}}
}
function _2l(bW,bd,an,bv,cP,du,dt,cJ,q){{if((!dt&&_3e(bd.swimming,bd.inAir,cP,du,an,bd.at.y,bW.scrambleUp))){(bd.at=$copy(bv));
}else{(du=cP);
}_2o(bW,bd,an,cJ,q);
return du;
}
}
function _2m(bW,bd,dv){{(bd.dipSpeed=$f(bd.dipSpeed - $f(_4w(dv,0,9)*bW.landingDips)));
}
}
function _2n(bW,bd,ds,cf,do_,q){{(bd.askedJump=(cf?0:$f(bd.askedJump + q)));
(bd.offGround=(ds?0:$f(bd.offGround + q)));
if(ds){(bd.leapt=false);
}let dw=(ds||(((bW.jumpLateBy>0)&&!bd.leapt)&&(bd.offGround<=bW.jumpLateBy)));
let dx=(cf||((bW.jumpEarlyBy>0)&&(bd.askedJump<=bW.jumpEarlyBy)));
if(((!dw||!dx)||(do_>=0.5))){return false;
}(bd.leapt=true);
(bd.askedJump=1000);
(bd.jumpedFrom=$copy(bd.at));
(bd.jumpTop=bd.at.y);
return true;
}
}
function _2o(bW,bd,an,cJ,q){{if((((bW.stepLong>0)&&(q>0))&&!bd.inAir)){(bd.footfall=_5b($f(bd.footfall + $f(an.magnitude / $f(bW.stepLong + $f($f(bW.stepLongerByPace*an.magnitude)/ q)))),1));
}(bd.stroke=_3f(bd.stroke,an,bd.swimming));
(bd.moving=_3r(bd.moving,cJ,q));
}
}
function _2p(bW,bR,aN,q){{let i=bR.magnitude;
let dy=aN.magnitude;
let dz=((dy<$f(i*0.5))?bW.stopsIn:((i<0.009999999776482582)?bW.startsIn:_55(bW.startsIn,bW.turnsRoundIn,$f($f(1 - $f(_5p(bR,aN)/ _56($f(i*dy),9.999999974752427E-07)))*0.5))));
if((dz<=0)){return aN;
}return _5s(bR,aN,$f($f($f(bW.walkPace*bW.runTimesAsFast)/ dz)*q));
}
}
function _2q(bW,cH,bT){{return(cH?$f(bW.runTimesAsFast*(bT?bW.runLadenShare:1)):1);
}
}
function _2r(bW,bd,dB,q){{let dA=_3j(bd.swimming,dB.hauls,bW.swimPace,dB.strokesHard,bW.swimHardTimesAsFast,dB.wearySlows,dB.weary,bW.walkPace,_2q(bW,dB.runs,dB.laden),dB.going,dB.crouches,bW.wadePace,dB.depth);
let aN=_5w(dB.heading,dA);
if(!bd.inAir){(bd.pace=_2p(bW,bd.pace,aN,q));
(bd.fly=_5x(bd.pace,dB.pushed));
}
else{if(((bW.steersInAir>0)&&(dB.heading.sqrMagnitude>0.009999999776482582))){(bd.fly=_5s(bd.fly,aN,$f(bW.steersInAir*q)));
}(bd.pace=bd.fly);
}
return _5w(bd.fly,q);
}
}
function _2s(E,F,G,H,I,J){{if((((E<=0)||(F<E))||(H>0))){return 1;
}return((G>=E)?_2t(I):J);
}
}
function _2t(cf){{return(Number.isNaN(cf)?30:_4w(cf,4,60));
}
}
function _2u(ay){{(ay=_4y(ay));
return $f($f(ay*ay)*$f(3 - $f(2*ay)));
}
}
function _2v(dC,q){{let cR=_5w(dC,_51($f((-q)/ 0.30000001192092896)));
return((cR.sqrMagnitude<9.999999974752427E-07)?_61():cR);
}
}
function _2w(ax){{return((ax===3)?0.36000001430511475:0);
}
}
function _2x(dD,b){{return(_4t($f(b - dD))<0.3499999940395355);
}
}
function _2y(dF,dE,dD){{(dD.v=0);
{let bC=0.05000000074505806;
for(;(bC<=0.8001000285148621);(bC=$f(bC + 0.05000000074505806))){let bi=dE(bC);
if(($f(dF - bi)>0.4000000059604645)){(dD.v=$f(bC - 0.11999999731779099));
return true;
}
if((_4t($f(bi - dF))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _2z(ax,cY,T){let $1;{return($1=ax,$1===1?(cY?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?T:$throw('SwitchExpressionException'));
}
}
function _30(dH,dG){{return $f(dG + _4w(_50(dG,dH),(-120),120));
}
}
function _31(i,j,k,l,m,n,o){{if(!m){return 0;
}if(((i>=2)&&k)){return 0;
}if(((i===1)&&l)){return 0;
}if(((i===3)&&!o)){return 2;
}if(!j){return i;
}switch(i){
case 0:{return(((k||l)||!n)?(l?0:1):2);
}
case 1:{return((w||!z)?0:2);
}
case 2:{return(A?3:2);
}
default:{return 2;
}
}
}
}
function _32(ax){{return((ax===1)?0.5:1);
}
}
function _33(ax){{return(ax>=2);
}
}
function _34(bI,dI,dJ,cT){{return $f((bI?dI:dJ)*$f(1 + $f(0.25*cT)));
}
}
function _35(dK,cS,q,dL){{return(cS?$f(dK + $f(q / dL)):_56(0,$f(dK - $f(q*0.6000000238418579))));
}
}
function _36(an,z,dM){{return _5w(_5w(an,$f(1 - _4z($f(z*0.01745329238474369)))),_4y(dM));
}
}
function _37(aY){{return new _y().$new_Single_Single_Single(aY.x,0,aY.z);
}
}
function _38(cU,cL,cO,dN,dO,dK){{let bE=$f(_56($f(cO + dN),$f(cU.y - 0.25))+ $f(dK*0.75));
return _5x(new _y().$new_Single_Single_Single(cU.x,$f(bE - dO),cU.z),_5w(cL,_55(0.4000000059604645,0.10000000149011612,dK)));
}
}
function _39(dP,dQ,q){{return _55(dP,dQ,$f(1 - _51($f((-q)/ 0.25))));
}
}
function _3a(cU,cV){{let cL=$copy(_5y(cU,cV));
(cL.y=0);
return((cL.sqrMagnitude>9.999999747378752E-05)?cL.normalized:_5v());
}
}
function _3b(z,dR,dS){{return _4w($f(z - dR),(-80),(dS?40:85));
}
}
function _3c(dT){{return $f(0.4000000059604645 - dT);
}
}
function _3d(i,dU){{return((i - dU)>1.5);
}
}
function _3e(dV,aJ,cP,du,an,aW,dW){{return((dV||($f(du - cP)<_56($f(an.magnitude*1.5),0.019999999552965164)))||((aW>=$f(du - dW))&&aJ));
}
}
function _3f(dX,an,dV){{return $f(dX + $f(an.magnitude*(dV?0.8999999761581421:0.75)));
}
}
function _3g(dY,dN,dZ,dO){{return $f($f($f(dY + dN)- dZ)- dO);
}
}
function _3h(aI){{return _4w($f((-aI)*0.11999999731779099),0,1);
}
}
function _3i(ea,dX){{return $f($f(0.03500000014901161*_5d($f(dX*2.200000047683716)))*(ea?0.30000001192092896:1));
}
}
function _3j(dV,eb,ec,ed,ee,ef,eg,eh,ei,cQ,bR,ej,do_){{return $f(eb*(dV?$f($f(ec*(ed?ee:1))*$f(1 - $f(ef*eg))):_55($f($f($f(eh*ei)*cQ)*bR),ej,_54(0.15000000596046448,1.100000023841858,do_))));
}
}
function _3k(aW,cP,cO,dN,dO){{return(aW>_56($f(cP + 0.029999999329447746),$f($f(cO + dN)- dO)));
}
}
function _3l(az,cB){{return _4w(az,$f((-cB)*0.41999998688697815),$f(cB*0.41999998688697815));
}
}
function _3m(ek,dZ,q,el){{return _4y($f(ek +((dZ>0.05000000074505806)?$f((-q)/ el):$f(q / 3))));
}
}
function _3n(do_,en,dV,dO,eo,em){{if((do_>$f(dO + em))){return true;
}return(en>$f(eo +(dV?(-em):em)));
}
}
function _3o(cK,cL,ep,eq){{return _5x(_5x(new _y().$new_Single_Single_Single(cK.x,0,cK.z),_5w(cL.normalized,ep)),_5w(_60(),eq));
}
}
function _3p(aI,q,bf,al){{return _56($f(aI - $f(bf*q)),(-al));
}
}
function _3q(dY,cO,q,er,dN){{(dY=_55(dY,cO,$f(1 - _51($f((-q)/ _55(0.10000000149011612,1.100000023841858,er))))));
return _56(dY,$f($f(cO - dN)+ 0.05000000074505806));
}
}
function _3r(dP,cJ,q){{return _55(dP,_4y(cJ.magnitude),$f(1 - _51($f((-q)/ 0.25))));
}
}
function _3s(dk,es,cO,q,et){{return(dk?cO:_55(es,cO,$f(1 - _51($f((-q)/ et)))));
}
}
function _3t(eu,cD,cF,cG,bf,al,q){{return _5x(eu,_5w(_5z(cD,cF),$f(_58($f($f(cF - cG)*bf),al)*q)));
}
}
function _3u(eu,bB,cB,cF,cG,bI,ev){{let f=((_4t(eu.x)>bB)||(_4t(eu.z)>$f(cB*0.41999998688697815)));
return(f&&(cF>_56($f(cG +(bI?0:0.14000000059604645)),ev)));
}
}
function _3v(dZ,dP,q){{return $f($f(((dZ>0)?0.5:0.3499999940395355)*$f(1 - dP))*q);
}
}
function _3w(z,x,ec,dZ,ek,dn,ex,ew){{let cE=$f($f(_5d($f(z*0.01745329238474369))*x)*ec);
if(((dZ<=0)&&(z<25))){(cE=0);
}if((ek<=0)){(cE=(-1.600000023841858));
}else{if((dZ>0)){(cE=$f(cE -((cE>0)?ew:ex)));
}}if(dn){(cE=1.2000000476837158);
}return cE;
}
}
function _3x(ey,do_){{return _58(ey,_56(0,$f(do_ - 0.699999988079071)));
}
}
function _3y(dH,cJ,dA){{return _5w(_5g(_5f(0,dH,0),new _y().$new_Single_Single_Single(cJ.x,0,cJ.y)),dA);
}
}
function _3z(V,Q){{for(let X of V){{if((X.id===Q)){return X.asks;
}}}
return false;
}
}
function _40(V,Q){{for(let X of V){{if((X.id===Q)){return true;
}}}
return false;
}
}
function _41(ez){{return _55(4,8,$f($f(ez - 15)/ 15));
}
}
function _42(eA){{return((eA&8)!==0);
}
}
function _43(eB,Y,eC,eD){{return(((eB|(Y?8:0))|(eC?16:0))|(eD?32:0));
}
}
function _44(eA){{return((eA&32)!==0);
}
}
function _45(eA){{return((eA&16)!==0);
}
}
function _46(B,an,eE,eG,eJ,ar){{let aG=new _x().$new($f(B.x - eE.x),$f(B.z - eE.z));
let bf=new _x().$new(an.x,an.z);
let di=aG.magnitude;
let eF=bf.sqrMagnitude;
if((((eG<=0)||(eF<1.000000013351432E-10))||(_5h(aG,bf)>=0))){return an;
}let eH=_4y($f((-_5h(aG,bf))/ eF));
let bb=_5k(aG,_5j(bf,eH)).magnitude;
let eI=_58(eG,$f(di + eJ));
if((bb>=$f(eI - 9.999999747378752E-06))){return an;
}(ar.met=true);
let bO=((di>9.999999747378752E-05)?_5n(aG,di):_5l(bf.normalized));
let eK=new _x().$new(bO.y,(-bO.x));
let bR=bf.magnitude;
let eL=_5h(bf,eK);
if(((ar.side===0)||(!ar.turned&&(_4t(eL)>$f(0.30000001192092896*bR))))){(ar.side=((eL<0)?(-1):1));
}if(($f(eL*$f(ar.side))<$f(0.800000011920929*bR))){(eL=$f($f(0.800000011920929*bR)*$f(ar.side)));
}let M=_5k(aG,_5j(eK,eL));
if((M.magnitude<eI)){(M=_5j(M.normalized,eI));
}let eM=_5m(M,aG);
let al=_56(bR,((di<eG)?eJ:0));
if((eM.magnitude>al)){(eM=_5j(eM.normalized,al));
}return new _y().$new_Single_Single_Single(eM.x,an.y,eM.y);
}
}
function _47(eN){{return $f(0.46000000834465027*_4y($f(2 - eN)));
}
}
function _48(T,eN){{let eO=_5e(_56(0,$f(0.5625 - $f(T*T))));
let eP=$f(0.5600000023841858*_58(1,$f(eO / 0.75)));
return((eN<=1)?_55($f($f(eO + 0.11999999731779099)+ 0.03999999910593033),eP,eN):$f(eP*_56(0,$f(2 - eN))));
}
}
function _49(co){{let ak=$lower($trim(co,[46,44,63,33,59,58]));
for(let cs of ak.split($char(45))){{if(((cs.length>0)&&((((_6h.indexOf(cs)>0)||(_6i.indexOf(cs)>1))||(cs==="hundred"))||(cs==="thousand")))){return true;
}}}
return false;
}
}
function _4a(eQ,eR){let $1;{let aM=(-1);
let dZ=0;
{let P=0;
for(;(P<eQ.canopies.length);(P=(P + 1|0))){let cu=$at(eQ.canopies,P);
if(($at(cu,1)<($at(eR,1)+ 1))){continue;
}let cX=_4b(((1.25 -(_4i(($at(cu,0)- $at(eR,0)),($at(cu,2)- $at(eR,2)))/ $at(cu,3)))/ 0.65));
if((cX>dZ)){($1=[P,cX],(aM=$1[0]),(dZ=$1[1]));
}}
}
return [aM,dZ];
}
}
function _4b(aY){{return Math.max(0,Math.min(1,aY));
}
}
function _4c(ar,aV,aU,eS,eT){let $1;{let ax=ar.Inside(aV);
let aw=ar.Inside(aU);
($1=[0,1],(eS.v=$1[0]),(eT.v=$1[1]));
{let P=0;
for(;(P<3);(P=(P + 1|0))){let eU=((P===1)?(-0.3):(-$at(ar.size,P)));
let eV=$at(ar.size,P);
let bC=($at(aw,P)- $at(ax,P));
if((Math.abs(bC)<1E-06)){if((($at(ax,P)<eU)||($at(ax,P)>eV))){return false;
}continue;
}
let bd=((eU - $at(ax,P))/ bC);
let g=((eV - $at(ax,P))/ bC);
(eS.v=Math.max(eS.v,Math.min(bd,g)));
(eT.v=Math.min(eT.v,Math.max(bd,g)));
}
}
return(eS.v<eT.v);
}
}
function _4d(eW){{return(16000*Math.pow(0.02812499925494194,eW));
}
}
function _4e(ar,ax){{let aM=9;
for(let bC of ar.doors){{(aM=Math.min(aM,_4h(bC,ax)));
}}
return bt;
}
}
function _4f(eQ,eR,B){let $1,$2,$3;{let eX=0;
for(let ar of eQ.rooms){{let eS,eT;if(!($3=_4c(ar,eR,B,($1={v:null}),($2={v:null})),(eS=$1.v),(eT=$2.v),$3)){continue;
}for(let g of [eS,eT]){{if(((g<=0)||(g>=1))){continue;
}let eY=_4e(ar,[($at(eR,0)+(($at(B,0)- $at(eR,0))*g)),($at(eR,1)+(($at(B,1)- $at(eR,1))*g)),($at(eR,2)+(($at(B,2)- $at(eR,2))*g))]);
if(ar.Holds(eR)){(eY=Math.min(eY,_4e(ar,eR)));
}(eX=(eX +(0.35 +(0.65*_4b(((eY - 0.8)/ 2.6))))));
}
}
if(((eX*0.75)>=1)){return 1;
}}
}
return(eX*0.75);
}
}
function _4g(bp,bP,bC,cF){{if((bC>=bP)){return 0;
}let df=_4b(((bC -(bP*0.6))/(bP*0.4)));
return(((bC<=bp)?1:Math.pow((bp / bC),cF))*(1 -((df*df)*(3 -(2*df)))));
}
}
function _4h(aV,aU){{return Math.sqrt((((($at(aV,0)- $at(aU,0))*($at(aV,0)- $at(aU,0)))+(($at(aV,1)- $at(aU,1))*($at(aV,1)- $at(aU,1))))+(($at(aV,2)- $at(aU,2))*($at(aV,2)- $at(aU,2)))));
}
}
function _4i(ay,az){{return Math.sqrt(((ay*ay)+(az*az)));
}
}
function _4j(eW){{return Math.pow(10,(((-12)*eW)/ 20));
}
}
function _4k(fb,eQ,eR,i){let $7,$8,$9;{let eZ,dZ;const fa=(P,fd,fe,cX)=>{let $1,$2,$3,$4,$5,$6;{let bd=$at(fb.sounds,P);
let eG=(bd.place==="round");
let fc=(eG||(bd.place==="canopy"));
let B=(eG?eR:_4o(fb,bd,fd,(fe??new _t()),eR,eZ,eQ));
if((B==null)){return;
}let cn=((((bd.level*cX)*((($1=fe)==null?null:$1.loud)??1))*(fc?(eG?1:dZ):_4g(bd.near,bd.far,_4h(B,eR),bd.steep)))*(bd.wind?_4s(i.clock):1));
if((cn<0.004)){return;
}let eW=(fc?(ff?0.75:0):_4f(eQ,eR,B));
let fg=(((!ff&&(eZ>=0))&&!fc)&&(_4i(($at(B,0)- $at($at(eQ.canopies,eZ),0)),($at(B,2)- $at($at(eQ.canopies,eZ),2)))<$at($at(eQ.canopies,eZ),3)));
(cn=(cn*(_4j(eW)*(fg?(1 +(0.25*dZ)):1))));
if((cn<0.004)){return;
}let fh=(fc?0:(ff?0.12:(0.06 +((fg?0.3:0.1)*dZ))));
aa.push(($2=new _u(),($2.sound=P),($2.spot=fd),($2.k=((($3=fe)==null?null:$3.k)??0n)),($2.stroke=(fe !=null)),($2.clip=bd.clip),($2.at=B),($2.loud=cn),($2.dull=eW),($2.wet=fh),($2.start=((($4=fe)==null?null:$4.start)??0)),($2.pitch=((($5=fe)==null?null:$5.pitch)??1)),($2.take=((($6=fe)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_4a(eQ,eR),(eZ=$7[0]),(dZ=$7[1]));
let ff=$list(eQ.rooms).some((v)=>((ar)=>{{return ar.Holds(eR);
}
})(v));
let aa=[];
{let P=0;
for(;(P<fb.sounds.length);(P=(P + 1|0))){let bd=$at(fb.sounds,P);
if((bd.walks !=null)){continue;
}let fi=fb.clips.get(bd.clip);
if(!Number.isNaN(bd.when)){let aO;let fj=(($8=i.evening,($8 !=null&&((aO=$8),true)))?(aO - bd.when):(-Infinity));
if(((fj>(-0.25))&&(fj<$at($at(fi.takes,0),1)))){fa(P,0,($9=new _t(),($9.k=BigInt(i.jumps)),($9.start=(i.clock - fj)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let fd=0;
for(;(fd<bd.Spots);(fd=(fd + 1|0))){if(fi.Loops){fa(P,fd,null,(_4p(bd.hours,i.hour)*((bd.wet !=null)?($at(bd.wet,0)+(($at(bd.wet,1)- $at(bd.wet,0))*i.wet)):1)));
continue;
}
let fk=($most($list(fi.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let bc of _4q(fb,P,fd,(i.clock - fk),(i.clock + 0.25),i)){{if(((bc.start +($at($at(fi.takes,bc.take),1)/ bc.pitch))>i.clock)){fa(P,fd,bc,1);
}}}
}
}
}
}
return $list($list($then($order(aN,((bD)=>{{return bD.loud;
}
}),-1),((bD)=>{{return bD.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _4l(fl,aV,aU,fm){{{let bi=(((((((Math.imul((fl>>>0),374761393)>>>0)^(Math.imul((aV>>>0),668265263)>>>0))>>>0)^(Math.imul((aU>>>0),1274126177)>>>0))>>>0)^(Math.imul((fm>>>0),1103515245)>>>0))>>>0);
(bi=(Math.imul(((bi ^(bi>>>15))>>>0),2246822519)>>>0));
(bi=(Math.imul(((bi ^(bi>>>13))>>>0),3266489917)>>>0));
return(((bi ^(bi>>>16))>>>0)/ 4294967296);
}
}
}
function _4m(A,ax){let $1;{let aM=$at(A,0);
let bb=Infinity;
{let P=1;
for(;(P<A.length);(P=(P + 1|0))){let aV=$at(A,(P - 1|0));
let aU=$at(A,P);
let ay=($at(aU,0)- $at(aV,0));
let aW=($at(aU,1)- $at(aV,1));
let az=($at(aU,2)- $at(aV,2));
let fn=((ay*ay)+(az*az));
let g=_4b((((($at(ax,0)- $at(aV,0))*ay)+(($at(ax,2)- $at(aV,2))*az))/((fn===0)?1:fn)));
let aw=[($at(aV,0)+(ay*g)),($at(aV,1)+(aW*g)),($at(aV,2)+(az*g))];
let fo=_4h(aw,ax);
if((fo<bb)){($1=[aw,fo],(aM=$1[0]),(bb=$1[1]));
}}
}
return bt;
}
}
function _4n(A,ax){{return _4h(_4m(A,ax),ax);
}
}
function _4o(fb,bd,fd,dX,eR,eZ,eQ){{if((bd.at !=null)){return $at(bd.at,fd);
}if((bd.line !=null)){return _4m(bd.line,eR);
}if((bd.paths !=null)){let aV=$at($at(bd.paths,fd),0);
let aU=$at($at(bd.paths,fd),1);
return [($at(aV,0)+(($at(aU,0)- $at(aV,0))*dX.along)),($at(aV,1)+(($at(aU,1)- $at(aV,1))*dX.along)),($at(aV,2)+(($at(aU,2)- $at(aV,2))*dX.along))];
}
if((eZ<0)){return null;
}let cu=$at(eQ.canopies,eZ);
if((bd.place !=="rim")){return [($at(cu,0)+(($at(eR,0)- $at(cu,0))*0.6)),$at(cu,1),($at(cu,2)+(($at(eR,2)- $at(cu,2))*0.6))];
}let bQ=(Math.atan2(($at(eR,2)- $at(cu,2)),($at(eR,0)- $at(cu,0)))+(2.4*(_4r(fb.seed,BigInt(eZ),dX.k,9)- 0.5)));
return [($at(cu,0)+(Math.cos(bQ)*$at(cu,3))),($at(eR,1)- 1.4),($at(cu,2)+(Math.sin(bQ)*$at(cu,3)))];
}
}
function _4p(fp,fq){{if((fp==null)){return 1;
}let bi=(((fq % 24)+ 24)% 24);
{let P=0;
for(;(P<fp.length);(P=(P + 1|0))){let aV=$at(fp,P);
let aU=$at(fp,$rem((P + 1|0),fp.length));
let fk=((($at(aU,0)- $at(aV,0))+ 24)% 24);
let aO=(((bi - $at(aV,0))+ 24)% 24);
if((fk===0)){(fk=24);
}if((aO<=fk)){return($at(aV,1)+((($at(aU,1)- $at(aV,1))*aO)/ fk));
}}
}
return 0;
}
}
function _4q(fb,P,fd,aG,M,i){let $1,$2;{let bd=$at(fb.sounds,P);
let fr=[];
let bu=BigInt((Math.imul(P,97)+ fd|0));
let fs=(($1=bd.paths)==null?null:$at($1,fd));
let bD=((fs !=null)?(_4h($at(fs,0),$at(fs,1))/ bd.pace):((bd.bout !=null)?$at(bd.bout,0):0));
let eG=((bD>0)?(bD +((bd.rests>=0)?bd.rests:$at(bd.bout,1))):0);
let cX=((_4p(bd.hours,i.hour)*((bd.wet !=null)?($at(bd.wet,0)+(($at(bd.wet,1)- $at(bd.wet,0))*i.wet)):1))*(bd.stirred?i.stirred:1));
let bB=(fb.clips.get(bd.clip).takes.length>>1);
let ft=((bd.pitch !=null)?$at(bd.pitch,0):0.95);
let bh=((bd.pitch !=null)?$at(bd.pitch,1):1.06);
{let bc=$l($dl(Math.floor((aG / bd.every)))- 1n);
for(;((Number(bc)*bd.every)<=M);(bc=$l(bc + 1n))){let fu=((Number(bc)+(bd.loose*_4r(fb.seed,bu,bc,1)))*bd.every);
if(((fu<aG)||(fu>M))){continue;
}let eF=0;
let fv=_4r(fb.seed,bu,bc,2);
if((eG>0)){let fw=(fu +(eG*_4r(fb.seed,bu,0n,3)));
let fx=$dl(Math.floor((fw / eG)));
(eF=((fw -(Number(fx)*eG))/ bD));
if((eF>1)){continue;
}if((_4r(fb.seed,bu,fx,4)<0.5)){(eF=(1 - eF));
}(fv=_4r(fb.seed,bu,fx,5));
}
if((fv>=cX)){continue;
}fr.push(($2=new _t(),($2.spot=fd),($2.k=bc),($2.start=fu),($2.along=eF),($2.take=((bB>0)?(Math.imul(Number(BigInt.asIntN(32,(bc&1n))),bB)+ $i(Math.floor((_4r(fb.seed,bu,bc,6)*bB)))|0):0)),($2.pitch=(ft +((bh - ft)*_4r(fb.seed,bu,bc,7)))),($2.loud=(0.72 +(0.28*_4r(fb.seed,bu,bc,8)))),$2));
}
}
return fr;
}
}
function _4r(fl,aV,aU,fm){{return _4l(fl,Number(BigInt.asIntN(32,aV)),Number(BigInt.asIntN(32,aU)),fm);
}
}
function _4s(fy){{return((0.62 +(0.24*Math.sin(((fy*0.19)+(1.7*Math.sin((fy*0.037)))))))+(0.14*Math.sin(((fy*0.43)+ 2))));
}
}
function _4t(au){{return Math.abs(au);
}
}
function _4u(aW,ay){{return $f(Math.atan2(aW,ay));
}
}
function _4v(au){{return $f(Math.ceil(au));
}
}
function _4w(fz,fA,fB){{if((fz<fA)){(fz=fA);
}else{if((fz>fB)){(fz=fB);
}}return fz;
}
}
function _4x(fz,fA,fB){{if((fz<fA)){(fz=fA);
}else{if((fz>fB)){(fz=fB);
}}return fz;
}
}
function _4y(fz){{if((fz<0)){return 0;
}if((fz>1)){return 1;
}return fz;
}
}
function _4z(au){{return $f(Math.cos(au));
}
}
function _50(fE,fD){{let fC=_5b($f(fD - fE),360);
if((fC>180)){(fC=$f(fC - 360));
}return fC;
}
}
function _51(fF){{return $f(Math.exp(fF));
}
}
function _52(au){{return $f(Math.floor(au));
}
}
function _53(fz){{return((fz<=0.040449999272823334)?$f(fz / 12.920000076293945):_5a($f($f(fz + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _54(aV,aU,fz){{return((aV !==aU)?_4y($f($f(fz - aV)/ $f(aU - aV))):0);
}
}
function _55(aV,aU,g){{return $f(aV + $f($f(aU - aV)*_4y(g)));
}
}
function _56(aV,aU){{return((aV>aU)?aV:aU);
}
}
function _57(aV,aU){{return((aV>aU)?aV:aU);
}
}
function _58(aV,aU){{return((aV<aU)?aV:aU);
}
}
function _59(fE,fD,fG){{return((_4t($f(fD - fE))<=fG)?fD:$f(fE + $f(_5c($f(fD - fE))*fG)));
}
}
function _5a(au,ax){{return $f(Math.pow(au,ax));
}
}
function _5b(g,cB){{return _4w($f(g - $f(_52($f(g / cB))*cB)),0,cB);
}
}
function _5c(au){{return((au>=0)?1:(-1));
}
}
function _5d(au){{return $f(Math.sin(au));
}
}
function _5e(au){{return $f(Math.sqrt(au));
}
}
function _5f(ay,aW,az){{let fH=$f($f(ay*0.01745329238474369)*0.5);
let fI=$f($f(aW*0.01745329238474369)*0.5);
let fJ=$f($f(az*0.01745329238474369)*0.5);
let fK=_5d(fH);
let fL=_4z(fH);
let fM=_5d(fI);
let fN=_4z(fI);
let fO=_5d(fJ);
let fP=_4z(fJ);
return new _w().$new($f($f($f(fN*fK)*fP)+ $f($f(fM*fL)*fO)),$f($f($f(fM*fL)*fP)- $f($f(fN*fK)*fO)),$f($f($f(fN*fL)*fO)- $f($f(fM*fK)*fP)),$f($f($f(fN*fL)*fP)+ $f($f(fM*fK)*fO)));
}
}
function _5g(fQ,ga){{let ay=$f(fQ.x*2);
let aW=$f(fQ.y*2);
let az=$f(fQ.z*2);
let fR=$f(fQ.x*ay);
let fS=$f(fQ.y*aW);
let fT=$f(fQ.z*az);
let fU=$f(fQ.x*aW);
let fV=$f(fQ.x*az);
let fW=$f(fQ.y*az);
let fX=$f(fQ.w*ay);
let fY=$f(fQ.w*aW);
let fZ=$f(fQ.w*az);
return new _y().$new_Single_Single_Single($f($f($f($f(1 - $f(fS + fT))*ga.x)+ $f($f(fU - fZ)*ga.y))+ $f($f(fV + fY)*ga.z)),$f($f($f($f(fU + fZ)*ga.x)+ $f($f(1 - $f(fR + fT))*ga.y))+ $f($f(fW - fX)*ga.z)),$f($f($f($f(fV - fY)*ga.x)+ $f($f(fW + fX)*ga.y))+ $f($f(1 - $f(fR + fS))*ga.z)));
}
}
function _5h(gb,gc){{return $f($f(gb.x*gc.x)+ $f(gb.y*gc.y));
}
}
function _5i(aV,aU,g){{(g=_4y(g));
return new _x().$new($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)));
}
}
function _5j(aV,bC){{return new _x().$new($f(aV.x*bC),$f(aV.y*bC));
}
}
function _5k(aV,aU){{return new _x().$new($f(aV.x + aU.x),$f(aV.y + aU.y));
}
}
function _5l(aV){{return new _x().$new((-aV.x),(-aV.y));
}
}
function _5m(aV,aU){{return new _x().$new($f(aV.x - aU.x),$f(aV.y - aU.y));
}
}
function _5n(aV,bC){{return new _x().$new($f(aV.x / bC),$f(aV.y / bC));
}
}
function _5o(){{return new _x().$new(0,0);
}
}
function _5p(gb,gc){{return $f($f($f(gb.x*gc.x)+ $f(gb.y*gc.y))+ $f(gb.z*gc.z));
}
}
function _5q(aV,aU,g){{(g=_4y(g));
return new _y().$new_Single_Single_Single($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)),$f(aV.z + $f($f(aU.z - aV.z)*g)));
}
}
function _5r(gd){{return $f(Math.sqrt($f($f($f(gd.x*gd.x)+ $f(gd.y*gd.y))+ $f(gd.z*gd.z))));
}
}
function _5s(fE,fD,ge){{let ay=$f(fD.x - fE.x);
let aW=$f(fD.y - fE.y);
let az=$f(fD.z - fE.z);
let bP=$f($f($f(ay*ay)+ $f(aW*aW))+ $f(az*az));
if(((bP===0)||((ge>=0)&&(bP<=$f(ge*ge))))){return fD;
}let gf=$f(Math.sqrt(bP));
return new _y().$new_Single_Single_Single($f(fE.x + $f($f(ay / gf)*ge)),$f(fE.y + $f($f(aW / gf)*ge)),$f(fE.z + $f($f(az / gf)*ge)));
}
}
function _5t(fz){{let aX=_5r(fz);
return((aX>9.999999747378752E-06)?_5z(fz,aX):_61());
}
}
function _5u(){{return new _y().$new_Single_Single_Single(0,(-1),0);
}
}
function _5v(){{return new _y().$new_Single_Single_Single(0,0,1);
}
}
function _5w(aV,bC){{return new _y().$new_Single_Single_Single($f(aV.x*bC),$f(aV.y*bC),$f(aV.z*bC));
}
}
function _5x(aV,aU){{return new _y().$new_Single_Single_Single($f(aV.x + aU.x),$f(aV.y + aU.y),$f(aV.z + aU.z));
}
}
function _5y(aV,aU){{return new _y().$new_Single_Single_Single($f(aV.x - aU.x),$f(aV.y - aU.y),$f(aV.z - aU.z));
}
}
function _5z(aV,bC){{return new _y().$new_Single_Single_Single($f(aV.x / bC),$f(aV.y / bC),$f(aV.z / bC));
}
}
function _60(){{return new _y().$new_Single_Single_Single(0,1,0);
}
}
function _61(){{return new _y().$new_Single_Single_Single(0,0,0);
}
}
function _62(eF,gh){{let eU=0;
let eV=(eF.length - 1|0);
{while((((eV - eU|0)>1))){let gg=((eU + eV|0)/ 2|0);
if(($at(eF,gg)<=gh)){(eU=gg);
}else{(eV=gg);
}}
}
let bY=$f($at(eF,eV)- $at(eF,eU));
return [eU,((bY>9.999999747378752E-06)?$f($f(gh - $at(eF,eU))/ bY):0)];
}
}
function _63(aV,aU){{return $f($f(_56(aV,aU)+ 0.05000000074505806)/ $f(_58(aV,aU)+ 0.05000000074505806));
}
}
function _64(A,d){let $1,$2;{let gi=new _10();
let aa=A.words;
let gj=A.wide;
let gk=A.space;
let cR=(-gk);
for(let gl of gj){{(cR=$f(cR + $f(gl + gk)));
}}
let ay=0;
let gm=(-1);
let co=0;
let gn=0;
let go=0;
let gp=0;
{let P=0;
for(;(P<aa.length);(P=(P + 1|0))){let gq=((P>0)&&_67($at(aa,(P - 1|0))));
if(gq){(gn=(gn + 1|0));
}if((((gm<0)||($f($f(ay + gk)+ $at(gj,P))>d))||((gq&&(ay>$f(d*0.44999998807907104)))&&(cR>$f(d*0.30000001192092896))))){if(((gm>=0)&&gq)){(go=(go + 1|0));
}(gm=(gm + 1|0));
gi.rows.push(0);
(ay=(-gk));
(gp=0);
}
(ay=$f(ay + gk));
let gr=((_1l($at(aa,P))>0)?co:_57(0,(co - 1|0)));
gi.parts.push(($1=new _13(),($1.row=gm),($1.word=gr),($1.from=ay),($1.to=$f(ay + $at(gj,P))),$1));
if((A.advance==null)){(ay=$f(ay + $at(gj,P)));
}else{for(let cu of $chars($at(aa,P))){{gi.letters.push(($2=new _11(),($2.c=cu),($2.x=ay),($2.row=gm),($2.word=gr),($2.part=P),$2));
(ay=$f(ay + A.advance(cu)));
}
}
}$put(gi.rows,gm,ay);
(cR=$f(cR - $f($at(gj,P)+ gk)));
(gp=(gp + 1|0));
if((_1l($at(aa,P))>0)){(co=(co + 1|0));
}}
}
(gi.lines=gi.rows.length);
for(let ar of gi.rows){{(gi.wide=_56(gi.wide,ar));
}}
if((gi.lines>1)){(gi.uneven=$f($f(_56(0,$f(0.550000011920929 - $f($back(gi.rows,1,$at)/ gi.wide)))+((gp<2)?0.30000001192092896:0))+(((gn>0)&&(go===0))?0.25:0)));
}return gi;
}
}
function _65(gh,bH,aA){{let bc=$at(_6j,_4x(aA,0,(_6j.length - 1|0)));
return _4w($f($f(0.05999999865889549*bc)/ $f($f(2*_56(gh,0.10000000149011612))*bH)),_58($f(0.026000000536441803*bc),0.05000000074505806),0.05000000074505806);
}
}
function _66(gs,gt){{return _56(0.004000000189989805,$f($f($f(gs + 0.05000000074505806)/ $at(_6k,_4x(gt,0,(_6k.length - 1|0))))- 0.05000000074505806));
}
}
function _67(co){let $1;{return($1=$back(co,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _68(cb,h){{return $f($f(h + $f($f(cb.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _69(cu){{return $f($f($f(0.2125999927520752*cu.linear.r)+ $f(0.7152000069618225*cu.linear.g))+ $f(0.0722000002861023*cu.linear.b));
}
}
function _6a(ce,gu){let $1;{let gl=($1=new _12(),($1.words=ce.split($char(32)).filter((v)=>v)),($1.space=$f(gu(32)*1.100000023841858)),($1.advance=gu),$1);
(gl.wide=$made(gl.words.length,()=>0));
{let P=0;
for(;(P<gl.words.length);(P=(P + 1|0))){for(let cu of $chars($at(gl.words,P))){{$put(gl.wide,P,$f($at(gl.wide,P)+ gu(cu)));
}}
}}
return gl;
}
}
function _6b(A,al){{const fa=(d)=>{{let aU=_64(A,d);
if(((aU.wide<=$f(_56(al,gv)+ 9.999999747378752E-05))&&!aa.some((v)=>((aZ)=>{{return((aZ.lines===aU.lines)&&(_4t($f(aZ.wide - aU.wide))<0.0010000000474974513));
}
})(v)))){aN.push(ap);
}return;
}
};
let aa=[];
let gv=0;
let fn=_64(A,1000000).wide;
for(let gl of A.wide){{(gv=_56(gv,gl));
}}
for(let D of _6l){{let dp=_56(gv,_58(D,al));
fa($f(dp + 0.0010000000474974513));
fa($f(_56(gv,_58(dp,$f($f(fn / _4v($f(fn / dp)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return aN;
}
}
function _6c(cb,al,gu){{return _6b(_6a(cb,gu),al);
}
}
function _6d(aV,bk){{let bd=0;
for(let aU of bk){{if(((_4t($f(aV.x - aU.x))<$f($f(aV.w + aU.w)- 9.999999974752427E-07))&&(_4t($f(aV.y - aU.y))<$f($f(aV.h + aU.h)- 9.999999974752427E-07)))){(bd=$f(bd + $f($f(aV.Over(aU)*aU.much)+ 9.999999974752427E-07)));
}}}
return an;
}
}
function _6e(aV,ak,aU,bA){let $1,$2,$3;{return(($f(aV - ak)>=$f($f(aU + bA)- 9.999999747378752E-06))?($1=new _15(),($1.s=1),($1.gap=_56(0,$f($f($f(aV - ak)- aU)- bA))),$1):(($f(aV + ak)<=$f($f(aU - bA)+ 9.999999747378752E-06))?($2=new _15(),($2.s=(-1)),($2.gap=_56(0,$f($f($f(aU - bA)- aV)- ak))),$2):($3=new _15(),($3.gap=$f($f(aV - aU)/ bA)),$3)));
}
}
let _6f=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let _6g=new _7();
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _6h=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _6i=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _6j=[1,1.2000000476837158,1.4500000476837158,1.75];
let _6k=[10.5,13,17];
let _6l=[5,6.5,8,9.5,11,13,15,17.5,20];
let _6m=new _x().$new(0.10000000149011612,0.12999999523162842);
let _6n=new _x().$new(0.12999999523162842,0.17000000178813934);
let _6o=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1l,Beats:_1g,Seconds:_1i};
export const TownHearing$={Most:12,Salted:97,Luck:_4l,ShareAt:_4p,Fall:_4g,Cutoff:_4d,CapOver:_4a,OffLine:_4n,Strokes:_4q,Heard:_4k};
export const TownShape_Room$={make:(...a)=>new _o().$new(...a),fresh:()=>new _o()};
export const SittingAsks$={fresh:()=>new _i()};
export const SitTogether$={make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _e()};
export const SitAsked$={fresh:()=>new _f()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_43,Roused:_44,Asks:_42,Told:_45};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _6j;},get Contrast(){return _6k;},Several_String_Single_FuncOfCharSingle:_6c,Several_Line_Single:_6b,Lasts:_68,CapitalAt:_65,LightOf:_69,Against:_63,Darkest:_66};
export const WordsLaid_Line$={fresh:()=>new _12()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _6m;},get Skull(){return _6n;},fresh:()=>new _14()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _16().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _16()};
export const PersonTurns$={Soft:_2u};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_48,fresh:()=>new _j()};
export const WalkedLine$={At:_62};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1b,GivesTo:_1a};
export const Color$={fresh:()=>new _v()};
export const Vector3$={fresh:()=>new _y()};
export const OneBody$={Numbers:_1o,Ladders:_1m};
export const LadderWalk$={fresh:()=>new _a()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_2r,Goes:_2l,Moves:_2o,Leaps:_2n,Falls:_2j,Lands:_2m,Gives:_2k,Eyes:_2i};
export const OwnWalk_Seen$={fresh:()=>new _d()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2d,Sinks:_2g,RoofAt:_2e,Settles:_2f,Eases:_2c,Dry:_2b};
export const OwnFall$={Pushed:_21,Staggers:_22,Lies:_20};
export const KnockedDown$={fresh:()=>new _8()};
export const OwnRest$={StandsUp:_29,Rises:_27,Looks:_25,Settles:_28,Takes:_2a,Lowers:_26};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_33,Pace:_32,EdgeAt:_2y,CanLie:_2x};
export const SailorSums$={Afloat:_3i};
export const OwnHang$={Step:_23};
export const OwnDeck$={Walks:_1t,Slides:_1r,Keeps:_1q};
export const OwnDive$={DeepEnough:_1v,OffLand:_1z,Begins:_1u,Falls:_1w,Glides:_1x};
export const TownStride$={Slope:55,make:(...a)=>new _s().$new(...a),fresh:()=>new _s()};
export const Vector2$={fresh:()=>new _x()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _m()};
export const TownShape$={fresh:()=>new _n()};
export const TownSounds$={fresh:()=>new _p()};
export const TownSounds_Clip$={fresh:()=>new _q()};
export const TownSounds_Sound$={fresh:()=>new _r()};
