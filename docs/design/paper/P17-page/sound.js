// The page's sounds, played by the browser's own mixer: the clips come in as scripts (sounds/*.js, each calling keepSound), since a page opened from a folder may not read files. A bed (the fire, the sea, the shore) goes round by laying its end over its beginning; a clip is played once and can be cut short. Every loudness is already in the files.
const Sounds = (() => {
  const Clips = ["breath", "line-1-village", "line-2-village", "line-3-village", "line-4-village", "line-3-planer", "line-4-hens", "line-4-hens-village", "line-2-bell", "line-2-bell-village", "line-1-seedlings", "line-1-seedlings-village", "line-1-boat", "line-1-boat-village", "line-1-both", "line-1-both-village", "hum-hens", "hum-bell", "hum-seedlings", "hum-boat", "fire", "sea", "surf", "creak"];
  const Overlap = 4, coded = {}, made = {}, beds = {};
  let mixer = null, out = null;

  window.keepSound = (name, text) => { coded[name] = text; };
  for (const name of Clips) {
    const script = document.createElement("script");
    script.src = `sounds/${name}.js`;
    document.head.append(script);
  }

  function begin() {
    if (!mixer) {
      mixer = new (window.AudioContext || window.webkitAudioContext)();
      out = mixer.createGain();
      out.connect(mixer.destination);
    }
    if (mixer.state === "suspended") mixer.resume();
  }

  function clip(name) {
    if (!coded[name] || !mixer) return Promise.resolve(null);
    made[name] ??= mixer.decodeAudioData(Uint8Array.from(atob(coded[name]), c => c.charCodeAt(0)).buffer).catch(() => null);
    return made[name];
  }

  function lay(buffer, bed, when) {
    const source = mixer.createBufferSource(), level = mixer.createGain(), whole = buffer.duration;
    source.buffer = buffer;
    const rise = Float32Array.from({ length: 33 }, (_, i) => Math.sin(i / 32 * Math.PI / 2)), fall = Float32Array.from(rise).reverse();
    level.gain.setValueCurveAtTime(rise, when, Overlap);
    level.gain.setValueCurveAtTime(fall, when + whole - Overlap, Overlap);
    source.connect(level).connect(bed.level);
    source.start(when);
    bed.sources.push(source);
    if (bed.sources.length > 3) bed.sources.shift();
    bed.again = setTimeout(() => lay(buffer, bed, when + whole - Overlap), Math.max(0, (when + whole - Overlap - 2 - mixer.currentTime) * 1000));
  }

  async function bed(names, seconds = 1.6) {
    if (!mixer) return;
    for (const name of Object.keys(beds)) {
      if (names.includes(name)) continue;
      const old = beds[name];
      delete beds[name];
      old.level.gain.cancelScheduledValues(mixer.currentTime);
      old.level.gain.setTargetAtTime(0, mixer.currentTime, seconds / 4);
      clearTimeout(old.again);
      setTimeout(() => old.sources.forEach(s => s.stop()), seconds * 1500);
    }
    for (const name of names) {
      if (beds[name]) continue;
      const mine = beds[name] = { level: mixer.createGain(), sources: [], again: 0 };
      mine.level.gain.value = 0;
      mine.level.gain.setTargetAtTime(1, mixer.currentTime, seconds / 3);
      mine.level.connect(out);
      const buffer = await clip(name);
      if (buffer && beds[name] === mine) lay(buffer, mine, mixer.currentTime + 0.02);
    }
  }

  function once(name) {
    const level = mixer ? mixer.createGain() : null;
    let source = null, cut = false;
    if (level) {
      level.connect(out);
      clip(name).then(buffer => {
        if (!buffer || cut) return;
        source = mixer.createBufferSource();
        source.buffer = buffer;
        source.connect(level);
        source.start();
      });
    }
    return {
      cut() {
        cut = true;
        if (!source) return;
        level.gain.setTargetAtTime(0, mixer.currentTime, 0.25);
        source.stop(mixer.currentTime + 1.5);
      },
    };
  }

  const ready = names => Promise.all(names.filter(Boolean).map(clip));
  return { begin, bed, once, ready, get out() { return out; }, get mixer() { return mixer; } };
})();
