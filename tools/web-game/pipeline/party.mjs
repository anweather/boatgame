// Two players with no picture: one asks the web game's server for a party, both come into it by its link, and each hears where the other is. For asking a server that stands whether friends can meet there, and for seeing them come back when it begins again. Used by stands.mjs and proof.mjs.
import { createRequire } from 'node:module';
import { randomBytes } from 'node:crypto';
import { join } from 'node:path';
import { hasWires, wait, web } from './lib.mjs';

hasWires();
const { WebSocket } = createRequire(join(web, 'server/package.json'))('ws'), Room = 'boat';

export class Player {
  constructor(at, party, name) {
    Object.assign(this, { at, party, name, key: randomBytes(16).toString('hex'), crew: randomBytes(16).toString('hex'), peer: null, sees: new Map(), came: 0, ended: null, shut: false });
    this.comes();
  }

  comes() {
    const line = (this.line = new WebSocket(`${this.at.replace('http', 'ws')}/room`, { origin: this.at }));
    line.on('open', () => line.send(JSON.stringify({ t: 'hello', party: this.party, key: this.key, crew: this.crew, rooms: [] })));
    line.on('message', (data) => [JSON.parse(data)].flat().forEach((w) => this.hears(w)));
    line.on('error', () => {});
    line.on('close', (code) => {
      this.sees.clear();
      if (code >= 4000) this.ended = code;
      else if (!this.shut) setTimeout(() => this.comes(), 300);
    });
  }

  hears(word) {
    if (word.t === 'hi') {
      this.came++;
      this.peer = word.peer;
      this.line.send(JSON.stringify({ t: 'in', r: Room, s: { name: this.name } }));
    }
    if (word.t === 'all') for (const [peer, s] of Object.entries(word.all)) this.sees.set(peer, s.name);
    if (word.t === 'is') this.sees.set(word.p, word.s.name);
    if (word.t === 'left') this.sees.delete(word.p);
  }

  keeps(gone) {
    this.line.send(JSON.stringify({ t: 'keep', name: this.name, own: { place: 'home-village', on: 0, spot: [1320, 1, 871, 0], raft: 0 }, all: { gone } }));
  }

  leaves() {
    this.shut = true;
    this.line.close(1000);
  }
}

export async function met(players, long = 15000) {
  const until = Date.now() + long;
  while (!players.every((a) => players.every((b) => a === b || a.sees.get(b.peer) === b.name))) {
    if (Date.now() > until || players.some((p) => p.ended)) return false;
    await wait(50);
  }
  return true;
}

export async function party(at) {
  const answer = await fetch(`${at}/party`, { method: 'POST', headers: { origin: at } });
  if (answer.status !== 201) throw new Error(`no party was made: ${answer.status}`);
  const { party: code } = await answer.json();
  return ['Ann', 'Ben'].map((n) => new Player(at, code, n));
}
