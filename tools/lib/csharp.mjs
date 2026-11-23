// C# text with its comments and the insides of its strings blanked to spaces, the lines kept where they were: what the lint and the module map read code from.
export function blanked(text) {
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
    else out.push(text[i++]);
  }
  return out.join('');
}
