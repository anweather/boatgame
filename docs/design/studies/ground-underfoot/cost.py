# Times the ground's own pass alone, without and with the ground near the eye (-ground-underfoot), on the software renderer: takes kept runs of the ashore bench (--laid), draws only the first eye's ground many times over and prints milliseconds a picture of 1920 x 1080. A comparison of the two only: a graphics card's numbers are its own. Usage: python3 cost.py <sky bench's host> <kept run> ...
import os, re, subprocess, sys, time

def timed(host, folder, times):
    lines = open(os.path.join(folder, 'manifest.kept')).read().split('\n')
    first = next(i for i, l in enumerate(lines) if l.startswith('pass '))
    at = next(i for i, l in enumerate(lines) if re.match(r'pass land(foot)?\.', l))
    end = next(i for i in range(at + 1, len(lines)) if lines[i].startswith(('save ', 'tex ', 'mesh ')) or lines[i].startswith('pass ') and not re.match(r'pass land(foot)?\.', lines[i]))
    block, wiped = [], False
    for l in lines[at:end]:
        if l.startswith('draw ') and not wiped:
            block += ['wipe lit 0 0 0 1', 'wipe deep 0 0 0 0']
            wiped = True
        block.append(l)
    head = [l for l in lines[:first] if not l.startswith('places ')]
    open(os.path.join(folder, 'manifest.txt'), 'w').write('\n'.join(head + block * times) + '\n')
    began = time.time()
    subprocess.run([host, folder], check=True, capture_output=True)
    return time.time() - began

host = sys.argv[1]
for folder in sys.argv[2:]:
    kept = os.path.join(folder, 'manifest.kept')
    if not os.path.exists(kept): os.rename(os.path.join(folder, 'manifest.txt'), kept)
    few, many = min(timed(host, folder, 1) for _ in range(2)), min(timed(host, folder, 9) for _ in range(2))
    print(f'{os.path.basename(folder)}: {(many - few) / 8 * 1000:.0f} ms', flush=True)
