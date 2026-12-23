using System.Collections.Generic;
using UnityEngine;

// The fishing village on the fjord ground's delta (C145): boat sheds, a slipway and a fish store on the river's east bank at its mouth, net and fish racks on the bank of the fjord, crowded cottages behind the shore lane, walled hay meadows on the delta, and three better houses on terraces up the scree's toe under the east wall, reached by a zig-zag path; every building on a pad whose floor is chosen from the ground, every choice fixed data or a fixed hash of the place.
public static class FjordVillage
{
    public const float EarthworkFrom = 0.5f, WornFrom = 1.5f, FootingHigh = 0.15f, SampleStep = 0.5f, LaneSteepest = 1f / 8f, PathSteepest = 1f / 3f, AlleySteepest = 1f / 6f;

    public enum Rule { OnGround, Level }

    public static FjordPad PadOn(ISettlementGround ground, Vector2 centre, Vector2 size, float turn, Rule rule, float lift = 0f)
    {
        float low = float.MaxValue, high = float.MinValue;
        var along = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
        var across = new Vector2(-along.y, along.x);
        int na = Mathf.Max(1, Mathf.CeilToInt(size.x / SampleStep)), nc = Mathf.Max(1, Mathf.CeilToInt(size.y / SampleStep));
        for (int i = 0; i <= na; i++)
            for (int j = 0; j <= nc; j++)
            {
                var p = centre + along * ((i / (float)na - 0.5f) * size.x) + across * ((j / (float)nc - 0.5f) * size.y);
                float h = ground.Height(p.x, p.y);
                low = Mathf.Min(low, h);
                high = Mathf.Max(high, h);
            }
        float floor = rule == Rule.OnGround ? high + FootingHigh : Mathf.Round((low + high) * 5f) / 10f;
        floor += lift;
        var down = SettlementSums.Downhill(ground, centre.x, centre.y);
        down = down.sqrMagnitude > 1e-6f ? down.normalized : Vector2.zero;
        return new FjordPad(centre, size, turn, floor, Mathf.Max(0f, high - floor), Mathf.Max(0f, floor - low), low, high, down);
    }

    static float Jitter(Vector2 at, int salt, float reach) => reach * SettlementSums.Hash(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    static Vector2 DoorOf(FjordPad pad, float faces)
    {
        var f = new Vector2(Mathf.Cos(faces * Mathf.Deg2Rad), Mathf.Sin(faces * Mathf.Deg2Rad));
        float a = Vector2.Dot(f, pad.Along), c = Vector2.Dot(f, pad.Across);
        return Mathf.Abs(a) * pad.size.y > Mathf.Abs(c) * pad.size.x ? pad.centre + pad.Along * (Mathf.Sign(a) * pad.size.x * 0.5f) : pad.centre + pad.Across * (Mathf.Sign(c) * pad.size.y * 0.5f);
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        return inside;
    }

    static Vector2 V(float x, float z) => new(x, z);

    public static float ToLine(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var a = line[i - 1];
            var d = line[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            best = Mathf.Min(best, Vector2.Distance(p, a + d * t));
        }
        return best;
    }

    public static bool Overlap(FjordPad a, FjordPad b, float gap = 0f)
    {
        foreach (var axis in new[] { a.Along, a.Across, b.Along, b.Across })
        {
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var c in a.Corners)
            {
                float d = Vector2.Dot(c, axis);
                a0 = Mathf.Min(a0, d);
                a1 = Mathf.Max(a1, d);
            }
            foreach (var c in b.Corners)
            {
                float d = Vector2.Dot(c, axis);
                b0 = Mathf.Min(b0, d);
                b1 = Mathf.Max(b1, d);
            }
            if (a1 + gap <= b0 || b1 + gap <= a0) return false;
        }
        return true;
    }

    public static bool Crosses(FjordLane lane, FjordPad pad, float skip)
    {
        float run = 0f;
        for (int i = 1; i < lane.line.Length; i++)
        {
            var a = lane.line[i - 1];
            var b = lane.line[i];
            float len = Vector2.Distance(a, b);
            for (float t = 0f; t <= len; t += 0.25f, run += 0.25f)
                if (run >= skip && pad.Holds(Vector2.Lerp(a, b, len > 0f ? t / len : 0f), -0.05f)) return true;
        }
        return false;
    }

    public static float DoorReach(FjordVillagePlan plan, Vector2 door)
    {
        float best = float.MaxValue;
        foreach (var l in plan.lanes) best = Mathf.Min(best, Mathf.Max(0f, ToLine(l.line, door) - l.width * 0.5f));
        foreach (var y in plan.yards)
        {
            if (Inside(y.edge, door)) return 0f;
            for (int i = 0; i < y.edge.Length; i++) best = Mathf.Min(best, ToLine(new[] { y.edge[i], y.edge[(i + 1) % y.edge.Length] }, door));
        }
        return best;
    }

