using UnityEngine;

// What stands on the open decks of the ship made as a home (ShipMade) as she is lived in: casks, the bench of buckets, coils, the galley's smoke pipe, tubs, washing on a line, a bench, a net, the bumpers over her side; and what is lashed there on the last night: the coop, the home fire's coals, the village's bell, seedlings, bundles, a cradle, a loom and paper lamps.
public static class ShipMadeOnDeck
{
    const string Board = CityLooks.ShipBoard, Oak = CityLooks.ShipOak, Pale = CityLooks.ShipOakPale, Cream = CityLooks.ShipCream, Orange = CityLooks.BillOrange, Iron = CityLooks.Soot, Copper = CityLooks.Copper, Rope = CityLooks.Rope;
    const float Main = ShipPlan.MainDeck;

    public static void Lay(ShipWright w, ShipDress d)
    {
        foreach (var k in ShipMade.Keepsakes) if (d.Has(k.gift) && !ShipMadeThings.Indoors(k.gift)) ShipMadeKeepsakes.Hang(w, k.gift);
        foreach (float s in new[] { -1f, 1f })
        {
            w.Cask(new Vector3(s * 2.28f, Main, 7.98f), 0.86f, 0.29f, false, 0f, Oak, CityLooks.Woad);
            if (s > 0f || d.Worn) w.Cask(new Vector3(s * 0.98f, Main, 8.02f), 0.8f, 0.27f, false, 0f, Pale);
        }
        w.Box(Oak, new Vector3(0f, Main + 0.42f, 6.1f), new Vector3(1.15f, 0.05f, 0.24f));
        foreach (float x in new[] { -0.5f, 0.5f }) w.Box(Oak, new Vector3(x, Main + 0.2f, 6.1f), new Vector3(0.05f, 0.4f, 0.2f));
        for (int k = 0; k < 4; k++)
        {
            var foot = new Vector3(-0.42f + 0.28f * k, Main + 0.45f, 6.1f);
            w.g.Tube(new[] { foot, foot + Vector3.up * 0.2f }, t => 0.085f + 0.025f * t, 8, (_, _) => k % 2 == 0 ? Oak : Pale, null, false);
            w.g.Tube(new[] { foot + Vector3.up * 0.12f, foot + Vector3.up * 0.125f }, _ => 0.095f, 8, (_, _) => Orange);
        }
        w.Coil(new Vector3(-2.8f, Main, 5.95f), 0.28f, 5);
        w.Coil(new Vector3(2.78f, Main, 5.75f), 0.28f, 4);
        w.Coil(new Vector3(2.75f, Main, -0.6f), 0.33f, 3);
        Smoke(w);
        if (!d.Worn) return;
        for (int k = 0; k < 3; k++) ShipMadeThings.Tub(w, new Vector3(-1.25f - 0.42f * k, ShipPlan.ForeDeck, 8.75f), 0.16f, 0.34f, k);
        RigShapes.Bunting(w.g, new Vector3(-3.1f, 1.7f, -5.6f), new Vector3(-0.35f, 3.4f, -5.25f), 0.25f, 4);
        Line(w, new Vector3(3.1f, 2.45f, 4.1f), new Vector3(0.35f, 2.65f, 6.5f), d.age == ShipAge.LastNight ? 7 : 5);
        w.Box(Board, new Vector3(-2.95f, Main + 0.42f, -2.9f), new Vector3(0.34f, 0.05f, 1.7f));
        foreach (float z in new[] { -3.6f, -2.2f }) w.Box(Oak, new Vector3(-2.95f, Main + 0.2f, z), new Vector3(0.3f, 0.4f, 0.06f));
        ShipMadeThings.Basket(w, new Vector3(-2.95f, Main + 0.445f, -3.45f), 0.24f, 0.17f, CityLooks.OldRed);
        ShipMadeThings.Mug(w, new Vector3(-2.9f, Main + 0.445f, -2.3f), Cream);
        w.NetHeap(new Vector3(2.55f, Main, -3.68f), 0.5f, 0.48f, 0.35f, CityLooks.Net);
        Bumper(w, new Vector3(-(ShipParts.Half(-6f) + 0.16f), -0.75f, -6f), new Vector3(-ShipParts.Half(-6f), 0.3f, -6f));
        Bumper(w, new Vector3(-(ShipParts.Half(6f) + 0.16f), -0.8f, 6f), new Vector3(-ShipParts.Half(6f), 0.3f, 6f));
        if (d.age == ShipAge.LastNight) LastNightOnDeck(w);
    }

