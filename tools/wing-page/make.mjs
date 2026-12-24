// Makes the page of the wing of sailcloth (brief 334, branch pages/wing) out of the walking page: the city above the clouds alone, begun on the Lip with the wing on one's back, and the islands below it. Usage: node tools/wing-page/make.mjs [--isles (tell the islands anew; needs .NET 8)] [--page (only the page's own files, the town as it was made)] [--publish "<what changed>" [--dry]]. The town first: node tools/walk-page/make.mjs --build --only peak-hanging
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), walk = join(root, 'tools/walk-page'), from = join(walk, 'out'), out = join(here, 'out'), told = join(walk, 'build/wing-told'), Key = 'peak-hanging', Branch = 'pages/wing', args = process.argv.slice(2);
const Title = 'A wing of sailcloth', Said = 'From the city above the clouds down to the sea. A try from a game about boats.';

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

if (args.includes('--isles') || !existsSync(join(told, 'isles.json'))) {
  const bin = join(walk, 'build/wingbin');
  execFileSync('dotnet', ['build', join(walk, 'Wing'), '-c', 'Release', '-v', 'q', '--nologo', '-o', bin], { stdio: 'inherit' });
  execFileSync('dotnet', [join(bin, 'wingtold.dll'), told], { stdio: 'inherit' });
}
const ownTalk = (f) => !/^(sound|talk|letters)-/.test(f) || f.startsWith(`sound-${Key}`) || f.startsWith(`talk-${Key}`) || f === 'letters-peak.json' || f === 'letters-chalk.json';
if (!args.includes('--page')) {
  rmSync(out, { recursive: true, force: true });
  copied(join(from, Key), join(out, Key));
  copied(join(from, 'people'), join(out, 'people'));
  for (const f of readdirSync(join(out, 'people'))) if (!f.endsWith('.json') && f !== JSON.parse(readFileSync(join(from, 'places.json'), 'utf8')).places.find((p) => p.key === Key).folk) rmSync(join(out, 'people', f), { recursive: true });
  copyFileSync(join(from, 'who.jpg'), join(out, 'who.jpg'));
}
const list = JSON.parse(readFileSync(join(from, 'places.json'), 'utf8')), place = list.places.find((p) => p.key === Key);
const parts = recut(join(out, Key), /^\d+\.json$/), later = recut(join(out, Key), /^later-\d+\.json$/), people = recut(join(out, 'people'), /^\d+\.json$/), folks = recut(join(out, 'people', place.folk), /^\d+\.json$/);
copied(join(walk, 'page'), out, ownTalk);
rmSync(join(out, 'clouds'), { recursive: true, force: true });
copied(join(walk, 'page/clouds'), join(out, 'clouds'), (f) => !/storm/.test(f));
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
mkdirSync(join(out, 'isles'), { recursive: true });
copyFileSync(join(told, 'isles.json'), join(out, 'isles/isles.json'));
for (const f of readdirSync(told).filter((n) => n.endsWith('.bin'))) writeFileSync(join(out, 'isles', f.replace('.bin', '.json')), JSON.stringify(gzipSync(readFileSync(join(told, f)), { level: 9 }).toString('base64')));
writeFileSync(join(out, 'places.json'), JSON.stringify({ ...list, people, title: Title, said: Said, places: [{ ...place, parts, later, folks, name: 'The Lip', leg: undefined, tale: 'Ten steps, and then nothing under you.', line: 'Five in the afternoon. The wind comes up the wall.', wing: 'isles', picture: existsSync(join(here, 'picture.jpg')) ? 'picture.jpg' : null }] }, null, 1));
if (existsSync(join(here, 'picture.jpg'))) copyFileSync(join(here, 'picture.jpg'), join(out, 'picture.jpg'));
writeFileSync(join(out, 'index.html'), readFileSync(join(walk, 'page/index.html'), 'utf8').replace(/<title>.*<\/title>/, `<title>${Title}</title>`).replace(/<meta name="claude:search"[^>]*>/, `<meta name="claude:search" content="${Said}">`).replace(/<h1 id="title">.*?<\/h1>/, `<h1 id="title">${Title}</h1>`));
const all = [], walks = (d) => readdirSync(d).forEach((f) => (statSync(join(d, f)).isDirectory() ? walks(join(d, f)) : all.push(join(d, f))));
walks(out);
const size = all.reduce((n, f) => n + statSync(f).size, 0), most = all.map((f) => [statSync(f).size, f.slice(out.length + 1)]).sort((a, b) => b[0] - a[0])[0];
console.log(`wing-page: ${all.length} files, ${(size / 1e6).toFixed(1)} MB, the largest ${most[1]} ${most[0].toLocaleString('en')} bytes`);

const at = args.indexOf('--publish');
if (at >= 0) {
  if (all.length > 250 || size > 45e6 || most[0] > 940000) throw new Error('too many files, or too large, for a page');
  const work = mkdtempSync(join(tmpdir(), 'wing-page-')), git = (a) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...a], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${args[at + 1]}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  console.log(`wing-page: ${commit}`);
  if (!args.includes('--dry')) console.log(git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]));
  rmSync(work, { recursive: true });
}
