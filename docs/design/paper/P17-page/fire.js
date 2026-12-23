// The song at the village's fire, line by line, as rules.js says it can be sung tonight. A line the crew has is sung, its words appearing as they are sung. A line it has not got: the singers draw breath, and stop; only the fire; the oldest of them looks up at you; four slow breaths; then the next line. A line somebody has brought is first sung by them alone, close to, in their own voice; from the next evening the village sings it with them.
const Fire = (() => {
  const Breath = 4.7, Breaths = 4, stage = document.getElementById("stage");
  let running = null;

  const pause = (run, seconds) => new Promise(done => {
    if (run.left) return done();
    run.wakes.add(done);
    setTimeout(() => { run.wakes.delete(done); done(); }, seconds * 1000);
  });

  function sungWords(line, holder) {
    const p = document.createElement("p");
    p.className = "sung";
    for (const [text, at] of Song[line].sung) {
      const s = document.createElement("span");
      s.textContent = text;
      s.style.transitionDelay = `${Math.max(0, at - 0.1)}s`;
      p.append(s);
    }
    holder.replaceChildren(p);
    requestAnimationFrame(() => requestAnimationFrame(() => p.classList.add("sounding")));
    return p;
  }

  async function sing(run, part, home, holder) {
    const { line, clip, voices, first } = part;
    stage.dataset.fire = "song";
    if (voices.length && first) {
      Pictures.circle("hush", home, 1.4);
      await pause(run, 1.8);
      Pictures.show(`close-${voices[0]}-wait`, 2.6, false);
      stage.dataset.fire = "guest";
      await pause(run, 4.2);
    }
    if (run.left) return;
    const playing = Sounds.once(clip), words = sungWords(line, holder), ends = Song[line].ends;
    run.cut = () => playing.cut();
    if (voices.length) {
      await pause(run, first ? 0.5 : 0.1);
      Pictures.show(`close-${voices[0]}-sing`, first ? 0.7 : 1.4, false);
      if (voices.length > 1) {
        await pause(run, ends / 2);
        if (!run.left) Pictures.show(`close-${voices[1]}-sing`, 1.6, false);
        await pause(run, ends / 2 - 0.4);
      } else {
        await pause(run, ends - 0.4);
      }
      if (run.left) return;
      Pictures.show(`close-${voices.at(-1)}-wait`, 1.2, false);
      words.classList.add("gone");
      await pause(run, first ? 3.6 : 1.2);
    } else {
      Pictures.circle("sing", home, 0.9);
      await pause(run, ends + 0.3);
      words.classList.add("gone");
      await pause(run, 0.7);
    }
    run.cut = null;
  }

  async function silence(run, home, holder, before) {
    holder.replaceChildren();
    if (!before) Pictures.circle("sing", home, 1);
    const drawn = Sounds.once("breath");
    run.cut = () => drawn.cut();
    await pause(run, 1.15);
    run.cut = null;
    if (run.left) return;
    stage.dataset.fire = "silence";
    Pictures.circle("hush", home, 0.7);
    await pause(run, Breath);
    if (run.left) return;
    Pictures.circle("look", home, 1.1);
    await pause(run, Breath);
    if (run.left) return;
    if (!before) Pictures.show("close-mender-look", 2.4, false);
    await pause(run, Breath * (Breaths - 2) - 1.1);
    if (run.left) return;
    Pictures.circle("hush", home, 1.1);
    await pause(run, 1.1);
  }

  async function song(lines, home, holder) {
    const run = running = { left: false, wakes: new Set(), cut: null };
    Sounds.ready(lines.map(l => l.clip));
    Pictures.ready(["close-mender-look", ...lines.flatMap(l => l.voices).flatMap(v => [`close-${v}-wait`, `close-${v}-sing`])]);
    const looking = home.length ? Pictures.lookRound() : 0;
    Pictures.circle("hush", home, 2.4);
    await pause(run, Math.max(4.5, looking + 0.6));
    let before = false;
    for (const part of lines) {
      if (run.left) break;
      if (part.clip) await sing(run, part, home, holder);
      else await silence(run, home, holder, before);
      before = !part.clip;
    }
    stage.dataset.fire = "";
    if (run.left) return;
    Pictures.circle("hush", home, 1.6);
    await pause(run, 3.2);
  }

  function leave() {
    if (!running) return;
    running.left = true;
    running.cut?.();
    running.wakes.forEach(w => w());
    stage.dataset.fire = "";
  }

  return { song, leave };
})();
