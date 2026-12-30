// The shaders' words the game has on all the time in a build as everybody gets it, read from its code (#1771, unity/docs/first-met.md): a word some line turns on under a condition that always holds (a switch AllNew has on, a define the plain build is made with), and no line can turn off again. What cannot be told from the code is taken as only sometimes on. And whether a recording of the shaders' forms was made with those words on.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { keptFolder, kinds, readForms } from './firstmet.mjs';

const plain = ['UNITY_5_3_OR_NEWER', 'UNITY_STANDALONE'];

const withoutComments = (text) => text.replace(/"(?:\\.|[^"\\\n])*"|'(?:\\.|[^'\\\n])*'|\/\/[^\n]*|\/\*[\s\S]*?\*\//g, (m) => (m[0] === '/' ? ' ' : m));

function closes(text, at) {
  const pairs = { '(': ')', '{': '}', '[': ']' }, open = [];
  for (let i = at; i < text.length; i++) {
    const c = text[i];
    if (c === '"' || c === "'") { for (i++; i < text.length && text[i] !== c; i++) if (text[i] === '\\') i++; continue; }
    if (pairs[c]) open.push(pairs[c]);
    else if (c === open.at(-1)) { open.pop(); if (!open.length) return i; }
  }
  return text.length - 1;
}

const and = (a, b) => (a === false || b === false ? false : a && b ? true : null);
const or = (a, b) => (a || b ? true : a === false && b === false ? false : null);
const not = (a) => (a === null ? null : !a);

export function truth(words, known) {
  const parts = words.match(/&&|\|\||==|!=|<=|>=|=>|"(?:\\.|[^"\\])*"|[\w.]+|\S/g) ?? [];
  let i = 0;
  const all = () => { let v = some(); while (parts[i] === '||') { i++; v = or(v, some()); } return v; };
  const some = () => { let v = one(); while (parts[i] === '&&') { i++; v = and(v, one()); } return v; };
  const one = () => {
    let v;
    const first = i;
    if (parts[i] === '!') { i++; return not(one()); }
    if (parts[i] === '(') { i++; v = all(); if (parts[i] === ')') i++; } else {
      const word = parts[i++];
      if (parts[i] === '(') {
        let deep = 0;
        const from = i + 1;
        do { deep += parts[i] === '(' ? 1 : parts[i] === ')' ? -1 : 0; i++; } while (deep > 0 && i < parts.length);
        v = known(word, parts.slice(from, i - 1).join(' '));
      } else v = known(word, null);
    }
    if (i < parts.length && !['&&', '||', ')'].includes(parts[i])) {
      let deep = 0;
      while (i < parts.length && (deep > 0 || !['&&', '||', ')'].includes(parts[i]))) { deep += '([{'.includes(parts[i]) ? 1 : ')]}'.includes(parts[i]) ? -1 : 0; i++; }
      return null;
    }
    return i > first ? v : null;
  };
  const v = all();
  return i >= parts.length ? v : null;
}

export function asBuilt(text, defines) {
  const open = [], out = [];
  for (const line of text.split(/\r?\n/)) {
    const m = /^\s*#\s*(if|elif|else|endif)\b(.*)$/.exec(line), holds = () => truth(m[2], (w) => w === 'true' || defines.includes(w));
    if (!m) { out.push(open.every((o) => o.now) ? line : ''); continue; }
    if (m[1] === 'if') { const now = holds(); open.push({ now, had: now }); }
    else if (m[1] === 'endif') open.pop();
    else { const o = open.at(-1); o.now = !o.had && (m[1] === 'else' || holds()); o.had ||= o.now; }
    out.push('');
  }
  return out.join('\n');
}

export function definesOf(builder, names) {
  const text = withoutComments(builder), lists = /extraScriptingDefines\s*=[^;]*?new\[\]\s*\{([^}]*)\}/.exec(text)?.[1] ?? '';
  return [...plain, ...[...lists.matchAll(/(\w+)\s*\?\s*(?:global::)?([\w.]+)\s*:\s*null/g)]
    .filter(([, asked]) => new RegExp(`\\b${asked}\\s*=\\s*SessionState\\.GetBool\\(\\s*\\w+\\s*,\\s*true\\s*\\)`).test(text))
    .map(([, , word]) => names(word)).filter(Boolean)];
}

