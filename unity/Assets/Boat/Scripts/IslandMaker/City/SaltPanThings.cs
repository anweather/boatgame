using UnityEngine;
using static SaltCityParts;

// What stands on a dike where nobody lives and the pans are worked (docs/design/cities/salt/days.md: raked at dawn and again at dusk): the raker's hut of salt block under a saltbush roof, open to the pan; the windpump, a wheel of cloth sails on a palm tower that lifts the tide into the first bed; a sluice in the dike with its board and handle; rakes on their rail; and the day's salt heaped with the board that smooths it.
public static class SaltPanThings
{
    static readonly string[] sails = { CityLooks.Linen, Pink };

    public static void Hut(KitRecipe r)
    {
        const float w = 2.8f, d = 2.4f, high = 1.95f, thick = 0.32f, side = 0.16f, front = 0.25f;
        Vector3 P(float x, float y, float z) => new(side + x, y, front + z);
        KitBuildings.Slab(r, KitPart.Footing, Block, P(0f, 0f, 0f), P(w, 0.1f, d));
        KitParts.Wall(r, Block, null, null, P(0.1f, 0.1f, d - thick - 0.1f), true, w - 0.2f, high + 0.35f, thick, 0f);
        foreach (float x in new[] { 0.1f, w - thick - 0.1f }) KitBuildings.Slab(r, KitPart.Wall, Block, P(x, 0.1f, 0.55f), P(x + thick, high + 0.1f, d - thick - 0.1f));
        foreach (float x in new[] { 0.2f, w - 0.2f }) KitParts.Post(r, Palm, P(x, 0.1f, 0.18f), high - 0.15f, 0.12f);
        r.Begin(KitPart.Panel, Bush);
        r.Add(SolidShape.Box, Bush, P(w * 0.5f, high + 0.26f, d * 0.5f), new Vector3(w + 0.3f, 0.12f, d + 0.45f), Quaternion.Euler(-9f, 0f, 0f));
        for (int k = 0; k < 4; k++) ChalkParts.Bar(r, Palm, P(0.25f + k * (w - 0.5f) / 3f, high + 0.02f, -0.12f), P(0.25f + k * (w - 0.5f) / 3f, high + 0.44f, d + 0.12f), 0.07f);
        KitBuildings.Slab(r, KitPart.Panel, Palm, P(0.5f, 0.5f, d - thick - 0.55f), P(w - 0.5f, 0.56f, d - thick - 0.12f));
        KitBuildings.Slab(r, KitPart.Footing, Block, P(0.7f, 0.1f, d - thick - 0.5f), P(w - 0.7f, 0.5f, d - thick - 0.16f));
        var g = new Grown(r) { shown = GrownShown.Whole };
        SmallThings.Jar(g, P(0.62f, 0.1f, 0.85f), 0.34f, 0.5f, Pillar, Palm);
        SmallThings.Basket(g, P(w - 0.68f, 0.1f, 0.9f), 0.44f, 0.3f, Bush, Palm, Sand);
        Rake(r, P(w + 0.12f, 0f, 0.75f), P(w - 0.02f, 2.1f, 1.05f));
        Rake(r, P(w + 0.16f, 0f, 1.35f), P(w - 0.02f, 2f, 1.45f));
    }

    static void Rake(KitRecipe r, Vector3 foot, Vector3 head)
    {
        ChalkParts.Bar(r, Palm, foot, head, 0.045f);
        ChalkParts.Slat(r, Palm, head + new Vector3(0f, 0f, -0.36f), head + new Vector3(0f, 0f, 0.36f), 0.13f, 0.03f, Vector3.up);
    }

    static float BetweenSpars(float off) => Mathf.Cos(Mathf.PI / 6f) / Mathf.Cos(Mathf.PI / 6f - off);

