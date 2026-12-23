// Purses, open palms and chests of coins laid into the bench's scene of the home village (`--trade purse:<sum>:<x>/<z>/<turn>[:<who>[:own]]`, and so palm, token, pays, chest, shut; #1563, #1567) by the game's own plain code (PurseThings, PersonHands), on a body of the people's own (PersonFrame, PersonShape): `purse` stands somebody at the scene's `at` with it at the hip, `palm` with the same open in the right hand, `token` and `pays` as a villager holds them out, `chest` sets the crew's chest there with its lid up; the bench prints where the eye of whoever holds it is, so a view can be taken from it.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class PurseScene
{
    public static bool Is(string word) => word.StartsWith("purse:") || word.StartsWith("palm:") || word.StartsWith("chest:") || word.StartsWith("shut:") || word.StartsWith("token:") || word.StartsWith("pays:");

    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Of(string word)
    {
        var w = word.Split(':');
        var n = Array.ConvertAll(w[2].Split('/'), s => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture));
        int sum = int.Parse(w[1]);
        var plan = HomeVillageMade.Plan;
        var at = new Vector3(n[0], plan.Ground(new Vector2(n[0], n[1])), n[1]);
        float turn = n[2];
        var r = TradeThings.New(word);
        if (w[0] is "chest" or "shut")
        {
            PurseThings.Chest(r, sum, w[0] == "chest", CityLooks.WornPlank, CityLooks.Drift);
            yield return (r, at, turn);
            yield break;
        }
        var row = PersonKin.Named(FolkLaid.Rows, w.Length > 3 ? w[3] : "ten Fisher");
        var frame = FolkLaid.Frames[row.model];
        var acting = new PersonActing(FolkLaid.Moves());
        var pose = acting.Lay(new PersonPose(frame), PersonActs.Of(w[0] is "token" or "pays" ? "holding it out, standing" : "listening, standing"), 0f);
        var palmAt = pose.EyesAt + OpenPalm.FromEyes;
        var palmUp = OpenPalm.Up(w.Length > 4 ? 50f : 0f, Vector3.forward);
        if (w[0] == "palm") PersonHands.Put(pose, 1, palmAt, OpenPalm.Fingers(1, Quaternion.identity, palmUp), palmUp, 0.1f);
        else if (w[0] == "purse") PersonHands.Put(pose, 1, pose.at[PersonBones.Hips] + new Vector3(0.37f, -0.12f, 0.02f), new Vector3(0f, -1f, 0.15f), new Vector3(-1f, 0f, 0f), 0.3f);
        Body(r, row, pose, w.Length > 4);
        if (w[0] == "purse") Hung(r, sum, pose, w.Length > 4);
        else
        {
            var hand = pose.whole[PersonBones.Hand(1)];
            var up = (hand * frame.faces[1]).normalized;
            var along = Vector3.ProjectOnPlane(hand * frame.points[1], up).normalized;
            var over = pose.PalmAt(1) + up * PurseThings.OverPalm;
            if (w[0] == "token") Token(r, over, Quaternion.LookRotation(-along, up));
            else Laid(r, sum, over, Quaternion.LookRotation(along, up));
        }
        var eye = at + Quaternion.Euler(0f, turn, 0f) * pose.EyesAt;
        Console.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}: the eye {1:0.000},{2:0.000},{3:0.000} (up {4:0.000}), the palm {5}, hips {6}", word, eye.x, eye.y, eye.z, eye.y - at.y, at + Quaternion.Euler(0f, turn, 0f) * pose.PalmAt(1), pose.at[PersonBones.Hips]));
        yield return (r, at, turn);
    }

    static void Hung(KitRecipe r, int sum, PersonPose pose, bool own)
    {
        var bag = TradeThings.New("purse");
        PurseThings.Purse(bag, PurseThings.Fill(sum));
        Into(r, bag, pose.at[PersonBones.Hips] + (own ? PurseThings.OwnAtHip : PurseThings.AtHip), Quaternion.Euler(0f, 40f, 0f));
    }

    static void Laid(KitRecipe r, int sum, Vector3 at, Quaternion turn)
    {
        var coins = TradeThings.New("palm");
        PurseThings.Palm(coins, sum);
        Into(r, coins, at, turn);
    }

    static void Token(KitRecipe r, Vector3 at, Quaternion turn)
    {
        var ask = new Ask { id = "hand/0/5", archetype = "hand", giver = HomeSea.Home, until = 3000.0 };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = HomeSea.Home, need = 2 });
        ask.reward.coins = 16;
        var token = TradeThings.New("token");
        TradeThings.InAPalm(token, new AskToken(ask, 0.0));
        Into(r, token, at, turn);
    }

    static void Into(KitRecipe to, KitRecipe from, Vector3 at, Quaternion turn)
    {
        var mesh = KitMesh.Made();
        mesh.Add(from, at, turn);
        foreach (var s in mesh.skins)
        {
            var skin = new Grown(to) { shown = GrownShown.Always }.Of(s.look);
            int first = skin.vertices.Count;
            skin.vertices.AddRange(s.vertices);
            skin.normals.AddRange(s.normals);
            foreach (int t in s.triangles) skin.triangles.Add(first + t);
        }
    }

    static void Body(KitRecipe r, PersonRow row, PersonPose pose, bool own)
    {
        string folder = Environment.GetEnvironmentVariable("BENCH_PEOPLE");
        var shape = new PersonShape(row.model, File.ReadAllBytes(Path.Combine(folder, row.model + ".bytes")));
        var laid = shape.Laid(pose, (Vector3[])shape.points.Clone());
        var normals = shape.CornerNormals(laid);
        float neck = pose.at[PersonBones.Neck].y - 0.03f;
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            Vector3 P(int k) => laid[shape.corners[f * 3 + k]];
            if (own && P(0).y > neck) continue;
            Color32 c = FolkLaid.Rows.Recoloured(row, shape.parts[f], shape.colours[f]);
            string look = Nearest(c);
            var skin = new Grown(r) { shown = GrownShown.Always }.Of(look);
            int at = skin.vertices.Count;
            for (int k = 0; k < 3; k++)
            {
                skin.vertices.Add(P(k));
                skin.normals.Add(normals[f * 3 + k]);
                skin.triangles.Add(at + k);
            }
        }
    }

    static readonly Dictionary<Color32, string> known = new();
    static readonly string[] Among = { CityLooks.HullBrown, CityLooks.OldBone, CityLooks.Linen, CityLooks.Indigo, CityLooks.Madder, CityLooks.Saffron, CityLooks.DarkWood, CityLooks.Russet, CityLooks.OchreBoard, CityLooks.Soot, CityLooks.Drift };

    static string Nearest(Color32 c)
    {
        if (known.TryGetValue(c, out var look)) return look;
        float least = float.PositiveInfinity;
        foreach (string l in Among)
        {
            var o = KitMesh.ColourOf(l);
            float off = (o.r - c.r / 255f) * (o.r - c.r / 255f) + (o.g - c.g / 255f) * (o.g - c.g / 255f) + (o.b - c.b / 255f) * (o.b - c.b / 255f);
            if (off < least) (least, look) = (off, l);
        }
        return known[c] = look;
    }
}
