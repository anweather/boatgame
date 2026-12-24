// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
const $round=(v)=>{const r=Math.round(v);return Math.abs(v % 1)===0.5&&r % 2 !==0?r - 1:r;};
const $at=(a,i)=>(i>=0&&i<a.length?a[i]:$throw('ArgumentOutOfRangeException'));
const $put=(a,i,v)=>(i>=0&&i<a.length?(a[i]=v):$throw('ArgumentOutOfRangeException'));
const $made=(n,one)=>{const a=new Array(n);for(let i=0;i<n;i++)a[i]=one();return a;};
const $copy=(o)=>(Array.isArray(o)?o.slice():o===null?null:o.$copy());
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
}let l=((i&&(e>9.999999747378752E-05))?_2f($f($f(g - b.side)/ e),(-2),2):0);
this.loads.push(($9=new _2(),($9.along=f),($9.side=g),($9.sideways=l),($9.lands=(j>0)),$9));
}
}
}
class _1{
constructor(){this.high=0;this.landed=0;this.side=0;}
$copy(){const o=new _1();o.high=this.high;o.landed=this.landed;o.side=this.side;return o;}
$set(o){this.high=o.high;this.landed=o.landed;this.side=o.side;}
}
class _2{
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
constructor(){}
}
class _8{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _9{
constructor(){this.Held=false;this.Moved=0;this.Pace=1;this.Stopped=0;}
Step(m,n,o,p,q,r,s,t,u,v){let $1;{let w=_1b(m,n,o,p,s,v);
(r=((0>r)?0:r));
if((w<=1)){if((this.Pace>1)){(this.Stopped=(((p>0)&&(n>=m))?2:1));
}(this.Held=false);
(this.Pace=1);
}
else{if((this.Held||(q !==0))){if(!this.Held){(this.Stopped=q);
}(this.Held=true);
(this.Pace=1);
}
else{(this.Pace=($1=$f(this.Pace + $f($f($f(w - 1)*r)/ 3)),((w<$1)?w:$1)));
}}let x=(t +(this.Pace*r));
if(((this.Pace>1)&&(x>=u))){(x=u);
(this.Stopped=5);
(this.Held=true);
(this.Pace=1);
}
(this.Moved=(x - t));
return x;
}
}
}
class _a{
constructor(){this.a=new _s();this.across=new _r();this.at=$made(6,()=>0);this.b=new _s();this.going=$made(6,()=>0);this.gone=0;this.length=0;this.planks=0;this.push=$made(6,()=>0);this.tick=(-9223372036854775808n);this.way=new _r();}
Holds(f,g){let $1,$2;{return((((Math.abs(g)<=0.6200000047683716)&&!(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2h($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716))&&($i(Math.floor($f(f / 0.3400000035762787)))!==this.gone))&&($i(Math.floor($f(f / 0.3400000035762787)))!==(this.gone + 1|0)));
}
}
KeptBetweenTheRopes(g){{return _2f(g,(-0.41999998688697815),0.41999998688697815);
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
Place_BridgePose_Single_Single_Single(D,f,g,C){let $1;{let E=_2h($f(f / this.length));
let F=$f(Math.sin($f(3.1415927410125732*E)));
let G=$f(Math.sin($f(6.2831854820251465*E)));
let H=$f(Math.sin($f(9.42477798461914*E)));
let I=$f($f(D.swing1*F)+ $f(D.swing2*G));
let J=$f($f(D.twist*F)- $f(0.2199999988079071*I));
let K=$f(Math.cos(J));
let L=$f(Math.sin(J));
let l=$f($f($f(g*K)- $f(C*L))+ I);
let h=$f($f($f($f($f($f($f(($1=this.a.y,$f($1 + $f($f(this.b.y - $1)*_2h(E))))- $f($f(6.800000190734863*E)*$f(1 - E)))+ $f(D.give1*F))+ $f(D.give2*G))+ $f(D.give3*H))+ $f($f(0.18000000715255737*I)*I))+ $f(g*L))+ $f(C*K));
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
(this.way=_35(P,this.length));
(this.across=new _r().$new((-this.way.y),this.way.x));
(this.planks=$i(Math.floor($f(this.length / 0.3400000035762787))));
(this.gone=($1=$f($f(this.planks)*$f(0.5600000023841858 + $f(0.07999999821186066*_14(1,2,3,(O + 141|0))))),$i($round($1))));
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
let E=_2h($f(W.along / this.length));
let F=$f(Math.sin($f(3.1415927410125732*E)));
let G=$f(Math.sin($f(6.2831854820251465*E)));
let H=$f(Math.sin($f(9.42477798461914*E)));
let X=$f(0.20000000298023224*(W.lands?11.399999618530273:1));
$put(this.push,0,$f($at(this.push,0)- $f($f($f($at(_3v,0)*$at(_3v,0))*X)*F)));
$put(this.push,1,$f($at(this.push,1)- $f($f($f($f($at(_3v,1)*$at(_3v,1))*X)*0.4000000059604645)*G)));
$put(this.push,2,$f($at(this.push,2)- $f($f($f($f($at(_3v,2)*$at(_3v,2))*X)*0.20000000298023224)*H)));
let Y=$f(Math.sin($f($f(3.1415927410125732*W.along)/ 0.7200000286102295)));
let Z=_2f($f(W.side / 0.41999998688697815),(-1),1);
let aa=$f($f($f($f(1*Z)*0.3499999940395355)+ $f(0.5*W.sideways))+ $f(0.25*Y));
$put(this.push,3,$f($at(this.push,3)+ $f(aa*F)));
$put(this.push,4,$f($at(this.push,4)+ $f($f(aa*0.699999988079071)*G)));
$put(this.push,5,$f($at(this.push,5)+ $f($f($f(0.8999999761581421*Z)+ $f(0.25*Y))*F)));
}
}
if((R.length>2)){$put(this.push,5,$f($at(this.push,5)+ $f($f($f($f($f(1.100000023841858*$at(_3v,5))*$at(_3v,5))*(($at(this.at,5)>=0)?1:(-1)))*$f((R.length - 2|0)))*0.699999988079071)));
}{let T=0;
for(;(T<6);(T=(T + 1|0))){$put(this.going,T,$f($at(this.going,T)+ $f($f($f($at(this.push,T)- $f($f($at(_3v,T)*$at(_3v,T))*$at(this.at,T)))- $f($f($f(2*$at(_3w,T))*$at(_3v,T))*$at(this.going,T)))*0.01666666753590107)));
$put(this.at,T,_2f($f($at(this.at,T)+ $f($at(this.going,T)*0.01666666753590107)),(-1.600000023841858),1.600000023841858));
}
}
}
}
Tipped(f){let $1,$2;{return(($2=$f($at(this.at,5)*($1=$f(3.1415927410125732*_2h($f(f / this.length))),$f(Math.sin($1)))),Math.abs($2))>0.6200000047683716);
}
}
Until(ab,R,S){{let Q=_1e(ab);
if((((this.tick===(-9223372036854775808n))||($l(Q - this.tick)>240n))||(Q<$l(this.tick - 240n)))){(this.tick=$l(Q - 240n));
}{for(;(this.tick<Q);(this.tick=$l(this.tick + 1n))){this.Step(this.tick,R,S);
}}
}
}
}
class _b{
constructor(){this.About=(-1);this.Much=0;this.Now=0;this.Told=false;this.asked=[];this.holds=0;this.left=0;this.sat=[];this.sinceAsked=60;this.upWas=0;}
Answered(ac){{if(((!ac||(this.Now !==1))||(this.left<=0))){return false;
}(this.left=0);
(this.holds=1);
return true;
}
}
Forgets(ad){{{let ae=(this.asked.length - 1|0);
for(;(ae>=0);(ae=(ae - 1|0))){if(($at(this.asked,ae)===ad)){$removeAt(this.asked,ae);
}}}
}
}
KnowsAll(){{for(let ad of this.sat){{if(!this.asked.includes(ad)){this.asked.push(ad);
}}}
}
}
Shows(af,ag,U){{(this.Now=af);
(this.About=ag);
(this.left=U);
}
}
Sits(ah,C){{this.KnowsAll();
if((this.Now===1)){(this.left=0);
}if((ah>=0)){this.Shows(3,ah,4);
}else{if(((C===0)&&(this.Now===2))){(this.left=0);
}else{if((((C>0)&&(C !==this.upWas))&&!((this.Now===3)&&(this.left>0)))){this.Shows(2,(-1),((this.upWas===0)?8:4));
}}}}
}
Stands(ai,aj,ak){{if(((((this.Now===1)&&(ai||!_1f(ak,this.About)))||(this.Now===2))||(this.Now===3))){(this.left=0);
}if(((ai||(aj<0))||(this.sinceAsked<60))){return;
}this.Shows(1,aj,8);
(this.sinceAsked=0);
this.KnowsAll();
}
}
Step(al,ai,ak,r){let $1,$2,$3,$4;{(r=((0>r)?0:r));
(this.sinceAsked=$f(this.sinceAsked + r));
let ah=(-1);
let aj=(-1);
let C=0;
{let ae=(this.sat.length - 1|0);
for(;(ae>=0);(ae=(ae - 1|0))){if(!_1f(ak,$at(this.sat,ae))){if(_1g(ak,$at(this.sat,ae))){(ah=$at(this.sat,ae));
}this.Forgets($at(this.sat,ae));
$removeAt(this.sat,ae);
}
}}
for(let am of ak){{if(!am.asks){(C=(C +(am.told?101:100)|0));
continue;
}
if(!this.sat.includes(am.id)){this.sat.push(am.id);
}if(((aj<0)&&!this.asked.includes(am.id))){(aj=am.id);
}}
}
if(al){this.Sits(ah,C);
}else{this.Stands(ai,aj,ak);
}(this.Told=((!al&&(this.sat.length>0))&&(aj<0)));
(this.upWas=(al?C:0));
(this.left=($1=$f(this.left - r),((0>$1)?0:$1)));
(this.Much=($2=this.Much,$3=((this.left>0)?1:0),$4=$f(r / 0.4000000059604645),((Math.abs($f($3 - $2))<=$4)?$3:$f($2 + $f((($f($3 - $2)>=0)?1:(-1))*$4)))));
if(((this.Much<=0)&&(this.left<=0))){(this.Now=0);
}}
}
WalkWaits(an,r){let $1;{(this.holds=(an?($1=$f(this.holds - r),((0>$1)?0:$1)):0));
return(this.holds>0);
}
}
}
class _c{
constructor(){this.asks=false;this.id=0;this.told=false;}
$copy(){const o=new _c();o.asks=this.asks;o.id=this.id;o.told=this.told;return o;}
$set(o){this.asks=o.asks;this.id=o.id;this.told=o.told;}
}
class _d{
constructor(){this.AtSea=false;this.Everybody=false;this.SatFor=0;this.hurry=null;this.passing=null;}
Seats(m,ao,p,r){{let ap=((m>0)&&(ao>=m));
if((ap&&!this.Everybody)){(this.AtSea=(p>0));
}if(!ap){(this.AtSea=false);
}(this.SatFor=(ap?$f(this.SatFor +((0>r)?0:r)):0));
(this.Everybody=ap);
}
}
$new(){this.$new_Hurry_PassingTime(new _6(),new _9());
{}
return this;}
$new_Hurry_PassingTime(aq,ar){{(this.hurry=aq);
(this.passing=ar);
}
return this;}
StepAshore(m,ao,o,p,q,r,s,t,u){{return this.passing.Step(m,((this.AtSea||(this.hurry.Times>1))?0:ao),o,p,q,r,s,t,u,$f(4 + $f($f(8 - 4)*_2h($f($f(this.SatFor - 15)/ 15)))));
}
}
}
class _e{
constructor(){this.Asks=false;this.Roused=false;this.Still=0;this.answered=0;this.answers=false;this.asked=0;this.pitch=0;this.sat=false;this.wants=5;this.yaw=0;}
Answers(){{(this.answered=2);
}
}
Rouses(){{if(!this.Asks){return;
}(this.Asks=false);
(this.Roused=true);
}
}
Step(as_,at,au,av,r){let $1,$2,$3;{(r=((0>r)?0:r));
let aw=(this.answered>0);
(this.answered=($1=$f(this.answered - r),((0>$1)?0:$1)));
if(!as_){(this.Asks=(this.sat=(this.answers=(this.Roused=false))));
(this.Still=(this.asked=0));
(this.wants=5);
return false;
}
let ax=((!this.sat||(($2=_2j(this.yaw,au),Math.abs($2))>8))||(Math.abs($f(this.pitch - av))>8));
if(ax){(this.yaw=au);
(this.pitch=av);
}
(this.sat=true);
if(this.Roused){return false;
}if(aw){(this.answered=0);
(this.Asks=(this.answers=true));
}
if(this.Asks){(this.asked=$f(this.asked + r));
if((((!ax||at)||this.answers)||(this.asked>=3))){return true;
}(this.Asks=false);
(this.Still=(this.asked=0));
(this.wants=($3=$f(this.wants*2),((20<$3)?20:$3)));
return false;
}
(this.Still=((ax&&!at)?0:$f(this.Still + r)));
if((this.Still<(at?1.5:this.wants))){return false;
}(this.asked=0);
return(this.Asks=true);
}
}
}
class _f{
constructor(){this.before=new _s();this.stand=new $Table();this.stepped=false;this.wished=new _s();}
Given(ay){let $1,$2,$3;{let az;let aA=0;
if(($2=this.stand.read(ay,($1={v:null}),null),(az=$1.v),$2)){{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){(aA=($3=$at(az.room,ae).given,((aA>$3)?aA:$3)));
}}
}return aA;
}
}
Stand(ay,aB,aC){let $1,$2;{let az;if(((aB==null)||(aB.length===0))){this.stand.delete(ay);
return;
}
if(!($2=this.stand.read(ay,($1={v:null}),null),(az=$1.v),$2)){this.stand.set(ay,(az=new _h()));
}(az.at=aB);
(az.faces=aC);
if((az.room.length<aB.length)){(az.room=$sized(az.room,aB.length,()=>new _g(),true));
}}
}
Step(aB,Y,e,aD,aE){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{if((this.stand.size===0)){return Y;
}let aF=new _r().$new(Y.x,Y.z).magnitude;
let aG=((this.stepped&&(aF>9.999999747378752E-06))&&(new _r().$new($f(aB.x - this.before.x),$f(aB.z - this.before.z)).magnitude<$f(0.30000001192092896*new _r().$new(this.wished.x,this.wished.z).magnitude)));
let aH=null;
for(let az of this.stand.values()){{{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){let aI=$at(az.room,ae);
if((aI.met&&aG)){(aI.stuck=$f(aI.stuck + e));
if(((aI.stuck>0.10000000149011612)&&!aI.turned)){($1=[true,(-aI.side|0),0],(aI.turned=$1[0]),(aI.side=$1[1]),(aI.stuck=$1[2]));
}else{if((aI.turned&&((aH??(aH=((aE==null)||aE(_3a(Y,aF)))))===true))){(aI.given=($2=$f(aI.given + $f(e /((aI.given<1)?0.1599999964237213:0.09600000083446503))),((2<$2)?2:$2)));
}}}
else{if(!aI.met){($3=[($4=$f(aI.given - $f(e / 1.2000000476837158)),((0>$4)?0:$4)),0,(aI.turned&&(aI.given>0))],(aI.given=$3[0]),(aI.stuck=$3[1]),(aI.turned=$3[2]));
}}(aI.met=false);
}
}
}}
($5=[aB,Y,true],(this.before=$5[0]),(this.wished=$5[1]),(this.stepped=$5[2]));
{let J=0;
for(;(J<2);(J=(J + 1|0))){for(let az of this.stand.values()){{{let ae=0;
for(;(ae<az.at.length);(ae=(ae + 1|0))){let aI=$at(az.room,ae);
if((Math.abs($f($at(az.at,ae).y - aB.y))>1.399999976158142)){continue;
}if((az.faces !=null)){let aJ=$at(az.faces,ae);
(Y=_1m(aB,Y,aJ.at,($6=$f($f(aJ.at.y - aB.y)- aD),$7=aI.given,$9=$f(Math.sqrt(($8=$f(0.5625 - $f($6*$6)),((0>$8)?0:$8)))),$11=$f(0.5600000023841858*($10=$f($9 / 0.75),((1<$10)?1:$10))),(($7<=1)?($12=$f($f($9 + 0.11999999731779099)+ 0.03999999910593033),$f($12 + $f($f($11 - $12)*_2h($7)))):$f($11*($13=$f(2 - $7),((0>$13)?0:$13))))),$f(2*e),aI));
}
(Y=_1m(aB,Y,$at(az.at,ae),$f(0.46000000834465027*_2h($f(2 - aI.given))),$f(2*e),aI));
}
}
}}
}}
return Y;
}
}
}
class _g{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _g();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _h{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _g());}
}
class _i{
constructor(){this.air=null;this.clock=0;this.evening=null;this.from=null;this.hour=0;this.jumps=0;this.over=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _i();o.air=this.air;o.clock=this.clock;o.evening=this.evening;o.from=this.from;o.hour=this.hour;o.jumps=this.jumps;o.over=this.over;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.air=o.air;this.clock=o.clock;this.evening=o.evening;this.from=o.from;this.hour=o.hour;this.jumps=o.jumps;this.over=o.over;this.stirred=o.stirred;this.wet=o.wet;}
}
class _j{
constructor(){this.canopies=[];this.rooms=[];}
}
class _k{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _k();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(y){{let aK=this.Inside(y);
return((((Math.abs($at(aK,0))<=$at(this.size,0))&&(Math.abs($at(aK,2))<=$at(this.size,2)))&&($at(aK,1)>=(-0.3)))&&($at(aK,1)<=$at(this.size,1)));
}
}
Inside(y){{let z=($at(y,0)- $at(this.at,0));
let A=($at(y,2)- $at(this.at,2));
return [((z*this.cos)-(A*this.sin)),($at(y,1)- $at(this.at,1)),((z*this.sin)+(A*this.cos))];
}
}
$new(aB,aL,aM,aN,aO){{(this.at=aB);
(this.size=aL);
(this.sin=aM);
(this.cos=aN);
(this.doors=aO);
}
return this;}
}
class _l{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _m{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _n{
constructor(){this.air=null;this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.high=null;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.over=false;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.scattered=0;this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _o{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _o();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _p{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _p();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _q{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _q();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(aI,aP,N,M){{(this.r=aI);
(this.g=aP);
(this.b=N);
(this.a=M);
}
return this;}
get linear(){let $1,$2,$3;{return new _q().$new_Single_Single_Single_Single(($1=this.r,(($1<=0.040449999272823334)?$f($1 / 12.920000076293945):$f(Math.pow($f($f($1 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($2=this.g,(($2<=0.040449999272823334)?$f($2 / 12.920000076293945):$f(Math.pow($f($f($2 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),($3=this.b,(($3<=0.040449999272823334)?$f($3 / 12.920000076293945):$f(Math.pow($f($f($3 + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)))),this.a);
}
}
}
class _r{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _r();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let aQ=this.magnitude;
if((aQ>9.999999747378752E-06)){this.$set(_35(this.$copy(),aQ));
}else{this.$set(_36());
}}
}
$new(z,aR){{(this.x=z);
(this.y=aR);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let aS=new _r().$new(this.x,this.y);
aS.Normalize();
return aS;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _s{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _s();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(z,aR,A){{(this.x=z);
(this.y=aR);
(this.z=A);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _t{
constructor(){this.open=0;this.over=0;this.speed=0;this.squeezed=0;}
$copy(){const o=new _t();o.open=this.open;o.over=this.over;o.speed=this.speed;o.squeezed=this.squeezed;return o;}
$set(o){this.open=o.open;this.over=o.over;this.speed=o.speed;this.squeezed=o.squeezed;}
}
class _u{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _u();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(aT){let $1,$2;{let M=($1=$f($f(Math.abs($f(this.x - aT.x))- this.w)- aT.w),((0>$1)?0:$1));
let N=($2=$f($f(Math.abs($f(this.y - aT.y))- this.h)- aT.h),((0>$2)?0:$2));
return $f(Math.sqrt($f($f(M*M)+ $f(N*N))));
}
}
In(aU){{return(($f(Math.abs(this.x)- this.w)<$f(aU*0.5))&&($f(Math.abs(this.y)- this.h)<0.5));
}
}
Over(aT){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10;{return $f(($5=$f(($1=$f(this.x + this.w),$2=$f(aT.x + aT.w),(($1<$2)?$1:$2))-($3=$f(this.x - this.w),$4=$f(aT.x - aT.w),(($3>$4)?$3:$4))),((0>$5)?0:$5))*($10=$f(($6=$f(this.y + this.h),$7=$f(aT.y + aT.h),(($6<$7)?$6:$7))-($8=$f(this.y - this.h),$9=$f(aT.y - aT.h),(($8>$9)?$8:$9))),((0>$10)?0:$10)));
}
}
}
class _v{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _w{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _w();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _x{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _y{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _y();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _z{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _s();this.hem=0;this.placed=false;this.pos=new _r();this.share=0;this.side=0;this.size=(-1);this.x=new _10();this.xs=[];this.y=new _10();this.ys=[];}
Best(ap,aV,ai){let $1,$2,$3,$4;{$sorts(ap,((M,N)=>{{return $less(M[0],N[0]);
}
}));
let aW=Infinity;
{let ae=0;
for(;((ae<ap.length)&&(ae<10));(ae=(ae + 1|0))){let aB,N,T,L;let aX=$f($at(ap,ae)[0] +((($1=ai)==null?null:$1($at(ap,ae)[1]))??0));
if((aX>=aW)){continue;
}(aW=aX);
($2=$at(ap,ae),(aB=$2[1]),(N=$2[2]),(T=$2[3]),(L=$2[4]));
($3=[N,T,L],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_3t(aB.x,aB.w,aV.x,aV.w),_3t(aB.y,aB.h,aV.y,aV.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(af,h,aY,aV,aZ,ba,ai){let $1;{let ap=[];
for(let N of _3q(af,$f($f($f($f(aY.aspect - 0.07999999821186066)*h)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let T of _46){{let az,bb;if(((T<1)&&($f(ba*T)<0.025974001735448837))){continue;
}($1=this.Sized(N,ba,T,h,aY.aspect),(az=$1[0]),(bb=$1[1]));
this.Weigh(ap,N,az,bb,T,aV,aZ,aY.aspect);
}
}
}}
this.Best(ap,aV,ai);
}
}
Hang(az,bb,aY,bc,aC,e){let $1,$2,$3,$4,$5,$6,$7;{let aV=aY.Box(bc.at,_45,bc.size);
if((!this.placed||(this.aspect !==aY.aspect))){let ap=[];
this.Weigh(ap,null,az,bb,1,aV,aC,aY.aspect);
if((ap.length===0)){return null;
}this.Best(ap,aV,null);
(this.aspect=aY.aspect);
}
let bd=this.Keep(new _r().$new(($1=this.x,$2=aV.x,$3=aV.w,(($1.s !==0)?$f($2 + $f($f($1.s)*$f($f($3 + az)+ $1.gap))):$f($2 + $f($1.gap*$3)))),($4=this.y,$5=aV.y,$6=aV.h,(($4.s !==0)?$f($5 + $f($f($4.s)*$f($f($6 + bb)+ $4.gap))):$f($5 + $f($4.gap*$6))))),az,bb,aV,aC,aY.aspect);
(this.pos=(this.placed?_30(this.pos,bd,$f(1 - $f(Math.exp($f((-5)*e))))):bd));
(this.placed=true);
let aB=this.Keep(this.pos,az,bb,aV,aC,aY.aspect);
return($7=new _u(),($7.x=aB.x),($7.y=aB.y),($7.w=az),($7.h=bb),($7.ahead=aV.ahead),($7.far=aV.far),($7.much=1),$7);
}
}
Keep(bd,az,bb,aV,aZ,aU){let $1,$2,$3,$4,$5;{let be=($1=$f($f($f(aU*0.5)- 0.03999999910593033)- az),((0>$1)?0:$1));
let bf=($2=$f(0.46000000834465027 - bb),((0>$2)?0:$2));
let bg=($3=new _u(),($3.x=_2f(bd.x,(-be),be)),($3.y=_2f(bd.y,(-bf),bf)),($3.w=az),($3.h=bb),$3);
if((_3s(bg,aZ)<=0)){return new _r().$new(bg.x,bg.y);
}this.Rooms(az,bb,aV,aZ,aU,bg);
let aW=Infinity;
let bh=new _r().$new(bg.x,bg.y);
for(let bi of this.xs){{for(let bj of this.ys){{let bk=_3s(($4=new _u(),($4.x=bi),($4.y=bj),($4.w=az),($4.h=bb),$4),aZ);
let aX=$f($f($f(bk*4000)+((bk>0)?60:0))+ new _r().$new($f(bi - bg.x),$f(bj - bg.y)).magnitude);
if((aX<aW)){($5=[aX,new _r().$new(bi,bj)],(aW=$5[0]),(bh=$5[1]));
}}
}
}}
return bh;
}
}
PlaceLine(af,h,aY,bc,aC,aL,e,ai){let $1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13;{let az,bb,bl;(this.head=((this.placed&&(($1=_39(bc.at,this.head),$f(Math.sqrt($f($f($f($1.x*$1.x)+ $f($1.y*$1.y))+ $f($1.z*$1.z)))))<1))?_38(this.head,bc.at,$f(1 - $f(Math.exp($f((-9)*e))))):bc.at));
let aV=aY.Box(this.head,_45,bc.size);
let aZ=aC;
let bm=aY.Box(bc.at,_44,$f(bc.size*1.1200000047683716));
(bm.much=3);
if((($f(Math.abs(bm.x)- bm.w)<$f(aY.aspect*0.5))&&($f(Math.abs(bm.y)- bm.h)<0.5))){aZ.push(bm.$copy());
}let ba=($2=$at(_41,_2g(aL,0,(_41.length - 1|0))),_2f($f($f(0.05999999865889549*$2)/ $f($f(2*($3=aV.far,(($3>0.10000000149011612)?$3:0.10000000149011612)))*aY.tall)),($4=$f(0.026000000536441803*$2),(($4<0.05000000074505806)?$4:0.05000000074505806)),0.05000000074505806));
if((((this.block==null)||(this.aspect !==aY.aspect))||(this.size !==aL))){this.Choose(af,h,aY,aV,aZ,ba,ai);
}($5=[aL,aY.aspect],(this.size=$5[0]),(this.aspect=$5[1]));
if((this.block==null)){return null;
}($6=this.Sized(this.block,ba,this.share,h,aY.aspect),(az=$6[0]),(bb=$6[1]),(bl=$6[2]));
(this.em=bl);
let bd=this.Keep(new _r().$new(($7=this.x,$8=aV.x,$9=aV.w,(($7.s !==0)?$f($8 + $f($f($7.s)*$f($f($9 + az)+ $7.gap))):$f($8 + $f($7.gap*$9)))),($10=this.y,$11=aV.y,$12=aV.h,(($10.s !==0)?$f($11 + $f($f($10.s)*$f($f($12 + bb)+ $10.gap))):$f($11 + $f($10.gap*$12))))),az,bb,aV,aZ,aY.aspect);
if(!this.placed){(this.pos=bd);
}(this.placed=true);
let bn=((_34(bd,this.pos).magnitude<0.029999999329447746)?bd:_30(this.pos,bd,$f(1 - $f(Math.exp($f((-14)*e))))));
(this.pos=this.Keep(bn,az,bb,aV,aZ,aY.aspect));
return($13=new _u(),($13.x=this.pos.x),($13.y=this.pos.y),($13.w=az),($13.h=bb),($13.ahead=aV.ahead),($13.far=aV.far),($13.much=1),$13);
}
}
Rooms(az,bb,aV,aZ,aU,bo){let $1;{let am;const bp=(aS)=>{{this.xs.push(_2f(aS,(-be),be));
return;
}
};
const bq=(aS)=>{{this.ys.push(_2f(aS,(-bf),bf));
return;
}
};
const br=(N)=>{{{let L=(-1);
for(;(L<2);(L=(L + 2|0))){bp($f(N.x + $f($f(L)*$f($f(N.w + az)+ 0.012000000104308128))));
bq($f(N.y + $f($f(L)*$f($f(N.h + bb)+ 0.012000000104308128))));
}
}
return;
}
};
let be=$f($f($f(aU*0.5)- 0.03999999910593033)- az);
let bf=$f(0.46000000834465027 - bb);
(this.xs.length=0);
(this.ys.length=0);
if(((be<0)||(bf<0))){return;
}br(aV);
bp(aV.x);
bq($f(aV.y - $f(0.6000000238418579*aV.h)));
bq(aV.y);
bq($f(aV.y + $f(0.5*aV.h)));
for(let N of aZ){{br(N);
}}
if(($1=bo,($1 !=null&&((am=$1),true)))){bp(am.x);
bq(am.y);
}
{let T=(-2);
for(;(T<3);(T=(T + 1|0))){bp($f($f($f(T)*0.5)*be));
bq($f($f($f(T)*0.5)*bf));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(N,ba,T,h,aU){let $1,$2,$3;{let bl=$f(($3=($1=$f(ba*T),$2=$f($f($f(aU - 0.07999999821186066)/ $f(N.wide + $f(2*this.hem)))*h),(($1<$2)?$1:$2)),(($3>0.026000000536441803)?$3:0.026000000536441803))/ h);
return [$f($f($f(N.wide*0.5)+ this.hem)*bl),$f($f($f($f($f(N.lines)*1.2400000095367432)*0.5)+ this.hem)*bl),bl];
}
}
Weigh(ap,N,az,bb,T,aV,aZ,aU){let $1,$2,$3;{this.Rooms(az,bb,aV,aZ,aU,null);
for(let bi of this.xs){{for(let bj of this.ys){{let aB=($1=new _u(),($1.x=bi),($1.y=bj),($1.w=az),($1.h=bb),($1.ahead=aV.ahead),($1.far=aV.far),$1);
let bk=_3s(aB,aZ);
let L=(($f(bi - az)>=$f(aV.x + aV.w))?1:(($f(bi + az)<=$f(aV.x - aV.w))?(-1):0));
let bs=($f(bj + bb)<=$f(aV.y - $f(aV.h*0.5)));
let bg=(aV.far<1.7000000476837158);
let aX=$f($f($f($f($f($f($f($f($f($f($f(bk*4000)+((bk>0)?60:0))+ $f(aB.Apart(aV)*7))+ $f(($2=$f($f(2*az)- $f(aU*0.6200000047683716)),((0>$2)?0:$2))*1.5))+((N==null)?0:$f($f($f(($3=(N.lines - 3|0),((0>$3)?0:$3)))*0.11999999731779099)+ $f(N.uneven*0.30000001192092896))))+ $f($f(1 - T)*3))+((L !==0)?$f(Math.abs($f(bj - aV.y))*0.800000011920929):(bs?0.1599999964237213:0.10000000149011612)))+(((bg&&(L===0))&&!bs)?6:0))+(((bg&&(L !==0))&&($f(bj - bb)>aV.y))?2:0))-(((L !==0)&&(((aV.x>0)?(-1):1)===L))?0.05000000074505806:0))+ $f(Math.abs(bi)*0.05000000074505806));
ap.push([aX,aB,N,T,L]);
}
}
}}
}
}
}
class _10{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _10();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(bt,N,bu){{return((this.s !==0)?$f(N + $f($f(this.s)*$f($f(bu + bt)+ this.gap))):$f(N + $f(this.gap*bu)));
}
}
}
class _11{
constructor(){this.ahead=new _s();this.aspect=0;this.eye=new _s();this.right=new _s();this.tall=0;this.up=new _s();}
$copy(){const o=new _11();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(aB,bt,aL){let $1,$2,$3,$4,$5;{let bv=_39(aB,this.eye);
let R=_37(bv,this.ahead);
let z=_37(bv,this.right);
let aR=_37(bv,this.up);
let T=$f(aL / $f($f(2*this.tall)*($1=$f(R - 0.09000000357627869),(($1>0.10000000149011612)?$1:0.10000000149011612))));
let N=($2=new _u(),($2.w=$f(bt.x*T)),($2.h=$f(bt.y*T)),($2.ahead=R),($2.far=$f(Math.sqrt($f($f($f(bv.x*bv.x)+ $f(bv.y*bv.y))+ $f(bv.z*bv.z))))),($2.much=1),$2);
if((R>0.11999999731779099)){($3=[$f(z / $f($f(R*2)*this.tall)),$f(aR / $f($f(R*2)*this.tall))],(N.x=$3[0]),(N.y=$3[1]));
}else{($4=[((z<0)?(-9):9),_2f($f(aR / $f($f(($5=Math.abs(z),(($5>0.30000001192092896)?$5:0.30000001192092896))*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(N.x=$4[0]),(N.y=$4[1]));
}return N;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(bw,bx,by,C,bz,aU){let $1;{($1=[bw,bx,by,C,bz,aU],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _12(aB,bA,bB){{let bC=new _r().$new($f(aB.x - bA.x),$f(aB.z - bA.z));
let bD=$f(Math.atan2(bC.x,bC.y));
let aW=$f(bC.magnitude + 0.03999999910593033);
{let T=0;
for(;(T<2);(T=(T + 1|0))){for(let M of _3u){{let aV=_31(new _r().$new($f(Math.sin($f(bD + M))),$f(Math.cos($f(bD + M)))),((T===0)?0.44999998807907104:0.30000001192092896));
if((((_32(bC,aV).magnitude>aW)&&bB($f(aB.x + $f(aV.x*0.5)),$f(aB.z + $f(aV.y*0.5))))&&bB($f(aB.x + aV.x),$f(aB.z + aV.y)))){return aV;
}}
}
}}
return null;
}
}
function _13(aB,bE,bF,bA){{let x=new _r().$new($f(bA.x - aB.x),$f(bA.z - aB.z));
let bG=x.magnitude;
if(((((bG>2.3499999046325684)||(Math.abs($f(bA.y - aB.y))>1.600000023841858))||(_2z(x,bE)<=0))||(Math.abs($f($f(x.x*bE.y)- $f(x.y*bE.x)))>=0.8999999761581421))){return 1;
}return _2h($f($f($f(bG - 1.2000000476837158)- $f(bF*0.029999999329447746))/ 0.5499999523162842));
}
}
function _14(z,aR,A,bH){{{let bb=((((Math.imul((z>>>0),374761393)>>>0)+(Math.imul((aR>>>0),668265263)>>>0)>>>0)+(Math.imul((A>>>0),2147483647)>>>0)>>>0)+(Math.imul((bH>>>0),2246822519)>>>0)>>>0);
(bb=(Math.imul(((bb ^(bb>>>13))>>>0),1274126177)>>>0));
(bb=((bb ^(bb>>>16))>>>0));
(bb=(Math.imul(((bb ^(bb>>>15))>>>0),2246822519)>>>0));
(bb=((bb ^(bb>>>13))>>>0));
return $f($f(((bb&16777215)>>>0))/ 16777215);
}
}
}
function _15(bI,am,bJ,bK){let $2,$3,$4;{const bL=()=>{let $1;{return $f(am.syllable*$f(1 + $f(am.spread*$f($f(2*bK(($1=bM,(bM=($1 + 1|0)),$1)))- 1))));
}
};
let bN=[];
let bO=am.before;
let bM=0;
{let T=0;
for(;(T<$i(am.lead));(T=(T + 1|0))){let bP=bL();
bN.push(($2=new _8(),($2.at=bO),($2.seconds=bP),($2.pitch=bJ),($2.loud=$f(am.loud*0.5)),$2));
(bO=$f(bO + bP));
}
}
if((am.lead>0)){(bO=$f(bO + am.leadGap));
}let bQ=_18(bI);
let bR=0;
{let bS=0;
for(;(bS<bQ.length);(bS=(bS + 1|0))){let bT,bU;($3=$at(bQ,bS),(bT=$3[0]),(bU=$3[1]));
let bV=0;
for(let az of bT){{(bV=(bV + _1a(az)|0));
}}
let aB=0;
{let bW=0;
for(;(bW<bT.length);(bW=(bW + 1|0))){let bX=_1a($at(bT,bW));
let bY=_19($at(bT,bW));
let bZ=((bX===1)&&_16($at(bT,bW)));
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
}
}
(bR=(bR + 1|0));
if((bW<(bT.length - 1|0))){(bO=$f(bO + am.wordGap));
if(_1p($at(bT,bW))){(bO=$f(bO + am.afterNumber));
}}
}
}
if((bS<(bQ.length - 1|0))){(bO=$f(bO + am.sentenceGap));
}}
}
return bN;
}
}
function _16(ce){{return Murmur_smallWords.has($trim($lower(ce),[46,44,63,33,59,58,39]));
}
}
function _17(bN){let $1;{return((bN.length===0)?0:($1=$at(bN,(bN.length - 1|0)),$f($1.at + $1.seconds)));
}
}
function _18(cf){{let ap=[];
let bI=[];
for(let cg of cf.split($char(32))){{if((cg.length===0)){continue;
}if((_1a(cg)>0)){bI.push(cg);
}let ch=$code(cg,(cg.length - 1|0));
if((((ch===46)||(ch===63))||(ch===33))){if((bI.length>0)){ap.push([bI,(ch===63)]);
}(bI=[]);
}
}
}
if((bI.length>0)){ap.push([bI,false]);
}return ap;
}
}
function _19(ce){{let ap=[];
for(let ci of $lower(ce).split($char(45))){{let bd=_1a(ci);
let bC=ap.length;
let cj=32;
let ck=32;
for(let K of $chars(ci)){{if(!$letter(K)){continue;
}if(("aeiouy".indexOf($char(K))<0)){(cj=K);
}else{if(("aeiouy".indexOf($char(ck))<0)){if(((ap.length - bC|0)<bd)){ap.push([cj,K]);
}(cj=32);
}
}(ck=K);
}
}
{while((((ap.length - bC|0)<bd))){ap.push([cj,101]);
}}
}
}
return ap;
}
}
function _1a(ce){{let bM=0;
for(let ci of $lower(ce).split($char(45))){{let cl=0;
let cm=0;
let cn=false;
for(let K of $chars(ci)){{if(!$letter(K)){continue;
}(cm=(cm + 1|0));
let aS=("aeiouy".indexOf($char(K))>=0);
if((aS&&!cn)){(cl=(cl + 1|0));
}(cn=aS);
}
}
if((cm===0)){continue;
}let co=$text($chars(ci).filter((v)=>$letter(v)));
if((((cl>1)&&co.endsWith("e"))&&!co.endsWith("le"))){(cl=(cl - 1|0));
}(bM=(bM + Math.max(1,cl)|0));
}
}
return bM;
}
}
function _1b(m,n,o,p,s,v){{if((((m<=0)||(n<m))||(p>0))){return 1;
}return((o>=m)?(Number.isNaN(s)?30:_2f(s,4,60)):v);
}
}
function _1c(bU){{return(Number.isNaN(bU)?30:_2f(bU,4,60));
}
}
function _1d(z){{(z=_2h(z));
return $f($f(z*z)*$f(3 - $f(2*z)));
}
}
function _1e(ab){{return $dl(Math.floor((ab*60)));
}
}
function _1f(ak,ad){{for(let am of ak){{if((am.id===ad)){return am.asks;
}}}
return false;
}
}
function _1g(ak,ad){{for(let am of ak){{if((am.id===ad)){return true;
}}}
return false;
}
}
function _1h(cp){{return $f(4 + $f($f(8 - 4)*_2h($f($f(cp - 15)/ 15))));
}
}
function _1i(cq){{return((cq&8)!==0);
}
}
function _1j(cr,al,cs,ct){{return(((cr|(al?8:0))|(cs?16:0))|(ct?32:0));
}
}
function _1k(cq){{return((cq&32)!==0);
}
}
function _1l(cq){{return((cq&16)!==0);
}
}
function _1m(aB,Y,cu,cv,cw,aI){let $1,$2;{let bC=new _r().$new($f(aB.x - cu.x),$f(aB.z - cu.z));
let aV=new _r().$new(Y.x,Y.z);
let b=bC.magnitude;
let f=aV.sqrMagnitude;
if((((cv<=0)||(f<1.000000013351432E-10))||(_2z(bC,aV)>=0))){return Y;
}let E=_2h($f((-_2z(bC,aV))/ f));
let aW=_32(bC,_31(aV,E)).magnitude;
let cx=($1=$f(b + cw),((cv<$1)?cv:$1));
if((aW>=$f(cx - 9.999999747378752E-06))){return Y;
}(aI.met=true);
let bD=((b>9.999999747378752E-05)?_35(bC,b):_33(aV.normalized));
let g=new _r().$new(bD.y,(-bD.x));
let bF=aV.magnitude;
let cy=_2z(aV,g);
if(((aI.side===0)||(!aI.turned&&(Math.abs(cy)>$f(0.30000001192092896*bF))))){(aI.side=((cy<0)?(-1):1));
}if(($f(cy*$f(aI.side))<$f(0.800000011920929*bF))){(cy=$f($f(0.800000011920929*bF)*$f(aI.side)));
}let x=_32(bC,_31(g,cy));
if((x.magnitude<cx)){(x=_31(x.normalized,cx));
}let cz=_34(x,bC);
let aA=($2=((b<cv)?cw:0),((bF>$2)?bF:$2));
if((cz.magnitude>aA)){(cz=_31(cz.normalized,aA));
}return new _s().$new_Single_Single_Single(cz.x,Y.y,cz.y);
}
}
function _1n(cA){{return $f(0.46000000834465027*_2h($f(2 - cA)));
}
}
function _1o(C,cA){let $1,$2,$3,$4;{let P=$f(Math.sqrt(($1=$f(0.5625 - $f(C*C)),((0>$1)?0:$1))));
let cB=$f(0.5600000023841858*($2=$f(P / 0.75),((1<$2)?1:$2)));
return((cA<=1)?($3=$f($f(P + 0.11999999731779099)+ 0.03999999910593033),$f($3 + $f($f(cB - $3)*_2h(cA)))):$f(cB*($4=$f(2 - cA),((0>$4)?0:$4))));
}
}
function _1p(ce){{let az=$lower($trim(ce,[46,44,63,33,59,58]));
for(let ci of az.split($char(45))){{if(((ci.length>0)&&((((_3x.indexOf(ci)>0)||(_3y.indexOf(ci)>1))||(ci==="hundred"))||(ci==="thousand")))){return true;
}}}
return false;
}
}
function _1q(cC,aB){{if((aB<=$at($at(cC,0),0))){return $at($at(cC,0),1);
}{let ae=1;
for(;(ae<cC.length);(ae=(ae + 1|0))){let M=$at(cC,(ae - 1|0));
let N=$at(cC,ae);
if((aB<$at(N,0))){return($at(M,1)+((($at(N,1)- $at(M,1))*(aB - $at(M,0)))/($at(N,0)- $at(M,0))));
}}
}
return $at($at(cC,(cC.length - 1|0)),1);
}
}
function _1r(L,Q){let $1;{let M;let cD=(L.over?Q.over:1);
if((L.air==null)){return cD;
}let cE=(($1=Q.air,($1 !=null&&((M=$1),true)))?M:0.5);
return(cD*Math.max(0,Math.min(1,((cE - $at(L.air,0))/($at(L.air,1)- $at(L.air,0))))));
}
}
function _1s(cF,cG){let $1,$2,$3;{let bh=(-1);
let cH=0;
{let ae=0;
for(;(ae<cF.canopies.length);(ae=(ae + 1|0))){let K=$at(cF.canopies,ae);
if(($at(K,1)<($at(cG,1)+ 1))){continue;
}let cD=Math.max(0,Math.min(1,((1.25 -(($1=($at(K,0)- $at(cG,0)),$2=($at(K,2)- $at(cG,2)),Math.sqrt((($1*$1)+($2*$2))))/ $at(K,3)))/ 0.65)));
if((cD>cH)){($3=[ae,cD],(bh=$3[0]),(cH=$3[1]));
}}
}
return [bh,cH];
}
}
function _1t(aS){{return Math.max(0,Math.min(1,aS));
}
}
function _1u(aI,M,N,cI,cJ){let $1;{let y=aI.Inside(M);
let aK=aI.Inside(N);
($1=[0,1],(cI.v=$1[0]),(cJ.v=$1[1]));
{let ae=0;
for(;(ae<3);(ae=(ae + 1|0))){let cK=((ae===1)?(-0.3):(-$at(aI.size,ae)));
let cL=$at(aI.size,ae);
let bv=($at(aK,ae)- $at(y,ae));
if((Math.abs(bv)<1E-06)){if((($at(y,ae)<cK)||($at(y,ae)>cL))){return false;
}continue;
}
let L=((cK - $at(y,ae))/ bv);
let bO=((cL - $at(y,ae))/ bv);
(cI.v=Math.max(cI.v,Math.min(L,bO)));
(cJ.v=Math.min(cJ.v,Math.max(L,bO)));
}
}
return(cI.v<cJ.v);
}
}
function _1v(cM){{return(16000*Math.pow(0.02812499925494194,cM));
}
}
function _1w(aI,y){{let bh=9;
for(let bv of aI.doors){{(bh=Math.min(bh,_1z(bv,y)));
}}
return bh;
}
}
function _1x(cF,cG,aB){let $1,$2,$3;{let cN=0;
for(let aI of cF.rooms){{let cI,cJ;if(!($3=_1u(aI,cG,aB,($1={v:null}),($2={v:null})),(cI=$1.v),(cJ=$2.v),$3)){continue;
}for(let bO of [cI,cJ]){{if(((bO<=0)||(bO>=1))){continue;
}let cO=_1w(aI,[($at(cG,0)+(($at(aB,0)- $at(cG,0))*bO)),($at(cG,1)+(($at(aB,1)- $at(cG,1))*bO)),($at(cG,2)+(($at(aB,2)- $at(cG,2))*bO))]);
if(aI.Holds(cG)){(cO=Math.min(cO,_1w(aI,cG)));
}(cN=(cN +(0.35 +(0.65*Math.max(0,Math.min(1,((cO - 0.8)/ 2.6)))))));
}
}
if(((cN*0.75)>=1)){return 1;
}}
}
return(cN*0.75);
}
}
function _1y(bg,bG,bv,cP){{if((bv>=bG)){return 0;
}let cQ=Math.max(0,Math.min(1,((bv -(bG*0.6))/(bG*0.4))));
return(((bv<=bg)?1:Math.pow((bg / bv),cP))*(1 -((cQ*cQ)*(3 -(2*cQ)))));
}
}
function _1z(M,N){{return Math.sqrt((((($at(M,0)- $at(N,0))*($at(M,0)- $at(N,0)))+(($at(M,1)- $at(N,1))*($at(M,1)- $at(N,1))))+(($at(M,2)- $at(N,2))*($at(M,2)- $at(N,2)))));
}
}
function _20(z,A){{return Math.sqrt(((z*z)+(A*A)));
}
}
function _21(cM){{return Math.pow(10,(((-12)*cM)/ 20));
}
}
function _22(cR,cF,cG,Q){let $10,$11,$12,$13,$14;{let cS,cH;const cT=(ae,cV,cW,cD)=>{let $1,$2,$3,$4,$5,$6,$7,$8,$9;{let L=$at(cR.sounds,ae);
let cv=(L.place==="round");
let cU=(cv||(L.place==="canopy"));
let aB=(cv?_27(cR,L,BigInt((Math.imul(ae,97)+ cV|0)),cW,cG,Q):_26(cR,L,cV,(cW??new _o()),cG,cS,cF));
if((aB==null)){return;
}let cd=(((((L.level*cD)*((($1=cW)==null?null:$1.loud)??1))*(cU?(cv?1:cH):_1y(L.near,L.far,_1z(aB,cG),L.steep)))*(L.wind?($2=Q.clock,((0.62 +(0.24*Math.sin((($2*0.19)+(1.7*Math.sin(($2*0.037)))))))+(0.14*Math.sin((($2*0.43)+ 2))))):1))*_1r(L,Q));
if((cd<0.004)){return;
}let cM=(cU?(cX?0.75:0):_1x(cF,cG,aB));
let cY=(((!cX&&(cS>=0))&&!cU)&&(($3=($at(aB,0)- $at($at(cF.canopies,cS),0)),$4=($at(aB,2)- $at($at(cF.canopies,cS),2)),Math.sqrt((($3*$3)+($4*$4))))<$at($at(cF.canopies,cS),3)));
(cd=(cd*(Math.pow(10,(((-12)*cM)/ 20))*(cY?(1 +(0.25*cH)):1))));
if((cd<0.004)){return;
}let cZ=(cU?0:(cX?0.12:(0.06 +((cY?0.3:0.1)*cH))));
ap.push(($5=new _p(),($5.sound=ae),($5.spot=cV),($5.k=((($6=cW)==null?null:$6.k)??0n)),($5.stroke=(cW !=null)),($5.clip=L.clip),($5.at=aB),($5.loud=cd),($5.dull=cM),($5.wet=cZ),($5.start=((($7=cW)==null?null:$7.start)??0)),($5.pitch=((($8=cW)==null?null:$8.pitch)??1)),($5.take=((($9=cW)==null?null:$9.take)??0)),$5));
return;
}
};
($10=_1s(cF,cG),(cS=$10[0]),(cH=$10[1]));
let cX=$list(cF.rooms).some((v)=>((aI)=>{{return aI.Holds(cG);
}
})(v));
let ap=[];
{let ae=0;
for(;(ae<cR.sounds.length);(ae=(ae + 1|0))){let L=$at(cR.sounds,ae);
if((L.walks !=null)){continue;
}let da=cR.clips.get(L.clip);
if(!Number.isNaN(L.when)){let db;let dc=(($11=Q.evening,($11 !=null&&((db=$11),true)))?(db - L.when):(-Infinity));
if(((dc>(-0.25))&&(dc<$at($at(da.takes,0),1)))){cT(ae,0,($12=new _o(),($12.k=BigInt(Q.jumps)),($12.start=(Q.clock - dc)),($12.pitch=1),($12.loud=1),$12),1);
}continue;
}
let dd=((L.high !=null)?_1q(L.high,$at(cG,1)):1);
if((dd<=0)){continue;
}{let cV=0;
for(;(cV<((($13=L.at)==null?null:$13.length)??((($14=L.paths)==null?null:$14.length)??1)));(cV=(cV + 1|0))){if((da.takes==null)){cT(ae,cV,null,((_28(L.hours,Q.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*Q.wet)):1))*dd));
continue;
}
let de=($most($list(da.takes),((bO)=>{{return $at(bO,1);
}
}))*1.3);
for(let T of _29(cR,ae,cV,(Q.clock - de),(Q.clock + 0.25),Q,dd)){{if(((T.start +($at($at(da.takes,T.take),1)/ T.pitch))>Q.clock)){cT(ae,cV,T,1);
}}}
}
}
}
}
return $list($list($then($order(ap,((aS)=>{{return aS.loud;
}
}),-1),((aS)=>{{return aS.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _23(O,M,N,bH){{{let bb=(((((((Math.imul((O>>>0),374761393)>>>0)^(Math.imul((M>>>0),668265263)>>>0))>>>0)^(Math.imul((N>>>0),1274126177)>>>0))>>>0)^(Math.imul((bH>>>0),1103515245)>>>0))>>>0);
(bb=(Math.imul(((bb ^(bb>>>15))>>>0),2246822519)>>>0));
(bb=(Math.imul(((bb ^(bb>>>13))>>>0),3266489917)>>>0));
return(((bb ^(bb>>>16))>>>0)/ 4294967296);
}
}
}
function _24(af,y){let $1;{let bh=$at(af,0);
let aW=Infinity;
{let ae=1;
for(;(ae<af.length);(ae=(ae + 1|0))){let M=$at(af,(ae - 1|0));
let N=$at(af,ae);
let z=($at(N,0)- $at(M,0));
let aR=($at(N,1)- $at(M,1));
let A=($at(N,2)- $at(M,2));
let df=((z*z)+(A*A));
let bO=Math.max(0,Math.min(1,(((($at(y,0)- $at(M,0))*z)+(($at(y,2)- $at(M,2))*A))/((df===0)?1:df))));
let aK=[($at(M,0)+(z*bO)),($at(M,1)+(aR*bO)),($at(M,2)+(A*bO))];
let dg=_1z(aK,y);
if((dg<aW)){($1=[aK,dg],(bh=$1[0]),(aW=$1[1]));
}}
}
return bh;
}
}
function _25(af,y){{return _1z(_24(af,y),y);
}
}
function _26(cR,L,cV,dh,cG,cS,cF){{if((L.at !=null)){return $at(L.at,cV);
}if((L.line !=null)){return _24(L.line,cG);
}if((L.paths !=null)){let M=$at($at(L.paths,cV),0);
let N=$at($at(L.paths,cV),1);
return [($at(M,0)+(($at(N,0)- $at(M,0))*dh.along)),($at(M,1)+(($at(N,1)- $at(M,1))*dh.along)),($at(M,2)+(($at(N,2)- $at(M,2))*dh.along))];
}
if((cS<0)){return null;
}let K=$at(cF.canopies,cS);
if((L.place !=="rim")){return [($at(K,0)+(($at(cG,0)- $at(K,0))*0.6)),$at(K,1),($at(K,2)+(($at(cG,2)- $at(K,2))*0.6))];
}let bE=(Math.atan2(($at(cG,2)- $at(K,2)),($at(cG,0)- $at(K,0)))+(2.4*(_2a(cR.seed,BigInt(cS),dh.k,9)- 0.5)));
return [($at(K,0)+(Math.cos(bE)*$at(K,3))),($at(cG,1)- 1.4),($at(K,2)+(Math.sin(bE)*$at(K,3)))];
}
}
function _27(cR,L,bm,cW,cG,Q){let $1;{let T;if(((L.scattered>0)&&($1=cW,($1 !=null&&((T=$1),true))))){let bE=(6.283185307179586*_2a(cR.seed,bm,T.k,9));
let dg=(L.scattered*(1 +(1.5*_2a(cR.seed,bm,T.k,11))));
return [($at(cG,0)+(Math.sin(bE)*dg)),($at(cG,1)+(dg*((0.9*_2a(cR.seed,bm,T.k,12))- 0.35))),($at(cG,2)+(Math.cos(bE)*dg))];
}
return(((L.air==null)||(Q.from==null))?cG:[($at(cG,0)+($at(Q.from,0)*2)),($at(cG,1)+($at(Q.from,1)*2)),($at(cG,2)+($at(Q.from,2)*2))]);
}
}
function _28(di,dj){{if((di==null)){return 1;
}let bb=(((dj % 24)+ 24)% 24);
{let ae=0;
for(;(ae<di.length);(ae=(ae + 1|0))){let M=$at(di,ae);
let N=$at(di,$rem((ae + 1|0),di.length));
let de=((($at(N,0)- $at(M,0))+ 24)% 24);
let db=(((bb - $at(M,0))+ 24)% 24);
if((de===0)){(de=24);
}if((db<=de)){return($at(M,1)+((($at(N,1)- $at(M,1))*db)/ de));
}}
}
return 0;
}
}
function _29(cR,ae,cV,bC,x,Q,dd){let $1,$2;{let L=$at(cR.sounds,ae);
let dk=[];
let bm=BigInt((Math.imul(ae,97)+ cV|0));
let dl=(($1=L.paths)==null?null:$at($1,cV));
let R=((dl !=null)?(_1z($at(dl,0),$at(dl,1))/ L.pace):((L.bout !=null)?$at(L.bout,0):0));
let cv=((R>0)?(R +((L.rests>=0)?L.rests:$at(L.bout,1))):0);
let cD=(((_28(L.hours,Q.hour)*((L.wet !=null)?($at(L.wet,0)+(($at(L.wet,1)- $at(L.wet,0))*Q.wet)):1))*(L.stirred?Q.stirred:1))*dd);
let bt=(cR.clips.get(L.clip).takes.length>>1);
let dm=((L.pitch !=null)?$at(L.pitch,0):0.95);
let h=((L.pitch !=null)?$at(L.pitch,1):1.06);
{let T=$l($dl(Math.floor((bC / L.every)))- 1n);
for(;((Number(T)*L.every)<=x);(T=$l(T + 1n))){let dn=((Number(T)+(L.loose*_2a(cR.seed,bm,T,1)))*L.every);
if(((dn<bC)||(dn>x))){continue;
}let f=0;
let do_=_2a(cR.seed,bm,T,2);
if((cv>0)){let dp=(dn +(cv*_2a(cR.seed,bm,0n,3)));
let dq=$dl(Math.floor((dp / cv)));
(f=((dp -(Number(dq)*cv))/ R));
if((f>1)){continue;
}if((_2a(cR.seed,bm,dq,4)<0.5)){(f=(1 - f));
}(do_=_2a(cR.seed,bm,dq,5));
}
if((do_>=cD)){continue;
}dk.push(($2=new _o(),($2.spot=cV),($2.k=T),($2.start=dn),($2.along=f),($2.take=((bt>0)?(Math.imul(Number(BigInt.asIntN(32,(T&1n))),bt)+ $i(Math.floor((_2a(cR.seed,bm,T,6)*bt)))|0):0)),($2.pitch=(dm +((h - dm)*_2a(cR.seed,bm,T,7)))),($2.loud=(0.72 +(0.28*_2a(cR.seed,bm,T,8)))),$2));
}
}
return dk;
}
}
function _2a(O,M,N,bH){{return _23(O,Number(BigInt.asIntN(32,M)),Number(BigInt.asIntN(32,N)),bH);
}
}
function _2b(ab){{return((0.62 +(0.24*Math.sin(((ab*0.19)+(1.7*Math.sin((ab*0.037)))))))+(0.14*Math.sin(((ab*0.43)+ 2))));
}
}
function _2c(aJ){{return Math.abs(aJ);
}
}
function _2d(aR,z){{return $f(Math.atan2(aR,z));
}
}
function _2e(aJ){{return $f(Math.ceil(aJ));
}
}
function _2f(dr,ds,dt){{if((dr<ds)){(dr=ds);
}else{if((dr>dt)){(dr=dt);
}}return dr;
}
}
function _2g(dr,ds,dt){{if((dr<ds)){(dr=ds);
}else{if((dr>dt)){(dr=dt);
}}return dr;
}
}
function _2h(dr){{if((dr<0)){return 0;
}if((dr>1)){return 1;
}return dr;
}
}
function _2i(aJ){{return $f(Math.cos(aJ));
}
}
function _2j(du,dv){let $1;{let dw=($1=$f(dv - du),_2f($f($1 - $f($f(Math.floor($f($1 / 360)))*360)),0,360));
if((dw>180)){(dw=$f(dw - 360));
}return dw;
}
}
function _2k(dx){{return $f(Math.exp(dx));
}
}
function _2l(aJ){{return $f(Math.floor(aJ));
}
}
function _2m(aJ){{return $i(Math.floor(aJ));
}
}
function _2n(dr){{return((dr<=0.040449999272823334)?$f(dr / 12.920000076293945):$f(Math.pow($f($f(dr + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316)));
}
}
function _2o(M,N,bO){{return $f(M + $f($f(N - M)*_2h(bO)));
}
}
function _2p(M,N){{return((M>N)?M:N);
}
}
function _2q(M,N){{return((M>N)?M:N);
}
}
function _2r(M,N){{return((M<N)?M:N);
}
}
function _2s(du,dv,dy){{return((Math.abs($f(dv - du))<=dy)?dv:$f(du + $f((($f(dv - du)>=0)?1:(-1))*dy)));
}
}
function _2t(aJ,y){{return $f(Math.pow(aJ,y));
}
}
function _2u(bO,dz){{return _2f($f(bO - $f($f(Math.floor($f(bO / dz)))*dz)),0,dz);
}
}
function _2v(aJ){{return $i($round(aJ));
}
}
function _2w(aJ){{return((aJ>=0)?1:(-1));
}
}
function _2x(aJ){{return $f(Math.sin(aJ));
}
}
function _2y(aJ){{return $f(Math.sqrt(aJ));
}
}
function _2z(dA,dB){{return $f($f(dA.x*dB.x)+ $f(dA.y*dB.y));
}
}
function _30(M,N,bO){{(bO=_2h(bO));
return new _r().$new($f(M.x + $f($f(N.x - M.x)*bO)),$f(M.y + $f($f(N.y - M.y)*bO)));
}
}
function _31(M,bv){{return new _r().$new($f(M.x*bv),$f(M.y*bv));
}
}
function _32(M,N){{return new _r().$new($f(M.x + N.x),$f(M.y + N.y));
}
}
function _33(M){{return new _r().$new((-M.x),(-M.y));
}
}
function _34(M,N){{return new _r().$new($f(M.x - N.x),$f(M.y - N.y));
}
}
function _35(M,bv){{return new _r().$new($f(M.x / bv),$f(M.y / bv));
}
}
function _36(){{return new _r().$new(0,0);
}
}
function _37(dA,dB){{return $f($f($f(dA.x*dB.x)+ $f(dA.y*dB.y))+ $f(dA.z*dB.z));
}
}
function _38(M,N,bO){{(bO=_2h(bO));
return new _s().$new_Single_Single_Single($f(M.x + $f($f(N.x - M.x)*bO)),$f(M.y + $f($f(N.y - M.y)*bO)),$f(M.z + $f($f(N.z - M.z)*bO)));
}
}
function _39(M,N){{return new _s().$new_Single_Single_Single($f(M.x - N.x),$f(M.y - N.y),$f(M.z - N.z));
}
}
function _3a(M,bv){{return new _s().$new_Single_Single_Single($f(M.x / bv),$f(M.y / bv),$f(M.z / bv));
}
}
function _3b(f,dC){{let cK=0;
let cL=(f.length - 1|0);
{while((((cL - cK|0)>1))){let dD=((cK + cL|0)/ 2|0);
if(($at(f,dD)<=dC)){(cK=dD);
}else{(cL=dD);
}}
}
let bP=$f($at(f,cL)- $at(f,cK));
return [cK,((bP>9.999999747378752E-06)?$f($f(dC - $at(f,cK))/ bP):0)];
}
}
function _3c(cG,bC,dE){let $1,$2,$3,$4,$5,$6;{let dm=0;
let h=0;
let df=0;
for(let dF of _3z){{let dG=Math.cos(dF);
(dm=(dm +(dG*($1=_3d(cG,_3h(bC,dF,0.05999999865889549),45,dE),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2)))))));
(h=(h +(dG*($3=_3d(cG,_3h(bC,dF,0.5),45,dE),$4=Math.max(0,Math.min(1,$3)),(($4*$4)*(3 -(2*$4)))))));
(df=(df + dG));
}
}
let cU=(((dm*0.6200000047683716)+(h*0.3799999952316284))/ df);
let bD=_3d(cG,_3h(bC,3.141592653589793,0.05999999865889549),9,dE);
let dH=((Math.sqrt((_3g(cG,bC,1.5707963267948966,dE)*_3g(cG,bC,(-1.5707963267948966),dE)))*cU)*($5=Math.max(0,Math.min(1,bD)),(($5*$5)*(3 -(2*$5)))));
let ck=_3e(cG,_3h(bC,0,0),dE);
let dI=ck;
{let T=1;
for(;(T<4);(T=(T + 1|0))){(dI=(dI + _3e(cG,_3h(bC,((T*0.5)*3.141592653589793),0),dE)));
}}
return($6=new _t(),($6.open=cU),($6.squeezed=dH),($6.over=(dI / 4)),($6.speed=((((0.07000000029802322 +(0.9299999997019768*cU))*(1 +(0.75*dH)))*(1 +((0.3499999940395355*ck)*cU)))*(1 -((0.5*(1 - bD))*cU)))),$6);
}
}
function _3d(cG,bE,aA,dE){{return(Math.min(aA,dE(cG,bE,aA))/ aA);
}
}
function _3e(cG,bE,dE){let $1,$2;{if((dE(cG,bE,3)<3)){return 0;
}let aH=[($at(cG,0)+($at(bE,0)*3)),($at(cG,1)+($at(bE,1)*3)),($at(cG,2)+($at(bE,2)*3))];
return($1=_3d(aH,[0,(-1),0],40,dE),$2=Math.max(0,Math.min(1,$1)),(($2*$2)*(3 -(2*$2))));
}
}
function _3f(aS){{let K=Math.max(0,Math.min(1,aS));
return((K*K)*(3 -(2*K)));
}
}
function _3g(cG,bC,dF,dE){let $1;{let dJ=0;
for(let dg of _40){{(dJ=(dJ +(1 - _3d(cG,_3h(bC,(dF + dg),0),24,dE))));
}}
return($1=Math.max(0,Math.min(1,((dJ / _40.length)*1.5))),(($1*$1)*(3 -(2*$1))));
}
}
function _3h(bC,dF,C){{let L=Math.sin(dF);
let K=Math.cos(dF);
let P=Math.cos(C);
return [((($at(bC,0)*K)+($at(bC,2)*L))*P),Math.sin(C),((($at(bC,2)*K)-($at(bC,0)*L))*P)];
}
}
function _3i(M,N){{return $f($f(((M>N)?M:N)+ 0.05000000074505806)/ $f(((M<N)?M:N)+ 0.05000000074505806));
}
}
function _3j(af,dK){let $1,$2,$3,$4,$5;{let dL=new _v();
let ap=af.words;
let dM=af.wide;
let dN=af.space;
let dO=(-dN);
for(let dP of dM){{(dO=$f(dO + $f(dP + dN)));
}}
let z=0;
let dQ=(-1);
let ce=0;
let dR=0;
let dS=0;
let dT=0;
{let ae=0;
for(;(ae<ap.length);(ae=(ae + 1|0))){let dU=((ae>0)&&_3m($at(ap,(ae - 1|0))));
if(dU){(dR=(dR + 1|0));
}if((((dQ<0)||($f($f(z + dN)+ $at(dM,ae))>dK))||((dU&&(z>$f(dK*0.44999998807907104)))&&(dO>$f(dK*0.30000001192092896))))){if(((dQ>=0)&&dU)){(dS=(dS + 1|0));
}(dQ=(dQ + 1|0));
dL.rows.push(0);
(z=(-dN));
(dT=0);
}
(z=$f(z + dN));
let dV=((_1a($at(ap,ae))>0)?ce:($1=(ce - 1|0),((0>$1)?0:$1)));
dL.parts.push(($2=new _y(),($2.row=dQ),($2.word=dV),($2.from=z),($2.to=$f(z + $at(dM,ae))),$2));
if((af.advance==null)){(z=$f(z + $at(dM,ae)));
}else{for(let K of $chars($at(ap,ae))){{dL.letters.push(($3=new _w(),($3.c=K),($3.x=z),($3.row=dQ),($3.word=dV),($3.part=ae),$3));
(z=$f(z + af.advance(K)));
}
}
}$put(dL.rows,dQ,z);
(dO=$f(dO - $f($at(dM,ae)+ dN)));
(dT=(dT + 1|0));
if((_1a($at(ap,ae))>0)){(ce=(ce + 1|0));
}}
}
(dL.lines=dL.rows.length);
for(let aI of dL.rows){{(dL.wide=($4=dL.wide,(($4>aI)?$4:aI)));
}}
if((dL.lines>1)){(dL.uneven=$f($f(($5=$f(0.550000011920929 - $f($back(dL.rows,1,$at)/ dL.wide)),((0>$5)?0:$5))+((dT<2)?0.30000001192092896:0))+(((dR>0)&&(dS===0))?0.25:0)));
}return dL;
}
}
function _3k(dC,bz,aL){let $1;{let T=$at(_41,_2g(aL,0,(_41.length - 1|0)));
return _2f($f($f(0.05999999865889549*T)/ $f($f(2*((dC>0.10000000149011612)?dC:0.10000000149011612))*bz)),($1=$f(0.026000000536441803*T),(($1<0.05000000074505806)?$1:0.05000000074505806)),0.05000000074505806);
}
}
function _3l(dW,dX){let $1;{return($1=$f($f($f(dW + 0.05000000074505806)/ $at(_42,_2g(dX,0,(_42.length - 1|0))))- 0.05000000074505806),((0.004000000189989805>$1)?0.004000000189989805:$1));
}
}
function _3m(ce){let $1;{return($1=$back(ce,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _3n(bI,U){{return $f($f(U + $f($f(bI.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _3o(K){{return $f($f($f(0.2125999927520752*K.linear.r)+ $f(0.7152000069618225*K.linear.g))+ $f(0.0722000002861023*K.linear.b));
}
}
function _3p(bT,dY){let $1;{let dP=($1=new _x(),($1.words=bT.split($char(32)).filter((v)=>v)),($1.space=$f(dY(32)*1.100000023841858)),($1.advance=dY),$1);
(dP.wide=$made(dP.words.length,()=>0));
{let ae=0;
for(;(ae<dP.words.length);(ae=(ae + 1|0))){for(let K of $chars($at(dP.words,ae))){{$put(dP.wide,ae,$f($at(dP.wide,ae)+ dY(K)));
}}
}}
return dP;
}
}
function _3q(af,aA){let $1,$2,$3;{const cT=(dK)=>{{let N=_3j(af,dK);
if(((N.wide<=$f(((aA>dZ)?aA:dZ)+ 9.999999747378752E-05))&&!ap.some((v)=>((aT)=>{{return((aT.lines===N.lines)&&(Math.abs($f(aT.wide - N.wide))<0.0010000000474974513));
}
})(v)))){ap.push(N);
}return;
}
};
let ap=[];
let dZ=0;
let df=_3j(af,1000000).wide;
for(let dP of af.wide){{(dZ=((dZ>dP)?dZ:dP));
}}
for(let w of _43){{let ea=($1=((w<aA)?w:aA),((dZ>$1)?dZ:$1));
cT($f(ea + 0.0010000000474974513));
cT($f(($3=($2=$f($f(df / $f(Math.ceil($f(df / ea))))*1.1200000047683716),((ea<$2)?ea:$2)),((dZ>$3)?dZ:$3))+ 0.0010000000474974513));
}
}
return ap;
}
}
function _3r(bI,aA,dY){{return _3q(_3p(bI,dY),aA);
}
}
function _3s(M,aZ){{let L=0;
for(let N of aZ){{if(((Math.abs($f(M.x - N.x))<$f($f(M.w + N.w)- 9.999999974752427E-07))&&(Math.abs($f(M.y - N.y))<$f($f(M.h + N.h)- 9.999999974752427E-07)))){(L=$f(L + $f($f(M.Over(N)*N.much)+ 9.999999974752427E-07)));
}}}
return L;
}
}
function _3t(M,az,N,bu){let $1,$2,$3,$4,$5;{return(($f(M - az)>=$f($f(N + bu)- 9.999999747378752E-06))?($1=new _10(),($1.s=1),($1.gap=($2=$f($f($f(M - az)- N)- bu),((0>$2)?0:$2))),$1):(($f(M + az)<=$f($f(N - bu)+ 9.999999747378752E-06))?($3=new _10(),($3.s=(-1)),($3.gap=($4=$f($f($f(N - bu)- M)- az),((0>$4)?0:$4))),$3):($5=new _10(),($5.gap=$f($f(M - N)/ bu)),$5)));
}
}
let _3u=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _3v=[5.199999809265137,8.399999618530273,11.800000190734863,2.3499999046325684,4.300000190734863,3.700000047683716];
let _3w=[0.09000000357627869,0.10000000149011612,0.11999999731779099,0.054999999701976776,0.07999999821186066,0.10999999940395355];
let _3x=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _3y=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _3z=[(-0.7),(-0.35),0,0.35,0.7];
let _40=[(-0.3),0,0.3];
let _41=[1,1.2000000476837158,1.4500000476837158,1.75];
let _42=[10.5,13,17];
let _43=[5,6.5,8,9.5,11,13,15,17.5,20];
let _44=new _r().$new(0.10000000149011612,0.12999999523162842);
let _45=new _r().$new(0.12999999523162842,0.17000000178813934);
let _46=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_1a,Beats:_15,Seconds:_17};
export const TownHearing$={Most:12,Salted:97,Luck:_23,ShareAt:_28,Along:_1q,Fall:_1y,Cutoff:_1v,CapOver:_1s,OffLine:_25,WindAt:_2b,Strokes:_29,Heard:_22};
export const WindByShape$={Lee:45,At:_3c};
export const TownShape_Room$={make:(...a)=>new _k().$new(...a),fresh:()=>new _k()};
export const SittingAsks$={fresh:()=>new _e()};
export const SitTogether$={make:(...a)=>new _d().$new(...a),fresh:()=>new _d()};
export const PassingTime$={FastestByDefault:30,fresh:()=>new _9()};
export const SitAsked$={fresh:()=>new _b()};
export const SitWords$={SitsDown:" is sitting down to let time pass. Sit too?",GotUp:" got up.",LookedUp:" looked up: somebody or something is there.",StillUp:"Still up: ",WasAsked:" (asked)",Nobody:"Your friend",Code:_1j,Roused:_1k,Asks:_1i,Told:_1l};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _41;},get Contrast(){return _42;},Several_String_Single_FuncOfCharSingle:_3r,Several_Line_Single:_3q,Lasts:_3n,CapitalAt:_3k,LightOf:_3o,Against:_3i,Darkest:_3l};
export const WordsLaid_Line$={fresh:()=>new _x()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _44;},get Skull(){return _45;},fresh:()=>new _z()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _11().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _11()};
export const PersonTurns$={Soft:_1d};
export const FaceNear$={fresh:()=>new _5()};
export const SolidWalk$={FaceKept:_1o,fresh:()=>new _f()};
export const WalkedLine$={At:_3b};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_13,GivesTo:_12};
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
