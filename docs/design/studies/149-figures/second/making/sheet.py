from PIL import Image,ImageDraw,ImageFont
import sys,os
D='/usr/share/fonts/truetype/dejavu/';B=lambda s:ImageFont.truetype(D+'DejaVuSans-Bold.ttf',s);N=lambda s:ImageFont.truetype(D+'DejaVuSans.ttf',s)
BG=(251,250,246);HERE=os.path.dirname(os.path.abspath(__file__));OUT=HERE+'/../';OLD=HERE+'/../../'
INFO={'D':('D. Faceted','d-faceted','cut from few planes; shaped by us on MakeHuman\'s CC0 base'),'E':('E. Soft and calm','e-soft','rounded, small simple eyes; shaped by us on MakeHuman\'s CC0 base'),'F':('F. Carved wood','f-carved-wood','a carved, painted figure; shaped by us on MakeHuman\'s CC0 base'),'G':('G. Sturdy sailor','g-sturdy-sailor','strong hands, a face with character; shaped by us on MakeHuman\'s CC0 base'),'H':('H. Slender','h-slender','found ready-made: VRoid Studio\'s CC0 man and woman, recoloured and made older by us')}
def lab(im,x,y,t,s=17):
    d=ImageDraw.Draw(im);b=d.textbbox((0,0),t,font=N(s));d.rectangle([x+6,y+6,x+b[2]+20,y+b[3]+16],fill=BG);d.text((x+13,y+10),t,font=N(s),fill=(25,28,30))
def save(im,p,lim=590000):
    q=92
    while True:
        im.save(p,quality=q,subsampling=0 if q>85 else 2,optimize=True)
        if os.path.getsize(p)<lim: break
        q-=2
    print(p,im.size,q,os.path.getsize(p))
o=lambda n:Image.open(f'out/{n}.png').convert('RGB')
def one(n):
    t,f,sub=INFO[n];im=Image.new('RGB',(1800,60+740+8+480+8+420+8+600+8),BG);d=ImageDraw.Draw(im);d.text((14,10),t,font=B(32),fill=(25,28,30));w=d.textlength(t,font=B(32));d.text((34+w,21),sub,font=N(20),fill=(90,94,98));y=60
    im.paste(o(n+'_full'),(0,y));lab(im,0,y,'Front, side, back. Rule: 1.8 m, a band each 10 cm');y+=748
    for i,(k,l) in enumerate((('male0','Man at rest'),('male1','Man smiling'),('female0','Woman at rest'),('female1','Woman smiling'))): im.paste(o(f'{n}_face_{k}').resize((444,474)),(i*452,y));lab(im,i*452,y,l)
    y+=482
    for i,(k,l) in enumerate(((f'{n}_hand0','Man, hands on the oar (5.5 cm)'),(f'{n}_hand1','The grip, closer'),(f'{n}_noon15','15 m away, noon'),(f'{n}_low15','15 m away, low sun'))): im.paste(o(k).crop((3,0,447,420)),(i*452,y));lab(im,i*452,y,l)
    y+=428
    for i,(k,l) in enumerate((('noon4','4 m away on the deck, noon'),('low4','4 m away on the deck, low sun'))): im.paste(o(f'{n}_{k}').crop((2,0,898,600)),(i*904,y));lab(im,i*904,y,l)
    save(im,OUT+f+'.jpg')
def all_():
    old=Image.open(OLD+'side-by-side.jpg').convert('RGB');W=2000;cw=246;st=250.6;im=Image.new('RGB',(W,2210),BG);d=ImageDraw.Draw(im);d.text((14,10),'The three from before (A, B, C) and the five new ones (D to H)',font=B(28),fill=(25,28,30));y=56
    names=['A. Cartoon pair','B. Lifelike','C. Cut stone']+[INFO[k][0] for k in 'DEFGH']
    for i,t in enumerate(names): d.text((i*st+4,y),t,font=B(18),fill=(25,28,30))
    y+=28;H=[330,262,262]
    for i in range(8):
        x=int(i*st)
        if i<3:
            r0=[70,498,926][i];own=Image.open(OLD+['a-blender-studio','b-makehuman','c-daemonbase'][i]+'.jpg').convert('RGB')
            for j,cx in enumerate((241,1160)): im.paste(own.crop((cx-120,104,cx+120,747)).resize((123,330)),(x+j*123,y))
            f=[old.crop((434,r0,764,r0+350)),old.crop((772,r0,1102,r0+350))]
        else:
            n='DEFGH'[i-3];a=o(n+'_full');k=1800/4.865
            for j,cx in enumerate((0,2.4)): c=900+(cx-2.0)*k;g=a.crop((int(c-133),20,int(c+133),734)).resize((123,330));im.paste(g,(x+j*123,y))
            f=[o(f'{n}_face_male0'),o(f'{n}_face_female0')]
        for j,g in enumerate(f): g=g.resize((cw,int(g.size[1]*cw/g.size[0])));im.paste(g.crop((0,0,cw,258)),(x,y+334+j*262))
    y+=334+2*262+6;d.text((14,y),'The five new ones, smiling, and as a crew mate is seen (one picture point here is one on a 1920 x 1080 screen)',font=B(20),fill=(25,28,30));y+=32;cw=396
    for i,n in enumerate('DEFGH'):
        x=i*401
        for j,s in enumerate(('male1','female1')): im.paste(o(f'{n}_face_{s}').crop((25,30,425,480)).resize((196,220)),(x+j*200,y))
        im.paste(o(n+'_noon4').crop((235,95,631,535)).crop((0,0,396,440)),(x,y+224));im.paste(o(n+'_low4').crop((235,95,631,535)).crop((0,0,396,300)),(x,y+668));im.paste(o(n+'_noon15').crop((92,130,290,340)),(x,y+972-0));im.paste(o(n+'_low15').crop((92,130,290,340)).crop((0,0,196,210)),(x+200,y+972));lab(im,x,y,INFO[n][0],15);lab(im,x,y+224,'4 m, noon',14);lab(im,x,y+668,'4 m, low sun',14);lab(im,x,y+972,'15 m',14)
    im=im.crop((0,0,W,y+1182));save(im,OUT+'all-eight.jpg')
for a in sys.argv[1:]: all_() if a=='all' else one(a)
