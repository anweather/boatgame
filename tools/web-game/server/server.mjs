// Starts the web game's room server. Everything it is told comes from its surroundings: PORT (8090), HOST (127.0.0.1), ORIGINS (pages that may come, with commas; none: only pages of the very host that was asked), BEHIND_PROXY=1 (believe the address nginx passes in X-Real-IP), HEARD (the folder where what players tell is kept; none: nothing is heard), HEARS=0 (nothing is heard, whatever HEARD says), WEB_GAME_COMMIT and WEB_GAME_DATE (which version this is, answered at /version). The minds: ANTHROPIC_API_KEY (Claude's API answers; none: the rules alone), MINDS=0 (the rules alone, whatever else is said), MINDS_FOLDER (a folder answers: for trials), MINDS_MONTH, MINDS_DAY, MINDS_HOUR, MINDS_PARTY, MINDS_ADDRESS, MINDS_COMMON (all common worlds together), MINDS_PERSON (one person in them) (dollars at most; what is no number is nothing at all), MINDS_OWNER (the owner's secret, 16 signs or more, for GET /minds; none: nobody sees it), MINDS_WORDS (a folder whose words are put to the minds in place of the image's, if they pass their check: steering.mjs; none: the image's). A key needs HEARD as well: what was spent is kept there, and with no such folder the rules answer. WORLDS (the folder where worlds are kept; if not said, `worlds` in HEARD, and with neither they last as long as this process; 0: none are kept). COMMON=0: there is no common world, and each who comes begins one of their own. It writes counts to the log once a minute, no address and no name, and of a fault its kind and its place, never its words.
import { doorIn } from './doors.mjs';
import { Hears, secretIn } from './hears.mjs';
import { Minds, remembers } from './minds.mjs';
import { limitsIn, Purse } from './purse.mjs';
import { join } from 'node:path';
import { Commons } from './commons.mjs';
import { Limits } from './limits.mjs';
import { listed, RoomServer } from './room-server.mjs';
import { Worlds } from './worlds.mjs';

const { PORT = '8090', HOST = '127.0.0.1', ORIGINS = '', BEHIND_PROXY = '', HEARD = '', HEARS = '1', WEB_GAME_COMMIT = '', WEB_GAME_DATE = '', MINDS = '1', COMMON = '1', MINDS_OWNER = '', MINDS_WORDS = '', WORLDS = HEARD ? join(HEARD, 'worlds') : '' } = process.env;
const says = (what) => console.log(JSON.stringify({ at: new Date().toISOString(), ...what })), secret = await secretIn(HEARD);
for (const what of ['uncaughtException', 'unhandledRejection']) process.on(what, (e) => {
  says({ broke: /^\w{1,40}$/.test(e?.name) ? e.name : 'something', where: /([\w.-]+\.m?js:\d+)/.exec(String(e?.stack).split('\n').find((l) => /^\s+at /.test(l)))?.[1] ?? '' });
  process.exit(1);
});
const heard = HEARD && HEARS !== '0' ? new Hears(HEARD, { fails: () => server?.counts('diskFailed') }) : null;
const purse = new Purse({ limits: limitsIn(), folder: HEARD || null, fails: () => server?.counts('purseFailed') }), door = await doorIn(), minds = new Minds({ door: MINDS === '0' || !(purse.keeps || process.env.MINDS_FOLDER) ? null : door, purse, words: MINDS_WORDS || null });
const worlds = WORLDS && WORLDS !== '0' ? await new Worlds(WORLDS, { fails: () => server?.counts('worldFailed') }).begins() : null;
const commons = worlds?.on && COMMON !== '0' ? await new Commons(worlds, { seats: Limits.ofAll, fails: () => server?.counts('worldFailed') }).begins() : null;
const server = new RoomServer({ worlds, commons, remembers, mayCome: listed(ORIGINS.split(',').map((o) => o.trim()).filter(Boolean)), behindProxy: BEHIND_PROXY === '1', says, heard, secret, version: WEB_GAME_COMMIT ? { commit: WEB_GAME_COMMIT, date: WEB_GAME_DATE } : null, minds, owner: MINDS_OWNER });
await heard?.begins();
await purse.begins();
await server.opens(Number(PORT), HOST);
says({ open: true, hears: !!heard, minds: minds.on, worlds: worlds?.on ? worlds.all.size : false, ...(minds.on ? { month: purse.limits.month, day: purse.limits.day } : {}) });
for (const signal of ['SIGTERM', 'SIGINT']) process.once(signal, async () => {
  await server.closes();
  await worlds?.ends();
  await commons?.last;
  await heard?.ends();
  await purse.ends();
  says({ open: false });
  process.exit(0);
});
