using System;
using UnityEngine;

// A scripted crew on a passage (brief 535): it knows some of the signs, reads each with its own error, has one pair of hands or two, reckons where it is from what it believes, and steers by that. What it does not know it passes by without a thought.
[Flags]
public enum Knows
{
    Nothing = 0, LowSun = 1, Board = 2, Star = 4, Swell = 8, Mark = 16, Foam = 32, Log = 64, Cord = 128, Cloud = 256, Green = 512, Birds = 1024, Smoke = 2048, Lee = 4096, Wind = 8192, Search = 16384,
}

public struct Told
{
    public bool arrived;
    public float off, lost, seconds, last;
}

public static class Sailor
{
    const float Dt = 15f, Block = 400f, Always = 0.8f, Now = 0.6f, Chores = 330f, Notes = 0.45f;
    public const float Patience = 1.6f;

    static float U(WayPassage p, int salt, int n) => Seeded.Unit(p.seed, p.number * 131 + salt, n, 5351);

    static float Normal(WayPassage p, int salt, int n) => Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(1e-6f, U(p, salt, n)))) * Mathf.Cos(2f * Mathf.PI * U(p, salt + 60, n));

    static float Wandering(WayPassage p, int salt, float seconds)
    {
        int n = Mathf.FloorToInt(seconds / Block);
        return Always * Normal(p, salt, 9000) + Now * Mathf.Lerp(Normal(p, salt, n), Normal(p, salt, n + 1), seconds / Block - n);
    }

    static float SwellAt(WayPassage p, float seconds) => WayPassage.Bearing(Swells.Far(p.seed, 9000.0 * p.number + seconds).toward);

    public static Told Sail(WayPassage p, Knows knows, bool two, PassageSigns.Settings by, float setOff = -1f)
    {
        bool K(Knows k) => (knows & k) != 0;
        var raft = WayRaft.Begin(p);
        var helm = WayRaft.Settings.Usual;
        bool lore = (knows & ~Knows.Search) != 0;
        float pointed = (setOff >= 0f ? setOff : K(Knows.Board) || K(Knows.Mark) ? 3f : lore ? 5f : 10f) * Normal(p, 1, 0);
        float told = p.length * (1f + 0.1f * Normal(p, 2, 0)), guessed = 1f + 0.12f * Normal(p, 3, 0);
        Vector2 aim = p.home + WayPassage.Way(p.bearing + pointed) * told, believed = p.start;
        raft.heading = Mathf.Repeat(p.bearing + pointed, 360f);
        float swellKnown = SwellAt(p, 0f), windKnown = WayPassage.Bearing(p.Wind(p.start, 0f)), sightedWay = 0f, sightedUntil = -1f, limit = p.length / BoatPace.Raft * Patience, homeLatitude = Warmth.Latitude(p.home.y);
        float nextMinds = 0f, waits = float.NaN, meant = raft.heading, before = raft.heading, busyUntil = 0f, nextBoard = 0f, nextLook = 200f, nextLog = 300f, nextCord = 0f, quick = guessed;
        int leg = 0;
        float legLeft = 0f, legWay = 0f;
        bool inStream = p.currents.StreamShare(p.start) > 0.5f && K(Knows.Foam), searching = false, wasFoam = false, turnedBack = false;
        while (raft.seconds < limit)
        {
            float t = raft.seconds;
            var s = PassageSigns.At(p, raft.at, t, by);
            bool looks = two, busy = false;
            if (!two && t >= nextLook) { nextLook = t + 380f; busyUntil = t + 30f; looks = true; }
            bool Sees(float how, Vector2 way) => how > 0.3f && (looks || Mathf.Abs(Mathf.DeltaAngle(raft.heading, WayPassage.Bearing(way))) < 65f);
            if (Sees(s.land, s.isleWay)) return new Told { arrived = true, seconds = t, off = 0f, lost = Mathf.Max(0f, t - p.length / BoatPace.Raft) };

            bool Notices(int what) => U(p, 40 + what, (int)(t / 1500f)) < (two ? 1f - (1f - Notes) * (1f - Notes) : Notes);
            float off = float.NaN, angle = (K(Knows.Mark) ? 3f : 14f) * Wandering(p, 30, t);
            if (K(Knows.Swell) && s.swellHeight > 0.35f) off = Mathf.DeltaAngle(swellKnown, SwellAt(p, t)) + angle + 9f * Wandering(p, 10, t);
            else if (K(Knows.Wind)) off = Mathf.DeltaAngle(windKnown, WayPassage.Bearing(s.wind)) + 16f * Wandering(p, 11, t);
            float sure = float.NaN;
            if (K(Knows.LowSun) && Notices(0) && s.sun > 0.3f && s.sunWay.y > 0.01f && s.sunWay.y < 0.34f) sure = angle + 6f * Wandering(p, 12, t);
            if (K(Knows.Star) && Notices(1) && s.star > 0.35f) sure = angle + 3f * Wandering(p, 13, t);
            if (K(Knows.Board) && Notices(2) && s.sun > 0.3f && WayTools.BoardSure(s.sunWay) > 0.35f && float.IsNaN(sure) && (two || t >= nextBoard))
            {
                nextBoard = t + 420f;
                if (!two) busyUntil = Mathf.Max(busyUntil, t + 45f);
                sure = Mathf.DeltaAngle(0f, WayTools.BoardSettles(s.sunWay, homeLatitude)) + 4.5f / WayTools.BoardSure(s.sunWay) * Wandering(p, 14, t);
            }
            if (!float.IsNaN(sure))
            {
                off = sure;
                swellKnown = SwellAt(p, t) - sure;
                windKnown = WayPassage.Bearing(s.wind) - sure;
            }

            if (K(Knows.Log) && t >= nextLog && (two || t >= busyUntil))
            {
                nextLog = t + 700f;
                if (!two) busyUntil = t + 30f;
                quick = Dropped.SpeedOf(Dropped.LogKnots(WayRaft.Speed(p, t), Dropped.ShellSeconds)) / BoatPace.Raft;
            }
            if (K(Knows.Cord) && s.star > 0.35f && t >= nextCord && (two || t >= busyUntil))
            {
                nextCord = t + 300f;
                if (!two) busyUntil = t + 40f;
                float read = Dropped.KnotHeight(Dropped.Knot(s.starHeight + 0.3f * Normal(p, 15, (int)(t / 300f))));
                float reads = RowOf(read);
                believed.y = Mathf.Lerp(believed.y, reads, reads > believed.y - 1500f && reads < believed.y + 1500f ? 0.5f : 0.85f);
            }
            bool foam = K(Knows.Foam) && Notices(3) && s.foam > 0.3f && (looks || two || s.foamAway < 60f);
            if (foam && !wasFoam) inStream = !inStream;
            wasFoam = foam || wasFoam && s.foamAway < 400f;
            if (K(Knows.Foam) && wasFoam && s.foamAway > 300f) { wasFoam = false; inStream = s.stream > 0.5f; }

            void Follow(float way, float seconds) { sightedWay = way; sightedUntil = t + seconds; }
            if (K(Knows.Lee) && Notices(4) && s.lee < 0.6f && (raft.at - p.home).magnitude > 6500f) Follow(WayPassage.Bearing(-s.swellToward) + 15f * Wandering(p, 16, t), 700f);
            if (K(Knows.Birds) && s.birds > 0.3f && Notices(5)) Follow(WayPassage.Bearing(s.isleWay) + 11f * Wandering(p, 18, t), 1500f);
            if (K(Knows.Smoke) && Notices(6) && Sees(s.smoke, s.isleWay)) Follow(WayPassage.Bearing(s.isleWay) + 5f * Wandering(p, 19, t), 1600f);
            if (K(Knows.Green) && Notices(7) && Sees(s.green, s.isleWay)) Follow(WayPassage.Bearing(s.isleWay) + 6f * Wandering(p, 20, t), 1800f);
            if (K(Knows.Cloud) && Notices(8) && Sees(s.cloud, s.isleWay)) Follow(WayPassage.Bearing(s.isleWay) + 6f * Wandering(p, 21, t), 2200f);

            var left = aim - believed;
            Vector2 stream = inStream ? WayRaftStream(p, believed, s) : Vector2.zero;
            float pace = BoatPace.Raft * quick;
            if (t < sightedUntil) { meant = sightedWay; searching = false; leg = 0; legLeft = 0f; }
            else if (!searching && Vector2.Dot(left, aim - p.start) > 0f && left.magnitude > 500f) meant = K(Knows.Log) || K(Knows.Cord) || K(Knows.Foam) ? Crabbed(left, stream, pace) : p.bearing + pointed;
            else if (K(Knows.Search))
            {
                searching = true;
                if (legLeft <= 0f)
                {
                    legWay = leg == 0 ? p.bearing + pointed + 90f : legWay + 90f;
                    legLeft = 2600f * (1 + leg / 2);
                    leg++;
                }
                legLeft -= pace * Dt;
                meant = Crabbed(WayPassage.Way(legWay) * 1000f, stream, pace);
            }
            else if (!turnedBack && Vector2.Dot(-left, (aim - p.start).normalized) > 0.3f * p.length) { turnedBack = true; pointed += 180f; meant = p.bearing + pointed; }
            else meant = p.bearing + pointed;

            busy = !two && t < busyUntil;
            if (!float.IsNaN(sure)) waits = meant + sure - raft.heading;
            else if (!float.IsNaN(off)) waits = meant + off - raft.heading;
            else waits = float.IsNaN(waits) ? meant - before : waits + meant - before;
            if (!busy && (two || t >= nextMinds))
            {
                nextMinds = t + Chores;
                raft.heading += Mathf.Clamp(Mathf.DeltaAngle(0f, waits), -60f, 60f);
                waits = float.NaN;
            }
            before = meant;
            believed += (WayPassage.Way(meant) * pace + stream) * Dt;
            raft = WayRaft.Step(raft, new WayRaft.Hands { busy = busy }, p, helm, Dt);
        }
        return new Told { off = p.ToShore(raft.at), lost = limit - p.length / BoatPace.Raft, seconds = limit };
    }

    static Vector2 WayRaftStream(WayPassage p, Vector2 believed, PassageSigns.Seen s) => (s.flow.sqrMagnitude > 0.01f ? s.flow.normalized : Vector2.zero) * SeaCurrents.StreamSpeed * 0.9f;

    static float Crabbed(Vector2 to, Vector2 stream, float pace)
    {
        var way = to.normalized;
        float aside = stream.x * way.y - stream.y * way.x, lean = Mathf.Asin(Mathf.Clamp(-aside / Mathf.Max(pace, 0.5f), -0.8f, 0.8f)) * Mathf.Rad2Deg;
        return WayPassage.Bearing(way) + lean;
    }

    static float RowOf(float latitude)
    {
        float low = World.South, high = World.North;
        for (int k = 0; k < 24; k++)
        {
            float mid = 0.5f * (low + high);
            if (Warmth.Latitude(mid) > latitude) high = mid;
            else low = mid;
        }
        return 0.5f * (low + high);
    }
}
