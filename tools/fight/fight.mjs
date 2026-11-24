#!/usr/bin/env node
// The combat prototype from the command line (B1): `node tools/fight/fight.mjs [--seeds 200] [--only ashore,sea,raiders,gun,fit,ram,bilge,deck,pvp,down]` prints, over many seeds, how encounters with hunters ashore, creatures at the boat and raiders in their waters go for a crew of one to four that avoids, ignores or fights: how long they last, who is knocked down or washed up, what is lost, how a holed boat's leak plays against bailing, the bow harpoon gun, the ship fitted light or with cannons (and the speed the guns may cost), and fire on a deck's cells.
import { ashore, atBoat, raiders, ram, bilge, deck, fitted, Hunters, Boats, Raiders, Creatures, Held, Cannon, strikeOf, Marks } from './fight.js';

const args = process.argv.slice(2);
if (args.includes('--help')) { console.log('node tools/fight/fight.mjs [--seeds 200] [--only ashore,sea,raiders,gun,fit,ram,bilge,deck,pvp,down]'); process.exit(0); }
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? args[k + 1] : d; };
const N = Number(flag('--seeds', 200));
const only = flag('--only', '').split(',').filter(Boolean);
const want = k => !only.length || only.includes(k);
const seeds = Array.from({ length: N }, (_, i) => i + 1);
const pct = (xs, f) => Math.round(xs.filter(f).length / Math.max(1, xs.length) * 100);
const avg = (xs, f, d = 1) => (xs.length ? +(xs.reduce((a, x) => a + f(x), 0) / xs.length).toFixed(d) : 0);
const median = xs => { const s = xs.slice().sort((a, b) => a - b); return s.length ? s[Math.floor(s.length / 2)] : 0; };
const pad = (s, n) => String(s).padEnd(n);
const lpad = (s, n) => String(s).padStart(n);
const head = t => console.log(`\n## ${t}\n`);
const badness = r => (r.beaten ? 4 : 0) + r.downs + (r.lost ?? 0) * 2 + (r.washed ?? 0) * 3 + (r.full ? 3 : 0);
const compare = (a, b) => { const x = badness(a), y = badness(b); return x < y ? 1 : x > y ? -1 : 0; };
const kits = ['nothing', 'torch', 'spear', 'oar', 'torch+spear'];
const modes = ['heedless', 'reads', 'hunts'];

console.log(`# Combat, ${N} seeds a row. Harm is kept as the body shows it; nothing is rolled (the seed fixes the hunter's hunger, its approach and each sailor's quickness).`);
console.log(`A blow: ${['oar', 'hook', 'spear', 'club', 'torch', 'nothing'].map(k => `${k} ${Math.round(strikeOf(k))} J`).join(', ')}; under ${Marks.touch} J harms nothing, ${Marks.down} J or more knocks a sailor down, between it bruises (limping, then a hand hangs, then down).`);

