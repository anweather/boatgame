using System.Collections.Generic;
using UnityEngine;

// Lightning on the mast in play (B511, D23, the core's MastLightnings): laid after the scene loads, as the charm hands are. Once a second of the world's clock every peer reads each boat afloat's flash near her from the weather where she is (WeatherCells, MastLightning.FlashNear); the keeper (the host, or alone) steps the masts of every crewed boat on the game's one book (ChancesInPlay), which shares the waiting moment with the others, and a strike goes to Lightnings.StormStrike, shown and sent as a cast bolt's mast strike. While a lightning moment waits, every peer finds its boat by her name's place and draws St Elmo's fire on her tallest whole masthead, brighter with the sign, with the rigging's hum; LIGHTNING lines when the glow comes and goes.
public class MastLightningInPlay : MonoBehaviour
{
    public static MastLightningInPlay Instance { get; private set; }

    public const double StepEvery = 1.0;
    public const float GatherWithin = 20000f;
    public const float HumLoudest = 0.5f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public MastLightnings Masts { get; } = new();
    public Boat GlowingOn { get; private set; }
    public int GlowingMast { get; private set; } = -1;
    public float Bright { get; private set; }

    readonly List<Boat> afloat = new();
    readonly List<string> names = new();
    readonly List<MastLightnings.Rigged> rigged = new();
    readonly List<Boat> crewed = new();
    readonly List<MastLightnings.Rigged> crewedRigged = new();
    readonly WeatherCells.Systems systems = new();
    double steppedAt = double.NaN;
    GameObject glow;
    AudioSource hum;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Instance != null || !SeaInScene.Handed.Here) return;
        MeteorLooks.ReadyHum();
        new GameObject("Mast lightning").AddComponent<MastLightningInPlay>();
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (glow != null) Destroy(glow);
    }

    void Update()
    {
        using var cost = Cost.Of("MastLightningInPlay.Update");
        if (StartPlace.FairHeld) return;
        double now = GameClock.World;
        if (double.IsNaN(steppedAt) || now < steppedAt || now - steppedAt >= StepEvery)
        {
            steppedAt = now;
            var sky = theSky.InScene;
            if (sky == null) return;
            int seed = Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;
            var book = ChancesInPlay.Of(seed, now);
            Gather(sky, now);
            if (!Shared.Together || Shared.Keeper) Keep(book, now);
            Look(book, now);
        }
        Place();
    }

    void Gather(Sky sky, double now)
    {
        afloat.Clear();
        names.Clear();
        rigged.Clear();
        crewed.Clear();
        crewedRigged.Clear();
        var pace = Pace.Settings;
        double weather = pace.Weather(now);
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.Step == null) continue;
            var at = b.transform.position;
            var xz = new Vector2(at.x, at.z);
            WeatherCells.Now(sky.seed, weather, pace, xz, systems, GatherWithin, sky.HourShift);
            var r = new MastLightnings.Rigged(b.name, b.design, b.Step.Sails, MastLightning.FlashNear(systems, xz));
            afloat.Add(b);
            names.Add(b.name);
            rigged.Add(r);
            if (b.Crew.Count == 0) continue;
            crewed.Add(b);
            crewedRigged.Add(r);
        }
    }

    void Keep(ChanceBook book, double now)
    {
        var hit = Masts.Step(book, now, crewedRigged);
        if (!hit.Struck) return;
        Lightnings.Here.StormStrike(crewed[hit.boat], hit.mast);
    }

    void Look(ChanceBook book, double now)
    {
        int i = MastLightnings.Glowing(book, names);
        int mast = i >= 0 ? MastLightnings.TallestWhole(rigged[i].design, rigged[i].sails) : -1;
        if (mast < 0)
        {
            if (GlowingOn != null) Debug.Log($"LIGHTNING glow gone from {GlowingOn.name}'s mast {GlowingMast}");
            GlowingOn = null;
            GlowingMast = -1;
            Bright = 0f;
            if (glow != null) glow.SetActive(false);
            return;
        }
        Bright = Masts.Bright(book, now, rigged[i]);
        if (GlowingOn == null) Lightnings.Ready();
        if (GlowingOn != afloat[i] || GlowingMast != mast) Debug.Log($"LIGHTNING glow on {afloat[i].name}'s mast {mast}: St Elmo's fire, its sign {Bright:0.00}, flash near her {rigged[i].flashNear:0.00}");
        GlowingOn = afloat[i];
        GlowingMast = mast;
        if (glow == null)
        {
            glow = MeteorLooks.Glow(false);
            hum = MeteorLooks.HumOn(glow, 0f);
        }
        glow.SetActive(true);
        if (hum != null && !hum.isPlaying) hum.Play();
        float shown = StormsInPlay.MastGlow(Bright);
        var light = glow.GetComponent<Light>();
        if (light != null) light.intensity = 4f * shown;
        var specks = glow.GetComponent<ParticleSystem>();
        if (specks != null)
        {
            var emission = specks.emission;
            emission.rateOverTime = 70f * shown;
        }
        if (hum != null) hum.volume = HumLoudest * shown * NewSounds.Unlifted;
    }

    void Place()
    {
        if (glow == null || GlowingOn == null || !glow.activeSelf) return;
        glow.transform.position = LightningTargets.HeadOf(GlowingOn, GlowingMast);
    }
}
