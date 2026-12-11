using System.Collections.Generic;
using UnityEngine;

// The starting village laid again fresh (C149), filled into the land's face (VillageHomes) as the game's assemblies load: the island maker's plan as HomeVillageLaid keeps it; its round huts handed to the village as the huts play walks into, each with its own beds where the plan lays its household's sleeping mats (the walk-in hut at index 2, each on a stone footing or the old folk's stone platform), the old folk's pad cut and filled into the island's ground (IslandPlan.VillageWorks), and the rest drawn in the building kit's plain looks as the test grounds draw theirs: the long houses of woven walls under long thatch on stilts or stone footings with a notched log to the door, the open canoe shed on posts, the pad's stone face and kerb and a few stones bedded in its cut bank (BankStones), the canoes drawn up with their outriggers, the net racks and the heap of floats, and every household's things inside and out; its ground drawn into the island's (IslandPlan.VillageGround: HomeVillageGround's map in the island's frame, the trodden mask, the tucked plants) and the kit's stain handed its heights as a shore (KitGroundStain). A seed it was not laid for is named with its faults (HomeVillagePlan.Faults) as a warning; what it drew for itself is let go with it (HomeVillageLetGo). Far off each long house and the shed is a block (Farther: its walls a box, a hipped roof, both in the old kit's reed as the round huts' walls far off), the plain and the block levels' (Village's stand-ins). Under a long house's rafters about half its bays hang something from the knee purlins (Hung): a bundle of dried leaves, a rolled mat tied at both ends, a net folded over the purlin, or a spear lashed along under the purlin, never over the hearth, never lower than HungClear over the wall's top.
public static class HomeVillageDrawn
{
    const float EndsOut = HomeVillageGround.EavesEnds, SidesOut = HomeVillageGround.EavesSides, Course = 0.24f, WallThick = 0.07f, DoorWide = 0.9f, DoorHigh = 1.7f, Overhang = HomeVillageGround.Overhang, StiltThick = 0.14f, FootingOut = 0.25f;
    static readonly int[] RoundOrder = { HomeVillageData.Weaver, HomeVillageData.NetMender, HomeVillageData.Kept, HomeVillageData.Elders, HomeVillageData.ReefFamily };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Fill()
    {
        VillageHomes.Laid = new Homes();
        Village.HomesDrawn = Draw;
        HomeVillageLaid.Fill();
    }

    const float StainTexel = 0.25f;

