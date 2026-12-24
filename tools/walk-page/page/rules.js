// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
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
get Length(){{return _5w(this.head,this.foot).magnitude;
}
}
On(g){{return _5v(this.foot,_5u(this.Along,_4u(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _x();this.size=0;this.turn=0;this.who=0;}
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
Next(i,j,k,l,m,n,o){{return this.Pose(_2z(i,j,k,l,m,n,o));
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
Climbs(x,z,w,v,q){{if(!this.Climbing){return 0;
}if((v||!_1b(w))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_4r(x)>=0.10000000149011612)));
let y=(this.cameOffTheFloor?(-_4r(x)):_1c(x,z));
(this.At=$f(this.At + $f($f(y*_1d(this.pace,y,(w>0),this.At))*q)));
if(((y>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((y<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_4u(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(u){{(this.Climbing=false);
(this.since=0);
(this.At=_4u(this.At,0,this.On.Length));
return u;
}
}
Onto(u){let $1;{return($1=u,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){{(this.On=A);
(this.At=_4u(B,0,A.Length));
(this.cameOffTheFloor=C);
(this.Climbing=true);
}
}
}
class _a{
constructor(){}
}
class _b{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _c{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _x();this.laden=false;this.pushed=new _x();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _c();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _d{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(E,F,G,H,L,K,I,N,O,J){{let D=_2q(E,F,G,H,I,J);
(K=_54(0,K));
if((D<=1)){if((this.Pace>1)){(this.Stopped=(((H>0)&&(F>=E))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(L !==0))){if(!this.Held){(this.Stopped=L);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=_56(D,$f(this.Pace + $f($f($f(D - 1)*K)/ 3))));
}}let M=(N +(this.Pace*K));
if(((this.Pace>1)&&(M>=O))){(M=O);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(M - N));
return M;
}
}
}
class _e{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(j){{if(((!j||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(Q){{{let P=(this.asked.length - 1|0);
for(;(P>=0);(P=(P - 1|0))){if(($at(this.asked,P)===Q)){$removeAt(this.asked,P);
}}}
}
}
KnowsAll(){{for(let Q of this.sat){{if(!this.asked.includes(Q)){this.asked.push(Q);
}}}
}
}
Shows(A,R,h){{(this.Now=A);
(this.About=R);
(this.left=h);
}
}
Sits(S,T){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((S>=0)){this.Shows(3,S,4);
}else{if(((T===0)&&(this.Now===2))){(this.left=0);
}else{if((((T>0)&&(T !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(U,W,V){{if(((((this.Now===1)&&(U||!_3x(V,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((U||(W<0))||(this.sinceAsked<60))){return;
}this.Shows(1,W,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(Y,U,V,K){{(K=_54(0,K));
(this.sinceAsked=$f(this.sinceAsked + K));
let S=(-1);
let W=(-1);
let T=0;
{let P=(this.sat.length - 1|0);
for(;(P>=0);(P=(P - 1|0))){if(!_3x(V,$at(this.sat,P))){if(_3y(V,$at(this.sat,P))){(S=$at(this.sat,P));
}this.Forgets($at(this.sat,P));
$removeAt(this.sat,P);
}
}}
for(let X of V){{if(!X.asks){(T=(T +(X.told?101:100)|0));
continue;
}
if(!this.sat.includes(X.id)){this.sat.push(X.id);
}if(((W<0)&&!this.asked.includes(X.id))){(W=X.id);
}}
}
if(Y){this.Sits(S,T);
}else{this.Stands(U,W,V);
}(this.Told=((!Y&&(this.sat.length>0))&&(W<0)));
(this.upWas=(Y?T:0));
(this.left=_54(0,$f(this.left - K)));
(this.Much=_57(this.Much,((this.left>0)?1:0),$f(K / 0.4000000059604645)));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(Z,K){{(this.holds=(Z?_54(0,$f(this.holds - K)):0));
return(this.holds>0);
}
}
}
class _f{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _f();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _g{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(E,ab,H,K){{let aa=((E>0)&&(ab>=E));
if((aa&&!this.Everybody)){(this.AtSea=(H>0));
}if(!aa){(this.AtSea=false);
}(this.SatFor=(aa?$f(this.SatFor + _54(0,K)):0));
(this.Everybody=aa);
}
}
$new(){this.$new_Hurry_PassingTime(new _6(),new _d());
{}
return this;}
$new_Hurry_PassingTime(ac,ad){{(this.hurry=ac);
(this.passing=ad);
}
return this;}
StepAshore(E,ab,G,H,L,K,I,N,O){{return this.passing.Step(E,((this.AtSea||this.hurry.Hurrying)?0:ab),G,H,L,K,I,N,O,_3z(this.SatFor));
}
}
}
class _h{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(af,aj,ah,ai,K){{(K=_54(0,K));
let ae=(this.answered>0);
(this.answered=_54(0,$f(this.answered - K)));
if(!af){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let ag=((!this.sat||(_4r(_4y(this.yaw,ah))>8))||(_4r($f(this.pitch - ai))>8));
if(ag){(this.yaw=ah);
(this.pitch=ai);
}
(this.sat=true);
if(this.Roused){return false;
}if(ae){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + K));
if((((!ag||aj)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=_56(20,$f(this.wants*2)));
return false;
}
(this.Still=((ag&&!aj)?0:$f(this.Still + K)));
if((this.Still<(aj?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _i{
constructor(){this.before=new _x();this.stand=new $Table();this.stepped=false;this.wished=new _x();}
Given(am){let $1,$2;{let ak;let al=0;
if(($2=this.stand.read(am,($1={v:null}),null),(ak=$1.v),$2)){{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){(al=_54(al,$at(ak.room,P).given));
}}
}return al;
}
}
Stand(am,B,c){let $1,$2;{let ak;if(((B==null)||(B.length===0))){this.stand.delete(am);
return;
}
if(!($2=this.stand.read(am,($1={v:null}),null),(ak=$1.v),$2)){this.stand.set(am,(ak=new _k()));
}(ak.at=B);
(ak.faces=c);
if((ak.room.length<B.length)){(ak.room=$sized(ak.room,B.length,()=>new _j(),true));
}}
}
Step(B,an,q,av,as_){let $1,$2,$3;{if((this.stand.size===0)){return an;
}let ao=new _w().$new(an.x,an.z).magnitude;
let ap=((this.stepped&&(ao>9.999999747378752E-06))&&(new _w().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _w().$new(this.wished.x,this.wished.z).magnitude)));
let aq=null;
for(let ak of this.stand.values()){{{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){let ar=$at(ak.room,P);
if((ar.met&&ap)){(ar.stuck=$f(ar.stuck + q));
if(((ar.stuck>0.10000000149011612)&&!ar.turned)){($1=[true,(-ar.side|0),0],(ar.turned=$1[0]),(ar.side=$1[1]),(ar.stuck=$1[2]));
}else{if((ar.turned&&((aq??(aq=((as_==null)||as_(_5x(an,ao)))))===true))){(ar.given=_56(2,$f(ar.given + $f(q /((ar.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!ar.met){($2=[_54(0,$f(ar.given - $f(q / 1.2000000476837158))),0,(ar.turned&&(ar.given>0))],(ar.given=$2[0]),(ar.stuck=$2[1]),(ar.turned=$2[2]));
}}(ar.met=false);
}
}
}}
($3=[B,an,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let at=0;
for(;(at<2);(at=(at + 1|0))){for(let ak of this.stand.values()){{{let P=0;
for(;(P<ak.at.length);(P=(P + 1|0))){let ar=$at(ak.room,P);
if((_4r($f($at(ak.at,P).y - B.y))>1.399999976158142)){continue;
}if((ak.faces !=null)){let au=$at(ak.faces,P);
(an=_44(B,an,au.at,_46($f($f(au.at.y - B.y)- av),ar.given),$f(2*q),ar));
}
(an=_44(B,an,$at(ak.at,P),_45(ar.given),$f(2*q),ar));
}
}
}}
}}
return an;
}
}
}
class _j{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _j();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _k{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _j());}
}
class _l{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _l();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _m{
constructor(){this.canopies=[];this.rooms=[];}
}
class _n{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _n();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(ax){{let aw=this.Inside(ax);
return((((Math.abs($at(aw,0))<=$at(this.size,0))&&(Math.abs($at(aw,2))<=$at(this.size,2)))&&($at(aw,1)>=(-0.3)))&&($at(aw,1)<=$at(this.size,1)));
}
}
Inside(ax){{let ay=($at(ax,0)- $at(this.at,0));
let az=($at(ax,2)- $at(this.at,2));
return [((ay*this.cos)-(az*this.sin)),($at(ax,1)- $at(this.at,1)),((ay*this.sin)+(az*this.cos))];
}
}
$new(B,aA,aB,aC,aD){{(this.at=B);
(this.size=aA);
(this.sin=aB);
(this.cos=aC);
(this.doors=aD);
}
return this;}
}
class _o{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _p{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _q{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _r{
constructor(){this.At=new _x();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aG,an,q){let $1,$2,$3;{let aE,aF;(this.Rise=_3n(this.Rise,q,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(aG,_5v(an,_5u(_5y(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(aE=$1.v),(aF=$2.v),$3));
if(((this.Rise>0)&&aF)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_5w(this.At,aG).sqrMagnitude<9.999999974752427E-07))?$f(this.still + q):0));
(this.InAir=((this.Rise>0)||(!aE&&(this.still<0.30000001192092896))));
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
Steps(aG,an,aI,aJ,aK,aL,q){{(this.Rise=aI);
(this.InAir=aJ);
(this.At=aG);
if((aJ||aK)){if(aK){(this.Rise=aL);
}this.Flies(aG,an,q);
}
else{this.Walks(aG,an);
}(this.Lift=$f((((aJ||aK)||this.InAir)?this.Lift:_4u($f($f(this.Lift + aG.y)- this.At.y),(-0.5),0.5))*_4z($f((-q)/ _54(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(aG,an){let $1,$2,$3;{let aM=aG;
let al=(-1);
let aN=_35(an).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let T of this.lifts){{let M=this.moves(aG,an,T,($1={v:null}),($2={v:null}));
let aO=_35(_5w(M,aG)).magnitude;
if((aO>$f(al + 9.999999747378752E-05))){($3=[M,aO],(aM=$3[0]),(al=$3[1]));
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
Walks(aG,an){let $1,$2,$3;{let aE;let aR=this.Strode(aG,an);
let aS=($3=this.moves(aR,_5u(_5s(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(aE=$1.v),$3);
(this.At=(aE?aS:aR));
(this.InAir=!aE);
(this.Rise=0);
}
}
}
class _s{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _s();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _t{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _t();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _u{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _u();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(ar,aT,aU,aV){{(this.r=ar);
(this.g=aT);
(this.b=aU);
(this.a=aV);
}
return this;}
get linear(){{return new _u().$new_Single_Single_Single_Single(_51(this.r),_51(this.g),_51(this.b),this.a);
}
}
}
class _v{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _v();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(ay,aW,az,ak){{(this.x=ay);
(this.y=aW);
(this.z=az);
(this.w=ak);
}
return this;}
}
class _w{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _w();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let aX=this.magnitude;
if((aX>9.999999747378752E-06)){this.$set(_5l($copy(this),aX));
}else{this.$set(_5m());
}}
}
$new(ay,aW){{(this.x=ay);
(this.y=aW);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let aY=new _w().$new(this.x,this.y);
aY.Normalize();
return aY;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _x{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _x();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(ay,aW,az){{(this.x=ay);
(this.y=aW);
(this.z=az);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _5r(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _y{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _y();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(aZ){{let aV=_54(0,$f($f(_4r($f(this.x - aZ.x))- this.w)- aZ.w));
let aU=_54(0,$f($f(_4r($f(this.y - aZ.y))- this.h)- aZ.h));
return _5c($f($f(aV*aV)+ $f(aU*aU)));
}
}
In(ba){{return(($f(_4r(this.x)- this.w)<$f(ba*0.5))&&($f(_4r(this.y)- this.h)<0.5));
}
}
Over(aZ){{return $f(_54(0,$f(_56($f(this.x + this.w),$f(aZ.x + aZ.w))- _54($f(this.x - this.w),$f(aZ.x - aZ.w))))*_54(0,$f(_56($f(this.y + this.h),$f(aZ.y + aZ.h))- _54($f(this.y - this.h),$f(aZ.y - aZ.h)))));
}
}
}
class _z{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _10{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _10();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _11{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _12{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _12();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _13{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _x();this.hem=0;this.placed=false;this.pos=new _w();this.share=0;this.side=0;this.size=(-1);this.x=new _14();this.xs=[];this.y=new _14();this.ys=[];}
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
($4=[_6c(B.x,B.w,bf.x,bf.w),_6c(B.y,B.h,bf.y,bf.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,bh,bg,bf,bk,bj,U){let $1;{let aa=[];
for(let aU of _69(A,$f($f($f($f(bg.aspect - 0.07999999821186066)*bh)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let bc of _6l){{let ak,bi;if(((bc<1)&&($f(bj*bc)<0.025974001735448837))){continue;
}($1=this.Sized(aU,bj,bc,bh,bg.aspect),(ak=$1[0]),(bi=$1[1]));
this.Weigh(aa,aU,ak,bi,bc,bf,bk,bg.aspect);
}
}
}}
this.Best(aa,bf,U);
}
}
Hang(ak,bi,bg,bl,c,q){let $1;{let bf=bg.Box(bl.at,_6k,bl.size);
if((!this.placed||(this.aspect !==bg.aspect))){let aa=[];
this.Weigh(aa,null,ak,bi,1,bf,c,bg.aspect);
if((aa.length===0)){return null;
}this.Best(aa,bf,null);
(this.aspect=bg.aspect);
}
let bm=this.Keep(new _w().$new(this.x.At(ak,bf.x,bf.w),this.y.At(bi,bf.y,bf.h)),ak,bi,bf,c,bg.aspect);
(this.pos=(this.placed?_5g(this.pos,bm,$f(1 - _4z($f((-5)*q)))):bm));
(this.placed=true);
let B=this.Keep(this.pos,ak,bi,bf,c,bg.aspect);
return($1=new _y(),($1.x=B.x),($1.y=B.y),($1.w=ak),($1.h=bi),($1.ahead=bf.ahead),($1.far=bf.far),($1.much=1),$1);
}
}
Keep(bm,ak,bi,bf,bk,ba){let $1,$2,$3;{let bn=_54(0,$f($f($f(ba*0.5)- 0.03999999910593033)- ak));
let bo=_54(0,$f(0.46000000834465027 - bi));
let bp=($1=new _y(),($1.x=_4u(bm.x,(-bn),bn)),($1.y=_4u(bm.y,(-bo),bo)),($1.w=ak),($1.h=bi),$1);
if((_6b(bp,bk)<=0)){return new _w().$new(bp.x,bp.y);
}this.Rooms(ak,bi,bf,bk,ba,bp);
let bb=Infinity;
let aM=new _w().$new(bp.x,bp.y);
for(let bq of this.xs){{for(let br of this.ys){{let bs=_6b(($2=new _y(),($2.x=bq),($2.y=br),($2.w=ak),($2.h=bi),$2),bk);
let be=$f($f($f(bs*4000)+((bs>0)?60:0))+ new _w().$new($f(bq - bp.x),$f(br - bp.y)).magnitude);
if((be<bb)){($3=[be,new _w().$new(bq,br)],(bb=$3[0]),(aM=$3[1]));
}}
}
}}
return aM;
}
}
PlaceLine(A,bh,bg,bl,c,aA,q,U){let $1,$2,$3;{let ak,bi,bt;(this.head=((this.placed&&(_5w(bl.at,this.head).magnitude<1))?_5o(this.head,bl.at,$f(1 - _4z($f((-9)*q)))):bl.at));
let bf=bg.Box(this.head,_6k,bl.size);
let bk=c;
let bu=$copy(bg.Box(bl.at,_6j,$f(bl.size*1.1200000047683716)));
(bu.much=3);
if(bu.In(bg.aspect)){bk.push($copy(bu));
}let bj=_63(bf.far,bg.tall,aA);
if((((this.block==null)||(this.aspect !==bg.aspect))||(this.size !==aA))){this.Choose(A,bh,bg,bf,bk,bj,U);
}($1=[aA,bg.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,bj,this.share,bh,bg.aspect),(ak=$2[0]),(bi=$2[1]),(bt=$2[2]));
(this.em=bt);
let bm=this.Keep(new _w().$new(this.x.At(ak,bf.x,bf.w),this.y.At(bi,bf.y,bf.h)),ak,bi,bf,bk,bg.aspect);
if(!this.placed){(this.pos=bm);
}(this.placed=true);
let bv=((_5k(bm,this.pos).magnitude<0.029999999329447746)?bm:_5g(this.pos,bm,$f(1 - _4z($f((-14)*q)))));
(this.pos=this.Keep(bv,ak,bi,bf,bk,bg.aspect));
return($3=new _y(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=ak),($3.h=bi),($3.ahead=bf.ahead),($3.far=bf.far),($3.much=1),$3);
}
}
Rooms(ak,bi,bf,bk,ba,bz){let $1;{let X;const bw=(aY)=>{{this.xs.push(_4u(aY,(-bn),bn));
return;
}
};
const bx=(aY)=>{{this.ys.push(_4u(aY,(-bo),bo));
return;
}
};
const by=(aU)=>{{{let bd=(-1);
for(;(bd<2);(bd=(bd + 2|0))){bw($f(aU.x + $f($f(bd)*$f($f(aU.w + ak)+ 0.012000000104308128))));
bx($f(aU.y + $f($f(bd)*$f($f(aU.h + bi)+ 0.012000000104308128))));
}
}
return;
}
};
let bn=$f($f($f(ba*0.5)- 0.03999999910593033)- ak);
let bo=$f(0.46000000834465027 - bi);
(this.xs.length=0);
(this.ys.length=0);
if(((bn<0)||(bo<0))){return;
}by(bf);
bw(bf.x);
bx($f(bf.y - $f(0.6000000238418579*bf.h)));
bx(bf.y);
bx($f(bf.y + $f(0.5*bf.h)));
for(let aU of bk){{by(aU);
}}
if(($1=bz,($1 !=null&&((X=$1),true)))){bw(X.x);
bx(X.y);
}
{let bc=(-2);
for(;(bc<3);(bc=(bc + 1|0))){bw($f($f($f(bc)*0.5)*bn));
bx($f($f($f(bc)*0.5)*bo));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aU,bj,bc,bh,ba){{let bt=$f(_54(_56($f(bj*bc),$f($f($f(ba - 0.07999999821186066)/ $f(aU.wide + $f(2*this.hem)))*bh)),0.026000000536441803)/ bh);
return [$f($f($f(aU.wide*0.5)+ this.hem)*bt),$f($f($f(aU.High*0.5)+ this.hem)*bt),bt];
}
}
Weigh(aa,aU,ak,bi,bc,bf,bk,ba){let $1;{this.Rooms(ak,bi,bf,bk,ba,null);
for(let bq of this.xs){{for(let br of this.ys){{let B=($1=new _y(),($1.x=bq),($1.y=br),($1.w=ak),($1.h=bi),($1.ahead=bf.ahead),($1.far=bf.far),$1);
let bs=_6b(B,bk);
let bd=(($f(bq - ak)>=$f(bf.x + bf.w))?1:(($f(bq + ak)<=$f(bf.x - bf.w))?(-1):0));
let aE=($f(br + bi)<=$f(bf.y - $f(bf.h*0.5)));
let bp=(bf.far<1.7000000476837158);
let be=$f($f($f($f($f($f($f($f($f($f($f(bs*4000)+((bs>0)?60:0))+ $f(B.Apart(bf)*7))+ $f(_54(0,$f($f(2*ak)- $f(ba*0.6200000047683716)))*1.5))+((aU==null)?0:$f($f($f(_55(0,(aU.lines - 3|0)))*0.11999999731779099)+ $f(aU.uneven*0.30000001192092896))))+ $f($f(1 - bc)*3))+((bd !==0)?$f(_4r($f(br - bf.y))*0.800000011920929):(aE?0.1599999964237213:0.10000000149011612)))+(((bp&&(bd===0))&&!aE)?6:0))+(((bp&&(bd !==0))&&($f(br - bi)>bf.y))?2:0))-(((bd !==0)&&(((bf.x>0)?(-1):1)===bd))?0.05000000074505806:0))+ $f(_4r(bq)*0.05000000074505806));
aa.push([be,B,aU,bc,bd]);
}
}
}}
}
}
}
class _14{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _14();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(bB,aU,bA){{return((this.s !==0)?$f(aU + $f($f(this.s)*$f($f(bA + bB)+ this.gap))):$f(aU + $f(this.gap*bA)));
}
}
}
class _15{
constructor(){this.ahead=new _x();this.aspect=0;this.eye=new _x();this.right=new _x();this.tall=0;this.up=new _x();}
$copy(){const o=new _15();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,bB,aA){let $1,$2,$3;{let bC=_5w(B,this.eye);
let bD=_5n(bC,this.ahead);
let ay=_5n(bC,this.right);
let aW=_5n(bC,this.up);
let bc=$f(aA / $f($f(2*this.tall)*_54($f(bD - 0.09000000357627869),0.10000000149011612)));
let aU=($1=new _y(),($1.w=$f(bB.x*bc)),($1.h=$f(bB.y*bc)),($1.ahead=bD),($1.far=bC.magnitude),($1.much=1),$1);
if((bD>0.11999999731779099)){($2=[$f(ay / $f($f(bD*2)*this.tall)),$f(aW / $f($f(bD*2)*this.tall))],(aU.x=$2[0]),(aU.y=$2[1]));
}else{($3=[((ay<0)?(-9):9),_4u($f(aW / $f($f(_54(_4r(ay),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aU.x=$3[0]),(aU.y=$3[1]));
}return aU;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bE,bF,bG,T,bH,ba){let $1;{($1=[bE,bF,bG,T,bH,ba],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _16(ay,bB){{return _4u(ay,(-bB),bB);
}
}
function _17(bI,bJ,bK){{return(bI?bJ:bK);
}
}
function _18(bM,bL,q){{(bL.v=$f(bL.v + $f($f($f((-bM.v)*180)- $f(bL.v*16))*q)));
(bM.v=$f(bM.v + $f(bL.v*q)));
}
}
function _19(B,bN,m){{let aG=new _w().$new($f(B.x - bN.x),$f(B.z - bN.z));
let bO=_4s(aG.x,aG.y);
let bb=$f(aG.magnitude + 0.03999999910593033);
{let bc=0;
for(;(bc<2);(bc=(bc + 1|0))){for(let aV of _6d){{let bf=_5h(new _w().$new(_5b($f(bO + aV)),_4x($f(bO + aV))),((bc===0)?0.44999998807907104:0.30000001192092896));
if((((_5i(aG,bf).magnitude>bb)&&m($f(B.x + $f(bf.x*0.5)),$f(B.z + $f(bf.y*0.5))))&&m($f(B.x + bf.x),$f(B.z + bf.y)))){return bf;
}}
}
}}
return null;
}
}
function _1a(B,bQ,bR,bN){{let M=new _w().$new($f(bN.x - B.x),$f(bN.z - B.z));
let bP=M.magnitude;
if(((((bP>2.3499999046325684)||(_4r($f(bN.y - B.y))>1.600000023841858))||(_5f(M,bQ)<=0))||(_4r($f($f(M.x*bQ.y)- $f(M.y*bQ.x)))>=0.8999999761581421))){return 1;
}return _4w($f($f($f(bP - 1.2000000476837158)- $f(bR*0.029999999329447746))/ 0.5499999523162842));
}
}
function _1b(w){{return(w<2);
}
}
function _1c(x,z){{return((_4r(x)<0.10000000149011612)?0:((z>32)?(-x):x));
}
}
function _1d(ax,y,bS,B){{let bR=(bS?ax.upLaden:ax.up);
if((y<0)){(bR=$f(bR*ax.downTimesAsFast));
}return((ax.pullsAtEachRung<=0)?bR:$f(bR*$f(1 - $f(ax.pullsAtEachRung*_4x($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _1e(ca,X,bY,bU){let $2,$3,$4;{const bT=()=>{let $1;{return $f(X.syllable*$f(1 + $f(X.spread*$f($f(2*bU(($1=bV,(bV=($1 + 1|0)),$1)))- 1))));
}
};
let bW=[];
let g=X.before;
let bV=0;
{let bc=0;
for(;(bc<$i(X.lead));(bc=(bc + 1|0))){let bX=bT();
bW.push(($2=new _b(),($2.at=g),($2.seconds=bX),($2.pitch=bY),($2.loud=$f(X.loud*0.5)),$2));
(g=$f(g + bX));
}
}
if((X.lead>0)){(g=$f(g + X.leadGap));
}let bZ=_1h(ca);
let cb=0;
{let cc=0;
for(;(cc<bZ.length);(cc=(cc + 1|0))){let cd,ce;($3=$at(bZ,cc),(cd=$3[0]),(ce=$3[1]));
let cf=0;
for(let ak of cd){{(cf=(cf + _1j(ak)|0));
}}
let B=0;
{let cg=0;
for(;(cg<cd.length);(cg=(cg + 1|0))){let ch=_1j($at(cd,cg));
let ci=_1i($at(cd,cg));
let cj=((ch===1)&&_1f($at(cd,cg)));
{let bc=0;
for(;(bc<ch);(bc=(bc + 1|0)),(B=(B + 1|0))){let bX=bT();
let ck=((X.stress==="first")?(bc===0):((X.stress==="last")?(bc===(ch - 1|0)):false));
let cl=((cf - 1|0)- B|0);
let z=bY;
if((ce&&(cl<2))){(z=$f(z + $f($f(X.question*$f((2 - cl|0)))/ 2)));
}else{if((!ce&&(cl<3))){(z=$f(z + $f($f(X.fall*$f((3 - cl|0)))/ 3)));
}}let cm=$f($f(X.loud*((ck||(X.stress==="even"))?1:0.75))*((Math.imul(B,2)>=cf)?X.second:1));
bW.push(($4=new _b(),($4.at=g),($4.seconds=bX),($4.pitch=z),($4.loud=cm),($4.stressed=ck),($4.small=cj),($4.ends=(cl===0)),($4.word=cb),($4.sentence=cc),($4.onset=$at(ci,bc)[0]),($4.vowel=$at(ci,bc)[1]),$4));
(g=$f(g + bX));
}
}
(cb=(cb + 1|0));
if((cg<(cd.length - 1|0))){(g=$f(g + X.wordGap));
if(_47($at(cd,cg))){(g=$f(g + X.afterNumber));
}}
}
}
if((cc<(bZ.length - 1|0))){(g=$f(g + X.sentenceGap));
}}
}
return bW;
}
}
function _1f(cn){{return Murmur_smallWords.has($trim($lower(cn),[46,44,63,33,59,58,39]));
}
}
function _1g(bW){{return((bW.length===0)?0:$at(bW,(bW.length - 1|0)).End);
}
}
function _1h(co){{let aa=[];
let ca=[];
for(let cp of co.split($char(32))){{if((cp.length===0)){continue;
}if((_1j(cp)>0)){ca.push(cp);
}let cq=$code(cp,(cp.length - 1|0));
if((((cq===46)||(cq===63))||(cq===33))){if((ca.length>0)){aa.push([ca,(cq===63)]);
}(ca=[]);
}
}
}
if((ca.length>0)){aa.push([ca,false]);
}return aa;
}
}
function _1i(cn){{let aa=[];
for(let cr of $lower(cn).split($char(45))){{let bm=_1j(cr);
let aG=aa.length;
let cs=32;
let e=32;
for(let ct of $chars(cr)){{if(!$letter(ct)){continue;
}if(("aeiouy".indexOf($char(ct))<0)){(cs=ct);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((aa.length - aG|0)<bm)){aa.push([cs,ct]);
}(cs=32);
}
}(e=ct);
}
}
{while((((aa.length - aG|0)<bm))){aa.push([cs,101]);
}}
}
}
return aa;
}
}
function _1j(cn){{let bV=0;
for(let cr of $lower(cn).split($char(45))){{let cu=0;
let cv=0;
let cw=false;
for(let ct of $chars(cr)){{if(!$letter(ct)){continue;
}(cv=(cv + 1|0));
let aY=("aeiouy".indexOf($char(ct))>=0);
if((aY&&!cw)){(cu=(cu + 1|0));
}(cw=aY);
}
}
if((cv===0)){continue;
}let cx=$text($chars(cr).filter((v)=>$letter(v)));
if((((cu>1)&&cx.endsWith("e"))&&!cx.endsWith("le"))){(cu=(cu - 1|0));
}(bV=(bV + Math.max(1,cu)|0));
}
}
return bV;
}
}
function _1k(cy){{let ax=new _8();
if(!cy){return ax;
}let au=new _0();
(ax.up=au.ladderUp);
(ax.upLaden=au.ladderUpLaden);
(ax.downTimesAsFast=au.ladderDownTimesAsFast);
(ax.pullsAtEachRung=au.ladderPullsAtEachRung);
return ax;
}
}
function _1l(bh,cz){{return $f($f(4*bh)/ cz);
}
}
function _1m(cy){{let bV=new _1();
if(!cy){return bV;
}let au=new _0();
(bV.walkPace=au.walkPace);
(bV.runTimesAsFast=au.runTimesAsFast);
(bV.startsIn=au.startsIn);
(bV.stopsIn=au.stopsIn);
(bV.turnsRoundIn=au.turnsRoundIn);
(bV.jumpSpeed=_1l(au.jumpHigh,au.jumpHangs));
(bV.fallsBy=_1n(au.jumpHigh,au.jumpHangs));
(bV.jumpLateBy=au.jumpLateBy);
(bV.jumpEarlyBy=au.jumpEarlyBy);
(bV.steersInAir=au.steersInAir);
(bV.keepsToGround=au.keepsToGround);
(bV.stepUp=au.stepUp);
(bV.slidesByStepsAt=au.slidesByStepsAt);
(bV.stepsEaseIn=au.stepsEaseIn);
(bV.hoistsUp=au.hoistsUp);
(bV.ropeLadderPace=au.ropeLadderPace);
(bV.swimPace=au.swimPace);
(bV.swimHardTimesAsFast=au.swimHardTimesAsFast);
(bV.floatsUpBy=au.floatsUpBy);
(bV.headAboveWater=au.headAboveWater);
(bV.haulsOutAfter=au.haulsOutAfter);
(bV.diveOut=au.diveOut);
(bV.diveUp=au.diveUp);
(bV.waterStops=au.waterStops);
(bV.divesLookingDown=au.divesLookingDown);
(bV.diveKeepsLook=au.diveKeepsLook);
(bV.haulsOntoRaftIn=au.haulsOntoRaftIn);
(bV.haulsOntoHullIn=au.haulsOntoHullIn);
(bV.posesIn=au.posesIn);
(bV.liesBackIn=au.liesBackIn);
(bV.headBobs=au.headBobs);
(bV.headBobsRound=au.headBobsRound);
(bV.stepLong=au.stepLong);
(bV.stepLongerByPace=au.stepLongerByPace);
(bV.landingDips=au.landingDips);
(bV.waterEasesIn=au.waterEasesIn);
return bV;
}
}
function _1n(bh,cz){{return $f($f(8*bh)/ $f(cz*cz));
}
}
function _1o(bd,bB,cA,cB){{(bd.feet.z=_3j(bd.feet.z,cA));
(bd.feet.x=_16(bd.feet.x,bB));
(bd.feet.y=cB);
}
}
function _1p(bV,bd,cD,bB,cA,bI,q){{let cC=_35(cD);
let cE=cC.magnitude;
let cF=_1q(bV,bI);
if((cE<=cF)){return 0;
}(bd.feet=$copy(_3r($copy(bd.feet),cC,cE,cF,bV.slidesBy,bV.slidesAtMost,q)));
return(_3s($copy(bd.feet),bB,cA,cE,cF,bI,bV.tippedOffFrom)?2:1);
}
}
function _1q(bV,bI){{return _17(bI,bV.slipsOnRaft,bV.slipsInHull);
}
}
function _1r(bV,bd,cI,cG,bS,cH,q){{let bR=$f($f(bV.deckPace*_2o(bV,cG,bS))*cH);
if((((bV.startsIn<=0)&&(bV.stopsIn<=0))&&(bV.turnsRoundIn<=0))){return _3w(bd.yaw,cI,$f(bR*q));
}(bd.pace=_2n(bV,bd.pace,_3w(bd.yaw,cI,bR),q));
return _5u(bd.pace,q);
}
}
function _1s(bV,bd,cJ,cK){{(bd.diving=true);
(bd.diveWet=false);
(bd.rise=0);
(bd.diveLook=bd.pitch);
(bd.diveSpeed=$copy(_3m(cJ,cK,bV.diveOut,bV.diveUp)));
}
}
function _1t(cL){{{let bC=1;
for(;(bC<=3.009999990463257);(bC=$f(bC + 0.5))){if((cL(bC)<1.5)){return false;
}}}
return true;
}
}
function _1u(bV,bd,cN,q){{let cM=false;
if(!bd.diveWet){(bd.diveSpeed=_5v(bd.diveSpeed,_5u(_5s(),$f(bV.fallsBy*q))));
(cM=(bd.diveWet=($f(bd.at.y + bV.eyesHigh)<=cN)));
}
else{(bd.diveSpeed=_5u(bd.diveSpeed,_4z($f((-q)*bV.waterStops))));
}(bd.at=_5v(bd.at,_5u($copy(bd.diveSpeed),q)));
return cM;
}
}
function _1v(bV,bd,cN,cO,q){{if(((!bd.diveWet&&(cO>cN))&&(bd.at.y<=cO))){(bd.diving=(bd.swimming=(bd.inAir=false)));
(bd.at.y=cO);
(bd.rise=0);
(bd.fly=_5z());
return 1;
}
if((bd.at.y<$f($f($f(cO + 0.20000000298023224)- bV.eyesHigh)+ 0.8999999761581421))){(bd.at.y=$f($f(cO + 1.100000023841858)- bV.eyesHigh));
(bd.diveSpeed.y=_54(bd.diveSpeed.y,0));
}
let cP=$f(_4s((-bd.diveSpeed.y),new _w().$new(bd.diveSpeed.x,bd.diveSpeed.z).magnitude)*57.295780181884766);
(bd.pitch=_57(bd.pitch,_4u(cP,_1w(bV,bd),80),$f(160*q)));
(bd.swimming=true);
(bd.floatAt=cN);
(bd.under=_54(0,$f($f(cN + bV.headAboveWater)- $f(bd.at.y + bV.eyesHigh))));
if((!bd.diveWet||(bd.diveSpeed.magnitude>=0.8999999761581421))){return 0;
}(bd.diving=false);
return 2;
}
}
function _1w(bV,bd){{return(((bV.diveKeepsLook<=0)||bd.diveWet)?(-30):_53((-30),_4u(bd.diveLook,(-30),80),bV.diveKeepsLook));
}
}
function _1x(bV,z,y){{return(((bV.divesLookingDown>0)&&y)&&(z>=bV.divesLookingDown));
}
}
function _1y(bV,bd){{(bd.bodyYaw=bd.yaw);
_22(bV,bd);
(bd.pose=3);
(bd.onEdge=false);
(bd.restingAt=(-1));
}
}
function _1z(bd,cJ,i){cJ=$copy(cJ);{(cJ.y=0);
(bd.stagger=_5v(bd.stagger,cJ));
(bd.staggeredAt=i);
}
}
function _20(bd,i,q){{if(_3b(i,bd.staggeredAt)){(bd.stagger=_5z());
}let bf=bd.stagger;
(bd.stagger=_2t(bd.stagger,q));
return bf;
}
}
function _21(bV,bd,cT,cU,bI,cN,cS,cQ,bG,x,q){{if((!cQ&&!bG)){(bd.haul=0);
return 1;
}
let cR=((cQ&&bG)&&(x>0.30000001192092896));
(bd.haul=_33(bd.haul,cR,q,_32(bI,bV.haulsOntoRaftIn,bV.haulsOntoHullIn,cS)));
if((bd.haul>=1)){(bd.haul=0);
return 2;
}
(bd.at=$copy(_36(cT,_38(cT,cU),cN,bV.headAboveWater,bV.eyesHigh,bd.haul)));
(bd.swimming=true);
(bd.under=0);
(bd.floatAt=cN);
(bd.moving=_37(bd.moving,(cR?1:0),q));
return 0;
}
}
function _22(bV,bd){{let M=_56(bd.pitch,(-40));
if((bV.liesBackIn>0)){(bd.tilts=$f(M - bd.pitch));
}else{(bd.pitch=M);
}}
}
function _23(bd,cV){{(bd.yaw=$f(bd.yaw + cV.x));
if(((bd.pose===3)||bd.onEdge)){(bd.yaw=_2y(bd.yaw,bd.bodyYaw));
}else{(bd.bodyYaw=bd.yaw);
}(bd.pitch=_39(bd.pitch,cV.y,(bd.pose===3)));
}
}
function _24(bV,bd,T,cX,cY,q){{let cW=$f(1 - _4z($f((-q)/ bV.posesIn)));
(bd.restLowered=$f(T - _2x(bd.pose,cX,T)));
(bd.lowered=_53(bd.lowered,$f(bd.restLowered + cY),cW));
(bd.backBy=_53(bd.backBy,_2u(bd.pose),cW));
if(((bd.tilts===0)||(bV.liesBackIn<=0))){return;
}let bf=((_4r(bd.tilts)<0.05000000074505806)?bd.tilts:$f(bd.tilts*$f(1 - _4z($f((-q)/ bV.liesBackIn)))));
(bd.pitch=$f(bd.pitch + bf));
(bd.tilts=$f(bd.tilts - bf));
}
}
function _25(bV,bd,v){{if((!v||(bd.pose===0))){return v;
}let af=_31(bd.pose);
_27(bV,bd);
return !af;
}
}
function _26(bV,bd,da,j,k,l,m,n,db,cZ){{let o=((bd.pose===3)||((j&&(bd.pose===2))&&cZ()));
let bv=da.Next(bd.pose,j,k,l,m,n,o);
if((bv===bd.pose)){return false;
}if(((bv===2)&&!_31(bd.pose))){(bd.bodyYaw=bd.yaw);
(bd.onEdge=db());
}
if((bv===3)){_22(bV,bd);
}if(_31(bv)){(bd.pose=bv);
}else{_27(bV,bd);
}(bd.pose=bv);
return true;
}
}
function _27(bV,bd){{if(((bV.liesBackIn>0)&&(bd.pose===3))){(bd.tilts=_54(0,$f((-5)- bd.pitch)));
}(bd.pose=0);
(bd.onEdge=false);
(bd.restingAt=(-1));
}
}
function _28(bV,bd,dc,dd,de,df){{(bd.bodyYaw=(bd.yaw=dc));
(bd.pose=dd);
(bd.onEdge=de);
(bd.restingAt=df);
if((dd===3)){_22(bV,bd);
}}
}
function _29(bd,cN,q){{(bd.floatAt=cN);
(bd.under=0);
(bd.breath=_4w($f(bd.breath + $f(q / 3))));
}
}
function _2a(bV,bd,dg,q){{if((bV.waterEasesIn>0)){if(dg){(bd.eyesOff=$f(bd.eyesOff + $f(bd.eyeWas - bd.at.y)));
}(bd.eyesOff=$f(bd.eyesOff*_4z($f((-q)/ bV.waterEasesIn))));
}
(bd.eyeWas=bd.at.y);
}
}
function _2b(bV,bd,cN,cO,dj,q){{let dh=bd.swimming;
let di=_3i(bd.at.y,cO,cN,bV.headAboveWater,bV.eyesHigh);
(bd.settledWater=_3q(dj,bd.settledWater,cN,q,bV.waterSettlesIn));
(bd.swimming=(_3l($f(cN - cO),$f(bd.settledWater - cO),dh,bV.eyesHigh,bV.swimsFromDeep,bV.swimMargin)&&(dh||!di)));
let dk=((bd.swimming&&!dh)&&bd.inAir);
if(dk){(bd.under=_3f(bd.rise));
(bd.floatAt=cN);
}
if(bd.swimming){(bd.inAir=false);
}return((bd.swimming===dh)?0:(dk?2:(dh?3:1)));
}
}
function _2c(bd,dl){{if((dl<0.4000000059604645)){(bd.under=$f(bd.under + _3a(dl)));
}}
}
function _2d(bV,bd,an,z,x,q){{(bd.breath=_3k(bd.breath,bd.under,q,bV.breathLasts));
if((bd.under>0)){(bd.at=_5w(bd.at,_34(an,z,x)));
}(bd.at.y=_3e(bd.floatAt,bV.headAboveWater,bd.under,bV.eyesHigh));
(bd.stroke=$f(bd.stroke + _3t(bd.under,bd.moving,q)));
}
}
function _2e(bV,bd,z,x,cN,dn,dm,do_,q){{(bd.floatAt=_3o(bd.floatAt,cN,q,bV.swimCalm,bV.headAboveWater));
let cD=_3u(z,x,bV.swimPace,bd.under,bd.breath,dm,bV.floatsUpBy,bV.swimsDownAgainst);
let al=_3v(bV.divesDeepest,dn);
(bd.under=_4u($f(bd.under + $f(cD*q)),0,al));
if((do_>=0)){(bd.under=_4u(do_,0,al));
(bd.breath=1);
}
return $f($f(bd.floatAt + bV.headAboveWater)- bd.under);
}
}
function _2f(bV,bd){{if((bV.stepLong>0)){return $f($f($f(bV.headBobs*bd.moving)*0.5)*$f(1 - _4x($f(6.2831854820251465*bd.footfall))));
}let dp=$f(bd.stroke*2.5999999046325684);
let dq=$f(bV.headBobs*_4r(_5b(dp)));
return((bV.headBobsRound<=0)?dq:_53(dq,$f($f($f(bV.headBobs*bd.moving)*0.5)*$f(1 - _4x($f(2*dp)))),bV.headBobsRound));
}
}
function _2g(bV,bd){{return((bV.landingDips>0)?$f(_2f(bV,bd)+ _4u(bd.dip,(-0.3499999940395355),0.10000000149011612)):_2f(bV,bd));
}
}
function _2h(bV,bd,cO,v,dn,q){{let dr=((bd.at.y<=$f(cO + 0.029999999329447746))||((!bd.inAir&&(bd.rise<=0))&&(bd.at.y<=$f(cO + bV.keepsToGround))));
let aK=_2l(bV,bd,dr,v,dn,q);
if(aK){(bd.rise=bV.jumpSpeed);
}else{if(((dr&&(bV.keepsToGround>0))&&(bd.at.y>cO))){(bd.at.y=cO);
}}if((!dr||(bd.rise>0))){(bd.rise=_3n(bd.rise,q,bV.fallsBy,bV.fallsAtMost));
(bd.at.y=$f(bd.at.y + $f(bd.rise*q)));
}
if((bd.at.y<=cO)){if(bd.inAir){_2k(bV,bd,(-bd.rise));
}(bd.at.y=cO);
(bd.rise=0);
}
(bd.inAir=(bd.at.y>$f(cO + 0.029999999329447746)));
(bd.jumpTop=_54(bd.jumpTop,bd.at.y));
return aK;
}
}
function _2i(bV,bd,q){{if((bV.landingDips>0)){_18($lends(bd,'dip',true),$lends(bd,'dipSpeed',true),q);
}}
}
function _2j(bV,bd,an,bv,cO,dt,ds,cI,q){{if((!ds&&_3c(bd.swimming,bd.inAir,cO,dt,an,bd.at.y,bV.scrambleUp))){(bd.at=$copy(bv));
}else{(dt=cO);
}_2m(bV,bd,an,cI,q);
return dt;
}
}
function _2k(bV,bd,du){{(bd.dipSpeed=$f(bd.dipSpeed - $f(_4u(du,0,9)*bV.landingDips)));
}
}
function _2l(bV,bd,dr,ce,dn,q){{(bd.askedJump=(ce?0:$f(bd.askedJump + q)));
(bd.offGround=(dr?0:$f(bd.offGround + q)));
if(dr){(bd.leapt=false);
}let dv=(dr||(((bV.jumpLateBy>0)&&!bd.leapt)&&(bd.offGround<=bV.jumpLateBy)));
let dw=(ce||((bV.jumpEarlyBy>0)&&(bd.askedJump<=bV.jumpEarlyBy)));
if(((!dv||!dw)||(dn>=0.5))){return false;
}(bd.leapt=true);
(bd.askedJump=1000);
(bd.jumpedFrom=$copy(bd.at));
(bd.jumpTop=bd.at.y);
return true;
}
}
function _2m(bV,bd,an,cI,q){{if((((bV.stepLong>0)&&(q>0))&&!bd.inAir)){(bd.footfall=_59($f(bd.footfall + $f(an.magnitude / $f(bV.stepLong + $f($f(bV.stepLongerByPace*an.magnitude)/ q)))),1));
}(bd.stroke=_3d(bd.stroke,an,bd.swimming));
(bd.moving=_3p(bd.moving,cI,q));
}
}
function _2n(bV,bR,aN,q){{let i=bR.magnitude;
let dx=aN.magnitude;
let dy=((dx<$f(i*0.5))?bV.stopsIn:((i<0.009999999776482582)?bV.startsIn:_53(bV.startsIn,bV.turnsRoundIn,$f($f(1 - $f(_5n(bR,aN)/ _54($f(i*dx),9.999999974752427E-07)))*0.5))));
if((dy<=0)){return aN;
}return _5q(bR,aN,$f($f($f(bV.walkPace*bV.runTimesAsFast)/ dy)*q));
}
}
function _2o(bV,cG,bS){{return(cG?$f(bV.runTimesAsFast*(bS?bV.runLadenShare:1)):1);
}
}
function _2p(bV,bd,dA,q){{let dz=_3h(bd.swimming,dA.hauls,bV.swimPace,dA.strokesHard,bV.swimHardTimesAsFast,dA.wearySlows,dA.weary,bV.walkPace,_2o(bV,dA.runs,dA.laden),dA.going,dA.crouches,bV.wadePace,dA.depth);
let aN=_5u(dA.heading,dz);
if(!bd.inAir){(bd.pace=_2n(bV,bd.pace,aN,q));
(bd.fly=_5v(bd.pace,dA.pushed));
}
else{if(((bV.steersInAir>0)&&(dA.heading.sqrMagnitude>0.009999999776482582))){(bd.fly=_5q(bd.fly,aN,$f(bV.steersInAir*q)));
}(bd.pace=bd.fly);
}
return _5u(bd.fly,q);
}
}
function _2q(E,F,G,H,I,J){{if((((E<=0)||(F<E))||(H>0))){return 1;
}return((G>=E)?_2r(I):J);
}
}
function _2r(ce){{return(Number.isNaN(ce)?30:_4u(ce,4,60));
}
}
function _2s(ay){{(ay=_4w(ay));
return $f($f(ay*ay)*$f(3 - $f(2*ay)));
}
}
function _2t(dB,q){{let cQ=_5u(dB,_4z($f((-q)/ 0.30000001192092896)));
return((cQ.sqrMagnitude<9.999999974752427E-07)?_5z():cQ);
}
}
function _2u(ax){{return((ax===3)?0.36000001430511475:0);
}
}
function _2v(dC,b){{return(_4r($f(b - dC))<0.3499999940395355);
}
}
function _2w(dE,dD,dC){{(dC.v=0);
{let bC=0.05000000074505806;
for(;(bC<=0.8001000285148621);(bC=$f(bC + 0.05000000074505806))){let bi=dD(bC);
if(($f(dE - bi)>0.4000000059604645)){(dC.v=$f(bC - 0.11999999731779099));
return true;
}
if((_4r($f(bi - dE))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _2x(ax,cX,T){let $1;{return($1=ax,$1===1?(cX?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?T:$throw('SwitchExpressionException'));
}
}
function _2y(dG,dF){{return $f(dF + _4u(_4y(dF,dG),(-120),120));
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
function _30(ax){{return((ax===1)?0.5:1);
}
}
function _31(ax){{return(ax>=2);
}
}
function _32(bI,dH,dI,cS){{return $f((bI?dH:dI)*$f(1 + $f(0.25*cS)));
}
}
function _33(dJ,cR,q,dK){{return(cR?$f(dJ + $f(q / dK)):_54(0,$f(dJ - $f(q*0.6000000238418579))));
}
}
function _34(an,z,dL){{return _5u(_5u(an,$f(1 - _4x($f(z*0.01745329238474369)))),_4w(dL));
}
}
function _35(aY){{return new _x().$new_Single_Single_Single(aY.x,0,aY.z);
}
}
function _36(cT,cK,cN,dM,dN,dJ){{let bE=$f(_54($f(cN + dM),$f(cT.y - 0.25))+ $f(dJ*0.75));
return _5v(new _x().$new_Single_Single_Single(cT.x,$f(bE - dN),cT.z),_5u(cK,_53(0.4000000059604645,0.10000000149011612,dJ)));
}
}
function _37(dO,dP,q){{return _53(dO,dP,$f(1 - _4z($f((-q)/ 0.25))));
}
}
function _38(cT,cU){{let cK=$copy(_5w(cT,cU));
(cK.y=0);
return((cK.sqrMagnitude>9.999999747378752E-05)?cK.normalized:_5t());
}
}
function _39(z,dQ,dR){{return _4u($f(z - dQ),(-80),(dR?40:85));
}
}
function _3a(dS){{return $f(0.4000000059604645 - dS);
}
}
function _3b(i,dT){{return((i - dT)>1.5);
}
}
function _3c(dU,aJ,cO,dt,an,aW,dV){{return((dU||($f(dt - cO)<_54($f(an.magnitude*1.5),0.019999999552965164)))||((aW>=$f(dt - dV))&&aJ));
}
}
function _3d(dW,an,dU){{return $f(dW + $f(an.magnitude*(dU?0.8999999761581421:0.75)));
}
}
function _3e(dX,dM,dY,dN){{return $f($f($f(dX + dM)- dY)- dN);
}
}
function _3f(aI){{return _4u($f((-aI)*0.11999999731779099),0,1);
}
}
function _3g(dZ,dW){{return $f($f(0.03500000014901161*_5b($f(dW*2.200000047683716)))*(dZ?0.30000001192092896:1));
}
}
function _3h(dU,ea,eb,ec,ed,ee,ef,eg,eh,cP,bR,ei,dn){{return $f(ea*(dU?$f($f(eb*(ec?ed:1))*$f(1 - $f(ee*ef))):_53($f($f($f(eg*eh)*cP)*bR),ei,_52(0.15000000596046448,1.100000023841858,dn))));
}
}
function _3i(aW,cO,cN,dM,dN){{return(aW>_54($f(cO + 0.029999999329447746),$f($f(cN + dM)- dN)));
}
}
function _3j(az,cA){{return _4u(az,$f((-cA)*0.41999998688697815),$f(cA*0.41999998688697815));
}
}
function _3k(ej,dY,q,ek){{return _4w($f(ej +((dY>0.05000000074505806)?$f((-q)/ ek):$f(q / 3))));
}
}
function _3l(dn,em,dU,dN,en,el){{if((dn>$f(dN + el))){return true;
}return(em>$f(en +(dU?(-el):el)));
}
}
function _3m(cJ,cK,eo,ep){{return _5v(_5v(new _x().$new_Single_Single_Single(cJ.x,0,cJ.z),_5u(cK.normalized,eo)),_5u(_5y(),ep));
}
}
function _3n(aI,q,bf,al){{return _54($f(aI - $f(bf*q)),(-al));
}
}
function _3o(dX,cN,q,eq,dM){{(dX=_53(dX,cN,$f(1 - _4z($f((-q)/ _53(0.10000000149011612,1.100000023841858,eq))))));
return _54(dX,$f($f(cN - dM)+ 0.05000000074505806));
}
}
function _3p(dO,cI,q){{return _53(dO,_4w(cI.magnitude),$f(1 - _4z($f((-q)/ 0.25))));
}
}
function _3q(dj,er,cN,q,es){{return(dj?cN:_53(er,cN,$f(1 - _4z($f((-q)/ es)))));
}
}
function _3r(et,cC,cE,cF,bf,al,q){{return _5v(et,_5u(_5x(cC,cE),$f(_56($f($f(cE - cF)*bf),al)*q)));
}
}
function _3s(et,bB,cA,cE,cF,bI,eu){{let f=((_4r(et.x)>bB)||(_4r(et.z)>$f(cA*0.41999998688697815)));
return(f&&(cE>_54($f(cF +(bI?0:0.14000000059604645)),eu)));
}
}
function _3t(dY,dO,q){{return $f($f(((dY>0)?0.5:0.3499999940395355)*$f(1 - dO))*q);
}
}
function _3u(z,x,eb,dY,ej,dm,ew,ev){{let cD=$f($f(_5b($f(z*0.01745329238474369))*x)*eb);
if(((dY<=0)&&(z<25))){(cD=0);
}if((ej<=0)){(cD=(-1.600000023841858));
}else{if((dY>0)){(cD=$f(cD -((cD>0)?ev:ew)));
}}if(dm){(cD=1.2000000476837158);
}return cD;
}
}
function _3v(ex,dn){{return _56(ex,_54(0,$f(dn - 0.699999988079071)));
}
}
function _3w(dG,cI,dz){{return _5u(_5e(_5d(0,dG,0),new _x().$new_Single_Single_Single(cI.x,0,cI.y)),dz);
}
}
function _3x(V,Q){{for(let X of V){{if((X.id===Q)){return X.asks;
}}}
return false;
}
}
function _3y(V,Q){{for(let X of V){{if((X.id===Q)){return true;
}}}
return false;
}
}
function _3z(ey){{return _53(4,8,$f($f(ey - 15)/ 15));
}
}
function _40(ez){{return((ez&8)!==0);
}
}
function _41(eA,Y,eB,eC){{return(((eA|(Y?8:0))|(eB?16:0))|(eC?32:0));
}
}
function _42(ez){{return((ez&32)!==0);
}
}
function _43(ez){{return((ez&16)!==0);
}
}
function _44(B,an,eD,eF,eI,ar){{let aG=new _w().$new($f(B.x - eD.x),$f(B.z - eD.z));
let bf=new _w().$new(an.x,an.z);
let dh=aG.magnitude;
let eE=bf.sqrMagnitude;
if((((eF<=0)||(eE<1.000000013351432E-10))||(_5f(aG,bf)>=0))){return an;
}let eG=_4w($f((-_5f(aG,bf))/ eE));
let bb=_5i(aG,_5h(bf,eG)).magnitude;
let eH=_56(eF,$f(dh + eI));
if((bb>=$f(eH - 9.999999747378752E-06))){return an;
}(ar.met=true);
let bO=((dh>9.999999747378752E-05)?_5l(aG,dh):_5j(bf.normalized));
let eJ=new _w().$new(bO.y,(-bO.x));
let bR=bf.magnitude;
let eK=_5f(bf,eJ);
if(((ar.side===0)||(!ar.turned&&(_4r(eK)>$f(0.30000001192092896*bR))))){(ar.side=((eK<0)?(-1):1));
}if(($f(eK*$f(ar.side))<$f(0.800000011920929*bR))){(eK=$f($f(0.800000011920929*bR)*$f(ar.side)));
}let M=_5i(aG,_5h(eJ,eK));
if((M.magnitude<eH)){(M=_5h(M.normalized,eH));
}let eL=_5k(M,aG);
let al=_54(bR,((dh<eF)?eI:0));
if((eL.magnitude>al)){(eL=_5h(eL.normalized,al));
}return new _x().$new_Single_Single_Single(eL.x,an.y,eL.y);
}
}
function _45(eM){{return $f(0.46000000834465027*_4w($f(2 - eM)));
}
}
function _46(T,eM){{let eN=_5c(_54(0,$f(0.5625 - $f(T*T))));
let eO=$f(0.5600000023841858*_56(1,$f(eN / 0.75)));
return((eM<=1)?_53($f($f(eN + 0.11999999731779099)+ 0.03999999910593033),eO,eM):$f(eO*_54(0,$f(2 - eM))));
}
}
function _47(cn){{let ak=$lower($trim(cn,[46,44,63,33,59,58]));
for(let cr of ak.split($char(45))){{if(((cr.length>0)&&((((_6e.indexOf(cr)>0)||(_6f.indexOf(cr)>1))||(cr==="hundred"))||(cr==="thousand")))){return true;
}}}
return false;
}
}
function _48(eP,eQ){let $1;{let aM=(-1);
let dY=0;
{let P=0;
for(;(P<eP.canopies.length);(P=(P + 1|0))){let ct=$at(eP.canopies,P);
if(($at(ct,1)<($at(eQ,1)+ 1))){continue;
}let cW=_49(((1.25 -(_4g(($at(ct,0)- $at(eQ,0)),($at(ct,2)- $at(eQ,2)))/ $at(ct,3)))/ 0.65));
if((cW>dY)){($1=[P,cW],(aM=$1[0]),(dY=$1[1]));
}}
}
return [aM,dY];
}
}
function _49(aY){{return Math.max(0,Math.min(1,aY));
}
}
function _4a(ar,aV,aU,eR,eS){let $1;{let ax=ar.Inside(aV);
let aw=ar.Inside(aU);
($1=[0,1],(eR.v=$1[0]),(eS.v=$1[1]));
{let P=0;
for(;(P<3);(P=(P + 1|0))){let eT=((P===1)?(-0.3):(-$at(ar.size,P)));
let eU=$at(ar.size,P);
let bC=($at(aw,P)- $at(ax,P));
if((Math.abs(bC)<1E-06)){if((($at(ax,P)<eT)||($at(ax,P)>eU))){return false;
}continue;
}
let bd=((eT - $at(ax,P))/ bC);
let g=((eU - $at(ax,P))/ bC);
(eR.v=Math.max(eR.v,Math.min(bd,g)));
(eS.v=Math.min(eS.v,Math.max(bd,g)));
}
}
return(eR.v<eS.v);
}
}
function _4b(eV){{return(16000*Math.pow(0.02812499925494194,eV));
}
}
function _4c(ar,ax){{let aM=9;
for(let bC of ar.doors){{(aM=Math.min(aM,_4f(bC,ax)));
}}
return aM;
}
}
function _4d(eP,eQ,B){let $1,$2,$3;{let eW=0;
for(let ar of eP.rooms){{let eR,eS;if(!($3=_4a(ar,eQ,B,($1={v:null}),($2={v:null})),(eR=$1.v),(eS=$2.v),$3)){continue;
}for(let g of [eR,eS]){{if(((g<=0)||(g>=1))){continue;
}let eX=_4c(ar,[($at(eQ,0)+(($at(B,0)- $at(eQ,0))*g)),($at(eQ,1)+(($at(B,1)- $at(eQ,1))*g)),($at(eQ,2)+(($at(B,2)- $at(eQ,2))*g))]);
if(ar.Holds(eQ)){(eX=Math.min(eX,_4c(ar,eQ)));
}(eW=(eW +(0.35 +(0.65*_49(((eX - 0.8)/ 2.6))))));
}
}
if(((eW*0.75)>=1)){return 1;
}}
}
return(eW*0.75);
}
}
function _4e(bp,bP,bC,cE){{if((bC>=bP)){return 0;
}let de=_49(((bC -(bP*0.6))/(bP*0.4)));
return(((bC<=bp)?1:Math.pow((bp / bC),cE))*(1 -((de*de)*(3 -(2*de)))));
}
}
function _4f(aV,aU){{return Math.sqrt((((($at(aV,0)- $at(aU,0))*($at(aV,0)- $at(aU,0)))+(($at(aV,1)- $at(aU,1))*($at(aV,1)- $at(aU,1))))+(($at(aV,2)- $at(aU,2))*($at(aV,2)- $at(aU,2)))));
}
}
function _4g(ay,az){{return Math.sqrt(((ay*ay)+(az*az)));
}
}
function _4h(eV){{return Math.pow(10,(((-12)*eV)/ 20));
}
}
function _4i(fa,eP,eQ,i){let $7,$8,$9;{let eY,dY;const eZ=(P,fc,fd,cW)=>{let $1,$2,$3,$4,$5,$6;{let bd=$at(fa.sounds,P);
let eF=(bd.place==="round");
let fb=(eF||(bd.place==="canopy"));
let B=(eF?eQ:_4m(fa,bd,fc,(fd??new _s()),eQ,eY,eP));
if((B==null)){return;
}let cm=((((bd.level*cW)*((($1=fd)==null?null:$1.loud)??1))*(fb?(eF?1:dY):_4e(bd.near,bd.far,_4f(B,eQ),bd.steep)))*(bd.wind?_4q(i.clock):1));
if((cm<0.004)){return;
}let eV=(fb?(fe?0.75:0):_4d(eP,eQ,B));
let ff=(((!fe&&(eY>=0))&&!fb)&&(_4g(($at(B,0)- $at($at(eP.canopies,eY),0)),($at(B,2)- $at($at(eP.canopies,eY),2)))<$at($at(eP.canopies,eY),3)));
(cm=(cm*(_4h(eV)*(ff?(1 +(0.25*dY)):1))));
if((cm<0.004)){return;
}let fg=(fb?0:(fe?0.12:(0.06 +((ff?0.3:0.1)*dY))));
aa.push(($2=new _t(),($2.sound=P),($2.spot=fc),($2.k=((($3=fd)==null?null:$3.k)??0n)),($2.stroke=(fd !=null)),($2.clip=bd.clip),($2.at=B),($2.loud=cm),($2.dull=eV),($2.wet=fg),($2.start=((($4=fd)==null?null:$4.start)??0)),($2.pitch=((($5=fd)==null?null:$5.pitch)??1)),($2.take=((($6=fd)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_48(eP,eQ),(eY=$7[0]),(dY=$7[1]));
let fe=$list(eP.rooms).some((v)=>((ar)=>{{return ar.Holds(eQ);
}
})(v));
let aa=[];
{let P=0;
for(;(P<fa.sounds.length);(P=(P + 1|0))){let bd=$at(fa.sounds,P);
if((bd.walks !=null)){continue;
}let fh=fa.clips.get(bd.clip);
if(!Number.isNaN(bd.when)){let aO;let fi=(($8=i.evening,($8 !=null&&((aO=$8),true)))?(aO - bd.when):(-Infinity));
if(((fi>(-0.25))&&(fi<$at($at(fh.takes,0),1)))){eZ(P,0,($9=new _s(),($9.k=BigInt(i.jumps)),($9.start=(i.clock - fi)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let fc=0;
for(;(fc<bd.Spots);(fc=(fc + 1|0))){if(fh.Loops){eZ(P,fc,null,(_4n(bd.hours,i.hour)*((bd.wet !=null)?($at(bd.wet,0)+(($at(bd.wet,1)- $at(bd.wet,0))*i.wet)):1)));
continue;
}
let fj=($most($list(fh.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let bc of _4o(fa,P,fc,(i.clock - fj),(i.clock + 0.25),i)){{if(((bc.start +($at($at(fh.takes,bc.take),1)/ bc.pitch))>i.clock)){eZ(P,fc,bc,1);
}}}
}
}
}
}
return $list($list($then($order(aa,((aY)=>{{return aY.loud;
}
}),-1),((aY)=>{{return aY.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _4j(fk,aV,aU,fl){{{let bi=(((((((Math.imul((fk>>>0),374761393)>>>0)^(Math.imul((aV>>>0),668265263)>>>0))>>>0)^(Math.imul((aU>>>0),1274126177)>>>0))>>>0)^(Math.imul((fl>>>0),1103515245)>>>0))>>>0);
(bi=(Math.imul(((bi ^(bi>>>15))>>>0),2246822519)>>>0));
(bi=(Math.imul(((bi ^(bi>>>13))>>>0),3266489917)>>>0));
return(((bi ^(bi>>>16))>>>0)/ 4294967296);
}
}
}
function _4k(A,ax){let $1;{let aM=$at(A,0);
let bb=Infinity;
{let P=1;
for(;(P<A.length);(P=(P + 1|0))){let aV=$at(A,(P - 1|0));
let aU=$at(A,P);
let ay=($at(aU,0)- $at(aV,0));
let aW=($at(aU,1)- $at(aV,1));
let az=($at(aU,2)- $at(aV,2));
let fm=((ay*ay)+(az*az));
let g=_49((((($at(ax,0)- $at(aV,0))*ay)+(($at(ax,2)- $at(aV,2))*az))/((fm===0)?1:fm)));
let aw=[($at(aV,0)+(ay*g)),($at(aV,1)+(aW*g)),($at(aV,2)+(az*g))];
let fn=_4f(aw,ax);
if((fn<bb)){($1=[aw,fn],(aM=$1[0]),(bb=$1[1]));
}}
}
return aM;
}
}
function _4l(A,ax){{return _4f(_4k(A,ax),ax);
}
}
function _4m(fa,bd,fc,dW,eQ,eY,eP){{if((bd.at !=null)){return $at(bd.at,fc);
}if((bd.line !=null)){return _4k(bd.line,eQ);
}if((bd.paths !=null)){let aV=$at($at(bd.paths,fc),0);
let aU=$at($at(bd.paths,fc),1);
return [($at(aV,0)+(($at(aU,0)- $at(aV,0))*dW.along)),($at(aV,1)+(($at(aU,1)- $at(aV,1))*dW.along)),($at(aV,2)+(($at(aU,2)- $at(aV,2))*dW.along))];
}
if((eY<0)){return null;
}let ct=$at(eP.canopies,eY);
if((bd.place !=="rim")){return [($at(ct,0)+(($at(eQ,0)- $at(ct,0))*0.6)),$at(ct,1),($at(ct,2)+(($at(eQ,2)- $at(ct,2))*0.6))];
}let bQ=(Math.atan2(($at(eQ,2)- $at(ct,2)),($at(eQ,0)- $at(ct,0)))+(2.4*(_4p(fa.seed,BigInt(eY),dW.k,9)- 0.5)));
return [($at(ct,0)+(Math.cos(bQ)*$at(ct,3))),($at(eQ,1)- 1.4),($at(ct,2)+(Math.sin(bQ)*$at(ct,3)))];
}
}
function _4n(fo,fp){{if((fo==null)){return 1;
}let bi=(((fp % 24)+ 24)% 24);
{let P=0;
for(;(P<fo.length);(P=(P + 1|0))){let aV=$at(fo,P);
let aU=$at(fo,$rem((P + 1|0),fo.length));
let fj=((($at(aU,0)- $at(aV,0))+ 24)% 24);
let aO=(((bi - $at(aV,0))+ 24)% 24);
if((fj===0)){(fj=24);
}if((aO<=fj)){return($at(aV,1)+((($at(aU,1)- $at(aV,1))*aO)/ fj));
}}
}
return 0;
}
}
function _4o(fa,P,fc,aG,M,i){let $1,$2;{let bd=$at(fa.sounds,P);
let fq=[];
let bu=BigInt((Math.imul(P,97)+ fc|0));
let fr=(($1=bd.paths)==null?null:$at($1,fc));
let bD=((fr !=null)?(_4f($at(fr,0),$at(fr,1))/ bd.pace):((bd.bout !=null)?$at(bd.bout,0):0));
let eF=((bD>0)?(bD +((bd.rests>=0)?bd.rests:$at(bd.bout,1))):0);
let cW=((_4n(bd.hours,i.hour)*((bd.wet !=null)?($at(bd.wet,0)+(($at(bd.wet,1)- $at(bd.wet,0))*i.wet)):1))*(bd.stirred?i.stirred:1));
let bB=(fa.clips.get(bd.clip).takes.length>>1);
let fs=((bd.pitch !=null)?$at(bd.pitch,0):0.95);
let bh=((bd.pitch !=null)?$at(bd.pitch,1):1.06);
{let bc=$l($dl(Math.floor((aG / bd.every)))- 1n);
for(;((Number(bc)*bd.every)<=M);(bc=$l(bc + 1n))){let ft=((Number(bc)+(bd.loose*_4p(fa.seed,bu,bc,1)))*bd.every);
if(((ft<aG)||(ft>M))){continue;
}let eE=0;
let fu=_4p(fa.seed,bu,bc,2);
if((eF>0)){let fv=(ft +(eF*_4p(fa.seed,bu,0n,3)));
let fw=$dl(Math.floor((fv / eF)));
(eE=((fv -(Number(fw)*eF))/ bD));
if((eE>1)){continue;
}if((_4p(fa.seed,bu,fw,4)<0.5)){(eE=(1 - eE));
}(fu=_4p(fa.seed,bu,fw,5));
}
if((fu>=cW)){continue;
}fq.push(($2=new _s(),($2.spot=fc),($2.k=bc),($2.start=ft),($2.along=eE),($2.take=((bB>0)?(Math.imul(Number(BigInt.asIntN(32,(bc&1n))),bB)+ $i(Math.floor((_4p(fa.seed,bu,bc,6)*bB)))|0):0)),($2.pitch=(fs +((bh - fs)*_4p(fa.seed,bu,bc,7)))),($2.loud=(0.72 +(0.28*_4p(fa.seed,bu,bc,8)))),$2));
}
}
return fq;
}
}
function _4p(fk,aV,aU,fl){{return _4j(fk,Number(BigInt.asIntN(32,aV)),Number(BigInt.asIntN(32,aU)),fl);
}
}
function _4q(fx){{return((0.62 +(0.24*Math.sin(((fx*0.19)+(1.7*Math.sin((fx*0.037)))))))+(0.14*Math.sin(((fx*0.43)+ 2))));
}
}
function _4r(au){{return Math.abs(au);
}
}
function _4s(aW,ay){{return $f(Math.atan2(aW,ay));
}
}
function _4t(au){{return $f(Math.ceil(au));
}
}
function _4u(fy,fz,fA){{if((fy<fz)){(fy=fz);
}else{if((fy>fA)){(fy=fA);
}}return fy;
}
}
function _4v(fy,fz,fA){{if((fy<fz)){(fy=fz);
}else{if((fy>fA)){(fy=fA);
}}return fy;
}
}
function _4w(fy){{if((fy<0)){return 0;
}if((fy>1)){return 1;
}return fy;
}
}
function _4x(au){{return $f(Math.cos(au));
}
}
function _4y(fD,fC){{let fB=_59($f(fC - fD),360);
if((fB>180)){(fB=$f(fB - 360));
}return fB;
}
}
function _4z(fE){{return $f(Math.exp(fE));
}
}
function _50(au){{return $f(Math.floor(au));
}
}
function _51(fy){{return((fy<=0.040449999272823334)?$f(fy / 12.920000076293945):_58($f($f(fy + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _52(aV,aU,fy){{return((aV !==aU)?_4w($f($f(fy - aV)/ $f(aU - aV))):0);
}
}
function _53(aV,aU,g){{return $f(aV + $f($f(aU - aV)*_4w(g)));
}
}
function _54(aV,aU){{return((aV>aU)?aV:aU);
}
}
function _55(aV,aU){{return((aV>aU)?aV:aU);
}
}
function _56(aV,aU){{return((aV<aU)?aV:aU);
}
}
function _57(fD,fC,fF){{return((_4r($f(fC - fD))<=fF)?fC:$f(fD + $f(_5a($f(fC - fD))*fF)));
}
}
function _58(au,ax){{return $f(Math.pow(au,ax));
}
}
function _59(g,cA){{return _4u($f(g - $f(_50($f(g / cA))*cA)),0,cA);
}
}
function _5a(au){{return((au>=0)?1:(-1));
}
}
function _5b(au){{return $f(Math.sin(au));
}
}
function _5c(au){{return $f(Math.sqrt(au));
}
}
function _5d(ay,aW,az){{let fG=$f($f(ay*0.01745329238474369)*0.5);
let fH=$f($f(aW*0.01745329238474369)*0.5);
let fI=$f($f(az*0.01745329238474369)*0.5);
let fJ=_5b(fG);
let fK=_4x(fG);
let fL=_5b(fH);
let fM=_4x(fH);
let fN=_5b(fI);
let fO=_4x(fI);
return new _v().$new($f($f($f(fM*fJ)*fO)+ $f($f(fL*fK)*fN)),$f($f($f(fL*fK)*fO)- $f($f(fM*fJ)*fN)),$f($f($f(fM*fK)*fN)- $f($f(fL*fJ)*fO)),$f($f($f(fM*fK)*fO)+ $f($f(fL*fJ)*fN)));
}
}
function _5e(fP,fZ){{let ay=$f(fP.x*2);
let aW=$f(fP.y*2);
let az=$f(fP.z*2);
let fQ=$f(fP.x*ay);
let fR=$f(fP.y*aW);
let fS=$f(fP.z*az);
let fT=$f(fP.x*aW);
let fU=$f(fP.x*az);
let fV=$f(fP.y*az);
let fW=$f(fP.w*ay);
let fX=$f(fP.w*aW);
let fY=$f(fP.w*az);
return new _x().$new_Single_Single_Single($f($f($f($f(1 - $f(fR + fS))*fZ.x)+ $f($f(fT - fY)*fZ.y))+ $f($f(fU + fX)*fZ.z)),$f($f($f($f(fT + fY)*fZ.x)+ $f($f(1 - $f(fQ + fS))*fZ.y))+ $f($f(fV - fW)*fZ.z)),$f($f($f($f(fU - fX)*fZ.x)+ $f($f(fV + fW)*fZ.y))+ $f($f(1 - $f(fQ + fR))*fZ.z)));
}
}
function _5f(ga,gb){{return $f($f(ga.x*gb.x)+ $f(ga.y*gb.y));
}
}
function _5g(aV,aU,g){{(g=_4w(g));
return new _w().$new($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)));
}
}
function _5h(aV,bC){{return new _w().$new($f(aV.x*bC),$f(aV.y*bC));
}
}
function _5i(aV,aU){{return new _w().$new($f(aV.x + aU.x),$f(aV.y + aU.y));
}
}
function _5j(aV){{return new _w().$new((-aV.x),(-aV.y));
}
}
function _5k(aV,aU){{return new _w().$new($f(aV.x - aU.x),$f(aV.y - aU.y));
}
}
function _5l(aV,bC){{return new _w().$new($f(aV.x / bC),$f(aV.y / bC));
}
}
function _5m(){{return new _w().$new(0,0);
}
}
function _5n(ga,gb){{return $f($f($f(ga.x*gb.x)+ $f(ga.y*gb.y))+ $f(ga.z*gb.z));
}
}
function _5o(aV,aU,g){{(g=_4w(g));
return new _x().$new_Single_Single_Single($f(aV.x + $f($f(aU.x - aV.x)*g)),$f(aV.y + $f($f(aU.y - aV.y)*g)),$f(aV.z + $f($f(aU.z - aV.z)*g)));
}
}
function _5p(gc){{return $f(Math.sqrt($f($f($f(gc.x*gc.x)+ $f(gc.y*gc.y))+ $f(gc.z*gc.z))));
}
}
function _5q(fD,fC,gd){{let ay=$f(fC.x - fD.x);
let aW=$f(fC.y - fD.y);
let az=$f(fC.z - fD.z);
let bP=$f($f($f(ay*ay)+ $f(aW*aW))+ $f(az*az));
if(((bP===0)||((gd>=0)&&(bP<=$f(gd*gd))))){return fC;
}let ge=$f(Math.sqrt(bP));
return new _x().$new_Single_Single_Single($f(fD.x + $f($f(ay / ge)*gd)),$f(fD.y + $f($f(aW / ge)*gd)),$f(fD.z + $f($f(az / ge)*gd)));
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
function _60(eE,gg){{let eT=0;
let eU=(eE.length - 1|0);
{while((((eU - eT|0)>1))){let gf=((eT + eU|0)/ 2|0);
if(($at(eE,gf)<=gg)){(eT=gf);
}else{(eU=gf);
}}
}
let bX=$f($at(eE,eU)- $at(eE,eT));
return [eT,((bX>9.999999747378752E-06)?$f($f(gg - $at(eE,eT))/ bX):0)];
}
}
function _61(aV,aU){{return $f($f(_54(aV,aU)+ 0.05000000074505806)/ $f(_56(aV,aU)+ 0.05000000074505806));
}
}
function _62(A,d){let $1,$2;{let gh=new _z();
let aa=A.words;
let gi=A.wide;
let gj=A.space;
let cQ=(-gj);
for(let gk of gi){{(cQ=$f(cQ + $f(gk + gj)));
}}
let ay=0;
let gl=(-1);
let cn=0;
let gm=0;
let gn=0;
let go=0;
{let P=0;
for(;(P<aa.length);(P=(P + 1|0))){let gp=((P>0)&&_65($at(aa,(P - 1|0))));
if(gp){(gm=(gm + 1|0));
}if((((gl<0)||($f($f(ay + gj)+ $at(gi,P))>d))||((gp&&(ay>$f(d*0.44999998807907104)))&&(cQ>$f(d*0.30000001192092896))))){if(((gl>=0)&&gp)){(gn=(gn + 1|0));
}(gl=(gl + 1|0));
gh.rows.push(0);
(ay=(-gj));
(go=0);
}
(ay=$f(ay + gj));
let gq=((_1j($at(aa,P))>0)?cn:_55(0,(cn - 1|0)));
gh.parts.push(($1=new _12(),($1.row=gl),($1.word=gq),($1.from=ay),($1.to=$f(ay + $at(gi,P))),$1));
if((A.advance==null)){(ay=$f(ay + $at(gi,P)));
}else{for(let ct of $chars($at(aa,P))){{gh.letters.push(($2=new _10(),($2.c=ct),($2.x=ay),($2.row=gl),($2.word=gq),($2.part=P),$2));
(ay=$f(ay + A.advance(ct)));
}
}
}$put(gh.rows,gl,ay);
(cQ=$f(cQ - $f($at(gi,P)+ gj)));
(go=(go + 1|0));
if((_1j($at(aa,P))>0)){(cn=(cn + 1|0));
}}
}
(gh.lines=gh.rows.length);
for(let ar of gh.rows){{(gh.wide=_54(gh.wide,ar));
}}
if((gh.lines>1)){(gh.uneven=$f($f(_54(0,$f(0.550000011920929 - $f($back(gh.rows,1,$at)/ gh.wide)))+((go<2)?0.30000001192092896:0))+(((gm>0)&&(gn===0))?0.25:0)));
}return gh;
}
}
function _63(gg,bH,aA){{let bc=$at(_6g,_4v(aA,0,(_6g.length - 1|0)));
return _4u($f($f(0.05999999865889549*bc)/ $f($f(2*_54(gg,0.10000000149011612))*bH)),_56($f(0.026000000536441803*bc),0.05000000074505806),0.05000000074505806);
}
}
function _64(gr,gs){{return _54(0.004000000189989805,$f($f($f(gr + 0.05000000074505806)/ $at(_6h,_4v(gs,0,(_6h.length - 1|0))))- 0.05000000074505806));
}
}
function _65(cn){let $1;{return($1=$back(cn,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _66(ca,h){{return $f($f(h + $f($f(ca.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _67(ct){{return $f($f($f(0.2125999927520752*ct.linear.r)+ $f(0.7152000069618225*ct.linear.g))+ $f(0.0722000002861023*ct.linear.b));
}
}
function _68(cd,gt){let $1;{let gk=($1=new _11(),($1.words=cd.split($char(32)).filter((v)=>v)),($1.space=$f(gt(32)*1.100000023841858)),($1.advance=gt),$1);
(gk.wide=$made(gk.words.length,()=>0));
{let P=0;
for(;(P<gk.words.length);(P=(P + 1|0))){for(let ct of $chars($at(gk.words,P))){{$put(gk.wide,P,$f($at(gk.wide,P)+ gt(ct)));
}}
}}
return gk;
}
}
function _69(A,al){{const eZ=(d)=>{{let aU=_62(A,d);
if(((aU.wide<=$f(_54(al,gu)+ 9.999999747378752E-05))&&!aa.some((v)=>((aZ)=>{{return((aZ.lines===aU.lines)&&(_4r($f(aZ.wide - aU.wide))<0.0010000000474974513));
}
})(v)))){aa.push(aU);
}return;
}
};
let aa=[];
let gu=0;
let fm=_62(A,1000000).wide;
for(let gk of A.wide){{(gu=_54(gu,gk));
}}
for(let D of _6i){{let do_=_54(gu,_56(D,al));
eZ($f(do_ + 0.0010000000474974513));
eZ($f(_54(gu,_56(do_,$f($f(fm / _4t($f(fm / do_)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return aa;
}
}
function _6a(ca,al,gt){{return _69(_68(ca,gt),al);
}
}
function _6b(aV,bk){{let bd=0;
for(let aU of bk){{if(((_4r($f(aV.x - aU.x))<$f($f(aV.w + aU.w)- 9.999999974752427E-07))&&(_4r($f(aV.y - aU.y))<$f($f(aV.h + aU.h)- 9.999999974752427E-07)))){(bd=$f(bd + $f($f(aV.Over(aU)*aU.much)+ 9.999999974752427E-07)));
}}}
return bd;
}
}
function _6c(aV,ak,aU,bA){let $1,$2,$3;{return(($f(aV - ak)>=$f($f(aU + bA)- 9.999999747378752E-06))?($1=new _14(),($1.s=1),($1.gap=_54(0,$f($f($f(aV - ak)- aU)- bA))),$1):(($f(aV + ak)<=$f($f(aU - bA)+ 9.999999747378752E-06))?($2=new _14(),($2.s=(-1)),($2.gap=_54(0,$f($f($f(aU - bA)- aV)- ak))),$2):($3=new _14(),($3.gap=$f($f(aV - aU)/ bA)),$3)));
}
}
let _6d=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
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
