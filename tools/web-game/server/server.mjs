// Starts the web game's room server. Everything it is told comes from its surroundings: PORT (8090), HOST (127.0.0.1), ORIGINS (pages that may come, with commas; none: only pages of the very host that was asked), BEHIND_PROXY=1 (believe the address nginx passes in X-Real-IP). It writes counts to the log once a minute, no address and no name.
import { listed, RoomServer } from './room-server.mjs';

const { PORT = '8090', HOST = '127.0.0.1', ORIGINS = '', BEHIND_PROXY = '' } = process.env;
const says = (what) => console.log(JSON.stringify({ at: new Date().toISOString(), ...what }));
const server = new RoomServer({ mayCome: listed(ORIGINS.split(',').map((o) => o.trim()).filter(Boolean)), behindProxy: BEHIND_PROXY === '1', says });
await server.opens(Number(PORT), HOST);
says({ open: true });
for (const signal of ['SIGTERM', 'SIGINT']) process.once(signal, async () => {
  await server.closes();
  says({ open: false });
  process.exit(0);
});
