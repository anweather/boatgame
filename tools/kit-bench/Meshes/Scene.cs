// A whole place on its worked test ground as one thing for the bench to picture from an eye in it: its buildings, walls, fences, racks and works by the game's own drawing (QuarterPieces.Village: whole near the eye, plain past it, its far shapes past that), the ground as the core works it (its heights, fine near the eye and coarser out, under a painting of its looks and palette a ring), its people at an hour (Place.folk) and those a view asks for, the grass blades and scattered stones round the eye, and the water as a plane, lifted by the place's swell. It names no place: what is a place's own comes from the list of them (PlaceList). Stand-ins, no game code: the ground's shading (a painting a ring, no ground shader), the stones (boxes), the trees (a trunk and cards of leaves; a palm on its own lean with its fronds, a breadfruit for the home island's forest; a mangrove on its prop roots, in the plant kit's own colours for it), the people (People.cs) and the water (a glossy face with a few standing ripples, how deep it lies under each point and how shut in it is beside it).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public interface IScene
{
    IEnumerable<Scene.Plain> Plains { get; }
}

public sealed class Scene : IScene
{
    public sealed class Plain
    {
        public string look, paint;
        public Color colour;
        public float smoothness = -1f;
        public bool twoSided, even;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();
        public readonly List<Vector2> own = new();
        public Picture painted;
        public int frame = -1;

        public Vector2 At(int i) => own.Count > 0 ? own[i] : painted != null ? painted.At(vertices[i]) : Vector2.zero;