    static void Bumper(ShipWright w, Vector3 at, Vector3 hung)
    {
        const int parts = 12;
        w.g.Sheet(parts, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / parts, b = 2f * Mathf.PI * j / 5f, q = 0.3f + 0.1f * Mathf.Cos(b);
            return at + new Vector3(0.1f * Mathf.Sin(b), Mathf.Sin(a) * q, Mathf.Cos(a) * q);
        }, (i, _) => i % 2 == 0 ? Rope : CityLooks.OldRope, true);
        w.Rope(hung, at + Vector3.up * 0.3f, 0f, 0.05f);
    }

    static void Smoke(ShipWright w)
    {
        var foot = new Vector3(ShipMadeRooms.Galley.x - 0.05f, Main, ShipMadeRooms.Galley.z);
        w.Spar(Iron, new[] { foot, foot + Vector3.up * 2.2f, foot + Vector3.up * 3.95f }, _ => 0.12f, 9, false);
        w.g.Tube(new[] { foot + Vector3.up * 3.9f, foot + Vector3.up * 3.95f, foot + Vector3.up * 4.12f, foot + Vector3.up * 4.3f }, t => t < 0.2f ? 0.13f : t < 0.9f ? 0.2f - 0.02f * t : 0.02f, 9, (_, _) => Copper);
        w.Band(foot + Vector3.up * 0.05f, Vector3.up, 0.15f, 0.035f, 1);
    }

    static void Line(ShipWright w, Vector3 a, Vector3 b, int n)
    {
        w.Rope(a, b, 0.22f, 0.018f, 6);
        string[] looks = { CityLooks.Linen, CityLooks.Woad, CityLooks.Russet, CityLooks.OldSail, CityLooks.Herb, CityLooks.Linen, CityLooks.TanSail };
        for (int k = 0; k < n; k++)
        {
            float t0 = 0.08f + 0.88f * k / n, t1 = t0 + 0.62f / n;
            Vector3 P(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (0.88f * t * (1f - t));
            RigShapes.Cloth(w.g, P(t0), P(t1), 0.4f + 0.3f * ShipWright.U(k, 95), k, looks[k % looks.Length]);
        }
    }

    static void LastNightOnDeck(ShipWright w)
    {
        ShipMadeThings.Coop(w, new Vector3(-2.6f, Main, 0.95f), 90f);
        ShipMadeThings.Coals(w, new Vector3(0f, Main, 2.15f));
        foreach (float s in new[] { -1f, 1f }) w.Timber(Oak, new Vector3(s * 0.95f, Main, 5.1f), new Vector3(s * 0.18f, Main + 2.5f, 5.1f), 0.12f, 0.12f, Vector3.forward);
        w.Timber(Oak, new Vector3(0f, Main + 2.42f, 4.85f), new Vector3(0f, Main + 2.42f, 5.35f), 0.12f, 0.12f, Vector3.up);
        ShipMadeThings.Bell(w, new Vector3(0f, Main + 2.32f, 5.1f), 0.36f, Copper);
        w.Rope(new Vector3(0f, Main + 1.4f, 5.1f), new Vector3(0.05f, Main + 0.75f, 5.12f), 0f, 0.03f);
        ShipMadeThings.Tub(w, new Vector3(2.6f, Main, 0.6f), 0.3f, 1.5f, 5);
        ShipMadeThings.Tub(w, new Vector3(2.7f, Main, 3.6f), 0.26f, 1.15f, 9);
        for (int k = 0; k < 4; k++) ShipMadeThings.Seedlings(w, new Vector3(2.55f, Main + (k % 2) * 0.32f, -2.15f - 0.62f * (k / 2)), 0.5f, 0.55f, 0f, 0.17f, k);
        w.Box(Board, new Vector3(2.55f, Main + 0.3f, -2.46f), new Vector3(0.6f, 0.03f, 1.3f));
        string[] cloths = { CityLooks.Russet, CityLooks.Woad, CityLooks.OldSail, CityLooks.TanSail, CityLooks.Herb, CityLooks.Linen };
        int n = 0;
        foreach (var (x, z, s) in new[] { (-2.75f, 3.4f, 0.36f), (-2.8f, 3.9f, 0.32f), (-2.35f, 3.62f, 0.3f), (-2.7f, 6.55f, 0.36f), (-2.6f, 7.1f, 0.3f), (2.7f, 6.4f, 0.42f), (2.45f, 6.95f, 0.33f), (2.8f, 1.35f, 0.33f), (-2.1f, -5.6f, 0.36f), (-2.2f, -5.1f, 0.3f) }) ShipMadeThings.Bundle(w, new Vector3(x, Main, z), s, cloths[n % 6], 37f * n++);
        ShipMadeThings.Chest(w, new Vector3(-2.95f, Main, -0.42f), 90f, CityLooks.WhiteBoard);
        ShipMadeThings.Cradle(w, new Vector3(0.95f, Main, 2.95f), 70f);
        ShipMadeThings.Loom(w, new Vector3(-1.0f, ShipPlan.WheelDeck, -9.1f), 180f);
        foreach (float s in new[] { -1f, 1f }) for (int k = 0; k < 3; k++) w.Paper(new Vector3(s * (0.9f + 0.75f * k), 1.9f - 0.1f * k, ShipPlan.Forecastle - 0.3f), 0.1f, 0.1f);
        w.Rope(new Vector3(-0.35f, 2.35f, 0.75f), new Vector3(-0.3f, 2.35f, 6.75f), 0.35f, 0.02f, 8);
        w.Rope(new Vector3(0f, 2.35f, -5.25f), new Vector3(0f, 2.35f, 0.75f), 0.35f, 0.02f, 8);
        for (int k = 0; k < 5; k++)
        {
            float t = (k + 0.5f) / 5f;
            w.Paper(new Vector3(-0.35f, 2.35f - 1.4f * t * (1f - t), 0.75f + 6f * t), 0.05f, 0.095f);
            w.Paper(new Vector3(0f, 2.35f - 1.4f * t * (1f - t), -5.25f + 6f * t), 0.05f, 0.095f);
        }
    }
}
