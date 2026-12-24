// Unity's character controller as the sailor's body in a town uses it (Play/SailorTown), without Unity (brief 436): the same capsule and skin lifted by its step, gone sideways along what it meets and set down again, never onto what is steeper than its slope or higher than its step; TownStride moves it.
using UnityEngine;

public sealed class VisitorMover
{
    const float Round = TownStride.Round + TownStride.Skin, High = TownStride.Tall - 2f * TownStride.Round, Part = 0.09f, Tight = 0.0015f, Slim = 0.012f;
    static readonly float Walkable = Mathf.Cos(TownStride.Slope * Mathf.Deg2Rad);

    public readonly VisitorSkin.Near near;

    public VisitorMover(VisitorSkin skin) => near = new VisitorSkin.Near(skin);

    public bool Meets(Vector3 at, float more = 0f) => near.Meets(at + Vector3.up * Round, High, Round + more) && near.deep > Tight;

    public bool Inside(Vector3 at) => near.Meets(at + Vector3.up * Round, High, Round) && near.deep > Round - 0.05f;

    public bool Stands(Vector3 at) => !Meets(at + Vector3.up * 0.03f);

    bool Stops(Vector3 at, int way) => near.Meets(at + Vector3.up * (Round + way * Slim), High, Round - Slim) && near.deep > Tight && near.outward.y * way < -0.05f;

    float Upright(Vector3 at, float by, out bool met)
    {
        met = false;
        float gone = 0f;
        int way = by < 0f ? -1 : 1;
        by = Mathf.Abs(by);
        while (gone < by)
        {
            float next = Mathf.Min(by, gone + Part);
            if (!Stops(at + Vector3.up * (way * next), way))
            {
                gone = next;
                continue;
            }
            float free = gone, shut = next;
            for (int i = 0; i < 7; i++)
            {
                float mid = (free + shut) * 0.5f;
                if (Stops(at + Vector3.up * (way * mid), way)) shut = mid;
                else free = mid;
            }
            Stops(at + Vector3.up * (way * shut), way);
            met = true;
            gone = free;
            break;
        }
        return gone;
    }

    Vector3 Along(Vector3 at, Vector3 by, bool climbs)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(by.magnitude / Part));
        var goes = by / n;
        for (int s = 0; s < n; s++)
        {
            var was = at;
            at += goes;
            for (int k = 0; k < 6 && Meets(at); k++)
            {
                var o = near.outward;
                float flat = new Vector2(o.x, o.z).magnitude;
                if ((o.y < 0f || !climbs || Mathf.Abs(near.side.y) < Walkable) && flat > 0.05f)
                {
                    o = new Vector3(o.x, 0f, o.z) / flat;
                    at += o * Mathf.Min(near.deep / flat, 0.12f);
                }
                else at += o * near.deep;
            }
            if (!Meets(at) || near.deep < 0.01f) continue;
            return was;
        }
        return at;
    }

    public Vector3 Moves(Vector3 from, Vector3 by, float stepUp, out bool below, out bool above)
    {
        above = false;
        var side = new Vector3(by.x, 0f, by.z);
        bool goes = side.sqrMagnitude > 1e-10f;
        float up = Mathf.Max(0f, by.y), lift = goes && by.y <= 0f ? stepUp : 0f, raised = 0f;
        if (up + lift > 0f)
        {
            raised = Upright(from, up + lift, out bool met);
            above = met && up > 0f;
        }
        var at = from + Vector3.up * raised;
        if (goes) at = Along(at, side, true);
        float down = Mathf.Max(0f, -by.y) + Mathf.Min(raised, lift);
        below = false;
        if (down <= 0f) return at;
        at += Vector3.down * Upright(at, -down, out below);
        if (!below || at.y <= from.y + 0.02f || Mathf.Abs(near.side.y) >= Walkable && near.touched.y <= from.y + stepUp + 0.03f) return at;
        at = goes ? Along(from, side, false) : from;
        if (at.y > from.y) at.y = from.y;
        return at + Vector3.down * Upright(at, Mathf.Min(by.y, 0f), out below);
    }
}
