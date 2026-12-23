// The ashore bench's plain parts: its options read from the command line, the sky's light as three colours, and the box round the eye the shadows are drawn in.
import { resolve } from 'node:path';

export function ambientOf({ top, bottom }) {
  const side = top.map((v, i) => (v + bottom[i]) / 2);
  return {
    _BenchSkyMean: [...side, 0],
    _BenchSkyRise: [...top.map((v, i) => (v - bottom[i]) / 2), 0],
    _BenchSkyBend: [0, 0, 0, 0],
  };
}

export function shadowBox(eye, forward, reach) {
  const middle = eye.map((v, i) => v + forward[i] * reach * 0.45);
  const half = reach * 0.62;
  return [middle.map((v) => v - half), middle.map((v) => v + half)];
}

export function options(args) {
  const rest = [...args], sets = {};
  const flag = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i >= 0 && rest.splice(i, 1).length > 0;
  };
  const value = (name, given) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return given;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  for (let s = value('set'); s; s = value('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const o = {
    eyes: value('eyes', 'landing,in100,wood,top,far').split(','), size: value('size', '960x540').split('x').map(Number), fov: Number(value('fov', 60)), hour: value('hour', '10'), weather: value('weather', 'humidity=0.45'),
    wind: Number(value('wind', 5)), clock: Number(value('clock', 30)), name: value('name'), plants: flag('plants'), keep: flag('keep'), sets,
  };
  if (o.size.length !== 2 || o.size.some((v) => !(v > 0))) throw new Error('--size is <width>x<height>');
  if (!(o.fov > 0 && o.fov < 170)) throw new Error('--fov is in degrees');
  const strange = rest.find((r) => r.startsWith('--'));
  if (strange) throw new Error(`no option ${strange}`);
  if (rest.length !== 3 || !(Number(rest[0]) > 0) || !(Number(rest[1]) > 0)) throw new Error('draw needs a seed, an island\'s key and a folder');
  [o.seed, o.key, o.out] = [Number(rest[0]), Number(rest[1]), resolve(rest[2])];
  return o;
}

export function filmOptions(args) {
  const rest = [...args], given = {};
  for (const [name, plain] of [['from', '0'], ['frames', '1'], ['rate', '8'], ['name', 'film'], ['fine', '1'], ['passing', '0']]) {
    const i = rest.indexOf(`--${name}`);
    given[name] = i < 0 ? plain : rest.splice(i, 2)[1];
  }
  const shot = rest.splice(2, 1)[0];
  if (!shot || shot.startsWith('--')) throw new Error('film needs a seed, an island\'s key, a shot and a folder');
  const o = { ...options(rest.includes('--size') ? rest : [...rest, '--size', '640x360']), shot, plants: true };
  return { ...o, name: given.name, from: Number(given.from), frames: Number(given.frames), rate: Number(given.rate), passing: Number(given.passing), fine: Number(given.fine) };
}
