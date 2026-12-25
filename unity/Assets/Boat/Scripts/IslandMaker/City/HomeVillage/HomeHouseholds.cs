using System.Collections.Generic;
using UnityEngine;

// What each household of the starting village owns and where it lies (C149, furniture-brief.md, in the island people's own things): inside, a sleeping mat for each sleeper laid out from the wall toward the hearth (in the walk-in hut on the very places play rests on today), the gourd and the carved bowl by the hearth, the grater and the mortar where food is made, baskets against the wall, the trade's things by the door and a child's toy on a mat; outside, the trade's work where it was last done (a fisher's net heap, floats, traps and paddles, the net-mender's frame and stool in the shade by his door, the weaver's mat half plaited on the ground, the boatwright's chips, block and paddles being carved), a woodpile against the wall in the lee of the steady wind (HomeVillageSite.Lee), a gourd and a broom by the door, and toys strayed toward the clearing and the water where children live and none where none do. Each thing slides out a ring at a time from where it is wanted until it keeps off every hut, door, way, game piece, canoe and thing, inside its hut's wall and off its hearth and door's way, or on ground no steeper than the yard plan's; under a stilt house only what is kept there. Every turn and nudge is Seeded. What leans on a wall (a broom, a paddle) stands as far out as its lean reaches, its head to the wall's face and no further (AgainstTheWall; on the evening of 24 December a broom stood through the wall).
public static class HomeHouseholds
{
    public const int Salt = 14970, Rings = 18, Tries = 8;
    public const float Ring = 0.3f, Apart = 0.08f, WallIn = 0.12f, HearthKeep = 0.75f, DoorWay = 0.45f, DoorKeep = 1.6f, DoorHalf = 0.6f, WayRoom = 0.25f, UnderLeast = 0.9f, MatOut = 0.62f;

    public static readonly ThingKind[] Theirs =
    {
        ThingKind.Stool, ThingKind.Basket, ThingKind.Crock, ThingKind.Woodpile, ThingKind.ChoppingBlock, ThingKind.NetHeap, ThingKind.NetFloat, ThingKind.FishBasket, ThingKind.Broom,
        ThingKind.Ball, ThingKind.SpinningTop, ThingKind.Doll, ThingKind.ToyBoat, ThingKind.Kite,
        ThingKind.SleepingMat, ThingKind.CarvedBowl, ThingKind.Gourd, ThingKind.FishTrap, ThingKind.NetFrame, ThingKind.Paddle, ThingKind.CoconutGrater, ThingKind.Mortar, ThingKind.FishRack,
    };

    public static bool TheirOwn(ThingKind kind) => System.Array.IndexOf(Theirs, kind) >= 0;

    public static Vector2 Half(ThingKind kind, int variation) => kind switch
    {
        ThingKind.SleepingMat => variation == 3 ? new Vector2(0.45f, 0.12f) : new Vector2(1f, 0.46f),
        ThingKind.CarvedBowl => variation == 3 ? new Vector2(0.26f, 0.26f) : new Vector2(0.18f, 0.18f),
        ThingKind.Gourd => variation == 3 ? new Vector2(0.3f, 0.12f) : new Vector2(0.13f, 0.13f),
        ThingKind.FishTrap => variation == 3 ? new Vector2(0.27f, 0.27f) : new Vector2(0.5f, 0.23f),
        ThingKind.NetFrame => new Vector2(0.95f, 0.35f),
        ThingKind.Paddle => new Vector2(0.14f, 0.06f),
        ThingKind.CoconutGrater => new Vector2(0.62f, 0.15f),
        ThingKind.Mortar => variation == 3 ? new Vector2(0.36f, 0.19f) : new Vector2(0.18f, 0.18f),
        ThingKind.FishRack => variation == 3 ? new Vector2(0.85f, 0.45f) : new Vector2(1.3f, 0.2f),
        _ => YardSizes.Half(kind),
    };

    public static bool Leans(ThingKind kind) => kind is ThingKind.Paddle or ThingKind.Broom || YardSizes.Leant(kind);

    sealed class Want
    {
        public ThingKind kind;
        public Vector2 at;
        public float turn;
        public int variation = -1;
        public bool inside, under, onWall, held;
        public YardUse use = YardUse.Set;
        public string why;
    }

