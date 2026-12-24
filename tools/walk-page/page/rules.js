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
<<<<<<< HEAD
constructor(){this.diveKeepsLook=1;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.floatsUpBy=0.699999988079071;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.02500000037252903;this.headBobsRound=1;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0.15000000596046448;this.jumpHangs=0.7799999713897705;this.jumpHigh=0.949999988079071;this.jumpLateBy=0.15000000596046448;this.keepsToGround=0.20000000298023224;this.ladderDownTimesAsFast=1.25;this.ladderPullsAtEachRung=0.3499999940395355;this.ladderUp=1.100000023841858;this.ladderUpLaden=0.6000000238418579;this.landingDips=0.4000000059604645;this.liesBackIn=0.20000000298023224;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.800000011920929;this.runTimesAsFast=2.0999999046325684;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0.30000001192092896;this.steersInAir=4;this.stepLong=0.550000011920929;this.stepLongerByPace=0.25;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.11999999731779099;this.stopsIn=0.20000000298023224;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0.30000001192092896;this.walkPace=2.5999999046325684;this.waterEasesIn=0.18000000715255737;this.waterStops=2.5999999046325684;}
||||||| merged common ancestors
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
=======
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
let i=($5=this.before.read(a,($4={v:null}),new _1()),(b=$4.v),$5);
let j=(((i&&(b.high>0.44999998807907104))&&(h<=0.3499999940395355))?0.10000000149011612:(i?($6=$f(b.landed - e),((0>$6)?0:$6)):0));
let k=((h>0.3499999940395355)?($7=(i?b.high:0),((h>$7)?h:$7)):h);
this.now.set(a,($8=new _1(),($8.side=g),($8.high=k),($8.landed=j),$8));
if(((h>0.3499999940395355)||(h<(-0.3499999940395355)))){return;
}let l=((i&&(e>9.999999747378752E-05))?_2b($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _2(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
>>>>>>> 3edcce127
}
class _1{
<<<<<<< HEAD
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveKeepsLook=0;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.floatsUpBy=0.30000001192092896;this.haulsOntoHullIn=5;this.haulsOntoRaftIn=2.5;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.landingDips=0;this.liesBackIn=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesAtMost=3.5;this.slidesBy=9;this.slidesByStepsAt=0.8999999761581421;this.slipsInHull=0.5;this.slipsOnRaft=0.3400000035762787;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepLong=0;this.stepLongerByPace=0;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsDownAgainst=0.30000001192092896;this.swimsFromDeep=1.25;this.tippedOffFrom=0.800000011920929;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterEasesIn=0;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
||||||| merged common ancestors
constructor(){this.at=new _n();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _1();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
=======
constructor(){this.high=0;this.landed=0;this.side=0;}
$copy(){const o=new _1();o.high=this.high;o.landed=this.landed;o.side=this.side;return o;}
$set(o){this.high=o.high;this.landed=o.landed;this.side=o.side;}
>>>>>>> 3edcce127
}
class _2{
<<<<<<< HEAD
constructor(){this.askedJump=1000;this.at=new _x();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _x();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _x();this.floatAt=0;this.fly=new _x();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _x();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _x();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _x();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _x();this.faces=new _x();this.foot=new _x();this.head=new _x();this.past=new _x();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _5w(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _x().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _5w(this.On(g),_5u(this.faces,0.20000000298023224));
}
}
get Length(){let $1;{return($1=_5w(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(g){let $1;{return _5v(this.foot,_5u(this.Along,_4u(g,0,($1=_5w(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
}
}
}
class _5{
constructor(){this.at=new _x();this.size=0;this.turn=0;this.who=0;}
||||||| merged common ancestors
=======
constructor(){this.along=0;this.lands=false;this.side=0;this.sideways=0;}
$copy(){const o=new _2();o.along=this.along;o.lands=this.lands;o.side=this.side;o.sideways=this.sideways;return o;}
$set(o){this.along=o.along;this.lands=o.lands;this.side=o.side;this.sideways=o.sideways;}
}
class _3{
constructor(){this.give1=0;this.give2=0;this.give3=0;this.swing1=0;this.swing2=0;this.twist=0;}
$copy(){const o=new _3();o.give1=this.give1;o.give2=this.give2;o.give3=this.give3;o.swing1=this.swing1;o.swing2=this.swing2;o.twist=this.twist;return o;}
$set(o){this.give1=o.give1;this.give2=o.give2;this.give3=o.give3;this.swing1=o.swing1;this.swing2=o.swing2;this.twist=o.twist;}
}
class _4{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _5{
constructor(){this.at=new _s();this.size=0;this.turn=0;this.who=0;}
>>>>>>> 3edcce127
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
constructor(){this.Times=1;}
get Hurrying(){{return(this.Times>1);
}
}
}
class _7{
<<<<<<< HEAD
constructor(){this.ComesTo=30;this.Down=false;this.DownFor=0;this.Helped=0;}
Knock(){{return this.Knock_Single(30);
}
}
Knock_Single(h){{if(this.Down){(this.ComesTo=Math.max(this.ComesTo,$f(this.DownFor + h)));
return false;
}
(this.Down=true);
(this.DownFor=(this.Helped=0));
(this.ComesTo=h);
return true;
}
}
Next(i,j,k,l,m,n,o){let $1;{return($1=_2z(i,j,k,l,m,n,o),(this.Down?3:$1));
}
}
Pose(p){{return(this.Down?3:p);
}
}
Step_Single_Boolean_Boolean(q,r,s){{return this.Step_Single_Boolean_Boolean_Boolean(q,r,s,false);
}
}
Step_Single_Boolean_Boolean_Boolean(q,r,s,t){{if(!this.Down){return 0;
}if((s&&!t)){return this.Up(4);
}(this.DownFor=$f(this.DownFor + q));
(this.Helped=((r&&!s)?$f(this.Helped + q):0));
if((this.Helped>=1.999899983406067)){return this.Up(2);
}if((this.DownFor>=$f(this.ComesTo - 9.999999747378752E-05))){return this.Up(3);
}return 1;
}
}
Up(u){{(this.Down=false);
return u;
}
}
}
class _8{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _9{
constructor(){this.At=0;this.Climbing=false;this.On=new _4();this.cameOffTheFloor=false;this.pace=new _8();this.since=0.3499999940395355;}
Climbs(v,w,x,y,q){let $1,$2,$3,$4,$5,$6;{if(!this.Climbing){return 0;
}if((y||!(x<2))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(Math.abs(v)>=0.10000000149011612)));
let z=(this.cameOffTheFloor?(-Math.abs(v)):((Math.abs(v)<0.10000000149011612)?0:((w>32)?(-v):v)));
(this.At=$f(this.At + $f($f(z*_1d(this.pace,z,(x>0),this.At))*q)));
if(((z>0)&&(this.At>=($1=this.On,($2=_5w($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))))){return this.Off(1);
}if(((z<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(($3=this.On,($4=_5w($3.head,$3.foot),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z))))))*0.5)))))){return this.Off(2);
}(this.At=_4u(this.At,0,($5=this.On,($6=_5w($5.head,$5.foot),$f(Math.sqrt($f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z))))))));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(u){let $1,$2;{(this.Climbing=false);
(this.since=0);
(this.At=_4u(this.At,0,($1=this.On,($2=_5w($1.head,$1.foot),$f(Math.sqrt($f($f($f($2.x*$2.x)+ $f($2.y*$2.y))+ $f($2.z*$2.z))))))));
return u;
}
}
Onto(u){let $1;{return($1=u,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){let $1;{(this.On=A);
(this.At=_4u(B,0,($1=_5w(A.head,A.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))));
(this.cameOffTheFloor=C);
(this.Climbing=true);
}
}
}
class _a{
||||||| merged common ancestors
class _3{
=======
>>>>>>> 3edcce127
constructor(){}
}
<<<<<<< HEAD
class _b{
||||||| merged common ancestors
class _4{
=======
class _8{
>>>>>>> 3edcce127
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
<<<<<<< HEAD
class _c{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _x();this.laden=false;this.pushed=new _x();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _c();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _d{
||||||| merged common ancestors
class _5{
=======
class _9{
>>>>>>> 3edcce127
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
<<<<<<< HEAD
Step(D,E,F,G,H,I,J,K,L,M){let $1;{let N=_2q(D,E,F,G,J,M);
(I=((0>I)?0:I));
if((N<=1)){if((this.Pace>1)){(this.Stopped=(((G>0)&&(E>=D))?2:1));
||||||| merged common ancestors
Step(a,b,c,d,e,f,g,h,i,j){let $1;{let k=_14(a,b,c,d,g,j);
(f=((0>f)?0:f));
if((k<=1)){if((this.Pace>1)){(this.Stopped=(((d>0)&&(b>=a))?2:1));
=======
Step(m,n,o,p,q,r,s,t,u,v){let $1;{let w=_1a(m,n,o,p,s,v);
(r=((0>r)?0:r));
if((w<=1)){if((this.Pace>1)){(this.Stopped=(((p>0)&&(n>=m))?2:1));
>>>>>>> 3edcce127
}(this.Held=false);
(this.Pace=1);
}
<<<<<<< HEAD
else{if((this.Held||(H !==0))){if(!this.Held){(this.Stopped=H);
||||||| merged common ancestors
else{if((this.Held||(e !==0))){if(!this.Held){(this.Stopped=e);
=======
else{if((this.Held||(q !==0))){if(!this.Held){(this.Stopped=q);
>>>>>>> 3edcce127
}(this.Held=true);
(this.Pace=1);
}
<<<<<<< HEAD
else{(this.Pace=($1=$f(this.Pace + $f($f($f(N - 1)*I)/ 3)),((N<$1)?N:$1)));
}}let O=(K +(this.Pace*I));
if(((this.Pace>1)&&(O>=L))){(O=L);
||||||| merged common ancestors
else{(this.Pace=($1=$f(this.Pace + $f($f($f(k - 1)*f)/ 3)),((k<$1)?k:$1)));
}}let l=(h +(this.Pace*f));
if(((this.Pace>1)&&(l>=i))){(l=i);
=======
else{(this.Pace=($1=$f(this.Pace + $f($f($f(w - 1)*r)/ 3)),((w<$1)?w:$1)));
}}let x=(t +(this.Pace*r));
if(((this.Pace>1)&&(x>=u))){(x=u);
>>>>>>> 3edcce127
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
<<<<<<< HEAD
(this.Moved=(O - K));
return O;
||||||| merged common ancestors
(this.Moved=(l - h));
return l;
=======
(this.Moved=(x - t));
return x;
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _e{
||||||| merged common ancestors
class _6{
=======
class _a{
constructor(){this.a=new _s();this.across=new _r();this.at=$made(6,()=>0);this.b=new _s();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _r();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2d($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _2b(g,(-0.41999998688697815),0.41999998688697815);
}
}
Over(y,f,g){{let z=$f(y.x - this.a.x);
let A=$f(y.z - this.a.z);
(f.v=$f($f(z*this.way.x)+ $f(A*this.way.y)));
(g.v=$f($f(z*this.across.x)+ $f(A*this.across.y)));
if(((f.v<0)||(f.v>this.length))){return false;
}let B=this.Place_Single_Single_Single(f.v,0,0);
(g.v=$f(g.v - $f($f($f(B.x - this.a.x)*this.across.x)+ $f($f(B.z - this.a.z)*this.across.y))));
return((Math.abs(g.v)<0.8700000047683716)&&(Math.abs($f(y.y - B.y))<2.200000047683716));
}
}
Place_Single_Single_Single(f,g,C){{return this.Place_BridgePose_Single_Single_Single(this.Pose,f,g,C);
}
}
Place_BridgePose_Single_Single_Single(D,f,g,C){let $1;{let E=_2d($f(f / this.length));
let F=$f(Math.sin($f(3.1415927410125732*E)));
let G=$f(Math.sin($f(6.2831854820251465*E)));
let H=$f(Math.sin($f(9.42477798461914*E)));
let I=$f($f(D.swing1*F)+ $f(D.swing2*G));
let J=$f($f(D.twist*F)- $f(0.2199999988079071*I));
let K=$f(Math.cos(J));
let L=$f(Math.sin(J));
let l=$f($f($f(g*K)- $f(C*L))+ I);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_2d(E))))- $f($f(6.800000190734863*E)*$f(1 - E)))+ $f(D.give1*F))+ $f(D.give2*G))+ $f(D.give3*H))+ $f($f(0.18000000715255737*I)*I))+ $f(g*L))+ $f(C*K));
return new _s().$new_Single_Single_Single($f($f(this.a.x + $f(this.way.x*f))+ $f(this.across.x*l)),h,$f($f(this.a.z + $f(this.way.y*f))+ $f(this.across.y*l)));
}
}
PlankAt(f){{return $i(Math.floor($f(f / 0.3400000035762787)));
}
}
get Pose(){let $1;{return($1=new _3(),($1.give1=$at(this.at,0)),($1.give2=$at(this.at,1)),($1.give3=$at(this.at,2)),($1.swing1=$at(this.at,3)),($1.swing2=$at(this.at,4)),($1.twist=$at(this.at,5)),$1);
}
}
$new(M,N,O){let $1;{(this.a=M);
(this.b=N);
let P=new _r().$new($f(N.x - M.x),$f(N.z - M.z));
(this.length=P.magnitude);
(this.way=_31(P,this.length));
(this.across=new _r().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_13(1,2,3,(O + 141|0))))),$i($round($1))));
}
return this;}
Step(Q,R,S){{{let T=0;
for(;(T<6);(T=(T + 1|0))){$put(this.push,T,0);
}}
let U=$f($lf($ldiv(Q,216000n,true))*0.01666666753590107);
let V=$f(0.6000000238418579 + $f($f(0.4000000059604645*$f(Math.sin($f(U*0.4099999964237213))))*$f(Math.sin($f($f(U*0.17299999296665192)+ 1)))));
$put(this.push,3,$f($f($f(0.05000000074505806*S)*V)*$f(0.6000000238418579 + $f(0.4000000059604645*$f(Math.sin($f(U*1.899999976158142)))))));
$put(this.push,4,$f($f(0.015000000596046448*S)*$f(Math.sin($f($f(U*1.1299999952316284)+ 2)))));
{let T=0;
for(;(T<R.length);(T=(T + 1|0))){let W=$at(R,T);
let E=_2d($f(W.along / this.length));
let F=$f(Math.sin($f(3.1415927410125732*E)));
let G=$f(Math.sin($f(6.2831854820251465*E)));
let H=$f(Math.sin($f(9.42477798461914*E)));
let X=$f(0.20000000298023224*(W.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_3l,0)*$at(_3l,0))*X)*F)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_3l,1)*$at(_3l,1))*X)*0.4000000059604645)*G)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_3l,2)*$at(_3l,2))*X)*0.20000000298023224)*H)));
let Y=$f(Math.sin($f($f(3.1415927410125732*W.along)/ 0.7200000286102295)));
let Z=_2b($f(W.side / 0.41999998688697815),(-1),1);
let aa=$f($f($f($f(1*Z)*0.3499999940395355)+ $f(0.5*W.sideways))+ $f(0.25*Y));
$put(this.push,3,$f($at(this.push,3)+ $f(aa*F)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aa*0.699999988079071)*G)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*Z)+ $f(0.25*Y))*F)));
}
}
if((R.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_3l,5))*$at(_3l,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((R.length - 2|0)))*0.699999988079071)));
}{let T=0;
for(;(T<6);(T=(T + 1|0))){$put(this.going,T,$f($at(this.going,T)+ $f($f($f($at(this.push,T)- $f($f($at(_3l,T)*$at(_3l,T))*$at(this.at,T)))- $f($f($f(2*$at(_3m,T))*$at(_3l,T))*$at(this.going,T)))*0.01666666753590107)));
$put(this.at,T,_2b($f($at(this.at,T)+ $f($at(this.going,T)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2d($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(ab,R,S){{let Q=_1d(ab);
if((((this.tick===(-9223372036854775808n))||($l(Q - this.tick)>240n))||(Q<$l(this.tick - 240n)))){(this.tick=$l(Q - 240n));
}{for(;(this.tick<Q);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,R,S);
}}
}
}
}
class _b{
>>>>>>> 3edcce127
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
<<<<<<< HEAD
Answered(j){{if(((!j||(this.Now !==1))||(this.left<=0))){return false;
||||||| merged common ancestors
Answered(m){{if(((!m||(this.Now !==1))||(this.left<=0))){return false;
=======
Answered(ac){{if(((!ac||(this.Now !==1))||(this.left<=0))){return false;
>>>>>>> 3edcce127
}(this.left=0);
(this.holds=1);
return true;
}
}
<<<<<<< HEAD
Forgets(P){{{let Q=(this.asked.length - 1|0);
for(;(Q>=0);(Q=(Q - 1|0))){if(($at(this.asked,Q)===P)){$removeAt(this.asked,Q);
||||||| merged common ancestors
Forgets(n){{{let o=(this.asked.length - 1|0);
for(;(o>=0);(o=(o - 1|0))){if(($at(this.asked,o)===n)){$removeAt(this.asked,o);
=======
Forgets(ad){{{let ae=(this.asked.length - 1|0);
for(;(ae>=0);(ae=(ae - 1|0))){if(($at(this.asked,ae)===ad)){$removeAt(this.asked,ae);
>>>>>>> 3edcce127
}}}
}
}
<<<<<<< HEAD
KnowsAll(){{for(let P of this.sat){{if(!this.asked.includes(P)){this.asked.push(P);
||||||| merged common ancestors
KnowsAll(){{for(let n of this.sat){{if(!this.asked.includes(n)){this.asked.push(n);
=======
KnowsAll(){{for(let ad of this.sat){{if(!this.asked.includes(ad)){this.asked.push(ad);
>>>>>>> 3edcce127
}}}
}
}
<<<<<<< HEAD
Shows(A,R,h){{(this.Now=A);
(this.About=R);
(this.left=h);
||||||| merged common ancestors
Shows(p,q,r){{(this.Now=p);
(this.About=q);
(this.left=r);
=======
Shows(af,ag,U){{(this.Now=af);
(this.About=ag);
(this.left=U);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Sits(S,T){{this.KnowsAll();
||||||| merged common ancestors
Sits(s,t){{this.KnowsAll();
=======
Sits(ah,C){{this.KnowsAll();
>>>>>>> 3edcce127
if((this.Now===1)){(this.left=0);
<<<<<<< HEAD
}if((S>=0)){this.Shows(3,S,4);
}else{if(((T===0)&&(this.Now===2))){(this.left=0);
}else{if((((T>0)&&(T !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
||||||| merged common ancestors
}if((s>=0)){this.Shows(3,s,4);
}else{if(((t===0)&&(this.Now===2))){(this.left=0);
}else{if((((t>0)&&(t !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
=======
}if((ah>=0)){this.Shows(3,ah,4);
}else{if(((C===0)&&(this.Now===2))){(this.left=0);
}else{if((((C>0)&&(C !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
>>>>>>> 3edcce127
}}}}
}
<<<<<<< HEAD
Stands(U,V,W){{if(((((this.Now===1)&&(U||!_3x(W,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((U||(V<0))||(this.sinceAsked<60))){return;
}this.Shows(1,V,8);
||||||| merged common ancestors
Stands(u,v,w){{if(((((this.Now===1)&&(u||!_17(w,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((u||(v<0))||(this.sinceAsked<60))){return;
}this.Shows(1,v,8);
=======
Stands(ai,aj,ak){{if(((((this.Now===1)&&(ai||!_1e(ak,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((ai||(aj<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aj,8);
>>>>>>> 3edcce127
(this.sinceAsked=0);
this.KnowsAll();
}
}
<<<<<<< HEAD
Step(X,U,W,I){let $1,$2,$3,$4;{(I=((0>I)?0:I));
(this.sinceAsked=$f(this.sinceAsked + I));
let S=(-1);
let V=(-1);
let T=0;
{let Q=(this.sat.length - 1|0);
for(;(Q>=0);(Q=(Q - 1|0))){if(!_3x(W,$at(this.sat,Q))){if(_3y(W,$at(this.sat,Q))){(S=$at(this.sat,Q));
}this.Forgets($at(this.sat,Q));
$removeAt(this.sat,Q);
||||||| merged common ancestors
Step(x,u,w,f){let $1,$2,$3,$4;{(f=((0>f)?0:f));
(this.sinceAsked=$f(this.sinceAsked + f));
let s=(-1);
let v=(-1);
let t=0;
{let o=(this.sat.length - 1|0);
for(;(o>=0);(o=(o - 1|0))){if(!_17(w,$at(this.sat,o))){if(_18(w,$at(this.sat,o))){(s=$at(this.sat,o));
}this.Forgets($at(this.sat,o));
$removeAt(this.sat,o);
=======
Step(al,ai,ak,r){let $1,$2,$3,$4;{(r=((0>r)?0:r));
(this.sinceAsked=$f(this.sinceAsked + r));
let ah=(-1);
let aj=(-1);
let C=0;
{let ae=(this.sat.length - 1|0);
for(;(ae>=0);(ae=(ae - 1|0))){if(!_1e(ak,$at(this.sat,ae))){if(_1f(ak,$at(this.sat,ae))){(ah=$at(this.sat,ae));
}this.Forgets($at(this.sat,ae));
$removeAt(this.sat,ae);
>>>>>>> 3edcce127
}
}}
<<<<<<< HEAD
for(let Y of W){{if(!Y.asks){(T=(T +(Y.told?101:100)|0));
||||||| merged common ancestors
for(let y of w){{if(!y.asks){(t=(t +(y.told?101:100)|0));
=======
for(let am of ak){{if(!am.asks){(C=(C +(am.told?101:100)|0));
>>>>>>> 3edcce127
continue;
}
<<<<<<< HEAD
if(!this.sat.includes(Y.id)){this.sat.push(Y.id);
}if(((V<0)&&!this.asked.includes(Y.id))){(V=Y.id);
||||||| merged common ancestors
if(!this.sat.includes(y.id)){this.sat.push(y.id);
}if(((v<0)&&!this.asked.includes(y.id))){(v=y.id);
=======
if(!this.sat.includes(am.id)){this.sat.push(am.id);
}if(((aj<0)&&!this.asked.includes(am.id))){(aj=am.id);
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
if(X){this.Sits(S,T);
}else{this.Stands(U,V,W);
}(this.Told=((!X&&(this.sat.length>0))&&(V<0)));
(this.upWas=(X?T:0));
(this.left=($1=$f(this.left - I),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(I / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
||||||| merged common ancestors
if(x){this.Sits(s,t);
}else{this.Stands(u,v,w);
}(this.Told=((!x&&(this.sat.length>0))&&(v<0)));
(this.upWas=(x?t:0));
(this.left=($1=$f(this.left - f),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(f / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
=======
if(al){this.Sits(ah,C);
}else{this.Stands(ai,aj,ak);
}(this.Told=((!al&&(this.sat.length>0))&&(aj<0)));
(this.upWas=(al?C:0));
(this.left=($1=$f(this.left - r),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(r / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
>>>>>>> 3edcce127
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
<<<<<<< HEAD
WalkWaits(Z,I){let $1;{(this.holds=(Z?($1=$f(this.holds - I),((0>$1)?0:$1)):0));
||||||| merged common ancestors
WalkWaits(z,f){let $1;{(this.holds=(z?($1=$f(this.holds - f),((0>$1)?0:$1)):0));
=======
WalkWaits(an,r){let $1;{(this.holds=(an?($1=$f(this.holds - r),((0>$1)?0:$1)):0));
>>>>>>> 3edcce127
return(this.holds>0);
}
}
}
<<<<<<< HEAD
class _f{
||||||| merged common ancestors
class _7{
=======
class _c{
>>>>>>> 3edcce127
constructor(){this.asks=false;this.id=0;this.told=false;}
<<<<<<< HEAD
$copy(){const o=new _f();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
||||||| merged common ancestors
$copy(){const o=new _7();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
=======
$copy(){const o=new _c();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
>>>>>>> 3edcce127
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
<<<<<<< HEAD
class _g{
||||||| merged common ancestors
class _8{
=======
class _d{
>>>>>>> 3edcce127
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
<<<<<<< HEAD
Seats(D,aa,G,I){{let ab=((D>0)&&(aa>=D));
if((ab&&!this.Everybody)){(this.AtSea=(G>0));
}if(!ab){(this.AtSea=false);
}(this.SatFor=(ab?$f(this.SatFor +((0>I)?0:I)):0));
(this.Everybody=ab);
||||||| merged common ancestors
Seats(a,A,d,f){{let B=((a>0)&&(A>=a));
if((B&&!this.Everybody)){(this.AtSea=(d>0));
}if(!B){(this.AtSea=false);
}(this.SatFor=(B?$f(this.SatFor +((0>f)?0:f)):0));
(this.Everybody=B);
=======
Seats(m,ao,p,r){{let ap=((m>0)&&(ao>=m));
if((ap&&!this.Everybody)){(this.AtSea=(p>0));
}if(!ap){(this.AtSea=false);
}(this.SatFor=(ap?$f(this.SatFor +((0>r)?0:r)):0));
(this.Everybody=ap);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
$new(){this.$new_Hurry_PassingTime(new _6(),new _d());
||||||| merged common ancestors
$new(){this.$new_Hurry_PassingTime(new _2(),new _5());
=======
$new(){this.$new_Hurry_PassingTime(new _6(),new _9());
>>>>>>> 3edcce127
{}
return this;}
<<<<<<< HEAD
$new_Hurry_PassingTime(ac,ad){{(this.hurry=ac);
(this.passing=ad);
||||||| merged common ancestors
$new_Hurry_PassingTime(C,D){{(this.hurry=C);
(this.passing=D);
=======
$new_Hurry_PassingTime(aq,ar){{(this.hurry=aq);
(this.passing=ar);
>>>>>>> 3edcce127
}
return this;}
<<<<<<< HEAD
StepAshore(D,aa,F,G,H,I,J,K,L){{return this.passing.Step(D,((this.AtSea||(this.hurry.Times>1))?0:aa),F,G,H,I,J,K,L,$f(4 + $f($f(8 - 4)*_4w($f($f(this.SatFor - 15)/ 15)))));
||||||| merged common ancestors
StepAshore(a,A,c,d,e,f,g,h,i){{return this.passing.Step(a,((this.AtSea||(this.hurry.Times>1))?0:A),c,d,e,f,g,h,i,$f(4 + $f($f(8 - 4)*_26($f($f(this.SatFor - 15)/ 15)))));
=======
StepAshore(m,ao,o,p,q,r,s,t,u){{return this.passing.Step(m,((this.AtSea||(this.hurry.Times>1))?0:ao),o,p,q,r,s,t,u,$f(4 + $f($f(8 - 4)*_2d($f($f(this.SatFor - 15)/ 15)))));
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _h{
||||||| merged common ancestors
class _9{
=======
class _e{
>>>>>>> 3edcce127
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
<<<<<<< HEAD
Step(ae,af,ag,ah,I){let $1,$2,$3;{(I=((0>I)?0:I));
let ai=(this.answered>0);
(this.answered=($1=$f(this.answered - I),((0>$1)?0:$1)));
if(!ae){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
||||||| merged common ancestors
Step(E,F,G,H,f){let $1,$2,$3;{(f=((0>f)?0:f));
let I=(this.answered>0);
(this.answered=($1=$f(this.answered - f),((0>$1)?0:$1)));
if(!E){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
=======
Step(as_,at,au,av,r){let $1,$2,$3;{(r=((0>r)?0:r));
let aw=(this.answered>0);
(this.answered=($1=$f(this.answered - r),((0>$1)?0:$1)));
if(!as_){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
>>>>>>> 3edcce127
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
<<<<<<< HEAD
let aj=((!this.sat||(($2=_4y(this.yaw,ag),Math.abs($2))>8))||(Math.abs($f(this.pitch - ah))>8));
if(aj){(this.yaw=ag);
(this.pitch=ah);
||||||| merged common ancestors
let J=((!this.sat||(($2=_28(this.yaw,G),Math.abs($2))>8))||(Math.abs($f(this.pitch - H))>8));
if(J){(this.yaw=G);
(this.pitch=H);
=======
let ax=((!this.sat||(($2=_2f(this.yaw,au),Math.abs($2))>8))||(Math.abs($f(this.pitch - av))>8));
if(ax){(this.yaw=au);
(this.pitch=av);
>>>>>>> 3edcce127
}
(this.sat=true);
if(this.Roused){return false;
<<<<<<< HEAD
}if(ai){(this.answered=0);
||||||| merged common ancestors
}if(I){(this.answered=0);
=======
}if(aw){(this.answered=0);
>>>>>>> 3edcce127
(this.Asks=(this.answers=true));
}
<<<<<<< HEAD
if(this.Asks){(this.asked=$f(this.asked + I));
if((((!aj||af)||this.answers)||(this.asked>=3))){return true;
||||||| merged common ancestors
if(this.Asks){(this.asked=$f(this.asked + f));
if((((!J||F)||this.answers)||(this.asked>=3))){return true;
=======
if(this.Asks){(this.asked=$f(this.asked + r));
if((((!ax||at)||this.answers)||(this.asked>=3))){return true;
>>>>>>> 3edcce127
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
<<<<<<< HEAD
(this.Still=((aj&&!af)?0:$f(this.Still + I)));
if((this.Still<(af?1.5:this.wants))){return false;
||||||| merged common ancestors
(this.Still=((J&&!F)?0:$f(this.Still + f)));
if((this.Still<(F?1.5:this.wants))){return false;
=======
(this.Still=((ax&&!at)?0:$f(this.Still + r)));
if((this.Still<(at?1.5:this.wants))){return false;
>>>>>>> 3edcce127
}(this.asked=0);
return(this.Asks=true);
}
}
}
<<<<<<< HEAD
class _i{
constructor(){this.before=new _x();this.stand=new $Table();this.stepped=false;this.wished=new _x();}
Given(ak){let $1,$2,$3;{let al;let am=0;
if(($2=this.stand.read(ak,($1={v:null}),null),(al=$1.v),$2)){{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){(am=($3=$at(al.room,Q).given,((am>$3)?am:$3)));
||||||| merged common ancestors
class _a{
constructor(){this.before=new _n();this.stand=new $Table();this.stepped=false;this.wished=new _n();}
Given(K){let $1,$2,$3;{let L;let M=0;
if(($2=this.stand.read(K,($1={v:null}),null),(L=$1.v),$2)){{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){(M=($3=$at(L.room,o).given,((M>$3)?M:$3)));
=======
class _f{
constructor(){this.before=new _s();this.stand=new $Table();this.stepped=false;this.wished=new _s();}
Given(ay){let $1,$2,$3;{let az;let aA=0;
if(($2=this.stand.read(ay,($1={v:null}),null),(az=$1.v),$2)){{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){(aA=($3=$at(az.room,ae).given,((aA>$3)?aA:$3)));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
}return am;
||||||| merged common ancestors
}return M;
=======
}return aA;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Stand(ak,B,c){let $1,$2;{let al;if(((B==null)||(B.length===0))){this.stand.delete(ak);
||||||| merged common ancestors
Stand(K,N,O){let $1,$2;{let L;if(((N==null)||(N.length===0))){this.stand.delete(K);
=======
Stand(ay,aB,aC){let $1,$2;{let az;if(((aB==null)||(aB.length===0))){this.stand.delete(ay);
>>>>>>> 3edcce127
return;
}
<<<<<<< HEAD
if(!($2=this.stand.read(ak,($1={v:null}),null),(al=$1.v),$2)){this.stand.set(ak,(al=new _k()));
}(al.at=B);
(al.faces=c);
if((al.room.length<B.length)){(al.room=$sized(al.room,B.length,()=>new _j(),true));
||||||| merged common ancestors
if(!($2=this.stand.read(K,($1={v:null}),null),(L=$1.v),$2)){this.stand.set(K,(L=new _c()));
}(L.at=N);
(L.faces=O);
if((L.room.length<N.length)){(L.room=$sized(L.room,N.length,()=>new _b(),true));
=======
if(!($2=this.stand.read(ay,($1={v:null}),null),(az=$1.v),$2)){this.stand.set(ay,(az=new _h()));
}(az.at=aB);
(az.faces=aC);
if((az.room.length<aB.length)){(az.room=$sized(az.room,aB.length,()=>new _g(),true));
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
Step(B,an,q,ao,ap){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return an;
}let aq=new _w().$new(an.x,an.z).magnitude;
let ar=((this.stepped&&(aq>9.999999747378752E-06))&&(new _w().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _w().$new(this.wished.x,this.wished.z).magnitude)));
let as_=null;
for(let al of this.stand.values()){{{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){let at=$at(al.room,Q);
if((at.met&&ar)){(at.stuck=$f(at.stuck + q));
if(((at.stuck>0.10000000149011612)&&!at.turned)){($1=[true,(-at.side|0),0],(at.turned=$1[0]),(at.side=$1[1]),(at.stuck=$1[2]));
}else{if((at.turned&&((as_??(as_=((ap==null)||ap(_5x(an,aq)))))===true))){(at.given=($2=$f(at.given + $f(q /((at.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
||||||| merged common ancestors
Step(N,P,Q,R,S){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return P;
}let T=new _m().$new(P.x,P.z).magnitude;
let U=((this.stepped&&(T>9.999999747378752E-06))&&(new _m().$new($f(N.x - this.before.x),$f(N.z - this.before.z)).magnitude<$f(0.30000001192092896*new _m().$new(this.wished.x,this.wished.z).magnitude)));
let V=null;
for(let L of this.stand.values()){{{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){let W=$at(L.room,o);
if((W.met&&U)){(W.stuck=$f(W.stuck + Q));
if(((W.stuck>0.10000000149011612)&&!W.turned)){($1=[true,(-W.side|0),0],(W.turned=$1[0]),(W.side=$1[1]),(W.stuck=$1[2]));
}else{if((W.turned&&((V??(V=((S==null)||S(_2x(P,T)))))===true))){(W.given=($2=$f(W.given + $f(Q /((W.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
=======
Step(aB,Y,e,aD,aE){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return Y;
}let aF=new _r().$new(Y.x,Y.z).magnitude;
let aG=((this.stepped&&(aF>9.999999747378752E-06))&&(new _r().$new($f(aB.x - this.before.x),$f(aB.z - this.before.z)).magnitude<$f(0.30000001192092896*new _r().$new(this.wished.x,this.wished.z).magnitude)));
let aH=null;
for(let az of this.stand.values()){{{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){let aI=$at(az.room,ae);
if((aI.met&&aG)){(aI.stuck=$f(aI.stuck + e));
if(((aI.stuck>0.10000000149011612)&&!aI.turned)){($1=[true,(-aI.side|0),0],(aI.turned=$1[0]),(aI.side=$1[1]),(aI.stuck=$1[2]));
}else{if((aI.turned&&((aH??(aH=((aE==null)||aE(_36(Y,aF)))))===true))){(aI.given=($2=$f(aI.given + $f(e /((aI.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
>>>>>>> 3edcce127
}}}
<<<<<<< HEAD
else{if(!at.met){($3=[($4=$f(at.given - $f(q / 1.2000000476837158)),((0>$4)?0:$4)),0,(at.turned&&(at.given>0))],(at.given=$3[0]),(at.stuck=$3[1]),(at.turned=$3[2]));
}}(at.met=false);
||||||| merged common ancestors
else{if(!W.met){($3=[($4=$f(W.given - $f(Q / 1.2000000476837158)),((0>$4)?0:$4)),0,(W.turned&&(W.given>0))],(W.given=$3[0]),(W.stuck=$3[1]),(W.turned=$3[2]));
}}(W.met=false);
=======
else{if(!aI.met){($3=[($4=$f(aI.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(aI.turned&&(aI.given>0))],(aI.given=$3[0]),(aI.stuck=$3[1]),(aI.turned=$3[2]));
}}(aI.met=false);
>>>>>>> 3edcce127
}
}
}}
<<<<<<< HEAD
($5=[B,an,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let al of this.stand.values()){{{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){let at=$at(al.room,Q);
if((Math.abs($f($at(al.at,Q).y - B.y))>1.399999976158142)){continue;
}if((al.faces !=null)){let av=$at(al.faces,Q);
(an=_44(B,an,av.at,($6=$f($f(av.at.y - B.y)- ao),$7=at.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_4w($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*q),at));
||||||| merged common ancestors
($5=[N,P,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let X=0;
for(;(X<2);(X=(X + 1|0))){for(let L of this.stand.values()){{{let o=0;
for(;(o<L.at.length);(o=(o + 1|0))){let W=$at(L.room,o);
if((Math.abs($f($at(L.at,o).y - N.y))>1.399999976158142)){continue;
}if((L.faces !=null)){let Y=$at(L.faces,o);
(P=_1e(N,P,Y.at,($6=$f($f(Y.at.y - N.y)- R),$7=W.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_26($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*Q),W));
=======
($5=[aB,Y,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let J=0;
for(;(J<2);(J=(J + 1|0))){for(let az of this.stand.values()){{{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){let aI=$at(az.room,ae);
if((Math.abs($f($at(az.at,ae).y - aB.y))>1.399999976158142)){continue;
}if((az.faces !=null)){let aJ=$at(az.faces,ae);
(Y=_1l(aB,Y,aJ.at,($6=$f($f(aJ.at.y - aB.y)- aD),$7=aI.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_2d($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),aI));
>>>>>>> 3edcce127
}
<<<<<<< HEAD
(an=_44(B,an,$at(al.at,Q),$f(0.46000000834465027*_4w($f(2 - at.given))),$f(2*q),at));
||||||| merged common ancestors
(P=_1e(N,P,$at(L.at,o),$f(0.46000000834465027*_26($f(2 - W.given))),$f(2*Q),W));
=======
(Y=_1l(aB,Y,$at(az.at,ae),$f(0.46000000834465027*_2d($f(2 - aI.given))),$f(2*e),aI));
>>>>>>> 3edcce127
}
}
}}
}}
<<<<<<< HEAD
return an;
||||||| merged common ancestors
return P;
=======
return Y;
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _j{
||||||| merged common ancestors
class _b{
=======
class _g{
>>>>>>> 3edcce127
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
<<<<<<< HEAD
$copy(){const o=new _j();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
||||||| merged common ancestors
$copy(){const o=new _b();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
=======
$copy(){const o=new _g();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
>>>>>>> 3edcce127
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
<<<<<<< HEAD
class _k{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _j());}
||||||| merged common ancestors
class _c{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _b());}
=======
class _h{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _g());}
>>>>>>> 3edcce127
}
<<<<<<< HEAD
class _l{
||||||| merged common ancestors
class _d{
=======
class _i{
>>>>>>> 3edcce127
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
<<<<<<< HEAD
$copy(){const o=new _l();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
||||||| merged common ancestors
$copy(){const o=new _d();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
=======
$copy(){const o=new _i();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
>>>>>>> 3edcce127
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
<<<<<<< HEAD
class _m{
||||||| merged common ancestors
class _e{
=======
class _j{
>>>>>>> 3edcce127
constructor(){this.canopies=[];this.rooms=[];}
}
<<<<<<< HEAD
class _n{
||||||| merged common ancestors
class _f{
=======
class _k{
>>>>>>> 3edcce127
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
<<<<<<< HEAD
$copy(){const o=new _n();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
||||||| merged common ancestors
$copy(){const o=new _f();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
=======
$copy(){const o=new _k();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
>>>>>>> 3edcce127
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
<<<<<<< HEAD
Holds(aw){{let ax=this.Inside(aw);
return((((Math.abs($at(ax,0))<=$at(this.size,0))&&(Math.abs($at(ax,2))<=$at(this.size,2)))&&($at(ax,1)>=(-0.3)))&&($at(ax,1)<=$at(this.size,1)));
||||||| merged common ancestors
Holds(Z){{let aa=this.Inside(Z);
return((((Math.abs($at(aa,0))<=$at(this.size,0))&&(Math.abs($at(aa,2))<=$at(this.size,2)))&&($at(aa,1)>=(-0.3)))&&($at(aa,1)<=$at(this.size,1)));
=======
Holds(y){{let aK=this.Inside(y);
return((((Math.abs($at(aK,0))<=$at(this.size,0))&&(Math.abs($at(aK,2))<=$at(this.size,2)))&&($at(aK,1)>=(-0.3)))&&($at(aK,1)<=$at(this.size,1)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Inside(aw){{let ay=($at(aw,0)- $at(this.at,0));
let az=($at(aw,2)- $at(this.at,2));
return [((ay*this.cos)-(az*this.sin)),($at(aw,1)- $at(this.at,1)),((ay*this.sin)+(az*this.cos))];
||||||| merged common ancestors
Inside(Z){{let ab=($at(Z,0)- $at(this.at,0));
let ac=($at(Z,2)- $at(this.at,2));
return [((ab*this.cos)-(ac*this.sin)),($at(Z,1)- $at(this.at,1)),((ab*this.sin)+(ac*this.cos))];
=======
Inside(y){{let z=($at(y,0)- $at(this.at,0));
let A=($at(y,2)- $at(this.at,2));
return [((z*this.cos)-(A*this.sin)),($at(y,1)- $at(this.at,1)),((z*this.sin)+(A*this.cos))];
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
$new(B,aA,aB,aC,aD){{(this.at=B);
(this.size=aA);
(this.sin=aB);
(this.cos=aC);
(this.doors=aD);
||||||| merged common ancestors
$new(N,ad,ae,af,ag){{(this.at=N);
(this.size=ad);
(this.sin=ae);
(this.cos=af);
(this.doors=ag);
=======
$new(aB,aL,aM,aN,aO){{(this.at=aB);
(this.size=aL);
(this.sin=aM);
(this.cos=aN);
(this.doors=aO);
>>>>>>> 3edcce127
}
return this;}
}
<<<<<<< HEAD
class _o{
||||||| merged common ancestors
class _g{
=======
class _l{
>>>>>>> 3edcce127
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
<<<<<<< HEAD
class _p{
||||||| merged common ancestors
class _h{
=======
class _m{
>>>>>>> 3edcce127
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
<<<<<<< HEAD
class _q{
||||||| merged common ancestors
class _i{
=======
class _n{
>>>>>>> 3edcce127
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
<<<<<<< HEAD
class _r{
constructor(){this.At=new _x();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aE,an,q){let $1,$2,$3,$4,$5,$6;{let aF,aG;(this.Rise=($1=$f(this.Rise - $f(this.numbers.fallsBy*q)),$2=(-this.numbers.fallsAtMost),(($1>$2)?$1:$2)));
(this.At=($5=this.moves(aE,_5v(an,_5u(_5y(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($3={v:null}),($4={v:null})),(aF=$3.v),(aG=$4.v),$5));
if(((this.Rise>0)&&aG)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(($6=_5w(this.At,aE),$f($f($f($6.x*$6.x)+ $f($6.y*$6.y))+ $f($6.z*$6.z)))<9.999999974752427E-07))?$f(this.still + q):0));
(this.InAir=((this.Rise>0)||(!aF&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(aH,q){{(this.hauled=(aH?$f(this.hauled + q):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(aE,an,aI,aJ,aK,aL,q){let $1;{(this.Rise=aI);
(this.InAir=aJ);
(this.At=aE);
if((aJ||aK)){if(aK){(this.Rise=aL);
}this.Flies(aE,an,q);
}
else{this.Walks(aE,an);
}(this.Lift=$f((((aJ||aK)||this.InAir)?this.Lift:_4u($f($f(this.Lift + aE.y)- this.At.y),(-0.5),0.5))*$f(Math.exp($f((-q)/($1=this.numbers.stepsEaseIn,(($1>0.0010000000474974513)?$1:0.0010000000474974513)))))));
}
}
Strode(aE,an){let $1,$2,$3,$4,$5;{let aM=aE;
let am=(-1);
let aN=($1=_35(an),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
$put(this.lifts,2,this.numbers.stepUp);
for(let T of this.lifts){{let O=this.moves(aE,an,T,($2={v:null}),($3={v:null}));
let aO=($4=_35(_5w(O,aE)),$f(Math.sqrt($f($f($f($4.x*$4.x)+ $f($4.y*$4.y))+ $f($4.z*$4.z)))));
if((aO>$f(am + 9.999999747378752E-05))){($5=[O,aO],(aM=$5[0]),(am=$5[1]));
}if((aO>=$f(aN*this.numbers.slidesByStepsAt))){break;
}}
}
return aM;
}
}
$new(aP,aQ){{(this.moves=aP);
(this.numbers=(aQ??new _1()));
}
return this;}
Walks(aE,an){let $1,$2,$3;{let aF;let aR=this.Strode(aE,an);
let aS=($3=this.moves(aR,_5u(_5s(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(aF=$1.v),$3);
(this.At=(aF?aS:aR));
(this.InAir=!aF);
(this.Rise=0);
}
}
}
class _s{
||||||| merged common ancestors
class _j{
=======
class _o{
>>>>>>> 3edcce127
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
<<<<<<< HEAD
$copy(){const o=new _s();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
||||||| merged common ancestors
$copy(){const o=new _j();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
=======
$copy(){const o=new _o();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
>>>>>>> 3edcce127
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
<<<<<<< HEAD
class _t{
||||||| merged common ancestors
class _k{
=======
class _p{
>>>>>>> 3edcce127
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
<<<<<<< HEAD
$copy(){const o=new _t();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
||||||| merged common ancestors
$copy(){const o=new _k();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
=======
$copy(){const o=new _p();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
>>>>>>> 3edcce127
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
<<<<<<< HEAD
class _u{
||||||| merged common ancestors
class _l{
=======
class _q{
>>>>>>> 3edcce127
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
<<<<<<< HEAD
$copy(){const o=new _u();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
||||||| merged common ancestors
$copy(){const o=new _l();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
=======
$copy(){const o=new _q();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
>>>>>>> 3edcce127
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
<<<<<<< HEAD
$new_Single_Single_Single_Single(at,aT,aU,aV){{(this.r=at);
(this.g=aT);
(this.b=aU);
(this.a=aV);
||||||| merged common ancestors
$new_Single_Single_Single_Single(W,ah,ai,aj){{(this.r=W);
(this.g=ah);
(this.b=ai);
(this.a=aj);
=======
$new_Single_Single_Single_Single(aI,aP,N,M){{(this.r=aI);
(this.g=aP);
(this.b=N);
(this.a=M);
>>>>>>> 3edcce127
}
return this;}
<<<<<<< HEAD
get linear(){let $1,$2,$3;{return new _u().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
||||||| merged common ancestors
get linear(){let $1,$2,$3;{return new _l().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
=======
get linear(){let $1,$2,$3;{return new _q().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _v{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _v();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ay,aW,az,al){{(this.x=ay);
(this.y=aW);
(this.z=az);
(this.w=al);
}
return this;}
}
class _w{
||||||| merged common ancestors
class _m{
=======
class _r{
>>>>>>> 3edcce127
constructor(){this.x=0;this.y=0;}
<<<<<<< HEAD
$copy(){const o=new _w();o.x=this.x;o.y=this.y;return o;}
||||||| merged common ancestors
$copy(){const o=new _m();o.x=this.x;o.y=this.y;return o;}
=======
$copy(){const o=new _r();o.x=this.x;o.y=this.y;return o;}
>>>>>>> 3edcce127
$set(o){this.x=o.x;this.y=o.y;}
<<<<<<< HEAD
Normalize(){{let aX=this.magnitude;
if((aX>9.999999747378752E-06)){this.$set(_5l(this.$copy(),aX));
}else{this.$set(_5m());
||||||| merged common ancestors
Normalize(){{let ak=this.magnitude;
if((ak>9.999999747378752E-06)){this.$set(_2s(this.$copy(),ak));
}else{this.$set(_2t());
=======
Normalize(){{let aQ=this.magnitude;
if((aQ>9.999999747378752E-06)){this.$set(_31(this.$copy(),aQ));
}else{this.$set(_32());
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
$new(ay,aW){{(this.x=ay);
(this.y=aW);
||||||| merged common ancestors
$new(ab,al){{(this.x=ab);
(this.y=al);
=======
$new(z,aR){{(this.x=z);
(this.y=aR);
>>>>>>> 3edcce127
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
<<<<<<< HEAD
get normalized(){{let aY=new _w().$new(this.x,this.y);
aY.Normalize();
return aY;
||||||| merged common ancestors
get normalized(){{let am=new _m().$new(this.x,this.y);
am.Normalize();
return am;
=======
get normalized(){{let aS=new _r().$new(this.x,this.y);
aS.Normalize();
return aS;
>>>>>>> 3edcce127
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
<<<<<<< HEAD
class _x{
||||||| merged common ancestors
class _n{
=======
class _s{
>>>>>>> 3edcce127
constructor(){this.x=0;this.y=0;this.z=0;}
<<<<<<< HEAD
$copy(){const o=new _x();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
||||||| merged common ancestors
$copy(){const o=new _n();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
=======
$copy(){const o=new _s();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
>>>>>>> 3edcce127
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
<<<<<<< HEAD
$new_Single_Single_Single(ay,aW,az){{(this.x=ay);
(this.y=aW);
(this.z=az);
||||||| merged common ancestors
$new_Single_Single_Single(ab,al,ac){{(this.x=ab);
(this.y=al);
(this.z=ac);
=======
$new_Single_Single_Single(z,aR,A){{(this.x=z);
(this.y=aR);
(this.z=A);
>>>>>>> 3edcce127
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _5r(this);
}
<<<<<<< HEAD
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _y{
||||||| merged common ancestors
class _o{
=======
class _t{
>>>>>>> 3edcce127
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
<<<<<<< HEAD
$copy(){const o=new _y();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
||||||| merged common ancestors
$copy(){const o=new _o();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
=======
$copy(){const o=new _t();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
>>>>>>> 3edcce127
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
<<<<<<< HEAD
Apart(aZ){let $1,$2;{let aV=($1=$f($f(Math.abs($f(this.x - aZ.x))- this.w)- aZ.w),((0>$1)?0:$1));
let aU=($2=$f($f(Math.abs($f(this.y - aZ.y))- this.h)- aZ.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(aV*aV)+ $f(aU*aU))));
||||||| merged common ancestors
Apart(an){let $1,$2;{let aj=($1=$f($f(Math.abs($f(this.x - an.x))- this.w)- an.w),((0>$1)?0:$1));
let ai=($2=$f($f(Math.abs($f(this.y - an.y))- this.h)- an.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(aj*aj)+ $f(ai*ai))));
=======
Apart(aT){let $1,$2;{let M=($1=$f($f(Math.abs($f(this.x - aT.x))- this.w)- aT.w),((0>$1)?0:$1));
let N=($2=$f($f(Math.abs($f(this.y - aT.y))- this.h)- aT.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(M*M)+ $f(N*N))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
In(ba){{return(($f(Math.abs(this.x)- this.w)<$f(ba*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
||||||| merged common ancestors
In(ao){{return(($f(Math.abs(this.x)- this.w)<$f(ao*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
=======
In(aU){{return(($f(Math.abs(this.x)- this.w)<$f(aU*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Over(aZ){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(aZ.x + aZ.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(aZ.x - aZ.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(aZ.y + aZ.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(aZ.y - aZ.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
||||||| merged common ancestors
Over(an){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(an.x + an.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(an.x - an.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(an.y + an.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(an.y - an.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
=======
Over(aT){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(aT.x + aT.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(aT.x - aT.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(aT.y + aT.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(aT.y - aT.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _z{
||||||| merged common ancestors
class _p{
=======
class _u{
>>>>>>> 3edcce127
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
<<<<<<< HEAD
class _10{
||||||| merged common ancestors
class _q{
=======
class _v{
>>>>>>> 3edcce127
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
<<<<<<< HEAD
$copy(){const o=new _10();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
||||||| merged common ancestors
$copy(){const o=new _q();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
=======
$copy(){const o=new _v();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
>>>>>>> 3edcce127
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
<<<<<<< HEAD
class _11{
||||||| merged common ancestors
class _r{
=======
class _w{
>>>>>>> 3edcce127
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
<<<<<<< HEAD
class _12{
||||||| merged common ancestors
class _s{
=======
class _x{
>>>>>>> 3edcce127
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
<<<<<<< HEAD
$copy(){const o=new _12();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
||||||| merged common ancestors
$copy(){const o=new _s();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
=======
$copy(){const o=new _x();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
>>>>>>> 3edcce127
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
<<<<<<< HEAD
class _13{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _x();this.hem=0;this.placed=false;this.pos=new _w();this.share=0;this.side=0;this.size=(-1);this.x=new _14();this.xs=[];this.y=new _14();this.ys=[];}
Best(ab,bb,U){let $1,$2,$3,$4;{$sorts(ab,((aV,aU)=>{{return $less(aV[0],aU[0]);
||||||| merged common ancestors
class _t{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _n();this.hem=0;this.placed=false;this.pos=new _m();this.share=0;this.side=0;this.size=(-1);this.x=new _u();this.xs=[];this.y=new _u();this.ys=[];}
Best(B,ap,u){let $1,$2,$3,$4;{$sorts(B,((aj,ai)=>{{return $less(aj[0],ai[0]);
=======
class _y{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _s();this.hem=0;this.placed=false;this.pos=new _r();this.share=0;this.side=0;this.size=(-1);this.x=new _z();this.xs=[];this.y=new _z();this.ys=[];}
Best(ap,aV,ai){let $1,$2,$3,$4;{$sorts(ap,((M,N)=>{{return $less(M[0],N[0]);
>>>>>>> 3edcce127
}
}));
<<<<<<< HEAD
let bc=Infinity;
{let Q=0;
for(;((Q<ab.length)&&(Q<10));(Q=(Q + 1|0))){let B,aU,bd,be;let bf=$f($at(ab,Q)[0] +((($1=U)==null?null:$1($at(ab,Q)[1]))??0));
if((bf>=bc)){continue;
}(bc=bf);
($2=$at(ab,Q),(B=$2[1]),(aU=$2[2]),(bd=$2[3]),(be=$2[4]));
($3=[aU,bd,be],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_6c(B.x,B.w,bb.x,bb.w),_6c(B.y,B.h,bb.y,bb.h)],(this.x=$4[0]),(this.y=$4[1]));
||||||| merged common ancestors
let aq=Infinity;
{let o=0;
for(;((o<B.length)&&(o<10));(o=(o + 1|0))){let N,ai,ar,as_;let at=$f($at(B,o)[0] +((($1=u)==null?null:$1($at(B,o)[1]))??0));
if((at>=aq)){continue;
}(aq=at);
($2=$at(B,o),(N=$2[1]),(ai=$2[2]),(ar=$2[3]),(as_=$2[4]));
($3=[ai,ar,as_],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3a(N.x,N.w,ap.x,ap.w),_3a(N.y,N.h,ap.y,ap.h)],(this.x=$4[0]),(this.y=$4[1]));
=======
let aW=Infinity;
{let ae=0;
for(;((ae<ap.length)&&(ae<10));(ae=(ae + 1|0))){let aB,N,T,L;let aX=$f($at(ap,ae)[0] +((($1=ai)==null?null:$1($at(ap,ae)[1]))??0));
if((aX>=aW)){continue;
}(aW=aX);
($2=$at(ap,ae),(aB=$2[1]),(N=$2[2]),(T=$2[3]),(L=$2[4]));
($3=[N,T,L],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3j(aB.x,aB.w,aV.x,aV.w),_3j(aB.y,aB.h,aV.y,aV.h)],(this.x=$4[0]),(this.y=$4[1]));
>>>>>>> 3edcce127
}
}
(this.placed=false);
}
}
<<<<<<< HEAD
Choose(A,bg,bh,bb,bi,bj,U){let $1;{let ab=[];
for(let aU of _69(A,$f($f($f($f(bh.aspect - 0.07999999821186066)*bg)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let bd of _6l){{let al,bk;if(((bd<1)&&($f(bj*bd)<0.025974001735448837))){continue;
}($1=this.Sized(aU,bj,bd,bg,bh.aspect),(al=$1[0]),(bk=$1[1]));
this.Weigh(ab,aU,al,bk,bd,bb,bi,bh.aspect);
||||||| merged common ancestors
Choose(p,au,av,ap,aw,ax,u){let $1;{let B=[];
for(let ai of _37(p,$f($f($f($f(av.aspect - 0.07999999821186066)*au)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let ar of _3j){{let L,ay;if(((ar<1)&&($f(ax*ar)<0.025974001735448837))){continue;
}($1=this.Sized(ai,ax,ar,au,av.aspect),(L=$1[0]),(ay=$1[1]));
this.Weigh(B,ai,L,ay,ar,ap,aw,av.aspect);
=======
Choose(af,h,aY,aV,aZ,ba,ai){let $1;{let ap=[];
for(let N of _3g(af,$f($f($f($f(aY.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let T of _3u){{let az,bb;if(((T<1)&&($f(ba*T)<0.025974001735448837))){continue;
}($1=this.Sized(N,ba,T,h,aY.aspect),(az=$1[0]),(bb=$1[1]));
this.Weigh(ap,N,az,bb,T,aV,aZ,aY.aspect);
>>>>>>> 3edcce127
}
}
}}
<<<<<<< HEAD
this.Best(ab,bb,U);
||||||| merged common ancestors
this.Best(B,ap,u);
=======
this.Best(ap,aV,ai);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Hang(al,bk,bh,bl,c,q){let $1,$2,$3,$4,$5,$6,$7;{let bb=bh.Box(bl.at,_6k,bl.size);
if((!this.placed||(this.aspect !==bh.aspect))){let ab=[];
this.Weigh(ab,null,al,bk,1,bb,c,bh.aspect);
if((ab.length===0)){return null;
}this.Best(ab,bb,null);
(this.aspect=bh.aspect);
||||||| merged common ancestors
Hang(L,ay,av,az,O,Q){let $1,$2,$3,$4,$5,$6,$7;{let ap=av.Box(az.at,_3i,az.size);
if((!this.placed||(this.aspect !==av.aspect))){let B=[];
this.Weigh(B,null,L,ay,1,ap,O,av.aspect);
if((B.length===0)){return null;
}this.Best(B,ap,null);
(this.aspect=av.aspect);
=======
Hang(az,bb,aY,bc,aC,e){let $1,$2,$3,$4,$5,$6,$7;{let aV=aY.Box(bc.at,_3t,bc.size);
if((!this.placed||(this.aspect !==aY.aspect))){let ap=[];
this.Weigh(ap,null,az,bb,1,aV,aC,aY.aspect);
if((ap.length===0)){return null;
}this.Best(ap,aV,null);
(this.aspect=aY.aspect);
>>>>>>> 3edcce127
}
<<<<<<< HEAD
let bm=this.Keep(new _w().$new(($1=this.x,$2=bb.x,$3=bb.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + al)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bb.y,$6=bb.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bk)+ $4.gap))):$f($5 + $f($4.gap*$6))))),al,bk,bb,c,bh.aspect);
(this.pos=(this.placed?_5g(this.pos,bm,$f(1 - $f(Math.exp($f((-5)*q))))):bm));
||||||| merged common ancestors
let aA=this.Keep(new _m().$new(($1=this.x,$2=ap.x,$3=ap.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + L)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=ap.y,$6=ap.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + ay)+ $4.gap))):$f($5 + $f($4.gap*$6))))),L,ay,ap,O,av.aspect);
(this.pos=(this.placed?_2n(this.pos,aA,$f(1 - $f(Math.exp($f((-5)*Q))))):aA));
=======
let bd=this.Keep(new _r().$new(($1=this.x,$2=aV.x,$3=aV.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + az)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=aV.y,$6=aV.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bb)+ $4.gap))):$f($5 + $f($4.gap*$6))))),az,bb,aV,aC,aY.aspect);
(this.pos=(this.placed?_2w(this.pos,bd,$f(1 - $f(Math.exp($f((-5)*e))))):bd));
>>>>>>> 3edcce127
(this.placed=true);
<<<<<<< HEAD
let B=this.Keep(this.pos,al,bk,bb,c,bh.aspect);
return($7=new _y(),($7.x=B.x),($7.y=B.y),($7.w=al),($7.h=bk),($7.ahead=bb.ahead),($7.far=bb.far),($7.much=1),$7);
||||||| merged common ancestors
let N=this.Keep(this.pos,L,ay,ap,O,av.aspect);
return($7=new _o(),($7.x=N.x),($7.y=N.y),($7.w=L),($7.h=ay),($7.ahead=ap.ahead),($7.far=ap.far),($7.much=1),$7);
=======
let aB=this.Keep(this.pos,az,bb,aV,aC,aY.aspect);
return($7=new _t(),($7.x=aB.x),($7.y=aB.y),($7.w=az),($7.h=bb),($7.ahead=aV.ahead),($7.far=aV.far),($7.much=1),$7);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Keep(bm,al,bk,bb,bi,ba){let $1,$2,$3,$4,$5;{let bn=($1=$f($f($f(ba*0.5)- 0.03999999910593033)- al),((0>$1)?0:$1));
let bo=($2=$f(0.46000000834465027 - bk),((0>$2)?0:$2));
let bp=($3=new _y(),($3.x=_4u(bm.x,(-bn),bn)),($3.y=_4u(bm.y,(-bo),bo)),($3.w=al),($3.h=bk),$3);
if((_6b(bp,bi)<=0)){return new _w().$new(bp.x,bp.y);
}this.Rooms(al,bk,bb,bi,ba,bp);
let bc=Infinity;
let aM=new _w().$new(bp.x,bp.y);
for(let bq of this.xs){{for(let br of this.ys){{let bs=_6b(($4=new _y(),($4.x=bq),($4.y=br),($4.w=al),($4.h=bk),$4),bi);
let bf=$f($f($f(bs*4000)+((bs>0)?60:0))+ new _w().$new($f(bq - bp.x),$f(br - bp.y)).magnitude);
if((bf<bc)){($5=[bf,new _w().$new(bq,br)],(bc=$5[0]),(aM=$5[1]));
||||||| merged common ancestors
Keep(aA,L,ay,ap,aw,ao){let $1,$2,$3,$4,$5;{let aB=($1=$f($f($f(ao*0.5)- 0.03999999910593033)- L),((0>$1)?0:$1));
let aC=($2=$f(0.46000000834465027 - ay),((0>$2)?0:$2));
let aD=($3=new _o(),($3.x=_24(aA.x,(-aB),aB)),($3.y=_24(aA.y,(-aC),aC)),($3.w=L),($3.h=ay),$3);
if((_39(aD,aw)<=0)){return new _m().$new(aD.x,aD.y);
}this.Rooms(L,ay,ap,aw,ao,aD);
let aq=Infinity;
let aE=new _m().$new(aD.x,aD.y);
for(let aF of this.xs){{for(let aG of this.ys){{let aH=_39(($4=new _o(),($4.x=aF),($4.y=aG),($4.w=L),($4.h=ay),$4),aw);
let at=$f($f($f(aH*4000)+((aH>0)?60:0))+ new _m().$new($f(aF - aD.x),$f(aG - aD.y)).magnitude);
if((at<aq)){($5=[at,new _m().$new(aF,aG)],(aq=$5[0]),(aE=$5[1]));
=======
Keep(bd,az,bb,aV,aZ,aU){let $1,$2,$3,$4,$5;{let be=($1=$f($f($f(aU*0.5)- 0.03999999910593033)- az),((0>$1)?0:$1));
let bf=($2=$f(0.46000000834465027 - bb),((0>$2)?0:$2));
let bg=($3=new _t(),($3.x=_2b(bd.x,(-be),be)),($3.y=_2b(bd.y,(-bf),bf)),($3.w=az),($3.h=bb),$3);
if((_3i(bg,aZ)<=0)){return new _r().$new(bg.x,bg.y);
}this.Rooms(az,bb,aV,aZ,aU,bg);
let aW=Infinity;
let bh=new _r().$new(bg.x,bg.y);
for(let bi of this.xs){{for(let bj of this.ys){{let bk=_3i(($4=new _t(),($4.x=bi),($4.y=bj),($4.w=az),($4.h=bb),$4),aZ);
let aX=$f($f($f(bk*4000)+((bk>0)?60:0))+ new _r().$new($f(bi - bg.x),$f(bj - bg.y)).magnitude);
if((aX<aW)){($5=[aX,new _r().$new(bi,bj)],(aW=$5[0]),(bh=$5[1]));
>>>>>>> 3edcce127
}}
}
}}
<<<<<<< HEAD
return aM;
||||||| merged common ancestors
return aE;
=======
return bh;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
PlaceLine(A,bg,bh,bl,c,aA,q,U){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let al,bk,bt;(this.head=((this.placed&&(($1=_5w(bl.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_5o(this.head,bl.at,$f(1 - $f(Math.exp($f((-9)*q))))):bl.at));
let bb=bh.Box(this.head,_6k,bl.size);
let bi=c;
let bu=bh.Box(bl.at,_6j,$f(bl.size*1.1200000047683716));
(bu.much=3);
if((($f(Math.abs(bu.x)- bu.w)<$f(bh.aspect*0.5))&&($f(Math.abs(bu.y)- bu.h)<0.5))){bi.push(bu.$copy());
}let bj=($2=$at(_6g,_4v(aA,0,(_6g.length - 1|0))),_4u($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bb.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bh.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bh.aspect))||(this.size !==aA))){this.Choose(A,bg,bh,bb,bi,bj,U);
}($5=[aA,bh.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
||||||| merged common ancestors
PlaceLine(p,au,av,az,O,ad,Q,u){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let L,ay,aI;(this.head=((this.placed&&(($1=_2w(az.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_2v(this.head,az.at,$f(1 - $f(Math.exp($f((-9)*Q))))):az.at));
let ap=av.Box(this.head,_3i,az.size);
let aw=O;
let aJ=av.Box(az.at,_3h,$f(az.size*1.1200000047683716));
(aJ.much=3);
if((($f(Math.abs(aJ.x)- aJ.w)<$f(av.aspect*0.5))&&($f(Math.abs(aJ.y)- aJ.h)<0.5))){aw.push(aJ.$copy());
}let ax=($2=$at(_3e,_25(ad,0,(_3e.length - 1|0))),_24($f($f(0.05999999865889549*$2)/ $f($f(2*($3=ap.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*av.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==av.aspect))||(this.size !==ad))){this.Choose(p,au,av,ap,aw,ax,u);
}($5=[ad,av.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
=======
PlaceLine(af,h,aY,bc,aC,aL,e,ai){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let az,bb,bl;(this.head=((this.placed&&(($1=_35(bc.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_34(this.head,bc.at,$f(1 - $f(Math.exp($f((-9)*e))))):bc.at));
let aV=aY.Box(this.head,_3t,bc.size);
let aZ=aC;
let bm=aY.Box(bc.at,_3s,$f(bc.size*1.1200000047683716));
(bm.much=3);
if((($f(Math.abs(bm.x)- bm.w)<$f(aY.aspect*0.5))&&($f(Math.abs(bm.y)- bm.h)<0.5))){aZ.push(bm.$copy());
}let ba=($2=$at(_3p,_2c(aL,0,(_3p.length - 1|0))),_2b($f($f(0.05999999865889549*$2)/ $f($f(2*($3=aV.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*aY.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==aY.aspect))||(this.size !==aL))){this.Choose(af,h,aY,aV,aZ,ba,ai);
}($5=[aL,aY.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
>>>>>>> 3edcce127
if((this.block==null)){return null;
<<<<<<< HEAD
}($6=this.Sized(this.block,bj,this.share,bg,bh.aspect),(al=$6[0]),(bk=$6[1]),(bt=$6[2]));
(this.em=bt);
let bm=this.Keep(new _w().$new(($7=this.x,$8=bb.x,$9=bb.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + al)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bb.y,$12=bb.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bk)+ $10.gap))):$f($11 + $f($10.gap*$12))))),al,bk,bb,bi,bh.aspect);
if(!this.placed){(this.pos=bm);
||||||| merged common ancestors
}($6=this.Sized(this.block,ax,this.share,au,av.aspect),(L=$6[0]),(ay=$6[1]),(aI=$6[2]));
(this.em=aI);
let aA=this.Keep(new _m().$new(($7=this.x,$8=ap.x,$9=ap.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + L)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=ap.y,$12=ap.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + ay)+ $10.gap))):$f($11 + $f($10.gap*$12))))),L,ay,ap,aw,av.aspect);
if(!this.placed){(this.pos=aA);
=======
}($6=this.Sized(this.block,ba,this.share,h,aY.aspect),(az=$6[0]),(bb=$6[1]),(bl=$6[2]));
(this.em=bl);
let bd=this.Keep(new _r().$new(($7=this.x,$8=aV.x,$9=aV.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + az)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=aV.y,$12=aV.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bb)+ $10.gap))):$f($11 + $f($10.gap*$12))))),az,bb,aV,aZ,aY.aspect);
if(!this.placed){(this.pos=bd);
>>>>>>> 3edcce127
}(this.placed=true);
<<<<<<< HEAD
let bv=((_5k(bm,this.pos).magnitude<0.029999999329447746)?bm:_5g(this.pos,bm,$f(1 - $f(Math.exp($f((-14)*q))))));
(this.pos=this.Keep(bv,al,bk,bb,bi,bh.aspect));
return($13=new _y(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=al),($13.h=bk),($13.ahead=bb.ahead),($13.far=bb.far),($13.much=1),$13);
||||||| merged common ancestors
let aK=((_2r(aA,this.pos).magnitude<0.029999999329447746)?aA:_2n(this.pos,aA,$f(1 - $f(Math.exp($f((-14)*Q))))));
(this.pos=this.Keep(aK,L,ay,ap,aw,av.aspect));
return($13=new _o(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=L),($13.h=ay),($13.ahead=ap.ahead),($13.far=ap.far),($13.much=1),$13);
=======
let bn=((_30(bd,this.pos).magnitude<0.029999999329447746)?bd:_2w(this.pos,bd,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bn,az,bb,aV,aZ,aY.aspect));
return($13=new _t(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=az),($13.h=bb),($13.ahead=aV.ahead),($13.far=aV.far),($13.much=1),$13);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Rooms(al,bk,bb,bi,ba,bw){let $1;{let Y;const bx=(aY)=>{{this.xs.push(_4u(aY,(-bn),bn));
||||||| merged common ancestors
Rooms(L,ay,ap,aw,ao,aL){let $1;{let y;const aM=(am)=>{{this.xs.push(_24(am,(-aB),aB));
=======
Rooms(az,bb,aV,aZ,aU,bo){let $1;{let am;const bp=(aS)=>{{this.xs.push(_2b(aS,(-be),be));
>>>>>>> 3edcce127
return;
}
};
<<<<<<< HEAD
const by=(aY)=>{{this.ys.push(_4u(aY,(-bo),bo));
||||||| merged common ancestors
const aN=(am)=>{{this.ys.push(_24(am,(-aC),aC));
=======
const bq=(aS)=>{{this.ys.push(_2b(aS,(-bf),bf));
>>>>>>> 3edcce127
return;
}
};
<<<<<<< HEAD
const bz=(aU)=>{{{let be=(-1);
for(;(be<2);(be=(be + 2|0))){bx($f(aU.x + $f($f(be)*$f($f(aU.w + al)+ 0.012000000104308128))));
by($f(aU.y + $f($f(be)*$f($f(aU.h + bk)+ 0.012000000104308128))));
||||||| merged common ancestors
const aO=(ai)=>{{{let as_=(-1);
for(;(as_<2);(as_=(as_ + 2|0))){aM($f(ai.x + $f($f(as_)*$f($f(ai.w + L)+ 0.012000000104308128))));
aN($f(ai.y + $f($f(as_)*$f($f(ai.h + ay)+ 0.012000000104308128))));
=======
const br=(N)=>{{{let L=(-1);
for(;(L<2);(L=(L + 2|0))){bp($f(N.x + $f($f(L)*$f($f(N.w + az)+ 0.012000000104308128))));
bq($f(N.y + $f($f(L)*$f($f(N.h + bb)+ 0.012000000104308128))));
>>>>>>> 3edcce127
}
}
return;
}
};
<<<<<<< HEAD
let bn=$f($f($f(ba*0.5)- 0.03999999910593033)- al);
let bo=$f(0.46000000834465027 - bk);
||||||| merged common ancestors
let aB=$f($f($f(ao*0.5)- 0.03999999910593033)- L);
let aC=$f(0.46000000834465027 - ay);
=======
let be=$f($f($f(aU*0.5)- 0.03999999910593033)- az);
let bf=$f(0.46000000834465027 - bb);
>>>>>>> 3edcce127
(this.xs.length=0);
(this.ys.length=0);
<<<<<<< HEAD
if(((bn<0)||(bo<0))){return;
}bz(bb);
bx(bb.x);
by($f(bb.y - $f(0.6000000238418579*bb.h)));
by(bb.y);
by($f(bb.y + $f(0.5*bb.h)));
for(let aU of bi){{bz(aU);
||||||| merged common ancestors
if(((aB<0)||(aC<0))){return;
}aO(ap);
aM(ap.x);
aN($f(ap.y - $f(0.6000000238418579*ap.h)));
aN(ap.y);
aN($f(ap.y + $f(0.5*ap.h)));
for(let ai of aw){{aO(ai);
=======
if(((be<0)||(bf<0))){return;
}br(aV);
bp(aV.x);
bq($f(aV.y - $f(0.6000000238418579*aV.h)));
bq(aV.y);
bq($f(aV.y + $f(0.5*aV.h)));
for(let N of aZ){{br(N);
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
if(($1=bw,($1 !=null&&((Y=$1),true)))){bx(Y.x);
by(Y.y);
||||||| merged common ancestors
if(($1=aL,($1 !=null&&((y=$1),true)))){aM(y.x);
aN(y.y);
=======
if(($1=bo,($1 !=null&&((am=$1),true)))){bp(am.x);
bq(am.y);
>>>>>>> 3edcce127
}
<<<<<<< HEAD
{let bd=(-2);
for(;(bd<3);(bd=(bd + 1|0))){bx($f($f($f(bd)*0.5)*bn));
by($f($f($f(bd)*0.5)*bo));
||||||| merged common ancestors
{let ar=(-2);
for(;(ar<3);(ar=(ar + 1|0))){aM($f($f($f(ar)*0.5)*aB));
aN($f($f($f(ar)*0.5)*aC));
=======
{let T=(-2);
for(;(T<3);(T=(T + 1|0))){bp($f($f($f(T)*0.5)*be));
bq($f($f($f(T)*0.5)*bf));
>>>>>>> 3edcce127
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
<<<<<<< HEAD
Sized(aU,bj,bd,bg,ba){let $1,$2,$3;{let bt=$f(($3=($1=$f(bj*bd),$2=$f($f($f(ba - 0.07999999821186066)/ $f(aU.wide + $f(2*this.hem)))*bg),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ bg);
return [$f($f($f(aU.wide*0.5)+ this.hem)*bt),$f($f($f($f($f(aU.lines)*1.2400000095367432)*0.5)+ this.hem)*bt),bt];
||||||| merged common ancestors
Sized(ai,ax,ar,au,ao){let $1,$2,$3;{let aI=$f(($3=($1=$f(ax*ar),$2=$f($f($f(ao - 0.07999999821186066)/ $f(ai.wide + $f(2*this.hem)))*au),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ au);
return [$f($f($f(ai.wide*0.5)+ this.hem)*aI),$f($f($f($f($f(ai.lines)*1.2400000095367432)*0.5)+ this.hem)*aI),aI];
=======
Sized(N,ba,T,h,aU){let $1,$2,$3;{let bl=$f(($3=($1=$f(ba*T),$2=$f($f($f(aU - 0.07999999821186066)/ $f(N.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(N.wide*0.5)+ this.hem)*bl),$f($f($f($f($f(N.lines)*1.2400000095367432)*0.5)+ this.hem)*bl),bl];
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
Weigh(ab,aU,al,bk,bd,bb,bi,ba){let $1,$2,$3;{this.Rooms(al,bk,bb,bi,ba,null);
for(let bq of this.xs){{for(let br of this.ys){{let B=($1=new _y(),($1.x=bq),($1.y=br),($1.w=al),($1.h=bk),($1.ahead=bb.ahead),($1.far=bb.far),$1);
let bs=_6b(B,bi);
let be=(($f(bq - al)>=$f(bb.x + bb.w))?1:(($f(bq + al)<=$f(bb.x - bb.w))?(-1):0));
let aF=($f(br + bk)<=$f(bb.y - $f(bb.h*0.5)));
let bp=(bb.far<1.7000000476837158);
let bf=$f($f($f($f($f($f($f($f($f($f($f(bs*4000)+((bs>0)?60:0))+ $f(B.Apart(bb)*7))+ $f(($2=$f($f(2*al)- $f(ba*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((aU==null)?0:$f($f($f(($3=(aU.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(aU.uneven*0.30000001192092896))))+ $f($f(1 - bd)*3))+((be !==0)?$f(Math.abs($f(br - bb.y))*0.800000011920929):(aF?0.1599999964237213:0.10000000149011612)))+(((bp&&(be===0))&&!aF)?6:0))+(((bp&&(be !==0))&&($f(br - bk)>bb.y))?2:0))-(((be !==0)&&(((bb.x>0)?(-1):1)===be))?0.05000000074505806:0))+ $f(Math.abs(bq)*0.05000000074505806));
ab.push([bf,B,aU,bd,be]);
||||||| merged common ancestors
Weigh(B,ai,L,ay,ar,ap,aw,ao){let $1,$2,$3;{this.Rooms(L,ay,ap,aw,ao,null);
for(let aF of this.xs){{for(let aG of this.ys){{let N=($1=new _o(),($1.x=aF),($1.y=aG),($1.w=L),($1.h=ay),($1.ahead=ap.ahead),($1.far=ap.far),$1);
let aH=_39(N,aw);
let as_=(($f(aF - L)>=$f(ap.x + ap.w))?1:(($f(aF + L)<=$f(ap.x - ap.w))?(-1):0));
let aP=($f(aG + ay)<=$f(ap.y - $f(ap.h*0.5)));
let aD=(ap.far<1.7000000476837158);
let at=$f($f($f($f($f($f($f($f($f($f($f(aH*4000)+((aH>0)?60:0))+ $f(N.Apart(ap)*7))+ $f(($2=$f($f(2*L)- $f(ao*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((ai==null)?0:$f($f($f(($3=(ai.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(ai.uneven*0.30000001192092896))))+ $f($f(1 - ar)*3))+((as_ !==0)?$f(Math.abs($f(aG - ap.y))*0.800000011920929):(aP?0.1599999964237213:0.10000000149011612)))+(((aD&&(as_===0))&&!aP)?6:0))+(((aD&&(as_ !==0))&&($f(aG - ay)>ap.y))?2:0))-(((as_ !==0)&&(((ap.x>0)?(-1):1)===as_))?0.05000000074505806:0))+ $f(Math.abs(aF)*0.05000000074505806));
B.push([at,N,ai,ar,as_]);
=======
Weigh(ap,N,az,bb,T,aV,aZ,aU){let $1,$2,$3;{this.Rooms(az,bb,aV,aZ,aU,null);
for(let bi of this.xs){{for(let bj of this.ys){{let aB=($1=new _t(),($1.x=bi),($1.y=bj),($1.w=az),($1.h=bb),($1.ahead=aV.ahead),($1.far=aV.far),$1);
let bk=_3i(aB,aZ);
let L=(($f(bi - az)>=$f(aV.x + aV.w))?1:(($f(bi + az)<=$f(aV.x - aV.w))?(-1):0));
let bs=($f(bj + bb)<=$f(aV.y - $f(aV.h*0.5)));
let bg=(aV.far<1.7000000476837158);
let aX=$f($f($f($f($f($f($f($f($f($f($f(bk*4000)+((bk>0)?60:0))+ $f(aB.Apart(aV)*7))+ $f(($2=$f($f(2*az)- $f(aU*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((N==null)?0:$f($f($f(($3=(N.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(N.uneven*0.30000001192092896))))+ $f($f(1 - T)*3))+((L !==0)?$f(Math.abs($f(bj - aV.y))*0.800000011920929):(bs?0.1599999964237213:0.10000000149011612)))+(((bg&&(L===0))&&!bs)?6:0))+(((bg&&(L !==0))&&($f(bj - bb)>aV.y))?2:0))-(((L !==0)&&(((aV.x>0)?(-1):1)===L))?0.05000000074505806:0))+ $f(Math.abs(bi)*0.05000000074505806));
ap.push([aX,aB,N,T,L]);
>>>>>>> 3edcce127
}
}
}}
}
}
}
<<<<<<< HEAD
class _14{
||||||| merged common ancestors
class _u{
=======
class _z{
>>>>>>> 3edcce127
constructor(){this.gap=0;this.s=0;}
<<<<<<< HEAD
$copy(){const o=new _14();o.gap=this.gap;o.s=this.s;return o;}
||||||| merged common ancestors
$copy(){const o=new _u();o.gap=this.gap;o.s=this.s;return o;}
=======
$copy(){const o=new _z();o.gap=this.gap;o.s=this.s;return o;}
>>>>>>> 3edcce127
$set(o){this.gap=o.gap;this.s=o.s;}
<<<<<<< HEAD
At(bA,aU,bB){{return((this.s !==0)?$f(aU + $f($f(this.s)*$f($f(bB + bA)+ this.gap))):$f(aU + $f(this.gap*bB)));
||||||| merged common ancestors
At(aQ,ai,aR){{return((this.s !==0)?$f(ai + $f($f(this.s)*$f($f(aR + aQ)+ this.gap))):$f(ai + $f(this.gap*aR)));
=======
At(bt,N,bu){{return((this.s !==0)?$f(N + $f($f(this.s)*$f($f(bu + bt)+ this.gap))):$f(N + $f(this.gap*bu)));
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
class _15{
constructor(){this.ahead=new _x();this.aspect=0;this.eye=new _x();this.right=new _x();this.tall=0;this.up=new _x();}
$copy(){const o=new _15();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
||||||| merged common ancestors
class _v{
constructor(){this.ahead=new _n();this.aspect=0;this.eye=new _n();this.right=new _n();this.tall=0;this.up=new _n();}
$copy(){const o=new _v();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
=======
class _10{
constructor(){this.ahead=new _s();this.aspect=0;this.eye=new _s();this.right=new _s();this.tall=0;this.up=new _s();}
$copy(){const o=new _10();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
>>>>>>> 3edcce127
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
<<<<<<< HEAD
Box(B,bA,aA){let $1,$2,$3,$4,$5;{let bC=_5w(B,this.eye);
let bD=_5n(bC,this.ahead);
let ay=_5n(bC,this.right);
let aW=_5n(bC,this.up);
let bd=$f(aA / $f($f(2*this.tall)*($1=$f(bD - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let aU=($2=new _y(),($2.w=$f(bA.x*bd)),($2.h=$f(bA.y*bd)),($2.ahead=bD),($2.far=$f(Math.sqrt($f($f($f(bC.x*bC.x)+ $f(bC.y*bC.y))+ $f(bC.z*bC.z))))),($2.much=1),$2);
if((bD>0.11999999731779099)){($3=[$f(ay / $f($f(bD*2)*this.tall)),$f(aW / $f($f(bD*2)*this.tall))],(aU.x=$3[0]),(aU.y=$3[1]));
}else{($4=[((ay<0)?(-9):9),_4u($f(aW / $f($f(($5=Math.abs(ay),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aU.x=$4[0]),(aU.y=$4[1]));
}return aU;
||||||| merged common ancestors
Box(N,aQ,ad){let $1,$2,$3,$4,$5;{let aS=_2w(N,this.eye);
let aT=_2u(aS,this.ahead);
let ab=_2u(aS,this.right);
let al=_2u(aS,this.up);
let ar=$f(ad / $f($f(2*this.tall)*($1=$f(aT - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let ai=($2=new _o(),($2.w=$f(aQ.x*ar)),($2.h=$f(aQ.y*ar)),($2.ahead=aT),($2.far=$f(Math.sqrt($f($f($f(aS.x*aS.x)+ $f(aS.y*aS.y))+ $f(aS.z*aS.z))))),($2.much=1),$2);
if((aT>0.11999999731779099)){($3=[$f(ab / $f($f(aT*2)*this.tall)),$f(al / $f($f(aT*2)*this.tall))],(ai.x=$3[0]),(ai.y=$3[1]));
}else{($4=[((ab<0)?(-9):9),_24($f(al / $f($f(($5=Math.abs(ab),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(ai.x=$4[0]),(ai.y=$4[1]));
}return ai;
=======
Box(aB,bt,aL){let $1,$2,$3,$4,$5;{let bv=_35(aB,this.eye);
let R=_33(bv,this.ahead);
let z=_33(bv,this.right);
let aR=_33(bv,this.up);
let T=$f(aL / $f($f(2*this.tall)*($1=$f(R - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let N=($2=new _t(),($2.w=$f(bt.x*T)),($2.h=$f(bt.y*T)),($2.ahead=R),($2.far=$f(Math.sqrt($f($f($f(bv.x*bv.x)+ $f(bv.y*bv.y))+ $f(bv.z*bv.z))))),($2.much=1),$2);
if((R>0.11999999731779099)){($3=[$f(z / $f($f(R*2)*this.tall)),$f(aR / $f($f(R*2)*this.tall))],(N.x=$3[0]),(N.y=$3[1]));
}else{($4=[((z<0)?(-9):9),_2b($f(aR / $f($f(($5=Math.abs(z),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(N.x=$4[0]),(N.y=$4[1]));
}return N;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bE,bF,bG,T,bH,ba){let $1;{($1=[bE,bF,bG,T,bH,ba],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
||||||| merged common ancestors
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(aU,aV,aW,t,aX,ao){let $1;{($1=[aU,aV,aW,t,aX,ao],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
=======
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bw,bx,by,C,bz,aU){let $1;{($1=[bw,bx,by,C,bz,aU],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
>>>>>>> 3edcce127
}
return this;}
}
<<<<<<< HEAD
function _16(ay,bA){{return _4u(ay,(-bA),bA);
}
}
function _17(bI,bJ,bK){{return(bI?bJ:bK);
}
}
function _18(bL,bM,q){{(bM.v=$f(bM.v + $f($f($f((-bL.v)*180)- $f(bM.v*16))*q)));
(bL.v=$f(bL.v + $f(bM.v*q)));
}
}
function _19(B,bN,m){{let aE=new _w().$new($f(B.x - bN.x),$f(B.z - bN.z));
let bO=$f(Math.atan2(aE.x,aE.y));
let bc=$f(aE.magnitude + 0.03999999910593033);
{let bd=0;
for(;(bd<2);(bd=(bd + 1|0))){for(let aV of _6d){{let bb=_5h(new _w().$new($f(Math.sin($f(bO + aV))),$f(Math.cos($f(bO + aV)))),((bd===0)?0.44999998807907104:0.30000001192092896));
if((((_5i(aE,bb).magnitude>bc)&&m($f(B.x + $f(bb.x*0.5)),$f(B.z + $f(bb.y*0.5))))&&m($f(B.x + bb.x),$f(B.z + bb.y)))){return bb;
||||||| merged common ancestors
function _w(N,aY,aZ){{let ba=new _m().$new($f(N.x - aY.x),$f(N.z - aY.z));
let bb=$f(Math.atan2(ba.x,ba.y));
let aq=$f(ba.magnitude + 0.03999999910593033);
{let ar=0;
for(;(ar<2);(ar=(ar + 1|0))){for(let aj of _3b){{let ap=_2o(new _m().$new($f(Math.sin($f(bb + aj))),$f(Math.cos($f(bb + aj)))),((ar===0)?0.44999998807907104:0.30000001192092896));
if((((_2p(ba,ap).magnitude>aq)&&aZ($f(N.x + $f(ap.x*0.5)),$f(N.z + $f(ap.y*0.5))))&&aZ($f(N.x + ap.x),$f(N.z + ap.y)))){return ap;
=======
function _11(aB,bA,bB){{let bC=new _r().$new($f(aB.x - bA.x),$f(aB.z - bA.z));
let bD=$f(Math.atan2(bC.x,bC.y));
let aW=$f(bC.magnitude + 0.03999999910593033);
{let T=0;
for(;(T<2);(T=(T + 1|0))){for(let M of _3k){{let aV=_2x(new _r().$new($f(Math.sin($f(bD + M))),$f(Math.cos($f(bD + M)))),((T===0)?0.44999998807907104:0.30000001192092896));
if((((_2y(bC,aV).magnitude>aW)&&bB($f(aB.x + $f(aV.x*0.5)),$f(aB.z + $f(aV.y*0.5))))&&bB($f(aB.x + aV.x),$f(aB.z + aV.y)))){return aV;
>>>>>>> 3edcce127
}}
}
}}
return null;
}
}
<<<<<<< HEAD
function _1a(B,bP,bQ,bN){{let O=new _w().$new($f(bN.x - B.x),$f(bN.z - B.z));
let bR=O.magnitude;
if(((((bR>2.3499999046325684)||(Math.abs($f(bN.y - B.y))>1.600000023841858))||(_5f(O,bP)<=0))||(Math.abs($f($f(O.x*bP.y)- $f(O.y*bP.x)))>=0.8999999761581421))){return 1;
}return _4w($f($f($f(bR - 1.2000000476837158)- $f(bQ*0.029999999329447746))/ 0.5499999523162842));
||||||| merged common ancestors
function _x(N,bc,bd,aY){{let l=new _m().$new($f(aY.x - N.x),$f(aY.z - N.z));
let be=l.magnitude;
if(((((be>2.3499999046325684)||(Math.abs($f(aY.y - N.y))>1.600000023841858))||(_2m(l,bc)<=0))||(Math.abs($f($f(l.x*bc.y)- $f(l.y*bc.x)))>=0.8999999761581421))){return 1;
}return _26($f($f($f(be - 1.2000000476837158)- $f(bd*0.029999999329447746))/ 0.5499999523162842));
=======
function _12(aB,bE,bF,bA){{let x=new _r().$new($f(bA.x - aB.x),$f(bA.z - aB.z));
let bG=x.magnitude;
if(((((bG>2.3499999046325684)||(Math.abs($f(bA.y - aB.y))>1.600000023841858))||(_2v(x,bE)<=0))||(Math.abs($f($f(x.x*bE.y)- $f(x.y*bE.x)))>=0.8999999761581421))){return 1;
}return _2d($f($f($f(bG - 1.2000000476837158)- $f(bF*0.029999999329447746))/ 0.5499999523162842));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1b(x){{return(x<2);
}
}
function _1c(v,w){{return((Math.abs(v)<0.10000000149011612)?0:((w>32)?(-v):v));
}
}
function _1d(aw,z,bS,B){{let bQ=(bS?aw.upLaden:aw.up);
if((z<0)){(bQ=$f(bQ*aw.downTimesAsFast));
}return((aw.pullsAtEachRung<=0)?bQ:$f(bQ*$f(1 - $f(aw.pullsAtEachRung*$f(Math.cos($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732)))))));
}
}
function _1e(bT,Y,bU,bV){let $2,$3,$4;{const bW=()=>{let $1;{return $f(Y.syllable*$f(1 + $f(Y.spread*$f($f(2*bV(($1=bX,(bX=($1 + 1|0)),$1)))- 1))));
||||||| merged common ancestors
function _y(bf,y,bg,bh){let $2,$3,$4;{const bi=()=>{let $1;{return $f(y.syllable*$f(1 + $f(y.spread*$f($f(2*bh(($1=bj,(bj=($1 + 1|0)),$1)))- 1))));
=======
function _13(z,aR,A,bH){{{let bb=((((Math.imul((z>>>0),374761393)>>>0)+(Math.imul((aR>>>0),668265263)>>>0)>>>0)+(Math.imul((A>>>0),2147483647)>>>0)>>>0)+(Math.imul((bH>>>0),2246822519)>>>0)>>>0);
(bb=(Math.imul(((bb ^(bb>>>13))>>>0),1274126177)>>>0));
(bb=((bb ^(bb>>>16))>>>0));
(bb=(Math.imul(((bb ^(bb>>>15))>>>0),2246822519)>>>0));
(bb=((bb ^(bb>>>13))>>>0));
return $f($f(((bb&16777215)>>>0))/ 16777215);
}
}
}
function _14(bI,am,bJ,bK){let $2,$3,$4;{const bL=()=>{let $1;{return $f(am.syllable*$f(1 + $f(am.spread*$f($f(2*bK(($1=bM,(bM=($1 + 1|0)),$1)))- 1))));
>>>>>>> 3edcce127
}
};
<<<<<<< HEAD
let bY=[];
let g=Y.before;
let bX=0;
{let bd=0;
for(;(bd<$i(Y.lead));(bd=(bd + 1|0))){let bZ=bW();
bY.push(($2=new _b(),($2.at=g),($2.seconds=bZ),($2.pitch=bU),($2.loud=$f(Y.loud*0.5)),$2));
(g=$f(g + bZ));
||||||| merged common ancestors
let bk=[];
let bl=y.before;
let bj=0;
{let ar=0;
for(;(ar<$i(y.lead));(ar=(ar + 1|0))){let bm=bi();
bk.push(($2=new _4(),($2.at=bl),($2.seconds=bm),($2.pitch=bg),($2.loud=$f(y.loud*0.5)),$2));
(bl=$f(bl + bm));
=======
let bN=[];
let bO=am.before;
let bM=0;
{let T=0;
for(;(T<$i(am.lead));(T=(T + 1|0))){let bP=bL();
bN.push(($2=new _8(),($2.at=bO),($2.seconds=bP),($2.pitch=bJ),($2.loud=$f(am.loud*0.5)),$2));
(bO=$f(bO + bP));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
if((Y.lead>0)){(g=$f(g + Y.leadGap));
}let ca=_1h(bT);
let cb=0;
{let cc=0;
for(;(cc<ca.length);(cc=(cc + 1|0))){let cd,ce;($3=$at(ca,cc),(cd=$3[0]),(ce=$3[1]));
let cf=0;
for(let al of cd){{(cf=(cf + _1j(al)|0));
||||||| merged common ancestors
if((y.lead>0)){(bl=$f(bl + y.leadGap));
}let bn=_11(bf);
let bo=0;
{let bp=0;
for(;(bp<bn.length);(bp=(bp + 1|0))){let bq,br;($3=$at(bn,bp),(bq=$3[0]),(br=$3[1]));
let bs=0;
for(let L of bq){{(bs=(bs + _13(L)|0));
=======
if((am.lead>0)){(bO=$f(bO + am.leadGap));
}let bQ=_17(bI);
let bR=0;
{let bS=0;
for(;(bS<bQ.length);(bS=(bS + 1|0))){let bT,bU;($3=$at(bQ,bS),(bT=$3[0]),(bU=$3[1]));
let bV=0;
for(let az of bT){{(bV=(bV + _19(az)|0));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
let B=0;
{let cg=0;
for(;(cg<cd.length);(cg=(cg + 1|0))){let ch=_1j($at(cd,cg));
let ci=_1i($at(cd,cg));
let cj=((ch===1)&&_1f($at(cd,cg)));
{let bd=0;
for(;(bd<ch);(bd=(bd + 1|0)),(B=(B + 1|0))){let bZ=bW();
let ck=((Y.stress==="first")?(bd===0):((Y.stress==="last")?(bd===(ch - 1|0)):false));
let cl=((cf - 1|0)- B|0);
let w=bU;
if((ce&&(cl<2))){(w=$f(w + $f($f(Y.question*$f((2 - cl|0)))/ 2)));
}else{if((!ce&&(cl<3))){(w=$f(w + $f($f(Y.fall*$f((3 - cl|0)))/ 3)));
}}let cm=$f($f(Y.loud*((ck||(Y.stress==="even"))?1:0.75))*((Math.imul(B,2)>=cf)?Y.second:1));
bY.push(($4=new _b(),($4.at=g),($4.seconds=bZ),($4.pitch=w),($4.loud=cm),($4.stressed=ck),($4.small=cj),($4.ends=(cl===0)),($4.word=cb),($4.sentence=cc),($4.onset=$at(ci,bd)[0]),($4.vowel=$at(ci,bd)[1]),$4));
(g=$f(g + bZ));
||||||| merged common ancestors
let N=0;
{let bt=0;
for(;(bt<bq.length);(bt=(bt + 1|0))){let bu=_13($at(bq,bt));
let bv=_12($at(bq,bt));
let bw=((bu===1)&&_z($at(bq,bt)));
{let ar=0;
for(;(ar<bu);(ar=(ar + 1|0)),(N=(N + 1|0))){let bm=bi();
let bx=((y.stress==="first")?(ar===0):((y.stress==="last")?(ar===(bu - 1|0)):false));
let by=((bs - 1|0)- N|0);
let bz=bg;
if((br&&(by<2))){(bz=$f(bz + $f($f(y.question*$f((2 - by|0)))/ 2)));
}else{if((!br&&(by<3))){(bz=$f(bz + $f($f(y.fall*$f((3 - by|0)))/ 3)));
}}let bA=$f($f(y.loud*((bx||(y.stress==="even"))?1:0.75))*((Math.imul(N,2)>=bs)?y.second:1));
bk.push(($4=new _4(),($4.at=bl),($4.seconds=bm),($4.pitch=bz),($4.loud=bA),($4.stressed=bx),($4.small=bw),($4.ends=(by===0)),($4.word=bo),($4.sentence=bp),($4.onset=$at(bv,ar)[0]),($4.vowel=$at(bv,ar)[1]),$4));
(bl=$f(bl + bm));
=======
let aB=0;
{let bW=0;
for(;(bW<bT.length);(bW=(bW + 1|0))){let bX=_19($at(bT,bW));
let bY=_18($at(bT,bW));
let bZ=((bX===1)&&_15($at(bT,bW)));
{let T=0;
for(;(T<bX);(T=(T + 1|0)),(aB=(aB + 1|0))){let bP=bL();
let ca=((am.stress==="first")?(T===0):((am.stress==="last")?(T===(bX - 1|0)):false));
let cb=((bV - 1|0)- aB|0);
let cc=bJ;
if((bU&&(cb<2))){(cc=$f(cc + $f($f(am.question*$f((2 - cb|0)))/ 2)));
}else{if((!bU&&(cb<3))){(cc=$f(cc + $f($f(am.fall*$f((3 - cb|0)))/ 3)));
}}let cd=$f($f(am.loud*((ca||(am.stress==="even"))?1:0.75))*((Math.imul(aB,2)>=bV)?am.second:1));
bN.push(($4=new _8(),($4.at=bO),($4.seconds=bP),($4.pitch=cc),($4.loud=cd),($4.stressed=ca),($4.small=bZ),($4.ends=(cb===0)),($4.word=bR),($4.sentence=bS),($4.onset=$at(bY,T)[0]),($4.vowel=$at(bY,T)[1]),$4));
(bO=$f(bO + bP));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
(cb=(cb + 1|0));
if((cg<(cd.length - 1|0))){(g=$f(g + Y.wordGap));
if(_47($at(cd,cg))){(g=$f(g + Y.afterNumber));
||||||| merged common ancestors
(bo=(bo + 1|0));
if((bt<(bq.length - 1|0))){(bl=$f(bl + y.wordGap));
if(_1h($at(bq,bt))){(bl=$f(bl + y.afterNumber));
=======
(bR=(bR + 1|0));
if((bW<(bT.length - 1|0))){(bO=$f(bO + am.wordGap));
if(_1o($at(bT,bW))){(bO=$f(bO + am.afterNumber));
>>>>>>> 3edcce127
}}
}
}
<<<<<<< HEAD
if((cc<(ca.length - 1|0))){(g=$f(g + Y.sentenceGap));
||||||| merged common ancestors
if((bp<(bn.length - 1|0))){(bl=$f(bl + y.sentenceGap));
=======
if((bS<(bQ.length - 1|0))){(bO=$f(bO + am.sentenceGap));
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
return bY;
||||||| merged common ancestors
return bk;
=======
return bN;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1f(cn){{return Murmur_smallWords.has($trim($lower(cn),[46,44,63,33,59,58,39]));
||||||| merged common ancestors
function _z(bB){{return Murmur_smallWords.has($trim($lower(bB),[46,44,63,33,59,58,39]));
=======
function _15(ce){{return Murmur_smallWords.has($trim($lower(ce),[46,44,63,33,59,58,39]));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1g(bY){let $1;{return((bY.length===0)?0:($1=$at(bY,(bY.length - 1|0)),$f($1.at + $1.seconds)));
||||||| merged common ancestors
function _10(bk){let $1;{return((bk.length===0)?0:($1=$at(bk,(bk.length - 1|0)),$f($1.at + $1.seconds)));
=======
function _16(bN){let $1;{return((bN.length===0)?0:($1=$at(bN,(bN.length - 1|0)),$f($1.at + $1.seconds)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1h(co){{let ab=[];
let bT=[];
for(let cp of co.split($char(32))){{if((cp.length===0)){continue;
}if((_1j(cp)>0)){bT.push(cp);
}let cq=$code(cp,(cp.length - 1|0));
if((((cq===46)||(cq===63))||(cq===33))){if((bT.length>0)){ab.push([bT,(cq===63)]);
}(bT=[]);
||||||| merged common ancestors
function _11(bC){{let B=[];
let bf=[];
for(let bD of bC.split($char(32))){{if((bD.length===0)){continue;
}if((_13(bD)>0)){bf.push(bD);
}let bE=$code(bD,(bD.length - 1|0));
if((((bE===46)||(bE===63))||(bE===33))){if((bf.length>0)){B.push([bf,(bE===63)]);
}(bf=[]);
=======
function _17(cf){{let ap=[];
let bI=[];
for(let cg of cf.split($char(32))){{if((cg.length===0)){continue;
}if((_19(cg)>0)){bI.push(cg);
}let ch=$code(cg,(cg.length - 1|0));
if((((ch===46)||(ch===63))||(ch===33))){if((bI.length>0)){ap.push([bI,(ch===63)]);
}(bI=[]);
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
if((bT.length>0)){ab.push([bT,false]);
}return ab;
||||||| merged common ancestors
if((bf.length>0)){B.push([bf,false]);
}return B;
=======
if((bI.length>0)){ap.push([bI,false]);
}return ap;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1i(cn){{let ab=[];
for(let cr of $lower(cn).split($char(45))){{let bm=_1j(cr);
let aE=ab.length;
let cs=32;
let e=32;
for(let ct of $chars(cr)){{if(!$letter(ct)){continue;
}if(("aeiouy".indexOf($char(ct))<0)){(cs=ct);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ab.length - aE|0)<bm)){ab.push([cs,ct]);
}(cs=32);
||||||| merged common ancestors
function _12(bB){{let B=[];
for(let bF of $lower(bB).split($char(45))){{let aA=_13(bF);
let ba=B.length;
let bG=32;
let bH=32;
for(let bI of $chars(bF)){{if(!$letter(bI)){continue;
}if(("aeiouy".indexOf($char(bI))<0)){(bG=bI);
}else{if(("aeiouy".indexOf($char(bH))<0)){if(((B.length - ba|0)<aA)){B.push([bG,bI]);
}(bG=32);
=======
function _18(ce){{let ap=[];
for(let ci of $lower(ce).split($char(45))){{let bd=_19(ci);
let bC=ap.length;
let cj=32;
let ck=32;
for(let K of $chars(ci)){{if(!$letter(K)){continue;
}if(("aeiouy".indexOf($char(K))<0)){(cj=K);
}else{if(("aeiouy".indexOf($char(ck))<0)){if(((ap.length - bC|0)<bd)){ap.push([cj,K]);
}(cj=32);
>>>>>>> 3edcce127
}
<<<<<<< HEAD
}(e=ct);
||||||| merged common ancestors
}(bH=bI);
=======
}(ck=K);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
{while((((ab.length - aE|0)<bm))){ab.push([cs,101]);
||||||| merged common ancestors
{while((((B.length - ba|0)<aA))){B.push([bG,101]);
=======
{while((((ap.length - bC|0)<bd))){ap.push([cj,101]);
>>>>>>> 3edcce127
}}
}
}
<<<<<<< HEAD
return ab;
||||||| merged common ancestors
return B;
=======
return ap;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1j(cn){{let bX=0;
for(let cr of $lower(cn).split($char(45))){{let cu=0;
let cv=0;
let cw=false;
for(let ct of $chars(cr)){{if(!$letter(ct)){continue;
}(cv=(cv + 1|0));
let aY=("aeiouy".indexOf($char(ct))>=0);
if((aY&&!cw)){(cu=(cu + 1|0));
}(cw=aY);
||||||| merged common ancestors
function _13(bB){{let bj=0;
for(let bF of $lower(bB).split($char(45))){{let bJ=0;
let bK=0;
let bL=false;
for(let bI of $chars(bF)){{if(!$letter(bI)){continue;
}(bK=(bK + 1|0));
let am=("aeiouy".indexOf($char(bI))>=0);
if((am&&!bL)){(bJ=(bJ + 1|0));
}(bL=am);
=======
function _19(ce){{let bM=0;
for(let ci of $lower(ce).split($char(45))){{let cl=0;
let cm=0;
let cn=false;
for(let K of $chars(ci)){{if(!$letter(K)){continue;
}(cm=(cm + 1|0));
let aS=("aeiouy".indexOf($char(K))>=0);
if((aS&&!cn)){(cl=(cl + 1|0));
}(cn=aS);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
if((cv===0)){continue;
}let cx=$text($chars(cr).filter((v)=>$letter(v)));
if((((cu>1)&&cx.endsWith("e"))&&!cx.endsWith("le"))){(cu=(cu - 1|0));
}(bX=(bX + Math.max(1,cu)|0));
||||||| merged common ancestors
if((bK===0)){continue;
}let bM=$text($chars(bF).filter((v)=>$letter(v)));
if((((bJ>1)&&bM.endsWith("e"))&&!bM.endsWith("le"))){(bJ=(bJ - 1|0));
}(bj=(bj + Math.max(1,bJ)|0));
=======
if((cm===0)){continue;
}let co=$text($chars(ci).filter((v)=>$letter(v)));
if((((cl>1)&&co.endsWith("e"))&&!co.endsWith("le"))){(cl=(cl - 1|0));
}(bM=(bM + Math.max(1,cl)|0));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
return bX;
||||||| merged common ancestors
return bj;
=======
return bM;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1k(cy){{let aw=new _8();
if(!cy){return aw;
}let av=new _0();
(aw.up=av.ladderUp);
(aw.upLaden=av.ladderUpLaden);
(aw.downTimesAsFast=av.ladderDownTimesAsFast);
(aw.pullsAtEachRung=av.ladderPullsAtEachRung);
return aw;
||||||| merged common ancestors
function _14(a,b,c,d,g,j){{if((((a<=0)||(b<a))||(d>0))){return 1;
}return((c>=a)?(Number.isNaN(g)?30:_24(g,4,60)):j);
=======
function _1a(m,n,o,p,s,v){{if((((m<=0)||(n<m))||(p>0))){return 1;
}return((o>=m)?(Number.isNaN(s)?30:_2b(s,4,60)):v);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1l(bg,cz){{return $f($f(4*bg)/ cz);
||||||| merged common ancestors
function _15(br){{return(Number.isNaN(br)?30:_24(br,4,60));
=======
function _1b(bU){{return(Number.isNaN(bU)?30:_2b(bU,4,60));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1m(cy){let $1;{let bX=new _1();
if(!cy){return bX;
}let av=new _0();
(bX.walkPace=av.walkPace);
(bX.runTimesAsFast=av.runTimesAsFast);
(bX.startsIn=av.startsIn);
(bX.stopsIn=av.stopsIn);
(bX.turnsRoundIn=av.turnsRoundIn);
(bX.jumpSpeed=$f($f(4*av.jumpHigh)/ av.jumpHangs));
(bX.fallsBy=($1=av.jumpHangs,$f($f(8*av.jumpHigh)/ $f($1*$1))));
(bX.jumpLateBy=av.jumpLateBy);
(bX.jumpEarlyBy=av.jumpEarlyBy);
(bX.steersInAir=av.steersInAir);
(bX.keepsToGround=av.keepsToGround);
(bX.stepUp=av.stepUp);
(bX.slidesByStepsAt=av.slidesByStepsAt);
(bX.stepsEaseIn=av.stepsEaseIn);
(bX.hoistsUp=av.hoistsUp);
(bX.ropeLadderPace=av.ropeLadderPace);
(bX.swimPace=av.swimPace);
(bX.swimHardTimesAsFast=av.swimHardTimesAsFast);
(bX.floatsUpBy=av.floatsUpBy);
(bX.headAboveWater=av.headAboveWater);
(bX.haulsOutAfter=av.haulsOutAfter);
(bX.diveOut=av.diveOut);
(bX.diveUp=av.diveUp);
(bX.waterStops=av.waterStops);
(bX.divesLookingDown=av.divesLookingDown);
(bX.diveKeepsLook=av.diveKeepsLook);
(bX.haulsOntoRaftIn=av.haulsOntoRaftIn);
(bX.haulsOntoHullIn=av.haulsOntoHullIn);
(bX.posesIn=av.posesIn);
(bX.liesBackIn=av.liesBackIn);
(bX.headBobs=av.headBobs);
(bX.headBobsRound=av.headBobsRound);
(bX.stepLong=av.stepLong);
(bX.stepLongerByPace=av.stepLongerByPace);
(bX.landingDips=av.landingDips);
(bX.waterEasesIn=av.waterEasesIn);
return bX;
||||||| merged common ancestors
function _16(ab){{(ab=_26(ab));
return $f($f(ab*ab)*$f(3 - $f(2*ab)));
=======
function _1c(z){{(z=_2d(z));
return $f($f(z*z)*$f(3 - $f(2*z)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _1n(bg,cz){{return $f($f(8*bg)/ $f(cz*cz));
}
}
function _1o(be,bA,cA,cB){{(be.feet.z=_4u(be.feet.z,$f((-cA)*0.41999998688697815),$f(cA*0.41999998688697815)));
(be.feet.x=_4u(be.feet.x,(-bA),bA));
(be.feet.y=cB);
}
}
function _1p(bX,be,cC,bA,cA,bI,q){{let cD=_35(cC);
let cE=$f(Math.sqrt($f($f($f(cD.x*cD.x)+ $f(cD.y*cD.y))+ $f(cD.z*cD.z))));
let cF=_1q(bX,bI);
if((cE<=cF)){return 0;
}(be.feet=_3r(be.feet.$copy(),cD,cE,cF,bX.slidesBy,bX.slidesAtMost,q));
return(_3s(be.feet.$copy(),bA,cA,cE,cF,bI,bX.tippedOffFrom)?2:1);
}
}
function _1q(bX,bI){{return(bI?bX.slipsOnRaft:bX.slipsInHull);
}
}
function _1r(bX,be,cG,cH,bS,cI,q){{let bQ=$f($f(bX.deckPace*_2o(bX,cH,bS))*cI);
if((((bX.startsIn<=0)&&(bX.stopsIn<=0))&&(bX.turnsRoundIn<=0))){return _3w(be.yaw,cG,$f(bQ*q));
}(be.pace=_2n(bX,be.pace,_3w(be.yaw,cG,bQ),q));
return _5u(be.pace,q);
}
}
function _1s(bX,be,cJ,cK){{(be.diving=true);
(be.diveWet=false);
(be.rise=0);
(be.diveLook=be.pitch);
(be.diveSpeed=_3m(cJ,cK,bX.diveOut,bX.diveUp));
}
}
function _1t(cL){{{let bC=1;
for(;(bC<=3.009999990463257);(bC=$f(bC + 0.5))){if((cL(bC)<1.5)){return false;
}}}
return true;
}
}
function _1u(bX,be,cM,q){{let cN=false;
if(!be.diveWet){(be.diveSpeed=_5v(be.diveSpeed,_5u(_5s(),$f(bX.fallsBy*q))));
(cN=(be.diveWet=($f(be.at.y + bX.eyesHigh)<=cM)));
}
else{(be.diveSpeed=_5u(be.diveSpeed,$f(Math.exp($f((-q)*bX.waterStops)))));
}(be.at=_5v(be.at,_5u(be.diveSpeed.$copy(),q)));
return cN;
}
}
function _1v(bX,be,cM,cO,q){let $1,$2,$3,$4,$5,$6,$7,$8;{if(((!be.diveWet&&(cO>cM))&&(be.at.y<=cO))){(be.diving=(be.swimming=(be.inAir=false)));
(be.at.y=cO);
(be.rise=0);
(be.fly=_5z());
return 1;
}
if((be.at.y<$f($f($f(cO + 0.20000000298023224)- bX.eyesHigh)+ 0.8999999761581421))){(be.at.y=$f($f(cO + 1.100000023841858)- bX.eyesHigh));
(be.diveSpeed.y=($1=be.diveSpeed.y,(($1>0)?$1:0)));
}
let cP=$f(($2=(-be.diveSpeed.y),$3=new _w().$new(be.diveSpeed.x,be.diveSpeed.z).magnitude,$f(Math.atan2($2,$3)))*57.295780181884766);
(be.pitch=($4=be.pitch,$5=_4u(cP,_1w(bX,be),80),$6=$f(160*q),((Math.abs($f($5 - $4))<=$6)?$5:$f($4 + $f((($f($5 - $4)>=0)?1:(-1))*$6)))));
(be.swimming=true);
(be.floatAt=cM);
(be.under=($7=$f($f(cM + bX.headAboveWater)- $f(be.at.y + bX.eyesHigh)),((0>$7)?0:$7)));
if((!be.diveWet||(($8=be.diveSpeed,$f(Math.sqrt($f($f($f($8.x*$8.x)+ $f($8.y*$8.y))+ $f($8.z*$8.z)))))>=0.8999999761581421))){return 0;
}(be.diving=false);
return 2;
}
}
function _1w(bX,be){let $1,$2;{return(((bX.diveKeepsLook<=0)||be.diveWet)?(-30):($1=_4u(be.diveLook,(-30),80),$2=bX.diveKeepsLook,$f((-30)+ $f($f($1 -(-30))*_4w($2)))));
}
}
function _1x(bX,w,z){{return(((bX.divesLookingDown>0)&&z)&&(w>=bX.divesLookingDown));
}
}
function _1y(bX,be){{(be.bodyYaw=be.yaw);
_22(bX,be);
(be.pose=3);
(be.onEdge=false);
(be.restingAt=(-1));
}
}
function _1z(be,cJ,i){cJ=$copy(cJ);{(cJ.y=0);
(be.stagger=_5v(be.stagger,cJ));
(be.staggeredAt=i);
}
}
function _20(be,i,q){{if(((i - be.staggeredAt)>1.5)){(be.stagger=_5z());
}let bb=be.stagger;
(be.stagger=_2t(be.stagger,q));
return bb;
}
}
function _21(bX,be,cQ,cR,bI,cM,cS,cT,bG,v,q){let $1,$2,$3;{if((!cT&&!bG)){(be.haul=0);
return 1;
}
let cU=((cT&&bG)&&(v>0.30000001192092896));
(be.haul=($1=be.haul,(cU?$f($1 + $f(q / $f((bI?bX.haulsOntoRaftIn:bX.haulsOntoHullIn)*$f(1 + $f(0.25*cS))))):($2=$f($1 - $f(q*0.6000000238418579)),((0>$2)?0:$2)))));
if((be.haul>=1)){(be.haul=0);
return 2;
}
(be.at=_36(cQ,_38(cQ,cR),cM,bX.headAboveWater,bX.eyesHigh,be.haul));
(be.swimming=true);
(be.under=0);
(be.floatAt=cM);
(be.moving=($3=be.moving,$f($3 + $f($f((cU?1:0)- $3)*_4w($f(1 - $f(Math.exp($f((-q)/ 0.25)))))))));
return 0;
}
}
function _22(bX,be){let $1;{let O=($1=be.pitch,(($1<(-40))?$1:(-40)));
if((bX.liesBackIn>0)){(be.tilts=$f(O - be.pitch));
}else{(be.pitch=O);
}}
}
function _23(be,cV){let $1;{(be.yaw=$f(be.yaw + cV.x));
if(((be.pose===3)||be.onEdge)){(be.yaw=($1=be.bodyYaw,$f($1 + _4u(_4y($1,be.yaw),(-120),120))));
}else{(be.bodyYaw=be.yaw);
}(be.pitch=_4u($f(be.pitch - cV.y),(-80),((be.pose===3)?40:85)));
}
}
function _24(bX,be,T,cW,cX,q){let $1,$2;{let cY=$f(1 - $f(Math.exp($f((-q)/ bX.posesIn))));
(be.restLowered=$f(T - _2x(be.pose,cW,T)));
(be.lowered=($1=be.lowered,$f($1 + $f($f($f(be.restLowered + cX)- $1)*_4w(cY)))));
(be.backBy=($2=be.backBy,$f($2 + $f($f(((be.pose===3)?0.36000001430511475:0)- $2)*_4w(cY)))));
if(((be.tilts===0)||(bX.liesBackIn<=0))){return;
}let bb=((Math.abs(be.tilts)<0.05000000074505806)?be.tilts:$f(be.tilts*$f(1 - $f(Math.exp($f((-q)/ bX.liesBackIn))))));
(be.pitch=$f(be.pitch + bb));
(be.tilts=$f(be.tilts - bb));
}
}
function _25(bX,be,y){{if((!y||(be.pose===0))){return y;
}let ae=(be.pose>=2);
_27(bX,be);
return !ae;
}
}
function _26(bX,be,cZ,j,k,l,m,n,da,db){let $1;{let o=((be.pose===3)||((j&&(be.pose===2))&&db()));
let bv=($1=_2z(be.pose,j,k,l,m,n,o),(cZ.Down?3:$1));
if((bv===be.pose)){return false;
}if(((bv===2)&&!(be.pose>=2))){(be.bodyYaw=be.yaw);
(be.onEdge=da());
}
if((bv===3)){_22(bX,be);
}if((bv>=2)){(be.pose=bv);
}else{_27(bX,be);
}(be.pose=bv);
return true;
}
}
function _27(bX,be){let $1;{if(((bX.liesBackIn>0)&&(be.pose===3))){(be.tilts=($1=$f((-5)- be.pitch),((0>$1)?0:$1)));
}(be.pose=0);
(be.onEdge=false);
(be.restingAt=(-1));
}
}
function _28(bX,be,dc,dd,de,df){{(be.bodyYaw=(be.yaw=dc));
(be.pose=dd);
(be.onEdge=de);
(be.restingAt=df);
if((dd===3)){_22(bX,be);
}}
}
function _29(be,cM,q){{(be.floatAt=cM);
(be.under=0);
(be.breath=_4w($f(be.breath + $f(q / 3))));
}
}
function _2a(bX,be,dg,q){{if((bX.waterEasesIn>0)){if(dg){(be.eyesOff=$f(be.eyesOff + $f(be.eyeWas - be.at.y)));
}(be.eyesOff=$f(be.eyesOff*$f(Math.exp($f((-q)/ bX.waterEasesIn)))));
}
(be.eyeWas=be.at.y);
}
}
function _2b(bX,be,cM,cO,dh,q){let $1,$2,$3;{let di=be.swimming;
let dj=(be.at.y>($1=$f(cO + 0.029999999329447746),$2=$f($f(cM + bX.headAboveWater)- bX.eyesHigh),(($1>$2)?$1:$2)));
(be.settledWater=(dh?cM:($3=be.settledWater,$f($3 + $f($f(cM - $3)*_4w($f(1 - $f(Math.exp($f((-q)/ bX.waterSettlesIn))))))))));
(be.swimming=(_3l($f(cM - cO),$f(be.settledWater - cO),di,bX.eyesHigh,bX.swimsFromDeep,bX.swimMargin)&&(di||!dj)));
let dk=((be.swimming&&!di)&&be.inAir);
if(dk){(be.under=_4u($f((-be.rise)*0.11999999731779099),0,1));
(be.floatAt=cM);
}
if(be.swimming){(be.inAir=false);
}return((be.swimming===di)?0:(dk?2:(di?3:1)));
}
}
function _2c(be,dl){{if((dl<0.4000000059604645)){(be.under=$f(be.under + $f(0.4000000059604645 - dl)));
}}
}
function _2d(bX,be,an,w,v,q){{(be.breath=_4w($f(be.breath +((be.under>0.05000000074505806)?$f((-q)/ bX.breathLasts):$f(q / 3)))));
if((be.under>0)){(be.at=_5w(be.at,_34(an,w,v)));
}(be.at.y=$f($f($f(be.floatAt + bX.headAboveWater)- be.under)- bX.eyesHigh));
(be.stroke=$f(be.stroke + $f($f(((be.under>0)?0.5:0.3499999940395355)*$f(1 - be.moving))*q)));
}
}
function _2e(bX,be,w,v,cM,dm,dn,do_,q){let $1,$2,$3,$4,$5,$6;{(be.floatAt=($1=be.floatAt,$2=$f($1 + $f($f(cM - $1)*_4w($f(1 - $f(Math.exp($f((-q)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_4w(bX.swimCalm)))))))))),($3=$f($f(cM - bX.headAboveWater)+ 0.05000000074505806),(($2>$3)?$2:$3))));
let cC=_3u(w,v,bX.swimPace,be.under,be.breath,dn,bX.floatsUpBy,bX.swimsDownAgainst);
let am=($4=bX.divesDeepest,$6=($5=$f(dm - 0.699999988079071),((0>$5)?0:$5)),(($4<$6)?$4:$6));
(be.under=_4u($f(be.under + $f(cC*q)),0,am));
if((do_>=0)){(be.under=_4u(do_,0,am));
(be.breath=1);
}
return $f($f(be.floatAt + bX.headAboveWater)- be.under);
}
}
function _2f(bX,be){{if((bX.stepLong>0)){return $f($f($f(bX.headBobs*be.moving)*0.5)*$f(1 - $f(Math.cos($f(6.2831854820251465*be.footfall)))));
}let dp=$f(be.stroke*2.5999999046325684);
let dq=$f(bX.headBobs*Math.abs($f(Math.sin(dp))));
return((bX.headBobsRound<=0)?dq:$f(dq + $f($f($f($f($f(bX.headBobs*be.moving)*0.5)*$f(1 - $f(Math.cos($f(2*dp)))))- dq)*_4w(bX.headBobsRound))));
}
}
function _2g(bX,be){{return((bX.landingDips>0)?$f(_2f(bX,be)+ _4u(be.dip,(-0.3499999940395355),0.10000000149011612)):_2f(bX,be));
}
}
function _2h(bX,be,cO,y,dm,q){let $1,$2,$3,$4;{let dr=((be.at.y<=$f(cO + 0.029999999329447746))||((!be.inAir&&(be.rise<=0))&&(be.at.y<=$f(cO + bX.keepsToGround))));
let aK=_2l(bX,be,dr,y,dm,q);
if(aK){(be.rise=bX.jumpSpeed);
}else{if(((dr&&(bX.keepsToGround>0))&&(be.at.y>cO))){(be.at.y=cO);
}}if((!dr||(be.rise>0))){(be.rise=($1=$f(be.rise - $f(bX.fallsBy*q)),$2=(-bX.fallsAtMost),(($1>$2)?$1:$2)));
(be.at.y=$f(be.at.y + $f(be.rise*q)));
}
if((be.at.y<=cO)){if(be.inAir){_2k(bX,be,(-be.rise));
}(be.at.y=cO);
(be.rise=0);
}
(be.inAir=(be.at.y>$f(cO + 0.029999999329447746)));
(be.jumpTop=($3=be.jumpTop,$4=be.at.y,(($3>$4)?$3:$4)));
return aK;
}
}
function _2i(bX,be,q){{if((bX.landingDips>0)){_18($lends(be,'dip',true),$lends(be,'dipSpeed',true),q);
}}
}
function _2j(bX,be,an,bv,cO,ds,dt,cG,q){{if((!dt&&_3c(be.swimming,be.inAir,cO,ds,an,be.at.y,bX.scrambleUp))){(be.at=bv.$copy());
}else{(ds=cO);
}_2m(bX,be,an,cG,q);
return ds;
}
}
function _2k(bX,be,du){{(be.dipSpeed=$f(be.dipSpeed - $f(_4u(du,0,9)*bX.landingDips)));
}
}
function _2l(bX,be,dr,ce,dm,q){{(be.askedJump=(ce?0:$f(be.askedJump + q)));
(be.offGround=(dr?0:$f(be.offGround + q)));
if(dr){(be.leapt=false);
}let dv=(dr||(((bX.jumpLateBy>0)&&!be.leapt)&&(be.offGround<=bX.jumpLateBy)));
let dw=(ce||((bX.jumpEarlyBy>0)&&(be.askedJump<=bX.jumpEarlyBy)));
if(((!dv||!dw)||(dm>=0.5))){return false;
}(be.leapt=true);
(be.askedJump=1000);
(be.jumpedFrom=be.at.$copy());
(be.jumpTop=be.at.y);
return true;
}
}
function _2m(bX,be,an,cG,q){let $1;{if((((bX.stepLong>0)&&(q>0))&&!be.inAir)){(be.footfall=($1=$f(be.footfall + $f($f(Math.sqrt($f($f($f(an.x*an.x)+ $f(an.y*an.y))+ $f(an.z*an.z))))/ $f(bX.stepLong + $f($f(bX.stepLongerByPace*$f(Math.sqrt($f($f($f(an.x*an.x)+ $f(an.y*an.y))+ $f(an.z*an.z)))))/ q)))),_4u($f($1 - $f($f(Math.floor($f($1 / 1)))*1)),0,1)));
}(be.stroke=_3d(be.stroke,an,be.swimming));
(be.moving=_3p(be.moving,cG,q));
}
}
function _2n(bX,bQ,aN,q){let $1,$2,$3,$4;{let i=$f(Math.sqrt($f($f($f(bQ.x*bQ.x)+ $f(bQ.y*bQ.y))+ $f(bQ.z*bQ.z))));
let dx=$f(Math.sqrt($f($f($f(aN.x*aN.x)+ $f(aN.y*aN.y))+ $f(aN.z*aN.z))));
let dy=((dx<$f(i*0.5))?bX.stopsIn:((i<0.009999999776482582)?bX.startsIn:($1=bX.startsIn,$2=bX.turnsRoundIn,$4=$f($f(1 - $f(_5n(bQ,aN)/($3=$f(i*dx),(($3>9.999999974752427E-07)?$3:9.999999974752427E-07))))*0.5),$f($1 + $f($f($2 - $1)*_4w($4))))));
if((dy<=0)){return aN;
}return _5q(bQ,aN,$f($f($f(bX.walkPace*bX.runTimesAsFast)/ dy)*q));
}
}
function _2o(bX,cH,bS){{return(cH?$f(bX.runTimesAsFast*(bS?bX.runLadenShare:1)):1);
}
}
function _2p(bX,be,dz,q){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15;{let dA=($1=be.swimming,$2=dz.hauls,$3=bX.swimPace,$4=dz.strokesHard,$5=bX.swimHardTimesAsFast,$6=dz.wearySlows,$7=dz.weary,$8=bX.walkPace,$9=_2o(bX,dz.runs,dz.laden),$10=dz.going,$11=dz.crouches,$12=bX.wadePace,$13=dz.depth,$f($2*($1?$f($f($3*($4?$5:1))*$f(1 - $f($6*$7))):($14=$f($f($f($8*$9)*$10)*$11),$f($14 + $f($f($12 - $14)*_4w(((0.15000000596046448 !==1.100000023841858)?_4w($f($f($13 - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0))))))));
let aN=_5u(dz.heading,dA);
if(!be.inAir){(be.pace=_2n(bX,be.pace,aN,q));
(be.fly=_5v(be.pace,dz.pushed));
}
else{if(((bX.steersInAir>0)&&(($15=dz.heading,$f($f($f($15.x*$15.x)+ $f($15.y*$15.y))+ $f($15.z*$15.z)))>0.009999999776482582))){(be.fly=_5q(be.fly,aN,$f(bX.steersInAir*q)));
}(be.pace=be.fly);
}
return _5u(be.fly,q);
}
}
function _2q(D,E,F,G,J,M){{if((((D<=0)||(E<D))||(G>0))){return 1;
}return((F>=D)?(Number.isNaN(J)?30:_4u(J,4,60)):M);
}
}
function _2r(ce){{return(Number.isNaN(ce)?30:_4u(ce,4,60));
}
}
function _2s(ay){{(ay=_4w(ay));
return $f($f(ay*ay)*$f(3 - $f(2*ay)));
}
}
function _2t(dB,q){{let cT=_5u(dB,$f(Math.exp($f((-q)/ 0.30000001192092896))));
return(($f($f($f(cT.x*cT.x)+ $f(cT.y*cT.y))+ $f(cT.z*cT.z))<9.999999974752427E-07)?_5z():cT);
}
}
function _2u(aw){{return((aw===3)?0.36000001430511475:0);
}
}
function _2v(dC,b){{return(Math.abs($f(b - dC))<0.3499999940395355);
}
}
function _2w(dD,dE,dC){{(dC.v=0);
{let bC=0.05000000074505806;
for(;(bC<=0.8001000285148621);(bC=$f(bC + 0.05000000074505806))){let bk=dE(bC);
if(($f(dD - bk)>0.4000000059604645)){(dC.v=$f(bC - 0.11999999731779099));
return true;
}
if((Math.abs($f(bk - dD))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _2x(aw,cW,T){let $1;{return($1=aw,$1===1?(cW?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?T:$throw('SwitchExpressionException'));
}
}
function _2y(dF,dG){{return $f(dG + _4u(_4y(dG,dF),(-120),120));
}
}
function _2z(i,j,k,l,m,n,o){{if(!m){return 0;
}if(((i>=2)&&k)){return 0;
}if(((i===1)&&l)){return 0;
}if(((i===3)&&!o)){return 2;
}if(!j){return i;
}switch(i){
case 0:{return(((k||l)||!n)?(l?0:1):2);
}
case 1:{return((k||!n)?0:2);
}
case 2:{return(o?3:2);
}
default:{return 2;
}
}
}
}
function _30(aw){{return((aw===1)?0.5:1);
}
}
function _31(aw){{return(aw>=2);
}
}
function _32(bI,dH,dI,cS){{return $f((bI?dH:dI)*$f(1 + $f(0.25*cS)));
}
}
function _33(dJ,cU,q,dK){let $1;{return(cU?$f(dJ + $f(q / dK)):($1=$f(dJ - $f(q*0.6000000238418579)),((0>$1)?0:$1)));
}
}
function _34(an,w,dL){{return _5u(_5u(an,$f(1 - $f(Math.cos($f(w*0.01745329238474369))))),_4w(dL));
}
}
function _35(aY){{return new _x().$new_Single_Single_Single(aY.x,0,aY.z);
}
}
function _36(cQ,cK,cM,dM,dN,dJ){let $1,$2;{let bE=$f(($1=$f(cM + dM),$2=$f(cQ.y - 0.25),(($1>$2)?$1:$2))+ $f(dJ*0.75));
return _5v(new _x().$new_Single_Single_Single(cQ.x,$f(bE - dN),cQ.z),_5u(cK,$f(0.4000000059604645 + $f($f(0.10000000149011612 - 0.4000000059604645)*_4w(dJ)))));
}
}
function _37(dO,dP,q){{return $f(dO + $f($f(dP - dO)*_4w($f(1 - $f(Math.exp($f((-q)/ 0.25)))))));
}
}
function _38(cQ,cR){{let cK=_5w(cQ,cR);
(cK.y=0);
return(($f($f($f(cK.x*cK.x)+ $f(cK.y*cK.y))+ $f(cK.z*cK.z))>9.999999747378752E-05)?cK.normalized:_5t());
}
}
function _39(w,dQ,dR){{return _4u($f(w - dQ),(-80),(dR?40:85));
}
}
function _3a(dS){{return $f(0.4000000059604645 - dS);
}
}
function _3b(i,dT){{return((i - dT)>1.5);
}
}
function _3c(dU,aJ,cO,ds,an,aW,dV){let $1;{return((dU||($f(ds - cO)<($1=$f($f(Math.sqrt($f($f($f(an.x*an.x)+ $f(an.y*an.y))+ $f(an.z*an.z))))*1.5),(($1>0.019999999552965164)?$1:0.019999999552965164))))||((aW>=$f(ds - dV))&&aJ));
}
}
function _3d(dW,an,dU){{return $f(dW + $f($f(Math.sqrt($f($f($f(an.x*an.x)+ $f(an.y*an.y))+ $f(an.z*an.z))))*(dU?0.8999999761581421:0.75)));
}
}
function _3e(dX,dM,dY,dN){{return $f($f($f(dX + dM)- dY)- dN);
}
}
function _3f(aI){{return _4u($f((-aI)*0.11999999731779099),0,1);
}
}
function _3g(dZ,dW){{return $f($f(0.03500000014901161*$f(Math.sin($f(dW*2.200000047683716))))*(dZ?0.30000001192092896:1));
}
}
function _3h(dU,ea,eb,ec,ed,ee,ef,eg,eh,cP,bQ,ei,dm){let $1;{return $f(ea*(dU?$f($f(eb*(ec?ed:1))*$f(1 - $f(ee*ef))):($1=$f($f($f(eg*eh)*cP)*bQ),$f($1 + $f($f(ei - $1)*_4w(((0.15000000596046448 !==1.100000023841858)?_4w($f($f(dm - 0.15000000596046448)/ $f(1.100000023841858 - 0.15000000596046448))):0)))))));
}
}
function _3i(aW,cO,cM,dM,dN){let $1,$2;{return(aW>($1=$f(cO + 0.029999999329447746),$2=$f($f(cM + dM)- dN),(($1>$2)?$1:$2)));
}
}
function _3j(az,cA){{return _4u(az,$f((-cA)*0.41999998688697815),$f(cA*0.41999998688697815));
}
}
function _3k(ej,dY,q,ek){{return _4w($f(ej +((dY>0.05000000074505806)?$f((-q)/ ek):$f(q / 3))));
}
}
function _3l(dm,el,dU,dN,em,en){{if((dm>$f(dN + en))){return true;
}return(el>$f(em +(dU?(-en):en)));
}
}
function _3m(cJ,cK,eo,ep){{return _5v(_5v(new _x().$new_Single_Single_Single(cJ.x,0,cJ.z),_5u(cK.normalized,eo)),_5u(_5y(),ep));
}
}
function _3n(aI,q,bb,am){let $1,$2;{return($1=$f(aI - $f(bb*q)),$2=(-am),(($1>$2)?$1:$2));
}
}
function _3o(dX,cM,q,eq,dM){let $1;{(dX=$f(dX + $f($f(cM - dX)*_4w($f(1 - $f(Math.exp($f((-q)/ $f(0.10000000149011612 + $f($f(1.100000023841858 - 0.10000000149011612)*_4w(eq)))))))))));
return($1=$f($f(cM - dM)+ 0.05000000074505806),((dX>$1)?dX:$1));
}
}
function _3p(dO,cG,q){let $1,$2;{return($1=_4w(cG.magnitude),$2=$f(1 - $f(Math.exp($f((-q)/ 0.25)))),$f(dO + $f($f($1 - dO)*_4w($2))));
}
}
function _3q(dh,er,cM,q,es){{return(dh?cM:$f(er + $f($f(cM - er)*_4w($f(1 - $f(Math.exp($f((-q)/ es))))))));
}
}
function _3r(et,cD,cE,cF,bb,am,q){let $1;{return _5v(et,_5u(_5x(cD,cE),$f(($1=$f($f(cE - cF)*bb),(($1<am)?$1:am))*q)));
}
}
function _3s(et,bA,cA,cE,cF,bI,eu){let $1;{let f=((Math.abs(et.x)>bA)||(Math.abs(et.z)>$f(cA*0.41999998688697815)));
return(f&&(cE>($1=$f(cF +(bI?0:0.14000000059604645)),(($1>eu)?$1:eu))));
}
}
function _3t(dY,dO,q){{return $f($f(((dY>0)?0.5:0.3499999940395355)*$f(1 - dO))*q);
}
}
function _3u(w,v,eb,dY,ej,dn,ev,ew){{let cC=$f($f($f(Math.sin($f(w*0.01745329238474369)))*v)*eb);
if(((dY<=0)&&(w<25))){(cC=0);
}if((ej<=0)){(cC=(-1.600000023841858));
}else{if((dY>0)){(cC=$f(cC -((cC>0)?ew:ev)));
}}if(dn){(cC=1.2000000476837158);
}return cC;
}
}
function _3v(ex,dm){let $1,$2;{return($2=($1=$f(dm - 0.699999988079071),((0>$1)?0:$1)),((ex<$2)?ex:$2));
}
}
function _3w(dF,cG,dA){{return _5u(_5e(_5d(0,dF,0),new _x().$new_Single_Single_Single(cG.x,0,cG.y)),dA);
}
}
function _3x(W,P){{for(let Y of W){{if((Y.id===P)){return Y.asks;
||||||| merged common ancestors
function _17(w,n){{for(let y of w){{if((y.id===n)){return y.asks;
=======
function _1d(ab){{return $dl(Math.floor((ab*60)));
}
}
function _1e(ak,ad){{for(let am of ak){{if((am.id===ad)){return am.asks;
>>>>>>> 3edcce127
}}}
return false;
}
}
<<<<<<< HEAD
function _3y(W,P){{for(let Y of W){{if((Y.id===P)){return true;
||||||| merged common ancestors
function _18(w,n){{for(let y of w){{if((y.id===n)){return true;
=======
function _1f(ak,ad){{for(let am of ak){{if((am.id===ad)){return true;
>>>>>>> 3edcce127
}}}
return false;
}
}
<<<<<<< HEAD
function _3z(ey){{return $f(4 + $f($f(8 - 4)*_4w($f($f(ey - 15)/ 15))));
||||||| merged common ancestors
function _19(bN){{return $f(4 + $f($f(8 - 4)*_26($f($f(bN - 15)/ 15))));
=======
function _1g(cp){{return $f(4 + $f($f(8 - 4)*_2d($f($f(cp - 15)/ 15))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _40(ez){{return((ez&8)!==0);
||||||| merged common ancestors
function _1a(bO){{return((bO&8)!==0);
=======
function _1h(cq){{return((cq&8)!==0);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _41(eA,X,eB,eC){{return(((eA|(X?8:0))|(eB?16:0))|(eC?32:0));
||||||| merged common ancestors
function _1b(bP,x,bQ,bR){{return(((bP|(x?8:0))|(bQ?16:0))|(bR?32:0));
=======
function _1i(cr,al,cs,ct){{return(((cr|(al?8:0))|(cs?16:0))|(ct?32:0));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _42(ez){{return((ez&32)!==0);
||||||| merged common ancestors
function _1c(bO){{return((bO&32)!==0);
=======
function _1j(cq){{return((cq&32)!==0);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _43(ez){{return((ez&16)!==0);
||||||| merged common ancestors
function _1d(bO){{return((bO&16)!==0);
=======
function _1k(cq){{return((cq&16)!==0);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _44(B,an,eD,eE,eF,at){let $1,$2;{let aE=new _w().$new($f(B.x - eD.x),$f(B.z - eD.z));
let bb=new _w().$new(an.x,an.z);
let di=aE.magnitude;
let eG=bb.sqrMagnitude;
if((((eE<=0)||(eG<1.000000013351432E-10))||(_5f(aE,bb)>=0))){return an;
}let eH=_4w($f((-_5f(aE,bb))/ eG));
let bc=_5i(aE,_5h(bb,eH)).magnitude;
let eI=($1=$f(di + eF),((eE<$1)?eE:$1));
if((bc>=$f(eI - 9.999999747378752E-06))){return an;
}(at.met=true);
let bO=((di>9.999999747378752E-05)?_5l(aE,di):_5j(bb.normalized));
let eJ=new _w().$new(bO.y,(-bO.x));
let bQ=bb.magnitude;
let eK=_5f(bb,eJ);
if(((at.side===0)||(!at.turned&&(Math.abs(eK)>$f(0.30000001192092896*bQ))))){(at.side=((eK<0)?(-1):1));
}if(($f(eK*$f(at.side))<$f(0.800000011920929*bQ))){(eK=$f($f(0.800000011920929*bQ)*$f(at.side)));
}let O=_5i(aE,_5h(eJ,eK));
if((O.magnitude<eI)){(O=_5h(O.normalized,eI));
}let eL=_5k(O,aE);
let am=($2=((di<eE)?eF:0),((bQ>$2)?bQ:$2));
if((eL.magnitude>am)){(eL=_5h(eL.normalized,am));
}return new _x().$new_Single_Single_Single(eL.x,an.y,eL.y);
||||||| merged common ancestors
function _1e(N,P,bS,bT,bU,W){let $1,$2;{let ba=new _m().$new($f(N.x - bS.x),$f(N.z - bS.z));
let ap=new _m().$new(P.x,P.z);
let bV=ba.magnitude;
let bW=ap.sqrMagnitude;
if((((bT<=0)||(bW<1.000000013351432E-10))||(_2m(ba,ap)>=0))){return P;
}let bX=_26($f((-_2m(ba,ap))/ bW));
let aq=_2p(ba,_2o(ap,bX)).magnitude;
let bY=($1=$f(bV + bU),((bT<$1)?bT:$1));
if((aq>=$f(bY - 9.999999747378752E-06))){return P;
}(W.met=true);
let bb=((bV>9.999999747378752E-05)?_2s(ba,bV):_2q(ap.normalized));
let bZ=new _m().$new(bb.y,(-bb.x));
let bd=ap.magnitude;
let ca=_2m(ap,bZ);
if(((W.side===0)||(!W.turned&&(Math.abs(ca)>$f(0.30000001192092896*bd))))){(W.side=((ca<0)?(-1):1));
}if(($f(ca*$f(W.side))<$f(0.800000011920929*bd))){(ca=$f($f(0.800000011920929*bd)*$f(W.side)));
}let l=_2p(ba,_2o(bZ,ca));
if((l.magnitude<bY)){(l=_2o(l.normalized,bY));
}let cb=_2r(l,ba);
let M=($2=((bV<bT)?bU:0),((bd>$2)?bd:$2));
if((cb.magnitude>M)){(cb=_2o(cb.normalized,M));
}return new _n().$new_Single_Single_Single(cb.x,P.y,cb.y);
=======
function _1l(aB,Y,cu,cv,cw,aI){let $1,$2;{let bC=new _r().$new($f(aB.x - cu.x),$f(aB.z - cu.z));
let aV=new _r().$new(Y.x,Y.z);
let b=bC.magnitude;
let f=aV.sqrMagnitude;
if((((cv<=0)||(f<1.000000013351432E-10))||(_2v(bC,aV)>=0))){return Y;
}let E=_2d($f((-_2v(bC,aV))/ f));
let aW=_2y(bC,_2x(aV,E)).magnitude;
let cx=($1=$f(b + cw),((cv<$1)?cv:$1));
if((aW>=$f(cx - 9.999999747378752E-06))){return Y;
}(aI.met=true);
let bD=((b>9.999999747378752E-05)?_31(bC,b):_2z(aV.normalized));
let g=new _r().$new(bD.y,(-bD.x));
let bF=aV.magnitude;
let cy=_2v(aV,g);
if(((aI.side===0)||(!aI.turned&&(Math.abs(cy)>$f(0.30000001192092896*bF))))){(aI.side=((cy<0)?(-1):1));
}if(($f(cy*$f(aI.side))<$f(0.800000011920929*bF))){(cy=$f($f(0.800000011920929*bF)*$f(aI.side)));
}let x=_2y(bC,_2x(g,cy));
if((x.magnitude<cx)){(x=_2x(x.normalized,cx));
}let cz=_30(x,bC);
let aA=($2=((b<cv)?cw:0),((bF>$2)?bF:$2));
if((cz.magnitude>aA)){(cz=_2x(cz.normalized,aA));
}return new _s().$new_Single_Single_Single(cz.x,Y.y,cz.y);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _45(eM){{return $f(0.46000000834465027*_4w($f(2 - eM)));
||||||| merged common ancestors
function _1f(cc){{return $f(0.46000000834465027*_26($f(2 - cc)));
=======
function _1m(cA){{return $f(0.46000000834465027*_2d($f(2 - cA)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _46(T,eM){let $1,$2,$3,$4;{let eN=$f(Math.sqrt(($1=$f(0.5625 - $f(T*T)),((0>$1)?0:$1))));
let eO=$f(0.5600000023841858*($2=$f(eN / 0.75),((1<$2)?1:$2)));
return((eM<=1)?($3=$f($f(eN + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(eO - $3)*_4w(eM)))):$f(eO*($4=$f(2 - eM),((0>$4)?0:$4))));
||||||| merged common ancestors
function _1g(t,cc){let $1,$2,$3,$4;{let cd=$f(Math.sqrt(($1=$f(0.5625 - $f(t*t)),((0>$1)?0:$1))));
let ce=$f(0.5600000023841858*($2=$f(cd / 0.75),((1<$2)?1:$2)));
return((cc<=1)?($3=$f($f(cd + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(ce - $3)*_26(cc)))):$f(ce*($4=$f(2 - cc),((0>$4)?0:$4))));
=======
function _1n(C,cA){let $1,$2,$3,$4;{let P=$f(Math.sqrt(($1=$f(0.5625 - $f(C*C)),((0>$1)?0:$1))));
let cB=$f(0.5600000023841858*($2=$f(P / 0.75),((1<$2)?1:$2)));
return((cA<=1)?($3=$f($f(P + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(cB - $3)*_2d(cA)))):$f(cB*($4=$f(2 - cA),((0>$4)?0:$4))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _47(cn){{let al=$lower($trim(cn,[46,44,63,33,59,58]));
for(let cr of al.split($char(45))){{if(((cr.length>0)&&((((_6e.indexOf(cr)>0)||(_6f.indexOf(cr)>1))||(cr==="hundred"))||(cr==="thousand")))){return true;
||||||| merged common ancestors
function _1h(bB){{let L=$lower($trim(bB,[46,44,63,33,59,58]));
for(let bF of L.split($char(45))){{if(((bF.length>0)&&((((_3c.indexOf(bF)>0)||(_3d.indexOf(bF)>1))||(bF==="hundred"))||(bF==="thousand")))){return true;
=======
function _1o(ce){{let az=$lower($trim(ce,[46,44,63,33,59,58]));
for(let ci of az.split($char(45))){{if(((ci.length>0)&&((((_3n.indexOf(ci)>0)||(_3o.indexOf(ci)>1))||(ci==="hundred"))||(ci==="thousand")))){return true;
>>>>>>> 3edcce127
}}}
return false;
}
}
<<<<<<< HEAD
function _48(eP,eQ){let $1,$2,$3;{let aM=(-1);
let dY=0;
{let Q=0;
for(;(Q<eP.canopies.length);(Q=(Q + 1|0))){let ct=$at(eP.canopies,Q);
if(($at(ct,1)<($at(eQ,1)+ 1))){continue;
}let cY=Math.max(0,Math.min(1,((1.25 -(($1=($at(ct,0)- $at(eQ,0)),$2=($at(ct,2)- $at(eQ,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(ct,3)))/ 0.65)));
if((cY>dY)){($3=[Q,cY],(aM=$3[0]),(dY=$3[1]));
||||||| merged common ancestors
function _1i(cf,cg){let $1,$2,$3;{let aE=(-1);
let ch=0;
{let o=0;
for(;(o<cf.canopies.length);(o=(o + 1|0))){let bI=$at(cf.canopies,o);
if(($at(bI,1)<($at(cg,1)+ 1))){continue;
}let ci=Math.max(0,Math.min(1,((1.25 -(($1=($at(bI,0)- $at(cg,0)),$2=($at(bI,2)- $at(cg,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(bI,3)))/ 0.65)));
if((ci>ch)){($3=[o,ci],(aE=$3[0]),(ch=$3[1]));
=======
function _1p(cC,cD){let $1,$2,$3;{let bh=(-1);
let cE=0;
{let ae=0;
for(;(ae<cC.canopies.length);(ae=(ae + 1|0))){let K=$at(cC.canopies,ae);
if(($at(K,1)<($at(cD,1)+ 1))){continue;
}let cF=Math.max(0,Math.min(1,((1.25 -(($1=($at(K,0)- $at(cD,0)),$2=($at(K,2)- $at(cD,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(K,3)))/ 0.65)));
if((cF>cE)){($3=[ae,cF],(bh=$3[0]),(cE=$3[1]));
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
return [aM,dY];
||||||| merged common ancestors
return [aE,ch];
=======
return [bh,cE];
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _49(aY){{return Math.max(0,Math.min(1,aY));
||||||| merged common ancestors
function _1j(am){{return Math.max(0,Math.min(1,am));
=======
function _1q(aS){{return Math.max(0,Math.min(1,aS));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4a(at,aV,aU,eR,eS){let $1;{let aw=at.Inside(aV);
let ax=at.Inside(aU);
($1=[0,1],(eR.v=$1[0]),(eS.v=$1[1]));
{let Q=0;
for(;(Q<3);(Q=(Q + 1|0))){let eT=((Q===1)?(-0.3):(-$at(at.size,Q)));
let eU=$at(at.size,Q);
let bC=($at(ax,Q)- $at(aw,Q));
if((Math.abs(bC)<1E-06)){if((($at(aw,Q)<eT)||($at(aw,Q)>eU))){return false;
||||||| merged common ancestors
function _1k(W,aj,ai,cj,ck){let $1;{let Z=W.Inside(aj);
let aa=W.Inside(ai);
($1=[0,1],(cj.v=$1[0]),(ck.v=$1[1]));
{let o=0;
for(;(o<3);(o=(o + 1|0))){let cl=((o===1)?(-0.3):(-$at(W.size,o)));
let cm=$at(W.size,o);
let aS=($at(aa,o)- $at(Z,o));
if((Math.abs(aS)<1E-06)){if((($at(Z,o)<cl)||($at(Z,o)>cm))){return false;
=======
function _1r(aI,M,N,cG,cH){let $1;{let y=aI.Inside(M);
let aK=aI.Inside(N);
($1=[0,1],(cG.v=$1[0]),(cH.v=$1[1]));
{let ae=0;
for(;(ae<3);(ae=(ae + 1|0))){let cI=((ae===1)?(-0.3):(-$at(aI.size,ae)));
let cJ=$at(aI.size,ae);
let bv=($at(aK,ae)- $at(y,ae));
if((Math.abs(bv)<1E-06)){if((($at(y,ae)<cI)||($at(y,ae)>cJ))){return false;
>>>>>>> 3edcce127
}continue;
}
<<<<<<< HEAD
let be=((eT - $at(aw,Q))/ bC);
let g=((eU - $at(aw,Q))/ bC);
(eR.v=Math.max(eR.v,Math.min(be,g)));
(eS.v=Math.min(eS.v,Math.max(be,g)));
||||||| merged common ancestors
let as_=((cl - $at(Z,o))/ aS);
let bl=((cm - $at(Z,o))/ aS);
(cj.v=Math.max(cj.v,Math.min(as_,bl)));
(ck.v=Math.min(ck.v,Math.max(as_,bl)));
=======
let L=((cI - $at(y,ae))/ bv);
let bO=((cJ - $at(y,ae))/ bv);
(cG.v=Math.max(cG.v,Math.min(L,bO)));
(cH.v=Math.min(cH.v,Math.max(L,bO)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
return(eR.v<eS.v);
||||||| merged common ancestors
return(cj.v<ck.v);
=======
return(cG.v<cH.v);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4b(eV){{return(16000*Math.pow(0.02812499925494194,eV));
||||||| merged common ancestors
function _1l(cn){{return(16000*Math.pow(0.02812499925494194,cn));
=======
function _1s(cK){{return(16000*Math.pow(0.02812499925494194,cK));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4c(at,aw){{let aM=9;
for(let bC of at.doors){{(aM=Math.min(aM,_4f(bC,aw)));
||||||| merged common ancestors
function _1m(W,Z){{let aE=9;
for(let aS of W.doors){{(aE=Math.min(aE,_1p(aS,Z)));
=======
function _1t(aI,y){{let bh=9;
for(let bv of aI.doors){{(bh=Math.min(bh,_1w(bv,y)));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
return aM;
||||||| merged common ancestors
return aE;
=======
return bh;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4d(eP,eQ,B){let $1,$2,$3;{let eW=0;
for(let at of eP.rooms){{let eR,eS;if(!($3=_4a(at,eQ,B,($1={v:null}),($2={v:null})),(eR=$1.v),(eS=$2.v),$3)){continue;
}for(let g of [eR,eS]){{if(((g<=0)||(g>=1))){continue;
}let eX=_4c(at,[($at(eQ,0)+(($at(B,0)- $at(eQ,0))*g)),($at(eQ,1)+(($at(B,1)- $at(eQ,1))*g)),($at(eQ,2)+(($at(B,2)- $at(eQ,2))*g))]);
if(at.Holds(eQ)){(eX=Math.min(eX,_4c(at,eQ)));
}(eW=(eW +(0.35 +(0.65*Math.max(0,Math.min(1,((eX - 0.8)/ 2.6)))))));
||||||| merged common ancestors
function _1n(cf,cg,N){let $1,$2,$3;{let co=0;
for(let W of cf.rooms){{let cj,ck;if(!($3=_1k(W,cg,N,($1={v:null}),($2={v:null})),(cj=$1.v),(ck=$2.v),$3)){continue;
}for(let bl of [cj,ck]){{if(((bl<=0)||(bl>=1))){continue;
}let cp=_1m(W,[($at(cg,0)+(($at(N,0)- $at(cg,0))*bl)),($at(cg,1)+(($at(N,1)- $at(cg,1))*bl)),($at(cg,2)+(($at(N,2)- $at(cg,2))*bl))]);
if(W.Holds(cg)){(cp=Math.min(cp,_1m(W,cg)));
}(co=(co +(0.35 +(0.65*Math.max(0,Math.min(1,((cp - 0.8)/ 2.6)))))));
=======
function _1u(cC,cD,aB){let $1,$2,$3;{let cL=0;
for(let aI of cC.rooms){{let cG,cH;if(!($3=_1r(aI,cD,aB,($1={v:null}),($2={v:null})),(cG=$1.v),(cH=$2.v),$3)){continue;
}for(let bO of [cG,cH]){{if(((bO<=0)||(bO>=1))){continue;
}let cM=_1t(aI,[($at(cD,0)+(($at(aB,0)- $at(cD,0))*bO)),($at(cD,1)+(($at(aB,1)- $at(cD,1))*bO)),($at(cD,2)+(($at(aB,2)- $at(cD,2))*bO))]);
if(aI.Holds(cD)){(cM=Math.min(cM,_1t(aI,cD)));
}(cL=(cL +(0.35 +(0.65*Math.max(0,Math.min(1,((cM - 0.8)/ 2.6)))))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
if(((eW*0.75)>=1)){return 1;
||||||| merged common ancestors
if(((co*0.75)>=1)){return 1;
=======
if(((cL*0.75)>=1)){return 1;
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
return(eW*0.75);
||||||| merged common ancestors
return(co*0.75);
=======
return(cL*0.75);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4e(bp,bR,bC,cE){{if((bC>=bR)){return 0;
}let de=Math.max(0,Math.min(1,((bC -(bR*0.6))/(bR*0.4))));
return(((bC<=bp)?1:Math.pow((bp / bC),cE))*(1 -((de*de)*(3 -(2*de)))));
||||||| merged common ancestors
function _1o(aD,be,aS,cq){{if((aS>=be)){return 0;
}let cr=Math.max(0,Math.min(1,((aS -(be*0.6))/(be*0.4))));
return(((aS<=aD)?1:Math.pow((aD / aS),cq))*(1 -((cr*cr)*(3 -(2*cr)))));
=======
function _1v(bg,bG,bv,cN){{if((bv>=bG)){return 0;
}let cO=Math.max(0,Math.min(1,((bv -(bG*0.6))/(bG*0.4))));
return(((bv<=bg)?1:Math.pow((bg / bv),cN))*(1 -((cO*cO)*(3 -(2*cO)))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4f(aV,aU){{return Math.sqrt((((($at(aV,0)- $at(aU,0))*($at(aV,0)- $at(aU,0)))+(($at(aV,1)- $at(aU,1))*($at(aV,1)- $at(aU,1))))+(($at(aV,2)- $at(aU,2))*($at(aV,2)- $at(aU,2)))));
||||||| merged common ancestors
function _1p(aj,ai){{return Math.sqrt((((($at(aj,0)- $at(ai,0))*($at(aj,0)- $at(ai,0)))+(($at(aj,1)- $at(ai,1))*($at(aj,1)- $at(ai,1))))+(($at(aj,2)- $at(ai,2))*($at(aj,2)- $at(ai,2)))));
=======
function _1w(M,N){{return Math.sqrt((((($at(M,0)- $at(N,0))*($at(M,0)- $at(N,0)))+(($at(M,1)- $at(N,1))*($at(M,1)- $at(N,1))))+(($at(M,2)- $at(N,2))*($at(M,2)- $at(N,2)))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4g(ay,az){{return Math.sqrt(((ay*ay)+(az*az)));
||||||| merged common ancestors
function _1q(ab,ac){{return Math.sqrt(((ab*ab)+(ac*ac)));
=======
function _1x(z,A){{return Math.sqrt(((z*z)+(A*A)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4h(eV){{return Math.pow(10,(((-12)*eV)/ 20));
||||||| merged common ancestors
function _1r(cn){{return Math.pow(10,(((-12)*cn)/ 20));
=======
function _1y(cK){{return Math.pow(10,(((-12)*cK)/ 20));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4i(eY,eP,eQ,i){let $10,$11,$12,$13,$14;{let eZ,dY;const fa=(Q,fc,fd,cY)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let be=$at(eY.sounds,Q);
let eE=(be.place==="round");
let fb=(eE||(be.place==="canopy"));
let B=(eE?eQ:_4m(eY,be,fc,(fd??new _s()),eQ,eZ,eP));
if((B==null)){return;
}let cm=((((be.level*cY)*((($1=fd)==null?null:$1.loud)??1))*(fb?(eE?1:dY):_4e(be.near,be.far,_4f(B,eQ),be.steep)))*(be.wind?($2=i.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((cm<0.004)){return;
}let eV=(fb?(fe?0.75:0):_4d(eP,eQ,B));
let ff=(((!fe&&(eZ>=0))&&!fb)&&(($3=($at(B,0)- $at($at(eP.canopies,eZ),0)),$4=($at(B,2)- $at($at(eP.canopies,eZ),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(eP.canopies,eZ),3)));
(cm=(cm*(Math.pow(10,(((-12)*eV)/ 20))*(ff?(1 +(0.25*dY)):1))));
if((cm<0.004)){return;
}let fg=(fb?0:(fe?0.12:(0.06 +((ff?0.3:0.1)*dY))));
ab.push(($5=new _t(),($5.sound=Q),($5.spot=fc),($5.k=((($6=fd)==null?null:$6.k)??0n)),($5.stroke=(fd !=null)),($5.clip=be.clip),($5.at=B),($5.loud=cm),($5.dull=eV),($5.wet=fg),($5.start=((($7=fd)==null?null:$7.start)??0)),($5.pitch=((($8=fd)==null?null:$8.pitch)??1)),($5.take=((($9=fd)==null?null:$9.take)??0)),$5));
||||||| merged common ancestors
function _1s(cs,cf,cg,ct){let $10,$11,$12,$13,$14;{let cu,ch;const cv=(o,cx,cy,ci)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let as_=$at(cs.sounds,o);
let bT=(as_.place==="round");
let cw=(bT||(as_.place==="canopy"));
let N=(bT?cg:_1w(cs,as_,cx,(cy??new _j()),cg,cu,cf));
if((N==null)){return;
}let bA=((((as_.level*ci)*((($1=cy)==null?null:$1.loud)??1))*(cw?(bT?1:ch):_1o(as_.near,as_.far,_1p(N,cg),as_.steep)))*(as_.wind?($2=ct.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((bA<0.004)){return;
}let cn=(cw?(cz?0.75:0):_1n(cf,cg,N));
let cA=(((!cz&&(cu>=0))&&!cw)&&(($3=($at(N,0)- $at($at(cf.canopies,cu),0)),$4=($at(N,2)- $at($at(cf.canopies,cu),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(cf.canopies,cu),3)));
(bA=(bA*(Math.pow(10,(((-12)*cn)/ 20))*(cA?(1 +(0.25*ch)):1))));
if((bA<0.004)){return;
}let cB=(cw?0:(cz?0.12:(0.06 +((cA?0.3:0.1)*ch))));
B.push(($5=new _k(),($5.sound=o),($5.spot=cx),($5.k=((($6=cy)==null?null:$6.k)??0n)),($5.stroke=(cy !=null)),($5.clip=as_.clip),($5.at=N),($5.loud=bA),($5.dull=cn),($5.wet=cB),($5.start=((($7=cy)==null?null:$7.start)??0)),($5.pitch=((($8=cy)==null?null:$8.pitch)??1)),($5.take=((($9=cy)==null?null:$9.take)??0)),$5));
=======
function _1z(cP,cC,cD,Q){let $10,$11,$12,$13,$14;{let cQ,cE;const cR=(ae,cT,cU,cF)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let L=$at(cP.sounds,ae);
let cv=(L.place==="round");
let cS=(cv||(L.place==="canopy"));
let aB=(cv?cD:_23(cP,L,cT,(cU??new _o()),cD,cQ,cC));
if((aB==null)){return;
}let cd=((((L.level*cF)*((($1=cU)==null?null:$1.loud)??1))*(cS?(cv?1:cE):_1v(L.near,L.far,_1w(aB,cD),L.steep)))*(L.wind?($2=Q.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1));
if((cd<0.004)){return;
}let cK=(cS?(cV?0.75:0):_1u(cC,cD,aB));
let cW=(((!cV&&(cQ>=0))&&!cS)&&(($3=($at(aB,0)- $at($at(cC.canopies,cQ),0)),$4=($at(aB,2)- $at($at(cC.canopies,cQ),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(cC.canopies,cQ),3)));
(cd=(cd*(Math.pow(10,(((-12)*cK)/ 20))*(cW?(1 +(0.25*cE)):1))));
if((cd<0.004)){return;
}let cX=(cS?0:(cV?0.12:(0.06 +((cW?0.3:0.1)*cE))));
ap.push(($5=new _p(),($5.sound=ae),($5.spot=cT),($5.k=((($6=cU)==null?null:$6.k)??0n)),($5.stroke=(cU !=null)),($5.clip=L.clip),($5.at=aB),($5.loud=cd),($5.dull=cK),($5.wet=cX),($5.start=((($7=cU)==null?null:$7.start)??0)),($5.pitch=((($8=cU)==null?null:$8.pitch)??1)),($5.take=((($9=cU)==null?null:$9.take)??0)),$5));
>>>>>>> 3edcce127
return;
}
};
<<<<<<< HEAD
($10=_48(eP,eQ),(eZ=$10[0]),(dY=$10[1]));
let fe=$list(eP.rooms).some((v)=>((at)=>{{return at.Holds(eQ);
||||||| merged common ancestors
($10=_1i(cf,cg),(cu=$10[0]),(ch=$10[1]));
let cz=$list(cf.rooms).some((v)=>((W)=>{{return W.Holds(cg);
=======
($10=_1p(cC,cD),(cQ=$10[0]),(cE=$10[1]));
let cV=$list(cC.rooms).some((v)=>((aI)=>{{return aI.Holds(cD);
>>>>>>> 3edcce127
}
})(v));
<<<<<<< HEAD
let ab=[];
{let Q=0;
for(;(Q<eY.sounds.length);(Q=(Q + 1|0))){let be=$at(eY.sounds,Q);
if((be.walks !=null)){continue;
}let fh=eY.clips.get(be.clip);
if(!Number.isNaN(be.when)){let aO;let fi=(($11=i.evening,($11 !=null&&((aO=$11),true)))?(aO - be.when):(-Infinity));
if(((fi>(-0.25))&&(fi<$at($at(fh.takes,0),1)))){fa(Q,0,($12=new _s(),($12.k=BigInt(i.jumps)),($12.start=(i.clock - fi)),($12.pitch=1),($12.loud=1),$12),1);
||||||| merged common ancestors
let B=[];
{let o=0;
for(;(o<cs.sounds.length);(o=(o + 1|0))){let as_=$at(cs.sounds,o);
if((as_.walks !=null)){continue;
}let cC=cs.clips.get(as_.clip);
if(!Number.isNaN(as_.when)){let cD;let cE=(($11=ct.evening,($11 !=null&&((cD=$11),true)))?(cD - as_.when):(-Infinity));
if(((cE>(-0.25))&&(cE<$at($at(cC.takes,0),1)))){cv(o,0,($12=new _j(),($12.k=BigInt(ct.jumps)),($12.start=(ct.clock - cE)),($12.pitch=1),($12.loud=1),$12),1);
=======
let ap=[];
{let ae=0;
for(;(ae<cP.sounds.length);(ae=(ae + 1|0))){let L=$at(cP.sounds,ae);
if((L.walks !=null)){continue;
}let cY=cP.clips.get(L.clip);
if(!Number.isNaN(L.when)){let cZ;let da=(($11=Q.evening,($11 !=null&&((cZ=$11),true)))?(cZ - L.when):(-Infinity));
if(((da>(-0.25))&&(da<$at($at(cY.takes,0),1)))){cR(ae,0,($12=new _o(),($12.k=BigInt(Q.jumps)),($12.start=(Q.clock - da)),($12.pitch=1),($12.loud=1),$12),1);
>>>>>>> 3edcce127
}continue;
}
<<<<<<< HEAD
{let fc=0;
for(;(fc<((($13=be.at)==null?null:$13.length)??((($14=be.paths)==null?null:$14.length)??1)));(fc=(fc + 1|0))){if((fh.takes==null)){fa(Q,fc,null,(_4n(be.hours,i.hour)*((be.wet !=null)?($at(be.wet,0)+(($at(be.wet,1)- $at(be.wet,0))*i.wet)):1)));
||||||| merged common ancestors
{let cx=0;
for(;(cx<((($13=as_.at)==null?null:$13.length)??((($14=as_.paths)==null?null:$14.length)??1)));(cx=(cx + 1|0))){if((cC.takes==null)){cv(o,cx,null,(_1x(as_.hours,ct.hour)*((as_.wet !=null)?($at(as_.wet,0)+(($at(as_.wet,1)- $at(as_.wet,0))*ct.wet)):1)));
=======
{let cT=0;
for(;(cT<((($13=L.at)==null?null:$13.length)??((($14=L.paths)==null?null:$14.length)??1)));(cT=(cT + 1|0))){if((cY.takes==null)){cR(ae,cT,null,(_24(L.hours,Q.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*Q.wet)):1)));
>>>>>>> 3edcce127
continue;
}
<<<<<<< HEAD
let fj=($most($list(fh.takes),((g)=>{{return $at(g,1);
||||||| merged common ancestors
let cF=($most($list(cC.takes),((bl)=>{{return $at(bl,1);
=======
let db=($most($list(cY.takes),((bO)=>{{return $at(bO,1);
>>>>>>> 3edcce127
}
}))*1.3);
<<<<<<< HEAD
for(let bd of _4o(eY,Q,fc,(i.clock - fj),(i.clock + 0.25),i)){{if(((bd.start +($at($at(fh.takes,bd.take),1)/ bd.pitch))>i.clock)){fa(Q,fc,bd,1);
||||||| merged common ancestors
for(let ar of _1y(cs,o,cx,(ct.clock - cF),(ct.clock + 0.25),ct)){{if(((ar.start +($at($at(cC.takes,ar.take),1)/ ar.pitch))>ct.clock)){cv(o,cx,ar,1);
=======
for(let T of _25(cP,ae,cT,(Q.clock - db),(Q.clock + 0.25),Q)){{if(((T.start +($at($at(cY.takes,T.take),1)/ T.pitch))>Q.clock)){cR(ae,cT,T,1);
>>>>>>> 3edcce127
}}}
}
}
}
}
<<<<<<< HEAD
return $list($list($then($order(ab,((aY)=>{{return aY.loud;
||||||| merged common ancestors
return $list($list($then($order(B,((am)=>{{return am.loud;
=======
return $list($list($then($order(ap,((aS)=>{{return aS.loud;
>>>>>>> 3edcce127
}
<<<<<<< HEAD
}),-1),((aY)=>{{return aY.Key;
||||||| merged common ancestors
}),-1),((am)=>{{return am.Key;
=======
}),-1),((aS)=>{{return aS.Key;
>>>>>>> 3edcce127
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
<<<<<<< HEAD
function _4j(fk,aV,aU,fl){{{let bk=(((((((Math.imul((fk>>>0),374761393)>>>0)^(Math.imul((aV>>>0),668265263)>>>0))>>>0)^(Math.imul((aU>>>0),1274126177)>>>0))>>>0)^(Math.imul((fl>>>0),1103515245)>>>0))>>>0);
(bk=(Math.imul(((bk ^(bk>>>15))>>>0),2246822519)>>>0));
(bk=(Math.imul(((bk ^(bk>>>13))>>>0),3266489917)>>>0));
return(((bk ^(bk>>>16))>>>0)/ 4294967296);
||||||| merged common ancestors
function _1t(cG,aj,ai,cH){{{let ay=(((((((Math.imul((cG>>>0),374761393)>>>0)^(Math.imul((aj>>>0),668265263)>>>0))>>>0)^(Math.imul((ai>>>0),1274126177)>>>0))>>>0)^(Math.imul((cH>>>0),1103515245)>>>0))>>>0);
(ay=(Math.imul(((ay ^(ay>>>15))>>>0),2246822519)>>>0));
(ay=(Math.imul(((ay ^(ay>>>13))>>>0),3266489917)>>>0));
return(((ay ^(ay>>>16))>>>0)/ 4294967296);
=======
function _20(O,M,N,bH){{{let bb=(((((((Math.imul((O>>>0),374761393)>>>0)^(Math.imul((M>>>0),668265263)>>>0))>>>0)^(Math.imul((N>>>0),1274126177)>>>0))>>>0)^(Math.imul((bH>>>0),1103515245)>>>0))>>>0);
(bb=(Math.imul(((bb ^(bb>>>15))>>>0),2246822519)>>>0));
(bb=(Math.imul(((bb ^(bb>>>13))>>>0),3266489917)>>>0));
return(((bb ^(bb>>>16))>>>0)/ 4294967296);
>>>>>>> 3edcce127
}
}
}
<<<<<<< HEAD
function _4k(A,aw){let $1;{let aM=$at(A,0);
let bc=Infinity;
{let Q=1;
for(;(Q<A.length);(Q=(Q + 1|0))){let aV=$at(A,(Q - 1|0));
let aU=$at(A,Q);
let ay=($at(aU,0)- $at(aV,0));
let aW=($at(aU,1)- $at(aV,1));
let az=($at(aU,2)- $at(aV,2));
let fm=((ay*ay)+(az*az));
let g=Math.max(0,Math.min(1,(((($at(aw,0)- $at(aV,0))*ay)+(($at(aw,2)- $at(aV,2))*az))/((fm===0)?1:fm))));
let ax=[($at(aV,0)+(ay*g)),($at(aV,1)+(aW*g)),($at(aV,2)+(az*g))];
let fn=_4f(ax,aw);
if((fn<bc)){($1=[ax,fn],(aM=$1[0]),(bc=$1[1]));
||||||| merged common ancestors
function _1u(p,Z){let $1;{let aE=$at(p,0);
let aq=Infinity;
{let o=1;
for(;(o<p.length);(o=(o + 1|0))){let aj=$at(p,(o - 1|0));
let ai=$at(p,o);
let ab=($at(ai,0)- $at(aj,0));
let al=($at(ai,1)- $at(aj,1));
let ac=($at(ai,2)- $at(aj,2));
let cI=((ab*ab)+(ac*ac));
let bl=Math.max(0,Math.min(1,(((($at(Z,0)- $at(aj,0))*ab)+(($at(Z,2)- $at(aj,2))*ac))/((cI===0)?1:cI))));
let aa=[($at(aj,0)+(ab*bl)),($at(aj,1)+(al*bl)),($at(aj,2)+(ac*bl))];
let cJ=_1p(aa,Z);
if((cJ<aq)){($1=[aa,cJ],(aE=$1[0]),(aq=$1[1]));
=======
function _21(af,y){let $1;{let bh=$at(af,0);
let aW=Infinity;
{let ae=1;
for(;(ae<af.length);(ae=(ae + 1|0))){let M=$at(af,(ae - 1|0));
let N=$at(af,ae);
let z=($at(N,0)- $at(M,0));
let aR=($at(N,1)- $at(M,1));
let A=($at(N,2)- $at(M,2));
let dc=((z*z)+(A*A));
let bO=Math.max(0,Math.min(1,(((($at(y,0)- $at(M,0))*z)+(($at(y,2)- $at(M,2))*A))/((dc===0)?1:dc))));
let aK=[($at(M,0)+(z*bO)),($at(M,1)+(aR*bO)),($at(M,2)+(A*bO))];
let dd=_1w(aK,y);
if((dd<aW)){($1=[aK,dd],(bh=$1[0]),(aW=$1[1]));
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
return aM;
||||||| merged common ancestors
return aE;
=======
return bh;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4l(A,aw){{return _4f(_4k(A,aw),aw);
||||||| merged common ancestors
function _1v(p,Z){{return _1p(_1u(p,Z),Z);
=======
function _22(af,y){{return _1w(_21(af,y),y);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4m(eY,be,fc,dW,eQ,eZ,eP){{if((be.at !=null)){return $at(be.at,fc);
}if((be.line !=null)){return _4k(be.line,eQ);
}if((be.paths !=null)){let aV=$at($at(be.paths,fc),0);
let aU=$at($at(be.paths,fc),1);
return [($at(aV,0)+(($at(aU,0)- $at(aV,0))*dW.along)),($at(aV,1)+(($at(aU,1)- $at(aV,1))*dW.along)),($at(aV,2)+(($at(aU,2)- $at(aV,2))*dW.along))];
||||||| merged common ancestors
function _1w(cs,as_,cx,cK,cg,cu,cf){{if((as_.at !=null)){return $at(as_.at,cx);
}if((as_.line !=null)){return _1u(as_.line,cg);
}if((as_.paths !=null)){let aj=$at($at(as_.paths,cx),0);
let ai=$at($at(as_.paths,cx),1);
return [($at(aj,0)+(($at(ai,0)- $at(aj,0))*cK.along)),($at(aj,1)+(($at(ai,1)- $at(aj,1))*cK.along)),($at(aj,2)+(($at(ai,2)- $at(aj,2))*cK.along))];
=======
function _23(cP,L,cT,de,cD,cQ,cC){{if((L.at !=null)){return $at(L.at,cT);
}if((L.line !=null)){return _21(L.line,cD);
}if((L.paths !=null)){let M=$at($at(L.paths,cT),0);
let N=$at($at(L.paths,cT),1);
return [($at(M,0)+(($at(N,0)- $at(M,0))*de.along)),($at(M,1)+(($at(N,1)- $at(M,1))*de.along)),($at(M,2)+(($at(N,2)- $at(M,2))*de.along))];
>>>>>>> 3edcce127
}
<<<<<<< HEAD
if((eZ<0)){return null;
}let ct=$at(eP.canopies,eZ);
if((be.place !=="rim")){return [($at(ct,0)+(($at(eQ,0)- $at(ct,0))*0.6)),$at(ct,1),($at(ct,2)+(($at(eQ,2)- $at(ct,2))*0.6))];
}let bP=(Math.atan2(($at(eQ,2)- $at(ct,2)),($at(eQ,0)- $at(ct,0)))+(2.4*(_4p(eY.seed,BigInt(eZ),dW.k,9)- 0.5)));
return [($at(ct,0)+(Math.cos(bP)*$at(ct,3))),($at(eQ,1)- 1.4),($at(ct,2)+(Math.sin(bP)*$at(ct,3)))];
||||||| merged common ancestors
if((cu<0)){return null;
}let bI=$at(cf.canopies,cu);
if((as_.place !=="rim")){return [($at(bI,0)+(($at(cg,0)- $at(bI,0))*0.6)),$at(bI,1),($at(bI,2)+(($at(cg,2)- $at(bI,2))*0.6))];
}let bc=(Math.atan2(($at(cg,2)- $at(bI,2)),($at(cg,0)- $at(bI,0)))+(2.4*(_1z(cs.seed,BigInt(cu),cK.k,9)- 0.5)));
return [($at(bI,0)+(Math.cos(bc)*$at(bI,3))),($at(cg,1)- 1.4),($at(bI,2)+(Math.sin(bc)*$at(bI,3)))];
=======
if((cQ<0)){return null;
}let K=$at(cC.canopies,cQ);
if((L.place !=="rim")){return [($at(K,0)+(($at(cD,0)- $at(K,0))*0.6)),$at(K,1),($at(K,2)+(($at(cD,2)- $at(K,2))*0.6))];
}let bE=(Math.atan2(($at(cD,2)- $at(K,2)),($at(cD,0)- $at(K,0)))+(2.4*(_26(cP.seed,BigInt(cQ),de.k,9)- 0.5)));
return [($at(K,0)+(Math.cos(bE)*$at(K,3))),($at(cD,1)- 1.4),($at(K,2)+(Math.sin(bE)*$at(K,3)))];
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4n(fo,fp){{if((fo==null)){return 1;
}let bk=(((fp % 24)+ 24)% 24);
{let Q=0;
for(;(Q<fo.length);(Q=(Q + 1|0))){let aV=$at(fo,Q);
let aU=$at(fo,$rem((Q + 1|0),fo.length));
let fj=((($at(aU,0)- $at(aV,0))+ 24)% 24);
let aO=(((bk - $at(aV,0))+ 24)% 24);
if((fj===0)){(fj=24);
}if((aO<=fj)){return($at(aV,1)+((($at(aU,1)- $at(aV,1))*aO)/ fj));
||||||| merged common ancestors
function _1x(cL,cM){{if((cL==null)){return 1;
}let ay=(((cM % 24)+ 24)% 24);
{let o=0;
for(;(o<cL.length);(o=(o + 1|0))){let aj=$at(cL,o);
let ai=$at(cL,$rem((o + 1|0),cL.length));
let cF=((($at(ai,0)- $at(aj,0))+ 24)% 24);
let cD=(((ay - $at(aj,0))+ 24)% 24);
if((cF===0)){(cF=24);
}if((cD<=cF)){return($at(aj,1)+((($at(ai,1)- $at(aj,1))*cD)/ cF));
=======
function _24(df,dg){{if((df==null)){return 1;
}let bb=(((dg % 24)+ 24)% 24);
{let ae=0;
for(;(ae<df.length);(ae=(ae + 1|0))){let M=$at(df,ae);
let N=$at(df,$rem((ae + 1|0),df.length));
let db=((($at(N,0)- $at(M,0))+ 24)% 24);
let cZ=(((bb - $at(M,0))+ 24)% 24);
if((db===0)){(db=24);
}if((cZ<=db)){return($at(M,1)+((($at(N,1)- $at(M,1))*cZ)/ db));
>>>>>>> 3edcce127
}}
}
return 0;
}
}
<<<<<<< HEAD
function _4o(eY,Q,fc,aE,O,i){let $1,$2;{let be=$at(eY.sounds,Q);
let fq=[];
let bu=BigInt((Math.imul(Q,97)+ fc|0));
let fr=(($1=be.paths)==null?null:$at($1,fc));
let bD=((fr !=null)?(_4f($at(fr,0),$at(fr,1))/ be.pace):((be.bout !=null)?$at(be.bout,0):0));
let eE=((bD>0)?(bD +((be.rests>=0)?be.rests:$at(be.bout,1))):0);
let cY=((_4n(be.hours,i.hour)*((be.wet !=null)?($at(be.wet,0)+(($at(be.wet,1)- $at(be.wet,0))*i.wet)):1))*(be.stirred?i.stirred:1));
let bA=(eY.clips.get(be.clip).takes.length>>1);
let fs=((be.pitch !=null)?$at(be.pitch,0):0.95);
let bg=((be.pitch !=null)?$at(be.pitch,1):1.06);
{let bd=$l($dl(Math.floor((aE / be.every)))- 1n);
for(;((Number(bd)*be.every)<=O);(bd=$l(bd + 1n))){let ft=((Number(bd)+(be.loose*_4p(eY.seed,bu,bd,1)))*be.every);
if(((ft<aE)||(ft>O))){continue;
}let eG=0;
let fu=_4p(eY.seed,bu,bd,2);
if((eE>0)){let fv=(ft +(eE*_4p(eY.seed,bu,0n,3)));
let fw=$dl(Math.floor((fv / eE)));
(eG=((fv -(Number(fw)*eE))/ bD));
if((eG>1)){continue;
}if((_4p(eY.seed,bu,fw,4)<0.5)){(eG=(1 - eG));
}(fu=_4p(eY.seed,bu,fw,5));
||||||| merged common ancestors
function _1y(cs,o,cx,ba,l,ct){let $1,$2;{let as_=$at(cs.sounds,o);
let cN=[];
let aJ=BigInt((Math.imul(o,97)+ cx|0));
let cO=(($1=as_.paths)==null?null:$at($1,cx));
let aT=((cO !=null)?(_1p($at(cO,0),$at(cO,1))/ as_.pace):((as_.bout !=null)?$at(as_.bout,0):0));
let bT=((aT>0)?(aT +((as_.rests>=0)?as_.rests:$at(as_.bout,1))):0);
let ci=((_1x(as_.hours,ct.hour)*((as_.wet !=null)?($at(as_.wet,0)+(($at(as_.wet,1)- $at(as_.wet,0))*ct.wet)):1))*(as_.stirred?ct.stirred:1));
let aQ=(cs.clips.get(as_.clip).takes.length>>1);
let cP=((as_.pitch !=null)?$at(as_.pitch,0):0.95);
let au=((as_.pitch !=null)?$at(as_.pitch,1):1.06);
{let ar=$l($dl(Math.floor((ba / as_.every)))- 1n);
for(;((Number(ar)*as_.every)<=l);(ar=$l(ar + 1n))){let cQ=((Number(ar)+(as_.loose*_1z(cs.seed,aJ,ar,1)))*as_.every);
if(((cQ<ba)||(cQ>l))){continue;
}let bW=0;
let cR=_1z(cs.seed,aJ,ar,2);
if((bT>0)){let cS=(cQ +(bT*_1z(cs.seed,aJ,0n,3)));
let cT=$dl(Math.floor((cS / bT)));
(bW=((cS -(Number(cT)*bT))/ aT));
if((bW>1)){continue;
}if((_1z(cs.seed,aJ,cT,4)<0.5)){(bW=(1 - bW));
}(cR=_1z(cs.seed,aJ,cT,5));
=======
function _25(cP,ae,cT,bC,x,Q){let $1,$2;{let L=$at(cP.sounds,ae);
let dh=[];
let bm=BigInt((Math.imul(ae,97)+ cT|0));
let di=(($1=L.paths)==null?null:$at($1,cT));
let R=((di !=null)?(_1w($at(di,0),$at(di,1))/ L.pace):((L.bout !=null)?$at(L.bout,0):0));
let cv=((R>0)?(R +((L.rests>=0)?L.rests:$at(L.bout,1))):0);
let cF=((_24(L.hours,Q.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*Q.wet)):1))*(L.stirred?Q.stirred:1));
let bt=(cP.clips.get(L.clip).takes.length>>1);
let dj=((L.pitch !=null)?$at(L.pitch,0):0.95);
let h=((L.pitch !=null)?$at(L.pitch,1):1.06);
{let T=$l($dl(Math.floor((bC / L.every)))- 1n);
for(;((Number(T)*L.every)<=x);(T=$l(T + 1n))){let dk=((Number(T)+(L.loose*_26(cP.seed,bm,T,1)))*L.every);
if(((dk<bC)||(dk>x))){continue;
}let f=0;
let dl=_26(cP.seed,bm,T,2);
if((cv>0)){let dm=(dk +(cv*_26(cP.seed,bm,0n,3)));
let dn=$dl(Math.floor((dm / cv)));
(f=((dm -(Number(dn)*cv))/ R));
if((f>1)){continue;
}if((_26(cP.seed,bm,dn,4)<0.5)){(f=(1 - f));
}(dl=_26(cP.seed,bm,dn,5));
>>>>>>> 3edcce127
}
<<<<<<< HEAD
if((fu>=cY)){continue;
}fq.push(($2=new _s(),($2.spot=fc),($2.k=bd),($2.start=ft),($2.along=eG),($2.take=((bA>0)?(Math.imul(Number(BigInt.asIntN(32,(bd&1n))),bA)+ $i(Math.floor((_4p(eY.seed,bu,bd,6)*bA)))|0):0)),($2.pitch=(fs +((bg - fs)*_4p(eY.seed,bu,bd,7)))),($2.loud=(0.72 +(0.28*_4p(eY.seed,bu,bd,8)))),$2));
||||||| merged common ancestors
if((cR>=ci)){continue;
}cN.push(($2=new _j(),($2.spot=cx),($2.k=ar),($2.start=cQ),($2.along=bW),($2.take=((aQ>0)?(Math.imul(Number(BigInt.asIntN(32,(ar&1n))),aQ)+ $i(Math.floor((_1z(cs.seed,aJ,ar,6)*aQ)))|0):0)),($2.pitch=(cP +((au - cP)*_1z(cs.seed,aJ,ar,7)))),($2.loud=(0.72 +(0.28*_1z(cs.seed,aJ,ar,8)))),$2));
=======
if((dl>=cF)){continue;
}dh.push(($2=new _o(),($2.spot=cT),($2.k=T),($2.start=dk),($2.along=f),($2.take=((bt>0)?(Math.imul(Number(BigInt.asIntN(32,(T&1n))),bt)+ $i(Math.floor((_26(cP.seed,bm,T,6)*bt)))|0):0)),($2.pitch=(dj +((h - dj)*_26(cP.seed,bm,T,7)))),($2.loud=(0.72 +(0.28*_26(cP.seed,bm,T,8)))),$2));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
return fq;
||||||| merged common ancestors
return cN;
=======
return dh;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4p(fk,aV,aU,fl){{return _4j(fk,Number(BigInt.asIntN(32,aV)),Number(BigInt.asIntN(32,aU)),fl);
||||||| merged common ancestors
function _1z(cG,aj,ai,cH){{return _1t(cG,Number(BigInt.asIntN(32,aj)),Number(BigInt.asIntN(32,ai)),cH);
=======
function _26(O,M,N,bH){{return _20(O,Number(BigInt.asIntN(32,M)),Number(BigInt.asIntN(32,N)),bH);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4q(fx){{return((0.62 +(0.24*Math.sin(((fx*0.19)+(1.7*Math.sin((fx*0.037)))))))+(0.14*Math.sin(((fx*0.43)+ 2))));
||||||| merged common ancestors
function _20(cU){{return((0.62 +(0.24*Math.sin(((cU*0.19)+(1.7*Math.sin((cU*0.037)))))))+(0.14*Math.sin(((cU*0.43)+ 2))));
=======
function _27(ab){{return((0.62 +(0.24*Math.sin(((ab*0.19)+(1.7*Math.sin((ab*0.037)))))))+(0.14*Math.sin(((ab*0.43)+ 2))));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4r(av){{return Math.abs(av);
||||||| merged common ancestors
function _21(Y){{return Math.abs(Y);
=======
function _28(aJ){{return Math.abs(aJ);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4s(aW,ay){{return $f(Math.atan2(aW,ay));
||||||| merged common ancestors
function _22(al,ab){{return $f(Math.atan2(al,ab));
=======
function _29(aR,z){{return $f(Math.atan2(aR,z));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4t(av){{return $f(Math.ceil(av));
||||||| merged common ancestors
function _23(Y){{return $f(Math.ceil(Y));
=======
function _2a(aJ){{return $f(Math.ceil(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4u(fy,fz,fA){{if((fy<fz)){(fy=fz);
}else{if((fy>fA)){(fy=fA);
}}return fy;
||||||| merged common ancestors
function _24(cV,cW,cX){{if((cV<cW)){(cV=cW);
}else{if((cV>cX)){(cV=cX);
}}return cV;
=======
function _2b(do_,dp,dq){{if((do_<dp)){(do_=dp);
}else{if((do_>dq)){(do_=dq);
}}return do_;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4v(fy,fz,fA){{if((fy<fz)){(fy=fz);
}else{if((fy>fA)){(fy=fA);
}}return fy;
||||||| merged common ancestors
function _25(cV,cW,cX){{if((cV<cW)){(cV=cW);
}else{if((cV>cX)){(cV=cX);
}}return cV;
=======
function _2c(do_,dp,dq){{if((do_<dp)){(do_=dp);
}else{if((do_>dq)){(do_=dq);
}}return do_;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4w(fy){{if((fy<0)){return 0;
}if((fy>1)){return 1;
}return fy;
||||||| merged common ancestors
function _26(cV){{if((cV<0)){return 0;
}if((cV>1)){return 1;
}return cV;
=======
function _2d(do_){{if((do_<0)){return 0;
}if((do_>1)){return 1;
}return do_;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4x(av){{return $f(Math.cos(av));
||||||| merged common ancestors
function _27(Y){{return $f(Math.cos(Y));
=======
function _2e(aJ){{return $f(Math.cos(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4y(fB,fC){let $1;{let fD=($1=$f(fC - fB),_4u($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((fD>180)){(fD=$f(fD - 360));
}return fD;
||||||| merged common ancestors
function _28(cY,cZ){let $1;{let da=($1=$f(cZ - cY),_24($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((da>180)){(da=$f(da - 360));
}return da;
=======
function _2f(dr,ds){let $1;{let dt=($1=$f(ds - dr),_2b($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((dt>180)){(dt=$f(dt - 360));
}return dt;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _4z(fE){{return $f(Math.exp(fE));
||||||| merged common ancestors
function _29(db){{return $f(Math.exp(db));
=======
function _2g(du){{return $f(Math.exp(du));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _50(av){{return $f(Math.floor(av));
||||||| merged common ancestors
function _2a(Y){{return $f(Math.floor(Y));
=======
function _2h(aJ){{return $f(Math.floor(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _51(fy){{return((fy<=0.040449999272823334)?$f(fy / 12.920000076293945):$f(Math.pow($f($f(fy + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
||||||| merged common ancestors
function _2b(cV){{return((cV<=0.040449999272823334)?$f(cV / 12.920000076293945):$f(Math.pow($f($f(cV + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
=======
function _2i(aJ){{return $i(Math.floor(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _52(aV,aU,fy){{return((aV !==aU)?_4w($f($f(fy - aV)/ $f(aU - aV))):0);
||||||| merged common ancestors
function _2c(aj,ai,bl){{return $f(aj + $f($f(ai - aj)*_26(bl)));
=======
function _2j(do_){{return((do_<=0.040449999272823334)?$f(do_ / 12.920000076293945):$f(Math.pow($f($f(do_ + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _53(aV,aU,g){{return $f(aV + $f($f(aU - aV)*_4w(g)));
||||||| merged common ancestors
function _2d(aj,ai){{return((aj>ai)?aj:ai);
=======
function _2k(M,N,bO){{return $f(M + $f($f(N - M)*_2d(bO)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _54(aV,aU){{return((aV>aU)?aV:aU);
||||||| merged common ancestors
function _2e(aj,ai){{return((aj>ai)?aj:ai);
=======
function _2l(M,N){{return((M>N)?M:N);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _55(aV,aU){{return((aV>aU)?aV:aU);
||||||| merged common ancestors
function _2f(aj,ai){{return((aj<ai)?aj:ai);
=======
function _2m(M,N){{return((M>N)?M:N);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _56(aV,aU){{return((aV<aU)?aV:aU);
||||||| merged common ancestors
function _2g(cY,cZ,dc){{return((Math.abs($f(cZ - cY))<=dc)?cZ:$f(cY + $f((($f(cZ - cY)>=0)?1:(-1))*dc)));
=======
function _2n(M,N){{return((M<N)?M:N);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _57(fB,fC,fF){{return((Math.abs($f(fC - fB))<=fF)?fC:$f(fB + $f((($f(fC - fB)>=0)?1:(-1))*fF)));
||||||| merged common ancestors
function _2h(Y,Z){{return $f(Math.pow(Y,Z));
=======
function _2o(dr,ds,dv){{return((Math.abs($f(ds - dr))<=dv)?ds:$f(dr + $f((($f(ds - dr)>=0)?1:(-1))*dv)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _58(av,aw){{return $f(Math.pow(av,aw));
||||||| merged common ancestors
function _2i(bl,dd){{return _24($f(bl - $f($f(Math.floor($f(bl / dd)))*dd)),0,dd);
=======
function _2p(aJ,y){{return $f(Math.pow(aJ,y));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _59(g,cA){{return _4u($f(g - $f($f(Math.floor($f(g / cA)))*cA)),0,cA);
||||||| merged common ancestors
function _2j(Y){{return((Y>=0)?1:(-1));
=======
function _2q(bO,dw){{return _2b($f(bO - $f($f(Math.floor($f(bO / dw)))*dw)),0,dw);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5a(av){{return((av>=0)?1:(-1));
||||||| merged common ancestors
function _2k(Y){{return $f(Math.sin(Y));
=======
function _2r(aJ){{return $i($round(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5b(av){{return $f(Math.sin(av));
||||||| merged common ancestors
function _2l(Y){{return $f(Math.sqrt(Y));
=======
function _2s(aJ){{return((aJ>=0)?1:(-1));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5c(av){{return $f(Math.sqrt(av));
||||||| merged common ancestors
function _2m(de,df){{return $f($f(de.x*df.x)+ $f(de.y*df.y));
=======
function _2t(aJ){{return $f(Math.sin(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5d(ay,aW,az){{let fG=$f($f(ay*0.01745329238474369)*0.5);
let fH=$f($f(aW*0.01745329238474369)*0.5);
let fI=$f($f(az*0.01745329238474369)*0.5);
let fJ=$f(Math.sin(fG));
let fK=$f(Math.cos(fG));
let fL=$f(Math.sin(fH));
let fM=$f(Math.cos(fH));
let fN=$f(Math.sin(fI));
let fO=$f(Math.cos(fI));
return new _v().$new($f($f($f(fM*fJ)*fO)+ $f($f(fL*fK)*fN)),$f($f($f(fL*fK)*fO)- $f($f(fM*fJ)*fN)),$f($f($f(fM*fK)*fN)- $f($f(fL*fJ)*fO)),$f($f($f(fM*fK)*fO)+ $f($f(fL*fJ)*fN)));
||||||| merged common ancestors
function _2n(aj,ai,bl){{(bl=_26(bl));
return new _m().$new($f(aj.x + $f($f(ai.x - aj.x)*bl)),$f(aj.y + $f($f(ai.y - aj.y)*bl)));
=======
function _2u(aJ){{return $f(Math.sqrt(aJ));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5e(fP,fQ){{let ay=$f(fP.x*2);
let aW=$f(fP.y*2);
let az=$f(fP.z*2);
let fR=$f(fP.x*ay);
let fS=$f(fP.y*aW);
let fT=$f(fP.z*az);
let fU=$f(fP.x*aW);
let fV=$f(fP.x*az);
let fW=$f(fP.y*az);
let fX=$f(fP.w*ay);
let fY=$f(fP.w*aW);
let fZ=$f(fP.w*az);
return new _x().$new_Single_Single_Single($f($f($f($f(1 - $f(fS + fT))*fQ.x)+ $f($f(fU - fZ)*fQ.y))+ $f($f(fV + fY)*fQ.z)),$f($f($f($f(fU + fZ)*fQ.x)+ $f($f(1 - $f(fR + fT))*fQ.y))+ $f($f(fW - fX)*fQ.z)),$f($f($f($f(fV - fY)*fQ.x)+ $f($f(fW + fX)*fQ.y))+ $f($f(1 - $f(fR + fS))*fQ.z)));
||||||| merged common ancestors
function _2o(aj,aS){{return new _m().$new($f(aj.x*aS),$f(aj.y*aS));
=======
function _2v(dx,dy){{return $f($f(dx.x*dy.x)+ $f(dx.y*dy.y));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5f(ga,gb){{return $f($f(ga.x*gb.x)+ $f(ga.y*gb.y));
||||||| merged common ancestors
function _2p(aj,ai){{return new _m().$new($f(aj.x + ai.x),$f(aj.y + ai.y));
=======
function _2w(M,N,bO){{(bO=_2d(bO));
return new _r().$new($f(M.x + $f($f(N.x - M.x)*bO)),$f(M.y + $f($f(N.y - M.y)*bO)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5g(aV,aU,g){{(g=_4w(g));
return new _w().$new($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)));
||||||| merged common ancestors
function _2q(aj){{return new _m().$new((-aj.x),(-aj.y));
=======
function _2x(M,bv){{return new _r().$new($f(M.x*bv),$f(M.y*bv));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5h(aV,bC){{return new _w().$new($f(aV.x*bC),$f(aV.y*bC));
||||||| merged common ancestors
function _2r(aj,ai){{return new _m().$new($f(aj.x - ai.x),$f(aj.y - ai.y));
=======
function _2y(M,N){{return new _r().$new($f(M.x + N.x),$f(M.y + N.y));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5i(aV,aU){{return new _w().$new($f(aV.x + aU.x),$f(aV.y + aU.y));
||||||| merged common ancestors
function _2s(aj,aS){{return new _m().$new($f(aj.x / aS),$f(aj.y / aS));
=======
function _2z(M){{return new _r().$new((-M.x),(-M.y));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5j(aV){{return new _w().$new((-aV.x),(-aV.y));
||||||| merged common ancestors
function _2t(){{return new _m().$new(0,0);
=======
function _30(M,N){{return new _r().$new($f(M.x - N.x),$f(M.y - N.y));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5k(aV,aU){{return new _w().$new($f(aV.x - aU.x),$f(aV.y - aU.y));
||||||| merged common ancestors
function _2u(de,df){{return $f($f($f(de.x*df.x)+ $f(de.y*df.y))+ $f(de.z*df.z));
=======
function _31(M,bv){{return new _r().$new($f(M.x / bv),$f(M.y / bv));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5l(aV,bC){{return new _w().$new($f(aV.x / bC),$f(aV.y / bC));
||||||| merged common ancestors
function _2v(aj,ai,bl){{(bl=_26(bl));
return new _n().$new_Single_Single_Single($f(aj.x + $f($f(ai.x - aj.x)*bl)),$f(aj.y + $f($f(ai.y - aj.y)*bl)),$f(aj.z + $f($f(ai.z - aj.z)*bl)));
=======
function _32(){{return new _r().$new(0,0);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5m(){{return new _w().$new(0,0);
||||||| merged common ancestors
function _2w(aj,ai){{return new _n().$new_Single_Single_Single($f(aj.x - ai.x),$f(aj.y - ai.y),$f(aj.z - ai.z));
=======
function _33(dx,dy){{return $f($f($f(dx.x*dy.x)+ $f(dx.y*dy.y))+ $f(dx.z*dy.z));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5n(ga,gb){{return $f($f($f(ga.x*gb.x)+ $f(ga.y*gb.y))+ $f(ga.z*gb.z));
||||||| merged common ancestors
function _2x(aj,aS){{return new _n().$new_Single_Single_Single($f(aj.x / aS),$f(aj.y / aS),$f(aj.z / aS));
=======
function _34(M,N,bO){{(bO=_2d(bO));
return new _s().$new_Single_Single_Single($f(M.x + $f($f(N.x - M.x)*bO)),$f(M.y + $f($f(N.y - M.y)*bO)),$f(M.z + $f($f(N.z - M.z)*bO)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _5o(aV,aU,g){{(g=_4w(g));
return new _x().$new_Single_Single_Single($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)),$f(aV.z + $f($f(aU.z - aV.z)*g)));
}
}
function _5p(gc){{return $f(Math.sqrt($f($f($f(gc.x*gc.x)+ $f(gc.y*gc.y))+ $f(gc.z*gc.z))));
}
}
function _5q(fB,fC,gd){{let ay=$f(fC.x - fB.x);
let aW=$f(fC.y - fB.y);
let az=$f(fC.z - fB.z);
let bR=$f($f($f(ay*ay)+ $f(aW*aW))+ $f(az*az));
if(((bR===0)||((gd>=0)&&(bR<=$f(gd*gd))))){return fC;
}let ge=$f(Math.sqrt(bR));
return new _x().$new_Single_Single_Single($f(fB.x + $f($f(ay / ge)*gd)),$f(fB.y + $f($f(aW / ge)*gd)),$f(fB.z + $f($f(az / ge)*gd)));
}
}
function _5r(fy){{let aX=_5p(fy);
return((aX>9.999999747378752E-06)?_5x(fy,aX):_5z());
}
}
function _5s(){{return new _x().$new_Single_Single_Single(0,(-1),0);
}
}
function _5t(){{return new _x().$new_Single_Single_Single(0,0,1);
}
}
function _5u(aV,bC){{return new _x().$new_Single_Single_Single($f(aV.x*bC),$f(aV.y*bC),$f(aV.z*bC));
}
}
function _5v(aV,aU){{return new _x().$new_Single_Single_Single($f(aV.x + aU.x),$f(aV.y + aU.y),$f(aV.z + aU.z));
}
}
function _5w(aV,aU){{return new _x().$new_Single_Single_Single($f(aV.x - aU.x),$f(aV.y - aU.y),$f(aV.z - aU.z));
}
}
function _5x(aV,bC){{return new _x().$new_Single_Single_Single($f(aV.x / bC),$f(aV.y / bC),$f(aV.z / bC));
}
}
function _5y(){{return new _x().$new_Single_Single_Single(0,1,0);
}
}
function _5z(){{return new _x().$new_Single_Single_Single(0,0,0);
}
}
function _60(eG,gf){{let eT=0;
let eU=(eG.length - 1|0);
{while((((eU - eT|0)>1))){let gg=((eT + eU|0)/ 2|0);
if(($at(eG,gg)<=gf)){(eT=gg);
}else{(eU=gg);
||||||| merged common ancestors
function _2y(bW,dg){{let cl=0;
let cm=(bW.length - 1|0);
{while((((cm - cl|0)>1))){let dh=((cl + cm|0)/ 2|0);
if(($at(bW,dh)<=dg)){(cl=dh);
}else{(cm=dh);
=======
function _35(M,N){{return new _s().$new_Single_Single_Single($f(M.x - N.x),$f(M.y - N.y),$f(M.z - N.z));
}
}
function _36(M,bv){{return new _s().$new_Single_Single_Single($f(M.x / bv),$f(M.y / bv),$f(M.z / bv));
}
}
function _37(f,dz){{let cI=0;
let cJ=(f.length - 1|0);
{while((((cJ - cI|0)>1))){let dA=((cI + cJ|0)/ 2|0);
if(($at(f,dA)<=dz)){(cI=dA);
}else{(cJ=dA);
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
let bZ=$f($at(eG,eU)- $at(eG,eT));
return [eT,((bZ>9.999999747378752E-06)?$f($f(gf - $at(eG,eT))/ bZ):0)];
||||||| merged common ancestors
let bm=$f($at(bW,cm)- $at(bW,cl));
return [cl,((bm>9.999999747378752E-06)?$f($f(dg - $at(bW,cl))/ bm):0)];
=======
let bP=$f($at(f,cJ)- $at(f,cI));
return [cI,((bP>9.999999747378752E-06)?$f($f(dz - $at(f,cI))/ bP):0)];
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _61(aV,aU){{return $f($f(((aV>aU)?aV:aU)+ 0.05000000074505806)/ $f(((aV<aU)?aV:aU)+ 0.05000000074505806));
||||||| merged common ancestors
function _2z(aj,ai){{return $f($f(((aj>ai)?aj:ai)+ 0.05000000074505806)/ $f(((aj<ai)?aj:ai)+ 0.05000000074505806));
=======
function _38(M,N){{return $f($f(((M>N)?M:N)+ 0.05000000074505806)/ $f(((M<N)?M:N)+ 0.05000000074505806));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _62(A,d){let $1,$2,$3,$4,$5;{let gh=new _z();
let ab=A.words;
let gi=A.wide;
let gj=A.space;
let cT=(-gj);
for(let gk of gi){{(cT=$f(cT + $f(gk + gj)));
||||||| merged common ancestors
function _30(p,di){let $1,$2,$3,$4,$5;{let dj=new _p();
let B=p.words;
let dk=p.wide;
let dl=p.space;
let dm=(-dl);
for(let dn of dk){{(dm=$f(dm + $f(dn + dl)));
=======
function _39(af,dB){let $1,$2,$3,$4,$5;{let dC=new _u();
let ap=af.words;
let dD=af.wide;
let dE=af.space;
let dF=(-dE);
for(let dG of dD){{(dF=$f(dF + $f(dG + dE)));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
let ay=0;
let gl=(-1);
let cn=0;
let gm=0;
let gn=0;
let go=0;
{let Q=0;
for(;(Q<ab.length);(Q=(Q + 1|0))){let gp=((Q>0)&&_65($at(ab,(Q - 1|0))));
if(gp){(gm=(gm + 1|0));
}if((((gl<0)||($f($f(ay + gj)+ $at(gi,Q))>d))||((gp&&(ay>$f(d*0.44999998807907104)))&&(cT>$f(d*0.30000001192092896))))){if(((gl>=0)&&gp)){(gn=(gn + 1|0));
}(gl=(gl + 1|0));
gh.rows.push(0);
(ay=(-gj));
(go=0);
||||||| merged common ancestors
let ab=0;
let do_=(-1);
let bB=0;
let dp=0;
let dq=0;
let dr=0;
{let o=0;
for(;(o<B.length);(o=(o + 1|0))){let ds=((o>0)&&_33($at(B,(o - 1|0))));
if(ds){(dp=(dp + 1|0));
}if((((do_<0)||($f($f(ab + dl)+ $at(dk,o))>di))||((ds&&(ab>$f(di*0.44999998807907104)))&&(dm>$f(di*0.30000001192092896))))){if(((do_>=0)&&ds)){(dq=(dq + 1|0));
}(do_=(do_ + 1|0));
dj.rows.push(0);
(ab=(-dl));
(dr=0);
=======
let z=0;
let dH=(-1);
let ce=0;
let dI=0;
let dJ=0;
let dK=0;
{let ae=0;
for(;(ae<ap.length);(ae=(ae + 1|0))){let dL=((ae>0)&&_3c($at(ap,(ae - 1|0))));
if(dL){(dI=(dI + 1|0));
}if((((dH<0)||($f($f(z + dE)+ $at(dD,ae))>dB))||((dL&&(z>$f(dB*0.44999998807907104)))&&(dF>$f(dB*0.30000001192092896))))){if(((dH>=0)&&dL)){(dJ=(dJ + 1|0));
}(dH=(dH + 1|0));
dC.rows.push(0);
(z=(-dE));
(dK=0);
>>>>>>> 3edcce127
}
<<<<<<< HEAD
(ay=$f(ay + gj));
let gq=((_1j($at(ab,Q))>0)?cn:($1=(cn - 1|0),((0>$1)?0:$1)));
gh.parts.push(($2=new _12(),($2.row=gl),($2.word=gq),($2.from=ay),($2.to=$f(ay + $at(gi,Q))),$2));
if((A.advance==null)){(ay=$f(ay + $at(gi,Q)));
}else{for(let ct of $chars($at(ab,Q))){{gh.letters.push(($3=new _10(),($3.c=ct),($3.x=ay),($3.row=gl),($3.word=gq),($3.part=Q),$3));
(ay=$f(ay + A.advance(ct)));
||||||| merged common ancestors
(ab=$f(ab + dl));
let dt=((_13($at(B,o))>0)?bB:($1=(bB - 1|0),((0>$1)?0:$1)));
dj.parts.push(($2=new _s(),($2.row=do_),($2.word=dt),($2.from=ab),($2.to=$f(ab + $at(dk,o))),$2));
if((p.advance==null)){(ab=$f(ab + $at(dk,o)));
}else{for(let bI of $chars($at(B,o))){{dj.letters.push(($3=new _q(),($3.c=bI),($3.x=ab),($3.row=do_),($3.word=dt),($3.part=o),$3));
(ab=$f(ab + p.advance(bI)));
=======
(z=$f(z + dE));
let dM=((_19($at(ap,ae))>0)?ce:($1=(ce - 1|0),((0>$1)?0:$1)));
dC.parts.push(($2=new _x(),($2.row=dH),($2.word=dM),($2.from=z),($2.to=$f(z + $at(dD,ae))),$2));
if((af.advance==null)){(z=$f(z + $at(dD,ae)));
}else{for(let K of $chars($at(ap,ae))){{dC.letters.push(($3=new _v(),($3.c=K),($3.x=z),($3.row=dH),($3.word=dM),($3.part=ae),$3));
(z=$f(z + af.advance(K)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
}$put(gh.rows,gl,ay);
(cT=$f(cT - $f($at(gi,Q)+ gj)));
(go=(go + 1|0));
if((_1j($at(ab,Q))>0)){(cn=(cn + 1|0));
||||||| merged common ancestors
}$put(dj.rows,do_,ab);
(dm=$f(dm - $f($at(dk,o)+ dl)));
(dr=(dr + 1|0));
if((_13($at(B,o))>0)){(bB=(bB + 1|0));
=======
}$put(dC.rows,dH,z);
(dF=$f(dF - $f($at(dD,ae)+ dE)));
(dK=(dK + 1|0));
if((_19($at(ap,ae))>0)){(ce=(ce + 1|0));
>>>>>>> 3edcce127
}}
}
<<<<<<< HEAD
(gh.lines=gh.rows.length);
for(let at of gh.rows){{(gh.wide=($4=gh.wide,(($4>at)?$4:at)));
||||||| merged common ancestors
(dj.lines=dj.rows.length);
for(let W of dj.rows){{(dj.wide=($4=dj.wide,(($4>W)?$4:W)));
=======
(dC.lines=dC.rows.length);
for(let aI of dC.rows){{(dC.wide=($4=dC.wide,(($4>aI)?$4:aI)));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
if((gh.lines>1)){(gh.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(gh.rows,1,$at)/ gh.wide)),((0>$5)?0:$5))+((go<2)?0.30000001192092896:0))+(((gm>0)&&(gn===0))?0.25:0)));
}return gh;
||||||| merged common ancestors
if((dj.lines>1)){(dj.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(dj.rows,1,$at)/ dj.wide)),((0>$5)?0:$5))+((dr<2)?0.30000001192092896:0))+(((dp>0)&&(dq===0))?0.25:0)));
}return dj;
=======
if((dC.lines>1)){(dC.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(dC.rows,1,$at)/ dC.wide)),((0>$5)?0:$5))+((dK<2)?0.30000001192092896:0))+(((dI>0)&&(dJ===0))?0.25:0)));
}return dC;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _63(gf,bH,aA){let $1;{let bd=$at(_6g,_4v(aA,0,(_6g.length - 1|0)));
return _4u($f($f(0.05999999865889549*bd)/ $f($f(2*((gf>0.10000000149011612)?gf:0.10000000149011612))*bH)),($1=$f(0.026000000536441803*bd),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
||||||| merged common ancestors
function _31(dg,aX,ad){let $1;{let ar=$at(_3e,_25(ad,0,(_3e.length - 1|0)));
return _24($f($f(0.05999999865889549*ar)/ $f($f(2*((dg>0.10000000149011612)?dg:0.10000000149011612))*aX)),($1=$f(0.026000000536441803*ar),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
=======
function _3a(dz,bz,aL){let $1;{let T=$at(_3p,_2c(aL,0,(_3p.length - 1|0)));
return _2b($f($f(0.05999999865889549*T)/ $f($f(2*((dz>0.10000000149011612)?dz:0.10000000149011612))*bz)),($1=$f(0.026000000536441803*T),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _64(gr,gs){let $1;{return($1=$f($f($f(gr + 0.05000000074505806)/ $at(_6h,_4v(gs,0,(_6h.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
||||||| merged common ancestors
function _32(du,dv){let $1;{return($1=$f($f($f(du + 0.05000000074505806)/ $at(_3f,_25(dv,0,(_3f.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
=======
function _3b(dN,dO){let $1;{return($1=$f($f($f(dN + 0.05000000074505806)/ $at(_3q,_2c(dO,0,(_3q.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _65(cn){let $1;{return($1=$back(cn,1,$code),(($1===46||$1===63)||$1===33));
||||||| merged common ancestors
function _33(bB){let $1;{return($1=$back(bB,1,$code),(($1===46||$1===63)||$1===33));
=======
function _3c(ce){let $1;{return($1=$back(ce,1,$code),(($1===46||$1===63)||$1===33));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _66(bT,h){{return $f($f(h + $f($f(bT.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
||||||| merged common ancestors
function _34(bf,r){{return $f($f(r + $f($f(bf.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
=======
function _3d(bI,U){{return $f($f(U + $f($f(bI.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _67(ct){{return $f($f($f(0.2125999927520752*ct.linear.r)+ $f(0.7152000069618225*ct.linear.g))+ $f(0.0722000002861023*ct.linear.b));
||||||| merged common ancestors
function _35(bI){{return $f($f($f(0.2125999927520752*bI.linear.r)+ $f(0.7152000069618225*bI.linear.g))+ $f(0.0722000002861023*bI.linear.b));
=======
function _3e(K){{return $f($f($f(0.2125999927520752*K.linear.r)+ $f(0.7152000069618225*K.linear.g))+ $f(0.0722000002861023*K.linear.b));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _68(cd,gt){let $1;{let gk=($1=new _11(),($1.words=cd.split($char(32)).filter((v)=>v)),($1.space=$f(gt(32)*1.100000023841858)),($1.advance=gt),$1);
(gk.wide=$made(gk.words.length,()=>0));
{let Q=0;
for(;(Q<gk.words.length);(Q=(Q + 1|0))){for(let ct of $chars($at(gk.words,Q))){{$put(gk.wide,Q,$f($at(gk.wide,Q)+ gt(ct)));
||||||| merged common ancestors
function _36(bq,dw){let $1;{let dn=($1=new _r(),($1.words=bq.split($char(32)).filter((v)=>v)),($1.space=$f(dw(32)*1.100000023841858)),($1.advance=dw),$1);
(dn.wide=$made(dn.words.length,()=>0));
{let o=0;
for(;(o<dn.words.length);(o=(o + 1|0))){for(let bI of $chars($at(dn.words,o))){{$put(dn.wide,o,$f($at(dn.wide,o)+ dw(bI)));
=======
function _3f(bT,dP){let $1;{let dG=($1=new _w(),($1.words=bT.split($char(32)).filter((v)=>v)),($1.space=$f(dP(32)*1.100000023841858)),($1.advance=dP),$1);
(dG.wide=$made(dG.words.length,()=>0));
{let ae=0;
for(;(ae<dG.words.length);(ae=(ae + 1|0))){for(let K of $chars($at(dG.words,ae))){{$put(dG.wide,ae,$f($at(dG.wide,ae)+ dP(K)));
>>>>>>> 3edcce127
}}
}}
<<<<<<< HEAD
return gk;
||||||| merged common ancestors
return dn;
=======
return dG;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _69(A,am){let $1,$2,$3;{const fa=(d)=>{{let aU=_62(A,d);
if(((aU.wide<=$f(((am>gu)?am:gu)+ 9.999999747378752E-05))&&!ab.some((v)=>((aZ)=>{{return((aZ.lines===aU.lines)&&(Math.abs($f(aZ.wide - aU.wide))<0.0010000000474974513));
||||||| merged common ancestors
function _37(p,M){let $1,$2,$3;{const cv=(di)=>{{let ai=_30(p,di);
if(((ai.wide<=$f(((M>dx)?M:dx)+ 9.999999747378752E-05))&&!B.some((v)=>((an)=>{{return((an.lines===ai.lines)&&(Math.abs($f(an.wide - ai.wide))<0.0010000000474974513));
=======
function _3g(af,aA){let $1,$2,$3;{const cR=(dB)=>{{let N=_39(af,dB);
if(((N.wide<=$f(((aA>dQ)?aA:dQ)+ 9.999999747378752E-05))&&!ap.some((v)=>((aT)=>{{return((aT.lines===N.lines)&&(Math.abs($f(aT.wide - N.wide))<0.0010000000474974513));
>>>>>>> 3edcce127
}
<<<<<<< HEAD
})(v)))){ab.push(aU);
||||||| merged common ancestors
})(v)))){B.push(ai);
=======
})(v)))){ap.push(N);
>>>>>>> 3edcce127
}return;
}
};
<<<<<<< HEAD
let ab=[];
let gu=0;
let fm=_62(A,1000000).wide;
for(let gk of A.wide){{(gu=((gu>gk)?gu:gk));
||||||| merged common ancestors
let B=[];
let dx=0;
let cI=_30(p,1000000).wide;
for(let dn of p.wide){{(dx=((dx>dn)?dx:dn));
=======
let ap=[];
let dQ=0;
let dc=_39(af,1000000).wide;
for(let dG of af.wide){{(dQ=((dQ>dG)?dQ:dG));
>>>>>>> 3edcce127
}}
<<<<<<< HEAD
for(let N of _6i){{let do_=($1=((N<am)?N:am),((gu>$1)?gu:$1));
fa($f(do_ + 0.0010000000474974513));
fa($f(($3=($2=$f($f(fm / $f(Math.ceil($f(fm / do_))))*1.1200000047683716),((do_<$2)?do_:$2)),((gu>$3)?gu:$3))+ 0.0010000000474974513));
||||||| merged common ancestors
for(let k of _3g){{let dy=($1=((k<M)?k:M),((dx>$1)?dx:$1));
cv($f(dy + 0.0010000000474974513));
cv($f(($3=($2=$f($f(cI / $f(Math.ceil($f(cI / dy))))*1.1200000047683716),((dy<$2)?dy:$2)),((dx>$3)?dx:$3))+ 0.0010000000474974513));
=======
for(let w of _3r){{let dR=($1=((w<aA)?w:aA),((dQ>$1)?dQ:$1));
cR($f(dR + 0.0010000000474974513));
cR($f(($3=($2=$f($f(dc / $f(Math.ceil($f(dc / dR))))*1.1200000047683716),((dR<$2)?dR:$2)),((dQ>$3)?dQ:$3))+ 0.0010000000474974513));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
return ab;
||||||| merged common ancestors
return B;
=======
return ap;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _6a(bT,am,gt){{return _69(_68(bT,gt),am);
||||||| merged common ancestors
function _38(bf,M,dw){{return _37(_36(bf,dw),M);
=======
function _3h(bI,aA,dP){{return _3g(_3f(bI,dP),aA);
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _6b(aV,bi){{let be=0;
for(let aU of bi){{if(((Math.abs($f(aV.x - aU.x))<$f($f(aV.w + aU.w)- 9.999999974752427E-07))&&(Math.abs($f(aV.y - aU.y))<$f($f(aV.h + aU.h)- 9.999999974752427E-07)))){(be=$f(be + $f($f(aV.Over(aU)*aU.much)+ 9.999999974752427E-07)));
||||||| merged common ancestors
function _39(aj,aw){{let as_=0;
for(let ai of aw){{if(((Math.abs($f(aj.x - ai.x))<$f($f(aj.w + ai.w)- 9.999999974752427E-07))&&(Math.abs($f(aj.y - ai.y))<$f($f(aj.h + ai.h)- 9.999999974752427E-07)))){(as_=$f(as_ + $f($f(aj.Over(ai)*ai.much)+ 9.999999974752427E-07)));
=======
function _3i(M,aZ){{let L=0;
for(let N of aZ){{if(((Math.abs($f(M.x - N.x))<$f($f(M.w + N.w)- 9.999999974752427E-07))&&(Math.abs($f(M.y - N.y))<$f($f(M.h + N.h)- 9.999999974752427E-07)))){(L=$f(L + $f($f(M.Over(N)*N.much)+ 9.999999974752427E-07)));
>>>>>>> 3edcce127
}}}
<<<<<<< HEAD
return be;
||||||| merged common ancestors
return as_;
=======
return L;
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
function _6c(aV,al,aU,bB){let $1,$2,$3,$4,$5;{return(($f(aV - al)>=$f($f(aU + bB)- 9.999999747378752E-06))?($1=new _14(),($1.s=1),($1.gap=($2=$f($f($f(aV - al)- aU)- bB),((0>$2)?0:$2))),$1):(($f(aV + al)<=$f($f(aU - bB)+ 9.999999747378752E-06))?($3=new _14(),($3.s=(-1)),($3.gap=($4=$f($f($f(aU - bB)- aV)- al),((0>$4)?0:$4))),$3):($5=new _14(),($5.gap=$f($f(aV - aU)/ bB)),$5)));
||||||| merged common ancestors
function _3a(aj,L,ai,aR){let $1,$2,$3,$4,$5;{return(($f(aj - L)>=$f($f(ai + aR)- 9.999999747378752E-06))?($1=new _u(),($1.s=1),($1.gap=($2=$f($f($f(aj - L)- ai)- aR),((0>$2)?0:$2))),$1):(($f(aj + L)<=$f($f(ai - aR)+ 9.999999747378752E-06))?($3=new _u(),($3.s=(-1)),($3.gap=($4=$f($f($f(ai - aR)- aj)- L),((0>$4)?0:$4))),$3):($5=new _u(),($5.gap=$f($f(aj - ai)/ aR)),$5)));
=======
function _3j(M,az,N,bu){let $1,$2,$3,$4,$5;{return(($f(M - az)>=$f($f(N + bu)- 9.999999747378752E-06))?($1=new _z(),($1.s=1),($1.gap=($2=$f($f($f(M - az)- N)- bu),((0>$2)?0:$2))),$1):(($f(M + az)<=$f($f(N - bu)+ 9.999999747378752E-06))?($3=new _z(),($3.s=(-1)),($3.gap=($4=$f($f($f(N - bu)- M)- az),((0>$4)?0:$4))),$3):($5=new _z(),($5.gap=$f($f(M - N)/ bu)),$5)));
>>>>>>> 3edcce127
}
}
<<<<<<< HEAD
let _6d=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
||||||| merged common ancestors
let _3b=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
=======
let _3k=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
>>>>>>> 3edcce127
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
<<<<<<< HEAD
let _6e=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _6f=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _6g=[1,1.2000000476837158,1.4500000476837158,1.75];
let _6h=[10.5,13,17];
let _6i=[5,6.5,8,9.5,11,13,15,17.5,20];
let _6j=new _w().$new(0.10000000149011612,0.12999999523162842);
let _6k=new _w().$new(0.12999999523162842,0.17000000178813934);
let _6l=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1j,Beats:_1e,Seconds:_1g};
export const TownHearing$={Most:12,Salted:97,Luck:_4j,ShareAt:_4n,Fall:_4e,Cutoff:_4b,CapOver:_48,OffLine:_4l,Strokes:_4o,Heard:_4i};
export const TownShape_Room$={make:(...a)=>new _n().$new(...a),fresh:()=>new _n()};
export const SittingAsks$={fresh:()=>new _h()};
export const SitTogether$={make:(...a)=>new _g().$new(...a),fresh:()=>new _g()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _d()};
export const SitAsked$={fresh:()=>new _e()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_41,Roused:_42,Asks:_40,Told:_43};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _6g;},get Contrast(){return _6h;},Several_String_Single_FuncOfCharSingle:_6a,Several_Line_Single:_69,Lasts:_66,CapitalAt:_63,LightOf:_67,Against:_61,Darkest:_64};
export const WordsLaid_Line$={fresh:()=>new _11()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _6j;},get Skull(){return _6k;},fresh:()=>new _13()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _15().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _15()};
export const PersonTurns$={Soft:_2s};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_46,fresh:()=>new _i()};
export const WalkedLine$={At:_60};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_1a,GivesTo:_19};
export const Color$={fresh:()=>new _u()};
export const Vector3$={fresh:()=>new _x()};
export const OneBody$={Numbers:_1m,Ladders:_1k};
export const LadderWalk$={fresh:()=>new _9()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_2p,Goes:_2j,Moves:_2m,Leaps:_2l,Falls:_2h,Lands:_2k,Gives:_2i,Eyes:_2g};
export const OwnWalk_Seen$={fresh:()=>new _c()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_2b,Sinks:_2e,RoofAt:_2c,Settles:_2d,Eases:_2a,Dry:_29};
export const OwnFall$={Pushed:_1z,Staggers:_20,Lies:_1y};
export const KnockedDown$={fresh:()=>new _7()};
export const OwnRest$={StandsUp:_27,Rises:_25,Looks:_23,Settles:_26,Takes:_28,Lowers:_24};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_31,Pace:_30,EdgeAt:_2w,CanLie:_2v};
export const SailorSums$={Afloat:_3g};
export const OwnHang$={Step:_21};
export const OwnDeck$={Walks:_1r,Slides:_1p,Keeps:_1o};
export const OwnDive$={DeepEnough:_1t,OffLand:_1x,Begins:_1s,Falls:_1u,Glides:_1v};
export const TownStride$={Slope:55,make:(...a)=>new _r().$new(...a),fresh:()=>new _r()};
export const Vector2$={fresh:()=>new _w()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _l()};
export const TownShape$={fresh:()=>new _m()};
export const TownSounds$={fresh:()=>new _o()};
export const TownSounds_Clip$={fresh:()=>new _p()};
export const TownSounds_Sound$={fresh:()=>new _q()};
||||||| merged common ancestors
let _3c=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3d=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3e=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3f=[10.5,13,17];
let _3g=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3h=new _m().$new(0.10000000149011612,0.12999999523162842);
let _3i=new _m().$new(0.12999999523162842,0.17000000178813934);
let _3j=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_13,Beats:_y,Seconds:_10};
export const TownHearing$={Most:12,Salted:97,Luck:_1t,ShareAt:_1x,Fall:_1o,Cutoff:_1l,CapOver:_1i,OffLine:_1v,Strokes:_1y,Heard:_1s};
export const TownShape_Room$={make:(...a)=>new _f().$new(...a),fresh:()=>new _f()};
export const SittingAsks$={fresh:()=>new _9()};
export const SitTogether$={make:(...a)=>new _8().$new(...a),fresh:()=>new _8()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _5()};
export const SitAsked$={fresh:()=>new _6()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1b,Roused:_1c,Asks:_1a,Told:_1d};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3e;},get Contrast(){return _3f;},Several_String_Single_FuncOfCharSingle:_38,Several_Line_Single:_37,Lasts:_34,CapitalAt:_31,LightOf:_35,Against:_2z,Darkest:_32};
export const WordsLaid_Line$={fresh:()=>new _r()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3h;},get Skull(){return _3i;},fresh:()=>new _t()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _v().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _v()};
export const PersonTurns$={Soft:_16};
export const FaceNear$={fresh:()=>new _1()};
export const SolidWalk$={FaceKept:_1g,fresh:()=>new _a()};
export const WalkedLine$={At:_2y};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_x,GivesTo:_w};
export const Color$={fresh:()=>new _l()};
export const Vector3$={fresh:()=>new _n()};
export const CityMurmur$={fresh:()=>new _0()};
export const TownNow$={fresh:()=>new _d()};
export const TownShape$={fresh:()=>new _e()};
export const TownSounds$={fresh:()=>new _g()};
export const TownSounds_Clip$={fresh:()=>new _h()};
export const TownSounds_Sound$={fresh:()=>new _i()};
=======
let _3l=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _3m=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _3n=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3o=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3p=[1,1.2000000476837158,1.4500000476837158,1.75];
let _3q=[10.5,13,17];
let _3r=[5,6.5,8,9.5,11,13,15,17.5,20];
let _3s=new _r().$new(0.10000000149011612,0.12999999523162842);
let _3t=new _r().$new(0.12999999523162842,0.17000000178813934);
let _3u=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_19,Beats:_14,Seconds:_16};
export const TownHearing$={Most:12,Salted:97,Luck:_20,ShareAt:_24,Fall:_1v,Cutoff:_1s,CapOver:_1p,OffLine:_22,Strokes:_25,Heard:_1z};
export const TownShape_Room$={make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const SittingAsks$={fresh:()=>new _e()};
export const SitTogether$={make:(...a)=>new _d().$new(...a),fresh:()=>new _d()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _9()};
export const SitAsked$={fresh:()=>new _b()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1i,Roused:_1j,Asks:_1h,Told:_1k};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _3p;},get Contrast(){return _3q;},Several_String_Single_FuncOfCharSingle:_3h,Several_Line_Single:_3g,Lasts:_3d,CapitalAt:_3a,LightOf:_3e,Against:_38,Darkest:_3b};
export const WordsLaid_Line$={fresh:()=>new _w()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _3s;},get Skull(){return _3t;},fresh:()=>new _y()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _10().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _10()};
export const PersonTurns$={Soft:_1c};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_1n,fresh:()=>new _f()};
export const WalkedLine$={At:_37};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_12,GivesTo:_11};
export const Color$={fresh:()=>new _q()};
export const Vector3$={make_Single_Single_Single:(...a)=>new _s().$new_Single_Single_Single(...a),fresh:()=>new _s()};
export const RopeBridge$={make:(...a)=>new _a().$new(...a),fresh:()=>new _a()};
export const BridgeCrew$={fresh:()=>new _0()};
export const CityMurmur$={fresh:()=>new _4()};
export const TownNow$={fresh:()=>new _i()};
export const TownShape$={fresh:()=>new _j()};
export const TownSounds$={fresh:()=>new _l()};
export const TownSounds_Clip$={fresh:()=>new _m()};
export const TownSounds_Sound$={fresh:()=>new _n()};
>>>>>>> 3edcce127
