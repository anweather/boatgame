// The crew's chart in the hand of the game's own: bark cloth with its toothed border, dark ink, small capitals, the way sailed a pale wash with red dots. The same sea is laid out twice, wide and tall, so that it can be read on a phone. It draws the play as it stands, lets a place be picked, and moves the ship a step at a time.
const Chart = (() => {
  const Seas = {
    wide: { size: [1123, 794], letters: 31, places: { home: [500, 400], farm: [430, 300], hermit: [650, 385], pine: [470, 500], yard: [380, 560], ships: [690, 170], fire: [210, 480], giant: [180, 190], birds: [660, 680], east: [1012, 412] }, star: [985, 150, 58] },
    tall: { size: [620, 760], letters: 27, places: { home: [318, 372], farm: [262, 268], hermit: [468, 352], pine: [330, 474], yard: [212, 566], ships: [440, 150], fire: [104, 436], giant: [122, 160], birds: [420, 640], east: [560, 440] }, star: [532, 676, 38] },
  };
  const Lettered = { home: ["home"], farm: ["a farm"], hermit: ["a hermit"], pine: ["a pine wood"], yard: ["the yard's city"], ships: ["the city of", "lashed ships"], fire: ["the city of fire"], giant: ["the city on", "the giant"], birds: ["the city of birds"], east: ["east"] };
  const Ink = "#33241a", Red = "#93331f", Sizes = { home: 27, farm: 16, hermit: 14, pine: 17 };
  const seeded = seed => () => (seed = (seed * 16807) % 2147483647) / 2147483647;

  const kindNow = () => (window.innerWidth > window.innerHeight ? "wide" : "tall");

  function shore(x, y, r, seed) {
    const chance = seeded(seed), points = [];
    for (let i = 0; i < 15; i++) {
      const a = i / 15 * Math.PI * 2, far = r * (0.82 + 0.36 * chance());
      points.push(`${(x + Math.cos(a) * far * 1.3).toFixed(1)},${(y + Math.sin(a) * far * 0.8).toFixed(1)}`);
    }
    return points.join(" ");
  }

  const line = (d, more = "") => `<path d="${d}" fill="none" stroke="${Ink}" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" ${more}/>`;
  const tree = (x, y) => line(`M${x} ${y}v-13m-5 6l5 -9l5 9m-8.5 -4l3.5 -7l3.5 7`);
  const hut = (x, y, s = 1) => `<path d="M${x - 6 * s} ${y}v${-5 * s}h${12 * s}v${5 * s}z" fill="${Ink}"/><path d="M${x - 9 * s} ${y - 4.5 * s}L${x} ${y - 13 * s}L${x + 9 * s} ${y - 4.5 * s}z" fill="${Ink}"/>`;

  const Marks = {
    home: (x, y) => hut(x - 15, y + 6) + hut(x + 1, y + 2, 1.15) + hut(x + 17, y + 7),
    farm: (x, y) => hut(x - 5, y + 4, 0.9) + line(`M${x + 6} ${y + 5}h10M${x + 6} ${y + 1}h10M${x + 6} ${y - 3}h10`),
    hermit: (x, y) => hut(x, y + 5, 0.9),
    pine: (x, y) => tree(x - 9, y + 7) + tree(x + 1, y + 4) + tree(x + 11, y + 8),
    yard: (x, y) => line(`M${x - 20} ${y + 8}h40M${x - 16} ${y + 8}q2 -14 -4 -20M${x + 14} ${y + 8}l6 -22m0 0l5 22m-5 -22l-18 6`),
    ships: (x, y) => [-18, 0, 18].map((d, i) => line(`M${x + d - 9} ${y + 3 + i % 2 * 4}q9 8 18 0M${x + d} ${y + 5 + i % 2 * 4}v-24m-5 7h10`)).join(""),
    fire: (x, y) => line(`M${x - 25} ${y + 10}L${x - 6} ${y - 14}h12L${x + 25} ${y + 10}M${x - 13} ${y - 3}h26M${x - 19} ${y + 4}h38`) + `<path d="M${x - 3} ${y - 16}q-5 -8 1 -13q-1 6 4 6q5 -4 1 -10q10 8 2 17z" fill="${Red}"/>`,
    giant: (x, y) => line(`M${x - 28} ${y + 10}q-4 -14 9 -17q16 -5 24 4q16 -3 25 13z`) + line(`M${x - 18} ${y + 1}q4 -4 9 0q-5 3 -9 0`) + hut(x + 13, y + 2, 0.55) + hut(x + 3, y - 5, 0.5),
    birds: (x, y) => line(`M${x - 24} ${y + 12}l3 -26l9 -5l8 4l9 -8l11 7l3 28`) + line(`M${x - 13} ${y - 5}h3M${x - 2} ${y - 6}h3M${x + 8} ${y - 7}h3M${x - 10} ${y + 4}h3M${x + 1} ${y + 3}h3M${x + 11} ${y + 3}h3`) + line(`M${x - 35} ${y - 24}q4 -4 7 0q3 -4 7 0M${x + 26} ${y - 30}q4 -4 7 0q3 -4 7 0`),
    east: (x, y) => line(`M${x - 28} ${y}h54m-13 -9l13 9l-13 9`, 'class="arrow"'),
  };

  const Folk = {
    hens: (x, y) => person(x, y) + `<path d="M${x + 6} ${y - 7}h11l-2 6h-7z" fill="${Ink}"/>` + line(`M${x + 8} ${y - 8}l1 -4M${x + 12} ${y - 8}l0 -5M${x + 15} ${y - 8}l1 -3`),
    bell: (x, y) => person(x, y, 0.8) + `<path d="M${x + 7} ${y}q3 -2 3 -9q3 -3 6 0q0 7 3 9z" fill="${Ink}"/>`,
    seedlings: (x, y) => person(x, y) + line(`M${x + 5} ${y - 8}h14M${x + 7} ${y - 9}v-5M${x + 11} ${y - 9}v-6M${x + 15} ${y - 9}v-5`),
    boat: (x, y) => person(x, y) + line(`M${x + 7} ${y}v-17m-3 0h9`),
  };

  function person(x, y, s = 1) {
    return `<circle cx="${x}" cy="${y - 18 * s}" r="${3.6 * s}" fill="${Ink}"/><path d="M${x - 5.5 * s} ${y}L${x - 1.5 * s} ${y - 14 * s}h${3 * s}L${x + 5.5 * s} ${y}z" fill="${Ink}"/>`;
  }

  const WorkMarks = {
    smokehouse: hut(26, 40, 1.9) + line("M27 14q-7 -5 0 -9q6 -4 0 -8"),
    loom: hut(17, 40, 1.4) + line("M36 40v-24h17v24M36 19h17M39 19v17M42 19v17M45 19v17M48 19v17"),
    headland: line("M4 42q14 -4 20 -16h16q4 12 18 16") + `<path d="M27 25q-6 -9 2 -17q-1 7 4 8q3 -4 1 -9q10 9 3 18z" fill="${Red}"/>`,
    long: `<path d="M8 40v-11h46v11z" fill="${Ink}"/><path d="M3 30L12 15h38L59 30z" fill="${Ink}"/>`,
  };

  const drawWork = (work, raised) => `<svg viewBox="0 -6 62 50" aria-hidden="true">${raised ? WorkMarks[work] : ""}</svg>`;

  function between(at, place, share) {
    return [at.home[0] + (at[place][0] - at.home[0]) * share, at.home[1] + (at[place][1] - at.home[1]) * share];
  }

  function shipAt(at, play) {
    if (play.place === "home") return [at.home[0] + 52, at.home[1] - 26];
    if (!play.place) return between(at, play.toward, play.out / Steps[play.toward]);
    const [x, y] = at[play.place], far = Math.hypot(x - at.home[0], y - at.home[1]);
    return between(at, play.place, 1 - Math.min(56, far * 0.45) / far);
  }

  function ship(aboard) {
    const folk = aboard.map((g, i) => Folk[g](-14 + i * 25, -46)).join("");
    return `<path d="M-23 -4q23 16 46 0l-5 13h-34z" fill="${Red}"/><path d="M-1.5 -5v-32h3v32z" fill="${Red}"/><path d="M4 -35q18 12 0 26z" fill="#efe3c6" stroke="${Red}" stroke-width="1.8"/><path d="M-4 -31q-15 11 0 22z" fill="#efe3c6" stroke="${Red}" stroke-width="1.8"/>${folk}`;
  }

  function border([w, h]) {
    const teeth = [], step = 17;
    for (let x = 14; x < w - 24; x += step) teeth.push(`M${x} 14l${step / 2} 11l${step / 2} -11zM${x} ${h - 14}l${step / 2} -11l${step / 2} 11z`);
    for (let y = 14; y < h - 24; y += step) teeth.push(`M14 ${y}l11 ${step / 2}l-11 ${step / 2}zM${w - 14} ${y}l-11 ${step / 2}l11 ${step / 2}z`);
    return `<path d="${teeth.join("")}" fill="#66492f"/><rect x="11" y="11" width="${w - 22}" height="${h - 22}" fill="none" stroke="#4b3423" stroke-width="2"/><rect x="27" y="27" width="${w - 54}" height="${h - 54}" fill="none" stroke="#4b3423" stroke-width="2"/>`;
  }

  function star([x, y, r]) {
    const ray = (a, long, wide, colour) => `<path transform="translate(${x} ${y}) rotate(${a})" d="M0 ${-long}L${wide} 0H${-wide}z" fill="${colour}"/>`;
    return [45, 135, 225, 315].map(a => ray(a, r * 0.55, r * 0.1, "#4b3423")).join("") + [90, 180, 270].map(a => ray(a, r, r * 0.12, Ink)).join("") + ray(0, r, r * 0.12, Red);
  }

  function draw(holder, play, open, pick) {
    const kind = kindNow(), sea = Seas[kind], at = sea.places, [w, h] = sea.size, sailed = new Set(play.log.flatMap(e => e.sailings).filter(s => s.to !== "east").map(s => (s.to === "home" ? s.from : s.to)).filter(Boolean));
    const lanes = Object.keys(Steps).filter(p => p !== "home").map(p => {
      const [x, y] = at[p], d = `M${at.home[0]} ${at.home[1]}L${x} ${y}`;
      const rounds = Array.from({ length: Steps[p] - 1 }, (_, i) => between(at, p, (i + 1) / Steps[p])).map(([a, b]) => `<circle cx="${a}" cy="${b}" r="6" fill="#d9bd8c" stroke="${Ink}" stroke-width="1.6"/>`).join("");
      const wash = sailed.has(p) ? `<path d="${d}" stroke="#efe4cb" stroke-opacity=".55" stroke-width="26" stroke-linecap="round"/><path d="${d}" stroke="${Red}" stroke-width="3" stroke-linecap="round" stroke-dasharray="0.1 9"/>` : `<path d="${d}" stroke="${Ink}" stroke-opacity=".5" stroke-width="1.5" stroke-dasharray="2 7"/>`;
      return wash + rounds;
    }).join("");
    const lands = Object.entries(at).map(([p, [x, y]], i) => {
      const can = open.includes(p), size = Sizes[p] || 32, below = p === "ships" || p === "giant" ? -size - 12 - (Lettered[p].length - 1) * sea.letters * 0.86 : size + sea.letters * 0.62;
      const side = kind === "tall" && (p === "fire" || p === "giant") ? "start" : "middle", tx = side === "start" ? 38 : p === "home" ? x + 62 : x, ty = p === "home" ? y + 34 : p === "east" ? y - 20 : p === "farm" ? y - 26 : y + below;
      const text = Lettered[p].map((words, n) => `<tspan x="${tx}" dy="${n ? sea.letters * 0.86 : 0}">${words}</tspan>`).join("");
      return `<g class="land${can ? " open" : ""}" data-place="${p}" ${can ? `tabindex="0" role="button" aria-label="${Names[p]}"` : ""}>
        <circle class="reach" cx="${x}" cy="${y}" r="${p === "east" ? 40 : 38}" fill="transparent"/>
        ${p === "east" ? "" : `<polygon points="${shore(x, y, size, 71 + i * 37)}" fill="${p === "home" ? "#c9b27a" : "#c9a873"}" stroke="${Ink}" stroke-width="1.8" stroke-linejoin="round"/>`}
        ${Marks[p](x, y)}
        <text x="${tx}" y="${ty}" text-anchor="${side}" font-size="${p === "home" ? sea.letters * 1.15 : sea.letters}" fill="${p === "home" ? Red : Ink}">${text}</text></g>`;
    }).join("");
    const settled = guestsWho(play, "home").map((g, i) => Folk[g](at.home[0] - 62 + (i % 2) * 28 - (i > 1 ? 6 : 0), at.home[1] + 24 + (i > 1 ? 28 : 0))).join("");
    const [sx, sy] = shipAt(at, play);
    holder.innerHTML = `<svg viewBox="0 0 ${w} ${h}" class="chart ${kind}" role="group" aria-label="Your sea">
      <image href="pictures/cloth.webp" width="${w}" height="${h}" preserveAspectRatio="xMidYMid slice"/>${border(sea.size)}${star(sea.star)}
      ${kind === "wide" ? `<text x="48" y="74" font-size="45" fill="${Ink}">Your sea</text>` : ""}
      ${lanes}${lands}${settled}<g id="ship" transform="translate(${sx} ${sy})">${ship(guestsWho(play, "aboard"))}</g></svg>`;
    holder.querySelectorAll(".land.open").forEach(g => {
      const choose = () => pick(g.dataset.place);
      g.addEventListener("click", choose);
      g.addEventListener("keydown", e => { if (e.key === "Enter" || e.key === " ") { e.preventDefault(); choose(); } });
    });
  }

  const mark = (holder, place) => holder.querySelectorAll(".land").forEach(g => g.classList.toggle("picked", g.dataset.place === place));

  function move(holder, from, after, seconds, wait) {
    const at = Seas[holder.querySelector("svg").classList.contains("wide") ? "wide" : "tall"].places, token = holder.querySelector("#ship"), spoke = after.toward, way = Math.sign(after.out - from);
    return (async () => {
      for (let step = from; step !== after.out; step += way) {
        const a = between(at, spoke, step / Steps[spoke]), b = between(at, spoke, (step + way) / Steps[spoke]), begins = performance.now();
        await new Promise(done => {
          const go = () => {
            const u = Math.min(1, (performance.now() - begins) / seconds / 1000), k = u * u * (3 - 2 * u);
            token.setAttribute("transform", `translate(${a[0] + (b[0] - a[0]) * k} ${a[1] + (b[1] - a[1]) * k + Math.sin(u * Math.PI * 3) * 1.5}) rotate(${Math.sin(u * Math.PI * 4) * 2})`);
            if (u < 1) requestAnimationFrame(go);
            else done();
          };
          requestAnimationFrame(go);
        });
        await wait(0.25);
      }
    })();
  }

  return { draw, mark, move, drawWork, kindNow };
})();