        public void Laid(List<Vector3> at, List<Vector3> facing, List<int> three)
        {
            for (int i = 0; i < three.Count; i += 3) Face(at[three[i]], at[three[i + 1]], at[three[i + 2]], facing[three[i]], facing[three[i + 1]], facing[three[i + 2]]);
        }

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
        {
            int at = vertices.Count;
            bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), na) < 0f;
            vertices.Add(a);
            vertices.Add(turned ? c : b);
            vertices.Add(turned ? b : c);
            normals.Add(na);
            normals.Add(turned ? nc : nb);
            normals.Add(turned ? nb : nc);
            for (int i = 0; i < 3; i++) triangles.Add(at + i);
        }
    }

    public sealed class Picture
    {
        public string name;
        public Vector2 from;
        public float across;
        public int size;
        public Color[] pixels;

        public Vector2 At(Vector3 p) => new((p.x - from.x) / across, (p.z - from.y) / across);
    }

    public sealed class Ask
    {
        public string key;
        public Vector3 eye, at;
        public float reach = 400f, whole = 75f, plain = QuarterPieces.MiddleTo;
        public float hour = float.NaN;
        public float[] seconds = { 0f };
        public string[] rooms = Array.Empty<string>();
        public float cut = float.NaN, rock, time = float.NaN;
        public bool water = true, shade, hovers, thin, trodden, afar;
        public string trade, beasts;
        public RopePictured.Drawn rope;
        public HomeStorm storm = HomeStorm.Calm;
        public HomeVillageAlive lived;
        public float rain = -1f;
        public Vector3 fall = Vector3.down;
        public readonly List<PlacePerson> figures = new();
    }

    const float Offing = 1400f, OffingRound = 260f;
    const float StonesTo = 90f, BladesTo = 42f, AboveFrom = 14f;
    const float CliffFrom = 3f, CliffPast = 33f, SteepAs = 1.3f;
    const float NoonFrom = 9.5f, NoonTo = 15.5f;
    const int Shades = 32;

    readonly MadePlace place;
    readonly ITestGround ground;
    readonly SettlementPlan plan;
    readonly Dictionary<string, Plain> plain = new();
    public readonly List<KitMesh> built = new();
    public Vector3 lo, hi;

    public readonly List<(Vector3 at, float reach)> canopies = new();
    public readonly List<(Vector3 at, float size, string look, float much)> lamps = new();
    public readonly List<(Vector3 at, float size)> smokes = new();
    const float PaneShare = 0.12f, PaneThick = 0.15f;

    FolkLaid folk;

    public IEnumerable<Plain> Plains => folk == null ? plain.Values : plain.Values.Concat(folk.frames);

    public float WaterLevel => ground.Water;
    public PlaceColumn? Column => place.column;
    public bool Ship => place.ship != null;
    public PlaceGlow[] Shines => Ship ? place.glows.Concat(ShipScene.Glows).ToArray() : place.glows;

    public readonly List<(KitStorey room, Func<Vector3, Vector3> world, Quaternion turn, int building)> storeys = new();
    readonly List<(KitRecipe recipe, SettlementBuilding h, Vector3 corner, Quaternion turn)> made = new();
    public readonly Ask ask;

    public Vector3 In(Vector3 p)
    {
        if (ask.rooms.Length == 0) return new Vector3(p.x, FloorAt(p.x, p.z) + p.y, p.z);
        var (_, h, corner, turn) = made[0];
        return corner + turn * new Vector3(h.mirrored ? h.wide - p.x : p.x, p.y, p.z);
    }

    int lit;

    void Lit(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        foreach (var l in r.storeys)
            if (l.flame is { } flame) Flames(corner + turn * (mirrored ? new Vector3(r.frontage - flame.x, flame.y, flame.z) : flame), Mathf.RoundToInt(corner.x * 31f));
        lit++;
        foreach (var l in r.storeys) storeys.Add((l, p => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p), turn, lit));
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add((W(c.at), c.reach));
        foreach (var g in r.glows.Where(g => g.look == CityLooks.SmokeHole)) smokes.Add((W(g.at), g.size.x));
        foreach (var g in r.glows.Where(g => g.look != CityLooks.SmokeHole)) lamps.Add((W(g.at), Mathf.Max(g.size.x, g.size.z), g.look, g.shape == SolidShape.Box && g.look == CityLooks.Glow && !Lantern(g) ? PaneShare : 1f));
    }

    static bool Lantern(KitSolid g) => Mathf.Abs(g.size.x - g.size.z) < 0.001f;

    void Flames(Vector3 at, int seed)
    {
        for (int k = 0; k < 11; k++)
        {
            var s = Skin(k % 3 == 0 ? "heart fire glow" : "fire glow", "", k % 3 == 0 ? new Color(1f, 0.72f, 0.22f) : new Color(0.95f, 0.36f, 0.06f), 0f, true);
            float a = 2.4f * k, out_ = 0.03f + 0.018f * k, high = 0.25f - 0.016f * k + 0.06f * TestGround.Hash(k, seed, 9601), wide = 0.026f;
            var foot = at + new Vector3(Mathf.Cos(a) * out_, -0.14f, Mathf.Sin(a) * out_);
            var side = new Vector3(Mathf.Sin(a), 0f, -Mathf.Cos(a)) * wide;
            var top = foot + new Vector3(0.03f * TestGround.Hash(k, seed, 9602), high, 0.03f * TestGround.Hash(k, seed, 9603));
            var waist = Vector3.Lerp(foot, top, 0.35f);
            foreach (var over in new[] { side, Vector3.Cross(side, Vector3.up) })
            {
                s.Face(foot - over * 0.6f, waist - over, waist + over, Vector3.up, Vector3.up, Vector3.up);
                s.Face(foot - over * 0.6f, waist + over, foot + over * 0.6f, Vector3.up, Vector3.up, Vector3.up);
                s.Face(waist - over, top, waist + over, Vector3.up, Vector3.up, Vector3.up);
            }
        }
    }

    void Shipped(PlaceShip ship)
    {
        var dress = new ShipDress { age = ShipAge.New, stage = (ShipStage)(ship.stage - 1), sailsSet = ship.stage > (int)ShipStage.SailsAndName, braced = 0f };
        var mesh = new KitMesh();
        foreach (var p in ShipMade.Pieces(dress))
        {
            mesh.Add(p.recipe, ship.at, ship.turn);
            foreach (var g in p.recipe.glows) lamps.Add((ship.at + ship.turn * g.at, Mathf.Max(g.size.x, g.size.z), g.look, 1f));
        }
        built.Add(mesh);
    }

    PlaceMoment moment;

    void Live()
    {
        moment = place.alive(ask.time, lamps.Select(l => l.at).ToList());
        var still = plain.Values.Where(p => p.look != "water").ToList();
        foreach (var m in built)
            foreach (var k in m.skins)
                for (int i = 0; i < k.vertices.Count; i++) k.vertices[i] = moment.moved(k.vertices[i], k.look);
        foreach (var p in still)
            for (int i = 0; i < p.vertices.Count; i++) p.vertices[i] += Vector3.up * moment.lift(p.vertices[i].x, p.vertices[i].z);
        for (int k = 0; k < lamps.Count; k++)
        {
            var (at, size, look, much) = lamps[k];
            var sway = moment.sways(k);
            lamps[k] = (at + new Vector3(sway.x, moment.lift(at.x, at.z), sway.y), size, look, much);
        }
        int salt = 0;
        foreach (var (at, size, mist) in moment.spray)
            if (mist) Leaves(Skin("thrown mist", "", new Color(0.9f, 0.95f, 0.98f), 0.2f, true), at, Vector3.one * size * 1.9f, 26, 0.035f + 0.05f * size, 97 * ++salt);
            else Ball(Skin("thrown water", "", new Color(0.88f, 0.94f, 0.97f), 0.3f), at, new Vector3(size, size * 3f, size), 6);
    }

    public Vector3 Seen(Vector3 p)
    {
        var at = In(p);
        return moment == null || ask.hovers ? at : at + Vector3.up * moment.lift(at.x, at.z);
    }

    static void CutOff(KitMesh m, float high)
    {
        foreach (var k in m.skins)
        {
            var kept = new List<int>();
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                var ring = new List<int>();
                for (int c = 0; c < 3; c++)
                {
                    int p = k.triangles[i + c], q = k.triangles[i + (c + 1) % 3];
                    float a = k.vertices[p].y - high, b = k.vertices[q].y - high;
                    if (a <= 0f) ring.Add(p);
                    if (a * b >= 0f) continue;
                    ring.Add(k.vertices.Count);
                    k.vertices.Add(Vector3.Lerp(k.vertices[p], k.vertices[q], a / (a - b)));
                    k.normals.Add(Vector3.Lerp(k.normals[p], k.normals[q], a / (a - b)).normalized);
                }
                for (int c = 2; c < ring.Count; c++) kept.AddRange(new[] { ring[0], ring[c - 1], ring[c] });
            }
            k.triangles.Clear();
            k.triangles.AddRange(kept);
        }
        m.thatch.vertices.Clear();
        m.thatch.normals.Clear();
        m.thatch.uvs.Clear();
        m.thatch.triangles.Clear();
    }

    void Built(KitRecipe r, SettlementBuilding h, Vector3 corner, Quaternion turn, KitMesh whole, bool furnished)
    {
        var mesh = float.IsNaN(ask.cut) ? whole : new KitMesh();
        mesh.Add(r, corner, turn, h.mirrored);
        if (furnished) mesh.AddInside(r, corner, turn, h.mirrored);
        if (mesh == whole) return;
        CutOff(mesh, corner.y + ask.cut);
        built.Add(mesh);
    }

    (Vector2 eye, Vector2 at) SideBySide()
    {
        float x = 0f;
        foreach (var name in ask.rooms)
        {
            var h = Named(name);
            var r = SettlementKinds.Make(h, CottageDress.Below(h, ground.Height));
            var corner = new Vector3(x, 0f, 0f);
            Built(r, h, corner, Quaternion.identity, null, true);
            Lit(r, corner, Quaternion.identity, h.mirrored);
            x += h.wide + 0.5f;
        }
        lo = new Vector3(-1f, -1f, -2f);
        hi = new Vector3(x + 1f, 7f, 11f);
        return default;
    }

    SettlementBuilding Named(string name) => plan.buildings.Exists(b => b.household.name == name) ? plan.buildings.Find(b => b.household.name == name) : throw new ArgumentException($"no building {name} in {ask.key}: one of {string.Join(", ", plan.buildings.Select(b => b.household.name))}");

    public bool Row => ask.rooms.Length > 1;

    bool OnTheFjord => ask.key.StartsWith(FjordTestGround.Key);

    public Scene(Ask ask, NewVillageScene newVillage = null)
    {
        this.ask = ask;
        place = newVillage == null ? PlaceList.Find(ask.key) : new MadePlace(ask.key, () => new SettlementPlan(ask.key), () => newVillage) { glows = newVillage.Glows };
        TradeScene.Bare(ask.trade != null);
        plan = place.Plan;
        ground = newVillage ?? TestGrounds.Use(ask.key);
        if (Row)
        {
            if (float.IsNaN(ask.cut)) throw new ArgumentException("several buildings side by side are seen cut open: --cut metres");
            SideBySide();
            return;
        }
        bool within = ask.rooms.Length > 0;
        void Make(SettlementBuilding h)
        {
            var (corner, turn) = place.stands(h, ask.rock);
            made.Add((SettlementKinds.Make(h, CottageDress.Below(h, ground.Height)), h, corner, turn));
        }
        if (within) Make(Named(ask.rooms[0]));
        Vector3 from = In(ask.eye), to = In(ask.at);
        Vector2 eye = new(from.x, from.z), at = new(to.x, to.z);
        float reach = within ? Mathf.Min(ask.reach, 60f) : ask.reach, wholeTo = within ? Mathf.Min(ask.whole, 26f) : ask.whole;
        float Off(Vector2 p) => Vector2.Distance(p, eye);
        foreach (var h in plan.buildings.Where(b => b.kit != null && Off(b.at) <= Mathf.Max(reach, 120f) && (!within || b.household.name != ask.rooms[0]))) Make(h);
        bool lives = place.alive != null && !float.IsNaN(ask.time);
        var then = lives ? place.alive(ask.time, Array.Empty<Vector3>()) : null;
        var pieces = plan.pieces.Select(p => (recipe: then?.piece(p.recipe) ?? p.recipe, p.corner, p.turn)).ToList();
        if (ask.trade != null) pieces.AddRange(TradeScene.Of(ask.trade));
        SettlementPlan Part(Func<Vector2, bool> holds, bool kits)
        {
            var p = new SettlementPlan(ask.key);
            p.buildings.AddRange(plan.buildings.Where(b => holds(b.at) && (kits || b.kit == null)));
            p.bounds.AddRange(plan.bounds.Where(b => holds(b.line[0])));
            p.gates.AddRange(plan.gates.Where(g => holds(g.at)));
            p.racks.AddRange(plan.racks.Where(r => holds(r.from)));
            p.boats.AddRange(plan.boats.Where(b => holds(b.at)));
            p.things.AddRange(plan.things.Where(t => holds(t.at)));
            p.pieces.AddRange(pieces.Where(t => holds(new Vector2(t.corner.x, t.corner.z))));
            return p;
        }
        if (ask.thin) Thin(from, to);
        else AsLaid();
        void AsLaid()
        {
            var near = newVillage?.Near() ?? QuarterPieces.Village(Part(p => Off(p) <= wholeTo, false), ground.Height);
            built.Add(near);
            foreach (var (r, h, corner, turn) in made.Where(m => Off(m.h.at) <= wholeTo)) Built(r, h, corner, turn, near, Off(h.at) <= Mathf.Max(QuarterPieces.InsideTo, h.deep));
            var mid = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, true);
            built.Add(KitMesh.LaidAs(mid, () => QuarterPieces.Village(Part(p => Off(p) > wholeTo && Off(p) <= Mathf.Min(reach, ask.plain), true), ground.Height)));
            var far = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, true, QuarterPieces.SkylineLeast);
            if (reach > ask.plain) built.Add(KitMesh.LaidAs(far, () => QuarterPieces.Village(Part(p => Off(p) > Mathf.Max(wholeTo, ask.plain) && Off(p) <= reach, true), ground.Height)));
        }
        bool offing = reach > Offing;
        var middle = offing ? at : Vector2.Lerp(eye, at, 0.5f);
        float half = within ? 30f : offing ? OffingRound : Mathf.Min(reach, 40f + Vector2.Distance(eye, at));
        lo = new Vector3(middle.x - half, within ? from.y - 12f : -4f, middle.y - half);
        hi = new Vector3(middle.x + half, within ? from.y + 26f : Mathf.Max(45f, 5f + plan.pieces.Select(p => p.corner.y).DefaultIfEmpty(0f).Max()), middle.y + half);
        foreach (var b in plan.buildings) _ = TestGrounds.LookAt(ground, b.at.x, b.at.y);
        if (newVillage != null) plan.pieces.AddRange(newVillage.Pieces);
        foreach (var (r, h, corner, turn) in made) Lit(r, corner, turn, h.mirrored);
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        if (place.ship is { } ship) Shipped(ship);
        if (ask.trodden && !within) Trodden(eye);
        bool above = newVillage != null && ask.eye.y >= AboveFrom;
        if (ask.trodden && !within) Trodden(eye);
        if (OwnRock) Rock(from);
        else Ground(above ? at : eye, above ? null : (at - eye).normalized, within ? 3 : 5);
        if (!within && OnTheFjord) Beyond();
        if (!OwnRock && (!within || ask.water)) Water(eye);
        if (!OwnRock) Scattered(eye, within ? 80f : Mathf.Max(1500f, reach));
        if (!within && place.surf != null) Surf(eye, place.surf(), new Color(0.94f, 0.9f, 0.82f));
        if (ask.afar && place.afar != null)
            foreach (var (a, b, c, colour) in place.afar())
            {
                var n = Vector3.Cross(c - a, b - a).normalized;
                if (n.y < 0f) n = -n;
                Shade("afar", "", colour, 0f, true).Face(a, b, c, n, n, n);
            }
        if (OwnRock) (lo.y, hi.y) = (from.y - 45f, from.y + 60f);
        else if (newVillage == null) Blades(eye);
        else NewIsland(newVillage, eye, above);
        Glows(eye, reach);
        bool rains = ask.rain >= 0f && !within;
        if (rains) Wet(middle);
        if (rains && ask.rain > 0f) Drips(from);
        if (ask.storm.Any) ReadyFor(ask.storm);
        if (!float.IsNaN(ask.hour) && newVillage == null) Inhabited(from, eye, reach, rains && ask.rain > 0.3f);
        if (folk == null && ask.seconds.Length > 1) throw new ArgumentException($"nobody in {ask.key} lives by the clock: --film has nothing to move");
        People(ask.figures.Select(f => new PlacePerson(In(f.at), f.turn + (within ? made[0].h.Turn : 0f), f.pose, f.number, f.tall)));
        if (lives) Live();
        if (ask.rope != null) Roped(ask.rope);
    }

    void Roped(RopePictured.Drawn rope)
    {
        var mesh = new KitMesh();
        mesh.skins.AddRange(rope.things);
        built.Add(mesh);
        for (int i = 0; i + 2 < rope.people.Count; i += 3)
        {
            var (a, na, c) = rope.people[i];
            Skin($"person {c.r} {c.g} {c.b}", "", new Color(c.r / 255f, c.g / 255f, c.b / 255f), 0.12f, true).Face(a, rope.people[i + 1].at, rope.people[i + 2].at, na, rope.people[i + 1].way, rope.people[i + 2].way);
        }
    }

    void ReadyFor(HomeStorm storm)
    {
        var moving = new KitMesh();
        foreach (var (recipe, corner, turn) in FolkLaid.Moving(storm))
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            moving.Add(recipe, corner, by);
            Lit(recipe, corner, by, false);
        }
        built.Add(moving);
    }

    public WetGround wet;
    const float WetCell = 0.2f, DripsTo = 30f;
    const int WetSize = 640;

    public bool Sandy => FolkLaid.OnSand(ask.key);

    void Wet(Vector2 middle) => wet = WetGround.Of((x, z) => ground.Height(Mathf.Clamp(x, 0f, ground.Size), Mathf.Clamp(z, 0f, ground.Size)), middle, WetCell, WetSize, ground.Water);

    public static WetStuff StuffOf(string look, bool sandy) => look.Split(' ')[0] switch
    {
        "ground" or "wet" => sandy ? WetStuff.Sand : WetStuff.Earth,
        "person" => look.StartsWith("person cloth") || look is "person linen" or "person sack" ? WetStuff.Cloth : look is "person straw" or "person basket" ? WetStuff.Reed : WetStuff.Skin,
        "leaf" or "frond" or "rib" or "blade" or "canopy" or "mangrove" or "coconut" => WetStuff.Leaf,
        "bark" or "palm" => WetStuff.RawWood,
        _ => WetStuff.Dry,
    };

    bool Under(Vector3 at, float most, out (Vector3 at, float reach) cap)
    {
        cap = default;
        foreach (var c in canopies)
        {
            float rise = c.at.y - at.y;
            if (rise < 1.5f || rise > most) continue;
            var over = at - ask.fall * (rise / -ask.fall.y);
            if (new Vector2(over.x - c.at.x, over.z - c.at.z).magnitude > c.reach * 0.9f) continue;
            cap = c;
            return true;
        }
        return false;
    }

    IEnumerable<PlacePerson> InTheRain(IEnumerable<PlacePerson> dry)
    {
        const float Room = 0.45f;
        (int, int) Cell(float x, float z) => (Mathf.FloorToInt(x / Room), Mathf.FloorToInt(z / Room));
        var stands = new HashSet<(int, int)>();
        foreach (var v in built[0].skins.SelectMany(k => k.vertices))
            if (!stands.Contains(Cell(v.x, v.z)) && v.y - FloorAt(v.x, v.z) is > 0.3f and < 1.7f) stands.Add(Cell(v.x, v.z));
        var taken = new List<Vector2>();
        foreach (var p in dry)
        {
            var at = p.at;
            if (Under(at, 60f, out _) || p.pose is PlacePose.Swim or PlacePose.Swing)
            {
                yield return p;
                continue;
            }
            if (PlacePerson.Seated(p.pose) || p.pose is PlacePose.Floor) continue;
            float luck = 0.5f + 0.5f * TestGround.Hash(p.number, Mathf.RoundToInt(at.x * 3f), 9701);
            if (luck > 0.84f)
            {
                yield return new PlacePerson(at, p.turn, PlacePose.Sack, p.number, p.tall, p.cloth, p.old);
                continue;
            }
            if (luck > 0.7f) continue;
            var near = canopies.Where(c => c.at.y - at.y is > 1.8f and < 7f && c.reach > 1.2f).OrderBy(c => new Vector2(c.at.x - at.x, c.at.z - at.z).sqrMagnitude).Take(4).ToList();
            bool stood = false;
            foreach (var c in near)
            {
                for (int k = 0; k < 9 && !stood; k++)
                {
                    float a = 0.7f * k + 6.28f * luck, off = c.reach * (0.5f + 0.06f * (k % 4));
                    var spot = new Vector2(c.at.x + Mathf.Cos(a) * off, c.at.z + Mathf.Sin(a) * off);
                    var foot = new Vector3(spot.x, FloorAt(spot.x, spot.y), spot.y);
                    if (Mathf.Abs(foot.y - at.y) > 0.6f || !Under(foot, 8f, out _) || taken.Any(t => Vector2.Distance(t, spot) < 0.62f) || plan.buildings.Any(b => Vector2.Distance(b.at, spot) < 0.5f * Mathf.Min(b.wide, b.deep) + 0.3f)) continue;
                    if (stands.Contains(Cell(spot.x, spot.y))) continue;
                    taken.Add(spot);
                    stood = true;
                    yield return new PlacePerson(foot, 90f - a / Mathf.Deg2Rad + 75f * TestGround.Hash(p.number, k, 9703), PlacePose.Stand, p.number, p.tall, p.cloth, p.old);
                }
                if (stood) break;
            }
        }
    }

    void Drips(Vector3 eye)
    {
        const int Ways = 72;
        var s = Skin("rim drip", "", Color.white, 0f, true);
        int seed = 0;
        foreach (var c in canopies.Where(c => new Vector2(c.at.x - eye.x, c.at.z - eye.z).magnitude < DripsTo + c.reach))
        {
            var rim = new Vector3[Ways];
            var far = new float[Ways];
            foreach (var skin in built[0].skins.Where(k => KitWetLooks.Of(k.look) == WetStuff.CapSkin || KitWetLooks.Of(k.look) == WetStuff.Thatch || k.look.StartsWith("cap.")))
                foreach (var v in skin.vertices)
                {
                    float x = v.x - c.at.x, z = v.z - c.at.z, d = Mathf.Sqrt(x * x + z * z);
                    if (d < c.reach * 0.6f || d > c.reach * 1.35f || Mathf.Abs(v.y - c.at.y) > 0.5f * c.reach + 1.5f) continue;
                    int k = Mathf.Clamp((int)((MathF.Atan2(z, x) / 6.2832f + 0.5f) * Ways), 0, Ways - 1);
                    if (d <= far[k]) continue;
                    far[k] = d;
                    rim[k] = v;
                }
            for (int k = 0; k < Ways; k++)
            {
                if (far[k] <= 0f || TestGround.Hash(k, seed, 9711) > 0.5f) continue;
                Vector3 top = rim[k] + Vector3.down * 0.03f, foot = new(top.x, FloorAt(top.x, top.z), top.z);
                float d = Vector3.Distance(eye, foot);
                if (d > DripsTo || d < 1f || Under(top + Vector3.down * 0.4f, 60f, out var over) && over.at.y < top.y + 6f) continue;
                var side = Vector3.Cross(Vector3.up, foot - eye).normalized * Mathf.Max(0.004f, 0.0006f * d);
                seed++;
                float tall = top.y - foot.y;
                int from = s.vertices.Count;
                s.Face(top - side, top + side, foot + side, Vector3.up, Vector3.up, Vector3.up);
                s.Face(top - side, foot + side, foot - side, Vector3.up, Vector3.up, Vector3.up);
                for (int i = from; i < s.vertices.Count; i++)
                {
                    var v = s.vertices[i];
                    s.own.Add(new Vector2(seed + (Vector3.Dot(v - foot, side) > 0f ? 0.98f : 0.02f), top.y - v.y));
                }
            }
        }
    }

    void Thin(Vector3 eye, Vector3 at)
    {
        var town = ThinKept.Read(ask.key, ask.eye);
        if (town == null)
        {
            var laid = new TownLight(plan, ground.Height, place.sightMost);
            town = laid.Seen(eye);
            Console.WriteLine(ThinKept.Said(laid, eye, at));
        }
        built.Add(town);
        built.Add(new KitMesh());
    }

    void Inhabited(Vector3 from, Vector2 eye, float reach, bool rains)
    {
        folk = FolkLaid.Of(ask.key, ask.hour, ask.seconds, from, ask.storm, ask.lived, ask.beasts, In(ask.at));
        if (folk != null) Surf(new Vector2(from.x, from.z), folk.surf, new Color(0.8f, 0.92f, 1f));
        if (folk != null && folk.things.Count > 0)
        {
            var brought = new KitMesh();
            foreach (var (recipe, at, turn) in folk.things) brought.Add(recipe, at, turn);
            built.Add(brought);
        }
        if (folk != null)
            foreach (var (lantern, frame) in folk.lanterns)
            {
                if (frame != 0) continue;
                lamps.Add((lantern, 0.34f, CityLooks.Glow, 1f));
                Ball(Skin("lamp glow", "", new Color(1f, 0.66f, 0.27f), 0f, true), lantern, new Vector3(0.13f, 0.1f, 0.13f), 8);
            }
        foreach (var held in (ask.beasts ?? "").Split('+').Where(w => w.StartsWith("lamp:", StringComparison.Ordinal)))
        {
            var n = held[5..].Split(':').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            var lit = In(new Vector3(n[0], n[1], n[2]));
            lamps.Add((lit, 0.34f, CityLooks.Glow, 1f));
            float big = n.Length > 3 ? n[3] : 1f;
            Ball(Skin("lamp glow", "", new Color(1f, 0.66f, 0.27f), 0f, true), lit, new Vector3(0.09f, 0.13f, 0.09f) * big, 8);
        }
        if (folk != null || place.folk == null) return;
        var hour = Hour;
        People((rains && !Clothes ? InTheRain(place.folk(hour)) : place.folk(hour)).Where(p => (ask.rope == null || RopeGround.One(0, p.at, 0f).Off(0f, 0.6f) >= RopePictured.StandsClear) && Vector2.Distance(new Vector2(p.at.x, p.at.z), eye) is > 2.2f and var far && far < reach));
    }

    void NewIsland(NewVillageScene village, Vector2 eye, bool above)
    {
        foreach (var p in village.Palms()) Palm(new TestTree(p.foot, p.height, PalmPlan.CrownReach(p.height), 0f, p.lean, p.leanTurn, 0.5f + 0.5f * TestGround.Hash(Mathf.RoundToInt(p.foot.x * 13f), Mathf.RoundToInt(p.foot.z * 7f), 9611), TestTreeKind.Broadleaf, TestSpecies.Palm, 1f), Vector2.Distance(eye, p.Foot));
        if (village.laid != null) folk = float.IsNaN(village.hour) ? null : FolkLaid.NewHome(village, ask.seconds, new Vector3(eye.x, 5f, eye.y));
        else People(village.People().Select(p => new PlacePerson(p.foot, p.turn, p.sitting ? PlacePose.Floor : PlacePose.Stand, p.seed, p.high)));
        if (!above) Turf(eye);
        if (village.Rock == null) return;
        var from = new Vector3(eye.x - village.shift.x, 6f, eye.y - village.shift.y);
        foreach (var c in village.Rock.cubes) Rock(c.levels[Mathf.Min(DoorRock.Levels - 1, DoorRock.LevelAt(c, from) + 1)], new Vector3(village.shift.x, 0f, village.shift.y));
        if (village.way != null)
        {
            TheirShip(village);
            return;
        }
        var ship = EveningDoorIsle.Anchorage + village.shift;
        Shipped(new PlaceShip(new Vector3(ship.x + 26f, -ShipPlan.Waterline, ship.y + 62f), Quaternion.Euler(0f, 74f, 0f), (int)ShipStage.SailsAndName));
    }

    void TheirShip(NewVillageScene village)
    {
        var way = village.way;
        way.Show(way.world);
        int bare = way.Rising?.BareYards ?? 0;
        var mesh = new KitMesh();
        foreach (var p in ShipMade.Pieces(new ShipDress { age = ShipAge.LastNight, stage = ShipStage.SailsAndName, sailsSet = false, braced = 0f }))
        {
            if (p.sail && (bare >> p.mast & 1) != 0) continue;
            mesh.Add(p.recipe, way.ship.at, way.ship.turn);
            foreach (var g in p.recipe.glows) lamps.Add((way.ship.at + way.ship.turn * g.at, Mathf.Max(g.size.x, g.size.z), g.look, 1f));
        }
        built.Add(mesh);
        if (!way.told.land.there) return;
        var land = way.told.land;
        var (vertices, normals, triangles) = (new List<Vector3>(), new List<Vector3>(), new List<int>());
        ShoreLine.Tube(ShoreLine.Points(way.ship.World(ShoreLine.AtTheBow), land.shore, land.inland, 0f, way.ground.height), 6, vertices, normals, triangles);
        Skin("rope", "", new Color(0.55f, 0.46f, 0.32f), 0.05f, true).Laid(vertices, normals, triangles);
        var stake = land.shore + land.inland * ShoreLine.StakeIn;
        float foot = way.ground.height(stake);
        var post = KitMesh.Made();
        var r = new KitRecipe("plain", "a stake", BuildingRole.Street, true, 0f, 0f, 7) { floor = 0f };
        r.Begin(KitPart.Post, CityLooks.Drift);
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(stake.x, foot - 0.4f, stake.y), new Vector3(stake.x, foot + ShoreLine.StakeHigh + 0.15f, stake.y), 0.11f);
        post.Add(r, Vector3.zero, Quaternion.identity);
        built.Add(post);
    }

    void Rock(DoorRockSkin s, Vector3 shift)
    {
        for (int t = 0; t < s.Faces; t++)
        {
            Vector3 a = s.at[s.tris[t * 3]], b = s.at[s.tris[t * 3 + 1]], c = s.at[s.tris[t * 3 + 2]], m = (a + b + c) / 3f, n = Vector3.Cross(b - a, c - a).normalized;
            if (m.y < -3f) continue;
            float tone = (s.look[t] >> 2 & 7) / 7f, broad = TestGround.Noise((m.x + 300f) / 19f, (m.z + m.y) / 19f, 9701), open = (s.open[s.tris[t * 3]] + s.open[s.tris[t * 3 + 1]] + s.open[s.tris[t * 3 + 2]]) / 765f;
            var stone = Color.Lerp(new Color(0.42f, 0.36f, 0.29f), new Color(0.56f, 0.5f, 0.41f), 0.5f * tone + 0.35f * (broad + 0.5f));
            var c0 = n.y > 0.62f && m.y > 6f ? new Color(0.3f, 0.35f, 0.16f) : m.y < 1.6f ? new Color(0.13f, 0.12f, 0.1f) : stone;
            float lies = Mathf.Lerp(0.5f, 1f, open);
            Shade("cliff", "Earth", new Color(c0.r * lies, c0.g * lies, c0.b * lies), 0.05f).Face(a + shift, b + shift, c + shift, n, n, n);
        }
    }

    static float Told(string name) => float.TryParse(Environment.GetEnvironmentVariable(name), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : float.NaN;

    static readonly float shower = Told("BENCH_SHOWER"), showerEnds = Told("BENCH_SHOWER_ENDS");
    const double Moment = 400.0;
    const float SecondsAnHour = (float)(GameDay.Seconds / 24.0);

    static RainOver Rains => float.IsNaN(shower) ? RainOver.None : new RainOver(Moment - shower, float.IsNaN(showerEnds) ? double.PositiveInfinity : Moment - shower + showerEnds);

    public readonly List<(Vector3 at, float size, float smoke, float hiss)> fires = new();

    static float Falls(double world) => Rains.At(world) ? Mathf.Lerp(0.07f, 0.7f, (float)(world - Rains.from) / 14f) : 0f;

    void Clothed(List<PlacePerson> people, string city)
    {
        var w = new CityWardrobe(System.IO.File.ReadAllBytes(CityFolkPosed.Kept(city)));
        var set = people.Count > 0 && place.inTheRain != null && !float.IsNaN(shower) ? place.inTheRain(Hour) : default;
        var stood = place.folk(Hour).ToList();
        var lives = people.Select(p =>
        {
            var one = place.lives?.Invoke(p) ?? new TownPerson(p);
            int k = stood.FindIndex(o => o.number == p.number);
            if (set.runs != null && k >= 0) (one.rain, one.dry) = (set.runs[k], set.dry[k]);
            return one;
        }).ToList();
        FolkAsked Asked(TownPerson p) => TownDress.Asked(p.who, TownFolkMade.Wears(place, p), p.who.pose is PlacePose.Walk or PlacePose.Carry, TownDress.Who(p.who, false));
        var cuts = TownDress.Cuts(w, new[] { lives.Select(Asked).ToList() });
        List<FolkAsked> At(double world)
        {
            var all = new List<FolkAsked>();
            foreach (var p in lives)
            {
                float now = ask.hour * SecondsAnHour + (float)(world - Moment);
                var m = TownMoment.Of(p, world, now, h => h * SecondsAnHour, Rains);
                if (m.shown <= 0.5f) continue;
                var one = TownDress.At(Asked(p), m, p, world, now / SecondsAnHour);
                if (m.stage != TownStage.There) (one.at, one.heading) = (m.at, new Vector2(Mathf.Sin(m.turn * Mathf.Deg2Rad), Mathf.Cos(m.turn * Mathf.Deg2Rad)));
                one.cut = cuts[one.who];
                all.Add(one);
            }
            return all;
        }
        var from = In(ask.eye);
        var now = new List<FolkNow>();
        var folk = new CityFolk(w);
        for (double world = Moment - (float.IsNaN(shower) ? 1.0 : Mathf.Min(60f, shower + 2f)); world < Moment; world += 0.1)
        {
            folk.weather = new FolkWeather { rain = Falls(world) };
            folk.Now(At(world), world, from, now);
        }
        folk.weather = new FolkWeather { rain = float.IsNaN(shower) && ask.rain > 0.3f ? 0.7f : Falls(Moment) };
        folk.Now(At(Moment), Moment, from, now);
        var posed = new CityFolkPosed(w, true) { wind = new Vector3(0.2f, 0f, 0.1f), clock = Moment };
        int nearer = 0;
        var levels = new Dictionary<int, FolkLevel>();
        foreach (var f in now.Where(f => (f.now.at - from).magnitude < SmallLevels.PeopleShownTo).OrderBy(f => (f.now.at - from).sqrMagnitude))
        {
            var level = levels[f.who] = CityFolk.LevelOf((f.now.at - from).magnitude, nearer, null);
            if (level == FolkLevel.Near) nearer++;
            posed.Lay(f, level, Coloured("folk"));
        }
        int laid = Suppers(city);
        var shown = now.Where(f => levels.ContainsKey(f.who)).ToList();
        int draws = shown.Select(f => (f.build, f.Drawn(levels[f.who], w.builds[f.build]))).Distinct().Count()
            + shown.Where(f => levels[f.who] != FolkLevel.Far).SelectMany(f => new[] { (f.now.act.thing, levels[f.who] == FolkLevel.Less), (f.now.act.other, levels[f.who] == FolkLevel.Less) }).Where(t => t.Item1 is not (PersonThing.None or PersonThing.Net)).Distinct().Count()
            + shown.Where(f => f.cloaked && levels[f.who] is FolkLevel.Near or FolkLevel.Middle).Select(f => f.build).Distinct().Count() * 2;
        var today = TownFolkMade.Parted(place, place.folk(Hour).Select(p => new TownPerson(p)).ToList()).Where(p => p.those.Length > 0).ToList();
        var set_ = place.suppers != null && SupperFire.Shown(ask.hour) ? place.suppers().Where(s => (s.at - from).magnitude < 70f).ToList() : new List<Supper>();
        Console.WriteLine($"COST {ask.key} at {ask.hour:0.0}{(float.IsNaN(shower) ? "" : " in the rain")}: {shown.Count} people; today {today.Sum(p => p.still.triangles.Count / 3)} triangles in {today.Count} draws, now {posed.triangles} in {draws}, and {laid} in {set_.Count + (set_.Any(s => s.kind == SupperKind.Fire) ? 4 : 0)} of supper; {now.Count} of {people.Count} out");
    }

    PlaceHour Hour => ask.hour < NoonFrom ? PlaceHour.Dawn : ask.hour < (float.IsNaN(place.supperFrom) ? NoonTo : place.supperFrom) ? PlaceHour.Noon : PlaceHour.Dusk;

    Action<Vector3, Vector3, Color32> Coloured(string name)
    {
        var three = new List<(Vector3 at, Vector3 way)>();
        return (at, way, c) =>
        {
            three.Add((at, way));
            if (three.Count < 3) return;
            Skin(name + " " + (c.r << 16 | c.g << 8 | c.b).ToString("x6"), "", c, 0.12f, true).Face(three[0].at, three[1].at, three[2].at, three[0].way, three[1].way, three[2].way);
            three.Clear();
        };
    }

    int Suppers(string city)
    {
        if (place.suppers == null || !SupperFire.Shown(ask.hour)) return 0;
        int laid = 0;
        var food = SupperFood.Of(System.IO.File.ReadAllText(System.IO.Path.Combine(CityFolkPosed.Root, "unity", "Assets", "Resources", SupperFood.File + ".txt")), city);
        foreach (var s in place.suppers())
        {
            var shape = SupperThings.Of((SupperLaid)(int)s.kind, food, s.number, SupperFire.Served(ask.hour));
            var turn = Quaternion.Euler(0f, s.turn, 0f);
            var corner = Coloured("supper");
            for (int i = 0; i < shape.points.Count; i++) corner(s.at + turn * shape.points[i], turn * shape.normals[i], shape.colours[i]);
            laid += shape.Triangles;
            if (s.kind != SupperKind.Fire) continue;
            var burns = SupperFire.At(ask.hour, Moment, Rains);
            fires.Add((s.at + Vector3.up * SupperThings.LogsHigh, 0.34f * Mathf.Sqrt(burns.flames), burns.smoke, burns.hiss));
            var at = s.at + Vector3.up * 0.42f;
            Console.WriteLine(FormattableString.Invariant($"supper fire {at.x:0.00} {at.y:0.00} {at.z:0.00} glows {burns.glow:0.00} flames {burns.flames:0.00} smoke {burns.smoke:0.00}"));
        }
        return laid;
    }

    Cast cast;

    bool Clothes => Environment.GetEnvironmentVariable("BENCH_CLOTHES") is { Length: > 0 } && TownDress.Of(ask.key) != null;

    void People(IEnumerable<PlacePerson> people)
    {
        if (Clothes && people.Any())
        {
            Clothed(people.ToList(), TownDress.Of(ask.key));
            return;
        }
        cast ??= Cast.For(ask.key);
        if (cast != null)
        {
            int lit = cast.glows.Count;
            foreach (var p in people) cast.Draw(p, look => Skin(look, "", Color.white, 0.12f, true));
            foreach (var g in cast.glows.Skip(lit))
            {
                lamps.Add((g, 0.16f, CityLooks.Glow, 1f));
                Ball(Skin("lamp glow", "", new Color(1f, 0.8f, 0.52f), 0f, true), g, Vector3.one * 0.05f, 8);
            }
            return;
        }
        var made = new PersonSkins();
        foreach (var p in people) PersonBody.Drawn(p, made, dress: place.dress);
        foreach (var (look, k) in made.all) Skin(look, "", k.colour, 0.15f, true).Laid(k.vertices, k.normals, k.triangles);
    }

    public const string OwnFlame = "kit.homeflame";
    const float LeastSeen = 0.00085f, UsualBall = 0.62f;

    float Balls(string look) => place.glows.Where(g => look.StartsWith(g.look)).Select(g => g.ball).DefaultIfEmpty(UsualBall).First();

    void Glows(Vector2 eye, float reach)
    {
        var lamps = Skin("lamp glow", "", new Color(1f, 0.8f, 0.52f), 0f, true);
        var panes = Skin("window glow", "", new Color(1f, 0.76f, 0.44f), 0f, true);
        void Lit(KitRecipe r, Vector3 corner, Quaternion turn, float mirror, bool own = false)
        {
            foreach (var g in r.glows)
            {
                if (g.look == CityLooks.SmokeHole || g.look.StartsWith(OwnFlame) || own && g.shape == SolidShape.Box && !Lantern(g)) continue;
                var at = g.at;
                if (!float.IsNaN(mirror)) at.x = mirror - at.x;
                at = corner + turn * at;
                if (Vector2.Distance(eye, new Vector2(at.x, at.z)) > reach) continue;
                if (g.shape != SolidShape.Box)
                {
                    float round = Balls(g.look);
                    if (round > 0f) Ball(lamps, at, Vector3.Max(g.size * round, Vector3.one * (Vector2.Distance(eye, new Vector2(at.x, at.z)) * LeastSeen)), 8);
                }
                else if (Lantern(g) && g.look == CityLooks.Glow)
                    for (int k = 0; k < 4; k++)
                    {
                        var by = turn * Quaternion.Euler(0f, 90f * k, 0f);
                        Vector3 n = by * Vector3.forward, up = Vector3.up * (g.size.y * 0.5f), side = by * Vector3.right * (g.size.x * 0.5f), mid = at + n * (g.size.z * 0.5f);
                        lamps.Face(mid - side - up, mid + side - up, mid + side + up, n, n, n);
                        lamps.Face(mid - side - up, mid + side + up, mid - side + up, n, n, n);
                    }
                else if (Mathf.Min(g.size.x, g.size.z) < PaneThick)
                {
                    Vector3 up = Vector3.up * (g.size.y * 0.5f), side = turn * (g.size.x > g.size.z ? Vector3.right * (g.size.x * 0.5f) : Vector3.forward * (g.size.z * 0.5f)), n = Vector3.Cross(side, up).normalized;
                    panes.Face(at - side - up, at + side - up, at + side + up, n, n, n);
                    panes.Face(at - side - up, at + side + up, at - side + up, n, n, n);
                }
            }
        }
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), float.NaN);
        foreach (var (r, h, corner, turn) in made) Lit(r, corner, turn, h.mirrored ? h.wide : float.NaN, ask.rooms.Contains(h.household.name));
    }

    Plain Skin(string look, string paint, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Plain { look = look, paint = paint, colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    Plain Shade(string what, string paint, Color c, float smoothness, bool twoSided = false)
    {
        int R(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * Shades * 2f);
        int r = R(c.r), g = R(c.g), b = R(c.b);
        return Skin($"{what} {r} {g} {b}", paint, new Color(r / (Shades * 2f), g / (Shades * 2f), b / (Shades * 2f)), smoothness, twoSided);
    }

    public TroddenMap trodden;
    public bool Gleams => ground.Palette.wet.g <= ground.Palette.wet.r;
    public TestPalette Colours => ground.Palette;

    void Trodden(Vector2 eye)
    {
        var site = place.trodden?.Invoke() ?? TroddenPlaces.Of(plan, ground is ISettlementGround g ? g.Weather : new Vector2(0f, 1f), Mathf.RoundToInt(plan.buildings.Count > 0 ? plan.buildings[0].at.x * 31f : 1f));
        trodden = TroddenMap.Of(site);
        var p = ground.Palette;
        var bits = TroddenBits.Of(site, trodden, TroddenPlaces.Dressed(new TroddenColours { stone = TroddenColours.Stone(p.shingle, p.earth), earth = p.earth, leaf = p.lush, dry = p.dry }), TroddenPlaces.Closed(plan, at => ground.Height(at.x, at.y), ground.Water));
        int triangles = 0, tiles = 0;
        foreach (var t in TroddenShapes.Tiles(bits, at => ground.Height(at.x, at.y)))
        {
            if (Vector2.Distance(t.middle, eye) > TroddenShapes.SeenTo) continue;
            tiles++;
            triangles += t.tris.Count / 3;
            for (int i = 0; i < t.verts.Count; i += 3) Shade("bit", "", t.colours[i], 0.12f, true).Face(t.verts[i], t.verts[i + 1], t.verts[i + 2], t.normals[i], t.normals[i + 1], t.normals[i + 2]);
        }
        Console.WriteLine($"trodden: map {trodden.wide} x {trodden.deep} at {trodden.texel:0.000} m, {bits.all.Count} bits in the place, {triangles} triangles in {tiles} tiles within {TroddenShapes.SeenTo} m");
    }

    bool Flats(float x, float z) => ground.Palette.wet.g <= ground.Palette.wet.r && ground.Height(x, z) < ground.Water + 0.7f;

    Picture Painting(string name, Vector2 eye, Vector2? way, float from, float to, int size)
    {
        float x0 = Mathf.Max(0f, eye.x - to), z0 = Mathf.Max(0f, eye.y - to), across = Mathf.Max(Mathf.Min(ground.Size, eye.x + to) - x0, Mathf.Min(ground.Size, eye.y + to) - z0), step = across / size;
        var p = new Picture { name = name, from = new Vector2(x0, z0), across = across, size = size, pixels = new Color[size * size] };
        var bed = ground.Palette.bed;
        System.Threading.Tasks.Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                float x = x0 + (i + 0.5f) * step, z = z0 + (j + 0.5f) * step;
                var off = new Vector2(x, z) - eye;
                float d = off.magnitude;
                p.pixels[j * size + i] = bed;
                if (d < from - 3f * step || d > to + 3f * step || d > 6f && way is { } ahead && Vector2.Dot(off, ahead) < 0.1f * d || x > ground.Size || z > ground.Size || ground.Height(x, z) < ground.Water - 1.5f) continue;
                var c = ground.Palette.Of(TestGrounds.LookAt(ground, x, z));
                float grain = trodden != null ? 1f : 1f + 0.07f * TestGround.Noise(x / 3f, z / 3f, 9101) + 0.07f * TestGround.Noise(x / 0.35f, z / 0.35f, 9102) + (Flats(x, z) ? 0.015f : 0.05f) * TestGround.Noise(x / 0.09f, z / 0.09f, 9104);
                p.pixels[j * size + i] = new Color(c.r * grain, c.g * grain, c.b * grain);
            }
        });
        return p;
    }

    float fineness;
    const int Asks = 240;
    const double Quick = 20e-6, Coarsest = 0.3;

    float Fineness(Vector2 eye)
    {
        if (fineness > 0f) return fineness;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < Asks; i++)
        {
            var at = eye + new Vector2(i % 16 - 8f, i / 16 - 8f) * 1.7f;
            _ = ground.Height(at.x, at.y);
            _ = TestGrounds.LookAt(ground, at.x, at.y);
        }
        double each = clock.Elapsed.TotalSeconds / Asks;
        fineness = (float)Math.Max(Coarsest, Math.Min(1.0, Math.Sqrt(Quick * 3.0 / each)));
        if (fineness < 1f) Console.WriteLine($"the ground of {ask.key} takes {each * 1e6:0} millionths of a second a place: painted at {fineness:0.00} of the usual fineness");
        return fineness;
    }

    void Ground(Vector2 eye, Vector2? way, int upTo)
    {
        float fine = place.groundFine, middle = Mathf.Max(420f, 2.2f * fine);
        var ahead = new (float from, float to, float step, float under, int size)[] { (0f, 11f, 0.12f, 0f, 1024), (10.8f, 34f, 0.35f, 0.01f, 1280), (33f, fine, 1f, 0.03f, 1024), (fine - 2f, middle, 2f, 0.1f, 1024), (middle - 4f, ask.reach > Offing ? ask.reach : OnTheFjord ? 2300f : 1500f, ask.reach > Offing ? 3f : 8f, 0.4f, ask.reach > Offing ? 1024 : 512) };
        var allRound = new (float from, float to, float step, float under, int size)[] { (0f, 40f, 0.22f, 0f, 1024), (39.5f, 100f, 0.5f, 0.02f, 1024), (99f, 260f, 1.5f, 0.05f, 1024), (257f, 1200f, 5f, 0.15f, 1024) };
        var rings = way == null ? allRound : ahead;
        _ = ground.Height(eye.x, eye.y);
        _ = TestGrounds.LookAt(ground, eye.x, eye.y);
        for (int ring = 0; ring < Mathf.Min(upTo, rings.Length); ring++)
        {
            var (from, to, step, under, size) = rings[ring];
            int i0 = Mathf.Max(0, Mathf.FloorToInt((eye.x - to) / step)), i1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.x + to) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((eye.y - to) / step)), j1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.y + to) / step));
            if (i1 < i0 || j1 < j0) continue;
            var heights = new float[i1 - i0 + 4, j1 - j0 + 4];
            System.Threading.Tasks.Parallel.For(0, heights.GetLength(0), i =>
            {
                for (int j = 0; j < heights.GetLength(1); j++) heights[i, j] = ground.Height(Mathf.Clamp((i0 + i - 1) * step, 0f, ground.Size), Mathf.Clamp((j0 + j - 1) * step, 0f, ground.Size));
            });
            bool Laid(int i, int j)
            {
                float d = Vector2.Distance(eye, new Vector2((i + 0.5f) * step, (j + 0.5f) * step));
                return d >= from && d <= to && Mathf.Max(heights[i - i0 + 1, j - j0 + 1], heights[i - i0 + 2, j - j0 + 2]) > ground.Water - 1.5f;
            }
            float Drawn(int a, int b)
            {
                float h = heights[a, b], least = h;
                if (place.sheer || OnTheFjord || from < CliffPast || a < 1 || b < 1 || a >= heights.GetLength(0) - 1 || b >= heights.GetLength(1) - 1) return h;
                for (int x = -1; x <= 1; x++)
                    for (int z = -1; z <= 1; z++) least = Mathf.Min(least, heights[a + x, b + z]);
                return h - least > CliffFrom * step ? least : h;
            }
            bool Steep(int i, int j)
            {
                if (step < 1f) return false;
                float p = heights[i - i0 + 1, j - j0 + 1], q = heights[i - i0 + 2, j - j0 + 1], u = heights[i - i0 + 2, j - j0 + 2], v = heights[i - i0 + 1, j - j0 + 2];
                return Mathf.Max(Mathf.Max(p, q), Mathf.Max(u, v)) - Mathf.Min(Mathf.Min(p, q), Mathf.Min(u, v)) > SteepAs * step;
            }
            Vector3 P(int i, int j) => new(i * step, Drawn(i - i0 + 1, j - j0 + 1) - under, j * step);
            Vector3 N(int i, int j)
            {
                int a = i - i0 + 1, b = j - j0 + 1;
                float dx = heights[Mathf.Min(a + 1, heights.GetLength(0) - 1), b] - heights[a - 1, b], dz = heights[a, Mathf.Min(b + 1, heights.GetLength(1) - 1)] - heights[a, b - 1];
                return new Vector3(-dx, 2f * step, -dz).normalized;
            }
            Plain dry = Skin($"ground {ring}", "Earth", Color.white, 0.05f);
            dry.painted = Painting($"ground{ring}", eye, way, from, to, Mathf.RoundToInt(size * Fineness(eye)));
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    if (!Laid(i, j)) continue;
                    var s = Steep(i, j) ? Cliff(i, j, step) : dry;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    Plain Cliff(int i, int j, float step)
    {
        var c = ground.Palette.Of(TestGrounds.LookAt(ground, (i + 0.5f) * step, (j + 0.5f) * step));
        float grain = 1f + 0.1f * TestGround.Noise(i * step / 3f, j * step / 3f, 9101) + 0.05f * TestGround.Hash(i, j, 9103);
        return Shade("cliff", "Earth", new Color(c.r * grain, c.g * grain, c.b * grain), 0.05f);
    }

    void Beyond()
    {
        const float step = 14f, west = -420f, east = 1330f, south = -1400f, north = 1840f;
        int w = Mathf.RoundToInt((east - west) / step), l = Mathf.RoundToInt((north - south) / step);
        var heights = new float[w + 1, l + 1];
        System.Threading.Tasks.Parallel.For(0, w + 1, i =>
        {
            for (int j = 0; j <= l; j++) heights[i, j] = FjordGround.Shape(west + i * step, south + j * step, out _) - 0.6f;
        });
        Vector3 P(int i, int j) => new(west + i * step, heights[i, j], south + j * step);
        var palette = ground.Palette;
        for (int i = 0; i < w; i++)
            for (int j = 0; j < l; j++)
            {
                Vector3 a = P(i, j), b = P(i + 1, j), c = P(i + 1, j + 1), d = P(i, j + 1);
                if (Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y)) < ground.Water - 1f) continue;
                if (a.x > 0f && c.x < ground.Size - step && a.z > 0f && c.z < ground.Size - step) continue;
                var n = Vector3.Cross(c - a, b - a).normalized;
                if (n.y < 0f) n = -n;
                float grain = 1f + 0.12f * TestGround.Hash(i, j, 9109);
                var col = Color.Lerp(palette.rock, Color.Lerp(palette.dry, palette.lush, 0.5f), Mathf.Clamp01((n.y - 0.62f) * 4f));
                var skin = Shade("ground", "Earth", new Color(col.r * grain, col.g * grain, col.b * grain), 0.05f);
                skin.Face(a, b, c, n, n, n);
                skin.Face(a, c, d, n, n, n);
            }
    }

    void Water(Vector2 eye)
    {
        var s = Skin("water", "", new Color(0.17f, 0.25f, 0.28f), 0.9f);
        foreach (var (from, to, step) in new[] { (0f, 66f, 0.5f), (57f, 1800f, 5f), (1790f, ask.reach > Offing ? 1.6f * ask.reach : 0f, 40f) })
        {
            int n = Mathf.CeilToInt(to / step), ox = Mathf.FloorToInt(eye.x / step), oz = Mathf.FloorToInt(eye.y / step);
            Vector3 P(int i, int j) => new(i * step, ground.Water + Lifted(j * step) - (step > 1f ? 0.03f : 0f), j * step);
            Vector3 N(int i, int j)
            {
                float x = i * step, z = j * step, d = Vector2.Distance(eye, new Vector2(x, z)), calm = 0.035f / (1f + d / 60f) * Mathf.Clamp01(1.4f - d / 180f);
                float a = Mathf.Cos(x * 1.9f + z * 0.7f + 2f * TestGround.Noise(x / 6f, z / 6f, 9201)), b = Mathf.Cos(z * 2.3f - x * 0.6f + 2f * TestGround.Noise(x / 5f, z / 5f, 9203));
                return new Vector3(a * calm, 1f, b * calm - (Lifted(z + 0.5f) - Lifted(z - 0.5f))).normalized;
            }
            for (int i = ox - n; i <= ox + n; i++)
                for (int j = oz - n; j <= oz + n; j++)
                {
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step, d = Vector2.Distance(eye, new Vector2(x, z));
                    if (d < from || d > to) continue;
                    if (x > 0f && z > 0f && x < ground.Size && z < ground.Size && step < 1f && ground.Height(x, z) > ground.Water + 0.6f) continue;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                    for (int k = s.own.Count; k < s.vertices.Count; k++) s.own.Add(new Vector2(Deep(s.vertices[k].x, s.vertices[k].z), place?.shut?.Invoke(new Vector2(s.vertices[k].x, s.vertices[k].z)) ?? 0f));
                }
        }
    }

    void Surf(Vector2 eye, IEnumerable<(Vector2[] line, float wide)> lines, Color white)
    {
        var foam = Skin("foam", "", white, 0f, true);
        foreach (var (line, wide) in lines)
            for (int i = 1; i < line.Length; i++)
            {
                float far = Vector2.Distance(eye, line[i]);
                if (far > ask.reach) continue;
                int parts = far < 90f ? 5 : far < 260f ? 3 : 1;
                Vector2 a = line[i - 1], b = line[i], along = (b - a).normalized, side = new(along.y, -along.x);
                for (int k = 0; k < parts; k++)
                {
                    float U(int n) => 0.5f + 0.5f * TestGround.Hash(i * 13 + k, Mathf.RoundToInt(a.x * 3f + n * 71f), 9211);
                    float t0 = k / (float)parts, t1 = (k + 1.25f) / parts, broad = wide * (0.35f + 0.75f * U(1)), up = 0.12f + 0.42f * U(2) * wide / 3f, off = wide * 0.5f * (U(3) - 0.5f);
                    Vector3 P(float t, float across, float high) { var p = Vector2.Lerp(a, b, t) + side * (off + across); return new Vector3(p.x, ground.Water + high, p.y); }
                    foam.Face(P(t0, -broad, 0.05f), P(t1, -broad * U(4), 0.05f), P((t0 + t1) * 0.5f, 0f, up), Vector3.up, Vector3.up, Vector3.up);
                    foam.Face(P(t0, broad * U(5), 0.05f), P(t1, broad, 0.05f), P((t0 + t1) * 0.5f, 0f, up), Vector3.up, Vector3.up, Vector3.up);
                    foam.Face(P(t0, -broad * 0.5f, 0.06f), P(t0, broad * 0.6f, 0.06f), P(t1, broad * 0.4f, 0.09f), Vector3.up, Vector3.up, Vector3.up);
                }
            }
    }

    float Lifted(float z) => place?.swell?.Invoke(z) ?? 0f;

    float Deep(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? 9f : ground.Water - ground.Height(x, z);

    void Scattered(Vector2 eye, float most)
    {
        var scatter = ground.Scatter();
        var r = new KitRecipe("plain", "scatter", BuildingRole.Street, true, 1f, 1f, 1);
        string[] looks = { CityLooks.Damp, CityLooks.Dulled, CityLooks.Rubble };
        int n = 0;
        foreach (var s in scatter.stones)
        {
            float d = Vector2.Distance(eye, new Vector2(s.at.x, s.at.z));
            if (d > (s.laid ? 220f : StonesTo) || (!s.laid && s.size < 0.05f + d * 0.002f)) continue;
            n++;
            string look = looks[Mathf.Clamp((int)(s.tone * 3f), 0, 2)];
            float deep = s.deep > 0f ? s.deep : 0.85f;
            r.near.Add(new KitSolid(s.laid ? SolidShape.Box : SolidShape.Dome, look, -1, s.at + Vector3.up * (s.laid ? 0f : s.size * s.flat * 0.25f), new Vector3(s.size, s.size * s.flat, s.size * deep), Quaternion.Euler(s.tilt, s.turn, 0f), 0));
        }
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        built.Add(mesh);
        foreach (var t in scatter.trees)
        {
            float far = Vector2.Distance(eye, new Vector2(t.foot.x, t.foot.z));
            if (far > Mathf.Min(most, t.species == TestSpecies.Breadfruit || ask.reach > 700f ? Mathf.Max(1500f, ask.reach) : 700f) || t.kind is TestTreeKind.Log or TestTreeKind.Mat) continue;
            Tree(t, far);
        }
        if (wood.near.Count == 0) return;
        var limbs = new KitMesh();
        limbs.Add(wood, Vector3.zero, Quaternion.identity);
        built.Add(limbs);
    }

    void Ball(Plain s, Vector3 at, Vector3 size, int sides)
    {
        Vector3 On(int i, int j)
        {
            float a = 2f * Mathf.PI * i / sides, u = Mathf.PI * j / (sides / 2) - Mathf.PI * 0.5f;
            return new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u));
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < sides / 2; j++)
            {
                Vector3 a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                Vector3 W(Vector3 v) => at + Vector3.Scale(v * (0.85f + 0.2f * TestGround.Hash(Mathf.RoundToInt(v.x * 9f + at.x * 7f), Mathf.RoundToInt(v.y * 9f + v.z * 23f + at.z * 7f), 9301)), size);
                if (j > 0) s.Face(W(a), W(b), W(c), a, b, c);
                if (j < sides / 2 - 1) s.Face(W(a), W(c), W(d), a, c, d);
            }
    }

    void Leaves(Plain s, Vector3 at, Vector3 size, int count, float leaf, int salt)
    {
        for (int k = 0; k < count; k++)
        {
            float U(int n) => 0.5f + 0.5f * TestGround.Hash(salt + k * 5 + n, Mathf.RoundToInt(at.x * 13f + at.z * 7f), 9303);
            float a = 2f * Mathf.PI * U(0), y = 2f * U(1) - 1f, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), deep = 0.62f + 0.42f * U(2);
            var way = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            var p = at + Vector3.Scale(way, size) * deep;
            var turn = Quaternion.Euler(360f * U(3), 360f * U(4), 77f * k);
            Vector3 u = turn * Vector3.right * leaf, v = turn * Vector3.forward * (leaf * 0.7f), n = (way + Vector3.up * 0.4f).normalized;
            s.Face(p - u, p + v, p + u, n, n, n);
            s.Face(p - u, p + u, p - v, n, n, n);
        }
    }

    static float Of(float lo, float hi, int k, TestTree t, int salt) => Mathf.Lerp(lo, hi, 0.5f + 0.5f * TestGround.Hash(k, Mathf.RoundToInt(t.foot.x * 11f + t.foot.z * 5f), salt));

    readonly KitRecipe wood = new("plain", "mangroves", BuildingRole.Street, true, 1f, 1f, 1);

    void Limb(Vector3 a, Vector3 b, float thick)
    {
        var d = b - a;
        wood.near.Add(new KitSolid(SolidShape.Round, d.magnitude > 0f && thick > 0.1f ? "stilt.mangrove" : "stilt.blackwood", -1, (a + b) * 0.5f, new Vector3(thick, d.magnitude * 1.04f, thick), Quaternion.FromToRotation(Vector3.up, d.normalized), 0));
    }

    void Mangrove(TestTree t, float far)
    {
        var pal = FloraPalette.Of(FloraKind.RedMangrove);
        float high = t.height;
        Color Lit(float light) { var c = pal.Leaf(light); return new Color(FloraPalette.Srgb(c.r), FloraPalette.Srgb(c.g), FloraPalette.Srgb(c.b)); }
        var top = t.foot + Vector3.up * (high * 0.42f) + new Vector3(Of(-0.4f, 0.4f, 1, t, 9501), 0f, Of(-0.4f, 0.4f, 2, t, 9501));
        if (far < 230f)
        {
            Limb(t.foot + Vector3.up * (high * 0.13f), top, t.girth * 1.25f);
            int roots = far < 90f ? 9 : 5;
            for (int k = 0; k < roots; k++)
            {
                float a = 6.283f * (k + Of(0f, 0.8f, k, t, 9503)) / roots, reach = high * Of(0.13f, 0.3f, k, t, 9505), from = high * Of(0.1f, 0.27f, k, t, 9507);
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 p0 = t.foot + Vector3.up * from, p1 = p0 + way * (reach * 0.6f) + Vector3.down * (from * 0.18f), p2 = t.foot + way * reach;
                p2.y = Mathf.Min(p2.y, ground.Height(p2.x, p2.z)) - 0.15f;
                Limb(p0, p1, t.girth * 0.42f);
                Limb(p1, p2, t.girth * 0.36f);
            }
            for (int k = 0; k < 4; k++)
            {
                float a = 1.6f * k + t.turn;
                Limb(top + Vector3.down * 0.2f, top + new Vector3(Mathf.Cos(a) * t.crown * 0.27f, high * 0.22f, Mathf.Sin(a) * t.crown * 0.27f), t.girth * 0.55f);
            }
        }
        int heads = far < 230f ? 7 : 4, leaves = far < 45f ? 420 : far < 110f ? 150 : far < 230f ? 54 : 26;
        float leaf = t.crown * (far < 45f ? 0.026f : far < 110f ? 0.044f : far < 230f ? 0.075f : 0.15f);
        for (int k = 0; k < heads; k++)
        {
            float a = 2.4f * k + t.turn, off = t.crown * (k == 0 ? 0f : 0.3f), up = high * (k == 0 ? 0.8f : Of(0.5f, 0.72f, k, t, 9509));
            var at = t.foot + new Vector3(Mathf.Cos(a) * off, up, Mathf.Sin(a) * off);
            var size = new Vector3(t.crown * Of(0.2f, 0.3f, k, t, 9511), high * Of(0.11f, 0.17f, k, t, 9513), t.crown * Of(0.2f, 0.3f, k + 9, t, 9511));
            if (far >= 30f) Ball(Shade("mangrove heart", "", Lit(0.12f), 0.05f), at, size * (far < 110f ? 0.7f : 0.86f), far < 110f ? 8 : 6);
            for (int j = 0; j < 3; j++) Leaves(Shade("mangrove leaf", "", Lit(Mathf.Clamp01(0.2f + 0.25f * j + 0.12f * t.tone)), 0.18f, true), at + Vector3.up * (size.y * 0.13f * (j - 1)), size * (1f + 0.04f * j), leaves / 3, leaf, 100 * k + 31 * j);
        }
    }

    void Breadfruit(TestTree t, float far)
    {
        int heads = far < 200f ? 6 : far < 600f ? 3 : 1;
        float light = 0.75f + 0.5f * t.tone;
        for (int k = 0; k < heads; k++)
        {
            float a = 2.4f * k + t.turn, off = heads == 1 ? 0f : t.crown * 0.24f;
            var at = t.foot + new Vector3(Mathf.Cos(a) * off, t.height * (heads == 1 ? 0.62f : Of(0.52f, 0.78f, k, t, 9611)), Mathf.Sin(a) * off);
            var size = new Vector3(t.crown, t.height * 0.5f, t.crown) * (heads == 1 ? 0.62f : 0.36f);
            var c = Shade("canopy", "", new Color(0.13f * light, 0.27f * light, 0.08f * light), 0.05f, true);
            Ball(c, at, size, far < 200f ? 10 : 6);
            if (far < 200f) Leaves(Shade("leaf", "", new Color(0.2f * light, 0.37f * light, 0.11f * light), 0.1f, true), at, size * 1.06f, far < 90f ? 420 : 110, far < 90f ? 0.2f : 0.42f, 700 * k);
        }
        if (far < 200f) Tapered(Skin("bark", "", new Color(0.62f, 0.6f, 0.55f), 0.05f), t.foot, t.foot + Vector3.up * (t.height * 0.6f), Mathf.Max(0.12f, t.girth * 0.5f), 0.1f, 7);
    }

    void Palm(TestTree t, float far)
    {
        var way = new Vector3(Mathf.Sin(t.turn * Mathf.Deg2Rad), 0f, Mathf.Cos(t.turn * Mathf.Deg2Rad));
        Vector3 On(float s) => t.foot + way * (t.lean * (1f - (1f - s) * (1f - s))) + Vector3.up * (t.height * s);
        var bark = Skin("palm bark", "", new Color(0.56f, 0.49f, 0.4f), 0.05f);
        int parts = far < 60f ? 9 : far < 200f ? 5 : 2;
        for (int k = 0; k < parts; k++)
        {
            float a = (float)k / parts, b = (k + 1f) / parts, round = 0.15f + 0.012f * t.height;
            Tapered(bark, On(a), On(b), round * (1.35f - 0.75f * Mathf.Sqrt(a)), round * (1.35f - 0.75f * Mathf.Sqrt(b)) * (far < 60f ? 0.92f : 1f), far < 60f ? 9 : 5);
        }
        var top = On(1f);
        int fronds = far < 200f ? 19 : 11, pairs = far < 60f ? 20 : far < 200f ? 9 : 4;
        for (int f = 0; f < fronds; f++)
        {
            float a = 6.283f * (f * 0.382f) + t.tone, up = Mathf.Lerp(1.25f, -0.35f, (float)f / fronds), reach = t.crown * Of(0.95f, 1.2f, f, t, 9621);
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-out_.z, 0f, out_.x);
            Vector3 Rib(float s) => top + out_ * (reach * (s - 0.16f * s * s)) + Vector3.up * (reach * (up * s * 0.62f - 0.86f * s * s));
            float young = Mathf.Clamp01(1f - (float)f / fronds), light = 0.8f + 0.35f * young;
            var green = f > fronds - 3 ? new Color(0.5f, 0.4f, 0.2f) : new Color(0.24f * light, 0.42f * light, 0.12f * light);
            var s0 = Shade("frond", "", green, 0.22f, true);
            for (int k = 0; k < pairs; k++)
            {
                float s = 0.1f + 0.9f * k / pairs, wide = reach * 0.27f * Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Min(1f, s * 0.95f + 0.04f), 0.8f)) + 0.05f, each = 0.9f / pairs;
                Vector3 p = Rib(s), q = Rib(s + each * 0.75f), n = Vector3.Cross(q - p, side).normalized;
                if (n.y < 0f) n = -n;
                foreach (float e in new[] { -1f, 1f })
                {
                    var tip = p + side * (e * wide) + (q - p).normalized * (wide * 0.55f) + Vector3.down * (wide * 0.42f);
                    s0.Face(p, q, tip, (n + side * (e * 0.35f)).normalized, (n + side * (e * 0.35f)).normalized, (n + side * (e * 0.6f)).normalized);
                }
                if (far < 60f) Tapered(Shade("rib", "", new Color(0.5f, 0.5f, 0.22f), 0.2f), p, Rib(s + each), 0.028f, 0.02f, 4);
            }
        }
        if (far < 120f && t.height > 5f)
            for (int k = 0; k < 4; k++) Ball(Skin("coconut", "", new Color(0.42f, 0.36f, 0.16f), 0.2f), top + new Vector3(Mathf.Cos(1.7f * k), -0.75f, Mathf.Sin(1.7f * k)) * 0.24f, Vector3.one * 0.14f, 6);
    }

    public static void Tapered(Plain s, Vector3 a, Vector3 b, float ra, float rb, int sides)
    {
        var y = (b - a).normalized;
        var x = Vector3.Cross(y, Mathf.Abs(y.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var z = Vector3.Cross(x, y);
        for (int i = 0; i < sides; i++)
        {
            float p = 6.2832f * i / sides, q = 6.2832f * (i + 1f) / sides;
            Vector3 np = x * Mathf.Cos(p) + z * Mathf.Sin(p), nq = x * Mathf.Cos(q) + z * Mathf.Sin(q);
            s.Face(a + np * ra, b + np * rb, b + nq * rb, np, np, nq);
            s.Face(a + np * ra, b + nq * rb, a + nq * ra, np, nq, nq);
        }
    }

    void Tree(TestTree t, float far)
    {
        if (t.species == TestSpecies.Mangrove)
        {
            Mangrove(t, far);
            return;
        }
        if (t.species == TestSpecies.Palm)
        {
            Palm(t, far);
            return;
        }
        if (t.species == TestSpecies.Breadfruit)
        {
            Breadfruit(t, far);
            return;
        }
        float tone = 0.85f + 0.5f * t.tone;
        bool conifer = t.kind == TestTreeKind.Conifer;
        var green = conifer ? new Color(0.13f * tone, 0.2f * tone, 0.1f * tone) : new Color(0.27f * tone, 0.36f * tone, 0.13f * tone);
        var leaves = Shade("leaf", "", green, 0.05f, true);
        int most = far < 60f ? 1800 : far < 160f ? 260 : 40;
        float leaf = t.crown * (far < 60f ? 0.017f : far < 160f ? 0.045f : 0.13f);
        if (t.kind == TestTreeKind.Shrub)
        {
            Leaves(leaves, t.foot + Vector3.up * (t.height * 0.4f), new Vector3(t.crown * 0.5f, t.height * 0.55f, t.crown * 0.5f), most / 2, leaf * 1.4f, 3);
            return;
        }
        if (far < 160f) Ball(Skin("bark", "", new Color(0.62f, 0.6f, 0.55f), 0.05f), t.foot + Vector3.up * (t.height * 0.4f), new Vector3(Mathf.Max(0.05f, t.girth * 0.5f), t.height * 0.5f, Mathf.Max(0.05f, t.girth * 0.5f)), 6);
        if (t.kind == TestTreeKind.Snag) return;
        for (int k = 0; k < 4; k++)
        {
            float a = 2.4f * k + t.turn, up = conifer ? 0.3f + 0.19f * k : 0.48f + 0.13f * k, wide = t.crown * 0.5f * (conifer ? 1f - 0.22f * k : k == 0 || k == 3 ? 0.62f : 0.85f);
            var off = conifer ? Vector3.zero : new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (t.crown * 0.17f);
            Leaves(leaves, t.foot + Vector3.up * (t.height * up) + off, new Vector3(wide, t.height * 0.16f, wide), most / 4, leaf, 1000 * k);
        }
    }

    void Turf(Vector2 eye)
    {
        const float every = 0.17f, to = 30f;
        int n = Mathf.CeilToInt(to / every), ox = Mathf.FloorToInt(eye.x / every), oz = Mathf.FloorToInt(eye.y / every);
        for (int i = ox - n; i <= ox + n; i++)
            for (int j = oz - n; j <= oz + n; j++)
            {
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 9501), v = 0.5f + 0.5f * TestGround.Hash(i, j, 9502), x = (i + u) * every, z = (j + v) * every, d = Vector2.Distance(eye, new Vector2(x, z));
                if (d > to || u * 0.8f > 1.1f - d / to || x < 0f || z < 0f || x > ground.Size || z > ground.Size) continue;
                var look = TestGrounds.LookAt(ground, x, z);
                if (look.Grass < 0.55f + 0.4f * v) continue;
                float a = 6.283f * v, high = 0.1f + 0.16f * u, wide = 0.012f + d * 0.0009f;
                Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide, foot = new Vector3(x, ground.Height(x, z) - 0.01f, z), tip = foot + new Vector3(-side.z, 0f, side.x) * (4f * u) + Vector3.up * high;
                var c = Color.Lerp(ground.Palette.dry, ground.Palette.lush, u) * (1.05f + 0.3f * v);
                Shade("blade", "", c, 0.1f, true).Face(foot - side, foot + side, tip, Vector3.up, Vector3.up, Vector3.up);
            }
    }

    void Blades(Vector2 eye)
    {
        var palette = ground.Palette;
        foreach (var b in TestGroundBlades.Around(eye, BladesTo))
        {
            if (trodden != null && trodden.At(new Vector2(b.foot.x, b.foot.z)).r > 0.3f + 0.3f * TestGround.Hash(Mathf.RoundToInt(b.foot.x * 47f), Mathf.RoundToInt(b.foot.z * 47f), 9403)) continue;
            float a = b.turn * Mathf.Deg2Rad;
            Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), lean = new Vector3(-side.z, 0f, side.x) * (b.high * b.lean);
            var c = Color.Lerp(palette.dry, palette.lush, b.lush);
            float light = 1.15f + 0.25f * TestGround.Hash(Mathf.RoundToInt(b.foot.x * 31f), Mathf.RoundToInt(b.foot.z * 31f), 9401);
            var s = Shade("blade", "", new Color(c.r * light, c.g * light, c.b * light), 0.1f, true);
            Vector3 up = Vector3.up;
            s.Face(b.foot - side * b.wide * 0.5f, b.foot + side * b.wide * 0.5f, b.foot + lean + up * b.high, up, up, up);
        }
    }

    public float FloorAt(float x, float z) => OwnRock ? 0f : FloorOf(plan, ground, x, z);

    public TownLamps Lights => new(place, Array.Empty<Vector3>());

    public bool OwnRock => place.isle != null;
    public RockLaid rock;

    void Rock(Vector3 from)
    {
        rock = new RockLaid(from);
        var all = Skin(RockThrows, "", Color.black, 0f, true);
        foreach (var (corners, tris) in rock.pieces)
            for (int t = 0; t < tris.Length; t += 3)
            {
                Vector3 a = corners[tris[t]].at, b = corners[tris[t + 1]].at, c = corners[tris[t + 2]].at;
                if (Vector3.Distance((a + b + c) / 3f, from) > 260f) continue;
                var n = Vector3.Cross(b - a, c - a).normalized;
                all.Face(a, b, c, n, n, n);
            }
    }

    public const string RockThrows = "the rock's shade";

    public static float FloorOf(SettlementPlan plan, ITestGround ground, float x, float z) => Mathf.Max(plan?.DeckAt(new Vector2(x, z)) ?? float.MinValue, x < 0f || z < 0f || x > ground.Size || z > ground.Size ? ground.Water : Mathf.Max(ground.Water, ground.Height(x, z)));
}
