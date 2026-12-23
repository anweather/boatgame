// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $throw=(what)=>{throw new Error(what);};
const $i=(v)=>((v=Math.trunc(v))>=-2147483648&&v<=2147483647?v|0:-2147483648);
const $rem=(a,b)=>(b===0?$throw('DivideByZeroException'):(a % b)|0);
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
constructor(){this.afterNumber=0;this.before=0.10000000149011612;this.fall=(-1);this.lead=0;this.leadGap=0;this.loud=0.5;this.question=1;this.second=1;this.sentenceGap=0.800000011920929;this.spread=0.10000000149011612;this.stress="first";this.syllable=0.20000000298023224;this.wordGap=0.05999999865889549;}
}
class _1{
constructor(){this.at=new _h();this.size=0;this.turn=0;this.who=0;}
$copy(){const o=new _1();o.at=$copy(this.at);o.size=this.size;o.turn=this.turn;o.who=this.who;return o;}
$set(o){this.at=$copy(o.at);this.size=o.size;this.turn=o.turn;this.who=o.who;}
}
class _2{
constructor(){}
}
class _3{
constructor(){this.at=0;this.ends=false;this.loud=0;this.onset=32;this.pitch=0;this.seconds=0;this.sentence=(-1);this.small=false;this.stressed=false;this.vowel=101;this.word=(-1);}
get End(){{return $f(this.at + this.seconds);
}
}
}
class _4{
constructor(){this.before=new _h();this.stand=new $Table();this.stepped=false;this.wished=new _h();}
Given(c){let $1,$2;{let a;let b=0;
if(($2=this.stand.read(c,($1={v:null}),null),(a=$1.v),$2)){{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){(b=_1w(b,$at(a.room,d).given));
}}
}return b;
}
}
Stand(c,e,f){let $1,$2;{let a;if(((e==null)||(e.length===0))){this.stand.delete(c);
return;
}
if(!($2=this.stand.read(c,($1={v:null}),null),(a=$1.v),$2)){this.stand.set(c,(a=new _6()));
}(a.at=e);
(a.faces=f);
if((a.room.length<e.length)){(a.room=$sized(a.room,e.length,()=>new _5(),true));
}}
}
Step(e,g,l,p,m){let $1,$2,$3;{if((this.stand.size===0)){return g;
}let h=new _g().$new(g.x,g.z).magnitude;
let i=((this.stepped&&(h>9.999999747378752E-06))&&(new _g().$new($f(e.x - this.before.x),$f(e.z - this.before.z)).magnitude<$f(0.30000001192092896*new _g().$new(this.wished.x,this.wished.z).magnitude)));
let j=null;
for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((k.met&&i)){(k.stuck=$f(k.stuck + l));
if(((k.stuck>0.10000000149011612)&&!k.turned)){($1=[true,(-k.side|0),0],(k.turned=$1[0]),(k.side=$1[1]),(k.stuck=$1[2]));
}else{if((k.turned&&((j??(j=((m==null)||m(_2d(g,h)))))===true))){(k.given=_1y(2,$f(k.given + $f(l /((k.given<1)?0.1599999964237213:0.09600000083446503)))));
}}}
else{if(!k.met){($2=[_1w(0,$f(k.given - $f(l / 1.2000000476837158))),0,(k.turned&&(k.given>0))],(k.given=$2[0]),(k.stuck=$2[1]),(k.turned=$2[2]));
}}(k.met=false);
}
}
}}
($3=[e,g,true],(this.before=$3[0]),(this.wished=$3[1]),(this.stepped=$3[2]));
{let n=0;
for(;(n<2);(n=(n + 1|0))){for(let a of this.stand.values()){{{let d=0;
for(;(d<a.at.length);(d=(d + 1|0))){let k=$at(a.room,d);
if((_1m($f($at(a.at,d).y - e.y))>1.399999976158142)){continue;
}if((a.faces !=null)){let o=$at(a.faces,d);
(g=_z(e,g,o.at,_11($f($f(o.at.y - e.y)- p),k.given),$f(2*l),k));
}
(g=_z(e,g,$at(a.at,d),_10(k.given),$f(2*l),k));
}
}
}}
}}
return g;
}
}
}
class _5{
constructor(){this.given=0;this.met=false;this.side=0;this.stuck=0;this.turned=false;}
$copy(){const o=new _5();o.given=this.given;o.met=this.met;o.side=this.side;o.stuck=this.stuck;o.turned=this.turned;return o;}
$set(o){this.given=o.given;this.met=o.met;this.side=o.side;this.stuck=o.stuck;this.turned=o.turned;}
}
class _6{
constructor(){this.at=null;this.faces=null;this.room=$made(0,()=>new _5());}
}
class _7{
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _7();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _8{
constructor(){this.canopies=[];this.rooms=[];}
}
class _9{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _9();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(r){{let q=this.Inside(r);
return((((Math.abs($at(q,0))<=$at(this.size,0))&&(Math.abs($at(q,2))<=$at(this.size,2)))&&($at(q,1)>=(-0.3)))&&($at(q,1)<=$at(this.size,1)));
}
}
Inside(r){{let s=($at(r,0)- $at(this.at,0));
let t=($at(r,2)- $at(this.at,2));
return [((s*this.cos)-(t*this.sin)),($at(r,1)- $at(this.at,1)),((s*this.sin)+(t*this.cos))];
}
}
$new(e,u,v,w,x){{(this.at=e);
(this.size=u);
(this.sin=v);
(this.cos=w);
(this.doors=x);
}
return this;}
}
class _a{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _b{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _c{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _d{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _d();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _e{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _e();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _f{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _f();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(k,y,z,A){{(this.r=k);
(this.g=y);
(this.b=z);
(this.a=A);
}
return this;}
get linear(){{return new _f().$new_Single_Single_Single_Single(_1u(this.r),_1u(this.g),_1u(this.b),this.a);
}
}
}
class _g{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _g();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
Normalize(){{let B=this.magnitude;
if((B>9.999999747378752E-06)){this.$set(_28($copy(this),B));
}else{this.$set(_29());
}}
}
$new(s,C){{(this.x=s);
(this.y=C);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
get normalized(){{let D=new _g().$new(this.x,this.y);
D.Normalize();
return D;
}
}
get sqrMagnitude(){{return $f($f(this.x*this.x)+ $f(this.y*this.y));
}
}
}
class _h{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _h();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(s,C,t){{(this.x=s);
(this.y=C);
(this.z=t);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _i{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _i();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(E){{let A=_1w(0,$f($f(_1m($f(this.x - E.x))- this.w)- E.w));
let z=_1w(0,$f($f(_1m($f(this.y - E.y))- this.h)- E.h));
return _21($f($f(A*A)+ $f(z*z)));
}
}
In(F){{return(($f(_1m(this.x)- this.w)<$f(F*0.5))&&($f(_1m(this.y)- this.h)<0.5));
}
}
Over(E){{return $f(_1w(0,$f(_1y($f(this.x + this.w),$f(E.x + E.w))- _1w($f(this.x - this.w),$f(E.x - E.w))))*_1w(0,$f(_1y($f(this.y + this.h),$f(E.y + E.h))- _1w($f(this.y - this.h),$f(E.y - E.h)))));
}
}
}
class _j{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _k{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _k();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _l{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _m{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _m();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _n{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _h();this.hem=0;this.placed=false;this.pos=new _g();this.share=0;this.side=0;this.size=(-1);this.x=new _o();this.xs=[];this.y=new _o();this.ys=[];}
Best(G,M,L){let $1,$2,$3,$4;{$sorts(G,((A,z)=>{{return $less(A[0],z[0]);
}
}));
let H=Infinity;
{let d=0;
for(;((d<G.length)&&(d<10));(d=(d + 1|0))){let e,z,I,J;let K=$f($at(G,d)[0] +((($1=L)==null?null:$1($at(G,d)[1]))??0));
if((K>=H)){continue;
}(H=K);
($2=$at(G,d),(e=$2[1]),(z=$2[2]),(I=$2[3]),(J=$2[4]));
($3=[z,I,J],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_2q(e.x,e.w,M.x,M.w),_2q(e.y,e.h,M.y,M.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(N,P,O,M,S,R,L){let $1;{let G=[];
for(let z of _2n(N,$f($f($f($f(O.aspect - 0.07999999821186066)*P)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let I of _2z){{let a,Q;if(((I<1)&&($f(R*I)<0.025974001735448837))){continue;
}($1=this.Sized(z,R,I,P,O.aspect),(a=$1[0]),(Q=$1[1]));
this.Weigh(G,z,a,Q,I,M,S,O.aspect);
}
}
}}
this.Best(G,M,L);
}
}
Hang(a,Q,O,T,f,l){let $1;{let M=O.Box(T.at,_2y,T.size);
if((!this.placed||(this.aspect !==O.aspect))){let G=[];
this.Weigh(G,null,a,Q,1,M,f,O.aspect);
if((G.length===0)){return null;
}this.Best(G,M,null);
(this.aspect=O.aspect);
}
let U=this.Keep(new _g().$new(this.x.At(a,M.x,M.w),this.y.At(Q,M.y,M.h)),a,Q,M,f,O.aspect);
(this.pos=(this.placed?_23(this.pos,U,$f(1 - _1t($f((-5)*l)))):U));
(this.placed=true);
let e=this.Keep(this.pos,a,Q,M,f,O.aspect);
return($1=new _i(),($1.x=e.x),($1.y=e.y),($1.w=a),($1.h=Q),($1.ahead=M.ahead),($1.far=M.far),($1.much=1),$1);
}
}
Keep(U,a,Q,M,S,F){let $1,$2,$3;{let V=_1w(0,$f($f($f(F*0.5)- 0.03999999910593033)- a));
let W=_1w(0,$f(0.46000000834465027 - Q));
let X=($1=new _i(),($1.x=_1p(U.x,(-V),V)),($1.y=_1p(U.y,(-W),W)),($1.w=a),($1.h=Q),$1);
if((_2p(X,S)<=0)){return new _g().$new(X.x,X.y);
}this.Rooms(a,Q,M,S,F,X);
let H=Infinity;
let Y=new _g().$new(X.x,X.y);
for(let Z of this.xs){{for(let aa of this.ys){{let ab=_2p(($2=new _i(),($2.x=Z),($2.y=aa),($2.w=a),($2.h=Q),$2),S);
let K=$f($f($f(ab*4000)+((ab>0)?60:0))+ new _g().$new($f(Z - X.x),$f(aa - X.y)).magnitude);
if((K<H)){($3=[K,new _g().$new(Z,aa)],(H=$3[0]),(Y=$3[1]));
}}
}
}}
return Y;
}
}
PlaceLine(N,P,O,T,f,u,l,L){let $1,$2,$3;{let a,Q,ac;(this.head=((this.placed&&(_2c(T.at,this.head).magnitude<1))?_2b(this.head,T.at,$f(1 - _1t($f((-9)*l)))):T.at));
let M=O.Box(this.head,_2y,T.size);
let S=f;
let ad=$copy(O.Box(T.at,_2x,$f(T.size*1.1200000047683716)));
(ad.much=3);
if(ad.In(O.aspect)){S.push($copy(ad));
}let R=_2h(M.far,O.tall,u);
if((((this.block==null)||(this.aspect !==O.aspect))||(this.size !==u))){this.Choose(N,P,O,M,S,R,L);
}($1=[u,O.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,R,this.share,P,O.aspect),(a=$2[0]),(Q=$2[1]),(ac=$2[2]));
(this.em=ac);
let U=this.Keep(new _g().$new(this.x.At(a,M.x,M.w),this.y.At(Q,M.y,M.h)),a,Q,M,S,O.aspect);
if(!this.placed){(this.pos=U);
}(this.placed=true);
let ae=((_27(U,this.pos).magnitude<0.029999999329447746)?U:_23(this.pos,U,$f(1 - _1t($f((-14)*l)))));
(this.pos=this.Keep(ae,a,Q,M,S,O.aspect));
return($3=new _i(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=a),($3.h=Q),($3.ahead=M.ahead),($3.far=M.far),($3.much=1),$3);
}
}
Rooms(a,Q,M,S,F,aj){let $1;{let af;const ag=(D)=>{{this.xs.push(_1p(D,(-V),V));
return;
}
};
const ah=(D)=>{{this.ys.push(_1p(D,(-W),W));
return;
}
};
const ai=(z)=>{{{let J=(-1);
for(;(J<2);(J=(J + 2|0))){ag($f(z.x + $f($f(J)*$f($f(z.w + a)+ 0.012000000104308128))));
ah($f(z.y + $f($f(J)*$f($f(z.h + Q)+ 0.012000000104308128))));
}
}
return;
}
};
let V=$f($f($f(F*0.5)- 0.03999999910593033)- a);
let W=$f(0.46000000834465027 - Q);
(this.xs.length=0);
(this.ys.length=0);
if(((V<0)||(W<0))){return;
}ai(M);
ag(M.x);
ah($f(M.y - $f(0.6000000238418579*M.h)));
ah(M.y);
ah($f(M.y + $f(0.5*M.h)));
for(let z of S){{ai(z);
}}
if(($1=aj,($1 !=null&&((af=$1),true)))){ag(af.x);
ah(af.y);
}
{let I=(-2);
for(;(I<3);(I=(I + 1|0))){ag($f($f($f(I)*0.5)*V));
ah($f($f($f(I)*0.5)*W));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(z,R,I,P,F){{let ac=$f(_1w(_1y($f(R*I),$f($f($f(F - 0.07999999821186066)/ $f(z.wide + $f(2*this.hem)))*P)),0.026000000536441803)/ P);
return [$f($f($f(z.wide*0.5)+ this.hem)*ac),$f($f($f(z.High*0.5)+ this.hem)*ac),ac];
}
}
Weigh(G,z,a,Q,I,M,S,F){let $1;{this.Rooms(a,Q,M,S,F,null);
for(let Z of this.xs){{for(let aa of this.ys){{let e=($1=new _i(),($1.x=Z),($1.y=aa),($1.w=a),($1.h=Q),($1.ahead=M.ahead),($1.far=M.far),$1);
let ab=_2p(e,S);
let J=(($f(Z - a)>=$f(M.x + M.w))?1:(($f(Z + a)<=$f(M.x - M.w))?(-1):0));
let ak=($f(aa + Q)<=$f(M.y - $f(M.h*0.5)));
let X=(M.far<1.7000000476837158);
let K=$f($f($f($f($f($f($f($f($f($f($f(ab*4000)+((ab>0)?60:0))+ $f(e.Apart(M)*7))+ $f(_1w(0,$f($f(2*a)- $f(F*0.6200000047683716)))*1.5))+((z==null)?0:$f($f($f(_1x(0,(z.lines - 3|0)))*0.11999999731779099)+ $f(z.uneven*0.30000001192092896))))+ $f($f(1 - I)*3))+((J !==0)?$f(_1m($f(aa - M.y))*0.800000011920929):(ak?0.1599999964237213:0.10000000149011612)))+(((X&&(J===0))&&!ak)?6:0))+(((X&&(J !==0))&&($f(aa - Q)>M.y))?2:0))-(((J !==0)&&(((M.x>0)?(-1):1)===J))?0.05000000074505806:0))+ $f(_1m(Z)*0.05000000074505806));
G.push([K,e,z,I,J]);
}
}
}}
}
}
}
class _o{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _o();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(am,z,al){{return((this.s !==0)?$f(z + $f($f(this.s)*$f($f(al + am)+ this.gap))):$f(z + $f(this.gap*al)));
}
}
}
class _p{
constructor(){this.ahead=new _h();this.aspect=0;this.eye=new _h();this.right=new _h();this.tall=0;this.up=new _h();}
$copy(){const o=new _p();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(e,am,u){let $1,$2,$3;{let an=_2c(e,this.eye);
let ao=_2a(an,this.ahead);
let s=_2a(an,this.right);
let C=_2a(an,this.up);
let I=$f(u / $f($f(2*this.tall)*_1w($f(ao - 0.09000000357627869),0.10000000149011612)));
let z=($1=new _i(),($1.w=$f(am.x*I)),($1.h=$f(am.y*I)),($1.ahead=ao),($1.far=an.magnitude),($1.much=1),$1);
if((ao>0.11999999731779099)){($2=[$f(s / $f($f(ao*2)*this.tall)),$f(C / $f($f(ao*2)*this.tall))],(z.x=$2[0]),(z.y=$2[1]));
}else{($3=[((s<0)?(-9):9),_1p($f(C / $f($f(_1w(_1m(s),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(z.x=$3[0]),(z.y=$3[1]));
}return z;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(ap,aq,ar,as_,at,F){let $1;{($1=[ap,aq,ar,as_,at,F],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _q(e,av,ax){{let au=new _g().$new($f(e.x - av.x),$f(e.z - av.z));
let aw=_1n(au.x,au.y);
let H=$f(au.magnitude + 0.03999999910593033);
{let I=0;
for(;(I<2);(I=(I + 1|0))){for(let A of _2r){{let M=_24(new _g().$new(_20($f(aw + A)),_1s($f(aw + A))),((I===0)?0.44999998807907104:0.30000001192092896));
if((((_25(au,M).magnitude>H)&&ax($f(e.x + $f(M.x*0.5)),$f(e.z + $f(M.y*0.5))))&&ax($f(e.x + M.x),$f(e.z + M.y)))){return M;
}}
}
}}
return null;
}
}
function _r(e,aA,aB,av){{let ay=new _g().$new($f(av.x - e.x),$f(av.z - e.z));
let az=ay.magnitude;
if(((((az>2.3499999046325684)||(_1m($f(av.y - e.y))>1.600000023841858))||(_22(ay,aA)<=0))||(_1m($f($f(ay.x*aA.y)- $f(ay.y*aA.x)))>=0.8999999761581421))){return 1;
}return _1r($f($f($f(az - 1.2000000476837158)- $f(aB*0.029999999329447746))/ 0.5499999523162842));
}
}
function _s(aK,af,aI,aD){let $2,$3,$4;{const aC=()=>{let $1;{return $f(af.syllable*$f(1 + $f(af.spread*$f($f(2*aD(($1=aE,(aE=($1 + 1|0)),$1)))- 1))));
}
};
let aF=[];
let aG=af.before;
let aE=0;
{let I=0;
for(;(I<$i(af.lead));(I=(I + 1|0))){let aH=aC();
aF.push(($2=new _3(),($2.at=aG),($2.seconds=aH),($2.pitch=aI),($2.loud=$f(af.loud*0.5)),$2));
(aG=$f(aG + aH));
}
}
if((af.lead>0)){(aG=$f(aG + af.leadGap));
}let aJ=_v(aK);
let aL=0;
{let aM=0;
for(;(aM<aJ.length);(aM=(aM + 1|0))){let aN,aO;($3=$at(aJ,aM),(aN=$3[0]),(aO=$3[1]));
let aP=0;
for(let a of aN){{(aP=(aP + _x(a)|0));
}}
let e=0;
{let aQ=0;
for(;(aQ<aN.length);(aQ=(aQ + 1|0))){let aR=_x($at(aN,aQ));
let aS=_w($at(aN,aQ));
let aT=((aR===1)&&_t($at(aN,aQ)));
{let I=0;
for(;(I<aR);(I=(I + 1|0)),(e=(e + 1|0))){let aH=aC();
let aU=((af.stress==="first")?(I===0):((af.stress==="last")?(I===(aR - 1|0)):false));
let aV=((aP - 1|0)- e|0);
let aW=aI;
if((aO&&(aV<2))){(aW=$f(aW + $f($f(af.question*$f((2 - aV|0)))/ 2)));
}else{if((!aO&&(aV<3))){(aW=$f(aW + $f($f(af.fall*$f((3 - aV|0)))/ 3)));
}}let aX=$f($f(af.loud*((aU||(af.stress==="even"))?1:0.75))*((Math.imul(e,2)>=aP)?af.second:1));
aF.push(($4=new _3(),($4.at=aG),($4.seconds=aH),($4.pitch=aW),($4.loud=aX),($4.stressed=aU),($4.small=aT),($4.ends=(aV===0)),($4.word=aL),($4.sentence=aM),($4.onset=$at(aS,I)[0]),($4.vowel=$at(aS,I)[1]),$4));
(aG=$f(aG + aH));
}
}
(aL=(aL + 1|0));
if((aQ<(aN.length - 1|0))){(aG=$f(aG + af.wordGap));
if(_12($at(aN,aQ))){(aG=$f(aG + af.afterNumber));
}}
}
}
if((aM<(aJ.length - 1|0))){(aG=$f(aG + af.sentenceGap));
}}
}
return aF;
}
}
function _t(aY){{return Murmur_smallWords.has($trim($lower(aY),[46,44,63,33,59,58,39]));
}
}
function _u(aF){{return((aF.length===0)?0:$at(aF,(aF.length - 1|0)).End);
}
}
function _v(aZ){{let G=[];
let aK=[];
for(let ba of aZ.split($char(32))){{if((ba.length===0)){continue;
}if((_x(ba)>0)){aK.push(ba);
}let bb=$code(ba,(ba.length - 1|0));
if((((bb===46)||(bb===63))||(bb===33))){if((aK.length>0)){G.push([aK,(bb===63)]);
}(aK=[]);
}
}
}
if((aK.length>0)){G.push([aK,false]);
}return G;
}
}
function _w(aY){{let G=[];
for(let bc of $lower(aY).split($char(45))){{let U=_x(bc);
let au=G.length;
let bd=32;
let be=32;
for(let bf of $chars(bc)){{if(!$letter(bf)){continue;
}if(("aeiouy".indexOf($char(bf))<0)){(bd=bf);
}else{if(("aeiouy".indexOf($char(be))<0)){if(((G.length - au|0)<U)){G.push([bd,bf]);
}(bd=32);
}
}(be=bf);
}
}
{while((((G.length - au|0)<U))){G.push([bd,101]);
}}
}
}
return G;
}
}
function _x(aY){{let aE=0;
for(let bc of $lower(aY).split($char(45))){{let bg=0;
let bh=0;
let bi=false;
for(let bf of $chars(bc)){{if(!$letter(bf)){continue;
}(bh=(bh + 1|0));
let D=("aeiouy".indexOf($char(bf))>=0);
if((D&&!bi)){(bg=(bg + 1|0));
}(bi=D);
}
}
if((bh===0)){continue;
}let bj=$text($chars(bc).filter((v)=>$letter(v)));
if((((bg>1)&&bj.endsWith("e"))&&!bj.endsWith("le"))){(bg=(bg - 1|0));
}(aE=(aE + Math.max(1,bg)|0));
}
}
return aE;
}
}
function _y(s){{(s=_1r(s));
return $f($f(s*s)*$f(3 - $f(2*s)));
}
}
function _z(e,g,bk,bn,bq,k){{let au=new _g().$new($f(e.x - bk.x),$f(e.z - bk.z));
let M=new _g().$new(g.x,g.z);
let bl=au.magnitude;
let bm=M.sqrMagnitude;
if((((bn<=0)||(bm<1.000000013351432E-10))||(_22(au,M)>=0))){return g;
}let bo=_1r($f((-_22(au,M))/ bm));
let H=_25(au,_24(M,bo)).magnitude;
let bp=_1y(bn,$f(bl + bq));
if((H>=$f(bp - 9.999999747378752E-06))){return g;
}(k.met=true);
let aw=((bl>9.999999747378752E-05)?_28(au,bl):_26(M.normalized));
let br=new _g().$new(aw.y,(-aw.x));
let aB=M.magnitude;
let bs=_22(M,br);
if(((k.side===0)||(!k.turned&&(_1m(bs)>$f(0.30000001192092896*aB))))){(k.side=((bs<0)?(-1):1));
}if(($f(bs*$f(k.side))<$f(0.800000011920929*aB))){(bs=$f($f(0.800000011920929*aB)*$f(k.side)));
}let ay=_25(au,_24(br,bs));
if((ay.magnitude<bp)){(ay=_24(ay.normalized,bp));
}let bt=_27(ay,au);
let b=_1w(aB,((bl<bn)?bq:0));
if((bt.magnitude>b)){(bt=_24(bt.normalized,b));
}return new _h().$new_Single_Single_Single(bt.x,g.y,bt.y);
}
}
function _10(bu){{return $f(0.46000000834465027*_1r($f(2 - bu)));
}
}
function _11(as_,bu){{let bv=_21(_1w(0,$f(0.5625 - $f(as_*as_))));
let bw=$f(0.5600000023841858*_1y(1,$f(bv / 0.75)));
return((bu<=1)?_1v($f($f(bv + 0.11999999731779099)+ 0.03999999910593033),bw,bu):$f(bw*_1w(0,$f(2 - bu))));
}
}
function _12(aY){{let a=$lower($trim(aY,[46,44,63,33,59,58]));
for(let bc of a.split($char(45))){{if(((bc.length>0)&&((((_2s.indexOf(bc)>0)||(_2t.indexOf(bc)>1))||(bc==="hundred"))||(bc==="thousand")))){return true;
}}}
return false;
}
}
function _13(by,bz){let $1;{let Y=(-1);
let bx=0;
{let d=0;
for(;(d<by.canopies.length);(d=(d + 1|0))){let bf=$at(by.canopies,d);
if(($at(bf,1)<($at(bz,1)+ 1))){continue;
}let bA=_14(((1.25 -(_1b(($at(bf,0)- $at(bz,0)),($at(bf,2)- $at(bz,2)))/ $at(bf,3)))/ 0.65));
if((bA>bx)){($1=[d,bA],(Y=$1[0]),(bx=$1[1]));
}}
}
return [Y,bx];
}
}
function _14(D){{return Math.max(0,Math.min(1,D));
}
}
function _15(k,A,z,bB,bC){let $1;{let r=k.Inside(A);
let q=k.Inside(z);
($1=[0,1],(bB.v=$1[0]),(bC.v=$1[1]));
{let d=0;
for(;(d<3);(d=(d + 1|0))){let bD=((d===1)?(-0.3):(-$at(k.size,d)));
let bE=$at(k.size,d);
let an=($at(q,d)- $at(r,d));
if((Math.abs(an)<1E-06)){if((($at(r,d)<bD)||($at(r,d)>bE))){return false;
}continue;
}
let J=((bD - $at(r,d))/ an);
let aG=((bE - $at(r,d))/ an);
(bB.v=Math.max(bB.v,Math.min(J,aG)));
(bC.v=Math.min(bC.v,Math.max(J,aG)));
}
}
return(bB.v<bC.v);
}
}
function _16(bF){{return(16000*Math.pow(0.02812499925494194,bF));
}
}
function _17(k,r){{let Y=9;
for(let an of k.doors){{(Y=Math.min(Y,_1a(an,r)));
}}
return Y;
}
}
function _18(by,bz,e){let $1,$2,$3;{let bG=0;
for(let k of by.rooms){{let bB,bC;if(!($3=_15(k,bz,e,($1={v:null}),($2={v:null})),(bB=$1.v),(bC=$2.v),$3)){continue;
}for(let aG of [bB,bC]){{if(((aG<=0)||(aG>=1))){continue;
}let bH=_17(k,[($at(bz,0)+(($at(e,0)- $at(bz,0))*aG)),($at(bz,1)+(($at(e,1)- $at(bz,1))*aG)),($at(bz,2)+(($at(e,2)- $at(bz,2))*aG))]);
if(k.Holds(bz)){(bH=Math.min(bH,_17(k,bz)));
}(bG=(bG +(0.35 +(0.65*_14(((bH - 0.8)/ 2.6))))));
}
}
if(((bG*0.75)>=1)){return 1;
}}
}
return(bG*0.75);
}
}
function _19(X,az,an,bJ){{if((an>=az)){return 0;
}let bI=_14(((an -(az*0.6))/(az*0.4)));
return(((an<=X)?1:Math.pow((X / an),bJ))*(1 -((bI*bI)*(3 -(2*bI)))));
}
}
function _1a(A,z){{return Math.sqrt((((($at(A,0)- $at(z,0))*($at(A,0)- $at(z,0)))+(($at(A,1)- $at(z,1))*($at(A,1)- $at(z,1))))+(($at(A,2)- $at(z,2))*($at(A,2)- $at(z,2)))));
}
}
function _1b(s,t){{return Math.sqrt(((s*s)+(t*t)));
}
}
function _1c(bF){{return Math.pow(10,(((-12)*bF)/ 20));
}
}
function _1d(bM,by,bz,bQ){let $7,$8,$9;{let bK,bx;const bL=(d,bO,bP,bA)=>{let $1,$2,$3,$4,$5,$6;{let J=$at(bM.sounds,d);
let bn=(J.place==="round");
let bN=(bn||(J.place==="canopy"));
let e=(bn?bz:_1h(bM,J,bO,(bP??new _d()),bz,bK,by));
if((e==null)){return;
}let aX=((((J.level*bA)*((($1=bP)==null?null:$1.loud)??1))*(bN?(bn?1:bx):_19(J.near,J.far,_1a(e,bz),J.steep)))*(J.wind?_1l(bQ.clock):1));
if((aX<0.004)){return;
}let bF=(bN?(bR?0.75:0):_18(by,bz,e));
let bS=(((!bR&&(bK>=0))&&!bN)&&(_1b(($at(e,0)- $at($at(by.canopies,bK),0)),($at(e,2)- $at($at(by.canopies,bK),2)))<$at($at(by.canopies,bK),3)));
(aX=(aX*(_1c(bF)*(bS?(1 +(0.25*bx)):1))));
if((aX<0.004)){return;
}let bT=(bN?0:(bR?0.12:(0.06 +((bS?0.3:0.1)*bx))));
G.push(($2=new _e(),($2.sound=d),($2.spot=bO),($2.k=((($3=bP)==null?null:$3.k)??0n)),($2.stroke=(bP !=null)),($2.clip=J.clip),($2.at=e),($2.loud=aX),($2.dull=bF),($2.wet=bT),($2.start=((($4=bP)==null?null:$4.start)??0)),($2.pitch=((($5=bP)==null?null:$5.pitch)??1)),($2.take=((($6=bP)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_13(by,bz),(bK=$7[0]),(bx=$7[1]));
let bR=$list(by.rooms).some((v)=>((k)=>{{return k.Holds(bz);
}
})(v));
let G=[];
{let d=0;
for(;(d<bM.sounds.length);(d=(d + 1|0))){let J=$at(bM.sounds,d);
if((J.walks !=null)){continue;
}let bU=bM.clips.get(J.clip);
if(!Number.isNaN(J.when)){let bV;let bW=(($8=bQ.evening,($8 !=null&&((bV=$8),true)))?(bV - J.when):(-Infinity));
if(((bW>(-0.25))&&(bW<$at($at(bU.takes,0),1)))){bL(d,0,($9=new _d(),($9.k=BigInt(bQ.jumps)),($9.start=(bQ.clock - bW)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let bO=0;
for(;(bO<J.Spots);(bO=(bO + 1|0))){if(bU.Loops){bL(d,bO,null,(_1i(J.hours,bQ.hour)*((J.wet !=null)?($at(J.wet,0)+(($at(J.wet,1)- $at(J.wet,0))*bQ.wet)):1)));
continue;
}
let bX=($most($list(bU.takes),((aG)=>{{return $at(aG,1);
}
}))*1.3);
for(let I of _1j(bM,d,bO,(bQ.clock - bX),(bQ.clock + 0.25),bQ)){{if(((I.start +($at($at(bU.takes,I.take),1)/ I.pitch))>bQ.clock)){bL(d,bO,I,1);
}}}
}
}
}
}
return $list($list($then($order(G,((D)=>{{return D.loud;
}
}),-1),((D)=>{{return D.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _1e(bY,A,z,bZ){{{let Q=(((((((Math.imul((bY>>>0),374761393)>>>0)^(Math.imul((A>>>0),668265263)>>>0))>>>0)^(Math.imul((z>>>0),1274126177)>>>0))>>>0)^(Math.imul((bZ>>>0),1103515245)>>>0))>>>0);
(Q=(Math.imul(((Q ^(Q>>>15))>>>0),2246822519)>>>0));
(Q=(Math.imul(((Q ^(Q>>>13))>>>0),3266489917)>>>0));
return(((Q ^(Q>>>16))>>>0)/ 4294967296);
}
}
}
function _1f(N,r){let $1;{let Y=$at(N,0);
let H=Infinity;
{let d=1;
for(;(d<N.length);(d=(d + 1|0))){let A=$at(N,(d - 1|0));
let z=$at(N,d);
let s=($at(z,0)- $at(A,0));
let C=($at(z,1)- $at(A,1));
let t=($at(z,2)- $at(A,2));
let ca=((s*s)+(t*t));
let aG=_14((((($at(r,0)- $at(A,0))*s)+(($at(r,2)- $at(A,2))*t))/((ca===0)?1:ca)));
let q=[($at(A,0)+(s*aG)),($at(A,1)+(C*aG)),($at(A,2)+(t*aG))];
let cb=_1a(q,r);
if((cb<H)){($1=[q,cb],(Y=$1[0]),(H=$1[1]));
}}
}
return Y;
}
}
function _1g(N,r){{return _1a(_1f(N,r),r);
}
}
function _1h(bM,J,bO,cc,bz,bK,by){{if((J.at !=null)){return $at(J.at,bO);
}if((J.line !=null)){return _1f(J.line,bz);
}if((J.paths !=null)){let A=$at($at(J.paths,bO),0);
let z=$at($at(J.paths,bO),1);
return [($at(A,0)+(($at(z,0)- $at(A,0))*cc.along)),($at(A,1)+(($at(z,1)- $at(A,1))*cc.along)),($at(A,2)+(($at(z,2)- $at(A,2))*cc.along))];
}
if((bK<0)){return null;
}let bf=$at(by.canopies,bK);
if((J.place !=="rim")){return [($at(bf,0)+(($at(bz,0)- $at(bf,0))*0.6)),$at(bf,1),($at(bf,2)+(($at(bz,2)- $at(bf,2))*0.6))];
}let aA=(Math.atan2(($at(bz,2)- $at(bf,2)),($at(bz,0)- $at(bf,0)))+(2.4*(_1k(bM.seed,BigInt(bK),cc.k,9)- 0.5)));
return [($at(bf,0)+(Math.cos(aA)*$at(bf,3))),($at(bz,1)- 1.4),($at(bf,2)+(Math.sin(aA)*$at(bf,3)))];
}
}
function _1i(cd,ce){{if((cd==null)){return 1;
}let Q=(((ce % 24)+ 24)% 24);
{let d=0;
for(;(d<cd.length);(d=(d + 1|0))){let A=$at(cd,d);
let z=$at(cd,$rem((d + 1|0),cd.length));
let bX=((($at(z,0)- $at(A,0))+ 24)% 24);
let bV=(((Q - $at(A,0))+ 24)% 24);
if((bX===0)){(bX=24);
}if((bV<=bX)){return($at(A,1)+((($at(z,1)- $at(A,1))*bV)/ bX));
}}
}
return 0;
}
}
function _1j(bM,d,bO,au,ay,bQ){let $1,$2;{let J=$at(bM.sounds,d);
let cf=[];
let ad=BigInt((Math.imul(d,97)+ bO|0));
let cg=(($1=J.paths)==null?null:$at($1,bO));
let ao=((cg !=null)?(_1a($at(cg,0),$at(cg,1))/ J.pace):((J.bout !=null)?$at(J.bout,0):0));
let bn=((ao>0)?(ao +((J.rests>=0)?J.rests:$at(J.bout,1))):0);
let bA=((_1i(J.hours,bQ.hour)*((J.wet !=null)?($at(J.wet,0)+(($at(J.wet,1)- $at(J.wet,0))*bQ.wet)):1))*(J.stirred?bQ.stirred:1));
let am=(bM.clips.get(J.clip).takes.length>>1);
let ch=((J.pitch !=null)?$at(J.pitch,0):0.95);
let P=((J.pitch !=null)?$at(J.pitch,1):1.06);
{let I=$l($dl(Math.floor((au / J.every)))- 1n);
for(;((Number(I)*J.every)<=ay);(I=$l(I + 1n))){let ci=((Number(I)+(J.loose*_1k(bM.seed,ad,I,1)))*J.every);
if(((ci<au)||(ci>ay))){continue;
}let bm=0;
let cj=_1k(bM.seed,ad,I,2);
if((bn>0)){let ck=(ci +(bn*_1k(bM.seed,ad,0n,3)));
let cl=$dl(Math.floor((ck / bn)));
(bm=((ck -(Number(cl)*bn))/ ao));
if((bm>1)){continue;
}if((_1k(bM.seed,ad,cl,4)<0.5)){(bm=(1 - bm));
}(cj=_1k(bM.seed,ad,cl,5));
}
if((cj>=bA)){continue;
}cf.push(($2=new _d(),($2.spot=bO),($2.k=I),($2.start=ci),($2.along=bm),($2.take=((am>0)?(Math.imul(Number(BigInt.asIntN(32,(I&1n))),am)+ $i(Math.floor((_1k(bM.seed,ad,I,6)*am)))|0):0)),($2.pitch=(ch +((P - ch)*_1k(bM.seed,ad,I,7)))),($2.loud=(0.72 +(0.28*_1k(bM.seed,ad,I,8)))),$2));
}
}
return cf;
}
}
function _1k(bY,A,z,bZ){{return _1e(bY,Number(BigInt.asIntN(32,A)),Number(BigInt.asIntN(32,z)),bZ);
}
}
function _1l(cm){{return((0.62 +(0.24*Math.sin(((cm*0.19)+(1.7*Math.sin((cm*0.037)))))))+(0.14*Math.sin(((cm*0.43)+ 2))));
}
}
function _1m(o){{return Math.abs(o);
}
}
function _1n(C,s){{return $f(Math.atan2(C,s));
}
}
function _1o(o){{return $f(Math.ceil(o));
}
}
function _1p(cn,co,cp){{if((cn<co)){(cn=co);
}else{if((cn>cp)){(cn=cp);
}}return cn;
}
}
function _1q(cn,co,cp){{if((cn<co)){(cn=co);
}else{if((cn>cp)){(cn=cp);
}}return cn;
}
}
function _1r(cn){{if((cn<0)){return 0;
}if((cn>1)){return 1;
}return cn;
}
}
function _1s(o){{return $f(Math.cos(o));
}
}
function _1t(cq){{return $f(Math.exp(cq));
}
}
function _1u(cn){{return((cn<=0.040449999272823334)?$f(cn / 12.920000076293945):_1z($f($f(cn + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _1v(A,z,aG){{return $f(A + $f($f(z - A)*_1r(aG)));
}
}
function _1w(A,z){{return((A>z)?A:z);
}
}
function _1x(A,z){{return((A>z)?A:z);
}
}
function _1y(A,z){{return((A<z)?A:z);
}
}
function _1z(o,r){{return $f(Math.pow(o,r));
}
}
function _20(o){{return $f(Math.sin(o));
}
}
function _21(o){{return $f(Math.sqrt(o));
}
}
function _22(cr,cs){{return $f($f(cr.x*cs.x)+ $f(cr.y*cs.y));
}
}
function _23(A,z,aG){{(aG=_1r(aG));
return new _g().$new($f(A.x + $f($f(z.x - A.x)*aG)),$f(A.y + $f($f(z.y - A.y)*aG)));
}
}
function _24(A,an){{return new _g().$new($f(A.x*an),$f(A.y*an));
}
}
function _25(A,z){{return new _g().$new($f(A.x + z.x),$f(A.y + z.y));
}
}
function _26(A){{return new _g().$new((-A.x),(-A.y));
}
}
function _27(A,z){{return new _g().$new($f(A.x - z.x),$f(A.y - z.y));
}
}
function _28(A,an){{return new _g().$new($f(A.x / an),$f(A.y / an));
}
}
function _29(){{return new _g().$new(0,0);
}
}
function _2a(cr,cs){{return $f($f($f(cr.x*cs.x)+ $f(cr.y*cs.y))+ $f(cr.z*cs.z));
}
}
function _2b(A,z,aG){{(aG=_1r(aG));
return new _h().$new_Single_Single_Single($f(A.x + $f($f(z.x - A.x)*aG)),$f(A.y + $f($f(z.y - A.y)*aG)),$f(A.z + $f($f(z.z - A.z)*aG)));
}
}
function _2c(A,z){{return new _h().$new_Single_Single_Single($f(A.x - z.x),$f(A.y - z.y),$f(A.z - z.z));
}
}
function _2d(A,an){{return new _h().$new_Single_Single_Single($f(A.x / an),$f(A.y / an),$f(A.z / an));
}
}
function _2e(bm,cu){{let bD=0;
let bE=(bm.length - 1|0);
{while((((bE - bD|0)>1))){let ct=((bD + bE|0)/ 2|0);
if(($at(bm,ct)<=cu)){(bD=ct);
}else{(bE=ct);
}}
}
let aH=$f($at(bm,bE)- $at(bm,bD));
return [bD,((aH>9.999999747378752E-06)?$f($f(cu - $at(bm,bD))/ aH):0)];
}
}
function _2f(A,z){{return $f($f(_1w(A,z)+ 0.05000000074505806)/ $f(_1y(A,z)+ 0.05000000074505806));
}
}
function _2g(N,cF){let $1,$2;{let cv=new _j();
let G=N.words;
let cw=N.wide;
let cx=N.space;
let cy=(-cx);
for(let cz of cw){{(cy=$f(cy + $f(cz + cx)));
}}
let s=0;
let cA=(-1);
let aY=0;
let cB=0;
let cC=0;
let cD=0;
{let d=0;
for(;(d<G.length);(d=(d + 1|0))){let cE=((d>0)&&_2j($at(G,(d - 1|0))));
if(cE){(cB=(cB + 1|0));
}if((((cA<0)||($f($f(s + cx)+ $at(cw,d))>cF))||((cE&&(s>$f(cF*0.44999998807907104)))&&(cy>$f(cF*0.30000001192092896))))){if(((cA>=0)&&cE)){(cC=(cC + 1|0));
}(cA=(cA + 1|0));
cv.rows.push(0);
(s=(-cx));
(cD=0);
}
(s=$f(s + cx));
let cG=((_x($at(G,d))>0)?aY:_1x(0,(aY - 1|0)));
cv.parts.push(($1=new _m(),($1.row=cA),($1.word=cG),($1.from=s),($1.to=$f(s + $at(cw,d))),$1));
if((N.advance==null)){(s=$f(s + $at(cw,d)));
}else{for(let bf of $chars($at(G,d))){{cv.letters.push(($2=new _k(),($2.c=bf),($2.x=s),($2.row=cA),($2.word=cG),($2.part=d),$2));
(s=$f(s + N.advance(bf)));
}
}
}$put(cv.rows,cA,s);
(cy=$f(cy - $f($at(cw,d)+ cx)));
(cD=(cD + 1|0));
if((_x($at(G,d))>0)){(aY=(aY + 1|0));
}}
}
(cv.lines=cv.rows.length);
for(let k of cv.rows){{(cv.wide=_1w(cv.wide,k));
}}
if((cv.lines>1)){(cv.uneven=$f($f(_1w(0,$f(0.550000011920929 - $f($back(cv.rows,1,$at)/ cv.wide)))+((cD<2)?0.30000001192092896:0))+(((cB>0)&&(cC===0))?0.25:0)));
}return cv;
}
}
function _2h(cu,at,u){{let I=$at(_2u,_1q(u,0,(_2u.length - 1|0)));
return _1p($f($f(0.05999999865889549*I)/ $f($f(2*_1w(cu,0.10000000149011612))*at)),_1y($f(0.026000000536441803*I),0.05000000074505806),0.05000000074505806);
}
}
function _2i(cH,cI){{return _1w(0.004000000189989805,$f($f($f(cH + 0.05000000074505806)/ $at(_2v,_1q(cI,0,(_2v.length - 1|0))))- 0.05000000074505806));
}
}
function _2j(aY){let $1;{return($1=$back(aY,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _2k(aK,cJ){{return $f($f(cJ + $f($f(aK.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _2l(bf){{return $f($f($f(0.2125999927520752*bf.linear.r)+ $f(0.7152000069618225*bf.linear.g))+ $f(0.0722000002861023*bf.linear.b));
}
}
function _2m(aN,cK){let $1;{let cz=($1=new _l(),($1.words=aN.split($char(32)).filter((v)=>v)),($1.space=$f(cK(32)*1.100000023841858)),($1.advance=cK),$1);
(cz.wide=$made(cz.words.length,()=>0));
{let d=0;
for(;(d<cz.words.length);(d=(d + 1|0))){for(let bf of $chars($at(cz.words,d))){{$put(cz.wide,d,$f($at(cz.wide,d)+ cK(bf)));
}}
}}
return cz;
}
}
function _2n(N,b){{const bL=(cF)=>{{let z=_2g(N,cF);
if(((z.wide<=$f(_1w(b,cL)+ 9.999999747378752E-05))&&!G.some((v)=>((E)=>{{return((E.lines===z.lines)&&(_1m($f(E.wide - z.wide))<0.0010000000474974513));
}
})(v)))){G.push(z);
}return;
}
};
let G=[];
let cL=0;
let ca=_2g(N,1000000).wide;
for(let cz of N.wide){{(cL=_1w(cL,cz));
}}
for(let cM of _2w){{let cN=_1w(cL,_1y(cM,b));
bL($f(cN + 0.0010000000474974513));
bL($f(_1w(cL,_1y(cN,$f($f(ca / _1o($f(ca / cN)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return G;
}
}
function _2o(aK,b,cK){{return _2n(_2m(aK,cK),b);
}
}
function _2p(A,S){{let J=0;
for(let z of S){{if(((_1m($f(A.x - z.x))<$f($f(A.w + z.w)- 9.999999974752427E-07))&&(_1m($f(A.y - z.y))<$f($f(A.h + z.h)- 9.999999974752427E-07)))){(J=$f(J + $f($f(A.Over(z)*z.much)+ 9.999999974752427E-07)));
}}}
return J;
}
}
function _2q(A,a,z,al){let $1,$2,$3;{return(($f(A - a)>=$f($f(z + al)- 9.999999747378752E-06))?($1=new _o(),($1.s=1),($1.gap=_1w(0,$f($f($f(A - a)- z)- al))),$1):(($f(A + a)<=$f($f(z - al)+ 9.999999747378752E-06))?($2=new _o(),($2.s=(-1)),($2.gap=_1w(0,$f($f($f(z - al)- A)- a))),$2):($3=new _o(),($3.gap=$f($f(A - z)/ al)),$3)));
}
}
let _2r=[0,0.6000000238418579,(-0.6000000238418579),1.149999976158142,(-1.149999976158142),1.600000023841858,(-1.600000023841858)];
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _2s=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _2t=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _2u=[1,1.2000000476837158,1.4500000476837158,1.75];
let _2v=[10.5,13,17];
let _2w=[5,6.5,8,9.5,11,13,15,17.5,20];
let _2x=new _g().$new(0.10000000149011612,0.12999999523162842);
let _2y=new _g().$new(0.12999999523162842,0.17000000178813934);
let _2z=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_x,Beats:_s,Seconds:_u};
export const TownHearing$={Most:12,Salted:97,Luck:_1e,ShareAt:_1i,Fall:_19,Cutoff:_16,CapOver:_13,OffLine:_1g,Strokes:_1j,Heard:_1d};
export const TownShape_Room$={make:(...a)=>new _9().$new(...a),fresh:()=>new _9()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _2u;},get Contrast(){return _2v;},Several_String_Single_FuncOfCharSingle:_2o,Several_Line_Single:_2n,Lasts:_2k,CapitalAt:_2h,LightOf:_2l,Against:_2f,Darkest:_2i};
export const WordsLaid_Line$={fresh:()=>new _l()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _2x;},get Skull(){return _2y;},fresh:()=>new _n()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _p().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _p()};
export const PersonTurns$={Soft:_y};
export const FaceNear$={fresh:()=>new _1()};
export const SolidWalk$={FaceKept:_11,fresh:()=>new _4()};
export const WalkedLine$={At:_2e};
export const FolkManners$={Clears:0.8999999761581421,Gives:0.8999999761581421,Back:1.75,GoesOn:_r,GivesTo:_q};
export const Color$={fresh:()=>new _f()};
export const Vector3$={fresh:()=>new _h()};
export const CityMurmur$={fresh:()=>new _0()};
export const TownNow$={fresh:()=>new _7()};
export const TownShape$={fresh:()=>new _8()};
export const TownSounds$={fresh:()=>new _a()};
export const TownSounds_Clip$={fresh:()=>new _b()};
export const TownSounds_Sound$={fresh:()=>new _c()};
