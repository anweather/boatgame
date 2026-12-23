// P17's rules and nothing else: where the ship is, the evening's six steps, the coins, who has come aboard or what has been read, what the fire can sing, and the log of it all. No pictures, no sound, no page. In play "a" a line comes with somebody, in play "b" it is cut in a stone.
const Steps = { home: 0, farm: 1, hermit: 1, pine: 1, yard: 1, ships: 3, fire: 4, giant: 5, birds: 6 };
const StepsAnEvening = 6, Evenings = 8, WorkCosts = 3;
const LineAt = { ships: 3, fire: 1, giant: 0, birds: 0 };
const GuestAt = { ships: "hens", fire: "bell", giant: "seedlings", birds: "boat" };
const LineOf = { hens: 3, bell: 1, seedlings: 0, boat: 0 };
const PaysACoin = ["home", "farm", "hermit", "pine"];
const YardsLine = 2;

function newPlay(kind, crew) {
  const play = { kind: kind === "b" ? "b" : "a", crew, evening: 1, left: StepsAnEvening, coins: 0, place: "home", toward: null, out: 0, guests: {}, read: [], heard: [YardsLine], sungFirst: [], works: [], stopped: null, log: [], answers: [] };
  openEvening(play);
  return play;
}

function openEvening(play) {
  play.log.push({ evening: play.evening, sailings: [], told: [], asked: 0 });
}

const tonight = play => play.log[play.log.length - 1];
const guestsWho = (play, where) => Object.keys(play.guests).filter(g => play.guests[g] === where);

function ways(play) {
  if (play.place === "home") return [...Object.keys(Steps).filter(p => p !== "home"), "east"];
  return play.place ? ["home", "east"] : [play.toward, "home", "east"];
}

function sail(play, to, why) {
  const sailing = { from: play.place, to, why, reached: false, aboard: guestsWho(play, "aboard") };
  tonight(play).sailings.push(sailing);
  tonight(play).told.push({ sailing });
  if (to === "east") {
    play.stopped = "east";
    return { steps: 0, reached: false };
  }
  if (play.place && play.place !== "home") {
    play.toward = play.place;
    play.out = Steps[play.place];
  }
  if (play.place === "home") {
    play.toward = to;
    play.out = 0;
  }
  const far = to === "home" ? play.out : Steps[to] - play.out, steps = Math.min(far, play.left);
  play.left -= steps;
  play.out += to === "home" ? -steps : steps;
  play.place = steps === far ? to : null;
  sailing.reached = play.place === to;
  if (sailing.reached) land(play);
  return { steps, reached: sailing.reached };
}

function land(play) {
  if (PaysACoin.includes(play.place)) play.coins++;
  if (play.place in LineAt && !play.heard.includes(LineAt[play.place])) play.heard.push(LineAt[play.place]);
  if (play.kind === "b" && play.place in LineAt && !play.read.includes(LineAt[play.place])) play.read.push(LineAt[play.place]);
}

function whoWaits(play) {
  const guest = GuestAt[play.place];
  return play.kind === "a" && guest && !play.guests[guest] ? guest : null;
}

const takeAboard = (play, guest) => { play.guests[guest] = "aboard"; };
const turnDown = (play, guest, said) => tonight(play).told.push({ turnedDown: guest, said });

function fire(play) {
  for (const g of guestsWho(play, "aboard")) play.guests[g] = "home";
  const lines = [0, 1, 2, 3].map(line => {
    const voices = guestsWho(play, "home").filter(g => LineOf[g] === line);
    const had = line === YardsLine || voices.length > 0 || play.read.includes(line);
    if (!had) return { line, clip: null, voices: [], first: false };
    const fresh = voices.filter(g => !play.sungFirst.includes(g)), singing = fresh.length ? fresh : voices;
    const first = fresh.length > 0 || (play.read.includes(line) && !play.sungFirst.includes(line));
    play.sungFirst.push(...fresh, ...(play.read.includes(line) ? [line] : []));
    const whose = singing.length > 1 ? "both" : singing[0];
    return { line, clip: `line-${line + 1}-${whose ? whose + (fresh.length ? "" : "-village") : "village"}`, voices: singing, first };
  });
  tonight(play).told.push({ fire: lines.filter(l => l.clip).map(l => l.line) });
  return lines;
}

function raise(play, work) {
  if (play.place !== "home" || play.coins < WorkCosts || play.works.includes(work)) return false;
  play.coins -= WorkCosts;
  play.works.push(work);
  tonight(play).told.push({ raised: work });
  return true;
}

function endEvening(play) {
  tonight(play).ended = play.place || "sea";
  if (play.evening === Evenings) {
    play.stopped = "eighth";
    return;
  }
  play.evening++;
  play.left = StepsAnEvening;
  openEvening(play);
}

const knowsTheMorning = play => play.heard.includes(0);
