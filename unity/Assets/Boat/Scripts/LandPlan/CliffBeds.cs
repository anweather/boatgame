using System.Collections.Generic;
using UnityEngine;

// The beds of a basalt island's rock (C184, the study docs/design/studies/cliffs.md): stacked lava flows, each a soft rubbly base, a hard columnar colonnade, an entablature of fine hackly columns or one massive sheeted body, and a red scoria top, with red bole and ash tuff between some flows, all dipping a little one way; from the seed, pinned so that a hard flow caps the waterfall's lip with a soft bed under it and a hard bench at its foot, as a real fall stands where its stream found a caprock.
public enum CliffBedKind { Colonnade, Entablature, Sheeted, Scoria, Bole, Tuff }

public readonly struct CliffBed
{
    public readonly float bottom, top;
    public readonly CliffBedKind kind;
    public readonly int flow;
    public readonly float joint;

    public CliffBed(float bottom, float top, CliffBedKind kind, int flow, float joint)
    {
        this.bottom = bottom;
        this.top = top;
        this.kind = kind;
        this.flow = flow;
        this.joint = joint;
    }

    public float Thick => top - bottom;
    public float Hardness => CliffBeds.HardnessOf(kind);
    public float Permeability => CliffBeds.PermeabilityOf(kind);
    public bool Hard => Hardness >= 0.7f;

    public float Holds => kind switch
    {
        CliffBedKind.Colonnade => 0.4f * joint,
        CliffBedKind.Entablature => 0.6f,
        CliffBedKind.Sheeted => Mathf.Min(Thick * 0.9f, 7f),
        CliffBedKind.Tuff => Mathf.Min(Thick * 0.4f, 1.5f),
        CliffBedKind.Scoria => 0.25f,
        _ => 0.1f,
    };
}

public sealed class CliffBeds
{
    public const float From = -90f, To = 280f;
    public const float BenchUp = 0.3f, BenchThick = 2.5f, RecessHigh = 3.4f, CapOver = 1.5f;
    public const float DipLeast = 0.008f, DipMost = 0.028f;
    const int Salt = 7100;

    public readonly List<CliffBed> beds = new();
    public readonly Vector2 dip, pinAt;
    public readonly float bench, recessTop, capTop;

    public static float HardnessOf(CliffBedKind kind) => kind switch
    {
        CliffBedKind.Colonnade => 1f,
        CliffBedKind.Sheeted => 0.95f,
        CliffBedKind.Entablature => 0.8f,
        CliffBedKind.Tuff => 0.4f,
        CliffBedKind.Scoria => 0.3f,
        _ => 0.18f,
    };

    public static float PermeabilityOf(CliffBedKind kind) => kind switch
    {
        CliffBedKind.Scoria => 1f,
        CliffBedKind.Colonnade => 0.35f,
        CliffBedKind.Entablature => 0.2f,
        CliffBedKind.Sheeted => 0.15f,
        CliffBedKind.Tuff => 0.1f,
        _ => 0.02f,
    };

    public CliffBeds(IEnumerable<CliffBed> stack)
    {
        beds.AddRange(stack);
        dip = Vector2.zero;
        pinAt = Vector2.zero;
    }

