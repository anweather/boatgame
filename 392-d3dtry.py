import ctypes,re,time,sys
from ctypes import c_void_p,c_char_p,c_size_t,c_uint,POINTER,byref
S='./'
t=open(S+(sys.argv[1] if len(sys.argv)>1 else 'fall-6.hlsl'),encoding='utf-8').read()
names=re.findall(r'^static\s+(float[234]?)\s+(_u\w+_)\s*=',t,re.M); print(names, 'out', re.findall(r'^static (\w+ out_\w+)',t,re.M)[:3])
t=t.replace('@@ PIXEL OUTPUT @@','struct PS_OUTPUT { float4 c : SV_TARGET0; }; PS_OUTPUT generateOutput() { PS_OUTPUT o; o.c = out_colour; return o; }\nstruct PS_INPUT { float4 dx_Position : SV_Position; '+' '.join(f'float4 v{i} : TEXCOORD{i};' for i in range(max(1,len(names))))+' };')
t=t.replace('@@ PIXEL MAIN PARAMETERS @@','PS_INPUT input')
sw={'float':'.x','float2':'.xy','float3':'.xyz','float4':''}
t=t.replace('@@ MAIN PROLOGUE @@','gl_FragCoord = input.dx_Position; '+' '.join(f'{n} = input.v{i}{sw[ty]};' for i,(ty,n) in enumerate(names)))
open(S+'try.hlsl','w').write(t)
d=ctypes.WinDLL('d3dcompiler_47.dll'); f=d.D3DCompile; f.restype=ctypes.c_long; f.argtypes=[c_char_p,c_size_t,c_char_p,c_void_p,c_void_p,c_char_p,c_char_p,c_uint,c_uint,POINTER(c_void_p),POINTER(c_void_p)]
def blob(p):
    v=ctypes.cast(p,POINTER(POINTER(c_void_p))).contents; g=ctypes.WINFUNCTYPE(c_void_p,c_void_p)(v[3]); z=ctypes.WINFUNCTYPE(c_size_t,c_void_p)(v[4]); return ctypes.string_at(g(p),z(p))
b=t.encode()
for name,fl in (('level1',1<<14),('level1 avoid flow',(1<<14)|(1<<9)),('level1 prefer flow',(1<<14)|(1<<10)),('level0 skip',1<<2),('level3',1<<15)):
    c,e=c_void_p(),c_void_p(); w=time.time(); h=f(b,len(b),b'x',None,None,b'main',b'ps_5_0',fl,0,byref(c),byref(e)); print(name,hex(h&0xffffffff),round(time.time()-w,1),'s', (chr(10).join(sorted(set(re.sub(r'^.*\\x','x',l) for l in blob(e).decode('latin1').split(chr(10)) if 'error' in l or 'X3570' in l)))[:900] if e else ''))
