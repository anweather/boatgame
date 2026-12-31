using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where the people of a village or a kept town go when it rains (#595), worked out once as the town is made and kept with them: each, in the order they set out in (Leaves), to the nearest dry place they can walk to, but rather a little farther to where somebody already stands (Company), at most MostTogether in one place and never nearer than Apart; whoever is still alone after that goes over to another who is; all with their face to the rain. Whoever stands dry where they are stays; whoever has no roof within reach goes in at the nearest door (doors) until it is over, and whoever sits with neither gets up. The same places for every player, whenever they come.
public sealed class RainRun
{
    public readonly Vector3[] path;
    public readonly float faces;
    public readonly bool open, indoors;

    public RainRun(Vector3[] path, float faces, bool open = false, bool indoors = false) => (this.path, this.faces, this.open, this.indoors) = (path, faces, open, indoors);
}

public static class RainRuns
{
    public const float Farthest = 34f, Company = 15f, Together = 1.7f, Apart = 0.64f, FirstLeaves = 0.6f, LastLeaves = 9f, StepsOff = 0.62f, AtTheDoor = 1f;
    public const int MostTogether = 3;
    const int Salt = 5952;

    public static float Leaves(int number) => Mathf.Lerp(FirstLeaves, LastLeaves, Mathf.Pow(Seeded.Unit(number, 1, Salt), 1.5f));

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static bool Near(Vector3 a, Vector3 b, float within) => Mathf.Abs(a.y - b.y) < 1.2f && (Flat(a) - Flat(b)).sqrMagnitude < within * within;

    public static (RainRun[] runs, bool[] dry) Of(IUnderfoot under, IReadOnlyList<PlacePerson> people, Func<PlacePerson, bool> stays = null, IReadOnlyList<Vector2> doors = null)
    {
        var all = new Going(under, people, doors ?? Array.Empty<Vector2>());
        var order = Enumerable.Range(0, people.Count).OrderBy(i => Leaves(people[i].number)).ThenBy(i => i).ToArray();
        foreach (int i in order) all.Stays(i, stays);
        foreach (int i in order)
            if (!all.dry[i]) all.Goes(i, false);
        foreach (int i in order)
            if (all.Alone(i)) all.Goes(i, true);
        foreach (int i in order)
            if (!all.dry[i] && all.runs[i] == null && people[i].pose is PlacePose.Floor or PlacePose.Sit or PlacePose.Mend or PlacePose.Squat) all.runs[i] = Rises(under, people[i]);
        return (all.runs, all.dry);
    }

    sealed class Going
    {
        public readonly RainRun[] runs;
        public readonly bool[] dry;
        readonly Vector3?[] waits;
        readonly IUnderfoot under;
        readonly IReadOnlyList<PlacePerson> people;
        readonly IReadOnlyList<Vector2> doors;
        readonly FootWays ways;

        public Going(IUnderfoot under, IReadOnlyList<PlacePerson> people, IReadOnlyList<Vector2> doors)
        {
            (this.under, this.people, this.doors) = (under, people, doors);
            (runs, dry, waits, ways) = (new RainRun[people.Count], new bool[people.Count], new Vector3?[people.Count], new FootWays(under));
        }

        public void Stays(int i, Func<PlacePerson, bool> stays)
        {
            dry[i] = stays?.Invoke(people[i]) == true || under.Dry(Flat(people[i].at), people[i].at.y);
            if (dry[i]) waits[i] = people[i].at;
        }

        int Within(Vector3 at, int but, float metres) => waits.Where((w, k) => k != but && w is { } o && Near(o, at, metres)).Count();

        public bool Alone(int i) => runs[i] is { indoors: false } && Within(waits[i].Value, i, Together) == 0;

        bool AtADoor(Vector3 at) => doors.Any(d => (d - Flat(at)).sqrMagnitude < AtTheDoor * AtTheDoor);

        float? Costs(FootWays.Come c, int i, bool only)
        {
            if (!under.Dry(Flat(c.at), c.at.y)) return null;
            int with = Within(c.at, i, Together);
            return with >= MostTogether || only && with == 0 || Within(c.at, i, Apart) > 0 ? null : c.metres - (with > 0 ? Company : 0f);
        }

        public void Goes(int i, bool only)
        {
            FootWays.Come? best = null, door = null;
            float least = float.PositiveInfinity;
            foreach (var c in ways.Reach(people[i].at, Farthest))
            {
                if (door == null && !only && AtADoor(c.at)) door = c;
                if (c.metres - Company > least) break;
                if (Costs(c, i, only) is not { } cost || cost >= least) continue;
                (best, least) = (c, cost);
            }
            if (best is { } to)
            {
                waits[i] = to.at;
                runs[i] = new RainRun(ways.Way(to), Outward(under, to.at));
            }
            else if (door is { } home) runs[i] = new RainRun(ways.Way(home), 0f, false, true);
        }
    }

    static RainRun Rises(IUnderfoot under, PlacePerson p)
    {
        for (int k = 0; k < 8; k++)
        {
            float turn = p.turn + 45f * (k % 2 == 0 ? k / 2 : -(k + 1) / 2), a = turn * Mathf.Deg2Rad;
            var to = Flat(p.at) + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * StepsOff;
            if (under.Stands(to, p.at.y) is { } y && Mathf.Abs(y - p.at.y) < FootWays.StepUp) return new RainRun(new[] { p.at, new Vector3(to.x, y, to.y) }, turn, true);
        }
        return null;
    }

    static float Outward(IUnderfoot under, Vector3 at)
    {
        var sum = Vector2.zero;
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            for (float m = 0.4f; m <= 2.4f; m += 0.4f)
            {
                var p = Flat(at) + way * m;
                if (under.Stands(p, at.y) is not { } y || Mathf.Abs(y - at.y) > 0.6f) break;
                if (under.Dry(p, y)) continue;
                sum += way / m;
                break;
            }
        }
        return sum.sqrMagnitude < 1e-4f ? 0f : Mathf.Atan2(sum.x, sum.y) * Mathf.Rad2Deg;
    }
}
