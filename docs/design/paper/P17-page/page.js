// The host: it takes a crew through its evenings, asks "Where to, and why?" before each sailing, reads the cards, brings the crew home to the fire, and at the end asks the three questions and opens the ship's book. The address's end chooses the play. Nothing is kept and nothing is sent: when the page is closed it is gone.
const $ = id => document.getElementById(id);
const stage = $("stage"), table = $("table"), words = $("words"), book = $("book"), ask = $("ask"), answer = $("answer");
const wait = seconds => new Promise(done => setTimeout(done, seconds * 1000));
const safe = text => { const d = document.createElement("div"); d.textContent = text; return d.innerHTML; };
let play = null, moored = "ship-low";

function say(html, more = "") {
  table.hidden = true;
  words.className = more;
  words.innerHTML = html;
  words.hidden = false;
}

const button = (label, id = "on") => `<button type="button" id="${id}">${label}</button>`;
const pressed = (...ids) => new Promise(done => ids.forEach(id => $(id)?.addEventListener("click", () => done(id), { once: true })));

async function read(picture, paragraphs, label, seconds) {
  Pictures.show(picture, seconds);
  say(paragraphs.map((p, i) => `<p class="card" style="animation-delay:${0.9 + i * 1.6}s">${p}</p>`).join("") + `<div class="choices late" style="animation-delay:${1.6 + paragraphs.length * 1.4}s">${button(label)}</div>`);
  await pressed("on");
}

async function begin() {
  Pictures.show("home-far", 2.5);
  say(`<h1>Your sea</h1><p class="small">One to three of you, round one screen. Dim the lamp and turn the sound up.</p>
    <form id="crew"><label for="names">Who is aboard?</label><input id="names" autocomplete="off" maxlength="80"><button type="submit" id="on">Come in</button></form>`, "title");
  const names = await new Promise(done => $("crew").addEventListener("submit", e => { e.preventDefault(); done($("names").value.trim()); }, { once: true }));
  Sounds.begin();
  play = newPlay(location.hash.slice(1).toLowerCase(), names);
  window.addEventListener("beforeunload", stay);
  Sounds.bed(["surf"], 3);
  Sounds.ready(["fire", "breath", "line-3-village"]);
  land(play);
  await read("home-fire", Cards.home, "Sit down");
  await home(true);
}

const stay = e => { if (!play.told) e.preventDefault(); };

async function home(firstTime) {
  Sounds.bed(["fire"], 2);
  if (!firstTime) {
    Pictures.show("home-far", 1.6);
    say("");
    await wait(3.4);
  }
  const lines = fire(play), sat = guestsWho(play, "home"), mayLeave = !firstTime && !lines.some(l => l.first);
  ask.hidden = false;
  say(`<div id="line"></div><div class="choices"><button type="button" id="on" class="quiet"${mayLeave ? "" : " hidden"}>Leave the fire</button></div>`, "singing");
  const up = pressed("on");
  up.then(Fire.leave);
  await Fire.song(lines, sat, $("line"));
  if ($("on").hidden) $("on").classList.add("arriving");
  $("on").hidden = false;
  $("on").classList.remove("quiet");
  await up;
  Sounds.bed(["surf"], 3);
}

const pips = play => Array.from({ length: StepsAnEvening }, (_, i) => `<i class="${i < play.left ? "" : "gone"}"></i>`).join("");
const coins = n => `<span class="coins" role="img" aria-label="${n} coins">${n > 6 ? `<b></b>&times;${n}` : "<b></b>".repeat(n)}</span>`;

function choosing() {
  const open = play.left ? ways(play) : [], here = play.place === "home";
  let to = null;
  words.hidden = true;
  table.hidden = false;
  Pictures.show(moored, 1.2, false);
  table.innerHTML = `<div id="chart"></div><aside>
    <p class="evening">The ${Ordinals[play.evening - 1]} evening</p>
    <div class="status"><p class="pips" role="img" aria-label="${play.left} steps left this evening">${pips(play)}</p>${coins(play.coins)}</div>
    <form id="sailing"${play.left ? "" : " hidden"}><label for="why">Where to, and why?</label><p id="to">&nbsp;</p><textarea id="why" rows="${Chart.kindNow() === "wide" ? 2 : 1}" maxlength="400"></textarea><button type="submit" id="go" disabled>Sail</button></form>
    <div class="works"><p>Your village (3 coins each)</p><div>${Object.keys(Works).map(w => `<button type="button" data-work="${w}" class="${play.works.includes(w) ? "raised" : ""}" ${here && play.coins >= WorkCosts && !play.works.includes(w) ? "" : "disabled"}>${Chart.drawWork(w, play.works.includes(w))}<span>${Works[w].replace(/^an? /, "")}</span></button>`).join("")}</div></div>
    <p class="leaving">${play.place ? `<button type="button" id="rest" class="quiet">Stay here tonight</button>` : ""}<button type="button" id="enough" class="quiet">Enough for tonight</button></p></aside>`;
  const chart = $("chart"), draw = () => {
    Chart.draw(chart, play, open, pick);
    if (to) Chart.mark(chart, to);
  };
  const pick = place => {
    to = place;
    Chart.mark(chart, to);
    $("to").textContent = to === "home" ? "Home" : to === "east" ? "East, off the chart" : Names[to];
    $("go").disabled = false;
    if (Chart.kindNow() === "wide") $("why").focus();
  };
  draw();
  window.onresize = draw;
  return new Promise(done => {
    const over = what => { window.onresize = null; done(what); };
    $("sailing").addEventListener("submit", e => { e.preventDefault(); if (to) over({ to, why: $("why").value.trim() }); });
    $("why").addEventListener("keydown", e => { if (e.key === "Enter" && !e.shiftKey) { e.preventDefault(); $("sailing").requestSubmit(); } });
    $("rest")?.addEventListener("click", () => over({ rest: true }));
    $("enough").addEventListener("click", e => {
      if (e.target.dataset.sure) return over({ enough: true });
      e.target.dataset.sure = "yes";
      e.target.textContent = "Yes, enough for tonight";
    });
    table.querySelectorAll("[data-work]").forEach(b => b.addEventListener("click", () => { if (raise(play, b.dataset.work)) over({ raised: true }); }));
  });
}

