// The village's people carried in the ship (PeopleCarried, AboardAlive), laid about her in the bench's ship scene (ShipScene, a key with the word aboard and a moment: boarding, deck, evening, night, under, fresh, landing) as the game has them: the crossing told from its first raised hand to the second asked for, then everybody's body at each frame. Boarding has her at her pier with a strand behind it, landing lies her off a beach to starboard; in fresh she rolls and everything of hers with her. The line to the shore is the game's (ShoreLine). Stand-ins: the strand, the beach.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class AboardScene
{
    const double Begins = 24000.0;
    const float Tick = 0.1f, Warm = 3f, Water = ShipPlan.Waterline, PierUp = Water + 2f, Strand = -27f, Shore = 36f;

    public readonly FolkLaid laid = new();
    readonly string moment;
    readonly float hour;
    readonly AboardAlive alive = new(FolkLaid.Rows, FolkLaid.Frames, null, 5);
    readonly CarryGround ground = new() { sea = Water, gangwaySide = -1 };
    readonly SortedList<double, PeopleCarried> told = new();
    readonly SortedList<double, DeckSway> swayed = new();
    readonly double last;

    public readonly List<(Vector3 at, float much, int frame)> embers = new();

    const float Main = ShipPlan.MainDeck;
    static readonly Vector3[] friends = { new(-1.5f, Main, 3f), new(-1.52f, Main, 2.16f) };
    static readonly float[] faces = { 88f, 52f };
    readonly double[] takes = { double.PositiveInfinity, double.PositiveInfinity }, lets = { double.PositiveInfinity, double.PositiveInfinity };

    LiveNow Friend(int k, double t)
    {
        var c = Told(t);
        PersonAct Of(string name) => VillageLife.ActFor(name, Posture.KneesUp);
        var n = new LiveNow { seen = true, share = 1f, at = friends[k], turn = faces[k], seat = PersonActing.SeatHigh, actTime = (float)(t - Begins) + 3f * k, act = Of("arms round the knees") };
        void To(string name, double from)
        {
            if (t < from) return;
            (n.was, n.wasTime, n.wasSeat, n.share) = (n.act, n.actTime, n.seat, Mathf.Clamp01((float)(t - from) / 0.6f));
            n.act = Of(name);
        }
        double took = takes[k], let = lets[k];
        if (t < let + 0.5)
        {
            To("reaching to the left", took - 1.5);
            To("holding the fire", took);
            if (c.pot.crew == k + 1 && c.pot.embers.held > 0f) To("breathing on the fire", t - c.pot.embers.held);
            if (c.pot.crew == k + 1 && c.pot.embers.held == 0f && c.pot.embers.sinceBreath < 0.7f)
            {
                n.act = Of("breathing on the fire");
                To("holding the fire", t - c.pot.embers.sinceBreath);
            }
            To("handing on the fire to the right", let - 1.2);
        }
        else To("arms round the knees", let + 0.5);
        if (c.pot.Where(c) is { } at) n.looks = at + Vector3.up * AboardAlive.PotOver;
        return n;
    }

    Vector3 PotAt(double t)
    {
        var c = Told(t);
        var held = c.pot.WithTheCrew ? friends[c.pot.crew - 1] : CarryPlan.SeatOf(c.fire, c.now).at;
        float turn = c.pot.WithTheCrew ? faces[c.pot.crew - 1] : CarryPlan.SeatOf(c.fire, c.now).turn;
        return held + Quaternion.Euler(0f, turn, 0f) * new Vector3(0f, c.pot.embers.held > 0f ? 0.62f : 0.5f, 0.42f);
    }

    static PotHand Arms(int k, bool both, bool close) => new() { id = k + 1, at = friends[k], aboard = true, both = both, close = close };

    public string Said { get; }

    public static string Moment(List<string> words) => words.Contains("aboard") ? words.Find(w => w is "boarding" or "deck" or "evening" or "night" or "under" or "fresh" or "landing" or "pot") ?? "deck" : null;

    ShipNow Ship(double world)
    {
        float t = (float)(world - Begins);
        return new ShipNow { there = true, turn = moment is "fresh" ? Quaternion.Euler(2.6f * Mathf.Sin(t * 1.05f), 0f, 6.5f + 7f * Mathf.Sin(t * 1.25f)) : Quaternion.identity };
    }

    public Vector3 Rides(Vector3 p) => Ship(last).turn * p;

    public void Heel(KitMesh m)
    {
        if (moment != "fresh") return;
        var turn = Ship(last).turn;
        foreach (var k in m.skins)
        {
            for (int i = 0; i < k.vertices.Count; i++) k.vertices[i] = turn * k.vertices[i];
            for (int i = 0; i < k.normals.Count; i++) k.normals[i] = turn * k.normals[i];
        }
    }

    float High(Vector2 p) => moment == "boarding" ? p.y < Strand ? Water + 0.9f + 0.05f * (Strand - p.y) + 0.06f * Mathf.Sin(p.x * 0.5f) : -20f : moment == "landing" ? Water + (p.x < Shore ? 2.5f * (p.x - Shore) / 26f : 0.075f * (p.x - Shore) + 0.05f * Mathf.Sin(p.y * 0.4f)) : -20f;

    Vector3 On(float x, float z) => new(x, High(new Vector2(x, z)), z);

    public AboardScene(string moment, float hour, float[] seconds, Vector3 eye)
    {
        (this.moment, this.hour) = (moment, hour);
        ground.height = High;
        ground.beach = new Vector3[CarryPlan.People];
        ground.landed = new Vector3[CarryPlan.People];
        ground.beachTurn = new float[CarryPlan.People];
        ground.landedTurn = new float[CarryPlan.People];
        for (int i = 0; i < CarryPlan.People; i++)
        {
            int h = CarryPlan.HouseholdOf(i), k = Array.IndexOf(CarryPlan.Households[h], i);
            float row = h % 2, x = -13.5f + 3.1f * h + 0.85f * (k % 3) - 0.4f * row, z = Strand - 4.6f - 3.2f * row - 0.95f * (k / 3) - 0.2f * (k % 2);
            ground.beach[i] = On(x, z);
            ground.beachTurn[i] = 12f + 30f * Mathf.Sin(i * 2.1f);
            ground.landed[i] = On(Shore + 5.5f + 3f * row + 0.9f * (k / 3), -9f + 3.1f * h + 0.9f * (k % 3));
            ground.landedTurn[i] = 90f + 40f * Mathf.Sin(i * 1.7f);
        }
        ground.landed[CarryPlan.OldOne] = On(ground.landed[CarryPlan.GivesTheArm].x + 0.1f, ground.landed[CarryPlan.GivesTheArm].z - 0.62f);
        ground.toTheGangway = new[] { On(-5.35f, Strand - 1f), new Vector3(-5.35f, PierUp, Strand + 1.2f), new Vector3(-5.35f, PierUp, 1.6f), new Vector3(-4.5f, PierUp + 0.05f, ShipPlan.GangwayPort) };
        last = Begins + seconds[0];
        Tell(Begins + seconds[seconds.Length - 1] + 1f);
        int f = 0;
        laid.Lay(alive.life, 0f, seconds, Rides(eye), _ => false, (p, t) => At(p.index, Begins + t), (p, t) => alive.Voice(p.index, Told(Begins + t), Begins + t, Hour(Begins + t), 0, 1));
        foreach (float t in seconds)
        {
            for (int i = 0; i < CarryPlan.People; i++)
                if (alive.Lies(i, Told(Begins + t), Ship(Begins + t), ground, Begins + t, out var thing, out var at, out var turn)) laid.Lies(f, thing, at, turn);
            if (alive.SailSpread(Told(Begins + t), Ship(Begins + t), Begins + t, out var spread, out var lies)) laid.Lies(f, PersonThing.SailSpread, spread, lies);
            if (moment == "pot") embers.Add((PotAt(Begins + t) + Vector3.up * 0.1f, 0.12f + 1.1f * EmberPot.Glow(Told(Begins + t).pot.embers), f));
            f++;
        }
        if (moment == "pot")
        {
            var rows = HomeCast.Rows(FolkLaid.Rows);
            var two = new VillageLife(5, new List<LivePerson> { new() { index = 0, name = "a friend", row = rows[HomeCast.Zenogok], frame = FolkLaid.Frames[rows[HomeCast.Zenogok].model] }, new() { index = 1, name = "another", row = rows[HomeCast.Niloth], frame = FolkLaid.Frames[rows[HomeCast.Niloth].model] } });
            laid.Lay(two, 0f, seconds, Rides(eye), _ => false, (p, t) => Friend(p.index, Begins + t), (p, t) => null);
        }
        var c = Told(last);
        Said = string.Format(CultureInfo.InvariantCulture, "\naboard: {0} at {1:0.0} s, {2:0.00} o'clock: {3} ashore, {4} on their way, {5} aboard, {6} landing, {7} landed; the fire with {8}", moment, seconds[0], Hour(last), c.Count(CarriedAt.Ashore), c.Count(CarriedAt.Boarding), c.Count(CarriedAt.Aboard), c.Count(CarriedAt.Landing), c.Count(CarriedAt.Landed), c.fire);
    }

    float Hour(double world) => hour + (float)(world - Begins) / 50f;

    static T Before<T>(SortedList<double, T> all, double t)
    {
        int lo = 0, hi = all.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (all.Keys[mid] <= t + 1e-6) lo = mid;
            else hi = mid - 1;
        }
        return all.Values[lo];
    }

    PeopleCarried Told(double t) => Before(told, t);

    LiveNow At(int who, double t)
    {
        alive.sway = Before(swayed, t);
        return alive.Now(who, Told(t), Ship(t), ground, t, Hour(t), 0, 1);
    }

    void Tell(double to)
    {
        var c = new PeopleCarried();
        c.AllOf(moment == "boarding" ? CarriedAt.Ashore : CarriedAt.Aboard, Begins - 600.0);
        c.BeginsAgain();
        c.sailedOn = 19;
        c.now = c.was = moment switch { "night" => DeckHours.Night, "under" => DeckHours.Below, _ => DeckHours.Day };
        c.gathered = Begins - 2000.0;
        c.lively = moment == "fresh";
        if (moment == "deck") (c.sight, c.sightAt) = (new Vector2(60000f, 21000f), Begins + 2.0);
        if (moment == "pot")
        {
            c.pot = new PotAboard { embers = new PotEmbers { life = 0.42f, sinceBreath = 100f } };
            c.PotTo(CarryPlan.BringsTheFire, Begins - 600.0);
        }
        c.fire = moment == "landing" ? CarryPlan.BringsTheFire : c.fire;
        var sway = new DeckSway();
        for (double t = Begins - Warm - 6.0; t <= to; t += Tick)
        {
            var s = new CarrySeen { world = t, hour = Hour(t), day = 20, gangway = moment == "boarding" ? -1 : 0, heavy = moment == "under", lively = moment == "fresh", raisedTo = new List<int>() };
            s.toTheGangway = i => alive.GangwayMetres(i, ground);
            s.toTheirPlace = i => alive.DeckMetres(i, -1, c.now);
            s.toTheSide = i => alive.DeckMetres(i, 1, c.now);
            s.toTheShore = i => alive.ShoreSeconds(i, c, Ship(t), ground);
            float into = (float)(t - Begins);
            void Hand(float at, int who)
            {
                if (into >= at && into < at + 0.3f) s.raisedTo.Add(who);
            }
            if (moment == "boarding")
            {
                Hand(0f, HomeCast.Nel);
                Hand(6f, HomeCast.Sano);
                Hand(40f, HomeCast.Neth);
                Hand(55f, HomeCast.Rar);
            }
            if (moment == "landing")
            {
                s.land = new LandedBy { there = true, side = 1, shore = new Vector2(Shore, -2f), inland = new Vector2(1f, 0f) };
                Hand(0f, HomeCast.Nel);
                Hand(12f, HomeCast.Sano);
                Hand(40f, HomeCast.Zenogok);
            }
            if (moment == "pot")
            {
                s.pot = new PotSeen { world = t, seconds = Tick, hour = Hour(t) };
                if (into > 3f) s.pot.crew.Add(Arms(0, into < 12.4f, into is > 6f and < 9.4f));
                if (into > 11f) s.pot.crew.Add(Arms(1, true, into > 15f));
            }
            if (moment is not ("night" or "under" or "evening")) c.Step(s);
            if (!PeopleCarried.TryRead(c.Text(), out var kept)) throw new Exception("not read back: " + c.Text());
            if (c.pot != null)
            {
                kept.pot.embers = c.pot.embers;
                for (int k = 0; k < 2; k++)
                {
                    if (c.pot.crew == k + 1 && double.IsInfinity(takes[k])) takes[k] = t;
                    if (c.pot.crew != k + 1 && takes[k] < t && double.IsInfinity(lets[k])) lets[k] = t;
                }
            }
            told[t] = kept;
            sway.Step(Ship(t).turn, Tick);
            swayed[t] = sway.Kept();
        }
    }

    public void Ground(Func<string, Color, Scene.Plain> skin)
    {
        if (moment is not ("boarding" or "landing")) return;
        bool strand = moment == "boarding";
        float x0 = strand ? -60f : Shore - 14f, x1 = strand ? 50f : Shore + 60f, z0 = strand ? Strand - 46f : -60f, z1 = strand ? Strand + 0.01f : 60f;
        const float step = 0.8f;
        for (float x = x0; x < x1; x += step)
            for (float z = z0; z < z1; z += step)
            {
                float u = 0.5f + 0.5f * KitNoise.Hash(Mathf.RoundToInt(x * 5f), Mathf.RoundToInt(z * 5f), 31), wet = High(new Vector2(x, z)) < Water + 0.25f ? 1f : 0f;
                float tone = Mathf.Round((0.92f + 0.08f * u + 0.08f * KitNoise.Noise(x * 0.3f, z * 0.3f, 3)) * 20f) / 20f * (wet > 0f ? 0.72f : 1f);
                var s = skin($"strand {tone:0.00}", new Color(0.74f * tone, 0.65f * tone, 0.48f * tone));
                float zb = Mathf.Min(z + step, z1);
                Vector3 a = On(x, z), b = On(x + step, z), e = On(x + step, zb), f = On(x, zb), n = Vector3.Cross(f - a, b - a).normalized;
                if (n.y < 0f) n = -n;
                s.Face(a, b, e, n, n, n);
                s.Face(a, e, f, n, n, n);
            }
        if (strand)
        {
            var edge = skin("strand edge", new Color(0.5f, 0.44f, 0.33f));
            for (float x = x0; x < x1; x += 2f)
            {
                Vector3 a = On(x, Strand - 0.01f), b = On(x + 2f, Strand - 0.01f), low = Vector3.up * (Water - 0.4f), ca = new(a.x, low.y, a.z + 4.5f), cb = new(b.x, low.y, b.z + 4.5f), n = new Vector3(0f, 0.95f, 0.3f);
                edge.Face(a, b, cb, n, n, n);
                edge.Face(a, cb, ca, n, n, n);
            }
            return;
        }
        var rope = skin("rope", new Color(0.55f, 0.46f, 0.32f));
        var (vertices, normals, triangles) = (new List<Vector3>(), new List<Vector3>(), new List<int>());
        ShoreLine.Tube(ShoreLine.Points(Ship(last).World(ShoreLine.AtTheBow), new Vector2(Shore, -2f), new Vector2(1f, 0f), Water, High), 6, vertices, normals, triangles);
        rope.Laid(vertices, normals, triangles);
    }
}
