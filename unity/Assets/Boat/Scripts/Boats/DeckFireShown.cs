using System.Collections.Generic;
using UnityEngine;

// The fire on the ship seen (out of PatchesShown): flames in masses over the burning patches of her open decks, higher as more burns, smoke off their tops and off what smoulders or steams, and the light of it on her and from afar.
public sealed class DeckFireShown
{
    public const float FlamesAtOnce = 90, SmokesAtOnce = 10;
    public const float SmokeAbove = 0.5f, SmokeFadesFrom = 3f, SmokeFadesTo = 8f;
    public const int FlamesMost = 700;
    public const float GrowsFrom = 600f, GrowsMost = 3f, SheetLean = 0.3f;
    public const float MassCell = 1.6f, MassSize = 2.3f, MassLife = 2.4f, MassLeast = 0.7f, MassMost = 1.7f, SmokeOffTops = 0.45f;
    public const int MassEvery = 8;
    static readonly Color TopSmoke = new(0.1f, 0.09f, 0.085f, 0.85f);
    const string LowerDeck = "lower deck";

    readonly PatchesShown of;
    readonly Patches set;
    readonly ParticleSystem flames, smoke;
    readonly Light glow;
    readonly bool[] onTop;
    readonly Dictionary<Vector3Int, (Vector3 sum, int n)> masses = new();
    int smokeStride, burning;
    float grown, climbs;
    Vector3 middle;
    Vector4 farHeld;

    public int Stride { get; private set; }