    static FjordBound[] All(int n, FjordBound b)
    {
        var a = new FjordBound[n];
        for (int i = 0; i < n; i++) a[i] = b;
        return a;
    }

    public static FjordVillagePlan Make(ISettlementGround ground)
    {
        var plan = new FjordVillagePlan(ground);
        Lanes(plan);
        Shore(plan);
        Cottages(plan);
        Meadows(plan);
        Houses(plan);
        WornPaths(plan);
        Clutter(plan);
        return plan;
    }

    static void Add(FjordVillagePlan plan, string name, FjordUse use, Vector2 at, float wide, float deep, float turn, Rule rule, float eaves, FjordRoof roof, float pitch, int floors, int age, FjordState state, float faces, float lift = 0f)
    {
        turn += Jitter(at, 701, 2.5f);
        var pad = PadOn(plan.ground, at, new Vector2(wide, deep), turn, rule, lift);
        plan.buildings.Add(new FjordBuilding(name, use, pad, eaves, roof, pitch, floors, age, state, DoorOf(pad, faces)));
    }

    static void Lanes(FjordVillagePlan plan)
    {
        plan.lanes.Add(new FjordLane("the shore lane", FjordWay.Lane, FjordSurface.TroddenEarth, 3.2f,
            V(455f, 701f), V(450f, 684f), V(445f, 662f), V(441f, 640f), V(439.5f, 606f), V(440f, 582f), V(443.5f, 566f), V(451f, 557.5f), V(466f, 555f), V(482f, 555.5f), V(498f, 558f)));
        plan.lanes.Add(new FjordLane("the cottage alley", FjordWay.Alley, FjordSurface.TroddenEarth, 1.6f,
            V(463.5f, 556f), V(463.5f, 568f), V(465f, 581f), V(464.5f, 594f), V(467f, 603f)));
        plan.lanes.Add(new FjordLane("the back way", FjordWay.Alley, FjordSurface.TroddenEarth, 1.4f,
            V(444f, 597f), V(466f, 600f), V(484f, 601f)));
        plan.lanes.Add(new FjordLane("the meadow track", FjordWay.Track, FjordSurface.Grass, 2.2f,
            V(441f, 640f), V(470f, 636.5f), V(488f, 635f)));
        plan.lanes.Add(new FjordLane("the head track", FjordWay.Track, FjordSurface.Grass, 2.4f,
            V(456f, 700f), V(472f, 699f), V(495f, 699.5f), V(503f, 698f)));
        plan.lanes.Add(new FjordLane("the zig-zag path", FjordWay.Path, FjordSurface.TroddenEarth, 1.3f,
            V(503f, 698f), V(504.5f, 689.5f), V(510f, 686f), V(518.5f, 691f), V(513f, 685.5f), V(525f, 690.5f), V(521f, 684f)));
        plan.lanes.Add(new FjordLane("the south house path", FjordWay.Path, FjordSurface.TroddenEarth, 1.2f,
            V(510f, 686f), V(511.5f, 681f), V(510.5f, 672f), V(509.5f, 666f)));
    }

