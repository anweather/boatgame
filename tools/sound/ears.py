# The ears of those who cannot hear (brief 221): two taggers that name what a sound is (PANNs Cnn14 and the Audio Spectrogram Transformer, over AudioSet's 527 classes) and one that compares sound with words (CLAP), run on a plain processor, their files kept beside the clone in sound-models and the real recordings in sound-refs/ears; each clip's place in the models' own space is kept by its samples, so nothing is listened to twice.
import csv
import hashlib
import json
import os
import pickle
import sys
import time
import types
import urllib.error
import urllib.request

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, '..', '..'))
MODELS = os.environ.get('SOUND_MODELS') or os.path.join(ROOT, '..', 'sound-models')
SPEC = os.path.join(ROOT, 'docs', 'research', 'sound', 'ears.json')
KEPT = os.path.join(MODELS, 'heard')
RATE = 48000
GAME_RATE = 22050
WINDOW = 10.0
MOST = 40.0
CLAP = ('laion/larger_clap_general', 'ada0c23a36c4e8582805bb38fec3905903f18b41')
AST = ('MIT/ast-finetuned-audioset-10-10-0.4593', 'f826b80d28226b62986cc218e5cec390b1096902')
CNN = 'https://zenodo.org/api/records/3987831/files/Cnn14_mAP%3D0.431.pth/content'
CNN_MD5 = '541141fa2ee191a88f24a3219fff024e'
CLASSES = 'https://raw.githubusercontent.com/qiuqiangkong/audioset_tagging_cnn/master/metadata/class_labels_indices.csv'
WEIGHED = ['*.json', '*.txt', '*.safetensors', '*.bin']


def spec():
    with open(SPEC, encoding='utf-8') as f:
        return json.load(f)


def got(url, to, tries=6):
    if os.path.exists(to):
        return to
    os.makedirs(os.path.dirname(to), exist_ok=True)
    for i in range(tries):
        try:
            urllib.request.urlretrieve(url, to + '.part')
            os.replace(to + '.part', to)
            return to
        except urllib.error.HTTPError as e:
            if e.code != 429 or i == tries - 1:
                raise
            time.sleep(float(e.headers.get('Retry-After') or 5 * (i + 1)))


def real(name, s):
    return os.path.join(ROOT, s['folder'], str(name) + '.wav')


def fetch_real():
    s = spec()
    missing = []
    for v in s['sets'].values():
        for c in v['clips']:
            to = real(c, s)
            if os.path.exists(to):
                continue
            for part in ('dev', 'eval'):
                try:
                    got('%s/%s/%s.wav' % (s['dataset'], part, c), to)
                    break
                except urllib.error.HTTPError as e:
                    if e.code != 404:
                        raise
            else:
                missing.append(c)
    return missing


