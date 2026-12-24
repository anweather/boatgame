// Makes the page of the one mountain (brief 352, branch pages/mountain) out of the walking page: the way up from the quay, the hanging side and the crown, walked without a wait (page/mountain.js), with the game's clouds over them. Usage: node tools/mountain-page/make.mjs [--publish "<what changed>" [--dry]]. The places first: node tools/walk-page/make.mjs --build --only the-way-up,peak-hanging,peak-crown
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), walk = join(root, 'tools/walk-page'), from = join(walk, 'out'), out = join(here, 'out'), Keys = ['the-way-up', 'peak-hanging', 'peak-crown'], Sound = 'peak-hanging', Branch = 'pages/mountain', args = process.argv.slice(2);
const Title = 'The mountain above the clouds', Said = 'From a quay in the rain, through the cloud, to a town that hangs over it. A place from a game about boats.';

const Most = 930000;

function recut(folder, name) {
  const files = readdirSync(folder).filter((f) => name.test(f)).sort((a, b) => Number(/(\d+)\.json/.exec(a)[1]) - Number(/(\d+)\.json/.exec(b)[1])), stem = files[0].replace(/\d+\.json$/, ''), text = files.map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8'))).join('');
  for (const f of files) rmSync(join(folder, f));
  let n = 0;
  for (let at = 0; at < text.length; at += Most) writeFileSync(join(folder, `${stem}${n++}.json`), JSON.stringify(text.slice(at, at + Most)));
  return n;
}

function copied(a, b, keeps = () => true) {
  mkdirSync(b, { recursive: true });
  for (const f of readdirSync(a)) {
    if (statSync(join(a, f)).isDirectory()) copied(join(a, f), join(b, f), keeps);
    else if (keeps(f)) copyFileSync(join(a, f), join(b, f));
  }
}

const list = JSON.parse(readFileSync(join(from, 'places.json'), 'utf8')), folk = 'peak', sounds = new Set(Keys.flatMap((k) => (existsSync(join(walk, `page/sound-${k}.json`)) ? [JSON.parse(readFileSync(join(walk, `page/sound-${k}.json`), 'utf8')).clipsOf ?? k] : [])));
const kept = (f) => !/^(sound|talk|letters)-/.test(f) || Keys.some((k) => f === `sound-${k}.json` || f === `talk-${k}.json`) || [...sounds].some((k) => new RegExp(`^sound-${k}-\\d+\\.json$`).test(f)) || f === 'letters-peak.json' || f === 'letters-chalk.json';
rmSync(out, { recursive: true, force: true });
for (const k of Keys) copied(join(from, k), join(out, k));
copied(join(from, 'people'), join(out, 'people'));
for (const f of readdirSync(join(out, 'people'))) if (!f.endsWith('.json') && f !== folk) rmSync(join(out, 'people', f), { recursive: true });
copyFileSync(join(from, 'who.jpg'), join(out, 'who.jpg'));
const people = recut(join(out, 'people'), /^\d+\.json$/), folks = recut(join(out, 'people', folk), /^\d+\.json$/), made = Keys.map((k) => ({ ...list.places.find((p) => p.key === k), parts: recut(join(out, k), /^\d+\.json$/), later: recut(join(out, k), /^later-\d+\.json$/), folks, leg: undefined }));
copied(join(walk, 'page'), out, kept);
rmSync(join(out, 'clouds'), { recursive: true, force: true });
copied(join(walk, 'page/clouds'), join(out, 'clouds'), (f) => !/storm|broken/.test(f));
for (const f of readdirSync(join(out, 'clouds')).filter((n) => n.endsWith('.gz'))) {
  const text = readFileSync(join(out, 'clouds', f)).toString('base64');
  rmSync(join(out, 'clouds', f));
  for (let k = 0; k * Most < text.length || !k; k++) writeFileSync(join(out, 'clouds', f.replace('.gz', `.${k}.json`)), JSON.stringify(text.slice(k * Most, (k + 1) * Most)));
}
const reader = readFileSync(join(out, 'clouds.js'), 'utf8'), plainly = `    const got = await fetch(base + f);
    if (!got.ok) throw new Error(\`\${f}: \${got.status}\`);
    return got.arrayBuffer();`, long = Object.fromEntries(readdirSync(join(walk, 'page/clouds')).filter((n) => n.endsWith('.gz')).map((f) => [f, Math.max(1, Math.ceil((Math.ceil(statSync(join(walk, 'page/clouds', f)).size / 3) * 4) / Most))]));
