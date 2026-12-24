// The plain files that run in the browser (tools/crossing/): every file core/World compiles is on one of three lists: it crosses, it cannot (with its reason beside it), or it was there before the lists and has not been tried again. A new plain file is on one of the first two.
export const CrossesFile = 'tools/crossing/crosses.txt', CannotFile = 'tools/crossing/cannot.txt', NotYetFile = 'tools/crossing/not-yet.txt';
const scripts = 'unity/Assets/Boat/Scripts/';

const rowsOf = (text) => text.split(/\r?\n/).map((l) => l.trim()).filter((l) => l && !l.startsWith('#')).map((l) => { const [file, ...why] = l.split(/\s+/); return { file, why: why.join(' ') }; });
export const namesIn = (text) => new Set(rowsOf(text).map((r) => r.file));
export const listText = (was, files) => [...was.split('\n').filter((l) => l.startsWith('#')), ...[...new Set(files)].sort((a, b) => (a < b ? -1 : 1)), ''].join('\n');

export function crossingFindings(plain, { crosses, cannot, notYet }) {
  const errors = [], notes = [], on = namesIn(crosses), wait = namesIn(notYet), never = rowsOf(cannot), names = new Set([...plain].map((p) => p.slice(scripts.length)));
  for (const r of never) if (!r.why) errors.push(`crossing: ${CannotFile}: ${r.file} has no reason beside it: say what of it a browser cannot do`);
  const no = new Set(never.map((r) => r.file));
  for (const f of names) {
    const lists = [on, no, wait].filter((l) => l.has(f)).length;
    if (!lists) errors.push(`crossing: ${scripts}${f} is a new plain file and on no list: node tools/crossing/crossing.mjs --add ${f} puts it on ${CrossesFile} if it runs in the browser, or says the line that stops it; write that line otherwise, or put the file in ${CannotFile} with the reason beside it`);
    if (lists > 1) errors.push(`crossing: ${f} is on more than one of the lists of tools/crossing/: leave it on one`);
  }
  for (const f of [...on, ...no, ...wait]) if (!names.has(f)) errors.push(`crossing: ${f} is on a list of tools/crossing/ and no plain file any more: take its line out, or put the new name in its place`);
  return { errors, notes, crosses: on.size, cannot: no.size, notYet: wait.size };
}
