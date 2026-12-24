using System.Collections.Generic;
using UnityEngine;
using static StiltThings;

// The one thing in a stilt quarter's home that is only theirs, on its shelf (Own), by the household's name: its form, its look and what it is, said in words for the study (owns).
public static class StiltOwnThings
{
    enum Form { Heron, Float, Stone, Tail, Drum, Mask, Plant, Boat, Bird, Bell, Coins, Doll, Cup, Eel, Star, Row }

    static readonly Dictionary<string, (Form form, string look, string said)> owns = new()
    {
        { "the stilt driver's", (Form.Drum, Tannin, "the drum the pile gang keeps time by, its skin worn pale in the middle") },
        { "the net maker's", (Form.Star, Shell, "a dried sea star as wide as a plate, found in the first net the net maker tied") },
        { "the old mark keeper's", (Form.Stone, CityLooks.Slate, "a stone from dry land, on a red cloth: a present from a captain, and the only stone in the lane") },
        { "the candle maker's", (Form.Heron, Wax, "a heron poured in wax, never lit") },
        { "the canoe builder's", (Form.Boat, Fresh, "a model of the first canoe built here, every plank of it right") },
        { "the ferry keeper's", (Form.Bell, Wax, "a brass bell off a ship that never came back for it") },
        { "the pot hauler's", (Form.Mask, Tannin, "the claw of a crab bigger than any since, nailed up as a face") },
        { "the hive climber's", (Form.Plant, CityLooks.Turf, "a green orchid in a pot, carried down from the canopy") },
        { "the weaver's", (Form.Bird, CityLooks.Woad, "a kingfisher sewn from the only blue cloth in the quarter") },
        { "the pole cutter's", (Form.Tail, Black, "a crocodile's tail, stuffed, over the door it once came to") },
        { "the crab smoker's", (Form.Cup, Shell, "one white cup from the grid, never drunk from") },
        { "the lamp keeper's", (Form.Star, Wax, "a star of candle ends, one for every lamp that went out") },
        { "the ropemaker's", (Form.Row, Rope, "a board with every knot the ropemaker knows, and one nobody else can untie") },
        { "the dyer's", (Form.Float, CityLooks.Woad, "a jar of blue the dyer has never got twice") },
        { "the basket maker's", (Form.Doll, Mat, "a family of straw people, one for each child, sitting in a row") },
        { "the shell burner's", (Form.Coins, Shell, "a great spiral shell that came whole out of the fire") },
        { "the paddle carver's", (Form.Eel, Mangrove, "an eel carved out of one root, as long as an arm") },
        { "the harbour keeper's", (Form.Boat, Tannin, "a chalk city ship in little, with a cloth sail") },
        { "the midwife's", (Form.Row, Shell, "a string of shells, one for every child caught in this quarter") },
        { "the eldest sister's", (Form.Float, StiltParts.Shell, "a net float of glass that drifted in from nobody knows where") },
        { "the second sister's", (Form.Drum, CityLooks.Madder, "a little drum the seven of them quarrel over") },
        { "the canoe mender's", (Form.Bird, Shell, "a tern carved from a broken paddle") },
        { "the youngest sister's", (Form.Doll, CityLooks.Madder, "a doll in a red skirt, on the window side where she can see the lane") },
        { "the widow's", (Form.Heron, Black, "the prow heron of a canoe that came home empty") },
        { "the bark cutter's", (Form.Mask, Mangrove, "a face cut in bark to keep the snakes off") },
        { "the netter's", (Form.Eel, Shell, "the jaw of an eel, wide as a door latch") },
        { "the inn", (Form.Row, Wax, "a row of cups left by captains, each with its ship's knot") },
        { "the fishmonger's", (Form.Tail, Shell, "the tail of a barramundi as long as the fishmonger") },
        { "the honey seller's", (Form.Coins, Wax, "the first comb of every year, in a row of ten") },
        { "the tanner's", (Form.Star, Tannin, "a boot from the terraced cone, tanned black, and nobody knows its other") },
        { "the crab seller's", (Form.Bell, Shell, "a shell horn that calls the pickers home") },
        { "the pilot's", (Form.Boat, Tannin, "the first ship the pilot brought in through the shoals, in little, her sail set") },
        { "the letter carver's", (Form.Row, CityLooks.Madder, "every letter there is on one board, and a round one of the carver's own") },
        { "the watch keeper's", (Form.Bell, Shell, "the horn that was blown the night of the great water") },
        { "the shipwright's", (Form.Eel, Fresh, "a plank shaving as long as a boat, never broken") },
        { "the gardener's", (Form.Plant, CityLooks.Turf, "a rose from the chalk city that has not flowered yet") },
        { "the net weaver's", (Form.Bird, Rope, "a gull knotted out of net twine") },
        { "the duck keeper's raft", (Form.Bird, CityLooks.Linen, "a white duck carved for a child who feared the real ones") },
        { "the smokers' long house", (Form.Mask, Black, "a face the smoke made on a board, which nobody painted") },
        { "the tanners' long house", (Form.Drum, Tannin, "the first hide the two crews tanned together, on a drum") },
        { "the first raft", (Form.Plant, CityLooks.Turf, "a mangrove seedling in a crab shell, floating with them") },
        { "the crab picker's raft", (Form.Coins, Shell, "a row of claws by size") },
        { "the old man's raft", (Form.Boat, Black, "the canoe he means to build, a hand long") },
        { "the wide raft", (Form.Drum, Black, "an upturned pot with six pairs of small hand marks") },
        { "the twins' raft", (Form.Doll, CityLooks.Linen, "two dolls tied together at the wrist") },
        { "the last raft", (Form.Float, Wax, "a bottle with a letter in it none of them can read") },
    };

