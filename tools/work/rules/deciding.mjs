// A component may not decide (browser first): what a change adds to a component of the game, a class built on MonoBehaviour or NetworkBehaviour, that belongs in a plain rule: several new numbers a designer would turn, a sum that moves something by itself, and many new choices by a number in what runs every frame. It reads the lines a change adds, never what was there; how far a thing is drawn, how often it is looked at, how big it is and where it stands are the component's own.
import { scanned } from './csharp.mjs';

const scripts = 'unity/Assets/Boat/Scripts/';
export const Fails = false, ChoicesAtOnce = 9, NumbersAtOnce = 2;
export const leftOut = [
  { pattern: /(?:Hud|Meter)\w*\.cs$/, why: 'what is written on the glass, and the meters' },
  { pattern: /\/(Tests|Editor)\//, why: 'tests and the Editor' },
  { pattern: /^(Measure|Net|Menu)\//, why: 'the measurers, the network\'s plumbing and the menu' },
];
const drawing = /colou?r|tint|alpha|opac|fade|glow|shade|shadow|light|lit|bright|dark|blur|fog|haze|mesh|material|texture|shader|pixel|screen|font|layer|queue|draw|drawn|render|look|lod|level|cull|bound|sharp|smooth|bias|near|clip|segments|sides|rings|verts|capacity|most|count|buffer|pool|kept|size|version|priority|order|hash|epsilon|tiny|volume|pitch|gain|loud|hear|sound|spatial|sample|every|settle|budget|timeout|puff|spray|smoke|wide|high|tall|long|thick|round|out$|over$|aside|beside|under$|up$|yaw|stand$|berth|post|middle|within|reach|(?:to|from|past|for)$|every|often|looks?$|makes|lays|asks|step$|hour$|pivot|cell|grid|tick|band|solid|collid|bob|swing|jolt|rows|columns|share|floor|peak|tilt|across|in$|arm$|hang|carried|held|foot|hips|eye|shown|fill/i;
const unit = /(?:Ms|Id|Hz|Db)$/;
const drawnFile = /(?:Drawn|Smokes?|Scattered|Lamps?|Grass|Look|Sky|Clouds?|Spray|Foam|Wake)\.cs$/, particles = /flame|smoke|puff|wisp|spark|spray|straw|gloom|tongue|emit/i;
const number = /^\s*(?:\[[^\]]*\]\s*)*(?:(?:public|private|internal|protected|static|readonly|const)\s+)*(?:float|Vector2|Vector3)\s+(\w[^;()=]*=(?!>)[^;]*);/;
const sum = /\b(?:Mathf\.(?:MoveTowards|MoveTowardsAngle|SmoothDamp|SmoothDampAngle)|Vector[23]\.(?:MoveTowards|SmoothDamp|RotateTowards)|Quaternion\.RotateTowards)\s*\(/;
const compared = /(?<![=<>\-])[<>]=?(?![<>=])(?!\s*0\s*(?:[)&|?]|$))/;
const turned = (value) => /(?<![\w.])\d*\.?\d+f?\b/.test(value) && !/^\s*-?[01](?:\.0*)?f?\s*$/.test(value) && !/new\s+\w+\[|NaN|Infinity|MaxValue|MinValue/.test(value);

const named = (code) => [...code.matchAll(/\b(partial\s+)?class\s+(\w+)\s*(?::\s*(\w+))?/g)].map((m) => ({ name: m[2], partial: !!m[1], unity: /^(?:MonoBehaviour|NetworkBehaviour)$/.test(m[3] ?? '') }));
export const splitComponents = (texts) => { const all = [...texts].filter((t) => /\bpartial\s+class\b/.test(t)).flatMap(named); return new Set(all.filter((c) => c.partial && c.unity).map((c) => c.name)); };
const component = (code, split) => named(code).some((c) => c.unity || c.partial && split.has(c.name));
export const watched = (path) => path.startsWith(scripts) && path.endsWith('.cs') && !leftOut.some((l) => l.pattern.test(path.slice(scripts.length)) || l.pattern.test(path));

function choices(row) {
  let n = 0;
  for (const m of row.matchAll(/\b(?:if|while)\s*\(/g)) {
    let deep = 0, i = m.index + m[0].length - 1;
    const from = i;
    for (; i < row.length; i++) { if (row[i] === '(') deep++; else if (row[i] === ')' && --deep === 0) break; }
    if (compared.test(row.slice(from, i).replace(/<[\w.,[\] ]+>(?=[\s(])/g, '').replace(/\.(?:Count|Length)\b\s*[<>]=?|\w+\s*[<>]=?\s*[\w.]+\.(?:Count|Length)\b/g, ''))) n++;
  }
  for (const m of row.matchAll(/([^=(,;?]*)\?(?![?.[])[^?:]+:/g)) if (compared.test(m[1].replace(/<[\w.,[\] ]+>(?=[\s(])/g, ''))) n++;
  return n;
}

function methods(code) {
  const rows = code.split('\n'), out = [];
  let depth = 0, open = null, owner = 1;
  rows.forEach((row, i) => {
    const before = !open && depth >= owner && row.includes('(') ? row.slice(0, row.indexOf('(')) : '', head = /[\w>\])?] +(\w+)$/.exec(before);
    if (head && !before.includes('=') && !/\b(?:return|new|if|while|for|foreach|switch|using|lock|else)\b/.test(before)) open = { name: head[1], from: i + 1, at: depth, began: false };
    for (const ch of row) {
      if (ch === '{') { depth++; if (open) open.began = true; }
      else if (ch === '}') { depth--; if (open?.began && depth === open.at) { out.push({ ...open, to: i + 1 }); open = null; } }
    }
    if (open && !open.began && /=>.*;\s*$|;\s*$/.test(row)) { out.push({ ...open, to: i + 1 }); open = null; }
  });
  return out;
}

function everyFrame(rows, all) {
  const names = new Map(all.map((m) => [m.name, m])), run = new Map(), todo = ['Update', 'LateUpdate', 'FixedUpdate'].filter((n) => names.has(n));
  while (todo.length) {
    const name = todo.pop();
    if (run.has(name)) continue;
    const m = names.get(name);
    run.set(name, m);
    for (const c of rows.slice(m.from, m.to).join('\n').matchAll(/(?<![\w.])(\w+)\s*\(/g)) if (names.has(c[1])) todo.push(c[1]);
  }
  return [...run.values()];
}

export function decidingFindings(files, split = new Set()) {
  const found = [];
  for (const { path, text, added, before = () => '' } of files) {
    if (!watched(path)) continue;
    if (!/Behaviour\b|\bpartial\s+class\b/.test(text)) continue;
    const { code } = scanned(text, true);
    if (!component(code, split)) continue;
    const rows = code.split('\n'), mine = (l) => added === 'all' || added.has(l);
    const all = methods(code), frames = everyFrame(rows, all), inside = (l) => all.some((m) => l > m.from && l <= m.to);
    const turns = [];
    let old = null;
    rows.forEach((row, i) => {
      if (!mine(i + 1)) return;
      const n = number.exec(row);
      if (n && !drawnFile.test(path) && !particles.test(row) && !/[({]/.test(row.slice(0, row.indexOf('=')))) for (const one of n[1].split(/,(?![^(]*\))/)) {
        const [name, value] = [one.slice(0, one.indexOf('=')).trim(), one.slice(one.indexOf('=') + 1)];
        if (/^\w+$/.test(name) && turned(value) && !drawing.test(name) && !unit.test(name) && !inside(i + 1) && !new RegExp(`\\b${name}\\s*=`).test(old ??= before())) turns.push({ name, line: i + 1 });
      }
      if (sum.test(row) && !drawing.test(row.slice(0, row.search(sum)))) found.push({ path, line: i + 1, kind: 'sum', said: `${sum.exec(row)[0].replace(/\s*\($/, '')} moves something by a rule of its own: hand it to the rule's Step and lay what comes back` });
    });
    if (turns.length > NumbersAtOnce) found.push({ path, line: turns[0].line, kind: 'numbers', said: `${turns.map((t) => t.name).join(', ')} are numbers a designer would turn: they belong in the rule, where the page shows what they do` });
    let branches = 0, first = 0;
    for (const m of frames) for (let l = m.from; l <= m.to; l++) if (mine(l)) { const k = choices(rows[l - 1]); if (k && !first) first = l; branches += k; }
    if (branches > ChoicesAtOnce) found.push({ path, line: first, kind: 'choices', said: `${branches} new choices by a number in what runs every frame (at most ${ChoicesAtOnce}): what is decided there belongs in the rule's Step` });
  }
  return found;
}

export function weighed(files) {
  const split = splitComponents(files.map(([, t]) => t)), by = new Map();
  for (const [path, text] of files) {
    if (!watched(path) || !/Behaviour\b|\bpartial\s+class\b/.test(text)) continue;
    const { code } = scanned(text, true);
    if (!component(code, split)) continue;
    const part = named(code).find((c) => c.partial && split.has(c.name)), key = part?.name ?? path;
    if (!by.has(key)) by.set(key, { paths: [], code: '' });
    const it = by.get(key);
    if (named(code).some((c) => c.unity)) it.paths.unshift(path); else it.paths.push(path);
    it.code += code + '\n';
  }
  return [...by.values()].map(({ paths, code }) => {
    const rows = code.split('\n');
    let decides = 0;
    for (const row of rows) decides += choices(row) + (sum.test(row) ? 1 : 0);
    return { paths, lines: rows.length, decides };
  });
}

export const saidOf = (f) => `${f.path}:${f.line}: deciding: ${f.said} (node tools/make/new-rule.mjs lays one out)`;
