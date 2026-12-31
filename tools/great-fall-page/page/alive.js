const vector = ([x, y, z]) => game.Vector3$.make_Single_Single_Single(x, y, z);

function living(told) {
  const life = game.RiverLife$.fresh(), piece = game.RiverPieces_Piece$.fresh(), room = gl.createBuffer(), order = gl.createBuffer();
  for (const [home, hides, up, own, size] of told.trout) life.trout.push(Object.assign(game.RiverTrout$.fresh(), { home: vector(home), hides: vector(hides), up: vector(up), own, size }));
  for (const [sits, dives, own] of told.frogs) life.frogs.push(Object.assign(game.RiverFrog$.fresh(), { sits: vector(sits), dives: vector(dives), own }));
  for (const name of ['perches', 'pools', 'stands']) life[name].push(...told[name].map(vector));
  const a = layout(room, order, [[3, gl.FLOAT, false], [3, gl.FLOAT, false], [4, gl.FLOAT, false], [4, gl.FLOAT, false]], 56);
  return {
    told: life,
    step: (seconds, at) => life.Step(seconds, vector(at)),
    draw(eye) {
      piece.Empty();
      game.RiverLifeShape$.Seen(piece, life, vector(eye));
      if (!piece.tris.length) return;
      const all = new Float32Array(piece.at.length * 14);
      for (let k = 0; k < piece.at.length; k++) {
        const p = piece.at[k], n = piece.normal[k], t = piece.tint[k], m = piece.more[k];
        all.set([p.x, p.y, p.z, n.x, n.y, n.z, t.x, t.y, t.z, t.w, m.x, m.y, m.z, m.w], k * 14);
      }
      gl.bindVertexArray(a);
      gl.bindBuffer(gl.ARRAY_BUFFER, room);
      gl.bufferData(gl.ARRAY_BUFFER, all, gl.DYNAMIC_DRAW);
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, Uint32Array.from(piece.tris), gl.DYNAMIC_DRAW);
      gl.drawElements(gl.TRIANGLES, piece.tris.length, gl.UNSIGNED_INT, 0);
    },
  };
}

function oldFire(told) {
  const trunk = ([from, to]) => Object.assign(game.RiverTrunk$.fresh(), { from: vector(from), to: vector(to) });
  const burns = game.OldFireBurns$.make(vector(told.at), told.laid.map(trunk)), still = game.PatchAir$.make(0, 0, vector([0, 0, 0])), Reach = 0.6;
  return {
    get burning() { return burns.Burning; },
    get share() { return burns.Burning ? 0.3 + 0.7 * burns.Burns : 0; },
    step: (seconds, held) => burns.Step(seconds, still, held ? [vector([told.at[0], told.at[1] + 0.3, told.at[2]])] : [], Reach),
  };
}

function hearing(points, ground) {
  const river = game.RiverHeard$.make_FuncOfVector2Single(ground), kinds = points.length, Meets = 0.35;
  points.forEach((of, kind) => river.points[kind].push(...of.map(([at, strength]) => Object.assign(game.RiverSounding$.fresh(), { at: vector(at), strength }))));
  let air = null, loops = [], once = {}, on = false, next = 0, calls = 0, splashes = 0, nth = 0;
  async function begun() {
    air = new AudioContext();
    const all = air.createGain();
    all.gain.value = 0.9;
    all.connect(air.destination);
    const read = async (name) => air.decodeAudioData(Uint8Array.from(atob(sounds[name]), (c) => c.charCodeAt(0)).buffer);
    const placed = () => new PannerNode(air, { panningModel: 'HRTF', rolloffFactor: 0 });
    for (let kind = 0; kind < kinds; kind++) {
      const whole = await read(`loop${kind}`), from = whole.getChannelData(0), skip = Math.round(0.1 * air.sampleRate), meets = Math.round(Meets * air.sampleRate), n = from.length - 2 * skip - meets, turned = air.createBuffer(1, n, air.sampleRate), to = turned.getChannelData(0);
      for (let k = 0; k < n; k++) to[k] = k < meets ? from[skip + k] * Math.sqrt(k / meets) + from[skip + n + k] * Math.sqrt(1 - k / meets) : from[skip + k];
      const source = new AudioBufferSourceNode(air, { buffer: turned, loop: true }), dull = new BiquadFilterNode(air, { type: 'lowpass', frequency: 900 }), loud = new GainNode(air, { gain: 0 }), at = placed();
      source.connect(dull).connect(loud).connect(at).connect(all);
      source.start();
      loops.push({ dull, loud, at });
    }
    for (const name of Object.keys(sounds).filter((n) => !n.startsWith('loop'))) once[name] = await read(name);
    once.play = (name, p, eye, near, level) => {
      const away = Math.hypot(p.x - eye[0], p.y - eye[1], p.z - eye[2]), at = placed(), loud = new GainNode(air, { gain: level * Math.min(1, near / Math.max(away, 0.1)) }), source = new AudioBufferSourceNode(air, { buffer: once[name], playbackRate: 0.94 + 0.12 * ((nth++ * 0.618) % 1) });
      set(at, p);
      source.connect(loud).connect(at).connect(all);
      source.start();
    };
  }
  const set = (panner, p) => { [panner.positionX.value, panner.positionY.value, panner.positionZ.value] = [p.x, p.y, p.z]; };
  return {
    river,
    turn(now) {
      on = now;
      if (on && !air) begun().catch((e) => console.error(e));
      else if (air) air[on ? 'resume' : 'suspend']();
    },
    step(state, eye, life) {
      const l = life.told;
      if (on && once.play) {
        if (l.calls !== calls) once.play('whistle', l.heardAt, eye, 9, 0.5);
        if (l.splashes !== splashes) once.play('plop', l.heardAt, eye, 3, 0.8);
        if (l.croaker >= 0) once.play(`frog${l.croaker % 4}`, l.frogs[l.croaker].sits, eye, 6, 0.5);
        const e = air.listener, f = [Math.sin(state.yaw), 0, Math.cos(state.yaw)];
        if (e.positionX) {
          [e.positionX.value, e.positionY.value, e.positionZ.value] = eye;
          [e.forwardX.value, e.forwardY.value, e.forwardZ.value] = f;
        } else {
          e.setPosition(...eye);
          e.setOrientation(...f, 0, 1, 0);
        }
        if (air.currentTime > next) {
          next = air.currentTime + 0.12;
          loops.forEach((v, kind) => {
            const here = river.From(vector(eye), kind);
            v.loud.gain.setTargetAtTime(here.loud, air.currentTime, 0.25);
            v.dull.frequency.setTargetAtTime(950 + 14000 * here.open * here.open, air.currentTime, 0.25);
            if (here.loud > 0) set(v.at, here.at);
          });
        }
      }
      [calls, splashes] = [l.calls, l.splashes];
    },
  };
}