function classesOf(files) {
  const all = [];
  for (const { file, text } of files)
    for (const m of text.matchAll(/\b(?:class|struct)\s+(\w+)[^;{(]*\{/g)) { const open = m.index + m[0].length - 1; all.push({ name: m[1], file, text, open, end: closes(text, open) }); }
  return all;
}

const consts = (body) => new Map([...body.matchAll(/\bconst\s+string\s+([^;]+);/g)].flatMap((m) => [...m[1].matchAll(/(\w+)\s*=\s*"([^"]*)"/g)].map((n) => [n[1], n[2]])));

export function readCode(files, { builder, news }) {
  const bare = files.map((f) => ({ ...f, text: withoutComments(f.text) })), stringsOf = (list) => { const all = new Map(); for (const c of list) for (const [k, v] of consts(c.text.slice(c.open, c.end))) if (!all.has(`${c.name}.${k}`)) all.set(`${c.name}.${k}`, v); return all; };
  const first = stringsOf(classesOf(bare)), own = (word) => (/^[A-Z]+(_[A-Z0-9]+)+$/.test(first.get(word) ?? '') ? first.get(word) : null);
  const defines = definesOf(builder, (w) => own(w)), built = bare.map((f) => ({ ...f, text: asBuilt(f.text, defines) })), classes = classesOf(built), strings = stringsOf(classes);
  const table = asBuilt(withoutComments(news), defines), named = consts(table), turned = /VillageWeatherTurnsOn\s*=\s*\{([^}]*)\}/.exec(table)?.[1] ?? '';
  const switches = new Set([...[...table.matchAll(/\bnew\(\s*(?:"([^"]+)"|(\w+))\s*,/g)].map((m) => m[1] ?? named.get(m[2])), ...[...turned.matchAll(/"([^"]+)"/g)].map((m) => m[1])].filter(Boolean).map((n) => `-${n}`));
  return { files: built, classes, strings, switches, defines };
}

const inside = (code, file, at) => code.classes.filter((c) => c.file === file && c.open < at && at <= c.end).sort((a, b) => b.open - a.open);

function textOf(code, words, within) {
  const w = words.trim().replace(/^in\s+/, '').replace(/^global::/, ''), said = /^"([^"]*)"$/.exec(w);
  if (said) return said[1];
  if (!/^[\w.]+$/.test(w)) return null;
  const parts = w.split('.'), member = parts.at(-1), homes = parts.length > 1 ? [parts.at(-2)] : within.map((c) => c.name);
  for (const home of homes) {
    if (code.strings.has(`${home}.${member}`)) return code.strings.get(`${home}.${member}`);
    for (const c of code.classes.filter((c) => c.name === home)) {
      const body = c.text.slice(c.open, c.end), m = new RegExp(`\\b${member}\\s*=\\s*(?:[\\w.]*\\.)?GlobalKeyword\\.Create\\(([^()]*)\\)`).exec(body);
      if (m) return textOf(code, m[1], [c, ...within]);
    }
  }
  return null;
}

function holds(code, words, within, deep = 0) {
  return deep > 12 ? null : truth(words, (word, given) => {
    if (word === 'true' || word === 'false') return word === 'true';
    if (given === null && word === 'Application.isEditor') return false;
    if (given !== null) { const flag = word === 'CommandLine.Has' ? textOf(code, given, within) : null; return flag === null ? null : code.switches.has(flag); }
    const parts = word.replace(/^global::/, '').split('.'), member = parts.at(-1);
    if (parts.length > 2 || !/^\w+$/.test(member)) return null;
    for (const c of code.classes.filter((c) => (parts.length > 1 ? c.name === parts[0] : within.some((w) => w.name === c.name)))) {
      const m = new RegExp(`\\b(?:const|static)\\b[^;{}()]*\\bbool\\s+${member}\\s*(?:=>|\\{\\s*get;\\s*\\}\\s*=|=)\\s*([^;]+);`).exec(c.text.slice(c.open, c.end));
      if (m && !(/=\s*$/.test(m[0].slice(0, m[0].indexOf(m[1]))) && !/=>|\bconst\b|\breadonly\b|get;/.test(m[0].slice(0, m[0].indexOf(m[1]))))) return holds(code, m[1], [c, ...within], deep + 1);
    }
    return null;
  });
}

const statementAt = (text, i) => { while (/\s/.test(text[i] ?? '')) i++; return i; };

function walked(text, at, end, path, seen) {
  let i = statementAt(text, at);
  const word = /^[A-Za-z_]\w*/.exec(text.slice(i, i + 40))?.[0];
  if (text[i] === '{') {
    const close = closes(text, i);
    let within = path, leaves = false;
    for (let k = statementAt(text, i + 1); k < close;) {
      const s = walked(text, k, close, within, seen);
      if (s.guard) within = [...within, ...s.guard];
      if (s.leaves) { leaves = true; within = [...within, 'false']; }
      k = statementAt(text, s.end);
    }
    return { end: close + 1, leaves };
  }
  if (['if', 'for', 'foreach', 'while', 'switch', 'using', 'lock', 'fixed'].includes(word) && text[statementAt(text, i + word.length)] === '(') {
    const open = statementAt(text, i + word.length), close = closes(text, open), asked = text.slice(open + 1, close);
    const under = word === 'if' ? [...path, asked] : ['using', 'lock', 'fixed'].includes(word) ? path : [...path, '?'];
    const then = walked(text, close + 1, end, under, seen);
    if (word !== 'if') return { end: then.end };
    let next = statementAt(text, then.end), other = null;
    if (/^else\b/.test(text.slice(next, next + 5))) { other = walked(text, next + 4, end, [...path, `!(${asked})`], seen); next = other.end; }
    return { end: next, leaves: then.leaves && other?.leaves, guard: then.leaves && !other?.leaves ? [`!(${asked})`] : null };
  }
  if (['do', 'try', 'finally', 'else', 'unsafe', 'checked'].includes(word)) return { end: walked(text, i + word.length, end, path, seen).end };
  if (word === 'catch') { const open = text.indexOf('{', i); return { end: walked(text, open, end, [...path, '?'], seen).end }; }
  const from = i;
  for (; i < end && text[i] !== ';'; i++) if ('({['.includes(text[i])) i = closes(text, i);
  seen(from, i, path);
  return { end: i + 1, leaves: ['return', 'throw', 'break', 'continue'].includes(word) };
}

function linesOf(code) {
  const lines = [], turns = /(?<![\w.])([\w.]+)\s*\.\s*(EnableKeyword|DisableKeyword|SetKeyword)\s*\(/g;
  for (const { file, text } of code.files) {
    if (!turns.test(text)) continue;
    turns.lastIndex = 0;
    const paths = [], told = (from, to, path) => paths.push({ from, to, path });
    for (const m of text.matchAll(/\)\s*(?:where[^{;]*)?(\{|=>)/g)) {
      const at = m.index + m[0].length;
      if (m[1] === '{') walked(text, at - 1, text.length, [], told);
      else walked(text, at, text.length, [], told);
    }
    for (const m of text.matchAll(turns)) {
      const open = m.index + m[0].length - 1, close = closes(text, open), given = text.slice(open + 1, close), within = inside(code, file, m.index);
      const cut = m[2] === 'SetKeyword' ? given.lastIndexOf(',') : given.length, keyword = textOf(code, given.slice(0, cut), within);
      if (keyword === null) continue;
      const path = paths.filter((p) => p.from <= m.index && m.index < p.to).sort((a, b) => b.path.length - a.path.length)[0]?.path ?? ['?'];
      const when = path.map((p) => holds(code, p, within)).reduce(and, true), set = m[2] === 'EnableKeyword' ? true : m[2] === 'DisableKeyword' ? false : holds(code, given.slice(cut + 1), within);
      lines.push({ keyword, file, global: m[1] === 'Shader' && set !== false, on: and(when, set), off: and(when, not(set)) });
    }
  }
  return lines;
}

export function alwaysOn(files, how) {
  const code = readCode(files, how), lines = linesOf(code), found = [];
  for (const keyword of [...new Set(lines.map((l) => l.keyword))].sort()) {
    const mine = lines.filter((l) => l.keyword === keyword), on = mine.find((l) => l.global && l.on === true);
    if (on && mine.every((l) => l.off === false)) found.push({ keyword, file: on.file });
  }
  return found;
}

export function passesWith(shader, keyword) {
  const text = withoutComments(shader), name = /^\s*Shader\s+"([^"]+)"/m.exec(text)?.[1], takes = new RegExp(`#pragma\\s+multi_compile\\w*[^\\n]*\\b${keyword}\\b`), passes = [];
  let number = 0;
  const shared = takes.test(text.split(/\bPass\s*\{/)[0]);
  for (const m of text.matchAll(/\bPass\s*\{/g)) {
    const body = text.slice(m.index, closes(text, m.index + m[0].length - 1));
    number++;
    if (shared || takes.test(body)) passes.push((/\bName\s+"([^"]+)"/.exec(body)?.[1] ?? `pass ${number}`).toUpperCase());
  }
  return { name, passes };
}

export function staleOf(words, shaders, lists) {
  const stale = [];
  for (const { keyword, file } of words) {
    const having = new Map(shaders.map((s) => passesWith(s, keyword)).filter((s) => s.passes.length).map((s) => [s.name, new Set(s.passes)]));
    const chapters = [];
    for (const { chapter, text } of lists) {
      const could = readForms(text).filter((f) => f.kept && having.get(f.shader)?.has(f.pass));
      if (could.length && !could.some((f) => f.on.includes(keyword))) chapters.push({ chapter, forms: could.length });
    }
    if (chapters.length) stale.push({ keyword, file, chapters });
  }
  return stale;
}

export const chapterOf = (file) => file.replace(/^\d+-/, '').replace(/\.forms\.txt$/, '');

export function staleSaid(machine, stale) {
  return stale.map(({ keyword, file, chapters }) => `${machine}: ${keyword} is on in all the game draws (${file}) and in none of the forms recorded that can have it: ${chapters.map((c) => `${c.chapter} (${c.forms})`).join(', ')}. Record again on this machine, in a development build: node tools/measure/play/forms.mjs record${chapters.some((c) => c.chapter === 'played') ? ', and what was played by hand: node tools/measure/play/forms.mjs record --played' : ''}`);
}

export function listLacks(words, list, shaderOf) {
  const forms = list.split(/^ {2}- first:/m).slice(1).flatMap((part) => {
    const shader = shaderOf(/guid: (\w+)/.exec(part)?.[1] ?? '');
    return shader ? [...part.matchAll(/^ *- keywords:(.*(?:\n {8,}\S.*)*)/gm)].map((m) => ({ shader, on: m[1].split(/\s+/) })) : [];
  });
  return words.flatMap(({ keyword }) => {
    const could = forms.filter((f) => passesWith(f.shader, keyword).passes.length);
    return could.length && !could.some((f) => f.on.includes(keyword)) ? [{ keyword, forms: could.length }] : [];
  });
}

export function recordingsJudged(root, { kept = keptFolder } = {}) {
  const assets = path.join(root, 'unity', 'Assets', 'Boat'), scripts = path.join(assets, 'Scripts'), read = (f) => readFileSync(f, 'utf8');
  const under = (folder, end) => readdirSync(folder, { recursive: true }).map((f) => f.split(path.sep).join('/')).filter((f) => f.endsWith(end)).sort();
  const files = under(scripts, '.cs').filter((f) => !/(^|\/)(Tests|Editor)\//.test(f)).map((file) => ({ file, text: read(path.join(scripts, file)) }));
  const words = alwaysOn(files, { builder: read(path.join(assets, 'Editor', 'WindowsBuild.cs')), news: read(path.join(scripts, 'World', 'AllNew.cs')) });
  const drawn = under(assets, '.shader'), shaders = drawn.map((f) => read(path.join(assets, f)));
  const byGuid = new Map(drawn.map((f, i) => [/^guid: (\w+)/m.exec(read(path.join(assets, `${f}.meta`)))?.[1], shaders[i]])), before = path.join(assets, 'ShadersMet.shadervariants');
  const lacks = existsSync(before) ? listLacks(words, read(before), (guid) => byGuid.get(guid)) : [];
  return Object.entries(kinds).map(([machine, kind]) => {
    const folder = path.join(root, kept, kind), lists = existsSync(folder) ? under(folder, '.forms.txt').map((f) => ({ chapter: chapterOf(f), text: read(path.join(folder, f)) })) : [];
    return { machine, words, chapters: lists.map((l) => l.chapter), stale: staleOf(words, shaders, lists), instead: lists.length ? [] : lacks };
  });
}
