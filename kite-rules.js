// The rules of the game this page runs on, made from the game's C# by tools/walk-code/make.mjs and never changed here.
const $f=Math.fround;
const $copy=(o)=>(Array.isArray(o)?o.slice():o?.$copy?o.$copy():o);
class _0{
constructor(){this.speed=0;this.toward=new _1();}
$copy(){const o=new _0();o.speed=this.speed;o.toward=$copy(this.toward);return o;}
$set(o){this.speed=o.speed;this.toward=$copy(o.toward);}
}
class _1{
constructor(){this.x=0;this.y=0;}
$copy(){const o=new _1();o.x=this.x;o.y=this.y;return o;}
$set(o){this.x=o.x;this.y=o.y;}
}
function _2(a){let $1,$2,$3;{return($1=((0.9200000166893005 !==1)?_7($f($f(a - 0.9200000166893005)/ $f(1 - 0.9200000166893005))):0),$2=_7($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))));
}
}
function _3(b){let $1,$2,$3,$4,$5;{return(($4=$f((-84)+ $f($f(56 -(-84))*_7(($1=((2.200000047683716 !==6.5)?_7($f($f(b - 2.200000047683716)/ $f(6.5 - 2.200000047683716))):0),$2=_7($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3))))))),((b<=16)?$4:($5=$f($4 - $f($f(b - 16)*0.75)),((24>$5)?24:$5))))>0);
}
}
function _4(c,d){let $1,$2,$3,$4,$5,$6;{return((($1=c.speed,$5=$f((-84)+ $f($f(56 -(-84))*_7(($2=((2.200000047683716 !==6.5)?_7($f($f($1 - 2.200000047683716)/ $f(6.5 - 2.200000047683716))):0),$3=_7($2),$4=$f($f($f($f((-2)*$3)*$3)*$3)+ $f($f(3*$3)*$3)),$f($f(1*$4)+ $f(0*$f(1 - $4))))))),(($1<=16)?$5:($6=$f($5 - $f($f($1 - 16)*0.75)),((24>$6)?24:$6))))>0)&&(_c(c.toward,d)>0.5));
}
}
function _5(c,d){let $1,$2,$3,$4,$5,$6;{return((($1=c.speed,$5=$f((-84)+ $f($f(56 -(-84))*_7(($2=((2.200000047683716 !==6.5)?_7($f($f($1 - 2.200000047683716)/ $f(6.5 - 2.200000047683716))):0),$3=_7($2),$4=$f($f($f($f((-2)*$3)*$3)*$3)+ $f($f(3*$3)*$3)),$f($f(1*$4)+ $f(0*$f(1 - $4))))))),(($1<=16)?$5:($6=$f($5 - $f($f($1 - 16)*0.75)),((24>$6)?24:$6))))>0)&&(_c(c.toward,d)<(-0.25)));
}
}
function _6(b){let $1,$2,$3,$4;{let e=$f((-84)+ $f($f(56 -(-84))*_7(($1=((2.200000047683716 !==6.5)?_7($f($f(b - 2.200000047683716)/ $f(6.5 - 2.200000047683716))):0),$2=_7($1),$3=$f($f($f($f((-2)*$2)*$2)*$2)+ $f($f(3*$2)*$2)),$f($f(1*$3)+ $f(0*$f(1 - $3)))))));
return((b<=16)?e:($4=$f(e - $f($f(b - 16)*0.75)),((24>$4)?24:$4)));
}
}
function _7(f){{if((f<0)){return 0;
}if((f>1)){return 1;
}return f;
}
}
function _8(g,h,f){{return((g !==h)?_7($f($f(f - g)/ $f(h - g))):0);
}
}
function _9(g,h,i){{return $f(g + $f($f(h - g)*_7(i)));
}
}
function _a(g,h){{return((g>h)?g:h);
}
}
function _b(j,k,i){{(i=_7(i));
(i=$f($f($f($f((-2)*i)*i)*i)+ $f($f(3*i)*i)));
return $f($f(k*i)+ $f(j*$f(1 - i)));
}
}
function _c(l,m){{return $f($f(l.x*m.x)+ $f(l.y*m.y));
}
}
export const TomorrowsKite$={Rise:_6,Flies:_3,Dry:_2,Lost:_5,Free:_4};
