// Makes the page `a-day-above-the-clouds` (brief 405, branch pages/a-day-above-the-clouds) out of the mountain's page: its towns, people, clouds and sounds as they were last put online (origin/pages/mountain, or --from a made folder of tools/mountain-page/out), and the walking page's own code from here with the day in it (page/day.js, dayplan.js, dayfront.js). Usage: node tools/above-page/make.mjs [--from <folder>] [--publish "<what changed>" [--dry]]
import { execFileSync } from 'node:child_process';
import { copyFileSync, cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), page = join(root, 'tools/walk-page/page'), out = join(here, 'out'), Branch = 'pages/a-day-above-the-clouds', args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined);
const Title = 'A day above the clouds', Said = 'Sit down on a bench at the top of a mountain, beside somebody who lives there, and a whole day goes by. A place from a game about boats.', Most = 40e6, Files = 256;
const git = (a, more = {}) => execFileSync('git', a, { cwd: root, maxBuffer: 1e9, ...more });

rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });
if (taken('from')) cpSync(resolve(taken('from')), out, { recursive: true });
else execFileSync('tar', ['x', '-C', out], { input: git(['archive', 'origin/pages/mountain']) });
for (const f of readdirSync(page).filter((n) => /\.(js|css)$/.test(n))) copyFileSync(join(page, f), join(out, f));

const read = (f) => JSON.parse(readFileSync(join(out, f), 'utf8')), write = (f, v) => writeFileSync(join(out, f), JSON.stringify(v));

function oneSetOfClips(own, kept) {
  const said = read(`sound-${own}.json`), main = read(`sound-${kept}.json`), have = new Set(Object.keys(main.clips)), missing = new Set(Object.keys(said.clips).filter((c) => !have.has(c))), extra = {};
  if (said.clipsOf) return;
  for (let k = 0; k < said.parts; k++) {
    for (const [name, text] of Object.entries(read(`sound-${own}-${k}.json`))) if (missing.has(name.split('+')[0])) extra[name] = text;
    rmSync(join(out, `sound-${own}-${k}.json`));
  }
  const at = main.parts, users = readdirSync(out).filter((f) => /^sound-[a-z-]+\.json$/.test(f) && f !== `sound-${own}.json`);
  write(`sound-peak-${at}.json`, extra);
  for (const f of users) write(f, { ...read(f), parts: at + 1 });
  write(`sound-${own}.json`, { ...said, parts: at + 1, clipsOf: 'peak' });
}
oneSetOfClips('the-way-up', 'peak-crown');

function without(clip) {
  for (const f of readdirSync(out).filter((n) => /^sound-/.test(n))) {
    const said = read(f);
    if (said.clips) write(f, { ...said, clips: Object.fromEntries(Object.entries(said.clips).filter(([n]) => n !== clip)), sounds: said.sounds.filter((s) => s.clip !== clip) });
    else write(f, Object.fromEntries(Object.entries(said).filter(([n]) => n.split('+')[0] !== clip)));
  }
}
without('thunder');
without('bell');

function hearsTheDay() {
  const heard = JSON.parse(readFileSync(join(here, 'heard/day.json'), 'utf8')), town = read('sound-peak-crown.json'), clips = {}, texts = {}, elsewhere = join(root, 'tools/walk-page/page');
  for (const [name, { from, file, takes }] of Object.entries(heard.clips)) {
    if (file) Object.assign(texts, { [name]: readFileSync(join(here, 'heard', file)).toString('base64') });
    const other = from && JSON.parse(readFileSync(join(elsewhere, `${from}.json`), 'utf8'));
    for (let k = 0; from && k < other.parts; k++) for (const [n, text] of Object.entries(JSON.parse(readFileSync(join(elsewhere, `${from}-${k}.json`), 'utf8')))) if (n.split('+')[0] === name) texts[n] = text;
    clips[name] = { takes: takes ?? other.clips[name].takes };
  }
  write(`sound-peak-${town.parts}.json`, texts);
  for (const f of readdirSync(out).filter((n) => /^sound-[a-z-]+\.json$/.test(n))) write(f, { ...read(f), parts: town.parts + 1 });
  const crown = read('sound-peak-crown.json');
  write('sound-peak-crown.json', { ...crown, clips: { ...crown.clips, ...clips }, sounds: [...crown.sounds.map((o) => ({ ...o, ...heard.changes[o.name] })), ...heard.sounds] });
}
hearsTheDay();
execFileSync('python3', [join(here, 'tighter.py'), out], { stdio: 'inherit' });

