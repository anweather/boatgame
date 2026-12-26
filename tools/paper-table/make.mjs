// Makes each kit's table one file with nothing outside it, in out/ (index.html, a new home; sun-board.html): the look and the scripts of page/ laid into the page, the sun board's drawings and rules taken from its print and its write-up. With --publish they also go on their own branch, pages/a-paper-table: one commit with no parent, by force, that branch only. Usage: node tools/paper-table/make.mjs [--publish "<what changed>"]
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), read = (name) => readFileSync(join(here, 'page', name), 'utf8'), doc = (name) => readFileSync(join(here, '../../docs/design/paper', name), 'utf8').replace(/\r/g, '');
export const Pages = { 'index.html': ['text.js', 'common.js', 'kit.js', 'moves.js', 'table.js'], 'sun-board.html': ['text.js', 'common.js', 'print.js', 'sun-board-sums.js', 'sun-board.js'] };

const inline = (text) => text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/\[([^\]]*)\]\([^)]*\)/g, '$1').replace(/\*\*([^*]+)\*\*/g, '<b>$1</b>').replace(/\*([^*]+)\*/g, '<i>$1</i>');
export const htmlOf = (markdown) => markdown.trim().split(/\n\n+/).map((block) => {
  const kind = /^\d+\. /.test(block) ? 'ol' : /^- /.test(block) ? 'ul' : null;
  if (kind) return `<${kind}>${block.split(/\n(?=\d+\. |- )/).map((item) => `<li>${inline(item.replace(/^(\d+\.|-) /, '').replace(/\n\s*/g, ' '))}</li>`).join('')}</${kind}>`;
  if (block.startsWith('> ')) return `<blockquote>${inline(block.replace(/^> ?/gm, '').replace(/\n/g, ' '))}</blockquote>`;
  return `<p>${inline(block.replace(/\n/g, ' '))}</p>`;
}).join('');
const section = (text, title) => { const at = text.indexOf(`### ${title}\n`); if (at < 0) throw new Error(`P2-crossing.md has no part "${title}"`); return htmlOf(text.slice(at).split('\n').slice(1).join('\n').split(/^###? /m)[0]); };
const group = (svg, opening) => {
  const at = svg.indexOf(opening);
  if (at < 0) throw new Error(`the print has no ${opening}`);
  const from = at + opening.length, tags = /<g[ >]|<\/g>/g;
  tags.lastIndex = from;
  for (let depth = 1; ;) { const tag = tags.exec(svg); depth += tag[0] === '</g>' ? -1 : 1; if (!depth) return svg.slice(from, tag.index); }
};
export const printed = () => {
  const [pieces, truth, crew] = doc('print/P2-sun-board.html').split('<section').slice(1).map((sheet) => sheet.slice(sheet.indexOf('>', sheet.indexOf('<svg')) + 1, sheet.lastIndexOf('</svg>'))), rules = doc('P2-crossing.md');
  const defs = truth.slice(truth.indexOf('<defs>') + 6, truth.indexOf('</defs>')), example = group(pieces, '<g transform="translate(37 45.23) scale(0.53)">'), signs = [...example.matchAll(/rotate\(-191\.51\)">(<path class="fine" transform="translate\(0 3\.4\)[^>]*>)/g)].map((m) => m[1]);
  const grid = `<g id="grid">${group(truth, '<g id="grid">')}</g>`, chart = group(crew, '<g transform="translate(0 9)">').replace(/<use [^>]*#grid[^>]*>/, grid);
  return {
    Print: {
      deck: group(pieces, '<g transform="translate(62.3 80)">'), board: group(pieces, '<g transform="translate(50.3 194)">'), shadow: group(pieces, '<g transform="translate(184.1 13.2) rotate(90)">'), pointer: group(pieces, '<g transform="translate(185.8 76) rotate(90)">'),
      palm: signs[0], hill: signs[1], patterns: defs, crewChart: chart, trueChart: truth, clouds: group(truth, '<g transform="translate(193 104.5)">'), bigDisc: group(crew, '<g transform="translate(225 37)">'), smallDisc: group(crew, '<g transform="translate(211 86)">'),
    },
    SunRules: {
      crew: ['What it is', 'Cut a notch: ashore, in the sun, for an hour', 'Read the board: at sea, in the sun, with your free hand', 'Each hour at sea'].map((title) => [title.split(':')[0], section(rules, title)]),
      short: section(rules, 'Each hour at sea'), holder: `<h3>The chart holder's part</h3>${section(rules, "The chart holder's part")}<h3>The low island</h3>${section(rules, 'The low island')}`,
    },
  };
};
const print = () => { const made = printed(); return `const Print = ${JSON.stringify(made.Print)};\nconst SunRules = ${JSON.stringify(made.SunRules)};\n`.replace(/<\/script/g, '<\\/script'); };
const plain = (name) => (name === 'print.js' ? print() : read(name).replace(/^import .*;\n/gm, '').replace(/^export (?=const )/gm, ''));
export const page = (name) => read(name).replace(/<link rel="stylesheet" href="([^"]*)">/g, (_, css) => `<style>\n${read(css)}</style>`).replace(/<script type="module" src="[^"]*"><\/script>/, () => `<script type="module">\n${Pages[name].map(plain).join('\n')}</script>`);

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  mkdirSync(join(here, 'out'), { recursive: true });
  for (const name of Object.keys(Pages)) { const made = page(name); writeFileSync(join(here, 'out', name), made); console.log(`paper-table: out/${name}, ${(made.length / 1000).toFixed(0)} kB`); }
  const at = process.argv.indexOf('--publish'), said = process.argv[at + 1], branch = 'refs/heads/pages/a-paper-table';
  if (at > 0 && !said) throw new Error('say what changed: --publish "<what changed>"');
  if (at > 0) {
    const git = (args, input) => execFileSync('git', args, { cwd: here, encoding: 'utf8', input }).trim();
    const tree = git(['mktree'], Object.keys(Pages).map((name) => `100644 blob ${git(['hash-object', '-w', `out/${name}`])}\t${name}\n`).join(''));
    const commit = git(['commit-tree', tree, '-F', '-'], `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`), live = git(['ls-remote', 'origin', branch]).split('\t')[0];
    git(['push', `--force-with-lease=${branch}:${live}`, 'origin', `${commit}:${branch}`]);
    console.log(`paper-table: ${commit.slice(0, 8)} on pages/a-paper-table`);
  }
}