if (want('ashore')) {
  for (const h of Object.keys(Hunters)) {
    head(`Ashore: ${Hunters[h].name} (signs: ${Hunters[h].sign})`);
    console.log('per way of going: met % | beaten % (all down; the hunter takes what you carried) | knocked down per meeting | seconds of the errand (600 with no meeting)');
    console.log(`${pad('crew', 18)}${modes.map(m => pad(m, 26)).join('')}`);
    for (const n of [1, 2, 4]) for (const kit of kits) {
      const cells = modes.map(mode => {
        const rs = seeds.map(seed => ashore({ hunter: h, kit, n, mode, seed }));
        const met = rs.filter(r => r.met);
        return pad(`${pct(rs, r => r.met)} | ${pct(rs, r => r.beaten)} | ${avg(met, r => r.downs)} | ${Math.round(avg(rs, r => r.seconds))}`, 26);
      });
      console.log(`${pad(`${n} × ${kit}`, 18)}${cells.join('')}`);
    }
  }
  head('Ashore: does reading the signs beat fighting? (the same seed played both ways)');
  console.log('reads against hunts, and reads against heedless: less harm % / the same % / more harm % (harm: knocked down, beaten, what was carried lost), then the seconds reading cost over heedless');
  for (const h of Object.keys(Hunters)) for (const n of [1, 2, 4]) {
    const row = kits.map(kit => {
      const vs = other => { const c = seeds.map(seed => compare(ashore({ hunter: h, kit, n, mode: 'reads', seed }), ashore({ hunter: h, kit, n, mode: other, seed }))); return `${pct(c, x => x > 0)}/${pct(c, x => x === 0)}/${pct(c, x => x < 0)}`; };
      const cost = Math.round(avg(seeds, seed => ashore({ hunter: h, kit, n, mode: 'reads', seed }).seconds - ashore({ hunter: h, kit, n, mode: 'heedless', seed }).seconds, 0));
      return pad(`${kit}: ${vs('hunts')}, ${vs('heedless')} +${cost}s`, 40);
    });
    console.log(`${pad(Hunters[h].name, 12)}${n}  ${row.join('')}`);
  }
  head('Ashore: how long a meeting lasts (seconds, median and longest, met only)');
  for (const h of Object.keys(Hunters)) {
    const fights = [];
    for (const n of [1, 2, 4]) for (const kit of kits) for (const seed of seeds) { const r = ashore({ hunter: h, kit, n, mode: 'heedless', seed }); if (r.met) fights.push(r.fight); }
    const results = {};
    for (const n of [1, 2, 4]) for (const kit of kits) for (const seed of seeds) { const r = ashore({ hunter: h, kit, n, mode: 'heedless', seed }); if (r.met) results[r.result] = (results[r.result] ?? 0) + 1; }
    const total = Object.values(results).reduce((a, b) => a + b, 0);
    console.log(`${pad(Hunters[h].name, 12)} median ${median(fights)} s, longest ${Math.max(...fights)} s; ${Object.entries(results).map(([k, v]) => `${k} ${Math.round(v / total * 100)}%`).join(', ')}`);
  }
}

if (want('down')) {
  head('Knocked down, helped up: a bear met heedless by two or four bare-handed or with oars');
  console.log('help-up seconds, alone seconds: beaten % | knocked down per meeting | seconds of the errand');
  for (const [helpTakes, upAlone] of [[2, 30], [2, 15], [2, 60], [5, 30], [999, 30]]) {
    const cells = [];
    for (const n of [2, 4]) for (const kit of ['nothing', 'oar']) {
      const rs = seeds.map(seed => ashore({ hunter: 'bear', kit, n, mode: 'heedless', seed, helpTakes, upAlone })).filter(r => r.met);
      cells.push(pad(`${n}×${kit}: ${pct(rs, r => r.beaten)} | ${avg(rs, r => r.downs)} | ${Math.round(avg(rs, r => r.seconds))}`, 26));
    }
    console.log(`${pad(helpTakes > 100 ? 'no help, ' + upAlone : `${helpTakes}, ${upAlone}`, 12)}${cells.join('')}`);
  }
}

if (want('pvp')) {
  head('Players hurting players: four together against a hunter, the host\'s setting off and on');
  console.log('per meeting: swings that met a crewmate | crewmates knocked down by a crewmate (on) | beaten % off, on');
  for (const h of Object.keys(Hunters)) for (const kit of ['nothing', 'torch', 'spear', 'oar', 'torch+spear']) {
    const off = seeds.map(seed => ashore({ hunter: h, kit, n: 4, mode: 'hunts', seed })).filter(r => r.met);
    const on = seeds.map(seed => ashore({ hunter: h, kit, n: 4, mode: 'hunts', seed, host: { pvp: true } })).filter(r => r.met);
    console.log(`${pad(Hunters[h].name, 12)}${pad(kit, 13)}${lpad(avg(off, r => r.friendly, 2), 5)} | ${lpad(avg(on, r => r.friendlyDowns, 2), 5)} | ${pct(off, r => r.beaten)}%, ${pct(on, r => r.beaten)}%`);
  }
}

