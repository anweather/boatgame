// One's own hands as one's own eyes see them, with no Unity (453): `hands <folder>` lays a grown body as the game does behind eyes 1.60 m up looking level, its arm in each gesture and its hand on each thing it can carry, as it was (the arm and the thing as everybody else sees them) and as it is (OwnHands, CarriedInSight); draws each pair, and writes how large a share of the hand and of the thing lies inside the picture at 60, 75 and 90 degrees of view, 16:9 and 21:9.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class HandsTool
{
    public const int Wide = 640, High = 360;
    public const float SailorSand = 0.03f, Behind = 0.26f, EyesUp = 1.6f;
    const string Model = "man";

    sealed class Case
    {
        public string name;
        public FreePose pose;
        public LooseKind? kind;
        public bool aboard;
        public float pitch, eyes = EyesUp;
        public bool? shut;
    }

    sealed class Laid
    {
        public readonly List<Vector3> body = new(), hand = new(), thing = new();
        public readonly List<Color32> colours = new(), thingColours = new();
        public float shifted;
    }

    static readonly string[] fingerNames = { "Thumb", "Index", "Middle", "Ring", "Little" }, joints = { "Proximal", "Intermediate", "Distal" };

    static int Finger(int side, int f, int j) => PersonBones.Of((side == 0 ? "Left" : "Right") + fingerNames[f] + joints[j]);

    static FingerSums.Hand HandOf(PersonFrame frame, int side)
    {
        var at = new Vector3[FingerSums.Fingers, FingerSums.Joints + 1];
        for (int f = 0; f < FingerSums.Fingers; f++)
        {
            for (int j = 0; j < FingerSums.Joints; j++) at[f, j] = frame.joints[Finger(side, f, j)] - frame.joints[PersonBones.Hand(side)];
            at[f, FingerSums.Joints] = FingerSums.Tip(at[f, 1], at[f, 2]);
        }
        return new FingerSums.Hand(at, side);
    }

    static List<BuiltParts.Part> Parts(LooseKind kind) => kind switch
    {
        LooseKind.Log => WreckParts.Log(0.4f, 4f).Select(p => new BuiltParts.Part(p.kind, p.look, p.shape, Quaternion.Euler(-90f, 0f, 0f) * p.at, p.size, Quaternion.Euler(-90f, 0f, 0f) * p.turn, p.owner)).ToList(),
        LooseKind.Mast => WreckParts.Log(0.26f, 4f),
        LooseKind.Flax => CarriedParts.FlaxBundle(0.13f, 0.13f, 1.1f),
        LooseKind.OldSail => CarriedParts.SailRoll(0.24f, 1.6f),
        LooseKind.RaftMat => CarriedParts.MatRoll(CarriedParts.MatLong),
        LooseKind.RackPoles => CarriedParts.RackPoles(CarriedParts.BundleLong),
        LooseKind.ShelterRoll => CarriedParts.ShelterRoll(CarriedParts.BundleLong),
        LooseKind.Resin => CarriedParts.ResinLump(0.14f),
        LooseKind.Coconut => CarriedParts.Coconut(CarriedParts.NutSize),
        LooseKind.Fish => CarriedParts.Fish(0.48f, 0.12f),
        LooseKind.GuestsBundle => CarriedParts.GuestsBundle(0.62f, 0.4f, 0.44f),
        LooseKind.Torch => new List<BuiltParts.Part>
        {
            new(BuiltParts.Kind.Rail, KitLook.Pole, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.045f, 0.045f, 0.8f), Quaternion.identity, "torch"),
            new(BuiltParts.Kind.Rail, KitLook.Rope, BuiltParts.Shape.Round, new Vector3(0f, 0f, 0.3f), new Vector3(0.1f, 0.1f, 0.2f), Quaternion.identity, "torch"),
        },
        _ => new List<BuiltParts.Part> { new(BuiltParts.Kind.Rail, KitLook.Earth, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.26f, 0.26f, 0.22f), Quaternion.Euler(90f, 0f, 0f), "mould") },
    };

    static (float length, float radius) Held(LooseKind kind) => kind switch
    {
        LooseKind.Log => (4f, 0.2f),
        LooseKind.Mast => (4f, 0.13f),
        LooseKind.Mould => (0.22f, 0.13f),
        LooseKind.Resin => (0f, 0.056f),
        LooseKind.Fish => (0.288f, 0.048f),
        LooseKind.Torch => (0.8f, 0.0225f),
        LooseKind.GuestsBundle => (0.62f * 0.7f, 0.16f),
        LooseKind.Flax => (1.1f, 0.052f),
        LooseKind.Coconut => (0f, 0.09f),
        LooseKind.RaftMat => (CarriedParts.MatLong, 0.075f),
        LooseKind.OldSail => (1.6f, 0.12f),
        _ => (CarriedParts.BundleLong, 0.108f),
    };

    static Laid Lay(PersonActing acting, PersonFrame frame, PersonShape shape, Case c, bool own, bool gestured = false)
    {
        const int side = 1;
        var laid = new Laid();
        var eyes = new Vector3(0f, c.eyes, 0f);
        var look = Quaternion.Euler(c.pitch, 0f, 0f);
        var body = Quaternion.identity;
        var root = new Vector3(0f, c.eyes - PlayerFigures.Eyes(Model), -Behind);
        var pose = new PersonPose(frame).Solve();
        foreach (int s in new[] { 0, 1 })
        {
            var hip = pose.at[PersonBones.UpperArm(s)];
            pose.Arm(s, hip + new Vector3((s == 0 ? -1f : 1f) * 0.1f, -0.52f, 0.05f), new Vector3((s == 0 ? -1f : 1f) * 0.3f, 0f, -1f));
        }
        var hands = new[] { HandOf(frame, 0), HandOf(frame, 1) };
        var shift = new Vector3[2];
        for (int s = 0; s < 2; s++)
        {
            bool both = c.shut != null || c.kind is LooseKind.Log or LooseKind.Mast;
            if (s != side && !both) continue;
            float sign = s == 0 ? -1f : 1f, reach = frame.ArmLength(s) * 0.95f;
            var shoulder = root + pose.at[PersonBones.UpperArm(s)];
            Vector3 to, from = shoulder;
            Quaternion turn;
            FingerSums.Shut shut = null;
            if (c.kind is { } kind)
            {
                (Vector3 at, Quaternion turn) place = kind is LooseKind.Log or LooseKind.Mast
                    ? (eyes + (own && kind == LooseKind.Mast ? CarriedInSight.MastAcross : PartInHands.Carried), PartInHands.Across(0f) * (kind == LooseKind.Log ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.identity))
                    : (own ? CarriedInSight.ForOneself(kind) : CarriedInSight.ForOthers(kind)).From(eyes, 0f, s);
                var (length, radius) = Held(kind);
                var axis = place.turn * LooseGrips.Axis(kind);
                var reaches = own && kind != LooseKind.Log ? CarriedInSight.ReachesFrom(kind, eyes, body, s) : LooseGrips.From(shoulder, body);
                to = LooseGrips.Hand(place.at, axis, length, radius, reaches);
                if (own) from = OwnHands.Shoulder(shoulder, to, reach);
                var half = axis * (length * 0.5f);
                var middle = Grips.Nearest(place.at - half, place.at + half, reaches);
                shut = FingerSums.Close(hands[s], radius, false);
                turn = FingerSums.OnBar(hands[s], (to - from).normalized, axis, (middle - to).normalized);
                to = middle - turn * shut.centre;
                if (laid.thing.Count == 0) Thing(laid, Parts(kind), place.at, place.turn);
            }
            else if (c.shut is { } closed)
            {
                var sand = new Vector3(sign * 0.17f, SailorSand, 0.36f);
                var laidHand = SandHandLaid.On(s, sand, body, closed ? 1f : 0f);
                to = own ? laidHand.wrist : sand;
                from = own ? OwnHands.Shoulder(shoulder, to, reach) : shoulder;
                turn = own ? FingerSums.Turned(hands[s], laidHand.fingers, laidHand.palm) : FingerSums.Turned(hands[s], (to - from).normalized, Vector3.back);
                if (own && closed) shut = FingerSums.Close(hands[s], SandHandLaid.Scoop, false);
            }
            else if (c.aboard)
            {
                var carried = own ? OwnHands.Carried(eyes, body, s, 0f) : AboardSums.Carried(shoulder, body, s, 0f);
                to = carried + Vector3.up * Grips.CarryOver;
                if (own) from = OwnHands.Shoulder(shoulder, to, reach);
                shut = FingerSums.Close(hands[s], 0.01f, false);
                turn = FingerSums.OnBar(hands[s], (to - from).normalized, Vector3.right, Vector3.down);
                to -= turn * shut.centre;
                Thing(laid, new List<BuiltParts.Part> { new(BuiltParts.Kind.Rail, KitLook.Pole, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.2f, 0.2f, 0.22f), Quaternion.Euler(90f, 0f, 0f), "pail") }, carried, body);
            }
            else
            {
                if (own && OwnHands.Seen(c.pose, s, eyes, look, reach) is { } arm) (to, from) = (arm.hand, arm.shoulder);
                else to = FreeHands.Hand(c.pose, s, shoulder, body, look, reach).Value;
                turn = FingerSums.Turned(hands[s], (to - from).normalized, Vector3.down);
                if (own || gestured)
                {
                    var (fingers, palm) = OwnHands.Turned(c.pose, s, body, look, own);
                    turn = FingerSums.Turned(hands[s], fingers, palm);
                    if (c.pose == FreePose.Ahead) shut = FingerSums.Close(hands[s], 0.012f, false);
                }
            }
            shift[s] = from - shoulder;
            laid.shifted = Mathf.Max(laid.shifted, shift[s].magnitude);
            var bend = new Vector3(0.6f * sign, -1f, -0.3f);
            pose.Arm(s, to - shift[s] - root, bend, turn);
            for (int f = 0; f < FingerSums.Fingers; f++)
                for (int j = 0; j < FingerSums.Joints; j++)
                {
                    int bone = Finger(s, f, j), up = PersonBones.Parents[bone];
                    var whole = shut == null || c.kind == null && !c.aboard && c.shut == null && OwnHands.Out(c.pose, f) ? turn * (own || gestured ? FingerSums.Straight(hands[s], f, j) : Quaternion.identity) : turn * shut.turns[f, j];
                    pose.turned[bone] = Quaternion.Inverse(pose.whole[up]) * whole;
                    pose.Solve();
                }
        }
        for (int s = 0; s < 2; s++)
            for (int b = 0; b < PersonBones.Count; b++)
                if (Under(b, PersonBones.UpperArm(s))) pose.at[b] += shift[s];
        var points = new List<Vector3>();
        var colours = new List<Color32>();
        SleepersTool.Body(shape, pose, false, points, colours, p => p is not (PersonPiece.Hair or PersonPiece.Iris));
        var wrists = new[] { root + pose.at[PersonBones.Hand(0)], root + pose.at[PersonBones.Hand(1)] };
        var neck = root + pose.at[PersonBones.Neck] + Vector3.up * 0.01f;
        for (int t = 0; t < points.Count; t += 3)
        {
            Vector3 a = root + points[t], b = root + points[t + 1], d = root + points[t + 2];
            var mid = (a + b + d) / 3f;
            if (mid.y > neck.y && (mid - neck).magnitude < 0.4f && Mathf.Abs(mid.x) < 0.12f && mid.z < 0.02f) continue;
            laid.body.AddRange(new[] { a, b, d });
            for (int k = 0; k < 3; k++) laid.colours.Add(colours[t]);
        }
        var skin = shape.Laid(pose, (Vector3[])shape.points.Clone());
        for (int i = 0; i < skin.Length; i++)
        {
            int most = Enumerable.Range(i * 4, 4).OrderByDescending(k => shape.weights[k]).First();
            if (Under(shape.bones[most], PersonBones.Hand(side))) laid.hand.Add(root + skin[i]);
        }
        return laid;
    }

    static bool Under(int bone, int root)
    {
        for (; bone >= 0; bone = PersonBones.Parents[bone])
            if (bone == root) return true;
        return false;
    }

    static void Thing(Laid laid, List<BuiltParts.Part> parts, Vector3 at, Quaternion turn)
    {
        foreach (var p in parts)
        {
            Color32 colour = KitPalette.SwatchOf(p.look).colour;
            foreach (var piece in PartsMesh.Build(new[] { p }).Values)
                foreach (int v in piece.triangles)
                {
                    laid.thing.Add(at + turn * piece.vertices[v]);
                    laid.thingColours.Add(colour);
                }
        }
    }

    static float Inside(List<Vector3> points, float eyes, float pitch, float fov, float aspect)
    {
        if (points.Count == 0) return 0f;
        var back = Quaternion.Inverse(Quaternion.Euler(pitch, 0f, 0f));
        float tall = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        return points.Count(p =>
        {
            var v = back * (p - new Vector3(0f, eyes, 0f));
            return v.z > 0.1f && Mathf.Abs(v.y) < v.z * tall && Mathf.Abs(v.x) < v.z * tall * aspect;
        }) / (float)points.Count;
    }

    static KitRaster Drawn(Laid laid, Case c, float fov, int wide, int high)
    {
        var k = new KitRaster(wide, high, 2);
        var eye = new Vector3(0f, c.eyes, 0f);
        k.Look(eye, eye + Quaternion.Euler(c.pitch, 0f, 0f) * Vector3.forward, fov);
        Color sand = new(0.86f, 0.78f, 0.58f), sea = new(0.2f, 0.5f, 0.56f), green = new(0.3f, 0.45f, 0.24f), rock = new(0.5f, 0.47f, 0.42f);
        k.Quad(new Vector3(-60f, 0f, -5f), new Vector3(-60f, 0f, 14f), new Vector3(60f, 0f, 14f), new Vector3(60f, 0f, -5f), sand, 1);
        k.Quad(new Vector3(-900f, -0.3f, 14f), new Vector3(-900f, -0.3f, 900f), new Vector3(900f, -0.3f, 900f), new Vector3(900f, -0.3f, 14f), sea, 1);
        k.Quad(new Vector3(-90f, -1f, 420f), new Vector3(-30f, 34f, 430f), new Vector3(25f, 46f, 430f), new Vector3(110f, -1f, 420f), green, 1);
        k.Box(new Vector3(-3.4f, 0f, 8f), new Vector3(-2.2f, 0.7f, 9f), rock, 1);
        SleepersTool.Triangles(k, laid.body, laid.colours, p => p, 2);
        SleepersTool.Triangles(k, laid.thing, laid.thingColours, p => p, 3);
        return k;
    }

    static readonly Case[] cases =
    {
        new() { name = "pointing", pose = FreePose.Ahead },
        new() { name = "hand raised", pose = FreePose.Above },
        new() { name = "arm aside", pose = FreePose.Aside },
        new() { name = "pointing up 30", pose = FreePose.Ahead, pitch = -30f },
        new() { name = "pointing down 35", pose = FreePose.Ahead, pitch = 35f },
        new() { name = "mat", kind = LooseKind.RaftMat },
        new() { name = "log (kept)", kind = LooseKind.Log },
        new() { name = "mast", kind = LooseKind.Mast },
        new() { name = "flax", kind = LooseKind.Flax },
        new() { name = "rolled sail", kind = LooseKind.OldSail },
        new() { name = "rack poles", kind = LooseKind.RackPoles },
        new() { name = "shelter roll", kind = LooseKind.ShelterRoll },
        new() { name = "torch", kind = LooseKind.Torch },
        new() { name = "mould", kind = LooseKind.Mould },
        new() { name = "coconut", kind = LooseKind.Coconut },
        new() { name = "resin", kind = LooseKind.Resin },
        new() { name = "fish", kind = LooseKind.Fish },
        new() { name = "guest's bundle", kind = LooseKind.GuestsBundle },
        new() { name = "sand open", shut = false, eyes = 0.78f, pitch = 50f },
        new() { name = "sand shut", shut = true, eyes = 0.78f, pitch = 50f },
        new() { name = "pail aboard", aboard = true },
    };

    public static int Run(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        var frame = PersonFrame.Read(File.ReadAllText(Path.Combine(SleepersTool.People, "bodies.txt")))[Model];
        var shape = new PersonShape(Model, File.ReadAllBytes(Path.Combine(SleepersTool.People, "Whole", Model + ".bytes")));
        var acting = SleepersTool.Acting();
        var table = new StringBuilder("| What | | hand 60, 16:9 | 60, 21:9 | 75, 16:9 | 75, 21:9 | 90, 16:9 | 90, 21:9 | thing 60, 16:9 | 60, 21:9 | 75, 16:9 | 75, 21:9 | 90, 16:9 | 90, 21:9 | shoulder moved |\n|---|---|" + string.Concat(Enumerable.Repeat("---:|", 13)) + "\n");
        foreach (var c in cases)
            foreach (bool own in new[] { false, true })
            {
                var laid = Lay(acting, frame, shape, c, own);
                string Shares(List<Vector3> points) => string.Join(" | ", new[] { 60f, 75f, 90f }.SelectMany(f => new[] { 16f / 9f, 21f / 9f }.Select(a => points.Count == 0 ? "" : $"{Inside(points, c.eyes, c.pitch, f, a) * 100f:0}%")));
                table.AppendLine($"| {c.name} | {(own ? "now" : "was")} | {Shares(laid.hand)} | {Shares(laid.thing)} | {laid.shifted:0.00} m |");
                Drawn(laid, c, 60f, Wide, High).Picture(false).Save(Path.Combine(folder, $"{c.name.Replace(' ', '-').Replace("'", "")}-{(own ? "now" : "was")}.png"));
            }
        foreach (var c in cases.Take(3))
            foreach (bool now in new[] { false, true })
            {
                var laid = Lay(acting, frame, shape, c, false, now);
                var k = new KitRaster(Wide, High, 2);
                k.Look(new Vector3(1.7f, 1.5f, 1.9f), new Vector3(0.2f, 1.35f, 0f), 45f);
                k.Quad(new Vector3(-60f, 0f, -60f), new Vector3(-60f, 0f, 60f), new Vector3(60f, 0f, 60f), new Vector3(60f, 0f, -60f), new Color(0.86f, 0.78f, 0.58f), 1);
                SleepersTool.Triangles(k, laid.body, laid.colours, p => p, 2);
                k.Picture(false).Save(Path.Combine(folder, $"friend-sees-{c.name.Replace(' ', '-')}-{(now ? "now" : "was")}.png"));
            }
        File.WriteAllText(Path.Combine(folder, "shares.md"), table.ToString());
        Console.Write(table);
        return 0;
    }
}