async function under(to, why) {
  const aboard = guestsWho(play, "aboard"), from = play.place === "home" ? 0 : play.place ? Steps[play.place] : play.out;
  const gone = sail(play, to, why);
  if (to === "east") return gone;
  table.classList.add("under-way");
  Sounds.bed(["sea", "creak"], 1.5);
  const humming = aboard.length ? aboard[tonight(play).sailings.length % aboard.length] : null;
  const hum = humming ? Sounds.once(`hum-${humming}`) : null;
  await Chart.move($("chart"), from, play, 1.5, wait);
  table.classList.remove("under-way");
  if (humming) {
    Pictures.show("ship-deck", 1.6);
    say(`<p class="card">Aboard, somebody is humming.</p><div class="choices late" style="animation-delay:4s">${button("Go on")}</div>`);
    await pressed("on");
    hum.cut();
  }
  return gone;
}

async function ashore() {
  const place = play.place, guest = whoWaits(play);
  if (guest) Pictures.ready([`quay-${guest}`]);
  Sounds.bed(["surf"], 2);
  if (place === "home") return home(false);
  if (place === "yard") {
    const planing = setTimeout(() => { planer = Sounds.once("line-3-planer"); }, 3200);
    let planer = null;
    await read("yard", Cards.yard, "Go on");
    clearTimeout(planing);
    planer?.cut();
    return;
  }
  if (!(place in LineAt)) return read(place, Cards[place], "Go on");
  await read(`${place}-sea`, Cards[place], "Go ashore");
  if (guest) return meet(guest);
  if (play.kind === "b") {
    Pictures.show(`${place}-quay`);
    say(`<div class="stone"><p>${Song[LineAt[place]].words}</p></div><div class="choices late" style="animation-delay:4s">${button("Go on")}</div>`, "reading");
    return pressed("on");
  }
}

async function meet(guest) {
  const { who, says } = Guests[guest];
  Pictures.show(`quay-${guest}`, 2);
  say(`<p class="card" style="animation-delay:.9s">${who}.</p><p class="card" style="animation-delay:2.6s">${says}</p><div class="choices late" style="animation-delay:5.5s">${button("Come aboard", "yes")}${button("No", "no")}</div>`, "meeting");
  if (await pressed("yes", "no") === "yes") return takeAboard(play, guest);
  words.innerHTML = `<form id="no-because"><label for="said">What do you say?</label><input id="said" autocomplete="off" maxlength="300"><button type="submit" id="on">Go on</button></form>`;
  $("said").focus();
  await new Promise(done => $("no-because").addEventListener("submit", e => { e.preventDefault(); done(); }, { once: true }));
  turnDown(play, guest, $("said").value.trim());
}

async function night() {
  const at = play.place;
  endEvening(play);
  if (play.stopped) return;
  Sounds.bed(at === "home" ? ["fire"] : at ? ["surf"] : ["sea", "creak"], 2);
  await read(at === "home" ? "home-night" : at ? "ship-moored" : "ship-night", [`The ${Ordinals[play.evening - 1]} evening.`], "Go on");
}

async function evenings() {
  while (!play.stopped) {
    ask.hidden = false;
    const chosen = await choosing();
    if (chosen.raised) continue;
    if (chosen.enough) {
      play.stopped = "enough";
      break;
    }
    if (chosen.rest) {
      await night();
      continue;
    }
    const gone = await under(chosen.to, chosen.why);
    if (play.stopped) break;
    if (gone.reached) await ashore();
    const canRaise = play.place === "home" && play.coins >= WorkCosts && play.works.length < 4;
    if (!play.left && !canRaise) await night();
  }
}