if (want('sea')) {
  head('At the boat: a shark (signs: a fin circling) and a sea serpent (signs: the sea bulges and goes smooth, birds lift off it)');
  console.log('heeds: haul the line in, hands aboard, or sail out of its waters; ignores: keep fishing, or hold on and ride it out; fights: oars, hook and harpoon (and the ship\'s bow gun where marked)');
  console.log('result | seconds | knocked down | overboard | water shipped (L) | fish lost | holed (L/s)');
  for (const c of Object.keys(Creatures)) for (const b of Object.keys(Boats)) for (const n of [1, 2, 4]) {
    const variants = [['heeds', false], ['ignores', false], ['fights', false]];
    if (Boats[b].gun) variants.push(['fights', true]);
    const cells = variants.map(([mode, gun]) => {
      const rs = seeds.map(seed => atBoat({ creature: c, boat: b, n, mode, seed, gun }));
      const top = Object.entries(rs.reduce((a, r) => ((a[r.result] = (a[r.result] ?? 0) + 1), a), {})).sort((x, y) => y[1] - x[1])[0][0];
      return `${mode}${gun ? '+gun' : ''}: ${top}, ${Math.round(avg(rs, r => r.seconds))} s, ${avg(rs, r => r.downs)}, ${avg(rs, r => r.overboard)}, ${Math.round(avg(rs, r => r.shipped))}, ${avg(rs, r => r.lost)}, ${avg(rs, r => r.holed, 2)}`;
    });
    console.log(`${pad(Creatures[c].name, 14)}${pad(Boats[b].name, 10)}${n}  ${cells.join(' | ')}`);
  }
}

if (want('raiders')) {
  head('Raiders in their own waters (signs: smoke at 10 km, flags on the headland at 6 km, a horn when they push off)');
  console.log('keepout: read the chart and the flags and go round (or slip past at night at a narrows); turn: sail in, turn at the horn; fight: heave to and fight');
  console.log('per row: the results | seconds | knocked down | washed up % | strongbox lost % | our hull holed (L/s) | full of water % (fight holes capped, uncapped)');
  for (const r of Object.keys(Raiders)) for (const b of Object.keys(Boats)) for (const n of [1, 2, 4]) for (const mode of ['keepout', 'turn', 'fight']) {
    const rs = seeds.map(seed => raiders({ raider: r, boat: b, n, mode, seed }));
    const res = Object.entries(rs.reduce((a, x) => ((a[x.result] = (a[x.result] ?? 0) + 1), a), {})).sort((x, y) => y[1] - x[1]).map(([k, v]) => `${k} ${Math.round(v / N * 100)}%`).join(', ');
    console.log(`${pad(Raiders[r].name, 16)}${pad(Boats[b].name, 10)}${n} ${pad(mode, 8)} ${pad(res, 82)} ${lpad(Math.round(avg(rs, x => x.seconds)), 4)} s | ${avg(rs, x => x.downs)} | ${pct(rs, x => x.washed > 0)} | ${pct(rs, x => x.lost > 0)} | ${avg(rs, x => x.holed)} | ${pct(rs, x => x.full)}, ${pct(rs, x => x.fullNoCap)}`);
  }
  head('Avoiding raiders against fighting them (the same seed both ways)');
  console.log('keepout against fight, turn against fight: less harm % / the same % / more harm % (harm: knocked down, washed up, the strongbox, full of water); seconds each way');
  for (const r of Object.keys(Raiders)) for (const b of Object.keys(Boats)) for (const n of [1, 2, 4]) {
    const vs = m => { const c = seeds.map(seed => compare(raiders({ raider: r, boat: b, n, mode: m, seed }), raiders({ raider: r, boat: b, n, mode: 'fight', seed }))); return `${pct(c, x => x > 0)}/${pct(c, x => x === 0)}/${pct(c, x => x < 0)}`; };
    const secs = m => Math.round(avg(seeds.map(seed => raiders({ raider: r, boat: b, n, mode: m, seed })), x => x.seconds));
    console.log(`${pad(Raiders[r].name, 16)}${pad(Boats[b].name, 10)}${n}  keepout ${pad(vs('keepout'), 12)} turn ${pad(vs('turn'), 12)} seconds: keepout ${secs('keepout')}, turn ${secs('turn')}, fight ${secs('fight')}`);
  }
}

