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
        if ((layers != null || cut != WallCut.Columns || seen.broad) && seen.ScarsAt(this, x, z).Length == 0) bits |= seen.RimAt(this, x, z) >= RimWhole ? left : left & seen.DeepUp(this, x, y, z, one, heap, top, SurelyWhole);
        left &= ~bits;
        if (left != 0u && layers?.masses != null && !layers.page.masses.bedded && layers.page.masses.round <= 0f && seen.ScarsAt(this, x, z).Length == 0 && !seen.SparesAt(this, x / (float)Unit, z / (float)Unit).Any) return bits | MassesUp(x, y, z, one, left, ground, seen);
        if (left != 0u && seen.ScarsAt(this, x, z).Length == 0)
        {
            if (layers == null && (cut == WallCut.Blocks || cut == WallCut.Columns && seen.broad)) return bits | BlocksUp(x, y, z, one, left, ground, seen.SparesAt(this, x / (float)Unit, z / (float)Unit), seen);
            if (layers != null && layers.masses == null) return bits | LayersUp(x, y, z, one, left, ground, seen.SparesAt(this, x / (float)Unit, z / (float)Unit), seen);
        }
        for (int k = heap; k < top; k++)
            if ((left >> k & 1u) != 0u && Rocky(x, y + k * one, z, ground, heaped, seen)) bits |= 1u << k;
        return bits;
    }

    bool AsksPlain(int x, int z, Seen seen) => cuts == null && (layers == null ? cut == WallCut.Blocks || cut == WallCut.Columns && seen.broad : layers.masses == null) && seen.ScarsAt(this, x, z).Length == 0;

    bool IsRock(Vector3 p, float ground, float heaped, in KeptHere spares, Seen seen)
    {
        int x = Mathf.FloorToInt(p.x * Unit + 0.5f), y = Mathf.FloorToInt(p.y * Unit + 0.5f), z = Mathf.FloorToInt(p.z * Unit + 0.5f);
        if (!AsksPlain(x, z, seen)) return At(x, y, z, ground, heaped, spares, seen, out _) != RockSide.Air;
        float up = y / (float)Unit;
        if (up < heaped) return true;
        if (up >= ground) return false;
        return (layers == null ? BlocksUp(x, y, z, 1, 1u, ground, spares, seen) : LayersUp(x, y, z, 1, 1u, ground, spares, seen)) != 0u;
    }

    uint BlocksUp(int x, int y, int z, int one, uint left, float ground, in KeptHere spares, Seen seen)
    {
        float fx = x / (float)Unit, fz = z / (float)Unit, rims = seen.RimAt(this, x, z), tops = seen.CrestAt(this, x, z), crested = Mathf.Min(1f, tops), spire = Mathf.Max(0f, tops - 1f), caves = float.NaN;
        if (rims >= RimWhole) return left;
        ref var c = ref seen.CellAt(this, x, z, out int edge, out int other);
        long across = (x - (long)c.x) * -c.oz + (z - (long)c.z) * c.ox;
        uint bits = 0u;
        for (int k = 0; k < 32 && left >> k != 0u; k++)
        {
            if ((left >> k & 1u) == 0u) continue;
            int at = y + k * one, deep = seen.DeepAt(this, x, at, z, out int calm);
            float up = at / (float)Unit;
            if (deep >= SurelyWhole || spares.Any && spares.Firm(ground, up) || wedged != null && wedged.Holds(fx, up, fz))
            {
                bits |= 1u << k;
                continue;
            }
            float steadies = 0f, holds = spares.Any ? spares.Holds(up, out steadies) : 0f, sea = (at / (float)Unit - NotchAt) / NotchTall;
            float stays = holds * (0.85f * back + 0.4f) + CrestHeld * crested + SpireHeld * spire + 2f * steadies - back * (1f - Mathf.Clamp01(2f - 0.5f * step) * crested * 0.6f);
            deep += (int)((folds > 0f ? Mathf.Min(stays, 3f * holds + 4f * spire + 1.5f * crested - folds) : stays) * Unit);
            if (sea > -1f && sea < 1f)
            {
                if (float.IsNaN(caves)) caves = BrokenCliffs.Noise(x / (Unit * 19f), z / (Unit * 19f), 9);
                deep -= (int)(Notch * (1f - sea * sea) * (1f - steadies) * (1f - 0.7f * spire) * (0.75f + 0.65f * caves) * Unit);
            }
            deep += calm + (int)(rims * (CutsTo + Gully) * Unit);
            if (deep >= (int)((CutsTo + Gully) * Unit) || BlockStands(c, across, at, edge, other, deep, calm, crested, steadies, holds)) bits |= 1u << k;
        }
        return bits;
    }

    bool BlockStands(in Cell c, long across, int y, int edge, int other, int deep, int calm, float crested, float steadies, float holds)
    {
        int along = (int)((across + (long)y * c.slant) / c.wide) * c.mirror, tall = (int)((long)y * 1024 / c.large) + c.lift + (int)((long)along * c.shear / 1024) + 1024 * Unit, stack = tall / (WallPiece.Tall * Unit);
        int both = c.pick + other + stack * 5, gully = both % 3 == 0 ? 0 : (both % 7 + 2) * (int)Gully * Unit / 8, wide = (3 + both % 5) * Unit;
        if (edge < wide) deep -= (int)((long)gully * (wide - edge) / wide * (wide - edge) / wide);
        int scale = (int)(c.scale / (1f + crested + 2f * steadies + 3.5f * holds));
        deep = (int)((long)deep * 1024 / scale);
        if (deep >= (int)(CutsTo * Unit)) return true;
        const int Whole = WallPiece.Wide * Unit;
        int from = along + c.shift + Whole / 2, part = Down(from, Whole), s = from - part * Whole - Whole / 2, high = tall - stack * WallPiece.Tall * Unit;
        var piece = pieces[(c.pick + stack * 5 + (part + 8) * 7) % pieces.Length];
        ref readonly var leaf = ref piece.Leaf(piece.LeafAt(s, high, deep));
        return !leaf.gone && Off(piece, s, high, deep, leaf) + (int)((long)calm * 1024 / scale) < 0;
    }

    uint LayersUp(int x, int y, int z, int one, uint left, float ground, in KeptHere spares, Seen seen)
    {
        float fx = x / (float)Unit, fz = z / (float)Unit, rims = seen.RimAt(this, x, z);
        if (rims >= RimWhole) return left;
        var place = default(BrokenCliffs.Place);
        uint bits = 0u;
        for (int k = 0; k < 32 && left >> k != 0u; k++)
        {
            if ((left >> k & 1u) == 0u) continue;
            int at = y + k * one;
            float up = at / (float)Unit;
            place.joint = default;
            if (seen.DeepAt(this, x, at, z, out _) >= SurelyWhole || spares.Any && spares.Firm(ground, up) || wedged != null && wedged.Holds(fx, up, fz) || Laid(ref place, x, at, z, ground, spares, seen, rims * (CutsTo + Gully))) bits |= 1u << k;
        }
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
        if (AsksPlain(x, z, seen)) return (layers == null ? BlocksUp(x, y, z, 1, 1u, ground, seen.SparesAt(this, fx, fz), seen) : LayersUp(x, y, z, 1, 1u, ground, seen.SparesAt(this, fx, fz), seen)) != 0u;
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