def turned(x, had, rate):
    from math import gcd
    from scipy import signal
    if had == rate:
        return x
    g = gcd(rate, had)
    return signal.resample_poly(x, rate // g, had // g, axis=-1).astype(np.float32)


def samples(path, most=None):
    import soundfile
    x, had = soundfile.read(path, dtype='float32', always_2d=True)
    x = x.mean(axis=1)
    if most:
        x = x[: int(most * had)]
    return turned(turned(x, had, GAME_RATE), GAME_RATE, RATE)


def level(x):
    rms = float(np.sqrt(np.mean(x ** 2))) if len(x) else 0.0
    return np.clip(x / rms * 0.05, -1, 1).astype(np.float32) if rms > 1e-7 else x


def windows(x, rate=RATE, seconds=WINDOW):
    n = int(seconds * rate)
    whole = max(1, int(round(len(x) / n)))
    out = []
    for i in range(whole):
        w = x[i * n: (i + 1) * n]
        if len(w) < n:
            w = np.tile(w, int(np.ceil(n / max(1, len(w)))))[:n]
        out.append(w)
    return np.stack(out)


class OnlyTensors(pickle.Unpickler):
    def find_class(self, module, name):
        if (module, name) == ('collections', 'OrderedDict') or (module, name) == ('torch._utils', '_rebuild_tensor_v2') or (module == 'torch' and name.endswith('Storage')):
            return super().find_class(module, name)
        raise pickle.UnpicklingError('%s.%s is not a tensor' % (module, name))


def cnn_weights(torch):
    to = os.path.join(MODELS, 'panns', 'Cnn14-weights.pt')
    if not os.path.exists(to):
        at = got(CNN, os.path.join(MODELS, 'panns', 'Cnn14.pth'))
        with open(at, 'rb') as f:
            if hashlib.file_digest(f, 'md5').hexdigest() != CNN_MD5:
                raise ValueError('%s is not the file its makers published: delete it and try again' % at)
        only = types.SimpleNamespace(Unpickler=OnlyTensors, load=pickle.load, __name__='only tensors')
        torch.save(torch.load(at, map_location='cpu', weights_only=False, pickle_module=only)['model'], to)
    return torch.load(to, map_location='cpu', weights_only=True)


class Ears:
    def __init__(self):
        self.loaded = {}
        import torch
        self.torch = torch
        torch.set_num_threads(int(os.environ.get('EARS_THREADS') or os.cpu_count() or 2))

    def folder(self, model):
        from huggingface_hub import snapshot_download
        where = dict(cache_dir=os.path.join(MODELS, 'hf'), revision=model[1], allow_patterns=WEIGHED)
        try:
            return snapshot_download(model[0], local_files_only=True, **where)
        except Exception:
            return snapshot_download(model[0], **where)

    def clap(self):
        if 'clap' not in self.loaded:
            from transformers import ClapModel, ClapProcessor
            at = self.folder(CLAP)
            self.loaded['clap'] = (ClapModel.from_pretrained(at).eval(), ClapProcessor.from_pretrained(at))
        return self.loaded['clap']

    def ast(self):
        if 'ast' not in self.loaded:
            from transformers import ASTFeatureExtractor, ASTForAudioClassification
            at = self.folder(AST)
            self.loaded['ast'] = (ASTForAudioClassification.from_pretrained(at).eval(), ASTFeatureExtractor.from_pretrained(at))
        return self.loaded['ast']

    def cnn(self):
        if 'cnn' not in self.loaded:
            from cnn14 import Cnn14
            net = Cnn14()
            net.load_state_dict(cnn_weights(self.torch), strict=False)
            self.loaded['cnn'] = net.eval()
        return self.loaded['cnn']

    def classes(self):
        with open(got(CLASSES, os.path.join(MODELS, 'panns', 'classes.csv')), encoding='utf-8') as f:
            return [r['display_name'] for r in csv.DictReader(f)]

    def ear_clap(self, w):
        model, proc = self.clap()
        with self.torch.no_grad():
            got_ = proc(audio=list(w), sampling_rate=RATE, return_tensors='pt')
            v = model.get_audio_features(**got_)
            v = getattr(v, 'pooler_output', v)
        return {'clap': unit(v.numpy())}

    def ear_ast(self, w):
        model, proc = self.ast()
        with self.torch.no_grad():
            r = model(**proc(list(turned(w, RATE, 16000)), sampling_rate=16000, return_tensors='pt'), output_hidden_states=True)
        last = r.hidden_states[-1]
        order = [model.config.id2label[i] for i in range(model.config.num_labels)]
        at = [order.index(c) for c in self.classes()]
        return {'ast': unit(last[:, :2].mean(1).numpy()), 'ast_tags': self.torch.sigmoid(r.logits).numpy()[:, at]}

    def ear_cnn(self, w):
        with self.torch.no_grad():
            tags, v = self.cnn()(self.torch.from_numpy(turned(w, RATE, 32000)))
        return {'cnn': unit(v.numpy()), 'cnn_tags': tags.numpy()}

    def words(self, texts):
        os.makedirs(KEPT, exist_ok=True)
        to = os.path.join(KEPT, 'words-%s.npy' % hashlib.sha1('\n'.join(texts).encode()).hexdigest()[:16])
        if os.path.exists(to):
            return np.load(to)
        model, proc = self.clap()
        with self.torch.no_grad():
            v = model.get_text_features(**proc(text=list(texts), return_tensors='pt', padding=True))
            v = getattr(v, 'pooler_output', v)
        v = unit(v.numpy())
        np.save(to, v)
        return v

    def kept(self, name, w, ear):
        to = os.path.join(KEPT, '%s-%s.npz' % (name, hashlib.sha1(np.round(w * 32767).astype(np.int16).tobytes()).hexdigest()[:20]))
        if os.path.exists(to):
            return dict(np.load(to))
        h = ear(w)
        os.makedirs(KEPT, exist_ok=True)
        np.savez(to, **h)
        return h

    def hear(self, x, which=('clap', 'cnn', 'ast')):
        x = level(x[: int(MOST * RATE)])
        key = hashlib.sha1(np.round(x * 32767).astype(np.int16).tobytes()).hexdigest()[:20]
        to = os.path.join(KEPT, key + '.npz')
        known = dict(np.load(to)) if os.path.exists(to) else {}
        need = [k for k in which if k not in known]
        if need:
            w = windows(x)
            for k in need:
                known.update(getattr(self, 'ear_' + k)(w))
            os.makedirs(KEPT, exist_ok=True)
            np.savez(to, **known)
        return known


def unit(v):
    return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-9)


def one(v):
    return unit(v.mean(axis=0))
