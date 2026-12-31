// The ship made as a home as one thing for the bench to picture, in her own frame (x to starboard, z forward, y up from her gunwale's middle): ShipMade's pieces laid as the look lays them (her yards braced about their masts), afloat on calm water with a raft beside her, at a pier with her gangway down or under way, or on her slip in a yard; and the people about her (the bench's one person). With the word played she is as the game draws her (ShipLaid): the rooms the eye sees and the dark in the others' ways, her lighter shape past 40 m, and her sails the game's own cloth with its painted picture. Stand-ins, no game code: the raft, the pier, the yard's ground and hills, the foam.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class ShipScene : IScene
{
    readonly Dictionary<string, Scene.Plain> plain = new();
    public List<KitMesh> Built { get; } = new();
    public Vector3 Lo { get; private set; } = new(-14f, -7f, -18f);
    public Vector3 Hi { get; private set; } = new(14f, 21f, 22f);
    public List<(Vector3 at, float reach)> Canopies { get; } = new();
    public List<(Vector3 at, float size, string look)> Lamps { get; } = new();
    public IEnumerable<Scene.Plain> Plains => along != null ? plain.Values.Concat(along.laid.frames) : folk == null ? plain.Values : plain.Values.Concat(folk.laid.frames);
    public float? Mirror { get; }
    public string Said { get; private set; }

    readonly ShipDress d = new() { braced = 22f };
    readonly HashSet<string> with;

    const float SeatHigh = 0.44f;

    public static readonly PlaceGlow[] Glows = { new(CityLooks.WarmPane, 0.42f), new(CityLooks.SaltLamp, 0.4f), new(CityLooks.FireGlass, 0.55f), new(CityLooks.GrownLamp, 0.5f), new(CityLooks.OiledLamp, 0.5f), new(CityLooks.Ember, 0.75f) };

    public static bool Has(string key) => key.StartsWith("ship");

    readonly AboardScene folk;
    readonly ShipAlong along;

    public IEnumerable<(Vector3 at, float much, int frame)> Embers => folk == null ? Enumerable.Empty<(Vector3, float, int)>() : folk.embers;

    public Vector3 Rides(Vector3 p) => folk != null ? folk.Rides(p) : p;

    public ShipScene(string key, Vector3 eye, float hour = 12f, float[] seconds = null)
    {
        var words = key.Split('-').Skip(1).ToList();
        with = new HashSet<string>(words);
        foreach (string s in words)
            switch (s)
            {
                case "new": d.age = ShipAge.New; break;
                case "last": d.age = ShipAge.LastNight; break;
                case "keel": d.stage = ShipStage.Keel; break;
                case "ribs": d.stage = ShipStage.Ribs; break;
                case "planks": d.stage = ShipStage.Planks; break;
                case "masts": d.stage = ShipStage.DeckAndMasts; break;
                case "furled": d.sailsSet = false; break;
                case "oars": d.oarsOut = true; break;
                case "slung": d.hammocksSlung = true; break;
                case "square": d.braced = 0f; break;
                case "port": d.braced = -28f; break;
            }
        bool slip = with.Contains("slip");
        if (slip)
        {
            d.age = ShipAge.New;
            d.sailsSet = d.stage == ShipStage.SailsAndName;
            if (d.stage == ShipStage.SailsAndName) d.braced = 0f;
        }
        int outside = 0, inside = 0;
        if (with.Contains("played")) outside = Played(eye);
        else foreach (var p in ShipMade.Pieces(d))
        {
            outside += p.Triangles(false);
            inside += p.Triangles(true);
            var mesh = new KitMesh();
            if (p.turns)
            {
                var foot = new Vector3(0f, 0f, ShipPlan.Masts[p.mast].z);
                var turn = Quaternion.Euler(0f, Mathf.Clamp(d.braced, -53f, 53f), 0f);
                Lay(mesh, p.recipe, foot - turn * foot, turn);
            }
            else Lay(mesh, p.recipe, Vector3.zero, Quaternion.identity);
        }
        Said = $"ship: {outside} triangles outside, {inside} inside";
        if (slip)
        {
            var mesh = new KitMesh();
            Lay(mesh, ShipMadeSlip.Laid(d), Vector3.zero, Quaternion.identity);
            Yard();
            Lo = new Vector3(-26f, -7f, -30f);
            Hi = new Vector3(26f, 22f, 30f);
        }
        else
        {
            Mirror = ShipPlan.Waterline;
            Sea(eye);
            Glazed();
            if (with.Contains("way")) Wake();
            if (with.Contains("raft")) Raft(RaftAt, 24f);
            if (with.Contains("pier")) Pier();
        }
        if (AboardScene.Moment(words) == null) foreach (string s in words) People(s);
        Peopled();
        if (ShipAlong.Moment(words) is { } sails)
        {
            along = new ShipAlong(sails);
            if (along.canoe is { } c) Lay(new KitMesh(), c.recipe, c.at, c.turn);
        }
        if (AboardScene.Moment(words) is not { } moment) return;
        if (moment == "pot") Lamps.RemoveAll(l => l.look is CityLooks.Ember or CityLooks.FireGlass);
        folk = new AboardScene(moment, hour, seconds ?? new[] { 0f }, eye);
        folk.Ground((look, colour) => Skin(look, "", colour, 0.05f));
        foreach (var m in Built) folk.Heel(m);
        for (int i = 0; i < Lamps.Count; i++) Lamps[i] = (folk.Rides(Lamps[i].at), Lamps[i].size, Lamps[i].look);
        Said += folk.Said;
    }

    int Played(Vector3 eye)
    {
        bool set = d.sailsSet, light = ShipRooms.Light(eye, false);
        d.sailsSet = d.oarsDrawn = false;
        d.played = true;
        var laid = ShipLaid.Of(d);
        int triangles = 0;
        foreach (var p in laid.parts)
        {
            if (p.sail && set || (p.room >= 0 ? p.shut == ShipRooms.Drawn(p.room, eye) : p.far != light)) continue;
            Built.Add(Turned(p.skins, p.turns ? ShipPlan.Masts[p.mast].z : 0f, p.turns ? d.braced : 0f));
            triangles += p.Triangles;
        }
        if (set) foreach (var m in ShipPlan.Masts) Built.Add(Turned(PaintedCloth(m), m.z, d.braced));
        foreach (var l in laid.lamps) Lamps.Add((l.at, l.size, l.look));
        return triangles;
    }

    static KitMesh Turned(IEnumerable<KitMesh.Skin> skins, float mast, float braced)
    {
        var mesh = new KitMesh();
        var foot = new Vector3(0f, 0f, mast);
        var turn = Quaternion.Euler(0f, braced, 0f);
        foreach (var k in skins)
        {
            var into = mesh.Of(k.look);
            foreach (var v in k.vertices) into.vertices.Add(foot + turn * (v - foot));
            foreach (var n in k.normals) into.normals.Add(turn * n);
            into.uvs.AddRange(k.uvs);
            into.triangles.AddRange(k.triangles);
        }
        return mesh;
    }

    List<KitMesh.Skin> PaintedCloth(ShipPlan.Mast m)
    {
        const int fine = 5;
        var points = new Vector3[SailShape.Points];
        SailShape.Shape(points, true, 0.75f, 0f, 0.4f, 3f, SailShape.ShipHang(new SailShape.Hang(), m, 1f, m.diameter * 0.225f), false, 0.6f);
        var square = Quaternion.Euler(0f, -90f, 0f);
        var faces = ShipSailPaint.Faces(d, m);
        faces.Reverse();
        var looks = new Dictionary<string, KitMesh.Skin>();
        int across = SailShape.Across * fine, up = SailShape.Up * fine;
        Vector3 At(int i, int j)
        {
            int a = Mathf.Min(i / fine, SailShape.Across - 1), b = Mathf.Min(j / fine, SailShape.Up - 1);
            float u = i / (float)fine - a, v = j / (float)fine - b;
            Vector3 P(int x, int y) => points[y * (SailShape.Across + 1) + x];
            return new Vector3(0f, 0f, m.z) + square * Vector3.Lerp(Vector3.Lerp(P(a, b), P(a + 1, b), u), Vector3.Lerp(P(a, b + 1), P(a + 1, b + 1), u), v);
        }
        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
        bool In(ShipSailPaint.Face f, Vector2 p)
        {
            float x = Cross(f.b - f.a, p - f.a), y = Cross(f.c - f.b, p - f.b), z = Cross(f.a - f.c, p - f.c);
            return x >= 0f && y >= 0f && z >= 0f || x <= 0f && y <= 0f && z <= 0f;
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                var uv = new Vector2((i + 0.5f) / across, (j + 0.5f) / up);
                var met = faces.Find(f => In(f, uv));
                string look = met.look ?? CityLooks.ShipCanvas;
                if (!looks.TryGetValue(look, out var k)) looks[look] = k = new KitMesh.Skin(look);
                Vector3 a = At(i, j), b = At(i + 1, j), c = At(i + 1, j + 1), e = At(i, j + 1), n = Vector3.Cross(b - a, e - a).normalized;
                foreach (float side in new[] { 1f, -1f })
                {
                    int first = k.vertices.Count;
                    k.vertices.AddRange(new[] { a, b, c, e });
                    for (int x = 0; x < 4; x++) k.normals.Add(n * side);
                    k.triangles.AddRange(side > 0f ? new[] { first, first + 1, first + 2, first, first + 2, first + 3 } : new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
                }
            }
        return looks.Values.ToList();
    }

    void Lay(KitMesh mesh, KitRecipe r, Vector3 corner, Quaternion turn)
    {
        mesh.Add(r, corner, turn);
        Built.Add(mesh);
        foreach (var g in r.glows) Lamps.Add((corner + turn * g.at, Mathf.Max(g.size.x, g.size.z), g.look));
    }

    void Glazed()
    {
        foreach (float x in new[] { -1.35f, -0.45f, 0.45f, 1.35f }) Lamps.Add((new Vector3(x, ShipPlan.MainDeck + 1.4f, ShipPlan.Stern - 0.7f), 0.12f, CityLooks.WarmPane));
    }

    Scene.Plain Skin(string look, string paint, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Scene.Plain { look = look, paint = paint, colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    void Sea(Vector3 eye)
    {
        var s = Skin("water", "", new Color(0.1f, 0.2f, 0.215f), 0.9f);
        float y = ShipPlan.Waterline;
        float Half(float z) => Mathf.Abs(z) >= 14f ? 0f : Mathf.Max(0f, HullPlan.HalfWidthAt(ShipPlan.Lines, z, y) - 0.05f);
        void Quad(float x0, float x1, float z0, float z1, float x2, float x3)
        {
            Vector3 a = new(x0, y, z0), b = new(x1, y, z0), c = new(x3, y, z1), e = new(x2, y, z1);
            s.Face(a, b, c, Vector3.up, Vector3.up, Vector3.up);
            s.Face(a, c, e, Vector3.up, Vector3.up, Vector3.up);
        }
        float[] outs = { 3f, 7f, 14f, 30f, 70f, 170f, 400f, 1450f };
        var along = new List<float>();
        for (float z = -14f; z <= 14.01f; z += 0.5f) along.Add(z);
        foreach (float f in outs.Skip(1)) along.AddRange(new[] { -14f - f, 14f + f });
        along.Sort();
        for (int i = 1; i < along.Count; i++)
        {
            float a = along[i - 1], b = along[i];
            for (int k = 0; k <= outs.Length; k++)
                foreach (float side in new[] { -1f, 1f })
                {
                    float In(float z) => k == 0 ? 0f : k == 1 ? Half(z) + 0f : Half(z) + outs[k - 2];
                    float Out(float z) => k == 0 ? 0f : Half(z) + outs[k - 1];
                    if (k == 0) continue;
                    Quad(side * In(a), side * Out(a), a, b, side * In(b), side * Out(b));
                }
        }
        foreach (var _ in s.vertices) s.own.Add(new Vector2(9f, 0f));
        Isle(new Vector3(-420f, y, 900f), 260f, 62f, 3);
        Isle(new Vector3(620f, y, 760f), 190f, 38f, 8);
        Isle(new Vector3(-900f, y, -500f), 240f, 45f, 5);
    }

    void Isle(Vector3 at, float wide, float high, int number)
    {
        var s = Skin("isle", "", new Color(0.3f, 0.34f, 0.24f), 0.05f);
        const int n = 40, rows = 8;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * i / n, t = j / (float)rows, q = 1f - t;
            float lump = 1f + 0.35f * Mathf.Sin(2f * a + number) + 0.2f * Mathf.Sin(5f * a + 2f * number) + 0.08f * Mathf.Sin(11f * a);
            return at + new Vector3(Mathf.Cos(a) * wide * q * lump, high * Mathf.Pow(t, 0.8f) * (0.85f + 0.25f * Mathf.Sin(3f * a + number + 4f * t)) - 0.5f, Mathf.Sin(a) * wide * 0.7f * q * lump);
        }
        for (int i = 0; i < n; i++)
            for (int j = 0; j < rows; j++)
            {
                Vector3 a = P(i, j), b = P((i + 1) % n, j), c = P((i + 1) % n, j + 1), e = P(i, j + 1), m = Vector3.Cross(e - a, b - a).normalized;
                if (m.y < 0f) m = -m;
                s.Face(a, b, c, m, m, m);
                s.Face(a, c, e, m, m, m);
            }
    }

    static float U(int a, int b) => 0.5f + 0.5f * KitNoise.Hash(a, b, 771);

    void Wake()
    {
        var foam = Skin("foam", "", new Color(0.78f, 0.83f, 0.82f), 0.1f, true);
        for (int k = 0; k < 5200; k++)
        {
            float side = k % 2 == 0 ? -1f : 1f, t = U(k, 1), z = Mathf.Lerp(13.6f, -46f, t * t * 0.6f + t * 0.4f), half = z > -14f ? HullPlan.HalfWidthAt(ShipPlan.Lines, z, ShipPlan.Waterline) : 0f;
            float spread = z > -14f ? 0.05f + Mathf.Max(0f, 13f - z) * 0.05f * U(k, 2) * U(k, 2) + 0.35f * U(k, 3) * U(k, 3) : 2.6f + (-14f - z) * 0.09f;
            float x = z > -14f ? side * (half + spread) : side * spread * Mathf.Sqrt(U(k, 2)), size = (0.06f + 0.2f * U(k, 4)) * (z > -14f ? 1f - 0.4f * t : 0.9f);
            if (z < -14f && U(k, 5) < (-14f - z) / 34f) continue;
            float a = 6.3f * U(k, 6), y = ShipPlan.Waterline + 0.02f + (z > 10f ? 0.22f * U(k, 7) * Mathf.Clamp01((z - 10f) / 3f) : 0f);
            var p = new Vector3(x, y, z);
            for (int i = 0; i < 4; i++)
            {
                Vector3 b = p + new Vector3(Mathf.Cos(a + 1.57f * i) * size, 0f, Mathf.Sin(a + 1.57f * i) * size * 1.7f), c = p + new Vector3(Mathf.Cos(a + 1.57f * (i + 1)) * size, 0f, Mathf.Sin(a + 1.57f * (i + 1)) * size * 1.7f);
                foam.Face(p, b, c, Vector3.up, Vector3.up, Vector3.up);
            }
        }
    }

    public static readonly Vector3 RaftAt = new(9.5f, ShipPlan.Waterline, 11.5f);

    void Raft(Vector3 at, float turned)
    {
        var w = new ShipWright("the raft");
        for (int k = 0; k < 6; k++) w.Spar(CityLooks.OldLog, new Vector3(-0.95f + 0.38f * k, 0.05f, -1.9f - 0.15f * (k % 3)), new Vector3(-0.95f + 0.38f * k, 0.05f, 1.9f + 0.2f * (k % 2)), 0.36f, 0.33f, 9);
        foreach (float z in new[] { -1.3f, 0f, 1.3f })
        {
            w.Spar(CityLooks.Log, new Vector3(-1.2f, 0.28f, z), new Vector3(1.2f, 0.28f, z), 0.14f, 0.13f, 7);
            for (int k = 0; k < 6; k++) RigShapes.Fender(w.g, new Vector3(-0.95f + 0.38f * k, 0.25f, z), Vector3.right, 0.09f, 0.022f, k);
        }
        w.Spar(CityLooks.Pole, new Vector3(1.05f, 0.45f, -1.7f), new Vector3(0.7f, 0.3f, 1.3f), 0.06f, 0.05f, 6);
        w.Box(CityLooks.Pole, new Vector3(0.68f, 0.29f, 1.6f), new Vector3(0.04f, 0.17f, 0.7f));
        ShipMadeThings.Bundle(w, new Vector3(-0.6f, 0.2f, -1.2f), 0.4f, CityLooks.TanSail, 20f);
        RigShapes.Coil(w.g, new Vector3(0.45f, 0.2f, -0.75f), 0.22f, 3, 0.05f);
        Lay(new KitMesh(), w.r, at, Quaternion.Euler(0f, turned, 0f));
    }

    void Pier()
    {
        var w = new ShipWright("the pier");
        float deck = ShipPlan.Waterline + 2f, x1 = -4.15f, x0 = -6.55f;
        for (int k = 0; k < 150; k++)
        {
            float z = -26f + 0.3f * k;
            w.Timber(k % 5 == 2 ? CityLooks.ShipTrodden : k % 7 == 3 ? CityLooks.OldPlank : CityLooks.ShipBoard, new Vector3(x0 - 0.08f * U(k, 11), deck - 0.03f, z), new Vector3(x1 + 0.08f * U(k, 12), deck - 0.03f, z), 0.28f, 0.06f, Vector3.up);
        }
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
        {
            w.Timber(CityLooks.ShipBeam, new Vector3(x, deck - 0.18f, -26f), new Vector3(x, deck - 0.18f, 19f), 0.2f, 0.24f, Vector3.up);
            for (float z = -24f; z < 19f; z += 3.5f) w.Spar(CityLooks.OldLog, new Vector3(x, deck - 3.6f, z), new Vector3(x, deck + (Mathf.RoundToInt(z) % 2 == 0 ? 0.75f : 0.05f), z), 0.3f, 0.27f, 8);
        }
        float zp = ShipPlan.GangwayPort;
        Vector3 foot = new(x1 - 0.35f, deck + 0.05f, zp), head = new(-(ShipParts.Half(zp) - 0.12f), ShipParts.SideTop(zp) + 0.09f, zp);
        for (int k = -1; k <= 1; k++) w.Timber(k == 0 ? CityLooks.ShipTrodden : CityLooks.ShipOakPale, foot + Vector3.forward * 0.26f * k, head + Vector3.forward * 0.26f * k, 0.25f, 0.06f, Vector3.up);
        for (int k = 1; k < 6; k++) w.Timber(CityLooks.ShipBeam, Vector3.Lerp(foot, head, k / 6f) + new Vector3(0f, 0.045f, -0.38f), Vector3.Lerp(foot, head, k / 6f) + new Vector3(0f, 0.045f, 0.38f), 0.05f, 0.03f, Vector3.up);
        RigShapes.Coil(w.g, new Vector3(-5.9f, deck, 6.6f), 0.4f, 5);
        RigShapes.Cask(w.g, new Vector3(-6.1f, deck, 0.3f), 0.85f, 0.3f, false, 0f, CityLooks.ShipOak);
        RigShapes.Cask(w.g, new Vector3(-6.05f, deck, -0.4f), 0.8f, 0.28f, false, 0f, CityLooks.ShipOakPale);
        ShipMadeThings.Crate(w, new Vector3(-6f, deck, 8f), new Vector3(0.8f, 0.6f, 0.6f), 12f);
        foreach (float z in new[] { 11.5f, -9.5f })
        {
            w.Rope(new Vector3(x1 - 0.2f, deck + 0.6f, z + 3f), new Vector3(-ShipParts.Half(Mathf.Clamp(z, -13f, 12f)) - 0.02f, ShipParts.SideTop(Mathf.Clamp(z, -13f, 12f)) - 0.1f, Mathf.Clamp(z, -13f, 12f)), 0.4f, 0.07f, 8);
        }
        Lay(new KitMesh(), w.r, Vector3.zero, Quaternion.identity);
    }

    void Yard()
    {
        float y = ShipMadeSlip.Ground;
        const float step = 0.4f;
        for (int i = -140; i < 140; i++)
            for (int j = -90; j < 140; j++)
            {
                float x = i * step, z = j * step, far = Mathf.Max(0f, Mathf.Abs(x) - 24f) + Mathf.Max(0f, z - 24f);
                float High(float px, float pz) => y + 0.05f * KitNoise.Noise(px * 0.7f, pz * 0.7f, 5) + 0.16f * Mathf.Max(0f, Mathf.Abs(px) - 22f + 3f * KitNoise.Noise(px * 0.1f, pz * 0.1f, 6)) + 0.12f * Mathf.Max(0f, pz - 24f) - Mathf.Max(0f, -pz - 19f) * 0.09f;
                float worn = Mathf.Abs(x) < 7f ? 1f : 0f, u = U(i * 211 + j, 21), chip = Mathf.Abs(x) < 10f && u > 0.86f ? 1f : 0f, green = Mathf.Clamp01(far * 0.16f + 0.5f * KitNoise.Noise(x * 0.2f, z * 0.2f, 7));
                var c = Color.Lerp(new Color(0.47f, 0.4f, 0.3f), new Color(0.34f, 0.38f, 0.2f), green);
                float tone = Mathf.Round((0.9f + 0.1f * u + 0.13f * chip + 0.12f * KitNoise.Noise(x * 0.5f, z * 0.5f, 8)) * 25f) / 25f;
                green = Mathf.Round(green * 5f) / 5f;
                c = Color.Lerp(new Color(0.47f, 0.4f, 0.3f), new Color(0.34f, 0.38f, 0.2f), green);
                var s = Skin($"earth {tone} {green}", "", new Color(c.r * tone, c.g * tone, c.b * tone), 0.05f);
                Vector3 P(float px, float pz) => new(px, High(px, pz), pz);
                Vector3 a = P(x, z), b = P(x + step, z), e = P(x + step, z + step), f = P(x, z + step), n = Vector3.Cross(f - a, b - a).normalized;
                s.Face(a, b, e, n, n, n);
                s.Face(a, e, f, n, n, n);
            }
        var water = Skin("far water", "", new Color(0.12f, 0.22f, 0.24f), 0.85f);
        Vector3 W(float px, float pz) => new(px, y - 0.75f, pz);
        water.Face(W(-1400f, -1400f), W(1400f, -1400f), W(1400f, -24f), Vector3.up, Vector3.up, Vector3.up);
        water.Face(W(-1400f, -1400f), W(1400f, -24f), W(-1400f, -24f), Vector3.up, Vector3.up, Vector3.up);
        Isle(new Vector3(120f, y, 260f), 160f, 34f, 4);
        Isle(new Vector3(-190f, y, 170f), 130f, 26f, 9);
        var w = new ShipWright("sheds");
        foreach (var (at, turn) in new[] { (new Vector3(17f, y, 11f), 78f), (new Vector3(-18f, y, -3f), -84f) })
        {
            var q = Quaternion.Euler(0f, turn, 0f);
            Vector3 P(float px, float py, float pz) => at + q * new Vector3(px, py, pz);
            for (int k = 0; k < 24; k++) w.Timber(k % 5 == 2 ? CityLooks.ShipBoard : CityLooks.OldPlank, P(-5.7f + 0.5f * k, 0f, 2.4f), P(-5.7f + 0.5f * k, 3f, 2.4f), 0.47f, 0.05f, q * Vector3.right);
            for (int k = 0; k < 5; k++) w.Spar(CityLooks.OldLog, P(-5.8f + 2.9f * k, 0f, -2.4f), P(-5.8f + 2.9f * k, 2.9f, -2.4f), 0.24f, 0.2f, 7);
            foreach (float s in new[] { -1f, 1f }) w.Flat(CityLooks.OldThatch, P(-6.4f, 2.7f, s * 3f), P(6.4f, 2.7f, s * 3f), P(6.4f, 4.9f, 0f), P(-6.4f, 4.9f, 0f), Vector3.up);
            foreach (float s in new[] { -1f, 1f }) w.Flat(CityLooks.Smoked, P(-6.4f, 2.68f, s * 3f), P(6.4f, 2.68f, s * 3f), P(6.4f, 4.88f, 0f), P(-6.4f, 4.88f, 0f), Vector3.down);
        }
        Lay(new KitMesh(), w.r, Vector3.zero, Quaternion.identity);
    }

    readonly List<PlacePerson> people = new();

    void Person(Vector3 foot, float facing, PlacePose pose, float tall = 1.7f, bool old = false) => people.Add(new PlacePerson(pose == PlacePose.Sit ? foot + Vector3.up * SeatHigh : foot, facing, pose, people.Count + 1, tall, null, old));

    void Peopled()
    {
        var made = new PersonSkins();
        foreach (var p in people) PersonBody.Drawn(p, made);
        foreach (var (look, k) in made.all) Skin(look, "", k.colour, 0.15f, true).Laid(k.vertices, k.normals, k.triangles);
    }

    void People(string set)
    {
        const float main = ShipPlan.MainDeck, low = ShipPlan.LowerDeck, wheel = ShipPlan.WheelDeck, fore = ShipPlan.ForeDeck;
        switch (set)
        {
            case "raft":
                Person(RaftAt + new Vector3(0.1f, 0.22f, 0.3f), -105f, PlacePose.Stand, 1.74f);
                break;
            case "crew":
                Person(ShipPlan.Helm, 0f, PlacePose.Work);
                Person(new Vector3(1.6f, main, 4.4f), 170f, PlacePose.Carry);
                Person(new Vector3(0.6f, main, 1.5f), 200f, PlacePose.Work);
                Person(new Vector3(0.9f, fore, 11.6f), 30f, PlacePose.Stand);
                Person(new Vector3(0.3f, ShipPlan.NestFloor, ShipPlan.MastForward + 0.65f), 10f, PlacePose.Stand);
                break;
            case "deckhands":
                Person(new Vector3(-1.35f, main, -0.2f), 165f, PlacePose.Carry);
                Person(new Vector3(-2.88f, main, -2.75f), 90f, PlacePose.Sit);
                Person(new Vector3(1.5f, main, -3.3f), 80f, PlacePose.Floor);
                Person(new Vector3(0.2f, main, 7.3f), 175f, PlacePose.Stand);
                break;
            case "pier":
                Person(new Vector3(-5.7f, ShipPlan.Waterline + 2f, 0.6f), 40f, PlacePose.Carry);
                Person(new Vector3(-1.5f, main, 0.9f), -60f, PlacePose.Stand);
                break;
            case "below":
                Person(new Vector3(1.05f, low, -7.3f), 110f, PlacePose.Work);
                Person(new Vector3(-1.45f, low, 2.5f), -90f, PlacePose.Floor);
                Person(new Vector3(-0.35f, low + 0.04f, 4.85f), 180f, PlacePose.Sit);
                Person(new Vector3(-2.05f, low + 0.02f, -1.05f), 90f, PlacePose.Sit);
                Person(new Vector3(2.0f, low + 0.02f, 3.4f), -90f, PlacePose.Sit);
                Person(new Vector3(1.2f, low, 1.8f), 20f, PlacePose.Carry);
                break;
            case "home":
                Person(new Vector3(0.12f, main + 0.02f, 11.35f), 0f, PlacePose.Sit);
                break;
            case "table":
                Person(new Vector3(0.82f, main, -11.9f), -90f, PlacePose.Sit);
                Person(new Vector3(-0.82f, main, -11.2f), 90f, PlacePose.Sit);
                Person(new Vector3(-0.82f, main, -12.0f), 90f, PlacePose.Sit);
                break;
            case "guests":
                foreach (var (x, y, z, f, how) in new[] { (0.95f, main, 2.75f, 215f, PlacePose.Floor), (-0.9f, main, 2.9f, 140f, PlacePose.Floor), (-1.0f, main, 1.6f, 60f, PlacePose.Floor), (0.35f, main, 3.35f, 185f, PlacePose.Floor), (1.45f, main, 2.2f, 265f, PlacePose.Floor), (-1.4f, main, 5.2f, 200f, PlacePose.Stand), (1.5f, main, 4.6f, 230f, PlacePose.Stand), (-1.7f, main, 3.7f, 150f, PlacePose.Stand), (-1.5f, main, -2.4f, 90f, PlacePose.Stand), (-1.3f, main, -3.4f, 20f, PlacePose.Carry), (0f, wheel, -8.95f, 0f, PlacePose.Stand), (0.9f, fore, 8.8f, 180f, PlacePose.Stand) })
                    Person(new Vector3(x, y, z), f, how, people.Count % 4 == 1 ? 1.15f : 1.68f, people.Count % 5 == 3);
                break;
            case "guestsbelow":
                foreach (var (x, z, f, how) in new[] { (1.2f, -4.4f, -90f, PlacePose.Floor), (-1.25f, -2.9f, 90f, PlacePose.Floor), (-1.2f, 0.3f, 60f, PlacePose.Floor), (1.25f, 0.4f, -60f, PlacePose.Floor), (0.9f, -7.2f, 110f, PlacePose.Work) })
                    Person(new Vector3(x, low, z), f, how, people.Count % 3 == 1 ? 1.1f : 1.66f, people.Count % 4 == 3);
                break;
            case "wrights":
                float y0 = ShipMadeSlip.Ground;
                Person(new Vector3(-3.4f, y0, 8.2f), 60f, PlacePose.Work);
                Person(new Vector3(-6.9f, y0, -2.2f), -90f, PlacePose.Work);
                Person(new Vector3(4.2f, y0, 13f), -120f, PlacePose.Stand);
                Person(new Vector3(6.4f, y0, 2f), 0f, PlacePose.Carry);
                if (d.stage == ShipStage.Planks) foreach (float z in new[] { 5f, -1f, 7.4f }) Person(new Vector3(-4.85f, y0 + 4.02f, z), 90f, PlacePose.Work);
                if (d.stage == ShipStage.Ribs) foreach (float z in new[] { 5f, -4f }) Person(new Vector3(-4.85f, y0 + 1.97f, z), 90f, PlacePose.Work);
                break;
        }
    }
}
