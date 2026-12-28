#!/usr/bin/env node
// Two copies of the build on this machine, one hosting and one joining it, for some seconds: do they agree? (node tools/make/build.mjs first.) With --three a second joiner joins too (three players). Modes: dock (three players: the rafts moored at the village dock), pull, warp, build, edge, save, tie, breeze, gust, washup, flax, sail, glass, jump, torch, prints, castles, shelf, coconuts (#1559: the joiner takes a nut from under a palm, the host sees it gone from the ground and in their hand, then let go), rest, hands, ashore, sandhands, hurry, spar, lash, land, leave, haul, canoe, ship, shiprow, shipwheel (B359, B371: a guest sails the ship from her wheel, the host sets the stroke at her oar place), boats, skips, version, washupfar, own, moored, fly, citysail (C68: both on seed 13 with generated islands, the host jumps the crew five minutes off Mawas), citytwo (C77: the host alone started with generated islands and the sail-in to Mawas, the joiner taking both from the host; at the city each pushes ten doors by hand), cityaway (C80: citytwo, then the host carried 6 km off until its city is let go while the joiner pushes ten more doors, and back), meteor (D41, 150 s: the raft, the charm shelf, each seeing the other's gather (X28), then two onto the ship that tear her; both copies must log the same rings and the same patches), rogue (X23: the joiner casts a rogue wave, the host drops a meteor into it; both copies must log the same heights), lightning (X24: on the ship, the joiner's bolt takes her main mast, the host's her soaked fore mast, the joiner's the open water; both copies must log the same bolts and the same patches), iceberg (X25: the joiner casts a berg off the ship, the host drifts it by its wind; both copies must log the same berg and the same place every half minute of its drift), ice (W07, 70 s: the joiner's meteor bites the ice wall, the host's shatters a berg; both copies must hold the same broken ice), icenear (#1380, 260 s: the host runs the joiner's raft from 800 m and 1.8 km off and pushes her onto a floe and the ice wall; she must strike both on the host's machine), icelate (W27, 120 s: the host bites the wall and shatters a berg alone, the joiner joins a minute later and must hold both, sent with the join), standins (F48: the host's ship under sail seen by each from 400 m, 1.5 and 4 km, NET STANDINS lines and pictures), meet (B229, 180 s: the joiner runs the raft 3.2 km off, an hour passes, the host flies in until the two domains meet and out until they part; no frame may move her past her going by more than 5 cm (or 1.5 times the copy's own shake), nobody off her deck, the sea under her not jumping), farleave (#1384, 120 s: the joiner, running the raft 3.2 km from the host, quits; the host must keep her, in its world and its save), hours (W21, 70 s: the joiner flies 30 km east; each must keep home's hour with the other and see its own hour where it is, three hours apart), knockashore (#1356, 110 s: the joiner knocked down on the beach by the village's dock must be helped up by the host's hand within 8 s, then come to alone), joining (#1385, 90 s: the joiner starts 45 s before the host and strikes the gong while still joining; it must play as alone, the strike working on its own machine, never sent through a shared world not yet spawned, and join after), valley (I26c: both fly to the valley isle's landing and the host lights its meadow; the host's cell hash must change as it burns, the joiner must have no world), mastlightning (B511, 240 s: the ship laid 600 m off a great storm's heart with her sails set, the chance book's own bags hurrying lightning's odds; both copies must glow and be struck on the same mast within 2 s, and nothing glow out of the storm), chafe (B512, 150 s: the raft on a beam reach in a fresh breeze, her sheet hauled hard and laid worn; both copies must see it fray, part and flog, and the joiner's empty hand knot it on the host so the sail sets again on both); "online" meets through Relay and tries the voices.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { freshFolder, here, startGame, stopGames, toolSaves, oldGame, playing, gamePlayed } from '../lib/machine.mjs';
import * as reports from '../lib/reports.mjs';
import { take } from '../lib/lock.mjs';
import { secondsFor, staysFor, tooShort } from '../lib/netlengths.mjs';

const usage = `node tools/make/net.mjs <folder> [seconds, at least 50; default 60, or what the mode needs] [local|online] [dock|menuhost|handover|handback|meet|harpoonhand|strain|aground|agroundtwo|icenear|point|mastrace|chartleave|linelate|linebite|towown|citylate|cityawaylate|cityawayjoiner|pull|warp|build|edge|save|tie|breeze|gust|washup|flax|sail|glass|jump|torch|prints|trunks|castles|shelf|coconuts|rest|hands|ashore|sandhands|hurry|sleep|games|gamesleave|chart|fire|villagefire|city|citywalk|citydoors|spar|lash|land|leave|haul|canoe|ship|shiprow|shipwheel|boats|skips|version|washupfar|switches|own|moored|fly|hours|far|farswap|citysail|citytwo|cityaway|meteor|rogue|roguelate|lightning|iceberg|iceberglate|icebergram|ice|icelate|hatchlate|harpoon|strike|crewsave|crewload|quaytie|hold|standins|valley|farleave|knock|knockashore|joining|mastlightning|chafe|chafefar|reef] [--three]
The joiner takes the tiller and puts it hard over. Printed: how far apart the two have the raft at the same
moment of the shared clock, whether each sees both players, the host's rudder and each one's blade as drawn.
The reports, the logs and a few pictures from each are left in the folder. The save folder and the build's
settings are copied aside first and put back after. --three: a second joiner too (client2.txt, client2.log,
client2film), set beside the host as the first is. --raft-log: each copy also writes the raft's place at every network
tick (host-raft.txt, client-raft.txt; B386), and the most the two were apart as drawn is printed, and as she stood before each frame moved her (#1772). --game <switch>: a switch given to every copy of the game (again for each), e.g. --game -people; with
--game -all-new the copies play the game with everything new, as players have it, and not the game of before. The hands run stays past
its seconds until the last hold is let go. The first line printed says which game was played. --args: print the mode's switches for the host and the joiner as JSON and
start nothing. Any printed line saying FAIL fails the run (exit 1).
--host-build <folder>, --joiner-build <folder>: another build's folder for the host or the joiners, so that two different ones play together (#1791).`;

const three = process.argv.includes('--three');
const argsOnly = process.argv.includes('--args');
const raftLog = process.argv.includes('--raft-log');
const forgetAt = process.argv.indexOf('--forget');
const forget = forgetAt >= 0 ? process.argv[forgetAt + 1] : null;
const game = process.argv.filter((a, i, all) => all[i - 1] === '--game');
const builtFor = ['--host-build', '--joiner-build'];
const [hostGame, joinerGame] = builtFor.map((flag) => (process.argv.includes(flag) ? path.join(path.resolve(process.argv[process.argv.indexOf(flag) + 1]), path.relative(here.folder, here.game)) : here.game));
const [folder, secondsArg, howArg, mode] = process.argv.slice(2).filter((a, i, all) => a !== '--three' && a !== '--raft-log' && a !== '--args' && a !== '--forget' && all[i - 1] !== '--forget' && a !== '--game' && all[i - 1] !== '--game' && !builtFor.includes(a) && !builtFor.includes(all[i - 1]));
if (!folder || folder === '--help' || folder === '-h') { console.log(usage); process.exit(folder ? 0 : 1); }
const run = Number(secondsArg ?? secondsFor(mode));
const refusal = tooShort(mode, run);
if (refusal) { console.log(refusal); process.exit(1); }
const how = howArg ?? 'local';

function crewFolder(who, fresh) {
  if (mode !== (fresh ? 'crewsave' : 'crewload')) return '';
  const dir = path.join(toolSaves, `net-crew-${who}`);
  if (fresh) return freshFolder(dir);
  if (!existsSync(dir)) { console.log(`no ${dir}: run crewsave first`); process.exit(1); }
  return dir;
}

