using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// What stands on the made starting cay for the sea bench (--beach cay): its recipes (CayWreck, CayCamp, CayShore) in their looks' plain colours, its terns, the raft's frame, logs and mast at a stage of the building (woken, building, afloat; and with -first-lamp the lamp on its stick at the camp, in a friend's hand by the frame or on the raft's pole; bare: only the spar with its strip of cloth, for the page whose hands carry the parts), and over the water the home island, coarse, with its palms as plain shapes and its smoke as one sheet turned to the eye. The game draws the same recipes by the kit's shader and the raft by its own parts.
public static class CayLand
{
    public enum LampAt { Nowhere, OnItsStick, ByTheFrame, OnTheRaft }

    public static LampAt Lamp;
    public static Vector3 LampStands;

    public delegate void Lay(IReadOnlyList<Vector3> verts, IReadOnlyList<Vector3> normals, Func<int, Color> colour, IEnumerable<int> tris, Vector3 at, float kind);

    public static (int triangles, string words) Stand(IslandPlan plan, Func<Vector2, float> high, int seed, string stage, Vector2 eye, Lay lay)
    {
        var cay = plan.cay;
        var words = new List<string>();
        int all = 0;
        void Recipe(string name, CayLaid c)
        {
            int n = 0;
            foreach (var skin in c.recipe.grown)
            {
                if (!skin.Drawn(false)) continue;
                var colour = KitMesh.ColourOf(skin.look).linear;
                lay(skin.vertices, skin.normals, _ => colour, skin.triangles, Vector3.zero, 3f);
                n += skin.triangles.Count / 3;
            }
            words.Add($"{name} {n}");
            all += n;
        }
        Recipe("wreck", CayWreck.Hull(cay, high, seed));
        Recipe("rag", CayWreck.Rag(cay, high, seed));
        Recipe("camp", CayCamp.Lay(cay, PalmGroves.Place(plan, seed)[^1], high, seed));
        void TheLamp(Vector3 at)
        {
            LampStands = at;
            foreach (var (look, piece) in RaftMadeLamp.Hung(new RaftDressed()).skins)
            {
                var colour = KitMesh.ColourOf(look).linear;
                lay(piece.vertices.ConvertAll(v => v - RaftMade.LampAt), piece.normals, _ => colour, piece.triangles, at, 3f);
            }
        }
        if (Lamp != LampAt.Nowhere)
        {
            var hangs = FirstLamp.PlaceOn(plan) - new Vector3(plan.centre.x, 0f, plan.centre.y);
            Recipe("lamp's stick", CayCamp.TheLampsStick(cay, hangs, high, seed));
            if (Lamp == LampAt.OnItsStick) TheLamp(hangs);
        }
        Recipe("shore", CayShore.Lay(cay, high, seed));
        Recipe("strewn", CayShore.Strewn(cay, high, seed));
        var maker = new CayLaid(cay, high, seed);
        Recipe("crab", CayShore.Crab(cay, high, seed, CayShore.CrabAt(maker), Quaternion.Euler(0f, cay.Bearing(150f), 0f)));
        void Parts(List<BuiltParts.Part> parts, Vector3 at, Quaternion turn)
        {
            foreach (var (key, piece) in PartsMesh.Build(parts))
            {
                var colour = KitPalette.SwatchOf(key.look).colour.linear;
                if (key.look == KitLook.Log) colour = new Color(0.2f, 0.145f, 0.095f);
                lay(piece.vertices.ConvertAll(v => turn * v), piece.normals.ConvertAll(v => turn * v), _ => colour, piece.triangles, at, 3f);
            }
        }
        const float thick = 0.4f, length = 4f;
        var way = new Vector3(cay.ahead.x, 0f, cay.ahead.y);
        var siteAt = plan.dockFrom - plan.centre;
        var turned = Quaternion.LookRotation(way, Vector3.up);
        bool afloat = stage == "afloat";
        var site = new Vector3(siteAt.x, 0.02f, siteAt.y) + (afloat ? way * 7f + Vector3.up * 0.1f : Vector3.zero);
        if (stage == "halfway")
        {
            afloat = true;
            var there = cay.Local(new Vector2(4f, 330f));
            site = new Vector3(there.x, 0.12f, there.y);
        }
        bool bare = stage == "bare";
        int have = bare ? 0 : stage == "woken" ? 2 : stage == "building" ? 4 : 6;
        if (Lamp == LampAt.ByTheFrame)
        {
            var friend = PersonBody.Posed(new PlacePerson(maker.On(1.75f, 31.2f), cay.Bearing(-62f), PlacePose.Stand, 3));
            var facing = Quaternion.Euler(0f, friend.yaw, 0f);
            friend.handRight = friend.hips + facing * new Vector3(0.24f, 0.24f, 0.36f);
            friend.headYaw = 0f;
            friend.headPitch = 14f;
            foreach (var skin in friend.Build().all.Values) lay(skin.vertices, skin.normals, _ => skin.colour.linear, skin.triangles, Vector3.zero, 2f);
            TheLamp(friend.handRight + Vector3.down * FirstLamp.High);
        }
        if (Lamp == LampAt.OnTheRaft)
        {
            var pole = new RaftSkins();
            RaftMadeLamp.Pole(pole);
            foreach (var (look, piece) in pole.skins)
            {
                var colour = KitMesh.ColourOf(look).linear;
                lay(piece.vertices.ConvertAll(v => turned * v), piece.normals.ConvertAll(v => turned * v), _ => colour, piece.triangles, site, 3f);
            }
            TheLamp(site + turned * RaftMade.LampAt);
        }
        int[] order = { 0, 5, 1, 4, 2, 3 };
        for (int i = 0; i < have; i++) Parts(WreckParts.Log(thick, length), site + turned * new Vector3((order[i] - 2.5f) * thick, 0f, 0f), turned);
        foreach (float z in bare ? new float[0] : new[] { -0.3f * length, 0.3f * length })
        {
            Parts(WreckParts.Log(0.13f, thick * 6f + 0.35f), site + turned * new Vector3(0f, thick * 0.55f, z), turned * Quaternion.Euler(0f, 90f, 0f));
            foreach (int outer in new[] { 0, 5 })
            {
                float x = (outer - 2.5f) * thick;
                Parts(WreckParts.CrossLashing(new Vector3(x, thick * 0.55f, z), 0.13f, new Vector3(x, 0f, z), thick), site, turned);
            }
        }
        for (int i = Mathf.Max(0, have - 2); !bare && i < CayPlan.LogsLie.Length; i++)
        {
            var s = CayPlan.LogsLie[i];
            var dry = cay.Dry(s, high);
            var at = maker.On(dry.x, dry.y, thick * 0.42f);
            Parts(WreckParts.Log(thick, length), at, maker.Lies(at, s.turn));
        }
        if (!afloat && !bare)
        {
            var dry = cay.Dry(CayPlan.MastLies, high);
            var at = maker.On(dry.x, dry.y, 0.14f);
            Parts(WreckParts.RolledSail(0.11f, 0.26f, 2.2f, 0.5f), at, maker.Lies(at, CayPlan.MastLies.turn));
        }
        else if (afloat)
        {
            Parts(WreckParts.Log(0.12f, 3.6f), site + turned * new Vector3(0f, 2f, 0.3f), turned * Quaternion.Euler(-90f, 0f, 0f));
            var sail = new CayLaid(cay, high, seed);
            foreach (bool back in new[] { false, true })
                sail.g.Sheet(10, 10, (i, j) =>
                {
                    float x = i / 10f, y = j / 10f;
                    return site + turned * new Vector3(Mathf.Lerp(-1.35f, 1.35f, x), 3.52f - 2.3f * y, 0.42f + 0.55f * Mathf.Sin(Mathf.PI * x) * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.15f + y)) - (back ? 0.02f : 0f));
                }, (i, _) => i is 3 or 6 ? CityLooks.TanSail : CityLooks.SailLook, false, back);
            Recipe("sail", sail);
            Parts(WreckParts.Log(0.09f, 3f), site + turned * new Vector3(0f, 3.6f, 0.38f), turned * Quaternion.Euler(0f, 90f, 0f));
        }
        if (!afloat)
        {
            var post = maker.On(2.6f, 28.4f);
            Parts(WreckParts.Log(0.09f, 3.6f), post + Vector3.up * 1.6f, Quaternion.LookRotation(Vector3.up, way) * Quaternion.Euler(0f, 0f, 4f));
            Parts(CarriedParts.ClothStrip(new Vector3(0.9f, 0.5f, 0.02f)), post + Vector3.up * 3f - turned * Vector3.right * 0.45f, turned);
        }
        if (afloat)
        {
            void Person(int number, float x, float z, float turn, PlacePose pose)
            {
                var skins = PersonBody.Drawn(new PlacePerson(site + turned * new Vector3(x, thick * 0.5f, z), cay.Bearing(turn), pose, number), new PersonSkins());
                foreach (var skin in skins.all.Values) lay(skin.vertices, skin.normals, _ => skin.colour.linear, skin.triangles, Vector3.zero, 2f);
            }
            if (stage == "afloat")
            {
                Person(3, 0.25f, -1.35f, 0f, PlacePose.Stand);
                Person(8, -0.75f, -0.5f, 35f, PlacePose.Sit);
            }
        }
        Terns(cay, high, seed, lay);
        Home(plan, seed, lay);
        return (all, string.Join(", ", words));
    }

    static void Terns(CayPlan cay, Func<Vector2, float> high, int seed, Lay lay)
    {
        var birds = CayTerns.Of(cay, high, seed);
        foreach (var skin in CayTerns.Sitting().recipe.grown)
        {
            var colour = KitMesh.ColourOf(skin.look).linear;
            foreach (var b in birds)
            {
                var turn = Quaternion.Euler(0f, b.turn, 0f);
                lay(skin.vertices.ConvertAll(v => turn * v), skin.normals.ConvertAll(v => turn * v), _ => colour, skin.triangles, b.at, 3f);
            }
        }
    }

    static void Home(IslandPlan plan, int seed, Lay lay)
    {
        var home = IslandPlan.Home(seed);
        float step = 6f;
        int n = Mathf.CeilToInt(2f * home.half / step) + 1;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colours = new List<Color>();
        var tris = new List<int>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var at = home.centre + new Vector2(-home.half + i * step, -home.half + j * step);
                float h = home.Height(at), dx = home.Height(at + Vector2.right * step) - h, dz = home.Height(at + Vector2.up * step) - h;
                var up = new Vector3(-dx, step, -dz).normalized;
                float green = Mathf.Clamp01((h - 2.2f) / 2f) * Mathf.Clamp01((up.y - 0.55f) / 0.2f), n1 = IslandPlan.Noise(at * 0.03f) + 0.5f;
                verts.Add(new Vector3(at.x - plan.centre.x, h, at.y - plan.centre.y));
                normals.Add(up);
                colours.Add(Color.Lerp(h < 3f ? new Color(0.62f, 0.5f, 0.33f) : new Color(0.2f, 0.17f, 0.14f), Color.Lerp(new Color(0.06f, 0.12f, 0.03f), new Color(0.12f, 0.17f, 0.05f), n1), green));
            }
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                if (verts[k].y < 0f && verts[k + 1].y < 0f && verts[k + n].y < 0f) continue;
                tris.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        lay(verts, normals, k => colours[k], tris, Vector3.zero, 2f);
        foreach (var palm in PalmGroves.Place(home, seed))
        {
            var m = PalmShape.Build(PalmPlan.Seed(seed, palm.shape), PalmPlan.Height(palm.shape), PalmShape.Detail.Distant);
            var q = Quaternion.Euler(0f, palm.turn, 0f);
            var foot = new Vector3(home.centre.x - plan.centre.x + palm.at.x, palm.at.y, home.centre.y - plan.centre.y + palm.at.z);
            var v = m.vertices.ConvertAll(p => q * p * palm.size);
            var nn = new List<Vector3>();
            foreach (var x in m.normals) nn.Add(q * x);
            lay(v, nn, _ => new Color(0.17f, 0.135f, 0.1f), m.triangles[0], foot, 2f);
            lay(v, nn, k => FrondPlan.Colour(FrondPlan.AgeOf(m.uv[k].x), m.uv[k].y).linear, m.triangles[1], foot, 1f);
        }
    }

    public static Vector3 SmokeFoot(int seed)
    {
        var home = IslandPlan.Home(seed);
        return new Vector3(home.village.x, home.Height(home.village) + 1f, home.village.y);
    }
}
