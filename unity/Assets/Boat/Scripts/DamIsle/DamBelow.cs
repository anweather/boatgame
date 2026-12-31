using System;

// Below the dam when the sluice is open (701): the stream as a line of places (x, bed, z, half its width) and what its water does with somebody standing in it, and with the old barge. Whoever is in water over the thighs is lifted and borne down the middle to the beach, never under and never faster than a brisk walk; the barge floats once there is water enough under it, goes down the same way and lies where the water leaves it.
public sealed class DamBelow
{
    public const float Lifts = 0.95f, Fastest = 2.3f, BargeDraws = 0.42f, BargeEnds = 96f, Shallow = 0.45f;
    readonly float[] line;
    public readonly int many;
    public float barge, bargeHigh, x, z, bed, half, wayX, wayZ, along;

    public DamBelow(float[] line, float barge)
    {
        this.line = line;
        this.barge = barge;
        many = line.Length / 4;
    }

    public void At(float station)
    {
        float k = Math.Max(0f, Math.Min(many - 1.001f, station));
        int i = (int)k, o = i * 4;
        k -= i;
        x = line[o] + (line[o + 4] - line[o]) * k;
        bed = line[o + 1] + (line[o + 5] - line[o + 1]) * k;
        z = line[o + 2] + (line[o + 6] - line[o + 2]) * k;
        half = line[o + 3] + (line[o + 7] - line[o + 3]) * k;
        wayX = line[o + 4] - line[o];
        wayZ = line[o + 6] - line[o + 2];
        float l = (float)Math.Sqrt(wayX * wayX + wayZ * wayZ);
        wayX /= l;
        wayZ /= l;
        along = station;
    }

    public float Nearest(float px, float pz)
    {
        float best = 1e9f, at = 0f;
        for (int k = 0; k < many; k++)
        {
            float dx = line[k * 4] - px, dz = line[k * 4 + 2] - pz, d = dx * dx + dz * dz;
            if (d >= best) continue;
            best = d;
            at = k;
        }
        return at;
    }

    public float High(float station, float flood)
    {
        At(station);
        return Math.Max(bed + Shallow + flood, 0f);
    }

    public float Carries(float px, float pz, float feet, float flood)
    {
        float k = Nearest(px, pz), high = High(k, flood), dx = px - x, dz = pz - z, off = (float)Math.Sqrt(dx * dx + dz * dz);
        if (off > half + 7f || flood < 0.35f || high - feet < Lifts || pz < -238f) return 0f;
        float inward = Math.Min(1f, off / 4f) * 0.5f;
        float ix = off > 0.1f ? -dx / off * inward : 0f, iz = off > 0.1f ? -dz / off * inward : 0f;
        wayX += ix;
        wayZ += iz;
        return Fastest * Math.Min(1f, (high - feet - Lifts) / 0.4f + 0.35f);
    }

    public void Step(float flood, float seconds)
    {
        float high = High(barge, flood), deep = high - bed;
        if (deep > BargeDraws + 0.5f && barge < BargeEnds) barge = Math.Min(BargeEnds, barge + Math.Min(1.4f, (deep - BargeDraws - 0.5f) * 1.6f) * seconds);
        high = High(barge, flood);
        bargeHigh = Math.Max(high, bed + 0.62f + BargeDraws * 0.6f);
    }
}