    public static void Windpump(KitRecipe r)
    {
        const float high = 4.3f, spread = 0.95f, top = 0.22f, reach = 1.55f, turn = 0.62f;
        var mid = new Vector3(1.65f, 0f, 1.2f);
        r.Begin(KitPart.Post, Palm);
        for (int k = 0; k < 4; k++)
        {
            Vector3 way = new(k is 0 or 3 ? -1f : 1f, 0f, k < 2 ? -1f : 1f), next = new(k < 2 ? 1f : -1f, 0f, k is 0 or 3 ? -1f : 1f);
            ChalkParts.Bar(r, Palm, mid + way * spread, mid + way * top + Vector3.up * high, 0.12f);
            foreach (float t in new[] { 0.3f, 0.64f }) ChalkParts.Bar(r, Palm, Vector3.Lerp(mid + way * spread, mid + way * top + Vector3.up * high, t), Vector3.Lerp(mid + next * spread, mid + next * top + Vector3.up * high, t), 0.06f);
        }
        var hub = mid + new Vector3(0f, high + 0.05f, -0.62f);
        ChalkParts.Bar(r, Palm, hub, mid + new Vector3(0f, high + 0.05f, 0.9f), 0.15f);
        float turned = 0.4f + r.seed % 7 * 0.13f;
        var g = new Grown(r);
        for (int k = 0; k < 6; k++)
        {
            float a = turned + k * Mathf.PI / 3f, b = a + turn;
            Vector3 one = new(Mathf.Cos(a), Mathf.Sin(a), 0f), two = new(Mathf.Cos(b), Mathf.Sin(b), 0f);
            ChalkParts.Bar(r, Palm, hub, hub + one * reach, 0.05f);
            g.Leaf(3, 3, (i, j) => hub + Vector3.Lerp(one, two, j / 3f * (0.35f + 0.65f * (i / 3f))) * ((0.3f + (reach - 0.32f) * i / 3f) * BetweenSpars(turn * j / 3f * (0.35f + 0.65f * (i / 3f)))) + Vector3.back * (0.14f * Mathf.Sin(Mathf.PI * j / 3f) + 0.03f), sails[k % 2]);
        }
        ChalkParts.Slat(r, Palm, mid + new Vector3(0f, high + 0.05f, 0.9f), mid + new Vector3(0f, high + 0.15f, 1.7f), 0.5f, 0.03f, Vector3.right);
        ChalkParts.Bar(r, Palm, mid + new Vector3(0f, high, 0f), mid + new Vector3(0f, 0.2f, 0f), 0.05f);
        KitParts.Wall(r, Block, null, null, mid + new Vector3(-0.45f, 0f, -0.35f), true, 0.9f, 0.55f, 0.7f, 0f);
        ChalkParts.Slat(r, Palm, mid + new Vector3(0f, 0.6f, 0.2f), mid + new Vector3(0f, 0.42f, 1.5f), 0.3f, 0.06f, Vector3.up);
    }

    public static void Sluice(KitRecipe r)
    {
        const float dike = 0.4f;
        r.sunk = dike;
        foreach (float x in new[] { 0.12f, 1.38f })
        {
            KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(x - 0.12f, 0f, 0f), new Vector3(x + 0.12f, dike + 0.55f, 0.8f));
            KitParts.Post(r, Palm, new Vector3(x, dike, 0.4f), 1.5f, 0.12f);
        }
        KitParts.Beam(r, Palm, new Vector3(0f, dike + 1.5f, 0.4f), new Vector3(1.5f, dike + 1.5f, 0.4f), 0.12f);
        KitParts.Plank(r, Palm, new Vector3(0.24f, dike - 0.3f, 0.36f), new Vector3(1.26f, dike + 0.72f, 0.42f));
        KitParts.Plank(r, Palm, new Vector3(0.68f, dike + 0.6f, 0.36f), new Vector3(0.82f, dike + 1.85f, 0.42f));
        KitParts.Beam(r, Palm, new Vector3(0.5f, dike + 1.8f, 0.39f), new Vector3(1f, dike + 1.8f, 0.39f), 0.06f);
    }

    public static void RakeRail(KitRecipe r)
    {
        foreach (float x in new[] { 0.1f, 2.1f }) KitParts.Post(r, Palm, new Vector3(x, 0f, 0.5f), 1.25f, 0.1f);
        KitParts.Beam(r, Palm, new Vector3(0f, 1.2f, 0.5f), new Vector3(2.2f, 1.2f, 0.5f), 0.08f);
        for (int k = 0; k < 4; k++)
        {
            float x = 0.35f + 0.5f * k, own = Seeded.Unit(r.seed, k, 1822);
            Vector3 foot = new(x + 0.1f * own, 0f, 0.08f), head = new(x, 1.75f + 0.2f * own, 0.62f);
            ChalkParts.Bar(r, Palm, foot, head, 0.045f);
            ChalkParts.Slat(r, Palm, head + new Vector3(-0.3f, 0f, 0f), head + new Vector3(0.3f, 0f, 0f), 0.13f, 0.03f, Vector3.forward);
        }
    }

    public static void Heap(KitRecipe r)
    {
        r.Begin(KitPart.Tub, Sand);
        float big = 1.25f + 0.2f * Seeded.Unit(r.seed, 1, 1823);
        r.Add(SolidShape.Cone, Sand, new Vector3(0.75f, big * 0.3f, 0.7f), new Vector3(big, big * 0.6f, big), Quaternion.identity);
        r.Add(SolidShape.Cone, Sand, new Vector3(1.85f, big * 0.24f, 0.75f), new Vector3(big * 0.8f, big * 0.48f, big * 0.8f), Quaternion.identity);
        ChalkParts.Bar(r, Palm, new Vector3(1.05f, 0f, 0.1f), new Vector3(1f, 1.5f, 0.62f), 0.045f);
        ChalkParts.Slat(r, Palm, new Vector3(1.05f, 0f, 0.1f), new Vector3(1.05f, 0.34f, 0.2f), 0.3f, 0.03f, Vector3.forward);
    }
}
