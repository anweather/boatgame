using UnityEngine;

// Where a worn island file's sand ends (#1770): not at the file's cells, which the drawn grid of 4 m meets as a row of teeth, but at a line of its own, so many metres in from the last grass, wandering in and out as a dune's edge does. The land drawn under the sand is the turf behind it, so that the two part along that line alone.
public sealed partial class IsleFileGround
{
    public const float SandEach = 0.42f, SandWanders = 2.7f, SandWandersFine = 1.3f, SandUnderSea = 14f, ShallowTo = -1.6f;
    const int SandEven = 2;
    float[] sandIn, toBeach;

    void SandLaid()
    {
        lock (looks)
        {
            if (sandIn != null) return;
            toBeach = Spread(k => looks[k] == (byte)MadeLook.Beach);
            var toTurf = Spread(k => looks[k] != (byte)MadeLook.Beach && looks[k] != (byte)MadeLook.Sea);
            var into = new float[toTurf.Length];
            for (int k = 0; k < into.Length; k++) into[k] = Mathf.Clamp(toTurf[k] > 0f ? toTurf[k] - 0.5f : 0.5f - toBeach[k], -40f, 40f) * cell;
            sandIn = Softened(into, SandEven);
        }
    }

    public float SandIn(Vector2 local)
    {
        if (sandIn == null) SandLaid();
        var f = Around(local);
        return f.Mix(sandIn[f.a], sandIn[f.b], sandIn[f.c], sandIn[f.d]) + SandWanders * RiverNoise.At(Seeded, local.x / 19f, local.y / 19f) + SandWandersFine * RiverNoise.At(Seeded + 1, local.x / 7.3f, local.y / 7.3f);
    }

    const int Seeded = 1774;

    MadeLook UnderSand(Vector2 local, MadeLook look, out float sand)
    {
        sand = Mathf.Clamp(SandIn(local) * SandEach, -MadeLooks.SandHeld, MadeLooks.SandHeld);
        if (look == MadeLook.Beach) return MadeLook.Low;
        if (look != MadeLook.Sea) return look;
        var f = Around(local);
        if (toBeach[f.a] * cell > SandUnderSea || HeightAt(local) < ShallowTo)
        {
            sand = -MadeLooks.SandHeld;
            return look;
        }
        sand = MadeLooks.SandHeld;
        return MadeLook.Low;
    }
}
