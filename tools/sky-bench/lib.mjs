// The sky bench's plain parts (#1547): a shader pass's program taken out of its .shader file (its shared HLSLINCLUDE first, as Unity does), the camera's basis from a yaw, pitch and field of view, the globals packed into the uniform block as the compiled shader lays it out, the tone curve's numbers read from the game's own file, and a linear picture written as an sRGB PNG.
import { mkdirSync, existsSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { dirname } from 'node:path';
import { deflateSync, inflateSync, crc32 } from 'node:zlib';

export function passProgram(shaderText, index = 0) {
  const found = [...shaderText.matchAll(/HLSLPROGRAM([\s\S]*?)ENDHLSL/g)];
  if (index >= found.length) throw new Error(`the shader has ${found.length} HLSL programs, not ${index + 1}`);
  const shared = [...shaderText.matchAll(/HLSLINCLUDE([\s\S]*?)ENDHLSL/g)].map((m) => m[1]).join('\n');
  const body = shared + '\n' + found[index][1];
  const pragmas = {};
  for (const m of body.matchAll(/^\s*#pragma\s+(vertex|fragment)\s+(\w+)/gm)) pragmas[m[1]] = m[2];
  return { text: body.replace(/^\s*#pragma\b.*$/gm, ''), vertex: pragmas.vertex, fragment: pragmas.fragment };
}

function swapped(text, from, to, what) {
  if (!from.test(text)) throw new Error(`the bench no longer finds ${what} in the shader`);
  return text.replace(from, to);
}

export function countedMarch(skyCommon) {
  const march = swapped(skyCommon, /(\[loop\] for \(int i = 0; i < [^;]+; i\+\+\)\s*\{)(?=\s*if \(!inFarBand)/, '$1 BenchSteps++;', "the clouds' march");
  return swapped(march, /\[branch\] if \(!above\) met = Density\(at, /, 'if (onRay) BenchLooks++; $&', "the march's look at the cloud");
}

export function countedTrace(cloudTraced) {
  const none = swapped(cloudTraced, /return float4\(0\.0, 0\.0, 0\.0, 1\.0\);/, 'return -1.0;', 'the untraced ray');
  const clouds = swapped(none, /float4 clouds = Clouds\([^;]+;/, 'float benchBefore = BenchReads; $& float benchClouds = BenchReads - benchBefore;', 'the call of the march');
  return swapped(clouds, /return (?:clouds|Sound\(clouds\));/, 'return float4(BenchSteps, BenchLooks, benchClouds, BenchReads);', "the trace's end");
}

export function endedMarch(skyCommon) {
  const why = 'BenchEnded = float4(t > stop ? 1.0 : transmit < MarchEnds ? 2.0 : _CloudStepsMost > 0.0 && looked >= looksMost ? 3.0 : 4.0, t, BenchSteps, transmit);';
  const turns = swapped(countedMarch(skyCommon), /CastKnown = false;\s*HeapsClear = false;\s*PlainHere = false;\s*(?:LandHere = true;\s*)?float far = /, `${why} $&`, "the march's end");
  return swapped(turns, /transmit = within \? 0\.0 : transmit;/, '$& looked = 1.0e6;', 'the light clouds\' last look');
}

export const endedTrace = (cloudTraced) => swapped(swapped(cloudTraced, /return float4\(0\.0, 0\.0, 0\.0, 1\.0\);/, 'return -1.0;', 'the untraced ray'), /return (?:clouds|Sound\(clouds\));/, 'return BenchEnded;', "the trace's end");

export const marchEnds = ['no cloud layer', 'the end of the layer', 'full', 'out of looks', 'out of turns'];

export const skyLooks = ['cloud-fluff', 'cloud-gold', 'cloud-rim', 'cloud-sea', 'cirrus-combed', 'sunset-blue', 'afterglow', 'moon-silver', 'fog-drifts'], seaLooks = ['sea-blue', 'foam-torn', 'sea-glow', 'under-clear'], byNameAlone = ['slow-sun', 'high-clouds', 'clear-evening', 'no-stripes', 'clouds-at-once'];

export function skyParts(skyPartsCs) {
  const number = (name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f[,;]`).exec(skyPartsCs)?.[1] ?? NaN);
  const from = -Math.sin((number('RaysFromUnder') * Math.PI) / 180), till = Math.sin((number('RaysTillOver') * Math.PI) / 180);
  if (!(from < till)) throw new Error('SkyParts.cs no longer holds RaysFromUnder and RaysTillOver');
  return (globals) => ({ rays: (globals._SunDisc?.[0] ?? 0) > 0.5 && globals._SunDirection[1] > from && globals._SunDirection[1] < till, flash: (globals._FlashColor?.[0] ?? 0) > 0 });
}

export const partsName = (program, { rays, flash, stars }) => `${program}${rays ? '-rays' : ''}${flash ? '-flash' : ''}${stars ? '-stars' : ''}`;

export const seaKeyword = (blue, torn, glow, silver, beach = 0, steady = 0) => {
  if (beach > 0 || steady > 0) return 'SEA_ALL';
  const asked = [[blue, 'SEA_BLUE'], [torn, 'SEA_TORN'], [glow, 'SEA_GLOW'], [silver, 'SEA_SILVER']].filter(([much]) => much > 0);
  return asked.length > 1 ? 'SEA_ALL' : asked[0]?.[1] ?? '';
};

export const skyForm = (sky) => [sky.keyword, ...(sky.asked ?? [])].filter(Boolean).join('+');

export function looksOf(text) {
  const asked = text.split(',').filter((l) => l && l !== 'none').flatMap((l) => (l === 'all' ? [...skyLooks, ...seaLooks] : [l])), strange = asked.filter((l) => ![...skyLooks, ...seaLooks, ...byNameAlone].includes(l));
  if (strange.length) throw new Error(`no look ${strange.join(', ')}: one of all, none, ${[...skyLooks, ...seaLooks, ...byNameAlone].join(', ')}`);
  return { sky: [...skyLooks, ...byNameAlone].filter((l) => asked.includes(l)).join(','), sea: seaLooks.filter((l) => asked.includes(l)) };
}

export function capOnScreen(pass) {
  const corner = 'float2 uv = float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0; o.trueWS = _WorldSpaceCameraPos + (_CloudViewForward + _CloudViewRight * uv.x * _CloudViewTan.x - _CloudViewUp * uv.y * _CloudViewTan.y) * 2000.0;';
  return [
    [/Varyings Vert\(float4 positionOS : POSITION\)/, 'Varyings Vert(uint corner : SV_VertexID)', "the cap's box"],
    [/o\.trueWS = TransformObjectToWorld\([^;]+;/, corner, "the cap's corners"],
    [/o\.positionCS = TransformWorldToHClip\([^;]+;/, 'o.positionCS = float4(uv, 0.5, 1.0);', "the cap's place on the screen"],
    [/o\.cast = CapUnderCast\(\);/, 'o.cast = 0.0;', "the overcast over the cap"],
  ].reduce((text, [from, to, what]) => swapped(text, from, to, what), pass);
}

export function capInPixels(pass) {
  return [
    [/out float depth : SV_Depth/, 'out float depth : SV_Target1', "the cap's depth"],
    [/depth = front\.z \/ front\.w;/, 'depth = begins;', 'where the cap begins'],
    [/Silver = _MoonSilver;/, '$& i.cast = CapUnderCast();', "the cap's shade"],
  ].reduce((text, [from, to, what]) => swapped(text, from, to, what), pass);
}

const rad = (d) => (d * Math.PI) / 180;

export function camera({ yaw, pitch, fov, width, height }) {
  const forward = [Math.sin(rad(yaw)) * Math.cos(rad(pitch)), Math.sin(rad(pitch)), Math.cos(rad(yaw)) * Math.cos(rad(pitch))];
  const right = [Math.cos(rad(yaw)), 0, -Math.sin(rad(yaw))];
  const up = [
    forward[1] * right[2] - forward[2] * right[1],
    forward[2] * right[0] - forward[0] * right[2],
    forward[0] * right[1] - forward[1] * right[0],
  ];
  const tanUp = Math.tan(rad(fov) / 2);
  const tanRight = tanUp * (width / height);
  return { forward, right, up, tanUp, tanRight };
}

export function cameraPush(cam) {
  const f = new Float32Array([...cam.right, cam.tanRight, ...cam.up, cam.tanUp, ...cam.forward, 0]);
  return Buffer.from(f.buffer);
}

export function horizonRow(pitch, fov) {
  return 0.5 + Math.tan(rad(pitch)) / (2 * Math.tan(rad(fov) / 2));
}

const sizes = { float: 1, vec2: 2, vec3: 3, vec4: 4, mat4: 16, int: 1, uint: 1, float16_t: 1, f16vec2: 2, f16vec3: 3, f16vec4: 4 };

export function toHalf(x) {
  const sign = x < 0 || Object.is(x, -0) ? 0x8000 : 0, size = Math.min(Math.abs(x), 65504);
  if (size < 2 ** -24) return sign;
  const e = Math.max(Math.floor(Math.log2(size)), -14), whole = Math.round(size / 2 ** (e - 10));
  return sign + (e + 14) * 1024 + whole;
}

export function uniformBlock(reflect, globals) {
  const ubo = reflect.ubos?.[0];
  if (!ubo) return { bytes: Buffer.alloc(0), binding: 0, unset: [], unknown: Object.keys(globals) };
  const members = reflect.types[ubo.type].members;
  const bytes = Buffer.alloc(ubo.block_size);
  const unset = [];
  const known = new Set();
  for (const m of members) {
    known.add(m.name);
    const v = globals[m.name];
    if (v === undefined) {
      unset.push(m.name);
      continue;
    }
    const each = sizes[m.type];
    if (each === undefined) throw new Error(`${m.name}: a ${m.type} is not packed by the bench`);
    const count = m.array ? m.array[0] : 1;
    const stride = m.array ? m.array_stride ?? 16 : 0;
    const values = Array.isArray(v) ? v : [v];
    for (let i = 0; i < count; i++)
      for (let c = 0; c < each; c++) {
        const x = values[i * each + c];
        if (x === undefined) continue;
        const narrow = m.type.includes('16'), at = m.offset + i * stride + c * (narrow ? 2 : 4);
        if (m.type === 'int' || m.type === 'uint') bytes.writeInt32LE(x, at);
        else if (narrow) bytes.writeUInt16LE(toHalf(x), at);
        else bytes.writeFloatLE(x, at);
      }
  }
  return { bytes, binding: ubo.binding, unset, unknown: Object.keys(globals).filter((k) => !known.has(k)) };
}

export function toneNumbers(toneCurveCs) {
  const knee = /Knee\s*=\s*([\d.]+)f/.exec(toneCurveCs);
  const spread = /WhiteSpread\s*=\s*([\d.]+)f/.exec(toneCurveCs);
  if (!knee || !spread) throw new Error('ToneCurve.cs no longer holds Knee and WhiteSpread');
  return { _ToneKnee: Number(knee[1]), _ToneWhiteSpread: Number(spread[1]) };
}

export function srgb(linear) {
  const c = Math.min(Math.max(linear, 0), 1);
  return c <= 0.0031308 ? c * 12.92 : 1.055 * Math.pow(c, 1 / 2.4) - 0.055;
}

function chunk(type, data) {
  const head = Buffer.alloc(8);
  head.writeUInt32BE(data.length, 0);
  head.write(type, 4, 'ascii');
  const crc = Buffer.alloc(4);
  crc.writeUInt32BE(crc32(Buffer.concat([head.subarray(4), data])) >>> 0, 0);
  return Buffer.concat([head, data, crc]);
}

export function png(width, height, rgb) {
  const rows = Buffer.alloc((width * 3 + 1) * height);
  for (let y = 0; y < height; y++) {
    rows[y * (width * 3 + 1)] = 0;
    rgb.copy(rows, y * (width * 3 + 1) + 1, y * width * 3, (y + 1) * width * 3);
  }
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(width, 0);
  ihdr.writeUInt32BE(height, 4);
  ihdr[8] = 8;
  ihdr[9] = 2;
  return Buffer.concat([
    Buffer.from([0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a]),
    chunk('IHDR', ihdr),
    chunk('IDAT', deflateSync(rows)),
    chunk('IEND', Buffer.alloc(0)),
  ]);
}

export function linearToRgb(floats, width, height) {
  const rgb = Buffer.alloc(width * height * 3);
  for (let i = 0; i < width * height; i++)
    for (let c = 0; c < 3; c++) rgb[i * 3 + c] = Math.round(srgb(floats[i * 4 + c]) * 255);
  return rgb;
}

export function pngRead(bytes) {
  const width = bytes.readUInt32BE(16), height = bytes.readUInt32BE(20), data = [];
  for (let at = 8; at < bytes.length; at += bytes.readUInt32BE(at) + 12) if (bytes.toString('latin1', at + 4, at + 8) === 'IDAT') data.push(bytes.subarray(at + 8, at + 8 + bytes.readUInt32BE(at)));
  const rows = inflateSync(Buffer.concat(data)), line = width * 3 + 1, rgb = Buffer.alloc(width * height * 3);
  for (let y = 0; y < height; y++) {
    if (rows[y * line] !== 0) throw new Error('not a picture of the bench: its rows are filtered');
    rows.copy(rgb, y * width * 3, y * line + 1, (y + 1) * line);
  }
  return { width, height, rgb };
}

const alive = (pid) => {
  try {
    process.kill(pid, 0);
    return true;
  } catch (e) {
    return e.code === 'EPERM';
  }
};

const held = [];

export function oneAtATime(lock, work, patience = 600000) {
  if (held.includes(lock)) return work();
  mkdirSync(dirname(lock), { recursive: true });
  const until = Date.now() + patience;
  for (;;) {
    try {
      writeFileSync(lock, String(process.pid), { flag: 'wx' });
      break;
    } catch (e) {
      if (e.code !== 'EEXIST') throw e;
    }
    let holder = 0;
    try {
      holder = Number(readFileSync(lock, 'utf8'));
    } catch {
      continue;
    }
    if (holder && !alive(holder)) rmSync(lock, { force: true });
    else if (Date.now() > until) throw new Error(`waited ${patience / 1000} s for ${lock}, held by ${holder}`);
    else Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 100);
  }
  held.push(lock);
  try {
    return work();
  } finally {
    held.splice(held.indexOf(lock), 1);
    rmSync(lock, { force: true });
  }
}

export function madeWhole(folder, sign, make) {
  if (existsSync(`${folder}/${sign}`)) return folder;
  const making = `${folder}.making-${process.pid}`;
  rmSync(making, { recursive: true, force: true });
  mkdirSync(making, { recursive: true });
  try {
    make(making);
    try {
      renameSync(making, folder);
    } catch {
      if (!existsSync(`${folder}/${sign}`)) {
        rmSync(folder, { recursive: true, force: true });
        renameSync(making, folder);
      }
    }
  } finally {
    rmSync(making, { recursive: true, force: true });
  }
  return folder;
}

export function seenWidely(ring, wide = 44) {
  const ways = ring.length / 4, light = (i) => { const k = ((i % ways) + ways) % ways * 4; return 0.2126 * ring[k] + 0.7152 * ring[k + 1] + 0.0722 * ring[k + 2]; };
  return ring.map((v, i) => (i % 4 < 3 ? v : Array.from({ length: 2 * wide + 1 }, (_, n) => light((i - 3) / 4 + n - wide)).reduce((sum, l) => sum + l, 0) / (2 * wide + 1)));
}
