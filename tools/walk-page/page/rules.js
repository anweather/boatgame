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
constructor(){this.at=new _e();this.size=0;this.turn=0;this.who=0;}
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
constructor(){this.clock=0;this.evening=null;this.hour=0;this.jumps=0;this.stirred=0;this.wet=0;}
$copy(){const o=new _4();o.clock=this.clock;o.evening=this.evening;o.hour=this.hour;o.jumps=this.jumps;o.stirred=this.stirred;o.wet=this.wet;return o;}
$set(o){this.clock=o.clock;this.evening=o.evening;this.hour=o.hour;this.jumps=o.jumps;this.stirred=o.stirred;this.wet=o.wet;}
}
class _5{
constructor(){this.canopies=[];this.rooms=[];}
}
class _6{
constructor(){this.at=null;this.cos=0;this.doors=null;this.sin=0;this.size=null;}
$copy(){const o=new _6();o.at=this.at;o.cos=this.cos;o.doors=this.doors;o.sin=this.sin;o.size=this.size;return o;}
$set(o){this.at=o.at;this.cos=o.cos;this.doors=o.doors;this.sin=o.sin;this.size=o.size;}
Holds(b){{let a=this.Inside(b);
return((((Math.abs($at(a,0))<=$at(this.size,0))&&(Math.abs($at(a,2))<=$at(this.size,2)))&&($at(a,1)>=(-0.3)))&&($at(a,1)<=$at(this.size,1)));
}
}
Inside(b){{let c=($at(b,0)- $at(this.at,0));
let d=($at(b,2)- $at(this.at,2));
return [((c*this.cos)-(d*this.sin)),($at(b,1)- $at(this.at,1)),((c*this.sin)+(d*this.cos))];
}
}
$new(e,f,g,h,i){{(this.at=e);
(this.size=f);
(this.sin=g);
(this.cos=h);
(this.doors=i);
}
return this;}
}
class _7{
constructor(){this.clips=new $Table();this.seed=0;this.sounds=[];}
}
class _8{
constructor(){this.takes=null;}
get Loops(){{return(this.takes==null);
}
}
}
class _9{
constructor(){this.at=null;this.bout=null;this.clip=null;this.every=0;this.far=0;this.hours=null;this.level=0;this.line=null;this.loose=0;this.near=0;this.pace=0;this.paths=null;this.pitch=null;this.place=null;this.rests=(-1);this.steep=1;this.stirred=false;this.walks=null;this.wet=null;this.when=NaN;this.wind=false;}
get Spots(){let $1,$2;{return((($1=this.at)==null?null:$1.length)??((($2=this.paths)==null?null:$2.length)??1));
}
}
}
class _a{
constructor(){this.along=0;this.k=0n;this.loud=0;this.pitch=0;this.spot=0;this.start=0;this.take=0;}
$copy(){const o=new _a();o.along=this.along;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.spot=this.spot;o.start=this.start;o.take=this.take;return o;}
$set(o){this.along=o.along;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.spot=o.spot;this.start=o.start;this.take=o.take;}
}
class _b{
constructor(){this.at=null;this.clip=null;this.dull=0;this.k=0n;this.loud=0;this.pitch=0;this.sound=0;this.spot=0;this.start=0;this.stroke=false;this.take=0;this.wet=0;}
$copy(){const o=new _b();o.at=this.at;o.clip=this.clip;o.dull=this.dull;o.k=this.k;o.loud=this.loud;o.pitch=this.pitch;o.sound=this.sound;o.spot=this.spot;o.start=this.start;o.stroke=this.stroke;o.take=this.take;o.wet=this.wet;return o;}
$set(o){this.at=o.at;this.clip=o.clip;this.dull=o.dull;this.k=o.k;this.loud=o.loud;this.pitch=o.pitch;this.sound=o.sound;this.spot=o.spot;this.start=o.start;this.stroke=o.stroke;this.take=o.take;this.wet=o.wet;}
get Key(){{return(this.stroke?('' + String(this.sound)+ " " + String(this.spot)+ " " + String(this.k)):('' + String(this.sound)+ " " + String(this.spot)));
}
}
}
class _c{
constructor(){this.a=0;this.b=0;this.g=0;this.r=0;}
$copy(){const o=new _c();o.a=this.a;o.b=this.b;o.g=this.g;o.r=this.r;return o;}
$set(o){this.a=o.a;this.b=o.b;this.g=o.g;this.r=o.r;}
$new_Single_Single_Single_Single(j,k,l,m){{(this.r=j);
(this.g=k);
(this.b=l);
(this.a=m);
}
return this;}
get linear(){{return new _c().$new_Single_Single_Single_Single(_1k(this.r),_1k(this.g),_1k(this.b),this.a);
}
}
}
class _d{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _d();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
$new(c,n){{(this.x=c);
(this.y=n);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f(this.x*this.x)+ $f(this.y*this.y))));
}
}
}
class _e{
constructor(){this.x=0;this.y=0;this.z=0;}
$copy(){const o=new _e();o.x=this.x;o.y=this.y;o.z=this.z;return o;}
$set(o){this.x=o.x;this.y=o.y;this.z=o.z;}
$new_Single_Single_Single(c,n,d){{(this.x=c);
(this.y=n);
(this.z=d);
}
return this;}
get magnitude(){{return $f(Math.sqrt($f($f($f(this.x*this.x)+ $f(this.y*this.y))+ $f(this.z*this.z))));
}
}
}
class _f{
constructor(){this.ahead=0;this.far=0;this.h=0;this.much=0;this.w=0;this.x=0;this.y=0;}
$copy(){const o=new _f();o.ahead=this.ahead;o.far=this.far;o.h=this.h;o.much=this.much;o.w=this.w;o.x=this.x;o.y=this.y;return o;}
$set(o){this.ahead=o.ahead;this.far=o.far;this.h=o.h;this.much=o.much;this.w=o.w;this.x=o.x;this.y=o.y;}
Apart(o){{let m=_1l(0,$f($f(_1e($f(this.x - o.x))- this.w)- o.w));
let l=_1l(0,$f($f(_1e($f(this.y - o.y))- this.h)- o.h));
return _1p($f($f(m*m)+ $f(l*l)));
}
}
In(p){{return(($f(_1e(this.x)- this.w)<$f(p*0.5))&&($f(_1e(this.y)- this.h)<0.5));
}
}
Over(o){{return $f(_1l(0,$f(_1n($f(this.x + this.w),$f(o.x + o.w))- _1l($f(this.x - this.w),$f(o.x - o.w))))*_1l(0,$f(_1n($f(this.y + this.h),$f(o.y + o.h))- _1l($f(this.y - this.h),$f(o.y - o.h)))));
}
}
}
class _g{
constructor(){this.letters=[];this.lines=0;this.parts=[];this.rows=[];this.uneven=0;this.wide=0;}
get High(){{return $f($f(this.lines)*1.2400000095367432);
}
}
}
class _h{
constructor(){this.c=0;this.part=0;this.row=0;this.word=0;this.x=0;}
$copy(){const o=new _h();o.c=this.c;o.part=this.part;o.row=this.row;o.word=this.word;o.x=this.x;return o;}
$set(o){this.c=o.c;this.part=o.part;this.row=o.row;this.word=o.word;this.x=o.x;}
}
class _i{
constructor(){this.advance=null;this.space=0;this.wide=null;this.words=null;}
}
class _j{
constructor(){this.from=0;this.row=0;this.to=0;this.word=0;}
$copy(){const o=new _j();o.from=this.from;o.row=this.row;o.to=this.to;o.word=this.word;return o;}
$set(o){this.from=o.from;this.row=o.row;this.to=o.to;this.word=o.word;}
}
class _k{
constructor(){this.aspect=0;this.block=null;this.em=0;this.head=new _e();this.hem=0;this.placed=false;this.pos=new _d();this.share=0;this.side=0;this.size=(-1);this.x=new _l();this.xs=[];this.y=new _l();this.ys=[];}
Best(q,x,w){let $1,$2,$3,$4;{$sorts(q,((m,l)=>{{return $less(m[0],l[0]);
}
}));
let r=Infinity;
{let s=0;
for(;((s<q.length)&&(s<10));(s=(s + 1|0))){let e,l,t,u;let v=$f($at(q,s)[0] +((($1=w)==null?null:$1($at(q,s)[1]))??0));
if((v>=r)){continue;
}(r=v);
($2=$at(q,s),(e=$2[1]),(l=$2[2]),(t=$2[3]),(u=$2[4]));
($3=[l,t,u],(this.block=$3[0]),(this.share=$3[1]),(this.side=$3[2]));
($4=[_26(e.x,e.w,x.x,x.w),_26(e.y,e.h,x.y,x.h)],(this.x=$4[0]),(this.y=$4[1]));
}
}
(this.placed=false);
}
}
Choose(y,A,z,x,E,D,w){let $1;{let q=[];
for(let l of _23(y,$f($f($f($f(z.aspect - 0.07999999821186066)*A)/ 0.026000000536441803)- $f(2*this.hem)))){{for(let t of _2e){{let B,C;if(((t<1)&&($f(D*t)<0.025974001735448837))){continue;
}($1=this.Sized(l,D,t,A,z.aspect),(B=$1[0]),(C=$1[1]));
this.Weigh(q,l,B,C,t,x,E,z.aspect);
}
}
}}
this.Best(q,x,w);
}
}
Hang(B,C,z,F,G,I){let $1;{let x=z.Box(F.at,_2d,F.size);
if((!this.placed||(this.aspect !==z.aspect))){let q=[];
this.Weigh(q,null,B,C,1,x,G,z.aspect);
if((q.length===0)){return null;
}this.Best(q,x,null);
(this.aspect=z.aspect);
}
let H=this.Keep(new _d().$new(this.x.At(B,x.x,x.w),this.y.At(C,x.y,x.h)),B,C,x,G,z.aspect);
(this.pos=(this.placed?_1q(this.pos,H,$f(1 - _1j($f((-5)*I)))):H));
(this.placed=true);
let e=this.Keep(this.pos,B,C,x,G,z.aspect);
return($1=new _f(),($1.x=e.x),($1.y=e.y),($1.w=B),($1.h=C),($1.ahead=x.ahead),($1.far=x.far),($1.much=1),$1);
}
}
Keep(H,B,C,x,E,p){let $1,$2,$3;{let J=_1l(0,$f($f($f(p*0.5)- 0.03999999910593033)- B));
let K=_1l(0,$f(0.46000000834465027 - C));
let L=($1=new _f(),($1.x=_1g(H.x,(-J),J)),($1.y=_1g(H.y,(-K),K)),($1.w=B),($1.h=C),$1);
if((_25(L,E)<=0)){return new _d().$new(L.x,L.y);
}this.Rooms(B,C,x,E,p,L);
let r=Infinity;
let M=new _d().$new(L.x,L.y);
for(let N of this.xs){{for(let O of this.ys){{let P=_25(($2=new _f(),($2.x=N),($2.y=O),($2.w=B),($2.h=C),$2),E);
let v=$f($f($f(P*4000)+((P>0)?60:0))+ new _d().$new($f(N - L.x),$f(O - L.y)).magnitude);
if((v<r)){($3=[v,new _d().$new(N,O)],(r=$3[0]),(M=$3[1]));
}}
}
}}
return M;
}
}
PlaceLine(y,A,z,F,G,f,I,w){let $1,$2,$3;{let B,C,Q;(this.head=((this.placed&&(_1u(F.at,this.head).magnitude<1))?_1t(this.head,F.at,$f(1 - _1j($f((-9)*I)))):F.at));
let x=z.Box(this.head,_2d,F.size);
let E=G;
let R=$copy(z.Box(F.at,_2c,$f(F.size*1.1200000047683716)));
(R.much=3);
if(R.In(z.aspect)){E.push($copy(R));
}let D=_1x(x.far,z.tall,f);
if((((this.block==null)||(this.aspect !==z.aspect))||(this.size !==f))){this.Choose(y,A,z,x,E,D,w);
}($1=[f,z.aspect],(this.size=$1[0]),(this.aspect=$1[1]));
if((this.block==null)){return null;
}($2=this.Sized(this.block,D,this.share,A,z.aspect),(B=$2[0]),(C=$2[1]),(Q=$2[2]));
(this.em=Q);
let H=this.Keep(new _d().$new(this.x.At(B,x.x,x.w),this.y.At(C,x.y,x.h)),B,C,x,E,z.aspect);
if(!this.placed){(this.pos=H);
}(this.placed=true);
let S=((_1r(H,this.pos).magnitude<0.029999999329447746)?H:_1q(this.pos,H,$f(1 - _1j($f((-14)*I)))));
(this.pos=this.Keep(S,B,C,x,E,z.aspect));
return($3=new _f(),($3.x=this.pos.x),($3.y=this.pos.y),($3.w=B),($3.h=C),($3.ahead=x.ahead),($3.far=x.far),($3.much=1),$3);
}
}
Rooms(B,C,x,E,p,Y){let $1;{let T;const U=(V)=>{{this.xs.push(_1g(V,(-J),J));
return;
}
};
const W=(V)=>{{this.ys.push(_1g(V,(-K),K));
return;
}
};
const X=(l)=>{{{let u=(-1);
for(;(u<2);(u=(u + 2|0))){U($f(l.x + $f($f(u)*$f($f(l.w + B)+ 0.012000000104308128))));
W($f(l.y + $f($f(u)*$f($f(l.h + C)+ 0.012000000104308128))));
}
}
return;
}
};
let J=$f($f($f(p*0.5)- 0.03999999910593033)- B);
let K=$f(0.46000000834465027 - C);
(this.xs.length=0);
(this.ys.length=0);
if(((J<0)||(K<0))){return;
}X(x);
U(x.x);
W($f(x.y - $f(0.6000000238418579*x.h)));
W(x.y);
W($f(x.y + $f(0.5*x.h)));
for(let l of E){{X(l);
}}
if(($1=Y,($1 !=null&&((T=$1),true)))){U(T.x);
W(T.y);
}
{let t=(-2);
for(;(t<3);(t=(t + 1|0))){U($f($f($f(t)*0.5)*J));
W($f($f($f(t)*0.5)*K));
}
}
}
}
get Sides(){{return(Math.imul(this.x.s,3)+ this.y.s|0);
}
}
Sized(l,D,t,A,p){{let Q=$f(_1l(_1n($f(D*t),$f($f($f(p - 0.07999999821186066)/ $f(l.wide + $f(2*this.hem)))*A)),0.026000000536441803)/ A);
return [$f($f($f(l.wide*0.5)+ this.hem)*Q),$f($f($f(l.High*0.5)+ this.hem)*Q),Q];
}
}
Weigh(q,l,B,C,t,x,E,p){let $1;{this.Rooms(B,C,x,E,p,null);
for(let N of this.xs){{for(let O of this.ys){{let e=($1=new _f(),($1.x=N),($1.y=O),($1.w=B),($1.h=C),($1.ahead=x.ahead),($1.far=x.far),$1);
let P=_25(e,E);
let u=(($f(N - B)>=$f(x.x + x.w))?1:(($f(N + B)<=$f(x.x - x.w))?(-1):0));
let Z=($f(O + C)<=$f(x.y - $f(x.h*0.5)));
let L=(x.far<1.7000000476837158);
let v=$f($f($f($f($f($f($f($f($f($f($f(P*4000)+((P>0)?60:0))+ $f(e.Apart(x)*7))+ $f(_1l(0,$f($f(2*B)- $f(p*0.6200000047683716)))*1.5))+((l==null)?0:$f($f($f(_1m(0,(l.lines - 3|0)))*0.11999999731779099)+ $f(l.uneven*0.30000001192092896))))+ $f($f(1 - t)*3))+((u !==0)?$f(_1e($f(O - x.y))*0.800000011920929):(Z?0.1599999964237213:0.10000000149011612)))+(((L&&(u===0))&&!Z)?6:0))+(((L&&(u !==0))&&($f(O - C)>x.y))?2:0))-(((u !==0)&&(((x.x>0)?(-1):1)===u))?0.05000000074505806:0))+ $f(_1e(N)*0.05000000074505806));
q.push([v,e,l,t,u]);
}
}
}}
}
}
}
class _l{
constructor(){this.gap=0;this.s=0;}
$copy(){const o=new _l();o.gap=this.gap;o.s=this.s;return o;}
$set(o){this.gap=o.gap;this.s=o.s;}
At(ab,l,aa){{return((this.s !==0)?$f(l + $f($f(this.s)*$f($f(aa + ab)+ this.gap))):$f(l + $f(this.gap*aa)));
}
}
}
class _m{
constructor(){this.ahead=new _e();this.aspect=0;this.eye=new _e();this.right=new _e();this.tall=0;this.up=new _e();}
$copy(){const o=new _m();o.ahead=$copy(this.ahead);o.aspect=this.aspect;o.eye=$copy(this.eye);o.right=$copy(this.right);o.tall=this.tall;o.up=$copy(this.up);return o;}
$set(o){this.ahead=$copy(o.ahead);this.aspect=o.aspect;this.eye=$copy(o.eye);this.right=$copy(o.right);this.tall=o.tall;this.up=$copy(o.up);}
Box(e,ab,f){let $1,$2,$3;{let ac=_1u(e,this.eye);
let ad=_1s(ac,this.ahead);
let c=_1s(ac,this.right);
let n=_1s(ac,this.up);
let t=$f(f / $f($f(2*this.tall)*_1l($f(ad - 0.09000000357627869),0.10000000149011612)));
let l=($1=new _f(),($1.w=$f(ab.x*t)),($1.h=$f(ab.y*t)),($1.ahead=ad),($1.far=ac.magnitude),($1.much=1),$1);
if((ad>0.11999999731779099)){($2=[$f(c / $f($f(ad*2)*this.tall)),$f(n / $f($f(ad*2)*this.tall))],(l.x=$2[0]),(l.y=$2[1]));
}else{($3=[((c<0)?(-9):9),_1g($f(n / $f($f(_1l(_1e(c),0.30000001192092896)*2)*this.tall)),(-0.4000000059604645),0.4000000059604645)],(l.x=$3[0]),(l.y=$3[1]));
}return l;
}
}
$new_Vector3_Vector3_Vector3_Vector3_Single_Single(ae,af,ag,ah,ai,p){let $1;{($1=[ae,af,ag,ah,ai,p],(this.eye=$1[0]),(this.ahead=$1[1]),(this.right=$1[2]),(this.up=$1[3]),(this.tall=$1[4]),(this.aspect=$1[5]));
}
return this;}
}
function _n(ar,T,ap,ak){let $2,$3,$4;{const aj=()=>{let $1;{return $f(T.syllable*$f(1 + $f(T.spread*$f($f(2*ak(($1=al,(al=($1 + 1|0)),$1)))- 1))));
}
};
let am=[];
let an=T.before;
let al=0;
{let t=0;
for(;(t<$i(T.lead));(t=(t + 1|0))){let ao=aj();
am.push(($2=new _3(),($2.at=an),($2.seconds=ao),($2.pitch=ap),($2.loud=$f(T.loud*0.5)),$2));
(an=$f(an + ao));
}
}
if((T.lead>0)){(an=$f(an + T.leadGap));
}let aq=_q(ar);
let as_=0;
{let at=0;
for(;(at<aq.length);(at=(at + 1|0))){let au,av;($3=$at(aq,at),(au=$3[0]),(av=$3[1]));
let aw=0;
for(let B of au){{(aw=(aw + _s(B)|0));
}}
let e=0;
{let ax=0;
for(;(ax<au.length);(ax=(ax + 1|0))){let ay=_s($at(au,ax));
let az=_r($at(au,ax));
let aA=((ay===1)&&_o($at(au,ax)));
{let t=0;
for(;(t<ay);(t=(t + 1|0)),(e=(e + 1|0))){let ao=aj();
let aB=((T.stress==="first")?(t===0):((T.stress==="last")?(t===(ay - 1|0)):false));
let aC=((aw - 1|0)- e|0);
let aD=ap;
if((av&&(aC<2))){(aD=$f(aD + $f($f(T.question*$f((2 - aC|0)))/ 2)));
}else{if((!av&&(aC<3))){(aD=$f(aD + $f($f(T.fall*$f((3 - aC|0)))/ 3)));
}}let aE=$f($f(T.loud*((aB||(T.stress==="even"))?1:0.75))*((Math.imul(e,2)>=aw)?T.second:1));
am.push(($4=new _3(),($4.at=an),($4.seconds=ao),($4.pitch=aD),($4.loud=aE),($4.stressed=aB),($4.small=aA),($4.ends=(aC===0)),($4.word=as_),($4.sentence=at),($4.onset=$at(az,t)[0]),($4.vowel=$at(az,t)[1]),$4));
(an=$f(an + ao));
}
}
(as_=(as_ + 1|0));
if((ax<(au.length - 1|0))){(an=$f(an + T.wordGap));
if(_u($at(au,ax))){(an=$f(an + T.afterNumber));
}}
}
}
if((at<(aq.length - 1|0))){(an=$f(an + T.sentenceGap));
}}
}
return am;
}
}
function _o(aF){{return Murmur_smallWords.has($trim($lower(aF),[46,44,63,33,59,58,39]));
}
}
function _p(am){{return((am.length===0)?0:$at(am,(am.length - 1|0)).End);
}
}
function _q(aG){{let q=[];
let ar=[];
for(let aH of aG.split($char(32))){{if((aH.length===0)){continue;
}if((_s(aH)>0)){ar.push(aH);
}let aI=$code(aH,(aH.length - 1|0));
if((((aI===46)||(aI===63))||(aI===33))){if((ar.length>0)){q.push([ar,(aI===63)]);
}(ar=[]);
}
}
}
if((ar.length>0)){q.push([ar,false]);
}return q;
}
}
function _r(aF){{let q=[];
for(let aJ of $lower(aF).split($char(45))){{let H=_s(aJ);
let aK=q.length;
let aL=32;
let aM=32;
for(let aN of $chars(aJ)){{if(!$letter(aN)){continue;
}if(("aeiouy".indexOf($char(aN))<0)){(aL=aN);
}else{if(("aeiouy".indexOf($char(aM))<0)){if(((q.length - aK|0)<H)){q.push([aL,aN]);
}(aL=32);
}
}(aM=aN);
}
}
{while((((q.length - aK|0)<H))){q.push([aL,101]);
}}
}
}
return q;
}
}
function _s(aF){{let al=0;
for(let aJ of $lower(aF).split($char(45))){{let aO=0;
let aP=0;
let aQ=false;
for(let aN of $chars(aJ)){{if(!$letter(aN)){continue;
}(aP=(aP + 1|0));
let V=("aeiouy".indexOf($char(aN))>=0);
if((V&&!aQ)){(aO=(aO + 1|0));
}(aQ=V);
}
}
if((aP===0)){continue;
}let aR=$text($chars(aJ).filter((v)=>$letter(v)));
if((((aO>1)&&aR.endsWith("e"))&&!aR.endsWith("le"))){(aO=(aO - 1|0));
}(al=(al + Math.max(1,aO)|0));
}
}
return al;
}
}
function _t(c){{(c=_1i(c));
return $f($f(c*c)*$f(3 - $f(2*c)));
}
}
function _u(aF){{let B=$lower($trim(aF,[46,44,63,33,59,58]));
for(let aJ of B.split($char(45))){{if(((aJ.length>0)&&((((_27.indexOf(aJ)>0)||(_28.indexOf(aJ)>1))||(aJ==="hundred"))||(aJ==="thousand")))){return true;
}}}
return false;
}
}
function _v(aT,aU){let $1;{let M=(-1);
let aS=0;
{let s=0;
for(;(s<aT.canopies.length);(s=(s + 1|0))){let aN=$at(aT.canopies,s);
if(($at(aN,1)<($at(aU,1)+ 1))){continue;
}let aV=_w(((1.25 -(_13(($at(aN,0)- $at(aU,0)),($at(aN,2)- $at(aU,2)))/ $at(aN,3)))/ 0.65));
if((aV>aS)){($1=[s,aV],(M=$1[0]),(aS=$1[1]));
}}
}
return [M,aS];
}
}
function _w(V){{return Math.max(0,Math.min(1,V));
}
}
function _x(j,m,l,aW,aX){let $1;{let b=j.Inside(m);
let a=j.Inside(l);
($1=[0,1],(aW.v=$1[0]),(aX.v=$1[1]));
{let s=0;
for(;(s<3);(s=(s + 1|0))){let aY=((s===1)?(-0.3):(-$at(j.size,s)));
let aZ=$at(j.size,s);
let ac=($at(a,s)- $at(b,s));
if((Math.abs(ac)<1E-06)){if((($at(b,s)<aY)||($at(b,s)>aZ))){return false;
}continue;
}
let u=((aY - $at(b,s))/ ac);
let an=((aZ - $at(b,s))/ ac);
(aW.v=Math.max(aW.v,Math.min(u,an)));
(aX.v=Math.min(aX.v,Math.max(u,an)));
}
}
return(aW.v<aX.v);
}
}
function _y(ba){{return(16000*Math.pow(0.02812499925494194,ba));
}
}
function _z(j,b){{let M=9;
for(let ac of j.doors){{(M=Math.min(M,_12(ac,b)));
}}
return M;
}
}
function _10(aT,aU,e){let $1,$2,$3;{let bb=0;
for(let j of aT.rooms){{let aW,aX;if(!($3=_x(j,aU,e,($1={v:null}),($2={v:null})),(aW=$1.v),(aX=$2.v),$3)){continue;
}for(let an of [aW,aX]){{if(((an<=0)||(an>=1))){continue;
}let bc=_z(j,[($at(aU,0)+(($at(e,0)- $at(aU,0))*an)),($at(aU,1)+(($at(e,1)- $at(aU,1))*an)),($at(aU,2)+(($at(e,2)- $at(aU,2))*an))]);
if(j.Holds(aU)){(bc=Math.min(bc,_z(j,aU)));
}(bb=(bb +(0.35 +(0.65*_w(((bc - 0.8)/ 2.6))))));
}
}
if(((bb*0.75)>=1)){return 1;
}}
}
return(bb*0.75);
}
}
function _11(L,bd,ac,bf){{if((ac>=bd)){return 0;
}let be=_w(((ac -(bd*0.6))/(bd*0.4)));
return(((ac<=L)?1:Math.pow((L / ac),bf))*(1 -((be*be)*(3 -(2*be)))));
}
}
function _12(m,l){{return Math.sqrt((((($at(m,0)- $at(l,0))*($at(m,0)- $at(l,0)))+(($at(m,1)- $at(l,1))*($at(m,1)- $at(l,1))))+(($at(m,2)- $at(l,2))*($at(m,2)- $at(l,2)))));
}
}
function _13(c,d){{return Math.sqrt(((c*c)+(d*d)));
}
}
function _14(ba){{return Math.pow(10,(((-12)*ba)/ 20));
}
}
function _15(bi,aT,aU,bn){let $7,$8,$9;{let bg,aS;const bh=(s,bl,bm,aV)=>{let $1,$2,$3,$4,$5,$6;{let u=$at(bi.sounds,s);
let bj=(u.place==="round");
let bk=(bj||(u.place==="canopy"));
let e=(bj?aU:_19(bi,u,bl,(bm??new _a()),aU,bg,aT));
if((e==null)){return;
}let aE=((((u.level*aV)*((($1=bm)==null?null:$1.loud)??1))*(bk?(bj?1:aS):_11(u.near,u.far,_12(e,aU),u.steep)))*(u.wind?_1d(bn.clock):1));
if((aE<0.004)){return;
}let ba=(bk?(bo?0.75:0):_10(aT,aU,e));
let bp=(((!bo&&(bg>=0))&&!bk)&&(_13(($at(e,0)- $at($at(aT.canopies,bg),0)),($at(e,2)- $at($at(aT.canopies,bg),2)))<$at($at(aT.canopies,bg),3)));
(aE=(aE*(_14(ba)*(bp?(1 +(0.25*aS)):1))));
if((aE<0.004)){return;
}let bq=(bk?0:(bo?0.12:(0.06 +((bp?0.3:0.1)*aS))));
q.push(($2=new _b(),($2.sound=s),($2.spot=bl),($2.k=((($3=bm)==null?null:$3.k)??0n)),($2.stroke=(bm !=null)),($2.clip=u.clip),($2.at=e),($2.loud=aE),($2.dull=ba),($2.wet=bq),($2.start=((($4=bm)==null?null:$4.start)??0)),($2.pitch=((($5=bm)==null?null:$5.pitch)??1)),($2.take=((($6=bm)==null?null:$6.take)??0)),$2));
return;
}
};
($7=_v(aT,aU),(bg=$7[0]),(aS=$7[1]));
let bo=$list(aT.rooms).some((v)=>((j)=>{{return j.Holds(aU);
}
})(v));
let q=[];
{let s=0;
for(;(s<bi.sounds.length);(s=(s + 1|0))){let u=$at(bi.sounds,s);
if((u.walks !=null)){continue;
}let br=bi.clips.get(u.clip);
if(!Number.isNaN(u.when)){let bs;let bt=(($8=bn.evening,($8 !=null&&((bs=$8),true)))?(bs - u.when):(-Infinity));
if(((bt>(-0.25))&&(bt<$at($at(br.takes,0),1)))){bh(s,0,($9=new _a(),($9.k=BigInt(bn.jumps)),($9.start=(bn.clock - bt)),($9.pitch=1),($9.loud=1),$9),1);
}continue;
}
{let bl=0;
for(;(bl<u.Spots);(bl=(bl + 1|0))){if(br.Loops){bh(s,bl,null,(_1a(u.hours,bn.hour)*((u.wet !=null)?($at(u.wet,0)+(($at(u.wet,1)- $at(u.wet,0))*bn.wet)):1)));
continue;
}
let bu=($most($list(br.takes),((an)=>{{return $at(an,1);
}
}))*1.3);
for(let t of _1b(bi,s,bl,(bn.clock - bu),(bn.clock + 0.25),bn)){{if(((t.start +($at($at(br.takes,t.take),1)/ t.pitch))>bn.clock)){bh(s,bl,t,1);
}}}
}
}
}
}
return $list($list($then($order(q,((V)=>{{return V.loud;
}
}),-1),((V)=>{{return V.Key;
}
}),1)).slice(0,Math.max(0,12))).slice().map($copy);
}
}
function _16(bv,m,l,bw){{{let C=(((((((Math.imul((bv>>>0),374761393)>>>0)^(Math.imul((m>>>0),668265263)>>>0))>>>0)^(Math.imul((l>>>0),1274126177)>>>0))>>>0)^(Math.imul((bw>>>0),1103515245)>>>0))>>>0);
(C=(Math.imul(((C ^(C>>>15))>>>0),2246822519)>>>0));
(C=(Math.imul(((C ^(C>>>13))>>>0),3266489917)>>>0));
return(((C ^(C>>>16))>>>0)/ 4294967296);
}
}
}
function _17(y,b){let $1;{let M=$at(y,0);
let r=Infinity;
{let s=1;
for(;(s<y.length);(s=(s + 1|0))){let m=$at(y,(s - 1|0));
let l=$at(y,s);
let c=($at(l,0)- $at(m,0));
let n=($at(l,1)- $at(m,1));
let d=($at(l,2)- $at(m,2));
let bx=((c*c)+(d*d));
let an=_w((((($at(b,0)- $at(m,0))*c)+(($at(b,2)- $at(m,2))*d))/((bx===0)?1:bx)));
let a=[($at(m,0)+(c*an)),($at(m,1)+(n*an)),($at(m,2)+(d*an))];
let by=_12(a,b);
if((by<r)){($1=[a,by],(M=$1[0]),(r=$1[1]));
}}
}
return M;
}
}
function _18(y,b){{return _12(_17(y,b),b);
}
}
function _19(bi,u,bl,bz,aU,bg,aT){{if((u.at !=null)){return $at(u.at,bl);
}if((u.line !=null)){return _17(u.line,aU);
}if((u.paths !=null)){let m=$at($at(u.paths,bl),0);
let l=$at($at(u.paths,bl),1);
return [($at(m,0)+(($at(l,0)- $at(m,0))*bz.along)),($at(m,1)+(($at(l,1)- $at(m,1))*bz.along)),($at(m,2)+(($at(l,2)- $at(m,2))*bz.along))];
}
if((bg<0)){return null;
}let aN=$at(aT.canopies,bg);
if((u.place !=="rim")){return [($at(aN,0)+(($at(aU,0)- $at(aN,0))*0.6)),$at(aN,1),($at(aN,2)+(($at(aU,2)- $at(aN,2))*0.6))];
}let bA=(Math.atan2(($at(aU,2)- $at(aN,2)),($at(aU,0)- $at(aN,0)))+(2.4*(_1c(bi.seed,BigInt(bg),bz.k,9)- 0.5)));
return [($at(aN,0)+(Math.cos(bA)*$at(aN,3))),($at(aU,1)- 1.4),($at(aN,2)+(Math.sin(bA)*$at(aN,3)))];
}
}
function _1a(bB,bC){{if((bB==null)){return 1;
}let C=(((bC % 24)+ 24)% 24);
{let s=0;
for(;(s<bB.length);(s=(s + 1|0))){let m=$at(bB,s);
let l=$at(bB,$rem((s + 1|0),bB.length));
let bu=((($at(l,0)- $at(m,0))+ 24)% 24);
let bs=(((C - $at(m,0))+ 24)% 24);
if((bu===0)){(bu=24);
}if((bs<=bu)){return($at(m,1)+((($at(l,1)- $at(m,1))*bs)/ bu));
}}
}
return 0;
}
}
function _1b(bi,s,bl,aK,bG,bn){let $1,$2;{let u=$at(bi.sounds,s);
let bD=[];
let R=BigInt((Math.imul(s,97)+ bl|0));
let bE=(($1=u.paths)==null?null:$at($1,bl));
let ad=((bE !=null)?(_12($at(bE,0),$at(bE,1))/ u.pace):((u.bout !=null)?$at(u.bout,0):0));
let bj=((ad>0)?(ad +((u.rests>=0)?u.rests:$at(u.bout,1))):0);
let aV=((_1a(u.hours,bn.hour)*((u.wet !=null)?($at(u.wet,0)+(($at(u.wet,1)- $at(u.wet,0))*bn.wet)):1))*(u.stirred?bn.stirred:1));
let ab=(bi.clips.get(u.clip).takes.length>>1);
let bF=((u.pitch !=null)?$at(u.pitch,0):0.95);
let A=((u.pitch !=null)?$at(u.pitch,1):1.06);
{let t=$l($dl(Math.floor((aK / u.every)))- 1n);
for(;((Number(t)*u.every)<=bG);(t=$l(t + 1n))){let bH=((Number(t)+(u.loose*_1c(bi.seed,R,t,1)))*u.every);
if(((bH<aK)||(bH>bG))){continue;
}let bI=0;
let bJ=_1c(bi.seed,R,t,2);
if((bj>0)){let bK=(bH +(bj*_1c(bi.seed,R,0n,3)));
let bL=$dl(Math.floor((bK / bj)));
(bI=((bK -(Number(bL)*bj))/ ad));
if((bI>1)){continue;
}if((_1c(bi.seed,R,bL,4)<0.5)){(bI=(1 - bI));
}(bJ=_1c(bi.seed,R,bL,5));
}
if((bJ>=aV)){continue;
}bD.push(($2=new _a(),($2.spot=bl),($2.k=t),($2.start=bH),($2.along=bI),($2.take=((ab>0)?(Math.imul(Number(BigInt.asIntN(32,(t&1n))),ab)+ $i(Math.floor((_1c(bi.seed,R,t,6)*ab)))|0):0)),($2.pitch=(bF +((A - bF)*_1c(bi.seed,R,t,7)))),($2.loud=(0.72 +(0.28*_1c(bi.seed,R,t,8)))),$2));
}
}
return bD;
}
}
function _1c(bv,m,l,bw){{return _16(bv,Number(BigInt.asIntN(32,m)),Number(BigInt.asIntN(32,l)),bw);
}
}
function _1d(bM){{return((0.62 +(0.24*Math.sin(((bM*0.19)+(1.7*Math.sin((bM*0.037)))))))+(0.14*Math.sin(((bM*0.43)+ 2))));
}
}
function _1e(bN){{return Math.abs(bN);
}
}
function _1f(bN){{return $f(Math.ceil(bN));
}
}
function _1g(bO,bP,bQ){{if((bO<bP)){(bO=bP);
}else{if((bO>bQ)){(bO=bQ);
}}return bO;
}
}
function _1h(bO,bP,bQ){{if((bO<bP)){(bO=bP);
}else{if((bO>bQ)){(bO=bQ);
}}return bO;
}
}
function _1i(bO){{if((bO<0)){return 0;
}if((bO>1)){return 1;
}return bO;
}
}
function _1j(bR){{return $f(Math.exp(bR));
}
}
function _1k(bO){{return((bO<=0.040449999272823334)?$f(bO / 12.920000076293945):_1o($f($f(bO + 0.054999999701976776)/ 1.0549999475479126),2.4000000953674316));
}
}
function _1l(m,l){{return((m>l)?m:l);
}
}
function _1m(m,l){{return((m>l)?m:l);
}
}
function _1n(m,l){{return((m<l)?m:l);
}
}
function _1o(bN,b){{return $f(Math.pow(bN,b));
}
}
function _1p(bN){{return $f(Math.sqrt(bN));
}
}
function _1q(m,l,an){{(an=_1i(an));
return new _d().$new($f(m.x + $f($f(l.x - m.x)*an)),$f(m.y + $f($f(l.y - m.y)*an)));
}
}
function _1r(m,l){{return new _d().$new($f(m.x - l.x),$f(m.y - l.y));
}
}
function _1s(bS,bT){{return $f($f($f(bS.x*bT.x)+ $f(bS.y*bT.y))+ $f(bS.z*bT.z));
}
}
function _1t(m,l,an){{(an=_1i(an));
return new _e().$new_Single_Single_Single($f(m.x + $f($f(l.x - m.x)*an)),$f(m.y + $f($f(l.y - m.y)*an)),$f(m.z + $f($f(l.z - m.z)*an)));
}
}
function _1u(m,l){{return new _e().$new_Single_Single_Single($f(m.x - l.x),$f(m.y - l.y),$f(m.z - l.z));
}
}
function _1v(m,l){{return $f($f(_1l(m,l)+ 0.05000000074505806)/ $f(_1n(m,l)+ 0.05000000074505806));
}
}
function _1w(y,ce){let $1,$2;{let bU=new _g();
let q=y.words;
let bV=y.wide;
let bW=y.space;
let bX=(-bW);
for(let bY of bV){{(bX=$f(bX + $f(bY + bW)));
}}
let c=0;
let bZ=(-1);
let aF=0;
let ca=0;
let cb=0;
let cc=0;
{let s=0;
for(;(s<q.length);(s=(s + 1|0))){let cd=((s>0)&&_1z($at(q,(s - 1|0))));
if(cd){(ca=(ca + 1|0));
}if((((bZ<0)||($f($f(c + bW)+ $at(bV,s))>ce))||((cd&&(c>$f(ce*0.44999998807907104)))&&(bX>$f(ce*0.30000001192092896))))){if(((bZ>=0)&&cd)){(cb=(cb + 1|0));
}(bZ=(bZ + 1|0));
bU.rows.push(0);
(c=(-bW));
(cc=0);
}
(c=$f(c + bW));
let cf=((_s($at(q,s))>0)?aF:_1m(0,(aF - 1|0)));
bU.parts.push(($1=new _j(),($1.row=bZ),($1.word=cf),($1.from=c),($1.to=$f(c + $at(bV,s))),$1));
if((y.advance==null)){(c=$f(c + $at(bV,s)));
}else{for(let aN of $chars($at(q,s))){{bU.letters.push(($2=new _h(),($2.c=aN),($2.x=c),($2.row=bZ),($2.word=cf),($2.part=s),$2));
(c=$f(c + y.advance(aN)));
}
}
}$put(bU.rows,bZ,c);
(bX=$f(bX - $f($at(bV,s)+ bW)));
(cc=(cc + 1|0));
if((_s($at(q,s))>0)){(aF=(aF + 1|0));
}}
}
(bU.lines=bU.rows.length);
for(let j of bU.rows){{(bU.wide=_1l(bU.wide,j));
}}
if((bU.lines>1)){(bU.uneven=$f($f(_1l(0,$f(0.550000011920929 - $f($back(bU.rows,1,$at)/ bU.wide)))+((cc<2)?0.30000001192092896:0))+(((ca>0)&&(cb===0))?0.25:0)));
}return bU;
}
}
function _1x(cg,ai,f){{let t=$at(_29,_1h(f,0,(_29.length - 1|0)));
return _1g($f($f(0.05999999865889549*t)/ $f($f(2*_1l(cg,0.10000000149011612))*ai)),_1n($f(0.026000000536441803*t),0.05000000074505806),0.05000000074505806);
}
}
function _1y(ch,ci){{return _1l(0.004000000189989805,$f($f($f(ch + 0.05000000074505806)/ $at(_2a,_1h(ci,0,(_2a.length - 1|0))))- 0.05000000074505806));
}
}
function _1z(aF){let $1;{return($1=$back(aF,1,$code),(($1===46||$1===63)||$1===33));
}
}
function _20(ar,cj){{return $f($f(cj + $f($f(ar.split($char(32)).filter((v)=>v).length)*0.3333333432674408))+ 1);
}
}
function _21(aN){{return $f($f($f(0.2125999927520752*aN.linear.r)+ $f(0.7152000069618225*aN.linear.g))+ $f(0.0722000002861023*aN.linear.b));
}
}
function _22(au,ck){let $1;{let bY=($1=new _i(),($1.words=au.split($char(32)).filter((v)=>v)),($1.space=$f(ck(32)*1.100000023841858)),($1.advance=ck),$1);
(bY.wide=$made(bY.words.length,()=>0));
{let s=0;
for(;(s<bY.words.length);(s=(s + 1|0))){for(let aN of $chars($at(bY.words,s))){{$put(bY.wide,s,$f($at(bY.wide,s)+ ck(aN)));
}}
}}
return bY;
}
}
function _23(y,cl){{const bh=(ce)=>{{let l=_1w(y,ce);
if(((l.wide<=$f(_1l(cl,cm)+ 9.999999747378752E-05))&&!q.some((v)=>((o)=>{{return((o.lines===l.lines)&&(_1e($f(o.wide - l.wide))<0.0010000000474974513));
}
})(v)))){q.push(l);
}return;
}
};
let q=[];
let cm=0;
let bx=_1w(y,1000000).wide;
for(let bY of y.wide){{(cm=_1l(cm,bY));
}}
for(let cn of _2b){{let co=_1l(cm,_1n(cn,cl));
bh($f(co + 0.0010000000474974513));
bh($f(_1l(cm,_1n(co,$f($f(bx / _1f($f(bx / co)))*1.1200000047683716)))+ 0.0010000000474974513));
}
}
return q;
}
}
function _24(ar,cl,ck){{return _23(_22(ar,ck),cl);
}
}
function _25(m,E){{let u=0;
for(let l of E){{if(((_1e($f(m.x - l.x))<$f($f(m.w + l.w)- 9.999999974752427E-07))&&(_1e($f(m.y - l.y))<$f($f(m.h + l.h)- 9.999999974752427E-07)))){(u=$f(u + $f($f(m.Over(l)*l.much)+ 9.999999974752427E-07)));
}}}
return u;
}
}
function _26(m,B,l,aa){let $1,$2,$3;{return(($f(m - B)>=$f($f(l + aa)- 9.999999747378752E-06))?($1=new _l(),($1.s=1),($1.gap=_1l(0,$f($f($f(m - B)- l)- aa))),$1):(($f(m + B)<=$f($f(l - aa)+ 9.999999747378752E-06))?($2=new _l(),($2.s=(-1)),($2.gap=_1l(0,$f($f($f(l - aa)- m)- B))),$2):($3=new _l(),($3.gap=$f($f(m - l)/ aa)),$3)));
}
}
let $1;let Murmur_smallWords=($1=new $Table(),$1.joins("a"),$1.joins("an"),$1.joins("the"),$1.joins("of"),$1.joins("by"),$1.joins("in"),$1.joins("on"),$1.joins("to"),$1.joins("is"),$1.joins("it"),$1.joins("at"),$1.joins("as"),$1.joins("and"),$1.joins("or"),$1.joins("if"),$1.joins("for"),$1.joins("you"),$1.joins("we"),$1.joins("he"),$1.joins("she"),$1.joins("they"),$1.joins("that"),$1.joins("than"),$1.joins("then"),$1.joins("be"),$1.joins("are"),$1.joins("was"),$1.joins("with"),$1.joins("from"),$1.joins("your"),$1.joins("our"),$1.joins("its"),$1.joins("do"),$1.joins("so"),$1);
let _27=["no","one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"];
let _28=["","","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"];
let _29=[1,1.2000000476837158,1.4500000476837158,1.75];
let _2a=[10.5,13,17];
let _2b=[5,6.5,8,9.5,11,13,15,17.5,20];
let _2c=new _d().$new(0.10000000149011612,0.12999999523162842);
let _2d=new _d().$new(0.12999999523162842,0.17000000178813934);
let _2e=[1,0.8500000238418579,0.699999988079071];
export const Murmur$={Salt:5303,Syllables:_s,Beats:_n,Seconds:_p};
export const TownHearing$={Most:12,Salted:97,Luck:_16,ShareAt:_1a,Fall:_11,Cutoff:_y,CapOver:_v,OffLine:_18,Strokes:_1b,Heard:_15};
export const TownShape_Room$={make:(...a)=>new _6().$new(...a),fresh:()=>new _6()};
export const WordsLaid$={CapitalLeast:0.026000000536441803,CapitalMost:0.05000000074505806,LineHigh:1.2400000095367432,get Sizes(){return _29;},get Contrast(){return _2a;},Several_String_Single_FuncOfCharSingle:_24,Several_Line_Single:_23,Lasts:_20,CapitalAt:_1x,LightOf:_21,Against:_1v,Darkest:_1y};
export const WordsLaid_Line$={fresh:()=>new _i()};
export const WordsRoom$={FaceMore:1.1200000047683716,get Face(){return _2c;},get Skull(){return _2d;},fresh:()=>new _k()};
export const WordsView$={make_Vector3_Vector3_Vector3_Vector3_Single_Single:(...a)=>new _m().$new_Vector3_Vector3_Vector3_Vector3_Single_Single(...a),fresh:()=>new _m()};
export const PersonTurns$={Soft:_t};
export const FaceNear$={fresh:()=>new _1()};
export const Color$={fresh:()=>new _c()};
export const Vector3$={fresh:()=>new _e()};
export const CityMurmur$={fresh:()=>new _0()};
export const TownNow$={fresh:()=>new _4()};
export const TownShape$={fresh:()=>new _5()};
export const TownSounds$={fresh:()=>new _7()};
export const TownSounds_Clip$={fresh:()=>new _8()};
export const TownSounds_Sound$={fresh:()=>new _9()};
