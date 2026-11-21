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
  --deck              with --raft, from the player's own eyes standing on the raft (not the camera that follows it)
  --boat "Log raft"   with --raft, that boat by its name instead (e.g. "Village canoe", B198): laid on the sea, moved, boarded
  --crf 26            ffmpeg's quality (higher: smaller)
  --frames <folder>   where the frames go (default: beside the film, <name>-frames)
  --flash 1@0         a lightning flash held at full strength the whole film, this many km off the eye that way
                      (bearing in degrees, 0 north), 600 m over the cloud base (Lightning.Held)
  --fair              a fair sky (a few clouds, the sun) in place of the grey veil and its storm
  --measure           once a second, the round spray specks, the streaks and the raft's wake foam (measure.txt beside the frames)`;

const numbers = (s, n, name) => {
  const v = String(s).split(',').map(Number);
  if (v.length !== n || v.some((x) => !Number.isFinite(x))) throw new Error(`${name} wants ${n} numbers, got "${s}"`);
  return v;
};

export function parse(argv) {
  const o = {
    out: null, seconds: 12, fps: 30, wind: 5, toward: [0.8, 0.6], storm: 0.6, sheet: 0.3, size: 0,
    hour: 15.5, clock: 2400, raft: [-700, -700], at: null, yaw: 0, pitch: 8, turn: 0, settle: null, crf: 26, frames: null, measure: false, fair: false, flash: null, deck: false, boat: 'Log raft',
  };
  const single = { seconds: 1, fps: 1, wind: 1, storm: 1, sheet: 1, size: 1, hour: 1, clock: 1, yaw: 1, pitch: 1, turn: 1, settle: 1, crf: 1 };
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    if (a === '--measure') { o.measure = true; continue; }
    if (a === '--fair') { o.fair = true; continue; }
    if (a === '--deck') { o.deck = true; continue; }
    if (!a.startsWith('--')) { if (o.out) throw new Error(`one film at a time: "${a}"`); o.out = a; continue; }
    const key = a.slice(2), v = argv[++i];
    if (v === undefined) throw new Error(`${a} wants a value`);
    if (key in single) { o[key] = numbers(v, 1, a)[0]; continue; }
    if (key === 'toward') o.toward = numbers(v, 2, a);
    else if (key === 'raft') { o.raft = numbers(v, 2, a); o.at = null; }
    else if (key === 'at') { o.at = numbers(v, 3, a); o.raft = null; }
    else if (key === 'frames') o.frames = v;
    else if (key === 'boat') o.boat = v;
    else if (key === 'flash') { const m = v.match(/^([\d.]+)@([\d.]+)$/); if (!m) throw new Error(`${a} wants <km>@<bearing>, got "${v}"`); o.flash = [Number(m[1]), Number(m[2])]; }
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
    ? `var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(${o.deck});
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.name == "${o.boat}") { b.Stow(false); var rb = b.GetComponent<UnityEngine.Rigidbody>(); rb.position = rb.position + new UnityEngine.Vector3(${f(o.raft[0])}, 0f, ${f(o.raft[1])}); rb.linearVelocity = UnityEngine.Vector3.zero; rb.angularVelocity = UnityEngine.Vector3.zero;${o.deck && o.boat !== 'Log raft' ? ' b.transform.position = rb.position; Sailor.Mine.Board(b); Sailor.Mine.TestRest();' : ''} }`
    : '';
  return `var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var sky = new WeatherCells.Local { humidity = 0.94f, overcast = 0.6f, high = 1f, mid = 1f, cirrus = 0.8f, rainSheet = ${f(o.sheet)}, storm = ${f(o.storm)}, size = ${f(o.size)} };
var w = ${o.fair ? `ViewWeather.Fair(${f(o.wind)}, 0.4f)` : `ViewWeather.Under(${f(o.wind)}, sky)`}; w.windToward = new UnityEngine.Vector2(${f(o.toward[0])}, ${f(o.toward[1])});
FrameMeter.Set(new BenchView { name = "film-weather", clock = ${Number(o.clock)}, hour = ${f(o.hour)}, ${view}, weather = w });
${raft}
return 1;`;
}

