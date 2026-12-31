using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// What a crew meets on a crossing as the sea bench draws it: a shore's sign over the far island it belongs to (ShoreSignCards; the nearest of that kind on the seed, its outline as the game draws it far off), at a distance and a bearing from the eye, with the birds that fly home to it; or one of the six things half way (HalfWayShapes, SeaBirds) at so many metres, set in the sea there. The rocks' and masts' gulls are the game's (GullShape); the rest are plain wings here.
public sealed class CrossingLaid
{
    readonly List<float> corners = new();
    readonly List<int> triangles = new();
    readonly List<string> signs = new();
    readonly List<string> rocks = new(), gulls = new();
    SeaFolk folk;
    readonly string folder;
    readonly Vector2 seaFrom;
    int cards = 1;

    static string F(float v) => v.ToString("G7", CultureInfo.InvariantCulture);

    static string Four(Vector4 v) => $"[{F(v.x)}, {F(v.y)}, {F(v.z)}, {F(v.w)}]";

    static float Packed(Color c)
    {
        float B(float v) => Mathf.Round(Mathf.Clamp01(Mathf.Sqrt(Mathf.Max(0f, v))) * 255f);
        return B(c.r) + B(c.g) * 256f + B(c.b) * 65536f;
    }

    void Lay(IReadOnlyList<Vector3> points, IReadOnlyList<Vector3> normals, Func<int, Color> colour, IEnumerable<int> tris, Func<Vector3, Vector3> put, Quaternion turn, float far = 0f)
    {
        int first = corners.Count / 8;
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 p = put(points[i]), n = turn * normals[i];
            corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, Packed(colour(i)), far });
        }
        foreach (int t in tris) triangles.Add(first + t);
    }

    void Recipe(KitRecipe r, Vector3 at, Quaternion turn, float larger = 1f)
    {
        foreach (var skin in KitMesh.Of(r).skins)
        {
            var colour = KitMesh.ColourOf(skin.look).linear;
            Lay(skin.vertices, skin.normals, _ => colour, skin.triangles, p => at + turn * p * larger, turn);
        }
    }

    void Bird(SeaBirds.One b, Vector3 from, float span, Color colour, int number, double world)
    {
        var way = Quaternion.LookRotation(b.going.sqrMagnitude > 1e-4f ? b.going : Vector3.forward);
        float beat = Mathf.Sin((float)(world * 2.8 % 1.0) * Mathf.PI * 2f + number * 1.7f) * 0.34f * b.beats + 0.05f;
        var p = new[] { new Vector3(0f, 0f, 0.24f), new Vector3(0f, 0f, -0.24f), new Vector3(-0.27f, 0.27f * beat, 0.05f), new Vector3(-0.5f, 0.6f * beat, -0.09f), new Vector3(0.27f, 0.27f * beat, 0.05f), new Vector3(0.5f, 0.6f * beat, -0.09f), new Vector3(0f, 0.045f, 0f), new Vector3(0f, -0.045f, 0f) };
        var n = p.Select(_ => Vector3.up).ToArray();
        int[] t = { 0, 2, 1, 2, 3, 1, 0, 1, 4, 4, 1, 5, 0, 6, 1, 0, 1, 7 };
        Lay(p, n, _ => colour, t.Concat(t.Reverse()), v => from + b.at + way * (v * span), way);
    }

    static void Floats(string file, IEnumerable<float> all)
    {
        var floats = all.ToArray();
        var bytes = new byte[floats.Length * 4];
        Buffer.BlockCopy(floats, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }

    static void Ints(string file, int[] all)
    {
        var bytes = new byte[all.Length * 4];
        Buffer.BlockCopy(all, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }

    static bool New(string laid) => laid.StartsWith("sea:") || laid.StartsWith("fisher:") || laid.StartsWith("mastsea:") || laid.StartsWith("sealsea:");

    void Drawn(CliffPiece.Part part, Vector3 spot, Quaternion turned, float turn, SeaRockMade rock, Vector4 tide, Vector2 way, float waves, Vector4 lamp, float away = 0f)
    {
        int k = rocks.Count, white = 0;
        string name = Path.Combine(folder, $"rock{k}");
        Floats(name + "-vertices.bin", part.corners.SelectMany(c => new[] { c.at.x, c.at.y, c.at.z, c.look.r / 255f, c.look.g / 255f, c.look.b / 255f, c.look.a / 255f, c.way.r / 255f, c.way.g / 255f, c.way.b / 255f, 1f }));
        Ints(name + "-triangles.bin", part.tris);
        var kind = SeaStones.KindOf(rock?.stone ?? SeaStone.Granite);
        if (rock != null)
        {
            var (corners, tris) = SeaRockFoam.Sheet(rock.foot, SeaRockFoam.LevelAt(away), rock.form == SeaRockForm.Shelf);
            Floats(name + "foam-vertices.bin", corners.SelectMany(c => new[] { c.at.x, c.at.y, c.at.z, c.look.r / 255f, c.look.g / 255f, 0f, 1f }));
            Ints(name + "foam-triangles.bin", tris);
            Floats(name + "-plan.f32", rock.foot.plan.Select(b => b / 255f));
            white = tris.Length;
        }
        Vector3 x = turned * Vector3.right, y = turned * Vector3.up, z = turned * Vector3.forward;
        string V(Vector3 v) => Four(new Vector4(v.x, v.y, v.z, 1f));
        rocks.Add($"{{ \"count\": {part.tris.Length}, \"foam\": {white}, \"globals\": {{ \"unity_ObjectToWorld\": [{F(x.x)}, {F(x.y)}, {F(x.z)}, 0, {F(y.x)}, {F(y.y)}, {F(y.z)}, 0, {F(z.x)}, {F(z.y)}, {F(z.z)}, 0, {F(spot.x)}, {F(spot.y)}, {F(spot.z)}, 1], \"_RockOld\": {V(kind.old)}, \"_RockDark\": {V(kind.dark)}, \"_RockPale\": {V(kind.pale)}, \"_RockSoft\": {V(kind.softColour)}, \"_RockSea\": {Four(tide)}, \"_RockLamp\": {Four(lamp)}, \"_RockLies\": {Four(new Vector4(spot.x - seaFrom.x, spot.z - seaFrom.y, rock?.foot.planHalf ?? 1f, turn * Mathf.Deg2Rad))}, \"_RockTide\": {Four(new Vector4(waves * 0.5f, way.x, way.y, rock?.form == SeaRockForm.Shelf ? 1f : 0f))} }} }}");
    }

    static SeaFolk Folk()
    {
        string under = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(under, "unity/Assets/Resources"))) under = Path.GetDirectoryName(under);
        return new SeaFolk(File.ReadAllBytes(Path.Combine(under, "unity/Assets/Resources", SeaFolk.File + ".bytes")));
    }

    void Gull(SeaBirds.One one, Vector3 from, float away, int number, double world)
    {
        float span = 1.35f * 1.7f * SeaBirds.Larger(away);
        var turn = Quaternion.LookRotation(one.going, SeaBirds.Leans(one));
        Vector3 at = from + one.at + Vector3.up * (one.stands * GullShape.LegsLong * span), x = turn * Vector3.right * span, y = turn * Vector3.up * span, z = turn * Vector3.forward * span;
        gulls.Add($"{{ \"unity_ObjectToWorld\": [{F(x.x)}, {F(x.y)}, {F(x.z)}, 0, {F(y.x)}, {F(y.y)}, {F(y.z)}, 0, {F(z.x)}, {F(z.y)}, {F(z.z)}, 0, {F(at.x)}, {F(at.y)}, {F(at.z)}, 1], \"_BirdWings\": {Four(new Vector4((float)(world * 2.4 % 1.0) * Mathf.PI * 2f + number * 1.7f, one.beats, one.stands, 0f))} }}");
    }

    void SeaRock(string[] w, Vector3 from, float ahead, Vector3 wind, Func<Vector2, float, float> seaAt, float waves, double world, float hour, float pixel, Func<Vector3, float, float, Quaternion> lies)
    {
        float N(int k) => float.Parse(w[k], CultureInfo.InvariantCulture);
        var spot = from + Quaternion.Euler(0f, ahead, 0f) * new Vector3(N(1), 0f, N(2));
        float turn = ahead + N(3), away = (spot - from).magnitude;
        var turned = Quaternion.Euler(0f, turn, 0f);
        int own = (int)N(6);
        var way = new Vector2(wind.x, wind.z).normalized;
        if (w[0] == "fisher")
        {
            spot.y = seaAt(new Vector2(spot.x, spot.z), 0f);
            var riding = lies(spot, turn, 1.4f);
            var lamp = spot + riding * SeatedAt.LampAt;
            float lit = FisherAtNight.Lit(hour, away) * CitiesHeard.LampsLit(hour);
            double since = w.Length > 7 ? N(7) : 1000.0;
            lamp += riding * Vector3.up * (SeatedAt.LiftsBy * FisherAtNight.Lifted(since));
            var shines = new Vector4(lamp.x, lamp.y, lamp.z, 1.6f * lit);
            Drawn(SeaThings.Fisher(own), spot, riding, turn, null, default, way, waves, shines);
            var crew = Quaternion.Inverse(riding) * (from + Vector3.up * 1.7f - spot);
            var body = new FisherBody(folk ??= Folk(), own, away < FisherAtNight.NearTo);
            Drawn(body.At(FisherAtNight.Now(world, crew, away, FisherAtNight.Bearing(crew), since, 0f), pixel * away), spot, riding, turn, null, default, way, waves, shines);
            if (lit <= 0f) return;
            cards = HeardStar.Cards;
            var (put, glows, colour) = HeardStar.Lamp(lamp, away, FisherAtNight.GlowWide(away), lit, pixel);
            Card(put, glows, new Vector4(0f, 0f, 0f, 1f), colour, world);
            return;
        }
        if (w[0] == "mastsea")
        {
            Drawn(SeaThings.Mast(own), spot, turned, turn, null, default, way, waves, default);
            for (int b = 0; b < SeaBirds.Company; b++) Gull(SeaBirds.Keeps(own, b, world, 4f), spot, away, b, world);
            return;
        }
        bool seals = w[0] == "sealsea";
        var rock = new SeaRockMade(seals ? SeaRockForm.SealRock : (SeaRockForm)(int)N(4), (SeaStone)(int)N(5), own, !seals);
        float now = seaAt(new Vector2(spot.x, spot.z), 0f), lately = now;
        for (int s = 1; s <= 40; s++)
        {
            float was = seaAt(new Vector2(spot.x, spot.z), -0.25f * s);
            lately = Mathf.Max(lately, SeaRockFoam.Tide(now, was, was, 0.25f * s, rock.top).y);
        }
        Drawn(rock.levels[w.Length > 7 ? (int)N(7) : SeaRockMade.LevelAt(away, rock.top)], spot, turned, turn, rock, SeaRockFoam.Tide(now, now, lately, 0f, rock.top), way, waves, default, away);
        if (seals)
            foreach (var (at, lie, lifts, kind) in SealsAt.OnTheRock(own, away, world, rock.foot.Perches(SealsAt.Count), (x, z) => rock.foot.TopAt(x, z)))
                Drawn(SeaThings.Seal(kind, lifts > 0.45f), spot + turned * at, turned * lie, turn, null, default, way, waves, default);
        var perches = seals ? new List<Vector3>() : rock.foot.Perches(rock.form == SeaRockForm.Shelf ? SeaBirds.OnAShelf : SeaBirds.OnARock);
        for (int b = 0; b < perches.Count + SeaBirds.Company; b++) Gull(b < perches.Count ? SeaBirds.Standing(own, b, world, rock.top * 0.8f, turned * perches[b], away) : SeaBirds.Keeps(own, b, world, rock.top * 0.8f), spot, away, b, world);
    }

    void Laid(int seed, string[] w, Vector3 from, float ahead, double world)
    {
        float N(int k) => float.Parse(w[k], CultureInfo.InvariantCulture);
        int own = seed + (int)N(4);
        var spot = from + Quaternion.Euler(0f, ahead, 0f) * new Vector3(N(1), 0f, N(2));
        float metres = (spot - from).magnitude;
        var turn = Quaternion.Euler(0f, ahead + N(3), 0f);
        if (w[0] is "rock" or "seals") Recipe(HalfWayShapes.Rock(own), spot, turn, N(6));
        if (w[0] == "seals")
            foreach (var (at, way, lifts, kind) in SealsAt.OnTheRock(own, metres, world)) Recipe(HalfWayShapes.Seal(kind, lifts), spot + turn * at, turn * way);
        if (w[0] == "mast") Recipe(HalfWayShapes.Wreck(own), spot, turn);
        var pale = new Color(0.86f, 0.87f, 0.88f);
        if (w[0] == "gulls")
            for (int b = 0; b < SeaBirds.Workers; b++) Bird(SeaBirds.Working(own, b, world), spot, 1.35f * 1.7f * SeaBirds.Larger(metres), pale, b, world);
        else if (N(5) > 0f)
            for (int b = 0; b < SeaBirds.Company; b++) Bird(SeaBirds.Keeps(own, b, world, w[0] == "mast" ? 4f : 0f), spot, 1.35f * 1.7f * SeaBirds.Larger(metres), pale, b, world);
    }

    public CrossingLaid(int seed, Vector3 eye, Vector3 wind, double world, float hour, float pixels, float fov, Func<Vector2, float> sea, Func<string, string, string> given, string folder, Func<Vector2, float, float> seaAt, float waves, Vector2 seaFrom)
    {
        this.seaFrom = seaFrom;
        this.folder = folder;
        float Number(string name, float otherwise) => float.Parse(given(name, otherwise.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture);
        float bearing = Number("crossing-bearing", 0f) * Mathf.Deg2Rad, metres = Number("crossing-metres", 200f), turned = Number("crossing-turn", 30f);
        var out_ = new Vector3(Mathf.Sin(bearing), 0f, Mathf.Cos(bearing));
        var spot = new Vector3(eye.x, 0f, eye.z) + out_ * metres;
        float Level(Vector3 p) => sea(new Vector2(p.x, p.z));
        Quaternion Lies(Vector3 p, float turn, float reach)
        {
            var q = Quaternion.Euler(0f, turn, 0f);
            Vector3 f = q * Vector3.forward * reach, s = q * Vector3.right * reach;
            var along = new Vector3(f.x * 2f, Level(p + f) - Level(p - f), f.z * 2f);
            var across = new Vector3(s.x * 2f, Level(p + s) - Level(p - s), s.z * 2f);
            return Quaternion.LookRotation(along.normalized, Vector3.Cross(along, across).normalized);
        }
        foreach (string isle in given("isles", "").Split('+', StringSplitOptions.RemoveEmptyEntries)) Isle(seed, isle, new Vector2(eye.x, eye.z));
        foreach (string one in given("crossing-laid", "").Split('+', StringSplitOptions.RemoveEmptyEntries).Where(w => !New(w))) Laid(seed, one.Split(':'), new Vector3(eye.x, 0f, eye.z), bearing * Mathf.Rad2Deg, world);
        foreach (string one in given("crossing-laid", "").Split('+', StringSplitOptions.RemoveEmptyEntries).Where(New)) SeaRock(one.Split(':'), new Vector3(eye.x, 0f, eye.z), bearing * Mathf.Rad2Deg, wind, seaAt, waves, world, hour, 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) / pixels, Lies);
        string what = given("crossing", "");
        if (what.StartsWith("heard:")) Heard(what[6..], spot, turned, eye, wind, world, hour, pixels, fov, Number("crossing-km", 108f), seed, Level);
        else if (ShoreSigns.Of(what) is { } sign) Sign(seed, sign, spot, new Vector3(eye.x, 0f, eye.z), wind, world, hour, pixels, fov);
        else if (what == HalfWay.Seals)
        {
            Recipe(HalfWayShapes.Rock(seed), spot, Quaternion.Euler(0f, turned, 0f));
            var rock = Quaternion.Euler(0f, turned, 0f);
            foreach (var (at, turn, lifts, kind) in SealsAt.OnTheRock(seed, metres, world)) Recipe(HalfWayShapes.Seal(kind, lifts), spot + rock * at, rock * turn);
        }
        else if (what == HalfWay.Mast) Recipe(HalfWayShapes.Wreck(seed), spot, Quaternion.Euler(0f, turned, 0f));
        else if (what == HalfWay.Cask) Recipe(HalfWayShapes.Cask(seed, given("crossing-opened", "0") == "1"), spot + Vector3.up * Level(spot), Lies(spot, turned, 0.5f));
        else if (what == HalfWay.Canoe) Recipe(HalfWayShapes.Canoe(seed), spot + Vector3.up * Level(spot), Lies(spot, turned, 1.4f));
        if (what is HalfWay.Seals or HalfWay.Mast or HalfWay.Cask or HalfWay.Canoe)
            for (int b = 0; b < SeaBirds.Company; b++) Bird(SeaBirds.Keeps(seed, b, world, what == HalfWay.Mast ? 4f : 0f), spot, 1.35f * 1.7f * SeaBirds.Larger(metres), new Color(0.86f, 0.87f, 0.88f), b, world);
        if (what == HalfWay.Gulls)
        {
            for (int b = 0; b < SeaBirds.Workers; b++) Bird(SeaBirds.Working(seed, b, world), spot, 1.35f * 1.7f * SeaBirds.Larger(metres), new Color(0.86f, 0.87f, 0.88f), b, world);
            for (int f = 0; f < 60; f++)
            {
                var (at, going, _) = SeaBirds.Fish(seed, f, world);
                Bird(new SeaBirds.One(at + Vector3.up * Level(spot + at), going, 0f), spot, 0.45f, new Color(0.5f, 0.58f, 0.62f), f, 0.0);
            }
        }
    }

    void Card(Vector4 at, Vector4 kind, Vector4 along, Vector4 colour, double world, string mesh = "sign") =>
        signs.Add($"{{ \"share\": 1, \"mesh\": \"{mesh}\", \"globals\": {{ \"_SignAt\": {Four(at)}, \"_SignKind\": {Four(kind)}, \"_SignWind\": {Four(along)}, \"_SignColour\": {Four(colour)}, \"_SignClock\": {Four(new Vector4(0f, (float)(world % 7200.0), 0f, 0f))} }} }}");

    void Trail(Vector3 eye, Vector2 way, float share, float pixel, double world)
    {
        var (from, kind, along, colour) = HeardStar.Path(eye, 0f, way, share, pixel);
        Card(from, kind, along, colour, world, "path");
    }

    void GoesThere(string what, Vector3 spot, float turned, Vector3 eye, Func<Vector3, float> level, double world, float hour, float pixel, int seed)
    {
        var heads = Quaternion.Euler(0f, turned, 0f);
        float lit = CitiesHeard.LampsLit(hour), away = (spot - eye).magnitude;
        cards = HeardStar.Cards;
        void Lamp(Vector3 at, float wide)
        {
            if (lit <= 0.01f) return;
            var (put, kind, colour) = HeardStar.Lamp(at, (at - eye).magnitude, wide, lit, pixel);
            Card(put, kind, new Vector4(0f, 0f, 0f, 1f), colour, world);
        }
        void Gulls(float over)
        {
            for (int b = 0; b < SeaBirds.Company; b++) Bird(SeaBirds.Keeps(seed, b, world, over), spot, 1.35f * 1.7f * SeaBirds.Larger(away), new Color(0.86f, 0.87f, 0.88f), b, world);
        }
        var afloat = spot + Vector3.up * level(spot);
        if (what == "kite")
        {
            Recipe(BetweenShapes.KitesFloat(seed), afloat, heads);
            Recipe(BetweenShapes.Aloft(seed), afloat, heads * GoesByItself.Kite(world), GoesByItself.Larger(away));
            return;
        }
        if (what == "fallen")
        {
            Recipe(BetweenShapes.FallenKite(seed), afloat, heads);
            Gulls(0f);
            return;
        }
        if (what == "raft")
        {
            Recipe(BetweenShapes.Raft(seed), afloat, heads);
            Gulls(2f);
            Lamp(afloat + heads * BetweenShapes.RaftLampAt, GoesByItself.LampWide);
            return;
        }
        for (int k = 0; k < GoesByItself.Swimmers; k++)
        {
            var (place, turn) = GoesByItself.Swimmer(seed, k, world);
            var at = spot + heads * place;
            at.y = level(at) + place.y;
            Recipe(BetweenShapes.Swimmer(seed, GoesByItself.Lit(k)), at, heads * turn);
            if (GoesByItself.Lit(k)) Lamp(at + heads * turn * BetweenShapes.SwimmersLight, GoesByItself.LightWide);
        }
        Gulls(0f);
    }

    void Heard(string what, Vector3 spot, float turned, Vector3 eye, Vector3 wind, double world, float hour, float pixels, float fov, float km, int seed, Func<Vector3, float> level)
    {
        float pixel = 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) / pixels;
        if (what == "star")
        {
            var sea = new HeardSea { horizon = WorldShapes.Now.Horizon };
            var way = new Vector2(spot.x - eye.x, spot.z - eye.z).normalized;
            var (at, kind, colour) = HeardStar.Card(eye, way, CitiesHeard.StarUp(sea, eye.y, km * 1000f), HeardStar.Share(km * 1000f, 0.25f), pixel);
            cards = HeardStar.Cards;
            Card(at, kind, new Vector4(0f, 0f, 0f, 1f), colour, world);
            float seen = HeardStar.PathSeen(new Vector2(wind.x, wind.z).magnitude);
            if (seen > 0f) Trail(eye, way, seen, pixel, world);
            return;
        }
        if (what is "kite" or "fallen" or "raft" or "fish")
        {
            GoesThere(what, spot, turned, eye, level, world, hour, pixel, seed);
            return;
        }
        if (what == "ribs")
        {
            Recipe(HeardShapes.Ribs(seed), spot, Quaternion.Euler(0f, turned, 0f));
            for (int b = 0; b < SeaBirds.Company; b++) Bird(SeaBirds.Keeps(seed, b, world, 4f), spot, 1.35f * 1.7f * SeaBirds.Larger((spot - eye).magnitude), new Color(0.86f, 0.87f, 0.88f), b, world);
            var run = new Vector3(spot.x - eye.x, 0f, spot.z - eye.z).normalized;
            Bank(spot + run * 25f, 62f, 6f);
            return;
        }
        Table(spot, 1500f, 300f);
        if (what != "smoke") return;
        var smoke = ShoreSigns.Of(ShoreSigns.Lived);
        var look = ShoreSignCards.Of(smoke);
        cards = look.cards;
        var foot = spot + new Vector3(420f, 290f, -500f);
        signs.Add($"{{ \"share\": 1, \"globals\": {{ \"_SignAt\": {Four(new Vector4(foot.x, foot.y, foot.z, 100f))}, \"_SignKind\": {Four(new Vector4((float)ShoreLook.Smoke, 620f, pixel * ShoreSignCards.PixelsLeast, 0f))}, \"_SignWind\": {Four(new Vector4(wind.x / 6f, 0f, wind.z / 6f, 1f))}, \"_SignColour\": {Four(new Vector4(look.colour.r, look.colour.g, look.colour.b, look.colour.a))}, \"_SignClock\": {Four(ShoreSignCards.Clock(smoke, 425, world))} }} }}");
    }

    void Grid(Vector3 spot, float half, int n, Func<float, float, float> height, Func<Vector3, Vector3, Color> colour, float far)
    {
        float step = 2f * half / (n - 1);
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = -half + i * step, z = -half + j * step, h = height(x, z);
                points.Add(new Vector3(x, h, z));
                normals.Add(new Vector3(h - height(x + step * 0.5f, z), step * 0.5f, h - height(x, z + step * 0.5f)).normalized);
            }
        var tris = new List<int>();
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                tris.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        Lay(points, normals, k => colour(points[k], normals[k]), tris, p => spot + p, Quaternion.identity, far);
    }

    static float Rough(float x, float z) => Mathf.Sin(x * 0.011f + 2f * Mathf.Sin(z * 0.007f)) + 0.6f * Mathf.Sin(z * 0.023f + x * 0.017f) + 0.35f * Mathf.Sin(x * 0.061f - z * 0.047f);

    void Table(Vector3 spot, float half, float high)
    {
        float Height(float x, float z)
        {
            float off = Mathf.Sqrt(x * x + z * z * 1.7f) / half * 1.25f + 0.045f * Rough(x, z), foot = 1f - off;
            if (foot < 0f) return 60f * foot - 2f;
            float slope = 95f * Mathf.SmoothStep(0f, 1f, foot / 0.3f), wall = (high - 95f) * Mathf.SmoothStep(0f, 1f, (foot - 0.27f) / 0.07f);
            return slope + wall + 5f * Rough(x * 1.7f, z * 1.7f) * Mathf.Clamp01(foot * 4f);
        }
        Color grass = new Color(0.27f, 0.33f, 0.17f).linear, rock = new Color(0.46f, 0.43f, 0.39f).linear;
        Grid(spot, half, 260, Height, (p, n) => Color.Lerp(rock, grass, Mathf.SmoothStep(0f, 1f, (n.y - 0.45f) / 0.3f)), 1f);
    }

    void Bank(Vector3 middle, float half, float deep)
    {
        Color sand = new Color(0.84f, 0.8f, 0.68f).linear, reef = new Color(0.36f, 0.33f, 0.25f).linear;
        float Height(float x, float z) => -deep - 26f * Mathf.SmoothStep(0f, 1f, (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) / half - 0.86f + 0.02f * Rough(x * 6f, z * 6f)) / 0.12f) + 0.35f * Rough(x * 9f, z * 9f);
        Grid(middle, half, 160, Height, (p, _) => Rough(p.x * 5f + 90f, p.z * 5f) > 1.15f ? reef : sand, 0f);
    }

    void Isle(int seed, string name, Vector2 eye)
    {
        var plan = name switch
        {
            "home" => IslandPlan.Home(seed),
            "forest" => IslandPlan.Forest(seed),
            "wreck" => IslandPlan.Wreck(seed),
            _ => MadeIslands.Outline(IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(name, CultureInfo.InvariantCulture))),
        };
        var far = IslandFar.For(new IslandSeen(plan), seed);
        var off = World.Offset(eye, plan.centre);
        Lay(far.verts, far.normals, k => far.colors[k], far.tris, p => new Vector3(eye.x + off.x, 0f, eye.y + off.y) + p, Quaternion.identity, 1f);
    }

    void Sign(int seed, ShoreSign sign, Vector3 spot, Vector3 eye, Vector3 wind, double world, float hour, float pixels, float fov)
    {
        bool Has(PlacedIsland p) => p.recipe.biome.signs.Contains(sign.sign);
        var isle = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Where(Has).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).First();
        var plan = MadeIslands.Outline(isle);
        var biome = isle.recipe.biome;
        const int n = 90;
        float side = plan.half * 2f, step = side / (n - 1);
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var colours = new List<Color>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var at = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Height(plan.centre + at), dx = plan.Height(plan.centre + at + Vector2.right * step) - h, dz = plan.Height(plan.centre + at + Vector2.up * step) - h;
                points.Add(new Vector3(at.x, h, at.y));
                normals.Add(new Vector3(-dx, step, -dz).normalized);
                float up = h / Mathf.Max(1f, plan.peak);
                colours.Add((h < 3f ? biome.beach.colour : Color.Lerp(biome.low.colour, biome.mid.colour, Mathf.Clamp01(up * 1.6f))).linear);
            }
        var tris = new List<int>();
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(points[k].y, points[k + 1].y), Mathf.Max(points[k + n].y, points[k + n + 1].y)) < 0f) continue;
                tris.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        Lay(points, normals, k => colours[k], tris, p => spot + p, Quaternion.identity, 1f);
        long shore = isle.key;
        if (sign.look == ShoreLook.Birds)
        {
            var birds = new List<SeaBirds.One>();
            SeaBirds.Home(shore, new Vector2(eye.x - spot.x, eye.z - spot.z), plan.half, world, birds);
            for (int b = 0; b < birds.Count; b++) Bird(birds[b], spot, SeaBirds.Span * 1.7f * SeaBirds.Larger((spot + birds[b].at - eye).magnitude), sign.sign.StartsWith("noddies") ? new Color(0.06f, 0.05f, 0.05f) : new Color(0.3f, 0.3f, 0.32f), b, world);
        }
        if (!ShoreSignCards.Drawn(sign.look)) return;
        var look = ShoreSignCards.Of(sign);
        float share = ShoreSignCards.Share(sign, hour, (spot - eye).magnitude), pixel = 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) / pixels;
        cards = look.cards;
        var foot = spot + Vector3.up * ShoreSignCards.FootUp(sign, plan.peak);
        signs.Add($"{{ \"share\": {F(share)}, \"globals\": {{ \"_SignAt\": {Four(new Vector4(foot.x, foot.y, foot.z, plan.half * 0.7f))}, \"_SignKind\": {Four(ShoreSignCards.Kind(sign, plan.peak, plan.half, pixel))}, \"_SignWind\": {Four(new Vector4(wind.x / 6f, 0f, wind.z / 6f, share))}, \"_SignColour\": {Four(new Vector4(look.colour.r, look.colour.g, look.colour.b, look.colour.a))}, \"_SignClock\": {Four(ShoreSignCards.Clock(sign, shore, world))} }} }}");
    }

    static void Raw(string folder, string name, float[] corners, int[] triangles)
    {
        var bytes = new byte[corners.Length * 4];
        Buffer.BlockCopy(corners, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, name + "-vertices.bin"), bytes);
        bytes = new byte[triangles.Length * 4];
        Buffer.BlockCopy(triangles, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, name + "-triangles.bin"), bytes);
    }

    public void Write(string folder)
    {
        if (triangles.Count == 0)
        {
            corners.AddRange(new float[24]);
            triangles.AddRange(new[] { 0, 1, 2 });
        }
        Raw(folder, "met", corners.ToArray(), triangles.ToArray());
        int Laid(string name, int count)
        {
            var (own, more, corner, tris) = ShoreSignCards.Cards(count);
            var c = new List<float>();
            for (int i = 0; i < own.Count; i++) c.AddRange(new[] { own[i].x, own[i].y, own[i].z, more[i].x, more[i].y, more[i].z, corner[i].x, corner[i].y });
            Raw(folder, name, c.ToArray(), tris.ToArray());
            return tris.Count;
        }
        int sign = Laid("sign", cards), path = Laid("path", HeardStar.PathCards);
        var gull = new GullShape();
        Floats(Path.Combine(folder, "gull-vertices.bin"), Enumerable.Range(0, gull.at.Count).SelectMany(k => new[] { gull.at[k].x, gull.at[k].y, gull.at[k].z, gull.ways[k].x, gull.ways[k].y, gull.ways[k].z, gull.looks[k].r, gull.looks[k].g, gull.looks[k].b, gull.looks[k].a }));
        Ints(Path.Combine(folder, "gull-triangles.bin"), gull.tris.ToArray());
        File.WriteAllText(Path.Combine(folder, "crossing.json"), $"{{ \"gull\": {gull.tris.Count}, \"gulls\": [{string.Join(", ", gulls)}], \"met\": {triangles.Count}, \"cards\": {sign}, \"path\": {path}, \"signs\": [{string.Join(", ", signs)}], \"rocks\": [{string.Join(", ", rocks)}] }}");
    }
}
