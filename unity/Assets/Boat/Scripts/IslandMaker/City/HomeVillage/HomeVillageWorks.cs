using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the home village's houses, as recipes in the village's own frame (x across, z to the sea from the fire, y the height over the sea): the dock with its bell and lamps and the boats at it; the gate at its foot, the village's first canoe across two carved posts; the sail walk, worn-out sails strung over the way up on leaning poles; the board, the stall and the racks; the fire and its seats, the gong, the posts and the torch rack; Net Lane's nets overhead; the shore's canoes and drying fish; the gardens and what grows at the wall feet; the flame tree; the coral stones along the way. Every place is a named number here or the plan's own. Where the village trades (Traded, -trade) the board, the stall and its counter stand bare for the real tokens and things (Asks/TradeThings), a lamp hangs over the board, two of the sail walk's stays lead aside from the mats, and the cloths that hid the keeper's face are left off.
public sealed class HomeVillageWorks : VillageLayer
{
    public const float GateAt = 30.4f, GateHalf = 2.35f, GateHigh = 4.7f, WalkHalf = 2.75f, Clear = 2.3f;
    public static readonly Vector2 Tree = new(-8.6f, -13f), Board = new(-3.75f, 27.2f), StallAt = new(5.4f, 22f), OldBench = new(15.1f, -20f), SpringAt = new(0.5f, -15.2f), GreenAt = new(-10.2f, -2.6f), Cook = new(11.1f, 8.8f);
    public static readonly float[] WalkPoles = { 26.4f, 21.6f, 16.6f, 11.4f };

    readonly IReadOnlyList<HomeShore> shore;
    public static bool Traded;

    readonly HomeStorm storm;
    int lamps;
    public const int LampsOut = 16;

