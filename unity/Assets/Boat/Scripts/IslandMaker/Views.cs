using System.Collections.Generic;
using UnityEngine;

// An island's views (D36): its sights placed on the ground that suits them, each with the vantage it is best seen from, found by line of sight; then how a crew reaches each (a trail, a track or wild), so that the island's first sight has a trail (or a track where no trail can climb), nothing is found by luck alone (a wild sight is seen from somewhere a crew can stand or has a tell that reaches a way or a beach), and every vantage a trail leads to shows something out of reach, a cave in a cliff if nothing else. The same island always gets the same views (D2).
public sealed class Vantage
{
    public VantageKind kind;
    public Vector3 eye;
    public bool reached;
    public readonly List<Sight> sees = new();
    public readonly List<IslandSite> sites = new();

    public Vector2 At => new Vector2(eye.x, eye.z);
}

public sealed class Sight
{
    public SightType type;
    public Vector2 at;
    public Vector3 top;
    public ApproachKind approach;
    public Vantage vantage;
    public float reveal = -1f;
    public bool reached;
    public string found = "";

    public float Distance => vantage == null ? 0f : (new Vector2(top.x, top.z) - vantage.At).magnitude;

    public string Line() => $"{type.name} ({approach.ToString().ToLowerInvariant()}{(vantage != null ? $", seen from {Word(vantage.kind)} {Distance:0} m off" : "")}{(type.shows != SightShows.Always ? $", {Word(type.shows)}" : "")}{(type.tell != TellKind.None ? $", its tell {Word(type.tell)}" : "")})";

    static string Word(VantageKind k) => k switch
    {
        VantageKind.Summit => "the summit",
        VantageKind.Ridge => "a ridge",
        VantageKind.Ledge => "a ledge",
        VantageKind.Headland => "a headland",
        VantageKind.Tree => "a climbed tree",
        VantageKind.Tower => "a tower",
        VantageKind.Bridge => "the rope bridge",
        _ => "the deck",
    };

    static string Word(SightShows s) => s switch
    {
        SightShows.Dawn => "at dawn",
        SightShows.Noon => "at noon",
        SightShows.Dusk => "at dusk",
        SightShows.Night => "at night",
        SightShows.LowWater => "at low water",
        SightShows.HighWater => "at high water",
        SightShows.SetHour => "at its hour",
        SightShows.Wind => "in the right wind",
        SightShows.Storm => "in a storm",
        _ => "always",
    };

    static string Word(TellKind t) => t switch
    {
        TellKind.Sound => "a sound",
        TellKind.Plume => "a plume",
        TellKind.Birds => "birds",
        TellKind.Steam => "steam",
        TellKind.Glow => "a glow",
        TellKind.Glint => "a glint",
        _ => "a mark on the skyline",
    };
}

public sealed class IslandViews
{
    public readonly List<Sight> sights = new();
    public readonly List<Vantage> vantages = new();
    public System.Func<Vector3, Vector3, bool> sees;

    public bool Sees(IslandShape shape, Vector3 eye, Vector3 at) => sees != null ? sees(eye, at) : Gorge.Sees(shape, eye, at);

    public bool islet;

    public int Trailed => vantages.FindAll(v => v.reached && v.kind != VantageKind.Deck).Count;

    public int Teasing => vantages.FindAll(v => v.reached && v.kind != VantageKind.Deck && (v.sees.Exists(x => !x.reached) || v.sites.Count > 0)).Count;

    public List<string> Faults(IslandShape shape)
    {
        var faults = new List<string>();
        if (sights.Count > 0 && sights[0].approach == ApproachKind.Wild && sights[0].vantage?.kind != VantageKind.Deck) faults.Add($"{sights[0].type.id}: the first sight has no way to it");
        foreach (var s in sights)
        {
            if (s.vantage == null)
            {
                faults.Add($"{s.type.id}: no vantage");
                continue;
            }
            if (s.type.place != SightPlace.Sky && !Sees(shape, s.vantage.eye, s.top)) faults.Add($"{s.type.id}: not in sight from its vantage");
            if (s.type.size > 0f && s.Distance > 1f && s.Distance > s.type.seenKm * 1000f && Mathf.Atan2(s.type.size, s.Distance) * Mathf.Rad2Deg < Views.SmallestDegrees) faults.Add($"{s.type.id}: too small in the eye");
            if (s.approach != ApproachKind.Trail && s.found.Length == 0) faults.Add($"{s.type.id}: found by luck alone");
        }
        if (!islet && sights.Count > 0 && Teasing == 0) faults.Add("no vantage shows anything out of reach");
        return faults;
    }
}

