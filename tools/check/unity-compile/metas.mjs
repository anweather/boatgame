// The .meta files Unity needs beside every file and folder of Assets and of the packages in this repository: one that is missing, one that is left over, and one id used twice.
import { readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';

const unseen = (name) => name.startsWith('.') || name.endsWith('~') || name === 'cvs' || name.endsWith('.tmp');

export function metaFaults(folder, shown) {
  const faults = [], ids = new Map();
  const look = (at) => {
    const names = readdirSync(path.join(folder, at)).filter((n) => !unseen(n)), here = new Set(names);
    const entries = readdirSync(path.join(folder, at), { withFileTypes: true }).filter((e) => here.has(e.name));
    for (const e of entries) {
      const f = at ? `${at}/${e.name}` : e.name;
      if (e.isDirectory()) look(f);
      if (e.name.endsWith('.meta') && !e.isDirectory()) {
        const id = /^guid: ([0-9a-f]{32})\s*$/m.exec(readFileSync(path.join(folder, f), 'utf8'))?.[1];
        if (!here.has(e.name.slice(0, -5))) faults.push({ left: true, error: `${shown(f)}:1: a .meta whose file or folder is not there` });
        else if (!id) faults.push({ error: `${shown(f)}:1: no guid of 32 letters and digits, so Unity gives the file a new one` });
        else if (ids.has(id)) faults.push({ error: `${shown(f)}:2: the same guid as ${ids.get(id)}` });
        else ids.set(id, shown(f));
      } else if (!here.has(`${e.name}.meta`)) faults.push({ error: `${shown(f)}:1: no ${e.name}.meta beside it` });
    }
  };
  look('');
  return faults;
}
