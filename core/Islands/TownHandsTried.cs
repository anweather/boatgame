// A kept town's hands (TownHands) tried by the walker's own body on the town's own solid parts (TownWalkedKept, TownFeet): each ladder is given the floor, ground or water before its foot and the floor past its head, looked up for what stands in it, and climbed both ways by the game's own rule (LadderWalk), or, to a sleeping shelf nobody can stand on, up until the eyes look onto it with the head clear of the roof and down again, and what is come to only by it counts as come to; each door's swing is cut short where another thing of the town stands in it; each seat is turned to where there is room for knees; what sounds and what can be taken must be in an arm's reach of a place one can come to, or, over the water, of a boat. What fails says why.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownHandsTried
{
    public const float ArmsReach = 1.25f, ArmsUp = 2.15f, Afloat = 0.5f, Shut = 14f, OpenBy = 16f, Keeps = 5f, Dt = 1f / 30f, HeadClear = 1.8f, Eyes = 1.6f, LooksOver = 0.3f, CrawlHigh = 0.8f, CrawlLeast = 0.6f;

    public static TownHands Of(MadePlace place, TownWalkedKept walked)
    {
        var hands = TownHandsMade.Of(place, walked.town.lamps.lamps.Select(l => l.at).ToList());
        foreach (var l in hands.ladders)
        {
            Ladder(l, walked);
            if (!l.Climbed && l.shelf is { } shelf) Shelf(l, shelf, walked.feet);
        }
        for (bool more = true; more;)
        {
            more = false;
            foreach (var l in hands.ladders)
                if (l.Climbed && (l.water || walked.feet.Near(l.before, 0.2f, 0.1f, 0.1f).Any(walked.Mine))) more |= walked.ComesTo(l.past);
        }
        foreach (var d in hands.doors) if (d.Opens) Door(d, walked.feet);
        foreach (var s in hands.seats) Seat(s, walked);
        foreach (var s in hands.sounds) s.stopped = Reached(s.at, walked);
        foreach (var g in hands.goods) g.stopped = Reached(g.at, walked);
        return hands;
    }

    static string Reached(Vector3 at, TownWalkedKept w)
    {
        if (w.feet.Near(at, ArmsReach, ArmsUp, 0.1f).Any(w.Mine)) return null;
        if (w.town.land.Height(at.x, at.z) < w.town.land.sea - 0.4f && at.y < w.town.land.sea + ArmsUp + Afloat) return null;
        return w.feet.Near(at, ArmsReach, 6f, 0.1f).Any(w.Mine) ? "hangs higher than an arm reaches" : "nobody can come near it";
    }

    static float Off(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    static void Ladder(TownLadder l, TownWalkedKept w)
    {
        Vector3 along = (l.head - l.foot).normalized;
        float length = (l.head - l.foot).magnitude, sea = w.town.land.sea;
        bool found = false;
        for (float t = 0f; t < length * 0.8f && !found; t += 0.1f)
        {
            var p = l.foot + along * t;
            var before = p - l.faces * 0.4f;
            var spots = w.feet.Near(before, 0.6f, 0.4f, 0.3f).Where(s => s.stands && Vector3.Dot(s.at - p, l.faces) < 0.1f).OrderBy(s => (s.at - before).sqrMagnitude).ToList();
            if (spots.Count > 0)
            {
                l.before = spots.OrderBy(s => w.Mine(s) ? 0 : 1).First().at;
                l.foot = p;
                found = true;
            }
            else if (p.y > sea - 0.5f && w.town.land.Height(before.x, before.z) < sea - 0.5f)
            {
                (l.before, l.foot, l.water) = (new Vector3(before.x, sea - 0.5f, before.z), p, true);
                found = true;
            }
        }
        if (!found)
        {
            l.stopped = "nothing to stand on before its foot";
            return;
        }
        var past = l.head + l.faces * 0.45f;
        var tops = w.feet.Near(l.head + l.faces * 0.3f, 0.85f, 0.5f, 0.55f).Where(s => s.stands && s.at.y > l.before.y + 0.5f).OrderBy(s => (s.at - past).sqrMagnitude).ToList();
        if (tops.Count == 0)
        {
            l.stopped = $"no floor to stand on at its head ({w.feet.Stopped(past)})";
            return;
        }
        l.past = tops[0].at;
        var line = l.Line;
        for (float t = 0.2f; t < line.Length; t += 0.15f)
        {
            var body = line.FeetAt(t);
            if (body.y < l.before.y + 0.35f) continue;
            (float y, int source)? over = null;
            bool free = false;
            foreach (var aside in new[] { Vector3.zero, line.faces * -0.12f, line.Side * 0.1f, line.Side * -0.1f })
            {
                over = w.feet.Over(body + aside, 0.5f, 1.55f);
                free |= over == null;
            }
            if (free) continue;
            l.stopped = FormattableString.Invariant($"something stands in it {over.Value.y - body.y:0.0} m over the feet, {body.y - l.before.y:0.0} m up");
            return;
        }
        l.stopped = Climbs(line);
    }

    public static void Shelf(TownLadder l, Vector3 shelf, TownFeet feet)
    {
        l.head = shelf;
        float room = feet.Near(l.head + l.faces * 0.6f, 1.2f, 0.35f, 0.6f).Count(s => s.clear > CrawlHigh) * TownFeet.Cell * TownFeet.Cell;
        if (room < CrawlLeast)
        {
            l.stopped = FormattableString.Invariant($"no room to lie on its shelf: {room:0.0} m2");
            return;
        }
        l.past = l.head;
        var line = l.Line;
        float top = line.Length;
        for (float t = 0.1f; t < line.Length; t += 0.05f)
        {
            var body = line.FeetAt(t);
            if (body.y < l.before.y + 0.35f || feet.Over(body, 0.5f, HeadClear) == null) continue;
            top = t - 0.05f;
            break;
        }
        float looks = line.FeetAt(top).y + Eyes - l.head.y;
        if (looks < LooksOver)
        {
            l.stopped = FormattableString.Invariant($"the eyes come {looks:0.00} m over its shelf, no higher");
            return;
        }
        l.past = l.head = line.On(top);
        l.stopped = Climbs(l.Line);
    }

    static string LooksIn(ClimbLine line)
    {
        foreach (int full in new[] { 0, 1 })
        {
            var walk = Taken(line, line.before, line.faces, full, LadderWalk.Left.AtHead);
            if (walk == null) return "going up: it is not taken by walking into it";
            for (int i = 0; i < 6000 && walk.At < line.Length; i++)
                if (walk.Climbs(1f, 0f, full, false, Dt) is var how && how != LadderWalk.Left.No) return $"going up: left {how}";
            for (int i = 0; i < 60; i++)
                if (walk.Climbs(1f, 0f, full, false, Dt) != LadderWalk.Left.No || walk.At < line.Length) return "nobody stays at its head";
            if (Leaves(walk, -1f, 0f, full, LadderWalk.Left.AtFoot) is { } down) return "going down: " + down;
        }
        return Taken(line, line.before, line.faces, 2, LadderWalk.Left.AtHead) == null ? null : "climbed with both hands full";
    }

    public static string Climbs(ClimbLine line)
    {
        if (line.EndsOnItsRungs) return LooksIn(line);
        foreach (int full in new[] { 0, 1 })
        {
            if (Goes(line, line.before, line.faces, 1f, 0f, full, LadderWalk.Left.AtHead) is { } up) return "going up: " + up;
            if (Goes(line, line.past, -line.faces, 1f, 40f, full, LadderWalk.Left.AtFoot) is { } down) return "going down: " + down;
        }
        return Goes(line, line.before, line.faces, 1f, 0f, 2, LadderWalk.Left.AtHead) == null ? "climbed with both hands full" : null;
    }

    static string Goes(ClimbLine line, Vector3 from, Vector3 way, float forward, float pitch, int full, LadderWalk.Left to)
    {
        var walk = Taken(line, from, way, full, to);
        return walk == null ? "it is not taken by walking into it" : Leaves(walk, forward, pitch, full, to);
    }

    static LadderWalk Taken(ClimbLine line, Vector3 from, Vector3 way, int full, LadderWalk.Left to)
    {
        var walk = new LadderWalk();
        var near = new[] { line };
        var feet = from;
        float walks = new LadderPace().up * 1.5f * Dt;
        for (int i = 0; i < 200 && !walk.Climbing; i++)
        {
            var goal = to == LadderWalk.Left.AtHead ? line.FeetAt(line.LevelWith(feet)) : line.head;
            var step = new Vector3(goal.x - feet.x, 0f, goal.z - feet.z);
            step = step.magnitude < 0.05f || i > 60 ? way : Vector3.Lerp(step.normalized, way, 0.5f).normalized;
            if (walk.Takes(near, feet, step * walks, full, Dt)) break;
            feet += step * walks;
        }
        return walk.Climbing ? walk : null;
    }

    static string Leaves(LadderWalk walk, float forward, float pitch, int full, LadderWalk.Left to)
    {
        for (int i = 0; i < 6000; i++)
        {
            var how = walk.Climbs(forward, pitch, full, false, Dt);
            if (how == LadderWalk.Left.No) continue;
            return how == to ? null : $"left {how}";
        }
        return "never left";
    }

    static void Door(TownDoor d, TownFeet feet)
    {
        float most = Mathf.Abs(d.turns);
        for (float a = Shut; a < most - OpenBy; a += 4f)
            foreach (float along in new[] { 0.55f, 0.9f })
                foreach (float up in new[] { 0.5f, 1f, 1.5f })
                {
                    var p = d.hinge + d.Along(a / most) * (d.wide * along) + Vector3.up * up;
                    if (feet.Over(p, -0.03f, 0.03f) == null) continue;
                    float to = Mathf.Max(0f, a - Keeps);
                    d.turns = Mathf.Sign(d.turns) * to;
                    if (to < TownDoor.LeastOpens) d.stopped = FormattableString.Invariant($"opens {to:0} degrees only: something of the town stands in its way {up:0.0} m up");
                    return;
                }
    }

    static void Seat(TownSeat s, TownWalkedKept w)
    {
        if (!w.feet.Near(s.at, s.Lying ? 1.7f : 1.1f, 1.3f, 0.7f).Any(w.Mine))
        {
            s.stopped = "nobody can come to it";
            return;
        }
        if (w.feet.Over(s.at, s.Lying ? 0.35f : 0.2f, s.Lying ? 0.5f : 0.75f) is { } over)
        {
            s.stopped = FormattableString.Invariant($"something hangs {over.y - s.at.y:0.0} m over it");
            return;
        }
        if (s.Lying || s.pose == RestPose.Floor) return;
        float faces = s.facing;
        foreach (float turn in new[] { 0f, 20f, -20f, 45f, -45f, 90f, -90f, 180f })
        {
            var knees = s.at + Quaternion.Euler(0f, faces + turn, 0f) * Vector3.forward * TownSeat.Knees;
            if (w.feet.Over(knees, -0.25f, 0.12f) != null) continue;
            s.facing = Mathf.Repeat(faces + turn, 360f);
            return;
        }
        s.stopped = "no room for the knees";
    }
}
