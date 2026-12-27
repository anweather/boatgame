// The inside of the modules (#1699): module by module the files over 400 lines, the methods over 60 lines or four levels deep, the static fields that can change and the names nobody says twice, held against tools/work/inside-known.txt, whose numbers may only fall.
import { once, scanned } from './csharp.mjs';
import { boat, moduleOf } from './modules.mjs';

export const KnownFile = 'tools/work/inside-known.txt';
export const LongFile = 400;
export const LongMethod = 60;
export const DeepMethod = 4;
export const held = ['files', 'methods', 'statics', 'unnamed'];
export const columns = [...held, 'unused'];
export const said = {
  files: `files over ${LongFile} lines`,
  methods: `methods over ${LongMethod} lines or ${DeepMethod} levels deep`,
  statics: 'statics that can change',
  unnamed: 'names said nowhere else',
  unused: 'things the compiler finds nobody uses',
};

export const isInside = (path) => path.startsWith(boat + 'Scripts/') && path.endsWith('.cs') && !/\/(Tests|Editor)\//.test(path);

const typeHead = /\b(?:class|struct|interface|enum|record)\s+([A-Za-z_]\w*)/;
const controls = /\b(?:for|foreach|while|if|switch|try|catch|finally|using|lock|do|fixed)\b/g;
const levelsIn = (head) => (head.replace(/\belse\s+if\b/g, 'if').replace(/\busing\s+var\b/g, '').match(controls) ?? []).length;

function withoutAttributes(head) {
  let out = head.trimStart();
  while (out.startsWith('[')) {
    let depth = 0, i = 0;
    for (; i < out.length; i++) {
      if (out[i] === '[') depth++;
      else if (out[i] === ']' && --depth === 0) break;
    }
    out = out.slice(i + 1).trimStart();
  }
  return out;
}

const notNames = new Set('public private protected internal static readonly const new override virtual abstract sealed async unsafe extern partial volatile ref event implicit explicit where'.split(' '));

function nameOf(head) {
  if (/\boperator\b/.test(head)) return { name: 'operator', method: true };
  for (const m of head.matchAll(/([A-Za-z_]\w*)\s*(?:<[^()=]*>)?\s*\(/g)) if (!notNames.has(m[1])) return { name: m[1], method: true };
  const p = /([A-Za-z_]\w*)\s*(?:\[[^\]]*\]\s*)?$/.exec(head);
  return { name: p ? p[1] : '', method: false };
}

function fieldNames(statement) {
  const parts = [];
  let round = 0, angle = 0, start = 0, value = false;
  for (let i = 0; i < statement.length; i++) {
    const c = statement[i];
    if (/[([{]/.test(c)) round++;
    else if (/[)\]}]/.test(c)) round--;
    else if (c === '=' && round === 0) value = true;
    else if (!value && c === '<') angle++;
    else if (!value && c === '>') angle--;
    else if (c === ',' && round === 0 && angle === 0) { parts.push(statement.slice(start, i)); start = i + 1; value = false; }
  }
  parts.push(statement.slice(start));
  return parts.map((p) => /([A-Za-z_]\w*)\s*(?:=[\s\S]*)?;?\s*$/.exec(p.slice(0, (equalsAt(p) + 1 || p.length + 1) - 1).replace(/;\s*$/, ''))?.[1]).filter(Boolean);
}

function equalsAt(statement) {
  let round = 0;
  for (let i = 0; i < statement.length; i++) {
    const c = statement[i];
    if (c === '(' || c === '[') round++;
    else if (c === ')' || c === ']') round--;
    else if (c === '=' && round === 0 && !/[=!<>]/.test(statement[i - 1] ?? '') && statement[i + 1] !== '=') return i;
  }
  return -1;
}

export const membersOf = once(membersRead);

const handing = /\b(?:Action|Func|Predicate|event|I[A-Z]\w*)\b(?=\s*[<?\s])/;

const settled = /^[^;]*?=\s*!?\s*CommandLine\./;

export const isLong = (member) => member.method && (member.lines > LongMethod || member.deep >= DeepMethod);

