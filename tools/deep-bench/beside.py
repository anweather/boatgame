# The deep bench's pictures beside its page's same views, a row an eye, for one look at what is lost and what is won: python3 tools/deep-bench/beside.py <folder of the bench's> <folder of the page's> <out.jpg> [--wide 800] [--only 34,9]
import sys, os
from PIL import Image
args = sys.argv[1:]
def taken(n, d):
    if n in args:
        i = args.index(n); v = args[i + 1]; del args[i:i + 2]; return v
    return d
wide, only = int(taken('--wide', 800)), taken('--only', '')
ours, page, out = args
names = sorted(f[:-4] for f in os.listdir(ours) if f.endswith('.png'))
if only: names = [n for n in names if any(n.startswith(o + '-') for o in only.split(','))]
rows = []
for n in names:
    a = Image.open(os.path.join(ours, n + '.png')).convert('RGB')
    f = next((os.path.join(page, n + e) for e in ('.jpg', '.png') if os.path.exists(os.path.join(page, n + e))), None)
    b = Image.open(f).convert('RGB') if f else Image.new('RGB', a.size)
    rows.append([x.resize((wide, wide * 9 // 16), Image.LANCZOS) for x in (a, b)])
h = wide * 9 // 16
s = Image.new('RGB', (wide * 2 + 6, (h + 6) * len(rows)))
for i, (a, b) in enumerate(rows): s.paste(a, (0, i * (h + 6))); s.paste(b, (wide + 6, i * (h + 6)))
s.save(out, quality=88)
print(f'{out}: ' + ', '.join(names))