    public static string Said(string name) => owns.TryGetValue(name, out var o) ? o.said : null;

    public static KitRecipe Own(string name, int seed)
    {
        if (!owns.TryGetValue(name, out var own)) return null;
        var (form, look, said) = own;
        var r = StiltThings.New("only theirs", 0.62f, 0.3f, seed);
        const float up = 1.28f;
        var c = V(0.31f, up, 0.16f);
        r.Box(Black, V(0.02f, up - 0.035f, 0.02f), V(0.6f, up, 0.3f));
        foreach (float x in new[] { 0.1f, 0.52f }) Bar(r, Mangrove, V(x, up - 0.22f, 0.29f), V(x, up - 0.03f, 0.06f), 0.035f);
        r.Box(CityLooks.Madder, V(0.12f, up, 0.03f), V(0.5f, up + 0.008f, 0.29f));
        r.Box(CityLooks.Madder, V(0.12f, up - 0.11f, 0.014f), V(0.5f, up + 0.008f, 0.022f));
        switch (form)
        {
            case Form.Heron: Heron(r, c, look); break;
            case Form.Float: Float(r, c, look, said); break;
            case Form.Stone: Stone(r, c, look); break;
            case Form.Tail: Tail(r, c, look); break;
            case Form.Drum: Drum(r, c, look); break;
            case Form.Mask: Mask(r, c, look); break;
            case Form.Plant: Plant(r, c, look, seed); break;
            case Form.Boat: Boat(r, c, look, seed); break;
            case Form.Bird: Bird(r, c, look); break;
            case Form.Bell: Bell(r, c, look, said); break;
            case Form.Coins: Coins(r, c, look); break;
            case Form.Doll: Doll(r, c, look); break;
            case Form.Cup: Cup(r, c, look); break;
            case Form.Eel: Eel(r, c, look); break;
            case Form.Star: Star(r, c, look); break;
            default: Board(r, c, look); break;
        }
        return r;
    }

    static void Heron(KitRecipe r, Vector3 c, string look)
    {
        StiltParts.Heron(r, c, 0.46f, 70f, look);
    }

    static void Float(KitRecipe r, Vector3 c, string look, string said)
    {
        r.Handled(said.Contains("net float") ? HandWords.Float : null, () =>
        {
            r.Add(SolidShape.Dome, look, c + Vector3.up * 0.16f, V(0.24f, 0.12f, 0.24f), Quaternion.identity);
            r.Add(SolidShape.Dome, look, c + Vector3.up * 0.05f, V(0.24f, 0.1f, 0.24f), Quaternion.Euler(180f, 0f, 0f));
            StiltThings.Disc(r, Rope, c + Vector3.up * 0.09f, 0.255f, 0.025f);
            Bar(r, Rope, c + Vector3.up * 0.22f, c + Vector3.up * 0.3f, 0.02f);
        });
    }

    static void Stone(KitRecipe r, Vector3 c, string look)
    {
        r.Add(SolidShape.Dome, look, c + Vector3.up * 0.09f, V(0.28f, 0.2f, 0.18f), Quaternion.Euler(0f, 25f, 6f));
    }

