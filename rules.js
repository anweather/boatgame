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
constructor(){this.askedJump=1000;this.at=new _12();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _12();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _12();this.floatAt=0;this.fly=new _12();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _12();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _12();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _12();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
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
}let l=((i&&(e>9.999999747378752E-05))?_55($f($f(g - b.side)/ e),(-2),2):0);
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
constructor(){this.before=new _12();this.faces=new _12();this.foot=new _12();this.head=new _12();this.past=new _12();this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _69(this.head,this.foot).normalized;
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
FeetAt(s){{return _69(this.On(s),_67(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_69(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1;{return _68(this.foot,_67(this.Along,_55(s,0,($1=_69(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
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
class _b{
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
Next(u,v,w,x,y,z,A){let $1;{return($1=_36(u,v,w,x,y,z,A),(this.Down?3:$1));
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
class _c{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _d{
constructor(){this.At=0;this.Climbing=false;this.On=new _8();this.cameOffTheFloor=false;this.pace=new _c();this.since=0.3499999940395355;}
Climbs(G,H,I,J,e){let $1,$2,$3,$4,$5,$6;{if(!this.Climbing){return 0;
}if((J||!(I<2))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(Math.abs(G)>=0.10000000149011612)));
let K=(this.cameOffTheFloor?(-Math.abs(G)):((Math.abs(G)<0.10000000149011612)?0:((H>32)?(-G):G)));
(this.At=$f(this.At + $f($f(K*_1k(this.pace,K,(I>0),this.At))*e)));
if(((K>0)&&(this.At>=($1=this.On,($2=_69($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((K<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($3=this.On,($4=_69($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))*0.5)))))){return this.Off(2);
}(this.At=_55(this.At,0,($5=this.On,($6=_69($5.head,$5.foot),$f(Math.sqrt($f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(F){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_55(this.At,0,($1=this.On,($2=_69($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return F;
}
}
Onto(F){let $1;{return($1=F,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(L,M,N){let $1;{(this.On=L);
(this.At=_55(M,0,($1=_69(L.head,L.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
(this.cameOffTheFloor=N);
(this.Climbing=true);
}
}
}
class _e{
constructor(){}
}
class _f{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _g{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _12();this.laden=false;this.pushed=new _12();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _g();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _h{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(O,P,Q,R,S,T,U,V,W,X){let $1;{let Y=_2x(O,P,Q,R,U,X);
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
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(Z - V));
return Z;
}
}
}
class _i{
constructor(){this.a=new _12();this.across=new _11();this.at=$made(6,()=>0);this.b=new _12();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _11();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_57($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _55(g,(-0.41999998688697815),0.41999998688697815);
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
Place_BridgePose_Single_Single_Single(af,f,g,ae){let $1;{let ag=_57($f(f / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ak=$f($f(af.swing1*ah)+ $f(af.swing2*ai));
let al=$f($f(af.twist*ah)- $f(0.2199999988079071*ak));
let am=$f(Math.cos(al));
let an=$f(Math.sin(al));
let l=$f($f($f(g*am)- $f(ae*an))+ ak);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_57(ag))))- $f($f(6.800000190734863*ag)*$f(1 - ag)))+ $f(af.give1*ah))+ $f(af.give2*ai))+ $f(af.give3*aj))+ $f($f(0.18000000715255737*ak)*ak))+ $f(g*an))+ $f(ae*am));
return new _12().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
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
let ar=new _11().$new($f(ap.x - ao.x),$f(ap.z - ao.z));
(this.length=ar.magnitude);
(this.way=_5y(ar,this.length));
(this.across=new _11().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1h(1,2,3,(aq + 141|0))))),$i($round($1))));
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
let ag=_57($f(aw.along / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ax=$f(0.20000000298023224*(aw.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_6x,0)*$at(_6x,0))*ax)*ah)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_6x,1)*$at(_6x,1))*ax)*0.4000000059604645)*ai)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_6x,2)*$at(_6x,2))*ax)*0.20000000298023224)*aj)));
let ay=$f(Math.sin($f($f(3.1415927410125732*aw.along)/ 0.7200000286102295)));
let az=_55($f(aw.side / 0.41999998688697815),(-1),1);
let aA=$f($f($f($f(1*az)*0.3499999940395355)+ $f(0.5*aw.sideways))+ $f(0.25*ay));
$put(this.push,3,$f($at(this.push,3)+ $f(aA*ah)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aA*0.699999988079071)*ai)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*az)+ $f(0.25*ay))*ah)));
}
}
if((as_.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_6x,5))*$at(_6x,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((as_.length - 2|0)))*0.699999988079071)));
}{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.going,au,$f($at(this.going,au)+ $f($f($f($at(this.push,au)- $f($f($at(_6x,au)*$at(_6x,au))*$at(this.at,au)))- $f($f($f(2*$at(_6y,au))*$at(_6x,au))*$at(this.going,au)))*0.01666666753590107)));
$put(this.at,au,_55($f($at(this.at,au)+ $f($at(this.going,au)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_57($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aB,as_,at){{let u=_39(aB);
if((((this.tick===(-9223372036854775808n))||($l(u - this.tick)>240n))||(u<$l(this.tick - 240n)))){(this.tick=$l(u - 240n));
}{for(;(this.tick<u);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,as_,at);
}}
}
}
}
class _j{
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
Stands(aG,aH,aI){{if(((((this.Now===1)&&(aG||!_45(aI,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((aG||(aH<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aH,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(aJ,aG,aI,T){let $1,$2,$3,$4;{(T=((0>T)?0:T));
(this.sinceAsked=$f(this.sinceAsked + T));
let aF=(-1);
let aH=(-1);
let ae=0;
{let aD=(this.sat.length - 1|0);
for(;(aD>=0);(aD=(aD - 1|0))){if(!_45(aI,$at(this.sat,aD))){if(_46(aI,$at(this.sat,aD))){(aF=$at(this.sat,aD));
}this.Forgets($at(this.sat,aD));
$removeAt(this.sat,aD);
}
}}
for(let aK of aI){{if(!aK.asks){(ae=(ae +(aK.told?101:100)|0));
continue;
}
if(!this.sat.includes(aK.id)){this.sat.push(aK.id);
}if(((aH<0)&&!this.asked.includes(aK.id))){(aH=aK.id);
}}
}
if(aJ){this.Sits(aF,ae);
}else{this.Stands(aG,aH,aI);
}(this.Told=((!aJ&&(this.sat.length>0))&&(aH<0)));
(this.upWas=(aJ?ae:0));
(this.left=($1=$f(this.left - T),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(T / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(aL,T){let $1;{(this.holds=(aL?($1=$f(this.holds - T),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _k{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _k();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _l{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(O,aM,R,T){{let aN=((O>0)&&(aM>=O));
if((aN&&!this.Everybody)){(this.AtSea=(R>0));
}if(!aN){(this.AtSea=false);
}(this.SatFor=(aN?$f(this.SatFor +((0>T)?0:T)):0));
(this.Everybody=aN);
}
}
$new(){this.$new_Hurry_PassingTime(new _a(),new _h());
{}
return this;}
$new_Hurry_PassingTime(aO,aP){{(this.hurry=aO);
(this.passing=aP);
}
return this;}
StepAshore(O,aM,Q,R,S,T,U,V,W){{return this.passing.Step(O,((this.AtSea||(this.hurry.Times>1))?0:aM),Q,R,S,T,U,V,W,$f(4 + $f($f(8 - 4)*_57($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _m{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(aQ,aR,aS,aT,T){let $1,$2,$3;{(T=((0>T)?0:T));
let aU=(this.answered>0);
(this.answered=($1=$f(this.answered - T),((0>$1)?0:$1)));
if(!aQ){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let aV=((!this.sat||(($2=_59(this.yaw,aS),Math.abs($2))>8))||(Math.abs($f(this.pitch - aT))>8));
if(aV){(this.yaw=aS);
(this.pitch=aT);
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
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((aV&&!aR)?0:$f(this.Still + T)));
if((this.Still<(aR?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _n{
constructor(){this.before=new _12();this.stand=new $Table();this.stepped=false;this.wished=new _12();}
Given(aW){let $1,$2,$3;{let aX;let aY=0;
if(($2=this.stand.read(aW,($1={v:null}),null),(aX=$1.v),$2)){{let aD=0;
for(;(aD<aX.at.length);(aD=(aD + 1|0))){(aY=($3=$at(aX.room,aD).given,((aY>$3)?aY:$3)));
}}
}return aY;
}
}
Stand(aW,M,o){let $1,$2;{let aX;if(((M==null)||(M.length===0))){this.stand.delete(aW);
return;
}
if(!($2=this.stand.read(aW,($1={v:null}),null),(aX=$1.v),$2)){this.stand.set(aW,(aX=new _p()));
}(aX.at=M);
(aX.faces=o);
if((aX.room.length<M.length)){(aX.room=$sized(aX.room,M.length,()=>new _o(),true));
}}
}
Step(M,ay,e,aZ,ba){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return ay;
}let bb=new _11().$new(ay.x,ay.z).magnitude;
let bc=((this.stepped&&(bb>9.999999747378752E-06))&&(new _11().$new($f(M.x - this.before.x),$f(M.z - this.before.z)).magnitude<$f(0.30000001192092896*new _11().$new(this.wished.x,this.wished.z).magnitude)));
let bd=null;
for(let aX of this.stand.values()){{{let aD=0;
for(;(aD<aX.at.length);(aD=(aD + 1|0))){let be=$at(aX.room,aD);
if((be.met&&bc)){(be.stuck=$f(be.stuck + e));
if(((be.stuck>0.10000000149011612)&&!be.turned)){($1=[true,(-be.side|0),0],(be.turned=$1[0]),(be.side=$1[1]),(be.stuck=$1[2]));
}else{if((be.turned&&((bd??(bd=((ba==null)||ba(_6a(ay,bb)))))===true))){(be.given=($2=$f(be.given + $f(e /((be.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!be.met){($3=[($4=$f(be.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(be.turned&&(be.given>0))],(be.given=$3[0]),(be.stuck=$3[1]),(be.turned=$3[2]));
}}(be.met=false);
}
}
}}
($5=[M,ay,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let al=0;
for(;(al<2);(al=(al + 1|0))){for(let aX of this.stand.values()){{{let aD=0;
for(;(aD<aX.at.length);(aD=(aD + 1|0))){let be=$at(aX.room,aD);
if((Math.abs($f($at(aX.at,aD).y - M.y))>1.399999976158142)){continue;
}if((aX.faces !=null)){let bf=$at(aX.faces,aD);
(ay=_4c(M,ay,bf.at,($6=$f($f(bf.at.y - M.y)- aZ),$7=be.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_57($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),be));
}
(ay=_4c(M,ay,$at(aX.at,aD),$f(0.46000000834465027*_57($f(2 - be.given))),$f(2*e),be));
}
}
}}
}}
return ay;
}
}
}
class _o{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _o();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _p{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _o());}
}
class _q{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _q();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _r{
constructor(){this.canopies=[];this.rooms=[];}
}
class _s{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _s();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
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
class _t{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _u{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _v{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _w{
constructor(){this.At=new _12();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(bl,ay,e){let $1,$2,$3,$4,$5,$6;{let bm,bn;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*e)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(bl,_68(ay,_67(_6b(),$f(this.Rise*e))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(bm=$3.v),(bn=$4.v),$5));
if(((this.Rise>0)&&bn)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_69(this.At,bl),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + e):0));
(this.InAir=((this.Rise>0)||(!bm&&(this.still<0.30000001192092896))));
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
else{this.Walks(bl,ay);
}(this.Lift=$f((((bq||br)||this.InAir)?this.Lift:_55($f($f(this.Lift + bl.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-e)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(bl,ay){let $1,$2,$3,$4,$5;{let bt=bl;
let aY=(-1);
let bu=($1=_3d(ay),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let ae of this.lifts){{let Z=this.moves(bl,ay,ae,($2={v:null}),($3={v:null}));
let bv=($4=_3d(_69(Z,bl)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
if((bv>$f(aY + 9.999999747378752E-05))){($5=[Z,bv],(bt=$5[0]),(aY=$5[1]));
}if((bv>=$f(bu*this.numbers.slidesByStepsAt))){break;
}}
}
return bt;
}
}
$new(bw,bx){{(this.moves=bw);
(this.numbers=(bx??new _1()));
}
return this;}
Walks(bl,ay){let $1,$2,$3;{let bm;let by=this.Strode(bl,ay);
let bz=($3=this.moves(by,_67(_65(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(bm=$1.v),$3);
(this.At=(bm?bz:by));
(this.InAir=!bm);
(this.Rise=0);
}
}
}
class _x{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _x();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _y{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _y();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _z{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _z();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(be,bA,ap,ao){{(this.r=be);
(this.g=bA);
(this.b=ap);
(this.a=ao);
}
return this;}
get linear(){let $1,$2,$3;{return new _z().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _10{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _10();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ab,bB,ac,aX){{(this.x=ab);
(this.y=bB);
(this.z=ac);
(this.w=aX);
}
return this;}
}
class _11{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _11();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bC=this.magnitude;
if((bC>9.999999747378752E-06)){this.$set(_5y(this.$copy(),bC));
}else{this.$set(_5z());
}}
}
$new(ab,bB){{(this.x=ab);
(this.y=bB);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bD=new _11().$new(this.x,this.y);
bD.Normalize();
return bD;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _12{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _12();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ab,bB,ac){{(this.x=ab);
(this.y=bB);
(this.z=ac);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _64(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _13{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _13();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _14{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _14();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(bE){let $1,$2;{let ao=($1=$f($f(Math.abs($f(this.x - bE.x))- this.w)- bE.w),((0>$1)?0:$1));
let ap=($2=$f($f(Math.abs($f(this.y - bE.y))- this.h)- bE.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(ao*ao)+ $f(ap*ap))));
}
}
In(bF){{return(($f(Math.abs(this.x)- this.w)<$f(bF*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(bE){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(bE.x + bE.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(bE.x - bE.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(bE.y + bE.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(bE.y - bE.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _15{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _16{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _16();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _17{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _18{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _18();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _19{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _12();this.hem=0;this.placed=false;this.pos=new _11();this.share=0;this.side=0;this.size=(-1);this.x=new _1a();this.xs=[];this.y=new _1a();this.ys=[];}
Best(aN,bG,aG){let $1,$2,$3,$4;{$sorts(aN,((ao,ap)=>{{return $less(ao[0],ap[0]);
}
}));
let bH=Infinity;
{let aD=0;
for(;((aD<aN.length)&&(aD<10));(aD=(aD + 1|0))){let M,ap,au,an;let bI=$f($at(aN,aD)[0] +((($1=aG)==null?null:$1($at(aN,aD)[1]))??0));
if((bI>=bH)){continue;
}(bH=bI);
($2=$at(aN,aD),(M=$2[1]),(ap=$2[2]),(au=$2[3]),(an=$2[4]));
($3=[ap,au,an],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_6v(M.x,M.w,bG.x,bG.w),_6v(M.y,M.h,bG.y,bG.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(L,h,bJ,bG,bK,bL,aG){let $1;{let aN=[];
for(let ap of _6s(L,$f($f($f($f(bJ.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let au of _78){{let aX,bM;if(((au<1)&&($f(bL*au)<0.025974001735448837))){continue;
}($1=this.Sized(ap,bL,au,h,bJ.aspect),(aX=$1[0]),(bM=$1[1]));
this.Weigh(aN,ap,aX,bM,au,bG,bK,bJ.aspect);
}
}
}}
this.Best(aN,bG,aG);
}
}
Hang(aX,bM,bJ,bN,o,e){let $1,$2,$3,$4,$5,$6,$7;{let bG=bJ.Box(bN.at,_77,bN.size);
if((!this.placed||(this.aspect !==bJ.aspect))){let aN=[];
this.Weigh(aN,null,aX,bM,1,bG,o,bJ.aspect);
if((aN.length===0)){return null;
}this.Best(aN,bG,null);
(this.aspect=bJ.aspect);
}
let bO=this.Keep(new _11().$new(($1=this.x,$2=bG.x,$3=bG.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + aX)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bG.y,$6=bG.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bM)+ $4.gap))):$f($5 + $f($4.gap*$6))))),aX,bM,bG,o,bJ.aspect);
(this.pos=(this.placed?_5t(this.pos,bO,$f(1 - $f(Math.exp($f((-5)*e))))):bO));
(this.placed=true);
let M=this.Keep(this.pos,aX,bM,bG,o,bJ.aspect);
return($7=new _14(),($7.x=M.x),($7.y=M.y),($7.w=aX),($7.h=bM),($7.ahead=bG.ahead),($7.far=bG.far),($7.much=1),$7);
}
}
Keep(bO,aX,bM,bG,bK,bF){let $1,$2,$3,$4,$5;{let bP=($1=$f($f($f(bF*0.5)- 0.03999999910593033)- aX),((0>$1)?0:$1));
let bQ=($2=$f(0.46000000834465027 - bM),((0>$2)?0:$2));
let bR=($3=new _14(),($3.x=_55(bO.x,(-bP),bP)),($3.y=_55(bO.y,(-bQ),bQ)),($3.w=aX),($3.h=bM),$3);
if((_6u(bR,bK)<=0)){return new _11().$new(bR.x,bR.y);
}this.Rooms(aX,bM,bG,bK,bF,bR);
let bH=Infinity;
let bt=new _11().$new(bR.x,bR.y);
for(let bS of this.xs){{for(let bT of this.ys){{let bU=_6u(($4=new _14(),($4.x=bS),($4.y=bT),($4.w=aX),($4.h=bM),$4),bK);
let bI=$f($f($f(bU*4000)+((bU>0)?60:0))+ new _11().$new($f(bS - bR.x),$f(bT - bR.y)).magnitude);
if((bI<bH)){($5=[bI,new _11().$new(bS,bT)],(bH=$5[0]),(bt=$5[1]));
}}
}
}}
return bt;
}
}
PlaceLine(L,h,bJ,bN,o,bh,e,aG){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let aX,bM,bV;(this.head=((this.placed&&(($1=_69(bN.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_61(this.head,bN.at,$f(1 - $f(Math.exp($f((-9)*e))))):bN.at));
let bG=bJ.Box(this.head,_77,bN.size);
let bK=o;
let bW=bJ.Box(bN.at,_76,$f(bN.size*1.1200000047683716));
(bW.much=3);
if((($f(Math.abs(bW.x)- bW.w)<$f(bJ.aspect*0.5))&&($f(Math.abs(bW.y)- bW.h)<0.5))){bK.push(bW.$copy());
}let bL=($2=$at(_73,_56(bh,0,(_73.length - 1|0))),_55($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bG.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bJ.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bJ.aspect))||(this.size !==bh))){this.Choose(L,h,bJ,bG,bK,bL,aG);
}($5=[bh,bJ.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bL,this.share,h,bJ.aspect),(aX=$6[0]),(bM=$6[1]),(bV=$6[2]));
(this.em=bV);
let bO=this.Keep(new _11().$new(($7=this.x,$8=bG.x,$9=bG.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + aX)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bG.y,$12=bG.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bM)+ $10.gap))):$f($11 + $f($10.gap*$12))))),aX,bM,bG,bK,bJ.aspect);
if(!this.placed){(this.pos=bO);
}(this.placed=true);
let bX=((_5x(bO,this.pos).magnitude<0.029999999329447746)?bO:_5t(this.pos,bO,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bX,aX,bM,bG,bK,bJ.aspect));
return($13=new _14(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=aX),($13.h=bM),($13.ahead=bG.ahead),($13.far=bG.far),($13.much=1),$13);
}
}
Rooms(aX,bM,bG,bK,bF,bY){let $1;{let aK;const bZ=(bD)=>{{this.xs.push(_55(bD,(-bP),bP));
return;
}
};
const ca=(bD)=>{{this.ys.push(_55(bD,(-bQ),bQ));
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
Sized(ap,bL,au,h,bF){let $1,$2,$3;{let bV=$f(($3=($1=$f(bL*au),$2=$f($f($f(bF - 0.07999999821186066)/ $f(ap.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(ap.wide*0.5)+ this.hem)*bV),$f($f($f($f($f(ap.lines)*1.2400000095367432)*0.5)+ this.hem)*bV),bV];
}
}
Weigh(aN,ap,aX,bM,au,bG,bK,bF){let $1,$2,$3;{this.Rooms(aX,bM,bG,bK,bF,null);
for(let bS of this.xs){{for(let bT of this.ys){{let M=($1=new _14(),($1.x=bS),($1.y=bT),($1.w=aX),($1.h=bM),($1.ahead=bG.ahead),($1.far=bG.far),$1);
let bU=_6u(M,bK);
let an=(($f(bS - aX)>=$f(bG.x + bG.w))?1:(($f(bS + aX)<=$f(bG.x - bG.w))?(-1):0));
let bm=($f(bT + bM)<=$f(bG.y - $f(bG.h*0.5)));
let bR=(bG.far<1.7000000476837158);
let bI=$f($f($f($f($f($f($f($f($f($f($f(bU*4000)+((bU>0)?60:0))+ $f(M.Apart(bG)*7))+ $f(($2=$f($f(2*aX)- $f(bF*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((ap==null)?0:$f($f($f(($3=(ap.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(ap.uneven*0.30000001192092896))))+ $f($f(1 - au)*3))+((an !==0)?$f(Math.abs($f(bT - bG.y))*0.800000011920929):(bm?0.1599999964237213:0.10000000149011612)))+(((bR&&(an===0))&&!bm)?6:0))+(((bR&&(an !==0))&&($f(bT - bM)>bG.y))?2:0))-(((an !==0)&&(((bG.x>0)?(-1):1)===an))?0.05000000074505806:0))+ $f(Math.abs(bS)*0.05000000074505806));
aN.push([bI,M,ap,au,an]);
}
}
}}
}
}
}
class _1a{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _1a();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cc,ap,cd){{return((this.s !==0)?$f(ap + $f($f(this.s)*$f($f(cd + cc)+ this.gap))):$f(ap + $f(this.gap*cd)));
}
}
}
class _1b{
constructor(){this.ahead=new _12();this.aspect=0;this.eye=new _12();this.right=new _12();this.tall=0;this.up=new _12();}
$copy(){const o=new _1b();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(M,cc,bh){let $1,$2,$3,$4,$5;{let ce=_69(M,this.eye);
let as_=_60(ce,this.ahead);
let ab=_60(ce,this.right);
let bB=_60(ce,this.up);
let au=$f(bh / $f($f(2*this.tall)*($1=$f(as_ - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ap=($2=new _14(),($2.w=$f(cc.x*au)),($2.h=$f(cc.y*au)),($2.ahead=as_),($2.far=$f(Math.sqrt($f($f($f(ce.x*ce.x)+ $f(ce.y*ce.y))+ $f(ce.z*ce.z))))),($2.much=1),$2);
if((as_>0.11999999731779099)){($3=[$f(ab / $f($f(as_*2)*this.tall)),$f(bB / $f($f(as_*2)*this.tall))],(ap.x=$3[0]),(ap.y=$3[1]));
}else{($4=[((ab<0)?(-9):9),_55($f(bB / $f($f(($5=Math.abs(ab),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ap.x=$4[0]),(ap.y=$4[1]));
}return ap;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cf,cg,ch,ae,ci,bF){let $1;{($1=[cf,cg,ch,ae,ci,bF],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _1c(ab,cc){{return _55(ab,(-cc),cc);
}
}
function _1d(cj,ck,cl){{return(cj?ck:cl);
}
}
function _1e(cm,cn,e){{(cn.v=$f(cn.v + $f($f($f((-cm.v)*180)- $f(cn.v*16))*e)));
(cm.v=$f(cm.v + $f(cn.v*e)));
}
}
function _1f(M,co,y){{let bl=new _11().$new($f(M.x - co.x),$f(M.z - co.z));
let cp=$f(Math.atan2(bl.x,bl.y));
let bH=$f(bl.magnitude + 0.03999999910593033);
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let ao of _6w){{let bG=_5u(new _11().$new($f(Math.sin($f(cp + ao))),$f(Math.cos($f(cp + ao)))),((au===0)?0.44999998807907104:0.30000001192092896));
if((((_5v(bl,bG).magnitude>bH)&&y($f(M.x + $f(bG.x*0.5)),$f(M.z + $f(bG.y*0.5))))&&y($f(M.x + bG.x),$f(M.z + bG.y)))){return bG;
}}
}
}}
return null;
}
}
function _1g(M,cq,cr,co){{let Z=new _11().$new($f(co.x - M.x),$f(co.z - M.z));
let cs=Z.magnitude;
if(((((cs>2.3499999046325684)||(Math.abs($f(co.y - M.y))>1.600000023841858))||(_5s(Z,cq)<=0))||(Math.abs($f($f(Z.x*cq.y)- $f(Z.y*cq.x)))>=0.8999999761581421))){return 1;
}return _57($f($f($f(cs - 1.2000000476837158)- $f(cr*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1h(ab,bB,ac,ct){{{let bM=((((Math.imul((ab>>>0),374761393)>>>0)+(Math.imul((bB>>>0),668265263)>>>0)>>>0)+(Math.imul((ac>>>0),2147483647)>>>0)>>>0)+(Math.imul((ct>>>0),2246822519)>>>0)>>>0);
(bM=(Math.imul(((bM ^(bM>>>13))>>>0),1274126177)>>>0));
(bM=((bM ^(bM>>>16))>>>0));
(bM=(Math.imul(((bM ^(bM>>>15))>>>0),2246822519)>>>0));
(bM=((bM ^(bM>>>13))>>>0));
return $f($f(((bM&16777215)>>>0))/ 16777215);
}
}
}
function _1i(I){{return(I<2);
}
}
function _1j(G,H){{return((Math.abs(G)<0.10000000149011612)?0:((H>32)?(-G):G));
}
}
function _1k(aa,K,cu,M){{let cr=(cu?aa.upLaden:aa.up);
if((K<0)){(cr=$f(cr*aa.downTimesAsFast));
}return((aa.pullsAtEachRung<=0)?cr:$f(cr*$f(1 - $f(aa.pullsAtEachRung*$f(Math.cos($f($f($f(M / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1l(cv,aK,cw,cx){let $2,$3,$4;{const cy=()=>{let $1;{return $f(aK.syllable*$f(1 + $f(aK.spread*$f($f(2*cx(($1=cz,(cz=($1 + 1|0)),$1)))- 1))));
}
};
let cA=[];
let s=aK.before;
let cz=0;
{let au=0;
for(;(au<$i(aK.lead));(au=(au + 1|0))){let cB=cy();
cA.push(($2=new _f(),($2.at=s),($2.seconds=cB),($2.pitch=cw),($2.loud=$f(aK.loud*0.5)),$2));
(s=$f(s + cB));
}
}
if((aK.lead>0)){(s=$f(s + aK.leadGap));
}let cC=_1o(cv);
let cD=0;
{let cE=0;
for(;(cE<cC.length);(cE=(cE + 1|0))){let cF,cG;($3=$at(cC,cE),(cF=$3[0]),(cG=$3[1]));
let cH=0;
for(let aX of cF){{(cH=(cH + _1q(aX)|0));
}}
let M=0;
{let cI=0;
for(;(cI<cF.length);(cI=(cI + 1|0))){let cJ=_1q($at(cF,cI));
let cK=_1p($at(cF,cI));
let cL=((cJ===1)&&_1m($at(cF,cI)));
{let au=0;
for(;(au<cJ);(au=(au + 1|0)),(M=(M + 1|0))){let cB=cy();
let cM=((aK.stress==="first")?(au===0):((aK.stress==="last")?(au===(cJ - 1|0)):false));
let cN=((cH - 1|0)- M|0);
let H=cw;
if((cG&&(cN<2))){(H=$f(H + $f($f(aK.question*$f((2 - cN|0)))/ 2)));
}else{if((!cG&&(cN<3))){(H=$f(H + $f($f(aK.fall*$f((3 - cN|0)))/ 3)));
}}let cO=$f($f(aK.loud*((cM||(aK.stress==="even"))?1:0.75))*((Math.imul(M,2)>=cH)?aK.second:1));
cA.push(($4=new _f(),($4.at=s),($4.seconds=cB),($4.pitch=H),($4.loud=cO),($4.stressed=cM),($4.small=cL),($4.ends=(cN===0)),($4.word=cD),($4.sentence=cE),($4.onset=$at(cK,au)[0]),($4.vowel=$at(cK,au)[1]),$4));
(s=$f(s + cB));
}
}
(cD=(cD + 1|0));
if((cI<(cF.length - 1|0))){(s=$f(s + aK.wordGap));
if(_4f($at(cF,cI))){(s=$f(s + aK.afterNumber));
}}
}
}
if((cE<(cC.length - 1|0))){(s=$f(s + aK.sentenceGap));
}}
}
return cA;
}
}
function _1m(cP){{return Murmur_smallWords.has($trim($lower(cP),[46,44,63,33,59,58,39]));
}
}
function _1n(cA){let $1;{return((cA.length===0)?0:($1=$at(cA,(cA.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1o(cQ){{let aN=[];
let cv=[];
for(let cR of cQ.split($char(32))){{if((cR.length===0)){continue;
}if((_1q(cR)>0)){cv.push(cR);
}let cS=$code(cR,(cR.length - 1|0));
if((((cS===46)||(cS===63))||(cS===33))){if((cv.length>0)){aN.push([cv,(cS===63)]);
}(cv=[]);
}
}
}
if((cv.length>0)){aN.push([cv,false]);
}return aN;
}
}
function _1p(cP){{let aN=[];
for(let cT of $lower(cP).split($char(45))){{let bO=_1q(cT);
let bl=aN.length;
let cU=32;
let q=32;
for(let am of $chars(cT)){{if(!$letter(am)){continue;
}if(("aeiouy".indexOf($char(am))<0)){(cU=am);
}else{if(("aeiouy".indexOf($char(q))<0)){if(((aN.length - bl|0)<bO)){aN.push([cU,am]);
}(cU=32);
}
}(q=am);
}
}
{while((((aN.length - bl|0)<bO))){aN.push([cU,101]);
}}
}
}
return aN;
}
}
function _1q(cP){{let cz=0;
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
function _1r(cZ){{let aa=new _c();
if(!cZ){return aa;
}let bf=new _0();
(aa.up=bf.ladderUp);
(aa.upLaden=bf.ladderUpLaden);
(aa.downTimesAsFast=bf.ladderDownTimesAsFast);
(aa.pullsAtEachRung=bf.ladderPullsAtEachRung);
return aa;
}
}
function _1s(h,da){{return $f($f(4*h)/ da);
}
}
function _1t(cZ){let $1;{let cz=new _1();
if(!cZ){return cz;
}let bf=new _0();
(cz.walkPace=bf.walkPace);
(cz.runTimesAsFast=bf.runTimesAsFast);
(cz.startsIn=bf.startsIn);
(cz.stopsIn=bf.stopsIn);
(cz.turnsRoundIn=bf.turnsRoundIn);
(cz.jumpSpeed=$f($f(4*bf.jumpHigh)/ bf.jumpHangs));
(cz.fallsBy=($1=bf.jumpHangs,$f($f(8*bf.jumpHigh)/ $f($1*$1))));
(cz.jumpLateBy=bf.jumpLateBy);
(cz.jumpEarlyBy=bf.jumpEarlyBy);
(cz.steersInAir=bf.steersInAir);
(cz.keepsToGround=bf.keepsToGround);
(cz.stepUp=bf.stepUp);
(cz.slidesByStepsAt=bf.slidesByStepsAt);
(cz.stepsEaseIn=bf.stepsEaseIn);
(cz.hoistsUp=bf.hoistsUp);
(cz.ropeLadderPace=bf.ropeLadderPace);
(cz.swimPace=bf.swimPace);
(cz.swimHardTimesAsFast=bf.swimHardTimesAsFast);
(cz.floatsUpBy=bf.floatsUpBy);
(cz.headAboveWater=bf.headAboveWater);
(cz.haulsOutAfter=bf.haulsOutAfter);
(cz.diveOut=bf.diveOut);
(cz.diveUp=bf.diveUp);
(cz.waterStops=bf.waterStops);
(cz.divesLookingDown=bf.divesLookingDown);
(cz.diveKeepsLook=bf.diveKeepsLook);
(cz.haulsOntoRaftIn=bf.haulsOntoRaftIn);
(cz.haulsOntoHullIn=bf.haulsOntoHullIn);
(cz.posesIn=bf.posesIn);
(cz.liesBackIn=bf.liesBackIn);
(cz.headBobs=bf.headBobs);
(cz.headBobsRound=bf.headBobsRound);
(cz.stepLong=bf.stepLong);
(cz.stepLongerByPace=bf.stepLongerByPace);
(cz.landingDips=bf.landingDips);
(cz.waterEasesIn=bf.waterEasesIn);
return cz;
}
}
function _1u(h,da){{return $f($f(8*h)/ $f(da*da));
}
}
function _1v(an,cc,db,dc){{(an.feet.z=_55(an.feet.z,$f((-db)*0.41999998688697815),$f(db*0.41999998688697815)));
(an.feet.x=_55(an.feet.x,(-cc),cc));
(an.feet.y=dc);
}
}
function _1w(cz,an,dd,cc,db,cj,e){{let de=_3d(dd);
let df=$f(Math.sqrt($f($f($f(de.x*de.x)+ $f(de.y*de.y))+ $f(de.z*de.z))));
let dg=_1x(cz,cj);
if((df<=dg)){return 0;
}(an.feet=_3z(an.feet.$copy(),de,df,dg,cz.slidesBy,cz.slidesAtMost,e));
return(_40(an.feet.$copy(),cc,db,df,dg,cj,cz.tippedOffFrom)?2:1);
}
}
function _1x(cz,cj){{return(cj?cz.slipsOnRaft:cz.slipsInHull);
}
}
function _1y(cz,an,dh,di,cu,dj,e){{let cr=$f($f(cz.deckPace*_2v(cz,di,cu))*dj);
if((((cz.startsIn<=0)&&(cz.stopsIn<=0))&&(cz.turnsRoundIn<=0))){return _44(an.yaw,dh,$f(cr*e));
}(an.pace=_2u(cz,an.pace,_44(an.yaw,dh,cr),e));
return _67(an.pace,e);
}
}
function _1z(cz,an,dk,dl){{(an.diving=true);
(an.diveWet=false);
(an.rise=0);
(an.diveLook=an.pitch);
(an.diveSpeed=_3u(dk,dl,cz.diveOut,cz.diveUp));
}
}
function _20(dm){{{let ce=1;
for(;(ce<=3.009999990463257);(ce=$f(ce + 0.5))){if((dm(ce)<1.5)){return false;
}}}
return true;
}
}
function _21(cz,an,dn,e){{let do_=false;
if(!an.diveWet){(an.diveSpeed=_68(an.diveSpeed,_67(_65(),$f(cz.fallsBy*e))));
(do_=(an.diveWet=($f(an.at.y + cz.eyesHigh)<=dn)));
}
else{(an.diveSpeed=_67(an.diveSpeed,$f(Math.exp($f((-e)*cz.waterStops)))));
}(an.at=_68(an.at,_67(an.diveSpeed.$copy(),e)));
return do_;
}
}
function _22(cz,an,dn,dp,e){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!an.diveWet&&(dp>dn))&&(an.at.y<=dp))){(an.diving=(an.swimming=(an.inAir=false)));
(an.at.y=dp);
(an.rise=0);
(an.fly=_6c());
return 1;
}
if((an.at.y<$f($f($f(dp + 0.20000000298023224)- cz.eyesHigh)+ 0.8999999761581421))){(an.at.y=$f($f(dp + 1.100000023841858)- cz.eyesHigh));
(an.diveSpeed.y=($1=an.diveSpeed.y,(($1>0)?$1:0)));
}
let dq=$f(($2=(-an.diveSpeed.y),$3=new _11().$new(an.diveSpeed.x,an.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(an.pitch=($4=an.pitch,$5=_55(dq,_23(cz,an),80),$6=$f(160*e),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(an.swimming=true);
(an.floatAt=dn);
(an.under=($7=$f($f(dn + cz.headAboveWater)- $f(an.at.y + cz.eyesHigh)),((0>$7)?0:$7)));
if((!an.diveWet||(($8=an.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(an.diving=false);
return 2;
}
}
function _23(cz,an){let $1,$2;{return(((cz.diveKeepsLook<=0)||an.diveWet)?(-30):($1=_55(an.diveLook,(-30),80),$2=cz.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_57($2)))));
}
}
function _24(cz,H,K){{return(((cz.divesLookingDown>0)&&K)&&(H>=cz.divesLookingDown));
}
}
function _25(cz,an){{(an.bodyYaw=an.yaw);
_29(cz,an);
(an.pose=3);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _26(an,dk,u){dk=$copy(dk);{(dk.y=0);
(an.stagger=_68(an.stagger,dk));
(an.staggeredAt=u);
}
}
function _27(an,u,e){{if(((u - an.staggeredAt)>1.5)){(an.stagger=_6c());
}let bG=an.stagger;
(an.stagger=_30(an.stagger,e));
return bG;
}
}
function _28(cz,an,dr,ds,cj,dn,at,dt,ch,G,e){let $1,$2,$3;{if((!dt&&!ch)){(an.haul=0);
return 1;
}
let du=((dt&&ch)&&(G>0.30000001192092896));
(an.haul=($1=an.haul,(du?$f($1 + $f(e / $f((cj?cz.haulsOntoRaftIn:cz.haulsOntoHullIn)*$f(1 + $f(0.25*at))))):($2=$f($1 - $f(e*0.6000000238418579)),((0>$2)?0:$2)))));
if((an.haul>=1)){(an.haul=0);
return 2;
}
(an.at=_3e(dr,_3g(dr,ds),dn,cz.headAboveWater,cz.eyesHigh,an.haul));
(an.swimming=true);
(an.under=0);
(an.floatAt=dn);
(an.moving=($3=an.moving,$f($3 + $f($f((du?1:0)- $3)*_57($f(1 - $f(Math.exp($f((-e)/ 0.25)))))))));
return 0;
}
}
function _29(cz,an){let $1;{let Z=($1=an.pitch,(($1<(-40))?$1:(-40)));
if((cz.liesBackIn>0)){(an.tilts=$f(Z - an.pitch));
}else{(an.pitch=Z);
}}
}
function _2a(an,dv){let $1;{(an.yaw=$f(an.yaw + dv.x));
if(((an.pose===3)||an.onEdge)){(an.yaw=($1=an.bodyYaw,$f($1 + _55(_59($1,an.yaw),(-120),120))));
}else{(an.bodyYaw=an.yaw);
}(an.pitch=_55($f(an.pitch - dv.y),(-80),((an.pose===3)?40:85)));
}
}
function _2b(cz,an,ae,dw,az,e){let $1,$2;{let dx=$f(1 - $f(Math.exp($f((-e)/ cz.posesIn))));
(an.restLowered=$f(ae - _34(an.pose,dw,ae)));
(an.lowered=($1=an.lowered,$f($1 + $f($f($f(an.restLowered + az)- $1)*_57(dx)))));
(an.backBy=($2=an.backBy,$f($2 + $f($f(((an.pose===3)?0.36000001430511475:0)- $2)*_57(dx)))));
if(((an.tilts===0)||(cz.liesBackIn<=0))){return;
}let bG=((Math.abs(an.tilts)<0.05000000074505806)?an.tilts:$f(an.tilts*$f(1 - $f(Math.exp($f((-e)/ cz.liesBackIn))))));
(an.pitch=$f(an.pitch + bG));
(an.tilts=$f(an.tilts - bG));
}
}
function _2c(cz,an,J){{if((!J||(an.pose===0))){return J;
}let aQ=(an.pose>=2);
_2e(cz,an);
return !aQ;
}
}
function _2d(cz,an,dy,v,w,x,y,z,dz,dA){let $1;{let A=((an.pose===3)||((v&&(an.pose===2))&&dA()));
let bX=($1=_36(an.pose,v,w,x,y,z,A),(dy.Down?3:$1));
if((bX===an.pose)){return false;
}if(((bX===2)&&!(an.pose>=2))){(an.bodyYaw=an.yaw);
(an.onEdge=dz());
}
if((bX===3)){_29(cz,an);
}if((bX>=2)){(an.pose=bX);
}else{_2e(cz,an);
}(an.pose=bX);
return true;
}
}
function _2e(cz,an){let $1;{if(((cz.liesBackIn>0)&&(an.pose===3))){(an.tilts=($1=$f((-5)- an.pitch),((0>$1)?0:$1)));
}(an.pose=0);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _2f(cz,an,dB,af,dC,dD){{(an.bodyYaw=(an.yaw=dB));
(an.pose=af);
(an.onEdge=dC);
(an.restingAt=dD);
if((af===3)){_29(cz,an);
}}
}
function _2g(an,dn,e){{(an.floatAt=dn);
(an.under=0);
(an.breath=_57($f(an.breath + $f(e / 3))));
}
}
function _2h(cz,an,dE,e){{if((cz.waterEasesIn>0)){if(dE){(an.eyesOff=$f(an.eyesOff + $f(an.eyeWas - an.at.y)));
}(an.eyesOff=$f(an.eyesOff*$f(Math.exp($f((-e)/ cz.waterEasesIn)))));
}
(an.eyeWas=an.at.y);
}
}
function _2i(cz,an,dn,dp,dF,e){let $1,$2,$3;{let b=an.swimming;
let dG=(an.at.y>($1=$f(dp + 0.029999999329447746),$2=$f($f(dn + cz.headAboveWater)- cz.eyesHigh),(($1>$2)?$1:$2)));
(an.settledWater=(dF?dn:($3=an.settledWater,$f($3 + $f($f(dn - $3)*_57($f(1 - $f(Math.exp($f((-e)/ cz.waterSettlesIn))))))))));
(an.swimming=(_3t($f(dn - dp),$f(an.settledWater - dp),b,cz.eyesHigh,cz.swimsFromDeep,cz.swimMargin)&&(b||!dG)));
let dH=((an.swimming&&!b)&&an.inAir);
if(dH){(an.under=_55($f((-an.rise)*0.11999999731779099),0,1));
(an.floatAt=dn);
}
if(an.swimming){(an.inAir=false);
}return((an.swimming===b)?0:(dH?2:(b?3:1)));
}
}
function _2j(an,dI){{if((dI<0.4000000059604645)){(an.under=$f(an.under + $f(0.4000000059604645 - dI)));
}}
}
function _2k(cz,an,ay,H,G,e){{(an.breath=_57($f(an.breath +((an.under>0.05000000074505806)?$f((-e)/ cz.breathLasts):$f(e / 3)))));
if((an.under>0)){(an.at=_69(an.at,_3c(ay,H,G)));
}(an.at.y=$f($f($f(an.floatAt + cz.headAboveWater)- an.under)- cz.eyesHigh));
(an.stroke=$f(an.stroke + $f($f(((an.under>0)?0.5:0.3499999940395355)*$f(1 - an.moving))*e)));
}
}
function _2l(cz,an,H,G,dn,dJ,dK,dL,e){let $1,$2,$3,$4,$5,$6;{(an.floatAt=($1=an.floatAt,$2=$f($1 + $f($f(dn - $1)*_57($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_57(cz.swimCalm)))))))))),($3=$f($f(dn - cz.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let dd=_42(H,G,cz.swimPace,an.under,an.breath,dK,cz.floatsUpBy,cz.swimsDownAgainst);
let aY=($4=cz.divesDeepest,$6=($5=$f(dJ - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(an.under=_55($f(an.under + $f(dd*e)),0,aY));
if((dL>=0)){(an.under=_55(dL,0,aY));
(an.breath=1);
}
return $f($f(an.floatAt + cz.headAboveWater)- an.under);
}
}
function _2m(cz,an){{if((cz.stepLong>0)){return $f($f($f(cz.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*an.footfall)))));
}let dM=$f(an.stroke*2.5999999046325684);
let dN=$f(cz.headBobs*Math.abs($f(Math.sin(dM))));
return((cz.headBobsRound<=0)?dN:$f(dN + $f($f($f($f($f(cz.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(2*dM)))))- dN)*_57(cz.headBobsRound))));
}
}
function _2n(cz,an){{return((cz.landingDips>0)?$f(_2m(cz,an)+ _55(an.dip,(-0.3499999940395355),0.10000000149011612)):_2m(cz,an));
}
}
function _2o(cz,an,dp,J,dJ,e){let $1,$2,$3,$4;{let dO=((an.at.y<=$f(dp + 0.029999999329447746))||((!an.inAir&&(an.rise<=0))&&(an.at.y<=$f(dp + cz.keepsToGround))));
let br=_2s(cz,an,dO,J,dJ,e);
if(br){(an.rise=cz.jumpSpeed);
}else{if(((dO&&(cz.keepsToGround>0))&&(an.at.y>dp))){(an.at.y=dp);
}}if((!dO||(an.rise>0))){(an.rise=($1=$f(an.rise - $f(cz.fallsBy*e)),$2=(-cz.fallsAtMost),(($1>$2)?$1:$2)));
(an.at.y=$f(an.at.y + $f(an.rise*e)));
}
if((an.at.y<=dp)){if(an.inAir){_2r(cz,an,(-an.rise));
}(an.at.y=dp);
(an.rise=0);
}
(an.inAir=(an.at.y>$f(dp + 0.029999999329447746)));
(an.jumpTop=($3=an.jumpTop,$4=an.at.y,(($3>$4)?$3:$4)));
return br;
}
}
function _2p(cz,an,e){{if((cz.landingDips>0)){_1e($lends(an,'dip',true),$lends(an,'dipSpeed',true),e);
}}
}
function _2q(cz,an,ay,bX,dp,dP,dQ,dh,e){{if((!dQ&&_3k(an.swimming,an.inAir,dp,dP,ay,an.at.y,cz.scrambleUp))){(an.at=bX.$copy());
}else{(dP=dp);
}_2t(cz,an,ay,dh,e);
return dP;
}
}
function _2r(cz,an,dR){{(an.dipSpeed=$f(an.dipSpeed - $f(_55(dR,0,9)*cz.landingDips)));
}
}
function _2s(cz,an,dO,cG,dJ,e){{(an.askedJump=(cG?0:$f(an.askedJump + e)));
(an.offGround=(dO?0:$f(an.offGround + e)));
if(dO){(an.leapt=false);
}let dS=(dO||(((cz.jumpLateBy>0)&&!an.leapt)&&(an.offGround<=cz.jumpLateBy)));
let dT=(cG||((cz.jumpEarlyBy>0)&&(an.askedJump<=cz.jumpEarlyBy)));
if(((!dS||!dT)||(dJ>=0.5))){return false;
}(an.leapt=true);
(an.askedJump=1000);
(an.jumpedFrom=an.at.$copy());
(an.jumpTop=an.at.y);
return true;
}
}
function _2t(cz,an,ay,dh,e){let $1;{if((((cz.stepLong>0)&&(e>0))&&!an.inAir)){(an.footfall=($1=$f(an.footfall + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))/ $f(cz.stepLong + $f($f(cz.stepLongerByPace*$f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z)))))/ e)))),_55($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(an.stroke=_3l(an.stroke,ay,an.swimming));
(an.moving=_3x(an.moving,dh,e));
}
}
function _2u(cz,cr,bu,e){let $1,$2,$3,$4;{let u=$f(Math.sqrt($f($f($f(cr.x*cr.x)+ $f(cr.y*cr.y))+ $f(cr.z*cr.z))));
let dU=$f(Math.sqrt($f($f($f(bu.x*bu.x)+ $f(bu.y*bu.y))+ $f(bu.z*bu.z))));
let dV=((dU<$f(u*0.5))?cz.stopsIn:((u<0.009999999776482582)?cz.startsIn:($1=cz.startsIn,$2=cz.turnsRoundIn,$4=$f($f(1 - $f(_60(cr,bu)/($3=$f(u*dU),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_57($4))))));
if((dV<=0)){return bu;
}return _63(cr,bu,$f($f($f(cz.walkPace*cz.runTimesAsFast)/ dV)*e));
}
}
function _2v(cz,di,cu){{return(di?$f(cz.runTimesAsFast*(cu?cz.runLadenShare:1)):1);
}
}
function _2w(cz,an,dW,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let dX=($1=an.swimming,$2=dW.hauls,$3=cz.swimPace,$4=dW.strokesHard,$5=cz.swimHardTimesAsFast,$6=dW.wearySlows,$7=dW.weary,$8=cz.walkPace,$9=_2v(cz,dW.runs,dW.laden),$10=dW.going,$11=dW.crouches,$12=cz.wadePace,$13=dW.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_57(((0.15000000596046448 !==1.100000023841858)?_57($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let bu=_67(dW.heading,dX);
if(!an.inAir){(an.pace=_2u(cz,an.pace,bu,e));
(an.fly=_68(an.pace,dW.pushed));
}
else{if(((cz.steersInAir>0)&&(($15=dW.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(an.fly=_63(an.fly,bu,$f(cz.steersInAir*e)));
}(an.pace=an.fly);
}
return _67(an.fly,e);
}
}
function _2x(O,P,Q,R,U,X){{if((((O<=0)||(P<O))||(R>0))){return 1;
}return((Q>=O)?(Number.isNaN(U)?30:_55(U,4,60)):X);
}
}
function _2y(cG){{return(Number.isNaN(cG)?30:_55(cG,4,60));
}
}
function _2z(ab){{(ab=_57(ab));
return $f($f(ab*ab)*$f(3 - $f(2*ab)));
}
}
function _30(dY,e){{let dt=_67(dY,$f(Math.exp($f((-e)/ 0.30000001192092896))));
return(($f($f($f(dt.x*dt.x)+ $f(dt.y*dt.y))+ $f(dt.z*dt.z))<9.999999974752427E-07)?_6c():dt);
}
}
function _31(aa){{return((aa===3)?0.36000001430511475:0);
}
}
function _32(dZ,n){{return(Math.abs($f(n - dZ))<0.3499999940395355);
}
}
function _33(ea,eb,dZ){{(dZ.v=0);
{let ce=0.05000000074505806;
for(;(ce<=0.8001000285148621);(ce=$f(ce + 0.05000000074505806))){let bM=eb(ce);
if(($f(ea - bM)>0.4000000059604645)){(dZ.v=$f(ce - 0.11999999731779099));
return true;
}
if((Math.abs($f(bM - ea))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _34(aa,dw,ae){let $1;{return($1=aa,$1===1?(dw?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ae:$throw('SwitchExpressionException'));
}
}
function _35(ec,ed){{return $f(ed + _55(_59(ed,ec),(-120),120));
}
}
function _36(u,v,w,x,y,z,A){{if(!y){return 0;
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
function _37(aa){{return((aa===1)?0.5:1);
}
}
function _38(aa){{return(aa>=2);
}
}
function _39(aB){{return $dl(Math.floor((aB*60)));
}
}
function _3a(cj,ee,ef,at){{return $f((cj?ee:ef)*$f(1 + $f(0.25*at)));
}
}
function _3b(eg,du,e,eh){let $1;{return(du?$f(eg + $f(e / eh)):($1=$f(eg - $f(e*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _3c(ay,H,ei){{return _67(_67(ay,$f(1 - $f(Math.cos($f(H*0.01745329238474369))))),_57(ei));
}
}
function _3d(bD){{return new _12().$new_Single_Single_Single(bD.x,0,bD.z);
}
}
function _3e(dr,dl,dn,ej,ek,eg){let $1,$2;{let cf=$f(($1=$f(dn + ej),$2=$f(dr.y - 0.25),(($1>$2)?$1:$2))+ $f(eg*0.75));
return _68(new _12().$new_Single_Single_Single(dr.x,$f(cf - ek),dr.z),_67(dl,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_57(eg)))));
}
}
function _3f(el,em,e){{return $f(el + $f($f(em - el)*_57($f(1 - $f(Math.exp($f((-e)/ 0.25)))))));
}
}
function _3g(dr,ds){{let dl=_69(dr,ds);
(dl.y=0);
return(($f($f($f(dl.x*dl.x)+ $f(dl.y*dl.y))+ $f(dl.z*dl.z))>9.999999747378752E-05)?dl.normalized:_66());
}
}
function _3h(H,en,eo){{return _55($f(H - en),(-80),(eo?40:85));
}
}
function _3i(ep){{return $f(0.4000000059604645 - ep);
}
}
function _3j(u,eq){{return((u - eq)>1.5);
}
}
function _3k(er,bq,dp,dP,ay,bB,es){let $1;{return((er||($f(dP - dp)<($1=$f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((bB>=$f(dP - es))&&bq));
}
}
function _3l(et,ay,er){{return $f(et + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*(er?0.8999999761581421:0.75)));
}
}
function _3m(eu,ej,ev,ek){{return $f($f($f(eu + ej)- ev)- ek);
}
}
function _3n(bp){{return _55($f((-bp)*0.11999999731779099),0,1);
}
}
function _3o(ew,et){{return $f($f(0.03500000014901161*$f(Math.sin($f(et*2.200000047683716))))*(ew?0.30000001192092896:1));
}
}
function _3p(er,ex,ey,ez,eA,eB,eC,eD,eE,dq,cr,eF,dJ){let $1;{return $f(ex*(er?$f($f(ey*(ez?eA:1))*$f(1 - $f(eB*eC))):($1=$f($f($f(eD*eE)*dq)*cr),$f($1 + $f($f(eF - $1)*_57(((0.15000000596046448 !==1.100000023841858)?_57($f($f(dJ - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _3q(bB,dp,dn,ej,ek){let $1,$2;{return(bB>($1=$f(dp + 0.029999999329447746),$2=$f($f(dn + ej)- ek),(($1>$2)?$1:$2)));
}
}
function _3r(ac,db){{return _55(ac,$f((-db)*0.41999998688697815),$f(db*0.41999998688697815));
}
}
function _3s(eG,ev,e,eH){{return _57($f(eG +((ev>0.05000000074505806)?$f((-e)/ eH):$f(e / 3))));
}
}
function _3t(dJ,eI,er,ek,eJ,eK){{if((dJ>$f(ek + eK))){return true;
}return(eI>$f(eJ +(er?(-eK):eK)));
}
}
function _3u(dk,dl,eL,eM){{return _68(_68(new _12().$new_Single_Single_Single(dk.x,0,dk.z),_67(dl.normalized,eL)),_67(_6b(),eM));
}
}
function _3v(bp,e,bG,aY){let $1,$2;{return($1=$f(bp - $f(bG*e)),$2=(-aY),(($1>$2)?$1:$2));
}
}
function _3w(eu,dn,e,eN,ej){let $1;{(eu=$f(eu + $f($f(dn - eu)*_57($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_57(eN)))))))))));
return($1=$f($f(dn - ej)+ 0.05000000074505806),((eu>$1)?eu:$1));
}
}
function _3x(el,dh,e){let $1,$2;{return($1=_57(dh.magnitude),$2=$f(1 - $f(Math.exp($f((-e)/ 0.25)))),$f(el + $f($f($1 - el)*_57($2))));
}
}
function _3y(dF,eO,dn,e,eP){{return(dF?dn:$f(eO + $f($f(dn - eO)*_57($f(1 - $f(Math.exp($f((-e)/ eP))))))));
}
}
function _3z(d,de,df,dg,bG,aY,e){let $1;{return _68(d,_67(_6a(de,df),$f(($1=$f($f(df - dg)*bG),(($1<aY)?$1:aY))*e)));
}
}
function _40(d,cc,db,df,dg,cj,eQ){let $1;{let r=((Math.abs(d.x)>cc)||(Math.abs(d.z)>$f(db*0.41999998688697815)));
return(r&&(df>($1=$f(dg +(cj?0:0.14000000059604645)),(($1>eQ)?$1:eQ))));
}
}
function _41(ev,el,e){{return $f($f(((ev>0)?0.5:0.3499999940395355)*$f(1 - el))*e);
}
}
function _42(H,G,ey,ev,eG,dK,eR,eS){{let dd=$f($f($f(Math.sin($f(H*0.01745329238474369)))*G)*ey);
if(((ev<=0)&&(H<25))){(dd=0);
}if((eG<=0)){(dd=(-1.600000023841858));
}else{if((ev>0)){(dd=$f(dd -((dd>0)?eS:eR)));
}}if(dK){(dd=1.2000000476837158);
}return dd;
}
}
function _43(eT,dJ){let $1,$2;{return($2=($1=$f(dJ - 0.699999988079071),((0>$1)?0:$1)),((eT<$2)?eT:$2));
}
}
function _44(ec,dh,dX){{return _67(_5r(_5q(0,ec,0),new _12().$new_Single_Single_Single(dh.x,0,dh.y)),dX);
}
}
function _45(aI,aC){{for(let aK of aI){{if((aK.id===aC)){return aK.asks;
}}}
return false;
}
}
function _46(aI,aC){{for(let aK of aI){{if((aK.id===aC)){return true;
}}}
return false;
}
}
function _47(eU){{return $f(4 + $f($f(8 - 4)*_57($f($f(eU - 15)/ 15))));
}
}
function _48(eV){{return((eV&8)!==0);
}
}
function _49(eW,aJ,eX,eY){{return(((eW|(aJ?8:0))|(eX?16:0))|(eY?32:0));
}
}
function _4a(eV){{return((eV&32)!==0);
}
}
function _4b(eV){{return((eV&16)!==0);
}
}
function _4c(M,ay,eZ,fa,fb,be){let $1,$2;{let bl=new _11().$new($f(M.x - eZ.x),$f(M.z - eZ.z));
let bG=new _11().$new(ay.x,ay.z);
let b=bl.magnitude;
let f=bG.sqrMagnitude;
if((((fa<=0)||(f<1.000000013351432E-10))||(_5s(bl,bG)>=0))){return ay;
}let ag=_57($f((-_5s(bl,bG))/ f));
let bH=_5v(bl,_5u(bG,ag)).magnitude;
let fc=($1=$f(b + fb),((fa<$1)?fa:$1));
if((bH>=$f(fc - 9.999999747378752E-06))){return ay;
}(be.met=true);
let cp=((b>9.999999747378752E-05)?_5y(bl,b):_5w(bG.normalized));
let g=new _11().$new(cp.y,(-cp.x));
let cr=bG.magnitude;
let fd=_5s(bG,g);
if(((be.side===0)||(!be.turned&&(Math.abs(fd)>$f(0.30000001192092896*cr))))){(be.side=((fd<0)?(-1):1));
}if(($f(fd*$f(be.side))<$f(0.800000011920929*cr))){(fd=$f($f(0.800000011920929*cr)*$f(be.side)));
}let Z=_5v(bl,_5u(g,fd));
if((Z.magnitude<fc)){(Z=_5u(Z.normalized,fc));
}let fe=_5x(Z,bl);
let aY=($2=((b<fa)?fb:0),((cr>$2)?cr:$2));
if((fe.magnitude>aY)){(fe=_5u(fe.normalized,aY));
}return new _12().$new_Single_Single_Single(fe.x,ay.y,fe.y);
}
}
function _4d(ff){{return $f(0.46000000834465027*_57($f(2 - ff)));
}
}
function _4e(ae,ff){let $1,$2,$3,$4;{let ar=$f(Math.sqrt(($1=$f(0.5625 - $f(ae*ae)),((0>$1)?0:$1))));
let fg=$f(0.5600000023841858*($2=$f(ar / 0.75),((1<$2)?1:$2)));
return((ff<=1)?($3=$f($f(ar + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(fg - $3)*_57(ff)))):$f(fg*($4=$f(2 - ff),((0>$4)?0:$4))));
}
}
function _4f(cP){{let aX=$lower($trim(cP,[46,44,63,33,59,58]));
for(let cT of aX.split($char(45))){{if(((cT.length>0)&&((((_6z.indexOf(cT)>0)||(_70.indexOf(cT)>1))||(cT==="hundred"))||(cT==="thousand")))){return true;
}}}
return false;
}
}
function _4g(fh,M){{if((M<=$at($at(fh,0),0))){return $at($at(fh,0),1);
}{let aD=1;
for(;(aD<fh.length);(aD=(aD + 1|0))){let ao=$at(fh,(aD - 1|0));
let ap=$at(fh,aD);
if((M<$at(ap,0))){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*(M - $at(ao,0)))/($at(ap,0)- $at(ao,0))));
}}
}
return $at($at(fh,(fh.length - 1|0)),1);
}
}
function _4h(an,u){let $1;{let ao;let dx=(an.over?u.over:1);
if((an.air==null)){return dx;
}let fi=(($1=u.air,($1 !=null&&((ao=$1),true)))?ao:0.5);
return(dx*Math.max(0,Math.min(1,((fi - $at(an.air,0))/($at(an.air,1)- $at(an.air,0))))));
}
}
function _4i(fj,fk){let $1,$2,$3;{let bt=(-1);
let ev=0;
{let aD=0;
for(;(aD<fj.canopies.length);(aD=(aD + 1|0))){let am=$at(fj.canopies,aD);
if(($at(am,1)<($at(fk,1)+ 1))){continue;
}let dx=Math.max(0,Math.min(1,((1.25 -(($1=($at(am,0)- $at(fk,0)),$2=($at(am,2)- $at(fk,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(am,3)))/ 0.65)));
if((dx>ev)){($3=[aD,dx],(bt=$3[0]),(ev=$3[1]));
}}
}
return [bt,ev];
}
}
function _4j(bD){{return Math.max(0,Math.min(1,bD));
}
}
function _4k(be,ao,ap,fl,fm){let $1;{let aa=be.Inside(ao);
let bg=be.Inside(ap);
($1=[0,1],(fl.v=$1[0]),(fm.v=$1[1]));
{let aD=0;
for(;(aD<3);(aD=(aD + 1|0))){let fn=((aD===1)?(-0.3):(-$at(be.size,aD)));
let fo=$at(be.size,aD);
let ce=($at(bg,aD)- $at(aa,aD));
if((Math.abs(ce)<1E-06)){if((($at(aa,aD)<fn)||($at(aa,aD)>fo))){return false;
}continue;
}
let an=((fn - $at(aa,aD))/ ce);
let s=((fo - $at(aa,aD))/ ce);
(fl.v=Math.max(fl.v,Math.min(an,s)));
(fm.v=Math.min(fm.v,Math.max(an,s)));
}
}
return(fl.v<fm.v);
}
}
function _4l(fp){{return(16000*Math.pow(0.02812499925494194,fp));
}
}
function _4m(be,aa){{let bt=9;
for(let ce of be.doors){{(bt=Math.min(bt,_4p(ce,aa)));
}}
return bt;
}
}
function _4n(fj,fk,M){let $1,$2,$3;{let fq=0;
for(let be of fj.rooms){{let fl,fm;if(!($3=_4k(be,fk,M,($1={v:null}),($2={v:null})),(fl=$1.v),(fm=$2.v),$3)){continue;
}for(let s of [fl,fm]){{if(((s<=0)||(s>=1))){continue;
}let fr=_4m(be,[($at(fk,0)+(($at(M,0)- $at(fk,0))*s)),($at(fk,1)+(($at(M,1)- $at(fk,1))*s)),($at(fk,2)+(($at(M,2)- $at(fk,2))*s))]);
if(be.Holds(fk)){(fr=Math.min(fr,_4m(be,fk)));
}(fq=(fq +(0.35 +(0.65*Math.max(0,Math.min(1,((fr - 0.8)/ 2.6)))))));
}
}
if(((fq*0.75)>=1)){return 1;
}}
}
return(fq*0.75);
}
}
function _4o(bR,cs,ce,df){{if((ce>=cs)){return 0;
}let dC=Math.max(0,Math.min(1,((ce -(cs*0.6))/(cs*0.4))));
return(((ce<=bR)?1:Math.pow((bR / ce),df))*(1 -((dC*dC)*(3 -(2*dC)))));
}
}
function _4p(ao,ap){{return Math.sqrt((((($at(ao,0)- $at(ap,0))*($at(ao,0)- $at(ap,0)))+(($at(ao,1)- $at(ap,1))*($at(ao,1)- $at(ap,1))))+(($at(ao,2)- $at(ap,2))*($at(ao,2)- $at(ap,2)))));
}
}
function _4q(ab,ac){{return Math.sqrt(((ab*ab)+(ac*ac)));
}
}
function _4r(fp){{return Math.pow(10,(((-12)*fp)/ 20));
}
}
function _4s(fs,fj,fk,u){let $10,$11,$12,$13,$14;{let ft,ev;const fu=(aD,fw,fx,dx)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let an=$at(fs.sounds,aD);
let fa=(an.place==="round");
let fv=(fa||(an.place==="canopy"));
let M=(fa?_4x(fs,an,BigInt((Math.imul(aD,97)+ fw|0)),fx,fk,u):_4w(fs,an,fw,(fx??new _x()),fk,ft,fj));
if((M==null)){return;
}let cO=(((((an.level*dx)*((($1=fx)==null?null:$1.loud)??1))*(fv?(fa?1:ev):_4o(an.near,an.far,_4p(M,fk),an.steep)))*(an.wind?($2=u.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_4h(an,u));
if((cO<0.004)){return;
}let fp=(fv?(fy?0.75:0):_4n(fj,fk,M));
let fz=(((!fy&&(ft>=0))&&!fv)&&(($3=($at(M,0)- $at($at(fj.canopies,ft),0)),$4=($at(M,2)- $at($at(fj.canopies,ft),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(fj.canopies,ft),3)));
(cO=(cO*(Math.pow(10,(((-12)*fp)/ 20))*(fz?(1 +(0.25*ev)):1))));
if((cO<0.004)){return;
}let fA=(fv?0:(fy?0.12:(0.06 +((fz?0.3:0.1)*ev))));
aN.push(($5=new _y(),($5.sound=aD),($5.spot=fw),($5.k=((($6=fx)==null?null:$6.k)??0n)),($5.stroke=(fx !=null)),($5.clip=an.clip),($5.at=M),($5.loud=cO),($5.dull=fp),($5.wet=fA),($5.start=((($7=fx)==null?null:$7.start)??0)),($5.pitch=((($8=fx)==null?null:$8.pitch)??1)),($5.take=((($9=fx)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_4i(fj,fk),(ft=$10[0]),(ev=$10[1]));
let fy=$list(fj.rooms).some((v)=>((be)=>{{return be.Holds(fk);
}
})(v));
let aN=[];
{let aD=0;
for(;(aD<fs.sounds.length);(aD=(aD + 1|0))){let an=$at(fs.sounds,aD);
if((an.walks !=null)){continue;
}let fB=fs.clips.get(an.clip);
if(!Number.isNaN(an.when)){let bv;let fC=(($11=u.evening,($11 !=null&&((bv=$11),true)))?(bv - an.when):(-Infinity));
if(((fC>(-0.25))&&(fC<$at($at(fB.takes,0),1)))){fu(aD,0,($12=new _x(),($12.k=BigInt(u.jumps)),($12.start=(u.clock - fC)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let fD=((an.high !=null)?_4g(an.high,$at(fk,1)):1);
if((fD<=0)){continue;
}{let fw=0;
for(;(fw<((($13=an.at)==null?null:$13.length)??((($14=an.paths)==null?null:$14.length)??1)));(fw=(fw + 1|0))){if((fB.takes==null)){fu(aD,fw,null,((_4y(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*fD));
continue;
}
let fE=($most($list(fB.takes),((s)=>{{return $at(s,1);
}
}))*1.3);
for(let au of _4z(fs,aD,fw,(u.clock - fE),(u.clock + 0.25),u,fD)){{if(((au.start +($at($at(fB.takes,au.take),1)/ au.pitch))>u.clock)){fu(aD,fw,au,1);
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
function _4t(aq,ao,ap,ct){{{let bM=(((((((Math.imul((aq>>>0),374761393)>>>0)^(Math.imul((ao>>>0),668265263)>>>0))>>>0)^(Math.imul((ap>>>0),1274126177)>>>0))>>>0)^(Math.imul((ct>>>0),1103515245)>>>0))>>>0);
(bM=(Math.imul(((bM ^(bM>>>15))>>>0),2246822519)>>>0));
(bM=(Math.imul(((bM ^(bM>>>13))>>>0),3266489917)>>>0));
return(((bM ^(bM>>>16))>>>0)/ 4294967296);
}
}
}
function _4u(L,aa){let $1;{let bt=$at(L,0);
let bH=Infinity;
{let aD=1;
for(;(aD<L.length);(aD=(aD + 1|0))){let ao=$at(L,(aD - 1|0));
let ap=$at(L,aD);
let ab=($at(ap,0)- $at(ao,0));
let bB=($at(ap,1)- $at(ao,1));
let ac=($at(ap,2)- $at(ao,2));
let fF=((ab*ab)+(ac*ac));
let s=Math.max(0,Math.min(1,(((($at(aa,0)- $at(ao,0))*ab)+(($at(aa,2)- $at(ao,2))*ac))/((fF===0)?1:fF))));
let bg=[($at(ao,0)+(ab*s)),($at(ao,1)+(bB*s)),($at(ao,2)+(ac*s))];
let fG=_4p(bg,aa);
if((fG<bH)){($1=[bg,fG],(bt=$1[0]),(bH=$1[1]));
}}
}
return bt;
}
}
function _4v(L,aa){{return _4p(_4u(L,aa),aa);
}
}
function _4w(fs,an,fw,et,fk,ft,fj){{if((an.at !=null)){return $at(an.at,fw);
}if((an.line !=null)){return _4u(an.line,fk);
}if((an.paths !=null)){let ao=$at($at(an.paths,fw),0);
let ap=$at($at(an.paths,fw),1);
return [($at(ao,0)+(($at(ap,0)- $at(ao,0))*et.along)),($at(ao,1)+(($at(ap,1)- $at(ao,1))*et.along)),($at(ao,2)+(($at(ap,2)- $at(ao,2))*et.along))];
}
if((ft<0)){return null;
}let am=$at(fj.canopies,ft);
if((an.place !=="rim")){return [($at(am,0)+(($at(fk,0)- $at(am,0))*0.6)),$at(am,1),($at(am,2)+(($at(fk,2)- $at(am,2))*0.6))];
}let cq=(Math.atan2(($at(fk,2)- $at(am,2)),($at(fk,0)- $at(am,0)))+(2.4*(_50(fs.seed,BigInt(ft),et.k,9)- 0.5)));
return [($at(am,0)+(Math.cos(cq)*$at(am,3))),($at(fk,1)- 1.4),($at(am,2)+(Math.sin(cq)*$at(am,3)))];
}
}
function _4x(fs,an,bW,fx,fk,u){let $1;{let au;if(((an.scattered>0)&&($1=fx,($1 !=null&&((au=$1),true))))){let cq=(6.283185307179586*_50(fs.seed,bW,au.k,9));
let fG=(an.scattered*(1 +(1.5*_50(fs.seed,bW,au.k,11))));
return [($at(fk,0)+(Math.sin(cq)*fG)),($at(fk,1)+(fG*((0.9*_50(fs.seed,bW,au.k,12))- 0.35))),($at(fk,2)+(Math.cos(cq)*fG))];
}
return(((an.air==null)||(u.from==null))?fk:[($at(fk,0)+($at(u.from,0)*2)),($at(fk,1)+($at(u.from,1)*2)),($at(fk,2)+($at(u.from,2)*2))]);
}
}
function _4y(fH,fI){{if((fH==null)){return 1;
}let bM=(((fI % 24)+ 24)% 24);
{let aD=0;
for(;(aD<fH.length);(aD=(aD + 1|0))){let ao=$at(fH,aD);
let ap=$at(fH,$rem((aD + 1|0),fH.length));
let fE=((($at(ap,0)- $at(ao,0))+ 24)% 24);
let bv=(((bM - $at(ao,0))+ 24)% 24);
if((fE===0)){(fE=24);
}if((bv<=fE)){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*bv)/ fE));
}}
}
return 0;
}
}
function _4z(fs,aD,fw,bl,Z,u,fD){let $1,$2;{let an=$at(fs.sounds,aD);
let fJ=[];
let bW=BigInt((Math.imul(aD,97)+ fw|0));
let fK=(($1=an.paths)==null?null:$at($1,fw));
let as_=((fK !=null)?(_4p($at(fK,0),$at(fK,1))/ an.pace):((an.bout !=null)?$at(an.bout,0):0));
let fa=((as_>0)?(as_ +((an.rests>=0)?an.rests:$at(an.bout,1))):0);
let dx=(((_4y(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*(an.stirred?u.stirred:1))*fD);
let cc=(fs.clips.get(an.clip).takes.length>>1);
let fL=((an.pitch !=null)?$at(an.pitch,0):0.95);
let h=((an.pitch !=null)?$at(an.pitch,1):1.06);
{let au=$l($dl(Math.floor((bl / an.every)))- 1n);
for(;((Number(au)*an.every)<=Z);(au=$l(au + 1n))){let fM=((Number(au)+(an.loose*_50(fs.seed,bW,au,1)))*an.every);
if(((fM<bl)||(fM>Z))){continue;
}let f=0;
let fN=_50(fs.seed,bW,au,2);
if((fa>0)){let fO=(fM +(fa*_50(fs.seed,bW,0n,3)));
let fP=$dl(Math.floor((fO / fa)));
(f=((fO -(Number(fP)*fa))/ as_));
if((f>1)){continue;
}if((_50(fs.seed,bW,fP,4)<0.5)){(f=(1 - f));
}(fN=_50(fs.seed,bW,fP,5));
}
if((fN>=dx)){continue;
}fJ.push(($2=new _x(),($2.spot=fw),($2.k=au),($2.start=fM),($2.along=f),($2.take=((cc>0)?(Math.imul(Number(BigInt.asIntN(32,(au&1n))),cc)+ $i(Math.floor((_50(fs.seed,bW,au,6)*cc)))|0):0)),($2.pitch=(fL +((h - fL)*_50(fs.seed,bW,au,7)))),($2.loud=(0.72 +(0.28*_50(fs.seed,bW,au,8)))),$2));
}
}
return fJ;
}
}
function _50(aq,ao,ap,ct){{return _4t(aq,Number(BigInt.asIntN(32,ao)),Number(BigInt.asIntN(32,ap)),ct);
}
}
function _51(aB){{return((0.62 +(0.24*Math.sin(((aB*0.19)+(1.7*Math.sin((aB*0.037)))))))+(0.14*Math.sin(((aB*0.43)+ 2))));
}
}
function _52(bf){{return Math.abs(bf);
}
}
function _53(bB,ab){{return $f(Math.atan2(bB,ab));
}
}
function _54(bf){{return $f(Math.ceil(bf));
}
}
function _55(fQ,fR,fS){{if((fQ<fR)){(fQ=fR);
}else{if((fQ>fS)){(fQ=fS);
}}return fQ;
}
}
function _56(fQ,fR,fS){{if((fQ<fR)){(fQ=fR);
}else{if((fQ>fS)){(fQ=fS);
}}return fQ;
}
}
function _57(fQ){{if((fQ<0)){return 0;
}if((fQ>1)){return 1;
}return fQ;
}
}
function _58(bf){{return $f(Math.cos(bf));
}
}
function _59(fT,fU){let $1;{let fV=($1=$f(fU - fT),_55($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((fV>180)){(fV=$f(fV - 360));
}return fV;
}
}
function _5a(fW){{return $f(Math.exp(fW));
}
}
function _5b(bf){{return $f(Math.floor(bf));
}
}
function _5c(bf){{return $i(Math.floor(bf));
}
}
function _5d(fQ){{return((fQ<=0.040449999272823334)?$f(fQ / 12.920000076293945):$f(Math.pow($f($f(fQ + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _5e(ao,ap,fQ){{return((ao !==ap)?_57($f($f(fQ - ao)/ $f(ap - ao))):0);
}
}
function _5f(ao,ap,s){{return $f(ao + $f($f(ap - ao)*_57(s)));
}
}
function _5g(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5h(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5i(ao,ap){{return((ao<ap)?ao:ap);
}
}
function _5j(fT,fU,fX){{return((Math.abs($f(fU - fT))<=fX)?fU:$f(fT + $f((($f(fU - fT)>=0)?1:(-1))*fX)));
}
}
function _5k(bf,aa){{return $f(Math.pow(bf,aa));
}
}
function _5l(s,db){{return _55($f(s - $f($f(Math.floor($f(s / db)))*db)),0,db);
}
}
function _5m(bf){{return $i($round(bf));
}
}
function _5n(bf){{return((bf>=0)?1:(-1));
}
}
function _5o(bf){{return $f(Math.sin(bf));
}
}
function _5p(bf){{return $f(Math.sqrt(bf));
}
}
function _5q(ab,bB,ac){{let fY=$f($f(ab*0.01745329238474369)*0.5);
let fZ=$f($f(bB*0.01745329238474369)*0.5);
let ga=$f($f(ac*0.01745329238474369)*0.5);
let gb=$f(Math.sin(fY));
let gc=$f(Math.cos(fY));
let gd=$f(Math.sin(fZ));
let ge=$f(Math.cos(fZ));
let gf=$f(Math.sin(ga));
let gg=$f(Math.cos(ga));
return new _10().$new($f($f($f(ge*gb)*gg)+ $f($f(gd*gc)*gf)),$f($f($f(gd*gc)*gg)- $f($f(ge*gb)*gf)),$f($f($f(ge*gc)*gf)- $f($f(gd*gb)*gg)),$f($f($f(ge*gc)*gg)+ $f($f(gd*gb)*gf)));
}
}
function _5r(gh,gi){{let ab=$f(gh.x*2);
let bB=$f(gh.y*2);
let ac=$f(gh.z*2);
let gj=$f(gh.x*ab);
let gk=$f(gh.y*bB);
let gl=$f(gh.z*ac);
let gm=$f(gh.x*bB);
let gn=$f(gh.x*ac);
let go=$f(gh.y*ac);
let gp=$f(gh.w*ab);
let gq=$f(gh.w*bB);
let gr=$f(gh.w*ac);
return new _12().$new_Single_Single_Single($f($f($f($f(1 - $f(gk + gl))*gi.x)+ $f($f(gm - gr)*gi.y))+ $f($f(gn + gq)*gi.z)),$f($f($f($f(gm + gr)*gi.x)+ $f($f(1 - $f(gj + gl))*gi.y))+ $f($f(go - gp)*gi.z)),$f($f($f($f(gn - gq)*gi.x)+ $f($f(go + gp)*gi.y))+ $f($f(1 - $f(gj + gk))*gi.z)));
}
}
function _5s(gs,gt){{return $f($f(gs.x*gt.x)+ $f(gs.y*gt.y));
}
}
function _5t(ao,ap,s){{(s=_57(s));
return new _11().$new($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)));
}
}
function _5u(ao,ce){{return new _11().$new($f(ao.x*ce),$f(ao.y*ce));
}
}
function _5v(ao,ap){{return new _11().$new($f(ao.x + ap.x),$f(ao.y + ap.y));
}
}
function _5w(ao){{return new _11().$new((-ao.x),(-ao.y));
}
}
function _5x(ao,ap){{return new _11().$new($f(ao.x - ap.x),$f(ao.y - ap.y));
}
}
function _5y(ao,ce){{return new _11().$new($f(ao.x / ce),$f(ao.y / ce));
}
}
function _5z(){{return new _11().$new(0,0);
}
}
function _60(gs,gt){{return $f($f($f(gs.x*gt.x)+ $f(gs.y*gt.y))+ $f(gs.z*gt.z));
}
}
function _61(ao,ap,s){{(s=_57(s));
return new _12().$new_Single_Single_Single($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)),$f(ao.z + $f($f(ap.z - ao.z)*s)));
}
}
function _62(gu){{return $f(Math.sqrt($f($f($f(gu.x*gu.x)+ $f(gu.y*gu.y))+ $f(gu.z*gu.z))));
}
}
function _63(fT,fU,gv){{let ab=$f(fU.x - fT.x);
let bB=$f(fU.y - fT.y);
let ac=$f(fU.z - fT.z);
let cs=$f($f($f(ab*ab)+ $f(bB*bB))+ $f(ac*ac));
if(((cs===0)||((gv>=0)&&(cs<=$f(gv*gv))))){return fU;
}let gw=$f(Math.sqrt(cs));
return new _12().$new_Single_Single_Single($f(fT.x + $f($f(ab / gw)*gv)),$f(fT.y + $f($f(bB / gw)*gv)),$f(fT.z + $f($f(ac / gw)*gv)));
}
}
function _64(fQ){{let bC=_62(fQ);
return((bC>9.999999747378752E-06)?_6a(fQ,bC):_6c());
}
}
function _65(){{return new _12().$new_Single_Single_Single(0,(-1),0);
}
}
function _66(){{return new _12().$new_Single_Single_Single(0,0,1);
}
}
function _67(ao,ce){{return new _12().$new_Single_Single_Single($f(ao.x*ce),$f(ao.y*ce),$f(ao.z*ce));
}
}
function _68(ao,ap){{return new _12().$new_Single_Single_Single($f(ao.x + ap.x),$f(ao.y + ap.y),$f(ao.z + ap.z));
}
}
function _69(ao,ap){{return new _12().$new_Single_Single_Single($f(ao.x - ap.x),$f(ao.y - ap.y),$f(ao.z - ap.z));
}
}
function _6a(ao,ce){{return new _12().$new_Single_Single_Single($f(ao.x / ce),$f(ao.y / ce),$f(ao.z / ce));
}
}
function _6b(){{return new _12().$new_Single_Single_Single(0,1,0);
}
}
function _6c(){{return new _12().$new_Single_Single_Single(0,0,0);
}
}
function _6d(f,gx){{let fn=0;
let fo=(f.length - 1|0);
{while((((fo - fn|0)>1))){let gy=((fn + fo|0)/ 2|0);
if(($at(f,gy)<=gx)){(fn=gy);
}else{(fo=gy);
}}
}
let cB=$f($at(f,fo)- $at(f,fn));
return [fn,((cB>9.999999747378752E-06)?$f($f(gx - $at(f,fn))/ cB):0)];
}
}
function _6e(fk,bl,gz){let $1,$2,$3,$4,$5,$6;{let fL=0;
let h=0;
let fF=0;
for(let gA of _71){{let gB=Math.cos(gA);
(fL=(fL +(gB*($1=_6f(fk,_6j(bl,gA,0.05999999865889549),45,gz),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(gB*($3=_6f(fk,_6j(bl,gA,0.5),45,gz),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(fF=(fF + gB));
}
}
let fv=(((fL*0.6200000047683716)+(h*0.3799999952316284))/ fF);
let cp=_6f(fk,_6j(bl,3.141592653589793,0.05999999865889549),9,gz);
let gC=((Math.sqrt((_6i(fk,bl,1.5707963267948966,gz)*_6i(fk,bl,(-1.5707963267948966),gz)))*fv)*($5=Math.max(0,Math.min(1,cp)),(($5*$5)*(3 -(2*$5)))));
let q=_6g(fk,_6j(bl,0,0),gz);
let dI=q;
{let au=1;
for(;(au<4);(au=(au + 1|0))){(dI=(dI + _6g(fk,_6j(bl,((au*0.5)*3.141592653589793),0),gz)));
}}
return($6=new _13(),($6.open=fv),($6.squeezed=gC),($6.over=(dI / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*fv))*(1 +(0.75*gC)))*(1 +((0.3499999940395355*q)*fv)))*(1 -((0.5*(1 - cp))*fv)))),$6);
}
}
function _6f(fk,cq,aY,gz){{return(Math.min(aY,gz(fk,cq,aY))/ aY);
}
}
function _6g(fk,cq,gz){let $1,$2;{if((gz(fk,cq,3)<3)){return 0;
}let bd=[($at(fk,0)+($at(cq,0)*3)),($at(fk,1)+($at(cq,1)*3)),($at(fk,2)+($at(cq,2)*3))];
return($1=_6f(bd,[0,(-1),0],40,gz),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _6h(bD){{let am=Math.max(0,Math.min(1,bD));
return((am*am)*(3 -(2*am)));
}
}
function _6i(fk,bl,gA,gz){let $1;{let gD=0;
for(let fG of _72){{(gD=(gD +(1 - _6f(fk,_6j(bl,(gA + fG),0),24,gz))));
}}
return($1=Math.max(0,Math.min(1,((gD / _72.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _6j(bl,gA,ae){{let an=Math.sin(gA);
let am=Math.cos(gA);
let ar=Math.cos(ae);
return [((($at(bl,0)*am)+($at(bl,2)*an))*ar),Math.sin(ae),((($at(bl,2)*am)-($at(bl,0)*an))*ar)];
}
}
function _6k(ao,ap){{return $f($f(((ao>ap)?ao:ap)+ 0.05000000074505806)/ $f(((ao<ap)?ao:ap)+ 0.05000000074505806));
}
}
function _6l(L,p){let $1,$2,$3,$4,$5;{let gE=new _15();
let aN=L.words;
let gF=L.wide;
let gG=L.space;
let dt=(-gG);
for(let gH of gF){{(dt=$f(dt + $f(gH + gG)));
}}
let ab=0;
let gI=(-1);
let cP=0;
let gJ=0;
let gK=0;
let gL=0;
{let aD=0;
for(;(aD<aN.length);(aD=(aD + 1|0))){let gM=((aD>0)&&_6o($at(aN,(aD - 1|0))));
if(gM){(gJ=(gJ + 1|0));
}if((((gI<0)||($f($f(ab + gG)+ $at(gF,aD))>p))||((gM&&(ab>$f(p*0.44999998807907104)))&&(dt>$f(p*0.30000001192092896))))){if(((gI>=0)&&gM)){(gK=(gK + 1|0));
}(gI=(gI + 1|0));
gE.rows.push(0);
(ab=(-gG));
(gL=0);
}
(ab=$f(ab + gG));
let gN=((_1q($at(aN,aD))>0)?cP:($1=(cP - 1|0),((0>$1)?0:$1)));
gE.parts.push(($2=new _18(),($2.row=gI),($2.word=gN),($2.from=ab),($2.to=$f(ab + $at(gF,aD))),$2));
if((L.advance==null)){(ab=$f(ab + $at(gF,aD)));
}else{for(let am of $chars($at(aN,aD))){{gE.letters.push(($3=new _16(),($3.c=am),($3.x=ab),($3.row=gI),($3.word=gN),($3.part=aD),$3));
(ab=$f(ab + L.advance(am)));
}
}
}$put(gE.rows,gI,ab);
(dt=$f(dt - $f($at(gF,aD)+ gG)));
(gL=(gL + 1|0));
if((_1q($at(aN,aD))>0)){(cP=(cP + 1|0));
}}
}
(gE.lines=gE.rows.length);
for(let be of gE.rows){{(gE.wide=($4=gE.wide,(($4>be)?$4:be)));
}}
if((gE.lines>1)){(gE.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(gE.rows,1,$at)/ gE.wide)),((0>$5)?0:$5))+((gL<2)?0.30000001192092896:0))+(((gJ>0)&&(gK===0))?0.25:0)));
}return gE;
}
}
function _6m(gx,ci,bh){let $1;{let au=$at(_73,_56(bh,0,(_73.length - 1|0)));
return _55($f($f(0.05999999865889549*au)/ $f($f(2*((gx>0.10000000149011612)?gx:0.10000000149011612))*ci)),($1=$f(0.026000000536441803*au),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _6n(gO,gP){let $1;{return($1=$f($f($f(gO + 0.05000000074505806)/ $at(_74,_56(gP,0,(_74.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _6o(cP){let $1;{return($1=$back(cP,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _6p(cv,t){{return $f($f(t + $f($f(cv.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _6q(am){{return $f($f($f(0.2125999927520752*am.linear.r)+ $f(0.7152000069618225*am.linear.g))+ $f(0.0722000002861023*am.linear.b));
}
}
function _6r(cF,gQ){let $1;{let gH=($1=new _17(),($1.words=cF.split($char(32)).filter((v)=>v)),($1.space=$f(gQ(32)*1.100000023841858)),($1.advance=gQ),$1);
(gH.wide=$made(gH.words.length,()=>0));
{let aD=0;
for(;(aD<gH.words.length);(aD=(aD + 1|0))){for(let am of $chars($at(gH.words,aD))){{$put(gH.wide,aD,$f($at(gH.wide,aD)+ gQ(am)));
}}
}}
return gH;
}
}
function _6s(L,aY){let $1,$2,$3;{const fu=(p)=>{{let ap=_6l(L,p);
if(((ap.wide<=$f(((aY>gR)?aY:gR)+ 9.999999747378752E-05))&&!aN.some((v)=>((bE)=>{{return((bE.lines===ap.lines)&&(Math.abs($f(bE.wide - ap.wide))<0.0010000000474974513));
}
})(v)))){aN.push(ap);
}return;
}
};
let aN=[];
let gR=0;
let fF=_6l(L,1000000).wide;
for(let gH of L.wide){{(gR=((gR>gH)?gR:gH));
}}
for(let Y of _75){{let dL=($1=((Y<aY)?Y:aY),((gR>$1)?gR:$1));
fu($f(dL + 0.0010000000474974513));
fu($f(($3=($2=$f($f(fF / $f(Math.ceil($f(fF / dL))))*1.1200000047683716),((dL<$2)?dL:$2)),((gR>$3)?gR:$3))+ 0.0010000000474974513));
}
}
return aN;
}
}
function _6t(cv,aY,gQ){{return _6s(_6r(cv,gQ),aY);
}
}
function _6u(ao,bK){{let an=0;
for(let ap of bK){{if(((Math.abs($f(ao.x - ap.x))<$f($f(ao.w + ap.w)- 9.999999974752427E-07))&&(Math.abs($f(ao.y - ap.y))<$f($f(ao.h + ap.h)- 9.999999974752427E-07)))){(an=$f(an + $f($f(ao.Over(ap)*ap.much)+ 9.999999974752427E-07)));
}}}
return an;
}
}
function _6v(ao,aX,ap,cd){let $1,$2,$3,$4,$5;{return(($f(ao - aX)>=$f($f(ap + cd)- 9.999999747378752E-06))?($1=new _1a(),($1.s=1),($1.gap=($2=$f($f($f(ao - aX)- ap)- cd),((0>$2)?0:$2))),$1):(($f(ao + aX)<=$f($f(ap - cd)+ 9.999999747378752E-06))?($3=new _1a(),($3.s=(-1)),($3.gap=($4=$f($f($f(ap - cd)- ao)- aX),((0>$4)?0:$4))),$3):($5=new _1a(),($5.gap=$f($f(ao - ap)/ cd)),$5)));
}
}
let _6w=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _6x=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _6y=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _6z=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _70=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _71=[(-0.7),(-0.35),0,0.35,0.7];
let _72=[(-0.3),0,0.3];
let _73=[1,1.2000000476837158,1.4500000476837158,1.75];
let _74=[10.5,13,17];
let _75=[5,6.5,8,9.5,11,13,15,17.5,20];
let _76=new _11().$new(0.10000000149011612,0.12999999523162842);
let _77=new _11().$new(0.12999999523162842,0.17000000178813934);
let _78=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1q,Beats:_1l,Seconds:_1n};
export const TownHearing$={Most:12,Salted:97,Luck:_4t,ShareAt:_4y,Along:_4g,Fall:_4o,Cutoff:_4l,CapOver:_4i,OffLine:_4v,WindAt:_51,Strokes:_4z,Heard:_4s};
export const WindByShape$={Lee:45,At:_6e};
export const TownShape_Room$={make:(...a)=>new _s().$new(...a),fresh:()=>new _s()};
export const SittingAsks$={fresh:()=>new _m()};
export const SitTogether$={make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _h()};
export const SitAsked$={fresh:()=>new _j()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_49,Roused:_4a,Asks:_48,Told:_4b};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _73;},get Contrast(){return _74;},Several_String_Single_FuncOfCharSingle:_6t,Several_Line_Single:_6s,Lasts:_6p,CapitalAt:_6m,LightOf:_6q,Against:_6k,Darkest:_6n};
export const WordsLaid_Line$={fresh:()=>new _17()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _76;},get Skull(){return _77;},fresh:()=>new _19()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _1b().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _1b()};
export const PersonTurns$={Soft:_2z};
export const FaceNear$={fresh:()=>new _9()};
export const SolidWalk$={FaceKept:_4e,fresh:()=>new _n()};
export const WalkedLine$={At:_6d};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1g,GivesTo:_1f};
export const Color$={fresh:()=>new _z()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _12().$new_Single_Single_Single(...a),fresh:()=>new _12()};
export const OneBody$={Numbers:_1t,Ladders:_1r};
export const LadderWalk$={fresh:()=>new _d()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_2w,Goes:_2q,Moves:_2t,Leaps:_2s,Falls:_2o,Lands:_2r,Gives:_2p,Eyes:_2n};
export const OwnWalk_Seen$={fresh:()=>new _g()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2i,Sinks:_2l,RoofAt:_2j,Settles:_2k,Eases:_2h,Dry:_2g};
export const OwnFall$={Pushed:_26,Staggers:_27,Lies:_25};
export const KnockedDown$={fresh:()=>new _b()};
export const OwnRest$={StandsUp:_2e,Rises:_2c,Looks:_2a,Settles:_2d,Takes:_2f,Lowers:_2b};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_38,Pace:_37,EdgeAt:_33,CanLie:_32};
export const SailorSums$={Afloat:_3o};
export const OwnHang$={Step:_28};
export const OwnDeck$={Walks:_1y,Slides:_1w,Keeps:_1v};
export const OwnDive$={DeepEnough:_20,OffLand:_24,Begins:_1z,Falls:_21,Glides:_22};
export const TownStride$={Slope:55,make:(...a)=>new _w().$new(...a),fresh:()=>new _w()};
export const Vector2$={fresh:()=>new _11()};
export const RopeBridge$={make:(...a)=>new _i().$new(...a),fresh:()=>new _i()};
export const BridgeCrew$={fresh:()=>new _3()};
export const CityMurmur$={fresh:()=>new _7()};
export const TownNow$={fresh:()=>new _q()};
export const TownShape$={fresh:()=>new _r()};
export const TownSounds$={fresh:()=>new _t()};
export const TownSounds_Clip$={fresh:()=>new _u()};
export const TownSounds_Sound$={fresh:()=>new _v()};