    static Texture2D Stain(HomeVillagePlan plan)
    {
        var (lo, hi) = HomeVillageGround.Bounds(plan);
        int w = Mathf.CeilToInt((hi.x - lo.x) / StainTexel), h = Mathf.CeilToInt((hi.y - lo.y) / StainTexel);
        var heights = new float[w * h * 2];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                var p = lo + new Vector2((i + 0.5f) * StainTexel, (j + 0.5f) * StainTexel);
                heights[(j * w + i) * 2] = HomeVillageGround.Stained(plan, p);
                heights[(j * w + i) * 2 + 1] = HomeVillageGround.WallTop(plan, p);
            }
        var t = new Texture2D(w, h, TextureFormat.RGFloat, false, true) { name = "Home village's ground for the stain", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave };
        t.SetPixelData(heights, 0);
        t.Apply(false, true);
        KitGroundStain.Show(t, lo, new Vector2(w * StainTexel, h * StainTexel), true);
        return t;
    }

    sealed class Homes : IVillageHomes
    {
        public IReadOnlyList<HutPlan.Hut> Huts(int seed)
        {
            var island = IslandPlan.Home(seed);
            if (island.villageRound <= 0f) return null;
            var plan = HomeVillageLaid.PlanOf(island);
            var huts = new List<HutPlan.Hut>();
            foreach (int i in RoundOrder) huts.Add(Round(plan, plan.huts[i]));
            return huts;
        }

        public IReadOnlyList<VillageRoom> Rooms(int seed)
        {
            var island = IslandPlan.Home(seed);
            if (island.villageRound <= 0f) return null;
            var plan = HomeVillageLaid.PlanOf(island);
            var rooms = new List<VillageRoom>();
            foreach (var h in plan.huts)
            {
                if (h.form != HomeForm.Long) continue;
                var room = new VillageRoom { floor = new Vector3(h.at.x, h.floor, h.at.y), turn = h.doorTo, halfWide = h.wide * 0.5f - WallThick, halfDeep = h.deep * 0.5f - WallThick, high = h.peak, wall = h.wall, hearth = h.HasHearth, lamp = !h.HasHearth };
                var fire = h.HasHearth ? h.at : h.World(new Vector2(h.wide * 0.5f - LampIn, -h.deep * 0.5f + LampIn));
                room.fire = new Vector3(fire.x, h.floor, fire.y);
                room.door = new Vector3(h.Door.x, h.floor, h.Door.y);
                foreach (var (at, y, facing) in plan.Beds(h.index)) room.beds.Add((new Vector3(at.x, y, at.y), facing));
                rooms.Add(room);
            }
            return rooms;
        }
    }

    public const float LampIn = 0.45f, JambWide = 0.1f, JambDeep = 0.22f, JambProud = 0.06f;
    public const int Embers = 6;

    static Transform Draw(Transform village, int seed, System.Func<Material, VillageLevels.Shape> farther)
    {
        var island = IslandPlan.Home(seed);
        if (island.villageRound <= 0f) return null;
        var plan = HomeVillageLaid.PlanOf(island);
        foreach (var fault in plan.Faults()) Debug.LogWarning($"The starting village on seed {seed} was laid by hand for seed 1: {fault}");
        var stain = Stain(plan);
        var built = new KitMesh();
        var solid = new KitMesh();
        var woven = new KitMesh();
        var things = new KitMesh();
        var homes = new GameObject("Home village's long houses").transform;
        homes.SetParent(village, false);
        foreach (var h in plan.huts)
        {
            if (h.Round) Footing(solid, plan, h);
            else if (h.form == HomeForm.Shed) Shed(built, homes, plan, h);
            else LongHouse(built, woven, homes, plan, h);
        }
        Pads(solid, built, homes, plan);
        foreach (var h in plan.huts) Threshold(homes, plan, h);
        foreach (var s in plan.shore) Shore(things, plan, s);
        Solids(homes, plan);
        Inside(things, plan);
        ThingPieces.Yard(things, plan.Yard(), plan.Ground, seed * 7919 + 149);
        var root = KitDrawn.Root(village, "Home village");
        KitDrawn.Draw(root, "Homes", built, false);
        KitDrawn.Draw(root, "Footings and walls", solid, true);
        KitDrawn.Draw(root, "Woven walls", woven, false);
        KitDrawn.Draw(root, "Things", things, false);
        var letGo = root.gameObject.AddComponent<HomeVillageLetGo>();
        letGo.stain = stain;
        letGo.Keep(root);
        letGo.Keep(homes);
        foreach (var h in plan.huts)
            if (!h.Round) Farther(farther, h);
        return root;
    }

    static void Farther(System.Func<Material, VillageLevels.Shape> farther, HomeHut h)
    {
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        var foot = new Vector3(h.at.x, h.floor, h.at.y);
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        if (h.form != HomeForm.Shed && farther(BuildingKit.Of(KitLook.Mat)) is { } walls)
            walls.Box(foot + Vector3.up * (h.wall * 0.5f), turn * new Vector3(w, 0f, 0f), new Vector3(0f, h.wall * 0.5f, 0f), turn * new Vector3(0f, 0f, d));
        if (farther(BuildingKit.Of(KitLook.Mat)) is not { } roof) return;
        float hx = w + EndsOut, hz = d + SidesOut, ridge = Mathf.Max(0f, hx - hz);
        Vector3 At(float x, float y, float z) => foot + turn * new Vector3(x, y, z);
        var middle = At(0f, h.eaves, 0f);
        Vector3 a = At(-hx, h.eaves, -hz), b = At(hx, h.eaves, -hz), c = At(hx, h.eaves, hz), e = At(-hx, h.eaves, hz);
        Vector3 r0 = At(-ridge, h.peak, 0f), r1 = At(ridge, h.peak, 0f);
        roof.Quad(a, b, r1, r0, (a + b) * 0.5f - middle + Vector3.up);
        roof.Quad(c, e, r0, r1, (c + e) * 0.5f - middle + Vector3.up);
        roof.Triangle(e, a, r0, (e + a) * 0.5f - middle + Vector3.up);
        roof.Triangle(b, c, r1, (b + c) * 0.5f - middle + Vector3.up);
    }

    static HutPlan.Hut Round(HomeVillagePlan plan, HomeHut h)
    {
        var middle = new Vector3(h.at.x, h.floor - HutPlan.FloorUp, h.at.y);
        var beds = new List<(Vector3, float)>();
        foreach (var (at, y, facing) in plan.Beds(h.index)) beds.Add((new Vector3(at.x, y, at.y), facing));
        return new HutPlan.Hut(middle, h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo, beds);
    }

    static KitRecipe Recipe(string type, int seed) => new("plain", type, BuildingRole.PoorHouse, false, 1f, 1f, seed);

    static Vector3 Local(Vector3 origin, Quaternion turn, Vector2 world, float y) => Quaternion.Inverse(turn) * (new Vector3(world.x, y, world.y) - origin);

    static void Footing(KitMesh mesh, HomeVillagePlan plan, HomeHut h)
    {
        if (h.kept) return;
        var r = Recipe("hut footing", h.index);
        float top = h.floor - HutPlan.FloorUp, low = h.raise == HomeRaise.Platform ? top - 0.4f : h.groundLow - 0.15f;
        if (top - low < 0.05f) return;
        KitParts.RoundFloor(r, CityLooks.Rubble, Vector3.up * low, h.Radius + FootingOut, top - low + 0.02f);
        mesh.Add(r, new Vector3(h.at.x, 0f, h.at.y), Quaternion.identity);
    }

    public const float PanelRow = 0.55f, PanelLap = 0.06f, PanelStep = 0.012f, PanelKick = 3f, WeaveThick = 0.04f, BindingThick = 0.05f, HipDip = 0.55f, FloorBoard = 0.22f, FloorMatIn = 0.25f, FloorMatCovers = 0.55f, FloorThick = KitRecipe.Settles + 0.03f, PostsEvery = 1.2f, PostOut = 0.07f, RaftersEvery = 1.1f, RidgeBundle = 0.3f, RidgePast = 0.35f, Horn = 0.7f;

    static void LongHouse(KitMesh mesh, KitMesh woven, Transform homes, HomeVillagePlan plan, HomeHut h)
    {
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        var origin = new Vector3(h.at.x, h.floor, h.at.y);
        var r = Recipe("long house", h.index);
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        int boards = Mathf.Max(1, Mathf.RoundToInt(2f * d / FloorBoard));
        float board = 2f * d / boards;
        for (int i = 0; i < boards; i++)
        {
            float tone = TestGround.Hash(h.index, i, 467), sink = TestGround.Hash(h.index, i, 491) * 0.004f;
            bool trodden = (i + 0.5f) * board > 2f * d * (1f - FloorTrodden);
            string look = trodden || tone >= 0.55f ? CityLooks.OldPlank : CityLooks.WornPlank;
            KitParts.Floor(r, look, new Vector3(-w, -FloorThick, -d + i * board), new Vector3(w, -sink, -d + (i + 1) * board));
        }
        r.Begin(KitPart.Plank, CityLooks.OldPlait);
        r.Box(CityLooks.OldPlait, new Vector3(-w + FloorMatIn, 0f, -d + FloorMatIn), new Vector3(w - FloorMatIn, 0.012f, -d + 2f * d * FloorMatCovers));
        for (int s = -1; s <= 1; s += 2) KitParts.Beam(r, CityLooks.Log, new Vector3(-w - 0.15f, -0.2f, s * (d - 0.25f)), new Vector3(w + 0.15f, -0.2f, s * (d - 0.25f)), 0.16f);
        if (h.posts.Count > 0)
            for (int i = 0; i < h.posts.Count; i++)
            {
                var foot = Local(origin, turn, h.posts[i], plan.Ground(h.posts[i]) - 0.2f);
                KitParts.Post(r, CityLooks.Pole, foot, -foot.y - 0.05f, StiltThick);
                Stone(r, WeatheredStone(h.index * 31 + i, 2), foot + Vector3.up * 0.12f, new Vector3(0.42f, 0.2f, 0.36f), h.index * 37f + i * 53f);
            }
        else
            for (int i = -1; i <= 1; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    var at = new Vector3(i * (w - 0.3f), 0f, s * (d - 0.3f));
                    var world = origin + turn * at;
                    float below = h.floor - plan.Ground(new Vector2(world.x, world.z)) + 0.15f;
                    r.Begin(KitPart.Footing, CityLooks.Stone);
                    r.Box(CityLooks.Stone, at + new Vector3(-0.28f, -below, -0.28f), at + new Vector3(0.28f, -0.1f, 0.28f));
                }
        float wall = h.wall, door = Mathf.Min(DoorHigh, wall - 0.12f), dw = DoorWide * 0.5f;
        void Solid(Vector3 lo, Vector3 hi)
        {
            var solid = new GameObject("Wall, solid").transform;
            solid.SetParent(homes, false);
            solid.SetPositionAndRotation(origin + turn * ((lo + hi) * 0.5f), turn);
            solid.gameObject.AddComponent<BoxCollider>().size = hi - lo;
        }
        Solid(new Vector3(-w, 0f, -d), new Vector3(w, wall, -d + WallThick));
        Solid(new Vector3(-w, 0f, -d), new Vector3(-w + WallThick, wall, d));
        Solid(new Vector3(w - WallThick, 0f, -d), new Vector3(w, wall, d));
        Solid(new Vector3(-w, 0f, d - WallThick), new Vector3(-dw, wall, d));
        Solid(new Vector3(dw, 0f, d - WallThick), new Vector3(w, wall, d));
        Solid(new Vector3(-w, -FloorUnder, -d), new Vector3(w, 0f, d + 0.02f));
        var wv = Recipe("woven walls", h.index);
        float inner = WallThick * 0.5f;
        Woven(wv, new Vector3(-w, 0f, -d + inner), Vector3.right, Vector3.back, 2f * w, wall, h.index * 7 + 0, 0f, 0f, 0f);
        Woven(wv, new Vector3(w, 0f, d - inner), Vector3.left, Vector3.forward, 2f * w, wall, h.index * 7 + 1, w - dw, w + dw, door);
        Woven(wv, new Vector3(-w + inner, 0f, d), Vector3.back, Vector3.left, 2f * d, wall, h.index * 7 + 2, 0f, 0f, 0f);
        Woven(wv, new Vector3(w - inner, 0f, -d), Vector3.forward, Vector3.right, 2f * d, wall, h.index * 7 + 3, 0f, 0f, 0f);
        woven.Add(wv, origin, turn);
        var corners = new[] { new Vector3(-w, 0f, -d), new Vector3(w, 0f, -d), new Vector3(w, 0f, d), new Vector3(-w, 0f, d) };
        for (int side = 0; side < 4; side++)
        {
            var a = corners[side];
            var b = corners[(side + 1) % 4];
            var along = (b - a).normalized;
            var outward = Vector3.Cross(along, Vector3.up).normalized * -1f;
            float length = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.RoundToInt(length / PostsEvery));
            for (int k = 0; k <= n; k++)
            {
                var at = a + along * (length * k / n) + outward * PostOut;
                if (side == 2 && Mathf.Abs(at.x) < dw + 0.1f) continue;
                KitParts.Post(r, CityLooks.Pole, at + Vector3.down * 0.15f, wall + 0.3f, k == 0 || k == n ? 0.14f : 0.11f);
                KitParts.Lashing(r, at + Vector3.up * (wall - 0.08f), 0.12f);
            }
            KitParts.Beam(r, CityLooks.Pole, a + outward * (PostOut + 0.02f) + Vector3.up * (wall + 0.05f) - along * 0.15f, b + outward * (PostOut + 0.02f) + Vector3.up * (wall + 0.05f) + along * 0.15f, 0.1f);
            var low = outward * (PostOut + 0.02f) + Vector3.up * 0.06f;
            if (side != 2) KitParts.Beam(r, CityLooks.Pole, a + low, b + low, 0.08f);
            else
            {
                KitParts.Beam(r, CityLooks.Pole, a + low, new Vector3(dw + 0.1f, 0f, a.z) + low, 0.08f);
                KitParts.Beam(r, CityLooks.Pole, new Vector3(-dw - 0.1f, 0f, a.z) + low, b + low, 0.08f);
            }
        }
        foreach (float x in new[] { -dw - 0.05f, dw + 0.05f })
            KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.1f, d + 0.03f), wall + 0.2f, 0.12f);
        KitParts.Beam(r, CityLooks.Pole, new Vector3(-dw - 0.1f, door, d + 0.04f), new Vector3(dw + 0.1f, door, d + 0.04f), 0.09f);
        r.Begin(KitPart.Plank, CityLooks.OldPlank);
        foreach (float x in new[] { -dw - JambWide, dw })
            r.Box(CityLooks.OldPlank, new Vector3(x, 0f, d - JambDeep), new Vector3(x + JambWide, door, d + JambProud));
        r.Box(CityLooks.OldPlank, new Vector3(-dw - JambWide, door - JambWide, d - JambDeep), new Vector3(dw + JambWide, door, d + JambProud));
        Thatch(homes, r, origin, turn, Vector3.up * h.eaves, h.wide * 0.5f + Overhang, h.deep * 0.5f + Overhang, h.peak - h.eaves);
        Rafters(r, h, w, d, h.HasHearth);
        mesh.Add(r, origin, turn);
        if (h.raise == HomeRaise.Stilts) Step(mesh, homes, h);
        else DoorStone(mesh, plan, h);
        if (h.HasHearth) Hearth(mesh, h);
        else Lamp(mesh, h);
    }

    static void Woven(KitRecipe r, Vector3 from, Vector3 along, Vector3 outward, float length, float high, int seed, float gapFrom, float gapTo, float gapHigh)
    {
        int rows = Mathf.Max(1, Mathf.RoundToInt(high / PanelRow));
        float row = high / rows;
        int panels = Mathf.Max(1, Mathf.RoundToInt(length / PostsEvery));
        float panel = length / panels;
        var face = Quaternion.LookRotation(outward, Vector3.up);
        bool Gap(float x0, float x1, float y0) => gapTo > gapFrom && x1 > gapFrom && x0 < gapTo && y0 < gapHigh;
        void Panel(float x0, float x1, int c, int t)
        {
            if (x1 - x0 < 0.05f) return;
            float y0 = c * row, jitter = TestGround.Hash(seed, c * 997 + t, 211);
            float bottom = c == 0 ? y0 : y0 - PanelLap, top = y0 + row;
            var at = from + along * ((x0 + x1) * 0.5f) + Vector3.up * ((bottom + top) * 0.5f) + outward * (c * PanelStep + (jitter - 0.5f) * 0.008f);
            float aged = TestGround.Hash(seed, c * 991 + t, 213);
            string look = (c == 0 && aged < FootOld) || (c == 1 && aged < AboveOld) ? CityLooks.OldPlait : CityLooks.Plait;
            r.Begin(KitPart.Panel, look);
            r.Add(SolidShape.Box, look, at, new Vector3(x1 - x0 + 0.03f, top - bottom, WeaveThick), face * Quaternion.Euler(-PanelKick, 0f, (jitter - 0.5f) * 1.2f));
        }
        for (int c = 0; c < rows; c++)
            for (int t = 0; t < panels; t++)
            {
                float x0 = t * panel, x1 = x0 + panel;
                if (!Gap(x0, x1, c * row)) { Panel(x0, x1, c, t); continue; }
                Panel(x0, Mathf.Min(x1, gapFrom), c, t);
                Panel(Mathf.Max(x0, gapTo), x1, c, t);
            }
        for (int c = 1; c < rows; c++)
        {
            float y = c * row, x = 0f;
            while (x < length)
            {
                float next = x;
                while (next < length && !Gap(next, next + 0.05f, y - 0.01f)) next += 0.05f;
                if (next - x > 0.2f) KitParts.Beam(r, CityLooks.Pole, from + along * x + Vector3.up * y + outward * (c * PanelStep + WeaveThick), from + along * next + Vector3.up * y + outward * (c * PanelStep + WeaveThick), BindingThick);
                x = next + 0.05f;
            }
        }
    }

    static float RoofAt(HomeHut h, float across)
    {
        float reach = (h.deep * 0.5f + Overhang) * SidesOut;
        float f = Mathf.Clamp01(1f - across / reach);
        return h.eaves + (h.peak - h.eaves) * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
    }

    static void Rafters(KitRecipe r, HomeHut h, float w, float d, bool hearth)
    {
        float halfLong = (w + Overhang) * EndsOut;
        float ridgeHalf = Mathf.Max(0.3f, ThatchShape.Ridge * halfLong / (1f + ThatchShape.Ridge) - 0.15f);
        int n = Mathf.Max(1, Mathf.RoundToInt(2f * ridgeHalf / RaftersEvery));
        float ridge = RoofAt(h, 0f) - 0.22f;
        float knee = RoofAt(h, d * 0.5f) - 0.16f;
        for (int k = 0; k <= n; k++)
        {
            float x = -ridgeHalf + 2f * ridgeHalf * k / n;
            for (int s = -1; s <= 1; s += 2)
            {
                var foot = new Vector3(x, h.wall + 0.05f, s * (d - 0.02f));
                var mid = new Vector3(x, knee + 0.02f, s * d * 0.5f);
                var top = new Vector3(x, ridge, s * 0.1f);
                string look = hearth && Mathf.Abs(x) < ThingPieces.SootReach ? CityLooks.Pole + KitMesh.Sooted : CityLooks.Pole;
                KitParts.Beam(r, look, foot, mid, 0.07f);
                KitParts.Beam(r, look, mid, top, 0.065f);
            }
        }
        for (int e = -1; e <= 1; e += 2)
            for (int s = -1; s <= 1; s += 2)
            {
                var corner = new Vector3(e * (w - 0.02f), h.wall + 0.05f, s * (d - 0.02f));
                var end = new Vector3(e * ridgeHalf, ridge, 0f);
                var mid = (corner + end) * 0.5f + Vector3.down * HipDip;
                KitParts.Beam(r, CityLooks.Pole, corner, mid, 0.07f);
                KitParts.Beam(r, CityLooks.Pole, mid, end, 0.065f);
            }
        string sooted = hearth ? KitMesh.Sooted : "";
        KitParts.Beam(r, CityLooks.Log + sooted, new Vector3(-ridgeHalf, ridge, 0f), new Vector3(ridgeHalf, ridge, 0f), 0.12f);
        for (int s = -1; s <= 1; s += 2) KitParts.Beam(r, CityLooks.Pole + sooted, new Vector3(-ridgeHalf, knee, s * d * 0.5f), new Vector3(ridgeHalf, knee, s * d * 0.5f), 0.07f);
        Hung(r, h, ridgeHalf, knee, d, n, hearth);
    }

    public const float FootOld = 0.85f, AboveOld = 0.3f;
    public const float HungShare = 0.8f, HungDrop = 0.3f, HungClear = 0.2f, SpearUnder = 0.06f, HungOffHearth = 0.6f, NetWide = 0.7f, NetSplay = 8f;

    static void Hung(KitRecipe r, HomeHut h, float ridgeHalf, float knee, float d, int bays, bool hearth)
    {
        float lowest = h.wall + HungClear;
        for (int k = 0; k < bays; k++)
            for (int s = -1; s <= 1; s += 2)
            {
                int salt = k * 2 + (s + 1) / 2;
                if (TestGround.Hash(h.index, salt, 401) > HungShare) continue;
                float x = -ridgeHalf + 2f * ridgeHalf * (k + 0.5f) / bays + (TestGround.Hash(h.index, salt, 403) - 0.5f) * 0.3f;
                if (hearth && Mathf.Abs(x) < HungOffHearth) continue;
                var hook = new Vector3(x, knee - 0.04f, s * d * 0.5f);
                float drop = Mathf.Min(HungDrop + 0.2f * TestGround.Hash(h.index, salt, 405), hook.y - lowest);
                int kind = Mathf.FloorToInt(TestGround.Hash(h.index, salt, 407) * 4f);
                var low = hook + Vector3.down * drop;
                switch (kind)
                {
                    case 0:
                        for (int e = -1; e <= 1; e += 2) KitParts.Beam(r, CityLooks.Rope, hook + Vector3.right * (e * 0.25f), low + Vector3.right * (e * 0.25f), 0.012f);
                        KitParts.Beam(r, CityLooks.OldThatch, low + Vector3.left * 0.4f, low + Vector3.right * 0.4f, 0.16f);
                        for (int e = -1; e <= 1; e += 2) KitParts.Beam(r, CityLooks.Rope, low + Vector3.right * (e * 0.25f - 0.015f), low + Vector3.right * (e * 0.25f + 0.015f), 0.175f);
                        break;
                    case 1:
                        for (int e = -1; e <= 1; e += 2) KitParts.Beam(r, CityLooks.Rope, hook + Vector3.right * (e * 0.3f), low + Vector3.right * (e * 0.3f), 0.012f);
                        KitParts.Beam(r, CityLooks.OldPlait, low + Vector3.left * 0.45f, low + Vector3.right * 0.45f, 0.15f);
                        for (int e = -1; e <= 1; e += 2) KitParts.Beam(r, CityLooks.Rope, low + Vector3.right * (e * 0.3f - 0.015f), low + Vector3.right * (e * 0.3f + 0.015f), 0.165f);
                        break;
                    case 2:
                        r.Begin(KitPart.Beam, CityLooks.Net);
                        for (int e = -1; e <= 1; e += 2)
                        {
                            var hang = hook + new Vector3(0f, -drop * 0.5f, e * 0.06f);
                            r.Add(SolidShape.Box, CityLooks.Net, hang, new Vector3(NetWide, drop + 0.1f, 0.015f), Quaternion.Euler(e * NetSplay, 0f, 0f));
                        }
                        break;
                    default:
                        float rise = TestGround.Hash(h.index, salt, 409) - 0.5f;
                        var foot = new Vector3(x - 1f, knee - SpearUnder, s * (d * 0.5f + 0.05f));
                        var tip = new Vector3(x + 1f, knee - SpearUnder + rise * 0.1f, s * (d * 0.5f + 0.05f));
                        KitParts.Beam(r, CityLooks.Pole, foot, tip, 0.035f);
                        for (int e = -1; e <= 1; e += 2) KitParts.Lashing(r, Vector3.Lerp(foot, tip, 0.5f + e * 0.3f), 0.05f, false);
                        break;
                }
            }
    }

    static void Stone(KitRecipe r, string look, Vector3 at, Vector3 size, float turn)
    {
        r.Begin(KitPart.Footing, look);
        r.Add(SolidShape.Smooth, look, at, size, Quaternion.Euler(0f, turn, 0f));
    }

    static void DoorStone(KitMesh mesh, HomeVillagePlan plan, HomeHut h)
    {
        var at = h.Door + h.Front * 0.38f;
        float ground = plan.Ground(at), rise = h.floor - ground;
        if (rise < StoneFrom) return;
        var r = Recipe("door stone", h.index);
        float top = ground + Mathf.Min(rise * 0.5f, 0.25f), deep = top - ground + 0.12f;
        var across = new Vector2(h.Front.y, -h.Front.x);
        for (int k = 0; k < 2; k++)
        {
            float u = TestGround.Hash(h.index, k, 431), v = TestGround.Hash(h.index, k, 433);
            var c = at + across * ((k == 0 ? -0.27f : 0.25f) + 0.05f * u) + h.Front * 0.06f * v;
            float wide = 0.52f + 0.12f * v, depth = 0.42f + 0.1f * u, lower = 0.02f * k;
            Stone(r, k == 0 ? CityLooks.Rubble : CityLooks.Stone, new Vector3(c.x, top - lower - deep * 0.5f, c.y), new Vector3(wide, deep, depth), h.doorTo + 9f * (u - 0.5f) + 7f * k);
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    static void Hearth(KitMesh mesh, HomeHut h)
    {
        var r = Recipe("hearth", h.index);
        var at = new Vector3(h.at.x, h.floor, h.at.y);
        for (int k = 0; k < 8; k++)
        {
            float a = (k + 0.3f * TestGround.Hash(h.index, k, 401)) * Mathf.PI / 4f;
            float size = 0.2f + 0.05f * TestGround.Hash(h.index, k, 403);
            Stone(r, WeatheredStone(h.index * 17 + k, 5), at + new Vector3(Mathf.Cos(a) * 0.42f, 0.05f, Mathf.Sin(a) * 0.42f), new Vector3(size, size * 0.55f, size * 0.8f), a * Mathf.Rad2Deg);
        }
        r.Begin(KitPart.Plank, CityLooks.Soot);
        r.Add(SolidShape.Smooth, CityLooks.Soot, at + Vector3.up * 0.02f, new Vector3(0.6f, 0.04f, 0.6f), Quaternion.identity);
        for (int k = 0; k < 3; k++) KitParts.Beam(r, CityLooks.OldLog, at + Quaternion.Euler(0f, k * 120f + h.index * 23f, 0f) * new Vector3(0f, 0.06f, 0.4f), at + Vector3.up * 0.1f, 0.06f);
        for (int k = 0; k < Embers; k++)
        {
            float a = (k * 137f + h.index * 29f) * Mathf.Deg2Rad, outBy = 0.06f + 0.12f * TestGround.Hash(h.index, k, 407), size = 0.05f + 0.04f * TestGround.Hash(h.index, k, 409);
            r.Begin(KitPart.Plank, CityLooks.Ember);
            r.Add(SolidShape.Smooth, CityLooks.Ember, at + new Vector3(Mathf.Cos(a) * outBy, 0.05f, Mathf.Sin(a) * outBy), new Vector3(size, size * 0.5f, size * 0.8f), Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f));
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    static void Lamp(KitMesh mesh, HomeHut h)
    {
        var r = Recipe("lamp", h.index);
        var at2 = h.World(new Vector2(h.wide * 0.5f - LampIn, -h.deep * 0.5f + LampIn));
        var at = new Vector3(at2.x, h.floor, at2.y);
        var look = WeatheredStone(h.index, 4);
        r.Begin(KitPart.Footing, look);
        r.Add(SolidShape.Smooth, look, at + Vector3.up * 0.1f, new Vector3(0.3f, 0.2f, 0.3f), Quaternion.identity);
        r.Begin(KitPart.Plank, CityLooks.Soot);
        r.Add(SolidShape.Smooth, CityLooks.Soot, at + Vector3.up * 0.21f, new Vector3(0.2f, 0.05f, 0.2f), Quaternion.identity);
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    static void Thatch(Transform homes, KitRecipe r, Vector3 origin, Quaternion turn, Vector3 up, float along, float across, float rise)
    {
        along = along * EndsOut;
        across = across * SidesOut;
        var foot = origin + up;
        var thatchTurn = across > along ? turn * Quaternion.Euler(0f, 90f, 0f) : turn;
        float halfLong = Mathf.Max(along, across), halfAcross = Mathf.Min(along, across);
        BuildingKit.LongPitch(homes, foot, halfLong, halfAcross, rise, thatchTurn);
        float ridge = ThatchShape.Ridge * halfLong / (1f + ThatchShape.Ridge) + RidgePast;
        var axis = Quaternion.Inverse(turn) * (thatchTurn * Vector3.right);
        var top = up + Vector3.up * (rise - 0.04f);
        var a = top - axis * ridge;
        var b = top + axis * ridge;
        KitParts.Beam(r, CityLooks.OldThatch, a, b, RidgeBundle);
        int ties = Mathf.Max(2, Mathf.RoundToInt(2f * ridge / 0.8f));
        for (int k = 0; k <= ties; k++)
            KitParts.Beam(r, CityLooks.Rope, Vector3.Lerp(a, b, k / (float)ties) - axis * 0.03f, Vector3.Lerp(a, b, k / (float)ties) + axis * 0.03f, RidgeBundle + 0.04f);
        var side = Vector3.Cross(Vector3.up, axis).normalized;
        foreach (var end in new[] { a, b })
            for (int s = -1; s <= 1; s += 2)
                KitParts.Beam(r, CityLooks.Pole, end - side * (s * 0.15f) - Vector3.up * 0.05f, end + side * (s * Horn * 0.4f) + Vector3.up * Horn, 0.06f);
    }

    static void Step(KitMesh mesh, Transform homes, HomeHut h)
    {
        var r = Recipe("notched log", h.index);
        var top = new Vector3(h.Door.x, h.floor - 0.05f, h.Door.y);
        var foot = new Vector3(h.stepFoot.x, h.stepFootHigh - 0.1f, h.stepFoot.y);
        KitParts.Beam(r, CityLooks.Log, foot, top, 0.24f);
        var d = top - foot;
        int notches = Mathf.Max(1, Mathf.RoundToInt(d.y / 0.3f));
        var side = Vector3.Cross(Vector3.up, d).normalized;
        for (int k = 1; k < notches; k++)
        {
            var at = Vector3.Lerp(foot, top, k / (float)notches) + Vector3.up * 0.11f;
            r.Begin(KitPart.Plank, CityLooks.OldLog);
            r.Add(SolidShape.Box, CityLooks.OldLog, at, new Vector3(0.26f, 0.05f, 0.14f), Quaternion.LookRotation(side, Vector3.up) * Quaternion.Euler(0f, 90f, 0f));
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        var ramp = new GameObject("Notched log, walked").transform;
        ramp.SetParent(homes, false);
        var start = foot + Vector3.up * 0.08f;
        var end = top + Vector3.up * 0.04f;
        ramp.SetPositionAndRotation((start + end) * 0.5f, Quaternion.LookRotation(end - start, Vector3.up));
        ramp.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.7f, 0.08f, (end - start).magnitude + 0.3f);
    }

    static void Shed(KitMesh mesh, Transform homes, HomeVillagePlan plan, HomeHut h)
    {
        var r = Recipe("canoe shed", h.index);
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        var origin = new Vector3(h.at.x, h.floor, h.at.y);
        if (h.posts.Count > 0)
            for (int i = 0; i < h.posts.Count; i++)
            {
                var foot = Local(origin, turn, h.posts[i], plan.Ground(h.posts[i]) - 0.3f);
                KitParts.Post(r, CityLooks.Pole, foot, h.wall + 0.3f - foot.y, 0.15f);
            }
        for (int s = -1; s <= 1; s += 2) KitParts.Beam(r, CityLooks.Log, new Vector3(s * w, h.wall, -d - 0.2f), new Vector3(s * w, h.wall, d + 0.2f), 0.16f);
        Thatch(homes, r, origin, turn, Vector3.up * (h.wall - 0.1f), h.wide * 0.5f + Overhang, h.deep * 0.5f + Overhang, h.peak - h.wall + 0.1f);
        mesh.Add(r, origin, turn);
    }

    static void Pads(KitMesh solid, KitMesh drawn, Transform homes, HomeVillagePlan plan)
    {
        if (plan.works == null) return;
        var r = Recipe("old folk's platform", 149);
        var kerbs = Recipe("old folk's kerb", 149);
        var flights = Flights(plan);
        int n = 0;
        for (int wi = 0; wi < plan.works.walls.Count; wi++)
        {
            var w = plan.works.walls[wi];
            float length = Vector2.Distance(w.from, w.to);
            var along = (w.to - w.from) / Mathf.Max(length, 0.01f);
            float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
            var outward = new Vector3(w.outward.x, 0f, w.outward.y);
            for (int course = 0; course < 6; course++)
            {
                float y0 = w.top - (course + 1) * Course;
                float shift = course % 2 == 0 ? 0f : 0.28f;
                for (float x = -shift; x < length; n++)
                {
                    float stone = 0.42f + 0.3f * (0.5f + 0.5f * TestGround.Hash(n, course, 151));
                    float lo = Mathf.Max(0f, x), hi = Mathf.Min(length, x + stone);
                    x += stone + 0.03f;
                    if (hi - lo < 0.12f || Climbed(flights, wi, lo, hi)) continue;
                    var p = w.from + along * ((lo + hi) * 0.5f) + w.outward * 0.22f;
                    if (y0 + Course < plan.Ground(p + w.outward * 0.3f) - 0.25f) continue;
                    float high = Course * (0.85f + 0.12f * TestGround.Hash(n, course, 157));
                    var at = new Vector3(p.x, y0 + Course * 0.5f, p.y) + outward * (0.03f * course + 0.02f * TestGround.Hash(n, 1, 159));
                    var look = WeatheredStone(n, course);
                    r.Begin(KitPart.Wall, look);
                    r.Add(SolidShape.Box, look, at, new Vector3(0.5f, high, hi - lo - 0.02f), Quaternion.Euler(2f * TestGround.Hash(n, 2, 161), yaw, 2f * TestGround.Hash(n, 3, 163)));
                }
            }
        }
        foreach (var p in plan.pads)
        {
            var pad = p.pad;
            for (int side = 0; side < 4; side++)
            {
                float half = side % 2 == 0 ? pad.wide * 0.5f : pad.deep * 0.5f, across = side % 2 == 0 ? pad.deep * 0.5f : pad.wide * 0.5f;
                for (float t = -half; t < half; t += 0.5f, n++)
                {
                    var local = side switch { 0 => new Vector2(t, -across), 1 => new Vector2(across, t), 2 => new Vector2(-t, across), _ => new Vector2(-across, -t) };
                    var at = pad.World(local);
                    float y = plan.Ground(at);
                    var look = WeatheredStone(n, 5);
                    kerbs.Begin(KitPart.Footing, look);
                    kerbs.Add(SolidShape.Box, look, new Vector3(at.x, y + 0.02f, at.y), new Vector3(0.34f + 0.16f * TestGround.Hash(n, 5, 153), 0.14f + 0.06f * TestGround.Hash(n, 6, 154), 0.28f), Quaternion.Euler(0f, pad.turn + (side % 2 == 0 ? 0f : 90f) + 8f * TestGround.Hash(n, 7, 155), 0f));
                }
            }
            n = BankStones(kerbs, plan, pad, n);
            PadFloor(drawn, homes, pad, n);
        }
        solid.Add(r, Vector3.zero, Quaternion.identity);
        drawn.Add(kerbs, Vector3.zero, Quaternion.identity);
        Steps(drawn, homes, plan, flights);
    }

    public const float FloorTrodden = 0.3f, FloorUnder = 0.3f, StoneFrom = 0.06f, RampFrom = 0.02f, RampSlope = 0.3f, RampLeast = 0.6f, RampThick = 0.1f, PadFloorOver = 0.03f, PadFloorDeep = 0.5f, FlightLanding = 1.2f, FlightRun = 0.7f;

    public static List<(int wall, float from, float to)> Flights(HomeVillagePlan plan)
    {
        var made = new List<(int wall, float from, float to)>();
        if (plan.works == null) return made;
        for (int wi = 0; wi < plan.works.walls.Count; wi++)
        {
            var wall = plan.works.walls[wi];
            float length = wall.Length;
            if (length < 0.3f) continue;
            var dir = (wall.to - wall.from) / length;
            foreach (var way in plan.ways)
            {
                var walked = WaysThroughWalls.Walked(way.line);
                for (int k = 1; k < walked.Count; k++)
                {
                    if (!WaysThroughWalls.Crosses(walked[k - 1], walked[k], wall.from, wall.to, out var at)) continue;
                    var step = (walked[k] - walked[k - 1]).normalized;
                    float sin = Mathf.Abs(dir.x * step.y - dir.y * step.x);
                    float least = Mathf.Max(WorkedGround.FlightLeast, way.wide * 0.5f + WorkedGround.FlightClear);
                    float open = Mathf.Min(least / Mathf.Max(0.5f, sin), least + WorkedGround.FlightSlantMost);
                    float mid = Vector2.Dot(at - wall.from, dir);
                    made.Add((wi, Mathf.Max(0f, mid - open), Mathf.Min(length, mid + open)));
                }
            }
        }
        made.Sort((a, b) => a.wall != b.wall ? a.wall.CompareTo(b.wall) : a.from.CompareTo(b.from));
        var joined = new List<(int wall, float from, float to)>();
        foreach (var f in made)
        {
            int last = joined.Count - 1;
            if (last >= 0 && joined[last].wall == f.wall && f.from <= joined[last].to + WorkedGround.FlightApartLeast) joined[last] = (f.wall, joined[last].from, Mathf.Max(joined[last].to, f.to));
            else joined.Add(f);
        }
        return joined;
    }

    static bool Climbed(List<(int wall, float from, float to)> flights, int wall, float lo, float hi)
    {
        foreach (var f in flights) if (f.wall == wall && hi > f.from - 0.05f && lo < f.to + 0.05f) return true;
        return false;
    }

    static void Steps(KitMesh drawn, Transform homes, HomeVillagePlan plan, List<(int wall, float from, float to)> flights)
    {
        var r = Recipe("steps up the wall", 149);
        foreach (var s in WorkedGround.FlightStones(plan.works, plan.Ground, flights))
        {
            string look = s.tone > 0.62f ? CityLooks.Stone : s.tone > 0.45f ? CityLooks.Dulled : CityLooks.Mossed;
            r.Begin(KitPart.Footing, look);
            r.Add(SolidShape.Box, look, s.at, new Vector3(s.size, s.size * s.flat, Mathf.Max(0.05f, s.deep)), Quaternion.Euler(0f, s.turn, 0f));
        }
        drawn.Add(r, Vector3.zero, Quaternion.identity);
        foreach (var (wi, from, to) in flights)
        {
            var wall = plan.works.walls[wi];
            var dir = (wall.to - wall.from).normalized;
            var mid = wall.from + dir * ((from + to) * 0.5f);
            float wide = to - from;
            var top = mid + wall.outward * (GroundWorks.WallBack - 0.05f);
            var foot = mid + wall.outward * (GroundWorks.WallThick + WorkedGround.PastTheFace + FlightRun);
            Ramp(homes, "Steps up the wall, walked", mid - wall.outward * FlightLanding, wall.top, top, wall.top, wide);
            Ramp(homes, "Steps up the wall, walked", top, wall.top, foot, plan.Ground(foot), wide);
        }
    }

    public const float BankStoneFrom = 0.22f, BankStoneEvery = 0.55f, BankStoneShare = 0.3f;

    static int BankStones(KitRecipe kerbs, HomeVillagePlan plan, EarthPad pad, int n)
    {
        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? pad.wide * 0.5f : pad.deep * 0.5f, across = side % 2 == 0 ? pad.deep * 0.5f : pad.wide * 0.5f;
            var outLocal = side switch { 0 => new Vector2(0f, -1f), 1 => new Vector2(1f, 0f), 2 => new Vector2(0f, 1f), _ => new Vector2(-1f, 0f) };
            for (float t = -half + 0.3f; t < half - 0.1f; t += BankStoneEvery, n++)
            {
                var local = side switch { 0 => new Vector2(t, -across), 1 => new Vector2(across, t), 2 => new Vector2(-t, across), _ => new Vector2(-across, -t) };
                var edge = pad.World(local);
                var outward = pad.World(local + outLocal) - edge;
                float rise = plan.Ground(edge + outward * 0.45f) - pad.floor;
                if (rise < BankStoneFrom || TestGround.Hash(n, 8, 165) * 0.5f + 0.5f > BankStoneShare) continue;
                float size = Mathf.Lerp(0.22f, 0.4f, 0.5f + 0.5f * TestGround.Hash(n, 9, 167));
                float up = Mathf.Lerp(0.2f, 0.65f, 0.5f + 0.5f * TestGround.Hash(n, 10, 169)) * rise;
                var at = edge + outward * (up / GroundWorks.EarthStands);
                var face = new Vector3(-outward.x * GroundWorks.EarthStands, 1f, -outward.y * GroundWorks.EarthStands).normalized;
                var look = WeatheredStone(n, 4);
                var centre = new Vector3(at.x, pad.floor + up, at.y) - face * (size * 0.14f);
                kerbs.Begin(KitPart.Footing, look);
                kerbs.Add(SolidShape.Box, look, centre, new Vector3(size * 1.25f, size * 0.8f, size * 0.45f), Quaternion.LookRotation(face, Vector3.up) * Quaternion.Euler(0f, 0f, 25f * TestGround.Hash(n, 12, 173)));
            }
        }
        return n;
    }

    static void PadFloor(KitMesh drawn, Transform homes, EarthPad pad, int seed)
    {
        var r = Recipe("pad's floor", seed);
        r.Begin(KitPart.Footing, CityLooks.EarthFloor);
        r.Add(SolidShape.Box, CityLooks.EarthFloor, new Vector3(pad.centre.x, pad.floor + PadFloorOver - PadFloorDeep * 0.5f, pad.centre.y), new Vector3(pad.wide - 0.3f, PadFloorDeep, pad.deep - 0.3f), Quaternion.Euler(0f, pad.turn, 0f));
        drawn.Add(r, Vector3.zero, Quaternion.identity);
        var floor = new GameObject("Pad's floor, walked").transform;
        floor.SetParent(homes, false);
        floor.SetPositionAndRotation(new Vector3(pad.centre.x, pad.floor + PadFloorOver - PadFloorDeep * 0.5f, pad.centre.y), Quaternion.Euler(0f, pad.turn, 0f));
        floor.gameObject.AddComponent<BoxCollider>().size = new Vector3(pad.wide, PadFloorDeep, pad.deep);
    }

    static void Ramp(Transform homes, string name, Vector2 from, float fromY, Vector2 to, float toY, float wide)
    {
        var a = new Vector3(from.x, fromY - RampThick * 0.5f, from.y);
        var b = new Vector3(to.x, toY - RampThick * 0.5f, to.y);
        var ramp = new GameObject(name).transform;
        ramp.SetParent(homes, false);
        ramp.SetPositionAndRotation((a + b) * 0.5f, Quaternion.LookRotation(b - a, Vector3.up));
        ramp.gameObject.AddComponent<BoxCollider>().size = new Vector3(wide, RampThick, (b - a).magnitude);
    }

    static void Threshold(Transform homes, HomeVillagePlan plan, HomeHut h)
    {
        if (h.kept || h.form == HomeForm.Shed || h.raise == HomeRaise.Stilts) return;
        float floor = h.Round ? h.floor - HutPlan.FloorUp : h.floor;
        float inAt = h.Round ? 0.6f : 0f;
        var start = h.Door + h.Front * inAt;
        float ground = plan.Ground(h.Door + h.Front * (inAt + 0.4f));
        float rise = floor - ground;
        if (rise < RampFrom) return;
        float run = Mathf.Max(RampLeast, rise / RampSlope);
        var foot = start + h.Front * run;
        Ramp(homes, "Doorstep, walked", start - h.Front * 0.05f, floor, foot, plan.Ground(foot), h.Round ? 1.2f : DoorWide + 0.2f);
    }

    static string WeatheredStone(int n, int course)
    {
        float u = 0.5f + 0.5f * TestGround.Hash(n, course, 167);
        return u < 0.45f ? CityLooks.Mossed : u < 0.8f ? CityLooks.Dulled : CityLooks.Rubble;
    }

    static void Shore(KitMesh mesh, HomeVillagePlan plan, HomeShore s)
    {
        var r = Recipe("shore", s.hut * 17 + (int)(s.lng * 10f));
        var along = s.Along;
        float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
        var turn = Quaternion.Euler(0f, yaw, 0f);
        float ground = plan.Ground(s.at);
        switch (s.kind)
        {
            case HomeShoreKind.Canoe:
                Canoe(r, s.lng, s.upturned);
                break;
            case HomeShoreKind.NetRack:
                Rack(r, s.lng, plan, s.at, along, ground);
                break;
            default:
                Floats(r, s.lng);
                break;
        }
        mesh.Add(r, new Vector3(s.at.x, ground, s.at.y), turn);
    }

    public const float WoodpileHigh = 0.8f, RackPost = 0.14f, RackHigh = 2.2f;

    static void Solids(Transform homes, HomeVillagePlan plan)
    {
        void Box(string name, Vector3 at, float yaw, Vector3 size)
        {
            var solid = new GameObject(name).transform;
            solid.SetParent(homes, false);
            solid.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            solid.gameObject.AddComponent<BoxCollider>().size = size;
        }
        foreach (var s in plan.shore)
        {
            var along = s.Along;
            float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, ground = plan.Ground(s.at);
            var turn = Quaternion.Euler(0f, yaw, 0f);
            var at = new Vector3(s.at.x, ground, s.at.y);
            if (s.kind == HomeShoreKind.Canoe)
            {
                float beam = 0.62f + 0.04f * s.lng;
                Box("Canoe, solid", at + Vector3.up * 0.3f, yaw, new Vector3(beam, 0.6f, s.lng));
                if (!s.upturned) Box("Outrigger, solid", at + turn * new Vector3(1.75f, 0.2f, 0f), yaw, new Vector3(0.25f, 0.4f, s.lng * 0.62f));
            }
            else if (s.kind == HomeShoreKind.NetRack)
                for (int k = -1; k <= 1; k += 2)
                {
                    var p = s.at + along * (k * s.lng * 0.5f);
                    Box("Rack post, solid", new Vector3(p.x, plan.Ground(p) + RackHigh * 0.5f, p.y), yaw, new Vector3(RackPost, RackHigh, RackPost));
                }
        }
        foreach (var t in plan.things)
            if (t.kind == ThingKind.Woodpile && !t.inside)
                Box("Woodpile, solid", new Vector3(t.at.x, t.y + WoodpileHigh * 0.5f, t.at.y), t.turn, new Vector3(t.half.x * 2f, WoodpileHigh, t.half.y * 2f));
    }

    static void Canoe(KitRecipe r, float length, bool upturned)
    {
        float beam = 0.62f + 0.04f * length, deep = 0.48f;
        float y = upturned ? deep * 0.5f + 0.02f : deep * 0.5f + 0.06f;
        r.Begin(KitPart.Plank, CityLooks.OldLog);
        r.Add(SolidShape.Smooth, CityLooks.OldLog, new Vector3(0f, y, 0f), new Vector3(beam, length, deep), Quaternion.Euler(90f, 0f, 0f));
        if (!upturned)
        {
            r.Begin(KitPart.Plank, CityLooks.Soot);
            r.Add(SolidShape.Smooth, CityLooks.Soot, new Vector3(0f, y + deep * 0.36f, 0f), new Vector3(beam * 0.72f, length * 0.84f, 0.06f), Quaternion.Euler(90f, 0f, 0f));
            for (int k = -1; k <= 1; k += 2)
            {
                var boom = new Vector3(0f, y + deep * 0.48f, k * length * 0.16f);
                KitParts.Beam(r, CityLooks.Pole, boom + Vector3.left * 0.2f, boom + Vector3.right * 1.75f + Vector3.down * 0.25f, 0.07f);
            }
            r.Begin(KitPart.Plank, CityLooks.Log);
            r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(1.75f, 0.14f, 0f), new Vector3(0.18f, length * 0.62f, 0.18f), Quaternion.Euler(90f, 0f, 0f));
            KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-0.05f, y + 0.3f, length * 0.32f), new Vector3(0.12f, 0.08f, length * 0.32f + 1.3f), 0.05f);
        }
        else
            for (int k = -1; k <= 1; k += 2)
                KitParts.Beam(r, CityLooks.Log, new Vector3(-0.5f, 0.06f, k * length * 0.3f), new Vector3(0.5f, 0.06f, k * length * 0.3f), 0.12f);
    }

    static void Rack(KitRecipe r, float length, HomeVillagePlan plan, Vector2 at, Vector2 along, float ground)
    {
        float top = 1.9f;
        for (int k = -1; k <= 1; k += 2)
        {
            var p = at + along * (k * length * 0.5f);
            float y = plan.Ground(p) - ground;
            KitParts.Post(r, CityLooks.Pole, new Vector3(0f, y - 0.3f, k * length * 0.5f), top + 0.35f - y, 0.11f);
            KitParts.Beam(r, CityLooks.Pole, new Vector3(0f, top - 0.05f, k * length * 0.5f), new Vector3(k * 0.22f, top + 0.25f, k * length * 0.5f), 0.06f);
        }
        KitParts.Beam(r, CityLooks.Pole, new Vector3(0f, top, -length * 0.5f - 0.25f), new Vector3(0f, top, length * 0.5f + 0.25f), 0.08f);
        int nets = 2;
        for (int k = 0; k < nets; k++)
        {
            float z0 = -length * 0.5f + length * k / nets + 0.15f, z1 = -length * 0.5f + length * (k + 1) / nets - 0.15f;
            float drop = 1.05f + 0.3f * k;
            r.Begin(KitPart.Panel, CityLooks.Net);
            r.Add(SolidShape.Box, CityLooks.Net, new Vector3(0.03f * (k * 2 - 1), top - drop * 0.5f, (z0 + z1) * 0.5f), new Vector3(0.03f, drop, z1 - z0), Quaternion.Euler(0f, 0f, 4f * (k * 2 - 1)));
        }
    }

    static void Floats(KitRecipe r, float across)
    {
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2.4f, d = across * 0.35f * Mathf.Sqrt((k + 0.5f) / 9f);
            var at = new Vector3(Mathf.Cos(a) * d, 0.1f + (k % 3 == 0 ? 0.12f : 0f), Mathf.Sin(a) * d);
            bool stone = k % 3 == 1;
            string look = stone ? CityLooks.Stone : CityLooks.OldLog;
            r.Begin(KitPart.Plank, look);
            r.Add(SolidShape.Smooth, look, at, stone ? new Vector3(0.2f, 0.12f, 0.16f) : new Vector3(0.22f, 0.2f, 0.22f), Quaternion.Euler(90f, k * 40f, 0f));
        }
    }

    static void Inside(KitMesh mesh, HomeVillagePlan plan)
    {
        var r = Recipe("inside", 149);
        foreach (var t in plan.things)
        {
            if (!t.inside || t.hut < 0) continue;
            var recipe = ThingKit.Make(t.kind, t.variation, t.onWall);
            ThingPieces.Put(r, recipe, new Vector3(t.at.x, t.y + ThingPieces.FloorHigh, t.at.y), ThingPieces.Facing(t.turn, t.tipped), KitMesh.Sheltered);
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }
}