    public CliffBeds(int seed, Vector2 pinAt, float footLevel, float lipLevel)
    {
        this.pinAt = pinAt;
        float angle = Seeded.Unit(seed, Salt) * 2f * Mathf.PI;
        dip = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Mathf.Lerp(DipLeast, DipMost, Seeded.Unit(seed, Salt + 1));
        bench = footLevel + BenchUp;
        recessTop = bench + RecessHigh;
        capTop = Mathf.Max(lipLevel + CapOver, recessTop + 6f);
        int flow = 0;
        var below = new List<CliffBed>();
        float benchJoint = Mathf.Lerp(0.8f, 1.3f, Seeded.Unit(seed, Salt + 2));
        below.Add(new CliffBed(bench - BenchThick, bench, CliffBedKind.Colonnade, 0, benchJoint));
        float z = bench - BenchThick;
        int k = 0;
        while (z > From)
        {
            var unit = Flow(seed, 1000 + k++, --flow, z, true);
            foreach (var bed in unit) below.Add(bed);
            z = unit[unit.Count - 1].bottom;
        }
        for (int i = below.Count - 1; i >= 0; i--) beds.Add(below[i]);
        beds.Add(new CliffBed(bench, bench + RecessHigh * 0.7f, CliffBedKind.Tuff, 1, 2.5f));
        beds.Add(new CliffBed(bench + RecessHigh * 0.7f, recessTop, CliffBedKind.Scoria, 1, 0.5f));
        beds.Add(new CliffBed(recessTop, capTop, CliffBedKind.Sheeted, 1, Mathf.Lerp(3f, 5f, Seeded.Unit(seed, Salt + 3))));
        z = capTop;
        flow = 2;
        k = 0;
        while (z < To)
        {
            var unit = Flow(seed, 2000 + k++, flow++, z, false);
            beds.AddRange(unit);
            z = unit[unit.Count - 1].top;
        }
    }

    float U(int seed, int unit, int i) => Seeded.Unit(seed, Salt + 10 + unit, i);

    List<CliffBed> Flow(int seed, int unit, int flow, float from, bool downward)
    {
        var parts = new List<(CliffBedKind kind, float thick, float joint)>();
        float r = U(seed, unit, 0);
        if (r < 0.3f) parts.Add((CliffBedKind.Bole, Mathf.Lerp(0.3f, 1.4f, U(seed, unit, 1)), 0.3f));
        else if (r < 0.45f) parts.Add((CliffBedKind.Tuff, Mathf.Lerp(1f, 3.5f, U(seed, unit, 1)), Mathf.Lerp(1.5f, 3f, U(seed, unit, 7))));
        float total = Mathf.Lerp(4f, 20f, Mathf.Pow(U(seed, unit, 2), 1.2f));
        parts.Add((CliffBedKind.Scoria, Mathf.Lerp(0.4f, 1.1f, U(seed, unit, 3)), 0.5f));
        float column = Mathf.Lerp(0.7f, 1.4f, U(seed, unit, 4));
        if (total < 8f) parts.Add((CliffBedKind.Sheeted, total, Mathf.Lerp(2f, 5f, U(seed, unit, 5))));
        else
        {
            float colonnade = total * Mathf.Lerp(0.3f, 0.65f, U(seed, unit, 5));
            parts.Add((CliffBedKind.Colonnade, colonnade, column));
            if (U(seed, unit, 8) < 0.6f) parts.Add((CliffBedKind.Entablature, total - colonnade, 0.4f));
            else parts.Add((CliffBedKind.Sheeted, total - colonnade, Mathf.Lerp(2f, 5f, U(seed, unit, 9))));
        }
        parts.Add((CliffBedKind.Scoria, Mathf.Lerp(0.8f, 3f, U(seed, unit, 6)), 0.5f));
        var made = new List<CliffBed>();
        float z = from;
        if (downward)
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                made.Add(new CliffBed(z - parts[i].thick, z, parts[i].kind, flow, parts[i].joint));
                z -= parts[i].thick;
            }
        else
            foreach (var p in parts)
            {
                made.Add(new CliffBed(z, z + p.thick, p.kind, flow, p.joint));
                z += p.thick;
            }
        return made;
    }

    public float Datum(Vector2 local) => Vector2.Dot(dip, local - pinAt);

    public int At(Vector2 local, float y) => Index(y - Datum(local));

    public int Index(float level)
    {
        int lo = 0, hi = beds.Count - 1;
        if (level < beds[0].bottom) return 0;
        if (level >= beds[hi].top) return hi;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (beds[mid].top <= level) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    public CliffBed Bed(Vector2 local, float y) => beds[At(local, y)];
}