public static class Views
{
    public const float Eye = 1.6f, TreeEye = 12f, Clearing = 12f, AboveCanopy = 3f, SteepestWood = 1f, LeastDown = 0.03f, OffshoreWithin = 40f, TowerEye = 10f, DeckEye = 2.5f, SmallestDegrees = 1.5f, Apart = 60f, RevealTail = 40f, OnWay = 8f, SeaOff = 140f;
    public const int Cells = 129, Tries = 12;

    sealed class Ground
    {
        public IslandDraft draft;
        public float[] shore, slope, canopy;
        public float highest;
        public int top;
        public List<Vector2> landings;
        public List<Vector3> wayPoints = new();

        public float H(Vector2 p)
        {
            float fx = (p.x + draft.reach) / draft.step, fy = (p.y + draft.reach) / draft.step;
            int i = Mathf.Clamp((int)fx, 0, draft.cells - 2), j = Mathf.Clamp((int)fy, 0, draft.cells - 2);
            float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fy - j);
            var h = draft.heights;
            int n = draft.cells;
            return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
        }

        public float Canopy(Vector2 p)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((p.x + draft.reach) / draft.step), 0, draft.cells - 1), j = Mathf.Clamp(Mathf.RoundToInt((p.y + draft.reach) / draft.step), 0, draft.cells - 1);
            return canopy[j * draft.cells + i];
        }

        public bool Sees(Vector3 eye, Vector3 at) => Along(eye, at, H, Mathf.Max(2f, draft.step * 0.5f));

        public bool Exactly(IslandShape shape, Vector3 eye, Vector3 at) => Along(eye, at, shape.Height, 2f);

        bool Along(Vector3 eye, Vector3 at, System.Func<Vector2, float> height, float step)
        {
            var flat = new Vector2(at.x - eye.x, at.z - eye.z);
            float run = flat.magnitude;
            for (float t = step; t < run - 4f; t += step)
            {
                float u = t / run;
                var p = new Vector2(eye.x, eye.z) + flat * u;
                float trees = t > Clearing && run - t > Clearing ? Canopy(p) : 0f;
                if (height(p) + trees > Mathf.Lerp(eye.y, at.y, u) - 0.5f) return false;
            }
            return true;
        }
    }

    public static IslandViews Plan(IslandShape shape, IslandSites sites, System.Func<Vector2, WayKind, bool> lay)
    {
        var g = Read(shape);
        var views = new IslandViews { sees = (eye, at) => g.Exactly(shape, eye, at), islet = sites.size == SiteSize.Tiny };
        int seed = shape.recipe.seed;
        var biome = shape.recipe.biome;
        Summit(g, views);
        foreach (var v in views.vantages) v.reached = Near(g, v.At);

        if (shape.gorge != null && shape.gorge.HasGorge)
        {
            var bridge = new Vantage { kind = VantageKind.Bridge, eye = Gorge.Eye(shape.gorge), reached = true };
            views.vantages.Add(bridge);
            var lip = Gorge.Lip(shape.gorge);
            Add(views, new Sight { type = SightTypes.Find("falls"), at = new Vector2(lip.x, lip.z), top = lip, vantage = bridge, approach = ApproachKind.Trail });
            var cave = GorgeCave(shape, g, bridge.eye);
            if (cave != null) Add(views, cave, bridge);
        }

        int want = WantOf(sites.size);
        var kinds = new List<SightType>();
        foreach (var t in SightTypes.All)
            if (!t.teaser && t.place != SightPlace.GorgeFalls && t.place != SightPlace.GorgeWall && t.biomes.Length > 0 && t.Suits(biome, shape.recipe.strangeness)) kinds.Add(t);
        foreach (var t in SightTypes.All)
            if (!t.teaser && t.place != SightPlace.GorgeFalls && t.place != SightPlace.GorgeWall && t.biomes.Length == 0 && t.Suits(biome, shape.recipe.strangeness)) kinds.Add(t);
        var order = new List<(float, SightType)>();
        for (int k = 0; k < kinds.Count; k++) order.Add((Seeded.Plan(seed, 1300 + k), kinds[k]));
        order.Sort((a, b) => a.Item1.CompareTo(b.Item1));
        int placed = 0;
        foreach (var (_, t) in order)
        {
            if (placed >= want) break;
            var s = Place(shape, g, sites, views, t, seed);
            if (s == null) continue;
            Add(views, s);
            placed++;
        }

        for (int k = 0; k < views.sights.Count; k++)
        {
            var s = views.sights[k];
            if (s.approach == ApproachKind.Trail && k == 0) continue;
            if (s.type.teaser) s.approach = ApproachKind.Wild;
            else if (k == 0) s.approach = ApproachKind.Trail;
            else
            {
                float r = Seeded.Plan(seed, 1400 + k);
                s.approach = r < 1f / 3f ? ApproachKind.Trail : r < 2f / 3f ? ApproachKind.Track : ApproachKind.Wild;
            }
        }

        foreach (var s in views.sights)
        {
            if (s.approach == ApproachKind.Trail && s.vantage.kind != VantageKind.Bridge)
            {
                var to = s.vantage.kind == VantageKind.Deck ? s.at : s.vantage.At;
                if (!Near(g, to) && !lay(to, WayKind.Path)) s.approach = ApproachKind.Track;
                else Reached(g, shape, views);
            }
        }
        foreach (var s in views.sights)
            if (s.approach == ApproachKind.Track && !lay(s.at, WayKind.Track)) s.approach = ApproachKind.Wild;
        Reached(g, shape, views);

        foreach (var s in views.sights)
        {
            if (s.approach == ApproachKind.Trail) continue;
            s.found = Found(g, views, s);
            if (s.found.Length > 0) continue;
            if (s.vantage.kind != VantageKind.Deck && lay(s.vantage.At, WayKind.Path))
            {
                Reached(g, shape, views);
                s.found = Found(g, views, s);
            }
            if (s.found.Length == 0 && lay(s.at, WayKind.Track))
            {
                Reached(g, shape, views);
                s.approach = ApproachKind.Track;
                s.found = "a track goes to it";
            }
        }
        views.sights.RemoveAll(x => x.approach != ApproachKind.Trail && x.found.Length == 0);
        foreach (var v in views.vantages) v.sees.RemoveAll(x => !views.sights.Contains(x));

        foreach (var v in new List<Vantage>(views.vantages))
        {
            if (!v.reached || v.kind == VantageKind.Deck) continue;
            foreach (var s in views.sights)
                if (s.vantage != v && !v.sees.Contains(s) && InView(g, v, s)) v.sees.Add(s);
            foreach (var s in views.sights) s.reached = Walked(g, s);
            if (v.sees.Exists(x => !x.reached)) continue;
            Landmarks(shape, g, sites, v);
            if (v.sites.Count > 0) continue;
            var teaser = OutOfReach(shape, g, sites, views, v, seed) ?? CliffCave(shape, g, views, v);
            if (teaser != null)
            {
                Add(views, teaser, v);
                teaser.found = "seen from " + v.kind.ToString().ToLowerInvariant();
            }
        }

        if (views.sights.Count > 0 && !views.sights.Exists(x => x.approach == ApproachKind.Trail || x.vantage.kind == VantageKind.Deck))
            foreach (var s in views.sights)
            {
                if (s.type.teaser || !lay(s.vantage.At, WayKind.Path)) continue;
                s.approach = ApproachKind.Trail;
                Reached(g, shape, views);
                break;
            }
        foreach (var v in views.vantages)
            if (v.kind != VantageKind.Deck && v.kind != VantageKind.Bridge) v.eye.y = Mathf.Max(v.eye.y, shape.Height(v.At) + Eye);
        for (int k = views.sights.Count - 1; k >= 0; k--)
        {
            var s = views.sights[k];
            if (s.type.place == SightPlace.Sky || g.Exactly(shape, s.vantage.eye, s.top)) continue;
            s.vantage.sees.Remove(s);
            views.sights.RemoveAt(k);
        }
        int first = views.sights.FindIndex(x => x.approach == ApproachKind.Trail);
        if (first < 0) first = views.sights.FindIndex(x => x.approach == ApproachKind.Track);
        if (first > 0)
        {
            var lure = views.sights[first];
            views.sights.RemoveAt(first);
            views.sights.Insert(0, lure);
        }
        Ways(g, shape);
        foreach (var v in views.vantages)
            if (v.reached && v.kind != VantageKind.Deck) Landmarks(shape, g, sites, v);
        foreach (var s in views.sights)
        {
            s.reached = Walked(g, s);
            s.reveal = Reveal(g, shape, s);
        }
        return views;
    }

    public static float SeenMetres(SightType t) => Mathf.Max(t.seenKm * 1000f, t.size > 0f ? t.size / Mathf.Tan(SmallestDegrees * Mathf.Deg2Rad) : 0f);

    public static bool AcrossTheSea(float eye, float top, float metres, float worldRadius) => metres <= Mathf.Sqrt(2f * worldRadius * Mathf.Max(eye, 0f)) + Mathf.Sqrt(2f * worldRadius * Mathf.Max(top, 0f));

    static int WantOf(SiteSize size) => size == SiteSize.Tiny ? 1 : size == SiteSize.Small ? 2 : size == SiteSize.Medium ? 3 : size == SiteSize.Large ? 4 : size == SiteSize.Broad ? 6 : 8;

    static void Add(IslandViews views, Sight s, Vantage v = null)
    {
        if (v != null) s.vantage = v;
        if (!views.vantages.Contains(s.vantage)) views.vantages.Add(s.vantage);
        if (!s.vantage.sees.Contains(s)) s.vantage.sees.Add(s);
        views.sights.Add(s);
    }

    static Ground Read(IslandShape shape)
    {
        int cells = Mathf.Min(Cells, Mathf.Max(65, Mathf.CeilToInt(shape.recipe.Reach * 2f / 6f)));
        var g = new Ground { draft = new IslandDraft(shape, cells) };
        var d = g.draft;
        int n = d.cells;
        g.shore = new float[n * n];
        g.slope = new float[n * n];
        g.canopy = new float[n * n];

        var queue = new Queue<int>();
        for (int c = 0; c < n * n; c++)
        {
            g.shore[c] = d.heights[c] <= 0f ? 0f : float.MaxValue;
            if (d.heights[c] <= 0f) queue.Enqueue(c);
            if (d.heights[c] > g.highest && d.grounds[c] != IslandGround.Lake)
            {
                g.highest = d.heights[c];
                g.top = c;
            }
        }
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int i = c % n, j = c / n;
            for (int k = 0; k < 4; k++)
            {
                int a = i + (k == 0 ? 1 : k == 1 ? -1 : 0), b = j + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (a < 0 || b < 0 || a >= n || b >= n) continue;
                int e = b * n + a;
                if (g.shore[e] > g.shore[c] + d.step)
                {
                    g.shore[e] = g.shore[c] + d.step;
                    queue.Enqueue(e);
                }
            }
        }
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int c = j * n + i;
                float dx = (d.heights[c + 1] - d.heights[c - 1]) / (2f * d.step), dy = (d.heights[c + n] - d.heights[c - n]) / (2f * d.step);
                g.slope[c] = Mathf.Sqrt(dx * dx + dy * dy);
            }
        for (int c = 0; c < n * n; c++)
            if ((d.grounds[c] == IslandGround.Low || d.grounds[c] == IslandGround.Mid) && g.slope[c] < Mathf.Max(SteepestWood, shape.CliffFrom)) g.canopy[c] = shape.recipe.biome.canopy;
        g.landings = new List<Vector2>();
        foreach (var l in IslandCheck.Landings(shape)) g.landings.Add(l.shore);
        Ways(g, shape);
        return g;
    }

    static void Ways(Ground g, IslandShape shape)
    {
        g.wayPoints.Clear();
        foreach (var w in shape.ways)
            for (int k = 0; k < w.points.Count; k++)
                if (k % 3 == 0 || k == w.points.Count - 1) g.wayPoints.Add(w.points[k]);
    }

    static bool Near(Ground g, Vector2 p)
    {
        foreach (var q in g.wayPoints)
            if ((new Vector2(q.x, q.z) - p).sqrMagnitude < OnWay * OnWay) return true;
        return false;
    }

    static void Reached(Ground g, IslandShape shape, IslandViews views)
    {
        Ways(g, shape);
        foreach (var v in views.vantages)
            if (v.kind != VantageKind.Deck && !v.reached) v.reached = Near(g, v.At);
    }

    static void Landmarks(IslandShape shape, Ground g, IslandSites sites, Vantage v)
    {
        v.sites.Clear();
        foreach (var site in sites.sites)
        {
            float within = site.type.radius + OnWay;
            bool walked = false;
            foreach (var q in g.wayPoints)
                if ((new Vector2(q.x, q.z) - site.at).sqrMagnitude < within * within) walked = true;
            if (walked) continue;
            float size = Mathf.Max(site.type.radius * 2f, 6f), dist = (site.at - v.At).magnitude;
            if (dist < 20f || Mathf.Atan2(size, dist) * Mathf.Rad2Deg < SmallestDegrees) continue;
            var top = new Vector3(site.at.x, Mathf.Max(shape.Height(site.at), 0f) + 3f, site.at.y);
            if (g.Sees(v.eye, top) && g.Exactly(shape, v.eye, top)) v.sites.Add(site);
        }
    }

    static bool Walked(Ground g, Sight s) => s.type.place == SightPlace.Sky || Walked(g, s.type, s.at);

    static bool Walked(Ground g, SightType t, Vector2 at)
    {
        float within = Mathf.Max(OnWay, t.size * 0.5f + 4f);
        foreach (var q in g.wayPoints)
            if ((new Vector2(q.x, q.z) - at).sqrMagnitude < within * within) return true;
        return false;
    }

    static void Summit(Ground g, IslandViews views)
    {
        var d = g.draft;
        var at = d.At(g.top % d.cells, g.top / d.cells);
        views.vantages.Add(new Vantage { kind = VantageKind.Summit, eye = new Vector3(at.x, g.highest + Eye, at.y) });
    }

    static bool Fits(Ground g, IslandShape shape, SightPlace place, int c)
    {
        var d = g.draft;
        int n = d.cells, i = c % n, j = c / n;
        if (i < 2 || j < 2 || i >= n - 2 || j >= n - 2) return false;
        float h = d.heights[c], s = g.slope[c], shore = g.shore[c];
        float ring = (d.heights[c + 2] + d.heights[c - 2] + d.heights[c + 2 * n] + d.heights[c - 2 * n]) * 0.25f;
        if (h > 0f && d.grounds[c] == IslandGround.Lake) return place == SightPlace.Lake;
        switch (place)
        {
            case SightPlace.Summit: return h >= g.highest * 0.95f;
            case SightPlace.Ridge: return h >= g.highest * 0.45f && h > ring + Mathf.Max(1.5f, d.step * 0.08f) && h < g.highest * 0.95f;
            case SightPlace.Slope: return h > 5f && s > 0.25f && s < 1.4f;
            case SightPlace.Hollow: return h > 1.5f && shore > d.step * 3f && h < ring - Mathf.Max(1f, d.step * 0.05f);
            case SightPlace.Inland: return h > 1.5f && shore > d.step * 3f && s < 0.3f;
            case SightPlace.Lake: return d.grounds[c] == IslandGround.Lake;
            case SightPlace.River: return d.grounds[c] == IslandGround.River && shore > d.step * 3f;
            case SightPlace.Shore: return h > 0.2f && h < 3f && shore <= d.step * 1.01f;
            case SightPlace.Offshore: return h < -0.8f && h > -12f && Near(d, c, Mathf.Max(2, Mathf.CeilToInt(OffshoreWithin / d.step)));
            case SightPlace.Cliff: return h > 8f && shore <= d.step * 3.01f && s > 0.5f;
            default: return false;
        }
    }

    static bool Near(IslandDraft d, int c, int cells)
    {
        int n = d.cells, i = c % n, j = c / n;
        for (int b = -cells; b <= cells; b++)
            for (int a = -cells; a <= cells; a++)
            {
                int x = i + a, y = j + b;
                if (x >= 0 && y >= 0 && x < n && y < n && d.heights[y * n + x] > 0.5f) return true;
            }
        return false;
    }

    static bool Clear(IslandShape shape, IslandSites sites, IslandViews views, Vector2 p)
    {
        if (shape.kept != null && shape.kept.Holds(p)) return false;
        foreach (var s in views.sights)
            if ((s.at - p).magnitude < Apart) return false;
        foreach (var s in sites.sites)
            if (s.type.tier > SiteTier.Minor && (s.at - p).magnitude < s.type.radius + 20f) return false;
        return true;
    }

    static Vector3 Top(SightType t, Vector2 at, float h)
    {
        if (t.flat) return new Vector3(at.x, Mathf.Max(h, 0f) + 0.5f, at.y);
        float rise = Mathf.Max(1.5f, t.size * (t.place == SightPlace.Summit ? 0.25f : 0.4f));
        if (t.place == SightPlace.Offshore) rise = Mathf.Min(rise, 12f);
        return new Vector3(at.x, Mathf.Max(h, 0f) + rise, at.y);
    }

    static bool LooksDown(SightType t, Vector3 eye, Vector3 top) => !t.flat || eye.y - top.y >= (new Vector2(eye.x - top.x, eye.z - top.z)).magnitude * LeastDown;

    static Sight Place(IslandShape shape, Ground g, IslandSites sites, IslandViews views, SightType t, int seed)
    {
        if (t.place == SightPlace.Sky) return Sky(shape, g, views, t, seed);
        var d = g.draft;
        int n = d.cells;
        var spots = new List<(float key, Vector2 at, float height)>();
        if (t.id == SightTypes.Spring && sites.grant != SiteGrant.City)
        {
            foreach (var at in shape.Water.Springs(shape))
                if (Clear(shape, sites, views, at)) spots.Add((spots.Count, at, shape.Height(at)));
        }
        else
            for (int c = 0; c < n * n; c++)
                if (Fits(g, shape, t.place, c) && Clear(shape, sites, views, d.At(c % n, c / n))) spots.Add((Seeded.Plan(seed + c, 1500), d.At(c % n, c / n), d.heights[c]));
        spots.Sort((a, b) => a.key.CompareTo(b.key));
        int tried = 0;
        foreach (var (_, at, height) in spots)
        {
            if (tried++ >= Tries) break;
            var top = Top(t, at, height);
            var v = Best(shape, g, views, t, top);
            if (v != null) return new Sight { type = t, at = at, top = top, vantage = v };
        }
        return null;
    }

    static Sight Sky(IslandShape shape, Ground g, IslandViews views, SightType t, int seed)
    {
        foreach (var kind in t.from)
            foreach (var v in Candidates(shape, g, views, kind, Vector3.zero, 0f, float.MaxValue))
            {
                var outward = v.At.sqrMagnitude > 1f ? v.At.normalized : Vector2.up;
                var way = t.bearing >= 0f ? IslandShape.Compass(t.bearing) : outward;
                var far = v.At + way * shape.recipe.Reach * 1.5f;
                var horizon = new Vector3(far.x, v.eye.y - 1f, far.y);
                if (!g.Sees(v.eye, horizon) || !g.Exactly(shape, v.eye, horizon)) continue;
                var existing = views.vantages.Find(x => x.kind == v.kind && (x.At - v.At).sqrMagnitude < 1f);
                return new Sight { type = t, at = v.At, top = horizon, vantage = existing ?? v };
            }
        return null;
    }

    static Vantage Best(IslandShape shape, Ground g, IslandViews views, SightType t, Vector3 top)
    {
        float size = Mathf.Max(t.size, 4f);
        float least = t.place == SightPlace.Summit || t.place == SightPlace.Ridge ? 0f : Mathf.Max(12f, size * 0.6f);
        float most = Mathf.Min(size / Mathf.Tan(SmallestDegrees * Mathf.Deg2Rad), 1500f);
        float ideal = Mathf.Clamp(size * 5f, 40f, 600f);
        Vantage best = null;
        float bestScore = float.MaxValue;
        for (int k = 0; k < t.from.Length; k++)
        {
            float far = t.from[k] == VantageKind.Deck ? Mathf.Max(most, t.seenKm * 1000f) : most;
            foreach (var v in Candidates(shape, g, views, t.from[k], top, least, far))
            {
                float dist = (v.At - new Vector2(top.x, top.z)).magnitude;
                if (dist < least || dist > far) continue;
                float score = Mathf.Abs(dist - ideal) / ideal + k * 0.3f - (v.reached ? 0.25f : 0f);
                if (score >= bestScore) continue;
                if (!LooksDown(t, v.eye, top) || !g.Sees(v.eye, top)) continue;
                best = v;
                bestScore = score;
            }
        }
        if (best == null) return null;
        if (!g.Exactly(shape, best.eye, top)) return null;
        return views.vantages.Find(x => x.kind == best.kind && (x.At - best.At).sqrMagnitude < 1f) ?? best;
    }

    static IEnumerable<Vantage> Candidates(IslandShape shape, Ground g, IslandViews views, VantageKind kind, Vector3 top, float least, float most)
    {
        var d = g.draft;
        int n = d.cells;
        var target = new Vector2(top.x, top.z);
        bool any = most == float.MaxValue;
        foreach (var v in views.vantages)
            if (v.kind == kind) yield return v;
        switch (kind)
        {
            case VantageKind.Summit:
            case VantageKind.Tower:
            {
                var at = d.At(g.top % n, g.top / n);
                yield return new Vantage { kind = kind, eye = new Vector3(at.x, g.highest + (kind == VantageKind.Tower ? TowerEye : Eye), at.y), reached = Near(g, at) };
                break;
            }
            case VantageKind.Bridge:
                break;
            case VantageKind.Deck:
            {
                var outward = target.sqrMagnitude > 1f ? target.normalized : Vector2.up;
                for (int a = -2; a <= 2; a++)
                {
                    float bearing = IslandShape.Bearing(outward) + a * 25f;
                    var way = IslandShape.Compass(bearing);
                    for (float r = 40f; r < shape.recipe.Reach + 400f; r += 20f)
                    {
                        var p = target + way * r;
                        if (g.H(p) < -2.5f && !Near(d, Cell(d, p), 1))
                        {
                            var q = p + way * SeaOff * 0.5f;
                            yield return new Vantage { kind = kind, eye = new Vector3(q.x, DeckEye, q.y), reached = true };
                            break;
                        }
                    }
                }
                break;
            }
            default:
            {
                int stride = Mathf.Max(1, n / 48);
                for (int j = 2; j < n - 2; j += stride)
                    for (int i = 2; i < n - 2; i += stride)
                    {
                        int c = j * n + i;
                        float h = d.heights[c];
                        if (h <= 1f || d.grounds[c] == IslandGround.Lake) continue;
                        var at = d.At(i, j);
                        if (!any)
                        {
                            float dist = (at - target).magnitude;
                            if (dist < least || dist > most) continue;
                        }
                        float ring = (d.heights[c + 2] + d.heights[c - 2] + d.heights[c + 2 * n] + d.heights[c - 2 * n]) * 0.25f;
                        bool ok = kind switch
                        {
                            VantageKind.Ridge => h > ring + 1f && h > g.highest * 0.3f,
                            VantageKind.Headland => g.shore[c] <= d.step * 2.01f && h > 4f,
                            VantageKind.Tree => d.grounds[c] == IslandGround.Low || d.grounds[c] == IslandGround.Mid,
                            _ => g.slope[c] < 1.2f && (any || h > top.y - 30f),
                        };
                        if (!ok) continue;
                        yield return new Vantage { kind = kind, eye = new Vector3(at.x, h + (kind == VantageKind.Tree ? Mathf.Max(TreeEye, g.canopy[c] + AboveCanopy) : Eye), at.y), reached = Near(g, at) };
                    }
                break;
            }
        }
    }

    static int Cell(IslandDraft d, Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y + d.reach) / d.step), 0, d.cells - 1) * d.cells + Mathf.Clamp(Mathf.RoundToInt((p.x + d.reach) / d.step), 0, d.cells - 1);

    static bool InView(Ground g, Vantage v, Sight s)
    {
        if (s.type.place == SightPlace.Sky) return false;
        float size = Mathf.Max(s.type.size, 4f);
        float most = Mathf.Max(Mathf.Min(size / Mathf.Tan(SmallestDegrees * Mathf.Deg2Rad), 1500f), s.type.seenKm * 1000f);
        return (v.At - new Vector2(s.top.x, s.top.z)).magnitude <= most && g.Sees(v.eye, s.top);
    }

    static string Found(Ground g, IslandViews views, Sight s)
    {
        if (s.vantage.kind == VantageKind.Deck) return "seen from the sea";
        if (s.vantage.reached) return "seen from " + s.vantage.kind.ToString().ToLowerInvariant();
        foreach (var v in views.vantages)
            if (v.reached && v != s.vantage && InView(g, v, s)) return "seen from " + v.kind.ToString().ToLowerInvariant();
        float reach = s.type.TellReach;
        if (reach > 0f)
        {
            foreach (var q in g.wayPoints)
                if ((new Vector2(q.x, q.z) - s.at).magnitude <= reach) return "its tell reaches a way";
            foreach (var l in g.landings)
                if ((l - s.at).magnitude <= reach) return "its tell reaches a beach";
        }
        return "";
    }

    static Sight GorgeCave(IslandShape shape, Ground g, Vector3 eye)
    {
        var plan = shape.gorge;
        var r = plan.river;
        for (int k = plan.bridge + 2; k < r.Count - 1 && k < plan.bridge + 14; k++)
        {
            var p = r[k];
            float depth = p.ground - p.bed;
            if (depth < 8f) continue;
            var along = (r[k + 1].at - r[k - 1].at).normalized;
            var across = new Vector2(-along.y, along.x);
            for (int side = -1; side <= 1; side += 2)
            {
                float rise = depth * 0.4f;
                var at = p.at + across * side * (p.halfWidth + rise / p.wall - 0.6f);
                var top = new Vector3(at.x, p.bed + rise, at.y);
                if (g.Exactly(shape, eye, top)) return new Sight { type = SightTypes.Find("gorgecave"), at = at, top = top, approach = ApproachKind.Wild, found = "seen from the rope bridge" };
            }
        }
        return null;
    }

    static Sight OutOfReach(IslandShape shape, Ground g, IslandSites sites, IslandViews views, Vantage v, int seed)
    {
        var d = g.draft;
        int n = d.cells;
        var biome = shape.recipe.biome;
        for (int k = 0; k < SightTypes.All.Length; k++)
        {
            var t = SightTypes.All[(k + (int)(Seeded.Plan(seed, 1600) * SightTypes.All.Length)) % SightTypes.All.Length];
            if (t.teaser || t.place == SightPlace.Sky || t.place == SightPlace.GorgeFalls || t.place == SightPlace.GorgeWall || t.biomes.Length == 0 || !t.Suits(biome, shape.recipe.strangeness)) continue;
            if (views.sights.Exists(x => x.type == t)) continue;
            float size = Mathf.Max(t.size, 4f), least = Mathf.Max(40f, size * 0.6f), most = Mathf.Min(size / Mathf.Tan(SmallestDegrees * Mathf.Deg2Rad), 1500f);
            bool spring = t.id == SightTypes.Spring && sites.grant != SiteGrant.City;
            var rise = spring ? shape.Water.Springs(shape) : null;
            for (int c = 0; c < (spring ? rise.Count : n * n); c++)
            {
                var at = spring ? rise[c] : d.At(c % n, c / n);
                float dist = (at - v.At).magnitude;
                if (dist < least || dist > most || (!spring && !Fits(g, shape, t.place, c)) || !Clear(shape, sites, views, at) || Walked(g, t, at)) continue;
                var top = Top(t, at, spring ? shape.Height(at) : d.heights[c]);
                if (!LooksDown(t, v.eye, top) || !g.Sees(v.eye, top) || !g.Exactly(shape, v.eye, top)) continue;
                return new Sight { type = t, at = at, top = top, approach = ApproachKind.Wild };
            }
        }
        return null;
    }

    static Sight CliffCave(IslandShape shape, Ground g, IslandViews views, Vantage v)
    {
        var d = g.draft;
        int n = d.cells;
        var t = SightTypes.Find("cliffcave");
        Sight best = null;
        float bestD = float.MaxValue;
        for (int j = 2; j < n - 2; j++)
            for (int i = 2; i < n - 2; i++)
            {
                int c = j * n + i;
                if (g.slope[c] < 0.6f || d.heights[c] < 6f) continue;
                var at = d.At(i, j);
                float dist = (at - v.At).magnitude;
                if (dist < 60f || dist > Mathf.Min(400f, t.size / Mathf.Tan(SmallestDegrees * Mathf.Deg2Rad)) || dist >= bestD) continue;
                if (Near(g, at)) continue;
                bool clear = true;
                foreach (var s in views.sights)
                    if ((s.at - at).magnitude < 30f) clear = false;
                if (!clear) continue;
                var top = new Vector3(at.x, d.heights[c] + 1.5f, at.y);
                if (!g.Sees(v.eye, top) || !g.Exactly(shape, v.eye, top)) continue;
                best = new Sight { type = t, at = at, top = top, approach = ApproachKind.Wild };
                bestD = dist;
            }
        return best;
    }

    static float Reveal(Ground g, IslandShape shape, Sight s)
    {
        if (s.approach != ApproachKind.Trail || s.vantage == null || s.vantage.kind == VantageKind.Deck || s.type.place == SightPlace.Sky) return -1f;
        Way trail = null;
        float bestD = OnWay;
        foreach (var w in shape.ways)
        {
            if (w.kind != WayKind.Path || w.points.Count < 2) continue;
            var end = w.points[w.points.Count - 1];
            float dist = (new Vector2(end.x, end.z) - s.vantage.At).magnitude;
            if (dist < bestD)
            {
                bestD = dist;
                trail = w;
            }
        }
        if (trail == null) return -1f;
        float walked = 0f, total = trail.Length;
        int seen = 0, counted = 0;
        for (int k = 1; k < trail.points.Count; k++)
        {
            var a = trail.points[k - 1];
            var b = trail.points[k];
            walked += new Vector2(b.x - a.x, b.z - a.z).magnitude;
            if (total - walked < RevealTail) break;
            if (k % 2 != 0) continue;
            counted++;
            if (g.Sees(new Vector3(b.x, b.y + Eye, b.z), s.top)) seen++;
        }
        return counted == 0 ? -1f : seen / (float)counted;
    }
}
