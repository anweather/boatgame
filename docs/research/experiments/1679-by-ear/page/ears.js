// What each ear gets: a sound at a bearing off the nose heard three ways (now: the game's plain pan; made: ears made from numbers; measured: the browser's own measured ears), and the wind, one loop an ear, its loudness by the angle; the numbers are the lecture's (docs/research/videos/notes/sound-2026-12-23-mit-how-ears-place-a-sound.md).
(function (root) {
  const HeadRadius = 0.0875, SoundSpeed = 343, Smooth = 0.012;
  const Shelves = [{ hz: 500, db: 7 }, { hz: 2600, db: 13.5 }], LagHeardAt = 500;
  const AsternHz = 3000, AsternDb = 10, WindAsternHz = 1200, WindAsternDb = 6, WindAsternSofterDb = 2.5;
  const Even = { surf: { now: 1, made: 0.893, measured: 1.01 }, bell: { now: 1, made: 0.768, measured: 0.646 } };
  const gain = (db) => 10 ** (db / 20);
  const radians = (deg) => (deg * Math.PI) / 180;

  function shelfLag(hz, db, at, rate) {
    if (db === 0) return 0;
    const A = 10 ** (db / 40), w = (2 * Math.PI * hz) / rate, c = Math.cos(w), q = Math.sqrt(A) * Math.sin(w) * Math.SQRT2;
    const b = [A * (A + 1 + (A - 1) * c + q), -2 * A * (A - 1 + (A + 1) * c), A * (A + 1 + (A - 1) * c - q)];
    const a = [A + 1 - (A - 1) * c + q, 2 * (A - 1 - (A + 1) * c), A + 1 - (A - 1) * c - q];
    const t = (2 * Math.PI * at) / rate;
    const phase = (k) => Math.atan2(-k[1] * Math.sin(t) - k[2] * Math.sin(2 * t), k[0] + k[1] * Math.cos(t) + k[2] * Math.cos(2 * t));
    return -(phase(b) - phase(a)) / (2 * Math.PI * at);
  }

  function sums(deg) {
    const side = Math.abs(Math.sin(radians(deg)));
    return { side, right: Math.sin(radians(deg)) > 0, lag: (HeadRadius / SoundSpeed) * (Math.asin(side) + side), behind: (1 - Math.cos(radians(deg))) / 2 };
  }

  function put(ctx, param, value, snap) {
    if (snap) {
      param.cancelScheduledValues(0);
      param.setValueAtTime(value, ctx.currentTime);
    } else param.setTargetAtTime(value, ctx.currentTime, Smooth);
  }

  function shelf(ctx, hz) {
    const f = ctx.createBiquadFilter();
    f.type = 'highshelf';
    f.frequency.value = hz;
    f.gain.value = 0;
    return f;
  }

  function chained(...nodes) {
    nodes.reduce((a, b) => (a.connect(b), b));
    return nodes[nodes.length - 1];
  }

  function panned(ctx, model) {
    const p = ctx.createPanner();
    p.panningModel = model;
    p.rolloffFactor = 0;
    return {
      input: p, output: p,
      face(deg, snap) {
        put(ctx, p.positionX, Math.sin(radians(deg)), snap);
        put(ctx, p.positionY, 0, snap);
        put(ctx, p.positionZ, -Math.cos(radians(deg)), snap);
      },
    };
  }

  function made(ctx) {
    const input = shelf(ctx, AsternHz), output = ctx.createChannelMerger(2);
    const ears = [0, 1].map((ear) => {
      const late = ctx.createDelay(0.01), shades = Shelves.map((s) => shelf(ctx, s.hz));
      chained(input, late, ...shades).connect(output, 0, ear);
      return { late, shades };
    });
    return {
      input, output,
      face(deg, snap) {
        const s = sums(deg);
        put(ctx, input.gain, -AsternDb * s.behind, snap);
        ears.forEach(({ late, shades }, ear) => {
          const far = (ear === 1) !== s.right ? s.side : 0;
          const taken = Shelves.reduce((t, k) => t + shelfLag(k.hz, -k.db * far, LagHeardAt, ctx.sampleRate), 0);
          put(ctx, late.delayTime, far > 0 ? Math.max(0, s.lag - taken) : 0, snap);
          shades.forEach((f, i) => put(ctx, f.gain, -Shelves[i].db * far, snap));
        });
      },
    };
  }

  function windy(ctx, apart, louder) {
    const input = ctx.createChannelSplitter(2), output = ctx.createChannelMerger(2);
    const ears = [0, 1].map((ear) => {
      const loud = ctx.createGain(), dull = shelf(ctx, WindAsternHz);
      input.connect(loud, ear);
      chained(loud, dull).connect(output, 0, ear);
      return { loud, dull };
    });
    return {
      input, output,
      face(deg, snap) {
        const s = sums(deg), lean = (Math.sin(radians(deg)) * apart * (louder === 'away' ? -1 : 1)) / 2;
        ears.forEach(({ loud, dull }, ear) => {
          put(ctx, loud.gain, gain((ear ? lean : -lean) - WindAsternSofterDb * s.behind), snap);
          put(ctx, dull.gain, -WindAsternDb * s.behind, snap);
        });
      },
    };
  }

  function heard(ctx, way, sound) {
    const v = way === 'made' ? made(ctx) : panned(ctx, way === 'measured' ? 'HRTF' : 'equalpower');
    const even = ctx.createGain();
    even.gain.value = Even[sound][way];
    v.output.connect(even);
    return { ...v, output: even };
  }

  function twice(ctx, loop, gusts, gustsPerSecond) {
    const n = loop.length, x = loop.getChannelData(0), out = ctx.createBuffer(2, n, loop.sampleRate);
    for (let ear = 0; ear < 2; ear++) {
      const y = out.getChannelData(ear), from = ear ? n >> 1 : 0;
      for (let i = 0; i < n; i++) {
        const p = (i / loop.sampleRate) * gustsPerSecond, k = Math.floor(p), u = p - k;
        y[i] = 0.25 * x[(i + from) % n] * (gusts[k % gusts.length] * (1 - u) + gusts[(k + 1) % gusts.length] * u);
      }
    }
    return out;
  }

  function played(ctx, voice, buffer, deg, from, into) {
    const source = ctx.createBufferSource(), fade = ctx.createGain(), t = ctx.currentTime;
    source.buffer = buffer;
    source.loop = true;
    source.connect(voice.input);
    voice.face(deg, true);
    voice.output.connect(fade).connect(into);
    fade.gain.setValueAtTime(0, t);
    fade.gain.linearRampToValueAtTime(1, t + 0.12);
    source.start(t, from);
    return {
      face: (d) => voice.face(d, false),
      stop() {
        const now = ctx.currentTime;
        fade.gain.cancelScheduledValues(now);
        fade.gain.setTargetAtTime(0, now, 0.05);
        source.stop(now + 0.4);
        source.onended = () => fade.disconnect();
      },
    };
  }

  root.Ears = { heard, windy, twice, played, sums, Even };
})(typeof window === 'undefined' ? globalThis : window);