    static void Shore(FjordVillagePlan plan)
    {
        Add(plan, "the north boat shed", FjordUse.BoatShed, V(428.5f, 604.5f), 9f, 5.5f, 14f, Rule.Level, 2.2f, FjordRoof.Turf, 30f, 1, 90, FjordState.Sagging, 194f);
        Add(plan, "the long boat shed", FjordUse.BoatShed, V(430.5f, 591f), 12.5f, 6.5f, 5f, Rule.Level, 2.7f, FjordRoof.Turf, 28f, 1, 60, FjordState.Worn, 185f);
        Add(plan, "the slip shed", FjordUse.BoatShed, V(431f, 568.5f), 10f, 6f, -8f, Rule.Level, 2.4f, FjordRoof.Slate, 32f, 1, 25, FjordState.Mended, 172f);
        Add(plan, "the fish store", FjordUse.FishStore, V(432f, 553.5f), 8f, 7f, 0f, Rule.OnGround, 4.6f, FjordRoof.Slate, 35f, 2, 70, FjordState.Worn, 0f, 0.2f);
        Add(plan, "the bank shed", FjordUse.BoatShed, V(478f, 546f), 9f, 5f, 90f, Rule.OnGround, 2.2f, FjordRoof.Turf, 30f, 1, 110, FjordState.Sagging, 270f);
        Add(plan, "the smokehouse", FjordUse.Smokehouse, V(446.5f, 589f), 4f, 4f, 0f, Rule.OnGround, 2.0f, FjordRoof.Turf, 35f, 1, 45, FjordState.Worn, 180f);
        plan.works.Add(new FjordWork("the slipway", FjordWorkKind.Slipway, V(437.5f, 579.5f), V(407f, 579f), 4f, 0f));
        plan.works.Add(new FjordWork("the shed landing", FjordWorkKind.Landing, V(422f, 586f), V(420f, 610f), 4f, 0f));
        plan.works.Add(new FjordWork("the boat stand", FjordWorkKind.BoatStand, V(452f, 545f), V(466f, 544.5f), 4f, 0f));
        plan.works.Add(new FjordWork("the west net rack", FjordWorkKind.NetRack, V(441f, 549.5f), V(450f, 550.5f), 0.4f, 2.2f));
        plan.works.Add(new FjordWork("the east net rack", FjordWorkKind.NetRack, V(485f, 549f), V(494f, 551f), 0.4f, 2.2f));
        plan.works.Add(new FjordWork("the first fish rack", FjordWorkKind.FishRack, V(449f, 537.5f), V(457.5f, 536.5f), 1.4f, 2.6f));
        plan.works.Add(new FjordWork("the second fish rack", FjordWorkKind.FishRack, V(461f, 535.5f), V(470f, 533.5f), 1.4f, 2.4f));
        plan.works.Add(new FjordWork("the third fish rack", FjordWorkKind.FishRack, V(453f, 531f), V(460f, 530.5f), 1.4f, 2.6f));
        plan.works.Add(new FjordWork("the fourth fish rack", FjordWorkKind.FishRack, V(466f, 529f), V(476f, 530.5f), 1.4f, 2.8f));
        plan.works.Add(new FjordWork("the fifth fish rack", FjordWorkKind.FishRack, V(483f, 534f), V(489.5f, 535.5f), 1.4f, 2.2f));
        plan.works.Add(new FjordWork("the gut heap", FjordWorkKind.Midden, V(490f, 541f), V(493f, 540f), 3f, 0.6f));
        plan.yards.Add(new FjordYard("the shed yard", FjordSurface.Shingle, V(421f, 562f), V(438f, 562f), V(438f, 611f), V(421f, 611f)));
        plan.yards.Add(new FjordYard("the bank shed's hard", FjordSurface.Shingle, V(473f, 535f), V(483f, 535f), V(483f, 541.8f), V(473f, 541.8f)));
        plan.yards.Add(new FjordYard("the store yard", FjordSurface.Shingle, V(435.5f, 549f), V(446f, 548f), V(448f, 553f), V(437f, 558f)));
    }

    static void Cottage(FjordVillagePlan plan, int n, Vector2 at, float wide, float deep, float turn, float faces, int age, FjordState state, float back, FjordBound bound)
    {
        string name = $"cottage {n}";
        Add(plan, name, FjordUse.Cottage, at, wide, deep, turn, Rule.OnGround, 2.1f + Jitter(at, 703, 0.2f), FjordRoof.Turf, 28f + Jitter(at, 704, 4f), 1, age, state, faces);
        var pad = plan.buildings[plan.buildings.Count - 1].pad;
        var f = new Vector2(Mathf.Cos(faces * Mathf.Deg2Rad), Mathf.Sin(faces * Mathf.Deg2Rad));
        var c = pad.Corners;
        var edge = new Vector2[4];
        for (int i = 0; i < 4; i++)
        {
            var d = c[i] - pad.centre;
            var side = d - f * Vector2.Dot(d, f);
            edge[i] = c[i] + side.normalized * 0.6f + (Vector2.Dot(d, f) > 0f ? f * 0.4f : -f * back);
        }
        var bounds = new[] { bound, bound, bound, bound };
        plan.plots.Add(new FjordPlot($"{name}'s yard", name, FjordUse.Cottage, Hull(edge), bounds));
    }

    static Vector2[] Hull(Vector2[] four)
    {
        var mid = (four[0] + four[1] + four[2] + four[3]) * 0.25f;
        var list = new List<Vector2>(four);
        list.Sort((a, b) => Mathf.Atan2(a.y - mid.y, a.x - mid.x).CompareTo(Mathf.Atan2(b.y - mid.y, b.x - mid.x)));
        return list.ToArray();
    }

