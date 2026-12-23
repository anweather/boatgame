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
constructor(){this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesLookingDown=15;this.haulsOutAfter=0.25;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=1.149999976158142;this.jumpEarlyBy=0;this.jumpHangs=0.8970000147819519;this.jumpHigh=0.9869999885559082;this.jumpLateBy=0;this.keepsToGround=0;this.ladderDownTimesAsFast=1;this.ladderPullsAtEachRung=0;this.ladderUp=0.8999999761581421;this.ladderUpLaden=0.550000011920929;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runTimesAsFast=1.75;this.slidesByStepsAt=0.9800000190734863;this.startsIn=0;this.steersInAir=0;this.stepUp=0.46000000834465027;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimHardTimesAsFast=1.350000023841858;this.swimPace=1.2000000476837158;this.turnsRoundIn=0;this.walkPace=3.200000047683716;this.waterStops=2.5999999046325684;}
}
class _1{
constructor(){this.breathLasts=30;this.deckPace=1.5;this.diveOut=3.5999999046325684;this.diveUp=3.0999999046325684;this.divesDeepest=25;this.divesLookingDown=0;this.eyesHigh=1.600000023841858;this.eyesHighAboard=1;this.fallsAtMost=14;this.fallsBy=9.8100004196167;this.haulsOutAfter=0.25;this.haulsOutHigh=1.899999976158142;this.headAboveWater=0.1599999964237213;this.headBobs=0.019999999552965164;this.headBobsRound=0;this.hoistsUp=0;this.jumpEarlyBy=0;this.jumpLateBy=0;this.jumpSpeed=4.400000095367432;this.jumpsOffPace=2.5999999046325684;this.keepsToGround=0;this.posesIn=0.30000001192092896;this.ropeLadderPace=0.699999988079071;this.runLadenShare=0.800000011920929;this.runTimesAsFast=1.75;this.scrambleUp=0.44999998807907104;this.slidesByStepsAt=0.8999999761581421;this.startsIn=0;this.steersInAir=0;this.stepDown=0.3799999952316284;this.stepUp=0.36000001430511475;this.stepsEaseIn=0.09000000357627869;this.stopsIn=0;this.swimCalm=0.5;this.swimHardTimesAsFast=1.350000023841858;this.swimMargin=0.20000000298023224;this.swimPace=1.2000000476837158;this.swimsFromDeep=1.25;this.turnsRoundIn=0;this.wadePace=1.2000000476837158;this.walkPace=3.200000047683716;this.waterCarries=0.6000000238418579;this.waterSettlesIn=2.5;this.waterStops=2.5999999046325684;}
}
class _2{
constructor(){this.askedJump=1000;this.at=new _q();this.backBy=0;this.bodyYaw=0;this.breath=1;this.climbedTo=0;this.diveSpeed=new _q();this.diveWet=false;this.diving=false;this.floatAt=0;this.fly=new _q();this.inAir=false;this.jumpTop=0;this.jumpedFrom=new _q();this.leapt=false;this.lowered=0;this.moving=0;this.offGround=0;this.onEdge=false;this.pace=new _q();this.pitch=0;this.pose=0;this.restLowered=0;this.restingAt=(-1);this.rise=0;this.settledWater=0;this.stagger=new _q();this.staggeredAt=(-Infinity);this.stroke=0;this.swimming=false;this.under=0;this.yaw=0;}
}
class _3{
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _4{
constructor(){this.before=new _q();this.faces=new _q();this.foot=new _q();this.head=new _q();this.past=new _q();this.wide=0;}
$copy(){const o=new _4();o.before=$copy(this.before);o.faces=$copy(this.faces);o.foot=$copy(this.foot);o.head=$copy(this.head);o.past=$copy(this.past);o.wide=this.wide;return o;}
$set(o){this.before=$copy(o.before);this.faces=$copy(o.faces);this.foot=$copy(o.foot);this.head=$copy(o.head);this.past=$copy(o.past);this.wide=o.wide;}
get Along(){{return _4n(this.head,this.foot).normalized;
}
}
$new(a,b,c,d,e,f){{(this.foot=a);
(this.head=b);
(this.faces=new _q().$new_Single_Single_Single(c.x,0,c.z).normalized);
(this.wide=d);
(this.before=e);
(this.past=f);
}
return this;}
FeetAt(g){{return _4n(this.On(g),_4l(this.faces,0.20000000298023224));
}
}
get Length(){{return _4n(this.head,this.foot).magnitude;
}
}
On(g){{return _4m(this.foot,_4l(this.Along,_3o(g,0,this.Length)));
}
}
}
class _5{
constructor(){this.at=new _q();this.size=0;this.turn=0;this.who=0;}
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
Next(i,j,k,l,m,n,o){{return this.Pose(_2a(i,j,k,l,m,n,o));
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
}if((v||!_11(w))){return this.Off(3);
}(this.cameOffTheFloor=!!(this.cameOffTheFloor&(_3l(x)>=0.10000000149011612)));
let y=(this.cameOffTheFloor?(-_3l(x)):_12(x,z));
(this.At=$f(this.At + $f($f(y*_13(this.pace,y,(w>0),this.At))*q)));
if(((y>0)&&(this.At>=this.On.Length))){return this.Off(1);
}if(((y<0)&&((this.At<=0)||((this.Feet.y<=this.On.before.y)&&(this.At<$f(this.On.Length*0.5)))))){return this.Off(2);
}(this.At=_3o(this.At,0,this.On.Length));
return 0;
}
}
get Feet(){{return this.On.FeetAt(this.At);
}
}
Off(u){{(this.Climbing=false);
(this.since=0);
(this.At=_3o(this.At,0,this.On.Length));
return u;
}
}
Onto(u){let $1;{return($1=u,$1===1?this.On.past:$1===2?this.On.before:true?this.Feet:$throw('SwitchExpressionException'));
}
}
TakesHold(A,B,C){{(this.On=A);
(this.At=_3o(B,0,A.Length));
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
constructor(){this.crouches=0;this.depth=0;this.going=0;this.hauls=0;this.heading=new _q();this.laden=false;this.pushed=new _q();this.runs=false;this.strokesHard=false;this.weary=0;this.wearySlows=0;}
$copy(){const o=new _b();o.crouches=this.crouches;o.depth=this.depth;o.going=this.going;o.hauls=this.hauls;o.heading=$copy(this.heading);o.laden=this.laden;o.pushed=$copy(this.pushed);o.runs=this.runs;o.strokesHard=this.strokesHard;o.weary=this.weary;o.wearySlows=this.wearySlows;return o;}
$set(o){this.crouches=o.crouches;this.depth=o.depth;this.going=o.going;this.hauls=o.hauls;this.heading=$copy(o.heading);this.laden=o.laden;this.pushed=$copy(o.pushed);this.runs=o.runs;this.strokesHard=o.strokesHard;this.weary=o.weary;this.wearySlows=o.wearySlows;}
}
class _c{
constructor(){this.before=new _q();this.stand=new $Table();this.stepped=false;this.wished=new _q();}
Given(F){let $1,$2;{let D;let E=0;
if(($2=this.stand.read(F,($1={v:null}),null),(D=$1.v),$2)){{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){(E=_3y(E,$at(D.room,G).given));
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
}let I=new _p().$new(H.x,H.z).magnitude;
let J=((this.stepped&&(I>9.999999747378752E-06))&&(new _p().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _p().$new(this.wished.x,this.wished.z).magnitude)));
let K=null;
for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((L.met&&J)){(L.stuck=$f(L.stuck + q));
if(((L.stuck>0.10000000149011612)&&!L.turned)){($1=[true,(-L.side|0),0],(L.turned=$1[0]),(L.side=$1[1]),(L.stuck=$1[2]));
}else{if((L.turned&&((K??(K=((M==null)||M(_4o(H,I)))))===true))){(L.given=_40(2,$f(L.given + $f(q /((L.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!L.met){($2=[_3y(0,$f(L.given - $f(q / 1.2000000476837158))),0,(L.turned&&(L.given>0))],(L.given=$2[0]),(L.stuck=$2[1]),(L.turned=$2[2]));
}}(L.met=false);
}
}
}}
($3=[B,H,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let N=0;
for(;(N<2);(N=(N + 1|0))){for(let D of this.stand.values()){{{let G=0;
for(;(G<D.at.length);(G=(G + 1|0))){let L=$at(D.room,G);
if((_3l($f($at(D.at,G).y - B.y))>1.399999976158142)){continue;
}if((D.faces !=null)){let O=$at(D.faces,G);
(H=_2y(B,H,O.at,_30($f($f(O.at.y - B.y)- P),L.given),$f(2*q),L));
}
(H=_2y(B,H,$at(D.at,G),_2z(L.given),$f(2*q),L));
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
constructor(){this.At=new _q();this.InAir=false;this.Lift=0;this.Rise=0;this.hauled=0;this.lifts=[0.029999999329447746,0.23000000417232513,0.36000001430511475];this.moves=null;this.numbers=null;this.still=0;}
Flies(aa,H,q){let $1,$2,$3;{let Y,Z;(this.Rise=_2r(this.Rise,q,this.numbers.fallsBy,this.numbers.fallsAtMost));
(this.At=($3=this.moves(aa,_4m(H,_4l(_4p(),$f(this.Rise*q))),((this.Rise>0)?0.029999999329447746:this.numbers.stepUp),($1={v:null}),($2={v:null})),(Y=$1.v),(Z=$2.v),$3));
if(((this.Rise>0)&&Z)){(this.Rise=0);
}(this.still=(((this.Rise<=0)&&(_4n(this.At,aa).sqrMagnitude<9.999999974752427E-07))?$f(this.still + q):0));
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
}(this.Lift=$f((((ad||ae)||this.InAir)?this.Lift:_3o($f($f(this.Lift + aa.y)- this.At.y),(-0.5),0.5))*_3t($f((-q)/ _3y(this.numbers.stepsEaseIn,0.0010000000474974513)))));
}
}
Strode(aa,H){let $1,$2,$3;{let ag=aa;
let E=(-1);
let ah=_2e(H).magnitude;
$put(this.lifts,2,this.numbers.stepUp);
for(let ai of this.lifts){{let aj=this.moves(aa,H,ai,($1={v:null}),($2={v:null}));
let ak=_2e(_4n(aj,aa)).magnitude;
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
let ao=($3=this.moves(an,_4l(_4k(),this.numbers.stepDown),0.029999999329447746,($1={v:null}),($2={v:null})),(Y=$1.v),$3);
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
get linear(){{return new _o().$new_Single_Single_Single_Single(_3v(this.r),_3v(this.g),_3v(this.b),this.a);
}
}
}
class _p{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _p();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let as_=this.magnitude;
if((as_>9.999999747378752E-06)){this.$set(_4d($copy(this),as_));
}else{this.$set(_4e());
}}
}
$new(S,at){{(this.x=S);
(this.y=at);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let au=new _p().$new(this.x,this.y);
au.Normalize();
return au;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _q{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _q();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(S,at,T){{(this.x=S);
(this.y=at);
(this.z=T);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
get normalized(){{return _4j(this);
}
}
get sqrMagnitude(){{return $f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z));
}
}
}
class _r{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _r();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(av){{let ar=_3y(0,$f($f(_3l($f(this.x - av.x))- this.w)- av.w));
let aq=_3y(0,$f($f(_3l($f(this.y - av.y))- this.h)- av.h));
return _46($f($f(ar*ar)+ $f(aq*aq)));
}
}
In(aw){{return(($f(_3l(this.x)- this.w)<$f(aw*0.5))&&($f(_3l(this.y)- this.h)<0.5));
}
}
Over(av){{return $f(_3y(0,$f(_40($f(this.x + this.w),$f(av.x + av.w))- _3y($f(this.x - this.w),$f(av.x - av.w))))*_3y(0,$f(_40($f(this.y + this.h),$f(av.y + av.h))- _3y($f(this.y - this.h),$f(av.y - av.h)))));
}
}
}
class _s{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _t{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _t();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _u{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _v{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _v();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _w{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _q();this.hem=0;this.placed=false;this.pos=new _p();this.share=0;this.side=0;this.size=(-1);this.x=new _x();this.xs=[];this.y=new _x();this.ys=[];}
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
($4=[_53(B.x,B.w,aD.x,aD.w),_53(B.y,B.h,aD.y,aD.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,aF,aE,aD,aI,aH,aC){let $1;{let ax=[];
for(let aq of _50(A,$f($f($f($f(aE.aspect - 0.07999999821186066)*aF)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let az of _5c){{let D,aG;if(((az<1)&&($f(aH*az)<0.025974001735448837))){continue;
}($1=this.Sized(aq,aH,az,aF,aE.aspect),(D=$1[0]),(aG=$1[1]));
this.Weigh(ax,aq,D,aG,az,aD,aI,aE.aspect);
}
}
}}
this.Best(ax,aD,aC);
}
}
Hang(D,aG,aE,aJ,c,q){let $1;{let aD=aE.Box(aJ.at,_5b,aJ.size);
if((!this.placed||(this.aspect !==aE.aspect))){let ax=[];
this.Weigh(ax,null,D,aG,1,aD,c,aE.aspect);
if((ax.length===0)){return null;
}this.Best(ax,aD,null);
(this.aspect=aE.aspect);
}
let aK=this.Keep(new _p().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,c,aE.aspect);
(this.pos=(this.placed?_48(this.pos,aK,$f(1 - _3t($f((-5)*q)))):aK));
(this.placed=true);
let B=this.Keep(this.pos,D,aG,aD,c,aE.aspect);
return($1=new _r(),($1.x=B.x),($1.y=B.y),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),($1.much=1),$1);
}
}
Keep(aK,D,aG,aD,aI,aw){let $1,$2,$3;{let aL=_3y(0,$f($f($f(aw*0.5)- 0.03999999910593033)- D));
let aM=_3y(0,$f(0.46000000834465027 - aG));
let aN=($1=new _r(),($1.x=_3o(aK.x,(-aL),aL)),($1.y=_3o(aK.y,(-aM),aM)),($1.w=D),($1.h=aG),$1);
if((_52(aN,aI)<=0)){return new _p().$new(aN.x,aN.y);
}this.Rooms(D,aG,aD,aI,aw,aN);
let ay=Infinity;
let ag=new _p().$new(aN.x,aN.y);
for(let aO of this.xs){{for(let aP of this.ys){{let aQ=_52(($2=new _r(),($2.x=aO),($2.y=aP),($2.w=D),($2.h=aG),$2),aI);
let aB=$f($f($f(aQ*4000)+((aQ>0)?60:0))+ new _p().$new($f(aO - aN.x),$f(aP - aN.y)).magnitude);
if((aB<ay)){($3=[aB,new _p().$new(aO,aP)],(ay=$3[0]),(ag=$3[1]));
}}
}
}}
return ag;
}
}
PlaceLine(A,aF,aE,aJ,c,U,q,aC){let $1,$2,$3;{let D,aG,aR;(this.head=((this.placed&&(_4n(aJ.at,this.head).magnitude<1))?_4g(this.head,aJ.at,$f(1 - _3t($f((-9)*q)))):aJ.at));
let aD=aE.Box(this.head,_5b,aJ.size);
let aI=c;
let aS=$copy(aE.Box(aJ.at,_5a,$f(aJ.size*1.1200000047683716)));
(aS.much=3);
if(aS.In(aE.aspect)){aI.push($copy(aS));
}let aH=_4u(aD.far,aE.tall,U);
if((((this.block==null)||(this.aspect !==aE.aspect))||(this.size !==U))){this.Choose(A,aF,aE,aD,aI,aH,aC);
}($1=[U,aE.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,aH,this.share,aF,aE.aspect),(D=$2[0]),(aG=$2[1]),(aR=$2[2]));
(this.em=aR);
let aK=this.Keep(new _p().$new(this.x.At(D,aD.x,aD.w),this.y.At(aG,aD.y,aD.h)),D,aG,aD,aI,aE.aspect);
if(!this.placed){(this.pos=aK);
}(this.placed=true);
let aT=((_4c(aK,this.pos).magnitude<0.029999999329447746)?aK:_48(this.pos,aK,$f(1 - _3t($f((-14)*q)))));
(this.pos=this.Keep(aT,D,aG,aD,aI,aE.aspect));
return($3=new _r(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=D),($3.h=aG),($3.ahead=aD.ahead),($3.far=aD.far),($3.much=1),$3);
}
}
Rooms(D,aG,aD,aI,aw,aY){let $1;{let aU;const aV=(au)=>{{this.xs.push(_3o(au,(-aL),aL));
return;
}
};
const aW=(au)=>{{this.ys.push(_3o(au,(-aM),aM));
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
Sized(aq,aH,az,aF,aw){{let aR=$f(_3y(_40($f(aH*az),$f($f($f(aw - 0.07999999821186066)/ $f(aq.wide + $f(2*this.hem)))*aF)),0.026000000536441803)/ aF);
return [$f($f($f(aq.wide*0.5)+ this.hem)*aR),$f($f($f(aq.High*0.5)+ this.hem)*aR),aR];
}
}
Weigh(ax,aq,D,aG,az,aD,aI,aw){let $1;{this.Rooms(D,aG,aD,aI,aw,null);
for(let aO of this.xs){{for(let aP of this.ys){{let B=($1=new _r(),($1.x=aO),($1.y=aP),($1.w=D),($1.h=aG),($1.ahead=aD.ahead),($1.far=aD.far),$1);
let aQ=_52(B,aI);
let aA=(($f(aO - D)>=$f(aD.x + aD.w))?1:(($f(aO + D)<=$f(aD.x - aD.w))?(-1):0));
let Y=($f(aP + aG)<=$f(aD.y - $f(aD.h*0.5)));
let aN=(aD.far<1.7000000476837158);
let aB=$f($f($f($f($f($f($f($f($f($f($f(aQ*4000)+((aQ>0)?60:0))+ $f(B.Apart(aD)*7))+ $f(_3y(0,$f($f(2*D)- $f(aw*0.6200000047683716)))*1.5))+((aq==null)?0:$f($f($f(_3z(0,(aq.lines - 3|0)))*0.11999999731779099)+ $f(aq.uneven*0.30000001192092896))))+ $f($f(1 - az)*3))+((aA !==0)?$f(_3l($f(aP - aD.y))*0.800000011920929):(Y?0.1599999964237213:0.10000000149011612)))+(((aN&&(aA===0))&&!Y)?6:0))+(((aN&&(aA !==0))&&($f(aP - aG)>aD.y))?2:0))-(((aA !==0)&&(((aD.x>0)?(-1):1)===aA))?0.05000000074505806:0))+ $f(_3l(aO)*0.05000000074505806));
ax.push([aB,B,aq,az,aA]);
}
}
}}
}
}
}
class _x{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _x();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(ba,aq,aZ){{return((this.s !==0)?$f(aq + $f($f(this.s)*$f($f(aZ + ba)+ this.gap))):$f(aq + $f(this.gap*aZ)));
}
}
}
class _y{
constructor(){this.ahead=new _q();this.aspect=0;this.eye=new _q();this.right=new _q();this.tall=0;this.up=new _q();}
$copy(){const o=new _y();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,ba,U){let $1,$2,$3;{let bb=_4n(B,this.eye);
let bc=_4f(bb,this.ahead);
let S=_4f(bb,this.right);
let at=_4f(bb,this.up);
let az=$f(U / $f($f(2*this.tall)*_3y($f(bc - 0.09000000357627869),0.10000000149011612)));
let aq=($1=new _r(),($1.w=$f(ba.x*az)),($1.h=$f(ba.y*az)),($1.ahead=bc),($1.far=bb.magnitude),($1.much=1),$1);
if((bc>0.11999999731779099)){($2=[$f(S / $f($f(bc*2)*this.tall)),$f(at / $f($f(bc*2)*this.tall))],(aq.x=$2[0]),(aq.y=$2[1]));
}else{($3=[((S<0)?(-9):9),_3o($f(at / $f($f(_3y(_3l(S),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aq.x=$3[0]),(aq.y=$3[1]));
}return aq;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bd,be,bf,ai,bg,aw){let $1;{($1=[bd,be,bf,ai,bg,aw],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _z(B,bh,m){{let aa=new _p().$new($f(B.x - bh.x),$f(B.z - bh.z));
let bi=_3m(aa.x,aa.y);
let ay=$f(aa.magnitude + 0.03999999910593033);
{let az=0;
for(;(az<2);(az=(az + 1|0))){for(let ar of _54){{let aD=_49(new _p().$new(_45($f(bi + ar)),_3r($f(bi + ar))),((az===0)?0.44999998807907104:0.30000001192092896));
if((((_4a(aa,aD).magnitude>ay)&&m($f(B.x + $f(aD.x*0.5)),$f(B.z + $f(aD.y*0.5))))&&m($f(B.x + aD.x),$f(B.z + aD.y)))){return aD;
}}
}
}}
return null;
}
}
function _10(B,bk,bl,bh){{let aj=new _p().$new($f(bh.x - B.x),$f(bh.z - B.z));
let bj=aj.magnitude;
if(((((bj>2.3499999046325684)||(_3l($f(bh.y - B.y))>1.600000023841858))||(_47(aj,bk)<=0))||(_3l($f($f(aj.x*bk.y)- $f(aj.y*bk.x)))>=0.8999999761581421))){return 1;
}return _3q($f($f($f(bj - 1.2000000476837158)- $f(bl*0.029999999329447746))/ 0.5499999523162842));
}
}
function _11(w){{return(w<2);
}
}
function _12(x,z){{return((_3l(x)<0.10000000149011612)?0:((z>32)?(-x):x));
}
}
function _13(R,y,bm,B){{let bl=(bm?R.upLaden:R.up);
if((y<0)){(bl=$f(bl*R.downTimesAsFast));
}return((R.pullsAtEachRung<=0)?bl:$f(bl*$f(1 - $f(R.pullsAtEachRung*_3r($f($f($f(B / 0.2800000011920929)*2)*3.1415927410125732))))));
}
}
function _14(bu,aU,bs,bo){let $2,$3,$4;{const bn=()=>{let $1;{return $f(aU.syllable*$f(1 + $f(aU.spread*$f($f(2*bo(($1=bp,(bp=($1 + 1|0)),$1)))- 1))));
}
};
let bq=[];
let g=aU.before;
let bp=0;
{let az=0;
for(;(az<$i(aU.lead));(az=(az + 1|0))){let br=bn();
bq.push(($2=new _a(),($2.at=g),($2.seconds=br),($2.pitch=bs),($2.loud=$f(aU.loud*0.5)),$2));
(g=$f(g + br));
}
}
if((aU.lead>0)){(g=$f(g + aU.leadGap));
}let bt=_17(bu);
let bv=0;
{let bw=0;
for(;(bw<bt.length);(bw=(bw + 1|0))){let bx,by;($3=$at(bt,bw),(bx=$3[0]),(by=$3[1]));
let bz=0;
for(let D of bx){{(bz=(bz + _19(D)|0));
}}
let B=0;
{let bA=0;
for(;(bA<bx.length);(bA=(bA + 1|0))){let bB=_19($at(bx,bA));
let bC=_18($at(bx,bA));
let bD=((bB===1)&&_15($at(bx,bA)));
{let az=0;
for(;(az<bB);(az=(az + 1|0)),(B=(B + 1|0))){let br=bn();
let bE=((aU.stress==="first")?(az===0):((aU.stress==="last")?(az===(bB - 1|0)):false));
let bF=((bz - 1|0)- B|0);
let z=bs;
if((by&&(bF<2))){(z=$f(z + $f($f(aU.question*$f((2 - bF|0)))/ 2)));
}else{if((!by&&(bF<3))){(z=$f(z + $f($f(aU.fall*$f((3 - bF|0)))/ 3)));
}}let bG=$f($f(aU.loud*((bE||(aU.stress==="even"))?1:0.75))*((Math.imul(B,2)>=bz)?aU.second:1));
bq.push(($4=new _a(),($4.at=g),($4.seconds=br),($4.pitch=z),($4.loud=bG),($4.stressed=bE),($4.small=bD),($4.ends=(bF===0)),($4.word=bv),($4.sentence=bw),($4.onset=$at(bC,az)[0]),($4.vowel=$at(bC,az)[1]),$4));
(g=$f(g + br));
}
}
(bv=(bv + 1|0));
if((bA<(bx.length - 1|0))){(g=$f(g + aU.wordGap));
if(_31($at(bx,bA))){(g=$f(g + aU.afterNumber));
}}
}
}
if((bw<(bt.length - 1|0))){(g=$f(g + aU.sentenceGap));
}}
}
return bq;
}
}
function _15(bH){{return Murmur_smallWords.has($trim($lower(bH),[46,44,63,33,59,58,39]));
}
}
function _16(bq){{return((bq.length===0)?0:$at(bq,(bq.length - 1|0)).End);
}
}
function _17(bI){{let ax=[];
let bu=[];
for(let bJ of bI.split($char(32))){{if((bJ.length===0)){continue;
}if((_19(bJ)>0)){bu.push(bJ);
}let bK=$code(bJ,(bJ.length - 1|0));
if((((bK===46)||(bK===63))||(bK===33))){if((bu.length>0)){ax.push([bu,(bK===63)]);
}(bu=[]);
}
}
}
if((bu.length>0)){ax.push([bu,false]);
}return ax;
}
}
function _18(bH){{let ax=[];
for(let bL of $lower(bH).split($char(45))){{let aK=_19(bL);
let aa=ax.length;
let bM=32;
let e=32;
for(let bN of $chars(bL)){{if(!$letter(bN)){continue;
}if(("aeiouy".indexOf($char(bN))<0)){(bM=bN);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ax.length - aa|0)<aK)){ax.push([bM,bN]);
}(bM=32);
}
}(e=bN);
}
}
{while((((ax.length - aa|0)<aK))){ax.push([bM,101]);
}}
}
}
return ax;
}
}
function _19(bH){{let bp=0;
for(let bL of $lower(bH).split($char(45))){{let bO=0;
let bP=0;
let bQ=false;
for(let bN of $chars(bL)){{if(!$letter(bN)){continue;
}(bP=(bP + 1|0));
let au=("aeiouy".indexOf($char(bN))>=0);
if((au&&!bQ)){(bO=(bO + 1|0));
}(bQ=au);
}
}
if((bP===0)){continue;
}let bR=$text($chars(bL).filter((v)=>$letter(v)));
if((((bO>1)&&bR.endsWith("e"))&&!bR.endsWith("le"))){(bO=(bO - 1|0));
}(bp=(bp + Math.max(1,bO)|0));
}
}
return bp;
}
}
function _1a(bS){{let R=new _7();
if(!bS){return R;
}let O=new _0();
(R.up=O.ladderUp);
(R.upLaden=O.ladderUpLaden);
(R.downTimesAsFast=O.ladderDownTimesAsFast);
(R.pullsAtEachRung=O.ladderPullsAtEachRung);
return R;
}
}
function _1b(aF,bT){{return $f($f(4*aF)/ bT);
}
}
function _1c(bS){{let bp=new _1();
if(!bS){return bp;
}let O=new _0();
(bp.walkPace=O.walkPace);
(bp.runTimesAsFast=O.runTimesAsFast);
(bp.startsIn=O.startsIn);
(bp.stopsIn=O.stopsIn);
(bp.turnsRoundIn=O.turnsRoundIn);
(bp.jumpSpeed=_1b(O.jumpHigh,O.jumpHangs));
(bp.fallsBy=_1d(O.jumpHigh,O.jumpHangs));
(bp.jumpLateBy=O.jumpLateBy);
(bp.jumpEarlyBy=O.jumpEarlyBy);
(bp.steersInAir=O.steersInAir);
(bp.keepsToGround=O.keepsToGround);
(bp.stepUp=O.stepUp);
(bp.slidesByStepsAt=O.slidesByStepsAt);
(bp.stepsEaseIn=O.stepsEaseIn);
(bp.hoistsUp=O.hoistsUp);
(bp.ropeLadderPace=O.ropeLadderPace);
(bp.swimPace=O.swimPace);
(bp.swimHardTimesAsFast=O.swimHardTimesAsFast);
(bp.headAboveWater=O.headAboveWater);
(bp.haulsOutAfter=O.haulsOutAfter);
(bp.diveOut=O.diveOut);
(bp.diveUp=O.diveUp);
(bp.waterStops=O.waterStops);
(bp.divesLookingDown=O.divesLookingDown);
(bp.posesIn=O.posesIn);
(bp.headBobs=O.headBobs);
(bp.headBobsRound=O.headBobsRound);
return bp;
}
}
function _1d(aF,bT){{return $f($f(8*aF)/ $f(bT*bT));
}
}
function _1e(bp,aA,bU,bV){{(aA.diving=true);
(aA.diveWet=false);
(aA.rise=0);
(aA.diveSpeed=$copy(_2q(bU,bV,bp.diveOut,bp.diveUp)));
}
}
function _1f(bW){{{let bb=1;
for(;(bb<=3.009999990463257);(bb=$f(bb + 0.5))){if((bW(bb)<1.5)){return false;
}}}
return true;
}
}
function _1g(bp,aA,bY,q){{let bX=false;
if(!aA.diveWet){(aA.diveSpeed=_4m(aA.diveSpeed,_4l(_4k(),$f(bp.fallsBy*q))));
(bX=(aA.diveWet=($f(aA.at.y + bp.eyesHigh)<=bY)));
}
else{(aA.diveSpeed=_4l(aA.diveSpeed,_3t($f((-q)*bp.waterStops))));
}(aA.at=_4m(aA.at,_4l($copy(aA.diveSpeed),q)));
return bX;
}
}
function _1h(bp,aA,bY,bZ,q){{if(((!aA.diveWet&&(bZ>bY))&&(aA.at.y<=bZ))){(aA.diving=(aA.swimming=(aA.inAir=false)));
(aA.at.y=bZ);
(aA.rise=0);
(aA.fly=_4q());
return 1;
}
if((aA.at.y<$f($f($f(bZ + 0.20000000298023224)- bp.eyesHigh)+ 0.8999999761581421))){(aA.at.y=$f($f(bZ + 1.100000023841858)- bp.eyesHigh));
(aA.diveSpeed.y=_3y(aA.diveSpeed.y,0));
}
let ca=$f(_3m((-aA.diveSpeed.y),new _p().$new(aA.diveSpeed.x,aA.diveSpeed.z).magnitude)*57.295780181884766);
(aA.pitch=_41(aA.pitch,_3o(ca,(-30),80),$f(160*q)));
(aA.swimming=true);
(aA.floatAt=bY);
(aA.under=_3y(0,$f($f(bY + bp.headAboveWater)- $f(aA.at.y + bp.eyesHigh))));
if((!aA.diveWet||(aA.diveSpeed.magnitude>=0.8999999761581421))){return 0;
}(aA.diving=false);
return 2;
}
}
function _1i(bp,z,y){{return(((bp.divesLookingDown>0)&&y)&&(z>=bp.divesLookingDown));
}
}
function _1j(aA){{(aA.bodyYaw=aA.yaw);
(aA.pitch=_40(aA.pitch,(-40)));
(aA.pose=3);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _1k(aA,bU,i){bU=$copy(bU);{(bU.y=0);
(aA.stagger=_4m(aA.stagger,bU));
(aA.staggeredAt=i);
}
}
function _1l(aA,i,q){{if(_2h(i,aA.staggeredAt)){(aA.stagger=_4q());
}let aD=aA.stagger;
(aA.stagger=_24(aA.stagger,q));
return aD;
}
}
function _1m(aA,cb){{(aA.yaw=$f(aA.yaw + cb.x));
if(((aA.pose===3)||aA.onEdge)){(aA.yaw=_29(aA.yaw,aA.bodyYaw));
}else{(aA.bodyYaw=aA.yaw);
}(aA.pitch=_2f(aA.pitch,cb.y,(aA.pose===3)));
}
}
function _1n(bp,aA,ai,cd,ce,q){{let cc=$f(1 - _3t($f((-q)/ bp.posesIn)));
(aA.restLowered=$f(ai - _28(aA.pose,cd,ai)));
(aA.lowered=_3x(aA.lowered,$f(aA.restLowered + ce),cc));
(aA.backBy=_3x(aA.backBy,_25(aA.pose),cc));
}
}
function _1o(aA,v){{if((!v||(aA.pose===0))){return v;
}let cf=_2c(aA.pose);
_1q(aA);
return !cf;
}
}
function _1p(aA,ch,j,k,l,m,n,ci,cg){{let o=((aA.pose===3)||((j&&(aA.pose===2))&&cg()));
let aT=ch.Next(aA.pose,j,k,l,m,n,o);
if((aT===aA.pose)){return false;
}if(((aT===2)&&!_2c(aA.pose))){(aA.bodyYaw=aA.yaw);
(aA.onEdge=ci());
}
if((aT===3)){(aA.pitch=_40(aA.pitch,(-40)));
}(aA.pose=aT);
if(!_2c(aT)){(aA.onEdge=false);
(aA.restingAt=(-1));
}
return true;
}
}
function _1q(aA){{(aA.pose=0);
(aA.onEdge=false);
(aA.restingAt=(-1));
}
}
function _1r(aA,cj,ck,cl,cm){{(aA.bodyYaw=(aA.yaw=cj));
(aA.pose=ck);
(aA.onEdge=cl);
(aA.restingAt=cm);
if((ck===3)){(aA.pitch=_40(aA.pitch,(-40)));
}}
}
function _1s(aA,bY,q){{(aA.floatAt=bY);
(aA.under=0);
(aA.breath=_3q($f(aA.breath + $f(q / 3))));
}
}
function _1t(bp,aA,bY,bZ,cp,q){{let cn=aA.swimming;
let co=_2n(aA.at.y,bZ,bY,bp.headAboveWater,bp.eyesHigh);
(aA.settledWater=_2u(cp,aA.settledWater,bY,q,bp.waterSettlesIn));
(aA.swimming=(_2p($f(bY - bZ),$f(aA.settledWater - bZ),cn,bp.eyesHigh,bp.swimsFromDeep,bp.swimMargin)&&(cn||!co)));
let cq=((aA.swimming&&!cn)&&aA.inAir);
if(cq){(aA.under=_2k(aA.rise));
(aA.floatAt=bY);
}
if(aA.swimming){(aA.inAir=false);
}return((aA.swimming===cn)?0:(cq?2:(cn?3:1)));
}
}
function _1u(aA,cr){{if((cr<0.4000000059604645)){(aA.under=$f(aA.under + _2g(cr)));
}}
}
function _1v(bp,aA,H,z,x,q){{(aA.breath=_2o(aA.breath,aA.under,q,bp.breathLasts));
if((aA.under>0)){(aA.at=_4n(aA.at,_2d(H,z,x)));
}(aA.at.y=_2j(aA.floatAt,bp.headAboveWater,aA.under,bp.eyesHigh));
(aA.stroke=$f(aA.stroke + _2v(aA.under,aA.moving,q)));
}
}
function _1w(bp,aA,z,x,bY,cu,ct,cv,q){{(aA.floatAt=_2s(aA.floatAt,bY,q,bp.swimCalm,bp.headAboveWater));
let cs=_2w(z,x,bp.swimPace,aA.under,aA.breath,ct);
let E=_2x(bp.divesDeepest,cu);
(aA.under=_3o($f(aA.under + $f(cs*q)),0,E));
if((cv>=0)){(aA.under=_3o(cv,0,E));
(aA.breath=1);
}
return $f($f(aA.floatAt + bp.headAboveWater)- aA.under);
}
}
function _1x(bp,aA){{let cw=$f(aA.stroke*2.5999999046325684);
let cx=$f(bp.headBobs*_3l(_45(cw)));
return((bp.headBobsRound<=0)?cx:_3x(cx,$f($f($f(bp.headBobs*aA.moving)*0.5)*$f(1 - _3r($f(2*cw)))),bp.headBobsRound));
}
}
function _1y(bp,aA,cy,by,cu,q){{(aA.askedJump=(by?0:$f(aA.askedJump + q)));
(aA.offGround=(cy?0:$f(aA.offGround + q)));
if(cy){(aA.leapt=false);
}let cz=(cy||(((bp.jumpLateBy>0)&&!aA.leapt)&&(aA.offGround<=bp.jumpLateBy)));
let cA=(by||((bp.jumpEarlyBy>0)&&(aA.askedJump<=bp.jumpEarlyBy)));
if(((!cz||!cA)||(cu>=0.5))){return false;
}(aA.leapt=true);
(aA.askedJump=1000);
(aA.jumpedFrom=$copy(aA.at));
(aA.jumpTop=aA.at.y);
return true;
}
}
function _1z(aA,H,cB,q){{(aA.stroke=_2i(aA.stroke,H,aA.swimming));
(aA.moving=_2t(aA.moving,cB,q));
}
}
function _20(bp,bl,ah,q){{let i=bl.magnitude;
let cC=ah.magnitude;
let cD=((cC<$f(i*0.5))?bp.stopsIn:((i<0.009999999776482582)?bp.startsIn:_3x(bp.startsIn,bp.turnsRoundIn,$f($f(1 - $f(_4f(bl,ah)/ _3y($f(i*cC),9.999999974752427E-07)))*0.5))));
if((cD<=0)){return ah;
}return _4i(bl,ah,$f($f($f(bp.walkPace*bp.runTimesAsFast)/ cD)*q));
}
}
function _21(bp,cE,bm){{return(cE?$f(bp.runTimesAsFast*(bm?bp.runLadenShare:1)):1);
}
}
function _22(bp,aA,cG,q){{let cF=_2m(aA.swimming,cG.hauls,bp.swimPace,cG.strokesHard,bp.swimHardTimesAsFast,cG.wearySlows,cG.weary,bp.walkPace,_21(bp,cG.runs,cG.laden),cG.going,cG.crouches,bp.wadePace,cG.depth);
let ah=_4l(cG.heading,cF);
if(!aA.inAir){(aA.pace=_20(bp,aA.pace,ah,q));
(aA.fly=_4m(aA.pace,cG.pushed));
}
else{if(((bp.steersInAir>0)&&(cG.heading.sqrMagnitude>0.009999999776482582))){(aA.fly=_4i(aA.fly,ah,$f(bp.steersInAir*q)));
}(aA.pace=aA.fly);
}
return _4l(aA.fly,q);
}
}
function _23(S){{(S=_3q(S));
return $f($f(S*S)*$f(3 - $f(2*S)));
}
}
function _24(cI,q){{let cH=_4l(cI,_3t($f((-q)/ 0.30000001192092896)));
return((cH.sqrMagnitude<9.999999974752427E-07)?_4q():cH);
}
}
function _25(R){{return((R===3)?0.36000001430511475:0);
}
}
function _26(cJ,b){{return(_3l($f(b - cJ))<0.3499999940395355);
}
}
function _27(cL,cK,cJ){{(cJ.v=0);
{let bb=0.05000000074505806;
for(;(bb<=0.8001000285148621);(bb=$f(bb + 0.05000000074505806))){let aG=cK(bb);
if(($f(cL - aG)>0.4000000059604645)){(cJ.v=$f(bb - 0.11999999731779099));
return true;
}
if((_3l($f(aG - cL))>0.15000000596046448)){return false;
}}
}
return false;
}
}
function _28(R,cd,ai){let $1;{return($1=R,$1===1?(cd?0.8999999761581421:1.100000023841858):$1===2?0.7799999713897705:$1===3?0.4000000059604645:true?ai:$throw('SwitchExpressionException'));
}
}
function _29(cN,cM){{return $f(cM + _3o(_3s(cM,cN),(-120),120));
}
}
function _2a(i,j,k,l,m,n,o){{if(!m){return 0;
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
function _2b(R){{return((R===1)?0.5:1);
}
}
function _2c(R){{return(R>=2);
}
}
function _2d(H,z,cO){{return _4l(_4l(H,$f(1 - _3r($f(z*0.01745329238474369)))),_3q(cO));
}
}
function _2e(au){{return new _q().$new_Single_Single_Single(au.x,0,au.z);
}
}
function _2f(z,cP,cQ){{return _3o($f(z - cP),(-80),(cQ?40:85));
}
}
function _2g(cR){{return $f(0.4000000059604645 - cR);
}
}
function _2h(i,cS){{return((i - cS)>1.5);
}
}
function _2i(cT,H,cU){{return $f(cT + $f(H.magnitude*(cU?0.8999999761581421:0.75)));
}
}
function _2j(cV,cW,cX,cY){{return $f($f($f(cV + cW)- cX)- cY);
}
}
function _2k(ac){{return _3o($f((-ac)*0.11999999731779099),0,1);
}
}
function _2l(cZ,cT){{return $f($f(0.03500000014901161*_45($f(cT*2.200000047683716)))*(cZ?0.30000001192092896:1));
}
}
function _2m(cU,da,db,dc,dd,de,df,dg,dh,ca,bl,di,cu){{return $f(da*(cU?$f($f(db*(dc?dd:1))*$f(1 - $f(de*df))):_3x($f($f($f(dg*dh)*ca)*bl),di,_3w(0.15000000596046448,1.100000023841858,cu))));
}
}
function _2n(at,bZ,bY,cW,cY){{return(at>_3y($f(bZ + 0.029999999329447746),$f($f(bY + cW)- cY)));
}
}
function _2o(dj,cX,q,dk){{return _3q($f(dj +((cX>0.05000000074505806)?$f((-q)/ dk):$f(q / 3))));
}
}
function _2p(cu,dm,cU,cY,dn,dl){{if((cu>$f(cY + dl))){return true;
}return(dm>$f(dn +(cU?(-dl):dl)));
}
}
function _2q(bU,bV,do_,dp){{return _4m(_4m(new _q().$new_Single_Single_Single(bU.x,0,bU.z),_4l(bV.normalized,do_)),_4l(_4p(),dp));
}
}
function _2r(ac,q,aD,E){{return _3y($f(ac - $f(aD*q)),(-E));
}
}
function _2s(cV,bY,q,dq,cW){{(cV=_3x(cV,bY,$f(1 - _3t($f((-q)/ _3x(0.10000000149011612,1.100000023841858,dq))))));
return _3y(cV,$f($f(bY - cW)+ 0.05000000074505806));
}
}
function _2t(dr,cB,q){{return _3x(dr,_3q(cB.magnitude),$f(1 - _3t($f((-q)/ 0.25))));
}
}
function _2u(cp,ds,bY,q,dt){{return(cp?bY:_3x(ds,bY,$f(1 - _3t($f((-q)/ dt)))));
}
}
function _2v(cX,dr,q){{return $f($f(((cX>0)?0.5:0.3499999940395355)*$f(1 - dr))*q);
}
}
function _2w(z,x,db,cX,dj,ct){{let cs=$f($f(_45($f(z*0.01745329238474369))*x)*db);
if(((cX<=0)&&(z<25))){(cs=0);
}if((dj<=0)){(cs=(-1.600000023841858));
}else{if((cX>0)){(cs=$f(cs - 0.30000001192092896));
}}if(ct){(cs=1.2000000476837158);
}return cs;
}
}
function _2x(du,cu){{return _40(du,_3y(0,$f(cu - 0.699999988079071)));
}
}
function _2y(B,H,dv,dx,dA,L){{let aa=new _p().$new($f(B.x - dv.x),$f(B.z - dv.z));
let aD=new _p().$new(H.x,H.z);
let cn=aa.magnitude;
let dw=aD.sqrMagnitude;
if((((dx<=0)||(dw<1.000000013351432E-10))||(_47(aa,aD)>=0))){return H;
}let dy=_3q($f((-_47(aa,aD))/ dw));
let ay=_4a(aa,_49(aD,dy)).magnitude;
let dz=_40(dx,$f(cn + dA));
if((ay>=$f(dz - 9.999999747378752E-06))){return H;
}(L.met=true);
let bi=((cn>9.999999747378752E-05)?_4d(aa,cn):_4b(aD.normalized));
let dB=new _p().$new(bi.y,(-bi.x));
let bl=aD.magnitude;
let dC=_47(aD,dB);
if(((L.side===0)||(!L.turned&&(_3l(dC)>$f(0.30000001192092896*bl))))){(L.side=((dC<0)?(-1):1));
}if(($f(dC*$f(L.side))<$f(0.800000011920929*bl))){(dC=$f($f(0.800000011920929*bl)*$f(L.side)));
}let aj=_4a(aa,_49(dB,dC));
if((aj.magnitude<dz)){(aj=_49(aj.normalized,dz));
}let dD=_4c(aj,aa);
let E=_3y(bl,((cn<dx)?dA:0));
if((dD.magnitude>E)){(dD=_49(dD.normalized,E));
}return new _q().$new_Single_Single_Single(dD.x,H.y,dD.y);
}
}
function _2z(dE){{return $f(0.46000000834465027*_3q($f(2 - dE)));
}
}
function _30(ai,dE){{let dF=_46(_3y(0,$f(0.5625 - $f(ai*ai))));
let dG=$f(0.5600000023841858*_40(1,$f(dF / 0.75)));
return((dE<=1)?_3x($f($f(dF + 0.11999999731779099)+ 0.03999999910593033),dG,dE):$f(dG*_3y(0,$f(2 - dE))));
}
}
function _31(bH){{let D=$lower($trim(bH,[46,44,63,33,59,58]));
for(let bL of D.split($char(45))){{if(((bL.length>0)&&((((_55.indexOf(bL)>0)||(_56.indexOf(bL)>1))||(bL==="hundred"))||(bL==="thousand")))){return true;
}}}
return false;
}
}
function _32(dH,dI){let $1;{let ag=(-1);
let cX=0;
{let G=0;
for(;(G<dH.canopies.length);(G=(G + 1|0))){let bN=$at(dH.canopies,G);
if(($at(bN,1)<($at(dI,1)+ 1))){continue;
}let cc=_33(((1.25 -(_3a(($at(bN,0)- $at(dI,0)),($at(bN,2)- $at(dI,2)))/ $at(bN,3)))/ 0.65));
if((cc>cX)){($1=[G,cc],(ag=$1[0]),(cX=$1[1]));
}}
}
return [ag,cX];
}
}
function _33(au){{return Math.max(0,Math.min(1,au));
}
}
function _34(L,ar,aq,dJ,dK){let $1;{let R=L.Inside(ar);
let Q=L.Inside(aq);
($1=[0,1],(dJ.v=$1[0]),(dK.v=$1[1]));
{let G=0;
for(;(G<3);(G=(G + 1|0))){let dL=((G===1)?(-0.3):(-$at(L.size,G)));
let dM=$at(L.size,G);
let bb=($at(Q,G)- $at(R,G));
if((Math.abs(bb)<1E-06)){if((($at(R,G)<dL)||($at(R,G)>dM))){return false;
}continue;
}
let aA=((dL - $at(R,G))/ bb);
let g=((dM - $at(R,G))/ bb);
(dJ.v=Math.max(dJ.v,Math.min(aA,g)));
(dK.v=Math.min(dK.v,Math.max(aA,g)));
}
}
return(dJ.v<dK.v);
}
}
function _35(dN){{return(16000*Math.pow(0.02812499925494194,dN));
}
}
function _36(L,R){{let ag=9;
for(let bb of L.doors){{(ag=Math.min(ag,_39(bb,R)));
}}
return ag;
}
}
function _37(dH,dI,B){let $1,$2,$3;{let dO=0;
for(let L of dH.rooms){{let dJ,dK;if(!($3=_34(L,dI,B,($1={v:null}),($2={v:null})),(dJ=$1.v),(dK=$2.v),$3)){continue;
}for(let g of [dJ,dK]){{if(((g<=0)||(g>=1))){continue;
}let dP=_36(L,[($at(dI,0)+(($at(B,0)- $at(dI,0))*g)),($at(dI,1)+(($at(B,1)- $at(dI,1))*g)),($at(dI,2)+(($at(B,2)- $at(dI,2))*g))]);
if(L.Holds(dI)){(dP=Math.min(dP,_36(L,dI)));
}(dO=(dO +(0.35 +(0.65*_33(((dP - 0.8)/ 2.6))))));
}
}
if(((dO*0.75)>=1)){return 1;
}}
}
return(dO*0.75);
}
}
function _38(aN,bj,bb,dQ){{if((bb>=bj)){return 0;
}let cl=_33(((bb -(bj*0.6))/(bj*0.4)));
return(((bb<=aN)?1:Math.pow((aN / bb),dQ))*(1 -((cl*cl)*(3 -(2*cl)))));
}
}
function _39(ar,aq){{return Math.sqrt((((($at(ar,0)- $at(aq,0))*($at(ar,0)- $at(aq,0)))+(($at(ar,1)- $at(aq,1))*($at(ar,1)- $at(aq,1))))+(($at(ar,2)- $at(aq,2))*($at(ar,2)- $at(aq,2)))));
}
}
function _3a(S,T){{return Math.sqrt(((S*S)+(T*T)));
}
}
function _3b(dN){{return Math.pow(10,(((-12)*dN)/ 20));
}
}
function _3c(dT,dH,dI,i){let $7,$8,$9;{let dR,cX;const dS=(G,dV,dW,cc)=>{let $1,$2,$3,$4,$5,$6;{let aA=$at(dT.sounds,G);
let dx=(aA.place==="round");
let dU=(dx||(aA.place==="canopy"));
let B=(dx?dI:_3g(dT,aA,dV,(dW??new _m()),dI,dR,dH));
if((B==null)){return;
}let bG=((((aA.level*cc)*((($1=dW)==null?null:$1.loud)??1))*(dU?(dx?1:cX):_38(aA.near,aA.far,_39(B,dI),aA.steep)))*(aA.wind?_3k(i.clock):1));
if((bG<0.004)){return;
}let dN=(dU?(dX?0.75:0):_37(dH,dI,B));
let dY=(((!dX&&(dR>=0))&&!dU)&&(_3a(($at(B,0)- $at($at(dH.canopies,dR),0)),($at(B,2)- $at($at(dH.canopies,dR),2)))<$at($at(dH.canopies,dR),3)));
(bG=(bG*(_3b(dN)*(dY?(1 +(0.25*cX)):1))));
if((bG<0.004)){return;
}let dZ=(dU?0:(dX?0.12:(0.06 +((dY?0.3:0.1)*cX))));
ax.push(($2=new _n(),($2.sound=G),($2.spot=dV),($2.k=((($3=dW)==null?null:$3.k)??0n)),($2.stroke=(dW !=null)),($2.clip=aA.clip),($2.at=B),($2.loud=bG),($2.dull=dN),($2.wet=dZ),($2.start=((($4=dW)==null?null:$4.start)??0)),($2.pitch=((($5=dW)==null?null:$5.pitch)??1)),($2.take=((($6=dW)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_32(dH,dI),(dR=$7[0]),(cX=$7[1]));
let dX=$list(dH.rooms).some((v)=>((L)=>{{return L.Holds(dI);
}
})(v));
let ax=[];
{let G=0;
for(;(G<dT.sounds.length);(G=(G + 1|0))){let aA=$at(dT.sounds,G);
if((aA.walks !=null)){continue;
}let ea=dT.clips.get(aA.clip);
if(!Number.isNaN(aA.when)){let ak;let eb=(($8=i.evening,($8 !=null&&((ak=$8),true)))?(ak - aA.when):(-Infinity));
if(((eb>(-0.25))&&(eb<$at($at(ea.takes,0),1)))){dS(G,0,($9=new _m(),($9.k=BigInt(i.jumps)),($9.start=(i.clock - eb)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let dV=0;
for(;(dV<aA.Spots);(dV=(dV + 1|0))){if(ea.Loops){dS(G,dV,null,(_3h(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1)));
continue;
}
let ec=($most($list(ea.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let az of _3i(dT,G,dV,(i.clock - ec),(i.clock + 0.25),i)){{if(((az.start +($at($at(ea.takes,az.take),1)/ az.pitch))>i.clock)){dS(G,dV,az,1);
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
function _3d(ed,ar,aq,ee){{{let aG=(((((((Math.imul((ed>>>0),374761393)>>>0)^(Math.imul((ar>>>0),668265263)>>>0))>>>0)^(Math.imul((aq>>>0),1274126177)>>>0))>>>0)^(Math.imul((ee>>>0),1103515245)>>>0))>>>0);
(aG=(Math.imul(((aG ^(aG>>>15))>>>0),2246822519)>>>0));
(aG=(Math.imul(((aG ^(aG>>>13))>>>0),3266489917)>>>0));
return(((aG ^(aG>>>16))>>>0)/ 4294967296);
}
}
}
function _3e(A,R){let $1;{let ag=$at(A,0);
let ay=Infinity;
{let G=1;
for(;(G<A.length);(G=(G + 1|0))){let ar=$at(A,(G - 1|0));
let aq=$at(A,G);
let S=($at(aq,0)- $at(ar,0));
let at=($at(aq,1)- $at(ar,1));
let T=($at(aq,2)- $at(ar,2));
let ef=((S*S)+(T*T));
let g=_33((((($at(R,0)- $at(ar,0))*S)+(($at(R,2)- $at(ar,2))*T))/((ef===0)?1:ef)));
let Q=[($at(ar,0)+(S*g)),($at(ar,1)+(at*g)),($at(ar,2)+(T*g))];
let eg=_39(Q,R);
if((eg<ay)){($1=[Q,eg],(ag=$1[0]),(ay=$1[1]));
}}
}
return ag;
}
}
function _3f(A,R){{return _39(_3e(A,R),R);
}
}
function _3g(dT,aA,dV,cT,dI,dR,dH){{if((aA.at !=null)){return $at(aA.at,dV);
}if((aA.line !=null)){return _3e(aA.line,dI);
}if((aA.paths !=null)){let ar=$at($at(aA.paths,dV),0);
let aq=$at($at(aA.paths,dV),1);
return [($at(ar,0)+(($at(aq,0)- $at(ar,0))*cT.along)),($at(ar,1)+(($at(aq,1)- $at(ar,1))*cT.along)),($at(ar,2)+(($at(aq,2)- $at(ar,2))*cT.along))];
}
if((dR<0)){return null;
}let bN=$at(dH.canopies,dR);
if((aA.place !=="rim")){return [($at(bN,0)+(($at(dI,0)- $at(bN,0))*0.6)),$at(bN,1),($at(bN,2)+(($at(dI,2)- $at(bN,2))*0.6))];
}let bk=(Math.atan2(($at(dI,2)- $at(bN,2)),($at(dI,0)- $at(bN,0)))+(2.4*(_3j(dT.seed,BigInt(dR),cT.k,9)- 0.5)));
return [($at(bN,0)+(Math.cos(bk)*$at(bN,3))),($at(dI,1)- 1.4),($at(bN,2)+(Math.sin(bk)*$at(bN,3)))];
}
}
function _3h(eh,ei){{if((eh==null)){return 1;
}let aG=(((ei % 24)+ 24)% 24);
{let G=0;
for(;(G<eh.length);(G=(G + 1|0))){let ar=$at(eh,G);
let aq=$at(eh,$rem((G + 1|0),eh.length));
let ec=((($at(aq,0)- $at(ar,0))+ 24)% 24);
let ak=(((aG - $at(ar,0))+ 24)% 24);
if((ec===0)){(ec=24);
}if((ak<=ec)){return($at(ar,1)+((($at(aq,1)- $at(ar,1))*ak)/ ec));
}}
}
return 0;
}
}
function _3i(dT,G,dV,aa,aj,i){let $1,$2;{let aA=$at(dT.sounds,G);
let ej=[];
let aS=BigInt((Math.imul(G,97)+ dV|0));
let ek=(($1=aA.paths)==null?null:$at($1,dV));
let bc=((ek !=null)?(_39($at(ek,0),$at(ek,1))/ aA.pace):((aA.bout !=null)?$at(aA.bout,0):0));
let dx=((bc>0)?(bc +((aA.rests>=0)?aA.rests:$at(aA.bout,1))):0);
let cc=((_3h(aA.hours,i.hour)*((aA.wet !=null)?($at(aA.wet,0)+(($at(aA.wet,1)- $at(aA.wet,0))*i.wet)):1))*(aA.stirred?i.stirred:1));
let ba=(dT.clips.get(aA.clip).takes.length>>1);
let el=((aA.pitch !=null)?$at(aA.pitch,0):0.95);
let aF=((aA.pitch !=null)?$at(aA.pitch,1):1.06);
{let az=$l($dl(Math.floor((aa / aA.every)))- 1n);
for(;((Number(az)*aA.every)<=aj);(az=$l(az + 1n))){let em=((Number(az)+(aA.loose*_3j(dT.seed,aS,az,1)))*aA.every);
if(((em<aa)||(em>aj))){continue;
}let dw=0;
let en=_3j(dT.seed,aS,az,2);
if((dx>0)){let eo=(em +(dx*_3j(dT.seed,aS,0n,3)));
let ep=$dl(Math.floor((eo / dx)));
(dw=((eo -(Number(ep)*dx))/ bc));
if((dw>1)){continue;
}if((_3j(dT.seed,aS,ep,4)<0.5)){(dw=(1 - dw));
}(en=_3j(dT.seed,aS,ep,5));
}
if((en>=cc)){continue;
}ej.push(($2=new _m(),($2.spot=dV),($2.k=az),($2.start=em),($2.along=dw),($2.take=((ba>0)?(Math.imul(Number(BigInt.asIntN(32,(az&1n))),ba)+ $i(Math.floor((_3j(dT.seed,aS,az,6)*ba)))|0):0)),($2.pitch=(el +((aF - el)*_3j(dT.seed,aS,az,7)))),($2.loud=(0.72 +(0.28*_3j(dT.seed,aS,az,8)))),$2));
}
}
return ej;
}
}
function _3j(ed,ar,aq,ee){{return _3d(ed,Number(BigInt.asIntN(32,ar)),Number(BigInt.asIntN(32,aq)),ee);
}
}
function _3k(eq){{return((0.62 +(0.24*Math.sin(((eq*0.19)+(1.7*Math.sin((eq*0.037)))))))+(0.14*Math.sin(((eq*0.43)+ 2))));
}
}
function _3l(O){{return Math.abs(O);
}
}
function _3m(at,S){{return $f(Math.atan2(at,S));
}
}
function _3n(O){{return $f(Math.ceil(O));
}
}
function _3o(er,es,et){{if((er<es)){(er=es);
}else{if((er>et)){(er=et);
}}return er;
}
}
function _3p(er,es,et){{if((er<es)){(er=es);
}else{if((er>et)){(er=et);
}}return er;
}
}
function _3q(er){{if((er<0)){return 0;
}if((er>1)){return 1;
}return er;
}
}
function _3r(O){{return $f(Math.cos(O));
}
}
function _3s(ew,ev){{let eu=_43($f(ev - ew),360);
if((eu>180)){(eu=$f(eu - 360));
}return eu;
}
}
function _3t(ex){{return $f(Math.exp(ex));
}
}
function _3u(O){{return $f(Math.floor(O));
}
}
function _3v(er){{return((er<=0.040449999272823334)?$f(er / 12.920000076293945):_42($f($f(er + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _3w(ar,aq,er){{return((ar !==aq)?_3q($f($f(er - ar)/ $f(aq - ar))):0);
}
}
function _3x(ar,aq,g){{return $f(ar + $f($f(aq - ar)*_3q(g)));
}
}
function _3y(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _3z(ar,aq){{return((ar>aq)?ar:aq);
}
}
function _40(ar,aq){{return((ar<aq)?ar:aq);
}
}
function _41(ew,ev,ey){{return((_3l($f(ev - ew))<=ey)?ev:$f(ew + $f(_44($f(ev - ew))*ey)));
}
}
function _42(O,R){{return $f(Math.pow(O,R));
}
}
function _43(g,ez){{return _3o($f(g - $f(_3u($f(g / ez))*ez)),0,ez);
}
}
function _44(O){{return((O>=0)?1:(-1));
}
}
function _45(O){{return $f(Math.sin(O));
}
}
function _46(O){{return $f(Math.sqrt(O));
}
}
function _47(eA,eB){{return $f($f(eA.x*eB.x)+ $f(eA.y*eB.y));
}
}
function _48(ar,aq,g){{(g=_3q(g));
return new _p().$new($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)));
}
}
function _49(ar,bb){{return new _p().$new($f(ar.x*bb),$f(ar.y*bb));
}
}
function _4a(ar,aq){{return new _p().$new($f(ar.x + aq.x),$f(ar.y + aq.y));
}
}
function _4b(ar){{return new _p().$new((-ar.x),(-ar.y));
}
}
function _4c(ar,aq){{return new _p().$new($f(ar.x - aq.x),$f(ar.y - aq.y));
}
}
function _4d(ar,bb){{return new _p().$new($f(ar.x / bb),$f(ar.y / bb));
}
}
function _4e(){{return new _p().$new(0,0);
}
}
function _4f(eA,eB){{return $f($f($f(eA.x*eB.x)+ $f(eA.y*eB.y))+ $f(eA.z*eB.z));
}
}
function _4g(ar,aq,g){{(g=_3q(g));
return new _q().$new_Single_Single_Single($f(ar.x + $f($f(aq.x - ar.x)*g)),$f(ar.y + $f($f(aq.y - ar.y)*g)),$f(ar.z + $f($f(aq.z - ar.z)*g)));
}
}
function _4h(eC){{return $f(Math.sqrt($f($f($f(eC.x*eC.x)+ $f(eC.y*eC.y))+ $f(eC.z*eC.z))));
}
}
function _4i(ew,ev,eD){{let S=$f(ev.x - ew.x);
let at=$f(ev.y - ew.y);
let T=$f(ev.z - ew.z);
let bj=$f($f($f(S*S)+ $f(at*at))+ $f(T*T));
if(((bj===0)||((eD>=0)&&(bj<=$f(eD*eD))))){return ev;
}let eE=$f(Math.sqrt(bj));
return new _q().$new_Single_Single_Single($f(ew.x + $f($f(S / eE)*eD)),$f(ew.y + $f($f(at / eE)*eD)),$f(ew.z + $f($f(T / eE)*eD)));
}
}
function _4j(er){{let as_=_4h(er);
return((as_>9.999999747378752E-06)?_4o(er,as_):_4q());
}
}
function _4k(){{return new _q().$new_Single_Single_Single(0,(-1),0);
}
}
function _4l(ar,bb){{return new _q().$new_Single_Single_Single($f(ar.x*bb),$f(ar.y*bb),$f(ar.z*bb));
}
}
function _4m(ar,aq){{return new _q().$new_Single_Single_Single($f(ar.x + aq.x),$f(ar.y + aq.y),$f(ar.z + aq.z));
}
}
function _4n(ar,aq){{return new _q().$new_Single_Single_Single($f(ar.x - aq.x),$f(ar.y - aq.y),$f(ar.z - aq.z));
}
}
function _4o(ar,bb){{return new _q().$new_Single_Single_Single($f(ar.x / bb),$f(ar.y / bb),$f(ar.z / bb));
}
}
function _4p(){{return new _q().$new_Single_Single_Single(0,1,0);
}
}
function _4q(){{return new _q().$new_Single_Single_Single(0,0,0);
}
}
function _4r(dw,eG){{let dL=0;
let dM=(dw.length - 1|0);
{while((((dM - dL|0)>1))){let eF=((dL + dM|0)/ 2|0);
if(($at(dw,eF)<=eG)){(dL=eF);
}else{(dM=eF);
}}
}
let br=$f($at(dw,dM)- $at(dw,dL));
return [dL,((br>9.999999747378752E-06)?$f($f(eG - $at(dw,dL))/ br):0)];
}
}
function _4s(ar,aq){{return $f($f(_3y(ar,aq)+ 0.05000000074505806)/ $f(_40(ar,aq)+ 0.05000000074505806));
}
}
function _4t(A,d){let $1,$2;{let eH=new _s();
let ax=A.words;
let eI=A.wide;
let eJ=A.space;
let cH=(-eJ);
for(let eK of eI){{(cH=$f(cH + $f(eK + eJ)));
}}
let S=0;
let eL=(-1);
let bH=0;
let eM=0;
let eN=0;
let eO=0;
{let G=0;
for(;(G<ax.length);(G=(G + 1|0))){let eP=((G>0)&&_4w($at(ax,(G - 1|0))));
if(eP){(eM=(eM + 1|0));
}if((((eL<0)||($f($f(S + eJ)+ $at(eI,G))>d))||((eP&&(S>$f(d*0.44999998807907104)))&&(cH>$f(d*0.30000001192092896))))){if(((eL>=0)&&eP)){(eN=(eN + 1|0));
}(eL=(eL + 1|0));
eH.rows.push(0);
(S=(-eJ));
(eO=0);
}
(S=$f(S + eJ));
let eQ=((_19($at(ax,G))>0)?bH:_3z(0,(bH - 1|0)));
eH.parts.push(($1=new _v(),($1.row=eL),($1.word=eQ),($1.from=S),($1.to=$f(S + $at(eI,G))),$1));
if((A.advance==null)){(S=$f(S + $at(eI,G)));
}else{for(let bN of $chars($at(ax,G))){{eH.letters.push(($2=new _t(),($2.c=bN),($2.x=S),($2.row=eL),($2.word=eQ),($2.part=G),$2));
(S=$f(S + A.advance(bN)));
}
}
}$put(eH.rows,eL,S);
(cH=$f(cH - $f($at(eI,G)+ eJ)));
(eO=(eO + 1|0));
if((_19($at(ax,G))>0)){(bH=(bH + 1|0));
}}
}
(eH.lines=eH.rows.length);
for(let L of eH.rows){{(eH.wide=_3y(eH.wide,L));
}}
if((eH.lines>1)){(eH.uneven=$f($f(_3y(0,$f(0.550000011920929 - $f($back(eH.rows,1,$at)/ eH.wide)))+((eO<2)?0.30000001192092896:0))+(((eM>0)&&(eN===0))?0.25:0)));
}return eH;
}
}
function _4u(eG,bg,U){{let az=$at(_57,_3p(U,0,(_57.length - 1|0)));
return _3o($f($f(0.05999999865889549*az)/ $f($f(2*_3y(eG,0.10000000149011612))*bg)),_40($f(0.026000000536441803*az),0.05000000074505806),0.05000000074505806);
}
}
function _4v(eR,eS){{return _3y(0.004000000189989805,$f($f($f(eR + 0.05000000074505806)/ $at(_58,_3p(eS,0,(_58.length - 1|0))))- 0.05000000074505806));
}
}
function _4w(bH){let $1;{return($1=$back(bH,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _4x(bu,h){{return $f($f(h + $f($f(bu.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _4y(bN){{return $f($f($f(0.2125999927520752*bN.linear.r)+ $f(0.7152000069618225*bN.linear.g))+ $f(0.0722000002861023*bN.linear.b));
}
}
function _4z(bx,eT){let $1;{let eK=($1=new _u(),($1.words=bx.split($char(32)).filter((v)=>v)),($1.space=$f(eT(32)*1.100000023841858)),($1.advance=eT),$1);
(eK.wide=$made(eK.words.length,()=>0));
{let G=0;
for(;(G<eK.words.length);(G=(G + 1|0))){for(let bN of $chars($at(eK.words,G))){{$put(eK.wide,G,$f($at(eK.wide,G)+ eT(bN)));
}}
}}
return eK;
}
}
function _50(A,E){{const dS=(d)=>{{let aq=_4t(A,d);
if(((aq.wide<=$f(_3y(E,eU)+ 9.999999747378752E-05))&&!ax.some((v)=>((av)=>{{return((av.lines===aq.lines)&&(_3l($f(av.wide - aq.wide))<0.0010000000474974513));
}
})(v)))){ax.push(aq);
}return;
}
};
let ax=[];
let eU=0;
let ef=_4t(A,1000000).wide;
for(let eK of A.wide){{(eU=_3y(eU,eK));
}}
for(let eV of _59){{let cv=_3y(eU,_40(eV,E));
dS($f(cv + 0.0010000000474974513));
dS($f(_3y(eU,_40(cv,$f($f(ef / _3n($f(ef / cv)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return ax;
}
}
function _51(bu,E,eT){{return _50(_4z(bu,eT),E);
}
}
function _52(ar,aI){{let aA=0;
for(let aq of aI){{if(((_3l($f(ar.x - aq.x))<$f($f(ar.w + aq.w)- 9.999999974752427E-07))&&(_3l($f(ar.y - aq.y))<$f($f(ar.h + aq.h)- 9.999999974752427E-07)))){(aA=$f(aA + $f($f(ar.Over(aq)*aq.much)+ 9.999999974752427E-07)));
}}}
return aA;
}
}
function _53(ar,D,aq,aZ){let $1,$2,$3;{return(($f(ar - D)>=$f($f(aq + aZ)- 9.999999747378752E-06))?($1=new _x(),($1.s=1),($1.gap=_3y(0,$f($f($f(ar - D)- aq)- aZ))),$1):(($f(ar + D)<=$f($f(aq - aZ)+ 9.999999747378752E-06))?($2=new _x(),($2.s=(-1)),($2.gap=_3y(0,$f($f($f(aq - aZ)- ar)- D))),$2):($3=new _x(),($3.gap=$f($f(ar - aq)/ aZ)),$3)));
}
}
let _54=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _55=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _56=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _57=[1,1.2000000476837158,1.4500000476837158,1.75];
let _58=[10.5,13,17];
let _59=[5,6.5,8,9.5,11,13,15,17.5,20];
let _5a=new _p().$new(0.10000000149011612,0.12999999523162842);
let _5b=new _p().$new(0.12999999523162842,0.17000000178813934);
let _5c=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_19,Beats:_14,Seconds:_16};
export const TownHearing$={Most:12,Salted:97,Luck:_3d,ShareAt:_3h,Fall:_38,Cutoff:_35,CapOver:_32,OffLine:_3f,Strokes:_3i,Heard:_3c};
export const TownShape_Room$={make:(...a)=>new _h().$new(...a),fresh:()=>new _h()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _57;},get Contrast(){return _58;},Several_String_Single_FuncOfCharSingle:_51,Several_Line_Single:_50,Lasts:_4x,CapitalAt:_4u,LightOf:_4y,Against:_4s,Darkest:_4v};
export const WordsLaid_Line$={fresh:()=>new _u()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _5a;},get Skull(){return _5b;},fresh:()=>new _w()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _y().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _y()};
export const PersonTurns$={Soft:_23};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_30,fresh:()=>new _c()};
export const WalkedLine$={At:_4r};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_10,GivesTo:_z};
export const Color$={fresh:()=>new _o()};
export const Vector3$={fresh:()=>new _q()};
export const OneBody$={Numbers:_1c,Ladders:_1a};
export const LadderWalk$={fresh:()=>new _8()};
export const ClimbLine$={FeetOut:0.20000000298023224,make:(...a)=>new _4().$new(...a),fresh:()=>new _4()};
export const BodyState$={Long:1000,fresh:()=>new _2()};
export const OwnWalk$={RunsBy:_21,Strides:_22,Moves:_1z,Leaps:_1y,Bobs:_1x};
export const OwnWalk_Seen$={fresh:()=>new _b()};
export const OwnSwim$={Dived:0.05000000074505806,Judges:_1t,Sinks:_1w,RoofAt:_1u,Settles:_1v,Dry:_1s};
export const OwnFall$={Pushed:_1k,Staggers:_1l,Lies:_1j};
export const KnockedDown$={fresh:()=>new _6()};
export const OwnRest$={StandsUp:_1q,Rises:_1o,Looks:_1m,Settles:_1p,Takes:_1r,Lowers:_1n};
export const Rest$={SitEyes:0.7799999713897705,HeadAt:0.699999988079071,Wet:0.30000001192092896,Seated:_2c,Pace:_2b,EdgeAt:_27,CanLie:_26};
export const SailorSums$={Afloat:_2l};
export const OwnDive$={DeepEnough:_1f,OffLand:_1i,Begins:_1e,Falls:_1g,Glides:_1h};
export const TownStride$={Slope:55,make:(...a)=>new _l().$new(...a),fresh:()=>new _l()};
export const Vector2$={fresh:()=>new _p()};
export const CityMurmur$={fresh:()=>new _3()};
export const TownNow$={fresh:()=>new _f()};
export const TownShape$={fresh:()=>new _g()};
export const TownSounds$={fresh:()=>new _i()};
export const TownSounds_Clip$={fresh:()=>new _j()};
export const TownSounds_Sound$={fresh:()=>new _k()};
