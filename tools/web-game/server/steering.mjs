// Which words the minds are given: those in the image (minds/steering/ and minds/people/), or, when the server is told of a folder (MINDS_WORDS), the ones that lie there, if they pass their check (minds/steering.js); if they are not there, are broken or do not pass, those of the image stay, and the owner sees why at /minds. The folder is looked at anew each minute, so a change of words alone needs no new image and no new pages. Nothing is ever written there.
import { existsSync, readFileSync, statSync } from 'node:fs';
import { join } from 'node:path';

export const Looks = 60e3, Most = 128e3;
const Words = ['rules.md', 'words.json'];

export class Steers {
  constructor({ own, sheets, folder = null, checks, clock = Date.now }) {
    Object.assign(this, { own, ownSheets: new Map(sheets), folder, checks, clock, at: -Infinity, print: null, why: null, from: 'the image' });
  }

  text(f) {
    const at = join(this.folder, f);
    if (statSync(at).size > Most) throw new Error(`${f} is too large`);
    return readFileSync(at, 'utf8');
  }

  files() {
    return [...Words, ...[...this.ownSheets.keys()].map((id) => `people/${id}.json`).filter((f) => existsSync(join(this.folder, f)))];
  }

  printed() {
    return this.files().map((f) => ((s) => `${f} ${s.size} ${s.mtimeMs}`)(statSync(join(this.folder, f)))).join();
  }

  reads() {
    const { steeringOf, wrongIn, wrongInSheet } = this.checks, given = { rules: this.text(Words[0]), words: JSON.parse(this.text(Words[1])) }, sheets = new Map(this.ownSheets), wrong = wrongIn(this.own, given);
    for (const f of this.files().slice(Words.length)) {
      const sheet = JSON.parse(this.text(f)), own = this.ownSheets.get(sheet?.key);
      if (!own || f !== `people/${own.key}.json`) throw new Error(`${f} is of nobody here`);
      wrong.push(...wrongInSheet(own, sheet));
      sheets.set(own.key, { ...own, ...sheet });
    }
    if (wrong.length) throw new Error(wrong.slice(0, 5).join('; '));
    return { steering: steeringOf(given), sheets };
  }

  looks(world) {
    if (!this.folder || this.clock() - this.at < Looks) return;
    this.at = this.clock();
    let found = null;
    try {
      const print = this.printed();
      if (print === this.print) return;
      this.print = print;
      found = this.reads();
      Object.assign(this, { why: null, from: 'the folder' });
    } catch (e) {
      if (!found) Object.assign(this, { why: e instanceof SyntaxError ? 'a file is no JSON' : e.code === 'ENOENT' ? 'not there' : e.code ?? e.message, from: 'the image' });
      if (e.code) this.print = null;
    }
    Object.assign(world, found ?? { steering: this.checks.steeringOf(this.own), sheets: new Map(this.ownSheets) });
  }

  says(world) {
    return { version: world.steering.version, from: this.from, ...(this.why ? { 'the folder was left alone': this.why } : {}) };
  }
}