if (!reader.includes(plainly)) throw new Error('clouds.js reads its files another way now: teach make.mjs');
writeFileSync(join(out, 'clouds.js'), reader.replace(plainly, `    const texts = await Promise.all(Array.from({ length: Parts[f] }, async (_, k) => (await fetch(base + f.replace('.gz', \`.\${k}.json\`))).json()));
    return Uint8Array.from(atob(texts.join('')), (c) => c.charCodeAt(0));`).replace('const unzipped =', `const Parts = ${JSON.stringify(long)};\nconst unzipped =`));
const told = join(walk, 'build/wing-told'), bin = join(walk, 'build/wingbin');
if (!existsSync(join(told, 'isles.json'))) {
  execFileSync('dotnet', ['build', join(walk, 'Wing'), '-c', 'Release', '-v', 'q', '--nologo', '-o', bin], { stdio: 'inherit' });
  execFileSync('dotnet', [join(bin, 'wingtold.dll'), told], { stdio: 'inherit' });
}
mkdirSync(join(out, 'isles'), { recursive: true });
copyFileSync(join(told, 'isles.json'), join(out, 'isles/isles.json'));
for (const f of readdirSync(told).filter((n) => n.endsWith('.bin'))) writeFileSync(join(out, 'isles', f.replace('.bin', '.json')), JSON.stringify(gzipSync(readFileSync(join(told, f)), { level: 9 }).toString('base64')));
for (const f of readdirSync(here).filter((n) => /^picture-\d\.jpg$/.test(n))) copyFileSync(join(here, f), join(out, f));
const Begins = [
  { leap: 'isles', name: 'The quay, in the rain', tale: 'One goes up on foot, or in the basket. It is a quarter of an hour, and then it grows light.' },
  { within: 'the-way-up', spot: 'hanging', name: 'The town that hangs', tale: 'Already up, where the hoist sets one down, at a low sun.' },
  { within: 'the-way-up', spot: 'crown', name: 'The crown', tale: 'Rope bridges, a round lake on the top, and at dusk the cloud comes over the saddle.' },
];
const own = join(out, 'sound-peak-hanging.json');
if ([0, 1, 2, 3, 4, 5].every((k) => readFileSync(join(out, `sound-peak-hanging-${k}.json`)).equals(readFileSync(join(out, `sound-peak-${k}.json`))))) {
  writeFileSync(own, JSON.stringify({ ...JSON.parse(readFileSync(own, 'utf8')), clipsOf: 'peak' }));
  for (let k = 0; k < 6; k++) rmSync(join(out, `sound-peak-hanging-${k}.json`));
}
writeFileSync(join(out, 'places.json'), JSON.stringify({ ...list, people, title: Title, said: Said, places: made.map((p, i) => ({ ...p, ...Begins[i], picture: existsSync(join(here, `picture-${i}.jpg`)) ? `picture-${i}.jpg` : null })) }, null, 1));
writeFileSync(join(out, 'index.html'), readFileSync(join(walk, 'page/index.html'), 'utf8').replace(/<title>.*<\/title>/, `<title>${Title}</title>`).replace(/<meta name="claude:search"[^>]*>/, `<meta name="claude:search" content="${Said}">`).replace(/<h1 id="title">.*?<\/h1>/, `<h1 id="title">${Title}</h1>`));
const all = [], walks = (d) => readdirSync(d).forEach((f) => (statSync(join(d, f)).isDirectory() ? walks(join(d, f)) : all.push(join(d, f))));
walks(out);
const size = all.reduce((n, f) => n + statSync(f).size, 0), most = all.map((f) => [statSync(f).size, f.slice(out.length + 1)]).sort((a, b) => b[0] - a[0])[0];
console.log(`mountain-page: ${all.length} files, ${(size / 1e6).toFixed(1)} MB, the largest ${most[1]} ${most[0].toLocaleString('en')} bytes`);

const at = args.indexOf('--publish');
if (at >= 0) {
  if (all.length > 250 || size > 45e6 || most[0] > 940000) throw new Error('too many files, or too large, for a page');
  const work = mkdtempSync(join(tmpdir(), 'mountain-page-')), git = (a) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...a], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${args[at + 1]}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(`mountain-page: ${commit}`);
  if (!args.includes('--dry')) console.log(git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]));
  rmSync(work, { recursive: true });
}
