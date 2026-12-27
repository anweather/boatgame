// Draws the night: the sky with its stars and the dark sea in one picture-wide pass, then the shapes lit by the stars and by the open lamps near them, then every far lamp as a point of a few pixels or as nothing, by what the rules say of it (Bright, Pixels).
import { eyeMatrix, linked, program, told } from './gl.js';
import { LidLampShape$ } from './rules.js';
import { body, hand, lamp, lid, places, raft } from './shapes.js';

const Sky = `
uniform float now,dark,dawn;
float h1(vec3 p){p=fract(p*.1031);p+=dot(p,p.zyx+31.32);return fract((p.x+p.y)*p.z);}
float n3(vec3 p){vec3 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
return mix(mix(mix(h1(i),h1(i+vec3(1,0,0)),f.x),mix(h1(i+vec3(0,1,0)),h1(i+vec3(1,1,0)),f.x),f.y),mix(mix(h1(i+vec3(0,0,1)),h1(i+vec3(1,0,1)),f.x),mix(h1(i+vec3(0,1,1)),h1(i+vec3(1,1,1)),f.x),f.y),f.z);}
vec3 band=normalize(vec3(.62,.35,-.5));
vec3 air(vec3 d){float u=max(d.y,0.);
vec3 night=mix(vec3(.0072,.0098,.0145),vec3(.0021,.0032,.0068),pow(u,.45));
float b=exp(-pow(dot(d,normalize(vec3(.62,.35,-.5)))*3.6,2.));
night+=vec3(.0052,.0054,.0066)*b*(.35+1.1*n3(d*5.)*n3(d*13.+4.));
vec3 day=mix(vec3(.95,.55,.32),vec3(.2,.32,.5),pow(u,.42))*.55;day+=vec3(.9,.4,.12)*pow(max(dot(d,normalize(vec3(.75,.03,.55))),0.),9.);
return mix(night*(.7+.75*dark),day,dawn*dawn);}
vec3 stars(vec3 d,float fine){vec3 s=vec3(0);if(d.y<-.02)return s;
for(int k=0;k<3;k++){float n=k==0?38.:k==1?74.:128.;vec3 q=d*n,c=floor(q);float r=h1(c+float(k)*17.);float many=k==0?.045:k==1?.075:.12;
float bandy=exp(-pow(dot(d,normalize(vec3(.62,.35,-.5)))*3.,2.));if(r<many*(.6+bandy)){vec3 o=vec3(h1(c+3.1),h1(c+7.7),h1(c+9.2))*.6+.2;float m=length((q-c-o))/n;
float size=max(fine*.95,.0008),mag=pow(h1(c+5.5),k==0?3.:5.);float tw=.82+.18*sin(now*(3.+5.*h1(c))+40.*r);
s+=mix(vec3(1.,.82,.62),vec3(.72,.84,1.),h1(c+1.7))*(.05+.95*mag)*(k==0?.85:k==1?.36:.17)*tw*exp(-m*m/(size*size));}}
return s*2.3*smoothstep(-.01,.14,d.y)*(.32+.68*dark)*(1.-dawn)*(1.-dawn);}
vec3 shown(vec3 c){c*=1.;c=c/(1.+c*.55);return pow(c,vec3(1./2.2));}`;

