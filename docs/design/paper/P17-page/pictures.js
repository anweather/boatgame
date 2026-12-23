// The pictures behind the words: one at a time, each fading into the next and drifting a little, laid so that what matters in it (its middle, 0 to 1 across) stays in view on a tall screen; the circle round the fire, laid from two halves so that each guest who has come home sits in it; and the fire itself, drawn moving over the hearth.
const Pictures = (() => {
  const Wide = 16 / 9, Middle = { "home-far": 0.4, "home-fire": 0.33, farm: 0.62, pine: 0.4, yard: 0.5, "giant-sea": 0.32, "birds-sea": 0.62, "ship-day": 0.55, "ship-low": 0.48, "ship-evening": 0.58, "quay-hens": 0.71, "quay-bell": 0.71, "quay-seedlings": 0.71, "quay-boat": 0.71, "close-hens-wait": 0.34, "close-hens-sing": 0.34, "close-bell-wait": 0.34, "close-bell-sing": 0.34, "close-seedlings-wait": 0.34, "close-seedlings-sing": 0.34, "close-boat-wait": 0.34, "close-boat-sing": 0.34, "close-mender-look": 0.36 };
  const Hearth = { x: 0.5, y: 0.755, wide: 0.16, high: 0.42 };
  const holder = document.getElementById("pictures"), canvas = document.getElementById("flames"), stage = document.getElementById("stage");
  const pen = canvas.getContext("2d");
  let now = null, burning = false, sparks = [], look = null;

  const file = name => `pictures/${name}.webp`;
  const ready = names => Promise.all(names.map(n => { const i = new Image(); i.src = file(n); return i.decode().catch(() => null); }));

  const TurnSeconds = 9;

  function turned() {
    if (!look) return 0.5;
    const u = (performance.now() - look) / 1000 / TurnSeconds;
    if (u >= 1) look = null;
    const ease = v => { const k = Math.min(1, Math.max(0, v)); return k * k * (3 - 2 * k); };
    return u < 0.62 ? 0.12 + 0.76 * ease((u - 0.2) / 0.42) : 0.88 - 0.38 * ease((u - 0.62) / 0.38);
  }

  const lookRound = () => {
    if (stage.clientWidth / stage.clientHeight > 1.4) return 0;
    look = performance.now();
    return TurnSeconds;
  };

  function frame(middle) {
    const w = stage.clientWidth, h = stage.clientHeight, wide = Math.max(w, h * Wide), high = wide / Wide;
    return { wide, high, left: Math.min(0, Math.max(w - wide, w / 2 - wide * middle)), top: (h - high) * 0.4 };
  }

  function place(layer) {
    const f = frame(layer.middle);
    Object.assign(layer.box.style, { width: `${f.wide}px`, height: `${f.high}px`, left: `${f.left}px`, top: `${f.top}px` });
  }

  function lay(images, middle, seconds, drifts) {
    const box = document.createElement("div");
    box.className = drifts ? "picture drifts" : images.length > 1 ? "picture round" : "picture";
    box.style.transition = `opacity ${seconds}s ease-in-out`;
    images.forEach((name, i) => {
      const image = new Image();
      image.alt = "";
      image.src = file(name);
      if (i) image.className = "right-half";
      box.append(image);
    });
    const layer = { box, middle, key: images.join() }, old = now;
    now = layer;
    place(layer);
    Promise.all([...box.children].map(i => i.decode().catch(() => null))).then(() => {
      holder.append(box);
      requestAnimationFrame(() => requestAnimationFrame(() => box.classList.add("shown")));
      if (old) setTimeout(() => old.box.remove(), seconds * 1000 + 400);
    });
  }

  function show(name, seconds = 1.8, drifts = true) {
    burning = false;
    canvas.classList.remove("lit");
    stage.classList.toggle("by-the-fire", name.startsWith("close-"));
    if (now?.key !== name) lay([name], Middle[name] ?? 0.5, seconds, drifts);
  }

  function circle(state, home, seconds = 1.2) {
    const side = (near, far) => (home.includes(near) && home.includes(far) ? "all" : home.includes(near) ? "sitting" : home.includes(far) ? "floor" : "none");
    const images = [`circle-${state}-${side("hens", "bell")}`, `circle-${state}-${side("seedlings", "boat")}`];
    stage.classList.add("by-the-fire");
    canvas.classList.add("lit");
    if (!burning) {
      burning = true;
      requestAnimationFrame(burn);
    }
    if (now?.key !== images.join()) lay(images, 0.5, seconds, false);
  }

  function nothing(seconds = 3) {
    burning = false;
    canvas.classList.remove("lit");
    stage.classList.remove("by-the-fire");
    if (!now) return;
    const old = now;
    now = null;
    old.box.style.transition = `opacity ${seconds}s ease-in-out`;
    old.box.classList.remove("shown");
    setTimeout(() => old.box.remove(), seconds * 1000 + 400);
  }

  const wave = (t, k) => Math.sin(t * (2.1 + k * 0.37) + k * 2.4) * 0.5 + Math.sin(t * (4.7 + k * 0.61) + k * 5.1) * 0.32 + Math.sin(t * 9.3 + k * 1.7) * 0.18;

  function tongue(x, foot, wide, high, t, k, colour) {
    const lean = wave(t * 0.6, k + 9) * wide * 0.5, tall = high * (0.82 + 0.24 * wave(t, k)), side = wave(t * 1.3, k + 4) * wide * 0.16;
    pen.fillStyle = colour;
    pen.beginPath();
    pen.moveTo(x - wide * 0.36, foot);
    pen.lineTo(x - wide * 0.5, foot - tall * 0.26);
    pen.lineTo(x - wide * 0.26 + side, foot - tall * 0.58);
    pen.lineTo(x + lean, foot - tall);
    pen.lineTo(x + wide * 0.24 + side, foot - tall * 0.5);
    pen.lineTo(x + wide * 0.48, foot - tall * 0.22);
    pen.lineTo(x + wide * 0.34, foot);
    pen.fill();
  }

  function burn(ms) {
    if (!burning) return;
    if (look) holder.querySelectorAll(".round").forEach(box => { box.style.left = `${frame(turned()).left}px`; });
    const t = ms / 1000, f = frame(turned()), sharp = Math.min(2, window.devicePixelRatio || 1);
    const w = f.wide * Hearth.wide, h = f.wide / Wide * Hearth.high;
    if (canvas.width !== Math.round(w * sharp)) {
      canvas.width = Math.round(w * sharp);
      canvas.height = Math.round(h * sharp);
      Object.assign(canvas.style, { width: `${w}px`, height: `${h}px` });
    }
    Object.assign(canvas.style, { left: `${f.left + f.wide * Hearth.x - w / 2}px`, top: `${f.top + f.high * Hearth.y - h}px` });
    pen.setTransform(sharp, 0, 0, sharp, 0, 0);
    pen.clearRect(0, 0, w, h);
    const low = parseFloat(getComputedStyle(stage).getPropertyValue("--fire")) || 1, tall = h * 0.62 * low;
    const row = [[-0.27, 0.2, 0.5], [0.27, 0.2, 0.46], [-0.13, 0.26, 0.8], [0.14, 0.25, 0.74], [0.0, 0.3, 1]];
    row.forEach(([x, wide, high], k) => tongue(w * (0.5 + x), h * 0.985, w * wide * 1.25, tall * high, t, k, k < 2 ? "#c8431a" : k < 4 ? "#e0591c" : "#f07a22"));
    row.slice(2).forEach(([x, wide, high], k) => tongue(w * (0.5 + x * 0.8), h * 0.99, w * wide * 0.78, tall * high * 0.62, t * 1.15, k + 11, k < 2 ? "#f59a2c" : "#ffc24a"));
    tongue(w * 0.5, h * 0.99, w * 0.17, tall * 0.36, t * 1.3, 21, "#fff0b0");
    if (Math.random() < 0.09) sparks.push({ x: 0.5 + (Math.random() - 0.5) * 0.3, y: 0.55, up: 0.18 + Math.random() * 0.22, born: t, side: (Math.random() - 0.5) * 0.2 });
    sparks = sparks.filter(s => t - s.born < 1.9);
    for (const s of sparks) {
      const age = t - s.born;
      pen.fillStyle = `rgba(255, ${190 - age * 60 | 0}, 90, ${Math.max(0, 1 - age / 1.9)})`;
      pen.fillRect(w * (s.x + s.side * age + 0.02 * Math.sin(age * 7 + s.born)), h * (s.y - s.up * age), 2.2, 2.2);
    }
    requestAnimationFrame(burn);
  }

  window.addEventListener("resize", () => now && place(now));
  return { show, circle, lookRound, nothing, ready };
})();
