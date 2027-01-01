// Imported by the server's tests: whatever a test opened is closed after it, also when it failed. A server left open keeps its file from ever ending, and a file that does not end never says which of its tests failed.
import { afterEach } from 'node:test';
import { RoomServer } from './room-server.mjs';

const open = new Set(), { opens } = RoomServer.prototype;

RoomServer.prototype.opens = function (...at) {
  open.add(this);
  return opens.apply(this, at);
};

afterEach(async () => {
  for (const server of open) await server.closes();
  open.clear();
});
