using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The grain of the kit's plain looks (#1709): which shared looks are wood, cut stone, plaster, bone, straw, turf, cloth or hide (a town's own look says it in the catalogue, CityLook.Grained), and how a town's finished shapes are laid with that stuff's painting (GrainPaint), each evened to the colour its look is seen in, so nothing changes its colour. It is laid last, on shapes already thinned, so it asks for no triangle: triangles that share corners and face one way are one patch, laid by the metre in the patch's own plane, wood and bone along its length, straw and turf down its slope, plaster by where it stands so it runs on from wall to wall, a cut stone from a place of its own on the painting, a flame from its foot to its tip, dressed blocks, a ridge's straw and a window's panes fitted whole to the face they are on (Fitted, so many a metre). A corner two patches share is parted. What stands farther off keeps the plain colour (Plain names it), but a cliff's beds, which a crowded view would else bring near without them.
public enum GrainWay { Along, Down, Standing, Own, Rising, Fitted }

public sealed class KitStuff
{
    public readonly string name;
    public readonly GrainWay way;
    public readonly float across, up;
    public readonly int rows, columns, width, height;
    public readonly bool runsOn;
    readonly Lazy<Color[]> tones;

    public KitStuff(string name, GrainWay way, float across, float up, int rows, int width, int height, Func<float, float, Color> tone, int columns = 0, bool runsOn = false)
    {
        this.runsOn = runsOn;
        this.columns = columns;
        this.name = name;
        this.way = way;
        this.across = across;
        this.up = up;
        this.rows = rows;
        this.width = width;
        this.height = height;
        tones = new Lazy<Color[]>(() =>
        {
            var all = new Color[width * height];
            LowWork.For(0, height, y =>
            {
                for (int x = 0; x < width; x++) all[y * width + x] = tone((x + 0.5f) / width, (y + 0.5f) / height);
            });
            return all;
        });
    }

    public Color Tone(float u, float v) => tones.Value[Mathf.Clamp((int)(v * height), 0, height - 1) * width + Mathf.Clamp((int)(u * width), 0, width - 1)];
}

public static class KitGrain
{
    public const float SeenTo = 55f;

    static readonly Dictionary<string, KitStuff> stuffs = Table();

