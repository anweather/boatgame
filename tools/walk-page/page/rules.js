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
constructor(){this.askedJump=1000;this.at=new _16();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _16();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _16();this.floatAt=0;this.fly=new _16();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _16();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _16();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _16();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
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
}let l=((i&&(e>9.999999747378752E-05))?_5h($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _5(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
}
class _4{
constructor(){this.high=0;this.landed=0;this.side=0;}
$copy(){const o=new _4();o.high=this.high;o.landed=this.landed;o.side=this.side;return o;}
$set(o){this.high=o.high;this.landed=o.landed;this.side=o.side;}
}
class _5{
constructor(){this.along=0;this.lands=false;this.side=0;this.sideways=0;}
$copy(){const o=new _5();o.along=this.along;o.lands=this.lands;o.side=this.side;o.sideways=this.sideways;return o;}
$set(o){this.along=o.along;this.lands=o.lands;this.side=o.side;this.sideways=o.sideways;}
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
constructor(){this.before=new _16();this.faces=new _16();this.foot=new _16();this.head=new _16();this.past=new _16();this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _6l(this.head,this.foot).normalized;
}
}
$new(m,n,o,p,q,r){{(this.foot=m);
(this.head=n);
(this.faces=new _16().$new_Single_Single_Single(o.x,0,o.z).normalized);
(this.wide=p);
(this.before=q);
(this.past=r);
}
return this;}
FeetAt(s){{return _6l(this.On(s),_6j(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_6l(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1;{return _6k(this.foot,_6j(this.Along,_5h(s,0,($1=_6l(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
}
}
}
class _9{
constructor(){this.at=new _16();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _9();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _a{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _b{
constructor(){this.asked=0;this.why="";}
}
class _c{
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
Next(u,v,w,x,y,z,A){let $1;{return($1=_3i(u,v,w,x,y,z,A),(this.Down?3:$1));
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
class _d{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _e{
constructor(){this.At=0;this.Climbing=false;this.On=new _8();this.cameOffTheFloor=false;this.pace=new _d();this.since=0.3499999940395355;}
Climbs(G,H,I,J,e){let $1,$2,$3,$4,$5,$6;{if(!this.Climbing){return 0;
}if((J||!(I<2))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(Math.abs(G)>=0.10000000149011612)));
let K=(this.cameOffTheFloor?(-Math.abs(G)):((Math.abs(G)<0.10000000149011612)?0:((H>32)?(-G):G)));
(this.At=$f(this.At + $f($f(K*_1w(this.pace,K,(I>0),this.At))*e)));
if(((K>0)&&(this.At>=($1=this.On,($2=_6l($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((K<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($3=this.On,($4=_6l($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))*0.5)))))){return this.Off(2);
}(this.At=_5h(this.At,0,($5=this.On,($6=_6l($5.head,$5.foot),$f(Math.sqrt($f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(F){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_5h(this.At,0,($1=this.On,($2=_6l($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return F;
}
}
Onto(F){let $1;{return($1=F,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(L,M,N){let $1;{(this.On=L);
(this.At=_5h(M,0,($1=_6l(L.head,L.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
(this.cameOffTheFloor=N);
(this.Climbing=true);
}
}
}
class _f{
constructor(){}
}
class _g{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _h{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _16();this.laden=false;this.pushed=new _16();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _h();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _i{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(O,P,Q,R,S,T,U,V,W,X){let $1;{let Y=_39(O,P,Q,R,U,X);
(T=((0>T)?0:T));
if((Y<=1)){if((this.Pace>1)){(this.Stopped=(((R>0)&&(P>=O))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(S !==0))){if(!this.Held){(this.Stopped=S);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(Y - 1)*T)/ 3)),((Y<$1)?Y:$1)));
}}let Z=(V +(this.Pace*T));
if(((this.Pace>1)&&(Z>=W))){(Z=W);
if((Q>=O)){_1t("a night slept");
}(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(Z - V));
return Z;
}
}
}
class _j{
constructor(){this.front=3.4028234663852886E+38;this.many=0;}
At(f){{if(!(this.front<47)){return 0;
}let r=$f(this.front - f);
return $f(_5j($f(r / 7))*_5j($f($f(40 - r)/ 18)));
}
}
Begin(){{if((this.front<47)){return;
}(this.front=(-66));
(this.many=(this.many + 1|0));
}
}
get Blows(){{return(this.front<47);
}
}
get Coming(){{return(((this.front<47)&&(this.front>(-13)))&&(this.front<28));
}
}
get Here(){{return this.At(0);
}
}
Step(e){{if((this.front<47)){(this.front=$f(this.front + $f(9.5*e)));
}}
}
}
class _k{
constructor(){this.a=new _16();this.across=new _15();this.at=$made(6,()=>0);this.b=new _16();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _15();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5j($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _5h(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(aa,f,g){{let ab=$f(aa.x - this.a.x);
let ac=$f(aa.z - this.a.z);
(f.v=$f($f(ab*this.way.x)+ $f(ac*this.way.y)));
(g.v=$f($f(ab*this.across.x)+ $f(ac*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let ad=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(ad.x - this.a.x)*this.across.x)+ $f($f(ad.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(aa.y - ad.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,ae){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,ae);
}
}
Place_BridgePose_Single_Single_Single(af,f,g,ae){let $1;{let ag=_5j($f(f / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ak=$f($f(af.swing1*ah)+ $f(af.swing2*ai));
let al=$f($f(af.twist*ah)- $f(0.2199999988079071*ak));
let am=$f(Math.cos(al));
let an=$f(Math.sin(al));
let l=$f($f($f(g*am)- $f(ae*an))+ ak);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_5j(ag))))- $f($f(6.800000190734863*ag)*$f(1 - ag)))+ $f(af.give1*ah))+ $f(af.give2*ai))+ $f(af.give3*aj))+ $f($f(0.18000000715255737*ak)*ak))+ $f(g*an))+ $f(ae*am));
return new _16().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _6(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(ao,ap,aq){let $1;{(this.a=ao);
(this.b=ap);
let ar=new _15().$new($f(ap.x - ao.x),$f(ap.z - ao.z));
(this.length=ar.magnitude);
(this.way=_6a(ar,this.length));
(this.across=new _15().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1l(1,2,3,(aq + 141|0))))),$i($round($1))));
}
return this;}
Step(u,as_,at){{{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.push,au,0);
}}
let t=$f($lf($ldiv(u,216000n,true))*0.01666666753590107);
let av=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(t*0.4099999964237213))))*$f(Math.sin($f($f(t*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*at)*av)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(t*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*at)*$f(Math.sin($f($f(t*1.1299999952316284)+ 2)))));
{let au=0;
for(;(au<as_.length);(au=(au + 1|0))){let aw=$at(as_,au);
let ag=_5j($f(aw.along / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ax=$f(0.20000000298023224*(aw.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_7a,0)*$at(_7a,0))*ax)*ah)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_7a,1)*$at(_7a,1))*ax)*0.4000000059604645)*ai)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_7a,2)*$at(_7a,2))*ax)*0.20000000298023224)*aj)));
let ay=$f(Math.sin($f($f(3.1415927410125732*aw.along)/ 0.7200000286102295)));
let az=_5h($f(aw.side / 0.41999998688697815),(-1),1);
let aA=$f($f($f($f(1*az)*0.3499999940395355)+ $f(0.5*aw.sideways))+ $f(0.25*ay));
$put(this.push,3,$f($at(this.push,3)+ $f(aA*ah)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aA*0.699999988079071)*ai)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*az)+ $f(0.25*ay))*ah)));
}
}
if((as_.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_7a,5))*$at(_7a,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((as_.length - 2|0)))*0.699999988079071)));
}{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.going,au,$f($at(this.going,au)+ $f($f($f($at(this.push,au)- $f($f($at(_7a,au)*$at(_7a,au))*$at(this.at,au)))- $f($f($f(2*$at(_7b,au))*$at(_7a,au))*$at(this.going,au)))*0.01666666753590107)));
$put(this.at,au,_5h($f($at(this.at,au)+ $f($at(this.going,au)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_5j($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aB,as_,at){{let u=_3l(aB);
if((((this.tick===(-9223372036854775808n))||($l(u - this.tick)>240n))||(u<$l(this.tick - 240n)))){(this.tick=$l(u - 240n));
}{for(;(this.tick<u);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,as_,at);
}}
}
}
}
class _l{
constructor(){this.aside=0;this.back=1.399999976158142;this.heat=0;this.id=0;this.leans=false;this.left=false;this.opened=0;this.overHand=false;this.pull=0;this.ran=0;this.right=false;this.sits=false;this.slides=0;this.wasBoth=false;this.wasOne=false;}
get Burnt(){{return _5j($f(this.heat / 200));
}
}
get Closed(){{return((this.left?1:0)+(this.right?1:0)|0);
}
}
Counts(e){let $1;{(this.overHand=false);
if((((this.left?1:0)+(this.right?1:0)|0)===1)){if(this.wasBoth){(this.opened=0);
}(this.opened=$f(this.opened + e));
}
else{if((((((this.left?1:0)+(this.right?1:0)|0)===2)&&this.wasOne)&&(this.opened<0.6000000238418579))){(this.overHand=true);
}}(this.wasBoth=(((this.left?1:0)+(this.right?1:0)|0)===2));
(this.wasOne=(((this.left?1:0)+(this.right?1:0)|0)===1));
(this.heat=($1=$f(this.heat - $f(6*e)),((0>$1)?0:$1)));
}
}
Footing(at){{let aC=(this.back<0.6200000047683716);
let aD=(this.sits?(aC?900:380):(this.leans?(aC?620:355):160));
return $f(aD - $f(50*at));
}
}
get Grip(){{return((((this.left?1:0)+(this.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5j($f(this.heat / 200))))):((((this.left?1:0)+(this.right?1:0)|0)===1)?100:0));
}
}
Slides(e,at){let $1,$2,$3,$4,$5;{let aE=$f(this.pull -($1=(this.back<0.6200000047683716),$2=(this.sits?($1?900:380):(this.leans?($1?620:355):160)),$f($2 - $f(50*at))));
(this.slides=((aE>0)?($3=$f(this.slides + $f($f(aE / 70)*e)),((1.5<$3)?1.5:$3)):($4=this.slides,$5=$f(5*e),((Math.abs($f(0 - $4))<=$5)?0:$f($4 + $f((($f(0 - $4)>=0)?1:(-1))*$5))))));
if((this.back<=0.41999998688697815)){if(((this.slides>0)&&!this.leans)){(this.sits=true);
}(this.slides=0);
}
}
}
}
class _m{
constructor(){this.asideWas=0;this.asks=0;this.backWas=0;this.blown=0;this.burst=false;this.creaks=0;this.crouches=false;this.drop=0;this.dropped=0;this.falling=0;this.friends=0;this.go=0;this.gust=new _j();this.handsOn=false;this.hauling=0;this.held=false;this.holders=[];this.hung=0;this.inHands=0;this.lean=0;this.lies=false;this.lift=0;this.lifts=0;this.load=0;this.low=0;this.nextPull=0;this.now=0;this.outBy=(-0.8999999761581421);this.outer=(-1);this.paid=2.5999999046325684;this.pathWas=(-1);this.pulling=0;this.runs=0;this.shaken=0;this.since=0;this.slips=0;this.stage=0;this.still=0;this.tested=0;this.tries=0;this.tugs=0;this.water=0;this.word=0;this.wound=0;}
Asked(e){{(this.asks=$f(this.asks + e));
if((this.asks<2.5)){return;
}this.Pulls(1);
(this.asks=(-3));
}
}
Asks(){{if((this.stage !==17)){return false;
}this.Turns(18);
return true;
}
}
Climbs(e){let $1,$2,$3,$4,$5;{let aF=$f(0.5 + $f(0.5*$f(Math.sin($f(this.since*2.4000000953674316)))));
let aG=$f(0.6000000238418579*aF);
if((((this.Closed()===0)&&(this.since>0.4000000059604645))&&(this.drop>0.800000011920929))){(this.falling=0);
this.Turns(5);
(this.since=1.5);
return;
}
let ae=((this.outer>=0)?($1=this.go,$2=(this.handsOn?0.8999999761581421:0),(($1>$2)?$1:$2)):1);
(this.drop=($3=$f(this.drop - $f($f($f(ae*(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.3499999940395355)?0.4000000059604645:0.20000000298023224))*$f(1.2999999523162842 - aF))*e)),((0>$3)?0:$3)));
(this.paid=($4=this.paid,$5=$f(this.Path - $f($f($f(aG*60)*9.8100004196167)/ 6000)),(($4>$5)?$4:$5)));
if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.11999999731779099)){(this.paid=$f(this.Path - $f($f($f(aG*60)*9.8100004196167)/ 6000)));
}if((this.drop>0)){return;
}(this.falling=0);
this.Turns(8);
}
}
Closed(){let $1;{let aH=0;
for(let aI of this.holders){{(aH=($1=((aI.left?1:0)+(aI.right?1:0)|0),((aH>$1)?aH:$1)));
}}
return aH;
}
}
Does(e,at){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11;{if((this.blown>0)){(this.blown=$f(this.blown - e));
}if(this.Shakes(e)){return;
}let aJ=((this.outer>=0)?this.crouches:($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28))));
(this.low=($2=this.low,$3=((((this.stage>=3)&&(this.stage<=10))&&(aJ||(this.blown>0)))?1:0),$4=$f(e*2.5999999046325684),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((((((this.stage>=3)&&(this.stage<=10))&&(this.drop<=0))&&(at>0.75))&&(this.blown<=0))&&((this.outer>=0)?(this.low<0.5):((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>1.7000000476837158)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<9))||(this.load>240))))){(this.blown=3);
}switch(this.stage){
case 0:{if((this.since>8)){this.Turns(1);
}break;
}
case 1:{if((this.Closed()>0)){this.Turns(2);
}break;
}
case 2:{this.Looks(e);
break;
}
case 3:{this.Goes(e);
break;
}
case 4:{this.Leans(e);
break;
}
case 5:{this.Slips(e);
break;
}
case 6:{this.Hangs(e);
break;
}
case 7:{this.Climbs(e);
break;
}
case 8:{if((this.since>6)){this.Pulls(1);
this.Turns(4);
}
break;
}
case 9:{(this.lean=($5=this.lean,$6=$f(e*0.6000000238418579),((Math.abs($f(0 - $5))<=$6)?0:$f($5 + $f((($f(0 - $5)>=0)?1:(-1))*$6)))));
if((this.since>((this.outer>=0)?1.5:6.5))){this.Turns(10);
}break;
}
case 10:{this.Returns(e);
break;
}
case 11:{if((this.since>9)){this.Turns(12);
}break;
}
case 13:{if((this.since>4.5)){this.Turns(14);
}break;
}
case 14:{(this.drop=($7=this.drop,$8=$f(0.5*e),((Math.abs($f(0 - $7))<=$8)?0:$f($7 + $f((($f(0 - $7)>=0)?1:(-1))*$8)))));
(this.lean=($9=this.lean,((Math.abs($f(0 - $9))<=e)?0:$f($9 + $f((($f(0 - $9)>=0)?1:(-1))*e)))));
if((this.drop<=0)){(this.outBy=($10=this.outBy,$11=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $10))<=$11)?(-0.8999999761581421):$f($10 + $f((($f((-0.8999999761581421)- $10)>=0)?1:(-1))*$11)))));
}if((this.outBy<=(-0.8999999761581421))){this.Turns(15);
}break;
}
case 15:{if((this.since>7)){this.Turns(16);
}break;
}
case 16:{if((this.since>9)){this.Turns(17);
}break;
}
}
}
}
Drops(e){let $1;{(this.falling=$f(this.falling + $f($f(9.8100004196167 - $f(this.load / 60))*e)));
(this.drop=($1=$f(this.drop + $f(this.falling*e)),((0.009999999776482582>$1)?0.009999999776482582:$1)));
if((this.drop<4.699999809265137)){return;
}(this.drop=4.699999809265137);
(this.falling=0);
this.Turns(13);
}
}
Easing(){{for(let aI of this.holders){{if(((((aI.left?1:0)+(aI.right?1:0)|0)===1)&&(aI.opened>0.23999999463558197))){return true;
}}}
return false;
}
}
get First(){{for(let aI of this.holders){{if((((aI.left?1:0)+(aI.right?1:0)|0)>0)){return aI;
}}}
return((this.holders.length>0)?$at(this.holders,0):null);
}
}
Goes(e){let $1,$2,$3,$4,$5,$6,$7,$8;{(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
if(((this.outBy>1.2999999523162842)&&(this.gust.many===0))){this.gust.Begin();
}if((this.outer>=0)){if(((this.gust.many===0)&&(this.since<4))){return;
}let aK=((this.blown>0)?0:$f(this.go*((this.low>0.5)?0.2800000011920929:0.6200000047683716)));
if(((aK>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))){(aK=0);
}(this.outBy=_5h($f(this.outBy + $f(aK*e)),(-0.8999999761581421),4.25));
if(((((this.outBy>=3.9000000953674316)&&this.handsOn)&&(this.go>=0))&&(this.low<0.5))){(this.outBy=($2=this.outBy,((Math.abs($f(4.25 - $2))<=e)?4.25:$f($2 + $f((($f(4.25 - $2)>=0)?1:(-1))*e)))));
if((this.outBy>=4.25)){this.Turns(4);
}}
return;
}
if((($3=this.gust,((($3.front<47)&&($3.front>(-13)))&&($3.front<28)))||(this.blown>0))){if((($4=this.gust,((($4.front<47)&&($4.front>(-13)))&&($4.front<28)))&&(this.tries !==this.gust.many))){(this.tries=this.gust.many);
this.Pulls(1);
}
return;
}
if(this.Waits(e,0.25)){return;
}let aL=$f($f(this.outBy -(-0.8999999761581421))% 1.4500000476837158);
let aM=((aL<0.11999999731779099)?0.05999999865889549:0.36000001430511475);
(this.outBy=($6=$f(4.25 - $f(0.4000000059604645*$f(($5=(2 - this.lifts|0),((0>$5)?0:$5))))),$7=$f(this.outBy + $f(aM*e)),(($6<$7)?$6:$7)));
if(((this.outBy>=$f(4.25 - $f(0.4000000059604645*$f(($8=(2 - this.lifts|0),((0>$8)?0:$8))))))&&(this.since>2))){this.Turns(4);
}}
}
GoesOut(aN){{if(((((this.outer>=0)||!((this.stage===2)||((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0))))||(this.holders.length===0))||((this.Holder(aN)!=null)&&(this.holders.length<2)))){return false;
}this.Leaves(aN);
(this.outer=aN);
(this.outBy=(-0.8999999761581421));
this.Turns(3);
return true;
}
}
Grip(){{let aO=0;
if(!this.lies){for(let aI of this.holders){{(aO=$f(aO +((((aI.left?1:0)+(aI.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5j($f(aI.heat / 200))))):((((aI.left?1:0)+(aI.right?1:0)|0)===1)?100:0))));
}}
}return aO;
}
}
Hangs(e){{this.Drops(e);
if((this.stage !==6)){return;
}(this.held=(this.since>1));
if(((this.outer>=0)?(((this.go>0)||this.handsOn)&&(this.since>1.399999976158142)):(this.since>3.4000000953674316))){this.Turns(7);
}}
}
Hears(s){let $1,$2,$3,$4;{(this.stage=$i($at(s,0)));
($1=[$at(s,1),$at(s,2),$at(s,3),$at(s,4),$at(s,5),$at(s,6)],(this.since=$1[0]),(this.outBy=$1[1]),(this.drop=$1[2]),(this.falling=$1[3]),(this.lean=$1[4]),(this.paid=$1[5]));
($2=[$at(s,7),$at(s,8),$at(s,9),$at(s,10),$at(s,11),$at(s,12)],(this.load=$2[0]),(this.inHands=$2[1]),(this.runs=$2[2]),(this.wound=$2[3]),(this.lift=$2[4]),(this.hung=$2[5]));
($3=[$at(s,13),$at(s,14),$at(s,15),$at(s,16)],(this.water=$3[0]),(this.low=$3[1]),(this.blown=$3[2]),(this.gust.front=$3[3]));
($4=[$i($at(s,17)),$i($at(s,18)),$i($at(s,19)),$i($at(s,20)),$i($at(s,21)),$i($at(s,22))],(this.lifts=$4[0]),(this.slips=$4[1]),(this.tugs=$4[2]),(this.word=$4[3]),(this.creaks=$4[4]),(this.outer=$4[5]));
(this.lies=($at(s,23)>0.5));
(this.held=($at(s,24)>0.5));
(this.gust.many=$i($at(s,25)));
(this.now=$at(s,26));
(this.shaken=$at(s,27));
}
}
Holder(aN){{for(let aI of this.holders){{if((aI.id===aN)){return aI;
}}}
return null;
}
}
Leans(e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,$18,$19;{if(((this.lifts===1)&&(this.gust.many===1))){this.gust.Begin();
}let aP=((this.outer>=0)?((this.handsOn&&(this.go>=0))&&(this.low<0.5)):(this.since>1.600000023841858));
if(((this.outer<0)&&(($1=this.gust,((($1.front<47)&&($1.front>(-13)))&&($1.front<28)))||(this.blown>0)))){if((($2=this.gust,((($2.front<47)&&($2.front>(-13)))&&($2.front<28)))&&(this.tries !==this.gust.many))){(this.tries=this.gust.many);
this.Pulls(1);
}
(this.lean=($3=this.lean,$4=$f(e*0.800000011920929),((Math.abs($f(0 - $3))<=$4)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*$4)))));
(this.lift=($5=$f(this.lift - $f(0.10000000149011612*e)),((0>$5)?0:$5)));
(this.since=($6=this.since,(($6<1)?$6:1)));
return;
}
if(((this.outer>=0)&&!aP)){(this.lean=($7=this.lean,$8=$f(e*0.800000011920929),((Math.abs($f(0 - $7))<=$8)?0:$f($7 + $f((($f(0 - $7)>=0)?1:(-1))*$8)))));
if((this.go<0)){this.Turns(3);
}return;
}
if(!aP){return;
}if(((((this.outer<0)&&(this.lift<=0))&&(this.load<1))&&!this.lies)){if((this.outBy<$f(4.25 - $f(0.4000000059604645*$f(($9=(2 - this.lifts|0),((0>$9)?0:$9))))))){if(!this.Waits(e,0.25)){(this.outBy=($11=$f(4.25 - $f(0.4000000059604645*$f(($10=(2 - this.lifts|0),((0>$10)?0:$10))))),$12=$f(this.outBy + $f(0.30000001192092896*e)),(($11<$12)?$11:$12)));
}return;
}
if((((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>0.44999998807907104)&&(this.lean<=0))){(this.paid=$f(this.paid - $f(0.699999988079071*e)));
return;
}
}
let aD=$f(6000*($13=$f(this.Path - this.paid),((0>$13)?0:$13)));
(this.lean=$f(this.lean + $f(_5h($f($f(190 - aD)*0.012000000104308128),(-0.3499999940395355),0.41999998688697815)*e)));
if((this.lean>=0.75)){(this.paid=($14=$f(this.Path - 0.10000000149011612),$15=$f(this.paid - 0.550000011920929),(($14>$15)?$14:$15)));
(this.lean=0);
this.Pulls(1);
this.Turns(4);
return;
}
if((aD<104.5)){return;
}(this.lift=$f(this.lift + $f(e / 5.5)));
(this.hung=($16=this.hung,$18=($17=$f($f($f(this.lifts)+ this.lift)*0.3100000023841858),((0.9200000166893005<$17)?0.9200000166893005:$17)),(($16>$18)?$16:$18)));
if((((this.slips===0)&&(this.lifts===2))&&(this.lift>0.550000011920929))){(this.creaks=(this.creaks + 1|0));
this.Turns(5);
return;
}
if((this.lift<1)){return;
}(this.lift=0);
(this.lifts=(this.lifts + 1|0));
if((this.slips>0)){(this.hung=1);
this.Turns(9);
return;
}
(this.lean=($19=this.lean,(($19<0.10000000149011612)?$19:0.10000000149011612)));
this.Turns(4);
}
}
Leaves(aN){{{let aQ=(this.holders.length - 1|0);
for(;(aQ>=0);(aQ=(aQ - 1|0))){if(($at(this.holders,aQ).id===aN)){$removeAt(this.holders,aQ);
}}}
if((this.outer !==aN)){return;
}(this.outer=(-1));
(this.go=0);
(this.crouches=(this.handsOn=false));
}
}
Looks(e){{if(((this.Closed()===0)&&(this.since>1))){(this.asks=$f(this.asks + e));
if((this.asks>4)){this.Turns(1);
}return;
}
(this.asks=0);
if(((this.since>4.599999904632568)&&(this.tested===0))){(this.tested=1);
this.Pulls(1);
}
if((this.since>(((this.friends>0)&&(this.holders.length<2))?13:6.400000095367432))){this.Turns(3);
}}
}
get Lost(){{return(this.stage>=13);
}
}
get Out(){{return((this.stage>=3)&&(this.stage<=10));
}
}
Part(e){{(this.now=$f(this.now + e));
(this.since=$f(this.since + e));
this.gust.Step(e);
let at=this.gust.At(0);
this.Pulling(e);
this.Winds();
this.Does(e,at);
this.Rope(e,at);
for(let aI of this.holders){{aI.Slides(e,at);
}}
if(((this.stage>=9)&&!(this.stage>=13))){(this.water=$f(this.water + $f(2.0999999046325684*e)));
}}
}
get Path(){{let aI=this.First;
return((aI==null)?0:_1q(aI.back,aI.aside,$f(this.outBy + this.lean),this.drop,this.wound));
}
}
Pulling(e){{if((this.pulling===0)){return;
}(this.nextPull=$f(this.nextPull - e));
if((this.nextPull>0)){return;
}(this.pulling=(this.pulling - 1|0));
(this.tugs=(this.tugs + 1|0));
(this.nextPull=0.3799999952316284);
}
}
Pulls(aR){{if((this.pulling>0)){return;
}(this.pulling=aR);
(this.word=aR);
(this.nextPull=0);
}
}
get Reached(){let $1;{return $f(4.25 - $f(0.4000000059604645*$f(($1=(2 - this.lifts|0),((0>$1)?0:$1)))));
}
}
Returns(e){let $1,$2;{if((this.outer>=0)){(this.outBy=_5h($f(this.outBy + $f($f($f(this.go*0.6200000047683716)*e)*(((this.go>0)&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.03999999910593033))?0:1))),(-0.8999999761581421),4.25));
}else{if((this.gust.At(0)<0.5)){(this.outBy=($1=this.outBy,$2=$f(0.5*e),((Math.abs($f((-0.8999999761581421)- $1))<=$2)?(-0.8999999761581421):$f($1 + $f((($f((-0.8999999761581421)- $1)>=0)?1:(-1))*$2)))));
}}if((this.outBy<=((this.outer>=0)?0.15000000596046448:(-0.8799999952316284)))){this.Turns(11);
}}
}
Rope(e,at){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let aS=this.Path;
(this.runs=0);
(this.load=(this.inHands=0));
for(let aI of this.holders){{(aI.pull=0);
}}
if(((this.holders.length===0)||((!((this.stage>=3)&&(this.stage<=10))&&(this.stage !==2))&&(this.stage !==13)))){return;
}let aT=this.Closed();
if(((aT===0)&&!this.lies)){(this.still=$f(this.still + e));
(this.paid=($2=$f(($1=this.paid,(($1>aS)?$1:aS))+ $f(2.4000000953674316*e)),((15<$2)?15:$2)));
if((this.still>0.5)){(this.lies=true);
if(((this.stage===3)||(this.stage===4))){(this.dropped=(this.dropped + 1|0));
}(this.shaken=2.5999999046325684);
}
}
else{if((aT>0)){(this.still=0);
if(this.lies){(this.lies=false);
(this.paid=($5=($3=this.paid,$4=$f(aS + 0.800000011920929),(($3<$4)?$3:$4)),((aS>$5)?aS:$5)));
}
}
}if(this.lies){(this.paid=15);
(this.pathWas=aS);
return;
}
if((this.hauling>0)){let aU=($6=this.hauling,$7=$f(1.5*e),(($6<$7)?$6:$7));
(this.hauling=$f(this.hauling - aU));
(this.paid=($12=($8=$f(this.paid - aU),$11=($9=this.paid,$10=$f(aS - 0.029999999329447746),(($9<$10)?$9:$10)),(($8>$11)?$8:$11)),((0.699999988079071>$12)?0.699999988079071:$12)));
}
let aV=$f(aS - this.paid);
let aW=((this.pathWas<0)?0:$f($f(aS - this.pathWas)/ e));
(this.pathWas=aS);
if((aV>0)){(this.load=($13=$f($f(6000*aV)+ $f(420*_5h(aW,(-6),9))),((0>$13)?0:$13)));
}(this.inHands=$f($f(this.load*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_5j($f(this.drop / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(this.wound))))));
let aX=this.Grip();
let aY=this.Easing();
if(((aY&&(aV<0.019999999552965164))&&($f(this.paid - aS)<2.5999999046325684))){(this.paid=$f(this.paid + $f(0.8500000238418579*e)));
}if((this.inHands>aX)){(this.runs=$f($f(this.inHands - aX)/ 150));
(this.paid=($14=$f(this.paid + $f(this.runs*e)),((15<$14)?15:$14)));
(this.inHands=aX);
}
if((aX<=0)){return;
}for(let aI of this.holders){{let aG=$f(((((aI.left?1:0)+(aI.right?1:0)|0)===2)?$f(480*$f(1 - $f(0.30000001192092896*_5j($f(aI.heat / 200))))):((((aI.left?1:0)+(aI.right?1:0)|0)===1)?100:0))/ aX);
(aI.pull=$f(this.inHands*aG));
(aI.ran=this.runs);
(aI.heat=$f(aI.heat + $f($f($f($f(aI.pull*this.runs)*0.5)/ $f(($15=((aI.left?1:0)+(aI.right?1:0)|0),((1>$15)?1:$15))))*e)));
}
}
(this.burst=(this.paid>=15));
}
}
Shakes(e){let $1,$2;{if(((this.outer>=0)||(((this.stage !==3)&&(this.stage !==4))&&(this.stage !==8)))){return false;
}if(this.lies){(this.shaken=2.5999999046325684);
(this.lean=($1=this.lean,((Math.abs($f(0 - $1))<=e)?0:$f($1 + $f((($f(0 - $1)>=0)?1:(-1))*e)))));
this.Asked(e);
}
if((this.shaken<=0)){return false;
}(this.shaken=$f(this.shaken - e));
if((this.dropped<=2)){return true;
}(this.slips=($2=this.slips,((1>$2)?1:$2)));
this.Turns(14);
return true;
}
}
get Slack(){{return(((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path));
}
}
Slips(e){let $1,$2,$3,$4;{if((this.since<1.5)){return;
}if((this.slips===0)){(this.slips=1);
(this.lift=0);
(this.lifts=2);
(this.falling=0.4000000059604645);
}
(this.hung=($1=this.hung,$2=$f(e*1.600000023841858),((Math.abs($f(0.20000000298023224 - $1))<=$2)?0.20000000298023224:$f($1 + $f((($f(0.20000000298023224 - $1)>=0)?1:(-1))*$2)))));
(this.lean=($3=this.lean,$4=$f(e*2),((Math.abs($f(0 - $3))<=$4)?0:$f($3 + $f((($f(0 - $3)>=0)?1:(-1))*$4)))));
this.Drops(e);
if(((Math.abs(this.falling)<0.1599999964237213)&&(this.load>200))){(this.asks=$f(this.asks + e));
}else{(this.asks=0);
}if((this.asks>0.5)){this.Turns(6);
}}
}
Step(e){let $1;{for(let aI of this.holders){{aI.Counts(e);
if(((((aI.overHand&&!this.lies)&&(this.outer>=0))&&((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))<0.4000000059604645))&&(this.drop<=0))){(this.tugs=(this.tugs + 1|0));
}if(((aI.overHand&&!this.lies)&&(this.inHands<288))){(this.hauling=($1=$f(this.hauling + 0.41999998688697815),(($1<1)?$1:1)));
}}
}
let aZ=_5i($i($round($f(e / 0.008333333767950535))),1,24);
{let aQ=0;
for(;(aQ<aZ);(aQ=(aQ + 1|0))){this.Part($f(e / $f(aZ)));
}}
}
}
get StillOnTheBoards(){{return((((this.stage===3)&&(this.outBy<0))&&(this.shaken<=0))&&(this.dropped===0));
}
}
Takes(aN){let $1;{let aI=this.Holder(aN);
if(((aI !=null)||(aN===this.outer))){return aI;
}if(((this.stage===0)||((this.stage>=13)&&(this.stage !==13)))){return null;
}(aI=($1=new _l(),($1.id=aN),$1));
this.holders.push(aI);
return aI;
}
}
Told(){{return [$f(this.stage),this.since,this.outBy,this.drop,this.falling,this.lean,this.paid,this.load,this.inHands,this.runs,this.wound,this.lift,this.hung,this.water,this.low,this.blown,this.gust.front,$f(this.lifts),$f(this.slips),$f(this.tugs),$f(this.word),$f(this.creaks),$f(this.outer),(this.lies?1:0),(this.held?1:0),$f(this.gust.many),this.now,this.shaken];
}
}
Turns(Z){{(this.stage=Z);
(this.since=0);
(this.asks=0);
}
}
Waits(e,ba){{if(((((this.holders.length===0)||this.lies)?15:$f(this.paid - this.Path))>ba)){(this.asks=0);
return false;
}
(this.asks=$f(this.asks + e));
if(((this.asks>1.2999999523162842)&&(this.outer<0))){this.Pulls(2);
(this.asks=(-4.199999809265137));
}
return true;
}
}
Winds(){let $1;{let aI=this.First;
if((aI==null)){(this.wound=0);
return;
}
if(((this.backWas !==0)&&!this.lies)){(this.wound=_1s(this.wound,this.backWas,this.asideWas,aI.back,aI.aside,$f(this.outBy + this.lean)));
}if(this.lies){(this.wound=0);
}($1=[aI.back,aI.aside],(this.backWas=$1[0]),(this.asideWas=$1[1]));
}
}
}
class _n{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(v){{if(((!v||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(aN){{{let aQ=(this.asked.length - 1|0);
for(;(aQ>=0);(aQ=(aQ - 1|0))){if(($at(this.asked,aQ)===aN)){$removeAt(this.asked,aQ);
}}}
}
}
KnowsAll(){{for(let aN of this.sat){{if(!this.asked.includes(aN)){this.asked.push(aN);
}}}
}
}
Shows(L,bb,t){{(this.Now=L);
(this.About=bb);
(this.left=t);
}
}
Sits(bc,ae){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((bc>=0)){this.Shows(3,bc,4);
}else{if(((ae===0)&&(this.Now===2))){(this.left=0);
}else{if((((ae>0)&&(ae !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(bd,be,bf){{if(((((this.Now===1)&&(bd||!_4h(bf,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((bd||(be<0))||(this.sinceAsked<60))){return;
}this.Shows(1,be,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(bg,bd,bf,T){let $1,$2,$3,$4;{(T=((0>T)?0:T));
(this.sinceAsked=$f(this.sinceAsked + T));
let bc=(-1);
let be=(-1);
let ae=0;
{let aQ=(this.sat.length - 1|0);
for(;(aQ>=0);(aQ=(aQ - 1|0))){if(!_4h(bf,$at(this.sat,aQ))){if(_4i(bf,$at(this.sat,aQ))){(bc=$at(this.sat,aQ));
}this.Forgets($at(this.sat,aQ));
$removeAt(this.sat,aQ);
}
}}
for(let bh of bf){{if(!bh.asks){(ae=(ae +(bh.told?101:100)|0));
continue;
}
if(!this.sat.includes(bh.id)){this.sat.push(bh.id);
}if(((be<0)&&!this.asked.includes(bh.id))){(be=bh.id);
}}
}
if(bg){this.Sits(bc,ae);
}else{this.Stands(bd,be,bf);
}(this.Told=((!bg&&(this.sat.length>0))&&(be<0)));
(this.upWas=(bg?ae:0));
(this.left=($1=$f(this.left - T),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(T / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(bi,T){let $1;{(this.holds=(bi?($1=$f(this.holds - T),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _o{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _o();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _p{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(O,bj,R,T){{let aO=((O>0)&&(bj>=O));
if((aO&&!this.Everybody)){(this.AtSea=(R>0));
}if(!aO){(this.AtSea=false);
}(this.SatFor=(aO?$f(this.SatFor +((0>T)?0:T)):0));
(this.Everybody=aO);
}
}
$new(){this.$new_Hurry_PassingTime(new _a(),new _i());
{}
return this;}
$new_Hurry_PassingTime(bk,bl){{(this.hurry=bk);
(this.passing=bl);
}
return this;}
StepAshore(O,bj,Q,R,S,T,U,V,W){{return this.passing.Step(O,((this.AtSea||(this.hurry.Times>1))?0:bj),Q,R,S,T,U,V,W,$f(4 + $f($f(8 - 4)*_5j($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _q{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(bm,bn,bo,bp,T){let $1,$2,$3;{(T=((0>T)?0:T));
let bq=(this.answered>0);
(this.answered=($1=$f(this.answered - T),((0>$1)?0:$1)));
if(!bm){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let br=((!this.sat||(($2=_5l(this.yaw,bo),Math.abs($2))>8))||(Math.abs($f(this.pitch - bp))>8));
if(br){(this.yaw=bo);
(this.pitch=bp);
}
(this.sat=true);
if(this.Roused){return false;
}if(bq){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + T));
if((((!br||bn)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((br&&!bn)?0:$f(this.Still + T)));
if((this.Still<(bn?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _r{
constructor(){this.before=new _16();this.stand=new $Table();this.stepped=false;this.wished=new _16();}
Given(bs){let $1,$2,$3;{let bt;let aH=0;
if(($2=this.stand.read(bs,($1={v:null}),null),(bt=$1.v),$2)){{let aQ=0;
for(;(aQ<bt.at.length);(aQ=(aQ + 1|0))){(aH=($3=$at(bt.room,aQ).given,((aH>$3)?aH:$3)));
}}
}return aH;
}
}
Stand(bs,M,o){let $1,$2;{let bt;if(((M==null)||(M.length===0))){this.stand.delete(bs);
return;
}
if(!($2=this.stand.read(bs,($1={v:null}),null),(bt=$1.v),$2)){this.stand.set(bs,(bt=new _t()));
}(bt.at=M);
(bt.faces=o);
if((bt.room.length<M.length)){(bt.room=$sized(bt.room,M.length,()=>new _s(),true));
}}
}
Step(M,ay,e,bu,bv){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return ay;
}let bw=new _15().$new(ay.x,ay.z).magnitude;
let bx=((this.stepped&&(bw>9.999999747378752E-06))&&(new _15().$new($f(M.x - this.before.x),$f(M.z - this.before.z)).magnitude<$f(0.30000001192092896*new _15().$new(this.wished.x,this.wished.z).magnitude)));
let by=null;
for(let bt of this.stand.values()){{{let aQ=0;
for(;(aQ<bt.at.length);(aQ=(aQ + 1|0))){let bz=$at(bt.room,aQ);
if((bz.met&&bx)){(bz.stuck=$f(bz.stuck + e));
if(((bz.stuck>0.10000000149011612)&&!bz.turned)){($1=[true,(-bz.side|0),0],(bz.turned=$1[0]),(bz.side=$1[1]),(bz.stuck=$1[2]));
}else{if((bz.turned&&((by??(by=((bv==null)||bv(_6m(ay,bw)))))===true))){(bz.given=($2=$f(bz.given + $f(e /((bz.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!bz.met){($3=[($4=$f(bz.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(bz.turned&&(bz.given>0))],(bz.given=$3[0]),(bz.stuck=$3[1]),(bz.turned=$3[2]));
}}(bz.met=false);
}
}
}}
($5=[M,ay,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let al=0;
for(;(al<2);(al=(al + 1|0))){for(let bt of this.stand.values()){{{let aQ=0;
for(;(aQ<bt.at.length);(aQ=(aQ + 1|0))){let bz=$at(bt.room,aQ);
if((Math.abs($f($at(bt.at,aQ).y - M.y))>1.399999976158142)){continue;
}if((bt.faces !=null)){let bA=$at(bt.faces,aQ);
(ay=_4o(M,ay,bA.at,($6=$f($f(bA.at.y - M.y)- bu),$7=bz.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_5j($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),bz));
}
(ay=_4o(M,ay,$at(bt.at,aQ),$f(0.46000000834465027*_5j($f(2 - bz.given))),$f(2*e),bz));
}
}
}}
}}
return ay;
}
}
}
class _s{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _s();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _t{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _s());}
}
class _u{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _u();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _v{
constructor(){this.canopies=[];this.rooms=[];}
}
class _w{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _w();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(aa){{let bB=this.Inside(aa);
return((((Math.abs($at(bB,0))<=$at(this.size,0))&&(Math.abs($at(bB,2))<=$at(this.size,2)))&&($at(bB,1)>=(-0.3)))&&($at(bB,1)<=$at(this.size,1)));
}
}
Inside(aa){{let ab=($at(aa,0)- $at(this.at,0));
let ac=($at(aa,2)- $at(this.at,2));
return [((ab*this.cos)-(ac*this.sin)),($at(aa,1)- $at(this.at,1)),((ab*this.sin)+(ac*this.cos))];
}
}
$new(M,bC,bD,bE,bF){{(this.at=M);
(this.size=bC);
(this.sin=bD);
(this.cos=bE);
(this.doors=bF);
}
return this;}
}
class _x{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _y{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _z{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _10{
constructor(){this.At=new _16();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(bG,ay,e){let $1,$2,$3,$4,$5,$6;{let bH,bI;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*e)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(bG,_6k(ay,_6j(_6n(),$f(this.Rise*e))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(bH=$3.v),(bI=$4.v),$5));
if(((this.Rise>0)&&bI)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_6l(this.At,bG),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + e):0));
(this.InAir=((this.Rise>0)||(!bH&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(bJ,e){{(this.hauled=(bJ?$f(this.hauled + e):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(bG,ay,bK,bL,bM,bN,e){let $1;{(this.Rise=bK);
(this.InAir=bL);
(this.At=bG);
if((bL||bM)){if(bM){(this.Rise=bN);
}this.Flies(bG,ay,e);
}
else{this.Walks(bG,ay);
}(this.Lift=$f((((bL||bM)||this.InAir)?this.Lift:_5h($f($f(this.Lift + bG.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-e)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(bG,ay){let $1,$2,$3,$4,$5;{let bO=bG;
let aH=(-1);
let bP=($1=_3p(ay),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let ae of this.lifts){{let Z=this.moves(bG,ay,ae,($2={v:null}),($3={v:null}));
let bQ=($4=_3p(_6l(Z,bG)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
if((bQ>$f(aH + 9.999999747378752E-05))){($5=[Z,bQ],(bO=$5[0]),(aH=$5[1]));
}if((bQ>=$f(bP*this.numbers.slidesByStepsAt))){break;
}}
}
return bO;
}
}
$new(bR,bS){{(this.moves=bR);
(this.numbers=(bS??new _1()));
}
return this;}
Walks(bG,ay){let $1,$2,$3;{let bH;let bT=this.Strode(bG,ay);
let bU=($3=this.moves(bT,_6j(_6h(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(bH=$1.v),$3);
(this.At=(bH?bU:bT));
(this.InAir=!bH);
(this.Rise=0);
}
}
}
class _11{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _11();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _12{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _12();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _13{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _13();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(bz,bV,ap,ao){{(this.r=bz);
(this.g=bV);
(this.b=ap);
(this.a=ao);
}
return this;}
get linear(){let $1,$2,$3;{return new _13().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _14{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _14();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ab,bW,ac,bt){{(this.x=ab);
(this.y=bW);
(this.z=ac);
(this.w=bt);
}
return this;}
}
class _15{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _15();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bX=this.magnitude;
if((bX>9.999999747378752E-06)){this.$set(_6a(this.$copy(),bX));
}else{this.$set(_6b());
}}
}
$new(ab,bW){{(this.x=ab);
(this.y=bW);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bY=new _15().$new(this.x,this.y);
bY.Normalize();
return bY;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _16{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _16();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ab,bW,ac){{(this.x=ab);
(this.y=bW);
(this.z=ac);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _6g(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _17{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _17();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _18{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _18();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(bZ){let $1,$2;{let ao=($1=$f($f(Math.abs($f(this.x - bZ.x))- this.w)- bZ.w),((0>$1)?0:$1));
let ap=($2=$f($f(Math.abs($f(this.y - bZ.y))- this.h)- bZ.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(ao*ao)+ $f(ap*ap))));
}
}
In(ca){{return(($f(Math.abs(this.x)- this.w)<$f(ca*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(bZ){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(bZ.x + bZ.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(bZ.x - bZ.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(bZ.y + bZ.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(bZ.y - bZ.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _19{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _1a{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _1a();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _1b{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _1c{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _1c();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _1d{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _16();this.hem=0;this.placed=false;this.pos=new _15();this.share=0;this.side=0;this.size=(-1);this.x=new _1e();this.xs=[];this.y=new _1e();this.ys=[];}
Best(aO,aK,bd){let $1,$2,$3,$4;{$sorts(aO,((ao,ap)=>{{return $less(ao[0],ap[0]);
}
}));
let cb=Infinity;
{let aQ=0;
for(;((aQ<aO.length)&&(aQ<10));(aQ=(aQ + 1|0))){let M,ap,au,an;let cc=$f($at(aO,aQ)[0] +((($1=bd)==null?null:$1($at(aO,aQ)[1]))??0));
if((cc>=cb)){continue;
}(cb=cc);
($2=$at(aO,aQ),(M=$2[1]),(ap=$2[2]),(au=$2[3]),(an=$2[4]));
($3=[ap,au,an],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_77(M.x,M.w,aK.x,aK.w),_77(M.y,M.h,aK.y,aK.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(L,h,cd,aK,ce,cf,bd){let $1;{let aO=[];
for(let ap of _74(L,$f($f($f($f(cd.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let au of _7l){{let bt,aI;if(((au<1)&&($f(cf*au)<0.025974001735448837))){continue;
}($1=this.Sized(ap,cf,au,h,cd.aspect),(bt=$1[0]),(aI=$1[1]));
this.Weigh(aO,ap,bt,aI,au,aK,ce,cd.aspect);
}
}
}}
this.Best(aO,aK,bd);
}
}
Hang(bt,aI,cd,cg,o,e){let $1,$2,$3,$4,$5,$6,$7;{let aK=cd.Box(cg.at,_7k,cg.size);
if((!this.placed||(this.aspect !==cd.aspect))){let aO=[];
this.Weigh(aO,null,bt,aI,1,aK,o,cd.aspect);
if((aO.length===0)){return null;
}this.Best(aO,aK,null);
(this.aspect=cd.aspect);
}
let ch=this.Keep(new _15().$new(($1=this.x,$2=aK.x,$3=aK.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + bt)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=aK.y,$6=aK.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + aI)+ $4.gap))):$f($5 + $f($4.gap*$6))))),bt,aI,aK,o,cd.aspect);
(this.pos=(this.placed?_65(this.pos,ch,$f(1 - $f(Math.exp($f((-5)*e))))):ch));
(this.placed=true);
let M=this.Keep(this.pos,bt,aI,aK,o,cd.aspect);
return($7=new _18(),($7.x=M.x),($7.y=M.y),($7.w=bt),($7.h=aI),($7.ahead=aK.ahead),($7.far=aK.far),($7.much=1),$7);
}
}
Keep(ch,bt,aI,aK,ce,ca){let $1,$2,$3,$4,$5;{let ci=($1=$f($f($f(ca*0.5)- 0.03999999910593033)- bt),((0>$1)?0:$1));
let cj=($2=$f(0.46000000834465027 - aI),((0>$2)?0:$2));
let ck=($3=new _18(),($3.x=_5h(ch.x,(-ci),ci)),($3.y=_5h(ch.y,(-cj),cj)),($3.w=bt),($3.h=aI),$3);
if((_76(ck,ce)<=0)){return new _15().$new(ck.x,ck.y);
}this.Rooms(bt,aI,aK,ce,ca,ck);
let cb=Infinity;
let bO=new _15().$new(ck.x,ck.y);
for(let cl of this.xs){{for(let cm of this.ys){{let cn=_76(($4=new _18(),($4.x=cl),($4.y=cm),($4.w=bt),($4.h=aI),$4),ce);
let cc=$f($f($f(cn*4000)+((cn>0)?60:0))+ new _15().$new($f(cl - ck.x),$f(cm - ck.y)).magnitude);
if((cc<cb)){($5=[cc,new _15().$new(cl,cm)],(cb=$5[0]),(bO=$5[1]));
}}
}
}}
return bO;
}
}
PlaceLine(L,h,cd,cg,o,bC,e,bd){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let bt,aI,co;(this.head=((this.placed&&(($1=_6l(cg.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_6d(this.head,cg.at,$f(1 - $f(Math.exp($f((-9)*e))))):cg.at));
let aK=cd.Box(this.head,_7k,cg.size);
let ce=o;
let cp=cd.Box(cg.at,_7j,$f(cg.size*1.1200000047683716));
(cp.much=3);
if((($f(Math.abs(cp.x)- cp.w)<$f(cd.aspect*0.5))&&($f(Math.abs(cp.y)- cp.h)<0.5))){ce.push(cp.$copy());
}let cf=($2=$at(_7g,_5i(bC,0,(_7g.length - 1|0))),_5h($f($f(0.05999999865889549*$2)/ $f($f(2*($3=aK.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*cd.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==cd.aspect))||(this.size !==bC))){this.Choose(L,h,cd,aK,ce,cf,bd);
}($5=[bC,cd.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,cf,this.share,h,cd.aspect),(bt=$6[0]),(aI=$6[1]),(co=$6[2]));
(this.em=co);
let ch=this.Keep(new _15().$new(($7=this.x,$8=aK.x,$9=aK.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + bt)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=aK.y,$12=aK.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + aI)+ $10.gap))):$f($11 + $f($10.gap*$12))))),bt,aI,aK,ce,cd.aspect);
if(!this.placed){(this.pos=ch);
}(this.placed=true);
let cq=((_69(ch,this.pos).magnitude<0.029999999329447746)?ch:_65(this.pos,ch,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(cq,bt,aI,aK,ce,cd.aspect));
return($13=new _18(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=bt),($13.h=aI),($13.ahead=aK.ahead),($13.far=aK.far),($13.much=1),$13);
}
}
Rooms(bt,aI,aK,ce,ca,cr){let $1;{let bh;const cs=(bY)=>{{this.xs.push(_5h(bY,(-ci),ci));
return;
}
};
const ct=(bY)=>{{this.ys.push(_5h(bY,(-cj),cj));
return;
}
};
const cu=(ap)=>{{{let an=(-1);
for(;(an<2);(an=(an + 2|0))){cs($f(ap.x + $f($f(an)*$f($f(ap.w + bt)+ 0.012000000104308128))));
ct($f(ap.y + $f($f(an)*$f($f(ap.h + aI)+ 0.012000000104308128))));
}
}
return;
}
};
let ci=$f($f($f(ca*0.5)- 0.03999999910593033)- bt);
let cj=$f(0.46000000834465027 - aI);
(this.xs.length=0);
(this.ys.length=0);
if(((ci<0)||(cj<0))){return;
}cu(aK);
cs(aK.x);
ct($f(aK.y - $f(0.6000000238418579*aK.h)));
ct(aK.y);
ct($f(aK.y + $f(0.5*aK.h)));
for(let ap of ce){{cu(ap);
}}
if(($1=cr,($1 !=null&&((bh=$1),true)))){cs(bh.x);
ct(bh.y);
}
{let au=(-2);
for(;(au<3);(au=(au + 1|0))){cs($f($f($f(au)*0.5)*ci));
ct($f($f($f(au)*0.5)*cj));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(ap,cf,au,h,ca){let $1,$2,$3;{let co=$f(($3=($1=$f(cf*au),$2=$f($f($f(ca - 0.07999999821186066)/ $f(ap.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(ap.wide*0.5)+ this.hem)*co),$f($f($f($f($f(ap.lines)*1.2400000095367432)*0.5)+ this.hem)*co),co];
}
}
Weigh(aO,ap,bt,aI,au,aK,ce,ca){let $1,$2,$3;{this.Rooms(bt,aI,aK,ce,ca,null);
for(let cl of this.xs){{for(let cm of this.ys){{let M=($1=new _18(),($1.x=cl),($1.y=cm),($1.w=bt),($1.h=aI),($1.ahead=aK.ahead),($1.far=aK.far),$1);
let cn=_76(M,ce);
let an=(($f(cl - bt)>=$f(aK.x + aK.w))?1:(($f(cl + bt)<=$f(aK.x - aK.w))?(-1):0));
let bH=($f(cm + aI)<=$f(aK.y - $f(aK.h*0.5)));
let ck=(aK.far<1.7000000476837158);
let cc=$f($f($f($f($f($f($f($f($f($f($f(cn*4000)+((cn>0)?60:0))+ $f(M.Apart(aK)*7))+ $f(($2=$f($f(2*bt)- $f(ca*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((ap==null)?0:$f($f($f(($3=(ap.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(ap.uneven*0.30000001192092896))))+ $f($f(1 - au)*3))+((an !==0)?$f(Math.abs($f(cm - aK.y))*0.800000011920929):(bH?0.1599999964237213:0.10000000149011612)))+(((ck&&(an===0))&&!bH)?6:0))+(((ck&&(an !==0))&&($f(cm - aI)>aK.y))?2:0))-(((an !==0)&&(((aK.x>0)?(-1):1)===an))?0.05000000074505806:0))+ $f(Math.abs(cl)*0.05000000074505806));
aO.push([cc,M,ap,au,an]);
}
}
}}
}
}
}
class _1e{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _1e();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cv,ap,cw){{return((this.s !==0)?$f(ap + $f($f(this.s)*$f($f(cw + cv)+ this.gap))):$f(ap + $f(this.gap*cw)));
}
}
}
class _1f{
constructor(){this.ahead=new _16();this.aspect=0;this.eye=new _16();this.right=new _16();this.tall=0;this.up=new _16();}
$copy(){const o=new _1f();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(M,cv,bC){let $1,$2,$3,$4,$5;{let cx=_6l(M,this.eye);
let as_=_6c(cx,this.ahead);
let ab=_6c(cx,this.right);
let bW=_6c(cx,this.up);
let au=$f(bC / $f($f(2*this.tall)*($1=$f(as_ - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ap=($2=new _18(),($2.w=$f(cv.x*au)),($2.h=$f(cv.y*au)),($2.ahead=as_),($2.far=$f(Math.sqrt($f($f($f(cx.x*cx.x)+ $f(cx.y*cx.y))+ $f(cx.z*cx.z))))),($2.much=1),$2);
if((as_>0.11999999731779099)){($3=[$f(ab / $f($f(as_*2)*this.tall)),$f(bW / $f($f(as_*2)*this.tall))],(ap.x=$3[0]),(ap.y=$3[1]));
}else{($4=[((ab<0)?(-9):9),_5h($f(bW / $f($f(($5=Math.abs(ab),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ap.x=$4[0]),(ap.y=$4[1]));
}return ap;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cy,cz,cA,ae,cB,ca){let $1;{($1=[cy,cz,cA,ae,cB,ca],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _1g(ab,cv){{return _5h(ab,(-cv),cv);
}
}
function _1h(cC,cD,cE){{return(cC?cD:cE);
}
}
function _1i(cF,cG,e){{(cG.v=$f(cG.v + $f($f($f((-cF.v)*180)- $f(cG.v*16))*e)));
(cF.v=$f(cF.v + $f(cG.v*e)));
}
}
function _1j(M,cH,y){{let bG=new _15().$new($f(M.x - cH.x),$f(M.z - cH.z));
let cI=$f(Math.atan2(bG.x,bG.y));
let cb=$f(bG.magnitude + 0.03999999910593033);
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let ao of _78){{let aK=_66(new _15().$new($f(Math.sin($f(cI + ao))),$f(Math.cos($f(cI + ao)))),((au===0)?0.44999998807907104:0.30000001192092896));
if((((_67(bG,aK).magnitude>cb)&&y($f(M.x + $f(aK.x*0.5)),$f(M.z + $f(aK.y*0.5))))&&y($f(M.x + aK.x),$f(M.z + aK.y)))){return aK;
}}
}
}}
return null;
}
}
function _1k(M,cJ,aM,cH){{let Z=new _15().$new($f(cH.x - M.x),$f(cH.z - M.z));
let cK=Z.magnitude;
if(((((cK>2.3499999046325684)||(Math.abs($f(cH.y - M.y))>1.600000023841858))||(_64(Z,cJ)<=0))||(Math.abs($f($f(Z.x*cJ.y)- $f(Z.y*cJ.x)))>=0.8999999761581421))){return 1;
}return _5j($f($f($f(cK - 1.2000000476837158)- $f(aM*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1l(ab,bW,ac,cL){{{let aI=((((Math.imul((ab>>>0),374761393)>>>0)+(Math.imul((bW>>>0),668265263)>>>0)>>>0)+(Math.imul((ac>>>0),2147483647)>>>0)>>>0)+(Math.imul((cL>>>0),2246822519)>>>0)>>>0);
(aI=(Math.imul(((aI ^(aI>>>13))>>>0),1274126177)>>>0));
(aI=((aI ^(aI>>>16))>>>0));
(aI=(Math.imul(((aI ^(aI>>>15))>>>0),2246822519)>>>0));
(aI=((aI ^(aI>>>13))>>>0));
return $f($f(((aI&16777215)>>>0))/ 16777215);
}
}
}
function _1m(cM,cN,cO){{let cP=1;
let cQ=$f(1.2999999523162842 + cO);
let cR=$f(cN - 1);
let cS=$f(cM - 1.2999999523162842);
return $f(Math.atan2($f($f(cP*cS)- $f(cQ*cR)),$f($f(cP*cR)+ $f(cQ*cS))));
}
}
function _1n(cM,cN,cO){{return $f(Math.sqrt($f($f(cN*cN)+ $f($f(cM + cO)*$f(cM + cO)))));
}
}
function _1o(cT,cU,cV){{return $f($f(cT*$f(Math.exp($f((-0.4000000059604645)*Math.abs($f(1.5707963705062866*_5j($f(cU / 0.800000011920929))))))))*$f(Math.exp($f((-0.4000000059604645)*Math.abs(cV)))));
}
}
function _1p(al){{return $f(Math.exp($f((-0.4000000059604645)*Math.abs(al))));
}
}
function _1q(cM,cN,cO,cU,cV){let $1,$2;{let ar=$f(Math.sqrt($f($f(cN*cN)+ $f($f(cM + cO)*$f(cM + cO)))));
if((cV !==0)){(ar=$f($f($f(Math.sqrt($f($f(1*1)+ $f($f(1.2999999523162842 + cO)*$f(1.2999999523162842 + cO)))))+($1=$f(cM - 1.2999999523162842),$2=$f(cN - 1),$f(Math.sqrt($f($f($2*$2)+ $f($f($1 + 0)*$f($1 + 0)))))))+ $f(0.09000000357627869*Math.abs(cV))));
}return $f(ar +((0>cU)?0:cU));
}
}
function _1r(cU){{return $f(1.5707963705062866*_5j($f(cU / 0.800000011920929)));
}
}
function _1s(b,cW,cX,cM,cN,cO){let $1,$2,$3,$4,$5,$6;{let cY=($1=$f(1.2999999523162842 + cO),$2=$f(cN - 1),$3=$f(cM - 1.2999999523162842),$f(Math.atan2($f($f(1*$3)- $f($1*$2)),$f($f(1*$2)+ $f($1*$3)))));
let q=($4=$f(1.2999999523162842 + cO),$5=$f(cX - 1),$6=$f(cW - 1.2999999523162842),$f(Math.atan2($f($f(1*$6)- $f($4*$5)),$f($f(1*$5)+ $f($4*$6)))));
if((b===0)){let by=(($f(cM - 1.2999999523162842)>0.05000000074505806)&&($f(cW - 1.2999999523162842)>0.05000000074505806));
return(((by&&($f(q*cY)<0))&&(Math.abs($f(q - cY))<1.5))?cY:0);
}
let cZ=$f(cY - q);
if((cZ>3.1415927410125732)){(cZ=$f(cZ - 6.2831854820251465));
}if((cZ<(-3.1415927410125732))){(cZ=$f(cZ + 6.2831854820251465));
}let u=$f(b + cZ);
return(($f(u*b)<=0)?0:_5h(u,(-19),19));
}
}
function _1t(da){{(_79.why=da);
(_79.asked=(_79.asked + 1|0));
}
}
function _1u(I){{return(I<2);
}
}
function _1v(G,H){{return((Math.abs(G)<0.10000000149011612)?0:((H>32)?(-G):G));
}
}
function _1w(aa,K,db,M){{let aM=(db?aa.upLaden:aa.up);
if((K<0)){(aM=$f(aM*aa.downTimesAsFast));
}return((aa.pullsAtEachRung<=0)?aM:$f(aM*$f(1 - $f(aa.pullsAtEachRung*$f(Math.cos($f($f($f(M / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1x(dc,bh,dd,de){let $2,$3,$4;{const df=()=>{let $1;{return $f(bh.syllable*$f(1 + $f(bh.spread*$f($f(2*de(($1=dg,(dg=($1 + 1|0)),$1)))- 1))));
}
};
let dh=[];
let s=bh.before;
let dg=0;
{let au=0;
for(;(au<$i(bh.lead));(au=(au + 1|0))){let di=df();
dh.push(($2=new _g(),($2.at=s),($2.seconds=di),($2.pitch=dd),($2.loud=$f(bh.loud*0.5)),$2));
(s=$f(s + di));
}
}
if((bh.lead>0)){(s=$f(s + bh.leadGap));
}let dj=_20(dc);
let dk=0;
{let dl=0;
for(;(dl<dj.length);(dl=(dl + 1|0))){let dm,dn;($3=$at(dj,dl),(dm=$3[0]),(dn=$3[1]));
let do_=0;
for(let bt of dm){{(do_=(do_ + _22(bt)|0));
}}
let M=0;
{let dp=0;
for(;(dp<dm.length);(dp=(dp + 1|0))){let dq=_22($at(dm,dp));
let dr=_21($at(dm,dp));
let ds=((dq===1)&&_1y($at(dm,dp)));
{let au=0;
for(;(au<dq);(au=(au + 1|0)),(M=(M + 1|0))){let di=df();
let dt=((bh.stress==="first")?(au===0):((bh.stress==="last")?(au===(dq - 1|0)):false));
let du=((do_ - 1|0)- M|0);
let H=dd;
if((dn&&(du<2))){(H=$f(H + $f($f(bh.question*$f((2 - du|0)))/ 2)));
}else{if((!dn&&(du<3))){(H=$f(H + $f($f(bh.fall*$f((3 - du|0)))/ 3)));
}}let dv=$f($f(bh.loud*((dt||(bh.stress==="even"))?1:0.75))*((Math.imul(M,2)>=do_)?bh.second:1));
dh.push(($4=new _g(),($4.at=s),($4.seconds=di),($4.pitch=H),($4.loud=dv),($4.stressed=dt),($4.small=ds),($4.ends=(du===0)),($4.word=dk),($4.sentence=dl),($4.onset=$at(dr,au)[0]),($4.vowel=$at(dr,au)[1]),$4));
(s=$f(s + di));
}
}
(dk=(dk + 1|0));
if((dp<(dm.length - 1|0))){(s=$f(s + bh.wordGap));
if(_4r($at(dm,dp))){(s=$f(s + bh.afterNumber));
}}
}
}
if((dl<(dj.length - 1|0))){(s=$f(s + bh.sentenceGap));
}}
}
return dh;
}
}
function _1y(dw){{return Murmur_smallWords.has($trim($lower(dw),[46,44,63,33,59,58,39]));
}
}
function _1z(dh){let $1;{return((dh.length===0)?0:($1=$at(dh,(dh.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _20(dx){{let aO=[];
let dc=[];
for(let dy of dx.split($char(32))){{if((dy.length===0)){continue;
}if((_22(dy)>0)){dc.push(dy);
}let dz=$code(dy,(dy.length - 1|0));
if((((dz===46)||(dz===63))||(dz===33))){if((dc.length>0)){aO.push([dc,(dz===63)]);
}(dc=[]);
}
}
}
if((dc.length>0)){aO.push([dc,false]);
}return aO;
}
}
function _21(dw){{let aO=[];
for(let dA of $lower(dw).split($char(45))){{let ch=_22(dA);
let bG=aO.length;
let dB=32;
let q=32;
for(let am of $chars(dA)){{if(!$letter(am)){continue;
}if(("aeiouy".indexOf($char(am))<0)){(dB=am);
}else{if(("aeiouy".indexOf($char(q))<0)){if(((aO.length - bG|0)<ch)){aO.push([dB,am]);
}(dB=32);
}
}(q=am);
}
}
{while((((aO.length - bG|0)<ch))){aO.push([dB,101]);
}}
}
}
return aO;
}
}
function _22(dw){{let dg=0;
for(let dA of $lower(dw).split($char(45))){{let dC=0;
let dD=0;
let dE=false;
for(let am of $chars(dA)){{if(!$letter(am)){continue;
}(dD=(dD + 1|0));
let bY=("aeiouy".indexOf($char(am))>=0);
if((bY&&!dE)){(dC=(dC + 1|0));
}(dE=bY);
}
}
if((dD===0)){continue;
}let dF=$text($chars(dA).filter((v)=>$letter(v)));
if((((dC>1)&&dF.endsWith("e"))&&!dF.endsWith("le"))){(dC=(dC - 1|0));
}(dg=(dg + Math.max(1,dC)|0));
}
}
return dg;
}
}
function _23(dG){{let aa=new _d();
if(!dG){return aa;
}let bA=new _0();
(aa.up=bA.ladderUp);
(aa.upLaden=bA.ladderUpLaden);
(aa.downTimesAsFast=bA.ladderDownTimesAsFast);
(aa.pullsAtEachRung=bA.ladderPullsAtEachRung);
return aa;
}
}
function _24(h,dH){{return $f($f(4*h)/ dH);
}
}
function _25(dG){let $1;{let dg=new _1();
if(!dG){return dg;
}let bA=new _0();
(dg.walkPace=bA.walkPace);
(dg.runTimesAsFast=bA.runTimesAsFast);
(dg.startsIn=bA.startsIn);
(dg.stopsIn=bA.stopsIn);
(dg.turnsRoundIn=bA.turnsRoundIn);
(dg.jumpSpeed=$f($f(4*bA.jumpHigh)/ bA.jumpHangs));
(dg.fallsBy=($1=bA.jumpHangs,$f($f(8*bA.jumpHigh)/ $f($1*$1))));
(dg.jumpLateBy=bA.jumpLateBy);
(dg.jumpEarlyBy=bA.jumpEarlyBy);
(dg.steersInAir=bA.steersInAir);
(dg.keepsToGround=bA.keepsToGround);
(dg.stepUp=bA.stepUp);
(dg.slidesByStepsAt=bA.slidesByStepsAt);
(dg.stepsEaseIn=bA.stepsEaseIn);
(dg.hoistsUp=bA.hoistsUp);
(dg.ropeLadderPace=bA.ropeLadderPace);
(dg.swimPace=bA.swimPace);
(dg.swimHardTimesAsFast=bA.swimHardTimesAsFast);
(dg.floatsUpBy=bA.floatsUpBy);
(dg.headAboveWater=bA.headAboveWater);
(dg.haulsOutAfter=bA.haulsOutAfter);
(dg.diveOut=bA.diveOut);
(dg.diveUp=bA.diveUp);
(dg.waterStops=bA.waterStops);
(dg.divesLookingDown=bA.divesLookingDown);
(dg.diveKeepsLook=bA.diveKeepsLook);
(dg.haulsOntoRaftIn=bA.haulsOntoRaftIn);
(dg.haulsOntoHullIn=bA.haulsOntoHullIn);
(dg.posesIn=bA.posesIn);
(dg.liesBackIn=bA.liesBackIn);
(dg.headBobs=bA.headBobs);
(dg.headBobsRound=bA.headBobsRound);
(dg.stepLong=bA.stepLong);
(dg.stepLongerByPace=bA.stepLongerByPace);
(dg.landingDips=bA.landingDips);
(dg.waterEasesIn=bA.waterEasesIn);
return dg;
}
}
function _26(h,dH){{return $f($f(8*h)/ $f(dH*dH));
}
}
function _27(an,cv,dI,dJ){{(an.feet.z=_5h(an.feet.z,$f((-dI)*0.41999998688697815),$f(dI*0.41999998688697815)));
(an.feet.x=_5h(an.feet.x,(-cv),cv));
(an.feet.y=dJ);
}
}
function _28(dg,an,aJ,cv,dI,cC,e){{let dK=_3p(aJ);
let dL=$f(Math.sqrt($f($f($f(dK.x*dK.x)+ $f(dK.y*dK.y))+ $f(dK.z*dK.z))));
let dM=_29(dg,cC);
if((dL<=dM)){return 0;
}(an.feet=_4b(an.feet.$copy(),dK,dL,dM,dg.slidesBy,dg.slidesAtMost,e));
return(_4c(an.feet.$copy(),cv,dI,dL,dM,cC,dg.tippedOffFrom)?2:1);
}
}
function _29(dg,cC){{return(cC?dg.slipsOnRaft:dg.slipsInHull);
}
}
function _2a(dg,an,dN,dO,db,dP,e){{let aM=$f($f(dg.deckPace*_37(dg,dO,db))*dP);
if((((dg.startsIn<=0)&&(dg.stopsIn<=0))&&(dg.turnsRoundIn<=0))){return _4g(an.yaw,dN,$f(aM*e));
}(an.pace=_36(dg,an.pace,_4g(an.yaw,dN,aM),e));
return _6j(an.pace,e);
}
}
function _2b(dg,an,dQ,dR){{(an.diving=true);
(an.diveWet=false);
(an.rise=0);
(an.diveLook=an.pitch);
(an.diveSpeed=_46(dQ,dR,dg.diveOut,dg.diveUp));
}
}
function _2c(dS){{{let cx=1;
for(;(cx<=3.009999990463257);(cx=$f(cx + 0.5))){if((dS(cx)<1.5)){return false;
}}}
return true;
}
}
function _2d(dg,an,dT,e){{let dU=false;
if(!an.diveWet){(an.diveSpeed=_6k(an.diveSpeed,_6j(_6h(),$f(dg.fallsBy*e))));
(dU=(an.diveWet=($f(an.at.y + dg.eyesHigh)<=dT)));
}
else{(an.diveSpeed=_6j(an.diveSpeed,$f(Math.exp($f((-e)*dg.waterStops)))));
}(an.at=_6k(an.at,_6j(an.diveSpeed.$copy(),e)));
return dU;
}
}
function _2e(dg,an,dT,dV,e){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!an.diveWet&&(dV>dT))&&(an.at.y<=dV))){(an.diving=(an.swimming=(an.inAir=false)));
(an.at.y=dV);
(an.rise=0);
(an.fly=_6o());
return 1;
}
if((an.at.y<$f($f($f(dV + 0.20000000298023224)- dg.eyesHigh)+ 0.8999999761581421))){(an.at.y=$f($f(dV + 1.100000023841858)- dg.eyesHigh));
(an.diveSpeed.y=($1=an.diveSpeed.y,(($1>0)?$1:0)));
}
let dW=$f(($2=(-an.diveSpeed.y),$3=new _15().$new(an.diveSpeed.x,an.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(an.pitch=($4=an.pitch,$5=_5h(dW,_2f(dg,an),80),$6=$f(160*e),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(an.swimming=true);
(an.floatAt=dT);
(an.under=($7=$f($f(dT + dg.headAboveWater)- $f(an.at.y + dg.eyesHigh)),((0>$7)?0:$7)));
if((!an.diveWet||(($8=an.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(an.diving=false);
return 2;
}
}
function _2f(dg,an){let $1,$2;{return(((dg.diveKeepsLook<=0)||an.diveWet)?(-30):($1=_5h(an.diveLook,(-30),80),$2=dg.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_5j($2)))));
}
}
function _2g(dg,H,K){{return(((dg.divesLookingDown>0)&&K)&&(H>=dg.divesLookingDown));
}
}
function _2h(dg,an){{(an.bodyYaw=an.yaw);
_2l(dg,an);
(an.pose=3);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _2i(an,dQ,u){dQ=$copy(dQ);{(dQ.y=0);
(an.stagger=_6k(an.stagger,dQ));
(an.staggeredAt=u);
}
}
function _2j(an,u,e){{if(((u - an.staggeredAt)>1.5)){(an.stagger=_6o());
}let aK=an.stagger;
(an.stagger=_3c(an.stagger,e));
return aK;
}
}
function _2k(dg,an,aX,dX,cC,dT,at,dY,cA,G,e){let $1,$2,$3;{if((!dY&&!cA)){(an.haul=0);
return 1;
}
let dZ=((dY&&cA)&&(G>0.30000001192092896));
(an.haul=($1=an.haul,(dZ?$f($1 + $f(e / $f((cC?dg.haulsOntoRaftIn:dg.haulsOntoHullIn)*$f(1 + $f(0.25*at))))):($2=$f($1 - $f(e*0.6000000238418579)),((0>$2)?0:$2)))));
if((an.haul>=1)){(an.haul=0);
return 2;
}
(an.at=_3q(aX,_3s(aX,dX),dT,dg.headAboveWater,dg.eyesHigh,an.haul));
(an.swimming=true);
(an.under=0);
(an.floatAt=dT);
(an.moving=($3=an.moving,$f($3 + $f($f((dZ?1:0)- $3)*_5j($f(1 - $f(Math.exp($f((-e)/ 0.25)))))))));
return 0;
}
}
function _2l(dg,an){let $1;{let Z=($1=an.pitch,(($1<(-40))?$1:(-40)));
if((dg.liesBackIn>0)){(an.tilts=$f(Z - an.pitch));
}else{(an.pitch=Z);
}}
}
function _2m(an,ea){let $1;{(an.yaw=$f(an.yaw + ea.x));
if(((an.pose===3)||an.onEdge)){(an.yaw=($1=an.bodyYaw,$f($1 + _5h(_5l($1,an.yaw),(-120),120))));
}else{(an.bodyYaw=an.yaw);
}(an.pitch=_5h($f(an.pitch - ea.y),(-80),((an.pose===3)?40:85)));
}
}
function _2n(dg,an,ae,eb,az,e){let $1,$2;{let aG=$f(1 - $f(Math.exp($f((-e)/ dg.posesIn))));
(an.restLowered=$f(ae - _3g(an.pose,eb,ae)));
(an.lowered=($1=an.lowered,$f($1 + $f($f($f(an.restLowered + az)- $1)*_5j(aG)))));
(an.backBy=($2=an.backBy,$f($2 + $f($f(((an.pose===3)?0.36000001430511475:0)- $2)*_5j(aG)))));
if(((an.tilts===0)||(dg.liesBackIn<=0))){return;
}let aK=((Math.abs(an.tilts)<0.05000000074505806)?an.tilts:$f(an.tilts*$f(1 - $f(Math.exp($f((-e)/ dg.liesBackIn))))));
(an.pitch=$f(an.pitch + aK));
(an.tilts=$f(an.tilts - aK));
}
}
function _2o(dg,an,J){{if((!J||(an.pose===0))){return J;
}let bm=(an.pose>=2);
_2q(dg,an);
return !bm;
}
}
function _2p(dg,an,ec,v,w,x,y,z,ed,ee){let $1;{let A=((an.pose===3)||((v&&(an.pose===2))&&ee()));
let cq=($1=_3i(an.pose,v,w,x,y,z,A),(ec.Down?3:$1));
if((cq===an.pose)){return false;
}if(((cq===2)&&!(an.pose>=2))){(an.bodyYaw=an.yaw);
(an.onEdge=ed());
}
if((cq===3)){_2l(dg,an);
}if((cq>=2)){(an.pose=cq);
}else{_2q(dg,an);
}(an.pose=cq);
return true;
}
}
function _2q(dg,an){let $1;{if(((dg.liesBackIn>0)&&(an.pose===3))){(an.tilts=($1=$f((-5)- an.pitch),((0>$1)?0:$1)));
}(an.pose=0);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _2r(dg,an,ef,af,eg,eh){{(an.bodyYaw=(an.yaw=ef));
(an.pose=af);
(an.onEdge=eg);
(an.restingAt=eh);
if((af===3)){_2l(dg,an);
}}
}
function _2s(an,dT,e){{(an.floatAt=dT);
(an.under=0);
(an.breath=_5j($f(an.breath + $f(e / 3))));
}
}
function _2t(dg,an,ei,e){{if((dg.waterEasesIn>0)){if(ei){(an.eyesOff=$f(an.eyesOff + $f(an.eyeWas - an.at.y)));
}(an.eyesOff=$f(an.eyesOff*$f(Math.exp($f((-e)/ dg.waterEasesIn)))));
}
(an.eyeWas=an.at.y);
}
}
function _2u(dg,an,dT,dV,ej,e){let $1,$2,$3;{let b=an.swimming;
let ek=(an.at.y>($1=$f(dV + 0.029999999329447746),$2=$f($f(dT + dg.headAboveWater)- dg.eyesHigh),(($1>$2)?$1:$2)));
(an.settledWater=(ej?dT:($3=an.settledWater,$f($3 + $f($f(dT - $3)*_5j($f(1 - $f(Math.exp($f((-e)/ dg.waterSettlesIn))))))))));
(an.swimming=(_45($f(dT - dV),$f(an.settledWater - dV),b,dg.eyesHigh,dg.swimsFromDeep,dg.swimMargin)&&(b||!ek)));
let el=((an.swimming&&!b)&&an.inAir);
if(el){(an.under=_5h($f((-an.rise)*0.11999999731779099),0,1));
(an.floatAt=dT);
}
if(an.swimming){(an.inAir=false);
}return((an.swimming===b)?0:(el?2:(b?3:1)));
}
}
function _2v(an,aE){{if((aE<0.4000000059604645)){(an.under=$f(an.under + $f(0.4000000059604645 - aE)));
}}
}
function _2w(dg,an,ay,H,G,e){{(an.breath=_5j($f(an.breath +((an.under>0.05000000074505806)?$f((-e)/ dg.breathLasts):$f(e / 3)))));
if((an.under>0)){(an.at=_6l(an.at,_3o(ay,H,G)));
}(an.at.y=$f($f($f(an.floatAt + dg.headAboveWater)- an.under)- dg.eyesHigh));
(an.stroke=$f(an.stroke + $f($f(((an.under>0)?0.5:0.3499999940395355)*$f(1 - an.moving))*e)));
}
}
function _2x(dg,an,H,G,dT,em,en,eo,e){let $1,$2,$3,$4,$5,$6;{(an.floatAt=($1=an.floatAt,$2=$f($1 + $f($f(dT - $1)*_5j($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5j(dg.swimCalm)))))))))),($3=$f($f(dT - dg.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let aJ=_4e(H,G,dg.swimPace,an.under,an.breath,en,dg.floatsUpBy,dg.swimsDownAgainst);
let aH=($4=dg.divesDeepest,$6=($5=$f(em - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(an.under=_5h($f(an.under + $f(aJ*e)),0,aH));
if((eo>=0)){(an.under=_5h(eo,0,aH));
(an.breath=1);
}
return $f($f(an.floatAt + dg.headAboveWater)- an.under);
}
}
function _2y(dg,an){{if((dg.stepLong>0)){return $f($f($f(dg.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*an.footfall)))));
}let aF=$f(an.stroke*2.5999999046325684);
let ep=$f(dg.headBobs*Math.abs($f(Math.sin(aF))));
return((dg.headBobsRound<=0)?ep:$f(ep + $f($f($f($f($f(dg.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(2*aF)))))- ep)*_5j(dg.headBobsRound))));
}
}
function _2z(dg,an){{return((dg.landingDips>0)?$f(_2y(dg,an)+ _5h(an.dip,(-0.3499999940395355),0.10000000149011612)):_2y(dg,an));
}
}
function _30(dg,an,dV,J,em,e){let $1,$2,$3,$4;{let eq=((an.at.y<=$f(dV + 0.029999999329447746))||((!an.inAir&&(an.rise<=0))&&(an.at.y<=$f(dV + dg.keepsToGround))));
let bM=_34(dg,an,eq,J,em,e);
if(bM){(an.rise=dg.jumpSpeed);
}else{if(((eq&&(dg.keepsToGround>0))&&(an.at.y>dV))){(an.at.y=dV);
}}if((!eq||(an.rise>0))){(an.rise=($1=$f(an.rise - $f(dg.fallsBy*e)),$2=(-dg.fallsAtMost),(($1>$2)?$1:$2)));
(an.at.y=$f(an.at.y + $f(an.rise*e)));
}
if((an.at.y<=dV)){if(an.inAir){_33(dg,an,(-an.rise));
}(an.at.y=dV);
(an.rise=0);
}
(an.inAir=(an.at.y>$f(dV + 0.029999999329447746)));
(an.jumpTop=($3=an.jumpTop,$4=an.at.y,(($3>$4)?$3:$4)));
return bM;
}
}
function _31(dg,an,e){{if((dg.landingDips>0)){_1i($lends(an,'dip',true),$lends(an,'dipSpeed',true),e);
}}
}
function _32(dg,an,ay,cq,dV,er,es,dN,e){{if((!es&&_3w(an.swimming,an.inAir,dV,er,ay,an.at.y,dg.scrambleUp))){(an.at=cq.$copy());
}else{(er=dV);
}_35(dg,an,ay,dN,e);
return er;
}
}
function _33(dg,an,et){{(an.dipSpeed=$f(an.dipSpeed - $f(_5h(et,0,9)*dg.landingDips)));
}
}
function _34(dg,an,eq,dn,em,e){{(an.askedJump=(dn?0:$f(an.askedJump + e)));
(an.offGround=(eq?0:$f(an.offGround + e)));
if(eq){(an.leapt=false);
}let eu=(eq||(((dg.jumpLateBy>0)&&!an.leapt)&&(an.offGround<=dg.jumpLateBy)));
let ev=(dn||((dg.jumpEarlyBy>0)&&(an.askedJump<=dg.jumpEarlyBy)));
if(((!eu||!ev)||(em>=0.5))){return false;
}(an.leapt=true);
(an.askedJump=1000);
(an.jumpedFrom=an.at.$copy());
(an.jumpTop=an.at.y);
return true;
}
}
function _35(dg,an,ay,dN,e){let $1;{if((((dg.stepLong>0)&&(e>0))&&!an.inAir)){(an.footfall=($1=$f(an.footfall + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))/ $f(dg.stepLong + $f($f(dg.stepLongerByPace*$f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z)))))/ e)))),_5h($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(an.stroke=_3x(an.stroke,ay,an.swimming));
(an.moving=_49(an.moving,dN,e));
}
}
function _36(dg,aM,bP,e){let $1,$2,$3,$4;{let u=$f(Math.sqrt($f($f($f(aM.x*aM.x)+ $f(aM.y*aM.y))+ $f(aM.z*aM.z))));
let ew=$f(Math.sqrt($f($f($f(bP.x*bP.x)+ $f(bP.y*bP.y))+ $f(bP.z*bP.z))));
let ex=((ew<$f(u*0.5))?dg.stopsIn:((u<0.009999999776482582)?dg.startsIn:($1=dg.startsIn,$2=dg.turnsRoundIn,$4=$f($f(1 - $f(_6c(aM,bP)/($3=$f(u*ew),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_5j($4))))));
if((ex<=0)){return bP;
}return _6f(aM,bP,$f($f($f(dg.walkPace*dg.runTimesAsFast)/ ex)*e));
}
}
function _37(dg,dO,db){{return(dO?$f(dg.runTimesAsFast*(db?dg.runLadenShare:1)):1);
}
}
function _38(dg,an,ey,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let ez=($1=an.swimming,$2=ey.hauls,$3=dg.swimPace,$4=ey.strokesHard,$5=dg.swimHardTimesAsFast,$6=ey.wearySlows,$7=ey.weary,$8=dg.walkPace,$9=_37(dg,ey.runs,ey.laden),$10=ey.going,$11=ey.crouches,$12=dg.wadePace,$13=ey.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_5j(((0.15000000596046448 !==1.100000023841858)?_5j($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let bP=_6j(ey.heading,ez);
if(!an.inAir){(an.pace=_36(dg,an.pace,bP,e));
(an.fly=_6k(an.pace,ey.pushed));
}
else{if(((dg.steersInAir>0)&&(($15=ey.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(an.fly=_6f(an.fly,bP,$f(dg.steersInAir*e)));
}(an.pace=an.fly);
}
return _6j(an.fly,e);
}
}
function _39(O,P,Q,R,U,X){{if((((O<=0)||(P<O))||(R>0))){return 1;
}return((Q>=O)?(Number.isNaN(U)?30:_5h(U,4,60)):X);
}
}
function _3a(dn){{return(Number.isNaN(dn)?30:_5h(dn,4,60));
}
}
function _3b(ab){{(ab=_5j(ab));
return $f($f(ab*ab)*$f(3 - $f(2*ab)));
}
}
function _3c(eA,e){{let dY=_6j(eA,$f(Math.exp($f((-e)/ 0.30000001192092896))));
return(($f($f($f(dY.x*dY.x)+ $f(dY.y*dY.y))+ $f(dY.z*dY.z))<9.999999974752427E-07)?_6o():dY);
}
}
function _3d(aa){{return((aa===3)?0.36000001430511475:0);
}
}
function _3e(eB,n){{return(Math.abs($f(n - eB))<0.3499999940395355);
}
}
function _3f(eC,eD,eB){{(eB.v=0);
{let cx=0.05000000074505806;
for(;(cx<=0.8001000285148621);(cx=$f(cx + 0.05000000074505806))){let aI=eD(cx);
if(($f(eC - aI)>0.4000000059604645)){(eB.v=$f(cx - 0.11999999731779099));
return true;
}
if((Math.abs($f(aI - eC))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _3g(aa,eb,ae){let $1;{return($1=aa,$1===1?(eb?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ae:$throw('SwitchExpressionException'));
}
}
function _3h(eE,eF){{return $f(eF + _5h(_5l(eF,eE),(-120),120));
}
}
function _3i(u,v,w,x,y,z,A){{if(!y){return 0;
}if(((u>=2)&&w)){return 0;
}if(((u===1)&&x)){return 0;
}if(((u===3)&&!A)){return 2;
}if(!v){return u;
}switch(u){
case 0:{return(((w||x)||!z)?(x?0:1):2);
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
function _3j(aa){{return((aa===1)?0.5:1);
}
}
function _3k(aa){{return(aa>=2);
}
}
function _3l(aB){{return $dl(Math.floor((aB*60)));
}
}
function _3m(cC,eG,eH,at){{return $f((cC?eG:eH)*$f(1 + $f(0.25*at)));
}
}
function _3n(eI,dZ,e,eJ){let $1;{return(dZ?$f(eI + $f(e / eJ)):($1=$f(eI - $f(e*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _3o(ay,H,eK){{return _6j(_6j(ay,$f(1 - $f(Math.cos($f(H*0.01745329238474369))))),_5j(eK));
}
}
function _3p(bY){{return new _16().$new_Single_Single_Single(bY.x,0,bY.z);
}
}
function _3q(aX,dR,dT,eL,eM,eI){let $1,$2;{let cy=$f(($1=$f(dT + eL),$2=$f(aX.y - 0.25),(($1>$2)?$1:$2))+ $f(eI*0.75));
return _6k(new _16().$new_Single_Single_Single(aX.x,$f(cy - eM),aX.z),_6j(dR,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_5j(eI)))));
}
}
function _3r(eN,eO,e){{return $f(eN + $f($f(eO - eN)*_5j($f(1 - $f(Math.exp($f((-e)/ 0.25)))))));
}
}
function _3s(aX,dX){{let dR=_6l(aX,dX);
(dR.y=0);
return(($f($f($f(dR.x*dR.x)+ $f(dR.y*dR.y))+ $f(dR.z*dR.z))>9.999999747378752E-05)?dR.normalized:_6i());
}
}
function _3t(H,eP,eQ){{return _5h($f(H - eP),(-80),(eQ?40:85));
}
}
function _3u(eR){{return $f(0.4000000059604645 - eR);
}
}
function _3v(u,eS){{return((u - eS)>1.5);
}
}
function _3w(eT,bL,dV,er,ay,bW,eU){let $1;{return((eT||($f(er - dV)<($1=$f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((bW>=$f(er - eU))&&bL));
}
}
function _3x(eV,ay,eT){{return $f(eV + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*(eT?0.8999999761581421:0.75)));
}
}
function _3y(eW,eL,eX,eM){{return $f($f($f(eW + eL)- eX)- eM);
}
}
function _3z(bK){{return _5h($f((-bK)*0.11999999731779099),0,1);
}
}
function _40(eY,eV){{return $f($f(0.03500000014901161*$f(Math.sin($f(eV*2.200000047683716))))*(eY?0.30000001192092896:1));
}
}
function _41(eT,eZ,fa,fb,fc,fd,fe,ff,fg,dW,aM,fh,em){let $1;{return $f(eZ*(eT?$f($f(fa*(fb?fc:1))*$f(1 - $f(fd*fe))):($1=$f($f($f(ff*fg)*dW)*aM),$f($1 + $f($f(fh - $1)*_5j(((0.15000000596046448 !==1.100000023841858)?_5j($f($f(em - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _42(bW,dV,dT,eL,eM){let $1,$2;{return(bW>($1=$f(dV + 0.029999999329447746),$2=$f($f(dT + eL)- eM),(($1>$2)?$1:$2)));
}
}
function _43(ac,dI){{return _5h(ac,$f((-dI)*0.41999998688697815),$f(dI*0.41999998688697815));
}
}
function _44(fi,eX,e,fj){{return _5j($f(fi +((eX>0.05000000074505806)?$f((-e)/ fj):$f(e / 3))));
}
}
function _45(em,fk,eT,eM,fl,fm){{if((em>$f(eM + fm))){return true;
}return(fk>$f(fl +(eT?(-fm):fm)));
}
}
function _46(dQ,dR,fn,fo){{return _6k(_6k(new _16().$new_Single_Single_Single(dQ.x,0,dQ.z),_6j(dR.normalized,fn)),_6j(_6n(),fo));
}
}
function _47(bK,e,aK,aH){let $1,$2;{return($1=$f(bK - $f(aK*e)),$2=(-aH),(($1>$2)?$1:$2));
}
}
function _48(eW,dT,e,fp,eL){let $1;{(eW=$f(eW + $f($f(dT - eW)*_5j($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_5j(fp)))))))))));
return($1=$f($f(dT - eL)+ 0.05000000074505806),((eW>$1)?eW:$1));
}
}
function _49(eN,dN,e){let $1,$2;{return($1=_5j(dN.magnitude),$2=$f(1 - $f(Math.exp($f((-e)/ 0.25)))),$f(eN + $f($f($1 - eN)*_5j($2))));
}
}
function _4a(ej,fq,dT,e,fr){{return(ej?dT:$f(fq + $f($f(dT - fq)*_5j($f(1 - $f(Math.exp($f((-e)/ fr))))))));
}
}
function _4b(d,dK,dL,dM,aK,aH,e){let $1;{return _6k(d,_6j(_6m(dK,dL),$f(($1=$f($f(dL - dM)*aK),(($1<aH)?$1:aH))*e)));
}
}
function _4c(d,cv,dI,dL,dM,cC,fs){let $1;{let r=((Math.abs(d.x)>cv)||(Math.abs(d.z)>$f(dI*0.41999998688697815)));
return(r&&(dL>($1=$f(dM +(cC?0:0.14000000059604645)),(($1>fs)?$1:fs))));
}
}
function _4d(eX,eN,e){{return $f($f(((eX>0)?0.5:0.3499999940395355)*$f(1 - eN))*e);
}
}
function _4e(H,G,fa,eX,fi,en,ft,fu){{let aJ=$f($f($f(Math.sin($f(H*0.01745329238474369)))*G)*fa);
if(((eX<=0)&&(H<25))){(aJ=0);
}if((fi<=0)){(aJ=(-1.600000023841858));
}else{if((eX>0)){(aJ=$f(aJ -((aJ>0)?fu:ft)));
}}if(en){(aJ=1.2000000476837158);
}return aJ;
}
}
function _4f(fv,em){let $1,$2;{return($2=($1=$f(em - 0.699999988079071),((0>$1)?0:$1)),((fv<$2)?fv:$2));
}
}
function _4g(eE,dN,ez){{return _6j(_63(_62(0,eE,0),new _16().$new_Single_Single_Single(dN.x,0,dN.y)),ez);
}
}
function _4h(bf,aN){{for(let bh of bf){{if((bh.id===aN)){return bh.asks;
}}}
return false;
}
}
function _4i(bf,aN){{for(let bh of bf){{if((bh.id===aN)){return true;
}}}
return false;
}
}
function _4j(fw){{return $f(4 + $f($f(8 - 4)*_5j($f($f(fw - 15)/ 15))));
}
}
function _4k(fx){{return((fx&8)!==0);
}
}
function _4l(fy,bg,fz,fA){{return(((fy|(bg?8:0))|(fz?16:0))|(fA?32:0));
}
}
function _4m(fx){{return((fx&32)!==0);
}
}
function _4n(fx){{return((fx&16)!==0);
}
}
function _4o(M,ay,fB,fC,fD,bz){let $1,$2;{let bG=new _15().$new($f(M.x - fB.x),$f(M.z - fB.z));
let aK=new _15().$new(ay.x,ay.z);
let b=bG.magnitude;
let f=aK.sqrMagnitude;
if((((fC<=0)||(f<1.000000013351432E-10))||(_64(bG,aK)>=0))){return ay;
}let ag=_5j($f((-_64(bG,aK))/ f));
let cb=_67(bG,_66(aK,ag)).magnitude;
let fE=($1=$f(b + fD),((fC<$1)?fC:$1));
if((cb>=$f(fE - 9.999999747378752E-06))){return ay;
}(bz.met=true);
let cI=((b>9.999999747378752E-05)?_6a(bG,b):_68(aK.normalized));
let g=new _15().$new(cI.y,(-cI.x));
let aM=aK.magnitude;
let fF=_64(aK,g);
if(((bz.side===0)||(!bz.turned&&(Math.abs(fF)>$f(0.30000001192092896*aM))))){(bz.side=((fF<0)?(-1):1));
}if(($f(fF*$f(bz.side))<$f(0.800000011920929*aM))){(fF=$f($f(0.800000011920929*aM)*$f(bz.side)));
}let Z=_67(bG,_66(g,fF));
if((Z.magnitude<fE)){(Z=_66(Z.normalized,fE));
}let fG=_69(Z,bG);
let aH=($2=((b<fC)?fD:0),((aM>$2)?aM:$2));
if((fG.magnitude>aH)){(fG=_66(fG.normalized,aH));
}return new _16().$new_Single_Single_Single(fG.x,ay.y,fG.y);
}
}
function _4p(fH){{return $f(0.46000000834465027*_5j($f(2 - fH)));
}
}
function _4q(ae,fH){let $1,$2,$3,$4;{let ar=$f(Math.sqrt(($1=$f(0.5625 - $f(ae*ae)),((0>$1)?0:$1))));
let fI=$f(0.5600000023841858*($2=$f(ar / 0.75),((1<$2)?1:$2)));
return((fH<=1)?($3=$f($f(ar + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(fI - $3)*_5j(fH)))):$f(fI*($4=$f(2 - fH),((0>$4)?0:$4))));
}
}
function _4r(dw){{let bt=$lower($trim(dw,[46,44,63,33,59,58]));
for(let dA of bt.split($char(45))){{if(((dA.length>0)&&((((_7c.indexOf(dA)>0)||(_7d.indexOf(dA)>1))||(dA==="hundred"))||(dA==="thousand")))){return true;
}}}
return false;
}
}
function _4s(fJ,M){{if((M<=$at($at(fJ,0),0))){return $at($at(fJ,0),1);
}{let aQ=1;
for(;(aQ<fJ.length);(aQ=(aQ + 1|0))){let ao=$at(fJ,(aQ - 1|0));
let ap=$at(fJ,aQ);
if((M<$at(ap,0))){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*(M - $at(ao,0)))/($at(ap,0)- $at(ao,0))));
}}
}
return $at($at(fJ,(fJ.length - 1|0)),1);
}
}
function _4t(an,u){let $1;{let ao;let aG=(an.over?u.over:1);
if((an.air==null)){return aG;
}let fK=(($1=u.air,($1 !=null&&((ao=$1),true)))?ao:0.5);
return(aG*Math.max(0,Math.min(1,((fK - $at(an.air,0))/($at(an.air,1)- $at(an.air,0))))));
}
}
function _4u(fL,fM){let $1,$2,$3;{let bO=(-1);
let eX=0;
{let aQ=0;
for(;(aQ<fL.canopies.length);(aQ=(aQ + 1|0))){let am=$at(fL.canopies,aQ);
if(($at(am,1)<($at(fM,1)+ 1))){continue;
}let aG=Math.max(0,Math.min(1,((1.25 -(($1=($at(am,0)- $at(fM,0)),$2=($at(am,2)- $at(fM,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(am,3)))/ 0.65)));
if((aG>eX)){($3=[aQ,aG],(bO=$3[0]),(eX=$3[1]));
}}
}
return [bO,eX];
}
}
function _4v(bY){{return Math.max(0,Math.min(1,bY));
}
}
function _4w(bz,ao,ap,fN,fO){let $1;{let aa=bz.Inside(ao);
let bB=bz.Inside(ap);
($1=[0,1],(fN.v=$1[0]),(fO.v=$1[1]));
{let aQ=0;
for(;(aQ<3);(aQ=(aQ + 1|0))){let fP=((aQ===1)?(-0.3):(-$at(bz.size,aQ)));
let fQ=$at(bz.size,aQ);
let cx=($at(bB,aQ)- $at(aa,aQ));
if((Math.abs(cx)<1E-06)){if((($at(aa,aQ)<fP)||($at(aa,aQ)>fQ))){return false;
}continue;
}
let an=((fP - $at(aa,aQ))/ cx);
let s=((fQ - $at(aa,aQ))/ cx);
(fN.v=Math.max(fN.v,Math.min(an,s)));
(fO.v=Math.min(fO.v,Math.max(an,s)));
}
}
return(fN.v<fO.v);
}
}
function _4x(fR){{return(16000*Math.pow(0.02812499925494194,fR));
}
}
function _4y(bz,aa){{let bO=9;
for(let cx of bz.doors){{(bO=Math.min(bO,_51(cx,aa)));
}}
return bO;
}
}
function _4z(fL,fM,M){let $1,$2,$3;{let fS=0;
for(let bz of fL.rooms){{let fN,fO;if(!($3=_4w(bz,fM,M,($1={v:null}),($2={v:null})),(fN=$1.v),(fO=$2.v),$3)){continue;
}for(let s of [fN,fO]){{if(((s<=0)||(s>=1))){continue;
}let fT=_4y(bz,[($at(fM,0)+(($at(M,0)- $at(fM,0))*s)),($at(fM,1)+(($at(M,1)- $at(fM,1))*s)),($at(fM,2)+(($at(M,2)- $at(fM,2))*s))]);
if(bz.Holds(fM)){(fT=Math.min(fT,_4y(bz,fM)));
}(fS=(fS +(0.35 +(0.65*Math.max(0,Math.min(1,((fT - 0.8)/ 2.6)))))));
}
}
if(((fS*0.75)>=1)){return 1;
}}
}
return(fS*0.75);
}
}
function _50(ck,cK,cx,dL){{if((cx>=cK)){return 0;
}let eg=Math.max(0,Math.min(1,((cx -(cK*0.6))/(cK*0.4))));
return(((cx<=ck)?1:Math.pow((ck / cx),dL))*(1 -((eg*eg)*(3 -(2*eg)))));
}
}
function _51(ao,ap){{return Math.sqrt((((($at(ao,0)- $at(ap,0))*($at(ao,0)- $at(ap,0)))+(($at(ao,1)- $at(ap,1))*($at(ao,1)- $at(ap,1))))+(($at(ao,2)- $at(ap,2))*($at(ao,2)- $at(ap,2)))));
}
}
function _52(ab,ac){{return Math.sqrt(((ab*ab)+(ac*ac)));
}
}
function _53(fR){{return Math.pow(10,(((-12)*fR)/ 20));
}
}
function _54(fU,fL,fM,u){let $10,$11,$12,$13,$14;{let fV,eX;const fW=(aQ,fY,fZ,aG)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let an=$at(fU.sounds,aQ);
let fC=(an.place==="round");
let fX=(fC||(an.place==="canopy"));
let M=(fC?_59(fU,an,BigInt((Math.imul(aQ,97)+ fY|0)),fZ,fM,u):_58(fU,an,fY,(fZ??new _11()),fM,fV,fL));
if((M==null)){return;
}let dv=(((((an.level*aG)*((($1=fZ)==null?null:$1.loud)??1))*(fX?(fC?1:eX):_50(an.near,an.far,_51(M,fM),an.steep)))*(an.wind?($2=u.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_4t(an,u));
if((dv<0.004)){return;
}let fR=(fX?(ga?0.75:0):_4z(fL,fM,M));
let gb=(((!ga&&(fV>=0))&&!fX)&&(($3=($at(M,0)- $at($at(fL.canopies,fV),0)),$4=($at(M,2)- $at($at(fL.canopies,fV),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(fL.canopies,fV),3)));
(dv=(dv*(Math.pow(10,(((-12)*fR)/ 20))*(gb?(1 +(0.25*eX)):1))));
if((dv<0.004)){return;
}let gc=(fX?0:(ga?0.12:(0.06 +((gb?0.3:0.1)*eX))));
aO.push(($5=new _12(),($5.sound=aQ),($5.spot=fY),($5.k=((($6=fZ)==null?null:$6.k)??0n)),($5.stroke=(fZ !=null)),($5.clip=an.clip),($5.at=M),($5.loud=dv),($5.dull=fR),($5.wet=gc),($5.start=((($7=fZ)==null?null:$7.start)??0)),($5.pitch=((($8=fZ)==null?null:$8.pitch)??1)),($5.take=((($9=fZ)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_4u(fL,fM),(fV=$10[0]),(eX=$10[1]));
let ga=$list(fL.rooms).some((v)=>((bz)=>{{return bz.Holds(fM);
}
})(v));
let aO=[];
{let aQ=0;
for(;(aQ<fU.sounds.length);(aQ=(aQ + 1|0))){let an=$at(fU.sounds,aQ);
if((an.walks !=null)){continue;
}let gd=fU.clips.get(an.clip);
if(!Number.isNaN(an.when)){let bQ;let ge=(($11=u.evening,($11 !=null&&((bQ=$11),true)))?(bQ - an.when):(-Infinity));
if(((ge>(-0.25))&&(ge<$at($at(gd.takes,0),1)))){fW(aQ,0,($12=new _11(),($12.k=BigInt(u.jumps)),($12.start=(u.clock - ge)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let gf=((an.high !=null)?_4s(an.high,$at(fM,1)):1);
if((gf<=0)){continue;
}{let fY=0;
for(;(fY<((($13=an.at)==null?null:$13.length)??((($14=an.paths)==null?null:$14.length)??1)));(fY=(fY + 1|0))){if((gd.takes==null)){fW(aQ,fY,null,((_5a(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*gf));
continue;
}
let gg=($most($list(gd.takes),((s)=>{{return $at(s,1);
}
}))*1.3);
for(let au of _5b(fU,aQ,fY,(u.clock - gg),(u.clock + 0.25),u,gf)){{if(((au.start +($at($at(gd.takes,au.take),1)/ au.pitch))>u.clock)){fW(aQ,fY,au,1);
}}}
}
}
}
}
return $list($list($then($order(aO,((bY)=>{{return bY.loud;
}
}),-1),((bY)=>{{return bY.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _55(aq,ao,ap,cL){{{let aI=(((((((Math.imul((aq>>>0),374761393)>>>0)^(Math.imul((ao>>>0),668265263)>>>0))>>>0)^(Math.imul((ap>>>0),1274126177)>>>0))>>>0)^(Math.imul((cL>>>0),1103515245)>>>0))>>>0);
(aI=(Math.imul(((aI ^(aI>>>15))>>>0),2246822519)>>>0));
(aI=(Math.imul(((aI ^(aI>>>13))>>>0),3266489917)>>>0));
return(((aI ^(aI>>>16))>>>0)/ 4294967296);
}
}
}
function _56(L,aa){let $1;{let bO=$at(L,0);
let cb=Infinity;
{let aQ=1;
for(;(aQ<L.length);(aQ=(aQ + 1|0))){let ao=$at(L,(aQ - 1|0));
let ap=$at(L,aQ);
let ab=($at(ap,0)- $at(ao,0));
let bW=($at(ap,1)- $at(ao,1));
let ac=($at(ap,2)- $at(ao,2));
let gh=((ab*ab)+(ac*ac));
let s=Math.max(0,Math.min(1,(((($at(aa,0)- $at(ao,0))*ab)+(($at(aa,2)- $at(ao,2))*ac))/((gh===0)?1:gh))));
let bB=[($at(ao,0)+(ab*s)),($at(ao,1)+(bW*s)),($at(ao,2)+(ac*s))];
let gi=_51(bB,aa);
if((gi<cb)){($1=[bB,gi],(bO=$1[0]),(cb=$1[1]));
}}
}
return bO;
}
}
function _57(L,aa){{return _51(_56(L,aa),aa);
}
}
function _58(fU,an,fY,eV,fM,fV,fL){{if((an.at !=null)){return $at(an.at,fY);
}if((an.line !=null)){return _56(an.line,fM);
}if((an.paths !=null)){let ao=$at($at(an.paths,fY),0);
let ap=$at($at(an.paths,fY),1);
return [($at(ao,0)+(($at(ap,0)- $at(ao,0))*eV.along)),($at(ao,1)+(($at(ap,1)- $at(ao,1))*eV.along)),($at(ao,2)+(($at(ap,2)- $at(ao,2))*eV.along))];
}
if((fV<0)){return null;
}let am=$at(fL.canopies,fV);
if((an.place !=="rim")){return [($at(am,0)+(($at(fM,0)- $at(am,0))*0.6)),$at(am,1),($at(am,2)+(($at(fM,2)- $at(am,2))*0.6))];
}let cJ=(Math.atan2(($at(fM,2)- $at(am,2)),($at(fM,0)- $at(am,0)))+(2.4*(_5c(fU.seed,BigInt(fV),eV.k,9)- 0.5)));
return [($at(am,0)+(Math.cos(cJ)*$at(am,3))),($at(fM,1)- 1.4),($at(am,2)+(Math.sin(cJ)*$at(am,3)))];
}
}
function _59(fU,an,cp,fZ,fM,u){let $1;{let au;if(((an.scattered>0)&&($1=fZ,($1 !=null&&((au=$1),true))))){let cJ=(6.283185307179586*_5c(fU.seed,cp,au.k,9));
let gi=(an.scattered*(1 +(1.5*_5c(fU.seed,cp,au.k,11))));
return [($at(fM,0)+(Math.sin(cJ)*gi)),($at(fM,1)+(gi*((0.9*_5c(fU.seed,cp,au.k,12))- 0.35))),($at(fM,2)+(Math.cos(cJ)*gi))];
}
return(((an.air==null)||(u.from==null))?fM:[($at(fM,0)+($at(u.from,0)*2)),($at(fM,1)+($at(u.from,1)*2)),($at(fM,2)+($at(u.from,2)*2))]);
}
}
function _5a(gj,gk){{if((gj==null)){return 1;
}let aI=(((gk % 24)+ 24)% 24);
{let aQ=0;
for(;(aQ<gj.length);(aQ=(aQ + 1|0))){let ao=$at(gj,aQ);
let ap=$at(gj,$rem((aQ + 1|0),gj.length));
let gg=((($at(ap,0)- $at(ao,0))+ 24)% 24);
let bQ=(((aI - $at(ao,0))+ 24)% 24);
if((gg===0)){(gg=24);
}if((bQ<=gg)){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*bQ)/ gg));
}}
}
return 0;
}
}
function _5b(fU,aQ,fY,bG,Z,u,gf){let $1,$2;{let an=$at(fU.sounds,aQ);
let gl=[];
let cp=BigInt((Math.imul(aQ,97)+ fY|0));
let aS=(($1=an.paths)==null?null:$at($1,fY));
let as_=((aS !=null)?(_51($at(aS,0),$at(aS,1))/ an.pace):((an.bout !=null)?$at(an.bout,0):0));
let fC=((as_>0)?(as_ +((an.rests>=0)?an.rests:$at(an.bout,1))):0);
let aG=(((_5a(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*(an.stirred?u.stirred:1))*gf);
let cv=(fU.clips.get(an.clip).takes.length>>1);
let gm=((an.pitch !=null)?$at(an.pitch,0):0.95);
let h=((an.pitch !=null)?$at(an.pitch,1):1.06);
{let au=$l($dl(Math.floor((bG / an.every)))- 1n);
for(;((Number(au)*an.every)<=Z);(au=$l(au + 1n))){let gn=((Number(au)+(an.loose*_5c(fU.seed,cp,au,1)))*an.every);
if(((gn<bG)||(gn>Z))){continue;
}let f=0;
let go=_5c(fU.seed,cp,au,2);
if((fC>0)){let gp=(gn +(fC*_5c(fU.seed,cp,0n,3)));
let gq=$dl(Math.floor((gp / fC)));
(f=((gp -(Number(gq)*fC))/ as_));
if((f>1)){continue;
}if((_5c(fU.seed,cp,gq,4)<0.5)){(f=(1 - f));
}(go=_5c(fU.seed,cp,gq,5));
}
if((go>=aG)){continue;
}gl.push(($2=new _11(),($2.spot=fY),($2.k=au),($2.start=gn),($2.along=f),($2.take=((cv>0)?(Math.imul(Number(BigInt.asIntN(32,(au&1n))),cv)+ $i(Math.floor((_5c(fU.seed,cp,au,6)*cv)))|0):0)),($2.pitch=(gm +((h - gm)*_5c(fU.seed,cp,au,7)))),($2.loud=(0.72 +(0.28*_5c(fU.seed,cp,au,8)))),$2));
}
}
return gl;
}
}
function _5c(aq,ao,ap,cL){{return _55(aq,Number(BigInt.asIntN(32,ao)),Number(BigInt.asIntN(32,ap)),cL);
}
}
function _5d(aB){{return((0.62 +(0.24*Math.sin(((aB*0.19)+(1.7*Math.sin((aB*0.037)))))))+(0.14*Math.sin(((aB*0.43)+ 2))));
}
}
function _5e(bA){{return Math.abs(bA);
}
}
function _5f(bW,ab){{return $f(Math.atan2(bW,ab));
}
}
function _5g(bA){{return $f(Math.ceil(bA));
}
}
function _5h(gr,gs,gt){{if((gr<gs)){(gr=gs);
}else{if((gr>gt)){(gr=gt);
}}return gr;
}
}
function _5i(gr,gs,gt){{if((gr<gs)){(gr=gs);
}else{if((gr>gt)){(gr=gt);
}}return gr;
}
}
function _5j(gr){{if((gr<0)){return 0;
}if((gr>1)){return 1;
}return gr;
}
}
function _5k(bA){{return $f(Math.cos(bA));
}
}
function _5l(gu,gv){let $1;{let gw=($1=$f(gv - gu),_5h($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((gw>180)){(gw=$f(gw - 360));
}return gw;
}
}
function _5m(gx){{return $f(Math.exp(gx));
}
}
function _5n(bA){{return $f(Math.floor(bA));
}
}
function _5o(bA){{return $i(Math.floor(bA));
}
}
function _5p(gr){{return((gr<=0.040449999272823334)?$f(gr / 12.920000076293945):$f(Math.pow($f($f(gr + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _5q(ao,ap,gr){{return((ao !==ap)?_5j($f($f(gr - ao)/ $f(ap - ao))):0);
}
}
function _5r(ao,ap,s){{return $f(ao + $f($f(ap - ao)*_5j(s)));
}
}
function _5s(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5t(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5u(ao,ap){{return((ao<ap)?ao:ap);
}
}
function _5v(gu,gv,gy){{return((Math.abs($f(gv - gu))<=gy)?gv:$f(gu + $f((($f(gv - gu)>=0)?1:(-1))*gy)));
}
}
function _5w(bA,aa){{return $f(Math.pow(bA,aa));
}
}
function _5x(s,dI){{return _5h($f(s - $f($f(Math.floor($f(s / dI)))*dI)),0,dI);
}
}
function _5y(bA){{return $i($round(bA));
}
}
function _5z(bA){{return((bA>=0)?1:(-1));
}
}
function _60(bA){{return $f(Math.sin(bA));
}
}
function _61(bA){{return $f(Math.sqrt(bA));
}
}
function _62(ab,bW,ac){{let gz=$f($f(ab*0.01745329238474369)*0.5);
let gA=$f($f(bW*0.01745329238474369)*0.5);
let gB=$f($f(ac*0.01745329238474369)*0.5);
let gC=$f(Math.sin(gz));
let gD=$f(Math.cos(gz));
let gE=$f(Math.sin(gA));
let gF=$f(Math.cos(gA));
let gG=$f(Math.sin(gB));
let gH=$f(Math.cos(gB));
return new _14().$new($f($f($f(gF*gC)*gH)+ $f($f(gE*gD)*gG)),$f($f($f(gE*gD)*gH)- $f($f(gF*gC)*gG)),$f($f($f(gF*gD)*gG)- $f($f(gE*gC)*gH)),$f($f($f(gF*gD)*gH)+ $f($f(gE*gC)*gG)));
}
}
function _63(gI,gJ){{let ab=$f(gI.x*2);
let bW=$f(gI.y*2);
let ac=$f(gI.z*2);
let gK=$f(gI.x*ab);
let gL=$f(gI.y*bW);
let gM=$f(gI.z*ac);
let gN=$f(gI.x*bW);
let gO=$f(gI.x*ac);
let gP=$f(gI.y*ac);
let gQ=$f(gI.w*ab);
let gR=$f(gI.w*bW);
let gS=$f(gI.w*ac);
return new _16().$new_Single_Single_Single($f($f($f($f(1 - $f(gL + gM))*gJ.x)+ $f($f(gN - gS)*gJ.y))+ $f($f(gO + gR)*gJ.z)),$f($f($f($f(gN + gS)*gJ.x)+ $f($f(1 - $f(gK + gM))*gJ.y))+ $f($f(gP - gQ)*gJ.z)),$f($f($f($f(gO - gR)*gJ.x)+ $f($f(gP + gQ)*gJ.y))+ $f($f(1 - $f(gK + gL))*gJ.z)));
}
}
function _64(gT,gU){{return $f($f(gT.x*gU.x)+ $f(gT.y*gU.y));
}
}
function _65(ao,ap,s){{(s=_5j(s));
return new _15().$new($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)));
}
}
function _66(ao,cx){{return new _15().$new($f(ao.x*cx),$f(ao.y*cx));
}
}
function _67(ao,ap){{return new _15().$new($f(ao.x + ap.x),$f(ao.y + ap.y));
}
}
function _68(ao){{return new _15().$new((-ao.x),(-ao.y));
}
}
function _69(ao,ap){{return new _15().$new($f(ao.x - ap.x),$f(ao.y - ap.y));
}
}
function _6a(ao,cx){{return new _15().$new($f(ao.x / cx),$f(ao.y / cx));
}
}
function _6b(){{return new _15().$new(0,0);
}
}
function _6c(gT,gU){{return $f($f($f(gT.x*gU.x)+ $f(gT.y*gU.y))+ $f(gT.z*gU.z));
}
}
function _6d(ao,ap,s){{(s=_5j(s));
return new _16().$new_Single_Single_Single($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)),$f(ao.z + $f($f(ap.z - ao.z)*s)));
}
}
function _6e(gV){{return $f(Math.sqrt($f($f($f(gV.x*gV.x)+ $f(gV.y*gV.y))+ $f(gV.z*gV.z))));
}
}
function _6f(gu,gv,gW){{let ab=$f(gv.x - gu.x);
let bW=$f(gv.y - gu.y);
let ac=$f(gv.z - gu.z);
let cK=$f($f($f(ab*ab)+ $f(bW*bW))+ $f(ac*ac));
if(((cK===0)||((gW>=0)&&(cK<=$f(gW*gW))))){return gv;
}let gX=$f(Math.sqrt(cK));
return new _16().$new_Single_Single_Single($f(gu.x + $f($f(ab / gX)*gW)),$f(gu.y + $f($f(bW / gX)*gW)),$f(gu.z + $f($f(ac / gX)*gW)));
}
}
function _6g(gr){{let bX=_6e(gr);
return((bX>9.999999747378752E-06)?_6m(gr,bX):_6o());
}
}
function _6h(){{return new _16().$new_Single_Single_Single(0,(-1),0);
}
}
function _6i(){{return new _16().$new_Single_Single_Single(0,0,1);
}
}
function _6j(ao,cx){{return new _16().$new_Single_Single_Single($f(ao.x*cx),$f(ao.y*cx),$f(ao.z*cx));
}
}
function _6k(ao,ap){{return new _16().$new_Single_Single_Single($f(ao.x + ap.x),$f(ao.y + ap.y),$f(ao.z + ap.z));
}
}
function _6l(ao,ap){{return new _16().$new_Single_Single_Single($f(ao.x - ap.x),$f(ao.y - ap.y),$f(ao.z - ap.z));
}
}
function _6m(ao,cx){{return new _16().$new_Single_Single_Single($f(ao.x / cx),$f(ao.y / cx),$f(ao.z / cx));
}
}
function _6n(){{return new _16().$new_Single_Single_Single(0,1,0);
}
}
function _6o(){{return new _16().$new_Single_Single_Single(0,0,0);
}
}
function _6p(f,gY){{let fP=0;
let fQ=(f.length - 1|0);
{while((((fQ - fP|0)>1))){let gZ=((fP + fQ|0)/ 2|0);
if(($at(f,gZ)<=gY)){(fP=gZ);
}else{(fQ=gZ);
}}
}
let di=$f($at(f,fQ)- $at(f,fP));
return [fP,((di>9.999999747378752E-06)?$f($f(gY - $at(f,fP))/ di):0)];
}
}
function _6q(fM,bG,ha){let $1,$2,$3,$4,$5,$6;{let gm=0;
let h=0;
let gh=0;
for(let hb of _7e){{let hc=Math.cos(hb);
(gm=(gm +(hc*($1=_6r(fM,_6v(bG,hb,0.05999999865889549),45,ha),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(hc*($3=_6r(fM,_6v(bG,hb,0.5),45,ha),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(gh=(gh + hc));
}
}
let fX=(((gm*0.6200000047683716)+(h*0.3799999952316284))/ gh);
let cI=_6r(fM,_6v(bG,3.141592653589793,0.05999999865889549),9,ha);
let hd=((Math.sqrt((_6u(fM,bG,1.5707963267948966,ha)*_6u(fM,bG,(-1.5707963267948966),ha)))*fX)*($5=Math.max(0,Math.min(1,cI)),(($5*$5)*(3 -(2*$5)))));
let q=_6s(fM,_6v(bG,0,0),ha);
let aE=q;
{let au=1;
for(;(au<4);(au=(au + 1|0))){(aE=(aE + _6s(fM,_6v(bG,((au*0.5)*3.141592653589793),0),ha)));
}}
return($6=new _17(),($6.open=fX),($6.squeezed=hd),($6.over=(aE / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*fX))*(1 +(0.75*hd)))*(1 +((0.3499999940395355*q)*fX)))*(1 -((0.5*(1 - cI))*fX)))),$6);
}
}
function _6r(fM,cJ,aH,ha){{return(Math.min(aH,ha(fM,cJ,aH))/ aH);
}
}
function _6s(fM,cJ,ha){let $1,$2;{if((ha(fM,cJ,3)<3)){return 0;
}let by=[($at(fM,0)+($at(cJ,0)*3)),($at(fM,1)+($at(cJ,1)*3)),($at(fM,2)+($at(cJ,2)*3))];
return($1=_6r(by,[0,(-1),0],40,ha),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _6t(bY){{let am=Math.max(0,Math.min(1,bY));
return((am*am)*(3 -(2*am)));
}
}
function _6u(fM,bG,hb,ha){let $1;{let he=0;
for(let gi of _7f){{(he=(he +(1 - _6r(fM,_6v(bG,(hb + gi),0),24,ha))));
}}
return($1=Math.max(0,Math.min(1,((he / _7f.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _6v(bG,hb,ae){{let an=Math.sin(hb);
let am=Math.cos(hb);
let ar=Math.cos(ae);
return [((($at(bG,0)*am)+($at(bG,2)*an))*ar),Math.sin(ae),((($at(bG,2)*am)-($at(bG,0)*an))*ar)];
}
}
function _6w(ao,ap){{return $f($f(((ao>ap)?ao:ap)+ 0.05000000074505806)/ $f(((ao<ap)?ao:ap)+ 0.05000000074505806));
}
}
function _6x(L,p){let $1,$2,$3,$4,$5;{let hf=new _19();
let aO=L.words;
let hg=L.wide;
let hh=L.space;
let dY=(-hh);
for(let hi of hg){{(dY=$f(dY + $f(hi + hh)));
}}
let ab=0;
let hj=(-1);
let dw=0;
let hk=0;
let hl=0;
let hm=0;
{let aQ=0;
for(;(aQ<aO.length);(aQ=(aQ + 1|0))){let hn=((aQ>0)&&_70($at(aO,(aQ - 1|0))));
if(hn){(hk=(hk + 1|0));
}if((((hj<0)||($f($f(ab + hh)+ $at(hg,aQ))>p))||((hn&&(ab>$f(p*0.44999998807907104)))&&(dY>$f(p*0.30000001192092896))))){if(((hj>=0)&&hn)){(hl=(hl + 1|0));
}(hj=(hj + 1|0));
hf.rows.push(0);
(ab=(-hh));
(hm=0);
}
(ab=$f(ab + hh));
let ho=((_22($at(aO,aQ))>0)?dw:($1=(dw - 1|0),((0>$1)?0:$1)));
hf.parts.push(($2=new _1c(),($2.row=hj),($2.word=ho),($2.from=ab),($2.to=$f(ab + $at(hg,aQ))),$2));
if((L.advance==null)){(ab=$f(ab + $at(hg,aQ)));
}else{for(let am of $chars($at(aO,aQ))){{hf.letters.push(($3=new _1a(),($3.c=am),($3.x=ab),($3.row=hj),($3.word=ho),($3.part=aQ),$3));
(ab=$f(ab + L.advance(am)));
}
}
}$put(hf.rows,hj,ab);
(dY=$f(dY - $f($at(hg,aQ)+ hh)));
(hm=(hm + 1|0));
if((_22($at(aO,aQ))>0)){(dw=(dw + 1|0));
}}
}
(hf.lines=hf.rows.length);
for(let bz of hf.rows){{(hf.wide=($4=hf.wide,(($4>bz)?$4:bz)));
}}
if((hf.lines>1)){(hf.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(hf.rows,1,$at)/ hf.wide)),((0>$5)?0:$5))+((hm<2)?0.30000001192092896:0))+(((hk>0)&&(hl===0))?0.25:0)));
}return hf;
}
}
function _6y(gY,cB,bC){let $1;{let au=$at(_7g,_5i(bC,0,(_7g.length - 1|0)));
return _5h($f($f(0.05999999865889549*au)/ $f($f(2*((gY>0.10000000149011612)?gY:0.10000000149011612))*cB)),($1=$f(0.026000000536441803*au),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _6z(hp,hq){let $1;{return($1=$f($f($f(hp + 0.05000000074505806)/ $at(_7h,_5i(hq,0,(_7h.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _70(dw){let $1;{return($1=$back(dw,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _71(dc,t){{return $f($f(t + $f($f(dc.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _72(am){{return $f($f($f(0.2125999927520752*am.linear.r)+ $f(0.7152000069618225*am.linear.g))+ $f(0.0722000002861023*am.linear.b));
}
}
function _73(dm,hr){let $1;{let hi=($1=new _1b(),($1.words=dm.split($char(32)).filter((v)=>v)),($1.space=$f(hr(32)*1.100000023841858)),($1.advance=hr),$1);
(hi.wide=$made(hi.words.length,()=>0));
{let aQ=0;
for(;(aQ<hi.words.length);(aQ=(aQ + 1|0))){for(let am of $chars($at(hi.words,aQ))){{$put(hi.wide,aQ,$f($at(hi.wide,aQ)+ hr(am)));
}}
}}
return hi;
}
}
function _74(L,aH){let $1,$2,$3;{const fW=(p)=>{{let ap=_6x(L,p);
if(((ap.wide<=$f(((aH>hs)?aH:hs)+ 9.999999747378752E-05))&&!aO.some((v)=>((bZ)=>{{return((bZ.lines===ap.lines)&&(Math.abs($f(bZ.wide - ap.wide))<0.0010000000474974513));
}
})(v)))){aO.push(ap);
}return;
}
};
let aO=[];
let hs=0;
let gh=_6x(L,1000000).wide;
for(let hi of L.wide){{(hs=((hs>hi)?hs:hi));
}}
for(let Y of _7i){{let eo=($1=((Y<aH)?Y:aH),((hs>$1)?hs:$1));
fW($f(eo + 0.0010000000474974513));
fW($f(($3=($2=$f($f(gh / $f(Math.ceil($f(gh / eo))))*1.1200000047683716),((eo<$2)?eo:$2)),((hs>$3)?hs:$3))+ 0.0010000000474974513));
}
}
return aO;
}
}
function _75(dc,aH,hr){{return _74(_73(dc,hr),aH);
}
}
function _76(ao,ce){{let an=0;
for(let ap of ce){{if(((Math.abs($f(ao.x - ap.x))<$f($f(ao.w + ap.w)- 9.999999974752427E-07))&&(Math.abs($f(ao.y - ap.y))<$f($f(ao.h + ap.h)- 9.999999974752427E-07)))){(an=$f(an + $f($f(ao.Over(ap)*ap.much)+ 9.999999974752427E-07)));
}}}
return an;
}
}
function _77(ao,bt,ap,cw){let $1,$2,$3,$4,$5;{return(($f(ao - bt)>=$f($f(ap + cw)- 9.999999747378752E-06))?($1=new _1e(),($1.s=1),($1.gap=($2=$f($f($f(ao - bt)- ap)- cw),((0>$2)?0:$2))),$1):(($f(ao + bt)<=$f($f(ap - cw)+ 9.999999747378752E-06))?($3=new _1e(),($3.s=(-1)),($3.gap=($4=$f($f($f(ap - cw)- ao)- bt),((0>$4)?0:$4))),$3):($5=new _1e(),($5.gap=$f($f(ao - ap)/ cw)),$5)));
}
}
let _78=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let _79=new _b();
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _7a=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _7b=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _7c=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _7d=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _7e=[(-0.7),(-0.35),0,0.35,0.7];
let _7f=[(-0.3),0,0.3];
let _7g=[1,1.2000000476837158,1.4500000476837158,1.75];
let _7h=[10.5,13,17];
let _7i=[5,6.5,8,9.5,11,13,15,17.5,20];
let _7j=new _15().$new(0.10000000149011612,0.12999999523162842);
let _7k=new _15().$new(0.12999999523162842,0.17000000178813934);
let _7l=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_22,Beats:_1x,Seconds:_1z};
export const TownHearing$={Most:12,Salted:97,Luck:_55,ShareAt:_5a,Along:_4s,Fall:_50,Cutoff:_4x,CapOver:_4u,OffLine:_57,WindAt:_5d,Strokes:_5b,Heard:_54};
export const WindByShape$={Lee:45,At:_6q};
export const TownShape_Room$={make:(...a)=>new _w().$new(...a),fresh:()=>new _w()};
export const SittingAsks$={fresh:()=>new _q()};
export const SitTogether$={make:(...a)=>new _p().$new(...a),fresh:()=>new _p()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _i()};
export const SitAsked$={fresh:()=>new _n()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_4l,Roused:_4m,Asks:_4k,Told:_4n};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _7g;},get Contrast(){return _7h;},Several_String_Single_FuncOfCharSingle:_75,Several_Line_Single:_74,Lasts:_71,CapitalAt:_6y,LightOf:_72,Against:_6w,Darkest:_6z};
export const WordsLaid_Line$={fresh:()=>new _1b()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _7j;},get Skull(){return _7k;},fresh:()=>new _1d()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _1f().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _1f()};
export const PersonTurns$={Soft:_3b};
export const FaceNear$={fresh:()=>new _9()};
export const SolidWalk$={FaceKept:_4q,fresh:()=>new _r()};
export const WalkedLine$={At:_6p};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1k,GivesTo:_1j};
export const Color$={fresh:()=>new _13()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _16().$new_Single_Single_Single(...a),fresh:()=>new _16()};
export const RopeRound$={fresh:()=>new _m()};
export const RopeHolder$={fresh:()=>new _l()};
export const RidgeGust$={fresh:()=>new _j()};
export const RopeBridge$={make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const BridgeCrew$={fresh:()=>new _3()};
export const OneBody$={Numbers:_25,Ladders:_23};
export const LadderWalk$={fresh:()=>new _e()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_38,Goes:_32,Moves:_35,Leaps:_34,Falls:_30,Lands:_33,Gives:_31,Eyes:_2z};
export const OwnWalk_Seen$={fresh:()=>new _h()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2u,Sinks:_2x,RoofAt:_2v,Settles:_2w,Eases:_2t,Dry:_2s};
export const OwnFall$={Pushed:_2i,Staggers:_2j,Lies:_2h};
export const KnockedDown$={fresh:()=>new _c()};
export const OwnRest$={StandsUp:_2q,Rises:_2o,Looks:_2m,Settles:_2p,Takes:_2r,Lowers:_2n};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_3k,Pace:_3j,EdgeAt:_3f,CanLie:_3e};
export const SailorSums$={Afloat:_40};
export const OwnHang$={Step:_2k};
export const OwnDeck$={Walks:_2a,Slides:_28,Keeps:_27};
export const OwnDive$={DeepEnough:_2c,OffLand:_2g,Begins:_2b,Falls:_2d,Glides:_2e};
export const TownStride$={Slope:55,make:(...a)=>new _10().$new(...a),fresh:()=>new _10()};
export const Vector2$={fresh:()=>new _15()};
export const CityMurmur$={fresh:()=>new _7()};
export const TownNow$={fresh:()=>new _u()};
export const TownShape$={fresh:()=>new _v()};
export const TownSounds$={fresh:()=>new _x()};
export const TownSounds_Clip$={fresh:()=>new _y()};
export const TownSounds_Sound$={fresh:()=>new _z()};
