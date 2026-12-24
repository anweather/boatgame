// One island made and told: its places and what they give, its gorge, falls, lakes, sights and landings, where a ship can lie, what grows and lives there, the asks its people would have on a day, its cliffs, and which of the game's new parts are seen on it.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class IsleTold
{
    const float CliffLeast = 6f;

    readonly struct Face
    {
        public readonly Vector2 at;
        public readonly float tall;
        public readonly List<(Vector2 at, float tall)> cells;

        public Face(Vector2 at, float tall, List<(Vector2, float)> cells) => (this.at, this.tall, this.cells) = (at, tall, cells);
    }

    public readonly IslePicture picture;
    public readonly string told;

    public IsleTold(IslePicture picture, string told) => (this.picture, this.told) = (picture, told);

    public static IsleTold Of(WorldHeld world, int key, int day, int most)
    {
        if (!world.byKey.TryGetValue(key, out var p)) return Handed(world, key, most);
        var (shape, sites) = IslandsKept.Settled(world.seed, p.key, p.recipe, world.sites.GrantOf(p), world.sites.OrderOf(p));
        var picture = IslePicture.Of(shape, most);
        var c = p.centre;
        var o = new Said().Open().Of("key", key).Of("n", picture.n).Of("reach", picture.reach);
        var faces = Faces(picture);
        o.Of("highest", picture.heights.Max() * 0.1f).Of("profile", sites.profile.ToString()).Of("size", sites.size.ToString()).Of("draw", sites.draw?.type.name);
        Cliffs(o, picture, c, faces);
        o.Of("rock", world.Rock(p));
        Places(o, world, p, sites, faces);
        if (shape.gorge is { HasGorge: true } g)
        {
            var lip = Gorge.Lip(g);
            o.Open("gorge").Of("x", c.x + lip.x).Of("z", c.y + lip.z).Of("drop", g.fallDrop).Of("above", g.aboveDeck).Of("below", g.belowDeck).Close();
        }
        o.Row("lakes");
        if (shape.Water != null)
            foreach (var lake in shape.Water.lakes) o.Open().Of("x", c.x + lake.lip.x).Of("z", c.y + lake.lip.y).Of("high", lake.surface).Of("area", lake.area).Of("deep", lake.deepest, 1).Close();
        o.End().Row("rivers");
        foreach (var r in shape.rivers)
        {
            o.Row();
            foreach (var q in r.plan.river) o.At(c + q.at);
            o.End();
        }
        o.End().Row("sights");
        foreach (var s in sites.views.sights) o.Open().Of("id", s.type.id).Of("name", s.type.name).Of("x", c.x + s.at.x).Of("z", c.y + s.at.y).Of("sky", s.type.place == SightPlace.Sky).Close();
        o.End().Row("ways");
        foreach (var w in shape.ways)
        {
            o.Open().Of("k", w.kind.ToString()).Row("p");
            for (int k = 0; k < w.points.Count; k += 3) o.At(c + new Vector2(w.points[k].x, w.points[k].z));
            var last = w.points[^1];
            o.At(c + new Vector2(last.x, last.z)).End().Close();
        }
        o.End().Row("landings");
        foreach (var l in IslandCheck.Landings(shape)) o.At(c + l.shore);
        o.End();
        if (ShipAccess.Best(shape) is { } ship) o.Open("ship").Of("x", c.x + ship.at.x).Of("z", c.y + ship.at.y).Of("row", ship.row).Of("depth", ship.depth, 1).Of("quay", ship.quay).Close();
        Lives(o, p);
        Looks(o, world, p, sites, faces);
        if (sites.sites.Any(s => s.type.peopled || IslandHomes.KindOf(s) != null) || sites.grant == SiteGrant.City) Asks(o, world, p, day);
        return new IsleTold(picture, o.Close().ToString());
    }

    public static void Cliffs(Said o, IslePicture picture, Vector2 centre) => Cliffs(o, picture, centre, Faces(picture));

    static void Cliffs(Said o, IslePicture picture, Vector2 centre, List<Face> faces)
    {
        o.Row("cliffs");
        foreach (var f in faces.Take(6)) o.Open().Of("x", centre.x + f.at.x).Of("z", centre.y + f.at.y).Of("tall", f.tall).Of("area", f.cells.Count * picture.cell * picture.cell).Close();
        o.End();
    }

    static void Places(Said o, WorldHeld world, PlacedIsland p, IslandSites sites, List<Face> faces)
    {
        o.Row("sites");
        foreach (var s in sites.sites.OrderByDescending(s => s.type.tier))
        {
            float reach = s.type.radius, near = float.MaxValue, tall = 0f;
            foreach (var f in faces)
                foreach (var (at, stands) in f.cells)
                {
                    float d = Mathf.Max(0f, (at - s.at).magnitude - reach);
                    if (d >= near) continue;
                    near = d;
                    tall = stands;
                }
            o.Open().Of("id", s.type.id).Of("name", s.type.name).Of("tier", s.type.tier.ToString()).Of("x", p.centre.x + s.at.x).Of("z", p.centre.y + s.at.y).Of("reach", reach).Of("high", s.height).Of("rooms", s.rooms);
            o.Of("gives", s.type.gives).Of("parts", s.parts);
            if (near < 400f) o.Of("cliff", near).Of("cliffTall", tall);
            if (sites.grant != SiteGrant.City && !WorldSites.Quiet(p) && IslandHomes.KindOf(s) is { } home)
            {
                string people = world.sites.ThemeOf(IslandHomes.NearestCity(world.sites, p.centre)).id;
                o.Of("home", IslandHomes.Word(home)).Of("people", people).Of("lived", HomesHands.Of(people) is { InPlay: true });
            }
            o.Close();
        }
        o.End();
    }

    static void Lives(Said o, PlacedIsland p)
    {
        var nature = IslandNature.For(p.recipe, SiteRules.SizeOf(p.recipe.EstimatedLand));
        o.Of("plants", nature.plants.Select(x => x.name)).Of("stones", nature.stones.Select(x => x.name)).Of("animals", nature.animals.Select(x => x.name));
        o.Of("goods", p.recipe.biome.goods).Of("fish", p.recipe.biome.fish).Of("wrecks", p.recipe.biome.wrecks);
    }

    static void Looks(Said o, WorldHeld world, PlacedIsland p, IslandSites sites, List<Face> faces)
    {
        var on = new List<string> { "-made-islands" };
        var grant = world.sites.GrantOf(p);
        var settings = LegendSettings.Default;
        if (sites.city == null && faces.Count > 0) on.Add("-broken-cliffs");
        if (sites.city == null && PlantRules.Of(p.recipe.biome.id) != null)
        {
            on.Add("-island-plants");
            if (AshoreTable.Of(p.recipe.biome.id) is { Length: > 0 }) on.Add("-animals-ashore");
        }
        if (sites.city == null && !WorldSites.Quiet(p) && sites.sites.Any(s => IslandHomes.KindOf(s) != null) && HomesHands.Of(world.sites.ThemeOf(IslandHomes.NearestCity(world.sites, p.centre)).id) is { InPlay: true }) on.Add("-island-homes");
        if (sites.city != null) on.Add("-town-nights");
        if (world.rocs.Contains(p.key) || UnicornIsland.Has(p, grant, settings)) on.Add("-legends");
        if (p.key == world.sites.dinosaurKey) on.Add("-dinosaurs");
        o.Of("looks", on);
        if (AshoreTable.Of(p.recipe.biome.id) is { Length: > 0 } ashore) o.Of("ashore", ashore.Select(a => a.kind.ToString().ToLowerInvariant()));
    }

    static void Asks(Said o, WorldHeld world, PlacedIsland p, int day)
    {
        o.Row("asks");
        foreach (var a in AskBoard.For(world.seed, p.key, day, world.sea))
        {
            var last = a.steps.Count > 0 ? a.steps[^1].where : Deed.Anywhere;
            o.Open().Of("kind", a.archetype).Of("words", a.words).Of("pays", a.reward.ToString()).Of("where", world.sea.Named(last)).Close();
        }
        o.End();
    }

    static List<Face> Faces(IslePicture of)
    {
        int n = of.n;
        bool Steep(int k)
        {
            int i = k % n, j = k / n;
            if (i == 0 || j == 0 || i == n - 1 || j == n - 1 || of.heights[k] < -20) return false;
            float x = (of.heights[k + 1] - of.heights[k - 1]) * 0.05f / of.cell, z = (of.heights[k + n] - of.heights[k - n]) * 0.05f / of.cell;
            return x * x + z * z > BrokenCliffs.Steep * BrokenCliffs.Steep;
        }
        var steep = Enumerable.Range(0, n * n).Where(Steep).OrderBy(k => of.heights[k]).ToList();
        var below = new Dictionary<int, int>();
        var down = new Dictionary<int, float>();
        var up = new Dictionary<int, float>();
        foreach (int k in steep)
        {
            int to = k;
            float most = 0f;
            for (int c = 0; c < 9; c++)
            {
                int o = k + (c / 3 - 1) * n + c % 3 - 1;
                float falls = (of.heights[k] - Mathf.Max(of.heights[o], 0)) / (c % 2 == 0 ? 1.41421356f : 1f);
                if (falls > most) (to, most) = (o, falls);
            }
            below[k] = to;
            down[k] = (of.heights[k] - Mathf.Max(of.heights[to], 0)) * 0.1f + (to != k && down.TryGetValue(to, out float further) ? further : 0f);
            up[k] = 0f;
        }
        for (int c = steep.Count - 1; c >= 0; c--)
        {
            int k = steep[c], to = below[k];
            if (to != k && up.ContainsKey(to)) up[to] = Mathf.Max(up[to], up[k] + (of.heights[k] - of.heights[to]) * 0.1f);
        }
        var found = new List<Face>();
        var seen = new HashSet<int>();
        var open = new Stack<int>();
        foreach (int from in steep)
        {
            if (!seen.Add(from)) continue;
            var cells = new List<(Vector2, float)>();
            var tallest = Vector2.zero;
            float tall = 0f;
            open.Push(from);
            while (open.Count > 0)
            {
                int k = open.Pop();
                float stands = up[k] + down[k];
                cells.Add((of.At(k), stands));
                if (stands > tall) (tall, tallest) = (stands, of.At(k));
                for (int c = 0; c < 9; c++)
                {
                    int o = k + (c / 3 - 1) * n + c % 3 - 1;
                    if (down.ContainsKey(o) && seen.Add(o)) open.Push(o);
                }
            }
            if (tall >= CliffLeast) found.Add(new Face(tallest, tall, cells));
        }
        found.Sort((a, b) => b.tall.CompareTo(a.tall));
        return found;
    }

    static IsleTold Handed(WorldHeld world, int key, int most)
    {
        var (_, name, plan) = world.Handed().First(h => h.key == key);
        var picture = IslePicture.Of(plan, most);
        var o = new Said().Open().Of("key", key).Of("n", picture.n).Of("reach", picture.reach).Of("highest", picture.heights.Max() * 0.1f);
        Cliffs(o, picture, plan.centre);
        o.Row("sites");
        void Place(string id, string said, Vector2 at) => o.Open().Of("id", id).Of("name", said).Of("tier", "Major").Of("x", at.x).Of("z", at.y).Of("reach", 20).Close();
        if (key == WorldHeld.Home)
        {
            Place("homevillage", "the starting village", plan.village);
            if (plan.Places != null)
                foreach (var h in plan.Places.all) Place(h.kind.ToString(), Words(h.kind.ToString()), h.World(plan));
        }
        if (key == WorldHeld.Near) Place("nearvillage", "the near village", plan.centre + NearIsleLaid.ToIsle(Vector2.zero));
        if (key == WorldHeld.Cay) Place("wreck", "the wreck one wakes beside", plan.centre);
        if (key == WorldHeld.Door) Place("arch", "the arch the sun rises in", plan.centre);
        o.End();
        o.Of("looks", key switch
        {
            WorldHeld.Home => new[] { "-home-village-made", "-home-planted", "-broken-cliffs", "-trodden-ground", "-people", "-talk", "-trade" },
            WorldHeld.Cay => new[] { "-cay-made" },
            WorldHeld.Near => new[] { "-near-isle", "-near-village-made" },
            WorldHeld.Door => new[] { "-evening-door-rock", "-new-home" },
            _ => System.Array.Empty<string>(),
        });
        return new IsleTold(picture, o.Close().ToString());
    }

    static string Words(string name)
    {
        var o = new System.Text.StringBuilder("the");
        foreach (char c in name)
            if (char.IsUpper(c)) o.Append(' ').Append(char.ToLowerInvariant(c));
            else o.Append(c);
        return o.ToString();
    }
}