const CityHour = '19';
const turnedAway = 'the joiner is turned away', farApart = 'the joiner is 3 km off throughout';
const modes = {
  undefined: { joiner: ['-net-test-tiller'], hoster: [], aboard: true },
  pull: { joiner: ['-net-test-overboard'], hoster: ['-net-test-pull'], aboard: true },
  warp: { joiner: [], hoster: ['-net-test-warp'], aboard: false },
  build: { joiner: ['-net-test-build'], hoster: ['-net-test-build'], aboard: false },
  edge: { joiner: ['-net-test-edge'], hoster: [], aboard: true },
  save: { joiner: ['-net-test-still'], hoster: ['-net-test-save'], aboard: false },
  tie: { joiner: ['-net-test-tie'], hoster: ['-net-test-tie'], aboard: true },
  breeze: { joiner: ['-net-test-still'], hoster: ['-net-test-breeze'], aboard: false },
  gust: { joiner: ['-net-test-gust'], hoster: ['-net-test-gust'], aboard: false },
  strain: { joiner: ['-net-test-strain'], hoster: ['-net-test-strain'], aboard: true },
  mastlightning: { joiner: ['-net-test-mast-lightning'], hoster: ['-net-test-mast-lightning'], aboard: true },
  chafe: { joiner: ['-net-test-chafe'], hoster: ['-net-test-chafe'], aboard: true },
  chafefar: { joiner: ['-net-test-chafe', '-net-test-chafe-far'], hoster: ['-net-test-chafe', '-net-test-chafe-far'], aboard: true, apart: farApart },
  washup: { joiner: ['-net-test-washup'], hoster: ['-net-test-still', '-net-test-washup-host'], aboard: true },
  flax: { joiner: ['-net-test-flax'], hoster: ['-net-test-flax'], aboard: false },
  sail: { joiner: ['-net-test-sail'], hoster: ['-net-test-sail'], aboard: false },
  glass: { joiner: ['-net-test-still'], hoster: ['-net-test-glass', '-net-test-still'], aboard: false },
  jump: { joiner: ['-net-test-jump'], hoster: ['-net-test-jump', '-net-test-still'], aboard: true },
  torch: { joiner: ['-net-test-torch'], hoster: ['-net-test-torch', '-net-test-still'], aboard: true },
  prints: { joiner: ['-net-test-prints'], hoster: ['-net-test-prints', '-net-test-still'], aboard: false },
  trunks: { joiner: ['-net-test-trunks'], hoster: ['-net-test-trunks'], aboard: false },
  castles: { joiner: ['-net-test-castles'], hoster: ['-net-test-castles', '-net-test-still'], aboard: false },
  shelf: { joiner: ['-net-test-shelf'], hoster: ['-net-test-shelf'], aboard: true },
  coconuts: { joiner: ['-net-test-coconuts'], hoster: ['-net-test-coconuts'], aboard: true },
  menuhost: { joiner: ['-net-test-still'], hoster: ['-net-test-menu-host', '-net-test-still'], aboard: false },
  rest: { joiner: ['-net-test-rest'], hoster: ['-net-test-rest'], aboard: true },
  knock: { joiner: ['-net-test-knock'], hoster: ['-net-test-knock'], aboard: true },
  knockashore: { joiner: ['-net-test-knock', '-net-test-knock-ashore'], hoster: ['-net-test-knock', '-net-test-knock-ashore'], aboard: true },
  hands: { joiner: ['-net-test-hands'], hoster: ['-net-test-hands'], aboard: true, until: reports.handsRun.done },
  sandhands: { joiner: ['-net-test-sand-hands'], hoster: ['-net-test-sand-hands', '-net-test-still'], aboard: false },
  ashore: { joiner: ['-net-test-ashore-hands'], hoster: ['-net-test-ashore-hands'], aboard: false },
  hurry: { joiner: ['-net-test-hurry'], hoster: ['-net-test-hurry'], aboard: true },
  sleep: { joiner: ['-net-test-sleep'], hoster: ['-net-test-sleep'], aboard: true },
  games: { joiner: ['-net-test-games'], hoster: ['-net-test-games'], aboard: true },
  gamesleave: { joiner: ['-net-test-games', '-net-test-games-leave'], hoster: ['-net-test-games', '-net-test-games-leave'], aboard: true, apart: true },
  chart: { joiner: ['-net-test-chart'], hoster: ['-net-test-chart'], aboard: true },
  chartleave: { joiner: ['-net-test-chart', '-net-test-chart-leave'], hoster: ['-net-test-chart', '-net-test-chart-leave'], aboard: true, apart: true },
  fire: { joiner: ['-net-test-fire'], hoster: ['-net-test-fire'], aboard: true },
  villagefire: { joiner: ['-net-test-village-fire'], hoster: ['-net-test-village-fire'], aboard: false },
  city: { joiner: ['-city'], hoster: ['-city'], aboard: false },
  citywalk: { joiner: ['-city', '-city-walk-street'], hoster: ['-city', '-city-walk-street'], aboard: false },
  citydoors: { joiner: ['-city', '-city-doors-test'], hoster: ['-city', '-city-doors-test'], aboard: false },
  land: { joiner: ['-net-test-land'], hoster: ['-net-test-land'], aboard: true, apart: true },
  spar: { joiner: ['-net-test-spar'], hoster: ['-net-test-spar'], aboard: true },
  mastrace: { joiner: ['-net-test-mast'], hoster: ['-net-test-mast'], aboard: false },
  point: { joiner: ['-net-test-point'], hoster: ['-net-test-point'], aboard: true },
  aground: { joiner: ['-net-test-aground'], hoster: ['-net-test-aground'], aboard: true, apart: true },
  agroundtwo: { joiner: ['-net-test-aground', '-net-test-aground-aboard'], hoster: ['-net-test-aground', '-net-test-aground-aboard'], aboard: true },
  reef: { joiner: ['-net-test-reef'], hoster: ['-net-test-reef'], aboard: true, apart: true },
  icenear: { joiner: ['-net-test-ice-near'], hoster: ['-net-test-ice-near'], aboard: true, apart: 'the host hangs in the air off the raft and lays her by jumps' },
  lash: { joiner: ['-net-test-lash'], hoster: ['-net-test-lash'], aboard: true },
  leave: { joiner: ['-net-test-leave'], hoster: ['-net-test-leave'], aboard: true, apart: true, joinerSave: '{"version":17,"world":123.0,"when":"the joiners own game"}' },
  own: { joiner: ['-net-test-own'], hoster: ['-net-test-own'], aboard: true },
  moored: { joiner: ['-net-test-moored'], hoster: ['-net-test-moored'], aboard: true },
  dock: { joiner: ['-net-test-dock'], hoster: ['-net-test-dock'], aboard: true, until: reports.dockRun.over },
  haul: { joiner: ['-net-test-haul'], hoster: ['-net-test-haul'], aboard: true },
  towown: { joiner: ['-net-test-tow-own'], hoster: ['-net-test-tow-own'], aboard: true },
  canoe: { joiner: ['-net-test-canoe'], hoster: ['-net-test-canoe'], aboard: true },
  ship: { joiner: ['-net-test-ship'], hoster: ['-net-test-ship'], aboard: true },
  shiprow: { joiner: ['-net-test-ship-row'], hoster: ['-net-test-ship-row'], aboard: true },
  shipwheel: { joiner: ['-net-test-ship-wheel'], hoster: ['-net-test-ship-wheel'], aboard: true },
  boats: { joiner: ['-net-test-save-boats'], hoster: ['-net-test-save-boats'], aboard: false },
  skips: { joiner: ['-net-test-skips'], hoster: ['-net-test-skips'], aboard: false },
  citysail: { joiner: ['-made-islands', '-sail-in', 'bone:13'], hoster: ['-made-islands', '-sail-in', 'bone:13'], aboard: false },
  citytwo: { joiner: ['-start-hour', '15', '-city-hour', CityHour, '-city-doors-two'], hoster: ['-start-hour', '15', '-city-hour', CityHour, '-made-islands', '-sail-in', 'bone:13', '-city-doors-two'], aboard: false },
  citylate: { joiner: ['-city', '-net-test-city-late'], hoster: ['-city', '-net-test-city-late'], aboard: false, joinAfter: 120000 },
  cityawaylate: { joiner: ['-start-hour', '15', '-net-test-city-late', '-net-test-city-late-away'], hoster: ['-start-hour', '15', '-made-islands', '-sail-in', 'bone:13', '-net-test-city-late', '-net-test-city-late-away'], aboard: false, joinAfter: 300000 },
  cityawayjoiner: { joiner: ['-start-hour', '15', '-city-hour', CityHour, '-city-doors-two', '-city-doors-away', '-city-doors-away-joiner'], hoster: ['-start-hour', '15', '-city-hour', CityHour, '-made-islands', '-sail-in', 'bone:13', '-city-doors-two', '-city-doors-away', '-city-doors-away-joiner'], aboard: false, joinAfter: 90000 },
  cityaway: { joiner: ['-start-hour', '15', '-city-hour', CityHour, '-city-doors-two', '-city-doors-away'], hoster: ['-start-hour', '15', '-city-hour', CityHour, '-made-islands', '-sail-in', 'bone:13', '-city-doors-two', '-city-doors-away'], aboard: false },
  version: { joiner: ['-net-version', '0.0.0-older'], hoster: [], aboard: true, apart: turnedAway },
  world: { joiner: [], hoster: ['-people', '-island-plants'], aboard: true, apart: turnedAway },
  washupfar: { joiner: ['-net-test-washup', '-net-test-washup-far'], hoster: ['-net-test-still', '-net-test-washup-host'], aboard: true },
  fly: { joiner: ['-net-test-fly'], hoster: ['-net-test-fly'], aboard: true },
  hours: { joiner: ['-net-test-hours'], hoster: ['-net-test-hours'], aboard: true },
  far: { joiner: ['-net-test-far', '-frame-watch'], hoster: ['-net-test-far', '-frame-watch'], aboard: true },
  standins: { joiner: ['-net-test-standins'], hoster: ['-net-test-standins'], aboard: true },
  farswap: { joiner: ['-net-test-far', '-net-test-far-swap', '-frame-watch'], hoster: ['-net-test-far', '-net-test-far-swap', '-frame-watch'], aboard: true },
  farleave: { joiner: ['-net-test-far-leave'], hoster: ['-net-test-far-leave'], aboard: true, apart: true },
  handover: { joiner: ['-net-test-handover'], hoster: ['-net-test-handover'], aboard: true, apart: true },
  meet: { joiner: ['-net-test-meet'], hoster: ['-net-test-meet'], aboard: true, apart: true },
  handback: { joiner: ['-net-test-handback'], hoster: ['-net-test-handback'], aboard: true, apart: true },
  harpoonhand: { joiner: ['-net-test-harpoon-handover'], hoster: ['-net-test-harpoon-handover'], aboard: true, apart: true },
  switches: { joiner: ['-net-test-switches'], hoster: ['-net-test-switches'], aboard: true },
  meteor: { joiner: ['-net-test-meteor'], hoster: ['-net-test-meteor'], aboard: true },
  rogue: { joiner: ['-net-test-rogue'], hoster: ['-net-test-rogue'], aboard: true },
  roguelate: { joiner: ['-net-test-rogue', '-net-test-rogue-late'], hoster: ['-net-test-rogue', '-net-test-rogue-late'], aboard: true, joinAfter: 30000 },
  lightning: { joiner: ['-net-test-lightning'], hoster: ['-net-test-lightning'], aboard: true },
  valley: { joiner: ['-net-test-valley'], hoster: ['-net-test-valley'], aboard: false },
  iceberg: { joiner: ['-net-test-iceberg'], hoster: ['-net-test-iceberg'], aboard: true },
  linelate: { joiner: ['-net-test-line'], hoster: ['-net-test-line'], aboard: true, joinAfter: 40000 },
  linebite: { joiner: ['-net-test-line', '-net-test-line-bite'], hoster: ['-net-test-line', '-net-test-line-bite'], aboard: true },
  icebergram: { joiner: ['-net-test-iceberg', '-net-test-iceberg-ram'], hoster: ['-net-test-iceberg', '-net-test-iceberg-ram'], aboard: true },
  iceberglate: { joiner: ['-net-test-iceberg', '-net-test-iceberg-late'], hoster: ['-net-test-iceberg', '-net-test-iceberg-late'], aboard: true, joinAfter: 40000 },
  ice: { joiner: ['-net-test-ice'], hoster: ['-net-test-ice'], aboard: true },
  hatchlate: { joiner: ['-net-test-hatch'], hoster: ['-net-test-hatch'], aboard: true, joinAfter: 40000 },
  joining: { joiner: ['-net-test-joining'], hoster: [], aboard: true, hostAfter: 45000, apart: 'the joiner played alone for its first 45 s, its own clock and raft' },
  harpoon: { joiner: ['-net-test-harpoon'], hoster: ['-net-test-harpoon'], aboard: true },
  strike: { joiner: ['-net-test-strike'], hoster: ['-net-test-strike'], aboard: true },
  crewsave: { joiner: ['-net-test-crew', '-save-folder', crewFolder('joiner', true)], hoster: ['-net-test-crew', '-save-folder', crewFolder('host', true)], aboard: true },
  crewload: { joiner: ['-net-test-crew', '-net-test-crew-load', '-save-folder', crewFolder('joiner', false)], hoster: ['-net-test-crew', '-net-test-crew-load', '-save-folder', crewFolder('host', false)], aboard: true },
  quaytie: { joiner: ['-net-test-quaytie'], hoster: ['-net-test-quaytie'], aboard: true },
  hold: { joiner: ['-net-test-hold'], hoster: ['-net-test-hold'], aboard: true },
  icelate: { joiner: ['-net-test-ice', '-net-test-ice-late'], hoster: ['-net-test-ice', '-net-test-ice-late'], aboard: true, joinAfter: 60000 },
};
if (mode === 'undefined' || (mode !== undefined && !Object.hasOwn(modes, mode))) {
  console.log(`net.mjs: no mode "${mode}"; the modes: ${Object.keys(modes).filter((m) => m !== 'undefined').join(', ')} (none: the tiller test)`);
  process.exit(1);
}
const picked = modes[mode ?? 'undefined'];
if (forget && mode !== 'handback') { console.log('net.mjs: --forget <peg|leaks|sails|gun> is for the handback run only'); process.exit(1); }
const flags = forget ? { ...picked, hoster: [...picked.hoster, '-net-test-handback-forget', forget], joiner: [...picked.joiner, '-net-test-handback-forget', forget] } : picked;
if (argsOnly) { console.log(JSON.stringify({ hoster: flags.hoster, joiner: flags.joiner })); process.exit(0); }