if (want('gun')) {
  head('The bow harpoon gun, and cannons to compare: our ship heaves to and fights');
  console.log('per row: drove them off before they closed % | fended off at the rail % | boarded % | beaten % | our hull holed (L/s) | harpoons that pinned them | seconds');
  for (const r of Object.keys(Raiders)) for (const n of [2, 4]) for (const [name, gun, cannon] of [['hands only', false, false], ['harpoon gun', true, false], ['gun and cannons', true, true]]) {
    const rs = seeds.map(seed => raiders({ raider: r, boat: 'ship', n, mode: 'fight', seed, gun, cannon }));
    console.log(`${pad(Raiders[r].name, 16)}${n}  ${pad(name, 16)} ${lpad(pct(rs, x => x.result.startsWith('drove them off')), 3)} | ${lpad(pct(rs, x => x.result.startsWith('fended')), 3)} | ${lpad(pct(rs, x => x.boarded), 3)} | ${lpad(pct(rs, x => x.result.startsWith('beaten')), 3)} | ${lpad(avg(rs, x => x.holed), 4)} | ${avg(rs, x => x.pins ?? 0)} | ${Math.round(avg(rs, x => x.seconds))}`);
  }
  console.log('\na sea serpent at the ship, fought: with the gun | with hands only');
  for (const n of [1, 2, 4]) {
    const g = atBoat({ creature: 'serpent', boat: 'ship', n, mode: 'fights', gun: true });
    const h = atBoat({ creature: 'serpent', boat: 'ship', n, mode: 'fights', gun: false });
    console.log(`${n}  ${g.result} in ${g.seconds} s, ${g.gunHits} harpoons, towed ${g.towed} s, ${g.shipped} L shipped | ${h.result} in ${h.seconds} s, ${h.shipped} L shipped`);
  }
}

