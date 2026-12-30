// Runs a script or a test of the walking page over the real room in place of its stand-in: `node --import ./tools/web-game/room/over.mjs tools/walk-sail/pair.test.mjs` (or tools/walk-page/friends.test.mjs, tools/walk-sail/pair.mjs <folder>). A room server is started beside it, one party made in it, and whoever reads the stand-in's file gets the client of ../room/room.js with that party; how bad the line is (`window.standin`: lost, late, least, stopped) is done to the socket in the page.
import fs from 'node:fs';
import { syncBuiltinESMExports } from 'node:module';
import { Readable } from 'node:stream';
import { fileURLToPath } from 'node:url';
import { RoomServer } from '../server/room-server.mjs';

const at = (f) => fileURLToPath(new URL(f, import.meta.url)), place = at('../../walk-page/standin/room.js'), { readFileSync, createReadStream } = fs;

function badly() {
  const bad = (window.standin ??= {}), Real = WebSocket;
  window.WebSocket = class extends Real {
    set onmessage(h) {
      let due = 0;
      super.onmessage = h && ((e) => {
        const all = [JSON.parse(e.data)].flat(), words = all.filter((w) => w.t !== 'is' || !(bad.stopped || Math.random() < (bad.lost ?? 0))), data = JSON.stringify(words);
        if (!words.length) return;
        due = Math.max(due, performance.now() + ((bad.least ?? 0) + Math.random() * (bad.late ?? 0)) * 1000);
        setTimeout(() => h({ data }), due - performance.now());
      });
    }
  };
}

if (process.argv[1]?.endsWith('.mjs')) {
  const server = new RoomServer({ mayCome: () => true }), port = await server.opens(0), { code } = server.parties.makes(server.clock());
  server.http.unref();
  const text = () => `(${badly})();\nwindow.partyLine={party:'${code}',socket:'ws://127.0.0.1:${port}/room'};\n${readFileSync(at('room.js'), 'utf8')}`;
  fs.readFileSync = (f, ...a) => (f === place ? text() : readFileSync(f, ...a));
  fs.createReadStream = (f, ...a) => (f === place ? Readable.from([text()]) : createReadStream(f, ...a));
  syncBuiltinESMExports();
  server.looking.unref();
  server.counting.unref();
  process.on('exit', () => console.log(`over the real room: ${JSON.stringify({ ...server.parties.counts(), ...server.counted })}`));
}
