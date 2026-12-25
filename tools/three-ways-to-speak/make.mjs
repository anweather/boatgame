// Makes the page of the three ways to speak: the walk page's made town and drawing (branch pages/walk), this folder's own page over them, and the home village's voice and two of its sounds, all in one folder that fetches nothing from elsewhere. Usage: node tools/three-ways-to-speak/make.mjs [--out folder] [--walk a made walk page's folder, or a branch: origin/pages/walk].
import { execFileSync } from 'node:child_process';
import { copyFileSync, cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), taken = (name) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : undefined);
const out = resolve(taken('out') ?? join(here, 'out')), from = taken('walk') ?? 'origin/pages/walk';

const Changed = {
  'people.js': [['(f.headless ? 128 : 0)', '(f.headless ? 128 : 0) + 256 * Math.round(15 * Math.min(1, f.lit ?? 0))']],
  'shaders.js': [
    ['if (one.w > 127.5 &&', 'if (mod(one.w, 256.0) > 127.5 &&'],
    ['uniform highp sampler2D colours;\nuniform float lid;\nout vec3 at, normal, own;', 'uniform highp sampler2D colours;\nuniform float lid;\nout vec3 at, normal, own;\nout float shone;'],
    ['  vec4 p = laid(normal);\n  at = p.xyz;\n  bool shut', '  vec4 p = laid(normal);\n  at = p.xyz;\n  shone = floor(one.w / 256.0) / 15.0;\n  bool shut'],
    ['in vec3 at, normal, own;\nuniform float under;', 'in vec3 at, normal, own;\nin float shone;\nuniform float under;'],
    ['  vec3 c = surfaced(own, 0.16, at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n));\n', '  vec3 c = surfaced(own, 0.16, at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n));\n  c += own * vec3(0.62, 0.45, 0.27) * shone * (0.25 + 0.75 * max(0.0, dot(n, normalize(eye - at))));\n'],
  ],
};

function walked() {
  if (existsSync(join(from, 'places.json'))) return { folder: resolve(from), done: () => {} };
  const folder = mkdtempSync(join(tmpdir(), 'three-ways-')), tar = join(folder, 'walk.tar');
  execFileSync('git', ['archive', '-o', tar, from], { cwd: root });
  execFileSync('tar', ['-xf', tar, '-C', folder]);
  return { folder, done: () => rmSync(folder, { recursive: true }) };
}

function needed(folder, first) {
  const all = new Set(), asks = [...first];
  while (asks.length) {
    const f = asks.pop();
    if (all.has(f)) continue;
    all.add(f);
    for (const [, name] of readFileSync(join(folder, f), 'utf8').matchAll(/from '\.\/([\w-]+\.js)'/g)) asks.push(name);
  }
  return [...all].sort();
}

function changed(name, text) {
  for (const [was, now] of Changed[name] ?? []) {
    if (text.split(was).length !== 2) throw new Error(`${name}: "${was.slice(0, 50)}" is there ${text.split(was).length - 1} times, not once`);
    text = text.replace(was, () => now);
  }
  return text;
}

const { folder, done } = walked();
rmSync(out, { recursive: true, force: true });
mkdirSync(join(out, 'walk'), { recursive: true });
const own = readdirSync(join(here, 'page')), asked = new Set(own.filter((f) => f.endsWith('.js')).flatMap((f) => [...readFileSync(join(here, 'page', f), 'utf8').matchAll(/from '\.\/walk\/([\w-]+\.js)'/g)].map((m) => m[1])));
for (const f of own) copyFileSync(join(here, 'page', f), join(out, f));
for (const f of needed(folder, asked)) writeFileSync(join(out, 'walk', f), changed(f, readFileSync(join(folder, f), 'utf8')));
for (const f of ['home-village', 'people/home', 'people/0.json', 'people/1.json', 'letters-home.json']) cpSync(join(folder, f), join(out, f), { recursive: true });
writeFileSync(join(out, 'talk.json'), JSON.stringify({ murmur: JSON.parse(readFileSync(join(folder, 'talk-home-village.json'), 'utf8')).murmur }));
const sounds = JSON.parse(readFileSync(join(folder, 'sound-near-village-0.json'), 'utf8')), clips = JSON.parse(readFileSync(join(folder, 'sound-near-village.json'), 'utf8')).clips;
writeFileSync(join(out, 'sounds.json'), JSON.stringify(Object.fromEntries(['fire', 'shore'].map((n) => [n, { bytes: sounds[n], loop: clips[n].loop }]))));
done();
const sizes = readdirSync(out, { recursive: true }).map((f) => statSync(join(out, f))).filter((s) => s.isFile());
console.log(`make: ${sizes.length} files, ${(sizes.reduce((n, s) => n + s.size, 0) / 1e6).toFixed(2)} MB in ${out}`);