if (want('fit')) {
  head('Fitting the ship: light and fast (the bow harpoon gun only) or with cannons (heavier, slower; the harpoon gun too)');
  const f4 = fitted(4);
  console.log(`a cannon ${Cannon.kg} kg, loaded in ${Cannon.reload} s by two hands or ${Cannon.reloadAlone} s by one, fired by anyone, reaching ${Cannon.reach.ship} m at a ship and ${Cannon.reach.canoe} at a canoe; four (two a side, two bear) make her ${f4.kg} kg and ${f4.speed} m/s (light ${Boats.ship.speed}): every crossing ${Math.round(f4.lost / f4.speed * 100)}% longer`);
  console.log('raider ships sail 4.4 to 5.2 m/s and break off at 4.5 to 7.5 L/s of holes, by the seed; hired hands load guns, bail and fight with a hook, never steer; running, one aboard is at the helm; the guns sail loaded');
  console.log('per row, run (turn at the horn, the guns firing astern if caught) | fight (heave to): got away % / won % / boarded % / beaten % / someone washed up %');
  const cell = rs => `${lpad(pct(rs, x => /got away/.test(x.result)), 3)} /${lpad(pct(rs, x => /drove|fended/.test(x.result)), 3)} /${lpad(pct(rs, x => x.boarded), 3)} /${lpad(pct(rs, x => /beaten/.test(x.result)), 3)} /${lpad(pct(rs, x => x.washed > 0), 3)}`;
  for (const r of Object.keys(Raiders)) for (const hired of [0, 2]) for (const n of [1, 2, 3, 4]) {
    const cells = [['light', 0], ['4 cannons', 4]].map(([name, guns]) => `${pad(name, 10)}${cell(seeds.map(seed => raiders({ raider: r, boat: 'ship', n, hired, guns, mode: 'turn', seed })))} |${cell(seeds.map(seed => raiders({ raider: r, boat: 'ship', n, hired, guns, mode: 'fight', seed })))}`);
    console.log(`${pad(Raiders[r].name, 16)}${n} + ${hired} hired  ${cells.join('    ')}`);
  }
  head('How much speed the cannons may cost: four cannons against a raider ship, four aboard');
  console.log('speed lost (m/s), each gun\'s weight that costs it, crossings longer by: run got away / won | fight won / beaten, with 0 and 2 hired hands');
  for (const lost of [0, 0.2, 0.35, 0.5, 0.6, 0.8, 1]) {
    const kg = Math.round(((Boats.ship.kg * Math.pow(Boats.ship.speed / (Boats.ship.speed - lost), 3)) - Boats.ship.kg) / 4);
    const cells = [0, 2].map(hired => {
      const run = seeds.map(seed => raiders({ raider: 'ship', boat: 'ship', n: 4, hired, guns: 4, lost, mode: 'turn', seed }));
      const fight = seeds.map(seed => raiders({ raider: 'ship', boat: 'ship', n: 4, hired, guns: 4, lost, mode: 'fight', seed }));
      return `${hired} hired: ${pct(run, x => /got away/.test(x.result))} / ${pct(run, x => /drove/.test(x.result))} | ${pct(fight, x => /drove/.test(x.result))} / ${pct(fight, x => /beaten/.test(x.result))}`;
    });
    console.log(`${pad(lost, 5)}${pad(kg + ' kg', 9)}${pad(Math.round(lost / (Boats.ship.speed - lost) * 100) + '%', 6)}${cells.map(c => pad(c, 34)).join('')}`);
  }
  head('Loading alone: four cannons against a raider ship; one hand loads a gun alone (two hands take 40 s), and anyone fires a loaded gun');
  console.log('seconds to load alone: per crew, run got away / beaten | fight won / beaten (running, one hand is at the helm)');
  for (const reloadAlone of [60, 80, 100, 120]) {
    const cells = [[1, 0], [2, 0], [3, 0], [4, 0], [1, 2]].map(([n, hired]) => {
      const run = seeds.map(seed => raiders({ raider: 'ship', boat: 'ship', n, hired, guns: 4, reloadAlone, mode: 'turn', seed }));
      const fight = seeds.map(seed => raiders({ raider: 'ship', boat: 'ship', n, hired, guns: 4, reloadAlone, mode: 'fight', seed }));
      return pad(`${n}${hired ? '+' + hired : ''}: ${pct(run, x => /got away/.test(x.result))}/${pct(run, x => /beaten/.test(x.result))} | ${pct(fight, x => /drove/.test(x.result))}/${pct(fight, x => /beaten/.test(x.result))}`, 22);
    });
    console.log(`${pad(reloadAlone + ' s', 7)}${cells.join('')}`);
  }
  head('The harpoon gun on the light ship: against a raider canoe, fought');
  for (const n of [1, 2, 4]) {
    const g = seeds.map(seed => raiders({ raider: 'canoe', boat: 'ship', n, mode: 'fight', seed })), h = seeds.map(seed => raiders({ raider: 'canoe', boat: 'ship', n, gun: false, mode: 'fight', seed }));
    console.log(`${n} aboard: with it won ${pct(g, x => /drove|fended/.test(x.result))}%, beaten ${pct(g, x => /beaten/.test(x.result))}% | without won ${pct(h, x => /drove|fended/.test(x.result))}%, beaten ${pct(h, x => /beaten/.test(x.result))}%`);
  }
}