const verdicts = { meet: (logs) => reports.meet(logs), menuhost: (logs) => reports.menuHost(logs), gamesleave: (logs) => reports.gamesLeave(logs), towown: (logs) => reports.towOwn(logs), farleave: (logs, texts) => reports.farLeave(logs), handover: (logs, texts) => reports.handover(logs), handback: (logs, texts) => reports.handback(logs), harpoonhand: (logs, texts) => reports.harpoonHand(logs), strain: (logs, texts) => reports.strain(logs), mastlightning: (logs, texts) => reports.mastLightning(logs), chafe: (logs, texts) => reports.chafe(logs), chafefar: (logs) => reports.chafeFar(logs), reef: (logs) => reports.reef(logs), far: (logs, texts) => reports.farStorm(logs, false), farswap: (logs, texts) => reports.farStorm(logs, true), warp: (logs, texts) => reports.warp(texts), build: (logs, texts) => reports.build(logs.host, logs.client), tie: (logs, texts) => reports.tie(logs, texts), save: (logs, texts) => reports.save(logs, texts), sleep: (logs, texts) => reports.sleep(logs), games: (logs) => [...reports.games(logs), ...reports.gamesPlayed(logs)], chart: (logs, texts) => reports.chart(logs), fire: (logs, texts) => reports.fire(logs), villagefire: (logs, texts) => reports.villageFire(logs), breeze: (logs, texts) => reports.breeze(logs, texts), gust: (logs, texts) => reports.gust(logs), washup: (logs, texts) => reports.washup(logs, texts), flax: (logs, texts) => reports.flax(logs), sail: (logs, texts) => reports.sail(logs), glass: (logs, texts) => reports.glass(logs, texts), jump: (logs, texts) => reports.jump(logs), torch: (logs, texts) => reports.torch(logs), prints: (logs, texts) => reports.prints(logs), trunks: (logs, texts) => reports.trunks(logs), castles: (logs, texts) => reports.castles(logs), shelf: (logs, texts) => reports.shelf(logs), coconuts: (logs) => reports.coconuts(logs), rest: (logs, texts) => reports.rest(logs), hands: (logs) => reports.hands(logs, reports.handsRun, gamePlayed(game)), knock: (logs, texts) => reports.knock(logs, false), knockashore: (logs, texts) => reports.knock(logs, true), icenear: (logs, texts) => reports.iceNear(logs), joining: (logs, texts) => reports.joining(logs), spar: (logs, texts) => reports.spar(logs), lash: (logs, texts) => reports.lash(logs), ashore: (logs, texts) => reports.hands(logs), sandhands: (logs, texts) => reports.sandHands(logs), hurry: (logs, texts) => reports.hurry(logs), own: (logs, texts) => reports.own(logs), moored: (logs, texts) => reports.own(logs), dock: (logs, texts) => reports.dock(logs), haul: (logs, texts) => reports.haul(logs), canoe: (logs, texts) => reports.canoe(logs), ship: (logs, texts) => reports.ship(logs), shiprow: (logs, texts) => reports.shipRow(logs), shipwheel: (logs, texts) => reports.shipWheel(logs), boats: (logs, texts) => reports.boats(logs), skips: (logs, texts) => reports.skips(logs), version: (logs, texts) => reports.version(logs, texts), world: (logs, texts) => reports.world(logs, texts), washupfar: (logs, texts) => reports.washup(logs, texts), switches: (logs, texts) => reports.switches(logs), fly: (logs, texts) => reports.fly(logs), hours: (logs, texts) => reports.hours(logs), edge: (logs, texts) => reports.edge(logs, texts), pull: (logs) => reports.pull(logs), city: (logs) => reports.city(logs), citysail: (logs) => reports.citySail(logs), land: (logs) => reports.land(logs), standins: (logs) => reports.standIns(logs) };
const judgedInline = ['undefined', 'meteor', 'valley', 'rogue', 'roguelate', 'lightning', 'iceberg', 'iceberglate', 'icebergram', 'hold', 'quaytie', 'aground', 'agroundtwo', 'point', 'mastrace', 'linelate', 'linebite', 'cityawaylate', 'chartleave', 'crewsave', 'crewload', 'strike', 'harpoon', 'hatchlate', 'icelate', 'ice', 'citydoors', 'citylate', 'cityawayjoiner', 'citytwo', 'cityaway', 'citywalk', 'leave'];
if (!Object.hasOwn(verdicts, mode ?? 'undefined') && !judgedInline.includes(mode ?? 'undefined')) {
  console.log(`net.mjs: FAIL, the mode "${mode}" has no verdict: give it one in verdicts (tools/lib/reports.mjs), or judge it below and name it in judgedInline`);
  process.exit(1);
}

const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const out = path.resolve(folder);
mkdirSync(out, { recursive: true });
for (const n of ['host.txt', 'client.txt', 'host.log', 'client.log', 'hostfilm', 'clientfilm', 'client2.txt', 'client2.log', 'client2film', 'host-raft.txt', 'client-raft.txt', 'client2-raft.txt']) rmSync(path.join(out, n), { recursive: true, force: true });
if (!existsSync(hostGame) || !existsSync(joinerGame)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }

