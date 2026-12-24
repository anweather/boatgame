using System.Collections.Generic;
using UnityEngine;

// The pack finding a sailor (K44, D24), run by the machine that masters the place (D19) and stepped by its clock: within hearing they click, answering one another, while they close round, each keeping its distance and going round the sailor, never past them; then not a sound for twenty seconds at least; then all three come. One knocks the sailor down and empties their hands, and the pack is gone until its next hunt: it kills nobody. A held torch keeps it off at any moment, it does not come into deep water, and a sailor who goes far enough off while it clicks has lost it. It takes no chance: the same sailor walking the same way meets the same rush.
public enum PackDoing
{
    Hunting,
    Clicking,
    Silent,
    Rushing,
    Leaving,
}

public struct SailorNear
{
    public Vector2 at;
    public float depth;
    public bool torch, aboard;
}

public struct Knock
{
    public int raptor;
    public Vector2 push;
    public float downSeconds;
    public bool emptiesHands;
}

public sealed class PackRush
{
    public const float Creep = 3f, LooksAgain = 0.5f, ClickEvery = 1.3f, RoundBy = 0.6f;

    readonly RaptorPack pack;
    readonly LegendGround ground;
    readonly LegendSettings s;
    readonly Trail[] ways = new Trail[RaptorPack.Count];
    readonly float[] gone = new float[RaptorPack.Count];
    public readonly Vector2[] at = new Vector2[RaptorPack.Count], heading = new Vector2[RaptorPack.Count];
    float sinceLooked, sinceClick;
    int clicks;
    long done = -1;

    public PackDoing Doing { get; private set; }

    public float Since { get; private set; }

    public Trail WayOf(int raptor) => ways[raptor];

    public float GoneOf(int raptor) => gone[raptor];

    public PackRush(RaptorPack pack, LegendGround ground, LegendSettings settings)
    {
        this.pack = pack;
        this.ground = ground;
        s = settings;
    }

    public void From(in PackTold told)
    {
        Become(told.doing);
        Since = told.since;
        for (int k = 0; k < at.Length; k++)
        {
            at[k] = told.At(k);
            heading[k] = new Vector2(Mathf.Sin(told.Turn(k)), Mathf.Cos(told.Turn(k)));
            ways[k] = null;
        }
    }

    public Knock? Step(double world, float dt, float storm, SailorNear sailor, out int clicked)
    {
        clicked = -1;
        Since += dt;
        sinceLooked += dt;
        bool hunting = pack.Hunting(world, storm, out long hunt) && hunt != done;
        bool barred = sailor.torch || sailor.aboard || sailor.depth > s.deepWater || !hunting || pack.Camp(sailor.at);
        switch (Doing)
        {
            case PackDoing.Hunting:
                for (int k = 0; k < at.Length; k++)
                {
                    var a = pack.At(k, world);
                    at[k] = a.at;
                    heading[k] = a.heading;
                    ways[k] = a.trail;
                    gone[k] = a.gone;
                }
                if (!barred && Nearest(sailor.at) <= s.clicksWithin) Become(PackDoing.Clicking);
                return null;
            case PackDoing.Clicking:
                if (barred || Nearest(sailor.at) > s.losesPast) return Leave(hunt);
                sinceClick += dt;
                if (sinceClick >= ClickEvery)
                {
                    sinceClick -= ClickEvery;
                    clicked = clicks++ % at.Length;
                }
                Close(sailor.at, dt);
                if (Since >= s.clicksLeast && Nearest(sailor.at) <= s.rushWithin) Become(PackDoing.Silent);
                return null;
            case PackDoing.Silent:
                if (barred || Nearest(sailor.at) > s.losesPast) return Leave(hunt);
                Close(sailor.at, dt);
                if (Since >= s.silenceLeast && Nearest(sailor.at) <= s.rushWithin) Become(PackDoing.Rushing);
                return null;
            case PackDoing.Rushing:
                if (barred || Since > s.rushMost) return Leave(hunt);
                Toward(_ => sailor.at, s.packRush, dt, 0f);
                for (int k = 0; k < at.Length; k++)
                {
                    if ((at[k] - sailor.at).magnitude > s.knockReach) continue;
                    Leave(hunt);
                    return new Knock { raptor = k, push = heading[k] * s.knockPush, downSeconds = s.knockDownSeconds, emptiesHands = true };
                }
                return null;
            default:
                Toward(k => pack.At(k, world).at, s.packPace * 1.5f, dt, 0.05f, true);
                bool back = true;
                for (int k = 0; k < at.Length; k++) back &= (at[k] - pack.At(k, world).at).magnitude < 0.3f;
                if (back) Become(PackDoing.Hunting);
                return null;
        }
    }

    Knock? Leave(long hunt)
    {
        if (Doing != PackDoing.Clicking) done = hunt >= 0 ? hunt : done;
        Become(PackDoing.Leaving);
        return null;
    }

    void Become(PackDoing next)
    {
        Doing = next;
        Since = 0f;
        sinceLooked = LooksAgain;
        sinceClick = 0f;
    }

    public float Nearest(Vector2 to)
    {
        float near = float.MaxValue;
        foreach (var p in at) near = Mathf.Min(near, (p - to).magnitude);
        return near;
    }

    void Close(Vector2 sailor, float dt)
    {
        float from = Bearing(sailor, at[0]);
        Toward(k =>
        {
            float own = Bearing(sailor, at[k]), left = Mathf.DeltaAngle(own * Mathf.Rad2Deg, (from + k * Mathf.PI * 2f / at.Length) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            float a = own + Mathf.Clamp(left, -RoundBy, RoundBy);
            return sailor + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s.stalkRing;
        }, Creep, dt, 2f, holdsOff: sailor);
    }

    static float Bearing(Vector2 from, Vector2 to) => Mathf.Atan2(to.y - from.y, to.x - from.x);

    float HoldsOff => s.packRush * s.turnSeconds + s.knockReach;

    void Toward(System.Func<int, Vector2> to, float speed, float dt, float near, bool allTheWay = false, Vector2? holdsOff = null)
    {
        bool look = sinceLooked >= LooksAgain;
        if (look) sinceLooked = 0f;
        for (int k = 0; k < at.Length; k++)
        {
            var goal = to(k);
            if (look)
            {
                var way = ground.ClearLine(at[k], goal) ? new List<Vector2> { at[k], goal } : ground.Route(at[k], goal);
                if (way != null && way.Count > 1)
                {
                    way[0] = at[k];
                    if (allTheWay) way.Add(goal);
                    ways[k] = new Trail(way);
                    gone[k] = 0f;
                }
                else ways[k] = null;
            }
            if (ways[k] == null || (goal - at[k]).magnitude <= near) continue;
            float next = Mathf.Min(gone[k] + speed * dt, ways[k].length);
            if (holdsOff.HasValue && Nears(ways[k].At(next), at[k], holdsOff.Value)) continue;
            gone[k] = next;
            heading[k] = ways[k].Heading(gone[k], 0.6f);
            at[k] = ways[k].At(gone[k]);
        }
    }

    bool Nears(Vector2 next, Vector2 now, Vector2 sailor)
    {
        float then = (next - sailor).magnitude;
        return then < HoldsOff && then < (now - sailor).magnitude;
    }
}
