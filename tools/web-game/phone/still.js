// Laid in the page after hooks.js when a picture is to be the same twice: the page's clock, its timers, its frames and its chance stand still until pump() moves them on, a thirtieth of a second at a time, and each step waits for the raft's sums to come back. pump('timers') lets what loads go on without a frame.
(() => {
  const real = { frame: requestAnimationFrame.bind(window), timer: setTimeout.bind(window) }, own = (window.held = { now: 1e6, timers: [], frames: [], seed: 1, ids: 1 });
  performance.now = () => own.now;
  Date.now = () => 1.7e12 + own.now;
  Math.random = () => {
    own.seed = (own.seed + 0x6d2b79f5) | 0;
    let t = Math.imul(own.seed ^ (own.seed >>> 15), 1 | own.seed);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
  window.setTimeout = (f, ms = 0) => (own.timers.push({ id: own.ids, at: own.now + (ms || 0), f }), own.ids++);
  window.clearTimeout = (id) => (own.timers = own.timers.filter((t) => t.id !== id));
  window.requestAnimationFrame = (f) => (own.frames.push(f), own.ids++);
  const breathes = () => new Promise((r) => real.timer(r, 0));
  window.pump = async (what = 'frames', by = 1000 / 30) => {
    if (what === 'frames') own.now += by;
    const due = own.timers.filter((t) => what === 'timers' || t.at <= own.now);
    own.timers = own.timers.filter((t) => !due.includes(t));
    due.sort((a, b) => a.at - b.at || a.id - b.id).forEach((t) => t.f());
    if (what === 'frames') own.frames.splice(0).forEach((f) => f(own.now));
    for (let i = 0; i < 400 && window.walk?.voyage?.waits && what === 'frames'; i++) await breathes();
    await breathes();
  };
  window.goes = async (place, more = 45, steps = false) => {
    const { through } = window;
    let there = false;
    through.goes(place).then(() => (there = true));
    for (let i = 0; i < 600 && !there; i++) await window.pump();
    for (let i = 0; i < more; i++) {
      if (steps) through.step();
      await window.pump();
    }
  };
  window.settles = async () => {
    own.now = 2e6;
    own.seed = 7;
    window.walk.voyage.last = own.now;
    window.walk.voyage.began = own.now;
  };
})();
