using UnityEngine;

// What the tundra ground is covered with (TundraGround), read from its place on the plain, its wet and its snow.
public static partial class TundraGround
{
    public static TundraCover Cover(float x, float z) => Look(x, z, Height(x, z), Slope(x, z), Hollow(x, z)).Most;

    public static TundraLook Look(float x, float z, float height, float slope, float hollow)
    {
        var p = TundraGround.Place(x, z);
        float water = p.water > height ? Ease(Mathf.Clamp01((p.water - height) / 0.04f)) : 0f;
        float snow = p.zone == TundraZone.Floor ? 0f : Ease(Mathf.Clamp01((height - p.ground - 0.02f) / 0.08f));
        float shingle = 0f, sand = 0f, earth = 0f, mud = 0f, sedge = 0f, lichen = 0f;
        float grain = 0.15f * TestGround.Noise(x / 3f, z / 3f, 951) + 0.06f * TestGround.Noise(x / 0.8f, z / 0.8f, 952);
        if (p.zone == TundraZone.Floor)
        {
            float above = height - Floor(p.s);
            float old = Ease(Mathf.Clamp01((Mathf.Abs(p.u) / p.edge - 0.72f) / 0.25f)) * TestGround.Patch(x, z, 18f, 953);
            sand = Ease(Mathf.Clamp01((0.18f - above) / 0.1f)) * TestGround.Patch(x, z, 12f, 954) * 0.9f;
            float green = old * 0.85f;
            lichen = green * 0.4f;
            shingle = Mathf.Max(0f, 1f - sand - green);
        }
        else if (p.zone == TundraZone.Bank)
        {
            float face = Ease(Mathf.Clamp01((slope - 0.35f) / 0.3f));
            float bare = Ease(Mathf.Clamp01(0.35f + 2.2f * TestGround.Noise(x / 6f, z / 6f, 955) + 0.8f * grain));
            mud = face * bare * Mathf.Clamp01(0.3f + 1.4f * grain) + p.slump * 0.7f;
            earth = face * bare * (1f - mud) * 0.7f;
            shingle = height - Floor(p.s) < 0.6f ? 0.6f : 0f;
        }
        else
        {
            float wet = 0.3f + 0.4f * p.lowness * p.centre + 0.45f * p.trough * p.lowness + 0.25f * p.trough + 0.35f * p.basin + 0.5f * p.shore + 0.6f * p.bead;
            wet += hollow * 0.5f - slope * 1.2f - 0.35f * p.pingo - 0.4f * p.terrace + grain * 1.3f;
            if (p.pooled) wet += 0.35f;
            if (p.water > float.NegativeInfinity && height - p.water < 0.25f) wet += 0.6f;
            float rim = p.lowness * (1f - p.centre) * (1f - p.trough);
            wet -= 0.3f * rim + 0.25f * (1f - p.lowness) * p.centre;
            sedge = Ease(Mathf.Clamp01((wet - 0.62f) / 0.18f));
            lichen = Ease(Mathf.Clamp01((0.12f - wet) / 0.15f));
            lichen *= 1f - p.pingo * Mathf.Clamp01(0.15f + 1.1f * TestGround.Patch(x, z, 7f, 962));
            earth = Mathf.Max(p.boil * 0.95f, p.pingo > 0.2f ? (slope > 0.95f ? 0.7f : hollow > 0.35f ? 0.7f * TestGround.Patch(x, z, 5f, 963) : 0f) : 0f);
            float bankFace = p.shore * Ease(Mathf.Clamp01((slope - 0.3f) / 0.3f));
            mud = Mathf.Max(bankFace * 0.8f, p.pingo > 0.7f && hollow > 0.6f ? 0.6f : 0f);
            if (p.terrace > 0f)
            {
                float churned = TestGround.Patch(x, z, 9f, 961) * 0.6f;
                shingle = churned * p.terrace;
                lichen = Mathf.Max(lichen, (1f - churned) * 0.75f * p.terrace);
            }
        }
        float rest = 1f - water;
        snow = Mathf.Min(snow, rest);
        rest -= snow;
        earth = Mathf.Min(earth, rest);
        rest -= earth;
        mud = Mathf.Min(mud, rest);
        rest -= mud;
        shingle = Mathf.Min(shingle, rest);
        rest -= shingle;
        sand = Mathf.Min(sand, rest);
        rest -= sand;
        sedge = Mathf.Min(sedge, rest);
        rest -= sedge;
        lichen = Mathf.Min(lichen, rest);
        return new TundraLook(water, shingle, sand, earth, mud, snow, sedge, lichen);
    }
}
