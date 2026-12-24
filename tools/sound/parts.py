# A sound's parts cut from real recordings (T181): each source recording read whole, its lows below a sound's own floor taken out, levelled, cut into pieces at its quiet moments, each piece kept only when nothing foreign stands over it (no tone a bird, a motor or a voice would make, no knock of the microphone), the kept laid end to end as the sound's bank (an Ogg Vorbis for the game, a WAV for the core's renderer) and each piece's length written for the plan (RecordedPieces.cs).
import json
import os
import subprocess
import sys
import tempfile

import numpy as np
import soundfile
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fingerprint

RATE = fingerprint.RATE


def decode(path, start=0.0, seconds=None):
    with tempfile.TemporaryDirectory() as d:
        out = os.path.join(d, 'x.wav')
        cmd = ['ffmpeg', '-v', 'error', '-y', '-ss', str(start), '-i', path]
        if seconds:
            cmd += ['-t', str(seconds)]
        subprocess.run(cmd + ['-ac', '1', '-ar', str(RATE), out], check=True)
        x, _ = soundfile.read(out, dtype='float64')
    return x


def floor_cut(x, hz):
    if hz <= 0:
        return x
    return signal.sosfiltfilt(signal.butter(4, hz, 'highpass', fs=RATE, output='sos'), x)


def cuts(x, piece_s, slack_s=1.5):
    env = fingerprint.picture.envelope(x, 0.05)
    step = int(0.05 * RATE)
    at, out = 0, [0]
    while at + int((piece_s + slack_s) * RATE) < len(x):
        lo, hi = (at + int((piece_s - slack_s) * RATE)) // step, (at + int((piece_s + slack_s) * RATE)) // step
        k = lo + int(np.argmin(env[lo:hi]))
        at = k * step
        out.append(at)
    return list(zip(out[:-1], out[1:]))


def screened(x, most_tonal, most_crest):
    tone, _ = fingerprint.tonal(x)
    crest = fingerprint.crest(x / (np.sqrt(np.mean(x ** 2)) or 1))
    return tone <= most_tonal and crest <= most_crest, round(tone, 1), round(crest, 1)


def bank(name, plan, raw):
    pieces, notes = [], []
    for src in plan['sources']:
        x = decode(os.path.join(raw, src['file']), src.get('from', 0.0), src.get('seconds'))
        x = floor_cut(x, plan.get('floor_hz', 30.0))
        x = x / (np.sqrt(np.mean(x ** 2)) or 1) * 0.1 * src.get('gain', 1.0)
        for a, b in cuts(x, plan.get('piece_s', 10.0)):
            y = x[a:b]
            ok, tone, crest = screened(y, plan.get('most_tonal', 5.0), plan.get('most_crest', 24.0))
            notes.append({'source': src['file'], 'from_s': round(a / RATE, 2), 'seconds': round((b - a) / RATE, 2), 'tonal': tone, 'crest': crest, 'kept': ok})
            if ok:
                pieces.append(y)
    most = plan.get('most_pieces')
    if most and len(pieces) > most:
        keep = np.linspace(0, len(pieces) - 1, most).round().astype(int)
        pieces = [pieces[i] for i in keep]
    return pieces, notes


def write(name, pieces, ogg_dir, wav_dir, quality):
    data = np.concatenate(pieces)
    data = data / max(1.0, np.max(np.abs(data)) / 0.98)
    os.makedirs(wav_dir, exist_ok=True)
    os.makedirs(ogg_dir, exist_ok=True)
    plain = os.path.join(wav_dir, name + '-bank.wav')
    soundfile.write(plain, data.astype(np.float32), RATE, subtype='PCM_16')
    ogg = os.path.join(ogg_dir, name + '.ogg')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', plain, '-c:a', 'libvorbis', '-q:a', str(quality), '-ac', '1', '-ar', str(RATE), '-map_metadata', '-1', ogg], check=True)
    heard = os.path.join(wav_dir, name + '.wav')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', ogg, '-ac', '1', '-ar', str(RATE), heard], check=True)
    return os.path.getsize(ogg), len(data)


def pieces_cs(lengths):
    lines = ['// Each recorded sound\'s pieces, their lengths in samples at 22050 a second in the order its bank lays them (T181), written by node tools/sound/sound.mjs parts from docs/research/sound/T181.json: do not edit by hand.',
             'public static partial class RecordedParts', '{']
    for name, ls in lengths.items():
        field = ''.join(w.capitalize() for w in name.split('-')) + 'Pieces'
        lines.append('    static readonly int[] %s = { %s };' % (field, ', '.join(str(n) for n in ls)))
        lines.append('')
    lines[-1] = '}'
    return '\n'.join(lines) + '\n'


def credits(spec):
    lines = ['# The recordings the game\'s sounds are cut from (T181, D58)', '',
             'Every one is in the public domain or under CC0 1.0: no credit is owed, and it is given gladly. Each sound\'s bank',
             '(`<sound>.ogg` beside this file) is cut from the recordings named under it by `node tools/sound/sound.mjs parts`.', '']
    for name, plan in spec['parts'].items():
        lines.append('## ' + name)
        lines.append('')
        for src in plan['sources']:
            lines.append('- "%s" by %s, %s (%s)' % (src['title'], src['by'], src['page'], src.get('licence', 'CC0 1.0')))
        lines.append('')
    return '\n'.join(lines)


def written_by_hand(path):
    if not os.path.exists(path):
        return ''
    before, mark, after = open(path, encoding='utf-8').read()[1:].partition('\n# ')
    return mark + after


def main(argv):
    spec_path, root, raw, builds = argv[0], argv[1], argv[2], argv[3]
    only = argv[4:]
    spec = json.load(open(spec_path, encoding='utf-8'))
    ogg_dir = os.path.join(root, spec['bank_folder'])
    report_path = os.path.join(builds, 'parts.json')
    report = json.load(open(report_path, encoding='utf-8')) if os.path.exists(report_path) else {}
    for name, plan in spec['parts'].items():
        if only and name not in only:
            continue
        pieces, notes = bank(name, plan, raw)
        size, n = write(name, pieces, ogg_dir, builds, spec.get('quality', 3))
        report[name] = {'pieces': [len(p) for p in pieces], 'seconds': round(n / RATE, 1), 'ogg_bytes': size, 'notes': notes}
        print('%s: %d pieces, %.1f s, %.0f KB' % (name, len(pieces), n / RATE, size / 1024))
    json.dump(report, open(report_path, 'w', encoding='utf-8'), indent=1)
    lengths = {name: report[name]['pieces'] for name in spec['parts'] if name in report}
    open(os.path.join(root, spec['pieces_file']), 'w', encoding='utf-8', newline='\n').write(pieces_cs(lengths))
    named = os.path.join(ogg_dir, 'CREDITS.md')
    more = written_by_hand(named)
    open(named, 'w', encoding='utf-8', newline='\n').write(credits(spec) + more)
    print('bank %.2f MB' % (sum(r['ogg_bytes'] for r in report.values()) / 1e6))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