    public DeckFireShown(PatchesShown of)
    {
        this.of = of;
        set = of.Set;
        onTop = new bool[set.Count];
        for (int p = 0; p < onTop.Length; p++) onTop[p] = OpenDeck(set.SkinOf(p).name);
        flames = PatchParticles.Made(of.transform, "Ship flames", FireOption.For(Village.Instance != null ? Village.Instance.FlameMaterial : null, "ship"), FlamesMost);
        PatchParticles.Flames(flames);
        FireOption.Streams(flames.GetComponent<ParticleSystemRenderer>());
        FireOption.Masses(flames);
        smoke = PatchParticles.Made(of.transform, "Ship smoke", PatchParticles.Smoke(), 300);
        if (smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial is { } sheet)
        {
            sheet.SetFloat("_Sheet", 1f);
            sheet.SetFloat("_SheetFrom", SmokeFadesFrom);
            sheet.SetFloat("_SheetTo", SmokeFadesTo);
        }
        var lightGo = new GameObject("Ship fire's light");
        lightGo.transform.SetParent(of.transform, false);
        glow = lightGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.4f, 0.12f);
        FireShadow.Cast(glow, 0.8f);
        glow.enabled = false;
    }

    public void EmitFlames()
    {
        burning = 0;
        middle = Vector3.zero;
        int stride = Mathf.Max(1, set.BurningCount / (int)FlamesAtOnce);
        grown = Grown(set.BurningCount);
        climbs = Mathf.Sqrt(grown);
        var most = flames.main;
        most.maxParticles = Mathf.RoundToInt(FlamesMost * Mathf.Lerp(1f, grown, 0.6f));
        for (int i = Stride % stride; i < set.Count; i++)
        {
            if (!set.Burning(i)) continue;
            burning++;
            var w = of.transform.TransformPoint(set.PlaceOf(i));
            middle += w;
            if (onTop[i]) Gather(set.PlaceOf(i), w);
        }
        Masses();
        Stride++;
    }

    public void EmitSmoke()
    {
        var ep = new ParticleSystem.EmitParams();
        int smoking = 0;
        int smokeStep = Mathf.Max(1, CountSmoking() / (int)SmokesAtOnce);
        for (int i = smokeStride % smokeStep; i < set.Count; i += smokeStep)
        {
            bool steams = set.Steams(i);
            if (!set.Smokes(i) && !steams) continue;
            if (smoking++ > SmokesAtOnce) break;
            ep.position = of.transform.TransformPoint(set.PlaceOf(i)) + Vector3.up * (steams ? 0.3f : SmokeAbove);
            ep.velocity = Vector3.up * (steams ? 1.1f : 1.3f) + (of.theSea.Here ? Vector3.ClampMagnitude(of.theSea.WindAt(ep.position) * 0.25f, 2f) : Vector3.zero);
            ep.startSize = steams ? 0.5f : 1.7f * Mathf.Lerp(1f, grown, 0.8f);
            ep.startLifetime = steams ? 1.6f : 6f * climbs;
            ep.startColor = steams ? new Color(0.95f, 0.95f, 0.95f, 0.6f) : new Color(0.18f, 0.17f, 0.16f, 0.8f);
            smoke.Emit(ep, 1);
        }
        smokeStride++;
    }

    public void Glow()
    {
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

    public static bool OpenDeck(string skin) => skin.EndsWith(" deck", System.StringComparison.Ordinal) && skin != LowerDeck;

    void Gather(Vector3 local, Vector3 w)
    {
        var key = Vector3Int.FloorToInt(local / MassCell);
        masses.TryGetValue(key, out var m);
        masses[key] = (m.sum + w, m.n + 1);
    }

    void Masses()
    {
        var ep = new ParticleSystem.EmitParams();
        foreach (var (key, m) in masses)
        {
            uint h = (uint)(key.x * 73856093) ^ (uint)(key.y * 19349663) ^ (uint)(key.z * 83492791);
            if ((h + (uint)Stride) % MassEvery != 0) continue;
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, full = Mathf.Clamp01(m.n / 12f);
            var w = m.sum / m.n;
            ep.position = w + Vector3.up * 0.05f;
            ep.velocity = Vector3.up * (0.25f + 0.2f * u) * climbs + (of.theSea.Here ? Vector3.ClampMagnitude(of.theSea.WindAt(w) * SheetLean * 0.5f, 1f) : Vector3.zero);
            uint e = h ^ (uint)(Stride * 2654435761u);
            float tall = ((e >> 8) & 1023) / 1023f, lean = ((e >> 18) & 1023) / 1023f;
            float wide = MassSize * Mathf.Lerp(0.55f, 1f, full) * (0.85f + 0.3f * v) * Mathf.Sqrt(grown);
            float high = wide * Mathf.Lerp(MassLeast, MassMost, tall * tall) * Mathf.Lerp(0.7f, 1f, full);
            ep.position = w + Vector3.up * 0.05f + new Vector3(lean - 0.5f, 0f, u - 0.5f) * MassCell * 0.6f;
            ep.startSize3D = new Vector3(wide * (0.8f + 0.3f * lean), high, 1f);
            ep.startLifetime = MassLife * (0.85f + 0.3f * u);
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
            if (tall > SmokeOffTops) SmokeOff(ep.position + Vector3.up * high * 0.75f, wide, tall);
        }
        masses.Clear();
    }

    void SmokeOff(Vector3 top, float wide, float tall)
    {
        var smokeAt = new ParticleSystem.EmitParams
        {
            position = top,
            velocity = Vector3.up * (1.6f + tall) + (of.theSea.Here ? Vector3.ClampMagnitude(of.theSea.WindAt(top) * 0.25f, 2f) : Vector3.zero),
            startSize = wide * 0.7f,
            startLifetime = 5f * climbs,
            startColor = TopSmoke,
        };
        smoke.Emit(smokeAt, 1);
    }

    public static float Grown(int burning) => Mathf.Clamp(Mathf.Sqrt(burning / GrowsFrom), 1f, GrowsMost);

    public void Out()
    {
        if (farHeld.w <= 0f) return;
        FireLights.Drop(FireLights.Ship);
        if (FireLooks.Far == farHeld) FireLooks.Far = Vector4.zero;
        farHeld = Vector4.zero;
    }

    int CountSmoking()
    {
        int k = 0;
        for (int i = 0; i < set.Count; i += 7) if (set.Smokes(i) || set.Steams(i)) k++;
        return k * 7;
    }
}