    static Dictionary<string, KitStuff> Table()
    {
        var all = new Dictionary<string, KitStuff>();
        void Are(KitStuff stuff, params string[] looks)
        {
            foreach (string l in looks) all[l] = stuff;
        }
        Are(GrainPaint.Timber, CityLooks.OldPlank, CityLooks.WornPlank, CityLooks.FreshPlank, CityLooks.WhiteBoard, CityLooks.BlueBoard, CityLooks.GreenBoard, CityLooks.RustBoard, CityLooks.GoldBoard, CityLooks.DarkWood, CityLooks.HullOldTar, CityLooks.HullBrown, CityLooks.HullBleached, CityLooks.TroddenPlank, CityLooks.AgedOak, CityLooks.RoughOak);
        Are(GrainPaint.Bark, CityLooks.OldLog, CityLooks.GreyLog, CityLooks.Log);
        Are(GrainPaint.Stone, CityLooks.CliffDeep, CityLooks.CliffBare, CityLooks.CliffStreak, CityLooks.AshStone, CityLooks.Dulled, CityLooks.Rubble, CityLooks.ChalkStep);
        Are(TownWallPaint.Knapped, CityLooks.Knapped, CityLooks.KnappedDark);
        Are(TownWallPaint.FieldFlint, CityLooks.KnappedPale);
        Are(TownWallPaint.Blocks, CityLooks.ChalkBlocks);
        Are(TownWallPaint.Boulders, CityLooks.SarsenFoot);
        Are(TownWallPaint.Combed, CityLooks.CombedNew, CityLooks.Combed, CityLooks.CombedOld);
        Are(TownWallPaint.Ridge, CityLooks.RidgeStraw);
        Are(TownWallPaint.Panes, CityLooks.LeadedPane);
        Are(GrainPaint.Cloth, CityLooks.DyedCloth);
        Are(TownWallPaint.Combed, CityLooks.BushMat);
        Are(TownStuffPaint.StalkDaub, CityLooks.DaubWarm, CityLooks.Daub, CityLooks.DaubPale);
        Are(TownStuffPaint.CapRind, CityLooks.RindYoung, CityLooks.Rind, CityLooks.RindOld);
        Are(TownStuffPaint.SoftCourses, CityLooks.TuffCourse, CityLooks.PumiceCourse, CityLooks.ChalkCourse);
        Are(TownStuffPaint.ShelfBoards, CityLooks.ShelfBoard, CityLooks.ShelfDark);
        Are(TownStuffPaint.Trodden, CityLooks.SporeEarth, CityLooks.SaltFloor);
        Are(GrainPaint.Fungus, CityLooks.PuffSkin);
        Are(TownStuffPaint.LedgeRock, CityLooks.LedgeRock);
        Are(TownStuffPaint.BlackCourses, CityLooks.BlackCourse, CityLooks.RustCourse, CityLooks.AshCourse);
        Are(TownWallPaint.Blocks, CityLooks.ClinkerBlocks, CityLooks.BasaltBlocks, CityLooks.SaltPillar);
        Are(TownWallPaint.Combed, CityLooks.FernNew, CityLooks.FernOld, CityLooks.FernGrey, CityLooks.TussockNew, CityLooks.TussockOld);
        Are(TownStuffPaint.LimedRubble, CityLooks.LimedWhite, CityLooks.LimedCream, CityLooks.LimedGrey);
        Are(TownStuffPaint.SewnHide, CityLooks.HideBrown, CityLooks.HideGrey, CityLooks.HideGreen);
        Are(TownStuffPaint.ShellLaps, CityLooks.ShellNew, CityLooks.ShellOld);
        Are(TownStuffPaint.Cord, CityLooks.HempCord);
        Are(TownStuffPaint.SplitPalm, CityLooks.PalmTan, CityLooks.PalmRed, CityLooks.PalmGrey);
        Are(TownStuffPaint.LeafRows, CityLooks.LeafNew, CityLooks.LeafGrey, CityLooks.LeafOld);
        Are(GrainPaint.Timber, CityLooks.RedPost, CityLooks.BareGrey, CityLooks.BareWarm, CityLooks.BarePale);
        Are(GrainPaint.Plaster, CityLooks.ShellLime, CityLooks.LimeFresh, CityLooks.LimeRose, CityLooks.LimeWeld, CityLooks.LimeWoad);
        Are(TownStuffPaint.SaltCourses, CityLooks.SaltCourse, CityLooks.SaltRose, CityLooks.SaltGrey);
        Are(TownStuffPaint.DressedCourses, CityLooks.DressedCourse);
        Are(TownStuffPaint.RoughCourses, CityLooks.RoughCourse);
        Are(TownStuffPaint.SaltPlaster, CityLooks.SaltPlastered);
        Are(TownStuffPaint.TarredStrakes, CityLooks.TarBlack, CityLooks.TarBrown);
        Are(TownStuffPaint.PatchedSail, CityLooks.SailPatched, CityLooks.SailRed);
        Are(TownStuffPaint.Plaited, CityLooks.DoorMat);
        Are(TownStuffPaint.SkinPane, CityLooks.ScrapedSkin);
        Are(GrainPaint.Lava, CityLooks.LavaSheen, CityLooks.LavaRust);
        Are(GrainPaint.Plaster, CityLooks.OldLimewash, CityLooks.Limewash, CityLooks.Cob, CityLooks.PumiceWarm, CityLooks.Lining, CityLooks.EarthFloor);
        Are(GrainPaint.Bone, CityLooks.BoneGrey, CityLooks.BoneIvory, CityLooks.BoneHoney, CityLooks.BoneMoss);
        Are(GrainPaint.Straw, CityLooks.OldThatch, CityLooks.HomeStraw, CityLooks.HomeThatch, CityLooks.KelpThatch, CityLooks.DarkKelp);
        Are(GrainPaint.Turf, CityLooks.Turf, CityLooks.BoneTurf, CityLooks.CliffTurf, CityLooks.LipTurf);
        Are(GrainPaint.Chalk, CityLooks.OldChalk, CityLooks.GreyChalk);
        Are(GrainPaint.Cloth, CityLooks.Linen, CityLooks.OldSail, CityLooks.TanSail, CityLooks.SailLook, CityLooks.Bleached, CityLooks.Madder, CityLooks.Woad, CityLooks.Saffron, CityLooks.Indigo, CityLooks.Cloth, CityLooks.Dulse, CityLooks.Yolk);
        Are(GrainPaint.Hide, CityLooks.DarkHide, CityLooks.PaleHide, CityLooks.BoneHide);
        Are(GrainPaint.Foliage, CityLooks.Leaf, CityLooks.LeafDeep, CityLooks.LeafLight);
        Are(GrainPaint.Glass, CityLooks.GlassBlue, CityLooks.GlassGreen, CityLooks.GlassAmber, CityLooks.GlassRuby, CityLooks.GlassClear);
        Are(GrainPaint.Fungus, CityLooks.CapSkin, CityLooks.CapCrown, CityLooks.CapRim, CityLooks.CapFoot, CityLooks.CapBrown);
        Are(GrainPaint.Flame, CityLooks.Ember, CityLooks.OilFlame, CityLooks.LampFlame, CityLooks.HomeFlameLow, CityLooks.HomeFlameHigh);
        foreach (var l in HollowLook.All) if (HollowLookPaint.Grain(l) is { } grain) all[HollowLookPaint.Id(l)] = grain;
        return all;
    }

