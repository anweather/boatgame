// Lets somebody play the mind by hand: the server is started with a folder for a mind (MINDS_FOLDER, or strangers.mjs --minds <folder>), and this shows the oldest question nobody has answered yet, word for word as a model would get it, or writes an answer; a question for the note of a talk that is over ({ "note": "They ..." }) comes the same way. Usage: node tools/web-game/minds/answers.mjs <folder> (waits up to nine minutes for a question; the part that never changes is shown whole once for each person, then left out) | node tools/web-game/minds/answers.mjs <folder> <n> '<the answer as JSON>'. A file <folder>/over ends it.
import { existsSync, readdirSync, readFileSync, renameSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [folder, n, text] = process.argv.slice(2), until = Date.now() + 540e3;
if (n) {
  const answer = JSON.parse(text), file = join(folder, `answer-${Number(n)}.json`);
  writeFileSync(`${file}.new`, JSON.stringify(answer));
  renameSync(`${file}.new`, file);
  console.log('answered');
} else {
  const open = () => readdirSync(folder).map((f) => /^ask-(\d+)\.json$/.exec(f)?.[1]).filter((k) => k && !existsSync(join(folder, `answer-${k}.json`))).sort((a, b) => a - b)[0];
  while (!open() && Date.now() < until && !existsSync(join(folder, 'over'))) await new Promise((r) => setTimeout(r, 150));
  const k = open();
  if (!k) console.log(existsSync(join(folder, 'over')) ? 'over' : 'nothing yet: ask again');
  else {
    const { stays, now } = JSON.parse(readFileSync(join(folder, `ask-${k}.json`), 'utf8')), who = stays.length < 2 ? 'a note' : stays[1].split('\n')[1].split(',')[0].split(' ')[0].toLowerCase(), known = join(folder, `known-${who}`), seen = existsSync(known);
    writeFileSync(known, '');
    console.log(`QUESTION ${k}\n\n${seen ? `(the rules, the places and ${who} as before)` : stays.join('\n\n')}\n\n${now}`);
  }
}
