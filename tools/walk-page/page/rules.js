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
constructor(){this.askedJump=1000;this.at=new _r();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.dip=0;this.dipSpeed=0;this.diveLook=0;this.diveSpeed=new _r();this.diveWet=false;this.diving=false;this.eyeWas=0;this.eyesOff=0;this.feet=new _r();this.floatAt=0;this.fly=new _r();this.footfall=0;this.haul=0;this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _r();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _r();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _r();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.tilts=0;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _r();this.faces=new _r();this.foot=new _r();this.head=new _r();this.past=new _r();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _5h(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _r().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _5h(this.On(g),_5f(this.faces,0.20000000298023224));
}
}
get Length(){{return _5h(this.head,this.foot).magnitude;
}
}
On(g){{return _5g(this.foot,_5f(this.Along,_4f(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _r();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _5();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _6{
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
Next(i,j,k,l,m,n,o){{return this.Pose(_2r(i,j,k,l,m,n,o));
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
class _7{
constructor(){this.downTimesAsFast=1;this.pullsAtEachRung=0;this.up=0.8999999761581421;this.upLaden=0.550000011920929;}
}
class _8{
constructor(){this.At=0;this.Climbing=false;this.On=new _4();this.cameOffTheFloor=false;this.pace=new _7();this.since=0.3499999940395355;}
Climbs(x,z,w,v,q){{if(!this.Climbing){return 0;
}if((v||!_15(w))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_4c(x)>=0.10000000149011612)));
let y=(this.cameOffTheFloor?(-_4c(x)):_16(x,z));
(this.At=$f(this.At + $f($f(y*_17(this.pace,y,(w>0),this.At))*q)));
if(((y>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((y<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_4f(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(u){{(this.Climbing=false);
(this.since=0);
(this.At=_4f(this.At,0,this.On.Length));
return u;
}
}
Onto(u){let $1;{return($1=u,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){{(this.On=A);
(this.At=_4f(B,0,A.Length));
(this.cameOffTheFloor=C);
(this.Climbing=true);
}
}
}
class _9{
constructor(){}
}
class _a{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _b{
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _r();this.laden=false;this.pushed=new _r();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _b();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _c{
constructor(){this.before=new _r();this.stand=new $Table();this.stepped=false;this.wished=new _r();}
Given(F){let $1,$2;{let D;let E=0;
if(($2=this.stand.read(F,($1={v:null}),null),(D=$1.v),$2)){{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){(E=_4p(E,$at(D.room,G).given));
}}
}return E;
}
}
Stand(F,B,c){let $1,$2;{let D;if(((B==null)||(B.length===0))){this.stand.delete(F);
return;
}
if(!($2=this.stand.read(F,($1={v:null}),null),(D=$1.v),$2)){this.stand.set(F,(D=new _e()));
}(D.at=B);
(D.faces=c);
if((D.room.length<B.length)){(D.room=$sized(D.room,B.length,()=>new _d(),true));
}}
}
Step(B,H,q,P,M){let $1,$2,$3;{if((this.stand.size===0)){return H;
}let I=new _q().$new(H.x,H.z).magnitude;
let J=((this.stepped&&(I>9.999999747378752E-06))&&(new _q().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _q().$new(this.wished.x,this.wished.z).magnitude)));
let K=null;
for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((L.met&&J)){(L.stuck=$f(L.stuck + q));
if(((L.stuck>0.10000000149011612)&&!L.turned)){($1=[true,(-L.side|0),0],(L.turned=$1[0]),(L.side=$1[1]),(L.stuck=$1[2]));
}else{if((L.turned&&((K??(K=((M==null)||M(_5i(H,I)))))===true))){(L.given=_4r(2,$f(L.given + $f(q /((L.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!L.met){($2=[_4p(0,$f(L.given - $f(q / 1.2000000476837158))),0,(L.turned&&(L.given>0))],(L.given=$2[0]),(L.stuck=$2[1]),(L.turned=$2[2]));
}}(L.met=false);
}
}
}}
($3=[B,H,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let N=0;
for(;(N<2);(N=(N + 1|0))){for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((_4c($f($at(D.at,G).y - B.y))>1.399999976158142)){continue;
}if((D.faces !=null)){let O=$at(D.faces,G);
(H=_3p(B,H,O.at,_3r($f($f(O.at.y - B.y)- P),L.given),$f(2*q),L));
}
(H=_3p(B,H,$at(D.at,G),_3q(L.given),$f(2*q),L));
}
}
}}
}}
return H;
}
}
}
class _d{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _d();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _e{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _d());}
}
class _f{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _f();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _g{
constructor(){this.canopies=[];this.rooms=[];}
}
class _h{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _h();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(R){{let Q=this.Inside(R);
return((((Math.abs($at(Q,0))<=$at(this.size,0))&&(Math.abs($at(Q,2))<=$at(this.size,2)))&&($at(Q,1)>=(-0.3)))&&($at(Q,1)<=$at(this.size,1)));
}
}
Inside(R){{let S=($at(R,0)- $at(this.at,0));
let T=($at(R,2)- $at(this.at,2));
return [((S*this.cos)-(T*this.sin)),($at(R,1)- $at(this.at,1)),((S*this.sin)+(T*this.cos))];
}
}
$new(B,U,V,W,X){{(this.at=B);
(this.size=U);
(this.sin=V);
(this.cos=W);
(this.doors=X);
}
return this;}
}
class _i{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _j{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _k{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _l{
constructor(){this.At=new _r();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aa,H,q){let $1,$2,$3;{let Y,Z;(this.Rise=_3f(this.Rise,q,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(aa,_5g(H,_5f(_5j(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(Y=$1.v),(Z=$2.v),$3));
if(((this.Rise>0)&&Z)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_5h(this.At,aa).sqrMagnitude<9.999999974752427E-07))?$f(this.still + q):0));
(this.InAir=((this.Rise>0)||(!Y&&(this.still<0.30000001192092896))));
if(!this.InAir){(this.Rise=(this.still=0));
}}
}
Hauls(ab,q){{(this.hauled=(ab?$f(this.hauled + q):0));
if((this.hauled<this.numbers.haulsOutAfter)){return false;
}this.Settled();
return true;
}
}
Settled(){{(this.Lift=(this.still=(this.hauled=0)));
}
}
Steps(aa,H,ac,ad,ae,af,q){{(this.Rise=ac);
(this.InAir=ad);
(this.At=aa);
if((ad||ae)){if(ae){(this.Rise=af);
}this.Flies(aa,H,q);
}
else{this.Walks(aa,H);
}(this.Lift=$f((((ad||ae)||this.InAir)?this.Lift:_4f($f($f(this.Lift + aa.y)- this.At.y),(-0.5),0.5))*_4k($f((-q)/ _4p(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(aa,H){let $1,$2,$3;{let ag=aa;
let E=(-1);
let ah=_2x(H).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let ai of this.lifts){{let aj=this.moves(aa,H,ai,($1={v:null}),($2={v:null}));
let ak=_2x(_5h(aj,aa)).magnitude;
if((ak>$f(E + 9.999999747378752E-05))){($3=[aj,ak],(ag=$3[0]),(E=$3[1]));
}if((ak>=$f(ah*this.numbers.slidesByStepsAt))){break;
}}
}
return ag;
}
}
$new(al,am){{(this.moves=al);
(this.numbers=(am??new _1()));
}
return this;}
Walks(aa,H){let $1,$2,$3;{let Y;let an=this.Strode(aa,H);
let ao=($3=this.moves(an,_5f(_5d(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(Y=$1.v),$3);
(this.At=(Y?ao:an));
(this.InAir=!Y);
(this.Rise=0);
}
}
}
class _m{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _m();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _n{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _n();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _o{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _o();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(L,ap,aq,ar){{(this.r=L);
(this.g=ap);
(this.b=aq);
(this.a=ar);
}
return this;}
get linear(){{return new _o().$new_Single_Single_Single_Single(_4m(this.r),_4m(this.g),_4m(this.b),this.a);
}
}
}
class _p{
constructor(){this.w=0;this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _p();o.w=this.w;o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.w=o.w;this.x=o.x;this.y=o.y;this.z=o.z;}
$new(S,as_,T,D){{(this.x=S);
(this.y=as_);
(this.z=T);
(this.w=D);
}
return this;}
}
class _q{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _q();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let at=this.magnitude;
if((at>9.999999747378752E-06)){this.$set(_56($copy(this),at));
}else{this.$set(_57());
}}
}
$new(S,as_){{(this.x=S);
(this.y=as_);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let au=new _q().$new(this.x,this.y);
au.Normalize();
return au;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _r{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _r();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(S,as_,T){{(this.x=S);
(this.y=as_);
(this.z=T);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _5c(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _s{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _s();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(av){{let ar=_4p(0,$f($f(_4c($f(this.x - av.x))- this.w)- av.w));
let aq=_4p(0,$f($f(_4c($f(this.y - av.y))- this.h)- av.h));
return _4x($f($f(ar*ar)+ $f(aq*aq)));
}
}
In(aw){{return(($f(_4c(this.x)- this.w)<$f(aw*0.5))&&($f(_4c(this.y)- this.h)<0.5));
}
}
Over(av){{return $f(_4p(0,$f(_4r($f(this.x + this.w),$f(av.x + av.w))- _4p($f(this.x - this.w),$f(av.x - av.w))))*_4p(0,$f(_4r($f(this.y + this.h),$f(av.y + av.h))- _4p($f(this.y - this.h),$f(av.y - av.h)))));
}
}
}
class _t{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _u{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _u();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _v{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _w{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _w();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _x{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _r();this.hem=0;this.placed=false;this.pos=new _q();this.share=0;this.side=0;this.size=(-1);this.x=new _y();this.xs=[];this.y=new _y();this.ys=[];}
Best(ax,aD,aC){let $1,$2,$3,$4;{$sorts(ax,((ar,aq)=>{{return $less(ar[0],aq[0]);
}
}));
let ay=Infinity;
{let G=0;
for(;((G<ax.length)&&(G<10));(G=(G + 1|0))){let B,aq,az,aA;let aB=$f($at(ax,G)[0] +((($1=aC)==null?null:$1($at(ax,G)[1]))??0));
if((aB>=ay)){continue;
}(ay=aB);
($2=$at(ax,G),(B=$2[1]),(aq=$2[2]),(az=$2[3]),(aA=$2[4]));
($3=[aq,az,aA],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_5x(B.x,B.w,aD.x,aD.w),_5x(B.y,B.h,aD.y,aD.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,aF,aE,aD,aI,aH,aC){let $1;{let ax=[];
for(let aq of _5u(A,$f($f($f($f(aE.aspect - 0.07999999821186066)*aF)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let az of _66){{let D,aG;if(((az<1)&&($f(aH*az)<0.025974001735448837))){continue;
}($1=this.Sized(aq,aH,az,aF,aE.aspect),(D=$1[0]),(aG=$1[1]));
this.Weigh(ax,aq,D,aG,az,aD,aI,aE.aspect);
}
}
}}
this.Best(ax,aD,aC);
}
}
Hang(D,aG,aE,aJ,c,q){let $1;{let aD=aE.Box(aJ.at,_65,aJ.size);
if((!this.placed||(this.aspect !==aE.aspect))){let ax=[];
this.Weigh(ax,null,D,aG,1,aD,c,aE.aspect);
if((ax.length===0)){return null;
}this.Best(ax,aD,null);
(this.aspect=aE.aspect);
}
let aK=this.Keep(new _q().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,c,aE.aspect);
(this.pos=(this.placed?_51(this.pos,aK,$f(1 - _4k($f((-5)*q)))):aK));
(this.placed=true);
let B=this.Keep(this.pos,D,aG,aD,c,aE.aspect);
return($1=new _s(),($1.x=B.x),($1.y=B.y),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),($1.much=1),$1);
}
}
Keep(aK,D,aG,aD,aI,aw){let $1,$2,$3;{let aL=_4p(0,$f($f($f(aw*0.5)- 0.03999999910593033)- D));
let aM=_4p(0,$f(0.46000000834465027 - aG));
let aN=($1=new _s(),($1.x=_4f(aK.x,(-aL),aL)),($1.y=_4f(aK.y,(-aM),aM)),($1.w=D),($1.h=aG),$1);
if((_5w(aN,aI)<=0)){return new _q().$new(aN.x,aN.y);
}this.Rooms(D,aG,aD,aI,aw,aN);
let ay=Infinity;
let ag=new _q().$new(aN.x,aN.y);
for(let aO of this.xs){{for(let aP of this.ys){{let aQ=_5w(($2=new _s(),($2.x=aO),($2.y=aP),($2.w=D),($2.h=aG),$2),aI);
let aB=$f($f($f(aQ*4000)+((aQ>0)?60:0))+ new _q().$new($f(aO - aN.x),$f(aP - aN.y)).magnitude);
if((aB<ay)){($3=[aB,new _q().$new(aO,aP)],(ay=$3[0]),(ag=$3[1]));
}}
}
}}
return ag;
}
}
PlaceLine(A,aF,aE,aJ,c,U,q,aC){let $1,$2,$3;{let D,aG,aR;(this.head=((this.placed&&(_5h(aJ.at,this.head).magnitude<1))?_59(this.head,aJ.at,$f(1 - _4k($f((-9)*q)))):aJ.at));
let aD=aE.Box(this.head,_65,aJ.size);
let aI=c;
let aS=$copy(aE.Box(aJ.at,_64,$f(aJ.size*1.1200000047683716)));
(aS.much=3);
if(aS.In(aE.aspect)){aI.push($copy(aS));
}let aH=_5o(aD.far,aE.tall,U);
if((((this.block==null)||(this.aspect !==aE.aspect))||(this.size !==U))){this.Choose(A,aF,aE,aD,aI,aH,aC);
}($1=[U,aE.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,aH,this.share,aF,aE.aspect),(D=$2[0]),(aG=$2[1]),(aR=$2[2]));
(this.em=aR);
let aK=this.Keep(new _q().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,aI,aE.aspect);
if(!this.placed){(this.pos=aK);
}(this.placed=true);
let aT=((_55(aK,this.pos).magnitude<0.029999999329447746)?aK:_51(this.pos,aK,$f(1 - _4k($f((-14)*q)))));
(this.pos=this.Keep(aT,D,aG,aD,aI,aE.aspect));
return($3=new _s(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=D),($3.h=aG),($3.ahead=aD.ahead),($3.far=aD.far),($3.much=1),$3);
}
}
Rooms(D,aG,aD,aI,aw,aY){let $1;{let aU;const aV=(au)=>{{this.xs.push(_4f(au,(-aL),aL));
return;
}
};
const aW=(au)=>{{this.ys.push(_4f(au,(-aM),aM));
return;
}
};
const aX=(aq)=>{{{let aA=(-1);
for(;(aA<2);(aA=(aA + 2|0))){aV($f(aq.x + $f($f(aA)*$f($f(aq.w + D)+ 0.012000000104308128))));
aW($f(aq.y + $f($f(aA)*$f($f(aq.h + aG)+ 0.012000000104308128))));
}
}
return;
}
};
let aL=$f($f($f(aw*0.5)- 0.03999999910593033)- D);
let aM=$f(0.46000000834465027 - aG);
(this.xs.length=0);
(this.ys.length=0);
if(((aL<0)||(aM<0))){return;
}aX(aD);
aV(aD.x);
aW($f(aD.y - $f(0.6000000238418579*aD.h)));
aW(aD.y);
aW($f(aD.y + $f(0.5*aD.h)));
for(let aq of aI){{aX(aq);
}}
if(($1=aY,($1 !=null&&((aU=$1),true)))){aV(aU.x);
aW(aU.y);
}
{let az=(-2);
for(;(az<3);(az=(az + 1|0))){aV($f($f($f(az)*0.5)*aL));
aW($f($f($f(az)*0.5)*aM));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aq,aH,az,aF,aw){{let aR=$f(_4p(_4r($f(aH*az),$f($f($f(aw - 0.07999999821186066)/ $f(aq.wide + $f(2*this.hem)))*aF)),0.026000000536441803)/ aF);
return [$f($f($f(aq.wide*0.5)+ this.hem)*aR),$f($f($f(aq.High*0.5)+ this.hem)*aR),aR];
}
}
Weigh(ax,aq,D,aG,az,aD,aI,aw){let $1;{this.Rooms(D,aG,aD,aI,aw,null);
for(let aO of this.xs){{for(let aP of this.ys){{let B=($1=new _s(),($1.x=aO),($1.y=aP),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),$1);
let aQ=_5w(B,aI);
let aA=(($f(aO - D)>=$f(aD.x + aD.w))?1:(($f(aO + D)<=$f(aD.x - aD.w))?(-1):0));
let Y=($f(aP + aG)<=$f(aD.y - $f(aD.h*0.5)));
let aN=(aD.far<1.7000000476837158);
let aB=$f($f($f($f($f($f($f($f($f($f($f(aQ*4000)+((aQ>0)?60:0))+ $f(B.Apart(aD)*7))+ $f(_4p(0,$f($f(2*D)- $f(aw*0.6200000047683716)))*1.5))+((aq==null)?0:$f($f($f(_4q(0,(aq.lines - 3|0)))*0.11999999731779099)+ $f(aq.uneven*0.30000001192092896))))+ $f($f(1 - az)*3))+((aA !==0)?$f(_4c($f(aP - aD.y))*0.800000011920929):(Y?0.1599999964237213:0.10000000149011612)))+(((aN&&(aA===0))&&!Y)?6:0))+(((aN&&(aA !==0))&&($f(aP - aG)>aD.y))?2:0))-(((aA !==0)&&(((aD.x>0)?(-1):1)===aA))?0.05000000074505806:0))+ $f(_4c(aO)*0.05000000074505806));
ax.push([aB,B,aq,az,aA]);
}
}
}}
}
}
}
class _y{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _y();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(ba,aq,aZ){{return((this.s !==0)?$f(aq + $f($f(this.s)*$f($f(aZ + ba)+ this.gap))):$f(aq + $f(this.gap*aZ)));
}
}
}
class _z{
constructor(){this.ahead=new _r();this.aspect=0;this.eye=new _r();this.right=new _r();this.tall=0;this.up=new _r();}
$copy(){const o=new _z();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,ba,U){let $1,$2,$3;{let bb=_5h(B,this.eye);
let bc=_58(bb,this.ahead);
let S=_58(bb,this.right);
let as_=_58(bb,this.up);
let az=$f(U / $f($f(2*this.tall)*_4p($f(bc - 0.09000000357627869),0.10000000149011612)));
let aq=($1=new _s(),($1.w=$f(ba.x*az)),($1.h=$f(ba.y*az)),($1.ahead=bc),($1.far=bb.magnitude),($1.much=1),$1);
if((bc>0.11999999731779099)){($2=[$f(S / $f($f(bc*2)*this.tall)),$f(as_ / $f($f(bc*2)*this.tall))],(aq.x=$2[0]),(aq.y=$2[1]));
}else{($3=[((S<0)?(-9):9),_4f($f(as_ / $f($f(_4p(_4c(S),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aq.x=$3[0]),(aq.y=$3[1]));
}return aq;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bd,be,bf,ai,bg,aw){let $1;{($1=[bd,be,bf,ai,bg,aw],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _10(S,ba){{return _4f(S,(-ba),ba);
}
}
function _11(bh,bi,bj){{return(bh?bi:bj);
}
}
function _12(bl,bk,q){{(bk.v=$f(bk.v + $f($f($f((-bl.v)*180)- $f(bk.v*16))*q)));
(bl.v=$f(bl.v + $f(bk.v*q)));
}
}
function _13(B,bm,m){{let aa=new _q().$new($f(B.x - bm.x),$f(B.z - bm.z));
let bn=_4d(aa.x,aa.y);
let ay=$f(aa.magnitude + 0.03999999910593033);
{let az=0;
for(;(az<2);(az=(az + 1|0))){for(let ar of _5y){{let aD=_52(new _q().$new(_4w($f(bn + ar)),_4i($f(bn + ar))),((az===0)?0.44999998807907104:0.30000001192092896));
if((((_53(aa,aD).magnitude>ay)&&m($f(B.x + $f(aD.x*0.5)),$f(B.z + $f(aD.y*0.5))))&&m($f(B.x + aD.x),$f(B.z + aD.y)))){return aD;
}}
}
}}
return null;
}
}
function _14(B,bp,bq,bm){{let aj=new _q().$new($f(bm.x - B.x),$f(bm.z - B.z));
let bo=aj.magnitude;
if(((((bo>2.3499999046325684)||(_4c($f(bm.y - B.y))>1.600000023841858))||(_50(aj,bp)<=0))||(_4c($f($f(aj.x*bp.y)- $f(aj.y*bp.x)))>=0.8999999761581421))){return 1;
}return _4h($f($f($f(bo - 1.2000000476837158)- $f(bq*0.029999999329447746))/ 0.5499999523162842));
}
}
function _15(w){{return(w<2);
}
}
function _16(x,z){{return((_4c(x)<0.10000000149011612)?0:((z>32)?(-x):x));
}
}
function _17(R,y,br,B){{let bq=(br?R.upLaden:R.up);
if((y<0)){(bq=$f(bq*R.downTimesAsFast));
}return((R.pullsAtEachRung<=0)?bq:$f(bq*$f(1 - $f(R.pullsAtEachRung*_4i($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _18(bz,aU,bx,bt){let $2,$3,$4;{const bs=()=>{let $1;{return $f(aU.syllable*$f(1 + $f(aU.spread*$f($f(2*bt(($1=bu,(bu=($1 + 1|0)),$1)))- 1))));
}
};
let bv=[];
let g=aU.before;
let bu=0;
{let az=0;
for(;(az<$i(aU.lead));(az=(az + 1|0))){let bw=bs();
bv.push(($2=new _a(),($2.at=g),($2.seconds=bw),($2.pitch=bx),($2.loud=$f(aU.loud*0.5)),$2));
(g=$f(g + bw));
}
}
if((aU.lead>0)){(g=$f(g + aU.leadGap));
}let by=_1b(bz);
let bA=0;
{let bB=0;
for(;(bB<by.length);(bB=(bB + 1|0))){let bC,bD;($3=$at(by,bB),(bC=$3[0]),(bD=$3[1]));
let bE=0;
for(let D of bC){{(bE=(bE + _1d(D)|0));
}}
let B=0;
{let bF=0;
for(;(bF<bC.length);(bF=(bF + 1|0))){let bG=_1d($at(bC,bF));
let bH=_1c($at(bC,bF));
let bI=((bG===1)&&_19($at(bC,bF)));
{let az=0;
for(;(az<bG);(az=(az + 1|0)),(B=(B + 1|0))){let bw=bs();
let bJ=((aU.stress==="first")?(az===0):((aU.stress==="last")?(az===(bG - 1|0)):false));
let bK=((bE - 1|0)- B|0);
let z=bx;
if((bD&&(bK<2))){(z=$f(z + $f($f(aU.question*$f((2 - bK|0)))/ 2)));
}else{if((!bD&&(bK<3))){(z=$f(z + $f($f(aU.fall*$f((3 - bK|0)))/ 3)));
}}let bL=$f($f(aU.loud*((bJ||(aU.stress==="even"))?1:0.75))*((Math.imul(B,2)>=bE)?aU.second:1));
bv.push(($4=new _a(),($4.at=g),($4.seconds=bw),($4.pitch=z),($4.loud=bL),($4.stressed=bJ),($4.small=bI),($4.ends=(bK===0)),($4.word=bA),($4.sentence=bB),($4.onset=$at(bH,az)[0]),($4.vowel=$at(bH,az)[1]),$4));
(g=$f(g + bw));
}
}
(bA=(bA + 1|0));
if((bF<(bC.length - 1|0))){(g=$f(g + aU.wordGap));
if(_3s($at(bC,bF))){(g=$f(g + aU.afterNumber));
}}
}
}
if((bB<(by.length - 1|0))){(g=$f(g + aU.sentenceGap));
}}
}
return bv;
}
}
function _19(bM){{return Murmur_smallWords.has($trim($lower(bM),[46,44,63,33,59,58,39]));
}
}
function _1a(bv){{return((bv.length===0)?0:$at(bv,(bv.length - 1|0)).End);
}
}
function _1b(bN){{let ax=[];
let bz=[];
for(let bO of bN.split($char(32))){{if((bO.length===0)){continue;
}if((_1d(bO)>0)){bz.push(bO);
}let bP=$code(bO,(bO.length - 1|0));
if((((bP===46)||(bP===63))||(bP===33))){if((bz.length>0)){ax.push([bz,(bP===63)]);
}(bz=[]);
}
}
}
if((bz.length>0)){ax.push([bz,false]);
}return ax;
}
}
function _1c(bM){{let ax=[];
for(let bQ of $lower(bM).split($char(45))){{let aK=_1d(bQ);
let aa=ax.length;
let bR=32;
let e=32;
for(let bS of $chars(bQ)){{if(!$letter(bS)){continue;
}if(("aeiouy".indexOf($char(bS))<0)){(bR=bS);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ax.length - aa|0)<aK)){ax.push([bR,bS]);
}(bR=32);
}
}(e=bS);
}
}
{while((((ax.length - aa|0)<aK))){ax.push([bR,101]);
}}
}
}
return ax;
}
}
function _1d(bM){{let bu=0;
for(let bQ of $lower(bM).split($char(45))){{let bT=0;
let bU=0;
let bV=false;
for(let bS of $chars(bQ)){{if(!$letter(bS)){continue;
}(bU=(bU + 1|0));
let au=("aeiouy".indexOf($char(bS))>=0);
if((au&&!bV)){(bT=(bT + 1|0));
}(bV=au);
}
}
if((bU===0)){continue;
}let bW=$text($chars(bQ).filter((v)=>$letter(v)));
if((((bT>1)&&bW.endsWith("e"))&&!bW.endsWith("le"))){(bT=(bT - 1|0));
}(bu=(bu + Math.max(1,bT)|0));
}
}
return bu;
}
}
function _1e(bX){{let R=new _7();
if(!bX){return R;
}let O=new _0();
(R.up=O.ladderUp);
(R.upLaden=O.ladderUpLaden);
(R.downTimesAsFast=O.ladderDownTimesAsFast);
(R.pullsAtEachRung=O.ladderPullsAtEachRung);
return R;
}
}
function _1f(aF,bY){{return $f($f(4*aF)/ bY);
}
}
function _1g(bX){{let bu=new _1();
if(!bX){return bu;
}let O=new _0();
(bu.walkPace=O.walkPace);
(bu.runTimesAsFast=O.runTimesAsFast);
(bu.startsIn=O.startsIn);
(bu.stopsIn=O.stopsIn);
(bu.turnsRoundIn=O.turnsRoundIn);
(bu.jumpSpeed=_1f(O.jumpHigh,O.jumpHangs));
(bu.fallsBy=_1h(O.jumpHigh,O.jumpHangs));
(bu.jumpLateBy=O.jumpLateBy);
(bu.jumpEarlyBy=O.jumpEarlyBy);
(bu.steersInAir=O.steersInAir);
(bu.keepsToGround=O.keepsToGround);
(bu.stepUp=O.stepUp);
(bu.slidesByStepsAt=O.slidesByStepsAt);
(bu.stepsEaseIn=O.stepsEaseIn);
(bu.hoistsUp=O.hoistsUp);
(bu.ropeLadderPace=O.ropeLadderPace);
(bu.swimPace=O.swimPace);
(bu.swimHardTimesAsFast=O.swimHardTimesAsFast);
(bu.floatsUpBy=O.floatsUpBy);
(bu.headAboveWater=O.headAboveWater);
(bu.haulsOutAfter=O.haulsOutAfter);
(bu.diveOut=O.diveOut);
(bu.diveUp=O.diveUp);
(bu.waterStops=O.waterStops);
(bu.divesLookingDown=O.divesLookingDown);
(bu.diveKeepsLook=O.diveKeepsLook);
(bu.haulsOntoRaftIn=O.haulsOntoRaftIn);
(bu.haulsOntoHullIn=O.haulsOntoHullIn);
(bu.posesIn=O.posesIn);
(bu.liesBackIn=O.liesBackIn);
(bu.headBobs=O.headBobs);
(bu.headBobsRound=O.headBobsRound);
(bu.stepLong=O.stepLong);
(bu.stepLongerByPace=O.stepLongerByPace);
(bu.landingDips=O.landingDips);
(bu.waterEasesIn=O.waterEasesIn);
return bu;
}
}
function _1h(aF,bY){{return $f($f(8*aF)/ $f(bY*bY));
}
}
function _1i(aA,ba,bZ,ca){{(aA.feet.z=_3b(aA.feet.z,bZ));
(aA.feet.x=_10(aA.feet.x,ba));
(aA.feet.y=ca);
}
}
function _1j(bu,aA,cc,ba,bZ,bh,q){{let cb=_2x(cc);
let cd=cb.magnitude;
let ce=_1k(bu,bh);
if((cd<=ce)){return 0;
}(aA.feet=$copy(_3j($copy(aA.feet),cb,cd,ce,bu.slidesBy,bu.slidesAtMost,q)));
return(_3k($copy(aA.feet),ba,bZ,cd,ce,bh,bu.tippedOffFrom)?2:1);
}
}
function _1k(bu,bh){{return _11(bh,bu.slipsOnRaft,bu.slipsInHull);
}
}
function _1l(bu,aA,ch,cf,br,cg,q){{let bq=$f($f(bu.deckPace*_2i(bu,cf,br))*cg);
if((((bu.startsIn<=0)&&(bu.stopsIn<=0))&&(bu.turnsRoundIn<=0))){return _3o(aA.yaw,ch,$f(bq*q));
}(aA.pace=_2h(bu,aA.pace,_3o(aA.yaw,ch,bq),q));
return _5f(aA.pace,q);
}
}
function _1m(bu,aA,ci,cj){{(aA.diving=true);
(aA.diveWet=false);
(aA.rise=0);
(aA.diveLook=aA.pitch);
(aA.diveSpeed=$copy(_3e(ci,cj,bu.diveOut,bu.diveUp)));
}
}
function _1n(ck){{{let bb=1;
for(;(bb<=3.009999990463257);(bb=$f(bb + 0.5))){if((ck(bb)<1.5)){return false;
}}}
return true;
}
}
function _1o(bu,aA,cm,q){{let cl=false;
if(!aA.diveWet){(aA.diveSpeed=_5g(aA.diveSpeed,_5f(_5d(),$f(bu.fallsBy*q))));
(cl=(aA.diveWet=($f(aA.at.y + bu.eyesHigh)<=cm)));
}
else{(aA.diveSpeed=_5f(aA.diveSpeed,_4k($f((-q)*bu.waterStops))));
}(aA.at=_5g(aA.at,_5f($copy(aA.diveSpeed),q)));
return cl;
}
}
function _1p(bu,aA,cm,cn,q){{if(((!aA.diveWet&&(cn>cm))&&(aA.at.y<=cn))){(aA.diving=(aA.swimming=(aA.inAir=false)));
(aA.at.y=cn);
(aA.rise=0);
(aA.fly=_5k());
return 1;
}
if((aA.at.y<$f($f($f(cn + 0.20000000298023224)- bu.eyesHigh)+ 0.8999999761581421))){(aA.at.y=$f($f(cn + 1.100000023841858)- bu.eyesHigh));
(aA.diveSpeed.y=_4p(aA.diveSpeed.y,0));
}
let co=$f(_4d((-aA.diveSpeed.y),new _q().$new(aA.diveSpeed.x,aA.diveSpeed.z).magnitude)*57.295780181884766);
(aA.pitch=_4s(aA.pitch,_4f(co,_1q(bu,aA),80),$f(160*q)));
(aA.swimming=true);
(aA.floatAt=cm);
(aA.under=_4p(0,$f($f(cm + bu.headAboveWater)- $f(aA.at.y + bu.eyesHigh))));
if((!aA.diveWet||(aA.diveSpeed.magnitude>=0.8999999761581421))){return 0;
}(aA.diving=false);
return 2;
}
}
function _1q(bu,aA){{return(((bu.diveKeepsLook<=0)||aA.diveWet)?(-30):_4o((-30),_4f(aA.diveLook,(-30),80),bu.diveKeepsLook));
}
}
function _1r(bu,z,y){{return(((bu.divesLookingDown>0)&&y)&&(z>=bu.divesLookingDown));
}
}
function _1s(bu,aA){{(aA.bodyYaw=aA.yaw);
_1w(bu,aA);
(aA.pose=3);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _1t(aA,ci,i){ci=$copy(ci);{(ci.y=0);
(aA.stagger=_5g(aA.stagger,ci));
(aA.staggeredAt=i);
}
}
function _1u(aA,i,q){{if(_33(i,aA.staggeredAt)){(aA.stagger=_5k());
}let aD=aA.stagger;
(aA.stagger=_2l(aA.stagger,q));
return aD;
}
}
function _1v(bu,aA,cs,ct,bh,cm,cr,cp,bf,x,q){{if((!cp&&!bf)){(aA.haul=0);
return 1;
}
let cq=((cp&&bf)&&(x>0.30000001192092896));
(aA.haul=_2v(aA.haul,cq,q,_2u(bh,bu.haulsOntoRaftIn,bu.haulsOntoHullIn,cr)));
if((aA.haul>=1)){(aA.haul=0);
return 2;
}
(aA.at=$copy(_2y(cs,_30(cs,ct),cm,bu.headAboveWater,bu.eyesHigh,aA.haul)));
(aA.swimming=true);
(aA.under=0);
(aA.floatAt=cm);
(aA.moving=_2z(aA.moving,(cq?1:0),q));
return 0;
}
}
function _1w(bu,aA){{let aj=_4r(aA.pitch,(-40));
if((bu.liesBackIn>0)){(aA.tilts=$f(aj - aA.pitch));
}else{(aA.pitch=aj);
}}
}
function _1x(aA,cu){{(aA.yaw=$f(aA.yaw + cu.x));
if(((aA.pose===3)||aA.onEdge)){(aA.yaw=_2q(aA.yaw,aA.bodyYaw));
}else{(aA.bodyYaw=aA.yaw);
}(aA.pitch=_31(aA.pitch,cu.y,(aA.pose===3)));
}
}
function _1y(bu,aA,ai,cw,cx,q){{let cv=$f(1 - _4k($f((-q)/ bu.posesIn)));
(aA.restLowered=$f(ai - _2p(aA.pose,cw,ai)));
(aA.lowered=_4o(aA.lowered,$f(aA.restLowered + cx),cv));
(aA.backBy=_4o(aA.backBy,_2m(aA.pose),cv));
if(((aA.tilts===0)||(bu.liesBackIn<=0))){return;
}let aD=((_4c(aA.tilts)<0.05000000074505806)?aA.tilts:$f(aA.tilts*$f(1 - _4k($f((-q)/ bu.liesBackIn)))));
(aA.pitch=$f(aA.pitch + aD));
(aA.tilts=$f(aA.tilts - aD));
}
}
function _1z(bu,aA,v){{if((!v||(aA.pose===0))){return v;
}let cy=_2t(aA.pose);
_21(bu,aA);
return !cy;
}
}
function _20(bu,aA,cA,j,k,l,m,n,cB,cz){{let o=((aA.pose===3)||((j&&(aA.pose===2))&&cz()));
let aT=cA.Next(aA.pose,j,k,l,m,n,o);
if((aT===aA.pose)){return false;
}if(((aT===2)&&!_2t(aA.pose))){(aA.bodyYaw=aA.yaw);
(aA.onEdge=cB());
}
if((aT===3)){_1w(bu,aA);
}if(_2t(aT)){(aA.pose=aT);
}else{_21(bu,aA);
}(aA.pose=aT);
return true;
}
}
function _21(bu,aA){{if(((bu.liesBackIn>0)&&(aA.pose===3))){(aA.tilts=_4p(0,$f((-5)- aA.pitch)));
}(aA.pose=0);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _22(bu,aA,cC,cD,cE,cF){{(aA.bodyYaw=(aA.yaw=cC));
(aA.pose=cD);
(aA.onEdge=cE);
(aA.restingAt=cF);
if((cD===3)){_1w(bu,aA);
}}
}
function _23(aA,cm,q){{(aA.floatAt=cm);
(aA.under=0);
(aA.breath=_4h($f(aA.breath + $f(q / 3))));
}
}
function _24(bu,aA,cG,q){{if((bu.waterEasesIn>0)){if(cG){(aA.eyesOff=$f(aA.eyesOff + $f(aA.eyeWas - aA.at.y)));
}(aA.eyesOff=$f(aA.eyesOff*_4k($f((-q)/ bu.waterEasesIn))));
}
(aA.eyeWas=aA.at.y);
}
}
function _25(bu,aA,cm,cn,cJ,q){{let cH=aA.swimming;
let cI=_3a(aA.at.y,cn,cm,bu.headAboveWater,bu.eyesHigh);
(aA.settledWater=_3i(cJ,aA.settledWater,cm,q,bu.waterSettlesIn));
(aA.swimming=(_3d($f(cm - cn),$f(aA.settledWater - cn),cH,bu.eyesHigh,bu.swimsFromDeep,bu.swimMargin)&&(cH||!cI)));
let cK=((aA.swimming&&!cH)&&aA.inAir);
if(cK){(aA.under=_37(aA.rise));
(aA.floatAt=cm);
}
if(aA.swimming){(aA.inAir=false);
}return((aA.swimming===cH)?0:(cK?2:(cH?3:1)));
}
}
function _26(aA,cL){{if((cL<0.4000000059604645)){(aA.under=$f(aA.under + _32(cL)));
}}
}
function _27(bu,aA,H,z,x,q){{(aA.breath=_3c(aA.breath,aA.under,q,bu.breathLasts));
if((aA.under>0)){(aA.at=_5h(aA.at,_2w(H,z,x)));
}(aA.at.y=_36(aA.floatAt,bu.headAboveWater,aA.under,bu.eyesHigh));
(aA.stroke=$f(aA.stroke + _3l(aA.under,aA.moving,q)));
}
}
function _28(bu,aA,z,x,cm,cN,cM,cO,q){{(aA.floatAt=_3g(aA.floatAt,cm,q,bu.swimCalm,bu.headAboveWater));
let cc=_3m(z,x,bu.swimPace,aA.under,aA.breath,cM,bu.floatsUpBy,bu.swimsDownAgainst);
let E=_3n(bu.divesDeepest,cN);
(aA.under=_4f($f(aA.under + $f(cc*q)),0,E));
if((cO>=0)){(aA.under=_4f(cO,0,E));
(aA.breath=1);
}
return $f($f(aA.floatAt + bu.headAboveWater)- aA.under);
}
}
function _29(bu,aA){{if((bu.stepLong>0)){return $f($f($f(bu.headBobs*aA.moving)*0.5)*$f(1 - _4i($f(6.2831854820251465*aA.footfall))));
}let cP=$f(aA.stroke*2.5999999046325684);
let cQ=$f(bu.headBobs*_4c(_4w(cP)));
return((bu.headBobsRound<=0)?cQ:_4o(cQ,$f($f($f(bu.headBobs*aA.moving)*0.5)*$f(1 - _4i($f(2*cP)))),bu.headBobsRound));
}
}
function _2a(bu,aA){{return((bu.landingDips>0)?$f(_29(bu,aA)+ _4f(aA.dip,(-0.3499999940395355),0.10000000149011612)):_29(bu,aA));
}
}
function _2b(bu,aA,cn,v,cN,q){{let cR=((aA.at.y<=$f(cn + 0.029999999329447746))||((!aA.inAir&&(aA.rise<=0))&&(aA.at.y<=$f(cn + bu.keepsToGround))));
let ae=_2f(bu,aA,cR,v,cN,q);
if(ae){(aA.rise=bu.jumpSpeed);
}else{if(((cR&&(bu.keepsToGround>0))&&(aA.at.y>cn))){(aA.at.y=cn);
}}if((!cR||(aA.rise>0))){(aA.rise=_3f(aA.rise,q,bu.fallsBy,bu.fallsAtMost));
(aA.at.y=$f(aA.at.y + $f(aA.rise*q)));
}
if((aA.at.y<=cn)){if(aA.inAir){_2e(bu,aA,(-aA.rise));
}(aA.at.y=cn);
(aA.rise=0);
}
(aA.inAir=(aA.at.y>$f(cn + 0.029999999329447746)));
(aA.jumpTop=_4p(aA.jumpTop,aA.at.y));
return ae;
}
}
function _2c(bu,aA,q){{if((bu.landingDips>0)){_12($lends(aA,'dip',true),$lends(aA,'dipSpeed',true),q);
}}
}
function _2d(bu,aA,H,aT,cn,cT,cS,ch,q){{if((!cS&&_34(aA.swimming,aA.inAir,cn,cT,H,aA.at.y,bu.scrambleUp))){(aA.at=$copy(aT));
}else{(cT=cn);
}_2g(bu,aA,H,ch,q);
return cT;
}
}
function _2e(bu,aA,cU){{(aA.dipSpeed=$f(aA.dipSpeed - $f(_4f(cU,0,9)*bu.landingDips)));
}
}
function _2f(bu,aA,cR,bD,cN,q){{(aA.askedJump=(bD?0:$f(aA.askedJump + q)));
(aA.offGround=(cR?0:$f(aA.offGround + q)));
if(cR){(aA.leapt=false);
}let cV=(cR||(((bu.jumpLateBy>0)&&!aA.leapt)&&(aA.offGround<=bu.jumpLateBy)));
let cW=(bD||((bu.jumpEarlyBy>0)&&(aA.askedJump<=bu.jumpEarlyBy)));
if(((!cV||!cW)||(cN>=0.5))){return false;
}(aA.leapt=true);
(aA.askedJump=1000);
(aA.jumpedFrom=$copy(aA.at));
(aA.jumpTop=aA.at.y);
return true;
}
}
function _2g(bu,aA,H,ch,q){{if((((bu.stepLong>0)&&(q>0))&&!aA.inAir)){(aA.footfall=_4u($f(aA.footfall + $f(H.magnitude / $f(bu.stepLong + $f($f(bu.stepLongerByPace*H.magnitude)/ q)))),1));
}(aA.stroke=_35(aA.stroke,H,aA.swimming));
(aA.moving=_3h(aA.moving,ch,q));
}
}
function _2h(bu,bq,ah,q){{let i=bq.magnitude;
let cX=ah.magnitude;
let cY=((cX<$f(i*0.5))?bu.stopsIn:((i<0.009999999776482582)?bu.startsIn:_4o(bu.startsIn,bu.turnsRoundIn,$f($f(1 - $f(_58(bq,ah)/ _4p($f(i*cX),9.999999974752427E-07)))*0.5))));
if((cY<=0)){return ah;
}return _5b(bq,ah,$f($f($f(bu.walkPace*bu.runTimesAsFast)/ cY)*q));
}
}
function _2i(bu,cf,br){{return(cf?$f(bu.runTimesAsFast*(br?bu.runLadenShare:1)):1);
}
}
function _2j(bu,aA,da,q){{let cZ=_39(aA.swimming,da.hauls,bu.swimPace,da.strokesHard,bu.swimHardTimesAsFast,da.wearySlows,da.weary,bu.walkPace,_2i(bu,da.runs,da.laden),da.going,da.crouches,bu.wadePace,da.depth);
let ah=_5f(da.heading,cZ);
if(!aA.inAir){(aA.pace=_2h(bu,aA.pace,ah,q));
(aA.fly=_5g(aA.pace,da.pushed));
}
else{if(((bu.steersInAir>0)&&(da.heading.sqrMagnitude>0.009999999776482582))){(aA.fly=_5b(aA.fly,ah,$f(bu.steersInAir*q)));
}(aA.pace=aA.fly);
}
return _5f(aA.fly,q);
}
}
function _2k(S){{(S=_4h(S));
return $f($f(S*S)*$f(3 - $f(2*S)));
}
}
function _2l(db,q){{let cp=_5f(db,_4k($f((-q)/ 0.30000001192092896)));
return((cp.sqrMagnitude<9.999999974752427E-07)?_5k():cp);
}
}
function _2m(R){{return((R===3)?0.36000001430511475:0);
}
}
function _2n(dc,b){{return(_4c($f(b - dc))<0.3499999940395355);
}
}
function _2o(de,dd,dc){{(dc.v=0);
{let bb=0.05000000074505806;
for(;(bb<=0.8001000285148621);(bb=$f(bb + 0.05000000074505806))){let aG=dd(bb);
if(($f(de - aG)>0.4000000059604645)){(dc.v=$f(bb - 0.11999999731779099));
return true;
}
if((_4c($f(aG - de))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _2p(R,cw,ai){let $1;{return($1=R,$1===1?(cw?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ai:$throw('SwitchExpressionException'));
}
}
function _2q(dg,df){{return $f(df + _4f(_4j(df,dg),(-120),120));
}
}
function _2r(i,j,k,l,m,n,o){{if(!m){return 0;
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
function _2s(R){{return((R===1)?0.5:1);
}
}
function _2t(R){{return(R>=2);
}
}
function _2u(bh,dh,di,cr){{return $f((bh?dh:di)*$f(1 + $f(0.25*cr)));
}
}
function _2v(dj,cq,q,dk){{return(cq?$f(dj + $f(q / dk)):_4p(0,$f(dj - $f(q*0.6000000238418579))));
}
}
function _2w(H,z,dl){{return _5f(_5f(H,$f(1 - _4i($f(z*0.01745329238474369)))),_4h(dl));
}
}
function _2x(au){{return new _r().$new_Single_Single_Single(au.x,0,au.z);
}
}
function _2y(cs,cj,cm,dm,dn,dj){{let bd=$f(_4p($f(cm + dm),$f(cs.y - 0.25))+ $f(dj*0.75));
return _5g(new _r().$new_Single_Single_Single(cs.x,$f(bd - dn),cs.z),_5f(cj,_4o(0.4000000059604645,0.10000000149011612,dj)));
}
}
function _2z(do_,dp,q){{return _4o(do_,dp,$f(1 - _4k($f((-q)/ 0.25))));
}
}
function _30(cs,ct){{let cj=$copy(_5h(cs,ct));
(cj.y=0);
return((cj.sqrMagnitude>9.999999747378752E-05)?cj.normalized:_5e());
}
}
function _31(z,dq,dr){{return _4f($f(z - dq),(-80),(dr?40:85));
}
}
function _32(ds){{return $f(0.4000000059604645 - ds);
}
}
function _33(i,dt){{return((i - dt)>1.5);
}
}
function _34(du,ad,cn,cT,H,as_,dv){{return((du||($f(cT - cn)<_4p($f(H.magnitude*1.5),0.019999999552965164)))||((as_>=$f(cT - dv))&&ad));
}
}
function _35(dw,H,du){{return $f(dw + $f(H.magnitude*(du?0.8999999761581421:0.75)));
}
}
function _36(dx,dm,dy,dn){{return $f($f($f(dx + dm)- dy)- dn);
}
}
function _37(ac){{return _4f($f((-ac)*0.11999999731779099),0,1);
}
}
function _38(dz,dw){{return $f($f(0.03500000014901161*_4w($f(dw*2.200000047683716)))*(dz?0.30000001192092896:1));
}
}
function _39(du,dA,dB,dC,dD,dE,dF,dG,dH,co,bq,dI,cN){{return $f(dA*(du?$f($f(dB*(dC?dD:1))*$f(1 - $f(dE*dF))):_4o($f($f($f(dG*dH)*co)*bq),dI,_4n(0.15000000596046448,1.100000023841858,cN))));
}
}
function _3a(as_,cn,cm,dm,dn){{return(as_>_4p($f(cn + 0.029999999329447746),$f($f(cm + dm)- dn)));
}
}
function _3b(T,bZ){{return _4f(T,$f((-bZ)*0.41999998688697815),$f(bZ*0.41999998688697815));
}
}
function _3c(dJ,dy,q,dK){{return _4h($f(dJ +((dy>0.05000000074505806)?$f((-q)/ dK):$f(q / 3))));
}
}
function _3d(cN,dM,du,dn,dN,dL){{if((cN>$f(dn + dL))){return true;
}return(dM>$f(dN +(du?(-dL):dL)));
}
}
function _3e(ci,cj,dO,dP){{return _5g(_5g(new _r().$new_Single_Single_Single(ci.x,0,ci.z),_5f(cj.normalized,dO)),_5f(_5j(),dP));
}
}
function _3f(ac,q,aD,E){{return _4p($f(ac - $f(aD*q)),(-E));
}
}
function _3g(dx,cm,q,dQ,dm){{(dx=_4o(dx,cm,$f(1 - _4k($f((-q)/ _4o(0.10000000149011612,1.100000023841858,dQ))))));
return _4p(dx,$f($f(cm - dm)+ 0.05000000074505806));
}
}
function _3h(do_,ch,q){{return _4o(do_,_4h(ch.magnitude),$f(1 - _4k($f((-q)/ 0.25))));
}
}
function _3i(cJ,dR,cm,q,dS){{return(cJ?cm:_4o(dR,cm,$f(1 - _4k($f((-q)/ dS)))));
}
}
function _3j(dT,cb,cd,ce,aD,E,q){{return _5g(dT,_5f(_5i(cb,cd),$f(_4r($f($f(cd - ce)*aD),E)*q)));
}
}
function _3k(dT,ba,bZ,cd,ce,bh,dU){{let f=((_4c(dT.x)>ba)||(_4c(dT.z)>$f(bZ*0.41999998688697815)));
return(f&&(cd>_4p($f(ce +(bh?0:0.14000000059604645)),dU)));
}
}
function _3l(dy,do_,q){{return $f($f(((dy>0)?0.5:0.3499999940395355)*$f(1 - do_))*q);
}
}
function _3m(z,x,dB,dy,dJ,cM,dW,dV){{let cc=$f($f(_4w($f(z*0.01745329238474369))*x)*dB);
if(((dy<=0)&&(z<25))){(cc=0);
}if((dJ<=0)){(cc=(-1.600000023841858));
}else{if((dy>0)){(cc=$f(cc -((cc>0)?dV:dW)));
}}if(cM){(cc=1.2000000476837158);
}return cc;
}
}
function _3n(dX,cN){{return _4r(dX,_4p(0,$f(cN - 0.699999988079071)));
}
}
function _3o(dg,ch,cZ){{return _5f(_4z(_4y(0,dg,0),new _r().$new_Single_Single_Single(ch.x,0,ch.y)),cZ);
}
}
function _3p(B,H,dY,ea,ed,L){{let aa=new _q().$new($f(B.x - dY.x),$f(B.z - dY.z));
let aD=new _q().$new(H.x,H.z);
let cH=aa.magnitude;
let dZ=aD.sqrMagnitude;
if((((ea<=0)||(dZ<1.000000013351432E-10))||(_50(aa,aD)>=0))){return H;
}let eb=_4h($f((-_50(aa,aD))/ dZ));
let ay=_53(aa,_52(aD,eb)).magnitude;
let ec=_4r(ea,$f(cH + ed));
if((ay>=$f(ec - 9.999999747378752E-06))){return H;
}(L.met=true);
let bn=((cH>9.999999747378752E-05)?_56(aa,cH):_54(aD.normalized));
let ee=new _q().$new(bn.y,(-bn.x));
let bq=aD.magnitude;
let ef=_50(aD,ee);
if(((L.side===0)||(!L.turned&&(_4c(ef)>$f(0.30000001192092896*bq))))){(L.side=((ef<0)?(-1):1));
}if(($f(ef*$f(L.side))<$f(0.800000011920929*bq))){(ef=$f($f(0.800000011920929*bq)*$f(L.side)));
}let aj=_53(aa,_52(ee,ef));
if((aj.magnitude<ec)){(aj=_52(aj.normalized,ec));
}let eg=_55(aj,aa);
let E=_4p(bq,((cH<ea)?ed:0));
if((eg.magnitude>E)){(eg=_52(eg.normalized,E));
}return new _r().$new_Single_Single_Single(eg.x,H.y,eg.y);
}
}
function _3q(eh){{return $f(0.46000000834465027*_4h($f(2 - eh)));
}
}
function _3r(ai,eh){{let ei=_4x(_4p(0,$f(0.5625 - $f(ai*ai))));
let ej=$f(0.5600000023841858*_4r(1,$f(ei / 0.75)));
return((eh<=1)?_4o($f($f(ei + 0.11999999731779099)+ 0.03999999910593033),ej,eh):$f(ej*_4p(0,$f(2 - eh))));
}
}
function _3s(bM){{let D=$lower($trim(bM,[46,44,63,33,59,58]));
for(let bQ of D.split($char(45))){{if(((bQ.length>0)&&((((_5z.indexOf(bQ)>0)||(_60.indexOf(bQ)>1))||(bQ==="hundred"))||(bQ==="thousand")))){return true;
}}}
return false;
}
}
function _3t(ek,el){let $1;{let ag=(-1);
let dy=0;
{let G=0;
for(;(G<ek.canopies.length);(G=(G + 1|0))){let bS=$at(ek.canopies,G);
if(($at(bS,1)<($at(el,1)+ 1))){continue;
}let cv=_3u(((1.25 -(_41(($at(bS,0)- $at(el,0)),($at(bS,2)- $at(el,2)))/ $at(bS,3)))/ 0.65));
if((cv>dy)){($1=[G,cv],(ag=$1[0]),(dy=$1[1]));
}}
}
return [ag,dy];
}
}
function _3u(au){{return Math.max(0,Math.min(1,au));
}
}
function _3v(L,ar,aq,em,en){let $1;{let R=L.Inside(ar);
let Q=L.Inside(aq);
($1=[0,1],(em.v=$1[0]),(en.v=$1[1]));
{let G=0;
for(;(G<3);(G=(G + 1|0))){let eo=((G===1)?(-0.3):(-$at(L.size,G)));
let ep=$at(L.size,G);
let bb=($at(Q,G)- $at(R,G));
if((Math.abs(bb)<1E-06)){if((($at(R,G)<eo)||($at(R,G)>ep))){return false;
}continue;
}
let aA=((eo - $at(R,G))/ bb);
let g=((ep - $at(R,G))/ bb);
(em.v=Math.max(em.v,Math.min(aA,g)));
(en.v=Math.min(en.v,Math.max(aA,g)));
}
}
return(em.v<en.v);
}
}
function _3w(eq){{return(16000*Math.pow(0.02812499925494194,eq));
}
}
function _3x(L,R){{let ag=9;
for(let bb of L.doors){{(ag=Math.min(ag,_40(bb,R)));
}}
return ag;
}
}
function _3y(ek,el,B){let $1,$2,$3;{let er=0;
for(let L of ek.rooms){{let em,en;if(!($3=_3v(L,el,B,($1={v:null}),($2={v:null})),(em=$1.v),(en=$2.v),$3)){continue;
}for(let g of [em,en]){{if(((g<=0)||(g>=1))){continue;
}let es=_3x(L,[($at(el,0)+(($at(B,0)- $at(el,0))*g)),($at(el,1)+(($at(B,1)- $at(el,1))*g)),($at(el,2)+(($at(B,2)- $at(el,2))*g))]);
if(L.Holds(el)){(es=Math.min(es,_3x(L,el)));
}(er=(er +(0.35 +(0.65*_3u(((es - 0.8)/ 2.6))))));
}
}
if(((er*0.75)>=1)){return 1;
}}
}
return(er*0.75);
}
}
function _3z(aN,bo,bb,cd){{if((bb>=bo)){return 0;
}let cE=_3u(((bb -(bo*0.6))/(bo*0.4)));
return(((bb<=aN)?1:Math.pow((aN / bb),cd))*(1 -((cE*cE)*(3 -(2*cE)))));
}
}
function _40(ar,aq){{return Math.sqrt((((($at(ar,0)- $at(aq,0))*($at(ar,0)- $at(aq,0)))+(($at(ar,1)- $at(aq,1))*($at(ar,1)- $at(aq,1))))+(($at(ar,2)- $at(aq,2))*($at(ar,2)- $at(aq,2)))));
}
}
function _41(S,T){{return Math.sqrt(((S*S)+(T*T)));
}
}
function _42(eq){{return Math.pow(10,(((-12)*eq)/ 20));
}
}
function _43(ev,ek,el,i){let $7,$8,$9;{let et,dy;const eu=(G,ex,ey,cv)=>{let $1,$2,$3,$4,$5,$6;{let aA=$at(ev.sounds,G);
let ea=(aA.place==="round");
let ew=(ea||(aA.place==="canopy"));
let B=(ea?el:_47(ev,aA,ex,(ey??new _m()),el,et,ek));
if((B==null)){return;
}let bL=((((aA.level*cv)*((($1=ey)==null?null:$1.loud)??1))*(ew?(ea?1:dy):_3z(aA.near,aA.far,_40(B,el),aA.steep)))*(aA.wind?_4b(i.clock):1));
if((bL<0.004)){return;
}let eq=(ew?(ez?0.75:0):_3y(ek,el,B));
let eA=(((!ez&&(et>=0))&&!ew)&&(_41(($at(B,0)- $at($at(ek.canopies,et),0)),($at(B,2)- $at($at(ek.canopies,et),2)))<$at($at(ek.canopies,et),3)));
(bL=(bL*(_42(eq)*(eA?(1 +(0.25*dy)):1))));
if((bL<0.004)){return;
}let eB=(ew?0:(ez?0.12:(0.06 +((eA?0.3:0.1)*dy))));
ax.push(($2=new _n(),($2.sound=G),($2.spot=ex),($2.k=((($3=ey)==null?null:$3.k)??0n)),($2.stroke=(ey !=null)),($2.clip=aA.clip),($2.at=B),($2.loud=bL),($2.dull=eq),($2.wet=eB),($2.start=((($4=ey)==null?null:$4.start)??0)),($2.pitch=((($5=ey)==null?null:$5.pitch)??1)),($2.take=((($6=ey)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_3t(ek,el),(et=$7[0]),(dy=$7[1]));
let ez=$list(ek.rooms).some((v)=>((L)=>{{return L.Holds(el);
}
})(v));
let ax=[];
{let G=0;
for(;(G<ev.sounds.length);(G=(G + 1|0))){let aA=$at(ev.sounds,G);
if((aA.walks !=null)){continue;
}let eC=ev.clips.get(aA.clip);
if(!Number.isNaN(aA.when)){let ak;let eD=(($8=i.evening,($8 !=null&&((ak=$8),true)))?(ak - aA.when):(-Infinity));
if(((eD>(-0.25))&&(eD<$at($at(eC.takes,0),1)))){eu(G,0,($9=new _m(),($9.k=BigInt(i.jumps)),($9.start=(i.clock - eD)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let ex=0;
for(;(ex<aA.Spots);(ex=(ex + 1|0))){if(eC.Loops){eu(G,ex,null,(_48(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1)));
continue;
}
let eE=($most($list(eC.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let az of _49(ev,G,ex,(i.clock - eE),(i.clock + 0.25),i)){{if(((az.start +($at($at(eC.takes,az.take),1)/ az.pitch))>i.clock)){eu(G,ex,az,1);
}}}
}
}
}
}
return $list($list($then($order(ax,((au)=>{{return au.loud;
}
}),-1),((au)=>{{return au.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _44(eF,ar,aq,eG){{{let aG=(((((((Math.imul((eF>>>0),374761393)>>>0)^(Math.imul((ar>>>0),668265263)>>>0))>>>0)^(Math.imul((aq>>>0),1274126177)>>>0))>>>0)^(Math.imul((eG>>>0),1103515245)>>>0))>>>0);
(aG=(Math.imul(((aG ^(aG>>>15))>>>0),2246822519)>>>0));
(aG=(Math.imul(((aG ^(aG>>>13))>>>0),3266489917)>>>0));
return(((aG ^(aG>>>16))>>>0)/ 4294967296);
}
}
}
function _45(A,R){let $1;{let ag=$at(A,0);
let ay=Infinity;
{let G=1;
for(;(G<A.length);(G=(G + 1|0))){let ar=$at(A,(G - 1|0));
let aq=$at(A,G);
let S=($at(aq,0)- $at(ar,0));
let as_=($at(aq,1)- $at(ar,1));
let T=($at(aq,2)- $at(ar,2));
let eH=((S*S)+(T*T));
let g=_3u((((($at(R,0)- $at(ar,0))*S)+(($at(R,2)- $at(ar,2))*T))/((eH===0)?1:eH)));
let Q=[($at(ar,0)+(S*g)),($at(ar,1)+(as_*g)),($at(ar,2)+(T*g))];
let eI=_40(Q,R);
if((eI<ay)){($1=[Q,eI],(ag=$1[0]),(ay=$1[1]));
}}
}
return ag;
}
}
function _46(A,R){{return _40(_45(A,R),R);
}
}
function _47(ev,aA,ex,dw,el,et,ek){{if((aA.at !=null)){return $at(aA.at,ex);
}if((aA.line !=null)){return _45(aA.line,el);
}if((aA.paths !=null)){let ar=$at($at(aA.paths,ex),0);
let aq=$at($at(aA.paths,ex),1);
return [($at(ar,0)+(($at(aq,0)- $at(ar,0))*dw.along)),($at(ar,1)+(($at(aq,1)- $at(ar,1))*dw.along)),($at(ar,2)+(($at(aq,2)- $at(ar,2))*dw.along))];
}
if((et<0)){return null;
}let bS=$at(ek.canopies,et);
if((aA.place !=="rim")){return [($at(bS,0)+(($at(el,0)- $at(bS,0))*0.6)),$at(bS,1),($at(bS,2)+(($at(el,2)- $at(bS,2))*0.6))];
}let bp=(Math.atan2(($at(el,2)- $at(bS,2)),($at(el,0)- $at(bS,0)))+(2.4*(_4a(ev.seed,BigInt(et),dw.k,9)- 0.5)));
return [($at(bS,0)+(Math.cos(bp)*$at(bS,3))),($at(el,1)- 1.4),($at(bS,2)+(Math.sin(bp)*$at(bS,3)))];
}
}
function _48(eJ,eK){{if((eJ==null)){return 1;
}let aG=(((eK % 24)+ 24)% 24);
{let G=0;
for(;(G<eJ.length);(G=(G + 1|0))){let ar=$at(eJ,G);
let aq=$at(eJ,$rem((G + 1|0),eJ.length));
let eE=((($at(aq,0)- $at(ar,0))+ 24)% 24);
let ak=(((aG - $at(ar,0))+ 24)% 24);
if((eE===0)){(eE=24);
}if((ak<=eE)){return($at(ar,1)+((($at(aq,1)- $at(ar,1))*ak)/ eE));
}}
}
return 0;
}
}
function _49(ev,G,ex,aa,aj,i){let $1,$2;{let aA=$at(ev.sounds,G);
let eL=[];
let aS=BigInt((Math.imul(G,97)+ ex|0));
let eM=(($1=aA.paths)==null?null:$at($1,ex));
let bc=((eM !=null)?(_40($at(eM,0),$at(eM,1))/ aA.pace):((aA.bout !=null)?$at(aA.bout,0):0));
let ea=((bc>0)?(bc +((aA.rests>=0)?aA.rests:$at(aA.bout,1))):0);
let cv=((_48(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1))*(aA.stirred?i.stirred:1));
let ba=(ev.clips.get(aA.clip).takes.length>>1);
let eN=((aA.pitch !=null)?$at(aA.pitch,0):0.95);
let aF=((aA.pitch !=null)?$at(aA.pitch,1):1.06);
{let az=$l($dl(Math.floor((aa / aA.every)))- 1n);
for(;((Number(az)*aA.every)<=aj);(az=$l(az + 1n))){let eO=((Number(az)+(aA.loose*_4a(ev.seed,aS,az,1)))*aA.every);
if(((eO<aa)||(eO>aj))){continue;
}let dZ=0;
let eP=_4a(ev.seed,aS,az,2);
if((ea>0)){let eQ=(eO +(ea*_4a(ev.seed,aS,0n,3)));
let eR=$dl(Math.floor((eQ / ea)));
(dZ=((eQ -(Number(eR)*ea))/ bc));
if((dZ>1)){continue;
}if((_4a(ev.seed,aS,eR,4)<0.5)){(dZ=(1 - dZ));
}(eP=_4a(ev.seed,aS,eR,5));
}
if((eP>=cv)){continue;
}eL.push(($2=new _m(),($2.spot=ex),($2.k=az),($2.start=eO),($2.along=dZ),($2.take=((ba>0)?(Math.imul(Number(BigInt.asIntN(32,(az&1n))),ba)+ $i(Math.floor((_4a(ev.seed,aS,az,6)*ba)))|0):0)),($2.pitch=(eN +((aF - eN)*_4a(ev.seed,aS,az,7)))),($2.loud=(0.72 +(0.28*_4a(ev.seed,aS,az,8)))),$2));
}
}
return eL;
}
}
function _4a(eF,ar,aq,eG){{return _44(eF,Number(BigInt.asIntN(32,ar)),Number(BigInt.asIntN(32,aq)),eG);
}
}
function _4b(eS){{return((0.62 +(0.24*Math.sin(((eS*0.19)+(1.7*Math.sin((eS*0.037)))))))+(0.14*Math.sin(((eS*0.43)+ 2))));
}
}
function _4c(O){{return Math.abs(O);
}
}
function _4d(as_,S){{return $f(Math.atan2(as_,S));
}
}
function _4e(O){{return $f(Math.ceil(O));
}
}
function _4f(eT,eU,eV){{if((eT<eU)){(eT=eU);
}else{if((eT>eV)){(eT=eV);
}}return eT;
}
}
function _4g(eT,eU,eV){{if((eT<eU)){(eT=eU);
}else{if((eT>eV)){(eT=eV);
}}return eT;
}
}
function _4h(eT){{if((eT<0)){return 0;
}if((eT>1)){return 1;
}return eT;
}
}
function _4i(O){{return $f(Math.cos(O));
}
}
function _4j(eY,eX){{let eW=_4u($f(eX - eY),360);
if((eW>180)){(eW=$f(eW - 360));
}return eW;
}
}
function _4k(eZ){{return $f(Math.exp(eZ));
}
}
function _4l(O){{return $f(Math.floor(O));
}
}
function _4m(eT){{return((eT<=0.040449999272823334)?$f(eT / 12.920000076293945):_4t($f($f(eT + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _4n(ar,aq,eT){{return((ar !==aq)?_4h($f($f(eT - ar)/ $f(aq - ar))):0);
}
}
function _4o(ar,aq,g){{return $f(ar + $f($f(aq - ar)*_4h(g)));
}
}
function _4p(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _4q(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _4r(ar,aq){{return((ar<aq)?ar:aq);
}
}
function _4s(eY,eX,fa){{return((_4c($f(eX - eY))<=fa)?eX:$f(eY + $f(_4v($f(eX - eY))*fa)));
}
}
function _4t(O,R){{return $f(Math.pow(O,R));
}
}
function _4u(g,bZ){{return _4f($f(g - $f(_4l($f(g / bZ))*bZ)),0,bZ);
}
}
function _4v(O){{return((O>=0)?1:(-1));
}
}
function _4w(O){{return $f(Math.sin(O));
}
}
function _4x(O){{return $f(Math.sqrt(O));
}
}
function _4y(S,as_,T){{let fb=$f($f(S*0.01745329238474369)*0.5);
let fc=$f($f(as_*0.01745329238474369)*0.5);
let fd=$f($f(T*0.01745329238474369)*0.5);
let fe=_4w(fb);
let ff=_4i(fb);
let fg=_4w(fc);
let fh=_4i(fc);
let fi=_4w(fd);
let fj=_4i(fd);
return new _p().$new($f($f($f(fh*fe)*fj)+ $f($f(fg*ff)*fi)),$f($f($f(fg*ff)*fj)- $f($f(fh*fe)*fi)),$f($f($f(fh*ff)*fi)- $f($f(fg*fe)*fj)),$f($f($f(fh*ff)*fj)+ $f($f(fg*fe)*fi)));
}
}
function _4z(fk,fu){{let S=$f(fk.x*2);
let as_=$f(fk.y*2);
let T=$f(fk.z*2);
let fl=$f(fk.x*S);
let fm=$f(fk.y*as_);
let fn=$f(fk.z*T);
let fo=$f(fk.x*as_);
let fp=$f(fk.x*T);
let fq=$f(fk.y*T);
let fr=$f(fk.w*S);
let fs=$f(fk.w*as_);
let ft=$f(fk.w*T);
return new _r().$new_Single_Single_Single($f($f($f($f(1 - $f(fm + fn))*fu.x)+ $f($f(fo - ft)*fu.y))+ $f($f(fp + fs)*fu.z)),$f($f($f($f(fo + ft)*fu.x)+ $f($f(1 - $f(fl + fn))*fu.y))+ $f($f(fq - fr)*fu.z)),$f($f($f($f(fp - fs)*fu.x)+ $f($f(fq + fr)*fu.y))+ $f($f(1 - $f(fl + fm))*fu.z)));
}
}
function _50(fv,fw){{return $f($f(fv.x*fw.x)+ $f(fv.y*fw.y));
}
}
function _51(ar,aq,g){{(g=_4h(g));
return new _q().$new($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)));
}
}
function _52(ar,bb){{return new _q().$new($f(ar.x*bb),$f(ar.y*bb));
}
}
function _53(ar,aq){{return new _q().$new($f(ar.x + aq.x),$f(ar.y + aq.y));
}
}
function _54(ar){{return new _q().$new((-ar.x),(-ar.y));
}
}
function _55(ar,aq){{return new _q().$new($f(ar.x - aq.x),$f(ar.y - aq.y));
}
}
function _56(ar,bb){{return new _q().$new($f(ar.x / bb),$f(ar.y / bb));
}
}
function _57(){{return new _q().$new(0,0);
}
}
function _58(fv,fw){{return $f($f($f(fv.x*fw.x)+ $f(fv.y*fw.y))+ $f(fv.z*fw.z));
}
}
function _59(ar,aq,g){{(g=_4h(g));
return new _r().$new_Single_Single_Single($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)),$f(ar.z + $f($f(aq.z - ar.z)*g)));
}
}
function _5a(fx){{return $f(Math.sqrt($f($f($f(fx.x*fx.x)+ $f(fx.y*fx.y))+ $f(fx.z*fx.z))));
}
}
function _5b(eY,eX,fy){{let S=$f(eX.x - eY.x);
let as_=$f(eX.y - eY.y);
let T=$f(eX.z - eY.z);
let bo=$f($f($f(S*S)+ $f(as_*as_))+ $f(T*T));
if(((bo===0)||((fy>=0)&&(bo<=$f(fy*fy))))){return eX;
}let fz=$f(Math.sqrt(bo));
return new _r().$new_Single_Single_Single($f(eY.x + $f($f(S / fz)*fy)),$f(eY.y + $f($f(as_ / fz)*fy)),$f(eY.z + $f($f(T / fz)*fy)));
}
}
function _5c(eT){{let at=_5a(eT);
return((at>9.999999747378752E-06)?_5i(eT,at):_5k());
}
}
function _5d(){{return new _r().$new_Single_Single_Single(0,(-1),0);
}
}
function _5e(){{return new _r().$new_Single_Single_Single(0,0,1);
}
}
function _5f(ar,bb){{return new _r().$new_Single_Single_Single($f(ar.x*bb),$f(ar.y*bb),$f(ar.z*bb));
}
}
function _5g(ar,aq){{return new _r().$new_Single_Single_Single($f(ar.x + aq.x),$f(ar.y + aq.y),$f(ar.z + aq.z));
}
}
function _5h(ar,aq){{return new _r().$new_Single_Single_Single($f(ar.x - aq.x),$f(ar.y - aq.y),$f(ar.z - aq.z));
}
}
function _5i(ar,bb){{return new _r().$new_Single_Single_Single($f(ar.x / bb),$f(ar.y / bb),$f(ar.z / bb));
}
}
function _5j(){{return new _r().$new_Single_Single_Single(0,1,0);
}
}
function _5k(){{return new _r().$new_Single_Single_Single(0,0,0);
}
}
function _5l(dZ,fB){{let eo=0;
let ep=(dZ.length - 1|0);
{while((((ep - eo|0)>1))){let fA=((eo + ep|0)/ 2|0);
if(($at(dZ,fA)<=fB)){(eo=fA);
}else{(ep=fA);
}}
}
let bw=$f($at(dZ,ep)- $at(dZ,eo));
return [eo,((bw>9.999999747378752E-06)?$f($f(fB - $at(dZ,eo))/ bw):0)];
}
}
function _5m(ar,aq){{return $f($f(_4p(ar,aq)+ 0.05000000074505806)/ $f(_4r(ar,aq)+ 0.05000000074505806));
}
}
function _5n(A,d){let $1,$2;{let fC=new _t();
let ax=A.words;
let fD=A.wide;
let fE=A.space;
let cp=(-fE);
for(let fF of fD){{(cp=$f(cp + $f(fF + fE)));
}}
let S=0;
let fG=(-1);
let bM=0;
let fH=0;
let fI=0;
let fJ=0;
{let G=0;
for(;(G<ax.length);(G=(G + 1|0))){let fK=((G>0)&&_5q($at(ax,(G - 1|0))));
if(fK){(fH=(fH + 1|0));
}if((((fG<0)||($f($f(S + fE)+ $at(fD,G))>d))||((fK&&(S>$f(d*0.44999998807907104)))&&(cp>$f(d*0.30000001192092896))))){if(((fG>=0)&&fK)){(fI=(fI + 1|0));
}(fG=(fG + 1|0));
fC.rows.push(0);
(S=(-fE));
(fJ=0);
}
(S=$f(S + fE));
let fL=((_1d($at(ax,G))>0)?bM:_4q(0,(bM - 1|0)));
fC.parts.push(($1=new _w(),($1.row=fG),($1.word=fL),($1.from=S),($1.to=$f(S + $at(fD,G))),$1));
if((A.advance==null)){(S=$f(S + $at(fD,G)));
}else{for(let bS of $chars($at(ax,G))){{fC.letters.push(($2=new _u(),($2.c=bS),($2.x=S),($2.row=fG),($2.word=fL),($2.part=G),$2));
(S=$f(S + A.advance(bS)));
}
}
}$put(fC.rows,fG,S);
(cp=$f(cp - $f($at(fD,G)+ fE)));
(fJ=(fJ + 1|0));
if((_1d($at(ax,G))>0)){(bM=(bM + 1|0));
}}
}
(fC.lines=fC.rows.length);
for(let L of fC.rows){{(fC.wide=_4p(fC.wide,L));
}}
if((fC.lines>1)){(fC.uneven=$f($f(_4p(0,$f(0.550000011920929 - $f($back(fC.rows,1,$at)/ fC.wide)))+((fJ<2)?0.30000001192092896:0))+(((fH>0)&&(fI===0))?0.25:0)));
}return fC;
}
}
function _5o(fB,bg,U){{let az=$at(_61,_4g(U,0,(_61.length - 1|0)));
return _4f($f($f(0.05999999865889549*az)/ $f($f(2*_4p(fB,0.10000000149011612))*bg)),_4r($f(0.026000000536441803*az),0.05000000074505806),0.05000000074505806);
}
}
function _5p(fM,fN){{return _4p(0.004000000189989805,$f($f($f(fM + 0.05000000074505806)/ $at(_62,_4g(fN,0,(_62.length - 1|0))))- 0.05000000074505806));
}
}
function _5q(bM){let $1;{return($1=$back(bM,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _5r(bz,h){{return $f($f(h + $f($f(bz.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _5s(bS){{return $f($f($f(0.2125999927520752*bS.linear.r)+ $f(0.7152000069618225*bS.linear.g))+ $f(0.0722000002861023*bS.linear.b));
}
}
function _5t(bC,fO){let $1;{let fF=($1=new _v(),($1.words=bC.split($char(32)).filter((v)=>v)),($1.space=$f(fO(32)*1.100000023841858)),($1.advance=fO),$1);
(fF.wide=$made(fF.words.length,()=>0));
{let G=0;
for(;(G<fF.words.length);(G=(G + 1|0))){for(let bS of $chars($at(fF.words,G))){{$put(fF.wide,G,$f($at(fF.wide,G)+ fO(bS)));
}}
}}
return fF;
}
}
function _5u(A,E){{const eu=(d)=>{{let aq=_5n(A,d);
if(((aq.wide<=$f(_4p(E,fP)+ 9.999999747378752E-05))&&!ax.some((v)=>((av)=>{{return((av.lines===aq.lines)&&(_4c($f(av.wide - aq.wide))<0.0010000000474974513));
}
})(v)))){ax.push(aq);
}return;
}
};
let ax=[];
let fP=0;
let eH=_5n(A,1000000).wide;
for(let fF of A.wide){{(fP=_4p(fP,fF));
}}
for(let fQ of _63){{let cO=_4p(fP,_4r(fQ,E));
eu($f(cO + 0.0010000000474974513));
eu($f(_4p(fP,_4r(cO,$f($f(eH / _4e($f(eH / cO)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return ax;
}
}
function _5v(bz,E,fO){{return _5u(_5t(bz,fO),E);
}
}
function _5w(ar,aI){{let aA=0;
for(let aq of aI){{if(((_4c($f(ar.x - aq.x))<$f($f(ar.w + aq.w)- 9.999999974752427E-07))&&(_4c($f(ar.y - aq.y))<$f($f(ar.h + aq.h)- 9.999999974752427E-07)))){(aA=$f(aA + $f($f(ar.Over(aq)*aq.much)+ 9.999999974752427E-07)));
}}}
return aA;
}
}
function _5x(ar,D,aq,aZ){let $1,$2,$3;{return(($f(ar - D)>=$f($f(aq + aZ)- 9.999999747378752E-06))?($1=new _y(),($1.s=1),($1.gap=_4p(0,$f($f($f(ar - D)- aq)- aZ))),$1):(($f(ar + D)<=$f($f(aq - aZ)+ 9.999999747378752E-06))?($2=new _y(),($2.s=(-1)),($2.gap=_4p(0,$f($f($f(aq - aZ)- ar)- D))),$2):($3=new _y(),($3.gap=$f($f(ar - aq)/ aZ)),$3)));
}
}
let _5y=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _5z=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _60=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _61=[1,1.2000000476837158,1.4500000476837158,1.75];
let _62=[10.5,13,17];
let _63=[5,6.5,8,9.5,11,13,15,17.5,20];
let _64=new _q().$new(0.10000000149011612,0.12999999523162842);
let _65=new _q().$new(0.12999999523162842,0.17000000178813934);
let _66=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1d,Beats:_18,Seconds:_1a};
export const TownHearing$={Most:12,Salted:97,Luck:_44,ShareAt:_48,Fall:_3z,Cutoff:_3w,CapOver:_3t,OffLine:_46,Strokes:_49,Heard:_43};
export const TownShape_Room$={make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _61;},get Contrast(){return _62;},Several_String_Single_FuncOfCharSingle:_5v,Several_Line_Single:_5u,Lasts:_5r,CapitalAt:_5o,LightOf:_5s,Against:_5m,Darkest:_5p};
export const WordsLaid_Line$={fresh:()=>new _v()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _64;},get Skull(){return _65;},fresh:()=>new _x()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _z().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _z()};
export const PersonTurns$={Soft:_2k};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_3r,fresh:()=>new _c()};
export const WalkedLine$={At:_5l};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_14,GivesTo:_13};
export const Color$={fresh:()=>new _o()};
export const Vector3$={fresh:()=>new _r()};
export const OneBody$={Numbers:_1g,Ladders:_1e};
export const LadderWalk$={fresh:()=>new _8()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={Strides:_2j,Goes:_2d,Moves:_2g,Leaps:_2f,Falls:_2b,Lands:_2e,Gives:_2c,Eyes:_2a};
export const OwnWalk_Seen$={fresh:()=>new _b()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_25,Sinks:_28,RoofAt:_26,Settles:_27,Eases:_24,Dry:_23};
export const OwnFall$={Pushed:_1t,Staggers:_1u,Lies:_1s};
export const KnockedDown$={fresh:()=>new _6()};
export const OwnRest$={StandsUp:_21,Rises:_1z,Looks:_1x,Settles:_20,Takes:_22,Lowers:_1y};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_2t,Pace:_2s,EdgeAt:_2o,CanLie:_2n};
export const SailorSums$={Afloat:_38};
export const OwnHang$={Step:_1v};
export const OwnDeck$={Walks:_1l,Slides:_1j,Keeps:_1i};
export const OwnDive$={DeepEnough:_1n,OffLand:_1r,Begins:_1m,Falls:_1o,Glides:_1p};
export const TownStride$={Slope:55,make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const Vector2$={fresh:()=>new _q()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _f()};
export const TownShape$={fresh:()=>new _g()};
export const TownSounds$={fresh:()=>new _i()};
export const TownSounds_Clip$={fresh:()=>new _j()};
export const TownSounds_Sound$={fresh:()=>new _k()};