    public static IEnumerable<string> Looks => stuffs.Keys.Concat(CityLooks.All.Where(l => l.Grain != null).Select(l => l.id));

    static KitStuff OfBare(string look) => stuffs.TryGetValue(look, out var s) ? s : CityLooks.Of(look)?.Grain;

    public static string Named(string look) => Bare(look.EndsWith(KitMesh.Afar) ? look.Substring(0, look.Length - KitMesh.Afar.Length) : look);

    static string Bare(string look) => KitMesh.Unworn(KitMesh.Unsheltered(KitMesh.Outdoors(look)));

    public static KitStuff StuffOf(string look) => look.EndsWith(KitMesh.Afar) ? null : OfBare(Bare(look));

    static readonly Dictionary<string, KitPainting> paintings = new();

    public static KitPainting Of(string look)
    {
        look = KitMesh.Outdoors(look);
        if (StuffOf(look) is not { } stuff) return null;
        lock (paintings)
        {
            if (paintings.TryGetValue(look, out var known)) return known;
            var own = new Lazy<Color>(() => KitPaintings.Seen(look));
            return paintings[look] = new KitPainting((stuff.name + "-" + look).Replace(' ', '-'), stuff.width, stuff.height, (u, v) =>
            {
                Color c = own.Value, t = stuff.Tone(u, v);
                return new Color(c.r * t.r, c.g * t.g, c.b * t.b, 1f);
            }, SeenTo, like: look);
        }
    }

    public const float TonesAt = 0.75f;
    static readonly Dictionary<KitStuff, KitPainting> tones = new();

    public static IEnumerable<KitStuff> Stuffs => stuffs.Values.Concat(CityLooks.All.Where(l => l.Grain != null).Select(l => l.Grain)).Distinct();

    public static KitPainting TonesOf(KitStuff stuff)
    {
        lock (tones)
        {
            if (tones.TryGetValue(stuff, out var known)) return known;
            return tones[stuff] = new KitPainting("tones-" + stuff.name.Replace(' ', '-'), stuff.width, stuff.height, (u, v) =>
            {
                var t = stuff.Tone(u, v);
                return new Color(Mathf.Min(1f, t.r * TonesAt), Mathf.Min(1f, t.g * TonesAt), Mathf.Min(1f, t.b * TonesAt), 1f);
            }, SeenTo);
        }
    }

