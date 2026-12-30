using System;

// The castle island's shy animals (#1823). A deer grazes, lifts its head when a visitor comes within Lifts metres and keeps it up while they are there and a few seconds after. A heron stands in the water; when a visitor comes within Flies metres it leaps up, beats away in a rising round over the fields and comes down where it stood once nobody is near, or on the next heron's round if somebody still is. No luck in it. `spots` is where each heron stands, x, height, z, one after another. Metres, radians from north toward east.
public sealed class CastleWild
{
    public const float Lifts = 17f, Watches = 4f, Flies = 12f, Round = 17f, Speed = 7.5f;
    public readonly int herons, deer;
    public readonly float[] x, y, z, way, beat, flying, lifted;
    readonly float[] spots, grazes, phase, up, wary;

    public CastleWild(float[] spots, int herons, float[] grazes, int deer)
    {
        (this.spots, this.herons, this.grazes, this.deer) = (spots, herons, grazes, deer);
        x = new float[herons];
        y = new float[herons];
        z = new float[herons];
        way = new float[herons];
        beat = new float[herons];
        flying = new float[herons];
        phase = new float[herons];
        up = new float[herons];
        lifted = new float[deer];
        wary = new float[deer];
        for (int k = 0; k < herons; k++) (x[k], y[k], z[k], way[k]) = (spots[k * 3], spots[k * 3 + 1], spots[k * 3 + 2], k * 2.4f);
    }

    static float Far(float ax, float az, float bx, float bz) => (float)Math.Sqrt((ax - bx) * (ax - bx) + (az - bz) * (az - bz));

    public void Step(float eyeX, float eyeZ, float seconds)
    {
        for (int k = 0; k < deer; k++)
        {
            wary[k] = Far(eyeX, eyeZ, grazes[k * 3], grazes[k * 3 + 2]) < Lifts ? Watches + k % 3 : Math.Max(0f, wary[k] - seconds);
            lifted[k] += ((wary[k] > 0f ? 1f : 0f) - lifted[k]) * Math.Min(1f, seconds * 3f);
        }
        for (int k = 0; k < herons; k++) Heron(k, eyeX, eyeZ, seconds);
    }

    void Heron(int k, float eyeX, float eyeZ, float seconds)
    {
        float homeX = spots[k * 3], homeY = spots[k * 3 + 1], homeZ = spots[k * 3 + 2];
        bool near = Far(eyeX, eyeZ, homeX, homeZ) < Flies;
        if (flying[k] <= 0f && !near) return;
        if (flying[k] <= 0f) (phase[k], up[k]) = (0f, 0f);
        phase[k] += seconds * Speed / Round / 6.2831853f;
        bool lands = !near && phase[k] > 0.68f;
        if (phase[k] >= 1f && !lands) phase[k] -= 1f;
        up[k] += ((lands ? 0f : 1f) - up[k]) * Math.Min(1f, seconds * 1.35f);
        float t = Math.Min(1f, phase[k]), a = t * 6.2831853f, turned = k * 2.4f, cos = (float)Math.Cos(turned), sin = (float)Math.Sin(turned), ox = Round * (1f - (float)Math.Cos(a)), oz = Round * (float)Math.Sin(a), dx = (float)Math.Sin(a), dz = (float)Math.Cos(a);
        x[k] = homeX + ox * cos - oz * sin;
        z[k] = homeZ + ox * sin + oz * cos;
        y[k] = homeY + up[k] * (9f + 2f * (k % 3));
        way[k] = (float)Math.Atan2(dx * cos - dz * sin, dx * sin + dz * cos);
        flying[k] = t >= 1f ? 0f : Math.Max(0.001f, Math.Min(1f, up[k] * 6f));
        beat[k] += seconds * (lands ? 6f : 8.5f);
    }
}
