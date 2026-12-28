using UnityEngine;

// Whether somebody on foot is held fast, whatever they stand on: for TriesFor seconds of their own trying they have pushed in Ways clearly different directions and got nowhere in any, jumped Jumps times, and not come FreeFrom from where they were. Whoever stands still is not trying; whoever is apart (swims, climbs, sits, rides, pushes a boat, holds something heavy, stands in the surf, is held on purpose) begins again. Asked once a frame (SetFree).
public struct HeldTries
{
    public Vector3 at, wished;
    public bool jumps, rests, apart;
}

public sealed class HeldFast
{
    public const float TriesFor = 10f, FreeFrom = 0.5f, PushedFor = 0.25f, GetsOn = 0.35f, JumpsApart = 0.3f, Forgets = 30f;
    public const int Ways = 4, Jumps = 2, Round = 12, Apart = 2;
    const float Pushes = 1e-5f;

    readonly float[] pushed = new float[Round];
    Vector3 from, last;
    float tried, still, sinceJump;
    int jumped;

    public void Begins(Vector3 at)
    {
        from = last = at;
        tried = still = 0f;
        sinceJump = JumpsApart;
        jumped = 0;
        System.Array.Clear(pushed, 0, Round);
    }

    static float Flat(Vector3 by) => new Vector2(by.x, by.z).magnitude;

    public static bool Away(in HeldTries t, Vector3 from) => Flat(t.at - from) > FreeFrom || t.rests && Mathf.Abs(t.at.y - from.y) > FreeFrom;

    public static float Share(Vector3 gone, Vector3 wished)
    {
        float far = Flat(wished);
        return far < Pushes ? 0f : (gone.x * wished.x + gone.z * wished.z) / (far * far);
    }

    public bool Step(in HeldTries t, float dt)
    {
        var gone = t.at - last;
        last = t.at;
        if (t.apart || Away(t, from))
        {
            Begins(t.at);
            return false;
        }
        bool pushes = Flat(t.wished) >= Pushes;
        sinceJump += dt;
        if (!pushes && !t.jumps)
        {
            still += dt;
            if (still > Forgets) Begins(t.at);
            return false;
        }
        still = 0f;
        if (t.jumps && sinceJump >= JumpsApart) (jumped, sinceJump) = (jumped + 1, 0f);
        if (pushes)
        {
            tried += dt;
            if (Share(gone, t.wished) < GetsOn) pushed[WayOf(t.wished)] += dt;
        }
        if (tried < TriesFor || jumped < Jumps || WaysPushed() < Ways) return false;
        Begins(t.at);
        return true;
    }

    static int WayOf(Vector3 wished) => Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(wished.x, wished.z) / (2f * Mathf.PI), 1f) * Round) % Round;

    int WaysPushed()
    {
        int most = 0;
        for (int first = 0; first < Round; first++)
        {
            int n = 0;
            for (int k = 0; k <= Round - Apart; k++)
            {
                if (pushed[(first + k) % Round] < PushedFor) continue;
                n++;
                k += Apart - 1;
            }
            most = Mathf.Max(most, n);
        }
        return most;
    }
}