    static void Cottages(FjordVillagePlan plan)
    {
        Cottage(plan, 1, V(452f, 563.8f), 6f, 4.5f, 13f, 270f, 120, FjordState.Sagging, 1.5f, FjordBound.None);
        Cottage(plan, 2, V(459.5f, 561.2f), 5.5f, 4.5f, 2f, 270f, 80, FjordState.Worn, 2f, FjordBound.WattleFence);
        Cottage(plan, 3, V(467.2f, 565f), 7.5f, 4.8f, 84f, 270f, 140, FjordState.Mended, 2f, FjordBound.None);
        Cottage(plan, 4, V(474.6f, 562.6f), 6f, 4.5f, -8f, 270f, 60, FjordState.Worn, 2.5f, FjordBound.WattleFence);
        Cottage(plan, 5, V(482f, 564.6f), 7f, 5f, 97f, 270f, 150, FjordState.Sagging, 1.5f, FjordBound.None);
        Cottage(plan, 6, V(489.6f, 561.5f), 6f, 4.5f, 9f, 270f, 45, FjordState.Sound, 2f, FjordBound.PalingFence);
        Cottage(plan, 7, V(496.6f, 564.6f), 5f, 4.5f, -12f, 270f, 95, FjordState.Worn, 1.5f, FjordBound.None);
        Cottage(plan, 8, V(452f, 574f), 6f, 4.5f, 90f, 0f, 130, FjordState.Sagging, 1.5f, FjordBound.None);
        Cottage(plan, 9, V(458.5f, 577f), 4.5f, 4f, 5f, 0f, 70, FjordState.Worn, 2f, FjordBound.WattleFence);
        Cottage(plan, 10, V(470f, 573f), 6f, 4.5f, -6f, 90f, 100, FjordState.Mended, 1.5f, FjordBound.None);
        Cottage(plan, 11, V(478f, 576f), 6f, 4.5f, 88f, 0f, 160, FjordState.Sagging, 1.5f, FjordBound.None);
        Cottage(plan, 12, V(487.5f, 572.5f), 7f, 4.8f, 3f, 90f, 55, FjordState.Worn, 2f, FjordBound.WattleFence);
        Cottage(plan, 13, V(495f, 580f), 6f, 4.5f, 95f, 180f, 85, FjordState.Worn, 1.5f, FjordBound.None);
        Cottage(plan, 14, V(456f, 588f), 6f, 4.5f, 10f, 0f, 40, FjordState.Sound, 2.5f, FjordBound.WattleFence);
        Cottage(plan, 15, V(472f, 587f), 5f, 4f, -4f, 270f, 120, FjordState.Worn, 2f, FjordBound.None);
        Add(plan, "cottage 2's lean-to", FjordUse.Store, V(459.5f, 564.7f), 4f, 1.8f, 2f, Rule.OnGround, 1.6f, FjordRoof.Lean, 20f, 1, 30, FjordState.Worn, 90f);
        Add(plan, "cottage 6's lean-to", FjordUse.Store, V(489.1f, 564.9f), 4.5f, 1.8f, 9f, Rule.OnGround, 1.6f, FjordRoof.Lean, 18f, 1, 15, FjordState.Sound, 90f);
        Add(plan, "cottage 10's lean-to", FjordUse.Store, V(474.1f, 573.2f), 1.8f, 4f, -6f, Rule.OnGround, 1.5f, FjordRoof.Lean, 20f, 1, 50, FjordState.Sagging, 270f);
        Add(plan, "cottage 14's lean-to", FjordUse.Store, V(451.6f, 587.3f), 1.8f, 4f, 10f, Rule.OnGround, 1.5f, FjordRoof.Lean, 20f, 1, 20, FjordState.Worn, 90f);
        Add(plan, "cottage 8's privy", FjordUse.Privy, V(447.5f, 579.5f), 1.2f, 1.2f, 5f, Rule.OnGround, 1.9f, FjordRoof.Lean, 15f, 1, 40, FjordState.Worn, 180f);
        Add(plan, "cottage 13's privy", FjordUse.Privy, V(499.5f, 571f), 1.2f, 1.2f, -10f, Rule.OnGround, 1.9f, FjordRoof.Lean, 15f, 1, 25, FjordState.Sagging, 180f);
        Add(plan, "the byre privy", FjordUse.Privy, V(479.8f, 595.8f), 1.2f, 1.2f, 8f, Rule.OnGround, 1.9f, FjordRoof.Lean, 15f, 1, 60, FjordState.Worn, 0f);
        Add(plan, "the alley privy", FjordUse.Privy, V(467.4f, 591.8f), 1.2f, 1.2f, 0f, Rule.OnGround, 1.9f, FjordRoof.Lean, 15f, 1, 35, FjordState.Worn, 180f);
        Add(plan, "the cow byre", FjordUse.Byre, V(486f, 591f), 8f, 5f, 3f, Rule.OnGround, 2.0f, FjordRoof.Turf, 30f, 1, 130, FjordState.Worn, 180f);
        plan.yards.Add(new FjordYard("the cottagers' yard", FjordSurface.TroddenEarth, V(466f, 577f), V(475f, 577f), V(475.5f, 580f), V(482f, 580f), V(482.5f, 577.5f), V(491f, 577f), V(491.5f, 584f), V(466f, 584.5f)));
    }

    static void Meadow(FjordVillagePlan plan, string name, string owner, params Vector2[] edge)
    {
        plan.plots.Add(new FjordPlot(name, owner, FjordUse.HayBarn, edge, All(edge.Length, FjordBound.DryStoneWall)));
    }

