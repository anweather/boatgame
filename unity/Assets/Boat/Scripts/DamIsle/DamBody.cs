using System;

// A body on the dam's island (701): it walks by the castle island's walker, swims in the lake and the sea where it cannot stand, and is borne along by the stream when the sluice is open. Given the ground, what is firm, the lake's level and the stream.
public sealed class DamBody
{
    public const float Floats = 1.28f, Swims = 1.5f, Arm = 0.35f, LakeSouth = -118f, Bow = 75f;
    readonly CastleWalker walker;
    readonly DamBelow below;
    public float x, y, z, borne;
    public bool swimming;

    public DamBody(float[] ground, float[] solids, DamBelow below)
    {
        walker = new CastleWalker(ground, solids);
        this.below = below;
    }

    public static bool InLake(float px, float pz)
    {
        float dz = pz - (LakeSouth - Bow);
        return px > -110f && px < 110f && pz < 130f && pz > -125f && px * px + dz * dz > (Bow + 1.6f) * (Bow + 1.6f);
    }

    public float Water(float px, float pz, float level, float flood)
    {
        if (InLake(px, pz)) return level;
        if (pz > -240f && pz < -128f && px > -40f && px < 40f)
        {
            float k = below.Nearest(px, pz), high = below.High(k, flood);
            float dx = px - below.x, dz = pz - below.z;
            return dx * dx + dz * dz < (below.half + 9f) * (below.half + 9f) ? high : 0f;
        }
        return 0f;
    }

    public void Put(float px, float py, float pz)
    {
        walker.Put(px, py, pz);
        (x, y, z) = (px, py, pz);
        swimming = false;
    }

    public void Step(float east, float north, float seconds, float level, float flood)
    {
        borne = below.Carries(x, z, walker.Under(x, z, y), flood);
        if (borne > 0f && !InLake(x, z))
        {
            east = east * 0.3f + below.wayX * borne;
            north = north * 0.3f + below.wayZ * borne;
        }
        float high = Water(x, z, level, flood), floor = walker.Under(x, z, y);
        swimming = high - floor > Floats && y < high + 0.2f;
        if (!swimming)
        {
            Freed(seconds, y);
            walker.Put(x, y, z);
            walker.falls = falls;
            walker.Step(east, north, seconds);
            (x, y, z, falls) = (walker.x, walker.y, walker.z, walker.falls);
            high = Water(x, z, level, flood);
            if (y < high - Floats && high - walker.Under(x, z, y) > Floats) (y, falls) = (high - Floats, 0f);
            return;
        }
        falls = 0f;
        Freed(seconds, y + Arm);
        float want = high - Floats, slow = borne > 0f ? 1f : 0.6f, dx = east * slow * seconds, dz = north * slow * seconds;
        y += (want - y) * Math.Min(1f, seconds * 5f);
        if (!Goes(x + dx, z + dz) && !Goes(x + dx, z)) Goes(x, z + dz);
    }

    float falls;

    void Freed(float seconds, float feet)
    {
        if (walker.Stops(x, z, feet) < 0) return;
        for (int ring = 1; ring <= 14; ring++)
            for (int k = 0; k < 12; k++)
            {
                float a = k * (float)Math.PI / 6f, px = x + (float)Math.Sin(a) * ring * 0.06f, pz = z + (float)Math.Cos(a) * ring * 0.06f;
                if (walker.Stops(px, pz, feet) >= 0 || walker.Under(px, pz, feet) > feet + CastleWalker.Knee) continue;
                float share = Math.Min(1f, seconds * 1.5f / (ring * 0.06f));
                (x, z) = (x + (px - x) * share, z + (pz - z) * share);
                return;
            }
    }

    bool Goes(float px, float pz)
    {
        if (walker.Stops(px, pz, y + Arm) >= 0 || walker.Under(px, pz, y + Arm) > y + 0.9f) return false;
        (x, z) = (px, pz);
        return true;
    }

    public float Under(float px, float pz, float feet) => walker.Under(px, pz, feet);
}
