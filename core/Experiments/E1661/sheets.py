# Letters the cliffs' pictures and lays the sheets (#1661): python3 core/Experiments/E1661/sheets.py <folder of pictures> <folder for the sheets>
import sys,os
from PIL import Image,ImageDraw,ImageFont
F,O=sys.argv[1]+'/',sys.argv[2]+'/'
os.makedirs(O,exist_ok=True)
B='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
EYES=['from the boat, 300 m off','at anchor, 80 m off','at its foot','straight up']
def sheet(out,title,cols,rows,cell,pw,sub=''):
    ph=pw*9//16;g=14;top=92;head=44;side=0
    W=Image.new('RGB',(g+(pw+g)*len(cols),top+head+(ph+g+30)*len(rows)),(24,26,30));d=ImageDraw.Draw(W)
    d.text((g,16),title,font=ImageFont.truetype(B,34),fill=(240,240,235));d.text((g,60),sub,font=ImageFont.truetype(B,18),fill=(170,175,180))
    for i,c in enumerate(cols): d.text((g+(pw+g)*i,top+6),c,font=ImageFont.truetype(B,24),fill=(255,214,140))
    y=top+head
    for r,name in enumerate(rows):
        d.text((g,y+2),name,font=ImageFont.truetype(B,18),fill=(200,205,210));y+=30
        for i in range(len(cols)):
            p=F+cell(r,i)
            if os.path.exists(p): W.paste(Image.open(p).convert('RGB').resize((pw,ph),Image.LANCZOS),(g+(pw+g)*i,y))
            else: print('missing',p)
        y+=ph+g
    W.save(O+out,quality=86,optimize=True);print(out,W.size,os.path.getsize(O+out)//1024,'KB')
n=lambda pl,k,s,e,l='noon',c='stone':f'{pl}-{k}-{s}-{e}-{l}-{c}.png'
sheet('1-now-beside-one-bad-winter.jpg','The Evening Door: as now, beside one bad winter',['as now','one bad winter'],EYES,lambda r,i:n('door','basalt','AC'[i],r),1200,'the inner wall by the arch, 180 m of it; same light, same eyes')
sheet('2-the-four-states-low-sun.jpg','The Evening Door in a low sun: the four states',['A  as now','B  worn, nothing fallen','C  one bad winter','D  centuries'],EYES[:3],lambda r,i:n('door','basalt','ABCD'[i],r,'low'),800,'')
sheet('3-the-four-states-grey.jpg','The same in grey: shape alone, at noon',['A  as now','B  worn, nothing fallen','C  one bad winter','D  centuries'],EYES,lambda r,i:n('door','basalt','ABCD'[i],r,'noon','grey'),800,'')
sheet('4-centuries.jpg','The Evening Door after centuries of it',['noon','low sun'],EYES,lambda r,i:n('door','basalt','D',r,['noon','low'][i]),1200,'')
sheet('5-home.jpg',"Home's bare south face: the four states",['A  as now','B  worn, nothing fallen','C  one bad winter','D  centuries'],EYES[:3],lambda r,i:n('home','basalt','ABCD'[i],r),800,'the same rock, laid over the height map the game has')
sheet('6-three-rocks.jpg','Three rocks by their numbers alone, on home\'s face',['basalt, one bad winter','basalt, centuries','chalk, one bad winter','chalk, centuries','granite, one bad winter','granite, centuries'],EYES[:3],lambda r,i:n('home',['basalt','basalt','chalk','chalk','granite','granite'][i],'CDCDCD'[i],r),640,'')
