// The sky bench's plain parts (#1547): the shader's counters, the looks by name, the peak's cap put on the screen, and the camera's basis from a yaw, pitch and field of view.
function swapped(text, from, to, what) {
  if (!from.test(text)) throw new Error(`the bench no longer finds ${what} in the shader`);
  return text.replace(from, to);
}

export function countedMarch(skyCommon) {
  const march = swapped(skyCommon, /(\[loop\] for \(int i = 0; i < [^;]+; i\+\+\)\s*\{)(?=\s*if \(!inFarBand)/, '$1 BenchSteps++;', "the clouds' march");
  return swapped(march, /float dens = Density\(p, t, local, storm\);/, 'BenchLooks++; $&', "the march's look at the cloud");
}

export function countedTrace(pass) {
  const none = swapped(pass, /o\.clouds = float4\(0\.0, 0\.0, 0\.0, 1\.0\);/, 'o.clouds = -1.0;', 'the untraced ray');
  const clouds = swapped(none, /float4 clouds = Clouds\([^;]+;/, 'float benchBefore = BenchReads; $& float benchClouds = BenchReads - benchBefore;', 'the call of the march');
  return swapped(clouds, /return o;(?=\s*\}\s*$)/, 'o.clouds = float4(BenchSteps, BenchLooks, benchClouds, BenchReads); return o;', "the trace's end");
}

export const skyLooks = ['cloud-fluff', 'cloud-gold', 'cloud-rim', 'cloud-sea', 'cirrus-combed', 'sunset-blue', 'afterglow', 'moon-silver', 'fog-drifts'], seaLooks = ['sea-blue', 'foam-torn', 'sea-glow'];

export function looksOf(text) {
  const asked = text.split(',').filter(Boolean).flatMap((l) => (l === 'all' ? [...skyLooks, ...seaLooks] : [l])), strange = asked.filter((l) => ![...skyLooks, ...seaLooks].includes(l));
  if (strange.length) throw new Error(`no look ${strange.join(', ')}: one of all, ${[...skyLooks, ...seaLooks].join(', ')}`);
  return { sky: skyLooks.filter((l) => asked.includes(l)).join(','), sea: seaLooks.filter((l) => asked.includes(l)) };
}

export function capOnScreen(pass) {
  const corner = 'float2 uv = float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0; o.trueWS = _WorldSpaceCameraPos + (_CloudViewForward + _CloudViewRight * uv.x * _CloudViewTan.x - _CloudViewUp * uv.y * _CloudViewTan.y) * 2000.0;';
  return [
    [/Varyings Vert\(float4 positionOS : POSITION\)/, 'Varyings Vert(uint corner : SV_VertexID)', "the cap's box"],
    [/o\.trueWS = TransformObjectToWorld\([^;]+;/, corner, "the cap's corners"],
    [/o\.positionCS = TransformWorldToHClip\([^;]+;/, 'o.positionCS = float4(uv, 0.5, 1.0);', "the cap's place on the screen"],
    [/float whole, cast = CastShare\([^;]+;/, 'float cast = 0.0;', "the overcast over the cap"],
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
