using UnityEngine;

// What several cities' street pieces are put together from: an open basin of four sides with its dark water in it, a round one of stones, and a bench's board on its two feet.
public static class StreetParts
{
    const float Water = 0.03f;

    public static void Basin(KitRecipe r, string look, Vector3 lo, Vector3 hi, float thick, float full = 0.75f)
    {
        KitBuildings.Slab(r, KitPart.Wall, look, lo, new Vector3(hi.x, hi.y, lo.z + thick));
        KitBuildings.Slab(r, KitPart.Wall, look, new Vector3(lo.x, lo.y, hi.z - thick), hi);
        KitBuildings.Slab(r, KitPart.Wall, look, new Vector3(lo.x, lo.y, lo.z + thick), new Vector3(lo.x + thick, hi.y, hi.z - thick));
        KitBuildings.Slab(r, KitPart.Wall, look, new Vector3(hi.x - thick, lo.y, lo.z + thick), new Vector3(hi.x, hi.y, hi.z - thick));
        float y = Mathf.Lerp(lo.y, hi.y, full);
        KitBuildings.Slab(r, KitPart.Floor, CityLooks.Opening, new Vector3(lo.x + thick, y - Water, lo.z + thick), new Vector3(hi.x - thick, y, hi.z - thick));
    }

    public static void Ring(KitRecipe r, string look, Vector3 middle, float reach, float thick, float high, int stones, int courses)
    {
        float each = high / courses, along = 2f * Mathf.PI * reach / stones;
        r.Begin(KitPart.Wall, look);
        for (int c = 0; c < courses; c++)
            for (int k = 0; k < stones; k++)
            {
                float a = (k + c * 0.5f) * 360f / stones;
                var way = Quaternion.Euler(0f, a, 0f);
                float jut = 0.02f * Mathf.Sin(k * 5.1f + c * 2.3f);
                r.Add(SolidShape.Box, look, middle + way * new Vector3(0f, 0f, reach + jut) + Vector3.up * (each * (c + 0.5f)), new Vector3(along * 1.02f, each * 0.97f, thick), way);
            }
        r.Begin(KitPart.Floor, CityLooks.Opening);
        r.Add(SolidShape.Round, CityLooks.Opening, middle + Vector3.up * (high * 0.7f), new Vector3(reach * 2f - thick * 0.5f, Water, reach * 2f - thick * 0.5f), Quaternion.identity);
    }
}