const at = (n) => path.join(out, n);
const raftAt = (who) => (raftLog ? ['-net-raft-log', at(`${who}-raft.txt`)] : []);
const common = [...game, ...(flags.aboard ? ['-aboard'] : []), '-screen-width', '1280', '-screen-height', '720', '-screen-fullscreen', '0'];
const read = (n) => (existsSync(at(n)) ? readFileSync(at(n), 'utf8') : '');
const joinerSaves = flags.joinerSave ? freshFolder(path.join(toolSaves, 'net-joiner-own')) : null;
if (joinerSaves) writeFileSync(path.join(joinerSaves, 'save.json'), flags.joinerSave);
const joinerOwn = joinerSaves ? ['-save-folder', joinerSaves] : [];
console.log(`net.mjs: ${three ? 'three' : 'two'} copies of ${gamePlayed(game)}, ${run} s`);
await take('net.mjs');
const games = [];
let code = 0;
const say = (line) => { console.log(line); if (reports.failing(line)) code = 1; };
try {
  if (how === 'online') {
    writeFileSync(at('voice.wav'), reports.voiceWav());
    games.push(startGame(playing(oldGame, [...common, ...flags.hoster, '-host-online', '-net-voice-inject', at('voice.wav'), '-net-film', at('hostfilm'), ...raftAt('host'), '-net-report', at('host.txt'), '-logFile', at('host.log')]), { game: hostGame }));
    let join = '';
    for (let n = 0; n <= 60 && !join; n++) { await wait(1000); join = reports.joinCode(read('host.log')); }
    if (!join) {
      console.log('the host got no join code:');
      for (const l of reports.linesOf(read('host.log')).filter((l) => l.includes('NET ')).slice(0, 5)) console.log(l);
      throw Object.assign(new Error('no join code'), { quiet: true });
    }
    console.log(`join code ${join}`);
    games.push(startGame(playing(oldGame, [...common, '-join-code', join, ...flags.joiner, '-net-film', at('clientfilm'), ...raftAt('client'), '-net-report', at('client.txt'), '-logFile', at('client.log')]), { game: joinerGame }));
    if (three) { await wait(4000); games.push(startGame(playing(oldGame, [...common, '-join-code', join, ...flags.joiner, '-net-film', at('client2film'), ...raftAt('client2'), '-net-report', at('client2.txt'), '-logFile', at('client2.log')]), { game: joinerGame })); }
  } else {
    const startHost = () => games.push(startGame(playing(oldGame, [...common, ...flags.hoster, '-host-local', '-net-film', at('hostfilm'), ...raftAt('host'), '-net-report', at('host.txt'), '-logFile', at('host.log')]), { game: hostGame }));
    const startJoiner = () => games.push(startGame(playing(oldGame, [...common, '-join-address', '127.0.0.1', ...flags.joiner, ...joinerOwn, '-net-film', at('clientfilm'), ...raftAt('client'), '-net-report', at('client.txt'), '-logFile', at('client.log')]), { game: joinerGame }));
    if (flags.hostAfter) {
      startJoiner();
      await wait(flags.hostAfter);
      startHost();
    } else {
      startHost();
      await wait(flags.joinAfter ?? 6000);
      startJoiner();
    }
    if (three) { await wait(4000); games.push(startGame(playing(oldGame, [...common, '-join-address', '127.0.0.1', ...flags.joiner, '-net-film', at('client2film'), ...raftAt('client2'), '-net-report', at('client2.txt'), '-logFile', at('client2.log')]), { game: joinerGame })); }
  }
  await wait(run * 1000);
  if (flags.until) {
    const stayed = await staysFor(() => read('client.log').includes(flags.until) || games.some((g) => g.exitCode !== null || g.signalCode !== null));
    if (stayed) say(`net.mjs: ${stayed} s longer, for the joiner to finish`);
  }
  stopGames(games);
  await wait(1000);

  const texts = { host: read('host.txt'), client: read('client.txt'), ...(three ? { client2: read('client2.txt') } : {}) };
  const logs = { host: read('host.log'), client: read('client.log'), ...(three ? { client2: read('client2.log') } : {}) };
  const r = reports.compare(texts.host, texts.client);
  for (const l of r.lines) say(flags.apart ? `(${typeof flags.apart === 'string' ? flags.apart : 'the session is hurried and then ended'}: not judged) ${l}` : l);
  if (!r.ok && !flags.apart) code = 1;
  if (raftLog) say(reports.raftDrawn(read('host-raft.txt'), read('client-raft.txt')));
  if (flags.apart !== turnedAway && flags.apart !== farApart) for (const l of reports.pennant(texts.host, texts.client).lines) say(l);
  if (three) {
    const r2 = reports.compare(texts.host, texts.client2);
    for (const l of r2.lines) say(`the second joiner: ${l}`);
    for (const l of reports.pennant(texts.host, texts.client2).lines) say(`the second joiner: ${l}`);
    if (!r2.ok) code = 1;
    if (raftLog) say(`the second joiner: ${reports.raftDrawn(read('host-raft.txt'), read('client2-raft.txt'))}`);
  }
  {
    const more = verdicts[mode];
    if (more) for (const l of more(logs, texts)) say(l);
    if (mode === 'standins') for (const l of reports.linesOf(logs.host + logs.client).filter((l) => l.includes('NET STANDINS'))) say(l);
    if (mode === 'land' || mode === 'spar' || mode === 'lash') for (const l of reports.linesOf(logs.host + logs.client).filter((l) => l.includes(mode === 'land' ? 'NET LAND' : mode === 'lash' ? 'NET LASH' : 'NET SPAR') || l.includes('NET STEP') || l.includes('NET refused'))) say(l);
    if (mode === 'meteor') {
      const rings = (log) => reports.linesOf(log).filter((l) => l.includes('NET METEOR ring')).map((l) => l.slice(l.indexOf('NET METEOR ring')));
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET METEOR'))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET METEOR'))) say(`the joiner: ${l}`);
      const same = rings(logs.host).length === 6 && rings(logs.host).join('|') === rings(logs.client).join('|');
      say(`the meteors: ${same ? 'both copies show the same six strikes and rings' : `the copies DISAGREE on the strikes or their rings (host ${rings(logs.host).length}, joiner ${rings(logs.client).length})`}`);
      const steps = (log) => new Map(reports.linesOf(log).map((l) => /NET METEOR step=(\d+) \w+ hash=(\w+) burning=(\d+) broken=(\d+)/.exec(l)).filter(Boolean).map((m) => [m[1], `${m[2]} ${m[3]} ${m[4]}`]));
      const hs = steps(logs.host), js = steps(logs.client);
      const shared = [...hs.keys()].filter((k) => js.has(k));
      const agree = shared.filter((k) => hs.get(k) === js.get(k));
      const last = shared.length ? hs.get(shared[shared.length - 1]) : '';
      const torn = Number(last.split(' ')[2] || 0) > 0;
      say(`the ship's patches: ${agree.length} of ${shared.length} patch steps logged on both the same (hash, burning, broken at the last: ${last})${torn ? '' : '; NOTHING broken'}`);
      if (shared.length === 0 && run < 150) say(`the ship's part needs 150 s (this run was ${run} s): node tools/make/net.mjs <folder> 150 local meteor`);
      const charmed = (log) => reports.linesOf(log).some((l) => l.includes('NET METEOR CHARM') && l.includes('holds meteor')) && reports.linesOf(log).some((l) => l.includes('NET METEOR CHARM') && l.includes('cast 1 from the charm'));
      const both = charmed(logs.host) && charmed(logs.client);
      say(`the charms: ${both ? 'each player took a meteor charm off the home shelf and cast it' : 'a player did NOT take or cast a charm'}`);
      const sawGather = (log) => reports.linesOf(log).some((l) => /NET METEOR CHARM \w+ sees [1-9]\d* gather by the \w+ \(1 gathering now\)/.test(l));
      const gathers = sawGather(logs.host) && sawGather(logs.client);
      say(`the gathers: ${gathers ? 'each saw the other gather at her hand while she gathered (X28)' : 'a player did NOT see the other gather'}`);
      if (!same || !both || !gathers || shared.length === 0 || agree.length < shared.length || !torn) code = 1;
    }
    if (mode === 'valley') {
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET VALLEY') || l.includes('VALLEY CHEM'))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET VALLEY') || l.includes('VALLEY CHEM'))) say(`the joiner: ${l}`);
      const lit = reports.linesOf(logs.host).some((l) => l.includes('NET VALLEY the host lights'));
      const after = reports.linesOf(logs.host).filter((l) => l.includes('NET VALLEY the host lights') || l.includes('NET VALLEY clock=')).join('\n').split('NET VALLEY the host lights')[1] ?? '';
      const hashes = new Set([...after.matchAll(/host steps=\d+ hash=(\w+)/g)].map((m) => m[1]));
      const both = [...after.matchAll(/characters=(\d+)/g)].some((m) => Number(m[1]) >= 2);
      const counted = [...after.matchAll(/rng=(\d+) dice=(\d+)/g)].every((m) => m[1] === '1' && m[2] === '0');
      const none = reports.linesOf(logs.client).some((l) => l.includes('VALLEY CHEM a joiner: no world here')) && !reports.linesOf(logs.client).some((l) => l.includes('VALLEY CHEM made')) && !reports.linesOf(logs.client).some((l) => /NET VALLEY clock=\d+ joiner world=made/.test(l));
      say(`the host: ${lit ? `lit the meadow; its cell hash took ${hashes.size} values after${both ? ', both players its characters' : ', NOT both players its characters'}${counted ? ', the dice untouched' : ', the dice DRAWN'}` : 'did NOT light the meadow'}`);
      say(`the joiner: ${none ? 'no world, nothing made, stepped or drawn' : 'MADE a world'}`);
      if (!lit || hashes.size < 2 || !both || !counted || !none) code = 1;
    }
    if (mode === 'rogue') {
      const heights = (log) => reports.linesOf(log).filter((l) => l.includes('NET ROGUE wave') || l.includes('NET ROGUE sum')).map((l) => l.slice(l.indexOf('NET ROGUE')));
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET ROGUE') || l.includes('ROGUE '))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET ROGUE') || l.includes('ROGUE '))) say(`the joiner: ${l}`);
      const same = heights(logs.host).length === 4 && heights(logs.host).join('|') === heights(logs.client).join('|');
      say(`the rogue: ${same ? 'both copies raised the same wave and have the same heights where it meets the meteor\'s ring' : 'the copies DISAGREE on the rogue or its heights'}`);
      if (!same) code = 1;
    }
    if (mode === 'roguelate') {
      const waves = (log) => reports.linesOf(log).filter((l) => l.includes('NET ROGUE wave')).map((l) => l.slice(l.indexOf('NET ROGUE')));
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET ROGUE') || l.includes('ROGUE '))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET ROGUE') || l.includes('ROGUE ') || l.includes('NET waves'))) say(`the joiner: ${l}`);
      const h = waves(logs.host), j = waves(logs.client);
      const same = h.length === 1 && j.length === 1 && h[0] === j[0];
      say(`the rogue cast before the friend joined: ${same ? 'the joiner raised the same wave on joining' : `the joiner did NOT raise it (the host ${h.length} waves, the joiner ${j.length})`} (#1374)`);
      if (!same) code = 1;
    }
    if (mode === 'lightning') {
      const bolts = (log) => reports.linesOf(log).filter((l) => l.includes('NET LIGHTNING bolt')).map((l) => l.slice(l.indexOf('NET LIGHTNING bolt')));
      const steps = (log) => new Map(reports.linesOf(log).map((l) => /NET LIGHTNING step=(\d+) \w+ hash=(\w+) burning=(\d+) broken=(\d+)/.exec(l)).filter(Boolean).map((m) => [m[1], `${m[2]} ${m[3]} ${m[4]}`]));
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET LIGHTNING') && !l.includes('step=') || l.includes('LIGHTNING struck') || l.includes('LIGHTNING down'))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET LIGHTNING') && !l.includes('step=') || l.includes('LIGHTNING struck') || l.includes('LIGHTNING heard'))) say(`the joiner: ${l}`);
      const hb = bolts(logs.host), jb = bolts(logs.client);
      const same = hb.length === 3 && hb.join('|') === jb.join('|');
      const kinds = hb.map((l) => /struck (\w+) (-?\d+)/.exec(l)).filter(Boolean).map((m) => `${m[1]} ${m[2]}`).join(', ');
      say(`the bolts: ${same ? `both copies drew the same three (${kinds})` : `the copies DISAGREE on the bolts (host ${hb.length}, joiner ${jb.length})`}`);
      const meant = kinds === 'Mast 0, Mast 1, Water -1';
      say(`what they struck: ${meant ? 'her main mast, her soaked fore mast, the water' : `NOT as meant: ${kinds}`}`);
      const hs = steps(logs.host), js = steps(logs.client);
      const shared = [...hs.keys()].filter((k) => js.has(k));
      const agree = shared.filter((k) => hs.get(k) === js.get(k));
      const last = shared.length ? hs.get(shared[shared.length - 1]) : '';
      say(`the patches: ${agree.length} of ${shared.length} patch steps logged on both the same (hash, burning, broken at the last: ${last})`);
      if (!same || !meant || shared.length === 0 || agree.length < shared.length) code = 1;
    }
    if (mode === 'iceberg' || mode === 'iceberglate' || mode === 'icebergram') {
      const lines = (log) => reports.linesOf(log).filter((l) => l.includes('NET ICEBERG berg') || l.includes('NET ICEBERG at tick')).map((l) => l.slice(l.indexOf('NET ICEBERG')));
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET ICEBERG') || l.includes('ICEBERG raised') || l.includes('ICEBERG leg'))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET ICEBERG') || l.includes('ICEBERG raised') || l.includes('ICEBERG heard'))) say(`the joiner: ${l}`);
      const h = lines(logs.host), j = lines(logs.client);
      const places = h.filter((l) => l.includes('at tick'));
      const shared = places.filter((l) => j.includes(l));
      const berg = h.find((l) => l.includes('berg 1'));
      const same = !!berg && j.includes(berg) && places.length >= 1 && shared.length === places.length && j.filter((l) => l.includes('at tick')).length >= places.length;
      const moved = places.length >= 2 && places[0].replace(/.*: \(/, '') !== places[places.length - 1].replace(/.*: \(/, '');
      say(`the berg: ${same ? `both copies raised the same berg and have it in the same place at each of ${places.length} half minutes of its drift${moved ? ', drifting' : ', NOT drifting'}` : `the copies DISAGREE (host ${h.length} lines, joiner ${j.length}; ${shared.length} of ${places.length} places the same)`}`);
      if (!same) code = 1;
    }
    if (mode === 'icebergram') {
      const of = (log, text) => reports.linesOf(log).filter((l) => l.includes(text));
      for (const l of [...of(logs.host, 'NET ICEBERG the'), ...of(logs.client, 'NET ICEBERG the')]) say(l.slice(l.indexOf('NET ICEBERG')));
      for (const l of of(logs.host, 'ICEBERG struck by')) say(`the host: ${l.slice(l.indexOf('ICEBERG'))}`);
      const knocks = [of(logs.host, 'ICEBERG knock heard').length, of(logs.client, 'ICEBERG knock heard').length];
      const thrown = [of(logs.host, 'ICEBERG thrown down').length, of(logs.client, 'ICEBERG thrown down').length];
      const struck = of(logs.host, 'ICEBERG struck by');
      const joinerRan = of(logs.client, 'NET ICEBERG the joiner, alone aboard and running her: the ship struck the berg').length > 0;
      const holed = struck.slice(1).some((l) => Number((/([\d.]+) L\/s, \d+ patches broken/.exec(l) ?? [])[1] ?? 0) > 0);
      say(`the knock of the hull on the ice heard: the host ${knocks[0]}, the joiner ${knocks[1]} (#1388: each must hear the host's strike and the joiner's)`);
      say(`thrown down on deck by the host's strike: the host ${thrown[0]}, the joiner ${thrown[1]} (#1373: both)`);
      say(`the joiner's own run onto the berg: ${joinerRan ? 'struck' : 'NOT struck'}, the keeper's strikes logged ${struck.length}${holed ? ', one after the host\'s holing her' : ', none after the host\'s holing her'} (#1372)`);
      if (knocks[0] < 2 || knocks[1] < 2 || thrown[0] < 1 || thrown[1] < 1 || !joinerRan || !holed) code = 1;
    }
    if (mode === 'hold') {
      const rows = (log, who) => reports.linesOf(log).filter((l) => l.includes(`NET HOLD ${who} at`)).map((l) => ({ t: Number((l.match(/at ([\d.]+) s/) ?? [])[1]), holds: (l.match(/holding (.*?), the rudder/) ?? [])[1] ?? '', rudder: Number((l.match(/rudder (-?[\d.]+) deg/) ?? [])[1]) }));
      const h = rows(logs.host, 'host'), j = rows(logs.client, 'joiner');
      for (const l of [...reports.linesOf(logs.host), ...reports.linesOf(logs.client)].filter((l) => l.includes('NET HOLD the'))) say(l.replace(/.*NET HOLD /, ''));
      const set = h.find((r) => r.t >= 24 && r.holds.includes('tiller'));
      const joinerHeld = j.filter((r) => r.holds.includes('tiller') || r.holds.includes('steering'));
      const after = (rs) => rs.filter((r) => r.t >= 24);
      const spread = (rs) => rs.length ? Math.max(...rs.map((r) => Math.abs(r.rudder - (set ? set.rudder : 0)))) : NaN;
      const hostKept = after(h).filter((r) => r.t < 34).every((r) => r.holds.includes('tiller'));
      const late = (rs) => rs.filter((r) => r.t >= 38);
      const hornHost = late(h).length > 0 && late(h).every((r) => r.holds.includes('speaking horn'));
      const hornJoiner = late(j).some((r) => r.holds.includes('speaking horn'));
      const yielded = reports.linesOf(logs.client).some((l) => l.includes('NET HANDS let go of the speaking horn: player 0'));
      say(`the speaking horn grabbed by both at once: the host ${hornHost ? 'kept it' : 'did NOT keep it'}, the joiner ${hornJoiner ? 'STILL HELD IT' : yielded ? 'let go (player 0 holds it)' : 'never held it'}`);
      const good = !!set && Math.abs(set.rudder) > 5 && joinerHeld.length === 0 && spread(after(h)) <= 2 && spread(after(j)) <= 3 && hornHost && !hornJoiner && yielded;
      say(`one tiller, one hand: the host put it over to ${set ? set.rudder.toFixed(1) : '?'} degrees; the joiner ${joinerHeld.length ? `HELD IT TOO at ${joinerHeld.length} of its half seconds (from ${joinerHeld[0].t} s: ${joinerHeld[0].holds})` : 'never held it'}; the host ${hostKept ? 'kept it' : 'LOST it'}; the rudder after 24 s at most ${spread(after(h)).toFixed(1)} degrees from that on the host, ${spread(after(j)).toFixed(1)} on the joiner`);
      if (!good) code = 1;
    }
    if (mode === 'quaytie') {
      const rows = (log, who) => reports.linesOf(log).filter((l) => l.includes(`NET QUAYTIE ${who} at`)).map((l) => {
        const raft = l.match(/the raft at \((-?[\d.]+), (-?[\d.]+)\)/) ?? [];
        const tie = l.match(/tied to post (\d+) \((.*?)\) at \((-?[\d.]+), (-?[\d.]+)\), (-?[\d.]+) m from her bow/);
        return { x: Number(raft[1]), z: Number(raft[2]), post: tie ? Number(tie[1]) : -1, kind: tie ? tie[2] : 'nothing', px: tie ? Number(tie[3]) : NaN, pz: tie ? Number(tie[4]) : NaN, bow: tie ? Number(tie[5]) : NaN };
      });
      for (const l of [...reports.linesOf(logs.host), ...reports.linesOf(logs.client)].filter((l) => l.includes('NET QUAYTIE the') || l.includes('NET MOOR') || l.includes('POST '))) say(l.replace(/.*?(NET QUAYTIE |NET MOOR|POST )/, '$1').replace('NET QUAYTIE ', ''));
      const city = reports.linesOf(logs.client).map((l) => l.match(/post (\d+) at \((-?[\d.]+), (-?[\d.]+)\) and post (\d+) at \((-?[\d.]+), (-?[\d.]+)\)/)).find(Boolean);
      const places = city ? { [city[1]]: [Number(city[2]), Number(city[3])], [city[4]]: [Number(city[5]), Number(city[6])] } : {};
      const judge = (rs, who) => {
        const from = rs.findIndex((r) => r.post >= 0);
        if (from < 0) return { good: false, said: `${who}: NEVER tied` };
        const after = rs.slice(from), settled = after.slice(5), start = settled[0] ?? after[0];
        const untied = after.filter((r) => r.post < 0).length;
        const wrong = after.filter((r) => r.post >= 0 && (!places[r.post] || Math.hypot(r.px - places[r.post][0], r.pz - places[r.post][1]) > 2));
        const moved = Math.max(...settled.map((r) => Math.hypot(r.x - start.x, r.z - start.z)));
        const farthest = Math.max(...after.filter((r) => r.post >= 0).map((r) => r.bow));
        const both = new Set(after.filter((r) => r.post >= 0).map((r) => r.post)).size;
        const good = untied <= 1 && wrong.length === 0 && farthest <= 5 && both === 2 && settled.length > 0;
        return { good, said: `${who}: tied over ${after.length} seconds, untied at ${untied}, at another place than the joiner's post at ${wrong.length}${wrong.length ? ` (post ${wrong[0].post} at ${wrong[0].px}, ${wrong[0].pz})` : ''}, ${both} of the 2 posts held, her bow at most ${farthest.toFixed(1)} m from the post on a 4 m line, the raft moved at most ${moved.toFixed(2)} m after its first 5 seconds tied` };
      };
      const h = judge(rows(logs.host, 'host'), 'the host'), j = judge(rows(logs.client, 'joiner'), 'the joiner');
      say(`a quay post by its number and its place: ${h.said}; ${j.said}`);
      if (!city || !h.good || !j.good) code = 1;
    }
    if (mode === 'aground') {
      const hits = [];
      for (const [log, who] of [[logs.host, 'host'], [logs.client, 'joiner']])
        for (const l of reports.linesOf(log)) {
          const m = new RegExp(`NET AGROUND ${who} at (the reef|the drifting ice): (struck at [\\d.]+ m/s|aground|NOT struck), the hull holed ([\\d.]+) L/s.*run (here|elsewhere), her hold ([\\d.]+) L`).exec(l);
          if (m) hits.push({ who, what: m[1], struck: m[2] !== 'NOT struck', aground: m[2] === 'aground', holed: +m[3], here: m[4] === 'here', hold: +m[5] });
        }
      const laid = reports.linesOf(logs.host).filter((l) => l.includes('NET AGROUND the host lays')).map((l) => l.replace(/.*NET AGROUND /, ''));
      for (const l of laid) say(`aground: ${l}`);
      const reef = hits.find((h) => h.what === 'the reef'), ice = hits.find((h) => h.what === 'the drifting ice');
      say(`aground: ${hits.map((h) => `${h.what}, run by the ${h.who}: ${h.aground ? 'aground' : h.struck ? 'struck' : 'NOT struck'}, holed ${h.holed} L/s${h.hold === 0 ? ' (no hold: stopped, not holed, as alone)' : ''}`).join('; ') || 'no push'}`);
      const good = (h) => h && h.who === 'joiner' && h.here && h.struck && (h.hold === 0 || h.holed > 0);
      if (!good(reef) || !good(ice)) { say('aground: FAIL (the joiner\'s machine must run the raft and she must strike or run aground on the reef and strike the drifting ice)'); code = 1; }
    }
    if (mode === 'agroundtwo') {
      const of = (log, text) => reports.linesOf(log).filter((l) => l.includes(text));
      for (const l of [...of(logs.host, 'NET AGROUND'), ...of(logs.client, 'NET AGROUND')]) say(l.slice(l.indexOf('NET AGROUND')));
      const struck = of(logs.host, 'NET AGROUND host at the reef: struck').length > 0;
      const heard = [of(logs.host, 'SEA thump heard').length, of(logs.client, 'SEA thump heard').length];
      say(`the raft run by the host, both aboard, ${struck ? 'struck' : 'did NOT strike'} the reef; the thump heard by the host ${heard[0]}, by the joiner aboard her copy ${heard[1]} (#1389)`);
      if (!struck || heard[0] < 1 || heard[1] < 1) code = 1;
    }
    if (mode === 'point') {
      const seen = [];
      for (const [log, who] of [[logs.host, 'host'], [logs.client, 'joiner']])
        for (const l of reports.linesOf(log)) {
          const m = new RegExp(`NET POINT ${who} sees the joiner's arm at (the fin|the reef) (\\d+) m off: off the sign by yaw (-?[\\d.]+), pitch (-?[\\d.]+)`).exec(l);
          if (m) seen.push({ who, what: m[1], range: +m[2], yaw: +m[3], pitch: +m[4] });
        }
      const PointsWithin = 1.5;
      const off = seen.filter((p) => Math.abs(p.yaw) > PointsWithin || Math.abs(p.pitch) > PointsWithin);
      say(`point: ${seen.map((p) => `the ${p.who} sees the arm off ${p.what} (${p.range} m) by ${p.yaw} in yaw, ${p.pitch} in pitch`).join('; ') || 'no measure'}`);
      if (seen.length < 12 || off.length) { say(`point: FAIL (each machine must see the arm within ${PointsWithin} degrees of both signs)`); code = 1; }
    }
    if (mode === 'mastrace') {
      const at = (log, who) => new Map(reports.linesOf(log).map((l) => new RegExp(`NET MAST race (\\d+) ${who} at \\+[\\d.]+ s: state (\\d+), held here (\\w+)`).exec(l)).filter(Boolean).map((m) => [Number(m[1]), { state: Number(m[2]), here: m[3] === 'True' }]));
      const h = at(logs.host, 'host'), j = at(logs.client, 'joiner');
      const holder = (st) => (st === 2 ? 'the host' : st === 3 ? 'the joiner' : st === 0 ? 'no one' : `state ${st}`);
      const agree = (r) => { const a = h.get(r), b = j.get(r); return b && a.state === b.state && a.here === (a.state === 2) && b.here === (b.state === 3); };
      const good = [...h.keys()].filter(agree), hostWon = good.filter((r) => h.get(r).state === 2);
      const off = [...h.keys()].filter((r) => !agree(r)).map((r) => `race ${r}: the host says ${holder(h.get(r).state)} and ${h.get(r).here ? 'carries it' : 'does not carry it'}, the joiner says ${holder(j.get(r)?.state)} and ${j.get(r)?.here ? 'carries it' : 'does not carry it'}`);
      say(`mastrace: ${h.size} races; 2.5 s after, both machines agree on who holds it, and only the holder's copy carries it, in ${good.length}; the host kept it in ${hostWon.length}${off.length ? `; ${off.join('; ')}` : ''}`);
      if (h.size < 10 || good.length < h.size || hostWon.length === 0) { say('mastrace: FAIL'); code = 1; }
    }
    if (mode === 'linebite') {
      const rows = (log, who) => reports.linesOf(log).filter((l) => l.includes(`NET LINE ${who} t=`)).map((l) => ({ t: Number(/t=([\d.]+)/.exec(l)[1]), hooked: /hooked=True/.test(l) }));
      const hookedAt = reports.linesOf(logs.host).some((l) => l.includes('NET LINE a fish takes'));
      const late = (rs) => rs.filter((r) => r.t >= 28);
      const h = late(rows(logs.host, 'host')), j = late(rows(logs.client, 'joiner'));
      const both = hookedAt && h.length > 0 && j.length > 0 && h.every((r) => r.hooked) && j.every((r) => r.hooked);
      say(`the fish on the host's line: ${hookedAt ? 'hooked' : 'NOT hooked'}; its float drawn under on the host ${h.filter((r) => r.hooked).length} of ${h.length} seconds, on the joiner ${j.filter((r) => r.hooked).length} of ${j.length} (#1377)`);
      if (!both) code = 1;
    }
    if (mode === 'linelate') {
      const shown = reports.linesOf(logs.client).map((l) => /NET LINE the joiner's machine shows the line out ([\d.]+) s after it joined \(baited=(\w+)\)/.exec(l)).find(Boolean);
      const pull = reports.linesOf(logs.client).find((l) => l.includes('NET LINE the joiner pulls the coil'));
      const hauled = reports.linesOf(logs.host).filter((l) => /BITE .*: hauled in/.test(l));
      const last = (log, who) => reports.linesOf(log).filter((l) => l.includes(`NET LINE ${who} t=`)).pop() ?? '';
      const endIn = /trailed=False/.test(last(logs.host, 'host')) && /trailed=False/.test(last(logs.client, 'joiner'));
      const inTime = shown && Number(shown[1]) <= 6;
      say(`linelate: the joiner's machine ${shown ? `showed the line out ${shown[1]} s after joining, baited ${shown[2]}` : 'NEVER showed the line out'}${shown && !inTime ? ' (FAIL, the limit 6 s)' : ''}`);
      say(`linelate: ${pull ? pull.slice(pull.indexOf('NET LINE') + 9) : 'the joiner never pulled'}; the host ${hauled.length ? 'hauled it in' : 'NEVER hauled it in'}; at the end the line is ${endIn ? 'in on both' : 'NOT in on both'}`);
      if (!inTime || !pull || hauled.length !== 1 || !endIn) { say('linelate: FAIL'); code = 1; }
    }
    if (mode === 'chartleave') {
      const left = reports.linesOf(logs.host).map((l) => /NET CHART LEFT ([\d.]+) s after the joiner left, the host's scene shows (\d+) chart sheet/.exec(l)).find(Boolean);
      if (!left) { say('chartleave: FAIL, the host never saw the joiner leave with the chart up'); code = 1; }
      else {
        const sawIt = reports.linesOf(logs.host).some((l) => /NET CHART clock=\d+ host .* other=True/.test(l));
        const ok = left[2] === '0' && sawIt;
        say(`chartleave: the host ${sawIt ? 'saw' : 'NEVER saw'} the joiner hold the chart up; ${left[1]} s after the joiner left with it up, the host's scene shows ${left[2]} sheet(s) held by another player${ok ? '' : ' (FAIL, the limit 0)'}`);
        if (!ok) code = 1;
      }
    }
    if (mode === 'crewsave' || mode === 'crewload') {
      const rows = (log, who) => reports.linesOf(log).filter((l) => l.includes(`NET CREW ${who} at`)).map((l) => ({ is: (l.match(/: is (.*?), on /) ?? [])[1], on: (l.match(/, on (.*?) at \(/) ?? [])[1], x: Number((l.match(/at \((-?[\d.]+), (-?[\d.]+)\) on its deck/) ?? [])[1]), z: Number((l.match(/at \((-?[\d.]+), (-?[\d.]+)\) on its deck/) ?? [])[2]), owners: (l.match(/owners: (.*)$/) ?? [])[1] ?? '' }));
      const h = rows(logs.host, 'host'), j = rows(logs.client, 'joiner');
      for (const l of [...reports.linesOf(logs.host), ...reports.linesOf(logs.client)].filter((l) => l.includes('NET CREW the') || l.includes('LOAD crew') || l.includes('OWN RAFT'))) say(l.replace(/.*?(NET CREW |LOAD crew|OWN RAFT)/, '$1'));
      const last = (rs) => rs[rs.length - 1] ?? {};
      const kept = path.join(toolSaves, 'net-crew-kept.json');
      if (mode === 'crewsave') {
        const jl = last(j), hl = last(h);
        const placed = reports.linesOf(logs.host).map((l) => l.match(/NET CREW saved (.*?) on own raft (\d+) at \((-?[\d.]+), (-?[\d.]+)\)/)).find(Boolean);
        const saved = placed ? { is: placed[1], on: `own raft ${placed[2]}`, x: Number(placed[3]), z: Number(placed[4]) } : {};
        writeFileSync(kept, JSON.stringify({ joiner: { ...jl, ...saved }, host: hl }));
        const good = !!placed && placed[2] !== '0' && saved.is === jl.is && (hl.owners ?? '').includes(jl.is);
        say(`the save run: the joiner is ${jl.is}, saved as ${saved.is} on ${saved.on} at (${saved.x}, ${saved.z}); the host is ${hl.is}; owners:${hl.owners}`);
        if (!good) code = 1;
      } else {
        const before = existsSync(kept) ? JSON.parse(readFileSync(kept, 'utf8')) : {};
        const jl = last(j), hl = last(h), was = before.joiner ?? {};
        const back = jl.on === was.on && Math.hypot(jl.x - was.x, jl.z - was.z) <= 0.3;
        const same = jl.is === was.is && hl.is === (before.host ?? {}).is;
        const owns = (hl.owners ?? '').includes(`${was.on?.replace('own ', '')} ${jl.is};`);
        say(`the load run: the joiner is ${jl.is} (was ${was.is}), the host ${hl.is} (was ${(before.host ?? {}).is}); the joiner ${back ? 'put back' : 'NOT put back'} on ${jl.on} at (${jl.x}, ${jl.z}), saved on ${was.on} at (${was.x}, ${was.z}); its raft ${owns ? 'still its own' : 'NOT its own'}: owners:${hl.owners}`);
        if (!back || !same || !owns) code = 1;
      }
    }
    if (mode === 'strike') {
      const said = (log) => reports.linesOf(log).filter((l) => l.includes('NET STRIKE ') || l.includes('BLOW taken') || l.includes('STRIKE oar against player'));
      const host = said(logs.host), joiner = said(logs.client);
      for (const l of host.filter((l) => !l.includes(' at '))) say(`the host: ${l}`);
      for (const l of joiner.filter((l) => l.includes('BLOW taken'))) say(`the joiner: ${l}`);
      const blows = joiner.filter((l) => l.includes('BLOW taken'));
      const settings = joiner.filter((l) => l.includes('NET STRIKE joiner at')).map((l) => (l.match(/players hurt players (on|off)/) ?? [])[1]);
      const firstOn = settings.indexOf('on');
      const offThenOn = settings[0] === 'off' && firstOn > 0 && settings.slice(firstOn).every((x) => x === 'on');
      const knocked = joiner.filter((l) => l.includes('NET STRIKE joiner at')).some((l) => l.includes('knocked down'));
      const good = blows.length === 2 && blows[0].includes('players cannot hurt players') && blows[1].includes('knocked down') && !blows[1].includes('not knocked') && offThenOn && knocked;
      say(`players hurting players: ${blows.length} blows reached the joiner (${blows.map((b) => b.replace(/.*BLOW taken from a player: /, '')).join('; ')}); the joiner heard the host's setting ${settings[0] ?? '?'} then ${firstOn > 0 ? 'on' : 'NEVER on'}; ${knocked ? 'it lay knocked down after the second' : 'it was NEVER knocked down'}`);
      const swung = reports.linesOf(logs.host).filter((l) => l.includes('STRIKE oar against player')).length;
      const heardStrikes = [reports.linesOf(logs.host).filter((l) => l.includes('POLE strike heard')).length, reports.linesOf(logs.client).filter((l) => l.includes('POLE strike heard')).length];
      say(`the blows heard: the host swung ${swung}, heard by the host ${heardStrikes[0]}, by the joiner struck ${heardStrikes[1]} (#1390)`);
      if (swung < 2 || heardStrikes[0] < swung || heardStrikes[1] < swung) code = 1;
      const hostBlows = host.filter((l) => l.includes('BLOW taken'));
      const hostKnocked = host.filter((l) => l.includes('NET STRIKE host at')).some((l) => l.includes('the host knocked down'));
      const back = hostBlows.length === 2 && hostBlows[0].includes('players cannot hurt players') && hostBlows[1].includes('knocked down') && !hostBlows[1].includes('not knocked') && hostKnocked;
      say(`the joiner striking the host: ${hostBlows.length} blows reached the host (${hostBlows.map((b) => b.replace(/.*BLOW taken from a player: /, '')).join('; ')}); the host ${hostKnocked ? 'lay knocked down after the second' : 'was NEVER knocked down'}`);
      if (!good || !back) code = 1;
    }
    if (mode === 'harpoon') {
      const said = (log) => reports.linesOf(log).filter((l) => l.includes('NET HARPOON ') || l.includes('HARPOON Ship'));
      for (const l of said(logs.client).filter((l) => !l.includes(' at '))) say(`the joiner: ${l}`);
      const host = said(logs.host), joiner = said(logs.client);
      const shot = host.find((l) => l.includes('HARPOON Ship fired'));
      const after = (lines, l) => lines.slice(Math.max(0, lines.indexOf(l)));
      const states = (lines) => lines.filter((l) => l.includes(' gun ')).map((l) => (l.match(/gun (\w+)/) ?? [])[1]);
      const hostStates = shot ? states(after(host, shot)) : [];
      const joinerStates = states(joiner);
      const out = (xs) => xs.some((x) => x === 'InTheWater' || x === 'Flying' || x === 'Holding');
      const fires = joiner.find((l) => l.includes('joiner fires at')) ?? '';
      const joinerYaw = Number((fires.match(/fires at (-?\d+) deg/) ?? [])[1] ?? NaN);
      const hostYaw = Number(((shot ?? '').match(/fired at (-?\d+) deg/) ?? [])[1] ?? NaN);
      const good = !!shot && out(hostStates) && hostStates.at(-1) === 'Loaded' && out(joinerStates) && joinerStates.at(-1) === 'Loaded' && Math.abs(hostYaw - joinerYaw) <= 3;
      say(`the harpoon gun: ${shot ? `the joiner's shot fired on the host (${shot.replace(/.*HARPOON Ship /, '')}, the joiner aimed ${joinerYaw} deg)` : 'NOT fired on the host'}; the host's gun after it ${hostStates.join(' ')}; the joiner's copy ${joinerStates.join(' ')}`);
      if (!good) code = 1;
    }
    if (mode === 'hatchlate') {
      const said = (log) => reports.linesOf(log).filter((l) => l.includes('NET HATCH '));
      const battenedBefore = said(logs.host).some((l) => l.includes('battens her hatch with 1 player'));
      const last = said(logs.client).filter((l) => l.includes('joiner at')).pop() ?? '';
      const seen = last.includes('hatch battened') && last.includes('ship laid');
      say(`the hatch joined late: the host battened her hatch ${battenedBefore ? 'alone, before the joiner came' : 'NOT alone before the joiner came'}; the joiner's copy at the end: ${last.replace(/.*NET HATCH joiner /, '') || 'nothing said'}`);
      if (!battenedBefore || !seen) code = 1;
    }
    if (mode === 'icelate') {
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET ICE') || l.includes('NET ice') || l.includes('ICE bitten') || l.includes('ICE a '))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET ICE') || l.includes('NET ice'))) say(`the joiner: ${l}`);
      const hostText = reports.linesOf(logs.host).filter((l) => l.includes('ICE bitten') || l.includes('ICE a ')).length;
      const line = reports.linesOf(logs.client).find((l) => l.includes('NET ICE joiner holds')) ?? '';
      const j = line.replace(/.*: /, ''), struck = Number((line.match(/(\d+) struck here/) ?? [])[1] ?? -1);
      const same = hostText >= 2 && j.includes(';b,') && j.includes(';s,') && struck === 0;
      say(`the ice joined late: ${same ? 'the joiner, come a minute after the host broke the wall and a berg, holds the bite and the shattered berg, none struck on its own copy' : `NOT as meant (the host broke ${hostText}, the joiner "${j}", ${struck} struck on its copy)`}`);
      if (!same) code = 1;
    }
    if (mode === 'ice') {
      for (const l of reports.linesOf(logs.host).filter((l) => l.includes('NET ICE') || l.includes('ICE bitten') || l.includes('ICE a '))) say(`the host: ${l}`);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('NET ICE') || l.includes('ICE bitten') || l.includes('ICE a '))) say(`the joiner: ${l}`);
      const held = (log) => (reports.linesOf(log).find((l) => l.includes('NET ICE') && l.includes(' holds ')) ?? '').replace(/.*: /, '');
      const h = held(logs.host), j = held(logs.client);
      const same = h !== '' && h === j && h.includes(';b,') && h.includes(';s,');
      say(`the ice: ${same ? 'both copies hold the same bite out of the wall and the same shattered berg' : `the copies DISAGREE (host "${h}", joiner "${j}")`}`);
      if (!same) code = 1;
    }
    if (joinerSaves) {
      for (const l of reports.linesOf(logs.host + logs.client).filter((l) => l.includes('NET LEAVE') && !l.includes('NET LEAVE frame'))) say(l);
      for (const l of reports.linesOf(logs.client).filter((l) => l.includes('SAVE'))) say(`the joiner: ${l}`);
      const after = existsSync(path.join(joinerSaves, 'save.json')) ? readFileSync(path.join(joinerSaves, 'save.json'), 'utf8') : '(gone)';
      const same = after === flags.joinerSave;
      say(`the joiner's own save after it quit: ${same ? 'the same text as before it joined' : `CHANGED (${after.length} chars)`}`);
      const jump = reports.linesOf(logs.client).map((l) => /NET LEAVE the joiner's world jumped (-?[\d.]+) s/.exec(l)?.[1]).find((x) => x !== undefined);
      if (jump === undefined || Math.abs(Number(jump)) > 0.1) say(`the joiner's world's clock as the session ended: FAIL, ${jump === undefined ? 'never said' : `jumped ${jump} s`}`);
      if (!same) code = 1;
    }
    if (mode === 'citydoors') for (const l of reports.cityDoors(logs)) say(l);
    if (mode === 'cityawaylate') {
      for (const l of reports.linesOf(logs.host + logs.client).filter((l) => /NET CITYLATE (the host|the joiner's doors made|FAILED)/.test(l))) say(l.slice(l.indexOf('NET CITYLATE')));
      const r = reports.cityAwayLate(logs);
      for (const l of r.lines) say(l);
      if (!r.ok) code = 1;
    }
    if (mode === 'citylate' || mode === 'cityawayjoiner') {
      const made = mode === 'citylate'
        ? reports.linesOf(logs.client).map((l) => /NET CITYLATE the joiner's doors made at ([\d.]+) s of the world/.exec(l)).find(Boolean)
        : reports.linesOf(logs.client).map((l) => /CITY DOORS TWO back at ([\d.]+) s of the world: the crew member's city laid with its doors made again/.exec(l)).find(Boolean);
      for (const l of reports.linesOf(logs.host + logs.client).filter((l) => /NET CITYLATE (the host pushed|FAILED)|CITY DOORS TWO (away|back)/.test(l))) say(l.slice(l.search(/NET CITYLATE|CITY DOORS TWO/)));
      const r = reports.doorsAgreeFrom(logs, made ? Number(made[1]) : null, mode);
      for (const l of r.lines) say(l);
      if (!r.ok || reports.linesOf(logs.host).some((l) => l.includes('NET CITYLATE FAILED'))) code = 1;
    }
    if (mode === 'citytwo' || mode === 'cityaway' || mode === 'cityawayjoiner') for (const l of reports.cityTwo(logs)) say(l);
    if (mode === 'cityaway') for (const l of reports.cityAway(logs)) say(l);
    if (mode === 'citywalk') {
      const last = (log) => reports.linesOf(log).filter((l) => l.includes('CITY STREET ') && !l.includes('begun')).pop() ?? '';
      const xz = (t) => (t ? t.slice(1, -1).split(', ').map(Number) : null);
      const read = (line) => {
        const me = line.match(/me at (\([^)]*\)) on ([^;]*)/);
        const other = line.match(/another at (\([^)]*\)) on (.*)$/);
        return { reached: line.includes('reached'), me: me ? xz(me[1]) : null, street: me?.[2], other: other ? xz(other[1]) : null, otherStreet: other?.[2] };
      };
      const h = read(last(logs.host)), c = read(last(logs.client));
      const apart = (a, b) => (a && b ? Math.hypot(a[0] - b[0], a[1] - b[1]).toFixed(2) : 'not seen');
      say(`the city walk: the host ${h.reached ? 'reached' : 'did NOT reach'} ${h.street ?? '?'}, the guest ${c.reached ? 'reached' : 'did NOT reach'} ${c.street ?? '?'}; the host where the guest sees it ${apart(h.me, c.other)} m off its own, the guest where the host sees it ${apart(c.me, h.other)} m off its own; the two ${apart(h.me, c.me)} m apart`);
      if (!h.reached || !c.reached || h.street !== c.street || !c.other || !h.other) code = 1;
      const crowd = (log) => new Map(reports.linesOf(log).map((l) => l.match(/CITY CROWD person (\d+) at ([\d.]+) s: \(([-\d.]+), ([-\d.]+)\)/)).filter(Boolean).map((m) => [`${m[1]}@${m[2]}`, [Number(m[3]), Number(m[4])]]));
      const hc = crowd(logs.host), cc = crowd(logs.client);
      const both = [...hc.keys()].filter((k) => cc.has(k));
      const most = both.reduce((m, k) => Math.max(m, Math.hypot(hc.get(k)[0] - cc.get(k)[0], hc.get(k)[1] - cc.get(k)[1])), 0);
      say(`the city's people: ${hc.size} places said by the host, ${cc.size} by the guest, ${both.length} of the same person at the same instant on both, the most apart ${most.toFixed(3)} m${both.length ? ` (${both.slice(0, 3).join(', ')} ...)` : ''}`);
      if (both.length === 0 || most >= 0.5) code = 1;
    }
    for (const l of reports.events(logs, out, path.sep)) say(l);
  }
} catch (e) {
  if (!e.quiet) console.error(e.message);
  code = 1;
} finally {
  stopGames(games);
}
process.exit(code);