export const Wide = {
  vert: `out vec2 at;void main(){at=vec2(gl_VertexID==1?3.:-1.,gl_VertexID==2?3.:-1.);gl_Position=vec4(at,1.,1.);}`,
  frag: `in vec2 at;out vec4 o;uniform mat4 back;uniform vec3 eye;uniform float fine;uniform vec4 lamps[3];uniform vec3 lampCol[3];${Sky}
vec2 wave(vec2 p,float far){vec2 g=vec2(0);float t=now;
g+=vec2(.11,.05)*.22*cos(p.x*.11+p.y*.05-t*.9);g+=vec2(-.07,.16)*.13*cos(-p.x*.07+p.y*.16-t*1.17+2.);g+=vec2(.31,-.27)*.05*cos(p.x*.31-p.y*.27-t*1.9);
float f=1./(1.+far*.012);mat2 r=mat2(.8,.6,-.6,.8);vec2 q=p;float a=.052,k=.9;for(int i=0;i<5;i++){q=r*q;float v=q.x*k+t*(1.2+float(i)*.45)+1.7*sin(q.y*k*.63+float(i));g+=vec2(cos(v)*a)*vec2(r[0][0],r[0][1])*(i>1?f:1.);a*=.78;k*=1.95;}return g;}
void main(){vec3 d=normalize((back*vec4(at,0.,1.)).xyz);vec3 c=air(d)+stars(d,fine);
float edge=smoothstep(-fine,fine,-d.y-.0009);
if(d.y<fine){float far=eye.y/max(-d.y,1e-4);vec3 p=eye+d*far;vec2 g=wave(p.xz,far)*(1./(1.+far*.0011));vec3 n=normalize(vec3(-g.x,1.,-g.y));vec3 r=reflect(d,n);r.y=abs(r.y);
float cosine=max(dot(-d,n),0.),fr=.02+.98*pow(1.-cosine,5.);fr=min(fr,.72);vec3 sea=mix(vec3(.0007,.0014,.0021),vec3(.025,.05,.062),dawn*dawn)+air(r)*fr+stars(r,fine*5.)*fr*.13;
for(int i=0;i<3;i++){vec3 l=lamps[i].xyz-p;float d2=dot(l,l);vec3 w=l/sqrt(d2);float hit=max(dot(r,w),0.);float tight=mix(220.,900.,clamp(far/400.,0.,1.));
sea+=lampCol[i]*lamps[i].w*(pow(hit,tight)*fr*2.2*smoothstep(260.,10.,sqrt(d2))+max(dot(n,w),0.)*.012/(1.+d2*.22));}
float haze=1.-exp(-far/5200.);sea=mix(sea,air(vec3(d.x,.01,d.z)),haze);c=mix(c,sea,edge);}
float grain=(h1(vec3(gl_FragCoord.xy,fract(now)*91.))-.5)*.011;o=vec4(shown(c)+grain,1.);}`,
};

export const Solid = {
  vert: `layout(location=0)in vec3 p;layout(location=1)in vec3 n;layout(location=2)in vec3 c;layout(location=3)in float g;uniform mat4 seen,place;out vec3 w,m,col;out float glow;
void main(){vec4 q=place*vec4(p,1.);w=q.xyz;m=mat3(place)*n;col=c;glow=g;gl_Position=seen*q;}`,
  frag: `in vec3 w,m,col;in float glow;out vec4 o;uniform vec3 eye;uniform vec4 lamps[3];uniform vec3 lampCol[3];uniform float cut,burns,fill,own;${Sky}
void main(){if(w.y<cut)discard;vec3 v=w-eye;float far=length(v);vec3 d=v/far,n=normalize(m);if(dot(n,d)>0.)n=-n;
vec3 c=col*(air(vec3(0,1,0))*(.55+.45*n.y)*1.1+mix(vec3(0),vec3(1.,.62,.36)*.7*max(dot(n,normalize(vec3(.75,.25,.55))),0.),dawn*dawn));
for(int i=0;i<3;i++){vec3 l=lamps[i].xyz-w;float d2=dot(l,l);c+=col*lampCol[i]*lamps[i].w*(max(dot(n,l/sqrt(d2)),0.)*.8+.2)*.62/(.28+d2)*(own>.5&&i==0?.07:1.);}
c+=col*fill*(.4+.6*max(n.y,0.));
if(glow>.5){float f=pow(max(dot(n,-d),0.),.8);c=vec3(.03,.017,.008)*(.2+dawn*6.)+burns*mix(vec3(1.5,.5,.12),vec3(3.2,1.9,.85),f);}
c=mix(air(vec3(d.x,.01,d.z)),c,exp(-far/5200.));o=vec4(shown(c),1.);}`,
};

export const Point = {
  vert: `uniform mat4 seen;uniform vec3 at;uniform float size;void main(){gl_Position=seen*vec4(at,1.);gl_PointSize=size;}`,
  frag: `out vec4 o;uniform vec4 col;uniform float soft;void main(){vec2 q=gl_PointCoord*2.-1.;float r=dot(q,q);if(r>1.)discard;float a=soft>.5?pow(1.-sqrt(r),2.6):smoothstep(1.,.25,r);o=vec4(col.rgb*a*col.a,a*col.a);}`,
};

const turned = (x, z, y, yaw, lean = 0) => {
  const s = Math.sin(yaw), c = Math.cos(yaw), l = lean;
  return new Float32Array([c, l, -s, 0, -l * c, 1, l * s, 0, s, 0, c, 0, x, y, z, 1]);
};

