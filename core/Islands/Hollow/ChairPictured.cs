// The chair in the hollow's Light at its moments, for the dark bench (tools/dark-bench/hollow.mjs --chair): the game's own rules (ChairKeeping, ChairCrowd, ChairFolk) played by one or two made players from the quay to the last seat, and stopped where a picture is wanted; what is then to be drawn beside the town: the near bodies (the old one, a friend, one's own hands), the crowd, the chair, the day's line, the last seat, and the hole as it lets the sun in.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class ChairPictured
{
    public sealed class Drawn
    {
        public readonly List<(Vector3 at, Vector3 way, Color32 colour)> people = new();
        public readonly List<(KitMesh.Skin skin, Vector3 at, float turn)> things = new();
        public Vector3 eye, look;
        public SunThrown sun;
        public float minutes, hour;
        public string said;
    }

    sealed class Body
    {
        public int who;
        public Vector3 at;
        public float yaw;
        public bool sits;
        public float metres;
        public ChairOne One => new() { who = who, at = at, yaw = yaw, sits = sits };
    }

    const float Dt = 1f / 30f, EyeHigh = 1.62f, SatHigh = 1.23f;
    const int Me = 0, Friend = 1;

    static readonly HollowSolid floor = new();

    readonly Dictionary<string, PersonShape> near = new(), far = new();
    readonly PeopleRows rows;
    readonly PersonActing acting;
    readonly ChairFolk folk;
    readonly ChairKeeping keeping = new(0);
    readonly List<Body> bodies = new();
    readonly List<ChairOne> crew = new();
    readonly LivePerson[] players;
    float clock;

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at != null && !File.Exists(Path.Combine(at.FullName, "core/Boat.Core.sln"))) at = at.Parent;
            return at?.FullName ?? Directory.GetCurrentDirectory();
        }
    }

    static string Folder => Path.Combine(Root, "unity/Assets/Resources/HollowFolk");

    public ChairPictured(int many)
    {
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/People/Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        rows = new PeopleRows(File.ReadAllText(Path.Combine(Folder, "people.txt")), "");
        acting = new PersonActing(moves);
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(Folder, "bodies.txt")));
        foreach (string f in Directory.GetFiles(Folder, "*.bytes"))
        {
            string name = Path.GetFileNameWithoutExtension(f);
            bool close = name.StartsWith("near-");
            if (close) name = name.Substring(5);
            (close ? near : far)[name] = new PersonShape(name, File.ReadAllBytes(f));
        }
        folk = new ChairFolk(rows, frames, acting);
        keeping.ground = at => floor.Ground(at.x, at.z, at.y + 0.7f) is var y && y > at.y - 4f ? y : null;
        players = new[] { "hollow 9 lake hand", "hollow 2 lake hand" }.Select((n, i) => { var r = rows.All.First(p => p.name == n); return new LivePerson { index = 90 + i, name = n, row = r, frame = frames[r.model] }; }).ToArray();
        for (int i = 0; i < many; i++) bodies.Add(new Body { who = i, at = Stood(-39.5f + i * 0.4f, 30.6f + i * 1.3f, 2f), yaw = 1.94f });
    }

    Vector3 Stood(float x, float z, float from) => new(x, keeping.ground(new Vector3(x, from, z)) ?? from, z);

    void Step()
    {
        clock += Dt;
        crew.Clear();
        crew.AddRange(bodies.Select(b => b.One));
        keeping.Step(Dt, 0, clock, crew);
        folk.Step(Dt, clock, keeping, crew);
    }

    void Until(float seconds)
    {
        while (clock < seconds) Step();
    }

    bool Goes(Body b, float x, float z, float close, float pace = 1.75f)
    {
        float dx = x - b.at.x, dz = z - b.at.z, off = Mathf.Sqrt(dx * dx + dz * dz);
        if (off > 0.05f) b.yaw += Mathf.Clamp(HollowChair.Turn(b.yaw, Mathf.Atan2(dx, dz)), -3f * Dt, 3f * Dt);
        if (off <= close) return true;
        if (keeping.bearer == b.who && !keeping.Borne && !keeping.chair.holds) return false;
        float go = Mathf.Min(off - close + 0.01f, Mathf.Min(pace, keeping.Pace(b.who, new Vector3(dx, 0f, dz))) * Dt);
        b.at = Stood(b.at.x + dx / off * go, b.at.z + dz / off * go, b.at.y);
        b.metres += go;
        return false;
    }

    void Walks(Body b, float x, float z, float close, Action also = null)
    {
        for (int i = 0; i < 9000; i++, Step())
        {
            also?.Invoke();
            if (Goes(b, x, z, close)) return;
        }
        throw new InvalidOperationException($"stuck at {b.at} on the way to {x}, {z}");
    }

    void Looks(Body b, float x, float z)
    {
        float to = Mathf.Atan2(x - b.at.x, z - b.at.z);
        for (int i = 0; i < 60 && Mathf.Abs(HollowChair.Turn(b.yaw, to)) > 0.02f; i++, Step()) b.yaw += Mathf.Clamp(HollowChair.Turn(b.yaw, to), -3f * Dt, 3f * Dt);
    }

    void Waits(float s) => Until(clock + s);

    void Takes(Body b)
    {
        var c = keeping.chair;
        if (c.old == ChairOld.Sits)
        {
            Walks(b, c.x, c.z, 1.25f);
            Looks(b, c.x, c.z);
            keeping.Closes(b.One);
            Waits(0.3f);
            keeping.Opens(b.who);
        }
        for (int i = 0; i < 300 && keeping.chair.old != ChairOld.Stands; i++) Step();
        Walks(b, keeping.chair.x, keeping.chair.z, 1.1f);
        Looks(b, keeping.chair.x, keeping.chair.z);
        keeping.Closes(b.One);
        Step();
    }

    void Sets(Body b, float x, float z, float from)
    {
        Until(from);
        Takes(b);
        Walks(b, x, z, 0.3f);
        keeping.Opens(b.who);
    }

    void Lift()
    {
        var c = keeping.chair;
        Walks(bodies[Me], c.x + Mathf.Sin(c.yaw) * 1f, c.z + Mathf.Cos(c.yaw) * 1f, 0.1f);
        Walks(bodies[Friend], c.x - Mathf.Sin(c.yaw) * 0.9f, c.z - Mathf.Cos(c.yaw) * 0.9f, 0.1f);
        foreach (var b in bodies) Looks(b, c.x, c.z);
        keeping.Closes(bodies[Me].One);
        Waits(0.3f);
        keeping.Closes(bodies[Friend].One);
        Step();
    }

    void Together(float x, float z)
    {
        Body a = bodies[Me], b = bodies[Friend];
        for (int i = 0; i < 6000 && keeping.Borne; i++, Step())
        {
            float mx = (a.at.x + b.at.x) * 0.5f, mz = (a.at.z + b.at.z) * 0.5f, off = Mathf.Sqrt((x - mx) * (x - mx) + (z - mz) * (z - mz));
            if (off < 0.15f) return;
            var way = new Vector3((x - mx) / off, 0f, (z - mz) / off);
            foreach (var one in bodies)
            {
                float go = keeping.Pace(one.who, way) * Dt;
                one.at = Stood(one.at.x + way.x * go, one.at.z + way.z * go, one.at.y);
                one.metres += go;
                var other = one == a ? b : a;
                one.yaw = Mathf.Atan2(other.at.x - one.at.x, other.at.z - one.at.z);
            }
        }
    }

    public static readonly string[] Moments = { "1-the-quay", "2-the-hand", "3-the-way", "4-the-face", "5-gone", "6-two", "7-the-last-seat", "8-from-the-seat", "9-up-the-wall", "a-the-hands", "b-the-arm" };

    public static Drawn At(string moment)
    {
        bool two = moment == "6-two";
        var p = new ChairPictured(two ? 2 : 1);
        var me = p.bodies[Me];
        var c = p.keeping.chair;
        switch (moment)
        {
            case "1-the-quay":
                p.Until(52f);
                return p.Seen(me, new Vector3(c.x + 3f, 3f, c.z));
            case "2-the-hand":
                p.Until(40f);
                p.Walks(me, c.x, c.z, 1.75f);
                p.Waits(1.5f);
                return p.Seen(me, new Vector3(c.oldX, 2.55f, c.oldZ));
            case "b-the-arm":
            case "3-the-way":
                p.Until(56f);
                p.Takes(me);
                p.Walks(me, -17.5f, 26.4f, 0.3f);
                if (moment == "3-the-way") return p.Seen(me, me.at + new Vector3(Mathf.Sin(me.yaw + 0.16f) * 4f, 0.62f, Mathf.Cos(me.yaw + 0.16f) * 4f));
                p.Waits(1.6f);
                return p.Seen(me, new Vector3(p.keeping.chair.oldX, me.at.y + 1.3f, p.keeping.chair.oldZ));
            case "6-two":
                p.Until(70f);
                p.Lift();
                foreach (var (x, z) in new[] { (-19f, 26.6f), (-11f, 24.2f), (-6.4f, 22.6f) }) p.Together(x, z);
                p.Until(Mathf.Max(p.clock, 133f));
                p.Together(-4.6f, 22.4f);
                return p.Seen(me, new Vector3(p.keeping.chair.oldX, me.at.y + 1.42f, p.keeping.chair.oldZ));
        }
        p.Sets(me, -6f, 22.4f, 60f);
        if (moment is "4-the-face" or "a-the-hands")
        {
            p.Until(140f);
            var k = p.keeping.chair;
            float side = moment == "a-the-hands" ? -0.55f : 0.75f, off = moment == "a-the-hands" ? 1.35f : 1.7f;
            p.Walks(me, k.x + Mathf.Sin(k.yaw + side) * off, k.z + Mathf.Cos(k.yaw + side) * off, 0.05f);
            p.Until(Mathf.Max(p.clock, 151f));
            return p.Seen(me, new Vector3(k.oldX, me.at.y + (moment == "a-the-hands" ? 0.8f : 1.02f), k.oldZ));
        }
        if (moment == "5-gone")
        {
            while (p.keeping.chair.mood != ChairMood.Gone || p.keeping.chair.dark < 3.4f) p.Step();
            var k = p.keeping.chair;
            p.Walks(me, k.x + Mathf.Sin(k.yaw + 0.35f) * 1.75f, k.z + Mathf.Cos(k.yaw + 0.35f) * 1.75f, 0.05f);
            p.Waits(1f);
            return p.Seen(me, new Vector3(k.oldX, me.at.y + 1.05f, k.oldZ));
        }
        p.Sets(me, 4.5f, 21.9f, 165f);
        p.Sets(me, 15f, 21.6f, 222f);
        p.Until(266f);
        p.Takes(me);
        p.Walks(me, HollowChair.SeatX - 2.1f, HollowChair.SeatZ - 0.2f, 0.3f);
        p.keeping.Opens(Me);
        for (int i = 0; i < 900 && p.keeping.chair.old != ChairOld.Shows; i++) p.Step();
        if (moment == "7-the-last-seat")
        {
            p.Walks(me, HollowChair.SeatX - 2.5f, HollowChair.SeatZ - 1.5f, 0.1f);
            p.Waits(2.6f);
            return p.Seen(me, new Vector3(HollowChair.SeatX + 0.3f, me.at.y + 1.25f, HollowChair.SeatZ));
        }
        var seat = p.keeping.chair;
        if (moment == "8-from-the-seat")
        {
            (me.at, me.yaw, me.sits) = (new Vector3(seat.x, HollowChair.Floor, seat.z), seat.yaw, true);
            p.Until(HollowChair.Before + HollowChair.Lasts * (16.2f - HollowChair.From) / 40f);
            return p.Seen(me, me.at + new Vector3(Mathf.Sin(seat.yaw) * 6f, 1.35f, Mathf.Cos(seat.yaw) * 6f));
        }
        var other = new Body { who = Friend, at = new Vector3(seat.x, HollowChair.Floor, seat.z), yaw = seat.yaw, sits = true };
        p.bodies.Add(other);
        p.Walks(me, 21.2f, 17.6f, 0.2f);
        p.Until(HollowChair.Before + HollowChair.Lasts * (18.3f - HollowChair.From) / 40f);
        var end = p.Seen(me, new Vector3(HollowChair.SeatX, HollowChair.Floor + 1.9f, HollowChair.SeatZ));
        end.eye += Vector3.up * 0.9f;
        return end;
    }

    Drawn Seen(Body me, Vector3 look)
    {
        var d = new Drawn { minutes = HollowChair.Minutes(clock), sun = ChairHour.Thrown(clock), eye = me.at + Vector3.up * (me.sits ? SatHigh : EyeHigh), look = look };
        d.hour = 12f + d.minutes / 60f;
        foreach (var s in ChairShapes.Chair()) d.things.Add((s, folk.chair.at, folk.chair.yaw * Mathf.Rad2Deg));
        foreach (var s in ChairShapes.Line((x, z) => floor.Ground(x, z, HollowPlan.MarketHigh + 1f))) d.things.Add((s, Vector3.zero, 0f));
        foreach (var s in ChairShapes.LastSeat()) d.things.Add((s, ChairShapes.SeatStands.at, ChairShapes.SeatStands.turn));
        Whole(d, folk.old.live);
        for (int i = 1; i < folk.now.Length; i++)
        {
            var n = folk.now[i];
            if (!n.seen) continue;
            var live = new LiveBody(folk.people[i], acting, i);
            live.Step(n, clock, Dt);
            Whole(d, live);
        }
        foreach (var b in bodies) Player(d, b, b == me);
        var c = keeping.chair;
        d.said = FormattableString.Invariant($"{clock:0} s, {d.minutes:0.0} minutes from noon, {c.old} {c.mood} warm {c.warm:0.0}, {folk.now.Count(n => n.seen)} people");
        return d;
    }

    void Player(Drawn d, Body b, bool own)
    {
        var who = players[b.who];
        bool goes = keeping.Has(b.who), sat = b.sits;
        var act = PersonActs.Of(sat ? "hands on the knees, on a seat" : goes ? "walking" : "listening, standing");
        var back = own ? new Vector3(-Mathf.Sin(b.yaw), 0f, -Mathf.Cos(b.yaw)) * 0.12f : Vector3.zero;
        var n = new LiveNow { seen = true, at = b.at + back, turn = b.yaw * Mathf.Rad2Deg, act = act, actTime = goes ? b.metres / (VillageLife.StrideMetres * who.frame.share) * act.seconds : clock, seat = ChairShapes.SeatHigh, share = 1f, walks = goes };
        var live = new LiveBody(who, acting, 900 + b.who);
        live.Step(n, clock, Dt);
        var into = Quaternion.Inverse(n.Turned);
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? -1f : 1f;
            if (folk.chair.Grip(keeping, b.who, s) is { } g) PersonHands.Put(live.pose, s, into * (g.on - n.at), Vector3.ProjectOnPlane(new Vector3(-x * 0.6f, -0.1f, 0.9f), into * g.along), new Vector3(-x, -0.35f, 0f), 0.95f, g.round);
            else if (s == 1 && keeping.Held(out var held) && held.who == b.who) PersonHands.Put(live.pose, s, new Vector3(0.27f, 1.02f, 0.3f), new Vector3(-0.55f, 0.05f, 0.8f), new Vector3(-0.2f, -1f, 0f), 0.35f);
        }
        Whole(d, live, own);
    }

    void Whole(Drawn d, LiveBody body, bool headless = false)
    {
        var n = body.Now;
        string model = body.who.row.model;
        var shape = near.TryGetValue(model, out var close) ? close : far[model];
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < body.face.Length; i++) shape.Moved(moved, PersonFace.Names[i], body.face[i]);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) shape.Moved(moved, PeopleRows.FaceNumbers[i], rows.FaceMoved(body.who.row, i));
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(body.pose));
        var laid = shape.Laid(body.pose, moved);
        var normals = shape.CornerNormals(laid);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            if (headless && Enumerable.Range(0, 3).Any(k => shape.bones[shape.corners[f * 3 + k] * 4] is PersonBones.Head or PersonBones.Neck || laid[shape.corners[f * 3 + k]].y > body.pose.EyesAt.y - 0.24f)) continue;
            var colour = rows.Recoloured(body.who.row, shape.parts[f], shape.colours[f]);
            for (int k = 0; k < 3; k++) d.people.Add((n.at + n.Turned * laid[shape.corners[f * 3 + k]], n.Turned * normals[f * 3 + k], colour));
        }
    }
}