    HomeVillageWorks(HomeVillagePlan plan, HomeStorm storm, IReadOnlyList<HomeShore> shore = null) : base(plan)
    {
        this.storm = storm ?? HomeStorm.Calm;
        this.shore = shore ?? plan.shore;
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(HomeVillagePlan plan, HomeStorm storm = null, IReadOnlyList<HomeShore> shore = null)
    {
        var w = new HomeVillageWorks(plan, storm, shore);
        w.Lay();
        return w.all;
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Moving(HomeVillagePlan plan, HomeStorm storm, Func<int, int, string> sail = null)
    {
        var w = new HomeVillageWorks(plan, storm);
        if (!w.storm.Any) return w.all;
        w.StormBoats();
        w.StormSail(sail ?? SailLook);
        return w.all;
    }

    bool Out(string id, int k, int n) => !storm.Gone(id, k, n);

    void Lay()
    {
        Dock();
        Gate();
        SailWalk();
        BoardAndStall();
        Pieces();
        NetLane();
        Shore();
        FamilyYard();
        Things();
        Gardens();
        Spring();
        Green();
        Hillside();
        TheTree();
        Edges();
        if (!storm.Any) Moored();
        Rests();
        Fallen();
    }

    void Dock()
    {
        var from = L(site.dockFrom);
        float v0 = from.y - 0.5f, v1 = from.y + site.dockLength, half = HomeVillageSite.DockWide * 0.5f, y = HomeVillageSite.DeckUp, head = v1 + HomeVillageSite.HeadLong, wide = HomeVillageSite.HeadHalfWide;
        var r = New("dock");
        HomeParts.Deck(r, new Vector3(0f, y, v0), new Vector3(0f, y, v1), half * 2f, 0.09f, 3);
        HomeParts.Deck(r, new Vector3(-wide, y, (v1 + head) * 0.5f), new Vector3(wide, y, (v1 + head) * 0.5f), head - v1, 0.09f, 4);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        for (float v = v0 + 1.2f; v < v1; v += 3.1f)
            foreach (float s in new[] { -1f, 1f })
            {
                bool tall = Mathf.RoundToInt(v * 3f) % 2 == 0;
                HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * (half + 0.12f), H(s * half, v) - 0.5f, v), new Vector3(s * (half + 0.08f), y + (tall ? 0.75f : 0.32f), v), 0.24f);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(s * (half + 0.08f), y + (tall ? 0.45f : 0.14f), v), new Vector3(0.31f, 0.16f, 0.31f), Quaternion.identity);
                if (tall) r.Add(SolidShape.Dome, CityLooks.Coral, new Vector3(s * (half + 0.08f), y + 0.77f, v), new Vector3(0.27f, 0.16f, 0.27f), Quaternion.identity);
            }
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * (half - 0.15f), y - 0.2f, v0), new Vector3(s * (half - 0.15f), y - 0.2f, head), 0.18f);
        foreach (float x in new[] { -wide + 0.15f, 0f, wide - 0.15f })
            foreach (float v in new[] { v1 + 0.15f, head - 0.12f })
            {
                HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(x, H(x, v) - 0.4f, v), new Vector3(x, y + (v > v1 + 1f ? 0.6f : 0.25f), v), 0.25f);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(x, y + 0.2f, v), new Vector3(0.33f, 0.18f, 0.33f), Quaternion.identity);
            }
        var bell = L(plan.Piece(HomePieceKind.Bell).at);
        foreach (float s in new[] { -0.42f, 0.42f }) KitParts.Post(r, CityLooks.DarkWood, new Vector3(bell.x + s, y, bell.y), 2.15f, 0.13f);
        HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(bell.x - 0.7f, y + 2.1f, bell.y), new Vector3(bell.x + 0.7f, y + 2.1f, bell.y), 0.15f);
        r.Handled(HandWords.Bell, () =>
        {
            r.Add(SolidShape.Dome, CityLooks.GourdSkin, new Vector3(bell.x, y + 1.72f, bell.y), new Vector3(0.46f, 0.5f, 0.46f), Quaternion.identity);
            r.Add(SolidShape.Smooth, CityLooks.GourdSkin, new Vector3(bell.x, y + 1.7f, bell.y), new Vector3(0.52f, 0.08f, 0.52f), Quaternion.identity);
        });
        HomeParts.Bar(r, CityLooks.Rope, new Vector3(bell.x, y + 1.7f, bell.y), new Vector3(bell.x, y + 1.05f, bell.y), 0.03f, SolidShape.Box);
        Post(r, new Vector3(-wide + 0.35f, y, head - 0.3f), 2.6f, new Vector3(1f, 0f, -0.4f), 1);
        Post(r, new Vector3(-half - 0.1f, y, v0 + 8.5f), 2.3f, Vector3.right, 2);
        Post(r, new Vector3(half + 0.1f, y, v0 + 6.2f), 2.3f, Vector3.left, 3);
        HomeParts.Basket(r, new Vector3(0.75f, y, v1 - 1.2f), 0.55f, 0.42f, CityLooks.Stockfish, 1);
        HomeParts.Basket(r, new Vector3(-2.3f, y, v1 + 0.6f), 0.5f, 0.38f, null, 2);
        HomeParts.Jar(r, new Vector3(2.9f, y, v1 + 0.5f), 0.46f, 0.62f, CityLooks.OldPlait, 3);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(-0.85f, y + 0.035f + 0.05f * k, v1 - 4f), new Vector3(0.6f - 0.09f * k, 0.06f, 0.6f - 0.09f * k), Quaternion.identity);
    }

    void Post(KitRecipe r, Vector3 foot, float high, Vector3 toward, int seed) => LampPost(r, foot, high, toward, seed, Out(HomeStorm.Lamps, lamps++, LampsOut));

    protected override bool Skips(HomeThing t) => !t.inside && t.hut >= 0 && storm.Put(HomeStorm.Roof(t.hut)) > 0.4f;

    void Gate()
    {
        var r = New("canoe gate");
        float top = H(0f, GateAt) + GateHigh;
        for (int s = -1; s <= 1; s += 2)
        {
            float u = s * GateHalf, g = H(u, GateAt);
            HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(u * 1.06f, g - 0.6f, GateAt), new Vector3(u, top + 0.75f, GateAt), 0.42f);
            for (int k = 0; k < 7; k++)
            {
                float y = g + 0.5f + 0.62f * k;
                r.Add(SolidShape.Round, k % 3 == 1 ? CityLooks.FlameDeep : k % 3 == 0 ? CityLooks.Coral : CityLooks.Saffron, new Vector3(u * 1.03f, y, GateAt), new Vector3(0.5f, k % 3 == 1 ? 0.2f : 0.09f, 0.5f), Quaternion.identity);
                if (k % 2 == 0) foreach (float e in new[] { -0.1f, 0.1f }) r.Add(SolidShape.Dome, CityLooks.Coral, new Vector3(u * 1.03f + e, y + 0.3f, GateAt + 0.2f), new Vector3(0.12f, 0.08f, 0.12f), Quaternion.Euler(90f, 0f, 0f));
            }
            HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(u, top + 0.55f, GateAt), new Vector3(u + s * 0.2f, top + 1.5f, GateAt), 0.2f);
            r.Add(SolidShape.Dome, CityLooks.Coral, new Vector3(u + s * 0.22f, top + 1.52f, GateAt), new Vector3(0.36f, 0.4f, 0.36f), Quaternion.identity);
            HomeParts.Boulders(r, d => new Vector3(u * 1.04f, g, GateAt) + HomeParts.Way(d / 0.55f * Mathf.Rad2Deg) * 0.55f, 3.4f, 0.36f, 21 + s);
            if (Out(HomeStorm.Lamps, lamps++, LampsOut)) HomeParts.Lamp(r, new Vector3(u - s * 0.55f, top + 0.05f, GateAt), 0.95f, 5 + s, 1.3f);
        }
        HomeParts.Canoe(r, new Vector3(0f, top - 0.05f, GateAt), 90f, 7.4f, 9, CityLooks.FlameDeep, false, false);
        for (int k = 0; k < 9; k++)
        {
            float u = Mathf.Lerp(-1.75f, 1.75f, k / 8f), l = 0.4f + 0.4f * U(k, 8101);
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(u, top, GateAt), new Vector3(u, top - l, GateAt), 0.018f, SolidShape.Box);
            r.Add(SolidShape.Dome, k % 3 == 1 ? CityLooks.Saffron : CityLooks.Coral, new Vector3(u, top - l - 0.05f, GateAt), new Vector3(0.13f, 0.17f, 0.13f), Quaternion.identity);
        }
    }

    void SailWalk()
    {
        var r = New("sail walk");
        var tops = new List<(Vector3 left, Vector3 right)>();
        for (int k = 0; k < WalkPoles.Length; k++)
        {
            float v = WalkPoles[k];
            Vector3 One(float s, float high)
            {
                var foot = G(s * WalkHalf, v, -0.4f);
                var head = G(s * (WalkHalf - 0.25f), v + 0.35f * (U(k * 2 + (s > 0f ? 1 : 0), 8111) - 0.5f), high);
                HomeParts.Bar(r, CityLooks.Drift, foot, head + Vector3.up * 0.35f, 0.16f);
                HomeParts.Bar(r, CityLooks.Rope, head, StaysAside(k, s) ? G(s * (WalkHalf + 0.1f), v - 1.1f, 0.05f) : G(s * (WalkHalf + 0.95f), v + 0.4f, 0.05f), 0.03f, SolidShape.Box);
                HomeParts.Boulders(r, d => G(s * WalkHalf, v) + HomeParts.Way(d / RingRound * Mathf.Rad2Deg) * RingRound, RingLong, RingSize, RingSeed(k, (int)s));
                return head;
            }
            tops.Add((One(-1f, 4.1f + 0.7f * U(k, 8113)), One(1f, 4.3f + 0.6f * U(k, 8115))));
        }
        for (int k = 0; k + 1 < tops.Count; k++)
        {
            var (a, b) = tops[k];
            var (c, d) = tops[k + 1];
            string look = k == 1 ? CityLooks.Saffron : CityLooks.Pandanus;
            if (Out(HomeStorm.Walk, k, 3)) HomeParts.Sail(r, a, b, k % 2 == 0 ? d : c, 0.34f, look, k == 1 ? CityLooks.Pandanus : k == 0 ? CityLooks.Saffron : CityLooks.Indigo, 11 + k);
            if (Out(HomeStorm.Lamps, lamps++, LampsOut)) HomeParts.Lamps(r, k % 2 == 0 ? a : b, k % 2 == 0 ? c : d, 0.5f, 3, 31 + 7 * k);
        }
        if (Out(HomeStorm.Lamps, lamps++, LampsOut)) HomeParts.Lamps(r, tops[3].left, new Vector3(-1.4f, H(0f, 0f) + 5.2f, 3.2f), 0.7f, 3, 71);
    }

    static bool StaysAside(int pole, float side) => Traded && (pole == 0 && side < 0f || pole == 1 && side > 0f);

    void BoardAndStall()
    {
        var r = New("the board");
        var at = G(Board.x, Board.y);
        foreach (float s in new[] { -0.75f, 0.75f }) KitParts.Post(r, CityLooks.DarkWood, at + new Vector3(0f, -0.3f, s), 2.35f, 0.14f);
        for (int k = 0; k < 4; k++) StiltParts.Slat(r, k == 2 ? CityLooks.HomeGrey : CityLooks.Drift, at + new Vector3(0.05f, 0.75f + 0.27f * k, -0.85f), at + new Vector3(0.05f, 0.75f + 0.27f * k, 0.85f), 0.25f, 0.05f, Vector3.right);
        for (int k = 0; k < 6 && !Traded; k++)
        {
            if (!Out(HomeStorm.StallGoods, k + 6, 12)) continue;
            var p = at + new Vector3(0.1f, 0.92f + 0.42f * (k / 3), -0.55f + 0.55f * (k % 3));
            r.Add(SolidShape.Box, k == 4 ? CityLooks.Saffron : CityLooks.Pandanus, p, new Vector3(0.015f, 0.3f, 0.36f), Quaternion.Euler(6f * (U(k, 8121) - 0.5f), 0f, 0f));
            for (int j = 0; j < 3; j++) r.Add(SolidShape.Box, CityLooks.DarkWood, p + new Vector3(0.012f, 0.08f - 0.07f * j, 0f), new Vector3(0.008f, 0.022f, 0.24f - 0.05f * j), Quaternion.identity);
        }
        LittleRoof(r, at + Vector3.up * 1.95f, 90f, 1.2f, 0.55f, 0.62f, 5);
        if (Traded) HomeParts.Lamp(r, at + new Vector3(0.55f, 2.06f, -0.98f), 0.3f, 9, 0.85f);
        r = New("the stall");
        at = G(StallAt.x, StallAt.y);
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1.35f, 1.35f }) HomeParts.Bar(r, CityLooks.Drift, at + new Vector3(x, H(StallAt.x + x, StallAt.y + z) - at.y - 0.3f, z), at + new Vector3(x, 2.25f, z), 0.14f);
        for (int k = 0; k < 4; k++) StiltParts.Slat(r, CityLooks.Drift, at + new Vector3(-0.95f + 0.2f * k, 0.8f, -1.5f), at + new Vector3(-0.95f + 0.2f * k, 0.8f, 1.5f), 0.19f, 0.06f, Vector3.up);
        HomeParts.Bar(r, CityLooks.Drift, at + new Vector3(-1f, 2.2f, -1.4f), at + new Vector3(-1f, 2.2f, 1.4f), 0.07f);
        LittleRoof(r, at + Vector3.up * 2.3f, 90f, 1.95f, 1.5f, 1.25f, 6);
        if (!Traded)
        {
            if (Out(HomeStorm.StallGoods, 0, 12)) HomeParts.Basket(r, at + new Vector3(-0.65f, 0.83f, -1.05f), 0.46f, 0.24f, CityLooks.Saffron, 7);
            if (Out(HomeStorm.StallGoods, 1, 12)) HomeParts.Basket(r, at + new Vector3(-0.65f, 0.83f, -0.42f), 0.46f, 0.24f, CityLooks.LeafLight, 8);
            if (Out(HomeStorm.StallGoods, 2, 12)) HomeParts.Basket(r, at + new Vector3(-0.65f, 0.83f, 0.2f), 0.46f, 0.24f, CityLooks.Coral, 9);
            for (int k = 0; k < 3; k++) if (Out(HomeStorm.StallGoods, 3, 12)) HomeParts.Bar(r, k == 1 ? CityLooks.Saffron : CityLooks.Pandanus, at + new Vector3(-0.85f + 0.2f * k, 0.93f, 0.65f), at + new Vector3(-0.85f + 0.2f * k, 0.93f, 1.35f), 0.19f);
            if (Out(HomeStorm.StallGoods, 4, 12)) HomeParts.Coconuts(r, at + new Vector3(-1.45f, 0f, -1.1f), 11, 5);
        }
        if (Out(HomeStorm.StallGoods, 5, 12)) HomeParts.Jar(r, at + new Vector3(0.5f, 0f, -0.9f), 0.5f, 0.7f, CityLooks.OldPlait, 6);
        for (int k = 0; k < 4; k += Traded ? 3 : 1) if (Out(HomeStorm.StallGoods, 2 * k + 1, 12)) StiltParts.Hung(r, at + new Vector3(-0.98f, 2.15f, -1.2f + 0.62f * k), at + new Vector3(-0.98f, 2.15f, -0.75f + 0.62f * k), 0.42f, k % 2 == 0 ? CityLooks.Indigo : CityLooks.Saffron, k, 0.02f, 3);
        if (Out(HomeStorm.Lamps, lamps++, LampsOut)) HomeParts.Lamp(r, at + new Vector3(-0.96f, 2.17f, 0f), 0.38f, 8, 1.1f);
    }

    void Pieces()
    {
        var r = New("round the fire");
        float level = H(0f, 0f);
        bool covered = storm.Put(HomeStorm.Fire) > 0.5f;
        HomeParts.Fire(r, new Vector3(0f, level, 0f), 1.7f, 3, !covered);
        if (covered && storm.Any) Covered(r, new Vector3(0f, level, 0f));
        else if (covered) Lidded(r, new Vector3(0f, level, 0f));
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * 1.05f, level - 0.1f, 0.1f), new Vector3(s * 0.95f, level + 1.35f, 0f), 0.08f);
        HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-1.15f, level + 1.32f, 0f), new Vector3(1.15f, level + 1.32f, 0f), 0.07f);
        for (int k = 0; k < 5; k++) if (Out(HomeStorm.FishRacks, k, 5)) HomeParts.Fish(r, new Vector3(-0.64f + 0.32f * k, level + 1.3f, 0f), k % 3 == 1 ? 0.5f : 0.4f, 6f * (k % 3) - 6f, k % 2 == 0 ? CityLooks.Stockfish : CityLooks.Smoked);
        int seat = 0;
        foreach (var p in plan.pieces)
        {
            var at = L(p.at);
            var foot = G(at.x, at.y);
            float turn = Turn(p.turn);
            switch (p.kind)
            {
                case HomePieceKind.Seat: HomeParts.Seat(r, foot, turn, HomeVillageSite.LogHalf, 0.4f, seat++); break;
                case HomePieceKind.Bench:
                    HomeParts.Bar(r, CityLooks.Drift, foot + new Vector3(0f, 0.42f, -1.1f), foot + new Vector3(0f, 0.42f, 1.1f), 0.1f);
                    StiltParts.Slat(r, CityLooks.Drift, foot + new Vector3(0f, 0.42f, -1.15f), foot + new Vector3(0f, 0.42f, 1.15f), 0.36f, 0.07f, Vector3.up);
                    r.Rest(foot + Vector3.up * 0.46f, 90f, RestPose.Seat, 2);
                    foreach (float z in new[] { -0.8f, 0.8f }) HomeParts.Stone(r, foot + new Vector3(0f, 0.12f, z), new Vector3(0.2f, 0.26f, 0.2f), 40f * z, 71, CityLooks.OldCoral);
                    break;
                case HomePieceKind.GamePost:
                case HomePieceKind.RaceStake:
                    KitParts.Post(r, CityLooks.Drift, foot - Vector3.up * 0.3f, 2f, 0.17f);
                    HomeParts.Bar(r, CityLooks.DarkWood, foot + new Vector3(-0.5f, 1.55f, 0f), foot + new Vector3(0.5f, 1.55f, 0f), 0.09f);
                    r.Add(SolidShape.Round, p.kind == HomePieceKind.GamePost ? CityLooks.Indigo : CityLooks.FlameDeep, foot + Vector3.up * 1.25f, new Vector3(0.22f, 0.2f, 0.22f), Quaternion.identity);
                    if (p.kind == HomePieceKind.RaceStake) StiltParts.Hung(r, foot + new Vector3(0.1f, 1.95f, 0f), foot + new Vector3(0.62f, 1.9f, 0f), 0.35f, CityLooks.FlameDeep, 4, 0.03f, 3);
                    break;
                case HomePieceKind.Gong: Gong(r, foot); break;
                case HomePieceKind.TorchRack:
                    foreach (float x in new[] { -1f, 1f }) KitParts.Post(r, CityLooks.Drift, foot + new Vector3(x, -0.2f, 0f), 1.15f, 0.1f);
                    foreach (float y in new[] { 0.45f, 0.85f }) HomeParts.Bar(r, CityLooks.Drift, foot + new Vector3(-1.1f, y, 0f), foot + new Vector3(1.1f, y, 0f), 0.07f);
                    for (int k = 0; k < 6; k++)
                    {
                        var t = foot + new Vector3(-0.8f + 0.32f * k, 0.1f, 0.1f);
                        HomeParts.Bar(r, CityLooks.TreeBark, t, t + new Vector3(0f, 1.05f, -0.12f), 0.045f);
                        r.Add(SolidShape.Round, CityLooks.HomeDark, t + new Vector3(0f, 1.1f, -0.13f), new Vector3(0.12f, 0.3f, 0.12f), Quaternion.identity);
                    }
                    break;
                case HomePieceKind.FlaxRack:
                    foreach (float z in new[] { -1.6f, 0f, 1.6f }) KitParts.Post(r, CityLooks.Drift, foot + new Vector3(0f, -0.3f, z), 2f, 0.11f);
                    foreach (float x in new[] { -0.12f, 0.12f }) HomeParts.Bar(r, CityLooks.Drift, foot + new Vector3(x, 1.6f, -1.75f), foot + new Vector3(x, 1.6f, 1.75f), 0.07f);
                    for (int k = 0; k < 9; k++) if (Out(HomeStorm.FlaxHung, k, 9)) StiltParts.Hung(r, foot + new Vector3(0.12f, 1.6f, -1.5f + 0.36f * k), foot + new Vector3(0.12f, 1.6f, -1.24f + 0.36f * k), 0.85f + 0.3f * U(k, 8131), k % 3 == 0 ? CityLooks.LeafLight : k % 3 == 1 ? CityLooks.HomeStraw : CityLooks.Leaf, k, 0.01f, 3);
                    break;
                case HomePieceKind.NewMast when storm.Put(HomeStorm.Mast) > 0.5f:
                    HomeParts.Bar(r, CityLooks.HomeStraw, G(at.x + 0.3f, at.y - 5.6f, 0.12f), G(at.x + 0.9f, at.y, 0.12f), 0.19f);
                    break;
                case HomePieceKind.NewMast:
                    HomeParts.Bar(r, CityLooks.HomeStraw, foot + new Vector3(0f, -0.4f, 0f), foot + new Vector3(0.1f, 5.4f, 0f), 0.19f);
                    foreach (float y in new[] { 0.5f, 5.1f }) r.Add(SolidShape.Round, CityLooks.Rope, foot + new Vector3(0.05f, y, 0f), new Vector3(0.24f, 0.2f, 0.24f), Quaternion.identity);
                    break;
                case HomePieceKind.MouldShelf:
                    foreach (float z in new[] { -0.75f, 0.75f }) KitParts.Post(r, CityLooks.Drift, foot + new Vector3(0f, -0.2f, z), 1.15f, 0.09f);
                    foreach (float y in new[] { 0.4f, 0.8f }) StiltParts.Slat(r, CityLooks.Drift, foot + new Vector3(0f, y, -0.85f), foot + new Vector3(0f, y, 0.85f), 0.36f, 0.05f, Vector3.up);
                    for (int k = 0; k < 6; k++) r.Add(k % 2 == 0 ? SolidShape.Cone : SolidShape.Dome, k % 3 == 0 ? CityLooks.OldCoral : CityLooks.GourdSkin, foot + new Vector3(0f, (k < 3 ? 0.52f : 0.92f), -0.5f + 0.5f * (k % 3)), new Vector3(0.24f, 0.2f, 0.24f), Quaternion.identity);
                    break;
                case HomePieceKind.CanoeYard: Yard(foot, at); break;
            }
        }
    }

    static void Gong(KitRecipe r, Vector3 foot)
    {
        foreach (float z in new[] { -0.56f, 0.56f }) KitParts.Post(r, CityLooks.DarkWood, foot + new Vector3(0f, -0.3f, z), 2.35f, 0.15f);
        HomeParts.Bar(r, CityLooks.DarkWood, foot + new Vector3(0f, 2f, -0.68f), foot + new Vector3(0f, 2f, 0.68f), 0.13f);
        r.Handled(HandWords.Gong, () =>
        {
            r.Add(SolidShape.Smooth, CityLooks.GourdSkin, foot + new Vector3(0f, 1.25f, 0f), new Vector3(0.95f, 0.07f, 0.95f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Dome, CityLooks.GourdSkin, foot + new Vector3(0.03f, 1.25f, 0f), new Vector3(0.34f, 0.1f, 0.34f), Quaternion.Euler(0f, 0f, -90f));
        });
        foreach (float z in new[] { -0.3f, 0.3f }) HomeParts.Bar(r, CityLooks.Rope, foot + new Vector3(0f, 1.98f, z), foot + new Vector3(0f, 1.6f, z), 0.03f, SolidShape.Box);
    }

    public static (KitRecipe recipe, Vector3 corner, float turn) TheGong(HomeVillagePlan plan)
    {
        var w = new HomeVillageWorks(plan, null);
        var at = w.L(plan.Piece(HomePieceKind.Gong).at);
        Gong(w.New("the gong"), w.G(at.x, at.y));
        return w.all[0];
    }

    public static (KitRecipe recipe, Vector3 corner, float turn) TheLid(HomeVillagePlan plan, bool ashes = false)
    {
        var w = new HomeVillageWorks(plan, null);
        var r = w.New("the fire's lid");
        var at = new Vector3(0f, w.H(0f, 0f), 0f);
        if (ashes) w.Covered(r, at);
        else Lidded(r, at);
        return w.all[0];
    }

    void Yard(Vector3 foot, Vector2 at)
    {
        var r = New("canoe yard");
        foreach (float z in new[] { -1.6f, 1.6f })
        {
            var p = G(at.x + 0.4f, at.y - 1.6f + z);
            foreach (float s in new[] { -0.4f, 0.4f }) HomeParts.Bar(r, CityLooks.Drift, p + new Vector3(s, -0.1f, 0f), p + new Vector3(-s * 0.7f, 0.85f, 0f), 0.1f);
        }
        var hull = G(at.x + 0.4f, at.y - 1.6f, 0.5f);
        if (!storm.Any) HomeParts.Canoe(r, hull, 4f, 6.8f, 23, CityLooks.Saffron, false, false);
        var trestle = G(at.x - 3.4f, at.y - 2.4f);
        for (int k = 0; k < 5; k++) StiltParts.Slat(r, k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.TreeBark, trestle + new Vector3(-0.9f + 0.36f * k, 0.6f, -2f), trestle + new Vector3(-0.9f + 0.36f * k, 0.6f, 2f), 0.32f, 0.07f, Vector3.up);
        foreach (float z in new[] { -1.4f, 1.4f }) foreach (float s in new[] { -0.8f, 0.8f }) HomeParts.Bar(r, CityLooks.Drift, trestle + new Vector3(s * 1.2f, -0.2f, z), trestle + new Vector3(s * 0.8f, 0.56f, z), 0.1f);
        HomeParts.Fire(r, G(at.x - 5.6f, at.y - 1.4f), 0.9f, 25, storm.Put(HomeStorm.Boat(HomeStorm.InYard)) < 0.5f, 0.5f);
        r.Add(SolidShape.Dome, CityLooks.Soot, G(at.x - 5.6f, at.y - 1.4f, 0.5f), new Vector3(0.5f, 0.34f, 0.5f), Quaternion.Euler(180f, 0f, 0f));
        HomeParts.Bar(r, CityLooks.TreeBark, G(at.x + 3f, at.y - 5.6f, 0.24f), G(at.x + 3.6f, at.y - 0.6f, 0.24f), 0.5f, SolidShape.Smooth);
        HomeParts.Bar(r, CityLooks.TreeBark, G(at.x + 3.7f, at.y - 5.4f, 0.22f), G(at.x + 4.2f, at.y - 1.2f, 0.22f), 0.44f, SolidShape.Smooth);
        HomeParts.Basket(r, G(at.x + 1.9f, at.y - 3.4f), 0.45f, 0.34f, CityLooks.HomeStraw, 26);
        Post(r, G(at.x - 0.6f, at.y - 7.4f), 2.3f, new Vector3(0.6f, 0f, 1f), 27);
        for (int k = 0; k < 70; k++)
        {
            var p = G(at.x + 0.4f + 4.6f * (U(k, 8141) - 0.5f), at.y - 1.6f + 6.4f * (U(k, 8143) - 0.5f), 0.02f);
            r.Add(SolidShape.Box, CityLooks.HomeStraw, p, new Vector3(0.12f, 0.02f, 0.05f), Quaternion.Euler(0f, 360f * U(k, 8145), 0f));
        }
        HomeParts.Bar(r, CityLooks.TreeBark, G(at.x - 2.8f, at.y - 3.6f, 0.2f), G(at.x - 2.6f, at.y + 1.4f, 0.2f), 0.4f);
        _ = foot;
    }

    void NetLane()
    {
        var r = New("net lane");
        var mend = plan.huts[HomeVillageData.NetMender];
        var fish = plan.huts[HomeVillageData.FisherFamily];
        Vector2 a = L(mend.at), b = L(fish.at);
        float level = H(a.x, a.y);
        for (int k = 0; k < 4; k++)
        {
            float v = Mathf.Lerp(a.y - 3.4f, a.y + 5.6f, k / 3f);
            float x0 = b.x + 2.2f, x1 = a.x - 2.35f;
            Vector3 p = new(x0, level + 2.5f + 0.15f * U(k, 8151), v), q = new(x1, level + 2.45f + 0.15f * U(k, 8153), v + 0.4f);
            if (k is 0 or 3) StiltParts.Line(r, p, q, 0.1f);
            if (!Out(HomeStorm.Lane, k, 4)) continue;
            if (k < 3) HomeParts.Net(r, p, new Vector3(x1 - 0.1f, level + 2.62f, v + 2.7f), 0.4f, 0.24f, 91 + k);
            if (k is 1 or 2) HomeParts.Fishes(r, p, q, 6, 95 + k);
            if (k is 0 or 3) for (int c = 0; c < 3; c++) StiltParts.Hung(r, Vector3.Lerp(p, q, 0.08f + 0.31f * c), Vector3.Lerp(p, q, 0.31f + 0.31f * c), 0.5f + 0.15f * U(c + k, 8155), c == 1 ? CityLooks.Saffron : k == 0 ? CityLooks.Indigo : CityLooks.Linen, c + k, 0.04f, 4);
        }
        if (Out(HomeStorm.Lane, 3, 4)) HomeParts.Lamps(r, new Vector3(b.x + 2.2f, level + 2.95f, a.y - 3f), new Vector3(a.x - 2.35f, level + 2.95f, a.y + 5.4f), 0.35f, 4, 97);
    }

    void FamilyYard()
    {
        var r = New("the reef family's yard");
        Vector3 a = G(11.6f, 10.4f, 2.1f), b = G(16.8f, 8.7f, 2.1f);
        foreach (var p in new[] { a, b, Vector3.Lerp(a, b, 0.5f) }) HomeParts.Bar(r, CityLooks.Drift, p + Vector3.down * 2.3f, p + Vector3.up * 0.1f, 0.1f);
        StiltParts.Line(r, a, b, 0.06f);
        string[] cloths = { CityLooks.Linen, CityLooks.Indigo, CityLooks.Saffron, CityLooks.FlameDeep, CityLooks.Linen, CityLooks.Pandanus, CityLooks.Indigo };
        for (int k = 0; k < cloths.Length; k++) if (Out(HomeStorm.Washing, k, cloths.Length)) StiltParts.Hung(r, Vector3.Lerp(a, b, 0.04f + 0.135f * k), Vector3.Lerp(a, b, 0.14f + 0.135f * k), 0.75f + 0.45f * U(k, 8301), cloths[k], k, 0.03f, 5);
        var cook = G(Cook.x, Cook.y);
        HomeParts.Fire(r, cook, 0.8f, 41, storm.Put(HomeStorm.Fire) < 0.5f, 0.5f);
        r.Add(SolidShape.Dome, CityLooks.Soot, cook + Vector3.up * 0.42f, new Vector3(0.52f, 0.34f, 0.52f), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Smooth, CityLooks.Soot, cook + Vector3.up * 0.45f, new Vector3(0.56f, 0.06f, 0.56f), Quaternion.identity);
        var g = new Grown(r);
        var mat = G(10.3f, 6.9f, 0.05f);
        bool matsOut = Out(HomeStorm.Mats, 0, 1);
        if (matsOut) HomeParts.Mat(r, p => G(p.x, p.y), new Vector2(10.3f, 6.9f), 84f, 2.1f, 1.4f, CityLooks.Pandanus, CityLooks.Indigo, 57);
        for (int k = 0; k < 22; k++) if (matsOut) r.Add(SolidShape.Dome, k % 4 == 0 ? CityLooks.Coral : CityLooks.Stockfish, G(mat.x - 0.7f + 0.22f * (k % 7) + 0.05f * U(k, 8303), mat.z - 0.3f + 0.28f * (k / 7), 0.08f), new Vector3(0.17f, 0.05f, 0.09f), Quaternion.Euler(0f, 360f * U(k, 8305), 0f));
        HomeParts.Jar(r, G(12.2f, 1.3f), 0.52f, 0.72f, CityLooks.OldPlait, 43);
        if (matsOut) HomeParts.Jar(r, G(11.75f, 1f), 0.38f, 0.5f, CityLooks.GourdSkin, 44);
        if (matsOut) HomeParts.Basket(r, G(10.3f, 8.1f), 0.5f, 0.34f, CityLooks.LeafLight, 45);
        if (matsOut) HomeParts.Basket(r, G(13.2f, 8.5f), 0.42f, 0.3f, CityLooks.Coral, 46);
        HomeParts.Coconuts(r, G(9.3f, 9.9f), 13, 47);
        var den = G(18.6f, 6.4f);
        for (int k = 0; k < 9; k++) HomeParts.Bar(r, CityLooks.Drift, den + HomeParts.Way(40f * k) * 0.95f, den + HomeParts.Way(40f * k + 180f) * 0.12f + Vector3.up * 1.75f, 0.045f);
        for (int k = 0; k < 40; k++)
            if (k % 10 is not (2 or 3))
                HomeParts.Blade(g, k % 3 == 0 ? CityLooks.LeafLight : k % 3 == 1 ? CityLooks.Leaf : CityLooks.HomeStraw, den + Vector3.up * (1.75f - 0.42f * (k / 10)) + HomeParts.Way(36f * k + 9f * (k / 10)) * (0.05f + 0.22f * (k / 10)), HomeParts.Way(36f * k + 9f * (k / 10)) * 0.6f + Vector3.down, 0.85f, 0.42f, 0.05f, 3);
        HomeParts.Canoe(r, G(9.9f, 4.4f, 0.02f), 60f, 1.5f, 48, null, false, false);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Dome, k % 2 == 0 ? CityLooks.Coral : CityLooks.FlameGold, G(10.9f + 0.22f * k, 4.5f + 0.18f * (k % 3), 0.02f), new Vector3(0.1f, 0.07f, 0.12f), Quaternion.Euler(0f, 50f * k, 0f));
        StickFence(r, new[] { new Vector2(18.4f, 11.6f), new Vector2(20.6f, 8.4f), new Vector2(21.4f, 3.6f), new Vector2(20.4f, -0.6f) });
        ByTheFire();
    }

    void ByTheFire()
    {
        var r = New("by the fire");
        var g = new Grown(r);
        foreach (var (u, v, t, look) in new[] { (-3.7f, 1f, 170f, CityLooks.Pandanus), (3.6f, -2.2f, 120f, CityLooks.Pandanus), (0.3f, 3.6f, 94f, CityLooks.OldPlait) })
            if (Out(HomeStorm.Mats, 0, 1)) HomeParts.Mat(r, p => G(p.x, p.y), new Vector2(u, v), t, 2f, 1.1f, look, CityLooks.FlameDeep, Mathf.RoundToInt(t));
        if (!Out(HomeStorm.Mats, 0, 1)) return;
        HomeParts.Jar(r, G(-2.9f, -2.9f), 0.5f, 0.66f, CityLooks.OldPlait, 51);
        HomeParts.Basket(r, G(-3.5f, -2.3f), 0.46f, 0.3f, CityLooks.LeafLight, 52);
        HomeParts.Basket(r, G(4.4f, -2.6f), 0.5f, 0.32f, CityLooks.Saffron, 53);
        HomeParts.Coconuts(r, G(4.7f, -3.3f), 9, 54);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, CityLooks.DarkWood, G(1.55f + 0.3f * k, 0.9f - 0.5f * k, 0.09f), new Vector3(0.34f, 0.14f, 0.34f), Quaternion.Euler(180f, 0f, 0f));
        for (int k = 0; k < 9; k++) HomeParts.Bar(r, CityLooks.TreeBark, G(-3.9f + 0.05f * (k % 4), -3.8f + 0.2f * (k % 5), 0.1f + 0.17f * (k / 5)), G(-3f + 0.05f * (k % 3), -3.6f + 0.2f * (k % 5), 0.1f + 0.17f * (k / 5)), 0.15f);
    }

    void Shore()
    {
        int racks = 0;
        foreach (var s in shore)
        {
            if (storm.Any && s.kind == HomeShoreKind.Canoe) continue;
            var r = New(s.name);
            var at = L(s.at);
            float turn = Turn(s.turn);
            var way = HomeParts.Way(turn);
            switch (s.kind)
            {
                case HomeShoreKind.Canoe:
                    float bow = H(at.x + way.x * s.lng * 0.4f, at.y + way.z * s.lng * 0.4f), stern = H(at.x - way.x * s.lng * 0.4f, at.y - way.z * s.lng * 0.4f);
                    var c = new KitRecipe("plain", "canoe", BuildingRole.Street, true, 0f, 0f, 1);
                    string band = s.hut == HomeVillageData.FisherPair ? CityLooks.Saffron : s.hut == HomeVillageData.Boatwright ? CityLooks.FlameDeep : CityLooks.Indigo;
                    HomeParts.Canoe(c, Vector3.zero, 0f, s.lng, s.name.Length, band, false, !s.upturned && s.lng > 5.5f && s.hut != HomeVillageData.Boatwright, s.upturned ? 180f : 0f);
                    var tilt = Quaternion.Euler(Mathf.Atan2(stern - bow, s.lng * 0.8f) * Mathf.Rad2Deg, 0f, 0f);
                    Tilted(r, c, new Vector3(at.x, (bow + stern) * 0.5f + (s.upturned ? 0.62f : s.hut == HomeVillageData.Boatwright ? 0.28f : 0.02f), at.y), Quaternion.Euler(0f, turn, 0f) * tilt);
                    if (!s.upturned)
                        for (int k = -1; k <= 1; k += 2)
                        {
                            var p = new Vector3(at.x, 0f, at.y) + way * (k * s.lng * 0.28f);
                            var side = HomeParts.Way(turn + 90f) * 0.75f;
                            HomeParts.Bar(r, CityLooks.TreeBark, G(p.x - side.x, p.z - side.z, 0.04f), G(p.x + side.x, p.z + side.z, 0.04f), 0.17f);
                        }
                    break;
                case HomeShoreKind.NetRack:
                    Vector3 a = G(at.x - way.x * s.lng * 0.5f, at.y - way.z * s.lng * 0.5f), b = G(at.x + way.x * s.lng * 0.5f, at.y + way.z * s.lng * 0.5f), m = (a + b) * 0.5f;
                    foreach (var p in new[] { a, b, G(m.x, m.z) }) HomeParts.Bar(r, CityLooks.Drift, p - Vector3.up * 0.4f, p + Vector3.up * 1.9f, 0.12f);
                    HomeParts.Bar(r, CityLooks.Drift, a + Vector3.up * 1.8f - way * 0.3f, b + Vector3.up * 1.8f + way * 0.3f, 0.09f);
                    if (Out(HomeStorm.Racks, racks++, 2)) HomeParts.Net(r, a + Vector3.up * 1.8f, b + Vector3.up * 1.8f, 1.35f, 0.08f, s.name.Length);
                    break;
                default:
                    for (int k = 0; k < 16; k++)
                    {
                        if (!Out(HomeStorm.Floats, k, 16)) continue;
                        float d = 0.55f * Mathf.Sqrt(U(k, 8161));
                        var o = HomeParts.Way(137f * k) * d;
                        r.Add(k % 3 == 0 ? SolidShape.Dome : SolidShape.Round, k % 3 == 0 ? CityLooks.OldCoral : k % 3 == 1 ? CityLooks.Drift : CityLooks.Saffron, G(at.x + o.x, at.y + o.z, 0.09f + (d < 0.25f ? 0.16f : 0f)), new Vector3(0.24f, 0.2f, 0.24f), Quaternion.Euler(20f * k, 60f * k, 0f));
                    }
                    break;
            }
        }
        var f = New("drying fish");
        for (int k = 0; k < 2; k++)
        {
            float v = 20.4f + 1.5f * k, u0 = -11.6f, u1 = -6.2f;
            foreach (float u in new[] { u0, (u0 + u1) * 0.5f, u1 })
            {
                foreach (float s in new[] { -0.35f, 0.35f }) HomeParts.Bar(f, CityLooks.Drift, G(u + s, v, -0.2f), G(u - s * 0.3f, v, 2.05f), 0.08f);
            }
            HomeParts.Bar(f, CityLooks.Drift, G(u0 - 0.3f, v, 1.85f), G(u1 + 0.3f, v, 1.85f), 0.07f);
            if (Out(HomeStorm.FishRacks, 2 * k, 4)) HomeParts.Fishes(f, G(u0, v, 1.8f), G((u0 + u1) * 0.5f, v, 1.8f), 8, 110 + k);
            if (Out(HomeStorm.FishRacks, 2 * k + 1, 4)) HomeParts.Fishes(f, G((u0 + u1) * 0.5f, v, 1.8f), G(u1, v, 1.8f), 8, 120 + k);
        }
    }

    void Gardens()
    {
        var r = New("wall feet");
        int n = 0;
        foreach (var t in HomeVillageGround.Tucked(plan))
        {
            var home = plan.huts[t.hut];
            float past = home.Outside(t.at);
            var at = L(past < 0.75f ? t.at + (t.at - home.at).normalized * (0.75f - past) : t.at);
            if (plan.ways.Exists(w => w.Distance(site.At(at.x, at.y)) < w.wide * 0.5f + 0.6f)) continue;
            if ((at - Cook).magnitude < 1.9f) continue;
            var foot = G(at.x, at.y, -0.03f);
            n++;
            switch (t.kind)
            {
                case HomeVillageGround.TuckKind.Fern: HomeParts.Fern(r, foot, 0.55f + 0.5f * t.size, n); break;
                case HomeVillageGround.TuckKind.Bush: if (n % 3 == 0) HomeParts.Ti(r, foot, 1f + 0.5f * t.size, n); else HomeParts.Taro(r, foot, 0.4f + 0.3f * t.size, n); break;
                case HomeVillageGround.TuckKind.Flowering: HomeParts.Bush(r, foot, new Vector3(1.1f, 0.95f, 1.1f) * (0.6f + 0.5f * t.size), n % 2 == 0 ? CityLooks.FlameGold : CityLooks.Coral, n); break;
                default: HomeParts.Fern(r, foot, 1.2f * t.size + 0.5f, n, CityLooks.LeafLight); break;
            }
        }
        r = New("taro garden");
        for (int i = 0; i < 6; i++)
            for (int j = 0; j < 4; j++) HomeParts.Taro(r, G(-0.4f + 1.05f * i + 0.25f * U(i * 9 + j, 8171), -22.8f + 1.15f * j + 0.3f * U(i * 7 + j, 8173), -0.02f), 0.75f + 0.35f * U(i * 5 + j, 8175), i * 11 + j);
        StickFence(r, new[] { new Vector2(-1.4f, -18.4f), new Vector2(-1.4f, -23.9f), new Vector2(6.6f, -23.9f), new Vector2(6.6f, -19.4f) });
        r = New("bananas");
        int k = 0;
        foreach (var (u, v, h) in new[] { (10.6f, -16.8f, 3.6f), (11.7f, -15.7f, 2.9f), (-18f, -5.4f, 3.7f), (-19.3f, -6.6f, 3f), (19.7f, 1.6f, 3.8f), (20.7f, 3f, 3.1f), (19.5f, 5.2f, 3.3f), (12.4f, 11.4f, 3.4f), (13.3f, 12.7f, 2.8f), (-13.6f, 11.6f, 3.2f), (14.6f, 23.2f, 3.4f), (9.2f, 19.2f, 2.6f) })
        {
            HomeParts.Banana(r, G(u, v), h, 200 + k);
            HomeParts.Fern(r, G(u + 0.6f, v - 0.5f, -0.02f), 0.6f, 210 + k++);
        }
    }

    void Spring()
    {
        var r = New("the spring");
        var g = new Grown(r);
        var basin = G(SpringAt.x, SpringAt.y);
        HomeParts.Boulders(r, d => basin + HomeParts.Way(d / 0.85f * Mathf.Rad2Deg) * 0.85f + Vector3.up * 0.12f, 5.2f, 0.4f, 401);
        HomeParts.Boulders(r, d => basin + HomeParts.Way(d / 1.15f * Mathf.Rad2Deg + 9f) * 1.15f, 7f, 0.42f, 402, CityLooks.OldCoral);
        g.Sheet(20, 2, (i, j) => basin + HomeParts.Way(18f * i) * (0.78f * (1f - j / 2f)) + Vector3.up * 0.24f, (_, _) => CityLooks.HomeSpring, true, true);
        var line = new List<Vector3> { new(basin.x, basin.y + 1.05f, basin.z - 0.35f) };
        Vector2[] way = { new(0.1f, -17f), new(-1.9f, -19.2f), new(-2.5f, -22.4f), new(-2.2f, -26f), new(-1f, -29.6f) };
        for (int k = 0; k < way.Length; k++) line.Add(new Vector3(way[k].x, Mathf.Max(line[k].y + 0.22f, H(way[k].x, way[k].y) + 0.35f), way[k].y));
        for (int k = 1; k < line.Count; k++)
        {
            HomeParts.Bar(r, CityLooks.LeafLight, line[k - 1], line[k] + (line[k] - line[k - 1]).normalized * 0.15f, 0.13f);
            var foot = G(line[k].x, line[k].z, -0.2f);
            foreach (float s in new[] { -0.2f, 0.2f }) HomeParts.Bar(r, CityLooks.Drift, foot + new Vector3(s, 0f, 0f), new Vector3(line[k].x - s * 0.4f, line[k].y + 0.12f, line[k].z), 0.06f);
        }
        foreach (float s in new[] { -0.014f, 0.016f })
            g.Tube(Enumerable.Range(0, 6).Select(j => line[0] + new Vector3(s + 0.012f * Mathf.Sin(3f * j + 90f * s), -0.02f - 0.8f * (j / 5f) * (j / 5f), 0.23f * j / 5f)).ToArray(), t => 0.017f - 0.006f * t, 5, (_, _) => CityLooks.WhiteFeather, null, false);
        HomeParts.Jar(r, G(SpringAt.x + 1.45f, SpringAt.y + 1.1f), 0.46f, 0.62f, CityLooks.OldPlait, 403);
        HomeParts.Jar(r, G(SpringAt.x + 1.0f, SpringAt.y + 1.55f), 0.36f, 0.46f, CityLooks.GourdSkin, 404);
        for (int k = 0; k < 7; k++) HomeParts.Fern(r, G(SpringAt.x, SpringAt.y) + HomeParts.Way(120f + 22f * k) * 1.55f, 0.5f + 0.25f * U(k, 8501), 405 + k);
        HomeParts.Stone(r, G(SpringAt.x - 1.5f, SpringAt.y + 0.75f, 0.06f), new Vector3(0.62f, 0.24f, 0.42f), 20f, 412, CityLooks.Coral);
        StiltParts.Slat(r, CityLooks.Linen, G(SpringAt.x - 1.8f, SpringAt.y + 0.75f, 0.32f), G(SpringAt.x - 1.2f, SpringAt.y + 0.8f, 0.32f), 0.4f, 0.05f, Vector3.up);
    }

    void Green()
    {
        var r = New("the children's green");
        var g = new Grown(r);
        for (int k = 0; k < 9; k++)
        {
            float a = 34f * k;
            var p = G(GreenAt.x, GreenAt.y) + HomeParts.Way(a) * (0.7f + 0.2f * k);
            HomeParts.Stone(r, G(p.x, p.z, 0.02f), new Vector3(0.25f, 0.16f + 0.025f * k, 0.22f), a, 420 + k, k % 2 == 0 ? CityLooks.Coral : CityLooks.OldCoral);
        }
        Vector3 one = G(GreenAt.x - 3.2f, GreenAt.y + 0.9f, 0.42f), two = G(GreenAt.x + 0.2f, GreenAt.y + 1.7f, 0.5f);
        HomeParts.Bar(r, CityLooks.TreeBark, one, two, 0.26f);
        foreach (var e in new[] { one, two }) foreach (float s in new[] { -0.3f, 0.3f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(e.x + s, e.y - 0.6f, e.z), new Vector3(e.x - s * 0.6f, e.y + 0.15f, e.z), 0.09f);
        for (int k = 0; k < 2; k++) HomeParts.Bar(r, CityLooks.Drift, G(GreenAt.x + 2.2f + 0.2f * k, GreenAt.y - 0.6f, 0.05f), G(GreenAt.x + 1f + 0.2f * k, GreenAt.y - 2f, 0.07f), 0.055f);
        foreach (float s in new[] { 0.4f, 0.55f }) StiltParts.Slat(r, CityLooks.DarkWood, G(GreenAt.x + 1.9f, GreenAt.y - 0.9f, 0.1f), G(GreenAt.x + 1.75f + s * 0.3f, GreenAt.y - 0.85f, 0.1f), 0.1f, 0.05f, Vector3.up);
        HomeParts.Seat(r, G(GreenAt.x - 1.9f, GreenAt.y - 1.6f), 110f, 0.8f, 0.36f, 5);
        Post(r, G(GreenAt.x - 3.1f, GreenAt.y - 0.4f), 2.3f, new Vector3(1f, 0f, 0.2f), 430);
    }

    void Hillside()
    {
        var r = New("the hillside");
        for (int k = 0; k < 120; k++)
        {
            float u = Mathf.Lerp(-34f, 38f, U(k, 8511)), v = Mathf.Lerp(-47f, -29f, U(k, 8513)), pick = U(k, 8515), size = 0.6f + 0.7f * U(k, 8517);
            if (plan.site.keptWays.Exists(w => { for (int i = 1; i < w.Length; i++) if (HomeWay.Segment(site.At(u, v), w[i - 1], w[i]) < 1.8f) return true; return false; })) continue;
            if (plan.huts.Exists(h => h.Outside(site.At(u, v)) < 0.6f)) continue;
            var foot = G(u, v, -0.04f);
            if (pick < 0.45f) HomeParts.Fern(r, foot, size, 440 + k);
            else if (pick < 0.62f) HomeParts.Taro(r, foot, size, 440 + k);
            else if (pick < 0.9f) HomeParts.Bush(r, foot, new Vector3(1.5f, 1f, 1.4f) * size, pick < 0.72f ? CityLooks.FlameGold : pick < 0.8f ? CityLooks.Coral : null, 440 + k);
            else HomeParts.Ti(r, foot, 1.1f * size, 440 + k);
        }
    }

    void TheTree()
    {
        var foot = G(Tree.x, Tree.y);
        var (recipe, _) = HomeFlameTree.Make(p => H(Tree.x + p.x, Tree.y + p.y) - foot.y, storm);
        var world = site.At(Tree.x, Tree.y);
        all.Add((recipe, new Vector3(world.x, foot.y, world.y), site.Facing));
        var r = New("the swing");
        var limb = foot + HomeFlameTree.OnLimb(4, 0.88f);
        var seat = G(limb.x, limb.z, 0.86f);
        foreach (float s in new[] { -0.28f, 0.28f }) HomeParts.Bar(r, CityLooks.Rope, seat + new Vector3(0f, 0f, s), limb + new Vector3(0f, 0f, s), 0.035f, SolidShape.Box);
        StiltParts.Slat(r, CityLooks.Drift, seat + new Vector3(0f, 0f, -0.38f), seat + new Vector3(0f, 0f, 0.38f), 0.24f, 0.05f, Vector3.up);
        if (storm.Fallen > 0f) return;
        r = New("a kite in the tree");
        var kite = foot + new Vector3(9.5f, 14.6f, 6f);
        new Grown(r).Leaf(1, 1, (i, j) => kite + new Vector3((i + j - 1) * 0.55f, (i - j) * 0.6f, 0.3f * i), CityLooks.Indigo);
        for (int k = 0; k < 5; k++) StiltParts.Slat(r, CityLooks.Saffron, kite + new Vector3(0.06f * k, -0.6f - 0.4f * k, 0.1f), kite + new Vector3(0.2f + 0.06f * k, -0.75f - 0.4f * k, 0.1f), 0.12f, 0.02f, Vector3.forward);
    }

    void Edges()
    {
        var r = New("coral along the way");
        foreach (var (p, _, own) in AlongTheWay())
        {
            float size = StoneSize(own);
            HomeParts.Stone(r, G(p.x, p.y, 0.02f), new Vector3(size, size * 0.75f, size * 0.85f), 360f * U(own, 8199), own & 255, U(own, 8201) < 0.7f ? CityLooks.Coral : CityLooks.OldCoral);
        }
    }

    static float StoneSize(int own) => 0.13f + 0.1f * U(own, 8197);

    IEnumerable<(Vector2 at, Vector2 away, int own)> AlongTheWay()
    {
        foreach (var w in plan.ways)
        {
            if (w.kind != HomeWayKind.Landing) continue;
            float run = 0f;
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector2 a = L(w.line[i - 1]), b = L(w.line[i]), way = (b - a).normalized, side = new(way.y, -way.x);
                float l = Vector2.Distance(a, b);
                for (float s = 0f; s < l; s += 0.42f)
                    for (int e = -1; e <= 1; e += 2)
                    {
                        int own = Mathf.RoundToInt((run + s) * 100f) * 2 + e;
                        var p = a + way * (s + 0.12f * U(own, 8191)) + side * (e * (w.wide * 0.5f + 0.28f + 0.08f * U(own, 8193)));
                        if (!Crossed(p, w) && U(own, 8195) >= 0.08f) yield return (p, side * e, own);
                    }
                run += l;
            }
        }
    }

    public static List<GrassByStones.Stone> StonesInGrass(HomeVillagePlan plan)
    {
        var works = new HomeVillageWorks(plan, null);
        var stones = new List<GrassByStones.Stone>();
        Vector2 World(Vector2 at) => plan.site.At(at.x, at.y);
        foreach (var (at, away, own) in works.AlongTheWay()) stones.Add(new GrassByStones.Stone(World(at), StoneSize(own), World(at + away) - World(at)));
        for (int k = 0; k < WalkPoles.Length; k++)
            for (int s = -1; s <= 1; s += 2)
                foreach (var (along, wide, _) in HomeParts.BouldersAlong(RingLong, RingSize, RingSeed(k, s)))
                {
                    var off = HomeParts.Way(along / RingRound * Mathf.Rad2Deg);
                    var away = new Vector2(off.x, off.z);
                    stones.Add(new GrassByStones.Stone(World(new Vector2(s * WalkHalf, WalkPoles[k]) + away * RingRound), wide * HomeParts.BoulderWide, World(away) - World(Vector2.zero)));
                }
        return stones;
    }

    const float RingRound = 0.28f, RingLong = 1.7f, RingSize = 0.24f;

    static int RingSeed(int pole, int side) => 60 + pole * 2 + side;

    bool Crossed(Vector2 p, HomeWay own)
    {
        foreach (var w in plan.ways)
            if (w != own && w.Distance(site.At(p.x, p.y)) < w.wide * 0.5f + 0.25f) return true;
        foreach (var piece in plan.pieces)
            if (piece.kind is not (HomePieceKind.CanoeYard or HomePieceKind.Landing) && piece.Outside(site.At(p.x, p.y)) < 0.3f) return true;
        return p.y > L(site.dockFrom).y - 1f || p.magnitude < 7.6f;
    }

    void Moored()
    {
        var r = New("boats at the dock");
        HomeParts.Canoe(r, new Vector3(-4.7f, -0.2f, 44f), 6f, 7.2f, 31, CityLooks.Saffron, true, true);
        HomeParts.Canoe(r, new Vector3(3.2f, -0.2f, 47.6f), 176f, 5.6f, 32, CityLooks.Indigo, false, false);
        HomeParts.Canoe(r, new Vector3(-17.5f, -0.2f, 36f), 140f, 7f, 33, CityLooks.FlameDeep, true, true);
        StiltParts.Line(r, new Vector3(-1.3f, 1.3f, 47.2f), new Vector3(-4.4f, 0.75f, 47.4f), 0.2f, 0.04f);
        StiltParts.Line(r, new Vector3(1.3f, 1.3f, 44.8f), new Vector3(3.2f, 0.6f, 45f), 0.15f, 0.04f);
        HomeParts.Basket(r, new Vector3(-4.7f, 0.05f, 45.2f), 0.45f, 0.34f, CityLooks.Stockfish, 33);
        var net = New(NetFloats);
        for (int k = 0; k < NetFloatsSet; k++) NetFloat(net, k, NetFloatAt(k));
    }

    public const string NetFloats = "net floats";
    public const int NetFloatsSet = 7;

    static Vector3 NetFloatAt(int k) => new(-9f - 1.3f * k, 0.02f, 41f + 0.5f * Mathf.Sin(k * 1.3f));

    static void NetFloat(KitRecipe r, int k, Vector3 at) => r.Add(SolidShape.Dome, k % 2 == 0 ? CityLooks.Drift : CityLooks.Saffron, at, new Vector3(0.24f, 0.2f, 0.24f), Quaternion.identity);

    public static List<(KitRecipe recipe, Vector3 rest)> NetFloatsApart(HomeVillagePlan plan)
    {
        var w = new HomeVillageWorks(plan, null);
        w.New(NetFloats);
        var (_, corner, turn) = w.all[^1];
        var apart = new List<(KitRecipe, Vector3)>();
        for (int k = 0; k < NetFloatsSet; k++)
        {
            var one = w.New(NetFloats);
            NetFloat(one, k, Vector3.zero);
            apart.Add((one, corner + Quaternion.Euler(0f, turn, 0f) * NetFloatAt(k)));
        }
        return apart;
    }

    void Rests()
    {
        var r = New("rests");
        var bench = G(HomeLived.Bench(plan).x, HomeLived.Bench(plan).y);
        StiltParts.Slat(r, CityLooks.Drift, bench + new Vector3(-1.2f, 0.42f, 0f), bench + new Vector3(1.2f, 0.42f, 0f), 0.42f, 0.08f, Vector3.up);
        r.Rest(bench + Vector3.up * 0.46f, 0f, RestPose.Seat, 2);
        foreach (float s in new[] { -0.9f, 0.9f }) HomeParts.Stone(r, bench + new Vector3(s, 0.1f, 0f), new Vector3(0.24f, 0.27f, 0.22f), 30f, 81, CityLooks.Coral);
        var house = plan.huts[HomeVillageData.Boatwright];
        var low = house.World(new Vector2(-1.6f, -0.9f));
        var high = house.World(new Vector2(1.5f, -0.9f));
        Vector2 a = L(low), b = L(high);
        if (Out(HomeStorm.Hammocks, 0, 1)) Hammock(r, new Vector3(a.x, house.floor - 0.35f, a.y), new Vector3(b.x, house.floor - 0.35f, b.y), CityLooks.Indigo);
        if (Out(HomeStorm.Hammocks, 0, 1)) Hammock(r, G(24.8f, 8.1f, 1.7f), G(28.6f, 10.6f, 1.7f), CityLooks.Saffron);
        HomeParts.Bar(r, CityLooks.Drift, G(24.8f, 8.1f, -0.3f), G(24.7f, 8f, 2f), 0.15f);
        HomeParts.Bar(r, CityLooks.Drift, G(28.6f, 10.6f, -0.3f), G(28.7f, 10.7f, 2f), 0.15f);
        Post(r, G(-3.9f, 8.9f), 2.3f, new Vector3(0.3f, 0f, -1f), 15);
        Post(r, G(7.6f, 6.6f), 2.3f, new Vector3(-1f, 0f, -0.4f), 16);
        Post(r, G(9.4f, -19.2f), 2.2f, new Vector3(0.5f, 0f, 1f), 17);
        Post(r, G(13.2f, 27.6f), 2.3f, new Vector3(1f, 0f, 0.3f), 18);
    }

    public static KitRecipe LidOver(Vector3 at)
    {
        var r = new KitRecipe("plain", "the fire's lid", BuildingRole.Street, true, 0f, 0f, 1);
        Lidded(r, at);
        return r;
    }

    static void Lidded(KitRecipe r, Vector3 at)
    {
        r.Add(SolidShape.Dome, CityLooks.Ember, at + Vector3.up * 0.08f, new Vector3(1.22f, 0.3f, 1.22f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.Ember, at + Vector3.up * 0.3f, Vector3.one * 0.3f, Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Clay, at + Vector3.up * 0.47f, new Vector3(1.84f, 0.07f, 1.84f), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.Clay, at + Vector3.up * 0.49f, new Vector3(1.72f, 0.36f, 1.72f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.Soot, at + Vector3.up * 0.835f, new Vector3(0.34f, 0.04f, 0.34f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, at + new Vector3(s * 0.2f, 0.8f, 0f), at + new Vector3(s * 0.2f, 1f, 0f), 0.06f);
        HomeParts.Bar(r, CityLooks.TreeBark, at + new Vector3(-0.3f, 1f, 0f), at + new Vector3(0.3f, 1f, 0f), 0.07f);
    }

    void Covered(KitRecipe r, Vector3 at)
    {
        r.Add(SolidShape.Dome, CityLooks.OldCoral, at + Vector3.up * 0.06f, new Vector3(1.5f, 0.62f, 1.5f), Quaternion.identity);
        for (int k = 0; k < 7; k++) HomeParts.Stone(r, at + HomeParts.Way(51f * k) * 0.42f + Vector3.up * 0.24f, new Vector3(0.2f, 0.12f, 0.17f), 40f * k, 860 + k, CityLooks.OldCoral);
    }

    static string BandOf(int boat) => boat is HomeStorm.Saffron or HomeStorm.Young or HomeStorm.InYard ? CityLooks.Saffron : boat is HomeStorm.Red or HomeStorm.InShed ? CityLooks.FlameDeep : CityLooks.Indigo;

    void StormBoats()
    {
        var boats = HomeStormBoats.Of(plan);
        for (int boat = 0; boat < boats.Ways.Count; boat++)
        {
            var now = boats.At(storm, boat);
            float lng = boats.Ways[boat].lng;
            var r = New("a boat before the storm " + boat);
            var c = new KitRecipe("plain", "canoe", BuildingRole.Street, true, 0f, 0f, 1);
            bool afloat = boat is HomeStorm.Saffron or HomeStorm.Red && now.rigged;
            HomeParts.Canoe(c, Vector3.zero, 0f, lng, 31 + boat, BandOf(boat), afloat, afloat || boat is HomeStorm.Outrigger or HomeStorm.Young && now.rigged, now.roll);
            var way = HomeParts.Way(now.turn);
            Vector3 Stands(float s) => new(now.at.x + way.x * lng * s, 0f, now.at.y + way.z * lng * s);
            float High(Vector3 p) => Mathf.Max(-0.2f, H(p.x, p.z));
            float bow = High(Stands(0.4f)), stern = High(Stands(-0.4f)), kept = boat == HomeStorm.InYard ? Mathf.Lerp(0.5f, 0f, now.roll / 90f) : boat == HomeStorm.InShed ? 0.28f : 0.02f;
            float lifts = 0.62f * Mathf.Sin(Mathf.PI * 0.5f * now.roll / 180f) + kept;
            var tilt = Quaternion.Euler(Mathf.Atan2(stern - bow, lng * 0.8f) * Mathf.Rad2Deg, 0f, 0f);
            Tilted(r, c, new Vector3(now.at.x, (bow + stern) * 0.5f + lifts, now.at.y), Quaternion.Euler(0f, now.turn, 0f) * tilt);
            foreach (var g in c.grown)
            {
                var into = new Grown(r).Of(g.look);
                int first = into.vertices.Count;
                var by = Quaternion.Euler(0f, now.turn, 0f) * tilt;
                foreach (var p in g.vertices) into.vertices.Add(new Vector3(now.at.x, (bow + stern) * 0.5f + lifts, now.at.y) + by * p);
                foreach (var n in g.normals) into.normals.Add(by * n);
                foreach (int i in g.triangles) into.triangles.Add(first + i);
            }
            if (now.tied) Tied(r, Stands, way, now.roll > 90f ? 0.72f : 0.85f + kept, boat);
            if (now.moves && now.roll <= 0f)
            {
                var ahead = boats.Lead(boat, now) - now.at;
                var from = new Vector3(now.at.x, (bow + stern) * 0.5f + 0.75f, now.at.y) + new Vector3(ahead.x, 0f, ahead.y).normalized * (lng * 0.5f);
                var hands = new Vector3(now.at.x + ahead.x, High(new Vector3(now.at.x + ahead.x, 0f, now.at.y + ahead.y)) + 1.25f, now.at.y + ahead.y);
                HomeParts.Bar(r, CityLooks.Rope, from, hands, 0.035f, SolidShape.Box);
            }
        }
    }

    void Tied(KitRecipe r, Func<float, Vector3> stands, Vector3 way, float high, int boat)
    {
        var side = new Vector3(way.z, 0f, -way.x);
        foreach (float s in new[] { -0.24f, 0.05f, 0.3f })
        {
            var on = stands(s);
            float g = H(on.x, on.z);
            var top = new Vector3(on.x, g + high, on.z);
            foreach (float e in new[] { -1f, 1f })
            {
                var foot = on + side * (e * 0.95f);
                foot.y = H(foot.x, foot.z) + 0.1f;
                var shoulder = top + side * (e * 0.36f) - Vector3.up * 0.12f;
                HomeParts.Bar(r, CityLooks.Rope, top, shoulder, 0.045f, SolidShape.Box);
                HomeParts.Bar(r, CityLooks.Rope, shoulder, foot, 0.045f, SolidShape.Box);
                HomeParts.Stone(r, foot, new Vector3(0.3f, 0.22f, 0.26f), 70f * s, 870 + boat * 7 + (int)e, CityLooks.OldCoral);
            }
        }
    }

    public const float SailSpan = 66f, SailOut = 18f, SailTop = HomeFlameTree.High + 3.4f, SailFoot = 8.6f, SailOver = 2.2f, SailRests = 1.35f, SailFalls = 0.72f;
    public const int SailAcross = 15, SailDown = 12;

    static List<HomeFlameTree.Clump> crown;

    static float Lumps(Vector2 at, float y)
    {
        crown ??= HomeFlameTree.Crown();
        foreach (var c in crown)
        {
            float d = (at - new Vector2(c.at.x, c.at.z)).magnitude / (c.size.x * SailRests);
            if (d < 1f) y = Mathf.Max(y, c.at.y + c.size.y * SailRests * Mathf.Sqrt(1f - d * d) + 0.35f);
        }
        return y;
    }

    static float Edge(Vector2 way)
    {
        crown ??= HomeFlameTree.Crown();
        float reach = SailOut;
        foreach (var c in crown)
        {
            var at = new Vector2(c.at.x, c.at.z);
            float beside = Mathf.Abs(at.x * way.y - at.y * way.x), round = c.size.x * SailRests;
            if (beside < round) reach = Mathf.Max(reach, Vector2.Dot(at, way) + Mathf.Sqrt(round * round - beside * beside));
        }
        return reach;
    }

    public static Vector3 OnSail(float across, float down)
    {
        var way = HomeParts.Way(across * SailSpan);
        float edge = Edge(new Vector2(way.x, way.z)), out_ = edge * Mathf.Min(1f, down / SailFalls), fall = Mathf.Max(0f, down - SailFalls) / (1f - SailFalls);
        float crown = HomeFlameTree.CrownAt(Mathf.Min(out_, HomeFlameTree.Spread)) + SailOver, taut = Mathf.Lerp(SailTop, HomeFlameTree.CrownAt(HomeFlameTree.Spread) + SailOver, out_ / edge);
        float y = Mathf.Max(crown, taut) + 0.25f * Mathf.Sin(across * 9f + down * 5f) * down;
        y = Lumps(new Vector2(0.4f + way.x * out_, 0.2f + way.z * out_), y);
        return new Vector3(0.4f, 0f, 0.2f) + way * (out_ + 0.5f * fall) + Vector3.up * (Mathf.Lerp(y, SailFoot + 1.6f * across * across, fall) + 0.5f * fall * Mathf.Sin(across * 7f));
    }

    public static string SailLook(int across, int down) => across / 3 % 2 == 0 ? CityLooks.Coral : CityLooks.HomeDark;

    void StormSail(Func<int, int, string> look)
    {
        float raised = storm.Raised;
        if (raised <= 0.01f) return;
        var r = New("the storm sail");
        var g = new Grown(r);
        var foot = G(Tree.x, Tree.y);
        Vector3 P(int i, int j) => foot + OnSail(2f * i / SailAcross - 1f, raised * j / SailDown);
        for (int i = 0; i < SailAcross; i++)
        {
            int own = i;
            for (int j = 0; j < SailDown; j++)
            {
                int row = j;
                g.Leaf(1, 1, (a, b) => P(own + a, row + b), look(i, j));
            }
        }
        for (int i = 0; i < SailAcross; i++) HomeParts.Bar(r, CityLooks.Rope, P(i, SailDown), P(i + 1, SailDown), 0.12f);
        foreach (int e in new[] { 0, SailAcross })
            for (int j = 0; j < SailDown; j++) HomeParts.Bar(r, CityLooks.Rope, P(e, j), P(e, j + 1), 0.08f, SolidShape.Box);
        if (raised < 1f)
        {
            HomeParts.Bar(r, CityLooks.Rope, foot + new Vector3(0.4f, SailTop, 0.2f), G(-5.6f, -9.2f, 1.3f), 0.05f, SolidShape.Box);
            HomeParts.Bar(r, CityLooks.Rope, P(0, SailDown), G(-10.6f, -9f, 1.2f), 0.05f, SolidShape.Box);
            return;
        }
        foreach (int i in new[] { 0, SailAcross / 2, SailAcross })
        {
            var from = P(i, SailDown);
            HomeParts.Bar(r, CityLooks.Rope, from, G(from.x * 1.06f + 0.4f, from.z + 1.2f, 0.1f), 0.06f, SolidShape.Box);
        }
    }

    void Fallen()
    {
        if (storm.Fallen <= 0f) return;
        var r = New("what the wind left");
        var g = new Grown(r);
        const int many = 96;
        for (int k = 0; k < many; k++)
        {
            if (!storm.Gone(HomeStorm.Litter, k, many)) continue;
            float wide = k % 2 == 0 ? 11f : 24f, u = Mathf.Lerp(-wide, wide, U(k, 8601)), v = Mathf.Lerp(k % 2 == 0 ? -4f : -10f, 31f, U(k, 8603));
            if (Mathf.Abs(u) < 0.6f || new Vector2(u, v).magnitude < 1.6f || plan.huts.Exists(h => h.Outside(site.At(u, v)) < 0.8f)) continue;
            Frond(r, g, (t, w) => G(u + HomeParts.Way(360f * U(k, 8605)).x * t * 2.9f + HomeParts.Way(360f * U(k, 8605) + 90f).x * w * 1.3f, v + HomeParts.Way(360f * U(k, 8605)).z * t * 2.9f + HomeParts.Way(360f * U(k, 8605) + 90f).z * w * 1.3f, 0.07f + 0.1f * Mathf.Abs(w)), k);
        }
        for (int k = 0; k < 46; k++)
        {
            if (!storm.Gone(HomeStorm.Litter, k, 60)) continue;
            float u = Mathf.Lerp(-20f, 27f, k / 45f), v = 34f;
            while (H(u, v) < 2.15f && v > 12f) v -= 0.25f;
            var at = G(u, v + 0.6f * U(k, 8611), 0.05f);
            HomeParts.Bar(r, k % 3 == 0 ? CityLooks.Drift : k % 3 == 1 ? CityLooks.HomeDark : CityLooks.LeafDeep, at, at + HomeParts.Way(70f + 50f * U(k, 8613)) * (0.5f + 0.9f * U(k, 8615)), k % 3 == 0 ? 0.13f : 0.07f);
            if (k % 5 == 2) HomeParts.Coconuts(r, at, 2, 900 + k);
        }
        if (storm.After > 90f) return;
        var kite = G(5.4f, 8.6f, 0.12f);
        g.Leaf(1, 1, (i, j) => kite + new Vector3((i + j - 1) * 0.55f, 0.05f * i, (i - j) * 0.6f), CityLooks.Indigo);
        for (int k = 0; k < 5; k++) StiltParts.Slat(r, CityLooks.Saffron, kite + new Vector3(0.3f + 0.3f * k, 0f, 0.5f), kite + new Vector3(0.5f + 0.3f * k, 0f, 0.6f), 0.12f, 0.02f, Vector3.up);
    }

    public static void Frond(KitRecipe r, Grown g, Func<float, float, Vector3> on, int seed)
    {
        string look = U(seed, 8621) < 0.6f ? CityLooks.Leaf : CityLooks.LeafLight;
        for (int k = 0; k < 4; k++) HomeParts.Bar(r, CityLooks.LeafLight, on(k / 4f, 0f), on((k + 1) / 4f, 0f), 0.05f, SolidShape.Box);
        for (int k = 0; k < 11; k++)
            foreach (float e in new[] { -1f, 1f })
            {
                float t = 0.1f + 0.08f * k, wide = 0.62f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.8f)) + 0.08f;
                Vector3 a = on(t, 0f), b = on(t + 0.078f, 0f), tip = on(Mathf.Min(1.05f, t + 0.17f), e * wide);
                HomeParts.Face(g.Of(look), a, b, tip, Vector3.up);
            }
    }

}