    public static Color ColourOf(string look) => OfBare(Bare(look.EndsWith(KitMesh.Afar) ? look.Substring(0, look.Length - KitMesh.Afar.Length) : look)) != null ? KitPaintings.Seen(look) : KitMesh.ColourOf(look);

    public static string Plain(string look)
    {
        if (StuffOf(look) == null) return look;
        string outdoors = KitMesh.Outdoors(look);
        return outdoors + KitMesh.Afar + look.Substring(outdoors.Length);
    }

    public static KitMesh.Skin AsPlain(KitMesh.Skin k)
    {
        if (k.Painted || StuffOf(k.look) == null) return k;
        var made = new KitMesh.Skin(Plain(k.look), k.part, k.cell);
        made.vertices.AddRange(k.vertices);
        made.normals.AddRange(k.normals);
        made.triangles.AddRange(k.triangles);
        made.soft.AddRange(k.soft);
        return made;
    }

    static readonly Vector3[] facings = Facings();

    static Vector3[] Facings()
    {
        var all = new List<Vector3>();
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                    if (x != 0 || y != 0 || z != 0) all.Add(new Vector3(x, y, z).normalized);
        return all.ToArray();
    }

    static int Facing(Vector3 n)
    {
        int best = 0;
        float most = -2f;
        for (int i = 0; i < facings.Length; i++)
            if (Vector3.Dot(n, facings[i]) is var d && d > most) (best, most) = (i, d);
        return best;
    }

    public static KitMesh.Skin Laid(KitMesh.Skin k)
    {
        if (k.Painted || k.triangles.Count == 0 || StuffOf(k.look) is not { } stuff) return k;
        return Laid(k, stuff, k.look);
    }

    static KitMesh.Skin Laid(KitMesh.Skin k, KitStuff stuff, string look)
    {
        int faces = k.triangles.Count / 3;
        var way = new Vector3[faces];
        var on = new Dictionary<(int vertex, int facing), int>();
        var root = new int[faces];
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        int[] at = stuff.way == GrainWay.Rising ? Together(k) : null;
        for (int f = 0; f < faces; f++)
        {
            root[f] = f;
            Vector3 a = k.vertices[k.triangles[3 * f]], n = Vector3.Cross(k.vertices[k.triangles[3 * f + 1]] - a, k.vertices[k.triangles[3 * f + 2]] - a);
            way[f] = n;
            int facing = stuff.way == GrainWay.Rising ? 0 : Facing(n);
            for (int c = 0; c < 3; c++)
            {
                var key = (at?[k.triangles[3 * f + c]] ?? k.triangles[3 * f + c], facing);
                if (on.TryGetValue(key, out int other)) root[Root(f)] = Root(other);
                else on[key] = f;
            }
        }
        var patches = new Dictionary<int, List<int>>();
        var order = new List<int>();
        for (int f = 0; f < faces; f++)
        {
            int r = Root(f);
            if (!patches.TryGetValue(r, out var own))
            {
                patches[r] = own = new List<int>();
                order.Add(r);
            }
            own.Add(f);
        }
        var made = new KitMesh.Skin(look, k.part, k.cell) { grain = Of(look) };
        made.triangles.AddRange(k.triangles);
        made.soft.AddRange(k.soft);
        var placed = new Dictionary<int, int>();
        foreach (int r in order)
        {
            placed.Clear();
            var place = Placed(k, patches[r], way, stuff);
            foreach (int f in patches[r])
                for (int c = 0; c < 3; c++)
                {
                    int v = k.triangles[3 * f + c];
                    if (!placed.TryGetValue(v, out int own))
                    {
                        placed[v] = own = made.vertices.Count;
                        made.vertices.Add(k.vertices[v]);
                        made.normals.Add(k.normals[v]);
                        made.uvs.Add(place(k.vertices[v]));
                    }
                    made.triangles[3 * f + c] = own;
                }
        }
        return made;
    }

