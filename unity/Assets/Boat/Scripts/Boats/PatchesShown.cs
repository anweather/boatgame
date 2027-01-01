using System.Collections.Generic;
using UnityEngine;

// The ship's patches seen (X15, D38; the user: "the boat surfaces, the meshes, the material"; "our own material for built things"): her cut (BoatPatches.Ship) stepped on the host or a lone player every patch step of the game clock by the weather here (rain, sun, wind) and the sea round her hull (every SoaksEvery, her waterline from the sea's height at her bow, middle and stern), with PatchFire for what starts a fire, and her broken hull patches leaking into her bilge by themselves every LeaksEvery as far as the sea stands over each (BoatFire.Leak, B373: a patch under the sea leaks, one over it only while a crest or her heel puts it under); written into a 3D texture in her own frame on the graphics card, a cell a patch (CellSize) and each patch owning the empty cells round it (worked out once), only the cells whose patch changed sent (KitPatchCells.Scatter), which the building kit's material reads (Kit.shader, KitPatches.hlsl: wet darker and glossier, scorched brown, charred black, burning aglow, burnt through or broken a dark charred void (a row broken all round, a masthead blown off, cut away), cut away where something drawn lies past it: a deck above her lower deck opens onto the deck or room below, and a sail; never her lower deck, over the hold, or her hull, which are not drawn from inside, so never the sea or its bed (the glossary's patch, X20; Openings, alpha ThereAndOpens); flames, smoke and steam drawn at the burning, smoking and steaming patches a few at a time, with one light at the fire's middle. The debug page lights a fire, wets the deck and puts it out (Light, WetDeck, Douse); the bench's ship-fire view lights 500 across her decks and holds the fire still (LightAcrossDeck, Held). Shared (X17): the host (or a lone player) steps her patches and sends what changed four times a second (HostPatchShare, IPatchShare, so lockstep may take its place), a guest steps nothing, takes what comes and asks once for the whole set (PatchesAsk), and a guest's deed (light, wet, douse, the hole of a strike on the boat it runs, #1575) goes to the host (Deed); the water her holes let in goes into her bilge on the machine that runs her. Only the ship for now: the shader takes one thing's patches.
public class PatchesShown : MonoBehaviour
{
    public const int FireRows = 800;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(FireRows, true, add =>
    {
        var ps = Instance;
        if (ps == null) return;
        add("Light a fire on the ship's deck", () => ps.Deed(DeedLight, ps.DeckMiddle(), 0.6f));
        add("Wet the ship's deck", () => ps.Deed(DeedWetDeck, Vector3.zero, 0f));
        add("Put the ship's fire out", () => ps.Deed(DeedDouseAll, Vector3.zero, 0f));
    });

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float WritesEvery = 0.25f, EmitsEvery = 0.1f, SoaksEvery = 2f;

    public static PatchesShown Instance { get; private set; }

    public Patches Set { get; private set; }

    System.Func<int, Vector3> patchAt;

    public System.Func<int, Vector3> PatchAt => patchAt ??= i => transform.TransformPoint(Set.PlaceOf(i));

    public IPatchShare Share { get; private set; }
    public long BytesTaken { get; private set; }
    bool keeper, asked;
    public bool Held { get; set; }
    public PatchWeather Weather { get; private set; }
    public BoatSoak Soak { get; private set; }
    public PatchFire Fire { get; private set; }
    public int Burning => Set != null ? Set.BurningCount : 0;

