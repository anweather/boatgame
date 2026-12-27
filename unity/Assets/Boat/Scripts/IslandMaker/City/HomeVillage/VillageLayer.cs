using System.Collections.Generic;
using UnityEngine;

// What every village of the island people lays its things with (the home village's HomeVillageWorks, the near village's NearVillageWorks): recipes in the village's own frame (x across, z to the sea from the fire, y the height over the sea), the ground under a place in it, and the few pieces both have: a lamp on its post, a little thatched roof, a stick fence, a hammock, and the plan's household things put where the plan laid them. What leans on a wall stands as far out as its lean reaches, its head at the wall's face and nothing of it through (LeantReach, AgainstTheWall; at the open canoe shed, a post), and a bush stands on Stems.
public abstract class VillageLayer
{
    protected readonly HomeVillagePlan plan;
    protected readonly HomeVillageSite site;
    protected readonly List<(KitRecipe recipe, Vector3 corner, float turn)> all = new();

    protected VillageLayer(HomeVillagePlan plan)
    {
        this.plan = plan;
        site = plan.site;
    }

    public static float U(int k, int salt) => HomeParts.U(149, k, salt);

    protected float H(float u, float v) => plan.Ground(site.At(u, v));

    protected Vector3 G(float u, float v, float up = 0f) => new(u, H(u, v) + up, v);

    protected Vector2 L(Vector2 world) => site.Local(world);

    protected float Turn(float world) => world - site.Facing;

