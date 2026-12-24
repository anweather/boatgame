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
get Length(){let $1;{return($1=_5w(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))));
}
}
On(g){let $1;{return _5v(this.foot,_5u(this.Along,_4u(g,0,($1=_5w(this.head,this.foot),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z))))))));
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
Step(D,E,F,G,H,I,J,K,L,M){let $1;{let N=_2q(D,E,F,G,J,M);
(I=((0>I)?0:I));
if((N<=1)){if((this.Pace>1)){(this.Stopped=(((G>0)&&(E>=D))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(H !==0))){if(!this.Held){(this.Stopped=H);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(N - 1)*I)/ 3)),((N<$1)?N:$1)));
}}let O=(K +(this.Pace*I));
if(((this.Pace>1)&&(O>=L))){(O=L);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(O - K));
return O;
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
Forgets(P){{{let Q=(this.asked.length - 1|0);
for(;(Q>=0);(Q=(Q - 1|0))){if(($at(this.asked,Q)===P)){$removeAt(this.asked,Q);
}}}
}
}
KnowsAll(){{for(let P of this.sat){{if(!this.asked.includes(P)){this.asked.push(P);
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
Stands(U,V,W){{if(((((this.Now===1)&&(U||!_3x(W,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((U||(V<0))||(this.sinceAsked<60))){return;
}this.Shows(1,V,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(X,U,W,I){let $1,$2,$3,$4;{(I=((0>I)?0:I));
(this.sinceAsked=$f(this.sinceAsked + I));
let S=(-1);
let V=(-1);
let T=0;
{let Q=(this.sat.length - 1|0);
for(;(Q>=0);(Q=(Q - 1|0))){if(!_3x(W,$at(this.sat,Q))){if(_3y(W,$at(this.sat,Q))){(S=$at(this.sat,Q));
}this.Forgets($at(this.sat,Q));
$removeAt(this.sat,Q);
}
}}
for(let Y of W){{if(!Y.asks){(T=(T +(Y.told?101:100)|0));
continue;
}
if(!this.sat.includes(Y.id)){this.sat.push(Y.id);
}if(((V<0)&&!this.asked.includes(Y.id))){(V=Y.id);
}}
}
if(X){this.Sits(S,T);
}else{this.Stands(U,V,W);
}(this.Told=((!X&&(this.sat.length>0))&&(V<0)));
(this.upWas=(X?T:0));
(this.left=($1=$f(this.left - I),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(I / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(Z,I){let $1;{(this.holds=(Z?($1=$f(this.holds - I),((0>$1)?0:$1)):0));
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
Seats(D,aa,G,I){{let ab=((D>0)&&(aa>=D));
if((ab&&!this.Everybody)){(this.AtSea=(G>0));
}if(!ab){(this.AtSea=false);
}(this.SatFor=(ab?$f(this.SatFor +((0>I)?0:I)):0));
(this.Everybody=ab);
}
}
$new(){this.$new_Hurry_PassingTime(new _6(),new _d());
{}
return this;}
$new_Hurry_PassingTime(ac,ad){{(this.hurry=ac);
(this.passing=ad);
}
return this;}
StepAshore(D,aa,F,G,H,I,J,K,L){{return this.passing.Step(D,((this.AtSea||(this.hurry.Times>1))?0:aa),F,G,H,I,J,K,L,$f(4 + $f($f(8 - 4)*_4w($f($f(this.SatFor - 15)/ 15)))));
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
Step(ae,af,ag,ah,I){let $1,$2,$3;{(I=((0>I)?0:I));
let ai=(this.answered>0);
(this.answered=($1=$f(this.answered - I),((0>$1)?0:$1)));
if(!ae){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let aj=((!this.sat||(($2=_4y(this.yaw,ag),Math.abs($2))>8))||(Math.abs($f(this.pitch - ah))>8));
if(aj){(this.yaw=ag);
(this.pitch=ah);
}
(this.sat=true);
if(this.Roused){return false;
}if(ai){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + I));
if((((!aj||af)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((aj&&!af)?0:$f(this.Still + I)));
if((this.Still<(af?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _i{
constructor(){this.before=new _x();this.stand=new $Table();this.stepped=false;this.wished=new _x();}
Given(ak){let $1,$2,$3;{let al;let am=0;
if(($2=this.stand.read(ak,($1={v:null}),null),(al=$1.v),$2)){{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){(am=($3=$at(al.room,Q).given,((am>$3)?am:$3)));
}}
}return am;
}
}
Stand(ak,B,c){let $1,$2;{let al;if(((B==null)||(B.length===0))){this.stand.delete(ak);
return;
}
if(!($2=this.stand.read(ak,($1={v:null}),null),(al=$1.v),$2)){this.stand.set(ak,(al=new _k()));
}(al.at=B);
(al.faces=c);
if((al.room.length<B.length)){(al.room=$sized(al.room,B.length,()=>new _j(),true));
}}
}
Step(B,an,q,ao,ap){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return an;
}let aq=new _w().$new(an.x,an.z).magnitude;
let ar=((this.stepped&&(aq>9.999999747378752E-06))&&(new _w().$new($f(B.x - this.before.x),$f(B.z - this.before.z)).magnitude<$f(0.30000001192092896*new _w().$new(this.wished.x,this.wished.z).magnitude)));
let as_=null;
for(let al of this.stand.values()){{{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){let at=$at(al.room,Q);
if((at.met&&ar)){(at.stuck=$f(at.stuck + q));
if(((at.stuck>0.10000000149011612)&&!at.turned)){($1=[true,(-at.side|0),0],(at.turned=$1[0]),(at.side=$1[1]),(at.stuck=$1[2]));
}else{if((at.turned&&((as_??(as_=((ap==null)||ap(_5x(an,aq)))))===true))){(at.given=($2=$f(at.given + $f(q /((at.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!at.met){($3=[($4=$f(at.given - $f(q / 1.2000000476837158)),((0>$4)?0:$4)),0,(at.turned&&(at.given>0))],(at.given=$3[0]),(at.stuck=$3[1]),(at.turned=$3[2]));
}}(at.met=false);
}
}
}}
($5=[B,an,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let au=0;
for(;(au<2);(au=(au + 1|0))){for(let al of this.stand.values()){{{let Q=0;
for(;(Q<al.at.length);(Q=(Q + 1|0))){let at=$at(al.room,Q);
if((Math.abs($f($at(al.at,Q).y - B.y))>1.399999976158142)){continue;
}if((al.faces !=null)){let av=$at(al.faces,Q);
(an=_44(B,an,av.at,($6=$f($f(av.at.y - B.y)- ao),$7=at.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_4w($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*q),at));
}
(an=_44(B,an,$at(al.at,Q),$f(0.46000000834465027*_4w($f(2 - at.given))),$f(2*q),at));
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
Holds(aw){{let ax=this.Inside(aw);
return((((Math.abs($at(ax,0))<=$at(this.size,0))&&(Math.abs($at(ax,2))<=$at(this.size,2)))&&($at(ax,1)>=(-0.3)))&&($at(ax,1)<=$at(this.size,1)));
}
}
Inside(aw){{let ay=($at(aw,0)- $at(this.at,0));
let az=($at(aw,2)- $at(this.at,2));
return [((ay*this.cos)-(az*this.sin)),($at(aw,1)- $at(this.at,1)),((ay*this.sin)+(az*this.cos))];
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
$new_Single_Single_Single_Single(at,aT,aU,aV){{(this.r=at);
(this.g=aT);
(this.b=aU);
(this.a=aV);
}
return this;}
get linear(){let $1,$2,$3;{return new _u().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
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
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _w();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let aX=this.magnitude;
if((aX>9.999999747378752E-06)){this.$set(_5l(this.$copy(),aX));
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
Apart(aZ){let $1,$2;{let aV=($1=$f($f(Math.abs($f(this.x - aZ.x))- this.w)- aZ.w),((0>$1)?0:$1));
let aU=($2=$f($f(Math.abs($f(this.y - aZ.y))- this.h)- aZ.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(aV*aV)+ $f(aU*aU))));
}
}
In(ba){{return(($f(Math.abs(this.x)- this.w)<$f(ba*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(aZ){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(aZ.x + aZ.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(aZ.x - aZ.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(aZ.y + aZ.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(aZ.y - aZ.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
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
Best(ab,bb,U){let $1,$2,$3,$4;{$sorts(ab,((aV,aU)=>{{return $less(aV[0],aU[0]);
}
}));
let bc=Infinity;
{let Q=0;
for(;((Q<ab.length)&&(Q<10));(Q=(Q + 1|0))){let B,aU,bd,be;let bf=$f($at(ab,Q)[0] +((($1=U)==null?null:$1($at(ab,Q)[1]))??0));
if((bf>=bc)){continue;
}(bc=bf);
($2=$at(ab,Q),(B=$2[1]),(aU=$2[2]),(bd=$2[3]),(be=$2[4]));
($3=[aU,bd,be],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_6c(B.x,B.w,bb.x,bb.w),_6c(B.y,B.h,bb.y,bb.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(A,bg,bh,bb,bi,bj,U){let $1;{let ab=[];
for(let aU of _69(A,$f($f($f($f(bh.aspect - 0.07999999821186066)*bg)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let bd of _6l){{let al,bk;if(((bd<1)&&($f(bj*bd)<0.025974001735448837))){continue;
}($1=this.Sized(aU,bj,bd,bg,bh.aspect),(al=$1[0]),(bk=$1[1]));
this.Weigh(ab,aU,al,bk,bd,bb,bi,bh.aspect);
}
}
}}
this.Best(ab,bb,U);
}
}
Hang(al,bk,bh,bl,c,q){let $1,$2,$3,$4,$5,$6,$7;{let bb=bh.Box(bl.at,_6k,bl.size);
if((!this.placed||(this.aspect !==bh.aspect))){let ab=[];
this.Weigh(ab,null,al,bk,1,bb,c,bh.aspect);
if((ab.length===0)){return null;
}this.Best(ab,bb,null);
(this.aspect=bh.aspect);
}
let bm=this.Keep(new _w().$new(($1=this.x,$2=bb.x,$3=bb.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + al)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=bb.y,$6=bb.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bk)+ $4.gap))):$f($5 + $f($4.gap*$6))))),al,bk,bb,c,bh.aspect);
(this.pos=(this.placed?_5g(this.pos,bm,$f(1 - $f(Math.exp($f((-5)*q))))):bm));
(this.placed=true);
let B=this.Keep(this.pos,al,bk,bb,c,bh.aspect);
return($7=new _y(),($7.x=B.x),($7.y=B.y),($7.w=al),($7.h=bk),($7.ahead=bb.ahead),($7.far=bb.far),($7.much=1),$7);
}
}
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
}}
}
}}
return aM;
}
}
PlaceLine(A,bg,bh,bl,c,aA,q,U){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let al,bk,bt;(this.head=((this.placed&&(($1=_5w(bl.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_5o(this.head,bl.at,$f(1 - $f(Math.exp($f((-9)*q))))):bl.at));
let bb=bh.Box(this.head,_6k,bl.size);
let bi=c;
let bu=bh.Box(bl.at,_6j,$f(bl.size*1.1200000047683716));
(bu.much=3);
if((($f(Math.abs(bu.x)- bu.w)<$f(bh.aspect*0.5))&&($f(Math.abs(bu.y)- bu.h)<0.5))){bi.push(bu.$copy());
}let bj=($2=$at(_6g,_4v(aA,0,(_6g.length - 1|0))),_4u($f($f(0.05999999865889549*$2)/ $f($f(2*($3=bb.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*bh.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==bh.aspect))||(this.size !==aA))){this.Choose(A,bg,bh,bb,bi,bj,U);
}($5=[aA,bh.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,bj,this.share,bg,bh.aspect),(al=$6[0]),(bk=$6[1]),(bt=$6[2]));
(this.em=bt);
let bm=this.Keep(new _w().$new(($7=this.x,$8=bb.x,$9=bb.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + al)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=bb.y,$12=bb.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bk)+ $10.gap))):$f($11 + $f($10.gap*$12))))),al,bk,bb,bi,bh.aspect);
if(!this.placed){(this.pos=bm);
}(this.placed=true);
let bv=((_5k(bm,this.pos).magnitude<0.029999999329447746)?bm:_5g(this.pos,bm,$f(1 - $f(Math.exp($f((-14)*q))))));
(this.pos=this.Keep(bv,al,bk,bb,bi,bh.aspect));
return($13=new _y(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=al),($13.h=bk),($13.ahead=bb.ahead),($13.far=bb.far),($13.much=1),$13);
}
}
Rooms(al,bk,bb,bi,ba,bw){let $1;{let Y;const bx=(aY)=>{{this.xs.push(_4u(aY,(-bn),bn));
return;
}
};
const by=(aY)=>{{this.ys.push(_4u(aY,(-bo),bo));
return;
}
};
const bz=(aU)=>{{{let be=(-1);
for(;(be<2);(be=(be + 2|0))){bx($f(aU.x + $f($f(be)*$f($f(aU.w + al)+ 0.012000000104308128))));
by($f(aU.y + $f($f(be)*$f($f(aU.h + bk)+ 0.012000000104308128))));
}
}
return;
}
};
let bn=$f($f($f(ba*0.5)- 0.03999999910593033)- al);
let bo=$f(0.46000000834465027 - bk);
(this.xs.length=0);
(this.ys.length=0);
if(((bn<0)||(bo<0))){return;
}bz(bb);
bx(bb.x);
by($f(bb.y - $f(0.6000000238418579*bb.h)));
by(bb.y);
by($f(bb.y + $f(0.5*bb.h)));
for(let aU of bi){{bz(aU);
}}
if(($1=bw,($1 !=null&&((Y=$1),true)))){bx(Y.x);
by(Y.y);
}
{let bd=(-2);
for(;(bd<3);(bd=(bd + 1|0))){bx($f($f($f(bd)*0.5)*bn));
by($f($f($f(bd)*0.5)*bo));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(aU,bj,bd,bg,ba){let $1,$2,$3;{let bt=$f(($3=($1=$f(bj*bd),$2=$f($f($f(ba - 0.07999999821186066)/ $f(aU.wide + $f(2*this.hem)))*bg),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ bg);
return [$f($f($f(aU.wide*0.5)+ this.hem)*bt),$f($f($f($f($f(aU.lines)*1.2400000095367432)*0.5)+ this.hem)*bt),bt];
}
}
Weigh(ab,aU,al,bk,bd,bb,bi,ba){let $1,$2,$3;{this.Rooms(al,bk,bb,bi,ba,null);
for(let bq of this.xs){{for(let br of this.ys){{let B=($1=new _y(),($1.x=bq),($1.y=br),($1.w=al),($1.h=bk),($1.ahead=bb.ahead),($1.far=bb.far),$1);
let bs=_6b(B,bi);
let be=(($f(bq - al)>=$f(bb.x + bb.w))?1:(($f(bq + al)<=$f(bb.x - bb.w))?(-1):0));
let aF=($f(br + bk)<=$f(bb.y - $f(bb.h*0.5)));
let bp=(bb.far<1.7000000476837158);
let bf=$f($f($f($f($f($f($f($f($f($f($f(bs*4000)+((bs>0)?60:0))+ $f(B.Apart(bb)*7))+ $f(($2=$f($f(2*al)- $f(ba*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((aU==null)?0:$f($f($f(($3=(aU.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(aU.uneven*0.30000001192092896))))+ $f($f(1 - bd)*3))+((be !==0)?$f(Math.abs($f(br - bb.y))*0.800000011920929):(aF?0.1599999964237213:0.10000000149011612)))+(((bp&&(be===0))&&!aF)?6:0))+(((bp&&(be !==0))&&($f(br - bk)>bb.y))?2:0))-(((be !==0)&&(((bb.x>0)?(-1):1)===be))?0.05000000074505806:0))+ $f(Math.abs(bq)*0.05000000074505806));
ab.push([bf,B,aU,bd,be]);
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
At(bA,aU,bB){{return((this.s !==0)?$f(aU + $f($f(this.s)*$f($f(bB + bA)+ this.gap))):$f(aU + $f(this.gap*bB)));
}
}
}
class _15{
constructor(){this.ahead=new _x();this.aspect=0;this.eye=new _x();this.right=new _x();this.tall=0;this.up=new _x();}
$copy(){const o=new _15();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(B,bA,aA){let $1,$2,$3,$4,$5;{let bC=_5w(B,this.eye);
let bD=_5n(bC,this.ahead);
let ay=_5n(bC,this.right);
let aW=_5n(bC,this.up);
let bd=$f(aA / $f($f(2*this.tall)*($1=$f(bD - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let aU=($2=new _y(),($2.w=$f(bA.x*bd)),($2.h=$f(bA.y*bd)),($2.ahead=bD),($2.far=$f(Math.sqrt($f($f($f(bC.x*bC.x)+ $f(bC.y*bC.y))+ $f(bC.z*bC.z))))),($2.much=1),$2);
if((bD>0.11999999731779099)){($3=[$f(ay / $f($f(bD*2)*this.tall)),$f(aW / $f($f(bD*2)*this.tall))],(aU.x=$3[0]),(aU.y=$3[1]));
}else{($4=[((ay<0)?(-9):9),_4u($f(aW / $f($f(($5=Math.abs(ay),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(aU.x=$4[0]),(aU.y=$4[1]));
}return aU;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bE,bF,bG,T,bH,ba){let $1;{($1=[bE,bF,bG,T,bH,ba],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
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
}}
}
}}
return null;
}
}
function _1a(B,bP,bQ,bN){{let O=new _w().$new($f(bN.x - B.x),$f(bN.z - B.z));
let bR=O.magnitude;
if(((((bR>2.3499999046325684)||(Math.abs($f(bN.y - B.y))>1.600000023841858))||(_5f(O,bP)<=0))||(Math.abs($f($f(O.x*bP.y)- $f(O.y*bP.x)))>=0.8999999761581421))){return 1;
}return _4w($f($f($f(bR - 1.2000000476837158)- $f(bQ*0.029999999329447746))/ 0.5499999523162842));
}
}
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
}
};
let bY=[];
let g=Y.before;
let bX=0;
{let bd=0;
for(;(bd<$i(Y.lead));(bd=(bd + 1|0))){let bZ=bW();
bY.push(($2=new _b(),($2.at=g),($2.seconds=bZ),($2.pitch=bU),($2.loud=$f(Y.loud*0.5)),$2));
(g=$f(g + bZ));
}
}
if((Y.lead>0)){(g=$f(g + Y.leadGap));
}let ca=_1h(bT);
let cb=0;
{let cc=0;
for(;(cc<ca.length);(cc=(cc + 1|0))){let cd,ce;($3=$at(ca,cc),(cd=$3[0]),(ce=$3[1]));
let cf=0;
for(let al of cd){{(cf=(cf + _1j(al)|0));
}}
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
}
}
(cb=(cb + 1|0));
if((cg<(cd.length - 1|0))){(g=$f(g + Y.wordGap));
if(_47($at(cd,cg))){(g=$f(g + Y.afterNumber));
}}
}
}
if((cc<(ca.length - 1|0))){(g=$f(g + Y.sentenceGap));
}}
}
return bY;
}
}
function _1f(cn){{return Murmur_smallWords.has($trim($lower(cn),[46,44,63,33,59,58,39]));
}
}
function _1g(bY){let $1;{return((bY.length===0)?0:($1=$at(bY,(bY.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _1h(co){{let ab=[];
let bT=[];
for(let cp of co.split($char(32))){{if((cp.length===0)){continue;
}if((_1j(cp)>0)){bT.push(cp);
}let cq=$code(cp,(cp.length - 1|0));
if((((cq===46)||(cq===63))||(cq===33))){if((bT.length>0)){ab.push([bT,(cq===63)]);
}(bT=[]);
}
}
}
if((bT.length>0)){ab.push([bT,false]);
}return ab;
}
}
function _1i(cn){{let ab=[];
for(let cr of $lower(cn).split($char(45))){{let bm=_1j(cr);
let aE=ab.length;
let cs=32;
let e=32;
for(let ct of $chars(cr)){{if(!$letter(ct)){continue;
}if(("aeiouy".indexOf($char(ct))<0)){(cs=ct);
}else{if(("aeiouy".indexOf($char(e))<0)){if(((ab.length - aE|0)<bm)){ab.push([cs,ct]);
}(cs=32);
}
}(e=ct);
}
}
{while((((ab.length - aE|0)<bm))){ab.push([cs,101]);
}}
}
}
return ab;
}
}
function _1j(cn){{let bX=0;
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
}(bX=(bX + Math.max(1,cu)|0));
}
}
return bX;
}
}
function _1k(cy){{let aw=new _8();
if(!cy){return aw;
}let av=new _0();
(aw.up=av.ladderUp);
(aw.upLaden=av.ladderUpLaden);
(aw.downTimesAsFast=av.ladderDownTimesAsFast);
(aw.pullsAtEachRung=av.ladderPullsAtEachRung);
return aw;
}
}
function _1l(bg,cz){{return $f($f(4*bg)/ cz);
}
}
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
}
}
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
}}}
return false;
}
}
function _3y(W,P){{for(let Y of W){{if((Y.id===P)){return true;
}}}
return false;
}
}
function _3z(ey){{return $f(4 + $f($f(8 - 4)*_4w($f($f(ey - 15)/ 15))));
}
}
function _40(ez){{return((ez&8)!==0);
}
}
function _41(eA,X,eB,eC){{return(((eA|(X?8:0))|(eB?16:0))|(eC?32:0));
}
}
function _42(ez){{return((ez&32)!==0);
}
}
function _43(ez){{return((ez&16)!==0);
}
}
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
}
}
function _45(eM){{return $f(0.46000000834465027*_4w($f(2 - eM)));
}
}
function _46(T,eM){let $1,$2,$3,$4;{let eN=$f(Math.sqrt(($1=$f(0.5625 - $f(T*T)),((0>$1)?0:$1))));
let eO=$f(0.5600000023841858*($2=$f(eN / 0.75),((1<$2)?1:$2)));
return((eM<=1)?($3=$f($f(eN + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(eO - $3)*_4w(eM)))):$f(eO*($4=$f(2 - eM),((0>$4)?0:$4))));
}
}
function _47(cn){{let al=$lower($trim(cn,[46,44,63,33,59,58]));
for(let cr of al.split($char(45))){{if(((cr.length>0)&&((((_6e.indexOf(cr)>0)||(_6f.indexOf(cr)>1))||(cr==="hundred"))||(cr==="thousand")))){return true;
}}}
return false;
}
}
function _48(eP,eQ){let $1,$2,$3;{let aM=(-1);
let dY=0;
{let Q=0;
for(;(Q<eP.canopies.length);(Q=(Q + 1|0))){let ct=$at(eP.canopies,Q);
if(($at(ct,1)<($at(eQ,1)+ 1))){continue;
}let cY=Math.max(0,Math.min(1,((1.25 -(($1=($at(ct,0)- $at(eQ,0)),$2=($at(ct,2)- $at(eQ,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(ct,3)))/ 0.65)));
if((cY>dY)){($3=[Q,cY],(aM=$3[0]),(dY=$3[1]));
}}
}
return [aM,dY];
}
}
function _49(aY){{return Math.max(0,Math.min(1,aY));
}
}
function _4a(at,aV,aU,eR,eS){let $1;{let aw=at.Inside(aV);
let ax=at.Inside(aU);
($1=[0,1],(eR.v=$1[0]),(eS.v=$1[1]));
{let Q=0;
for(;(Q<3);(Q=(Q + 1|0))){let eT=((Q===1)?(-0.3):(-$at(at.size,Q)));
let eU=$at(at.size,Q);
let bC=($at(ax,Q)- $at(aw,Q));
if((Math.abs(bC)<1E-06)){if((($at(aw,Q)<eT)||($at(aw,Q)>eU))){return false;
}continue;
}
let be=((eT - $at(aw,Q))/ bC);
let g=((eU - $at(aw,Q))/ bC);
(eR.v=Math.max(eR.v,Math.min(be,g)));
(eS.v=Math.min(eS.v,Math.max(be,g)));
}
}
return(eR.v<eS.v);
}
}
function _4b(eV){{return(16000*Math.pow(0.02812499925494194,eV));
}
}
function _4c(at,aw){{let aM=9;
for(let bC of at.doors){{(aM=Math.min(aM,_4f(bC,aw)));
}}
return aM;
}
}
function _4d(eP,eQ,B){let $1,$2,$3;{let eW=0;
for(let at of eP.rooms){{let eR,eS;if(!($3=_4a(at,eQ,B,($1={v:null}),($2={v:null})),(eR=$1.v),(eS=$2.v),$3)){continue;
}for(let g of [eR,eS]){{if(((g<=0)||(g>=1))){continue;
}let eX=_4c(at,[($at(eQ,0)+(($at(B,0)- $at(eQ,0))*g)),($at(eQ,1)+(($at(B,1)- $at(eQ,1))*g)),($at(eQ,2)+(($at(B,2)- $at(eQ,2))*g))]);
if(at.Holds(eQ)){(eX=Math.min(eX,_4c(at,eQ)));
}(eW=(eW +(0.35 +(0.65*Math.max(0,Math.min(1,((eX - 0.8)/ 2.6)))))));
}
}
if(((eW*0.75)>=1)){return 1;
}}
}
return(eW*0.75);
}
}
function _4e(bp,bR,bC,cE){{if((bC>=bR)){return 0;
}let de=Math.max(0,Math.min(1,((bC -(bR*0.6))/(bR*0.4))));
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
return;
}
};
($10=_48(eP,eQ),(eZ=$10[0]),(dY=$10[1]));
let fe=$list(eP.rooms).some((v)=>((at)=>{{return at.Holds(eQ);
}
})(v));
let ab=[];
{let Q=0;
for(;(Q<eY.sounds.length);(Q=(Q + 1|0))){let be=$at(eY.sounds,Q);
if((be.walks !=null)){continue;
}let fh=eY.clips.get(be.clip);
if(!Number.isNaN(be.when)){let aO;let fi=(($11=i.evening,($11 !=null&&((aO=$11),true)))?(aO - be.when):(-Infinity));
if(((fi>(-0.25))&&(fi<$at($at(fh.takes,0),1)))){fa(Q,0,($12=new _s(),($12.k=BigInt(i.jumps)),($12.start=(i.clock - fi)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
{let fc=0;
for(;(fc<((($13=be.at)==null?null:$13.length)??((($14=be.paths)==null?null:$14.length)??1)));(fc=(fc + 1|0))){if((fh.takes==null)){fa(Q,fc,null,(_4n(be.hours,i.hour)*((be.wet !=null)?($at(be.wet,0)+(($at(be.wet,1)- $at(be.wet,0))*i.wet)):1)));
continue;
}
let fj=($most($list(fh.takes),((g)=>{{return $at(g,1);
}
}))*1.3);
for(let bd of _4o(eY,Q,fc,(i.clock - fj),(i.clock + 0.25),i)){{if(((bd.start +($at($at(fh.takes,bd.take),1)/ bd.pitch))>i.clock)){fa(Q,fc,bd,1);
}}}
}
}
}
}
return $list($list($then($order(ab,((aY)=>{{return aY.loud;
}
}),-1),((aY)=>{{return aY.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _4j(fk,aV,aU,fl){{{let bk=(((((((Math.imul((fk>>>0),374761393)>>>0)^(Math.imul((aV>>>0),668265263)>>>0))>>>0)^(Math.imul((aU>>>0),1274126177)>>>0))>>>0)^(Math.imul((fl>>>0),1103515245)>>>0))>>>0);
(bk=(Math.imul(((bk ^(bk>>>15))>>>0),2246822519)>>>0));
(bk=(Math.imul(((bk ^(bk>>>13))>>>0),3266489917)>>>0));
return(((bk ^(bk>>>16))>>>0)/ 4294967296);
}
}
}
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
}}
}
return aM;
}
}
function _4l(A,aw){{return _4f(_4k(A,aw),aw);
}
}
function _4m(eY,be,fc,dW,eQ,eZ,eP){{if((be.at !=null)){return $at(be.at,fc);
}if((be.line !=null)){return _4k(be.line,eQ);
}if((be.paths !=null)){let aV=$at($at(be.paths,fc),0);
let aU=$at($at(be.paths,fc),1);
return [($at(aV,0)+(($at(aU,0)- $at(aV,0))*dW.along)),($at(aV,1)+(($at(aU,1)- $at(aV,1))*dW.along)),($at(aV,2)+(($at(aU,2)- $at(aV,2))*dW.along))];
}
if((eZ<0)){return null;
}let ct=$at(eP.canopies,eZ);
if((be.place !=="rim")){return [($at(ct,0)+(($at(eQ,0)- $at(ct,0))*0.6)),$at(ct,1),($at(ct,2)+(($at(eQ,2)- $at(ct,2))*0.6))];
}let bP=(Math.atan2(($at(eQ,2)- $at(ct,2)),($at(eQ,0)- $at(ct,0)))+(2.4*(_4p(eY.seed,BigInt(eZ),dW.k,9)- 0.5)));
return [($at(ct,0)+(Math.cos(bP)*$at(ct,3))),($at(eQ,1)- 1.4),($at(ct,2)+(Math.sin(bP)*$at(ct,3)))];
}
}
function _4n(fo,fp){{if((fo==null)){return 1;
}let bk=(((fp % 24)+ 24)% 24);
{let Q=0;
for(;(Q<fo.length);(Q=(Q + 1|0))){let aV=$at(fo,Q);
let aU=$at(fo,$rem((Q + 1|0),fo.length));
let fj=((($at(aU,0)- $at(aV,0))+ 24)% 24);
let aO=(((bk - $at(aV,0))+ 24)% 24);
if((fj===0)){(fj=24);
}if((aO<=fj)){return($at(aV,1)+((($at(aU,1)- $at(aV,1))*aO)/ fj));
}}
}
return 0;
}
}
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
}
if((fu>=cY)){continue;
}fq.push(($2=new _s(),($2.spot=fc),($2.k=bd),($2.start=ft),($2.along=eG),($2.take=((bA>0)?(Math.imul(Number(BigInt.asIntN(32,(bd&1n))),bA)+ $i(Math.floor((_4p(eY.seed,bu,bd,6)*bA)))|0):0)),($2.pitch=(fs +((bg - fs)*_4p(eY.seed,bu,bd,7)))),($2.loud=(0.72 +(0.28*_4p(eY.seed,bu,bd,8)))),$2));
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
function _4r(av){{return Math.abs(av);
}
}
function _4s(aW,ay){{return $f(Math.atan2(aW,ay));
}
}
function _4t(av){{return $f(Math.ceil(av));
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
function _4x(av){{return $f(Math.cos(av));
}
}
function _4y(fB,fC){let $1;{let fD=($1=$f(fC - fB),_4u($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((fD>180)){(fD=$f(fD - 360));
}return fD;
}
}
function _4z(fE){{return $f(Math.exp(fE));
}
}
function _50(av){{return $f(Math.floor(av));
}
}
function _51(fy){{return((fy<=0.040449999272823334)?$f(fy / 12.920000076293945):$f(Math.pow($f($f(fy + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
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
function _57(fB,fC,fF){{return((Math.abs($f(fC - fB))<=fF)?fC:$f(fB + $f((($f(fC - fB)>=0)?1:(-1))*fF)));
}
}
function _58(av,aw){{return $f(Math.pow(av,aw));
}
}
function _59(g,cA){{return _4u($f(g - $f($f(Math.floor($f(g / cA)))*cA)),0,cA);
}
}
function _5a(av){{return((av>=0)?1:(-1));
}
}
function _5b(av){{return $f(Math.sin(av));
}
}
function _5c(av){{return $f(Math.sqrt(av));
}
}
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
}
}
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
}}
}
let bZ=$f($at(eG,eU)- $at(eG,eT));
return [eT,((bZ>9.999999747378752E-06)?$f($f(gf - $at(eG,eT))/ bZ):0)];
}
}
function _61(aV,aU){{return $f($f(((aV>aU)?aV:aU)+ 0.05000000074505806)/ $f(((aV<aU)?aV:aU)+ 0.05000000074505806));
}
}
function _62(A,d){let $1,$2,$3,$4,$5;{let gh=new _z();
let ab=A.words;
let gi=A.wide;
let gj=A.space;
let cT=(-gj);
for(let gk of gi){{(cT=$f(cT + $f(gk + gj)));
}}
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
}
(ay=$f(ay + gj));
let gq=((_1j($at(ab,Q))>0)?cn:($1=(cn - 1|0),((0>$1)?0:$1)));
gh.parts.push(($2=new _12(),($2.row=gl),($2.word=gq),($2.from=ay),($2.to=$f(ay + $at(gi,Q))),$2));
if((A.advance==null)){(ay=$f(ay + $at(gi,Q)));
}else{for(let ct of $chars($at(ab,Q))){{gh.letters.push(($3=new _10(),($3.c=ct),($3.x=ay),($3.row=gl),($3.word=gq),($3.part=Q),$3));
(ay=$f(ay + A.advance(ct)));
}
}
}$put(gh.rows,gl,ay);
(cT=$f(cT - $f($at(gi,Q)+ gj)));
(go=(go + 1|0));
if((_1j($at(ab,Q))>0)){(cn=(cn + 1|0));
}}
}
(gh.lines=gh.rows.length);
for(let at of gh.rows){{(gh.wide=($4=gh.wide,(($4>at)?$4:at)));
}}
if((gh.lines>1)){(gh.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(gh.rows,1,$at)/ gh.wide)),((0>$5)?0:$5))+((go<2)?0.30000001192092896:0))+(((gm>0)&&(gn===0))?0.25:0)));
}return gh;
}
}
function _63(gf,bH,aA){let $1;{let bd=$at(_6g,_4v(aA,0,(_6g.length - 1|0)));
return _4u($f($f(0.05999999865889549*bd)/ $f($f(2*((gf>0.10000000149011612)?gf:0.10000000149011612))*bH)),($1=$f(0.026000000536441803*bd),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _64(gr,gs){let $1;{return($1=$f($f($f(gr + 0.05000000074505806)/ $at(_6h,_4v(gs,0,(_6h.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _65(cn){let $1;{return($1=$back(cn,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _66(bT,h){{return $f($f(h + $f($f(bT.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _67(ct){{return $f($f($f(0.2125999927520752*ct.linear.r)+ $f(0.7152000069618225*ct.linear.g))+ $f(0.0722000002861023*ct.linear.b));
}
}
function _68(cd,gt){let $1;{let gk=($1=new _11(),($1.words=cd.split($char(32)).filter((v)=>v)),($1.space=$f(gt(32)*1.100000023841858)),($1.advance=gt),$1);
(gk.wide=$made(gk.words.length,()=>0));
{let Q=0;
for(;(Q<gk.words.length);(Q=(Q + 1|0))){for(let ct of $chars($at(gk.words,Q))){{$put(gk.wide,Q,$f($at(gk.wide,Q)+ gt(ct)));
}}
}}
return gk;
}
}
function _69(A,am){let $1,$2,$3;{const fa=(d)=>{{let aU=_62(A,d);
if(((aU.wide<=$f(((am>gu)?am:gu)+ 9.999999747378752E-05))&&!ab.some((v)=>((aZ)=>{{return((aZ.lines===aU.lines)&&(Math.abs($f(aZ.wide - aU.wide))<0.0010000000474974513));
}
})(v)))){ab.push(aU);
}return;
}
};
let ab=[];
let gu=0;
let fm=_62(A,1000000).wide;
for(let gk of A.wide){{(gu=((gu>gk)?gu:gk));
}}
for(let N of _6i){{let do_=($1=((N<am)?N:am),((gu>$1)?gu:$1));
fa($f(do_ + 0.0010000000474974513));
fa($f(($3=($2=$f($f(fm / $f(Math.ceil($f(fm / do_))))*1.1200000047683716),((do_<$2)?do_:$2)),((gu>$3)?gu:$3))+ 0.0010000000474974513));
}
}
return ab;
}
}
function _6a(bT,am,gt){{return _69(_68(bT,gt),am);
}
}
function _6b(aV,bi){{let be=0;
for(let aU of bi){{if(((Math.abs($f(aV.x - aU.x))<$f($f(aV.w + aU.w)- 9.999999974752427E-07))&&(Math.abs($f(aV.y - aU.y))<$f($f(aV.h + aU.h)- 9.999999974752427E-07)))){(be=$f(be + $f($f(aV.Over(aU)*aU.much)+ 9.999999974752427E-07)));
}}}
return be;
}
}
function _6c(aV,al,aU,bB){let $1,$2,$3,$4,$5;{return(($f(aV - al)>=$f($f(aU + bB)- 9.999999747378752E-06))?($1=new _14(),($1.s=1),($1.gap=($2=$f($f($f(aV - al)- aU)- bB),((0>$2)?0:$2))),$1):(($f(aV + al)<=$f($f(aU - bB)+ 9.999999747378752E-06))?($3=new _14(),($3.s=(-1)),($3.gap=($4=$f($f($f(aU - bB)- aV)- al),((0>$4)?0:$4))),$3):($5=new _14(),($5.gap=$f($f(aV - aU)/ bB)),$5)));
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
