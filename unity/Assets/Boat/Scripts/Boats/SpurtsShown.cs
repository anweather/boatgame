using UnityEngine;

// The water spurting in at the holes in the ship's hull, seen (out of PatchesShown): at each hole under the sea, as fast as the water over it drives it and as much as it lets in.
public sealed class SpurtsShown
{
    public const float SpurtsPerLitre = 30f;

    readonly PatchesShown of;
    readonly Patches set;
    readonly ParticleSystem water;

    public SpurtsShown(PatchesShown of)
    {
        this.of = of;
        set = of.Set;
        water = PatchParticles.Made(of.transform, "Ship's leaks", PatchParticles.Smoke(), 900);
        var pour = water.GetComponent<ParticleSystemRenderer>();
        pour.renderMode = ParticleSystemRenderMode.Stretch;
        pour.velocityScale = 0.08f;
        pour.lengthScale = 1.2f;
        var falls = water.main;
        falls.gravityModifier = 0.3f;
    }

    public void Emit(SeaOverHoles seaOver, int stride)
    {
        var ep = new ParticleSystem.EmitParams();
        float perPatch = Bilge.HoledBy(BoatFire.HoleIsABlowOf);
        foreach (int i in seaOver.Holes)
        {
            var p = set.PlaceOf(i);
            float over = seaOver.Over(i);
            float share = BoatFire.UnderShare(p, set.SizeOf(i), over);
            if (share <= 0f) continue;
            var outward = of.transform.TransformDirection(new Vector3(Mathf.Sign(p.x), 0f, 0f));
            float speed = Mathf.Min(Mathf.Sqrt(2f * 9.81f * Mathf.Max(0.05f, over - p.y)), 4f);
            int count = Mathf.CeilToInt(share * perPatch * SpurtsPerLitre * PatchesShown.EmitsEvery);
            var surface = of.transform.TransformPoint(new Vector3(p.x, Mathf.Min(over, p.y + set.SizeOf(i) * 0.5f), p.z));
            for (int k = 0; k < count; k++)
            {
                uint h = (uint)(i * 2654435761u) ^ (uint)((stride * 31 + k) * 40503);
                float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, s = ((h >> 20) & 1023) / 1023f;
                var along = of.transform.forward * ((u - 0.5f) * 0.3f);
                float off = 0.3f + 0.6f * v;
                ep.position = surface + outward * off + along * 2f + Vector3.up * 0.05f;
                ep.velocity = (-outward * speed - along * 2f / Mathf.Max(off, 0.1f) + Vector3.down * 0.2f) * (0.8f + 0.4f * s);
                ep.startSize = 0.12f + 0.14f * s;
                ep.startLifetime = off / Mathf.Max(speed * 0.8f, 0.3f) + 0.2f;
                ep.startColor = new Color(0.88f, 0.93f, 0.95f, 0.9f);
                water.Emit(ep, 1);
            }
        }
    }
}