    static void Tail(KitRecipe r, Vector3 c, string look)
    {
        for (int k = 0; k < 8; k++)
        {
            float w = 0.17f - 0.018f * k;
            Slab(r, look, c + V(-0.24f + 0.065f * k, 0.07f + 0.014f * k * (k % 2 == 0 ? 1f : 0.9f), 0f), V(0.07f, w * 0.7f, w));
            r.Add(SolidShape.Prism, look, c + V(-0.24f + 0.065f * k, 0.1f + w * 0.42f + 0.012f * k, 0f), V(0.06f, 0.06f, 0.02f), Quaternion.identity);
        }
    }

    static void Drum(KitRecipe r, Vector3 c, string look)
    {
        r.Handled(HandWords.Drum, () =>
        {
            StiltThings.Disc(r, look, c, 0.27f, 0.2f);
            StiltThings.Disc(r, CityLooks.Linen, c + Vector3.up * 0.2f, 0.28f, 0.02f);
            for (int k = 0; k < 8; k++) Bar(r, Rope, c + V(0.137f * Mathf.Cos(0.785f * k), 0.02f, 0.137f * Mathf.Sin(0.785f * k)), c + V(0.137f * Mathf.Cos(0.785f * k + 0.4f), 0.2f, 0.137f * Mathf.Sin(0.785f * k + 0.4f)), 0.012f);
        });
    }

    static void Mask(KitRecipe r, Vector3 c, string look)
    {
        r.Add(SolidShape.Dome, look, c + V(0f, 0.2f, 0.06f), V(0.26f, 0.12f, 0.36f), Quaternion.Euler(-90f, 0f, 0f));
        foreach (float s in new[] { -1f, 1f })
        {
            r.Add(SolidShape.Dome, Shell, c + V(0.06f * s, 0.25f, -0.02f), V(0.05f, 0.03f, 0.05f), Quaternion.Euler(-90f, 0f, 0f));
            Bar(r, Wax, c + V(0.12f * s, 0.32f, 0.04f), c + V(0.2f * s, 0.44f, 0.05f), 0.03f);
        }
        Slab(r, Black, c + V(0f, 0.12f, -0.01f), V(0.11f, 0.03f, 0.03f));
    }