    static void Meadows(FjordVillagePlan plan)
    {
        Meadow(plan, "the byre field", "the cottagers", V(443f, 604f), V(462f, 603.5f), V(464.5f, 613f), V(461f, 623.5f), V(443f, 625f));
        Meadow(plan, "the long field", "the lower house", V(462f, 603.5f), V(483.5f, 604f), V(487.5f, 632.5f), V(470f, 634.5f), V(461f, 623.5f), V(464.5f, 613f));
        Meadow(plan, "the corner field", "the cottagers", V(443f, 625f), V(461f, 623.5f), V(470f, 634.5f), V(455f, 636f), V(442.5f, 637.5f));
        Meadow(plan, "the middle meadow", "the upper house", V(443.5f, 643f), V(463f, 640.5f), V(467.5f, 652f), V(461.5f, 665.5f), V(446f, 667.5f));
        Meadow(plan, "the foot meadow", "the upper house", V(463f, 640.5f), V(489f, 637.5f), V(493.5f, 660f), V(479f, 663.5f), V(461.5f, 665.5f), V(467.5f, 652f));
        Meadow(plan, "the north meadow", "the south house", V(446.5f, 671.5f), V(478f, 667.5f), V(495f, 665.5f), V(503f, 686f), V(489f, 689f), V(472f, 688f), V(452f, 686f));
        Meadow(plan, "the head field", "the lower house", V(452f, 686f), V(472f, 688f), V(489f, 689f), V(498f, 696f), V(470f, 696.5f), V(456f, 697f));
        Meadow(plan, "the bank meadow", "the cottagers", V(425f, 614f), V(437f, 613f), V(437.5f, 652f), V(429f, 658f), V(425f, 640f));
        Add(plan, "the south hay barn", FjordUse.HayBarn, V(479f, 612f), 7f, 5f, 82f, Rule.OnGround, 3.0f, FjordRoof.Turf, 32f, 1, 100, FjordState.Worn, 270f);
        Add(plan, "the middle hay barn", FjordUse.HayBarn, V(485f, 653f), 7f, 5f, 84f, Rule.OnGround, 3.0f, FjordRoof.Turf, 32f, 1, 140, FjordState.Sagging, 270f);
        Add(plan, "the north hay barn", FjordUse.HayBarn, V(494f, 679f), 6f, 5f, 76f, Rule.OnGround, 3.0f, FjordRoof.Turf, 32f, 1, 60, FjordState.Sound, 90f);
        plan.works.Add(new FjordWork("the long field's hay rack", FjordWorkKind.HayRack, V(468f, 609f), V(470f, 627f), 0.5f, 1.7f));
        plan.works.Add(new FjordWork("the middle meadow's hay rack", FjordWorkKind.HayRack, V(449f, 655f), V(462f, 651f), 0.5f, 1.6f));
        plan.works.Add(new FjordWork("the north meadow's hay rack", FjordWorkKind.HayRack, V(462f, 678f), V(484f, 674f), 0.5f, 1.8f));
        plan.works.Add(new FjordWork("the bank meadow's hay rack", FjordWorkKind.HayRack, V(430f, 622f), V(431f, 638f), 0.5f, 1.5f));
    }

    public static void House(FjordVillagePlan plan, string name, Vector2 at, float wide, float deep, float turn, float eaves, FjordRoof roof, float pitch, int floors, int age, FjordState state, float faces, Vector2 store, Vector2 garden, FjordRoof storeRoof)
    {
        Add(plan, name, FjordUse.House, at, wide, deep, turn, Rule.Level, eaves, roof, pitch, floors, age, state, faces);
        var built = plan.buildings[plan.buildings.Count - 1];
        var house = built.pad;
        var outward = (built.door - house.centre).normalized;
        var yard = PadOn(plan.ground, built.door + outward * 2.1f, new Vector2(3.5f, 5f), Mathf.Atan2(outward.y, outward.x) * Mathf.Rad2Deg, Rule.Level);
        yard = new FjordPad(yard.centre, yard.size, yard.turn, house.floor, Mathf.Max(0f, yard.high - house.floor), Mathf.Max(0f, house.floor - yard.low), yard.low, yard.high, yard.downhill);
        plan.terraces.Add(yard);
        plan.yards.Add(new FjordYard($"{name}'s yard", FjordSurface.TroddenEarth, yard.Corners));
        Add(plan, $"{name}'s store", FjordUse.Store, store, 4f, 3.5f, turn, Rule.Level, 2.4f, storeRoof, 35f, 1, age, state, faces);
        var shed = plan.buildings[plan.buildings.Count - 1].pad;
        var beds = PadOn(plan.ground, garden, new Vector2(8f, 4f), turn, Rule.Level);
        plan.terraces.Add(beds);
        var corners = new List<Vector2>();
        foreach (var pad in new[] { house, shed, beds, yard })
            foreach (var c in new FjordPad(pad.centre, pad.size + new Vector2(3f, 3f), pad.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero).Corners) corners.Add(c);
        var edge = ConvexHull(corners);
        var bounds = new FjordBound[edge.Length];
        var down = house.downhill;
        for (int i = 0; i < edge.Length; i++)
        {
            var d = edge[(i + 1) % edge.Length] - edge[i];
            var normal = new Vector2(d.y, -d.x).normalized;
            float facing = Vector2.Dot(normal, down);
            bounds[i] = facing > 0.5f ? FjordBound.RetainingWall : facing < -0.5f ? FjordBound.DryStoneWall : FjordBound.Hedge;
        }
        plan.plots.Add(new FjordPlot($"{name}'s ground", name, FjordUse.House, edge, bounds));
    }