    public static void Furnish(HomeVillagePlan plan)
    {
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            int n = 0;
            foreach (var w in Inside(plan, h)) Lay(plan, h, w, n++);
            foreach (var w in Outside(plan, h)) Lay(plan, h, w, n++);
        }
        if (plan.layout.shed < 0) return;
        var shed = plan.huts[plan.layout.shed];
        int k = 100;
        foreach (var w in ShedThings(shed)) Lay(plan, shed, w, k++);
    }

    static float U(HomeVillagePlan plan, int hut, int k) => Seeded.Unit(plan.site.seed, hut * 61 + k, Salt);

    static Vector2 Round(HomeHut h, float angle, float out_) => h.at + HomeVillageSite.Compass(h.doorTo + angle) * out_;

    static IEnumerable<Want> Inside(HomeVillagePlan plan, HomeHut h)
    {
        var hh = h.household;
        int mats = hh.Mats;
        var site = plan.site;
        for (int m = 0; m < mats; m++)
        {
            float a;
            Vector2 at;
            if (h.kept && m < 3)
            {
                a = h.doorTo + 180f + (m - 1) * 55f + (site.HutHash(HomeVillageSite.WalkInHut * 7 + m + 100) - 0.5f) * 12f;
                at = h.at + HomeVillageSite.Compass(a) * (h.Radius * MatOut);
                yield return new Want { kind = ThingKind.SleepingMat, at = at, turn = a + 90f, variation = 0, inside = true, held = true, why = "a sleeping mat where play lets you lie (the walk-in hut's bed places)" };
                continue;
            }
            if (h.Round)
            {
                a = 180f + (m - (mats - 1) * 0.5f) * (mats > 3 ? 46f : 55f) + (U(plan, h.index, m) - 0.5f) * 14f;
                at = Round(h, a, h.Radius * MatOut);
                yield return new Want { kind = ThingKind.SleepingMat, at = at, turn = h.doorTo + a + 90f, inside = true, variation = m % 3 == 2 ? 2 : m % 2, why = "a sleeping mat, its foot toward the hearth" };
            }
            else
            {
                float x = (m - (mats - 1) * 0.5f) * 1.05f;
                at = h.World(new Vector2(x, -h.deep * 0.5f + 1.15f));
                yield return new Want { kind = ThingKind.SleepingMat, at = at, turn = h.doorTo + 90f + (U(plan, h.index, m) - 0.5f) * 8f, inside = true, variation = m % 3 == 2 ? 2 : m % 2, why = "a sleeping mat along the back wall" };
            }
        }
        float side = U(plan, h.index, 20) < 0.5f ? -1f : 1f;
        var near = h.HasHearth ? h.at : h.World(new Vector2(0f, 0.2f));
        yield return new Want { kind = ThingKind.Gourd, at = near + h.Across * (side * 1.0f) + h.Front * 0.3f, turn = h.doorTo + 30f, inside = true, why = "the water gourd by the hearth" };
        yield return new Want { kind = ThingKind.CarvedBowl, at = near + h.Across * (side * 1.1f) - h.Front * 0.25f, turn = h.doorTo, inside = true, why = "the household's carved bowl" };
        yield return new Want { kind = ThingKind.Basket, at = h.Round ? Round(h, side * 100f, h.Radius - 0.4f) : h.World(new Vector2(side * (h.wide * 0.5f - 0.4f), 0.3f)), turn = h.doorTo, inside = true, why = "a basket against the wall" };
        if (!h.Round)
        {
            float back = -h.deep * 0.5f + 0.35f, wall = h.wide * 0.5f - 0.35f;
            yield return new Want { kind = ThingKind.Crock, at = h.World(new Vector2(-side * wall, back)), turn = h.doorTo + 20f, inside = true, why = "a crock of water in the back corner, out of the sun" };
            yield return new Want { kind = ThingKind.Basket, at = h.World(new Vector2(side * wall, back)), turn = h.doorTo - 15f, inside = true, why = "a lidded basket of the household's cloth and cord in the other corner" };
            yield return new Want { kind = ThingKind.SleepingMat, at = h.World(new Vector2(-side * (wall - 0.1f), back + 1.3f)), turn = h.doorTo + 5f, variation = 3, inside = true, why = "the spare mats rolled against the side wall for guests" };
            yield return new Want { kind = ThingKind.Gourd, at = h.World(new Vector2(side * wall, back + 0.6f)), turn = h.doorTo + 60f, variation = 3, inside = true, why = "a long gourd of coconut oil by the basket" };
            if (hh.trade == HomeTrade.Fisher)
            {
                yield return new Want { kind = ThingKind.NetHeap, at = h.World(new Vector2(-side * (wall - 0.2f), h.deep * 0.5f - 1.4f)), turn = h.doorTo + 90f, inside = true, why = "the good net, kept in out of the sun" };
                yield return new Want { kind = ThingKind.FishTrap, at = h.World(new Vector2(side * (wall - 0.15f), h.deep * 0.5f - 1.2f)), turn = h.doorTo + 90f, variation = 3, inside = true, why = "a pot trap being mended" };
                yield return new Want { kind = ThingKind.Paddle, at = h.World(new Vector2(side * (h.wide * 0.5f - 0.15f), -0.4f)), turn = h.doorTo + 90f, use = YardUse.Leant, onWall = true, inside = true, why = "the best paddle, leant inside" };
            }
        }
        switch (hh.trade)
        {
            case HomeTrade.Grower:
                yield return new Want { kind = ThingKind.CoconutGrater, at = near - h.Across * (side * 1.2f) + h.Front * 0.2f, turn = h.doorTo + 80f * side, inside = true, why = "the grater by the hearth, where the cream is made" };
                yield return new Want { kind = ThingKind.Basket, at = h.Round ? Round(h, -side * 80f, h.Radius - 0.4f) : h.World(new Vector2(-side * (h.wide * 0.5f - 0.4f), 0f)), turn = h.doorTo, inside = true, why = "a basket of coconuts" };
                break;
            case HomeTrade.Weaver:
                yield return new Want { kind = ThingKind.SleepingMat, at = Round(h, -side * 105f, h.Radius - 0.5f), turn = h.doorTo - side * 15f, variation = 3, inside = true, why = "a finished mat, rolled for trade" };
                yield return new Want { kind = ThingKind.SleepingMat, at = Round(h, -side * 80f, h.Radius - 0.5f), turn = h.doorTo - side * 5f, variation = 3, inside = true, why = "another, rolled" };
                yield return new Want { kind = ThingKind.Basket, at = Round(h, -side * 130f, h.Radius - 0.45f), turn = h.doorTo, inside = true, why = "a basket of pandanus strips soaking soft" };
                break;
            case HomeTrade.Fisher:
                yield return new Want { kind = ThingKind.FishBasket, at = h.World(new Vector2(side * 1.1f, h.deep * 0.5f - 0.4f)), turn = h.doorTo, inside = true, why = "the fish basket inside the door" };
                break;
            case HomeTrade.NetMender:
                yield return new Want { kind = ThingKind.NetFloat, at = Round(h, side * 60f, h.Radius - 0.3f), turn = h.doorTo, inside = true, why = "floats waiting to be tied on" };
                break;
            case HomeTrade.Boatwright:
                yield return new Want { kind = ThingKind.Paddle, at = h.World(new Vector2(-side * (h.wide * 0.5f - 0.2f), h.deep * 0.5f - 0.6f)), turn = h.doorTo + 90f, use = YardUse.Leant, onWall = true, inside = true, why = "a new paddle kept in from the sun" };
                break;
            case HomeTrade.Salter:
                yield return new Want { kind = ThingKind.Basket, at = near - h.Across * (side * 1.6f) + h.Front * 0.5f, turn = h.doorTo, inside = true, why = "a basket of dry salt, kept in out of the damp" };
                yield return new Want { kind = ThingKind.Basket, at = near - h.Across * (side * 2.2f) + h.Front * 0.4f, turn = h.doorTo + 20f, inside = true, why = "another, covered and tied for a boat to take" };
                break;
            case HomeTrade.FlaxGrower:
                yield return new Want { kind = ThingKind.Basket, at = Round(h, -side * 80f, h.Radius - 0.45f), turn = h.doorTo, inside = true, why = "a basket of hackled flax, soft and pale" };
                yield return new Want { kind = ThingKind.Basket, at = Round(h, -side * 105f, h.Radius - 0.45f), turn = h.doorTo + 25f, inside = true, why = "a basket of flax seed for the next sowing" };
                break;
            case HomeTrade.RopeMaker:
                yield return new Want { kind = ThingKind.Basket, at = Round(h, -side * 80f, h.Radius - 0.45f), turn = h.doorTo, inside = true, why = "a basket of coiled flax cord" };
                yield return new Want { kind = ThingKind.Stool, at = near + h.Front * 1.1f - h.Across * (side * 0.9f), turn = h.doorTo + 160f, inside = true, why = "the stool where cord is rolled on the thigh" };
                break;
            case HomeTrade.Gleaner:
                yield return new Want { kind = ThingKind.FishBasket, at = Round(h, -side * 70f, h.Radius - 0.45f), turn = h.doorTo, inside = true, why = "the reef basket, rinsed and hung to dry" };
                yield return new Want { kind = ThingKind.Mortar, at = near + h.Front * 1.1f - h.Across * (side * 0.8f), turn = h.doorTo, inside = true, why = "the mortar, for shellfish" };
                break;
            case HomeTrade.StallKeeper:
                yield return new Want { kind = ThingKind.Basket, at = near - h.Across * (side * 1.6f) + h.Front * 0.3f, turn = h.doorTo, inside = true, why = "a basket of goods left to be carried on" };
                yield return new Want { kind = ThingKind.Gourd, at = near - h.Across * (side * 1.2f) + h.Front * 0.9f, turn = h.doorTo + 60f, variation = 3, inside = true, why = "a long gourd of oil taken in trade" };
                break;
            case HomeTrade.Elders:
                yield return new Want { kind = ThingKind.CoconutGrater, at = near - h.Across * (side * 1.2f), turn = h.doorTo + 90f * side, inside = true, why = "the grater by the hearth" };
                yield return new Want { kind = ThingKind.Mortar, at = near + h.Front * 1.1f - h.Across * (side * 0.7f), turn = h.doorTo, inside = true, why = "the mortar, for soft food" };
                break;
        }
        if (hh.HasChildren)
        {
            yield return new Want { kind = ThingKind.Doll, at = near - h.Front * 1.2f + h.Across * (side * 0.6f), turn = h.doorTo + 40f, use = YardUse.Dropped, inside = true, why = "a child's doll left on a mat" };
            if (hh.children > 1) yield return new Want { kind = ThingKind.SpinningTop, at = near + h.Front * 0.9f - h.Across * (side * 0.4f), turn = h.doorTo + 15f, use = YardUse.Dropped, inside = true, why = "a top on the floor" };
        }
    }

    static IEnumerable<Want> Outside(HomeVillagePlan plan, HomeHut h)
    {
        var hh = h.household;
        var site = plan.site;
        float side = U(plan, h.index, 21) < 0.5f ? -1f : 1f;
        var door = h.raise == HomeRaise.Stilts ? h.stepFoot : h.Door + h.Front * 0.3f;
        var byDoor = door + h.Across * (side * 1.3f) + h.Front * 0.2f;
        float leeTurn = Mathf.Atan2(-site.toSea.x, -site.toSea.y) * Mathf.Rad2Deg + (U(plan, h.index, 22) - 0.5f) * 90f;
        var lee = h.at + HomeVillageSite.Compass(leeTurn) * (h.Round ? h.Radius + 0.45f : Mathf.Min(h.wide, h.deep) * 0.5f + 0.45f);
        float woodTurn = Mathf.Atan2(site.Lee.x, site.Lee.y) * Mathf.Rad2Deg + (U(plan, h.index, 22) - 0.5f) * 90f;
        var woodAt = h.at + HomeVillageSite.Compass(woodTurn) * (h.Round ? h.Radius + 0.45f : Mathf.Min(h.wide, h.deep) * 0.5f + 0.45f);
        var seaSide = h.at + (site.toSea - h.Across * (side * 0.8f)).normalized * (Mathf.Max(h.wide, h.deep) * 0.5f + 1.4f);
        var toFire = (site.middle - h.at).normalized;
        bool under = h.raise == HomeRaise.Stilts;
        if (U(plan, h.index, 23) < 0.75f) yield return new Want { kind = ThingKind.Gourd, at = door - h.Across * (side * (0.8f + 0.6f * U(plan, h.index, 24))), turn = h.doorTo + 20f, why = "a gourd of water by the door" };
        if (U(plan, h.index, 25) < 0.55f) yield return new Want { kind = ThingKind.Broom, at = door - h.Across * (side * 1.4f) - h.Front * 0.2f, turn = h.doorTo, use = YardUse.Leant, onWall = true, why = "a broom of palm ribs by the door" };
        if (!under) yield return new Want { kind = ThingKind.Woodpile, at = woodAt, turn = woodTurn + 90f, onWall = true, why = "firewood against the wall in the lee of the steady wind" };
        switch (hh.trade)
        {
            case HomeTrade.Grower:
                yield return new Want { kind = ThingKind.CoconutGrater, at = byDoor, turn = h.doorTo + 70f, use = YardUse.PushedBack, why = "the grater in the shade by the door, husks round it" };
                yield return new Want { kind = ThingKind.Mortar, at = byDoor + h.Across * (side * 1.1f), turn = h.doorTo, why = "the mortar, taro pounded in it this morning" };
                yield return new Want { kind = ThingKind.Basket, at = lee + h.Across * 1.6f, turn = h.doorTo + 30f, why = "a basket of husked coconuts" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor - h.Front * 0.3f + h.Across * (side * 0.9f), turn = h.doorTo + 120f, use = YardUse.PushedBack, why = "a stool where someone sat to grate" };
                break;
            case HomeTrade.Weaver:
                yield return new Want { kind = ThingKind.SleepingMat, at = byDoor + h.Front * 1.3f + h.Across * (side * 0.8f), turn = h.doorTo + 75f, variation = 0, why = "a mat half plaited, laid out on the ground" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 0.6f, turn = h.doorTo + 200f, why = "the weaver's stool beside it" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Across * (side * 0.7f), turn = h.doorTo, why = "a basket of split leaves" };
                yield return new Want { kind = ThingKind.Mortar, at = lee - h.Across * 1.4f, turn = h.doorTo, variation = 3, why = "the pounding board for the bark cloth" };
                break;
            case HomeTrade.NetMender:
                yield return new Want { kind = ThingKind.NetFrame, at = byDoor + h.Front * 1.1f, turn = h.doorTo + 90f * side, why = "the net-mending frame in the shade, a net on it" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 0.3f + h.Across * (side * 0.4f), turn = h.doorTo + 90f * side + 180f, why = "his stool facing the frame" };
                yield return new Want { kind = ThingKind.NetHeap, at = byDoor + h.Front * 1.2f + h.Across * (side * 1.6f), turn = h.doorTo, why = "a torn net waiting its turn" };
                yield return new Want { kind = ThingKind.NetFloat, at = byDoor + h.Front * 0.5f + h.Across * (side * 1.6f), turn = h.doorTo + 33f, use = YardUse.Dropped, why = "a float dropped by the heap" };
                yield return new Want { kind = ThingKind.Paddle, at = lee + h.Across * 0.8f, turn = h.doorTo + 90f, use = YardUse.Leant, onWall = true, why = "his old paddle against the wall" };
                break;
            case HomeTrade.Fisher:
                yield return new Want { kind = ThingKind.NetHeap, at = plan.layout.made && h.index == HomeVillageData.FisherFamily ? site.At(-16.6f, 12.4f) : byDoor + h.Front * 0.6f, turn = h.doorTo + 20f, why = "the net heaped by the steps to dry" };
                for (int f = 0; f < 3; f++)
                    yield return new Want { kind = ThingKind.NetFloat, at = byDoor + h.Front * (0.5f + 0.35f * f) + h.Across * (side * (0.9f + 0.25f * f)), turn = h.doorTo + 40f * f, use = YardUse.Dropped, why = "a float fallen off the net" };
                yield return new Want { kind = ThingKind.FishTrap, at = under ? h.World(new Vector2(-side * 1.2f, -0.6f)) : h.World(new Vector2(-side * 1.2f, -h.deep * 0.5f - 0.35f)), turn = h.doorTo + 90f, under = under, onWall = !under, why = under ? "a fish trap kept under the floor" : "a fish trap against the wall" };
                yield return new Want { kind = ThingKind.FishTrap, at = under ? h.World(new Vector2(-side * 2.0f, 0.4f)) : h.World(new Vector2(-side * 0.2f, -h.deep * 0.5f - 0.4f)), turn = h.doorTo + 80f, under = under, onWall = !under, variation = 3, why = "a pot trap beside it" };
                yield return new Want { kind = ThingKind.Paddle, at = under ? h.World(new Vector2(side * 1.5f, -0.4f)) : h.World(new Vector2(side * (h.wide * 0.5f + 0.2f), -0.3f)), turn = h.doorTo, under = under, onWall = !under, use = under ? YardUse.Dropped : YardUse.Leant, why = under ? "paddles laid up under the floor" : "a paddle leant on the wall" };
                yield return new Want { kind = ThingKind.Paddle, at = under ? h.World(new Vector2(side * 1.5f, 0.2f)) : h.World(new Vector2(side * (h.wide * 0.5f + 0.2f), 0.3f)), turn = h.doorTo + 4f, under = under, onWall = !under, use = under ? YardUse.Dropped : YardUse.Leant, why = "and another" };
                yield return new Want { kind = ThingKind.FishRack, at = seaSide, turn = h.doorTo + 90f, why = "the drying rack on the sea side, in the wind" };
                yield return new Want { kind = ThingKind.FishBasket, at = byDoor - h.Front * 0.1f + h.Across * (side * 0.5f), turn = h.doorTo, why = "the day's catch basket" };
                break;
            case HomeTrade.Boatwright:
                yield return new Want { kind = ThingKind.ChoppingBlock, at = byDoor + h.Front * 1.2f + h.Across * (side * 0.5f), turn = h.doorTo, why = "the block where paddles are roughed out, chips round it" };
                yield return new Want { kind = ThingKind.Woodpile, at = byDoor + h.Front * 1.5f + h.Across * (side * 2.2f), turn = h.doorTo + 90f, why = "offcuts and chips from the canoe yard" };
                yield return new Want { kind = ThingKind.Paddle, at = byDoor + h.Front * 1.4f - h.Across * (side * 0.4f), turn = h.doorTo + 65f, use = YardUse.Dropped, why = "a paddle half carved, laid down" };
                yield return new Want { kind = ThingKind.Paddle, at = h.World(new Vector2(-side * 1.6f, 0.2f)), turn = h.doorTo, under = under, use = YardUse.Dropped, why = "paddle blanks drying under the floor" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Across * (side * 0.4f), turn = h.doorTo, why = "a basket of shell scrapers and cord" };
                break;
            case HomeTrade.Salter:
                yield return new Want { kind = ThingKind.Crock, at = byDoor + h.Front * 0.8f, turn = h.doorTo, why = "a crock of strong brine from the pans, settling" };
                yield return new Want { kind = ThingKind.Crock, at = byDoor + h.Front * 1.5f + h.Across * (side * 0.4f), turn = h.doorTo + 40f, why = "another, half boiled down" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Front * 0.9f + h.Across * (side * 0.9f), turn = h.doorTo + 15f, why = "a basket of wet salt draining" };
                yield return new Want { kind = ThingKind.Woodpile, at = byDoor + h.Front * 1.4f + h.Across * (side * 2.2f), turn = h.doorTo + 90f, why = "driftwood to boil the brine" };
                yield return new Want { kind = ThingKind.Mortar, at = byDoor + h.Across * (side * 1.4f), turn = h.doorTo, why = "the mortar the lumps are broken in" };
                break;
            case HomeTrade.FlaxGrower:
                yield return new Want { kind = ThingKind.Mortar, at = byDoor + h.Front * 0.9f, turn = h.doorTo, variation = 3, why = "the board the dry flax is beaten on" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 0.9f + h.Across * (side * 0.8f), turn = h.doorTo + 200f, use = YardUse.PushedBack, why = "a stool where someone sat to beat it" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Across * (side * 0.6f), turn = h.doorTo, why = "a basket of beaten flax" };
                yield return new Want { kind = ThingKind.Crock, at = lee + h.Across * 1.4f, turn = h.doorTo, why = "a crock of water where stalks lie to soften" };
                break;
            case HomeTrade.RopeMaker:
                yield return new Want { kind = ThingKind.NetFrame, at = byDoor + h.Front * 1.1f, turn = h.doorTo + 90f * side, why = "the frame the strands are stretched on" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 0.3f + h.Across * (side * 0.5f), turn = h.doorTo + 90f * side + 180f, why = "the rope-maker's stool, facing it" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Front * 1.2f + h.Across * (side * 1.5f), turn = h.doorTo, why = "a basket of flax waiting to be twisted" };
                break;
            case HomeTrade.Gleaner:
                yield return new Want { kind = ThingKind.FishBasket, at = byDoor, turn = h.doorTo, why = "the day's basket of crabs and shells" };
                yield return new Want { kind = ThingKind.FishTrap, at = byDoor + h.Front * 0.9f + h.Across * (side * 0.6f), turn = h.doorTo + 60f, variation = 3, why = "a crab pot with its bait out" };
                yield return new Want { kind = ThingKind.FishRack, at = seaSide, turn = h.doorTo + 90f, why = "the rack where the mullet dry" };
                yield return new Want { kind = ThingKind.Paddle, at = lee + h.Across * 0.9f, turn = h.doorTo + 90f, use = YardUse.Leant, onWall = true, why = "a paddle against the wall" };
                break;
            case HomeTrade.StallKeeper:
                yield return new Want { kind = ThingKind.Basket, at = byDoor, turn = h.doorTo, why = "a basket of flax to go down to the stall" };
                yield return new Want { kind = ThingKind.Basket, at = byDoor + h.Across * (side * 0.8f), turn = h.doorTo + 30f, why = "a basket of salt to go with it" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 1f, turn = h.doorTo + 170f, why = "a stool with a view of the landing" };
                break;
            case HomeTrade.Elders:
                yield return new Want { kind = ThingKind.SleepingMat, at = byDoor + h.Front * 1.4f, turn = h.doorTo + 80f, variation = 1, why = "an old mat laid out to sit on in the shade" };
                yield return new Want { kind = ThingKind.Stool, at = byDoor + h.Front * 0.4f + h.Across * (side * 0.8f), turn = h.doorTo + 100f, why = "a low stool by the door" };
                yield return new Want { kind = ThingKind.CarvedBowl, at = byDoor + h.Front * 1.4f + h.Across * (side * 1.5f), turn = h.doorTo, why = "a bowl of grated coconut beside the mat" };
                break;
        }
        if (hh.HasChildren)
        {
            var clearing = Vector2.Lerp(door, site.middle, 0.55f) + new Vector2(toFire.y, -toFire.x) * (side * 2.2f);
            yield return new Want { kind = ThingKind.Ball, at = clearing, turn = 0f, use = YardUse.Strayed, why = "a ball left where the game stopped" };
            if (hh.children > 1) yield return new Want { kind = ThingKind.SpinningTop, at = door + h.Front * 1.8f - h.Across * (side * 1.5f), turn = 30f, use = YardUse.Dropped, why = "a top by the door" };
            if (hh.trade == HomeTrade.Fisher) yield return new Want { kind = ThingKind.ToyBoat, at = h.at + site.toSea * (Mathf.Max(h.wide, h.deep) * 0.5f + 3.4f) + h.Across * 1.5f, turn = h.doorTo + 60f, use = YardUse.Strayed, why = "a toy canoe on its way to the water" };
            if (hh.children > 2) yield return new Want { kind = ThingKind.Kite, at = lee + h.Across * (-side * 2f) - site.toSea * 1f, turn = h.doorTo + 15f, use = YardUse.Dropped, why = "a kite of leaves, its line wound on a stick" };
            if (hh.trade == HomeTrade.Grower) yield return new Want { kind = ThingKind.ToyBoat, at = Vector2.Lerp(door, plan.Piece(HomePieceKind.Landing).at, 0.6f) + site.Side * 2.5f, turn = 75f, use = YardUse.Strayed, why = "a toy canoe left on the way to the landing" };
        }
    }

    static IEnumerable<Want> ShedThings(HomeHut shed)
    {
        yield return new Want { kind = ThingKind.Paddle, at = shed.World(new Vector2(shed.wide * 0.5f + 0.25f, -1.5f)), turn = shed.doorTo + 90f, use = YardUse.Leant, onWall = true, why = "paddles against a post of the canoe shed" };
        yield return new Want { kind = ThingKind.Paddle, at = shed.World(new Vector2(shed.wide * 0.5f + 0.25f, -1.2f)), turn = shed.doorTo + 92f, use = YardUse.Leant, onWall = true, why = "its pair" };
        yield return new Want { kind = ThingKind.Basket, at = shed.World(new Vector2(-shed.wide * 0.5f - 0.5f, -2.5f)), turn = shed.doorTo, why = "a basket of coconut cord for lashing" };
    }

    static void Lay(HomeVillagePlan plan, HomeHut h, Want w, int n)
    {
        int variation = w.variation >= 0 ? w.variation : Mathf.Min(ThingKit.Variations(w.kind) - 1, (int)(Seeded.Unit(plan.site.seed, h.index * 97 + n, Salt + 7) * ThingKit.Variations(w.kind)));
        var t = new HomeThing
        {
            kind = w.kind,
            hut = h.index,
            variation = variation,
            inside = w.inside,
            under = w.under,
            onWall = w.onWall,
            use = w.use,
            why = w.why,
            half = Half(w.kind, variation),
        };
        bool leans = Leans(t.kind) && t.use == YardUse.Leant && t.onWall;
        t.lean = Leans(t.kind) && t.use == YardUse.Leant ? 12f + 6f * Seeded.Unit(plan.site.seed, h.index * 97 + n, Salt + 13) : 0f;
        float reach = leans ? LeantReach(w.kind, variation, t.lean) : 0f;
        float jitter = w.held ? 0f : (Seeded.Unit(plan.site.seed, h.index * 97 + n, Salt + 9) - 0.5f) * (w.use is YardUse.Dropped or YardUse.Strayed ? 70f : 14f);
        for (int ring = 0; ring <= (w.held ? 0 : Rings); ring++)
            for (int k = 0; k < (ring == 0 ? 1 : Tries); k++)
            {
                float a = (k + Seeded.Unit(plan.site.seed, h.index * 97 + n, Salt + 11)) * 360f / Tries;
                t.at = w.at + HomeVillageSite.Compass(a) * (ring * Ring);
                t.turn = w.turn + jitter + (ring > 2 ? k * 23f : 0f) + (Spins(t, w) && k % 2 == 1 ? 90f : 0f);
                if (leans) AgainstTheWall(h, t, reach);
                if (!Fits(plan, h, t)) continue;
                t.pushed = ring * Ring;
                t.tipped = t.use is YardUse.Dropped && Leans(t.kind) ? 90f : 0f;
                t.y = t.inside ? h.floor : plan.Ground(t.at) - YardSizes.Sink(t.kind);
                plan.things.Add(t);
                return;
            }
        plan.missed.Add((h.index, w.kind, w.why));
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

    static void AgainstTheWall(HomeHut h, HomeThing t, float reach)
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

    static bool Spins(HomeThing t, Want w) => t.inside && t.kind == ThingKind.SleepingMat && t.variation != 3 && !w.held;

    public static bool Fits(HomeVillagePlan plan, HomeHut own, HomeThing t)
    {
        var corners = t.Corners();
        if (t.inside)
        {
            foreach (var c in corners)
                if (own.Outside(c) > -WallIn) return false;
            if (own.HasHearth && t.Past(own.at) < HearthKeep && !(own.kept && t.kind == ThingKind.SleepingMat)) return false;
            var doorIn = own.Door - own.Front * 0.2f;
            var toward = own.HasHearth ? own.at + own.Front * HearthKeep : own.at;
            foreach (var c in corners)
                if (HomeWay.Segment(c, doorIn, toward) < DoorWay) return false;
            if (HomeWay.Segment(t.at, doorIn, toward) < DoorWay + Mathf.Min(t.half.x, t.half.y)) return false;
        }
        else
        {
            foreach (var h in plan.huts)
            {
                bool underIt = t.under && h == own && h.raise == HomeRaise.Stilts;
                foreach (var c in corners)
                {
                    if (underIt)
                    {
                        if (h.Outside(c) > -0.3f || h.UnderFloor(c, plan.Ground) < UnderLeast) return false;
                        foreach (var post in h.posts)
                            if ((post - c).magnitude < 0.25f) return false;
                        continue;
                    }
                    if (h.Outside(c) < (t.onWall ? 0.05f : 0.15f)) return false;
                }
                if (h.raise == HomeRaise.Stilts && HomeWay.Segment(t.at, h.Door, h.stepFoot) < 0.6f + Mathf.Max(t.half.x, t.half.y)) return false;
                if (h.form != HomeForm.Shed && Keep(h, t.at) < Mathf.Max(t.half.x, t.half.y)) return false;
            }
            if (t.under && !own.posts.Exists(_ => true)) return false;
            if (plan.layout.made && t.kind == ThingKind.Woodpile && t.onWall && own.Round && Vector2.Dot(t.at - own.at, plan.site.Lee) < 0f) return false;
            foreach (var w in plan.ways)
                if (w.Distance(t.at) < w.wide * 0.5f + WayRoom + Mathf.Max(t.half.x, t.half.y)) return false;
            foreach (var p in plan.pieces)
                if (p.keep > 0f && p.Outside(t.at) < p.keep + Mathf.Max(t.half.x, t.half.y)) return false;
            if ((t.at - plan.site.middle).magnitude < HomeVillage.FireRing + 0.5f) return false;
            foreach (var s in plan.shore)
                if (s.Outside(t.at) < 0.3f + Mathf.Max(t.half.x, t.half.y)) return false;
            foreach (var path in plan.site.keptWays)
                for (int i = 1; i < path.Length; i++)
                    if (HomeWay.Segment(t.at, path[i - 1], path[i]) < 1.3f + Mathf.Max(t.half.x, t.half.y)) return false;
            foreach (var c in corners)
                if (plan.Ground(c) < 0.6f) return false;
            float grade = YardPlan.Grade(new YardSite("home-village", plan.Ground, (x, z) => 0f), t.at - t.Along * t.half.x, t.at + t.Along * t.half.x, Mathf.Max(0.05f, t.half.y));
            if (grade > YardPlan.Steepest) return false;
        }
        foreach (var o in plan.things)
            if (o.inside == t.inside && (o.inside ? o.hut == t.hut : true) && (o.Overlaps(t, Apart) || t.Overlaps(o, Apart))) return false;
        return true;
    }

    public static float Keep(HomeHut h, Vector2 p)
    {
        var from = h.raise == HomeRaise.Stilts ? h.stepFoot : h.Door;
        var d = p - from;
        float along = Vector2.Dot(d, h.Front), across = Mathf.Abs(Vector2.Dot(d, h.Across));
        float a = Mathf.Max(-along, along - DoorKeep, 0f), b = Mathf.Max(across - DoorHalf, 0f);
        return Mathf.Sqrt(a * a + b * b);
    }
}
