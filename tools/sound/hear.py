# The sea by ear's clips for the user's listening page (-ears): from the renderer's places (soundrender sea-by-ear) a stretch of each, now, before and new, brought to -23 LUFS with its peaks held under -1 dB, as stereo mp3s beside hear.json. Usage: hear.py <rendered folder> <docs/design/studies/the-sea-by-ear>
import json
import os
import re
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

HEARD = [
    ('oar', '1-oar-breeze', 0, 30, 'A breeze, an hour out', 'at the steering oar of the raft, looking ahead', 'Is it a raft on water? Do single slaps come from sides?'),
    ('luff', '1b-too-high', 8, 34, 'Pointed too high, and back', 'at the steering oar; the raft turns up into the wind, then away', 'Can you tell when the sail begins to lift, and fills?'),
    ('night', '2-anchor-night', 2, 30, 'At anchor, a still night (made much louder here)', 'sitting on the raft at anchor; in the game some 28 dB quieter than the gale', 'Laps, a drip, a rope: does any sound like a game blip?'),
    ('gale', '8-gale', 14, 30, 'The raft in a gale', 'at the steering oar, a gust striking', 'Does the gust come? Is the wind thin, the moan too much?'),
    ('storm', '8b-great-storm', 0, 30, 'The great storm', "at the ship's wheel, no sail set", 'Another sea than the gale, or only louder? Do crests break?'),
    ('below', '9-below-deck', 0, 30, "Below the ship's deck at night", "lying in the ship's lower deck, a fresh breeze", 'Does the wood work round you, or is it doors creaking?'),
]
LOUD, PEAK = -23.0, 0.89


def loudness(path):
    r = subprocess.run(['ffmpeg', '-hide_banner', '-nostats', '-i', path, '-af', 'ebur128', '-f', 'null', '-'], capture_output=True, text=True)
    return float(re.findall(r'I:\s+(-?[\d.]+) LUFS', r.stderr)[-1])


def cut(job):
    source, start, seconds, out = job
    gain, trim = 0.0, 'atrim=%g:%g,asetpts=N/SR/TB,afade=t=in:d=0.3,afade=t=out:st=%g:d=0.6' % (start, start + seconds, seconds - 0.6)
    for _ in range(3):
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', source, '-af', '%s,volume=%.2fdB,alimiter=limit=%g:level=false' % (trim, gain, PEAK), '-ar', '44100', '-c:a', 'libmp3lame', '-b:a', '96k', '-map_metadata', '-1', out], check=True)
        gain += LOUD - loudness(out)
    return os.path.basename(out), loudness(out)


def main(rendered, out):
    os.makedirs(out, exist_ok=True)
    jobs, listed = [], []
    for name, place, start, seconds, title, where, listen in HEARD:
        files = ['%s-%s.mp3' % (name, way) for way in ('now', 'before', 'new')]
        jobs += [(os.path.join(rendered, '%s-%s.wav' % (place, way)), start, seconds, os.path.join(out, f)) for way, f in zip(('now', 'before', 'new'), files)]
        listed.append({'id': 'sea-' + name, 'title': title, 'stands': where, 'listen': listen, 'files': files, 'what': ['as the game plays it now', 'with -sound-2 and -sound-3', 'the sea by ear (-ears)']})
    with ThreadPoolExecutor(4) as pool:
        for name, loud in pool.map(cut, jobs):
            print('%-18s %.1f LUFS' % (name, loud))
    with open(os.path.join(out, 'hear.json'), 'w', encoding='utf-8', newline='\n') as f:
        json.dump(listed, f, indent=1, ensure_ascii=False)
        f.write('\n')


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2])
