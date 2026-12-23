// The structure rules (#1542, found by the review in #1541, docs/work/prototype-mode.md): a switch's value read by its own copy of the reader, a class named by an experiment's switch with no plain test, a shader include over its size or grown too much on a branch, a shader line over its length, one look's names inside another look's branch. Each rule is given the files and its settings as data (tools/work/structure.txt) and names nothing of this game; each finding has a key the known list (tools/work/structure-known.txt) counts.
export const Rules = ['reader copy', 'switch test', 'include size', 'include growth', 'shader line', 'look crossing'];
export const Unlisted = ['include growth'];

export function readSettings(text) {
  const s = { readerHomes: [], readerCopy: null, testsFolder: null, includeMost: Infinity, includeGrows: Infinity, includeGrowsFrom: 0, shaderLineMost: Infinity, looks: [], includes: ['.hlsl', '.cginc'], shaders: ['.shader', '.hlsl', '.compute', '.cginc'], code: null };
  for (const raw of String(text ?? '').split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const at = l.search(/\s/);
    const key = at < 0 ? l : l.slice(0, at);
    const rest = at < 0 ? '' : l.slice(at).trim();
    if (key === 'reader-home') s.readerHomes.push(rest);
    else if (key === 'reader-copy') s.readerCopy = new RegExp(rest);
    else if (key === 'switch-tests') s.testsFolder = rest;
    else if (key === 'code') s.code = rest;
    else if (key === 'include-most') s.includeMost = Number(rest);
    else if (key === 'include-grows') s.includeGrows = Number(rest);
    else if (key === 'include-grows-from') s.includeGrowsFrom = Number(rest);
    else if (key === 'shader-line-most') s.shaderLineMost = Number(rest);
    else if (key === 'look') { const [name, ...tokens] = rest.split(/\s+/); s.looks.push({ name, tokens }); }
    else throw new Error(`structure settings: unknown key ${key}`);
  }
  return s;
}

const lineOf = (text, index) => text.slice(0, index).split('\n').length;
const under = (path, prefix) => (prefix.endsWith('/') ? path.startsWith(prefix) : path === prefix);
const finding = (rule, path, line, said) => ({ rule, key: `${rule.replace(' ', '-')} ${path}`, path, line, said: `${path}${line ? ':' + line : ''}: ${rule}: ${said}` });

export function stripComments(text) {
  let out = '';
  let i = 0;
  while (i < text.length) {
    if (text[i] === '/' && text[i + 1] === '/') { while (i < text.length && text[i] !== '\n') { out += ' '; i++; } }
    else if (text[i] === '/' && text[i + 1] === '*') {
      while (i < text.length && !(text[i] === '*' && text[i + 1] === '/')) { out += text[i] === '\n' ? '\n' : ' '; i++; }
      out += '  ';
      i += 2;
    } else if (text[i] === '"') {
      out += text[i++];
      while (i < text.length && text[i] !== '"' && text[i] !== '\n') { if (text[i] === '\\') { out += ' '; i++; } out += ' '; i++; }
      if (i < text.length) out += text[i++];
    } else out += text[i++];
  }
  return out;
}

export function readerCopies(files, settings) {
  const out = [];
  if (!settings.readerCopy) return out;
  const pattern = new RegExp(settings.readerCopy.source, 'g');
  for (const [path, text] of files) {
    if (!path.endsWith('.cs') || settings.readerHomes.some((h) => under(path, h))) continue;
    for (const m of text.matchAll(pattern)) out.push(finding('reader copy', path, lineOf(text, m.index), `a switch's value read by a copy of the reader; read it by the shared one (${settings.readerHomes.join(', ')}): ${m[0]}`));
  }
  return out;
}

export const testsFolderOf = (template, module) => template.replace('{Module}', module.charAt(0).toUpperCase() + module.slice(1)).replace('{module}', module);

export function placedTests(files, rows, template) {
  if (!template) return [];
  const texts = new Map(files);
  return rows.filter((r) => r.project && texts.has(r.file)).map((r) => [testsFolderOf(template, r.project) + r.file.split('/').pop(), texts.get(r.file)]);
}