    static int[] Together(KitMesh.Skin k)
    {
        var first = new Dictionary<(int, int, int), int>();
        var all = new int[k.vertices.Count];
        for (int i = 0; i < all.Length; i++)
        {
            var p = k.vertices[i] * 1000f;
            var key = (Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Mathf.RoundToInt(p.z));
            if (!first.TryGetValue(key, out all[i])) first[key] = all[i] = i;
        }
        return all;
    }

    static int Whole(float x) => Mathf.RoundToInt(x * 20f);

    static Func<Vector3, Vector2> Placed(KitMesh.Skin k, List<int> patch, Vector3[] way, KitStuff stuff)
    {
        var n = Vector3.zero;
        foreach (int f in patch) n += stuff.runsOn ? k.normals[k.triangles[3 * f]] : way[f];
        n = n.sqrMagnitude > 1e-16f ? n.normalized : Vector3.up;
        var level = new Vector3(-n.z, 0f, n.x);
        bool flat = Mathf.Abs(n.y) > 0.92f;
        Vector3 x = flat ? Vector3.ProjectOnPlane(Vector3.right, n).normalized : level.normalized, y = Vector3.Cross(n, x);
        if (stuff.way == GrainWay.Rising)
        {
            float foot = float.MaxValue, top = float.MinValue;
            foreach (int f in patch)
                for (int c = 0; c < 3; c++)
                {
                    foot = Mathf.Min(foot, k.vertices[k.triangles[3 * f + c]].y);
                    top = Mathf.Max(top, k.vertices[k.triangles[3 * f + c]].y);
                }
            float tall = Mathf.Max(0.02f, top - foot);
            return p => new Vector2((p.x + p.z) / stuff.across, 0.02f + 0.96f * (p.y - foot) / tall);
        }
        if (stuff.way == GrainWay.Standing) return p => new Vector2(Vector3.Dot(p, x) / stuff.across, (flat ? Vector3.Dot(p, y) : p.y) / stuff.up);
        if (stuff.way == GrainWay.Down && !flat) (x, y) = (y, x);
        else if (stuff.way != GrainWay.Own && (stuff.way != GrainWay.Fitted || flat))
        {
            var axis = Longest(k, patch, x, y);
            (x, y) = (axis, Vector3.Cross(n, axis));
        }
        float u0 = float.MaxValue, v0 = float.MaxValue, v1 = float.MinValue;
        foreach (int f in patch)
            for (int c = 0; c < 3; c++)
            {
                var p = k.vertices[k.triangles[3 * f + c]];
                u0 = Mathf.Min(u0, Vector3.Dot(p, x));
                v0 = Mathf.Min(v0, Vector3.Dot(p, y));
                v1 = Mathf.Max(v1, Vector3.Dot(p, y));
            }
        int seed = Whole(u0) * 7 + Whole(v0) * 31;
        if (stuff.way == GrainWay.Fitted) return y.y < 0f ? Fitted(k, patch, x, -y, new Vector2(u0, -v1), -v0, stuff, seed) : Fitted(k, patch, x, y, new Vector2(u0, v0), v1, stuff, seed);
        float room = Mathf.Max(0f, stuff.up - (v1 - v0)), from = room * Hash(seed, 1);
        if (stuff.rows > 0)
        {
            float row = stuff.up / stuff.rows, wide = v1 - v0;
            from = wide <= row ? Mathf.Floor(stuff.rows * Hash(seed, 1)) * row + (row - wide) * Hash(seed, 3) : Mathf.Floor(room / row * Hash(seed, 1)) * row;
        }
        if (stuff.way == GrainWay.Down) return p => new Vector2(Vector3.Dot(p, x) / stuff.across, (Vector3.Dot(p, y) - v0 + from) / stuff.up);
        float shift = Hash(seed, 2);
        return p => new Vector2((Vector3.Dot(p, x) - u0) / stuff.across + shift, (Vector3.Dot(p, y) - v0 + from) / stuff.up);
    }

