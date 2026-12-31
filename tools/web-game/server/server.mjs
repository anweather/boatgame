// Starts the web game's room server. Everything it is told comes from its surroundings: PORT (8090), HOST (127.0.0.1), ORIGINS (pages that may come, with commas; none: only pages of the very host that was asked), BEHIND_PROXY=1 (believe the address nginx passes in X-Real-IP), HEARD (the folder where what players tell is kept; none: nothing is heard), HEARS=0 (nothing is heard, whatever HEARD says). The minds: ANTHROPIC_API_KEY (Claude's API answers; none: the rules alone), MINDS=0 (the rules alone, whatever else is said), MINDS_FOLDER (a folder answers: for trials), MINDS_MONTH, MINDS_DAY, MINDS_PARTY, MINDS_ADDRESS (dollars at most), MINDS_OWNER (the owner's secret, 16 signs or more, for GET /minds; none: nobody sees it). It writes counts to the log once a minute, no address and no name.
import { doorIn } from './doors.mjs';
import { Hears, secretIn } from './hears.mjs';
import { Minds } from './minds.mjs';
import { Purse } from './purse.mjs';
import { listed, RoomServer } from './room-server.mjs';

const { PORT = '8090', HOST = '127.0.0.1', ORIGINS = '', BEHIND_PROXY = '', HEARD = '', HEARS = '1', MINDS = '1', MINDS_OWNER = '' } = process.env;
const says = (what) => console.log(JSON.stringify({ at: new Date().toISOString(), ...what })), secret = await secretIn(HEARD);
const heard = HEARD && HEARS !== '0' ? new Hears(HEARD, { fails: () => server?.counts('diskFailed') }) : null;
const limits = Object.fromEntries(['month', 'day', 'party', 'address'].map((k) => [k, Number(process.env[`MINDS_${k.toUpperCase()}`] || NaN)]).filter(([, v]) => v >= 0)), purse = new Purse({ limits, folder: HEARD || null, fails: () => server?.counts('purseFailed') }), minds = new Minds({ door: MINDS === '0' ? null : await doorIn(), purse });
const server = new RoomServer({ mayCome: listed(ORIGINS.split(',').map((o) => o.trim()).filter(Boolean)), behindProxy: BEHIND_PROXY === '1', says, heard, secret, minds, owner: MINDS_OWNER });
await heard?.begins();
await purse.begins();
await server.opens(Number(PORT), HOST);
says({ open: true, hears: !!heard, minds: minds.on });
for (const signal of ['SIGTERM', 'SIGINT']) process.once(signal, async () => {
  await server.closes();
  await heard?.ends();
  await purse.ends();
  says({ open: false });
  process.exit(0);
});