export const measureCode = (dir, boat = 'Log raft') => `var sprayHolder = UnityEngine.Object.FindFirstObjectByType<Spray>();
var round = sprayHolder != null ? sprayHolder.transform.Find("Spray")?.GetComponent<UnityEngine.ParticleSystem>() : null;
var torn = sprayHolder != null ? sprayHolder.transform.Find("Spindrift")?.GetComponent<UnityEngine.ParticleSystem>() : null;
var tornSpray = sprayHolder != null ? sprayHolder.transform.Find("Torn spray")?.GetComponent<UnityEngine.ParticleSystem>() : null;
UnityEngine.Rigidbody raftBody = null;
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.name == "${boat}") raftBody = b.GetComponent<UnityEngine.Rigidbody>();
var parts = new UnityEngine.ParticleSystem.Particle[8000];
System.IO.File.WriteAllText("${dir}/measure.txt", "");
System.Action<int> measure = frame =>
{
    var eye = UnityEngine.Camera.main.transform.position;
    int specks = 0, big = 0, streaks = 0; float most = 0f;
    if (round != null)
    {
        int n = round.GetParticles(parts);
        for (int i = 0; i < n; i++)
        {
            if ((parts[i].position - eye).sqrMagnitude > 90f * 90f) continue;
            float size = parts[i].GetCurrentSize(round);
            specks++; if (size > 0.3f) big++; if (size > most) most = size;
        }
    }
    if (torn != null) streaks = torn.particleCount;
    if (tornSpray != null) streaks += tornSpray.particleCount;
    var rt = UnityEngine.Shader.GetGlobalTexture("_WakeTex") as UnityEngine.RenderTexture;
    var rect = UnityEngine.Shader.GetGlobalVector("_WakeRect");
    string wake = "no wake";
    if (rt != null && raftBody != null && rect.z > 0f)
    {
        var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGBAHalf, false, true);
        var was = UnityEngine.RenderTexture.active;
        UnityEngine.RenderTexture.active = rt;
        tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0);
        UnityEngine.RenderTexture.active = was;
        var px = tex.GetPixelData<ushort>(0);
        var burstRt = UnityEngine.Shader.GetGlobalTexture("_WakeBurst") as UnityEngine.RenderTexture;
        UnityEngine.Texture2D burstTex = null;
        if (burstRt != null && burstRt.width == rt.width)
        {
            burstTex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RHalf, false, true);
            UnityEngine.RenderTexture.active = burstRt;
            burstTex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0);
            UnityEngine.RenderTexture.active = was;
        }
        var bursts = burstTex != null ? burstTex.GetPixelData<ushort>(0) : default;
        float span = 1f / rect.z, texel = span / rt.width;
        var at = raftBody.position;
        var v = raftBody.linearVelocity; v.y = 0f;
        var course = v.magnitude > 0.3f ? v.normalized : new UnityEngine.Vector3(raftBody.transform.forward.x, 0f, raftBody.transform.forward.z).normalized;
        var sides = new System.Collections.Generic.List<float>();
        int foamed = 0, ahead = 0;
        for (int j = 0; j < rt.height; j++)
            for (int i = 0; i < rt.width; i++)
            {
                float f = UnityEngine.Mathf.HalfToFloat(px[(j * rt.width + i) * 4 + 2]) + (burstTex != null ? UnityEngine.Mathf.HalfToFloat(bursts[j * rt.width + i]) : 0f);
                if (f < 0.15f) continue;
                var d = new UnityEngine.Vector3(rect.x + (i + 0.5f) * texel - at.x, 0f, rect.y + (j + 0.5f) * texel - at.z);
                if (d.sqrMagnitude > 40f * 40f) continue;
                foamed++;
                sides.Add(d.magnitude);
                if (UnityEngine.Vector3.Dot(d, course) > 2f) ahead++;
            }
        UnityEngine.Object.Destroy(tex);
        if (burstTex != null) UnityEngine.Object.Destroy(burstTex);
        sides.Sort();
        float reach = sides.Count > 0 ? sides[(int)(sides.Count * 0.9f)] : 0f, area = foamed * texel * texel, wide = reach > 0f ? area / reach : 0f;
        wake = $"wake {area:0.0} m2 reach {reach:0.0} m wide {wide:0.0} m ahead {(foamed > 0 ? 100f * ahead / foamed : 0f):0}% speed {v.magnitude:0.0}";
    }
    System.IO.File.AppendAllText("${dir}/measure.txt", $"frame {frame} specks {specks} over0.3m {big} largest {most:0.00} streaks {streaks} {wake}\\n");
};
`;

