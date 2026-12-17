using System.Collections.Generic;
using UnityEngine;

// The village's dock and what stands by it: the piles, the deck, the bell, the bollards, the gong and the switches, the game posts, the torch rack, the bench, the new mast, the flax rack and the mould shelf (Village).
public partial class Village
{
    void PlaceMould(IslandPlan plan, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var at = ShelfAt(plan, toSea);
        var turn = Quaternion.LookRotation(-side, Vector3.up);
        float low = float.MaxValue;
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, 0f, 0f);
            low = Mathf.Min(low, plan.Height(new Vector2(foot.x, foot.z)));
        }
        at.y = Mathf.Max(low, 0.2f);
        Shelf(at, turn);
        Moulds.SetShelf(at, turn);
        for (int i = 0; i < Moulds.Places; i++)
        {
            int place = Moulds.ShelfPlaceOf(i);
            if (place >= 0) Moulds.SetPlace(i, Moulds.ShelfAt(place));
        }
    }

    void Shelf(Vector3 at, Quaternion turn)
    {
        var shelf = new GameObject("Mould shelf").transform;
        shelf.SetParent(transform, false);
        shelf.SetPositionAndRotation(at, turn);
        float top = Moulds.ShelfHigh;
        for (int end = -1; end <= 1; end += 2)
            for (int face = -1; face <= 1; face += 2)
            {
                var foot = at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, 0f, face * Moulds.ShelfDeep * 0.35f);
                BuildingKit.Post(shelf, foot + Vector3.down * 0.15f, foot + Vector3.up * (top - 0.03f), 0.07f);
                BuildingKit.Lashing(shelf, foot + Vector3.up * (top - 0.08f), Vector3.up, 0.07f);
            }
        for (int end = -1; end <= 1; end += 2)
            BuildingKit.Beam(shelf, at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, top - 0.06f, -Moulds.ShelfDeep * 0.5f), at + turn * new Vector3(end * Moulds.ShelfLength * 0.4f, top - 0.06f, Moulds.ShelfDeep * 0.5f), 0.06f, name: "Shelf bearer");
        BuildingKit.Plank(shelf, at + Vector3.up * top, turn, Moulds.ShelfLength, Moulds.ShelfDeep, 0.05f, DockDeck.StripOf(seed, 901));
        var solid = shelf.gameObject.AddComponent<BoxCollider>();
        solid.center = new Vector3(0f, top * 0.5f, 0f);
        solid.size = new Vector3(Moulds.ShelfLength, top, Moulds.ShelfDeep);
    }

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    Vector3 ByTheDockEnd(IslandPlan plan, Vector3 toSea, float landward, float aside) => new Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y) - toSea * landward + new Vector3(toSea.z, 0f, -toSea.x) * (dockWidth * 0.5f + aside);

    Vector3 MastAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 1.5f, 1.3f);

    Vector3 RackAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 3.5f, -2.6f - dockWidth);

    Vector3 ShelfAt(IslandPlan plan, Vector3 toSea) => ByTheDockEnd(plan, toSea, 2.4f, 3.2f);

    void NewMast(IslandPlan plan, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var foot = MastAt(plan, toSea);
        foot.y = Mathf.Max(plan.Height(new Vector2(foot.x, foot.z)), 0.2f);
        VillageMast.Make(foot, -side);
        var rackAt = RackAt(plan, toSea);
        rackAt.y = Mathf.Max(plan.Height(new Vector2(rackAt.x, rackAt.z)), 0.2f);
        FlaxRack.Make(rackAt, toSea);
    }

    void LayPost(string what, Vector3 foot, float facing, bool race)
    {
        var go = new GameObject(what);
        go.transform.SetParent(transform, true);
        var up = Vector3.up * VillageLayout.PostHigh;
        var across = Quaternion.Euler(0f, facing, 0f) * Vector3.right * VillageLayout.BarHalf;
        var bar = foot + up - Vector3.up * VillageLayout.BarDown;
        BuildingKit.Post(go.transform, foot, foot + up, VillageLayout.PostThick, look: KitLook.Pole);
        BuildingKit.Beam(go.transform, bar - across, bar + across, VillageLayout.PostThick * 0.5f, look: KitLook.Pole, name: "Crossbar");
        BuildingKit.Lashing(go.transform, bar, across.normalized, VillageLayout.PostThick * 0.6f);
        if (!race) BuildingKit.Beam(go.transform, bar + across * 0.7f - Vector3.up * 0.05f, bar + across * 0.7f - Vector3.up * 0.4f, 0.07f, look: KitLook.Log, name: "Knocker");
        var post = go.AddComponent<GamePost>();
        post.race = race;
        post.Top = foot + up;
        post.BarFrom = bar - across;
        post.BarTo = bar + across;
    }

    void Dock(IslandPlan plan, Vector3 toSea, float facing)
    {
        var from = new Vector3(plan.dockFrom.x, deck, plan.dockFrom.y);
        float length = plan.dockLength;
        var turn = Quaternion.Euler(0f, facing, 0f);
        var dock = new GameObject("Dock").transform;
        dock.SetParent(transform, false);
        dock.SetPositionAndRotation(from, turn);
        Fend(dock, "Walk", new Vector3(0f, -0.06f, length * 0.5f), new Vector3(dockWidth, 0.12f, length));
        var head = new Vector3(OwnRaftPlan.HeadHalfWidth * 2f, 0.12f, 2.6f);
        Fend(dock, "Head", new Vector3(0f, -0.06f, length + 1.3f), head);
        if (Block(BuildingKit.Of(KitLook.WornPlank)) is { } boards)
        {
            boards.Box(dock.TransformPoint(new Vector3(0f, -0.06f, length * 0.5f)), turn, new Vector3(dockWidth, 0.12f, length));
            boards.Box(dock.TransformPoint(new Vector3(0f, -0.06f, length + 1.3f)), turn, head);
        }
        Deck(dock, length);
        DockHead = from + toSea * (length + 1.3f);
        Fend(dock, "Under the walk", new Vector3(0f, -1.3f, length * 0.5f), new Vector3(dockWidth, 2.4f, length));
        Fend(dock, "Under the head", new Vector3(0f, -1.3f, length + 1.3f), new Vector3(OwnRaftPlan.HeadHalfWidth * 2f, 2.4f, 2.6f));
        for (float z = 1.5f; z < length; z += 3f)
            for (int side = -1; side <= 1; side += 2)
                Pile(plan, dock, new Vector3(side * (dockWidth * 0.5f - 0.1f), 0f, z), 0.15f);
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(i % 2 == 0 ? -OwnRaftPlan.HeadPostOut : OwnRaftPlan.HeadPostOut, 0f, length + (i < 2 ? 0.1f : OwnRaftPlan.HeadPostAlong));
            var pile = Pile(plan, dock, at, i < 2 ? 0.15f : 1.9f);
            if (i >= 2)
            {
                Torches.SetPlace(i - 2, dock.TransformPoint(at + new Vector3(Mathf.Sign(at.x) * 0.2f, 2.1f - Torches.Length * 0.5f, 0f)), Torches.Upright(facing));
                TiePost(pile, dock.TransformPoint(at), 1.9f);
            }
        }
        for (int i = 0; i < Poles.Places; i++)
            Poles.SetPlace(i, dock.TransformPoint(new Vector3((i == 0 ? -1f : 1f) * (dockWidth * 0.5f - 0.3f), Poles.Thick * 0.5f, length - Poles.Of(Poles.KindAt(i)).length * 0.5f - 0.4f)), turn);
        for (int side = -1; side <= 1; side += 2)
        {
            var at = new Vector3(side * (dockWidth * 0.5f + OwnRaftPlan.PostOut), 0f, length * OwnRaftPlan.WalkPost);
            TiePost(Pile(plan, dock, at, 0.6f), dock.TransformPoint(at), 0.6f);
        }
        Bell(dock, length);
    }

    public const float BellAcross = VillageLayout.BellAcross, BellIn = VillageLayout.BellIn, BellPost = 1.9f, BellArm = 0.5f, BellHangs = 0.32f;

    void Bell(Transform dock, float length)
    {
        var foot = dock.TransformPoint(new Vector3(BellAcross, 0f, length + BellIn));
        var top = foot + Vector3.up * BellPost;
        BuildingKit.Post(dock, foot, top, 0.11f);
        var arm = top - dock.right * BellArm - Vector3.up * 0.08f;
        BuildingKit.Beam(dock, top - Vector3.up * 0.08f + dock.right * 0.05f, arm, 0.06f, name: "Bell arm");
        BuildingKit.Lashing(dock, top - Vector3.up * 0.08f, dock.right, 0.08f);
        var bell = arm - Vector3.up * BellHangs;
        BuildingKit.Beam(dock, arm, bell + Vector3.up * 0.15f, 0.015f, look: KitLook.Rope, name: "Bell rope");
        BuildingKit.Tub(dock, bell + Vector3.up * 0.18f, 0.34f, 0.36f, Quaternion.Euler(180f, 0f, 0f));
        var rung = dock.gameObject.AddComponent<DockBell>();
        rung.Bell = bell;
    }

    public const float GongOut = 5.5f, GongHigh = 1.55f, ShrineAside = HillPath.ShrineAside;
    Transform storm, calm;

    void Switches(IslandPlan plan, Vector3 middle, Vector3 toSea)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var gong = new GameObject("Gong").transform;
        gong.SetParent(transform, false);
        var at = middle - side * GongOut + toSea * 1.5f;
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + toSea * (end * 0.7f);
            BuildingKit.Post(gong, foot, foot + Vector3.up * (GongHigh + 0.45f), 0.12f);
            BuildingKit.Lashing(gong, foot + Vector3.up * (GongHigh + 0.38f), Vector3.up, 0.12f);
        }
        var bar = at + Vector3.up * (GongHigh + 0.38f);
        BuildingKit.Beam(gong, bar - toSea * 0.8f, bar + toSea * 0.8f, 0.08f, name: "Gong bar");
        var drum = at + Vector3.up * GongHigh * 0.62f;
        BuildingKit.Beam(gong, bar, drum + Vector3.up * 0.3f, 0.015f, look: KitLook.Rope, name: "Gong rope");
        BuildingKit.Tub(gong, drum, 0.6f, 0.22f, Quaternion.FromToRotation(Vector3.up, side));
        Switch(gong, WorldSwitch.Kind.Gong, drum);

        if (plan.path == null) return;
        var top = plan.path.top;
        Vector3 Ground(Vector3 p) => new(p.x, plan.Height(new Vector2(p.x, p.z)), p.z);
        storm = new GameObject("Storm shrine").transform;
        storm.SetParent(transform, false);
        var altar = Ground(top + Vector3.right * ShrineAside);
        BuildingKit.Footing(storm, altar + Vector3.up * 0.04f, 0.55f, 7, seed * 13 + 5, size: 1.1f);
        BuildingKit.Post(storm, altar, altar + Vector3.up * 0.75f, 0.22f);
        var bowl = altar + Vector3.up * 0.8f;
        BuildingKit.Tub(storm, bowl, 0.5f, 0.18f, Quaternion.identity);
        Switch(storm, WorldSwitch.Kind.Storm, bowl + Vector3.up * 0.1f);

        calm = new GameObject("Calm stone").transform;
        calm.SetParent(transform, false);
        var stone = Ground(top - Vector3.right * ShrineAside);
        BuildingKit.Footing(calm, stone + Vector3.up * 0.25f, 0.05f, 1, seed * 17 + 3, size: 4.5f);
        Switch(calm, WorldSwitch.Kind.Calm, stone + Vector3.up * 0.5f);
    }

    static void Switch(Transform on, WorldSwitch.Kind kind, Vector3 at)
    {
        var w = on.gameObject.AddComponent<WorldSwitch>();
        w.kind = kind;
        w.At = at;
    }

    void Spares(Vector3 middle, Vector3 toSea, float facing)
    {
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var bar = middle - toSea * 4.2f;
        BuildingKit.Beam(transform, bar - side * 1.05f + Vector3.up * 0.55f, bar + side * 1.05f + Vector3.up * 0.55f, 0.07f, name: "Torch rack");
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = bar + side * (end * 1.05f);
            BuildingKit.Post(transform, foot, foot + Vector3.up * 0.6f, 0.08f);
            BuildingKit.Lashing(transform, foot + Vector3.up * 0.55f, Vector3.up, 0.08f);
        }
        for (int i = 0; i < Torches.Spares; i++)
            Torches.SetPlace(Torches.OnPosts + i, bar + toSea * 0.08f + side * (-0.75f + i * 0.5f) + Vector3.up * (Torches.Length * 0.5f - Torches.SunkIn), Torches.Upright(facing + 180f));
    }

    Transform Pile(IslandPlan plan, Transform dock, Vector3 local, float above)
    {
        var top = dock.TransformPoint(local);
        float bed = Mathf.Max(plan.Height(new Vector2(top.x, top.z)), -8f) - 0.5f;
        var pile = BuildingKit.Post(dock, new Vector3(top.x, bed, top.z), top + Vector3.up * above, 0.22f);
        Block(BuildingKit.Of(KitLook.Log))?.Round(new Vector3(top.x, Mathf.Max(bed, -0.5f), top.z), top + Vector3.up * above, 0.11f, 4);
        if (above < 0.3f) BuildingKit.Lashing(pile, top + Vector3.down * (DockDeck.Thick + 0.08f), Vector3.up, 0.22f);
        return pile;
    }

    void Deck(Transform dock, float length)
    {
        BuildingKit.Decking(dock, dockWidth, length, OwnRaftPlan.HeadHalfWidth * 2f, 2.6f, seed);
        float under = -DockDeck.Thick - 0.08f;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (dockWidth * 0.5f - 0.1f);
            BuildingKit.Beam(dock, dock.TransformPoint(new Vector3(x, under, 0f)), dock.TransformPoint(new Vector3(x, under, length)), 0.16f, name: "Bearer");
            float z = length + 1.3f + side * 1.1f;
            BuildingKit.Beam(dock, dock.TransformPoint(new Vector3(-OwnRaftPlan.HeadHalfWidth, under, z)), dock.TransformPoint(new Vector3(OwnRaftPlan.HeadHalfWidth, under, z)), 0.16f, name: "Bearer");
        }
    }

    void Bench(Vector3 at, float facing)
    {
        var bench = new GameObject("Bench").transform;
        bench.SetParent(transform, false);
        var turn = Quaternion.Euler(0f, facing, 0f);
        bench.SetPositionAndRotation(at, turn);
        for (int end = -1; end <= 1; end += 2)
        {
            var foot = at + turn * new Vector3(end * 0.75f, 0f, 0f);
            BuildingKit.Footing(bench, foot + Vector3.up * 0.04f, 0.18f, 3, seed * 7 + end);
            BuildingKit.Post(bench, foot, foot + Vector3.up * 0.42f, 0.14f);
            BuildingKit.Lashing(bench, foot + Vector3.up * 0.36f, Vector3.up, 0.14f);
        }
        BuildingKit.Plank(bench, at + Vector3.up * (VillageLayout.BenchTop - 0.03f), turn, 2.1f, VillageLayout.BenchDeep, 0.06f, DockDeck.StripOf(seed, 900));
        var seat = bench.gameObject.AddComponent<BoxCollider>();
        seat.center = new Vector3(0f, 0.24f, 0f);
        seat.size = new Vector3(2.1f, 0.48f, 0.34f);
    }

    static void TiePost(Transform pile, Vector3 onBoards, float above)
    {
        var post = new GameObject("Bollard").AddComponent<Bollard>();
        post.transform.SetParent(pile, true);
        post.transform.position = onBoards;
        post.above = above - 0.05f;
    }
}
