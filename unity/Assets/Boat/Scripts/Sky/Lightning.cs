using System.Collections.Generic;
using UnityEngine;

// Lightning and thunder (D11): a storm flashes, in the cloud or down to the sea, at moments fixed
// by the seed and the shared clock (D2): the same flash for every player. How often is its own (B108,
// Storms.Flash): none in a weak one, rarely in a light one, every few seconds in a great one's heart. A flash lights the cloud
// round it (SkyCommon.hlsl), the sea (Sea.shader) and the boat (a light of its own), and a bolt is
// drawn for a strike on the sea. With the game hurried, no more than a few flashes are drawn a real
// second: the first of each stretch of the clock, the same for everyone hurried alike. Thunder
// follows by the time sound takes to come: three seconds a kilometre, so the gap tells how far the
// storm is (a sign), and comes from its bolt's bearing (HeardFrom), the far ones from a broad piece of sky. The thunder is made from numbers (ThunderSound): a rumble for any strike, a crack on top
// for a near one. A lightning charm's bolt (X24) is called here too (Call): its own path from its
// cloud to what it struck, its three strokes, its flash and its thunder by the same rule.
public class Lightning : MonoBehaviour, IRemembersTime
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
    public const string ThunderRumble = ThunderSound.Rumble, ThunderCrack = ThunderSound.Crack;

    struct Thunder
    {
        public double at;
        public float distance;
        public Vector3 from;
    }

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
    static double comingTill = double.NegativeInfinity;

    public static void ComingWithin(float seconds) => comingTill = System.Math.Max(comingTill, GameClock.World + seconds);

    static bool CanFlash(double now, int stormsInReach) => stormsInReach > 0 || called.Count > 0 || Held != null || now <= comingTill && now > comingTill - ComingLongest;

    const double ComingLongest = 60.0;
    readonly Dictionary<long, long> seen = new();
    long seenSpell;
    readonly Vector3[] path = new Vector3[18];
    Vector3[] forkedMain;
    Vector3[][] forkedBranches;
    float[] forkedBright;
    int forkedCount;
    LineRenderer[] branchLines;

    static readonly int FlashColorId = Shader.PropertyToID("_FlashColor"), FlashPlaceId = Shader.PropertyToID("_FlashPlace"),
        SeaFlashId = Shader.PropertyToID("_SeaFlash"), SeaFlashAtId = Shader.PropertyToID("_SeaFlashAt"),
        SeaFarFlashId = Shader.PropertyToID("_SeaFarFlash"), HeartsId = Shader.PropertyToID("_FlashHearts");
    readonly Vector4[] hearts = new Vector4[StormAloft.Hearts];
    static readonly Color Tint = new(0.72f, 0.82f, 1f);

    public void ClockWentBack(double was, double now)
    {
        comingTill = double.NegativeInfinity;
        coming.Clear();
        called.Clear();
        seen.Clear();
    }

    void OnEnable()
    {
        WentBack.Tells(this);
        if (Application.isPlaying)
        {
            Sounds.Ready(ThunderRumble);
            Sounds.Ready(ThunderCrack);
            if (NewSounds.On) foreach (var roll in ThunderSound.Rolls) Sounds.Ready(roll);
        }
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
            bolt = BoltLine("Lightning bolt", BoltShape.On ? BoltShape.MainPoints : path.Length);
            if (BoltShape.On)
            {
                forkedMain = new Vector3[BoltShape.MainPoints];
                forkedBranches = BoltShape.NewBranches();
                forkedBright = new float[BoltShape.MostBranches];
                branchLines = new LineRenderer[BoltShape.MostBranches];
                for (int b = 0; b < branchLines.Length; b++)
                {
                    branchLines[b] = BoltLine("Lightning branch " + b, BoltShape.BranchPoints);
                    branchLines[b].widthCurve = AnimationCurve.Linear(0f, 1f, 1f, BoltShape.BranchTipWide);
                }
            }
        }
    }

    LineRenderer BoltLine(string name, int points)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = boltMaterial;
        line.useWorldSpace = true;
        line.positionCount = points;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.alignment = LineAlignment.View;
        line.textureMode = LineTextureMode.Stretch;
        line.enabled = false;
        return line;
    }

    void OnDisable()
    {
        SkyParts.FlashNow = false;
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
        if (branchLines != null)
            foreach (var line in branchLines)
                if (line != null)
                {
                    if (Application.isPlaying) Destroy(line.gameObject);
                    else DestroyImmediate(line.gameObject);
                }
        branchLines = null;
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
        seenSpell = spellNow;

        float bright = 0f, flicker = 0f, atFlash = 0f, firstStroke = 0f, struckSince = 0f, struckH = 0f;
        Vector2? struckMiddle = null;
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
                if (since < spell && seen.TryAdd(id, n))
                {
                    coming.Add(new Thunder { at = at + distance / 343.0, distance = distance, from = toSea ? ThunderSound.From(where, StrikeFoot(sky, storm.key, n, where)) : where });
                    Seen.TryGetValue(storm.key, out var was);
                    Seen[storm.key] = (was.count == 0 ? at : was.first, was.count + 1, distance);
                }
                if (since > 0.6) continue;
                if (watchOver >= 0f && watchInStorms.Add(id)) watchFlashesInStorms++;
                if (window > 0f && !FirstInWindow(sky, storm.key, at, window)) continue;
                if (watchOver >= 0f && watchDrawn.Add(id)) watchDrawnAt.Add(watchReal);
                float s = (float)since, f = StormAloft.Flicker(s, h);
                float here = f * Mathf.Lerp(0.5f, 1f, storm.storm) / (1f + distance * distance / (reach * reach));
                if (here <= bright) continue;
                bright = here;
                atFlash = f * Mathf.Lerp(0.5f, 1f, storm.storm);
                flicker = f;
                firstStroke = BoltShape.FirstStroke(s);
                place = where;
                strike = toSea;
                strikeKey = storm.key;
                strikeSpell = n;
                struckSince = s;
                struckH = h;
                struckMiddle = storm.middle;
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
                coming.Add(new Thunder { at = k.at + distance / 343.0, distance = distance, from = ThunderSound.From(k.head, k.foot) });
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
            firstStroke = BoltShape.FirstStroke(s);
            place = k.head;
            strike = true;
            charmBolt = c;
            struckMiddle = null;
        }

        if (Held is { } held)
        {
            float d = Vector3.Distance(held.place, eye);
            bright = held.strength / (1f + d * d / (reach * reach));
            atFlash = held.strength;
            flicker = held.strength;
            firstStroke = held.strength;
            place = held.place;
            strike = held.strike;
            strikeKey = 0;
            strikeSpell = 0;
            struckMiddle = null;
        }

        Brightness = bright;
        Place = place;
        Striking = strike && bright > 0f;
        Count(bright, strike, strikeKey, strikeSpell, sky, eye);

        SkyParts.FlashNow = flicker > 0f || CanFlash(now, storms.Count);
        if (flicker > 0f)
        {
            sky.LastFlash = now;
            StormAloft.Strike(place, struckMiddle ?? new Vector2(place.x, place.z), sky.cloudTop, sky.cloudBase, struckH, struckSince, StormAloft.Shared(flicker), hearts);
            Shader.SetGlobalVectorArray(HeartsId, hearts);
        }
        float share = FlashSeen.Share(sky.Adapt);
        Shader.SetGlobalVector(FlashColorId, FlashSeen.Colour(Tint, flicker, share));
        Shader.SetGlobalVector(FlashPlaceId, new Vector4(place.x, place.y, place.z, 0f));
        Shader.SetGlobalVector(SeaFlashId, (Vector4)(Tint * (bright * 1.5f)));
        Shader.SetGlobalVector(SeaFlashAtId, new Vector4(place.x, place.z, bright > 0f ? atFlash * 1.5f : 0f, SeaFlashReach));
        float far = bright > 0f ? share * flicker * Mathf.Clamp01((new Vector2(place.x - eye.x, place.z - eye.z).magnitude - FarFrom) / FarFrom) : 0f;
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
                if (BoltShape.On) Forked(sky.seed, -7, key, k.head, k.foot);
                else bolt.SetPositions(BoltShape.Wandered(sky.seed, -7, key, k.head, k.foot, k.head.y - k.foot.y, 0.12f, path));
                bolt.widthMultiplier = Mathf.Max(0.8f, Vector3.Distance(k.foot, eye) * 0.006f);
                bolt.startColor = bolt.endColor = new Color(1f, 1f, 1f, flicker);
                CalledFoot = k.foot;
            }
            else if (bolt.enabled)
            {
                var foot = StrikeFoot(sky, strikeKey, strikeSpell, place);
                var head = new Vector3(place.x, sky.cloudBase + 150f, place.z);
                if (BoltShape.On) Forked(sky.seed, strikeKey, strikeSpell, head, foot);
                else bolt.SetPositions(BoltShape.Wandered(sky.seed, strikeKey, strikeSpell, head, foot, 130f, 1f, path));
                float distance = Vector3.Distance(foot, eye);
                bolt.widthMultiplier = Mathf.Max(5f, distance * 0.006f);
                bolt.startColor = bolt.endColor = new Color(1f, 1f, 1f, flicker);
            }
            if (branchLines != null) LightBranches(firstStroke);
        }

        for (int i = coming.Count - 1; i >= 0; i--)
        {
            if (coming[i].at > now) continue;
            if (now - coming[i].at < 1.0)
            {
                foreach (var (sound, loud) in ThunderSound.Heard(coming[i].distance, coming[i].at)) Sounds.Once(sound, HeardFrom.Place(eye, coming[i].from), loud * ThunderLevel, 1f, HeardFrom.FullWithin, HeardFrom.Gone, degreesWide: ThunderSound.DegreesWide(coming[i].distance));
            }
            coming.RemoveAt(i);
        }
        if (seen.Count > 2000) ForgetOldFlashes();
    }

    void Forked(int seed, int key, long n, Vector3 head, Vector3 foot)
    {
        forkedCount = BoltShape.Make(seed, key, n, head, foot, forkedMain, forkedBranches, forkedBright);
        bolt.SetPositions(forkedMain);
    }

    void LightBranches(float firstStroke)
    {
        for (int b = 0; b < branchLines.Length; b++)
        {
            var line = branchLines[b];
            float lit = b < forkedCount ? Mathf.Min(firstStroke, 1f) * forkedBright[b] : 0f;
            line.enabled = bolt.enabled && lit > 0.01f;
            if (!line.enabled) continue;
            line.SetPositions(forkedBranches[b]);
            line.widthMultiplier = bolt.widthMultiplier * forkedBright[b];
            line.startColor = new Color(1f, 1f, 1f, lit);
            line.endColor = new Color(1f, 1f, 1f, lit * BoltShape.BranchTipLit);
        }
    }

    readonly List<long> forgotten = new();

    void ForgetOldFlashes()
    {
        forgotten.Clear();
        foreach (var kv in seen)
            if (kv.Value < seenSpell - 1) forgotten.Add(kv.Key);
        foreach (var id in forgotten) seen.Remove(id);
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
    readonly List<Storms.Disc> flashing = new();

    const float CellSize = 0.75f;

    float ShareOfSpells(float rate) => Mathf.Min(1f, Storms.FlashesAMinute(rate) * spell / 60f);

    public static readonly Dictionary<int, (double first, int count, float distance)> Seen = new();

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
                storms.Add(new StormAt { middle = World.InScene(systems.cells[i].at), radius = systems.cells[i].radius, storm = systems.cells[i].storm, rate = Storms.Flash(CellSize, systems.cells[i].storm, 0f), key = systems.cells[i].key });
        Storms.Flashing(systems, flashing);
        foreach (var site in flashing)
        {
            if ((World.InScene(site.at) - new Vector2(eye.x, eye.z)).sqrMagnitude < 60000f * 60000f)
                storms.Add(new StormAt { middle = World.InScene(site.at), radius = Storms.Radius(site.size) * Storms.TopsWide, storm = site.size, rate = site.flash, key = site.key });
        }
        var ruin = systems.ruin;
        if (ruin.on && ruin.Flash > 0f && (World.InScene(ruin.disc.at) - new Vector2(eye.x, eye.z)).sqrMagnitude < 60000f * 60000f)
            storms.Add(new StormAt { middle = World.InScene(ruin.disc.at), radius = Storms.Radius(ruin.disc.size) * Storms.TopsWide, storm = ruin.disc.size, rate = ruin.Flash, key = RuiningStorm.Key });
        for (int i = 0; systems.line != null && i < systems.line.count; i++)
        {
            var disc = systems.line.discs[i];
            float rate = Storms.Flash(disc.size, disc.storm, disc.towers);
            if (rate > 0f && (World.InScene(disc.at) - new Vector2(eye.x, eye.z)).sqrMagnitude < 60000f * 60000f)
                storms.Add(new StormAt { middle = World.InScene(disc.at), radius = Storms.Radius(disc.size) * Storms.TopsWide, storm = disc.size, rate = rate, key = systems.line.keys[i] });
        }
    }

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

    static float Unit(int seed, int key, long spell, int i) => Seeded.Unit(seed, unchecked(key + 1), (int)spell, i);
}