    protected KitRecipe New(string type)
    {
        var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, all.Count + 5);
        all.Add((r, new Vector3(site.middle.x, 0f, site.middle.y), site.Facing));
        return r;
    }

    public static void LampPost(KitRecipe r, Vector3 foot, float high, Vector3 toward, int seed, bool lit = true)
    {
        KitParts.Post(r, CityLooks.Drift, foot, high, 0.13f);
        var arm = foot + Vector3.up * (high - 0.1f);
        var end = arm + toward.normalized * 0.6f + Vector3.up * 0.16f;
        HomeParts.Bar(r, CityLooks.Drift, arm - toward.normalized * 0.16f, end, 0.07f);
        HomeParts.Bar(r, CityLooks.Drift, foot + Vector3.up * (high - 0.6f), Vector3.Lerp(arm, end, 0.6f), 0.05f);
        if (lit) HomeParts.Lamp(r, end - toward.normalized * 0.05f, 0.45f, seed, 1.1f);
    }

    public static void LittleRoof(KitRecipe r, Vector3 at, float turn, float halfWide, float halfDeep, float rise, int seed, float age = 0.35f)
    {
        var c = new KitRecipe("plain", "little roof", BuildingRole.Street, true, 0f, 0f, seed);
        new HomeRoof(new HomeRim(halfWide, halfDeep, halfDeep), 0f, rise, 0.12f, 0f, 1f, age, seed).Lay(c, 0.24f);
        r.Place(c, at.x, at.z, turn, at.y);
        r.canopies.Add(new KitCanopy(at, Mathf.Max(halfWide, halfDeep)));
    }

    public static void Tilted(KitRecipe into, KitRecipe piece, Vector3 at, Quaternion turn)
    {
        into.Begin(KitPart.Tub, CityLooks.TreeBark);
        foreach (var s in piece.near) into.Add(s.shape, s.look, at + turn * s.at, s.size, turn * s.turn);
        foreach (var g in piece.grown) into.Grow(g, turn, at);
    }

    const float WallOut = 0.09f, WallWithin = 0.1f, PostOut = 0.12f;

    public static float LeantReach(ThingKind kind, int variation, float lean)
    {
        var r = new KitRecipe("plain", "leant", BuildingRole.Street, true, 0f, 0f, 0);
        ThingPieces.Put(r, ThingKit.Make(kind, variation, true), Vector3.zero, Quaternion.Euler(0f, 0f, lean));
        float most = 0f;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out _);
            most = Mathf.Max(most, -lo.x);
        }
        return most;
    }

    public static void AgainstTheWall(HomeHut h, HomeThing t, float reach)
    {
        Vector2 outward, wall;
        if (h.form == HomeForm.Shed)
        {
            wall = h.posts[0];
            foreach (var p in h.posts)
                if ((p - t.at).sqrMagnitude < (wall - t.at).sqrMagnitude) wall = p;
            var off = h.Local(wall);
            outward = Mathf.Abs(off.x) / h.wide >= Mathf.Abs(off.y) / h.deep ? h.Across * Mathf.Sign(off.x) : h.Front * Mathf.Sign(off.y);
            wall += outward * PostOut;
        }
        else
        {
            var l = h.Local(t.at);
            float toSide = h.wide * 0.5f - Mathf.Abs(l.x), toEnd = h.deep * 0.5f - Mathf.Abs(l.y);
            outward = h.Round ? (t.at - h.at).normalized : toSide < toEnd ? h.Across * Mathf.Sign(l.x) : h.Front * Mathf.Sign(l.y);
            wall = t.at - outward * h.Outside(t.at);
            wall += outward * (t.inside ? -WallWithin : WallOut);
        }
        var toward = t.inside ? outward : -outward;
        t.turn = Mathf.Atan2(toward.y, -toward.x) * Mathf.Rad2Deg;
        t.at = wall - toward * reach;
    }

    public static void Stems(KitRecipe r, Vector3 foot, Vector3 size, int seed)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = 6.283f * (k + 0.6f * HomeParts.U(seed, k, 7763)) / 5f;
            var out_ = new Vector3(Mathf.Cos(a) * size.x, 0f, Mathf.Sin(a) * size.z);
            HomeParts.Bar(r, CityLooks.TreeBark, foot + out_ * 0.05f + Vector3.down * 0.12f, foot + out_ * 0.24f + Vector3.up * (size.y * 0.4f), 0.035f * Mathf.Max(0.6f, size.y));
        }
    }

    protected virtual bool Skips(HomeThing t) => false;

    protected void Things(bool inside = true)
    {
        var out_ = New("the households' things");
        KitRecipe within = null;
        foreach (var t in plan.things)
        {
            if (t.inside && !inside || Skips(t)) continue;
            if (t.inside && within == null) (within = New("what lies in the houses")).nearOnly = true;
            var r = t.inside ? within : out_;
            var at = L(t.at);
            var recipe = ThingKit.Make(t.kind, t.variation, t.onWall);
            float turn = Turn(t.turn);
            if (t.inside) ThingPieces.Put(r, recipe, new Vector3(at.x, t.y + ThingPieces.FloorHigh, at.y), t.lean > 0f ? Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, t.lean) : ThingPieces.Facing(turn, t.tipped));
            else ThingPieces.Put(r, recipe, new Vector3(at.x, t.y, at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, t.use is YardUse.Dropped or YardUse.Tipped && t.tipped > 0f ? 90f : t.lean));
        }
    }

    protected void StickFence(KitRecipe r, Vector2[] line)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            int n = Mathf.RoundToInt(l / 0.3f);
            for (int k = 0; k <= n; k++)
            {
                var p = Vector2.Lerp(line[i - 1], line[i], (float)k / n);
                HomeParts.Bar(r, k % 4 == 0 ? CityLooks.TreeBark : CityLooks.Drift, G(p.x, p.y, -0.15f), G(p.x + 0.06f * (U(i * 50 + k, 8181) - 0.5f), p.y + 0.06f * (U(i * 50 + k, 8183) - 0.5f), 0.62f + 0.2f * U(i * 50 + k, 8185)), 0.05f, SolidShape.Box);
            }
            HomeParts.Bar(r, CityLooks.Rope, G(line[i - 1].x, line[i - 1].y, 0.48f), G(line[i].x, line[i].y, 0.48f), 0.04f, SolidShape.Box);
        }
    }

    public static void Hammock(KitRecipe r, Vector3 a, Vector3 b, string stripe, float slack = 1f)
    {
        var g = new Grown(r);
        var way = b - a;
        var side = Vector3.Cross(Vector3.up, way.normalized);
        Vector3 P(int i, int j)
        {
            float t = 0.16f + 0.68f * i / 10f, open = Mathf.Sin(Mathf.PI * i / 10f), u = j / 4f * 2f - 1f;
            return Vector3.Lerp(a, b, t) + Vector3.down * (slack * 3.4f * 0.26f * t * (1f - t) * way.magnitude * 0.35f - 0.16f * u * u * open) + side * (u * (0.08f + 0.4f * open));
        }
        r.Rest(P(5, 2) + Vector3.up * 0.04f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, RestPose.Lying);
        g.Leaf(10, 4, P, CityLooks.Pandanus);
        g.Leaf(10, 1, (i, j) => P(i, 2) + side * (0.09f * (j * 2 - 1)) + Vector3.up * 0.015f, stripe);
        foreach (int j in new[] { 0, 2, 4 })
        {
            HomeParts.Bar(r, CityLooks.Rope, a, P(0, j), 0.025f, SolidShape.Box);
            HomeParts.Bar(r, CityLooks.Rope, b, P(10, j), 0.025f, SolidShape.Box);
        }
    }
}