const holdFlash = (o) => {
  if (!o.flash) return '';
  const b = (o.flash[1] * Math.PI) / 180, d = o.flash[0] * 1000;
  return `var eye = UnityEngine.Camera.main.transform.position;
Lightning.Held = (new UnityEngine.Vector3(eye.x + ${f(Math.sin(b) * d)}, Sky.Instance.cloudBase + 600f, eye.z + ${f(Math.cos(b) * d)}), false, 1f);`;
};

export function film(o, dir) {
  const turn = o.raft
    ? `var follow = UnityEngine.Object.FindFirstObjectByType<BoatCamera>();
var yawField = typeof(BoatCamera).GetField("yaw", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
System.Action<float> turn = d => { if (follow != null) yawField.SetValue(follow, (float)yawField.GetValue(follow) + d); };`
    : `var cam = UnityEngine.Camera.main;
System.Action<float> turn = d => cam.transform.rotation = UnityEngine.Quaternion.Euler(0f, d, 0f) * cam.transform.rotation;`;
  return `var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
${turn}
${o.measure ? measureCode(dir, o.boat) : 'System.Action<int> measure = frame => { };'}
${holdFlash(o)}
System.Collections.IEnumerator Run()
{
    UnityEngine.Time.captureFramerate = ${o.fps};
    for (int i = 0; i < ${o.count}; i++)
    {
        yield return new UnityEngine.WaitForEndOfFrame();
        var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(90));
        if (i % ${o.fps} == 0) measure(i);
        UnityEngine.Object.Destroy(tex);
        turn(${f(o.turn / o.fps)});
    }
    UnityEngine.Time.captureFramerate = 0;
${o.flash ? '    Lightning.Held = null;\n' : ''}}
fm.StartCoroutine(Run()); return 1;`;
}

export const lastFrame = (o, dir) => `${dir}/f${String(o.count - 1).padStart(5, '0')}.jpg`;

export const ffmpegArgs = (o, framesDir, out) => [
  '-y', '-loglevel', 'error', '-framerate', String(o.fps), '-i', `${framesDir}/f%05d.jpg`,
  '-c:v', 'libx264', '-preset', 'slow', '-crf', String(o.crf), '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out,
];

export function summary(text) {
  const rows = text.split('\n').filter((l) => l.startsWith('frame '));
  const field = (l, name) => { const m = l.match(new RegExp(`${name} ([0-9.]+)`)); return m ? Number(m[1]) : NaN; };
  const mean = (name) => { const v = rows.map((l) => field(l, name)).filter(Number.isFinite); return v.length ? v.reduce((a, b) => a + b, 0) / v.length : NaN; };
  const top = (name) => Math.max(...rows.map((l) => field(l, name)).filter(Number.isFinite));
  return `over ${rows.length} seconds: round specks ${mean('specks').toFixed(0)} (over 0.3 m ${mean('over0.3m').toFixed(0)}, the largest ${top('largest').toFixed(2)} m), streaks ${mean('streaks').toFixed(0)}; the wake's foam ${mean('wake').toFixed(1)} m2, reaching ${mean('reach').toFixed(1)} m, ${mean('wide').toFixed(1)} m wide (its area over its reach), ${mean('ahead').toFixed(0)}% ahead of the raft`;
}
