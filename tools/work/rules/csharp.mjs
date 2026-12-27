// C# text with its comments and the insides of its strings blanked to spaces, the lines kept where they were: what the lint and the module map read code from.
export function once(read) {
  const kept = new Map();
  return (text) => {
    let found = kept.get(text);
    if (found === undefined) kept.set(text, found = read(text));
    return found;
  };
}

export const blanked = once(blankedAfresh);

const plain = /[^/"'@$]+/y, plainInLine = /[^/"'@$()[\]{}:\n]+/y;

function blankedAfresh(text) {
  const out = [];
  const n = text.length;
  const keep = (ch) => out.push(ch === '\n' ? '\n' : ' ');
  let i = 0;
  while (i < n) {
    const c = text[i], d = text[i + 1];
    if (c === '/' && d === '/') { while (i < n && text[i] !== '\n') keep(text[i++]); }
    else if (c === '/' && d === '*') { const stop = text.indexOf('*/', i + 2); const to = stop < 0 ? n : stop + 2; while (i < to) keep(text[i++]); }
    else if (c === '"' || c === "'" || ((c === '@' || c === '$') && (d === '"' || ((d === '@' || d === '$') && text[i + 2] === '"')))) {
      let verbatim = false;
      while (text[i] !== '"' && text[i] !== "'") { if (text[i] === '@') verbatim = true; out.push(text[i++]); }
      const quote = text[i];
      out.push(quote); i++;
      while (i < n) {
        if (verbatim && text[i] === '"' && text[i + 1] === '"') { keep(' '); keep(' '); i += 2; }
        else if (!verbatim && text[i] === '\\') { keep(' '); keep(text[i + 1] ?? ' '); i += 2; }
        else if (text[i] === quote) { out.push(quote); i++; break; }
        else if (!verbatim && text[i] === '\n') break;
        else keep(text[i++]);
      }
    }
    else { plain.lastIndex = i; const run = plain.exec(text)?.[0] ?? c; out.push(run); i += run.length; }
  }
  return out.join('');
}

const scannedAs = { true: once((text) => scannedAfresh(text, true)), false: once((text) => scannedAfresh(text, false)) };

export const scanned = (text, csharp = true) => scannedAs[Boolean(csharp)](text);

function scannedAfresh(text, csharp) {
  const n = text.length;
  const out = [];
  const comments = new Set();
  let i = 0, line = 1;
  const take = () => { const ch = text[i++]; out.push(ch); if (ch === '\n') line++; };
  const hide = () => { const ch = text[i++]; out.push(ch === '\n' ? '\n' : ' '); if (ch === '\n') line++; };
  const runOf = (ch, at) => { let k = 0; while (text[at + k] === ch) k++; return k; };

  const comment = () => {
    const from = line;
    if (text[i + 1] === '/') while (i < n && text[i] !== '\n') hide();
    else {
      const stop = text.indexOf('*/', i + 2);
      const to = stop < 0 ? n : stop + 2;
      while (i < to) hide();
    }
    for (let l = from; l <= line; l++) comments.add(l);
  };

  const stringAt = () => {
    let j = i, dollars = 0, verbatim = false;
    if (csharp) while (text[j] === '$' || text[j] === '@') { if (text[j] === '$') dollars++; else verbatim = true; j++; }
    if (text[j] !== '"') return null;
    const quotes = csharp && runOf('"', j) >= 3 ? runOf('"', j) : 1;
    return { start: j, dollars, verbatim, quotes };
  };

  const charLiteral = () => {
    take();
    while (i < n && text[i] !== "'" && text[i] !== '\n') { if (text[i] === '\\') hide(); if (i < n) hide(); }
    if (text[i] === "'") take();
  };

  const string = (s) => {
    while (i < s.start) take();
    for (let q = 0; q < s.quotes; q++) take();
    const raw = s.quotes >= 3;
    const opens = s.dollars === 0 ? 0 : raw ? s.dollars : 1;
    while (i < n) {
      const c = text[i];
      if (raw && c === '"' && runOf('"', i) >= s.quotes) { for (let q = 0; q < s.quotes; q++) take(); return; }
      if (!raw && c === '"') {
        if (s.verbatim && text[i + 1] === '"') { hide(); hide(); continue; }
        take();
        return;
      }
      if (!raw && !s.verbatim && c === '\\') { hide(); if (i < n) hide(); continue; }
      if (!raw && !s.verbatim && c === '\n') return;
      if (opens && c === '{') {
        const k = runOf('{', i);
        if (!raw && k >= 2) { hide(); hide(); continue; }
        if (raw && k < opens) { for (let x = 0; x < k; x++) hide(); continue; }
        if (raw) for (let x = 0; x < k - opens; x++) hide();
        for (let x = 0; x < opens; x++) take();
        code(true);
        for (let x = 0; x < opens && text[i] === '}'; x++) take();
        continue;
      }
      if (opens && !raw && c === '}' && text[i + 1] === '}') { hide(); hide(); continue; }
      hide();
    }
  };

  const code = (inHole) => {
    let depth = 0;
    while (i < n) {
      plainInLine.lastIndex = i;
      const run = plainInLine.exec(text)?.[0];
      if (run) { out.push(run); i += run.length; continue; }
      const c = text[i], d = text[i + 1];
      if (inHole && depth === 0 && c === '}') return;
      if (inHole && depth === 0 && c === ':' && d !== ':' && text[i - 1] !== ':') {
        while (i < n && text[i] !== '}' && text[i] !== '"') hide();
        return;
      }
      if (c === '/' && (d === '/' || d === '*')) { comment(); continue; }
      const s = stringAt();
      if (s) { string(s); continue; }
      if (csharp && c === "'") { charLiteral(); continue; }
      if (c === '(' || c === '[' || c === '{') depth++;
      else if ((c === ')' || c === ']' || c === '}') && depth > 0) depth--;
      take();
    }
  };

  code(false);
  return { code: out.join(''), comments };
}