function membersRead(text) {
  const code = scanned(text).code.replace(/^[ \t]*#.*$/gm, (s) => ' '.repeat(s.length));
  const lineStarts = [0];
  for (let i = 0; i < code.length; i++) if (code[i] === '\n') lineStarts.push(i + 1);
  const lineAt = (i) => { let lo = 0, hi = lineStarts.length - 1; while (lo < hi) { const mid = (lo + hi + 1) >> 1; if (lineStarts[mid] <= i) lo = mid; else hi = mid - 1; } return lo + 1; };
  const members = [], types = [];

  const skipBlock = (i) => { let depth = 0; for (; i < code.length; i++) { if (code[i] === '{') depth++; else if (code[i] === '}' && --depth === 0) return i; } return code.length; };

  function deepest(from, to) {
    const stack = [{ level: 0, round: 0 }];
    let start = from, most = 0;
    for (let i = from; i < to; i++) {
      const c = code[i], top = stack[stack.length - 1];
      if (c === '(') top.round++;
      else if (c === ')') top.round--;
      else if (c === '{') {
        const head = code.slice(start, i), level = top.level + levelsIn(head) + (/=>\s*$/.test(head) && levelsIn(head) === 0 && stack.length > 1 ? 1 : 0);
        most = Math.max(most, level);
        stack.push({ level, round: 0 });
        start = i + 1;
      } else if (c === '}') { if (stack.length > 1) stack.pop(); start = i + 1; }
      else if (c === ';' && top.round <= 0) { most = Math.max(most, top.level + levelsIn(code.slice(start, i))); start = i + 1; }
    }
    return most;
  }

  function memberEnd(i) {
    let round = 0, arrow = false, equals = false;
    for (; i < code.length; i++) {
      const c = code[i];
      if (c === '(' || c === '[') round++;
      else if (c === ')' || c === ']') round--;
      else if (c === '=' && round === 0) { if (code[i + 1] === '>') arrow = true; else equals = true; }
      else if (c === ';' && round === 0) return { end: i, body: -1 };
      else if (c === '}' && round === 0) return { end: i - 1, body: -1, closes: true };
      else if (c === '{') {
        const close = skipBlock(i);
        if (round > 0 || arrow || equals) { i = close; continue; }
        return { end: close, body: i };
      }
    }
    return { end: code.length, body: -1 };
  }

  function readType(i, to, type) {
    while (i < to) {
      while (i < to && /[\s;}]/.test(code[i])) i++;
      if (i >= to) return;
      const { end, body } = memberEnd(i);
      const whole = code.slice(i, end + 1), headText = body >= 0 ? code.slice(i, body) : whole;
      const skipped = headText.length - withoutAttributes(headText).length, at = i + skipped, head = withoutAttributes(headText);
      const beforeParens = head.split(/[(=]/)[0], isType = typeHead.exec(beforeParens);
      if (/^\s*namespace\b/.test(head)) { if (body >= 0) readType(body + 1, end, type); }
      else if (isType) {
        types.push({ name: isType[1], line: lineAt(at), type });
        if (body >= 0 && !/\benum\b/.test(beforeParens)) readType(body + 1, end, isType[1]);
      } else if (type !== null) {
        const eq = equalsAt(head), left = (eq >= 0 ? head.slice(0, eq) : head).replace(/;\s*$/, '').trimEnd();
        const { name, method } = nameOf(left), arrow = eq >= 0 && head[eq + 1] === '>';
        const line = lineAt(at), last = lineAt(end), changes = /\bstatic\b/.test(left) && !/\b(?:readonly|const)\b/.test(left);
        const bodyText = body >= 0 ? code.slice(body, end + 1) : '';
        const field = body < 0 && !method && !arrow;
        const state = field || (!method && body >= 0 && /(?:^|[{;\s])(?:set|add)\s*;/.test(bodyText));
        const asked = skipped > headText.length - headText.trimStart().length || /\boverride\b/.test(left);
        for (const n of field ? fieldNames(head) : [name]) members.push({ type, name: n, line, last, lines: last - line + 1, method: !field, deep: field ? 0 : deepest(body >= 0 ? body + 1 : at + Math.max(eq, 0), end), changes: changes && state, open: changes && state && /\b(?:public|internal)\b/.test(left) && !/\b(?:private|protected)\s+set\b/.test(bodyText) && !handing.test(left) && !settled.test(field ? head : code.slice(end + 1, end + 60)), asked });
        if (body >= 0 && !method) { const tail = /^\s*=/.exec(code.slice(end + 1)); if (tail) { i = memberEnd(end + 1).end + 1; continue; } }
      }
      i = end + 1;
    }
  }
  readType(0, code.length, null);
  return { members, types, code };
}

const calledByUnity = new Set('Awake Start Update LateUpdate FixedUpdate OnEnable OnDisable OnDestroy OnGUI OnValidate Reset OnApplicationQuit OnApplicationFocus OnApplicationPause OnPreRender OnPostRender OnPreCull OnRenderObject OnRenderImage OnWillRenderObject OnBecameVisible OnBecameInvisible OnDrawGizmos OnDrawGizmosSelected OnCollisionEnter OnCollisionStay OnCollisionExit OnTriggerEnter OnTriggerStay OnTriggerExit OnControllerColliderHit OnAudioFilterRead OnAnimatorIK OnAnimatorMove OnTransformParentChanged OnTransformChildrenChanged operator'.split(' '));

export function wordsSaid(files) {
  const times = new Map();
  for (const [, text] of files) for (const m of text.matchAll(/[A-Za-z_]\w*/g)) times.set(m[0], (times.get(m[0]) ?? 0) + 1);
  return times;
}

export function spokenOf(files) {
  const spoken = new Set(), saidByTests = new Set(), guids = new Set();
  for (const [path, text] of files) {
    if (path.startsWith('unity/') || path.startsWith('packages/')) {
      if (path.endsWith('.cs')) { if (isInside(path)) for (const m of text.matchAll(/"([A-Z]\w*)"/g)) spoken.add(m[1]); }
      else if (/\.(unity|prefab|asset|mat)$/.test(path)) {
        for (const m of text.matchAll(/guid: (\w{32})/g)) guids.add(m[1]);
        for (const m of text.matchAll(/^\s*(?:- )?([A-Za-z_]\w*):|m_MethodName: (\w+)/gm)) spoken.add(m[1] ?? m[2]);
      }
    } else if (/^(core|world)\//.test(path) && path.endsWith('.cs')) {
      const into = /^core\/(Tests|Experiments)/.test(path) ? saidByTests : spoken;
      for (const m of scanned(text).code.matchAll(/[A-Za-z_]\w*/g)) into.add(m[0]);
    } else if (path.startsWith('tools/')) {
      if (path.endsWith('.cs')) for (const m of scanned(text).code.matchAll(/[A-Za-z_]\w*/g)) spoken.add(m[0]);
      else for (const m of text.matchAll(/(?<=[.'"`])[A-Za-z_]\w*|\b[A-Z]\w*(?=\.)/g)) spoken.add(m[0]);
    }
  }
  return { said: spoken, saidByTests, guids };
}

export function insideOf(files, map, only = null, unnamed = true) {
  const found = [], lines = new Map();
  const times = unnamed ? wordsSaid(files) : new Map();
  for (const [path, text] of files) {
    if (!isInside(path) || (only && !only.has(path))) continue;
    const module = moduleOf(path, map);
    if (!module) continue;
    const count = text.split('\n').length - (text.endsWith('\n') ? 1 : 0);
    const add = (kind, name, line, size, what) => found.push({ module, path, kind, name, line, size, what });
    lines.set(module, (lines.get(module) ?? 0) + count);
    if (count > LongFile) add('files', '', 1, count, `${count} lines`);
    const { members } = membersOf(text);
    for (const m of members) {
      const name = `${m.type}.${m.name}`;
      if (isLong(m)) add('methods', name, m.line, m.lines, `${m.lines} lines, ${m.deep} deep`);
      if (m.changes) add('statics', name, m.line, 1, 'a static that can change');
      if (m.name && !m.asked && times.get(m.name) === 1 && !calledByUnity.has(m.name)) add('unnamed', name, m.line, m.lines, 'its name is said nowhere else');
    }
  }
  return { found, lines };
}

export function countsOf(found, modules) {
  const counts = new Map(modules.map((m) => [m, Object.fromEntries(columns.map((c) => [c, 0]))]));
  for (const f of found) counts.get(f.module)[f.kind]++;
  return counts;
}

export function readKnown(text) {
  const known = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [module, ...numbers] = l.split(/\s+/);
    if (numbers.length !== columns.length || numbers.some((n) => !/^\d+$/.test(n))) throw new Error(`${KnownFile}: a line is a module and its ${columns.length} numbers: ${l}`);
    known.set(module, Object.fromEntries(columns.map((c, i) => [c, Number(numbers[i])])));
  }
  return known;
}

export function knownText(counts) {
  const wide = Math.max(...[...counts.keys()].map((m) => m.length)) + 1;
  const row = (name, numbers) => name.padEnd(wide) + numbers.map((n) => String(n).padStart(8)).join('');
  return `# The inside of the modules (#1699, tools/work/rules/inside.mjs), tests and Editor code left out, a line a module:
#   files    ${said.files}
#   methods  ${said.methods}
#   statics  ${said.statics}
#   unnamed  ${said.unnamed}: not in the code, the scenes or the tools
#   unused   ${said.unused} (node tools/work/inside.mjs --check holds it: the lint has no compiler)
# A number may only fall: the lint fails a module over its line. node tools/work/inside.mjs --write lowers them, and never raises
# one; the curator raises one by hand when a branch cut before this rule is merged.
#${row('', columns).slice(1)}
${[...counts].map(([m, c]) => row(m, columns.map((k) => c[k]))).join('\n')}
`;
}

export function insideFindings(counts, known, kinds = held) {
  const errors = [], fewer = [];
  for (const [module, now] of counts) {
    const was = known.get(module);
    for (const k of kinds) {
      if (!was) { if (now[k]) errors.push(`inside: ${module} has ${now[k]} ${said[k]} and no line in ${KnownFile}`); continue; }
      if (now[k] > was[k]) errors.push(`inside: ${module} has ${now[k]} ${said[k]}, over the ${was[k]} ${KnownFile} holds (#1699): split it, hand it on or take it out (node tools/work/inside.mjs ${module} says which)`);
      else if (now[k] < was[k]) fewer.push(`${module} ${k} ${now[k]}, ${was[k]} held`);
    }
  }
  return { errors, fewer };
}

export function newIn(found, before) {
  const key = (f) => `${f.path} ${f.kind} ${f.name}`, old = new Set(before.map(key));
  return found.filter((f) => !old.has(key(f)));
}