for (const f of ['picture-0.jpg', 'picture-1.jpg', 'picture-2.jpg', 'clouds/storm-west-none.json', 'who.jpg']) rmSync(join(out, f), { force: true });
const places = read('places.json');
Object.assign(places, { title: Title, said: Said, day: true, places: places.places.map((p) => ({ ...p, picture: null, ...(p.mountain ? { mountain: ['peak-crown', 'peak-hanging'] } : {}) })) });
write('places.json', places);

const Front = `<section id="front"><div><h1>${Title}</h1><p>There is a bench at the crown, and somebody on it already. Sit down. It takes five minutes, and there is nothing to do.</p><button id="sit-down">Sit down</button><label><input id="front-words" type="checkbox"> Write what they say under the picture</label><p class="small">Move the mouse to turn your head. Any walking key gets you up.</p></div></section>\n<p id="day-said"></p>`;
const Look = `
#front { position: fixed; inset: 0; z-index: 9; display: none; align-items: center; background: #1c1a26; opacity: 1; transition: opacity 2.4s ease; }
#front.on { display: flex; }
#front.gone { opacity: 0; pointer-events: none; }
#front div { max-width: 40rem; padding: 24px clamp(24px, 9vw, 130px); box-sizing: content-box; }
#front p { color: #cfc5b8; font-size: 19px; margin: 14px 0 26px; max-width: 34em; }
#front p.small { color: #a79d92; font-size: 15px; margin: 22px 0 0; }
#front button { padding: 13px 26px; border-radius: 4px; background: #e9b66a; color: #1c1a26; font-size: 20px; }
#front button:disabled { background: #3a3648; color: #d8cebf; cursor: default; }
#front label { display: block; margin-top: 20px; color: #d8cebf; font-size: 16px; }
#front input { accent-color: #e9b66a; }
#day-said { position: fixed; left: 0; right: 0; bottom: max(44px, env(safe-area-inset-bottom)); text-align: center; padding: 0 24px; font-size: 22px; text-shadow: 0 0 3px #000c, 0 1px 12px #000b; opacity: 0; transition: opacity 0.9s; pointer-events: none; }
#day-said.on { opacity: 1; }
#others, #back, #who-said, #who, #birds { display: none !important; }
body.still { cursor: none; }
body.still #bar { opacity: 0; transition: opacity 1.2s; }
`;
let index = readFileSync(join(page, 'index.html'), 'utf8');
index = index.replace(/<title>.*<\/title>/, `<title>${Title}</title>`).replace(/<meta name="claude:search"[^>]*>/, `<meta name="claude:search" content="${Said}">`).replace('<canvas id="view"></canvas>', `<canvas id="view"></canvas>\n${Front}`);
writeFileSync(join(out, 'index.html'), index);
writeFileSync(join(out, 'page.css'), readFileSync(join(out, 'page.css'), 'utf8') + Look);

const all = [], walks = (d) => readdirSync(d).forEach((f) => (statSync(join(d, f)).isDirectory() ? walks(join(d, f)) : all.push(join(d, f))));
walks(out);
const size = all.reduce((n, f) => n + statSync(f).size, 0), text = all.filter((f) => /\.(js|css|html)$/.test(f)).map((f) => readFileSync(f, 'utf8')).join('\n'), asks = [...new Set(text.match(/https?:\/\/[\w.-]+/g) ?? [])];
console.log(`above-page: ${all.length} files, ${(size / 1e6).toFixed(2)} MB${asks.length ? `; names of hosts in the code: ${asks.join(' ')}` : ''}`);

if (taken('publish')) {
  if (all.length > Files || size > Most) throw new Error('too many files, or too large, for a page');
  if (!existsSync(join(out, 'index.html'))) throw new Error('no page');
  const work = mkdtempSync(join(tmpdir(), 'above-page-')), own = (a) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...a], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  own(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${taken('publish')}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  git(['fetch', '-q', 'origin', `+refs/heads/${Branch}:refs/remotes/origin/${Branch}`]);
  const commit = own(['commit-tree', own(['write-tree']), '-p', `origin/${Branch}`, '-F', join(work, 'message')]);
  console.log(`above-page: ${commit}`);
  if (!args.includes('--dry')) console.log(own(['push', 'origin', `${commit}:refs/heads/${Branch}`]));
  rmSync(work, { recursive: true });
}
