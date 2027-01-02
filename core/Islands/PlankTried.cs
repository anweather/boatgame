// A plank walk tried on an island's broken rock (703, as 700 tried its own): a body goes from the landing up the stair and along the boards to the bell and back again, steps off every two metres and must fall clear of the rock into deep water, and from there swims to the landing and stands on it. Says what is wrong, or null.
using System;
using UnityEngine;

public static class PlankTried
{
    public const float ClearLeast = 0.8f, SwimMost = 130f, StandsOff = 1.25f, OpenMost = 0.2f, CrackMost = 0.12f;
    const int BareMost = 2;
    const float Tick = 1f / 60f;

    public static string Of(PlankPlace place, BrokenCliffs rock, out string said)
    {
        said = null;
        var hewn = new PlankHewn(place);
        var seen = new BrokenCliffs.Seen { Unhewn = true };
        bool Solid(Vector3 p) => rock.InHole(p.x, p.z) ? rock.At(p, seen, out _) != RockSide.Air : p.y < rock.Drawn(p.x, p.z);
        hewn.Lay(Solid);
        return Of(hewn, Solid, out said);
    }

    public static string Of(PlankHewn hewn, Func<Vector3, bool> solid, out string said)
    {
        said = null;
        var (walk, stair) = (hewn.walk, hewn.stair);
        int bare = 0, open = 0, all = 0;
        for (float s = stair.from; s < PlankStair.PastTheFirst; s += 0.5f)
        {
            float up = stair.Up(s) - 0.5f;
            bool under = solid(walk.line.Place(s, up, stair.Outer(s) - 0.2f)) && solid(walk.line.Place(s, up, stair.Outer(s) - PlankStair.Wide));
            bare = under ? 0 : bare + 1;
            if (bare > BareMost) return FormattableString.Invariant($"no rock under the stair {-s:0} m before the walk");
            all++;
            if (!solid(walk.line.Place(s, stair.Up(s) + 1.2f, stair.Outer(s) - PlankStair.Wide - 0.5f))) open++;
        }
        if (open > all * OpenMost) return FormattableString.Invariant($"no wall beside the stair on {open} of {all} places");
        foreach (var room in new[] { walk.niche, walk.hollow })
        {
            float gone = ((IWholeRock)walk.rock).Gone(room.along, room.up, room.half, room.high, room.deep);
            if (gone > CrackMost) return FormattableString.Invariant($"{100f * gone:0} in a hundred places round a room are no rock");
        }
        foreach (var room in new[] { walk.niche, walk.hollow })
            if (Mathf.Abs(walk.rock.Face(room.along, room.up + 0.4f) - walk.Inner(room.along)) > StandsOff) return FormattableString.Invariant($"the boards stand off the rock before a room at {room.along:0} m");
        var feet = hewn.Feet();
        if (!Goes(hewn, feet, stair.from + 1f, walk.length - 0.7f) || !Goes(hewn, feet, walk.length - 0.7f, stair.from + 1f)) return "one cannot walk it";
        float clear = float.MaxValue, longest = 0f;
        for (float s = 1f; s < walk.length - 1f; s += 2f)
        {
            if (Mathf.Abs(s - walk.niche.along) < walk.niche.half) continue;
            float off = Falls(hewn, feet, s, solid, out float swum);
            if (off < ClearLeast) return FormattableString.Invariant($"a fall meets rock ({off:0.0} m) {s:0} m along");
            if (swum > SwimMost) return FormattableString.Invariant($"whoever falls {s:0} m along is not back on the landing");
            (clear, longest) = (Mathf.Min(clear, off), Mathf.Max(longest, swum));
        }
        var at = walk.line.At(0f);
        said = FormattableString.Invariant($"{walk.length:0} m long, {walk.high:0} m up, its beginning at {at.x:0}:{at.y:0}, its landing at {walk.line.At(stair.from).x:0}:{walk.line.At(stair.from).y:0}, a fall clears the rock by {clear:0.0} m, back on the landing in {longest:0} s at most");
        return null;
    }

    public static bool Goes(PlankHewn hewn, PlankFeet feet, float from, float to)
    {
        var (walk, stair) = (hewn.walk, hewn.stair);
        float Middle(float s) => s < 0.3f ? stair.Outer(Mathf.Min(s, 0f)) - PlankStair.Wide * 0.5f + 0.1f : s < PlankStair.PastTheFirst ? Mathf.Lerp(stair.Outer(0f) - PlankStair.Wide * 0.5f, 0.4f * walk.Inner(s) + 0.6f * walk.Outer(s), (s - 0.3f) / (PlankStair.PastTheFirst - 0.6f)) : 0.4f * walk.Inner(s) + 0.6f * walk.Outer(s);
        float Level(float s) => s < 0f ? stair.Up(s) : walk.Tread(s);
        var body = new PlankBody();
        body.Stand(feet, walk.line.Place(from, Level(from), Middle(from)));
        if (body.on < 0) return false;
        float way = Mathf.Sign(to - from);
        for (int k = 0; k < 60 * 240; k++)
        {
            float s = walk.line.Near(body.at).x, ahead = s + way * 0.6f;
            if ((to - s) * way < 0.3f) return body.falls == 0;
            var goal = walk.line.Place(ahead, 0f, Middle(ahead));
            body.Step(Tick, feet, walk.line, new Vector2(goal.x - body.at.x, goal.z - body.at.z).normalized * PlankBody.Pace, 1f, 0f, null);
        }
        return false;
    }

    static float Falls(PlankHewn hewn, PlankFeet feet, float s, Func<Vector3, bool> solid, out float swum)
    {
        swum = float.MaxValue;
        var (walk, stair) = (hewn.walk, hewn.stair);
        var body = new PlankBody();
        body.Stand(feet, walk.line.Place(s, walk.Tread(s), walk.Outer(s) - 0.2f));
        for (int k = 0; k < 60 * 3 && body.state == PlankIs.Walks; k++) body.Step(Tick, feet, walk.line, walk.line.Seaward(s) * 1.5f, 1f, 0f, null);
        if (body.state == PlankIs.Walks) return -1f;
        float least = 1.6f;
        for (int k = 0; k < 60 * 9 && body.state == PlankIs.Falls; k++)
        {
            body.Step(Tick, feet, walk.line, Vector2.zero, 1f, 0f, null);
            for (float round = 0f; round < 6.2f; round += 0.785f)
                for (float d = 0f; d < least; d += 0.4f)
                    if (solid(body.at + new Vector3(d * Mathf.Cos(round), 0f, d * Mathf.Sin(round)))) least = d;
        }
        if (solid(new Vector3(body.at.x, -3f, body.at.z))) return -1f;
        float land = stair.from + PlankStair.Landing * 0.5f;
        for (int k = 0; k < 60 * SwimMost; k++)
        {
            float along = walk.line.Near(body.at).x, off = feet.Shore(along) + 1.2f, ahead = Mathf.MoveTowards(along, land, 2.5f);
            var goal = Mathf.Abs(along - land) < 2f ? walk.line.Place(land, 0f, stair.Outer(land) - 0.4f) : walk.line.Place(ahead, 0f, Mathf.Max(off, feet.Shore(ahead) + 1.2f));
            body.Step(Tick, feet, walk.line, new Vector2(goal.x - body.at.x, goal.z - body.at.z).normalized, 1f, 0f, null);
            if (body.state != PlankIs.Walks) continue;
            swum = k * Tick;
            break;
        }
        return least;
    }
}