async function eastward() {
  const lines = knowsTheMorning(play) ? East.knowing : East.unknowing;
  ask.hidden = answer.hidden = true;
  Sounds.bed(["sea"], 3);
  say("", "slow");
  let shown = null;
  for (const [text, picture] of lines) {
    if (picture !== shown) Pictures.show(picture, 4);
    await wait(picture === shown ? 0.6 : 2.6);
    shown = picture;
    words.innerHTML = `<p class="card">${text}</p>`;
    await wait(5.4);
  }
  await wait(3);
  words.innerHTML = "";
  Pictures.nothing(6);
  Sounds.bed([], 6);
  await wait(9);
}

async function lastQuestions() {
  ask.hidden = answer.hidden = true;
  Sounds.bed(["fire"], 4);
  Pictures.nothing(2);
  for (const [i, question] of LastQuestions.entries()) {
    say(`<form id="last"><label for="reply">${question}</label><textarea id="reply" rows="3" maxlength="600"></textarea><button type="submit" id="on">${i < 2 ? "Go on" : "Open the ship's book"}</button></form>`, "asking");
    $("reply").focus();
    await new Promise(done => $("last").addEventListener("submit", e => { e.preventDefault(); done(); }, { once: true }));
    play.answers.push([question, $("reply").value.trim()]);
  }
}

const Stopped = { eighth: "The eighth evening ended.", east: "They sailed east.", enough: "They had had enough." };
const quoted = text => (text ? `“${text}”` : "(nothing said)");
const from = s => (s.to === "home" ? "Home" : s.to === "east" ? "East, off the chart" : `To ${Names[s.to]}`);

function told(event) {
  if (event.fire) return `At the fire: ${event.fire.map(l => Song[l].words).join(" / ")}.`;
  if (event.raised) return `Raised ${Works[event.raised]}.`;
  if (event.turnedDown) return `Turned down ${Guests[event.turnedDown].short}. ${quoted(event.said)}`;
  const s = event.sailing, aboard = s.aboard.length ? ` Aboard: ${s.aboard.map(g => Guests[g].short).join(", ")}.` : "";
  return `${from(s)}. ${quoted(s.why)}${s.reached || s.to === "east" ? "" : " Still at sea when the evening ended."}${aboard}`;
}

function entries() {
  return play.log.filter((e, i) => e.told.length || i < play.log.length - 1 || !play.stopped).map(e => {
    const lines = e.told.length ? e.told.map(told) : ["Stayed where they were."];
    if (e.asked) lines.push(`Asked what to do${e.asked > 1 ? `, ${e.asked} times` : ""}.`);
    return { title: `The ${Ordinals[e.evening - 1]} evening`, lines };
  });
}

function asText() {
  const day = new Date().toLocaleDateString("en-GB", { day: "numeric", month: "long", year: "numeric" });
  return [`The ship's book. ${day}. Aboard: ${play.crew || "(no names)"}. ${play.kind}`, ...entries().map(e => [e.title, ...e.lines.map(l => `- ${l}`)].join("\n")), `${Stopped[play.stopped]} Coins left: ${play.coins}.`, play.answers.map(([q, a]) => `${q}\n${quoted(a)}`).join("\n")].join("\n\n");
}

function openBook() {
  words.hidden = true;
  book.hidden = false;
  play.told = true;
  const day = new Date().toLocaleDateString("en-GB", { day: "numeric", month: "long", year: "numeric" });
  book.innerHTML = `<article><h1>The ship's book</h1><p class="day">${day}</p>${play.crew ? `<p class="hand">${safe(play.crew)}</p>` : ""}
    ${entries().map(e => `<h2>${e.title}</h2>${e.lines.map(l => `<p class="hand">${safe(l)}</p>`).join("")}`).join("")}
    <p class="hand end">${Stopped[play.stopped]}</p>${play.answers.map(([q, a]) => `<h2>${safe(q)}</h2><p class="hand">${safe(quoted(a))}</p>`).join("")}
    <p class="copying"><button type="button" id="copy">Copy it all</button><span id="copied" role="status"></span></p></article>`;
  $("copy").addEventListener("click", async () => {
    const text = asText();
    try {
      await navigator.clipboard.writeText(text);
    } catch {
      const t = document.createElement("textarea");
      t.value = text;
      book.append(t);
      t.select();
      document.execCommand("copy");
      t.remove();
    }
    $("copied").textContent = "Copied. Paste it to a friend.";
  });
}

ask.addEventListener("click", () => {
  tonight(play).asked++;
  answer.textContent = Asked;
  answer.hidden = false;
  clearTimeout(ask.fades);
  ask.fades = setTimeout(() => { answer.hidden = true; }, 6000);
});

(async () => {
  await begin();
  await evenings();
  if (play.stopped === "east") await eastward();
  await lastQuestions();
  openBook();
})();