    static Func<Vector3, Vector2> Fitted(KitMesh.Skin k, List<int> patch, Vector3 x, Vector3 y, Vector2 from, float top, KitStuff stuff, int seed)
    {
        float right = float.MinValue;
        foreach (int f in patch)
            for (int c = 0; c < 3; c++) right = Mathf.Max(right, Vector3.Dot(k.vertices[k.triangles[3 * f + c]], x));
        float wide = Mathf.Max(1e-3f, right - from.x), high = Mathf.Max(1e-3f, top - from.y), one = stuff.across / stuff.columns, tall = stuff.up / stuff.rows;
        int across = Mathf.Max(1, Mathf.RoundToInt(wide / one)), up = Mathf.Max(1, Mathf.RoundToInt(high / tall)), column = (int)(stuff.columns * Hash(seed, 1)), row = (int)(stuff.rows * Hash(seed, 3));
        return p => new Vector2(((Vector3.Dot(p, x) - from.x) / wide * across + column) / stuff.columns, ((Vector3.Dot(p, y) - from.y) / high * up + row) / stuff.rows);
    }

    public static void LaidAll(KitMesh mesh)
    {
        for (int i = 0; i < mesh.skins.Count; i++) mesh.skins[i] = Laid(mesh.skins[i]);
    }

    static float Hash(int seed, int salt) => Mathf.Min(0.999f, 0.5f + 0.5f * KitNoise.Hash(seed, salt, 9991));

    const int Few = 6;

    static Vector3? Squared(KitMesh.Skin k, List<int> patch, Vector3 x, Vector3 y)
    {
        var points = new List<Vector2>();
        foreach (int f in patch)
            for (int c = 0; c < 3; c++) points.Add(new Vector2(Vector3.Dot(k.vertices[k.triangles[3 * f + c]], x), Vector3.Dot(k.vertices[k.triangles[3 * f + c]], y)));
        float least = float.MaxValue;
        Vector3? best = null;
        for (int i = 0; i < points.Count; i++)
        {
            var e = points[i - i % 3 + (i + 1) % 3] - points[i];
            float l = e.magnitude;
            if (l < 1e-4f) continue;
            e /= l;
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var p in points)
            {
                float a = p.x * e.x + p.y * e.y, b = p.y * e.x - p.x * e.y;
                (a0, a1, b0, b1) = (Mathf.Min(a0, a), Mathf.Max(a1, a), Mathf.Min(b0, b), Mathf.Max(b1, b));
            }
            float area = (a1 - a0) * (b1 - b0);
            if (area >= least * 0.999f) continue;
            least = area;
            best = a1 - a0 >= b1 - b0 ? x * e.x + y * e.y : y * e.x - x * e.y;
        }
        return best;
    }

    static Vector3 Longest(KitMesh.Skin k, List<int> patch, Vector3 x, Vector3 y)
    {
        float xx = 0f, xy = 0f, yy = 0f;
        foreach (int f in patch)
            for (int c = 0; c < 3; c++)
            {
                var e = k.vertices[k.triangles[3 * f + (c + 1) % 3]] - k.vertices[k.triangles[3 * f + c]];
                float a = Vector3.Dot(e, x), b = Vector3.Dot(e, y), l = Mathf.Sqrt(a * a + b * b);
                xx += a * a * l;
                xy += a * b * l;
                yy += b * b * l;
            }
        if (patch.Count <= Few && Squared(k, patch, x, y) is { } squared) return squared;
        float turn = 0.5f * Mathf.Atan2(2f * xy, xx - yy);
        return (x * Mathf.Cos(turn) + y * Mathf.Sin(turn)).normalized;
    }
}
