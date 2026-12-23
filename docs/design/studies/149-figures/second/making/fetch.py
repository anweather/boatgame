import hashlib, os, shutil, subprocess, zipfile

HERE = os.path.dirname(os.path.abspath(__file__))
VROID = 'https://opengameart.org/sites/default/files/'
MPFB = 'c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad'
FILES = [
    ('mpfb', f'https://extensions.blender.org/download/sha256:{MPFB}/add-on-mpfb-v2.0.18.zip', MPFB),
    ('vr/hairsample_male', VROID + 'hairsample_male.zip', 'ba87440272b157a443dbe2cddb375eb175bce3586a45a84779bb018a5e730129'),
    ('vr/hairsample_female', VROID + 'hairsample_female.zip', 'e00fc6618d37e03c501025a34fe599a0f0c9a3d2260415c26b194197def5bbe4'),
]

for folder, url, want in FILES:
    to = os.path.join(HERE, 'dl', folder)
    os.makedirs(to, exist_ok=True)
    path = to + '.zip'
    if not os.path.exists(path):
        subprocess.run(['curl', '-sfL', '-o', path + '.part', url], check=True)
        os.replace(path + '.part', path)
    got = hashlib.sha256(open(path, 'rb').read()).hexdigest()
    if got != want:
        raise SystemExit(f'{url}: checksum {got}, not {want}')
    zipfile.ZipFile(path).extractall(to)

os.makedirs(os.path.join(HERE, 'lk'), exist_ok=True)
for sex in ('male', 'female'):
    name = f'HairSample_{sex.capitalize()}'
    shutil.copy(os.path.join(HERE, 'dl/vr', f'hairsample_{sex}', name + '.vrm'), os.path.join(HERE, 'lk', name + '.glb'))
print('all here, checksums right')
