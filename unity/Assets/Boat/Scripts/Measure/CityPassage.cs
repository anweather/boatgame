using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The hurried passage measured in a build (C72, a measurer; tools/measure/play/passage.mjs): a game started with the island maker's islands on, aboard, and -passage <folder> jumps the raft (or with -passage-ship the ship, boarded first) off the village's dock head heading for the great city nearest home (-passage-to <n>: the nth nearest, B365), its sail set, the player sitting, and sails it there by the Autopilot (its sheet trimmed; its heading at the city's quay's end, or Beat degrees off the wind on the nearer tack when that is to windward; kept off the land by PassageHelm (B365): the other tack when this one runs at land within its look, held TackHeld, else the nearest heading clear of it, looked again every LookEvery; its sails reefed to ReefedTo when the mast's strain passes ReefStrain or it heels past ReefHeel (a hull with sides ReefHeelHull: the ship rolls past 14 degrees in a light sea), as a crew would, and shaken out after ShakeOutAfter of the game's time easy), standing and sitting again as a crew would once a hurry's stop has passed, or once it has held them HeldLongest of real time (water aboard that does not go down); each SaysEvery of real time a PASSAGE line (the real and world minutes, the metres left, the multiplier and its top, the land nearest, the frames a second and the world's seconds a real second), and at the end the real minutes to within Arrived of the quay's end, the world minutes at each top, the stops by their causes and what was told. -passage-rate instead jumps RateOut metres toward the city and measures the world's speed there for RateFor real seconds plain and then hurried at its top (the world's and the physics' seconds a real second, the frames, each frame's step, the boat's way through the water and its largest step against its way), and -passage-film there films FilmFor real seconds hurried, the world moved to FilmLead of the world's time before an ordinary weather's first signs, so one is told and passes (<folder>/film/*.jpg and film.wav). -passage-frames <n> holds the game to n frames a second. Each step a PASSAGE line; then the game quits.
public class CityPassage : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const string Flag = "-passage", ShipFlag = "-passage-ship", RateFlag = "-passage-rate", FilmFlag = "-passage-film", FramesFlag = "-passage-frames", ToFlag = "-passage-to";
    public const float StartOff = 250f, Arrived = 300f, QuayOff = 60f, SaysEvery = 60f, LongestReal = 200f * 60f, SitAgainAfter = 3f, Beat = 52f, BeatShip = 60f, TackPast = 12f, LookEvery = 1f, TackHeld = 600f, DriftMost = 35f;
    public const float RateOut = 9000f, RateFor = 60f, PlainFor = 30f, FilmFor = 120f, FilmLead = 400f, FilmEvery = 1f / 15f, FilmAside = 40f, FilmAstern = 25f;
    public const float HeldLongest = 20f, ReefStrain = 0.6f, ReefHeel = 14f, ReefHeelHull = 24f, ShakeOutStrain = 0.3f, ShakeOutShare = 0.5f, ShakeOutAfter = 300f, ReefedTo = 0.5f;
    public const int FilmWidth = 960, FilmHeight = 540;

    string folder;
    bool ship, rate, film;
    int nth = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, Flag);
        if (i < 0 || CityStart.In) return;
        var p = new GameObject("City passage").AddComponent<CityPassage>();
        p.folder = i + 1 < args.Length && !args[i + 1].StartsWith("-") ? args[i + 1] : GameFolder.ForTool("passage");
        p.ship = System.Array.IndexOf(args, ShipFlag) >= 0;
        p.rate = System.Array.IndexOf(args, RateFlag) >= 0;
        p.film = System.Array.IndexOf(args, FilmFlag) >= 0;
        int to = System.Array.IndexOf(args, ToFlag);
        if (to >= 0 && to + 1 < args.Length && int.TryParse(args[to + 1], out int n)) p.nth = n;
        int f = System.Array.IndexOf(args, FramesFlag);
        if (f >= 0 && f + 1 < args.Length && int.TryParse(args[f + 1], out int frames))
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = frames;
        }
    }

    static void Say(string line) => Debug.Log("PASSAGE " + line);

    static string F(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        float wait = GameClock.Time + 90f;
        while (GameClock.Time < wait && (Sailor.Mine == null || Castaway.Instance == null || Islands.Instance == null || Village.Instance == null || Hurrying.Instance == null || !theSea.Here)) yield return null;
        var cast = Castaway.Instance;
        var made = IslandPlan.Source as MadeIslands;
        if (cast == null || made == null || Hurrying.Instance == null)
        {
            Say("FAILED: no start, or the island maker's islands are not on (start with -made-islands -aboard)");
            Quit();
            yield break;
        }
        if (!cast.Begun) cast.Begin();
        while (GameClock.Time < wait && !cast.CanSkip) yield return null;
        int seed = Islands.Instance.seed;
        if (!new NearestCity().Nth(seed, World.HomeCentre, nth, out var nearest) || made.CityAt(seed, nearest, out string theme) is not { } placed)
        {
            Say("FAILED: no great city " + nth + " on seed " + seed);
            Quit();
            yield break;
        }
        var village = Village.Instance;
        var plan = IslandPlan.Home(village.seed);
        var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        var from = village.DockHead + way * StartOff;
        var centre = new Vector3(placed.centre.x, 0f, placed.centre.y);
        Boat boat = null;
        if (ship && OwnRafts.Instance != null)
        {
            cast.SkipToRaft();
            OwnRafts.Instance.ShipForMe();
            float boarded = GameClock.Time + 10f;
            while (GameClock.Time < boarded && CitiesInWorld.Aboard(LandCrew.Mine) != OwnRafts.Instance.ship) yield return null;
            boat = CitiesInWorld.Aboard(LandCrew.Mine);
        }
        var toCity = centre - from;
        toCity.y = 0f;
        var start = rate || film ? from + toCity.normalized * RateOut : from;
        boat = CitiesInWorld.Jump(cast, boat, start, Quaternion.LookRotation(toCity.normalized), true);
        yield return Wait(3f);
        boat = CitiesInWorld.Aboard(LandCrew.Mine);
        if (boat == null)
        {
            Say("FAILED: not aboard after the jump");
            Quit();
            yield break;
        }
        Say(F("{0} jumped to ({1:0}, {2:0}), the world's clock {3:0.0} s, {4:00.00} h; the city of {5} at ({6:0}, {7:0}), {8:0.00} km off; {9} frames a second asked", boat.design.name, boat.transform.position.x, boat.transform.position.z, GameClock.World, theSky.Here ? theSky.Hour : -1f, theme, centre.x, centre.z, toCity.magnitude / 1000f, Application.targetFrameRate));
        var pilot = boat.GetComponent<Autopilot>() ?? boat.gameObject.AddComponent<Autopilot>();
        pilot.steers = true;
        pilot.trim = true;
        pilot.bail = true;
        if (rate) yield return Rate(boat, pilot, centre);
        else if (film) yield return Film(boat, pilot, centre, seed);
        else yield return Sail(boat, pilot, placed, made, seed, centre);
        Say("done");
        Quit();
    }

    float tack = 1f, heldTack, nextLook, kept = float.NaN;
    int landTacks, landSwings;
    static readonly List<IslandPlan> near = new();

    static float Highest(Vector2 at)
    {
        float most = -1000f;
        foreach (var plan in near) most = Mathf.Max(most, plan.Height(at));
        return most;
    }

    void Steer(Boat boat, Autopilot pilot, Vector3 to)
    {
        var sea = theSea;
        var w = sea.Weather.Wind;
        var windFrom = -new Vector3(w.x, 0f, w.z).normalized;
        to.y = 0f;
        float off = Vector3.SignedAngle(windFrom, to.normalized, Vector3.up);
        float beat = boat.design.levels ? BeatShip : Beat;
        heldTack = Mathf.Max(0f, heldTack - GameClock.Step);
        bool beating = Mathf.Abs(off) < beat;
        if (!beating) tack = Mathf.Sign(off);
        else if (heldTack <= 0f && Mathf.Sign(off) != tack && Mathf.Abs(off) > TackPast) tack = Mathf.Sign(off);
        float wantedOff = beating ? tack * beat : off;
        float windFromDeg = Mathf.Atan2(windFrom.x, windFrom.z) * Mathf.Rad2Deg;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LookEvery);
            var v = boat.Body.linearVelocity;
            var fwd = boat.transform.forward;
            float speed = new Vector2(v.x, v.z).magnitude;
            float drift = speed > 0.3f ? Mathf.DeltaAngle(Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg) : 0f;
            drift = Mathf.Clamp(drift, -DriftMost, DriftMost);
            var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
            float look = PassageHelm.Look(speed);
            int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
            IslandPlan.Near(seed, at, look + 600f, near);
            kept = float.NaN;
            if (near.Count > 0)
            {
                if (beating && PassageHelm.TackAway(Highest, at, windFromDeg, beat, tack, look, drift))
                {
                    tack = -tack;
                    heldTack = TackHeld;
                    landTacks++;
                    wantedOff = tack * beat;
                    Say(F("tacked off the land at ({0:0}, {1:0}): {2} tack", at.x, at.y, tack > 0f ? "starboard" : "port"));
                }
                float wanted = windFromDeg + wantedOff;
                float clear = PassageHelm.Heading(Highest, at, wanted, windFromDeg, beat, look, drift);
                if (Mathf.Abs(Mathf.DeltaAngle(wanted, clear)) > 0.5f)
                {
                    kept = Mathf.DeltaAngle(windFromDeg, clear);
                    landSwings++;
                }
            }
        }
        pilot.offWind = float.IsNaN(kept) ? wantedOff : kept;
    }

    float easyFor, heldFor;
    int reefs;

    void Reef(Boat boat)
    {
        var sail = boat.Sail;
        if (sail == null) return;
        float heel = Vector3.Angle(boat.transform.up, Vector3.up);
        float reefHeel = boat.design.awash ? ReefHeel : ReefHeelHull;
        bool hard = boat.Rig.MastStrain > ReefStrain || heel > reefHeel;
        bool easy = boat.Rig.MastStrain < ShakeOutStrain && heel < reefHeel * ShakeOutShare;
        easyFor = easy ? easyFor + GameClock.Step : 0f;
        if (hard && sail.set > ReefedTo + 0.05f)
        {
            boat.SetSails(ReefedTo);
            reefs++;
            Say(F("reefed: the mast's strain {0:0.00}, heeled {1:0} degrees, the sail set to {2:0.0}", boat.Rig.MastStrain, heel, ReefedTo));
        }
        else if (easyFor > ShakeOutAfter && sail.set < 0.95f)
        {
            boat.SetSails(1f);
            Say(F("shaken out: the mast's strain {0:0.00}, heeled {1:0} degrees, every sail full", boat.Rig.MastStrain, heel));
        }
    }

    public static IEnumerator Sit()
    {
        var s = Sailor.Mine;
        s.TestTake(null, Vector2.zero);
        s.TestMove(Vector2.zero);
        s.TestRun(false);
        yield return Wait(0.8f);
        s.TestRest();
        yield return Wait(0.6f);
    }

    public static IEnumerator Stand()
    {
        Sailor.Mine.TestJump();
        yield return Wait(0.6f);
    }

    IEnumerator Sail(Boat boat, Autopilot pilot, PlacedIsland placed, MadeIslands made, int seed, Vector3 centre)
    {
        var h = Hurrying.Instance;
        var target = centre;
        bool quayKnown = false;
        float real = 0f, world0 = (float)GameClock.World, nextSay = SaysEvery, slowest = 0f, sinceClear = 0f, lastSayReal = 0f;
        double lastSayWorld = GameClock.World;
        int lastSayFrames = 0, frames = 0, told = h.Told;
        float at8 = 0f, easing = 0f, at4 = 0f, under = 0f, stopped = 0f, sailed = 0f;
        var stops = new Dictionary<Hurry.Why, int>();
        var tolds = new Dictionary<Hurry.Why, int>();
        double stoppedWhen = h.StoppedWhen;
        var last = boat.transform.position;
        yield return Sit();
        float left = float.MaxValue;
        bool sitting = false;
        while (real < LongestReal)
        {
            yield return null;
            frames++;
            float dt = GameClock.FrameTookSeconds, step = GameClock.Step;
            real += dt;
            slowest = Mathf.Max(slowest, dt * 1000f);
            if (!quayKnown && made.SitesOf(seed, placed.key) is { city: { } city })
            {
                quayKnown = true;
                var seaward = new Vector3(city.seaward.x, 0f, city.seaward.y).normalized;
                target = new Vector3(placed.centre.x + city.quayEnd.x, 0f, placed.centre.y + city.quayEnd.y) + seaward * QuayOff;
                Say(F("{0}'s quay's end known: aiming {1:0} m off it at ({2:0}, {3:0})", city.name, QuayOff, target.x, target.z));
            }
            var pos = boat.transform.position;
            var moved = pos - last;
            moved.y = 0f;
            sailed += moved.magnitude;
            last = pos;
            var to = target - pos;
            to.y = 0f;
            left = to.magnitude;
            Steer(boat, pilot, to);
            Reef(boat);
            float m = GameClock.Multiplier;
            if (m >= 7.95f) at8 += step;
            else if (m > 4.05f) easing += step;
            else if (m >= 3.95f) at4 += step;
            else if (m > 1.01f) under += step;
            else stopped += step;
            if (h.StoppedWhen != stoppedWhen && !double.IsNaN(h.StoppedWhen))
            {
                stoppedWhen = h.StoppedWhen;
                stops[h.Reason] = stops.TryGetValue(h.Reason, out int n) ? n + 1 : 1;
                Say(F("stopped: {0} at ({1:0}, {2:0}), {3:0} m left, {4:0.0} real min", h.Reason, pos.x, pos.z, left, real / 60f));
            }
            if (h.Told != told)
            {
                told = h.Told;
                tolds[h.LastTold] = tolds.TryGetValue(h.LastTold, out int n) ? n + 1 : 1;
            }
            bool seated = Rest.Seated(Sailor.Mine.Pose);
            if (!seated || h.hurry.Held) sinceClear = h.Now == Hurry.Why.None ? sinceClear + dt : 0f;
            else sinceClear = 0f;
            heldFor = seated && h.hurry.Held ? heldFor + dt : 0f;
            if (!sitting && heldFor >= HeldLongest)
            {
                heldFor = 0f;
                sinceClear = SitAgainAfter;
                Say(F("still held by {0} after {1:0} real s: the crew stands and sits again", h.Now, HeldLongest));
            }
            if (!sitting && sinceClear >= SitAgainAfter)
            {
                sitting = true;
                sinceClear = 0f;
                StartCoroutine(SitAgain(seated, () => sitting = false));
            }
            if (real >= nextSay)
            {
                nextSay += SaysEvery;
                var v = boat.Body.linearVelocity;
                Say(F("{0:0.0} real min, {1:0.0} world min: {2:0} m left, {3:0.00} m/s, {4:0.00} times (its top {5:0.00}, at most {6:0.00}), the land nearest {7:0} m, a boat under way {8:0} m, {9:00.00} h, {10:0.0} frames a second and {11:0.00} world seconds a real second over the last {12:0} s",
                    real / 60f, ((float)GameClock.World - world0) / 60f, left, new Vector2(v.x, v.z).magnitude, m, h.Top, h.hurry.Most, h.LandNear, h.BoatNear, theSky.Here ? theSky.Hour : -1f,
                    (frames - lastSayFrames) / Mathf.Max(1e-3f, real - lastSayReal), (GameClock.World - lastSayWorld) / Mathf.Max(1e-3f, real - lastSayReal), real - lastSayReal));
                lastSayFrames = frames;
                lastSayReal = real;
                lastSayWorld = GameClock.World;
            }
            if (left < Arrived || boat.Afloat.Aground && left < 2f * Arrived) break;
        }
        string Count(Dictionary<Hurry.Why, int> d)
        {
            var parts = new List<string>();
            int all = 0;
            foreach (var kv in d) { parts.Add(kv.Key + " " + kv.Value); all += kv.Value; }
            return all + (parts.Count > 0 ? " (" + string.Join(", ", parts) + ")" : "");
        }
        Say(F("{0}: the {1} {2:0.0} real minutes and {3:0.0} world minutes ({4:0.00} game hours) from the start to {5:0} m from {6}, {7:0.00} km sailed; world minutes at eight times {8:0.0}, easing between {9:0.0}, at four {10:0.0}, rising or falling under four {11:0.0}, at once {12:0.0}; stops {13}; told {14}; reefed {18} times; tacked off the land {19} times, swung off it {20} looks; {15} frames, {16:0.0} a second, the slowest {17:0.0} ms",
            left < Arrived ? "ARRIVED" : boat.Afloat.Aground ? "AGROUND" : "NOT ARRIVED", boat.design.name, real / 60f, ((float)GameClock.World - world0) / 60f, ((float)GameClock.World - world0) / 3600f, left, quayKnown ? "off the quay's end" : "the city's middle", sailed / 1000f,
            at8 / 60f, easing / 60f, at4 / 60f, under / 60f, stopped / 60f, Count(stops), Count(tolds), frames, frames / Mathf.Max(1e-3f, real), slowest, reefs, landTacks, landSwings));
    }

    static IEnumerator SitAgain(bool seated, System.Action done)
    {
        if (seated) yield return Stand();
        yield return Sit();
        done();
    }

    IEnumerator Rate(Boat boat, Autopilot pilot, Vector3 centre)
    {
        var h = Hurrying.Instance;
        pilot.offWind = 120f;
        yield return Wait(10f);
        yield return Measure(boat, PlainFor, "plain, standing", h);
        yield return Sit();
        float until = GameClock.RealSeconds + 20f;
        while (GameClock.RealSeconds < until && (GameClock.Multiplier < h.hurry.Most - 0.06f || GameClock.Multiplier <= 1f)) yield return null;
        Say(F("sat: {0:0.00} times, its top {1:0.00}, at most {2:0.00}, the land nearest {3:0} m", GameClock.Multiplier, h.Top, h.hurry.Most, h.LandNear));
        yield return Measure(boat, RateFor, "hurried, seated", h);
        yield return Stand();
        yield return Wait(2f);
        yield return Measure(boat, PlainFor, "plain again, standing", h);
    }

    static IEnumerator Measure(Boat boat, float seconds, string what, Hurrying h)
    {
        float real = 0f, worstJump = 0f, mostStep = 0f;
        int frames = 0;
        double world0 = GameClock.World, time0 = GameClock.TimeAsDouble;
        var last = boat.transform.position;
        float through = 0f, most = 0f, least = float.MaxValue;
        while (real < seconds)
        {
            yield return null;
            float dt = GameClock.FrameTookSeconds, step = GameClock.Step;
            real += dt;
            frames++;
            mostStep = Mathf.Max(mostStep, step);
            var pos = boat.transform.position;
            var moved = pos - last;
            moved.y = 0f;
            last = pos;
            var v = boat.Body.linearVelocity;
            float speed = new Vector2(v.x, v.z).magnitude;
            through += speed * step;
            if (step > 1e-4f && speed > 0.05f) worstJump = Mathf.Max(worstJump, moved.magnitude / (speed * step));
            most = Mathf.Max(most, GameClock.Multiplier);
            least = Mathf.Min(least, GameClock.Multiplier);
        }
        double world = GameClock.World - world0, time = GameClock.TimeAsDouble - time0;
        Say(F("RATE {0}: {1:0.0} real s, {2} frames ({3:0.0} a second); the world's clock {4:0.00} s a real second, the physics' {5:0.00}; the multiplier {6:0.00} to {7:0.00}, the hurry at most {8:0.00}; a frame's step {9:0.000} s on the mean, {10:0.000} at most (the cap {11:0.000}); the way {12:0.00} m/s of the world's time; the largest step {13:0.00} of the way that frame; the frames carrying over {14:0.00} s eased it: {15}",
            what, real, frames, frames / Mathf.Max(1e-3f, real), world / real, time / real, least, most, h.hurry.Most, time / Mathf.Max(1, frames), mostStep, GameClock.CatchUpAtMost, through / Mathf.Max(1e-3f, (float)time), worstJump, Hurry.FrameCarries, h.hurry.Most < h.Top - 0.01f && h.hurry.Most < 8f ? "yes" : "no"));
    }

    IEnumerator Film(Boat boat, Autopilot pilot, Vector3 centre, int seed)
    {
        var h = Hurrying.Instance;
        pilot.offWind = 120f;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        double now = GameClock.World, best = double.NaN;
        string kindName = "";
        var pace = Pace.Settings;
        float shift = theSky.Here ? theSky.HourShift : 0f;
        foreach (var kind in WeatherKinds.All)
        {
            if (kind == Storms.Weather) continue;
            float lead = Mathf.Min(kind.Lead(pace), Hurrying.LooksFurthest);
            if (lead <= 0f) continue;
            double arrives = WeatherKinds.Next(kind, seed, at, now + FilmLead + lead, 0f, pace, 8 * 3600.0, 30.0, shift);
            if (double.IsNaN(arrives)) continue;
            double signs = arrives - lead;
            if (double.IsNaN(best) || signs < best)
            {
                best = signs;
                kindName = kind.ToString();
            }
        }
        if (double.IsNaN(best))
        {
            Say("FILM FAILED: no ordinary weather's signs within eight hours here");
            yield break;
        }
        GameClock.MoveWorldTo(best - FilmLead);
        Say(F("FILM the world moved to {0:0} s, {1:0} s of the world's time before {2}'s first signs at ({3:0}, {4:0})", GameClock.World, FilmLead, kindName, at.x, at.y));
        yield return Wait(8f);
        var films = Path.Combine(folder, "film");
        Directory.CreateDirectory(films);
        foreach (var old in Directory.GetFiles(films, "*.jpg")) File.Delete(old);
        yield return Sit();
        var looked = boat.transform;
        Sailor.Mine.TestLook(() => looked.position + looked.right * FilmAside - looked.forward * FilmAstern);
        var meter = SoundMeter.Instance;
        if (meter != null) meter.Record(Path.Combine(folder, "film.wav"), FilmFor);
        var full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        var small = new RenderTexture(FilmWidth, FilmHeight, 0, RenderTextureFormat.ARGB32);
        var rows = new System.Text.StringBuilder("shot,real_s,world_s,hour,times,top,told\n");
        float began = GameClock.RealSeconds, nextShot = 0f;
        int shot = 0, told = h.Told, written = 0;
        bool flip = SystemInfo.graphicsUVStartsAtTop;
        var endOfFrame = new WaitForEndOfFrame();
        while (GameClock.RealSeconds - began < FilmFor)
        {
            yield return endOfFrame;
            float t = GameClock.RealSeconds - began;
            string toldNow = "";
            if (h.Told != told)
            {
                told = h.Told;
                toldNow = h.LastTold.ToString();
                Say(F("FILM told {0} at {1:0.0} real s into the film, the whole game {2:0.00} times as fast", toldNow, t, GameClock.Multiplier));
            }
            if (t < nextShot && toldNow == "") continue;
            nextShot = Mathf.Max(nextShot + FilmEvery, t);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            Graphics.Blit(full, small);
            string file = Path.Combine(films, F("{0:0000}.jpg", shot));
            UnityEngine.Rendering.AsyncGPUReadback.Request(small, 0, TextureFormat.RGB24, done =>
            {
                if (done.hasError) return;
                var bytes = done.GetData<byte>().ToArray();
                System.Threading.Tasks.Task.Run(() =>
                {
                    if (flip)
                    {
                        int row = FilmWidth * 3;
                        var swap = new byte[row];
                        for (int y = 0; y < FilmHeight / 2; y++)
                        {
                            System.Buffer.BlockCopy(bytes, y * row, swap, 0, row);
                            System.Buffer.BlockCopy(bytes, (FilmHeight - 1 - y) * row, bytes, y * row, row);
                            System.Buffer.BlockCopy(swap, 0, bytes, (FilmHeight - 1 - y) * row, row);
                        }
                    }
                    File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(bytes, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_SRGB, FilmWidth, FilmHeight, 0, 82));
                    System.Threading.Interlocked.Increment(ref written);
                });
            });
            rows.AppendLine(F("{0},{1:0.000},{2:0.0},{3:0.00},{4:0.00},{5:0.00},{6}", shot, t, GameClock.World, theSky.Here ? theSky.Hour : -1f, GameClock.Multiplier, h.Top, toldNow));
            shot++;
        }
        float waitWritten = GameClock.RealSeconds + 20f;
        while (written < shot && GameClock.RealSeconds < waitWritten) yield return null;
        File.WriteAllText(Path.Combine(folder, "film.csv"), rows.ToString());
        full.Release();
        small.Release();
        Destroy(full);
        Destroy(small);
        Say(F("FILM {0} pictures over {1:0} real s, {2:0.0} a second; told {3} in all", shot, FilmFor, shot / FilmFor, h.Told));
        yield return Wait(1f);
        Sailor.Mine.TestLook(null);
        yield return Stand();
    }

    static IEnumerator Wait(float seconds)
    {
        float until = GameClock.RealSeconds + seconds;
        while (GameClock.RealSeconds < until) yield return null;
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