    static void Plant(KitRecipe r, Vector3 c, string look, int seed)
    {
        StiltThings.Pot(r, c, 0.17f, 0.14f, CityLooks.Cob, seed);
        for (int k = 0; k < 9; k++)
        {
            float a = 0.7f * k;
            var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a) * 0.6f);
            StiltParts.Slat(r, look, c + Vector3.up * 0.13f, c + Vector3.up * (0.24f + 0.03f * (k % 4)) + way * 0.09f, 0.035f, 0.01f, Vector3.up);
            StiltParts.Slat(r, look, c + Vector3.up * (0.24f + 0.03f * (k % 4)) + way * 0.09f, c + Vector3.up * (0.2f + 0.05f * (k % 3)) + way * 0.2f, 0.045f, 0.01f, Vector3.up);
        }
        foreach (float x in new[] { -0.04f, 0.03f, 0.08f }) r.Add(SolidShape.Dome, CityLooks.Madder, c + V(x, 0.4f - 0.6f * Mathf.Abs(x), 0f), V(0.05f, 0.04f, 0.05f), Quaternion.identity);
        Bar(r, look, c + Vector3.up * 0.13f, c + V(0.02f, 0.38f, 0f), 0.012f);
    }

    static void Boat(KitRecipe r, Vector3 c, string look, int seed)
    {
        StiltParts.Canoe(r, c + Vector3.up * 0.05f, 90f, 0.56f, seed, false, look, false, 0f, 0.24f);
        foreach (float x in new[] { -0.14f, 0.14f }) Slab(r, Mangrove, c + V(x, 0.03f, 0f), V(0.03f, 0.06f, 0.14f));
        if (look == Tannin)
        {
            Bar(r, Mangrove, c + Vector3.up * 0.1f, c + Vector3.up * 0.46f, 0.014f);
            Slab(r, CityLooks.Linen, c + V(0.02f, 0.31f, 0f), V(0.26f, 0.2f, 0.01f));
        }
    }

    static void Bird(KitRecipe r, Vector3 c, string look)
    {
        r.Add(SolidShape.Dome, look, c + Vector3.up * 0.12f, V(0.22f, 0.1f, 0.1f), Quaternion.Euler(0f, 0f, 12f));
        r.Add(SolidShape.Dome, CityLooks.Linen, c + Vector3.up * 0.06f, V(0.2f, 0.06f, 0.09f), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Dome, look, c + V(-0.1f, 0.2f, 0f), V(0.09f, 0.09f, 0.08f), Quaternion.identity);
        Bar(r, Black, c + V(-0.13f, 0.195f, 0f), c + V(-0.25f, 0.19f, 0f), 0.02f);
        foreach (float s in new[] { -1f, 1f }) StiltParts.Slat(r, look, c + V(-0.02f, 0.14f, 0.04f * s), c + V(0.18f, 0.2f, 0.12f * s), 0.09f, 0.014f, Vector3.up);
        Bar(r, Mangrove, c, c + Vector3.up * 0.09f, 0.02f);
    }

    static void Bell(KitRecipe r, Vector3 c, string look, string said)
    {
        r.Handled(said.Contains("horn") ? HandWords.Horn : HandWords.Bell, () =>
        {
            r.Add(SolidShape.Cone, look, c + Vector3.up * 0.2f, V(0.24f, 0.3f, 0.24f), Quaternion.identity);
            StiltThings.Disc(r, look, c + Vector3.up * 0.04f, 0.27f, 0.04f);
            StiltThings.Disc(r, Rope, c + Vector3.up * 0.34f, 0.07f, 0.05f, SolidShape.Round);
        });
    }

    static void Coins(KitRecipe r, Vector3 c, string look)
    {
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Dome, look, c + V(-0.24f + 0.08f * k, 0.035f + 0.008f * k, 0.02f), V(0.05f + 0.008f * k, 0.07f + 0.016f * k, 0.06f + 0.01f * k), Quaternion.Euler(0f, 30f * k, 0f));
    }

    static void Doll(KitRecipe r, Vector3 c, string look)
    {
        for (int k = 0; k < (look == Mat ? 4 : 2); k++)
        {
            var p = c + V(look == Mat ? -0.21f + 0.14f * k : -0.08f + 0.16f * k, 0f, 0f);
            float s = look == Mat ? 0.8f + 0.12f * (k % 3) : 1.2f;
            r.Add(SolidShape.Cone, look, p + Vector3.up * (0.08f * s), V(0.12f, 0.16f * s, 0.1f), Quaternion.identity);
            r.Add(SolidShape.Dome, CityLooks.Cob, p + Vector3.up * (0.19f * s), V(0.065f, 0.07f, 0.065f), Quaternion.identity);
            r.Add(SolidShape.Cone, Black, p + Vector3.up * (0.225f * s), V(0.08f, 0.04f, 0.08f), Quaternion.identity);
            Bar(r, CityLooks.Cob, p + V(-0.08f, 0.1f * s, -0.01f), p + V(0.08f, 0.1f * s, -0.01f), 0.02f);
        }
    }

    static void Cup(KitRecipe r, Vector3 c, string look)
    {
        r.Handled(HandWords.Cup, () =>
        {
            r.Add(SolidShape.Dome, look, c + Vector3.up * 0.13f, V(0.2f, 0.16f, 0.2f), Quaternion.Euler(180f, 0f, 0f));
            StiltThings.Disc(r, look, c, 0.12f, 0.05f);
        });
    }

    static void Eel(KitRecipe r, Vector3 c, string look)
    {
        for (int k = 0; k < 9; k++)
        {
            Vector3 P(int j) => c + V(-0.27f + 0.06f * j, 0.06f + 0.035f * Mathf.Sin(j * 1.1f), 0.05f * Mathf.Sin(j * 0.9f));
            Bar(r, look, P(k), P(k + 1), 0.06f - 0.005f * k);
        }
    }

    static void Star(KitRecipe r, Vector3 c, string look)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = 1.2566f * k + 1.571f;
            var mid = c + V(0f, 0.24f, 0.09f);
            StiltParts.Slat(r, look, mid, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.12f, 0.085f, 0.035f, Vector3.back);
            StiltParts.Slat(r, look, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.1f, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.22f, 0.045f, 0.025f, Vector3.back);
        }
    }

    static void Board(KitRecipe r, Vector3 c, string look)
    {
        Slab(r, Pale, c + V(0f, 0.22f, 0.1f), V(0.56f, 0.4f, 0.03f));
        for (int k = 0; k < 15; k++) r.Add(SolidShape.Dome, k % 5 == 2 ? Tannin : look, c + V(-0.21f + 0.105f * (k % 5), 0.34f - 0.12f * (k / 5), 0.075f), V(0.06f, 0.03f, 0.06f), Quaternion.Euler(-90f, 0f, 0f));
    }
}
