using UnityEngine;
using static RookeryKit;

// The cliff city's furniture and what stands along its galleries (RookeryKit).
public static class RookeryFurniture
{
    internal static void Gallery(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, deck = 1.5f;
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, d - 0.3f), new Vector3(w, 4f, d));
        for (float x = 0.5f; x < w; x += 2.5f)
        {
            KitParts.Post(r, Scrub, new Vector3(x, 0f, 0.3f), deck, 0.12f);
            KitParts.Beam(r, Scrub, new Vector3(x, deck - 0.6f, d - 0.3f), new Vector3(x, deck, 0.3f), 0.08f);
        }
        KitParts.Decking(r, Scrub, new Vector3(0f, deck, 0.1f), w, d - 0.4f, 0.06f, 0.3f, false);
        KitParts.Beam(r, Scrub, new Vector3(0.1f, deck + 1f, 0.15f), new Vector3(w - 0.1f, deck + 1f, 0.15f), 0.06f);
        r.Block(SolidShape.Box, Scrub, new Vector3(0f, deck - 0.2f, 0.1f), new Vector3(w, deck + 1f, d - 0.3f));
    }

    internal static void Stair(KitRecipe r)
    {
        KitParts.Stair(r, Basalt, Guano, new Vector3(0.4f, 0f, 0f), r.frontage - 0.8f, r.depth, 0f, r.depth * 0.45f, true);
        r.Block(SolidShape.Prism, Basalt, new Vector3(0.2f, 0f, 0f), new Vector3(r.frontage - 0.2f, r.depth * 0.45f, r.depth), 90f);
    }

    internal static void Seat(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, 0.6f), new Vector3(1.2f, 1.2f, 1f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.32f, 0f), new Vector3(1.2f, 0.45f, 0.6f));
        KitParts.Panel(r, Tussock, new Vector3(0.05f, 0.45f, 0.1f), new Vector3(1.15f, 0.5f, 0.55f));
        r.Rest(new Vector3(0.6f, 0.5f, 0.2f), 180f, RestPose.Edge, 2);
    }

    internal static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0f, 0f, 0.8f), new Vector3(2f, 1.7f, 1.1f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.36f, 0f), new Vector3(2f, 0.5f, 0.8f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 1.55f, 0.35f), new Vector3(2f, 1.7f, 0.8f));
        KitBuildings.Slab(r, KitPart.Floor, Feather, new Vector3(0.05f, 0.5f, 0.05f), new Vector3(1.95f, 0.66f, 0.78f));
        r.Rest(new Vector3(1f, 0.66f, 0.42f), 90f, true);
    }

    internal static void Table(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.35f, 0f, 0.6f), new Vector3(0.95f, 0.72f, 0.9f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.62f, 0f), new Vector3(1.3f, 0.74f, 0.9f));
        KitParts.Beam(r, Scrub, new Vector3(0.15f, 0f, 0.2f), new Vector3(0.15f, 0.62f, 0.15f), 0.05f);
    }

    internal static void Cleit(KitRecipe r)
    {
        for (int k = 0; k < 4; k++)
        {
            float y = k * 0.24f, o = k * 0.04f;
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.05f + o), new Vector3(1.15f - o, y + 0.2f, 0.2f + o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.8f - o), new Vector3(1.15f - o, y + 0.2f, 0.95f - o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(0.05f + o, y, 0.2f + o), new Vector3(0.2f + o, y + 0.2f, 0.8f - o));
            KitBuildings.Slab(r, KitPart.Wall, Basalt, new Vector3(1f - o, y, 0.2f + o), new Vector3(1.15f - o, y + 0.2f, 0.8f - o));
        }
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(0.45f, 0f, 0.04f), new Vector3(0.75f, 0.7f, 0.06f));
        r.Begin(KitPart.Pitch, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(0.6f, 1.08f, 0.5f), new Vector3(1.05f, 0.3f, 0.85f), Quaternion.identity);
    }

    internal static void Lamp(KitRecipe r)
    {
        KitBuildings.Legs(r, Scrub, 0.08f, 0.08f, 0.32f, 0.32f, 0.9f, 0.04f);
        r.Begin(KitPart.Tub, Basalt);
        r.Add(SolidShape.Dome, Basalt, new Vector3(0.2f, 0.98f, 0.2f), new Vector3(0.34f, 0.16f, 0.34f), Quaternion.Euler(180f, 0f, 0f));
    }

    internal static void Hearth(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Floor, Basalt, new Vector3(0.3f, 0f, 0.1f), new Vector3(1.1f, 0.08f, 0.7f));
        r.Begin(KitPart.Footing, Basalt);
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * (0.1f + 0.8f * i / 5f);
            r.Add(SolidShape.Box, Basalt, new Vector3(0.7f - Mathf.Cos(a) * 0.55f, 0.28f, 0.35f + Mathf.Sin(a) * 0.5f), new Vector3(0.36f, 0.56f, 0.18f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
        }
        KitParts.Panel(r, Tussock, new Vector3(0.95f, 0.08f, 0.15f), new Vector3(1.25f, 0.3f, 0.4f));
    }

    internal static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.25f), new Vector3(0.55f, 2.25f, 1.2f));
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(1.76f, 0f, 0.3f), new Vector3(2f, 2.25f, 0.8f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.75f, 0.2f), new Vector3(2f, 0.88f, 0.9f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 2.25f, 0f), new Vector3(2f, 2.4f, 1.2f));
        KitParts.Tub(r, Scrub, new Vector3(0.85f, 0.88f, 0.5f), 0.4f, 0.2f);
        KitParts.Tub(r, Scrub, new Vector3(1.45f, 0.88f, 0.5f), 0.4f, 0.2f);
        r.Begin(KitPart.Panel, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.85f, 1.1f, 0.5f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
        r.Add(SolidShape.Dome, Egg, new Vector3(1.45f, 1.1f, 0.5f), new Vector3(0.32f, 0.1f, 0.32f), Quaternion.identity);
    }

    internal static void Windlass(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0f, 0f, 0.2f), new Vector3(0.35f, 0.8f, 0.8f));
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(1.25f, 0f, 0.2f), new Vector3(1.6f, 0.8f, 0.8f));
        KitParts.Beam(r, Scrub, new Vector3(0.1f, 0.7f, 0.5f), new Vector3(1.5f, 0.7f, 0.5f), 0.22f);
        KitParts.Lashing(r, new Vector3(0.8f, 0.7f, 0.5f), 0.24f, false);
    }

    internal static void Cistern(KitRecipe r) => KitParts.Wall(r, Basalt, null, null, new Vector3(0.1f, 0f, 0.1f), true, 1f, 0.7f, 1f, 0f);

    internal static void Rail(KitRecipe r)
    {
        KitParts.Post(r, Scrub, new Vector3(0.1f, 0f, 0.15f), 1f, 0.08f);
        KitParts.Post(r, Scrub, new Vector3(2.3f, 0f, 0.15f), 1f, 0.08f);
        KitParts.Beam(r, Scrub, new Vector3(0.05f, 1f, 0.15f), new Vector3(2.35f, 1f, 0.15f), 0.08f);
        r.Rest(new Vector3(1.2f, 1f, 0.15f), 0f, RestPose.Lean, 2);
    }

    internal static void Basket(KitRecipe r)
    {
        KitParts.Tub(r, Scrub, new Vector3(0.25f, 0f, 0.3f), 0.38f, 0.5f);
        r.Begin(KitPart.Panel, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.25f, 0.5f, 0.3f), new Vector3(0.3f, 0.08f, 0.3f), Quaternion.identity);
        KitParts.Arch(r, CityLooks.Rope, null, 0.08f, 0.42f, 0.3f, 0.02f, 0.5f, 0f, 0.3f, 0.02f);
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0.48f, 0.05f, 0.42f), new Vector3(0.22f, 0.1f, 0.22f), Quaternion.identity);
    }

    internal static void NestLedge(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Guano, new Vector3(0f, 0f, 0.3f), new Vector3(2f, 1.9f, 0.5f));
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 4; k++)
            {
                float x = 0.15f + k * 0.47f, y = 0.5f + row * 0.48f;
                KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(x, y, 0.05f), new Vector3(x + 0.35f, y + 0.05f, 0.3f));
                KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x + 0.05f, y + 0.05f, 0.29f), new Vector3(x + 0.3f, y + 0.3f, 0.3f));
            }
        r.Begin(KitPart.Panel, Tussock);
        r.Add(SolidShape.Dome, Tussock, new Vector3(0.32f, 1.51f, 0.17f), new Vector3(0.26f, 0.08f, 0.2f), Quaternion.identity);
    }

    internal static void SignPiece(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(0.05f, 0f, 0.1f), new Vector3(0.85f, 0.15f, 0.45f));
        r.Begin(KitPart.Panel, Basalt);
        r.Add(SolidShape.Box, Basalt, new Vector3(0.45f, 0.82f, 0.3f), new Vector3(0.7f, 1.3f, 0.14f), Quaternion.Euler(-9f, 0f, 0f));
        KitParts.Panel(r, Guano, new Vector3(0.18f, 0.7f, 0.2f), new Vector3(0.72f, 1.1f, 0.22f));
        r.Begin(KitPart.Tub, Egg);
        r.Add(SolidShape.Dome, Egg, new Vector3(0.45f, 1.53f, 0.3f), new Vector3(0.14f, 0.2f, 0.14f), Quaternion.identity);
    }
}
