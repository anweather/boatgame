// Puts the whole page into one file, share/index.html: open it with a double click, send it, or lay it anywhere that serves files. No sliders, nothing of the C#, nothing fetched. Usage: node tools/share.mjs
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { basename, dirname, join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { at, filesIn, madeAt, shown, stops, thingsAt } from './lib.mjs';
import { turned } from './turn.mjs';

function gathers() {
  const had = new Map(), all = [];
  const takes = (file) => {
    if (had.has(file)) return had.get(file);
    const own = `$m${had.size}`, names = [];
    had.set(file, own);
    const text = readFileSync(file, 'utf8')
      .replace(/^import\s+([^'"]+?)\s+from\s+['"](\.[^'"]+)['"];?/gm, (_, what, from) => {
        const m = takes(resolve(dirname(file), from));
        return what.startsWith('{') ? `const ${what.replace(/(\w+)\s+as\s+/g, '$1: ')} = ${m};` : what.startsWith('*') ? `const ${what.split(/\s+/).pop()} = ${m};` : `const ${what} = ${m}.default;`;
      })
      .replace(/^export\s+default\s+/gm, '$out.default = ')
      .replace(/^export\s+((?:async\s+)?function\*?|const|let|class)\s+(\w+)/gm, (_, kind, name) => { names.push(name); return `${kind} ${name}`; });
    const odd = /^(?:import|export)\b.*/m.exec(text);
    if (odd) stops(`${shown(file)}: share does not know "${odd[0]}"; write import x from './x.js', export const, export function or export default`);
    all.push(`const ${own} = (() => { const $out = {};\n${text}\nreturn Object.assign($out, { ${names.join(', ')} }); })();`);
    return own;
  };
  return { all, takes };
}

export function shared(to = at('share/index.html')) {
  const { fine, refused } = turned();
  if (!fine) stops(`not turned:\n  ${refused.join('\n  ')}`);
  const { all, takes } = gathers(), play = takes(at('page/play.js')), rules = takes(join(madeAt, 'rules.js'));
  const things = filesIn(thingsAt, '.js').map((f) => `'${basename(f, '.js')}': ${takes(f)}.default`);
  const script = `${all.join('\n')}\nconst strip = document.getElementById('wrong');\n${play}.field(${rules}.rules, ${rules}.types, { ${things.join(', ')} }, { wrong(name, text) { console.error(\`Error: \${text}\`); strip.hidden = false; strip.textContent += text + '\\n'; } });\n`;
  const page = readFileSync(at('page/index.html'), 'utf8')
    .replace('<link rel="stylesheet" href="page.css">', () => `<style>\n${readFileSync(at('page/page.css'), 'utf8')}</style>`)
    .replace('<script type="module" src="main.js"></script>', () => `<script type="module">\n${script.replaceAll('</script', '<\\/script')}</script>`);
  mkdirSync(dirname(to), { recursive: true });
  writeFileSync(to, page);
  return page.length;
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) console.log(`share/index.html: ${Math.round(shared() / 1024)} KB, the whole page in one file`);
