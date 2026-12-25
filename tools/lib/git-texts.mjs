// Many files of a commit or of the index read in one go: one `git cat-file --batch` for all of them, where a `git show` for each is a process for each. On Windows that is a twentieth of a second apiece, and the lint of a commit asks for some seven thousand: five minutes a commit, and three seconds so.
import { execFileSync } from 'node:child_process';

export function textsTold(told, specs) {
  const texts = new Map();
  let at = 0;
  for (const spec of specs) {
    const end = told.indexOf(10, at), size = /^\S+ blob (\d+)$/.exec(told.toString('utf8', at, end))?.[1];
    at = end + 1;
    if (size === undefined) continue;
    texts.set(spec, told.toString('utf8', at, at + Number(size)));
    at += Number(size) + 1;
  }
  return texts;
}

export function gitTexts(root, specs) {
  if (!specs.length) return new Map();
  return textsTold(execFileSync('git', ['-C', root, 'cat-file', '--batch'], { input: specs.join('\n') + '\n', maxBuffer: 2 ** 31 - 1 }), specs);
}

export function gitReader(root) {
  const read = new Map();
  const ahead = (specs) => {
    const asked = [...new Set(specs)].filter((s) => !read.has(s)), found = gitTexts(root, asked);
    for (const s of asked) read.set(s, found.get(s));
  };
  const text = (spec) => {
    ahead([spec]);
    if (read.get(spec) === undefined) throw new Error(`git has nothing at ${spec}`);
    return read.get(spec);
  };
  return { ahead, text };
}
