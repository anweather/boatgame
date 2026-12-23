using System.Collections.Generic;
using UnityEngine;

// The caps' people as those who make way see them (#149, PeopleMakeWay): each who walks by their stroll, each who stands, sits or works where they are put, and where a walker is drawn once they have stepped aside or waited: the stride goes on as far as the feet have, and comes to rest with the feet together.
public sealed class CapFolkWay : IWayPeople
{
    readonly List<CapStroll> strolls;
    readonly List<CapFolk> standing;
    readonly Dictionary<CapStroll, int> index = new();
    readonly Vector3[] clock;

    public readonly PeopleMakeWay way;

    public int Count => strolls.Count + standing.Count;

    public bool Holds(CapStroll s) => index.ContainsKey(s);

    public CapFolkWay(IEnumerable<CapStroll> strolls, IEnumerable<CapFolk> standing, WayGround ground, int seed = 1)
    {
        this.strolls = new List<CapStroll>(strolls);
        this.standing = new List<CapFolk>(standing);
        for (int i = 0; i < this.strolls.Count; i++) index[this.strolls[i]] = i;
        clock = new Vector3[Count];
        way = new PeopleMakeWay(seed, Count, ground);
    }

    static WayWho Who(CapFolk f) => (f.child ? WayWho.Child : 0) | f.pose switch { CapPose.Walk => WayWho.Walker, CapPose.Carry => WayWho.Loaded, _ => WayWho.Fixed };

    public WayStood At(int i, float t)
    {
        if (i >= strolls.Count)
        {
            var f = standing[i - strolls.Count];
            return new WayStood { at = f.at, turn = f.turn, who = Who(f) };
        }
        var (at, turn, _) = strolls[i].At(t);
        return new WayStood { at = at, turn = turn, walks = true, who = Who(strolls[i].folk) };
    }

    public void Step(float t, float dt, WayPlayer[] players, int count, bool dark)
    {
        for (int i = 0; i < clock.Length; i++) clock[i] = At(i, t).at;
        way.Step(this, clock, t, dt, players, count, dark);
    }

    public (Vector3 at, float turn, float step) Drawn(CapStroll s, float seconds)
    {
        if (!index.TryGetValue(s, out int i)) return s.At(seconds);
        ref readonly var a = ref way.Of(i);
        var (at, turn, step) = s.At(seconds - (a.on ? a.behind : 0f));
        if (!a.on) return (at, turn, step);
        step += a.steps / (4f * CapPerson.Stride(s.folk)) * 2f * Mathf.PI;
        if (a.stride < 1f && (a.steps != 0f || a.behind != 0f))
        {
            float together = (Mathf.Round(step / Mathf.PI - 0.5f) + 0.5f) * Mathf.PI;
            step = Mathf.Lerp(step, together, 1f - a.stride);
        }
        return (a.at, a.turn, step);
    }
}
