using System.Collections.Generic;
using UnityEngine;

// The ship's patches seen (X15, D38; the user: "the boat surfaces, the meshes, the material"; "our own material for built things"): her cut (BoatPatches.Ship) stepped on the host or a lone player every patch step of the game clock by the weather here (rain, sun, wind) and the sea round her hull (every SoaksEvery, her waterline from the sea's height at her bow, middle and stern), with PatchFire for what starts a fire, and her broken hull patches leaking into her bilge by themselves every LeaksEvery as far as the sea stands over each (BoatFire.Leak, B373: a patch under the sea leaks, one over it only while a crest or her heel puts it under); written into a 3D texture in her own frame on the graphics card, a cell a patch (CellSize) and each patch owning the empty cells round it (worked out once), only the cells whose patch changed sent (KitPatchCells.Scatter), which the building kit's material reads (Kit.shader, KitPatches.hlsl: wet darker and glossier, scorched brown, charred black, burning aglow, burnt through or broken a dark charred void (a row broken all round, a masthead blown off, cut away), cut away where something drawn lies past it: a deck above her lower deck opens onto the deck or room below, and a sail; never her lower deck, over the hold, or her hull, which are not drawn from inside, so never the sea or its bed (the glossary's patch, X20; Openings, alpha ThereAndOpens); flames, smoke and steam drawn at the burning, smoking and steaming patches a few at a time, with one light at the fire's middle. The debug page lights a fire, wets the deck and puts it out (Light, WetDeck, Douse); the bench's ship-fire view lights 500 across her decks and holds the fire still (LightAcrossDeck, Held). Shared (X17): the host (or a lone player) steps her patches and sends what changed four times a second (HostPatchShare, IPatchShare, so lockstep may take its place), a guest steps nothing, takes what comes and asks once for the whole set (PatchesAsk), and a guest's deed (light, wet, douse) goes to the host (Deed). Only the ship for now: the shader takes one thing's patches.
public class PatchesShown : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float CellSize = 0.25f, WritesEvery = 0.25f, EmitsEvery = 0.1f, FlamesAtOnce = 90, SmokesAtOnce = 10, SoaksEvery = 2f;
    public const int SailReach = 3;
    public const float FlatWithin = 0.02f, AboveTheHold = 0.3f;
    public const byte There = 255, ThereAndOpens = 160, ThereAndBroken = 240, NearABreak = 248;
    public const int NearAlong = 5, NearAcross = 2;
    public const float SpurtsPerLitre = 30f;

    public static PatchesShown Instance { get; private set; }


    public Patches Set { get; private set; }
    public IPatchShare Share { get; private set; }
    public long BytesTaken { get; private set; }
    bool keeper, asked;
    public bool Held { get; set; }
    public PatchWeather Weather { get; private set; }
    public PatchFire Fire { get; private set; }
    public int Burning => Set != null ? Set.BurningCount : 0;

    Boat boat;
    RenderTexture tex;
    int[] ownedFrom, owned;
    uint[] shownAs;
    Change[] changes = new Change[0];
    ComputeBuffer changeBuffer;
    Vector3 min, size;
    Vector3Int n;
    float owed, nextWrite, nextEmit, nextSoak, nextLeak;
    FireHarm harmed;
    int[] hull;
    bool[] isHull, nearBreak;
    int breaksSeen = -1;
    ParticleSystem spurt;
    GameObject pieces;
    Material splinterWood;
    public const float LeaksEvery = 0.25f;
    public int Holes { get; private set; }
    public int Leaks { get; private set; }
    public float LeakLitres { get; private set; }
    int burnStride, smokeStride;
    ParticleSystem flames, smoke;
    Light glow;

    void OnEnable()
    {
        Instance = this;
        boat = GetComponent<Boat>();
        if (Set == null) Make();
        PatchThings.Keep(Kept, Set);
    }

    public const string Kept = "the ship";

    void OnDisable()
    {
        Out();
        if (Instance == this)
        {
            Instance = null;
            KitPatches.Hide();
        }
    }

    void OnDestroy()
    {
        if (PatchThings.Of(Kept)?.set == Set) PatchThings.Forget(Kept);
        if (tex != null)
        {
            tex.Release();
            Destroy(tex);
        }
        changeBuffer?.Release();
    }

    struct Change
    {
        public uint cell, value;
    }

    bool[] opens;

    public bool OpensOnto(int i) => opens != null && opens[i];

    void Openings()
    {
        opens = new bool[Set.Count];
        foreach (var skin in Set.Skins)
        {
            var part = BoatPatches.RoleOf(skin).part;
            bool open = part == BoatPatches.Part.Sail;
            if (part == BoatPatches.Part.Other && skin.Count > 0)
            {
                float low = float.MaxValue, high = float.MinValue;
                for (int i = skin.first; i < skin.first + skin.Count; i++)
                {
                    float y = Set.PlaceOf(i).y;
                    low = Mathf.Min(low, y);
                    high = Mathf.Max(high, y);
                }
                open = high - low < FlatWithin && low > ShipPlan.LowerDeck + AboveTheHold;
            }
            for (int i = skin.first; i < skin.first + skin.Count; i++) opens[i] = open;
        }
    }

    void Own()
    {
        Openings();
        var owner = new int[n.x * n.y * n.z];
        for (int c = 0; c < owner.Length; c++) owner[c] = -1;
        var lists = new List<int>[Set.Count];
        for (int i = 0; i < Set.Count; i++) lists[i] = new List<int>();
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < Set.Count; i++)
            {
                var g = Cell(Set.PlaceOf(i));
                int r = BoatPatches.RoleOf(Set.SkinOf(i)).part == BoatPatches.Part.Sail ? SailReach : 1;
                for (int dz = -r; dz <= r; dz++)
                    for (int dy = -r; dy <= r; dy++)
                        for (int dx = -r; dx <= r; dx++)
                        {
                            bool own = dx == 0 && dy == 0 && dz == 0;
                            if (own != (pass == 0)) continue;
                            int x = g.x + dx, y = g.y + dy, z = g.z + dz;
                            if (x < 0 || y < 0 || z < 0 || x >= n.x || y >= n.y || z >= n.z) continue;
                            int c = (z * n.y + y) * n.x + x;
                            if (owner[c] >= 0) continue;
                            owner[c] = i;
                            lists[i].Add(c);
                        }
            }
        ownedFrom = new int[Set.Count + 1];
        int total = 0;
        for (int i = 0; i < Set.Count; i++)
        {
            ownedFrom[i] = total;
            total += lists[i].Count;
        }
        ownedFrom[Set.Count] = total;
        owned = new int[total];
        for (int i = 0; i < Set.Count; i++) lists[i].CopyTo(owned, ownedFrom[i]);
        shownAs = new uint[Set.Count];
    }

    void Make()
    {
        Set = BoatPatches.Ship();
        Weather = new PatchWeather(Set);
        Fire = new PatchFire(Weather);
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        for (int i = 0; i < Set.Count; i++)
        {
            lo = Vector3.Min(lo, Set.PlaceOf(i));
            hi = Vector3.Max(hi, Set.PlaceOf(i));
        }
        min = lo - Vector3.one * (CellSize * 1.5f);
        n = new Vector3Int(Cells(hi.x - min.x), Cells(hi.y - min.y), Cells(hi.z - min.z));
        size = new Vector3(n.x, n.y, n.z) * CellSize;
        tex = KitPatchCells.Cells(n, "Ship patches");
        Own();
        hull = BoatFire.HullOf(Set);
        isHull = new bool[Set.Count];
        nearBreak = new bool[Set.Count];
        foreach (int i in hull) isHull[i] = true;
        spurt = Particles("Ship's leaks", SmokeMaterial(), 900);
        var pour = spurt.GetComponent<ParticleSystemRenderer>();
        pour.renderMode = ParticleSystemRenderMode.Stretch;
        pour.velocityScale = 0.08f;
        pour.lengthScale = 1.2f;
        var falls = spurt.main;
        falls.gravityModifier = 0.3f;
        flames = Particles("Ship flames", FireOption.For(Village.Instance != null ? Village.Instance.FlameMaterial : null, "ship"), FlamesMost);
        Flames(flames);
        FireOption.Streams(flames.GetComponent<ParticleSystemRenderer>());
        if (FireOption.Big) FireOption.Masses(flames);
        var smokeShader = Shader.Find("Boat/Smoke");
        smoke = Particles("Ship smoke", smokeShader != null ? new Material(smokeShader) { hideFlags = HideFlags.DontSave } : null, 300);
        if (smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial is { } sheet)
        {
            sheet.SetFloat("_Sheet", 1f);
            sheet.SetFloat("_SheetFrom", SmokeFadesFrom);
            sheet.SetFloat("_SheetTo", SmokeFadesTo);
        }
        var lightGo = new GameObject("Ship fire's light");
        lightGo.transform.SetParent(transform, false);
        glow = lightGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.4f, 0.12f);
        FireShadow.Cast(glow, 0.8f);
        glow.enabled = false;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PATCHES the ship: {0} patches in {1} skins, a texture of {2} x {3} x {4} cells", Set.Count, Set.Skins.Count, n.x, n.y, n.z));
    }

    static Material SmokeMaterial()
    {
        var shader = Shader.Find("Boat/Smoke");
        return shader != null ? new Material(shader) { hideFlags = HideFlags.DontSave } : null;
    }

    static int Cells(float metres) => Mathf.CeilToInt(metres / CellSize) + 3;

    ParticleSystem Particles(string name, Material material, int most)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(name.Length * 7919 + 3);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        var root = name.Contains("smoke") ? new Color(0.55f, 0.54f, 0.53f) : Color.white;
        g.SetKeys(new[] { new GradientColorKey(root, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = name.Contains("smoke") ? new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1.4f), new Keyframe(1f, 2.6f))) : FlameLife.Size;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        return ps;
    }

    public const float SmokeAbove = 0.5f, SmokeFadesFrom = 3f, SmokeFadesTo = 8f;

    static void Flames(ParticleSystem ps)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.08f;
        r.lengthScale = 1.8f;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.55f;
        noise.frequency = 1.6f;
        noise.scrollSpeed = 0.8f;
        noise.quality = ParticleSystemNoiseQuality.Low;
        var fade = ps.colorOverLifetime;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.92f, 0.62f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.3f), new GradientColorKey(new Color(0.75f, 0.18f, 0.05f), 0.75f), new GradientColorKey(new Color(0.3f, 0.06f, 0.02f), 1f) },
            FlameLife.Fades);
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.size = FlameLife.Size;
    }

    void Update()
    {
        using var cost = Cost.Of("PatchesShown.Update");
        bool shown = boat != null && !boat.Stowed && gameObject.activeInHierarchy;
        if (!shown)
        {
            KitPatches.Hide();
            return;
        }
        if (Share == null || keeper != Shared.Keeper)
        {
            keeper = Shared.Keeper;
            Share = new HostPatchShare(Set, keeper);
            asked = false;
        }
        if (keeper)
        {
            if (!Held) Step();
            var due = Share.Due();
            if (due != null && Shared.Together && Shared.Joined) Shared.Send.Patches(due);
        }
        else
        {
            if (!asked && Shared.Crew)
            {
                asked = true;
                Shared.Send.PatchesAsk();
            }
            if (GameClock.Reached(nextLeak) && HarmOf() is { } seen)
            {
                nextLeak = GameClock.Next(LeaksEvery);
                seen.Watch();
                seen.Rig();
            }
        }
        if (GameClock.Reached(nextWrite))
        {
            nextWrite = GameClock.Next(WritesEvery);
            Write();
        }
        var box = Matrix4x4.Scale(new Vector3(1f / size.x, 1f / size.y, 1f / size.z)) * Matrix4x4.Translate(-min) * transform.worldToLocalMatrix;
        KitPatches.Show(tex, box, GameClock.Time);
        KitPatches.Holes(n);
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            Emit();
        }
    }

    void Step()
    {
        using var cost = Cost.Of("PatchesShown.Step");
        owed += GameClock.Step;
        float step = Set.StepSeconds;
        int most = 8;
        var sky = theSky;
        var sea = theSea;
        var at = transform.position;
        float rain = 0f, sun = 0f, wind = 0f;
        if (sky.Here)
        {
            var l = sky.WeatherAt(new Vector2(at.x, at.z));
            rain = Mathf.Max(l.Rain, l.rainSheet);
            sun = sky.Hour > 6f && sky.Hour < 18f ? Mathf.Clamp01(sky.SunThroughHere) : 0f;
        }
        if (sea.Here) wind = Mathf.Clamp01(sea.WindAt(at).magnitude / 8f);
        if (sea.Here && GameClock.Reached(nextSoak))
        {
            nextSoak = GameClock.Next(SoaksEvery);
            using var soak = Cost.Of("PatchesShown.Soak");
            float bowZ = min.z + size.z, sternZ = min.z;
            float WaterAt(float z)
            {
                var w = transform.TransformPoint(new Vector3(0f, 0f, z));
                return transform.InverseTransformPoint(new Vector3(w.x, sea.HeightAt(w), w.z)).y;
            }
            float bow = WaterAt(bowZ), middle = WaterAt((bowZ + sternZ) * 0.5f), stern = WaterAt(sternZ);
            Weather.SoakUnder(p =>
            {
                float t = Mathf.InverseLerp(sternZ, bowZ, p.z);
                return t < 0.5f ? Mathf.Lerp(stern, middle, t * 2f) : Mathf.Lerp(middle, bow, t * 2f - 1f);
            });
        }
        if (sea.Here && GameClock.Reached(nextLeak))
        {
            nextLeak = GameClock.Next(LeaksEvery);
            Leak(sea);
        }
        while (owed >= step && most-- > 0)
        {
            owed -= step;
            using var fireStep = Cost.Of("PatchesShown.FireStep");
            Fire.Step(rain, sun, wind);
        }
        if (owed > step * 8f) owed = 0f;
    }

    public FireHarm HarmOf()
    {
        if (harmed != null || Set == null || boat == null || boat.Step == null) return harmed;
        harmed = new FireHarm(Set, boat.Step.Sails, boat.MastCount);
        return harmed;
    }

    public bool MastDown(int m) => harmed != null && harmed.MastDown(m);

    void Leak(ISea sea)
    {
        using var cost = Cost.Of("PatchesShown.Leak");
        var harm = HarmOf();
        if (harm == null) return;
        harm.Watch();
        harm.Harm(boat.Bilge, p =>
        {
            var w = transform.TransformPoint(p);
            return p.y + sea.HeightAt(w) - w.y;
        });
        (Holes, Leaks, LeakLitres) = (harm.Holes, harm.Leaks, harm.HoleLitres);
        if (LeakLitres > 0f && boat.Afloat.Resting) boat.Afloat.Stir();
    }

    void Write()
    {
        using var cost = Cost.Of("PatchesShown.Write");
        int count = 0;
        NearBreaks();
        for (int i = 0; i < Set.Count; i++)
        {
            var c32 = Of(i);
            uint v = (uint)(c32.r | (c32.g << 8) | (c32.b << 16) | (c32.a << 24));
            if (v == shownAs[i]) continue;
            shownAs[i] = v;
            int cells = ownedFrom[i + 1] - ownedFrom[i];
            if (count + cells > changes.Length) System.Array.Resize(ref changes, Mathf.Max(1024, (count + cells) * 2));
            for (int k = ownedFrom[i]; k < ownedFrom[i + 1]; k++) changes[count++] = new Change { cell = (uint)owned[k], value = v };
        }
        if (count == 0) return;
        if (changeBuffer == null || changeBuffer.count < count)
        {
            changeBuffer?.Release();
            changeBuffer = new ComputeBuffer(Mathf.Max(count, changes.Length), 8);
        }
        changeBuffer.SetData(changes, 0, 0, count);
        KitPatchCells.Scatter(tex, n, changeBuffer, count);
    }

    Vector3Int Cell(Vector3 local) => new(Mathf.FloorToInt((local.x - min.x) / CellSize), Mathf.FloorToInt((local.y - min.y) / CellSize), Mathf.FloorToInt((local.z - min.z) / CellSize));

    Color32 Of(int i)
    {
        byte wet = Set.WetnessOf(i) switch { Wetness.Soaked => 255, Wetness.Damp => 128, _ => 0 };
        byte burnt = (byte)(Set.Open(i) ? 255 : Set.Caught(i) ? 128 + Mathf.RoundToInt(Set.BurntShare(i) * 110f) : Set.Scorched(i) ? 110 : Set.Glows(i) ? 60 : 0);
        byte burning = (byte)(Set.Burning(i) ? 255 : Set.Glows(i) ? 90 : 0);
        return new Color32(wet, burnt, burning, MarkOf(OpensOnto(i) || Set.Broken(i) && RowGone(i), isHull[i] && Set.Broken(i), nearBreak[i], Set.Caught(i) || Set.Scorched(i) || Set.Glows(i)));
    }

    public static byte MarkOf(bool opens, bool brokenHull, bool nearABreak, bool fireMarked) => opens ? ThereAndOpens : brokenHull ? ThereAndBroken : nearABreak && !fireMarked ? NearABreak : There;

    void NearBreaks()
    {
        int breaks = 0;
        foreach (int i in hull) if (Set.Broken(i)) breaks++;
        if (breaks == breaksSeen) return;
        breaksSeen = breaks;
        System.Array.Clear(nearBreak, 0, nearBreak.Length);
        foreach (int i in hull)
        {
            if (!Set.Broken(i)) continue;
            var skin = Set.SkinOf(i);
            var (col, row) = Set.SpotOf(i);
            for (int dr = -NearAcross; dr <= NearAcross; dr++)
                for (int dc = -NearAlong; dc <= NearAlong; dc++)
                {
                    int j = skin.At(col + dc, row + dr);
                    if (j >= 0) nearBreak[j] = true;
                }
        }
        Pieces();
    }

    void Pieces()
    {
        if (pieces != null) Destroy(pieces);
        pieces = new GameObject("Ship's splinters");
        pieces.transform.SetParent(transform, false);
        foreach (int i in hull)
        {
            if (!Set.Broken(i)) continue;
            var skin = Set.SkinOf(i);
            var (col, row) = Set.SpotOf(i);
            var p = Set.PlaceOf(i);
            float side = Mathf.Sign(p.x), size = Set.SizeOf(i);
            for (int k = 0; k < 8; k++)
            {
                int dc = k < 4 ? 1 : -1, dr = k % 4 - 1;
                int j = skin.At(col + dc, row);
                if (j >= 0 && Set.Broken(j)) continue;
                uint h = (uint)(i * 2654435761u) ^ (uint)(k * 40503);
                float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, w = ((h >> 20) & 1023) / 1023f;
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                go.name = "Splinter";
                go.transform.SetParent(pieces.transform, false);
                float length = 0.16f + 0.24f * u;
                go.transform.localScale = new Vector3(0.018f + 0.016f * v, 0.03f + 0.03f * w, length);
                go.transform.localPosition = p + new Vector3(side * 0.02f, (dr * 0.3f + (v - 0.5f) * 0.2f) * size, dc * size * (0.4f + 0.3f * w));
                go.transform.localRotation = Quaternion.Euler((w - 0.5f) * 24f, side * dc * (k % 2 == 0 ? 1f : -1f) * (14f + 26f * v), (u - 0.5f) * 30f);
                var drawn = go.GetComponent<Renderer>();
                if (splinterWood == null)
                {
                    splinterWood = new Material(drawn.sharedMaterial) { color = new Color(0.72f, 0.56f, 0.36f), hideFlags = HideFlags.DontSave };
                    splinterWood.SetFloat("_Smoothness", 0.15f);
                }
                drawn.sharedMaterial = splinterWood;
            }
        }
    }

    void Spurt()
    {
        var sea = theSea;
        if (!sea.Here || breaksSeen <= 0 && (harmed == null || harmed.HullBurnt == 0)) return;
        var ep = new ParticleSystem.EmitParams();
        float perPatch = Bilge.HoledBy(BoatFire.HoleIsABlowOf);
        foreach (int i in hull)
        {
            if (!Set.Broken(i) && (harmed == null || !harmed.Harms(i))) continue;
            var p = Set.PlaceOf(i);
            var w = transform.TransformPoint(p);
            float over = p.y + sea.HeightAt(w) - w.y;
            float share = BoatFire.UnderShare(p, Set.SizeOf(i), _ => over);
            if (share <= 0f) continue;
            var outward = transform.TransformDirection(new Vector3(Mathf.Sign(p.x), 0f, 0f));
            float speed = Mathf.Min(Mathf.Sqrt(2f * 9.81f * Mathf.Max(0.05f, over - p.y)), 4f);
            int count = Mathf.CeilToInt(share * perPatch * SpurtsPerLitre * EmitsEvery);
            var surface = transform.TransformPoint(new Vector3(p.x, Mathf.Min(over, p.y + Set.SizeOf(i) * 0.5f), p.z));
            for (int k = 0; k < count; k++)
            {
                uint h = (uint)(i * 2654435761u) ^ (uint)((burnStride * 31 + k) * 40503);
                float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, s = ((h >> 20) & 1023) / 1023f;
                var along = transform.forward * ((u - 0.5f) * 0.3f);
                float off = 0.3f + 0.6f * v;
                ep.position = surface + outward * off + along * 2f + Vector3.up * 0.05f;
                ep.velocity = (-outward * speed - along * 2f / Mathf.Max(off, 0.1f) + Vector3.down * 0.2f) * (0.8f + 0.4f * s);
                ep.startSize = 0.12f + 0.14f * s;
                ep.startLifetime = off / Mathf.Max(speed * 0.8f, 0.3f) + 0.2f;
                ep.startColor = new Color(0.88f, 0.93f, 0.95f, 0.9f);
                spurt.Emit(ep, 1);
            }
        }
    }

    bool RowGone(int i)
    {
        var skin = Set.SkinOf(i);
        int row = Set.SpotOf(i).row;
        for (int c = 0; c < skin.cols; c++)
        {
            int j = skin.At(c, row);
            if (j >= 0 && !Set.Broken(j)) return false;
        }
        return true;
    }

    void Emit()
    {
        using var cost = Cost.Of("PatchesShown.Emit");
        int count = Set.Count;
        int burning = 0, smoking = 0;
        var middle = Vector3.zero;
        var ep = new ParticleSystem.EmitParams();
        int stride = Mathf.Max(1, Set.BurningCount / (int)FlamesAtOnce);
        float grown = Grown(Set.BurningCount), climbs = Mathf.Sqrt(grown);
        lit.Clear();
        var most = flames.main;
        most.maxParticles = Mathf.RoundToInt(FlamesMost * Mathf.Lerp(1f, grown, 0.6f));
        for (int i = burnStride % stride; i < count; i++)
        {
            if (!Set.Burning(i)) continue;
            burning++;
            var w = transform.TransformPoint(Set.PlaceOf(i));
            middle += w;
            if (FireOption.Big)
            {
                if (OnTop(i)) Gather(Set.PlaceOf(i), w);
                continue;
            }
            if (burning % stride != 0) continue;
            uint h = (uint)(i * 2654435761u) ^ (uint)(burnStride * 40503);
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, k = ((h >> 20) & 1023) / 1023f;
            ep.position = w + new Vector3(u - 0.5f, 0.05f, v - 0.5f) * 0.25f;
            ep.startColor = Color.white;
            if (OnTop(i))
            {
                ep.velocity = Vector3.up * (1.3f + 0.9f * k) * climbs + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(w) * 0.12f, 0.8f) : Vector3.zero);
                ep.startSize = (0.34f + 0.36f * u) * grown;
                ep.startLifetime = (0.55f + 0.45f * v) * Mathf.Lerp(1f, climbs, 0.6f);
                flames.Emit(ep, 2);
                lit.Add(w);
            }
            else if (k < SideTongues)
            {
                ep.velocity = Vector3.up * (0.7f + 0.5f * k);
                ep.startSize = 0.16f + 0.14f * u;
                ep.startLifetime = 0.35f + 0.25f * v;
                flames.Emit(ep, 1);
            }
        }
        if (FireOption.Big) Masses(grown, climbs, ep);
        burnStride++;
        if (!FireOption.Big) Gathered(grown, climbs, ep);
        Spurt();
        int smokeStep = Mathf.Max(1, CountSmoking() / (int)SmokesAtOnce);
        for (int i = smokeStride % smokeStep; i < count; i += smokeStep)
        {
            bool steams = Set.Steams(i);
            if (!Set.Smokes(i) && !steams) continue;
            if (smoking++ > SmokesAtOnce) break;
            ep.position = transform.TransformPoint(Set.PlaceOf(i)) + Vector3.up * (steams ? 0.3f : SmokeAbove);
            ep.velocity = Vector3.up * (steams ? 1.1f : 1.3f) + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(ep.position) * 0.25f, 2f) : Vector3.zero);
            ep.startSize = steams ? 0.5f : 1.7f * Mathf.Lerp(1f, grown, 0.8f);
            ep.startLifetime = steams ? 1.6f : 6f * climbs;
            ep.startColor = steams ? new Color(0.95f, 0.95f, 0.95f, 0.6f) : new Color(0.18f, 0.17f, 0.16f, 0.8f);
            smoke.Emit(ep, 1);
        }
        smokeStride++;
        glow.enabled = burning > 0;
        if (burning > 0)
        {
            var heart = middle / burning + Vector3.up * (0.8f + grown);
            glow.transform.position = heart;
            glow.intensity = Mathf.Min(0.8f + burning * 0.01f, 3f) * grown * grown;
            glow.range = Mathf.Min(5f + burning * 0.02f, 14f) * Mathf.Lerp(1f, grown, 0.8f);
            FireLights.Hold(FireLights.Ship, heart, glow.range * 1.4f, glow.color, glow.intensity * 1.5f);
            FireLights.ShadowFrom(FireLights.Ship, glow);
            farHeld = new Vector4(heart.x, heart.y, heart.z, Mathf.Min(0.6f + burning * 0.004f, 2f) * grown);
            FireLooks.Far = farHeld;
        }
        else Out();
    }

    public const int FlamesMost = 700;
    public const float GrowsFrom = 600f, GrowsMost = 3f, GatheredEach = 12f, SideTongues = 0.35f, SheetLean = 0.3f;

    static readonly Color SheetColour = new(1f, 0.9f, 0.8f, 0.7f);
    readonly List<Vector3> lit = new();
    bool[] onTop;

    public static bool OpenDeck(string skin) => skin.EndsWith(" deck", System.StringComparison.Ordinal) && skin != LowerDeck;
    const string LowerDeck = "lower deck";

    bool OnTop(int i)
    {
        if (onTop == null)
        {
            onTop = new bool[Set.Count];
            for (int p = 0; p < onTop.Length; p++) onTop[p] = OpenDeck(Set.SkinOf(p).name);
        }
        return i < onTop.Length && onTop[i];
    }

    void Gathered(float grown, float climbs, ParticleSystem.EmitParams ep)
    {
        int many = Mathf.RoundToInt(GatheredEach * (grown - 1f));
        if (many <= 0 || lit.Count == 0) return;
        int every = Mathf.Max(1, lit.Count / many);
        for (int i = burnStride % every, made = 0; i < lit.Count && made < many; i += every)
        {
            var w = lit[i];
            uint h = (uint)(i * 2246822519u) ^ (uint)(burnStride * 3266489917u);
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f;
            ep.position = w + new Vector3(u - 0.5f, 0.1f, v - 0.5f) * 0.8f;
            ep.velocity = Vector3.up * (2.2f + 1.2f * u) * climbs + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(w) * SheetLean, 2f) : Vector3.zero);
            ep.startSize = (0.7f + 0.5f * v) * grown;
            ep.startLifetime = (1f + 0.5f * u) * climbs;
            ep.startColor = SheetColour;
            flames.Emit(ep, 1);
            made++;
        }
    }

    public const float MassCell = 1.6f, MassSize = 2.3f, MassLife = 2.4f, MassLeast = 0.8f, MassMost = 2.3f, SmokeOffTops = 0.45f;
    static readonly Color TopSmoke = new(0.1f, 0.09f, 0.085f, 0.85f);
    public const int MassEvery = 8;

    readonly Dictionary<Vector3Int, (Vector3 sum, int n)> masses = new();

    void Gather(Vector3 local, Vector3 w)
    {
        var key = Vector3Int.FloorToInt(local / MassCell);
        masses.TryGetValue(key, out var m);
        masses[key] = (m.sum + w, m.n + 1);
    }

    void Masses(float grown, float climbs, ParticleSystem.EmitParams ep)
    {
        foreach (var (key, m) in masses)
        {
            uint h = (uint)(key.x * 73856093) ^ (uint)(key.y * 19349663) ^ (uint)(key.z * 83492791);
            if ((h + (uint)burnStride) % MassEvery != 0) continue;
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, full = Mathf.Clamp01(m.n / 12f);
            var w = m.sum / m.n;
            lit.Add(w);
            ep.position = w + Vector3.up * 0.05f;
            ep.velocity = Vector3.up * (0.25f + 0.2f * u) * climbs + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(w) * SheetLean * 0.5f, 1f) : Vector3.zero);
            uint e = h ^ (uint)(burnStride * 2654435761u);
            float tall = ((e >> 8) & 1023) / 1023f, lean = ((e >> 18) & 1023) / 1023f;
            float wide = MassSize * Mathf.Lerp(0.55f, 1f, full) * (0.85f + 0.3f * v) * Mathf.Sqrt(grown);
            float high = wide * Mathf.Lerp(MassLeast, MassMost, tall * tall) * Mathf.Lerp(0.7f, 1f, full);
            ep.position = w + Vector3.up * 0.05f + new Vector3(lean - 0.5f, 0f, u - 0.5f) * MassCell * 0.6f;
            ep.startSize3D = new Vector3(wide * (0.8f + 0.3f * lean), high, 1f);
            ep.startLifetime = MassLife * (0.85f + 0.3f * u);
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
            if (tall > SmokeOffTops)
            {
                var top = ep.position + Vector3.up * high * 0.75f;
                var smokeAt = new ParticleSystem.EmitParams
                {
                    position = top,
                    velocity = Vector3.up * (1.6f + tall) + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(top) * 0.25f, 2f) : Vector3.zero),
                    startSize = wide * 0.7f,
                    startLifetime = 5f * climbs,
                    startColor = TopSmoke,
                };
                smoke.Emit(smokeAt, 1);
            }
        }
        masses.Clear();
    }

    public static float Grown(int burning) => Mathf.Clamp(Mathf.Sqrt(burning / GrowsFrom), 1f, GrowsMost);

    Vector4 farHeld;

    void Out()
    {
        FireLights.Drop(FireLights.Ship);
        if (farHeld.w <= 0f) return;
        if (FireLooks.Far == farHeld) FireLooks.Far = Vector4.zero;
        farHeld = Vector4.zero;
    }

    int CountSmoking()
    {
        int k = 0;
        for (int i = 0; i < Set.Count; i += 7) if (Set.Smokes(i) || Set.Steams(i)) k++;
        return k * 7;
    }

    public int Light(Vector3 localAt, float reach)
    {
        int lit = 0;
        foreach (int i in Fire.Within(localAt, reach))
            if (Set.Light(i)) lit++;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PATCHES the ship: {0} patches lit at ({1:0.0}, {2:0.0}, {3:0.0})", lit, localAt.x, localAt.y, localAt.z));
        return lit;
    }

    public int WetDeck(Wetness to)
    {
        int wet = 0;
        foreach (var skin in Set.Skins)
        {
            if (BoatPatches.RoleOf(skin).part != BoatPatches.Part.Other || skin.material.name != PatchMaterial.Plank.name) continue;
            for (int i = skin.first; i < skin.End; i++)
            {
                if (to == Wetness.Soaked) Set.Douse(i);
                else Set.Wet(i, to);
                wet++;
            }
        }
        Debug.Log("PATCHES the ship: " + wet + " deck patches made " + to);
        return wet;
    }

    public int Douse(Vector3 localAt) => Weather.Bucket(localAt);

    public void AskAgain() => asked = false;

    public void Asked()
    {
        if (Share == null || !Share.WorksThemOut) return;
        var whole = Share.ForJoiner();
        if (whole != null && Shared.Together && Shared.Joined) Shared.Send.Patches(whole);
        if (whole != null) Debug.Log("PATCHES the ship's whole set sent to one who joins: " + whole.Length + " bytes, " + Burning + " burning");
    }

    public void Take(byte[] message)
    {
        if (Share == null || Share.WorksThemOut) return;
        try
        {
            Share.Take(message);
            BytesTaken += message.Length;
        }
        catch (System.FormatException e)
        {
            Debug.LogWarning("PATCHES a message from the host would not read: " + e.Message);
        }
    }

    public const int DeedLight = 0, DeedWetDeck = 1, DeedDouse = 2, DeedDouseAll = 3;

    public void Deed(int deed, Vector3 local, float reach)
    {
        if (Shared.Crew) Shared.Send.PatchDeed(deed, local, reach);
        else DeedHere(deed, local, reach);
    }

    public void DeedHere(int deed, Vector3 local, float reach)
    {
        if (deed == DeedLight) Light(local, reach);
        else if (deed == DeedWetDeck) WetDeck(Wetness.Soaked);
        else if (deed == DeedDouse) Douse(local);
        else DouseAll();
    }

    public int LightAcrossDeck(int count, bool hold)
    {
        int deck = 0;
        for (int i = 0; i < Set.Count; i++) if (OnDeck(i)) deck++;
        int every = Mathf.Max(1, deck / Mathf.Max(count, 1)), seen = 0, lit = 0;
        for (int i = 0; i < Set.Count && lit < count; i++)
        {
            if (!OnDeck(i)) continue;
            if (seen++ % every == 0 && Set.Light(i)) lit++;
        }
        Held = hold;
        Debug.Log("PATCHES the ship: " + lit + " deck patches lit across her decks" + (hold ? ", the fire held still" : ""));
        return lit;
    }

    public int DouseAll()
    {
        int put = 0;
        for (int i = 0; i < Set.Count; i++)
            if (Set.Burning(i) || Set.Smokes(i))
            {
                Set.Douse(i);
                put++;
            }
        Debug.Log("PATCHES the ship: " + put + " burning or smoking patches doused");
        return put;
    }

    public Vector3 WaterlineAt(float along)
    {
        var sea = theSea;
        var mid = transform.TransformPoint(new Vector3(0f, 0f, along));
        float level = sea.Here ? transform.InverseTransformPoint(new Vector3(mid.x, sea.HeightAt(mid), mid.z)).y : 0f;
        int best = -1;
        float nearest = float.MaxValue;
        foreach (int i in hull)
        {
            var p = Set.PlaceOf(i);
            if (p.x <= 0f) continue;
            float d = (p.y - level) * (p.y - level) + (p.z - along) * (p.z - along);
            if (d >= nearest) continue;
            nearest = d;
            best = i;
        }
        return best >= 0 ? Set.PlaceOf(best) : new Vector3(0f, level, along);
    }

    public int BreakAround(Vector3 local, int count)
    {
        var near = new List<(float d, int i)>();
        foreach (int i in hull) near.Add(((Set.PlaceOf(i) - local).sqrMagnitude, i));
        near.Sort((a, b) => a.d.CompareTo(b.d));
        int broken = 0;
        for (int k = 0; k < near.Count && broken < count; k++)
            if (Set.Break(near[k].i)) broken++;
        Debug.Log("PATCHES the ship: " + broken + " hull patches broken for the bench");
        return broken;
    }

    public bool OnDeck(int i) => BoatPatches.RoleOf(Set.SkinOf(i)).part == BoatPatches.Part.Other && Set.SkinOf(i).material.name == PatchMaterial.Plank.name;

    public Vector3 DeckMiddle(float forward = 1.5f)
    {
        Patches.Skin main = null;
        foreach (var skin in Set.Skins)
            if (BoatPatches.RoleOf(skin).part == BoatPatches.Part.Other && skin.material.name == PatchMaterial.Plank.name && (main == null || skin.Count > main.Count)) main = skin;
        if (main == null) return Vector3.zero;
        var best = Set.PlaceOf(main.first);
        float nearest = float.MaxValue;
        for (int i = main.first; i < main.End; i++)
        {
            var p = Set.PlaceOf(i);
            float d = new Vector2(p.x, p.z - forward).sqrMagnitude;
            if (d >= nearest) continue;
            nearest = d;
            best = p;
        }
        return best;
    }
}
