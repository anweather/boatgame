using System.Collections.Generic;
using UnityEngine;

// Lightning and thunder (D11): a storm flashes, in the cloud or down to the sea, at moments fixed
// by the seed and the shared clock (D2): the same flash for every player. How often is its own (B108,
// Storms.Flash): none in a weak one, rarely in a light one, every few seconds in a great one's heart. A flash lights the cloud
// round it (SkyCommon.hlsl), the sea (Sea.shader) and the boat (a light of its own), and a bolt is
// drawn for a strike on the sea. With the game hurried, no more than a few flashes are drawn a real
// second: the first of each stretch of the clock, the same for everyone hurried alike. Thunder
// follows by the time sound takes to come: three seconds a kilometre, so the gap tells how far the
// storm is (a sign). The thunder is made from numbers here: a rumble for any strike, a crack on top
// for a near one. A lightning charm's bolt (X24) is called here too (Call): its own path from its
// cloud to what it struck, its three strokes, its flash and its thunder by the same rule.
public class Lightning : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public Shader boltShader;
    [Tooltip("The clock is cut into spells this long (s); a storm flashes at most once a spell, as often as its kind, its strength and its life say (Storms.Flash).")]
    public float spell = 2.4f;
    [Tooltip("How far a flash lights the sea and the boat as brightly as half its full light (m).")]
    public float reach = 4000f;
    public const float DrawnApart = 0.5f;
    public const float SeaFlashReach = 2500f;

    Light lamp;
    LineRenderer bolt;
    Material boltMaterial;
    public const float ThunderLevel = 0.5f;
    public const string ThunderRumble = "Thunder: rumble", ThunderCrack = "Thunder: crack";

    struct Thunder
    {
        public double at;
        public float distance;
    }

    /// <summary>How brightly the flash going on now lights the view (0 none), where it is, and whether it strikes the sea.</summary>
    public float Brightness { get; private set; }
    public const float CloudKeeps = 0.93f, FarFrom = 6000f;
    float kept;
    Vector3 keptAt;
    public Vector3 Place { get; private set; }
    public bool Striking { get; private set; }
    public static (Vector3 place, bool strike, float strength)? Held;

    readonly List<Thunder> coming = new();

    struct Called
    {
        public double at;
        public Vector3 foot, head;
        public bool heard;
    }

    static readonly List<Called> called = new();
    public static int Calls { get; private set; }
    public static Vector3 CalledFoot { get; private set; }

    public static void Call(Vector3 foot, Vector3 head, double at)
    {
        called.Add(new Called { at = at, foot = foot, head = head });
        Calls++;
    }
    readonly HashSet<long> seen = new();
    readonly Vector3[] path = new Vector3[18];

    static readonly int FlashColorId = Shader.PropertyToID("_FlashColor"), FlashPlaceId = Shader.PropertyToID("_FlashPlace"),
        SeaFlashId = Shader.PropertyToID("_SeaFlash"), SeaFlashAtId = Shader.PropertyToID("_SeaFlashAt"),
        SeaFarFlashId = Shader.PropertyToID("_SeaFarFlash");
    static readonly Color Tint = new(0.72f, 0.82f, 1f);

    void OnEnable()
    {
        var lampGo = new GameObject("Lightning light") { hideFlags = HideFlags.DontSave };
        lampGo.transform.SetParent(transform, false);
        lamp = lampGo.AddComponent<Light>();
        lamp.type = LightType.Directional;
        lamp.shadows = LightShadows.None;
        lamp.color = Tint;
        lamp.intensity = 0f;
        lamp.enabled = false;

        if (boltShader != null)
        {
            boltMaterial = new Material(boltShader) { hideFlags = HideFlags.DontSave };
            var boltGo = new GameObject("Lightning bolt") { hideFlags = HideFlags.DontSave };
            boltGo.transform.SetParent(transform, false);
            bolt = boltGo.AddComponent<LineRenderer>();
            bolt.sharedMaterial = boltMaterial;
            bolt.useWorldSpace = true;
            bolt.positionCount = path.Length;
            bolt.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bolt.receiveShadows = false;
            bolt.alignment = LineAlignment.View;
            bolt.textureMode = LineTextureMode.Stretch;
            bolt.enabled = false;
        }
    }

    void OnDisable()
    {
        Shader.SetGlobalVector(FlashColorId, Vector4.zero);
        Shader.SetGlobalVector(SeaFlashId, Vector4.zero);
        Shader.SetGlobalVector(SeaFlashAtId, Vector4.zero);
        Shader.SetGlobalVector(SeaFarFlashId, Vector4.zero);
        foreach (var o in new Object[] { lamp != null ? lamp.gameObject : null, bolt != null ? bolt.gameObject : null, boltMaterial })
            if (o != null)
            {
                if (Application.isPlaying) Destroy(o);
                else DestroyImmediate(o);
            }
    }

    void Update()
    {
        using var cost = Cost.Of("Lightning.Update");
        var sky = theSky.InScene;
        var cam = Camera.main;
        if (sky == null || cam == null || !Application.isPlaying) return;
        double now = GameClock.World;
        var eye = cam.transform.position;
        long spellNow = (long)System.Math.Floor(now / spell);

        // The brightest flash going on now, of every storm round the view.
        float bright = 0f, flicker = 0f, atFlash = 0f;
        Vector3 place = Vector3.zero;
        bool strike = false;
        int strikeKey = 0;
        long strikeSpell = 0;
        Gather(sky, eye);
        float window = DrawingWindow;
        foreach (var storm in storms)
            for (long n = spellNow - 1; n <= spellNow; n++)
            {
                if (!Flash(sky, storm, n, out double at, out var where, out bool toSea, out float h)) continue;
                double since = now - at;
                if (since < 0.0) continue;
                float distance = Vector3.Distance(where, eye);
                long id = storm.key * 1000003L + n;
                if (since < spell && seen.Add(id))
                {
                    coming.Add(new Thunder { at = at + distance / 343.0, distance = distance });
                    Seen.TryGetValue(storm.key, out var was);
                    Seen[storm.key] = (was.count == 0 ? at : was.first, was.count + 1, distance);
                }
                if (since > 0.6) continue;
                if (watchOver >= 0f && watchInStorms.Add(id)) watchFlashesInStorms++;
                if (window > 0f && !FirstInWindow(sky, storm.key, at, window)) continue;
                if (watchOver >= 0f && watchDrawn.Add(id)) watchDrawnAt.Add(watchReal);
                // Two or three strokes down the same path, each dying away.
                float s = (float)since, f = Mathf.Exp(-s / 0.04f);
                float second = 0.08f + 0.07f * h, third = 0.2f + 0.12f * h;
                if (s > second) f += 0.7f * Mathf.Exp(-(s - second) / 0.04f);
                if (s > third) f += 0.5f * Mathf.Exp(-(s - third) / 0.05f);
                f = Mathf.Min(f, 1f);
                float here = f * Mathf.Lerp(0.5f, 1f, storm.storm) / (1f + distance * distance / (reach * reach));
                if (here <= bright) continue;
                bright = here;
                atFlash = f * Mathf.Lerp(0.5f, 1f, storm.storm);
                flicker = f;
                place = where;
                strike = toSea;
                strikeKey = storm.key;
                strikeSpell = n;
            }

        int charmBolt = -1;
        for (int c = called.Count - 1; c >= 0; c--)
        {
            var k = called[c];
            double since = now - k.at;
            if (since < 0.0) continue;
            float distance = Vector3.Distance(k.foot, eye);
            if (!k.heard)
            {
                coming.Add(new Thunder { at = k.at + distance / 343.0, distance = distance });
                k.heard = true;
                called[c] = k;
            }
            if (since > 0.6)
            {
                called.RemoveAt(c);
                if (charmBolt > c) charmBolt--;
                continue;
            }
            float s = (float)since, f = Mathf.Exp(-s / 0.04f);
            if (s > 0.08f) f += 0.8f * Mathf.Exp(-(s - 0.08f) / 0.04f);
            if (s > 0.17f) f += 0.6f * Mathf.Exp(-(s - 0.17f) / 0.05f);
            f = Mathf.Min(f, 1f);
            float here = f / (1f + distance * distance / (reach * reach));
            if (here <= bright) continue;
            bright = here;
            atFlash = f;
            flicker = f;
            place = k.head;
            strike = true;
            charmBolt = c;
        }

        if (Held is { } held)
        {
            float d = Vector3.Distance(held.place, eye);
            bright = held.strength / (1f + d * d / (reach * reach));
            atFlash = held.strength;
            flicker = held.strength;
            place = held.place;
            strike = held.strike;
            strikeKey = 0;
            strikeSpell = 0;
        }

        Brightness = bright;
        Place = place;
        Striking = strike && bright > 0f;
        Count(bright, strike, strikeKey, strikeSpell, sky, eye);

        // The light: in the cloud round the flash, on the sea, and on the boat from where the flash is.
        Shader.SetGlobalVector(FlashColorId, (Vector4)(Tint * (flicker * 2.2f)));
        Shader.SetGlobalVector(FlashPlaceId, new Vector4(place.x, place.y, place.z, 0f));
        Shader.SetGlobalVector(SeaFlashId, (Vector4)(Tint * (bright * 1.5f)));
        Shader.SetGlobalVector(SeaFlashAtId, new Vector4(place.x, place.z, bright > 0f ? atFlash * 1.5f : 0f, SeaFlashReach));
        float far = bright > 0f ? flicker * Mathf.Clamp01((new Vector2(place.x - eye.x, place.z - eye.z).magnitude - FarFrom) / FarFrom) : 0f;
        kept *= CloudKeeps;
        if (far > 0f && far >= kept) { kept = far; keptAt = place; }
        Shader.SetGlobalVector(SeaFarFlashId, new Vector4(keptAt.x, keptAt.y, keptAt.z, kept > 0.005f ? kept : 0f));
        lamp.enabled = bright > 0.01f;
        if (lamp.enabled)
        {
            lamp.intensity = bright * 4f;
            lamp.transform.rotation = Quaternion.LookRotation((eye - place).normalized + Vector3.down * 0.4f);
        }
        if (bolt != null)
        {
            bolt.enabled = strike && flicker > 0.04f;
            if (bolt.enabled && charmBolt >= 0 && charmBolt < called.Count)
            {
                var k = called[charmBolt];
                long key = (long)System.Math.Floor(k.at * 60.0);
                for (int i = 0; i < path.Length; i++)
                {
                    float t = i / (path.Length - 1f), wander = Mathf.Sin(t * Mathf.PI) * (k.head.y - k.foot.y) * 0.12f;
                    path[i] = Vector3.Lerp(k.head, k.foot, t) + new Vector3(Unit(sky.seed, -7, key, 10 + i) - 0.5f, 0f, Unit(sky.seed, -7, key, 40 + i) - 0.5f) * wander;
                }
                bolt.SetPositions(path);
                bolt.widthMultiplier = Mathf.Max(0.8f, Vector3.Distance(k.foot, eye) * 0.006f);
                bolt.startColor = bolt.endColor = new Color(1f, 1f, 1f, flicker);
                CalledFoot = k.foot;
            }
            else if (bolt.enabled)
            {
                // A crooked path from the cloud's base to the sea, the same for every stroke of the flash.
                var foot = StrikeFoot(sky, strikeKey, strikeSpell, place);
                var head = new Vector3(place.x, sky.cloudBase + 150f, place.z);
                for (int i = 0; i < path.Length; i++)
                {
                    float t = i / (path.Length - 1f), wander = Mathf.Sin(t * Mathf.PI) * 130f;
                    path[i] = Vector3.Lerp(head, foot, t) + new Vector3(Unit(sky.seed, strikeKey, strikeSpell, 10 + i) - 0.5f, 0f, Unit(sky.seed, strikeKey, strikeSpell, 40 + i) - 0.5f) * wander;
                }
                bolt.SetPositions(path);
                float distance = Vector3.Distance(foot, eye);
                bolt.widthMultiplier = Mathf.Max(5f, distance * 0.006f);
                bolt.startColor = bolt.endColor = new Color(1f, 1f, 1f, flicker);
            }
        }

        // The thunder, when its sound has come this far.
        for (int i = coming.Count - 1; i >= 0; i--)
        {
            if (coming[i].at > now) continue;
            if (now - coming[i].at < 1.0)
            {
                float d = coming[i].distance;
                Sounds.Once(ThunderRumble, null, Mathf.Clamp01(2200f / d) * ThunderLevel);
                if (d < 2500f) Sounds.Once(ThunderCrack, null, Mathf.Clamp01(700f / d) * ThunderLevel);
            }
            coming.RemoveAt(i);
        }
        if (seen.Count > 2000) seen.Clear();
    }

    static float watchOver = -1f;
    static readonly HashSet<long> watchLitFlashes = new();
    static int watchFlashes;
    static readonly List<float> watchStrikes = new();
    static readonly HashSet<long> watchStruck = new();
    static readonly HashSet<long> watchInStorms = new(), watchDrawn = new();
    static readonly List<float> watchDrawnAt = new();
    static int watchFlashesInStorms;
    static float watchReal;

    float DrawingWindow
    {
        get
        {
            float rate = GameClock.Speed * GameClock.Multiplier;
            return rate > 1f ? DrawnApart * rate : 0f;
        }
    }

    bool FirstInWindow(Sky sky, int key, double at, float window)
    {
        double from = System.Math.Floor(at / window) * window;
        long first = (long)System.Math.Floor(from / spell), last = (long)System.Math.Floor(at / spell);
        foreach (var other in storms)
            for (long n = first; n <= last; n++)
                if (Flash(sky, other, n, out double when, out _, out _, out _) && when >= from && (when < at || when == at && other.key < key))
                    return false;
        return true;
    }

    public static void Watch(float over)
    {
        watchOver = over;
        watchInStorms.Clear();
        watchDrawn.Clear();
        watchDrawnAt.Clear();
        watchFlashesInStorms = 0;
        watchReal = 0f;
        watchLitFlashes.Clear();
        watchFlashes = 0;
        watchStrikes.Clear();
        watchStruck.Clear();
    }

    public static string Watched()
    {
        watchStrikes.Sort();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var near = watchStrikes.FindAll(d => d < 1000f).Count;
        int most = 0;
        for (int i = 0, j = 0; i < watchDrawnAt.Count; i++)
        {
            while (watchDrawnAt[i] - watchDrawnAt[j] >= 1f) j++;
            most = Mathf.Max(most, i - j + 1);
        }
        return string.Format(inv, "lit over {0:0.00} by {1} flashes; {2} strikes on the sea, {3} within 1 km; nearest {4}; {5} flashes in the storms, {6} drawn in {7:0.0} real s ({8:0.00} a real second, at most {9} in one)",
            watchOver, watchFlashes, watchStrikes.Count, near,
            watchStrikes.Count > 0 ? string.Join(", ", watchStrikes.ConvertAll(d => d.ToString("0", inv))) + " m" : "none",
            watchFlashesInStorms, watchDrawnAt.Count, watchReal, watchDrawnAt.Count / Mathf.Max(watchReal, 0.001f), most);
    }

    void Count(float bright, bool strike, int key, long n, Sky sky, Vector3 eye)
    {
        if (watchOver < 0f) return;
        watchReal += GameClock.FrameTookSeconds;
        if (bright > watchOver && watchLitFlashes.Add(key * 1000003L + n)) watchFlashes++;
        if (strike && bright > 0f && watchStruck.Add(key * 1000003L + n))
        {
            var foot = StrikeFoot(sky, key, n, Place);
            watchStrikes.Add(Vector2.Distance(new Vector2(foot.x, foot.z), new Vector2(eye.x, eye.z)));
        }
    }

    Vector3 StrikeFoot(Sky sky, int key, long n, Vector3 place)
    {
        float sea = SkyFaces.SeaLevel;
        return new Vector3(place.x + (Unit(sky.seed, key, n, 6) - 0.5f) * 500f, sea, place.z + (Unit(sky.seed, key, n, 7) - 0.5f) * 500f);
    }

    struct StormAt
    {
        public Vector2 middle;
        public float radius, storm, rate;
        public int key;
    }

    readonly List<StormAt> storms = new();

    const float CellSize = 0.75f;

    float ShareOfSpells(float rate) => Mathf.Min(1f, Storms.FlashesAMinute(rate) * spell / 60f);

    public static readonly Dictionary<int, (double first, int count, float distance)> Seen = new();

    // The storms that can flash: the weather's storm cells, or (the weather set by hand to a storm, for
    // the test's views) one over the view.
    void Gather(Sky sky, Vector3 eye)
    {
        storms.Clear();
        if (sky.force is { } forced)
        {
            if (forced.storm > 0.4f)
                storms.Add(new StormAt { middle = new Vector2(Mathf.Round(eye.x / 1000f) * 1000f, Mathf.Round(eye.z / 1000f) * 1000f), radius = 5000f, storm = forced.storm, rate = Storms.Flash(forced.size > 0f ? forced.size : 1f, forced.storm, 0f), key = 9999 });
            return;
        }
        var systems = sky.Systems;
        for (int i = 0; i < systems.cellCount; i++)
            if (systems.cells[i].storm > 0.35f)
                storms.Add(new StormAt { middle = systems.cells[i].at, radius = systems.cells[i].radius, storm = systems.cells[i].storm, rate = Storms.Flash(CellSize, systems.cells[i].storm, 0f), key = i });
        for (int i = 0; i < Storms.Count(systems); i++)
        {
            var site = systems.sites[i];
            if (site.flash > 0f && (site.at - new Vector2(eye.x, eye.z)).sqrMagnitude < 60000f * 60000f)
                storms.Add(new StormAt { middle = site.at, radius = Storms.CloudRadius, storm = site.size, rate = site.flash, key = site.key });
        }
    }

    // Whether a storm flashes in a spell of the clock, and if so when, where, whether it strikes the sea,
    // and a number for its strokes' timing: all fixed by the seed.
    bool Flash(Sky sky, StormAt storm, long n, out double at, out Vector3 where, out bool toSea, out float h)
    {
        at = 0.0;
        where = Vector3.zero;
        toSea = false;
        h = 0f;
        if (Unit(sky.seed, storm.key, n, 0) >= ShareOfSpells(storm.rate)) return false;
        at = (n + 0.8 * Unit(sky.seed, storm.key, n, 1)) * spell;
        float turn = Unit(sky.seed, storm.key, n, 2) * Mathf.PI * 2f, outward = Mathf.Pow(Unit(sky.seed, storm.key, n, 3), 2f) * storm.radius * 0.85f;
        var spot = storm.middle + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * outward;
        where = new Vector3(spot.x, sky.cloudBase + 600f, spot.y);
        toSea = Unit(sky.seed, storm.key, n, 5) < 0.45f;
        h = Unit(sky.seed, storm.key, n, 4);
        return true;
    }

    /// <summary>When the next strike on the sea begins after a time on the shared clock, among the storms
    /// round the view now (or a negative number if there is none soon): for tests and the test's views.</summary>
    public double NextStrike(double after)
    {
        var sky = theSky.InScene;
        var cam = Camera.main;
        if (sky == null || cam == null) return -1.0;
        Gather(sky, cam.transform.position);
        double best = -1.0;
        long first = (long)System.Math.Floor(after / spell);
        foreach (var storm in storms)
            for (long n = first; n < first + 60; n++)
                if (Flash(sky, storm, n, out double at, out _, out bool toSea, out _) && toSea && at > after && (best < 0.0 || at < best))
                {
                    best = at;
                    break;
                }
        return best;
    }

    // Thunder's rumble: deep noise that swells at once and rolls away over seconds, in lumps.
    public static AudioClip Rumble()
    {
        const int rate = 22050;
        var data = new float[rate * 8];
        uint state = 987654321u;
        float low = 0f, lower = 0f, lump = 0f, peak = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            low += (White(ref state) - low) * 0.03f;
            lower += (low - lower) * 0.03f;
            lump += (White(ref state) - lump) * 0.0006f;
            float swell = (1f - Mathf.Exp(-t / 0.06f)) * Mathf.Exp(-t / 2.4f) * Mathf.Clamp(1f + lump * 45f, 0.25f, 2f);
            data[i] = lower * swell;
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
        var clip = AudioClip.Create(ThunderRumble, data.Length, 1, rate, false);
        clip.hideFlags = HideFlags.DontSave;
        clip.SetData(data, 0);
        return clip;
    }

    // A near strike's crack: a sharp tearing burst.
    public static AudioClip Crack()
    {
        const int rate = 22050;
        var data = new float[rate];
        uint state = 192837465u;
        float low = 0f, peak = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate, white = White(ref state);
            low += (white - low) * 0.25f;
            data[i] = (white * 0.5f + low) * (Mathf.Exp(-t / 0.05f) + 0.35f * Mathf.Exp(-t / 0.3f));
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
        var clip = AudioClip.Create(ThunderCrack, data.Length, 1, rate, false);
        clip.hideFlags = HideFlags.DontSave;
        clip.SetData(data, 0);
        return clip;
    }

    static float White(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state >> 8) / 8388608f - 1f;
    }

    // A fixed number in [0, 1) from the seed, a storm, a spell of the clock and an index (no randomness, D2).
    static float Unit(int seed, int key, long spell, int i) => Seeded.Unit(seed, unchecked(key + 1), (int)spell, i);
}