    public static Vector2[] ConvexHull(List<Vector2> points)
    {
        var p = new List<Vector2>(points);
        p.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        var hull = new List<Vector2>();
        for (int pass = 0; pass < 2; pass++)
        {
            int start = hull.Count;
            foreach (var q in p)
            {
                while (hull.Count >= start + 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], q) <= 0f) hull.RemoveAt(hull.Count - 1);
                hull.Add(q);
            }
            hull.RemoveAt(hull.Count - 1);
            p.Reverse();
        }
        return hull.ToArray();
    }

    static float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);

    static void Houses(FjordVillagePlan plan)
    {
        House(plan, "the lower house", V(512.5f, 694.5f), 10.5f, 6.5f, 60f, 4.6f, FjordRoof.Slate, 36f, 2, 40, FjordState.Sound, 240f, V(507.5f, 702f), V(521f, 697f), FjordRoof.Slate);
        House(plan, "the upper house", V(516f, 677f), 9f, 7f, 60f, 5.2f, FjordRoof.Slate, 42f, 2, 75, FjordState.Sound, 60f, V(519.5f, 670.5f), V(523.5f, 677f), FjordRoof.Slate);
        House(plan, "the south house", V(507f, 661f), 8f, 6f, 55f, 3.4f, FjordRoof.Turf, 32f, 1, 120, FjordState.Mended, 55f, V(501.5f, 654f), V(512.5f, 657.5f), FjordRoof.Turf);
    }

    public static Vector2 NearestOn(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        var at = line[0];
        for (int i = 1; i < line.Length; i++)
        {
            var a = line[i - 1];
            var d = line[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            var q = a + d * t;
            float k = Vector2.Distance(p, q);
            if (k < best)
            {
                best = k;
                at = q;
            }
        }
        return at;
    }

    static void WornPaths(FjordVillagePlan plan)
    {
        int ways = plan.lanes.Count;
        foreach (var b in plan.buildings)
        {
            if (b.use == FjordUse.BoatShed || b.use == FjordUse.Store || DoorReach(plan, b.door) <= WornFrom) continue;
            var step = b.door + (b.door - b.pad.centre).normalized * 0.6f;
            FjordLane best = default;
            float far = float.MaxValue;
            for (int i = 0; i < ways; i++)
            {
                float d = ToLine(plan.lanes[i].line, step);
                if (d < far)
                {
                    far = d;
                    best = plan.lanes[i];
                }
            }
            var end = NearestOn(best.line, step);
            foreach (var y in plan.yards)
            {
                var ring = new Vector2[y.edge.Length + 1];
                for (int i = 0; i < y.edge.Length; i++) ring[i] = y.edge[i];
                ring[y.edge.Length] = y.edge[0];
                float d = ToLine(ring, step);
                if (d < far)
                {
                    far = d;
                    end = NearestOn(ring, step);
                }
            }
            plan.lanes.Add(new FjordLane($"{b.name}'s worn path", FjordWay.Path, FjordSurface.TroddenEarth, 0.9f, b.door, step, end));
        }
    }

    public static void Put(FjordVillagePlan plan, FjordClutterKind kind, float x, float z, string by)
    {
        var at = V(x, z);
        plan.clutter.Add(new FjordClutter(kind, at, 180f * SettlementSums.Hash(Mathf.RoundToInt(x * 4f), Mathf.RoundToInt(z * 4f), 707), by));
    }

    static readonly FjordClutterKind[] CottageThings = { FjordClutterKind.Woodpile, FjordClutterKind.WaterButt, FjordClutterKind.CreelStack, FjordClutterKind.NetHeap, FjordClutterKind.ChoppingBlock, FjordClutterKind.Barrel, FjordClutterKind.Bucket, FjordClutterKind.WashingLine, FjordClutterKind.OarStack, FjordClutterKind.StonePile, FjordClutterKind.Ladder, FjordClutterKind.Bench };

    static readonly FjordClutterKind[] HouseThings = { FjordClutterKind.Woodpile, FjordClutterKind.Bench, FjordClutterKind.WaterButt, FjordClutterKind.Cart, FjordClutterKind.WashingLine, FjordClutterKind.Barrel, FjordClutterKind.Ladder, FjordClutterKind.ChoppingBlock };

    public static bool Free(FjordVillagePlan plan, Vector2 p, float reach)
    {
        foreach (var b in plan.buildings)
            if (b.pad.Holds(p, reach)) return false;
        foreach (var l in plan.lanes)
            if (l.way != FjordWay.Path && ToLine(l.line, p) < l.width * 0.5f + reach) return false;
        foreach (var c in plan.clutter)
            if (Vector2.Distance(c.at, p) < 1.2f) return false;
        return true;
    }

    public static void Household(FjordVillagePlan plan, FjordBuilding b)
    {
        var things = b.use == FjordUse.House ? HouseThings : CottageThings;
        int key = Mathf.RoundToInt(b.pad.centre.x * 7f + b.pad.centre.y * 13f);
        int wanted = 2 + Mathf.RoundToInt(1.5f + 1.5f * SettlementSums.Hash(key, 0, 721));
        var outward = (b.door - b.pad.centre).normalized;
        var side = new Vector2(-outward.y, outward.x);
        float halfAlong = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, side)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, side));
        float halfOut = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, outward)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, outward));
        var spots = new[]
        {
            b.pad.centre + side * (halfAlong + 0.9f),
            b.pad.centre - side * (halfAlong + 0.9f),
            b.door + side * 1.6f + outward * 0.7f,
            b.door - side * 1.6f + outward * 0.7f,
            b.pad.centre - outward * (halfOut + 1.0f),
            b.pad.centre - outward * (halfOut + 1.0f) + side * (halfAlong * 0.6f),
            b.pad.centre + side * (halfAlong + 0.9f) - outward * (halfOut * 0.7f),
            b.pad.centre - side * (halfAlong + 0.9f) + outward * (halfOut * 0.7f),
        };
        int placed = 0;
        for (int k = 0; k < things.Length * 2 && placed < wanted; k++)
        {
            var kind = things[Mathf.Abs(Mathf.RoundToInt(997f * (SettlementSums.Hash(key, k, 722) + 1f))) % things.Length];
            var at = spots[Mathf.Abs(Mathf.RoundToInt(997f * (SettlementSums.Hash(key, k, 723) + 1f))) % spots.Length];
            bool had = false;
            foreach (var c in plan.clutter)
                if (c.by == b.name && c.kind == kind) had = true;
            if (had || !Free(plan, at, 0.4f)) continue;
            Put(plan, kind, at.x, at.y, b.name);
            placed++;
        }
    }

    static void Clutter(FjordVillagePlan plan)
    {
        foreach (var b in plan.buildings)
            if (b.use == FjordUse.Cottage || b.use == FjordUse.House) Household(plan, b);
        Put(plan, FjordClutterKind.UpturnedBoat, 440f, 544f, "the shore");
        Put(plan, FjordClutterKind.UpturnedBoat, 455f, 545.5f, "the boat stand");
        Put(plan, FjordClutterKind.UpturnedBoat, 462f, 544f, "the boat stand");
        Put(plan, FjordClutterKind.UpturnedBoat, 427f, 615f, "the bank");
        Put(plan, FjordClutterKind.UpturnedBoat, 424.5f, 577f, "the slipway");
        Put(plan, FjordClutterKind.UpturnedBoat, 423.5f, 584f, "the shed landing");
        Put(plan, FjordClutterKind.UpturnedBoat, 445f, 543.5f, "the shore");
        Put(plan, FjordClutterKind.NetHeap, 436f, 618f, "the bank meadow's wall");
        Put(plan, FjordClutterKind.NetHeap, 461.5f, 604f, "the byre field's wall");
        Put(plan, FjordClutterKind.CreelStack, 470.5f, 547.5f, "the boat stand");
        Put(plan, FjordClutterKind.CreelStack, 471.5f, 549f, "the boat stand");
        Put(plan, FjordClutterKind.Barrel, 480f, 551.5f, "the bank shed");
        Put(plan, FjordClutterKind.Trestle, 466.5f, 541.5f, "the boat stand");
        Put(plan, FjordClutterKind.OarStack, 474f, 542.5f, "the bank shed's hard");
        Put(plan, FjordClutterKind.CreelStack, 438f, 586f, "the long boat shed");
        Put(plan, FjordClutterKind.CreelStack, 437.5f, 597f, "the north boat shed");
        Put(plan, FjordClutterKind.CreelStack, 483f, 551.5f, "the bank shed");
        Put(plan, FjordClutterKind.NetHeap, 445f, 548f, "the west net rack");
        Put(plan, FjordClutterKind.NetHeap, 491f, 548.5f, "the east net rack");
        Put(plan, FjordClutterKind.OarStack, 437.5f, 574.5f, "the slip shed");
        Put(plan, FjordClutterKind.Trestle, 433f, 579.5f, "the slipway");
        Put(plan, FjordClutterKind.Trestle, 436f, 580f, "the slipway");
        Put(plan, FjordClutterKind.Anchor, 426f, 597f, "the shed landing");
        Put(plan, FjordClutterKind.Barrel, 437f, 551f, "the fish store");
        Put(plan, FjordClutterKind.Barrel, 437.5f, 552.5f, "the fish store");
        Put(plan, FjordClutterKind.Barrel, 438.5f, 551.5f, "the fish store");
        Put(plan, FjordClutterKind.Bucket, 486f, 543f, "the gut heap");
        Put(plan, FjordClutterKind.Cart, 486f, 596.5f, "the cow byre");
        Put(plan, FjordClutterKind.WashingLine, 463f, 577.5f, "the cottagers' yard");
        Put(plan, FjordClutterKind.WashingLine, 476f, 582.5f, "the cottagers' yard");
        Put(plan, FjordClutterKind.Bench, 470f, 558.5f, "the shore lane");
        Put(plan, FjordClutterKind.StonePile, 486f, 628f, "the south meadow");
        Put(plan, FjordClutterKind.StonePile, 492f, 657f, "the middle meadow");
        Put(plan, FjordClutterKind.Ladder, 449.3f, 592f, "the smokehouse");
    }

    public const string Key = "fjord-village";

    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(Make(ground));

    public static SettlementPlan Settlement(FjordVillagePlan plan, string key = Key)
    {
        var v = new SettlementPlan(key);
        foreach (var pad in plan.Pads) v.pads.Add(new EarthPad(pad.centre, pad.size.x, pad.size.y, -pad.turn, pad.floor, 0.6f));
        int n = 0;
        foreach (var b in plan.buildings)
        {
            n++;
            if (b.use == FjordUse.Garden) continue;
            var pad = b.pad;
            var toDoor = b.door - pad.centre;
            bool endOn = Mathf.Abs(Vector2.Dot(toDoor, pad.Along)) * pad.size.y > Mathf.Abs(Vector2.Dot(toDoor, pad.Across)) * pad.size.x;
            var front = endOn ? pad.Along * Mathf.Sign(Vector2.Dot(toDoor, pad.Along)) : pad.Across * Mathf.Sign(Vector2.Dot(toDoor, pad.Across));
            float wide = endOn ? pad.size.y : pad.size.x, deep = endOn ? pad.size.x : pad.size.y;
            float rise = Mathf.Min(wide, deep) * 0.5f * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
            var household = new SettlementHousehold(b.use.ToString(), b.name, b.use is FjordUse.Cottage or FjordUse.House, CottageTrade.Fisher, b.use == FjordUse.House ? Standing.Middle : Standing.Low);
            v.buildings.Add(new SettlementBuilding(pad.centre, front, wide, deep, pad.floor, b.eaves, rise, WallOf(b.use), RoofOf(b.roof), b.roof == FjordRoof.Lean, Lived(b.use), 7001 + n * 31, household, Walling(b.use, 7001 + n * 31)));
        }
        foreach (var plot in plan.plots)
            for (int i = 0; i < plot.edge.Length && i < plot.bounds.Length; i++)
            {
                var kind = plot.bounds[i];
                if (kind == FjordBound.None || kind == FjordBound.RetainingWall) continue;
                var line = new[] { plot.edge[i], plot.edge[(i + 1) % plot.edge.Length] };
                v.bounds.Add((line, kind switch { FjordBound.DryStoneWall => VillageBound.DryStone, FjordBound.PalingFence => VillageBound.Paling, _ => VillageBound.Wattle }));
            }
        foreach (var lane in plan.lanes) v.ways.Add((lane.line, lane.width * 0.5f));
        foreach (var w in plan.works)
        {
            var along = w.to - w.from;
            if (w.kind is FjordWorkKind.NetRack or FjordWorkKind.FishRack or FjordWorkKind.HayRack) v.racks.Add((w.from, w.to));
            else if (w.kind == FjordWorkKind.BoatStand) v.boats.Add(((w.from + w.to) * 0.5f, FishingQuarter.Bearing(along), false));
            else if (w.kind is FjordWorkKind.Slipway or FjordWorkKind.Landing) v.ways.Add((new[] { w.from, w.to }, w.width * 0.5f));
            else v.things.Add((QuarterThing.Crate, (w.from + w.to) * 0.5f, FishingQuarter.Bearing(along)));
        }
        foreach (var c in plan.clutter)
        {
            if (c.kind == FjordClutterKind.UpturnedBoat) v.boats.Add((c.at, c.turn, true));
            else v.things.Add((QuarterPieces.ThingNamed(c.kind.ToString()), c.at, c.turn));
        }
        return v.JoinEaves().Gated();
    }

    static string WallOf(FjordUse use) => use switch
    {
        FjordUse.BoatShed or FjordUse.HayBarn or FjordUse.Store or FjordUse.Privy => CityLooks.WornPlank,
        _ => CityLooks.Rubble,
    };

    static string RoofOf(FjordRoof roof) => roof switch
    {
        FjordRoof.Turf => CityLooks.Turf,
        FjordRoof.Slate => CityLooks.Slate,
        FjordRoof.Lean => CityLooks.WornPlank,
        _ => CityLooks.Thatch,
    };

    static VillageWalling? Walling(FjordUse use, int seed) => use switch
    {
        FjordUse.House => VillageWalling.Limewash,
        FjordUse.Cottage => SettlementSums.Hash(seed, 1, 951) > 0.35f ? VillageWalling.Rubble : VillageWalling.Limewash,
        _ => null,
    };

    static bool Lived(FjordUse use) => use is FjordUse.Cottage or FjordUse.House or FjordUse.Smokehouse;
}
