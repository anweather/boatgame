// What a crew brought to a far town and what stands there by it, for the picture benches (kit bench `--brought <words>`, dark bench a view's "brought"; D67): `<thing>:<x>/<up>/<z>/<turn>[:<how much>]` joined by +, drawn from the game's own recipes (BroughtThings), and `hands:<x>/<up>/<z>/<turn>:<left>,<right>[:<ahead>/<up>/<aside>]` a player's own two arms with a thing in each, `folk:...` a whole person of the town the same way (their body named last). Nothing here is the game's; it only lays what the game would.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class BroughtPictured
{
    public sealed class Drawn
    {
        public readonly List<KitMesh.Skin> things = new();
        public readonly List<(Vector3 at, Vector3 way, Color32 colour)> people = new();
    }

    sealed class Bodies
    {
        public PeopleRows rows;
        public Dictionary<string, PersonFrame> frames;
        public string folder;
    }

    static readonly Dictionary<string, Bodies> known = new();
    static PersonActing acting;

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at != null && !File.Exists(Path.Combine(at.FullName, "core/Boat.Core.sln"))) at = at.Parent;
            return at?.FullName ?? Directory.GetCurrentDirectory();
        }
    }

    static Bodies Of(string town)
    {
        if (known.TryGetValue(town, out var b)) return b;
        string folder = Path.Combine(Root, "unity/Assets/Resources", town);
        return known[town] = new Bodies { folder = folder, rows = new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), ""), frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt"))) };
    }

    static PersonActing Acting()
    {
        if (acting != null) return acting;
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/People/Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return acting = new PersonActing(moves);
    }

    static float[] Numbers(string s) => Array.ConvertAll(s.Split('/'), n => float.Parse(n, CultureInfo.InvariantCulture));

    public static Drawn Of(string words, string clothes)
    {
        var d = new Drawn();
        foreach (string word in words.Split('+')) One(d, word.Split(':'), clothes);
        return d;
    }

    static void One(Drawn d, string[] w, string clothes)
    {
        var n = Numbers(w[1]);
        var at = new Vector3(n[0], n[1], n[2]);
        var turn = Quaternion.Euler(0f, n[3], 0f);
        if (w[0] is "hands" or "folk")
        {
            Hands(d, w, at, n[3], clothes);
            return;
        }
        var much = w.Length > 2 ? Numbers(w[2]) : new float[0];
        float M(int k, float otherwise) => k < much.Length ? much[k] : otherwise;
        var r = TradeThings.New(w[0]);
        switch (w[0])
        {
            case "rack":
                BroughtThings.Rack(r);
                for (int k = 0; k < (int)M(0, 0f); k++) BroughtThings.Fish(r, BroughtThings.Tail(k), BroughtThings.Hangs(k), k);
                break;
            case "dish": BroughtThings.Dish(r, (int)M(0, 0f)); break;
            case "oil": BroughtThings.OilFire(r); break;
            case "cloth": Blown(r, M(0, 0f), M(1, 0f), M(2, 0f), (int)M(3, 0f)); break;
            case "colour": BroughtThings.HungCloth(r, M(0, 2f), M(1, 3f), CityLooks.Madder, CityLooks.Madder); break;
            case "bench": BroughtThings.Bench(r, (int)M(0, 2f)); break;
            case "post": BroughtThings.GatePost(r); break;
            case "stage": BroughtThings.Stage(r, (int)M(0, 14f)); break;
            case "skiff": BroughtThings.Skiff(r); break;
            case "box":
                BroughtThings.Box(r, (int)M(0, 0f), M(1, 0f), (int)M(2, 0f), M(3, 0f));
                for (int k = 0; k < (int)M(0, 0f); k++) BroughtThings.Nut(r, BroughtThings.PalmFoot(k) + Vector3.up * 0.05f, Quaternion.Euler(70f, 40f * k, 0f), TradeThings.NutSize);
                break;
            case "glass": BroughtThings.Glass(r, M(0, 1f) > 0f); break;
            case "timber": Trunk(r); break;
            case "points": r.Add(SolidShape.Smooth, CityLooks.GrownLamp, Vector3.zero, Vector3.one * 0.16f, Quaternion.identity); break;
            case "kite": Flies(r, M(0, 56f), M(1, 9f), M(2, 1f)); break;
            default: throw new ArgumentException("nothing is brought by the name " + w[0]);
        }
        Lay(d, r, at, turn);
    }

    static void Lay(Drawn d, KitRecipe r, Vector3 at, Quaternion turn)
    {
        var mesh = KitMesh.Made();
        mesh.Add(r, at, turn);
        d.things.AddRange(mesh.skins);
    }

    static void Blown(KitRecipe r, float speed, float toward, float seconds, int tears)
    {
        BroughtThings.Cord(r, BroughtThings.ClothWide + 0.3f);
        var at = new Vector3[ClothHung.Rows * ClothHung.Columns];
        ClothHung.Lay(at, BroughtThings.ClothWide, BroughtThings.ClothLong, new Vector2(Mathf.Sin(toward * Mathf.Deg2Rad), Mathf.Cos(toward * Mathf.Deg2Rad)) * speed, 0.35f, seconds, tears);
        new Grown(r) { shown = GrownShown.Always }.Leaf(ClothHung.Across, ClothHung.Down, (i, j) => at[j * ClothHung.Columns + i], CityLooks.Indigo, CityLooks.Indigo);
    }

    static void Trunk(KitRecipe r) => TradeThings.Lay(r, WreckParts.Log(Haul.TimberRadius * 2f, Haul.TimberLength), Vector3.up * Haul.TimberRadius, Quaternion.Euler(0f, 90f, 0f), CityLooks.Log);

    static void Flies(KitRecipe r, float rise, float string_, float size)
    {
        var way = new Vector3(0f, Mathf.Sin(rise * Mathf.Deg2Rad), Mathf.Cos(rise * Mathf.Deg2Rad));
        var kite = way * string_;
        BroughtThings.StringOf(r, Vector3.zero, kite);
        var made = TradeThings.New("the kite");
        BroughtThings.Kite(made, 1.3f);
        var mesh = KitMesh.Made();
        mesh.Add(made, Vector3.zero, Quaternion.identity);
        var tilt = Quaternion.Euler(rise - 34f, 0f, 0f);
        foreach (var s in mesh.skins)
        {
            var skin = new Grown(r) { shown = GrownShown.Always }.Of(s.look);
            int from = skin.vertices.Count;
            foreach (var v in s.vertices) skin.vertices.Add(kite + tilt * (v * size));
            foreach (var v in s.normals) skin.normals.Add(tilt * v);
            foreach (int t in s.triangles) skin.triangles.Add(from + t);
        }
    }

    static int hung;

    static KitRecipe Thing(string what)
    {
        var made = TradeThings.New(what);
        switch (what)
        {
            case "fish": BroughtThings.Fish(made, Vector3.up * 0.05f, Quaternion.Euler(0f, 74f, 0f), hung++); break;
            case "nut": BroughtThings.Nut(made, Vector3.zero, Quaternion.Euler(38f, 20f, 58f), TradeThings.NutSize); break;
            case "salt": BroughtThings.SaltCake(made, Vector3.down * 0.045f, Quaternion.identity); break;
            case "reel": TradeThings.Lay(made, CarriedParts.KiteReel(), Vector3.zero, Quaternion.identity); break;
            case "lamp": Lamp(made); break;
            default: throw new ArgumentException("no hand holds a " + what);
        }
        return made;
    }

    static void Lamp(KitRecipe r)
    {
        void Piece(PartsMesh.Piece p, string look, Vector3 at, Quaternion turn)
        {
            var skin = new Grown(r) { shown = GrownShown.Always }.Of(look);
            int from = skin.vertices.Count;
            var low = Vector3.down * LidLampShape.RingAt;
            skin.vertices.AddRange(p.vertices.Select(v => low + at + turn * v));
            skin.normals.AddRange(p.normals.Select(v => turn * v));
            skin.triangles.AddRange(p.triangles.Select(t => from + t));
        }
        Piece(LidLampShape.Clay(), CityLooks.Clay, Vector3.zero, Quaternion.identity);
        Piece(LidLampShape.Pane(), CityLooks.LampPanes, Vector3.zero, Quaternion.identity);
        Piece(LidLampShape.Hood(), CityLooks.Clay, LidLampShape.LidAt(1f), LidLampShape.LidTurn(1f));
    }

    static void Hands(Drawn d, string[] w, Vector3 at, float yaw, string clothes)
    {
        bool own = w[0] == "hands";
        var held = w[2].Split(',');
        var n = w.Length > 3 ? Numbers(w[3]) : new[] { 0.5f, -0.3f, 0.17f };
        var bodies = Of(clothes);
        string model = w.Length > 4 ? w[4] : clothes == "PeakFolk" ? "peak-kite-maker" : "hollow-lake-hand";
        var row = bodies.rows.Model(model);
        var pose = Acting().Lay(new PersonPose(bodies.frames[model]), PersonActs.Of("listening, standing"), 0f);
        var turn = Quaternion.Euler(0f, yaw, 0f);
        for (int side = 0; side < 2; side++)
        {
            float s = side == 0 ? -1f : 1f;
            if (held[side] == "none") continue;
            bool open = held[side] == "open";
            var palm = pose.EyesAt + new Vector3(n[2] * s, n[1], n[0]);
            Vector3 fingers = open ? new Vector3(-0.1f * s, 0.1f, 1f) : new Vector3(-0.5f * s, 0.15f, 0.85f), faces = open ? new Vector3(-0.15f * s, 1f, 0f) : new Vector3(-0.85f * s, 0.1f, -0.5f);
            PersonHands.Put(pose, side, palm, fingers.normalized, faces.normalized, open ? 0.05f : 0.7f);
            if (!open) Lay(d, Thing(held[side]), at + turn * (pose.PalmAt(side) + faces.normalized * 0.04f), turn);
        }
        var shape = new PersonShape(model, File.ReadAllBytes(Path.Combine(bodies.folder, "near-" + model + ".bytes")));
        var laid = shape.Laid(pose, (Vector3[])shape.points.Clone());
        var ways = shape.CornerNormals(laid);
        for (int f = 0; f < shape.Triangles; f++)
        {
            Vector3 P(int k) => laid[shape.corners[f * 3 + k]];
            if (own && !Enumerable.Range(0, 3).All(k => AnArm(held, shape.bones[shape.corners[f * 3 + k] * 4]))) continue;
            var c = bodies.rows.Recoloured(row, shape.parts[f], shape.colours[f]);
            for (int k = 0; k < 3; k++) d.people.Add((at + turn * P(k), turn * ways[f * 3 + k], c));
        }
        var eye = at + turn * pose.EyesAt;
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: the eye {1:0.00},{2:0.00},{3:0.00}", w[0], eye.x, eye.y, eye.z));
    }

    static readonly HashSet<int>[] arms = { ArmOf(0), ArmOf(1) };

    static HashSet<int> ArmOf(int side)
    {
        string called = side == 0 ? "Left" : "Right";
        return new HashSet<int>(Enumerable.Range(0, PersonBones.Count).Where(b => b == PersonBones.LowerArm(side) || b == PersonBones.Hand(side) || b >= PersonBones.FirstFinger && PersonBones.Names[b].StartsWith(called)));
    }

    static bool AnArm(string[] held, int bone) => held[0] != "none" && arms[0].Contains(bone) || held[1] != "none" && arms[1].Contains(bone);
}