if (want('ram')) {
  head('Ramming: how much the struck hull is holed (L/s, as a reef holes it: (felt speed - 1.2)² × 0.5, at most 12)');
  console.log('closing speed 0.5, 1, 2, 3, 4 m/s; beam-on (bow-on); with two fending off with oars or hooks: the push of two arms for 2 s');
  const crewed = (b, n) => ({ kg: Boats[b].kg + n * 80 });
  for (const [a, b] of [['ship', 'canoe'], ['ship', 'ship'], ['canoe', 'canoe'], ['canoe', 'ship'], ['canoe', 'raft'], ['ship', 'raft']]) {
    const row = [0.5, 1, 2, 3, 4].map(v => { const x = ram(crewed(a, 4), crewed(b, 2), v, true), y = ram(crewed(a, 4), crewed(b, 2), v, false), z = ram(crewed(a, 4), crewed(b, 2), v, true, 2); return `${x.holed} (${y.holed}) [${z.holed}]`; });
    console.log(`${pad(`${a} rams ${b}`, 18)}${row.map(c => pad(c, 20)).join('')}`);
  }
  console.log('(the raft is logs: it is not holed but whoever stands at the struck side goes over)');
}

if (want('bilge')) {
  head('Holed: the leak against bailing, no cap (seconds to full of water, or the most water aboard as a share of what she holds)');
  console.log('every hand bails | one patches (a hole takes 40 s to patch, leaving 15% of its leak), the rest bail');
  for (const b of ['canoe', 'ship']) for (const hole of [1, 3, 6, 9, 12]) {
    const cells = [1, 2, 4].map(n => {
      const all = bilge({ boat: b, holes: [hole], bailers: n, cap: false });
      const pat = bilge({ boat: b, holes: [hole], bailers: n - 1, patchers: 1, cap: false, crew: n });
      const say = r => (r.full ? `full ${r.fullAt} s` : `kept (${Math.round(r.share * 100)}%)`);
      return pad(`${n}: ${say(all)} | ${say(pat)}`, 34);
    });
    console.log(`${pad(Boats[b].name, 10)}${pad(hole + ' L/s', 8)}${cells.join('')}`);
  }
  console.log(`\nthe cap (B295): a fight's holes together leak at most ${0.8} × crew × a hand's bailing (a bucket 6.2 L/s, the ship's pump 10), so a whole crew bailing keeps her afloat`);
}

if (want('deck')) {
  head('Fire on a deck\'s cells (X01): a fire started mid-deck; cells charred / cells, and when it was out');
  console.log('heat counts, never rolls: a burning cell warms each neighbour 1 a second (2 downwind); a cell catches at 6 dry, 12 damp, 24 wet (each wet step is dried first), never soaked; burns 30 s; a bucket-hand comes after 10 s and the walk, a bucket every 8 s soaking a 2 × 2 patch');
  for (const b of ['raft', 'canoe', 'ship']) for (const [w, name] of [[0, 'dry'], [1, 'damp'], [2, 'wet']]) {
    const cells = [0, 1, 2, 4].map(k => { const r = deck({ boat: b, wet: w, buckets: k }); return pad(`${k} buckets: ${r.charred}/${r.cells}${r.out ? `, out ${r.outAt} s` : ', still burning'}`, 32); });
    console.log(`${pad(Boats[b].name, 10)}${pad(name, 6)}${cells.join('')}`);
  }
  const spray = deck({ boat: 'ship', wet: 0, buckets: 1, spray: 1 }), rain = deck({ boat: 'ship', wet: 0, buckets: 0, rain: true });
  console.log(`the ship, dry, spray over the weather side, 1 bucket: ${spray.charred}/${spray.cells}; dry in rain, no bucket: ${rain.charred}/${rain.cells}`);
}

console.log(`\nheld things: ${Object.entries(Held).map(([k, h]) => `${k} ${h.kg} kg at ${h.tip} m/s`).join(', ')}`);
