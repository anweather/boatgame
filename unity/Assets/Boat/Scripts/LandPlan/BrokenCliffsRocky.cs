// Whether a place in an island's broken cliffs is rock or air, and nothing else of it (636, 656): the same answer as BrokenCliffs.At without its record, one place or a stretch of a column at a time. In a column no fresh scar reaches, what lies under the fallen stone or deep behind the old face is known to be rock a whole stretch at once, and only what is left between is asked place by place.
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const int SurelyWhole = (int)((CutsTo + Gully + 0.5f) * Unit);

    static uint Bits(int from, int until) => until <= from ? 0u : (until - from >= 32 ? uint.MaxValue : (1u << until - from) - 1u) << from;

    public uint RockyUp(int x, int y, int z, int one, float ground, float heaped, Seen seen)
    {
        uint bits = UnhewnUp(x, y, z, one, ground, heaped, seen);
        return cuts == null || bits == 0u || seen.Unhewn ? bits : bits & ~cuts.TakesUp(x / (float)Unit, y / (float)Unit, z / (float)Unit, one / (float)Unit);
    }

    uint UnhewnUp(int x, int y, int z, int one, float ground, float heaped, Seen seen)
    {
        const int Side = 32;
        int heap = 0, top = 0;
        while (top < Side && (y + top * one) / (float)Unit is var up && (up < heaped || up < ground))
        {
            if (up < heaped) heap = top + 1;
            top++;
        }
        uint bits = Bits(0, heap), left = Bits(heap, top);
        if (left == 0u) return bits;
        if (layers != null && seen.ScarsAt(this, x, z).Length == 0) bits |= seen.RimAt(this, x, z) >= RimWhole ? left : left & seen.DeepUp(this, x, y, z, one, top, SurelyWhole);
        left &= ~bits;
        if (left != 0u && layers?.masses != null && !layers.page.masses.bedded && layers.page.masses.round <= 0f && seen.ScarsAt(this, x, z).Length == 0 && !seen.SparesAt(this, x / (float)Unit, z / (float)Unit).Any) return bits | MassesUp(x, y, z, one, left, ground, seen);
        for (int k = heap; k < top; k++)
            if ((left >> k & 1u) != 0u && Rocky(x, y + k * one, z, ground, heaped, seen)) bits |= 1u << k;
        return bits;
    }

    const float Surer = 0.06f, NoNotchFrom = NotchAt + NotchTall + NotchWanders;

    uint MassesUp(int x, int y, int z, int one, uint left, float ground, Seen seen)
    {
        float fx = x / (float)Unit, fz = z / (float)Unit, high = one / (float)Unit, rimmed = seen.RimAt(this, x, z) * (CutsTo + Gully);
        ref readonly var spares = ref seen.SparesAt(this, fx, fz);
        ref var split = ref seen.Masses.here;
        uint bits = 0u;
        for (int k = 0; k < 32; k++)
        {
            if ((left >> k & 1u) == 0u) continue;
            float up = (y + k * one) / (float)Unit;
            layers.masses.At(fx, up, fz, seen.Masses, ref split);
            float front = Fronted(split, fx, up, fz, ground, spares, seen, out var on), stands = front + rimmed;
            bool rock = (stands < 0f ? front : Hollowed(front, on, fx, up, fz, ground, seen)) + rimmed >= 0f;
            int until = k + 1;
            if (up > NoNotchFrom && (stands < 0f || !layers.page.hollows)) until += Mathf.FloorToInt(SameFor(split, on, stands, ground, up, seen) / high);
            until = Mathf.Min(until, 32);
            if (rock) bits |= Bits(k, until);
            k = until - 1;
        }
        return Wedging(bits & left, left, x, y, z, one);
    }

    float SameFor(in RockSplit split, in Fronts on, float stands, float ground, float up, Seen seen)
    {
        var page = layers.page;
        float slides = seen.Upon.Steepness(on.upon, out float until) + on.moves * layers.masses.Slides(split) + 0.01f, room = Mathf.Min(until - on.upon, layers.masses.SameUntil(split, seen.Masses) - up) - Surer;
        if (ground - up - room < page.brow + Surer) slides += on.moves * 2f * StoneLayers.BrowBack / page.brow;
        return Mathf.Max(0f, Mathf.Min(room, (Mathf.Abs(stands) - Surer) / slides));
    }

    uint Wedging(uint bits, uint left, int x, int y, int z, int one)
    {
        if (wedged == null) return bits;
        for (int k = 0; k < 32; k++)
            if ((left & ~bits) >> k is var air && (air & 1u) != 0u && wedged.Holds(x / (float)Unit, (y + k * one) / (float)Unit, z / (float)Unit)) bits |= 1u << k;
        return bits;
    }

    bool FirmAt(float x, float up, float z, float ground, in KeptHere spares, Seen seen) => spares.Any && spares.Firm(ground, up) && (layers?.masses is not { } masses || spares.Firm(ground, up, up + masses.MiddleOver(x, up, z, seen.Masses)));

    public bool Rocky(int x, int y, int z, float ground, float heaped, Seen seen)
    {
        float up = y / (float)Unit, fx = x / (float)Unit, fz = z / (float)Unit;
        if (up < heaped) return true;
        if (up >= ground) return false;
        bool cut = false;
        foreach (var scar in seen.ScarsAt(this, x, z))
        {
            scar.Bite(x, y, z, out int block);
            cut |= block != 0;
        }
        if (layers == null || cut) return At(x, y, z, ground, heaped, seen.SparesAt(this, fx, fz), seen, out _) != RockSide.Air;
        if (wedged != null && wedged.Holds(fx, up, fz)) return true;
        float rims = seen.RimAt(this, x, z);
        if (rims >= RimWhole || seen.DeepAt(this, x, y, z, out _) >= SurelyWhole) return true;
        ref readonly var spares = ref seen.SparesAt(this, fx, fz);
        if (layers.masses is not { } masses) return At(x, y, z, ground, heaped, spares, seen, out _) != RockSide.Air;
        if (FirmAt(fx, up, fz, ground, spares, seen)) return true;
        ref var split = ref seen.Masses.here;
        masses.At(fx, up, fz, seen.Masses, ref split);
        return Fronting(split, fx, up, fz, ground, spares, seen) + rims * (CutsTo + Gully) >= 0f;
    }
}
