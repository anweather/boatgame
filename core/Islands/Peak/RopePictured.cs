// Hold the rope at its moments, for the kit bench (tools/kit-bench/bench.mjs scene peak-hanging ... --rope <moment>): the game's own rules, bodies, lines and felt arms (RopeKeeping, RopeFolk, RopeLines, RopeFelt) played by one or two made players and stopped where a picture is wanted; what is then to be drawn beside the town: the bodies near by, one's own arms, the ropes as the line renderers would turn them to the eye, the loose gutter, the nets and the kite.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class RopePictured
{
    public sealed class Drawn
    {
        public readonly List<(Vector3 at, Vector3 way, Color32 colour)> people = new();
        public readonly List<KitMesh.Skin> things = new();
        public Vector3 eye, look;
        public string said;
    }

    const float Dt = 1f / 30f, EyeHigh = 1.6f, SatHigh = 0.78f, WristBack = 0.1f;
    public const float StandsClear = 3.4f;
    const int Me = 0, Friend = 1;

    public static readonly string[] Moments = { "1-the-end-of-the-rope", "2-her-back", "3-the-nets-fill", "4-she-slips", "5-the-thread", "6-or-you", "7-the-friend-hangs", "a-the-hands", "b-it-goes-taut", "c-the-water" };

    readonly Dictionary<string, PersonShape> near = new();
    readonly PeopleRows rows;
    readonly PersonActing acting;
    readonly RopeFolk folk;
    readonly RopeKeeping keeping = new(0);
    readonly RopeLines lines = new();
    readonly RopeFelt felt = new();
    readonly List<RopeOne> crew = new();
    readonly LivePerson player;
    RopeOne me = new() { who = Me, aside = 0.25f, back = 1.45f, yaw = Mathf.PI }, friend = new() { who = Friend, aside = 1.6f, back = 2.3f, yaw = Mathf.PI };
    readonly int pictured;
    readonly bool two;
    bool holds, sits, braces = true, friendGoes, easing;
    int tugs;
    float clock;

    RopeRound R => keeping.round;

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at != null && !File.Exists(Path.Combine(at.FullName, "core/Boat.Core.sln"))) at = at.Parent;
            return at?.FullName ?? Directory.GetCurrentDirectory();
        }
    }

    public RopePictured(bool two, int pictured)
    {
        (this.two, this.pictured) = (two, pictured);
        string folder = Path.Combine(Root, "unity/Assets/Resources/PeakFolk");
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/People/Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        rows = new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), "");
        acting = new PersonActing(moves);
        folk = new RopeFolk(rows, PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt"))), acting);
        foreach (string f in Directory.GetFiles(folder, "near-*.bytes")) near[Path.GetFileNameWithoutExtension(f).Substring(5)] = new PersonShape(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        player = folk.people[RopeFolk.Hers];
    }

    (Vector3 on, Vector3 along)? Hand(int who, int hand)
    {
        if (keeping.Out(who)) return RopeLines.OutGrip(keeping, hand, clock);
        if (!keeping.Holds(who) || R.Holder(who) is not { } h || !(hand == 0 ? h.left : h.right)) return null;
        bool own = who == pictured;
        return RopeLines.Grip(RopeGround.Town(h.aside, 0f, h.back), h.sits, own ? felt.leans : h.leans ? 1f : 0f, hand, true, RopeLines.Toward(keeping, folk, Out()), own ? felt.reach : 0.08f);
    }

    Vector3? Out() => R.outer < 0 ? null : keeping.Ties ? RopeGround.Town(friend.aside, 0f, friend.back) : RopeGround.Feet(keeping);

    void Step()
    {
        clock += Dt;
        bool right = true;
        if (R.stage is RopeStage.Goes or RopeStage.Leans)
        {
            if (R.word == 2 && R.tugs >= tugs + 2 || R.outer >= 0 && R.stage == RopeStage.Goes && R.Slack < 0.06f) (easing, tugs) = (true, R.tugs);
            else if (R.word == 1) tugs = R.tugs;
            if (R.Slack > 0.8f) easing = false;
            right = !easing;
        }
        else (easing, tugs) = (false, R.tugs);
        var by = keeping.Walks(me, braces && R.stage is RopeStage.Leans or RopeStage.Slips ? Vector2.up : Vector2.zero, sits, Dt, out bool leans);
        me.back = Mathf.Max(0.4f, me.back + by.y * Dt);
        bool over = R.stage is RopeStage.Thread or RopeStage.Done;
        keeping.Hand(Me, !holds || over ? RopeHands.None : RopeHands.Left | (right ? RopeHands.Right : 0) | (leans ? RopeHands.Leans : 0) | (sits ? RopeHands.Sits : 0));
        if (friendGoes) keeping.Hand(Friend, !keeping.Out(Friend) ? RopeHands.Left : (R.gust.Coming ? RopeHands.Crouches : RopeHands.Left | RopeHands.Right) | (R.stage == RopeStage.Returns ? RopeHands.In : RopeHands.Out));
        crew.Clear();
        crew.Add(me);
        if (two) crew.Add(friend);
        folk.wrist = R.stage == RopeStage.Thread ? Wrist().on : null;
        keeping.Step(Dt, 0, 12f, crew);
        folk.Step(Dt, keeping, crew);
        felt.Step(Dt, keeping, pictured, sits);
        lines.Lay(Dt, keeping, folk, Out(), keeping.Out(pictured), Hand);
    }

    (Vector3 on, Vector3 hand) Wrist()
    {
        float s = Mathf.Sin(me.yaw), c = Mathf.Cos(me.yaw);
        var hand = RopeGround.Town(me.aside, 1.3f, me.back) + new Vector3(s * 0.46f - c * 0.08f, 0f, c * 0.46f + s * 0.08f);
        return (hand - new Vector3(s * WristBack, 0.03f, c * WristBack), hand);
    }

    void Until(Func<bool> then)
    {
        for (float from = clock; !then(); Step())
            if (clock - from > 420f) throw new InvalidOperationException($"never came to it: {R.stage}, {R.since:0.0} s, out {R.outBy:0.0}");
    }

    void Faces(Vector3 to) => me.yaw = Mathf.Atan2(to.x - RopeGround.Edge.x - me.aside, to.z - RopeGround.Edge.z - me.back);

    public static Drawn At(string moment)
    {
        bool two = moment is "6-or-you" or "7-the-friend-hangs";
        var p = new RopePictured(two, moment == "7-the-friend-hangs" ? Friend : Me);
        var hers = new Func<float, Vector3>(up => p.folk.now[0].at + Vector3.up * up);
        if (moment == "1-the-end-of-the-rope")
        {
            (p.me.aside, p.me.back) = (-0.35f, 2.2f);
            p.Until(() => p.R.stage == RopeStage.Offers && p.R.since > 2f);
            return p.Seen(hers(1.18f) + new Vector3(0.35f, 0f, 0f));
        }
        p.Until(() => p.R.stage == RopeStage.Offers && p.R.since > 0.5f);
        p.holds = true;
        switch (moment)
        {
            case "2-her-back":
                p.Until(() => p.R.stage == RopeStage.Goes && p.R.outBy > 0.35f);
                return p.Seen(hers(1f) + new Vector3(-0.35f, 0f, 0f));
            case "3-the-nets-fill":
                p.Until(() => p.R.gust.many > 0 && p.R.gust.front > -7f);
                return p.Seen(RopeGround.Edge + new Vector3(-5.5f, 2.2f, -9f));
            case "4-she-slips":
                p.Until(() => p.R.stage == RopeStage.Slips && p.R.drop > 0.45f);
                return p.Seen(hers(1.1f) + new Vector3(-0.8f, 0f, 0f));
            case "b-it-goes-taut":
                p.Until(() => p.felt.cues.Exists(c => c.what == RopeHeard.Snaps));
                for (int i = 0; i < 4; i++) p.Step();
                return p.Seen(RopeGround.Bend(p.keeping) + new Vector3(0f, -0.9f, 1.2f));
            case "a-the-hands":
                p.Until(() => p.R.stage == RopeStage.Goes && p.R.outBy > 2f);
                return p.Seen(p.Hand(Me, 0).Value.on + new Vector3(0f, 0.06f, -0.3f));
            case "5-the-thread":
                p.Until(() => p.R.stage == RopeStage.Thread);
                p.Until(() => p.R.since > 6.2f || p.R.stage != RopeStage.Thread);
                p.Faces(p.folk.now[0].at);
                for (int i = 0; i < 20; i++) p.Step();
                return p.Seen(Vector3.Lerp(p.Wrist().on, p.folk.her.Eyes, 0.45f));
            case "c-the-water":
                p.Until(() => p.R.stage == RopeStage.Hooked && p.R.water > 30f || p.R.stage == RopeStage.Returns);
                (p.me.aside, p.me.back) = (2.6f, 1.3f);
                p.Faces(new Vector3(128f, 9f, 94.3f));
                return p.Seen(new Vector3(128f, 10.4f, 94.3f));
            case "6-or-you":
                (p.friend, p.me) = (new RopeOne { who = Friend, aside = 2f, back = 2.6f, yaw = -1.9f }, p.me);
                p.Until(() => p.keeping.offered && p.folk.loop is { leans: > 0.95f });
                (p.me, p.friend) = (p.friend, p.me);
                p.me.who = Friend;
                (p.me.aside, p.me.back) = (1.15f, 1.75f);
                var d = p.Seen(hers(1.1f) + new Vector3(-0.3f, 0f, 0f), false);
                return d;
            default:
                (p.friend.aside, p.friend.back) = (0.5f, 2.1f);
                p.Until(() => p.keeping.offered);
                p.friendGoes = true;
                p.Until(() => p.R.stage == RopeStage.Hangs && p.R.since > 0.6f);
                var feet = RopeGround.OutFeet(p.keeping);
                p.me = new RopeOne { who = Friend, aside = feet.x - RopeGround.Edge.x, high = feet.y - RopeGround.Edge.y, back = feet.z - RopeGround.Edge.z, yaw = Mathf.Atan2(RopeGround.Bend(p.keeping).x - feet.x, RopeGround.Bend(p.keeping).z - feet.z) };
                return p.Seen(RopeGround.Bend(p.keeping) + new Vector3(0f, -0.35f, 0f));
        }
    }

    Drawn Seen(Vector3 look, bool own = true)
    {
        var feet = RopeGround.Town(me.aside, me.high, me.back);
        var d = new Drawn { look = look, eye = feet + Vector3.up * (sits ? SatHigh : EyeHigh) + (own ? felt.eyes : Vector3.zero) };
        for (int i = 0; i < folk.people.Count; i++) Whole(d, i == 0 ? folk.her.live : folk.kids[i - 1].live, RopeFolk.Hatted(i), 0f);
        if (own) Player(d, feet, true);
        else if (R.First is { } h) Player(d, RopeGround.Town(h.aside, 0f, h.back), false, Mathf.PI, h.id);
        for (int i = 0; i < lines.Used; i++) d.things.Add(Ribbon(lines.lines[i], d.eye));
        var turn = RopeGround.GutterTurn(R.hung, clock);
        foreach (var s in RopeShapes.Gutter()) d.things.Add(Moved(s, PeakHanging.RopeSwings, turn));
        var kite = RopeShapes.KiteAt(R.gust, clock);
        foreach (var s in RopeShapes.Kite(RopeShapes.TheKite.size)) d.things.Add(Moved(s, kite, Quaternion.LookRotation(RopeShapes.TheKite.toward.normalized, Vector3.up)));
        var net = RopeShapes.NetsAtRest();
        RopeShapes.Nets(net.vertices, R.gust, clock);
        d.things.Add(net);
        d.said = FormattableString.Invariant($"{clock:0} s, {R.stage} {R.since:0.0} s, out {R.outBy:0.0}, drop {R.drop:0.00}, slack {R.Slack:0.00}, in the hands {R.inHands:0} N, drawn {felt.reach:0.00} m, eye {d.eye}");
        return d;
    }

    static KitMesh.Skin Moved(KitMesh.Skin s, Vector3 at, Quaternion turn)
    {
        for (int i = 0; i < s.vertices.Count; i++) (s.vertices[i], s.normals[i]) = (at + turn * s.vertices[i], turn * s.normals[i]);
        return s;
    }

    static KitMesh.Skin Ribbon(RopeLines.Line line, Vector3 eye)
    {
        var s = new KitMesh.Skin(line.look);
        for (int i = 0; i < line.at.Count; i++)
        {
            Vector3 p = line.at[i], way = line.at[Mathf.Min(line.at.Count - 1, i + 1)] - line.at[Mathf.Max(0, i - 1)], n = (eye - p).normalized, side = Vector3.Cross(way, n).normalized * line.round;
            s.vertices.AddRange(new[] { p - side, p + side });
            s.normals.AddRange(new[] { n, n });
            if (i == 0) continue;
            int k = i * 2;
            foreach (var (a, b, c) in new[] { (k - 2, k - 1, k + 1), (k - 2, k + 1, k) })
            {
                bool turned = Vector3.Dot(Vector3.Cross(s.vertices[b] - s.vertices[a], s.vertices[c] - s.vertices[a]), n) < 0f;
                s.triangles.AddRange(turned ? new[] { a, c, b } : new[] { a, b, c });
            }
        }
        return s;
    }

    void Player(Drawn d, Vector3 feet, bool own, float yaw = float.NaN, int who = -1)
    {
        if (own) (yaw, who) = (me.yaw, me.who);
        bool hangs = keeping.Out(who) && R.drop > 0.2f;
        var act = PersonActs.Of(hangs ? "walking" : "listening, standing");
        var n = new LiveNow { seen = true, at = feet + (own ? new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw)) * 0.12f + new Vector3(felt.eyes.x, 0f, felt.eyes.z) : Vector3.zero), turn = yaw * Mathf.Rad2Deg, act = act, actTime = 0.3f, share = 1f };
        var live = new LiveBody(player, acting, 900);
        live.Step(n, clock, Dt);
        float grown = 1f;
        if (own)
        {
            grown = EyeHigh / live.pose.EyesAt.y;
        }
        var into = Quaternion.Inverse(n.Turned);
        for (int s = 0; s < 2; s++)
        {
            if (Hand(who, s) is { } g)
            {
                var at = into * (g.on - n.at) / grown;
                var (fingers, palm) = RopeBody.Fist(s, into * g.along);
                PersonHands.Put(live.pose, s, at, fingers, palm, 1.15f, RopeLines.Rope);
            }
            else if (s == 0 && R.stage == RopeStage.Thread) PersonHands.Put(live.pose, s, into * (Wrist().hand - n.at) / grown, new Vector3(0.1f, 0.2f, 1f), new Vector3(0.1f, 1f, 0.1f), 0.15f);
        }
        Whole(d, live, false, own ? 0.24f : 0f, grown);
        if (R.stage == RopeStage.Thread) Thread(d, live, grown);
    }

    void Thread(Drawn d, LiveBody live, float grown)
    {
        var line = new RopeLines.Line { look = PeakParts.Blue, round = 0.0045f };
        var n = live.Now;
        Vector3 W(Vector3 own) => n.at + n.Turned * own * grown;
        Vector3 hand = W(live.pose.at[PersonBones.Hand(0)]), along = (hand - W(live.pose.at[PersonBones.LowerArm(0)])).normalized, side = Vector3.Cross(along, Vector3.up).normalized, up = Vector3.Cross(along, side);
        for (int i = 0; i < 42 * Mathf.Clamp01((R.since - 3.6f) / 3.6f); i++) line.at.Add(hand - along * (0.045f - 0.008f * i / 12f) + (side * Mathf.Cos(i * Mathf.PI / 6f) + up * Mathf.Sin(i * Mathf.PI / 6f)) * 0.034f);
        if (line.at.Count > 1) d.things.Add(Ribbon(line, RopeGround.Town(me.aside, EyeHigh, me.back)));
    }

    void Whole(Drawn d, LiveBody body, bool hat, float headless, float grown = 1f)
    {
        var n = body.Now;
        var shape = near[body.who.row.model];
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < body.face.Length; i++) shape.Moved(moved, PersonFace.Names[i], body.face[i]);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) shape.Moved(moved, PeopleRows.FaceNumbers[i], rows.FaceMoved(body.who.row, i));
        if (hat && shape.shapes.ContainsKey("UnderHat")) shape.Moved(moved, "UnderHat", 1f);
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(body.pose));
        var laid = shape.Laid(body.pose, moved);
        var normals = shape.CornerNormals(laid);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (!hat && shape.parts[f] is (PersonPiece.Hat or PersonPiece.Band)) continue;
            if (headless > 0f && Enumerable.Range(0, 3).Any(k => shape.bones[shape.corners[f * 3 + k] * 4] is PersonBones.Head or PersonBones.Neck || shape.bones[shape.corners[f * 3 + k] * 4] is PersonBones.UpperChest or PersonBones.Spine or PersonBones.Chest && laid[shape.corners[f * 3 + k]].y > body.pose.EyesAt.y - headless)) continue;
            var colour = rows.Recoloured(body.who.row, shape.parts[f], shape.colours[f]);
            for (int k = 0; k < 3; k++) d.people.Add((n.at + n.Turned * laid[shape.corners[f * 3 + k]] * grown, n.Turned * normals[f * 3 + k], colour));
        }
    }
}
