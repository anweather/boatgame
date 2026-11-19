// film-weather.mjs's settings from its command line, and the C# it sends the Editor: the weather held, the view placed, and the frames taken at the game's own step.

export const usage = `node tools/film-weather.mjs <out.mp4> [options]
  Films Play mode in a held weather at the game's own step (one frame a 1/fps of the game's time,
  however long each takes to draw) and makes an MP4 of it with ffmpeg; the frames stay beside it.
  --seconds 12        how long the film is, in the game's time
  --fps 30            frames a second
  --wind 5            the wind's level (0 to 6)
  --toward 0.8,0.6    the way the wind blows toward (x,z)
  --storm 0.6         the sky overhead: a storm's darkness (rain from 0.35)
  --sheet 0.3         the sky overhead: sheets of rain from a grey veil
  --size 0            the storm's size (0 to 1; heavier rain the larger)
  --hour 15.5         the hour of the day
  --clock 2400        the world's clock at the start (s)
  --raft -700,-700    from the raft (the camera that follows it), the raft moved this far (x,z) first
  --at x,y,z          or from a still camera this high (y) over the sea or the ground at x,z
  --yaw 0 --pitch 8   the still camera's way (degrees; the raft's camera keeps its own)
  --turn 0            the view turns this many degrees a second
  --settle 45         seconds of play before the film (the raft finds its feet)
  --crf 26            ffmpeg's quality (higher: smaller)
  --frames <folder>   where the frames go (default: beside the film, <name>-frames)`;

const numbers = (s, n, name) => {
  const v = String(s).split(',').map(Number);
  if (v.length !== n || v.some((x) => !Number.isFinite(x))) throw new Error(`${name} wants ${n} numbers, got "${s}"`);
  return v;
};

export function parse(argv) {
  const o = {
    out: null, seconds: 12, fps: 30, wind: 5, toward: [0.8, 0.6], storm: 0.6, sheet: 0.3, size: 0,
    hour: 15.5, clock: 2400, raft: [-700, -700], at: null, yaw: 0, pitch: 8, turn: 0, settle: null, crf: 26, frames: null,
  };
  const single = { seconds: 1, fps: 1, wind: 1, storm: 1, sheet: 1, size: 1, hour: 1, clock: 1, yaw: 1, pitch: 1, turn: 1, settle: 1, crf: 1 };
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    if (!a.startsWith('--')) { if (o.out) throw new Error(`one film at a time: "${a}"`); o.out = a; continue; }
    const key = a.slice(2), v = argv[++i];
    if (v === undefined) throw new Error(`${a} wants a value`);
    if (key in single) { o[key] = numbers(v, 1, a)[0]; continue; }
    if (key === 'toward') o.toward = numbers(v, 2, a);
    else if (key === 'raft') { o.raft = numbers(v, 2, a); o.at = null; }
    else if (key === 'at') { o.at = numbers(v, 3, a); o.raft = null; }
    else if (key === 'frames') o.frames = v;
    else throw new Error(`no such option ${a}`);
  }
  if (!o.out) throw new Error('name the film');
  if (o.settle === null) o.settle = o.raft ? 45 : 5;
  o.count = Math.round(o.seconds * o.fps);
  return o;
}

const f = (x) => `${Number(x)}f`;

export function holdWeather(o) {
  const view = o.raft
    ? 'aboard = true'
    : `at = new UnityEngine.Vector3(${f(o.at[0])}, ${f(o.at[1])}, ${f(o.at[2])}), yaw = ${f(o.yaw)}, pitch = ${f(o.pitch)}`;
  const raft = o.raft
    ? `var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false);
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.name == "Log raft") { var rb = b.GetComponent<UnityEngine.Rigidbody>(); rb.position = rb.position + new UnityEngine.Vector3(${f(o.raft[0])}, 0f, ${f(o.raft[1])}); rb.linearVelocity = UnityEngine.Vector3.zero; rb.angularVelocity = UnityEngine.Vector3.zero; }`
    : '';
  return `var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var sky = new WeatherCells.Local { humidity = 0.94f, overcast = 0.6f, high = 1f, mid = 1f, cirrus = 0.8f, rainSheet = ${f(o.sheet)}, storm = ${f(o.storm)}, size = ${f(o.size)} };
var w = ViewWeather.Under(${f(o.wind)}, sky); w.windToward = new UnityEngine.Vector2(${f(o.toward[0])}, ${f(o.toward[1])});
FrameMeter.Set(new BenchView { name = "film-weather", clock = ${Number(o.clock)}, hour = ${f(o.hour)}, ${view}, weather = w });
${raft}
return 1;`;
}

export function film(o, dir) {
  const turn = o.raft
    ? `var follow = UnityEngine.Object.FindFirstObjectByType<BoatCamera>();
var yawField = typeof(BoatCamera).GetField("yaw", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
System.Action<float> turn = d => { if (follow != null) yawField.SetValue(follow, (float)yawField.GetValue(follow) + d); };`
    : `var cam = UnityEngine.Camera.main;
System.Action<float> turn = d => cam.transform.rotation = UnityEngine.Quaternion.Euler(0f, d, 0f) * cam.transform.rotation;`;
  return `var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
${turn}
System.Collections.IEnumerator Run()
{
    UnityEngine.Time.captureFramerate = ${o.fps};
    for (int i = 0; i < ${o.count}; i++)
    {
        yield return new UnityEngine.WaitForEndOfFrame();
        var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(90));
        UnityEngine.Object.Destroy(tex);
        turn(${f(o.turn / o.fps)});
    }
    UnityEngine.Time.captureFramerate = 0;
}
fm.StartCoroutine(Run()); return 1;`;
}

export const lastFrame = (o, dir) => `${dir}/f${String(o.count - 1).padStart(5, '0')}.jpg`;

export const ffmpegArgs = (o, framesDir, out) => [
  '-y', '-loglevel', 'error', '-framerate', String(o.fps), '-i', `${framesDir}/f%05d.jpg`,
  '-c:v', 'libx264', '-preset', 'slow', '-crf', String(o.crf), '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out,
];
