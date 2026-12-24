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
const $blank=(c)=>(c>=9&&c<=13)||c===32||c===133||c===160||c===5760||(c>=8192&&c<=8202)||c===8232||c===8233||c===8239||c===8287||c===12288;
const $trim=(s,all,before=true,after=true)=>{
const out=(c)=>(all?.length?all.includes(c):$blank(c));
let from=0,to=s.length;
while(before&&from<to&&out(s.charCodeAt(from)))from++;
while(after&&to>from&&out(s.charCodeAt(to - 1)))to--;
return s.slice(from,to);
};
const $within=(a,from,n)=>(from<0||n<0||from + n>a.length?$throw('ArgumentException'):null);
const $sized=(a,n,none,shares)=>$made(n,none).map((v,i)=>(a&&i<a.length?(shares?$copy(a[i]):a[i]):v));
const $less=(a,b)=>(a<b?-1:a>b?1:a===b?0:a !==a?(b !==b?0:-1):1);
const $list=(a)=>(Array.isArray(a)?a:a.$sorted?a.$sorted():[...$each(a)]);
const $most=(a,by,way=1)=>{if(!a.length)$throw('InvalidOperationException');let most=by(a[0]);for(let i=1;i<a.length;i++){const v=by(a[i]);if($less(v,most)*way>0)most=v;}return most;};
const $order=(from,by,way)=>({*[Symbol.iterator](){yield*this.$sorted();},from,by:[[by,way]],$sorted(){return $list(this.from).map((v)=>[v,...this.by.map(([k])=>k(v))]).sort((a,b)=>{for(let i=0;i<this.by.length;i++){const l=$less(a[i + 1],b[i + 1]);if(l)return l*this.by[i][1];}return 0;}).map((v)=>v[0]);}});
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
if(was !==undefined)return(this.kept[was]={Key:k,Value}).Value;
const i=this.free.length?this.free.pop():this.kept.length;
this.where.set(k,i);
return(this.kept[i]={Key:k,Value}).Value;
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
*$pairs(){for(const e of this.kept)if(e)yield e;}
[Symbol.iterator](){return this.$pairs();}
values(){return new $Side(this,'Value');}
keys(){return new $Side(this,'Key');}
}
class $Side{
constructor(of,side){this.of=of;this.side=side;}
get size(){return this.of.size;}
*[Symbol.iterator](){for(const e of this.of.$pairs())yield e[this.side];}
}
class $Set extends $Table{
[Symbol.iterator](){return this.keys()[Symbol.iterator]();}
}
const $each=(a)=>(typeof a==='string'?$chars(a):a);
const $seq=(walk)=>({[Symbol.iterator]:walk});
const $part=(a,from,n=Infinity)=>$seq(function*(){let i=0;if(n>0)for(const v of $each(a)){if(i++>=from)yield v;if(i>=Math.max(from,0)+ n)return;}});
const $any=(a,is)=>{for(const v of $each(a))if(is(v))return true;return false;};
class _0{
constructor(){this.diveKeepsLook=1;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.floatsUpBy=0.699999988079071;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.02500000037252903;this.headBobsRound=1;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0.15000000596046448;this.jumpHangs=0.7799999713897705;this.jumpHigh=0.949999988079071;this.jumpLateBy=0.15000000596046448;this.keepsToGround=0.20000000298023224;this.ladderDownTimesAsFast=1.25;this.ladderPullsAtEachRung=0.3499999940395355;this.ladderUp=1.100000023841858;this.ladderUpLaden=0.6000000238418579;this.landingDips=0.4000000059604645;this.liesBackIn=0.20000000298023224;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.800000011920929;this.runTimesAsFast=2.0999999046325684;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0.30000001192092896;this.steersInAir=4;this.stepLong=0.550000011920929;this.stepLongerByPace=0.25;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.11999999731779099;this.stopsIn=0.20000000298023224;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0.30000001192092896;this.walkPace=2.5999999046325684;this.waterEasesIn=0.18000000715255737;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveKeepsLook=0;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.floatsUpBy=0.30000001192092896;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.landingDips=0;this.liesBackIn=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepLong=0;this.stepLongerByPace=0;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsDownAgainst=0.30000001192092896;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterEasesIn=0;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _13();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _13();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _13();this.floatAt=0;this.fly=new _13();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _13();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _13();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _13();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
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
}let l=((i&&(e>9.999999747378752E-05))?_57($f($f(g - b.side)/ e),(-2),2):0);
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
constructor(){this.before=new _13();this.faces=new _13();this.foot=new _13();this.head=new _13();this.past=new _13();this.wide=0;}
$copy(){const o=new _8();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _6b(this.head,this.foot).normalized;
}
}
$new(m,n,o,p,q,r){{(this.foot=m);
(this.head=n);
(this.faces=new _13().$new_Single_Single_Single(o.x,0,o.z).normalized);
(this.wide=p);
(this.before=q);
(this.past=r);
}
return this;}
FeetAt(s){{return _6b(this.On(s),_69(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_6b(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(s){let $1;{return _6a(this.foot,_69(this.Along,_57(s,0,($1=_6b(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
}
}
}
class _9{
constructor(){this.at=new _13();this.size=0;this.turn=0;this.who=0;}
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
Next(u,v,w,x,y,z,A){let $1;{return($1=_38(u,v,w,x,y,z,A),(this.Down?3:$1));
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
(this.At=$f(this.At + $f($f(K*_1m(this.pace,K,(I>0),this.At))*e)));
if(((K>0)&&(this.At>=($1=this.On,($2=_6b($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((K<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($3=this.On,($4=_6b($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))*0.5)))))){return this.Off(2);
}(this.At=_57(this.At,0,($5=this.On,($6=_6b($5.head,$5.foot),$f(Math.sqrt($f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(F){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_57(this.At,0,($1=this.On,($2=_6b($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return F;
}
}
Onto(F){let $1;{return($1=F,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(L,M,N){let $1;{(this.On=L);
(this.At=_57(M,0,($1=_6b(L.head,L.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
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
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _13();this.laden=false;this.pushed=new _13();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _h();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _i{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(O,P,Q,R,S,T,U,V,W,X){let $1;{let Y=_2z(O,P,Q,R,U,X);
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
if((Q>=O)){_1j("a night slept");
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
constructor(){this.a=new _13();this.across=new _12();this.at=$made(6,()=>0);this.b=new _13();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _12();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_59($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _57(g,(-0.41999998688697815),0.41999998688697815);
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
Place_BridgePose_Single_Single_Single(af,f,g,ae){let $1;{let ag=_59($f(f / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ak=$f($f(af.swing1*ah)+ $f(af.swing2*ai));
let al=$f($f(af.twist*ah)- $f(0.2199999988079071*ak));
let am=$f(Math.cos(al));
let an=$f(Math.sin(al));
let l=$f($f($f(g*am)- $f(ae*an))+ ak);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_59(ag))))- $f($f(6.800000190734863*ag)*$f(1 - ag)))+ $f(af.give1*ah))+ $f(af.give2*ai))+ $f(af.give3*aj))+ $f($f(0.18000000715255737*ak)*ak))+ $f(g*an))+ $f(ae*am));
return new _13().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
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
let ar=new _12().$new($f(ap.x - ao.x),$f(ap.z - ao.z));
(this.length=ar.magnitude);
(this.way=_60(ar,this.length));
(this.across=new _12().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_1i(1,2,3,(aq + 141|0))))),$i($round($1))));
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
let ag=_59($f(aw.along / this.length));
let ah=$f(Math.sin($f(3.1415927410125732*ag)));
let ai=$f(Math.sin($f(6.2831854820251465*ag)));
let aj=$f(Math.sin($f(9.42477798461914*ag)));
let ax=$f(0.20000000298023224*(aw.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_70,0)*$at(_70,0))*ax)*ah)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_70,1)*$at(_70,1))*ax)*0.4000000059604645)*ai)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_70,2)*$at(_70,2))*ax)*0.20000000298023224)*aj)));
let ay=$f(Math.sin($f($f(3.1415927410125732*aw.along)/ 0.7200000286102295)));
let az=_57($f(aw.side / 0.41999998688697815),(-1),1);
let aA=$f($f($f($f(1*az)*0.3499999940395355)+ $f(0.5*aw.sideways))+ $f(0.25*ay));
$put(this.push,3,$f($at(this.push,3)+ $f(aA*ah)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aA*0.699999988079071)*ai)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*az)+ $f(0.25*ay))*ah)));
}
}
if((as_.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_70,5))*$at(_70,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((as_.length - 2|0)))*0.699999988079071)));
}{let au=0;
for(;(au<6);(au=(au + 1|0))){$put(this.going,au,$f($at(this.going,au)+ $f($f($f($at(this.push,au)- $f($f($at(_70,au)*$at(_70,au))*$at(this.at,au)))- $f($f($f(2*$at(_71,au))*$at(_70,au))*$at(this.going,au)))*0.01666666753590107)));
$put(this.at,au,_57($f($at(this.at,au)+ $f($at(this.going,au)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_59($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(aB,as_,at){{let u=_3b(aB);
if((((this.tick===(-9223372036854775808n))||($l(u - this.tick)>240n))||(u<$l(this.tick - 240n)))){(this.tick=$l(u - 240n));
}{for(;(this.tick<u);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,as_,at);
}}
}
}
}
class _k{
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
Stands(aG,aH,aI){{if(((((this.Now===1)&&(aG||!_47(aI,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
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
for(;(aD>=0);(aD=(aD - 1|0))){if(!_47(aI,$at(this.sat,aD))){if(_48(aI,$at(this.sat,aD))){(aF=$at(this.sat,aD));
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
class _l{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _l();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _m{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(O,aM,R,T){{let aN=((O>0)&&(aM>=O));
if((aN&&!this.Everybody)){(this.AtSea=(R>0));
}if(!aN){(this.AtSea=false);
}(this.SatFor=(aN?$f(this.SatFor +((0>T)?0:T)):0));
(this.Everybody=aN);
}
}
$new(){this.$new_Hurry_PassingTime(new _a(),new _i());
{}
return this;}
$new_Hurry_PassingTime(aO,aP){{(this.hurry=aO);
(this.passing=aP);
}
return this;}
StepAshore(O,aM,Q,R,S,T,U,V,W){{return this.passing.Step(O,((this.AtSea||(this.hurry.Times>1))?0:aM),Q,R,S,T,U,V,W,$f(4 + $f($f(8 - 4)*_59($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _n{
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
let aV=((!this.sat||(($2=_5b(this.yaw,aS),Math.abs($2))>8))||(Math.abs($f(this.pitch - aT))>8));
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
class _o{
constructor(){this.before=new _13();this.stand=new $Table();this.stepped=false;this.wished=new _13();}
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
if(!($2=this.stand.read(aW,($1={v:null}),null),(aX=$1.v),$2)){this.stand.set(aW,(aX=new _q()));
}(aX.at=M);
(aX.faces=o);
if((aX.room.length<M.length)){(aX.room=$sized(aX.room,M.length,()=>new _p(),true));
}}
}
Step(M,ay,e,aZ,ba){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return ay;
}let bb=new _12().$new(ay.x,ay.z).magnitude;
let bc=((this.stepped&&(bb>9.999999747378752E-06))&&(new _12().$new($f(M.x - this.before.x),$f(M.z - this.before.z)).magnitude<$f(0.30000001192092896*new _12().$new(this.wished.x,this.wished.z).magnitude)));
let bd=null;
for(let aX of this.stand.values()){{{let aD=0;
for(;(aD<aX.at.length);(aD=(aD + 1|0))){let be=$at(aX.room,aD);
if((be.met&&bc)){(be.stuck=$f(be.stuck + e));
if(((be.stuck>0.10000000149011612)&&!be.turned)){($1=[true,(-be.side|0),0],(be.turned=$1[0]),(be.side=$1[1]),(be.stuck=$1[2]));
}else{if((be.turned&&((bd??(bd=((ba==null)||ba(_6c(ay,bb)))))===true))){(be.given=($2=$f(be.given + $f(e /((be.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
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
(ay=_4e(M,ay,bf.at,($6=$f($f(bf.at.y - M.y)- aZ),$7=be.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_59($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),be));
}
(ay=_4e(M,ay,$at(aX.at,aD),$f(0.46000000834465027*_59($f(2 - be.given))),$f(2*e),be));
}
}
}}
}}
return ay;
}
}
}
class _p{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _p();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _q{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _p());}
}
class _r{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _r();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _s{
constructor(){this.canopies=[];this.rooms=[];}
}
class _t{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _t();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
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
class _u{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _v{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _w{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _x{
constructor(){this.At=new _13();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(bl,ay,e){let $1,$2,$3,$4,$5,$6;{let bm,bn;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*e)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(bl,_6a(ay,_69(_6d(),$f(this.Rise*e))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(bm=$3.v),(bn=$4.v),$5));
if(((this.Rise>0)&&bn)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_6b(this.At,bl),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + e):0));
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
}(this.Lift=$f((((bq||br)||this.InAir)?this.Lift:_57($f($f(this.Lift + bl.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-e)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(bl,ay){let $1,$2,$3,$4,$5;{let bt=bl;
let aY=(-1);
let bu=($1=_3f(ay),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let ae of this.lifts){{let Z=this.moves(bl,ay,ae,($2={v:null}),($3={v:null}));
let bv=($4=_3f(_6b(Z,bl)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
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
let bz=($3=this.moves(by,_69(_67(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(bm=$1.v),$3);
(this.At=(bm?bz:by));
(this.InAir=!bm);
(this.Rise=0);
}
}
}
class _y{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _y();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _z{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _z();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _10{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _10();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(be,bA,ap,ao){{(this.r=be);
(this.g=bA);
(this.b=ap);
(this.a=ao);
}
return this;}
get linear(){let $1,$2,$3;{return new _10().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _11{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _11();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ab,bB,ac,aX){{(this.x=ab);
(this.y=bB);
(this.z=ac);
(this.w=aX);
}
return this;}
}
class _12{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _12();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let bC=this.magnitude;
if((bC>9.999999747378752E-06)){this.$set(_60(this.$copy(),bC));
}else{this.$set(_61());
}}
}
$new(ab,bB){{(this.x=ab);
(this.y=bB);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let bD=new _12().$new(this.x,this.y);
bD.Normalize();
return bD;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _13{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _13();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ab,bB,ac){{(this.x=ab);
(this.y=bB);
(this.z=ac);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _66(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _14{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _14();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _15{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _15();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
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
class _16{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _17{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _17();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _18{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _19{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _19();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _1a{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _13();this.hem=0;this.placed=false;this.pos=new _12();this.share=0;this.side=0;this.size=(-1);this.x=new _1b();this.xs=[];this.y=new _1b();this.ys=[];}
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
($4=[_6x(M.x,M.w,bG.x,bG.w),_6x(M.y,M.h,bG.y,bG.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(L,h,bJ,bG,bK,bL,aG){let $1;{let aN=[];
for(let ap of _6u(L,$f($f($f($f(bJ.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let au of _7b){{let aX,bM;if(((au<1)&&($f(bL*au)<0.025974001735448837))){continue;
}($1=this.Sized(ap,bL,au,h,bJ.aspect),(aX=$1[0]),(bM=$1[1]));
this.Weigh(aN,ap,aX,bM,au,bG,bK,bJ.aspect);
}
}
}}
this.Best(aN,bG,aG);
}
}
Hang(aX,bM,bJ,bN,o,e){let $1,$2,$3,$4,$5,$6,$7;{let bG=bJ.Box(bN.at,_7a,bN.size);
if((!this.placed||(this.aspect !==bJ.aspect))){let aN=[];
this.Weigh(aN,null,aX,bM,1,bG,o,bJ.aspect);
if((aN.length===0)){return null;
}this.Best(aN,bG,null);
(this.aspect=bJ.aspect);
}
let bO=this.Keep(new _12().$new(($1=this.x,$2=bG.x,$3=bG.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + aX)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bG.y,$6=bG.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bM)+ $4.gap))):$f($5 + $f($4.gap*$6))))),aX,bM,bG,o,bJ.aspect);
(this.pos=(this.placed?_5v(this.pos,bO,$f(1 - $f(Math.exp($f((-5)*e))))):bO));
(this.placed=true);
let M=this.Keep(this.pos,aX,bM,bG,o,bJ.aspect);
return($7=new _15(),($7.x=M.x),($7.y=M.y),($7.w=aX),($7.h=bM),($7.ahead=bG.ahead),($7.far=bG.far),($7.much=1),$7);
}
}
Keep(bO,aX,bM,bG,bK,bF){let $1,$2,$3,$4,$5;{let bP=($1=$f($f($f(bF*0.5)- 0.03999999910593033)- aX),((0>$1)?0:$1));
let bQ=($2=$f(0.46000000834465027 - bM),((0>$2)?0:$2));
let bR=($3=new _15(),($3.x=_57(bO.x,(-bP),bP)),($3.y=_57(bO.y,(-bQ),bQ)),($3.w=aX),($3.h=bM),$3);
if((_6w(bR,bK)<=0)){return new _12().$new(bR.x,bR.y);
}this.Rooms(aX,bM,bG,bK,bF,bR);
let bH=Infinity;
let bt=new _12().$new(bR.x,bR.y);
for(let bS of this.xs){{for(let bT of this.ys){{let bU=_6w(($4=new _15(),($4.x=bS),($4.y=bT),($4.w=aX),($4.h=bM),$4),bK);
let bI=$f($f($f(bU*4000)+((bU>0)?60:0))+ new _12().$new($f(bS - bR.x),$f(bT - bR.y)).magnitude);
if((bI<bH)){($5=[bI,new _12().$new(bS,bT)],(bH=$5[0]),(bt=$5[1]));
}}
}
}}
return bt;
}
}
PlaceLine(L,h,bJ,bN,o,bh,e,aG){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let aX,bM,bV;(this.head=((this.placed&&(($1=_6b(bN.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_63(this.head,bN.at,$f(1 - $f(Math.exp($f((-9)*e))))):bN.at));
let bG=bJ.Box(this.head,_7a,bN.size);
let bK=o;
let bW=bJ.Box(bN.at,_79,$f(bN.size*1.1200000047683716));
(bW.much=3);
if((($f(Math.abs(bW.x)- bW.w)<$f(bJ.aspect*0.5))&&($f(Math.abs(bW.y)- bW.h)<0.5))){bK.push(bW.$copy());
}let bL=($2=$at(_76,_58(bh,0,(_76.length - 1|0))),_57($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bG.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bJ.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bJ.aspect))||(this.size !==bh))){this.Choose(L,h,bJ,bG,bK,bL,aG);
}($5=[bh,bJ.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bL,this.share,h,bJ.aspect),(aX=$6[0]),(bM=$6[1]),(bV=$6[2]));
(this.em=bV);
let bO=this.Keep(new _12().$new(($7=this.x,$8=bG.x,$9=bG.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + aX)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bG.y,$12=bG.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bM)+ $10.gap))):$f($11 + $f($10.gap*$12))))),aX,bM,bG,bK,bJ.aspect);
if(!this.placed){(this.pos=bO);
}(this.placed=true);
let bX=((_5z(bO,this.pos).magnitude<0.029999999329447746)?bO:_5v(this.pos,bO,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bX,aX,bM,bG,bK,bJ.aspect));
return($13=new _15(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=aX),($13.h=bM),($13.ahead=bG.ahead),($13.far=bG.far),($13.much=1),$13);
}
}
Rooms(aX,bM,bG,bK,bF,bY){let $1;{let aK;const bZ=(bD)=>{{this.xs.push(_57(bD,(-bP),bP));
return;
}
};
const ca=(bD)=>{{this.ys.push(_57(bD,(-bQ),bQ));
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
for(let bS of this.xs){{for(let bT of this.ys){{let M=($1=new _15(),($1.x=bS),($1.y=bT),($1.w=aX),($1.h=bM),($1.ahead=bG.ahead),($1.far=bG.far),$1);
let bU=_6w(M,bK);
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
class _1b{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _1b();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(cc,ap,cd){{return((this.s !==0)?$f(ap + $f($f(this.s)*$f($f(cd + cc)+ this.gap))):$f(ap + $f(this.gap*cd)));
}
}
}
class _1c{
constructor(){this.ahead=new _13();this.aspect=0;this.eye=new _13();this.right=new _13();this.tall=0;this.up=new _13();}
$copy(){const o=new _1c();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(M,cc,bh){let $1,$2,$3,$4,$5;{let ce=_6b(M,this.eye);
let as_=_62(ce,this.ahead);
let ab=_62(ce,this.right);
let bB=_62(ce,this.up);
let au=$f(bh / $f($f(2*this.tall)*($1=$f(as_ - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ap=($2=new _15(),($2.w=$f(cc.x*au)),($2.h=$f(cc.y*au)),($2.ahead=as_),($2.far=$f(Math.sqrt($f($f($f(ce.x*ce.x)+ $f(ce.y*ce.y))+ $f(ce.z*ce.z))))),($2.much=1),$2);
if((as_>0.11999999731779099)){($3=[$f(ab / $f($f(as_*2)*this.tall)),$f(bB / $f($f(as_*2)*this.tall))],(ap.x=$3[0]),(ap.y=$3[1]));
}else{($4=[((ab<0)?(-9):9),_57($f(bB / $f($f(($5=Math.abs(ab),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ap.x=$4[0]),(ap.y=$4[1]));
}return ap;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(cf,cg,ch,ae,ci,bF){let $1;{($1=[cf,cg,ch,ae,ci,bF],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _1d(ab,cc){{return _57(ab,(-cc),cc);
}
}
function _1e(cj,ck,cl){{return(cj?ck:cl);
}
}
function _1f(cm,cn,e){{(cn.v=$f(cn.v + $f($f($f((-cm.v)*180)- $f(cn.v*16))*e)));
(cm.v=$f(cm.v + $f(cn.v*e)));
}
}
function _1g(M,co,y){{let bl=new _12().$new($f(M.x - co.x),$f(M.z - co.z));
let cp=$f(Math.atan2(bl.x,bl.y));
let bH=$f(bl.magnitude + 0.03999999910593033);
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let ao of _6y){{let bG=_5w(new _12().$new($f(Math.sin($f(cp + ao))),$f(Math.cos($f(cp + ao)))),((au===0)?0.44999998807907104:0.30000001192092896));
if((((_5x(bl,bG).magnitude>bH)&&y($f(M.x + $f(bG.x*0.5)),$f(M.z + $f(bG.y*0.5))))&&y($f(M.x + bG.x),$f(M.z + bG.y)))){return bG;
}}
}
}}
return null;
}
}
function _1h(M,cq,cr,co){{let Z=new _12().$new($f(co.x - M.x),$f(co.z - M.z));
let cs=Z.magnitude;
if(((((cs>2.3499999046325684)||(Math.abs($f(co.y - M.y))>1.600000023841858))||(_5u(Z,cq)<=0))||(Math.abs($f($f(Z.x*cq.y)- $f(Z.y*cq.x)))>=0.8999999761581421))){return 1;
}return _59($f($f($f(cs - 1.2000000476837158)- $f(cr*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1i(ab,bB,ac,ct){{{let bM=((((Math.imul((ab>>>0),374761393)>>>0)+(Math.imul((bB>>>0),668265263)>>>0)>>>0)+(Math.imul((ac>>>0),2147483647)>>>0)>>>0)+(Math.imul((ct>>>0),2246822519)>>>0)>>>0);
(bM=(Math.imul(((bM ^(bM>>>13))>>>0),1274126177)>>>0));
(bM=((bM ^(bM>>>16))>>>0));
(bM=(Math.imul(((bM ^(bM>>>15))>>>0),2246822519)>>>0));
(bM=((bM ^(bM>>>13))>>>0));
return $f($f(((bM&16777215)>>>0))/ 16777215);
}
}
}
function _1j(cu){{(_6z.why=cu);
(_6z.asked=(_6z.asked + 1|0));
}
}
function _1k(I){{return(I<2);
}
}
function _1l(G,H){{return((Math.abs(G)<0.10000000149011612)?0:((H>32)?(-G):G));
}
}
function _1m(aa,K,cv,M){{let cr=(cv?aa.upLaden:aa.up);
if((K<0)){(cr=$f(cr*aa.downTimesAsFast));
}return((aa.pullsAtEachRung<=0)?cr:$f(cr*$f(1 - $f(aa.pullsAtEachRung*$f(Math.cos($f($f($f(M / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1n(cw,aK,cx,cy){let $2,$3,$4;{const cz=()=>{let $1;{return $f(aK.syllable*$f(1 + $f(aK.spread*$f($f(2*cy(($1=cA,(cA=($1 + 1|0)),$1)))- 1))));
}
};
let cB=[];
let s=aK.before;
let cA=0;
{let au=0;
for(;(au<$i(aK.lead));(au=(au + 1|0))){let cC=cz();
cB.push(($2=new _g(),($2.at=s),($2.seconds=cC),($2.pitch=cx),($2.loud=$f(aK.loud*0.5)),$2));
(s=$f(s + cC));
}
}
if((aK.lead>0)){(s=$f(s + aK.leadGap));
}let cD=_1q(cw);
let cE=0;
{let cF=0;
for(;(cF<cD.length);(cF=(cF + 1|0))){let cG,cH;($3=$at(cD,cF),(cG=$3[0]),(cH=$3[1]));
let cI=0;
for(let aX of cG){{(cI=(cI + _1s(aX)|0));
}}
let M=0;
{let cJ=0;
for(;(cJ<cG.length);(cJ=(cJ + 1|0))){let cK=_1s($at(cG,cJ));
let cL=_1r($at(cG,cJ));
let cM=((cK===1)&&_1o($at(cG,cJ)));
{let au=0;
for(;(au<cK);(au=(au + 1|0)),(M=(M + 1|0))){let cC=cz();
let cN=((aK.stress==="first")?(au===0):((aK.stress==="last")?(au===(cK - 1|0)):false));
let cO=((cI - 1|0)- M|0);
let H=cx;
if((cH&&(cO<2))){(H=$f(H + $f($f(aK.question*$f((2 - cO|0)))/ 2)));
}else{if((!cH&&(cO<3))){(H=$f(H + $f($f(aK.fall*$f((3 - cO|0)))/ 3)));
}}let cP=$f($f(aK.loud*((cN||(aK.stress==="even"))?1:0.75))*((Math.imul(M,2)>=cI)?aK.second:1));
cB.push(($4=new _g(),($4.at=s),($4.seconds=cC),($4.pitch=H),($4.loud=cP),($4.stressed=cN),($4.small=cM),($4.ends=(cO===0)),($4.word=cE),($4.sentence=cF),($4.onset=$at(cL,au)[0]),($4.vowel=$at(cL,au)[1]),$4));
(s=$f(s + cC));
}
}
(cE=(cE + 1|0));
if((cJ<(cG.length - 1|0))){(s=$f(s + aK.wordGap));
if(_4h($at(cG,cJ))){(s=$f(s + aK.afterNumber));
}}
}
}
if((cF<(cD.length - 1|0))){(s=$f(s + aK.sentenceGap));
}}
}
return cB;
}
}
function _1o(cQ){{return Murmur_smallWords.has($trim($lower(cQ),[46,44,63,33,59,58,39]));
}
}
function _1p(cB){let $1;{return((cB.length===0)?0:($1=$at(cB,(cB.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1q(cR){{let aN=[];
let cw=[];
for(let cS of cR.split($char(32))){{if((cS.length===0)){continue;
}if((_1s(cS)>0)){cw.push(cS);
}let cT=$code(cS,(cS.length - 1|0));
if((((cT===46)||(cT===63))||(cT===33))){if((cw.length>0)){aN.push([cw,(cT===63)]);
}(cw=[]);
}
}
}
if((cw.length>0)){aN.push([cw,false]);
}return aN;
}
}
function _1r(cQ){{let aN=[];
for(let cU of $lower(cQ).split($char(45))){{let bO=_1s(cU);
let bl=aN.length;
let cV=32;
let q=32;
for(let am of $chars(cU)){{if(!$letter(am)){continue;
}if(("aeiouy".indexOf($char(am))<0)){(cV=am);
}else{if(("aeiouy".indexOf($char(q))<0)){if(((aN.length - bl|0)<bO)){aN.push([cV,am]);
}(cV=32);
}
}(q=am);
}
}
{while((((aN.length - bl|0)<bO))){aN.push([cV,101]);
}}
}
}
return aN;
}
}
function _1s(cQ){{let cA=0;
for(let cU of $lower(cQ).split($char(45))){{let cW=0;
let cX=0;
let cY=false;
for(let am of $chars(cU)){{if(!$letter(am)){continue;
}(cX=(cX + 1|0));
let bD=("aeiouy".indexOf($char(am))>=0);
if((bD&&!cY)){(cW=(cW + 1|0));
}(cY=bD);
}
}
if((cX===0)){continue;
}let cZ=$text($chars(cU).filter((v)=>$letter(v)));
if((((cW>1)&&cZ.endsWith("e"))&&!cZ.endsWith("le"))){(cW=(cW - 1|0));
}(cA=(cA + Math.max(1,cW)|0));
}
}
return cA;
}
}
function _1t(da){{let aa=new _d();
if(!da){return aa;
}let bf=new _0();
(aa.up=bf.ladderUp);
(aa.upLaden=bf.ladderUpLaden);
(aa.downTimesAsFast=bf.ladderDownTimesAsFast);
(aa.pullsAtEachRung=bf.ladderPullsAtEachRung);
return aa;
}
}
function _1u(h,db){{return $f($f(4*h)/ db);
}
}
function _1v(da){let $1;{let cA=new _1();
if(!da){return cA;
}let bf=new _0();
(cA.walkPace=bf.walkPace);
(cA.runTimesAsFast=bf.runTimesAsFast);
(cA.startsIn=bf.startsIn);
(cA.stopsIn=bf.stopsIn);
(cA.turnsRoundIn=bf.turnsRoundIn);
(cA.jumpSpeed=$f($f(4*bf.jumpHigh)/ bf.jumpHangs));
(cA.fallsBy=($1=bf.jumpHangs,$f($f(8*bf.jumpHigh)/ $f($1*$1))));
(cA.jumpLateBy=bf.jumpLateBy);
(cA.jumpEarlyBy=bf.jumpEarlyBy);
(cA.steersInAir=bf.steersInAir);
(cA.keepsToGround=bf.keepsToGround);
(cA.stepUp=bf.stepUp);
(cA.slidesByStepsAt=bf.slidesByStepsAt);
(cA.stepsEaseIn=bf.stepsEaseIn);
(cA.hoistsUp=bf.hoistsUp);
(cA.ropeLadderPace=bf.ropeLadderPace);
(cA.swimPace=bf.swimPace);
(cA.swimHardTimesAsFast=bf.swimHardTimesAsFast);
(cA.floatsUpBy=bf.floatsUpBy);
(cA.headAboveWater=bf.headAboveWater);
(cA.haulsOutAfter=bf.haulsOutAfter);
(cA.diveOut=bf.diveOut);
(cA.diveUp=bf.diveUp);
(cA.waterStops=bf.waterStops);
(cA.divesLookingDown=bf.divesLookingDown);
(cA.diveKeepsLook=bf.diveKeepsLook);
(cA.haulsOntoRaftIn=bf.haulsOntoRaftIn);
(cA.haulsOntoHullIn=bf.haulsOntoHullIn);
(cA.posesIn=bf.posesIn);
(cA.liesBackIn=bf.liesBackIn);
(cA.headBobs=bf.headBobs);
(cA.headBobsRound=bf.headBobsRound);
(cA.stepLong=bf.stepLong);
(cA.stepLongerByPace=bf.stepLongerByPace);
(cA.landingDips=bf.landingDips);
(cA.waterEasesIn=bf.waterEasesIn);
return cA;
}
}
function _1w(h,db){{return $f($f(8*h)/ $f(db*db));
}
}
function _1x(an,cc,dc,dd){{(an.feet.z=_57(an.feet.z,$f((-dc)*0.41999998688697815),$f(dc*0.41999998688697815)));
(an.feet.x=_57(an.feet.x,(-cc),cc));
(an.feet.y=dd);
}
}
function _1y(cA,an,de,cc,dc,cj,e){{let df=_3f(de);
let dg=$f(Math.sqrt($f($f($f(df.x*df.x)+ $f(df.y*df.y))+ $f(df.z*df.z))));
let dh=_1z(cA,cj);
if((dg<=dh)){return 0;
}(an.feet=_41(an.feet.$copy(),df,dg,dh,cA.slidesBy,cA.slidesAtMost,e));
return(_42(an.feet.$copy(),cc,dc,dg,dh,cj,cA.tippedOffFrom)?2:1);
}
}
function _1z(cA,cj){{return(cj?cA.slipsOnRaft:cA.slipsInHull);
}
}
function _20(cA,an,di,dj,cv,dk,e){{let cr=$f($f(cA.deckPace*_2x(cA,dj,cv))*dk);
if((((cA.startsIn<=0)&&(cA.stopsIn<=0))&&(cA.turnsRoundIn<=0))){return _46(an.yaw,di,$f(cr*e));
}(an.pace=_2w(cA,an.pace,_46(an.yaw,di,cr),e));
return _69(an.pace,e);
}
}
function _21(cA,an,dl,dm){{(an.diving=true);
(an.diveWet=false);
(an.rise=0);
(an.diveLook=an.pitch);
(an.diveSpeed=_3w(dl,dm,cA.diveOut,cA.diveUp));
}
}
function _22(dn){{{let ce=1;
for(;(ce<=3.009999990463257);(ce=$f(ce + 0.5))){if((dn(ce)<1.5)){return false;
}}}
return true;
}
}
function _23(cA,an,do_,e){{let dp=false;
if(!an.diveWet){(an.diveSpeed=_6a(an.diveSpeed,_69(_67(),$f(cA.fallsBy*e))));
(dp=(an.diveWet=($f(an.at.y + cA.eyesHigh)<=do_)));
}
else{(an.diveSpeed=_69(an.diveSpeed,$f(Math.exp($f((-e)*cA.waterStops)))));
}(an.at=_6a(an.at,_69(an.diveSpeed.$copy(),e)));
return dp;
}
}
function _24(cA,an,do_,dq,e){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!an.diveWet&&(dq>do_))&&(an.at.y<=dq))){(an.diving=(an.swimming=(an.inAir=false)));
(an.at.y=dq);
(an.rise=0);
(an.fly=_6e());
return 1;
}
if((an.at.y<$f($f($f(dq + 0.20000000298023224)- cA.eyesHigh)+ 0.8999999761581421))){(an.at.y=$f($f(dq + 1.100000023841858)- cA.eyesHigh));
(an.diveSpeed.y=($1=an.diveSpeed.y,(($1>0)?$1:0)));
}
let dr=$f(($2=(-an.diveSpeed.y),$3=new _12().$new(an.diveSpeed.x,an.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(an.pitch=($4=an.pitch,$5=_57(dr,_25(cA,an),80),$6=$f(160*e),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(an.swimming=true);
(an.floatAt=do_);
(an.under=($7=$f($f(do_ + cA.headAboveWater)- $f(an.at.y + cA.eyesHigh)),((0>$7)?0:$7)));
if((!an.diveWet||(($8=an.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(an.diving=false);
return 2;
}
}
function _25(cA,an){let $1,$2;{return(((cA.diveKeepsLook<=0)||an.diveWet)?(-30):($1=_57(an.diveLook,(-30),80),$2=cA.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_59($2)))));
}
}
function _26(cA,H,K){{return(((cA.divesLookingDown>0)&&K)&&(H>=cA.divesLookingDown));
}
}
function _27(cA,an){{(an.bodyYaw=an.yaw);
_2b(cA,an);
(an.pose=3);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _28(an,dl,u){dl=$copy(dl);{(dl.y=0);
(an.stagger=_6a(an.stagger,dl));
(an.staggeredAt=u);
}
}
function _29(an,u,e){{if(((u - an.staggeredAt)>1.5)){(an.stagger=_6e());
}let bG=an.stagger;
(an.stagger=_32(an.stagger,e));
return bG;
}
}
function _2a(cA,an,ds,dt,cj,do_,at,du,ch,G,e){let $1,$2,$3;{if((!du&&!ch)){(an.haul=0);
return 1;
}
let dv=((du&&ch)&&(G>0.30000001192092896));
(an.haul=($1=an.haul,(dv?$f($1 + $f(e / $f((cj?cA.haulsOntoRaftIn:cA.haulsOntoHullIn)*$f(1 + $f(0.25*at))))):($2=$f($1 - $f(e*0.6000000238418579)),((0>$2)?0:$2)))));
if((an.haul>=1)){(an.haul=0);
return 2;
}
(an.at=_3g(ds,_3i(ds,dt),do_,cA.headAboveWater,cA.eyesHigh,an.haul));
(an.swimming=true);
(an.under=0);
(an.floatAt=do_);
(an.moving=($3=an.moving,$f($3 + $f($f((dv?1:0)- $3)*_59($f(1 - $f(Math.exp($f((-e)/ 0.25)))))))));
return 0;
}
}
function _2b(cA,an){let $1;{let Z=($1=an.pitch,(($1<(-40))?$1:(-40)));
if((cA.liesBackIn>0)){(an.tilts=$f(Z - an.pitch));
}else{(an.pitch=Z);
}}
}
function _2c(an,dw){let $1;{(an.yaw=$f(an.yaw + dw.x));
if(((an.pose===3)||an.onEdge)){(an.yaw=($1=an.bodyYaw,$f($1 + _57(_5b($1,an.yaw),(-120),120))));
}else{(an.bodyYaw=an.yaw);
}(an.pitch=_57($f(an.pitch - dw.y),(-80),((an.pose===3)?40:85)));
}
}
function _2d(cA,an,ae,dx,az,e){let $1,$2;{let dy=$f(1 - $f(Math.exp($f((-e)/ cA.posesIn))));
(an.restLowered=$f(ae - _36(an.pose,dx,ae)));
(an.lowered=($1=an.lowered,$f($1 + $f($f($f(an.restLowered + az)- $1)*_59(dy)))));
(an.backBy=($2=an.backBy,$f($2 + $f($f(((an.pose===3)?0.36000001430511475:0)- $2)*_59(dy)))));
if(((an.tilts===0)||(cA.liesBackIn<=0))){return;
}let bG=((Math.abs(an.tilts)<0.05000000074505806)?an.tilts:$f(an.tilts*$f(1 - $f(Math.exp($f((-e)/ cA.liesBackIn))))));
(an.pitch=$f(an.pitch + bG));
(an.tilts=$f(an.tilts - bG));
}
}
function _2e(cA,an,J){{if((!J||(an.pose===0))){return J;
}let aQ=(an.pose>=2);
_2g(cA,an);
return !aQ;
}
}
function _2f(cA,an,dz,v,w,x,y,z,dA,dB){let $1;{let A=((an.pose===3)||((v&&(an.pose===2))&&dB()));
let bX=($1=_38(an.pose,v,w,x,y,z,A),(dz.Down?3:$1));
if((bX===an.pose)){return false;
}if(((bX===2)&&!(an.pose>=2))){(an.bodyYaw=an.yaw);
(an.onEdge=dA());
}
if((bX===3)){_2b(cA,an);
}if((bX>=2)){(an.pose=bX);
}else{_2g(cA,an);
}(an.pose=bX);
return true;
}
}
function _2g(cA,an){let $1;{if(((cA.liesBackIn>0)&&(an.pose===3))){(an.tilts=($1=$f((-5)- an.pitch),((0>$1)?0:$1)));
}(an.pose=0);
(an.onEdge=false);
(an.restingAt=(-1));
}
}
function _2h(cA,an,dC,af,dD,dE){{(an.bodyYaw=(an.yaw=dC));
(an.pose=af);
(an.onEdge=dD);
(an.restingAt=dE);
if((af===3)){_2b(cA,an);
}}
}
function _2i(an,do_,e){{(an.floatAt=do_);
(an.under=0);
(an.breath=_59($f(an.breath + $f(e / 3))));
}
}
function _2j(cA,an,dF,e){{if((cA.waterEasesIn>0)){if(dF){(an.eyesOff=$f(an.eyesOff + $f(an.eyeWas - an.at.y)));
}(an.eyesOff=$f(an.eyesOff*$f(Math.exp($f((-e)/ cA.waterEasesIn)))));
}
(an.eyeWas=an.at.y);
}
}
function _2k(cA,an,do_,dq,dG,e){let $1,$2,$3;{let b=an.swimming;
let dH=(an.at.y>($1=$f(dq + 0.029999999329447746),$2=$f($f(do_ + cA.headAboveWater)- cA.eyesHigh),(($1>$2)?$1:$2)));
(an.settledWater=(dG?do_:($3=an.settledWater,$f($3 + $f($f(do_ - $3)*_59($f(1 - $f(Math.exp($f((-e)/ cA.waterSettlesIn))))))))));
(an.swimming=(_3v($f(do_ - dq),$f(an.settledWater - dq),b,cA.eyesHigh,cA.swimsFromDeep,cA.swimMargin)&&(b||!dH)));
let dI=((an.swimming&&!b)&&an.inAir);
if(dI){(an.under=_57($f((-an.rise)*0.11999999731779099),0,1));
(an.floatAt=do_);
}
if(an.swimming){(an.inAir=false);
}return((an.swimming===b)?0:(dI?2:(b?3:1)));
}
}
function _2l(an,dJ){{if((dJ<0.4000000059604645)){(an.under=$f(an.under + $f(0.4000000059604645 - dJ)));
}}
}
function _2m(cA,an,ay,H,G,e){{(an.breath=_59($f(an.breath +((an.under>0.05000000074505806)?$f((-e)/ cA.breathLasts):$f(e / 3)))));
if((an.under>0)){(an.at=_6b(an.at,_3e(ay,H,G)));
}(an.at.y=$f($f($f(an.floatAt + cA.headAboveWater)- an.under)- cA.eyesHigh));
(an.stroke=$f(an.stroke + $f($f(((an.under>0)?0.5:0.3499999940395355)*$f(1 - an.moving))*e)));
}
}
function _2n(cA,an,H,G,do_,dK,dL,dM,e){let $1,$2,$3,$4,$5,$6;{(an.floatAt=($1=an.floatAt,$2=$f($1 + $f($f(do_ - $1)*_59($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_59(cA.swimCalm)))))))))),($3=$f($f(do_ - cA.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let de=_44(H,G,cA.swimPace,an.under,an.breath,dL,cA.floatsUpBy,cA.swimsDownAgainst);
let aY=($4=cA.divesDeepest,$6=($5=$f(dK - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(an.under=_57($f(an.under + $f(de*e)),0,aY));
if((dM>=0)){(an.under=_57(dM,0,aY));
(an.breath=1);
}
return $f($f(an.floatAt + cA.headAboveWater)- an.under);
}
}
function _2o(cA,an){{if((cA.stepLong>0)){return $f($f($f(cA.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*an.footfall)))));
}let dN=$f(an.stroke*2.5999999046325684);
let dO=$f(cA.headBobs*Math.abs($f(Math.sin(dN))));
return((cA.headBobsRound<=0)?dO:$f(dO + $f($f($f($f($f(cA.headBobs*an.moving)*0.5)*$f(1 - $f(Math.cos($f(2*dN)))))- dO)*_59(cA.headBobsRound))));
}
}
function _2p(cA,an){{return((cA.landingDips>0)?$f(_2o(cA,an)+ _57(an.dip,(-0.3499999940395355),0.10000000149011612)):_2o(cA,an));
}
}
function _2q(cA,an,dq,J,dK,e){let $1,$2,$3,$4;{let dP=((an.at.y<=$f(dq + 0.029999999329447746))||((!an.inAir&&(an.rise<=0))&&(an.at.y<=$f(dq + cA.keepsToGround))));
let br=_2u(cA,an,dP,J,dK,e);
if(br){(an.rise=cA.jumpSpeed);
}else{if(((dP&&(cA.keepsToGround>0))&&(an.at.y>dq))){(an.at.y=dq);
}}if((!dP||(an.rise>0))){(an.rise=($1=$f(an.rise - $f(cA.fallsBy*e)),$2=(-cA.fallsAtMost),(($1>$2)?$1:$2)));
(an.at.y=$f(an.at.y + $f(an.rise*e)));
}
if((an.at.y<=dq)){if(an.inAir){_2t(cA,an,(-an.rise));
}(an.at.y=dq);
(an.rise=0);
}
(an.inAir=(an.at.y>$f(dq + 0.029999999329447746)));
(an.jumpTop=($3=an.jumpTop,$4=an.at.y,(($3>$4)?$3:$4)));
return br;
}
}
function _2r(cA,an,e){{if((cA.landingDips>0)){_1f($lends(an,'dip',true),$lends(an,'dipSpeed',true),e);
}}
}
function _2s(cA,an,ay,bX,dq,dQ,dR,di,e){{if((!dR&&_3m(an.swimming,an.inAir,dq,dQ,ay,an.at.y,cA.scrambleUp))){(an.at=bX.$copy());
}else{(dQ=dq);
}_2v(cA,an,ay,di,e);
return dQ;
}
}
function _2t(cA,an,dS){{(an.dipSpeed=$f(an.dipSpeed - $f(_57(dS,0,9)*cA.landingDips)));
}
}
function _2u(cA,an,dP,cH,dK,e){{(an.askedJump=(cH?0:$f(an.askedJump + e)));
(an.offGround=(dP?0:$f(an.offGround + e)));
if(dP){(an.leapt=false);
}let dT=(dP||(((cA.jumpLateBy>0)&&!an.leapt)&&(an.offGround<=cA.jumpLateBy)));
let dU=(cH||((cA.jumpEarlyBy>0)&&(an.askedJump<=cA.jumpEarlyBy)));
if(((!dT||!dU)||(dK>=0.5))){return false;
}(an.leapt=true);
(an.askedJump=1000);
(an.jumpedFrom=an.at.$copy());
(an.jumpTop=an.at.y);
return true;
}
}
function _2v(cA,an,ay,di,e){let $1;{if((((cA.stepLong>0)&&(e>0))&&!an.inAir)){(an.footfall=($1=$f(an.footfall + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))/ $f(cA.stepLong + $f($f(cA.stepLongerByPace*$f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z)))))/ e)))),_57($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(an.stroke=_3n(an.stroke,ay,an.swimming));
(an.moving=_3z(an.moving,di,e));
}
}
function _2w(cA,cr,bu,e){let $1,$2,$3,$4;{let u=$f(Math.sqrt($f($f($f(cr.x*cr.x)+ $f(cr.y*cr.y))+ $f(cr.z*cr.z))));
let dV=$f(Math.sqrt($f($f($f(bu.x*bu.x)+ $f(bu.y*bu.y))+ $f(bu.z*bu.z))));
let dW=((dV<$f(u*0.5))?cA.stopsIn:((u<0.009999999776482582)?cA.startsIn:($1=cA.startsIn,$2=cA.turnsRoundIn,$4=$f($f(1 - $f(_62(cr,bu)/($3=$f(u*dV),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_59($4))))));
if((dW<=0)){return bu;
}return _65(cr,bu,$f($f($f(cA.walkPace*cA.runTimesAsFast)/ dW)*e));
}
}
function _2x(cA,dj,cv){{return(dj?$f(cA.runTimesAsFast*(cv?cA.runLadenShare:1)):1);
}
}
function _2y(cA,an,dX,e){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let dY=($1=an.swimming,$2=dX.hauls,$3=cA.swimPace,$4=dX.strokesHard,$5=cA.swimHardTimesAsFast,$6=dX.wearySlows,$7=dX.weary,$8=cA.walkPace,$9=_2x(cA,dX.runs,dX.laden),$10=dX.going,$11=dX.crouches,$12=cA.wadePace,$13=dX.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_59(((0.15000000596046448 !==1.100000023841858)?_59($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let bu=_69(dX.heading,dY);
if(!an.inAir){(an.pace=_2w(cA,an.pace,bu,e));
(an.fly=_6a(an.pace,dX.pushed));
}
else{if(((cA.steersInAir>0)&&(($15=dX.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(an.fly=_65(an.fly,bu,$f(cA.steersInAir*e)));
}(an.pace=an.fly);
}
return _69(an.fly,e);
}
}
function _2z(O,P,Q,R,U,X){{if((((O<=0)||(P<O))||(R>0))){return 1;
}return((Q>=O)?(Number.isNaN(U)?30:_57(U,4,60)):X);
}
}
function _30(cH){{return(Number.isNaN(cH)?30:_57(cH,4,60));
}
}
function _31(ab){{(ab=_59(ab));
return $f($f(ab*ab)*$f(3 - $f(2*ab)));
}
}
function _32(dZ,e){{let du=_69(dZ,$f(Math.exp($f((-e)/ 0.30000001192092896))));
return(($f($f($f(du.x*du.x)+ $f(du.y*du.y))+ $f(du.z*du.z))<9.999999974752427E-07)?_6e():du);
}
}
function _33(aa){{return((aa===3)?0.36000001430511475:0);
}
}
function _34(ea,n){{return(Math.abs($f(n - ea))<0.3499999940395355);
}
}
function _35(eb,ec,ea){{(ea.v=0);
{let ce=0.05000000074505806;
for(;(ce<=0.8001000285148621);(ce=$f(ce + 0.05000000074505806))){let bM=ec(ce);
if(($f(eb - bM)>0.4000000059604645)){(ea.v=$f(ce - 0.11999999731779099));
return true;
}
if((Math.abs($f(bM - eb))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _36(aa,dx,ae){let $1;{return($1=aa,$1===1?(dx?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ae:$throw('SwitchExpressionException'));
}
}
function _37(ed,ee){{return $f(ee + _57(_5b(ee,ed),(-120),120));
}
}
function _38(u,v,w,x,y,z,A){{if(!y){return 0;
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
function _39(aa){{return((aa===1)?0.5:1);
}
}
function _3a(aa){{return(aa>=2);
}
}
function _3b(aB){{return $dl(Math.floor((aB*60)));
}
}
function _3c(cj,ef,eg,at){{return $f((cj?ef:eg)*$f(1 + $f(0.25*at)));
}
}
function _3d(eh,dv,e,ei){let $1;{return(dv?$f(eh + $f(e / ei)):($1=$f(eh - $f(e*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _3e(ay,H,ej){{return _69(_69(ay,$f(1 - $f(Math.cos($f(H*0.01745329238474369))))),_59(ej));
}
}
function _3f(bD){{return new _13().$new_Single_Single_Single(bD.x,0,bD.z);
}
}
function _3g(ds,dm,do_,ek,el,eh){let $1,$2;{let cf=$f(($1=$f(do_ + ek),$2=$f(ds.y - 0.25),(($1>$2)?$1:$2))+ $f(eh*0.75));
return _6a(new _13().$new_Single_Single_Single(ds.x,$f(cf - el),ds.z),_69(dm,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_59(eh)))));
}
}
function _3h(em,en,e){{return $f(em + $f($f(en - em)*_59($f(1 - $f(Math.exp($f((-e)/ 0.25)))))));
}
}
function _3i(ds,dt){{let dm=_6b(ds,dt);
(dm.y=0);
return(($f($f($f(dm.x*dm.x)+ $f(dm.y*dm.y))+ $f(dm.z*dm.z))>9.999999747378752E-05)?dm.normalized:_68());
}
}
function _3j(H,eo,ep){{return _57($f(H - eo),(-80),(ep?40:85));
}
}
function _3k(eq){{return $f(0.4000000059604645 - eq);
}
}
function _3l(u,er){{return((u - er)>1.5);
}
}
function _3m(es,bq,dq,dQ,ay,bB,et){let $1;{return((es||($f(dQ - dq)<($1=$f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((bB>=$f(dQ - et))&&bq));
}
}
function _3n(eu,ay,es){{return $f(eu + $f($f(Math.sqrt($f($f($f(ay.x*ay.x)+ $f(ay.y*ay.y))+ $f(ay.z*ay.z))))*(es?0.8999999761581421:0.75)));
}
}
function _3o(ev,ek,ew,el){{return $f($f($f(ev + ek)- ew)- el);
}
}
function _3p(bp){{return _57($f((-bp)*0.11999999731779099),0,1);
}
}
function _3q(ex,eu){{return $f($f(0.03500000014901161*$f(Math.sin($f(eu*2.200000047683716))))*(ex?0.30000001192092896:1));
}
}
function _3r(es,ey,ez,eA,eB,eC,eD,eE,eF,dr,cr,eG,dK){let $1;{return $f(ey*(es?$f($f(ez*(eA?eB:1))*$f(1 - $f(eC*eD))):($1=$f($f($f(eE*eF)*dr)*cr),$f($1 + $f($f(eG - $1)*_59(((0.15000000596046448 !==1.100000023841858)?_59($f($f(dK - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _3s(bB,dq,do_,ek,el){let $1,$2;{return(bB>($1=$f(dq + 0.029999999329447746),$2=$f($f(do_ + ek)- el),(($1>$2)?$1:$2)));
}
}
function _3t(ac,dc){{return _57(ac,$f((-dc)*0.41999998688697815),$f(dc*0.41999998688697815));
}
}
function _3u(eH,ew,e,eI){{return _59($f(eH +((ew>0.05000000074505806)?$f((-e)/ eI):$f(e / 3))));
}
}
function _3v(dK,eJ,es,el,eK,eL){{if((dK>$f(el + eL))){return true;
}return(eJ>$f(eK +(es?(-eL):eL)));
}
}
function _3w(dl,dm,eM,eN){{return _6a(_6a(new _13().$new_Single_Single_Single(dl.x,0,dl.z),_69(dm.normalized,eM)),_69(_6d(),eN));
}
}
function _3x(bp,e,bG,aY){let $1,$2;{return($1=$f(bp - $f(bG*e)),$2=(-aY),(($1>$2)?$1:$2));
}
}
function _3y(ev,do_,e,eO,ek){let $1;{(ev=$f(ev + $f($f(do_ - ev)*_59($f(1 - $f(Math.exp($f((-e)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_59(eO)))))))))));
return($1=$f($f(do_ - ek)+ 0.05000000074505806),((ev>$1)?ev:$1));
}
}
function _3z(em,di,e){let $1,$2;{return($1=_59(di.magnitude),$2=$f(1 - $f(Math.exp($f((-e)/ 0.25)))),$f(em + $f($f($1 - em)*_59($2))));
}
}
function _40(dG,eP,do_,e,eQ){{return(dG?do_:$f(eP + $f($f(do_ - eP)*_59($f(1 - $f(Math.exp($f((-e)/ eQ))))))));
}
}
function _41(d,df,dg,dh,bG,aY,e){let $1;{return _6a(d,_69(_6c(df,dg),$f(($1=$f($f(dg - dh)*bG),(($1<aY)?$1:aY))*e)));
}
}
function _42(d,cc,dc,dg,dh,cj,eR){let $1;{let r=((Math.abs(d.x)>cc)||(Math.abs(d.z)>$f(dc*0.41999998688697815)));
return(r&&(dg>($1=$f(dh +(cj?0:0.14000000059604645)),(($1>eR)?$1:eR))));
}
}
function _43(ew,em,e){{return $f($f(((ew>0)?0.5:0.3499999940395355)*$f(1 - em))*e);
}
}
function _44(H,G,ez,ew,eH,dL,eS,eT){{let de=$f($f($f(Math.sin($f(H*0.01745329238474369)))*G)*ez);
if(((ew<=0)&&(H<25))){(de=0);
}if((eH<=0)){(de=(-1.600000023841858));
}else{if((ew>0)){(de=$f(de -((de>0)?eT:eS)));
}}if(dL){(de=1.2000000476837158);
}return de;
}
}
function _45(eU,dK){let $1,$2;{return($2=($1=$f(dK - 0.699999988079071),((0>$1)?0:$1)),((eU<$2)?eU:$2));
}
}
function _46(ed,di,dY){{return _69(_5t(_5s(0,ed,0),new _13().$new_Single_Single_Single(di.x,0,di.y)),dY);
}
}
function _47(aI,aC){{for(let aK of aI){{if((aK.id===aC)){return aK.asks;
}}}
return false;
}
}
function _48(aI,aC){{for(let aK of aI){{if((aK.id===aC)){return true;
}}}
return false;
}
}
function _49(eV){{return $f(4 + $f($f(8 - 4)*_59($f($f(eV - 15)/ 15))));
}
}
function _4a(eW){{return((eW&8)!==0);
}
}
function _4b(eX,aJ,eY,eZ){{return(((eX|(aJ?8:0))|(eY?16:0))|(eZ?32:0));
}
}
function _4c(eW){{return((eW&32)!==0);
}
}
function _4d(eW){{return((eW&16)!==0);
}
}
function _4e(M,ay,fa,fb,fc,be){let $1,$2;{let bl=new _12().$new($f(M.x - fa.x),$f(M.z - fa.z));
let bG=new _12().$new(ay.x,ay.z);
let b=bl.magnitude;
let f=bG.sqrMagnitude;
if((((fb<=0)||(f<1.000000013351432E-10))||(_5u(bl,bG)>=0))){return ay;
}let ag=_59($f((-_5u(bl,bG))/ f));
let bH=_5x(bl,_5w(bG,ag)).magnitude;
let fd=($1=$f(b + fc),((fb<$1)?fb:$1));
if((bH>=$f(fd - 9.999999747378752E-06))){return ay;
}(be.met=true);
let cp=((b>9.999999747378752E-05)?_60(bl,b):_5y(bG.normalized));
let g=new _12().$new(cp.y,(-cp.x));
let cr=bG.magnitude;
let fe=_5u(bG,g);
if(((be.side===0)||(!be.turned&&(Math.abs(fe)>$f(0.30000001192092896*cr))))){(be.side=((fe<0)?(-1):1));
}if(($f(fe*$f(be.side))<$f(0.800000011920929*cr))){(fe=$f($f(0.800000011920929*cr)*$f(be.side)));
}let Z=_5x(bl,_5w(g,fe));
if((Z.magnitude<fd)){(Z=_5w(Z.normalized,fd));
}let ff=_5z(Z,bl);
let aY=($2=((b<fb)?fc:0),((cr>$2)?cr:$2));
if((ff.magnitude>aY)){(ff=_5w(ff.normalized,aY));
}return new _13().$new_Single_Single_Single(ff.x,ay.y,ff.y);
}
}
function _4f(fg){{return $f(0.46000000834465027*_59($f(2 - fg)));
}
}
function _4g(ae,fg){let $1,$2,$3,$4;{let ar=$f(Math.sqrt(($1=$f(0.5625 - $f(ae*ae)),((0>$1)?0:$1))));
let fh=$f(0.5600000023841858*($2=$f(ar / 0.75),((1<$2)?1:$2)));
return((fg<=1)?($3=$f($f(ar + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(fh - $3)*_59(fg)))):$f(fh*($4=$f(2 - fg),((0>$4)?0:$4))));
}
}
function _4h(cQ){{let aX=$lower($trim(cQ,[46,44,63,33,59,58]));
for(let cU of aX.split($char(45))){{if(((cU.length>0)&&((((_72.indexOf(cU)>0)||(_73.indexOf(cU)>1))||(cU==="hundred"))||(cU==="thousand")))){return true;
}}}
return false;
}
}
function _4i(fi,M){{if((M<=$at($at(fi,0),0))){return $at($at(fi,0),1);
}{let aD=1;
for(;(aD<fi.length);(aD=(aD + 1|0))){let ao=$at(fi,(aD - 1|0));
let ap=$at(fi,aD);
if((M<$at(ap,0))){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*(M - $at(ao,0)))/($at(ap,0)- $at(ao,0))));
}}
}
return $at($at(fi,(fi.length - 1|0)),1);
}
}
function _4j(an,u){let $1;{let ao;let dy=(an.over?u.over:1);
if((an.air==null)){return dy;
}let fj=(($1=u.air,($1 !=null&&((ao=$1),true)))?ao:0.5);
return(dy*Math.max(0,Math.min(1,((fj - $at(an.air,0))/($at(an.air,1)- $at(an.air,0))))));
}
}
function _4k(fk,fl){let $1,$2,$3;{let bt=(-1);
let ew=0;
{let aD=0;
for(;(aD<fk.canopies.length);(aD=(aD + 1|0))){let am=$at(fk.canopies,aD);
if(($at(am,1)<($at(fl,1)+ 1))){continue;
}let dy=Math.max(0,Math.min(1,((1.25 -(($1=($at(am,0)- $at(fl,0)),$2=($at(am,2)- $at(fl,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(am,3)))/ 0.65)));
if((dy>ew)){($3=[aD,dy],(bt=$3[0]),(ew=$3[1]));
}}
}
return [bt,ew];
}
}
function _4l(bD){{return Math.max(0,Math.min(1,bD));
}
}
function _4m(be,ao,ap,fm,fn){let $1;{let aa=be.Inside(ao);
let bg=be.Inside(ap);
($1=[0,1],(fm.v=$1[0]),(fn.v=$1[1]));
{let aD=0;
for(;(aD<3);(aD=(aD + 1|0))){let fo=((aD===1)?(-0.3):(-$at(be.size,aD)));
let fp=$at(be.size,aD);
let ce=($at(bg,aD)- $at(aa,aD));
if((Math.abs(ce)<1E-06)){if((($at(aa,aD)<fo)||($at(aa,aD)>fp))){return false;
}continue;
}
let an=((fo - $at(aa,aD))/ ce);
let s=((fp - $at(aa,aD))/ ce);
(fm.v=Math.max(fm.v,Math.min(an,s)));
(fn.v=Math.min(fn.v,Math.max(an,s)));
}
}
return(fm.v<fn.v);
}
}
function _4n(fq){{return(16000*Math.pow(0.02812499925494194,fq));
}
}
function _4o(be,aa){{let bt=9;
for(let ce of be.doors){{(bt=Math.min(bt,_4r(ce,aa)));
}}
return bt;
}
}
function _4p(fk,fl,M){let $1,$2,$3;{let fr=0;
for(let be of fk.rooms){{let fm,fn;if(!($3=_4m(be,fl,M,($1={v:null}),($2={v:null})),(fm=$1.v),(fn=$2.v),$3)){continue;
}for(let s of [fm,fn]){{if(((s<=0)||(s>=1))){continue;
}let fs=_4o(be,[($at(fl,0)+(($at(M,0)- $at(fl,0))*s)),($at(fl,1)+(($at(M,1)- $at(fl,1))*s)),($at(fl,2)+(($at(M,2)- $at(fl,2))*s))]);
if(be.Holds(fl)){(fs=Math.min(fs,_4o(be,fl)));
}(fr=(fr +(0.35 +(0.65*Math.max(0,Math.min(1,((fs - 0.8)/ 2.6)))))));
}
}
if(((fr*0.75)>=1)){return 1;
}}
}
return(fr*0.75);
}
}
function _4q(bR,cs,ce,dg){{if((ce>=cs)){return 0;
}let dD=Math.max(0,Math.min(1,((ce -(cs*0.6))/(cs*0.4))));
return(((ce<=bR)?1:Math.pow((bR / ce),dg))*(1 -((dD*dD)*(3 -(2*dD)))));
}
}
function _4r(ao,ap){{return Math.sqrt((((($at(ao,0)- $at(ap,0))*($at(ao,0)- $at(ap,0)))+(($at(ao,1)- $at(ap,1))*($at(ao,1)- $at(ap,1))))+(($at(ao,2)- $at(ap,2))*($at(ao,2)- $at(ap,2)))));
}
}
function _4s(ab,ac){{return Math.sqrt(((ab*ab)+(ac*ac)));
}
}
function _4t(fq){{return Math.pow(10,(((-12)*fq)/ 20));
}
}
function _4u(ft,fk,fl,u){let $10,$11,$12,$13,$14;{let fu,ew;const fv=(aD,fx,fy,dy)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let an=$at(ft.sounds,aD);
let fb=(an.place==="round");
let fw=(fb||(an.place==="canopy"));
let M=(fb?_4z(ft,an,BigInt((Math.imul(aD,97)+ fx|0)),fy,fl,u):_4y(ft,an,fx,(fy??new _y()),fl,fu,fk));
if((M==null)){return;
}let cP=(((((an.level*dy)*((($1=fy)==null?null:$1.loud)??1))*(fw?(fb?1:ew):_4q(an.near,an.far,_4r(M,fl),an.steep)))*(an.wind?($2=u.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_4j(an,u));
if((cP<0.004)){return;
}let fq=(fw?(fz?0.75:0):_4p(fk,fl,M));
let fA=(((!fz&&(fu>=0))&&!fw)&&(($3=($at(M,0)- $at($at(fk.canopies,fu),0)),$4=($at(M,2)- $at($at(fk.canopies,fu),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(fk.canopies,fu),3)));
(cP=(cP*(Math.pow(10,(((-12)*fq)/ 20))*(fA?(1 +(0.25*ew)):1))));
if((cP<0.004)){return;
}let fB=(fw?0:(fz?0.12:(0.06 +((fA?0.3:0.1)*ew))));
aN.push(($5=new _z(),($5.sound=aD),($5.spot=fx),($5.k=((($6=fy)==null?null:$6.k)??0n)),($5.stroke=(fy !=null)),($5.clip=an.clip),($5.at=M),($5.loud=cP),($5.dull=fq),($5.wet=fB),($5.start=((($7=fy)==null?null:$7.start)??0)),($5.pitch=((($8=fy)==null?null:$8.pitch)??1)),($5.take=((($9=fy)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_4k(fk,fl),(fu=$10[0]),(ew=$10[1]));
let fz=$any(fk.rooms,((be)=>{{return be.Holds(fl);
}
}));
let aN=[];
{let aD=0;
for(;(aD<ft.sounds.length);(aD=(aD + 1|0))){let an=$at(ft.sounds,aD);
if((an.walks !=null)){continue;
}let fC=ft.clips.get(an.clip);
if(!Number.isNaN(an.when)){let bv;let fD=(($11=u.evening,($11 !=null&&((bv=$11),true)))?(bv - an.when):(-Infinity));
if(((fD>(-0.25))&&(fD<$at($at(fC.takes,0),1)))){fv(aD,0,($12=new _y(),($12.k=BigInt(u.jumps)),($12.start=(u.clock - fD)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let fE=((an.high !=null)?_4i(an.high,$at(fl,1)):1);
if((fE<=0)){continue;
}{let fx=0;
for(;(fx<((($13=an.at)==null?null:$13.length)??((($14=an.paths)==null?null:$14.length)??1)));(fx=(fx + 1|0))){if((fC.takes==null)){fv(aD,fx,null,((_50(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*fE));
continue;
}
let fF=($most($list(fC.takes),((s)=>{{return $at(s,1);
}
}))*1.3);
for(let au of _51(ft,aD,fx,(u.clock - fF),(u.clock + 0.25),u,fE)){{if(((au.start +($at($at(fC.takes,au.take),1)/ au.pitch))>u.clock)){fv(aD,fx,au,1);
}}}
}
}
}
}
return $list($part($then($order(aN,((bD)=>{{return bD.loud;
}
}),-1),((bD)=>{{return bD.Key;
}
}),1),0,12)).slice().map($copy);
}
}
function _4v(aq,ao,ap,ct){{{let bM=(((((((Math.imul((aq>>>0),374761393)>>>0)^(Math.imul((ao>>>0),668265263)>>>0))>>>0)^(Math.imul((ap>>>0),1274126177)>>>0))>>>0)^(Math.imul((ct>>>0),1103515245)>>>0))>>>0);
(bM=(Math.imul(((bM ^(bM>>>15))>>>0),2246822519)>>>0));
(bM=(Math.imul(((bM ^(bM>>>13))>>>0),3266489917)>>>0));
return(((bM ^(bM>>>16))>>>0)/ 4294967296);
}
}
}
function _4w(L,aa){let $1;{let bt=$at(L,0);
let bH=Infinity;
{let aD=1;
for(;(aD<L.length);(aD=(aD + 1|0))){let ao=$at(L,(aD - 1|0));
let ap=$at(L,aD);
let ab=($at(ap,0)- $at(ao,0));
let bB=($at(ap,1)- $at(ao,1));
let ac=($at(ap,2)- $at(ao,2));
let fG=((ab*ab)+(ac*ac));
let s=Math.max(0,Math.min(1,(((($at(aa,0)- $at(ao,0))*ab)+(($at(aa,2)- $at(ao,2))*ac))/((fG===0)?1:fG))));
let bg=[($at(ao,0)+(ab*s)),($at(ao,1)+(bB*s)),($at(ao,2)+(ac*s))];
let fH=_4r(bg,aa);
if((fH<bH)){($1=[bg,fH],(bt=$1[0]),(bH=$1[1]));
}}
}
return bt;
}
}
function _4x(L,aa){{return _4r(_4w(L,aa),aa);
}
}
function _4y(ft,an,fx,eu,fl,fu,fk){{if((an.at !=null)){return $at(an.at,fx);
}if((an.line !=null)){return _4w(an.line,fl);
}if((an.paths !=null)){let ao=$at($at(an.paths,fx),0);
let ap=$at($at(an.paths,fx),1);
return [($at(ao,0)+(($at(ap,0)- $at(ao,0))*eu.along)),($at(ao,1)+(($at(ap,1)- $at(ao,1))*eu.along)),($at(ao,2)+(($at(ap,2)- $at(ao,2))*eu.along))];
}
if((fu<0)){return null;
}let am=$at(fk.canopies,fu);
if((an.place !=="rim")){return [($at(am,0)+(($at(fl,0)- $at(am,0))*0.6)),$at(am,1),($at(am,2)+(($at(fl,2)- $at(am,2))*0.6))];
}let cq=(Math.atan2(($at(fl,2)- $at(am,2)),($at(fl,0)- $at(am,0)))+(2.4*(_52(ft.seed,BigInt(fu),eu.k,9)- 0.5)));
return [($at(am,0)+(Math.cos(cq)*$at(am,3))),($at(fl,1)- 1.4),($at(am,2)+(Math.sin(cq)*$at(am,3)))];
}
}
function _4z(ft,an,bW,fy,fl,u){let $1;{let au;if(((an.scattered>0)&&($1=fy,($1 !=null&&((au=$1),true))))){let cq=(6.283185307179586*_52(ft.seed,bW,au.k,9));
let fH=(an.scattered*(1 +(1.5*_52(ft.seed,bW,au.k,11))));
return [($at(fl,0)+(Math.sin(cq)*fH)),($at(fl,1)+(fH*((0.9*_52(ft.seed,bW,au.k,12))- 0.35))),($at(fl,2)+(Math.cos(cq)*fH))];
}
return(((an.air==null)||(u.from==null))?fl:[($at(fl,0)+($at(u.from,0)*2)),($at(fl,1)+($at(u.from,1)*2)),($at(fl,2)+($at(u.from,2)*2))]);
}
}
function _50(fI,fJ){{if((fI==null)){return 1;
}let bM=(((fJ % 24)+ 24)% 24);
{let aD=0;
for(;(aD<fI.length);(aD=(aD + 1|0))){let ao=$at(fI,aD);
let ap=$at(fI,$rem((aD + 1|0),fI.length));
let fF=((($at(ap,0)- $at(ao,0))+ 24)% 24);
let bv=(((bM - $at(ao,0))+ 24)% 24);
if((fF===0)){(fF=24);
}if((bv<=fF)){return($at(ao,1)+((($at(ap,1)- $at(ao,1))*bv)/ fF));
}}
}
return 0;
}
}
function _51(ft,aD,fx,bl,Z,u,fE){let $1,$2;{let an=$at(ft.sounds,aD);
let fK=[];
let bW=BigInt((Math.imul(aD,97)+ fx|0));
let fL=(($1=an.paths)==null?null:$at($1,fx));
let as_=((fL !=null)?(_4r($at(fL,0),$at(fL,1))/ an.pace):((an.bout !=null)?$at(an.bout,0):0));
let fb=((as_>0)?(as_ +((an.rests>=0)?an.rests:$at(an.bout,1))):0);
let dy=(((_50(an.hours,u.hour)*((an.wet !=null)?($at(an.wet,0)+(($at(an.wet,1)- $at(an.wet,0))*u.wet)):1))*(an.stirred?u.stirred:1))*fE);
let cc=(ft.clips.get(an.clip).takes.length>>1);
let fM=((an.pitch !=null)?$at(an.pitch,0):0.95);
let h=((an.pitch !=null)?$at(an.pitch,1):1.06);
{let au=$l($dl(Math.floor((bl / an.every)))- 1n);
for(;((Number(au)*an.every)<=Z);(au=$l(au + 1n))){let fN=((Number(au)+(an.loose*_52(ft.seed,bW,au,1)))*an.every);
if(((fN<bl)||(fN>Z))){continue;
}let f=0;
let fO=_52(ft.seed,bW,au,2);
if((fb>0)){let fP=(fN +(fb*_52(ft.seed,bW,0n,3)));
let fQ=$dl(Math.floor((fP / fb)));
(f=((fP -(Number(fQ)*fb))/ as_));
if((f>1)){continue;
}if((_52(ft.seed,bW,fQ,4)<0.5)){(f=(1 - f));
}(fO=_52(ft.seed,bW,fQ,5));
}
if((fO>=dy)){continue;
}fK.push(($2=new _y(),($2.spot=fx),($2.k=au),($2.start=fN),($2.along=f),($2.take=((cc>0)?(Math.imul(Number(BigInt.asIntN(32,(au&1n))),cc)+ $i(Math.floor((_52(ft.seed,bW,au,6)*cc)))|0):0)),($2.pitch=(fM +((h - fM)*_52(ft.seed,bW,au,7)))),($2.loud=(0.72 +(0.28*_52(ft.seed,bW,au,8)))),$2));
}
}
return fK;
}
}
function _52(aq,ao,ap,ct){{return _4v(aq,Number(BigInt.asIntN(32,ao)),Number(BigInt.asIntN(32,ap)),ct);
}
}
function _53(aB){{return((0.62 +(0.24*Math.sin(((aB*0.19)+(1.7*Math.sin((aB*0.037)))))))+(0.14*Math.sin(((aB*0.43)+ 2))));
}
}
function _54(bf){{return Math.abs(bf);
}
}
function _55(bB,ab){{return $f(Math.atan2(bB,ab));
}
}
function _56(bf){{return $f(Math.ceil(bf));
}
}
function _57(fR,fS,fT){{if((fR<fS)){(fR=fS);
}else{if((fR>fT)){(fR=fT);
}}return fR;
}
}
function _58(fR,fS,fT){{if((fR<fS)){(fR=fS);
}else{if((fR>fT)){(fR=fT);
}}return fR;
}
}
function _59(fR){{if((fR<0)){return 0;
}if((fR>1)){return 1;
}return fR;
}
}
function _5a(bf){{return $f(Math.cos(bf));
}
}
function _5b(fU,fV){let $1;{let fW=($1=$f(fV - fU),_57($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((fW>180)){(fW=$f(fW - 360));
}return fW;
}
}
function _5c(fX){{return $f(Math.exp(fX));
}
}
function _5d(bf){{return $f(Math.floor(bf));
}
}
function _5e(bf){{return $i(Math.floor(bf));
}
}
function _5f(fR){{return((fR<=0.040449999272823334)?$f(fR / 12.920000076293945):$f(Math.pow($f($f(fR + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _5g(ao,ap,fR){{return((ao !==ap)?_59($f($f(fR - ao)/ $f(ap - ao))):0);
}
}
function _5h(ao,ap,s){{return $f(ao + $f($f(ap - ao)*_59(s)));
}
}
function _5i(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5j(ao,ap){{return((ao>ap)?ao:ap);
}
}
function _5k(ao,ap){{return((ao<ap)?ao:ap);
}
}
function _5l(fU,fV,fY){{return((Math.abs($f(fV - fU))<=fY)?fV:$f(fU + $f((($f(fV - fU)>=0)?1:(-1))*fY)));
}
}
function _5m(bf,aa){{return $f(Math.pow(bf,aa));
}
}
function _5n(s,dc){{return _57($f(s - $f($f(Math.floor($f(s / dc)))*dc)),0,dc);
}
}
function _5o(bf){{return $i($round(bf));
}
}
function _5p(bf){{return((bf>=0)?1:(-1));
}
}
function _5q(bf){{return $f(Math.sin(bf));
}
}
function _5r(bf){{return $f(Math.sqrt(bf));
}
}
function _5s(ab,bB,ac){{let fZ=$f($f(ab*0.01745329238474369)*0.5);
let ga=$f($f(bB*0.01745329238474369)*0.5);
let gb=$f($f(ac*0.01745329238474369)*0.5);
let gc=$f(Math.sin(fZ));
let gd=$f(Math.cos(fZ));
let ge=$f(Math.sin(ga));
let gf=$f(Math.cos(ga));
let gg=$f(Math.sin(gb));
let gh=$f(Math.cos(gb));
return new _11().$new($f($f($f(gf*gc)*gh)+ $f($f(ge*gd)*gg)),$f($f($f(ge*gd)*gh)- $f($f(gf*gc)*gg)),$f($f($f(gf*gd)*gg)- $f($f(ge*gc)*gh)),$f($f($f(gf*gd)*gh)+ $f($f(ge*gc)*gg)));
}
}
function _5t(gi,gj){{let ab=$f(gi.x*2);
let bB=$f(gi.y*2);
let ac=$f(gi.z*2);
let gk=$f(gi.x*ab);
let gl=$f(gi.y*bB);
let gm=$f(gi.z*ac);
let gn=$f(gi.x*bB);
let go=$f(gi.x*ac);
let gp=$f(gi.y*ac);
let gq=$f(gi.w*ab);
let gr=$f(gi.w*bB);
let gs=$f(gi.w*ac);
return new _13().$new_Single_Single_Single($f($f($f($f(1 - $f(gl + gm))*gj.x)+ $f($f(gn - gs)*gj.y))+ $f($f(go + gr)*gj.z)),$f($f($f($f(gn + gs)*gj.x)+ $f($f(1 - $f(gk + gm))*gj.y))+ $f($f(gp - gq)*gj.z)),$f($f($f($f(go - gr)*gj.x)+ $f($f(gp + gq)*gj.y))+ $f($f(1 - $f(gk + gl))*gj.z)));
}
}
function _5u(gt,gu){{return $f($f(gt.x*gu.x)+ $f(gt.y*gu.y));
}
}
function _5v(ao,ap,s){{(s=_59(s));
return new _12().$new($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)));
}
}
function _5w(ao,ce){{return new _12().$new($f(ao.x*ce),$f(ao.y*ce));
}
}
function _5x(ao,ap){{return new _12().$new($f(ao.x + ap.x),$f(ao.y + ap.y));
}
}
function _5y(ao){{return new _12().$new((-ao.x),(-ao.y));
}
}
function _5z(ao,ap){{return new _12().$new($f(ao.x - ap.x),$f(ao.y - ap.y));
}
}
function _60(ao,ce){{return new _12().$new($f(ao.x / ce),$f(ao.y / ce));
}
}
function _61(){{return new _12().$new(0,0);
}
}
function _62(gt,gu){{return $f($f($f(gt.x*gu.x)+ $f(gt.y*gu.y))+ $f(gt.z*gu.z));
}
}
function _63(ao,ap,s){{(s=_59(s));
return new _13().$new_Single_Single_Single($f(ao.x + $f($f(ap.x - ao.x)*s)),$f(ao.y + $f($f(ap.y - ao.y)*s)),$f(ao.z + $f($f(ap.z - ao.z)*s)));
}
}
function _64(gv){{return $f(Math.sqrt($f($f($f(gv.x*gv.x)+ $f(gv.y*gv.y))+ $f(gv.z*gv.z))));
}
}
function _65(fU,fV,gw){{let ab=$f(fV.x - fU.x);
let bB=$f(fV.y - fU.y);
let ac=$f(fV.z - fU.z);
let cs=$f($f($f(ab*ab)+ $f(bB*bB))+ $f(ac*ac));
if(((cs===0)||((gw>=0)&&(cs<=$f(gw*gw))))){return fV;
}let gx=$f(Math.sqrt(cs));
return new _13().$new_Single_Single_Single($f(fU.x + $f($f(ab / gx)*gw)),$f(fU.y + $f($f(bB / gx)*gw)),$f(fU.z + $f($f(ac / gx)*gw)));
}
}
function _66(fR){{let bC=_64(fR);
return((bC>9.999999747378752E-06)?_6c(fR,bC):_6e());
}
}
function _67(){{return new _13().$new_Single_Single_Single(0,(-1),0);
}
}
function _68(){{return new _13().$new_Single_Single_Single(0,0,1);
}
}
function _69(ao,ce){{return new _13().$new_Single_Single_Single($f(ao.x*ce),$f(ao.y*ce),$f(ao.z*ce));
}
}
function _6a(ao,ap){{return new _13().$new_Single_Single_Single($f(ao.x + ap.x),$f(ao.y + ap.y),$f(ao.z + ap.z));
}
}
function _6b(ao,ap){{return new _13().$new_Single_Single_Single($f(ao.x - ap.x),$f(ao.y - ap.y),$f(ao.z - ap.z));
}
}
function _6c(ao,ce){{return new _13().$new_Single_Single_Single($f(ao.x / ce),$f(ao.y / ce),$f(ao.z / ce));
}
}
function _6d(){{return new _13().$new_Single_Single_Single(0,1,0);
}
}
function _6e(){{return new _13().$new_Single_Single_Single(0,0,0);
}
}
function _6f(f,gy){{let fo=0;
let fp=(f.length - 1|0);
{while((((fp - fo|0)>1))){let gz=((fo + fp|0)/ 2|0);
if(($at(f,gz)<=gy)){(fo=gz);
}else{(fp=gz);
}}
}
let cC=$f($at(f,fp)- $at(f,fo));
return [fo,((cC>9.999999747378752E-06)?$f($f(gy - $at(f,fo))/ cC):0)];
}
}
function _6g(fl,bl,gA){let $1,$2,$3,$4,$5,$6;{let fM=0;
let h=0;
let fG=0;
for(let gB of _74){{let gC=Math.cos(gB);
(fM=(fM +(gC*($1=_6h(fl,_6l(bl,gB,0.05999999865889549),45,gA),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(gC*($3=_6h(fl,_6l(bl,gB,0.5),45,gA),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(fG=(fG + gC));
}
}
let fw=(((fM*0.6200000047683716)+(h*0.3799999952316284))/ fG);
let cp=_6h(fl,_6l(bl,3.141592653589793,0.05999999865889549),9,gA);
let gD=((Math.sqrt((_6k(fl,bl,1.5707963267948966,gA)*_6k(fl,bl,(-1.5707963267948966),gA)))*fw)*($5=Math.max(0,Math.min(1,cp)),(($5*$5)*(3 -(2*$5)))));
let q=_6i(fl,_6l(bl,0,0),gA);
let dJ=q;
{let au=1;
for(;(au<4);(au=(au + 1|0))){(dJ=(dJ + _6i(fl,_6l(bl,((au*0.5)*3.141592653589793),0),gA)));
}}
return($6=new _14(),($6.open=fw),($6.squeezed=gD),($6.over=(dJ / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*fw))*(1 +(0.75*gD)))*(1 +((0.3499999940395355*q)*fw)))*(1 -((0.5*(1 - cp))*fw)))),$6);
}
}
function _6h(fl,cq,aY,gA){{return(Math.min(aY,gA(fl,cq,aY))/ aY);
}
}
function _6i(fl,cq,gA){let $1,$2;{if((gA(fl,cq,3)<3)){return 0;
}let bd=[($at(fl,0)+($at(cq,0)*3)),($at(fl,1)+($at(cq,1)*3)),($at(fl,2)+($at(cq,2)*3))];
return($1=_6h(bd,[0,(-1),0],40,gA),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _6j(bD){{let am=Math.max(0,Math.min(1,bD));
return((am*am)*(3 -(2*am)));
}
}
function _6k(fl,bl,gB,gA){let $1;{let gE=0;
for(let fH of _75){{(gE=(gE +(1 - _6h(fl,_6l(bl,(gB + fH),0),24,gA))));
}}
return($1=Math.max(0,Math.min(1,((gE / _75.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _6l(bl,gB,ae){{let an=Math.sin(gB);
let am=Math.cos(gB);
let ar=Math.cos(ae);
return [((($at(bl,0)*am)+($at(bl,2)*an))*ar),Math.sin(ae),((($at(bl,2)*am)-($at(bl,0)*an))*ar)];
}
}
function _6m(ao,ap){{return $f($f(((ao>ap)?ao:ap)+ 0.05000000074505806)/ $f(((ao<ap)?ao:ap)+ 0.05000000074505806));
}
}
function _6n(L,p){let $1,$2,$3,$4,$5;{let gF=new _16();
let aN=L.words;
let gG=L.wide;
let gH=L.space;
let du=(-gH);
for(let gI of gG){{(du=$f(du + $f(gI + gH)));
}}
let ab=0;
let gJ=(-1);
let cQ=0;
let gK=0;
let gL=0;
let gM=0;
{let aD=0;
for(;(aD<aN.length);(aD=(aD + 1|0))){let gN=((aD>0)&&_6q($at(aN,(aD - 1|0))));
if(gN){(gK=(gK + 1|0));
}if((((gJ<0)||($f($f(ab + gH)+ $at(gG,aD))>p))||((gN&&(ab>$f(p*0.44999998807907104)))&&(du>$f(p*0.30000001192092896))))){if(((gJ>=0)&&gN)){(gL=(gL + 1|0));
}(gJ=(gJ + 1|0));
gF.rows.push(0);
(ab=(-gH));
(gM=0);
}
(ab=$f(ab + gH));
let gO=((_1s($at(aN,aD))>0)?cQ:($1=(cQ - 1|0),((0>$1)?0:$1)));
gF.parts.push(($2=new _19(),($2.row=gJ),($2.word=gO),($2.from=ab),($2.to=$f(ab + $at(gG,aD))),$2));
if((L.advance==null)){(ab=$f(ab + $at(gG,aD)));
}else{for(let am of $chars($at(aN,aD))){{gF.letters.push(($3=new _17(),($3.c=am),($3.x=ab),($3.row=gJ),($3.word=gO),($3.part=aD),$3));
(ab=$f(ab + L.advance(am)));
}
}
}$put(gF.rows,gJ,ab);
(du=$f(du - $f($at(gG,aD)+ gH)));
(gM=(gM + 1|0));
if((_1s($at(aN,aD))>0)){(cQ=(cQ + 1|0));
}}
}
(gF.lines=gF.rows.length);
for(let be of gF.rows){{(gF.wide=($4=gF.wide,(($4>be)?$4:be)));
}}
if((gF.lines>1)){(gF.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(gF.rows,1,$at)/ gF.wide)),((0>$5)?0:$5))+((gM<2)?0.30000001192092896:0))+(((gK>0)&&(gL===0))?0.25:0)));
}return gF;
}
}
function _6o(gy,ci,bh){let $1;{let au=$at(_76,_58(bh,0,(_76.length - 1|0)));
return _57($f($f(0.05999999865889549*au)/ $f($f(2*((gy>0.10000000149011612)?gy:0.10000000149011612))*ci)),($1=$f(0.026000000536441803*au),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _6p(gP,gQ){let $1;{return($1=$f($f($f(gP + 0.05000000074505806)/ $at(_77,_58(gQ,0,(_77.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _6q(cQ){let $1;{return($1=$back(cQ,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _6r(cw,t){{return $f($f(t + $f($f(cw.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _6s(am){{return $f($f($f(0.2125999927520752*am.linear.r)+ $f(0.7152000069618225*am.linear.g))+ $f(0.0722000002861023*am.linear.b));
}
}
function _6t(cG,gR){let $1;{let gI=($1=new _18(),($1.words=cG.split($char(32)).filter((v)=>v)),($1.space=$f(gR(32)*1.100000023841858)),($1.advance=gR),$1);
(gI.wide=$made(gI.words.length,()=>0));
{let aD=0;
for(;(aD<gI.words.length);(aD=(aD + 1|0))){for(let am of $chars($at(gI.words,aD))){{$put(gI.wide,aD,$f($at(gI.wide,aD)+ gR(am)));
}}
}}
return gI;
}
}
function _6u(L,aY){let $1,$2,$3;{const fv=(p)=>{{let ap=_6n(L,p);
if(((ap.wide<=$f(((aY>gS)?aY:gS)+ 9.999999747378752E-05))&&!aN.some((v)=>((bE)=>{{return((bE.lines===ap.lines)&&(Math.abs($f(bE.wide - ap.wide))<0.0010000000474974513));
}
})(v)))){aN.push(ap);
}return;
}
};
let aN=[];
let gS=0;
let fG=_6n(L,1000000).wide;
for(let gI of L.wide){{(gS=((gS>gI)?gS:gI));
}}
for(let Y of _78){{let dM=($1=((Y<aY)?Y:aY),((gS>$1)?gS:$1));
fv($f(dM + 0.0010000000474974513));
fv($f(($3=($2=$f($f(fG / $f(Math.ceil($f(fG / dM))))*1.1200000047683716),((dM<$2)?dM:$2)),((gS>$3)?gS:$3))+ 0.0010000000474974513));
}
}
return aN;
}
}
function _6v(cw,aY,gR){{return _6u(_6t(cw,gR),aY);
}
}
function _6w(ao,bK){{let an=0;
for(let ap of bK){{if(((Math.abs($f(ao.x - ap.x))<$f($f(ao.w + ap.w)- 9.999999974752427E-07))&&(Math.abs($f(ao.y - ap.y))<$f($f(ao.h + ap.h)- 9.999999974752427E-07)))){(an=$f(an + $f($f(ao.Over(ap)*ap.much)+ 9.999999974752427E-07)));
}}}
return an;
}
}
function _6x(ao,aX,ap,cd){let $1,$2,$3,$4,$5;{return(($f(ao - aX)>=$f($f(ap + cd)- 9.999999747378752E-06))?($1=new _1b(),($1.s=1),($1.gap=($2=$f($f($f(ao - aX)- ap)- cd),((0>$2)?0:$2))),$1):(($f(ao + aX)<=$f($f(ap - cd)+ 9.999999747378752E-06))?($3=new _1b(),($3.s=(-1)),($3.gap=($4=$f($f($f(ap - cd)- ao)- aX),((0>$4)?0:$4))),$3):($5=new _1b(),($5.gap=$f($f(ao - ap)/ cd)),$5)));
}
}
let _6y=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let _6z=new _b();
let $1;let Murmur_smallWords=($1=new $Set(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _70=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _71=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _72=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _73=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _74=[(-0.7),(-0.35),0,0.35,0.7];
let _75=[(-0.3),0,0.3];
let _76=[1,1.2000000476837158,1.4500000476837158,1.75];
let _77=[10.5,13,17];
let _78=[5,6.5,8,9.5,11,13,15,17.5,20];
let _79=new _12().$new(0.10000000149011612,0.12999999523162842);
let _7a=new _12().$new(0.12999999523162842,0.17000000178813934);
let _7b=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1s,Beats:_1n,Seconds:_1p};
export const TownHearing$={Most:12,Salted:97,Luck:_4v,ShareAt:_50,Along:_4i,Fall:_4q,Cutoff:_4n,CapOver:_4k,OffLine:_4x,WindAt:_53,Strokes:_51,Heard:_4u};
export const WindByShape$={Lee:45,At:_6g};
export const TownShape_Room$={make:(...a)=>new _t().$new(...a),fresh:()=>new _t()};
export const SittingAsks$={fresh:()=>new _n()};
export const SitTogether$={make:(...a)=>new _m().$new(...a),fresh:()=>new _m()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _i()};
export const SitAsked$={fresh:()=>new _k()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_4b,Roused:_4c,Asks:_4a,Told:_4d};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _76;},get Contrast(){return _77;},Several_String_Single_FuncOfCharSingle:_6v,Several_Line_Single:_6u,Lasts:_6r,CapitalAt:_6o,LightOf:_6s,Against:_6m,Darkest:_6p};
export const WordsLaid_Line$={fresh:()=>new _18()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _79;},get Skull(){return _7a;},fresh:()=>new _1a()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _1c().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _1c()};
export const PersonTurns$={Soft:_31};
export const FaceNear$={fresh:()=>new _9()};
export const SolidWalk$={FaceKept:_4g,fresh:()=>new _o()};
export const WalkedLine$={At:_6f};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1h,GivesTo:_1g};
export const Color$={fresh:()=>new _10()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _13().$new_Single_Single_Single(...a),fresh:()=>new _13()};
export const RopeBridge$={make:(...a)=>new _j().$new(...a),fresh:()=>new _j()};
export const BridgeCrew$={fresh:()=>new _3()};
export const OneBody$={Numbers:_1v,Ladders:_1t};
export const LadderWalk$={fresh:()=>new _e()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_2y,Goes:_2s,Moves:_2v,Leaps:_2u,Falls:_2q,Lands:_2t,Gives:_2r,Eyes:_2p};
export const OwnWalk_Seen$={fresh:()=>new _h()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2k,Sinks:_2n,RoofAt:_2l,Settles:_2m,Eases:_2j,Dry:_2i};
export const OwnFall$={Pushed:_28,Staggers:_29,Lies:_27};
export const KnockedDown$={fresh:()=>new _c()};
export const OwnRest$={StandsUp:_2g,Rises:_2e,Looks:_2c,Settles:_2f,Takes:_2h,Lowers:_2d};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_3a,Pace:_39,EdgeAt:_35,CanLie:_34};
export const SailorSums$={Afloat:_3q};
export const OwnHang$={Step:_2a};
export const OwnDeck$={Walks:_20,Slides:_1y,Keeps:_1x};
export const OwnDive$={DeepEnough:_22,OffLand:_26,Begins:_21,Falls:_23,Glides:_24};
export const TownStride$={Slope:55,make:(...a)=>new _x().$new(...a),fresh:()=>new _x()};
export const Vector2$={fresh:()=>new _12()};
export const CityMurmur$={fresh:()=>new _7()};
export const TownNow$={fresh:()=>new _r()};
export const TownShape$={fresh:()=>new _s()};
export const TownSounds$={fresh:()=>new _u()};
export const TownSounds_Clip$={fresh:()=>new _v()};
export const TownSounds_Sound$={fresh:()=>new _w()};