    Boat boat;
    float owed, nextWrite, nextEmit, nextSoak, nextLeak;
    FireHarm harmed;
    int[] hull;
    SeaOverHoles seaOver;
    Vector3[] seaFlow;
    GameObject pieces;
    Material splinterWood;
    public const float LeaksEvery = 0.25f;
    public int Holes { get; private set; }
    public int Leaks { get; private set; }
    public float LeakLitres { get; private set; }
    PatchCellsShown cells;
    DeckFireShown fire;
    SpurtsShown spurts;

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
        fire.Out();
        if (Instance == this)
        {
            Instance = null;
            KitPatches.Hide();
            LooksCompiled.Cut(false);
        }
    }

    void OnDestroy()
    {
        if (PatchThings.Of(Kept)?.set == Set) PatchThings.Forget(Kept);
        cells?.Release();
    }

    void Update()
    {
        using var cost = Cost.Of("PatchesShown.Update");
        bool shown = boat != null && !boat.Stowed && gameObject.activeInHierarchy;
        if (!shown)
        {
            KitPatches.Hide();
            LooksCompiled.Cut(false);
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
            if (Shared.Together && Shared.Joined && Share.Due() is { } due) Shared.Send.Patches(due);
        }
        else
        {
            if (!asked && Shared.Crew)
            {
                asked = true;
                Shared.Send.PatchesAsk();
            }
            if (GameClock.Reached(nextLeak))
            {
                nextLeak = GameClock.Next(LeaksEvery);
                Leak();
            }
        }
        if (GameClock.Reached(nextWrite))
        {
            nextWrite = GameClock.Next(WritesEvery);
            Write();
        }
        cells.Show(transform);
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            Emit();
        }
    }

    void Make()
    {
        Set = BoatPatches.Ship();
        var looks = Set.Follow();
        Weather = new PatchWeather(Set);
        Soak = new BoatSoak(Weather, Set, true);
        Fire = new PatchFire(Weather);
        hull = BoatFire.HullOf(Set);
        cells = new PatchCellsShown(Set, looks, hull);
        seaOver = new SeaOverHoles(Set, hull);
        spurts = new SpurtsShown(this);
        fire = new DeckFireShown(this);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PATCHES the ship: {0} patches in {1} skins, a texture of {2} x {3} x {4} cells", Set.Count, Set.Skins.Count, cells.Count.x, cells.Count.y, cells.Count.z));
    }

    void Write()
    {
        using var cost = Cost.Of("PatchesShown.Write");
        cells.Write(Pieces);
    }

    void Pieces()
    {
        if (pieces != null) Destroy(pieces);
        pieces = new GameObject("Ship's splinters");
        pieces.transform.SetParent(transform, false);
        foreach (int i in hull)
            if (Set.Broken(i))
                foreach (var (at, turn, size) in HullSplinters.Of(Set, i)) Splinter(at, turn, size);
    }

    void Splinter(Vector3 at, Quaternion turn, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());
        go.name = "Splinter";
        go.transform.SetParent(pieces.transform, false);
        go.transform.localScale = size;
        go.transform.localPosition = at;
        go.transform.localRotation = turn;
        var drawn = go.GetComponent<Renderer>();
        if (splinterWood == null)
        {
            splinterWood = new Material(drawn.sharedMaterial) { color = new Color(0.72f, 0.56f, 0.36f), hideFlags = HideFlags.DontSave };
            splinterWood.SetFloat("_Smoothness", 0.15f);
        }
        drawn.sharedMaterial = splinterWood;
    }

    void Emit()
    {
        using var cost = Cost.Of("PatchesShown.Emit");
        fire.EmitFlames();
        Spurt();
        fire.EmitSmoke();
        fire.Glow();
    }

    void Spurt()
    {
        if (!theSea.Here || cells.Breaks <= 0 && (harmed == null || harmed.HullBurnt == 0)) return;
        AskTheSea();
        spurts.Emit(seaOver, fire.Stride);
    }

    void Step()
    {
        using var cost = Cost.Of("PatchesShown.Step");
        owed += GameClock.Step;
        float step = Set.StepSeconds;
        var air = AirHere();
        if (theSea.Here && GameClock.Reached(nextSoak))
        {
            nextSoak = GameClock.Next(SoaksEvery);
            SoakHer();
        }
        if (theSea.Here && GameClock.Reached(nextLeak))
        {
            nextLeak = GameClock.Next(LeaksEvery);
            Leak();
        }
        for (int most = 8; owed >= step && most > 0; most--)
        {
            owed -= step;
            using var fireStep = Cost.Of("PatchesShown.FireStep");
            Fire.Step(air);
        }
        if (owed > step * 8f) owed = 0f;
    }

    PatchAir AirHere()
    {
        var at = transform.position;
        float rain = 0f, sun = 0f;
        if (theSky.Here)
        {
            var l = theSky.WeatherAt(new Vector2(at.x, at.z));
            rain = Mathf.Max(l.Rain, l.rainSheet);
            sun = theSky.Hour > 6f && theSky.Hour < 18f ? Mathf.Clamp01(theSky.SunThroughHere) : 0f;
        }
        return new PatchAir(rain, sun, theSea.Here ? theSea.WindAt(at) : Vector3.zero);
    }

    void SoakHer()
    {
        using var soak = Cost.Of("PatchesShown.Soak");
        float bowZ = cells.BowZ, sternZ = cells.SternZ;
        float WaterAt(float z)
        {
            var w = transform.TransformPoint(new Vector3(0f, 0f, z));
            return transform.InverseTransformPoint(new Vector3(w.x, theSea.HeightAt(w), w.z)).y;
        }
        float bow = WaterAt(bowZ), middle = WaterAt((bowZ + sternZ) * 0.5f), stern = WaterAt(sternZ);
        Soak.Soak(p =>
        {
            float t = Mathf.InverseLerp(sternZ, bowZ, p.z);
            return t < 0.5f ? Mathf.Lerp(stern, middle, t * 2f) : Mathf.Lerp(middle, bow, t * 2f - 1f);
        }, BoatSoak.BilgeLevel(boat != null ? boat.Bilge : null));
    }

    public FireHarm HarmOf()
    {
        if (harmed != null || Set == null || boat == null || boat.Step == null) return harmed;
        harmed = new FireHarm(Set, boat.Step.Sails, boat.MastCount);
        return harmed;
    }

    public bool MastDown(int m) => harmed != null && harmed.MastDown(m);

    bool Holed(int i) => harmed != null ? harmed.Harms(i) : Set.Broken(i);

    void SeaHeights(Vector3[] at, int n, float[] into)
    {
        if (seaFlow == null || seaFlow.Length < n) seaFlow = new Vector3[at.Length];
        theSea.SampleMany(at, n, into, seaFlow);
    }

    void AskTheSea() => seaOver.Ask(GameClock.Now, Holed, transform.TransformPoint, SeaHeights);

    void Leak()
    {
        using var cost = Cost.Of("PatchesShown.Leak");
        var harm = HarmOf();
        if (harm == null) return;
        harm.Watch();
        bool runsHer = !boat.remote && theSea.Here;
        if (runsHer || keeper) AskTheSea();
        harm.Seen(runsHer || keeper, boat.Bilge, seaOver);
        (Holes, Leaks, LeakLitres) = (harm.Holes, harm.Leaks, harm.HoleLitres);
        if (LeakLitres > 0f && boat.Afloat.Resting) boat.Afloat.Stir();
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
            if (!Deck(skin)) continue;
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

    public const int DeedLight = 0, DeedWetDeck = 1, DeedDouse = 2, DeedDouseAll = 3, DeedHole = 4;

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
        else if (deed == DeedHole) BoatPatches.Holed(Set, local, reach);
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

    static bool Deck(Patches.Skin skin) => BoatPatches.RoleOf(skin).part == BoatPatches.Part.Other && skin.material.name == PatchMaterial.Plank.name;

    public bool OnDeck(int i) => Deck(Set.SkinOf(i));

    public Vector3 DeckMiddle(float forward = 1.5f)
    {
        Patches.Skin main = null;
        foreach (var skin in Set.Skins)
            if (Deck(skin) && (main == null || skin.Count > main.Count)) main = skin;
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
