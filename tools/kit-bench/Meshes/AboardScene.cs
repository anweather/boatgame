// The village's people carried in the ship (PeopleCarried, AboardAlive), laid about her in the bench's ship scene (ShipScene, a key with the word aboard and a moment: boarding, deck, evening, night, under, fresh, landing, camp) as the game has them: the crossing told from its first raised hand to the second asked for, then everybody's body at each frame. Boarding has her at her pier with a strand behind it, landing lies her off a beach to starboard; in fresh she rolls and everything of hers with her. Stand-ins: the strand, the beach, the line to the shore.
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

    public string Said { get; }

    public static string Moment(List<string> words) => words.Contains("aboard") ? words.Find(w => w is "boarding" or "deck" or "evening" or "night" or "under" or "fresh" or "landing" or "camp") ?? "deck" : null;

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

    float High(Vector2 p) => moment == "boarding" ? p.y < Strand ? Water + 0.9f + 0.05f * (Strand - p.y) + 0.06f * Mathf.Sin(p.x * 0.5f) : -20f : moment is "landing" or "camp" ? Water + (p.x < Shore ? 2.5f * (p.x - Shore) / 26f : 0.075f * (p.x - Shore) + 0.05f * Mathf.Sin(p.y * 0.4f)) : -20f;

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
        if (moment == "camp") Camp();
        last = Begins + seconds[0];
        Tell(Begins + seconds[seconds.Length - 1] + 1f);
        int f = 0;
        laid.Lay(alive.life, 0f, seconds, Rides(eye), _ => false, (p, t) => At(p.index, Begins + t), (p, t) => alive.Voice(p.index, Told(Begins + t), Begins + t, Hour(Begins + t), 0, 1));
        foreach (float t in seconds)
        {
            for (int i = 0; i < CarryPlan.People; i++)
                if (alive.Lies(i, Told(Begins + t), Ship(Begins + t), ground, Begins + t, out var thing, out var at, out var turn)) laid.Lies(f, thing, at, turn);
            if (alive.SailSpread(Told(Begins + t), Ship(Begins + t), Begins + t, out var spread, out var lies)) laid.Lies(f, PersonThing.SailSpread, spread, lies);
            f++;
        }
        var c = Told(last);
        Said = string.Format(CultureInfo.InvariantCulture, "\naboard: {0} at {1:0.0} s, {2:0.00} o'clock: {3} ashore, {4} on their way, {5} aboard, {6} landing, {7} landed; the fire with {8}", moment, seconds[0], Hour(last), c.Count(CarriedAt.Ashore), c.Count(CarriedAt.Boarding), c.Count(CarriedAt.Aboard), c.Count(CarriedAt.Landing), c.Count(CarriedAt.Landed), c.fire);
    }

    void Camp()
    {
        string folder = System.IO.Path.Combine(FolkLaid.Root, "..", "..", "StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        var plan = new NewHomeLaid(isle, isle.Height).Plan;
        var fire = new Vector2(Shore + 44f, -14f);
        ground.fire = On(fire.x, fire.y);
        ground.upTheBeach = AshoreWay.UpTheBeach(new LandedBy { there = true, shore = new Vector2(Shore, -2f), inland = new Vector2(1f, 0f) }, fire, High);
        ground.roundTheFire = NewHomeAlive.RoundTheCampFire(plan, fire - plan.camp.fire);
        foreach (var post in ground.roundTheFire) post.at = On(post.at.x, post.at.z);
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
        c.AllOf(moment == "boarding" ? CarriedAt.Ashore : moment == "camp" ? CarriedAt.Landed : CarriedAt.Aboard, Begins - 600.0);
        c.BeginsAgain();
        c.sailedOn = 19;
        c.now = c.was = moment switch { "night" => DeckHours.Night, "under" => DeckHours.Below, _ => DeckHours.Day };
        c.gathered = Begins - 2000.0;
        c.lively = moment == "fresh";
        if (moment == "deck") (c.sight, c.sightAt) = (new Vector2(60000f, 21000f), Begins + 2.0);
        c.fire = moment is "landing" or "camp" ? CarryPlan.BringsTheFire : c.fire;
        var sway = new DeckSway();
        for (double t = Begins - Warm - 6.0; t <= to; t += Tick)
        {
            var s = new CarrySeen { world = t, hour = Hour(t), day = 20, gangway = moment == "boarding" ? -1 : 0, heavy = moment == "under", lively = moment == "fresh", raisedTo = new List<int>() };
            s.toTheGangway = i => alive.GangwayMetres(i, ground);
            s.toTheirPlace = i => alive.DeckMetres(i, -1, c.now);
            s.toTheSide = i => alive.DeckMetres(i, 1, c.now);
            s.toTheShore = i => alive.ShoreSeconds(i, c, Ship(t), ground);
            if (moment == "camp") (s.upToTheFire, s.roundTheFire) = (i => AboardAlive.UpToTheFireMetres(i, ground), i => AboardAlive.RoundTheFireMetres(i, ground));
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
            if (moment is not ("night" or "under" or "evening")) c.Step(s);
            if (!PeopleCarried.TryRead(c.Text(), out var kept)) throw new Exception("not read back: " + c.Text());
            told[t] = kept;
            sway.Step(Ship(t).turn, Tick);
            swayed[t] = sway.Kept();
        }
    }

    public void Ground(Func<string, Color, Scene.Plain> skin)
    {
        if (moment is not ("boarding" or "landing" or "camp")) return;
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
        if (moment == "camp") return;
        var rope = skin("rope", new Color(0.55f, 0.46f, 0.32f));
        Vector3 from = AboardAlive.Outside(1) + new Vector3(-0.25f, 0.7f, 0.12f), to_ = On(Shore + 2.5f, -2f) + Vector3.up * 0.9f;
        for (int k = 0; k < 40; k++)
        {
            Vector3 P(float u) => Vector3.Lerp(from, to_, u) + Vector3.down * (1.7f * Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.55f)));
            Vector3 a = P(k / 40f), b = P((k + 1) / 40f), up = Vector3.up * 0.022f, side = Vector3.forward * 0.022f;
            rope.Face(a - side, b - side, b + side, Vector3.up, Vector3.up, Vector3.up);
            rope.Face(a - side, b + side, a + side, Vector3.up, Vector3.up, Vector3.up);
            rope.Face(a - up, b - up, b + up, Vector3.forward, Vector3.forward, Vector3.forward);
            rope.Face(a - up, b + up, a + up, Vector3.forward, Vector3.forward, Vector3.forward);
        }
    }
}