function byQuat(q, at) {
  const { x, y, z, w } = q;
  return [1 - 2 * (y * y + z * z), 2 * (x * y + z * w), 2 * (x * z - y * w), 0, 2 * (x * y - z * w), 1 - 2 * (x * x + z * z), 2 * (y * z + x * w), 0, 2 * (x * z + y * w), 2 * (y * z - x * w), 1 - 2 * (x * x + y * y), 0, at.x, at.y, at.z, 1];
}

const times = (a, b) => {
  const o = new Float32Array(16);
  for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) for (let k = 0; k < 4; k++) o[c * 4 + r] += a[k * 4 + r] * b[c * 4 + k];
  return o;
};

export class Drawn {
  constructor(canvas) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: true, alpha: false, preserveDrawingBuffer: true }));
    this.canvas = canvas;
    if (!gl) throw new Error('no WebGL 2');
    [this.wide, this.solid, this.point] = [Wide, Solid, Point].map((p) => linked(gl, program(gl, p)));
    this.kept = Object.fromEntries(Object.entries({ raft: raft(), body: body(), left: hand(-1), right: hand(1), lamp: lamp(), lid: lid(), places: places() }).map(([k, s]) => [k, this.held(s)]));
    this.none = gl.createVertexArray();
  }

  held(shape) {
    const gl = this.gl, a = gl.createVertexArray();
    gl.bindVertexArray(a);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(shape.v), gl.STATIC_DRAW);
    [[3, 0], [3, 12], [3, 24], [1, 36]].forEach(([n, at], i) => (gl.enableVertexAttribArray(i), gl.vertexAttribPointer(i, n, gl.FLOAT, false, 40, at)));
    return { a, n: shape.v.length / 10 };
  }

  sized() {
    const c = this.canvas, k = Math.min(devicePixelRatio || 1, 2) * (this.less ?? 1), w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
    if (c.width !== w || c.height !== h) Object.assign(c, { width: w, height: h });
  }

  frame({ eye, way, fov, now, dark, dawn, lamps, things, points }) {
    this.sized();
    const gl = this.gl, { width: w, height: h } = this.canvas, m = eyeMatrix(eye, way, fov, w / h, 0.06, 4000), fine = (2 * Math.tan((fov * Math.PI) / 360)) / h;
    const lit = [0, 1, 2].map((i) => lamps[i] ?? { at: [0, -99, 0], on: 0 }), at = lit.flatMap((l) => [...l.at, l.on]), col = lit.flatMap(() => [1, 0.56, 0.24]);
    gl.viewport(0, 0, w, h);
    gl.disable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    gl.useProgram(this.wide.p);
    told(gl, this.wide, { back: m.back, eye, fine, now, dark, dawn, lamps: at, lampCol: col });
    gl.bindVertexArray(this.none);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.useProgram(this.solid.p);
    told(gl, this.solid, { seen: m.seen, eye, now, dark, dawn, lamps: at, lampCol: col });
    for (const t of things) {
      told(gl, this.solid, { place: t.place, cut: t.cut ?? -99, burns: t.burns ?? 0, fill: t.fill ?? 0, own: t.own ?? 0 });
      gl.bindVertexArray(this.kept[t.of].a);
      gl.drawArrays(gl.TRIANGLES, 0, this.kept[t.of].n);
    }
    gl.useProgram(this.point.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    gl.bindVertexArray(this.none);
    for (const p of points) {
      told(gl, this.point, { seen: m.seen, at: p.at, size: p.wide ? (p.wide / Math.max(Math.hypot(...p.at.map((v, i) => v - eye[i])), 0.3) / fine) * 1 : Math.max(p.pixels * 2 * (h / 1080), 3), soft: p.wide ? 1 : 0, col: [1, 0.72, 0.4, p.bright] });
      gl.drawArrays(gl.POINTS, 0, 1);
    }
    gl.depthMask(true);
    this.seen = m.seen;
  }
}

export const standing = (at, y, yaw, lean) => turned(at[0], at[1], y, yaw, lean);
export const inHand = (at, yaw) => turned(at[0], at[2], at[1], yaw);
export const lidOn = (at, yaw, open) => times(inHand(at, yaw), byQuat(LidLampShape$.LidTurn(open), LidLampShape$.LidAt(open)));
export const carried = (at, yaw, off, tip = 0) => {
  const c = Math.cos(tip), s = Math.sin(tip);
  return times(inHand(at, yaw), new Float32Array([1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, ...off, 1]));
};