export function switchTests({ switches, files, plain, testFiles, settings, isExperimentIssue = (i) => /^#\d+$/.test(i ?? '') }) {
  const out = [];
  if (!settings.testsFolder) return out;
  for (const s of switches) {
    if (!isExperimentIssue(s.issue)) continue;
    const literal = `"${s.name}"`;
    for (const [path, text] of files) {
      if (!path.endsWith('.cs') || !text.includes(literal) || /\/Tests\//.test(path) || settings.readerHomes.some((h) => under(path, h))) continue;
      const name = path.split('/').pop().replace(/\.cs$/, '');
      const folder = testsFolderOf(settings.testsFolder, s.owner);
      const named = new RegExp(`\\b${name}\\b`);
      const tested = testFiles.some(([p, t]) => p.startsWith(folder) && named.test(t));
      if (!plain.has(path)) out.push(finding('switch test', path, lineOf(text, text.indexOf(literal)), `${name}, named by the experiment's switch ${s.name} (${s.issue}), is not plain: the build with no engine does not compile it; keep its numbers in a plain class with a test in ${folder}`));
      else if (!tested) out.push(finding('switch test', path, lineOf(text, text.indexOf(literal)), `${name}, named by the experiment's switch ${s.name} (${s.issue}), has no test in ${folder} that names it`));
    }
  }
  return out;
}

export const lineCount = (text) => (text.endsWith('\n') ? text.slice(0, -1) : text).split('\n').length;

export function includeSizes(files, settings, before = new Map()) {
  const out = [];
  for (const [path, text] of files) {
    if (!settings.includes.some((k) => path.endsWith(k))) continue;
    const n = lineCount(text);
    if (n > settings.includeMost) out.push(finding('include size', path, 0, `${n} lines, over ${settings.includeMost}: split each part into its own include`));
    const was = before.get(path);
    if (was && n >= settings.includeGrowsFrom && n > was * (1 + settings.includeGrows)) out.push(finding('include growth', path, 0, `grew from ${was} to ${n} lines on this branch, over ${Math.round(settings.includeGrows * 100)}%: put the new part in its own include`));
  }
  return out;
}

export function shaderLines(files, settings) {
  const out = [];
  for (const [path, text] of files) {
    if (!settings.shaders.some((k) => path.endsWith(k))) continue;
    text.split('\n').forEach((row, i) => {
      const n = row.replace(/\s+$/, '').length;
      if (n > settings.shaderLineMost) out.push(finding('shader line', path, i + 1, `${n} characters, over ${settings.shaderLineMost}: name its parts`));
    });
  }
  return out;
}

const matches = (token, word) => (token.endsWith('*') ? word.startsWith(token.slice(0, -1)) : word === token);
const looksIn = (looks, text) => {
  const words = new Set(text.match(/[A-Za-z_]\w*/g) ?? []);
  return looks.filter((l) => l.tokens.some((t) => [...words].some((w) => matches(t, w))));
};

function closing(code, open, a, b) {
  let depth = 0;
  for (let i = open; i < code.length; i++) {
    if (code[i] === a) depth++;
    else if (code[i] === b && --depth === 0) return i;
  }
  return code.length - 1;
}

export function lookCrossings(files, settings) {
  const out = [];
  if (settings.looks.length < 2) return out;
  for (const [path, text] of files) {
    if (!settings.shaders.some((k) => path.endsWith(k))) continue;
    const code = stripComments(text);
    const seen = new Set();
    for (const m of code.matchAll(/\bif\s*\(/g)) {
      const open = m.index + m[0].length - 1;
      const close = closing(code, open, '(', ')');
      const owners = looksIn(settings.looks, code.slice(open, close + 1));
      if (owners.length !== 1) continue;
      let start = close + 1;
      while (start < code.length && /\s/.test(code[start])) start++;
      const end = code[start] === '{' ? closing(code, start, '{', '}') : code.indexOf(';', start);
      const body = code.slice(start, end + 1);
      const others = settings.looks.filter((l) => l !== owners[0]);
      body.split('\n').forEach((row, i) => {
        for (const other of looksIn(others, row)) {
          const line = lineOf(code, start) + i;
          const k = `${line} ${other.name}`;
          if (seen.has(k)) continue;
          seen.add(k);
          out.push(finding('look crossing', path, line, `${other.name}'s names inside ${owners[0].name}'s branch: give each look its own function: ${text.split('\n')[line - 1].trim().slice(0, 90)}`));
        }
      });
    }
  }
  return out;
}

export function structureFindings({ files, settings, switches = [], plain = new Set(), testFiles = [], before = new Map() }) {
  const code = settings.code ? files.filter(([p]) => p.startsWith(settings.code)) : files;
  return [
    ...readerCopies(code, settings),
    ...switchTests({ switches, files: code, plain, testFiles, settings }),
    ...includeSizes(code, settings, before),
    ...shaderLines(code, settings),
    ...lookCrossings(code, settings),
  ];
}
