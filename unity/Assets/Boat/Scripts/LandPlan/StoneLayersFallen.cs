// A cliff of the great fall's rock (654, FallBeds) as StoneLayers is asked of it: the bed and the block a place lies in, at the size its page has grown it to, and how far that block stands back.
using UnityEngine;

public sealed partial class StoneLayers
{
    public bool AsAtTheFall => page.breaks == LayerBreak.Fallen;

    public LayerHere FallenAt(float x, float y, float z, out LayerJoint block)
    {
        float grown = page.grown, level = FallenLevel(x, y, z);
        var bed = FallBeds.At(level, seed);
        block = FallBeds.BlockAt(bed, x / grown, z / grown);
        (block.x, block.z, block.wide) = (block.x * grown, block.z * grown, block.wide * grown);
        float tall = bed.tall * grown;
        return new LayerHere(bed.bed, bed.up * grown, tall, bed.kind == FallKind.Crumbling ? tall : 0f, bed.kind == FallKind.Massive ? tall + 1f : tall + 0.5f, tall + 1f);
    }

    float FallenLevel(float x, float y, float z) => (Level(x, y, z) - FallBeds.Wave * StoneLayers.Noise(x / FallBeds.WaveWide, z / FallBeds.WaveWide, FallBeds.LeanSalt + 16)) / page.grown;

    static FallKind KindHere(in LayerHere here) => here.soft > 0f ? FallKind.Crumbling : here.stone > here.thick + 0.75f ? FallKind.Massive : FallKind.Plain;

    const float BlocksFromAfar = 2.6f;

    public float FallenBack(in LayerHere here, in LayerJoint block, float x, float z, bool broad)
    {
        var kind = KindHere(here);
        float nose = StoneLayers.Noise(x / page.noseWide, z / page.noseWide, NoseSalt) + 0.45f * StoneLayers.Noise(x / (0.41f * page.noseWide), z / (0.41f * page.noseWide), NoseSalt + 16), bay = FallBeds.Bay(block.x, block.z, seed);
        float back = page.nose * Mathf.Clamp01(0.5f + 0.45f * nose) + 0.9f * bay + page.grown * block.mass + Gullied(x, z);
        if (broad && here.thick < BlocksFromAfar) return Mathf.Min(back + 0.6f + 0.5f * bay, Farthest);
        float some = 1f - (1f - FallBeds.CalmKeeps) * (1f - bay) * FallBeds.Calm(block.x / page.grown, block.middle, block.z / page.grown, seed);
        float set = some * FallBeds.BedBack(here.layer, kind, seed) * Mathf.Clamp(0.75f + 0.8f * StoneLayers.Noise(block.x / 11f + 3f * here.layer, block.z / 11f, LedgeSalt), 0.2f, 1.4f);
        back += FallBeds.Stepped(set + some * page.grown * FallBeds.BlockBack(block, kind, here.thick / page.grown, block.wide / page.grown, bay, out uint own, out float gone));
        back += some * page.grown * gone * FallBeds.Wedge(block, own, x, z);
        return Mathf.Clamp(back + some * FallBeds.Leaning(block, own, here.up, here.thick, x, z), 0f, Farthest);
    }

    static Vector3 FallenWay(in LayerJoint a, in LayerJoint b, Vector3 way)
    {
        bool east = a.i != b.i, north = a.j != b.j;
        var n = east && north ? way : east ? new Vector3(East, a.leanEast, North) : new Vector3(-North, a.leanNorth, East);
        return n.normalized * (Vector3.Dot(n, way) < 0f ? -1f : 1f);
    }
}
